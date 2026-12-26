using System;
using System.Collections.Generic;

namespace CubeHaul.Gameplay.Daily
{
    /// <summary>A day won (Task 51): its best stars and the coins its first win paid.</summary>
    public readonly struct DailyRecord
    {
        public DailyRecord(DailyDay day, int stars, int coins)
        {
            Day = day;
            Stars = stars;
            Coins = coins;
        }

        public DailyDay Day { get; }
        /// <summary>1 to 3.</summary>
        public int Stars { get; }
        /// <summary>Coins paid for the day, once (0: the economy was off, or the day was not a new one).</summary>
        public int Coins { get; }
    }

    /// <summary>
    /// The daily puzzles won (Task 51, docs/DAILY.md), kept in the save (schema 6) apart from the levels: no level is
    /// completed, starred, opened or counted by a day. A day pays only the first time it is won, and only when it is later
    /// than every day won before (<see cref="LastDay"/>): playing a day again or turning the device's clock back pays
    /// nothing, while a day never played costs nothing. The clock is the device's and nothing checks it (there is no
    /// server): turned forward it opens, and pays, a later day. Engine-free.
    /// </summary>
    public sealed class DailyLedger
    {
        /// <summary>The latest days kept; older ones are let go. They can never pay again, being before <see cref="LastDay"/>.</summary>
        public const int MaxDays = 400;

        readonly List<DailyRecord> days = new List<DailyRecord>(); // by day

        /// <summary>The days won, earliest first.</summary>
        public IReadOnlyList<DailyRecord> Days => days;
        /// <summary>The latest day won, or null.</summary>
        public DailyDay? LastDay => days.Count > 0 ? days[days.Count - 1].Day : (DailyDay?)null;

        public bool IsWon(DailyDay day) => Find(day) >= 0;

        /// <summary>The day's best stars, 0 if it was not won.</summary>
        public int Stars(DailyDay day)
        {
            int i = Find(day);
            return i >= 0 ? days[i].Stars : 0;
        }

        /// <summary>Winning this day now would pay: later than every day won.</summary>
        public bool CanPay(DailyDay day) => !(LastDay is DailyDay last) || day > last;

        /// <summary>Before the latest day won: the device's clock was turned back (or an older puzzle was still open).</summary>
        public bool IsBehind(DailyDay day) => LastDay is DailyDay last && day < last;

        /// <summary>
        /// Records a win of the day. A day won before keeps its coins and its better stars; <paramref name="coins"/> counts
        /// for the first win only. False when the day was won already.
        /// </summary>
        public bool Record(DailyDay day, int stars, int coins)
        {
            if (stars < 1 || stars > 3) throw new ArgumentOutOfRangeException(nameof(stars), "1 to 3 stars");
            if (coins < 0) throw new ArgumentOutOfRangeException(nameof(coins));
            int i = Find(day);
            if (i >= 0)
            {
                if (stars > days[i].Stars) days[i] = new DailyRecord(day, stars, days[i].Coins);
                return false;
            }
            days.Insert(~i, new DailyRecord(day, stars, coins));
            if (days.Count > MaxDays) days.RemoveAt(0);
            return true;
        }

        /// <summary>The day's place, or the complement of where it would go.</summary>
        int Find(DailyDay day)
        {
            int low = 0, high = days.Count - 1;
            while (low <= high)
            {
                int mid = (low + high) / 2, c = days[mid].Day.CompareTo(day);
                if (c == 0) return mid;
                if (c < 0) low = mid + 1;
                else high = mid - 1;
            }
            return ~low;
        }

        public DailyLedger Clone()
        {
            var copy = new DailyLedger();
            copy.days.AddRange(days);
            return copy;
        }

        public bool ContentEquals(DailyLedger other)
        {
            if (other == null || days.Count != other.days.Count) return false;
            for (int i = 0; i < days.Count; i++)
                if (days[i].Day != other.days[i].Day || days[i].Stars != other.days[i].Stars || days[i].Coins != other.days[i].Coins) return false;
            return true;
        }

        public override string ToString() => days.Count == 0 ? "no daily puzzles" : $"{days.Count} daily puzzles, last {LastDay}";
    }
}
