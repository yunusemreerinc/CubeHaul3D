using System;
using System.Collections.Generic;
using CubeHaul.Gameplay.Themes;
using CubeHaul.Levels;

namespace CubeHaul.Gameplay.Progress
{
    /// <summary>A level as the catalog lists it.</summary>
    public readonly struct LevelInfo
    {
        public LevelInfo(string levelId, string themeId, string name)
        {
            LevelId = levelId;
            ThemeId = themeId;
            Name = name;
        }

        public string LevelId { get; }
        public string ThemeId { get; }
        public string Name { get; }
    }

    /// <summary>One level of the catalog, with the player's state of it.</summary>
    public readonly struct LevelCatalogEntry
    {
        public LevelCatalogEntry(int index, LevelInfo info, bool locked, bool completed, int next)
        {
            Index = index;
            ThemeId = info.ThemeId;
            LevelId = info.LevelId;
            Name = info.Name;
            IsLocked = locked;
            IsCompleted = completed;
            NextIndex = next;
        }

        /// <summary>Play order, from 0.</summary>
        public int Index { get; }
        /// <summary>The number the player sees, from 1 ("2/10").</summary>
        public int Number => Index + 1;
        public string ThemeId { get; }
        public string LevelId { get; }
        public string Name { get; }
        public bool IsLocked { get; }
        public bool IsCompleted { get; }
        /// <summary>The level after it in play order, or -1 after the last.</summary>
        public int NextIndex { get; }
        public bool IsLast => NextIndex < 0;

        public override string ToString() => $"{Number}. {LevelId} ({ThemeId}){(IsCompleted ? " done" : "")}{(IsLocked ? " locked" : "")}";
    }

    /// <summary>
    /// The game's levels in their published order, with the player's progress on them (Task 19, docs/PROGRESS.md):
    /// theme, id, number, locked, completed, the next level. The order is the level library's, fixed when a version
    /// is published (the levels are baked: nothing is generated from a seed at run time). Progress is held by level id,
    /// so a later version that adds levels keeps it.
    ///
    /// Unlocking: the first level is always open; a level opens when the one before it is completed, and a completed
    /// level stays open. So a level added at the end opens for a player who had finished the old last one, and a level
    /// put in between opens once the level before it is done.
    ///
    /// With themes (Task 20, a <see cref="ThemeLayout"/>), "the one before it" is the one before it in its theme, and a
    /// theme opens once enough levels of the theme before it are completed (<see cref="ThemeDefinition.UnlockAfter"/>;
    /// the first theme is open). Next, browsing and resuming stay within a theme. Engine-free.
    /// </summary>
    public sealed class LevelCatalog
    {
        readonly LevelInfo[] levels;
        readonly Dictionary<string, int> indexById = new Dictionary<string, int>(StringComparer.Ordinal);

        public LevelCatalog(IReadOnlyList<LevelInfo> levelsInOrder, PlayerProgress progress, ThemeLayout layout = null)
        {
            if (levelsInOrder == null) throw new ArgumentNullException(nameof(levelsInOrder));
            levels = new LevelInfo[levelsInOrder.Count];
            for (int i = 0; i < levels.Length; i++)
            {
                LevelInfo info = levelsInOrder[i];
                if (string.IsNullOrEmpty(info.LevelId)) throw new ArgumentException($"level {i} has no id", nameof(levelsInOrder));
                if (indexById.ContainsKey(info.LevelId)) throw new ArgumentException($"level id \"{info.LevelId}\" appears twice", nameof(levelsInOrder));
                indexById[info.LevelId] = i;
                levels[i] = info;
            }
            Progress = progress ?? new PlayerProgress();
            if (layout != null && layout.LevelCount != levels.Length) throw new ArgumentException("the theme layout is for another level list", nameof(layout));
            Layout = layout;
        }

        /// <summary>The catalog of a level repository's levels, in its order.</summary>
        public static LevelCatalog For(LevelRepository repository, PlayerProgress progress, ThemeSet themes = null)
        {
            if (repository == null) throw new ArgumentNullException(nameof(repository));
            var infos = new List<LevelInfo>(repository.Count);
            for (int i = 0; i < repository.Count; i++)
            {
                LevelDefinition d = repository.GetAt(i);
                infos.Add(new LevelInfo(d.LevelId, string.IsNullOrEmpty(d.ThemeId) ? "default" : d.ThemeId, d.Name));
            }
            ThemeLayout layout = null;
            if (themes != null && themes.Count > 0)
            {
                var ids = new List<string>(infos.Count);
                var themeIds = new List<string>(infos.Count);
                foreach (LevelInfo info in infos)
                {
                    ids.Add(info.LevelId);
                    themeIds.Add(info.ThemeId);
                }
                layout = new ThemeLayout(themes, ids, themeIds);
            }
            return new LevelCatalog(infos, progress, layout);
        }

        public PlayerProgress Progress { get; }

        /// <summary>The themes over the levels, or null (one list, Task 19).</summary>
        public ThemeLayout Layout { get; }
        public int Count => levels.Length;

        /// <summary>Every level open (testing and level design; never saved).</summary>
        public bool UnlockAll { get; set; }

        public LevelCatalogEntry this[int index] => Entry(index);

        public LevelCatalogEntry Entry(int index)
        {
            if (index < 0 || index >= levels.Length) throw new ArgumentOutOfRangeException(nameof(index), $"there are {levels.Length} levels");
            LevelInfo info = levels[index];
            if (Layout != null)
            {
                int t = Layout.ThemeOf(index);
                info = new LevelInfo(info.LevelId, t >= 0 ? Layout.Theme(t).ThemeId : info.ThemeId, info.Name);
                return new LevelCatalogEntry(index, info, !IsUnlocked(index), Progress.IsCompleted(info.LevelId), Layout.NextInTheme(index));
            }
            return new LevelCatalogEntry(index, info, !IsUnlocked(index), Progress.IsCompleted(info.LevelId), index + 1 < levels.Length ? index + 1 : -1);
        }

        /// <summary>The level's theme (index into <see cref="Layout"/>), or -1 without themes or for a level left out.</summary>
        public int ThemeOf(int index) => Layout != null ? Layout.ThemeOf(index) : -1;

        /// <summary>Whether a theme is open: the first always; another once the theme before it is open and enough of its levels are completed.</summary>
        public bool IsThemeUnlocked(int theme)
        {
            if (Layout == null || theme < 0 || theme >= Layout.ThemeCount) return false;
            if (UnlockAll || theme == 0 || CompletedIn(theme) > 0) return true;
            int before = theme - 1;
            int needed = Math.Min(Layout.Theme(theme).UnlockAfter, Layout.LevelsOf(before).Count);
            return IsThemeUnlocked(before) && CompletedIn(before) >= needed;
        }

        /// <summary>How many more levels of the theme before it open this theme (0 when open).</summary>
        public int LevelsToUnlock(int theme)
        {
            if (Layout == null || theme <= 0 || IsThemeUnlocked(theme)) return 0;
            int before = theme - 1;
            return Math.Max(1, Math.Min(Layout.Theme(theme).UnlockAfter, Layout.LevelsOf(before).Count) - CompletedIn(before));
        }

        /// <summary>Completed levels of a theme.</summary>
        public int CompletedIn(int theme)
        {
            if (Layout == null || theme < 0 || theme >= Layout.ThemeCount) return 0;
            int n = 0;
            foreach (int i in Layout.LevelsOf(theme))
                if (Progress.IsCompleted(levels[i].LevelId)) n++;
            return n;
        }

        /// <summary>Play index of a level id, or -1 (not in this version).</summary>
        public int IndexOf(string levelId) => levelId != null && indexById.TryGetValue(levelId, out int i) ? i : -1;

        public bool IsUnlocked(int index)
        {
            if (index < 0 || index >= levels.Length) return false;
            if (UnlockAll) return Layout == null || Layout.ThemeOf(index) >= 0;
            if (Layout == null) return index == 0 || Progress.IsCompleted(levels[index].LevelId) || Progress.IsCompleted(levels[index - 1].LevelId);
            int theme = Layout.ThemeOf(index);
            if (theme < 0) return false; // left out of every theme: never playable
            if (Progress.IsCompleted(levels[index].LevelId)) return true;
            if (!IsThemeUnlocked(theme)) return false;
            int before = Layout.PreviousInTheme(index);
            return before < 0 || Progress.IsCompleted(levels[before].LevelId);
        }

        /// <summary>Levels of this version the player has completed.</summary>
        public int CompletedCount
        {
            get
            {
                int n = 0;
                foreach (LevelInfo l in levels)
                    if (Progress.IsCompleted(l.LevelId)) n++;
                return n;
            }
        }

        /// <summary>
        /// The level to open the game on: the selected one if this version has it and it is open; else the first open
        /// level not yet completed; else (everything done) the first level. -1 for an empty catalog.
        /// </summary>
        public int ResumeIndex
        {
            get
            {
                if (levels.Length == 0) return -1;
                int selected = IndexOf(Progress.SelectedLevelId);
                if (selected >= 0 && IsUnlocked(selected)) return selected;
                return FirstToPlay();
            }
        }

        /// <summary>The first open level not yet completed (theme by theme), else the first level.</summary>
        int FirstToPlay()
        {
            if (Layout == null)
            {
                for (int i = 0; i < levels.Length; i++)
                    if (IsUnlocked(i) && !Progress.IsCompleted(levels[i].LevelId)) return i;
                return 0;
            }
            int first = -1;
            for (int t = 0; t < Layout.ThemeCount; t++)
                foreach (int i in Layout.LevelsOf(t))
                {
                    if (first < 0) first = i;
                    if (IsUnlocked(i) && !Progress.IsCompleted(levels[i].LevelId)) return i;
                }
            return first >= 0 ? first : 0;
        }

        /// <summary>The level to open a theme on: its first open level not yet completed, else its first; -1 for a locked or empty theme.</summary>
        public int ResumeIndexIn(int theme)
        {
            if (Layout == null || !IsThemeUnlocked(theme) || Layout.LevelsOf(theme).Count == 0) return -1;
            int selected = IndexOf(Progress.SelectedLevelId);
            if (selected >= 0 && Layout.ThemeOf(selected) == theme && IsUnlocked(selected)) return selected;
            foreach (int i in Layout.LevelsOf(theme))
                if (IsUnlocked(i) && !Progress.IsCompleted(levels[i].LevelId)) return i;
            return Layout.LevelsOf(theme)[0];
        }

        /// <summary>Records the level the player is on; true if that changed the progress.</summary>
        public bool Select(int index)
        {
            if (index < 0 || index >= levels.Length) return false;
            string id = levels[index].LevelId;
            if (string.Equals(Progress.SelectedLevelId, id, StringComparison.Ordinal)) return false;
            Progress.SelectedLevelId = id;
            return true;
        }

        /// <summary>
        /// The level is won: it is completed, the next one opens and becomes the selected level (after the last level,
        /// the first), so the game reopens where the player goes on. Returns that next index.
        /// </summary>
        public int Complete(int index)
        {
            if (index < 0 || index >= levels.Length) throw new ArgumentOutOfRangeException(nameof(index));
            Progress.MarkCompleted(levels[index].LevelId);
            if (Layout != null && Layout.ThemeOf(index) >= 0)
            {
                // The next level of the theme; after its last, the first level still to play (often in the theme just opened).
                int after = Layout.NextInTheme(index);
                Progress.SelectedLevelId = levels[after >= 0 ? after : FirstToPlay()].LevelId;
                return after >= 0 ? after : Layout.LevelsOf(Layout.ThemeOf(index))[0];
            }
            int next = index + 1 < levels.Length ? index + 1 : 0;
            Progress.SelectedLevelId = levels[next].LevelId;
            return next;
        }

        /// <summary>
        /// The top bar's previous / next: the nearest open level <paramref name="step"/> (+1 or -1) away, going round
        /// the list; <paramref name="from"/> itself if no other level is open.
        /// </summary>
        public int Browse(int from, int step)
        {
            if (levels.Length == 0) return -1;
            int dir = step < 0 ? -1 : 1;
            if (Layout != null && Layout.ThemeOf(from) >= 0)
            {
                IReadOnlyList<int> list = Layout.LevelsOf(Layout.ThemeOf(from));
                int at = Layout.PositionOf(from);
                for (int k = 1; k < list.Count; k++)
                {
                    int i = list[((at + dir * k) % list.Count + list.Count) % list.Count];
                    if (IsUnlocked(i)) return i;
                }
                return from;
            }
            for (int k = 1; k < levels.Length; k++)
            {
                int i = ((from + dir * k) % levels.Length + levels.Length) % levels.Length;
                if (IsUnlocked(i)) return i;
            }
            return from;
        }

        /// <summary>The level ids of this catalog, in order.</summary>
        public IEnumerable<string> LevelIds
        {
            get
            {
                foreach (LevelInfo l in levels) yield return l.LevelId;
            }
        }
    }
}
