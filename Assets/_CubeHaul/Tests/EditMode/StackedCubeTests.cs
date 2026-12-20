using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Grid;
using CubeHaul.Gameplay.Roads;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Tutorial;
using CubeHaul.Gameplay.Undo;
using CubeHaul.Levels;
using CubeHaul.Levels.Editing;
using CubeHaul.Levels.Generation;
using CubeHaul.Levels.Images;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Task 46 (docs/MECHANICS.md): stacked cubes, two layers on the same grid. A cell (x, y, layer) holds at most one cube
    /// per layer; the top one covers the one under it. The cube under is no target while the top one is there (claimed or
    /// not); when the top one is collected it is the cell's cube, reachable at once if the cell is exposed, and the cell
    /// stays full (no road, no flood) until it is collected too. Capacity counts both layers. Stacks are in the undo and
    /// restart snapshot; a classic board has none. The validator rejects what cannot be; the sample level is won.
    /// </summary>
    public class StackedCubeTests
    {
        const double Frame = 1.0 / 60;
        const string SamplePath = "LevelFormat/examples/layer-cake.level.json";

        static Board B(int w, int h, int[] cells, int colors, OpenEdges edges, params StackedCube[] stacked) =>
            new Board(w, h, cells, colors, edges, new BoardRules(null, null, null, null, stacked));

        static StackedCube S(int cell, int color) => new StackedCube(cell, color);

        static void Collect(Board b, int i)
        {
            b.Claim(i);
            b.Eat(i);
        }

        static (int, int)[] Uncovered(Board b) => Enumerable.Range(0, b.UncoveredCount).Select(b.UncoveredAt).ToArray();

        static LevelDefinition Sample()
        {
            LevelReadResult r = LevelDefinitionReader.Read(File.ReadAllText(ProjectPaths.Of(SamplePath)));
            Assert.That(r.Ok, Is.True, string.Join("; ", r.Errors));
            return r.Level;
        }

        /// <summary>Per color: cubes left on both layers = trucks left in the tray and the slots + trucks sent and not back yet.</summary>
        static void AssertCapacity(GameEngine g, string when)
        {
            GameState s = g.State;
            Board b = g.Board;
            var trucks = new int[b.ColorCount];
            for (int c = 0; c < s.ColumnCount; c++)
                for (int r = 0; r < s.ColumnLength(c); r++)
                    trucks[s.CrateAt(c, r).Color] += s.CrateAt(c, r).Count;
            for (int k = 0; k < s.SlotCount; k++)
                if (s.SlotAt(k) is Crate crate) trucks[crate.Color] += crate.Count;
            for (int i = 0; i < b.CellCount; i++)
                if (b.IsClaimed(i)) trucks[b.Cell(i)]++;
            for (int c = 0; c < b.ColorCount; c++)
                Assert.That(trucks[c], Is.EqualTo(b.RemainingOf(c)), $"color {c} {when}");
            int left = 0;
            for (int i = 0; i < b.CellCount; i++)
                if (b.Cell(i) != Cells.Empty) left += b.IsStacked(i) ? 2 : 1;
            Assert.That(left, Is.EqualTo(b.Remaining), "remaining counts both layers " + when);
        }

        // ---- the board ----

        [Test]
        public void TheCubeUnderIsNoTargetUntilTheTopIsCollected()
        {
            Board b = B(3, 1, new[] { 0, 1, 0 }, 3, OpenEdges.All, S(1, 2));
            Assert.That((b.HasStacked, b.StackedCount, b.IsStacked(1), b.UnderOf(1), b.LayerOf(1), b.LayerOf(0)), Is.EqualTo((true, 1, true, 2, StackedCube.Top, StackedCube.Ground)));
            Assert.That((b.Remaining, b.RemainingOf(0), b.RemainingOf(1), b.RemainingOf(2)), Is.EqualTo((4, 2, 1, 1)), "both layers count");
            Assert.That((b.IsReachable(1), b.ReachableCount(2), b.PickTarget(2)), Is.EqualTo((true, 0, -1)), "the top cube is the target, not the one under");

            b.Claim(1);
            Assert.That((b.IsClaimed(1), b.Cell(1), b.UnderOf(1), b.PickTarget(2), b.UncoveredCount), Is.EqualTo((true, 1, 2, -1, 0)), "a claim uncovers nothing");

            b.Eat(1);
            Assert.That((b.Cell(1), b.UnderOf(1), b.IsStacked(1), b.LayerOf(1), b.IsClaimed(1)), Is.EqualTo((2, Cells.Empty, false, StackedCube.Ground, false)));
            Assert.That((b.IsReachable(1), b.PickTarget(2), b.IsOpen(1)), Is.EqualTo((true, 1, false)), "the cube under is reachable at once; the cell is still full");
            Assert.That((b.Remaining, b.RemainingOf(1), b.RemainingOf(2), b.StackedCount), Is.EqualTo((3, 0, 1, 0)));
            Assert.That(Uncovered(b), Is.EqualTo(new[] { (1, 2) }));

            Collect(b, 1);
            Assert.That((b.Cell(1), b.IsOpen(1), b.Remaining, b.UncoveredCount), Is.EqualTo((Cells.Empty, true, 2, 1)), "collected twice: open");
        }

        [Test]
        public void AnUncoveredCubeStillBlocksTheCubesBehindIt()
        {
            // 1x2, trucks from the bottom: the bottom cube is stacked, the top one behind it.
            Board b = B(1, 2, new[] { 0, 1 }, 3, OpenEdges.Bottom, S(1, 2));
            Assert.That((b.IsReachable(1), b.IsReachable(0)), Is.EqualTo((true, false)));
            Collect(b, 1);
            Assert.That((b.Cell(1), b.IsReachable(1), b.IsOpen(1), b.IsReachable(0), b.PickTarget(0)), Is.EqualTo((2, true, false, false, -1)),
                "the column looks emptier, but the cube under still fills the cell");
            Collect(b, 1);
            Assert.That((b.IsOpen(1), b.IsReachable(0), b.PickTarget(0)), Is.EqualTo((true, true, 0)));
        }

        [Test]
        public void NoRouteGoesThroughAStackedCellUntilBothCubesAreGone()
        {
            // 3x3, trucks from the bottom: the left column is empty behind a stacked cube (6), the right one open; the
            // target is the top middle cube, reached from the right.
            int[] cells = { -1, 0, -1, -1, 1, -1, 2, 1, -1 };
            Board b = B(3, 3, cells, 3, OpenEdges.Bottom, S(6, 1));
            Assert.That((b.IsOpen(0), b.IsOpen(3), b.IsOpen(8), b.IsReachable(1), b.IsReachable(6)), Is.EqualTo((false, false, true, true, true)));
            AssertRouteAvoidsTheLeft(b, "stacked");
            Collect(b, 6);
            Assert.That((b.Cell(6), b.IsOpen(6), b.IsOpen(3), b.IsOpen(0)), Is.EqualTo((1, false, false, false)), "the top cube gone: still sealed");
            AssertRouteAvoidsTheLeft(b, "uncovered");
            Collect(b, 6);
            Assert.That((b.IsOpen(6), b.IsOpen(3), b.IsOpen(0)), Is.EqualTo((true, true, true)), "both gone: the space behind opens");
        }

        static void AssertRouteAvoidsTheLeft(Board b, string when)
        {
            RoadPathPlanner roads = RoadPathPlanner.ForBoard(b);
            List<PointD> route = roads.Route(1);
            Assert.That(roads.LastWayInCell, Is.EqualTo(8), "in by the open column, " + when);
            foreach (int shut in new[] { 0, 3, 6 })
                Assert.That(route.Any(p => Math.Abs(p.X - roads.Center(shut).X) < 1e-6 && Math.Abs(p.Y - roads.Center(shut).Y) < 1e-6), Is.False,
                    $"never through cell {shut}, {when}");
        }

        [Test]
        public void ATruckFetchingATopCubeOpensUpTheCubeUnderItAndNothingAround()
        {
            // 2x2, all edges: the bottom-left cube is stacked over color 2; the top-left one (color 1) is exposed already.
            Board b = B(2, 2, new[] { 1, -1, 0, -1 }, 3, OpenEdges.Bottom, S(2, 2));
            Assert.That((b.OpensUp(2), b.ReachableCount(2)), Is.EqualTo((false, 0)), "nothing claimed");
            b.Claim(2);
            Assert.That(b.OpensUp(2), Is.True, "the cube under shows when the truck takes the top one");
            Assert.That(b.OpensUp(1), Is.False, "the cell stays full: nothing behind it opens");
            b.Eat(2);
            Assert.That((b.OpensUp(2), b.ReachableCount(2)), Is.EqualTo((false, 1)));
            b.Claim(2);
            Assert.That(b.OpensUp(1), Is.True, "the cube under, once claimed, opens its cell like any cube");
        }

        [Test]
        public void ACopyKeepsTheStacksAndIsItsOwn()
        {
            Board b = B(3, 1, new[] { 0, 1, 0 }, 3, OpenEdges.All, S(1, 2), S(0, 1));
            Board copy = b.Copy(), seen = b.CopyAsSeen();
            Assert.That((copy.StackedCount, seen.StackedCount, seen.UnderOf(1), copy.Remaining), Is.EqualTo((2, 2, 2, 5)), "stacks are seen");
            Collect(copy, 1);
            Assert.That((copy.UnderOf(1), copy.UncoveredCount, b.UnderOf(1), b.UncoveredCount, b.Cell(1)), Is.EqualTo((Cells.Empty, 1, 2, 0, 1)));
            Board again = copy.Copy();
            Assert.That(Uncovered(again), Is.EqualTo(Uncovered(copy)), "the log is copied too");
        }

        [Test]
        public void BadStacksAreRefused()
        {
            int[] cells = { 0, -1, 0 };
            void Refused(string why, params StackedCube[] stacked) =>
                Assert.Throws<ArgumentException>(() => B(3, 1, cells, 2, OpenEdges.All, stacked), why);
            Refused("under an empty cell", S(1, 0));
            Refused("outside", S(3, 0));
            Refused("negative cell", S(-1, 0));
            Refused("color outside", S(0, 2));
            Refused("negative color", S(0, -1));
            Refused("two cubes under one", S(0, 0), S(0, 1));
            Assert.Throws<ArgumentException>(() => new Board(3, 1, cells, 2, OpenEdges.All,
                new BoardRules(null, new[] { new IceCube(2, 1) }, null, null, new[] { S(0, 1) })), "not combined with ice yet");
            Assert.Throws<ArgumentException>(() => new Board(3, 1, cells, 2, OpenEdges.All,
                new BoardRules(new[] { new MysteryCube(2, MysteryReveal.Exposed) }, null, null, null, new[] { S(0, 1) })), "nor mystery cubes");
            Assert.Throws<ArgumentException>(() => new Board(3, 1, cells, 2, OpenEdges.All,
                new BoardRules(null, null, new[] { new KeyCube(2, 0) }, null, new[] { S(0, 1) })), "nor keys");
        }

        [Test]
        public void TheClassicBoardHasNoStacks()
        {
            Assert.That((BoardRules.Classic.Stacked.Count, BoardRules.Classic.IsClassic), Is.EqualTo((0, true)));
            Assert.That(new BoardRules(null, null, null, null, new StackedCube[0]).IsClassic, Is.True);
            Assert.That(new BoardRules(null, null, null, null, new[] { S(0, 0) }).IsClassic, Is.False);
            // The tutorial (a classic level) played to the end: no stacks, nothing told.
            GameSession s = GameSession.For(TutorialScript.Default.Level);
            int told = 0;
            s.CubeUncovered += (cell, color) => told++;
            Assert.That(AutoPlayer.Play(s, Frame), Is.EqualTo(AutoPlayOutcome.Won));
            Board b = s.Game.Board;
            Assert.That((b.HasStacked, b.StackedCount, b.UncoveredCount, b.UnderOf(0), b.IsStacked(0), told), Is.EqualTo((false, 0, 0, Cells.Empty, false, 0)));
        }

        // ---- the level and the session ----

        [Test]
        public void TheSampleIsValidSolvedWithoutBoostersAndWon()
        {
            LevelDefinition level = Sample();
            LevelReadResult read = LevelDefinitionReader.Read(File.ReadAllText(ProjectPaths.Of(SamplePath)));
            Assert.That(read.Warnings, Is.Empty);
            Assert.That((level.SchemaVersion, level.Rules.Stacked.Cubes.Length, level.CubeCount), Is.EqualTo((2, 6, 39)));
            Assert.That(level.Rules.Mechanics, Is.EqualTo(new[] { Mechanics.StackedName }));
            Assert.That(level.Tray.Columns.SelectMany(c => c).Sum(c => c.Count), Is.EqualTo(level.CubeCount), "the tray hauls both layers");
            Assert.That(MechanicCheck.Analyze(level).AllClear, Is.True);
            SolveCheck check = GreedySolver.Check(level);
            Assert.That(check.Verdict, Is.EqualTo(SolveVerdict.Solved), "the greedy player, no boosters");
            Assert.That((check.Result.Ticks, check.Result.Taps), Is.EqualTo((level.DifficultyMetadata.Greedy.Ticks, level.DifficultyMetadata.Greedy.Taps)));
            Assert.That(RandomPlayer.WinRate(level), Is.EqualTo(level.DifficultyMetadata.WinRate));

            GameSession s = GameSession.For(level);
            var told = new List<(int, int)>();
            s.CubeUncovered += (cell, color) => told.Add((cell, color));
            int f = 0;
            for (; f < 50_000 && s.Game.Status == GameStatus.Playing; f++)
            {
                AutoPlayer.Act(s);
                s.Advance(Frame);
                if (f % 30 == 0) AssertCapacity(s.Game, "at frame " + f);
            }
            Assert.That(s.Game.Status, Is.EqualTo(GameStatus.Won));
            Assert.That(s.SlotBoostUsed || s.WildTrucksSent > 0 || s.ShufflesDone > 0, Is.False, "no boosters");
            Assert.That(told.OrderBy(t => t.Item1), Is.EqualTo(level.Rules.Stacked.Cubes.Select(c => (c.Cell, c.Color)).OrderBy(t => t.Item1)), "each stack uncovered once");
            Assert.That(told, Is.EqualTo(Uncovered(s.Game.Board)), "told in the board's order");
        }

        [Test]
        public void UncoveringIsToldOnCollectionNotOnClaimAndNeverAgain()
        {
            LevelDefinition level = Sample();
            int cell = level.Rules.Stacked.Cubes[0].Cell;
            GameSession s = GameSession.For(level);
            var told = new List<int>();
            s.CubeUncovered += (c, color) => told.Add(c);
            int f = 0;
            for (; f < 20_000 && !s.Game.Board.IsClaimed(cell); f++)
            {
                AutoPlayer.Act(s);
                s.Advance(Frame);
            }
            Assert.That((s.Game.Board.IsClaimed(cell), s.Game.Board.IsStacked(cell), told.Contains(cell)), Is.EqualTo((true, true, false)), "claimed: still stacked");
            for (; f < 20_000 && s.Game.Board.IsStacked(cell); f++)
            {
                AutoPlayer.Act(s);
                s.Advance(Frame);
            }
            Assert.That((s.Game.Board.IsStacked(cell), s.Game.Board.Cell(cell), s.Game.Board.IsClaimed(cell)), Is.EqualTo((false, level.Rules.Stacked.Cubes[0].Color, false)));
            Assert.That(told.Count(c => c == cell), Is.EqualTo(1), "told on collection");
            for (int more = 0; more < 120; more++) s.Advance(Frame);
            Assert.That(told.Count(c => c == cell), Is.EqualTo(1), "and never again");
        }

        [Test]
        public void ItPlaysTheSameAtThreeTimesSpeedAndEveryRunAlike()
        {
            List<(int, int)> Run(int speed)
            {
                GameSession s = GameSession.For(Sample());
                s.SetSpeed(speed);
                var told = new List<(int, int)>();
                s.CubeUncovered += (cell, color) => told.Add((cell, color));
                Assert.That(AutoPlayer.Play(s, Frame), Is.EqualTo(AutoPlayOutcome.Won), "at " + speed + "x");
                Assert.That((s.Game.Board.StackedCount, s.Game.Board.Remaining), Is.EqualTo((0, 0)));
                return told;
            }
            List<(int, int)> once = Run(1), again = Run(1), fast = Run(3), fastAgain = Run(3);
            Assert.That(again, Is.EqualTo(once), "deterministic at 1x");
            Assert.That(fastAgain, Is.EqualTo(fast), "deterministic at 3x");
            Assert.That(fast, Is.EqualTo(once), "the same cubes uncovered in the same order at either speed");
        }

        [Test]
        public void UndoAndRestartBringTheStacksBack()
        {
            GameSession s = GameSession.For(Sample());
            SessionCheckpoint start = SessionCheckpoint.Of(s);
            for (int f = 0; f < 20_000 && s.Game.Board.UncoveredCount < 2; f++)
            {
                AutoPlayer.Act(s);
                s.Advance(Frame);
            }
            Assert.That(s.Game.Board.UncoveredCount, Is.EqualTo(2));
            SessionCheckpoint mid = SessionCheckpoint.Of(s);
            int midRemaining = s.Game.Board.Remaining;

            // Back to the start: every stack again.
            GameSession back = start.Restore();
            Board b = back.Game.Board;
            Assert.That((b.StackedCount, b.UncoveredCount, b.Remaining), Is.EqualTo((6, 0, 39)));
            GameSession restart = GameSession.For(Sample());
            Assert.That(Enumerable.Range(0, 49).Select(restart.Game.Board.UnderOf), Is.EqualTo(Enumerable.Range(0, 49).Select(b.UnderOf)));
            Assert.That(Enumerable.Range(0, 49).Select(restart.Game.Board.Cell), Is.EqualTo(Enumerable.Range(0, 49).Select(b.Cell)));

            // A restored game tells only what is uncovered after it, and plays on to the win.
            GameSession resumed = mid.Restore();
            Assert.That((resumed.Game.Board.UncoveredCount, resumed.Game.Board.Remaining), Is.EqualTo((2, midRemaining)));
            var later = new List<(int, int)>();
            resumed.CubeUncovered += (cell, color) => later.Add((cell, color));
            Assert.That(AutoPlayer.Play(resumed, Frame), Is.EqualTo(AutoPlayOutcome.Won));
            Assert.That(later.Count, Is.EqualTo(4), "the two uncovered before are not told again");
            Assert.That(later, Is.EqualTo(Uncovered(resumed.Game.Board).Skip(2).ToArray()));
            Assert.That(s.Game.Board.Remaining, Is.GreaterThan(resumed.Game.Board.Remaining), "the restored copy is its own");

            int fresh = 0;
            back.CubeUncovered += (cell, color) => fresh++;
            Assert.That(AutoPlayer.Play(back, Frame), Is.EqualTo(AutoPlayOutcome.Won));
            Assert.That(fresh, Is.EqualTo(6), "from the start again, every stack is told");
        }

        [Test]
        public void BakingAStackedLevelIsRefused()
        {
            Assert.Throws<NotSupportedException>(() => LevelBaker.Bake(Sample()), "the generator does not count stacked cubes");
        }

        // ---- the format ----

        [TestCase("{ \"cell\": 0, \"color\": 1 }", "STACKED_CELL", "/rules/stacked/cubes/6/cell")]
        [TestCase("{ \"cell\": 49, \"color\": 1 }", "STACKED_CELL", "/rules/stacked/cubes/6/cell")]
        [TestCase("{ \"cell\": 45, \"color\": 0 }", "DUPLICATE_STACKED_CELL", "/rules/stacked/cubes/6/cell")]
        [TestCase("{ \"cell\": 44, \"color\": 3 }", "STACKED_COLOR", "/rules/stacked/cubes/6/color")]
        public void BadStacksAreReported(string extra, string code, string path)
        {
            string text = File.ReadAllText(ProjectPaths.Of(SamplePath));
            string bad = text.Replace("{ \"cell\": 33, \"color\": 2 }", "{ \"cell\": 33, \"color\": 2 },\n        " + extra);
            LevelReadResult r = LevelDefinitionReader.Read(bad);
            Assert.That(r.Errors.Select(e => e.Code).Contains(code), Is.True, r.Describe());
            Assert.That(r.Errors.First(e => e.Code == code).Path, Is.EqualTo(path), r.Describe());
        }

        [Test]
        public void TheTrayMustHaulBothLayers()
        {
            string text = File.ReadAllText(ProjectPaths.Of(SamplePath)).Replace("{ \"id\": 3, \"color\": 1, \"count\": 4 }", "{ \"id\": 3, \"color\": 1, \"count\": 1 }");
            LevelReadResult r = LevelDefinitionReader.Read(text);
            Assert.That(r.Errors.Select(e => (e.Code, e.Path)), Is.EqualTo(new[] { (IssueCodes.TrayTotalMismatch, "/picture/palette/1") }), r.Describe());
        }

        [Test]
        public void StacksAreNotCombinedYet()
        {
            string text = File.ReadAllText(ProjectPaths.Of(SamplePath))
                .Replace("\"mechanics\": [\"stacked\"],", "\"mechanics\": [\"stacked\", \"ice\"],\n    \"ice\": { \"cubes\": [ { \"cell\": 44, \"layers\": 1 } ] },");
            LevelReadResult r = LevelDefinitionReader.Read(text);
            Assert.That(r.Errors.Select(e => (e.Code, e.Path)), Is.EqualTo(new[] { (IssueCodes.MechanicsNotCombinable, "/rules/mechanics/1") }), r.Describe());
            foreach (string other in new[] { Mechanics.MysteryName, Mechanics.IceName, Mechanics.KeysName })
                Assert.That(Mechanics.CanCombine(Mechanics.StackedName, other), Is.False, other);
        }

        [Test]
        public void TheWriterRoundTripsStacks()
        {
            string text = File.ReadAllText(ProjectPaths.Of(SamplePath));
            Assert.That(LevelDefinitionWriter.ToJson(Sample()), Is.EqualTo(text.Replace("\r\n", "\n")), "the sample is written as the writer writes");
            LevelDefinition copy = Sample().DeepCopy();
            copy.Rules.Stacked.Cubes[0].Color = 0;
            Assert.That(Sample().Rules.Stacked.Cubes[0].Color, Is.EqualTo(1), "a deep copy shares nothing");
            int[] under = Sample().Rules.UnderColors(49);
            Assert.That(Enumerable.Range(0, 49).Where(i => under[i] != Cells.Empty), Is.EqualTo(new[] { 29, 31, 33, 43, 45, 47 }));
            Assert.That(Sample().ToBoardRules().Stacked.Select(c => (c.Cell, c.Color)), Is.EqualTo(Sample().Rules.Stacked.Cubes.Select(c => (c.Cell, c.Color))));
            LevelDefinition off = Sample();
            off.Rules.Mechanics = new string[0];
            Assert.That(off.Rules.UnderColors(49), Is.Null, "the mechanic off: no stacks");
        }

        // ---- the grid model, the look and authoring ----

        [Test]
        public void TheFieldShowsTheCubeUnderOnceTheTopIsCollected()
        {
            LevelDefinition level = Sample();
            int[] under = level.Rules.UnderColors(level.Picture.Cells.Length);
            var field = new CubeField(level.Picture, under);
            int cell = 43;
            Assert.That((field.StackedCount, field.IsStacked(cell), field.ColorOf(cell), field.UnderOf(cell), field.GroundColorOf(cell)), Is.EqualTo((6, true, 0, 1, 1)));
            Assert.That((new CubeField(level.Picture).StackedCount, new CubeField(level.Picture).GroundColorOf(cell)), Is.EqualTo((0, 0)), "the picture alone knows no stacks");

            Board b = GameSession.For(level).Game.Board;
            b.Claim(cell);
            var changed = new List<int>();
            field.Sync(b, changed);
            Assert.That((field.StateOf(cell), field.IsStacked(cell)), Is.EqualTo((CubeState.Claimed, true)), "a claimed top cube stays on its stack");
            b.Eat(cell);
            changed.Clear();
            field.Sync(b, changed);
            Assert.That((field.StateOf(cell), field.IsStacked(cell), field.ColorOf(cell), field.UncoveredCount, changed.Contains(cell)), Is.EqualTo((CubeState.Present, false, 1, 1, true)));
            changed.Clear();
            field.Sync(b, changed);
            Assert.That(changed.Contains(cell), Is.False, "told once");

            Assert.That(field.MarkCollected(45), Is.True);
            Assert.That((field.StateOf(45), field.ColorOf(45), field.IsStacked(45)), Is.EqualTo((CubeState.Present, 1, false)), "collecting the top one shows the one under");
            Assert.That(field.MarkCollected(45), Is.True);
            Assert.That(field.StateOf(45), Is.EqualTo(CubeState.Empty));

            Assert.Throws<ArgumentException>(() => new CubeField(level.Picture, new int[3]), "one color per cell");
            int[] bad = (int[])under.Clone();
            bad[0] = 1;
            Assert.Throws<ArgumentException>(() => new CubeField(level.Picture, bad), "nothing on top of cell 0");
            bad = (int[])under.Clone();
            bad[43] = 7;
            Assert.Throws<ArgumentException>(() => new CubeField(level.Picture, bad), "outside the palette");
        }

        [Test]
        public void TheStackLooksLikeACubeOnItsBaseAndStaysOverItsCell()
        {
            Assert.That(StackLook.TopScale, Is.InRange(0.6f, 0.9f), "the top cube smaller: the one under shows round it");
            Assert.That(StackLook.Rim, Is.EqualTo((1 - StackLook.TopScale) / 2).Within(1e-6));
            Assert.That(StackLook.UnderHeight, Is.InRange(0.3f, 0.7f), "the covered cube a slab: the base of its stack");
            Assert.That(StackLook.UnderCenter(1f), Is.EqualTo(StackLook.UnderHeight / 2).Within(1e-6), "on the ground");
            Assert.That(StackLook.TopCenter(1f) - StackLook.TopScale / 2, Is.EqualTo(StackLook.UnderHeight + StackLook.Seam).Within(1e-6), "it stands on the slab");
            Assert.That(StackLook.StackTop(10f), Is.InRange(11f, 14f), "taller than a cube, but not so tall its top cube reaches over the row behind");
            Assert.Throws<ArgumentOutOfRangeException>(() => StackLook.UnderCenter(-1f));
            // The slab in its color's shade: never the same as a whole cube of that color next to it or behind it.
            foreach (string hex in Sample().Picture.Palette)
            {
                PaletteColor c = PaletteColor.Parse(hex), covered = StackLook.Covered(c);
                Assert.That((covered.R <= c.R, covered.G <= c.G, covered.B <= c.B), Is.EqualTo((true, true, true)), hex + ": darker in every channel");
                Assert.That(covered.Luminance, Is.LessThan(c.Luminance * 0.8), hex + ": clearly darker");
                Assert.That(covered.Luminance, Is.GreaterThan(c.Luminance * 0.5), hex + ": still its color");
            }
        }

        [Test]
        public void ThePreviewShowsTheStacks()
        {
            LevelDefinition level = Sample();
            LevelDefinition flat = Sample();
            flat.Rules.Mechanics = new string[0];
            flat.Rules.Stacked = null;
            Assert.That(LevelPreview.Describe(level), Does.Contain("6 STACKED"));
            Assert.That(LevelPreview.Describe(flat), Does.Not.Contain("STACKED"));
            Assert.That(LevelPreview.Render(level).Rgba, Is.Not.EqualTo(LevelPreview.Render(flat).Rgba), "the cubes under are drawn");
        }

        [Test]
        public void TheDraftAuthorsStacks()
        {
            LevelDefinition level = Sample();
            LevelDraft draft = LevelDraft.FromDefinition(level);
            Assert.That((draft.HasStacked, draft.HasIce, draft.HasMechanics, draft.StackedCubes.Count), Is.EqualTo((true, false, true, 6)));
            Assert.That((draft.UnderAt(1, 6), draft.UnderAt(1, 4), draft.UnderAt(0, 6), draft.UnderAt(0, 0)), Is.EqualTo((1, 2, Cells.Empty, Cells.Empty)));
            LevelDefinition back = draft.ToDefinition();
            Assert.That(back.SchemaVersion, Is.EqualTo(LevelDefinition.MechanicsSchemaVersion));
            Assert.That(back.Rules.Mechanics, Is.EqualTo(new[] { Mechanics.StackedName }));
            Assert.That(back.Rules.Stacked.Cubes.Select(c => (c.Cell, c.Color)), Is.EqualTo(level.Rules.Stacked.Cubes.Select(c => (c.Cell, c.Color))));
            Assert.That(draft.Problems(), Is.Empty, string.Join("; ", draft.Problems()));

            Assert.That(draft.SetUnder(0, 0, 1), Is.False, "no cube on top");
            Assert.That(draft.SetUnder(1, 6, 3), Is.False, "outside the palette");
            Assert.That(draft.SetUnder(1, 6, 1), Is.False, "no change");
            Assert.That(draft.SetIce(0, 6, 1), Is.False, "not combined with ice yet");
            Assert.That(draft.SetMystery(0, 6, MysteryReveal.Exposed), Is.False, "nor with mystery cubes");
            Assert.That(draft.SetUnder(0, 6, 2), Is.True, "one more cube under");
            Assert.That(draft.Problems(), Is.Not.Empty, "the tray is one cube short now");
            Assert.That(draft.SetUnder(0, 6, Cells.Empty), Is.True);
            Assert.That(draft.SetUnder(0, 6, Cells.Empty), Is.False);
            Assert.That(draft.Problems(), Is.Empty, string.Join("; ", draft.Problems()));
            foreach (StackedCubeDefinition c in level.Rules.Stacked.Cubes)
                Assert.That(draft.SetUnder(c.Cell % 7, c.Cell / 7, Cells.Empty), Is.True);
            Assert.That((draft.HasStacked, draft.HasMechanics, draft.ToDefinition().SchemaVersion), Is.EqualTo((false, false, LevelDefinition.CurrentSchemaVersion)), "a classic level again");
        }
    }
}
