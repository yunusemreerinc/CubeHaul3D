using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using CubeHaul.Gameplay.Economy;
using CubeHaul.Gameplay.Flow;
using CubeHaul.Gameplay.Hints;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Gameplay.Shuffle;
using CubeHaul.Gameplay.Themes;
using CubeHaul.Gameplay.Undo;
using CubeHaul.Gameplay.Wild;
using CubeHaul.Levels;
using CubeHaul.Presentation.Session;
using CubeHaul.UI;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace CubeHaul.Tests.PlayMode
{
    /// <summary>
    /// Task 37 acceptance (docs/ECONOMY.md), in the game scene: classic play (the economy off) shows no coins and keeps
    /// +1 Slot free and the wallet untouched; on, the starting coins come once, a win pays its new stars once (not on a
    /// replay, not after a restart of the game), saved with the win; each booster is paid only once it acted, a refused
    /// one pays nothing and says why; undo and restart refund nothing.
    /// </summary>
    public class EconomySceneTests
    {
        const float Dt = 1 / 60f;
        GameSceneComposer.Composition scene;
        string dir;

        [SetUp]
        public void SetUp() => dir = Path.Combine(Path.GetTempPath(), "cubehaul-economy-" + Guid.NewGuid().ToString("N"));

        [TearDown]
        public void TearDown()
        {
            if (scene != null) UnityEngine.Object.DestroyImmediate(scene.Root);
            scene = null;
            if (Directory.Exists(dir)) Directory.Delete(dir, true);
        }

        string SavePath => Path.Combine(dir, "progress.json");
        string SavedText => File.Exists(SavePath) ? File.ReadAllText(SavePath) : "";

        /// <summary>1 x 2, trucks from the bottom only, one slot: a blue cube on a red one. Red (column 1) then blue wins; blue first is stuck.</summary>
        static string OneSlot(string id) => @"{
  ""schemaVersion"": 1, ""levelId"": """ + id + @""", ""themeId"": ""default"", ""name"": ""One slot"",
  ""picture"": { ""width"": 1, ""height"": 2, ""palette"": [""#e8424f"", ""#3fb6f2""], ""cells"": [1, 0] },
  ""edges"": ""bottom"", ""slotCount"": 1,
  ""tray"": { ""columns"": [ [ { ""id"": 0, ""color"": 1, ""count"": 1 } ], [ { ""id"": 1, ""color"": 0, ""count"": 1 } ] ] }
}";

        /// <summary>The scene on two small levels, saving to the test's file; the economy as asked.</summary>
        GameSessionDriver Launch(bool economy)
        {
            if (scene != null) UnityEngine.Object.DestroyImmediate(scene.Root);
            scene = GameSceneComposer.Compose();
            GameSessionDriver driver = scene.Session;
            driver.PlayOnStart = false;
            driver.enabled = false;
            scene.Trucks.AutoStep = false;
            driver.UseLevels(LevelRepository.Load(new[]
            {
                new LevelSource("level-01-coin-a.level.json", OneSlot("coin-a")),
                new LevelSource("level-02-coin-b.level.json", OneSlot("coin-b")),
            }).ThrowIfErrors());
            driver.UseProgressFile(SavePath);
            driver.EconomyEnabled = economy;
            scene.Navigation.ReadBackKey = false;
            return driver;
        }

        /// <summary>The player has exactly these coins (the economy already open for them).</summary>
        static void SetCoins(GameSessionDriver driver, int coins)
        {
            Assert.That(driver.Economy, Is.Not.Null, "opened first");
            driver.Progress.Wallet = Wallet.Restore(coins, 0, true, null);
        }

        int Tap(int col) => scene.PlayArea.TapColumn(col, "test");

        static void UntilStuck(GameSessionDriver driver)
        {
            for (int f = 0; f < 3000 && driver.Screen != FlowScreen.Stuck; f++) driver.Frame(Dt);
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Stuck));
        }

        void WinCleanly(GameSessionDriver driver)
        {
            Assert.That(Tap(1), Is.GreaterThanOrEqualTo(0), "red");
            for (int f = 0; f < 3000 && !driver.Session.Game.State.CanTap(0); f++) driver.Frame(Dt);
            Assert.That(Tap(0), Is.GreaterThanOrEqualTo(0), "blue");
            for (int f = 0; f < 5000 && driver.Screen != FlowScreen.Won; f++) driver.Frame(Dt);
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Won));
        }

        [UnityTest]
        public IEnumerator ClassicPlayShowsNoCoinsAndKeepsPlusOneSlotFree()
        {
            yield return null;
            GameSessionDriver driver = Launch(economy: false);
            Assert.That(driver.OpenLevel("coin-a", false), Is.True);
            yield return null;
            Assert.That(scene.Economy.PillShowing, Is.False, "no coins in classic play");
            Assert.That(scene.Economy.BadgeOf(EconomyProducts.AddSlot).gameObject.activeInHierarchy, Is.False, "no prices");
            Assert.That(driver.PriceOf(EconomyProducts.AddSlot), Is.Zero);

            Assert.That(Tap(0), Is.GreaterThanOrEqualTo(0), "blue first: stuck");
            UntilStuck(driver);
            Assert.That((driver.CanAddSlot, driver.CanAffordAddSlot), Is.EqualTo((true, true)));
            Assert.That(driver.AddSlot(), Is.True, "+1 Slot is free, as before");
            Assert.That((driver.Coins, driver.Progress.Wallet.StarterGranted, driver.Progress.Wallet.TransactionSequence), Is.EqualTo((0, false, 0)));
            for (int f = 0; f < 6000 && driver.Screen != FlowScreen.Won; f++)
            {
                driver.Frame(Dt);
                if (driver.Session.Game.State.CanTap(1)) Tap(1);
            }
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Won));
            Assert.That((driver.LastReward.Paid, driver.Coins), Is.EqualTo((false, 0)), "a classic win pays nothing");
            StringAssert.Contains("\"wallet\": { \"balance\": 0, \"transactionSequence\": 0, \"starterGranted\": false, \"rewardedStars\": {} }", SavedText);
        }

        [UnityTest]
        public IEnumerator AWinPaysItsStarsOnceAndTheCoinsAreSavedWithIt()
        {
            yield return null;
            GameSessionDriver driver = Launch(economy: true);
            var paid = new List<LevelReward>();
            driver.RewardPaid += paid.Add;
            Assert.That(driver.OpenLevel("coin-a", false), Is.True);
            Assert.That(driver.Coins, Is.EqualTo(100), "the starting coins");
            yield return null;
            Assert.That(scene.Economy.PillShowing, Is.True);
            Assert.That(scene.Economy.BalanceText.text, Is.EqualTo("100 coins"));
            Assert.That(scene.Economy.BadgeOf(EconomyProducts.AddSlot).text, Is.EqualTo("25"));

            WinCleanly(driver);
            yield return null;
            Assert.That((driver.LastReward.Coins, driver.LastReward.ToStars, driver.Coins), Is.EqualTo((45, 3, 145)));
            Assert.That(paid.Count, Is.EqualTo(1));
            Assert.That(driver.LastReward.Transaction.Source, Is.EqualTo(driver.LastResult.ResultId));
            Assert.That(scene.Economy.NoteShowing, Is.True);
            Assert.That(scene.Economy.NoteText.text, Is.EqualTo("+45 coins"));
            StringAssert.Contains("\"balance\": 145", SavedText);
            StringAssert.Contains("\"rewardedStars\": { \"coin-a\": 3 }", SavedText);

            // The same level again: no new star, no coins.
            Assert.That(driver.OpenLevel("coin-a", false), Is.True);
            WinCleanly(driver);
            Assert.That((driver.LastReward.Paid, driver.Coins, paid.Count), Is.EqualTo((false, 145, 1)));

            // The game started again from the save: the same coins, no second starting coins, nothing paid twice.
            driver = Launch(economy: true);
            Assert.That(driver.Coins, Is.EqualTo(145));
            Assert.That(driver.Economy.Reconcile(), Is.Zero);
            Assert.That(driver.OpenLevel("coin-a", false), Is.True);
            WinCleanly(driver);
            Assert.That((driver.LastReward.Paid, driver.Coins), Is.EqualTo((false, 145)));
        }

        [UnityTest]
        public IEnumerator PlusOneSlotIsPaidOnlyWhenAddedAndSaysWhyNot()
        {
            yield return null;
            GameSessionDriver driver = Launch(economy: true);
            var refused = new List<string>();
            driver.PurchaseRefused += refused.Add;
            Assert.That(driver.OpenLevel("coin-a", false), Is.True);
            SetCoins(driver, 10);
            yield return null;
            Assert.That(scene.Economy.BadgeShowsShort(EconomyProducts.AddSlot), Is.True, "25 is more than 10");
            Assert.That(Tap(0), Is.GreaterThanOrEqualTo(0));
            UntilStuck(driver);
            Assert.That((driver.CanAddSlot, driver.CanAffordAddSlot), Is.EqualTo((true, false)));
            Assert.That(driver.AddSlot(), Is.False);
            Assert.That(driver.Session.Game.State.SlotCount, Is.EqualTo(1), "no slot added");
            Assert.That((driver.Coins, refused.Count, refused[0]), Is.EqualTo((10, 1, EconomyProducts.AddSlot)));
            yield return null;
            Assert.That(scene.Economy.CardShowing, Is.True);
            Assert.That(scene.Economy.CardText.text, Is.EqualTo("+1 Slot costs 25 coins; you have 10."));
            Assert.That(driver.Help.SlotAdds, Is.Zero, "a refused +1 Slot costs no star either");

            SetCoins(driver, 30);
            Assert.That(driver.AddSlot(), Is.True);
            Assert.That((driver.Session.Game.State.SlotCount, driver.Coins), Is.EqualTo((2, 5)));
            Assert.That(driver.AddSlot(), Is.False, "once a level");
            Assert.That(driver.Coins, Is.EqualTo(5), "a refused second +1 Slot pays nothing");
            StringAssert.Contains("\"balance\": 5", SavedText, "saved when paid");
        }

        [UnityTest]
        public IEnumerator UndoCostsCoinsAndNeitherUndoNorRestartRefundsAnything()
        {
            yield return null;
            GameSessionDriver driver = Launch(economy: true);
            Assert.That(driver.OpenLevel("coin-a", false), Is.True);
            SetCoins(driver, 7);
            Assert.That(driver.UndoBlocker, Is.EqualTo(UndoBlock.NothingToUndo));
            Assert.That(Tap(1), Is.GreaterThanOrEqualTo(0));
            Assert.That(driver.UndoBlocker, Is.EqualTo(UndoBlock.None));
            Assert.That(scene.Undo.Press(), Is.True);
            Assert.That(driver.Coins, Is.EqualTo(2), "5 for the undo");

            Assert.That(Tap(1), Is.GreaterThanOrEqualTo(0), "the same move again: taps are free");
            Assert.That(driver.Coins, Is.EqualTo(2));
            Assert.That(driver.UndoBlocker, Is.EqualTo(UndoBlock.NoCoins));
            Assert.That(scene.Undo.Press(), Is.False);
            Assert.That(scene.Undo.LastAnswer, Is.EqualTo(UndoBlock.NoCoins));
            Assert.That(scene.Undo.Text.text, Is.EqualTo("Undo costs 5 coins; you have 2."));
            Assert.That(driver.Coins, Is.EqualTo(2), "a refused undo pays nothing");

            Assert.That(driver.Restart(), Is.True);
            Assert.That(driver.Coins, Is.EqualTo(2), "a restart refunds nothing");
            StringAssert.Contains("\"balance\": 2", SavedText);
        }

        [UnityTest]
        public IEnumerator AWildTruckIsPaidOnlyWhenSent()
        {
            yield return null;
            GameSessionDriver driver = Launch(economy: true);
            driver.WildTruckEnabled = true;
            Assert.That(driver.OpenLevel("coin-a", false), Is.True);
            SetCoins(driver, 100);
            Assert.That(driver.WildBlockerFor(0), Is.Not.EqualTo(WildBlock.None), "the top cube cannot be reached yet");
            Assert.That(driver.SendWildTruck(0), Is.Null);
            Assert.That(driver.Coins, Is.EqualTo(100), "nothing sent, nothing paid");
            // Picking and cancelling costs nothing either.
            Assert.That(scene.Wild.Press(), Is.True);
            scene.Wild.Cancel();
            Assert.That(driver.Coins, Is.EqualTo(100));
            Assert.That(driver.SendWildTruck(1), Is.Not.Null);
            Assert.That(driver.Coins, Is.EqualTo(70));

            SetCoins(driver, 29);
            Assert.That(driver.WildBlocker, Is.EqualTo(WildBlock.NoCoins));
            Assert.That(scene.Wild.Press(), Is.False, "no picking without the coins");
            Assert.That(scene.Wild.Picking, Is.False);
            Assert.That(driver.Coins, Is.EqualTo(29));
        }

        [UnityTest]
        public IEnumerator AShuffleIsPaidOnlyWhenTheTrayChanged()
        {
            yield return null;
            GameSessionDriver driver = Launch(economy: true);
            driver.ShuffleEnabled = true;
            Assert.That(driver.OpenLevel("coin-a", false), Is.True);
            SetCoins(driver, 100);
            ShufflePlan plan = driver.Shuffle();
            Assert.That(driver.Coins, Is.EqualTo(plan.Ok ? 80 : 100), plan.Ok ? "shuffled: paid" : "not shuffled (" + plan.Block + "): nothing paid");

            SetCoins(driver, 19);
            Assert.That(driver.ShuffleBlocker, Is.EqualTo(ShuffleBlock.NoCoins));
            ShufflePlan refused = driver.Shuffle();
            Assert.That((refused.Ok, refused.Block, driver.Coins), Is.EqualTo((false, ShuffleBlock.NoCoins, 19)));
            Assert.That(scene.Shuffle.Press(), Is.False);
            Assert.That(scene.Shuffle.Text.text, Is.EqualTo("Shuffle costs 20 coins; you have 19."));
        }

        [UnityTest]
        public IEnumerator AHintIsPaidOnlyForACrateShown()
        {
            yield return null;
            scene = GameSceneComposer.Compose();
            GameSessionDriver driver = scene.Session;
            driver.PlayOnStart = false;
            driver.enabled = false;
            scene.Trucks.AutoStep = false;
            driver.UseLevels(LevelRepository.LoadDirectory("Assets/_CubeHaul/Levels/Content").ThrowIfErrors());
            driver.UseThemes(ThemeSet.Read(File.ReadAllText("Assets/_CubeHaul/Levels/themes.json")));
            driver.UseProgressFile(SavePath);
            driver.EconomyEnabled = true;
            scene.Navigation.ReadBackKey = false;
            Assert.That(driver.OpenLevel("fish", false), Is.True);
            SetCoins(driver, 5);
            yield return null;

            Assert.That(scene.Hints.CanRequest, Is.False);
            Assert.That(scene.Hints.Request(), Is.False, "not enough coins: no search");
            Assert.That(scene.Hints.Search, Is.Null);
            Assert.That(scene.Hints.Text.text, Is.EqualTo("Hint costs 10 coins; you have 5."));
            Assert.That(scene.Hints.Button.interactable, Is.True, "still pressable to say why");
            Assert.That(driver.Coins, Is.EqualTo(5));

            SetCoins(driver, 100);
            Assert.That(scene.Hints.Request(), Is.True);
            for (int f = 0; f < 120 && scene.Hints.Showing == null; f++) yield return null;
            Assert.That(scene.Hints.Showing, Is.Not.Null);
            bool tap = scene.Hints.Showing.Kind == HintKind.Tap;
            Assert.That(driver.Coins, Is.EqualTo(tap ? 90 : 100), "paid only for a crate pointed at");
            Assert.That(driver.Help.Hints, Is.EqualTo(tap ? 1 : 0));
        }
    }
}
