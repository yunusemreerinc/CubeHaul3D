using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Grid;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Tutorial;
using CubeHaul.Gameplay.Undo;
using CubeHaul.Gameplay.Wild;
using CubeHaul.Levels;
using CubeHaul.Levels.Editing;
using CubeHaul.Levels.Generation;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Task 43 (docs/MECHANICS.md): iced cubes. One layer goes per collection of an orthogonal neighbor (not a diagonal
    /// one, not a claim, never twice for one collection); an iced cube blocks and is no target until its ice is gone;
    /// melting creates no capacity; the layers are in the undo/restart snapshot; the game plays the same at 3x; a classic
    /// board has no ice. The sample level is valid, solved with its rules and played to the win. Solvers never call a
    /// level solvable by rules they do not play.
    /// </summary>
    public class IceCubeTests
    {
        const double Frame = 1.0 / 60;
        const string SamplePath = "LevelFormat/examples/ice-window.level.json";

        static Board B(int w, int h, int[] cells, int colors, OpenEdges edges, params IceCube[] ice) =>
            new Board(w, h, cells, colors, edges, new BoardRules(null, ice));

        static IceCube Ice(int cell, int layers) => new IceCube(cell, layers);

        static void Collect(Board b, int i)
        {
            b.Claim(i);
            b.Eat(i);
        }

        static List<(int, int)> Cracks(Board b) => Enumerable.Range(0, b.CrackCount).Select(b.CrackAt).ToList();

        static LevelDefinition Sample()
        {
            LevelReadResult r = LevelDefinitionReader.Read(File.ReadAllText(ProjectPaths.Of(SamplePath)));
            Assert.That(r.Ok, Is.True, string.Join("; ", r.Errors));
            return r.Level;
        }

        /// <summary>Per color: cubes left = trucks left in the tray and the slots + trucks sent and not back yet.</summary>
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
        }

        // ---- the board ----

        [Test]
        public void AnOrthogonalCollectionTakesOneLayerADiagonalOneNone()
        {
            // 3x3, trucks from every side, the middle cube under two layers.
            Board b = B(3, 3, new int[9], 1, OpenEdges.All, Ice(4, 2));
            Assert.That((b.HasIce, b.IsIced(4), b.IceLayers(4), b.IcedCount, b.IsReachable(4)), Is.EqualTo((true, true, 2, 1, false)));
            Collect(b, 0); // diagonal
            Collect(b, 8); // diagonal
            Assert.That((b.IceLayers(4), b.CrackCount), Is.EqualTo((2, 0)), "diagonals take nothing");
            Collect(b, 1); // above
            Assert.That((b.IceLayers(4), b.CrackCount, b.CrackAt(0)), Is.EqualTo((1, 1, (4, 1))));
            Assert.That(b.IsReachable(4), Is.False, "still iced");
            Collect(b, 3); // left
            Assert.That((b.IceLayers(4), b.IsIced(4), b.IcedCount, b.CrackCount, b.CrackAt(1)), Is.EqualTo((0, false, 0, 2, (4, 0))));
            Assert.That((b.IsReachable(4), b.PickTarget(0) >= 0), Is.EqualTo((true, true)), "melted: an ordinary cube, reachable at once");
            Collect(b, 5);
            Assert.That(b.CrackCount, Is.EqualTo(2), "no ice left to break");
        }

        [Test]
        public void AClaimIsNotACollection()
        {
            // One row on the ramp side: a cube, the iced one, a cube.
            Board b = B(3, 1, new int[3], 1, OpenEdges.Bottom, Ice(1, 2));
            b.Claim(0);
            Assert.That((b.Pending, b.IceLayers(1), b.CrackCount), Is.EqualTo((1, 2, 0)), "pending: nothing broken yet");
            Assert.That(b.OpensUp(0), Is.False, "one claimed neighbor will not melt two layers");
            b.Claim(2);
            Assert.That(b.OpensUp(0), Is.True, "two will");
            b.Eat(0);
            Assert.That((b.IceLayers(1), b.CrackCount), Is.EqualTo((1, 1)));
            b.Eat(2);
            Assert.That((b.IceLayers(1), b.IsReachable(1)), Is.EqualTo((0, true)));
        }

        [Test]
        public void OneCollectionBreaksEachNeighborOnceAndOnlyOnce()
        {
            // The middle of a row is collected: the iced cubes on both sides lose one layer each, once.
            Board b = B(3, 1, new int[3], 1, OpenEdges.Bottom, Ice(0, 2), Ice(2, 3));
            Collect(b, 1);
            Assert.That(Cracks(b), Is.EqualTo(new[] { (0, 1), (2, 2) }), "left then right, one layer each");
            Assert.Throws<InvalidOperationException>(() => b.Eat(1), "the same collection again");
            Assert.That((b.IceLayers(0), b.IceLayers(2), b.CrackCount), Is.EqualTo((1, 2, 2)), "nothing more broken");
        }

        [Test]
        public void AnIcedCubeBlocksAndIsNeverATarget()
        {
            // One column, trucks from the bottom: the bottom cube (blue) is iced.
            int[] cells = { 0, 0, 1 };
            Board b = B(1, 3, cells, 2, OpenEdges.Bottom, Ice(2, 1));
            Assert.That((b.ReachableCount(1), b.PickTarget(1), b.ReachableCount(0), b.PickTarget(0)), Is.EqualTo((0, -1, 0, -1)));
            Assert.Throws<InvalidOperationException>(() => b.Claim(2));
            Assert.Throws<InvalidOperationException>(() => b.Eat(2));
            Assert.That((b.Remaining, b.RemainingOf(0), b.RemainingOf(1)), Is.EqualTo((3, 2, 1)), "its color counts all along");
            Assert.That(MechanicCheck.Analyze(1, 3, cells, 2, OpenEdges.Bottom, new BoardRules(null, new[] { Ice(2, 1) })).NeverMelts(2), Is.True);
        }

        [Test]
        public void SeveralIcedCubesMeltInAChain()
        {
            // A row: cube 1 (two layers) melts only after cube 2 (one layer) has melted and been collected.
            Board b = B(4, 1, new int[4], 1, OpenEdges.Bottom, Ice(1, 2), Ice(2, 1));
            Assert.That(b.IcedCount, Is.EqualTo(2));
            Assert.That(b.ReachableCells(0), Is.EqualTo(new[] { 0, 3 }));
            Collect(b, 0);
            Collect(b, 3);
            Assert.That((b.IsReachable(2), b.IsReachable(1)), Is.EqualTo((true, false)));
            Collect(b, 2);
            Collect(b, 1);
            Assert.That(Cracks(b), Is.EqualTo(new[] { (1, 1), (2, 0), (1, 0) }));
            Assert.That((b.Remaining, b.IcedCount), Is.EqualTo((0, 0)));
        }

        [Test]
        public void ACopyKeepsTheLayersAndIsItsOwn()
        {
            Board b = B(3, 1, new int[3], 1, OpenEdges.Bottom, Ice(1, 2));
            Collect(b, 0);
            Board copy = b.Copy(), seen = b.CopyAsSeen();
            Assert.That((copy.IceLayers(1), copy.CrackCount, seen.IceLayers(1)), Is.EqualTo((1, 1, 1)), "ice is seen: the player's copy has it too");
            Collect(copy, 2);
            Assert.That((copy.IceLayers(1), b.IceLayers(1), b.CrackCount), Is.EqualTo((0, 1, 1)));
        }

        [Test]
        public void BadIceIsRefused()
        {
            int[] cells = { 0, -1, 0 };
            Assert.Throws<ArgumentException>(() => B(3, 1, cells, 1, OpenEdges.All, Ice(1, 1)), "empty cell");
            Assert.Throws<ArgumentException>(() => B(3, 1, cells, 1, OpenEdges.All, Ice(3, 1)), "outside");
            Assert.Throws<ArgumentException>(() => B(3, 1, cells, 1, OpenEdges.All, Ice(0, 0)), "no layers");
            Assert.Throws<ArgumentException>(() => B(3, 1, cells, 1, OpenEdges.All, Ice(0, 4)), "too many layers");
            Assert.Throws<ArgumentException>(() => B(3, 1, cells, 1, OpenEdges.All, Ice(0, 1), Ice(0, 2)), "twice");
            Assert.Throws<ArgumentException>(() => new Board(3, 1, cells, 1, OpenEdges.All,
                new BoardRules(new[] { new MysteryCube(0, MysteryReveal.Exposed) }, new[] { Ice(0, 1) })), "mystery and ice on one cube");
        }

        [Test]
        public void TheClassicBoardHasNoIce()
        {
            Assert.That((BoardRules.Classic.Ice.Count, BoardRules.Classic.IsClassic, new BoardRules(null, new IceCube[0]).IsClassic), Is.EqualTo((0, true, true)));
            Assert.That(new BoardRules(null, new[] { Ice(0, 1) }).IsClassic, Is.False);
            // The tutorial (a classic level) played to the end: no ice, nothing told.
            GameSession s = GameSession.For(TutorialScript.Default.Level);
            int cracks = 0;
            s.IceCracked += (cell, left) => cracks++;
            Assert.That(AutoPlayer.Play(s, Frame), Is.EqualTo(AutoPlayOutcome.Won));
            Assert.That((s.Game.Board.HasIce, s.Game.Board.CrackCount, cracks), Is.EqualTo((false, 0, 0)));
            // A mystery level has no ice either.
            Assert.That(new Board(1, 2, new[] { 0, 0 }, 1, OpenEdges.Bottom, new BoardRules(new[] { new MysteryCube(0, MysteryReveal.Exposed) })).HasIce, Is.False);
        }

        // ---- the level and the session ----

        [Test]
        public void TheSampleIsValidSolvedWithItsRulesAndWon()
        {
            LevelDefinition level = Sample();
            LevelReadResult read = LevelDefinitionReader.Read(File.ReadAllText(ProjectPaths.Of(SamplePath)));
            Assert.That(read.Warnings, Is.Empty);
            Assert.That((level.SchemaVersion, level.Rules.Has(Mechanics.IceName), level.Rules.Ice.Cubes.Length), Is.EqualTo((2, true, 6)));
            Assert.That(level.Rules.Ice.Cubes.Select(c => c.Layers).Distinct().OrderBy(l => l), Is.EqualTo(new[] { 1, 2, 3 }), "every thickness");
            Assert.That(MechanicCheck.Analyze(level).AllClear, Is.True);
            SolveCheck check = GreedySolver.Check(level);
            Assert.That(check.Verdict, Is.EqualTo(SolveVerdict.Solved));
            Assert.That((check.Result.Ticks, check.Result.Taps), Is.EqualTo((level.DifficultyMetadata.Greedy.Ticks, level.DifficultyMetadata.Greedy.Taps)));
            Assert.That(RandomPlayer.WinRate(level), Is.EqualTo(level.DifficultyMetadata.WinRate));

            GameSession s = GameSession.For(level);
            var told = new List<(int, int)>();
            s.IceCracked += (cell, left) => told.Add((cell, left));
            AssertCapacity(s.Game, "at the start");
            int frames = 0;
            AutoPlayOutcome end = AutoPlayer.Play(s, Frame, afterFrame: x => AssertCapacity(x.Game, "frame " + ++frames));
            Assert.That(end, Is.EqualTo(AutoPlayOutcome.Won));
            int layers = level.Rules.Ice.Cubes.Sum(c => c.Layers);
            Assert.That(told.Count, Is.EqualTo(layers), "each layer told once");
            Assert.That(told, Is.EqualTo(Cracks(s.Game.Board)));
            foreach (IceCubeDefinition c in level.Rules.Ice.Cubes)
                Assert.That(told.Where(t => t.Item1 == c.Cell).Select(t => t.Item2), Is.EqualTo(Enumerable.Range(0, c.Layers).Select(k => c.Layers - 1 - k)),
                    "cell " + c.Cell + " melts one layer at a time");
        }

        [Test]
        public void TheGameIsTheSameEveryTimeAndAt3x()
        {
            List<(int, int)> Run(int speed)
            {
                GameSession s = GameSession.For(Sample());
                s.SetSpeed(speed);
                var told = new List<(int, int)>();
                s.IceCracked += (cell, left) => told.Add((cell, left));
                Assert.That(AutoPlayer.Play(s, Frame), Is.EqualTo(AutoPlayOutcome.Won), "at " + speed + "x");
                Assert.That((s.Game.Board.IcedCount, s.Game.Board.Remaining), Is.EqualTo((0, 0)));
                return told;
            }
            List<(int, int)> once = Run(1), again = Run(1), fast = Run(3), fastAgain = Run(3);
            Assert.That(again, Is.EqualTo(once), "deterministic at 1x");
            Assert.That(fastAgain, Is.EqualTo(fast), "deterministic at 3x");
            Assert.That(fast.Count, Is.EqualTo(once.Count), "every layer breaks once at either speed");
            Assert.That(fast.OrderBy(t => t), Is.EqualTo(once.OrderBy(t => t)));
        }

        [Test]
        public void UndoAndRestartBringTheLayersBack()
        {
            GameSession s = GameSession.For(Sample());
            SessionCheckpoint start = SessionCheckpoint.Of(s);
            int told = 0;
            s.IceCracked += (cell, left) => told++;
            for (int f = 0; f < 20_000 && s.Game.Board.CrackCount < 2; f++)
            {
                AutoPlayer.Act(s);
                s.Advance(Frame);
            }
            Assert.That(s.Game.Board.CrackCount, Is.GreaterThanOrEqualTo(2));
            Assert.That(told, Is.EqualTo(s.Game.Board.CrackCount));
            (int cell, int left) = s.Game.Board.CrackAt(0);
            SessionCheckpoint mid = SessionCheckpoint.Of(s);

            GameSession back = start.Restore();
            Assert.That((back.Game.Board.CrackCount, back.Game.Board.IcedCount, back.Game.Board.IceLayers(cell)), Is.EqualTo((0, 6, left + 1)));
            GameSession restart = GameSession.For(Sample());
            Assert.That(Enumerable.Range(0, 49).Select(restart.Game.Board.IceLayers), Is.EqualTo(Enumerable.Range(0, 49).Select(back.Game.Board.IceLayers)));

            // A restored game tells only what breaks after it, and plays on to the win.
            GameSession resumed = mid.Restore();
            int before = resumed.Game.Board.CrackCount, later = 0;
            resumed.IceCracked += (c, l) => later++;
            Assert.That(AutoPlayer.Play(resumed, Frame), Is.EqualTo(AutoPlayOutcome.Won));
            Assert.That(later, Is.EqualTo(resumed.Game.Board.CrackCount - before));
            Assert.That(s.Game.Board.CrackCount, Is.LessThan(resumed.Game.Board.CrackCount), "the restored copy is its own");
        }

        [Test]
        public void TheWildTruckWaitsForTheIce()
        {
            LevelDefinition level = Sample();
            GameSession s = GameSession.For(level);
            int iced = level.Rules.Ice.Cubes.First(c => c.Layers == 3).Cell;
            Assert.That(s.WildBlockerFor(iced), Is.EqualTo(WildBlock.Frozen));
            Assert.That(s.SendWildTruck(iced), Is.Null);
            Assert.That(WildTexts.KeyOf(WildBlock.Frozen), Is.EqualTo(WildTexts.Frozen));
            Assert.That(WildTexts.Get(WildTexts.Frozen), Does.Contain("frozen"));
        }

        // ---- solvers that do not know a rule ----

        [Test]
        public void ARuleTheBoardDoesNotPlayIsNeverCalledSolvable()
        {
            // Built in code (the reader refuses it): a level asking for a mechanic this game does not have.
            LevelDefinition level = Sample();
            level.Rules = new LevelRules { Mechanics = new[] { "rainbow" } };
            SolveCheck check = GreedySolver.Check(level);
            Assert.That((check.Verdict, check.Solved), Is.EqualTo((SolveVerdict.Unsupported, false)));
            StringAssert.Contains("rainbow", check.Reason);
            Assert.Throws<NotSupportedException>(() => GreedySolver.Solve(level), "not played as a classic level");
            Assert.Throws<NotSupportedException>(() => RandomPlayer.WinRate(level));
            Assert.Throws<NotSupportedException>(() => GameSession.For(level));
            Assert.Throws<NotSupportedException>(() => LevelBaker.Bake(level));
            Assert.That(Mechanics.All.All(m => m.BoardPlaysIt), Is.True, "every mechanic the format knows, the board plays");
        }

        [Test]
        public void BakingAnIceLevelIsVerifiedWithItsRules()
        {
            BakeResult baked = LevelBaker.Bake(Sample());
            Assert.That(baked.RulesCheck.HasValue, Is.True);
            Assert.That(baked.Verified, Is.EqualTo(baked.RulesCheck.Value.Solved));
            Assert.That(baked.Level.DifficultyMetadata.Greedy.Solved, Is.EqualTo(GreedySolver.Solve(baked.Level).Solved));
            LevelDefinition classic = Sample();
            classic.Rules = null;
            classic.SchemaVersion = LevelDefinition.CurrentSchemaVersion;
            BakeResult plain = LevelBaker.Bake(classic);
            Assert.That((plain.RulesCheck.HasValue, plain.Verified), Is.EqualTo((false, plain.Build.Verified)), "classic: the generator's verdict");
        }

        // ---- validation ----

        [TestCase("{ \"cell\": 24, \"layers\": 0 }", "OUT_OF_RANGE", "/rules/ice/cubes/0/layers")]
        [TestCase("{ \"cell\": 24, \"layers\": 4 }", "OUT_OF_RANGE", "/rules/ice/cubes/0/layers")]
        [TestCase("{ \"cell\": 24, \"layers\": 2.5 }", "WRONG_TYPE", "/rules/ice/cubes/0/layers")]
        [TestCase("{ \"cell\": 0, \"layers\": 1 }", "ICE_CELL", "/rules/ice/cubes/0/cell")]
        [TestCase("{ \"cell\": 49, \"layers\": 1 }", "ICE_CELL", "/rules/ice/cubes/0/cell")]
        [TestCase("{ \"cell\": 42, \"layers\": 3 }", "ICE_NEVER_MELTS", "/rules/ice/cubes/0")]
        public void BadIceIsReported(string cube, string code, string path)
        {
            string text = File.ReadAllText(ProjectPaths.Of(SamplePath));
            int from = text.IndexOf("\"cubes\": [", StringComparison.Ordinal), to = text.IndexOf("]", from, StringComparison.Ordinal);
            string bad = text.Substring(0, from) + "\"cubes\": [ " + cube + " ]" + text.Substring(to + 1);
            LevelReadResult r = LevelDefinitionReader.Read(bad);
            Assert.That(r.Errors.Select(e => (e.Code, e.Path)), Is.EqualTo(new[] { (code, path) }), r.Describe());
        }

        [Test]
        public void MysteryAndIceAreNotCombinedYet()
        {
            string text = File.ReadAllText(ProjectPaths.Of(SamplePath))
                .Replace("\"mechanics\": [\"ice\"],", "\"mechanics\": [\"ice\", \"mystery\"],\n    \"mystery\": { \"cubes\": [ { \"cell\": 44, \"reveal\": \"exposed\" } ] },");
            LevelReadResult r = LevelDefinitionReader.Read(text);
            Assert.That(r.Errors.Select(e => (e.Code, e.Path)), Is.EqualTo(new[] { (IssueCodes.MechanicsNotCombinable, "/rules/mechanics/1") }), r.Describe());
            Assert.That(Mechanics.CanCombine(Mechanics.IceName, Mechanics.MysteryName), Is.False);
        }

        // ---- the grid model, the look and authoring ----

        [Test]
        public void TheFieldShowsTheIceLeft()
        {
            LevelDefinition level = Sample();
            GameSession s = GameSession.For(level);
            var field = new CubeField(level.Picture);
            field.Sync(s.Game.Board);
            Assert.That(field.IcedCount, Is.EqualTo(6));
            foreach (IceCubeDefinition c in level.Rules.Ice.Cubes)
                Assert.That((field.IceOf(c.Cell), field.IsIced(c.Cell), field.StateOf(c.Cell)), Is.EqualTo((c.Layers, true, CubeState.Present)));
            for (int f = 0; f < 20_000 && s.Game.Board.CrackCount == 0; f++)
            {
                AutoPlayer.Act(s);
                s.Advance(Frame);
            }
            (int cell, int left) = s.Game.Board.CrackAt(0);
            var changed = new List<int>();
            field.Sync(s.Game.Board, changed);
            Assert.That(changed, Does.Contain(cell));
            Assert.That(field.IceOf(cell), Is.EqualTo(s.Game.Board.IceLayers(cell)));
            Assert.That(field.IceOf(cell), Is.LessThanOrEqualTo(left));
        }

        [Test]
        public void TheCubeIsSealedInABlockOfIceThickerPerLayer()
        {
            for (int layers = 1; layers <= IceCube.MaxLayers; layers++)
            {
                Assert.That(IceLook.ShellScale(layers), Is.GreaterThan(1f), "the block wraps the cube");
                Assert.That(IceLook.ShellScale(layers) * 0.9f, Is.LessThan(1f), "and stays in its cell (cubes fill 90% of it)");
                Assert.That(IceLook.ShellAlpha(layers), Is.InRange(0.3f, 0.75f), "see-through: the color shows");
                if (layers > 1)
                {
                    Assert.That(IceLook.ShellScale(layers), Is.GreaterThan(IceLook.ShellScale(layers - 1)), "thicker");
                    Assert.That(IceLook.ShellAlpha(layers), Is.GreaterThan(IceLook.ShellAlpha(layers - 1)), "more frosted");
                }
            }
            // Through the ice a cube's color moves toward the ice, but the colors of a palette stay apart.
            PaletteColor[] palette = Sample().Picture.Palette.Select(PaletteColor.Parse).ToArray();
            for (int layers = 1; layers <= IceCube.MaxLayers; layers++)
                for (int a = 0; a < palette.Length; a++)
                    for (int b = a + 1; b < palette.Length; b++)
                        Assert.That(Math.Abs(IceLook.SeenThrough(palette[a], layers).Luminance - IceLook.SeenThrough(palette[b], layers).Luminance),
                            Is.GreaterThan(0.05), $"{palette[a]} and {palette[b]} under {layers} layers");
            Assert.That(IceLook.Ice.B - IceLook.Ice.R, Is.GreaterThanOrEqualTo(40), "the ice is a blue, not a white");
            Assert.Throws<ArgumentOutOfRangeException>(() => IceLook.ShellScale(0));
            Assert.Throws<ArgumentOutOfRangeException>(() => IceLook.ShellAlpha(4));
        }

        [Test]
        public void TheBlockShowsOneRimmedDiamondPerLayerLeft()
        {
            float d = IceLook.DiamondSize, rim = d + IceLook.DiamondRim;
            for (int layers = 1; layers <= IceCube.MaxLayers; layers++)
            {
                float[] marks = IceLook.Marks(layers), halos = IceLook.Halos(layers);
                Assert.That((marks.Length, halos.Length), Is.EqualTo((layers * 12, layers * 12)), "one diamond (a quad) per layer, each with its rim");
                Assert.That(marks.Concat(halos).All(v => !float.IsNaN(v) && Math.Abs(v) < 0.5f), Is.True, "on the block's top");
                (float x, float y)[] c = IceLook.DiamondCenters(layers);
                Assert.That(c.Length, Is.EqualTo(layers));
                Assert.That(c.All(p => p.y < 0), Is.True, "on the side nearest the player");
                for (int k = 1; k < c.Length; k++) Assert.That(c[k].x - c[k - 1].x, Is.GreaterThan(2 * rim), "apart, rims too");
                Assert.That(c.Sum(p => p.x), Is.EqualTo(0).Within(1e-5), "centered");
            }
            float[] glint = IceLook.Glint();
            Assert.That(glint.Length > 0 && glint.Length % 6 == 0, Is.True);
            Assert.That(glint.All(v => Math.Abs(v) < 0.5f), Is.True);
            // A dark diamond on a white rim reads on any color under the ice.
            Assert.That(IceLook.Frost.Luminance - IceLook.Edge.Luminance, Is.GreaterThan(0.6));
            Assert.Throws<ArgumentOutOfRangeException>(() => IceLook.Marks(0));
            Assert.Throws<ArgumentOutOfRangeException>(() => IceLook.Halos(4));
        }

        [Test]
        public void TheDraftAuthorsIcedCubes()
        {
            LevelDefinition level = Sample();
            LevelDraft draft = LevelDraft.FromDefinition(level);
            Assert.That((draft.HasIce, draft.HasMystery, draft.HasMechanics, draft.IceCubes.Count, draft.IceAt(3, 3)), Is.EqualTo((true, false, true, 6, 3)));
            LevelDefinition back = draft.ToDefinition();
            Assert.That(back.SchemaVersion, Is.EqualTo(LevelDefinition.MechanicsSchemaVersion));
            Assert.That(back.Rules.Mechanics, Is.EqualTo(new[] { Mechanics.IceName }));
            Assert.That(back.Rules.Ice.Cubes.Select(c => (c.Cell, c.Layers)), Is.EqualTo(level.Rules.Ice.Cubes.Select(c => (c.Cell, c.Layers))));
            Assert.That(LevelDefinitionReader.Read(LevelDefinitionWriter.ToJson(back)).Ok, Is.True);
            Assert.That(draft.Problems(), Is.Empty);

            Assert.That(draft.SetIce(3, 3, 3), Is.False, "no change");
            Assert.That(draft.SetIce(3, 3, 4), Is.False, "too thick");
            Assert.That(draft.SetIce(0, 0, 1), Is.False, "an empty cell");
            Assert.That(draft.SetMystery(2, 2, MysteryReveal.Exposed), Is.False, "not combined with ice");
            Assert.That(draft.SetIce(3, 3, 2), Is.True);
            Assert.That((draft.IsGenerated, draft.Difficulty), Is.EqualTo((true, (DifficultyMetadata)null)), "the tray stays, its difficulty goes");

            // Ice on a bottom corner, under more layers than it has neighbors: it can never melt, and the draft says so.
            Assert.That(draft.SetIce(0, 6, 3), Is.True);
            Assert.That(draft.Problems().Any(p => p.Contains("cell 42") && p.Contains("never melt")), Is.True, string.Join("; ", draft.Problems()));

            Assert.That(draft.SetCell(0, 6, Cells.Empty), Is.True);
            Assert.That(draft.IceAt(0, 6), Is.Zero, "no cube, no ice");
            foreach (IceCubeDefinition c in draft.IceCubes) draft.SetIce(c.Cell % 7, c.Cell / 7, 0);
            Assert.That((draft.HasMechanics, draft.ToDefinition().SchemaVersion, draft.ToDefinition().Rules), Is.EqualTo((false, LevelDefinition.CurrentSchemaVersion, (LevelRules)null)));
        }
    }
}
