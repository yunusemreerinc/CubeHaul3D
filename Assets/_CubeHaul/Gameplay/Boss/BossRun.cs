using System;
using CubeHaul.Gameplay.Economy;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Levels;
using CubeHaul.Levels.Boss;

namespace CubeHaul.Gameplay.Boss
{
    /// <summary>What a frame of the stage change did (<see cref="BossRun.Advance"/>).</summary>
    public enum StageChangeStep
    {
        None,
        /// <summary>The screen is covered: the next stage's board takes the place of the cleared one.</summary>
        Swap,
        /// <summary>The change is over: the next stage can be played.</summary>
        Done,
    }

    /// <summary>
    /// One play of a boss from its first stage to its last (Task 50, docs/BOSS.md): which stage is being played, the change
    /// from one to the next, the help used so far, and the end, once.
    /// <list type="bullet">
    /// <item>A stage is a game of its own: retrying one starts that stage again and keeps the stages cleared before it.</item>
    /// <item>Clearing a stage before the last records and pays nothing. Its help is kept (<see cref="ClearStage"/>), so the
    /// stars at the end are for the whole boss.</item>
    /// <item><see cref="Finish"/> records the boss's result under the boss's id and pays its stars, once a run; the coins
    /// are paid once a star for good (the wallet remembers them).</item>
    /// <item>Nothing of a run is saved: leaving, or closing the game, starts it over at the first stage.</item>
    /// </list>
    /// The stage change is real time and the same length at every quality level; only its look differs. Engine-free.
    /// </summary>
    public sealed class BossRun
    {
        /// <summary>Seconds of the stage change before the boards are swapped, and after.</summary>
        public const double CoverSeconds = 1.2, RevealSeconds = 0.8;
        public const double ChangeSeconds = CoverSeconds + RevealSeconds;

        readonly LevelRunTally cleared = new LevelRunTally();
        double changeTime;
        bool swapped;

        public BossRun(BossLevelDefinition boss)
        {
            if (boss == null) throw new ArgumentNullException(nameof(boss));
            BossReadResult check = BossValidator.Validate(boss);
            if (!check.Ok) throw new ArgumentException("not a valid boss: " + check.Describe(), nameof(boss));
            Definition = check.Boss; // a copy of its own
        }

        public BossLevelDefinition Definition { get; }
        public string BossId => Definition.BossId;
        public int StageCount => Definition.StageCount;
        /// <summary>The stage being played, from 0. During a stage change, the cleared one until the swap, then the next.</summary>
        public int StageIndex { get; private set; }
        public bool IsLastStage => StageIndex == StageCount - 1;
        public BossStageDefinition Stage => Definition.Stages[StageIndex];
        public LevelDefinition StageLevel => Stage.Level;
        /// <summary>Stages cleared in this run.</summary>
        public int StagesCleared { get; private set; }

        /// <summary>Between two stages: nothing can be played.</summary>
        public bool IsChanging { get; private set; }
        /// <summary>0 as a stage change starts, 1 at its end.</summary>
        public double ChangeProgress => IsChanging ? Math.Min(1, changeTime / ChangeSeconds) : 0;
        /// <summary>The next stage's board is already in place (the second half of the change).</summary>
        public bool IsSwapped => IsChanging && swapped;
        /// <summary>
        /// How much the change covers the board, 0 to 1: full at the swap. <paramref name="animated"/> false (the Low quality
        /// level, reduced motion): covered from the start to the end, no movement.
        /// </summary>
        public double Cover(bool animated)
        {
            if (!IsChanging) return 0;
            if (!animated) return 1;
            // In within the first third, held, out over the second half.
            return changeTime < CoverSeconds ? Math.Min(1, changeTime / (CoverSeconds / 3)) : Math.Max(0, 1 - (changeTime - CoverSeconds) / RevealSeconds);
        }

        /// <summary>The boss was won and its result taken (<see cref="Finish"/>).</summary>
        public bool IsFinished { get; private set; }

        /// <summary>Help used in the stages cleared before this one.</summary>
        public LevelRunTally ClearedHelp => cleared;
        /// <summary>Real seconds the stages cleared before this one took.</summary>
        public double ClearedSeconds { get; private set; }

        /// <summary>
        /// The stage being played is won and another follows: its help and time are kept and the change begins. False, and
        /// nothing changes, on the last stage, during a change or after the end (a win reported twice).
        /// </summary>
        public bool ClearStage(LevelRunTally help, double realSeconds)
        {
            if (IsFinished || IsChanging || IsLastStage) return false;
            cleared.Add(help);
            ClearedSeconds += Math.Max(0, realSeconds);
            StagesCleared++;
            IsChanging = true;
            changeTime = 0;
            swapped = false;
            return true;
        }

        /// <summary>
        /// The stage change goes on by a frame. One step at a time however long the frame: the swap stops at its own moment,
        /// so the next board is always covered when it appears.
        /// </summary>
        public StageChangeStep Advance(double realSeconds)
        {
            if (!IsChanging) return StageChangeStep.None;
            changeTime += Math.Max(0, realSeconds);
            if (!swapped)
            {
                if (changeTime < CoverSeconds) return StageChangeStep.None;
                changeTime = CoverSeconds;
                swapped = true;
                StageIndex++;
                return StageChangeStep.Swap;
            }
            if (changeTime < ChangeSeconds) return StageChangeStep.None;
            IsChanging = false;
            return StageChangeStep.Done;
        }

        /// <summary>Back to the first stage, nothing cleared or used (play again, or left).</summary>
        public void Reset()
        {
            StageIndex = 0;
            StagesCleared = 0;
            IsChanging = false;
            IsFinished = false;
            changeTime = 0;
            swapped = false;
            cleared.Clear();
            ClearedSeconds = 0;
        }

        /// <summary>The whole run's result: the stages cleared before, and this play of the stage. Won only with the last stage won.</summary>
        public LevelResult ResultWith(LevelRunTally stageHelp, bool stageWon, int retries, int speed, double stageSeconds, StarRules rules = null)
        {
            var all = new LevelRunTally();
            all.Add(cleared);
            all.Add(stageHelp);
            return LevelResult.Of(BossId, stageWon && IsLastStage && !IsChanging, all, retries, speed, ClearedSeconds + Math.Max(0, stageSeconds), rules);
        }

        /// <summary>
        /// The last stage is won: the boss's one transaction. The result is recorded (completed, best stars, result id) and
        /// its new stars are paid from what was just recorded; the caller then saves once, so both are in one snapshot and a
        /// game closed before that save has neither. Once a run: a second call (the final reported twice) returns false and
        /// changes nothing. Without a <paramref name="progress"/> (a boss tried from the Editor) it ends the run only.
        /// </summary>
        public bool Finish(LevelResult result, PlayerProgress progress, EconomyService economy, out LevelReward reward)
        {
            reward = LevelReward.Nothing;
            if (result == null) throw new ArgumentNullException(nameof(result));
            if (!string.Equals(result.LevelId, BossId, StringComparison.Ordinal)) throw new ArgumentException($"the result is for \"{result.LevelId}\", not \"{BossId}\"", nameof(result));
            if (IsFinished || IsChanging || !IsLastStage || !result.Won || result.IsRecorded) return false;
            IsFinished = true;
            StagesCleared = StageCount;
            if (progress == null) return true;
            progress.Record(result);
            if (economy != null) reward = economy.Reward(BossId, result.ResultId);
            return true;
        }

        public override string ToString() => $"{BossId}: stage {StageIndex + 1}/{StageCount}{(IsChanging ? ", changing" : "")}{(IsFinished ? ", finished" : "")}";
    }

    /// <summary>The boss's texts (English, as the game's others).</summary>
    public static class BossTexts
    {
        public const string Badge = "FINAL PUZZLE";
        public const string CompleteTitle = "Final solved!";

        /// <summary>"Final · Stage 1/2".</summary>
        public static string PillLine(BossRun run) => $"Final · Stage {run.StageIndex + 1}/{run.StageCount}";

        /// <summary>"1. Break the ice".</summary>
        public static string GoalLine(BossRun run, int stage) => $"{stage + 1}. {run.Definition.Stages[stage].Goal}";

        /// <summary>The stage change's title: "Stage 1 cleared!", then "Stage 2 of 2".</summary>
        public static string ChangeTitle(BossRun run) =>
            run.IsSwapped ? $"Stage {run.StageIndex + 1} of {run.StageCount}" : $"Stage {run.StagesCleared} cleared!";

        /// <summary>The stage change's text: "Next: ..." the next stage's goal, then the goal itself.</summary>
        public static string ChangeBody(BossRun run) =>
            run.IsSwapped || run.IsLastStage ? run.Stage.Goal : "Next: " + run.Definition.Stages[run.StageIndex + 1].Goal;

        /// <summary>The completion panel's text: the stages, why these stars and the best, or that a test keeps nothing.</summary>
        public static string CompleteBody(BossRun run, LevelResult result)
        {
            string line = $"All {run.StageCount} stages cleared.";
            if (result == null) return line;
            line += "\n" + StarTexts.WonBody(result);
            return result.IsRecorded ? line : line + "\nTest play: nothing is saved.";
        }

        /// <summary>"+90 coins", or empty when nothing was paid.</summary>
        public static string RewardLine(LevelReward reward) => reward != null && reward.Paid ? $"+{reward.Coins} coins" : "";
    }
}
