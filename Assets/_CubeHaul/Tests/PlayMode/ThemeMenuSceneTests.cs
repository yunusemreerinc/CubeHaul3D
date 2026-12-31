using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using CubeHaul.Gameplay.Flow;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Themes;
using CubeHaul.Levels;
using CubeHaul.Presentation.Session;
using CubeHaul.Presentation.Trucks;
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
    /// Task 20 acceptance (docs/THEMES.md), in the game scene: the theme cards and a theme's levels choose what is
    /// played, the save records it and the menu shows it, also after the game is closed and opened again; the last level
    /// of a theme leads back to the themes; ids that do not exist (or are locked) are refused; and the scene takes each
    /// theme's look. The save is a temporary file.
    /// </summary>
    public class ThemeMenuSceneTests
    {
        const float Dt = 1 / 60f;
        GameSceneComposer.Composition scene;
        string dir;
        TruckVisual toy;

        [SetUp]
        public void SetUp() => dir = Path.Combine(Path.GetTempPath(), "cubehaul-themes-" + Guid.NewGuid().ToString("N"));

        [TearDown]
        public void TearDown()
        {
            // At once: the next test builds its scene (and its EventSystem) right away.
            if (scene != null) UnityEngine.Object.DestroyImmediate(scene.Root);
            scene = null;
            if (toy != null) UnityEngine.Object.Destroy(toy.gameObject);
            if (Directory.Exists(dir)) Directory.Delete(dir, true);
        }

        string SavePath => Path.Combine(dir, "progress.json");

        static LevelRepository Levels() => LevelRepository.LoadDirectory("Assets/_CubeHaul/Levels/Content").ThrowIfErrors();
        static ThemeSet Themes() => ThemeSet.Read(File.ReadAllText("Assets/_CubeHaul/Levels/themes.json"));

        GameSessionDriver Launch(ThemeSet themes = null)
        {
            // The game closed: gone at once, so the new scene makes its own EventSystem (a deferred Destroy would leave the
            // old one alive for this frame, the new scene would find it and make none, and none would remain).
            if (scene != null) UnityEngine.Object.DestroyImmediate(scene.Root);
            scene = GameSceneComposer.Compose();
            GameSessionDriver driver = scene.Session;
            driver.PlayOnStart = false;
            driver.enabled = false;
            scene.Trucks.AutoStep = false;
            driver.UseLevels(Levels());
            driver.UseThemes(themes ?? Themes());
            driver.UseProgressFile(SavePath);
            return driver;
        }

        /// <summary>Plays the level to the win, tapping the tray as a careful player would (CarefulPlayer, Task 22).</summary>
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
        public IEnumerator ThemesAndLevelsAreChosenFromTheMenuAndKeptInTheSave()
        {
            GameSessionDriver driver = Launch();
            ThemeMenuView menu = scene.Menu;
            Assert.That(menu.ShowThemes(), Is.True);
            yield return null;
            Assert.That(driver.Paused, Is.True, "the game waits under the menu");
            Assert.That(menu.Cards.Select(c => c.Name.text), Is.EqualTo(new[] { "Animals", "Nature", "Cars", "Letters", "Fruits", "Food" }));
            Assert.That(menu.Cards.Select(c => c.Locked), Is.EqualTo(new[] { false, true, true, true, true, true }));
            Assert.That(menu.Cards[0].Progress.text, Is.EqualTo("0/200 levels"));
            Assert.That(menu.Cards[1].Hint.text, Is.EqualTo("Win 2 more Animals levels"));
            Assert.That(menu.Cards.All(c => c.Cover.texture != null), Is.True, "every card shows a picture");
            Assert.That(menu.Cards[0].Cover.texture.width, Is.EqualTo(44), "Fish's picture, a texel per cube");

            // A locked theme does nothing; an open one shows its levels.
            menu.Cards[1].Button.onClick.Invoke();
            Assert.That(menu.Page, Is.EqualTo(MenuPage.Themes));
            menu.Cards[0].Button.onClick.Invoke();
            Assert.That((menu.Page, menu.ShownTheme, menu.Title.text), Is.EqualTo((MenuPage.Levels, 0, "Animals")));
            Assert.That(menu.Tiles.Select(t => t.Number.text), Is.EqualTo(Enumerable.Range(1, 200).Select(n => n.ToString())));
            Assert.That(menu.Tiles.Select(t => t.Locked), Is.EqualTo(new[] { false }.Concat(Enumerable.Repeat(true, 173))));
            Assert.That(menu.Tiles[1].Lock, Is.Not.Null);
            menu.Tiles[1].Button.onClick.Invoke();
            Assert.That(menu.Page, Is.EqualTo(MenuPage.Levels), "a locked level does nothing");

            // Choosing Fish plays it, on the start screen.
            menu.Tiles[0].Button.onClick.Invoke();
            Assert.That(menu.IsOpen, Is.False);
            Assert.That(driver.Paused, Is.False);
            Assert.That(driver.Level.LevelId, Is.EqualTo("fish"));
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Start));
            Assert.That(scene.SessionControls.Title.text, Is.EqualTo("1/200 · Fish"));
            Assert.That(ProgressCodec.Read(File.ReadAllText(SavePath)).Progress.SelectedLevelId, Is.EqualTo("fish"), "the choice is saved");

            yield return Win(driver);
            Assert.That(scene.Flow.NextLabel.text, Is.EqualTo("Next level"));

            // The menu shows the progress: one animal done, the next open.
            menu.ShowThemes();
            Assert.That(menu.Cards[0].Progress.text, Is.EqualTo("1/200 levels"));
            Assert.That(menu.Cards[0].Fill.gameObject.activeSelf, Is.True);
            Assert.That(menu.Cards[1].Hint.text, Is.EqualTo("Win 1 more Animals level"));
            Assert.That(menu.CloseButton.gameObject.activeSelf, Is.True, "back to the game in progress");
            menu.Cards[0].Button.onClick.Invoke();
            Assert.That(menu.Tiles.Select(t => (t.Completed, t.Locked)), Is.EqualTo(new[] { (true, false), (false, false) }.Concat(Enumerable.Repeat((false, true), 172))));
            Assert.That(menu.Tiles[0].Badge, Is.Not.Null, "a completed level is marked");
            menu.BackButton.onClick.Invoke();
            Assert.That(menu.Page, Is.EqualTo(MenuPage.Themes));
            menu.CloseButton.onClick.Invoke();
            Assert.That(menu.IsOpen, Is.False);

            // Closed and opened again: the save and the menu agree.
            driver = Launch();
            Assert.That(driver.Catalog, Is.Not.Null, "the save is read when the catalog is first needed");
            Assert.That(driver.ProgressStore.LastOutcome, Is.EqualTo(ProgressLoadOutcome.Loaded));
            Assert.That(driver.Level, Is.Null, "nothing is played before a choice");
            Assert.That(driver.ResumeIndex, Is.EqualTo(driver.Catalog.IndexOf("chick")));
            scene.Menu.ShowThemes();
            Assert.That(scene.Menu.Cards[0].Progress.text, Is.EqualTo("1/200 levels"));
            Assert.That(scene.Menu.CloseButton.gameObject.activeSelf, Is.False, "no game to go back to");
            scene.Menu.Cards[0].Button.onClick.Invoke();
            Assert.That(scene.Menu.Tiles[0].Completed, Is.True);
        }

        /// <summary>What a finger on this control's middle would press: the button the UI raycast finds first there.</summary>
        static Button Pressed(RectTransform control)
        {
            Vector2 at = RectTransformUtility.WorldToScreenPoint(null, control.TransformPoint(control.rect.center));
            var hits = new System.Collections.Generic.List<RaycastResult>();
            EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = at }, hits);
            return hits.Count > 0 ? hits[0].gameObject.GetComponentInParent<Button>() : null;
        }

        [UnityTest]
        public IEnumerator EveryCardTileAndButtonTakesARealTap()
        {
            // Through the EventSystem's raycast, as a finger: every card and tile is hit by its own button (a test that
            // only calls onClick would not see a tile whose images let the tap through).
            yield return null; // the scene of the test before is gone, with its EventSystem
            GameSessionDriver driver = Launch();
            driver.Catalog.Complete(driver.Catalog.IndexOf("fish"));
            ThemeMenuView menu = scene.Menu;
            menu.ShowThemes();
            yield return null;
            Assert.That(EventSystem.current, Is.Not.Null);
            foreach (ThemeMenuView.ThemeCard card in menu.Cards)
                Assert.That(Pressed((RectTransform)card.Button.transform), Is.SameAs(card.Button), card.Name.text);
            menu.ShowLevels(0);
            yield return null;
            // Animals' 200 tiles are many screens tall: the ones on screen at the top, then scrolled down half a screen at a
            // time to the bottom, so each tile is wholly on screen at some stop.
            float page = menu.LevelScroll.viewport.rect.height, travel = menu.LevelScroll.content.rect.height - page;
            int stops = Mathf.Max(1, Mathf.CeilToInt(travel / (page / 2)));
            var tapped = new System.Collections.Generic.HashSet<ThemeMenuView.LevelTile>();
            for (int stop = 0; stop <= stops; stop++)
            {
                menu.LevelScroll.verticalNormalizedPosition = 1 - (float)stop / stops;
                yield return null;
                Rect view = ScreenRectOf(menu.LevelScroll.viewport);
                foreach (ThemeMenuView.LevelTile tile in menu.Tiles)
                {
                    if (!Within(ScreenRectOf((RectTransform)tile.Button.transform), view)) continue;
                    Assert.That(Pressed((RectTransform)tile.Button.transform), Is.SameAs(tile.Button), "tile " + tile.Number.text);
                    tapped.Add(tile);
                }
            }
            Assert.That(tapped.Count, Is.EqualTo(menu.Tiles.Count), "every tile, at some stop from the top to the bottom");
            Assert.That(Pressed((RectTransform)menu.BackButton.transform), Is.SameAs(menu.BackButton));
            // And the game under the open menu takes no tap: the menu's background is hit there.
            Assert.That(Pressed((RectTransform)scene.SessionControls.RestartButton.transform), Is.Null.Or.Not.SameAs(scene.SessionControls.RestartButton));
            // The bottom bar's Themes button, with the menu closed.
            menu.Close();
            yield return null;
            Assert.That(Pressed((RectTransform)menu.OpenButton.transform), Is.SameAs(menu.OpenButton));
        }

        [UnityTest]
        public IEnumerator TheLastLevelOfAThemeLeadsBackToTheThemes()
        {
            GameSessionDriver driver = Launch();
            LevelCatalog catalog = driver.Catalog;
            // Everything before Letters' last level done (as if played): two levels of each theme before it opens the next.
            string[] letters = Themes().Find("letters").LevelIds.ToArray();
            foreach (string id in new[] { "fish", "chick", "leaf", "tulip", "car", "scooter" }.Concat(letters.Take(letters.Length - 1)))
                catalog.Complete(catalog.IndexOf(id));
            Assert.That(driver.OpenLevel("small-abc"), Is.True);
            Assert.That(driver.IsLastLevel, Is.True, "a b c on the Shelf ends Letters");
            Assert.That(scene.SessionControls.Title.text, Is.EqualTo("65/65 · a b c on the Shelf"));
            // Letters' final, played to the win in the scene.
            yield return Win(driver);
            Assert.That(scene.Flow.NextLabel.text, Is.EqualTo("All themes"));
            scene.Flow.NextButton.onClick.Invoke();
            Assert.That(scene.Menu.Page, Is.EqualTo(MenuPage.Themes));
            Assert.That(scene.Menu.Cards[3].Progress.text, Is.EqualTo("65/65 levels"));
            Assert.That(ProgressCodec.Read(File.ReadAllText(SavePath)).Progress.SelectedLevelId, Is.EqualTo("animal-firefly"), "the first level still to play");
        }

        /// <summary>A rect's corners on the screen, as a Rect.</summary>
        static Rect ScreenRectOf(RectTransform rt)
        {
            var c = new Vector3[4];
            rt.GetWorldCorners(c);
            return Rect.MinMaxRect(c[0].x, c[0].y, c[2].x, c[2].y);
        }

        static bool Within(Rect inner, Rect outer) =>
            inner.xMin >= outer.xMin - 0.5f && inner.xMax <= outer.xMax + 0.5f && inner.yMin >= outer.yMin - 0.5f && inner.yMax <= outer.yMax + 0.5f;

        [UnityTest]
        public IEnumerator AThemesLevelsScrollWhenTheyDoNotFit()
        {
            // Letters is A to Z, the six Turkish letters and the thirty-three small ones: 65 tiles, twenty-two rows, more than a screen. They scroll under the title.
            GameSessionDriver driver = Launch();
            driver.UnlockAllLevels = true;
            ThemeMenuView menu = scene.Menu;
            Assert.That(menu.ShowLevels(driver.Catalog.Layout.IndexOfTheme("letters")), Is.True);
            yield return null;
            Assert.That(menu.Tiles.Count, Is.EqualTo(65));
            Assert.That(menu.Tiles.Select(t => t.Number.text), Is.EqualTo(Enumerable.Range(1, 65).Select(n => n.ToString())));
            UnityEngine.UI.ScrollRect scroll = menu.LevelScroll;
            Assert.That(scroll, Is.Not.Null);
            Assert.That((scroll.vertical, scroll.horizontal), Is.EqualTo((true, false)));
            Rect view = ScreenRectOf(scroll.viewport);
            Assert.That(scroll.content.rect.height, Is.GreaterThan(scroll.viewport.rect.height), "taller than the screen");
            RectTransform first = (RectTransform)menu.Tiles[0].Button.transform, last = (RectTransform)menu.Tiles[64].Button.transform;
            Assert.That(Within(ScreenRectOf(first), view), Is.True, "A shows at the top");
            Assert.That(Within(ScreenRectOf(last), view), Is.False, "the last is further down");
            Assert.That(ScreenRectOf(scroll.viewport).yMax, Is.LessThanOrEqualTo(ScreenRectOf(menu.Title.rectTransform).yMin + 0.5f), "the tiles stay under the title");
            // Scrolled to the bottom, the last is on screen and takes a real tap.
            scroll.verticalNormalizedPosition = 0;
            yield return null;
            Assert.That(Within(ScreenRectOf(last), view), Is.True, "the last scrolled into view");
            Assert.That(Pressed(last), Is.SameAs(menu.Tiles[64].Button));
            Assert.That(Within(ScreenRectOf(first), view), Is.False, "A scrolled out");
            // Animals (200 tiles, sixty-seven rows) scrolls too, and opens at its top: Fish on screen, Fox further down.
            menu.BackButton.onClick.Invoke();
            Assert.That(menu.ShowLevels(0), Is.True);
            yield return null;
            Assert.That(menu.Tiles.Count, Is.EqualTo(200));
            Assert.That(menu.LevelScroll.content.rect.height, Is.GreaterThan(menu.LevelScroll.viewport.rect.height));
            Rect animals = ScreenRectOf(menu.LevelScroll.viewport);
            Assert.That(Within(ScreenRectOf((RectTransform)menu.Tiles[0].Button.transform), animals), Is.True, "Fish at the top");
            Assert.That(Within(ScreenRectOf((RectTransform)menu.Tiles[187].Button.transform), animals), Is.False, "Fox further down");
        }

        [UnityTest]
        public IEnumerator IdsThatDoNotExistOrAreLockedAreRefused()
        {
            GameSessionDriver driver = Launch();
            int cat = driver.Catalog.IndexOf("cat");
            LogAssert.Expect(LogType.Warning, new Regex("no level \"ghost\""));
            Assert.That(driver.OpenLevel("ghost"), Is.False);
            LogAssert.Expect(LogType.Warning, new Regex("no theme \"space\""));
            Assert.That(driver.OpenTheme("space"), Is.False);
            Assert.That(driver.OpenTheme(99), Is.False);
            Assert.That(driver.OpenTheme(-1), Is.False);
            Assert.That(driver.OpenLevel(-1), Is.False);
            Assert.That(driver.OpenLevel(999), Is.False);
            Assert.That(driver.OpenLevel(cat), Is.False, "a locked level");
            Assert.That(driver.OpenTheme("nature"), Is.False, "a locked theme");
            Assert.That(driver.Level, Is.Null, "nothing was played");
            ThemeMenuView menu = scene.Menu;
            menu.ShowThemes();
            Assert.That(menu.ShowLevels(1), Is.False, "locked");
            Assert.That(menu.ShowLevels(42), Is.False);
            Assert.That(menu.ChooseLevel(cat), Is.False);
            Assert.That(menu.ChooseLevel(-5), Is.False);
            Assert.That(menu.Page, Is.EqualTo(MenuPage.Themes));
            Assert.That(menu.PictureOf("ghost"), Is.Null);
            yield return null;

            // A save naming a level that is gone, and completions of unknown levels: read, kept, harmless.
            Directory.CreateDirectory(dir);
            var odd = new PlayerProgress { SelectedLevelId = "ghost" };
            odd.MarkCompleted("old-level");
            File.WriteAllText(SavePath, ProgressCodec.Write(odd));
            driver = Launch();
            Assert.That(driver.Catalog, Is.Not.Null, "the save is read when the catalog is first needed");
            Assert.That(driver.ProgressStore.LastOutcome, Is.EqualTo(ProgressLoadOutcome.Loaded));
            Assert.That(driver.ResumeIndex, Is.EqualTo(driver.Catalog.IndexOf("fish")));
            Assert.That(driver.Catalog.Progress.IsCompleted("old-level"), Is.True, "kept");
            Assert.That(driver.LoadLevel(driver.ResumeIndex), Is.True);

            // A broken themes file: no themes (one list of levels) and a warning; the game still plays.
            LogAssert.Expect(LogType.Warning, new Regex("themes file has problems"));
            driver = Launch(ThemeSet.Read("{ broken"));
            Assert.That(driver.Catalog.Layout, Is.Null);
            Assert.That(scene.Menu.ShowThemes(), Is.False, "no menu without themes");
            Assert.That(driver.LoadLevel(driver.ResumeIndex), Is.True);
        }

        [UnityTest]
        public IEnumerator TheSceneWearsEachThemesLook()
        {
            // The shipped themes, Cars driving a toy truck model.
            ThemeSet themes = Themes();
            themes.Find("cars").Visual.TruckVariant = "toy";
            GameSessionDriver driver = Launch(themes);
            toy = TruckModelBuilder.Build();
            toy.gameObject.SetActive(false);
            scene.ThemeVisuals.SetTruckVariant("toy", toy);
            TruckVisual standard = scene.Trucks.Prefab;
            driver.UnlockAllLevels = true;
            yield return null;

            Assert.That(driver.OpenTheme("nature"), Is.True);
            Assert.That(driver.CurrentTheme.ThemeId, Is.EqualTo("nature"));
            Assert.That(Hex(scene.Preview.BoardTint), Is.EqualTo(themes.Find("nature").Visual.BoardColor.ToString()));
            Assert.That(Hex(scene.Table.Tint), Is.EqualTo(themes.Find("nature").Visual.TableTint.ToString()));
            Assert.That(scene.Trucks.Prefab, Is.SameAs(standard));

            Assert.That(driver.OpenTheme("cars"), Is.True);
            Assert.That(Hex(scene.Preview.BoardTint), Is.EqualTo(themes.Find("cars").Visual.BoardColor.ToString()));
            Assert.That(scene.Trucks.Prefab, Is.SameAs(toy), "the theme's truck variant");
            // The rules are the same: the level is an ordinary GameEngine game.
            Assert.That(driver.Session.Game.Board.Remaining, Is.EqualTo(driver.Level.Picture.CubeCount));

            Assert.That(driver.OpenTheme("letters"), Is.True);
            Assert.That(scene.Trucks.Prefab, Is.SameAs(standard), "back to the standard truck");
            // A level from outside every theme wears the default look.
            driver.Play(Levels().Get("strawberry"));
            Assert.That(scene.ThemeVisuals.AppliedTheme, Is.Null);
            Assert.That(Hex(scene.Preview.BoardTint), Is.EqualTo("#e9dcc6"));
        }

        static string Hex(Color c)
        {
            Color32 c32 = c;
            return $"#{c32.r:x2}{c32.g:x2}{c32.b:x2}";
        }
    }
}
