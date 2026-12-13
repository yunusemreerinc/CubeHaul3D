using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Linq;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Boosters;
using CubeHaul.Gameplay.Flow;
using CubeHaul.Gameplay.Shuffle;
using CubeHaul.Gameplay.Themes;
using CubeHaul.Gameplay.Undo;
using CubeHaul.Levels;
using CubeHaul.Presentation.Session;
using CubeHaul.UI;
using CubeHaul.UI.Shuffle;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CubeHaul.Tests.PlayMode
{
    /// <summary>
    /// Task 35 acceptance (docs/SHUFFLE.md), in the game scene: off by default (no button, the bottom bar as before,
    /// nothing can shuffle); on, the bar makes room for it (also beside the Wild Truck), a press shuffles the tray (the
    /// crates drawn in their new places) and says how sure it is; a refusal says why and costs nothing; stuck is refused
    /// with a pointer at +1 Slot and the stuck panel is unchanged; no Shuffle in the tutorial or on the start screen; a
    /// use limit is kept per level; a Shuffle after a move keeps that move from being undone. Nothing is saved.
    /// </summary>
    public class ShuffleSceneTests
    {
        const float Dt = 1 / 60f;
        GameSceneComposer.Composition scene;
        string dir;

        [SetUp]
        public void SetUp() => dir = Path.Combine(Path.GetTempPath(), "cubehaul-shuffle-" + Guid.NewGuid().ToString("N"));

        [TearDown]
        public void TearDown()
        {
            if (scene != null) UnityEngine.Object.DestroyImmediate(scene.Root);
            scene = null;
            if (Directory.Exists(dir)) Directory.Delete(dir, true);
        }

        string SavePath => Path.Combine(dir, "progress.json");
        string SavedText => File.Exists(SavePath) ? File.ReadAllText(SavePath) : null;

        GameSessionDriver Launch()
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
            return driver;
        }

        /// <summary>1 x 2, trucks from the bottom only, one slot: a blue cube on a red one. Blue first is stuck at once.</summary>
        static LevelDefinition OneSlot()
        {
            LevelReadResult r = LevelDefinitionReader.Read(@"{
  ""schemaVersion"": 1, ""levelId"": ""shuffle-one-slot"", ""themeId"": ""default"", ""name"": ""One slot"",
  ""picture"": { ""width"": 1, ""height"": 2, ""palette"": [""#e8424f"", ""#3fb6f2""], ""cells"": [1, 0] },
  ""edges"": ""bottom"", ""slotCount"": 1,
  ""tray"": { ""columns"": [ [ { ""id"": 0, ""color"": 1, ""count"": 1 } ], [ { ""id"": 1, ""color"": 0, ""count"": 1 } ] ] }
}");
            Assert.That(r.Ok, Is.True, string.Join("; ", r.Errors));
            return r.Level;
        }

        ShuffleController Shuffle => scene.Shuffle;

        static Rect ScreenRect(RectTransform rt)
        {
            var corners = new Vector3[4];
            rt.GetWorldCorners(corners);
            return Rect.MinMaxRect(corners[0].x, corners[0].y, corners[2].x, corners[2].y);
        }

        static string Tray(GameState st)
        {
            string s = "";
            for (int c = 0; c < st.ColumnCount; c++)
            {
                for (int r = 0; r < st.ColumnLength(c); r++) s += st.CrateAt(c, r).Id + " ";
                s += ";";
            }
            return s;
        }

        /// <summary>The buttons shown in the bar fit in it, none over another (Themes and Settings included).</summary>
        void AssertBar(string[] middle, (float x, float width, int font)[] spots)
        {
            Rect footer = ScreenRect(scene.Footer);
            string[] names = new[] { "Themes" }.Concat(middle).Concat(new[] { "Settings" }).ToArray();
            Rect[] rects = names.Select(n => ScreenRect((RectTransform)scene.Footer.Find(n))).ToArray();
            for (int a = 0; a < rects.Length; a++)
            {
                Assert.That(footer.Contains(rects[a].min) && footer.Contains(rects[a].max), Is.True, $"{names[a]} in the bar");
                for (int b = a + 1; b < rects.Length; b++) Assert.That(rects[a].Overlaps(rects[b]), Is.False, $"{names[a]} / {names[b]}");
            }
            for (int k = 0; k < middle.Length; k++)
            {
                var rt = (RectTransform)scene.Footer.Find(middle[k]);
                Assert.That((rt.anchoredPosition.x, rt.sizeDelta.x), Is.EqualTo((spots[k].x, spots[k].width)), middle[k]);
                Assert.That(rt.Find("Label").GetComponent<UnityEngine.UI.Text>().fontSize, Is.EqualTo(spots[k].font), middle[k]);
                Assert.That(Mathf.Abs(spots[k].x) + spots[k].width / 2, Is.LessThanOrEqualTo(BoosterBar.HalfSpan), middle[k]);
            }
        }

        [UnityTest]
        public IEnumerator OffByDefaultTheBarIsAsItWasAndNothingShuffles()
        {
            yield return null; // the scene of the test before is gone, with its EventSystem
            GameSessionDriver driver = Launch();
            Assert.That(driver.OpenLevel("fish", false), Is.True);
            yield return null;
            Assert.That(driver.ShuffleEnabled, Is.False);
            Assert.That(Shuffle.Button.gameObject.activeSelf, Is.False, "no Shuffle button in classic play");
            AssertBar(new[] { "Add Slot", "Hint", "Undo" }, BoosterBar.Classic);
            string tray = Tray(driver.Session.Game.State);
            Assert.That(driver.ShuffleBlocker, Is.EqualTo(ShuffleBlock.Disabled));
            Assert.That(driver.Shuffle().Block, Is.EqualTo(ShuffleBlock.Disabled));
            Assert.That(Shuffle.Press(), Is.False);
            Assert.That((Shuffle.LastAnswer.Block, Shuffle.Text.text), Is.EqualTo((ShuffleBlock.Disabled, ShuffleTexts.Get(ShuffleTexts.Disabled))));
            Assert.That((Tray(driver.Session.Game.State), driver.Session.ShufflesDone, driver.ShufflePolicy.UsedOf(BoosterKind.Shuffle)), Is.EqualTo((tray, 0, 0)));
            Assert.That(driver.Session.Seed, Is.EqualTo(TrayShuffle.SeedFor("fish")), "the level's seed, set whatever the mode");
        }

        [UnityTest]
        public IEnumerator APressShufflesTheTrayAndTheCratesAreDrawnInTheirNewPlaces()
        {
            yield return null;
            GameSessionDriver driver = Launch();
            Assert.That(driver.OpenLevel("fish", false), Is.True);
            driver.ShuffleEnabled = true;
            yield return null;
            string saved = SavedText;

            Assert.That(Shuffle.Button.gameObject.activeSelf, Is.True);
            AssertBar(new[] { "Add Slot", "Hint", "Undo", "Shuffle" }, BoosterBar.WithShuffle);
            Assert.That(Shuffle.Button.interactable, Is.True);
            Assert.That(Shuffle.Button.targetGraphic.color, Is.EqualTo(ShuffleController.Ready));

            GameState st = driver.Session.Game.State;
            string before = Tray(st);
            ShufflePlan preview = driver.PreviewShuffle();
            Assert.That(preview.Ok, Is.True, preview.ToString());
            Assert.That((Tray(st), driver.Session.ShufflesDone, driver.ShufflePolicy.UsedOf(BoosterKind.Shuffle)), Is.EqualTo((before, 0, 0)), "a preview changes nothing");

            Shuffle.Button.onClick.Invoke();
            Assert.That(Shuffle.LastAnswer.Ok, Is.True);
            Assert.That(Shuffle.LastAnswer.Order, Is.EqualTo(preview.Order), "it did what the preview showed");
            Assert.That(Tray(st), Is.Not.EqualTo(before));
            Assert.That((driver.Session.ShufflesDone, driver.ShufflePolicy.UsedOf(BoosterKind.Shuffle)), Is.EqualTo((1, 1)));
            Assert.That(Shuffle.Text.text, Is.EqualTo(ShuffleTexts.Get(ShuffleTexts.KeyOf(Shuffle.LastAnswer))));
            Assert.That(Shuffle.CardShowing, Is.True);

            // The tray drawn as it is now.
            yield return null;
            for (int c = 0; c < st.ColumnCount; c++)
            {
                if (st.Front(c) == null) continue;
                Assert.That(scene.PlayArea.TrayWidget(c, 0).Label.text, Is.EqualTo(st.Front(c).Count.ToString(CultureInfo.InvariantCulture)), $"column {c}");
            }

            // With the Wild Truck as well: five buttons, still apart.
            driver.WildTruckEnabled = true;
            yield return null;
            AssertBar(new[] { "Add Slot", "Hint", "Undo", "Wild", "Shuffle" }, BoosterBar.WithBoth);
            driver.ShuffleEnabled = false;
            yield return null;
            Assert.That(Shuffle.Button.gameObject.activeSelf, Is.False);
            AssertBar(new[] { "Add Slot", "Hint", "Undo", "Wild" }, BoosterBar.WithWild);
            Assert.That(SavedText, Is.EqualTo(saved), "nothing about it is saved");
        }

        [UnityTest]
        public IEnumerator AUseLimitIsKeptPerLevelAndARefusalCostsNothing()
        {
            yield return null;
            GameSessionDriver driver = Launch();
            Assert.That(driver.OpenLevel("fish", false), Is.True);
            driver.ShuffleEnabled = true;
            driver.ShufflePolicy = BoosterPolicy.Free().SetLimit(BoosterKind.Shuffle, 1);
            yield return null;
            Assert.That(Shuffle.Press(), Is.True);
            string tray = Tray(driver.Session.Game.State);
            Assert.That(driver.ShuffleBlocker, Is.EqualTo(ShuffleBlock.NoneLeft));
            Assert.That(Shuffle.Press(), Is.False);
            Assert.That((Shuffle.LastAnswer.Block, Shuffle.Text.text), Is.EqualTo((ShuffleBlock.NoneLeft, ShuffleTexts.Get(ShuffleTexts.NoneLeft))));
            Assert.That((Tray(driver.Session.Game.State), driver.Session.ShufflesDone), Is.EqualTo((tray, 1)));
            yield return null;
            Assert.That(Shuffle.Button.targetGraphic.color, Is.EqualTo(SessionControls.SlotSpent), "it looks spent");

            // Another go: the count starts over, and the same level gives the same first shuffle.
            Assert.That(driver.Restart(), Is.True);
            Assert.That(driver.ShufflePolicy.UsedOf(BoosterKind.Shuffle), Is.Zero);
            Assert.That(Shuffle.Press(), Is.True);
            Assert.That(Tray(driver.Session.Game.State), Is.EqualTo(tray), "same level, same seed: same order");
        }

        [UnityTest]
        public IEnumerator NoShuffleWhenStuckInTheTutorialOrOnTheStartScreen()
        {
            yield return null;
            GameSessionDriver driver = Launch();
            driver.ShuffleEnabled = true;
            Assert.That(driver.OpenLevel("fish", true), Is.True);
            yield return null;
            Assert.That((driver.Screen, Shuffle.Button.interactable, driver.ShuffleBlocker), Is.EqualTo((FlowScreen.Start, false, ShuffleBlock.NotPlaying)));
            driver.StartPlaying();
            yield return null;
            Assert.That(Shuffle.Button.interactable, Is.True);
            Assert.That(scene.Tutorial.Begin(), Is.True);
            yield return null;
            Assert.That((Shuffle.Button.interactable, driver.ShuffleBlocker), Is.EqualTo((false, ShuffleBlock.Locked)), "the tutorial teaches by itself");
            scene.Tutorial.Skip();
            yield return null;

            // Stuck: refused with its reason (+1 Slot is what can help), the stuck panel unchanged.
            Assert.That(driver.Play(OneSlot(), false), Is.True);
            yield return null;
            Assert.That(driver.Tap(0), Is.EqualTo(0)); // blue first: stuck
            for (int f = 0; f < 120 && driver.Screen != FlowScreen.Stuck; f++) driver.Frame(Dt);
            yield return null;
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Stuck));
            Assert.That(Shuffle.Press(), Is.False);
            Assert.That((Shuffle.LastAnswer.Block, Shuffle.Text.text), Is.EqualTo((ShuffleBlock.Stuck, ShuffleTexts.Get(ShuffleTexts.StuckAddSlot))));
            GameFlowView flow = scene.Flow;
            Assert.That((flow.UndoButton.gameObject.activeSelf, flow.AddSlotButton.gameObject.activeSelf, flow.RetryButton.gameObject.activeSelf),
                Is.EqualTo((true, true, true)), "Undo, +1 Slot and Retry as before");
            Assert.That(driver.ShufflePolicy.UsedOf(BoosterKind.Shuffle), Is.Zero);

            // Undone back to before blue: blue and red swap columns (red, reachable, still at a front).
            flow.UndoButton.onClick.Invoke();
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Playing));
            GameState st = driver.Session.Game.State;
            Assert.That((st.Front(0).Color, st.Front(1).Color), Is.EqualTo((1, 0)));
            Assert.That(driver.Shuffle().Ok, Is.True);
            Assert.That((st.Front(0).Color, st.Front(1).Color), Is.EqualTo((0, 1)), "swapped");
            // Red into the slot: one crate left in the tray, too few to shuffle.
            Assert.That(driver.Tap(0), Is.EqualTo(0));
            Assert.That(driver.Shuffle().Block, Is.EqualTo(ShuffleBlock.TooFewCrates));
        }

        [UnityTest]
        public IEnumerator AShuffleAfterAMoveKeepsItFromBeingUndone()
        {
            yield return null;
            GameSessionDriver driver = Launch();
            Assert.That(driver.OpenLevel("fish", false), Is.True);
            driver.ShuffleEnabled = true;
            yield return null;
            GameState st = driver.Session.Game.State;
            int col = Enumerable.Range(0, st.ColumnCount).First(c => st.CanTap(c) && driver.Session.Game.Board.ReachableCount(st.Front(c).Color) > 0);
            Assert.That(driver.Tap(col), Is.GreaterThanOrEqualTo(0));
            Assert.That(driver.CanUndo, Is.True);
            Assert.That(Shuffle.Press(), Is.True);
            Assert.That(driver.UndoBlocker, Is.EqualTo(UndoBlock.ShuffleSince));
            Assert.That(scene.Undo.Press(), Is.False);
            Assert.That(scene.Undo.Text.text, Is.EqualTo(UndoTexts.Get(UndoTexts.ShuffleSince)));
        }
    }
}
