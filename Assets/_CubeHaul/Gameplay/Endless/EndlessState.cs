using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace CubeHaul.Gameplay.Endless
{
    /// <summary>The run being played, as the save keeps it. Immutable.</summary>
    public sealed class EndlessRun
    {
        public EndlessRun(int number, int seed, int stage, int score, int retries, EndlessSource source, string difficulty = null)
        {
            Difficulty = difficulty;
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
        /// <summary>The difficulty it was started with (a band's id, Task 56), for all its stages; null: it rises stage by stage.</summary>
        public string Difficulty { get; }

        internal EndlessRun With(int? stage = null, int? score = null, int? retries = null, EndlessSource? source = null) =>
            new EndlessRun(Number, Seed, stage ?? Stage, score ?? Score, retries ?? Retries, source ?? Source, Difficulty);

        public bool ContentEquals(EndlessRun other) => other != null && Number == other.Number && Seed == other.Seed && Stage == other.Stage &&
                                                       Score == other.Score && Retries == other.Retries && Source == other.Source && Difficulty == other.Difficulty;
    }

    /// <summary>The best stage and score of the runs of one difficulty (Task 56). Immutable.</summary>
    public readonly struct EndlessBest
    {
        public EndlessBest(string difficulty, int stage, int score)
        {
            Difficulty = difficulty;
            Stage = stage;
            Score = score;
        }

        public string Difficulty { get; }
        public int Stage { get; }
        public int Score { get; }
    }

    /// <summary>
    /// The Endless mode as the save keeps it (Task 55, docs/ENDLESS.md; schema 10): the run being played, the best stage
    /// and score, up to which stage coins were paid, and how the last run ended. From schema 11 (Task 56,
    /// docs/DIFFICULTY_BANDS.md) also the difficulty chosen for the next run and the best of each difficulty. Engine-free.
    /// </summary>
    public sealed class EndlessState
    {
        public const string IdPrefix = "endless-";
        public const int MaxStage = 1_000_000;

        /// <summary>Runs started: the last one's number.</summary>
        public int Runs { get; private set; }
        /// <summary>The run being played, or null.</summary>
        public EndlessRun Run { get; private set; }
        /// <summary>The difficulty the next run will have (a band's id), or null: it rises stage by stage. Not the run's being played.</summary>
        public string Selected { get; private set; }
        /// <summary>The most stages cleared in a run whose difficulty rises; each chosen difficulty has its own (<see cref="BestOf"/>).</summary>
        public int BestStage { get; private set; }
        public int BestScore { get; private set; }

        readonly List<EndlessBest> bests = new List<EndlessBest>();
        /// <summary>The best of each difficulty that has had a stage cleared, by id.</summary>
        public IReadOnlyList<EndlessBest> Bests => bests;

        /// <summary>The best of the runs of a difficulty (null: those that rise).</summary>
        public EndlessBest BestOf(string difficulty)
        {
            if (difficulty == null) return new EndlessBest(null, BestStage, BestScore);
            int i = bests.FindIndex(b => b.Difficulty == difficulty);
            return i >= 0 ? bests[i] : new EndlessBest(difficulty, 0, 0);
        }

        /// <summary>The most stages cleared in any run.</summary>
        public int MostStages => bests.Aggregate(BestStage, (most, b) => Math.Max(most, b.Stage));

        /// <summary>The coins of the stages up to this one were paid, whatever run cleared them.</summary>
        public int PaidStage { get; private set; }
        /// <summary>How many stages the last run that ended cleared; -1 before one has.</summary>
        public int LastStages { get; private set; } = -1;
        public int LastScore { get; private set; }
        public string LastDifficulty { get; private set; }
        public bool HasLast => LastStages >= 0;

        /// <summary>"endless-000012".</summary>
        public static string RunIdOf(int run) => IdPrefix + run.ToString("D6", CultureInfo.InvariantCulture);
        /// <summary>"endless-000012-s7": the stage's level id.</summary>
        public static string LevelIdOf(int run, int stage) => RunIdOf(run) + "-s" + stage.ToString(CultureInfo.InvariantCulture);

        internal void Start(int seed, int retries)
        {
            Runs++;
            Run = new EndlessRun(Runs, seed, 1, 0, retries, EndlessSource.Unknown, Selected);
        }

        internal void Select(string difficulty) => Selected = difficulty;

        internal void SetSource(EndlessSource source) => Run = Run.With(source: source);
        internal void SpendRetry() => Run = Run.With(retries: Run.Retries - 1);

        /// <summary>The run's stage is cleared: the next one waits. The best is kept at once, not at the run's end.</summary>
        internal void Clear(int points)
        {
            int score = (int)Math.Min(int.MaxValue, (long)Run.Score + points);
            EndlessBest best = BestOf(Run.Difficulty);
            best = new EndlessBest(best.Difficulty, Math.Max(best.Stage, Run.Stage), Math.Max(best.Score, score));
            if (best.Difficulty == null)
            {
                BestStage = best.Stage;
                BestScore = best.Score;
            }
            else
            {
                bests.RemoveAll(b => b.Difficulty == best.Difficulty);
                bests.Add(best);
                bests.Sort((a, b) => string.CompareOrdinal(a.Difficulty, b.Difficulty));
            }
            Run = Run.With(stage: Run.Stage + 1, score: score, source: EndlessSource.Unknown);
        }

        internal void MarkPaid(int stage) => PaidStage = stage;

        internal void End()
        {
            LastStages = Run.Stage - 1;
            LastScore = Run.Score;
            LastDifficulty = Run.Difficulty;
            Run = null;
        }

        /// <summary>The state read from a save, or null with the problem when its numbers cannot belong together.</summary>
        /// <param name="lastStages">-1: no run has ended.</param>
        public static EndlessState Restore(int runs, EndlessRun run, int bestStage, int bestScore, int paidStage, int lastStages, int lastScore, out string problem,
            string selected = null, IReadOnlyList<EndlessBest> bests = null, string lastDifficulty = null)
        {
            problem = null;
            var state = new EndlessState
            {
                Runs = runs, Run = run, Selected = selected, BestStage = bestStage, BestScore = bestScore, PaidStage = paidStage,
                LastStages = lastStages, LastScore = lastScore, LastDifficulty = lastDifficulty,
            };
            string before = null;
            foreach (EndlessBest b in bests ?? new EndlessBest[0])
            {
                // As they are written: in order, each once, none empty.
                if (!IsId(b.Difficulty) || string.CompareOrdinal(before, b.Difficulty) >= 0 || b.Stage < 1 || b.Score < 0) problem = "an endless difficulty's best is not valid";
                before = b.Difficulty;
                state.bests.Add(b);
            }
            if (problem != null) return null;
            EndlessBest last = state.BestOf(lastDifficulty), current = state.BestOf(run?.Difficulty);
            if (runs < 0 || bestStage < 0 || bestScore < 0 || paidStage < 0 || lastStages < -1 || lastScore < 0) problem = "an endless number is below 0";
            else if ((selected != null && !IsId(selected)) || (run?.Difficulty != null && !IsId(run.Difficulty)) || (lastDifficulty != null && (!IsId(lastDifficulty) || lastStages < 0)))
                problem = "an endless difficulty is not valid";
            else if (paidStage > state.MostStages) problem = "endless coins were paid for a stage not cleared";
            else if (lastStages > last.Stage || lastScore > last.Score) problem = "the last endless run is better than the best";
            else if (runs == 0 && (run != null || bestStage > 0 || bestScore > 0 || lastStages >= 0 || state.bests.Count > 0)) problem = "endless results without a run";
            else if (run != null && (run.Number != runs || run.Seed < 0 || run.Stage < 1 || run.Stage > MaxStage || run.Score < 0 || run.Retries < 0 || run.Retries > EndlessConfig.MaxRetries))
                problem = "the endless run is not valid";
            else if (run != null && (run.Stage - 1 > current.Stage || run.Score > current.Score)) problem = "the endless run is better than the best";
            return problem == null ? state : null;
        }

        /// <summary>What a band's id looks like. One the game does not have any more is still a valid save's.</summary>
        static bool IsId(string id) => id != null && id.Length > 0 && id.Length <= 32 && id.All(c => (c >= 'a' && c <= 'z') || c == '-');

        public EndlessState Clone()
        {
            var copy = new EndlessState
            {
                Runs = Runs, Run = Run, Selected = Selected, BestStage = BestStage, BestScore = BestScore, PaidStage = PaidStage,
                LastStages = LastStages, LastScore = LastScore, LastDifficulty = LastDifficulty,
            };
            copy.bests.AddRange(bests);
            return copy;
        }

        public bool ContentEquals(EndlessState other) =>
            other != null && Runs == other.Runs && (Run == null ? other.Run == null : Run.ContentEquals(other.Run)) && BestStage == other.BestStage && BestScore == other.BestScore &&
            PaidStage == other.PaidStage && LastStages == other.LastStages && LastScore == other.LastScore && LastDifficulty == other.LastDifficulty &&
            Selected == other.Selected && bests.SequenceEqual(other.bests);

        public override string ToString() => $"endless best {BestStage} ({BestScore}), {(Run == null ? "no run" : $"{Run.Id} at stage {Run.Stage}")}";
    }
}
