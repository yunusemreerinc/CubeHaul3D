using System;
using System.Collections.Generic;
using System.Linq;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Boosters;
using CubeHaul.Gameplay.Hints;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Tutorial;
using CubeHaul.Levels;
using CubeHaul.Levels.Generation;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Task 32 (docs/HINTS.md): the hint looks at the game as it is now, on a copy. Each case the task names: no free
    /// slot, no color reachable, trucks out (pending pickups), several good crates, stuck and won, the game moving on
    /// during a search. Every crate a hint points at can be tapped; a hint changes nothing in the game, its trucks or
    /// their order. The booster contract and the texts.
    /// </summary>
    public class HintTests
    {
        const double Frame = 1.0 / 60;

        /// <summary>The tutorial's 4x4 board (Task 31): red reachable first, then blue, then yellow; three slots.</summary>
        static GameSession Small() => GameSession.For(TutorialScript.Default.Level);

        /// <summary>1 x 2, trucks from the bottom only, one slot: a blue cube on a red one; the blue crate first.</summary>
        static GameSession OneSlot() => GameSession.For(Read(@"{
  ""schemaVersion"": 1, ""levelId"": ""hint-one-slot"", ""themeId"": ""default"", ""name"": ""One slot"",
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

        /// <summary>Everything a hint must not change, as text.</summary>
        static string Fingerprint(GameSession s)
        {
            GameEngine g = s.Game;
            var cells = new int[g.Board.CellCount];
            g.Board.CopyCells(cells);
            var claimed = Enumerable.Range(0, g.Board.CellCount).Where(g.Board.IsClaimed);
            var slots = Enumerable.Range(0, g.State.SlotCount).Select(k => g.State.SlotAt(k) is Crate c ? $"{c.Id}x{c.Count}" : "-");
            var columns = Enumerable.Range(0, g.State.ColumnCount).Select(c => $"{g.State.ColumnLength(c)}:{g.State.Front(c)?.Id}");
            return $"{g.Status}|{string.Join(",", cells)}|{string.Join(",", claimed)}|{string.Join(",", slots)}|{string.Join(",", columns)}|" +
                   $"{s.TrucksOut}|{s.Scheduler.FlightCount}|{s.Frames}|{s.SimTime:R}|{s.SlotBoostUsed}";
        }

        static void AssertValidTap(GameSession s, HintResult r, string where)
        {
            Assert.That(r.Kind, Is.EqualTo(HintKind.Tap), where);
            Assert.That(s.Game.State.CanTap(r.Column), Is.True, $"{where}: column {r.Column} can be tapped");
            Crate front = s.Game.State.Front(r.Column);
            Assert.That((front.Id, front.Color, front.Count), Is.EqualTo((r.CrateId, r.Color, r.Count)), where);
        }

        // ---- The copy ----

        [Test]
        public void ACopyOfTheGameIsIndependentOfIt()
        {
            GameSession s = Small();
            s.Tap(0);
            AdvanceUntil(s, () => s.Game.Board.Pending > 0, "a truck is out");
            string before = Fingerprint(s);
            GameEngine copy = s.Game.Copy();
            Assert.That(HintSearch.KeyOf(copy), Is.EqualTo(HintSearch.KeyOf(s.Game)), "the same state");
            for (int i = 0; i < copy.Board.CellCount; i++)
            {
                Assert.That((copy.Board.Cell(i), copy.Board.IsClaimed(i), copy.Board.IsReachable(i), copy.Board.IsOpen(i)),
                    Is.EqualTo((s.Game.Board.Cell(i), s.Game.Board.IsClaimed(i), s.Game.Board.IsReachable(i), s.Game.Board.IsOpen(i))), $"cell {i}");
                Assert.That(copy.Board.DepthAt(i), Is.EqualTo(s.Game.Board.DepthAt(i)));
            }
            for (int c = 0; c < copy.Board.ColorCount; c++)
                Assert.That((copy.Board.ReachableCount(c), copy.Board.RemainingOf(c), copy.Board.OpensUp(c)),
                    Is.EqualTo((s.Game.Board.ReachableCount(c), s.Game.Board.RemainingOf(c), s.Game.Board.OpensUp(c))));

            // Playing the copy to the end changes nothing in the game…
            for (int i = 0; i < copy.Board.CellCount; i++) if (copy.Board.IsClaimed(i)) copy.Collect(i);
            Assert.That(GreedyEnd(copy), Is.EqualTo(GameStatus.Won));
            Assert.That(Fingerprint(s), Is.EqualTo(before));
            // …and playing the game changes nothing in a copy.
            GameEngine second = s.Game.Copy();
            long key = HintSearch.KeyOf(second);
            Assert.That(CarefulPlayer.Play(s, Frame), Is.EqualTo(GameStatus.Won));
            Assert.That(HintSearch.KeyOf(second), Is.EqualTo(key));
        }

        static GameStatus GreedyEnd(GameEngine g) => GreedySolver.Solve(g).Solved ? GameStatus.Won : g.Status;

        // ---- The cases ----

        [Test]
        public void NoFreeSlotMeansWait()
        {
            GameSession s = Small();
            Assert.That(new[] { s.Tap(0), s.Tap(1), s.Tap(2) }, Is.All.GreaterThanOrEqualTo(0), "three crates fill three slots");
            Assert.That(s.Game.State.HasFreeSlot(), Is.False);
            HintResult r = HintSearch.For(s);
            Assert.That((r.Kind, r.Reason, r.Column, r.Confidence), Is.EqualTo((HintKind.Wait, HintReason.SlotsFull, -1, HintConfidence.None)));
            Assert.That(r.TextKey, Is.EqualTo(HintTexts.SlotsFull));
        }

        [Test]
        public void NoColorReachableWhileTrucksWorkMeansWait()
        {
            // Red docked; every front crate (yellow, blue, blue) is out of reach and nothing is out yet to open it.
            GameSession s = Small();
            s.Tap(0);
            Assert.That(Enumerable.Range(0, 3).All(c => s.Game.Board.ReachableCount(s.Game.State.Front(c).Color) == 0), Is.True);
            HintResult r = HintSearch.For(s);
            Assert.That((r.Kind, r.Reason), Is.EqualTo((HintKind.Wait, HintReason.TrucksWorking)));
        }

        [Test]
        public void AColorThatCanBeReachedComesBeforeOneThatWouldWait()
        {
            // 1 x 3, trucks from the bottom: red, blue, red from the top. The blue crate would wait for the red cube.
            GameSession s = GameSession.For(Read(@"{
  ""schemaVersion"": 1, ""levelId"": ""hint-order"", ""themeId"": ""default"", ""name"": ""Order"",
  ""picture"": { ""width"": 1, ""height"": 3, ""palette"": [""#e8424f"", ""#3fb6f2""], ""cells"": [0, 1, 0] },
  ""edges"": ""bottom"", ""slotCount"": 2,
  ""tray"": { ""columns"": [ [ { ""id"": 0, ""color"": 1, ""count"": 1 } ], [ { ""id"": 1, ""color"": 0, ""count"": 2 } ] ] }
}"));
            HintResult r = HintSearch.For(s);
            AssertValidTap(s, r, "start");
            Assert.That((r.Column, r.Confidence), Is.EqualTo((1, HintConfidence.WinFound)), r.ToString());
        }

        [Test]
        public void NothingReachableAndNothingMovingPointsAtTheOnlyCrateAsRisky()
        {
            // One slot, one column: blue (behind red) before red. Tapping blue blocks the slot: no way to win.
            GameSession s = GameSession.For(Read(@"{
  ""schemaVersion"": 1, ""levelId"": ""hint-forced"", ""themeId"": ""default"", ""name"": ""Forced"",
  ""picture"": { ""width"": 1, ""height"": 2, ""palette"": [""#e8424f"", ""#3fb6f2""], ""cells"": [1, 0] },
  ""edges"": ""bottom"", ""slotCount"": 1,
  ""tray"": { ""columns"": [ [ { ""id"": 0, ""color"": 1, ""count"": 1 }, { ""id"": 1, ""color"": 0, ""count"": 1 } ] ] }
}"));
            HintResult r = HintSearch.For(s);
            AssertValidTap(s, r, "forced");
            Assert.That((r.Reason, r.Confidence, r.Explored), Is.EqualTo((HintReason.NothingReachable, HintConfidence.Risky, 1)));
            Assert.That(r.TextKey, Is.EqualTo(HintTexts.NothingReachable), "it says it may block a slot");
        }

        [Test]
        public void TrucksOutOpeningAColorMakeItsCrateTheHint()
        {
            GameSession s = Small();
            s.Tap(0);
            // A red truck is out for the middle: when it picks up, blue opens.
            AdvanceUntil(s, () => s.Game.Board.Pending > 0, "a red truck is out");
            Assert.That(s.Game.Board.ReachableCount(TutorialScript.Blue), Is.Zero);
            Assert.That(s.Game.Board.OpensUp(TutorialScript.Blue), Is.True);
            HintResult r = HintSearch.For(s);
            AssertValidTap(s, r, "pending pickup");
            Assert.That(r.Color, Is.EqualTo(TutorialScript.Blue));
            Assert.That(r.Confidence, Is.EqualTo(HintConfidence.WinFound), "the copy picks up the red cube and plays on");
        }

        [Test]
        public void SeveralGoodCratesGiveOneOfThemTheSameWayEveryTime()
        {
            GameSession s = Small();
            s.Tap(0);
            AdvanceUntil(s, () => s.Game.Board.ReachableCount(TutorialScript.Blue) > 0, "blue opens");
            // Columns 1 and 2 both show a blue crate that can start.
            HintResult a = HintSearch.For(s), b = HintSearch.For(s);
            AssertValidTap(s, a, "two blue crates");
            Assert.That(a.Column, Is.EqualTo(1).Or.EqualTo(2));
            Assert.That((a.Color, a.Candidates), Is.EqualTo((TutorialScript.Blue, 3)), "three crates could be tapped; a blue one is the hint");
            Assert.That(a.Explored, Is.EqualTo(1), "the best ranked one already leads to a clear board");
            Assert.That(b.ToString(), Is.EqualTo(a.ToString()), "deterministic");
        }

        [Test]
        public void StuckSaysNoMoveAndWhetherPlusOneSlotHelps()
        {
            GameSession s = OneSlot();
            Assert.That(s.Tap(0), Is.EqualTo(0), "the blue crate docks; blue is behind red");
            Assert.That(s.Game.Status, Is.EqualTo(GameStatus.Stuck));
            HintResult r = HintSearch.For(s);
            Assert.That((r.Kind, r.Reason, r.CanAddSlot, r.TextKey), Is.EqualTo((HintKind.NoMove, HintReason.Stuck, true, HintTexts.StuckAddSlot)));
            Assert.That(s.AddSlot(), Is.True);
            HintResult after = HintSearch.For(s);
            AssertValidTap(s, after, "un-stuck");
            Assert.That(after.Column, Is.EqualTo(1));

            // Stuck again with +1 Slot spent: no move, and no +1 Slot to suggest.
            GameSession t = GameSession.For(Read(@"{
  ""schemaVersion"": 1, ""levelId"": ""hint-stuck-twice"", ""themeId"": ""default"", ""name"": ""Stuck twice"",
  ""picture"": { ""width"": 1, ""height"": 3, ""palette"": [""#e8424f"", ""#3fb6f2""], ""cells"": [1, 1, 0] },
  ""edges"": ""bottom"", ""slotCount"": 1,
  ""tray"": { ""columns"": [ [ { ""id"": 0, ""color"": 1, ""count"": 1 }, { ""id"": 1, ""color"": 1, ""count"": 1 } ], [ { ""id"": 2, ""color"": 0, ""count"": 1 } ] ] }
}"));
            t.Tap(0);
            Assert.That(t.AddSlot(), Is.True);
            t.Tap(0);
            Assert.That(t.Game.Status, Is.EqualTo(GameStatus.Stuck));
            HintResult again = HintSearch.For(t);
            Assert.That((again.Kind, again.CanAddSlot, again.TextKey), Is.EqualTo((HintKind.NoMove, false, HintTexts.Stuck)));
        }

        [Test]
        public void AWonGameIsOverAndAnEmptyTrayWaits()
        {
            GameSession s = Small();
            Assert.That(CarefulPlayer.Play(s, Frame), Is.EqualTo(GameStatus.Won));
            HintResult r = HintSearch.For(s);
            Assert.That((r.Kind, r.Reason, r.TextKey), Is.EqualTo((HintKind.Over, HintReason.Won, HintTexts.Won)));

            // The tray empty, a slot free, the trucks still at work.
            GameSession t = Small();
            bool seen = false;
            for (int f = 0; f < 20_000 && !t.IsOver && !seen; f++)
            {
                CarefulPlayer.Act(t);
                t.Advance(Frame);
                if (t.Game.Status != GameStatus.Playing || t.Game.State.TrayCount() > 0 || !t.Game.State.HasFreeSlot()) continue;
                HintResult w = HintSearch.For(t);
                Assert.That((w.Kind, w.Reason), Is.EqualTo((HintKind.Wait, HintReason.TrayEmpty)));
                seen = true;
            }
            Assert.That(seen, Is.True);
        }

        [Test]
        public void ASearchIsForTheStateItBeganOn()
        {
            GameSession s = Small();
            var search = new HintSearch(s, maxCandidates: 3);
            Assert.That(search.IsStale, Is.False);
            s.Tap(0); // the game moves on before the search is done
            Assert.That(search.IsStale, Is.True, "its result no longer applies");
            HintResult old = search.RunToEnd();
            Assert.That(old.StateKey, Is.Not.EqualTo(HintSearch.KeyOf(s.Game)));

            // Each kind of change makes it stale: a truck sent, a cube collected, a slot added.
            var a = new HintSearch(s);
            AdvanceUntil(s, () => s.Game.Board.Pending > 0, "a truck is sent");
            Assert.That(a.IsStale, Is.True, "truck sent");
            var b = new HintSearch(s);
            int left = s.Game.Board.Remaining;
            AdvanceUntil(s, () => s.Game.Board.Remaining < left, "a cube is collected");
            Assert.That(b.IsStale, Is.True, "cube collected");
            var c = new HintSearch(s);
            s.AddSlot();
            Assert.That(c.IsStale, Is.True, "slot added");
            // Nothing moving: not stale.
            GameSession idle = Small();
            var d = new HintSearch(idle);
            idle.Advance(Frame);
            Assert.That(d.IsStale, Is.False);
        }

        [Test]
        public void ASearchIsSpreadOverCallsOneCopyAtATime()
        {
            GameSession s = Small();
            s.Tap(0);
            AdvanceUntil(s, () => s.Game.Board.ReachableCount(TutorialScript.Blue) > 0, "blue opens");
            var search = new HintSearch(s);
            Assert.That((search.IsDone, search.Explored), Is.EqualTo((false, 0)));
            search.Advance();
            Assert.That(search.Explored, Is.EqualTo(1));
            Assert.That(search.RunToEnd(), Is.Not.Null);
            Assert.That(search.Advance(), Is.True, "done stays done");
            Assert.Throws<ArgumentNullException>(() => new HintSearch(null));
        }

        [Test]
        public void HintsChangeNothingInTheGameItsTrucksOrTheirOrder()
        {
            // Two identical games played the same way; one asks for a hint every few frames.
            LevelDefinition level = TestLevels.Content.GetAt(0);
            GameSession plain = GameSession.For(level), hinted = GameSession.For(level);
            var trucksA = new List<string>();
            var trucksB = new List<string>();
            plain.TruckSent += t => trucksA.Add($"{plain.Frames}:{t.Slot}:{t.Cell}");
            hinted.TruckSent += t => trucksB.Add($"{hinted.Frames}:{t.Slot}:{t.Cell}");
            int hints = 0;
            for (int f = 0; f < 200_000 && !(plain.IsOver && hinted.IsOver); f++)
            {
                if (f % 15 == 0 && hinted.Game.Status == GameStatus.Playing)
                {
                    string before = Fingerprint(hinted);
                    HintResult r = HintSearch.For(hinted);
                    hints++;
                    Assert.That(Fingerprint(hinted), Is.EqualTo(before), $"frame {f}");
                    if (r.Kind == HintKind.Tap) AssertValidTap(hinted, r, $"frame {f}");
                }
                CarefulPlayer.Act(plain);
                CarefulPlayer.Act(hinted);
                plain.Advance(Frame);
                hinted.Advance(Frame);
                Assert.That(Fingerprint(hinted), Is.EqualTo(Fingerprint(plain)), $"frame {f}");
            }
            Assert.That(hints, Is.GreaterThan(10));
            Assert.That(trucksB, Is.EqualTo(trucksA));
            Assert.That(hinted.Game.Status, Is.EqualTo(GameStatus.Won));
        }

        [Test]
        public void EveryCrateAHintShowsCanBeTappedAndFollowingThemWins([Range(0, 5)] int index)
        {
            // A player who taps only what the hint says, whenever a hint says tap.
            LevelDefinition level = TestLevels.Content.GetAt(index);
            GameSession s = GameSession.For(level);
            int taps = 0;
            for (int f = 0; f < 200_000 && !s.IsOver; f++)
            {
                if (s.Game.Status == GameStatus.Playing && s.Game.State.HasFreeSlot() && f % 4 == 0)
                {
                    HintResult r = HintSearch.For(s);
                    if (r.Kind == HintKind.Tap)
                    {
                        AssertValidTap(s, r, $"{level.LevelId} frame {f}");
                        Assert.That(s.Tap(r.Column), Is.GreaterThanOrEqualTo(0));
                        taps++;
                    }
                }
                s.Advance(Frame);
            }
            Assert.That(taps, Is.GreaterThan(0));
            Assert.That(s.Game.Status, Is.EqualTo(GameStatus.Won), level.LevelId);
        }

        // ---- The booster contract ----

        [Test]
        public void TheBoosterPolicyIsFreeByDefaultAndCountsUsesPerLevel()
        {
            BoosterPolicy free = BoosterPolicy.Free();
            for (int k = 0; k < 50; k++) Assert.That(free.Spend(BoosterKind.Hint), Is.True);
            Assert.That((free.UsesLeft(BoosterKind.Hint), free.UsedOf(BoosterKind.Hint)), Is.EqualTo((BoosterPolicy.Unlimited, 50)));

            BoosterPolicy two = BoosterPolicy.Free().SetLimit(BoosterKind.Hint, 2);
            Assert.That(two.CanUse(BoosterKind.Hint), Is.True);
            Assert.That(new[] { two.Spend(BoosterKind.Hint), two.Spend(BoosterKind.Hint), two.Spend(BoosterKind.Hint) }, Is.EqualTo(new[] { true, true, false }));
            Assert.That((two.CanUse(BoosterKind.Hint), two.UsesLeft(BoosterKind.Hint), two.UsedOf(BoosterKind.Hint)), Is.EqualTo((false, 0, 2)));
            two.NewLevel();
            Assert.That(two.UsesLeft(BoosterKind.Hint), Is.EqualTo(2));
            Assert.That(BoosterPolicy.Free().SetLimit(BoosterKind.Hint, 0).CanUse(BoosterKind.Hint), Is.False);
            Assert.Throws<ArgumentOutOfRangeException>(() => BoosterPolicy.Free().SetLimit(BoosterKind.Hint, -2));
        }

        // ---- Texts ----

        [Test]
        public void EveryHintHasATextByKey()
        {
            var keys = new HashSet<string>(HintTexts.Keys);
            foreach (string key in keys)
            {
                StringAssert.StartsWith("hint.", key);
                Assert.That(HintTexts.Get(key), Is.Not.Empty.And.Not.EqualTo(key));
            }
            foreach (HintReason reason in Enum.GetValues(typeof(HintReason)))
                Assert.That(keys, Has.Member(KeyFor(reason)), reason.ToString());
            Assert.That(keys, Has.Member(HintTexts.StuckAddSlot));
            Assert.That(HintTexts.Get("hint.missing"), Is.EqualTo("hint.missing"));
        }

        static string KeyFor(HintReason reason)
        {
            switch (reason)
            {
                case HintReason.WinFound: return HintTexts.WinFound;
                case HintReason.AllReachable: return HintTexts.AllReachable;
                case HintReason.SomeReachable: return HintTexts.SomeReachable;
                case HintReason.OpensSoon: return HintTexts.OpensSoon;
                case HintReason.NothingReachable: return HintTexts.NothingReachable;
                case HintReason.SlotsFull: return HintTexts.SlotsFull;
                case HintReason.TrucksWorking: return HintTexts.TrucksWorking;
                case HintReason.TrayEmpty: return HintTexts.TrayEmpty;
                case HintReason.Stuck: return HintTexts.Stuck;
                default: return HintTexts.Won;
            }
        }
    }
}
