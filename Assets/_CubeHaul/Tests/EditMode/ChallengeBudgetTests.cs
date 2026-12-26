using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Challenge;
using CubeHaul.Gameplay.Economy;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Shuffle;
using CubeHaul.Gameplay.Undo;
using CubeHaul.Gameplay.Wild;
using CubeHaul.Levels;
using CubeHaul.Levels.Editing;
using CubeHaul.Levels.Generation;
using CubeHaul.Levels.Images;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Task 49 (docs/CHALLENGE.md): challenge levels with a tactic budget. Crate taps are always free (in a classic level
    /// every crate is tapped exactly once, so a tap limit would be no limit or no win); the optional tactics the level
    /// allows cost tactic points from one budget that is not coins, charged only once the tactic worked. Undo gives
    /// nothing back, a restart starts full, an empty budget only closes the tactics, and every normal level is untouched.
    /// The driver's own wiring is in Play Mode (ChallengeSceneTests); here the budget and the same steps it takes.
    /// </summary>
    public class ChallengeBudgetTests
    {
        const double Dt = 1.0 / 60;
        const string SamplePath = "LevelFormat/examples/tactic-budget.level.json";

        static LevelDefinition Sample()
        {
            LevelReadResult r = LevelDefinitionReader.Read(File.ReadAllText(ProjectPaths.Of(SamplePath)));
            Assert.That(r.Ok, Is.True, string.Join("; ", r.Errors));
            return r.Level;
        }

        static ChallengeBudget Budget(int budget, params (string action, int cost)[] actions) =>
            new ChallengeBudget(new ChallengeRules(budget, actions.Select(a => new KeyValuePair<string, int>(a.action, a.cost))));

        /// <summary>An undo the way the driver does it: the challenge's no first, the undo, then the charge if it worked.</summary>
        static GameSession Undo(GameSession current, SessionUndo undo, ChallengeBudget budget)
        {
            if (budget.BlockerFor(EconomyProducts.Undo) != ChallengeBlock.None) return null;
            GameSession restored = undo.Undo(current);
            if (restored != null) budget.Spend(EconomyProducts.Undo);
            return restored;
        }

        /// <summary>Plays on (careful taps) until the game is won or stuck.</summary>
        static GameStatus PlayOut(GameSession s)
        {
            for (int f = 0; f < 400_000 && !(s.Game.Status == GameStatus.Won && s.TrucksOut == 0) && s.Game.Status != GameStatus.Stuck; f++)
            {
                CarefulPlayer.Act(s);
                s.Advance(Dt);
            }
            return s.Game.Status;
        }

        // ---- the budget ----

        [Test]
        public void TheTacticIdsAreTheEconomysProducts()
        {
            Assert.That(ChallengeActions.All, Is.EqualTo(EconomyProducts.All), "one id per tactic, the coin product's");
            foreach (string a in ChallengeActions.All) Assert.That(ChallengeTexts.NameOf(a), Is.Not.Empty);
        }

        [Test]
        public void ItStartsFullAndPaysOnlyAfterTheTacticWorked()
        {
            ChallengeBudget b = Budget(4, (ChallengeActions.Undo, 1), (ChallengeActions.Shuffle, 2), (ChallengeActions.AddSlot, 3));
            Assert.That((b.Budget, b.Remaining, b.Used, b.State), Is.EqualTo((4, 4, 0, ChallengeState.Plenty)));
            Assert.That(b.Allowed, Is.EqualTo(new[] { ChallengeActions.Undo, ChallengeActions.Shuffle, ChallengeActions.AddSlot }), "canonical order");

            Assert.That(b.Try(ChallengeActions.Shuffle, () => false, out bool worked), Is.EqualTo(ChallengeBlock.None));
            Assert.That((worked, b.Remaining, b.UsesOf(ChallengeActions.Shuffle)), Is.EqualTo((false, 4, 0)), "a failed tactic costs nothing");
            Assert.Throws<InvalidOperationException>(() => b.Try(ChallengeActions.Undo, () => throw new InvalidOperationException(), out _));
            Assert.That(b.Remaining, Is.EqualTo(4), "nor one that threw");

            Assert.That(b.Try(ChallengeActions.Shuffle, () => true, out worked), Is.EqualTo(ChallengeBlock.None));
            Assert.That((worked, b.Remaining, b.Used, b.UsesOf(ChallengeActions.Shuffle)), Is.EqualTo((true, 2, 2, 1)));
        }

        [Test]
        public void ATacticTheLevelDoesNotListIsOffAndCostsNothing()
        {
            ChallengeBudget b = Budget(9, (ChallengeActions.Undo, 1));
            foreach (string a in new[] { ChallengeActions.Hint, ChallengeActions.WildTruck, ChallengeActions.Shuffle, ChallengeActions.AddSlot })
            {
                Assert.That((b.Allows(a), b.CostOf(a), b.BlockerFor(a)), Is.EqualTo((false, 0, ChallengeBlock.NotAllowed)), a);
                Assert.That(b.Spend(a), Is.False);
                bool ran = false;
                Assert.That(b.Try(a, () => ran = true, out bool worked), Is.EqualTo(ChallengeBlock.NotAllowed));
                Assert.That((ran, worked), Is.EqualTo((false, false)), "a refused tactic does not even run");
            }
            Assert.That(b.Remaining, Is.EqualTo(9));
            Assert.That(b.BlockerFor(null), Is.EqualTo(ChallengeBlock.NotAllowed));
            Assert.That(b.BlockerFor("tap"), Is.EqualTo(ChallengeBlock.NotAllowed), "crate taps are no tactic");
        }

        [Test]
        public void AZeroBudgetAllowsNoTacticFromTheStart()
        {
            ChallengeBudget b = Budget(0, (ChallengeActions.Undo, 1), (ChallengeActions.Hint, 1));
            Assert.That(b.State, Is.EqualTo(ChallengeState.Exhausted));
            Assert.That(b.BlockerFor(ChallengeActions.Undo), Is.EqualTo(ChallengeBlock.NoBudget));
            Assert.That(b.Spend(ChallengeActions.Hint), Is.False);
            Assert.That(b.Remaining, Is.EqualTo(0));
            ChallengeBudget none = Budget(0);
            Assert.That((none.Allowed.Count, none.State), Is.EqualTo((0, ChallengeState.Exhausted)));
            Assert.That(ChallengeTexts.StartLine(none), Does.Contain("no tactics"));
            Assert.Throws<ArgumentOutOfRangeException>(() => Budget(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => Budget(100));
            Assert.Throws<ArgumentNullException>(() => new ChallengeBudget(null));
        }

        [Test]
        public void ASingleUseIsJustThatAndADoublePressPaysOnce()
        {
            ChallengeBudget b = Budget(2, (ChallengeActions.AddSlot, 2));
            Assert.That(b.Spend(ChallengeActions.AddSlot), Is.True);
            Assert.That(b.Spend(ChallengeActions.AddSlot), Is.False, "the second press of the same tactic: nothing left to pay with");
            Assert.That((b.Remaining, b.UsesOf(ChallengeActions.AddSlot), b.State), Is.EqualTo((0, 1, ChallengeState.Exhausted)));

            // With points to spare, the game's own rule stops the second +1 Slot: it fails and costs nothing.
            ChallengeBudget plenty = Budget(9, (ChallengeActions.AddSlot, 2));
            GameSession s = GameSession.For(Sample());
            Assert.That(plenty.Try(ChallengeActions.AddSlot, s.AddSlot, out bool first), Is.EqualTo(ChallengeBlock.None));
            Assert.That(plenty.Try(ChallengeActions.AddSlot, s.AddSlot, out bool second), Is.EqualTo(ChallengeBlock.None));
            Assert.That((first, second, plenty.Remaining, plenty.UsesOf(ChallengeActions.AddSlot)), Is.EqualTo((true, false, 7, 1)));
        }

        [Test]
        public void AnUndoNeverGivesTacticPointsBackItsOwnIncluded()
        {
            LevelDefinition level = Sample();
            ChallengeBudget b = ChallengeBudget.For(level);
            var undo = new SessionUndo();
            GameSession s = GameSession.For(level);
            Assert.That(b.Spend(ChallengeActions.Hint), Is.True, "a hint, before the move");
            int col = Enumerable.Range(0, s.Game.State.ColumnCount).First(c => s.Game.State.CanTap(c));
            Assert.That(undo.Tap(s, col), Is.GreaterThanOrEqualTo(0));
            GameSession back = Undo(s, undo, b);
            Assert.That(back, Is.Not.Null);
            Assert.That(b.Remaining, Is.EqualTo(4 - 1 - 2), "the hint stays paid and the undo is paid: nothing comes back");
            Assert.That(Undo(back, undo, b), Is.Null, "a second press: nothing to undo");
            Assert.That((b.Remaining, b.UsesOf(ChallengeActions.Undo)), Is.EqualTo((1, 1)), "the double press paid once");
            // One point left: the next move cannot be undone (2), the game goes on.
            Assert.That(undo.Tap(back, col), Is.GreaterThanOrEqualTo(0));
            Assert.That(b.BlockerFor(ChallengeActions.Undo), Is.EqualTo(ChallengeBlock.NoBudget));
            Assert.That(Undo(back, undo, b), Is.Null);
            Assert.That(undo.CanUndo(back), Is.True, "the move itself could be undone: only the budget says no");
            Assert.That(b.Remaining, Is.EqualTo(1));
        }

        [Test]
        public void ARestartStartsFullAgain()
        {
            LevelDefinition level = Sample();
            ChallengeBudget first = ChallengeBudget.For(level);
            first.Spend(ChallengeActions.AddSlot);
            first.Spend(ChallengeActions.Hint);
            Assert.That(first.Remaining, Is.EqualTo(0));
            ChallengeBudget again = ChallengeBudget.For(level);
            Assert.That((again.Remaining, again.Used, again.UsesOf(ChallengeActions.AddSlot), again.State), Is.EqualTo((4, 0, 0, ChallengeState.Plenty)));
            Assert.That(first.Remaining, Is.EqualTo(0), "the old play keeps what it spent");
            Assert.That(level.Challenge().Budget, Is.EqualTo(4), "the level itself never changes");
        }

        [Test]
        public void ItWarnsWhenATacticStopsFittingAndWhenNothingFitsAnyMore()
        {
            ChallengeBudget b = Budget(4, (ChallengeActions.Undo, 1), (ChallengeActions.Shuffle, 2), (ChallengeActions.AddSlot, 3));
            var spends = new List<ChallengeSpend>();
            b.Spent += spends.Add;
            b.Spend(ChallengeActions.Undo);
            Assert.That((spends[0].Remaining, spends[0].After, spends[0].Worsened), Is.EqualTo((3, ChallengeState.Plenty, false)));
            Assert.That(ChallengeTexts.WarningLine(b, spends[0]), Is.Null);
            b.Spend(ChallengeActions.Undo);
            Assert.That((spends[1].After, spends[1].Worsened), Is.EqualTo((ChallengeState.Low, true)));
            Assert.That(ChallengeTexts.WarningLine(b, spends[1]), Does.Contain("2 left").And.Contain("+1 Slot"));
            b.Spend(ChallengeActions.Shuffle);
            Assert.That((spends[2].Remaining, spends[2].After, spends[2].Worsened), Is.EqualTo((0, ChallengeState.Exhausted, true)));
            Assert.That(ChallengeTexts.WarningLine(b, spends[2]), Does.Contain("tapping crates stays free"));
            Assert.That(ChallengeTexts.SpendLine(spends[2]), Is.EqualTo("Shuffle: -2 tactic points, 0 left."));
            Assert.That(ChallengeTexts.PillLine(b), Is.EqualTo("Tactics 0/4"));
            Assert.That(ChallengeTexts.BlockLine(b, ChallengeActions.Undo, b.BlockerFor(ChallengeActions.Undo)), Is.EqualTo("Undo costs 1 tactic points; 0 left."));
            Assert.That(ChallengeTexts.BlockLine(b, ChallengeActions.WildTruck, ChallengeBlock.NotAllowed), Is.EqualTo("This challenge does not allow Wild Truck."));
            Assert.That(spends.Count, Is.EqualTo(3), "one event per paid tactic; refusals raise none");
        }

        [Test]
        public void TheBoosterBlocksHaveTheirTexts()
        {
            Assert.That(UndoTexts.KeyOf(UndoBlock.NotInChallenge), Is.EqualTo(UndoTexts.NotInChallenge));
            Assert.That(UndoTexts.KeyOf(UndoBlock.NoBudget), Is.EqualTo(UndoTexts.NoBudget));
            Assert.That(WildTexts.KeyOf(WildBlock.NotInChallenge), Is.EqualTo(WildTexts.NotInChallenge));
            Assert.That(WildTexts.KeyOf(WildBlock.NoBudget), Is.EqualTo(WildTexts.NoBudget));
            Assert.That(ShuffleTexts.KeyOf(ShuffleBlock.NotInChallenge), Is.EqualTo(ShuffleTexts.NotInChallenge));
            Assert.That(ShuffleTexts.KeyOf(ShuffleBlock.NoBudget), Is.EqualTo(ShuffleTexts.NoBudget));
            foreach (string key in new[] { UndoTexts.NotInChallenge, UndoTexts.NoBudget, WildTexts.NotInChallenge, WildTexts.NoBudget, ShuffleTexts.NotInChallenge, ShuffleTexts.NoBudget })
                Assert.That(UndoTexts.Get(key) != key || WildTexts.Get(key) != key || ShuffleTexts.Get(key) != key, Is.True, key);
            Assert.That(ChallengeTexts.Keys.Distinct().Count(), Is.EqualTo(ChallengeTexts.Keys.Count()));
            foreach (string key in ChallengeTexts.Keys) Assert.That(ChallengeTexts.Get(key), Is.Not.EqualTo(key), key);
        }

        // ---- the levels ----

        [Test]
        public void EveryNormalLevelHasNoBudgetAndPlaysAsBefore()
        {
            LevelRepository repo = LevelRepository.LoadDirectory(ProjectPaths.Of("Assets/_CubeHaul/Levels/Content")).ThrowIfErrors();
            Assert.That(repo.Count, Is.GreaterThanOrEqualTo(44));
            for (int i = 0; i < repo.Count; i++)
            {
                LevelDefinition level = repo.GetAt(i);
                if (level.HasMechanics) continue; // Task 60's challenges have one (ContentPackTests)
                Assert.That(level.Challenge(), Is.Null, level.LevelId);
                Assert.That(ChallengeBudget.For(level), Is.Null, level.LevelId + ": no budget, every tactic as before");
            }
            Assert.That(ChallengeBudget.For(null), Is.Null);
            // A section without its flag changes nothing either.
            LevelDefinition flagless = Sample();
            flagless.Rules.Mechanics = new string[0];
            Assert.That(ChallengeBudget.For(flagless), Is.Null);
        }

        [Test]
        public void TheSampleIsAClassicBoardWithARealChoiceOfTactics()
        {
            LevelDefinition level = Sample();
            LevelReadResult read = LevelDefinitionReader.Read(File.ReadAllText(ProjectPaths.Of(SamplePath)));
            Assert.That((read.Errors.Count, read.Warnings.Count), Is.EqualTo((0, 0)), read.Describe());
            Assert.That(level.Rules.Mechanics, Is.EqualTo(new[] { Mechanics.ChallengeName }));
            ChallengeRules c = level.Challenge();
            Assert.That(c.Budget, Is.EqualTo(4));
            Assert.That(c.Allows(ChallengeActions.WildTruck), Is.False);
            int all = ChallengeActions.All.Sum(c.CostOf);
            Assert.That(all, Is.GreaterThan(c.Budget), "not every tactic fits: the player chooses");
            Assert.That(ChallengeActions.All.Where(c.Allows).All(a => c.CostOf(a) <= c.Budget), Is.True, "each one alone fits");
            Assert.That(level.ToBoardRules().IsClassic, Is.True, "the board is the classic one");
            // The game is the classic game: a tap per crate to win, no more and no fewer, so taps are no budget.
            int crates = level.Tray.Columns.Sum(col => col.Length);
            SolveCheck check = GreedySolver.Check(level);
            Assert.That((check.Result.Solved, check.Result.Taps), Is.EqualTo((true, crates)), "solved with no tactic, a tap per crate");
            Assert.That(level.DifficultyMetadata.WinRate, Is.LessThan(1), "random taps lose sometimes: the tactics are worth having");
            Assert.That(LevelPreview.Describe(level), Does.EndWith(" · BUDGET 4"));
            Assert.That(LevelDefinitionWriter.ToJson(level), Is.EqualTo(File.ReadAllText(ProjectPaths.Of(SamplePath))), "written back as it is");
        }

        [Test]
        public void WithTheBudgetSpentTheGameGoesOnAndIsStillWon()
        {
            LevelDefinition level = Sample();
            ChallengeBudget b = ChallengeBudget.For(level);
            GameSession s = GameSession.For(level);
            Assert.That(b.Try(ChallengeActions.AddSlot, s.AddSlot, out bool added), Is.EqualTo(ChallengeBlock.None));
            Assert.That(b.Spend(ChallengeActions.Hint), Is.True);
            Assert.That((added, b.Remaining, b.State), Is.EqualTo((true, 0, ChallengeState.Exhausted)));
            Assert.That(PlayOut(s), Is.EqualTo(GameStatus.Won), "an empty budget never ends the game");
            Assert.That(b.Remaining, Is.EqualTo(0));

            // And with no tactic at all (a zero budget), careful taps win it too.
            LevelDefinition zero = Sample();
            zero.Rules.Challenge.Budget = 0;
            Assert.That(ChallengeBudget.For(zero).State, Is.EqualTo(ChallengeState.Exhausted));
            Assert.That(PlayOut(GameSession.For(zero)), Is.EqualTo(GameStatus.Won));
        }

        [Test]
        public void TheDraftMakesAndClearsAChallenge()
        {
            LevelDraft draft = LevelDraft.FromDefinition(Sample());
            Assert.That((draft.HasChallenge, draft.HasMechanics, draft.Challenge.Budget), Is.EqualTo((true, true, 4)));
            Assert.That(draft.SetIce(0, 5, 1), Is.False, "not combined yet");
            Assert.That(draft.SetChallenge(100, null), Is.False);
            Assert.That(draft.SetChallenge(3, new[] { new KeyValuePair<string, int>("tap", 1) }), Is.False, "crate taps are no tactic");
            Assert.That(draft.SetChallenge(3, new[] { new KeyValuePair<string, int>(ChallengeActions.Undo, 0) }), Is.False);
            Assert.That(draft.SetChallenge(2, new[] { new KeyValuePair<string, int>(ChallengeActions.Undo, 1) }), Is.True);
            LevelDefinition written = LevelDefinitionReader.Read(draft.ToJson()).Level;
            Assert.That((written.SchemaVersion, written.Challenge().Budget, written.Challenge().CostOf(ChallengeActions.Undo), written.Challenge().Allows(ChallengeActions.Hint)),
                Is.EqualTo((2, 2, 1, false)));
            Assert.That(draft.ClearChallenge(), Is.True);
            Assert.That((draft.HasChallenge, draft.ToDefinition().Rules), Is.EqualTo((false, (LevelRules)null)), "a normal level again");
            Assert.That(draft.SetIce(0, 5, 1), Is.True);
            Assert.That(draft.SetChallenge(2, null), Is.False, "nor a challenge once there is ice");
        }
    }
}
