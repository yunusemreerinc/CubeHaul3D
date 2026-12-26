using System;
using System.Collections.Generic;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Gameplay.Themes;

namespace CubeHaul.Gameplay.Gallery
{
    /// <summary>Which pictures the gallery lists.</summary>
    public enum GalleryFilter
    {
        All,
        /// <summary>The pictures of the levels won.</summary>
        Collected,
        /// <summary>The ones still to win, open or locked.</summary>
        Missing,
    }

    /// <summary>
    /// One picture of the gallery. One not collected yet says only where it is (its theme and number) and whether its level
    /// is locked: no name and no id, so no screen can show it early.
    /// </summary>
    public readonly struct GalleryEntry
    {
        internal GalleryEntry(int level, int theme, int number, bool collected, bool locked, string levelId, string name, int bestStars, bool legacy)
        {
            Level = level;
            Theme = theme;
            Number = number;
            IsCollected = collected;
            IsLocked = locked;
            LevelId = collected ? levelId : null;
            Name = collected ? name : null;
            BestStars = collected ? bestStars : 0;
            IsLegacy = collected && legacy;
        }

        /// <summary>The level's index in the catalog (the level itself, not one of its difficulties).</summary>
        public int Level { get; }
        /// <summary>Index into <see cref="GalleryModel.Themes"/>.</summary>
        public int Theme { get; }
        /// <summary>Its place in its theme, from 1.</summary>
        public int Number { get; }
        public bool IsCollected { get; }
        /// <summary>Not collected, and its level is not open yet.</summary>
        public bool IsLocked { get; }
        /// <summary>The level's id, or null while not collected.</summary>
        public string LevelId { get; }
        /// <summary>The level's name, or null while not collected.</summary>
        public string Name { get; }
        /// <summary>1 to 3 for a collected picture, 0 otherwise.</summary>
        public int BestStars { get; }
        /// <summary>Won before stars were measured: its star is a stand-in (docs/STARS.md).</summary>
        public bool IsLegacy { get; }
    }

    /// <summary>A theme's part of the collection.</summary>
    public readonly struct GalleryTheme
    {
        internal GalleryTheme(string themeId, string name, int total, int collected, int locked, int stars)
        {
            ThemeId = themeId;
            Name = name;
            Total = total;
            Collected = collected;
            Locked = locked;
            Stars = stars;
        }

        public string ThemeId { get; }
        public string Name { get; }
        public int Total { get; }
        public int Collected { get; }
        /// <summary>Pictures whose level is not open yet.</summary>
        public int Locked { get; }
        public int Stars { get; }
        public int MaxStars => Total * LevelStarsPerPicture;

        internal const int LevelStarsPerPicture = 3;
    }

    /// <summary>
    /// The collection of finished pictures (Task 57, docs/GALLERY.md), read from the catalog when the gallery opens: every
    /// level the game plays, theme by theme in play order, and whether it is won. It only reads: nothing is stored for it
    /// and nothing changes. A level counts as elsewhere (won in any of its difficulties). Ids in the save this version does
    /// not have, and levels no theme plays (retired), are not in it; the save keeps them. Engine-free.
    /// </summary>
    public sealed class GalleryModel
    {
        readonly List<GalleryTheme> themes = new List<GalleryTheme>();
        readonly List<GalleryEntry> entries = new List<GalleryEntry>();

        GalleryModel(bool hasThemes) => HasThemes = hasThemes;

        /// <summary>False for one list of levels: a single nameless theme holds them all.</summary>
        public bool HasThemes { get; }
        /// <summary>The themes with levels.</summary>
        public IReadOnlyList<GalleryTheme> Themes => themes;
        public int Total => entries.Count;
        public int Collected { get; private set; }
        public int Locked { get; private set; }
        public int Stars { get; private set; }
        public int MaxStars => Total * GalleryTheme.LevelStarsPerPicture;

        public static GalleryModel From(LevelCatalog catalog)
        {
            ThemeLayout layout = catalog?.Layout;
            var model = new GalleryModel(layout != null);
            if (catalog == null) return model;
            if (layout == null)
            {
                var all = new int[catalog.Count];
                for (int i = 0; i < all.Length; i++) all[i] = i;
                model.Add(catalog, "", "", all, true);
                return model;
            }
            for (int t = 0; t < layout.ThemeCount; t++) model.Add(catalog, layout.Theme(t).ThemeId, layout.Theme(t).Name, layout.LevelsOf(t), catalog.IsThemeUnlocked(t));
            return model;
        }

        void Add(LevelCatalog catalog, string themeId, string name, IReadOnlyList<int> levels, bool themeOpen)
        {
            if (levels.Count == 0) return;
            int collected = 0, locked = 0, stars = 0;
            for (int p = 0; p < levels.Count; p++)
            {
                int level = levels[p];
                GalleryEntry e;
                if (catalog.IsDone(level))
                {
                    LevelCatalogEntry entry = catalog[level];
                    e = new GalleryEntry(level, themes.Count, p + 1, true, false, entry.LevelId, entry.Name, StarsOf(catalog, level), entry.IsLegacy);
                }
                else
                {
                    // Open when its first difficulty is. In a locked theme none is, which need not be asked level by level.
                    bool isLocked = !themeOpen || !catalog.IsUnlocked(catalog.TierStart(level));
                    e = new GalleryEntry(level, themes.Count, p + 1, false, isLocked, null, null, 0, false);
                }
                entries.Add(e);
                if (e.IsCollected) collected++;
                if (e.IsLocked) locked++;
                stars += e.BestStars;
            }
            themes.Add(new GalleryTheme(themeId, name, levels.Count, collected, locked, stars));
            Collected += collected;
            Locked += locked;
            Stars += stars;
        }

        /// <summary>The best of the level and its difficulties, also when the level's own file is one of them.</summary>
        static int StarsOf(LevelCatalog catalog, int level)
        {
            int best = catalog.BestStars(level);
            for (int k = 0; k < DifficultyTiers.Count; k++)
            {
                int tier = catalog.TierLevel(level, k);
                if (tier >= 0) best = Math.Max(best, catalog.BestStars(tier));
            }
            return best;
        }

        /// <summary>
        /// Puts the pictures of a theme (-1: every theme) that pass the filter into <paramref name="into"/> (cleared first),
        /// in play order. A theme that does not exist gives none.
        /// </summary>
        public void List(int theme, GalleryFilter filter, List<GalleryEntry> into)
        {
            if (into == null) throw new ArgumentNullException(nameof(into));
            into.Clear();
            foreach (GalleryEntry e in entries)
                if ((theme < 0 || e.Theme == theme) && (filter == GalleryFilter.All || e.IsCollected == (filter == GalleryFilter.Collected)))
                    into.Add(e);
        }
    }
}
