using System;
using System.Collections.Generic;
using CubeHaul.Domain;
using CubeHaul.Levels.Generation;

namespace CubeHaul.Gameplay.Roads
{
    /// <summary>
    /// Truck routes (Task 13, docs/ROADS.md): a port of cube-hunt's RoadMap (src/view/roads.ts @ 559dfd9). From where a
    /// ramp lane meets the road, along the road that circles the field (the short way round), in through an open edge of
    /// the board, then through cleared, open cells only, to park next to the target cube: on the cell beside it, or for a
    /// cube on an open edge, just outside the field facing it. Never through a closed edge, never across a cube still on
    /// the board (a claimed one included). Works in design units; <see cref="BoardCoordinateMapper"/> takes points to
    /// the 3D world.
    ///
    /// Same numbers as TypeScript: the breadth-first search visits neighbours and open sides in RoadMap's order and keeps
    /// the first of equal costs, so ties resolve identically. Buffers are reused: routing allocates nothing but the
    /// caller's output list growing.
    ///
    /// The network can grow during play (Task 47): cubes collected and gates opened clear cells, road openings add ways
    /// in. The planner reads the board live, so every new plan is on the network as it is now; a truck keeps the route it
    /// was given (ways only ever get added, so it stays drivable). <see cref="PlanTruck"/> keeps its plans while the
    /// network is unchanged (<see cref="NetworkStamp"/>) and drops them all the moment it changes.
    /// </summary>
    public sealed class RoadPathPlanner
    {
        static readonly Side[] SideOrder = { Side.Bottom, Side.Left, Side.Right, Side.Top }; // Board.openSides order

        readonly Board board;
        readonly int[] dist, toward, queue;
        readonly int[] neighbors = new int[4];
        readonly (PointD p, double t)[] corners = new (PointD, double)[4];
        readonly List<(PointD p, double d, int k)> passed = new List<(PointD, double, int)>(4);
        readonly Dictionary<int, TruckRoute> plans = new Dictionary<int, TruckRoute>();
        (int remaining, int locksOpened, int roadVersion) plansStamp = (-1, -1, -1);

        /// <param name="fieldX">Left of the cell grid, design units.</param>
        /// <param name="fieldY">Top of the cell grid, design units.</param>
        /// <param name="cellSize">Side of a cell, design units.</param>
        /// <param name="ring">The road's center line: a rectangle around the field.</param>
        /// <param name="entry">Where the driveway from the ramp meets the road (default for <see cref="Route"/>).</param>
        public RoadPathPlanner(Board board, double fieldX, double fieldY, double cellSize, RoadRing ring, PointD entry)
        {
            this.board = board ?? throw new ArgumentNullException(nameof(board));
            FieldX = fieldX;
            FieldY = fieldY;
            CellSize = cellSize;
            Ring = ring;
            Entry = entry;
            dist = new int[board.CellCount];
            toward = new int[board.CellCount];
            queue = new int[board.CellCount];
            corners[0] = (new PointD(ring.X0, ring.Y0), 0);
            corners[1] = (new PointD(ring.X1, ring.Y0), ring.Width);
            corners[2] = (new PointD(ring.X1, ring.Y1), ring.Width + ring.Height);
            corners[3] = (new PointD(ring.X0, ring.Y1), 2 * ring.Width + ring.Height);
        }

        /// <summary>The planner with main.ts's geometry for this board (RoadLayout).</summary>
        public static RoadPathPlanner ForBoard(Board board)
        {
            var (cs, fx, fy, ring) = RoadLayout.Geometry(board.Width, board.Height);
            return new RoadPathPlanner(board, fx, fy, cs, ring, RoadLayout.LaneEntry(ring, 1));
        }

        public Board Board => board;
        public double FieldX { get; }
        public double FieldY { get; }
        public double CellSize { get; }
        public RoadRing Ring { get; }
        public PointD Entry { get; }

        /// <summary>The board's road network version (<see cref="Domain.Board.RoadVersion"/>): ways in opened so far.</summary>
        public int RoadVersion => board.RoadVersion;

        /// <summary>
        /// What the drivable network depends on: cubes left (a collection clears a cell), locks opened (a gate clears one)
        /// and the road version (an opening adds a way in). Each only ever moves one way, so an unchanged stamp means an
        /// unchanged network.
        /// </summary>
        public (int remaining, int locksOpened, int roadVersion) NetworkStamp => (board.Remaining, board.OpenedCount, board.RoadVersion);

        /// <summary>Plans answered from the cache since the planner was made (tests, profiling).</summary>
        public int CachedPlans { get; private set; }

        /// <summary>Plans kept for the current network.</summary>
        public int CachedCount => plans.Count;

        /// <summary>After a route: the cell where the truck left the road, and through which open side.</summary>
        public int LastWayInCell { get; private set; } = -1;
        public Side LastWayInSide { get; private set; }

        public PointD Center(int i) =>
            new PointD(FieldX + (i % board.Width + 0.5) * CellSize, FieldY + (i / board.Width + 0.5) * CellSize);

        /// <summary>Where a truck parks to load a cube on an open edge: one cell outside it, touching it.</summary>
        public PointD Beside(int i, Side side)
        {
            PointD c = Center(i);
            switch (side)
            {
                case Side.Top: return new PointD(c.X, c.Y - CellSize);
                case Side.Bottom: return new PointD(c.X, c.Y + CellSize);
                case Side.Left: return new PointD(c.X - CellSize, c.Y);
                default: return new PointD(c.X + CellSize, c.Y);
            }
        }

        /// <summary>The point on the road straight out from a cell on the given board side.</summary>
        public PointD RoadPoint(int i, Side side)
        {
            PointD c = Center(i);
            switch (side)
            {
                case Side.Top: return new PointD(c.X, Ring.Y0);
                case Side.Bottom: return new PointD(c.X, Ring.Y1);
                case Side.Left: return new PointD(Ring.X0, c.Y);
                default: return new PointD(Ring.X1, c.Y);
            }
        }

        double Perimeter => Ring.Perimeter;

        /// <summary>Distance along the road, clockwise from the top-left corner, of a point on it (RoadMap.along).</summary>
        double Along(PointD p)
        {
            const double eps = 0.5;
            RoadRing r = Ring;
            if (Math.Abs(p.Y - r.Y0) < eps) return p.X - r.X0;
            if (Math.Abs(p.X - r.X1) < eps) return r.Width + (p.Y - r.Y0);
            if (Math.Abs(p.Y - r.Y1) < eps) return r.Width + r.Height + (r.X1 - p.X);
            return 2 * r.Width + r.Height + (r.Y1 - p.Y);
        }

        /// <summary>Shortest distance along the road between two points on it.</summary>
        public double RoadDistance(PointD a, PointD b)
        {
            double d = Math.Abs(Along(a) - Along(b));
            return Math.Min(d, Perimeter - d);
        }

        /// <summary>Waypoints driving the short way round from a to b: the corners passed, then b (a excluded).</summary>
        public void RoadPath(PointD a, PointD b, List<PointD> output)
        {
            double P = Perimeter;
            double ta = Along(a);
            double forward = (Along(b) - ta + P) % P;
            bool clockwise = forward <= P - forward;
            double limit = clockwise ? forward : P - forward;
            passed.Clear();
            for (int k = 0; k < 4; k++)
            {
                double d = clockwise ? (corners[k].t - ta + P) % P : (ta - corners[k].t + P) % P;
                if (d > 0.5 && d < limit - 0.5) passed.Add((corners[k].p, d, k));
            }
            // Stable sort by distance (JavaScript's sort is stable): ties keep corner order.
            for (int i = 1; i < passed.Count; i++)
            {
                var x = passed[i];
                int j = i - 1;
                while (j >= 0 && passed[j].d > x.d)
                {
                    passed[j + 1] = passed[j];
                    j--;
                }
                passed[j + 1] = x;
            }
            foreach (var c in passed) output.Add(c.p);
            output.Add(b);
        }

        /// <summary>Route from the default entry to where a truck parks to load cell t (RoadMap.route).</summary>
        public List<PointD> Route(int target)
        {
            var path = new List<PointD>();
            RouteFrom(target, Entry, path);
            return path;
        }

        /// <summary>
        /// RoadMap.routeFrom: the route from <paramref name="entry"/> (a point on the road) to where a truck parks to load
        /// <paramref name="target"/>, written to <paramref name="path"/> (cleared first; the entry is its first point,
        /// the parking point its last). Returns the drive's cost: its length plus one cell (the last step to the cube).
        /// </summary>
        public double RouteFrom(int target, PointD entry, List<PointD> path)
        {
            if (path == null) throw new ArgumentNullException(nameof(path));
            if (target < 0 || target >= board.CellCount) throw new ArgumentOutOfRangeException(nameof(target));
            path.Clear();
            for (int i = 0; i < dist.Length; i++)
            {
                dist[i] = -1;
                toward[i] = -1;
            }
            dist[target] = 0;
            int head = 0, tail = 0;
            queue[tail++] = target;
            int bestCell = -1;
            Side bestSide = Side.Bottom;
            PointD bestRoad = default;
            double bestCost = 0;
            while (head < tail)
            {
                int u = queue[head++];
                PointD c = Center(u);
                SideMask open = board.OpenSides(u);
                foreach (Side side in SideOrder)
                {
                    if ((open & Mask(side)) == 0) continue;
                    PointD road = RoadPoint(u, side);
                    double cost = dist[u] * CellSize + Hypot(road.X - c.X, road.Y - c.Y) + RoadDistance(entry, road);
                    if (bestCell < 0 || cost < bestCost)
                    {
                        bestCell = u;
                        bestSide = side;
                        bestRoad = road;
                        bestCost = cost;
                    }
                }
                int n = board.Neighbors(u, neighbors);
                for (int k = 0; k < n; k++)
                {
                    int m = neighbors[k];
                    if (dist[m] >= 0 || !board.IsOpen(m)) continue;
                    dist[m] = dist[u] + 1;
                    toward[m] = u;
                    queue[tail++] = m;
                }
            }
            if (bestCell < 0)
            {
                // Unreachable by road; cannot happen for a reachable cube (TypeScript drives straight there).
                LastWayInCell = -1;
                PointD c = Center(target);
                path.Add(entry);
                path.Add(c);
                return Hypot(c.X - entry.X, c.Y - entry.Y);
            }
            LastWayInCell = bestCell;
            LastWayInSide = bestSide;
            path.Add(entry);
            RoadPath(entry, bestRoad, path);
            for (int u = bestCell; u != target; u = toward[u]) path.Add(Center(u));
            // A cube on the edge itself: leave the road and pull up right next to it.
            if (bestCell == target) path.Add(Beside(target, bestSide));
            return bestCost;
        }

        /// <summary>
        /// main.ts sendTruck: the ramp lane whose route is strictly cheapest (the first on ties), its route out and the
        /// way home (the route back without its parking point, then down the lane into the tunnel).
        /// </summary>
        public TruckRoute PlanTruck(int target)
        {
            var stamp = NetworkStamp;
            if (stamp != plansStamp)
            {
                plans.Clear();
                plansStamp = stamp;
            }
            else if (plans.TryGetValue(target, out TruckRoute kept))
            {
                CachedPlans++;
                LastWayInCell = kept.WayInCell;
                LastWayInSide = kept.WayInSide;
                return kept;
            }
            TruckRoute plan = Plan(target);
            plans[target] = plan;
            return plan;
        }

        TruckRoute Plan(int target)
        {
            var best = new List<PointD>();
            var tryPath = new List<PointD>();
            double bestCost = double.PositiveInfinity;
            int lane = 0;
            for (int k = 0; k < RoadLayout.LaneCount; k++)
            {
                double cost = RouteFrom(target, RoadLayout.LaneEntry(Ring, k), tryPath);
                if (cost < bestCost)
                {
                    bestCost = cost;
                    lane = k;
                    best.Clear();
                    best.AddRange(tryPath);
                }
            }
            RouteFrom(target, RoadLayout.LaneEntry(Ring, lane), tryPath); // leaves LastWayIn* describing the chosen route
            PointD start = RoadLayout.TunnelStart(lane);
            var home = new List<PointD>(best.Count);
            for (int i = best.Count - 2; i >= 0; i--) home.Add(best[i]);
            home.Add(start);
            return new TruckRoute(target, lane, start, best, home, bestCost, LastWayInCell, LastWayInSide, board.RoadVersion);
        }

        /// <summary>
        /// A big truck's next leg (Task 48, docs/ROADS.md): from where it is parked now (<paramref name="from"/>'s parking
        /// point, its last cube just collected) to where a truck parks to load <paramref name="target"/>. Of two safe ways
        /// it takes the shorter (the field way on a tie): through the field, over open cells only, to the parking cell a
        /// fresh truck would use; or back out the way it came to the road, along the road the short way round, and in as a
        /// fresh truck would. Either way it ends where <see cref="PlanTruck"/>'s plan for the target parks, so the way
        /// home is that plan's. Never through a closed side or a cube still on the board.
        /// </summary>
        public TruckRoute PlanLeg(TruckRoute from, int target)
        {
            if (from == null) throw new ArgumentNullException(nameof(from));
            if (target < 0 || target >= board.CellCount) throw new ArgumentOutOfRangeException(nameof(target));
            TruckRoute plan = PlanTruck(target);
            PointD at = from.Parking;
            var path = new List<PointD> { at };
            if (plan.WayInCell < 0 || from.WayInCell < 0)
            {
                // No road to it (cannot happen for a reachable cube): as Plan's fallback, straight there.
                path.Add(plan.Parking);
                return Leg(plan, path, Hypot(plan.Parking.X - at.X, plan.Parking.Y - at.Y));
            }

            // Back out the way it came (its way home) to the road...
            PointD exit = RoadPoint(from.WayInCell, from.WayInSide);
            var road = new List<PointD>();
            double roadCost = 0;
            PointD last = at;
            foreach (PointD p in from.Home)
            {
                road.Add(p);
                roadCost += Hypot(p.X - last.X, p.Y - last.Y);
                last = p;
                if (Same(p, exit)) break;
            }
            // ... round to where the plan leaves the road, then in as the plan goes.
            PointD wayIn = RoadPoint(plan.WayInCell, plan.WayInSide);
            int inAt = 0;
            while (inAt < plan.Out.Count && !Same(plan.Out[inAt], wayIn)) inAt++;
            if (!Same(last, wayIn))
            {
                int before = road.Count;
                RoadPath(last, wayIn, road);
                for (int i = before; i < road.Count; i++)
                {
                    roadCost += Hypot(road[i].X - last.X, road[i].Y - last.Y);
                    last = road[i];
                }
            }
            for (int i = inAt + 1; i < plan.Out.Count; i++)
            {
                roadCost += Hypot(plan.Out[i].X - last.X, plan.Out[i].Y - last.Y);
                last = plan.Out[i];
                road.Add(last);
            }

            // Through the field: from its parking cell to the plan's, over open cells.
            int here = CellAt(at), there = CellAt(plan.Parking);
            if (here >= 0 && there >= 0 && board.IsOpen(here) && board.IsOpen(there) && FieldSteps(there, here) is int steps &&
                steps * CellSize <= roadCost)
            {
                for (int u = here; u != there;)
                {
                    u = toward[u];
                    path.Add(Center(u));
                }
                if (!Same(path[path.Count - 1], plan.Parking)) path.Add(plan.Parking);
                return Leg(plan, path, steps * CellSize);
            }
            path.AddRange(road);
            return Leg(plan, path, roadCost);
        }

        TruckRoute Leg(TruckRoute plan, List<PointD> path, double cost) =>
            new TruckRoute(plan.Target, plan.Lane, plan.Start, path, plan.Home, cost, plan.WayInCell, plan.WayInSide, board.RoadVersion);

        /// <summary>The cell a point of the field is in, or -1 outside it.</summary>
        int CellAt(PointD p)
        {
            int x = (int)Math.Floor((p.X - FieldX) / CellSize), y = (int)Math.Floor((p.Y - FieldY) / CellSize);
            return x < 0 || y < 0 || x >= board.Width || y >= board.Height ? -1 : y * board.Width + x;
        }

        /// <summary>
        /// Breadth-first over open cells from <paramref name="to"/>: the steps from <paramref name="from"/> to it, or null;
        /// <c>toward</c> then leads from <paramref name="from"/> to <paramref name="to"/>.
        /// </summary>
        int? FieldSteps(int to, int from)
        {
            for (int i = 0; i < dist.Length; i++)
            {
                dist[i] = -1;
                toward[i] = -1;
            }
            dist[to] = 0;
            int head = 0, tail = 0;
            queue[tail++] = to;
            while (head < tail)
            {
                int u = queue[head++];
                if (u == from) return dist[u];
                int n = board.Neighbors(u, neighbors);
                for (int k = 0; k < n; k++)
                {
                    int m = neighbors[k];
                    if (dist[m] >= 0 || !board.IsOpen(m)) continue;
                    dist[m] = dist[u] + 1;
                    toward[m] = u;
                    queue[tail++] = m;
                }
            }
            return null;
        }

        static bool Same(PointD a, PointD b) => Math.Abs(a.X - b.X) < 1e-6 && Math.Abs(a.Y - b.Y) < 1e-6;

        static SideMask Mask(Side s)
        {
            switch (s)
            {
                case Side.Bottom: return SideMask.Bottom;
                case Side.Left: return SideMask.Left;
                case Side.Right: return SideMask.Right;
                default: return SideMask.Top;
            }
        }

        /// <summary>JavaScript Math.hypot (V8's algorithm; plain Sqrt(x² + y²) differs in the last bit).</summary>
        static double Hypot(double x, double y) => JsMath.Hypot(x, y);
    }

    /// <summary>A truck's trip (main.ts sendTruck and the "home" leg).</summary>
    public sealed class TruckRoute
    {
        public TruckRoute(int target, int lane, PointD start, IReadOnlyList<PointD> outward, IReadOnlyList<PointD> home, double cost, int wayInCell, Side wayInSide,
            int roadVersion = 0)
        {
            RoadVersion = roadVersion;
            Target = target;
            Lane = lane;
            Start = start;
            Out = outward;
            Home = home;
            Cost = cost;
            WayInCell = wayInCell;
            WayInSide = wayInSide;
        }

        public int Target { get; }
        /// <summary>Ramp lane, 0..2 (RoadLayout.LaneOffsets).</summary>
        public int Lane { get; }
        /// <summary>Where the truck comes up out of the tunnel and goes back down.</summary>
        public PointD Start { get; }
        /// <summary>From the lane's point on the road to the parking point (the truck drives Start → Out[0] → …).</summary>
        public IReadOnlyList<PointD> Out { get; }
        /// <summary>Back the way it came, then down to <see cref="Start"/>.</summary>
        public IReadOnlyList<PointD> Home { get; }
        public double Cost { get; }
        /// <summary>The cell where it leaves the road (on the field's boundary) and the open side it crosses.</summary>
        public int WayInCell { get; }
        public Side WayInSide { get; }
        /// <summary>The road network version it was planned on (Task 47); the truck keeps this route whatever opens later.</summary>
        public int RoadVersion { get; }
        public PointD Parking => Out[Out.Count - 1];
    }
}
