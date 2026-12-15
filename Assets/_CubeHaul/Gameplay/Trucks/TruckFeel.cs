using System;
using CubeHaul.Gameplay.Roads;
using CubeHaul.Levels.Generation;

namespace CubeHaul.Gameplay.Trucks
{
    /// <summary>
    /// How a truck's body sits on its wheels at one moment (Task 40, docs/FEEL.md): a little pitch and a little bob,
    /// for the view to put on the body and the cargo (the wheels stay on the road).
    /// </summary>
    public readonly struct TruckBodyPose : IEquatable<TruckBodyPose>
    {
        public TruckBodyPose(double pitch, double lift)
        {
            Pitch = pitch;
            Lift = lift;
        }

        /// <summary>Nose down (+) or up (−), radians.</summary>
        public double Pitch { get; }
        /// <summary>Body up (+) or down (−), truck units (design units at truck scale 1).</summary>
        public double Lift { get; }

        public static readonly TruckBodyPose Rest = new TruckBodyPose(0, 0);
        public bool IsRest => Pitch == 0 && Lift == 0;

        public bool Equals(TruckBodyPose o) => Pitch == o.Pitch && Lift == o.Lift;
        public override bool Equals(object obj) => obj is TruckBodyPose o && Equals(o);
        public override int GetHashCode() => Pitch.GetHashCode() * 31 + Lift.GetHashCode();
        public override string ToString() => FormattableString.Invariant($"pitch {Pitch:0.####}, lift {Lift:0.###}");
    }

    /// <summary>
    /// The trucks' small motions (Task 40, docs/FEEL.md), engine-free. Every one of them is read off where the truck is
    /// in its trip, never timed on its own, and nothing here is written back: the truck squats a little as it pulls
    /// out of the tunnel, dips its nose as it stops at its cube, sinks a touch when the cube lands in the bed, squats
    /// again as it pulls away for home; the cube in the bed lands squashed and springs back to its size (more for the
    /// level's last cube). Because each motion is a function of the truck's own state (how far it has driven, how far
    /// through loading), it plays at the game's speed (1x, 2x, 3x), stops when the game is paused, and comes back exactly
    /// where it was after an undo; the simulation never sees it. With reduced motion there is none of it.
    /// </summary>
    public static class TruckFeel
    {
        /// <summary>Pulling out: the window of the outward leg (distance driven, design units) and the nose-up pitch.</summary>
        public const double LaunchFrom = 4, LaunchTo = 40, LaunchPitch = 0.06;
        /// <summary>Within this distance of its parking spot the pull-out squat fades away (a very short trip).</summary>
        public const double LaunchEase = 10;
        /// <summary>Stopping at the cube: the share of the load it takes and the nose-down pitch.</summary>
        public const double BrakeShare = 0.4, BrakePitch = 0.05;
        /// <summary>The cube landing: the share of the load after LAND_AT the body takes to sink and come back, and how far.</summary>
        public const double BumpShare = 0.22, BumpDrop = 0.5;
        /// <summary>Pulling away for home: the distance from the parking spot and the nose-up pitch.</summary>
        public const double PullAway = 30, PullPitch = 0.05;
        /// <summary>The cube in the bed: how much wider it lands (the level's last cube: more).</summary>
        public const double SettleAmplitude = 0.18, FinalSettleAmplitude = 0.3;
        /// <summary>Bounds of the body's motion (tests).</summary>
        public const double MaxPitch = 0.06, MaxDrop = 0.5;

        /// <summary>The body's pose for the truck as it is now (Rest with reduced motion, in the tunnel, mid-load).</summary>
        public static TruckBodyPose Body(TruckMotion m, bool reducedMotion = false)
        {
            if (m == null) throw new ArgumentNullException(nameof(m));
            if (reducedMotion) return TruckBodyPose.Rest;
            switch (m.State)
            {
                case TruckState.Out:
                {
                    double o = m.Odometer;
                    if (o <= LaunchFrom || o >= LaunchTo) return TruckBodyPose.Rest;
                    double ease = Math.Min(1, RemainingOut(m) / LaunchEase);
                    double pitch = -LaunchPitch * Bell((o - LaunchFrom) / (LaunchTo - LaunchFrom)) * ease;
                    return pitch == 0 ? TruckBodyPose.Rest : new TruckBodyPose(pitch, 0);
                }
                case TruckState.Load:
                {
                    double p = m.LoadProgress;
                    double pitch = p < BrakeShare ? BrakePitch * Bell(p / BrakeShare) : 0;
                    double end = TruckMotion.LandAt + BumpShare;
                    double lift = p >= TruckMotion.LandAt && p < end ? -BumpDrop * Bell((p - TruckMotion.LandAt) / BumpShare) : 0;
                    return pitch == 0 && lift == 0 ? TruckBodyPose.Rest : new TruckBodyPose(pitch, lift);
                }
                case TruckState.Home:
                {
                    double d = DrivenHome(m);
                    if (d <= 0 || d >= PullAway) return TruckBodyPose.Rest;
                    return new TruckBodyPose(-PullPitch * Bell(d / PullAway), 0);
                }
                default:
                    return TruckBodyPose.Rest;
            }
        }

        /// <summary>
        /// The cube in the bed, wider than tall as it lands and back to 1, smoothly, by the end of the load
        /// (<paramref name="loadProgress"/>: TruckMotion.LoadProgress). 1 before LAND_AT, after the load, and with
        /// reduced motion. One way only: the landing window is under a tenth of a second at 1x, too short for a bounce
        /// to read as anything but a flicker.
        /// </summary>
        public static double CargoSettle(double loadProgress, bool finalCube = false, bool reducedMotion = false)
        {
            if (reducedMotion || double.IsNaN(loadProgress) || loadProgress < TruckMotion.LandAt || loadProgress >= 1) return 1;
            double k = (loadProgress - TruckMotion.LandAt) / (1 - TruckMotion.LandAt);
            double a = finalCube ? FinalSettleAmplitude : SettleAmplitude;
            return 1 + a * (1 - k) * (1 - k);
        }

        /// <summary>0 at both ends of the window, 1 in its middle, with no kink at either end (sin²).</summary>
        static double Bell(double k)
        {
            double s = Math.Sin(Math.PI * Math.Max(0, Math.Min(1, k)));
            return s * s;
        }

        /// <summary>How far the truck has driven since it left its cube (along the road, so it never jumps), up to PullAway.</summary>
        static double DrivenHome(TruckMotion m)
        {
            var path = m.Path;
            PointD from = m.Route.Parking;
            double d = 0;
            for (int k = 0; k < m.Step && k < path.Count && d < PullAway; k++)
            {
                d += JsMath.Hypot(path[k].X - from.X, path[k].Y - from.Y);
                from = path[k];
            }
            return d < PullAway ? d + JsMath.Hypot(m.X - from.X, m.Y - from.Y) : d;
        }

        /// <summary>How far the truck still has to drive on its outward leg.</summary>
        static double RemainingOut(TruckMotion m)
        {
            var path = m.Path;
            if (m.Step >= path.Count) return 0;
            PointD next = path[m.Step];
            double d = JsMath.Hypot(next.X - m.X, next.Y - m.Y);
            for (int k = m.Step + 1; k < path.Count; k++) d += JsMath.Hypot(path[k].X - path[k - 1].X, path[k].Y - path[k - 1].Y);
            return d;
        }
    }
}
