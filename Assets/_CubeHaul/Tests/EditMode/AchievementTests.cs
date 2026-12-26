using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using CubeHaul.Gameplay.Achievements;
using CubeHaul.Gameplay.Economy;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Gameplay.Themes;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Task 53 (docs/ACHIEVEMENTS.md): achievements are data, counted from the levels won and nothing else, unlocked once
    /// and paid once, in the win's own save. Older saves get what they are known to have earned and nothing guessed. The
    /// screen is in Play Mode (AchievementSceneTests).
    /// </summary>
    public class AchievementTests
    {
        const string FilePath = "Assets/_CubeHaul/Gameplay/Achievements/achievements.json";

        static AchievementCatalog Shipped()
        {
            AchievementCatalog c = AchievementCatalog.Read(File.ReadAllText(ProjectPaths.Of(FilePath)), out var problems);
            Assert.That(problems, Is.Empty);
            return c;
        }

        static AchievementDefinition Def(string id, AchievementKind kind, int target, int coins = 10, int version = 1) =>
            new AchievementDefinition(id, version, "Name", "Text.", kind, target, coins);

        static AchievementCatalog Of(params AchievementDefinition[] list) => new AchievementCatalog(list);

        /// <summary>Theme a: a1, a2 (each in every difficulty: a1-0, a1-1, …), theme b: b1, b2 (one file each).</summary>
        static LevelCatalog Levels(PlayerProgress progress)
        {
            var ids = new List<string> { "a1", "a2", "b1", "b2" };
            var tiers = new List<KeyValuePair<string, string[]>>();
            foreach (string level in new[] { "a1", "a2" })
            {
                string[] files = Enumerable.Range(0, DifficultyTiers.Count).Select(k => level + "-" + k).ToArray();
                ids.AddRange(files);
                tiers.Add(new KeyValuePair<string, string[]>(level, files));
            }
            var set = ThemeSet.Of(new ThemeDefinition { ThemeId = "a", Name = "A", LevelIds = new[] { "a1", "a2" } },
                new ThemeDefinition { ThemeId = "b", Name = "B", LevelIds = new[] { "b1", "b2" } });
            var layout = new ThemeLayout(set, ids, null, DifficultyTiers.Of(tiers));
            Assert.That(layout.Problems, Is.Empty);
            return new LevelCatalog(ids.Select(i => new LevelInfo(i, i.Substring(0, 1), i)).ToList(), progress, layout);
        }

        static AchievementFacts Facts(PlayerProgress progress) => AchievementFacts.From(Levels(progress), i => 100);

        static LevelResult Win(PlayerProgress progress, string levelId, int hints = 0, int undos = 0)
        {
            LevelCatalog levels = Levels(progress);
            var result = new LevelResult(levelId, true, hints, undos);
            levels.Complete(levels.IndexOf(levelId), result);
            return result;
        }

        static EconomyService Open(PlayerProgress progress, bool on = true)
        {
            var e = new EconomyService(progress, EconomyConfig.Default, on);
            e.Open();
            return e;
        }

        // ---- The file ----

        [Test]
        public void TheShippedAchievementsKeepTheirMeaning()
        {
            // An id already published keeps what it asks for; changing that takes a higher version (then change it here too).
            // New achievements are only added. Names, texts and coins may be tuned.
            var published = new Dictionary<string, (int version, AchievementKind kind, int target)>
            {
                ["levels-1"] = (1, AchievementKind.Levels, 1),
                ["levels-10"] = (1, AchievementKind.Levels, 10),
                ["levels-25"] = (1, AchievementKind.Levels, 25),
                ["theme-1"] = (1, AchievementKind.Themes, 1),
                ["cubes-5000"] = (1, AchievementKind.Cubes, 5000),
                ["cubes-25000"] = (1, AchievementKind.Cubes, 25000),
                ["three-stars-1"] = (1, AchievementKind.PerfectLevels, 1),
                ["no-boosters-10"] = (1, AchievementKind.PerfectLevels, 10),
            };
            AchievementCatalog c = Shipped();
            foreach (var p in published)
            {
                AchievementDefinition a = c.Find(p.Key);
                Assert.That(a, Is.Not.Null, p.Key);
                Assert.That((a.Version, a.Kind, a.Target), Is.EqualTo(p.Value), p.Key);
            }
            Assert.That(c.Achievements.Select(a => a.Id), Is.EquivalentTo(published.Keys), "add a new achievement here too");
        }

        [Test]
        public void TheGameLoadsThatFile()
        {
            string guid = Regex.Match(File.ReadAllText(ProjectPaths.Of(FilePath + ".meta")), "guid: ([0-9a-f]{32})").Groups[1].Value;
            StringAssert.Contains("  achievements: {fileID: 4900000, guid: " + guid + ", type: 3}", File.ReadAllText(ProjectPaths.Of("Assets/_CubeHaul/Levels/LevelLibrary.asset")));
        }

        const string Good = "{\"format\":\"cubehaul.achievements\",\"schemaVersion\":1,\"achievements\":[" +
                            "{\"id\":\"x-1\",\"version\":2,\"name\":\"X\",\"text\":\"Do x.\",\"kind\":\"cubes\",\"target\":5,\"coins\":0}]}";

        [TestCase("", "")]
        [TestCase("cubehaul.achievements", "other")]
        [TestCase("\"schemaVersion\":1", "\"schemaVersion\":2")]
        [TestCase("\"x-1\"", "\"X 1\"")]
        [TestCase("\"version\":2", "\"version\":0")]
        [TestCase("\"name\":\"X\"", "\"name\":\" \"")]
        [TestCase("\"text\":\"Do x.\",", "")]
        [TestCase("\"cubes\"", "\"taps\"")]
        [TestCase("\"target\":5", "\"target\":0")]
        [TestCase("\"target\":5", "\"target\":1.5")]
        [TestCase("\"coins\":0", "\"coins\":-1")]
        [TestCase("\"coins\":0", "\"coins\":0,\"secret\":true")]
        [TestCase("}]}", "},{\"id\":\"x-1\",\"version\":1,\"name\":\"Y\",\"text\":\"Do y.\",\"kind\":\"levels\",\"target\":1,\"coins\":1}]}")]
        public void ABadFileIsRefused(string from, string to)
        {
            AchievementDefinition a = AchievementCatalog.Read(Good, out var problems).Achievements.Single();
            Assert.That((a.Id, a.Version, a.Kind, a.Target, a.Coins), Is.EqualTo(("x-1", 2, AchievementKind.Cubes, 5, 0)));
            string text = from == "" ? "nope" : Good.Replace(from, to);
            Assert.That(text, Is.Not.EqualTo(Good));
            Assert.That(AchievementCatalog.Read(text, out problems), Is.Null);
            Assert.That(problems, Is.Not.Empty);
        }

        // ---- What counts ----

        [Test]
        public void OnlyLevelsWonCountAndEachOnce()
        {
            var p = new PlayerProgress();
            Assert.That(Shape(Facts(p)), Is.EqualTo((0, 0, 0, 0)));
            Win(p, "a1-0", hints: 1);
            Assert.That(Shape(Facts(p)), Is.EqualTo((1, 0, 100, 0)));
            Win(p, "a1-0", hints: 1);
            Win(p, "a1-0", undos: 3);
            Assert.That(Shape(Facts(p)), Is.EqualTo((1, 0, 100, 0)), "replays add nothing");
            Win(p, "a1-1");
            Assert.That(Shape(Facts(p)), Is.EqualTo((1, 0, 200, 1)), "another difficulty: the same level, other cubes");
            Win(p, "a1-2");
            Assert.That(Facts(p).PerfectLevels, Is.EqualTo(1), "the same level perfect twice");
            Win(p, "a2-0");
            Assert.That(Shape(Facts(p)), Is.EqualTo((2, 1, 400, 2)), "every level of theme a");
            Win(p, "b1");
            Assert.That(Facts(p).Themes, Is.EqualTo(1), "b has another level");

            // A boss and a level of another version are not levels of this catalog; a daily puzzle and the tutorial neither.
            AchievementFacts before = Facts(p);
            p.Record(new LevelResult("boss-ice", true));
            p.MarkCompleted("from-another-version");
            CubeHaul.Gameplay.Daily.DailyDay.TryParse("2026-12-25", out var day);
            p.Daily.Record(day, 3, 30);
            p.MarkTutorialDone(1);
            Assert.That(Shape(Facts(p)), Is.EqualTo(Shape(before)));
        }

        static (int, int, int, int) Shape(AchievementFacts f) => (f.Levels, f.Themes, f.Cubes, f.PerfectLevels);

        [Test]
        public void ATryNotWonCountsNothing()
        {
            // A restart, an undo, leaving or getting stuck records no result; one that is not won is refused.
            var p = new PlayerProgress();
            LevelCatalog levels = Levels(p);
            Assert.Throws<ArgumentException>(() => levels.Complete(levels.IndexOf("b1"), new LevelResult("b1", false, undos: 4, retries: 9)));
            var service = new AchievementService(Of(Def("one", AchievementKind.Levels, 1), Def("cube", AchievementKind.Cubes, 1)), p, Open(p));
            PlayerProgress before = p.Clone();
            Assert.That(service.Update(Facts(p)).Changed, Is.False);
            Assert.That(p.ContentEquals(before), Is.True);
        }

        [Test]
        public void AWinWithAnyBoosterIsNotPerfect()
        {
            var results = new[]
            {
                new LevelResult("b1", true, hints: 1), new LevelResult("b1", true, undos: 1), new LevelResult("b1", true, wildTrucks: 1),
                new LevelResult("b1", true, shuffles: 1), new LevelResult("b1", true, slotAdds: 1),
            };
            foreach (LevelResult r in results)
            {
                var p = new PlayerProgress();
                p.Record(r);
                Assert.That(Facts(p).PerfectLevels, Is.Zero, r.ToString());
            }
            var clean = new PlayerProgress();
            clean.Record(new LevelResult("b1", true, retries: 5));
            Assert.That(Facts(clean).PerfectLevels, Is.EqualTo(1), "tries before it do not matter");
        }

        // ---- Unlocking and paying ----

        [Test]
        public void ItUnlocksAtItsTargetOnceAndPaysOnce()
        {
            var p = new PlayerProgress();
            EconomyService economy = Open(p);
            var service = new AchievementService(Of(Def("two", AchievementKind.Levels, 2, 25)), p, economy);
            int coins = p.Wallet.Balance;
            Win(p, "b1");
            Assert.That(service.Update(Facts(p)).Changed, Is.False, "one short");
            LevelResult second = Win(p, "b2");
            AchievementUpdate u = service.Update(Facts(p));
            Assert.That((u.Unlocked.Single().Definition.Id, u.Unlocked[0].Coins, u.Coins, u.Changed), Is.EqualTo(("two", 25, 25, true)));
            Assert.That(p.Wallet.Balance, Is.EqualTo(coins + 25));
            CoinTransaction t = economy.Journal.Last();
            Assert.That((t.Subject, t.Source, t.Amount), Is.EqualTo((AchievementService.CoinSubject, "achievement-two", 25)));

            // The same event again: the result is refused, and updating again changes nothing.
            PlayerProgress after = p.Clone();
            LevelCatalog levels = Levels(p);
            Assert.Throws<ArgumentException>(() => levels.Complete(levels.IndexOf("b2"), second));
            for (int i = 0; i < 3; i++) Assert.That(service.Update(Facts(p)).Changed, Is.False);
            Assert.That(new AchievementService(service.Catalog, p, Open(p)).Update(Facts(p)).Unlocked, Is.Empty, "opened again");
            Assert.That(p.ContentEquals(after), Is.True);
            Win(p, "b2");
            Assert.That((service.Update(Facts(p)).Changed, p.Wallet.Balance), Is.EqualTo((false, coins + 25)), "a replay");
        }

        [Test]
        public void AFullWalletKeepsTheCoinsOwedAndTheAchievementUnlocked()
        {
            var p = new PlayerProgress { Wallet = Wallet.Restore(int.MaxValue - 5, 3, true, null) };
            var service = new AchievementService(Of(Def("one", AchievementKind.Levels, 1, 25), Def("small", AchievementKind.Levels, 1, 5)), p, Open(p));
            Win(p, "b1");
            AchievementUpdate u = service.Update(Facts(p));
            Assert.That(u.Unlocked.Select(x => x.Coins), Is.EqualTo(new[] { 0, 5 }), "the one that fits is given");
            Assert.That((p.Achievements.IsOwed("one"), p.Achievements.IsOwed("small"), p.Wallet.Balance), Is.EqualTo((true, false, int.MaxValue)));
            Assert.That(service.Cards(Facts(p))[0].RewardLine, Is.EqualTo("25 coins waiting"));
            Assert.That(service.Update(Facts(p)).Changed, Is.False);

            // Still owed after a restart; given once there is room, once.
            PlayerProgress reopened = ProgressCodec.Read(ProgressCodec.Write(p)).Progress;
            Assert.That(reopened.Wallet.TryDebit(100, "hint", out _), Is.EqualTo(WalletRefusal.None));
            service = new AchievementService(service.Catalog, reopened, Open(reopened));
            u = service.Update(Facts(reopened));
            Assert.That((u.Coins, u.Unlocked.Count, u.Changed), Is.EqualTo((25, 0, true)), "given, and not news again");
            Assert.That((service.Update(Facts(reopened)).Changed, reopened.Wallet.Balance), Is.EqualTo((false, int.MaxValue - 75)));
        }

        [Test]
        public void WithTheEconomyOffItUnlocksAndTheCoinsWaitForIt()
        {
            var p = new PlayerProgress();
            AchievementCatalog catalog = Of(Def("one", AchievementKind.Levels, 1, 25), Def("free", AchievementKind.Levels, 1, 0));
            Win(p, "b1");
            var off = new AchievementService(catalog, p, Open(p, on: false));
            Assert.That(off.Update(Facts(p)).Unlocked.Select(u => u.Coins), Is.EqualTo(new[] { 0, 0 }));
            Assert.That((p.Wallet.Balance, p.Wallet.TransactionSequence), Is.EqualTo((0, 0)), "the wallet is untouched");
            Assert.That(off.Cards(Facts(p)).Select(c => c.RewardLine), Is.EqualTo(new[] { "", "" }), "no coins on screen");
            Assert.That((p.Achievements.IsOwed("one"), p.Achievements.IsOwed("free")), Is.EqualTo((true, false)));

            var on = new AchievementService(catalog, p, Open(p));
            int coins = p.Wallet.Balance;
            Assert.That((on.Update(Facts(p)).Coins, on.Update(Facts(p)).Coins, p.Wallet.Balance), Is.EqualTo((25, 0, coins + 25)));
        }

        // ---- Older saves and later versions ----

        [Test]
        public void AnOlderSaveGetsWhatItIsKnownToHaveEarnedAndNothingGuessed()
        {
            // Schema 1 (Task 19): levels completed, no stars measured.
            string[] ids = { "a1", "a2", "b1" };
            string text = "{ \"format\": \"cubehaul.progress\", \"schemaVersion\": 1, \"selectedLevelId\": \"b1\", \"completedLevelIds\": [\"a1\", \"a2\", \"b1\"], " +
                          "\"checksum\": \"" + ProgressCodec.Checksum(1, "b1", ids) + "\" }";
            ProgressReadResult read = ProgressCodec.Read(text);
            Assert.That(read.Ok, Is.True, read.Problem);
            PlayerProgress p = read.Progress;
            Assert.That(Shape(Facts(p)), Is.EqualTo((3, 1, 300, 0)), "won, but how was not measured");
            var service = new AchievementService(Of(Def("levels", AchievementKind.Levels, 3), Def("theme", AchievementKind.Themes, 1),
                Def("cubes", AchievementKind.Cubes, 300), Def("stars", AchievementKind.PerfectLevels, 1)), p, Open(p));
            Assert.That(service.Update(Facts(p)).Unlocked.Select(u => u.Definition.Id), Is.EqualTo(new[] { "levels", "theme", "cubes" }));
            Win(p, "b1");
            Assert.That(service.Update(Facts(p)).Unlocked.Single().Definition.Id, Is.EqualTo("stars"), "won again without help: measured now");
        }

        [Test]
        public void ANewAchievementAndAChangedOneLeaveOldSavesAsTheyAre()
        {
            var p = new PlayerProgress();
            Win(p, "b1");
            new AchievementService(Of(Def("one", AchievementKind.Levels, 1, 25), Def("gone", AchievementKind.Levels, 1, 25)), p, Open(p)).Update(Facts(p));
            int coins = p.Wallet.Balance;
            p = ProgressCodec.Read(ProgressCodec.Write(p)).Progress;

            // A later version: "one" asks for more and gives more, "gone" is gone, "new" is new and reached already.
            var later = new AchievementService(Of(Def("new", AchievementKind.Cubes, 50, 5), Def("one", AchievementKind.Levels, 4, 500, version: 2),
                Def("far", AchievementKind.Themes, 2)), p, Open(p));
            AchievementUpdate u = later.Update(Facts(p));
            Assert.That((u.Unlocked.Single().Definition.Id, p.Wallet.Balance), Is.EqualTo(("new", coins + 5)));
            Assert.That(p.Achievements.Records.Select(r => (r.Id, r.Version)), Is.EqualTo(new[] { ("one", 1), ("gone", 1), ("new", 1) }), "kept, the unknown one too");
            Assert.That(later.UnlockedCount, Is.EqualTo(2), "of those in this version");
            AchievementCard one = later.Cards(Facts(p))[1];
            Assert.That((one.IsUnlocked, one.Have, one.StateLine), Is.EqualTo((true, 4, "Unlocked")));
        }

        // ---- The save ----

        [Test]
        public void TheSaveKeepsThemWithTheirCoins()
        {
            var p = new PlayerProgress();
            StringAssert.Contains("\"achievements\": {},", ProgressCodec.Write(p));
            p.Achievements.Unlock("levels-1", 1, true);
            p.Achievements.Unlock("theme-1", 3, false);
            string text = ProgressCodec.Write(p);
            StringAssert.Contains("\"schemaVersion\": " + PlayerProgress.CurrentSchemaVersion, text);
            StringAssert.Contains("\"achievements\": { \"levels-1\": { \"version\": 1, \"paid\": true }, \"theme-1\": { \"version\": 3, \"paid\": false } }", text);
            ProgressReadResult read = ProgressCodec.Read(text);
            Assert.That(read.Ok, Is.True, read.Problem);
            Assert.That(read.Progress.ContentEquals(p), Is.True);
            Assert.That(p.Clone().ContentEquals(p), Is.True);
            Assert.That(p.ContentEquals(new PlayerProgress()), Is.False);
            Assert.That(p.Achievements.Unlock("levels-1", 2, false), Is.False, "once");
        }

        [Test]
        public void AFailedSaveNeverPartsAnAchievementFromItsWinAndCoins()
        {
            var disk = new MemoryProgressStorage();
            var store = new ProgressStore(disk);
            var p = new PlayerProgress();
            EconomyService economy = Open(p);
            store.Save(p);
            string saved = disk.Main;
            int start = p.Wallet.Balance;
            Win(p, "b1");
            var service = new AchievementService(Of(Def("one", AchievementKind.Levels, 1, 25)), p, economy);
            service.Update(Facts(p));

            // Closed before the save: none of the three is there, and the level won again gives them once.
            PlayerProgress reopened = ProgressCodec.Read(saved).Progress;
            Assert.That((reopened.CompletedCount, reopened.Wallet.Balance, reopened.Achievements.Records.Count), Is.EqualTo((0, start, 0)));
            Win(reopened, "b1");
            Assert.That(new AchievementService(service.Catalog, reopened, Open(reopened)).Update(Facts(reopened)).Coins, Is.EqualTo(25));

            // Saved: all three are.
            Assert.That(store.Save(p), Is.True);
            reopened = new ProgressStore(disk).Load();
            Assert.That(reopened.ContentEquals(p), Is.True);
            Assert.That((reopened.CompletedCount, reopened.Wallet.Balance, reopened.Achievements.IsUnlocked("one")), Is.EqualTo((1, start + 25, true)));
        }

        [Test]
        public void ASchema7SaveReadsWithNoneAndLosesNothing()
        {
            var p = new PlayerProgress { SelectedLevelId = "b2" };
            Open(p);
            var none = new KeyValuePair<string, int>[0];
            string checksum = ProgressCodec.Checksum(7, "b2", new string[0], 0, none, 0, p.Wallet, p.Garage, p.Daily, p.Gift);
            var ledger = new AchievementLedger();
            ledger.Unlock("x", 1, true);
            Assert.That(ProgressCodec.Checksum(7, "b2", new string[0], 0, none, 0, p.Wallet, p.Garage, p.Daily, p.Gift, ledger), Is.EqualTo(checksum), "not before schema 8");
            string old = ProgressCodec.Write(p).Replace("\"schemaVersion\": " + PlayerProgress.CurrentSchemaVersion, "\"schemaVersion\": 7");
            old = Regex.Replace(old, "  \"(achievements|weekly|endless)\": .*\n", "");
            old = Regex.Replace(old, "\"checksum\": \"[0-9a-f]{8}\"", "\"checksum\": \"" + checksum + "\"");
            StringAssert.DoesNotContain("achievements", old);
            ProgressReadResult read = ProgressCodec.Read(old);
            Assert.That(read.Ok, Is.True, read.Problem);
            Assert.That((read.SchemaVersion, read.Progress.ContentEquals(p)), Is.EqualTo((7, true)));
        }

        [TestCase("\"paid\": false", "\"paid\": true", "checksum")]
        [TestCase("\"version\": 3", "\"version\": 4", "checksum")]
        [TestCase("\"version\": 3", "\"version\": 0", "version")]
        [TestCase("\"paid\": false", "\"paid\": 1", "paid")]
        [TestCase("\"theme-1\"", "\"Theme 1\"", "not an id")]
        [TestCase("\"achievements\":", "\"present\":", "no achievements")]
        public void AnEditedSaveIsRefused(string from, string to, string problem)
        {
            var p = new PlayerProgress();
            p.Achievements.Unlock("theme-1", 3, false);
            string text = ProgressCodec.Write(p);
            StringAssert.Contains(from, text);
            ProgressReadResult read = ProgressCodec.Read(text.Replace(from, to));
            Assert.That(read.Status, Is.EqualTo(ProgressReadStatus.Corrupt));
            StringAssert.Contains(problem, read.Problem);
        }

        // ---- The screen's words ----

        [Test]
        public void TheCardsSayHowFarEachIs()
        {
            var p = new PlayerProgress();
            var service = new AchievementService(Of(Def("one", AchievementKind.Levels, 1), Def("four", AchievementKind.Levels, 4), Def("cubes", AchievementKind.Cubes, 5000, 0)), p, Open(p));
            Win(p, "b1");
            AchievementUpdate u = service.Update(Facts(p));
            IReadOnlyList<AchievementCard> cards = service.Cards(Facts(p));
            Assert.That(cards.Select(c => c.StateLine), Is.EqualTo(new[] { "Unlocked", "1 / 4", "100 / 5000" }));
            Assert.That(cards.Select(c => c.RewardLine), Is.EqualTo(new[] { "+10 coins", "+10 coins", "" }));
            Assert.That(cards.Select(c => c.Fraction), Is.EqualTo(new[] { 1f, 0.25f, 0.02f }).Within(1e-6f));
            Assert.That(AchievementTexts.ToastLine(u.Unlocked[0]), Is.EqualTo("Name · +10 coins"));
            Assert.That(AchievementTexts.Summary(service.UnlockedCount, service.Catalog.Count), Is.EqualTo("1 of 3 unlocked"));
        }

        [Test]
        public void TheGamesOwnLevelsCanEarnThemAll()
        {
            // Every shipped target is within what the game holds: levels, themes, cubes.
            var p = new PlayerProgress();
            LevelCatalog game = LevelCatalog.For(TestLevels.Content, p, TestLevels.Themes);
            for (int i = 0; i < game.Count; i++)
                if (game.ThemeOf(i) >= 0) p.Record(new LevelResult(game[i].LevelId, true));
            AchievementFacts all = AchievementFacts.From(game, i => TestLevels.Content.GetAt(i).CubeCount);
            foreach (AchievementDefinition a in Shipped().Achievements) Assert.That(all.Of(a.Kind), Is.GreaterThanOrEqualTo(a.Target), a.Id);
        }
    }
}
