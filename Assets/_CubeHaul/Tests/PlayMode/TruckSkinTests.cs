using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CubeHaul.Gameplay.Economy;
using CubeHaul.Gameplay.Flow;
using CubeHaul.Gameplay.Garage;
using CubeHaul.Gameplay.Grid;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Gameplay.Roads;
using CubeHaul.Gameplay.Trucks;
using CubeHaul.Levels;
using CubeHaul.Presentation.Session;
using CubeHaul.Presentation.Trucks;
using CubeHaul.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CubeHaul.Tests.PlayMode
{
    /// <summary>
    /// Task 38 acceptance (docs/TRUCK_SKINS.md): every truck model is built on the same frame (pivot, facing, wheels,
    /// bed, cargo anchor, blob shadow), is painted in the crate's color and merged like the classic truck, drives exactly
    /// the same trip and carries its cube at the same point of its bed. The skin the player unlocks and chooses (saved by
    /// its id) drives from then on; a missing skin id drives the standard truck.
    /// </summary>
    public class TruckSkinTests
    {
        const float Dt = 1 / 60f;

        GameSceneComposer.Composition scene;
        readonly List<GameObject> extra = new List<GameObject>();
        string dir;

        [SetUp]
        public void SetUp() => dir = Path.Combine(Path.GetTempPath(), "cubehaul-skins-" + Guid.NewGuid().ToString("N"));

        [TearDown]
        public void TearDown()
        {
            if (scene != null) UnityEngine.Object.DestroyImmediate(scene.Root);
            scene = null;
            foreach (GameObject go in extra) if (go != null) UnityEngine.Object.DestroyImmediate(go);
            extra.Clear();
            if (Directory.Exists(dir)) Directory.Delete(dir, true);
        }

        string SavePath => Path.Combine(dir, "progress.json");
        string SavedText => File.Exists(SavePath) ? File.ReadAllText(SavePath) : "";

        static LevelDefinition Strawberry() => LevelRepository.LoadDirectory("Assets/_CubeHaul/Levels/Content").ThrowIfErrors().Get("strawberry");

        static Vector3 Local(Transform t, string path)
        {
            Transform part = t.Find(path);
            Assert.That(part, Is.Not.Null, path);
            return part.localPosition;
        }

        // ---- The models ----

        [Test]
        public void EveryModelIsBuiltOnTheSameFrame()
        {
            TruckVisual classic = TruckModelBuilder.Build();
            extra.Add(classic.gameObject);
            foreach (string model in TruckModels.All)
            {
                TruckVisual truck = TruckModelBuilder.Build(TruckModelBuilder.SharedMaterials(), model);
                extra.Add(truck.gameObject);
                Transform t = truck.transform;
                Assert.That(truck.Model, Is.EqualTo(model));
                Assert.That(truck.ModelVersion, Is.EqualTo(TruckModelBuilder.ModelVersion));
                Assert.That(truck.GetComponentsInChildren<Collider>(true), Is.Empty, model + ": no physics");

                // The cargo anchor: the cube sits at the same point on every model, on the bed floor.
                Assert.That(truck.Cargo, Is.Not.Null, model);
                Assert.That(truck.Cargo.transform.parent.name, Is.EqualTo("Bed"), model);
                Assert.That(truck.Cargo.transform.localPosition, Is.EqualTo(TruckModelBuilder.CargoAnchor), model);
                Assert.That(truck.Cargo.transform.localScale, Is.EqualTo(Vector3.one * TruckModelBuilder.CargoSize), model);
                Assert.That(truck.Cargo.gameObject.activeSelf, Is.False, model + ": empty until it loads");
                Transform floor = t.Find("Bed/Floor");
                Assert.That(floor.localPosition.y + floor.localScale.y / 2, Is.EqualTo(TruckModelBuilder.CargoAnchor.y - TruckModelBuilder.CargoSize / 2).Within(1e-4f),
                    model + ": the cube rests on the floor");
                foreach (string part in new[] { "Body/Chassis", "Bed/Floor", "Bed/Side L", "Bed/Side R", "Bed/Tailgate" })
                    Assert.That(Local(t, part), Is.EqualTo(Local(classic.transform, part)), model + ": " + part);

                // The wheels: four hubs at the classic places, each touching the ground, rolling by its own radius.
                Assert.That(truck.Wheels.Length, Is.EqualTo(4), model);
                for (int i = 0; i < 4; i++)
                {
                    Vector3 hub = truck.Wheels[i].localPosition, at = classic.Wheels[i].localPosition;
                    Assert.That(new Vector2(hub.x, hub.z), Is.EqualTo(new Vector2(at.x, at.z)), model + " " + truck.Wheels[i].name);
                    Assert.That(hub.y, Is.EqualTo(TruckModelBuilder.ShapeOf(model).WheelRadius).Within(1e-4f), model);
                }

                // Recolorable: the cab in the crate's color, the bed in its shade, a lighter accent.
                Assert.That(truck.Paint, Has.Member(t.Find("Cabin/Cab").GetComponent<Renderer>()), model);
                Assert.That(truck.Trim, Has.Member(t.Find("Bed/Side L").GetComponent<Renderer>()), model);
                Assert.That(truck.Accent, Is.Not.Empty, model);

                // The blob shadow, off until a quality level asks for it.
                Assert.That(truck.BlobShadow, Is.Not.Null, model);
                Assert.That(truck.BlobShadow.gameObject.activeSelf, Is.False, model);
                Assert.That(truck.BlobShadow.transform.localScale, Is.EqualTo(classic.BlobShadow.transform.localScale), model);

                // Facing +Z, standing on the ground, the size of cube-hunt's truck (it must fit beside a cube).
                Bounds b = new Bounds(t.position, Vector3.zero);
                foreach (Renderer r in truck.GetComponentsInChildren<Renderer>(true)) if (r.gameObject.activeInHierarchy) b.Encapsulate(r.bounds);
                Assert.That(b.size.z, Is.EqualTo(21.4f).Within(0.6f), model);
                Assert.That(b.size.x, Is.LessThanOrEqualTo(11.4f), model + ": no wider than cube-hunt's truck");
                Assert.That(b.min.y, Is.EqualTo(0f).Within(0.01f), model + ": on the ground");
                Assert.That(t.Find("Cabin/Cab").position.z, Is.GreaterThan(floor.position.z), model + ": cabin in front, bed behind");
                Assert.That(b.max.y, Is.LessThan(TruckVisual.WildMarkAt.y - 2.1f), model + ": the Wild Truck's mark floats clear");
            }
        }

        [Test]
        public void AnUnknownModelIsTheClassicOne()
        {
            TruckVisual truck = TruckModelBuilder.Build(null, "tank");
            extra.Add(truck.gameObject);
            Assert.That(truck.Model, Is.EqualTo(TruckModels.Classic));
            Assert.That(truck.transform.Find("Cabin/Hood"), Is.Not.Null);
        }

        [Test]
        public void ModelsWithoutAPrefabAreBuiltOnceAndShareTheirMaterials()
        {
            var go = new GameObject("skins");
            extra.Add(go);
            var library = go.AddComponent<TruckSkinLibrary>();
            Assert.That(library.ModelFor(TruckModels.Classic, null), Is.Null, "classic: the pool's own placeholder");
            TruckVisual mini = library.ModelFor(TruckModels.Mini, null);
            Assert.That(mini, Is.Not.Null);
            Assert.That(mini.gameObject.activeSelf, Is.False, "a hidden template");
            Assert.That(library.ModelFor(TruckModels.Mini, null), Is.SameAs(mini), "built once");
            TruckVisual retro = library.ModelFor(TruckModels.Retro, null);
            Assert.That(library.BuiltCount, Is.EqualTo(2));
            Assert.That(library.ModelFor("tank", null), Is.Null, "unknown: classic");
            Assert.That(retro.Wheels[0].GetComponentInChildren<Renderer>().sharedMaterial, Is.SameAs(mini.Wheels[0].GetComponentInChildren<Renderer>().sharedMaterial),
                "the same tire material on every model: they batch together");
            Assert.That(retro.transform.Find("Cabin/Windshield").GetComponent<Renderer>().sharedMaterial,
                Is.SameAs(mini.transform.Find("Cabin/Windshield").GetComponent<Renderer>().sharedMaterial));
            Assert.That(mini.Paint[0].sharedMaterial.enableInstancing, Is.True);
            // A prefab given for a model is used instead.
            library.SetModel(TruckModels.Mini, retro);
            Assert.That(library.ModelFor(TruckModels.Mini, null), Is.SameAs(retro));
            TruckVisual standard = TruckModelBuilder.Build();
            extra.Add(standard.gameObject);
            Assert.That(library.ModelFor(TruckModels.Classic, standard), Is.SameAs(standard), "classic: the scene's own truck");
        }

        // ---- The same trip in every model ----

        /// <summary>One truck's trip in this model: its pose each frame; the cargo checked at the bed's anchor.</summary>
        IEnumerator Trip(string model, List<(Vector3 at, Quaternion facing)> trace)
        {
            scene = GameSceneComposer.Compose();
            LevelDefinition level = Strawberry();
            var board = level.CreateBoard();
            scene.Grid.Show(level.Picture);
            scene.Grid.Bind(board);
            TruckFleetView fleet = scene.Trucks;
            fleet.AutoStep = false;
            fleet.UsePrefab(scene.TruckSkins.ModelFor(model, null));
            RoadPathPlanner roads = RoadPathPlanner.ForBoard(board);
            int cell = board.PickTarget(0);
            board.Claim(cell);
            PaletteColor red = PaletteColor.Parse(level.Picture.Palette[0]);
            TruckMotion motion = fleet.Send(roads.PlanTruck(cell), roads.Center(cell), roads.CellSize, roads.Ring, red);
            TruckVisual truck = fleet.VisualOf(motion);
            Assert.That(truck.Model, Is.EqualTo(model));
            bool returned = false, landed = false;
            fleet.Arrived += m => board.Eat(m.Cell);
            fleet.Returned += m => returned = true;
            for (int frame = 0; frame < 6000 && !returned; frame++)
            {
                fleet.Step(Dt);
                if (frame == 30) yield return null; // a frame in Play mode: the body is merged
                if (!truck.gameObject.activeSelf) continue;
                trace.Add((truck.transform.position, truck.transform.rotation));
                if (motion.CargoVisible)
                {
                    landed = true;
                    Assert.That(truck.Cargo.gameObject.activeSelf, Is.True, model);
                    // The bed leans with the body (Task 40, TruckFeel): the anchor in the body as it sits now.
                    Transform body = truck.MergedBody != null ? truck.MergedBody.transform : truck.transform;
                    Vector3 anchor = body.TransformPoint(TruckModelBuilder.CargoAnchor);
                    Assert.That(Vector3.Distance(truck.Cargo.transform.position, anchor), Is.LessThan(1e-3f), model + ": the cube sits at the bed's anchor");
                }
            }
            Assert.That(returned && landed, Is.True, $"{model}: loaded {landed}, back {returned}");

            // Painted in the crate's color and merged into one renderer, like the classic truck.
            Assert.That(truck.MergedBody, Is.Not.Null, model + ": merged");
            Assert.That(truck.MergedBody.sharedMaterials, Has.Member(truck.Paint[0].sharedMaterial), model);
            Color32 paint = truck.Paint[0].sharedMaterial.GetColor("_BaseColor");
            Assert.That((paint.r, paint.g, paint.b), Is.EqualTo((red.R, red.G, red.B)), model + ": the crate's color");
            UnityEngine.Object.DestroyImmediate(scene.Root);
            scene = null;
        }

        [UnityTest]
        public IEnumerator EveryModelDrivesTheSameTripAndCarriesTheCubeInItsBed()
        {
            List<(Vector3 at, Quaternion facing)> classic = null;
            foreach (string model in TruckModels.All)
            {
                var trace = new List<(Vector3, Quaternion)>();
                IEnumerator trip = Trip(model, trace);
                while (trip.MoveNext()) yield return trip.Current;
                // Out of the tunnel, to the cube and back down (about 76 frames for this cube, near the road).
                Assert.That(trace.Count, Is.GreaterThan(30), model);
                if (classic == null)
                {
                    classic = trace;
                    continue;
                }
                Assert.That(trace.Count, Is.EqualTo(classic.Count), model + ": as many frames out");
                for (int i = 0; i < trace.Count; i++)
                {
                    Assert.That(Vector3.Distance(trace[i].Item1, classic[i].at), Is.LessThan(1e-5f), $"{model}, frame {i}: where the classic truck is");
                    Assert.That(Quaternion.Angle(trace[i].Item2, classic[i].facing), Is.LessThan(1e-3f), $"{model}, frame {i}: facing the same way");
                }
            }
        }

        // ---- The player's skin in the game ----

        static string OneSlot(string id) => @"{
  ""schemaVersion"": 1, ""levelId"": """ + id + @""", ""themeId"": ""default"", ""name"": ""One slot"",
  ""picture"": { ""width"": 1, ""height"": 2, ""palette"": [""#e8424f"", ""#3fb6f2""], ""cells"": [1, 0] },
  ""edges"": ""bottom"", ""slotCount"": 1,
  ""tray"": { ""columns"": [ [ { ""id"": 0, ""color"": 1, ""count"": 1 } ], [ { ""id"": 1, ""color"": 0, ""count"": 1 } ] ] }
}";

        GameSessionDriver Launch(bool economy)
        {
            if (scene != null) UnityEngine.Object.DestroyImmediate(scene.Root);
            scene = GameSceneComposer.Compose();
            GameSessionDriver driver = scene.Session;
            driver.PlayOnStart = false;
            driver.enabled = false;
            scene.Trucks.AutoStep = false;
            driver.UseLevels(LevelRepository.Load(new[]
            {
                new LevelSource("level-01-skin-a.level.json", OneSlot("skin-a")),
                new LevelSource("level-02-skin-b.level.json", OneSlot("skin-b")),
            }).ThrowIfErrors());
            driver.UseProgressFile(SavePath);
            driver.EconomyEnabled = economy;
            scene.Navigation.ReadBackKey = false;
            return driver;
        }

        int Tap(int col) => scene.PlayArea.TapColumn(col, "test");

        /// <summary>Wins the one-slot level, checking every truck out is the <paramref name="model"/>.</summary>
        void WinCleanly(GameSessionDriver driver, string model)
        {
            int seen = 0;
            void Check()
            {
                foreach (TruckMotion m in driver.Session.Fleet.OnRoad)
                    if (scene.Trucks.VisualOf(m) is TruckVisual v)
                    {
                        Assert.That(v.Model, Is.EqualTo(model));
                        seen++;
                    }
            }
            Assert.That(Tap(1), Is.GreaterThanOrEqualTo(0), "red");
            for (int f = 0; f < 3000 && !driver.Session.Game.State.CanTap(0); f++)
            {
                driver.Frame(Dt);
                Check();
            }
            Assert.That(Tap(0), Is.GreaterThanOrEqualTo(0), "blue");
            for (int f = 0; f < 5000 && driver.Screen != FlowScreen.Won; f++)
            {
                driver.Frame(Dt);
                Check();
            }
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Won));
            Assert.That(seen, Is.GreaterThan(0), "trucks were seen");
        }

        [UnityTest]
        public IEnumerator AnUnlockedAndChosenSkinDrivesAndIsSaved()
        {
            yield return null;
            GameSessionDriver driver = Launch(economy: true);
            Assert.That(driver.OpenLevel("skin-a", false), Is.True);
            yield return null;
            Assert.That(driver.EquippedSkin.Id, Is.EqualTo("classic"));
            Assert.That(scene.Trucks.Prefab, Is.Null, "the standard truck (composed without a prefab: the built-in one)");
            Assert.That(driver.Economy, Is.Not.Null, "opened first");
            driver.Progress.Wallet = Wallet.Restore(200, 0, true, null);
            int changed = 0;
            driver.SkinChanged += _ => changed++;

            // Not owned: cannot be chosen; nothing saved.
            string before = SavedText;
            Assert.That(driver.TryEquipSkin("mini"), Is.EqualTo(SkinRefusal.NotOwned));
            Assert.That((SavedText, changed), Is.EqualTo((before, 0)));

            // Bought (150 of 200 coins), saved with the coins in one snapshot; then chosen.
            SkinUnlock bought = driver.TryUnlockSkin("mini");
            Assert.That(bought.Ok, Is.True, bought.ToString());
            StringAssert.Contains("\"ownedSkinIds\": [\"mini\"]", SavedText);
            StringAssert.Contains("\"balance\": 50", SavedText);
            Assert.That(driver.TryEquipSkin("mini"), Is.EqualTo(SkinRefusal.None));
            StringAssert.Contains("\"selectedSkinId\": \"mini\"", SavedText);
            Assert.That(changed, Is.EqualTo(2));
            Assert.That(scene.Trucks.Prefab, Is.Not.Null, "no truck out: the model changes at once");
            Assert.That(scene.Trucks.Prefab.Model, Is.EqualTo(TruckModels.Mini));

            // A refused unlock pays nothing and saves nothing.
            before = SavedText;
            Assert.That(driver.TryUnlockSkin("electric").Refusal, Is.EqualTo(SkinRefusal.NotEnoughCoins));
            Assert.That((driver.Coins, SavedText, changed), Is.EqualTo((50, before, 2)));

            // The level plays with the mini; the rules are the same.
            WinCleanly(driver, TruckModels.Mini);

            // The next start of the game: the save still drives the mini.
            driver = Launch(economy: true);
            Assert.That(driver.OpenLevel("skin-b", false), Is.True);
            yield return null;
            Assert.That(driver.EquippedSkin.Id, Is.EqualTo("mini"));
            Assert.That(scene.Trucks.Prefab.Model, Is.EqualTo(TruckModels.Mini));
            Assert.That(driver.Coins, Is.EqualTo(50 + 20 + 10 + 15), "the win paid its stars once, nothing else changed");

            // Back to the classic truck: always owned.
            Assert.That(driver.TryEquipSkin("classic"), Is.EqualTo(SkinRefusal.None));
            Assert.That(scene.Trucks.Prefab, Is.Null);
        }

        [UnityTest]
        public IEnumerator ASkinChosenWhileTrucksAreOutDrivesFromTheNextLevel()
        {
            yield return null;
            GameSessionDriver driver = Launch(economy: false);
            // Retro: 10 levels completed (a progress condition; free with the economy off).
            PlayerProgress p = driver.Progress;
            for (int i = 0; i < 10; i++) p.RecordStars("done-" + i, 1);
            p.ResultSequence = 10;
            Assert.That(driver.OpenLevel("skin-a", false), Is.True);
            yield return null;
            Assert.That(Tap(1), Is.GreaterThanOrEqualTo(0));
            for (int f = 0; f < 600 && scene.Trucks.ActiveCount == 0; f++) driver.Frame(Dt);
            Assert.That(scene.Trucks.ActiveCount, Is.GreaterThan(0), "a truck is out");
            Assert.That(driver.TryUnlockSkin("retro").Ok, Is.True);
            Assert.That(driver.TryEquipSkin("retro"), Is.EqualTo(SkinRefusal.None));
            Assert.That(scene.Trucks.Prefab, Is.Null, "the trucks out are not swapped under the player");
            // The next level started: the same one again (skin-b opens only once skin-a is won).
            Assert.That(driver.OpenLevel("skin-a", false), Is.True);
            yield return null;
            Assert.That(scene.Trucks.Prefab.Model, Is.EqualTo(TruckModels.Retro), "the next level");
        }

        [UnityTest]
        public IEnumerator AMissingSkinIdDrivesTheStandardTruck()
        {
            yield return null;
            // A save that chose a skin this version does not have (removed, or from a newer catalog).
            Directory.CreateDirectory(dir);
            File.WriteAllText(SavePath, ProgressCodec.Write(new PlayerProgress { Garage = GarageState.Restore(new[] { "rocket" }, "rocket") }));
            GameSessionDriver driver = Launch(economy: false);
            Assert.That(driver.OpenLevel("skin-a", false), Is.True);
            yield return null;
            Assert.That(driver.EquippedSkin.Id, Is.EqualTo("classic"));
            Assert.That(scene.Trucks.Prefab, Is.Null, "the standard truck");
            Assert.That(driver.Progress.Garage.SelectedSkinId, Is.EqualTo("rocket"), "kept in the save as it is");
            WinCleanly(driver, TruckModels.Classic);
        }
    }
}
