using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CubeHaul.Domain;
using CubeHaul.Gameplay;
using CubeHaul.Gameplay.Boosters;
using CubeHaul.Gameplay.Hints;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Shuffle;
using CubeHaul.Gameplay.Trucks;
using CubeHaul.Gameplay.Undo;
using CubeHaul.Levels;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Task 35 acceptance (docs/SHUFFLE.md), engine-free: a Shuffle moves only the crates still in the tray (each column
    /// keeps its length; ids, colors and trucks are kept, so the cubes to haul are the same); the slots, the crates flying,
    /// the trucks out and the board are untouched, and the trucks out go on exactly as without it; the order comes from
    /// the session's seed and shuffle count by Fisher-Yates, so the same state and seed give the same order, and a
    /// preview draws nothing; empty, single, all-alike, stuck, won, no-good and stale cases are refused and change nothing;
    /// a Shuffle after a move keeps that move from being undone.
    /// </summary>
    public class ShuffleTests
    {
        const double Frame = 1.0 / 60;

        static LevelDefinition Read(string json)
        {
            LevelReadResult r = LevelDefinitionReader.Read(json);
            Assert.That(r.Ok, Is.True, string.Join("; ", r.Errors));
            return r.Level;
        }

        static LevelDefinition Level(string cells, int width, int height, string palette, string edges, int slots, string tray) => Read($@"{{
  ""schemaVersion"": 1, ""levelId"": ""shuffle-test"", ""themeId"": ""default"", ""name"": ""Shuffle test"",
  ""picture"": {{ ""width"": {width}, ""height"": {height}, ""palette"": [{palette}], ""cells"": [{cells}] }},
  ""edges"": ""{edges}"", ""slotCount"": {slots},
  ""tray"": {{ ""columns"": [ {tray} ] }}
}}");

        const string Three = @"""#e8424f"", ""#3fb6f2"", ""#5cc25a""";

        static string Crate(int id, int color, int count = 1) => $@"{{ ""id"": {id}, ""color"": {color}, ""count"": {count} }}";

        /// <summary>One red cube, open at the bottom; two slots; one crate.</summary>
        static GameSession OneCrate() => GameSession.For(Level("0", 1, 1, Three, "bottom", 2, $"[ {Crate(0, 0)} ]"));

        /// <summary>Three red cubes in a row, open at the bottom; two slots; three red x1 crates in two columns.</summary>
        static GameSession AllRed() => GameSession.For(Level("0, 0, 0", 3, 1, Three, "bottom", 2,
            $"[ {Crate(0, 0)} ], [ {Crate(1, 0)}, {Crate(2, 0)} ]"));

        /// <summary>
        /// A column 1 x 3, open at the bottom only: green on top, blue, red at the bottom; two slots; tray [red] [blue] [green].
        /// After red is tapped (and before it sends a truck) neither blue nor green can be reached, and nothing is out.
        /// </summary>
        static GameSession Tower() => GameSession.For(Level("2, 1, 0", 1, 3, Three, "bottom", 2,
            $"[ {Crate(0, 0)} ], [ {Crate(1, 1)} ], [ {Crate(2, 2)} ]"));

        /// <summary>1 x 2, open at the bottom only, one slot: a blue cube on a red one. Blue tapped first is stuck at once.</summary>
        static GameSession BlueOnRed() => GameSession.For(Level("1, 0", 1, 2, Three, "bottom", 1, $"[ {Crate(0, 1)} ], [ {Crate(1, 0)} ]"));

        static LevelRepository repo;
        static LevelRepository Repo => repo ?? (repo = LevelRepository.LoadDirectory(ProjectPaths.Of("Assets/_CubeHaul/Levels/Content")).ThrowIfErrors());

        static GameSession Fresh(string levelId)
        {
            GameSession s = GameSession.For(Repo.Get(levelId));
            s.Seed = TrayShuffle.SeedFor(levelId);
            return s;
        }

        static void AdvanceUntil(GameSession s, Func<bool> done, string what, int maxFrames = 20_000)
        {
            for (int f = 0; f < maxFrames && !done(); f++) s.Advance(Frame);
            Assert.That(done(), Is.True, what);
        }

        /// <summary>Plays a few careful moves and frames, so that crates are docked and trucks are out.</summary>
        static void PlayABit(GameSession s, int frames)
        {
            for (int f = 0; f < frames && s.Game.Status == GameStatus.Playing; f++)
            {
                CarefulPlayer.Act(s);
                s.Advance(Frame);
            }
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

        /// <summary>The tray, place by place: "id:color x count" per crate, ";" after each column.</summary>
        static string Tray(GameState st)
        {
            var b = new StringBuilder();
            for (int c = 0; c < st.ColumnCount; c++)
            {
                for (int r = 0; r < st.ColumnLength(c); r++)
                {
                    Crate k = st.CrateAt(c, r);
                    b.Append(k.Id).Append(':').Append(k.Color).Append('x').Append(k.Count).Append(' ');
                }
                b.Append(';');
            }
            return b.ToString();
        }

        /// <summary>The tray's crates whatever their places, sorted.</summary>
        static List<string> TrayCrates(GameState st)
        {
            var all = new List<string>();
            for (int c = 0; c < st.ColumnCount; c++)
                for (int r = 0; r < st.ColumnLength(c); r++)
                {
                    Crate k = st.CrateAt(c, r);
                    all.Add($"{k.Id}:{k.Color}x{k.Count}");
                }
            all.Sort(StringComparer.Ordinal);
            return all;
        }

        static int[] Lengths(GameState st) => Enumerable.Range(0, st.ColumnCount).Select(st.ColumnLength).ToArray();

        /// <summary>Everything but the tray: board, claims, slots, cooldowns, flights, trucks, clocks.</summary>
        static string AllButTheTray(GameSession s)
        {
            GameEngine g = s.Game;
            var b = new StringBuilder();
            var cells = new int[g.Board.CellCount];
            g.Board.CopyCells(cells);
            b.Append(g.Status).Append('|').Append(string.Join(",", cells)).Append('|');
            b.Append(string.Join(",", Enumerable.Range(0, g.Board.CellCount).Where(g.Board.IsClaimed))).Append('|');
            for (int k = 0; k < g.State.SlotCount; k++)
                b.Append(g.State.SlotAt(k) is Crate c ? $"{c.Id}:{c.Color}x{c.Count}" : "-").Append(',');
            b.Append('|');
            for (int k = 0; k < SimConstants.MaxSlots; k++)
                b.Append(s.Scheduler.CooldownOf(k).ToString("R")).Append('/').Append(s.Scheduler.FlightOf(k).ToString("R")).Append(',');
            b.Append('|');
            foreach (TruckMotion t in Trucks(s))
                b.Append($"{t.Cell}:{t.Slot}:{t.Color}:{t.State}:{t.Step}:{t.X:R}:{t.Y:R}:{t.Angle:R}:{t.Wait:R}:{t.HasCargo};");
            b.Append('|').Append(s.Frames).Append('|').Append(g.Board.Remaining).Append('|').Append(g.Board.Pending);
            return b.ToString();
        }

        /// <summary>For every color, the trucks still to come = its cubes not yet claimed.</summary>
        static void AssertBooks(GameSession s, string where)
        {
            GameState st = s.Game.State;
            Board b = s.Game.Board;
            var trucks = new int[b.ColorCount];
            var cubes = new int[b.ColorCount];
            void Add(Crate crate) // every color of a mixed one (Task 45)
            {
                for (int color = 0; color < trucks.Length; color++) trucks[color] += crate.CountOf(color);
            }
            for (int k = 0; k < st.SlotCount; k++)
                if (st.SlotAt(k) is Crate c) Add(c);
            for (int col = 0; col < st.ColumnCount; col++)
                for (int r = 0; r < st.ColumnLength(col); r++) Add(st.CrateAt(col, r));
            for (int i = 0; i < b.CellCount; i++)
            {
                if (b.Cell(i) >= 0 && !b.IsClaimed(i)) cubes[b.Cell(i)]++;
                if (b.UnderOf(i) >= 0) cubes[b.UnderOf(i)]++; // the one below a stacked cube (Task 46)
            }
            Assert.That(trucks, Is.EqualTo(cubes), $"{where}: trucks to come = unclaimed cubes, per color");
        }

        /// <summary>A plan refused for <paramref name="why"/>, and the session not changed by it.</summary>
        static void AssertRefused(GameSession s, ShuffleBlock why, string where)
        {
            string tray = Tray(s.Game.State), rest = AllButTheTray(s);
            int done = s.ShufflesDone;
            ShufflePlan plan = s.Shuffle();
            Assert.That((plan.Ok, plan.Block, plan.Order.Count, plan.Confidence), Is.EqualTo((false, why, 0, ShuffleConfidence.None)), where);
            Assert.That((Tray(s.Game.State), AllButTheTray(s), s.ShufflesDone), Is.EqualTo((tray, rest, done)), $"{where}: nothing changed");
            Assert.That(ShuffleTexts.Get(plan.TextKey), Does.Not.StartWith("shuffle."), where);
        }

        // ---- The engine's part ----

        [Test]
        public void RearrangeTrayMovesCratesKeepingColumnLengthsAndRefusesABadOrder()
        {
            GameSession s = Tower();
            GameEngine g = s.Game;
            Assert.That(Tray(g.State), Is.EqualTo("0:0x1 ;1:1x1 ;2:2x1 ;"));
            Assert.That(g.RearrangeTray(new[] { 0, 1 }), Is.False, "too short");
            Assert.That(g.RearrangeTray(new[] { 0, 0, 1 }), Is.False, "a place twice");
            Assert.That(g.RearrangeTray(new[] { 0, 1, 3 }), Is.False, "no such place");
            Assert.That(Tray(g.State), Is.EqualTo("0:0x1 ;1:1x1 ;2:2x1 ;"), "refused: unchanged");
            Assert.That(g.RearrangeTray(new[] { 2, 0, 1 }), Is.True);
            Assert.That(Tray(g.State), Is.EqualTo("2:2x1 ;0:0x1 ;1:1x1 ;"));
            Assert.That(g.Status, Is.EqualTo(GameStatus.Playing));
        }

        [Test]
        public void PermutationIsFisherYatesFromSeedCountAndAttempt()
        {
            for (int n = 0; n <= 12; n++)
            {
                int[] p = TrayShuffle.Permutation(n, 7, 0, 0);
                Assert.That(p.OrderBy(x => x), Is.EqualTo(Enumerable.Range(0, n)), $"a permutation of {n}");
                Assert.That(TrayShuffle.Permutation(n, 7, 0, 0), Is.EqualTo(p), "the same numbers, the same order");
            }
            int[] a = TrayShuffle.Permutation(10, 7, 0, 0);
            Assert.That(TrayShuffle.Permutation(10, 8, 0, 0), Is.Not.EqualTo(a), "another seed");
            Assert.That(TrayShuffle.Permutation(10, 7, 1, 0), Is.Not.EqualTo(a), "another shuffle");
            Assert.That(TrayShuffle.Permutation(10, 7, 0, 1), Is.Not.EqualTo(a), "another attempt");
            Assert.That(TrayShuffle.SeedFor("fish"), Is.EqualTo(TrayShuffle.SeedFor("fish")));
            Assert.That(TrayShuffle.SeedFor("fish"), Is.Not.EqualTo(TrayShuffle.SeedFor("cat")));
        }

        // ---- Refusals ----

        [Test]
        public void ATrayWithNoneOrOneCrateCannotBeShuffled()
        {
            GameSession one = OneCrate();
            AssertRefused(one, ShuffleBlock.TooFewCrates, "one crate");
            Assert.That(one.Tap(0), Is.EqualTo(0));
            AssertRefused(one, ShuffleBlock.TooFewCrates, "no crate left");

            GameSession two = AllRed();
            Assert.That(two.Tap(1), Is.EqualTo(0));
            Assert.That(two.Tap(1), Is.EqualTo(1));
            Assert.That(two.Game.State.TrayCount(), Is.EqualTo(1));
            AssertRefused(two, ShuffleBlock.TooFewCrates, "one crate left of three");
        }

        [Test]
        public void CratesAllAlikeHaveNothingToChange()
        {
            GameSession s = AllRed();
            AssertRefused(s, ShuffleBlock.NothingToChange, "three red x1");
            for (int seed = 0; seed < 20; seed++)
            {
                s.Seed = seed;
                Assert.That(s.PlanShuffle().Block, Is.EqualTo(ShuffleBlock.NothingToChange), $"seed {seed}");
            }
        }

        [Test]
        public void NoOrderWithACrateThatCanStartIsRefused()
        {
            GameSession s = Tower();
            Assert.That(s.Tap(0), Is.EqualTo(0), "red flies to its slot; nothing is out yet");
            Assert.That((s.Game.Board.ReachableCount(1), s.Game.Board.ReachableCount(2), s.Game.Board.Pending), Is.EqualTo((0, 0, 0)));
            AssertRefused(s, ShuffleBlock.NoGoodOrder, "blue and green both behind red");
            ShufflePlan plan = s.PlanShuffle();
            Assert.That(plan.Tried, Is.EqualTo(TrayShuffle.DefaultCandidates));
            Assert.That(plan.Explored, Is.Zero, "no order was worth playing on");
        }

        [Test]
        public void AStuckGameIsRefusedAndTheReasonPointsAtPlusOneSlot()
        {
            GameSession s = BlueOnRed();
            Assert.That(s.Tap(0), Is.EqualTo(0));
            Assert.That(s.Game.Status, Is.EqualTo(GameStatus.Stuck));
            AssertRefused(s, ShuffleBlock.Stuck, "stuck");
            Assert.That(ShuffleTexts.KeyOf(s.PlanShuffle(), s.CanAddSlot), Is.EqualTo(ShuffleTexts.StuckAddSlot));
            Assert.That(ShuffleTexts.KeyOf(ShuffleBlock.Stuck, false), Is.EqualTo(ShuffleTexts.Stuck));
        }

        [Test]
        public void AWonGameIsRefused()
        {
            GameSession s = OneCrate();
            s.Tap(0);
            AdvanceUntil(s, () => s.Game.Status == GameStatus.Won, "the one cube is hauled");
            AssertRefused(s, ShuffleBlock.Won, "won");
        }

        [Test]
        public void AStalePlanCancelledByATapIsRefusedAndCostsNothing()
        {
            GameSession s = Fresh("fish");
            ShufflePlan plan = s.PlanShuffle();
            Assert.That(plan.Ok, Is.True, plan.ToString());
            int col = Enumerable.Range(0, s.Game.State.ColumnCount).First(s.Game.State.CanTap);
            Assert.That(s.Tap(col), Is.GreaterThanOrEqualTo(0));
            string tray = Tray(s.Game.State);
            Assert.That(s.ApplyShuffle(plan), Is.False, "made for the state before the tap");
            Assert.That((Tray(s.Game.State), s.ShufflesDone), Is.EqualTo((tray, 0)));
            Assert.That(s.ApplyShuffle(ShufflePlan.Refused(ShuffleBlock.Disabled)), Is.False);
            Assert.That(s.ApplyShuffle(null), Is.False);

            // A plan of another session (another seed) does not fit either.
            GameSession other = Fresh("fish");
            other.Seed++;
            Assert.That(other.ApplyShuffle(Fresh("fish").PlanShuffle()), Is.False);
            Assert.That(other.ShufflesDone, Is.Zero);
        }

        // ---- Determinism ----

        [Test]
        public void APreviewDrawsNothingAndTheShuffleDoesWhatItShowed()
        {
            GameSession s = Fresh("fish");
            PlayABit(s, 90);
            string tray = Tray(s.Game.State), rest = AllButTheTray(s);
            ShufflePlan a = s.PlanShuffle();
            ShufflePlan b = s.PlanShuffle();
            Assert.That(a.Ok, Is.True, a.ToString());
            // Collections apart from the tuple: Unity's NUnit 3.5 compares a tuple's members with Equals (by reference).
            Assert.That(b.Order, Is.EqualTo(a.Order), "looking twice: the same order");
            Assert.That((b.Attempt, b.Confidence, b.Counter), Is.EqualTo((a.Attempt, a.Confidence, 0)), "looking twice: the same");
            Assert.That((Tray(s.Game.State), AllButTheTray(s), s.ShufflesDone), Is.EqualTo((tray, rest, 0)), "looking changed nothing");

            GameSession twin = s.Copy();
            int raised = 0;
            s.TrayShuffled += p => raised++;
            Assert.That(s.ApplyShuffle(a), Is.True);
            Assert.That((s.ShufflesDone, raised), Is.EqualTo((1, 1)));
            Assert.That(twin.Shuffle().Order, Is.EqualTo(a.Order), "the same state and seed: the same order");
            Assert.That(Tray(twin.Game.State), Is.EqualTo(Tray(s.Game.State)));
            Assert.That(s.ApplyShuffle(a), Is.False, "a plan is used once");

            // The next shuffle draws new numbers (the count went up).
            ShufflePlan next = s.PlanShuffle();
            Assert.That(next.Counter, Is.EqualTo(1));
        }

        [Test]
        public void DifferentSeedsGiveDifferentOrders()
        {
            var orders = new HashSet<string>();
            for (int seed = 0; seed < 8; seed++)
            {
                GameSession s = Fresh("fish");
                s.Seed = seed;
                ShufflePlan p = s.Shuffle();
                Assert.That(p.Ok, Is.True, $"seed {seed}: {p}");
                orders.Add(Tray(s.Game.State));
            }
            Assert.That(orders.Count, Is.GreaterThan(1));
        }

        // ---- What a shuffle keeps ----

        [Test]
        public void TrucksOutAndPendingPickupsGoOnExactlyAsWithoutTheShuffle()
        {
            GameSession s = Fresh("fish");
            PlayABit(s, 150);
            Assert.That(s.Game.Board.Pending, Is.GreaterThan(0), "trucks on their way to claimed cubes");
            GameSession twin = s.Copy();
            List<string> crates = TrayCrates(s.Game.State);
            int[] lengths = Lengths(s.Game.State);
            int remaining = s.Game.Board.Remaining;

            ShufflePlan plan = s.Shuffle();
            Assert.That(plan.Ok, Is.True, plan.ToString());
            Assert.That(Tray(s.Game.State), Is.Not.EqualTo(Tray(twin.Game.State)));
            Assert.That(TrayCrates(s.Game.State), Is.EqualTo(crates), "the same crates (id, color, trucks)");
            Assert.That(Lengths(s.Game.State), Is.EqualTo(lengths), "the same column lengths");
            Assert.That(s.Game.State.ColumnCount, Is.EqualTo(twin.Game.State.ColumnCount), "the same columns");
            Assert.That(s.Game.Board.Remaining, Is.EqualTo(remaining), "the same cubes to haul");
            Assert.That(AllButTheTray(s), Is.EqualTo(AllButTheTray(twin)), "slots, flights, trucks and board untouched");
            AssertBooks(s, "after the shuffle");

            // With no tap, both go on the same: the trucks out and the docked crates do not care about the tray.
            for (int f = 0; f < 600; f++)
            {
                s.Advance(Frame);
                twin.Advance(Frame);
            }
            Assert.That(AllButTheTray(s), Is.EqualTo(AllButTheTray(twin)), "the trucks out went on exactly the same");
            AssertBooks(s, "after the trucks out came home");
        }

        [Test]
        public void EveryPublishedLevelShufflesWithItsCratesAndBooksKept()
        {
            int ok = 0, win = 0;
            foreach (string id in Repo.LevelIds)
            {
                GameSession s = Fresh(id);
                string tray = Tray(s.Game.State);
                ShufflePlan preview = s.PlanShuffle();
                Assert.That(Tray(s.Game.State), Is.EqualTo(tray), $"{id}: a preview changes nothing");
                if (!preview.Ok)
                {
                    Assert.That(new[] { ShuffleBlock.TooFewCrates, ShuffleBlock.NothingToChange, ShuffleBlock.NoGoodOrder }, Does.Contain(preview.Block), id);
                    continue;
                }
                List<string> crates = TrayCrates(s.Game.State);
                int[] lengths = Lengths(s.Game.State);
                Assert.That(s.ApplyShuffle(preview), Is.True, id);
                Assert.That(TrayCrates(s.Game.State), Is.EqualTo(crates), id);
                Assert.That(Lengths(s.Game.State), Is.EqualTo(lengths), id);
                AssertBooks(s, id);
                Assert.That(Enumerable.Range(0, s.Game.State.ColumnCount).Any(c =>
                    s.Game.State.Front(c) is Crate f && s.Game.Board.ReachableCount(f.Color) > 0), Is.True, $"{id}: a front crate can start");
                ok++;
                if (preview.Confidence == ShuffleConfidence.WinFound) win++;
            }
            TestContext.WriteLine($"{ok} of {Repo.Count} levels shuffled at the start, {win} with a win found");
            Assert.That(ok, Is.GreaterThan(Repo.Count / 2));
        }

        // ---- Undo and boosters ----

        [Test]
        public void AShuffleAfterAMoveKeepsItFromBeingUndoneAndAMoveAfterItUndoesToTheShuffledTray()
        {
            GameSession s = Fresh("fish");
            var undo = new SessionUndo();
            int col = Enumerable.Range(0, s.Game.State.ColumnCount).First(s.Game.State.CanTap);
            Assert.That(undo.Tap(s, col), Is.GreaterThanOrEqualTo(0));
            Assert.That(undo.BlockerFor(s), Is.EqualTo(UndoBlock.None));
            Assert.That(s.Shuffle().Ok, Is.True);
            Assert.That(undo.BlockerFor(s), Is.EqualTo(UndoBlock.ShuffleSince));
            Assert.That(UndoTexts.Get(UndoTexts.KeyOf(UndoBlock.ShuffleSince)), Does.Contain("shuffled"));

            string shuffled = Tray(s.Game.State);
            col = Enumerable.Range(0, s.Game.State.ColumnCount).First(s.Game.State.CanTap);
            Assert.That(undo.Tap(s, col), Is.GreaterThanOrEqualTo(0));
            GameSession back = undo.Undo(s);
            Assert.That(back, Is.Not.Null);
            Assert.That((Tray(back.Game.State), back.ShufflesDone, back.Seed), Is.EqualTo((shuffled, 1, s.Seed)),
                "the tray as shuffled, and the shuffle still counted: the same numbers are not drawn again");
        }

        [Test]
        public void ShuffleIsABoosterWithTexts()
        {
            BoosterPolicy one = BoosterPolicy.Free().SetLimit(BoosterKind.Shuffle, 1);
            Assert.That(one.Spend(BoosterKind.Shuffle), Is.True);
            Assert.That((one.CanUse(BoosterKind.Shuffle), one.CanUse(BoosterKind.WildTruck)), Is.EqualTo((false, true)));
            foreach (ShuffleBlock b in Enum.GetValues(typeof(ShuffleBlock)))
                Assert.That(ShuffleTexts.Get(ShuffleTexts.KeyOf(b)), Does.Not.StartWith("shuffle."), b.ToString());
            // Task 49 added the challenge's two (shuffle.block.not_in_challenge, shuffle.block.no_budget).
            Assert.That(ShuffleTexts.Keys.Count(), Is.EqualTo(17));
            Assert.That(ShuffleTexts.Get(ShuffleTexts.Button), Is.EqualTo("Shuffle"));
            Assert.That(ShuffleTexts.Get(ShuffleTexts.DonePlayable), Does.Contain("no sure win"), "says when solvability was not shown");
        }
    }
}
