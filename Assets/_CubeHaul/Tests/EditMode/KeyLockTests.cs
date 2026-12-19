using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Grid;
using CubeHaul.Gameplay.Hints;
using CubeHaul.Gameplay.Roads;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Tutorial;
using CubeHaul.Gameplay.Undo;
using CubeHaul.Gameplay.Wild;
using CubeHaul.Levels;
using CubeHaul.Levels.Editing;
using CubeHaul.Levels.Generation;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Task 44 (docs/MECHANICS.md): keys and locks. A key is earned when its cube is collected (never when it is claimed),
    /// once, and opens every lock of it at once: a locked cube becomes an ordinary cube, a gate (a lock on an empty cell)
    /// open space. Until then a locked cube blocks and is no target, and a gate is a wall no flood and no road crosses.
    /// Opening only adds space, so a route being driven stays valid. Locked cubes keep their trucks in the tray (capacity);
    /// a gate is no cube and needs none. Keys are in the undo/restart snapshot; the game plays the same at 3x; a classic
    /// board has no keys. The validator rejects what can never open; the sample level is solved without boosters.
    /// </summary>
    public class KeyLockTests
    {
        const double Frame = 1.0 / 60;
        const string SamplePath = "LevelFormat/examples/key-vault.level.json";

        static Board B(int w, int h, int[] cells, int colors, OpenEdges edges, KeyCube[] keys, params KeyLock[] locks) =>
            new Board(w, h, cells, colors, edges, new BoardRules(null, null, keys, locks));

        static KeyCube Key(int cell, int key) => new KeyCube(cell, key);
        static KeyLock Lock(int cell, int key) => new KeyLock(cell, key);

        static void Collect(Board b, int i)
        {
            b.Claim(i);
            b.Eat(i);
        }

        static (int, int)[] Opened(Board b) => Enumerable.Range(0, b.OpenedCount).Select(b.OpenedAt).ToArray();

        static LevelDefinition Sample()
        {
            LevelReadResult r = LevelDefinitionReader.Read(File.ReadAllText(ProjectPaths.Of(SamplePath)));
            Assert.That(r.Ok, Is.True, string.Join("; ", r.Errors));
            return r.Level;
        }

        static int KeyCell(LevelDefinition level) => level.Rules.Keys.Cubes[0].Cell;

        /// <summary>Per color: cubes left = trucks left in the tray and the slots + trucks sent and not back yet.</summary>
        static void AssertCapacity(GameEngine g, string when)
        {
            GameState s = g.State;
            Board b = g.Board;
            var trucks = new int[b.ColorCount];
            for (int c = 0; c < s.ColumnCount; c++)
                for (int r = 0; r < s.ColumnLength(c); r++)
                    trucks[s.CrateAt(c, r).Color] += s.CrateAt(c, r).Count;
            for (int k = 0; k < s.SlotCount; k++)
                if (s.SlotAt(k) is Crate crate) trucks[crate.Color] += crate.Count;
            for (int i = 0; i < b.CellCount; i++)
                if (b.IsClaimed(i)) trucks[b.Cell(i)]++;
            for (int c = 0; c < b.ColorCount; c++)
                Assert.That(trucks[c], Is.EqualTo(b.RemainingOf(c)), $"color {c} {when}");
        }

        // ---- the board ----

        [Test]
        public void AClaimDoesNotOpenTheLockTheCollectionDoes()
        {
            // One row, trucks from every side: the key cube, a blue cube, the cube its key locks.
            Board b = B(3, 1, new[] { 0, 1, 0 }, 2, OpenEdges.All, new[] { Key(0, 0) }, Lock(2, 0));
            Assert.That((b.HasKeys, b.KeyCount, b.KeyOf(0), b.LockOf(2), b.IsLocked(2), b.LockedCount), Is.EqualTo((true, 1, 0, 0, true, 1)));
            Assert.That(b.ReachableCells(0), Is.EqualTo(new[] { 0 }), "the locked cube is no target");
            Assert.That(b.IsReachable(2), Is.False, "the locked cube is no target");
            b.Claim(0);
            Assert.That((b.IsEarned(0), b.EarnedCount, b.OpenedCount, b.IsLocked(2)), Is.EqualTo((false, 0, 0, true)), "claimed: nothing opens yet");
            Assert.That(b.OpensUp(0), Is.True, "the truck on its way fetches the key of an exposed locked cube");
            b.Eat(0);
            Assert.That((b.IsEarned(0), b.EarnedCount, b.EarnedAt(0)), Is.EqualTo((true, 1, (0, 0))));
            Assert.That(Opened(b), Is.EqualTo(new[] { (2, 0) }));
            Assert.That((b.IsLocked(2), b.LockOf(2), b.LockedCount), Is.EqualTo((false, -1, 0)));
            Assert.That((b.IsReachable(2), b.PickTarget(0)), Is.EqualTo((true, 2)), "an ordinary cube now, reachable at once");
            Assert.That(b.KeyOf(0), Is.EqualTo(-1), "the key left with its cube");
        }

        [Test]
        public void OneKeyOpensAllItsLocksOnceAndTheSameCollectionAgainChangesNothing()
        {
            // 3x2, trucks from the bottom: two locked cubes on top, a gate between the bottom corners, the key bottom left.
            int[] cells = { 1, 1, 1, 0, -1, 0 };
            Board b = B(3, 2, cells, 2, OpenEdges.Bottom, new[] { Key(3, 0) }, Lock(1, 0), Lock(4, 0), Lock(0, 0));
            Assert.That((b.LockedCount, b.IsGate(4), b.IsOpen(4), b.IsLocked(1), b.IsLocked(0)), Is.EqualTo((3, true, false, true, true)));
            Collect(b, 3);
            Assert.That(Opened(b), Is.EqualTo(new[] { (1, 0), (4, 0), (0, 0) }), "every lock of the key, in the level's order");
            Assert.That((b.LockedCount, b.IsGate(4), b.IsOpen(4), b.EarnedCount), Is.EqualTo((0, false, true, 1)));
            Assert.Throws<InvalidOperationException>(() => b.Eat(3), "the same collection again");
            Assert.That((b.EarnedCount, b.OpenedCount, b.LockedCount), Is.EqualTo((1, 3, 0)), "nothing told or opened twice");
        }

        [Test]
        public void AGateIsAWallUntilItsKeyIsCollected()
        {
            // 3x2, trucks from the bottom: the blue cube top middle is walled in by its neighbors and the gate below it.
            int[] cells = { 0, 1, 0, 0, -1, 0 };
            Board b = B(3, 2, cells, 2, OpenEdges.Bottom, new[] { Key(3, 0) }, Lock(4, 0));
            Assert.That((b.IsOpen(4), b.ReachableCount(1)), Is.EqualTo((false, 0)), "the gate is no open space: the blue cube is walled in");
            Assert.That(b.OpensUp(1), Is.False);
            b.Claim(3);
            Assert.That(b.OpensUp(1), Is.True, "the key on its way opens the gate onto it");
            Assert.That((b.IsOpen(4), b.ReachableCount(1)), Is.EqualTo((false, 0)), "a claim opens nothing");
            b.Eat(3);
            Assert.That((b.IsOpen(4), b.IsGate(4)), Is.EqualTo((true, false)));
            Assert.That(b.ReachableCells(1), Is.EqualTo(new[] { 1 }));
        }

        [Test]
        public void AGateOpenedBehindCubesOpensWhenTheyGo()
        {
            // 3x3, trucks from the bottom: the gate in the middle is sealed in by cubes; its key is the bottom-left cube.
            int[] cells = { 0, 0, 0, 0, -1, 0, 0, 0, 0 };
            Board b = B(3, 3, cells, 1, OpenEdges.Bottom, new[] { Key(6, 0) }, Lock(4, 0));
            Collect(b, 6);
            Assert.That((b.LockOf(4), b.IsGate(4), b.IsOpen(4)), Is.EqualTo((-1, false, false)), "unlocked, still sealed");
            Collect(b, 7);
            Assert.That(b.IsOpen(4), Is.True, "open space reaches it now, like any sealed gap");
            Assert.That(b.IsReachable(1), Is.True, "and exposes the cube behind it");
        }

        [Test]
        public void ALockedCubeBlocksAndIsNeverATarget()
        {
            int[] cells = { 0, 0, 1 };
            Board b = B(1, 3, cells, 2, OpenEdges.Bottom, new[] { Key(0, 0) }, Lock(2, 0));
            Assert.That((b.ReachableCount(1), b.PickTarget(1), b.ReachableCount(0)), Is.EqualTo((0, -1, 0)));
            Assert.Throws<InvalidOperationException>(() => b.Claim(2));
            Assert.Throws<InvalidOperationException>(() => b.Eat(2));
            Assert.That((b.Remaining, b.RemainingOf(1)), Is.EqualTo((3, 1)), "its color counts all along: its trucks stay in the tray");
            MechanicCheck.Result r = MechanicCheck.Analyze(1, 3, cells, 2, OpenEdges.Bottom, new BoardRules(null, null, new[] { Key(0, 0) }, new[] { Lock(2, 0) }));
            Assert.That((r.KeyNeverCollected(0), r.LockNeverOpens(2), r.Stranded), Is.EqualTo((true, true, 3)), "its key is behind it");
        }

        [Test]
        public void KeysLockingEachOtherAreADeadEnd()
        {
            int[] cells = { 0, 1, 0 };
            var rules = new BoardRules(null, null, new[] { Key(0, 0), Key(2, 1) }, new[] { Lock(2, 0), Lock(0, 1) });
            MechanicCheck.Result r = MechanicCheck.Analyze(3, 1, cells, 2, OpenEdges.All, rules);
            Assert.That((r.KeyNeverCollected(0), r.KeyNeverCollected(2), r.LockNeverOpens(0), r.LockNeverOpens(2), r.Stranded), Is.EqualTo((true, true, true, true, 2)));
            var chain = new BoardRules(null, null, new[] { Key(0, 0), Key(2, 1) }, new[] { Lock(2, 0) });
            Assert.That(MechanicCheck.Analyze(3, 1, cells, 2, OpenEdges.All, chain).AllClear, Is.True, "a chain is fine");
        }

        [Test]
        public void NoRouteGoesThroughAClosedGateAndOpeningKeepsRoutesValid()
        {
            // 3x3, trucks from the bottom: the left column is empty behind a gate (6), the right one open; the target is
            // the top middle cube, reached from the right.
            int[] cells = { -1, 0, -1, -1, 1, -1, -1, 1, -1 };
            Board b = B(3, 3, cells, 2, OpenEdges.Bottom, new[] { Key(7, 0) }, Lock(6, 0));
            Assert.That((b.IsOpen(0), b.IsOpen(3), b.IsOpen(6), b.IsOpen(8), b.IsReachable(1)), Is.EqualTo((false, false, false, true, true)));
            RoadPathPlanner roads = RoadPathPlanner.ForBoard(b);
            List<PointD> route = roads.Route(1);
            Assert.That(roads.LastWayInCell, Is.EqualTo(8), "in by the open column");
            foreach (int shut in new[] { 0, 3, 6 })
                Assert.That(route.Any(p => Near(p, roads.Center(shut))), Is.False, $"never through cell {shut}");
            var onRoute = new List<int>();
            foreach (int i in new[] { 2, 5, 8 })
                if (route.Any(p => Near(p, roads.Center(i)))) onRoute.Add(i);
            Collect(b, 7);
            Assert.That((b.IsOpen(6), b.IsOpen(3), b.IsOpen(0)), Is.EqualTo((true, true, true)), "the gate on the edge opens with what it sealed");
            Assert.That(onRoute.All(b.IsOpen), Is.True, "the route being driven is still open road");
            Assert.That(roads.Route(1).Count, Is.GreaterThan(1));
        }

        static bool Near(PointD a, PointD b) => Math.Abs(a.X - b.X) < 1e-6 && Math.Abs(a.Y - b.Y) < 1e-6;

        [Test]
        public void ACopyKeepsKeysAndLocksAndIsItsOwn()
        {
            Board b = B(3, 1, new[] { 0, 1, 0 }, 2, OpenEdges.All, new[] { Key(0, 0) }, Lock(2, 0));
            Board copy = b.Copy(), seen = b.CopyAsSeen();
            Assert.That((copy.IsLocked(2), seen.IsLocked(2), seen.KeyOf(0)), Is.EqualTo((true, true, 0)), "keys and locks are seen: the player's copy has them");
            Collect(copy, 0);
            Assert.That((copy.IsLocked(2), copy.EarnedCount, b.IsLocked(2), b.EarnedCount, b.IsEarned(0)), Is.EqualTo((false, 1, true, 0, false)));
        }

        [Test]
        public void BadKeysAndLocksAreRefused()
        {
            int[] cells = { 0, -1, 0 };
            void Refused(string why, KeyCube[] keys, params KeyLock[] locks) =>
                Assert.Throws<ArgumentException>(() => B(3, 1, cells, 1, OpenEdges.All, keys, locks), why);
            Refused("key on an empty cell", new[] { Key(1, 0) });
            Refused("key outside", new[] { Key(3, 0) });
            Refused("negative key", new[] { Key(0, -1) });
            Refused("two keys in one cell", new[] { Key(0, 0), Key(0, 1) });
            Refused("one key held by two cubes", new[] { Key(0, 0), Key(2, 0) });
            Refused("lock outside", new[] { Key(0, 0) }, Lock(3, 0));
            Refused("lock with no cube holding its key", new[] { Key(0, 0) }, Lock(2, 1));
            Refused("locked twice", new[] { Key(0, 0) }, Lock(2, 0), Lock(2, 0));
            Assert.Throws<ArgumentException>(() => new Board(3, 1, cells, 1, OpenEdges.All,
                new BoardRules(null, new[] { new IceCube(0, 1) }, new[] { Key(0, 0) }, new KeyLock[0])), "a key on an iced cube");
            Assert.Throws<ArgumentException>(() => new Board(3, 1, cells, 1, OpenEdges.All,
                new BoardRules(new[] { new MysteryCube(2, MysteryReveal.Exposed) }, null, new[] { Key(0, 0) }, new[] { Lock(2, 0) })), "a lock on a mystery cube");
        }

        [Test]
        public void TheClassicBoardHasNoKeys()
        {
            Assert.That((BoardRules.Classic.Keys.Count, BoardRules.Classic.Locks.Count, BoardRules.Classic.IsClassic), Is.EqualTo((0, 0, true)));
            Assert.That(new BoardRules(null, null, new KeyCube[0], new KeyLock[0]).IsClassic, Is.True);
            Assert.That(new BoardRules(null, null, new[] { Key(0, 0) }).IsClassic, Is.False);
            // The tutorial (a classic level) played to the end: no keys, nothing told.
            GameSession s = GameSession.For(TutorialScript.Default.Level);
            int told = 0;
            s.KeyCollected += (key, cell) => told++;
            s.LockOpened += (cell, key) => told++;
            Assert.That(AutoPlayer.Play(s, Frame), Is.EqualTo(AutoPlayOutcome.Won));
            Board b = s.Game.Board;
            Assert.That((b.HasKeys, b.KeyCount, b.LockedCount, b.EarnedCount, b.OpenedCount, told), Is.EqualTo((false, 0, 0, 0, 0, 0)));
            Assert.That((b.KeyOf(0), b.LockOf(0), b.IsLocked(0), b.IsGate(0), b.IsEarned(0)), Is.EqualTo((-1, -1, false, false, false)));
        }

        // ---- the level and the session ----

        [Test]
        public void TheSampleIsValidSolvedWithoutBoostersAndWon()
        {
            LevelDefinition level = Sample();
            LevelReadResult read = LevelDefinitionReader.Read(File.ReadAllText(ProjectPaths.Of(SamplePath)));
            Assert.That(read.Warnings, Is.Empty);
            Assert.That((level.SchemaVersion, level.Rules.Keys.Cubes.Length, level.Rules.Keys.Locks.Length), Is.EqualTo((2, 1, 3)));
            Assert.That(level.Rules.Mechanics, Is.EqualTo(new[] { Mechanics.KeysName }));
            int gates = level.Rules.Keys.Locks.Count(l => level.Picture.Cells[l.Cell] == Cells.Empty);
            Assert.That((gates, level.Rules.Keys.Locks.Length - gates), Is.EqualTo((2, 1)), "one key: two gates and a locked cube");
            Assert.That(MechanicCheck.Analyze(level).AllClear, Is.True);
            PaletteColor gold = KeyLook.ColorOf(0);
            foreach (string hex in level.Picture.Palette)
            {
                PaletteColor c = PaletteColor.Parse(hex);
                int far = Math.Abs(c.R - gold.R) + Math.Abs(c.G - gold.G) + Math.Abs(c.B - gold.B);
                Assert.That(far, Is.GreaterThan(90), $"{hex}: no cube of nearly its key's color in the sample");
            }
            SolveCheck check = GreedySolver.Check(level);
            Assert.That(check.Verdict, Is.EqualTo(SolveVerdict.Solved), "the greedy player, no boosters");
            Assert.That((check.Result.Ticks, check.Result.Taps), Is.EqualTo((level.DifficultyMetadata.Greedy.Ticks, level.DifficultyMetadata.Greedy.Taps)));
            Assert.That(RandomPlayer.WinRate(level), Is.EqualTo(level.DifficultyMetadata.WinRate));

            GameSession s = GameSession.For(level);
            var keys = new List<(int, int)>();
            var locks = new List<(int, int)>();
            s.KeyCollected += (key, cell) => keys.Add((key, cell));
            s.LockOpened += (cell, key) => locks.Add((cell, key));
            for (int f = 0; f < 50_000 && s.Game.Status == GameStatus.Playing; f++)
            {
                AutoPlayer.Act(s);
                s.Advance(Frame);
                if (f % 30 == 0) AssertCapacity(s.Game, "at frame " + f);
            }
            Assert.That(s.Game.Status, Is.EqualTo(GameStatus.Won));
            Assert.That(s.SlotBoostUsed || s.WildTrucksSent > 0 || s.ShufflesDone > 0, Is.False, "no boosters");
            Assert.That(keys, Is.EqualTo(new[] { (0, KeyCell(level)) }), "the key, once");
            Assert.That(locks, Is.EqualTo(level.Rules.Keys.Locks.Select(l => (l.Cell, 0)).ToArray()), "each lock once, in order");
        }

        [Test]
        public void TheKeyIsToldOnCollectionNotOnClaimAndNeverAgain()
        {
            LevelDefinition level = Sample();
            int keyCell = KeyCell(level);
            GameSession s = GameSession.For(level);
            int keys = 0, locks = 0;
            s.KeyCollected += (key, cell) => keys++;
            s.LockOpened += (cell, key) => locks++;
            int f = 0;
            for (; f < 20_000 && !s.Game.Board.IsClaimed(keyCell) && s.Game.Board.Cell(keyCell) != Cells.Empty; f++)
            {
                AutoPlayer.Act(s);
                s.Advance(Frame);
            }
            Assert.That(s.Game.Board.IsClaimed(keyCell), Is.True, "a truck is on its way for the key cube");
            Assert.That((keys, locks, s.Game.Board.IsEarned(0), s.Game.Board.LockedCount), Is.EqualTo((0, 0, false, 3)), "claimed: nothing opens");
            for (; f < 20_000 && s.Game.Board.Cell(keyCell) != Cells.Empty; f++)
            {
                AutoPlayer.Act(s);
                s.Advance(Frame);
            }
            Assert.That((keys, locks, s.Game.Board.IsEarned(0), s.Game.Board.LockedCount), Is.EqualTo((1, 3, true, 0)), "collected: every lock opens");
            for (int more = 0; more < 120; more++) s.Advance(Frame);
            Assert.That((keys, locks, s.Game.Board.EarnedCount, s.Game.Board.OpenedCount), Is.EqualTo((1, 3, 1, 3)), "told once, never again");
        }

        [Test]
        public void ItPlaysTheSameAtThreeTimesSpeedAndEveryRunAlike()
        {
            List<(int, int)> Run(int speed)
            {
                GameSession s = GameSession.For(Sample());
                s.SetSpeed(speed);
                var told = new List<(int, int)>();
                s.KeyCollected += (key, cell) => told.Add((key, cell));
                s.LockOpened += (cell, key) => told.Add((cell, key));
                Assert.That(AutoPlayer.Play(s, Frame), Is.EqualTo(AutoPlayOutcome.Won), "at " + speed + "x");
                Assert.That((s.Game.Board.LockedCount, s.Game.Board.Remaining), Is.EqualTo((0, 0)));
                return told;
            }
            List<(int, int)> once = Run(1), again = Run(1), fast = Run(3), fastAgain = Run(3);
            Assert.That(again, Is.EqualTo(once), "deterministic at 1x");
            Assert.That(fastAgain, Is.EqualTo(fast), "deterministic at 3x");
            Assert.That(fast, Is.EqualTo(once), "the same key and locks in the same order at either speed");
        }

        [Test]
        public void UndoAndRestartBringTheLocksBack()
        {
            GameSession s = GameSession.For(Sample());
            SessionCheckpoint start = SessionCheckpoint.Of(s);
            for (int f = 0; f < 20_000 && s.Game.Board.EarnedCount == 0; f++)
            {
                AutoPlayer.Act(s);
                s.Advance(Frame);
            }
            Assert.That((s.Game.Board.EarnedCount, s.Game.Board.LockedCount), Is.EqualTo((1, 0)));
            SessionCheckpoint mid = SessionCheckpoint.Of(s);

            // Back to the start: locked again, the key not earned, and the gates walls again.
            GameSession back = start.Restore();
            Board b = back.Game.Board;
            Assert.That((b.EarnedCount, b.OpenedCount, b.LockedCount, b.IsEarned(0)), Is.EqualTo((0, 0, 3, false)));
            foreach (LockDefinition l in Sample().Rules.Keys.Locks)
                Assert.That((b.LockOf(l.Cell), b.IsOpen(l.Cell)), Is.EqualTo((0, false)), "lock " + l.Cell);
            GameSession restart = GameSession.For(Sample());
            Assert.That(Enumerable.Range(0, 49).Select(restart.Game.Board.LockOf), Is.EqualTo(Enumerable.Range(0, 49).Select(b.LockOf)));
            Assert.That(Enumerable.Range(0, 49).Select(restart.Game.Board.IsOpen), Is.EqualTo(Enumerable.Range(0, 49).Select(b.IsOpen)));

            // A restored game tells only what opens after it: here nothing more, and it plays on to the win.
            GameSession resumed = mid.Restore();
            int later = 0;
            resumed.KeyCollected += (key, cell) => later++;
            resumed.LockOpened += (cell, key) => later++;
            Assert.That(AutoPlayer.Play(resumed, Frame), Is.EqualTo(AutoPlayOutcome.Won));
            Assert.That(later, Is.EqualTo(0), "the key and its locks are not told again");
            Assert.That(s.Game.Board.Remaining, Is.GreaterThan(resumed.Game.Board.Remaining), "the restored copy is its own");

            // From the start again, the key is told once more: it is a new game from there.
            int fresh = 0;
            back.KeyCollected += (key, cell) => fresh++;
            Assert.That(AutoPlayer.Play(back, Frame), Is.EqualTo(AutoPlayOutcome.Won));
            Assert.That(fresh, Is.EqualTo(1));
        }

        [Test]
        public void TheWildTruckWaitsForTheKey()
        {
            LevelDefinition level = Sample();
            GameSession s = GameSession.For(level);
            int locked = level.Rules.Keys.Locks.First(l => level.Picture.Cells[l.Cell] != Cells.Empty).Cell;
            int gate = level.Rules.Keys.Locks.First(l => level.Picture.Cells[l.Cell] == Cells.Empty).Cell;
            Assert.That(s.WildBlockerFor(locked), Is.EqualTo(WildBlock.KeyLocked));
            Assert.That(s.SendWildTruck(locked), Is.Null);
            Assert.That(s.WildBlockerFor(gate), Is.EqualTo(WildBlock.NoCube), "a gate is no cube");
            Assert.That(WildTexts.KeyOf(WildBlock.KeyLocked), Is.EqualTo(WildTexts.KeyLocked));
            Assert.That(WildTexts.Get(WildTexts.KeyLocked), Does.Contain("key"));
        }

        [Test]
        public void TheHintSeesTheLocks()
        {
            // At the start only the key opens the vault: the hint has a move, and never one for a locked cube's sake alone.
            GameSession s = GameSession.For(Sample());
            HintResult hint = HintSearch.For(s);
            Assert.That(hint.Kind, Is.EqualTo(HintKind.Tap));
            Board seen = s.Game.Board.CopyAsSeen();
            Assert.That((seen.LockedCount, seen.IsLocked(KeyCell(Sample()))), Is.EqualTo((3, false)), "the hint's board has the locks");
        }

        [Test]
        public void BakingAKeysLevelIsVerifiedWithItsRules()
        {
            BakeResult baked = LevelBaker.Bake(Sample());
            Assert.That(baked.RulesCheck.HasValue, Is.True);
            Assert.That((baked.Verified, baked.RulesCheck.Value.Solved), Is.EqualTo((true, true)));
            LevelDefinition locked = Sample();
            locked.Rules.Keys.Locks = locked.Rules.Keys.Locks.Concat(new[] { new LockDefinition(KeyCell(locked), "gold") }).ToArray();
            Assert.That(MechanicCheck.Analyze(locked).AllClear, Is.False, "the key behind its own lock");
            Assert.That(GreedySolver.Check(locked).Solved, Is.False);
        }

        // ---- validation ----

        [TestCase("{ \"cell\": 42, \"key\": \"gold\" }", "DUPLICATE_LOCK_CELL", "/rules/keys/locks/3/cell")]
        [TestCase("{ \"cell\": 49, \"key\": \"gold\" }", "LOCK_CELL", "/rules/keys/locks/3/cell")]
        [TestCase("{ \"cell\": 10, \"key\": \"silver\" }", "UNKNOWN_KEY", "/rules/keys/locks/3/key")]
        [TestCase("{ \"cell\": 10, \"key\": \"Gold\" }", "INVALID_VALUE", "/rules/keys/locks/3/key")]
        public void BadLocksAreReported(string extra, string code, string path)
        {
            // The sample's locks plus one more (the key cell 42 locked twice is the first case: 42 is locked first).
            string text = File.ReadAllText(ProjectPaths.Of(SamplePath));
            if (code == "DUPLICATE_LOCK_CELL") extra = "{ \"cell\": 45, \"key\": \"gold\" }";
            string bad = text.Replace("{ \"cell\": 17, \"key\": \"gold\" }", "{ \"cell\": 17, \"key\": \"gold\" },\n        " + extra);
            LevelReadResult r = LevelDefinitionReader.Read(bad);
            Assert.That(r.Errors.Select(e => (e.Code, e.Path)), Is.EqualTo(new[] { (code, path) }), r.Describe());
        }

        [Test]
        public void AKeyBehindItsOwnLockIsReported()
        {
            string text = File.ReadAllText(ProjectPaths.Of(SamplePath))
                .Replace("{ \"cell\": 17, \"key\": \"gold\" }", "{ \"cell\": 17, \"key\": \"gold\" },\n        { \"cell\": 42, \"key\": \"gold\" }");
            LevelReadResult r = LevelDefinitionReader.Read(text);
            Assert.That(r.Errors.Select(e => e.Code).Distinct(), Is.EqualTo(new[] { IssueCodes.KeyNeverCollected, IssueCodes.LockNeverOpens }), r.Describe());
            Assert.That(r.Errors.First().Path, Is.EqualTo("/rules/keys/cubes/0"));
            Assert.That(r.Errors.Count(e => e.Code == IssueCodes.LockNeverOpens), Is.EqualTo(4), "every lock of the key");
        }

        [Test]
        public void KeysAreNotCombinedYet()
        {
            string text = File.ReadAllText(ProjectPaths.Of(SamplePath))
                .Replace("\"mechanics\": [\"keys\"],", "\"mechanics\": [\"keys\", \"ice\"],\n    \"ice\": { \"cubes\": [ { \"cell\": 44, \"layers\": 1 } ] },");
            LevelReadResult r = LevelDefinitionReader.Read(text);
            Assert.That(r.Errors.Select(e => (e.Code, e.Path)), Is.EqualTo(new[] { (IssueCodes.MechanicsNotCombinable, "/rules/mechanics/1") }), r.Describe());
            Assert.That(Mechanics.CanCombine(Mechanics.KeysName, Mechanics.IceName), Is.False);
            Assert.That(Mechanics.CanCombine(Mechanics.MysteryName, Mechanics.KeysName), Is.False);
        }

        [Test]
        public void TheWriterRoundTripsKeys()
        {
            string text = File.ReadAllText(ProjectPaths.Of(SamplePath));
            Assert.That(LevelDefinitionWriter.ToJson(Sample()), Is.EqualTo(text.Replace("\r\n", "\n")), "the sample is written as the writer writes");
            LevelDefinition copy = Sample().DeepCopy();
            copy.Rules.Keys.Cubes[0].Key = "brass";
            Assert.That(Sample().Rules.Keys.Cubes[0].Key, Is.EqualTo("gold"), "a deep copy shares nothing");
            Assert.That(copy.ToBoardRules().Locks.All(l => l.Key == -1), Is.True, "locks naming a key no cube holds: refused by the board");
        }

        // ---- the grid model, the look and authoring ----

        [Test]
        public void TheFieldShowsKeysLocksAndGatesUntilTheyOpen()
        {
            LevelDefinition level = Sample();
            GameSession s = GameSession.For(level);
            var field = new CubeField(level.Picture);
            Assert.That((field.KeyCount, field.LockedCount, field.GateCount), Is.EqualTo((0, 0, 0)), "the picture alone knows no keys");
            var changed = new List<int>();
            field.Sync(s.Game.Board, changed);
            int keyCell = KeyCell(level);
            Assert.That((field.KeyCount, field.LockedCount, field.GateCount), Is.EqualTo((1, 1, 2)));
            Assert.That((field.KeyOf(keyCell), field.IsLocked(17), field.IsGate(45), field.IsGate(31), field.LockOf(45)), Is.EqualTo((0, true, true, true, 0)));
            Assert.That(changed, Is.SupersetOf(new[] { keyCell, 17, 45, 31 }));
            for (int f = 0; f < 20_000 && s.Game.Board.EarnedCount == 0; f++)
            {
                AutoPlayer.Act(s);
                s.Advance(Frame);
            }
            changed.Clear();
            field.Sync(s.Game.Board, changed);
            Assert.That((field.KeyCount, field.LockedCount, field.GateCount), Is.EqualTo((0, 0, 0)));
            Assert.That(changed, Is.SupersetOf(new[] { keyCell, 17, 45, 31 }));
            Assert.That((field.StateOf(keyCell), field.StateOf(17), field.LockOf(45)), Is.EqualTo((CubeState.Empty, CubeState.Present, -1)));
            changed.Clear();
            Assert.That(field.Sync(s.Game.Board, changed) >= 0 && !changed.Contains(45), Is.True, "an opened gate is not told again");
        }

        [Test]
        public void KeysAndPadlocksReadOnEveryCube()
        {
            Assert.That(KeyLook.Colors.Distinct().Count(), Is.EqualTo(KeyLook.Colors.Length), "every key its own color");
            Assert.That(KeyLook.ColorOf(KeyLook.Colors.Length), Is.EqualTo(KeyLook.ColorOf(0)), "then again from the first");
            Assert.Throws<ArgumentOutOfRangeException>(() => KeyLook.ColorOf(-1));
            foreach (PaletteColor c in KeyLook.Colors)
                Assert.That(c.Luminance - KeyLook.Dark.Luminance, Is.GreaterThan(0.3), $"{c} on its dark badge");
            float[] badge = KeyLook.Badge(), ring = KeyLook.BadgeRing();
            foreach (float[] shape in new[] { badge, ring, KeyLook.Key(), KeyLook.Padlock(), KeyLook.Keyhole(), KeyLook.GateTop() })
            {
                Assert.That(shape.Length > 0 && shape.Length % 6 == 0, Is.True, "triangles");
                Assert.That(shape.All(v => !float.IsNaN(v) && Math.Abs(v) <= 0.5f), Is.True, "on the top");
            }
            float badgeReach = Reach(badge), ringReach = Reach(ring);
            Assert.That(ringReach, Is.EqualTo(KeyLook.BadgeRadius + KeyLook.RingWidth).Within(1e-4), "the ring round the badge");
            Assert.That(ringReach, Is.LessThan(0.4f), "on the cube's flat top, not over its rounded edge");
            foreach (float[] glyph in new[] { KeyLook.Key(), KeyLook.Padlock(), KeyLook.Keyhole() })
                Assert.That(Reach(glyph), Is.LessThan(KeyLook.BadgeRadius - 0.02f), "inside the dark badge, so it reads on any cube");
            Assert.That(badgeReach, Is.GreaterThan(KeyLook.BadgeRadius), "the badge reaches under the ring: no seam");
            Assert.That(Extent(KeyLook.GateTop()), Is.EqualTo(1f).Within(1e-4), "a gate is crossed edge to edge");
            Assert.That((KeyLook.GateHeight, KeyLook.GateWidth, KeyLook.GateBadgeScale), Is.EqualTo((0.2f, 0.92f, 0.6f))
                .Using<(float, float, float)>((a, b) => a.Equals(b) ? 0 : 1));
            Assert.That(KeyLook.GateHeight, Is.LessThan(0.5f), "a gate is low: no cube");
        }

        static float Reach(float[] t)
        {
            float r = 0;
            for (int k = 0; k < t.Length; k += 2) r = Math.Max(r, (float)Math.Sqrt(t[k] * t[k] + t[k + 1] * t[k + 1]));
            return r;
        }

        static float Extent(float[] t)
        {
            float minX = float.MaxValue, maxX = float.MinValue, minY = float.MaxValue, maxY = float.MinValue;
            for (int k = 0; k < t.Length; k += 2)
            {
                minX = Math.Min(minX, t[k]);
                maxX = Math.Max(maxX, t[k]);
                minY = Math.Min(minY, t[k + 1]);
                maxY = Math.Max(maxY, t[k + 1]);
            }
            return (maxX - minX) * (maxY - minY);
        }

        [Test]
        public void TheDraftAuthorsKeysAndLocks()
        {
            LevelDefinition level = Sample();
            LevelDraft draft = LevelDraft.FromDefinition(level);
            Assert.That((draft.HasKeys, draft.HasIce, draft.HasMystery, draft.HasMechanics, draft.KeyCubes.Count, draft.Locks.Count), Is.EqualTo((true, false, false, true, 1, 3)));
            Assert.That((draft.KeyAt(0, 6), draft.LockAt(3, 6), draft.LockAt(3, 2), draft.LockAt(0, 0)), Is.EqualTo(("gold", "gold", "gold", (string)null)));
            LevelDefinition back = draft.ToDefinition();
            Assert.That(back.SchemaVersion, Is.EqualTo(LevelDefinition.MechanicsSchemaVersion));
            Assert.That(back.Rules.Mechanics, Is.EqualTo(new[] { Mechanics.KeysName }));
            Assert.That(back.Rules.Keys.Locks.Select(l => (l.Cell, l.Key)), Is.EqualTo(level.Rules.Keys.Locks.Select(l => (l.Cell, l.Key))));
            Assert.That(draft.Problems(), Is.Empty, string.Join("; ", draft.Problems()));

            Assert.That(draft.SetKey(3, 6, "silver"), Is.False, "a gate's cell has no cube to hold a key");
            Assert.That(draft.SetKey(1, 6, "Gold"), Is.False, "not a key name");
            Assert.That(draft.SetKey(1, 6, "gold"), Is.False, "gold is held already");
            Assert.That(draft.SetIce(1, 6, 1), Is.False, "not combined with ice yet");
            Assert.That(draft.SetMystery(1, 6, MysteryReveal.Exposed), Is.False, "nor with mystery cubes");
            Assert.That(draft.SetLock(0, 6, "gold"), Is.True, "the key behind its own lock");
            Assert.That(draft.Problems().Any(p => p.Contains("never be collected")), Is.True, string.Join("; ", draft.Problems()));
            Assert.That(draft.SetLock(0, 6, null), Is.True);
            Assert.That(draft.SetLock(0, 6, null), Is.False);
            Assert.That(draft.Problems(), Is.Empty);
            Assert.That(draft.SetKey(0, 6, null) && draft.SetLock(3, 6, null) && draft.SetLock(3, 4, null) && draft.SetLock(3, 2, null), Is.True);
            Assert.That((draft.HasKeys, draft.HasMechanics, draft.ToDefinition().SchemaVersion), Is.EqualTo((false, false, LevelDefinition.CurrentSchemaVersion)), "a classic level again");
        }
    }
}
