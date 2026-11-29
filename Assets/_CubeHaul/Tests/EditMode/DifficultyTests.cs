using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Themes;
using CubeHaul.Levels;
using CubeHaul.Levels.Generation;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Every level in four difficulties (docs/DIFFICULTY.md): Easy, Medium, Hard and Extreme, each a level file of its
    /// own with the level's picture, each harder than the one below, baked, solvable and made again the same from its
    /// settings, locked like the levels. A difficulty opens when the one below it is won; the next level opens when a
    /// level's Easy is won; a win leads to the level's next difficulty, after Extreme to the next level's Easy.
    /// </summary>
    public class DifficultyTests
    {
        const double Dt = 1.0 / 60;

        static string Content => ProjectPaths.Of("Assets/_CubeHaul/Levels/Content");
        static string TiersDir => Path.Combine(Content, "Tiers");
        static LevelRepository Levels() => LevelRepository.LoadDirectory(Content).ThrowIfErrors();
        static LevelRepository TierFiles() => LevelRepository.LoadDirectory(TiersDir).ThrowIfErrors();
        static ThemeSet Themes() => ThemeSet.Read(File.ReadAllText(ProjectPaths.Of("Assets/_CubeHaul/Levels/themes.json")));
        static string DifficultiesText => File.ReadAllText(ProjectPaths.Of("Assets/_CubeHaul/Levels/difficulties.json"));
        static DifficultyTiers Difficulties() => DifficultyTiers.Read(DifficultiesText);

        /// <summary>The game's levels as the library gives them: the levels, then their other difficulties.</summary>
        public static LevelRepository WithTiers()
        {
            var sources = new List<LevelSource>();
            foreach (string dir in new[] { Content, TiersDir })
                foreach (string f in Directory.GetFiles(dir, "*.level.json").OrderBy(Path.GetFileName, StringComparer.Ordinal))
                    sources.Add(new LevelSource(Path.GetFileName(f), File.ReadAllText(f)));
            return LevelRepository.Load(sources).ThrowIfErrors();
        }

        static IEnumerable<string> TierIds => Directory.GetFiles(TiersDir, "*.level.json").Select(f => Path.GetFileName(f).Replace(".level.json", "")).OrderBy(x => x, StringComparer.Ordinal);

        [Test]
        public void EveryLevelOfTheThemesHasFourDifficultiesOfItsPicture()
        {
            DifficultyTiers tiers = Difficulties();
            Assert.That(tiers.Problems, Is.Empty, string.Join("\n", tiers.Problems));
            Assert.That(DifficultyTiers.Write(tiers), Is.EqualTo(DifficultiesText.Replace("\r\n", "\n")), "read then written: the same file");
            ThemeSet themes = Themes();
            LevelRepository levels = Levels(), files = TierFiles();
            string[] themed = themes.Themes.SelectMany(t => t.LevelIds).ToArray();
            Assert.That(tiers.Levels, Is.EquivalentTo(themed), "every level of the themes, and only those");
            Assert.That(files.Count, Is.EqualTo(themed.Length * 3), "three more files a level");
            foreach (ThemeDefinition theme in themes.Themes)
                foreach (string id in theme.LevelIds)
                {
                    IReadOnlyList<string> four = tiers.TiersOf(id);
                    LevelDefinition level = levels.Get(id);
                    Assert.That(four.Count(x => x == id), Is.EqualTo(1), id + " is one of its four");
                    for (int k = 0; k < 4; k++)
                    {
                        if (four[k] == id) continue;
                        Assert.That(four[k], Is.EqualTo(id + "-" + DifficultyTiers.Keys[k]));
                        LevelDefinition t = files.Get(four[k]);
                        Assert.That(t.Picture.Width == level.Picture.Width && t.Picture.Height == level.Picture.Height &&
                                    t.Picture.Cells.SequenceEqual(level.Picture.Cells) && t.Picture.Palette.SequenceEqual(level.Picture.Palette), Is.True,
                            four[k] + " is " + id + "'s picture");
                        Assert.That((t.Name, t.ThemeId), Is.EqualTo((level.Name, theme.ThemeId)));
                        Assert.That(tiers.TryFind(four[k], out string of, out int tier) && of == id && tier == k, Is.True);
                    }
                }
        }

        [Test]
        public void EachDifficultyIsHarderThanTheOneBelow()
        {
            DifficultyTiers tiers = Difficulties();
            LevelRepository all = WithTiers();
            var unlabelled = new List<string>();
            foreach (string id in tiers.Levels)
            {
                double[] win = tiers.TiersOf(id).Select(x => all.Get(x).DifficultyMetadata.WinRate).ToArray();
                for (int k = 1; k < 4; k++)
                    Assert.That(win[k], Is.LessThan(win[k - 1]), $"{id}: {DifficultyTiers.Names[k]} is harder than {DifficultyTiers.Names[k - 1]}");
                Assert.That(DifficultyLabels.FromWinRate(win[0]), Is.EqualTo(DifficultyLabel.Easy), id + "'s Easy is easy");
                Assert.That(DifficultyLabels.FromWinRate(win[3]), Is.EqualTo(DifficultyLabel.Expert), id + "'s Extreme is for experts");
                // Medium and Hard aim at their labels; a small picture may not get that far apart (said, not hidden).
                if (DifficultyLabels.FromWinRate(win[1]) != DifficultyLabel.Medium || DifficultyLabels.FromWinRate(win[2]) != DifficultyLabel.Hard) unlabelled.Add(id);
            }
            Assert.That(unlabelled.Count, Is.LessThanOrEqualTo(6), "most levels' Medium and Hard carry their labels: " + string.Join(", ", unlabelled));
        }

        static IEnumerable<string> Tiers => TierIds;

        [TestCaseSource(nameof(Tiers))]
        public void EveryDifficultyIsBakedSolvableAndMadeAgainFromItsSettings(string id)
        {
            string text = File.ReadAllText(Path.Combine(TiersDir, id + ".level.json")).Replace("\r\n", "\n");
            LevelReadResult read = LevelDefinitionReader.Read(text);
            Assert.That(read.Ok, Is.True, string.Join("; ", read.Errors.Select(e => e.ToString())));
            LevelDefinition level = read.Level;
            Assert.That(level.HasStaticTray, Is.True);
            SolveResult greedy = GreedySolver.Solve(level);
            Assert.That(greedy.Solved, Is.True, "solveGreedy wins it");
            Assert.That((level.DifficultyMetadata.Greedy.Ticks, level.DifficultyMetadata.Greedy.Taps), Is.EqualTo((greedy.Ticks, greedy.Taps)));
            // Baked again from its picture and settings: the very same file.
            LevelDefinition bare = level.DeepCopy();
            bare.Tray = null;
            bare.DifficultyMetadata = null;
            Assert.That(LevelBaker.BakeFile(LevelDefinitionWriter.ToJson(bare)).Text, Is.EqualTo(text));
        }

        [Test]
        public void TheCarefulPlayerWinsEveryDifficulty()
        {
            var lost = new List<string>();
            LevelRepository files = TierFiles();
            foreach (string id in files.LevelIds)
            {
                GameSession s = GameSession.For(files.Get(id));
                s.SetSpeed(3);
                if (CarefulPlayer.Play(s, Dt) != GameStatus.Won || s.SlotBoostUsed) lost.Add(id);
            }
            Assert.That(lost, Is.Empty, "in the game's session, without the booster");
        }

        [Test]
        public void TheDifficultiesArePublishedAndNeverChange()
        {
            List<PublishedLevel> published = PublishedLevels.Read(File.ReadAllText(ProjectPaths.Of("Assets/_CubeHaul/Levels/published-tiers.json")));
            List<string> problems = PublishedLevels.Compare(published, PublishedLevels.Of(TierFiles()), out List<PublishedLevel> added);
            Assert.That(problems, Is.Empty, string.Join("\n", problems));
            Assert.That(added, Is.Empty, "new difficulties are published by the pack tool's tiers command");
        }

        [Test]
        public void ABadDifficultiesFileIsReadWithoutThrowing()
        {
            Assert.That(DifficultyTiers.Read("{ nope").Problems, Is.Not.Empty);
            DifficultyTiers odd = DifficultyTiers.Read("{\"format\": \"cubehaul.difficulties\", \"schemaVersion\": 1, \"levels\": [" +
                "{\"level\": \"a\", \"tiers\": [\"a\", \"a-medium\", \"a-hard\", \"a-extreme\"]}," +
                "{\"level\": \"b\", \"tiers\": [\"x\", \"y\", \"z\", \"w\"]}," +
                "{\"level\": \"c\", \"tiers\": [\"c\", \"c\"]}," +
                "{\"level\": \"d\", \"tiers\": [\"d\", \"a-medium\", \"d-hard\", \"d-extreme\"]}]}");
            Assert.That(odd.Levels, Is.EqualTo(new[] { "a" }));
            Assert.That(odd.Problems.Count, Is.EqualTo(3));
            Assert.That(odd.TiersOf("b"), Is.Null);
            Assert.That(odd.TryFind("a-hard", out string level, out int tier) && level == "a" && tier == 2, Is.True);
            Assert.That(DifficultyTiers.NameOf(3), Is.EqualTo("Extreme"));
        }

        // ---- What opens what ----

        static LevelCatalog Catalog(PlayerProgress progress = null) => LevelCatalog.For(WithTiers(), progress ?? new PlayerProgress(), Themes(), Difficulties());

        [Test]
        public void EachDifficultyOpensWhenTheOneBelowIsWonAndEasyOpensTheNextLevel()
        {
            LevelCatalog c = Catalog();
            Assert.That(c.Layout.Problems, Is.Empty, string.Join("\n", c.Layout.Problems));
            Assert.That(c.Layout.LevelsOf(0).Count, Is.EqualTo(8), "the theme menu still shows a tile a level");
            int fish = c.IndexOf("fish"), medium = c.IndexOf("fish-medium"), hard = c.IndexOf("fish-hard"), extreme = c.IndexOf("fish-extreme");
            int chick = c.IndexOf("chick");
            Assert.That((c.TierOf(fish), c.TierOf(medium), c.TierOf(extreme)), Is.EqualTo((0, 1, 3)));
            Assert.That(c.Layout.PositionOf(extreme), Is.EqualTo(c.Layout.PositionOf(fish)), "a difficulty plays at its level's place");
            Assert.That(c.ResumeIndex, Is.EqualTo(fish), "a new player starts on Fish, Easy");
            Assert.That((c.IsUnlocked(fish), c.IsUnlocked(medium), c.IsUnlocked(chick)), Is.EqualTo((true, false, false)));

            // Easy won: the level's Medium and the next level open; Next leads to Medium.
            Assert.That(c.Complete(fish), Is.EqualTo(medium));
            Assert.That(c.Progress.SelectedLevelId, Is.EqualTo("fish-medium"));
            Assert.That((c.IsUnlocked(medium), c.IsUnlocked(hard), c.IsUnlocked(chick)), Is.EqualTo((true, false, true)));
            Assert.That((c.IsDone(fish), c.TiersDone(fish), c.CompletedIn(0)), Is.EqualTo((true, 1, 1)));
            Assert.That(c[fish].IsCompleted, Is.True, "the tile shows the level done");
            Assert.That(c.Complete(medium), Is.EqualTo(hard));
            Assert.That(c.Complete(hard), Is.EqualTo(extreme));
            // After Extreme: the next level, from its Easy.
            Assert.That(c.Complete(extreme), Is.EqualTo(chick));
            Assert.That(c.TiersDone(fish), Is.EqualTo(4));
            Assert.That(c.CompletedIn(0), Is.EqualTo(1), "a level counts once, however many difficulties are won");

            // Cat's own file is its Extreme: its Easy is cat-easy, which opens with the level.
            int cat = c.IndexOf("cat"), catEasy = c.IndexOf("cat-easy");
            Assert.That((c.TierOf(cat), c.TierStart(cat)), Is.EqualTo((3, catEasy)));
            Assert.That(c.IsUnlocked(catEasy), Is.False);
            c.Complete(chick);
            foreach (string id in new[] { "frog", "turtle", "rubber-duck", "penguin" }) c.Complete(c.IndexOf(id));
            Assert.That((c.IsUnlocked(catEasy), c.IsUnlocked(cat)), Is.EqualTo((true, false)), "Cat opens on its Easy; its Extreme waits for its Hard");
            Assert.That(c.NextAfter(c.IndexOf("cat-hard")), Is.EqualTo(cat));
        }

        [Test]
        public void ASaveFromBeforeDifficultiesKeepsItsProgress()
        {
            // Fish and Cat won before there were difficulties: Cat's file is now its Extreme.
            var old = new PlayerProgress { SelectedLevelId = "cat" };
            old.MarkCompleted("fish");
            old.MarkCompleted("cat");
            LevelCatalog c = Catalog(ProgressCodec.Read(ProgressCodec.Write(old)).Progress);
            int cat = c.IndexOf("cat");
            Assert.That(c.IsDone(cat), Is.True, "still done");
            Assert.That(c.IsUnlocked(cat), Is.True, "a won level stays open");
            Assert.That(c.IsUnlocked(c.IndexOf("cat-easy")), Is.True);
            Assert.That(c.IsUnlocked(c.IndexOf("cat-medium")), Is.False, "the difficulties in between still open one after another");
            Assert.That(c.IsUnlocked(c.TierStart(c.IndexOf("fox"))), Is.True, "the level after a done one is open (from its Easy)");
            Assert.That(c.ResumeIndex, Is.EqualTo(cat), "the game reopens where it was");
        }

        [Test]
        public void TheTopBarKeepsTheDifficultyWhereItCan()
        {
            LevelCatalog c = Catalog();
            foreach (string id in new[] { "fish", "fish-medium", "fish-hard", "chick" }) c.Complete(c.IndexOf(id));
            // From Fish Hard to Chick: Chick's Hard is not open, its Medium is (Easy won).
            Assert.That(c.Browse(c.IndexOf("fish-hard"), +1), Is.EqualTo(c.IndexOf("chick-medium")));
            Assert.That(c.Browse(c.IndexOf("chick-medium"), -1), Is.EqualTo(c.IndexOf("fish-medium")));
            c.UnlockAll = true;
            Assert.That(c.Browse(c.IndexOf("fish-extreme"), +1), Is.EqualTo(c.IndexOf("chick-extreme")));
        }
    }
}
