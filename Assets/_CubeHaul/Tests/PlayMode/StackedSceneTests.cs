using System.Collections;
using System.IO;
using System.Linq;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Grid;
using CubeHaul.Levels;
using CubeHaul.Presentation;
using CubeHaul.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CubeHaul.Tests.PlayMode
{
    /// <summary>
    /// Task 46 in Play Mode (docs/MECHANICS.md, docs/GRID_VIEW.md): the stacked sample in the game scene. A stacked cell
    /// shows two cubes: the one under on the ground, the top one smaller, standing on it, so the one under shows round it as
    /// a rim. When the top one is collected (or a truck takes it) the one under is the cell's cube, full size; the camera
    /// keeps a stack's top in view.
    /// </summary>
    public class StackedSceneTests
    {
        const string SamplePath = "LevelFormat/examples/layer-cake.level.json";
        const int Stack = 43, Plain = 42, RedCube = 15;

        GameSceneComposer.Composition scene;

        [TearDown]
        public void TearDown()
        {
            if (scene != null) Object.Destroy(scene.Root);
            scene = null;
        }

        static LevelDefinition Sample()
        {
            LevelReadResult r = LevelDefinitionReader.Read(File.ReadAllText(SamplePath));
            Assert.That(r.Ok, Is.True, string.Join("; ", r.Errors));
            return r.Level;
        }

        IEnumerator Build(LevelDefinition level, Board board)
        {
            scene = GameSceneComposer.Compose();
            scene.Grid.ReducedMotion = true;
            scene.Grid.Show(level.Picture, level.Rules.UnderColors(level.Picture.Cells.Length));
            scene.Grid.Bind(board);
            yield return null;
        }

        static Material MaterialOf(GameObject go) => go.GetComponent<MeshRenderer>().sharedMaterial;

        [UnityTest]
        public IEnumerator AStackShowsTwoCubesTheTopOneOnTheOneUnder()
        {
            LevelDefinition level = Sample();
            Board board = level.CreateBoard();
            yield return Build(level, board);
            var grid = scene.Grid;
            Assert.That(grid.StacksShown, Is.EqualTo(level.Rules.Stacked.Cubes.Length));
            foreach (StackedCubeDefinition c in level.Rules.Stacked.Cubes)
                Assert.That(grid.LowerCubeAt(c.Cell), Is.Not.Null, "a cube under cell " + c.Cell);
            Assert.That(grid.LowerCubeAt(Plain), Is.Null, "an ordinary cube");

            Transform top = grid.CubeAt(Stack).transform, under = grid.LowerCubeAt(Stack).transform, plain = grid.CubeAt(Plain).transform;
            Assert.That(under.localScale.x, Is.EqualTo(plain.localScale.x).Within(1e-4), "the one under as wide as a cube");
            Assert.That(under.localScale.y, Is.EqualTo(plain.localScale.y * StackLook.UnderHeight).Within(1e-4), "and a slab while covered");
            Assert.That(top.localScale.x, Is.EqualTo(plain.localScale.x * StackLook.TopScale).Within(1e-4), "the top one smaller");
            Assert.That(under.localPosition.y - under.localScale.y / 2, Is.EqualTo(plain.localPosition.y - plain.localScale.y / 2).Within(1e-4), "the one under on the ground");
            Assert.That(top.localPosition.y + top.localScale.y / 2, Is.LessThan(plain.localPosition.y + plain.localScale.y * 0.9f), "a stack is not two cubes tall");
            Assert.That(top.position.y - under.position.y, Is.GreaterThan(under.localScale.y * 0.5f + top.localScale.y * 0.5f - 1e-4f), "the top one on it, not in it");
            Material slab = MaterialOf(grid.LowerCubeAt(Stack));
            Assert.That(slab, Is.SameAs(grid.SlabMaterialOf(1)), "the one under: its color's slab");
            Assert.That(slab, Is.Not.SameAs(MaterialOf(grid.CubeAt(RedCube))), "in shade, not as a whole cube of its color");
            Color32 shade = slab.GetColor("_BaseColor"), whole = MaterialOf(grid.CubeAt(RedCube)).GetColor("_BaseColor");
            PaletteColor covered = StackLook.Covered(PaletteColor.Parse(level.Picture.Palette[1]));
            Assert.That((shade.r, shade.g, shade.b), Is.EqualTo((covered.R, covered.G, covered.B)));
            Assert.That(shade.r + shade.g + shade.b, Is.LessThan(whole.r + whole.g + whole.b), "darker");
            Assert.That(MaterialOf(grid.CubeAt(Stack)), Is.SameAs(MaterialOf(grid.CubeAt(Plain))));
            Assert.That(grid.TopCenter(Stack).y, Is.GreaterThan(grid.TopCenter(Plain).y), "trucks load from the top of the stack");
            Assert.That(grid.ExtraHeight, Is.GreaterThan(0f));
        }

        [UnityTest]
        public IEnumerator CollectingTheTopCubeLeavesTheOneUnderAsTheCellsCube()
        {
            LevelDefinition level = Sample();
            Board board = level.CreateBoard();
            yield return Build(level, board);
            var grid = scene.Grid;
            GameObject under = grid.LowerCubeAt(Stack);
            board.Claim(Stack);
            yield return null;
            Assert.That((grid.StacksShown, grid.LowerCubeAt(Stack) == under), Is.EqualTo((6, true)), "claimed: still a stack");
            board.Eat(Stack);
            yield return null;
            yield return null;
            Assert.That((grid.StacksShown, grid.UncoversShown), Is.EqualTo((5, 1)));
            Assert.That(grid.LowerCubeAt(Stack), Is.Null);
            Assert.That(grid.CubeAt(Stack), Is.SameAs(under), "the one under is the cell's cube");
            Assert.That(grid.CubeAt(Stack).transform.localScale, Is.EqualTo(grid.CubeAt(Plain).transform.localScale), "from a slab to a whole cube");
            Assert.That(grid.CubeAt(Stack).transform.localPosition.y, Is.EqualTo(grid.CubeAt(Plain).transform.localPosition.y).Within(1e-4), "standing where a single cube stands");
            Assert.That(MaterialOf(grid.CubeAt(Stack)), Is.SameAs(MaterialOf(grid.CubeAt(RedCube))), "out of the shade: its own color");
            Assert.That(grid.TopCenter(Stack).y, Is.EqualTo(grid.TopCenter(Plain).y).Within(1e-4));
            yield return null;
            Assert.That(grid.UncoversShown, Is.EqualTo(1), "told once");
            board.Claim(Stack);
            board.Eat(Stack);
            yield return null;
            Assert.That(grid.CubeAt(Stack), Is.Null, "both gone");
        }

        [UnityTest]
        public IEnumerator ATruckTakesTheTopCubeAndTheOneUnderStays()
        {
            LevelDefinition level = Sample();
            Board board = level.CreateBoard();
            yield return Build(level, board);
            var grid = scene.Grid;
            const int other = 45;
            GameObject top = grid.CubeAt(other), under = grid.LowerCubeAt(other);
            board.Claim(other);
            yield return null;
            GameObject taken = grid.TakeCube(other, board.Cell(other));
            Assert.That(taken, Is.SameAs(top), "the truck carries the top cube");
            Assert.That((grid.CubeAt(other) == under, grid.LowerCubeAt(other) == null, grid.StacksShown), Is.EqualTo((true, true, 5)));
            Assert.That(under.transform.localScale, Is.EqualTo(grid.CubeAt(Plain).transform.localScale), "a whole cube once its top one is taken");
            board.Eat(other);
            yield return null;
            Assert.That((grid.CubeAt(other) == under, grid.UncoversShown), Is.EqualTo((true, 1)), "the board catching up uncovers nothing more");

            // A session put back by undo (Task 46): a truck loading the cube under a stack still shown takes that one.
            const int third = 47;
            GameObject underThird = grid.LowerCubeAt(third);
            GameObject fetched = grid.TakeCube(third, level.Rules.Stacked.Cubes.First(c => c.Cell == third).Color);
            Assert.That(fetched, Is.SameAs(underThird));
            Assert.That((grid.CubeAt(third), grid.LowerCubeAt(third)), Is.EqualTo(((GameObject)null, (GameObject)null)));
        }

        [UnityTest]
        public IEnumerator TheCameraKeepsTheStacksInView()
        {
            LevelDefinition level = Sample();
            Board board = level.CreateBoard();
            yield return Build(level, board);
            GameCameraRig rig = scene.Rig;
            Assert.That(rig.GridView, Is.SameAs(scene.Grid));
            float stacked = rig.ObjectHeight, extra = scene.Grid.ExtraHeight;
            Assert.That(extra, Is.GreaterThan(0f));
            scene.Grid.Show(level.Picture);
            Assert.That(scene.Grid.ExtraHeight, Is.EqualTo(0f), "a classic board: no extra height");
            Assert.That(rig.ObjectHeight, Is.EqualTo(stacked - extra).Within(1e-4), "the serialized height plus the stacks'");
            yield return null;
            Assert.That(rig.Layout.Input.ObjectHeight, Is.EqualTo(stacked - extra).Within(1e-4), "laid out again for the classic board");
        }
    }
}
