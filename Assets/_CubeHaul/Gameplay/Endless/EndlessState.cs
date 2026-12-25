using System;
using System.Globalization;

namespace CubeHaul.Gameplay.Endless
{
    /// <summary>The run being played, as the save keeps it. Immutable.</summary>
    public sealed class EndlessRun
    {
        public EndlessRun(int number, int seed, int stage, int score, int retries, EndlessSource source)
        {
            Number = number;
            Seed = seed;
            Stage = stage;
            Score = score;
            Retries = retries;
            Source = source;
        }

        /// <summary>From 1: the player's first run, second, …</summary>
        public int Number { get; }
        public string Id => EndlessState.RunIdOf(Number);
        /// <summary>With the stage it decides everything of a level.</summary>
        public int Seed { get; }
        /// <summary>The stage to play, from 1; the ones before it are cleared.</summary>
        public int Stage { get; }
        public int Score { get; }
        /// <summary>Retries left, for all its stages.</summary>
        public int Retries { get; }
        /// <summary>What the stage to play was made from; Unknown until it is started.</summary>
        public EndlessSource Source { get; }

        internal EndlessRun With(int? stage = null, int? score = null, int? retries = null, EndlessSource? source = null) =>
            new EndlessRun(Number, Seed, stage ?? Stage, score ?? Score, retries ?? Retries, source ?? Source);

        public bool ContentEquals(EndlessRun other) => other != null && Number == other.Number && Seed == other.Seed && Stage == other.Stage &&
                                                       Score == other.Score && Retries == other.Retries && Source == other.Source;
    }

    /// <summary>
    /// The Endless mode as the save keeps it (Task 55, docs/ENDLESS.md; schema 10): the run being played, the best stage
    /// and score, up to which stage coins were paid, and how the last run ended. Engine-free.
    /// </summary>
    public sealed class EndlessState
    {
        public const string IdPrefix = "endless-";
        public const int MaxStage = 1_000_000;

        /// <summary>Runs started: the last one's number.</summary>
        public int Runs { get; private set; }
        /// <summary>The run being played, or null.</summary>
        public EndlessRun Run { get; private set; }
        /// <summary>The most stages cleared in a run.</summary>
        public int BestStage { get; private set; }
        public int BestScore { get; private set; }
        /// <summary>The coins of the stages up to this one were paid, whatever run cleared them.</summary>
        public int PaidStage { get; private set; }
        /// <summary>How many stages the last run that ended cleared; -1 before one has.</summary>
        public int LastStages { get; private set; } = -1;
        public int LastScore { get; private set; }
        public bool HasLast => LastStages >= 0;

        /// <summary>"endless-000012".</summary>
        public static string RunIdOf(int run) => IdPrefix + run.ToString("D6", CultureInfo.InvariantCulture);
        /// <summary>"endless-000012-s7": the stage's level id.</summary>
        public static string LevelIdOf(int run, int stage) => RunIdOf(run) + "-s" + stage.ToString(CultureInfo.InvariantCulture);

        internal void Start(int seed, int retries)
        {
            Runs++;
            Run = new EndlessRun(Runs, seed, 1, 0, retries, EndlessSource.Unknown);
        }

        internal void SetSource(EndlessSource source) => Run = Run.With(source: source);
        internal void SpendRetry() => Run = Run.With(retries: Run.Retries - 1);

        /// <summary>The run's stage is cleared: the next one waits. The best is kept at once, not at the run's end.</summary>
        internal void Clear(int points)
        {
            BestStage = Math.Max(BestStage, Run.Stage);
            int score = (int)Math.Min(int.MaxValue, (long)Run.Score + points);
            BestScore = Math.Max(BestScore, score);
            Run = Run.With(stage: Run.Stage + 1, score: score, source: EndlessSource.Unknown);
        }

        internal void MarkPaid(int stage) => PaidStage = stage;

        internal void End()
        {
            LastStages = Run.Stage - 1;
            LastScore = Run.Score;
            Run = null;
        }

        /// <summary>The state read from a save, or null with the problem when its numbers cannot belong together.</summary>
        /// <param name="lastStages">-1: no run has ended.</param>
        public static EndlessState Restore(int runs, EndlessRun run, int bestStage, int bestScore, int paidStage, int lastStages, int lastScore, out string problem)
        {
            problem = null;
            if (runs < 0 || bestStage < 0 || bestScore < 0 || paidStage < 0 || lastStages < -1 || lastScore < 0) problem = "an endless number is below 0";
            else if (paidStage > bestStage) problem = "endless coins were paid for a stage not cleared";
            else if (lastStages > bestStage || lastScore > bestScore) problem = "the last endless run is better than the best";
            else if (runs == 0 && (run != null || bestStage > 0 || bestScore > 0 || lastStages >= 0)) problem = "endless results without a run";
            else if (run != null && (run.Number != runs || run.Seed < 0 || run.Stage < 1 || run.Stage > MaxStage || run.Score < 0 || run.Retries < 0 || run.Retries > EndlessConfig.MaxRetries))
                problem = "the endless run is not valid";
            else if (run != null && (run.Stage - 1 > bestStage || run.Score > bestScore)) problem = "the endless run is better than the best";
            if (problem != null) return null;
            return new EndlessState { Runs = runs, Run = run, BestStage = bestStage, BestScore = bestScore, PaidStage = paidStage, LastStages = lastStages, LastScore = lastScore };
        }

        public EndlessState Clone() => (EndlessState)MemberwiseClone(); // the run is immutable

        public bool ContentEquals(EndlessState other) =>
            other != null && Runs == other.Runs && (Run == null ? other.Run == null : Run.ContentEquals(other.Run)) && BestStage == other.BestStage && BestScore == other.BestScore &&
            PaidStage == other.PaidStage && LastStages == other.LastStages && LastScore == other.LastScore;

        public override string ToString() => $"endless best {BestStage} ({BestScore}), {(Run == null ? "no run" : $"{Run.Id} at stage {Run.Stage}")}";
    }
}
