using System.Collections;
using System.IO;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Roads;
using CubeHaul.Levels;
using CubeHaul.Presentation.Roads;
using CubeHaul.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CubeHaul.Tests.PlayMode
{
    /// <summary>
    /// Task 47 in Play Mode (docs/ROADS.md): the road opening sample in the game scene. Each opening is a stretch of the
    /// wall of its own (a door), standing until the game's board opens it; then it sinks into the ground in
    /// RoadOpeningLook.OpenSeconds (at once with reduced motion) and is hidden. A new game (another board) puts the doors
    /// back as that board has them, at once. The debug gizmos plan again when the network's version changes.
    /// </summary>
    public class RoadSceneTests
    {
        const string SamplePath = "LevelFormat/examples/side-door.level.json";
        const int PocketTrigger = 45;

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

        IEnumerator Build(LevelDefinition level, Board board, bool reducedMotion)
        {
            scene = GameSceneComposer.Compose();
            scene.Session.PlayOnStart = false;
            scene.Grid.ReducedMotion = reducedMotion;
            scene.Road.ReducedMotion = false;
            scene.Grid.Show(level.Picture, null);
            scene.Grid.Bind(board);
            scene.Road.Show(level);
            yield return null;
        }

        static void Collect(Board b, int cell)
        {
            b.Claim(cell);
            b.Eat(cell);
        }

        [UnityTest]
        public IEnumerator EachOpeningIsADoorInTheWallStandingUntilItOpens()
        {
            LevelDefinition level = Sample();
            Board board = level.CreateBoard();
            yield return Build(level, board, false);
            RoadView road = scene.Road;
            Assert.That(road.DoorCount, Is.EqualTo(2));
            for (int k = 0; k < 2; k++)
            {
                Assert.That(road.DoorStanding(k), Is.True, "door " + k);
                GameObject door = road.DoorOf(k);
                Assert.That(door.activeSelf, Is.True);
                Assert.That(door.transform.localPosition.y, Is.EqualTo(0).Within(1e-4f), "standing on the ground");
                Assert.That(door.GetComponentsInChildren<MeshRenderer>().Length, Is.GreaterThan(0), "wall and bricks of its own");
            }
            Assert.That(road.MeshOf("Wall").vertexCount, Is.GreaterThan(0), "the rest of the walls");

            Collect(board, PocketTrigger);
            Assert.That(board.IsRoadOpen(0), Is.True);
            road.FollowBoard(0);
            Assert.That(road.DoorStanding(0) || road.DoorGone(0), Is.False, "sinking, not gone at once");
            yield return null;
            Assert.That(road.DoorOf(0).transform.localPosition.y, Is.LessThanOrEqualTo(0f));
            Assert.That(road.DoorStanding(1), Is.True, "the other waits for its own cube");
            yield return new WaitForSecondsRealtime((float)RoadOpeningLook.OpenSeconds + 0.2f);
            Assert.That(road.DoorGone(0), Is.True, "sunk");
            Assert.That(road.DoorOf(0).activeSelf, Is.False, "and hidden");
            Assert.That(road.DoorStanding(1), Is.True);
        }

        [UnityTest]
        public IEnumerator WithReducedMotionTheDoorGoesAtOnceAndANewGamePutsItBack()
        {
            LevelDefinition level = Sample();
            Board board = level.CreateBoard();
            yield return Build(level, board, true);
            RoadView road = scene.Road;
            // The pocket's trigger is on the bottom row, reachable from the start (cell 21 is not: Claim refuses it).
            Collect(board, PocketTrigger);
            yield return null;
            Assert.That((road.DoorGone(0), road.DoorOf(0).activeSelf, road.DoorStanding(1)), Is.EqualTo((true, false, true)), "at once");

            // A new game: the doors as its board has them, at once (no sinking back up).
            Board fresh = level.CreateBoard();
            scene.Grid.Bind(fresh);
            yield return null;
            Assert.That((road.DoorStanding(0), road.DoorStanding(1), road.DoorOf(0).activeSelf), Is.EqualTo((true, true, true)));
            Assert.That(road.DoorOf(0).transform.localPosition.y, Is.EqualTo(0).Within(1e-4f));

            // An undo to after the opening: open at once, without the sinking.
            scene.Grid.ReducedMotion = false;
            Board opened = fresh.Copy();
            Collect(opened, PocketTrigger);
            scene.Grid.Bind(opened);
            yield return null;
            Assert.That((road.DoorGone(0), road.DoorStanding(1)), Is.EqualTo((true, true)));
        }

        [UnityTest]
        public IEnumerator TheGizmosPlanAgainWhenTheNetworkChanges()
        {
            LevelDefinition level = Sample();
            Board board = level.CreateBoard();
            yield return Build(level, board, true);
            RoadDebugGizmos gizmos = scene.Roads;
            gizmos.ShowBoard(board);
            Assert.That(gizmos.PlannedVersion, Is.EqualTo(0));
            Collect(board, PocketTrigger);
            gizmos.ShowBoard(board);
            Assert.That(gizmos.PlannedVersion, Is.EqualTo(1));
        }
    }
}
