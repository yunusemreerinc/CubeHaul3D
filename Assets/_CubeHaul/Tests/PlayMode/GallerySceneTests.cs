using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CubeHaul.Gameplay.Flow;
using CubeHaul.Gameplay.Gallery;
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
    /// Task 57 (docs/GALLERY.md) in the game scene: the gallery over Home shows the pictures won and only those, few cards
    /// and textures exist while a long list scrolls, closing frees them, and Replay opens the level as the menus do and
    /// pays nothing again. The save is a temporary file, the pictures are tiny.
    /// </summary>
    public class GallerySceneTests
    {
        const float Dt = 1 / 60f;
        const int First = 100, Second = 20;
        GameSceneComposer.Composition scene;
        string dir;

        [SetUp]
        public void SetUp() => dir = Path.Combine(Path.GetTempPath(), "cubehaul-gallery-" + Guid.NewGuid().ToString("N"));

        [TearDown]
        public void TearDown()
        {
            if (scene != null) UnityEngine.Object.DestroyImmediate(scene.Root);
            scene = null;
            if (Directory.Exists(dir)) Directory.Delete(dir, true);
        }

        string SavePath => Path.Combine(dir, "progress.json");

        static string Small(int n) => @"{
  ""schemaVersion"": 1, ""levelId"": """ + "small-" + n + @""", ""themeId"": ""default"", ""name"": ""Small " + n + @""",
  ""picture"": { ""width"": 1, ""height"": 2, ""palette"": [""#e8424f"", ""#3fb6f2""], ""cells"": [1, 0] },
  ""edges"": ""bottom"", ""slotCount"": 1,
  ""tray"": { ""columns"": [ [ { ""id"": 0, ""color"": 1, ""count"": 1 } ], [ { ""id"": 1, ""color"": 0, ""count"": 1 } ] ] }
}";

        /// <summary>120 levels in two themes; the second opens after two of the first. The first <paramref name="won"/> are won.</summary>
        GameSessionDriver Launch(int won)
        {
            scene = GameSceneComposer.Compose();
            GameSessionDriver driver = scene.Session;
            driver.PlayOnStart = false;
            driver.enabled = false;
            scene.Trucks.AutoStep = false;
            driver.UseLevels(LevelRepository.Load(Enumerable.Range(1, First + Second)
                .Select(n => new LevelSource($"level-{n:000}-small-{n}.level.json", Small(n))).ToArray()).ThrowIfErrors());
            driver.UseThemes(ThemeSet.Of(
                new ThemeDefinition { ThemeId = "one", Name = "One", LevelIds = Enumerable.Range(1, First).Select(n => "small-" + n).ToArray() },
                new ThemeDefinition { ThemeId = "two", Name = "Two", UnlockAfter = 2, LevelIds = Enumerable.Range(First + 1, Second).Select(n => "small-" + n).ToArray() }));
            driver.UseProgressFile(SavePath);
            driver.EconomyEnabled = true;
            for (int i = 0; i < won; i++) driver.Catalog.Complete(i);
            scene.Home.ShowOnStart = true;
            scene.Navigation.ReadBackKey = false;
            return driver;
        }

        static Button Pressed(RectTransform control)
        {
            Vector2 at = RectTransformUtility.WorldToScreenPoint(null, control.TransformPoint(control.rect.center));
            var hits = new List<RaycastResult>();
            EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = at }, hits);
            return hits.Count > 0 ? hits[0].gameObject.GetComponentInParent<Button>() : null;
        }

        static GalleryView.Card CardOf(GalleryView g, int index) => g.Cards.Single(c => c.Shown == index);

        /// <summary>Until every card on screen has its picture.</summary>
        static IEnumerator Drawn(GalleryView g)
        {
            for (int f = 0; f < 60 && g.Cards.Any(c => c.Shown >= 0 && c.Entry.IsCollected && c.Picture.texture == null); f++) yield return null;
        }

        [UnityTest]
        public IEnumerator AnEmptyCollectionShowsPlaceholdersOnly()
        {
            yield return null;
            GameSessionDriver driver = Launch(0);
            yield return null;
            HomeView home = scene.Home;
            foreach (Button b in new[] { home.GalleryButton, home.TutorialButton })
                if (b.gameObject.activeInHierarchy) Assert.That(Pressed((RectTransform)b.transform), Is.SameAs(b), b.name);
            Assert.That(home.GalleryLine.text, Is.EqualTo("0/120 pictures"));
            home.GalleryButton.onClick.Invoke();
            yield return null;
            yield return null;
            GalleryView g = home.Gallery;
            Assert.That((g.IsOpen, scene.Navigation.Current, g.Listed.Count, g.PicturesHeld), Is.EqualTo((true, ScreenRoute.Gallery, 120, 0)));
            foreach (GalleryView.Card c in g.Cards.Where(c => c.Shown >= 0))
            {
                Assert.That((c.Button.interactable, c.Picture.texture, c.Name.text), Is.EqualTo((false, (Texture)null, "Level " + (c.Shown + 1))));
                Assert.That((c.Mark.gameObject.activeSelf, c.Lock.activeSelf), Is.EqualTo((c.Shown == 0, c.Shown > 0)));
            }
            Assert.That(g.OpenCard(0), Is.False);
            Assert.That(g.OpenCard(5), Is.False);
            g.FilterButton(GalleryFilter.Collected).onClick.Invoke();
            Assert.That((g.Listed.Count, g.Empty.text), Is.EqualTo((0, GalleryTexts.Empty(GalleryFilter.Collected, 0))));
            Assert.That(g.Cards.All(c => c.Shown < 0), Is.True);
            Assert.That(scene.Navigation.HandleBack(), Is.EqualTo(BackAction.CloseGallery));
            Assert.That((g.IsOpen, home.IsOpen), Is.EqualTo((false, true)));
            Assert.That(driver.Session, Is.Null, "nothing was played");
        }

        [UnityTest]
        public IEnumerator ALongListReusesItsCardsAndClosingFreesThePictures()
        {
            yield return null;
            GameSessionDriver driver = Launch(First);
            yield return null;
            GalleryView g = scene.Home.Gallery;
            Assert.That(scene.Home.OpenGallery(), Is.True);
            yield return null;
            Assert.That(g.PicturesMade, Is.LessThanOrEqualTo(2 * GalleryView.PicturesPerFrame), "a few a frame");
            yield return Drawn(g);
            int cards = g.Cards.Count;
            Assert.That(cards, Is.LessThan(GalleryView.CachedPictures));
            GalleryView.Card first = CardOf(g, 0);
            Assert.That(Pressed((RectTransform)first.Button.transform), Is.SameAs(first.Button));
            Assert.That((first.Name.text, first.Stars.Shown), Is.EqualTo(("Small 1", driver.Catalog.BestStars(0))));
            var seen = new HashSet<Texture>();
            for (int step = 0; step <= 60; step++)
            {
                g.Scroll.verticalNormalizedPosition = 1 - step / 60f;
                yield return null;
                yield return Drawn(g);
                foreach (GalleryView.Card c in g.Cards.Where(c => c.Shown >= 0))
                {
                    Assert.That(c.Entry.Level, Is.EqualTo(c.Shown), "all themes: in play order");
                    Assert.That(c.Picture.texture != null, Is.EqualTo(c.Shown < First));
                    if (c.Picture.texture != null) seen.Add(c.Picture.texture);
                }
                Assert.That(g.PicturesHeld, Is.LessThanOrEqualTo(GalleryView.CachedPictures));
            }
            Assert.That(g.Cards.Count, Is.EqualTo(cards), "no card more after 120 pictures");
            Assert.That(g.PicturesMade, Is.EqualTo(First), "each once");
            Assert.That(CardOf(g, 119).Lock.activeSelf, Is.True, "the last of the second theme");
            int made = g.PicturesMade;
            for (int f = 0; f < 20; f++) yield return null;
            Assert.That(g.PicturesMade, Is.EqualTo(made), "nothing is made while nothing moves");

            // By theme and filter.
            g.ThemeChips.Single(c => c.Theme == 1).Button.onClick.Invoke();
            Assert.That((g.Theme, g.Listed.Count, g.Summary.text), Is.EqualTo((1, Second, "0/20 pictures · 0/60 stars")));
            g.FilterButton(GalleryFilter.Collected).onClick.Invoke();
            Assert.That(g.Listed.Count, Is.EqualTo(0));

            g.BackButton.onClick.Invoke();
            yield return null; // destroyed at the end of the frame
            Assert.That((g.IsOpen, g.PicturesHeld, g.Cards.Count, g.ThemeChips.Count), Is.EqualTo((false, 0, 0, 0)));
            Assert.That(seen.All(t => t == null), Is.True, "every texture is gone");
        }

        [UnityTest]
        public IEnumerator AnOpenedPictureIsReplayedAndPaysNothingAgain()
        {
            yield return null;
            GameSessionDriver driver = Launch(0);
            yield return null;
            // Won once in play: its stars are paid.
            scene.Home.Hide();
            Assert.That(driver.OpenLevel(0, true), Is.True);
            Win(driver);
            int coins = driver.Coins, stars = driver.Catalog.BestStars(0);
            Assert.That(driver.LastReward.Paid, Is.True);
            string saved = File.ReadAllText(SavePath);
            object session = driver.Session;
            scene.Home.Show();
            GalleryView g = scene.Home.Gallery;
            Assert.That(scene.Home.OpenGallery(), Is.True);
            yield return null;
            yield return Drawn(g);
            CardOf(g, 0).Button.onClick.Invoke();
            Assert.That((g.CardOpen, g.OpenedName.text, g.OpenedPlace.text, g.OpenedStars.Shown), Is.EqualTo((true, "Small 1", "One · 1/100", stars)));
            Assert.That(g.OpenedPicture.texture, Is.SameAs(CardOf(g, 0).Picture.texture), "the same texture");
            yield return null;
            Assert.That(Pressed((RectTransform)g.ReplayButton.transform), Is.SameAs(g.ReplayButton));
            Assert.That(Pressed((RectTransform)g.BackButton.transform), Is.Not.SameAs(g.BackButton), "nothing under the opened picture takes a touch");
            Assert.That(scene.Navigation.HandleBack(), Is.EqualTo(BackAction.CloseGalleryCard));
            Assert.That((g.CardOpen, g.IsOpen), Is.EqualTo((false, true)));
            Assert.That(g.Replay(), Is.False, "no picture is open");
            Assert.That((File.ReadAllText(SavePath), driver.Screen), Is.EqualTo((saved, FlowScreen.Won)), "looking changes nothing");
            Assert.That(driver.Session, Is.SameAs(session));

            Assert.That(g.OpenCard(0), Is.True);
            g.ReplayButton.onClick.Invoke();
            Assert.That((scene.Home.IsOpen, g.IsOpen, g.PicturesHeld, driver.PlayingIndex, driver.Screen, driver.Paused), Is.EqualTo((false, false, 0, 0, FlowScreen.Start, false)));
            Assert.That(g.Replay(), Is.False, "a second tap");
            Win(driver);
            Assert.That((driver.Coins, driver.LastReward.Paid, driver.Catalog.BestStars(0)), Is.EqualTo((coins, false, stars)));
        }

        static void Win(GameSessionDriver driver)
        {
            driver.StartPlaying();
            for (int f = 0; f < 8000 && driver.Screen != FlowScreen.Won; f++)
            {
                CarefulPlayer.Act(driver.Session, driver.Tap);
                driver.Frame(Dt);
            }
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Won));
        }
    }
}
