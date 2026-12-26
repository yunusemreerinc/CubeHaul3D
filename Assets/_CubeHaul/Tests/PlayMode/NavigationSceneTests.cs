using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using CubeHaul.Gameplay.Flow;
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
    /// Task 30 acceptance (docs/NAVIGATION.md), in the game scene: a clean start on Home (Play), Continue on the saved
    /// level, the themes and back to Home, the back key over a modal (settings, the leave dialog), a double tap that opens
    /// one level, locked themes and levels that open nothing, the settings opened and closed from Home and from a level.
    /// One level runs at a time; the save is a temporary file and Home never writes it.
    /// </summary>
    public class NavigationSceneTests
    {
        const float Dt = 1 / 60f;
        GameSceneComposer.Composition scene;
        string dir;
        int started;

        [SetUp]
        public void SetUp()
        {
            dir = Path.Combine(Path.GetTempPath(), "cubehaul-navigation-" + Guid.NewGuid().ToString("N"));
            started = 0;
        }

        [TearDown]
        public void TearDown()
        {
            if (scene != null) UnityEngine.Object.DestroyImmediate(scene.Root);
            scene = null;
            if (Directory.Exists(dir)) Directory.Delete(dir, true);
        }

        string SavePath => Path.Combine(dir, "progress.json");

        static LevelRepository Levels() => LevelRepository.LoadDirectory("Assets/_CubeHaul/Levels/Content").ThrowIfErrors();
        static ThemeSet Themes() => ThemeSet.Read(File.ReadAllText("Assets/_CubeHaul/Levels/themes.json"));

        /// <summary>The game scene as it opens: on Home. The game closed and opened again builds it again.</summary>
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
            driver.LevelStarted += _ => started++;
            scene.Home.ShowOnStart = true;
            scene.Navigation.ReadBackKey = false; // the test presses it (HandleBack)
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

        /// <summary>What a finger on this control's middle would press: the button the UI raycast finds first there.</summary>
        static Button Pressed(RectTransform control)
        {
            Vector2 at = RectTransformUtility.WorldToScreenPoint(null, control.TransformPoint(control.rect.center));
            var hits = new List<RaycastResult>();
            EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = at }, hits);
            return hits.Count > 0 ? hits[0].gameObject.GetComponentInParent<Button>() : null;
        }

        [UnityTest]
        public IEnumerator ACleanStartOpensHomeAndPlayStartsTheFirstLevel()
        {
            yield return null; // the scene of the test before is gone, with its EventSystem
            GameSessionDriver driver = Launch();
            yield return null;
            HomeView home = scene.Home;
            Assert.That(home.IsOpen, Is.True, "the game opens on Home");
            Assert.That(scene.Menu.IsOpen, Is.False);
            Assert.That(driver.Paused, Is.True, "nothing moves under Home");
            Assert.That(scene.Navigation.Current, Is.EqualTo(ScreenRoute.Home));
            Assert.That(home.PlayLabel.text, Is.EqualTo("Play"), "a new player");
            Assert.That(home.ContinueDetail.text, Is.EqualTo("Animals · 1/106 · Fish"));
            StringAssert.StartsWith("0/", home.ProgressLine.text);
            StringAssert.EndsWith("· 1/6 themes open", home.ProgressLine.text);
            Assert.That(home.ThemesButton.gameObject.activeInHierarchy && home.SettingsButton.gameObject.activeInHierarchy, Is.True);
            // Every Home button takes a real tap; the game under Home takes none.
            foreach (Button b in new[] { home.PlayButton, home.ThemesButton, home.SettingsButton })
                Assert.That(Pressed((RectTransform)b.transform), Is.SameAs(b), b.name);
            Assert.That(Pressed((RectTransform)scene.SessionControls.RestartButton.transform), Is.Null.Or.Not.SameAs(scene.SessionControls.RestartButton));
            Assert.That(File.Exists(SavePath), Is.False, "Home writes nothing");

            home.PlayButton.onClick.Invoke();
            Assert.That(home.IsOpen, Is.False);
            Assert.That(driver.Level.LevelId, Is.EqualTo("fish"));
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Start), "on its start screen");
            Assert.That(driver.Paused, Is.False);
            Assert.That(started, Is.EqualTo(1));
            Assert.That(scene.Navigation.Current, Is.EqualTo(ScreenRoute.Gameplay));
        }

        [UnityTest]
        public IEnumerator ContinueOpensTheLevelThePlayerWasOn()
        {
            GameSessionDriver driver = Launch();
            yield return null;
            Assert.That(driver.OpenLevel("fish"), Is.True);
            scene.Home.Hide();
            yield return Win(driver);
            string saved = File.ReadAllText(SavePath);

            // Closed and opened again: Home says Continue, on Chick, and Continue opens it.
            driver = Launch();
            yield return null;
            HomeView home = scene.Home;
            Assert.That(home.IsOpen, Is.True);
            Assert.That(driver.Level, Is.Null, "nothing is played before a choice");
            Assert.That(home.PlayLabel.text, Is.EqualTo("Continue"));
            Assert.That(home.ContinueDetail.text, Is.EqualTo("Animals · 2/106 · Chick"));
            StringAssert.StartsWith("1/", home.ProgressLine.text);
            Assert.That(home.Continue(), Is.True);
            Assert.That(driver.Level.LevelId, Is.EqualTo("chick"));
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Start));
            Assert.That(File.ReadAllText(SavePath), Is.EqualTo(saved), "the save as it was: Continue chose the saved level");

            // Back on Home over the level (themes, then back): Continue goes on with that same level, nothing lost.
            driver.StartPlaying();
            driver.Tap(0);
            GameSession session = driver.Session;
            scene.Menu.OpenButton.onClick.Invoke(); // the bottom bar's Themes
            Assert.That(driver.Paused, Is.True, "the level waits under the menu");
            scene.Menu.BackButton.onClick.Invoke();
            Assert.That(home.IsOpen, Is.True, "the theme cards go back to Home");
            int before = started;
            home.PlayButton.onClick.Invoke();
            Assert.That(driver.Session, Is.SameAs(session), "the same level, as it was");
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Playing));
            Assert.That(driver.Paused, Is.False);
            Assert.That(started, Is.EqualTo(before), "no level started again");
        }

        [UnityTest]
        public IEnumerator ThemesAndBackWalkTheMenusToHome()
        {
            GameSessionDriver driver = Launch();
            yield return null;
            HomeView home = scene.Home;
            ThemeMenuView menu = scene.Menu;
            NavigationController nav = scene.Navigation;
            home.ThemesButton.onClick.Invoke();
            Assert.That(home.IsOpen, Is.False);
            Assert.That(menu.Page, Is.EqualTo(MenuPage.Themes));
            Assert.That(driver.Paused, Is.True);
            Assert.That(menu.BackButton.gameObject.activeSelf, Is.True, "back to Home");
            Assert.That(menu.CloseButton.gameObject.activeSelf, Is.False, "no level to go back to");
            Assert.That(menu.SettingsButton.gameObject.activeSelf, Is.True);
            yield return null;
            Assert.That(Pressed((RectTransform)menu.BackButton.transform), Is.SameAs(menu.BackButton));
            Assert.That(Pressed((RectTransform)menu.SettingsButton.transform), Is.SameAs(menu.SettingsButton), "moved right, still tapped");

            menu.Cards[0].Button.onClick.Invoke();
            Assert.That(menu.Page, Is.EqualTo(MenuPage.Levels));
            Assert.That(nav.HandleBack(), Is.EqualTo(BackAction.MenuBack));
            Assert.That(menu.Page, Is.EqualTo(MenuPage.Themes));
            Assert.That(nav.HandleBack(), Is.EqualTo(BackAction.MenuToHome));
            Assert.That((menu.IsOpen, home.IsOpen), Is.EqualTo((false, true)));
            Assert.That(driver.Paused, Is.True);
            Assert.That(nav.HandleBack(), Is.EqualTo(BackAction.None), "Home stays");
            Assert.That(home.IsOpen, Is.True);

            // Through the themes to a level: one level, on its start screen.
            home.ThemesButton.onClick.Invoke();
            menu.Cards[0].Button.onClick.Invoke();
            menu.Tiles[0].Button.onClick.Invoke();
            Assert.That((menu.IsOpen, home.IsOpen), Is.EqualTo((false, false)));
            Assert.That(driver.Level.LevelId, Is.EqualTo("fish"));
            Assert.That(started, Is.EqualTo(1));
            // The back key on its start screen: nothing to lose, no question; to the theme's levels.
            Assert.That(nav.HandleBack(), Is.EqualTo(BackAction.LeaveLevel));
            Assert.That(nav.LeaveDialogOpen, Is.False);
            Assert.That((menu.Page, menu.ShownTheme), Is.EqualTo((MenuPage.Levels, 0)));
        }

        [UnityTest]
        public IEnumerator LockedThemesAndLevelsOpenNothing()
        {
            GameSessionDriver driver = Launch();
            yield return null;
            ThemeMenuView menu = scene.Menu;
            scene.Home.ThemesButton.onClick.Invoke();
            Assert.That(menu.Cards[1].Locked, Is.True);
            menu.Cards[1].Button.onClick.Invoke();
            Assert.That(menu.Page, Is.EqualTo(MenuPage.Themes), "a locked theme does nothing");
            menu.Cards[0].Button.onClick.Invoke();
            Assert.That(menu.Tiles[1].Locked, Is.True);
            menu.Tiles[1].Button.onClick.Invoke();
            Assert.That(menu.Page, Is.EqualTo(MenuPage.Levels), "a locked level does nothing");
            Assert.That(driver.Level, Is.Null);
            Assert.That(driver.OpenLevel(driver.Catalog.IndexOf("chick")), Is.False, "nor by its index");
            Assert.That(started, Is.Zero);
        }

        [UnityTest]
        public IEnumerator ADoubleTapOpensOneLevel()
        {
            GameSessionDriver driver = Launch();
            yield return null;
            HomeView home = scene.Home;
            ThemeMenuView menu = scene.Menu;

            // Play twice: one level, Home closed once.
            home.PlayButton.onClick.Invoke();
            home.PlayButton.onClick.Invoke();
            Assert.That(started, Is.EqualTo(1));
            Assert.That(home.Continue(), Is.False, "Home is closed: a late tap does nothing");
            Assert.That(home.OpenThemes(), Is.False);

            // The same tile tapped twice: one level, the menu closed. The first tap closes the menu (its tile list is
            // emptied, the tile itself destroyed at the end of the frame); the second reaches the same button and does nothing.
            menu.ShowLevels(0);
            Button tile = menu.Tiles[0].Button;
            tile.onClick.Invoke();
            Assert.That(menu.Tiles, Is.Empty, "the menu closed");
            tile.onClick.Invoke();
            Assert.That(started, Is.EqualTo(2));
            Assert.That(menu.ChooseLevel(0), Is.False, "the menu is closed");

            // The start screen's Play twice, then Next twice after the win: one level further, not two.
            scene.Flow.PlayButton.onClick.Invoke();
            scene.Flow.PlayButton.onClick.Invoke();
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Playing));
            yield return Win(driver);
            scene.Flow.NextButton.onClick.Invoke();
            scene.Flow.NextButton.onClick.Invoke();
            Assert.That(driver.Level.LevelId, Is.EqualTo("chick"), "the next level, not the one after it");
            Assert.That(started, Is.EqualTo(3));
            // Retry on a level that is not stuck does nothing.
            scene.Flow.RetryButton.onClick.Invoke();
            Assert.That(started, Is.EqualTo(3));
        }

        [UnityTest]
        public IEnumerator LeavingALevelBeingPlayedAsksFirstAndTheModalTakesEveryTouch()
        {
            GameSessionDriver driver = Launch();
            yield return null;
            NavigationController nav = scene.Navigation;
            scene.Home.PlayButton.onClick.Invoke();
            driver.StartPlaying();
            driver.Tap(0);
            GameSession session = driver.Session;

            Assert.That(nav.HandleBack(), Is.EqualTo(BackAction.AskLeave));
            Assert.That(nav.LeaveDialogOpen, Is.True);
            Assert.That(driver.Paused, Is.True, "the level waits");
            yield return null;
            Assert.That(Pressed((RectTransform)nav.LeaveButton.transform), Is.SameAs(nav.LeaveButton));
            Assert.That(Pressed((RectTransform)nav.StayButton.transform), Is.SameAs(nav.StayButton));
            foreach (Button under in new[] { scene.SessionControls.RestartButton, scene.SessionControls.AddSlotButton, scene.Menu.OpenButton })
                Assert.That(Pressed((RectTransform)under.transform), Is.Null.Or.Not.SameAs(under), under.name + " under the dialog");

            // The back key on the dialog: Stay. The level goes on as it was.
            Assert.That(nav.HandleBack(), Is.EqualTo(BackAction.CloseLeaveDialog));
            Assert.That(nav.LeaveDialogOpen, Is.False);
            Assert.That(driver.Paused, Is.False);
            Assert.That(driver.Session, Is.SameAs(session));
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Playing));

            // Asked again; Leave: the level back on its start screen, the theme's levels shown, nothing saved.
            Assert.That(nav.HandleBack(), Is.EqualTo(BackAction.AskLeave));
            bool saved = File.Exists(SavePath);
            string before = saved ? File.ReadAllText(SavePath) : null;
            nav.LeaveButton.onClick.Invoke();
            Assert.That(nav.LeaveDialogOpen, Is.False);
            Assert.That((scene.Menu.Page, scene.Menu.ShownTheme), Is.EqualTo((MenuPage.Levels, 0)));
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Start));
            Assert.That(driver.Level.LevelId, Is.EqualTo("fish"));
            Assert.That(driver.Paused, Is.True);
            Assert.That(File.Exists(SavePath) ? File.ReadAllText(SavePath) : null, Is.EqualTo(before), "leaving writes nothing");
            Assert.That(driver.Catalog.Progress.IsCompleted("fish"), Is.False);
            // And on to Home.
            nav.HandleBack();
            nav.HandleBack();
            Assert.That(scene.Home.IsOpen, Is.True);
        }

        [UnityTest]
        public IEnumerator SettingsOpenAndCloseOverHomeAndOverALevel()
        {
            GameSessionDriver driver = Launch();
            yield return null;
            HomeView home = scene.Home;
            SettingsView settings = scene.SettingsPanel;
            NavigationController nav = scene.Navigation;

            home.SettingsButton.onClick.Invoke();
            Assert.That(settings.IsOpen, Is.True);
            Assert.That(home.IsOpen, Is.True, "over Home");
            yield return null;
            Assert.That(Pressed((RectTransform)home.PlayButton.transform), Is.Null.Or.Not.SameAs(home.PlayButton), "Home takes no tap under the settings");
            Assert.That(nav.HandleBack(), Is.EqualTo(BackAction.CloseSettings));
            Assert.That((settings.IsOpen, home.IsOpen, driver.Paused), Is.EqualTo((false, true, true)), "back on Home, still waiting");

            // Over a level being played: closing them lets it go on, without the leave question.
            home.Continue();
            driver.StartPlaying();
            settings.Open();
            Assert.That(driver.Paused, Is.True);
            Assert.That(nav.HandleBack(), Is.EqualTo(BackAction.CloseSettings), "the settings before the level");
            Assert.That(nav.LeaveDialogOpen, Is.False);
            Assert.That((settings.IsOpen, driver.Paused, driver.Screen), Is.EqualTo((false, false, FlowScreen.Playing)));
        }
    }
}
