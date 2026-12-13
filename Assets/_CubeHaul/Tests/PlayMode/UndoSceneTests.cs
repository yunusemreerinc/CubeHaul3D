using System;
using System.Collections;
using System.IO;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Boosters;
using CubeHaul.Gameplay.Flow;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Themes;
using CubeHaul.Gameplay.Trucks;
using CubeHaul.Gameplay.Undo;
using CubeHaul.Levels;
using CubeHaul.Presentation.Session;
using CubeHaul.UI;
using CubeHaul.UI.Undo;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CubeHaul.Tests.PlayMode
{
    /// <summary>
    /// Task 33 acceptance (docs/UNDO.md), in the game scene: Undo puts the game back to just before the last tap and the
    /// views are rebuilt from it (every truck shown, every cube on the board shown, nothing left over); a press that
    /// cannot undo says why; the stuck panel offers it; a won level cannot go back; the tutorial has none; a use limit is
    /// kept per level. Nothing is saved.
    /// </summary>
    public class UndoSceneTests
    {
        const float Dt = 1 / 60f;
        GameSceneComposer.Composition scene;
        string dir;

        [SetUp]
        public void SetUp() => dir = Path.Combine(Path.GetTempPath(), "cubehaul-undo-" + Guid.NewGuid().ToString("N"));

        [TearDown]
        public void TearDown()
        {
            if (scene != null) UnityEngine.Object.DestroyImmediate(scene.Root);
            scene = null;
            if (Directory.Exists(dir)) Directory.Delete(dir, true);
        }

        string SavePath => Path.Combine(dir, "progress.json");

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
  ""schemaVersion"": 1, ""levelId"": ""undo-one-slot"", ""themeId"": ""default"", ""name"": ""One slot"",
  ""picture"": { ""width"": 1, ""height"": 2, ""palette"": [""#e8424f"", ""#3fb6f2""], ""cells"": [1, 0] },
  ""edges"": ""bottom"", ""slotCount"": 1,
  ""tray"": { ""columns"": [ [ { ""id"": 0, ""color"": 1, ""count"": 1 } ], [ { ""id"": 1, ""color"": 0, ""count"": 1 } ] ] }
}");
            Assert.That(r.Ok, Is.True, string.Join("; ", r.Errors));
            return r.Level;
        }

        UndoController Undo => scene.Undo;

        /// <summary>The views show exactly the session: a model for each truck, a cube for each cell on the board (or in a truck's hands).</summary>
        void AssertViewsFollow(GameSession s, string where)
        {
            Assert.That(scene.Trucks.ActiveCount, Is.EqualTo(s.TrucksOut), $"{where}: one truck model per truck");
            foreach (TruckMotion t in s.Fleet.OnRoad) Assert.That(scene.Trucks.VisualOf(t), Is.Not.Null, $"{where}: truck for cell {t.Cell}");
            Board board = s.Game.Board;
            for (int i = 0; i < board.CellCount; i++)
            {
                bool loading = false;
                foreach (TruckMotion t in s.Fleet.OnRoad)
                    if (t.Cell == i && scene.Trucks.LoadingCubeOf(t) != null) loading = true;
                bool shown = scene.Grid.CubeAt(i) != null;
                Assert.That(shown || loading, Is.EqualTo(board.Cell(i) >= 0 || loading), $"{where}: cell {i}");
            }
        }

        [UnityTest]
        public IEnumerator UndoPutsTheGameBackAndTheViewsAreBuiltFromIt()
        {
            yield return null; // the scene of the test before is gone, with its EventSystem
            GameSessionDriver driver = Launch();
            Assert.That(driver.OpenLevel("fish", false), Is.True);
            yield return null;
            string saved = File.Exists(SavePath) ? File.ReadAllText(SavePath) : null; // the level chosen
            GameSession first = driver.Session;
            Assert.That(scene.PlayArea.TapColumn(0, "test"), Is.GreaterThanOrEqualTo(0));
            for (int f = 0; f < 200; f++) driver.Frame(Dt);
            int remaining = first.Game.Board.Remaining;
            int col = 0;
            while (!first.Game.State.CanTap(col)) col++;
            int crateId = first.Game.State.Front(col).Id;
            long frames = first.Frames;
            Assert.That(scene.PlayArea.TapColumn(col, "test"), Is.GreaterThanOrEqualTo(0));
            // On until trucks are out and some cube has been picked up since the tap.
            for (int f = 0; f < 600 && first.Game.Board.Remaining >= remaining; f++) driver.Frame(Dt);
            Assert.That(first.Game.Board.Remaining, Is.LessThan(remaining));
            yield return null;

            Assert.That(Undo.Button.interactable, Is.True);
            Assert.That(Undo.Button.targetGraphic.color, Is.EqualTo(UndoController.Ready));
            Undo.Button.onClick.Invoke();
            GameSession back = driver.Session;
            Assert.That(back, Is.Not.SameAs(first));
            Assert.That(back.IsRestored, Is.True);
            Assert.That((back.Frames, back.Game.Board.Remaining), Is.EqualTo((frames, remaining)), "just before the tap");
            Assert.That(back.Game.State.Front(col).Id, Is.EqualTo(crateId), "the crate is back in the tray");
            Assert.That((Undo.LastAnswer, Undo.CardShowing, Undo.Text.text), Is.EqualTo((UndoBlock.None, true, UndoTexts.Get(UndoTexts.Done))));
            AssertViewsFollow(back, "after undo");
            yield return null;

            // It plays on from there, the views with it, and the game left behind moves nothing.
            int oldTrucks = first.TrucksOut;
            for (int f = 0; f < 300; f++) driver.Frame(Dt);
            yield return null;
            Assert.That(first.TrucksOut, Is.EqualTo(oldTrucks));
            AssertViewsFollow(back, "played on");
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Playing));
            Assert.That(File.Exists(SavePath) ? File.ReadAllText(SavePath) : null, Is.EqualTo(saved), "undo writes nothing");
        }

        [UnityTest]
        public IEnumerator APressThatCannotUndoSaysWhy()
        {
            GameSessionDriver driver = Launch();
            Assert.That(driver.OpenLevel("fish", true), Is.True);
            yield return null;
            Assert.That((driver.Screen, Undo.Button.interactable), Is.EqualTo((FlowScreen.Start, false)), "nothing played yet");
            driver.StartPlaying();
            yield return null;
            Assert.That(Undo.Button.interactable, Is.True, "pressable, to hear why");
            Assert.That(Undo.Button.targetGraphic.color, Is.EqualTo(SessionControls.SlotSpent), "but it looks spent");
            GameSession s = driver.Session;
            Assert.That(Undo.Press(), Is.False);
            Assert.That((Undo.LastAnswer, Undo.Text.text), Is.EqualTo((UndoBlock.NothingToUndo, UndoTexts.Get(UndoTexts.NothingToUndo))));
            Assert.That(driver.Session, Is.SameAs(s), "nothing changed");

            scene.PlayArea.TapColumn(0, "test");
            Assert.That(Undo.Press(), Is.True);
            Assert.That(Undo.Press(), Is.False);
            Assert.That(Undo.LastAnswer, Is.EqualTo(UndoBlock.AlreadyUndone));

            scene.PlayArea.TapColumn(0, "test");
            Assert.That(driver.AddSlot(), Is.True);
            Assert.That(Undo.Press(), Is.False);
            Assert.That(Undo.LastAnswer, Is.EqualTo(UndoBlock.SlotAddedSince));
            Assert.That(driver.CanAddSlot, Is.False, "+1 Slot stays spent");

            // The card goes after a while.
            float until = Time.unscaledTime + UndoController.ShowSeconds + 0.5f;
            while (Undo.CardShowing && Time.unscaledTime < until) yield return null;
            Assert.That(Undo.CardShowing, Is.False);
        }

        [UnityTest]
        public IEnumerator TheStuckPanelOffersUndoAndAWonLevelCannotGoBack()
        {
            GameSessionDriver driver = Launch();
            Assert.That(driver.Play(OneSlot(), false), Is.True);
            yield return null;
            Assert.That(driver.Tap(0), Is.EqualTo(0)); // blue first: stuck
            for (int f = 0; f < 120 && driver.Screen != FlowScreen.Stuck; f++) driver.Frame(Dt);
            yield return null;
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Stuck));
            GameFlowView flow = scene.Flow;
            Assert.That((flow.UndoButton.gameObject.activeSelf, flow.AddSlotButton.gameObject.activeSelf, flow.RetryButton.gameObject.activeSelf),
                Is.EqualTo((true, true, true)), "Undo, +1 Slot and Retry");
            var u = (RectTransform)flow.UndoButton.transform;
            var r = (RectTransform)flow.RetryButton.transform;
            Assert.That(u.anchoredPosition.x, Is.LessThan(r.anchoredPosition.x));
            Assert.That(u.sizeDelta.x, Is.EqualTo(92));

            flow.UndoButton.onClick.Invoke();
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Playing), "the panel closes at once");
            Assert.That(driver.Session.Game.State.Front(0).Color, Is.EqualTo(1), "the blue crate is back");
            yield return null;
            Assert.That(flow.StuckPanel.activeSelf, Is.False);

            // The right order wins; a won level does not go back.
            driver.Tap(1);
            for (int f = 0; f < 2000 && driver.Session.Game.State.HasFreeSlot() == false; f++) driver.Frame(Dt);
            driver.Tap(0);
            for (int f = 0; f < 4000 && driver.Screen != FlowScreen.Won; f++) driver.Frame(Dt);
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Won));
            Assert.That(driver.UndoBlocker, Is.EqualTo(UndoBlock.Won));
            GameSession won = driver.Session;
            Assert.That(Undo.Press(), Is.False);
            Assert.That((Undo.LastAnswer, driver.Session), Is.EqualTo((UndoBlock.Won, won)));
        }

        [UnityTest]
        public IEnumerator NoUndoInTheTutorialAndALimitIsKeptPerLevel()
        {
            GameSessionDriver driver = Launch();
            Assert.That(driver.OpenLevel("fish", false), Is.True);
            yield return null;
            Assert.That(scene.Tutorial.Begin(), Is.True);
            yield return null;
            Assert.That((driver.UndoBlocker, Undo.Button.interactable), Is.EqualTo((UndoBlock.Locked, false)));
            scene.Tutorial.Skip();
            Assert.That(driver.OpenLevel("fish", false), Is.True);

            driver.UndoPolicy = BoosterPolicy.Free().SetLimit(BoosterKind.Undo, 1);
            scene.PlayArea.TapColumn(0, "test");
            Assert.That(Undo.Press(), Is.True);
            scene.PlayArea.TapColumn(0, "test");
            Assert.That(Undo.Press(), Is.False);
            Assert.That(Undo.LastAnswer, Is.EqualTo(UndoBlock.NoneLeft));
            Assert.That(driver.UndoPolicy.UsedOf(BoosterKind.Undo), Is.EqualTo(1), "a refused press costs nothing");
            // Another go at the level starts the count again; nothing about undo is saved.
            Assert.That(driver.Restart(), Is.True);
            scene.PlayArea.TapColumn(0, "test");
            Assert.That(Undo.Press(), Is.True);
            yield return null;
            string saved = File.Exists(SavePath) ? File.ReadAllText(SavePath) : "";
            Assert.That(saved, Does.Not.Contain("undo"));
        }
    }
}
