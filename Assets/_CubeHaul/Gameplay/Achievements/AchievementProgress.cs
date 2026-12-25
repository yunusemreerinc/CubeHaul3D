using System;
using System.Collections.Generic;
using CubeHaul.Gameplay.Progress;

namespace CubeHaul.Gameplay.Achievements
{
    /// <summary>An achievement the player has, as the save keeps it.</summary>
    public readonly struct AchievementRecord
    {
        public AchievementRecord(string id, int version, bool paid)
        {
            Id = id;
            Version = version;
            Paid = paid;
        }

        public string Id { get; }
        /// <summary>The definition's version when it was unlocked.</summary>
        public int Version { get; }
        /// <summary>Its coins were given (or it had none); false: still owed.</summary>
        public bool Paid { get; }
    }

    /// <summary>
    /// The achievements unlocked (Task 53, docs/ACHIEVEMENTS.md; save schema 8), in the order they were. One is unlocked
    /// once and paid once, and never locked again. Ids this version does not know are kept. How far the others are is not
    /// kept here: it is counted from the levels won (<see cref="AchievementFacts"/>). Engine-free.
    /// </summary>
    public sealed class AchievementLedger
    {
        readonly List<AchievementRecord> records = new List<AchievementRecord>();
        readonly Dictionary<string, int> indexOf = new Dictionary<string, int>(StringComparer.Ordinal);

        public IReadOnlyList<AchievementRecord> Records => records;

        public bool IsUnlocked(string id) => id != null && indexOf.ContainsKey(id);

        /// <summary>Unlocked, with its coins still to be given.</summary>
        public bool IsOwed(string id) => id != null && indexOf.TryGetValue(id, out int i) && !records[i].Paid;

        /// <summary>Unlocks an achievement; false, and nothing changes, when it already is.</summary>
        public bool Unlock(string id, int version, bool paid)
        {
            if (!AchievementCatalog.IsValidId(id)) throw new ArgumentException($"\"{id}\" is not an achievement id", nameof(id));
            if (version < 1) throw new ArgumentOutOfRangeException(nameof(version), "1 or more");
            if (indexOf.ContainsKey(id)) return false;
            indexOf[id] = records.Count;
            records.Add(new AchievementRecord(id, version, paid));
            return true;
        }

        internal void MarkPaid(string id)
        {
            int i = indexOf[id];
            records[i] = new AchievementRecord(id, records[i].Version, true);
        }

        public AchievementLedger Clone()
        {
            var copy = new AchievementLedger();
            foreach (AchievementRecord r in records) copy.Unlock(r.Id, r.Version, r.Paid);
            return copy;
        }

        public bool ContentEquals(AchievementLedger other)
        {
            if (other == null || other.records.Count != records.Count) return false;
            for (int i = 0; i < records.Count; i++)
            {
                AchievementRecord a = records[i], b = other.records[i];
                if (a.Id != b.Id || a.Version != b.Version || a.Paid != b.Paid) return false;
            }
            return true;
        }

        public override string ToString() => $"{records.Count} achievements";
    }

    /// <summary>
    /// The counts achievements are measured on, taken from the lasting results alone: the levels completed and their best
    /// stars. So a restart, an undo, a lost try, a replay or the same win reported twice cannot raise them, and an older
    /// save has its due at once. Daily puzzles, bosses, the tutorial and test levels are not levels of the catalog and do
    /// not count. A level won before stars were measured counts as won, never as won with 3 stars. Engine-free.
    /// </summary>
    public readonly struct AchievementFacts
    {
        public AchievementFacts(int levels, int themes, int cubes, int perfectLevels)
        {
            Levels = levels;
            Themes = themes;
            Cubes = cubes;
            PerfectLevels = perfectLevels;
        }

        public int Levels { get; }
        public int Themes { get; }
        public int Cubes { get; }
        public int PerfectLevels { get; }

        public int Of(AchievementKind kind)
        {
            switch (kind)
            {
                case AchievementKind.Levels: return Levels;
                case AchievementKind.Themes: return Themes;
                case AchievementKind.Cubes: return Cubes;
                case AchievementKind.PerfectLevels: return PerfectLevels;
                default: throw new ArgumentOutOfRangeException(nameof(kind));
            }
        }

        /// <param name="cubesOf">The cubes of a level, by its place in the catalog: a win collects them all.</param>
        public static AchievementFacts From(LevelCatalog catalog, Func<int, int> cubesOf)
        {
            if (catalog == null) throw new ArgumentNullException(nameof(catalog));
            if (cubesOf == null) throw new ArgumentNullException(nameof(cubesOf));
            var won = new HashSet<int>();
            var perfect = new HashSet<int>();
            long cubes = 0;
            foreach (string id in catalog.Progress.CompletedLevelIds)
            {
                int index = catalog.IndexOf(id);
                if (index < 0) continue; // a boss, or a level this version does not have
                int level = catalog.Layout != null ? catalog.Layout.BaseOf(index) : index;
                won.Add(level);
                if (catalog.Progress.MeasuredStars(id) >= StarRules.MaxStars) perfect.Add(level);
                cubes += cubesOf(index);
            }
            int themes = 0;
            for (int t = 0; catalog.Layout != null && t < catalog.Layout.ThemeCount; t++)
            {
                int count = catalog.Layout.LevelsOf(t).Count;
                if (count > 0 && catalog.CompletedIn(t) == count) themes++;
            }
            return new AchievementFacts(won.Count, themes, (int)Math.Min(cubes, int.MaxValue), perfect.Count);
        }
    }
}
