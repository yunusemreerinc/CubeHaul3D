using System.Collections;
using System.IO;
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
    /// Task 42 in Play Mode (docs/MECHANICS.md): the mystery sample in the game scene. A hidden cube is drawn gray with a
    /// question mark and a gray bed, never in its color; once the board reveals it, it takes its color and pops for a
    /// moment (not with reduced motion); a revealed cube is told once.
    /// </summary>
    public class MysterySceneTests
    {
        const string SamplePath = "LevelFormat/examples/mystery-gift.level.json";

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

        static (byte, byte, byte) Of(PaletteColor c) => (c.R, c.G, c.B);

        static (byte, byte, byte) Of(Material m)
        {
            Color32 c = m.GetColor("_BaseColor");
            return (c.r, c.g, c.b);
        }

        static (byte, byte, byte) ColorOf(GameObject cube) => Of(cube.GetComponent<MeshRenderer>().sharedMaterial);

        /// <summary>Plays the board by hand (claim and collect the next target of each color) until a cube is revealed.</summary>
        static int PlayToFirstReveal(Board board)
        {
            for (int guard = 0; guard < 200 && board.RevealedCount == 0; guard++)
            {
                bool moved = false;
                for (int c = 0; c < board.ColorCount && board.RevealedCount == 0; c++)
                {
                    int i = board.PickTarget(c);
                    if (i < 0) continue;
                    board.Claim(i);
                    board.Eat(i);
                    moved = true;
                }
                if (!moved) break;
            }
            Assert.That(board.RevealedCount, Is.GreaterThan(0));
            return board.RevealedAt(0);
        }

        IEnumerator Build(LevelDefinition level, Board board, bool reducedMotion)
        {
            scene = GameSceneComposer.Compose();
            scene.Grid.ReducedMotion = reducedMotion;
            scene.Grid.Show(level.Picture);
            scene.Grid.Bind(board);
            yield return null;
        }

        [UnityTest]
        public IEnumerator HiddenCubesAreGrayWithAQuestionMarkThenShowTheirColor()
        {
            LevelDefinition level = Sample();
            Board board = level.CreateBoard();
            yield return Build(level, board, false);
            var grid = scene.Grid;
            Assert.That(grid.QuestionMarkMesh, Is.Not.Null);
            Assert.That(grid.MysteryMaterial, Is.Not.Null);
            Assert.That(grid.HiddenDrawn, Is.EqualTo(8), "a question mark on every hidden cube");
            foreach (MysteryCubeDefinition m in level.Rules.Mystery.Cubes)
            {
                Assert.That(grid.ShowsHidden(m.Cell), Is.True, "cell " + m.Cell);
                GameObject cube = grid.CubeAt(m.Cell);
                Assert.That(cube.GetComponent<MeshRenderer>().sharedMaterial, Is.SameAs(grid.MysteryMaterial), "never its color");
                Assert.That(Of(grid.BedMaterialAt(m.Cell)), Is.EqualTo(Of(MysteryLook.Bed)), "a gray bed");
            }
            Assert.That(grid.ShowsHidden(42), Is.False, "an ordinary cube");

            int first = PlayToFirstReveal(board);
            GameObject revealed = grid.CubeAt(first);
            Vector3 size = revealed.transform.localScale;
            yield return null;
            Assert.That(grid.ShowsHidden(first), Is.False);
            Assert.That(grid.RevealsShown, Is.EqualTo(board.RevealedCount));
            Assert.That(ColorOf(revealed), Is.EqualTo(Of(grid.Field.Palette[level.Picture.Cells[first]])), "its true color");
            Assert.That(Of(grid.BedMaterialAt(first)), Is.EqualTo(Of(grid.Field.BedColor(level.Picture.Cells[first]))));
            Assert.That(grid.IsRevealing(first), Is.True);
            yield return null;
            Assert.That(revealed.transform.localScale.x, Is.GreaterThan(size.x), "it pops");

            float until = Time.realtimeSinceStartup + (float)MysteryLook.RevealSeconds + 0.2f;
            while (Time.realtimeSinceStartup < until) yield return null;
            Assert.That(grid.IsRevealing(first), Is.False);
            Assert.That(revealed.transform.localScale, Is.EqualTo(size), "back to its size");
            int shown = grid.RevealsShown;
            yield return null;
            Assert.That(grid.RevealsShown, Is.EqualTo(shown), "told once");
        }

        [UnityTest]
        public IEnumerator WithReducedMotionTheColorChangesWithoutAPop()
        {
            LevelDefinition level = Sample();
            Board board = level.CreateBoard();
            yield return Build(level, board, true);
            int first = PlayToFirstReveal(board);
            Vector3 size = scene.Grid.CubeAt(first).transform.localScale;
            yield return null;
            yield return null;
            Assert.That(scene.Grid.ShowsHidden(first), Is.False);
            Assert.That(scene.Grid.IsRevealing(first), Is.False);
            Assert.That(scene.Grid.CubeAt(first).transform.localScale, Is.EqualTo(size));
            Assert.That(scene.Grid.RevealsShown, Is.EqualTo(board.RevealedCount));
        }
    }
}
