using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CubeHaul.Domain;
using CubeHaul.Gameplay;
using CubeHaul.Gameplay.Boosters;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Trucks;
using CubeHaul.Gameplay.Tutorial;
using CubeHaul.Gameplay.Undo;
using CubeHaul.Levels;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Task 33 acceptance (docs/UNDO.md), engine-free: a checkpoint is the whole session, independent of it; undoing gives
    /// back the game just before the last tap, trucks, cooldowns and crates in flight included, and playing on from it is
    /// the same game as if the tap had never been made; no cube is collected twice or lost; only the last move goes back,
    /// not after a win nor after +1 Slot, nor across a restart.
    /// </summary>
    public class UndoTests
    {
        const double Frame = 1.0 / 60;

        /// <summary>The tutorial's 4x4 board (Task 31): red reachable first, then blue, then yellow; three slots.</summary>
        static GameSession Small() => GameSession.For(TutorialScript.Default.Level);

        /// <summary>1 x 2, trucks from the bottom only, one slot: a blue cube on a red one. Blue first is stuck at once.</summary>
        static GameSession OneSlot() => GameSession.For(Read(@"{
  ""schemaVersion"": 1, ""levelId"": ""undo-one-slot"", ""themeId"": ""default"", ""name"": ""One slot"",
  ""picture"": { ""width"": 1, ""height"": 2, ""palette"": [""#e8424f"", ""#3fb6f2""], ""cells"": [1, 0] },
  ""edges"": ""bottom"", ""slotCount"": 1,
  ""tray"": { ""columns"": [ [ { ""id"": 0, ""color"": 1, ""count"": 1 } ], [ { ""id"": 1, ""color"": 0, ""count"": 1 } ] ] }
}"));

        static LevelDefinition Read(string json)
        {
            LevelReadResult r = LevelDefinitionReader.Read(json);
            Assert.That(r.Ok, Is.True, string.Join("; ", r.Errors));
            return r.Level;
        }

        static void AdvanceUntil(GameSession s, Func<bool> done, string what, int maxFrames = 20_000)
        {
            for (int f = 0; f < maxFrames && !done(); f++) s.Advance(Frame);
            Assert.That(done(), Is.True, what);
        }

        static IEnumerable<TruckMotion> Trucks(GameSession s)
        {
            for (int lane = 0; lane < Gameplay.Roads.RoadLayout.LaneCount; lane++)
            {
                Queue<TruckMotion>.Enumerator e = s.Fleet.Queue(lane);
                while (e.MoveNext()) yield return e.Current;
            }
            foreach (TruckMotion t in s.Fleet.OnRoad) yield return t;
        }

        /// <summary>Everything that decides how the session goes on, written out.</summary>
        static string Fingerprint(GameSession s)
        {
            GameEngine g = s.Game;
            var b = new StringBuilder();
            var cells = new int[g.Board.CellCount];
            g.Board.CopyCells(cells);
            b.Append(g.Status).Append('|').Append(string.Join(",", cells)).Append('|');
            b.Append(string.Join(",", Enumerable.Range(0, g.Board.CellCount).Where(g.Board.IsClaimed))).Append('|');
            b.Append(g.Board.Remaining).Append('/').Append(g.Board.Pending).Append('|');
            for (int k = 0; k < g.State.SlotCount; k++)
                b.Append(g.State.SlotAt(k) is Crate c ? $"{c.Id}:{c.Color}x{c.Count}" : "-").Append(',');
            b.Append('|');
            for (int c = 0; c < g.State.ColumnCount; c++)
            {
                for (int r = 0; r < g.State.ColumnLength(c); r++) b.Append(g.State.CrateAt(c, r).Id).Append(':').Append(g.State.CrateAt(c, r).Count).Append(' ');
                b.Append(';');
            }
            b.Append('|');
            for (int k = 0; k < SimConstants.MaxSlots; k++)
                b.Append(s.Scheduler.CooldownOf(k).ToString("R")).Append('/').Append(s.Scheduler.FlightOf(k).ToString("R")).Append(',');
            b.Append('|');
            foreach (TruckMotion t in Trucks(s))
                b.Append($"{t.Cell}:{t.Slot}:{t.Color}:{t.State}:{t.Step}:{t.X:R}:{t.Y:R}:{t.Angle:R}:{t.Wait:R}:{t.HasCargo}:{t.Odometer:R};");
            b.Append('|').Append(s.Speed).Append('|').Append(s.Frames).Append('|').Append(s.RealTime.ToString("R")).Append('|')
             .Append(s.SimTime.ToString("R")).Append('|').Append(s.OverlayDelay.ToString("R")).Append('|').Append(s.SlotBoostUsed);
            return b.ToString();
        }

        /// <summary>
        /// The game's books balance: every cube still on the board is either waited for by a crate's truck to come or
        /// claimed by a truck on its way (none lost, none counted twice), and the trucks on the way are the claims.
        /// </summary>
        static void AssertConsistent(GameSession s, string where)
        {
            GameState st = s.Game.State;
            int trucksToCome = 0;
            for (int k = 0; k < st.SlotCount; k++) trucksToCome += st.SlotAt(k)?.Count ?? 0;
            for (int c = 0; c < st.ColumnCount; c++)
                for (int r = 0; r < st.ColumnLength(c); r++) trucksToCome += st.CrateAt(c, r).Count;
            Board board = s.Game.Board;
            Assert.That(board.Remaining, Is.EqualTo(trucksToCome + board.Pending), $"{where}: cubes = trucks to come + claims");
            int claimed = Enumerable.Range(0, board.CellCount).Count(board.IsClaimed);
            Assert.That(claimed, Is.EqualTo(board.Pending), $"{where}: claimed cells");
            Assert.That(Trucks(s).Count(t => !t.HasCargo), Is.EqualTo(board.Pending), $"{where}: a truck on its way for each claim");
            var cells = new int[board.CellCount];
            board.CopyCells(cells);
            Assert.That(cells.Count(c => c >= 0), Is.EqualTo(board.Remaining), $"{where}: cubes on the board");
        }

        /// <summary>A script of input: at frame f, tap column c (if it can be tapped).</summary>
        static List<(int frame, int col)> Script(GameSession like, int seed, int frames)
        {
            var rng = new Random(seed);
            var script = new List<(int, int)>();
            for (int f = 0; f < frames; f++)
                if (rng.NextDouble() < 0.08) script.Add((f, rng.Next(like.Game.State.ColumnCount)));
            return script;
        }

        /// <summary>Plays <paramref name="frames"/> frames of a script, from frame <paramref name="from"/>; logs what happens.</summary>
        static void PlayScript(GameSession s, Func<GameSession, int, int> tap, List<(int frame, int col)> script, int from, int frames, StringBuilder log)
        {
            if (log != null)
            {
                s.TruckSent += t => log.Append($"S{s.Frames}:{t.Cell}:{t.Slot} ");
                s.CubeCollected += t => log.Append($"C{s.Frames}:{t.Cell} ");
                s.CrateLanded += k => log.Append($"L{s.Frames}:{k} ");
            }
            for (int f = from; f < from + frames; f++)
            {
                foreach ((int frame, int col) in script)
                    if (frame == f) tap(s, col);
                s.Advance(Frame);
            }
        }

        // ---- The checkpoint ----

        [Test]
        public void ACheckpointIsTheWholeSessionAndIndependentOfIt()
        {
            GameSession s = Small();
            s.SetSpeed(2);
            s.Tap(0);
            AdvanceUntil(s, () => s.TrucksOut > 0 && s.Fleet.OnRoadCount > 0, "a truck on the road");
            s.Tap(1);
            Assert.That(s.Scheduler.FlightCount, Is.GreaterThan(0), "a crate in flight");
            string at = Fingerprint(s);

            SessionCheckpoint cp = SessionCheckpoint.Of(s, 0.004);
            Assert.That((cp.Frames, cp.ClockRemainder, cp.Status), Is.EqualTo((s.Frames, 0.004, GameStatus.Playing)));
            GameSession first = cp.Restore();
            Assert.That(first, Is.Not.SameAs(s));
            Assert.That((first.IsRestored, s.IsRestored), Is.EqualTo((true, false)));
            Assert.That(Fingerprint(first), Is.EqualTo(at), "everything copied");
            AssertConsistent(first, "restored");

            // Playing the session on changes neither the checkpoint nor what it restores…
            Assert.That(CarefulPlayer.Play(s, Frame), Is.EqualTo(GameStatus.Won));
            Assert.That(Fingerprint(cp.Restore()), Is.EqualTo(at));
            // …nor does playing a restored one, and two restores are two games.
            GameSession second = cp.Restore();
            Assert.That(CarefulPlayer.Play(first, Frame), Is.EqualTo(GameStatus.Won));
            Assert.That(Fingerprint(second), Is.EqualTo(at));
            Assert.That(Fingerprint(cp.Restore()), Is.EqualTo(at));
            // The copies share no truck with the original.
            Assert.That(Trucks(second).Intersect(Trucks(cp.Restore())), Is.Empty);
        }

        [Test]
        public void ARestoredSessionPlaysExactlyAsTheOriginalWouldHave()
        {
            // Two twins; one is frozen and restored mid-game; both are played the same: the same game, step by step.
            LevelDefinition level = TestLevels.Content.GetAt(0);
            GameSession a = GameSession.For(level), b = GameSession.For(level);
            List<(int, int)> script = Script(a, 7, 3000);
            PlayScript(a, (s, c) => s.Tap(c), script, 0, 900, null);
            PlayScript(b, (s, c) => s.Tap(c), script, 0, 900, null);
            GameSession restored = SessionCheckpoint.Of(b).Restore();
            var la = new StringBuilder();
            var lr = new StringBuilder();
            PlayScript(a, (s, c) => s.Tap(c), script, 900, 2100, la);
            PlayScript(restored, (s, c) => s.Tap(c), script, 900, 2100, lr);
            Assert.That(lr.ToString(), Is.EqualTo(la.ToString()), "the same trucks, cubes and landings, on the same steps");
            Assert.That(Fingerprint(restored), Is.EqualTo(Fingerprint(a)));
        }

        // ---- Undo ----

        [Test]
        public void UndoRightAfterATapPutsTheCrateBackAtTheFrontOfItsColumn()
        {
            GameSession s = Small();
            var undo = new SessionUndo();
            Assert.That(undo.BlockerFor(s), Is.EqualTo(UndoBlock.NothingToUndo));
            string before = Fingerprint(s);
            Crate front = s.Game.State.Front(0);
            Assert.That(undo.Tap(s, 0), Is.EqualTo(0));
            Assert.That(s.Scheduler.IsFlying(0), Is.True);
            Assert.That(undo.BlockerFor(s), Is.EqualTo(UndoBlock.None));

            GameSession back = undo.Undo(s);
            Assert.That(back, Is.Not.Null);
            Assert.That(Fingerprint(back), Is.EqualTo(before));
            Assert.That(back.Game.State.Front(0).Id, Is.EqualTo(front.Id));
            Assert.That((back.Game.State.SlotAt(0), back.Scheduler.FlightCount), Is.EqualTo(((Crate)null, 0)));
            Assert.That(undo.UndoneCount, Is.EqualTo(1));
            // The game left behind is not touched (the caller drops it).
            Assert.That(s.Game.State.SlotAt(0), Is.Not.Null);
        }

        [Test]
        public void UndoWithTrucksOutAndCubesClaimedOrCollectedLosesNothingAndCollectsNothingTwice()
        {
            GameSession s = Small();
            var undo = new SessionUndo();
            undo.Tap(s, 0); // red: its cubes are reachable
            AdvanceUntil(s, () => s.Game.Board.Pending > 0, "a cube claimed");
            string before = Fingerprint(s);
            int remaining = s.Game.Board.Remaining;
            Assert.That(undo.Tap(s, 1), Is.GreaterThanOrEqualTo(0));
            // On until cubes are both claimed and picked up after that tap.
            AdvanceUntil(s, () => s.Game.Board.Remaining < remaining - 1 && s.Game.Board.Pending > 0, "cubes picked up since");
            AssertConsistent(s, "before undo");

            GameSession back = undo.Undo(s);
            Assert.That(Fingerprint(back), Is.EqualTo(before), "the cubes picked up since are back, the claims as they were");
            Assert.That(back.Game.Board.Remaining, Is.EqualTo(remaining));
            AssertConsistent(back, "after undo");

            // Played to the end: every cube is collected exactly once.
            var collected = new List<int>();
            back.CubeCollected += t => collected.Add(t.Cell);
            Assert.That(CarefulPlayer.Play(back, Frame), Is.EqualTo(GameStatus.Won));
            Assert.That(collected.Count, Is.EqualTo(remaining), "one pickup per cube left");
            Assert.That(collected.Distinct().Count(), Is.EqualTo(collected.Count), "no cube twice");
            Assert.That(back.Game.Board.Remaining, Is.Zero);
        }

        [Test]
        public void UndoAndReplayingTheSameInputGivesTheSameGame()
        {
            // At 3x, with taps all through: undo one, tap it again on the same step, play on; it is the game played without undo.
            LevelDefinition level = TestLevels.Content.GetAt(1);
            GameSession plain = GameSession.For(level), played = GameSession.For(level);
            plain.SetSpeed(3);
            played.SetSpeed(3);
            var undo = new SessionUndo();
            List<(int frame, int col)> script = Script(plain, 11, 4000);
            (int frame, int col) redo = script.First(x => x.frame > 600);
            int at = script.IndexOf(redo);
            PlayScript(plain, (s, c) => s.Tap(c), script, 0, redo.frame, null);
            PlayScript(played, (s, c) => undo.Tap(s, c), script, 0, redo.frame, null);
            Assert.That(Fingerprint(played), Is.EqualTo(Fingerprint(plain)));

            // The tap, some frames, then undo: back to just before the tap.
            string before = Fingerprint(played);
            int slot = undo.Tap(played, redo.col);
            Assume.That(slot, Is.GreaterThanOrEqualTo(0), "the scripted tap goes through");
            for (int f = 0; f < 45; f++) played.Advance(Frame);
            played = undo.Undo(played);
            Assert.That(Fingerprint(played), Is.EqualTo(before));
            Assert.That(played.Speed, Is.EqualTo(3));

            // The same input from there: the same game as the one never undone.
            var lp = new StringBuilder();
            var lu = new StringBuilder();
            PlayScript(plain, (s, c) => s.Tap(c), script, redo.frame, 4000 - redo.frame, lp);
            PlayScript(played, (s, c) => undo.Tap(s, c), script, redo.frame, 4000 - redo.frame, lu);
            Assert.That(lu.ToString(), Is.EqualTo(lp.ToString()));
            Assert.That(Fingerprint(played), Is.EqualTo(Fingerprint(plain)));
            AssertConsistent(played, "replayed");
            Assert.That(at, Is.GreaterThanOrEqualTo(0));
        }

        [Test]
        public void TheSpeedIsPartOfTheMove()
        {
            GameSession s = Small();
            s.SetSpeed(3);
            var undo = new SessionUndo();
            undo.Tap(s, 0);
            s.SetSpeed(1);
            s.Advance(Frame);
            GameSession back = undo.Undo(s);
            Assert.That(back.Speed, Is.EqualTo(3), "the session as it was, the speed with it");
            // A restored session plays at its speed: a frame is three frames of simulation.
            double sim = back.SimTime;
            back.Advance(Frame);
            Assert.That(back.SimTime - sim, Is.EqualTo(3 * Frame).Within(1e-12));
        }

        [Test]
        public void TwoQuickTapsUndoOnlyTheSecondAndOnlyOnce()
        {
            GameSession s = Small();
            var undo = new SessionUndo();
            undo.Tap(s, 0);
            string afterFirst = Fingerprint(s);
            undo.Tap(s, 1); // the same frame
            Assert.That(s.Scheduler.FlightCount, Is.EqualTo(2));

            GameSession back = undo.Undo(s);
            Assert.That(Fingerprint(back), Is.EqualTo(afterFirst), "the first crate is still flying");
            Assert.That(back.Scheduler.IsFlying(0), Is.True);
            Assert.That(undo.BlockerFor(back), Is.EqualTo(UndoBlock.AlreadyUndone));
            Assert.That(undo.Undo(back), Is.Null, "one move back, not two");
            // A new tap in the restored game can be undone again.
            Assert.That(undo.Tap(back, 1), Is.GreaterThanOrEqualTo(0));
            Assert.That(undo.BlockerFor(back), Is.EqualTo(UndoBlock.None));
        }

        [Test]
        public void ARefusedTapKeepsTheMoveBeforeIt()
        {
            GameSession s = Small();
            var undo = new SessionUndo();
            string before = Fingerprint(s);
            undo.Tap(s, 0);
            undo.Tap(s, 1);
            undo.Tap(s, 2);
            string afterThree = Fingerprint(s);
            Assert.That(s.Game.State.HasFreeSlot(), Is.False);
            Assert.That(undo.Tap(s, 0), Is.EqualTo(-1), "every slot full");
            Assert.That(undo.Tap(s, 99), Is.EqualTo(-1), "no such column");
            Assert.That(Fingerprint(s), Is.EqualTo(afterThree));
            GameSession back = undo.Undo(s);
            Assert.That(back.Game.State.SlotAt(2), Is.Null, "the third tap is undone");
            Assert.That(Fingerprint(back), Is.Not.EqualTo(before));
        }

        [Test]
        public void ARestartOrAnotherLevelHasNothingToUndo()
        {
            GameSession s = Small();
            var undo = new SessionUndo();
            undo.Tap(s, 0);
            GameSession restarted = Small();
            Assert.That(undo.BlockerFor(restarted), Is.EqualTo(UndoBlock.NothingToUndo));
            Assert.That(undo.Undo(restarted), Is.Null);
            undo.Clear();
            Assert.That(undo.BlockerFor(s), Is.EqualTo(UndoBlock.NothingToUndo), "cleared");
            Assert.That(undo.BlockerFor(null), Is.EqualTo(UndoBlock.NotPlaying));
        }

        [Test]
        public void AStuckGameCanGoBackAMoveAndAWonOneCannot()
        {
            GameSession s = OneSlot();
            var undo = new SessionUndo();
            undo.Tap(s, 0); // blue first: under nothing it can reach
            Assert.That(s.Game.Status, Is.EqualTo(GameStatus.Stuck));
            GameSession back = undo.Undo(s);
            Assert.That(back.Game.Status, Is.EqualTo(GameStatus.Playing));
            Assert.That(back.Game.State.Front(0).Color, Is.EqualTo(1), "the blue crate is back");
            undo.Tap(back, 1);
            undo.Tap(back, 0);
            Assert.That(CarefulPlayer.Play(back, Frame), Is.EqualTo(GameStatus.Won));
            Assert.That(undo.BlockerFor(back), Is.EqualTo(UndoBlock.Won));
            Assert.That(undo.Undo(back), Is.Null);
        }

        [Test]
        public void PlusOneSlotAfterAMoveCannotBeUndoneOrGivenBack()
        {
            GameSession s = OneSlot();
            var undo = new SessionUndo();
            undo.Tap(s, 0);
            Assert.That(s.AddSlot(), Is.True);
            Assert.That(undo.BlockerFor(s), Is.EqualTo(UndoBlock.SlotAddedSince));
            Assert.That(undo.Undo(s), Is.Null);
            Assert.That((s.SlotBoostUsed, s.CanAddSlot), Is.EqualTo((true, false)), "the booster stays spent");
            // A move after it can be undone, and the booster stays spent in the game it gives back.
            undo.Tap(s, 1);
            GameSession back = undo.Undo(s);
            Assert.That((back.SlotBoostUsed, back.CanAddSlot, back.Game.State.SlotCount), Is.EqualTo((true, false, 2)));
        }

        [Test]
        public void TheGameLeftBehindTellsNoOneAnything()
        {
            GameSession s = Small();
            var undo = new SessionUndo();
            int sent = 0, collected = 0;
            s.TruckSent += _ => sent++;
            s.CubeCollected += _ => collected++;
            undo.Tap(s, 0);
            GameSession back = undo.Undo(s);
            int sentBefore = sent, collectedBefore = collected;
            Assert.That(CarefulPlayer.Play(back, Frame), Is.EqualTo(GameStatus.Won));
            Assert.That((sent, collected), Is.EqualTo((sentBefore, collectedBefore)), "the restored game's events go to its own listeners");
        }

        [Test]
        public void UndoingAllThroughAGameKeepsItsBooksAndCanStillWin([Range(0, 3)] int index)
        {
            LevelDefinition level = TestLevels.Content.GetAt(index);
            GameSession s = GameSession.For(level);
            s.SetSpeed(1 + index % 3);
            var undo = new SessionUndo();
            var rng = new Random(index);
            int undos = 0;
            for (int f = 0; f < 400_000; f++)
            {
                if (s.Game.Status == GameStatus.Won && s.TrucksOut == 0) break;
                if (s.Game.Status == GameStatus.Stuck || (undos < 25 && undo.CanUndo(s) && rng.NextDouble() < 0.01))
                {
                    if (!undo.CanUndo(s)) break;
                    s = undo.Undo(s);
                    undos++;
                    AssertConsistent(s, $"undo {undos}");
                }
                CarefulPlayer.Act(s, c => undo.Tap(s, c));
                s.Advance(Frame);
            }
            Assert.That(undos, Is.GreaterThan(0));
            Assert.That(s.Game.Status, Is.EqualTo(GameStatus.Won), $"{level.LevelId} after {undos} undos");
            Assert.That(s.Game.Board.Remaining, Is.Zero);
        }

        [Test]
        public void TheClockRemainderComesBackWithTheCheckpoint()
        {
            var clock = new FixedStepClock();
            Assert.That(clock.Advance(0.025), Is.EqualTo(1));
            double left = clock.Remainder;
            Assert.That(left, Is.EqualTo(0.025 - 1.0 / 60).Within(1e-12));
            GameSession s = Small();
            var undo = new SessionUndo();
            undo.Tap(s, 0, left);
            Assert.That(undo.Checkpoint.ClockRemainder, Is.EqualTo(left));
            clock.Remainder = 99;
            Assert.That(clock.Remainder, Is.EqualTo(clock.Step), "never more than a step");
            clock.Remainder = -1;
            Assert.That(clock.Remainder, Is.Zero);
        }

        [Test]
        public void UndoIsABoosterAndHasTexts()
        {
            BoosterPolicy free = BoosterPolicy.Free();
            Assert.That((free.LimitOf(BoosterKind.Undo), free.CanUse(BoosterKind.Undo)), Is.EqualTo((BoosterPolicy.Unlimited, true)));
            BoosterPolicy one = BoosterPolicy.Free().SetLimit(BoosterKind.Undo, 1);
            Assert.That(one.Spend(BoosterKind.Undo), Is.True);
            Assert.That((one.CanUse(BoosterKind.Undo), one.CanUse(BoosterKind.Hint)), Is.EqualTo((false, true)), "kept apart from hints");
            foreach (UndoBlock b in Enum.GetValues(typeof(UndoBlock)))
                Assert.That(UndoTexts.Get(UndoTexts.KeyOf(b)), Does.Not.StartWith("undo."), b.ToString());
            // Nine of Task 33, the Wild Truck's reason of Task 34 (undo.block.wild_truck) and the Shuffle's of Task 35
            // (undo.block.shuffle), and the challenge's two of Task 49 (undo.block.not_in_challenge, undo.block.no_budget).
            Assert.That(UndoTexts.Keys.Count(), Is.EqualTo(14));
            Assert.That(UndoTexts.Get(UndoTexts.Button), Is.EqualTo("Undo"));
        }
    }
}
