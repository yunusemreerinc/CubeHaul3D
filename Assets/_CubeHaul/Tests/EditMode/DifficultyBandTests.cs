using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Daily;
using CubeHaul.Gameplay.Difficulty;
using CubeHaul.Gameplay.Economy;
using CubeHaul.Gameplay.Endless;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Themes;
using CubeHaul.Levels;
using CubeHaul.Levels.Generation;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Task 56 (docs/DIFFICULTY_BANDS.md): the difficulties a player can choose are what difficulty-bands.json says; every
    /// level made for one meets all its criteria and is won; the same seed gives the same level; a failed generation gives
    /// a ready tray of the same band; the choice is saved, is for the next run only, and no level of the game changes.
    /// </summary>
    public class DifficultyBandTests
    {
        const string FilePath = "Assets/_CubeHaul/Gameplay/Difficulty/difficulty-bands.json";
        static string FileText => File.ReadAllText(ProjectPaths.Of(FilePath));
        static readonly DifficultyBands Bands = DifficultyBands.Read(FileText, out _);
        static readonly EndlessConfig Config = new EndlessConfig(timeoutSeconds: 600); // the tests' machine may be busy
        static readonly DailyPool Pool = DailyPool.Read(File.ReadAllText(ProjectPaths.Of("Assets/_CubeHaul/Levels/daily-pool.json")), out _);
        static readonly DifficultyTiers Tiers = DifficultyTiers.Read(File.ReadAllText(ProjectPaths.Of("Assets/_CubeHaul/Levels/difficulties.json")));
        static readonly string[] Ids = { "easy", "medium", "hard", "expert" };

        static LevelDefinition Find(string id) => TestLevels.WithTiers.TryGet(id, out LevelDefinition level) ? level : null;
        static string Json(EndlessStage s) => LevelDefinitionWriter.ToJson(s.Level);

        static readonly Dictionary<string, DailyPool> pools = new Dictionary<string, DailyPool>();
        static DailyPool PoolOf(string id) => pools.TryGetValue(id, out DailyPool p) ? p : pools[id] = EndlessGenerator.PoolFor(Bands.Find(id), Pool, Find);

        static EndlessStage Make(string band, int stage, int seed = 77, EndlessSource source = EndlessSource.Unknown, EndlessConfig config = null,
            Func<LevelDefinition, CancellationToken, LevelDefinition> bake = null) =>
            EndlessGenerator.Create(1, seed, stage, config ?? Config, PoolOf(band), Find, source, default, bake, Bands, Bands.Find(band), Tiers.TiersOf);

        static LevelDefinition Broken(LevelDefinition level, CancellationToken cancel) => throw new InvalidOperationException("broken");

        // ---- The file ----

        [Test]
        public void TheGameLoadsTheShippedFile()
        {
            Assert.That(DifficultyBands.Read(FileText, out string problem), Is.Not.Null, problem);
            Assert.That(string.Join(",", Bands.Bands.Select(b => b.Id)), Is.EqualTo("easy,medium,hard,expert"));
            string guid = Regex.Match(File.ReadAllText(ProjectPaths.Of(FilePath + ".meta")), "guid: ([0-9a-f]{32})").Groups[1].Value;
            StringAssert.Contains("  difficultyBands: {fileID: 4900000, guid: " + guid + ", type: 3}", File.ReadAllText(ProjectPaths.Of("Assets/_CubeHaul/Levels/LevelLibrary.asset")));
        }

        [TestCase(1.0, "easy")]
        [TestCase(0.9, "easy")]
        [TestCase(0.8999, "medium")]
        [TestCase(0.65, "medium")]
        [TestCase(0.6499, "hard")]
        [TestCase(0.45, "hard")]
        [TestCase(0.4499, "expert")]
        [TestCase(0.1, "expert")]
        [TestCase(0.0999, null)]
        [TestCase(1.01, null)]
        public void AWinRateIsOfOneBandAtMost(double rate, string id)
        {
            Assert.That(Bands.Of(rate)?.Id, Is.EqualTo(id));
            Assert.That(Bands.Bands.Count(b => b.HasWinRate(rate)), Is.EqualTo(id == null ? 0 : 1));
            // The chip in the level shows the game's own label: the two never disagree.
            if (id != null) Assert.That(DifficultyLabels.ToJson(DifficultyLabels.FromWinRate(rate)), Is.EqualTo(Bands.Find(id).Name));
        }

        [Test]
        public void EachBandAsksForMoreThanTheOneAbove()
        {
            for (int i = 1; i < Bands.Bands.Count; i++)
            {
                DifficultyBand a = Bands.Bands[i - 1], b = Bands.Bands[i];
                Assert.That(b.Shuffle.Min >= a.Shuffle.Min && b.Shuffle.Max > a.Shuffle.Max && b.Colors.Min > a.Colors.Min && b.Slots.Min <= a.Slots.Min && b.TargetWinRate < a.TargetWinRate, Is.True, b.Id);
            }
        }

        [TestCase("{", "nope")]
        [TestCase("cubehaul.difficulty-bands", "other")]
        [TestCase("\"schemaVersion\": 1", "\"schemaVersion\": 2")]
        [TestCase("\"algorithm\": 1", "\"algorithm\": 2")]
        [TestCase("\"attempts\": 3", "\"attempts\": 0")]
        [TestCase("\"candidates\": 4", "\"candidates\": 1.5")]
        [TestCase("\"id\": \"medium\"", "\"id\": \"easy\"")]
        [TestCase("\"id\": \"medium\"", "\"id\": \"Medium 1\"")]
        [TestCase("\"name\": \"Medium\"", "\"name\": \"\"")]
        [TestCase("\"max\": 0.9", "\"max\": 0.95")]
        [TestCase("\"max\": 0.9", "\"max\": 0.8")]
        [TestCase("\"target\": 0.78", "\"target\": 0.95")]
        [TestCase("\"target\": 0.78", "\"goal\": 0.78")]
        [TestCase("\"shuffle\": [0.4, 1.6]", "\"shuffle\": [1.6, 0.4]")]
        [TestCase("\"shuffle\": [0.4, 1.6]", "\"shuffle\": 1")]
        [TestCase("\"slots\": [5, 6]", "\"slots\": [0, 6]")]
        [TestCase("\"slots\": [5, 6]", "\"slots\": [5, 5.5]")]
        [TestCase("\"colors\": [3, 18]", "\"colors\": [3, 18, 20]")]
        [TestCase("\"edges\": [\"all\", \"sides\", \"bottom\"]", "\"edges\": [\"all\", \"top\"]")]
        [TestCase("\"edges\": [\"all\", \"sides\", \"bottom\"]", "\"edges\": []")]
        [TestCase("\"mechanics\": [0, 0]", "\"mechanics\": [0, 1]")]
        [TestCase("\"mechanics\": [0, 0]", "\"mechanics\": [0, 0], \"lives\": 1")]
        public void ABadFileIsRefused(string from, string to)
        {
            int at = FileText.IndexOf(from, StringComparison.Ordinal);
            Assert.That(at, Is.GreaterThanOrEqualTo(0));
            Assert.That(DifficultyBands.Read(FileText.Remove(at, from.Length).Insert(at, to), out string problem), Is.Null);
            Assert.That(problem, Is.Not.Empty);
        }

        [Test]
        public void EveryCriterionCounts()
        {
            DifficultyBand hard = Bands.Find("hard");
            LevelDefinition good = Make("hard", 1).Level;
            Assert.That(hard.ProblemWith(good), Is.Null);
            string With(Action<LevelDefinition> change)
            {
                LevelDefinition l = good.DeepCopy();
                change(l);
                return hard.ProblemWith(l);
            }
            StringAssert.Contains("win rate", With(l => l.DifficultyMetadata.WinRate = 0.65));
            StringAssert.Contains("win rate", With(l => l.DifficultyMetadata.WinRate = 0.44));
            StringAssert.Contains("not measured", With(l => l.DifficultyMetadata = null));
            StringAssert.Contains("shuffle", With(l => l.Generation.Shuffle = 2.21));
            StringAssert.Contains("slots", With(l => l.SlotCount = 4));
            StringAssert.Contains("mechanics", With(l => l.Rules = new LevelRules { Mechanics = new[] { Mechanics.IceName } }));
            StringAssert.Contains("colors", With(l => l.Picture.Cells = l.Picture.Cells.Select(c => c % 3).ToArray()));
            StringAssert.Contains("cubes", With(l => l.Picture.Cells = l.Picture.Cells.Select((c, i) => i < 700 ? c : LevelDefinition.Empty).ToArray()));
            StringAssert.Contains("a side", With(l => l.Picture.Width = 60));
            StringAssert.Contains("edges", Bands.Find("easy").ProblemWith(Edged(OpenEdges.Bottom)));
            Assert.That(Bands.Find("easy").ProblemWith(null), Is.Not.Null);
        }

        static LevelDefinition Edged(OpenEdges edges)
        {
            LevelDefinition l = Make("easy", 1).Level.DeepCopy();
            l.Edges = edges;
            return l;
        }

        // ---- The levels ----

        [TestCaseSource(nameof(Ids))]
        public void TheLevelsMadeForABandMeetAllItsCriteria(string id)
        {
            DifficultyBand band = Bands.Find(id);
            DailyPool pool = PoolOf(id); // looked for before the workers start
            Assert.That(pool.Pictures.Count, Is.GreaterThanOrEqualTo(100), "enough pictures for a long run");
            var stages = new EndlessStage[8];
            Parallel.For(0, stages.Length, new ParallelOptions { MaxDegreeOfParallelism = 2 }, i => stages[i] = Make(id, i + 1));
            for (int i = 0; i < stages.Length; i++)
            {
                EndlessStage s = stages[i];
                Assert.That(s, Is.Not.Null, "stage " + (i + 1));
                Assert.That((s.Band, s.Level.LevelId, s.Level.Rules == null), Is.EqualTo((band, "endless-000001-s" + (i + 1), true)));
                Assert.That(band.ProblemWith(s.Level), Is.Null, s.ToString());
                Assert.That(Bands.Of(s.Level.DifficultyMetadata.WinRate), Is.SameAs(band));
                Assert.That(LevelDefinitionReader.Read(Json(s)).Ok, Is.True, "a valid level");
                Assert.That(GreedySolver.Check(s.Level).Solved, Is.True, s.ToString());
                GameSession game = GameSession.For(s.Level);
                Assert.That(CarefulPlayer.Play(game, 1 / 60.0), Is.EqualTo(GameStatus.Won), s.ToString());
                Assert.That(game.SlotBoostUsed, Is.False);
            }
            Assert.That(stages.Count(s => s.Source == EndlessSource.Generated), Is.GreaterThanOrEqualTo(6), "most are made, not ready ones");
        }

        // Pinned: the same on every device and version. Another needs a higher DifficultyBands.Algorithm.
        [TestCase("easy", "na4-glacial-cirque 280703731 Sides 6 0.46")]
        [TestCase("medium", "ca5-fender-mounted-spare 280703731 Sides 5 1.12")]
        [TestCase("hard", "ca5-fender-mounted-spare 263926112 All 5 2.07")]
        [TestCase("expert", "fo3-boat-shaped-khachapuri 289092540 All 4 2.69")]
        public void TheSameSeedGivesTheSameLevel(string id, string pinned)
        {
            EndlessStage first = Make(id, 3, 42);
            Assert.That(Json(Make(id, 3, 42)), Is.EqualTo(Json(first)));
            Assert.That(Json(Make(id, 3, 42, first.Source)), Is.EqualTo(Json(first)), "and once it was started");
            Assert.That(Json(Make(id, 3, 43)), Is.Not.EqualTo(Json(first)));
            LevelDefinition l = first.Level;
            Assert.That(FormattableString.Invariant($"{first.PictureLevelId} {l.Generation.Seed} {l.Edges} {l.SlotCount} {l.Generation.Shuffle}"), Is.EqualTo(pinned));
        }

        [TestCaseSource(nameof(Ids))]
        public void AFailedGenerationGivesAReadyTrayOfTheSameBand(string id)
        {
            var seen = new List<string>();
            for (int stage = 1; stage <= 6; stage++)
            {
                EndlessStage s = Make(id, stage, bake: Broken);
                Assert.That(s.Source, Is.EqualTo(EndlessSource.Baked));
                Assert.That(Bands.Find(id).ProblemWith(s.Level), Is.Null, s.ToString());
                Assert.That(GreedySolver.Check(s.Level).Solved, Is.True, s.ToString());
                if (stage <= 2) Assert.That(Json(Make(id, stage, source: EndlessSource.Baked)), Is.EqualTo(Json(s)), "the same when it is opened again");
                seen.Add(s.PictureLevelId);
            }
            Assert.That(seen.Distinct().Count(), Is.GreaterThanOrEqualTo(5), string.Join(",", seen));
        }

        [Test]
        public void ATrayOfAnotherBandDoesNotCount()
        {
            // The generator gives a winnable tray, but one that measures easy.
            LevelDefinition easy = Make("easy", 1).Level;
            int made = 0;
            EndlessStage s = Make("expert", 1, bake: (level, _) =>
            {
                made++;
                LevelDefinition l = easy.DeepCopy();
                l.LevelId = level.LevelId;
                return l;
            });
            Assert.That((made >= Bands.Attempts, s.Source), Is.EqualTo((true, EndlessSource.Baked)));
            Assert.That(Bands.Find("expert").ProblemWith(s.Level), Is.Null);
        }

        [Test]
        public void ASlowGenerationGivesAReadyTrayOfTheSameBand()
        {
            EndlessStage s = Make("hard", 2, config: new EndlessConfig(timeoutSeconds: 0.05), bake: (level, cancel) =>
            {
                cancel.WaitHandle.WaitOne(TimeSpan.FromSeconds(30));
                cancel.ThrowIfCancellationRequested();
                return null;
            });
            Assert.That((s.Source, Bands.Find("hard").ProblemWith(s.Level)), Is.EqualTo((EndlessSource.Baked, (string)null)));
        }

        [Test]
        public void NoLevelOfTheGameChanges()
        {
            foreach (string id in Ids) Make(id, 5);
            List<PublishedLevel> published = PublishedLevels.Read(File.ReadAllText(ProjectPaths.Of("Assets/_CubeHaul/Levels/published-levels.json")));
            var now = PublishedLevels.Of(TestLevels.WithTiers).ToDictionary(l => l.LevelId, l => l.Sha256);
            Assert.That(published.Where(l => now[l.LevelId] != l.Sha256).Select(l => l.LevelId), Is.Empty);
            List<PublishedLevel> tiers = PublishedLevels.Read(File.ReadAllText(ProjectPaths.Of("Assets/_CubeHaul/Levels/published-tiers.json")));
            Assert.That(tiers.Where(l => now[l.LevelId] != l.Sha256).Select(l => l.LevelId), Is.Empty);
        }

        // ---- The choice and the run ----

        /// <summary>Two cubes: for the tests of a run's rules. It is of the band "tiny", whose settings are its own.</summary>
        static LevelDefinition Tiny(string id)
        {
            LevelDefinition l = LevelDefinitionReader.Read(@"{
  ""schemaVersion"": 1, ""levelId"": """ + id + @""", ""themeId"": ""default"", ""name"": ""Tiny"",
  ""picture"": { ""width"": 1, ""height"": 2, ""palette"": [""#e8424f"", ""#3fb6f2""], ""cells"": [1, 0] },
  ""edges"": ""bottom"", ""slotCount"": 1,
  ""tray"": { ""columns"": [ [ { ""id"": 0, ""color"": 1, ""count"": 1 } ], [ { ""id"": 1, ""color"": 0, ""count"": 1 } ] ] }
}").Level;
            l.DifficultyMetadata = new DifficultyMetadata { WinRate = 0.5, Label = DifficultyLabel.Hard };
            return l;
        }

        static DifficultyBand Loose(string id, double min, double max)
        {
            var any = new BandRange(1, 1000);
            return new DifficultyBand(id, id.ToUpperInvariant(), "About " + id + ".", new BandRange(min, max), min, any, any, any, new[] { OpenEdges.Bottom }, new BandRange(0, 1), new BandRange(1, 1), new BandRange(0, 0));
        }

        static readonly DifficultyBands Two = new DifficultyBands(new[] { Loose("tiny", 0.5, 1), Loose("none", 0, 0.5) });

        static EndlessService Small(PlayerProgress progress, DifficultyBands bands = null, int seed = 7, bool economyOn = true)
        {
            var e = new EconomyService(progress, EconomyConfig.Default, economyOn);
            e.Open();
            return new EndlessService(Config, new DailyPool(new[] { "tiny-a", "tiny-b", "tiny-c" }), Tiny, progress, e, () => seed, null, bands ?? Two);
        }

        static void Win(EndlessService s)
        {
            EndlessStage stage = s.Wait();
            Assert.That(stage, Is.Not.Null);
            s.Begin(stage);
            Assert.That(s.Clear(stage, new LevelResult(stage.Level.LevelId, true), out _), Is.True);
        }

        [Test]
        public void TheChoiceIsForTheNextRunOnly()
        {
            var p = new PlayerProgress();
            using (EndlessService s = Small(p))
            {
                Assert.That((s.Selected, s.RunBand), Is.EqualTo(((DifficultyBand)null, (DifficultyBand)null)), "it rises unless chosen");
                PlayerProgress before = p.Clone();
                Assert.That((s.Select("other"), s.Select(""), s.Select("Tiny"), s.Select(null), p.ContentEquals(before)), Is.EqualTo((false, false, false, false, true)), "not one of them: nothing changes");
                Assert.That((s.Select("tiny"), s.Select("tiny"), s.Selected.Id), Is.EqualTo((true, false, "tiny")));
                s.Start();
                EndlessStage stage = s.Wait();
                Assert.That((s.Run.Difficulty, stage.Band.Id), Is.EqualTo(("tiny", "tiny")));
                s.Begin(stage);
                EndlessRun run = s.Run;
                Assert.That(s.Select(null), Is.True);
                Assert.That((s.Run == run, s.Ready == stage, s.IsCurrent(stage), s.RunBand.Id), Is.EqualTo((true, true, true, "tiny")), "the run being played is as it was");
                Win(s);
                Assert.That(s.Wait().Band.Id, Is.EqualTo("tiny"), "and so are its next stages");
                s.End();
                s.Start();
                Assert.That((s.Run.Difficulty, s.Wait().Band), Is.EqualTo(((string)null, (DifficultyBand)null)));
            }
        }

        [Test]
        public void EachDifficultyHasItsOwnBestAndTheCoinsAreShared()
        {
            var p = new PlayerProgress();
            using (EndlessService s = Small(p))
            {
                int start = p.Wallet.Balance;
                s.Start();
                Win(s);
                s.End();
                Assert.That((s.State.BestStage, EndlessTexts.LastRun(s.State)), Is.EqualTo((1, "Last run: 1 stage · 310 points\nYour best score!")));
                s.Select("tiny");
                Assert.That((EndlessTexts.Best(s.State), EndlessTexts.HomeLine(s.State)), Is.EqualTo(("No stage cleared yet", "New")));
                s.Start();
                Win(s);
                Win(s);
                Win(s);
                s.End();
                Assert.That((s.State.BestStage, s.State.BestOf("tiny").Stage, s.State.BestOf("tiny").Score, s.State.BestOf("none").Stage, s.State.MostStages), Is.EqualTo((1, 3, 960, 0, 3)));
                Assert.That((EndlessTexts.Best(s.State), EndlessTexts.HomeLine(s.State)), Is.EqualTo(("Best: 3 stages · 960 points", "Best: 3")));
                Assert.That((p.Wallet.Balance, s.State.PaidStage), Is.EqualTo((start + 30, 3)), "stage 1 was paid by the first run: an easier difficulty does not pay it again");
            }
        }

        [Test]
        public void ADifficultyTheGameHasNoMoreOnlyEndsTheRun()
        {
            var p = new PlayerProgress();
            using (EndlessService s = Small(p))
            {
                s.Select("tiny");
                s.Start();
                Win(s);
            }
            using (EndlessService s = Small(p, new DifficultyBands(new[] { Loose("other", 0.5, 1) })))
            {
                Assert.That((s.Selected, s.RunBand, s.Wait(), s.HasFailed), Is.EqualTo(((DifficultyBand)null, (DifficultyBand)null, (EndlessStage)null, true)), "never another difficulty's level");
                Assert.That(ProgressCodec.Read(ProgressCodec.Write(p)).Progress.ContentEquals(p), Is.True, "and the save is still good");
                Assert.That((s.End(), s.Start(), s.Run.Difficulty, s.Wait() != null), Is.EqualTo((true, true, (string)null, true)));
            }
        }

        [Test]
        public void ABandWithNoPictureDoesNotStartAStage()
        {
            var far = new DifficultyBands(new[] { new DifficultyBand("far", "Far", "Far.", new BandRange(0, 1), 1, new BandRange(30, 40), new BandRange(1, 9), new BandRange(1, 9), new[] { OpenEdges.All }, new BandRange(0, 1), new BandRange(5, 5), new BandRange(0, 0)) });
            using (EndlessService s = Small(new PlayerProgress(), far))
            {
                s.Select("far");
                s.Start();
                Assert.That((s.Wait(), s.HasFailed, s.Run.Stage), Is.EqualTo(((EndlessStage)null, true, 1)));
            }
        }

        // ---- The save ----

        static PlayerProgress Full() => new PlayerProgress
        {
            Endless = EndlessState.Restore(3, new EndlessRun(3, 1234, 5, 1290, 2, EndlessSource.Baked, "hard"), 9, 2800, 9, 2, 640, out _, "expert",
                new[] { new EndlessBest("easy", 2, 640), new EndlessBest("hard", 4, 1290) }, "easy"),
        };

        [Test]
        public void TheSaveKeepsTheChoice()
        {
            Assert.That(PlayerProgress.CurrentSchemaVersion, Is.EqualTo(11));
            string text = ProgressCodec.Write(Full());
            StringAssert.Contains("\"source\": \"baked\", \"difficulty\": \"hard\" }", text);
            StringAssert.Contains("\"last\": { \"stages\": 2, \"score\": 640, \"difficulty\": \"easy\" }, \"selected\": \"expert\", \"bests\": [{ \"difficulty\": \"easy\", \"stage\": 2, \"score\": 640 }, { \"difficulty\": \"hard\", \"stage\": 4, \"score\": 1290 }] },", text);
            ProgressReadResult read = ProgressCodec.Read(text);
            Assert.That(read.Ok, Is.True, read.Problem);
            Assert.That((read.Progress.ContentEquals(Full()), Full().Clone().ContentEquals(Full())), Is.EqualTo((true, true)));
            PlayerProgress other = Full();
            other.Endless = EndlessState.Restore(3, other.Endless.Run, 9, 2800, 9, 2, 640, out _, "hard", other.Endless.Bests, "easy");
            Assert.That(other.ContentEquals(Full()), Is.False);

            var disk = new MemoryProgressStorage();
            var p = new PlayerProgress();
            string level;
            using (EndlessService s = Small(p))
            {
                s.Select("tiny");
                s.Start();
                level = Json(s.Wait());
                s.Begin(s.Ready);
                new ProgressStore(disk).Save(p);
            }
            using (EndlessService s = Small(new ProgressStore(disk).Load(), seed: 1))
                Assert.That((s.Selected.Id, s.RunBand.Id, Json(s.Wait())), Is.EqualTo(("tiny", "tiny", level)), "opened again: the same");
        }

        [TestCase("\"selected\": \"expert\"", "\"selected\": \"hard\"", "checksum")]
        [TestCase("\"difficulty\": \"hard\" },", "\"difficulty\": null },", "checksum")]
        [TestCase("\"stage\": 2, \"score\": 640", "\"stage\": 3, \"score\": 640", "checksum")]
        [TestCase("\"selected\": \"expert\"", "\"selected\": \"EXPERT!\"", "difficulty is not valid")]
        [TestCase("\"selected\": \"expert\"", "\"selected\": 3", "difficulties are not valid")]
        [TestCase("\"selected\": \"expert\", ", "", "difficulties are not valid")]
        [TestCase("\"difficulty\": \"easy\", \"stage\"", "\"difficulty\": \"hard\", \"stage\"", "best is not valid")]
        [TestCase("\"stage\": 4, \"score\": 1290 }]", "\"stage\": 3, \"score\": 1290 }]", "better than the best")]
        [TestCase("\"stages\": 2", "\"stages\": 3", "better than the best")]
        [TestCase("\"stages\": 2, \"score\": 640, \"difficulty\": \"easy\"", "\"stages\": 2, \"score\": 640", "difficulties are not valid")]
        public void AnEditedSaveIsRefused(string from, string to, string problem)
        {
            string text = ProgressCodec.Write(Full());
            StringAssert.Contains(from, text);
            ProgressReadResult read = ProgressCodec.Read(text.Replace(from, to));
            Assert.That(read.Status, Is.EqualTo(ProgressReadStatus.Corrupt));
            StringAssert.Contains(problem, read.Problem);
        }

        [Test]
        public void ASchema10SaveKeepsItsRun()
        {
            var p = new PlayerProgress { SelectedLevelId = "b2" };
            p.Endless = EndlessState.Restore(3, new EndlessRun(3, 1234, 5, 1290, 2, EndlessSource.Generated), 9, 2800, 9, 9, 2800, out _);
            string sum = ProgressCodec.Checksum(10, "b2", new string[0], 0, new KeyValuePair<string, int>[0], 0, p.Wallet, p.Garage, p.Daily, p.Gift, p.Achievements, p.Weekly, p.Endless);
            string old = ProgressCodec.Write(p).Replace("\"schemaVersion\": 11", "\"schemaVersion\": 10").Replace(", \"difficulty\": null", "").Replace(", \"selected\": null, \"bests\": []", "");
            old = Regex.Replace(old, "\"checksum\": \"[0-9a-f]{8}\"", "\"checksum\": \"" + sum + "\"");
            StringAssert.Contains("\"endless\": { \"runs\": 3, \"run\": { \"number\": 3, \"seed\": 1234, \"stage\": 5, \"score\": 1290, \"retries\": 2, \"source\": \"generated\" }, \"bestStage\": 9, \"bestScore\": 2800, \"paidStage\": 9, \"last\": { \"stages\": 9, \"score\": 2800 } },", old, "as Task 55 wrote it");
            ProgressReadResult read = ProgressCodec.Read(old);
            Assert.That(read.Ok, Is.True, read.Problem);
            Assert.That((read.SchemaVersion, read.Progress.ContentEquals(p), read.Progress.Endless.Run.Difficulty), Is.EqualTo((10, true, (string)null)));
        }

        // ---- The page's words ----

        [Test]
        public void ThePageSaysWhatIsChosen()
        {
            using (EndlessService s = Small(new PlayerProgress(), Bands))
            {
                Assert.That(EndlessTexts.Describe(s), Is.EqualTo("Rising: Starts easy and gets a little harder every stage."));
                s.Select("hard");
                Assert.That(EndlessTexts.Describe(s), Is.EqualTo("Hard: Well mixed, sometimes with fewer open sides. Plan ahead."));
                s.Start();
                Assert.That(EndlessTexts.RunLine(s.Run, Config, s.RunBand), Is.EqualTo("Stage 1 · Hard\n0 points · 3 retries left"));
                s.Select("easy");
                StringAssert.StartsWith("Next run · Easy: ", EndlessTexts.Describe(s));
                StringAssert.StartsWith("Stage 1 · Hard", EndlessTexts.RunLine(s.Run, Config, s.RunBand));
            }
        }
    }
}
