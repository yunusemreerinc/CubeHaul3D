using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using CubeHaul.Gameplay.Economy;
using CubeHaul.Gameplay.Garage;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Gameplay.Roads;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Trucks;
using CubeHaul.Levels;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Task 38 (docs/TRUCK_SKINS.md): the truck skin catalog (skins.json), the player's garage in the save (schema 5),
    /// unlocking (coins once, progress, an achievement) and choosing a skin. A refused unlock pays and changes nothing;
    /// a missing, removed or not owned skin id shows the default; a skin is only a look, so a level plays the same.
    /// </summary>
    public class GarageTests
    {
        static readonly EconomyConfig Prices = EconomyConfig.Default;

        static string SkinsJson => File.ReadAllText(ProjectPaths.Of("Assets/_CubeHaul/Gameplay/Garage/skins.json"));

        /// <summary>A progress with <paramref name="won"/> levels completed at <paramref name="stars"/> stars each.</summary>
        static PlayerProgress Won(int won, int stars = 1)
        {
            var p = new PlayerProgress();
            for (int i = 0; i < won; i++) p.RecordStars("level-" + i, stars);
            p.ResultSequence = won; // one result recorded per level, as the catalog does
            return p;
        }

        /// <summary>The garage over a progress, with the economy on and <paramref name="coins"/> in the wallet.</summary>
        static GarageService Garage(PlayerProgress p, int coins, bool economyOn = true)
        {
            var e = new EconomyService(p, Prices, economyOn);
            p.Wallet = Wallet.Restore(coins, 0, true, new KeyValuePair<string, int>[0]);
            return new GarageService(p, SkinCatalog.Builtin, e);
        }

        // ---- The catalog ----

        [Test]
        public void SkinsJsonIsTheBuiltinCatalog()
        {
            SkinCatalog read = SkinCatalog.Read(SkinsJson, out IReadOnlyList<string> problems);
            Assert.That(problems, Is.Empty);
            Assert.That(read.ContentEquals(SkinCatalog.Builtin), Is.True, "skins.json and SkinCatalog.Builtin say the same");
        }

        [Test]
        public void TheCatalogHasFourToSixModelsAFreeDefaultAndEveryKindOfUnlock()
        {
            SkinCatalog c = SkinCatalog.Builtin;
            Assert.That(c.Count, Is.InRange(4, 6));
            Assert.That(c.Skins.Select(s => s.Model).Distinct().Count(), Is.EqualTo(c.Count), "a different model each");
            Assert.That(c.Skins.Select(s => s.Model), Is.SubsetOf(TruckModels.All));
            Assert.That(c.Default.Id, Is.EqualTo("classic"));
            Assert.That(c.Default.IsFree, Is.True);
            Assert.That(c.Default.Model, Is.EqualTo(TruckModels.Classic));
            Assert.That(c.Skins.Count(s => s.IsFree), Is.EqualTo(1), "only the default is free");
            foreach (SkinUnlockKind kind in new[] { SkinUnlockKind.Coins, SkinUnlockKind.LevelsCompleted, SkinUnlockKind.Stars, SkinUnlockKind.PerfectLevels })
                Assert.That(c.Skins.Any(s => s.Unlock == kind), Is.True, kind + ": coins, progress and an achievement");
            foreach (TruckSkinDefinition s in c.Skins)
                Assert.That(SkinCatalog.IsValidId(s.Id), Is.True, s.Id);
        }

        [Test]
        public void ASkinIsOnlyALook()
        {
            // Nothing a skin holds can reach the rules: no capacity, speed, route or size of its own.
            string[] properties = typeof(TruckSkinDefinition).GetProperties(BindingFlags.Public | BindingFlags.Instance).Select(p => p.Name).OrderBy(n => n).ToArray();
            Assert.That(properties, Is.EqualTo(new[] { "Amount", "Id", "IsFree", "Model", "Name", "Unlock" }));
        }

        [TestCase("\"model\": \"mini\", \"unlock\"", "\"model\": \"mini\", \"capacity\": 2, \"unlock\"", "unknown field \"capacity\"")]
        [TestCase("\"model\": \"mini\", \"unlock\"", "\"model\": \"mini\", \"speed\": 1.5, \"unlock\"", "unknown field \"speed\"")]
        [TestCase("\"model\": \"mini\", \"unlock\"", "\"model\": \"mini\", \"hitbox\": 1, \"unlock\"", "unknown field \"hitbox\"")]
        [TestCase("\"kind\": \"coins\", \"amount\": 150", "\"kind\": \"coins\", \"amount\": 150, \"route\": \"short\"", "unknown unlock field \"route\"")]
        [TestCase("\"id\": \"mini\"", "\"id\": \"classic\"", "skin \"classic\" twice")]
        [TestCase("\"id\": \"mini\"", "\"id\": \"Mini Truck\"", "not a skin id")]
        [TestCase("\"model\": \"mini\"", "\"model\": \"tank\"", "unknown model \"tank\"")]
        [TestCase("\"kind\": \"coins\", \"amount\": 150", "\"kind\": \"gems\", \"amount\": 150", "unknown unlock kind \"gems\"")]
        [TestCase("\"kind\": \"coins\", \"amount\": 150", "\"kind\": \"coins\"", "amount must be 1 to")]
        [TestCase("\"kind\": \"coins\", \"amount\": 150", "\"kind\": \"coins\", \"amount\": 0", "amount must be 1 to")]
        [TestCase("\"kind\": \"coins\", \"amount\": 150", "\"kind\": \"coins\", \"amount\": 1.5", "amount must be 1 to")]
        [TestCase("\"unlock\": { \"kind\": \"free\" }", "\"unlock\": { \"kind\": \"free\", \"amount\": 3 }", "a free skin has no amount")]
        [TestCase("\"defaultSkinId\": \"classic\"", "\"defaultSkinId\": \"mini\"", "must be free")]
        [TestCase("\"defaultSkinId\": \"classic\"", "\"defaultSkinId\": \"rocket\"", "is not in the list")]
        [TestCase("\"defaultSkinId\": \"classic\"", "\"defaultId\": \"classic\"", "no defaultSkinId")]
        [TestCase("\"schemaVersion\": 1", "\"schemaVersion\": 2", "schemaVersion must be 1")]
        [TestCase("\"name\": \"City Mini\"", "\"name\": \" \"", "no name")]
        public void ABrokenCatalogIsNotUsed(string from, string to, string problem)
        {
            string text = SkinsJson;
            Assert.That(text, Does.Contain(from));
            SkinCatalog read = SkinCatalog.Read(text.Replace(from, to), out IReadOnlyList<string> problems);
            Assert.That(read, Is.Null);
            Assert.That(string.Join("\n", problems), Does.Contain(problem));
        }

        [Test]
        public void AnUnknownSkinIdIsTheDefault()
        {
            SkinCatalog c = SkinCatalog.Builtin;
            Assert.That(c.Resolve("mini").Id, Is.EqualTo("mini"));
            foreach (string id in new[] { null, "", "rocket", "MINI" })
            {
                Assert.That(c.Find(id), Is.Null, id);
                Assert.That(c.Resolve(id), Is.SameAs(c.Default), id ?? "null");
            }
        }

        // ---- Owning and unlocking ----

        [Test]
        public void ANewPlayerOwnsTheDefaultAndDrivesIt()
        {
            var g = new GarageService(new PlayerProgress(), SkinCatalog.Builtin);
            Assert.That(g.Equipped.Id, Is.EqualTo("classic"));
            Assert.That(g.Owned.Select(s => s.Id), Is.EqualTo(new[] { "classic" }));
            Assert.That(g.IsOwned("classic"), Is.True);
            Assert.That(g.CheckUnlock("classic"), Is.EqualTo(SkinRefusal.AlreadyOwned));
            Assert.That(g.State.OwnedSkinIds, Is.Empty, "the free default is not written down");
            SkinStatus s = g.StatusOf("classic");
            Assert.That((s.Owned, s.Equipped, s.Have, s.Need), Is.EqualTo((true, true, 0, 0)));
        }

        [Test]
        public void ASkinForCoinsIsPaidOnceAndARefusalPaysNothing()
        {
            PlayerProgress p = Won(1);
            GarageService g = Garage(p, 100);
            int changed = 0;
            g.Changed += _ => changed++;

            // 100 coins, 150 needed: refused, nothing paid, nothing owned.
            SkinStatus before = g.StatusOf("mini");
            Assert.That((before.Owned, before.UnlockRefusal, before.Have, before.Need), Is.EqualTo((false, SkinRefusal.NotEnoughCoins, 100, 150)));
            SkinUnlock refused = g.Unlock("mini");
            Assert.That((refused.Ok, refused.Refusal, refused.Transaction), Is.EqualTo((false, SkinRefusal.NotEnoughCoins, (CoinTransaction)null)));
            Assert.That((p.Wallet.Balance, p.Wallet.TransactionSequence, g.IsOwned("mini"), changed), Is.EqualTo((100, 0, false, 0)));
            Assert.That(g.Economy.Journal, Is.Empty);

            // 160 coins: paid once.
            p.Wallet.TryCredit(60, "test", null, out _);
            Assert.That(g.TryUnlock("mini", out SkinUnlock ok), Is.True);
            Assert.That((ok.Skin.Id, ok.Transaction.Amount, ok.Transaction.Subject, ok.Transaction.Kind), Is.EqualTo(("mini", 150, "skin-mini", CoinTransactionKind.Spend)));
            Assert.That((p.Wallet.Balance, g.IsOwned("mini"), changed), Is.EqualTo((10, true, 1)));
            Assert.That(p.Garage.OwnedSkinIds, Is.EqualTo(new[] { "mini" }));
            Assert.That(g.Equipped.Id, Is.EqualTo("classic"), "unlocking does not choose it");

            // Again: owned already, nothing paid.
            Assert.That(g.Unlock("mini").Refusal, Is.EqualTo(SkinRefusal.AlreadyOwned));
            Assert.That((p.Wallet.Balance, p.Wallet.TransactionSequence, changed), Is.EqualTo((10, 2, 1)));
            Assert.That(g.Economy.Journal.Count, Is.EqualTo(1));
        }

        [Test]
        public void CoinsHeldByABoosterUnderWayCannotBuyASkin()
        {
            PlayerProgress p = Won(1);
            GarageService g = Garage(p, 160);
            CoinPurchase held = g.Economy.Begin(EconomyProducts.Shuffle); // 20 held: 140 free
            Assert.That(held.Ok, Is.True);
            Assert.That(g.Unlock("mini").Refusal, Is.EqualTo(SkinRefusal.NotEnoughCoins));
            held.Cancel();
            Assert.That(g.Unlock("mini").Ok, Is.True);
            Assert.That(p.Wallet.Balance, Is.EqualTo(10));
        }

        [Test]
        public void WithTheEconomyOffASkinForCoinsCannotBeBought()
        {
            foreach (bool withEconomy in new[] { true, false })
            {
                PlayerProgress p = Won(1);
                p.Wallet = Wallet.Restore(1000, 0, true, new KeyValuePair<string, int>[0]);
                var g = withEconomy ? new GarageService(p, SkinCatalog.Builtin, new EconomyService(p, Prices, false)) : new GarageService(p, SkinCatalog.Builtin);
                SkinUnlock r = g.Unlock("electric");
                Assert.That(r.Refusal, Is.EqualTo(SkinRefusal.CoinsUnavailable), "economy off or none");
                Assert.That((p.Wallet.Balance, p.Wallet.TransactionSequence, g.IsOwned("electric")), Is.EqualTo((1000, 0, false)));
                Assert.That(g.StatusOf("electric").Have, Is.Zero, "no coins to show");
            }
        }

        [Test]
        public void ASkinForProgressUnlocksWhenThePlayerIsThereAndCostsNothing()
        {
            // Retro: 10 levels completed.
            PlayerProgress p = Won(9);
            GarageService g = Garage(p, 500);
            Assert.That(g.Unlock("retro").Refusal, Is.EqualTo(SkinRefusal.NotEarnedYet));
            SkinStatus s = g.StatusOf("retro");
            Assert.That((s.Have, s.Need), Is.EqualTo((9, 10)));
            p.RecordStars("level-9", 1);
            Assert.That(g.Unlock("retro").Ok, Is.True);
            Assert.That((p.Wallet.Balance, p.Wallet.TransactionSequence), Is.EqualTo((500, 0)), "no coins");
        }

        [Test]
        public void StarsAndPerfectLevelsCountTheBestStarsOfEveryLevel()
        {
            // 14 levels at 3 stars and one won before stars were measured (it counts 1 star, never 3).
            PlayerProgress p = Won(14, 3);
            p.MarkCompleted("legacy");
            GarageService g = Garage(p, 0);
            Assert.That(g.CountOf(SkinUnlockKind.Stars), Is.EqualTo(43));
            Assert.That(g.CountOf(SkinUnlockKind.PerfectLevels), Is.EqualTo(14));
            Assert.That(g.CountOf(SkinUnlockKind.LevelsCompleted), Is.EqualTo(15));
            Assert.That(g.Unlock("offroad").Refusal, Is.EqualTo(SkinRefusal.NotEarnedYet), "45 stars");
            Assert.That(g.Unlock("hauler").Refusal, Is.EqualTo(SkinRefusal.NotEarnedYet), "15 perfect levels");
            p.RecordStars("legacy", 3);
            Assert.That(g.CountOf(SkinUnlockKind.Stars), Is.EqualTo(45));
            Assert.That(g.Unlock("offroad").Ok, Is.True);
            Assert.That(g.Unlock("hauler").Ok, Is.True);
        }

        [Test]
        public void UnlockEarnedTakesEveryConditionMetButNeverCoins()
        {
            PlayerProgress p = Won(15, 3);
            GarageService g = Garage(p, 10_000);
            IReadOnlyList<TruckSkinDefinition> earned = g.UnlockEarned();
            Assert.That(earned.Select(s => s.Id), Is.EqualTo(new[] { "retro", "offroad", "hauler" }));
            Assert.That(g.IsOwned("mini") || g.IsOwned("electric"), Is.False, "coins are spent only when asked");
            Assert.That(p.Wallet.Balance, Is.EqualTo(10_000));
            Assert.That(g.UnlockEarned(), Is.Empty, "once");
        }

        // ---- Choosing ----

        [Test]
        public void OnlyAnOwnedSkinCanBeChosen()
        {
            PlayerProgress p = Won(1);
            GarageService g = Garage(p, 1000);
            int changed = 0;
            g.Changed += _ => changed++;
            Assert.That(g.Equip("mini"), Is.EqualTo(SkinRefusal.NotOwned));
            Assert.That(g.Equip("rocket"), Is.EqualTo(SkinRefusal.UnknownSkin));
            Assert.That((p.Garage.SelectedSkinId, g.EquippedId, changed), Is.EqualTo(((string)null, "classic", 0)));

            Assert.That(g.Unlock("mini").Ok, Is.True);
            Assert.That(g.Equip("mini"), Is.EqualTo(SkinRefusal.None));
            Assert.That((p.Garage.SelectedSkinId, g.EquippedId, changed), Is.EqualTo(("mini", "mini", 2)));
            Assert.That(g.StatusOf("mini").Equipped, Is.True);
            Assert.That(g.StatusOf("classic").Equipped, Is.False);
            Assert.That(g.Equip("mini"), Is.EqualTo(SkinRefusal.None));
            Assert.That(changed, Is.EqualTo(2), "choosing it again changes nothing");
            Assert.That(g.Equip("classic"), Is.EqualTo(SkinRefusal.None), "the default is always there");
            Assert.That(g.EquippedId, Is.EqualTo("classic"));
        }

        [TestCase("rocket", "rocket", Description = "a skin this version does not know (removed, or from a newer catalog)")]
        [TestCase("mini", null, Description = "a skin not owned (an edited or older save)")]
        [TestCase("", null, Description = "nothing chosen")]
        public void AMissingOrNotOwnedChoiceShowsTheDefault(string selected, string owned)
        {
            var p = new PlayerProgress { Garage = GarageState.Restore(owned != null ? new[] { owned } : new string[0], selected) };
            var g = new GarageService(p, SkinCatalog.Builtin);
            Assert.That(g.Equipped, Is.SameAs(SkinCatalog.Builtin.Default));
            // The save keeps what it holds (the skin may come back), and a real choice replaces it.
            Assert.That(p.Garage.SelectedSkinId, Is.EqualTo(string.IsNullOrEmpty(selected) ? null : selected));
            Assert.That(g.Equip("classic"), Is.EqualTo(SkinRefusal.None));
            Assert.That(p.Garage.SelectedSkinId, Is.EqualTo("classic"));
        }

        [Test]
        public void ARemovedSkinIsKeptAndComesBackOwned()
        {
            var p = new PlayerProgress { Garage = GarageState.Restore(new[] { "mini" }, "mini") };
            var without = new SkinCatalog(SkinCatalog.Builtin.Skins.Where(s => s.Id != "mini"), "classic");
            Assert.That(new GarageService(p, without).EquippedId, Is.EqualTo("classic"));
            PlayerProgress read = ProgressCodec.Read(ProgressCodec.Write(p)).Progress;
            Assert.That(read.Garage.OwnedSkinIds, Is.EqualTo(new[] { "mini" }));
            Assert.That(new GarageService(read, SkinCatalog.Builtin).EquippedId, Is.EqualTo("mini"));
        }

        // ---- The save (schema 5) ----

        [Test]
        public void TheSaveKeepsTheGarage()
        {
            PlayerProgress p = Won(10);
            GarageService g = Garage(p, 200);
            Assert.That(g.Unlock("mini").Ok, Is.True);
            Assert.That(g.Unlock("retro").Ok, Is.True);
            Assert.That(g.Equip("retro"), Is.EqualTo(SkinRefusal.None));
            string text = ProgressCodec.Write(p);
            StringAssert.Contains("\"schemaVersion\": " + PlayerProgress.CurrentSchemaVersion, text);
            StringAssert.Contains("\"garage\": { \"ownedSkinIds\": [\"mini\", \"retro\"], \"selectedSkinId\": \"retro\" }", text);
            StringAssert.Contains("\"balance\": 50", text);
            ProgressReadResult read = ProgressCodec.Read(text);
            Assert.That(read.Ok, Is.True, read.Problem);
            Assert.That(read.Progress.ContentEquals(p), Is.True);
            Assert.That(read.Progress.Clone().ContentEquals(p), Is.True);
            Assert.That(ProgressCodec.Write(read.Progress), Is.EqualTo(text));
            Assert.That(new GarageService(read.Progress, SkinCatalog.Builtin).EquippedId, Is.EqualTo("retro"));

            // Nothing chosen, nothing owned: written as such.
            StringAssert.Contains("\"garage\": { \"ownedSkinIds\": [], \"selectedSkinId\": null }", ProgressCodec.Write(new PlayerProgress()));
        }

        [TestCase("\"selectedSkinId\": \"retro\"", "\"selectedSkinId\": \"mini\"", "checksum")]
        [TestCase("[\"mini\", \"retro\"]", "[\"mini\", \"retro\", \"electric\"]", "checksum")]
        [TestCase("[\"mini\", \"retro\"]", "[\"mini\", \"mini\"]", "listed twice")]
        [TestCase("[\"mini\", \"retro\"]", "[\"mini\", \"\"]", "not a non-empty string")]
        [TestCase("[\"mini\", \"retro\"]", "[\"mini\", 7]", "not a non-empty string")]
        [TestCase("[\"mini\", \"retro\"]", "\"mini\"", "no garage ownedSkinIds list")]
        [TestCase("\"selectedSkinId\": \"retro\"", "\"selectedSkinId\": \"\"", "selectedSkinId is empty")]
        [TestCase("\"selectedSkinId\": \"retro\"", "\"selectedSkinId\": 3", "no valid garage selectedSkinId")]
        [TestCase("\"selectedSkinId\": \"retro\"", "\"chosen\": \"retro\"", "no valid garage selectedSkinId")]
        [TestCase("\"garage\": {", "\"trucks\": {", "no garage object")]
        public void AnEditedOrBrokenGarageIsNotUsed(string from, string to, string problem)
        {
            PlayerProgress p = Won(10);
            GarageService g = Garage(p, 200);
            g.Unlock("mini");
            g.Unlock("retro");
            g.Equip("retro");
            string text = ProgressCodec.Write(p);
            Assert.That(text, Does.Contain(from));
            ProgressReadResult read = ProgressCodec.Read(text.Replace(from, to));
            Assert.That(read.Status, Is.EqualTo(ProgressReadStatus.Corrupt));
            StringAssert.Contains(problem, read.Problem);
        }

        [Test]
        public void TheGarageCountsInTheChecksumFromSchema5()
        {
            string[] ids = { "a" };
            var w = new Wallet();
            GarageState garage = GarageState.Restore(new[] { "mini" }, "mini");
            Assert.That(ProgressCodec.Checksum(4, "a", ids, 1, null, 1, w, garage), Is.EqualTo(ProgressCodec.Checksum(4, "a", ids, 1, null, 1, w)), "not before schema 5");
            Assert.That(ProgressCodec.Checksum(5, "a", ids, 1, null, 1, w, garage), Is.Not.EqualTo(ProgressCodec.Checksum(5, "a", ids, 1, null, 1, w)));
            Assert.That(ProgressCodec.Checksum(5, "a", ids, 1, null, 1, w, garage),
                Is.Not.EqualTo(ProgressCodec.Checksum(5, "a", ids, 1, null, 1, w, GarageState.Restore(new[] { "mini" }, null))));
        }

        [Test]
        public void AnOlderSaveReadsWithTheDefaultTruckAndKeepsEverything()
        {
            // A schema 4 save (Task 37): coins and stars, no garage.
            var stars = new[] { new KeyValuePair<string, int>("a", 3) };
            Wallet w = Wallet.Restore(130, 2, true, stars);
            string v4 = "{\n  \"format\": \"cubehaul.progress\",\n  \"schemaVersion\": 4,\n  \"selectedLevelId\": \"b\",\n" +
                        "  \"completedLevelIds\": [\"a\"],\n  \"tutorialVersion\": 1,\n  \"bestStars\": { \"a\": 3 },\n  \"resultSequence\": 1,\n" +
                        "  \"wallet\": { \"balance\": 130, \"transactionSequence\": 2, \"starterGranted\": true, \"rewardedStars\": { \"a\": 3 } },\n" +
                        "  \"checksum\": \"" + ProgressCodec.Checksum(4, "b", new[] { "a" }, 1, stars, 1, w) + "\"\n}\n";
            ProgressReadResult read = ProgressCodec.Read(v4);
            Assert.That(read.Ok, Is.True, read.Problem);
            Assert.That(read.SchemaVersion, Is.EqualTo(4));
            PlayerProgress p = read.Progress;
            Assert.That((p.SelectedLevelId, p.CompletedCount, p.BestStars("a"), p.Wallet.Balance, p.Wallet.TransactionSequence), Is.EqualTo(("b", 1, 3, 130, 2)), "nothing lost");
            Assert.That((p.Garage.OwnedSkinIds.Count, p.Garage.SelectedSkinId), Is.EqualTo((0, (string)null)), "an empty garage");
            Assert.That(new GarageService(p, SkinCatalog.Builtin).EquippedId, Is.EqualTo("classic"));
            // Written again in this version, the same content.
            string now = ProgressCodec.Write(p);
            StringAssert.Contains("\"schemaVersion\": " + PlayerProgress.CurrentSchemaVersion, now);
            Assert.That(ProgressCodec.Read(now).Progress.ContentEquals(p), Is.True);
        }

        // ---- The same game whatever the truck ----

        /// <summary>Every truck's pose, each frame, and how the level ended.</summary>
        static string Trace(LevelDefinition level)
        {
            var s = GameSession.For(level);
            s.SetSpeed(3);
            var sb = new StringBuilder();
            for (int f = 0; f < 400_000 && !s.IsOver; f++)
            {
                CarefulPlayer.Act(s);
                s.Advance(1.0 / 60);
                if (f % 15 != 0) continue;
                sb.Append(f).Append(':');
                foreach (TruckMotion m in s.Fleet.OnRoad)
                {
                    PointD at = m.Pose();
                    sb.Append(at.X.ToString("R")).Append(',').Append(at.Y.ToString("R")).Append(',').Append(m.Angle.ToString("R")).Append(m.CargoVisible ? "+" : "-").Append(';');
                }
                sb.Append('\n');
            }
            return $"{s.Game.Status} {s.Frames} {s.Game.Board.Remaining}\n{sb}";
        }

        [Test]
        public void EveryLevelPlaysTheSameWhicheverSkinIsChosen()
        {
            LevelDefinition level = TestLevels.Content.LevelIds.Select(TestLevels.Content.Get).OrderBy(l => l.Picture.CubeCount).First();
            string classic = null;
            foreach (TruckSkinDefinition skin in SkinCatalog.Builtin.Skins)
            {
                // The player owns and drives this skin; the game is made from the level alone.
                PlayerProgress p = Won(20, 3);
                GarageService g = Garage(p, 10_000);
                if (!g.IsOwned(skin.Id)) Assert.That(g.Unlock(skin.Id).Ok, Is.True, skin.Id);
                Assert.That(g.Equip(skin.Id), Is.EqualTo(SkinRefusal.None));
                Assert.That(g.EquippedId, Is.EqualTo(skin.Id));
                string trace = Trace(level);
                StringAssert.StartsWith("Won", trace, skin.Id);
                if (classic == null) classic = trace;
                else Assert.That(trace, Is.EqualTo(classic), skin.Id + " plays exactly as the classic truck");
            }
        }
    }
}
