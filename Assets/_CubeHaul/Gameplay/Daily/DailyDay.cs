using System;
using System.Globalization;

namespace CubeHaul.Gameplay.Daily
{
    /// <summary>
    /// A day of the Daily Puzzle (Task 51, docs/DAILY.md): a date of the UTC calendar, the same everywhere whatever the
    /// device's time zone. It starts and ends at 00:00 UTC. The device's clock says which day it is (there is no server),
    /// so a day is a name, not a proof of the date. Engine-free.
    /// </summary>
    public readonly struct DailyDay : IEquatable<DailyDay>, IComparable<DailyDay>
    {
        public const string IdFormat = "yyyy-MM-dd";
        /// <summary>The daily levels' ids: "daily-2026-12-24". No level of the game starts with it (a test checks).</summary>
        public const string LevelIdPrefix = "daily-";

        /// <summary>Days since 0001-01-01.</summary>
        public int Number { get; }

        public DailyDay(int number)
        {
            if (number < 0 || number > DateTime.MaxValue.Ticks / TimeSpan.TicksPerDay) throw new ArgumentOutOfRangeException(nameof(number));
            Number = number;
        }

        /// <summary>The UTC day of a moment: a local time is converted first; one of no stated kind counts as UTC.</summary>
        public static DailyDay Of(DateTime moment) => new DailyDay((int)(ToUtc(moment).Ticks / TimeSpan.TicksPerDay));

        static DateTime ToUtc(DateTime moment) => moment.Kind == DateTimeKind.Local ? moment.ToUniversalTime() : moment;

        /// <summary>Reads "2026-12-24"; false for anything else (another format, a date that does not exist).</summary>
        public static bool TryParse(string id, out DailyDay day)
        {
            day = default;
            if (!DateTime.TryParseExact(id, IdFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date)) return false;
            day = Of(date);
            return true;
        }

        /// <summary>00:00 UTC of the day.</summary>
        public DateTime StartUtc => new DateTime(Number * TimeSpan.TicksPerDay, DateTimeKind.Utc);

        /// <summary>"2026-12-24".</summary>
        public string Id => StartUtc.ToString(IdFormat, CultureInfo.InvariantCulture);

        /// <summary>"daily-2026-12-24".</summary>
        public string LevelId => LevelIdPrefix + Id;

        /// <summary>"Dec 24".</summary>
        public string ShortName => StartUtc.ToString("MMM d", CultureInfo.InvariantCulture);

        /// <summary>The time from a moment to the next UTC midnight (more than 0, at most a day).</summary>
        public static TimeSpan UntilNext(DateTime moment)
        {
            long into = ToUtc(moment).Ticks % TimeSpan.TicksPerDay;
            return new TimeSpan(TimeSpan.TicksPerDay - into);
        }

        public bool Equals(DailyDay other) => Number == other.Number;
        public override bool Equals(object obj) => obj is DailyDay d && Equals(d);
        public override int GetHashCode() => Number;
        public int CompareTo(DailyDay other) => Number.CompareTo(other.Number);
        public static bool operator ==(DailyDay a, DailyDay b) => a.Number == b.Number;
        public static bool operator !=(DailyDay a, DailyDay b) => a.Number != b.Number;
        public static bool operator <(DailyDay a, DailyDay b) => a.Number < b.Number;
        public static bool operator >(DailyDay a, DailyDay b) => a.Number > b.Number;
        public static bool operator <=(DailyDay a, DailyDay b) => a.Number <= b.Number;
        public static bool operator >=(DailyDay a, DailyDay b) => a.Number >= b.Number;
        public override string ToString() => Id;
    }
}
