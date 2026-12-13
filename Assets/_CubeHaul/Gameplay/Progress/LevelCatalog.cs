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
        public LevelCatalogEntry(int index, LevelInfo info, bool locked, bool completed, int next, int bestStars = 0, bool legacy = false)
        {
            BestStars = bestStars;
            IsLegacy = legacy;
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
        /// <summary>Best stars (Task 36): 0 not won, 1 to 3; a level won before stars were measured shows 1 (<see cref="IsLegacy"/>).</summary>
        public int BestStars { get; }
        /// <summary>Won before stars were measured, not won since: its 1 star is a stand-in, not a measure.</summary>
        public bool IsLegacy { get; }

        public override string ToString() => $"{Number}. {LevelId} ({ThemeId}){(IsCompleted ? " done" : "")}{(BestStars > 0 ? $" {BestStars}★" : "")}{(IsLocked ? " locked" : "")}";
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
        public static LevelCatalog For(LevelRepository repository, PlayerProgress progress, ThemeSet themes = null, DifficultyTiers tiers = null)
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
                layout = new ThemeLayout(themes, ids, themeIds, tiers);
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
                bool done = Layout.HasTiers(index) && !Layout.IsVariant(index) ? IsDone(index) : Progress.IsCompleted(info.LevelId);
                return new LevelCatalogEntry(index, info, !IsUnlocked(index), done, NextAfter(index), BestStars(index), IsLegacyStars(index));
            }
            return new LevelCatalogEntry(index, info, !IsUnlocked(index), Progress.IsCompleted(info.LevelId), index + 1 < levels.Length ? index + 1 : -1,
                BestStars(index), IsLegacyStars(index));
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
                if (IsDone(i)) n++;
            return n;
        }

        // ---- Difficulties (docs/DIFFICULTY.md) ----

        /// <summary>
        /// Whether the level is done: one of its difficulties won (they open one after another, Easy first, so that is
        /// its Easy; a save from before difficulties may have won only the one it had). Without difficulties: won.
        /// </summary>
        public bool IsDone(int index)
        {
            if (index < 0 || index >= levels.Length) return false;
            if (Layout == null || !Layout.HasTiers(index)) return Progress.IsCompleted(levels[index].LevelId);
            // The level's own file won (a save from before difficulties) counts too.
            if (Progress.IsCompleted(levels[Layout.BaseOf(index)].LevelId)) return true;
            for (int k = 0; k < DifficultyTiers.Count; k++)
            {
                int t = Layout.TierLevel(index, k);
                if (t >= 0 && Progress.IsCompleted(levels[t].LevelId)) return true;
            }
            return false;
        }

        /// <summary>The level's difficulties won (0 to 4); 0 or 1 for a level without difficulties.</summary>
        public int TiersDone(int index)
        {
            if (Layout == null || !Layout.HasTiers(index)) return IsDone(index) ? 1 : 0;
            int n = 0;
            for (int k = 0; k < DifficultyTiers.Count; k++)
            {
                int t = Layout.TierLevel(index, k);
                if (t >= 0 && Progress.IsCompleted(levels[t].LevelId)) n++;
            }
            return n;
        }

        // ---- Stars (Task 36, docs/STARS.md) ----

        /// <summary>
        /// The best stars of a level index (0 to 3). A level with difficulties shows the best of its difficulties (and of
        /// its own file, won before difficulties); a difficulty its own. A level won before stars were measured shows 1.
        /// </summary>
        public int BestStars(int index)
        {
            if (index < 0 || index >= levels.Length) return 0;
            if (Layout == null || !Layout.HasTiers(index) || Layout.TierOf(index) >= 0) return Progress.BestStars(levels[index].LevelId);
            int best = Progress.BestStars(levels[Layout.BaseOf(index)].LevelId);
            for (int k = 0; k < DifficultyTiers.Count; k++)
            {
                int t = Layout.TierLevel(index, k);
                if (t >= 0) best = Math.Max(best, Progress.BestStars(levels[t].LevelId));
            }
            return best;
        }

        /// <summary>The stars shown for the level are a stand-in (won before stars were measured, nothing measured since).</summary>
        public bool IsLegacyStars(int index)
        {
            if (index < 0 || index >= levels.Length || BestStars(index) != 1) return false;
            if (Layout == null || !Layout.HasTiers(index) || Layout.TierOf(index) >= 0) return Progress.IsLegacyCompletion(levels[index].LevelId);
            // A level with difficulties: no difficulty (nor its own file) has measured stars.
            if (Progress.MeasuredStars(levels[Layout.BaseOf(index)].LevelId) > 0) return false;
            for (int k = 0; k < DifficultyTiers.Count; k++)
            {
                int t = Layout.TierLevel(index, k);
                if (t >= 0 && Progress.MeasuredStars(levels[t].LevelId) > 0) return false;
            }
            return true;
        }

        /// <summary>The difficulty of a level index (0 Easy … 3 Extreme), or -1 for a level without difficulties.</summary>
        public int TierOf(int index) => Layout != null ? Layout.TierOf(index) : -1;

        /// <summary>The index of difficulty <paramref name="tier"/> of the level, or -1.</summary>
        public int TierLevel(int index, int tier) => Layout != null ? Layout.TierLevel(index, tier) : -1;

        /// <summary>
        /// The level index to play for an index: a level with difficulties is played in them, so its own file (a save
        /// from before difficulties may have it selected) gives its Easy.
        /// </summary>
        public int PlayableOf(int index) =>
            index >= 0 && Layout != null && Layout.HasTiers(index) && Layout.TierOf(index) < 0 ? TierStart(index) : index;

        /// <summary>Where a level starts: its Easy, or itself without difficulties.</summary>
        public int TierStart(int index)
        {
            int easy = TierLevel(index, 0);
            return easy >= 0 ? easy : index;
        }

        /// <summary>
        /// What follows a win of this level index: its next difficulty; after its Extreme (or without difficulties) the
        /// next level of the theme, from its Easy. -1 after the theme's last.
        /// </summary>
        public int NextAfter(int index)
        {
            if (Layout == null) return index + 1 < levels.Length ? index + 1 : -1;
            int k = Layout.TierOf(index);
            if (k >= 0 && k + 1 < DifficultyTiers.Count)
            {
                int harder = Layout.TierLevel(index, k + 1);
                if (harder >= 0) return harder;
            }
            int next = Layout.NextInTheme(Layout.BaseOf(index));
            return next >= 0 ? TierStart(next) : -1;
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
            // The level opens when the one before it in the theme is done (its Easy won) …
            int level = Layout.BaseOf(index);
            if (!IsDone(level))
            {
                if (!IsThemeUnlocked(theme)) return false;
                int before = Layout.PreviousInTheme(level);
                if (before >= 0 && !IsDone(before)) return false;
            }
            // … and within it each difficulty when the one below it is won.
            int k = Layout.TierOf(index);
            if (k <= 0) return true;
            int easier = Layout.TierLevel(index, k - 1);
            return easier < 0 || Progress.IsCompleted(levels[easier].LevelId);
        }

        /// <summary>Levels of this version the player has completed.</summary>
        public int CompletedCount
        {
            get
            {
                int n = 0;
                for (int i = 0; i < levels.Length; i++)
                    if (Layout == null || !Layout.IsVariant(i) ? IsDone(i) : false) n++;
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
                int selected = PlayableOf(IndexOf(Progress.SelectedLevelId));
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
                    if (IsUnlocked(TierStart(i)) && !IsDone(i)) return TierStart(i);
                }
            return first >= 0 ? TierStart(first) : 0;
        }

        /// <summary>The level to open a theme on: its first open level not yet completed, else its first; -1 for a locked or empty theme.</summary>
        public int ResumeIndexIn(int theme)
        {
            if (Layout == null || !IsThemeUnlocked(theme) || Layout.LevelsOf(theme).Count == 0) return -1;
            int selected = PlayableOf(IndexOf(Progress.SelectedLevelId));
            if (selected >= 0 && Layout.ThemeOf(selected) == theme && IsUnlocked(selected)) return selected;
            foreach (int i in Layout.LevelsOf(theme))
                if (IsUnlocked(TierStart(i)) && !IsDone(i)) return TierStart(i);
            return TierStart(Layout.LevelsOf(theme)[0]);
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
        public int Complete(int index) => Complete(index, null);

        /// <summary>
        /// The level is won with this result (Task 36): as <see cref="Complete(int)"/>, and the result is recorded: it
        /// gets the save's next result id, and its stars become the level's best if they beat it (a lower score never
        /// lowers the best). The result is stamped with the id and the best before and after. Locking and unlocking are
        /// as without stars. A result that is not won, is for another level or was recorded already is refused.
        /// </summary>
        public int Complete(int index, LevelResult result)
        {
            if (index < 0 || index >= levels.Length) throw new ArgumentOutOfRangeException(nameof(index));
            string levelId = levels[index].LevelId;
            if (result != null)
            {
                if (!result.Won) throw new ArgumentException("only a win is recorded", nameof(result));
                if (!string.Equals(result.LevelId, levelId, StringComparison.Ordinal)) throw new ArgumentException($"the result is for \"{result.LevelId}\", not \"{levelId}\"", nameof(result));
                if (result.IsRecorded) throw new ArgumentException("the result was recorded already", nameof(result));
                bool first = !Progress.IsCompleted(levelId);
                int before = Progress.BestStars(levelId);
                string id = Progress.IssueResultId(levelId);
                int measured = Progress.RecordStars(levelId, result.Stars);
                result.Stamp(id, before, Math.Max(before, measured), first);
            }
            Progress.MarkCompleted(levelId);
            if (Layout != null && Layout.ThemeOf(index) >= 0)
            {
                // The level's next difficulty, else the next level of the theme; after its last, the first level still to
                // play (often in the theme just opened).
                int after = NextAfter(index);
                Progress.SelectedLevelId = levels[after >= 0 ? after : FirstToPlay()].LevelId;
                return after >= 0 ? after : TierStart(Layout.LevelsOf(Layout.ThemeOf(index))[0]);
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
                int tier = Layout.TierOf(from);
                for (int k = 1; k < list.Count; k++)
                {
                    int i = list[((at + dir * k) % list.Count + list.Count) % list.Count];
                    if (!Layout.HasTiers(i))
                    {
                        if (IsUnlocked(i)) return i;
                        continue;
                    }
                    // Another level at the same difficulty if it is open there, else the hardest open one below it.
                    for (int t = Math.Max(0, tier); t >= 0; t--)
                    {
                        int at2 = Layout.TierLevel(i, t);
                        if (at2 >= 0 && IsUnlocked(at2)) return at2;
                    }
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
