using System;
using System.Globalization;
using CubeHaul.Gameplay.Economy;
using CubeHaul.Gameplay.Progress;

namespace CubeHaul.Gameplay.Daily
{
    /// <summary>
    /// A daily puzzle being played (Task 51, docs/DAILY.md). It keeps its own day: opened before midnight and won after,
    /// it counts for the day it was opened on. Restarting plays the same puzzle. Engine-free.
    /// </summary>
    public sealed class DailyRun
    {
        public DailyRun(DailyPuzzle puzzle)
        {
            Puzzle = puzzle ?? throw new ArgumentNullException(nameof(puzzle));
        }

        public DailyPuzzle Puzzle { get; }
        public DailyDay Day => Puzzle.Day;
        /// <summary>What the last win of this run was, for the won panel.</summary>
        public DailyWin LastWin { get; private set; }

        /// <summary>
        /// Records a win in the daily ledger, with its coins (economy on and open, a day later than every day won) in the
        /// same progress, so one save writes both. The levels' progress is not touched. A result that is not won, was
        /// recorded already or is not this day's is refused: false, nothing changes.
        /// </summary>
        public bool Finish(LevelResult result, PlayerProgress progress, EconomyService economy, out LevelReward reward)
        {
            reward = LevelReward.Nothing;
            if (result == null) throw new ArgumentNullException(nameof(result));
            if (!result.Won || result.IsRecorded || !string.Equals(result.LevelId, Day.LevelId, StringComparison.Ordinal)) return false;
            if (progress == null)
            {
                LastWin = DailyWin.NotKept;
                return true;
            }
            DailyLedger ledger = progress.Daily;
            bool won = ledger.IsWon(Day);
            LastWin = won ? DailyWin.Again : ledger.IsBehind(Day) ? DailyWin.Behind : DailyWin.First;
            int before = ledger.Stars(Day);
            string id = progress.IssueResultId(result.LevelId);
            if (LastWin == DailyWin.First && economy != null) reward = economy.RewardDaily(result.LevelId, result.Stars, id);
            ledger.Record(Day, result.Stars, reward.Coins);
            result.Stamp(id, before, Math.Max(before, result.Stars), !won);
            return true;
        }

        public override string ToString() => Puzzle.ToString();
    }

    public enum DailyWin
    {
        None,
        /// <summary>The day's first win.</summary>
        First,
        /// <summary>The day was won before: nothing new but better stars.</summary>
        Again,
        /// <summary>A first win, but of a day before the latest one won: kept, no coins.</summary>
        Behind,
        /// <summary>Played without a save (from the Editor).</summary>
        NotKept,
    }

    /// <summary>The Daily Puzzle's texts (English, as the game's others).</summary>
    public static class DailyTexts
    {
        public const string Button = "Daily Puzzle";
        public const string Preparing = "Preparing today's puzzle...";
        public const string Failed = "Could not prepare it. Tap to try again.";
        public const string Home = "Back to Home";

        /// <summary>The top bar's title: "Daily · Dec 24".</summary>
        public static string Title(DailyDay day) => "Daily · " + day.ShortName;

        /// <summary>"5 h 12 min", "12 min" or "under a minute".</summary>
        public static string Countdown(TimeSpan left)
        {
            int minutes = (int)Math.Ceiling(left.TotalMinutes);
            if (left.TotalMinutes < 1) return "under a minute";
            return minutes >= 60 ? $"{N(minutes / 60)} h {N(minutes % 60)} min" : $"{N(minutes)} min";
        }

        /// <summary>Home's line: "New one in 5 h 12 min (00:00 UTC)", "Solved · next in ..." or that the clock went back.</summary>
        public static string HomeLine(DailyLedger ledger, DailyDay today, TimeSpan left)
        {
            if (ledger != null && ledger.IsWon(today)) return $"Solved · next in {Countdown(left)} (00:00 UTC)";
            if (ledger != null && ledger.IsBehind(today)) return $"{today.ShortName} · you already won {ledger.LastDay.Value.ShortName}";
            return $"{today.ShortName} · next in {Countdown(left)} (00:00 UTC)";
        }

        /// <summary>The won panel: why these stars, then what the win means for the day.</summary>
        public static string WonBody(DailyRun run, LevelResult result)
        {
            string line = DayLine(run);
            return result == null ? line : StarTexts.Explain(result) + "\n" + line;
        }

        static string DayLine(DailyRun run)
        {
            switch (run.LastWin)
            {
                case DailyWin.First: return $"{run.Day.ShortName} solved! A new one at 00:00 UTC.";
                case DailyWin.Again: return $"{run.Day.ShortName} was solved already: no new reward.";
                case DailyWin.Behind: return "An earlier day than your last: no reward.";
                case DailyWin.NotKept: return "Test play: nothing is saved.";
                default: return "";
            }
        }

        static string N(int n) => n.ToString(CultureInfo.InvariantCulture);
    }
}
