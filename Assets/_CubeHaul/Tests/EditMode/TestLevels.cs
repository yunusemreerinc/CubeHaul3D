using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using CubeHaul.Gameplay.Themes;
using CubeHaul.Levels;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// The shipped levels, read once a test run and shared by the tests (docs/UNITY_PROJECT.md §4.1):
    /// the levels, their difficulties, the themes. Before, many tests read and parsed a whole folder of levels for each
    /// of their cases (a picture test read all 1535 difficulty files for each of 307 levels). Tests treat what they get
    /// here as read-only (they copy a level before changing it).
    ///
    /// A test run sees the files as they are when it starts (<see cref="TestLevelsFreshEachRun"/>).
    ///
    /// Per-level cases outside the <see cref="Sample"/> carry the category <see cref="ContentCategory"/>: in Unity's
    /// Test Runner the Category menu leaves them out for a quick run (cube-hunt's ten and each theme's first and last
    /// level still run every per-level check); everything runs with no filter, in dotnet test and in CI.
    /// </summary>
    public static class TestLevels
    {
        /// <summary>The category of the per-level cases outside the sample.</summary>
        public const string ContentCategory = "Content";

        static readonly Regex LevelFile = new Regex(@"^level-\d+-(.+)\.level\.json$");
        static LevelRepository content, tiers, withTiers, shelf, everything;
        static ThemeSet themes, shelfThemes, allThemes;
        static string difficultiesText;
        static HashSet<string> sample;
        static Dictionary<string, string> files;

        public static string ContentDir => ProjectPaths.Of("Assets/_CubeHaul/Levels/Content");
        public static string TiersDir => Path.Combine(ContentDir, "Tiers");

        /// <summary>The shelf (docs/LEVEL_PACK.md §6): themes kept out of the game, outside Assets.</summary>
        public static string ShelfDir => ProjectPaths.Of("LevelShelf");
        public static string ShelfContentDir => Path.Combine(ShelfDir, "Content");

        /// <summary>The levels (Levels/Content), in file order.</summary>
        public static LevelRepository Content => content ?? (content = LevelRepository.LoadDirectory(ContentDir).ThrowIfErrors());

        /// <summary>The name of a level's file in Levels/Content.</summary>
        public static string FileOf(string levelId) =>
            (files ?? (files = Directory.GetFiles(ContentDir, "*.level.json").Select(Path.GetFileName).ToDictionary(f => LevelFile.Match(f).Groups[1].Value)))[levelId];

        /// <summary>Every level's five difficulties (Levels/Content/Tiers).</summary>
        public static LevelRepository Tiers => tiers ?? (tiers = LevelRepository.LoadDirectory(TiersDir).ThrowIfErrors());

        /// <summary>The levels and then their difficulties, as the game's level library loads them.</summary>
        public static LevelRepository WithTiers
        {
            get
            {
                if (withTiers != null) return withTiers;
                var sources = new List<LevelSource>();
                foreach (string dir in new[] { ContentDir, TiersDir })
                    foreach (string f in Directory.GetFiles(dir, "*.level.json").OrderBy(Path.GetFileName, LevelFileOrder.Instance))
                        sources.Add(new LevelSource(Path.GetFileName(f), File.ReadAllText(f)));
                return withTiers = LevelRepository.Load(sources).ThrowIfErrors();
            }
        }

        public static ThemeSet Themes => themes ?? (themes = ThemeSet.Read(File.ReadAllText(ProjectPaths.Of("Assets/_CubeHaul/Levels/themes.json"))));

        /// <summary>The shelved levels (LevelShelf/Content); empty when nothing is shelved.</summary>
        public static LevelRepository Shelf => shelf ?? (shelf = Directory.Exists(ShelfContentDir)
            ? LevelRepository.LoadDirectory(ShelfContentDir).ThrowIfErrors()
            : LevelRepository.Load(new LevelSource[0]));

        /// <summary>The shelved themes (LevelShelf/themes.json).</summary>
        public static ThemeSet ShelfThemes => shelfThemes ?? (shelfThemes = File.Exists(Path.Combine(ShelfDir, "themes.json"))
            ? ThemeSet.Read(File.ReadAllText(Path.Combine(ShelfDir, "themes.json")))
            : ThemeSet.Of());

        /// <summary>Every level, in the game or on the shelf, in file order.</summary>
        public static LevelRepository Everything
        {
            get
            {
                if (everything != null) return everything;
                var files = Directory.GetFiles(ContentDir, "*.level.json").ToList();
                if (Directory.Exists(ShelfContentDir)) files.AddRange(Directory.GetFiles(ShelfContentDir, "*.level.json"));
                return everything = LevelRepository.Load(files.OrderBy(Path.GetFileName, LevelFileOrder.Instance)
                    .Select(f => new LevelSource(Path.GetFileName(f), File.ReadAllText(f))).ToList()).ThrowIfErrors();
            }
        }

        /// <summary>The game's themes, then the shelved ones (and the retired levels of both).</summary>
        public static ThemeSet AllThemes => allThemes ?? (allThemes = ThemeSet.Of(Themes.Themes.Concat(ShelfThemes.Themes).ToArray())
            .WithRetired(Themes.Retired.Concat(ShelfThemes.Retired)));

        /// <summary>Whether a level is in the game (not shelved).</summary>
        public static bool InGame(string levelId) => Content.IndexOf(levelId) >= 0;

        public static string DifficultiesText =>
            difficultiesText ?? (difficultiesText = File.ReadAllText(ProjectPaths.Of("Assets/_CubeHaul/Levels/difficulties.json")));

        /// <summary>The levels with the classic rules only, in file order: every one before Task 60's.</summary>
        public static IEnumerable<string> ClassicIds => Content.LevelIds.Where(IsClassic);

        /// <summary>The levels with a mechanic (Task 60, docs/CONTENT_PACK_100.md): one tray each and no difficulties.</summary>
        public static IEnumerable<string> MechanicIds => Content.LevelIds.Where(id => !IsClassic(id));

        public static bool IsClassic(string levelId) => !Content.Get(levelId).HasMechanics;

        /// <summary>A theme's classic levels, as it played them before Task 60 put its new ones after them.</summary>
        public static List<string> ClassicOf(string themeId) => Themes.Find(themeId).LevelIds.Where(IsClassic).ToList();

        /// <summary>The levels a quick run keeps: cube-hunt's ten and every theme's first, last classic and last level.</summary>
        public static IReadOnlyCollection<string> Sample
        {
            get
            {
                if (sample != null) return sample;
                var s = new HashSet<string>(CubeHuntLevels.Ids);
                foreach (ThemeDefinition t in Themes.Themes)
                    if (t.LevelIds.Count > 0)
                    {
                        s.Add(t.LevelIds[0]);
                        s.Add(t.LevelIds.Last(IsClassic));
                        s.Add(t.LevelIds[t.LevelIds.Count - 1]);
                    }
                return sample = s;
            }
        }

        /// <summary>
        /// Whether a level is in the sample. Takes a level id, a difficulty's id ("fish-very-easy": its level's) or a
        /// level file's name ("level-11-fish.level.json").
        /// </summary>
        public static bool InSample(string key)
        {
            string id = key ?? "";
            Match m = LevelFile.Match(Path.GetFileName(id));
            if (m.Success) id = m.Groups[1].Value;
            if (Sample.Contains(id)) return true;
            foreach (string tier in DifficultyTiers.Keys.OrderByDescending(k => k.Length))
                if (id.EndsWith("-" + tier) && Sample.Contains(id.Substring(0, id.Length - tier.Length - 1))) return true;
            return false;
        }

        /// <summary>One case a key (level id, difficulty id or file name), in the Content category unless in the sample.</summary>
        public static IEnumerable<TestCaseData> Cases(IEnumerable<string> keys) => keys.Select(k => Tag(new TestCaseData(k), k));

        /// <summary>A case of the level <paramref name="key"/>, put in the Content category unless the level is in the sample.
        /// Also in one of the categories Part1 to Part4, for CI to run side by side (Tools/dotnet/test-content.sh).</summary>
        public static TestCaseData Tag(TestCaseData data, string key) =>
            InSample(key) ? data : data.SetCategory(ContentCategory).SetCategory("Part" + PartOf(key));

        /// <summary>1 to 4, the same on every run and machine (FNV-1a; string.GetHashCode is not).</summary>
        static int PartOf(string key)
        {
            uint h = 2166136261;
            foreach (char c in key) h = unchecked((h ^ c) * 16777619);
            return (int)((h ^ (h >> 16)) % 4) + 1;
        }

        public static void Forget()
        {
            content = tiers = withTiers = shelf = everything = null;
            themes = shelfThemes = allThemes = null;
            difficultiesText = null;
            sample = null;
        }
    }

    /// <summary>Each test run reads the level files afresh (they may have changed since the last run in the same editor).</summary>
    [SetUpFixture]
    public class TestLevelsFreshEachRun
    {
        [OneTimeSetUp]
        public void Fresh() => TestLevels.Forget();
    }
}
