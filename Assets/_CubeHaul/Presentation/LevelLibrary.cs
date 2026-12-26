using System.Collections.Generic;
using CubeHaul.Gameplay.Achievements;
using CubeHaul.Gameplay.Daily;
using CubeHaul.Gameplay.Difficulty;
using CubeHaul.Gameplay.Endless;
using CubeHaul.Gameplay.Themes;
using CubeHaul.Gameplay.Weekly;
using CubeHaul.Levels;
using UnityEngine;

namespace CubeHaul.Presentation
{
    /// <summary>
    /// The game's level files as TextAssets, in play order (Assets ▸ Create ▸ CubeHaul ▸ Level Library). Unity-side
    /// adapter for <see cref="LevelRepository"/>, which does the reading and validation without the engine. With the
    /// themes file (Task 20, Levels/themes.json) read by <see cref="ThemeSet"/>.
    /// </summary>
    [CreateAssetMenu(menuName = "CubeHaul/Level Library", fileName = "LevelLibrary")]
    public sealed class LevelLibrary : ScriptableObject
    {
        [SerializeField] TextAsset[] levels = new TextAsset[0];
        [SerializeField, Tooltip("Levels/themes.json: the themes, their levels and their look (Task 20).")]
        TextAsset themes;
        [SerializeField, Tooltip("Levels/Content/Tiers: the levels' other difficulties (docs/DIFFICULTY.md).")]
        TextAsset[] tierLevels = new TextAsset[0];
        [SerializeField, Tooltip("Levels/difficulties.json: which files are each level's Easy, Medium, Hard and Extreme.")]
        TextAsset difficulties;
        [SerializeField, Tooltip("Levels/daily-pool.json: the pictures of the Daily Puzzle (Task 51). None: no daily puzzle.")]
        TextAsset dailyPool;
        [SerializeField, Tooltip("Gameplay/Achievements/achievements.json (Task 53). None: no achievements.")]
        TextAsset achievements;
        [SerializeField, Tooltip("Gameplay/Weekly/weekly.json (Task 54). None: no weekly tasks.")]
        TextAsset weekly;
        [SerializeField, Tooltip("Gameplay/Endless/endless.json (Task 55; it also needs the daily pool). None: no Endless mode.")]
        TextAsset endless;
        [SerializeField, Tooltip("Gameplay/Difficulty/difficulty-bands.json (Task 56): the difficulties an Endless run can have. None: its difficulty rises, with no choice.")]
        TextAsset difficultyBands;

        public TextAsset ThemesFile
        {
            get => themes;
            set => themes = value;
        }

        /// <summary>The themes, or null without a themes file (one list of levels). Problems in the file are in ThemeSet.Problems.</summary>
        public ThemeSet LoadThemes() => themes != null ? ThemeSet.Read(themes.text) : null;

        public TextAsset DifficultiesFile
        {
            get => difficulties;
            set => difficulties = value;
        }

        /// <summary>Which files are each level's four difficulties, or null without the file.</summary>
        public DifficultyTiers LoadDifficulties() => difficulties != null ? DifficultyTiers.Read(difficulties.text) : null;

        public TextAsset DailyPoolFile
        {
            get => dailyPool;
            set => dailyPool = value;
        }

        /// <summary>The Daily Puzzle's pictures, or null without the file or when it is not valid.</summary>
        public DailyPool LoadDailyPool()
        {
            if (dailyPool == null) return null;
            DailyPool pool = DailyPool.Read(dailyPool.text, out string problem);
            if (pool == null) Debug.LogWarning("LevelLibrary: the daily pool is not used: " + problem, this);
            return pool;
        }

        public TextAsset AchievementsFile
        {
            get => achievements;
            set => achievements = value;
        }

        /// <summary>The achievements, or null without the file or when it is not valid.</summary>
        public AchievementCatalog LoadAchievements()
        {
            if (achievements == null) return null;
            AchievementCatalog catalog = AchievementCatalog.Read(achievements.text, out IReadOnlyList<string> problems);
            if (catalog == null) Debug.LogWarning("LevelLibrary: the achievements are not used:\n" + string.Join("\n", problems), this);
            return catalog;
        }

        public TextAsset WeeklyFile
        {
            get => weekly;
            set => weekly = value;
        }

        /// <summary>The weekly tasks to choose from, or null without the file or when it is not valid.</summary>
        public WeeklyConfig LoadWeekly()
        {
            if (weekly == null) return null;
            WeeklyConfig config = WeeklyConfig.Read(weekly.text, out IReadOnlyList<string> problems);
            if (config == null) Debug.LogWarning("LevelLibrary: the weekly tasks are not used:\n" + string.Join("\n", problems), this);
            return config;
        }

        public TextAsset EndlessFile
        {
            get => endless;
            set => endless = value;
        }

        /// <summary>The Endless mode's numbers, or null without the file or when it is not valid.</summary>
        public EndlessConfig LoadEndless()
        {
            if (endless == null) return null;
            EndlessConfig config = EndlessConfig.Read(endless.text, out string problem);
            if (config == null) Debug.LogWarning("LevelLibrary: the Endless mode is not used: " + problem, this);
            return config;
        }

        public TextAsset DifficultyBandsFile
        {
            get => difficultyBands;
            set => difficultyBands = value;
        }

        /// <summary>The difficulties a player can choose, or null without the file or when it is not valid.</summary>
        public DifficultyBands LoadDifficultyBands()
        {
            if (difficultyBands == null) return null;
            DifficultyBands bands = DifficultyBands.Read(difficultyBands.text, out string problem);
            if (bands == null) Debug.LogWarning("LevelLibrary: the difficulty bands are not used: " + problem, this);
            return bands;
        }

        /// <summary>Reads and validates every level. Check <see cref="LevelRepository.Errors"/>, or call ThrowIfErrors().</summary>
        public LevelRepository Load()
        {
            var sources = new List<LevelSource>();
            foreach (TextAsset asset in levels)
                if (asset != null) sources.Add(new LevelSource(asset.name, asset.text));
            // The other difficulties after them: the themes never list them, each plays at its level's place.
            foreach (TextAsset asset in tierLevels)
                if (asset != null) sources.Add(new LevelSource(asset.name, asset.text));
            return LevelRepository.Load(sources);
        }
    }
}
