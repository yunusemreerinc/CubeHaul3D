using System;
using System.Collections.Generic;
using CubeHaul.Gameplay.Roads;
using CubeHaul.Levels.Generation;

namespace CubeHaul.Gameplay.Trucks
{
    /// <summary>Where a truck is in its trip (main.ts Car.state, plus the time before it leaves the tunnel).</summary>
    public enum TruckState
    {
        /// <summary>Driving out along its route to the cube.</summary>
        Out,
        /// <summary>Parked next to its cube, loading it (LOAD_TIME), turning to face it.</summary>
        Load,
        /// <summary>Driving back the way it came, then down its ramp lane.</summary>
        Home,
        /// <summary>Back down in the tunnel: done.</summary>
        Gone,
    }

    /// <summary>What happened during one <see cref="TruckMotion.Advance"/>.</summary>
    [Flags]
    public enum TruckEvents
    {
        None = 0,
        /// <summary>It reached its cube: the cube is collected now (main.ts pickUp → Game.collect).</summary>
        Arrived = 1,
        /// <summary>It finished loading and turned for home.</summary>
        Loaded = 2,
        /// <summary>It is back in the tunnel.</summary>
        Gone = 4,
    }

    /// <summary>
    /// One truck's movement, engine-free (Task 14, docs/TRUCKS.md): a port of main.ts's car update (drive, turnToward,
    /// load, drive home, carPose, the ramp fade). It drives at CAR_SPEED along its route's waypoints, eases its heading
    /// toward the next waypoint (at most 14 rad/s, 10 while loading) so turns look natural, keeps to the right on the
    /// road, and climbs out of / sinks into the tunnel. Positions are design units; the view maps them to the world.
    /// Allocation-free after construction.
    ///
    /// A big truck (Task 48, docs/TRUCKS.md) may go on to another cube after loading one: given its next leg
    /// (<see cref="ContinueTo"/>) while it loads, it drives that leg from where it is parked instead of home, and loads
    /// again; <see cref="Load"/> counts the cubes in its bed. A truck of one cube never gets a leg and drives as before.
    /// </summary>
    public sealed class TruckMotion
    {
        /// <summary>Truck speed, design units per second at 1x (main.ts CAR_SPEED).</summary>
        public const double Speed = SimConstants.CarSpeed;
        public const double LoadTime = SimConstants.LoadTime;
        /// <summary>Steering while driving and while loading, rad per second (main.ts update: 14·dt, 10·dt).</summary>
        public const double DriveTurnRate = 14, LoadTurnRate = 10;
        /// <summary>On the road a truck keeps this far right of the route, at scale 1 (main.ts LANE).</summary>
        public const double Lane = 5.8;
        /// <summary>A truck fades in over this distance out of the tunnel (main.ts RAMP_FADE).</summary>
        public const double RampFade = 28;
        /// <summary>Share of the load after which the cube is in the bed (main.ts LAND_AT).</summary>
        public const double LandAt = 0.78;
        /// <summary>A truck is this long and wide at scale 1, design units (main.ts truckSprite).</summary>
        public const double Length = 21.4, Width = 11.4;

        TruckRoute route;
        readonly RoadRing ring;
        IReadOnlyList<PointD> path;
        /// <summary>The leg it drives after loading (a big truck's next cube), or null: home.</summary>
        TruckRoute nextRoute;
        PointD nextCube;

        /// <param name="route">The planned trip (RoadPathPlanner.PlanTruck).</param>
        /// <param name="cube">Center of the cube it goes for.</param>
        /// <param name="cellSize">The level's cell size: trucks shrink with the cubes (main.ts carScale).</param>
        /// <param name="ring">The road, for keeping right on it.</param>
        public TruckMotion(TruckRoute route, PointD cube, double cellSize, RoadRing ring)
        {
            this.route = route ?? throw new ArgumentNullException(nameof(route));
            this.ring = ring;
            Cube = cube;
            CarScale = ScaleFor(cellSize);
            X = route.Start.X;
            Y = route.Start.Y;
            Angle = -Math.PI / 2;
            path = route.Out;
            State = TruckState.Out;
            Snapshot();
        }

        /// <summary>A copy of another truck exactly where it is (<see cref="Copy"/>).</summary>
        TruckMotion(TruckMotion from)
        {
            route = from.route;
            ring = from.ring;
            path = from.path;
            nextRoute = from.nextRoute;
            nextCube = from.nextCube;
            Haul = from.Haul;
            Capacity = from.Capacity;
            Load = from.Load;
            Legs = from.Legs;
            Cube = from.Cube;
            CarScale = from.CarScale;
            Slot = from.Slot;
            Color = from.Color;
            Wild = from.Wild;
            State = from.State;
            X = from.X;
            Y = from.Y;
            Angle = from.Angle;
            Step = from.Step;
            Wait = from.Wait;
            HasCargo = from.HasCargo;
            Odometer = from.Odometer;
            PreviousX = from.PreviousX;
            PreviousY = from.PreviousY;
            PreviousAngle = from.PreviousAngle;
            PreviousFade = from.PreviousFade;
        }

        /// <summary>
        /// An independent copy of the truck as it is now: route, leg, position, heading, loading time, cargo (the route
        /// and the road are shared: they never change). For session checkpoints (undo, Task 33).
        /// </summary>
        public TruckMotion Copy() => new TruckMotion(this);

        /// <param name="slot">The slot that sent it, and the color it hauls (a GameSession sets these).</param>
        public TruckMotion(TruckRoute route, PointD cube, double cellSize, RoadRing ring, int slot, int color)
            : this(route, cube, cellSize, ring)
        {
            Slot = slot;
            Color = color;
        }

        /// <summary>The leg it is on: its first trip, or a big truck's later leg (Task 48).</summary>
        public TruckRoute Route => route;
        /// <summary>The cube it is going for, loading, or (driving home) last loaded.</summary>
        public int Cell => route.Target;

        /// <summary>The big truck's haul in the game (GameEngine.CollectHaul, Task 48); -1 for a truck of one cube.</summary>
        public int Haul { get; internal set; } = -1;
        /// <summary>Cubes it can haul in one trip (Task 48): 1 for a classic truck.</summary>
        public int Capacity { get; internal set; } = 1;
        /// <summary>Cubes it has picked up this trip (from each arrival on).</summary>
        public int Load { get; private set; }
        /// <summary>Legs driven after the first (a big truck going on to another cube, Task 48).</summary>
        public int Legs { get; private set; }
        /// <summary>It has its next leg and drives it after loading, not home.</summary>
        public bool GoesOn => nextRoute != null;
        /// <summary>The next leg, or null.</summary>
        public TruckRoute NextRoute => nextRoute;

        /// <summary>
        /// A big truck's next cube (Task 48): after the load in progress it drives <paramref name="leg"/> (from its parking
        /// point now, RoadPathPlanner.PlanLeg) to the cube at <paramref name="cube"/>, not home. Only while loading, once.
        /// </summary>
        public void ContinueTo(TruckRoute leg, PointD cube)
        {
            if (leg == null) throw new ArgumentNullException(nameof(leg));
            if (State != TruckState.Load) throw new InvalidOperationException("a truck goes on to another cube only from loading one");
            if (nextRoute != null) throw new InvalidOperationException("the truck has its next leg already");
            if (Load >= Capacity) throw new InvalidOperationException("the truck is full");
            nextRoute = leg;
            nextCube = cube;
        }
        /// <summary>The slot that sent it and the palette color it hauls; -1 when sent by hand.</summary>
        public int Slot { get; } = -1;
        public int Color { get; } = -1;
        /// <summary>A Wild Truck (Task 34, docs/WILD_TRUCK.md): sent by the player for a cube they chose, not by a slot.</summary>
        public bool Wild { get; internal set; }
        public PointD Cube { get; private set; }
        public double CarScale { get; }

        public TruckState State { get; private set; }
        /// <summary>Position on the route (the route's center line), design units.</summary>
        public double X { get; private set; }
        public double Y { get; private set; }
        /// <summary>Heading, radians, in design space (0 = +x, π/2 = +y, i.e. down the screen).</summary>
        public double Angle { get; private set; }
        /// <summary>Index of the waypoint it is heading for.</summary>
        public int Step { get; private set; }
        /// <summary>Seconds of loading left.</summary>
        public double Wait { get; private set; }
        /// <summary>It has its cube (from arrival on).</summary>
        public bool HasCargo { get; private set; }
        /// <summary>Distance driven so far, design units (for wheel spin).</summary>
        public double Odometer { get; private set; }

        public IReadOnlyList<PointD> Path => path;

        /// <summary>Where it was before the last <see cref="Advance"/> (for drawing between simulation steps).</summary>
        public double PreviousX { get; private set; }
        public double PreviousY { get; private set; }
        public double PreviousAngle { get; private set; }
        public double PreviousFade { get; private set; }

        /// <summary>main.ts carScale: trucks shrink with the cubes so one still fits beside each cube (11 wide).</summary>
        public static double ScaleFor(double cellSize) => Math.Min(1, Math.Max(0.5, cellSize / 13));

        /// <summary>
        /// Moves the truck on by <paramref name="dt"/> seconds of simulation time (main.ts: the frame time times the
        /// speed). Returns what happened, in order: it may arrive, load and leave within one long step.
        /// </summary>
        public TruckEvents Advance(double dt)
        {
            if (dt < 0) throw new ArgumentOutOfRangeException(nameof(dt));
            var events = TruckEvents.None;
            Snapshot();
            if (State == TruckState.Gone) return events;
            if (State == TruckState.Load)
            {
                Angle = TurnToward(Angle, Math.Atan2(Cube.Y - Y, Cube.X - X), LoadTurnRate * dt);
                Wait -= dt;
                if (Wait <= 0)
                {
                    if (nextRoute != null)
                    {
                        // A big truck: on to its next cube from where it stands (Task 48).
                        route = nextRoute;
                        Cube = nextCube;
                        nextRoute = null;
                        State = TruckState.Out;
                        path = route.Out;
                        Step = 0;
                        Legs++;
                        events |= TruckEvents.Loaded;
                        return events;
                    }
                    // Drive back out the way it came, then down the ramp.
                    State = TruckState.Home;
                    path = route.Home;
                    Step = 0;
                    events |= TruckEvents.Loaded;
                }
                return events;
            }
            events |= Drive(Speed * dt);
            if (State == TruckState.Out || State == TruckState.Home)
            {
                PointD next = path[Math.Min(Step, path.Count - 1)];
                if (Step < path.Count && Hypot(next.X - X, next.Y - Y) > 0.5)
                    Angle = TurnToward(Angle, Math.Atan2(next.Y - Y, next.X - X), DriveTurnRate * dt);
            }
            return events;
        }

        TruckEvents Drive(double dist)
        {
            while (dist > 0 && Step < path.Count)
            {
                PointD t = path[Step];
                double d = Hypot(t.X - X, t.Y - Y);
                if (d > dist)
                {
                    X += (t.X - X) / d * dist;
                    Y += (t.Y - Y) / d * dist;
                    Odometer += dist;
                    return TruckEvents.None;
                }
                X = t.X;
                Y = t.Y;
                Odometer += d;
                dist -= d;
                Step++;
            }
            if (Step < path.Count) return TruckEvents.None;
            if (State == TruckState.Out)
            {
                State = TruckState.Load;
                Wait = LoadTime;
                HasCargo = true;
                Load++;
                return TruckEvents.Arrived;
            }
            State = TruckState.Gone;
            return TruckEvents.Gone;
        }

        void Snapshot()
        {
            PreviousX = X;
            PreviousY = Y;
            PreviousAngle = Angle;
            PreviousFade = Fade;
        }

        /// <summary>
        /// The drawn pose <paramref name="alpha"/> (0..1) of the way from before the last step to now: the lane pose of
        /// the blended position and heading (the short way round), and the blended fade. alpha 1 is <see cref="Pose"/>.
        /// </summary>
        public void Interpolate(double alpha, out PointD pose, out double angle, out double fade)
        {
            alpha = Math.Max(0, Math.Min(1, alpha));
            if (alpha >= 1)
            {
                pose = Pose();
                angle = Angle;
                fade = Fade;
                return;
            }
            double x = PreviousX + (X - PreviousX) * alpha;
            double y = PreviousY + (Y - PreviousY) * alpha;
            angle = TurnToward(PreviousAngle, Angle, double.PositiveInfinity);
            angle = PreviousAngle + (angle - PreviousAngle) * alpha;
            double lane = Lane * CarScale * LaneShare(x, y);
            pose = new PointD(x - Math.Sin(angle) * lane, y + Math.Cos(angle) * lane);
            fade = PreviousFade + (Fade - PreviousFade) * alpha;
        }

        /// <summary>main.ts turnToward: from one heading toward another by at most maxStep, the short way round.</summary>
        public static double TurnToward(double from, double to, double maxStep)
        {
            double diff = to - from;
            while (diff > Math.PI) diff -= Math.PI * 2;
            while (diff < -Math.PI) diff += Math.PI * 2;
            return from + Math.Max(-maxStep, Math.Min(maxStep, diff));
        }

        /// <summary>main.ts laneShare: how far to keep right here, full on the road and the driveway, none in the field.</summary>
        public double LaneShare(double x, double y)
        {
            double driveway = SimConstants.RampLanes[SimConstants.RampLanes.Count - 1] + 14;
            if (y > ring.Y1 && Math.Abs(x - SimConstants.TunnelX) <= driveway) return 1;
            double d = double.PositiveInfinity;
            if (x >= ring.X0 && x <= ring.X1) d = Math.Min(d, Math.Min(Math.Abs(y - ring.Y0), Math.Abs(y - ring.Y1)));
            if (y >= ring.Y0 && y <= ring.Y1) d = Math.Min(d, Math.Min(Math.Abs(x - ring.X0), Math.Abs(x - ring.X1)));
            return Math.Max(0, Math.Min(1, (RoadLayout.RoadWidth / 2 + 2 - d) / 4));
        }

        /// <summary>main.ts carPose: where the truck is drawn, shifted to its own (right-hand) lane on the road.</summary>
        public PointD Pose()
        {
            double lane = Lane * CarScale * LaneShare(X, Y);
            return new PointD(X - Math.Sin(Angle) * lane, Y + Math.Cos(Angle) * lane);
        }

        /// <summary>0 down in the tunnel, 1 fully out (main.ts: it grows climbing out of the ramp, shrinks rolling back down).</summary>
        public double Fade
        {
            get
            {
                double fade = 1;
                // Only the first leg climbs out of the tunnel; a big truck's later legs start on the board (Task 48).
                if (State == TruckState.Out && Step == 0 && Legs == 0) fade = Hypot(X - route.Start.X, Y - route.Start.Y) / RampFade;
                if (State == TruckState.Home && Step == path.Count - 1)
                {
                    PointD end = path[path.Count - 1];
                    fade = Hypot(end.X - X, end.Y - Y) / RampFade;
                }
                if (State == TruckState.Gone) fade = 0;
                return Math.Min(1, fade);
            }
        }

        /// <summary>Hidden while still in the tunnel (main.ts: fade ≤ 0.02 is not drawn).</summary>
        public bool Visible => Fade > 0.02;

        /// <summary>Drawn size relative to a scale-1 truck (main.ts: carScale · (0.55 + 0.45 · fade)).</summary>
        public double DrawScale => CarScale * (0.55 + 0.45 * Fade);

        /// <summary>How far through loading (0..1); 1 outside the Load state.</summary>
        public double LoadProgress => State == TruckState.Load ? 1 - Wait / LoadTime : 1;

        /// <summary>The cube shows in the bed: from LAND_AT through the load on.</summary>
        public bool CargoVisible => CargoShown > 0;

        /// <summary>
        /// Cubes showing in the bed (Task 48): every cube picked up, but the one being loaded only from LAND_AT on. 0 or 1
        /// for a truck of one cube.
        /// </summary>
        public int CargoShown => State == TruckState.Load && LoadProgress < LandAt ? Load - 1 : Load;

        static double Hypot(double x, double y) => JsMath.Hypot(x, y);
    }
}
