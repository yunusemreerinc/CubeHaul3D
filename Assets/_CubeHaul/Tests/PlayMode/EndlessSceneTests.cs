using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Daily;
using CubeHaul.Gameplay.Difficulty;
using CubeHaul.Gameplay.Endless;
using CubeHaul.Gameplay.Flow;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Gameplay.Session;
using CubeHaul.Levels;
using CubeHaul.Presentation.Session;
using CubeHaul.UI;
using CubeHaul.UI.Menu;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace CubeHaul.Tests.PlayMode
{
    /// <summary>
    /// Task 55 (docs/ENDLESS.md) in the game scene: a run starts from Home's Endless page, its stages follow one another
    /// with their coins, all in the same save, and the levels' progress stays as it was; a stage given up costs a retry;
    /// with none left the run ends on its result. The save is a temporary file, the pictures are tiny.
    /// </summary>
    public class EndlessSceneTests
    {
        const float Dt = 1 / 60f;
        GameSceneComposer.Composition scene;
        string dir;

        [SetUp]
        public void SetUp() => dir = Path.Combine(Path.GetTempPath(), "cubehaul-endless-" + Guid.NewGuid().ToString("N"));

        [TearDown]
        public void TearDown()
        {
            if (scene != null) UnityEngine.Object.DestroyImmediate(scene.Root);
            scene = null;
            if (Directory.Exists(dir)) Directory.Delete(dir, true);
        }

        string SavePath => Path.Combine(dir, "progress.json");
        PlayerProgress Saved => ProgressCodec.Read(File.ReadAllText(SavePath)).Progress;

        /// <summary>Two cubes, one slot: red opens first; blue sent before it is stuck.</summary>
        static string Small(string id) => @"{
  ""schemaVersion"": 1, ""levelId"": """ + id + @""", ""themeId"": ""default"", ""name"": ""Small"",
  ""picture"": { ""width"": 1, ""height"": 2, ""palette"": [""#e8424f"", ""#3fb6f2""], ""cells"": [1, 0] },
  ""edges"": ""bottom"", ""slotCount"": 1,
  ""tray"": { ""columns"": [ [ { ""id"": 0, ""color"": 1, ""count"": 1 } ], [ { ""id"": 1, ""color"": 0, ""count"": 1 } ] ] }
}";

        GameSessionDriver Launch(int retries = 1, bool endless = true, DifficultyBands bands = null)
        {
            if (scene != null) UnityEngine.Object.DestroyImmediate(scene.Root);
            scene = GameSceneComposer.Compose();
            GameSessionDriver driver = scene.Session;
            driver.PlayOnStart = false;
            driver.enabled = false;
            scene.Trucks.AutoStep = false;
            driver.UseLevels(LevelRepository.Load(new[]
            {
                new LevelSource("level-01-small-a.level.json", Small("small-a")),
                new LevelSource("level-02-small-b.level.json", Small("small-b")),
            }).ThrowIfErrors());
            driver.UseProgressFile(SavePath);
            driver.UseDaily(new DailyPool(new[] { "small-a", "small-b" }));
            driver.EconomyEnabled = true;
            if (endless) driver.UseEndless(new EndlessConfig(retries: retries), () => 7, bands);
            scene.Home.ShowOnStart = true;
            scene.Navigation.ReadBackKey = false;
            return driver;
        }

        /// <summary>Presses the page's Start or Continue and waits until the stage opens.</summary>
        IEnumerator OpenStage(GameSessionDriver driver)
        {
            if (!scene.Home.Endless.IsOpen) Assert.That(scene.Home.OpenEndless(), Is.True);
            scene.Home.Endless.PlayButton.onClick.Invoke();
            float until = Time.realtimeSinceStartup + 30;
            while (scene.Home.IsOpen && Time.realtimeSinceStartup < until) yield return null;
            Assert.That((scene.Home.IsOpen, driver.IsEndless, driver.Screen), Is.EqualTo((false, true, FlowScreen.Start)));
            driver.StartPlaying();
        }

        void Win(GameSessionDriver driver)
        {
            for (int f = 0; f < 8000 && driver.Screen != FlowScreen.Won; f++)
            {
                CarefulPlayer.Act(driver.Session, driver.Tap);
                driver.Frame(Dt);
            }
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Won));
        }

        /// <summary>Sends blue, the cube still covered: with one slot nothing can move.</summary>
        void GetStuck(GameSessionDriver driver)
        {
            GameState s = driver.Session.Game.State;
            int blue = -1;
            for (int c = 0; c < s.ColumnCount; c++)
                if (s.Front(c) != null && s.Front(c).Color == 1) blue = c;
            Assert.That(driver.Tap(blue), Is.GreaterThanOrEqualTo(0));
            for (int f = 0; f < 3000 && driver.Screen != FlowScreen.Stuck; f++) driver.Frame(Dt);
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Stuck));
        }

        static Button Pressed(RectTransform control)
        {
            Vector2 at = RectTransformUtility.WorldToScreenPoint(null, control.TransformPoint(control.rect.center));
            var hits = new List<RaycastResult>();
            EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = at }, hits);
            return hits.Count > 0 ? hits[0].gameObject.GetComponentInParent<Button>() : null;
        }

        [UnityTest]
        public IEnumerator StagesFollowOneAnotherAndTheLevelsStayAsTheyWere()
        {
            yield return null;
            GameSessionDriver driver = Launch();
            yield return null;
            HomeView home = scene.Home;
            foreach (Button b in new[] { home.EndlessButton, home.SettingsButton }) Assert.That(Pressed((RectTransform)b.transform), Is.SameAs(b), b.name);
            home.EndlessButton.onClick.Invoke();
            yield return null;
            Assert.That((home.Endless.IsOpen, scene.Navigation.Current, home.Endless.EndButton.gameObject.activeSelf), Is.EqualTo((true, ScreenRoute.Endless, false)));
            Assert.That(Pressed((RectTransform)home.Endless.PlayButton.transform), Is.SameAs(home.Endless.PlayButton));
            int coins = driver.Coins, finished = 0, levels = 0;
            driver.EndlessStageFinished += (_, __) => finished++;
            driver.LevelFinished += _ => levels++;

            yield return OpenStage(driver);
            Assert.That((driver.LevelTitle, driver.PlayingIndex, driver.BrowseLevel(1)), Is.EqualTo(("Stage 1 · Small", -1, false)));
            Assert.That(Saved.Endless.Run.Source, Is.Not.EqualTo(EndlessSource.Unknown), "what it is made from is saved as it begins");
            for (int stage = 1; stage <= 4; stage++)
            {
                Assert.That(driver.EndlessStage.Stage, Is.EqualTo(stage));
                Win(driver);
                Assert.That((Saved.Endless.Run.Stage, Saved.Endless.BestStage, Saved.Wallet.Balance), Is.EqualTo((stage + 1, stage, coins + 10 * stage)), "one save has it all");
                Assert.That((driver.Restart(), driver.CanRestart), Is.EqualTo((false, false)), "a stage cleared is not played again");
                float until = Time.realtimeSinceStartup + 30;
                while (!scene.Flow.NextButton.interactable && Time.realtimeSinceStartup < until) yield return null;
                yield return null;
                Assert.That(scene.Flow.NextLabel.text, Is.EqualTo("Next stage"));
                scene.Flow.NextButton.onClick.Invoke();
                Assert.That((driver.Screen, driver.Endless.Held), Is.EqualTo((FlowScreen.Playing, 2)));
            }
            Assert.That((finished, levels, Saved.CompletedCount, Saved.SelectedLevelId), Is.EqualTo((4, 0, 0, (string)null)));

            // Closed and opened again: the same stage.
            string level = LevelDefinitionWriter.ToJson(driver.Level);
            driver = Launch();
            yield return null;
            Assert.That(scene.Home.EndlessLine.text, Is.EqualTo("Stage 5"));
            yield return OpenStage(driver);
            Assert.That(LevelDefinitionWriter.ToJson(driver.Level), Is.EqualTo(level));
        }

        [UnityTest]
        public IEnumerator GivingAStageUpCostsARetryAndTheLastEndsTheRun()
        {
            yield return null;
            GameSessionDriver driver = Launch(retries: 2);
            yield return null;
            yield return OpenStage(driver);
            Assert.That((driver.Restart(), driver.Endless.Run.Retries), Is.EqualTo((true, 2)), "nothing sent yet: free");
            GetStuck(driver);
            yield return null;
            Assert.That(scene.Flow.RetryButton.GetComponentInChildren<Text>().text, Is.EqualTo("Retry (2)"));
            scene.Flow.RetryButton.onClick.Invoke();
            Assert.That((driver.Screen, Saved.Endless.Run.Retries), Is.EqualTo((FlowScreen.Playing, 1)));

            GetStuck(driver);
            Assert.That(scene.Navigation.AskLeave(), Is.True);
            Assert.That(scene.Navigation.LeaveHint.text, Is.EqualTo("It costs a retry: 1 retry left."));
            Assert.That(scene.Navigation.ConfirmLeave(), Is.True);
            Assert.That((scene.Home.Endless.IsOpen, Saved.Endless.Run.Retries), Is.EqualTo((true, 0)), "back on the page");
            yield return OpenStage(driver);
            Assert.That(driver.CanRestart, Is.True, "not begun yet");
            GetStuck(driver);
            yield return null;
            Assert.That((driver.CanRestart, scene.SessionControls.RestartButton.interactable), Is.EqualTo((false, false)));
            Assert.That(scene.Flow.RetryButton.GetComponentInChildren<Text>().text, Is.EqualTo("End run"));
            scene.Flow.RetryButton.onClick.Invoke();
            Assert.That((Saved.Endless.Run, Saved.Endless.LastStages, driver.IsEndless), Is.EqualTo(((EndlessRun)null, 0, false)));
            Assert.That((scene.Home.Endless.IsOpen, scene.Home.Endless.Body.text), Is.EqualTo((true, "Last run: 0 stages · 0 points")));
            Assert.That(scene.Navigation.HandleBack(), Is.EqualTo(BackAction.CloseEndless));
        }

        [UnityTest]
        public IEnumerator AnotherLevelTakesTheStagesPlaceForARetryAndEndRunAsksTwice()
        {
            yield return null;
            GameSessionDriver driver = Launch(retries: 1);
            yield return null;
            yield return OpenStage(driver);
            GetStuck(driver);
            Assert.That(driver.OpenLevel("small-a", false), Is.True);
            Assert.That((driver.IsEndless, Saved.Endless.Run.Retries), Is.EqualTo((false, 0)));
            Assert.That(driver.CanRestart, Is.True, "a normal level as ever");
            scene.Home.Show();
            Assert.That(scene.Home.OpenEndless(), Is.True);
            EndlessView view = scene.Home.Endless;
            view.EndButton.onClick.Invoke();
            Assert.That(Saved.Endless.Run, Is.Not.Null, "asked first");
            view.EndButton.onClick.Invoke();
            Assert.That((Saved.Endless.Run, view.EndButton.gameObject.activeSelf), Is.EqualTo(((EndlessRun)null, false)));
        }

        static DifficultyBand Band(string id, string name, double min, double max)
        {
            var any = new BandRange(1, 1000);
            return new DifficultyBand(id, name, "About it.", new BandRange(min, max), min, any, any, any, new[] { OpenEdges.Bottom }, new BandRange(0, 1), new BandRange(1, 1), new BandRange(0, 0));
        }

        [UnityTest]
        public IEnumerator TheChosenDifficultyIsForTheNextRun()
        {
            // Task 56 (docs/DIFFICULTY_BANDS.md).
            yield return null;
            var bands = new DifficultyBands(new[] { Band("easy", "Easy", 0.2, 1), Band("hard", "Hard", 0, 0.2) });
            GameSessionDriver driver = Launch(bands: bands);
            yield return null;
            Assert.That(scene.Home.OpenEndless(), Is.True);
            yield return null;
            EndlessView view = scene.Home.Endless;
            Assert.That((view.Choices.Count, view.Description.text), Is.EqualTo((3, "Rising: " + EndlessTexts.RisingDescription)));
            foreach (EndlessView.Choice c in view.Choices) Assert.That(Pressed((RectTransform)c.Button.transform), Is.SameAs(c.Button), c.Button.name);
            view.Choices[1].Button.onClick.Invoke();
            Assert.That((view.Description.text, Saved.Endless.Selected), Is.EqualTo(("Easy: About it.", "easy")));

            yield return OpenStage(driver);
            Assert.That((driver.EndlessStage.Band.Id, Saved.Endless.Run.Difficulty), Is.EqualTo(("easy", "easy")));
            string level = LevelDefinitionWriter.ToJson(driver.Level);
            GameSession session = driver.Session;
            Assert.That(driver.SelectEndlessDifficulty("hard"), Is.True);
            Assert.That((driver.Session == session, LevelDefinitionWriter.ToJson(driver.Level) == level, driver.Endless.Run.Difficulty, Saved.Endless.Selected), Is.EqualTo((true, true, "easy", "hard")), "the game being played does not change");

            driver = Launch(bands: bands);
            yield return null;
            Assert.That(scene.Home.OpenEndless(), Is.True);
            Assert.That(scene.Home.Endless.Description.text, Is.EqualTo("Next run · Hard: About it."));
            StringAssert.StartsWith("Stage 1 · Easy", scene.Home.Endless.Body.text);
        }

        [UnityTest]
        public IEnumerator WithoutTheFileThereIsNoButton()
        {
            yield return null;
            GameSessionDriver driver = Launch(endless: false);
            yield return null;
            Assert.That((driver.Endless, scene.Home.EndlessButton.gameObject.activeSelf, scene.Home.OpenEndless()), Is.EqualTo(((EndlessService)null, false, false)));
        }
    }
}
