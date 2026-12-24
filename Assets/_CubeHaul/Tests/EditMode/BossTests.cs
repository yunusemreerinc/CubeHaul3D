using System;
using System.IO;
using System.Linq;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Boosters;
using CubeHaul.Gameplay.Boss;
using CubeHaul.Gameplay.Economy;
using CubeHaul.Gameplay.Flow;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Undo;
using CubeHaul.Levels;
using CubeHaul.Levels.Boss;
using CubeHaul.Levels.Generation;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Task 50 (docs/BOSS.md): a boss's stages one after another. A stage before the last is won without the boss being
    /// won: nothing is recorded or paid. The last one ends it once, with one recorded result and its coins in one save.
    /// Every stage is solvable on its own. The driver's wiring and the screens are in Play Mode (BossSceneTests); here the
    /// run, the flow and the same steps the driver takes.
    /// </summary>
    public class BossTests
    {
        const double Dt = 1.0 / 60;
        const string CatalogPath = "LevelFormat/bosses";
        const string SamplePath = CatalogPath + "/animals-final.boss.json";

        static BossLevelDefinition Sample()
        {
            BossReadResult r = BossValidator.Read(File.ReadAllText(ProjectPaths.Of(SamplePath)));
            Assert.That(r.Ok, Is.True, r.Describe());
            return r.Boss;
        }

        static LevelRunTally Help(params BoosterKind[] uses)
        {
            var t = new LevelRunTally();
            foreach (BoosterKind k in uses) t.Record(k);
            return t;
        }

        static readonly LevelRunTally NoHelp = new LevelRunTally();

        /// <summary>A run on its last stage, the stages before it cleared with this help.</summary>
        static BossRun AtLastStage(LevelRunTally help = null)
        {
            var run = new BossRun(Sample());
            while (!run.IsLastStage)
            {
                Assert.That(run.ClearStage(help ?? NoHelp, 10), Is.True);
                while (run.Advance(Dt) != StageChangeStep.Done) { }
            }
            return run;
        }

        static EconomyService OpenEconomy(PlayerProgress progress)
        {
            var e = new EconomyService(progress, EconomyConfig.Default, true);
            e.Open();
            return e;
        }

        // ---- the content ----

        [Test]
        public void EveryBossOfTheCatalogIsSolvableStageByStageAndApartFromTheLevels()
        {
            var ids = TestLevels.Everything.LevelIds.Concat(TestLevels.Tiers.LevelIds).ToList();
            BossCatalog catalog = BossCatalog.LoadDirectory(ProjectPaths.Of(CatalogPath), ids);
            Assert.That(catalog.Errors, Is.Empty, string.Join("\n", catalog.Errors));
            Assert.That(catalog.Count, Is.EqualTo(Directory.GetFiles(ProjectPaths.Of(CatalogPath), "*.boss.json").Length).And.GreaterThanOrEqualTo(1));
            for (int b = 0; b < catalog.Count; b++)
            {
                BossLevelDefinition boss = catalog.GetAt(b);
                SolveCheck[] checks = BossCheck.Stages(boss);
                for (int k = 0; k < boss.StageCount; k++)
                {
                    LevelDefinition level = boss.Stages[k].Level;
                    Assert.That(checks[k].Solved, Is.True, level.LevelId);
                    Assert.That(checks[k].Result.Ticks, Is.EqualTo(level.DifficultyMetadata.Greedy.Ticks), "the file's own measure: " + level.LevelId);
                    Assert.That(RandomPlayer.WinRate(level), Is.EqualTo(level.DifficultyMetadata.WinRate), level.LevelId);
                }
                Assert.That(TestLevels.Themes.Find(boss.ThemeId), Is.Not.Null, "a theme of the game");
            }
        }

        [Test]
        public void TheSampleAsksForSomethingElseInEachStage()
        {
            BossLevelDefinition boss = Sample();
            Assert.That(boss.StageCount, Is.EqualTo(2));
            Assert.That(boss.Stages.Select(s => string.Join("+", s.Level.Rules.Mechanics)), Is.EqualTo(new[] { "ice", "keys" }));
            Assert.That(boss.Stages.Select(s => s.Level.DifficultyMetadata.Label), Has.None.EqualTo(DifficultyLabel.Easy));
            foreach (BossStageDefinition s in boss.Stages) Assert.That(s.Level.CubeCount, Is.LessThan(200), "not hard by its size");
        }

        [Test]
        public void EachStageIsWonWithoutHelpAtEverySpeed([Values(1, 2, 3)] int speed)
        {
            foreach (BossStageDefinition stage in Sample().Stages)
            {
                GameSession s = GameSession.For(stage.Level);
                s.SetSpeed(speed);
                Assert.That(CarefulPlayer.Play(s, Dt), Is.EqualTo(GameStatus.Won), stage.Level.LevelId);
            }
        }

        [Test]
        public void TheCatalogLeavesOutATakenIdAndAnUnsolvableStage()
        {
            BossLevelDefinition boss = Sample();
            LevelSource Source(BossLevelDefinition b) => new LevelSource("x.boss.json", BossWriter.ToJson(b));
            string[] Codes(BossCatalog c) => c.Errors.SelectMany(e => e.Issues).Select(i => i.Code + " " + i.Path).ToArray();

            Assert.That(Codes(BossCatalog.Load(new[] { Source(boss) }, new[] { boss.BossId })), Is.EqualTo(new[] { "DUPLICATE_LEVEL_ID /bossId" }));
            Assert.That(Codes(BossCatalog.Load(new[] { Source(boss) }, new[] { boss.Stages[1].Level.LevelId })), Is.EqualTo(new[] { "DUPLICATE_LEVEL_ID /stages/1/level/levelId" }));
            BossCatalog twice = BossCatalog.Load(new[] { Source(boss), Source(boss) });
            Assert.That((twice.Count, twice.Errors.Count), Is.EqualTo((1, 1)), "the second of the same boss is left out");

            // One slot is not enough for this board: the second stage cannot be won, so neither can the boss.
            boss.Stages[1].Level.SlotCount = 1;
            boss.Stages[1].Level.DifficultyMetadata = null;
            Assert.That(BossCheck.AllSolved(boss, out string problem), Is.False);
            Assert.That(problem, Does.StartWith("stage 2 (" + boss.Stages[1].Level.LevelId));
            Assert.That(Codes(BossCatalog.Load(new[] { Source(boss) })), Is.EqualTo(new[] { "BOSS_STAGE_UNSOLVED /stages" }));
        }

        [Test]
        public void ACopySharesNothingAndABrokenBossIsNotPlayed()
        {
            BossLevelDefinition boss = Sample();
            var run = new BossRun(boss);
            boss.Stages[0].Level.SlotCount = 1;
            boss.Name = "Changed";
            Assert.That((run.StageLevel.SlotCount, run.Definition.Name), Is.EqualTo((Sample().Stages[0].Level.SlotCount, Sample().Name)), "the run has its own copy");
            boss.Stages = boss.Stages.Take(1).ToArray();
            Assert.Throws<ArgumentException>(() => new BossRun(boss));
            Assert.Throws<ArgumentNullException>(() => new BossRun(null));
        }

        // ---- the flow ----

        [Test]
        public void AWonStageBeforeTheLastIsNotAWonLevel()
        {
            var flow = new GameFlow { MoreStages = true };
            flow.Begin(false);
            GameSession s = GameSession.For(Sample().Stages[0].Level);
            while (s.Game.Status == GameStatus.Playing)
            {
                CarefulPlayer.Act(s);
                s.Advance(Dt);
                flow.Update(s, Dt);
            }
            Assert.That((s.Game.Status, flow.Screen), Is.EqualTo((GameStatus.Won, FlowScreen.Playing)), "the last trucks drive home first");
            for (int f = 0; f < 6000 && flow.Screen == FlowScreen.Playing; f++)
            {
                s.Advance(Dt);
                flow.Update(s, Dt);
            }
            Assert.That(flow.Screen, Is.EqualTo(FlowScreen.StageCleared));
            flow.Update(s, 10);
            Assert.That((flow.Screen, flow.Result), Is.EqualTo((FlowScreen.StageCleared, (LevelResult)null)), "no won panel follows by itself");
            flow.BeginNextStage();
            Assert.That(flow.Screen, Is.EqualTo(FlowScreen.StageCleared), "the next board is there, the change goes on");
            flow.EndStageChange();
            Assert.That(flow.Screen, Is.EqualTo(FlowScreen.Playing));

            // The same win on the last stage (and in every normal level) is the won panel.
            var last = new GameFlow();
            last.Begin(false);
            last.Update(s, 1);
            Assert.That(last.Screen, Is.EqualTo(FlowScreen.Won));
            last.EndStageChange();
            Assert.That(last.Screen, Is.EqualTo(FlowScreen.Won), "only a stage change ends that way");
        }

        [Test]
        public void LeavingBetweenTwoStagesAsksFirst()
        {
            Assert.That(ScreenNavigation.NeedsLeaveConfirm(FlowScreen.StageCleared), Is.True);
            Assert.That(ScreenNavigation.OnBack(new NavigationState(ScreenRoute.Gameplay, FlowScreen.StageCleared)), Is.EqualTo(BackAction.AskLeave));
        }

        // ---- the run ----

        [Test]
        public void TheStageChangeSwapsOnceBehindTheCurtainHoweverLongAFrameIs([Values(1.0 / 60, 1.0 / 30, 0.5, 60)] double frame)
        {
            var run = new BossRun(Sample());
            Assert.That(run.Advance(frame), Is.EqualTo(StageChangeStep.None), "no change under way");
            Assert.That(run.ClearStage(NoHelp, 10), Is.True);
            Assert.That(run.ClearStage(NoHelp, 10), Is.False, "the same win reported twice");
            Assert.That((run.StageIndex, run.StagesCleared, run.ClearedSeconds), Is.EqualTo((0, 1, 10.0)));
            int swaps = 0, frames = 0;
            StageChangeStep step;
            while ((step = run.Advance(frame)) != StageChangeStep.Done)
            {
                Assert.That(++frames, Is.LessThan(1000));
                Assert.That(run.IsChanging, Is.True);
                if (step != StageChangeStep.Swap) continue;
                swaps++;
                Assert.That((run.StageIndex, run.IsSwapped, run.Cover(true), run.Cover(false)), Is.EqualTo((1, true, 1.0, 1.0)), "fully covered as the boards change");
            }
            Assert.That((swaps, run.IsChanging, run.StageIndex, run.Cover(true)), Is.EqualTo((1, false, 1, 0.0)));
            Assert.That(run.Advance(frame), Is.EqualTo(StageChangeStep.None));
        }

        [Test]
        public void TheLowProfileCurtainDoesNotMoveAndTheChangeIsAsLong()
        {
            Assert.That(CubeHaul.Gameplay.Visual.VisualProfile.Low.Tier, Is.EqualTo(CubeHaul.Gameplay.Visual.QualityTier.Low));
            var run = new BossRun(Sample());
            Assert.That((run.Cover(true), run.Cover(false)), Is.EqualTo((0.0, 0.0)), "no curtain while playing");
            run.ClearStage(NoHelp, 0);
            double time = 0, lastMoving = 0;
            bool rose = false, fell = false;
            while (run.IsChanging)
            {
                Assert.That(run.Cover(false), Is.EqualTo(1), "still: covered all along");
                double cover = run.Cover(true);
                Assert.That(cover, Is.InRange(0, 1));
                rose |= cover > lastMoving;
                fell |= cover < lastMoving;
                lastMoving = cover;
                run.Advance(Dt);
                time += Dt;
            }
            Assert.That((rose, fell), Is.EqualTo((true, true)), "the moving curtain closes and opens");
            Assert.That(time, Is.EqualTo(BossRun.ChangeSeconds).Within(2 * Dt), "the same length for both: only the look differs");
        }

        [Test]
        public void HelpOfEveryStageCountsForTheStarsAndARetryOnlyLosesItsOwn()
        {
            Assert.That(AtLastStage().ResultWith(NoHelp, true, 0, 1, 5).Stars, Is.EqualTo(3));
            BossRun run = AtLastStage(Help(BoosterKind.Hint));
            Assert.That(run.ResultWith(NoHelp, true, 0, 1, 5).Stars, Is.EqualTo(2), "a hint in the first stage");
            LevelResult both = run.ResultWith(Help(BoosterKind.Undo), true, 3, 2, 5);
            Assert.That((both.Stars, both.Hints, both.Undos, both.Retries, both.RealSeconds, both.LevelId), Is.EqualTo((1, 1, 1, 3, 15.0, run.BossId)));
            // The stage tried again starts with its own help at none; the first stage's stays.
            Assert.That(run.ResultWith(NoHelp, true, 4, 1, 5).HelpUsed, Is.EqualTo(1));
            Assert.That(new BossRun(Sample()).ResultWith(NoHelp, true, 0, 1, 5).Won, Is.False, "a stage before the last is no win");
        }

        [Test]
        public void StuckInTheSecondStageIsTriedAgainFromThatStage()
        {
            BossRun run = AtLastStage(Help(BoosterKind.Hint));
            GameSession s = null;
            for (int seed = 0; seed < 200 && s?.Game.Status != GameStatus.Stuck; seed++)
            {
                s = GameSession.For(run.StageLevel);
                var random = new Random(seed);
                while (s.Game.Status == GameStatus.Playing)
                {
                    int c = random.Next(s.Game.State.ColumnCount);
                    if (s.Game.State.CanTap(c)) s.Tap(c);
                    s.Advance(Dt);
                }
            }
            Assert.That(s.Game.Status, Is.EqualTo(GameStatus.Stuck), "careless taps can lose this stage");
            var flow = new GameFlow();
            flow.Begin(false);
            for (int f = 0; f < 6000 && flow.Screen == FlowScreen.Playing; f++)
            {
                s.Advance(Dt);
                flow.Update(s, Dt);
            }
            Assert.That(flow.Screen, Is.EqualTo(FlowScreen.Stuck));
            var progress = new PlayerProgress();
            Assert.That(run.Finish(run.ResultWith(NoHelp, false, 0, 1, 5), progress, null, out _), Is.False);
            Assert.That((run.StageIndex, run.StagesCleared, run.IsFinished, progress.CompletedCount), Is.EqualTo((1, 1, false, 0)));

            // The retry: a fresh session of the same stage, which can still be won; the first stage's help still counts.
            GameSession again = GameSession.For(run.StageLevel);
            Assert.That(CarefulPlayer.Play(again, Dt), Is.EqualTo(GameStatus.Won));
            LevelResult result = run.ResultWith(NoHelp, true, 1, 1, 5);
            Assert.That(run.Finish(result, progress, null, out _), Is.True);
            Assert.That((result.Stars, result.Retries, progress.BestStars(run.BossId)), Is.EqualTo((2, 1, 2)));
        }

        [Test]
        public void UndoNeverGoesBackPastTheStagesStart()
        {
            // As the driver: a new stage is a new session, and the undo is cleared with it.
            BossLevelDefinition boss = Sample();
            var undo = new SessionUndo();
            GameSession first = GameSession.For(boss.Stages[0].Level);
            Assert.That(undo.Tap(first, Enumerable.Range(0, first.Game.State.ColumnCount).First(c => first.Game.State.CanTap(c)), 0), Is.GreaterThanOrEqualTo(0));
            Assert.That(undo.BlockerFor(first), Is.EqualTo(UndoBlock.None));
            undo.Clear();
            GameSession second = GameSession.For(boss.Stages[1].Level);
            Assert.That(undo.BlockerFor(second), Is.EqualTo(UndoBlock.NothingToUndo));
            Assert.That(undo.Undo(second), Is.Null);
        }

        // ---- the end: one transaction ----

        [Test]
        public void OnlyTheEndIsRecordedAndPaidAndOnlyOnce()
        {
            var progress = new PlayerProgress();
            EconomyService economy = OpenEconomy(progress);
            int start = economy.Balance;
            var run = new BossRun(Sample());

            // The first stage's win cannot end the boss.
            Assert.That(run.Finish(run.ResultWith(NoHelp, true, 0, 1, 5), progress, economy, out LevelReward none), Is.False);
            run.ClearStage(NoHelp, 5);
            Assert.That(run.Finish(run.ResultWith(NoHelp, true, 0, 1, 5), progress, economy, out none), Is.False, "nor during the change");
            while (run.Advance(Dt) != StageChangeStep.Done) { }
            Assert.That((none.Paid, economy.Balance, progress.CompletedCount, progress.ResultSequence), Is.EqualTo((false, start, 0, 0)), "a cleared stage gives nothing");
            Assert.That(run.Finish(run.ResultWith(NoHelp, false, 0, 1, 5), progress, economy, out none), Is.False, "stuck in the last stage");

            LevelResult result = run.ResultWith(NoHelp, true, 0, 1, 5);
            Assert.That(run.Finish(result, progress, economy, out LevelReward reward), Is.True);
            int all = Enumerable.Range(1, 3).Sum(k => EconomyConfig.Default.CoinsForStar(k));
            Assert.That((reward.Coins, economy.Balance, reward.Transaction.Source), Is.EqualTo((all, start + all, result.ResultId)));
            Assert.That((progress.CompletedLevelIds.Single(), progress.BestStars(run.BossId), progress.ResultSequence), Is.EqualTo((run.BossId, 3, 1)), "under the boss's id, never a stage's");

            // The final callback again: with the same result, or a new one.
            Assert.That(run.Finish(result, progress, economy, out LevelReward again), Is.False);
            Assert.That(run.Finish(run.ResultWith(NoHelp, true, 0, 1, 5), progress, economy, out again), Is.False);
            Assert.That((again.Paid, economy.Balance, progress.ResultSequence), Is.EqualTo((false, start + all, 1)));
            Assert.That(run.ClearStage(NoHelp, 0), Is.False, "nor does a finished boss go on");
            Assert.That(economy.Reconcile(), Is.EqualTo(0), "nothing is owed");

            // Another run of the same boss: recorded again, nothing new to pay.
            run.Reset();
            Assert.That((run.StageIndex, run.StagesCleared, run.IsFinished, run.ClearedHelp.HelpUsed, run.ClearedSeconds), Is.EqualTo((0, 0, false, 0, 0.0)));
            BossRun replay = AtLastStage(Help(BoosterKind.Hint));
            Assert.That(replay.Finish(replay.ResultWith(NoHelp, true, 0, 1, 5), progress, economy, out again), Is.True);
            Assert.That((again.Paid, economy.Balance, progress.BestStars(run.BossId), progress.ResultSequence), Is.EqualTo((false, start + all, 3, 2)));
        }

        [Test]
        public void TheWinAndItsCoinsAreSavedTogetherAndARunIsNot()
        {
            var storage = new MemoryProgressStorage();
            var store = new ProgressStore(storage);
            PlayerProgress progress = store.Load();
            EconomyService economy = OpenEconomy(progress);
            Assert.That(store.Save(progress), Is.True);
            int start = economy.Balance;

            // Closed in the second stage, or after the end but before its save: the save knows nothing of the boss.
            BossRun run = AtLastStage();
            Assert.That(run.Finish(run.ResultWith(NoHelp, true, 0, 1, 5), progress, economy, out _), Is.True);
            PlayerProgress reopened = new ProgressStore(storage).Load();
            Assert.That((reopened.IsCompleted(run.BossId), reopened.Wallet.Balance), Is.EqualTo((false, start)));

            // Saved: both are there, no schema change, and opening the economy again pays nothing more.
            Assert.That(store.Save(progress), Is.True);
            reopened = new ProgressStore(storage).Load();
            Assert.That(reopened.ContentEquals(progress), Is.True);
            Assert.That((reopened.IsCompleted(run.BossId), reopened.BestStars(run.BossId)), Is.EqualTo((true, 3)));
            EconomyService after = OpenEconomy(reopened);
            Assert.That((after.Reconcile(), after.Balance), Is.EqualTo((0, economy.Balance)));
            Assert.That(PlayerProgress.CurrentSchemaVersion, Is.EqualTo(6), "bosses need no new save field (6 is the Daily Puzzle's, Task 51)");
        }

        [Test]
        public void ABossTriedWithoutASaveEndsAndRecordsNothing()
        {
            BossRun run = AtLastStage();
            LevelResult result = run.ResultWith(NoHelp, true, 0, 1, 5);
            Assert.That(run.Finish(result, null, null, out LevelReward reward), Is.True);
            Assert.That((run.IsFinished, result.IsRecorded, reward.Paid), Is.EqualTo((true, false, false)));
            Assert.That(BossTexts.CompleteBody(run, result), Does.Contain("nothing is saved"));
        }

        [Test]
        public void TheProgressOfTheLevelsDoesNotSeeTheBoss()
        {
            var progress = new PlayerProgress();
            LevelCatalog catalog = LevelCatalog.For(TestLevels.Content, progress, TestLevels.Themes);
            int resume = catalog.ResumeIndex;
            BossRun run = AtLastStage();
            run.Finish(run.ResultWith(NoHelp, true, 0, 1, 5), progress, null, out _);
            Assert.That((catalog.CompletedCount, catalog.ResumeIndex, progress.SelectedLevelId), Is.EqualTo((0, resume, (string)null)), "no level completed, opened or selected");
        }

        [Test]
        public void TheTextsFollowTheStages()
        {
            var run = new BossRun(Sample());
            Assert.That(BossTexts.PillLine(run), Is.EqualTo("Final · Stage 1/2"));
            Assert.That(BossTexts.GoalLine(run, 1), Is.EqualTo("2. " + run.Definition.Stages[1].Goal));
            run.ClearStage(NoHelp, 0);
            Assert.That((BossTexts.ChangeTitle(run), BossTexts.ChangeBody(run)), Is.EqualTo(("Stage 1 cleared!", "Next: " + run.Definition.Stages[1].Goal)));
            while (run.Advance(Dt) != StageChangeStep.Swap) { }
            Assert.That((BossTexts.ChangeTitle(run), BossTexts.ChangeBody(run)), Is.EqualTo(("Stage 2 of 2", run.Definition.Stages[1].Goal)));
        }
    }
}
