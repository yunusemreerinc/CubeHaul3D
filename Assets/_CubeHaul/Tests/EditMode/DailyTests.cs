using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Daily;
using CubeHaul.Gameplay.Economy;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Gameplay.Session;
using CubeHaul.Levels;
using CubeHaul.Levels.Generation;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Task 51 (docs/DAILY.md): the Daily Puzzle. A day is a UTC date; the same algorithm version and date give the same,
    /// verified puzzle; a failed generation falls back to a baked one; a day is recorded and paid once, whatever the
    /// clock does; the levels' progress never changes. The driver's wiring and Home are in Play Mode (DailySceneTests).
    /// </summary>
    public class DailyTests
    {
        static string PoolText => File.ReadAllText(ProjectPaths.Of("Assets/_CubeHaul/Levels/daily-pool.json"));
        static DailyPool pool;
        static DailyPool Pool => pool ?? (pool = DailyPool.Read(PoolText, out _));

        static LevelDefinition Find(string id) => TestLevels.Content.TryGet(id, out LevelDefinition level) ? level : null;
        static DailyDay Day(string id)
        {
            Assert.That(DailyDay.TryParse(id, out DailyDay day), Is.True, id);
            return day;
        }

        static readonly DailyDay Dec24 = DailyDay.Of(new DateTime(2026, 12, 24, 0, 0, 0, DateTimeKind.Utc));
        static DailyPuzzle puzzle;
        /// <summary>December 24's puzzle, made once for the tests that only play it.</summary>
        static DailyPuzzle Puzzle => puzzle ?? (puzzle = DailyGenerator.Create(Dec24, Pool, Find));

        /// <summary>A small puzzle for another day (the ledger does not look at the level).</summary>
        static DailyRun RunOf(DailyDay day)
        {
            LevelDefinition level = Puzzle.Level.DeepCopy();
            level.LevelId = day.LevelId;
            return new DailyRun(new DailyPuzzle(day, level, Puzzle.PictureLevelId, DailySource.Generated, 1));
        }

        static LevelResult Win(DailyRun run, int help = 0) => new LevelResult(run.Day.LevelId, true, hints: help);

        static EconomyService OpenEconomy(PlayerProgress progress)
        {
            var e = new EconomyService(progress, EconomyConfig.Default, true);
            e.Open();
            return e;
        }

        // ---- The day ----

        [Test]
        public void ADayIsTheUtcDate()
        {
            var last = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc);
            Assert.That(DailyDay.Of(last).Id, Is.EqualTo("2026-12-31"));
            Assert.That(DailyDay.Of(last.AddSeconds(1)).Id, Is.EqualTo("2027-01-01"), "a new day at 00:00 UTC");
            Assert.That(DailyDay.Of(last.AddSeconds(1)).Number, Is.EqualTo(DailyDay.Of(last).Number + 1));
            Assert.That(DailyDay.Of(last).LevelId, Is.EqualTo("daily-2026-12-31"));
            Assert.That(DailyDay.UntilNext(last), Is.EqualTo(TimeSpan.FromSeconds(1)));
            Assert.That(DailyDay.UntilNext(last.AddSeconds(1)), Is.EqualTo(TimeSpan.FromDays(1)));
            // The same moment as a local time is the same day, whatever this machine's time zone.
            Assert.That(DailyDay.Of(last.ToLocalTime()), Is.EqualTo(DailyDay.Of(last)));
            Assert.That(DailyDay.UntilNext(last.ToLocalTime()), Is.EqualTo(TimeSpan.FromSeconds(1)));
        }

        [Test]
        public void ADayIsReadBackOnlyFromItsOwnForm()
        {
            Assert.That(Day("2028-02-29").Id, Is.EqualTo("2028-02-29"));
            foreach (string bad in new[] { null, "", "2026-2-3", "2026-02-30", "24.12.2026", "2026-12-24T00:00:00Z", " 2026-12-24" })
                Assert.That(DailyDay.TryParse(bad, out _), Is.False, bad ?? "null");
        }

        [Test]
        public void TheTextsSayWhenTheNextOneComes()
        {
            Assert.That(DailyTexts.Countdown(new TimeSpan(5, 11, 30)), Is.EqualTo("5 h 12 min"));
            Assert.That(DailyTexts.Countdown(TimeSpan.FromMinutes(60)), Is.EqualTo("1 h 0 min"));
            Assert.That(DailyTexts.Countdown(TimeSpan.FromMinutes(12)), Is.EqualTo("12 min"));
            Assert.That(DailyTexts.Countdown(TimeSpan.FromSeconds(30)), Is.EqualTo("under a minute"));
            var ledger = new DailyLedger();
            TimeSpan left = TimeSpan.FromHours(2);
            Assert.That(DailyTexts.HomeLine(ledger, Dec24, left), Is.EqualTo("Dec 24 · next in 2 h 0 min (00:00 UTC)"));
            ledger.Record(Dec24, 3, 0);
            Assert.That(DailyTexts.HomeLine(ledger, Dec24, left), Is.EqualTo("Solved · next in 2 h 0 min (00:00 UTC)"));
            Assert.That(DailyTexts.HomeLine(ledger, Day("2026-12-20"), left), Is.EqualTo("Dec 20 · you already won Dec 24"));
            Assert.That(DailyTexts.Title(Dec24), Is.EqualTo("Daily · Dec 24"));
        }

        // ---- The pool and the seed ----

        [Test]
        public void ThePoolHoldsClassicPicturesOfTheGame()
        {
            Assert.That(DailyPool.Read(PoolText, out string problem), Is.Not.Null, problem);
            Assert.That(Pool.Pictures.Count, Is.GreaterThanOrEqualTo(100));
            foreach (string id in Pool.Pictures)
            {
                LevelDefinition level = Find(id);
                Assert.That(level, Is.Not.Null, id + " is a level of the game");
                Assert.That(level.HasMechanics, Is.False, id);
                Assert.That(level.Tray, Is.Not.Null, id + " has a baked tray to fall back to");
            }
            Assert.That(TestLevels.Content.LevelIds.Any(id => id.StartsWith(DailyDay.LevelIdPrefix, StringComparison.Ordinal)), Is.False, "no level takes a day's id");
        }

        [Test]
        public void EveryPictureComesOnceBeforeAnyComesAgain()
        {
            int n = Pool.Pictures.Count, round = Dec24.Number / n;
            string[] first = Enumerable.Range(0, n).Select(i => Pool.PictureFor(new DailyDay(round * n + i))).ToArray();
            Assert.That(first, Is.EquivalentTo(Pool.Pictures));
            string[] next = Enumerable.Range(0, n).Select(i => Pool.PictureFor(new DailyDay((round + 1) * n + i))).ToArray();
            Assert.That(next, Is.EquivalentTo(Pool.Pictures));
            Assert.That(next, Is.Not.EqualTo(first), "each round in an order of its own");
        }

        [TestCase("\"algorithm\": 2", "\"algorithm\": 3", "algorithm")]
        [TestCase("\"schemaVersion\": 1", "\"schemaVersion\": 2", "schemaVersion")]
        [TestCase("cubehaul.daily-pool", "cubehaul.other", "daily pool")]
        [TestCase("\"pictures\"", "\"images\"", "pictures")]
        [TestCase("\"chick\"", "7", "picture")]
        [TestCase("\"chick\"", "\"cat\"", "twice")]
        public void ABadPoolIsRefused(string from, string to, string problem)
        {
            StringAssert.Contains(from, PoolText);
            Assert.That(DailyPool.Read(PoolText.Replace(from, to), out string said), Is.Null);
            StringAssert.Contains(problem, said);
            Assert.That(DailyPool.Read("{", out _), Is.Null);
        }

        /// <summary>
        /// The published days: algorithm version 2 must go on giving these. If this fails, the pool, the settings or the
        /// generator changed: give DailyAlgorithm a new Version (and the pool file with it) rather than new numbers here.
        /// </summary>
        [TestCase("2026-12-24", "ca9-fixed-triangle-window-divider", 1237969546, "6275e2e0")]
        [TestCase("2027-01-01", "fo5-stroopwafel-caramel-seam", 1475470197, "573afd13")]
        [TestCase("2028-02-29", "ca6-three-piece-rear-glass", 920231243, "e618d5b8")]
        public void AVersionAndADateAlwaysGiveTheSamePuzzle(string date, string picture, int seed, string tray)
        {
            DailyPuzzle a = DailyGenerator.Create(Day(date), Pool, Find);
            Assert.That((a.PictureLevelId, a.Seed, Fingerprint(a.Level), a.Source), Is.EqualTo((picture, seed, tray, DailySource.Generated)));
            DailyPuzzle b = DailyGenerator.Create(Day(date), DailyPool.Read(PoolText, out _), Find);
            Assert.That(LevelDefinitionWriter.ToJson(b.Level), Is.EqualTo(LevelDefinitionWriter.ToJson(a.Level)), "made twice, the same level");
        }

        static string Fingerprint(LevelDefinition level)
        {
            uint h = 2166136261;
            foreach (char c in string.Join("|", level.Tray.Columns.Select(col => string.Join(",", col.Select(b => $"{b.Id}:{b.Color}:{b.Count}")))))
            {
                h ^= c;
                h *= 16777619;
            }
            return h.ToString("x8");
        }

        [Test]
        public void TheSeedChangesWithTheDayAndTheAttempt()
        {
            int[] seeds = Enumerable.Range(0, 400).Select(i => DailyAlgorithm.SeedFor(new DailyDay(Dec24.Number + i))).ToArray();
            Assert.That(seeds.Distinct().Count(), Is.EqualTo(seeds.Length));
            Assert.That(seeds.All(s => s >= 0), Is.True);
            Assert.That(DailyAlgorithm.SeedFor(Dec24, 1), Is.Not.EqualTo(DailyAlgorithm.SeedFor(Dec24)));
        }

        // ---- The puzzle ----

        [Test]
        public void ADaysPuzzleIsAValidWinnableLevelOfItsOwn()
        {
            LevelDefinition level = Puzzle.Level;
            Assert.That((level.LevelId, level.ThemeId, level.HasMechanics), Is.EqualTo(("daily-2026-12-24", "daily", false)));
            LevelReadResult read = LevelDefinitionReader.Read(LevelDefinitionWriter.ToJson(level));
            Assert.That(read.Ok, Is.True, string.Join("; ", read.Errors));
            Assert.That(GreedySolver.Check(level).Solved, Is.True);
            foreach (int speed in new[] { 1, 2, 3 })
            {
                GameSession game = GameSession.For(level);
                game.SetSpeed(speed);
                Assert.That(CarefulPlayer.Play(game, 1 / 60.0), Is.EqualTo(GameStatus.Won), $"{speed}x");
                Assert.That(game.SlotBoostUsed, Is.False);
            }
            // The level the picture is from is as it was.
            Assert.That(TestLevels.Content.IndexOf(level.LevelId), Is.EqualTo(-1));
            Assert.That(Find(Puzzle.PictureLevelId).LevelId, Is.EqualTo(Puzzle.PictureLevelId));
        }

        static LevelDefinition Unwinnable(LevelDefinition level)
        {
            LevelDefinition broken = level.DeepCopy();
            broken.Tray = Find(TestLevels.Content.LevelIds.First()).Tray;
            broken.Tray.Columns = broken.Tray.Columns.Take(1).ToArray(); // trucks missing: the picture cannot be emptied
            return broken;
        }

        [Test]
        public void AFailedGenerationFallsBackToTheBakedTray()
        {
            string picture = Pool.PictureFor(Dec24);
            LevelDefinition source = Find(picture);
            var seeds = new List<int>();
            var bakes = new Func<LevelDefinition, CancellationToken, LevelDefinition>[]
            {
                (l, _) => null,
                (l, _) => throw new InvalidOperationException("no tray"),
                (l, _) => l, // no tray made
                (l, _) => Unwinnable(l), // says it worked, but cannot be won
                (l, _) =>
                {
                    seeds.Add(l.Generation.Seed);
                    return null;
                },
            };
            foreach (var bake in bakes)
            {
                DailyPuzzle p = DailyGenerator.Create(Dec24, Pool, Find, default, bake);
                Assert.That((p.Source, p.PictureLevelId, p.Level.LevelId), Is.EqualTo((DailySource.Baked, picture, "daily-2026-12-24")));
                Assert.That(Fingerprint(p.Level), Is.EqualTo(Fingerprint(source)), "the published level's own tray");
                Assert.That(DailyGenerator.IsWinnable(p.Level), Is.True);
            }
            Assert.That(seeds, Is.EqualTo(new[] { DailyAlgorithm.SeedFor(Dec24, 0), DailyAlgorithm.SeedFor(Dec24, 1) }), "a seed an attempt");
        }

        [Test]
        public void APictureTheGameDoesNotHaveGivesWayToTheNext()
        {
            string first = Pool.PictureFor(Dec24), second = Pool.PictureFor(Dec24, 1);
            DailyPuzzle p = DailyGenerator.Create(Dec24, Pool, id => id == first ? null : Find(id), default, (l, _) => null);
            Assert.That(p.PictureLevelId, Is.EqualTo(second));
            Assert.That(DailyGenerator.Create(Dec24, Pool, _ => null), Is.Null, "no picture at all: no puzzle, nothing thrown");
        }

        // ---- The service: the clock and the background ----

        [Test]
        public void TheServiceKeepsADaysPuzzleAndMakesANewOneAtMidnight()
        {
            DateTime now = new DateTime(2026, 12, 24, 23, 59, 0, DateTimeKind.Utc);
            int made = 0;
            using (var daily = new DailyService(Pool, Find, () => now, (l, _) =>
            {
                Interlocked.Increment(ref made);
                return null;
            }))
            {
                Assert.That((daily.Ready, daily.IsPreparing, daily.HasFailed), Is.EqualTo(((DailyPuzzle)null, false, false)), "nothing until it is asked for");
                DailyPuzzle first = daily.Wait();
                Assert.That(first.Day, Is.EqualTo(Dec24));
                daily.Prepare();
                Assert.That(daily.Ready, Is.SameAs(first), "asked again, the same one");
                Assert.That(made, Is.EqualTo(DailyAlgorithm.Attempts));

                now = now.AddMinutes(1);
                Assert.That(daily.Ready, Is.Null, "yesterday's is not today's");
                Assert.That(daily.Wait().Day.Id, Is.EqualTo("2026-12-25"));
                Assert.That(daily.UntilNext, Is.EqualTo(TimeSpan.FromDays(1)));

                // The clock turned back: that day's puzzle again, the same one.
                now = now.AddMinutes(-1);
                Assert.That(LevelDefinitionWriter.ToJson(daily.Wait().Level), Is.EqualTo(LevelDefinitionWriter.ToJson(first.Level)));
            }
        }

        [Test]
        public void AFailedPreparationCanBeTriedAgain()
        {
            bool broken = true;
            using (var daily = new DailyService(Pool, id => broken ? throw new IOException("gone") : Find(id), () => Dec24.StartUtc, (l, _) => null))
            {
                Assert.That(daily.Wait(), Is.Null);
                Assert.That((daily.HasFailed, daily.IsPreparing), Is.EqualTo((true, false)));
                broken = false;
                Assert.That(daily.Wait(), Is.Not.Null);
                Assert.That(daily.HasFailed, Is.False);
            }
        }

        // ---- Winning a day ----

        [Test]
        public void ADayIsRecordedAndPaidOnce()
        {
            var progress = new PlayerProgress();
            EconomyService economy = OpenEconomy(progress);
            int start = economy.Balance;
            DailyRun run = RunOf(Dec24);
            LevelResult first = Win(run, help: 1);
            Assert.That(run.Finish(first, progress, economy, out LevelReward reward), Is.True);
            Assert.That((reward.Paid, reward.Coins, economy.Balance), Is.EqualTo((true, 30, start + 30)));
            Assert.That((first.FirstWin, first.PreviousBest, first.BestStars, run.LastWin), Is.EqualTo((true, 0, 2, DailyWin.First)));
            Assert.That(run.Finish(first, progress, economy, out reward), Is.False, "the same result reported twice");
            Assert.That(reward.Paid, Is.False);

            // Restarted and won again, and won again in a new run of the same day: better stars, no coins.
            LevelResult again = Win(run);
            Assert.That(run.Finish(again, progress, economy, out reward), Is.True);
            Assert.That((reward.Paid, again.FirstWin, again.BestStars, run.LastWin), Is.EqualTo((false, false, 3, DailyWin.Again)));
            Assert.That(RunOf(Dec24).Finish(Win(run, help: 5), progress, economy, out reward), Is.True);
            Assert.That((reward.Paid, economy.Balance), Is.EqualTo((false, start + 30)));
            DailyRecord kept = progress.Daily.Days.Single();
            Assert.That((kept.Day, kept.Stars, kept.Coins), Is.EqualTo((Dec24, 3, 30)));
            Assert.That(economy.Reconcile(), Is.EqualTo(0));

            // Not won, or another level's: nothing.
            Assert.That(run.Finish(new LevelResult(Dec24.LevelId, false), progress, economy, out _), Is.False);
            Assert.That(run.Finish(new LevelResult("cat", true), progress, economy, out _), Is.False);
        }

        [Test]
        public void AnOpenGameCountsForTheDayItWasOpenedOn()
        {
            var progress = new PlayerProgress();
            EconomyService economy = OpenEconomy(progress);
            DailyRun old = RunOf(Dec24); // opened on the 24th, won after midnight
            Assert.That(old.Finish(Win(old), progress, economy, out LevelReward reward), Is.True);
            Assert.That((progress.Daily.IsWon(Dec24), progress.Daily.IsWon(Day("2026-12-25")), reward.Paid), Is.EqualTo((true, false, true)));
            DailyRun today = RunOf(Day("2026-12-25"));
            today.Finish(Win(today), progress, economy, out reward);
            Assert.That(reward.Paid, Is.True, "the new day still pays");
        }

        [Test]
        public void TheClockTurnedBackOrForwardNeverPaysADayTwice()
        {
            var progress = new PlayerProgress();
            EconomyService economy = OpenEconomy(progress);
            int start = economy.Balance;
            LevelReward Play(string day)
            {
                DailyRun run = RunOf(Day(day));
                Assert.That(run.Finish(Win(run), progress, economy, out LevelReward r), Is.True, day);
                return r;
            }
            Assert.That(Play("2026-12-24").Paid, Is.True);
            Assert.That(Play("2027-01-10").Paid, Is.True, "forward (or days missed): a later day pays, with no penalty");
            Assert.That(Play("2026-12-26").Paid, Is.False, "back: played and kept, no coins");
            Assert.That(Play("2026-12-24").Paid, Is.False);
            Assert.That(Play("2027-01-10").Paid, Is.False);
            Assert.That(economy.Balance, Is.EqualTo(start + 60));
            Assert.That(progress.Daily.Days.Select(d => d.Day.Id), Is.EqualTo(new[] { "2026-12-24", "2026-12-26", "2027-01-10" }));
            Assert.That(Play("2027-01-11").Paid, Is.True, "and on from there");
            PlayerProgress read = ProgressCodec.Read(ProgressCodec.Write(progress)).Progress;
            Assert.That(read.ContentEquals(progress), Is.True, "the save is whole");
        }

        [Test]
        public void WithoutTheEconomyADayIsKeptAndNotPaidLater()
        {
            var progress = new PlayerProgress();
            DailyRun run = RunOf(Dec24);
            run.Finish(Win(run), progress, new EconomyService(progress, EconomyConfig.Default, false), out LevelReward reward);
            Assert.That((reward.Paid, progress.Wallet.Balance, progress.Daily.Stars(Dec24)), Is.EqualTo((false, 0, 3)));
            EconomyService economy = OpenEconomy(progress);
            int start = economy.Balance;
            run.Finish(Win(run), progress, economy, out reward);
            Assert.That((reward.Paid, economy.Reconcile(), economy.Balance), Is.EqualTo((false, 0, start)));

            // Without a save (an Editor test) nothing is kept.
            LevelResult test = Win(run);
            Assert.That(run.Finish(test, null, null, out _), Is.True);
            Assert.That((test.IsRecorded, run.LastWin), Is.EqualTo((false, DailyWin.NotKept)));
        }

        [Test]
        public void TheLevelsProgressDoesNotSeeTheDays()
        {
            var progress = new PlayerProgress();
            LevelCatalog catalog = LevelCatalog.For(TestLevels.Content, progress, TestLevels.Themes);
            int resume = catalog.ResumeIndex;
            bool[] open = Enumerable.Range(0, catalog.Layout.ThemeCount).Select(catalog.IsThemeUnlocked).ToArray();
            for (int i = 0; i < 100; i++)
            {
                DailyRun run = RunOf(new DailyDay(Dec24.Number + i));
                run.Finish(Win(run), progress, null, out _);
            }
            Assert.That(progress.Daily.Days.Count, Is.EqualTo(100));
            Assert.That((catalog.CompletedCount, progress.CompletedCount, progress.StarredLevelIds.Count, catalog.ResumeIndex, progress.SelectedLevelId),
                Is.EqualTo((0, 0, 0, resume, (string)null)));
            Assert.That(Enumerable.Range(0, catalog.Layout.ThemeCount).Select(catalog.IsThemeUnlocked), Is.EqualTo(open), "no theme opens");
        }

        // ---- The save (schema 6) ----

        static PlayerProgress WithDays()
        {
            var p = new PlayerProgress { SelectedLevelId = "cat" };
            p.RecordStars("fish", 2);
            p.ResultSequence = 3;
            p.Daily.Record(Day("2026-12-23"), 1, 30);
            p.Daily.Record(Dec24, 3, 0);
            return p;
        }

        [Test]
        public void TheSaveKeepsTheDays()
        {
            PlayerProgress p = WithDays();
            string text = ProgressCodec.Write(p);
            StringAssert.Contains("\"schemaVersion\": " + PlayerProgress.CurrentSchemaVersion, text);
            StringAssert.Contains("\"daily\": { \"2026-12-23\": { \"stars\": 1, \"coins\": 30 }, \"2026-12-24\": { \"stars\": 3, \"coins\": 0 } }", text);
            ProgressReadResult read = ProgressCodec.Read(text);
            Assert.That(read.Ok, Is.True, read.Problem);
            Assert.That(read.Progress.ContentEquals(p), Is.True);
            Assert.That(p.Clone().ContentEquals(p), Is.True);
            Assert.That(ProgressCodec.Write(read.Progress), Is.EqualTo(text));
            StringAssert.Contains("\"daily\": {},", ProgressCodec.Write(new PlayerProgress()));
            read.Progress.Daily.Record(Day("2026-12-25"), 1, 0);
            Assert.That(read.Progress.ContentEquals(p), Is.False);
        }

        [Test]
        public void ASchema5SaveReadsWithNoDaysAndLosesNothing()
        {
            PlayerProgress p = WithDays();
            var stars = new[] { new KeyValuePair<string, int>("fish", 2) };
            string old = ProgressCodec.Write(p).Replace("\"schemaVersion\": " + PlayerProgress.CurrentSchemaVersion, "\"schemaVersion\": 5");
            old = System.Text.RegularExpressions.Regex.Replace(old, "  \"(daily|gift|achievements|weekly|endless)\": .*\n", "");
            old = System.Text.RegularExpressions.Regex.Replace(old, "\"checksum\": \"[0-9a-f]{8}\"",
                "\"checksum\": \"" + ProgressCodec.Checksum(5, "cat", new[] { "fish" }, 0, stars, 3, p.Wallet, p.Garage) + "\"");
            Assert.That(ProgressCodec.Checksum(5, "cat", new[] { "fish" }, 0, stars, 3, p.Wallet, p.Garage, p.Daily),
                Is.EqualTo(ProgressCodec.Checksum(5, "cat", new[] { "fish" }, 0, stars, 3, p.Wallet, p.Garage)), "not before schema 6");
            ProgressReadResult read = ProgressCodec.Read(old);
            Assert.That(read.Ok, Is.True, read.Problem);
            Assert.That((read.SchemaVersion, read.Progress.Daily.Days.Count), Is.EqualTo((5, 0)));
            p.Daily = new DailyLedger();
            Assert.That(read.Progress.ContentEquals(p), Is.True);
        }

        [TestCase("\"stars\": 3", "\"stars\": 2", "checksum")]
        [TestCase("\"coins\": 0", "\"coins\": 1", "checksum")]
        [TestCase("\"stars\": 3", "\"stars\": 4", "stars")]
        [TestCase("\"coins\": 0", "\"coins\": -1", "coins")]
        [TestCase("2026-12-24", "2026-12-32", "not a date")]
        [TestCase("2026-12-24", "2026-12-22", "not after")]
        [TestCase("\"daily\"", "\"days\"", "no daily object")]
        public void AnEditedLedgerIsRefused(string from, string to, string problem)
        {
            ProgressReadResult read = ProgressCodec.Read(ProgressCodec.Write(WithDays()).Replace(from, to));
            Assert.That(read.Status, Is.EqualTo(ProgressReadStatus.Corrupt));
            StringAssert.Contains(problem, read.Problem);
        }

        [Test]
        public void TheLedgerLetsGoOfOldDaysWithoutPayingThemAgain()
        {
            var ledger = new DailyLedger();
            for (int i = 0; i < DailyLedger.MaxDays + 50; i++) Assert.That(ledger.Record(new DailyDay(Dec24.Number + i), 1, 30), Is.True);
            Assert.That(ledger.Days.Count, Is.EqualTo(DailyLedger.MaxDays));
            Assert.That((ledger.IsWon(Dec24), ledger.CanPay(Dec24), ledger.IsBehind(Dec24)), Is.EqualTo((false, false, true)));
            Assert.That(ledger.LastDay.Value.Number, Is.EqualTo(Dec24.Number + DailyLedger.MaxDays + 49));
        }

        // ---- Every picture ----

        /// <summary>A whole round of days: each has a verified puzzle that is winnable, by its own seed or the baked tray.</summary>
        [Test, Category("Content")]
        public void EveryDayOfARoundCanBeWon([Range(0, 7)] int part)
        {
            for (int i = part; i < Pool.Pictures.Count; i += 8)
            {
                var day = new DailyDay(Dec24.Number + i);
                DailyPuzzle p = DailyGenerator.Create(day, Pool, Find);
                Assert.That(p, Is.Not.Null, day.Id);
                Assert.That(p.PictureLevelId, Is.EqualTo(Pool.PictureFor(day)), day.Id);
                Assert.That(DailyGenerator.IsWinnable(p.Level), Is.True, p.ToString());
            }
        }

        [Test, Category("Content")]
        public void EveryPicturesOwnTrayCanBeTheFallback()
        {
            foreach (string id in Pool.Pictures) Assert.That(DailyGenerator.IsWinnable(Find(id)), Is.True, id);
        }
    }
}
