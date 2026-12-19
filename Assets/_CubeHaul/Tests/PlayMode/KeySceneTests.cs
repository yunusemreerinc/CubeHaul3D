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
    /// Task 44 in Play Mode (docs/MECHANICS.md): the keys sample in the game scene. The key cube carries a key and the
    /// locked cube a padlock, both in the key's color with a dark rim; each gate is a low slab of that color with the
    /// padlock on top. When the board earns the key every padlock and gate goes, the locked cube pops for a moment (not
    /// with reduced motion), and nothing is shown twice. The view only shows the board's locks.
    /// </summary>
    public class KeySceneTests
    {
        const string SamplePath = "LevelFormat/examples/key-vault.level.json";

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

        /// <summary>Plays the board by hand (claim and collect the next target of each color) until the key is earned.</summary>
        static void PlayToTheKey(Board board)
        {
            for (int guard = 0; guard < 200 && board.EarnedCount == 0; guard++)
            {
                bool moved = false;
                for (int c = 0; c < board.ColorCount && board.EarnedCount == 0; c++)
                {
                    int i = board.PickTarget(c);
                    if (i < 0) continue;
                    board.Claim(i);
                    board.Eat(i);
                    moved = true;
                }
                if (!moved) break;
            }
            Assert.That(board.EarnedCount, Is.EqualTo(1));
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
        public IEnumerator KeysPadlocksAndGatesShowUntilTheKeyIsCollected()
        {
            LevelDefinition level = Sample();
            Board board = level.CreateBoard();
            yield return Build(level, board, false);
            var grid = scene.Grid;
            int keyCell = level.Rules.Keys.Cubes[0].Cell;
            int locked = level.Rules.Keys.Locks.First(l => level.Picture.Cells[l.Cell] != Cells.Empty).Cell;
            int[] gates = level.Rules.Keys.Locks.Where(l => level.Picture.Cells[l.Cell] == Cells.Empty).Select(l => l.Cell).ToArray();
            Assert.That((grid.KeysShown, grid.LocksShown), Is.EqualTo((1, 3)));
            Assert.That(grid.KeyMarkAt(keyCell), Is.Not.Null);
            Assert.That(grid.LockMarkAt(locked), Is.Not.Null);
            foreach (int g in gates) Assert.That(grid.LockMarkAt(g), Is.Not.Null, "gate " + g);
            Color32 gold = grid.KeyMaterialOf(0).GetColor("_BaseColor"), dark = grid.KeyDarkMaterial.GetColor("_BaseColor");
            Assert.That((gold.r, gold.g, gold.b), Is.EqualTo((KeyLook.ColorOf(0).R, KeyLook.ColorOf(0).G, KeyLook.ColorOf(0).B)));
            Assert.That((dark.r, dark.g, dark.b), Is.EqualTo((KeyLook.Dark.R, KeyLook.Dark.G, KeyLook.Dark.B)));
            Assert.That((grid.KeyMesh.subMeshCount, grid.PadlockMesh.subMeshCount, grid.GateTopMesh.subMeshCount), Is.EqualTo((2, 3, 1)),
                "badge, then ring and shape (then the keyhole); a gate's cross");
            Assert.That(grid.KeyMarkAt(keyCell).GetComponent<MeshRenderer>().sharedMaterials,
                Is.EqualTo(new[] { grid.KeyDarkMaterial, grid.KeyMaterialOf(0) }), "a dark badge under the key's color");
            Assert.That(grid.LockMarkAt(locked).GetComponent<MeshRenderer>().sharedMaterials,
                Is.EqualTo(new[] { grid.KeyDarkMaterial, grid.KeyMaterialOf(0), grid.KeyDarkMaterial }), "and a dark keyhole");
            Transform gate = grid.LockMarkAt(gates[0]).transform;
            Assert.That(gate.Find("Slab").GetComponent<MeshRenderer>().sharedMaterial, Is.SameAs(grid.KeyDarkMaterial), "a dark slab, not a cube of the key's color");
            Assert.That(gate.Find("Cross").GetComponent<MeshRenderer>().sharedMaterial, Is.SameAs(grid.KeyMaterialOf(0)), "crossed in the key's color");
            Assert.That(gate.Find("Padlock").GetComponent<MeshFilter>().sharedMesh, Is.SameAs(grid.PadlockMesh));
            Assert.That(grid.LockMarkAt(locked).transform.position.y, Is.GreaterThan(grid.CubeAt(locked).transform.position.y), "on the cube's top");
            float gateTop = grid.LockMarkAt(gates[0]).GetComponentsInChildren<MeshRenderer>().Max(r => r.bounds.max.y);
            Assert.That(gateTop, Is.LessThan(grid.CubeAt(locked).GetComponent<MeshRenderer>().bounds.max.y), "a gate is lower than a cube");

            Vector3 size = grid.CubeAt(locked).transform.localScale;
            PlayToTheKey(board);
            yield return null;
            Assert.That((grid.KeysShown, grid.LocksShown, grid.LocksOpenedShown), Is.EqualTo((0, 0, 3)));
            Assert.That(grid.LockMarkAt(locked), Is.Null);
            foreach (int g in gates) Assert.That(grid.LockMarkAt(g), Is.Null, "gate " + g + " opened");
            Assert.That(grid.IsRevealing(locked), Is.True, "the unlocked cube pops");
            yield return null;
            Assert.That(grid.CubeAt(locked).transform.localScale.x, Is.GreaterThan(size.x));
            float until = Time.realtimeSinceStartup + 0.7f;
            while (Time.realtimeSinceStartup < until) yield return null;
            Assert.That(grid.CubeAt(locked).transform.localScale, Is.EqualTo(size), "back to its size");
            yield return null;
            Assert.That(grid.LocksOpenedShown, Is.EqualTo(3), "told once");
        }

        [UnityTest]
        public IEnumerator WithReducedMotionALockOpensWithoutAPop()
        {
            LevelDefinition level = Sample();
            Board board = level.CreateBoard();
            yield return Build(level, board, true);
            int locked = level.Rules.Keys.Locks.First(l => level.Picture.Cells[l.Cell] != Cells.Empty).Cell;
            Vector3 size = scene.Grid.CubeAt(locked).transform.localScale;
            PlayToTheKey(board);
            yield return null;
            yield return null;
            Assert.That(scene.Grid.LockMarkAt(locked), Is.Null);
            Assert.That(scene.Grid.IsRevealing(locked), Is.False);
            Assert.That(scene.Grid.CubeAt(locked).transform.localScale, Is.EqualTo(size));
            Assert.That(scene.Grid.LocksOpenedShown, Is.EqualTo(board.OpenedCount));
        }
    }
}
