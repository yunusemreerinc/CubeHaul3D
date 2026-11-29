using System.Collections.Generic;
using CubeHaul.Gameplay.Themes;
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
