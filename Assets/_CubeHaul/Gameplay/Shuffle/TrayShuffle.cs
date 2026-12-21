using System;
using System.Collections.Generic;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Hints;
using CubeHaul.Gameplay.Session;
using CubeHaul.Levels.Generation;

namespace CubeHaul.Gameplay.Shuffle
{
    /// <summary>
    /// Why the tray cannot be shuffled now (Task 35, docs/SHUFFLE.md); <see cref="None"/>: it can. The first ones come
    /// from the game (<see cref="TrayShuffle.Plan"/>), the last ones from the scene around it (GameSessionDriver).
    /// </summary>
    public enum ShuffleBlock
    {
        None = 0,
        /// <summary>The picture is complete.</summary>
        Won,
        /// <summary>Every slot is taken, none can load and no truck is out: a new tray order frees no slot (+1 Slot may).</summary>
        Stuck,
        /// <summary>Fewer than two crates in the tray.</summary>
        TooFewCrates,
        /// <summary>The crates left look all the same (one color, the same trucks): any order is the one there is.</summary>
        NothingToChange,
        /// <summary>No order tried gives a crate at the front that can start now: the tray stays as it is.</summary>
        NoGoodOrder,
        /// <summary>The game moved on since the plan was made (a tap, a truck, a shuffle): it no longer applies.</summary>
        Stale,
        /// <summary>The Shuffle is off: classic play, or this level does not have it.</summary>
        Disabled,
        /// <summary>Not while the level waits on its start screen, a menu is over it or it is paused.</summary>
        NotPlaying,
        /// <summary>Not during the tutorial.</summary>
        Locked,
        /// <summary>Every Shuffle of this level is used (a limit set on the booster policy).</summary>
        NoneLeft,
        /// <summary>Not enough coins for it (the economy on, Task 37, docs/ECONOMY.md); nothing is paid.</summary>
        NoCoins,
        /// <summary>A challenge level (Task 49, docs/CHALLENGE.md) that does not allow this tactic.</summary>
        NotInChallenge,
        /// <summary>A challenge level whose tactic budget cannot pay for it (Task 49); nothing is spent.</summary>
        NoBudget,
    }

    /// <summary>How good the new order looked when it was chosen. Never a guarantee (see <see cref="WinFound"/>).</summary>
    public enum ShuffleConfidence
    {
        /// <summary>Refused: no order.</summary>
        None = 0,
        /// <summary>A front crate can start now; played on from here, no clear board was found (solvability not shown).</summary>
        Playable = 1,
        /// <summary>
        /// Played on from here on a copy, every truck picking up at once, the picture was cleared. Not a proof: the real
        /// trucks' timing and the player's next taps may still go otherwise.
        /// </summary>
        WinFound = 2,
    }

    /// <summary>
    /// A new tray order for a game as it is now (Task 35), or why there is none. Made by <see cref="TrayShuffle.Plan"/>
    /// without changing anything (a preview); applied by GameSession.ApplyShuffle while it is not stale.
    /// </summary>
    public sealed class ShufflePlan
    {
        readonly int[] order;

        internal ShufflePlan(ShuffleBlock block, long stateKey, int seed, int counter, int[] order, int attempt,
            ShuffleConfidence confidence, int tried, int explored)
        {
            Block = block;
            StateKey = stateKey;
            Seed = seed;
            Counter = counter;
            this.order = order;
            Attempt = attempt;
            Confidence = confidence;
            Tried = tried;
            Explored = explored;
        }

        /// <summary>A refusal made outside the game (the scene's reasons: off, not playing, tutorial, none left).</summary>
        public static ShufflePlan Refused(ShuffleBlock block) =>
            new ShufflePlan(block == ShuffleBlock.None ? ShuffleBlock.NotPlaying : block, 0, 0, 0, null, -1, ShuffleConfidence.None, 0, 0);

        public ShuffleBlock Block { get; }
        public bool Ok => Block == ShuffleBlock.None;
        /// <summary>The game state it was made for (HintSearch.KeyOf).</summary>
        public long StateKey { get; }
        /// <summary>The session's seed and how many shuffles it had done: the random numbers came from these.</summary>
        public int Seed { get; }
        public int Counter { get; }
        /// <summary>Which of the orders tried was chosen (0 = the first); -1 when refused.</summary>
        public int Attempt { get; }
        public ShuffleConfidence Confidence { get; }
        /// <summary>Orders drawn, and how many of them were played on.</summary>
        public int Tried { get; }
        public int Explored { get; }

        /// <summary>Tray places (column by column, front first): place k gets the crate now in place Order[k]. Empty when refused.</summary>
        public IReadOnlyList<int> Order => order ?? Array.Empty<int>();

        public string TextKey => ShuffleTexts.KeyOf(this);

        public override string ToString() => Ok ? $"shuffle #{Counter} (attempt {Attempt}, {Confidence})" : $"no shuffle: {Block}";
    }

    /// <summary>
    /// Shuffle the tray (Task 35, docs/SHUFFLE.md). Only the crates still in the tray move: the slots, the crates flying
    /// to them, the trucks out and the board stay exactly as they are, so no truck's route or claimed cube changes. Each
    /// column keeps its length, and every crate keeps its id, color and trucks: the trucks still to come, and so the
    /// cubes still to haul, are the same before and after.
    ///
    /// The new order is drawn by Fisher-Yates from a Mulberry32 seeded with the session's seed, the number of shuffles it
    /// has done and the attempt (<see cref="Permutation"/>): no random state is kept, so looking (<see cref="Plan"/>)
    /// draws nothing, and the same state with the same seed always gives the same order. Up to
    /// <see cref="DefaultCandidates"/> orders are tried, in order: one that changes nothing visible (the same color and
    /// trucks in every place, or one already tried) is skipped; one with no front crate that can start now (some cube of
    /// its color reachable) is not taken; the others are played on from a copy (the trucks out having picked up), and the
    /// first that clears the picture is chosen (<see cref="ShuffleConfidence.WinFound"/>); else the one whose fronts look
    /// best (<see cref="ShuffleConfidence.Playable"/>); else none (<see cref="ShuffleBlock.NoGoodOrder"/>). Engine-free.
    /// </summary>
    public static class TrayShuffle
    {
        public const int DefaultCandidates = 6;
        public const int DefaultMaxTicks = HintSearch.DefaultMaxTicks;

        /// <summary>A seed for a level, the same on every device and run (FNV-1a of its id).</summary>
        public static int SeedFor(string levelId)
        {
            unchecked
            {
                uint h = 2166136261;
                foreach (char ch in levelId ?? "")
                {
                    h ^= ch;
                    h *= 16777619;
                }
                return (int)h;
            }
        }

        /// <summary>The Mulberry32 seed of one attempt: the session's seed, its shuffle counter and the attempt, mixed.</summary>
        public static uint MixSeed(int seed, int counter, int attempt)
        {
            unchecked
            {
                uint h = (uint)seed;
                h = Fmix(h ^ ((uint)counter * 0x85ebca6bU) ^ 0x9e3779b9U);
                h = Fmix(h ^ ((uint)attempt * 0xc2b2ae35U) ^ 0x27d4eb2fU);
                return h;
            }
        }

        static uint Fmix(uint h)
        {
            unchecked
            {
                h ^= h >> 16;
                h *= 0x85ebca6bU;
                h ^= h >> 13;
                h *= 0xc2b2ae35U;
                h ^= h >> 16;
                return h;
            }
        }

        /// <summary>Fisher-Yates over 0..n-1 (from the last place down), Mulberry32 seeded by <see cref="MixSeed"/>.</summary>
        public static int[] Permutation(int n, int seed, int counter, int attempt)
        {
            if (n < 0) throw new ArgumentOutOfRangeException(nameof(n));
            var p = new int[n];
            for (int i = 0; i < n; i++) p[i] = i;
            var rng = new Mulberry32(MixSeed(seed, counter, attempt));
            for (int i = n - 1; i > 0; i--)
            {
                int j = rng.NextIndex(i + 1);
                int t = p[i];
                p[i] = p[j];
                p[j] = t;
            }
            return p;
        }

        /// <summary>
        /// The new order the next shuffle of <paramref name="session"/> would make, or why there is none. Nothing changes:
        /// not the game, not the session's counter; calling it again gives the same plan.
        /// </summary>
        public static ShufflePlan Plan(GameSession session, int maxCandidates = DefaultCandidates, int maxTicks = DefaultMaxTicks)
        {
            if (session == null) throw new ArgumentNullException(nameof(session));
            if (maxCandidates < 1) throw new ArgumentOutOfRangeException(nameof(maxCandidates));
            if (maxTicks < 1) throw new ArgumentOutOfRangeException(nameof(maxTicks));
            GameEngine game = session.Game;
            GameState s = game.State;
            long key = HintSearch.KeyOf(game);
            int seed = session.Seed, counter = session.ShufflesDone;
            ShufflePlan Refuse(ShuffleBlock why, int tried = 0, int explored = 0) =>
                new ShufflePlan(why, key, seed, counter, null, -1, ShuffleConfidence.None, tried, explored);

            if (game.Status == GameStatus.Won) return Refuse(ShuffleBlock.Won);
            if (game.Status == GameStatus.Stuck) return Refuse(ShuffleBlock.Stuck);
            int n = s.TrayCount();
            if (n < 2) return Refuse(ShuffleBlock.TooFewCrates);

            // The tray as places: column by column, front first.
            var crates = new Crate[n];
            var lengths = new int[s.ColumnCount];
            int at = 0;
            for (int c = 0; c < s.ColumnCount; c++)
            {
                lengths[c] = s.ColumnLength(c);
                for (int r = 0; r < lengths[c]; r++) crates[at++] = s.CrateAt(c, r);
            }
            bool allAlike = true;
            for (int k = 1; k < n && allAlike; k++) allAlike = Alike(crates[k], crates[0]);
            if (allAlike) return Refuse(ShuffleBlock.NothingToChange);

            Board board = game.Board;
            GameEngine snapshot = null;
            var looks = new List<int[]>();
            int[] best = null;
            int bestAttempt = -1;
            (int top, int good, int sum) bestScore = (-1, -1, -1);
            int tried = 0, explored = 0;
            for (int attempt = 0; attempt < maxCandidates; attempt++)
            {
                int[] order = Permutation(n, seed, counter, attempt);
                tried++;
                if (SameLook(order, crates)) continue;
                int[] look = LookOf(order, crates);
                if (looks.Exists(l => SameArrays(l, look))) continue;
                looks.Add(look);

                (int top, int good, int sum) score = FrontScore(order, crates, lengths, s, board);
                // A front crate that can start now (some cube of its color reachable), or the order is no help.
                if (score.top < 2) continue;

                if (snapshot == null)
                {
                    // The copy every look-ahead starts from: the trucks out have picked up their cubes. As the player
                    // sees it (Task 42): hidden mystery cubes stay hidden, so the order chosen gives no hidden color away.
                    snapshot = game.CopyAsSeen();
                    Board copy = snapshot.Board;
                    for (int i = 0; i < copy.CellCount && copy.Pending > 0; i++)
                        if (copy.IsClaimed(i)) snapshot.Collect(i);
                }
                explored++;
                if (snapshot.Status == GameStatus.Playing)
                {
                    GameEngine g = snapshot.Copy();
                    if (g.RearrangeTray(order) && HintSearch.PlaysToWin(g, maxTicks))
                        return new ShufflePlan(ShuffleBlock.None, key, seed, counter, order, attempt, ShuffleConfidence.WinFound, tried, explored);
                }
                if (score.CompareTo(bestScore) > 0)
                {
                    bestScore = score;
                    best = order;
                    bestAttempt = attempt;
                }
            }
            if (best == null) return Refuse(ShuffleBlock.NoGoodOrder, tried, explored);
            return new ShufflePlan(ShuffleBlock.None, key, seed, counter, best, bestAttempt, ShuffleConfidence.Playable, tried, explored);
        }

        /// <summary>Is the plan still for this session as it is now (its state, seed and shuffle count)?</summary>
        public static bool Fits(ShufflePlan plan, GameSession session) =>
            plan != null && session != null && plan.Ok && plan.StateKey == HintSearch.KeyOf(session.Game) &&
            plan.Seed == session.Seed && plan.Counter == session.ShufflesDone && plan.Order.Count == session.Game.State.TrayCount();

        /// <summary>Same colors and trucks (a multi-color crate, Task 45: the same quota, color by color).</summary>
        static bool Alike(Crate a, Crate b)
        {
            if (a.IsMultiColor != b.IsMultiColor || a.Count != b.Count || a.ColorCount != b.ColorCount) return false;
            for (int k = 0; k < a.ColorCount; k++)
                if (a.ColorAt(k) != b.ColorAt(k) || a.CountAt(k) != b.CountAt(k)) return false;
            return true;
        }

        /// <summary>Every place gets a crate of the same color and trucks as the one there now: nothing visible changes.</summary>
        static bool SameLook(int[] order, Crate[] crates)
        {
            for (int k = 0; k < order.Length; k++)
                if (!Alike(crates[order[k]], crates[k])) return false;
            return true;
        }

        static int[] LookOf(int[] order, Crate[] crates)
        {
            var look = new int[order.Length * 2];
            for (int k = 0; k < order.Length; k++)
            {
                look[2 * k] = ColorLook(crates[order[k]]);
                look[2 * k + 1] = crates[order[k]].Count;
            }
            return look;
        }

        /// <summary>A classic crate's color; for a multi-color crate (Task 45) a negative code of its whole quota.</summary>
        static int ColorLook(Crate c)
        {
            if (!c.IsMultiColor) return c.Color;
            unchecked
            {
                int h = 17;
                for (int k = 0; k < c.ColorCount; k++) h = (h * 31 + c.ColorAt(k)) * 31 + c.CountAt(k);
                return h | int.MinValue;
            }
        }

        static bool SameArrays(int[] a, int[] b)
        {
            if (a.Length != b.Length) return false;
            for (int k = 0; k < a.Length; k++)
                if (a[k] != b[k]) return false;
            return true;
        }

        /// <summary>
        /// The new fronts, as the hint ranks a crate (3: every truck can go now, after what the docked crates of its color
        /// still need; 2: some cube of its color reachable; 1: opening soon; 0: none): the best, how many are 2 or more, the sum.
        /// </summary>
        static (int top, int good, int sum) FrontScore(int[] order, Crate[] crates, int[] lengths, GameState s, Board board)
        {
            int top = 0, good = 0, sum = 0, start = 0;
            foreach (int length in lengths)
            {
                if (length > 0)
                {
                    Crate front = crates[order[start]];
                    int tier = s.TapTier(front); // a multi-color crate (Task 45) by all its colors
                    top = Math.Max(top, tier);
                    if (tier >= 2) good++;
                    sum += tier;
                }
                start += length;
            }
            return (top, good, sum);
        }
    }

    /// <summary>The Shuffle's texts (English; keys for the localization to come).</summary>
    public static class ShuffleTexts
    {
        public const string Button = "shuffle.button";
        public const string DoneWin = "shuffle.done.win_found";
        public const string DonePlayable = "shuffle.done.playable";
        public const string Won = "shuffle.block.won";
        public const string Stuck = "shuffle.block.stuck";
        public const string StuckAddSlot = "shuffle.block.stuck_add_slot";
        public const string TooFewCrates = "shuffle.block.too_few";
        public const string NothingToChange = "shuffle.block.nothing";
        public const string NoGoodOrder = "shuffle.block.no_good_order";
        public const string Stale = "shuffle.block.stale";
        public const string Disabled = "shuffle.block.disabled";
        public const string NotPlaying = "shuffle.block.not_playing";
        public const string Locked = "shuffle.block.locked";
        public const string NoneLeft = "shuffle.block.none_left";
        public const string NoCoins = "shuffle.block.no_coins";
        public const string NotInChallenge = "shuffle.block.not_in_challenge";
        public const string NoBudget = "shuffle.block.no_budget";

        static readonly Dictionary<string, string> English = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [Button] = "Shuffle",
            [DoneWin] = "Tray shuffled: from here the picture can be cleared.",
            [DonePlayable] = "Tray shuffled: a crate can start now (no sure win found).",
            [Won] = "The picture is complete.",
            [Stuck] = "Shuffling the tray can't free a slot: every slot is blocked and no truck can move.",
            [StuckAddSlot] = "Shuffling the tray can't free a slot: every slot is blocked. Try +1 Slot.",
            [TooFewCrates] = "Not enough crates left in the tray to shuffle.",
            [NothingToChange] = "The crates left are all alike: shuffling changes nothing.",
            [NoGoodOrder] = "No better order found: the tray stays as it is.",
            [Stale] = "The game moved on: try the Shuffle again.",
            [Disabled] = "No Shuffle in this level.",
            [NotPlaying] = "The Shuffle works while you play.",
            [Locked] = "No Shuffle in the tutorial.",
            [NoneLeft] = "No Shuffles left for this level.",
            [NoCoins] = "Not enough coins for a Shuffle.",
            [NotInChallenge] = "This challenge does not allow Shuffle.",
            [NoBudget] = "Not enough tactic budget for a Shuffle.",
        };

        public static IEnumerable<string> Keys => English.Keys;

        /// <summary>The text for a key; the key itself when there is none.</summary>
        public static string Get(string key) => key != null && English.TryGetValue(key, out string text) ? text : key ?? "";

        /// <summary>The key of a plan: what was done, or why not.</summary>
        public static string KeyOf(ShufflePlan plan, bool canAddSlot = false)
        {
            if (plan == null) throw new ArgumentNullException(nameof(plan));
            if (plan.Ok) return plan.Confidence == ShuffleConfidence.WinFound ? DoneWin : DonePlayable;
            return KeyOf(plan.Block, canAddSlot);
        }

        /// <summary>The key telling why (<see cref="DonePlayable"/> for <see cref="ShuffleBlock.None"/>).</summary>
        public static string KeyOf(ShuffleBlock block, bool canAddSlot = false)
        {
            switch (block)
            {
                case ShuffleBlock.None: return DonePlayable;
                case ShuffleBlock.Won: return Won;
                case ShuffleBlock.Stuck: return canAddSlot ? StuckAddSlot : Stuck;
                case ShuffleBlock.TooFewCrates: return TooFewCrates;
                case ShuffleBlock.NothingToChange: return NothingToChange;
                case ShuffleBlock.NoGoodOrder: return NoGoodOrder;
                case ShuffleBlock.Stale: return Stale;
                case ShuffleBlock.Disabled: return Disabled;
                case ShuffleBlock.NotPlaying: return NotPlaying;
                case ShuffleBlock.Locked: return Locked;
                case ShuffleBlock.NoCoins: return NoCoins;
                case ShuffleBlock.NotInChallenge: return NotInChallenge;
                case ShuffleBlock.NoBudget: return NoBudget;
                default: return NoneLeft;
            }
        }
    }
}
