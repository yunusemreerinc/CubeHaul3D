using System;
using System.Collections;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Visual;
using CubeHaul.Levels;
using CubeHaul.Presentation.Session;
using CubeHaul.Presentation.Trucks;
using CubeHaul.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace CubeHaul.Tests.PlayMode
{
    /// <summary>
    /// Task 18 acceptance (docs/VISUALS.md): the game scene is clearly 3D (a tilted orthographic camera, rounded glossy cubes,
    /// a road with lines, walls and a ramp portal, a warm sun and ambient light), and on the Low quality level it stays
    /// readable and keeps its effects: the cube lifting into the bed and settling, dust, landing puffs, blob shadows
    /// under the trucks in place of shadow maps, the win confetti.
    /// </summary>
    public class VisualSceneTests
    {
        const float Dt = 1 / 60f;

        GameSceneComposer.Composition scene;
        int qualityBefore;

        [SetUp]
        public void SetUp() => qualityBefore = QualitySettings.GetQualityLevel();

        [TearDown]
        public void TearDown()
        {
            if (scene != null) Object.Destroy(scene.Root);
            scene = null;
            QualitySettings.SetQualityLevel(qualityBefore, true);
        }

        static LevelDefinition Strawberry() => LevelRepository.LoadDirectory("Assets/_CubeHaul/Levels/Content").ThrowIfErrors().Get("strawberry");

        static void UseQuality(string name)
        {
            int level = Array.IndexOf(QualitySettings.names, name);
            Assert.That(level, Is.GreaterThanOrEqualTo(0), $"a quality level named {name} (ProjectSettings ▸ Quality)");
            QualitySettings.SetQualityLevel(level, true);
        }

        GameSessionDriver Compose()
        {
            scene = GameSceneComposer.Compose();
            GameSessionDriver driver = scene.Session;
            driver.PlayOnStart = false;
            driver.enabled = false;
            scene.Trucks.AutoStep = false;
            return driver;
        }

        [UnityTest]
        public IEnumerator TheBoardIsClearly3D()
        {
            GameSessionDriver driver = Compose();
            driver.UseLevels(LevelRepository.LoadDirectory("Assets/_CubeHaul/Levels/Content").ThrowIfErrors());
            driver.LoadLevel(0);
            LevelDefinition level = driver.Level;
            yield return null;
            yield return null;

            // A tilted orthographic camera, no yaw.
            Assert.That(scene.Camera.orthographic, Is.True);
            Assert.That(scene.Rig.Pitch, Is.EqualTo(55f));
            Assert.That(scene.Camera.transform.eulerAngles.x, Is.EqualTo(55f).Within(0.01f));
            Assert.That(scene.Camera.transform.eulerAngles.y, Is.EqualTo(0f).Within(0.01f));

            // Rounded, glossy cubes; the light is warm, from above, with a three-colour ambient.
            Assert.That(scene.Grid.CubeMeshShared.vertexCount, Is.EqualTo(216), "rounded cubes");
            Material cubeMaterial = scene.Grid.MaterialOf(0);
            Assert.That(cubeMaterial.GetFloat("_Smoothness"), Is.GreaterThan(0.5f), "glossy");
            Assert.That(scene.Sun.intensity, Is.GreaterThan(1f));
            Assert.That(scene.Sun.transform.forward.y, Is.LessThan(-0.5f), "the sun shines down");
            Assert.That(RenderSettings.ambientMode, Is.EqualTo(AmbientMode.Trilight));

            // The wooden table fills the whole view round the board: every screen corner looks down onto it.
            Renderer table = scene.Table.Renderer;
            Assert.That(table, Is.Not.Null);
            Assert.That(scene.Table.Texture.width, Is.EqualTo(256));
            foreach (Vector2 corner in new[] { Vector2.zero, Vector2.right, Vector2.up, Vector2.one })
            {
                Ray ray = scene.Camera.ViewportPointToRay(new Vector3(corner.x, corner.y, 0));
                float y = table.bounds.max.y;
                float t = (y - ray.origin.y) / ray.direction.y;
                Vector3 hit = ray.origin + ray.direction * t;
                Assert.That(hit.x > table.bounds.min.x && hit.x < table.bounds.max.x && hit.z > table.bounds.min.z && hit.z < table.bounds.max.z, Is.True,
                    $"the view's corner {corner} lands on the table at {hit} ({table.bounds})");
            }
            Assert.That(table.bounds.max.y, Is.LessThan(0f), "under the board");

            // The road: asphalt, curbs, edge lines, a dashed center line, the driveway's lanes, walls, the ramp portal.
            foreach (string part in new[] { "Asphalt", "Curb", "EdgeLine", "CenterDash", "LaneDash", "Portal", "Tunnel", "Lamp" })
            {
                Mesh mesh = scene.Road.MeshOf(part);
                Assert.That(mesh, Is.Not.Null, part);
                Assert.That(mesh.vertexCount, Is.GreaterThan(0), part);
            }
            Mesh walls = scene.Road.MeshOf("Wall");
            if (level.Edges == OpenEdges.All) Assert.That(walls == null || walls.vertexCount == 0, Is.True, "no closed side, no wall");
            else Assert.That(walls.vertexCount, Is.GreaterThan(0), $"{level.Edges}: walls on the closed sides");
            Assert.That(scene.Preview.Renderers, Has.None.Matches<Renderer>(r => r.name == "Ramp"), "the portal replaces the placeholder ramp");

            // The road and the cubes sit on the board; the walls stand up.
            Bounds road = scene.Road.MeshOf("Asphalt").bounds;
            Assert.That(road.min.y, Is.EqualTo(Presentation.Grid.GridPresenter.BoardTop * Presentation.WorldMapper.UnitsPerDesign).Within(1e-4f));
            if (walls != null && walls.vertexCount > 0) Assert.That(walls.bounds.size.y, Is.GreaterThan(road.size.y * 4));

            // The next level (bottom edge open): brick walls on the top and both sides, standing well above the road.
            driver.NextLevel();
            yield return null;
            Assert.That(driver.Level.Edges, Is.EqualTo(OpenEdges.Bottom));
            walls = scene.Road.MeshOf("Wall");
            Assert.That(walls.vertexCount, Is.EqualTo(3 * 20), "three walls, five faces each");
            Assert.That(walls.bounds.size.y, Is.GreaterThan(scene.Road.MeshOf("Asphalt").bounds.size.y * 4));
            Assert.That(scene.Road.MeshOf("Mortar").vertexCount, Is.EqualTo(3 * 20), "mortar on top of each wall");
            // Taller than the cubes, so they never hide the wall, and brickwork on top: cube-hunt's two staggered
            // courses of bricks set in mortar (draw.ts brickWall).
            float cubeTop = scene.Grid.TopCenter(0).y;
            Assert.That(walls.bounds.max.y, Is.GreaterThan(cubeTop), "the walls stand above the cubes");
            Mesh bricks = scene.Road.MeshOf("Brick");
            Assert.That(bricks.vertexCount / 20, Is.GreaterThan(60), "rows of bricks, not one slab");
            Assert.That(bricks.bounds.max.y, Is.GreaterThan(walls.bounds.max.y), "standing out of the mortar");
            Color brick = scene.Road.transform.Find("Brick").GetComponent<MeshRenderer>().sharedMaterial.GetColor("_BaseColor");
            Color mortar = scene.Road.transform.Find("Mortar").GetComponent<MeshRenderer>().sharedMaterial.GetColor("_BaseColor");
            Assert.That(brick.r, Is.GreaterThan(brick.g + 0.3f), "brick red");
            Assert.That(mortar.g, Is.GreaterThan(brick.g + 0.3f), "light mortar between the bricks");
        }

        [UnityTest]
        public IEnumerator LowStaysReadableAndKeepsItsEffects()
        {
            UseQuality("Low");
            GameSessionDriver driver = Compose();
            driver.AutoPlay = true;
            driver.SetSpeed(2);
            driver.Play(Strawberry());
            yield return null;
            scene.Quality.Apply(true);
            Assert.That(scene.Quality.Profile.Tier, Is.EqualTo(QualityTier.Low));
            Assert.That(scene.Sun.shadows, Is.EqualTo(LightShadows.None), "no shadow maps on Low");
            Assert.That(scene.Trucks.BlobShadows, Is.True, "blob shadows instead");
            Assert.That(scene.Fx.Profile.Tier, Is.EqualTo(QualityTier.Low));
            Assert.That(QualitySettings.renderPipeline != null ? QualitySettings.renderPipeline.name : "", Does.Contain("Low"), "Low's own URP asset");

            bool sawLoading = false, sawBlob = false;
            int frames = 0;
            while ((scene.Trucks.Landings < 5 || !sawLoading || !sawBlob) && frames++ < 1500)
            {
                driver.Frame(Dt);
                sawLoading |= scene.Trucks.LoadingCount > 0;
                foreach (var t in driver.Session.Fleet.OnRoad)
                {
                    TruckVisual v = scene.Trucks.VisualOf(t);
                    if (v != null && v.gameObject.activeSelf && v.BlobShadow != null && v.BlobShadow.gameObject.activeSelf) sawBlob = true;
                }
                if (frames % 300 == 0) yield return null;
            }
            Assert.That(sawLoading, Is.True, "cubes still lift and fly into the beds");
            Assert.That(scene.Trucks.Landings, Is.GreaterThanOrEqualTo(5), "and land in them");
            Assert.That(sawBlob, Is.True, "trucks sit on their blob shadows");
            Assert.That(scene.Fx.Emitted, Is.GreaterThanOrEqualTo(10), "dust and puffs are kept, fewer of them");

            // The win confetti, Low's share of it.
            int before = scene.Fx.Emitted;
            scene.Quality.Celebrate();
            Assert.That(scene.Fx.Emitted - before, Is.EqualTo(VisualProfile.Low.Confetti));
        }

        [UnityTest]
        public IEnumerator HighHasSoftShadowsAndNoBlobs()
        {
            UseQuality("High");
            Compose().Play(Strawberry());
            yield return null;
            scene.Quality.Apply(true);
            Assert.That(scene.Quality.Profile.Tier, Is.EqualTo(QualityTier.High));
            Assert.That(scene.Sun.shadows, Is.EqualTo(LightShadows.Soft));
            Assert.That(scene.Trucks.BlobShadows, Is.False);
            Assert.That(QualitySettings.renderPipeline != null ? QualitySettings.renderPipeline.name : "", Does.Contain("High"));
            // Switching while playing is picked up on the next frame.
            UseQuality("Medium");
            yield return null;
            Assert.That(scene.Quality.Profile.Tier, Is.EqualTo(QualityTier.Medium));
            Assert.That(scene.Sun.shadows, Is.EqualTo(LightShadows.Hard));
        }

        [UnityTest]
        public IEnumerator TheCargoIsOneOfTheBoardsCubesAndSettlesIntoTheBed()
        {
            GameSessionDriver driver = Compose();
            driver.AutoPlay = true;
            driver.Play(Strawberry());
            yield return null;
            Gameplay.Trucks.TruckMotion watched = null;
            driver.Session.CubeCollected += t => watched = watched ?? t;
            for (int f = 0; f < 3000 && watched == null; f++) driver.Frame(Dt);
            Assert.That(watched, Is.Not.Null);
            TruckVisual truck = scene.Trucks.VisualOf(watched);
            Assert.That(truck.Cargo.GetComponent<MeshFilter>().sharedMesh, Is.SameAs(scene.Grid.CubeMeshShared), "the same rounded cube");
            Assert.That(truck.Cargo.sharedMaterial, Is.SameAs(scene.Grid.MaterialOf(watched.Color)), "in the same material");
            Vector3 rest = truck.Cargo.transform.localScale;
            // Until it lands the bed's cube is hidden; when it lands it is a little squashed, then springs back.
            while (watched.State == Gameplay.Trucks.TruckState.Load && !watched.CargoVisible) driver.Frame(Dt);
            driver.Frame(Dt);
            Vector3 landed = truck.Cargo.transform.localScale;
            Assert.That(landed.x, Is.GreaterThan(rest.x * 1.02f), "wider as it lands");
            Assert.That(landed.y, Is.LessThan(rest.y * 0.98f), "and lower");
            while (watched.State == Gameplay.Trucks.TruckState.Load) driver.Frame(Dt);
            driver.Frame(Dt);
            Assert.That(truck.Cargo.transform.localScale.x, Is.EqualTo(rest.x).Within(1e-4f), "back to size for the drive home");
            Assert.That(scene.Trucks.Landings, Is.GreaterThanOrEqualTo(1));
        }
    }
}
