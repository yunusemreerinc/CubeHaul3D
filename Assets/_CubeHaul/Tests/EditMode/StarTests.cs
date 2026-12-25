using System;
using System.Collections.Generic;
using System.Linq;
using CubeHaul.Gameplay.Boosters;
using CubeHaul.Gameplay.Flow;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Themes;
using CubeHaul.Levels;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Task 36 (docs/STARS.md): level results and stars. The rules are fixed here (1 star a win, 2 with at most one help,
    /// 3 with none) and nothing else counts: not the speed, the time, the retries before. The best is kept per level id
    /// and never lowered; an older save keeps every completed level, shown as 1 star (never 3) until won again; each
    /// recorded result gets a unique id; locking is as before.
    /// </summary>
    public class StarTests
    {
        const double Dt = 1.0 / 60;

        static LevelCatalog Catalog(PlayerProgress progress, params string[] ids) =>
            new LevelCatalog(ids.Select(id => new LevelInfo(id, "default", id)).ToList(), progress ?? new PlayerProgress());

        static LevelResult Win(string id, int help = 0) => new LevelResult(id, true, hints: help);

        // ---- The rules ----

        [Test]
        public void TheDefaultRulesAreFixed()
        {
            StarRules r = StarRules.Default;
            Assert.That((StarRules.MaxStars, StarRules.DefaultTwoStarMaxHelp, r.TwoStarMaxHelp), Is.EqualTo((3, 1, 1)));
            Assert.That(new[] { r.StarsFor(true, 0), r.StarsFor(true, 1), r.StarsFor(true, 2), r.StarsFor(true, 3), r.StarsFor(true, 50) },
                Is.EqualTo(new[] { 3, 2, 1, 1, 1 }));
            Assert.That((r.StarsFor(false, 0), r.StarsFor(false, 5)), Is.EqualTo((0, 0)), "no stars without a win");
            // A win is always at least 1 star; 3 stars needs no help at all.
            for (int help = 0; help < 20; help++) Assert.That(r.StarsFor(true, help), Is.InRange(1, 3));
            var lenient = new StarRules(2);
            Assert.That((lenient.StarsFor(true, 2), lenient.StarsFor(true, 3)), Is.EqualTo((2, 1)));
            Assert.Throws<ArgumentOutOfRangeException>(() => new StarRules(0), "2 stars must allow some help");
        }

        [Test]
        public void EveryBoosterCountsAsHelpAndOnlyTheHelpCounts()
        {
            Assert.That(new LevelResult("a", true).Stars, Is.EqualTo(3));
            Assert.That(new LevelResult("a", true, hints: 1).Stars, Is.EqualTo(2));
            Assert.That(new LevelResult("a", true, undos: 1).Stars, Is.EqualTo(2));
            Assert.That(new LevelResult("a", true, wildTrucks: 1).Stars, Is.EqualTo(2));
            Assert.That(new LevelResult("a", true, shuffles: 1).Stars, Is.EqualTo(2));
            Assert.That(new LevelResult("a", true, slotAdds: 1).Stars, Is.EqualTo(2));
            Assert.That(new LevelResult("a", true, hints: 1, undos: 1).Stars, Is.EqualTo(1));
            Assert.That(new LevelResult("a", false).Stars, Is.Zero);

            // The speed (1x / 3x), the time and the retries before are information only: the same help, the same stars.
            foreach (int help in new[] { 0, 1, 2 })
            {
                var slow = new LevelResult("a", true, undos: help, retries: 0, speed: 1, realSeconds: 600);
                var fast = new LevelResult("a", true, undos: help, retries: 7, speed: 3, realSeconds: 20);
                Assert.That(fast.Stars, Is.EqualTo(slow.Stars), $"{help} help");
                Assert.That((fast.Speed, fast.Retries, fast.RealSeconds), Is.EqualTo((3, 7, 20.0)));
            }
            Assert.Throws<ArgumentOutOfRangeException>(() => new LevelResult("a", true, hints: -1));
            Assert.Throws<ArgumentException>(() => new LevelResult("", true));
        }

        [Test]
        public void TheTallyCountsWhatWorkedAndANewPlayStartsAgain()
        {
            var t = new LevelRunTally();
            t.Record(BoosterKind.Hint);
            t.Record(BoosterKind.Undo);
            t.Record(BoosterKind.Undo);
            t.Record(BoosterKind.WildTruck);
            t.Record(BoosterKind.Shuffle);
            t.RecordSlotAdd();
            Assert.That((t.Hints, t.Undos, t.WildTrucks, t.Shuffles, t.SlotAdds, t.HelpUsed), Is.EqualTo((1, 2, 1, 1, 1, 6)));
            LevelResult r = LevelResult.Of("a", true, t, retries: 2, speed: 3, realSeconds: 12.5);
            Assert.That((r.HelpUsed, r.Stars, r.Retries, r.Speed), Is.EqualTo((6, 1, 2, 3)));
            t.Clear();
            Assert.That(t.HelpUsed, Is.Zero);
            Assert.That(LevelResult.Of("a", true, t).Stars, Is.EqualTo(3));
        }

        [Test]
        public void TheTextsSayWhyAndAreKeyed()
        {
            Assert.That(StarTexts.Keys.Distinct().Count(), Is.EqualTo(4));
            foreach (string key in StarTexts.Keys) Assert.That(StarTexts.English(key), Is.Not.EqualTo(key).And.Not.Empty, key);
            Assert.That(StarTexts.Explain(new LevelResult("a", true)), Is.EqualTo("No help used: 3 stars."));
            Assert.That(StarTexts.Explain(new LevelResult("a", true, undos: 1)), Is.EqualTo("1 help used: 2 stars (3 stars with no help)."));
            Assert.That(StarTexts.Explain(new LevelResult("a", true, undos: 2, hints: 1)), Is.EqualTo("3 help used: 1 star (2 stars with up to 1)."));
            Assert.That(StarTexts.BestLine(new LevelResult("a", true)), Is.Empty, "not recorded yet");
        }

        // ---- Recording ----

        [Test]
        public void AFirstWinRecordsItsStarsAndAUniqueResultId()
        {
            LevelCatalog c = Catalog(null, "a", "b", "c");
            LevelResult r = new LevelResult("a", true, undos: 1);
            Assert.That(c.Complete(0, r), Is.EqualTo(1), "the next level, as without a result");
            Assert.That((r.IsRecorded, r.ResultId, r.FirstWin, r.PreviousBest, r.BestStars, r.NewBest), Is.EqualTo((true, "result-000001-a", true, 0, 2, true)));
            Assert.That((c.Progress.IsCompleted("a"), c.Progress.SelectedLevelId, c.Progress.ResultSequence), Is.EqualTo((true, "b", 1)));
            Assert.That((c.Progress.BestStars("a"), c.Progress.MeasuredStars("a"), c.Progress.IsLegacyCompletion("a")), Is.EqualTo((2, 2, false)));
            Assert.That((c[0].BestStars, c[0].IsLegacy, c[1].BestStars), Is.EqualTo((2, false, 0)));
            Assert.That(StarTexts.WonBody(r), Is.EqualTo("1 help used: 2 stars (3 stars with no help).\nBest: 2 of 3 stars."));
        }

        [Test]
        public void WinningAgainKeepsTheBestAndNeverLowersIt()
        {
            LevelCatalog c = Catalog(null, "a", "b");
            var ids = new List<string>();
            void Play(int help, int stars, int previous, int best, bool newBest)
            {
                LevelResult r = new LevelResult("a", true, hints: help);
                c.Complete(0, r);
                Assert.That((r.Stars, r.PreviousBest, r.BestStars, r.NewBest), Is.EqualTo((stars, previous, best, newBest)), $"{help} help");
                Assert.That(c.Progress.BestStars("a"), Is.EqualTo(best));
                ids.Add(r.ResultId);
            }
            Play(2, 1, 0, 1, true);   // first win, much help
            Play(5, 1, 1, 1, false);  // the same again
            Play(1, 2, 1, 2, true);   // better: a new best
            Play(3, 1, 2, 2, false);  // lower: the best stays
            Play(0, 3, 2, 3, true);   // the top
            Play(0, 3, 3, 3, false);  // the top again
            Play(9, 1, 3, 3, false);  // much lower: the best stays
            Assert.That(ids, Is.Unique, "every result its own id");
            Assert.That(ids, Is.EqualTo(Enumerable.Range(1, 7).Select(n => PlayerProgress.FormatResultId(n, "a")).ToList()));
            Assert.That(c.Progress.StarredLevelIds, Is.EqualTo(new[] { "a" }));
            LevelResult last = new LevelResult("a", true, hints: 1);
            c.Complete(0, last);
            Assert.That(StarTexts.BestLine(last), Is.EqualTo("Best: 3 of 3 stars."));
        }

        [Test]
        public void ANewBestSaysSo()
        {
            LevelCatalog c = Catalog(null, "a");
            c.Complete(0, Win("a", 4));
            LevelResult better = Win("a");
            c.Complete(0, better);
            Assert.That(StarTexts.BestLine(better), Is.EqualTo("New best: 3 of 3 stars!"));
        }

        [Test]
        public void OnlyAWinOfThisLevelIsRecordedAndOnlyOnce()
        {
            LevelCatalog c = Catalog(null, "a", "b");
            PlayerProgress before = c.Progress.Clone();
            Assert.Throws<ArgumentException>(() => c.Complete(0, new LevelResult("a", false)), "a play not won");
            Assert.Throws<ArgumentException>(() => c.Complete(0, Win("b")), "another level's");
            Assert.That(c.Progress.ContentEquals(before), Is.True, "a refused result changes nothing");
            LevelResult r = Win("a");
            c.Complete(0, r);
            int seq = c.Progress.ResultSequence;
            Assert.Throws<ArgumentException>(() => c.Complete(0, r), "recorded already");
            Assert.That(c.Progress.ResultSequence, Is.EqualTo(seq), "no second id");
            // Without a result (the old call) the level completes and no stars are measured.
            c.Complete(1);
            Assert.That((c.Progress.IsCompleted("b"), c.Progress.MeasuredStars("b"), c.Progress.ResultSequence), Is.EqualTo((true, 0, seq)));
        }

        [Test]
        public void StarsNeverChangeWhatIsLocked()
        {
            // The same wins with and without results: every level opens and closes the same, theme by theme and difficulty
            // by difficulty, and the same next level is chosen.
            LevelCatalog plain = LevelCatalog.For(TestLevels.WithTiers, new PlayerProgress(), TestLevels.Themes, DifficultyTiers.Read(TestLevels.DifficultiesText));
            LevelCatalog starred = LevelCatalog.For(TestLevels.WithTiers, new PlayerProgress(), TestLevels.Themes, DifficultyTiers.Read(TestLevels.DifficultiesText));
            int at = plain.ResumeIndex;
            for (int step = 0; step < 60; step++)
            {
                int a = plain.Complete(at);
                int b = starred.Complete(at, new LevelResult(plain[at].LevelId, true, undos: step % 4));
                Assert.That(b, Is.EqualTo(a), $"step {step}");
                Assert.That(starred.Progress.SelectedLevelId, Is.EqualTo(plain.Progress.SelectedLevelId));
                at = a >= 0 ? a : plain.ResumeIndex;
            }
            for (int i = 0; i < plain.Count; i++)
                Assert.That((starred.IsUnlocked(i), starred[i].IsCompleted), Is.EqualTo((plain.IsUnlocked(i), plain[i].IsCompleted)), plain[i].LevelId);
            for (int t = 0; t < plain.Layout.ThemeCount; t++)
                Assert.That(starred.IsThemeUnlocked(t), Is.EqualTo(plain.IsThemeUnlocked(t)));
            Assert.That(starred.ResumeIndex, Is.EqualTo(plain.ResumeIndex));
        }

        [Test]
        public void ALevelWithDifficultiesShowsTheBestOfThem()
        {
            LevelCatalog c = LevelCatalog.For(TestLevels.WithTiers, new PlayerProgress(), TestLevels.Themes, DifficultyTiers.Read(TestLevels.DifficultiesText));
            int tile = c.IndexOf("fish"), veryEasy = c.IndexOf("fish-very-easy"), easy = c.IndexOf("fish-easy");
            Assert.That(c.BestStars(tile), Is.Zero);
            c.Complete(veryEasy, Win("fish-very-easy", 2));
            Assert.That((c.BestStars(tile), c.BestStars(veryEasy), c.BestStars(easy)), Is.EqualTo((1, 1, 0)));
            c.Complete(easy, Win("fish-easy"));
            Assert.That((c.BestStars(tile), c.BestStars(veryEasy), c.BestStars(easy)), Is.EqualTo((3, 1, 3)));
            Assert.That((c[tile].BestStars, c.IsLegacyStars(tile)), Is.EqualTo((3, false)));
        }

        // ---- Older saves ----

        static string V1(string selected, params string[] completed) =>
            "{\n  \"format\": \"cubehaul.progress\",\n  \"schemaVersion\": 1,\n  \"selectedLevelId\": \"" + selected + "\",\n" +
            "  \"completedLevelIds\": [" + string.Join(", ", completed.Select(id => "\"" + id + "\"")) + "],\n" +
            "  \"checksum\": \"" + ProgressCodec.Checksum(1, selected, completed) + "\"\n}\n";

        static string V2(string selected, int tutorial, params string[] completed) =>
            "{\n  \"format\": \"cubehaul.progress\",\n  \"schemaVersion\": 2,\n  \"selectedLevelId\": \"" + selected + "\",\n" +
            "  \"completedLevelIds\": [" + string.Join(", ", completed.Select(id => "\"" + id + "\"")) + "],\n" +
            "  \"tutorialVersion\": " + tutorial + ",\n  \"checksum\": \"" + ProgressCodec.Checksum(2, selected, completed, tutorial) + "\"\n}\n";

        [Test]
        public void AnOlderSaveKeepsEveryLevelAndShowsItAsOneLegacyStar()
        {
            foreach (string text in new[] { V1("cat", "strawberry", "mushroom"), V2("cat", 1, "strawberry", "mushroom") })
            {
                ProgressReadResult read = ProgressCodec.Read(text);
                Assert.That(read.Status, Is.EqualTo(ProgressReadStatus.Ok), read.Problem);
                PlayerProgress p = read.Progress;
                Assert.That(p.CompletedLevelIds, Is.EqualTo(new[] { "strawberry", "mushroom" }), "nothing lost");
                Assert.That(p.SelectedLevelId, Is.EqualTo("cat"));
                Assert.That((p.ResultSequence, p.StarredLevelIds.Count), Is.EqualTo((0, 0)), "no stars measured");
                foreach (string id in new[] { "strawberry", "mushroom" })
                    Assert.That((p.BestStars(id), p.MeasuredStars(id), p.IsLegacyCompletion(id)), Is.EqualTo((1, 0, true)), id + ": never 3, never 0");
                Assert.That((p.BestStars("cat"), p.IsLegacyCompletion("cat")), Is.EqualTo((0, false)), "not won");

                // The next save writes the current schema (5 since Task 38) with the same levels; nothing is invented.
                string v3 = ProgressCodec.Write(p);
                StringAssert.Contains("\"schemaVersion\": " + PlayerProgress.CurrentSchemaVersion, v3);
                StringAssert.Contains("\"bestStars\": {}", v3);
                StringAssert.Contains("\"resultSequence\": 0", v3);
                PlayerProgress again = ProgressCodec.Read(v3).Progress;
                Assert.That(again.ContentEquals(p), Is.True);
                Assert.That(again.IsLegacyCompletion("strawberry"), Is.True);

                // The catalog shows them the same way, and locks as before.
                LevelCatalog c = Catalog(p.Clone(), "strawberry", "mushroom", "cat", "rocket");
                Assert.That((c[0].BestStars, c[0].IsLegacy, c[2].BestStars, c.IsUnlocked(2), c.IsUnlocked(3)), Is.EqualTo((1, true, 0, true, false)));
            }
        }

        [Test]
        public void ALegacyLevelWonAgainGetsMeasuredStars()
        {
            LevelCatalog c = Catalog(ProgressCodec.Read(V2("b", 1, "a")).Progress, "a", "b");
            LevelResult low = Win("a", 3);
            c.Complete(0, low);
            Assert.That((low.FirstWin, low.PreviousBest, low.BestStars, low.NewBest), Is.EqualTo((false, 1, 1, false)), "1 star again: no new best");
            Assert.That((c.Progress.MeasuredStars("a"), c[0].IsLegacy), Is.EqualTo((1, false)), "now measured");
            LevelResult top = Win("a");
            c.Complete(0, top);
            Assert.That((top.PreviousBest, top.BestStars, top.NewBest), Is.EqualTo((1, 3, true)));
        }

        // ---- The save (schema 3) ----

        [Test]
        public void TheSaveKeepsTheStarsAndTheResultCount()
        {
            LevelCatalog c = Catalog(new PlayerProgress { TutorialVersion = 1 }, "a", "b", "c");
            c.Complete(0, Win("a", 1));
            c.Complete(1);
            c.Complete(2, Win("c"));
            c.Complete(0, Win("a"));
            string text = ProgressCodec.Write(c.Progress);
            StringAssert.Contains("\"schemaVersion\": " + PlayerProgress.CurrentSchemaVersion, text); // the wallet since Task 37, the garage since Task 38, the daily puzzles since Task 51
            StringAssert.Contains("\"bestStars\": { \"a\": 3, \"c\": 3 }", text);
            StringAssert.Contains("\"resultSequence\": 3", text);
            ProgressReadResult r = ProgressCodec.Read(text);
            Assert.That(r.Status, Is.EqualTo(ProgressReadStatus.Ok), r.Problem);
            Assert.That(r.Progress.ContentEquals(c.Progress), Is.True);
            Assert.That((r.Progress.BestStars("a"), r.Progress.BestStars("b"), r.Progress.IsLegacyCompletion("b"), r.Progress.BestStars("c")), Is.EqualTo((3, 1, true, 3)));
            // Ids go on from the count saved: never the same one twice across closing and reopening.
            Assert.That(r.Progress.IssueResultId("b"), Is.EqualTo("result-000004-b"));
            Assert.That(r.Progress.Clone().ContentEquals(r.Progress), Is.True);

            // The checksum covers them; a value out of range or a star without its completion is not used.
            Assert.That(ProgressCodec.Read(text.Replace("\"a\": 3", "\"a\": 2")).Status, Is.EqualTo(ProgressReadStatus.Corrupt));
            Assert.That(ProgressCodec.Read(text.Replace("\"resultSequence\": 3", "\"resultSequence\": 9")).Status, Is.EqualTo(ProgressReadStatus.Corrupt));
            StringAssert.Contains("1 to 3", ProgressCodec.Read(text.Replace("\"a\": 3", "\"a\": 4")).Problem);
            StringAssert.Contains("not completed", ProgressCodec.Read(text.Replace("\"c\": 3", "\"z\": 3")).Problem);
            StringAssert.Contains("bestStars", ProgressCodec.Read(text.Replace("\"bestStars\": { \"a\": 3, \"c\": 3 },", "")).Problem);
            StringAssert.Contains("resultSequence", ProgressCodec.Read(text.Replace("\"resultSequence\": 3,", "")).Problem);
            // The older checksums are as they were: stars given to them do not count.
            var stars = new[] { new KeyValuePair<string, int>("a", 3) };
            Assert.That(ProgressCodec.Checksum(2, "a", new[] { "a" }, 1, stars, 5), Is.EqualTo(ProgressCodec.Checksum(2, "a", new[] { "a" }, 1)));
            Assert.That(ProgressCodec.Checksum(3, "a", new[] { "a" }, 1, stars, 5), Is.Not.EqualTo(ProgressCodec.Checksum(3, "a", new[] { "a" }, 1, stars, 4)));
        }

        [Test]
        public void ASaveFromANewerGameIsStillNotUsed()
        {
            string text = ProgressCodec.Write(new PlayerProgress()).Replace("\"schemaVersion\": " + PlayerProgress.CurrentSchemaVersion, "\"schemaVersion\": " + (PlayerProgress.CurrentSchemaVersion + 1));
            Assert.That(ProgressCodec.Read(text).Status, Is.EqualTo(ProgressReadStatus.NewerVersion));
        }

        // ---- The flow ----

        [Test]
        public void TheFlowHoldsOneResultAPlayAndForgetsItOnANewPlay()
        {
            var flow = new GameFlow();
            flow.Begin(false);
            Assert.That(flow.Result, Is.Null);
            Assert.That(flow.Finish(new LevelResult("a", false)), Is.False, "only a win");
            LevelResult first = Win("a");
            Assert.That(flow.Finish(first), Is.True);
            Assert.That(flow.Finish(Win("a")), Is.False, "one a play");
            Assert.That(flow.Result, Is.SameAs(first));
            // Retry, a new level, leaving for the menus: all begin again, with no result.
            flow.Begin(true);
            Assert.That(flow.Result, Is.Null);
        }

        [Test]
        public void AWholeLevelPlayedAt1xAnd3xGetsTheSameStars()
        {
            LevelDefinition level = TestLevels.Content.GetAt(0);
            var results = new List<LevelResult>();
            foreach (int speed in new[] { 1, 3 })
            {
                GameSession s = GameSession.For(level);
                s.SetSpeed(speed);
                Assert.That(AutoPlayer.Play(s, Dt), Is.EqualTo(AutoPlayOutcome.Won));
                var tally = new LevelRunTally();
                if (s.SlotBoostUsed) tally.RecordSlotAdd();
                results.Add(LevelResult.Of(level.LevelId, true, tally, speed: speed, realSeconds: s.RealTime));
            }
            Assert.That(results[1].RealSeconds, Is.LessThan(results[0].RealSeconds), "3x is quicker");
            Assert.That(results[1].Stars, Is.EqualTo(results[0].Stars), "and earns the same");
        }
    }
}
