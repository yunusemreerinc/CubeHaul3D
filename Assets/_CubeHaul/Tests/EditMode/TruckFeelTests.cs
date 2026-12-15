using System;
using System.Collections.Generic;
using System.Linq;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Roads;
using CubeHaul.Gameplay.Trucks;
using CubeHaul.Gameplay.Visual;
using CubeHaul.Levels;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// The trucks' small motions (Task 40, docs/FEEL.md): read off the truck's own trip, bounded, smooth over a whole
    /// trip, none with reduced motion, and never written back into the simulation.
    /// </summary>
    public class TruckFeelTests
    {
        const double Dt = 1 / 60.0;

        static LevelRepository repo;
        static LevelRepository Repo => repo ?? (repo = LevelRepository.LoadDirectory(ProjectPaths.Of("Assets/_CubeHaul/Levels/Content")).ThrowIfErrors());

        static IEnumerable<TruckMotion> Trucks(string level, int count)
        {
            Board board = Repo.Get(level).CreateBoard();
            var roads = RoadPathPlanner.ForBoard(board);
            int made = 0;
            for (int round = 0; made < count && round < 100; round++)
                for (int c = 0; c < board.ColorCount && made < count; c++)
                {
                    int cell = board.PickTarget(c);
                    if (cell < 0) continue;
                    yield return new TruckMotion(roads.PlanTruck(cell), roads.Center(cell), roads.CellSize, roads.Ring);
                    board.Eat(cell);
                    made++;
                }
        }

        static List<(TruckState state, double progress, TruckBodyPose pose)> Trip(TruckMotion t, double dt = Dt, bool reduced = false)
        {
            var trace = new List<(TruckState, double, TruckBodyPose)> { (t.State, t.LoadProgress, TruckFeel.Body(t, reduced)) };
            for (int frame = 0; frame < 100_000 && t.State != TruckState.Gone; frame++)
            {
                t.Advance(dt);
                trace.Add((t.State, t.LoadProgress, TruckFeel.Body(t, reduced)));
            }
            Assert.That(t.State, Is.EqualTo(TruckState.Gone), "the trip ends");
            return trace;
        }

        [Test]
        public void ATruckLaunchesBrakesSinksAsItsCubeLandsAndPullsAway()
        {
            foreach (string level in new[] { "strawberry", "animal-armadillo" })
                foreach (TruckMotion t in Trucks(level, 6))
                {
                    var trip = Trip(t);
                    Assert.That(trip.Any(s => s.state == TruckState.Out && s.pose.Pitch < 0), Is.True, $"{level}: nose up pulling out");
                    Assert.That(trip.Any(s => s.state == TruckState.Load && s.pose.Pitch > 0), Is.True, $"{level}: nose down stopping");
                    Assert.That(trip.Any(s => s.state == TruckState.Load && s.pose.Lift < 0 && s.progress >= TruckMotion.LandAt), Is.True,
                        $"{level}: sinks as the cube lands");
                    Assert.That(trip.Any(s => s.state == TruckState.Home && s.pose.Pitch < 0), Is.True, $"{level}: nose up pulling away");
                    Assert.That(trip.First().pose.IsRest && trip.Last().pose.IsRest, Is.True, $"{level}: at rest in the tunnel");
                }
        }

        [Test]
        public void TheBodyStaysWithinItsBoundsAndNeverJumps()
        {
            foreach (string level in new[] { "strawberry", "animal-armadillo", "animal-red-panda" })
                foreach (TruckMotion t in Trucks(level, 8))
                {
                    var trip = Trip(t, dt: 1 / 240.0);
                    foreach (var s in trip)
                    {
                        Assert.That(Math.Abs(s.pose.Pitch), Is.LessThanOrEqualTo(TruckFeel.MaxPitch + 1e-12), $"{level}: pitch {s.pose}");
                        Assert.That(s.pose.Lift, Is.InRange(-TruckFeel.MaxDrop - 1e-12, 0.0), $"{level}: lift {s.pose}");
                    }
                    for (int k = 1; k < trip.Count; k++)
                    {
                        Assert.That(Math.Abs(trip[k].pose.Pitch - trip[k - 1].pose.Pitch), Is.LessThan(0.01), $"{level}: pitch jumps at {k}: {trip[k - 1].state} {trip[k - 1].pose} -> {trip[k].state} {trip[k].pose}");
                        Assert.That(Math.Abs(trip[k].pose.Lift - trip[k - 1].pose.Lift), Is.LessThan(0.1), $"{level}: lift jumps at {k}");
                    }
                }
        }

        [Test]
        public void ReducedMotionKeepsTheBodyStill()
        {
            foreach (TruckMotion t in Trucks("strawberry", 4))
                Assert.That(Trip(t, reduced: true).All(s => s.pose.IsRest), Is.True);
            for (double p = 0; p <= 1; p += 0.01)
                Assert.That(TruckFeel.CargoSettle(p, finalCube: true, reducedMotion: true), Is.EqualTo(1));
        }

        [Test]
        public void LookingAtTheFeelNeverChangesTheTrip()
        {
            foreach (TruckMotion t in Trucks("animal-armadillo", 5))
            {
                TruckMotion plain = t.Copy();
                for (int frame = 0; frame < 100_000 && t.State != TruckState.Gone; frame++)
                {
                    TruckFeel.Body(t);
                    TruckFeel.CargoSettle(t.LoadProgress, true);
                    TruckEvents a = t.Advance(Dt), b = plain.Advance(Dt);
                    Assert.That(a, Is.EqualTo(b));
                    Assert.That((t.State, t.X, t.Y, t.Angle, t.Step, t.Wait, t.Odometer),
                        Is.EqualTo((plain.State, plain.X, plain.Y, plain.Angle, plain.Step, plain.Wait, plain.Odometer)));
                }
            }
        }

        [Test]
        public void TheTripPlaysTheSameAtEverySpeed()
        {
            // 2x and 3x are bigger steps of the same trip: the body's pose at the same point of it is the same.
            foreach (TruckMotion t in Trucks("strawberry", 3))
            {
                TruckMotion fast = t.Copy();
                var slow = new List<TruckBodyPose>();
                for (int frame = 0; frame < 100_000 && t.State != TruckState.Gone; frame++)
                {
                    t.Advance(Dt);
                    if (frame % 3 == 2) slow.Add(TruckFeel.Body(t));
                }
                var quick = new List<TruckBodyPose>();
                for (int frame = 0; frame < slow.Count; frame++)
                {
                    fast.Advance(Dt);
                    fast.Advance(Dt);
                    fast.Advance(Dt);
                    quick.Add(TruckFeel.Body(fast));
                }
                Assert.That(quick, Is.EqualTo(slow));
            }
        }

        [Test]
        public void TheCubeLandsSquashedAndSpringsBackToItsSize()
        {
            Assert.That(TruckFeel.CargoSettle(0), Is.EqualTo(1));
            Assert.That(TruckFeel.CargoSettle(TruckMotion.LandAt - 1e-9), Is.EqualTo(1), "nothing before it lands");
            Assert.That(TruckFeel.CargoSettle(TruckMotion.LandAt), Is.EqualTo(1 + TruckFeel.SettleAmplitude).Within(1e-12));
            Assert.That(TruckFeel.CargoSettle(TruckMotion.LandAt, finalCube: true), Is.EqualTo(1 + TruckFeel.FinalSettleAmplitude).Within(1e-12),
                "the level's last cube lands harder");
            Assert.That(TruckFeel.CargoSettle(1), Is.EqualTo(1));
            Assert.That(TruckFeel.CargoSettle(double.NaN), Is.EqualTo(1));
            double previous = TruckFeel.CargoSettle(TruckMotion.LandAt, finalCube: true);
            for (double p = TruckMotion.LandAt; p < 1; p += 0.001)
            {
                double s = TruckFeel.CargoSettle(p, finalCube: true);
                Assert.That(s, Is.InRange(1.0, 1 + TruckFeel.FinalSettleAmplitude), "never narrower than its size");
                Assert.That(s, Is.LessThanOrEqualTo(previous), $"one way, back to its size, at {p}");
                Assert.That(previous - s, Is.LessThan(0.02), $"smooth at {p}");
                previous = s;
            }
            // Wide enough to see on the frame after it lands at 1x (the load's landing window is ~5 frames there).
            double frame = 1 / 60.0 / TruckMotion.LoadTime;
            Assert.That(TruckFeel.CargoSettle(TruckMotion.LandAt + 2 * frame), Is.GreaterThan(1.02));
            Assert.That(Math.Abs(previous - 1), Is.LessThan(0.01), "back to its size by the end of the load");
        }

        [Test]
        public void TheParticlePoolShrinksWithTheQuality()
        {
            Assert.That(VisualProfile.Low.MaxParticles, Is.GreaterThan(0));
            Assert.That(VisualProfile.Low.MaxParticles, Is.LessThan(VisualProfile.Medium.MaxParticles));
            Assert.That(VisualProfile.Medium.MaxParticles, Is.LessThan(VisualProfile.High.MaxParticles));
            Assert.That(VisualProfile.High.MaxParticles, Is.LessThanOrEqualTo(600), "never more than the pool had before");
            Assert.That(VisualProfile.High.WithoutParticles().MaxParticles, Is.EqualTo(0), "effects off: none");
            Assert.That(VisualProfile.Low.Confetti, Is.LessThan(VisualProfile.Low.MaxParticles), "a celebration fits the pool");
        }
    }
}
