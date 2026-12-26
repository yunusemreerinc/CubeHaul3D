using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CubeHaul.Gameplay.Economy;
using CubeHaul.Gameplay.Hints;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Gameplay.Shuffle;
using CubeHaul.Gameplay.Undo;
using CubeHaul.Gameplay.Wild;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Task 37 (docs/ECONOMY.md): the offline coin economy. The balance never goes below 0 or overflows; a reward is paid
    /// once (a double callback, a replay without a new star, a reconcile, a restart all pay nothing more); a purchase is
    /// paid only once its action happened and a refused or cancelled one pays nothing; coins live in the progress save
    /// (schema 4), so a failed save never splits them from the win; an older save keeps everything and is not paid for
    /// afterwards; off (classic play) nothing changes.
    /// </summary>
    public class EconomyTests
    {
        static readonly EconomyConfig Config = EconomyConfig.Default;

        static LevelCatalog Catalog(PlayerProgress progress, params string[] ids) =>
            new LevelCatalog(ids.Select(id => new LevelInfo(id, "default", id)).ToList(), progress ?? new PlayerProgress());

        static LevelResult Win(string id, int help = 0) => new LevelResult(id, true, hints: help);

        /// <summary>An open economy over a new player's progress on these levels.</summary>
        static EconomyService Open(LevelCatalog catalog)
        {
            var e = new EconomyService(catalog.Progress, Config, true);
            Assert.That(e.Open(), Is.True);
            return e;
        }

        /// <summary>Storage whose writes fail while <see cref="Fail"/> is on (a full disk).</summary>
        sealed class FailingStorage : IProgressStorage
        {
            public readonly MemoryProgressStorage Inner = new MemoryProgressStorage();
            public bool Fail;
            public string ReadMain() => Inner.ReadMain();
            public string ReadBackup() => Inner.ReadBackup();
            public string ReadTemp() => Inner.ReadTemp();
            public void KeepAside(string text) => Inner.KeepAside(text);

            public void Write(string text, Func<string, bool> isUsable)
            {
                if (Fail) throw new IOException("disk full");
                Inner.Write(text, isUsable);
            }
        }

        // ---- The config ----

        [Test]
        public void TheConfigFileHoldsTheDraftValues()
        {
            EconomyConfig file = EconomyConfig.Read(File.ReadAllText(ProjectPaths.Of("Assets/_CubeHaul/Gameplay/Economy/economy.json")), out var problems);
            Assert.That(problems, Is.Empty);
            Assert.That(file, Is.Not.Null);
            Assert.That(file.ContentEquals(EconomyConfig.Default), Is.True, "economy.json and EconomyConfig.Default are the same draft");
            Assert.That(EconomyProducts.All.Select(Config.PriceOf), Is.EqualTo(new[] { 10, 5, 30, 20, 25 }));
            Assert.That((Config.StartingCoins, Config.FirstWinCoins, Config.SecondStarCoins, Config.ThirdStarCoins), Is.EqualTo((100, 20, 10, 15)));
            Assert.That(Config.DailyCoins, Is.EqualTo(30), "a day's first Daily Puzzle win (Task 51)");
            Assert.That(Enumerable.Range(0, 7).Select(Config.Calendar.CoinsAt), Is.EqualTo(new[] { 10, 15, 20, 25, 30, 35, 50 }), "the daily gifts (Task 52)");
            Assert.That(Config.MaxCoinsPerLevel, Is.EqualTo(45));
            Assert.That(EconomyProducts.All.Select(EconomyProducts.NameOf), Is.EqualTo(new[] { "Hint", "Undo", "Wild Truck", "Shuffle", "+1 Slot" }));
        }

        const string Good = "{\"format\":\"cubehaul.economy\",\"schemaVersion\":1,\"prices\":{\"hint\":1,\"undo\":2,\"wild-truck\":3,\"shuffle\":4,\"add-slot\":5}," +
                            "\"rewards\":{\"starting\":6,\"firstWin\":7,\"secondStar\":8,\"thirdStar\":9}}";

        [Test]
        public void AConfigIsReadWithItsValues()
        {
            EconomyConfig c = EconomyConfig.Read(Good, out var problems);
            Assert.That(problems, Is.Empty);
            Assert.That(EconomyProducts.All.Select(c.PriceOf), Is.EqualTo(new[] { 1, 2, 3, 4, 5 }));
            Assert.That(Enumerable.Range(0, 5).Select(c.CoinsForStar), Is.EqualTo(new[] { 0, 7, 8, 9, 0 }));
            Assert.That(c.StartingCoins, Is.EqualTo(6));
            Assert.That(c.DailyCoins, Is.EqualTo(0), "a file from before Task 51 pays nothing for a day");
            Assert.That(EconomyConfig.Read(Good.Replace("\"thirdStar\":9", "\"thirdStar\":9,\"daily\":12"), out _).DailyCoins, Is.EqualTo(12));
        }

        [TestCase("\"hint\":1,", "\"hint\":-1,", "price of hint")]
        [TestCase("\"hint\":1,", "\"hint\":1.5,", "price of hint")]
        [TestCase("\"hint\":1,", "\"hint\":1000001,", "price of hint")]
        [TestCase("\"hint\":1,", "\"hint\":\"1\",", "price of hint")]
        [TestCase("\"hint\":1,", "", "no price for \"hint\"")]
        [TestCase("\"hint\":1,", "\"hint\":1,\"gems\":5,", "unknown product \"gems\"")]
        [TestCase("\"starting\":6,", "\"starting\":-6,", "reward starting")]
        [TestCase("\"starting\":6,", "", "no reward \"starting\"")]
        [TestCase("\"starting\":6,", "\"starting\":6,\"weekly\":5,", "unknown reward \"weekly\"")]
        [TestCase("\"starting\":6,", "\"starting\":6,\"daily\":-5,", "reward daily")]
        [TestCase("\"schemaVersion\":1", "\"schemaVersion\":2", "schemaVersion")]
        [TestCase("cubehaul.economy", "cubehaul.other", "not a CubeHaul economy config")]
        public void ABadConfigIsRefused(string from, string to, string problem)
        {
            Assert.That(EconomyConfig.Read(Good.Replace(from, to), out var problems), Is.Null);
            Assert.That(problems.Any(p => p.Contains(problem)), Is.True, string.Join("; ", problems));
        }

        [Test]
        public void NoNegativePriceOrUnknownProductIsAccepted()
        {
            var prices = EconomyProducts.All.ToDictionary(p => p, p => 1);
            Assert.That(new EconomyConfig(prices, 0, 0, 0, 0).PriceOf(EconomyProducts.Hint), Is.EqualTo(1));
            prices[EconomyProducts.Undo] = -1;
            Assert.Throws<ArgumentOutOfRangeException>(() => new EconomyConfig(prices, 0, 0, 0, 0));
            prices[EconomyProducts.Undo] = 1;
            Assert.Throws<ArgumentOutOfRangeException>(() => new EconomyConfig(prices, -1, 0, 0, 0));
            prices["gems"] = 1;
            Assert.Throws<ArgumentException>(() => new EconomyConfig(prices, 0, 0, 0, 0));
            prices.Remove("gems");
            prices.Remove(EconomyProducts.Shuffle);
            Assert.Throws<ArgumentException>(() => new EconomyConfig(prices, 0, 0, 0, 0), "every product needs a price");
            Assert.Throws<ArgumentException>(() => Config.PriceOf("gems"));
            Assert.That(Config.TryPriceOf("gems", out _), Is.False);
            Assert.That(EconomyProducts.IsKnown(null), Is.False);
            var e = new EconomyService(new PlayerProgress(), Config, true);
            Assert.That(e.Check("gems"), Is.EqualTo(PurchaseRefusal.UnknownProduct));
            Assert.That(e.Begin("gems").Commit(), Is.False);
        }

        // ---- The wallet ----

        [Test]
        public void TheBalanceNeverGoesNegativeOrOverflows()
        {
            var w = new Wallet();
            Assert.That(w.TryDebit(1, "hint", out CoinTransaction none), Is.EqualTo(WalletRefusal.NotEnoughCoins));
            Assert.That((w.Balance, w.TransactionSequence, none), Is.EqualTo((0, 0, (CoinTransaction)null)), "nothing changed");
            Assert.That(w.TryCredit(-5, "x", null, out _), Is.EqualTo(WalletRefusal.NegativeAmount));
            Assert.That(w.TryDebit(-5, "x", out _), Is.EqualTo(WalletRefusal.NegativeAmount), "a negative cost would add coins");
            Assert.That(w.Balance, Is.Zero);

            Wallet full = Wallet.Restore(int.MaxValue - 5, 3, true, null);
            Assert.That(full.TryCredit(10, "a", null, out _), Is.EqualTo(WalletRefusal.Overflow));
            Assert.That((full.Balance, full.TransactionSequence), Is.EqualTo((int.MaxValue - 5, 3)), "nothing changed");
            Assert.That(full.TryCredit(5, "a", null, out CoinTransaction t), Is.EqualTo(WalletRefusal.None));
            Assert.That((full.Balance, t.BalanceAfter, t.Id), Is.EqualTo((int.MaxValue, int.MaxValue, "tx-000004-grant-a")));
            Assert.That(full.TryDebit(int.MaxValue, "add-slot", out CoinTransaction all), Is.EqualTo(WalletRefusal.None));
            Assert.That((full.Balance, all.Kind, all.Amount), Is.EqualTo((0, CoinTransactionKind.Spend, int.MaxValue)));
            Assert.Throws<ArgumentOutOfRangeException>(() => Wallet.Restore(-1, 0, false, null));
        }

        [Test]
        public void EveryTransactionHasItsOwnId()
        {
            string[] levels = { "a", "b", "c" };
            var catalog = Catalog(null, levels);
            EconomyService e = Open(catalog);
            for (int i = 0; i < 3; i++) catalog.Complete(i, Win(levels[i]));
            foreach (string id in levels) e.Reward(id);
            for (int i = 0; i < 6; i++) Assert.That(e.TryBuy(EconomyProducts.Undo, out _), Is.True);
            var ids = e.Journal.Select(t => t.Id).ToList();
            Assert.That(ids.Count, Is.EqualTo(10));
            Assert.That(ids.Distinct().Count(), Is.EqualTo(10));
            Assert.That(ids[0], Is.EqualTo("tx-000001-grant-starting"));
            Assert.That(ids[1], Is.EqualTo("tx-000002-grant-a"));
            Assert.That(ids.Last(), Is.EqualTo("tx-000010-spend-undo"));
            Assert.That(e.Wallet.TransactionSequence, Is.EqualTo(10));
            // The count is saved, so ids go on after a reload and never repeat in a save.
            PlayerProgress reloaded = ProgressCodec.Read(ProgressCodec.Write(catalog.Progress)).Progress;
            var again = new EconomyService(reloaded, Config, true);
            Assert.That(again.TryBuy(EconomyProducts.Undo, out CoinPurchase p), Is.True);
            Assert.That(p.Transaction.Id, Is.EqualTo("tx-000011-spend-undo"));
        }

        // ---- Off: classic play ----

        [Test]
        public void OffEverythingIsFreeAndTheWalletIsUntouched()
        {
            var catalog = Catalog(null, "a", "b");
            var e = new EconomyService(catalog.Progress, Config, false);
            string before = ProgressCodec.Write(catalog.Progress);
            Assert.That(e.Open(), Is.False);
            foreach (string product in EconomyProducts.All)
            {
                Assert.That((e.PriceOf(product), e.CanAfford(product)), Is.EqualTo((0, true)), product);
                Assert.That(e.TryBuy(product, out CoinPurchase p), Is.True);
                Assert.That(p.Transaction, Is.Null);
            }
            Assert.That(ProgressCodec.Write(catalog.Progress), Is.EqualTo(before), "no coins, no transaction, nothing given");
            catalog.Complete(0, Win("a"));
            Assert.That(e.Reward("a").Paid, Is.False);
            Assert.That(e.Reconcile(), Is.Zero);
            Assert.That((e.Balance, e.Wallet.TransactionSequence, e.Wallet.StarterGranted, e.Wallet.RewardedStars("a")), Is.EqualTo((0, 0, false, 0)));
            Assert.That(e.Journal, Is.Empty);
        }

        [Test]
        public void TheStartingCoinsAreGivenOnce()
        {
            var catalog = Catalog(null, "a");
            EconomyService e = Open(catalog);
            Assert.That(e.Balance, Is.EqualTo(100));
            Assert.That(e.Open(), Is.False, "once");
            var reloaded = new EconomyService(ProgressCodec.Read(ProgressCodec.Write(catalog.Progress)).Progress, Config, true);
            Assert.That(reloaded.Open(), Is.False, "and not again after a restart");
            Assert.That(reloaded.Balance, Is.EqualTo(100));
        }

        // ---- Rewards ----

        [Test]
        public void ADoubleRewardCallbackPaysOnce()
        {
            var catalog = Catalog(null, "a", "b");
            EconomyService e = Open(catalog);
            LevelResult r = Win("a");
            catalog.Complete(0, r);
            LevelReward first = e.Reward("a", r.ResultId);
            Assert.That((first.Coins, first.FromStars, first.ToStars), Is.EqualTo((45, 0, 3)), "20 + 10 + 15 for a first 3-star win");
            Assert.That(first.Transaction.Source, Is.EqualTo("result-000001-a"));
            LevelReward second = e.Reward("a", r.ResultId);
            Assert.That((second.Paid, second.Coins), Is.EqualTo((false, 0)));
            Assert.That(e.Reconcile(), Is.Zero);
            Assert.That(e.Balance, Is.EqualTo(145));
        }

        [Test]
        public void ReplayingALevelPaysOnlyNewStars()
        {
            var catalog = Catalog(null, "a");
            EconomyService e = Open(catalog);
            int Play(int help)
            {
                catalog.Complete(0, Win("a", help));
                return e.Reward("a").Coins;
            }
            Assert.That(Play(2), Is.EqualTo(20), "first win, 1 star");
            Assert.That(Play(2), Is.Zero, "the same again");
            Assert.That(Play(5), Is.Zero, "worse");
            Assert.That(Play(1), Is.EqualTo(10), "2 stars for the first time");
            Assert.That(Play(0), Is.EqualTo(15), "3 stars for the first time");
            for (int i = 0; i < 100; i++) Assert.That(Play(i % 3), Is.Zero, "no endless coins from replays");
            Assert.That(e.Balance, Is.EqualTo(100 + Config.MaxCoinsPerLevel));
            Assert.That(e.Reward("never-won").Paid, Is.False);
        }

        [Test]
        public void AFailedSaveNeverSplitsTheCoinsFromTheWin()
        {
            var storage = new FailingStorage();
            var store = new ProgressStore(storage);
            var catalog = Catalog(store.Load(), "a", "b");
            EconomyService e = Open(catalog);
            Assert.That(store.Save(catalog.Progress), Is.True);

            // The win and its coins, then the save fails (a full disk), then the game stops: both are gone, together.
            storage.Fail = true;
            LevelResult r = Win("a");
            catalog.Complete(0, r);
            Assert.That(e.Reward("a", r.ResultId).Coins, Is.EqualTo(45));
            Assert.That(store.Save(catalog.Progress), Is.False);
            PlayerProgress lost = new ProgressStore(storage).Load();
            Assert.That((lost.IsCompleted("a"), lost.Wallet.Balance, lost.Wallet.RewardedStars("a")), Is.EqualTo((false, 100, 0)), "neither the win nor its coins");

            // Won again after the restart: paid once.
            storage.Fail = false;
            var catalog2 = Catalog(lost, "a", "b");
            var e2 = new EconomyService(catalog2.Progress, Config, true);
            Assert.That(e2.Open(), Is.False);
            catalog2.Complete(0, Win("a"));
            Assert.That(e2.Reward("a").Coins, Is.EqualTo(45));
            Assert.That(new ProgressStore(storage).Save(catalog2.Progress), Is.True);

            // Or the game goes on after the failed save: the next save that works writes both.
            storage.Fail = true;
            catalog2.Complete(1, Win("b", 1));
            Assert.That(e2.Reward("b").Coins, Is.EqualTo(30));
            Assert.That(store.Save(catalog2.Progress), Is.False);
            storage.Fail = false;
            Assert.That(store.Save(catalog2.Progress), Is.True);
            PlayerProgress kept = new ProgressStore(storage).Load();
            Assert.That((kept.IsCompleted("b"), kept.BestStars("b"), kept.Wallet.RewardedStars("b"), kept.Wallet.Balance), Is.EqualTo((true, 2, 2, 175)));
            Assert.That(new EconomyService(kept, Config, true).Reconcile(), Is.Zero, "nothing owed, nothing paid twice");
        }

        [Test]
        public void StarsWonWhileTheEconomyWasOffArePaidOnceLater()
        {
            var catalog = Catalog(null, "a", "b");
            Open(catalog);
            // A classic session: the economy off, the win recorded, nothing paid.
            var off = new EconomyService(catalog.Progress, Config, false);
            catalog.Complete(1, Win("b"));
            Assert.That(off.Reward("b").Paid, Is.False);
            Assert.That(catalog.Progress.Wallet.Balance, Is.EqualTo(100));
            // The economy on again: the stars owed are paid, once.
            var on = new EconomyService(catalog.Progress, Config, true);
            Assert.That(on.Reconcile(), Is.EqualTo(45));
            Assert.That(on.Reconcile(), Is.Zero);
            Assert.That(on.Balance, Is.EqualTo(145));
        }

        [Test]
        public void ARewardWithNoRoomIsOwedNotLost()
        {
            var catalog = Catalog(null, "a");
            var p = catalog.Progress;
            p.Wallet = Wallet.Restore(int.MaxValue - 10, 0, true, null);
            var e = new EconomyService(p, Config, true);
            catalog.Complete(0, Win("a"));
            LevelReward r = e.Reward("a");
            Assert.That((r.Paid, r.Refusal, p.Wallet.Balance, p.Wallet.RewardedStars("a")), Is.EqualTo((false, WalletRefusal.Overflow, int.MaxValue - 10, 0)));
            Assert.That(e.Reconcile(), Is.Zero, "still no room");
            Assert.That(e.TryBuy(EconomyProducts.WildTruck, out _), Is.True);
            Assert.That(e.TryBuy(EconomyProducts.WildTruck, out _), Is.True);
            Assert.That(e.Reconcile(), Is.EqualTo(45), "paid once there is room");
            Assert.That(e.Reconcile(), Is.Zero);
            Assert.That(p.Wallet.Balance, Is.EqualTo(int.MaxValue - 10 - 60 + 45));
        }

        // ---- Purchases ----

        [Test]
        public void APurchaseIsPaidOnlyOnceTheActionHappened()
        {
            var e = Open(Catalog(null, "a"));
            CoinPurchase p = e.Begin(EconomyProducts.Hint);
            Assert.That((p.Ok, p.State, p.Price), Is.EqualTo((true, PurchaseState.Open, 10)));
            Assert.That((e.Balance, e.Held, e.Available), Is.EqualTo((100, 10, 90)), "held, not paid");
            Assert.That(p.Commit(), Is.True);
            Assert.That((e.Balance, e.Held, p.State), Is.EqualTo((90, 0, PurchaseState.Committed)));
            Assert.That(p.Commit(), Is.True, "already paid");
            p.Cancel();
            Assert.That((e.Balance, p.State), Is.EqualTo((90, PurchaseState.Committed)), "paid once, never refunded by a late cancel");
            Assert.That(e.Journal.Count(t => t.Kind == CoinTransactionKind.Spend), Is.EqualTo(1));
        }

        [Test]
        public void ACancelledOrFailedActionPaysNothing()
        {
            var e = Open(Catalog(null, "a"));
            CoinPurchase p = e.Begin(EconomyProducts.WildTruck);
            p.Cancel();
            Assert.That((e.Balance, e.Held, p.State, p.Transaction), Is.EqualTo((100, 0, PurchaseState.Cancelled, (CoinTransaction)null)));
            Assert.That(p.Commit(), Is.False, "a cancelled purchase is never paid");
            Assert.That(e.Balance, Is.EqualTo(100));
            Assert.That(e.Wallet.TransactionSequence, Is.EqualTo(1), "only the starting coins");
        }

        [Test]
        public void WithoutEnoughCoinsNothingIsBought()
        {
            var catalog = Catalog(null, "a");
            catalog.Progress.Wallet = Wallet.Restore(29, 0, true, null);
            var e = new EconomyService(catalog.Progress, Config, true);
            Assert.That((e.CanAfford(EconomyProducts.WildTruck), e.CanAfford(EconomyProducts.AddSlot)), Is.EqualTo((false, true)));
            CoinPurchase p = e.Begin(EconomyProducts.WildTruck);
            Assert.That((p.Ok, p.Refusal, p.State), Is.EqualTo((false, PurchaseRefusal.NotEnoughCoins, PurchaseState.Refused)));
            Assert.That(p.Commit(), Is.False);
            Assert.That((e.Balance, e.Held), Is.EqualTo((29, 0)));

            // Coins held by one purchase cannot be spent by another before it ends.
            CoinPurchase slot = e.Begin(EconomyProducts.AddSlot);
            Assert.That(slot.Ok, Is.True);
            Assert.That(e.Begin(EconomyProducts.Undo).Refusal, Is.EqualTo(PurchaseRefusal.NotEnoughCoins), "4 left free, undo costs 5");
            slot.Commit();
            Assert.That(e.Balance, Is.EqualTo(4));
            Assert.That(e.TryBuy(EconomyProducts.Undo, out _), Is.False);
            Assert.That(e.Balance, Is.EqualTo(4), "never below 0");
        }

        [Test]
        public void AFreeProductNeedsNoCoins()
        {
            var prices = EconomyProducts.All.ToDictionary(p => p, p => 0);
            var e = new EconomyService(new PlayerProgress(), new EconomyConfig(prices, 0, 0, 0, 0), true);
            Assert.That(e.Open(), Is.True);
            Assert.That(e.TryBuy(EconomyProducts.Shuffle, out CoinPurchase p), Is.True);
            Assert.That((e.Balance, p.Transaction, e.Wallet.TransactionSequence), Is.EqualTo((0, (CoinTransaction)null, 1)));
        }

        // ---- The save (schema 4) ----

        [Test]
        public void TheSaveKeepsTheWallet()
        {
            var catalog = Catalog(new PlayerProgress { TutorialVersion = 1 }, "a", "b");
            EconomyService e = Open(catalog);
            catalog.Complete(0, Win("a", 1));
            e.Reward("a");
            e.TryBuy(EconomyProducts.Hint, out _);
            string text = ProgressCodec.Write(catalog.Progress);
            StringAssert.Contains("\"schemaVersion\": " + PlayerProgress.CurrentSchemaVersion, text); // the garage since Task 38
            StringAssert.Contains("\"wallet\": { \"balance\": 120, \"transactionSequence\": 3, \"starterGranted\": true, \"rewardedStars\": { \"a\": 2 } }", text);
            ProgressReadResult read = ProgressCodec.Read(text);
            Assert.That(read.Ok, Is.True, read.Problem);
            Assert.That(read.Progress.ContentEquals(catalog.Progress), Is.True);
            Assert.That(read.Progress.Clone().ContentEquals(catalog.Progress), Is.True);
            Assert.That(ProgressCodec.Write(read.Progress), Is.EqualTo(text));
        }

        [TestCase("\"balance\": 120", "\"balance\": 9999", "checksum")]
        [TestCase("\"balance\": 120", "\"balance\": -1", "balance")]
        [TestCase("\"balance\": 120", "\"balance\": 1.5", "balance")]
        [TestCase("\"transactionSequence\": 3", "\"transactionSequence\": -3", "transactionSequence")]
        [TestCase("\"starterGranted\": true", "\"starterGranted\": 1", "starterGranted")]
        [TestCase("\"rewardedStars\": { \"a\": 2 }", "\"rewardedStars\": { \"a\": 3 }", "more than its best stars")]
        [TestCase("\"rewardedStars\": { \"a\": 2 }", "\"rewardedStars\": { \"b\": 1 }", "not completed")]
        [TestCase("\"rewardedStars\": { \"a\": 2 }", "\"rewardedStars\": { \"a\": 0 }", "not 1 to 3")]
        [TestCase("\"wallet\": {", "\"purse\": {", "no wallet object")]
        public void AnEditedOrBrokenWalletIsNotUsed(string from, string to, string problem)
        {
            var catalog = Catalog(null, "a", "b");
            EconomyService e = Open(catalog);
            catalog.Complete(0, Win("a", 1));
            e.Reward("a");
            e.TryBuy(EconomyProducts.Hint, out _);
            string text = ProgressCodec.Write(catalog.Progress);
            Assert.That(text, Does.Contain(from));
            ProgressReadResult read = ProgressCodec.Read(text.Replace(from, to));
            Assert.That(read.Status, Is.EqualTo(ProgressReadStatus.Corrupt));
            StringAssert.Contains(problem, read.Problem);
        }

        [Test]
        public void TheWalletCountsInTheChecksumFromSchema4()
        {
            Wallet w = Wallet.Restore(5, 1, true, new[] { new KeyValuePair<string, int>("a", 1) });
            string[] ids = { "a" };
            Assert.That(ProgressCodec.Checksum(3, "a", ids, 1, null, 1, w), Is.EqualTo(ProgressCodec.Checksum(3, "a", ids, 1, null, 1)), "not before schema 4");
            Assert.That(ProgressCodec.Checksum(4, "a", ids, 1, null, 1, w), Is.Not.EqualTo(ProgressCodec.Checksum(4, "a", ids, 1, null, 1)));
            Assert.That(ProgressCodec.Checksum(4, "a", ids, 1, null, 1, w),
                Is.Not.EqualTo(ProgressCodec.Checksum(4, "a", ids, 1, null, 1, Wallet.Restore(6, 1, true, w.Pairs()))));
        }

        [Test]
        public void AnOlderSaveKeepsEverythingAndIsNotPaidForAfterwards()
        {
            // A schema 3 save (Task 36): two levels won, one with 3 stars, one before stars were measured.
            var stars = new[] { new KeyValuePair<string, int>("a", 3) };
            string v3 = "{\n  \"format\": \"cubehaul.progress\",\n  \"schemaVersion\": 3,\n  \"selectedLevelId\": \"c\",\n" +
                        "  \"completedLevelIds\": [\"a\", \"b\"],\n  \"tutorialVersion\": 1,\n  \"bestStars\": { \"a\": 3 },\n  \"resultSequence\": 1,\n" +
                        "  \"checksum\": \"" + ProgressCodec.Checksum(3, "c", new[] { "a", "b" }, 1, stars, 1) + "\"\n}\n";
            ProgressReadResult read = ProgressCodec.Read(v3);
            Assert.That(read.Ok, Is.True, read.Problem);
            PlayerProgress p = read.Progress;
            Assert.That((p.CompletedCount, p.BestStars("a"), p.BestStars("b"), p.ResultSequence, p.SelectedLevelId), Is.EqualTo((2, 3, 1, 1, "c")), "nothing lost");
            Assert.That((p.Wallet.Balance, p.Wallet.TransactionSequence, p.Wallet.StarterGranted, p.Wallet.RewardedLevelIds.Count),
                Is.EqualTo((0, 0, false, 0)), "an empty wallet");

            // The economy opens: the starting coins only; the levels won before count as paid for.
            var catalog = Catalog(p, "a", "b", "c");
            var e = new EconomyService(p, Config, true);
            Assert.That(e.Open(), Is.True);
            Assert.That(e.Reconcile(), Is.Zero);
            Assert.That((e.Balance, p.Wallet.RewardedStars("a"), p.Wallet.RewardedStars("b")), Is.EqualTo((100, 3, 1)));
            // Winning them again pays only stars never reached: b had 1 (won before stars), 3 now pays the 2nd and 3rd.
            catalog.Complete(0, Win("a"));
            Assert.That(e.Reward("a").Coins, Is.Zero);
            catalog.Complete(1, Win("b"));
            Assert.That(e.Reward("b").Coins, Is.EqualTo(25));
            catalog.Complete(2, Win("c", 2));
            Assert.That(e.Reward("c").Coins, Is.EqualTo(20));

            // Written as the current schema (5 since Task 38) and read back the same.
            string v4 = ProgressCodec.Write(p);
            StringAssert.Contains("\"schemaVersion\": " + PlayerProgress.CurrentSchemaVersion, v4);
            Assert.That(ProgressCodec.Read(v4).Progress.ContentEquals(p), Is.True);
            // Schema 1 and 2 saves read with an empty wallet too.
            string v1 = "{ \"format\": \"cubehaul.progress\", \"schemaVersion\": 1, \"selectedLevelId\": null, \"completedLevelIds\": [\"a\"], \"checksum\": \"" +
                        ProgressCodec.Checksum(1, null, new[] { "a" }) + "\" }";
            ProgressReadResult r1 = ProgressCodec.Read(v1);
            Assert.That((r1.Ok, r1.Progress.Wallet.Balance, r1.Progress.Wallet.StarterGranted), Is.EqualTo((true, 0, false)), r1.Problem);
        }

        [Test]
        public void ASaveFromANewerGameIsNotUsed()
        {
            string text = ProgressCodec.Write(new PlayerProgress()).Replace("\"schemaVersion\": " + PlayerProgress.CurrentSchemaVersion, "\"schemaVersion\": " + (PlayerProgress.CurrentSchemaVersion + 1));
            Assert.That(ProgressCodec.Read(text).Status, Is.EqualTo(ProgressReadStatus.NewerVersion));
        }

        // ---- The texts ----

        [Test]
        public void EveryBoosterSaysWhenItLacksCoins()
        {
            Assert.That(UndoTexts.Get(UndoTexts.KeyOf(UndoBlock.NoCoins)), Is.EqualTo("Not enough coins for an undo."));
            Assert.That(WildTexts.Get(WildTexts.KeyOf(WildBlock.NoCoins)), Is.EqualTo("Not enough coins for a Wild Truck."));
            Assert.That(ShuffleTexts.Get(ShuffleTexts.KeyOf(ShuffleBlock.NoCoins)), Is.EqualTo("Not enough coins for a Shuffle."));
            Assert.That(HintTexts.Get(HintTexts.NoCoins), Is.EqualTo("Not enough coins for a hint."));
            Assert.That(EconomyTexts.NotEnoughLine(EconomyProducts.AddSlot, 25, 10), Is.EqualTo("+1 Slot costs 25 coins; you have 10."));
            Assert.That((EconomyTexts.BalanceLine(120), EconomyTexts.PriceLine(25), EconomyTexts.PriceLine(0), EconomyTexts.RewardLine(45)),
                Is.EqualTo(("120 coins", "25", "Free", "+45 coins")));
            foreach (string key in EconomyTexts.Keys) Assert.That(EconomyTexts.Get(key), Is.Not.Empty.And.Not.EqualTo(key), key);
        }
    }
}
