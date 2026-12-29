using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Themes;
using CubeHaul.Levels;
using CubeHaul.Levels.Editing;
using CubeHaul.Levels.Generation;
using CubeHaul.Levels.Images;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Every level in five difficulties (docs/DIFFICULTY.md): Very Easy, Easy, Medium, Hard and Extreme, each a level
    /// file of its own with the level's picture (its background busier the harder), each harder than the one below,
    /// baked, solvable and made again the same from its settings, locked like the levels. A difficulty opens when the
    /// one below it is won; the next level opens when a level's Very Easy is won; a win leads to the level's next
    /// difficulty, after Extreme to the next level's Very Easy.
    /// </summary>
    public class DifficultyTests
    {
        const double Dt = 1.0 / 60;

        static string Content => ProjectPaths.Of("Assets/_CubeHaul/Levels/Content");
        static string TiersDir => Path.Combine(Content, "Tiers");
        static LevelRepository Levels() => TestLevels.Content;
        static LevelRepository TierFiles() => TestLevels.Tiers;
        static ThemeSet Themes() => TestLevels.Themes;
        static string DifficultiesText => TestLevels.DifficultiesText;
        static DifficultyTiers Difficulties() => DifficultyTiers.Read(DifficultiesText);

        /// <summary>The game's levels as the library gives them: the levels, then their other difficulties.</summary>
        public static LevelRepository WithTiers() => TestLevels.WithTiers;

        static IEnumerable<string> TierIds => Directory.GetFiles(TiersDir, "*.level.json").Select(f => Path.GetFileName(f).Replace(".level.json", "")).OrderBy(x => x, StringComparer.Ordinal);

        [Test]
        public void EveryLevelOfTheThemesHasFiveDifficultiesOfItsPicture()
        {
            DifficultyTiers tiers = Difficulties();
            Assert.That(tiers.Problems, Is.Empty, string.Join("\n", tiers.Problems));
            Assert.That(DifficultyTiers.Write(tiers), Is.EqualTo(DifficultiesText.Replace("\r\n", "\n")), "read then written: the same file");
            ThemeSet themes = Themes();
            LevelRepository levels = Levels(), files = TierFiles();
            // The retired levels keep theirs (cube-hunt's Strawberry: its files stay as they were published).
            // A level with mechanics has none (Task 60): its own file is the one played.
            string[] themed = themes.Themes.SelectMany(t => t.LevelIds).Where(TestLevels.IsClassic).Concat(themes.Retired).ToArray();
            Assert.That(tiers.Levels, Is.EquivalentTo(themed), "every level of the themes and the retired ones, and only those");
            Assert.That(files.Count, Is.EqualTo(themed.Length * DifficultyTiers.Count), "five files a level");
            foreach (ThemeDefinition theme in themes.Themes)
                foreach (string id in theme.LevelIds.Where(TestLevels.IsClassic))
                {
                    IReadOnlyList<string> five = tiers.TiersOf(id);
                    LevelDefinition level = levels.Get(id);
                    Assert.That(tiers.TryFind(id, out _, out _), Is.False, id + "'s own file is not one of its five (it stays as it was)");
                    for (int k = 0; k < DifficultyTiers.Count; k++)
                    {
                        Assert.That(five[k], Is.EqualTo(id + "-" + DifficultyTiers.Keys[k]));
                        LevelDefinition t = files.Get(five[k]);
                        PictureDefinition expected = TierPictures.ForTier(level.Picture, k, id, tiers.OutsideOnly(id));
                        Assert.That(t.Picture.Width == expected.Width && t.Picture.Height == expected.Height &&
                                    t.Picture.Cells.SequenceEqual(expected.Cells) && t.Picture.Palette.SequenceEqual(expected.Palette), Is.True,
                            five[k] + " is " + id + "'s picture at " + DifficultyTiers.Names[k]);
                        Assert.That((t.Name, t.ThemeId), Is.EqualTo((level.Name, theme.ThemeId)));
                        Assert.That(tiers.TryFind(five[k], out string of, out int tier) && of == id && tier == k, Is.True);
                    }
                }
        }

        /// <summary>
        /// The harder, the busier: Very Easy is the picture as it is; from Easy on the background (the edge's colour, or
        /// the empty space) takes 2, 3, 5 and 7 colours, and the picture itself does not change. Extreme's is cell by
        /// cell: no background cell has the colour of the background cell to its left or above.
        /// </summary>
        [Test]
        public void TheHarderTheBusierTheBackground()
        {
            LevelRepository levels = Levels(), files = TierFiles();
            DifficultyTiers tiers = Difficulties();
            foreach (string id in tiers.Levels)
            {
                PictureDefinition p = levels.Get(id).Picture;
                bool[] background = TierPictures.Background(p, tiers.OutsideOnly(id));
                Assert.That(files.Get(id + "-very-easy").Picture.Cells, Is.EqualTo(p.Cells), id + ": Very Easy is the picture as it is");
                int before = p.Palette.Length;
                for (int k = 1; k < DifficultyTiers.Count; k++)
                {
                    PictureDefinition t = files.Get(id + "-" + DifficultyTiers.Keys[k]).Picture;
                    var colors = new HashSet<string>();
                    for (int i = 0; i < p.Cells.Length; i++)
                    {
                        if (background[i])
                        {
                            Assert.That(t.Cells[i], Is.Not.EqualTo(Cells.Empty), id + ": the background is filled");
                            colors.Add(t.Palette[t.Cells[i]]);
                        }
                        else
                            Assert.That(t.Cells[i] < 0 ? null : t.Palette[t.Cells[i]], Is.EqualTo(p.Cells[i] < 0 ? null : p.Palette[p.Cells[i]]),
                                $"{id} {DifficultyTiers.Keys[k]}: cell {i} of the picture itself stays");
                    }
                    Assert.That(colors.Count, Is.EqualTo(TierPictures.BackgroundColors[k]), $"{id} {DifficultyTiers.Keys[k]}: background colours");
                    Assert.That(t.Palette.Length, Is.GreaterThan(before), id + ": more colours to sort than the difficulty below");
                    Assert.That(t.Palette.Distinct().Count(), Is.EqualTo(t.Palette.Length), "no colour twice");
                    before = t.Palette.Length;
                    if (k == DifficultyTiers.Count - 1)
                        for (int y = 0; y < p.Height; y++)
                            for (int x = 0; x < p.Width; x++)
                            {
                                int i = y * p.Width + x;
                                if (!background[i]) continue;
                                if (x > 0 && background[i - 1]) Assert.That(t.Cells[i], Is.Not.EqualTo(t.Cells[i - 1]), $"{id} extreme: ({x}, {y}) and its left");
                                if (y > 0 && background[i - p.Width]) Assert.That(t.Cells[i], Is.Not.EqualTo(t.Cells[i - p.Width]), $"{id} extreme: ({x}, {y}) and above");
                            }
                }
            }
        }

        [Test]
        public void TheBackgroundsNewColoursStandApart()
        {
            // A 20 x 20 dark board with a red square in the middle.
            var cells = new int[400];
            for (int y = 8; y < 12; y++)
                for (int x = 8; x < 12; x++) cells[y * 20 + x] = 1;
            var p = new PictureDefinition(20, 20, cells, new[] { "#252b50", "#ff586b" });
            Assert.That(TierPictures.Backdrop(p), Is.EqualTo(0));
            Assert.That(TierPictures.ForTier(p, 3, "test").Palette.Length, Is.EqualTo(6), "Hard: the glyph's colour and five for the background");
            PictureDefinition extreme = TierPictures.ForTier(p, 4, "test");
            Assert.That(extreme.Palette.Length, Is.EqualTo(8), "Extreme: the glyph's colour and seven for the background");
            Assert.That(TierPictures.ForTier(p, 4, "test").Cells, Is.EqualTo(extreme.Cells), "the same every time");
            for (int a = 0; a < extreme.Palette.Length; a++)
                for (int b = a + 1; b < extreme.Palette.Length; b++)
                    Assert.That(Distance(extreme.Palette[a], extreme.Palette[b]), Is.GreaterThanOrEqualTo(30), $"{extreme.Palette[a]} and {extreme.Palette[b]}");
            // An empty backdrop is filled with soft colours.
            var hollow = new PictureDefinition(3, 3, new[] { -1, -1, -1, -1, 0, -1, -1, -1, -1 }, new[] { "#e8424f" });
            Assert.That(TierPictures.Backdrop(hollow), Is.EqualTo(Cells.Empty));
            PictureDefinition medium = TierPictures.ForTier(hollow, 1, "x");
            Assert.That(medium.Cells.All(c => c >= 0), Is.True);
            Assert.That(medium.Palette.Length, Is.EqualTo(3));
        }

        /// <summary>No difficulty has a colour the background brought in that the eye takes for one of the others.</summary>
        [Test]
        public void TheBackgroundsNewColoursAreNotTakenForAnother()
        {
            LevelRepository files = TierFiles();
            DifficultyTiers tiers = Difficulties();
            foreach (string id in tiers.Levels)
            {
                HashSet<string> own = new HashSet<string>(files.Get(id + "-very-easy").Picture.Palette);
                for (int k = 1; k < DifficultyTiers.Count; k++)
                {
                    string[] palette = files.Get(tiers.TiersOf(id)[k]).Picture.Palette;
                    foreach (string added in palette.Where(c => !own.Contains(c)))
                        foreach (string other in palette.Where(c => c != added))
                            Assert.That(TierPictures.Difference(added, other), Is.GreaterThanOrEqualTo(TierPictures.MinDifference), $"{id} {DifficultyTiers.Keys[k]}: {added} and {other}");
                }
            }
            // CIEDE2000 itself, against values worked out elsewhere.
            Assert.That(TierPictures.Difference("#73a9c9", "#73a9c9"), Is.Zero);
            Assert.That(TierPictures.Difference("#000000", "#ffffff"), Is.EqualTo(100).Within(0.01));
            Assert.That(TierPictures.Difference("#73a9c9", "#86c6ee"), Is.EqualTo(8.067).Within(0.01));
            Assert.That(TierPictures.Difference("#e8424f", "#e8649c"), Is.EqualTo(17.643).Within(0.01));
            Assert.That(TierPictures.Difference("#fdf1e6", "#fde8d7"), Is.EqualTo(3.978).Within(0.01));
        }

        /// <summary>
        /// A ring on a dark board, and a board that shows through it: with the mark, the pattern stops at the ring and what
        /// is inside it keeps the board's colour.
        /// </summary>
        [Test]
        public void ThePatternStaysOutsideTheObjectWhereTheLevelSaysSo()
        {
            var cells = new int[400];
            for (int y = 5; y < 15; y++)
                for (int x = 5; x < 15; x++) cells[y * 20 + x] = x == 5 || x == 14 || y == 5 || y == 14 ? 1 : 0;
            var p = new PictureDefinition(20, 20, cells, new[] { "#252b50", "#ff586b" });
            bool[] all = TierPictures.Background(p), outside = TierPictures.Background(p, true);
            Assert.That((all.Count(b => b), outside.Count(b => b)), Is.EqualTo((364, 300)), "the 64 cells inside the ring");
            for (int k = 0; k < DifficultyTiers.Count; k++)
            {
                PictureDefinition t = TierPictures.ForTier(p, k, "test", true);
                for (int y = 6; y < 14; y++)
                    for (int x = 6; x < 14; x++) Assert.That(t.Palette[t.Cells[y * 20 + x]], Is.EqualTo("#252b50"), $"{DifficultyTiers.Names[k]}: ({x}, {y})");
                Assert.That(outside.Select((o, i) => o ? t.Cells[i] : -1).Where(c => c >= 0).Distinct().Count(), Is.EqualTo(TierPictures.BackgroundColors[k]), DifficultyTiers.Names[k]);
            }
            // A gap in the ring lets it in, and a picture with nothing inside is the same with or without the mark.
            cells[5 * 20 + 9] = 0;
            Assert.That(TierPictures.Background(new PictureDefinition(20, 20, cells, p.Palette), true).Count(b => b), Is.EqualTo(365));
        }

        [Test]
        public void TheMarkIsKeptInTheDifficultiesFile()
        {
            var five = new Func<string, KeyValuePair<string, string[]>>(id => new KeyValuePair<string, string[]>(id, DifficultyTiers.Keys.Select(k => id + "-" + k).ToArray()));
            DifficultyTiers set = DifficultyTiers.Of(new[] { five("ring"), five("fish") }, id => id == "ring");
            string text = DifficultyTiers.Write(set);
            Assert.That(text, Does.Contain("\"ring-extreme\"], \"background\": \"outside\" }").And.Contain("\"fish-extreme\"] }"));
            DifficultyTiers read = DifficultyTiers.Read(text);
            Assert.That(read.Problems, Is.Empty);
            Assert.That((read.OutsideOnly("ring"), read.OutsideOnly("fish"), read.OutsideOnly("none"), read.OutsideOnly(null)), Is.EqualTo((true, false, false, false)));
            Assert.That(DifficultyTiers.Read(text.Replace("\"outside\"", "\"inside\"")).Problems, Has.Count.EqualTo(1), "nothing else is a background");
        }

        static double Distance(string a, string b)
        {
            int x = Convert.ToInt32(a.Substring(1), 16), y = Convert.ToInt32(b.Substring(1), 16);
            int dr = (x >> 16) - (y >> 16), dg = ((x >> 8) & 255) - ((y >> 8) & 255), db = (x & 255) - (y & 255);
            return Math.Sqrt(dr * dr + dg * dg + db * db);
        }

        /// <summary>
        /// Pictures that are hard at any settings: even their lightest, their Very Easy, is won less often than Easy asks for
        /// (Food's Bibimbap Bowl 62% of the time, the shelf's ten 71 to 88%; docs/DIFFICULTY.md). Their five still each get
        /// harder.
        /// </summary>
        static readonly HashSet<string> HardAtAnySettings = new HashSet<string>
        {
            "food-bibimbap-bowl",
            "ai4-tethered-observation-balloon", "comm-accessible-communication-tablet", "fac-sheet-metal-press-brake", "ma3-because-symbol",
            "parking-meter", "retro-tabletop-token-changer", "soc-video-call", "sym-print-screen-key", "uni-observatory-dome-console", "vending-machine",
        };

        [Test]
        public void EachDifficultyIsHarderThanTheOneBelow()
        {
            DifficultyTiers tiers = Difficulties();
            LevelRepository all = WithTiers();
            var unlabelled = new List<string>();
            foreach (string id in tiers.Levels)
            {
                double[] win = tiers.TiersOf(id).Select(x => all.Get(x).DifficultyMetadata.WinRate).ToArray();
                for (int k = 1; k < DifficultyTiers.Count; k++)
                    Assert.That(win[k], Is.LessThan(win[k - 1]), $"{id}: {DifficultyTiers.Names[k]} is harder than {DifficultyTiers.Names[k - 1]}");
                if (!HardAtAnySettings.Contains(id))
                    Assert.That(DifficultyLabels.FromWinRate(win[0]), Is.EqualTo(DifficultyLabel.Easy), id + "'s Very Easy is easy");
                Assert.That(win[1], Is.LessThan(0.95), id + "'s Easy is no walkover");
                Assert.That(DifficultyLabels.FromWinRate(win[4]), Is.EqualTo(DifficultyLabel.Expert), id + "'s Extreme is for experts");
                // Medium and Hard aim at their labels; a big picture may come out harder (said, not hidden).
                if (DifficultyLabels.FromWinRate(win[2]) != DifficultyLabel.Medium && DifficultyLabels.FromWinRate(win[2]) != DifficultyLabel.Hard) unlabelled.Add(id);
            }
            Assert.That(unlabelled.Count, Is.LessThanOrEqualTo(6), "most levels' Medium is Medium or Hard: " + string.Join(", ", unlabelled));
        }

        static IEnumerable<TestCaseData> Tiers => TestLevels.Cases(TierIds);

        [TestCaseSource(nameof(Tiers))]
        public void EveryDifficultyIsBakedSolvableMadeAgainAndWonByTheCarefulPlayer(string id)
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
            // And the careful player wins it in the game's session, without the booster. (Here, a file a test, rather
            // than every file in one test: over 1500 of them took longer than Unity's three minutes a test.)
            GameSession s = GameSession.For(level);
            s.SetSpeed(3);
            Assert.That((CarefulPlayer.Play(s, Dt), s.SlotBoostUsed), Is.EqualTo((GameStatus.Won, false)), "the careful player wins it in the game's session, without the booster");
        }

        static string SheetsDir => ProjectPaths.Of("docs/levels");
        static IEnumerable<string> ThemedLevelIds => Themes().Themes.SelectMany(t => t.LevelIds);
        static IEnumerable<TestCaseData> ThemedLevels => TestLevels.Cases(ThemedLevelIds);

        /// <summary>docs/levels/&lt;level&gt;.png shows the level's five difficulties as they are (drawn again here, compared pixel by pixel).</summary>
        [TestCaseSource(nameof(ThemedLevels))]
        public void TheLevelsPictureShowsItsFiveDifficulties(string levelId)
        {
            LevelRepository files = TierFiles();
            string board = Themes().Themes.First(t => t.LevelIds.Contains(levelId)).Visual.BoardColor.ToString();
            // A level with mechanics has one picture, its own (Task 60).
            RgbaImage expected = TestLevels.IsClassic(levelId)
                ? LevelPreview.Sheet(Difficulties().TiersOf(levelId).Select(files.Get).ToArray(), DifficultyTiers.Names, board)
                : LevelPreview.Render(Levels().Get(levelId), board);
            string path = Path.Combine(SheetsDir, levelId + ".png");
            Assert.That(File.Exists(path), Is.True, "run the pack tool's previews to draw it");
            RgbaImage shipped = PngCodec.Decode(File.ReadAllBytes(path));
            Assert.That((shipped.Width, shipped.Height), Is.EqualTo((expected.Width, expected.Height)));
            Assert.That(shipped.Rgba.SequenceEqual(expected.Rgba), Is.True, "the picture is up to date (dotnet run --project Tools/dotnet/CubeHaul.LevelPack -- previews)");
        }

        [Test]
        public void TheLevelsPicturesAreListedAndNothingElseIsThere()
        {
            string[] levels = ThemedLevelIds.ToArray();
            string[] there = Directory.GetFiles(SheetsDir).Select(Path.GetFileName).OrderBy(x => x, StringComparer.Ordinal).ToArray();
            Assert.That(there, Is.EquivalentTo(levels.Select(id => id + ".png").Append("README.md")));
            string index = File.ReadAllText(Path.Combine(SheetsDir, "README.md"));
            foreach (string id in levels) Assert.That(index, Does.Contain("](" + id + ".png)"), id);
        }

        [Test]
        public void TheDifficultiesArePublishedAndNeverChange()
        {
            List<PublishedLevel> published = PublishedLevels.Read(File.ReadAllText(ProjectPaths.Of("Assets/_CubeHaul/Levels/published-tiers.json")));
            List<string> problems = PublishedLevels.Compare(published, PublishedLevels.InPublishedOrder(published, PublishedLevels.Of(TierFiles())), out List<PublishedLevel> added);
            Assert.That(problems, Is.Empty, string.Join("\n", problems));
            Assert.That(added, Is.Empty, "new difficulties are published by the pack tool's tiers command");
        }

        [Test]
        public void ABadDifficultiesFileIsReadWithoutThrowing()
        {
            Assert.That(DifficultyTiers.Read("{ nope").Problems, Is.Not.Empty);
            DifficultyTiers odd = DifficultyTiers.Read("{\"format\": \"cubehaul.difficulties\", \"schemaVersion\": 1, \"levels\": [" +
                "{\"level\": \"a\", \"tiers\": [\"a\", \"a-easy\", \"a-medium\", \"a-hard\", \"a-extreme\"]}," +
                "{\"level\": \"b\", \"tiers\": [\"x\", \"y\", \"z\", \"w\", \"v\"]}," +
                "{\"level\": \"c\", \"tiers\": [\"c\", \"c\", \"c-hard\", \"c-extreme\"]}," +
                "{\"level\": \"d\", \"tiers\": [\"d\", \"d-easy\", \"a-medium\", \"d-hard\", \"d-extreme\"]}]}");
            Assert.That(odd.Levels, Is.EqualTo(new[] { "a", "b" }), "a level's five need not carry its own id");
            Assert.That(odd.Problems.Count, Is.EqualTo(2), "c: not five (four was the old count); d: a-medium is a's already");
            Assert.That(odd.TiersOf("c"), Is.Null);
            Assert.That(odd.TiersOf("d"), Is.Null);
            Assert.That(odd.TryFind("a-hard", out string level, out int tier) && level == "a" && tier == 3, Is.True);
            Assert.That((DifficultyTiers.NameOf(0), DifficultyTiers.NameOf(4)), Is.EqualTo(("Very Easy", "Extreme")));
        }

        // ---- What opens what ----

        static LevelCatalog Catalog(PlayerProgress progress = null) => LevelCatalog.For(WithTiers(), progress ?? new PlayerProgress(), Themes(), Difficulties());

        [Test]
        public void EachDifficultyOpensWhenTheOneBelowIsWonAndVeryEasyOpensTheNextLevel()
        {
            LevelCatalog c = Catalog();
            Assert.That(c.Layout.Problems, Is.Empty, string.Join("\n", c.Layout.Problems));
            Assert.That(c.Layout.LevelsOf(0).Count, Is.EqualTo(174), "the theme menu still shows a tile a level (Animals: 24, the ten from LevelsToBeAdded, its expansions' eighty, the forty-eight more and Task 60's twelve)");
            int fish = c.IndexOf("fish-very-easy"), easy = c.IndexOf("fish-easy"), medium = c.IndexOf("fish-medium"),
                hard = c.IndexOf("fish-hard"), extreme = c.IndexOf("fish-extreme");
            int chick = c.IndexOf("chick-very-easy");
            Assert.That((c.TierOf(fish), c.TierOf(easy), c.TierOf(extreme)), Is.EqualTo((0, 1, 4)));
            Assert.That(c.Layout.PositionOf(extreme), Is.EqualTo(c.Layout.PositionOf(fish)), "a difficulty plays at its level's place");
            Assert.That(c.ResumeIndex, Is.EqualTo(fish), "a new player starts on Fish, Very Easy");
            Assert.That((c.IsUnlocked(fish), c.IsUnlocked(easy), c.IsUnlocked(chick)), Is.EqualTo((true, false, false)));

            // Very Easy won: the level's Easy and the next level open; Next leads to Easy.
            Assert.That(c.Complete(fish), Is.EqualTo(easy));
            Assert.That(c.Progress.SelectedLevelId, Is.EqualTo("fish-easy"));
            Assert.That((c.IsUnlocked(easy), c.IsUnlocked(medium), c.IsUnlocked(chick)), Is.EqualTo((true, false, true)));
            int tile = c.IndexOf("fish");
            Assert.That((c.IsDone(tile), c.TiersDone(tile), c.CompletedIn(0)), Is.EqualTo((true, 1, 1)));
            Assert.That(c[tile].IsCompleted, Is.True, "the tile shows the level done");
            Assert.That(c.Complete(easy), Is.EqualTo(medium));
            Assert.That(c.Complete(medium), Is.EqualTo(hard));
            Assert.That(c.Complete(hard), Is.EqualTo(extreme));
            // After Extreme: the next level, from its Very Easy.
            Assert.That(c.Complete(extreme), Is.EqualTo(chick));
            Assert.That(c.TiersDone(tile), Is.EqualTo(5));
            Assert.That(c.CompletedIn(0), Is.EqualTo(1), "a level counts once, however many difficulties are won");

            // A level's own file is not one of its five: Cat's tile opens on cat-very-easy.
            int cat = c.IndexOf("cat"), catStart = c.IndexOf("cat-very-easy"), catExtreme = c.IndexOf("cat-extreme");
            Assert.That((c.TierOf(cat), c.TierStart(cat), c.PlayableOf(cat)), Is.EqualTo((-1, catStart, catStart)));
            Assert.That(c.IsUnlocked(catStart), Is.False);
            c.Complete(chick);
            // Every animal between the Chick and the Cat (the Frog, the Armadillo, … the Toucan).
            foreach (string id in Themes().Find("animals").LevelIds.SkipWhile(i => i != "chick").Skip(1).TakeWhile(i => i != "cat")) c.Complete(c.IndexOf(id + "-very-easy"));
            Assert.That((c.IsUnlocked(catStart), c.IsUnlocked(catExtreme)), Is.EqualTo((true, false)), "Cat opens on its Very Easy; its Extreme waits for its Hard");
            Assert.That(c.NextAfter(c.IndexOf("cat-hard")), Is.EqualTo(catExtreme));
        }

        [Test]
        public void ASaveFromBeforeDifficultiesKeepsItsProgress()
        {
            // Fish and Cat won before there were difficulties (their own files, not one of their five).
            var old = new PlayerProgress { SelectedLevelId = "cat" };
            old.MarkCompleted("fish");
            old.MarkCompleted("cat");
            LevelCatalog c = Catalog(ProgressCodec.Read(ProgressCodec.Write(old)).Progress);
            int cat = c.IndexOf("cat");
            Assert.That(c.IsDone(cat), Is.True, "still done");
            Assert.That(c.IsUnlocked(c.IndexOf("cat-very-easy")), Is.True, "a won level stays open, from its Very Easy");
            Assert.That(c.IsUnlocked(c.IndexOf("cat-easy")), Is.False, "the difficulties in between still open one after another");
            Assert.That(c.IsUnlocked(c.TierStart(c.IndexOf("fox"))), Is.True, "the level after a done one is open (from its Very Easy)");
            Assert.That(c.ResumeIndex, Is.EqualTo(c.IndexOf("cat-very-easy")), "the game reopens on the level it was on, at Very Easy");
        }

        [Test]
        public void TheTopBarKeepsTheDifficultyWhereItCan()
        {
            LevelCatalog c = Catalog();
            foreach (string id in new[] { "fish-very-easy", "fish-easy", "fish-medium", "chick-very-easy" }) c.Complete(c.IndexOf(id));
            // From Fish Medium to Chick: Chick's Medium is not open, its Easy is (Very Easy won).
            Assert.That(c.Browse(c.IndexOf("fish-medium"), +1), Is.EqualTo(c.IndexOf("chick-easy")));
            Assert.That(c.Browse(c.IndexOf("chick-easy"), -1), Is.EqualTo(c.IndexOf("fish-easy")));
            c.UnlockAll = true;
            Assert.That(c.Browse(c.IndexOf("fish-extreme"), +1), Is.EqualTo(c.IndexOf("chick-extreme")));
        }
    }
}
