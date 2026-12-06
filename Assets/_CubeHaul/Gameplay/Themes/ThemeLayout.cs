using System;
using System.Collections.Generic;

namespace CubeHaul.Gameplay.Themes
{
    /// <summary>
    /// The themes laid over the level list (Task 20, docs/THEMES.md): which levels each theme plays, in what order,
    /// and what opens each theme. Built from <see cref="ThemeSet"/> and the level ids (with the theme each level file
    /// names). Ids are checked here, and mistakes are handled, not thrown:
    /// <list type="bullet">
    /// <item>a theme listing a level that does not exist: the id is skipped;</item>
    /// <item>a level listed by two themes: it stays in the first;</item>
    /// <item>a level whose file names another theme than the one listing it: the list wins ("default" names none);</item>
    /// <item>a level no theme lists: it joins the end of the theme its file names, else it is left out (never playable);</item>
    /// <item>a retired level (<see cref="ThemeSet.Retired"/>) is left out on purpose, with its difficulties: not a problem,
    /// unless a theme lists it (then it is played there) or it does not exist.</item>
    /// </list>
    /// Each is reported in <see cref="Problems"/>. Engine-free.
    /// </summary>
    public sealed class ThemeLayout
    {
        /// <summary>
        /// A level file's theme when it names none in particular: the ten levels ported from cube-hunt say "default"
        /// (their files stay byte for byte as the TypeScript tools wrote them); themes.json places them.
        /// </summary>
        public const string UnassignedTheme = "default";

        readonly ThemeDefinition[] themes;
        readonly int[][] levelsOf;
        readonly int[] themeOf, positionOf;
        // Difficulties (docs/DIFFICULTY.md): each level index's own level (itself for the themes' levels) and difficulty
        // (-1 without difficulties); each themes' level's four level indices.
        readonly int[] baseOf, tierOf;
        readonly Dictionary<int, int[]> tierLevels = new Dictionary<int, int[]>();
        readonly List<string> problems = new List<string>();

        /// <param name="levelIds">Every level's id, in the level list's order.</param>
        /// <param name="levelThemeIds">The theme each level's file names, same order (may be null).</param>
        public ThemeLayout(ThemeSet set, IReadOnlyList<string> levelIds, IReadOnlyList<string> levelThemeIds = null, DifficultyTiers tiers = null)
        {
            if (set == null) throw new ArgumentNullException(nameof(set));
            if (levelIds == null) throw new ArgumentNullException(nameof(levelIds));
            themes = new ThemeDefinition[set.Count];
            for (int t = 0; t < themes.Length; t++) themes[t] = set.Themes[t];
            var index = new Dictionary<string, int>(StringComparer.Ordinal);
            for (int i = 0; i < levelIds.Count; i++)
                if (levelIds[i] != null && !index.ContainsKey(levelIds[i])) index[levelIds[i]] = i;
            themeOf = new int[levelIds.Count];
            positionOf = new int[levelIds.Count];
            baseOf = new int[levelIds.Count];
            tierOf = new int[levelIds.Count];
            for (int i = 0; i < themeOf.Length; i++)
            {
                themeOf[i] = -1;
                baseOf[i] = i;
                tierOf[i] = -1;
            }
            // A level's other difficulties belong to it: no theme lists them, they play where it plays.
            var variant = new bool[levelIds.Count];
            if (tiers != null)
                foreach (string level in tiers.Levels)
                {
                    if (!index.TryGetValue(level, out int b))
                    {
                        problems.Add($"difficulties are given for level \"{level}\", which does not exist; skipped");
                        continue;
                    }
                    IReadOnlyList<string> ids = tiers.TiersOf(level);
                    var four = new int[DifficultyTiers.Count];
                    for (int k = 0; k < four.Length; k++)
                    {
                        if (!index.TryGetValue(ids[k], out four[k]))
                        {
                            four[k] = -1;
                            problems.Add($"level \"{level}\": its {DifficultyTiers.Keys[k]} level \"{ids[k]}\" does not exist");
                            continue;
                        }
                        tierOf[four[k]] = k;
                        baseOf[four[k]] = b;
                        if (four[k] != b) variant[four[k]] = true;
                    }
                    tierLevels[b] = four;
                }
            var retired = new HashSet<string>(set.Retired, StringComparer.Ordinal);
            foreach (string id in set.Retired)
                if (!index.ContainsKey(id)) problems.Add($"retired level \"{id}\" does not exist");
            var lists = new List<int>[themes.Length];
            for (int t = 0; t < themes.Length; t++)
            {
                lists[t] = new List<int>();
                foreach (string id in themes[t].LevelIds)
                {
                    if (!index.TryGetValue(id, out int i))
                    {
                        problems.Add($"theme \"{themes[t].ThemeId}\" lists level \"{id}\", which does not exist; skipped");
                        continue;
                    }
                    if (variant[i])
                    {
                        problems.Add($"theme \"{themes[t].ThemeId}\" lists \"{id}\", a difficulty of \"{levelIds[baseOf[i]]}\"; skipped");
                        continue;
                    }
                    if (themeOf[i] >= 0)
                    {
                        problems.Add($"level \"{id}\" is listed by \"{themes[themeOf[i]].ThemeId}\" and \"{themes[t].ThemeId}\"; it stays in \"{themes[themeOf[i]].ThemeId}\"");
                        continue;
                    }
                    if (retired.Contains(id)) problems.Add($"theme \"{themes[t].ThemeId}\" lists \"{id}\", a retired level; it is played there");
                    string declared = levelThemeIds != null && i < levelThemeIds.Count ? levelThemeIds[i] : null;
                    if (declared != null && declared != UnassignedTheme && !string.Equals(declared, themes[t].ThemeId, StringComparison.Ordinal))
                        problems.Add($"level \"{id}\" names theme \"{declared}\" but is listed by \"{themes[t].ThemeId}\"; the list wins");
                    themeOf[i] = t;
                    lists[t].Add(i);
                }
            }
            // Levels no theme lists: to the end of the theme their file names, else left out.
            for (int i = 0; i < themeOf.Length; i++)
            {
                if (themeOf[i] >= 0 || variant[i] || retired.Contains(levelIds[i])) continue;
                string declared = levelThemeIds != null && i < levelThemeIds.Count ? levelThemeIds[i] : null;
                int t = Array.FindIndex(themes, d => string.Equals(d.ThemeId, declared, StringComparison.Ordinal));
                if (t >= 0)
                {
                    problems.Add($"level \"{levelIds[i]}\" is not in its theme's list; it is played last in \"{declared}\"");
                    themeOf[i] = t;
                    lists[t].Add(i);
                }
                else problems.Add($"level \"{levelIds[i]}\" names theme \"{declared ?? "(none)"}\", which no theme has; it cannot be played");
            }
            levelsOf = new int[themes.Length][];
            for (int t = 0; t < themes.Length; t++)
            {
                levelsOf[t] = lists[t].ToArray();
                for (int p = 0; p < levelsOf[t].Length; p++) positionOf[levelsOf[t][p]] = p;
                if (levelsOf[t].Length == 0) problems.Add($"theme \"{themes[t].ThemeId}\" has no levels");
            }
            // The difficulties play in their level's theme, at its place.
            for (int i = 0; i < themeOf.Length; i++)
            {
                if (!variant[i]) continue;
                themeOf[i] = themeOf[baseOf[i]];
                positionOf[i] = positionOf[baseOf[i]];
            }
        }

        /// <summary>The level a level index is a difficulty of (the theme's level: itself for a theme's level).</summary>
        public int BaseOf(int level) => level >= 0 && level < baseOf.Length ? baseOf[level] : -1;

        /// <summary>The difficulty of a level index (0 Easy … 3 Extreme), or -1 for a level without difficulties.</summary>
        public int TierOf(int level) => level >= 0 && level < tierOf.Length ? tierOf[level] : -1;

        /// <summary>Whether the level has the four difficulties.</summary>
        public bool HasTiers(int level) => tierLevels.ContainsKey(BaseOf(level));

        /// <summary>The level index of difficulty <paramref name="tier"/> of <paramref name="level"/>'s level, or -1.</summary>
        public int TierLevel(int level, int tier) =>
            tier >= 0 && tier < DifficultyTiers.Count && tierLevels.TryGetValue(BaseOf(level), out int[] four) ? four[tier] : -1;

        /// <summary>Whether the index is another difficulty of a theme's level (no theme lists it; it plays at its level's place).</summary>
        public bool IsVariant(int level) => BaseOf(level) >= 0 && BaseOf(level) != level;

        public int ThemeCount => themes.Length;
        public int LevelCount => themeOf.Length;
        public IReadOnlyList<string> Problems => problems;

        public ThemeDefinition Theme(int theme) => themes[theme];

        public int IndexOfTheme(string themeId) => themeId == null ? -1 : Array.FindIndex(themes, d => string.Equals(d.ThemeId, themeId, StringComparison.Ordinal));

        /// <summary>The theme's levels (indices into the level list), in play order.</summary>
        public IReadOnlyList<int> LevelsOf(int theme) => levelsOf[theme];

        /// <summary>The theme a level is played in, or -1 (left out: never playable).</summary>
        public int ThemeOf(int level) => level >= 0 && level < themeOf.Length ? themeOf[level] : -1;

        /// <summary>The level's place in its theme, from 0 (or -1).</summary>
        public int PositionOf(int level) => ThemeOf(level) >= 0 ? positionOf[level] : -1;

        /// <summary>The level before it in its theme, or -1 (the first, or left out).</summary>
        public int PreviousInTheme(int level)
        {
            int t = ThemeOf(level);
            int p = t >= 0 ? positionOf[level] : -1;
            return p > 0 ? levelsOf[t][p - 1] : -1;
        }

        /// <summary>The level after it in its theme, or -1 (the last, or left out).</summary>
        public int NextInTheme(int level)
        {
            int t = ThemeOf(level);
            if (t < 0) return -1;
            int p = positionOf[level];
            return p + 1 < levelsOf[t].Length ? levelsOf[t][p + 1] : -1;
        }
    }
}
