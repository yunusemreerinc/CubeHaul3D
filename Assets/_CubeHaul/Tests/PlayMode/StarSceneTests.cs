using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Flow;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Gameplay.Themes;
using CubeHaul.Levels;
using CubeHaul.Presentation.Session;
using CubeHaul.UI;
using CubeHaul.UI.Hud;
using CubeHaul.UI.Menu;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CubeHaul.Tests.PlayMode
{
    /// <summary>
    /// Task 36 acceptance (docs/STARS.md), in the game scene: a win shows its stars and why on the won panel and is saved
    /// with its best stars and a result id; help (undo, +1 Slot) costs stars and undoing does not hide it; a retry is
    /// judged on its own; 1x and 3x earn the same; a play left half way records nothing; a lower score never lowers the
    /// best; the level menu shows the best stars, 1 for a level won before stars were measured.
    /// </summary>
    public class StarSceneTests
    {
        const float Dt = 1 / 60f;
        GameSceneComposer.Composition scene;
        string dir;

        [SetUp]
        public void SetUp() => dir = Path.Combine(Path.GetTempPath(), "cubehaul-stars-" + Guid.NewGuid().ToString("N"));

        [TearDown]
        public void TearDown()
        {
            if (scene != null) UnityEngine.Object.DestroyImmediate(scene.Root);
            scene = null;
            if (Directory.Exists(dir)) Directory.Delete(dir, true);
        }

        string SavePath => Path.Combine(dir, "progress.json");

        /// <summary>1 x 2, trucks from the bottom only, one slot: a blue cube on a red one. Red (column 1) then blue wins; blue first is stuck.</summary>
        static string OneSlot(string id) => @"{
  ""schemaVersion"": 1, ""levelId"": """ + id + @""", ""themeId"": ""default"", ""name"": ""One slot"",
  ""picture"": { ""width"": 1, ""height"": 2, ""palette"": [""#e8424f"", ""#3fb6f2""], ""cells"": [1, 0] },
  ""edges"": ""bottom"", ""slotCount"": 1,
  ""tray"": { ""columns"": [ [ { ""id"": 0, ""color"": 1, ""count"": 1 } ], [ { ""id"": 1, ""color"": 0, ""count"": 1 } ] ] }
}";

        /// <summary>The scene on two small levels of its own (a catalog without themes), saving to a file of the test's.</summary>
        GameSessionDriver Launch()
        {
            if (scene != null) UnityEngine.Object.DestroyImmediate(scene.Root);
            scene = GameSceneComposer.Compose();
            GameSessionDriver driver = scene.Session;
            driver.PlayOnStart = false;
            driver.enabled = false;
            scene.Trucks.AutoStep = false;
            driver.UseLevels(LevelRepository.Load(new[]
            {
                new LevelSource("level-01-star-a.level.json", OneSlot("star-a")),
                new LevelSource("level-02-star-b.level.json", OneSlot("star-b")),
            }).ThrowIfErrors());
            driver.UseProgressFile(SavePath);
            scene.Navigation.ReadBackKey = false;
            return driver;
        }

        /// <summary>The levels and their other difficulties, as the level library gives them.</summary>
        static LevelRepository LevelsWithTiers()
        {
            var sources = new List<LevelSource>();
            foreach (string folder in new[] { "Assets/_CubeHaul/Levels/Content", "Assets/_CubeHaul/Levels/Content/Tiers" })
                foreach (string f in Directory.GetFiles(folder, "*.level.json").OrderBy(Path.GetFileName, LevelFileOrder.Instance))
                    sources.Add(new LevelSource(Path.GetFileName(f), File.ReadAllText(f)));
            return LevelRepository.Load(sources).ThrowIfErrors();
        }

        /// <summary>The real levels, difficulties and themes (the menu's tiles), saving to the test's file.</summary>
        GameSessionDriver LaunchGame()
        {
            if (scene != null) UnityEngine.Object.DestroyImmediate(scene.Root);
            scene = GameSceneComposer.Compose();
            GameSessionDriver driver = scene.Session;
            driver.PlayOnStart = false;
            driver.enabled = false;
            scene.Trucks.AutoStep = false;
            driver.UseLevels(LevelsWithTiers());
            driver.UseTiers(DifficultyTiers.Read(File.ReadAllText("Assets/_CubeHaul/Levels/difficulties.json")));
            driver.UseThemes(ThemeSet.Read(File.ReadAllText("Assets/_CubeHaul/Levels/themes.json")));
            driver.UseProgressFile(SavePath);
            scene.Navigation.ReadBackKey = false;
            return driver;
        }

        int Tap(int col) => scene.PlayArea.TapColumn(col, "test");

        static void Run(GameSessionDriver driver, int frames)
        {
            for (int f = 0; f < frames; f++) driver.Frame(Dt);
        }

        /// <summary>Plays on until the game is stuck (and its panel up).</summary>
        static void UntilStuck(GameSessionDriver driver)
        {
            for (int f = 0; f < 3000 && driver.Screen != FlowScreen.Stuck; f++) driver.Frame(Dt);
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Stuck));
        }

        /// <summary>Red, then blue: the win, with the panel up.</summary>
        void WinCleanly(GameSessionDriver driver)
        {
            Assert.That(Tap(1), Is.GreaterThanOrEqualTo(0), "red");
            for (int f = 0; f < 3000 && !driver.Session.Game.State.CanTap(0); f++) driver.Frame(Dt);
            Assert.That(Tap(0), Is.GreaterThanOrEqualTo(0), "blue");
            for (int f = 0; f < 5000 && driver.Screen != FlowScreen.Won; f++) driver.Frame(Dt);
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Won));
        }

        [UnityTest]
        public IEnumerator AWinWithoutHelpShowsThreeStarsAndIsSaved()
        {
            yield return null; // the scene of the test before is gone, with its EventSystem
            GameSessionDriver driver = Launch();
            var finished = new List<LevelResult>();
            driver.LevelFinished += finished.Add;
            Assert.That(driver.OpenLevel("star-a", false), Is.True);
            Assert.That(driver.Catalog.IsUnlocked(1), Is.False);
            WinCleanly(driver);
            yield return null;

            LevelResult r = driver.LastResult;
            Assert.That(r, Is.Not.Null);
            Assert.That(finished, Is.EqualTo(new[] { r }), "reported once");
            Assert.That((r.LevelId, r.Stars, r.HelpUsed, r.Retries, r.FirstWin, r.BestStars), Is.EqualTo(("star-a", 3, 0, 0, true, 3)));
            Assert.That(r.ResultId, Is.EqualTo("result-000001-star-a"));
            GameFlowView flow = scene.Flow;
            Assert.That(flow.WonPanel.activeSelf && flow.WonStars.gameObject.activeSelf, Is.True);
            Assert.That(flow.WonStars.Shown, Is.EqualTo(3));
            for (int i = 0; i < StarRow.Count; i++)
            {
                Assert.That(flow.WonStars[i].color, Is.EqualTo(StarRow.Earned));
                Assert.That(flow.WonStars[i].sprite, Is.SameAs(UiShapes.Star), "the star shape made at run time");
            }
            Assert.That(flow.WonBody.text, Is.EqualTo("No help used: 3 stars.\nBest: 3 of 3 stars."));
            // Saved at once: the level, its stars, the result count; the next level opens as before.
            string saved = File.ReadAllText(SavePath);
            StringAssert.Contains("\"schemaVersion\": " + PlayerProgress.CurrentSchemaVersion, saved);
            StringAssert.Contains("\"bestStars\": { \"star-a\": 3 }", saved);
            StringAssert.Contains("\"resultSequence\": 1", saved);
            Assert.That(driver.Catalog.IsUnlocked(1), Is.True);
            // The panel staying up records nothing more.
            Run(driver, 120);
            yield return null;
            Assert.That(finished.Count, Is.EqualTo(1));
            Assert.That(File.ReadAllText(SavePath), Is.EqualTo(saved));

            // Next level: a new play, no result until it is won.
            flow.NextButton.onClick.Invoke();
            Assert.That((driver.Level.LevelId, driver.LastResult), Is.EqualTo(("star-b", (LevelResult)null)));
        }

        [UnityTest]
        public IEnumerator UndoCostsAStarAndALowerScoreKeepsTheBest()
        {
            yield return null;
            GameSessionDriver driver = Launch();
            Assert.That(driver.OpenLevel("star-a", false), Is.True);
            WinCleanly(driver);
            Assert.That(driver.LastResult.Stars, Is.EqualTo(3));

            // Again, blue first: stuck; undone, then won. One help: 2 stars, and the best stays 3.
            driver.Restart();
            Assert.That(Tap(0), Is.GreaterThanOrEqualTo(0), "blue first");
            UntilStuck(driver);
            Assert.That(driver.Undo(), Is.True);
            Assert.That(driver.Help.Undos, Is.EqualTo(1), "counted, though the move is gone");
            WinCleanly(driver);
            yield return null;
            LevelResult r = driver.LastResult;
            Assert.That((r.Undos, r.HelpUsed, r.Stars, r.PreviousBest, r.BestStars, r.NewBest, r.FirstWin), Is.EqualTo((1, 1, 2, 3, 3, false, false)));
            Assert.That(r.ResultId, Is.EqualTo("result-000002-star-a"));
            Assert.That(scene.Flow.WonStars.Shown, Is.EqualTo(2));
            Assert.That(scene.Flow.WonStars[2].color, Is.EqualTo(StarRow.Missing));
            Assert.That(scene.Flow.WonBody.text, Is.EqualTo("1 help used: 2 stars (3 stars with no help).\nBest: 3 of 3 stars."));
            StringAssert.Contains("\"bestStars\": { \"star-a\": 3 }", File.ReadAllText(SavePath));
            StringAssert.Contains("\"resultSequence\": 2", File.ReadAllText(SavePath));
        }

        [UnityTest]
        public IEnumerator ARetryIsJudgedOnItsOwnAndPlusOneSlotIsHelp()
        {
            yield return null;
            GameSessionDriver driver = Launch();
            Assert.That(driver.OpenLevel("star-a", false), Is.True);
            // Stuck, then +1 Slot: won with one help.
            Assert.That(Tap(0), Is.GreaterThanOrEqualTo(0));
            UntilStuck(driver);
            Assert.That(driver.AddSlot(), Is.True);
            for (int f = 0; f < 5000 && driver.Screen != FlowScreen.Won; f++)
            {
                if (driver.Session.Game.State.CanTap(1)) Tap(1);
                driver.Frame(Dt);
            }
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Won));
            Assert.That((driver.LastResult.SlotAdds, driver.LastResult.Stars), Is.EqualTo((1, 2)));
            Assert.That(driver.Catalog.Progress.BestStars("star-a"), Is.EqualTo(2));

            // Stuck again, Retry, then won cleanly: the retry's own play counts, 3 stars, a new best.
            driver.Restart();
            Assert.That(Tap(0), Is.GreaterThanOrEqualTo(0));
            UntilStuck(driver);
            scene.Flow.RetryButton.onClick.Invoke();
            Assert.That((driver.Screen, driver.LastResult, driver.Help.HelpUsed), Is.EqualTo((FlowScreen.Playing, (LevelResult)null, 0)));
            WinCleanly(driver);
            yield return null;
            LevelResult r = driver.LastResult;
            Assert.That((r.Stars, r.HelpUsed, r.Retries, r.PreviousBest, r.BestStars, r.NewBest), Is.EqualTo((3, 0, 2, 2, 3, true)));
            Assert.That(scene.Flow.WonBody.text, Is.EqualTo("No help used: 3 stars.\nNew best: 3 of 3 stars!"));
        }

        [UnityTest]
        public IEnumerator SpeedNeverChangesTheStars()
        {
            yield return null;
            GameSessionDriver driver = Launch();
            var stars = new List<int>();
            var seconds = new List<double>();
            foreach (int speed in new[] { 1, 3 })
            {
                driver.SetSpeed(speed);
                Assert.That(driver.OpenLevel("star-a", false), Is.True);
                WinCleanly(driver);
                Assert.That(driver.LastResult.Speed, Is.EqualTo(speed));
                stars.Add(driver.LastResult.Stars);
                seconds.Add(driver.LastResult.RealSeconds);
            }
            Assert.That(stars, Is.EqualTo(new[] { 3, 3 }));
            Assert.That(seconds[1], Is.LessThan(seconds[0]), "3x is quicker, and earns the same");
            yield return null;
        }

        [UnityTest]
        public IEnumerator APlayLeftHalfWayRecordsNothing()
        {
            yield return null;
            GameSessionDriver driver = Launch();
            Assert.That(driver.OpenLevel("star-a", false), Is.True);
            string before = File.ReadAllText(SavePath); // the level chosen
            Assert.That(Tap(0), Is.GreaterThanOrEqualTo(0));
            UntilStuck(driver);
            Assert.That(driver.Undo(), Is.True);
            Assert.That(driver.Leave(), Is.True, "back to the menus");
            Assert.That((driver.Screen, driver.LastResult, driver.Help.HelpUsed), Is.EqualTo((FlowScreen.Start, (LevelResult)null, 0)));
            Assert.That(File.ReadAllText(SavePath), Is.EqualTo(before), "nothing saved");
            Assert.That((driver.Progress.CompletedCount, driver.Progress.ResultSequence), Is.EqualTo((0, 0)));
            // Closed and opened again: still nothing.
            driver = Launch();
            Assert.That(driver.OpenLevel("star-a", false), Is.True);
            Assert.That((driver.Progress.IsCompleted("star-a"), driver.Progress.BestStars("star-a")), Is.EqualTo((false, 0)));
            yield return null;
        }

        [UnityTest]
        public IEnumerator TheLevelMenuShowsTheBestStarsAndOneForAnOlderWin()
        {
            yield return null;
            // A save from before stars (schema 2) with the first level won; the second won with 2 stars since.
            GameSessionDriver probe = LaunchGame();
            LevelCatalog c = probe.Catalog;
            const int theme = 0;
            IReadOnlyList<int> levels = c.Layout.LevelsOf(theme);
            int first = levels[0], second = levels[1];
            Assert.That(c.Layout.HasTiers(first), Is.True);
            string firstEasy = c[c.TierStart(first)].LevelId, secondEasy = c[c.TierStart(second)].LevelId;
            string[] old = { firstEasy };
            Directory.CreateDirectory(dir);
            File.WriteAllText(SavePath, "{\n  \"format\": \"cubehaul.progress\",\n  \"schemaVersion\": 2,\n  \"selectedLevelId\": \"" + firstEasy + "\",\n" +
                                        "  \"completedLevelIds\": [\"" + firstEasy + "\"],\n  \"tutorialVersion\": 1,\n  \"checksum\": \"" +
                                        ProgressCodec.Checksum(2, firstEasy, old, 1) + "\"\n}\n");

            GameSessionDriver driver = LaunchGame();
            Assert.That(driver.Progress.IsLegacyCompletion(firstEasy), Is.True, "kept, as won before stars");
            int secondIndex = driver.Catalog.TierStart(second);
            driver.Catalog.Complete(secondIndex, new LevelResult(secondEasy, true, hints: 1));
            ThemeMenuView menu = scene.Menu;
            Assert.That(menu.ShowLevels(theme), Is.True);
            yield return null;
            ThemeMenuView.LevelTile a = menu.Tiles[0], b = menu.Tiles[1], unplayed = menu.Tiles[2];
            Assert.That((a.BestStars, a.LegacyStars, a.Stars.Shown), Is.EqualTo((1, true, 1)), "an older win: 1 star, never more");
            Assert.That((b.BestStars, b.LegacyStars, b.Stars.Shown), Is.EqualTo((2, false, 2)));
            Assert.That((unplayed.BestStars, unplayed.Stars), Is.EqualTo((0, (StarRow)null)), "no stars before a win");
            Assert.That(a.Stars[0].sprite, Is.SameAs(UiShapes.Star));
            // The difficulty page: the stars of each difficulty.
            Assert.That(menu.ShowTiers(second), Is.True);
            yield return null;
            Assert.That(menu.TierButtons[0].BestStars, Is.EqualTo(2));
            Assert.That(menu.TierButtons[0].Stars.Shown, Is.EqualTo(2));
            Assert.That(menu.TierButtons[1].Stars, Is.Null);
            // The menu changed nothing in the save.
            Assert.That(driver.Catalog.IsUnlocked(driver.Catalog.TierStart(levels[2])), Is.True, "locking as before");
        }
    }
}
