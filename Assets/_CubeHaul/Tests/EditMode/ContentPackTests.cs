using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Economy;
using CubeHaul.Gameplay.Flow;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Themes;
using CubeHaul.Levels;
using CubeHaul.Levels.Editing;
using CubeHaul.Levels.Generation;
using CubeHaul.Levels.Images;
using CubeHaul.Levels.Json;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Task 60 (docs/CONTENT_PACK_100.md): the sixty levels with mechanics. Each one solved without a booster, its recorded
    /// solution played again, its tray made again from its source, its colours and picture told apart; put after the levels
    /// a theme had, so those and every save stay as they were; and each rule introduced the first time it is met. The start
    /// screen itself is in Play Mode (ContentPackSceneTests).
    /// </summary>
    public class ContentPackTests
    {
        const double Dt = 1.0 / 60;
        /// <summary>The levels published before Task 60: cube-hunt's, the themes' and the retired Strawberry.</summary>
        const int Earlier = 497;

        sealed class Planned
        {
            public string LevelId, ThemeId, Role;
            public string[] Mechanics;
            public double Goal;
            public int MixedCrates, RandomGames;
        }

        static string Folder => ProjectPaths.Of("LevelSources/mechanics");
        static Planned[] plan;

        static Planned[] Plan => plan ?? (plan = JsonParser.Parse(File.ReadAllText(Path.Combine(Folder, "plan.json"))).Get("levels").Items.Select(l => new Planned
        {
            LevelId = l.Get("levelId").String, ThemeId = l.Get("themeId").String, Role = l.Get("role").String, Goal = l.Get("goal").Number,
            Mechanics = l.Get("mechanics").Items.Select(m => m.String).ToArray(), MixedCrates = (int)(l.Get("mixedCrates")?.Number ?? 0),
            RandomGames = (int)(l.Get("randomGames")?.Number ?? RandomPlayer.DefaultGames),
        }).ToArray());

        /// <summary>The pack's levels in their published order.</summary>
        public static IEnumerable<string> PlannedIds => Plan.Select(p => p.LevelId);

        static IEnumerable<TestCaseData> Levels() => TestLevels.Cases(PlannedIds);

        static LevelDefinition Level(string id) => TestLevels.Content.Get(id);

        // ---- The pack as a whole ----

        [Test]
        public void TheGameHasOverAHundredLevelsAndTheNewOnesFollowTheEarlierOnes()
        {
            Assert.That(Plan.Length, Is.EqualTo(60));
            Assert.That(PlannedIds, Is.Unique);
            Assert.That(TestLevels.MechanicIds, Is.EqualTo(PlannedIds), "the files, in the plan's order");
            Assert.That(TestLevels.Content.LevelIds.Skip(Earlier).Take(Plan.Length), Is.EqualTo(PlannedIds), "after every earlier file");
            foreach (ThemeDefinition t in TestLevels.Themes.Themes)
            {
                string[] mine = Plan.Where(p => p.ThemeId == t.ThemeId).Select(p => p.LevelId).ToArray();
                Assert.That(mine.Length, Is.EqualTo(t.ThemeId == "food" ? 0 : 12), t.ThemeId);
                // The small letters l to ü came later, between k and Letters' final (StarterPackTests has their place).
                string[] theirs = t.LevelIds.Where(id => !StarterPack.SmallLetterIds.Contains(id)).ToArray();
                Assert.That(theirs.Skip(theirs.Length - mine.Length), Is.EqualTo(mine), t.ThemeId + ": at its end");
            }
            string[] played = TestLevels.Themes.Themes.SelectMany(t => t.LevelIds).ToArray();
            Assert.That(played.Length, Is.GreaterThanOrEqualTo(100));
            Assert.That(played, Is.Unique);
            Assert.That(PlannedIds.Select(id => Level(id).Name), Is.Unique);
            var earlier = new HashSet<string>(TestLevels.ClassicIds.Select(id => Level(id).Name), StringComparer.OrdinalIgnoreCase);
            Assert.That(PlannedIds.Select(id => Level(id).Name).Where(earlier.Contains), Is.Empty, "names the game had");
        }

        /// <summary>
        /// The lock's entries from before Task 60 (the 44 classic levels among them) are what they were: id, theme and
        /// content. PublishedLevelsTests checks that the files match the lock; this, that nobody rewrote the lock.
        /// Entries changed on purpose since: animal-firefly, its empty background filled (docs/LEVEL_PACK.md, Animals), and
        /// 13 whose colours were corrected (car, penguin, rainbow, taxi, tractor,
        /// fire-truck, food-cookie, food-sushi, fruit-quince, an3-kakapo-face-disc, nature-limestone-pavement,
        /// na3-polygonal-mudcracks, an5-mole-cricket-shovels; docs/LEVEL_PACK.md §1.4), and 2 whose pictures were made
        /// simpler for their Very Easy (food-bibimbap-bowl, food-focaccia-tray; docs/LEVEL_PACK.md §1.5). Then 470 of them grew to
        /// 48 x 48, at the win rates they had (docs/LEVEL_PACK.md §1.6); the others are as they were.
        /// </summary>
        [Test]
        public void TheEarlierLevelsAreUntouched()
        {
            List<PublishedLevel> published = PublishedLevels.Read(File.ReadAllText(ProjectPaths.Of("Assets/_CubeHaul/Levels/published-levels.json")));
            string text = string.Join("\n", published.Take(Earlier).Select(p => p.LevelId + "|" + p.ThemeId + "|" + p.Sha256));
            Assert.That(Sha256(text), Is.EqualTo("006af34ca908c6ed2fbf638454841bf83cdbe90bc33d8b6da9f9147c52cc747f"));
            Assert.That(published.Take(Earlier).Any(p => PlannedIds.Contains(p.LevelId)), Is.False);
        }

        static string Sha256(string text)
        {
            using (SHA256 sha = SHA256.Create())
                return string.Concat(sha.ComputeHash(Encoding.UTF8.GetBytes(text)).Select(b => b.ToString("x2")));
        }

        [Test]
        public void EveryMechanicIsThereAndMetAloneBeforeItIsCombined()
        {
            Assert.That(Plan.SelectMany(p => p.Mechanics).Distinct(), Is.EquivalentTo(Mechanics.All.Select(m => m.Name)));
            Assert.That(Plan.Where(p => p.Role == "final").Select(p => p.ThemeId), Is.EqualTo(new[] { "animals", "nature", "cars", "letters", "fruits" }), "a final a theme");
            foreach (IGrouping<string, Planned> theme in Plan.GroupBy(p => p.ThemeId))
            {
                var alone = new HashSet<string>();
                foreach (Planned p in theme)
                {
                    Assert.That(Level(p.LevelId).Rules.Mechanics, Is.EquivalentTo(p.Mechanics), p.LevelId);
                    if (p.Mechanics.Length == 1) alone.Add(p.Mechanics[0]);
                    else Assert.That(p.Mechanics.All(alone.Contains), Is.True, p.LevelId + ": each of its rules was met alone in the theme before");
                }
                Assert.That(theme.Last().Role, Is.EqualTo("final"), theme.Key);
            }
            // The first level with each rule says so and is easy.
            var met = new HashSet<string>();
            foreach (Planned p in Plan)
            {
                bool first = p.Mechanics.Any(m => !met.Contains(m));
                met.UnionWith(p.Mechanics);
                Assert.That(p.Role == "intro", Is.EqualTo(first), p.LevelId);
                if (first) Assert.That(Level(p.LevelId).DifficultyMetadata.Label, Is.EqualTo(DifficultyLabel.Easy), p.LevelId);
            }
        }

        [Test]
        public void TheDifficultyRisesInSmallSteps()
        {
            foreach (IGrouping<string, Planned> theme in Plan.GroupBy(p => p.ThemeId))
            {
                Planned[] levels = theme.ToArray();
                for (int i = 0; i < levels.Length; i++)
                {
                    Assert.That(Level(levels[i].LevelId).DifficultyMetadata.WinRate, Is.EqualTo(levels[i].Goal).Within(0.1), levels[i].LevelId + ": as planned");
                    if (i > 0) Assert.That(levels[i - 1].Goal - levels[i].Goal, Is.InRange(0, 0.13), levels[i].LevelId + ": no sudden step");
                }
            }
        }

        /// <summary>
        /// Nine levels whose 24 games gave the label next to the right one: theirs is from more, 10,000 where the win rate
        /// is close to a label's bound (docs/CONTENT_PACK_100.md §4), and as many other games say the same.
        /// </summary>
        [TestCase("crates-parrot-feathers", DifficultyLabel.Hard, 960)]
        [TestCase("crates-tiger-gaze", DifficultyLabel.Hard, 960)]
        [TestCase("keys-patrol-car", DifficultyLabel.Medium, 960)]
        [TestCase("crossing-pit-stop", DifficultyLabel.Expert, 960)]
        [TestCase("mystery-hedgehog-burrow", DifficultyLabel.Hard, 10000)]
        [TestCase("layers-coral-shelf", DifficultyLabel.Hard, 10000)]
        [TestCase("layers-fruit-tart", DifficultyLabel.Hard, 10000)]
        [TestCase("small-k", DifficultyLabel.Hard, 10000)]
        [TestCase("roads-juice-stand", DifficultyLabel.Medium, 10000)]
        public void ALabelTwentyFourGamesGotWrongIsFromMoreGames(string id, DifficultyLabel label, int games)
        {
            LevelDefinition level = Level(id);
            Assert.That(level.DifficultyMetadata.Label, Is.EqualTo(label));
            Assert.That(level.DifficultyMetadata.RandomGames, Is.EqualTo(games));
            Assert.That(DifficultyLabels.FromWinRate(RandomPlayer.WinRate(level, games, 500001)), Is.EqualTo(label), "in other games too");
        }

        [Test]
        public void NoNewPictureLooksLikeAnotherOfTheGame()
        {
            var thumbs = TestLevels.Content.LevelIds.ToDictionary(id => id, id => PictureAudit.Thumbnail(Level(id).Picture));
            foreach (string id in PlannedIds)
                foreach (KeyValuePair<string, (double r, double g, double b)[]> other in thumbs)
                    if (other.Key != id)
                        Assert.That(PictureAudit.Distance(thumbs[id], other.Value), Is.GreaterThan(PictureAudit.MinPictureDistance), id + " and " + other.Key);
        }

        [Test]
        public void TheAuditTellsAPictureFromItsCopyAndCloseColoursApart()
        {
            PictureDefinition fish = Level("fish").Picture;
            Assert.That(PictureAudit.Distance(PictureAudit.Thumbnail(fish), PictureAudit.Thumbnail(fish.DeepCopy())), Is.Zero);
            var close = new PictureDefinition(2, 1, new[] { 0, 1 }, new[] { "#ff0000", "#f00a00" });
            Assert.That(PictureAudit.NearestColors(close), Is.LessThan(PictureAudit.MinColorDistance));
            Assert.That(PictureAudit.NearestColors(new PictureDefinition(1, 1, new[] { 0 }, new[] { "#ff0000" })), Is.EqualTo(double.PositiveInfinity));
        }

        // ---- Each level ----

        [TestCaseSource(nameof(Levels))]
        public void TheLevelIsValidAndWonWithoutABooster(string id)
        {
            LevelDefinition level = Level(id);
            Assert.That(LevelValidator.Validate(level).Ok, Is.True, id);
            Assert.That(level.HasStaticTray, Is.True);
            Assert.That(level.Picture.Palette.Length, Is.EqualTo(Enumerable.Range(0, level.Picture.Palette.Length).Count(c => level.CreateBoard().RemainingOf(c) > 0)), "every colour is used");
            Assert.That(PictureAudit.NearestColors(level.Picture), Is.GreaterThanOrEqualTo(PictureAudit.MinColorDistance), "its colours are told apart");
            int games = Plan.Single(p => p.LevelId == id).RandomGames;
            VerifyReport r = LevelVerifier.Verify(level, new VerifyOptions { TimeLimit = TimeSpan.FromMinutes(2), Attempts = 0, RandomGames = games });
            Assert.That(r.ByGreedy, Is.True, r.Message);
            Assert.That(r.WinRate, Is.EqualTo(level.DifficultyMetadata.WinRate), "its difficulty is the one measured");
            Assert.That(level.DifficultyMetadata.RandomGames, Is.EqualTo(games), "over the plan's number of games");
            foreach (int speed in new[] { 1, 3 })
            {
                GameSession s = GameSession.For(level);
                s.SetSpeed(speed);
                Assert.That((CarefulPlayer.Play(s, Dt), s.TrucksOut, s.SlotBoostUsed), Is.EqualTo((GameStatus.Won, 0, false)), $"{id} at {speed}x");
            }
        }

        /// <summary>docs/level-pack/&lt;id&gt;.png shows the level as it is, with the difficulty its file has.</summary>
        [TestCaseSource(nameof(Levels))]
        public void ItsPreviewShowsIt(string id)
        {
            LevelDefinition level = Level(id);
            RgbaImage expected = LevelPreview.Render(level, TestLevels.Themes.Find(level.ThemeId).Visual.BoardColor.ToString());
            RgbaImage shipped = PngCodec.Decode(File.ReadAllBytes(StarterPack.PreviewPath(id)));
            Assert.That((shipped.Width, shipped.Height), Is.EqualTo((expected.Width, expected.Height)));
            Assert.That(shipped.Rgba.SequenceEqual(expected.Rgba), Is.True, "run mechanics build or relabel to draw it");
        }

        [TestCaseSource(nameof(Levels))]
        public void ItsRecordedSolutionStillWinsIt(string id)
        {
            JsonValue saved = Solutions.Items.Single(s => s.Get("levelId").String == id);
            LevelDefinition level = Level(id);
            Assert.That(saved.Get("key").String, Is.EqualTo(LevelVerifier.KeyOf(level)), "recorded for this very level");
            SolutionTap[] taps = saved.Get("taps").Items.Select(t => new SolutionTap((int)t.Items[0].Number, (int)t.Items[1].Number)).ToArray();
            var replay = new SolutionReplay(level, taps);
            Assert.That((replay.Wins, replay.Length), Is.EqualTo((true, (int)saved.Get("steps").Number)));
            Assert.That(new SolutionReplay(level, taps.Take(taps.Length / 2).ToArray()).Wins, Is.False, "half of it does not");
        }

        static JsonValue solutions;
        static JsonValue Solutions => solutions ?? (solutions = JsonParser.Parse(File.ReadAllText(Path.Combine(Folder, "solutions.json"))).Get("levels"));

        [Test]
        public void EveryLevelHasItsSolution() =>
            Assert.That(Solutions.Items.Select(s => s.Get("levelId").String), Is.EqualTo(PlannedIds));

        /// <summary>The source, its settings and seed make the published tray again: nothing in the level came by hand.</summary>
        [TestCaseSource(nameof(Levels))]
        public void ItsSourceMakesTheSameLevel(string id)
        {
            Planned p = Plan.Single(x => x.LevelId == id);
            LevelDraft d = LevelDraft.Reopen(File.ReadAllText(Path.Combine(Folder, id + ".draft.json")));
            if (d.HasStacked || p.MixedCrates > 0)
            {
                d.StartTray();
                if (p.MixedCrates > 0) Assert.That(d.MixCrates(p.MixedCrates), Is.EqualTo(p.MixedCrates));
            }
            else d.Generate();
            Assert.That(LevelVerifier.KeyOf(d.ToDefinition()), Is.EqualTo(LevelVerifier.KeyOf(Level(id))));
        }

        // ---- Old saves ----

        /// <summary>A theme's levels an old player could have: without the small letters l to ü, which came after Task 60's a to k.</summary>
        static List<string> EarlierOf(string themeId) => TestLevels.ClassicOf(themeId).Except(StarterPack.SmallLetterIds).ToList();

        /// <summary>The themes as they were before Task 60.</summary>
        static ThemeSet EarlierThemes() => ThemeSet.Of(TestLevels.Themes.Themes.Select(t => new ThemeDefinition
        {
            ThemeId = t.ThemeId, Name = t.Name, UnlockAfter = t.UnlockAfter, LevelIds = EarlierOf(t.ThemeId),
        }).ToArray()).WithRetired(TestLevels.Themes.Retired);

        static LevelCatalog Catalog(PlayerProgress p, ThemeSet themes = null) =>
            LevelCatalog.For(TestLevels.WithTiers, p, themes ?? TestLevels.Themes, DifficultyTiers.Read(TestLevels.DifficultiesText));

        static PlayerProgress Won(IEnumerable<string> levels)
        {
            var p = new PlayerProgress();
            foreach (string id in levels) p.MarkCompleted(id + "-very-easy");
            return p;
        }

        [Test]
        public void NothingAnOldPlayerHadIsLockedOrLost()
        {
            string[] classic = TestLevels.Themes.Themes.SelectMany(t => EarlierOf(t.ThemeId)).ToArray();
            var random = new Random(60);
            var players = new List<string[]>
            {
                new string[0], new[] { "fish" }, new[] { "fish", "chick" }, TestLevels.ClassicOf("animals").ToArray(), classic,
            };
            for (int k = 0; k < 6; k++) players.Add(TestLevels.Themes.Themes.SelectMany(t => EarlierOf(t.ThemeId).Take(random.Next(95))).ToArray());
            ThemeSet earlier = EarlierThemes();
            foreach (string[] won in players)
            {
                LevelCatalog before = Catalog(Won(won), earlier), now = Catalog(Won(won));
                Assert.That(now.CompletedCount, Is.EqualTo(before.CompletedCount));
                foreach (string id in classic)
                    foreach (string tier in new[] { "-very-easy", "-easy", "-extreme" })
                        Assert.That((now.IsUnlocked(now.IndexOf(id + tier)), now.IsDone(now.IndexOf(id + tier))),
                            Is.EqualTo((before.IsUnlocked(before.IndexOf(id + tier)), before.IsDone(before.IndexOf(id + tier)))), $"{id}{tier} with {won.Length} won");
                for (int t = 0; t < now.Layout.ThemeCount; t++)
                {
                    Assert.That((now.IsThemeUnlocked(t), now.LevelsToUnlock(t)), Is.EqualTo((before.IsThemeUnlocked(t), before.LevelsToUnlock(t))), $"theme {t}");
                    Assert.That(now.CompletedIn(t), Is.EqualTo(before.CompletedIn(t)));
                }
            }
        }

        [Test]
        public void AFinishedPlayersSaveOpensTheNewLevelsAndKeepsEverythingElse()
        {
            PlayerProgress old = Won(TestLevels.Themes.Themes.SelectMany(t => EarlierOf(t.ThemeId)));
            old.SelectedLevelId = "fox-very-easy";
            old.TutorialVersion = 1;
            old.Record(new LevelResult("fish-very-easy", true, 0, 0));
            Assert.That(old.Wallet.TryCredit(1234, "test", null, out _), Is.EqualTo(WalletRefusal.None));
            old.Garage.Add("taxi");
            old.Garage.SelectedSkinId = "taxi";
            old.Achievements.Unlock("themes-1", 1, true);
            string text = ProgressCodec.Write(old);

            ProgressReadResult read = ProgressCodec.Read(text);
            Assert.That(read.Ok, Is.True, read.Problem);
            Assert.That(read.Progress.ContentEquals(old), Is.True, "coins, stars, skins, achievements, the levels won");
            Assert.That(read.SchemaVersion, Is.EqualTo(PlayerProgress.CurrentSchemaVersion), "no new save version for this task");
            LevelCatalog c = Catalog(read.Progress);
            Assert.That(ProgressCodec.Write(read.Progress), Is.EqualTo(text), "opening the catalog changes nothing");
            foreach (string theme in Plan.Select(p => p.ThemeId).Distinct())
            {
                string[] mine = Plan.Where(p => p.ThemeId == theme).Select(p => p.LevelId).ToArray();
                Assert.That(mine.Select(id => c.IsUnlocked(c.IndexOf(id))), Is.EqualTo(mine.Select((id, i) => i == 0)), theme + ": its first new level, and only that");
            }
            // One after another, to the last.
            Assert.That(c.Complete(c.IndexOf("mystery-ladybug")), Is.EqualTo(c.IndexOf("mystery-night-owl")));
            Assert.That(c.IsUnlocked(c.IndexOf("mystery-night-owl")), Is.True);
            Assert.That(c.TierOf(c.IndexOf("mystery-ladybug")), Is.EqualTo(-1), "no difficulties to choose from");
            Assert.That(ProgressCodec.Read(ProgressCodec.Write(read.Progress)).Progress.IsCompleted("mystery-ladybug"), Is.True, "and it is saved");
        }

        // ---- The introductions ----

        [Test]
        public void EachRuleIsIntroducedUntilItIsWonWithOnce()
        {
            Assert.That(MechanicIntros.Introduced, Is.EquivalentTo(Mechanics.All.Select(m => m.Name)), "every mechanic has its text");
            foreach (string m in MechanicIntros.Introduced) Assert.That(MechanicIntros.TextOf(m).Length, Is.InRange(20, 90), m + ": short");
            Assert.That(MechanicIntros.TextOf(null), Is.Null);
            Assert.That(MechanicIntros.TextOf("teleport"), Is.Null);

            LevelRepository repo = TestLevels.Content;
            var p = new PlayerProgress();
            Assert.That(MechanicIntros.NewIn(Level("fish"), repo, p), Is.Null, "a classic level");
            Assert.That(MechanicIntros.NewIn(null, repo, p), Is.Null);
            Assert.That(MechanicIntros.NewIn(Level("mystery-ladybug"), repo, p), Is.EqualTo("mystery"));
            Assert.That(MechanicIntros.NewIn(Level("mystery-ladybug"), repo, p), Is.EqualTo("mystery"), "again until it is won");
            p.MarkCompleted("mystery-ladybug");
            p.MarkCompleted("a-level-no-longer-there");
            Assert.That(MechanicIntros.NewIn(Level("mystery-ladybug"), repo, p), Is.Null);
            Assert.That(MechanicIntros.NewIn(Level("mystery-gumball-jar"), repo, p), Is.Null, "in another theme too");
            Assert.That(MechanicIntros.NewIn(Level("crates-bumble-bee"), repo, p), Is.EqualTo("multiColor"));

            // Two rules at once: the one still unknown.
            LevelDefinition both = Level("crossing-parking-barrier");
            Assert.That(MechanicIntros.NewIn(both, repo, p), Is.EqualTo(both.Rules.Mechanics[0]));
            p.MarkCompleted("keys-little-garage");
            Assert.That(MechanicIntros.NewIn(both, repo, p), Is.EqualTo("roads"));
            p.MarkCompleted("roads-toll-booth");
            Assert.That(MechanicIntros.NewIn(both, repo, p), Is.Null);
        }

        // ---- Mixing crates ----

        [Test]
        public void MixingCratesKeepsEveryTruckAndStopsWhenNoneAreLeft()
        {
            LevelDraft d = LevelDraft.Reopen(File.ReadAllText(Path.Combine(Folder, "crates-bumble-bee.draft.json")));
            d.StartTray();
            int[] trucks = Enumerable.Range(0, d.ToDefinition().Picture.Palette.Length).Select(c => d.ToDefinition().Tray.TrucksOf(c)).ToArray();
            int crates = d.ToDefinition().Tray.Columns.Sum(c => c.Length);
            Assert.That(d.MixCrates(0), Is.Zero);
            Assert.That(d.HasMultiColor, Is.False);
            Assert.That(d.MixCrates(2), Is.EqualTo(2));
            LevelDefinition mixed = d.ToDefinition();
            Assert.That(d.HasMultiColor, Is.True);
            Assert.That(mixed.Tray.Columns.Sum(c => c.Length), Is.EqualTo(crates), "two crates swap half their trucks: none added or gone");
            Assert.That(trucks.Select((n, c) => mixed.Tray.TrucksOf(c)), Is.EqualTo(trucks));
            Assert.That(d.MixCrates(1000), Is.LessThan(1000), "it says how many it made");
            Assert.That(LevelValidator.Validate(d.ToDefinition()).Ok, Is.True);
        }
    }
}
