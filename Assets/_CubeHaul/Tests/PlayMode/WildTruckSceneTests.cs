using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Boosters;
using CubeHaul.Gameplay.Flow;
using CubeHaul.Gameplay.Themes;
using CubeHaul.Gameplay.Trucks;
using CubeHaul.Gameplay.Undo;
using CubeHaul.Gameplay.Wild;
using CubeHaul.Levels;
using CubeHaul.Presentation.Session;
using CubeHaul.UI;
using CubeHaul.UI.Wild;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace CubeHaul.Tests.PlayMode
{
    /// <summary>
    /// Task 34 acceptance (docs/WILD_TRUCK.md), in the game scene: off by default (no button, the bottom bar as before,
    /// nothing can send one); on, the bar makes room for it, a press starts picking, a tap on a cube sends a marked Wild
    /// Truck, a cube that cannot be taken says why and picking goes on, a tap off the picture cancels and costs nothing;
    /// no Wild Truck when stuck (the stuck panel unchanged), in the tutorial or on the start screen; a use limit is kept
    /// per level; a Wild Truck after a move keeps that move from being undone. Nothing is saved.
    /// </summary>
    public class WildTruckSceneTests
    {
        const float Dt = 1 / 60f;
        GameSceneComposer.Composition scene;
        string dir;

        [SetUp]
        public void SetUp() => dir = Path.Combine(Path.GetTempPath(), "cubehaul-wild-" + Guid.NewGuid().ToString("N"));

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
  ""schemaVersion"": 1, ""levelId"": ""wild-one-slot"", ""themeId"": ""default"", ""name"": ""One slot"",
  ""picture"": { ""width"": 1, ""height"": 2, ""palette"": [""#e8424f"", ""#3fb6f2""], ""cells"": [1, 0] },
  ""edges"": ""bottom"", ""slotCount"": 1,
  ""tray"": { ""columns"": [ [ { ""id"": 0, ""color"": 1, ""count"": 1 } ], [ { ""id"": 1, ""color"": 0, ""count"": 1 } ] ] }
}");
            Assert.That(r.Ok, Is.True, string.Join("; ", r.Errors));
            return r.Level;
        }

        WildTruckController Wild => scene.Wild;

        static Rect ScreenRect(RectTransform rt)
        {
            var corners = new Vector3[4];
            rt.GetWorldCorners(corners);
            return Rect.MinMaxRect(corners[0].x, corners[0].y, corners[2].x, corners[2].y);
        }

        static GameObject Hit(Vector2 at)
        {
            var hits = new List<RaycastResult>();
            EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = at }, hits);
            return hits.Count > 0 ? hits[0].gameObject : null;
        }

        static int ReachableCube(Board b)
        {
            for (int i = 0; i < b.CellCount; i++)
                if (b.Cell(i) >= 0 && b.IsReachable(i)) return i;
            return -1;
        }

        static int ClosedCube(Board b)
        {
            for (int i = 0; i < b.CellCount; i++)
                if (b.Cell(i) >= 0 && !b.IsReachable(i) && !b.IsClaimed(i)) return i;
            return -1;
        }

        [UnityTest]
        public IEnumerator OffByDefaultTheBarIsAsItWasAndNoWildTruckGoes()
        {
            yield return null; // the scene of the test before is gone, with its EventSystem
            GameSessionDriver driver = Launch();
            Assert.That(driver.OpenLevel("fish", false), Is.True);
            yield return null;
            Assert.That(driver.WildTruckEnabled, Is.False);
            Assert.That(Wild.Button.gameObject.activeSelf, Is.False, "no Wild button in classic play");
            string[] names = { "Add Slot", "Hint", "Undo" };
            for (int k = 0; k < names.Length; k++)
            {
                var rt = (RectTransform)scene.Footer.Find(names[k]);
                Assert.That((rt.anchoredPosition.x, rt.sizeDelta.x), Is.EqualTo((WildTruckController.ClassicBar[k].x, WildTruckController.ClassicBar[k].width)), names[k]);
            }
            int cell = ReachableCube(driver.Session.Game.Board);
            Assert.That(driver.WildBlockerFor(cell), Is.EqualTo(WildBlock.Disabled));
            Assert.That(driver.SendWildTruck(cell), Is.Null);
            Assert.That(Wild.Press(), Is.False);
            Assert.That((Wild.Picking, Wild.LastAnswer, Wild.Text.text), Is.EqualTo((false, WildBlock.Disabled, WildTexts.Get(WildTexts.Disabled))));
            Assert.That((driver.Session.WildTrucksSent, driver.Session.Game.Board.Pending), Is.EqualTo((0, 0)));
        }

        [UnityTest]
        public IEnumerator PickingACubeSendsAMarkedWildTruck()
        {
            yield return null;
            GameSessionDriver driver = Launch();
            Assert.That(driver.OpenLevel("fish", false), Is.True);
            driver.WildTruckEnabled = true;
            yield return null;
            string saved = SavedText;

            // The bar makes room: six buttons, none over another, all in the bar.
            Assert.That(Wild.Button.gameObject.activeSelf, Is.True);
            Rect footer = ScreenRect(scene.Footer);
            string[] names = { "Themes", "Add Slot", "Hint", "Undo", "Wild", "Settings" };
            Rect[] rects = names.Select(n => ScreenRect((RectTransform)scene.Footer.Find(n))).ToArray();
            for (int a = 0; a < rects.Length; a++)
            {
                Assert.That(footer.Contains(rects[a].min) && footer.Contains(rects[a].max), Is.True, $"{names[a]} in the bar");
                for (int b = a + 1; b < rects.Length; b++) Assert.That(rects[a].Overlaps(rects[b]), Is.False, $"{names[a]} / {names[b]}");
            }
            Assert.That(Wild.Button.interactable, Is.True);
            Assert.That(Wild.Button.targetGraphic.color, Is.EqualTo(WildTruckController.Ready));

            // The screen maps back to the board's cells.
            Board board = driver.Session.Game.Board;
            for (int i = 0; i < board.CellCount; i += Math.Max(1, board.CellCount / 25))
                Assert.That(Wild.CellAt(Wild.ScreenPointOf(i)), Is.EqualTo(i), $"cell {i}");
            Assert.That(Wild.CellAt(new Vector2(2, 2)), Is.EqualTo(-1), "a screen corner is off the picture");

            Wild.Button.onClick.Invoke();
            Assert.That((Wild.Picking, Wild.Catcher.gameObject.activeSelf, Wild.Text.text), Is.EqualTo((true, true, WildTexts.Get(WildTexts.Pick))));
            int cell = ReachableCube(board);
            Vector2 at = Wild.ScreenPointOf(cell);
            // A graphic just switched on takes touches once its canvas has drawn it: the next frame (a finger comes later).
            yield return null;
            Assert.That(Hit(at), Is.SameAs(Wild.Catcher.gameObject), "the pick tap goes to the catcher");
            Assert.That(Wild.Text.text, Is.EqualTo(WildTexts.Get(WildTexts.Pick)), "the request stays up while picking");

            var sent = new List<TruckMotion>();
            driver.Session.TruckSent += t => sent.Add(t);
            Assert.That(Wild.PickAt(at), Is.EqualTo(WildBlock.None));
            TruckMotion wild = sent.Single();
            Assert.That((wild.Wild, wild.Cell, wild.Slot), Is.EqualTo((true, cell, -1)));
            Assert.That((Wild.Picking, Wild.Catcher.gameObject.activeSelf, Wild.Text.text), Is.EqualTo((false, false, WildTexts.Get(WildTexts.Sent))));
            Assert.That(driver.WildPolicy.UsedOf(BoosterKind.WildTruck), Is.EqualTo(1));
            Assert.That(board.IsClaimed(cell), Is.True);
            Assert.That(scene.Trucks.ShowsWildMark(wild), Is.True, "marked");

            // A rule truck has no mark; the Wild Truck collects its cube and drives home with the others.
            int col = 0;
            while (!driver.Session.Game.State.CanTap(col) || board.ReachableCount(driver.Session.Game.State.Front(col).Color) == 0) col++;
            Assert.That(scene.PlayArea.TapColumn(col, "test"), Is.GreaterThanOrEqualTo(0));
            for (int f = 0; f < 400 && !sent.Any(t => !t.Wild); f++) driver.Frame(Dt);
            TruckMotion rule = sent.First(t => !t.Wild);
            Assert.That(scene.Trucks.ShowsWildMark(rule), Is.False);
            for (int f = 0; f < 3000 && board.Cell(cell) >= 0; f++) driver.Frame(Dt);
            Assert.That(board.Cell(cell), Is.EqualTo(Cells.Empty), "collected");
            yield return null;
            Assert.That(scene.Grid.CubeAt(cell), Is.Null);
            Assert.That(SavedText, Is.EqualTo(saved), "nothing about it is saved");
        }

        [UnityTest]
        public IEnumerator ACubeThatCannotBeTakenSaysWhyAndATapOffThePictureCancels()
        {
            yield return null;
            GameSessionDriver driver = Launch();
            Assert.That(driver.OpenLevel("fish", false), Is.True);
            driver.WildTruckEnabled = true;
            driver.WildPolicy = BoosterPolicy.Free().SetLimit(BoosterKind.WildTruck, 1);
            yield return null;
            Board board = driver.Session.Game.Board;

            Assert.That(Wild.Press(), Is.True);
            int closed = ClosedCube(board);
            Assume.That(closed, Is.GreaterThanOrEqualTo(0), "fish has cubes no road reaches yet");
            Assert.That(Wild.PickAt(Wild.ScreenPointOf(closed)), Is.EqualTo(WildBlock.Unreachable));
            Assert.That((Wild.Picking, Wild.Text.text), Is.EqualTo((true, WildTexts.Get(WildTexts.Unreachable))), "picking goes on");
            Assert.That((driver.Session.Game.Board.Pending, driver.WildPolicy.UsedOf(BoosterKind.WildTruck)), Is.EqualTo((0, 0)));

            // Off the picture: cancelled, nothing spent.
            Assert.That(Wild.PickAt(new Vector2(2, 2)), Is.EqualTo(WildBlock.NoCube));
            Assert.That((Wild.Picking, Wild.Text.text), Is.EqualTo((false, WildTexts.Get(WildTexts.Cancelled))));
            // The button again cancels too.
            Assert.That(Wild.Press(), Is.True);
            Wild.Button.onClick.Invoke();
            Assert.That(Wild.Picking, Is.False);
            Assert.That(driver.WildPolicy.UsedOf(BoosterKind.WildTruck), Is.Zero);

            // The one Wild Truck of the level.
            int cell = ReachableCube(board);
            Assert.That(Wild.Press(), Is.True);
            Assert.That(Wild.PickCell(cell), Is.EqualTo(WildBlock.None));
            Assert.That(driver.WildBlockerFor(cell), Is.EqualTo(WildBlock.NoneLeft), "the one Wild Truck of the level is used");
            Assert.That(Wild.Press(), Is.False);
            Assert.That(Wild.LastAnswer, Is.EqualTo(WildBlock.NoneLeft));
            yield return null;
            Assert.That(Wild.Button.targetGraphic.color, Is.EqualTo(SessionControls.SlotSpent), "it looks spent");

            // Another go at the level: the count starts over; picking stops when the level changes.
            Assert.That(driver.Restart(), Is.True);
            Assert.That(Wild.Press(), Is.True);
            int again = ReachableCube(driver.Session.Game.Board);
            driver.Session.SendWildTruck(again);
            Assert.That(Wild.PickCell(again), Is.EqualTo(WildBlock.Claimed));
            Assert.That(Wild.Picking, Is.True);
            Assert.That(driver.Restart(), Is.True);
            Assert.That(Wild.Picking, Is.False, "a new start ends picking");
            Assert.That(driver.WildPolicy.UsedOf(BoosterKind.WildTruck), Is.Zero);
        }

        [UnityTest]
        public IEnumerator NoWildTruckWhenStuckInTheTutorialOrOnTheStartScreen()
        {
            yield return null;
            GameSessionDriver driver = Launch();
            driver.WildTruckEnabled = true;
            Assert.That(driver.OpenLevel("fish", true), Is.True);
            yield return null;
            Assert.That((driver.Screen, Wild.Button.interactable, driver.WildBlocker), Is.EqualTo((FlowScreen.Start, false, WildBlock.NotPlaying)));
            driver.StartPlaying();
            yield return null;
            Assert.That(Wild.Button.interactable, Is.True);

            // Picking ends by itself when the game stops being played.
            Assert.That(Wild.Press(), Is.True);
            Assert.That(scene.Tutorial.Begin(), Is.True);
            yield return null;
            Assert.That((Wild.Picking, Wild.Button.interactable, driver.WildBlocker), Is.EqualTo((false, false, WildBlock.Locked)), "the tutorial teaches by itself");
            scene.Tutorial.Skip();
            yield return null;

            // Stuck: refused with its reason, the stuck panel unchanged.
            Assert.That(driver.Play(OneSlot(), false), Is.True);
            yield return null;
            Assert.That(driver.Tap(0), Is.EqualTo(0)); // blue first: stuck
            for (int f = 0; f < 120 && driver.Screen != FlowScreen.Stuck; f++) driver.Frame(Dt);
            yield return null;
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Stuck));
            Assert.That(driver.WildBlockerFor(1), Is.EqualTo(WildBlock.Stuck), "red is reachable, but a stuck game stays stuck");
            Assert.That(Wild.Press(), Is.False);
            Assert.That((Wild.LastAnswer, Wild.Text.text), Is.EqualTo((WildBlock.Stuck, WildTexts.Get(WildTexts.Stuck))));
            GameFlowView flow = scene.Flow;
            Assert.That((flow.UndoButton.gameObject.activeSelf, flow.AddSlotButton.gameObject.activeSelf, flow.RetryButton.gameObject.activeSelf),
                Is.EqualTo((true, true, true)), "Undo, +1 Slot and Retry as before");

            // Undone back to before blue: a Wild Truck for red keeps that move from being undone again.
            flow.UndoButton.onClick.Invoke();
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Playing));
            Assert.That(driver.Tap(1), Is.EqualTo(0), "red into the slot");
            Assert.That(driver.CanUndo, Is.True);
            Assert.That(driver.SendWildTruck(1), Is.Not.Null, "red's cube, taking red's truck");
            Assert.That(driver.UndoBlocker, Is.EqualTo(UndoBlock.WildTruckSince));
            Assert.That(driver.Session.Game.State.SlotAt(0), Is.Null, "red's crate gave its only truck: the slot is free");
        }
    }
}
