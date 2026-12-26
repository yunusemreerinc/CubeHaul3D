using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using CubeHaul.Gameplay.Daily;
using CubeHaul.Gameplay.Flow;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Themes;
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
    /// Task 51 (docs/DAILY.md) in the game scene: Home's Daily Puzzle button makes today's puzzle in the background and
    /// opens it, restarting and leaving keep it, a win is saved apart from the levels and paid once, a game open over
    /// midnight counts for its own day, and the won panel leads Home. The clock is the test's, the save a temporary file.
    /// </summary>
    public class DailySceneTests
    {
        const float Dt = 1 / 60f;
        GameSceneComposer.Composition scene;
        string dir;
        DateTime now;

        [SetUp]
        public void SetUp()
        {
            dir = Path.Combine(Path.GetTempPath(), "cubehaul-daily-" + Guid.NewGuid().ToString("N"));
            now = new DateTime(2026, 12, 24, 18, 0, 0, DateTimeKind.Utc);
        }

        [TearDown]
        public void TearDown()
        {
            if (scene != null) UnityEngine.Object.DestroyImmediate(scene.Root);
            scene = null;
            if (Directory.Exists(dir)) Directory.Delete(dir, true);
        }

        string SavePath => Path.Combine(dir, "progress.json");

        GameSessionDriver Launch(bool withPool = true)
        {
            if (scene != null) UnityEngine.Object.DestroyImmediate(scene.Root);
            scene = GameSceneComposer.Compose();
            GameSessionDriver driver = scene.Session;
            driver.PlayOnStart = false;
            driver.enabled = false;
            scene.Trucks.AutoStep = false;
            driver.UseLevels(LevelRepository.LoadDirectory("Assets/_CubeHaul/Levels/Content").ThrowIfErrors());
            driver.UseThemes(ThemeSet.Read(File.ReadAllText("Assets/_CubeHaul/Levels/themes.json")));
            driver.UseProgressFile(SavePath);
            driver.EconomyEnabled = true;
            if (withPool) driver.UseDaily(DailyPool.Read(File.ReadAllText("Assets/_CubeHaul/Levels/daily-pool.json"), out _), () => now);
            scene.Home.ShowOnStart = true;
            scene.Navigation.ReadBackKey = false;
            return driver;
        }

        /// <summary>Taps Home's Daily Puzzle and waits until it opens.</summary>
        IEnumerator OpenFromHome()
        {
            Assert.That(scene.Home.IsOpen, Is.True);
            scene.Home.DailyButton.onClick.Invoke();
            float until = Time.realtimeSinceStartup + 30;
            while (scene.Home.IsOpen && Time.realtimeSinceStartup < until) yield return null;
            Assert.That(scene.Home.IsOpen, Is.False, "the puzzle opened: " + scene.Home.DailyLine.text);
        }

        IEnumerator Win(GameSessionDriver driver)
        {
            driver.StartPlaying();
            driver.SetSpeed(3);
            int frames = 0;
            while (driver.Screen != FlowScreen.Won && frames++ < 20_000)
            {
                CarefulPlayer.Act(driver.Session, driver.Tap);
                driver.Frame(Dt);
                if (frames % 600 == 0) yield return null;
            }
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Won), driver.Level.LevelId);
            yield return null;
        }

        static Button Pressed(RectTransform control)
        {
            Vector2 at = RectTransformUtility.WorldToScreenPoint(null, control.TransformPoint(control.rect.center));
            var hits = new List<RaycastResult>();
            EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = at }, hits);
            return hits.Count > 0 ? hits[0].gameObject.GetComponentInParent<Button>() : null;
        }

        [UnityTest]
        public IEnumerator HomeOpensTodaysPuzzleAndRestartKeepsIt()
        {
            yield return null;
            GameSessionDriver driver = Launch();
            yield return null;
            HomeView home = scene.Home;
            Assert.That(home.DailyLine.text, Is.EqualTo("Dec 24 · next in 6 h 0 min (00:00 UTC)"));
            // Every button of Home takes a real tap with the new one between them.
            foreach (Button b in new[] { home.PlayButton, home.DailyButton, home.ThemesButton, home.GarageButton, home.SettingsButton, home.TutorialButton })
                Assert.That(Pressed((RectTransform)b.transform), Is.SameAs(b), b.name);

            yield return OpenFromHome();
            Assert.That((driver.IsDaily, driver.Level.LevelId, driver.PlayingIndex, driver.Screen), Is.EqualTo((true, "daily-2026-12-24", -1, FlowScreen.Start)));
            Assert.That(driver.LevelTitle, Is.EqualTo("Daily · Dec 24"));
            Assert.That(driver.Paused, Is.False);
            Assert.That(driver.BrowseLevel(1), Is.False, "no neighbours");
            yield return null;
            Assert.That(scene.SessionControls.NextButton.interactable || scene.SessionControls.PreviousButton.interactable, Is.False);

            LevelDefinition level = driver.Level;
            driver.StartPlaying();
            Assert.That(driver.Restart(), Is.True);
            Assert.That((driver.Level, driver.IsDaily), Is.EqualTo((level, true)), "the same puzzle");
            Assert.That(scene.Navigation.LeaveLevel(), Is.True);
            Assert.That(home.IsOpen, Is.True, "left for Home");
            yield return OpenFromHome();
            Assert.That(LevelDefinitionWriter.ToJson(driver.Level), Is.EqualTo(LevelDefinitionWriter.ToJson(level)));
        }

        [UnityTest]
        public IEnumerator AWinIsSavedOncePaidOnceAndLeavesTheLevelsAlone()
        {
            GameSessionDriver driver = Launch();
            yield return null;
            int resume = driver.Catalog.ResumeIndex, coins = driver.Economy.Balance, finished = 0, levels = 0;
            driver.DailyFinished += (_, __) => finished++;
            driver.LevelFinished += _ => levels++;
            yield return OpenFromHome();
            now = now.AddHours(7); // midnight passes while it is open
            yield return Win(driver);
            Assert.That((finished, levels), Is.EqualTo((1, 0)));
            Assert.That(driver.LastReward.Coins, Is.EqualTo(driver.EconomyConfig.DailyCoins));
            PlayerProgress saved = ProgressCodec.Read(File.ReadAllText(SavePath)).Progress;
            Assert.That(saved.Daily.Days.Count, Is.EqualTo(1));
            Assert.That(saved.Daily.LastDay.Value.Id, Is.EqualTo("2026-12-24"), "its own day");
            Assert.That((saved.CompletedCount, saved.Wallet.Balance, driver.Catalog.ResumeIndex), Is.EqualTo((0, coins + driver.EconomyConfig.DailyCoins, resume)));

            // Won again: nothing more.
            driver.Restart();
            yield return Win(driver);
            Assert.That((driver.LastReward.Paid, driver.Economy.Balance), Is.EqualTo((false, coins + driver.EconomyConfig.DailyCoins)));

            // The won panel leads Home, where the next day waits; Continue plays the levels as before.
            Button next = scene.Flow.NextButton;
            Assert.That(next.GetComponentInChildren<Text>().text, Is.EqualTo("Back to Home"));
            next.onClick.Invoke();
            Assert.That(scene.Home.IsOpen, Is.True);
            StringAssert.StartsWith("Dec 25 · next in", scene.Home.DailyLine.text);
            now = now.AddHours(-7);
            scene.Home.Refresh();
            StringAssert.StartsWith("Solved · next in", scene.Home.DailyLine.text);
            scene.Home.PlayButton.onClick.Invoke();
            Assert.That((driver.IsDaily, driver.PlayingIndex), Is.EqualTo((false, resume)));
        }

        [UnityTest]
        public IEnumerator WithoutThePoolThereIsNoDailyButton()
        {
            GameSessionDriver driver = Launch(false);
            yield return null;
            Assert.That((driver.Daily, driver.OpenDaily()), Is.EqualTo(((DailyService)null, false)));
            Assert.That(scene.Home.DailyButton.gameObject.activeSelf, Is.False);
            Assert.That(scene.Home.OpenDaily(), Is.False);
            Assert.That(scene.Home.IsOpen, Is.True);
        }
    }
}
