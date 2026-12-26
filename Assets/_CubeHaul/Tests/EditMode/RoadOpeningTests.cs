using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Hints;
using CubeHaul.Gameplay.Roads;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Trucks;
using CubeHaul.Gameplay.Undo;
using CubeHaul.Levels;
using CubeHaul.Levels.Editing;
using CubeHaul.Levels.Generation;
using CubeHaul.Levels.Images;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Task 47 (docs/ROADS.md): road openings, new ways in that open during play. A side of a boundary cell that the
    /// level's edges leave walled opens for good when its one condition is met: a set cube is collected (a claim is not
    /// enough) or a set key is earned. Opening is atomic and deterministic; the board's reachability and the trucks'
    /// routes agree on it; trucks already sent keep their routes, new ones plan on the network as it is now. The planner's
    /// kept plans go stale with the network (version). Undo, hints and the solvers see it; classic boards and their road
    /// goldens do not change. The validator rejects what cannot be; the sample is solved.
    /// </summary>
    public class RoadOpeningTests
    {
        const double Frame = 1.0 / 60;
        const string SamplePath = "LevelFormat/examples/side-door.level.json";
        // The sample: the pocket's way in (left of 14) opens with the bottom middle cube (45); the right of 13 with cell 21.
        const int Pocket = 14, PocketTrigger = 45, RightDoor = 13, RightTrigger = 21;

        static Board B(int w, int h, int[] cells, int colors, OpenEdges edges, params RoadOpening[] roads) =>
            new Board(w, h, cells, colors, edges, new BoardRules(null, null, null, null, null, roads));

        static RoadOpening OnCollect(int cell, Side side, int collect) => RoadOpening.OnCollect(cell, side, collect);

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

        // As text: NUnit 3.5 (Unity) compares an array inside a tuple by reference.
        static string Opened(Board b) => string.Join(",", Enumerable.Range(0, b.RoadOpenedCount).Select(b.RoadOpenedAt));

        // A 3x3 board, trucks from the bottom only: an empty pocket at (0, 1) sealed by cubes, its left side an opening.
        static readonly int[] PocketCells = { 0, 0, 0, -1, 1, 0, 0, 0, 0 };

        // ---- the board ----

        [Test]
        public void NoRouteBeforeTheOpeningOpens()
        {
            Board b = B(3, 3, PocketCells, 2, OpenEdges.Bottom, OnCollect(3, Side.Left, 7));
            Assert.That((b.HasRoads, b.RoadOpeningCount, b.RoadVersion, b.IsRoadOpen(0)), Is.EqualTo((true, 1, 0, false)));
            Assert.That((b.OpenSides(3), b.IsOpen(3)), Is.EqualTo((SideMask.None, false)), "walled: no way in, the pocket sealed");
            Assert.That((b.IsReachable(0), b.IsReachable(4)), Is.EqualTo((false, false)), "nothing behind the wall is reachable");
            RoadPathPlanner roads = RoadPathPlanner.ForBoard(b);
            roads.Route(4);
            Assert.That(roads.LastWayInCell, Is.EqualTo(-1), "no route in to the middle cube");
            roads.Route(0);
            Assert.That(roads.LastWayInCell, Is.EqualTo(-1), "nor to the top corner through the wall");
        }

        [Test]
        public void AClaimIsNotEnoughTheCollectionOpensIt()
        {
            Board b = B(3, 3, PocketCells, 2, OpenEdges.Bottom, OnCollect(3, Side.Left, 7));
            b.Claim(7);
            Assert.That((b.RoadVersion, b.IsRoadOpen(0), b.OpenSides(3), b.IsOpen(3)), Is.EqualTo((0, false, SideMask.None, false)), "claimed: still walled");
            Assert.That(b.OpensUp(1), Is.True, "but a truck on its way will open it: the middle cube will be reachable");
            b.Eat(7);
            Assert.That((b.RoadVersion, b.IsRoadOpen(0), Opened(b)), Is.EqualTo((1, true, "0")));
            Assert.That((b.OpenSides(3), b.IsOpen(3)), Is.EqualTo((SideMask.Left, true)), "collected: a way in, and the pocket open");
            Assert.That((b.IsReachable(0), b.IsReachable(4)), Is.EqualTo((true, true)), "the cubes round the pocket are reachable");
        }

        [Test]
        public void AfterTheCollectionTrucksDriveInThroughTheNewWay()
        {
            Board b = B(3, 3, PocketCells, 2, OpenEdges.Bottom, OnCollect(3, Side.Left, 7));
            Collect(b, 7);
            RoadPathPlanner roads = RoadPathPlanner.ForBoard(b);
            TruckRoute route = roads.PlanTruck(0);
            Assert.That((route.WayInCell, route.WayInSide, route.RoadVersion), Is.EqualTo((3, Side.Left, 1)), "in by the left of the pocket");
            Assert.That(route.Out.Any(p => Near(p, roads.Center(3))), Is.True, "through the pocket");
            Assert.That(route.Out.Any(p => Near(p, roads.RoadPoint(3, Side.Left))), Is.True, "off the road on the left");
            Assert.That(b.PickTarget(0), Is.Not.EqualTo(-1));
        }

        [Test]
        public void TwoOpeningsOnOneCollectionOpenAtOnceInTheLevelsOrder()
        {
            int[] cells = { 0, 0, 0, -1, 1, -1, 0, 0, 0 };
            Board b = B(3, 3, cells, 2, OpenEdges.Bottom, OnCollect(5, Side.Right, 7), OnCollect(3, Side.Left, 7));
            Collect(b, 7);
            Assert.That((b.RoadVersion, Opened(b)), Is.EqualTo((2, "0,1")), "one collection, both, in order");
            Assert.That((b.IsOpen(3), b.IsOpen(5), b.OpenSides(3), b.OpenSides(5)), Is.EqualTo((true, true, SideMask.Left, SideMask.Right)));
        }

        [Test]
        public void TwoOpeningsOnTwoConditionsOpenOneAfterTheOther()
        {
            int[] cells = { 0, 0, 0, -1, 1, -1, 0, 0, 0 };
            Board b = B(3, 3, cells, 2, OpenEdges.Bottom, OnCollect(3, Side.Left, 8), OnCollect(5, Side.Right, 6));
            Collect(b, 7);
            Assert.That(b.RoadVersion, Is.EqualTo(0), "another cube: nothing opens");
            Collect(b, 6);
            Assert.That((b.RoadVersion, Opened(b), b.IsOpen(5), b.IsRoadOpen(1), b.IsRoadOpen(0)), Is.EqualTo((1, "1", true, true, false)));
            Assert.That(b.OpenSides(3), Is.EqualTo(SideMask.None), "the left still walled (the pocket is open from below now)");
            Collect(b, 8);
            Assert.That((b.RoadVersion, Opened(b), b.IsRoadOpen(0), b.OpenSides(3)), Is.EqualTo((2, "1,0", true, SideMask.Left)), "logged in the order they opened");
        }

        [Test]
        public void AnOpeningOnACubeExposesItAndOnOpenSpaceShortensTheDrive()
        {
            // The right cube of the middle row gets a way in of its own: it is reachable at once, straight off the road.
            Board b = B(3, 3, PocketCells, 2, OpenEdges.Bottom, OnCollect(5, Side.Right, 7));
            Assert.That(b.IsReachable(5), Is.False);
            Collect(b, 7);
            Assert.That((b.IsReachable(5), b.OpenSides(5)), Is.EqualTo((true, SideMask.Right)));
            RoadPathPlanner roads = RoadPathPlanner.ForBoard(b);
            TruckRoute route = roads.PlanTruck(5);
            Assert.That((route.WayInCell, route.WayInSide), Is.EqualTo((5, Side.Right)));
            Assert.That(route.Parking.X, Is.GreaterThan(roads.Center(5).X), "parked outside the field, beside it");
        }

        [Test]
        public void AKeyOpensItsOpeningsAfterItsLocks()
        {
            int[] cells = { 0, 0, 0, -1, 1, 0, 0, 0, 0 };
            var rules = new BoardRules(null, null, new[] { new KeyCube(7, 0) }, new[] { new KeyLock(4, 0) }, null,
                new[] { RoadOpening.OnKey(3, Side.Left, 0) });
            var b = new Board(3, 3, cells, 2, OpenEdges.Bottom, rules);
            b.Claim(7);
            Assert.That((b.RoadVersion, b.OpensUp(1)), Is.EqualTo((0, true)), "the key on its way: it will open the way to the locked cube");
            b.Eat(7);
            Assert.That((b.EarnedCount, b.OpenedCount, b.RoadVersion, b.IsOpen(3), b.IsReachable(4)), Is.EqualTo((1, 1, 1, true, true)));
        }

        [Test]
        public void AGateInTheOpeningStaysAWallUntilItsKey()
        {
            // The pocket is a gate: the opening gives it a way in, but it opens only with its key, and then at once.
            int[] cells = { 0, 0, 0, -1, 1, 0, 0, 0, 0 };
            var rules = new BoardRules(null, null, new[] { new KeyCube(8, 0) }, new[] { new KeyLock(3, 0) }, null,
                new[] { OnCollect(3, Side.Left, 7) });
            var b = new Board(3, 3, cells, 2, OpenEdges.Bottom, rules);
            Collect(b, 7);
            Assert.That((b.RoadVersion, b.OpenSides(3), b.IsGate(3), b.IsOpen(3)), Is.EqualTo((1, SideMask.Left, true, false)));
            Collect(b, 8);
            Assert.That((b.IsGate(3), b.IsOpen(3), b.IsReachable(0)), Is.EqualTo((false, true, true)));
        }

        [Test]
        public void OpeningIsDeterministicAndTheSameInEveryCopy()
        {
            Board b = B(3, 3, PocketCells, 2, OpenEdges.Bottom, OnCollect(3, Side.Left, 7));
            Board before = b.Copy();
            Collect(b, 7);
            Board after = b.Copy(), seen = b.CopyAsSeen();
            Assert.That((before.RoadVersion, before.IsOpen(3), after.RoadVersion, after.IsOpen(3), seen.IsRoadOpen(0)), Is.EqualTo((0, false, 1, true, true)));
            Collect(before, 7);
            for (int i = 0; i < 9; i++)
                Assert.That((before.IsOpen(i), before.OpenSides(i), before.IsReachable(i)), Is.EqualTo((b.IsOpen(i), b.OpenSides(i), b.IsReachable(i))), "cell " + i);
        }

        [Test]
        public void BadOpeningsAreRefused()
        {
            void Refused(string why, params RoadOpening[] roads) =>
                Assert.Throws<ArgumentException>(() => B(3, 3, PocketCells, 2, OpenEdges.Bottom, roads), why);
            Refused("outside", OnCollect(9, Side.Left, 7));
            Refused("not on that edge", OnCollect(4, Side.Left, 7));
            Refused("open from the start", OnCollect(7, Side.Bottom, 0));
            Refused("twice", OnCollect(3, Side.Left, 7), OnCollect(3, Side.Left, 8));
            Refused("no condition", new RoadOpening(3, Side.Left, -1, -1));
            Refused("two conditions", new RoadOpening(3, Side.Left, 7, 0));
            Refused("an empty cell to collect", OnCollect(0, Side.Left, 3));
            Refused("a key no cube holds", RoadOpening.OnKey(3, Side.Left, 0));
            Assert.Throws<ArgumentException>(() => new Board(3, 3, PocketCells, 2, OpenEdges.Bottom,
                new BoardRules(null, new[] { new IceCube(4, 1) }, null, null, null, new[] { OnCollect(3, Side.Left, 7) })), "not with ice");
            Assert.Throws<ArgumentException>(() => B(3, 3, PocketCells, 2, OpenEdges.Sides, OnCollect(3, Side.Left, 7)), "the sides are open already");
        }

        [Test]
        public void TheClassicBoardHasNoOpeningsAndItsEdgesAsBefore()
        {
            foreach (OpenEdges edges in new[] { OpenEdges.All, OpenEdges.Sides, OpenEdges.Bottom })
            {
                Board classic = new Board(3, 3, PocketCells, 2, edges), ruled = new Board(3, 3, PocketCells, 2, edges, BoardRules.Classic);
                Assert.That((classic.HasRoads, classic.RoadOpeningCount, classic.RoadVersion, classic.RoadOpenedCount), Is.EqualTo((false, 0, 0, 0)));
                for (int i = 0; i < 9; i++)
                    Assert.That(ruled.OpenSides(i), Is.EqualTo(classic.OpenSides(i)), $"{edges} cell {i}");
                Assert.That(RoadGeometry.Build(5, 4, edges).Select(p => (p.Kind, p.Rect, p.Opening)),
                    Is.EqualTo(RoadGeometry.Build(5, 4, edges, new RoadOpening[0]).Select(p => (p.Kind, p.Rect, p.Opening))), "no opening: the same road");
                Assert.That(RoadGeometry.Build(5, 4, edges).All(p => p.Opening == -1), Is.True);
            }
            Assert.That(BoardRules.Classic.Roads, Is.Empty);
        }

        [Test]
        public void TheWallIsCutWhereEachOpeningIs()
        {
            var openings = new[] { OnCollect(3, Side.Left, 7), OnCollect(5, Side.Right, 7), OnCollect(1, Side.Top, 7) };
            List<RoadPiece> classic = RoadGeometry.Build(3, 3, OpenEdges.Bottom), cut = RoadGeometry.Build(3, 3, OpenEdges.Bottom, openings);
            List<RoadPiece> walls = classic.Where(p => p.Kind == RoadPieceKind.Wall).ToList(), pieces = cut.Where(p => p.Kind == RoadPieceKind.Wall).ToList();
            Assert.That(pieces.Count, Is.EqualTo(walls.Count + 2 * 3), "each wall in three: before, the opening, after");
            Assert.That(pieces.Sum(p => p.Rect.Width * p.Rect.Height), Is.EqualTo(walls.Sum(p => p.Rect.Width * p.Rect.Height)).Within(1e-6), "the same wall, cut");
            Assert.That(cut.Where(p => p.Kind != RoadPieceKind.Wall).Select(p => p.Rect), Is.EqualTo(classic.Where(p => p.Kind != RoadPieceKind.Wall).Select(p => p.Rect)), "the road itself as before");
            var (cs, fx, fy, _) = RoadLayout.Geometry(3, 3);
            for (int k = 0; k < openings.Length; k++)
            {
                RoadPiece door = pieces.Single(p => p.Opening == k);
                RoadOpening o = openings[k];
                if (o.Side == Side.Top) Assert.That((door.Rect.XMin, door.Rect.XMax), Is.EqualTo((fx + cs, fx + 2 * cs)), "over its cell");
                else Assert.That((door.Rect.YMin, door.Rect.YMax), Is.EqualTo((fy + cs, fy + 2 * cs)), "beside its cell");
            }
        }

        static bool Near(PointD a, PointD b) => Math.Abs(a.X - b.X) < 1e-6 && Math.Abs(a.Y - b.Y) < 1e-6;

        // ---- the planner: kept plans and the network's version ----

        [Test]
        public void PlansAreKeptWhileTheNetworkStandsAndDroppedWhenItChanges()
        {
            Board b = B(3, 3, PocketCells, 2, OpenEdges.Bottom, OnCollect(3, Side.Left, 7));
            RoadPathPlanner roads = RoadPathPlanner.ForBoard(b);
            TruckRoute first = roads.PlanTruck(6);
            Assert.That((roads.PlanTruck(6), roads.CachedPlans), Is.EqualTo((first, 1)), "the same network: the same plan, kept");
            b.Claim(8);
            Assert.That(roads.PlanTruck(6), Is.SameAs(first), "a claim changes no road");
            b.Eat(8);
            Assert.That(roads.PlanTruck(6), Is.Not.SameAs(first), "a cell cleared: planned again");
            Assert.That(roads.CachedPlans, Is.EqualTo(2));
            TruckRoute before = roads.PlanTruck(0);
            Assert.That(roads.LastWayInCell, Is.EqualTo(-1), "the top corner: no way in yet");
            Collect(b, 7);
            TruckRoute after = roads.PlanTruck(0);
            Assert.That((before.RoadVersion, after.RoadVersion, after.WayInCell), Is.EqualTo((0, 1, 3)), "a new version: planned on it");
            Assert.That(roads.NetworkStamp, Is.EqualTo((b.Remaining, b.OpenedCount, 1)));
            Assert.That((roads.PlanTruck(0), roads.LastWayInCell, roads.LastWayInSide), Is.EqualTo((after, 3, Side.Left)), "kept, and said again");
        }

        // ---- the sample, played ----

        [Test]
        public void TheSampleIsValidSolvedWithoutBoostersAndWon()
        {
            LevelDefinition level = Sample();
            LevelReadResult read = LevelDefinitionReader.Read(File.ReadAllText(ProjectPaths.Of(SamplePath)));
            Assert.That(read.Warnings, Is.Empty);
            Assert.That((level.SchemaVersion, string.Join(",", level.Rules.Mechanics), level.Rules.Roads.Openings.Length), Is.EqualTo((2, Mechanics.RoadsName, 2)));
            Assert.That(MechanicCheck.Analyze(level).AllClear, Is.True);
            Assert.That(Enumerable.Range(0, 2).Any(MechanicCheck.Analyze(level).RoadNeverOpens), Is.False, "both open");
            SolveCheck check = GreedySolver.Check(level);
            Assert.That(check.Verdict, Is.EqualTo(SolveVerdict.Solved), "the greedy player, no boosters");
            Assert.That((check.Result.Ticks, check.Result.Taps), Is.EqualTo((level.DifficultyMetadata.Greedy.Ticks, level.DifficultyMetadata.Greedy.Taps)));
            Assert.That(RandomPlayer.WinRate(level), Is.EqualTo(level.DifficultyMetadata.WinRate));

            GameSession s = GameSession.For(level);
            var opened = new List<int>();
            s.RoadOpened += k => opened.Add(k);
            Assert.That(AutoPlayer.Play(s, Frame), Is.EqualTo(AutoPlayOutcome.Won));
            Assert.That(s.SlotBoostUsed || s.WildTrucksSent > 0 || s.ShufflesDone > 0, Is.False, "no boosters");
            Assert.That(opened, Is.EqualTo(new[] { 0, 1 }), "each opening once, the pocket first");
        }

        [Test]
        public void TheOpeningIsToldOnCollectionNotOnClaim()
        {
            GameSession s = GameSession.For(Sample());
            int told = 0;
            s.RoadOpened += k => told++;
            Board b = s.Game.Board;
            int f = 0;
            for (; f < 20_000 && !b.IsClaimed(PocketTrigger) && b.Cell(PocketTrigger) != Cells.Empty; f++)
            {
                AutoPlayer.Act(s);
                s.Advance(Frame);
            }
            Assert.That(b.IsClaimed(PocketTrigger), Is.True, "a truck is on its way for the cube that opens the pocket");
            Assert.That((told, b.RoadVersion, b.IsOpen(Pocket), b.OpenSides(Pocket)), Is.EqualTo((0, 0, false, SideMask.None)), "claimed: still walled");
            for (; f < 20_000 && b.Cell(PocketTrigger) != Cells.Empty; f++)
            {
                AutoPlayer.Act(s);
                s.Advance(Frame);
            }
            Assert.That((told, b.RoadVersion, b.IsOpen(Pocket), b.OpenSides(Pocket)), Is.EqualTo((1, 1, true, SideMask.Left)), "collected: open, told once");
        }

        [Test]
        public void TrucksAlreadySentKeepTheirRoutesAndNewOnesUseTheNewWay()
        {
            GameSession s = GameSession.For(Sample());
            var launched = new List<(TruckMotion truck, TruckRoute route, PointD[] path)>();
            s.TruckLaunched += t => launched.Add((t, t.Route, t.Route.Out.ToArray()));
            Board b = s.Game.Board;
            var before = new List<(TruckMotion truck, TruckRoute route, PointD[] path)>();
            int f = 0;
            for (; f < 20_000 && b.RoadVersion == 0; f++)
            {
                AutoPlayer.Act(s);
                s.Advance(Frame);
            }
            Assert.That(b.RoadVersion, Is.EqualTo(1));
            // Everything sent so far: on the road or still queued on the ramp, planned on version 0.
            foreach (TruckMotion t in s.Fleet.OnRoad) before.Add((t, t.Route, t.Route.Out.ToArray()));
            for (int lane = 0; lane < RoadLayout.LaneCount; lane++)
            {
                Queue<TruckMotion>.Enumerator q = s.Fleet.Queue(lane);
                while (q.MoveNext()) before.Add((q.Current, q.Current.Route, q.Current.Route.Out.ToArray()));
            }
            Assert.That(before, Is.Not.Empty, "trucks out when the way opened");
            Assert.That(before.All(t => t.route.RoadVersion == 0), Is.True);
            RoadPathPlanner roads = s.Roads;
            TruckRoute fresh = roads.PlanTruck(0);
            Assert.That((fresh.RoadVersion, fresh.WayInCell, fresh.WayInSide), Is.EqualTo((1, Pocket, Side.Left)), "a new truck for the top corner goes in by the pocket");

            Assert.That(AutoPlayer.Play(s, Frame), Is.EqualTo(AutoPlayOutcome.Won));
            foreach (var (truck, route, path) in before)
            {
                Assert.That(truck.Route, Is.SameAs(route), "the truck kept its route");
                Assert.That(truck.Route.Out.ToArray(), Is.EqualTo(path), "and every point of it");
                Assert.That(truck.State, Is.EqualTo(TruckState.Gone), "and drove it home");
            }
            Assert.That(launched.Where(t => !before.Any(o => o.truck == t.truck)).All(t => t.route.RoadVersion >= 1), Is.True, "every later truck on the new network");
        }

        /// <summary>The sample (null) and the game's own levels with roads (Task 60).</summary>
        static IEnumerable<TestCaseData> RoadLevels() => new[] { new TestCaseData((string)null) }
            .Concat(TestLevels.Cases(TestLevels.MechanicIds.Where(id => TestLevels.Content.Get(id).Rules.Has(Mechanics.RoadsName))));

        [TestCaseSource(nameof(RoadLevels))]
        public void NoTruckDrivesThroughAWallOrAFullCell(string levelId)
        {
            // Every reachable cube, every so often while the sample is played: the board says it is reachable, and the
            // planner finds a way in through an open side and open cells only.
            // Nobody listens for RoadOpened here: the session must still count the openings it tells (no endless loop).
            GameSession s = GameSession.For(levelId == null ? Sample() : TestLevels.Content.Get(levelId));
            int checkedRoutes = 0;
            s.TruckLaunched += t => checkedRoutes += Check(s, t.Route);
            int frame = 0;
            Assert.That(AutoPlayer.Play(s, Frame, afterFrame: x =>
            {
                if (frame++ % 3 != 0) return;
                Board b = x.Game.Board;
                for (int c = 0; c < b.ColorCount; c++)
                    foreach (int cell in b.ReachableCells(c))
                        checkedRoutes += Check(x, x.Roads.PlanTruck(cell));
            }), Is.EqualTo(AutoPlayOutcome.Won));
            Assert.That(checkedRoutes, Is.GreaterThan(200));
        }

        static int Check(GameSession s, TruckRoute route)
        {
            Board b = s.Game.Board;
            RoadPathPlanner roads = s.Roads;
            Assert.That(route.WayInCell, Is.GreaterThanOrEqualTo(0), "a way in for cube " + route.Target);
            Assert.That(b.OpenSides(route.WayInCell) & Mask(route.WayInSide), Is.Not.EqualTo(SideMask.None), $"cube {route.Target}: in through an open side");
            Assert.That(route.WayInCell == route.Target || b.IsOpen(route.WayInCell), Is.True, "in at an open cell or the cube itself");
            Assert.That(route.RoadVersion, Is.LessThanOrEqualTo(b.RoadVersion));
            foreach (PointD p in route.Out)
            {
                int x = (int)Math.Floor((p.X - roads.FieldX) / roads.CellSize), y = (int)Math.Floor((p.Y - roads.FieldY) / roads.CellSize);
                if (x < 0 || y < 0 || x >= b.Width || y >= b.Height) continue;
                int cell = y * b.Width + x;
                Assert.That(b.IsOpen(cell), Is.True, $"cube {route.Target}: through cell {cell}, which is open");
            }
            return 1;
        }

        static SideMask Mask(Side s) => s == Side.Bottom ? SideMask.Bottom : s == Side.Left ? SideMask.Left : s == Side.Right ? SideMask.Right : SideMask.Top;

        [Test]
        public void ItPlaysTheSameEveryRunAndAtThreeTimesSpeed()
        {
            List<int> Run(int speed)
            {
                GameSession s = GameSession.For(Sample());
                s.SetSpeed(speed);
                var told = new List<int>();
                s.RoadOpened += k => told.Add(k * 1000 + s.Game.Board.Remaining);
                Assert.That(AutoPlayer.Play(s, Frame), Is.EqualTo(AutoPlayOutcome.Won), "at " + speed + "x");
                return told;
            }
            List<int> once = Run(1), again = Run(1), fast = Run(3), fastAgain = Run(3);
            Assert.That(again, Is.EqualTo(once), "deterministic at 1x");
            Assert.That(fastAgain, Is.EqualTo(fast), "deterministic at 3x");
            Assert.That(fast.Select(t => t / 1000), Is.EqualTo(once.Select(t => t / 1000)), "the same openings in the same order");
        }

        [Test]
        public void UndoAndRestartBringTheWallsBack()
        {
            GameSession s = GameSession.For(Sample());
            SessionCheckpoint start = SessionCheckpoint.Of(s);
            for (int f = 0; f < 20_000 && s.Game.Board.RoadVersion == 0; f++)
            {
                AutoPlayer.Act(s);
                s.Advance(Frame);
            }
            SessionCheckpoint mid = SessionCheckpoint.Of(s);

            GameSession back = start.Restore();
            Board b = back.Game.Board;
            Assert.That((b.RoadVersion, b.IsRoadOpen(0), b.IsOpen(Pocket), b.OpenSides(Pocket), back.Roads.RoadVersion), Is.EqualTo((0, false, false, SideMask.None, 0)));
            back.Roads.PlanTruck(0);
            Assert.That(back.Roads.LastWayInCell, Is.EqualTo(-1), "no way in by the pocket after the undo");

            GameSession resumed = mid.Restore();
            Assert.That((resumed.Game.Board.RoadVersion, resumed.Game.Board.IsOpen(Pocket)), Is.EqualTo((1, true)));
            int later = 0;
            resumed.RoadOpened += k => later += k == 0 ? 100 : 1;
            Assert.That(AutoPlayer.Play(resumed, Frame), Is.EqualTo(AutoPlayOutcome.Won));
            Assert.That(later, Is.EqualTo(1), "the pocket's opening is not told again; the other one is, once");

            int fresh = 0;
            back.RoadOpened += k => fresh++;
            Assert.That(AutoPlayer.Play(back, Frame), Is.EqualTo(AutoPlayOutcome.Won));
            Assert.That(fresh, Is.EqualTo(2), "from the start again: both");
        }

        [Test]
        public void TheHintAndTheSolverPlayOnTheNetworkAsItIs()
        {
            LevelDefinition level = Sample();
            GameSession s = GameSession.For(level);
            Assert.That(HintSearch.For(s).Kind, Is.EqualTo(HintKind.Tap));
            Board seen = s.Game.Board.CopyAsSeen();
            Assert.That((seen.HasRoads, seen.RoadOpeningCount, seen.RoadVersion), Is.EqualTo((true, 2, 0)), "the hint's board has the openings");
            // The solvers play the level's game, openings and all: its board waits for the collection like the session's.
            GameEngine game = level.CreateGame();
            Assert.That((game.Board.HasRoads, game.Board.RoadOpeningCount, game.Board.RoadVersion), Is.EqualTo((true, 2, 0)));
            Assert.That(GreedySolver.Check(level).Verdict, Is.EqualTo(SolveVerdict.Solved));
            // Mid-game, after the pocket opened: the hint is planned on the session's board as it is now.
            for (int f = 0; f < 20_000 && s.Game.Board.RoadVersion == 0; f++)
            {
                AutoPlayer.Act(s);
                s.Advance(Frame);
            }
            Board now = s.Game.Board.CopyAsSeen();
            Assert.That((now.RoadVersion, now.IsRoadOpen(0), now.OpenSides(Pocket)), Is.EqualTo((1, true, SideMask.Left)));
            Assert.That(HintSearch.For(s).Kind, Is.Not.EqualTo(HintKind.NoMove), "a hint on the opened network");
        }

        // ---- validation ----

        [TestCase("{ \"cell\": 15, \"side\": \"left\", \"collect\": 45 }", "ROAD_CELL", "/rules/roads/openings/2/cell")]
        [TestCase("{ \"cell\": 14, \"side\": \"left\", \"collect\": 44 }", "DUPLICATE_ROAD", "/rules/roads/openings/2")]
        [TestCase("{ \"cell\": 42, \"side\": \"bottom\", \"collect\": 44 }", "ROAD_ALREADY_OPEN", "/rules/roads/openings/2/side")]
        [TestCase("{ \"cell\": 7, \"side\": \"left\" }", "ROAD_CONDITION", "/rules/roads/openings/2")]
        [TestCase("{ \"cell\": 7, \"side\": \"left\", \"collect\": 44, \"key\": \"gold\" }", "ROAD_CONDITION", "/rules/roads/openings/2")]
        [TestCase("{ \"cell\": 7, \"side\": \"left\", \"collect\": 8 }", "ROAD_COLLECT_CELL", "/rules/roads/openings/2/collect")]
        [TestCase("{ \"cell\": 7, \"side\": \"left\", \"key\": \"gold\" }", "ROAD_UNKNOWN_KEY", "/rules/roads/openings/2/key")]
        [TestCase("{ \"cell\": 7, \"side\": \"west\", \"collect\": 44 }", "INVALID_VALUE", "/rules/roads/openings/2/side")]
        public void BadOpeningsAreReported(string extra, string code, string path)
        {
            string text = File.ReadAllText(ProjectPaths.Of(SamplePath));
            string bad = text.Replace("{ \"cell\": 13, \"side\": \"right\", \"collect\": 21 }",
                "{ \"cell\": 13, \"side\": \"right\", \"collect\": 21 },\n        " + extra);
            Assert.That(bad, Is.Not.EqualTo(text));
            LevelReadResult r = LevelDefinitionReader.Read(bad);
            Assert.That(r.Errors.Select(e => (e.Code, e.Path)), Is.EqualTo(new[] { (code, path) }), r.Describe());
        }

        [Test]
        public void AnOpeningWaitingForAKeyNeverEarnedIsReported()
        {
            // The key cube locked by its own key: neither it nor the opening waiting for its key ever opens.
            string text = File.ReadAllText(ProjectPaths.Of(SamplePath))
                .Replace("\"mechanics\": [\"roads\"],", "\"mechanics\": [\"keys\", \"roads\"],\n    \"keys\": { \"cubes\": [ { \"cell\": 24, \"key\": \"gold\" } ], \"locks\": [ { \"cell\": 24, \"key\": \"gold\" } ] },")
                .Replace("{ \"cell\": 13, \"side\": \"right\", \"collect\": 21 }", "{ \"cell\": 13, \"side\": \"right\", \"key\": \"gold\" }");
            LevelReadResult r = LevelDefinitionReader.Read(text);
            Assert.That(r.Errors.Select(e => (e.Code, e.Path)), Is.EqualTo(new[]
            {
                (IssueCodes.RoadNeverOpens, "/rules/roads/openings/1"),
                (IssueCodes.KeyNeverCollected, "/rules/keys/cubes/0"),
                (IssueCodes.LockNeverOpens, "/rules/keys/locks/0"),
            }), r.Describe());
        }

        [Test]
        public void RoadsCombineWithKeysOnly()
        {
            Assert.That(Mechanics.CanCombine(Mechanics.KeysName, Mechanics.RoadsName), Is.True);
            Assert.That(Mechanics.CanCombine(Mechanics.RoadsName, Mechanics.KeysName), Is.True);
            foreach (MechanicDefinition other in Mechanics.All.Where(m => m.Name != Mechanics.KeysName))
                Assert.That(Mechanics.CanCombine(Mechanics.RoadsName, other.Name), Is.False, other.Name);
            string text = File.ReadAllText(ProjectPaths.Of(SamplePath))
                .Replace("\"mechanics\": [\"roads\"],", "\"mechanics\": [\"roads\", \"ice\"],\n    \"ice\": { \"cubes\": [ { \"cell\": 44, \"layers\": 1 } ] },");
            LevelReadResult r = LevelDefinitionReader.Read(text);
            Assert.That(r.Errors.Select(e => (e.Code, e.Path)), Is.EqualTo(new[] { (IssueCodes.MechanicsNotCombinable, "/rules/mechanics/1") }), r.Describe());

            // With keys: one opening waits for the key, which is reachable only once the other opening has opened.
            string keyed = File.ReadAllText(ProjectPaths.Of(SamplePath))
                .Replace("\"mechanics\": [\"roads\"],", "\"mechanics\": [\"keys\", \"roads\"],\n    \"keys\": { \"cubes\": [ { \"cell\": 21, \"key\": \"gold\" } ], \"locks\": [ { \"cell\": 1, \"key\": \"gold\" } ] },")
                .Replace("{ \"cell\": 13, \"side\": \"right\", \"collect\": 21 }", "{ \"cell\": 13, \"side\": \"right\", \"key\": \"gold\" }");
            LevelReadResult k = LevelDefinitionReader.Read(keyed);
            Assert.That(k.Ok, Is.True, k.Describe());
            Board b = k.Level.CreateBoard();
            Assert.That((b.HasKeys, b.HasRoads, b.RoadOpeningAt(1).Key, b.RoadOpeningAt(1).CollectCell), Is.EqualTo((true, true, 0, -1)));
            Assert.That(MechanicCheck.Analyze(k.Level).AllClear, Is.True);
        }

        [Test]
        public void TheWriterRoundTripsOpenings()
        {
            string text = File.ReadAllText(ProjectPaths.Of(SamplePath));
            Assert.That(LevelDefinitionWriter.ToJson(Sample()), Is.EqualTo(text.Replace("\r\n", "\n")), "the sample is written as the writer writes");
            LevelDefinition copy = Sample().DeepCopy();
            copy.Rules.Roads.Openings[0].Collect = 44;
            Assert.That(Sample().Rules.Roads.Openings[0].Collect, Is.EqualTo(PocketTrigger), "a deep copy shares nothing");
            Assert.That(copy.ToBoardRules().Roads.Select(o => (o.Cell, o.Side, o.CollectCell, o.Key)),
                Is.EqualTo(new[] { (Pocket, Side.Left, 44, -1), (RightDoor, Side.Right, RightTrigger, -1) }));
            LevelDefinition keyed = Sample().DeepCopy();
            keyed.Rules.Roads.Openings[1] = new RoadOpeningDefinition(RightDoor, Side.Right, null, "gold");
            LevelReadResult again = LevelDefinitionReader.Read(LevelDefinitionWriter.ToJson(keyed));
            Assert.That(again.Errors.Select(e => e.Code), Is.EqualTo(new[] { IssueCodes.RoadUnknownKey }), "written with its key, read back");
            Assert.That(keyed.ToBoardRules().Roads[1].Key, Is.EqualTo(-1), "a key no cube holds: refused by the board");
        }

        // ---- authoring and the look ----

        [Test]
        public void TheDraftAuthorsOpenings()
        {
            LevelDraft d = LevelDraft.FromDefinition(Sample());
            Assert.That((d.HasRoads, d.HasMechanics, d.RoadOpenings.Count), Is.EqualTo((true, true, 2)));
            Assert.That(d.RoadAt(0, 2, Side.Left).Collect, Is.EqualTo(PocketTrigger));
            Assert.That(d.SetRoadOnCollect(0, 1, Side.Left, 3, 6), Is.True, "another opening above it");
            Assert.That(d.SetRoadOnCollect(0, 1, Side.Left, 3, 6), Is.False, "no change");
            Assert.That(d.SetRoadOnCollect(3, 3, Side.Left, 3, 6), Is.False, "not on the edge");
            Assert.That(d.SetRoadOnCollect(3, 6, Side.Bottom, 3, 6), Is.False, "open from the start");
            Assert.That(d.SetRoadOnCollect(0, 1, Side.Left, 0, 1), Is.False, "an empty cell to collect");
            Assert.That(d.SetRoadOnKey(0, 1, Side.Left, "Gold"), Is.False, "not a key name");
            Assert.That(d.SetUnder(2, 1, 1), Is.False, "not combined with stacks");
            Assert.That(d.SetIce(2, 1, 1), Is.False, "nor ice");
            Assert.That(d.SetMystery(2, 1, MysteryReveal.Exposed), Is.False, "nor mystery");
            LevelDefinition level = d.ToDefinition();
            Assert.That((level.SchemaVersion, string.Join(",", level.Rules.Mechanics), level.Rules.Roads.Openings.Length), Is.EqualTo((2, Mechanics.RoadsName, 3)));
            Assert.That(d.Problems(), Is.Empty, string.Join("; ", d.Problems()));

            Assert.That(d.SetKey(3, 3, "gold"), Is.True, "keys combine");
            Assert.That(d.SetLock(3, 2, "gold"), Is.True);
            Assert.That(d.SetRoadOnKey(0, 1, Side.Left, "gold"), Is.True, "the condition replaced");
            level = d.ToDefinition();
            Assert.That(level.Rules.Mechanics, Is.EqualTo(new[] { Mechanics.KeysName, Mechanics.RoadsName }));
            Assert.That(level.Rules.Roads.Openings[2].Key, Is.EqualTo("gold"));
            Assert.That(LevelDefinitionReader.Read(LevelDefinitionWriter.ToJson(level)).Ok, Is.True);
            Assert.That(d.ClearRoad(0, 1, Side.Left), Is.True);
            Assert.That((d.ClearRoad(0, 1, Side.Left), d.RoadOpenings.Count), Is.EqualTo((false, 2)));
        }

        [Test]
        public void ThePreviewMarksTheOpenings()
        {
            LevelDefinition level = Sample();
            Assert.That(LevelPreview.Describe(level), Does.EndWith(" · 2 ROADS"));
            LevelDefinition walled = level.DeepCopy();
            walled.Rules.Roads.Openings = walled.Rules.Roads.Openings.Take(1).ToArray();
            Assert.That(LevelPreview.Render(level).Rgba, Is.Not.EqualTo(LevelPreview.Render(walled).Rgba), "each opening drawn");
        }

        [Test]
        public void TheWallSinksAndReducedMotionTakesItAtOnce()
        {
            Assert.That(RoadOpeningLook.Sink(0, false), Is.EqualTo(0));
            Assert.That(RoadOpeningLook.Sink(1, false), Is.EqualTo(1));
            Assert.That(RoadOpeningLook.Sink(0.5, false), Is.LessThan(0.5), "slowly at first");
            Assert.That(RoadOpeningLook.Sink(2, false), Is.EqualTo(1));
            Assert.That((RoadOpeningLook.Sink(0, true), RoadOpeningLook.Sink(0.01, true)), Is.EqualTo((0.0, 1.0)));
            Assert.That(RoadOpeningLook.HeightLeft(8, 0.25), Is.EqualTo(6).Within(1e-9));
            Assert.Throws<ArgumentOutOfRangeException>(() => RoadOpeningLook.Sink(double.NaN, false));
        }
    }
}
