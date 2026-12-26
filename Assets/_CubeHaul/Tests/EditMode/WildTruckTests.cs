using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CubeHaul.Domain;
using CubeHaul.Gameplay;
using CubeHaul.Gameplay.Boosters;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Trucks;
using CubeHaul.Gameplay.Undo;
using CubeHaul.Gameplay.Wild;
using CubeHaul.Levels;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Task 34 acceptance (docs/WILD_TRUCK.md), engine-free: a Wild Truck takes any reachable unclaimed cube and stands in
    /// for exactly one truck of a crate of that color, chosen by a fixed rule, in one step; an emptied crate leaves; the
    /// truck drives the roads the rules allow and collects its cube like any other; for every color the trucks still to
    /// come always equal the cubes not yet claimed; refusals change nothing; undo and replays stay exact.
    /// </summary>
    public class WildTruckTests
    {
        const double Frame = 1.0 / 60;

        static LevelDefinition Read(string json)
        {
            LevelReadResult r = LevelDefinitionReader.Read(json);
            Assert.That(r.Ok, Is.True, string.Join("; ", r.Errors));
            return r.Level;
        }

        static LevelDefinition Level(string cells, int width, int height, string palette, string edges, int slots, string tray) => Read($@"{{
  ""schemaVersion"": 1, ""levelId"": ""wild-test"", ""themeId"": ""default"", ""name"": ""Wild test"",
  ""picture"": {{ ""width"": {width}, ""height"": {height}, ""palette"": [{palette}], ""cells"": [{cells}] }},
  ""edges"": ""{edges}"", ""slotCount"": {slots},
  ""tray"": {{ ""columns"": [ {tray} ] }}
}}");

        const string RedBlue = @"""#e8424f"", ""#3fb6f2""";

        /// <summary>Three red cubes in a row, open at the bottom; two slots; tray: [red x1] [red x1, red x1].</summary>
        static GameSession ThreeRed() => GameSession.For(Level("0, 0, 0", 3, 1, RedBlue, "bottom", 2,
            @"[ { ""id"": 0, ""color"": 0, ""count"": 1 } ], [ { ""id"": 1, ""color"": 0, ""count"": 1 }, { ""id"": 2, ""color"": 0, ""count"": 1 } ]"));

        /// <summary>A red and a blue cube side by side, open at the bottom; two slots; tray: [red x1] [blue x1].</summary>
        static GameSession RedAndBlue() => GameSession.For(Level("0, 1", 2, 1, RedBlue, "bottom", 2,
            @"[ { ""id"": 0, ""color"": 0, ""count"": 1 } ], [ { ""id"": 1, ""color"": 1, ""count"": 1 } ]"));

        /// <summary>1 x 2, open at the bottom only, one slot: a blue cube on a red one. Blue tapped first is stuck at once.</summary>
        static GameSession BlueOnRed() => GameSession.For(Level("1, 0", 1, 2, RedBlue, "bottom", 1,
            @"[ { ""id"": 0, ""color"": 1, ""count"": 1 } ], [ { ""id"": 1, ""color"": 0, ""count"": 1 } ]"));

        static LevelRepository repo;
        static LevelRepository Repo => repo ?? (repo = LevelRepository.LoadDirectory(ProjectPaths.Of("Assets/_CubeHaul/Levels/Content")).ThrowIfErrors());

        static void AdvanceUntil(GameSession s, Func<bool> done, string what, int maxFrames = 20_000)
        {
            for (int f = 0; f < maxFrames && !done(); f++) s.Advance(Frame);
            Assert.That(done(), Is.True, what);
        }

        static IEnumerable<TruckMotion> Trucks(GameSession s)
        {
            for (int lane = 0; lane < Gameplay.Roads.RoadLayout.LaneCount; lane++)
            {
                Queue<TruckMotion>.Enumerator e = s.Fleet.Queue(lane);
                while (e.MoveNext()) yield return e.Current;
            }
            foreach (TruckMotion t in s.Fleet.OnRoad) yield return t;
        }

        /// <summary>Trucks still to come of each color: every crate's count, in the tray and in the slots.</summary>
        static int[] TrucksToCome(GameState st, int colors)
        {
            var n = new int[colors];
            void Add(Crate crate) // every color of a mixed one (Task 45)
            {
                for (int color = 0; color < colors; color++) n[color] += crate.CountOf(color);
            }
            for (int k = 0; k < st.SlotCount; k++)
                if (st.SlotAt(k) is Crate c) Add(c);
            for (int col = 0; col < st.ColumnCount; col++)
                for (int r = 0; r < st.ColumnLength(col); r++) Add(st.CrateAt(col, r));
            return n;
        }

        /// <summary>Cubes of each color still on the board and not claimed by a truck.</summary>
        static int[] Unclaimed(Board b)
        {
            var n = new int[b.ColorCount];
            for (int i = 0; i < b.CellCount; i++)
            {
                if (b.Cell(i) >= 0 && !b.IsClaimed(i)) n[b.Cell(i)]++;
                if (b.UnderOf(i) >= 0) n[b.UnderOf(i)]++; // the one below a stacked cube (Task 46)
            }
            return n;
        }

        /// <summary>
        /// The invariant: for every color, the trucks still to come = its cubes not yet claimed; the claims are the trucks
        /// on their way, and no crate sits empty.
        /// </summary>
        static void AssertBooks(GameSession s, string where)
        {
            GameState st = s.Game.State;
            Board b = s.Game.Board;
            Assert.That(TrucksToCome(st, b.ColorCount), Is.EqualTo(Unclaimed(b)), $"{where}: trucks to come = unclaimed cubes, per color");
            Assert.That(Trucks(s).Count(t => !t.HasCargo), Is.EqualTo(b.Pending), $"{where}: a truck on its way for each claim");
            for (int k = 0; k < st.SlotCount; k++) Assert.That(st.SlotAt(k)?.Count ?? 1, Is.GreaterThan(0), $"{where}: slot {k} holds no empty crate");
            for (int col = 0; col < st.ColumnCount; col++)
                for (int r = 0; r < st.ColumnLength(col); r++) Assert.That(st.CrateAt(col, r).Count, Is.GreaterThan(0), $"{where}: tray {col}:{r}");
        }

        static string Fingerprint(GameSession s)
        {
            GameEngine g = s.Game;
            var b = new StringBuilder();
            var cells = new int[g.Board.CellCount];
            g.Board.CopyCells(cells);
            b.Append(g.Status).Append('|').Append(string.Join(",", cells)).Append('|');
            b.Append(string.Join(",", Enumerable.Range(0, g.Board.CellCount).Where(g.Board.IsClaimed))).Append('|');
            for (int k = 0; k < g.State.SlotCount; k++)
                b.Append(g.State.SlotAt(k) is Crate c ? $"{c.Id}:{c.Color}x{c.Count}" : "-").Append(',');
            b.Append('|');
            for (int c = 0; c < g.State.ColumnCount; c++)
            {
                for (int r = 0; r < g.State.ColumnLength(c); r++) b.Append(g.State.CrateAt(c, r).Id).Append(':').Append(g.State.CrateAt(c, r).Count).Append(' ');
                b.Append(';');
            }
            b.Append('|');
            for (int k = 0; k < SimConstants.MaxSlots; k++)
                b.Append(s.Scheduler.CooldownOf(k).ToString("R")).Append('/').Append(s.Scheduler.FlightOf(k).ToString("R")).Append(',');
            b.Append('|');
            foreach (TruckMotion t in Trucks(s))
                b.Append($"{t.Cell}:{t.Slot}:{t.Color}:{t.Wild}:{t.State}:{t.Step}:{t.X:R}:{t.Y:R}:{t.Angle:R}:{t.Wait:R}:{t.HasCargo};");
            b.Append('|').Append(s.Frames).Append('|').Append(s.WildTrucksSent);
            return b.ToString();
        }

        /// <summary>A reachable unclaimed cube, picked by <paramref name="rng"/> (or the lowest cell), or -1.</summary>
        static int SomeReachableCube(Board b, Random rng = null)
        {
            var all = new List<int>();
            for (int color = 0; color < b.ColorCount; color++) all.AddRange(b.ReachableCells(color));
            if (all.Count == 0) return -1;
            all.Sort();
            return rng == null ? all[0] : all[rng.Next(all.Count)];
        }

        // ---- The books, in every level ----

        [Test]
        public void EveryLevelStartsWithAsManyTrucksAsCubesOfEachColor()
        {
            Assert.That(Repo.Count, Is.GreaterThan(44));
            foreach (string id in Repo.LevelIds)
            {
                GameSession s = GameSession.For(Repo.Get(id));
                AssertBooks(s, id);
            }
        }

        // ---- Which crate gives its truck ----

        [Test]
        public void ATrayCrateGivesItsTruckFrontRowFirstLeftToRightAndLeavesWhenEmpty()
        {
            GameSession s = ThreeRed();
            var sources = new List<WildSource>();
            s.WildTruckSent += (t, src) => sources.Add(src);

            TruckMotion first = s.SendWildTruck(1);
            Assert.That(first, Is.Not.Null);
            Assert.That((sources[0].InSlot, sources[0].Column, sources[0].Row, sources[0].CrateId, sources[0].Emptied), Is.EqualTo((false, 0, 0, 0, true)));
            Assert.That(s.Game.State.ColumnLength(0), Is.Zero, "the emptied crate left its column");
            AssertBooks(s, "after the first");

            Assert.That(s.SendWildTruck(0), Is.Not.Null);
            Assert.That((sources[1].Column, sources[1].Row, sources[1].CrateId), Is.EqualTo((1, 0, 1)), "the next front crate");
            Assert.That(s.Game.State.Front(1).Id, Is.EqualTo(2), "the crate behind moved up");
            Assert.That(s.SendWildTruck(2), Is.Not.Null);
            Assert.That(s.Game.State.TrayCount(), Is.Zero);
            Assert.That((s.WildTrucksSent, s.Game.Board.Pending, s.Game.Board.Remaining), Is.EqualTo((3, 3, 3)));
            AssertBooks(s, "every cube claimed");
            AdvanceUntil(s, () => s.Game.Status == GameStatus.Won, "the three Wild Trucks clear the picture");
            AssertBooks(s, "won");
        }

        [Test]
        public void ADockedSlotCrateGoesBeforeTheTrayAndAFlyingOneOnlyLast()
        {
            GameSession s = ThreeRed();
            var sources = new List<WildSource>();
            s.WildTruckSent += (t, src) => sources.Add(src);

            Assert.That(s.Tap(1), Is.EqualTo(0), "crate 1 flies to slot 0; crate 2 moves up");
            Assert.That(s.SendWildTruck(0), Is.Not.Null);
            Assert.That((sources[0].InSlot, sources[0].CrateId), Is.EqualTo((false, 0)), "still flying: the tray first");
            // Land it with no tick (so it sends nothing itself).
            s.Scheduler.AdvanceFlights(10, null);
            Assert.That(s.SendWildTruck(1), Is.Not.Null);
            Assert.That((sources[1].InSlot, sources[1].Slot, sources[1].CrateId), Is.EqualTo((true, 0, 1)), "docked: before crate 2 in the tray");
            Assert.That(s.Game.State.Front(1).Id, Is.EqualTo(2), "the tray crate kept its truck");
            AssertBooks(s, "after");
        }

        [Test]
        public void ADockedSlotCrateGivesItsTruckAndItsSlotIsFreeWhenEmptied()
        {
            // Red's crate docks before any tick lets it send its own truck; the Wild Truck takes that truck.
            GameSession s = RedAndBlue();
            var order = new List<string>();
            s.TruckSent += t => order.Add("sent");
            s.WildTruckSent += (t, src) => order.Add($"wild:{src}");
            s.CrateEmptied += (k, c) => order.Add($"emptied:{k}:{c}");
            Assert.That(s.Tap(0), Is.EqualTo(0));
            // Land it without a tick sending its truck: move only the flights.
            var landed = new List<int>();
            s.Scheduler.AdvanceFlights(10, landed);
            Assert.That(landed, Is.EqualTo(new[] { 0 }));

            TruckMotion t1 = s.SendWildTruck(0);
            Assert.That(t1, Is.Not.Null);
            Assert.That(order, Is.EqualTo(new[] { "sent", "wild:slot 0 crate 0 (color 0, 0 left)", "emptied:0:0" }));
            Assert.That(s.Game.State.SlotAt(0), Is.Null, "the slot is free again");
            Assert.That(s.Game.State.HasFreeSlot(), Is.True);
            AssertBooks(s, "slot crate emptied");
        }

        [Test]
        public void ACrateEmptiedWhileFlyingNeverLands()
        {
            GameSession s = RedAndBlue();
            var landed = new List<int>();
            var emptied = new List<int>();
            s.CrateLanded += k => landed.Add(k);
            s.CrateEmptied += (k, c) => emptied.Add(k);
            Assert.That(s.Tap(0), Is.EqualTo(0));
            Assert.That(s.Scheduler.IsFlying(0), Is.True);
            // No red crate docked nor in the tray: the one flying gives its truck.
            TruckMotion t = s.SendWildTruck(0);
            Assert.That(t, Is.Not.Null);
            Assert.That((s.Scheduler.IsFlying(0), s.Game.State.SlotAt(0), emptied.Single()), Is.EqualTo((false, (Crate)null, 0)));
            for (int f = 0; f < 120; f++) s.Advance(Frame);
            Assert.That(landed, Is.Empty, "nothing lands in slot 0");
            AssertBooks(s, "after");
        }

        // ---- The truck ----

        [Test]
        public void TheWildTruckTakesTheRoadARuleTruckWouldAndCollectsItsCubeOnce()
        {
            GameSession s = GameSession.For(Repo.Get("fish"));
            int cell = SomeReachableCube(s.Game.Board, new Random(3));
            int color = s.Game.Board.Cell(cell);
            Gameplay.Roads.TruckRoute plan = s.Roads.PlanTruck(cell);
            var collected = new List<int>();
            s.CubeCollected += t => collected.Add(t.Cell);

            TruckMotion t = s.SendWildTruck(cell);
            Assert.That((t.Wild, t.Slot, t.Color, t.Cell), Is.EqualTo((true, -1, color, cell)));
            Assert.That((t.Route.Lane, t.Route.Out.Count), Is.EqualTo((plan.Lane, plan.Out.Count)), "the planned way in");
            Assert.That(s.Game.Board.IsClaimed(cell), Is.True);
            Assert.That(s.SendWildTruck(cell), Is.Null, "no second truck for it");
            AdvanceUntil(s, () => collected.Contains(cell), "it collects its cube");
            Assert.That(s.Game.Board.Cell(cell), Is.EqualTo(Cells.Empty));
            AdvanceUntil(s, () => !Trucks(s).Contains(t), "and drives home");
            Assert.That(collected.Count(c => c == cell), Is.EqualTo(1));
            AssertBooks(s, "after");
        }

        // ---- Refusals change nothing ----

        [Test]
        public void ARefusedWildTruckChangesNothing()
        {
            GameSession s = BlueOnRed();
            string before = Fingerprint(s);
            Assert.That(s.WildBlockerFor(-1), Is.EqualTo(WildBlock.NoCube));
            Assert.That(s.WildBlockerFor(2), Is.EqualTo(WildBlock.NoCube));
            Assert.That(s.WildBlockerFor(0), Is.EqualTo(WildBlock.Unreachable), "blue sits behind red");
            Assert.That((s.SendWildTruck(0), s.SendWildTruck(-1), s.SendWildTruck(2)), Is.EqualTo(((TruckMotion)null, (TruckMotion)null, (TruckMotion)null)));
            Assert.That(Fingerprint(s), Is.EqualTo(before));

            // Red claimed by its own truck: no Wild Truck for it.
            Assert.That(s.Tap(1), Is.EqualTo(0));
            AdvanceUntil(s, () => s.Game.Board.Pending == 1, "red's truck is sent");
            Assert.That(s.WildBlockerFor(1), Is.EqualTo(WildBlock.Claimed));
            before = Fingerprint(s);
            Assert.That(s.SendWildTruck(1), Is.Null);
            Assert.That(Fingerprint(s), Is.EqualTo(before));

            AdvanceUntil(s, () => s.Game.Board.Cell(1) == Cells.Empty, "red collected");
            Assert.That(s.WildBlockerFor(1), Is.EqualTo(WildBlock.NoCube), "an empty cell");
            Assert.That(s.WildBlockerFor(0), Is.EqualTo(WildBlock.None), "blue is open now, its crate in the tray");
        }

        [Test]
        public void NoWildTruckWhenStuckOrWon()
        {
            GameSession stuck = BlueOnRed();
            Assert.That(stuck.Tap(0), Is.EqualTo(0));
            Assert.That(stuck.Game.Status, Is.EqualTo(GameStatus.Stuck));
            string before = Fingerprint(stuck);
            Assert.That(stuck.WildBlockerFor(1), Is.EqualTo(WildBlock.Stuck), "red is reachable, but a stuck game stays stuck");
            Assert.That(stuck.SendWildTruck(1), Is.Null);
            Assert.That(Fingerprint(stuck), Is.EqualTo(before));
            Assert.That(stuck.AddSlot(), Is.True, "the stuck panel's way out is unchanged");

            GameSession won = ThreeRed();
            for (int k = 0; k < 3; k++) won.SendWildTruck(SomeReachableCube(won.Game.Board));
            AdvanceUntil(won, () => won.Game.Status == GameStatus.Won, "won");
            Assert.That(won.WildBlockerFor(0), Is.EqualTo(WildBlock.Won));
        }

        [Test]
        public void WithoutAnyTruckLeftOfThatColorItIsRefused()
        {
            // Not a level the validator lets through: a cube with no crate for it, built on the engine directly.
            var game = new GameEngine(new Board(1, 1, new[] { 0 }, 1), new List<IReadOnlyList<CrateSpec>>(), 1);
            var s = new GameSession(game);
            Assert.That(s.WildBlockerFor(0), Is.EqualTo(WildBlock.NoTruckLeft));
            Assert.That(s.SendWildTruck(0), Is.Null);
            Assert.That((s.Game.Board.Pending, s.WildTrucksSent), Is.EqualTo((0, 0)));
            Assert.That(game.WildDispatch(0, null, out _, out _), Is.False, "the engine refuses as well");
        }

        // ---- Whole games, rule trucks and Wild Trucks together ----

        [TestCase("strawberry", 1)]
        [TestCase("ringed-planet", 2)]
        [TestCase("cat", 3)]
        [TestCase("watermelon", 4)]
        [TestCase("fish", 5)]
        public void AGameWithWildTrucksBalancesItsBooksAndIsWon(string levelId, int seed)
        {
            GameSession s = GameSession.For(Repo.Get(levelId));
            int cubes = s.Game.Board.Remaining;
            var rng = new Random(seed);
            var collected = new HashSet<int>();
            int sent = 0, wild = 0;
            s.TruckSent += t =>
            {
                sent++;
                if (t.Wild) wild++;
            };
            s.CubeCollected += t => Assert.That(collected.Add(t.Cell), Is.True, $"cell {t.Cell} collected twice");
            for (int f = 0; f < 400_000 && s.Game.Status == GameStatus.Playing; f++)
            {
                CarefulPlayer.Act(s);
                if (rng.NextDouble() < 0.02)
                {
                    int cell = SomeReachableCube(s.Game.Board, rng);
                    if (cell >= 0) Assert.That(s.SendWildTruck(cell), Is.Not.Null, $"frame {f}: cell {cell}");
                }
                s.Advance(Frame);
                if (f % 50 == 0) AssertBooks(s, $"{levelId} frame {f}");
            }
            AdvanceUntil(s, () => s.TrucksOut == 0, "every truck home");
            Assert.That(s.Game.Status, Is.EqualTo(GameStatus.Won), $"{levelId}: {wild} Wild Trucks");
            Assert.That(wild, Is.GreaterThan(0));
            Assert.That((sent, collected.Count, s.WildTrucksSent), Is.EqualTo((cubes, cubes, wild)), "one truck per cube, each collected once");
            AssertBooks(s, "the end");
        }

        // ---- Undo and replays ----

        [Test]
        public void AWildTruckAfterAMoveKeepsThatMoveFromBeingUndone()
        {
            GameSession s = GameSession.For(Repo.Get("fish"));
            var undo = new SessionUndo();
            int col = 0;
            while (!s.Game.State.CanTap(col)) col++;
            Assert.That(undo.Tap(s, col), Is.GreaterThanOrEqualTo(0));
            Assert.That(undo.CanUndo(s), Is.True);
            Assert.That(s.SendWildTruck(SomeReachableCube(s.Game.Board)), Is.Not.Null);
            Assert.That(undo.BlockerFor(s), Is.EqualTo(UndoBlock.WildTruckSince));
            Assert.That(UndoTexts.Get(UndoTexts.KeyOf(UndoBlock.WildTruckSince)), Does.Contain("Wild Truck"));

            // The next move can be undone again, and the Wild Truck stays sent in the game put back.
            for (int f = 0; f < 60; f++) s.Advance(Frame);
            col = 0;
            while (col < s.Game.State.ColumnCount && !s.Game.State.CanTap(col)) col++;
            Assume.That(col, Is.LessThan(s.Game.State.ColumnCount));
            Assert.That(undo.Tap(s, col), Is.GreaterThanOrEqualTo(0));
            GameSession back = undo.Undo(s);
            Assert.That(back, Is.Not.Null);
            Assert.That(back.WildTrucksSent, Is.EqualTo(1));
            AssertBooks(back, "put back");
        }

        [Test]
        public void ACopyKeepsTheWildTrucksAndTheSameInputGivesTheSameGame()
        {
            GameSession a = GameSession.For(Repo.Get("cat"));
            GameSession b = GameSession.For(Repo.Get("cat"));
            GameSession copy = null;
            for (int f = 0; f < 3000 && a.Game.Status == GameStatus.Playing; f++)
            {
                foreach (GameSession s in new[] { a, b, copy })
                {
                    if (s == null) continue;
                    CarefulPlayer.Act(s);
                    if (f % 97 == 13)
                    {
                        int cell = SomeReachableCube(s.Game.Board);
                        if (cell >= 0) s.SendWildTruck(cell);
                    }
                    s.Advance(Frame);
                }
                Assert.That(Fingerprint(b), Is.EqualTo(Fingerprint(a)), $"frame {f}");
                if (copy != null) Assert.That(Fingerprint(copy), Is.EqualTo(Fingerprint(a)), $"copy, frame {f}");
                if (f == 400)
                {
                    copy = a.Copy();
                    Assert.That(Fingerprint(copy), Is.EqualTo(Fingerprint(a)));
                    Assert.That(Trucks(copy).Count(t => t.Wild), Is.EqualTo(Trucks(a).Count(t => t.Wild)));
                }
            }
            Assert.That(a.WildTrucksSent, Is.GreaterThan(0));
        }

        // ---- The booster and its texts ----

        [Test]
        public void TheWildTruckIsABoosterKindWithAPerLevelLimitAndEveryReasonHasAText()
        {
            BoosterPolicy p = BoosterPolicy.Free().SetLimit(BoosterKind.WildTruck, 1);
            Assert.That((p.Spend(BoosterKind.WildTruck), p.Spend(BoosterKind.WildTruck), p.UsedOf(BoosterKind.WildTruck)), Is.EqualTo((true, false, 1)));
            p.NewLevel();
            Assert.That(p.CanUse(BoosterKind.WildTruck), Is.True);
            Assert.That(p.CanUse(BoosterKind.Hint) && p.CanUse(BoosterKind.Undo), Is.True, "the others are untouched");
            foreach (WildBlock block in Enum.GetValues(typeof(WildBlock)))
            {
                string key = WildTexts.KeyOf(block);
                Assert.That(WildTexts.Get(key), Is.Not.EqualTo(key).And.Not.Empty, block.ToString());
            }
            Assert.That(WildTexts.Keys.Count(), Is.EqualTo(20), "wild.block.hidden came with Task 42, wild.block.frozen with Task 43, wild.block.key_locked with Task 44, the challenge's two with Task 49");
        }
    }
}
