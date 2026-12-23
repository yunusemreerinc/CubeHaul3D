using System;
using CubeHaul.Gameplay.Boosters;

namespace CubeHaul.Gameplay.Progress
{
    /// <summary>
    /// The help a player took during one play of a level (Task 36, docs/STARS.md), counted as it happens: a hint that
    /// pointed at a crate, a move undone, a Wild Truck sent, a shuffle, +1 Slot. A use is counted only when its action
    /// worked; a refused or cancelled booster counts nothing. Undoing a move does not take back the help counted before
    /// it. A new play of the level (Retry, Restart, Leave, another level) starts a new tally. Engine-free.
    /// </summary>
    public sealed class LevelRunTally
    {
        public int Hints { get; private set; }
        public int Undos { get; private set; }
        public int WildTrucks { get; private set; }
        public int Shuffles { get; private set; }
        public int SlotAdds { get; private set; }

        /// <summary>Every booster use of this play, +1 Slot counting as one.</summary>
        public int HelpUsed => Hints + Undos + WildTrucks + Shuffles + SlotAdds;

        /// <summary>Counts one use of a booster that worked.</summary>
        public void Record(BoosterKind kind)
        {
            switch (kind)
            {
                case BoosterKind.Hint: Hints++; break;
                case BoosterKind.Undo: Undos++; break;
                case BoosterKind.WildTruck: WildTrucks++; break;
                case BoosterKind.Shuffle: Shuffles++; break;
                default: throw new ArgumentOutOfRangeException(nameof(kind));
            }
        }

        /// <summary>Counts one +1 Slot that was added (it keeps its own classic rule, outside BoosterKind).</summary>
        public void RecordSlotAdd() => SlotAdds++;

        /// <summary>Adds another tally's uses (a boss's cleared stage, Task 50).</summary>
        public void Add(LevelRunTally other)
        {
            if (other == null) throw new ArgumentNullException(nameof(other));
            Hints += other.Hints;
            Undos += other.Undos;
            WildTrucks += other.WildTrucks;
            Shuffles += other.Shuffles;
            SlotAdds += other.SlotAdds;
        }

        /// <summary>A new play: nothing used yet.</summary>
        public void Clear() => Hints = Undos = WildTrucks = Shuffles = SlotAdds = 0;

        public override string ToString() => $"{HelpUsed} help (hint {Hints}, undo {Undos}, wild {WildTrucks}, shuffle {Shuffles}, slot {SlotAdds})";
    }

    /// <summary>
    /// How one play of a level went (Task 36, docs/STARS.md): won or not, the help used, and, for information only, the
    /// retries before it, the speed and the time. The stars come from <see cref="StarRules"/> and only from the win and
    /// the help: never from the speed (1x / 2x / 3x), the time, reduced motion or how the taps were made, so no setting
    /// costs the player a star. Once recorded (<see cref="LevelCatalog.Complete(int, LevelResult)"/>) it carries a
    /// unique <see cref="ResultId"/> for a later reward grant (no coins are given yet) and the best stars before and
    /// after it. Engine-free.
    /// </summary>
    public sealed class LevelResult
    {
        public LevelResult(string levelId, bool won, int hints = 0, int undos = 0, int wildTrucks = 0, int shuffles = 0, int slotAdds = 0,
            int retries = 0, int speed = 1, double realSeconds = 0, StarRules rules = null)
        {
            if (string.IsNullOrEmpty(levelId)) throw new ArgumentException("a result needs a level id", nameof(levelId));
            if (hints < 0 || undos < 0 || wildTrucks < 0 || shuffles < 0 || slotAdds < 0 || retries < 0) throw new ArgumentOutOfRangeException(nameof(hints), "counts are never negative");
            LevelId = levelId;
            Won = won;
            Hints = hints;
            Undos = undos;
            WildTrucks = wildTrucks;
            Shuffles = shuffles;
            SlotAdds = slotAdds;
            Retries = retries;
            Speed = speed;
            RealSeconds = Math.Max(0, realSeconds);
            Rules = rules ?? StarRules.Default;
            Stars = Rules.StarsFor(won, HelpUsed);
        }

        /// <summary>The result of a play from its tally.</summary>
        public static LevelResult Of(string levelId, bool won, LevelRunTally tally, int retries = 0, int speed = 1, double realSeconds = 0, StarRules rules = null)
        {
            if (tally == null) throw new ArgumentNullException(nameof(tally));
            return new LevelResult(levelId, won, tally.Hints, tally.Undos, tally.WildTrucks, tally.Shuffles, tally.SlotAdds, retries, speed, realSeconds, rules);
        }

        public string LevelId { get; }
        public bool Won { get; }
        public int Hints { get; }
        public int Undos { get; }
        public int WildTrucks { get; }
        public int Shuffles { get; }
        /// <summary>+1 Slot added (0 or 1 under the classic rule; in a boss, once per stage).</summary>
        public int SlotAdds { get; }
        /// <summary>Every booster use, +1 Slot counting as one: what the stars are measured on.</summary>
        public int HelpUsed => Hints + Undos + WildTrucks + Shuffles + SlotAdds;
        /// <summary>Plays of the level started again before this one (Retry / Restart). Information only: each play is judged on its own.</summary>
        public int Retries { get; }
        /// <summary>The speed at the end (1, 2 or 3). Information only.</summary>
        public int Speed { get; }
        /// <summary>Real seconds played. Information only.</summary>
        public double RealSeconds { get; }
        public StarRules Rules { get; }
        /// <summary>Stars earned by this play: 0 (not won) to 3.</summary>
        public int Stars { get; }

        // ---- Set when the result is recorded ----

        /// <summary>The result's unique id in this save ("result-000001-strawberry"), or null until recorded.</summary>
        public string ResultId { get; private set; }
        /// <summary>The level's best stars before this result (0: never won; 1 for a level won before stars were measured).</summary>
        public int PreviousBest { get; private set; }
        /// <summary>The level's best stars after it (never lower than before).</summary>
        public int BestStars { get; private set; }
        /// <summary>The first time the level was won.</summary>
        public bool FirstWin { get; private set; }
        public bool IsRecorded => ResultId != null;
        /// <summary>This play beat the level's best.</summary>
        public bool NewBest => IsRecorded && BestStars > PreviousBest;

        internal void Stamp(string resultId, int previousBest, int bestStars, bool firstWin)
        {
            if (IsRecorded) throw new InvalidOperationException("this result was already recorded");
            ResultId = resultId;
            PreviousBest = previousBest;
            BestStars = bestStars;
            FirstWin = firstWin;
        }

        /// <summary>The text key that says why this play got its stars (<see cref="StarRules.ReasonKey"/>).</summary>
        public string ReasonKey => Rules.ReasonKey(Won, HelpUsed);

        public override string ToString() =>
            $"{LevelId}: {(Won ? "won" : "not won")}, {Stars}★, {HelpUsed} help, {Retries} retries, {Speed}x, {RealSeconds:0.0} s{(IsRecorded ? $", {ResultId}, best {PreviousBest}→{BestStars}" : "")}";
    }

    /// <summary>
    /// The star rules (Task 36, docs/STARS.md), the same for every level for now: 1 star for a win; 2 stars for a win
    /// with at most <see cref="TwoStarMaxHelp"/> help; 3 stars for a win with no help at all. Help is every booster use
    /// (hint, undo, Wild Truck, Shuffle, +1 Slot). Nothing else counts: not the speed, the time, reduced motion, the
    /// retries before, or the taps (every crate is tapped once in any win, so it would measure nothing). A level-specific
    /// extra condition for 3 stars would be a new, versioned level field; there is none. Deterministic. Engine-free.
    /// </summary>
    public sealed class StarRules
    {
        public const int MaxStars = 3;
        /// <summary>The default help allowed for 2 stars.</summary>
        public const int DefaultTwoStarMaxHelp = 1;

        public static readonly StarRules Default = new StarRules(DefaultTwoStarMaxHelp);

        public StarRules(int twoStarMaxHelp)
        {
            if (twoStarMaxHelp < 1) throw new ArgumentOutOfRangeException(nameof(twoStarMaxHelp), "2 stars must allow some help (3 stars is none)");
            TwoStarMaxHelp = twoStarMaxHelp;
        }

        /// <summary>The most help a win may use and still earn 2 stars.</summary>
        public int TwoStarMaxHelp { get; }

        public int StarsFor(bool won, int helpUsed)
        {
            if (!won) return 0;
            if (helpUsed <= 0) return 3;
            return helpUsed <= TwoStarMaxHelp ? 2 : 1;
        }

        /// <summary>Text keys (StarTexts) for why a play got its stars.</summary>
        public string ReasonKey(bool won, int helpUsed)
        {
            switch (StarsFor(won, helpUsed))
            {
                case 3: return StarTexts.NoHelp;
                case 2: return StarTexts.LittleHelp;
                case 1: return StarTexts.MuchHelp;
                default: return StarTexts.NotWon;
            }
        }
    }

    /// <summary>The star texts (Task 36): keys and English text, as the other texts of the game.</summary>
    public static class StarTexts
    {
        public const string NoHelp = "stars.reason.no-help";
        public const string LittleHelp = "stars.reason.little-help";
        public const string MuchHelp = "stars.reason.much-help";
        public const string NotWon = "stars.reason.not-won";

        public static readonly string[] Keys = { NoHelp, LittleHelp, MuchHelp, NotWon };

        /// <summary>The English text of a key; the help count fills {0} and the 2-star limit {1}.</summary>
        public static string English(string key, int helpUsed = 0, int twoStarMaxHelp = StarRules.DefaultTwoStarMaxHelp)
        {
            switch (key)
            {
                case NoHelp: return "No help used: 3 stars.";
                case LittleHelp: return $"{helpUsed} help used: 2 stars (3 stars with no help).";
                case MuchHelp: return $"{helpUsed} help used: 1 star (2 stars with up to {twoStarMaxHelp}).";
                case NotWon: return "Not won yet.";
                default: return key;
            }
        }

        /// <summary>A result's line for the won panel.</summary>
        public static string Explain(LevelResult result) =>
            result == null ? "" : English(result.ReasonKey, result.HelpUsed, result.Rules.TwoStarMaxHelp);

        /// <summary>The best line under it once recorded: "New best: 3 of 3 stars!" when a win beat an earlier best, else "Best: 2 of 3 stars.".</summary>
        public static string BestLine(LevelResult result)
        {
            if (result == null || !result.IsRecorded) return "";
            return result.NewBest && !result.FirstWin ? $"New best: {result.BestStars} of {StarRules.MaxStars} stars!" : $"Best: {result.BestStars} of {StarRules.MaxStars} stars.";
        }

        /// <summary>The won panel's text: why these stars, then the best.</summary>
        public static string WonBody(LevelResult result)
        {
            if (result == null) return "";
            string best = BestLine(result);
            return best.Length > 0 ? Explain(result) + "\n" + best : Explain(result);
        }
    }
}
