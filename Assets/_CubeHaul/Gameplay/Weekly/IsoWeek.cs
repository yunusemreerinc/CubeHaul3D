using System;
using System.Globalization;
using CubeHaul.Gameplay.Daily;

namespace CubeHaul.Gameplay.Weekly
{
    /// <summary>
    /// A week of the ISO 8601 calendar (Task 54, docs/WEEKLY.md), the same everywhere: from Monday 00:00 UTC to the next.
    /// It belongs to the year its Thursday is in, so Dec 29 may be in week 1 of the next year and Jan 1 in week 53 of the
    /// one before. The device's clock says which week it is, as for the Daily Puzzle (<see cref="DailyDay"/>). Engine-free.
    /// </summary>
    public readonly struct IsoWeek : IEquatable<IsoWeek>, IComparable<IsoWeek>
    {
        const int Days = 7;
        // The last week that ends inside the calendar DateTime has.
        const int MaxNumber = (int)(3155378975999999999L / TimeSpan.TicksPerDay) / Days - 1;

        /// <summary>Weeks since the one of 0001-01-01, a Monday.</summary>
        public int Number { get; }

        public IsoWeek(int number)
        {
            if (number < 0 || number > MaxNumber) throw new ArgumentOutOfRangeException(nameof(number));
            Number = number;
        }

        public static IsoWeek Of(DailyDay day) => new IsoWeek(Math.Min(day.Number / Days, MaxNumber));

        /// <summary>The week of a moment, in UTC (<see cref="DailyDay.Of"/>).</summary>
        public static IsoWeek Of(DateTime moment) => Of(DailyDay.Of(moment));

        /// <summary>Its Monday.</summary>
        public DailyDay FirstDay => new DailyDay(Number * Days);
        /// <summary>The next week's Monday: this one ends at its 00:00 UTC.</summary>
        public DailyDay EndDay => new DailyDay((Number + 1) * Days);

        DateTime Thursday => new DailyDay(Number * Days + 3).StartUtc;
        /// <summary>The ISO year, its Thursday's.</summary>
        public int Year => Thursday.Year;
        /// <summary>1 to 52, or 53 in a long year.</summary>
        public int Week => (Thursday.DayOfYear - 1) / Days + 1;

        /// <summary>"2026-W53".</summary>
        public string Id => Year.ToString("D4", CultureInfo.InvariantCulture) + "-W" + Week.ToString("D2", CultureInfo.InvariantCulture);

        /// <summary>Reads "2026-W53"; false for anything else (another format, a week 53 of a year without one).</summary>
        public static bool TryParse(string id, out IsoWeek week)
        {
            week = default;
            if (id == null || id.Length != 8 || id[4] != '-' || id[5] != 'W') return false;
            if (!int.TryParse(id.Substring(0, 4), NumberStyles.None, CultureInfo.InvariantCulture, out int year) || year < 1) return false;
            if (!int.TryParse(id.Substring(6), NumberStyles.None, CultureInfo.InvariantCulture, out int n) || n < 1 || n > 53) return false;
            // January 4 is always in week 1.
            int number = DailyDay.Of(new DateTime(year, 1, 4)).Number / Days + n - 1;
            if (number > MaxNumber) return false;
            week = new IsoWeek(number);
            return week.Id == id;
        }

        public bool Equals(IsoWeek other) => Number == other.Number;
        public override bool Equals(object obj) => obj is IsoWeek w && Equals(w);
        public override int GetHashCode() => Number;
        public int CompareTo(IsoWeek other) => Number.CompareTo(other.Number);
        public static bool operator ==(IsoWeek a, IsoWeek b) => a.Number == b.Number;
        public static bool operator !=(IsoWeek a, IsoWeek b) => a.Number != b.Number;
        public static bool operator <(IsoWeek a, IsoWeek b) => a.Number < b.Number;
        public static bool operator >(IsoWeek a, IsoWeek b) => a.Number > b.Number;
        public static bool operator <=(IsoWeek a, IsoWeek b) => a.Number <= b.Number;
        public static bool operator >=(IsoWeek a, IsoWeek b) => a.Number >= b.Number;
        public override string ToString() => Id;
    }
}
