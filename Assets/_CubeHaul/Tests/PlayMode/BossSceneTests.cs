using System.Collections;
using System.IO;
using System.Linq;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Boss;
using CubeHaul.Gameplay.Flow;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Undo;
using CubeHaul.Gameplay.Visual;
using CubeHaul.Levels;
using CubeHaul.Levels.Boss;
using CubeHaul.Presentation.Session;
using CubeHaul.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace CubeHaul.Tests.PlayMode
{
    /// <summary>
    /// Task 50 in Play Mode (docs/BOSS.md): the boss sample in the game scene, end to end. The first stage's win opens the
    /// curtain, not the won panel, and records nothing; nothing can be played until the second stage is there; retry keeps
    /// the cleared stage; the last win is recorded and paid once and shows the boss's own panel. On the Low quality level
    /// the curtain does not move. A normal level shows none of it.
    /// </summary>
    public class BossSceneTests
    {
        const string SamplePath = "LevelFormat/bosses/animals-final.boss.json";
        const float Dt = 1 / 60f;

        GameSceneComposer.Composition scene;

        [TearDown]
        public void TearDown()
        {
            if (scene != null) Object.DestroyImmediate(scene.Root);
            scene = null;
        }

        static BossLevelDefinition Sample()
        {
            BossReadResult r = BossValidator.Read(File.ReadAllText(SamplePath));
            Assert.That(r.Ok, Is.True, r.Describe());
            return r.Boss;
        }

        /// <summary>A small level of the list, so there is a save and a wallet beside the boss.</summary>
        static LevelRepository OneLevel() => LevelRepository.Load(new[]
        {
            new LevelSource("level-01-ring.level.json", File.ReadAllText("LevelFormat/examples/ring.static.level.json")),
        }).ThrowIfErrors();

        GameSessionDriver Launch(IProgressStorage storage = null, bool showStart = false)
        {
            scene = GameSceneComposer.Compose();
            GameSessionDriver driver = scene.Session;
            driver.PlayOnStart = false;
            driver.AutoPlay = false;
            driver.enabled = false;
            scene.Trucks.AutoStep = false;
            driver.UseLevels(OneLevel());
            driver.UseThemes(null);
            driver.UseProgressStorage(storage ?? new MemoryProgressStorage());
            driver.EconomyEnabled = true;
            Assert.That(driver.PlayBoss(Sample(), showStart), Is.True);
            return driver;
        }

        /// <summary>Plays the stage (careful taps) until its end shows.</summary>
        static void PlayStage(GameSessionDriver driver)
        {
            for (int f = 0; f < 400_000 && driver.Screen == FlowScreen.Playing; f++)
            {
                CarefulPlayer.Act(driver.Session, driver.Tap);
                driver.Frame(Dt);
            }
        }

        static void FinishStageChange(GameSessionDriver driver)
        {
            for (int f = 0; f < 600 && driver.IsStageChanging; f++) driver.Frame(Dt);
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Playing));
        }

        static int FirstTappable(GameSessionDriver driver) =>
            Enumerable.Range(0, driver.Session.Game.State.ColumnCount).First(c => driver.Session.Game.State.CanTap(c));

        /// <summary>One frame's careless tap: any column that goes, whatever can be reached.</summary>
        static void Careless(GameSession s, System.Random random, System.Func<int, int> tap)
        {
            int c = random.Next(s.Game.State.ColumnCount);
            if (s.Game.State.CanTap(c)) tap(c);
        }

        /// <summary>Careless taps that get the stage stuck: tried on a session of its own first, for a seed that does.</summary>
        static bool GetStuck(GameSessionDriver driver)
        {
            int seed = Enumerable.Range(0, 200).First(k =>
            {
                GameSession dry = GameSession.For(driver.Level);
                var r = new System.Random(k);
                for (int f = 0; f < 400_000 && dry.Game.Status == GameStatus.Playing; f++)
                {
                    Careless(dry, r, dry.Tap);
                    dry.Advance(Dt);
                }
                return dry.Game.Status == GameStatus.Stuck;
            });
            driver.SetSpeed(1);
            var random = new System.Random(seed);
            for (int f = 0; f < 400_000 && driver.Screen == FlowScreen.Playing; f++)
            {
                if (driver.Session.Game.Status == GameStatus.Playing) Careless(driver.Session, random, driver.Tap);
                driver.Frame(Dt);
            }
            return driver.Screen == FlowScreen.Stuck;
        }

        [UnityTest]
        public IEnumerator TheBossIsPlayedFromItsFirstStageToItsOwnPanel()
        {
            yield return null;
            GameSessionDriver driver = Launch(showStart: true);
            yield return null;
            Assert.That((driver.Screen, scene.Boss.IntroShowing, scene.Boss.PillShowing), Is.EqualTo((FlowScreen.Start, true, false)));
            Assert.That(scene.Boss.GoalText(1).text, Is.EqualTo("2. " + driver.Boss.Definition.Stages[1].Goal));
            Assert.That(scene.Flow.StartTitle.text, Is.EqualTo("1/2 · " + driver.Boss.Definition.Name));
            scene.Flow.PlayButton.onClick.Invoke();
            yield return null;
            Assert.That((scene.Boss.IntroShowing, scene.Boss.PillShowing, scene.Boss.PillText.text), Is.EqualTo((false, true, "Final · Stage 1/2")));
            Assert.That((scene.SessionControls.PreviousButton.interactable, scene.SessionControls.NextButton.interactable), Is.EqualTo((false, false)));

            int coins = driver.Coins, stages = 0, finals = 0, finished = 0;
            driver.StageCleared += _ => stages++;
            driver.BossFinished += (_, __) => finals++;
            driver.LevelFinished += _ => finished++;
            PlayStage(driver);
            Assert.That((driver.Screen, stages, finals), Is.EqualTo((FlowScreen.StageCleared, 1, 0)), "a stage, not the boss");
            Assert.That((driver.LastResult, driver.Coins, driver.Progress.CompletedCount), Is.EqualTo(((LevelResult)null, coins, 0)), "no star, no coin");
            yield return null;
            Assert.That((scene.Flow.WonPanel.activeSelf, scene.Boss.CompleteShowing, scene.Boss.CurtainShowing), Is.EqualTo((false, false, true)));
            Assert.That(scene.Boss.ChangeTitle.text, Is.EqualTo("Stage 1 cleared!"));

            FinishStageChange(driver);
            yield return null;
            Assert.That((driver.Level.LevelId, scene.Boss.CurtainShowing, scene.Boss.PillText.text), Is.EqualTo((driver.Boss.Definition.Stages[1].Level.LevelId, false, "Final · Stage 2/2")));
            PlayStage(driver);
            Assert.That((driver.Screen, stages, finals, finished), Is.EqualTo((FlowScreen.Won, 1, 1, 0)));
            for (int f = 0; f < 120; f++) driver.Frame(Dt);
            yield return null;
            Assert.That(finals, Is.EqualTo(1), "once");
            Assert.That((scene.Boss.CompleteShowing, scene.Flow.WonPanel.activeSelf, scene.Boss.Stars.Shown), Is.EqualTo((true, false, 3)));
            Assert.That(driver.LastReward.Paid, Is.True);
            Assert.That(driver.Coins, Is.EqualTo(coins + driver.LastReward.Coins));
            Assert.That(scene.Boss.RewardText.text, Is.EqualTo($"+{driver.LastReward.Coins} coins"));
            Assert.That(driver.Progress.CompletedLevelIds.ToArray(), Is.EqualTo(new[] { driver.Boss.BossId }));

            // Play again: the whole boss, and its win pays nothing more.
            int after = driver.Coins;
            scene.Boss.AgainButton.onClick.Invoke();
            yield return null;
            Assert.That((driver.Boss.StageIndex, driver.Screen, scene.Boss.CompleteShowing), Is.EqualTo((0, FlowScreen.Playing, false)));
            PlayStage(driver);
            FinishStageChange(driver);
            PlayStage(driver);
            Assert.That((driver.Screen, finals, driver.Coins, driver.LastReward.Paid), Is.EqualTo((FlowScreen.Won, 2, after, false)));
        }

        [UnityTest]
        public IEnumerator NothingCanBePlayedDuringTheStageChange()
        {
            yield return null;
            GameSessionDriver driver = Launch();
            driver.WildTruckEnabled = true;
            driver.ShuffleEnabled = true;
            PlayStage(driver);
            Assert.That(driver.IsStageChanging, Is.True);
            bool swapped = false;
            while (driver.IsStageChanging)
            {
                for (int c = 0; c < driver.Session.Game.State.ColumnCount; c++) Assert.That(driver.Tap(c), Is.EqualTo(-1));
                Assert.That((driver.Undo(), driver.AddSlot(), driver.CanAddSlot, driver.Restart(), driver.Shuffle().Ok, driver.SendWildTruck(0) != null),
                    Is.EqualTo((false, false, false, false, false, false)));
                if (driver.Boss.IsSwapped && !swapped)
                {
                    swapped = true;
                    Assert.That(driver.Session.SimTime, Is.EqualTo(0));
                    yield return null;
                    Assert.That((scene.Boss.CurtainTakesTouches, scene.Flow.Blocker.activeSelf), Is.EqualTo((true, true)), "the new board is there, still covered");
                }
                // Paused: the change waits.
                driver.Paused = true;
                double at = driver.Boss.ChangeProgress;
                driver.Frame(1);
                Assert.That(driver.Boss.ChangeProgress, Is.EqualTo(at));
                driver.Paused = false;
                driver.Frame(0.1f);
            }
            Assert.That(swapped, Is.True);
            Assert.That((driver.Session.SimTime, driver.Help.HelpUsed, driver.Session.Game.State.SlotCount),
                Is.EqualTo((0.0, 0, driver.Level.SlotCount)), "the second stage is untouched");
            Assert.That(driver.UndoBlocker, Is.EqualTo(UndoBlock.NothingToUndo), "no way back into the first stage");
            Assert.That(driver.Tap(FirstTappable(driver)), Is.GreaterThanOrEqualTo(0));
            Assert.That(driver.Undo(), Is.True, "undo works within the stage");
            Assert.That(driver.Boss.StageIndex, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator StuckInTheSecondStageRetriesThatStage()
        {
            yield return null;
            GameSessionDriver driver = Launch();
            Assert.That(driver.Tap(FirstTappable(driver)), Is.GreaterThanOrEqualTo(0));
            Assert.That(driver.Undo(), Is.True, "one help in the first stage");
            PlayStage(driver);
            FinishStageChange(driver);
            Assert.That(GetStuck(driver), Is.True, "careless taps get this stage stuck");
            yield return null;
            Assert.That((scene.Flow.StuckPanel.activeSelf, driver.Progress.CompletedCount), Is.EqualTo((true, 0)));
            scene.Flow.RetryButton.onClick.Invoke();
            yield return null;
            Assert.That((driver.Boss.StageIndex, driver.Boss.StagesCleared, driver.Screen, driver.Session.SimTime, driver.Retries), Is.EqualTo((1, 1, FlowScreen.Playing, 0.0, 1)));
            PlayStage(driver);
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Won));
            Assert.That((driver.LastResult.Undos, driver.LastResult.Stars), Is.EqualTo((1, 2)), "the first stage's help counts");
        }

        [UnityTest]
        public IEnumerator LeavingOrClosingStartsTheBossOver()
        {
            yield return null;
            var storage = new MemoryProgressStorage();
            GameSessionDriver driver = Launch(storage);
            int coins = driver.Coins;
            PlayStage(driver);
            Assert.That(scene.Navigation.HandleBack(), Is.EqualTo(BackAction.AskLeave), "between the stages too");
            scene.Navigation.Stay();
            FinishStageChange(driver);
            Assert.That(driver.Leave(), Is.True);
            Assert.That((driver.Screen, driver.Boss.StageIndex, driver.Boss.StagesCleared), Is.EqualTo((FlowScreen.Start, 0, 0)));

            // The game closed in the second stage: opened again, the save knows of no win and no coin.
            driver.StartPlaying();
            PlayStage(driver);
            FinishStageChange(driver);
            Object.DestroyImmediate(scene.Root);
            driver = Launch(storage);
            Assert.That((driver.Progress.CompletedCount, driver.Coins, driver.Boss.StageIndex), Is.EqualTo((0, coins, 0)));
            // A level of the list takes the boss away with everything of it.
            Assert.That(driver.LoadLevel(0), Is.True);
            yield return null;
            Assert.That((driver.IsBoss, scene.Boss.PillShowing, scene.Boss.IntroShowing, scene.Boss.CurtainShowing, driver.Flow.MoreStages), Is.EqualTo((false, false, false, false, false)));
        }

        [UnityTest]
        public IEnumerator OnTheLowProfileTheCurtainDoesNotMove()
        {
            yield return null;
            GameSessionDriver driver = Launch();
            yield return null;
            scene.Quality.Apply(VisualProfile.Low);
            Assert.That(scene.Boss.Animated, Is.False);
            PlayStage(driver);
            int frames = 0;
            while (driver.IsStageChanging)
            {
                scene.Boss.Refresh();
                Assert.That((scene.Boss.CurtainAlpha, scene.Boss.CurtainTakesTouches), Is.EqualTo((1f, true)));
                driver.Frame(Dt);
                frames++;
            }
            Assert.That(frames * Dt, Is.EqualTo(BossRun.ChangeSeconds).Within(3 * Dt), "as long as on High");
            scene.Boss.Refresh();
            Assert.That(scene.Boss.CurtainShowing, Is.False);

            // High: it closes and opens.
            Assert.That(driver.RestartBoss(), Is.True);
            scene.Quality.Apply(VisualProfile.High);
            scene.Settings.Change(s => s.ReducedMotion = false);
            scene.Quality.Apply(VisualProfile.High);
            PlayStage(driver);
            scene.Boss.Refresh();
            Assert.That(scene.Boss.CurtainAlpha, Is.LessThan(1));
            while (!driver.Boss.IsSwapped) driver.Frame(Dt);
            scene.Boss.Refresh();
            Assert.That(scene.Boss.CurtainAlpha, Is.EqualTo(1).Within(0.001f), "covered as the boards change");
        }

        [UnityTest]
        public IEnumerator ABossWithALevelsIdIsRefused()
        {
            yield return null;
            GameSessionDriver driver = Launch();
            BossRun before = driver.Boss;
            BossLevelDefinition boss = Sample();
            boss.BossId = driver.Levels.LevelIds[0];
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("has the id of a level"));
            Assert.That(driver.PlayBoss(boss), Is.False);
            Assert.That(driver.Boss, Is.SameAs(before));
        }
    }
}
