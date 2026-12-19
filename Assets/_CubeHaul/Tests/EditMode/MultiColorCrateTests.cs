using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CubeHaul.Domain;
using CubeHaul.Gameplay;
using CubeHaul.Gameplay.Grid;
using CubeHaul.Gameplay.Hints;
using CubeHaul.Gameplay.Hud;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Shuffle;
using CubeHaul.Gameplay.Trucks;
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
    /// Task 45 (docs/MECHANICS.md): multi-color crates. A crate holds a quota per color (3 red + 2 blue); each truck it
    /// sends hauls a reachable cube of the first of its colors, in its order, that has trucks left and a cube to go for,
    /// and only that color's quota goes down. The slot empties when every quota is spent. A Wild Truck takes one truck out
    /// of the quota of its cube's color only. Per color, the trucks left in the tray and the slots plus the cubes claimed
    /// always equal the cubes left; no cube is claimed twice; quotas are in the undo/restart snapshot; a classic crate
    /// answers the same API as a crate of one color. The sample level is valid, deterministic and solved without boosters.
    /// </summary>
    public class MultiColorCrateTests
    {
        const double Frame = 1.0 / 60;
        const string SamplePath = "LevelFormat/examples/mixed-cargo.level.json";

        static CrateSpec Multi(int id, params (int color, int count)[] quota) =>
            new CrateSpec(id, quota.Select(q => new ColorQuota(q.color, q.count)).ToArray());

        static GameEngine Game(Board board, int slots, params CrateSpec[][] columns) => new GameEngine(board, columns, slots);

        static (int, int)[] Quota(Crate c) => Enumerable.Range(0, c.ColorCount).Select(k => (c.ColorAt(k), c.CountAt(k))).ToArray();

        // Unity's NUnit (3.5) compares a tuple by ValueTuple.Equals: an array in it is compared by reference. Quotas go
        // into tuples as text ("0x2 1x1"), and arrays are asserted on their own.
        static string Text((int, int)[] quota) => string.Join(" ", quota.Select(q => q.Item1 + "x" + q.Item2));
        static string Text(Crate c) => Text(Quota(c));

        static LevelDefinition Sample()
        {
            LevelReadResult r = LevelDefinitionReader.Read(File.ReadAllText(ProjectPaths.Of(SamplePath)));
            Assert.That(r.Ok, Is.True, string.Join("; ", r.Errors));
            return r.Level;
        }

        /// <summary>Per color: cubes left = trucks of that color left in the tray and the slots + cubes claimed and not collected yet.</summary>
        static void AssertCapacity(GameEngine g, string when)
        {
            GameState s = g.State;
            Board b = g.Board;
            var trucks = new int[b.ColorCount];
            void Add(Crate crate)
            {
                int sum = 0;
                for (int k = 0; k < crate.ColorCount; k++)
                {
                    trucks[crate.ColorAt(k)] += crate.CountAt(k);
                    sum += crate.CountAt(k);
                }
                Assert.That(sum, Is.EqualTo(crate.Count), $"crate {crate.Id}: its quotas add up to its trucks {when}");
            }
            for (int c = 0; c < s.ColumnCount; c++)
                for (int r = 0; r < s.ColumnLength(c); r++)
                    Add(s.CrateAt(c, r));
            for (int k = 0; k < s.SlotCount; k++)
                if (s.SlotAt(k) is Crate crate) Add(crate);
            for (int i = 0; i < b.CellCount; i++)
                if (b.IsClaimed(i)) trucks[b.Cell(i)]++;
            for (int c = 0; c < b.ColorCount; c++)
                Assert.That(trucks[c], Is.EqualTo(b.RemainingOf(c)), $"color {c} {when}");
        }

        // ---- the crate ----

        [Test]
        public void AClassicCrateAnswersTheSameQuestionsAsACrateOfOneColor()
        {
            GameEngine g = Game(new Board(3, 1, new[] { 1, 1, 1 }, 2), 1, new[] { new CrateSpec(4, 1, 3) });
            Crate c = g.State.Front(0);
            Assert.That((c.IsMultiColor, c.ColorCount, c.ColorAt(0), c.CountAt(0), c.Color, c.Count), Is.EqualTo((false, 1, 1, 3, 1, 3)));
            Assert.That((c.CountOf(1), c.CountOf(0), c.Carries(1), c.Carries(0)), Is.EqualTo((3, 0, true, false)));
            Assert.Throws<ArgumentOutOfRangeException>(() => c.ColorAt(1));
            Assert.Throws<ArgumentOutOfRangeException>(() => c.CountAt(1));
            Assert.That(new CrateSpec(4, 1, 3).IsMultiColor, Is.False);
            g.Tap(0);
            var colors = new List<int>();
            while (g.Status == GameStatus.Playing) colors.AddRange(g.Step().Select(d => d.Color));
            Assert.That(g.Status, Is.EqualTo(GameStatus.Won));
            Assert.That(colors, Is.EqualTo(new[] { 1, 1, 1 }), "a classic crate plays as before");
            Assert.That((c.Count, c.CountAt(0), c.Carries(1)), Is.EqualTo((0, 0, false)));
        }

        [Test]
        public void AMultiColorCrateIsBuiltFromItsQuota()
        {
            CrateSpec spec = Multi(7, (2, 3), (0, 2));
            Assert.That((spec.IsMultiColor, spec.Color, spec.Count, spec.Quota.Count), Is.EqualTo((true, 2, 5, 2)));
            Crate c = Game(new Board(5, 1, new[] { 2, 2, 2, 0, 0 }, 3), 1, new[] { spec }).State.Front(0);
            Assert.That((c.IsMultiColor, c.ColorCount, c.Color, c.Count), Is.EqualTo((true, 2, 2, 5)));
            Assert.That(Quota(c), Is.EqualTo(new[] { (2, 3), (0, 2) }));
            Assert.That((c.CountOf(2), c.CountOf(0), c.CountOf(1), c.Carries(1)), Is.EqualTo((3, 2, 0, false)));
            Assert.That(c.ToString(), Is.EqualTo("crate 7: color 2 x 3 + color 0 x 2"));

            Assert.Throws<ArgumentNullException>(() => new CrateSpec(0, (IReadOnlyList<ColorQuota>)null));
            Assert.Throws<ArgumentException>(() => Multi(0, (1, 3)), "one color");
            Assert.Throws<ArgumentException>(() => Multi(0, (1, 3), (2, 0)), "a color with no truck");
            Assert.Throws<ArgumentException>(() => Multi(0, (1, 3), (2, -1)), "a negative quota");
            Assert.Throws<ArgumentException>(() => Multi(0, (1, 3), (2, 1), (1, 1)), "a color listed twice");
        }

        // ---- the engine ----

        [Test]
        public void WhenOneColorRunsOutTheCrateTurnsToTheNextAndTheSlotEmptiesAtTheEnd()
        {
            // One row, trucks from every side: two red cubes, two blue ones; one crate of 2 red + 2 blue.
            GameEngine g = Game(new Board(4, 1, new[] { 0, 0, 1, 1 }, 2), 1, new[] { Multi(0, (0, 2), (1, 2)) });
            Crate crate = g.State.Front(0);
            Assert.That(g.Tap(0), Is.EqualTo(0));
            var seen = new List<(int, string)>();
            while (g.Status == GameStatus.Playing)
            {
                List<Dispatch> step = g.Step();
                Assert.That(step.Count, Is.EqualTo(1), "one truck a tick from the one slot");
                AssertCapacity(g, "after a step");
                seen.Add((step[0].Color, Text(crate)));
            }
            Assert.That(seen, Is.EqualTo(new[]
            {
                (0, "0x1 1x2"),
                (0, "0x0 1x2"),
                (1, "0x0 1x1"),
                (1, "0x0 1x0"),
            }), "red first, then blue: only the color hauled goes down");
            Assert.That((g.Status, g.State.SlotAt(0), crate.Count), Is.EqualTo((GameStatus.Won, (Crate)null, 0)), "every quota spent: the slot is free");
        }

        [Test]
        public void AColorWithNothingReachableWaitsAndTheOtherGoesFirst()
        {
            // One column, trucks from the bottom: two red cubes stacked on a blue one. The crate lists red first.
            GameEngine g = Game(new Board(1, 3, new[] { 0, 0, 1 }, 2, OpenEdges.Bottom), 1, new[] { Multi(0, (0, 2), (1, 1)) });
            Crate crate = g.State.Front(0);
            g.Tap(0);
            Assert.That((g.State.CanEat(crate), g.State.SlotCanEat(0), g.State.SlotBlocked(0)), Is.EqualTo((true, true, false)));
            List<Dispatch> first = g.Tick();
            Assert.That(first.Select(d => (d.Cell, d.Color)), Is.EqualTo(new[] { (2, 1) }), "red is out of reach: blue goes first");
            Assert.That((Text(crate), crate.Color), Is.EqualTo(("0x2 1x0", 0)), "only blue went down; red leads now");
            AssertCapacity(g, "with the blue truck out");

            Assert.That(g.Tick(), Is.Empty, "nothing reachable for red, blue is spent: no truck, never a red cube for blue");
            Assert.That((g.State.CanEat(crate), g.State.OpensUpFor(crate), g.State.SlotBlocked(0), g.Status),
                Is.EqualTo((false, true, false, GameStatus.Playing)), "waiting, not blocked: the blue truck opens the way");

            g.Collect(2);
            Assert.That(g.Tick().Select(d => (d.Cell, d.Color)), Is.EqualTo(new[] { (1, 0) }));
            g.Collect(1);
            Assert.That(g.Tick().Select(d => (d.Cell, d.Color)), Is.EqualTo(new[] { (0, 0) }));
            Assert.That(g.State.SlotAt(0), Is.Null);
            g.Collect(0);
            Assert.That(g.Status, Is.EqualTo(GameStatus.Won));
        }

        [Test]
        public void ACrateWithNoColorToGoForIsBlocked()
        {
            // Trucks from the bottom; the crate's colors (red, teal) are both walled in behind a blue cube no slot hauls.
            var board = new Board(1, 3, new[] { 0, 2, 1 }, 3, OpenEdges.Bottom);
            GameEngine g = Game(board, 1, new[] { Multi(0, (0, 1), (2, 1)) }, new[] { new CrateSpec(1, 1, 1) });
            g.Tap(0);
            Assert.That((g.Tick().Count, g.State.SlotBlocked(0), g.State.TapTier(g.State.SlotAt(0))), Is.EqualTo((0, true, 0)));
            Assert.That(g.Status, Is.EqualTo(GameStatus.Stuck), "the only slot is blocked and no truck is out");
        }

        [Test]
        public void TwoSlotsNeverClaimTheSameCubeAndEveryTruckHaulsItsOwnColor()
        {
            // 4x2, trucks from every side, checkered red and blue; two crates of both colors in opposite orders.
            int[] cells = { 0, 1, 0, 1, 1, 0, 1, 0 };
            GameEngine g = Game(new Board(4, 2, cells, 2), 2,
                new[] { Multi(0, (0, 2), (1, 2)) }, new[] { Multi(1, (1, 2), (0, 2)) });
            Crate a = g.State.Front(0), b = g.State.Front(1);
            g.Tap(0);
            g.Tap(1);
            var claimed = new HashSet<int>();
            var hauled = new Dictionary<(int slot, int color), int>();
            int ticks = 0;
            while (g.Status == GameStatus.Playing && ticks++ < 20)
            {
                List<Dispatch> tick = g.Tick();
                Assert.That(tick.Select(d => d.Cell).Distinct().Count(), Is.EqualTo(tick.Count), "one tick, one truck a cube");
                foreach (Dispatch d in tick)
                {
                    Assert.That(claimed.Add(d.Cell), Is.True, $"cell {d.Cell} claimed once");
                    Assert.That(d.Color, Is.EqualTo(cells[d.Cell]), "a truck hauls a cube of the color it came out of");
                    hauled[(d.Slot, d.Color)] = hauled.TryGetValue((d.Slot, d.Color), out int n) ? n + 1 : 1;
                }
                AssertCapacity(g, "after tick " + ticks);
                foreach (Dispatch d in tick) g.Collect(d.Cell);
            }
            Assert.That((g.Status, claimed.Count, a.Count, b.Count), Is.EqualTo((GameStatus.Won, 8, 0, 0)));
            Assert.That(hauled, Is.EquivalentTo(new Dictionary<(int, int), int> { [(0, 0)] = 2, [(0, 1)] = 2, [(1, 1)] = 2, [(1, 0)] = 2 }),
                "each crate carried exactly its quota of each color");
        }

        [Test]
        public void TheWildTruckTakesFromTheQuotaOfItsCubesColorOnly()
        {
            // Red, blue, blue; a classic blue crate docked, a crate of 1 red + 1 blue still in the tray.
            GameEngine g = Game(new Board(3, 1, new[] { 0, 1, 1 }, 2), 1,
                new[] { Multi(0, (0, 1), (1, 1)) }, new[] { new CrateSpec(1, 1, 1) });
            Crate multi = g.State.Front(0);
            g.Tap(1);

            Assert.That(g.WildDispatch(1, null, out Dispatch d, out WildSource src), Is.True);
            Assert.That((src.InSlot, src.Slot, src.CrateId, src.Color, src.Emptied, d.Color), Is.EqualTo((true, 0, 1, 1, true, 1)), "a docked crate of the color first");
            Assert.That(Quota(multi), Is.EqualTo(new[] { (0, 1), (1, 1) }), "the multi-color crate untouched");

            Assert.That(g.WildDispatch(2, null, out d, out src), Is.True);
            Assert.That((src.InSlot, src.Column, src.Row, src.CrateId, src.Color, src.CountLeft, src.Emptied),
                Is.EqualTo((false, 0, 0, 0, 1, 1, false)), "then the tray: blue out of its blue quota");
            Assert.That((Text(multi), multi.Color), Is.EqualTo(("0x1 1x0", 0)));
            AssertCapacity(g, "after two Wild Trucks");
            Assert.That(g.FindWildSource(1, null, out _, out _, out _, out _), Is.False, "its red trucks never haul blue");

            Assert.That(g.WildDispatch(0, null, out d, out src), Is.True);
            Assert.That((src.InSlot, src.CrateId, src.Color, src.CountLeft, src.Emptied), Is.EqualTo((false, 0, 0, 0, true)));
            Assert.That(g.State.ColumnLength(0), Is.EqualTo(0), "every quota spent: the crate leaves the tray");
            foreach (int cell in new[] { 0, 1, 2 }) g.Collect(cell);
            Assert.That(g.Status, Is.EqualTo(GameStatus.Won));
        }

        [Test]
        public void ACopyHasItsOwnQuotas()
        {
            GameEngine g = Game(new Board(4, 1, new[] { 0, 0, 1, 1 }, 2), 1, new[] { Multi(0, (0, 2), (1, 2)) });
            g.Tap(0);
            g.Step();
            GameEngine copy = g.Copy();
            while (copy.Status == GameStatus.Playing) copy.Step();
            Assert.That((copy.Status, g.Status), Is.EqualTo((GameStatus.Won, GameStatus.Playing)));
            Assert.That(Quota(g.State.SlotAt(0)), Is.EqualTo(new[] { (0, 1), (1, 2) }), "playing the copy spent none of the game's trucks");
            Assert.That(Quota(g.CopyAsSeen().State.SlotAt(0)), Is.EqualTo(new[] { (0, 1), (1, 2) }), "quotas are seen: the player's copy has them");
        }

        [Test]
        public void TheTapTierLooksAtEveryColor()
        {
            GameEngine g = Game(new Board(3, 1, new[] { 0, 1, 1 }, 2), 1, new[] { Multi(0, (0, 1), (1, 2)) }, new[] { Multi(1, (0, 2), (1, 1)) });
            GameState s = g.State;
            Assert.That(s.TapTier(s.Front(0)), Is.EqualTo(3), "a cube reachable for every truck");
            Assert.That(s.TapTier(s.Front(1)), Is.EqualTo(2), "one red cube for two red trucks");
            Assert.That((s.ReachFor(s.Front(0)), s.DockedLike(s.Front(0)), s.StillToSend(0)), Is.EqualTo((3, 0, 0)));
            g.Tap(0);
            Assert.That((s.DockedLike(s.Front(1)), s.StillToSend(1), s.StillToSend(0)), Is.EqualTo((1, 2, 1)));
        }

        // ---- the level and the session ----

        [Test]
        public void TheSampleIsValidDeterministicAndSolvedWithoutBoosters()
        {
            LevelDefinition level = Sample();
            LevelReadResult read = LevelDefinitionReader.Read(File.ReadAllText(ProjectPaths.Of(SamplePath)));
            Assert.That(read.Warnings, Is.Empty);
            Assert.That((level.SchemaVersion, level.Generation), Is.EqualTo((2, (GenerationSettings)null)));
            Assert.That(level.Rules.Mechanics, Is.EqualTo(new[] { Mechanics.MultiColorName }));
            BlockDefinition[] blocks = level.Tray.Columns.SelectMany(c => c).ToArray();
            Assert.That(blocks.Count(b => b.IsMultiColor), Is.EqualTo(3));
            for (int c = 0; c < level.Picture.Palette.Length; c++)
                Assert.That(level.Tray.TrucksOf(c), Is.EqualTo(level.Picture.Cells.Count(x => x == c)), $"color {c}: a truck a cube");
            Assert.That(MechanicCheck.Analyze(level).AllClear, Is.True);

            SolveCheck check = GreedySolver.Check(level);
            Assert.That(check.Verdict, Is.EqualTo(SolveVerdict.Solved), "the greedy player, no boosters");
            Assert.That((check.Result.Ticks, check.Result.Taps), Is.EqualTo((level.DifficultyMetadata.Greedy.Ticks, level.DifficultyMetadata.Greedy.Taps)));
            Assert.That(RandomPlayer.WinRate(level), Is.EqualTo(level.DifficultyMetadata.WinRate));

            // Played as a game: every truck hauls a cube of the color it came out of, and each crate exactly its quotas.
            GameSession s = GameSession.For(level);
            int[] cells = level.Picture.Cells.ToArray();
            var docked = new Crate[SimConstants.MaxSlots];
            var hauled = new Dictionary<(int crate, int color), int>();
            var claimed = new HashSet<int>();
            int emptied = 0;
            s.CrateEmptied += (slot, color) => emptied++;
            s.TruckSent += t =>
            {
                Assert.That(claimed.Add(t.Cell), Is.True, $"cell {t.Cell} claimed once");
                Assert.That(t.Color, Is.EqualTo(cells[t.Cell]), "the truck's color is its cube's");
                Crate from = docked[t.Slot];
                Assert.That(from, Is.Not.Null);
                var key = (from.Id, t.Color);
                hauled[key] = hauled.TryGetValue(key, out int n) ? n + 1 : 1;
            };
            for (int f = 0; f < 50_000 && !s.IsOver; f++)
            {
                AutoPlayer.Act(s);
                for (int k = 0; k < s.Game.State.SlotCount; k++) docked[k] = s.Game.State.SlotAt(k);
                s.Advance(Frame);
                if (f % 20 == 0) AssertCapacity(s.Game, "at frame " + f);
            }
            Assert.That(s.Game.Status, Is.EqualTo(GameStatus.Won));
            Assert.That(s.SlotBoostUsed || s.WildTrucksSent > 0 || s.ShufflesDone > 0, Is.False, "no boosters");
            Assert.That(emptied, Is.EqualTo(blocks.Length), "every crate emptied its slot once");
            var expected = new Dictionary<(int, int), int>();
            foreach (BlockDefinition b in blocks)
                foreach ((int color, int count) in b.IsMultiColor ? b.Quota.Select(q => (q.Color, q.Count)) : new[] { (b.Color, b.Count) })
                    expected[(b.Id, color)] = count;
            Assert.That(hauled, Is.EquivalentTo(expected), "each crate hauled exactly its quotas, never a color it does not carry");
        }

        [Test]
        public void ItPlaysTheSameAtThreeTimesSpeedAndEveryRunAlike()
        {
            List<(int, int)> Run(int speed)
            {
                GameSession s = GameSession.For(Sample());
                s.SetSpeed(speed);
                var sent = new List<(int, int)>();
                s.TruckSent += t => sent.Add((t.Cell, t.Color));
                Assert.That(AutoPlayer.Play(s, Frame), Is.EqualTo(AutoPlayOutcome.Won), "at " + speed + "x");
                return sent;
            }
            List<(int, int)> once = Run(1), again = Run(1), fast = Run(3), fastAgain = Run(3);
            Assert.That(again, Is.EqualTo(once), "deterministic at 1x");
            Assert.That(fastAgain, Is.EqualTo(fast), "deterministic at 3x");
            // The player taps on frames, so at 3x it may tap at other moments of the game: the cubes are the same, and
            // each crate still hauls its own quotas (checked in the sample's test above).
            Assert.That(fast.OrderBy(x => x), Is.EqualTo(once.OrderBy(x => x)), "every cube hauled once, by a truck of its color, at either speed");
        }

        static Crate DockedMultiHalfSpent(GameSession s)
        {
            for (int k = 0; k < s.Game.State.SlotCount; k++)
                if (s.Game.State.SlotAt(k) is Crate c && c.IsMultiColor && Enumerable.Range(0, c.ColorCount).Any(j => c.CountAt(j) == 0)) return c;
            return null;
        }

        [Test]
        public void UndoAndRestartBringTheQuotasBack()
        {
            GameSession s = GameSession.For(Sample());
            SessionCheckpoint start = SessionCheckpoint.Of(s);
            Crate half = null;
            for (int f = 0; f < 20_000 && (half = DockedMultiHalfSpent(s)) == null; f++)
            {
                AutoPlayer.Act(s);
                s.Advance(Frame);
            }
            Assert.That(half, Is.Not.Null, "a docked multi-color crate with one color spent");
            (int, int)[] quota = Quota(half);
            SessionCheckpoint mid = SessionCheckpoint.Of(s);

            GameSession resumed = mid.Restore();
            Crate back = Enumerable.Range(0, resumed.Game.State.SlotCount).Select(resumed.Game.State.SlotAt).First(c => c != null && c.Id == half.Id);
            Assert.That((Text(back), back.Count, back.Color), Is.EqualTo((Text(quota), half.Count, half.Color)), "the quotas as they were");
            Assert.That(back, Is.Not.SameAs(half));
            Assert.That(AutoPlayer.Play(resumed, Frame), Is.EqualTo(AutoPlayOutcome.Won));
            Assert.That(Quota(half), Is.EqualTo(quota), "playing the restored game spends none of the original's trucks");

            GameSession fresh = start.Restore(), restart = GameSession.For(Sample());
            for (int c = 0; c < fresh.Game.State.ColumnCount; c++)
                for (int r = 0; r < fresh.Game.State.ColumnLength(c); r++)
                    Assert.That(Quota(fresh.Game.State.CrateAt(c, r)), Is.EqualTo(Quota(restart.Game.State.CrateAt(c, r))), $"crate {c},{r} full again");
            Assert.That(AutoPlayer.Play(fresh, Frame), Is.EqualTo(AutoPlayOutcome.Won));
        }

        static Dictionary<int, (int, int)[]> Quotas(GameState s)
        {
            var all = new Dictionary<int, (int, int)[]>();
            for (int c = 0; c < s.ColumnCount; c++)
                for (int r = 0; r < s.ColumnLength(c); r++)
                    all[s.CrateAt(c, r).Id] = Quota(s.CrateAt(c, r));
            for (int k = 0; k < s.SlotCount; k++)
                if (s.SlotAt(k) is Crate crate) all[crate.Id] = Quota(crate);
            return all;
        }

        [Test]
        public void AWildTruckInTheSampleTakesOneTruckOfItsCubesColor()
        {
            // Played until a Wild Truck would come out of a multi-color crate (one landed or in the tray): then one is sent.
            GameSession s = GameSession.For(Sample());
            int cell = -1;
            for (int f = 0; f < 20_000 && cell < 0 && !s.IsOver; f++)
            {
                AutoPlayer.Act(s);
                s.Advance(Frame);
                Board b = s.Game.Board;
                for (int i = 0; i < b.CellCount && cell < 0; i++)
                {
                    if (s.WildBlockerFor(i) != WildBlock.None) continue;
                    s.Game.FindWildSource(b.Cell(i), null, out bool inSlot, out int slot, out int col, out int row);
                    Crate from = inSlot ? s.Game.State.SlotAt(slot) : s.Game.State.CrateAt(col, row);
                    if (from.IsMultiColor && (!inSlot || !s.Scheduler.IsFlying(slot))) cell = i;
                }
            }
            Assert.That(cell, Is.GreaterThanOrEqualTo(0), "a Wild Truck out of a multi-color crate");
            int color = s.Game.Board.Cell(cell);
            Dictionary<int, (int, int)[]> before = Quotas(s.Game.State);
            WildSource source = default;
            s.WildTruckSent += (t, src) => source = src;
            TruckMotion truck = s.SendWildTruck(cell);
            Assert.That(truck, Is.Not.Null);
            Assert.That((truck.Color, source.Color), Is.EqualTo((color, color)), "the hauled color is the cube's");
            Dictionary<int, (int, int)[]> after = Quotas(s.Game.State);
            (int, int)[] expected = before[source.CrateId].Select(q => q.Item1 == color ? (q.Item1, q.Item2 - 1) : q).ToArray();
            Assert.That(expected.Sum(q => q.Item2), Is.EqualTo(source.CountLeft));
            if (source.Emptied) Assert.That(after.ContainsKey(source.CrateId), Is.False, "every quota spent: the crate is gone");
            else Assert.That(after[source.CrateId], Is.EqualTo(expected), "one truck out of that color's quota only");
            foreach (KeyValuePair<int, (int, int)[]> kv in after)
                if (kv.Key != source.CrateId) Assert.That(kv.Value, Is.EqualTo(before[kv.Key]), $"crate {kv.Key} untouched");
            AssertCapacity(s.Game, "after the Wild Truck");
            Assert.That(AutoPlayer.Play(s, Frame), Is.EqualTo(AutoPlayOutcome.Won));
        }

        [Test]
        public void TheHintAndTheShuffleKnowMultiColorCrates()
        {
            GameSession s = GameSession.For(Sample());
            Assert.That(HintSearch.For(s).Kind, Is.EqualTo(HintKind.Tap));
            var before = new List<(int, string)>();
            for (int c = 0; c < s.Game.State.ColumnCount; c++)
                for (int r = 0; r < s.Game.State.ColumnLength(c); r++)
                    before.Add((s.Game.State.CrateAt(c, r).Id, Text(s.Game.State.CrateAt(c, r))));
            ShufflePlan plan = s.Shuffle();
            var after = new List<(int, string)>();
            for (int c = 0; c < s.Game.State.ColumnCount; c++)
                for (int r = 0; r < s.Game.State.ColumnLength(c); r++)
                    after.Add((s.Game.State.CrateAt(c, r).Id, Text(s.Game.State.CrateAt(c, r))));
            Assert.That(after.OrderBy(x => x.Item1), Is.EqualTo(before.OrderBy(x => x.Item1)), "a shuffle moves crates, never their quotas: " + plan);
            AssertCapacity(s.Game, "after a shuffle");
            Assert.That(AutoPlayer.Play(s, Frame), Is.EqualTo(AutoPlayOutcome.Won));
        }

        [Test]
        public void TheClassicTutorialHasNoMultiColorCrate()
        {
            GameSession s = GameSession.For(TutorialScript.Default.Level);
            for (int c = 0; c < s.Game.State.ColumnCount; c++)
                for (int r = 0; r < s.Game.State.ColumnLength(c); r++)
                    Assert.That((s.Game.State.CrateAt(c, r).IsMultiColor, s.Game.State.CrateAt(c, r).ColorCount), Is.EqualTo((false, 1)));
            Assert.That(TutorialScript.Default.Level.Tray.HasMultiColor, Is.False);
            Assert.That(AutoPlayer.Play(s, Frame), Is.EqualTo(AutoPlayOutcome.Won));
        }

        // ---- the level format ----

        [Test]
        public void TheWriterRoundTripsQuotasAndACopySharesNothing()
        {
            string text = File.ReadAllText(ProjectPaths.Of(SamplePath));
            LevelDefinition level = Sample();
            Assert.That(LevelDefinitionWriter.ToJson(level), Is.EqualTo(text.Replace("\r\n", "\n")), "the sample is written as the writer writes");
            BlockDefinition nine = level.Tray.Columns[1][2];
            Assert.That((nine.Id, nine.IsMultiColor, nine.Color, nine.Count, nine.TrucksOf(2), nine.TrucksOf(1), nine.TrucksOf(0)), Is.EqualTo((9, true, 2, 11, 6, 5, 0)));
            Assert.That((level.Tray.HasMultiColor, level.Tray.TrucksOf(2)), Is.EqualTo((true, 8)));
            LevelDefinition copy = level.DeepCopy();
            copy.Tray.Columns[1][2].Quota[0] = new ColorQuota(2, 1);
            Assert.That(level.Tray.Columns[1][2].Quota[0].Count, Is.EqualTo(6), "a deep copy shares nothing");
            Assert.That(level.Tray.Columns[0][0].IsMultiColor, Is.False);
        }

        [Test]
        public void AQuotaCountsTowardItsColorsTotal()
        {
            string text = File.ReadAllText(ProjectPaths.Of(SamplePath)).Replace("{ \"color\": 2, \"count\": 6 }", "{ \"color\": 2, \"count\": 5 }");
            LevelReadResult r = LevelDefinitionReader.Read(text);
            Assert.That(r.Errors.Select(e => (e.Code, e.Path)), Is.EqualTo(new[] { (IssueCodes.TrayTotalMismatch, "/picture/palette/2") }), r.Describe());
        }

        [Test]
        public void MultiColorCratesNeedTheMechanicTurnedOnAndAreNotCombinedYet()
        {
            Assert.That(Mechanics.CanCombine(Mechanics.MultiColorName, Mechanics.KeysName), Is.False);
            Assert.That(Mechanics.CanCombine(Mechanics.IceName, Mechanics.MultiColorName), Is.False);
            string text = File.ReadAllText(ProjectPaths.Of(SamplePath)).Replace("\"mechanics\": [\"multiColor\"]", "\"mechanics\": [\"ice\"],\n    \"ice\": { \"cubes\": [ { \"cell\": 8, \"layers\": 1 } ] }");
            LevelReadResult r = LevelDefinitionReader.Read(text);
            Assert.That(r.Errors.Select(e => e.Code).Distinct(), Is.EqualTo(new[] { IssueCodes.MechanicNotEnabled }), r.Describe());
            Assert.That(r.Errors.Select(e => e.Path), Is.EqualTo(new[] { "/tray/columns/1/2/colors", "/tray/columns/2/0/colors", "/tray/columns/2/1/colors" }));
        }

        [Test]
        public void TheGeneratorRefusesAndTheDraftKeepsTheTray()
        {
            Assert.Throws<NotSupportedException>(() => LevelBaker.Bake(Sample()));
            LevelDraft draft = LevelDraft.FromDefinition(Sample());
            Assert.That((draft.HasMultiColor, draft.HasMechanics, draft.HasKeys, draft.HasIce, draft.HasMystery), Is.EqualTo((true, true, false, false, false)));
            LevelDefinition back = draft.ToDefinition();
            Assert.That(back.SchemaVersion, Is.EqualTo(LevelDefinition.MechanicsSchemaVersion));
            Assert.That(back.Rules.Mechanics, Is.EqualTo(new[] { Mechanics.MultiColorName }));
            Assert.That(back.Tray.Columns[1][2].Quota.Select(q => (q.Color, q.Count)), Is.EqualTo(new[] { (2, 6), (1, 5) }));
            Assert.That(draft.Problems(), Is.Empty, string.Join("; ", draft.Problems()));
            Assert.Throws<NotSupportedException>(() => draft.Generate(), "generating again would replace the hand-written tray");
            Assert.That(draft.Tray.HasMultiColor, Is.True, "the tray is kept");
        }

        // ---- the look ----

        [Test]
        public void CompartmentsSitSideBySideOnTheFaceAboveTheBar()
        {
            for (int n = 1; n <= 4; n++)
            {
                float lastRight = 0;
                for (int k = 0; k < n; k++)
                {
                    (float x, float y, float w, float h) = MultiColorLook.Compartment(k, n);
                    Assert.That(x >= 0 && x + w <= 1 && y >= 0 && y + h <= 1 && w > 0 && h > 0, Is.True, $"{k}/{n} on the face");
                    Assert.That(x, Is.GreaterThanOrEqualTo(lastRight), $"{k}/{n} after the one before");
                    lastRight = x + w;
                    Assert.That(y, Is.GreaterThan(0.25f), "above the slot's progress bar");
                }
                Assert.That(MultiColorLook.Compartment(n - 1, n).x + MultiColorLook.Compartment(n - 1, n).width, Is.EqualTo(1 - MultiColorLook.Pad).Within(1e-5));
            }
            Assert.Throws<ArgumentOutOfRangeException>(() => MultiColorLook.Compartment(2, 2));
            Assert.Throws<ArgumentOutOfRangeException>(() => MultiColorLook.Compartment(0, 0));
            Assert.That(MultiColorLook.LabelSize(2, 100, 60, 30), Is.LessThanOrEqualTo(30 * 0.8f));
            Assert.That(MultiColorLook.LabelSize(4, 100, 60, 30), Is.LessThan(MultiColorLook.LabelSize(2, 100, 60, 30)));

            PaletteColor body = MultiColorLook.Body;
            Assert.That(Math.Max(body.R, Math.Max(body.G, body.B)) - Math.Min(body.R, Math.Min(body.G, body.B)), Is.LessThan(30), "a neutral gray");
            foreach (string hex in Sample().Picture.Palette)
            {
                PaletteColor c = PaletteColor.Parse(hex);
                Assert.That(Math.Abs(c.R - body.R) + Math.Abs(c.G - body.G) + Math.Abs(c.B - body.B), Is.GreaterThan(60), $"{hex}: not mistaken for the body");
            }

            GameEngine g = Game(new Board(1, 3, new[] { 0, 0, 1 }, 2, OpenEdges.Bottom), 1, new[] { Multi(0, (0, 2), (1, 1)) });
            Crate crate = g.State.Front(0);
            Assert.That((MultiColorLook.AlphaOf(crate, 0), MultiColorLook.AlphaOf(crate, 1)), Is.EqualTo((1f, 1f)));
            g.Tap(0);
            g.Tick();
            Assert.That((MultiColorLook.AlphaOf(crate, 0), MultiColorLook.AlphaOf(crate, 1)), Is.EqualTo((1f, MultiColorLook.SpentAlpha)), "a spent color fades in place");
        }

        [Test]
        public void TheHudLooksCarryTheCrate()
        {
            GameSession s = GameSession.For(Sample());
            var hud = new HudModel(s);
            TrayCrateLook front = hud.TrayCrate(2, 0);
            Assert.That(front.Crate, Is.Not.Null);
            Assert.That((front.Visible, front.Crate.Id, front.Crate.IsMultiColor, front.Count), Is.EqualTo((true, 2, true, 4)));
            Assert.That(hud.TrayCrate(0, 0).Crate.IsMultiColor, Is.False);
            s.Tap(2);
            for (int f = 0; f < 120; f++)
            {
                s.Advance(Frame);
                hud.Advance(Frame);
            }
            SlotLook slot = hud.Slot(0);
            Assert.That(slot.Crate, Is.Not.Null);
            Assert.That((slot.Shows, slot.Crate.Id), Is.EqualTo((SlotShows.Crate, 2)));
            Assert.That(slot.Count, Is.EqualTo(slot.Crate.Count));
        }
    }
}
