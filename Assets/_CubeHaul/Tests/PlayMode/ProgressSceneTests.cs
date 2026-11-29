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
            if (scene != null) UnityEngine.Object.Destroy(scene.Root);
            scene = null;
            if (Directory.Exists(dir)) Directory.Delete(dir, true);
        }

        string SavePath => Path.Combine(dir, "progress.json");

        static LevelRepository Levels() => LevelRepository.LoadDirectory("Assets/_CubeHaul/Levels/Content").ThrowIfErrors();

        /// <summary>The game "launched": the scene built, the levels and the save file given before it starts.</summary>
        GameSessionDriver Launch(bool start = false)
        {
            if (scene != null) UnityEngine.Object.Destroy(scene.Root);
            scene = GameSceneComposer.Compose();
            GameSessionDriver driver = scene.Session;
            driver.PlayOnStart = start;
            driver.enabled = start;
            scene.Trucks.AutoStep = false;
            driver.UseLevels(Levels());
            driver.UseProgressFile(SavePath);
            return driver;
        }

        [UnityTest]
        public IEnumerator AfterClosingAndReopeningThePlayerIsWhereTheyLeftOff()
        {
            // First launch: a new player, on level 1.
            GameSessionDriver driver = Launch();
            Assert.That(driver.ResumeIndex, Is.EqualTo(0));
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
            Assert.That(driver.Catalog[0].IsCompleted, Is.True);
            Assert.That(driver.Catalog[1].IsLocked, Is.False, "winning opens the next level");
            PlayerProgress saved = ProgressCodec.Read(File.ReadAllText(SavePath)).Progress;
            Assert.That(saved.IsCompleted("strawberry"), Is.True, "saved the moment it was won");
            Assert.That(saved.SelectedLevelId, Is.EqualTo("mushroom"));

            // Closed without pressing Next, and opened again: the game starts on level 2, by itself.
            driver = Launch(start: true);
            yield return null;
            yield return null;
            Assert.That(driver.ProgressStore.LastOutcome, Is.EqualTo(ProgressLoadOutcome.Loaded));
            Assert.That(driver.PlayingIndex, Is.EqualTo(1));
            Assert.That(scene.SessionControls.Title.text, Is.EqualTo("2/10 · Mushroom"));
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Start), "on the start screen");
            LevelCatalog catalog = driver.Catalog;
            Assert.That((catalog[0].IsCompleted, catalog[1].IsCompleted, catalog[1].IsLocked, catalog[2].IsLocked), Is.EqualTo((true, false, false, true)));

            // Going back to level 1 and closing again: it reopens there (the chosen level is remembered).
            driver.enabled = false;
            Assert.That(driver.BrowseLevel(-1), Is.True);
            Assert.That(driver.PlayingIndex, Is.EqualTo(0));
            driver = Launch();
            Assert.That(driver.ResumeIndex, Is.EqualTo(0));
            Assert.That(driver.Catalog[0].IsCompleted, Is.True, "and still completed");
        }

        [UnityTest]
        public IEnumerator TheTopBarOnlyGoesToOpenLevels()
        {
            GameSessionDriver driver = Launch();
            driver.LoadLevel(0);
            yield return null;
            SessionControls bar = scene.SessionControls;
            bar.enabled = true;
            yield return null;
            Assert.That(bar.NextButton.interactable, Is.False, "a new player: level 2 is locked");
            Assert.That(bar.PreviousButton.interactable, Is.False, "and there is nothing before level 1 that is open");
            bar.NextButton.onClick.Invoke();
            Assert.That(driver.PlayingIndex, Is.EqualTo(0), "a locked level is not opened");

            driver.Catalog.Complete(0);
            driver.LoadLevel(0);
            yield return null;
            Assert.That(bar.NextButton.interactable, Is.True);
            bar.NextButton.onClick.Invoke();
            Assert.That(scene.SessionControls.Title.text, Is.EqualTo("2/10 · Mushroom"));
            bar.NextButton.onClick.Invoke();
            Assert.That(driver.PlayingIndex, Is.EqualTo(0), "past the last open level, round to the first");

            // Unlock All (testing): every level.
            driver.UnlockAllLevels = true;
            bar.PreviousButton.onClick.Invoke();
            Assert.That(scene.SessionControls.Title.text, Is.EqualTo("10/10 · Watermelon"));
            Assert.That(driver.Catalog.Progress.IsCompleted("watermelon"), Is.False, "opening is not completing");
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
            Assert.That(driver.PlayingIndex, Is.EqualTo(0), "a fresh start on level 1");
            Assert.That(File.Exists(SavePath + ".unreadable"), Is.True, "the damaged save is kept aside");
            Assert.That(ProgressCodec.Read(File.ReadAllText(SavePath)).Ok, Is.True, "and a good save written in its place");
        }
    }
}
