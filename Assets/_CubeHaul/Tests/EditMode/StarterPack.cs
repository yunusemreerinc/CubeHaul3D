using System.IO;
using CubeHaul.Levels.Editing;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Task 22's starter pack (docs/LEVEL_PACK.md): 25 levels, five per theme, made from the pictures in
    /// LevelSources/starter-pack with the Level Editor's code. In the pack's order (theme by theme, easiest first).
    /// </summary>
    static class StarterPack
    {
        public static readonly string[] Ids =
        {
            "chick", "frog", "turtle", "penguin", "fox",
            "leaf", "tulip", "pine-tree", "rainbow", "sunflower",
            "scooter", "taxi", "tractor", "fire-truck", "race-car",
            "letter-d", "letter-e", "letter-f", "letter-g", "letter-h",
            "number-4", "number-5", "number-6", "number-7", "number-8",
        };

        public static readonly string[] Themes = { "animals", "nature", "cars", "letters", "numbers" };

        public static string Folder => ProjectPaths.Of("LevelSources/starter-pack");
        public static string PackPath => Path.Combine(Folder, "pack.json");
        public static string PreviewPath(string levelId) => ProjectPaths.Of("docs/level-pack/" + levelId + ".png");

        public static LevelPack Read() => LevelPack.Read(File.ReadAllText(PackPath));

        public static byte[] Picture(LevelPackEntry entry) => File.ReadAllBytes(Path.Combine(Folder, entry.Image));
    }
}
