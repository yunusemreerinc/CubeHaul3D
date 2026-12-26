namespace CubeHaul.Gameplay.Gallery
{
    /// <summary>What the gallery says (Task 57, docs/GALLERY.md).</summary>
    public static class GalleryTexts
    {
        public const string Title = "Gallery";
        public const string AllThemes = "All";
        public const string Replay = "Replay";
        public const string Unknown = "?";

        /// <summary>Under Home's button.</summary>
        public static string HomeLine(int collected, int total) => $"{collected}/{total} pictures";

        /// <summary>Under the title, for the theme listed or all of them.</summary>
        public static string Summary(int collected, int total, int stars, int maxStars) => $"{collected}/{total} pictures · {stars}/{maxStars} stars";

        public static string Count(int collected, int total) => $"{collected}/{total}";

        public static string FilterName(GalleryFilter filter) =>
            filter == GalleryFilter.Collected ? "Collected" : filter == GalleryFilter.Missing ? "To find" : "All";

        /// <summary>A card's line: the picture's name, or only its number while it is not collected.</summary>
        public static string CardTitle(GalleryEntry entry) => entry.IsCollected ? entry.Name : $"Level {entry.Number}";

        /// <summary>"Animals · 12/84" on the opened card; "12/84" without themes.</summary>
        public static string Place(GalleryModel model, GalleryEntry entry)
        {
            GalleryTheme theme = model.Themes[entry.Theme];
            string place = $"{entry.Number}/{theme.Total}";
            return string.IsNullOrEmpty(theme.Name) ? place : $"{theme.Name} · {place}";
        }

        public static string StarsLine(GalleryEntry entry) =>
            entry.IsLegacy ? "Won before stars were counted" : $"Best: {entry.BestStars} of 3 stars";

        /// <summary>What an empty list says; "" when it is not empty.</summary>
        public static string Empty(GalleryFilter filter, int listed) =>
            listed > 0 ? "" : filter == GalleryFilter.Collected ? "No pictures yet.\nWin a level and its picture hangs here."
            : filter == GalleryFilter.Missing ? "Nothing left to find here!" : "There are no pictures.";
    }
}
