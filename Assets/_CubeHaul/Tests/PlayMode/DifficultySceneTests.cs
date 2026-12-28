using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CubeHaul.Gameplay.Flow;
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
    /// Every level in five difficulties, in the game scene (docs/DIFFICULTY.md): a level's tile opens its page of
    /// difficulties, Very Easy open and the others locked; the chosen one is played with its name in the top bar; a win
    /// opens the next difficulty and Next plays it; the tile counts the difficulties won.
    /// </summary>
    public class DifficultySceneTests
    {
        const float Dt = 1 / 60f;
        GameSceneComposer.Composition scene;

        [TearDown]
        public void TearDown()
        {
            if (scene != null) UnityEngine.Object.DestroyImmediate(scene.Root);
            scene = null;
        }

        /// <summary>The levels and their other difficulties, as the level library gives them.</summary>
        static LevelRepository LevelsWithTiers()
        {
            var sources = new List<LevelSource>();
            foreach (string dir in new[] { "Assets/_CubeHaul/Levels/Content", "Assets/_CubeHaul/Levels/Content/Tiers" })
                foreach (string f in Directory.GetFiles(dir, "*.level.json").OrderBy(Path.GetFileName, LevelFileOrder.Instance))
                    sources.Add(new LevelSource(Path.GetFileName(f), File.ReadAllText(f)));
            return LevelRepository.Load(sources).ThrowIfErrors();
        }

        GameSessionDriver Launch()
        {
            scene = GameSceneComposer.Compose();
            GameSessionDriver driver = scene.Session;
            driver.PlayOnStart = false;
            driver.enabled = false;
            scene.Trucks.AutoStep = false;
            driver.UseLevels(LevelsWithTiers());
            driver.UseThemes(ThemeSet.Read(File.ReadAllText("Assets/_CubeHaul/Levels/themes.json")));
            driver.UseTiers(DifficultyTiers.Read(File.ReadAllText("Assets/_CubeHaul/Levels/difficulties.json")));
            return driver;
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

        [UnityTest]
        public IEnumerator ALevelIsPlayedInItsDifficultiesOneAfterAnother()
        {
            yield return null;
            GameSessionDriver driver = Launch();
            ThemeMenuView menu = scene.Menu;
            Assert.That(menu.ShowLevels(0), Is.True);
            yield return null;
            Assert.That(menu.Tiles.Count, Is.EqualTo(174), "a tile a level, not a tile a difficulty");
            // None won yet; the levels with a mechanic (Task 60) have no difficulties: -1, and no dots.
            Assert.That(menu.Tiles.Select(t => t.TiersDone), Is.EqualTo(menu.Tiles.Select(t => driver.Catalog.Layout.HasTiers(t.Level) ? 0 : -1)));
            Assert.That(menu.Tiles.Count(t => t.TiersDone < 0), Is.EqualTo(12), "Task 60's twelve in Animals");
            Assert.That(menu.Tiles[0].Locked, Is.False);
            Assert.That(menu.Tiles.Skip(1).All(t => t.Locked), Is.True);

            // Fish's tile: its five difficulties, Very Easy open.
            menu.Tiles[0].Button.onClick.Invoke();
            Assert.That(menu.Page, Is.EqualTo(MenuPage.Difficulties));
            Assert.That(menu.Title.text, Is.EqualTo("Fish"));
            Assert.That(menu.TierButtons.Select(b => b.Label.text), Is.EqualTo(new[] { "Very Easy", "Easy", "Medium", "Hard", "Extreme" }));
            Assert.That(menu.TierButtons.Select(b => b.Locked), Is.EqualTo(new[] { false, true, true, true, true }));
            menu.TierButtons[2].Button.onClick.Invoke();
            Assert.That(menu.Page, Is.EqualTo(MenuPage.Difficulties), "a locked difficulty does nothing");
            menu.BackButton.onClick.Invoke();
            Assert.That(menu.Page, Is.EqualTo(MenuPage.Levels), "back to the theme's levels");
            menu.Tiles[0].Button.onClick.Invoke();
            menu.TierButtons[0].Button.onClick.Invoke();
            Assert.That(menu.IsOpen, Is.False);
            Assert.That(driver.Level.LevelId, Is.EqualTo("fish-very-easy"));
            Assert.That(driver.Tier, Is.EqualTo(0));
            yield return null;
            Assert.That(scene.SessionControls.Title.text, Is.EqualTo("1/174 · Fish"));
            Assert.That(scene.SessionControls.DifficultyLabel.text, Is.EqualTo("Very Easy"));

            // Won: Next plays the same picture at Easy.
            yield return Win(driver);
            Assert.That(scene.Flow.NextLabel.text, Is.EqualTo("Next level"));
            scene.Flow.NextButton.onClick.Invoke();
            yield return null;
            Assert.That(driver.Level.LevelId, Is.EqualTo("fish-easy"));
            Assert.That(driver.Tier, Is.EqualTo(1));
            Assert.That(scene.SessionControls.Title.text, Is.EqualTo("1/174 · Fish"), "the same level");
            Assert.That(scene.SessionControls.DifficultyLabel.text, Is.EqualTo("Easy"));
            Assert.That(scene.Grid.Field.Width, Is.EqualTo(driver.Level.Picture.Width));
            Assert.That(driver.Level.Picture.Palette.Length, Is.GreaterThan(8), "Easy's background is busier than Very Easy's (Fish has eight colours)");

            // The menu agrees: Very Easy won, Easy open, Medium locked; the next level open; the tile has one dot filled.
            Assert.That(menu.ShowLevels(0), Is.True);
            yield return null;
            Assert.That(menu.Tiles[0].TiersDone, Is.EqualTo(1));
            Assert.That(menu.Tiles[0].Completed, Is.True);
            Assert.That(menu.Tiles[1].Locked, Is.False, "Very Easy won opens the next level");
            Assert.That(menu.ShowTiers(menu.Tiles[0].Level), Is.True);
            Assert.That(menu.TierButtons.Select(b => (b.Completed, b.Locked)), Is.EqualTo(new[] { (true, false), (false, false), (false, true), (false, true), (false, true) }));
            menu.Close();
        }

        [UnityTest]
        public IEnumerator ALevelOpensOnItsVeryEasy()
        {
            yield return null;
            GameSessionDriver driver = Launch();
            // Every Animal before Cat done (their Very Easy): Cat's tile opens its page on Very Easy, the others locked.
            foreach (string id in ThemeSet.Read(File.ReadAllText("Assets/_CubeHaul/Levels/themes.json")).Find("animals").LevelIds.TakeWhile(id => id != "cat"))
                driver.Catalog.Complete(driver.Catalog.IndexOf(id + "-very-easy"));
            ThemeMenuView menu = scene.Menu;
            menu.ShowLevels(0);
            yield return null;
            ThemeMenuView.LevelTile cat = menu.Tiles.First(t => driver.Catalog[t.Level].LevelId == "cat");
            Assert.That(cat.Locked, Is.False);
            cat.Button.onClick.Invoke();
            Assert.That(menu.TierButtons.Select(b => driver.Catalog[b.Level].LevelId), Is.EqualTo(new[] { "cat-very-easy", "cat-easy", "cat-medium", "cat-hard", "cat-extreme" }));
            Assert.That(menu.TierButtons.Select(b => b.Locked), Is.EqualTo(new[] { false, true, true, true, true }));
            menu.TierButtons[0].Button.onClick.Invoke();
            Assert.That(driver.Level.LevelId, Is.EqualTo("cat-very-easy"));
            Assert.That(driver.Tier, Is.EqualTo(0));
        }
    }
}
