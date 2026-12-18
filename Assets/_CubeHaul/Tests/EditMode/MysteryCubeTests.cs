using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Grid;
using CubeHaul.Gameplay.Hints;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Shuffle;
using CubeHaul.Gameplay.Undo;
using CubeHaul.Gameplay.Visual;
using CubeHaul.Gameplay.Wild;
using CubeHaul.Levels;
using CubeHaul.Levels.Editing;
using CubeHaul.Levels.Generation;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Task 42 (docs/MECHANICS.md): mystery cubes. A hidden cube blocks like any cube, is never a truck's target, and is
    /// revealed once, by its rule; its true color counts all along; nothing the player is told (hints, the Shuffle, the
    /// Wild Truck, OpensUp) depends on a color not seen yet; a board with no rules plays as before. The sample level is
    /// valid, solvable and played to the win; the level draft authors mystery cubes as schema version 2.
    /// </summary>
    public class MysteryCubeTests
    {
        const double Frame = 1.0 / 60;
        const string SamplePath = "LevelFormat/examples/mystery-gift.level.json";

        static Board B(int w, int h, int[] cells, int colors, OpenEdges edges, params MysteryCube[] mystery) =>
            new Board(w, h, cells, colors, edges, new BoardRules(mystery));

        static MysteryCube Exposed(int cell) => new MysteryCube(cell, MysteryReveal.Exposed);
        static MysteryCube ByNeighbor(int cell) => new MysteryCube(cell, MysteryReveal.NeighborCollected);

        static void Collect(Board b, int i)
        {
            b.Claim(i);
            b.Eat(i);
        }

        static LevelDefinition Sample()
        {
            LevelReadResult r = LevelDefinitionReader.Read(File.ReadAllText(ProjectPaths.Of(SamplePath)));
            Assert.That(r.Ok, Is.True, string.Join("; ", r.Errors));
            return r.Level;
        }

        // ---- the board ----

        [Test]
        public void AHiddenCubeBlocksAndIsNeverATarget()
        {
            // One column, trucks from the bottom: the bottom cube (blue) is hidden until a neighbor is collected.
            int[] cells = { 0, 0, 1 };
            Board b = B(1, 3, cells, 2, OpenEdges.Bottom, ByNeighbor(2));
            Assert.That(b.HasMystery, Is.True);
            Assert.That((b.IsHidden(2), b.IsReachable(2), b.ReachableCount(1), b.PickTarget(1)), Is.EqualTo((true, false, 0, -1)));
            Assert.That((b.ReachableCount(0), b.PickTarget(0)), Is.EqualTo((0, -1)), "the red cubes behind it stay blocked");
            Assert.Throws<InvalidOperationException>(() => b.Claim(2));
            Assert.Throws<InvalidOperationException>(() => b.Eat(2));
            // Its true color counts all along.
            Assert.That((b.Remaining, b.RemainingOf(0), b.RemainingOf(1), b.HiddenCount, b.RevealedCount), Is.EqualTo((3, 2, 1, 1, 0)));

            Board classic = new Board(1, 3, cells, 2, OpenEdges.Bottom);
            Assert.That((classic.HasMystery, classic.ReachableCount(1), classic.PickTarget(1)), Is.EqualTo((false, 1, 2)));
        }

        [Test]
        public void AnExposedRuleRevealsWhenTheCubeIsFirstReached()
        {
            // Top to bottom: blue (hidden until exposed), red, red.
            Board b = B(1, 3, new[] { 1, 0, 0 }, 2, OpenEdges.Bottom, Exposed(0));
            Assert.That((b.IsHidden(0), b.RevealedCount), Is.EqualTo((true, 0)));
            Collect(b, 2);
            Assert.That((b.IsHidden(0), b.RevealedCount), Is.EqualTo((true, 0)), "not exposed yet");
            b.Claim(1);
            Assert.That(b.IsHidden(0), Is.True, "a claim opens nothing");
            b.Eat(1);
            Assert.That((b.IsHidden(0), b.RevealedCount, b.RevealedAt(0)), Is.EqualTo((false, 1, 0)));
            Assert.That((b.IsReachable(0), b.ReachableCount(1), b.PickTarget(1)), Is.EqualTo((true, 1, 0)));
            Collect(b, 0);
            Assert.That((b.RevealedCount, b.HiddenCount, b.Remaining), Is.EqualTo((1, 0, 0)), "revealed once");
        }

        [Test]
        public void AnExposedRuleOnTheEdgeRevealsAtTheStart()
        {
            Board b = B(1, 2, new[] { 0, 1 }, 2, OpenEdges.Bottom, Exposed(1));
            Assert.That((b.IsHidden(1), b.RevealedCount, b.RevealedAt(0), b.ReachableCount(1)), Is.EqualTo((false, 1, 1, 1)));
        }

        [Test]
        public void ANeighborRuleWaitsForANeighborToBeCollected()
        {
            // One row on the ramp side: red, then a hidden blue that is reached from the start but still hidden.
            Board b = B(2, 1, new[] { 0, 1 }, 2, OpenEdges.Bottom, ByNeighbor(1));
            Assert.That((b.IsHidden(1), b.ReachableCount(1)), Is.EqualTo((true, 0)), "reached, still hidden");
            b.Claim(0);
            Assert.That(b.IsHidden(1), Is.True, "claimed is not collected");
            b.Eat(0);
            Assert.That((b.IsHidden(1), b.RevealedCount, b.ReachableCount(1), b.PickTarget(1)), Is.EqualTo((false, 1, 1, 1)));
        }

        [Test]
        public void NeighborsAreRevealedInTheNeighborOrder()
        {
            // Hidden on both sides and above: left, right, then up.
            int[] cells =
            {
                -1, 1, -1,
                1, 0, 1,
            };
            Board b = B(3, 2, cells, 2, OpenEdges.Bottom, ByNeighbor(5), ByNeighbor(1), ByNeighbor(3));
            Assert.That(b.RevealedCount, Is.Zero);
            Collect(b, 4);
            Assert.That(Enumerable.Range(0, b.RevealedCount).Select(b.RevealedAt), Is.EqualTo(new[] { 3, 5, 1 }));
        }

        [Test]
        public void OpensUpSaysNothingOfAHiddenColor()
        {
            int[] cells = { 1, 0 };
            Board hidden = B(1, 2, cells, 2, OpenEdges.Bottom, Exposed(0));
            Board classic = new Board(1, 2, cells, 2, OpenEdges.Bottom);
            hidden.Claim(1);
            classic.Claim(1);
            Assert.That(classic.OpensUp(1), Is.True);
            Assert.That(hidden.OpensUp(1), Is.False, "its color is not known yet");
            hidden.Eat(1);
            Assert.That((hidden.IsHidden(0), hidden.ReachableCount(1)), Is.EqualTo((false, 1)));
        }

        [Test]
        public void TheSeenCopyNeverRevealsButACopyDoes()
        {
            Board b = B(1, 2, new[] { 1, 0 }, 2, OpenEdges.Bottom, Exposed(0));
            Board seen = b.CopyAsSeen();
            Board copy = b.Copy();
            Assert.That(seen.RevealRuleOf(0), Is.EqualTo(MysteryReveal.Never));
            Collect(seen, 1);
            Collect(copy, 1);
            Assert.That((seen.IsHidden(0), seen.RevealedCount, seen.ReachableCount(1)), Is.EqualTo((true, 0, 0)));
            Assert.That((copy.IsHidden(0), copy.RevealedCount, copy.ReachableCount(1)), Is.EqualTo((false, 1, 1)));
            Assert.That((b.IsHidden(0), b.Cell(1), b.RevealRuleOf(0)), Is.EqualTo((true, 0, MysteryReveal.Exposed)), "the board itself is untouched");
            Board classic = new Board(1, 1, new[] { 0 }, 1).CopyAsSeen();
            Assert.That((classic.HasMystery, classic.ReachableCount(0)), Is.EqualTo((false, 1)));
        }

        [Test]
        public void NoRulesIsTheClassicBoard()
        {
            Assert.That((BoardRules.Classic.IsClassic, new BoardRules(null).IsClassic, new BoardRules(new MysteryCube[0]).IsClassic), Is.EqualTo((true, true, true)));
            int[] cells = { 0, 1, -1, 1, 0, 1 };
            Board a = new Board(3, 2, cells, 2, OpenEdges.Bottom);
            Board b = new Board(3, 2, cells, 2, OpenEdges.Bottom, BoardRules.Classic);
            Assert.That((b.HasMystery, b.HiddenCount, b.RevealedCount, b.RevealRuleOf(0)), Is.EqualTo((false, 0, 0, MysteryReveal.None)));
            for (int c = 0; c < 2; c++) Assert.That(b.ReachableCells(c), Is.EqualTo(a.ReachableCells(c)));
        }

        [Test]
        public void BadRulesAreRefused()
        {
            int[] cells = { 0, -1 };
            Assert.Throws<ArgumentException>(() => B(2, 1, cells, 1, OpenEdges.All, Exposed(1)), "empty cell");
            Assert.Throws<ArgumentException>(() => B(2, 1, cells, 1, OpenEdges.All, Exposed(2)), "outside");
            Assert.Throws<ArgumentException>(() => B(2, 1, cells, 1, OpenEdges.All, Exposed(0), ByNeighbor(0)), "twice");
            Assert.Throws<ArgumentException>(() => B(2, 1, cells, 1, OpenEdges.All, new MysteryCube(0, MysteryReveal.None)), "no rule");
            Assert.Throws<ArgumentException>(() => B(2, 1, cells, 1, OpenEdges.All, new MysteryCube(0, MysteryReveal.Never)), "never is the player's view only");
        }

        // ---- the deadlock check ----

        [Test]
        public void TheCheckFindsCubesThatNeverShow()
        {
            // Two hidden neighbors waiting on each other.
            MechanicCheck.Result r = MechanicCheck.Analyze(2, 1, new[] { 0, 1 }, 2, OpenEdges.Bottom, new BoardRules(new[] { ByNeighbor(0), ByNeighbor(1) }));
            Assert.That((r.NeverRevealed(0), r.NeverRevealed(1), r.Stranded, r.AllClear), Is.EqualTo((true, true, 2, false)));

            MechanicCheck.Result start = MechanicCheck.Analyze(1, 2, new[] { 0, 1 }, 2, OpenEdges.Bottom, new BoardRules(new[] { Exposed(1) }));
            Assert.That((start.RevealedAtStart(1), start.AllClear), Is.EqualTo((true, true)));

            MechanicCheck.Result sample = MechanicCheck.Analyze(Sample());
            Assert.That(sample.AllClear, Is.True);
            Assert.That(Enumerable.Range(0, 49).Any(sample.RevealedAtStart), Is.False);
        }

        // ---- the level and the session ----

        [Test]
        public void TheSampleIsValidSolvableAndPlaysToTheWin()
        {
            LevelDefinition level = Sample();
            LevelReadResult read = LevelDefinitionReader.Read(File.ReadAllText(ProjectPaths.Of(SamplePath)));
            Assert.That(read.Warnings, Is.Empty);
            Assert.That((level.SchemaVersion, level.HasMechanics, level.Rules.Has(Mechanics.MysteryName), level.Rules.Mystery.Cubes.Length),
                Is.EqualTo((LevelDefinition.MechanicsSchemaVersion, true, true, 8)));
            Assert.That(GreedySolver.Solve(level).Solved, Is.True);
            Assert.That(RandomPlayer.WinRate(level), Is.GreaterThan(0));

            GameSession s = GameSession.For(level);
            Assert.That((s.Game.Board.HiddenCount, s.Game.Board.RevealedCount), Is.EqualTo((8, 0)));
            var reveals = new List<(int cell, int color)>();
            s.CubeRevealed += (cell, color) => reveals.Add((cell, color));
            Assert.That(AutoPlayer.Play(s, Frame), Is.EqualTo(AutoPlayOutcome.Won));
            Assert.That(reveals.Select(r => r.cell).OrderBy(c => c), Is.EqualTo(level.Rules.Mystery.Cubes.Select(m => m.Cell).OrderBy(c => c)), "each once");
            foreach ((int cell, int color) in reveals) Assert.That(color, Is.EqualTo(level.Picture.Cells[cell]), "its true color");
            Assert.That(s.Game.Board.Remaining, Is.Zero);
        }

        [Test]
        public void ARevealIsToldOnceAndUndoHidesItAgain()
        {
            GameSession s = GameSession.For(Sample());
            SessionCheckpoint start = SessionCheckpoint.Of(s);
            int told = 0;
            s.CubeRevealed += (cell, color) => told++;
            for (int f = 0; f < 20_000 && s.Game.Board.RevealedCount == 0; f++)
            {
                AutoPlayer.Act(s);
                s.Advance(Frame);
            }
            Assert.That(s.Game.Board.RevealedCount, Is.GreaterThan(0));
            Assert.That(told, Is.EqualTo(s.Game.Board.RevealedCount));
            int first = s.Game.Board.RevealedAt(0);
            for (int f = 0; f < 30; f++) s.Advance(Frame);
            Assert.That(told, Is.EqualTo(s.Game.Board.RevealedCount), "never twice");

            GameSession back = start.Restore();
            Assert.That((back.Game.Board.IsHidden(first), back.Game.Board.RevealedCount, back.Game.Board.HiddenCount), Is.EqualTo((true, 0, 8)));
            Assert.That(s.Game.Board.IsHidden(first), Is.False, "the restored copy is its own");
        }

        [Test]
        public void TheWildTruckWaitsForTheColor()
        {
            GameSession s = GameSession.For(Sample());
            Assert.That(s.WildBlockerFor(28), Is.EqualTo(WildBlock.Hidden));
            Assert.That(s.WildBlockerFor(9), Is.EqualTo(WildBlock.Hidden));
            Assert.That(s.SendWildTruck(28), Is.Null);
            Assert.That(WildTexts.KeyOf(WildBlock.Hidden), Is.EqualTo(WildTexts.Hidden));
            Assert.That(WildTexts.Get(WildTexts.Hidden), Does.Contain("mystery"));
        }

        [Test]
        public void HintsDoNotDependOnColorsNotSeenYet()
        {
            // Two levels the player cannot tell apart: two hidden cubes (34 yellow-blue, 38 yellow) swap colors; the
            // tray is the same. While both stay hidden, every hint must be the same.
            LevelDefinition a = Sample();
            LevelDefinition b = a.DeepCopy();
            (b.Picture.Cells[34], b.Picture.Cells[38]) = (b.Picture.Cells[38], b.Picture.Cells[34]);
            Assert.That(b.Picture.Cells[34], Is.Not.EqualTo(a.Picture.Cells[34]));
            GameSession sa = GameSession.For(a), sb = GameSession.For(b);
            int hints = 0;
            for (int step = 0; step < 40; step++)
            {
                Board ba = sa.Game.Board, bb = sb.Game.Board;
                if (!ba.IsHidden(34) || !ba.IsHidden(38) || !bb.IsHidden(34) || !bb.IsHidden(38) || sa.IsOver) break;
                HintResult ha = new HintSearch(sa).RunToEnd(), hb = new HintSearch(sb).RunToEnd();
                Assert.That(hb.ToString(), Is.EqualTo(ha.ToString()), "step " + step);
                Assert.That((hb.Kind, hb.Column, hb.CrateId, hb.Confidence, hb.Explored), Is.EqualTo((ha.Kind, ha.Column, ha.CrateId, ha.Confidence, ha.Explored)));
                hints++;
                if (ha.Kind == HintKind.Tap)
                {
                    sa.Tap(ha.Column);
                    sb.Tap(ha.Column);
                }
                for (int f = 0; f < 20; f++)
                {
                    sa.Advance(Frame);
                    sb.Advance(Frame);
                }
            }
            Assert.That(hints, Is.GreaterThan(1));
        }

        [Test]
        public void TheShuffleLooksOnlyAtWhatIsSeen()
        {
            LevelDefinition a = Sample();
            LevelDefinition b = a.DeepCopy();
            (b.Picture.Cells[34], b.Picture.Cells[38]) = (b.Picture.Cells[38], b.Picture.Cells[34]);
            ShufflePlan pa = GameSession.For(a).PlanShuffle(), pb = GameSession.For(b).PlanShuffle();
            Assert.That((pb.Block, pb.Confidence, pb.Tried, pb.Explored), Is.EqualTo((pa.Block, pa.Confidence, pa.Tried, pa.Explored)));
            Assert.That(pb.Order, Is.EqualTo(pa.Order));
        }

        // ---- the grid model and the look ----

        [Test]
        public void TheFieldShowsHiddenCubesUntilRevealed()
        {
            LevelDefinition level = Sample();
            GameSession s = GameSession.For(level);
            var field = new CubeField(level.Picture);
            field.Sync(s.Game.Board);
            Assert.That((field.HiddenCount, field.StateOf(28), field.IsHidden(28), field.IsVisible(28), field.ColorOf(28)),
                Is.EqualTo((8, CubeState.Hidden, true, true, level.Picture.Cells[28])));
            Assert.That(field.VisibleCount, Is.EqualTo(level.Picture.Cells.Count(c => c != Cells.Empty)));
            for (int f = 0; f < 20_000 && s.Game.Board.RevealedCount == 0; f++)
            {
                AutoPlayer.Act(s);
                s.Advance(Frame);
            }
            int first = s.Game.Board.RevealedAt(0);
            var changed = new List<int>();
            field.Sync(s.Game.Board, changed);
            Assert.That(field.IsHidden(first), Is.False);
            Assert.That(changed, Does.Contain(first));
            Assert.That(field.HiddenCount, Is.EqualTo(s.Game.Board.HiddenCount));
        }

        [Test]
        public void TheRevealPopsOnceAndNotWithReducedMotion()
        {
            Assert.That(MysteryLook.RevealScale(0, false), Is.EqualTo(1));
            Assert.That(MysteryLook.RevealScale(0.5, false), Is.EqualTo(1 + MysteryLook.RevealPop).Within(1e-9));
            Assert.That(MysteryLook.RevealScale(1, false), Is.EqualTo(1));
            Assert.That(MysteryLook.RevealScale(0.5, true), Is.EqualTo(1));
            Assert.That(MysteryLook.RevealScale(double.NaN, false), Is.EqualTo(1));
            Assert.That(MysteryLook.RevealSeconds, Is.InRange(0.15, 0.5));
            Assert.That(Math.Abs(MysteryLook.Ink.Luminance - MysteryLook.Cube.Luminance), Is.GreaterThan(0.35));
            float[] t = ColorSymbols.QuestionMark();
            Assert.That(t.Length, Is.GreaterThan(0));
            Assert.That(t.Length % 6, Is.Zero);
            Assert.That(t.All(v => !float.IsNaN(v) && v >= -0.5f && v <= 0.5f), Is.True);
        }

        // ---- authoring ----

        [Test]
        public void TheDraftAuthorsMysteryCubes()
        {
            LevelDefinition level = Sample();
            LevelDraft draft = LevelDraft.FromDefinition(level);
            Assert.That((draft.HasMystery, draft.MysteryCubes.Count, draft.MysteryAt(0, 4), draft.MysteryAt(2, 1)),
                Is.EqualTo((true, 8, MysteryReveal.NeighborCollected, MysteryReveal.Exposed)));
            LevelDefinition back = draft.ToDefinition();
            Assert.That(back.SchemaVersion, Is.EqualTo(LevelDefinition.MechanicsSchemaVersion));
            Assert.That(back.Rules.Mechanics, Is.EqualTo(new[] { Mechanics.MysteryName }));
            Assert.That(back.Rules.Mystery.Cubes.Select(m => (m.Cell, m.Reveal)), Is.EqualTo(level.Rules.Mystery.Cubes.Select(m => (m.Cell, m.Reveal))), "round trip");
            Assert.That(back.Picture.Cells, Is.EqualTo(level.Picture.Cells));
            LevelReadResult reread = LevelDefinitionReader.Read(LevelDefinitionWriter.ToJson(back));
            Assert.That(reread.Ok, Is.True, string.Join("; ", reread.Errors));
            Assert.That(reread.Level.Rules.Mystery.Cubes.Length, Is.EqualTo(8));
            Assert.That(draft.Problems(), Is.Empty);

            // Changing a rule keeps the tray, drops the difficulty.
            Assert.That(draft.SetMystery(0, 4, MysteryReveal.NeighborCollected), Is.False, "no change");
            Assert.That(draft.SetMystery(0, 4, MysteryReveal.Exposed), Is.True);
            Assert.That((draft.IsGenerated, draft.Difficulty), Is.EqualTo((true, (DifficultyMetadata)null)));
            Assert.That(draft.SetMystery(0, 0, MysteryReveal.Exposed), Is.False, "an empty cell");
            Assert.That(draft.SetMystery(3, 3, MysteryReveal.Never), Is.False, "not an authoring rule");

            // Emptying a cell drops its mystery; with none left the level is classic again.
            Assert.That(draft.SetCell(0, 4, Cells.Empty), Is.True);
            Assert.That(draft.MysteryAt(0, 4), Is.EqualTo(MysteryReveal.None));
            foreach (MysteryCubeDefinition m in draft.MysteryCubes)
                Assert.That(draft.SetMystery(m.Cell % 7, m.Cell / 7, MysteryReveal.None), Is.True);
            LevelDefinition classic = draft.ToDefinition();
            Assert.That((draft.HasMystery, classic.SchemaVersion, classic.Rules), Is.EqualTo((false, LevelDefinition.CurrentSchemaVersion, (LevelRules)null)));
        }

        [Test]
        public void ADraftWithMysteryCubesIsCheckedAsItIsPlayed()
        {
            // Two neighbors waiting on each other: the board can never be cleared, whatever the tray.
            LevelDraft draft = LevelDraft.FromDefinition(Sample());
            for (int x = 0; x < 7; x++)
                if (draft.MysteryAt(x, 6) == MysteryReveal.None) draft.SetMystery(x, 6, MysteryReveal.NeighborCollected);
            Assert.That(draft.Problems().Any(p => p.Contains("mystery")), Is.True, string.Join("; ", draft.Problems()));
        }

        [Test]
        public void BakingAMysteryLevelMeasuresItByItsRules()
        {
            // The sample has no generation settings; the draft gives it its defaults, as the editor does.
            BakeResult baked = LevelDraft.FromDefinition(Sample()).Generate();
            Assert.That(baked.Level.Rules.Mystery.Cubes.Length, Is.EqualTo(8), "the rules stay");
            SolveResult greedy = GreedySolver.Solve(baked.Level);
            Assert.That(baked.Level.DifficultyMetadata.Greedy.Solved, Is.EqualTo(greedy.Solved));
            Assert.That(baked.Level.DifficultyMetadata.Greedy.Ticks, Is.EqualTo(greedy.Ticks));
            Assert.That(baked.Level.DifficultyMetadata.WinRate, Is.EqualTo(RandomPlayer.WinRate(baked.Level)));
        }
    }
}
