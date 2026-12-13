using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using CubeHaul.Gameplay.Flow;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Themes;
using CubeHaul.Gameplay.Tutorial;
using CubeHaul.Levels;
using CubeHaul.Presentation.Session;
using CubeHaul.UI;
using CubeHaul.UI.Hud;
using CubeHaul.UI.Tutorial;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace CubeHaul.Tests.PlayMode
{
    /// <summary>
    /// Task 31 acceptance (docs/TUTORIAL.md), in the game scene: a new player's first start opens the tutorial, which is
    /// played alone to normal play; a wrong tap is refused with a hint and moves nothing; Skip saves it and Home's How to
    /// play replays it; it is not forced on a reopen; left half way or closed it shows again; a player from before it is
    /// not sent through it. No level is completed and the classic levels are untouched. The save is a temporary file.
    /// </summary>
    public class TutorialSceneTests
    {
        const float Dt = 1 / 60f;
        GameSceneComposer.Composition scene;
        string dir;

        [SetUp]
        public void SetUp() => dir = Path.Combine(Path.GetTempPath(), "cubehaul-tutorial-" + Guid.NewGuid().ToString("N"));

        [TearDown]
        public void TearDown()
        {
            if (scene != null) UnityEngine.Object.DestroyImmediate(scene.Root);
            scene = null;
            if (Directory.Exists(dir)) Directory.Delete(dir, true);
        }

        string SavePath => Path.Combine(dir, "progress.json");

        static LevelRepository Levels() => LevelRepository.LoadDirectory("Assets/_CubeHaul/Levels/Content").ThrowIfErrors();
        static ThemeSet Themes() => ThemeSet.Read(File.ReadAllText("Assets/_CubeHaul/Levels/themes.json"));

        /// <summary>The game scene as it opens (Home, the tutorial for a new player). Closed and opened again: built again.</summary>
        GameSessionDriver Launch()
        {
            if (scene != null) UnityEngine.Object.DestroyImmediate(scene.Root);
            scene = GameSceneComposer.Compose();
            GameSessionDriver driver = scene.Session;
            driver.PlayOnStart = false;
            driver.enabled = false;
            scene.Trucks.AutoStep = false;
            driver.UseLevels(Levels());
            driver.UseThemes(Themes());
            driver.UseProgressFile(SavePath);
            scene.Home.ShowOnStart = true;
            scene.Tutorial.AutoStart = true;
            scene.Navigation.ReadBackKey = false;
            return driver;
        }

        TutorialController Tutorial => scene.Tutorial;

        /// <summary>A finger on the column's front crate (the tap goes through the play area, as a touch does).</summary>
        int TapColumn(int col) => scene.PlayArea.TapColumn(col, "test");

        /// <summary>What a finger on this control's middle would press first.</summary>
        static GameObject Hit(RectTransform control)
        {
            Vector2 at = RectTransformUtility.WorldToScreenPoint(null, control.TransformPoint(control.rect.center));
            var hits = new List<RaycastResult>();
            EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = at }, hits);
            return hits.Count > 0 ? hits[0].gameObject : null;
        }

        static Button Pressed(RectTransform control)
        {
            GameObject hit = Hit(control);
            return hit != null ? hit.GetComponentInParent<Button>() : null;
        }

        /// <summary>Plays the tutorial as a first-time player would: the crate it points at, then the rest.</summary>
        IEnumerator PlayThrough(GameSessionDriver driver)
        {
            int frames = 0;
            var targets = new List<int>();
            while (!Tutorial.DoneShowing && frames++ < 30_000)
            {
                TutorialRun run = Tutorial.Run;
                Assert.That(run, Is.Not.Null);
                if (run.Step != null && run.Step.Kind == TutorialStepKind.TapCrate && run.Targets(targets) > 0) TapColumn(targets[0]);
                else if (run.Step != null && run.Step.Kind == TutorialStepKind.ClearBoard) CarefulPlayer.Act(driver.Session, TapColumn);
                driver.Frame(Dt);
                if (frames % 120 == 0) yield return null;
            }
            Assert.That(Tutorial.DoneShowing, Is.True, "the tutorial ends");
        }

        [UnityTest]
        public IEnumerator AFirstLaunchOpensTheTutorialWhichLeadsToNormalPlay()
        {
            yield return null; // the scene of the test before is gone, with its EventSystem
            GameSessionDriver driver = Launch();
            yield return null;
            yield return null;
            Assert.That(Tutorial.IsRunning, Is.True, "a new player starts with the tutorial");
            Assert.That(scene.Home.IsOpen, Is.False);
            Assert.That(driver.Level.LevelId, Is.EqualTo("tutorial"));
            Assert.That((driver.PlayingIndex, driver.Screen, driver.Paused), Is.EqualTo((-1, FlowScreen.Playing, false)));
            Assert.That(Tutorial.StepText.text, Is.EqualTo(TutorialTexts.Get(TutorialTexts.StepMatch)));
            Assert.That(Tutorial.RingsShowing, Is.EqualTo(1), "one ring, on the red crate");
            Assert.That(Tutorial.Arrow.gameObject.activeSelf, Is.True);
            // The marks take no touch: a finger on the ring presses the crate under it.
            Assert.That(Hit((RectTransform)scene.PlayArea.TargetOf(0).transform).GetComponent<ColumnTapTarget>(), Is.Not.Null);
            Assert.That(Pressed((RectTransform)Tutorial.SkipButton.transform), Is.SameAs(Tutorial.SkipButton));
            // The bars that would change the board are off.
            SessionControls bars = scene.SessionControls;
            Assert.That(bars.Locked, Is.True);
            Assert.That((bars.RestartButton.interactable, bars.PreviousButton.interactable, bars.NextButton.interactable, bars.AddSlotButton.interactable),
                Is.EqualTo((false, false, false, false)));
            Assert.That(scene.Menu.OpenButton.interactable, Is.False);
            Assert.That(File.Exists(SavePath), Is.False, "nothing saved yet");

            yield return PlayThrough(driver);
            // The card comes with the last cube; the flow's own win screen follows once the trucks are home.
            Assert.That(driver.Session.Game.Status, Is.EqualTo(CubeHaul.Domain.GameStatus.Won));
            Assert.That(Tutorial.Completed, Is.True);
            Assert.That(Tutorial.DoneTitle.text, Is.EqualTo(TutorialTexts.Get(TutorialTexts.DoneTitle)));
            // Saved at once: the tutorial, and no level and nothing else.
            string saved = File.ReadAllText(SavePath);
            StringAssert.Contains("\"tutorialVersion\": 1", saved);
            StringAssert.Contains("\"completedLevelIds\": []", saved);
            Assert.That(driver.Progress.CompletedCount, Is.Zero, "no level completed");
            // The flow reaching its win screen under the card completes nothing either (the tutorial is not a level).
            for (int f = 0; f < 20_000 && driver.Screen != FlowScreen.Won; f++) driver.Frame(Dt);
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Won));
            yield return null;
            Assert.That(driver.Progress.CompletedCount, Is.Zero, "no level completed at the win screen");
            // No stars either (Task 36): no result, none shown, no result id used.
            Assert.That(driver.LastResult, Is.Null);
            Assert.That(scene.Flow.WonStars.gameObject.activeSelf, Is.False);
            Assert.That((driver.Progress.ResultSequence, driver.Progress.StarredLevelIds.Count), Is.EqualTo((0, 0)));
            Assert.That(File.ReadAllText(SavePath), Is.EqualTo(saved), "nothing more written");
            Assert.That(Tutorial.DoneShowing, Is.True, "the card stays over the win screen");
            Assert.That(Pressed((RectTransform)Tutorial.ContinueButton.transform), Is.SameAs(Tutorial.ContinueButton));

            Tutorial.ContinueButton.onClick.Invoke();
            Assert.That(Tutorial.IsRunning, Is.False);
            Assert.That(driver.Level.LevelId, Is.EqualTo("fish"), "normal play: the first level");
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Start));
            Assert.That(driver.TapFilter, Is.Null);
            Assert.That(bars.Locked, Is.False);
            Assert.That(bars.RestartButton.interactable && scene.Menu.OpenButton.interactable, Is.True);
            // Opening the level keeps it as the one selected (as any level opened does); nothing else changes.
            string after = File.ReadAllText(SavePath);
            StringAssert.Contains("\"tutorialVersion\": 1", after);
            StringAssert.Contains("\"completedLevelIds\": []", after);
            yield return null;
            Assert.That(Tutorial.RingsShowing, Is.Zero);
        }

        [UnityTest]
        public IEnumerator AWrongTapIsRefusedWithAHintAndMovesNothing()
        {
            GameSessionDriver driver = Launch();
            yield return null;
            Assert.That(Tutorial.IsRunning, Is.True);
            Assert.That(TapColumn(1), Is.EqualTo(-1), "a blue crate no truck can go to yet");
            Assert.That(driver.Session.Game.State.SlotAt(0), Is.Null, "nothing reached a slot");
            Assert.That(Tutorial.Run.Step.Id, Is.EqualTo("match"));
            Assert.That(Tutorial.HintShowing, Is.True);
            Assert.That(Tutorial.HintText.text, Is.EqualTo(TutorialTexts.Get(TutorialTexts.HintNotReachable)));

            Assert.That(TapColumn(0), Is.GreaterThanOrEqualTo(0));
            Assert.That(Tutorial.Run.Step.Id, Is.EqualTo("truck"));
            Assert.That(Tutorial.HintShowing, Is.False, "a new step clears the hint");
            Assert.That(TapColumn(2), Is.EqualTo(-1), "nothing is tapped while the truck drives");
            Assert.That(Tutorial.HintText.text, Is.EqualTo(TutorialTexts.Get(TutorialTexts.HintWatch)));
            Assert.That(Tutorial.Run.Step.Id, Is.EqualTo("truck"));
            yield return null;
            Assert.That(Tutorial.RingsShowing, Is.Zero, "no ring while watching");
        }

        [UnityTest]
        public IEnumerator SkipSavesItAndHomeReplaysIt()
        {
            GameSessionDriver driver = Launch();
            yield return null;
            Assert.That(Tutorial.IsRunning, Is.True);
            Tutorial.SkipButton.onClick.Invoke();
            Assert.That((Tutorial.IsRunning, Tutorial.Completed), Is.EqualTo((false, true)));
            Assert.That(driver.Level.LevelId, Is.EqualTo("fish"));
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Start));
            string saved = File.ReadAllText(SavePath);
            StringAssert.Contains("\"tutorialVersion\": 1", saved);

            // Opened again: not forced. Home's How to play plays it from the start, on a fresh board.
            driver = Launch();
            yield return null;
            yield return null;
            Assert.That(Tutorial.IsRunning, Is.False, "not forced on a reopen");
            Assert.That(scene.Home.IsOpen, Is.True);
            Button howTo = scene.Home.TutorialButton;
            Assert.That(howTo.gameObject.activeInHierarchy, Is.True);
            Assert.That(Pressed((RectTransform)howTo.transform), Is.SameAs(howTo));
            howTo.onClick.Invoke();
            Assert.That(Tutorial.IsRunning, Is.True);
            Assert.That(scene.Home.IsOpen, Is.False);
            Assert.That(Tutorial.Run.StepIndex, Is.Zero);
            Assert.That(driver.Session.Game.Board.Remaining, Is.EqualTo(16));
            Assert.That(driver.Paused, Is.False);

            // Played half way and skipped again: normal play, the save as it was (already seen).
            TapColumn(0);
            Tutorial.Skip();
            Assert.That(driver.Level.LevelId, Is.EqualTo("fish"));
            Assert.That(File.ReadAllText(SavePath), Is.EqualTo(saved));
        }

        [UnityTest]
        public IEnumerator LeftHalfWayOrClosedItShowsAgainFromTheStart()
        {
            GameSessionDriver driver = Launch();
            yield return null;
            TapColumn(0);
            Assert.That(Tutorial.Run.Step.Id, Is.EqualTo("truck"));

            // The game closed half way: nothing was saved, and the next start shows it again, from step one.
            driver = Launch();
            yield return null;
            Assert.That(Tutorial.IsRunning, Is.True);
            Assert.That(Tutorial.Run.StepIndex, Is.Zero);
            Assert.That(File.Exists(SavePath), Is.False);

            // Left with the back key: the leave dialog, then Home; the tutorial is off the game, not saved.
            Assert.That(scene.Navigation.HandleBack(), Is.EqualTo(BackAction.AskLeave));
            Assert.That(scene.Navigation.ConfirmLeave(), Is.True);
            Assert.That(Tutorial.IsRunning, Is.False);
            Assert.That(scene.Home.IsOpen, Is.True);
            Assert.That(driver.TapFilter, Is.Null);
            Assert.That(scene.SessionControls.Locked, Is.False);
            Assert.That(Tutorial.Completed, Is.False);
            Assert.That(File.Exists(SavePath), Is.False);

            // Home's Play goes on to normal play.
            scene.Home.PlayButton.onClick.Invoke();
            Assert.That(driver.Level.LevelId, Is.EqualTo("fish"));
        }

        [UnityTest]
        public IEnumerator APlayerFromBeforeTheTutorialIsNotSentThroughIt()
        {
            // A schema 1 save with a level won (the game before Task 31).
            Directory.CreateDirectory(dir);
            File.WriteAllText(SavePath, "{\n  \"format\": \"cubehaul.progress\",\n  \"schemaVersion\": 1,\n  \"selectedLevelId\": \"chick\",\n" +
                                        "  \"completedLevelIds\": [\"fish\"],\n  \"checksum\": \"" + ProgressCodec.Checksum(1, "chick", new[] { "fish" }) + "\"\n}\n");
            GameSessionDriver driver = Launch();
            yield return null;
            yield return null;
            Assert.That(Tutorial.IsRunning, Is.False);
            Assert.That(scene.Home.IsOpen, Is.True);
            Assert.That(driver.Progress.TutorialVersion, Is.Zero);
            Assert.That(driver.Progress.IsCompleted("fish"), Is.True, "the progress is kept");
        }
    }
}
