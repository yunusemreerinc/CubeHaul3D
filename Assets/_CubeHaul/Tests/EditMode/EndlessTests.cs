using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Daily;
using CubeHaul.Gameplay.Economy;
using CubeHaul.Gameplay.Endless;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Gameplay.Session;
using CubeHaul.Levels;
using CubeHaul.Levels.Generation;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Task 55 (docs/ENDLESS.md): a run's stages are the same for the same seed, get harder up to a limit and are always
    /// verified; a failed or slow generation gives the baked tray; retries, the end of a run and its coins (each stage
    /// once ever) are kept in the save, and the levels' progress never changes. The screens are in Play Mode
    /// (EndlessSceneTests).
    /// </summary>
    public class EndlessTests
    {
        const string FilePath = "Assets/_CubeHaul/Gameplay/Endless/endless.json";
        static string FileText => File.ReadAllText(ProjectPaths.Of(FilePath));
        static readonly EndlessConfig Config = EndlessConfig.Read(FileText, out _);
        static readonly DailyPool Pool = DailyPool.Read(File.ReadAllText(ProjectPaths.Of("Assets/_CubeHaul/Levels/daily-pool.json")), out _);

        static LevelDefinition Find(string id) => TestLevels.Content.TryGet(id, out LevelDefinition level) ? level : null;
        static string Json(EndlessStage s) => LevelDefinitionWriter.ToJson(s.Level);
        static LevelDefinition NoBake(LevelDefinition level, CancellationToken cancel) => throw new InvalidOperationException("must not be made");

        /// <summary>Two cubes, one slot: for the tests of a run's rules, where the picture does not matter.</summary>
        static LevelDefinition Tiny(string id) => LevelDefinitionReader.Read(@"{
  ""schemaVersion"": 1, ""levelId"": """ + id + @""", ""themeId"": ""default"", ""name"": ""Tiny"",
  ""picture"": { ""width"": 1, ""height"": 2, ""palette"": [""#e8424f"", ""#3fb6f2""], ""cells"": [1, 0] },
  ""edges"": ""bottom"", ""slotCount"": 1,
  ""tray"": { ""columns"": [ [ { ""id"": 0, ""color"": 1, ""count"": 1 } ], [ { ""id"": 1, ""color"": 0, ""count"": 1 } ] ] }
}").Level;

        static EndlessService Small(PlayerProgress progress, bool economyOn = true, EndlessConfig config = null, int seed = 7)
        {
            var e = new EconomyService(progress, EconomyConfig.Default, economyOn);
            e.Open();
            return new EndlessService(config ?? Config, new DailyPool(new[] { "tiny-a", "tiny-b", "tiny-c" }), Tiny, progress, e, () => seed);
        }

        static LevelReward Win(EndlessService s, int help = 0)
        {
            EndlessStage stage = s.Wait();
            Assert.That(stage, Is.Not.Null);
            s.Begin(stage);
            Assert.That(s.Clear(stage, new LevelResult(stage.Level.LevelId, true, hints: help), out LevelReward reward), Is.True);
            return reward;
        }

        static void WinTo(EndlessService s, int stage)
        {
            while (s.Run.Stage <= stage) Win(s);
        }

        // ---- The numbers ----

        [Test]
        public void TheGameLoadsTheShippedFile()
        {
            Assert.That(EndlessConfig.Read(FileText, out string problem), Is.Not.Null, problem);
            string guid = Regex.Match(File.ReadAllText(ProjectPaths.Of(FilePath + ".meta")), "guid: ([0-9a-f]{32})").Groups[1].Value;
            StringAssert.Contains("  endless: {fileID: 4900000, guid: " + guid + ", type: 3}", File.ReadAllText(ProjectPaths.Of("Assets/_CubeHaul/Levels/LevelLibrary.asset")));
        }

        [Test]
        public void EachStageIsHarderUpToALimit()
        {
            EndlessDifficulty before = Config.For(1);
            Assert.That((before.Shuffle, before.TargetWinRate), Is.EqualTo((0.4, 1.0)));
            for (int stage = 2; stage <= 200; stage++)
            {
                EndlessDifficulty d = Config.For(stage);
                Assert.That(d.Shuffle >= before.Shuffle && d.TargetWinRate <= before.TargetWinRate, Is.True, "stage " + stage);
                Assert.That(d.Shuffle <= Config.ShuffleMax && d.TargetWinRate >= Config.WinRateMin, Is.True, "stage " + stage);
                before = d;
            }
            Assert.That((before.Shuffle, before.TargetWinRate), Is.EqualTo((2.6, 0.4)), "the limits");
            // Where each band begins.
            var first = new Dictionary<DifficultyLabel, int>();
            for (int stage = 200; stage >= 1; stage--) first[Config.For(stage).Band] = stage;
            Assert.That((first[DifficultyLabel.Easy], first[DifficultyLabel.Medium], first[DifficultyLabel.Hard], first[DifficultyLabel.Expert]), Is.EqualTo((1, 5, 13, 20)));
            Assert.Throws<ArgumentOutOfRangeException>(() => Config.For(0));
            Assert.That(Config.For(int.MaxValue).Shuffle, Is.EqualTo(2.6));
        }

        [TestCase("{", "nope")]
        [TestCase("cubehaul.endless", "other")]
        [TestCase("\"schemaVersion\": 1", "\"schemaVersion\": 2")]
        [TestCase("\"algorithm\": 2", "\"algorithm\": 3")]
        [TestCase("\"max\": 2.6", "\"max\": 0.1")]
        [TestCase("\"min\": 0.4", "\"min\": 1.5")]
        [TestCase("\"retries\": 3", "\"retries\": -1")]
        [TestCase("\"retries\": 3", "\"retries\": 1.5")]
        [TestCase("\"timeoutSeconds\": 10", "\"timeoutSeconds\": 0")]
        [TestCase("\"coins\": 10", "\"coins\": \"10\"")]
        [TestCase("\"coins\": 10", "\"coins\": 10, \"bonus\": 1")]
        public void ABadFileIsRefused(string from, string to)
        {
            StringAssert.Contains(from, FileText);
            Assert.That(EndlessConfig.Read(FileText.Replace(from, to), out string problem), Is.Null);
            Assert.That(problem, Is.Not.Empty);
        }

        // ---- The stages ----

        [Test]
        public void TwentyFourStagesInARowAreMadeAndSolved()
        {
            var progress = new PlayerProgress();
            var rates = new List<double>();
            var pictures = new HashSet<string>();
            using (var s = new EndlessService(Config, Pool, Find, progress, null, () => 20261225))
            {
                Assert.That(s.Start(), Is.True);
                for (int n = 1; n <= 24; n++)
                {
                    EndlessStage stage = s.Wait();
                    Assert.That(stage, Is.Not.Null, "stage " + n);
                    LevelDefinition level = stage.Level;
                    Assert.That((stage.Stage, level.LevelId, level.ThemeId, level.Rules == null), Is.EqualTo((n, "endless-000001-s" + n, "endless", true)), "classic rules, an id of its own");
                    Assert.That(LevelDefinitionReader.Read(Json(stage)).Ok, Is.True, "a valid level");
                    Assert.That(GreedySolver.Check(level).Solved, Is.True, stage.ToString());
                    GameSession game = GameSession.For(level);
                    Assert.That(CarefulPlayer.Play(game, 1 / 60.0), Is.EqualTo(GameStatus.Won), stage.ToString());
                    Assert.That(game.SlotBoostUsed, Is.False);
                    Assert.That(pictures.Add(stage.PictureLevelId), Is.True, "no picture twice");
                    rates.Add(level.DifficultyMetadata.WinRate);
                    s.Begin(stage);
                    s.PrepareNext();
                    Assert.That(s.Held, Is.LessThanOrEqualTo(2));
                    Assert.That(s.Clear(stage, new LevelResult(level.LevelId, true), out _), Is.True);
                }
                Assert.That((s.Run.Stage, s.State.BestStage), Is.EqualTo((25, 24)));
            }
            Assert.That(rates.Take(6).Average() - rates.Skip(18).Average(), Is.GreaterThan(0.25), "measured, the last are harder than the first");
        }

        [Test]
        public void TheSameSeedAndStageGiveTheSameLevel()
        {
            EndlessStage first = EndlessGenerator.Create(1, 42, 6, Config, Pool, Find);
            Assert.That(first.Source, Is.EqualTo(EndlessSource.Generated));
            Assert.That(Json(EndlessGenerator.Create(1, 42, 6, Config, Pool, Find)), Is.EqualTo(Json(first)));
            Assert.That(Json(EndlessGenerator.Create(1, 42, 6, Config, Pool, Find, EndlessSource.Generated)), Is.EqualTo(Json(first)), "and once it was started");
            // Pinned: the same on every device and version. Another needs a higher EndlessAlgorithm.Version.
            Assert.That((first.PictureLevelId, first.Level.Generation.Seed), Is.EqualTo(("vehicle-three-wheel-delivery-truck", 1565833785)));
            EndlessStage other = EndlessGenerator.Create(1, 43, 6, Config, Pool, Find);
            Assert.That((other.PictureLevelId, other.Level.Generation.Seed), Is.Not.EqualTo((first.PictureLevelId, first.Level.Generation.Seed)));
        }

        [Test]
        public void AFailedGenerationGivesThePicturesBakedTray()
        {
            int made = 0;
            EndlessStage s = EndlessGenerator.Create(1, 42, 6, Config, Pool, Find, bake: (level, _) => ++made == 1 ? throw new InvalidOperationException("broken") : (LevelDefinition)null);
            Assert.That((made, s.Source, s.Level.LevelId), Is.EqualTo((EndlessAlgorithm.Attempts, EndlessSource.Baked, "endless-000001-s6")));
            Assert.That(LevelDefinitionWriter.ToJson(new[] { s.Level }.Select(l => { LevelDefinition c = l.DeepCopy(); c.LevelId = s.PictureLevelId; c.ThemeId = Find(s.PictureLevelId).ThemeId; return c; }).Single()),
                Is.EqualTo(LevelDefinitionWriter.ToJson(Find(s.PictureLevelId))), "the level as it ships, under the stage's id");
            Assert.That(DailyGenerator.IsWinnable(s.Level), Is.True);
            // A tray that cannot be won does not count either.
            EndlessStage bad = EndlessGenerator.Create(1, 42, 6, Config, Pool, Find, bake: (level, _) =>
            {
                LevelDefinition l = level.DeepCopy();
                l.Tray = new TrayDefinition { Columns = new[] { new[] { new BlockDefinition(0, 0, 1) } } };
                return l;
            });
            Assert.That(Json(bad), Is.EqualTo(Json(s)));
        }

        [Test]
        public void ASlowGenerationGivesTheBakedTrayInTime()
        {
            var quick = new EndlessConfig(timeoutSeconds: 0.05);
            int made = 0;
            Func<LevelDefinition, CancellationToken, LevelDefinition> slow = (level, cancel) =>
            {
                made++;
                cancel.WaitHandle.WaitOne(TimeSpan.FromSeconds(30));
                cancel.ThrowIfCancellationRequested();
                return null;
            };
            var watch = Stopwatch.StartNew();
            EndlessStage s = EndlessGenerator.Create(1, 42, 6, quick, Pool, Find, bake: slow);
            Assert.That((s.Source, made), Is.EqualTo((EndlessSource.Baked, 1)), "no second try once the time is up");
            Assert.That(watch.Elapsed, Is.LessThan(TimeSpan.FromSeconds(20)));
            // Started as baked it is the same level again, with nothing made, however fast the device is now.
            Assert.That(Json(EndlessGenerator.Create(1, 42, 6, Config, Pool, Find, EndlessSource.Baked, bake: NoBake)), Is.EqualTo(Json(s)));
            // Started as generated it waits: the time does not turn it into another level.
            EndlessStage kept = EndlessGenerator.Create(1, 42, 6, quick, Pool, Find, EndlessSource.Generated, bake: (level, cancel) =>
            {
                Assert.That(cancel.WaitHandle.WaitOne(200), Is.False, "no limit");
                return LevelBaker.Bake(level, cancel).Level;
            });
            Assert.That(kept.Source, Is.EqualTo(EndlessSource.Generated));
        }

        [Test]
        public void APictureNotThereOrWithMechanicsIsPassedOver()
        {
            string first = EndlessGenerator.Create(1, 42, 1, Config, Pool, Find, EndlessSource.Baked).PictureLevelId;
            EndlessStage next = EndlessGenerator.Create(1, 42, 1, Config, Pool, id => id == first ? null : Find(id), EndlessSource.Baked);
            Assert.That(next.PictureLevelId, Is.Not.EqualTo(first));
            EndlessStage plain = EndlessGenerator.Create(1, 42, 1, Config, Pool, id =>
            {
                LevelDefinition l = Find(id);
                if (id == first) l.Rules = new LevelRules();
                return l;
            }, EndlessSource.Baked);
            Assert.That(plain.PictureLevelId, Is.EqualTo(next.PictureLevelId));
            Assert.That(EndlessGenerator.Create(1, 42, 1, Config, Pool, _ => null), Is.Null, "nothing to make one from");
        }

        [Test]
        public void TheWorkCanBeStoppedAndTriedAgain()
        {
            var progress = new PlayerProgress();
            bool broken = true;
            CancellationToken seen = default;
            var started = new ManualResetEventSlim();
            using (var s = new EndlessService(Config, Pool, id => broken ? throw new IOException("gone") : Find(id), progress, null, () => 5, (level, cancel) =>
            {
                seen = cancel;
                started.Set();
                cancel.WaitHandle.WaitOne(TimeSpan.FromSeconds(30));
                cancel.ThrowIfCancellationRequested();
                return null;
            }))
            {
                s.Prepare();
                Assert.That((s.Held, s.Ready, s.Wait()), Is.EqualTo((0, (EndlessStage)null, (EndlessStage)null)), "nothing without a run");
                s.Start();
                Assert.That(s.Wait(), Is.Null);
                Assert.That((s.HasFailed, s.IsPreparing, s.Run.Stage), Is.EqualTo((true, false, 1)), "no stage begins without one that was solved");
                broken = false;
                s.Prepare();
                Assert.That((s.HasFailed, s.IsPreparing), Is.EqualTo((false, true)), "made off this thread");
                Assert.That(started.Wait(TimeSpan.FromSeconds(20)), Is.True);
                s.End();
                Assert.That(s.Held, Is.Zero);
                Assert.That(seen.WaitHandle.WaitOne(TimeSpan.FromSeconds(5)), Is.True, "the worker is told to stop");
            }
        }

        // ---- The run ----

        [Test]
        public void ARunHasItsRetriesAndEndsOnce()
        {
            var p = new PlayerProgress();
            using (EndlessService s = Small(p))
            {
                Assert.That((s.End(), s.Run), Is.EqualTo((false, (EndlessRun)null)));
                Assert.That((s.Start(), s.Start()), Is.EqualTo((true, false)), "one at a time");
                Assert.That((s.Run.Id, s.Run.Seed, s.Run.Stage, s.Run.Retries), Is.EqualTo(("endless-000001", 7, 1, 3)));
                EndlessStage first = s.Wait();
                Assert.That((s.Begin(first), s.Begin(first), s.Run.Source), Is.EqualTo((true, false, first.Source)));
                Assert.That((s.UseRetry(first), s.Run.Retries, s.Wait() == first), Is.EqualTo((true, 2, true)), "the same stage again");
                Win(s);
                Assert.That((s.Run.Stage, s.Run.Retries, s.Run.Source, s.UseRetry(first)), Is.EqualTo((2, 2, EndlessSource.Unknown, false)), "retries are the run's, not the stage's");
                Assert.That(Json(s.Wait()), Is.Not.EqualTo(Json(first)));
                s.UseRetry(s.Ready);
                s.UseRetry(s.Ready);
                PlayerProgress before = p.Clone();
                Assert.That((s.UseRetry(s.Ready), p.ContentEquals(before)), Is.EqualTo((false, true)), "none left: nothing changes");
                Assert.That((s.End(), s.End()), Is.EqualTo((true, false)));
                Assert.That((s.State.LastStages, s.State.LastScore, s.State.BestStage, s.State.BestScore), Is.EqualTo((1, 310, 1, 310)));
                s.Start();
                Assert.That((s.Run.Id, s.Run.Stage, s.Run.Score, s.Run.Retries, s.State.BestStage), Is.EqualTo(("endless-000002", 1, 0, 3, 1)));
            }
        }

        [Test]
        public void AStageIsClearedOnce()
        {
            var p = new PlayerProgress();
            using (EndlessService s = Small(p))
            {
                s.Start();
                EndlessStage stage = s.Wait();
                PlayerProgress before = p.Clone();
                Assert.That(s.Clear(stage, new LevelResult(stage.Level.LevelId, false), out _), Is.False, "not won");
                Assert.That(s.Clear(stage, new LevelResult("cat", true), out _), Is.False, "another level's");
                Assert.That(s.Clear(null, new LevelResult("cat", true), out _), Is.False);
                Assert.That(p.ContentEquals(before), Is.True);
                var result = new LevelResult(stage.Level.LevelId, true, hints: 1);
                Assert.That(s.Clear(stage, result, out LevelReward reward), Is.True);
                Assert.That((reward.Coins, result.IsRecorded, s.Run.Score), Is.EqualTo((10, true, 210)));
                PlayerProgress after = p.Clone();
                Assert.That(s.Clear(stage, result, out reward), Is.False, "told twice");
                Assert.That(s.Clear(stage, new LevelResult(stage.Level.LevelId, true), out reward), Is.False, "won again");
                Assert.That((reward.Paid, p.ContentEquals(after)), Is.EqualTo((false, true)));
            }
        }

        [Test]
        public void AStagePaysOnceEverAndOnlyTheFirstOnes()
        {
            var p = new PlayerProgress();
            var config = new EndlessConfig(stageCoins: 10, paidStages: 4);
            using (EndlessService s = Small(p, config: config))
            {
                int start = p.Wallet.Balance;
                s.Start();
                WinTo(s, 2);
                Assert.That(p.Wallet.Balance, Is.EqualTo(start + 20));
                Assert.That((s.Economy.Journal.Last().Subject, s.Economy.Journal.Last().Source), Is.EqualTo(("endless", "endless-stage-2")));
                s.End();
                s.Start();
                WinTo(s, 2);
                Assert.That(p.Wallet.Balance, Is.EqualTo(start + 20), "the same stages in a new run pay nothing");
                WinTo(s, 9);
                Assert.That((p.Wallet.Balance, s.State.PaidStage), Is.EqualTo((start + 40, 4)), "and no more after the last paid stage");
                Assert.That(EndlessTexts.Reward(s), Is.Empty);
            }
        }

        [Test]
        public void CoinsThatCannotBePaidWaitForALaterStage()
        {
            var p = new PlayerProgress();
            using (EndlessService off = Small(p, economyOn: false))
            {
                off.Start();
                WinTo(off, 3);
                Assert.That((off.State.BestStage, off.State.PaidStage, p.Wallet.TransactionSequence), Is.EqualTo((3, 0, 0)));
                off.End();
            }
            using (EndlessService on = Small(p))
            {
                int start = p.Wallet.Balance;
                on.Start();
                Assert.That((Win(on).Coins, Win(on).Coins, p.Wallet.Balance), Is.EqualTo((30, 0, start + 30)), "the three owed, once");
            }
            var full = new PlayerProgress { Wallet = Wallet.Restore(int.MaxValue - 15, 3, true, null) };
            using (EndlessService s = Small(full))
            {
                s.Start();
                Assert.That(Win(s).Coins, Is.EqualTo(10));
                LevelReward refused = Win(s);
                Assert.That((refused.Paid, refused.Refusal, s.Run.Stage), Is.EqualTo((false, WalletRefusal.Overflow, 3)), "the stage counts, the coins wait");
                full.Wallet.TryDebit(100, "hint", out _);
                Assert.That(Win(s).Coins, Is.EqualTo(20));
            }
        }

        [Test]
        public void TheLevelsProgressDoesNotChange()
        {
            var p = new PlayerProgress { SelectedLevelId = "fish" };
            p.MarkCompleted("fish");
            using (EndlessService s = Small(p))
            {
                s.Start();
                WinTo(s, 5);
                s.End();
            }
            Assert.That((p.SelectedLevelId, p.CompletedLevelIds.Single(), p.StarredLevelIds.Count()), Is.EqualTo(("fish", "fish", 0)));
            Assert.That((p.Weekly.Week.HasValue, p.Achievements.ContentEquals(new PlayerProgress().Achievements), p.Daily.Days.Count), Is.EqualTo((false, true, 0)));
            Assert.That(TestLevels.Content.LevelIds.Any(id => id.StartsWith(EndlessState.IdPrefix, StringComparison.Ordinal)), Is.False, "no level has such an id");
        }

        [Test]
        public void ALongRunHoldsTwoStagesAtMost()
        {
            var p = new PlayerProgress();
            using (EndlessService s = Small(p))
            {
                s.Start();
                for (int n = 1; n <= 400; n++)
                {
                    EndlessStage stage = s.Wait();
                    s.Begin(stage);
                    s.PrepareNext();
                    s.PrepareNext();
                    Assert.That(s.Held, Is.EqualTo(2));
                    Assert.That(s.Clear(stage, new LevelResult(stage.Level.LevelId, true), out _), Is.True);
                    s.Prepare();
                    Assert.That(s.Held, Is.LessThanOrEqualTo(2));
                }
                Assert.That((s.Run.Stage, s.State.BestStage, s.State.PaidStage), Is.EqualTo((401, 400, 30)));
                Assert.That(ProgressCodec.Read(ProgressCodec.Write(p)).Progress.ContentEquals(p), Is.True);
                Assert.That(ProgressCodec.Write(p).Length, Is.LessThan(2000), "the save does not grow with the run");
                s.End();
                Assert.That(s.Held, Is.Zero);
            }
        }

        // ---- The save ----

        [Test]
        public void ARunGoesOnWhenTheGameIsOpenedAgain()
        {
            var disk = new MemoryProgressStorage();
            var p = new PlayerProgress();
            string stage3;
            using (EndlessService s = Small(p, seed: 99))
            {
                s.Start();
                WinTo(s, 2);
                s.Begin(s.Wait());
                s.UseRetry(s.Ready);
                stage3 = Json(s.Ready);
                new ProgressStore(disk).Save(p);
                Win(s); // closed before a save: the stage and its coins are lost together
            }
            PlayerProgress reopened = new ProgressStore(disk).Load();
            int coins = reopened.Wallet.Balance;
            using (EndlessService s = Small(reopened, seed: 1))
            {
                Assert.That((s.Run.Id, s.Run.Seed, s.Run.Stage, s.Run.Score, s.Run.Retries), Is.EqualTo(("endless-000001", 99, 3, 630, 2)));
                Assert.That(Json(s.Wait()), Is.EqualTo(stage3), "the same level");
                Win(s);
                Assert.That(reopened.Wallet.Balance, Is.EqualTo(coins + 10), "paid once");
            }
        }

        [Test]
        public void TheSaveKeepsItAll()
        {
            var p = new PlayerProgress();
            StringAssert.Contains("\"endless\": { \"runs\": 0, \"run\": null, \"bestStage\": 0, \"bestScore\": 0, \"paidStage\": 0, \"last\": null, \"selected\": null, \"bests\": [] },", ProgressCodec.Write(p));
            p.Endless = EndlessState.Restore(3, new EndlessRun(3, 1234, 5, 1290, 2, EndlessSource.Baked), 9, 2800, 9, 9, 2800, out string problem);
            Assert.That(problem, Is.Null);
            string text = ProgressCodec.Write(p);
            StringAssert.Contains("\"run\": { \"number\": 3, \"seed\": 1234, \"stage\": 5, \"score\": 1290, \"retries\": 2, \"source\": \"baked\", \"difficulty\": null }", text);
            StringAssert.Contains("\"last\": { \"stages\": 9, \"score\": 2800, \"difficulty\": null }", text);
            ProgressReadResult read = ProgressCodec.Read(text);
            Assert.That(read.Ok, Is.True, read.Problem);
            Assert.That((read.Progress.ContentEquals(p), p.Clone().ContentEquals(p), p.ContentEquals(new PlayerProgress())), Is.EqualTo((true, true, false)));
        }

        [TestCase("\"stage\": 5", "\"stage\": 6", "checksum")]
        [TestCase("\"seed\": 1234", "\"seed\": 1235", "checksum")]
        [TestCase("\"retries\": 2", "\"retries\": 3", "checksum")]
        [TestCase("\"source\": \"baked\"", "\"source\": \"generated\"", "checksum")]
        [TestCase("\"source\": \"baked\"", "\"source\": \"other\"", "run is not valid")]
        [TestCase("\"stage\": 5", "\"stage\": 0", "run is not valid")]
        [TestCase("\"stage\": 5", "\"stage\": 50", "better than the best")]
        [TestCase("\"number\": 3", "\"number\": 2", "run is not valid")]
        [TestCase("\"paidStage\": 9", "\"paidStage\": 0", "checksum")]
        [TestCase("\"paidStage\": 9", "\"paidStage\": 10", "not cleared")]
        [TestCase("\"runs\": 3", "\"runs\": -1", "number is not valid")]
        [TestCase("\"last\": { \"stages\": 9", "\"last\": { \"stages\": 10", "better than the best")]
        [TestCase("\"endless\":", "\"present\":", "no endless")]
        public void AnEditedSaveIsRefused(string from, string to, string problem)
        {
            var p = new PlayerProgress { Endless = EndlessState.Restore(3, new EndlessRun(3, 1234, 5, 1290, 2, EndlessSource.Baked), 9, 2800, 9, 9, 2800, out _) };
            string text = ProgressCodec.Write(p);
            StringAssert.Contains(from, text);
            ProgressReadResult read = ProgressCodec.Read(text.Replace(from, to));
            Assert.That(read.Status, Is.EqualTo(ProgressReadStatus.Corrupt));
            StringAssert.Contains(problem, read.Problem);
        }

        [Test]
        public void ASchema9SaveReadsWithNoRunAndLosesNothing()
        {
            var p = new PlayerProgress { SelectedLevelId = "b2" };
            p.Achievements.Unlock("levels-1", 1, true);
            var none = new KeyValuePair<string, int>[0];
            string Sum(EndlessState e) => ProgressCodec.Checksum(9, "b2", new string[0], 0, none, 0, p.Wallet, p.Garage, p.Daily, p.Gift, p.Achievements, p.Weekly, e);
            Assert.That(Sum(EndlessState.Restore(1, null, 1, 310, 0, 1, 310, out _)), Is.EqualTo(Sum(null)), "not before schema 10");
            string old = Regex.Replace(ProgressCodec.Write(p).Replace("\"schemaVersion\": " + PlayerProgress.CurrentSchemaVersion, "\"schemaVersion\": 9"), "  \"endless\": .*\n", "");
            old = Regex.Replace(old, "\"checksum\": \"[0-9a-f]{8}\"", "\"checksum\": \"" + Sum(null) + "\"");
            StringAssert.DoesNotContain("endless", old);
            ProgressReadResult read = ProgressCodec.Read(old);
            Assert.That(read.Ok, Is.True, read.Problem);
            Assert.That((read.SchemaVersion, read.Progress.ContentEquals(p)), Is.EqualTo((9, true)));
        }

        // ---- The screen's words ----

        [Test]
        public void ThePageSaysWhereTheRunIs()
        {
            var p = new PlayerProgress();
            using (EndlessService s = Small(p))
            {
                Assert.That((EndlessTexts.HomeLine(s.State), EndlessTexts.Best(s.State)), Is.EqualTo(("New", "No stage cleared yet")));
                Assert.That(EndlessTexts.Reward(s), Is.EqualTo("+10 coins for each new stage, up to stage 30"));
                s.Start();
                Assert.That((EndlessTexts.HomeLine(s.State), EndlessTexts.RunLine(s.Run, Config)), Is.EqualTo(("Stage 1", "Stage 1 · Easy\n0 points · 3 retries left")));
                EndlessStage stage = s.Wait();
                Assert.That(EndlessTexts.StageTitle(stage), Is.EqualTo("Stage 1 · Tiny"));
                var result = new LevelResult(stage.Level.LevelId, true);
                s.Clear(stage, result, out _);
                StringAssert.EndsWith("\nStage 1 cleared: +310 points · 310 in all", EndlessTexts.WonBody(stage, result, s.State));
                Assert.That((EndlessTexts.RetryLabel(2), EndlessTexts.RetryLabel(0)), Is.EqualTo(("Retry (2)", "End run")));
                Assert.That((EndlessTexts.LeaveHint(1), EndlessTexts.LeaveHint(0)), Is.EqualTo(("It costs a retry: 1 retry left.", "No retries left: the run ends.")));
                s.End();
                Assert.That((EndlessTexts.HomeLine(s.State), EndlessTexts.Best(s.State)), Is.EqualTo(("Best: 1", "Best: 1 stage · 310 points")));
                Assert.That(EndlessTexts.LastRun(s.State), Is.EqualTo("Last run: 1 stage · 310 points\nYour best score!"));
            }
        }
    }
}
