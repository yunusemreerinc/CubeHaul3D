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
    /// Task 43 in Play Mode (docs/MECHANICS.md): the ice sample in the game scene. Every iced cube is drawn under a pale
    /// slab of ice with a window on its color and dark ink with one diamond per layer left; a layer the board breaks takes
    /// a diamond away and makes the cube pop for a moment (not with reduced motion); a melted cube has no ice. The view
    /// only shows the board's layers.
    /// </summary>
    public class IceSceneTests
    {
        const string SamplePath = "LevelFormat/examples/ice-window.level.json";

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

        /// <summary>Plays the board by hand (claim and collect the next target of each color) until a layer breaks.</summary>
        static (int cell, int left) PlayToFirstCrack(Board board)
        {
            for (int guard = 0; guard < 200 && board.CrackCount == 0; guard++)
            {
                bool moved = false;
                for (int c = 0; c < board.ColorCount && board.CrackCount == 0; c++)
                {
                    int i = board.PickTarget(c);
                    if (i < 0) continue;
                    board.Claim(i);
                    board.Eat(i);
                    moved = true;
                }
                if (!moved) break;
            }
            Assert.That(board.CrackCount, Is.GreaterThan(0));
            return board.CrackAt(0);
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
        public IEnumerator IcedCubesShowTheirLayersAndLoseOneAsTheIceBreaks()
        {
            LevelDefinition level = Sample();
            Board board = level.CreateBoard();
            yield return Build(level, board, false);
            var grid = scene.Grid;
            Assert.That((grid.IceMaterial != null, grid.IceInkMaterial != null, grid.IceCoverMesh != null), Is.EqualTo((true, true, true)));
            Color32 ice = grid.IceMaterial.GetColor("_BaseColor"), ink = grid.IceInkMaterial.GetColor("_BaseColor");
            Assert.That((ice.r, ice.g, ice.b, ink.r, ink.g, ink.b), Is.EqualTo((IceLook.Ice.R, IceLook.Ice.G, IceLook.Ice.B, IceLook.Edge.R, IceLook.Edge.G, IceLook.Edge.B)));
            for (int layers = 1; layers <= IceCube.MaxLayers; layers++)
            {
                Assert.That(grid.IceMeshOf(layers), Is.Not.Null, layers + " layers");
                if (layers > 1) Assert.That(grid.IceMeshOf(layers).vertexCount, Is.GreaterThan(grid.IceMeshOf(layers - 1).vertexCount), "a diamond more");
            }
            Assert.That(grid.IceDrawn, Is.EqualTo(level.Rules.Ice.Cubes.Length), "ice on every iced cube");
            foreach (IceCubeDefinition c in level.Rules.Ice.Cubes)
                Assert.That(grid.IceShown(c.Cell), Is.EqualTo(c.Layers), "cell " + c.Cell);
            int plain = Enumerable.Range(0, 49).First(i => level.Picture.Cells[i] != Cells.Empty && !level.Rules.Ice.Cubes.Any(c => c.Cell == i));
            Assert.That(grid.IceShown(plain), Is.Zero, "an ordinary cube");

            (int cell, int left) = PlayToFirstCrack(board);
            Vector3 size = grid.CubeAt(cell).transform.localScale;
            yield return null;
            Assert.That(grid.IceShown(cell), Is.EqualTo(board.IceLayers(cell)));
            Assert.That(grid.IceShown(cell), Is.LessThanOrEqualTo(left));
            Assert.That(grid.CracksShown, Is.EqualTo(board.CrackCount));
            Assert.That(grid.IsRevealing(cell), Is.True, "the cube pops");
            yield return null;
            Assert.That(grid.CubeAt(cell).transform.localScale.x, Is.GreaterThan(size.x));
            float until = Time.realtimeSinceStartup + 0.7f;
            while (Time.realtimeSinceStartup < until) yield return null;
            Assert.That(grid.CubeAt(cell).transform.localScale, Is.EqualTo(size), "back to its size");
            int shown = grid.CracksShown;
            yield return null;
            Assert.That(grid.CracksShown, Is.EqualTo(shown), "told once");
            Assert.That(grid.IceDrawn, Is.EqualTo(board.IcedCount), "a melted cube has no ice");
        }

        [UnityTest]
        public IEnumerator WithReducedMotionALayerGoesWithoutAPop()
        {
            LevelDefinition level = Sample();
            Board board = level.CreateBoard();
            yield return Build(level, board, true);
            (int cell, _) = PlayToFirstCrack(board);
            Vector3 size = scene.Grid.CubeAt(cell).transform.localScale;
            yield return null;
            yield return null;
            Assert.That(scene.Grid.IceShown(cell), Is.EqualTo(board.IceLayers(cell)));
            Assert.That(scene.Grid.IsRevealing(cell), Is.False);
            Assert.That(scene.Grid.CubeAt(cell).transform.localScale, Is.EqualTo(size));
            Assert.That(scene.Grid.CracksShown, Is.EqualTo(board.CrackCount));
        }
    }
}
