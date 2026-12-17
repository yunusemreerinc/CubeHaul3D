using System;
using System.Collections.Generic;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Session;
using CubeHaul.Levels.Generation;

namespace CubeHaul.Gameplay.Hints
{
    /// <summary>What a hint says (Task 32).</summary>
    public enum HintKind
    {
        /// <summary>Tap this column's front crate.</summary>
        Tap = 0,
        /// <summary>Tap nothing now: the slots are full, or the trucks out will open what is needed.</summary>
        Wait = 1,
        /// <summary>No move: the game is stuck (+1 Slot may help).</summary>
        NoMove = 2,
        /// <summary>The picture is cleared.</summary>
        Over = 3,
    }

    /// <summary>Why (each has a text key, <see cref="HintTexts"/>).</summary>
    public enum HintReason
    {
        /// <summary>Played on from here after this tap, a copy of the game was cleared.</summary>
        WinFound = 0,
        /// <summary>Every truck of the crate has a cube of its color it can reach now.</summary>
        AllReachable = 1,
        /// <summary>Some of its cubes can be reached now.</summary>
        SomeReachable = 2,
        /// <summary>None can be reached yet, but the trucks out will open some.</summary>
        OpensSoon = 3,
        /// <summary>Nothing is reachable and nothing is moving: a crate has to go anyway (risky).</summary>
        NothingReachable = 4,
        SlotsFull = 5,
        /// <summary>Taps would not help now; the trucks out (or the crates docked) are opening the way.</summary>
        TrucksWorking = 6,
        /// <summary>The tray is empty; the trucks finish the picture.</summary>
        TrayEmpty = 7,
        Stuck = 8,
        Won = 9,
    }

    /// <summary>
    /// How sure the hint is. Never a guarantee: a win found on a copy, played with every truck at once, may still go
    /// otherwise with the real trucks' timing and the player's next taps.
    /// </summary>
    public enum HintConfidence
    {
        /// <summary>Wait, no move, over: nothing to be sure of.</summary>
        None = 0,
        /// <summary>A forced crate: its cubes cannot be reached yet.</summary>
        Risky = 1,
        /// <summary>The crate can start (some cubes reachable, or opening soon); no win was found from here.</summary>
        Possible = 2,
        /// <summary>Every truck of the crate can go now; no win was found from here (or none was looked for).</summary>
        Safe = 3,
        /// <summary>A win was found on a copy after this tap (still not a guarantee).</summary>
        WinFound = 4,
    }

    /// <summary>A hint: what to do, why and how sure; for the game state it was made for (<see cref="StateKey"/>).</summary>
    public sealed class HintResult
    {
        internal HintResult(HintKind kind, HintReason reason, HintConfidence confidence, int column, Crate crate, long stateKey,
            bool canAddSlot, int candidates, int explored)
        {
            Kind = kind;
            Reason = reason;
            Confidence = confidence;
            Column = column;
            CrateId = crate?.Id ?? -1;
            Color = crate?.Color ?? -1;
            Count = crate?.Count ?? 0;
            StateKey = stateKey;
            CanAddSlot = canAddSlot;
            Candidates = candidates;
            Explored = explored;
        }

        public HintKind Kind { get; }
        public HintReason Reason { get; }
        public HintConfidence Confidence { get; }
        /// <summary>The column whose front crate to tap; -1 unless <see cref="HintKind.Tap"/>.</summary>
        public int Column { get; }
        /// <summary>That crate (id, color, trucks) when the hint was made; -1 / 0 otherwise.</summary>
        public int CrateId { get; }
        public int Color { get; }
        public int Count { get; }
        public long StateKey { get; }
        /// <summary>Stuck with +1 Slot still there to use.</summary>
        public bool CanAddSlot { get; }
        /// <summary>Crates that could be tapped, and how many of them were played on.</summary>
        public int Candidates { get; }
        public int Explored { get; }

        public string TextKey => HintTexts.KeyOf(this);

        public override string ToString() =>
            Kind == HintKind.Tap ? $"tap column {Column} (crate {CrateId}, color {Color} x{Count}): {Reason}, {Confidence}" : $"{Kind}: {Reason}";
    }

    /// <summary>
    /// One hint for a game session as it is now (Task 32, docs/HINTS.md). It looks only at the real state: the front
    /// crates that can be tapped, the free slots, the colors that can be reached, the trucks out (their cubes are taken)
    /// and what they will open. Never the level's start.
    ///
    /// Cheap cases are answered at once (won, stuck, slots full, nothing worth tapping while trucks work). Otherwise
    /// each crate that can be tapped is ranked by a safe rule (all its trucks can go now, then some, then opening soon)
    /// and, in that order, tried on a copy of the game (<see cref="GameEngine.Copy"/>) played to the end by a careful
    /// player, every truck picking up at once. The first crate after which the copy is cleared is the hint; if none is,
    /// the best ranked one, with a lower confidence. <see cref="Advance"/> plays at most one copy per call, so the game
    /// loop can spread the search over frames; the real game, its trucks and the save are never touched.
    ///
    /// The result is for the state it was made for: <see cref="IsStale"/> once the game has moved on (a tap, a truck
    /// sent, a cube collected, a slot added), and then it is thrown away. Engine-free; one search per thread.
    /// </summary>
    public sealed class HintSearch
    {
        public const int DefaultMaxCandidates = 8;
        public const int DefaultMaxTicks = 20_000;

        readonly List<int> order = new List<int>();
        readonly int[] tier;
        readonly int maxTicks;
        GameEngine snapshot;
        int next;

        /// <param name="session">The game being played (read, never changed).</param>
        /// <param name="maxCandidates">Crates played on at most (the best ranked).</param>
        /// <param name="maxTicks">Steps per copy played on, at most.</param>
        public HintSearch(GameSession session, int maxCandidates = DefaultMaxCandidates, int maxTicks = DefaultMaxTicks)
        {
            Session = session ?? throw new ArgumentNullException(nameof(session));
            if (maxCandidates < 0) throw new ArgumentOutOfRangeException(nameof(maxCandidates));
            if (maxTicks < 1) throw new ArgumentOutOfRangeException(nameof(maxTicks));
            this.maxTicks = maxTicks;
            GameEngine game = session.Game;
            GameState s = game.State;
            Board board = game.Board;
            StateKey = KeyOf(game);
            tier = new int[s.ColumnCount];

            if (game.Status == GameStatus.Won)
            {
                Finish(HintKind.Over, HintReason.Won, HintConfidence.None, -1);
                return;
            }
            if (game.Status == GameStatus.Stuck)
            {
                Finish(HintKind.NoMove, HintReason.Stuck, HintConfidence.None, -1);
                return;
            }

            // The crates that can be tapped now, best first.
            var score = new double[s.ColumnCount];
            for (int c = 0; c < s.ColumnCount; c++)
            {
                if (!s.CanTap(c)) continue;
                Crate front = s.Front(c);
                int docked = 0, still = 0;
                for (int k = 0; k < s.SlotCount; k++)
                {
                    Crate slot = s.SlotAt(k);
                    if (slot == null || slot.Color != front.Color) continue;
                    docked++;
                    still += slot.Count;
                }
                int reach = board.ReachableCount(front.Color);
                tier[c] = reach - still >= front.Count ? 3 : reach > 0 ? 2 : board.OpensUp(front.Color) ? 1 : 0;
                score[c] = tier[c] * 1e6 + reach / (1.0 + docked);
                order.Add(c);
            }
            // Stable: equal scores keep the column order.
            order.Sort((a, b) => score[b] != score[a] ? score[b].CompareTo(score[a]) : a.CompareTo(b));
            Candidates = order.Count;

            if (order.Count == 0)
            {
                Finish(HintKind.Wait, s.HasFreeSlot() ? HintReason.TrayEmpty : HintReason.SlotsFull, HintConfidence.None, -1);
                return;
            }
            bool working = board.Pending > 0;
            for (int k = 0; k < s.SlotCount && !working; k++) working = s.SlotCanEat(k);
            if (tier[order[0]] == 0 && working)
            {
                // No crate could start; the trucks out or the crates docked will open the way.
                Finish(HintKind.Wait, HintReason.TrucksWorking, HintConfidence.None, -1);
                return;
            }
            if (order.Count > maxCandidates) order.RemoveRange(maxCandidates, order.Count - maxCandidates);
            if (order.Count == 0)
            {
                Decide();
                return;
            }

            // The copy every try starts from: the trucks out have picked up their cubes. As the player sees it (Task 42):
            // a mystery cube still hidden stays hidden on it, so no hint depends on a color the player has not seen.
            snapshot = game.CopyAsSeen();
            Board copy = snapshot.Board;
            for (int i = 0; i < copy.CellCount && copy.Pending > 0; i++)
                if (copy.IsClaimed(i)) snapshot.Collect(i);
        }

        public GameSession Session { get; }
        /// <summary>The state the hint is for (<see cref="KeyOf"/>).</summary>
        public long StateKey { get; }
        public int Candidates { get; private set; }
        /// <summary>Copies played so far.</summary>
        public int Explored { get; private set; }
        public HintResult Result { get; private set; }
        public bool IsDone => Result != null;

        /// <summary>The game has moved on since the search began: its result no longer applies.</summary>
        public bool IsStale => KeyOf(Session.Game) != StateKey;

        /// <summary>Plays on one more copy (or decides). True once there is a result.</summary>
        public bool Advance()
        {
            if (IsDone) return true;
            if (next < order.Count)
            {
                int col = order[next++];
                Explored++;
                if (WinsAfter(col))
                {
                    Finish(HintKind.Tap, HintReason.WinFound, HintConfidence.WinFound, col);
                    return true;
                }
                if (next < order.Count) return false;
            }
            Decide();
            return true;
        }

        /// <summary>Runs the search to its end at once (tests, tools).</summary>
        public HintResult RunToEnd()
        {
            while (!Advance()) { }
            return Result;
        }

        /// <summary>No win found: the best ranked crate, as sure as its rank.</summary>
        void Decide()
        {
            int col = order.Count > 0 ? order[0] : -1;
            if (col < 0)
            {
                Finish(HintKind.Wait, HintReason.TrucksWorking, HintConfidence.None, -1);
                return;
            }
            switch (tier[col])
            {
                case 3: Finish(HintKind.Tap, HintReason.AllReachable, HintConfidence.Safe, col); break;
                case 2: Finish(HintKind.Tap, HintReason.SomeReachable, HintConfidence.Possible, col); break;
                case 1: Finish(HintKind.Tap, HintReason.OpensSoon, HintConfidence.Possible, col); break;
                default: Finish(HintKind.Tap, HintReason.NothingReachable, HintConfidence.Risky, col); break;
            }
        }

        void Finish(HintKind kind, HintReason reason, HintConfidence confidence, int col)
        {
            GameState s = Session.Game.State;
            Crate crate = col >= 0 ? s.Front(col) : null;
            Result = new HintResult(kind, reason, confidence, col, crate, StateKey, Session.CanAddSlot, Candidates, Explored);
            snapshot = null;
        }

        /// <summary>Taps this column on a fresh copy and plays on: cleared?</summary>
        bool WinsAfter(int col)
        {
            GameEngine g = snapshot.Copy();
            if (g.Tap(col) < 0) return false;
            return PlaysToWin(g, maxTicks);
        }

        /// <summary>
        /// Played on from <paramref name="start"/> (not changed: each player gets its own copy), every truck picking up at
        /// once: is the picture cleared? First a careful player, then a plainer one (cube-hunt's greedy). Also used by the
        /// Shuffle (Task 35) to look ahead from a tray in a new order.
        /// </summary>
        internal static bool PlaysToWin(GameEngine start, int maxTicks)
        {
            if (PlayOut(start.Copy(), maxTicks)) return true;
            return GreedySolver.Solve(start.Copy(), maxTicks).Solved;
        }

        /// <summary>A careful player on a copy: only crates all of whose trucks can go, else the greedy forced choice.</summary>
        static bool PlayOut(GameEngine g, int maxTicks)
        {
            for (int ticks = 0; g.Status == GameStatus.Playing && ticks < maxTicks; ticks++)
            {
                while (g.State.HasFreeSlot())
                {
                    int c = CarefulPlayer.SafeColumn(g.State, g.Board);
                    if (c < 0 || g.Tap(c) < 0) break;
                }
                if (g.Status != GameStatus.Playing) break;
                int sent = g.StepQuietly();
                if (sent == 0 && g.Status == GameStatus.Playing)
                {
                    int c = GreedySolver.ChooseTap(g.State, true);
                    if (c < 0 || g.Tap(c) < 0) break;
                }
            }
            return g.Status == GameStatus.Won;
        }

        /// <summary>
        /// A key for the game's state as far as a hint is concerned: the status, the slots (crate and trucks left), the
        /// tray (crates left and the front ones), the cubes left and the trucks out. Any tap, truck sent, cube collected
        /// or slot added changes it.
        /// </summary>
        public static long KeyOf(GameEngine game)
        {
            if (game == null) throw new ArgumentNullException(nameof(game));
            GameState s = game.State;
            ulong h = 14695981039346656037UL;
            void Mix(int v)
            {
                unchecked
                {
                    h ^= (uint)v;
                    h *= 1099511628211UL;
                }
            }
            Mix((int)s.Status);
            Mix(s.SlotCount);
            for (int k = 0; k < s.SlotCount; k++)
            {
                Crate c = s.SlotAt(k);
                Mix(c?.Id ?? -1);
                Mix(c?.Count ?? 0);
            }
            Mix(s.ColumnCount);
            for (int c = 0; c < s.ColumnCount; c++)
            {
                Mix(s.ColumnLength(c));
                Mix(s.Front(c)?.Id ?? -1);
            }
            Mix(game.Board.Remaining);
            Mix(game.Board.Pending);
            return unchecked((long)h);
        }

        /// <summary>A whole search at once (tests, tools).</summary>
        public static HintResult For(GameSession session, int maxCandidates = DefaultMaxCandidates, int maxTicks = DefaultMaxTicks) =>
            new HintSearch(session, maxCandidates, maxTicks).RunToEnd();
    }

    /// <summary>The hints' texts, by key (English for now; a translation is another table for the same keys).</summary>
    public static class HintTexts
    {
        public const string Button = "hint.button";
        public const string Searching = "hint.searching";
        public const string WinFound = "hint.tap.win_found";
        public const string AllReachable = "hint.tap.all_reachable";
        public const string SomeReachable = "hint.tap.some_reachable";
        public const string OpensSoon = "hint.tap.opens_soon";
        public const string NothingReachable = "hint.tap.nothing_reachable";
        public const string SlotsFull = "hint.wait.slots_full";
        public const string TrucksWorking = "hint.wait.trucks_working";
        public const string TrayEmpty = "hint.wait.tray_empty";
        public const string Stuck = "hint.none.stuck";
        public const string StuckAddSlot = "hint.none.stuck_add_slot";
        public const string Won = "hint.over.won";
        public const string NoneLeft = "hint.none_left";
        public const string NoCoins = "hint.no_coins";

        static readonly Dictionary<string, string> English = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [Button] = "Hint",
            [Searching] = "Thinking…",
            [WinFound] = "Try this crate: from here it can lead to a clear board.",
            [AllReachable] = "Try this crate: all its trucks can reach a cube now.",
            [SomeReachable] = "Try this crate: some of its cubes can be reached now.",
            [OpensSoon] = "This crate's cubes open up soon: the trucks out are clearing the way.",
            [NothingReachable] = "Nothing can be reached yet. This crate is the best bet, but it may block a slot.",
            [SlotsFull] = "Every slot is busy: wait for a crate to empty.",
            [TrucksWorking] = "Wait: the trucks are opening the way. No crate can start yet.",
            [TrayEmpty] = "No crates left: the trucks are finishing the picture.",
            [Stuck] = "No move left: every slot is blocked.",
            [StuckAddSlot] = "No move left: try +1 Slot.",
            [Won] = "The picture is cleared!",
            [NoneLeft] = "No hints left for this level.",
            [NoCoins] = "Not enough coins for a hint.",
        };

        public static IEnumerable<string> Keys => English.Keys;

        /// <summary>The text for a key; the key itself when there is none.</summary>
        public static string Get(string key) => key != null && English.TryGetValue(key, out string text) ? text : key ?? "";

        public static string KeyOf(HintResult r)
        {
            if (r == null) throw new ArgumentNullException(nameof(r));
            switch (r.Reason)
            {
                case HintReason.WinFound: return WinFound;
                case HintReason.AllReachable: return AllReachable;
                case HintReason.SomeReachable: return SomeReachable;
                case HintReason.OpensSoon: return OpensSoon;
                case HintReason.NothingReachable: return NothingReachable;
                case HintReason.SlotsFull: return SlotsFull;
                case HintReason.TrucksWorking: return TrucksWorking;
                case HintReason.TrayEmpty: return TrayEmpty;
                case HintReason.Stuck: return r.CanAddSlot ? StuckAddSlot : Stuck;
                default: return Won;
            }
        }
    }
}
