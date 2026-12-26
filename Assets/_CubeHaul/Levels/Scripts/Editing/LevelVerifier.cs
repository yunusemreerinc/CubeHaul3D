using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CubeHaul.Domain;
using CubeHaul.Levels.Generation;

namespace CubeHaul.Levels.Editing
{
    /// <summary>What checking a level came to (Task 59). Only <see cref="Solved"/> is a claim that it can be won.</summary>
    public enum VerifyState
    {
        /// <summary>A whole winning game was played by the level's own rules, without boosters; its taps are kept.</summary>
        Solved,
        /// <summary>No winning game was found. That does not prove there is none.</summary>
        NotVerified,
        /// <summary>The level has rules, or a combination of them, the game does not play: no claim either way.</summary>
        Unsupported,
        /// <summary>The level has errors (see <see cref="VerifyReport.Issues"/>): it was not played.</summary>
        Invalid,
        Cancelled,
        TimedOut,
    }

    public sealed class VerifyOptions
    {
        /// <summary>The longest the check may take; it then ends as <see cref="VerifyState.TimedOut"/>.</summary>
        public TimeSpan TimeLimit { get; set; } = TimeSpan.FromSeconds(20);
        /// <summary>Random games tried once the greedy player fails, looking for any win. 0: none.</summary>
        public int Attempts { get; set; } = 200;
        /// <summary>The first random game's seed; the k-th is this + 101k, so the same seed always finds the same solution.</summary>
        public int Seed { get; set; } = 1;
        /// <summary>
        /// Random games of the win rate (the difficulty). Its seed is always 1, as in every shipped level, so the measured
        /// difficulty does not depend on <see cref="Seed"/>.
        /// </summary>
        public int RandomGames { get; set; } = RandomPlayer.DefaultGames;
        public int MaxTicks { get; set; } = GreedySolver.DefaultMaxTicks;
    }

    /// <summary>The outcome of <see cref="LevelVerifier.Verify"/>.</summary>
    public sealed class VerifyReport
    {
        public VerifyState State { get; internal set; }
        public bool IsSolved => State == VerifyState.Solved;
        /// <summary>In a sentence, for the editor.</summary>
        public string Message { get; internal set; }
        /// <summary>The level's errors (<see cref="VerifyState.Invalid"/> or Unsupported); empty otherwise.</summary>
        public IReadOnlyList<LevelIssue> Issues { get; internal set; } = new LevelIssue[0];
        /// <summary>The greedy player's game (the one every shipped level is won by), when it was played.</summary>
        public SolveResult? Greedy { get; internal set; }
        /// <summary>Solved by the greedy player itself, not only by a lucky random game.</summary>
        public bool ByGreedy => IsSolved && Greedy.HasValue && Greedy.Value.Solved;
        /// <summary>The seed of the random game that won, when the greedy player did not.</summary>
        public long? SolutionSeed { get; internal set; }
        /// <summary>The winning game's taps, to replay (<see cref="SolutionReplay"/>); empty unless solved.</summary>
        public IReadOnlyList<SolutionTap> Solution { get; internal set; } = new SolutionTap[0];
        /// <summary>The share of random games won, or null when it was not measured (not solved, or no time left).</summary>
        public double? WinRate { get; internal set; }
        public int RandomGames { get; internal set; }
        /// <summary>The level checked (<see cref="LevelVerifier.KeyOf"/>): the report says nothing about any other.</summary>
        public string Key { get; internal set; }

        /// <summary>Is this report about this level, as it is now?</summary>
        public bool IsFor(LevelDefinition level) => level != null && Key != null && Key == LevelVerifier.KeyOf(level);

        /// <summary>The difficulty measured, as a level file keeps it; null unless solved and measured.</summary>
        public DifficultyMetadata ToDifficulty() => !IsSolved || !WinRate.HasValue || !Greedy.HasValue ? null : new DifficultyMetadata
        {
            WinRate = WinRate.Value,
            Label = DifficultyLabels.FromWinRate(WinRate.Value),
            RandomGames = RandomGames,
            Greedy = new GreedyResult { Solved = Greedy.Value.Solved, Ticks = Greedy.Value.Ticks, Taps = Greedy.Value.Taps },
        };

        public override string ToString() => State + ": " + Message;
    }

    /// <summary>
    /// Can this level be won (Task 59)? One check for the editor, the batch and the publishing gate: the validator first,
    /// then the greedy player, then, if it fails, random games from a seed until one wins; every game by the level's own
    /// rules. What was found out, what was not and what cannot be are kept apart (<see cref="VerifyState"/>). It can be
    /// cancelled and has a time limit. Deterministic apart from the clock.
    /// </summary>
    public static class LevelVerifier
    {
        const int SeedStep = 101;

        public static VerifyReport Verify(LevelDefinition level, VerifyOptions options = null, CancellationToken cancel = default)
        {
            if (level == null) throw new ArgumentNullException(nameof(level));
            options = options ?? new VerifyOptions();
            var report = new VerifyReport { Key = KeyOf(level) };
            VerifyReport End(VerifyState state, string message)
            {
                report.State = state;
                report.Message = message;
                return report;
            }

            LevelReadResult read = LevelValidator.Validate(level);
            string unplayed = level.Rules?.Unsupported();
            if (!read.Ok)
            {
                report.Issues = read.Errors;
                LevelIssue refused = read.Errors.FirstOrDefault(e => e.Code == IssueCodes.MechanicsNotCombinable || e.Code == IssueCodes.UnknownMechanic);
                if (refused != null) return End(VerifyState.Unsupported, refused.Message);
                return End(VerifyState.Invalid, read.Errors.Count == 1 ? "the level has an error: " + read.Errors[0].Message : $"the level has {read.Errors.Count} errors");
            }
            if (unplayed != null) return End(VerifyState.Unsupported, $"the solver does not play the \"{unplayed}\" mechanic");
            if (level.Tray == null) return End(VerifyState.Invalid, "the level has no tray yet: generate one");

            using (CancellationTokenSource limit = CancellationTokenSource.CreateLinkedTokenSource(cancel))
            {
                if (options.TimeLimit > TimeSpan.Zero) limit.CancelAfter(options.TimeLimit);
                else limit.Cancel();
                CancellationToken token = limit.Token;
                try
                {
                    var taps = new List<SolutionTap>();
                    report.Greedy = GreedySolver.Solve(level.CreateGame(), options.MaxTicks, taps, token);
                    bool won = report.Greedy.Value.Solved;
                    for (int k = 0; !won && k < options.Attempts; k++)
                    {
                        token.ThrowIfCancellationRequested();
                        taps.Clear();
                        long seed = options.Seed + (long)k * SeedStep;
                        won = RandomPlayer.Play(level.CreateGame(), new Mulberry32(seed), taps);
                        if (won) report.SolutionSeed = seed;
                    }
                    if (!won)
                        return End(VerifyState.NotVerified, $"neither the greedy player nor {options.Attempts} random games cleared the board. It may still be winnable: that is not proof either way");
                    report.Solution = taps.ToArray();
                }
                catch (OperationCanceledException)
                {
                    return cancel.IsCancellationRequested
                        ? End(VerifyState.Cancelled, "the check was cancelled before it found a solution")
                        : End(VerifyState.TimedOut, $"no solution found in {options.TimeLimit.TotalSeconds:0.#} s");
                }
                string how = report.SolutionSeed.HasValue
                    ? $"a random game wins it (seed {report.SolutionSeed}, {report.Solution.Count} taps), but the greedy player does not"
                    : $"the greedy player clears the board in {report.Solution.Count} taps";
                // The solution stands however the measuring ends.
                try
                {
                    report.WinRate = RandomPlayer.WinRate(level, options.RandomGames, 1, token);
                    report.RandomGames = options.RandomGames;
                }
                catch (OperationCanceledException)
                {
                    how += "; its difficulty was not measured (stopped before that)";
                }
                return End(VerifyState.Solved, how);
            }
        }

        /// <summary><see cref="Verify"/> on a worker thread, on a copy of the level.</summary>
        public static Task<VerifyReport> VerifyAsync(LevelDefinition level, VerifyOptions options = null, CancellationToken cancel = default)
        {
            if (level == null) throw new ArgumentNullException(nameof(level));
            LevelDefinition copy = level.DeepCopy();
            return Task.Run(() => Verify(copy, options, cancel)); // not cancelled as a task: the report says it was
        }

        /// <summary>What identifies the level a report is about: everything in it except the difficulty measured from it.</summary>
        public static string KeyOf(LevelDefinition level)
        {
            LevelDefinition bare = level.DeepCopy();
            bare.DifficultyMetadata = null;
            return PublishedLevels.Fingerprint(bare);
        }
    }

    /// <summary>
    /// A recorded solution played again, step by step, on the game's own engine (Task 59): the board (both layers, ice, locks
    /// and roads included), the slots and the tray at any step. Going back plays it again from the start.
    /// </summary>
    public sealed class SolutionReplay
    {
        readonly LevelDefinition level;
        readonly SolutionTap[] taps;
        int next;

        public SolutionReplay(LevelDefinition level, IReadOnlyList<SolutionTap> solution)
        {
            if (level == null) throw new ArgumentNullException(nameof(level));
            this.level = level.DeepCopy();
            taps = (solution ?? new SolutionTap[0]).ToArray();
            // Played once to the end: how long it is, and whether it still wins this level.
            Restart();
            while (Step()) { }
            Length = Tick;
            Wins = Game.Status == GameStatus.Won;
            Restart();
        }

        /// <summary>The game at this step. Read it only: playing it further would leave the solution.</summary>
        public GameEngine Game { get; private set; }
        public LevelDefinition Level => level.DeepCopy();
        /// <summary>Steps played so far.</summary>
        public int Tick { get; private set; }
        /// <summary>Steps in all.</summary>
        public int Length { get; }
        /// <summary>Taps made so far, of <see cref="TapCount"/>.</summary>
        public int TapsDone => next;
        public int TapCount => taps.Length;
        /// <summary>Does the solution clear the board?</summary>
        public bool Wins { get; }

        public void MoveTo(int tick)
        {
            tick = Math.Max(0, Math.Min(Length, tick));
            if (tick < Tick) Restart();
            while (Tick < tick && Step()) { }
        }

        /// <summary>The taps of this step, then the step itself. False when the game is over or nothing is left to do.</summary>
        bool Step()
        {
            if (Game.Status != GameStatus.Playing) return false;
            int before = next;
            while (next < taps.Length && taps[next].Tick <= Tick)
            {
                if (Game.Tap(taps[next].Column) < 0) return false;
                next++;
            }
            if (Game.Status != GameStatus.Playing) return false;
            if (Game.StepQuietly() == 0 && next == before && next == taps.Length && Game.Status == GameStatus.Playing) return false;
            Tick++;
            return true;
        }

        void Restart()
        {
            Game = level.CreateGame();
            Tick = 0;
            next = 0;
        }
    }

    public sealed partial class LevelDraft
    {
        /// <summary>
        /// Keeps the difficulty a check measured (a tray made by hand, or one whose rules changed, has none). False if the
        /// report is not about the level as it is now, or measured nothing.
        /// </summary>
        public bool TakeDifficulty(VerifyReport report)
        {
            if (report == null || picture == null || !report.IsFor(ToDefinition())) return false;
            DifficultyMetadata d = report.ToDifficulty();
            if (d == null) return false;
            Difficulty = d;
            Version++;
            return true;
        }
    }
}
