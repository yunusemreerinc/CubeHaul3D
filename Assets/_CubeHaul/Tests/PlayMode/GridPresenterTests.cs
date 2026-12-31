using System.Collections;
using System.Collections.Generic;
using System.Linq;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Grid;
using CubeHaul.Gameplay.Layout;
using CubeHaul.Levels;
using CubeHaul.Presentation;
using CubeHaul.Presentation.Grid;
using CubeHaul.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CubeHaul.Tests.PlayMode
{
    /// <summary>
    /// Task 12 acceptance in Play Mode (docs/GRID_VIEW.md): the strawberry level drawn as 3D cubes in the game scene,
    /// rendered into a 1080 x 1920 texture. Every colored cell has a cube in its palette color at its cell's place, every
    /// empty cell has none, the rendered picture shows the right color at every cell, and the cubes follow the game by
    /// cell index: a claimed cube stays, a collected one goes back to the pool.
    /// </summary>
    public class GridPresenterTests
    {
        const int W = 1080, H = 1920;

        GameSceneComposer.Composition scene;
        RenderTexture target;
        LevelRepository repo;

        [SetUp]
        public void SetUp()
        {
            // cube-hunt's originals: three sizes (527, 1610 and 1720 cubes); the game's own are all 48 x 48.
            repo = LevelRepository.LoadDirectory("Assets/_CubeHaul/Tests/CubeHunt").ThrowIfErrors();
        }

        [TearDown]
        public void TearDown()
        {
            if (scene != null) Object.Destroy(scene.Root);
            if (target != null)
            {
                target.Release();
                Object.Destroy(target);
            }
            scene = null;
            target = null;
        }

        IEnumerator Build(string levelId, bool unlit = false)
        {
            scene = GameSceneComposer.Compose();
            target = new RenderTexture(W, H, 24);
            target.Create();
            scene.Rig.FollowScreen = false;
            scene.SafeArea.FollowScreen = false;
            scene.Camera.targetTexture = target;
            scene.Canvas.renderMode = RenderMode.ScreenSpaceCamera;
            scene.Canvas.worldCamera = scene.Camera;
            scene.Canvas.planeDistance = 1f;
            scene.Rig.Apply(W, H, new Rect(0, 0, W, H));
            scene.SafeArea.Apply(new Vector2(W, H), new Rect(0, 0, W, H));
            scene.Grid.Unlit = unlit;
            scene.Grid.Show(repo.Get(levelId).Picture);
            yield return null;
        }

        [UnityTest]
        public IEnumerator EveryCellOfTheStrawberryHasItsCubeInItsColorAtItsPlace()
        {
            yield return Build("strawberry");
            PictureDefinition p = repo.Get("strawberry").Picture;
            GridPresenter grid = scene.Grid;
            Assert.That(grid.Field.VisibleCount, Is.EqualTo(527));
            Assert.That(grid.Pool.InUseCount, Is.EqualTo(527));
            Assert.That(GridPresenter.BoardTop, Is.EqualTo(LayoutPreview.BoardHeight), "the cubes stand on the board");
            var layout = scene.Rig.Layout;
            for (int i = 0; i < p.Cells.Length; i++)
            {
                GameObject cube = grid.CubeAt(i);
                Assert.That(grid.HasBed(i), Is.EqualTo(p.Cells[i] >= 0), "cell " + i + ": a bed exactly under each cube");
                if (p.Cells[i] < 0)
                {
                    Assert.That(cube, Is.Null, "empty cell " + i + " has no cube");
                    continue;
                }
                Assert.That(cube, Is.Not.Null, "cell " + i);
                Assert.That(cube.activeInHierarchy, Is.True);
                Assert.That(cube.name, Is.EqualTo("Cube " + i));
                Color32 expected = (Color32)Parse(p.Palette[p.Cells[i]]);
                Color32 got = cube.GetComponent<MeshRenderer>().sharedMaterial.GetColor("_BaseColor");
                Assert.That((got.r, got.g, got.b), Is.EqualTo((expected.r, expected.g, expected.b)), "cell " + i + " color");
                // Its top face is drawn where the engine-free layout puts cube-hunt's cell center.
                (double x, double y) = grid.Field.DesignCenter(i);
                (double ex, double ey) = layout.DesignToScreen(x, y, GridPresenter.BoardTop + grid.CubeSize);
                Vector3 s = scene.Camera.WorldToScreenPoint(grid.TopCenter(i));
                Assert.That(s.x, Is.EqualTo((float)ex).Within(0.5f), "cell " + i + " x");
                Assert.That(s.y, Is.EqualTo((float)ey).Within(0.5f), "cell " + i + " y");
                Vector3 c = cube.GetComponent<MeshRenderer>().bounds.center;
                Assert.That(Vector3.Distance(new Vector3(c.x, 0, c.z), new Vector3(grid.TopCenter(i).x, 0, grid.TopCenter(i).z)), Is.LessThan(1e-4f));
            }
            // Column 0 is on the left, row 0 at the back (farthest from the camera, highest on screen).
            Vector3 a = scene.Camera.WorldToScreenPoint(grid.TopCenter(0)), right = scene.Camera.WorldToScreenPoint(grid.TopCenter(1)), front = scene.Camera.WorldToScreenPoint(grid.TopCenter(29));
            Assert.That(right.x, Is.GreaterThan(a.x));
            Assert.That(front.y, Is.LessThan(a.y));
            Assert.That(grid.GetComponentsInChildren<Collider>(true), Is.Empty, "no physics");

            // The beds: one mesh per color, a darker tone of it, matte, just above the board, under the cubes.
            for (int c = 0; c < p.Palette.Length; c++)
            {
                Color32 bed = grid.BedMaterialOf(c).GetColor("_BaseColor");
                PaletteColor expected = grid.Field.BedColor(c);
                Assert.That((bed.r, bed.g, bed.b), Is.EqualTo((expected.R, expected.G, expected.B)), "bed color " + c);
                Assert.That(grid.BedMaterialOf(c).GetFloat("_Smoothness"), Is.LessThan(0.5f), "matte");
                Bounds b = grid.BedMeshOf(c).bounds;
                float y = GridPresenter.BoardTop * WorldMapper.UnitsPerDesign, lift = GridPresenter.BedLift * WorldMapper.UnitsPerDesign;
                Assert.That(b.min.y, Is.EqualTo(y + lift).Within(1e-5f));
                Assert.That(b.max.y, Is.EqualTo(y + lift).Within(1e-5f));
            }
        }

        [UnityTest]
        public IEnumerator TheRenderedPictureIsTheStrawberry()
        {
            yield return Build("strawberry", unlit: true);
            yield return new WaitForEndOfFrame();
            var image = new Texture2D(W, H, TextureFormat.RGBA32, false);
            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = target;
            image.ReadPixels(new Rect(0, 0, W, H), 0, 0);
            image.Apply();
            RenderTexture.active = previous;

            PictureDefinition p = repo.Get("strawberry").Picture;
            Color32[] palette = p.Palette.Select(h => (Color32)Parse(h)).ToArray();
            GridPresenter grid = scene.Grid;
            var wrong = new List<string>();
            for (int i = 0; i < p.Cells.Length; i++)
            {
                bool cube = p.Cells[i] >= 0;
                (double x, double y) = grid.Field.DesignCenter(i);
                Vector3 at = cube ? grid.TopCenter(i) : WorldMapper.FromDesign(x, y, GridPresenter.BoardTop);
                Vector3 s = scene.Camera.WorldToScreenPoint(at);
                Color32 px = image.GetPixel(Mathf.RoundToInt(s.x), Mathf.RoundToInt(s.y));
                int nearest = Nearest(palette, px, out int distance);
                if (cube && (nearest != p.Cells[i] || distance > 12)) wrong.Add($"cell {i}: expected {p.Palette[p.Cells[i]]}, got {Hex(px)}");
                // A cube hides the back of the cell behind it: seen at 55°, its top (0.9 cells high) rises 0.52 cells on
                // screen, past the middle of the empty cell behind it (0.55 cells back, 0.45 on screen). That is the 3D
                // view, not a missing cube: only empty cells with nothing in front of them are checked.
                int inFront = i + p.Width;
                bool hidden = inFront < p.Cells.Length && p.Cells[inFront] >= 0;
                if (!cube && !hidden && distance <= 40) wrong.Add($"empty cell {i}: shows {Hex(px)}, close to {p.Palette[nearest]}");
            }
            // The gaps between columns: seen at the camera's pitch nothing hides them, and they show the bed (the cube's
            // color, darker), not light stripes of board. Sampled between two cubes of a color whose cells in front are
            // that color too.
            int seams = 0;
            var light = new List<string>();
            for (int i = 0; i < p.Cells.Length; i++)
            {
                int col = i % p.Width, row = i / p.Width, c = p.Cells[i];
                if (c < 0 || col + 1 >= p.Width || row + 1 >= p.Height) continue;
                if (p.Cells[i + 1] != c || p.Cells[i + p.Width] != c || p.Cells[i + p.Width + 1] != c) continue;
                RectD cell = grid.Field.CellRect(i);
                Vector3 s = scene.Camera.WorldToScreenPoint(WorldMapper.FromDesign(cell.XMax, cell.CenterY, GridPresenter.BoardTop + GridPresenter.BedLift));
                Color32 px = image.GetPixel(Mathf.RoundToInt(s.x), Mathf.RoundToInt(s.y));
                PaletteColor bed = grid.Field.BedColor(c);
                seams++;
                if (Distance(px, new Color32(bed.R, bed.G, bed.B, 255)) > 30) light.Add($"seam right of cell {i}: {Hex(px)}, bed {bed}");
            }
            Object.Destroy(image);
            Assert.That(wrong, Is.Empty, string.Join("\n", wrong.Take(20)));
            Assert.That(seams, Is.GreaterThan(100));
            Assert.That(light.Count, Is.LessThanOrEqualTo(seams / 10), $"{light.Count} of {seams} seams are not the bed's color:\n" + string.Join("\n", light.Take(20)));
            // And there are such empty cells to check (the transparent border round the strawberry).
            Assert.That(Enumerable.Range(0, p.Cells.Length).Count(i => p.Cells[i] < 0 && (i + p.Width >= p.Cells.Length || p.Cells[i + p.Width] < 0)), Is.GreaterThan(50));
        }

        [UnityTest]
        public IEnumerator AClaimedCubeStaysAndACollectedCubeGoesBackToThePool()
        {
            yield return Build("strawberry");
            LevelDefinition level = repo.Get("strawberry");
            GameEngine game = level.CreateGame();
            GridPresenter grid = scene.Grid;
            grid.Bind(game.Board);
            for (int c = 0; c < game.State.ColumnCount && game.State.HasFreeSlot(); c++) game.Tap(c);
            List<Dispatch> sent = game.Tick();
            Assert.That(sent, Is.Not.Empty);
            yield return null; // the presenter follows the board in LateUpdate
            foreach (Dispatch d in sent)
            {
                Assert.That(grid.Field.StateOf(d.Cell), Is.EqualTo(CubeState.Claimed));
                Assert.That(grid.CubeAt(d.Cell) != null && grid.CubeAt(d.Cell).activeSelf, Is.True, "claimed cube " + d.Cell + " is still shown");
            }
            Assert.That(grid.Pool.InUseCount, Is.EqualTo(527));

            foreach (Dispatch d in sent) Assert.That(grid.HasBed(d.Cell), Is.True, "claimed cube " + d.Cell + " keeps its bed");

            GameObject first = grid.CubeAt(sent[0].Cell);
            int color = grid.Field.ColorOf(sent[0].Cell);
            int collapsedBefore = Collapsed(grid.BedMeshOf(color));
            game.Collect(sent[0].Cell);
            yield return null;
            Assert.That(grid.CubeAt(sent[0].Cell), Is.Null, "collected cube is gone");
            Assert.That(grid.HasBed(sent[0].Cell), Is.False, "and its bed with it");
            Assert.That(Collapsed(grid.BedMeshOf(color)), Is.EqualTo(collapsedBefore + 1), "the bed is no longer drawn");
            Assert.That(first.activeSelf, Is.False, "and back in the pool");
            Assert.That((grid.Pool.InUseCount, grid.Pool.FreeCount), Is.EqualTo((526, 1)));
            Assert.That(grid.Field.VisibleCount, Is.EqualTo(game.Board.Remaining));

            // A cube a truck takes off the board (to lift it into its bed) leaves no bed behind either.
            Assert.That(sent.Count, Is.GreaterThan(1));
            GameObject taken = grid.TakeCube(sent[1].Cell);
            Assert.That(taken, Is.Not.Null);
            Assert.That(grid.HasBed(sent[1].Cell), Is.False, "a taken cube's bed goes with it");
            grid.ReturnCube(taken);

            foreach (Dispatch d in sent.Skip(1)) game.Collect(d.Cell);
            Assert.That(grid.SyncNow(), Is.EqualTo(sent.Count - 1));
            Assert.That(grid.Pool.InUseCount, Is.EqualTo(game.Board.Remaining));
        }

        [UnityTest]
        public IEnumerator InPlayModeTheBoardsCubesAreDrawnInstancedPerColor()
        {
            // 1296 cubes, each its own draw and its own shadow draw, were heavy; in Play mode the board's cubes are drawn
            // with GPU instancing, one draw per color. Their GameObjects stay (places, materials), their renderers off.
            yield return Build("strawberry");
            GridPresenter grid = scene.Grid;
            yield return null;
            Assert.That(grid.DrawsInstanced, Is.True);
            Assert.That(grid.InstancedCount, Is.EqualTo(527), "every cube on the board");
            PictureDefinition p = repo.Get("strawberry").Picture;
            int draws = p.Cells.Where(c => c >= 0).GroupBy(c => c).Sum(g => (g.Count() + 499) / 500);
            Assert.That(grid.InstancedDraws, Is.EqualTo(draws), "one draw per color (per 500 cubes of it)");
            Assert.That(draws, Is.LessThan(20), "a handful, not 527");
            for (int i = 0; i < p.Cells.Length; i++)
                if (grid.CubeAt(i) != null)
                    Assert.That(grid.CubeAt(i).GetComponent<MeshRenderer>().forceRenderingOff, Is.True, "cell " + i + " is drawn instanced, not by itself");
            foreach (Material m in Enumerable.Range(0, p.Palette.Length).Select(grid.MaterialOf))
                Assert.That(m.enableInstancing, Is.True);

            // A cube a truck takes leaves the instanced draws and is drawn by its own renderer; a collected one is gone.
            LevelDefinition level = repo.Get("strawberry");
            GameEngine game = level.CreateGame();
            grid.Bind(game.Board);
            for (int c = 0; c < game.State.ColumnCount && game.State.HasFreeSlot(); c++) game.Tap(c);
            List<Dispatch> sent = game.Tick();
            Assert.That(sent.Count, Is.GreaterThan(1));
            yield return null;
            Assert.That(grid.InstancedCount, Is.EqualTo(527), "claimed cubes stay on the board");
            GameObject taken = grid.TakeCube(sent[0].Cell);
            Assert.That(taken.GetComponent<MeshRenderer>().forceRenderingOff, Is.False, "drawn by itself while it flies");
            yield return null;
            Assert.That(grid.InstancedCount, Is.EqualTo(526));
            grid.ReturnCube(taken);
            game.Collect(sent[1].Cell);
            yield return null;
            Assert.That(grid.InstancedCount, Is.EqualTo(525));

            // A big level: over 500 cubes of one color go in more than one draw, all of them drawn.
            grid.Show(repo.Get("watermelon").Picture);
            yield return null;
            Assert.That(grid.InstancedCount, Is.EqualTo(1610));
            int[] perColor = repo.Get("watermelon").Picture.Cells.Where(c => c >= 0).GroupBy(c => c).Select(g => g.Count()).ToArray();
            Assert.That(grid.InstancedDraws, Is.EqualTo(perColor.Sum(n => (n + 499) / 500)));
        }

        [UnityTest]
        public IEnumerator ThePoolReusesCubesBetweenLevels()
        {
            yield return Build("watermelon"); // 1610 cubes
            GridPresenter grid = scene.Grid;
            int made = grid.Pool.CreatedCount;
            Assert.That(made, Is.EqualTo(1610));
            grid.Show(repo.Get("strawberry").Picture);
            grid.Show(repo.Get("cactus").Picture); // 1720 cubes: 110 more
            grid.Show(repo.Get("strawberry").Picture);
            yield return null;
            Assert.That(grid.Pool.CreatedCount, Is.EqualTo(1720), "only the difference to the largest level is ever created");
            Assert.That((grid.Pool.InUseCount, grid.Pool.FreeCount), Is.EqualTo((527, 1720 - 527)));
        }

        static Color Parse(string hex) => ColorUtility.TryParseHtmlString(hex, out Color c) ? c : Color.magenta;

        static string Hex(Color32 c) => $"#{c.r:x2}{c.g:x2}{c.b:x2}";

        static int Distance(Color32 a, Color32 b) => Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b);

        /// <summary>Beds collapsed to a point (no longer drawn) in a bed mesh.</summary>
        static int Collapsed(Mesh mesh)
        {
            Vector3[] v = mesh.vertices;
            int n = 0;
            for (int q = 0; q < v.Length; q += 4)
                if (v[q] == v[q + 1] && v[q] == v[q + 2] && v[q] == v[q + 3]) n++;
            return n;
        }

        static int Nearest(Color32[] palette, Color32 px, out int distance)
        {
            int best = -1;
            distance = int.MaxValue;
            for (int k = 0; k < palette.Length; k++)
            {
                int d = Mathf.Max(Mathf.Abs(palette[k].r - px.r), Mathf.Abs(palette[k].g - px.g), Mathf.Abs(palette[k].b - px.b));
                if (d < distance)
                {
                    distance = d;
                    best = k;
                }
            }
            return best;
        }
    }
}
