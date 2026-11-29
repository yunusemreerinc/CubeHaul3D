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

        public TextAsset ThemesFile
        {
            get => themes;
            set => themes = value;
        }

        /// <summary>The themes, or null without a themes file (one list of levels). Problems in the file are in ThemeSet.Problems.</summary>
        public ThemeSet LoadThemes() => themes != null ? ThemeSet.Read(themes.text) : null;

        /// <summary>Reads and validates every level. Check <see cref="LevelRepository.Errors"/>, or call ThrowIfErrors().</summary>
        public LevelRepository Load()
        {
            var sources = new List<LevelSource>();
            foreach (TextAsset asset in levels)
                if (asset != null) sources.Add(new LevelSource(asset.name, asset.text));
            return LevelRepository.Load(sources);
        }
    }
}
