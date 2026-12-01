using System.Collections;
using System.IO;
using System.Linq;
using CubeHaul.Gameplay.Flow;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Themes;
using CubeHaul.Levels;
using CubeHaul.Presentation.Session;
using CubeHaul.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CubeHaul.Tests.PlayMode
{
    /// <summary>
    /// Task 22 (docs/LEVEL_PACK.md): sample play-throughs of the starter pack in the game scene, one level of each
    /// theme, from the start screen to Picture complete, tapping the tray as a careful player (CarefulPlayer). The
    /// board shows the level in its theme's look; every cube goes, every truck comes home; no booster is needed.
    /// </summary>
    public class StarterPackSceneTests
    {
        const float Dt = 1 / 60f;

        GameSceneComposer.Composition scene;

        [TearDown]
        public void TearDown()
        {
            if (scene != null) Object.DestroyImmediate(scene.Root);
            scene = null;
        }

        static LevelRepository Levels() => LevelRepository.LoadDirectory("Assets/_CubeHaul/Levels/Content").ThrowIfErrors();
        static ThemeSet Themes() => ThemeSet.Read(File.ReadAllText("Assets/_CubeHaul/Levels/themes.json"));

        // One level of each theme in the game (the shelved themes' levels are not in the game: docs/LEVEL_PACK.md §6).
        static readonly string[] Samples = { "fox", "sunflower", "race-car", "letter-g" };

        [UnityTest]
        public IEnumerator OneLevelOfEachThemeIsPlayedToTheWinInTheScene([ValueSource(nameof(Samples))] string levelId)
        {
            yield return null; // the scene of the test before is gone
            scene = GameSceneComposer.Compose();
            GameSessionDriver driver = scene.Session;
            driver.PlayOnStart = false;
            driver.enabled = false;
            scene.Trucks.AutoStep = false;
            driver.UseLevels(Levels());
            ThemeSet themes = Themes();
            driver.UseThemes(themes);
            driver.UnlockAllLevels = true;

            Assert.That(driver.OpenLevel(levelId), Is.True);
            yield return null;
            LevelDefinition level = driver.Level;
            ThemeDefinition theme = driver.CurrentTheme;
            Assert.That(level.LevelId, Is.EqualTo(levelId));
            Assert.That(theme.ThemeId, Is.EqualTo(level.ThemeId));
            string title = $"{theme.LevelIds.ToList().IndexOf(levelId) + 1}/{theme.LevelIds.Count} · {level.Name}";
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Start));
            Assert.That(scene.Flow.StartTitle.text, Is.EqualTo(title));
            Assert.That(scene.SessionControls.Title.text, Is.EqualTo(title));
            Assert.That((scene.Grid.Field.Width, scene.Grid.Field.Height), Is.EqualTo((level.Picture.Width, level.Picture.Height)), "the board shows the level");
            Assert.That(scene.Grid.Field.VisibleCount, Is.EqualTo(level.Picture.CubeCount));
            Assert.That(Hex(scene.Preview.BoardTint), Is.EqualTo(theme.Visual.BoardColor.ToString()), "in its theme's look");

            scene.Flow.PlayButton.onClick.Invoke();
            driver.SetSpeed(3);
            int frames = 0, taps = 0;
            while (driver.Screen == FlowScreen.Playing && frames++ < 20_000)
            {
                taps += CarefulPlayer.Act(driver.Session, driver.Tap);
                driver.Frame(Dt);
                if (frames % 600 == 0) yield return null;
            }
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Won), $"{levelId}: {driver.Session.Game.Status} after {taps} taps");
            Assert.That(driver.Session.SlotBoostUsed, Is.False, "no booster needed");
            Assert.That(taps, Is.EqualTo(level.Tray.Columns.Sum(c => c.Length)), "every crate tapped once");
            Assert.That(driver.Session.Game.Board.Remaining, Is.Zero, "every cube collected");
            Assert.That((scene.Trucks.ActiveCount, driver.Session.TrucksOut), Is.EqualTo((0, 0)), "every truck home");
            Assert.That(driver.Catalog.Progress.IsCompleted(levelId), Is.True);
            // The board's cubes follow the game in the grid's LateUpdate: one frame later, none is left.
            yield return null;
            Assert.That(scene.Grid.Field.VisibleCount, Is.Zero, "the board shows no cube");
            Assert.That(scene.Flow.WonPanel.activeSelf, Is.True, "Picture complete!");
            Assert.That(scene.Flow.NextLabel.text, Is.EqualTo(driver.IsLastLevel ? "All themes" : "Next level"));
        }

        static string Hex(Color c)
        {
            Color32 c32 = c;
            return $"#{c32.r:x2}{c32.g:x2}{c32.b:x2}";
        }
    }
}
