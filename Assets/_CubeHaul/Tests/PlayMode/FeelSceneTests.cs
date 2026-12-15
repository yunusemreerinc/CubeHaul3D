using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using CubeHaul.Gameplay.Flow;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Trucks;
using CubeHaul.Gameplay.Visual;
using CubeHaul.Levels;
using CubeHaul.Presentation.Fx;
using CubeHaul.Presentation.Session;
using CubeHaul.Presentation.Trucks;
using CubeHaul.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace CubeHaul.Tests.PlayMode
{
    /// <summary>
    /// Task 40 acceptance (docs/FEEL.md): the trucks' small motions and the new effects never change the game (the same
    /// level and taps play the same game with every effect on, off, in reduced motion and on Low), each event makes one
    /// effect, the particles are a capped pool that a restart or a new level empties (nothing waiting either), a pause
    /// holds them still, and reduced motion and effects off cover every new effect while the cube still lands.
    /// </summary>
    public class FeelSceneTests
    {
        const float Dt = 1 / 60f;

        GameSceneComposer.Composition scene;

        [TearDown]
        public void TearDown()
        {
            if (scene != null) Object.DestroyImmediate(scene.Root);
            scene = null;
        }

        static LevelRepository repo;
        static LevelRepository Repo => repo ?? (repo = LevelRepository.LoadDirectory("Assets/_CubeHaul/Levels/Content").ThrowIfErrors());

        GameSessionDriver Launch(VisualProfile profile, bool reducedMotion = false, bool effectsOff = false)
        {
            if (scene != null) Object.DestroyImmediate(scene.Root);
            scene = GameSceneComposer.Compose();
            GameSessionDriver driver = scene.Session;
            driver.PlayOnStart = false;
            driver.enabled = false;
            scene.Trucks.AutoStep = false;
            scene.Quality.enabled = false; // the test applies the profile itself (the project's quality level stays)
            scene.Quality.ParticlesOff = effectsOff;
            scene.Quality.Apply(profile);
            scene.Quality.ConfettiOn = !reducedMotion;
            scene.Trucks.ReducedMotion = reducedMotion;
            Assert.That(driver.Play(Repo.Get("strawberry")), Is.True);
            driver.SetSpeed(3);
            return driver;
        }

        /// <summary>The careful player plays <paramref name="frames"/> frames; every step written down (taps, board, trucks).</summary>
        static string Trace(GameSessionDriver driver, int frames, Action<int> each = null)
        {
            var sb = new StringBuilder();
            CultureInfo inv = CultureInfo.InvariantCulture;
            for (int f = 0; f < frames && driver.Screen == FlowScreen.Playing; f++)
            {
                int tapped = CarefulPlayer.Act(driver.Session, driver.Tap);
                driver.Frame(Dt);
                each?.Invoke(f);
                sb.Append(f).Append(':').Append(tapped).Append(' ').Append(driver.Session.Game.Board.Remaining).Append(' ').Append(driver.Session.Game.Status);
                foreach (TruckMotion m in driver.Session.Fleet.OnRoad)
                    sb.Append(" [").Append(m.Cell).Append(' ').Append(m.State).Append(' ').Append(m.X.ToString("R", inv)).Append(',')
                        .Append(m.Y.ToString("R", inv)).Append(' ').Append(m.Angle.ToString("R", inv)).Append(' ').Append(m.Wait.ToString("R", inv)).Append(']');
                sb.Append('\n');
            }
            sb.Append("end ").Append(driver.Screen).Append(' ').Append(driver.Session.Game.Board.Remaining);
            return sb.ToString();
        }

        [UnityTest]
        public IEnumerator EveryEffectSettingPlaysTheSameGame()
        {
            var runs = new (string name, VisualProfile profile, bool reduced, bool off)[]
            {
                ("medium", VisualProfile.Medium, false, false),
                ("high", VisualProfile.High, false, false),
                ("low", VisualProfile.Low, false, false),
                ("effects off", VisualProfile.Medium, false, true),
                ("reduced motion", VisualProfile.Medium, true, false),
                ("reduced motion, effects off, low", VisualProfile.Low, true, true),
            };
            string reference = null;
            foreach (var run in runs)
            {
                GameSessionDriver driver = Launch(run.profile, run.reduced, run.off);
                yield return null;
                string trace = Trace(driver, 20_000);
                Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Won), $"{run.name}: the level is won");
                if (reference == null) reference = trace;
                else Assert.That(trace, Is.EqualTo(reference), $"{run.name}: the very same game, frame by frame");
                yield return null;
            }
        }

        [UnityTest]
        public IEnumerator EachEventMakesOneEffect()
        {
            GameSessionDriver driver = Launch(VisualProfile.Medium);
            int sent = 0;
            driver.Session.TruckSent += _ => sent++;
            bool sawPose = false;
            TruckFleetView trucks = scene.Trucks;
            Trace(driver, 20_000, f =>
            {
                foreach (TruckMotion m in driver.Session.Fleet.OnRoad)
                {
                    TruckVisual v = trucks.VisualOf(m);
                    if (v != null && v.BodyPose != Vector2.zero) sawPose = true;
                }
            });
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Won));
            int cubes = driver.Level.Picture.CubeCount;
            Assert.That(trucks.Lifts, Is.EqualTo(cubes), "one dust a cube lifted");
            Assert.That(trucks.Landings, Is.LessThanOrEqualTo(cubes), "at most one puff a cube");
            Assert.That(trucks.Emerges, Is.InRange(1, sent), "at most one tyre dust a truck");
            Assert.That(sawPose, Is.True, "the bodies move on their wheels");
            // Drive the last trucks home: the last cube lands once, with its sparkle.
            for (int f = 0; f < 600 && driver.Session.Fleet.OnRoad.Count > 0; f++) driver.Frame(Dt);
            Assert.That(trucks.Landings, Is.EqualTo(cubes), "one puff a cube");
            Assert.That(trucks.FinalLandings, Is.EqualTo(1), "one sparkle: the last cube");
            Assert.That(trucks.Emerges, Is.EqualTo(sent), "one tyre dust a truck");

            // Every particle accounted for: each effect's share of the profile, nothing else.
            VisualProfile p = VisualProfile.Medium;
            int expected = trucks.Lifts * p.Particles(3) + trucks.Landings * p.Particles(4) + trucks.Emerges * p.Particles(2)
                           + trucks.FinalLandings * (p.Particles(6) + p.Particles(3));
            Assert.That(scene.Fx.Emitted + scene.Fx.Dropped, Is.EqualTo(expected));
            Assert.That(scene.Fx.LiveParticles, Is.LessThanOrEqualTo(p.MaxParticles), "the pool's ceiling");

            // The win: one celebration, its second wave waiting on the game's clock. The level above was played without a
            // Unity frame (no particle has died yet): first let them fade, as they do in a real game.
            float faded = Time.realtimeSinceStartup + 5f;
            while (scene.Fx.LiveParticles > 0 && Time.realtimeSinceStartup < faded) yield return null;
            Assert.That(scene.Fx.LiveParticles, Is.EqualTo(0), "the level's dust and puffs have faded");
            int first = scene.Fx.Emitted;
            scene.Quality.Celebrate();
            Assert.That(scene.Fx.Emitted - first, Is.EqualTo(p.Confetti), "the confetti, whole");
            Assert.That(scene.Quality.ConfettiBursts, Is.EqualTo(1));
            Assert.That(scene.Fx.PendingBursts, Is.EqualTo(1), "the second wave");
            int before = scene.Fx.Emitted;
            float until = Time.realtimeSinceStartup + 3f;
            while (scene.Fx.PendingBursts > 0 && Time.realtimeSinceStartup < until) yield return null;
            Assert.That(scene.Fx.PendingBursts, Is.EqualTo(0), "it comes");
            Assert.That(scene.Fx.Emitted - before, Is.EqualTo(2 * Mathf.Max(1, p.Confetti / 4)), "once, both sides");
        }

        [UnityTest]
        public IEnumerator ARestartOrANewLevelLeavesNoEffectsBehind()
        {
            GameSessionDriver driver = Launch(VisualProfile.High);
            yield return null;
            Trace(driver, 400);
            Assert.That(scene.Fx.Emitted, Is.GreaterThan(0));
            scene.Quality.Celebrate();
            Assert.That(scene.Fx.LiveParticles, Is.GreaterThan(0));
            Assert.That(scene.Fx.PendingBursts, Is.EqualTo(1));

            int clears = scene.Fx.Clears;
            Assert.That(driver.Restart(), Is.True);
            Assert.That(scene.Fx.Clears, Is.EqualTo(clears + 1), "emptied once");
            Assert.That(scene.Fx.LiveParticles, Is.EqualTo(0), "no particle left");
            Assert.That(scene.Fx.PendingBursts, Is.EqualTo(0), "no wave waiting");
            yield return new WaitForSeconds(0.8f);
            Assert.That(scene.Fx.LiveParticles, Is.EqualTo(0), "and none comes later");

            // A new level (or a new theme, which opens its level the same way) empties it too.
            Trace(driver, 200);
            scene.Quality.Celebrate();
            Assert.That(driver.Play(Repo.Get("sunset")), Is.True);
            Assert.That((scene.Fx.LiveParticles, scene.Fx.PendingBursts), Is.EqualTo((0, 0)));
            foreach (TruckVisual v in scene.Trucks.GetComponentsInChildren<TruckVisual>(false))
                Assert.That(v.BodyPose, Is.EqualTo(Vector2.zero), "every truck at rest");
        }

        [UnityTest]
        public IEnumerator ReducedMotionKeepsTheTrucksStillAndTheEffectsQuiet()
        {
            GameSessionDriver driver = Launch(VisualProfile.Medium, reducedMotion: true);
            yield return null;
            TruckFleetView trucks = scene.Trucks;
            float widest = 0;
            Trace(driver, 20_000, f =>
            {
                foreach (TruckMotion m in driver.Session.Fleet.OnRoad)
                {
                    TruckVisual v = trucks.VisualOf(m);
                    if (v == null) continue;
                    Assert.That(v.BodyPose, Is.EqualTo(Vector2.zero), "the body sits still");
                    if (v.Cargo != null && v.Cargo.gameObject.activeSelf) widest = Mathf.Max(widest, v.Cargo.transform.localScale.x / v.Cargo.transform.localScale.y);
                }
            });
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Won));
            for (int f = 0; f < 600 && driver.Session.Fleet.OnRoad.Count > 0; f++) driver.Frame(Dt);
            Assert.That(widest, Is.LessThan(1.001f), "no squash");
            // The game's own feedback stays: dust as a cube lifts, a puff as it lands; no tyre dust, no sparkle.
            VisualProfile p = VisualProfile.Medium;
            Assert.That(trucks.Landings, Is.EqualTo(driver.Level.Picture.CubeCount), "every cube still lands in a bed");
            Assert.That(scene.Fx.Emitted + scene.Fx.Dropped, Is.EqualTo(trucks.Lifts * p.Particles(3) + trucks.Landings * p.Particles(4)));
            int before = scene.Fx.Emitted;
            scene.Quality.Celebrate();
            Assert.That((scene.Fx.Emitted, scene.Fx.PendingBursts), Is.EqualTo((before, 0)), "no confetti");

            // Effects off: not one particle, and the trucks still land their cubes.
            driver = Launch(VisualProfile.High, effectsOff: true);
            yield return null;
            Trace(driver, 20_000);
            for (int f = 0; f < 600 && driver.Session.Fleet.OnRoad.Count > 0; f++) driver.Frame(Dt);
            Assert.That(scene.Trucks.Landings, Is.EqualTo(driver.Level.Picture.CubeCount));
            scene.Quality.Celebrate();
            Assert.That((scene.Fx.Emitted, scene.Fx.LiveParticles, scene.Fx.PendingBursts), Is.EqualTo((0, 0, 0)), "nothing at all");
        }

        [UnityTest]
        public IEnumerator APauseHoldsTheEffectsStill()
        {
            GameSessionDriver driver = Launch(VisualProfile.High);
            yield return null;
            for (int f = 0; f < 3000 && scene.Fx.LiveParticles == 0; f++)
            {
                CarefulPlayer.Act(driver.Session, driver.Tap);
                driver.Frame(Dt);
            }
            Assert.That(scene.Fx.Speed, Is.EqualTo(3f), "the effects play at the game's speed");
            scene.Quality.Celebrate();
            driver.Paused = true;
            driver.Frame(Dt);
            Assert.That(scene.Fx.Paused && scene.Fx.System.isPaused, Is.True);
            var poses = new List<Vector2>();
            foreach (TruckMotion m in driver.Session.Fleet.OnRoad)
                if (scene.Trucks.VisualOf(m) is TruckVisual v) poses.Add(v.BodyPose);
            int live = scene.Fx.LiveParticles;
            for (int k = 0; k < 40; k++)
            {
                driver.Frame(Dt);
                yield return null;
            }
            Assert.That(scene.Fx.LiveParticles, Is.EqualTo(live), "no particle dies while paused");
            Assert.That(scene.Fx.PendingBursts, Is.EqualTo(1), "the second wave waits");
            int i = 0;
            foreach (TruckMotion m in driver.Session.Fleet.OnRoad)
                if (scene.Trucks.VisualOf(m) is TruckVisual v) Assert.That(v.BodyPose, Is.EqualTo(poses[i++]), "the trucks hold their poses");

            driver.Paused = false;
            driver.Frame(Dt);
            Assert.That(scene.Fx.Paused || scene.Fx.System.isPaused, Is.False);
            float until = Time.realtimeSinceStartup + 3f;
            while (scene.Fx.PendingBursts > 0 && Time.realtimeSinceStartup < until) yield return null;
            Assert.That(scene.Fx.PendingBursts, Is.EqualTo(0), "resumed, it comes");
        }

        [UnityTest]
        public IEnumerator TheSameSeedMakesTheSameEffects()
        {
            var a = new GameObject("Fx A").AddComponent<ParticleFx>();
            var b = new GameObject("Fx B").AddComponent<ParticleFx>();
            try
            {
                foreach (ParticleFx fx in new[] { a, b })
                {
                    fx.Profile = VisualProfile.High;
                    fx.Seed(1234);
                    fx.Dust(Vector3.zero, 0.3f);
                    fx.Sparkle(Vector3.one, Color.red, 1f);
                    fx.Confetti(Vector3.up, new[] { Color.green, Color.blue }, 4f);
                }
                var pa = new ParticleSystem.Particle[a.LiveParticles];
                var pb = new ParticleSystem.Particle[b.LiveParticles];
                Assert.That(pa.Length, Is.EqualTo(pb.Length));
                Assert.That(pa.Length, Is.GreaterThan(0));
                a.System.GetParticles(pa);
                b.System.GetParticles(pb);
                for (int k = 0; k < pa.Length; k++)
                {
                    Assert.That(pa[k].position, Is.EqualTo(pb[k].position), $"particle {k}");
                    Assert.That(pa[k].velocity, Is.EqualTo(pb[k].velocity), $"particle {k}");
                }
                // The pool's ceiling: a flood is cut to it.
                a.Profile = VisualProfile.Low;
                a.Clear();
                for (int k = 0; k < 100; k++) a.Dust(Vector3.zero, 0.3f);
                Assert.That(a.LiveParticles, Is.EqualTo(VisualProfile.Low.MaxParticles));
                Assert.That(a.Dropped, Is.GreaterThan(0));
            }
            finally
            {
                Object.DestroyImmediate(a.gameObject);
                Object.DestroyImmediate(b.gameObject);
            }
            yield return null;
        }
    }
}
