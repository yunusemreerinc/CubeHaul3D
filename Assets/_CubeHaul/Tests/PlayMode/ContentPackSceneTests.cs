using System;
using System.Collections;
using System.IO;
using System.Linq;
using CubeHaul.Domain;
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
using UnityEngine.TestTools;

namespace CubeHaul.Tests.PlayMode
{
    /// <summary>
    /// Task 60 (docs/CONTENT_PACK_100.md) in the game scene: the levels with mechanics opened from the menu, their rule
    /// introduced on the start screen until it is won with, played to the win with a restart on the way, the boosters, and
    /// an old player's save. The save is a temporary file.
    /// </summary>
    public class ContentPackSceneTests
    {
        const float Dt = 1 / 60f;
        GameSceneComposer.Composition scene;
        string dir;

        [SetUp]
        public void SetUp() => dir = Path.Combine(Path.GetTempPath(), "cubehaul-pack-" + Guid.NewGuid().ToString("N"));

        [TearDown]
        public void TearDown()
        {
            if (scene != null) UnityEngine.Object.DestroyImmediate(scene.Root);
            scene = null;
            if (Directory.Exists(dir)) Directory.Delete(dir, true);
        }

        string SavePath => Path.Combine(dir, "progress.json");
        PlayerProgress Saved() => ProgressCodec.Read(File.ReadAllText(SavePath)).Progress;

        static LevelRepository Levels() => LevelRepository.LoadDirectory("Assets/_CubeHaul/Levels/Content").ThrowIfErrors();
        static ThemeSet Themes() => ThemeSet.Read(File.ReadAllText("Assets/_CubeHaul/Levels/themes.json"));

        /// <summary>The game's own levels and themes, each level played from its own file (no difficulties here).</summary>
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
            driver.EconomyEnabled = true;
            scene.Navigation.ReadBackKey = false;
            return driver;
        }

        static IEnumerator Win(GameSessionDriver driver)
        {
            driver.SetSpeed(3);
            int frames = 0;
            while (driver.Screen == FlowScreen.Playing && frames++ < 20_000)
            {
                CarefulPlayer.Act(driver.Session, driver.Tap);
                driver.Frame(Dt);
                if (frames % 600 == 0) yield return null;
            }
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Won), driver.Level.LevelId);
        }

        // Every mechanic, both together and all five themes with new levels.
        static readonly string[] Samples =
        {
            "mystery-ladybug", "crates-bumble-bee", "ice-lost-feather", "layers-river-pebbles", "keys-little-garage", "roads-toll-booth",
            "small-a", "small-c", "crossing-harvest-market",
        };

        [UnityTest]
        public IEnumerator ALevelWithAMechanicIsIntroducedRestartedAndWonInTheScene([ValueSource(nameof(Samples))] string levelId)
        {
            yield return null; // the scene of the test before is gone
            GameSessionDriver driver = Launch();
            driver.UnlockAllLevels = true;
            string plain = scene.Flow.StartBody.text;
            Assert.That(driver.OpenLevel(levelId), Is.True);
            yield return null;
            LevelDefinition level = driver.Level;
            Assert.That((driver.Screen, driver.NewMechanic), Is.EqualTo((FlowScreen.Start, level.Rules.Mechanics[0])));
            Assert.That(scene.Flow.StartBody.text, Is.EqualTo(MechanicIntros.TextOf(level.Rules.Mechanics[0])).And.Not.EqualTo(plain), "the new rule, in short");
            StringAssert.EndsWith(level.Name, scene.Flow.StartTitle.text);
            scene.Flow.PlayButton.onClick.Invoke();

            // Some of it, then from the beginning.
            driver.SetSpeed(3);
            for (int f = 0; f < 200 && driver.Screen == FlowScreen.Playing; f++)
            {
                CarefulPlayer.Act(driver.Session, driver.Tap);
                driver.Frame(Dt);
            }
            Assert.That(driver.Session.Game.Board.Remaining, Is.LessThan(level.CubeCount));
            scene.SessionControls.RestartButton.onClick.Invoke();
            Assert.That((driver.Screen, driver.Session.Game.Board.Remaining), Is.EqualTo((FlowScreen.Playing, level.CubeCount)), "restarted at once, every cube back");

            yield return Win(driver);
            yield return null;
            Assert.That(driver.Session.SlotBoostUsed, Is.False, "no booster needed");
            Assert.That((driver.Session.Game.Board.Remaining, scene.Grid.Field.VisibleCount, scene.Trucks.ActiveCount), Is.EqualTo((0, 0, 0)));
            Assert.That(Saved().IsCompleted(levelId), Is.True, "saved");

            // Won with once: a level with only that rule no longer explains it, and a classic one never does.
            Assert.That(driver.LoadLevel(driver.Catalog.IndexOf(levelId)), Is.True);
            Assert.That((driver.Screen, driver.NewMechanic), Is.EqualTo((FlowScreen.Playing, (string)null)));
            driver.OpenLevel("fish");
            yield return null; // the panel follows the driver at the end of the frame
            Assert.That((driver.Screen, driver.NewMechanic, scene.Flow.StartBody.text), Is.EqualTo((FlowScreen.Start, (string)null, plain)));
        }

        [UnityTest]
        public IEnumerator TheBoostersWorkOnALevelWithAMechanic()
        {
            yield return null;
            GameSessionDriver driver = Launch();
            driver.EconomyEnabled = false;
            driver.UnlockAllLevels = true;
            driver.OpenLevel("ice-winter-reeds");
            driver.StartPlaying();
            yield return null;
            int slots = driver.Session.Game.State.SlotCount, tray = driver.Session.Game.State.TrayCount();
            for (int f = 0; f < 5; f++) driver.Frame(Dt);
            driver.Tap(0);
            driver.Frame(Dt);
            Assert.That(driver.Session.Game.State.TrayCount(), Is.LessThan(tray));
            Assert.That(driver.CanUndo && driver.Undo(), Is.True);
            Assert.That((driver.Session.Game.State.TrayCount(), driver.Session.Game.Board.Remaining), Is.EqualTo((tray, driver.Level.CubeCount)), "as before the tap");
            Assert.That(driver.AddSlot(), Is.True);
            Assert.That(driver.Session.Game.State.SlotCount, Is.EqualTo(slots + 1));
            yield return Win(driver);
        }

        [UnityTest]
        public IEnumerator AnOldPlayersSaveFindsTheNewLevelsInTheMenuAndTheGallery()
        {
            yield return null;
            var old = new PlayerProgress { SelectedLevelId = "fox", TutorialVersion = 1 };
            LevelRepository levels = Levels();
            foreach (string id in Themes().Find("animals").LevelIds.Where(id => !levels.Get(id).HasMechanics))
            {
                old.MarkCompleted(id);
                old.Wallet.MarkRewarded(id, old.BestStars(id)); // as the game writes it: opening the economy settles every level won before
            }
            old.Wallet.TryCredit(777, "test", null, out _);
            old.Wallet.MarkStarterGranted();
            Directory.CreateDirectory(dir);
            File.WriteAllText(SavePath, ProgressCodec.Write(old));

            GameSessionDriver driver = Launch();
            Assert.That((driver.Catalog.CompletedCount, driver.Coins), Is.EqualTo((188, 777)));
            ThemeMenuView menu = scene.Menu;
            menu.ShowThemes();
            Assert.That(menu.Cards[0].Progress.text, Is.EqualTo("188/200 levels"));
            Assert.That(menu.Cards[1].Locked, Is.False, "what was open stays open");
            menu.ShowLevels(0);
            yield return null;
            Assert.That(menu.Tiles.Take(188).All(t => t.Completed && !t.Locked), Is.True);
            Assert.That(menu.Tiles.Skip(188).Select(t => t.Locked), Is.EqualTo(new[] { false }.Concat(Enumerable.Repeat(true, 11))));
            menu.Tiles[188].Button.onClick.Invoke();
            Assert.That(menu.IsOpen, Is.False);
            Assert.That((driver.Level.LevelId, driver.NewMechanic), Is.EqualTo(("mystery-ladybug", "mystery")));
            Assert.That(scene.SessionControls.Title.text, Is.EqualTo("189/200 · Spotted Ladybug"));
            driver.StartPlaying();
            yield return Win(driver);
            Assert.That(driver.Coins, Is.GreaterThan(777), "a new level pays as every level does");
            Assert.That(Saved().CompletedCount, Is.EqualTo(189));

            scene.Home.Show();
            yield return null;
            Assert.That(scene.Home.GalleryLine.text, Is.EqualTo("189/965 pictures"));
            Assert.That(scene.Home.OpenGallery(), Is.True);
            yield return null;
            Assert.That(scene.Home.Gallery.Listed.Count, Is.EqualTo(965));
            Assert.That(scene.Home.Gallery.Listed.Count(e => e.IsCollected), Is.EqualTo(189));
        }
    }
}
