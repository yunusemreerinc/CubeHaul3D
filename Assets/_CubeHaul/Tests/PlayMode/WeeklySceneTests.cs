using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CubeHaul.Gameplay.Flow;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Gameplay.Weekly;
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
    /// Task 54 (docs/WEEKLY.md) in the game scene: a win counts for the week it ends in, in the win's own save; the page
    /// collects a reward once; a new week keeps what was not collected; the back key closes the page. The save is a
    /// temporary file, the clock is set.
    /// </summary>
    public class WeeklySceneTests
    {
        const float Dt = 1 / 60f;
        GameSceneComposer.Composition scene;
        string dir;
        DateTime now;

        [SetUp]
        public void SetUp()
        {
            dir = Path.Combine(Path.GetTempPath(), "cubehaul-weekly-" + Guid.NewGuid().ToString("N"));
            now = new DateTime(2027, 1, 3, 23, 50, 0, DateTimeKind.Utc); // ten minutes before the end of 2026-W53
        }

        [TearDown]
        public void TearDown()
        {
            if (scene != null) UnityEngine.Object.DestroyImmediate(scene.Root);
            scene = null;
            if (Directory.Exists(dir)) Directory.Delete(dir, true);
        }

        string SavePath => Path.Combine(dir, "progress.json");
        PlayerProgress Saved => ProgressCodec.Read(File.ReadAllText(SavePath)).Progress;

        /// <summary>Two cubes, one slot: red (column 1) then blue wins.</summary>
        static string Small(string id) => @"{
  ""schemaVersion"": 1, ""levelId"": """ + id + @""", ""themeId"": ""default"", ""name"": ""Small"",
  ""picture"": { ""width"": 1, ""height"": 2, ""palette"": [""#e8424f"", ""#3fb6f2""], ""cells"": [1, 0] },
  ""edges"": ""bottom"", ""slotCount"": 1,
  ""tray"": { ""columns"": [ [ { ""id"": 0, ""color"": 1, ""count"": 1 } ], [ { ""id"": 1, ""color"": 0, ""count"": 1 } ] ] }
}";

        static WeeklyConfig Two() => new WeeklyConfig(3, new[]
        {
            new WeeklyTask("levels-2", WeeklyKind.Levels, 2, 20),
            new WeeklyTask("perfect-1", WeeklyKind.PerfectLevels, 1, 40),
        });

        GameSessionDriver Launch(bool weekly = true)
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
            driver.UseDaily(null, () => now);
            driver.EconomyEnabled = true;
            if (weekly) driver.UseWeekly(Two());
            scene.Home.ShowOnStart = true;
            scene.Navigation.ReadBackKey = false;
            return driver;
        }

        void Play(GameSessionDriver driver, string level)
        {
            scene.Home.Hide();
            Assert.That(driver.OpenLevel(level, false), Is.True);
            Assert.That(scene.PlayArea.TapColumn(1, "test"), Is.GreaterThanOrEqualTo(0), "red");
            for (int f = 0; f < 3000 && !driver.Session.Game.State.CanTap(0); f++) driver.Frame(Dt);
            Assert.That(scene.PlayArea.TapColumn(0, "test"), Is.GreaterThanOrEqualTo(0), "blue");
        }

        void Finish(GameSessionDriver driver)
        {
            for (int f = 0; f < 5000 && driver.Screen != FlowScreen.Won; f++) driver.Frame(Dt);
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Won));
        }

        static Button Pressed(RectTransform control)
        {
            Vector2 at = RectTransformUtility.WorldToScreenPoint(null, control.TransformPoint(control.rect.center));
            var hits = new List<RaycastResult>();
            EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = at }, hits);
            return hits.Count > 0 ? hits[0].gameObject.GetComponentInParent<Button>() : null;
        }

        [UnityTest]
        public IEnumerator AWinCountsInItsSaveAndTheRewardIsCollectedOnce()
        {
            yield return null;
            GameSessionDriver driver = Launch();
            yield return null;
            Play(driver, "small-a");
            Finish(driver);
            Assert.That((Saved.Weekly.Week.Value.Id, Saved.Weekly.Levels.Single(), Saved.CompletedCount), Is.EqualTo(("2026-W53", "small-a", 1)), "one save has both");
            scene.Home.Show();
            Button button = scene.Home.WeeklyButton;
            Assert.That(scene.Home.WeeklyLine.text, Is.EqualTo("Reward ready"));
            Assert.That(Pressed((RectTransform)button.transform), Is.SameAs(button), "a real tap reaches it");
            button.onClick.Invoke();
            WeeklyView view = scene.Home.Weekly;
            yield return null;
            Assert.That((view.IsOpen, scene.Navigation.Current), Is.EqualTo((true, ScreenRoute.Weekly)));
            Assert.That(view.Ends.text, Is.EqualTo("Ends in 10 min (Monday 00:00 UTC)"));
            Assert.That(Pressed((RectTransform)scene.Home.PlayButton.transform), Is.Null, "Home under it takes no tap");
            WeeklyView.Row levels = view.Rows.Single(r => r.TaskId == "levels-2"), perfect = view.Rows.Single(r => r.TaskId == "perfect-1");
            Assert.That((levels.State.text, levels.Collect.gameObject.activeSelf, perfect.Reward.text), Is.EqualTo(("1 / 2", false, "+40 coins")));
            Assert.That(Pressed((RectTransform)perfect.Collect.transform), Is.SameAs(perfect.Collect));
            int coins = driver.Coins;
            perfect.Collect.onClick.Invoke();
            perfect.Collect.onClick.Invoke(); // the same tap told twice
            Assert.That((driver.Coins, Saved.Wallet.Balance), Is.EqualTo((coins + 40, coins + 40)));
            Assert.That((perfect.State.text, perfect.State.gameObject.activeSelf, perfect.Collect.gameObject.activeSelf), Is.EqualTo(("Collected", true, false)));
            Assert.That(scene.Navigation.HandleBack(), Is.EqualTo(BackAction.CloseWeekly));
            Assert.That((view.IsOpen, scene.Home.IsOpen, scene.Home.WeeklyLine.text), Is.EqualTo((false, true, "1 / 2")));
            driver = Launch();
            yield return null;
            Assert.That((driver.CollectWeekly("perfect-1").Ok, driver.Coins), Is.EqualTo((false, coins + 40)), "opened again");
        }

        [UnityTest]
        public IEnumerator ALevelOpenOverMidnightCountsForTheWeekItIsWonIn()
        {
            yield return null;
            GameSessionDriver driver = Launch();
            yield return null;
            Play(driver, "small-a");
            Finish(driver);
            Play(driver, "small-b");
            now = now.AddMinutes(11);
            Finish(driver);
            WeeklyState saved = Saved.Weekly;
            Assert.That((saved.Week.Value.Id, saved.Levels.Single()), Is.EqualTo(("2027-W01", "small-b")));
            Assert.That((saved.Owed.Single().GrantId, saved.Owed.Single().Coins), Is.EqualTo(("weekly-2026-W53-perfect-1", 40)), "the old week's reward is kept");
            scene.Home.Show();
            Assert.That(scene.Home.OpenWeekly(), Is.True);
            WeeklyView view = scene.Home.Weekly;
            Assert.That((view.OwedShowing, view.OwedLine.text), Is.EqualTo((true, "From earlier weeks: 40 coins")));
            int coins = driver.Coins;
            view.OwedButton.onClick.Invoke();
            view.OwedButton.onClick.Invoke();
            Assert.That((driver.Coins, Saved.Weekly.Owed.Count, view.OwedShowing), Is.EqualTo((coins + 40, 0, false)));
        }

        [UnityTest]
        public IEnumerator WithoutTheFileThereIsNoButton()
        {
            yield return null;
            GameSessionDriver driver = Launch(weekly: false);
            yield return null;
            Assert.That((driver.Weekly, scene.Home.WeeklyButton.gameObject.activeSelf, scene.Home.OpenWeekly()), Is.EqualTo(((WeeklyChallengeService)null, false, false)));
        }
    }
}
