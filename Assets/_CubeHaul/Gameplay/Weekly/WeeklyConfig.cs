using System;
using System.Collections.Generic;
using System.Globalization;
using CubeHaul.Gameplay.Achievements;
using CubeHaul.Gameplay.Daily;
using CubeHaul.Gameplay.Economy;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Levels.Generation;
using CubeHaul.Levels.Json;

namespace CubeHaul.Gameplay.Weekly
{
    /// <summary>What a weekly task counts: levels won during the week, each once (docs/WEEKLY.md §3).</summary>
    public enum WeeklyKind
    {
        /// <summary>Different levels; a level's difficulties count once.</summary>
        Levels,
        /// <summary>Different themes with a level won in them.</summary>
        Themes,
        /// <summary>Different levels won without any booster.</summary>
        PerfectLevels,
    }

    /// <summary>One task: what it counts, how many and its coins. A week keeps its own copy in the save. Immutable. Engine-free.</summary>
    public sealed class WeeklyTask
    {
        public const int MaxTarget = 1000;

        public WeeklyTask(string id, WeeklyKind kind, int target, int coins)
        {
            if (!AchievementCatalog.IsValidId(id)) throw new ArgumentException($"\"{id}\" is not a task id (a-z, 0-9 and '-')", nameof(id));
            if (target < 1 || target > MaxTarget) throw new ArgumentOutOfRangeException(nameof(target), $"1 to {MaxTarget}");
            if (coins < 1 || coins > EconomyConfig.MaxAmount) throw new ArgumentOutOfRangeException(nameof(coins), $"1 to {EconomyConfig.MaxAmount}");
            KindName(kind);
            Id = id;
            Kind = kind;
            Target = target;
            Coins = coins;
        }

        public string Id { get; }
        public WeeklyKind Kind { get; }
        public int Target { get; }
        public int Coins { get; }

        /// <summary>The id of its one reward in a week, "weekly-2026-W52-levels-3": the source of its coin transaction.</summary>
        public string GrantIdFor(IsoWeek week) => WeeklyState.GrantPrefix + week.Id + "-" + Id;

        public static string KindName(WeeklyKind kind)
        {
            switch (kind)
            {
                case WeeklyKind.Levels: return "levels";
                case WeeklyKind.Themes: return "themes";
                case WeeklyKind.PerfectLevels: return "perfect-levels";
                default: throw new ArgumentOutOfRangeException(nameof(kind));
            }
        }

        public static bool TryKind(string name, out WeeklyKind kind)
        {
            foreach (WeeklyKind k in (WeeklyKind[])Enum.GetValues(typeof(WeeklyKind)))
                if (KindName(k) == name)
                {
                    kind = k;
                    return true;
                }
            kind = WeeklyKind.Levels;
            return false;
        }

        public bool ContentEquals(WeeklyTask other) =>
            other != null && Id == other.Id && Kind == other.Kind && Target == other.Target && Coins == other.Coins;

        public override string ToString() => $"{Id} ({KindName(Kind)} {Target}, {Coins} coins)";
    }

    /// <summary>
    /// What the player can play now, for choosing tasks they can finish: the levels of the open themes (in an open theme
    /// each win opens the next level) and how many themes those are. Locked themes and levels in no theme do not count.
    /// </summary>
    public readonly struct WeeklyAccess
    {
        public WeeklyAccess(int levels, int themes)
        {
            Levels = levels;
            Themes = themes;
        }

        public int Levels { get; }
        public int Themes { get; }

        /// <summary>A task of this kind and target can be done with it. Won levels can be won again, so a finished game still can.</summary>
        public bool Allows(WeeklyTask task) => task.Target <= (task.Kind == WeeklyKind.Themes ? Themes : Levels);

        public static WeeklyAccess From(LevelCatalog catalog)
        {
            if (catalog == null) throw new ArgumentNullException(nameof(catalog));
            if (catalog.Layout == null) return new WeeklyAccess(catalog.Count, 0);
            bool all = catalog.UnlockAll;
            catalog.UnlockAll = false; // a testing switch, never saved: the week's tasks are
            try
            {
                int levels = 0, themes = 0;
                for (int t = 0; t < catalog.Layout.ThemeCount; t++)
                {
                    int n = catalog.Layout.LevelsOf(t).Count;
                    if (n == 0 || !catalog.IsThemeUnlocked(t)) continue;
                    levels += n;
                    themes++;
                }
                return new WeeklyAccess(levels, themes);
            }
            finally
            {
                catalog.UnlockAll = all;
            }
        }
    }

    /// <summary>
    /// The tasks a week's are chosen from (weekly.json) and how many a week has. The week's id seeds the order; the first
    /// tasks the player can finish are taken, one of each kind. With too little open there are fewer. Immutable. Engine-free.
    /// </summary>
    public sealed class WeeklyConfig
    {
        public const string Format = "cubehaul.weekly";
        public const int SchemaVersion = 1;
        /// <summary>Goes up when the same week, pool and access would give other tasks.</summary>
        public const int Algorithm = 1;
        public const int MaxTasks = 3;

        static readonly string[] Fields = { "id", "kind", "target", "coins" };

        readonly List<WeeklyTask> pool = new List<WeeklyTask>();

        public WeeklyConfig(int count, IEnumerable<WeeklyTask> tasks)
        {
            if (count < 1 || count > MaxTasks) throw new ArgumentOutOfRangeException(nameof(count), $"1 to {MaxTasks}");
            if (tasks == null) throw new ArgumentNullException(nameof(tasks));
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (WeeklyTask t in tasks)
            {
                if (t == null || !seen.Add(t.Id)) throw new ArgumentException(t == null ? "a null task" : $"task \"{t.Id}\" twice", nameof(tasks));
                pool.Add(t);
            }
            if (pool.Count == 0) throw new ArgumentException("no tasks", nameof(tasks));
            Count = count;
        }

        /// <summary>The most tasks a week has.</summary>
        public int Count { get; }
        public IReadOnlyList<WeeklyTask> Pool => pool;

        /// <summary>The week's tasks: the same for the same week, pool and access on every device. Empty when none can be done.</summary>
        public IReadOnlyList<WeeklyTask> Choose(IsoWeek week, WeeklyAccess access)
        {
            var order = new List<WeeklyTask>(pool);
            var rng = new Mulberry32(DailyAlgorithm.Fnv($"{Format}|v{Algorithm.ToString(CultureInfo.InvariantCulture)}|{week.Id}"));
            for (int i = order.Count - 1; i > 0; i--)
            {
                int j = rng.NextIndex(i + 1);
                (order[i], order[j]) = (order[j], order[i]);
            }
            var chosen = new List<WeeklyTask>();
            foreach (WeeklyTask t in order)
            {
                if (chosen.Count == Count) break;
                if (access.Allows(t) && !chosen.Exists(c => c.Kind == t.Kind)) chosen.Add(t);
            }
            return chosen;
        }

        /// <summary>
        /// Reads weekly.json:
        /// <code>
        /// { "format": "cubehaul.weekly", "schemaVersion": 1, "tasks": 3,
        ///   "pool": [ { "id": "levels-3", "kind": "levels", "target": 3, "coins": 30 } ] }
        /// </code>
        /// Kinds: levels, themes, perfect-levels. A file with problems is not used (null).
        /// </summary>
        public static WeeklyConfig Read(string text, out IReadOnlyList<string> problems)
        {
            var issues = new List<string>();
            problems = issues;
            try
            {
                JsonValue root = JsonParser.Parse(text ?? "");
                if (!root.IsObject || StringOf(root, "format") != Format) throw new FormatException("not a CubeHaul weekly file");
                foreach (KeyValuePair<string, JsonValue> m in root.Members)
                    if (m.Key != "format" && m.Key != "schemaVersion" && m.Key != "tasks" && m.Key != "pool") issues.Add($"unknown field \"{m.Key}\"");
                IntOf(root, "schemaVersion", SchemaVersion, SchemaVersion);
                int count = IntOf(root, "tasks", 1, MaxTasks);
                JsonValue list = root.Get("pool");
                if (list == null || !list.IsArray) throw new FormatException("no pool list");
                var tasks = new List<WeeklyTask>();
                foreach (JsonValue o in list.Items)
                {
                    if (!o.IsObject) throw new FormatException("a task is not an object");
                    foreach (KeyValuePair<string, JsonValue> m in o.Members)
                        if (Array.IndexOf(Fields, m.Key) < 0) issues.Add($"a task has the unknown field \"{m.Key}\"");
                    if (!WeeklyTask.TryKind(StringOf(o, "kind"), out WeeklyKind kind)) throw new FormatException($"unknown kind \"{StringOf(o, "kind")}\"");
                    tasks.Add(new WeeklyTask(StringOf(o, "id"), kind, IntOf(o, "target", 1, WeeklyTask.MaxTarget), IntOf(o, "coins", 1, EconomyConfig.MaxAmount)));
                }
                var config = new WeeklyConfig(count, tasks);
                return issues.Count == 0 ? config : null;
            }
            catch (Exception e)
            {
                issues.Add(e.Message);
                return null;
            }
        }

        static string StringOf(JsonValue o, string key)
        {
            JsonValue v = o.Get(key);
            return v != null && v.Kind == JsonKind.String ? v.String : null;
        }

        static int IntOf(JsonValue o, string key, int min, int max)
        {
            JsonValue v = o.Get(key);
            if (v != null && v.IsInteger && v.Number >= min && v.Number <= max) return (int)v.Number;
            throw new FormatException($"{key} must be {min} to {max}");
        }
    }
}
