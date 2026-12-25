using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using CubeHaul.Gameplay.Daily;
using CubeHaul.Gameplay.Economy;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Gameplay.Themes;
using CubeHaul.Gameplay.Weekly;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Task 54 (docs/WEEKLY.md): the ISO week in UTC, tasks chosen from its id and from what the player can play, the same
    /// all week; progress from the levels won in it, each once; each reward collected once, and never lost to a new week.
    /// The screen is in Play Mode (WeeklySceneTests).
    /// </summary>
    public class WeeklyTests
    {
        const string FilePath = "Assets/_CubeHaul/Gameplay/Weekly/weekly.json";
        static readonly WeeklyAccess Plenty = new WeeklyAccess(100, 5);

        static WeeklyConfig Shipped()
        {
            WeeklyConfig c = WeeklyConfig.Read(File.ReadAllText(ProjectPaths.Of(FilePath)), out var problems);
            Assert.That(problems, Is.Empty);
            return c;
        }

        static IsoWeek W(string id)
        {
            Assert.That(IsoWeek.TryParse(id, out IsoWeek w), Is.True, id);
            return w;
        }

        static DateTime Utc(string text) => DateTime.Parse(text, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal);

        /// <summary>One task of each kind: 2 levels (20 coins), 2 themes (30), 1 perfect level (40).</summary>
        static WeeklyConfig Three() => new WeeklyConfig(3, new[]
        {
            new WeeklyTask("levels-2", WeeklyKind.Levels, 2, 20), new WeeklyTask("themes-2", WeeklyKind.Themes, 2, 30), new WeeklyTask("perfect-1", WeeklyKind.PerfectLevels, 1, 40),
        });

        /// <summary>Theme a: a1, a2 (each in every difficulty: a1-0, …), theme b (after 1 of a): b1, b2.</summary>
        static LevelCatalog Levels(PlayerProgress progress)
        {
            var ids = new List<string> { "a1", "a2", "b1", "b2" };
            var tiers = new List<KeyValuePair<string, string[]>>();
            foreach (string level in new[] { "a1", "a2" })
            {
                string[] files = Enumerable.Range(0, DifficultyTiers.Count).Select(k => level + "-" + k).ToArray();
                ids.AddRange(files);
                tiers.Add(new KeyValuePair<string, string[]>(level, files));
            }
            var set = ThemeSet.Of(new ThemeDefinition { ThemeId = "a", Name = "A", LevelIds = new[] { "a1", "a2" } },
                new ThemeDefinition { ThemeId = "b", Name = "B", UnlockAfter = 1, LevelIds = new[] { "b1", "b2" } });
            return new LevelCatalog(ids.Select(i => new LevelInfo(i, i.Substring(0, 1), i)).ToList(), progress, new ThemeLayout(set, ids, null, DifficultyTiers.Of(tiers)));
        }

        static WeeklyChallengeService Service(PlayerProgress p, bool economyOn = true, WeeklyConfig config = null)
        {
            var e = new EconomyService(p, EconomyConfig.Default, economyOn);
            e.Open();
            return new WeeklyChallengeService(config ?? Three(), p, e);
        }

        static LevelResult Win(WeeklyChallengeService s, string levelId, int hints = 0)
        {
            LevelCatalog levels = Levels(s.Progress);
            var result = new LevelResult(levelId, true, hints);
            levels.Complete(levels.IndexOf(levelId), result);
            s.Record(levels, result);
            return result;
        }

        static bool Roll(WeeklyChallengeService s, string week, WeeklyAccess? access = null) => s.Roll(W(week), () => access ?? Plenty);

        static (int levels, int themes, int perfect) Counts(WeeklyChallengeService s) => (s.State.Levels.Count, s.State.Themes.Count, s.State.Perfect.Count);

        // ---- The week ----

        [TestCase("2026-12-20T23:59:59Z", "2026-W51")]
        [TestCase("2026-12-21T00:00:00Z", "2026-W52")]
        [TestCase("2026-12-27T23:59:59Z", "2026-W52")]
        [TestCase("2026-12-28T00:00:00Z", "2026-W53")] // the last week of a long year
        [TestCase("2027-01-01T12:00:00Z", "2026-W53")]
        [TestCase("2027-01-03T23:59:59Z", "2026-W53")]
        [TestCase("2027-01-04T00:00:00Z", "2027-W01")]
        [TestCase("2024-12-30T00:00:00Z", "2025-W01")] // week 1 begins in the old year
        [TestCase("2025-12-29T00:00:00Z", "2026-W01")]
        [TestCase("2023-01-01T00:00:00Z", "2022-W52")]
        [TestCase("2021-01-03T00:00:00Z", "2020-W53")]
        [TestCase("2027-01-04T01:30:00+03:00", "2026-W53")] // Monday in Istanbul, Sunday in UTC
        public void AMomentIsInItsIsoWeek(string moment, string id)
        {
            IsoWeek w = IsoWeek.Of(Utc(moment));
            Assert.That(w.Id, Is.EqualTo(id));
            Assert.That(W(id), Is.EqualTo(w));
            Assert.That(w.FirstDay.StartUtc.DayOfWeek, Is.EqualTo(DayOfWeek.Monday));
            Assert.That(w.EndDay, Is.EqualTo(new IsoWeek(w.Number + 1).FirstDay));
        }

        [Test]
        public void EveryWeekHasOneIdInOrder()
        {
            string before = "";
            int longYears = 0;
            for (IsoWeek w = W("2000-W01"); w < W("2400-W01"); w = new IsoWeek(w.Number + 1))
            {
                Assert.That(string.CompareOrdinal(w.Id, before), Is.GreaterThan(0));
                Assert.That(IsoWeek.TryParse(w.Id, out IsoWeek read) && read == w, Is.True, w.Id);
                if (w.Week == 53) longYears++;
                before = w.Id;
            }
            Assert.That(longYears, Is.EqualTo(71), "of 400 years");
            Assert.DoesNotThrow(() => IsoWeek.Of(DateTime.MaxValue));
            Assert.DoesNotThrow(() => IsoWeek.Of(DateTime.MinValue));
        }

        [TestCase("2027-W53")] // a short year
        [TestCase("2026-W00")]
        [TestCase("2026-W54")]
        [TestCase("2026-W1")]
        [TestCase("2026-w52")]
        [TestCase("2026-12-21")]
        [TestCase("+026-W52")]
        [TestCase("")]
        [TestCase(null)]
        public void OtherTextIsNoWeek(string id) => Assert.That(IsoWeek.TryParse(id, out _), Is.False);

        // ---- The tasks ----

        [Test]
        public void TheGameLoadsTheShippedFile()
        {
            string guid = Regex.Match(File.ReadAllText(ProjectPaths.Of(FilePath + ".meta")), "guid: ([0-9a-f]{32})").Groups[1].Value;
            StringAssert.Contains("  weekly: {fileID: 4900000, guid: " + guid + ", type: 3}", File.ReadAllText(ProjectPaths.Of("Assets/_CubeHaul/Levels/LevelLibrary.asset")));
        }

        [Test]
        public void AWeekAlwaysHasTheSameTasks()
        {
            WeeklyConfig c = Shipped();
            string[] Ids(string week) => c.Choose(W(week), Plenty).Select(t => t.Id).ToArray();
            // Pinned: the same on every device and version. Another choice needs a higher WeeklyConfig.Algorithm.
            Assert.That(string.Join(" ", new[] { "2026-W52", "2026-W53", "2027-W01" }.Select(w => string.Join(",", Ids(w)))), Is.EqualTo("perfect-4,themes-3,levels-3 levels-3,perfect-2,themes-3 perfect-2,levels-6,themes-2"));
            var seen = new HashSet<string>();
            for (int i = 0; i < 60; i++)
            {
                IReadOnlyList<WeeklyTask> tasks = c.Choose(new IsoWeek(W("2026-W52").Number + i), Plenty);
                Assert.That(tasks.Count, Is.EqualTo(3));
                Assert.That(tasks.Select(t => t.Kind).Distinct().Count(), Is.EqualTo(3), "one of each kind");
                foreach (WeeklyTask t in tasks) seen.Add(t.Id);
            }
            Assert.That(seen, Is.EquivalentTo(c.Pool.Select(t => t.Id)), "every task has its weeks");
        }

        [Test]
        public void OnlyWhatThePlayerCanDoIsAsked()
        {
            WeeklyConfig c = Shipped();
            foreach (WeeklyAccess access in new[] { new WeeklyAccess(74, 1), new WeeklyAccess(100, 2), new WeeklyAccess(3, 1), new WeeklyAccess(2, 1), new WeeklyAccess(1, 1) })
                for (int i = 0; i < 60; i++)
                {
                    IReadOnlyList<WeeklyTask> tasks = c.Choose(new IsoWeek(W("2026-W52").Number + i), access);
                    foreach (WeeklyTask t in tasks) Assert.That(access.Allows(t), Is.True, $"{t} with {access.Levels} levels, {access.Themes} themes");
                    int expected = access.Themes >= 2 ? 3 : access.Levels >= 3 ? 2 : access.Levels >= 2 ? 1 : 0;
                    Assert.That(tasks.Count, Is.EqualTo(expected), "another in its place, or fewer");
                }
        }

        [Test]
        public void ALockedThemeIsNotCountedAsPlayable()
        {
            var p = new PlayerProgress();
            LevelCatalog levels = Levels(p);
            WeeklyAccess a = WeeklyAccess.From(levels);
            Assert.That((a.Levels, a.Themes), Is.EqualTo((2, 1)), "b is locked");
            levels.UnlockAll = true;
            a = WeeklyAccess.From(levels);
            Assert.That((a.Levels, a.Themes, levels.UnlockAll), Is.EqualTo((2, 1, true)), "the testing switch opens nothing for good");
            p.MarkCompleted("a1-0");
            a = WeeklyAccess.From(Levels(p));
            Assert.That((a.Levels, a.Themes), Is.EqualTo((4, 2)));
            a = WeeklyAccess.From(new LevelCatalog(new[] { new LevelInfo("x", "t", "X") }, new PlayerProgress()));
            Assert.That((a.Levels, a.Themes), Is.EqualTo((1, 0)), "without themes");
        }

        [Test]
        public void ANewPlayerCanFinishTheirFirstWeekInTheGame()
        {
            // The shipped levels: whatever week it is, playing on from the start finishes the tasks given.
            for (int i = 0; i < 12; i++)
            {
                var p = new PlayerProgress();
                LevelCatalog game = LevelCatalog.For(TestLevels.Content, p, TestLevels.Themes);
                var s = new WeeklyChallengeService(Shipped(), p);
                Assert.That(s.Roll(new IsoWeek(W("2026-W52").Number + i), () => WeeklyAccess.From(game)), Is.True);
                Assert.That(s.State.Tasks.Count, Is.EqualTo(2));
                for (int n = 0; n < 6; n++)
                {
                    int at = game.ResumeIndex;
                    var r = new LevelResult(game[at].LevelId, true);
                    game.Complete(at, r);
                    s.Record(game, r);
                }
                Assert.That(s.DoneCount, Is.EqualTo(2));
            }
        }

        const string Good = "{\"format\":\"cubehaul.weekly\",\"schemaVersion\":1,\"tasks\":2,\"pool\":[{\"id\":\"x\",\"kind\":\"levels\",\"target\":3,\"coins\":5}]}";

        [TestCase("{", "nope")]
        [TestCase("cubehaul.weekly", "other")]
        [TestCase("\"schemaVersion\":1", "\"schemaVersion\":2")]
        [TestCase("\"tasks\":2", "\"tasks\":4")]
        [TestCase("\"tasks\":2", "\"tasks\":0")]
        [TestCase("\"x\"", "\"X y\"")]
        [TestCase("\"levels\"", "\"taps\"")]
        [TestCase("\"target\":3", "\"target\":0")]
        [TestCase("\"coins\":5", "\"coins\":0")]
        [TestCase("\"coins\":5", "\"coins\":5,\"secret\":1")]
        [TestCase("}]}", "},{\"id\":\"x\",\"kind\":\"themes\",\"target\":1,\"coins\":1}]}")]
        [TestCase("{\"id\":\"x\",\"kind\":\"levels\",\"target\":3,\"coins\":5}", "")]
        public void ABadFileIsRefused(string from, string to)
        {
            Assert.That(WeeklyConfig.Read(Good, out var problems).Pool.Single().ToString(), Is.EqualTo("x (levels 3, 5 coins)"));
            Assert.That(WeeklyConfig.Read(Good.Replace(from, to), out problems), Is.Null);
            Assert.That(problems, Is.Not.Empty);
        }

        // ---- Progress ----

        [Test]
        public void ALevelWonCountsOnceAWeek()
        {
            var p = new PlayerProgress();
            p.MarkCompleted("a1-0"); // won in an earlier week
            WeeklyChallengeService s = Service(p);
            Roll(s, "2026-W52");
            Assert.That(Counts(s), Is.EqualTo((0, 0, 0)), "nothing won before the week counts");
            LevelResult r = Win(s, "a1-0", hints: 1);
            Assert.That(Counts(s), Is.EqualTo((1, 1, 0)), "a level won before counts when it is won again");
            PlayerProgress after = p.Clone();
            for (int i = 0; i < 3; i++) Assert.That(s.Record(Levels(p), r), Is.False, "the same win again");
            Assert.That(p.ContentEquals(after), Is.True);
            Win(s, "a1-1", hints: 2);
            Win(s, "a1");
            Assert.That(Counts(s), Is.EqualTo((1, 1, 1)), "another difficulty is the same level; without a booster it is perfect");
            Win(s, "a1-0");
            Assert.That(Counts(s), Is.EqualTo((1, 1, 1)));
            Win(s, "b1", hints: 1);
            Assert.That(Counts(s), Is.EqualTo((2, 2, 1)));
        }

        [Test]
        public void WhatIsNotALevelWonCountsNothing()
        {
            var p = new PlayerProgress();
            WeeklyChallengeService s = Service(p);
            Roll(s, "2026-W52");
            PlayerProgress before = p.Clone();
            LevelCatalog levels = Levels(p);
            Assert.That(s.Record(levels, new LevelResult("a1-0", false, retries: 5)), Is.False, "a lost try");
            Assert.That(s.Record(levels, new LevelResult("boss-ice", true)), Is.False, "a boss");
            Assert.That(s.Record(levels, new LevelResult("daily-2026-12-25", true)), Is.False, "a daily puzzle");
            Assert.That(p.ContentEquals(before), Is.True);
        }

        // ---- Collecting ----

        [Test]
        public void AFinishedTaskIsCollectedOnce()
        {
            var p = new PlayerProgress();
            WeeklyChallengeService s = Service(p);
            Roll(s, "2026-W52");
            int coins = p.Wallet.Balance;
            Win(s, "a1-0", hints: 1);
            Assert.That(s.Claim("levels-2").Refusal, Is.EqualTo(WeeklyRefusal.NothingToCollect), "one short");
            Assert.That(s.HasReward, Is.False);
            Win(s, "a2-0", hints: 1);
            Assert.That((s.HasReward, p.Wallet.Balance), Is.EqualTo((true, coins)), "not given by itself");
            WeeklyClaim c = s.Claim("levels-2");
            Assert.That((c.Ok, c.Coins, p.Wallet.Balance), Is.EqualTo((true, 20, coins + 20)));
            CoinTransaction t = s.Economy.Journal.Last();
            Assert.That((t.Subject, t.Source), Is.EqualTo(("weekly", "weekly-2026-W52-levels-2")));
            // The same tap again, here and in the game opened again.
            Assert.That(s.Claim("levels-2").Refusal, Is.EqualTo(WeeklyRefusal.NothingToCollect));
            PlayerProgress reopened = ProgressCodec.Read(ProgressCodec.Write(p)).Progress;
            s = Service(reopened);
            Assert.That(Roll(s, "2026-W52"), Is.False);
            Assert.That((s.Claim("levels-2").Ok, s.ClaimOwed().Ok, s.Claim("other").Ok, s.Claim(null).Ok), Is.EqualTo((false, false, false, false)));
            Assert.That(reopened.ContentEquals(p), Is.True);
            // Nor owed next week.
            Roll(s, "2026-W53");
            Assert.That((s.State.Owed.Count, s.HasReward), Is.EqualTo((0, false)));
        }

        [Test]
        public void AFullWalletLeavesTheRewardWaiting()
        {
            var p = new PlayerProgress { Wallet = Wallet.Restore(int.MaxValue - 45, 3, true, null) };
            WeeklyChallengeService s = Service(p);
            Roll(s, "2026-W52");
            Win(s, "a1-0");
            Win(s, "b1");
            Assert.That(s.Claim("perfect-1").Ok, Is.True, "40 fit");
            PlayerProgress before = p.Clone();
            Assert.That(s.Claim("levels-2").Refusal, Is.EqualTo(WeeklyRefusal.WalletFull));
            Assert.That(p.ContentEquals(before), Is.True);
            Roll(s, "2026-W53");
            Assert.That(s.ClaimOwed().Refusal, Is.EqualTo(WeeklyRefusal.WalletFull));
            Assert.That(s.State.Owed.Count, Is.EqualTo(2));
            p.Wallet.TryDebit(20, "hint", out _); // room for 25: one of the two
            WeeklyClaim c = s.ClaimOwed();
            Assert.That((c.Ok, c.Coins, s.State.Owed.Single().Coins), Is.EqualTo((true, 20, 30)), "the one that fits; the other stays");
        }

        [Test]
        public void WithTheEconomyOffTheRewardWaitsForIt()
        {
            var p = new PlayerProgress();
            WeeklyChallengeService off = Service(p, economyOn: false);
            Roll(off, "2026-W52");
            Win(off, "a1-0");
            Assert.That((off.HasReward, off.Claim("perfect-1").Refusal, off.ClaimOwed().Refusal), Is.EqualTo((false, WeeklyRefusal.Off, WeeklyRefusal.Off)));
            WeeklyCard card = off.Cards().Single(c => c.Task.Id == "perfect-1");
            Assert.That((card.StateLine, card.RewardLine, card.CanCollect), Is.EqualTo(("Done", "", false)));
            Assert.That(p.Wallet.TransactionSequence, Is.Zero);
            Assert.That(Service(p).Claim("perfect-1").Coins, Is.EqualTo(40));
        }

        // ---- The week turns ----

        [Test]
        public void ANewWeekStartsAfreshAndKeepsWhatWasEarned()
        {
            var p = new PlayerProgress();
            WeeklyChallengeService s = Service(p);
            Roll(s, "2026-W52");
            Win(s, "a1-0");
            Win(s, "a2-0");
            s.Claim("levels-2");
            int coins = p.Wallet.Balance, completed = p.CompletedCount;
            string[] stars = p.StarredLevelIds.ToArray();

            Assert.That(Roll(s, "2027-W02"), Is.True, "three weeks later: missed weeks cost nothing");
            Assert.That(Counts(s), Is.EqualTo((0, 0, 0)));
            Assert.That((p.Wallet.Balance, p.CompletedCount), Is.EqualTo((coins, completed)), "no level or coin is taken");
            Assert.That(p.StarredLevelIds, Is.EqualTo(stars));
            Assert.That(s.State.Owed.Select(o => (o.GrantId, o.Coins)), Is.EqualTo(new[] { ("weekly-2026-W52-perfect-1", 40) }), "finished, not collected: kept");
            Assert.That((s.OwedCoins, s.HasReward), Is.EqualTo((40, true)));
            Win(s, "a1-0");
            Assert.That(s.Claim("perfect-1").Ok, Is.True, "the new week's own");
            WeeklyClaim c = s.ClaimOwed();
            Assert.That((c.Coins, s.ClaimOwed().Ok, p.Wallet.Balance), Is.EqualTo((40, false, coins + 80)));
        }

        [Test]
        public void TheOpenWeekDoesNotChange()
        {
            var p = new PlayerProgress();
            WeeklyChallengeService s = Service(p, config: Shipped());
            Roll(s, "2026-W52", new WeeklyAccess(74, 1));
            string[] tasks = s.State.Tasks.Select(t => t.ToString()).ToArray();
            Assert.That(tasks.Length, Is.EqualTo(2));
            // Opened again, with more to play, and by a version with other tasks.
            p = ProgressCodec.Read(ProgressCodec.Write(p)).Progress;
            Assert.That(Roll(Service(p, config: Shipped()), "2026-W52"), Is.False);
            Assert.That(Roll(Service(p), "2026-W52"), Is.False);
            Assert.That(p.Weekly.Tasks.Select(t => t.ToString()), Is.EqualTo(tasks));
        }

        [Test]
        public void TheClockTurnedBackOrForwardPaysNothingTwice()
        {
            var p = new PlayerProgress();
            WeeklyChallengeService s = Service(p);
            Roll(s, "2027-W10"); // turned forward
            Win(s, "a1-0");
            Assert.That(s.Claim("perfect-1").Ok, Is.True);
            int coins = p.Wallet.Balance;
            foreach (string week in new[] { "2026-W52", "2027-W09", "2027-W10" })
            {
                Assert.That(Roll(s, week), Is.False, week);
                Assert.That(s.State.Week.Value.Id, Is.EqualTo("2027-W10"), "the latest week goes on");
            }
            Win(s, "a1-0");
            Assert.That((s.Claim("perfect-1").Ok, p.Wallet.Balance), Is.EqualTo((false, coins)));
            Win(s, "a2-0");
            Assert.That(s.Claim("levels-2").Ok, Is.True, "what is left of it can still be done");
        }

        [Test]
        public void AWeekWithNothingToDoIsTriedAgainAndLosesNoWin()
        {
            var p = new PlayerProgress();
            WeeklyChallengeService s = Service(p);
            Assert.That(Roll(s, "2026-W52", new WeeklyAccess(0, 0)), Is.True);
            Assert.That(Roll(s, "2026-W52", new WeeklyAccess(0, 0)), Is.False, "nothing to save again");
            Assert.That(s.Cards(), Is.Empty);
            Assert.That(WeeklyTexts.HomeLine(s), Is.Empty);
            Win(s, "a1-0");
            Assert.That(Roll(s, "2026-W52"), Is.True);
            Assert.That((s.State.Tasks.Count, s.DoneCount), Is.EqualTo((3, 1)));
        }

        // ---- The save ----

        [Test]
        public void TheSaveKeepsItAll()
        {
            Assert.That(PlayerProgress.CurrentSchemaVersion, Is.EqualTo(9));
            var p = new PlayerProgress();
            StringAssert.Contains("\"weekly\": { \"week\": null, \"tasks\": [], \"levels\": [], \"themes\": [], \"perfect\": [], \"owed\": [] },", ProgressCodec.Write(p));
            WeeklyChallengeService s = Service(p);
            Roll(s, "2026-W52");
            Win(s, "a1-0");
            Roll(s, "2026-W53");
            Win(s, "b1", hints: 1);
            Win(s, "a2-0");
            s.Claim("levels-2");
            string text = ProgressCodec.Write(p);
            StringAssert.Contains("{ \"id\": \"levels-2\", \"kind\": \"levels\", \"target\": 2, \"coins\": 20, \"claimed\": true }", text);
            StringAssert.Contains("\"levels\": [\"b1\", \"a2\"], \"themes\": [\"b\", \"a\"], \"perfect\": [\"a2\"], \"owed\": [{ \"id\": \"weekly-2026-W52-perfect-1\", \"coins\": 40 }] }", text);
            ProgressReadResult read = ProgressCodec.Read(text);
            Assert.That(read.Ok, Is.True, read.Problem);
            Assert.That(read.Progress.ContentEquals(p), Is.True);
            Assert.That(p.Clone().ContentEquals(p), Is.True);
            Assert.That(p.ContentEquals(new PlayerProgress()), Is.False);
        }

        [Test]
        public void ASaveNotWrittenLosesTheRolloverWinAndCoinsTogether()
        {
            var disk = new MemoryProgressStorage();
            var store = new ProgressStore(disk);
            var p = new PlayerProgress();
            WeeklyChallengeService s = Service(p);
            Roll(s, "2026-W52");
            Win(s, "a1-0");
            store.Save(p);
            PlayerProgress saved = p.Clone();

            // The week turns and the old reward is collected, but the game closes before a save.
            Roll(s, "2026-W53");
            Assert.That(s.ClaimOwed().Coins, Is.EqualTo(40));
            PlayerProgress reopened = new ProgressStore(disk).Load();
            Assert.That(reopened.ContentEquals(saved), Is.True, "all as before: the reward is still there");
            s = Service(reopened);
            Roll(s, "2026-W53");
            Assert.That((s.ClaimOwed().Coins, s.ClaimOwed().Coins), Is.EqualTo((40, 0)), "and given once");
            Assert.That(store.Save(reopened), Is.True);
            Assert.That(new ProgressStore(disk).Load().ContentEquals(reopened), Is.True);
        }

        [Test]
        public void ASchema8SaveReadsWithNoWeekAndLosesNothing()
        {
            var p = new PlayerProgress { SelectedLevelId = "b2" };
            p.Achievements.Unlock("levels-1", 1, true);
            var none = new KeyValuePair<string, int>[0];
            string Sum(WeeklyState w) => ProgressCodec.Checksum(8, "b2", new string[0], 0, none, 0, p.Wallet, p.Garage, p.Daily, p.Gift, p.Achievements, w);
            WeeklyChallengeService s = Service(p.Clone());
            Roll(s, "2026-W52");
            Assert.That(Sum(s.State), Is.EqualTo(Sum(null)), "not before schema 9");
            string old = Regex.Replace(ProgressCodec.Write(p).Replace("\"schemaVersion\": 9", "\"schemaVersion\": 8"), "  \"weekly\": .*\n", "");
            old = Regex.Replace(old, "\"checksum\": \"[0-9a-f]{8}\"", "\"checksum\": \"" + Sum(null) + "\"");
            StringAssert.DoesNotContain("weekly", old);
            ProgressReadResult read = ProgressCodec.Read(old);
            Assert.That(read.Ok, Is.True, read.Problem);
            Assert.That((read.SchemaVersion, read.Progress.ContentEquals(p)), Is.EqualTo((8, true)));
        }

        [TestCase("\"target\": 2", "\"target\": 1", "checksum")]
        [TestCase("\"coins\": 40, \"claimed\"", "\"coins\": 41, \"claimed\"", "checksum")]
        [TestCase("\"coins\": 40 }", "\"coins\": 41 }", "checksum")]
        [TestCase("2026-W53", "2027-W01", "checksum")]
        [TestCase("\"week\": \"2026-W53\"", "\"week\": \"2027-W53\"", "week")]
        [TestCase("\"week\": \"2026-W53\"", "\"week\": null", "no week")]
        [TestCase("\"claimed\": false", "\"claimed\": true", "not finished")]
        [TestCase("\"kind\": \"levels\"", "\"kind\": \"taps\"", "task is not valid")]
        [TestCase("\"levels\": [\"b1\"]", "\"levels\": [\"b1\", \"b1\"]", "twice")]
        [TestCase("\"perfect\": []", "\"perfect\": [\"a1\"]", "not won")]
        [TestCase("weekly-2026-W52-", "weekly-2026-W53-", "earlier week")]
        [TestCase("weekly-2026-W52-", "gift-", "earlier week")]
        [TestCase("\"weekly\":", "\"present\":", "no weekly")]
        public void AnEditedSaveIsRefused(string from, string to, string problem)
        {
            var p = new PlayerProgress();
            WeeklyChallengeService s = Service(p);
            Roll(s, "2026-W52");
            Win(s, "a1-0");
            Roll(s, "2026-W53");
            Win(s, "b1", hints: 1);
            string text = ProgressCodec.Write(p);
            StringAssert.Contains(from, text);
            ProgressReadResult read = ProgressCodec.Read(text.Replace(from, to));
            Assert.That(read.Status, Is.EqualTo(ProgressReadStatus.Corrupt));
            StringAssert.Contains(problem, read.Problem);
        }

        // ---- The screen's words ----

        [Test]
        public void ThePageSaysHowFarAndUntilWhen()
        {
            var p = new PlayerProgress();
            WeeklyChallengeService s = Service(p);
            Roll(s, "2026-W53");
            Win(s, "a1-0");
            Assert.That(WeeklyTexts.HomeLine(s), Is.EqualTo("Reward ready"));
            s.Claim("perfect-1");
            Assert.That(WeeklyTexts.HomeLine(s), Is.EqualTo("1 / 3"));
            Dictionary<string, WeeklyCard> cards = s.Cards().ToDictionary(c => c.Task.Id);
            Assert.That(cards["levels-2"].Text, Is.EqualTo("Win 2 different levels"));
            Assert.That((cards["levels-2"].StateLine, cards["levels-2"].Fraction, cards["levels-2"].RewardLine), Is.EqualTo(("1 / 2", 0.5f, "+20 coins")));
            Assert.That(cards["themes-2"].Text, Is.EqualTo("Win levels in 2 themes"));
            Assert.That((cards["perfect-1"].Text, cards["perfect-1"].StateLine), Is.EqualTo(("Win a level without boosters", "Collected")));
            IsoWeek w = W("2026-W53");
            Assert.That(WeeklyTexts.Ends(w, Utc("2027-01-01T18:30:00Z")), Is.EqualTo("Ends in 2 d 5 h (Monday 00:00 UTC)"));
            Assert.That(WeeklyTexts.Ends(w, Utc("2027-01-03T18:30:00Z")), Is.EqualTo("Ends in 5 h 30 min (Monday 00:00 UTC)"));
            Assert.That(WeeklyTexts.Ends(w, Utc("2026-12-01T00:00:00Z")), Is.EqualTo("Ends Jan 4, 00:00 UTC"), "the clock turned back");
        }
    }
}
