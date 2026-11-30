using System.Collections.Generic;
using System.IO;
using System.Linq;
using CubeHaul.Levels.Editing;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// The level packs (docs/LEVEL_PACK.md), made from the pictures in LevelSources with the Level Editor's code:
    /// <list type="bullet">
    /// <item>Task 22's starter pack: 15 levels, five for each of Animals, Nature and Cars (easiest first).</item>
    /// <item>The digit levels 0 to 9 and the letter levels A to Z (cube-hunt's design), each in its own pack, in order.</item>
    /// <item>The Math theme's twelve signs, plus to the derivative, on a chalkboard (Tools/level-art/draw_math.py).</item>
    /// <item>The Geometry theme's twelve shapes, circle to the pyramid, on a blueprint (Tools/level-art/draw_geometry.py).</item>
    /// </list>
    /// </summary>
    static class StarterPack
    {
        public static readonly string[] Ids =
        {
            "chick", "frog", "turtle", "penguin", "fox",
            "leaf", "tulip", "pine-tree", "rainbow", "sunflower",
            "scooter", "taxi", "tractor", "fire-truck", "race-car",
        };

        public static readonly string[] Themes = { "animals", "nature", "cars" };

        /// <summary>The digit levels, 0 to 9.</summary>
        public static readonly string[] NumberIds = Enumerable.Range(0, 10).Select(d => "number-" + d).ToArray();

        /// <summary>The letter levels, A to Z.</summary>
        public static readonly string[] LetterIds = "abcdefghijklmnopqrstuvwxyz".Select(c => "letter-" + c).ToArray();

        /// <summary>The Math theme's levels, plainest sign first.</summary>
        public static readonly string[] MathIds =
            new[] { "plus", "minus", "times", "divide", "equals", "percent", "square-root", "pi", "infinity", "sigma", "integral", "derivative" }
                .Select(s => "math-" + s).ToArray();

        /// <summary>The Geometry theme's levels, plainest shape first.</summary>
        public static readonly string[] GeometryIds =
            new[] { "circle", "square", "triangle", "rectangle", "diamond", "oval", "pentagon", "hexagon", "octagon", "star", "cube", "pyramid" }
                .Select(s => "geometry-" + s).ToArray();

        /// <summary>Every pack level: the starter pack's, the digits, the letters, the math signs, the shapes.</summary>
        public static IEnumerable<string> AllIds => Ids.Concat(NumberIds).Concat(LetterIds).Concat(MathIds).Concat(GeometryIds);

        public static string Folder => ProjectPaths.Of("LevelSources/starter-pack");
        public static string NumbersFolder => ProjectPaths.Of("LevelSources/numbers");
        public static string LettersFolder => ProjectPaths.Of("LevelSources/letters");
        public static string MathFolder => ProjectPaths.Of("LevelSources/math");
        public static LevelPack ReadMath() => LevelPack.Read(File.ReadAllText(Path.Combine(MathFolder, "pack.json")));
        public static string GeometryFolder => ProjectPaths.Of("LevelSources/geometry");
        public static LevelPack ReadGeometry() => LevelPack.Read(File.ReadAllText(Path.Combine(GeometryFolder, "pack.json")));
        public static string LettersPackPath => Path.Combine(LettersFolder, "pack.json");
        public static LevelPack ReadLetters() => LevelPack.Read(File.ReadAllText(LettersPackPath));
        public static string PackPath => Path.Combine(Folder, "pack.json");
        public static string NumbersPackPath => Path.Combine(NumbersFolder, "pack.json");
        public static string PreviewPath(string levelId) => ProjectPaths.Of("docs/level-pack/" + levelId + ".png");

        public static LevelPack Read() => LevelPack.Read(File.ReadAllText(PackPath));
        public static LevelPack ReadNumbers() => LevelPack.Read(File.ReadAllText(NumbersPackPath));

        /// <summary>A pack level's entry and the folder its picture is in.</summary>
        public static (LevelPackEntry entry, string folder) Find(string levelId)
        {
            LevelPackEntry e = Read().Find(levelId);
            if (e != null) return (e, Folder);
            e = ReadNumbers().Find(levelId);
            if (e != null) return (e, NumbersFolder);
            e = ReadLetters().Find(levelId);
            if (e != null) return (e, LettersFolder);
            e = ReadMath().Find(levelId);
            return e != null ? (e, MathFolder) : (ReadGeometry().Find(levelId), GeometryFolder);
        }

        public static byte[] Picture(LevelPackEntry entry, string folder) => File.ReadAllBytes(Path.Combine(folder, entry.Image));
    }
}
