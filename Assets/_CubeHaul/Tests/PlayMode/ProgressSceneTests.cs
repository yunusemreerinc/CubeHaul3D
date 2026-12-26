using System;
using System.Collections;
using System.IO;
using System.Text.RegularExpressions;
using CubeHaul.Gameplay.Flow;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Levels;
using CubeHaul.Presentation.Session;
using CubeHaul.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CubeHaul.Tests.PlayMode
{
    /// <summary>
    /// Task 19 acceptance (docs/PROGRESS.md), in the game scene: a won level is saved, and after the game is closed and
    /// opened again (the scene built anew on the same save file) the player is on the next level with the first one
    /// completed. The top bar only goes to open levels. A damaged save does not stop the game. The save is a temporary
    /// file here, never the player's own.
    /// </summary>
    public class ProgressSceneTests
    {
        const float Dt = 1 / 60f;
        GameSceneComposer.Composition scene;
        string dir;

        [SetUp]
        public void SetUp() => dir = Path.Combine(Path.GetTempPath(), "cubehaul-progress-" + Guid.NewGuid().ToString("N"));

        [TearDown]
        public void TearDown()
        {
            // At once: the next test builds its scene (and its EventSystem) right away.
            if (scene != null) UnityEngine.Object.DestroyImmediate(scene.Root);
            scene = null;
            if (Directory.Exists(dir)) Directory.Delete(dir, true);
        }

        string SavePath => Path.Combine(dir, "progress.json");

        static LevelRepository Levels() => LevelRepository.LoadDirectory("Assets/_CubeHaul/Levels/Content").ThrowIfErrors();
        static Gameplay.Themes.ThemeSet Themes() => Gameplay.Themes.ThemeSet.Read(File.ReadAllText("Assets/_CubeHaul/Levels/themes.json"));

        /// <summary>The game "launched": the scene built, the levels and the save file given before it starts.</summary>
        GameSessionDriver Launch(bool start = false)
        {
            // The game closed: gone at once, so the new scene makes its own EventSystem (a deferred Destroy would leave the
            // old one alive for this frame, the new scene would find it and make none, and none would remain).
            if (scene != null) UnityEngine.Object.DestroyImmediate(scene.Root);
            scene = GameSceneComposer.Compose();
            GameSessionDriver driver = scene.Session;
            driver.PlayOnStart = start;
            driver.enabled = start;
            scene.Trucks.AutoStep = false;
            driver.UseLevels(Levels());
            driver.UseThemes(Themes()); // as in the game (Task 20): Animals first, Fish its first level
            driver.UseProgressFile(SavePath);
            return driver;
        }

        [UnityTest]
        public IEnumerator AfterClosingAndReopeningThePlayerIsWhereTheyLeftOff()
        {
            // First launch: a new player, on the first level (Animals: Fish).
            GameSessionDriver driver = Launch();
            int fish = driver.Catalog.IndexOf("fish"), chick = driver.Catalog.IndexOf("chick"), frog = driver.Catalog.IndexOf("frog");
            Assert.That(driver.ResumeIndex, Is.EqualTo(fish));
            Assert.That(driver.LoadLevel(driver.ResumeIndex), Is.True);
            Assert.That(driver.ProgressStore.LastOutcome, Is.EqualTo(ProgressLoadOutcome.New));
            Assert.That(File.Exists(SavePath), Is.True, "choosing a level saves it");
            driver.AutoPlay = true;
            driver.SetSpeed(3);
            int frames = 0;
            while (driver.Screen == FlowScreen.Playing && frames++ < 12_000)
            {
                driver.Frame(Dt);
                if (frames % 600 == 0) yield return null;
            }
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Won));
            Assert.That(driver.Catalog[fish].IsCompleted, Is.True);
            Assert.That(driver.Catalog[chick].IsLocked, Is.False, "winning opens the next level");
            PlayerProgress saved = ProgressCodec.Read(File.ReadAllText(SavePath)).Progress;
            Assert.That(saved.IsCompleted("fish"), Is.True, "saved the moment it was won");
            Assert.That(saved.SelectedLevelId, Is.EqualTo("chick"));

            // Closed without pressing Next, and opened again: the game starts on the next level, by itself.
            driver = Launch(start: true);
            yield return null;
            yield return null;
            Assert.That(driver.ProgressStore.LastOutcome, Is.EqualTo(ProgressLoadOutcome.Loaded));
            Assert.That(driver.PlayingIndex, Is.EqualTo(chick));
            Assert.That(scene.SessionControls.Title.text, Is.EqualTo("2/106 · Chick"));
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Start), "on the start screen");
            LevelCatalog catalog = driver.Catalog;
            Assert.That((catalog[fish].IsCompleted, catalog[chick].IsCompleted, catalog[chick].IsLocked, catalog[frog].IsLocked), Is.EqualTo((true, false, false, true)));

            // Going back to the first level and closing again: it reopens there (the chosen level is remembered).
            driver.enabled = false;
            Assert.That(driver.BrowseLevel(-1), Is.True);
            Assert.That(driver.PlayingIndex, Is.EqualTo(fish));
            driver = Launch();
            Assert.That(driver.ResumeIndex, Is.EqualTo(fish));
            Assert.That(driver.Catalog[fish].IsCompleted, Is.True, "and still completed");
        }

        [UnityTest]
        public IEnumerator TheTopBarOnlyGoesToOpenLevels()
        {
            GameSessionDriver driver = Launch();
            int fish = driver.Catalog.IndexOf("fish");
            driver.LoadLevel(driver.ResumeIndex);
            yield return null;
            SessionControls bar = scene.SessionControls;
            bar.enabled = true;
            yield return null;
            Assert.That(driver.PlayingIndex, Is.EqualTo(fish));
            Assert.That(bar.NextButton.interactable, Is.False, "a new player: the next animal is locked");
            Assert.That(bar.PreviousButton.interactable, Is.False, "and nothing else in the theme is open");
            bar.NextButton.onClick.Invoke();
            Assert.That(driver.PlayingIndex, Is.EqualTo(fish), "a locked level is not opened");

            driver.Catalog.Complete(fish);
            driver.LoadLevel(fish);
            yield return null;
            Assert.That(bar.NextButton.interactable, Is.True);
            bar.NextButton.onClick.Invoke();
            Assert.That(scene.SessionControls.Title.text, Is.EqualTo("2/106 · Chick"));
            bar.NextButton.onClick.Invoke();
            Assert.That(driver.PlayingIndex, Is.EqualTo(fish), "past the last open level of the theme, round to its first");

            // Unlock All (testing): every level, still within the theme.
            driver.UnlockAllLevels = true;
            bar.PreviousButton.onClick.Invoke();
            Assert.That(scene.SessionControls.Title.text, Is.EqualTo("106/106 · Grand Peacock Fan"));
            Assert.That(driver.Catalog.Progress.IsCompleted("mystery-peacock-fan"), Is.False, "opening is not completing");
        }

        [UnityTest]
        public IEnumerator ADamagedSaveDoesNotStopTheGame()
        {
            Directory.CreateDirectory(dir);
            File.WriteAllText(SavePath, "{ \"format\": \"cubehaul.progress\", \"schemaVersion\": 1, \"selec");
            LogAssert.Expect(LogType.Warning, new Regex("saved progress could not be read"));
            GameSessionDriver driver = Launch(start: true);
            yield return null;
            yield return null;
            Assert.That(driver.ProgressStore.LastOutcome, Is.EqualTo(ProgressLoadOutcome.Reset));
            Assert.That(driver.Level.LevelId, Is.EqualTo("fish"), "a fresh start on the first level");
            Assert.That(File.Exists(SavePath + ".unreadable"), Is.True, "the damaged save is kept aside");
            Assert.That(ProgressCodec.Read(File.ReadAllText(SavePath)).Ok, Is.True, "and a good save written in its place");
        }
    }
}
