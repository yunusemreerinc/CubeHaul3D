using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Hints;
using CubeHaul.Gameplay.Hud;
using CubeHaul.Gameplay.Roads;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Trucks;
using CubeHaul.Gameplay.Undo;
using CubeHaul.Gameplay.Wild;
using CubeHaul.Levels;
using CubeHaul.Levels.Editing;
using CubeHaul.Levels.Generation;
using CubeHaul.Levels.Images;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Task 48 (docs/MECHANICS.md §8): big trucks. A truck hauls up to the level's cargo capacity cubes of its color in one
    /// trip: it claims one cube, keeps capacity − 1 units of its crate, and after each collection claims the next cube it can
    /// reach now (never one still shut in), or gives the units back and drives home part-loaded. A crate's count stays one
    /// unit per cube; claims, collections and the trucks-left-equals-cubes-left count stay per cube. Capacity 1 is the
    /// classic game. Fewer trucks drive, the same cubes are collected, each once; the sample is won.
    /// </summary>
    public class BigTruckTests
    {
        const double Frame = 1.0 / 60;
        const string SamplePath = "LevelFormat/examples/heavy-haul.level.json";

        static LevelDefinition Sample()
        {
            LevelReadResult r = LevelDefinitionReader.Read(File.ReadAllText(ProjectPaths.Of(SamplePath)));
            Assert.That(r.Ok, Is.True, string.Join("; ", r.Errors));
            return r.Level;
        }

        static GameEngine Game(int w, int h, int[] cells, int colors, int capacity, params CrateSpec[][] columns) =>
            new GameEngine(new Board(w, h, cells, colors, OpenEdges.Bottom), columns, 4, capacity);

        static CrateSpec C(int id, int color, int count) => new CrateSpec(id, color, count);

        /// <summary>Units in the tray and the slots: one per cube not yet claimed (the classic count, kept).</summary>
        static int Units(GameEngine g)
        {
            int n = 0;
            for (int c = 0; c < g.State.ColumnCount; c++)
                for (int k = 0; k < g.State.ColumnLength(c); k++) n += g.State.CrateAt(c, k).Count;
            for (int s = 0; s < g.State.SlotCount; s++) n += g.State.SlotAt(s)?.Count ?? 0;
            return n;
        }

        static void Invariants(GameEngine g, string when)
        {
            Assert.That(Units(g), Is.EqualTo(g.Board.Remaining - g.Board.Pending), when + ": a unit per cube not yet claimed");
            for (int s = 0; s < g.State.SlotCount; s++)
            {
                Crate c = g.State.SlotAt(s);
                if (c == null) continue;
                Assert.That(c.Reserved, Is.InRange(0, c.Count), when + ": a crate keeps no more than it has");
            }
        }

        static string Dispatches(List<Dispatch> d) => string.Join(";", d.Select(x => x.ToString()));

        // ---- the engine ----

        [Test]
        public void CapacityOneIsTheClassicGame()
        {
            LevelDefinition level = Sample();
            level.Rules = null; // the same picture and tray, classic
            var plain = GameFactory.CreateGame(level.Picture, level.Edges, level.SlotCount, level.Tray);
            var one = GameFactory.CreateGame(level.Picture, level.Edges, level.SlotCount, level.Tray, null, 1);
            Assert.That((plain.CargoCapacity, one.CargoCapacity), Is.EqualTo((1, 1)));
            var a = new List<Dispatch>();
            var b = new List<Dispatch>();
            int trucks = 0;
            for (int tick = 0; tick < 200 && plain.Status == GameStatus.Playing; tick++)
            {
                for (int c = 0; c < plain.State.ColumnCount; c++)
                    if (plain.State.CanTap(c)) Assert.That(one.Tap(c), Is.EqualTo(plain.Tap(c)));
                a.Clear();
                b.Clear();
                trucks += plain.Step(a);
                one.Step(b);
                Assert.That(Dispatches(b), Is.EqualTo(Dispatches(a)), "tick " + tick);
                Assert.That(a.All(d => d.Haul < 0) && b.All(d => d.Haul < 0), Is.True, "no hauls: one truck a cube");
                Assert.That((one.HaulCount, one.Status), Is.EqualTo((0, plain.Status)));
                Invariants(one, "tick " + tick);
            }
            Assert.That((plain.Status, trucks), Is.EqualTo((GameStatus.Won, level.CubeCount)), "a truck a cube");
        }

        [Test]
        public void ACapacityOutOfRangeOrWithMultiColorCratesIsRefused()
        {
            var board = new Func<Board>(() => new Board(2, 1, new[] { 0, 0 }, 1, OpenEdges.Bottom));
            var tray = new[] { new[] { C(0, 0, 2) } };
            Assert.Throws<ArgumentOutOfRangeException>(() => new GameEngine(board(), tray, 2, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => new GameEngine(board(), tray, 2, GameEngine.MaxCargoCapacity + 1));
            var multi = new[] { new[] { new CrateSpec(0, new[] { new ColorQuota(0, 1), new ColorQuota(1, 1) }) } };
            Assert.Throws<ArgumentException>(() => new GameEngine(new Board(2, 1, new[] { 0, 1 }, 2, OpenEdges.Bottom), multi, 2, 2),
                "multi-color crates and big trucks are not combined yet");
            Assert.DoesNotThrow(() => new GameEngine(new Board(2, 1, new[] { 0, 1 }, 2, OpenEdges.Bottom), multi, 2, 1));
        }

        [Test]
        public void ATruckOfTwoTakesTwoCubesInOneTrip()
        {
            GameEngine g = Game(2, 1, new[] { 0, 0 }, 1, 2, new[] { C(0, 0, 2) });
            Assert.That(g.Tap(0), Is.EqualTo(0));
            var out1 = new List<Dispatch>();
            g.Tick(null, out1);
            Assert.That(out1.Count, Is.EqualTo(1), "one truck for both cubes");
            Dispatch d = out1[0];
            Assert.That(d.Haul, Is.GreaterThanOrEqualTo(0));
            Crate crate = g.State.SlotAt(0);
            Assert.That((crate.Count, crate.Reserved, crate.Free), Is.EqualTo((1, 1, 0)), "one unit spent, the other kept for this truck");
            Assert.That(g.HaulInfo(d.Haul, out int slot, out int color, out int claimed, out int reserved, out int cell), Is.True);
            Assert.That((slot, color, claimed, reserved, cell), Is.EqualTo((0, 0, 1, 1, d.Cell)));
            Invariants(g, "sent");

            var out2 = new List<Dispatch>();
            g.Tick(null, out2);
            Assert.That(out2, Is.Empty, "the kept unit is not sent with another truck");

            int next = g.CollectHaul(d.Haul, d.Cell, out bool emptied);
            Assert.That(next, Is.EqualTo(1 - d.Cell), "the other cube, claimed at the collection");
            Assert.That((emptied, g.State.SlotAt(0), g.Board.IsClaimed(next)), Is.EqualTo((true, (Crate)null, true)), "its crate is spent: the slot is free");
            Assert.That(g.HaulInfo(d.Haul, out _, out _, out claimed, out reserved, out cell), Is.True);
            Assert.That((claimed, reserved, cell), Is.EqualTo((2, 0, next)));
            Invariants(g, "second claimed");

            Assert.That(g.CollectHaul(d.Haul, next, out emptied), Is.EqualTo(-1), "full: home");
            Assert.That((emptied, g.HaulCount, g.HasHaul(d.Haul), g.Status), Is.EqualTo((false, 0, false, GameStatus.Won)));
        }

        [Test]
        public void ATruckGoesHomePartLoadedWhenNoOtherCubeCanBeReachedNow()
        {
            // A column, trucks from below: red at the bottom, blue over it, red at the top (shut in until blue goes).
            GameEngine g = Game(1, 3, new[] { 0, 1, 0 }, 2, 2, new[] { C(0, 0, 2) }, new[] { C(1, 1, 1) });
            g.Tap(0);
            var sent = new List<Dispatch>();
            g.Tick(null, sent);
            Assert.That(sent.Select(x => x.Cell), Is.EqualTo(new[] { 2 }));
            Dispatch red = sent[0];
            Assert.That(g.Board.IsClaimed(0), Is.False, "the shut-in red cube is never claimed ahead");

            int next = g.CollectHaul(red.Haul, 2, out bool emptied);
            Assert.That((next, emptied), Is.EqualTo((-1, false)), "the top red cube is still shut in: home with one");
            Crate crate = g.State.SlotAt(0);
            Assert.That((crate.Count, crate.Reserved, crate.Free, g.HasHaul(red.Haul)), Is.EqualTo((1, 0, 1, false)), "the kept unit goes back to the crate");
            Invariants(g, "partial");

            // Blue goes; then the red cube's unit sends a truck of its own.
            g.Tap(1);
            sent.Clear();
            g.Tick(null, sent);
            Assert.That(sent.Select(x => x.Cell), Is.EqualTo(new[] { 1 }), "red has nothing reachable; blue goes");
            Assert.That(g.CollectHaul(sent[0].Haul, 1, out _), Is.EqualTo(-1));
            sent.Clear();
            g.Tick(null, sent);
            Assert.That((sent.Count, sent[0].Cell, sent[0].Color), Is.EqualTo((1, 0, 0)), "the red unit given back, sent now");
            Assert.That(g.CollectHaul(sent[0].Haul, 0, out emptied), Is.EqualTo(-1));
            Assert.That((emptied, g.Status, g.HaulCount), Is.EqualTo((false, GameStatus.Won, 0)));
        }

        [Test]
        public void TwoBigTrucksRaceForTheCubesAndNoneIsClaimedTwice()
        {
            // Bottom row of three red cubes; a red cube on top in the middle, reachable once a corner goes.
            int[] cells = { -1, 0, -1, 0, 0, 0 };
            GameEngine g = Game(3, 2, cells, 1, 2, new[] { C(0, 0, 2) }, new[] { C(1, 0, 2) });
            g.Tap(0);
            g.Tap(1);
            var sent = new List<Dispatch>();
            g.Tick(null, sent);
            Assert.That(sent.Count, Is.EqualTo(2), "a truck from each slot");
            Assert.That(sent[0].Cell, Is.Not.EqualTo(sent[1].Cell));
            Assert.That((g.State.SlotAt(0).Free, g.State.SlotAt(1).Free), Is.EqualTo((0, 0)), "each keeps one");
            var claims = new List<int>(sent.Select(x => x.Cell));
            var collected = new List<int>();
            var trips = new Dictionary<int, int> { { sent[0].Haul, sent[0].Cell }, { sent[1].Haul, sent[1].Cell } };
            // The first truck collects and takes what it can; the second then finds what is left.
            foreach (Dispatch d in sent)
            {
                int cell = trips[d.Haul];
                int next = g.CollectHaul(d.Haul, cell, out _);
                collected.Add(cell);
                if (next >= 0)
                {
                    Assert.That(claims, Has.No.Member(next), "never a cube another truck has claimed");
                    claims.Add(next);
                    trips[d.Haul] = next;
                }
                Invariants(g, "after a collection");
            }
            Assert.That(claims.Count, Is.EqualTo(claims.Distinct().Count()));
            // Play it out: every cube once, the race lost by nobody's cube count.
            for (int tick = 0; tick < 50 && g.Status == GameStatus.Playing; tick++)
            {
                foreach (KeyValuePair<int, int> t in trips.ToList())
                {
                    if (!g.HasHaul(t.Key)) continue;
                    int next = g.CollectHaul(t.Key, t.Value, out _);
                    collected.Add(t.Value);
                    if (next >= 0) trips[t.Key] = next;
                }
                sent.Clear();
                g.Tick(null, sent);
                foreach (Dispatch d in sent) trips[d.Haul] = d.Cell;
                Invariants(g, "tick " + tick);
            }
            Assert.That(g.Status, Is.EqualTo(GameStatus.Won));
            Assert.That(collected.OrderBy(x => x), Is.EqualTo(new[] { 1, 3, 4, 5 }), "every cube collected exactly once");
        }

        [Test]
        public void TheWildTruckTakesOnlyAUnitNoBigTruckKeeps()
        {
            GameEngine g = Game(4, 1, new[] { 0, 0, 0, 0 }, 1, 2, new[] { C(0, 0, 2) }, new[] { C(1, 0, 2) });
            g.Tap(0);
            var sent = new List<Dispatch>();
            g.Tick(null, sent);
            Assert.That(g.State.SlotAt(0).Free, Is.EqualTo(0), "the slot's other unit is kept by its truck");
            int cube = Enumerable.Range(0, 4).First(i => !g.Board.IsClaimed(i));
            Assert.That(g.WildDispatch(cube, null, out Dispatch wild, out WildSource source), Is.True);
            Assert.That((source.InSlot, wild.Haul), Is.EqualTo((false, -1)), "from the tray's crate, a truck of one cube");
            Assert.That((g.State.SlotAt(0).Count, g.State.SlotAt(0).Reserved), Is.EqualTo((1, 1)), "the kept unit untouched");
            Invariants(g, "wild sent");
        }

        [Test]
        public void StepCollectsAWholeTripAndTheCopyCarriesTheHauls()
        {
            GameEngine g = Game(3, 1, new[] { 0, 0, 0 }, 1, 3, new[] { C(0, 0, 3) });
            g.Tap(0);
            GameEngine copy = g.Copy();
            var a = new List<Dispatch>();
            Assert.That(g.Step(a), Is.EqualTo(1), "one truck");
            Assert.That((g.Status, g.HaulCount), Is.EqualTo((GameStatus.Won, 0)), "it collected all three in the step");

            var b = new List<Dispatch>();
            copy.Tick(null, b);
            GameEngine mid = copy.Copy();
            Assert.That((mid.CargoCapacity, mid.HaulCount, mid.State.SlotAt(0).Reserved), Is.EqualTo((3, 1, 2)), "a copy keeps the hauls and what they keep");
            int next = mid.CollectHaul(b[0].Haul, b[0].Cell, out _);
            Assert.That((next >= 0, copy.Board.IsClaimed(next)), Is.EqualTo((true, false)), "the copy plays on its own");
        }

        [Test]
        public void BiggerTrucksDriveFewerTripsForTheSameCubes()
        {
            LevelDefinition level = Sample();
            var trips = new List<int>();
            for (int cap = 1; cap <= GameEngine.MaxCargoCapacity; cap++)
            {
                GameEngine g = GameFactory.CreateGame(level.Picture, level.Edges, level.SlotCount, level.Tray, level.ToBoardRules(), cap);
                var cells = new List<int>();
                int trucks = 0;
                var sent = new List<Dispatch>();
                var trip = new Dictionary<int, int>();
                for (int tick = 0; tick < 500 && g.Status == GameStatus.Playing; tick++)
                {
                    for (int c = 0; c < g.State.ColumnCount; c++)
                        if (g.State.CanTap(c)) g.Tap(c);
                    sent.Clear();
                    g.Tick(null, sent);
                    trucks += sent.Count;
                    foreach (Dispatch d in sent)
                    {
                        if (d.Haul < 0)
                        {
                            g.Collect(d.Cell);
                            cells.Add(d.Cell);
                            continue;
                        }
                        for (int cell = d.Cell; cell >= 0;)
                        {
                            cells.Add(cell);
                            cell = g.CollectHaul(d.Haul, cell, out _);
                        }
                    }
                    Invariants(g, $"capacity {cap}, tick {tick}");
                }
                Assert.That(g.Status, Is.EqualTo(GameStatus.Won), "capacity " + cap);
                Assert.That(cells.Count, Is.EqualTo(level.CubeCount), "capacity " + cap + ": every cube");
                Assert.That(cells.Distinct().Count(), Is.EqualTo(level.CubeCount), "capacity " + cap + ": each once");
                trips.Add(trucks);
            }
            Assert.That(trips[0], Is.EqualTo(level.CubeCount), "capacity 1: a truck a cube");
            for (int k = 1; k < trips.Count; k++)
            {
                Assert.That(trips[k], Is.LessThan(trips[k - 1]), "fewer trucks at capacity " + (k + 1));
                Assert.That(trips[k], Is.GreaterThanOrEqualTo((level.CubeCount + k) / (k + 1)), "never more cubes a truck than its capacity");
            }
        }

        [Test]
        public void RandomPlaysKeepTheCountAndNeverCollectACubeTwice([Values(2, 3, 4)] int capacity)
        {
            LevelDefinition level = Sample();
            for (int seed = 1; seed <= 6; seed++)
            {
                var rng = new Mulberry32(seed);
                GameEngine g = GameFactory.CreateGame(level.Picture, level.Edges, level.SlotCount, level.Tray, level.ToBoardRules(), capacity);
                var seen = new HashSet<int>();
                var sent = new List<Dispatch>();
                var trips = new Dictionary<int, int>();
                for (int tick = 0; tick < 1000 && g.Status == GameStatus.Playing; tick++)
                {
                    int col = (int)(rng.Next() * g.State.ColumnCount);
                    if (g.State.CanTap(col)) g.Tap(col);
                    sent.Clear();
                    g.Tick(null, sent);
                    foreach (Dispatch d in sent) trips[d.Haul] = d.Cell;
                    // Trucks arrive in a random order, some a tick late.
                    foreach (int haul in trips.Keys.OrderBy(_ => rng.Next()).ToList())
                    {
                        if (rng.Next() < 0.3) continue;
                        int cell = trips[haul];
                        Assert.That(seen.Add(cell), Is.True, $"seed {seed}: cube {cell} collected once");
                        int next = g.CollectHaul(haul, cell, out _);
                        if (next >= 0) trips[haul] = next;
                        else trips.Remove(haul);
                        Invariants(g, $"seed {seed}, tick {tick}");
                    }
                }
                Assert.That((g.Status, seen.Count), Is.EqualTo((GameStatus.Won, level.CubeCount)), "seed " + seed);
            }
        }

        // ---- the trucks and their legs ----

        [Test]
        public void ATruckGoesOnToItsNextCubeOnlyWhileLoadingAndOnlyOnce()
        {
            GameSession s = GameSession.For(Sample());
            TruckMotion big = null;
            s.TruckSent += t => big = big ?? t;
            for (int f = 0; f < 600 && (big == null || big.State != TruckState.Load); f++)
            {
                AutoPlayer.Act(s);
                s.Advance(Frame);
            }
            Assert.That(big, Is.Not.Null);
            Assert.That((big.Capacity, big.Haul >= 0, big.Load), Is.EqualTo((2, true, 1)));
            Assert.That(big.GoesOn, Is.True, "the sample's first truck has a second cube to go for");
            Assert.Throws<InvalidOperationException>(() => big.ContinueTo(big.NextRoute, big.Cube), "once");
            var copy = big.Copy();
            Assert.That((copy.GoesOn, copy.Haul, copy.Capacity, copy.Load), Is.EqualTo((true, big.Haul, 2, 1)), "an undo copy keeps the leg");
            int firstCell = big.Cell;
            for (int f = 0; f < 600 && big.State == TruckState.Load; f++) s.Advance(Frame);
            Assert.That((big.State, big.Legs, big.GoesOn), Is.EqualTo((TruckState.Out, 1, false)), "on to the next cube, not home");
            Assert.That(big.Cell, Is.Not.EqualTo(firstCell));
            Assert.That(big.Fade, Is.EqualTo(1).Within(1e-9), "a later leg starts on the board, not in the tunnel");
            Assert.Throws<InvalidOperationException>(() => big.ContinueTo(big.Route, big.Cube), "not while driving");
            for (int f = 0; f < 600 && big.State != TruckState.Load; f++) s.Advance(Frame);
            Assert.That((big.Load, big.GoesOn), Is.EqualTo((2, false)), "full: no third leg");
            Assert.That(big.CargoShown, Is.EqualTo(1), "the second cube shows only once it lands");
            for (int f = 0; f < 600 && big.State == TruckState.Load; f++) s.Advance(Frame);
            Assert.That((big.State, big.CargoShown), Is.EqualTo((TruckState.Home, 2)));
        }

        [Test]
        public void EveryLegDrivesOverOpenCellsOnlyAndParksWhereAFreshTruckWould()
        {
            GameSession s = GameSession.For(Sample());
            int legs = 0;
            s.TruckContinued += t =>
            {
                TruckRoute leg = t.NextRoute;
                Board b = s.Game.Board;
                RoadPathPlanner roads = s.Roads;
                TruckRoute fresh = roads.PlanTruck(leg.Target);
                Assert.That(leg.Out[0].X, Is.EqualTo(t.Route.Parking.X).Within(1e-9), "from where it is parked");
                Assert.That(leg.Out[0].Y, Is.EqualTo(t.Route.Parking.Y).Within(1e-9));
                Assert.That((leg.Parking.X, leg.Parking.Y), Is.EqualTo((fresh.Parking.X, fresh.Parking.Y)), "to where a fresh truck parks");
                Assert.That(leg.Home.ToArray(), Is.EqualTo(fresh.Home.ToArray()), "and home the fresh truck's way");
                foreach (PointD p in leg.Out)
                {
                    int x = (int)Math.Floor((p.X - roads.FieldX) / roads.CellSize), y = (int)Math.Floor((p.Y - roads.FieldY) / roads.CellSize);
                    if (x < 0 || y < 0 || x >= b.Width || y >= b.Height) continue;
                    Assert.That(b.IsOpen(y * b.Width + x), Is.True, $"leg to {leg.Target}: over open cell {y * b.Width + x} only");
                }
                legs++;
            };
            Assert.That(AutoPlayer.Play(s, Frame), Is.EqualTo(AutoPlayOutcome.Won));
            Assert.That(legs, Is.GreaterThan(5));
        }

        // ---- the session, the sample ----

        [Test]
        public void TheSampleIsValidSolvedAndWonWithFewerTrucks()
        {
            string text = File.ReadAllText(ProjectPaths.Of(SamplePath));
            LevelReadResult read = LevelDefinitionReader.Read(text);
            Assert.That((read.Ok, read.Warnings.Count), Is.EqualTo((true, 0)));
            LevelDefinition level = read.Level;
            Assert.That((level.SchemaVersion, string.Join(",", level.Rules.Mechanics), level.CargoCapacity()), Is.EqualTo((2, Mechanics.BigTrucksName, 2)));
            Assert.That(LevelDefinitionWriter.ToJson(level), Is.EqualTo(text.Replace("\r\n", "\n")), "canonical");
            SolveCheck check = GreedySolver.Check(level);
            Assert.That(check.Verdict, Is.EqualTo(SolveVerdict.Solved));
            Assert.That((check.Result.Ticks, check.Result.Taps), Is.EqualTo((level.DifficultyMetadata.Greedy.Ticks, level.DifficultyMetadata.Greedy.Taps)));
            Assert.That(RandomPlayer.WinRate(level), Is.EqualTo(level.DifficultyMetadata.WinRate));
            LevelDefinition classic = level.DeepCopy();
            classic.Rules = null;
            Assert.That(GreedySolver.Solve(classic).Ticks, Is.GreaterThan(check.Result.Ticks), "the same tray takes longer with classic trucks");

            GameSession s = GameSession.For(level);
            int sent = 0, continued = 0, emptied = 0;
            var collected = new List<int>();
            bool wonBeforeHome = false;
            s.TruckSent += t => sent++;
            s.TruckContinued += t => continued++;
            s.CrateEmptied += (slot, color) => emptied++;
            s.CubeCollected += t => collected.Add(t.Cell);
            Assert.That(AutoPlayer.Play(s, Frame, afterFrame: x => wonBeforeHome |= x.Game.Status == GameStatus.Won && !x.IsOver), Is.EqualTo(AutoPlayOutcome.Won));
            Assert.That((s.SlotBoostUsed, s.WildTrucksSent, s.ShufflesDone), Is.EqualTo((false, 0, 0)), "no boosters");
            Assert.That(collected.Count, Is.EqualTo(level.CubeCount), "every cube");
            Assert.That(collected.Distinct().Count(), Is.EqualTo(level.CubeCount), "each once");
            Assert.That(sent, Is.LessThan(level.CubeCount), "fewer trucks than cubes");
            Assert.That(sent + continued, Is.EqualTo(level.CubeCount), "a claim a cube: the first of each trip, then each leg");
            Assert.That(emptied, Is.EqualTo(level.Tray.Columns.Sum(c => c.Length)), "every crate leaves its slot once");
            Assert.That(wonBeforeHome, Is.True, "won at the last collection; over once the trucks are home");
            Assert.That((s.IsOver, s.Fleet.Count, s.Game.HaulCount), Is.EqualTo((true, 0, 0)));
        }

        [Test]
        public void ItPlaysTheSameEveryRunAndAtThreeTimesSpeed()
        {
            string Run(int speed)
            {
                GameSession s = GameSession.For(Sample());
                s.SetSpeed(speed);
                var log = new List<int>();
                s.CubeCollected += t => log.Add(t.Cell);
                Assert.That(AutoPlayer.Play(s, Frame), Is.EqualTo(AutoPlayOutcome.Won));
                return string.Join(",", log.OrderBy(x => x));
            }
            string once = Run(1);
            Assert.That(Run(1), Is.EqualTo(once));
            Assert.That(Run(3), Is.EqualTo(once), "the same cubes at 3x");
        }

        [Test]
        public void UndoMidTripAndRestartPutEverythingBack()
        {
            LevelDefinition level = Sample();
            GameSession s = GameSession.For(level);
            SessionCheckpoint start = SessionCheckpoint.Of(s);
            for (int f = 0; f < 20_000 && s.Fleet.OnRoad.All(t => t.Legs == 0); f++)
            {
                AutoPlayer.Act(s);
                s.Advance(Frame);
            }
            Assert.That(s.Game.HaulCount, Is.GreaterThan(0), "trucks out on a trip of several cubes");
            SessionCheckpoint mid = SessionCheckpoint.Of(s);
            string hauls = string.Join(";", s.Fleet.OnRoad.Select(t => $"{t.Haul}:{t.Cell}:{t.Load}:{t.Legs}"));

            GameSession resumed = mid.Restore();
            Assert.That(string.Join(";", resumed.Fleet.OnRoad.Select(t => $"{t.Haul}:{t.Cell}:{t.Load}:{t.Legs}")), Is.EqualTo(hauls), "the trucks where they were, each with its load");
            Assert.That(resumed.Game.HaulCount, Is.EqualTo(s.Game.HaulCount));
            Invariants(resumed.Game, "restored");
            var later = new List<int>();
            resumed.CubeCollected += t => later.Add(t.Cell);
            int before = level.CubeCount - resumed.Game.Board.Remaining;
            Assert.That(AutoPlayer.Play(resumed, Frame), Is.EqualTo(AutoPlayOutcome.Won));
            Assert.That(before + later.Count, Is.EqualTo(level.CubeCount), "the rest of the cubes, each once");
            Assert.That(later.Distinct().Count(), Is.EqualTo(later.Count));

            GameSession back = start.Restore();
            Assert.That((back.Game.HaulCount, back.Fleet.Count, back.Game.Board.Remaining), Is.EqualTo((0, 0, level.CubeCount)));
            GameSession fresh = GameSession.For(level);
            Assert.That((fresh.Game.CargoCapacity, fresh.Game.HaulCount), Is.EqualTo((2, 0)), "a new game: big trucks, none out");
            Assert.That(AutoPlayer.Play(back, Frame), Is.EqualTo(AutoPlayOutcome.Won));
        }

        [Test]
        public void TheHintTheWildTruckAndTheShufflePlayWithBigTrucks()
        {
            GameSession s = GameSession.For(Sample());
            Assert.That(HintSearch.For(s).Kind, Is.EqualTo(HintKind.Tap));
            for (int f = 0; f < 20_000 && s.Game.HaulCount == 0; f++)
            {
                AutoPlayer.Act(s);
                s.Advance(Frame);
            }
            Assert.That(HintSearch.For(s).Kind, Is.Not.EqualTo(HintKind.NoMove), "a hint with trucks out on trips");
            ShufflePlanCheck(s);
            // A Wild Truck for a reachable cube nobody claimed: a truck of one cube, from a unit nobody keeps.
            Board b = s.Game.Board;
            int cube = Enumerable.Range(0, b.CellCount).FirstOrDefault(i => s.WildBlockerFor(i) == WildBlock.None);
            if (s.WildBlockerFor(cube) == WildBlock.None)
            {
                TruckMotion wild = s.SendWildTruck(cube);
                Assert.That((wild.Wild, wild.Haul, wild.Capacity), Is.EqualTo((true, -1, 1)));
                Invariants(s.Game, "wild");
            }
            Assert.That(AutoPlayer.Play(s, Frame), Is.EqualTo(AutoPlayOutcome.Won));
        }

        static void ShufflePlanCheck(GameSession s)
        {
            // The Shuffle plans on copies of the game (big trucks and all); a plan or a reason, never a throw.
            Assert.DoesNotThrow(() => s.PlanShuffle());
        }

        // ---- the format, the editor ----

        [TestCase("\"mechanics\": [\"bigTrucks\", \"ice\"], \"ice\": { \"cubes\": [{ \"cell\": 0, \"layers\": 1 }] }", "MECHANICS_NOT_COMBINABLE", "/rules/mechanics/1")]
        [TestCase("\"mechanics\": [\"bigTrucks\"]", "MECHANIC_WITHOUT_DATA", "/rules/mechanics/0")]
        [TestCase("\"mechanics\": [\"bigTrucks\"], \"bigTrucks\": { \"cargoCapacity\": 1 }", "OUT_OF_RANGE", "/rules/bigTrucks/cargoCapacity")]
        [TestCase("\"mechanics\": [\"bigTrucks\"], \"bigTrucks\": { \"cargoCapacity\": 5 }", "OUT_OF_RANGE", "/rules/bigTrucks/cargoCapacity")]
        [TestCase("\"mechanics\": [\"bigTrucks\"], \"bigTrucks\": { \"cargoCapacity\": 2.5 }", "WRONG_TYPE", "/rules/bigTrucks/cargoCapacity")]
        [TestCase("\"mechanics\": [\"bigTrucks\"], \"bigTrucks\": {}", "MISSING_FIELD", "/rules/bigTrucks/cargoCapacity")]
        [TestCase("\"mechanics\": [\"bigTrucks\"], \"bigTrucks\": { \"cargoCapacity\": 2, \"trucks\": 3 }", "UNKNOWN_FIELD", "/rules/bigTrucks/trucks")]
        public void BadBigTruckRulesAreReported(string rules, string code, string path)
        {
            string text = File.ReadAllText(ProjectPaths.Of(SamplePath));
            string bad = text.Replace("\"mechanics\": [\"bigTrucks\"],\n    \"bigTrucks\": { \"cargoCapacity\": 2 }", rules);
            Assert.That(bad, Is.Not.EqualTo(text));
            LevelReadResult r = LevelDefinitionReader.Read(bad);
            Assert.That(r.Ok, Is.False);
            Assert.That(r.Errors.Any(e => e.Code == code && e.Path == path), Is.True, r.Describe());
        }

        [Test]
        public void BigTrucksCombineWithNothingYet()
        {
            foreach (MechanicDefinition m in Mechanics.All)
            {
                if (m.Name == Mechanics.BigTrucksName) continue;
                Assert.That(Mechanics.CanCombine(m.Name, Mechanics.BigTrucksName) || Mechanics.CanCombine(Mechanics.BigTrucksName, m.Name), Is.False, m.Name);
            }
            Assert.That((Mechanics.Find(Mechanics.BigTrucksName).BoardPlaysIt, Mechanics.Find(Mechanics.BigTrucksName).SinceSchemaVersion),
                Is.EqualTo((true, LevelDefinition.MechanicsSchemaVersion)));
        }

        [Test]
        public void ACapacityNoCrateUsesIsAWarning()
        {
            // Every crate of one: no truck can haul two, the capacity changes nothing (a warning, the level still plays).
            LevelReadResult r = LevelDefinitionReader.Read(File.ReadAllText(ProjectPaths.Of("LevelFormat/fixtures/valid/bigtrucks-unused.json")));
            Assert.That(r.Ok, Is.True, r.Describe());
            Assert.That(r.Warnings.Select(w => w.Code + " " + w.Path), Is.EqualTo(new[] { "CARGO_CAPACITY_UNUSED /rules/bigTrucks/cargoCapacity" }));
            Assert.That(GreedySolver.Check(r.Level).Verdict, Is.EqualTo(SolveVerdict.Solved));
        }

        [Test]
        public void TheWriterThePreviewAndTheDraftKnowBigTrucks()
        {
            LevelDefinition level = Sample();
            LevelDefinition copy = level.DeepCopy();
            Assert.That(copy.Rules.BigTrucks, Is.Not.SameAs(level.Rules.BigTrucks));
            Assert.That(copy.CargoCapacity(), Is.EqualTo(2));
            Assert.That(LevelPreview.Describe(level), Does.EndWith(" · CARGO x2"));
            level.Rules.Mechanics = new string[0];
            Assert.That(level.CargoCapacity(), Is.EqualTo(1), "a section without its flag changes nothing");

            LevelDraft draft = LevelDraft.FromDefinition(Sample());
            Assert.That((draft.HasBigTrucks, draft.CargoCapacity, draft.HasMechanics), Is.EqualTo((true, 2, true)));
            Assert.That(draft.SetIce(0, 5, 1), Is.False, "not combined yet");
            Assert.That(draft.SetCargoCapacity(5), Is.False);
            Assert.That(draft.SetCargoCapacity(3), Is.True);
            Assert.That(draft.IsGenerated, Is.True, "the tray stays: the cubes did not change");
            LevelDefinition written = LevelDefinitionReader.Read(draft.ToJson()).Level;
            Assert.That((written.SchemaVersion, written.CargoCapacity()), Is.EqualTo((2, 3)));
            Assert.That(draft.SetCargoCapacity(1), Is.True);
            Assert.That((draft.HasBigTrucks, draft.ToDefinition().Rules, draft.ToDefinition().SchemaVersion), Is.EqualTo((false, (LevelRules)null, LevelDefinition.CurrentSchemaVersion)), "off: classic again");
            Assert.That(draft.SetIce(0, 5, 1), Is.True);
            Assert.That(draft.SetCargoCapacity(2), Is.False, "nor big trucks once there is ice");
        }

        // ---- the crate's number ----

        [Test]
        public void ACrateCountsTheTrucksItSendsAndClassicCratesTheirCubesAsBefore()
        {
            GameEngine g = Game(6, 1, new int[6], 1, 2, new[] { C(0, 0, 6), C(1, 0, 5) }, new[] { C(2, 0, 1) });
            Assert.That((HudModel.TrucksToGo(g.State.CrateAt(0, 0), 2), HudModel.TrucksToGo(g.State.CrateAt(0, 1), 2), HudModel.TrucksToGo(g.State.CrateAt(1, 0), 2)),
                Is.EqualTo((3, 3, 1)), "six cubes in trucks of two: three trucks; five: three, the last one part loaded");
            Assert.That((HudModel.TrucksToGo(g.State.CrateAt(0, 0), 1), HudModel.TrucksToGo(g.State.CrateAt(0, 0), 4), HudModel.TrucksToGo(null, 2)),
                Is.EqualTo((6, 2, 0)), "one cube a truck: the count itself");

            // In a slot: each truck that leaves takes one off; a claim of a kept unit changes nothing.
            Assert.That(g.Tap(0), Is.EqualTo(0));
            Crate crate = g.State.SlotAt(0);
            var sent = new List<Dispatch>();
            int trucks = HudModel.TrucksToGo(crate, 2);
            for (int t = 0; t < 3; t++)
            {
                sent.Clear();
                g.Tick(null, sent);
                Assert.That(sent.Count, Is.EqualTo(1), $"tick {t}");
                Assert.That(HudModel.TrucksToGo(crate, 2), Is.EqualTo(trucks - 1), $"tick {t}: one truck left, one off the number");
                trucks--;
            }
            Assert.That((trucks, crate.Count, crate.Free), Is.EqualTo((0, 3, 0)), "no truck to go: three cubes kept by the trucks out");
            sent.Clear();
            g.Tick(null, sent);
            Assert.That(sent, Is.Empty, "and none is sent for them");
        }

        [Test]
        public void TheHudShowsTheTrucksEachCrateSendsAndEveryTruckTakesOneOff()
        {
            GameSession s = GameSession.For(Sample());
            var model = new HudModel(s);
            Assert.That(model.Capacity, Is.EqualTo(2));
            TrayCrateLook first = model.TrayCrate(0, 0);
            Assert.That((first.Count, first.Capacity), Is.EqualTo((3, 2)), "the sample's first crate: six cubes, three trucks of two");

            int cubes = s.Game.Board.Remaining;
            // The number each slot's crate showed last: what it said when tapped, then frame by frame.
            int[] shown = new int[s.Game.State.SlotCount];
            int[] sentFrom = new int[shown.Length];
            int tapped = 0, given = 0, sent = 0;
            s.CrateTapped += (col, slot) =>
            {
                shown[slot] = HudModel.TrucksToGo(s.Game.State.SlotAt(slot), 2);
                tapped += shown[slot];
            };
            s.TruckSent += t =>
            {
                if (t.Slot >= 0 && t.Slot < sentFrom.Length) sentFrom[t.Slot]++;
                sent++;
            };
            for (int f = 0; f < 20000 && !s.IsOver; f++)
            {
                AutoPlayer.Act(s);
                Array.Clear(sentFrom, 0, sentFrom.Length);
                s.Advance(Frame);
                model.Advance(Frame);
                for (int k = 0; k < shown.Length; k++)
                {
                    SlotLook look = model.Slot(k);
                    if (look.Shows != SlotShows.Crate) continue;
                    Assert.That((look.Count, look.Capacity), Is.EqualTo((HudModel.TrucksToGo(look.Crate, 2), 2)), $"frame {f} slot {k}");
                    Assert.That(look.Progress, Is.InRange(0.0, 1.0));
                    // Down by one a truck that left; up only by a truck gone home part loaded giving its units back.
                    int up = look.Count - shown[k] + sentFrom[k];
                    Assert.That(up, Is.GreaterThanOrEqualTo(0), $"frame {f} slot {k}: the number drops only by the trucks that left");
                    given += up;
                    shown[k] = look.Count;
                }
            }
            Assert.That(s.Game.Status, Is.EqualTo(GameStatus.Won));
            Assert.That(sent, Is.EqualTo(tapped + given), "every truck shown on a crate left it, and no other");
            Assert.That(sent, Is.LessThan(cubes), "fewer trucks than cubes");
        }

        // ---- the look ----

        [Test]
        public void TheCargoFitsTheBedWithoutOverlapAndOneCubeIsAsBefore()
        {
            Assert.That((CargoLook.BodyScale(1), CargoLook.Fit(1), CargoLook.PipCount(1)), Is.EqualTo((1.0, 1.0, 0)));
            CargoLook.Slot(1, 0, out double x0, out double y0, out double z0);
            Assert.That((x0, y0, z0), Is.EqualTo((0.0, 0.0, 0.0)), "a classic truck's cube at the anchor");
            // The bed, in cube units (TruckModelBuilder: a 7-unit cube in a bed 8.8 wide, 11.4 long, floor half a cube down).
            const double halfWidth = 8.8 / 7 / 2, halfLength = 11.4 / 7 / 2;
            for (int c = 2; c <= GameEngine.MaxCargoCapacity; c++)
            {
                double s = CargoLook.Fit(c);
                Assert.That(CargoLook.BodyScale(c), Is.GreaterThan(CargoLook.BodyScale(c - 1)));
                Assert.That(CargoLook.PipCount(c), Is.EqualTo(c));
                var at = new List<(double x, double y, double z)>();
                for (int k = 0; k < c; k++)
                {
                    CargoLook.Slot(c, k, out double x, out double y, out double z);
                    Assert.That(Math.Abs(x) + s / 2, Is.LessThanOrEqualTo(halfWidth), $"capacity {c}, cube {k}: inside the bed's width");
                    Assert.That(Math.Abs(z) + s / 2, Is.LessThanOrEqualTo(halfLength), $"capacity {c}, cube {k}: inside its length");
                    Assert.That(y - s / 2, Is.GreaterThanOrEqualTo(-0.5 - 1e-9), $"capacity {c}, cube {k}: on or over the floor");
                    at.Add((x, y, z));
                }
                Assert.That(at.Count(p => Math.Abs(p.y - (s - 1) / 2) < 1e-9), Is.GreaterThanOrEqualTo(Math.Min(c, 2)), "the first ones on the floor");
                for (int i = 0; i < c; i++)
                    for (int j = i + 1; j < c; j++)
                    {
                        double gap = Math.Max(Math.Abs(at[i].x - at[j].x), Math.Max(Math.Abs(at[i].y - at[j].y), Math.Abs(at[i].z - at[j].z)));
                        Assert.That(gap, Is.GreaterThanOrEqualTo(s - 1e-9), $"capacity {c}: cubes {i} and {j} do not overlap");
                    }
                Assert.That(CargoLook.PipX(c, 0), Is.EqualTo(-CargoLook.PipX(c, c - 1)).Within(1e-9), "the pips centered");
            }
            Assert.Throws<ArgumentOutOfRangeException>(() => CargoLook.Slot(2, 2, out _, out _, out _));
        }
    }
}
