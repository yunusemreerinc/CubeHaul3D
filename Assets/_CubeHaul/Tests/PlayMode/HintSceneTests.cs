using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Boosters;
using CubeHaul.Gameplay.Flow;
using CubeHaul.Gameplay.Hints;
using CubeHaul.Gameplay.Themes;
using CubeHaul.Levels;
using CubeHaul.Presentation.Session;
using CubeHaul.UI;
using CubeHaul.UI.Hints;
using CubeHaul.UI.Hud;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace CubeHaul.Tests.PlayMode
{
    /// <summary>
    /// Task 32 acceptance (docs/HINTS.md), in the game scene: the Hint button rings a crate that can be tapped and taps
    /// nothing; the hint goes when the game moves on, and a search the game outran is thrown away; no hint on the start
    /// screen or in the tutorial; a use is counted only for a crate pointed at, per level. Nothing is saved.
    /// </summary>
    public class HintSceneTests
    {
        GameSceneComposer.Composition scene;
        string dir;

        [SetUp]
        public void SetUp() => dir = Path.Combine(Path.GetTempPath(), "cubehaul-hints-" + Guid.NewGuid().ToString("N"));

        [TearDown]
        public void TearDown()
        {
            if (scene != null) UnityEngine.Object.DestroyImmediate(scene.Root);
            scene = null;
            if (Directory.Exists(dir)) Directory.Delete(dir, true);
        }

        string SavePath => Path.Combine(dir, "progress.json");

        /// <summary>The game scene on Fish, being played (the game itself does not move: the tests tap and step it).</summary>
        GameSessionDriver Launch(bool showStart = false)
        {
            scene = GameSceneComposer.Compose();
            GameSessionDriver driver = scene.Session;
            driver.PlayOnStart = false;
            driver.enabled = false;
            scene.Trucks.AutoStep = false;
            driver.UseLevels(LevelRepository.LoadDirectory("Assets/_CubeHaul/Levels/Content").ThrowIfErrors());
            driver.UseThemes(ThemeSet.Read(File.ReadAllText("Assets/_CubeHaul/Levels/themes.json")));
            driver.UseProgressFile(SavePath);
            scene.Navigation.ReadBackKey = false;
            Assert.That(driver.OpenLevel("fish", showStart), Is.True);
            return driver;
        }

        HintController Hints => scene.Hints;

        /// <summary>The save as it is (opening a level already writes it: the level chosen), or null.</summary>
        string SavedText => File.Exists(SavePath) ? File.ReadAllText(SavePath) : null;

        static GameObject Hit(RectTransform control)
        {
            Vector2 at = RectTransformUtility.WorldToScreenPoint(null, control.TransformPoint(control.rect.center));
            var hits = new List<RaycastResult>();
            EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = at }, hits);
            return hits.Count > 0 ? hits[0].gameObject : null;
        }

        IEnumerator WaitForHint()
        {
            for (int f = 0; f < 120 && Hints.Showing == null; f++) yield return null;
            Assert.That(Hints.Showing, Is.Not.Null, "a hint came");
            yield return null; // its ring is placed in LateUpdate
        }

        [UnityTest]
        public IEnumerator TheHintRingsACrateThatCanBeTappedAndTapsNothing()
        {
            yield return null; // the scene of the test before is gone, with its EventSystem
            GameSessionDriver driver = Launch();
            yield return null;
            GameState state = driver.Session.Game.State;
            long key = HintSearch.KeyOf(driver.Session.Game);
            string saved = SavedText;
            Button button = Hints.Button;
            Assert.That(button.interactable, Is.True);
            Assert.That(Hit((RectTransform)button.transform).GetComponentInParent<Button>(), Is.SameAs(button), "a real tap reaches it");
            Assert.That(Hints.RingShowing, Is.False);

            button.onClick.Invoke();
            Assert.That(Hints.Search, Is.Not.Null);
            Assert.That(Hints.Text.text, Is.EqualTo(HintTexts.Get(HintTexts.Searching)));
            yield return WaitForHint();
            HintResult r = Hints.Showing;
            Assert.That(r.Kind, Is.EqualTo(HintKind.Tap), r.ToString());
            Assert.That(state.CanTap(r.Column), Is.True);
            Assert.That(state.Front(r.Column).Id, Is.EqualTo(r.CrateId));
            Assert.That(Hints.Text.text, Is.EqualTo(HintTexts.Get(r.TextKey)));

            // Nothing was tapped, nothing moved, nothing was saved.
            for (int k = 0; k < state.SlotCount; k++) Assert.That(state.SlotAt(k), Is.Null);
            Assert.That(HintSearch.KeyOf(driver.Session.Game), Is.EqualTo(key));
            Assert.That(SavedText, Is.EqualTo(saved), "the hint writes nothing");

            // The ring is on that crate, and a finger on it presses the crate (the ring takes no touch).
            Assert.That(Hints.RingShowing, Is.True);
            var target = (RectTransform)scene.PlayArea.TargetOf(r.Column).transform;
            Vector3 middle = target.TransformPoint(target.rect.center);
            Assert.That(RectTransformUtility.RectangleContainsScreenPoint(Hints.RingRect, RectTransformUtility.WorldToScreenPoint(null, middle)), Is.True);
            Assert.That(Hit(target).GetComponent<ColumnTapTarget>(), Is.Not.Null);
            Assert.That(Hints.Text.raycastTarget || Hints.RingRect.GetComponent<Image>().raycastTarget, Is.False, "the hint takes no touch");
        }

        [UnityTest]
        public IEnumerator TheHintGoesWhenTheGameMovesOnAndAnOutrunSearchIsThrownAway()
        {
            GameSessionDriver driver = Launch();
            yield return null;
            // Asked, then a tap before the search ran: thrown away, nothing shown.
            Assert.That(Hints.Request(), Is.True);
            int col = 0;
            while (!driver.Session.Game.State.CanTap(col)) col++;
            Assert.That(driver.Tap(col), Is.GreaterThanOrEqualTo(0));
            yield return null;
            Assert.That((Hints.Search, Hints.Showing), Is.EqualTo(((HintSearch)null, (HintResult)null)));
            Assert.That(Hints.Text.transform.parent.gameObject.activeSelf, Is.False);

            // Shown, then the game moves on (a truck goes out): the hint goes.
            Assert.That(Hints.Request(), Is.True);
            yield return WaitForHint();
            Assert.That(Hints.RingShowing || Hints.Showing.Kind != HintKind.Tap, Is.True);
            for (int f = 0; f < 600 && HintSearch.KeyOf(driver.Session.Game) == Hints.Showing?.StateKey; f++) driver.Frame(1 / 60f);
            yield return null;
            yield return null;
            Assert.That(Hints.Showing, Is.Null);
            Assert.That(Hints.RingShowing, Is.False);

            // Another level: whatever was under way goes too.
            Assert.That(Hints.Request(), Is.True);
            driver.Restart();
            Assert.That(Hints.Search, Is.Null);
        }

        [UnityTest]
        public IEnumerator NoHintOnTheStartScreenOrInTheTutorial()
        {
            GameSessionDriver driver = Launch(showStart: true);
            yield return null;
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Start));
            Assert.That((Hints.Button.interactable, Hints.CanRequest, Hints.Request()), Is.EqualTo((false, false, false)));
            driver.StartPlaying();
            yield return null;
            Assert.That(Hints.Button.interactable, Is.True);

            Assert.That(scene.Tutorial.Begin(), Is.True);
            yield return null;
            Assert.That((Hints.Button.interactable, Hints.Request()), Is.EqualTo((false, false)), "the tutorial teaches by itself");
            scene.Tutorial.Skip();
            yield return null;
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Start), "normal play, on its start screen");
            Assert.That(Hints.Button.interactable, Is.False);
        }

        [UnityTest]
        public IEnumerator AUseIsCountedOnlyForACratePointedAtPerLevel()
        {
            GameSessionDriver driver = Launch();
            yield return null;
            Hints.Policy = BoosterPolicy.Free().SetLimit(BoosterKind.Hint, 1);

            // Every slot full: the hint says wait, and that costs nothing.
            GameState state = driver.Session.Game.State;
            for (int col = 0; col < state.ColumnCount && state.HasFreeSlot(); col++)
                while (state.CanTap(col) && state.HasFreeSlot()) driver.Tap(col);
            Assert.That(state.HasFreeSlot(), Is.False);
            Assert.That(Hints.Request(), Is.True);
            yield return WaitForHint();
            Assert.That(Hints.Showing.Kind, Is.Not.EqualTo(HintKind.Tap));
            Assert.That(Hints.Policy.UsedOf(BoosterKind.Hint), Is.Zero);

            // The level again: a crate pointed at uses the one hint of the level.
            driver.Restart();
            yield return null;
            Assert.That(Hints.Request(), Is.True);
            yield return WaitForHint();
            Assert.That(Hints.Showing.Kind, Is.EqualTo(HintKind.Tap));
            Assert.That(Hints.Policy.UsedOf(BoosterKind.Hint), Is.EqualTo(1));
            yield return null;
            Assert.That((Hints.Button.interactable, Hints.Request()), Is.EqualTo((false, false)), "none left this level");

            // A new level: the uses start over (a new player has not opened it yet: every level opened for the test).
            driver.UnlockAllLevels = true;
            Assert.That(driver.OpenLevel("fruit-strawberry", false), Is.True);
            yield return null;
            Assert.That(Hints.Button.interactable, Is.True);
            Assert.That(File.Exists(SavePath) ? File.ReadAllText(SavePath) : "", Does.Not.Contain("hint"), "nothing about hints is saved");
        }
    }
}
