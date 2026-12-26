using System;
using System.Collections.Generic;
using System.Linq;

namespace CubeHaul.Gameplay.Weekly
{
    /// <summary>A finished task of an earlier week whose coins were not collected: kept until they are.</summary>
    public readonly struct WeeklyOwed
    {
        public WeeklyOwed(string grantId, int coins)
        {
            GrantId = grantId;
            Coins = coins;
        }

        public string GrantId { get; }
        public int Coins { get; }
    }

    /// <summary>
    /// The weekly tasks as the save keeps them (Task 54, docs/WEEKLY.md; schema 9): the latest week, its tasks as they were
    /// chosen, which are collected, what was won in it (level, theme and perfect level ids, each once), and rewards owed
    /// from earlier weeks. How far a task is, is the size of its set, so the same win told twice changes nothing. The week
    /// only goes forward. Engine-free.
    /// </summary>
    public sealed class WeeklyState
    {
        public const string GrantPrefix = "weekly-";

        readonly List<WeeklyTask> tasks = new List<WeeklyTask>();
        readonly HashSet<string> claimed = new HashSet<string>(StringComparer.Ordinal);
        readonly List<string> levels = new List<string>();
        readonly List<string> themes = new List<string>();
        readonly List<string> perfect = new List<string>();
        readonly List<WeeklyOwed> owed = new List<WeeklyOwed>();

        /// <summary>The week the tasks are for, or null before the first.</summary>
        public IsoWeek? Week { get; private set; }
        public IReadOnlyList<WeeklyTask> Tasks => tasks;
        /// <summary>The levels won in the week, a level with difficulties by its own id.</summary>
        public IReadOnlyList<string> Levels => levels;
        /// <summary>The themes of those levels.</summary>
        public IReadOnlyList<string> Themes => themes;
        /// <summary>Those won without a booster.</summary>
        public IReadOnlyList<string> Perfect => perfect;
        /// <summary>Rewards of earlier weeks, oldest first.</summary>
        public IReadOnlyList<WeeklyOwed> Owed => owed;

        public bool IsClaimed(WeeklyTask task) => claimed.Contains(task.Id);
        public int Count(WeeklyTask task) => task.Kind == WeeklyKind.Levels ? levels.Count : task.Kind == WeeklyKind.Themes ? themes.Count : perfect.Count;
        public bool IsDone(WeeklyTask task) => Count(task) >= task.Target;

        /// <summary>
        /// A later week: finished tasks not collected become owed, the rest of the old week is let go. The week it is in
        /// again, with no tasks yet: the tasks are set.
        /// </summary>
        internal void Begin(IsoWeek week, IReadOnlyList<WeeklyTask> chosen)
        {
            if (Week is IsoWeek before)
            {
                if (week < before || (week == before && tasks.Count > 0)) throw new InvalidOperationException($"{week} is not after {before}");
                if (week > before)
                {
                    foreach (WeeklyTask t in tasks)
                        if (IsDone(t) && !IsClaimed(t)) owed.Add(new WeeklyOwed(t.GrantIdFor(before), t.Coins));
                    tasks.Clear();
                    claimed.Clear();
                    levels.Clear();
                    themes.Clear();
                    perfect.Clear();
                }
            }
            Week = week;
            tasks.AddRange(chosen);
        }

        /// <summary>A level won in the week. False when it changes nothing (won in it before).</summary>
        internal bool Record(string levelId, string themeId, bool noBooster)
        {
            if (string.IsNullOrEmpty(levelId)) throw new ArgumentException("no level id", nameof(levelId));
            bool changed = Add(levels, levelId);
            if (!string.IsNullOrEmpty(themeId)) changed |= Add(themes, themeId);
            if (noBooster) changed |= Add(perfect, levelId);
            return changed;
        }

        static bool Add(List<string> list, string id)
        {
            if (list.Contains(id)) return false;
            list.Add(id);
            return true;
        }

        internal void MarkClaimed(WeeklyTask task) => claimed.Add(task.Id);
        internal void RemoveOwed(string grantId) => owed.RemoveAll(o => o.GrantId == grantId);

        /// <summary>
        /// The state read from a save, or null with the problem when its parts do not belong together: without a week
        /// nothing else; no id twice; a perfect level was won; only a finished task is collected; what is owed is from an
        /// earlier week.
        /// </summary>
        public static WeeklyState Restore(IsoWeek? week, IReadOnlyList<WeeklyTask> tasks, IReadOnlyCollection<string> claimed, IReadOnlyList<string> levels,
            IReadOnlyList<string> themes, IReadOnlyList<string> perfect, IReadOnlyList<WeeklyOwed> owed, out string problem)
        {
            var s = new WeeklyState { Week = week };
            s.tasks.AddRange(tasks);
            s.claimed.UnionWith(claimed);
            s.levels.AddRange(levels);
            s.themes.AddRange(themes);
            s.perfect.AddRange(perfect);
            s.owed.AddRange(owed);
            problem = s.Problem();
            return problem == null ? s : null;
        }

        string Problem()
        {
            if (Week == null) return tasks.Count + levels.Count + themes.Count + perfect.Count + owed.Count > 0 ? "weekly has no week" : null;
            if (Twice(tasks.Select(t => t.Id)) || Twice(levels) || Twice(themes) || Twice(perfect) || Twice(owed.Select(o => o.GrantId))) return "a weekly id is listed twice";
            if (perfect.Exists(p => !levels.Contains(p))) return "a weekly perfect level was not won";
            if (tasks.Exists(t => IsClaimed(t) && !IsDone(t))) return "a weekly task is collected but not finished";
            foreach (WeeklyOwed o in owed)
            {
                const int WeekLength = 8;
                int start = GrantPrefix.Length;
                if (o.Coins < 1 || o.GrantId.Length <= start + WeekLength + 1 || !o.GrantId.StartsWith(GrantPrefix, StringComparison.Ordinal) || o.GrantId[start + WeekLength] != '-' ||
                    !IsoWeek.TryParse(o.GrantId.Substring(start, WeekLength), out IsoWeek of) || of >= Week.Value) return $"\"{o.GrantId}\" is not a reward of an earlier week";
            }
            return null;
        }

        static bool Twice(IEnumerable<string> ids)
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            return ids.Any(id => !seen.Add(id));
        }

        public WeeklyState Clone() => Restore(Week, tasks, claimed, levels, themes, perfect, owed, out _);

        public bool ContentEquals(WeeklyState other)
        {
            if (other == null || Week != other.Week || tasks.Count != other.tasks.Count || !claimed.SetEquals(other.claimed) || !levels.SequenceEqual(other.levels) ||
                !themes.SequenceEqual(other.themes) || !perfect.SequenceEqual(other.perfect) || owed.Count != other.owed.Count) return false;
            for (int i = 0; i < tasks.Count; i++)
                if (!tasks[i].ContentEquals(other.tasks[i])) return false;
            for (int i = 0; i < owed.Count; i++)
                if (owed[i].GrantId != other.owed[i].GrantId || owed[i].Coins != other.owed[i].Coins) return false;
            return true;
        }

        public override string ToString() => Week is IsoWeek w ? $"week {w}, {tasks.Count} tasks, {levels.Count} levels, {owed.Count} owed" : "no weekly tasks";
    }
}
