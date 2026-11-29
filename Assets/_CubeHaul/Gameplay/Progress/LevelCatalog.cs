using System;
using System.Collections.Generic;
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
    /// put in between opens once the level before it is done. Engine-free.
    /// </summary>
    public sealed class LevelCatalog
    {
        readonly LevelInfo[] levels;
        readonly Dictionary<string, int> indexById = new Dictionary<string, int>(StringComparer.Ordinal);

        public LevelCatalog(IReadOnlyList<LevelInfo> levelsInOrder, PlayerProgress progress)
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
        }

        /// <summary>The catalog of a level repository's levels, in its order.</summary>
        public static LevelCatalog For(LevelRepository repository, PlayerProgress progress)
        {
            if (repository == null) throw new ArgumentNullException(nameof(repository));
            var infos = new List<LevelInfo>(repository.Count);
            for (int i = 0; i < repository.Count; i++)
            {
                LevelDefinition d = repository.GetAt(i);
                infos.Add(new LevelInfo(d.LevelId, string.IsNullOrEmpty(d.ThemeId) ? "default" : d.ThemeId, d.Name));
            }
            return new LevelCatalog(infos, progress);
        }

        public PlayerProgress Progress { get; }
        public int Count => levels.Length;

        /// <summary>Every level open (testing and level design; never saved).</summary>
        public bool UnlockAll { get; set; }

        public LevelCatalogEntry this[int index] => Entry(index);

        public LevelCatalogEntry Entry(int index)
        {
            if (index < 0 || index >= levels.Length) throw new ArgumentOutOfRangeException(nameof(index), $"there are {levels.Length} levels");
            return new LevelCatalogEntry(index, levels[index], !IsUnlocked(index), Progress.IsCompleted(levels[index].LevelId), index + 1 < levels.Length ? index + 1 : -1);
        }

        /// <summary>Play index of a level id, or -1 (not in this version).</summary>
        public int IndexOf(string levelId) => levelId != null && indexById.TryGetValue(levelId, out int i) ? i : -1;

        public bool IsUnlocked(int index)
        {
            if (index < 0 || index >= levels.Length) return false;
            return UnlockAll || index == 0 || Progress.IsCompleted(levels[index].LevelId) || Progress.IsCompleted(levels[index - 1].LevelId);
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
                for (int i = 0; i < levels.Length; i++)
                    if (IsUnlocked(i) && !Progress.IsCompleted(levels[i].LevelId)) return i;
                return 0;
            }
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
