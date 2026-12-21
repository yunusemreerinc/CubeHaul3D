using System.Collections;
using System.IO;
using System.Linq;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Flow;
using CubeHaul.Gameplay.Hud;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Trucks;
using CubeHaul.Levels;
using CubeHaul.Presentation;
using CubeHaul.Presentation.Session;
using CubeHaul.Presentation.Trucks;
using CubeHaul.UI;
using CubeHaul.UI.Hud;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace CubeHaul.Tests.PlayMode
{
    /// <summary>
    /// Task 48 in Play Mode (docs/TRUCKS.md): the big truck sample in the game scene. A big truck is a little bigger, has
    /// high sides on its bed and a pip per cube it can haul over it; its cubes fly one by one into their own places in the
    /// bed (CargoLook), each landing with its own puff, and the pips fill as they land. Every cube lands once, the level is
    /// won; a truck the pool gives to a classic level afterwards shows none of it.
    /// </summary>
    public class BigTruckSceneTests
    {
        const string SamplePath = "LevelFormat/examples/heavy-haul.level.json";
        const float Dt = 1 / 60f;

        GameSceneComposer.Composition scene;

        [TearDown]
        public void TearDown()
        {
            if (scene != null) Object.DestroyImmediate(scene.Root);
            scene = null;
        }

        static LevelDefinition Sample()
        {
            LevelReadResult r = LevelDefinitionReader.Read(File.ReadAllText(SamplePath));
            Assert.That(r.Ok, Is.True, string.Join("; ", r.Errors));
            return r.Level;
        }

        GameSessionDriver Launch()
        {
            scene = GameSceneComposer.Compose();
            GameSessionDriver driver = scene.Session;
            driver.PlayOnStart = false;
            driver.AutoPlay = false;
            driver.enabled = false;
            scene.Trucks.AutoStep = false;
            Assert.That(driver.Play(Sample()), Is.True);
            return driver;
        }

        static void Frame(GameSessionDriver driver)
        {
            CarefulPlayer.Act(driver.Session, driver.Tap);
            driver.Frame(Dt);
        }

        [UnityTest]
        public IEnumerator ABigTruckShowsItsSidesItsPipsAndLoadsCubeByCube()
        {
            GameSessionDriver driver = Launch();
            yield return null;
            TruckFleetView trucks = scene.Trucks;
            TruckMotion big = null;
            driver.Session.TruckSent += t => big = big ?? t;
            for (int f = 0; f < 3000 && big == null; f++) Frame(driver);
            Assert.That(big, Is.Not.Null);
            Assert.That(big.Capacity, Is.EqualTo(2));
            TruckVisual v = trucks.VisualOf(big);
            Assert.That(v.Capacity, Is.EqualTo(2));
            Assert.That(v.Rails.Count(r => r.gameObject.activeSelf), Is.EqualTo(3), "high sides on the bed");
            Assert.That(v.Pips.Count(p => p.gameObject.activeSelf), Is.EqualTo(2), "a pip a cube it can haul");
            Assert.That((v.PipsFilled, v.CargoShown, v.Cargo.enabled), Is.EqualTo((0, 0, false)), "empty; the cargo is the stack");

            // Up on the board: the body a little bigger than a classic truck's. Fully up at both ends of the step drawn:
            // the view draws between the last two steps, so with only the newest at 1 the scale could still be climbing.
            for (int f = 0; f < 3000 && !(big.State == TruckState.Out && big.Fade >= 1 && big.PreviousFade >= 1); f++) Frame(driver);
            float expected = (float)(big.CarScale * CargoLook.BodyScale(2) * WorldMapper.UnitsPerDesign);
            Assert.That(v.transform.localScale.x, Is.EqualTo(expected).Within(expected * 1e-3f));

            // The first cube: it flies into the first place and lands there.
            for (int f = 0; f < 3000 && big.State != TruckState.Load; f++) Frame(driver);
            Assert.That(trucks.LoadingCubeOf(big), Is.Not.Null, "lifted off the board");
            int landings = trucks.Landings;
            for (int f = 0; f < 3000 && big.CargoShown < 1; f++) Frame(driver);
            Assert.That((v.CargoShown, v.Stack[0].enabled, v.Stack[1].enabled, v.PipsFilled), Is.EqualTo((1, true, false, 1)));
            // Counted for this truck: other trucks keep landing cubes meanwhile.
            Assert.That(trucks.LandingsOf(big), Is.EqualTo(1), "one puff");
            Assert.That(trucks.Landings, Is.GreaterThanOrEqualTo(landings + 1));
            Assert.That(v.Pips[0].sharedMaterial, Is.SameAs(v.Cargo.sharedMaterial), "the pip in the cube's color");
            Assert.That(v.Pips[1].sharedMaterial, Is.Not.SameAs(v.Cargo.sharedMaterial), "the room left");

            // On to the second cube, then into the second place.
            Assert.That(big.GoesOn, Is.True);
            for (int f = 0; f < 3000 && !(big.State == TruckState.Load && big.Load == 2); f++) Frame(driver);
            GameObject flying = trucks.LoadingCubeOf(big);
            Assert.That(flying, Is.Not.Null, "the second cube lifted");
            float start = Flat(flying.transform.position, v.CargoAnchor(1).position);
            for (int f = 0; f < 10 && trucks.LoadingCubeOf(big) != null; f++) Frame(driver);
            if (trucks.LoadingCubeOf(big) != null)
                Assert.That(Flat(flying.transform.position, v.CargoAnchor(1).position), Is.LessThan(start), "toward its own place");
            for (int f = 0; f < 3000 && big.CargoShown < 2; f++) Frame(driver);
            Assert.That((v.CargoShown, v.Stack[0].enabled, v.Stack[1].enabled, v.PipsFilled), Is.EqualTo((2, true, true, 2)));
            Assert.That(trucks.LandingsOf(big), Is.EqualTo(2), "its own puff");
            Assert.That(trucks.Landings, Is.GreaterThanOrEqualTo(landings + 2));
            Assert.That(Vector3.Distance(v.CargoAnchor(0).position, v.CargoAnchor(1).position), Is.GreaterThan(0.01f), "two places");
        }

        /// <summary>The distance over the ground (the cube's arc up and down left out).</summary>
        static float Flat(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;

        [UnityTest]
        public IEnumerator EveryCubeLandsOnceAndTheSampleIsWon()
        {
            GameSessionDriver driver = Launch();
            yield return null;
            TruckFleetView trucks = scene.Trucks;
            int sent = 0;
            driver.Session.TruckSent += _ => sent++;
            for (int f = 0; f < 40_000 && driver.Screen == FlowScreen.Playing; f++) Frame(driver);
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Won));
            int cubes = Sample().CubeCount;
            for (int f = 0; f < 1200 && driver.Session.Fleet.OnRoad.Count > 0; f++) driver.Frame(Dt);
            Assert.That(trucks.Lifts, Is.EqualTo(cubes), "every cube lifted once");
            Assert.That(trucks.Landings, Is.EqualTo(cubes), "every cube landed once");
            Assert.That(trucks.FinalLandings, Is.EqualTo(1));
            Assert.That(sent, Is.LessThan(cubes), "fewer trucks than cubes");
            Assert.That(trucks.Emerges, Is.EqualTo(sent), "a truck climbs out of the tunnel once, whatever its legs");
        }

        [UnityTest]
        public IEnumerator EveryCrateShowsTheTrucksItSendsWithATimesTwoBadgeAndClassicOnesNone()
        {
            GameSessionDriver driver = Launch();
            yield return null;
            yield return null;
            GameState state = driver.Session.Game.State;
            CrateWidget front = scene.PlayArea.TrayWidget(0, 0);
            Assert.That(front.Visible, Is.True);
            Assert.That((front.Label.text, front.Badge?.text), Is.EqualTo(("3", "\u00d72")), "six cubes: three trucks of two");
            int docked = 0;
            for (int f = 0; f < 1500; f++)
            {
                Frame(driver);
                yield return null;
                for (int k = 0; k < state.SlotCount; k++)
                {
                    if (driver.Session.Scheduler.IsFlying(k) || !(state.SlotAt(k) is Crate crate)) continue;
                    CrateWidget w = scene.PlayArea.SlotWidget(k);
                    if (!w.Visible) continue;
                    docked++;
                    Assert.That((w.Label.text, w.Badge?.text), Is.EqualTo((HudModel.TrucksToGo(crate, 2).ToString(), "\u00d72")), $"frame {f} slot {k}");
                }
                if (docked > 30) break;
            }
            Assert.That(docked, Is.GreaterThan(0));

            LevelRepository repo = LevelRepository.LoadDirectory("Assets/_CubeHaul/Levels/Content").ThrowIfErrors();
            Assert.That(driver.Play(repo.Get("strawberry")), Is.True);
            yield return null;
            yield return null;
            CrateWidget classic = scene.PlayArea.TrayWidget(0, 0);
            Assert.That(classic.Badge, Is.Null, "a classic crate: no badge");
            Assert.That(classic.Label.text, Is.EqualTo(driver.Session.Game.State.Front(0).Count.ToString()), "and its cubes, as before");
        }

        [UnityTest]
        public IEnumerator APooledTruckOnAClassicLevelShowsNoneOfIt()
        {
            GameSessionDriver driver = Launch();
            yield return null;
            for (int f = 0; f < 600; f++) Frame(driver);
            Assert.That(scene.Trucks.ActiveCount, Is.GreaterThan(0));
            LevelRepository repo = LevelRepository.LoadDirectory("Assets/_CubeHaul/Levels/Content").ThrowIfErrors();
            Assert.That(driver.Play(repo.Get("strawberry")), Is.True);
            yield return null;
            int seen = 0;
            for (int f = 0; f < 1200; f++)
            {
                Frame(driver);
                foreach (TruckMotion m in driver.Session.Fleet.OnRoad)
                {
                    TruckVisual v = scene.Trucks.VisualOf(m);
                    if (v == null) continue;
                    seen++;
                    Assert.That((m.Capacity, v.Capacity, v.Cargo.enabled), Is.EqualTo((1, 1, true)));
                    Assert.That(v.Rails.Any(r => r.gameObject.activeSelf) || v.Pips.Any(p => p.gameObject.activeSelf) || v.Stack.Any(s => s.gameObject.activeSelf), Is.False);
                }
            }
            Assert.That(seen, Is.GreaterThan(0));
        }
    }
}
