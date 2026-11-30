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
        static LevelRepository content, tiers, withTiers;
        static ThemeSet themes;
        static string difficultiesText;
        static HashSet<string> sample;

        public static string ContentDir => ProjectPaths.Of("Assets/_CubeHaul/Levels/Content");
        public static string TiersDir => Path.Combine(ContentDir, "Tiers");

        /// <summary>The levels (Levels/Content), in file order.</summary>
        public static LevelRepository Content => content ?? (content = LevelRepository.LoadDirectory(ContentDir).ThrowIfErrors());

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

        public static string DifficultiesText =>
            difficultiesText ?? (difficultiesText = File.ReadAllText(ProjectPaths.Of("Assets/_CubeHaul/Levels/difficulties.json")));

        /// <summary>The levels a quick run keeps: cube-hunt's ten and the first and last level of every theme.</summary>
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

        /// <summary>A case of the level <paramref name="key"/>, put in the Content category unless the level is in the sample.</summary>
        public static TestCaseData Tag(TestCaseData data, string key) => InSample(key) ? data : data.SetCategory(ContentCategory);

        public static void Forget()
        {
            content = tiers = withTiers = null;
            themes = null;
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
