using System.Collections.Generic;
using System.IO;
using System.Linq;
using CubeHaul.Levels.Editing;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// The level packs (docs/LEVEL_PACK.md), made from the pictures in LevelSources with the Level Editor's code:
    /// <list type="bullet">
    /// <item>Task 22's starter pack: 20 levels, five for each of Animals, Nature, Cars and Letters (easiest first).</item>
    /// <item>The digit levels 0 to 9 (cube-hunt's design), in their own pack and in numeric order.</item>
    /// </list>
    /// </summary>
    static class StarterPack
    {
        public static readonly string[] Ids =
        {
            "chick", "frog", "turtle", "penguin", "fox",
            "leaf", "tulip", "pine-tree", "rainbow", "sunflower",
            "scooter", "taxi", "tractor", "fire-truck", "race-car",
            "letter-d", "letter-e", "letter-f", "letter-g", "letter-h",
        };

        public static readonly string[] Themes = { "animals", "nature", "cars", "letters" };

        /// <summary>The digit levels, 0 to 9.</summary>
        public static readonly string[] NumberIds = Enumerable.Range(0, 10).Select(d => "number-" + d).ToArray();

        /// <summary>Every pack level, the starter pack's then the digits.</summary>
        public static IEnumerable<string> AllIds => Ids.Concat(NumberIds);

        public static string Folder => ProjectPaths.Of("LevelSources/starter-pack");
        public static string NumbersFolder => ProjectPaths.Of("LevelSources/numbers");
        public static string PackPath => Path.Combine(Folder, "pack.json");
        public static string NumbersPackPath => Path.Combine(NumbersFolder, "pack.json");
        public static string PreviewPath(string levelId) => ProjectPaths.Of("docs/level-pack/" + levelId + ".png");

        public static LevelPack Read() => LevelPack.Read(File.ReadAllText(PackPath));
        public static LevelPack ReadNumbers() => LevelPack.Read(File.ReadAllText(NumbersPackPath));

        /// <summary>A pack level's entry and the folder its picture is in.</summary>
        public static (LevelPackEntry entry, string folder) Find(string levelId)
        {
            LevelPackEntry e = Read().Find(levelId);
            return e != null ? (e, Folder) : (ReadNumbers().Find(levelId), NumbersFolder);
        }

        public static byte[] Picture(LevelPackEntry entry, string folder) => File.ReadAllBytes(Path.Combine(folder, entry.Image));
    }
}
