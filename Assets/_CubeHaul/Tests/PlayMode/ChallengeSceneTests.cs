using System.Collections;
using System.IO;
using System.Linq;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Challenge;
using CubeHaul.Gameplay.Economy;
using CubeHaul.Gameplay.Flow;
using CubeHaul.Gameplay.Hints;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Shuffle;
using CubeHaul.Gameplay.Undo;
using CubeHaul.Gameplay.Wild;
using CubeHaul.Levels;
using CubeHaul.Presentation.Session;
using CubeHaul.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace CubeHaul.Tests.PlayMode
{
    /// <summary>
    /// Task 49 in Play Mode (docs/CHALLENGE.md): the challenge sample in the game scene. The tactic points left show in a
    /// pill, each tactic's cost on a badge beside its coin price; only the tactics the level allows are there (no Wild
    /// Truck here, the Shuffle without its mode). A tactic is charged once it worked, a refused or failed one costs
    /// nothing, an undo gives nothing back, a restart starts full, and with the points gone the game plays on and is won.
    /// A normal level shows none of it.
    /// </summary>
    public class ChallengeSceneTests
    {
        const string SamplePath = "LevelFormat/examples/tactic-budget.level.json";
        const float Dt = 1 / 60f;

        GameSceneComposer.Composition scene;

        [TearDown]
        public void TearDown()
        {
            if (scene != null) Object.DestroyImmediate(scene.Root);
            scene = null;
        }

        static LevelDefinition Read(string path)
        {
            LevelReadResult r = LevelDefinitionReader.Read(File.ReadAllText(path));
            Assert.That(r.Ok, Is.True, string.Join("; ", r.Errors));
            return r.Level;
        }

        static LevelDefinition Sample() => Read(SamplePath);

        GameSessionDriver Launch(LevelDefinition level)
        {
            scene = GameSceneComposer.Compose();
            GameSessionDriver driver = scene.Session;
            driver.PlayOnStart = false;
            driver.AutoPlay = false;
            driver.enabled = false;
            scene.Trucks.AutoStep = false;
            Assert.That(driver.Play(level), Is.True);
            return driver;
        }

        static int FirstTappable(GameSessionDriver driver) =>
            Enumerable.Range(0, driver.Session.Game.State.ColumnCount).First(c => driver.Session.Game.State.CanTap(c));

        [UnityTest]
        public IEnumerator ANormalLevelShowsNoBudgetAndKeepsItsTactics()
        {
            yield return null;
            LevelDefinition classic = Sample();
            classic.Rules = null;
            GameSessionDriver driver = Launch(classic);
            yield return null;
            Assert.That((driver.IsChallenge, driver.Challenge), Is.EqualTo((false, (ChallengeBudget)null)));
            Assert.That(scene.Challenge.PillShowing, Is.False);
            foreach (string a in ChallengeActions.All) Assert.That(scene.Challenge.BadgeShowing(a), Is.False, a);
            Assert.That((driver.WildTruckAvailable, driver.ShuffleAvailable), Is.EqualTo((false, false)), "the modes are off, as before");
            Assert.That((scene.Wild.Button.gameObject.activeSelf, scene.Shuffle.Button.gameObject.activeSelf), Is.EqualTo((false, false)));
            Assert.That(driver.WildBlocker, Is.EqualTo(WildBlock.Disabled));
            Assert.That(driver.ChallengeBlockerFor(EconomyProducts.Undo), Is.EqualTo(ChallengeBlock.None));
            Assert.That(driver.Tap(FirstTappable(driver)), Is.GreaterThanOrEqualTo(0));
            Assert.That(driver.Undo(), Is.True, "undo as before");
            Assert.That(driver.AddSlot(), Is.True, "+1 Slot as before");
            Assert.That(scene.Challenge.CardShowing, Is.False);
        }

        [UnityTest]
        public IEnumerator TheBudgetAndEachTacticsCostShowBesideTheCoins()
        {
            yield return null;
            GameSessionDriver driver = Launch(Sample());
            yield return null;
            yield return null;
            Assert.That(driver.IsChallenge, Is.True);
            Assert.That(scene.Challenge.PillShowing, Is.True);
            Assert.That(scene.Challenge.PillText.text, Is.EqualTo("Tactics 4/4"));
            Assert.That(scene.Challenge.BadgeOf(EconomyProducts.Hint).text, Is.EqualTo("1T"));
            Assert.That(scene.Challenge.BadgeOf(EconomyProducts.Undo).text, Is.EqualTo("2T"));
            Assert.That(scene.Challenge.BadgeOf(EconomyProducts.Shuffle).text, Is.EqualTo("2T"));
            Assert.That(scene.Challenge.BadgeOf(EconomyProducts.AddSlot).text, Is.EqualTo("3T"));
            // Only the tactics the level allows: the Shuffle is there without its mode, the Wild Truck is not.
            Assert.That((driver.ShuffleAvailable, driver.WildTruckAvailable), Is.EqualTo((true, false)));
            Assert.That((scene.Shuffle.Button.gameObject.activeSelf, scene.Wild.Button.gameObject.activeSelf), Is.EqualTo((true, false)));
            Assert.That(driver.WildBlocker, Is.EqualTo(WildBlock.NotInChallenge));
            Assert.That(scene.Challenge.BadgeShowing(EconomyProducts.WildTruck), Is.False, "no badge on a hidden button");
            // The coins are a separate thing: off here, so no price shows, and nothing in the wallet moves.
            Assert.That(scene.Economy.PillShowing, Is.False);
            // What the level allows is said once play starts.
            Assert.That(scene.Challenge.CardShowing, Is.True);
            Assert.That(scene.Challenge.CardText.text, Does.StartWith("Challenge: 4 tactic points"));
        }

        [UnityTest]
        public IEnumerator ATacticIsChargedOnceItWorkedAndAnUndoGivesNothingBack()
        {
            yield return null;
            GameSessionDriver driver = Launch(Sample());
            yield return null;
            ChallengeSpend? last = null;
            int refused = 0;
            driver.ChallengeSpent += s => last = s;
            driver.ChallengeRefused += (a, b) => refused++;

            Assert.That(driver.Undo(), Is.False, "nothing to undo yet");
            Assert.That(driver.Challenge.Remaining, Is.EqualTo(4), "a refused undo costs nothing");
            Assert.That(driver.Tap(FirstTappable(driver)), Is.GreaterThanOrEqualTo(0));
            Assert.That(driver.Undo(), Is.True);
            Assert.That((driver.Challenge.Remaining, last?.Action, driver.Help.Undos), Is.EqualTo((2, EconomyProducts.Undo, 1)), "paid, and a help for the stars as always");
            Assert.That(driver.Undo(), Is.False, "the double press");
            Assert.That(driver.Challenge.Remaining, Is.EqualTo(2), "paid once");
            yield return null;
            Assert.That(scene.Challenge.PillText.text, Is.EqualTo("Tactics 2/4"));
            Assert.That(scene.Challenge.CardText.text, Does.StartWith("Undo: -2 tactic points"));
            Assert.That(scene.Challenge.CardWarns, Is.True, "+1 Slot no longer fits: a warning");
            Assert.That(scene.Challenge.BadgeShowsShort(EconomyProducts.AddSlot), Is.True);

            // +1 Slot (3) no longer fits: refused, nothing changes, the card says why.
            Assert.That((driver.CanAddSlot, driver.Session.CanAddSlot), Is.EqualTo((false, true)));
            int slots = driver.Session.Game.State.SlotCount;
            Assert.That(driver.AddSlot(), Is.False);
            Assert.That((driver.Session.Game.State.SlotCount, driver.Challenge.Remaining, refused), Is.EqualTo((slots, 2, 1)));
            yield return null;
            Assert.That(scene.Challenge.CardText.text, Is.EqualTo("+1 Slot costs 3 tactic points; 2 left."));

            // The second undo spends the rest; the third finds the budget empty, though the move could be undone.
            Assert.That(driver.Tap(FirstTappable(driver)), Is.GreaterThanOrEqualTo(0));
            Assert.That(driver.Undo(), Is.True);
            Assert.That((driver.Challenge.Remaining, driver.Challenge.State), Is.EqualTo((0, ChallengeState.Exhausted)));
            Assert.That(driver.Tap(FirstTappable(driver)), Is.GreaterThanOrEqualTo(0));
            Assert.That(driver.UndoBlocker, Is.EqualTo(UndoBlock.NoBudget));
            Assert.That(scene.Undo.Press(), Is.False);
            Assert.That(scene.Undo.Text.text, Is.EqualTo("Undo costs 2 tactic points; 0 left."));
            Assert.That(driver.Shuffle().Block, Is.EqualTo(ShuffleBlock.NoBudget));
            Assert.That(driver.PayForHint(), Is.False, "no point left for a hint");
            yield return null;
            Assert.That(scene.Challenge.CardText.text, Does.Contain("tapping crates stays free"));
        }

        [UnityTest]
        public IEnumerator AHintIsPaidOnceForTheSameGameAndARestartStartsFull()
        {
            yield return null;
            GameSessionDriver driver = Launch(Sample());
            yield return null;
            Assert.That(scene.Hints.Request(), Is.True);
            Assert.That(scene.Hints.Request(), Is.True, "the double press: the search goes on");
            for (int f = 0; f < 3000 && scene.Hints.Showing == null; f++) yield return null;
            Assert.That(scene.Hints.Showing, Is.Not.Null);
            Assert.That(scene.Hints.Showing.Kind, Is.EqualTo(HintKind.Tap), "a crate to tap at the start");
            Assert.That((driver.Challenge.Remaining, driver.Help.Hints), Is.EqualTo((3, 1)));
            Assert.That(scene.Hints.Request(), Is.True, "asked again for the same game");
            yield return null;
            Assert.That((driver.Challenge.Remaining, driver.Help.Hints), Is.EqualTo((3, 1)), "shown again, not paid again");

            Assert.That(driver.Restart(), Is.True);
            yield return null;
            Assert.That((driver.Challenge.Remaining, driver.Challenge.Used), Is.EqualTo((4, 0)), "a restart starts full");
            Assert.That(scene.Challenge.PillText.text, Is.EqualTo("Tactics 4/4"));
        }

        [UnityTest]
        public IEnumerator WithTheBudgetGoneTheGamePlaysOnAndIsWon()
        {
            yield return null;
            LevelDefinition level = Sample();
            level.Rules.Challenge.Budget = 0;
            GameSessionDriver driver = Launch(level);
            yield return null;
            Assert.That(driver.Challenge.State, Is.EqualTo(ChallengeState.Exhausted));
            Assert.That((driver.CanAddSlot, driver.UndoBlocker == UndoBlock.NoBudget || driver.UndoBlocker == UndoBlock.NothingToUndo), Is.EqualTo((false, true)));
            for (int f = 0; f < 400_000 && driver.Screen == FlowScreen.Playing; f++)
            {
                CarefulPlayer.Act(driver.Session, driver.Tap);
                driver.Frame(Dt);
            }
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Won), "a tap per crate, no tactic: won");
            Assert.That(driver.PreviewResult().Stars, Is.EqualTo(3), "no help: the normal stars");
        }
    }
}
