using System;
using System.Collections.Generic;
using System.Threading;
using CubeHaul.Domain;

namespace CubeHaul.Levels.Generation
{
    /// <summary>cube-hunt SolveResult.</summary>
    public readonly struct SolveResult : IEquatable<SolveResult>
    {
        public bool Solved { get; }
        public int Ticks { get; }
        public int Taps { get; }

        public SolveResult(bool solved, int ticks, int taps)
        {
            Solved = solved;
            Ticks = ticks;
            Taps = taps;
        }

        public bool Equals(SolveResult other) => Solved == other.Solved && Ticks == other.Ticks && Taps == other.Taps;
        public override bool Equals(object obj) => obj is SolveResult o && Equals(o);
        public override int GetHashCode() => (Solved ? 1 : 0) ^ (Ticks * 397) ^ (Taps * 7919);
        public override string ToString() => $"solved {Solved}, {Ticks} ticks, {Taps} taps";
    }

    /// <summary>One tap of a recorded game (Task 59): the column, once this many steps had been played.</summary>
    public readonly struct SolutionTap : IEquatable<SolutionTap>
    {
        public SolutionTap(int tick, int column)
        {
            Tick = tick;
            Column = column;
        }

        public int Tick { get; }
        public int Column { get; }

        public bool Equals(SolutionTap other) => Tick == other.Tick && Column == other.Column;
        public override bool Equals(object obj) => obj is SolutionTap o && Equals(o);
        public override int GetHashCode() => Tick * 31 + Column;
        public override string ToString() => $"{Tick}: column {Column + 1}";
    }

    /// <summary>What a solver can say about a level (Task 43): it is solved, it is not, or the solver cannot tell.</summary>
    public enum SolveVerdict
    {
        Solved,
        NotSolved,
        /// <summary>The level has rules the solver does not play by: no claim either way.</summary>
        Unsupported,
    }

    /// <summary>A solver's verdict on a level, with its run (none when <see cref="SolveVerdict.Unsupported"/>).</summary>
    public readonly struct SolveCheck
    {
        public SolveVerdict Verdict { get; }
        public SolveResult Result { get; }
        /// <summary>Why it could not be checked (Unsupported), or null.</summary>
        public string Reason { get; }

        public SolveCheck(SolveVerdict verdict, SolveResult result, string reason)
        {
            Verdict = verdict;
            Result = result;
            Reason = reason;
        }

        public bool Solved => Verdict == SolveVerdict.Solved;

        public override string ToString() => Verdict == SolveVerdict.Unsupported ? "cannot be checked: " + Reason : Verdict + " (" + Result + ")";
    }

    /// <summary>
    /// cube-hunt solveGreedy (src/levels/solver.ts): plays a level with a simple greedy strategy. A win shows the level
    /// is winnable without boosters; a loss proves nothing (the generator just tries again).
    /// </summary>
    public static class GreedySolver
    {
        public const int DefaultMaxTicks = 200_000;

        public static SolveResult Solve(LevelDefinition level, int maxTicks = DefaultMaxTicks) => Solve(level.CreateGame(), maxTicks);

        /// <summary>
        /// solveGreedy on a level with its own rules (mechanics included), or <see cref="SolveVerdict.Unsupported"/> when
        /// it has a mechanic the board does not play by. Never "solved" for rules it did not play.
        /// </summary>
        public static SolveCheck Check(LevelDefinition level, int maxTicks = DefaultMaxTicks)
        {
            if (level == null) throw new ArgumentNullException(nameof(level));
            string unsupported = level.Rules?.Unsupported();
            if (unsupported != null)
                return new SolveCheck(SolveVerdict.Unsupported, default, $"the solver does not play the \"{unsupported}\" mechanic");
            SolveResult r = Solve(level, maxTicks);
            return new SolveCheck(r.Solved ? SolveVerdict.Solved : SolveVerdict.NotSolved, r, null);
        }

        public static SolveResult Solve(PictureDefinition picture, OpenEdges edges, int slotCount, TrayDefinition tray, int maxTicks = DefaultMaxTicks) =>
            Solve(GameFactory.CreateGame(picture, edges, slotCount, tray), maxTicks);

        /// <summary>Plays this fresh game to the end (or <paramref name="maxTicks"/> steps).</summary>
        /// <param name="record">If given, receives every tap, in order (Task 59: the sample solution).</param>
        public static SolveResult Solve(GameEngine g, int maxTicks = DefaultMaxTicks, List<SolutionTap> record = null, CancellationToken cancel = default)
        {
            int ticks = 0, taps = 0;
            while (g.Status == GameStatus.Playing && ticks < maxTicks)
            {
                cancel.ThrowIfCancellationRequested();
                // Fill free slots with crates that can eat right away.
                while (g.State.HasFreeSlot())
                {
                    int col = ChooseTap(g.State, false);
                    if (col < 0) break;
                    record?.Add(new SolutionTap(ticks, col));
                    g.Tap(col);
                    taps++;
                }
                if (g.Status != GameStatus.Playing) break;
                int sent = g.StepQuietly();
                ticks++;
                if (sent == 0 && g.Status == GameStatus.Playing)
                {
                    // Nothing is eating: something has to be tapped, even a blocked color.
                    int col = ChooseTap(g.State, true);
                    if (col < 0) break;
                    record?.Add(new SolutionTap(ticks, col));
                    g.Tap(col);
                    taps++;
                }
            }
            return new SolveResult(g.Status == GameStatus.Won, ticks, taps);
        }

        /// <summary>
        /// The column to tap: the most exposed cubes per crate of that color already in a slot; when forced, plus a
        /// little for the cubes left (likely to open soon). Ties go to the first column (strict &gt;, as TypeScript).
        /// </summary>
        public static int ChooseTap(GameState g, bool force)
        {
            int best = -1;
            double bestScore = double.NegativeInfinity;
            Board board = g.Board;
            for (int c = 0; c < g.ColumnCount; c++)
            {
                Crate b = g.Front(c);
                if (b == null) continue;
                if (b.IsMultiColor)
                {
                    // Task 45, not in cube-hunt: the same score over the colors the crate still has trucks of.
                    int r = g.ReachFor(b);
                    if (!force && r == 0) continue;
                    int left = 0;
                    for (int k = 0; k < b.ColorCount; k++)
                        if (b.CountAt(k) > 0) left += board.RemainingOf(b.ColorAt(k));
                    double multi = r / (1.0 + g.DockedLike(b)) + (force ? left * 1e-3 : 0);
                    if (multi > bestScore)
                    {
                        bestScore = multi;
                        best = c;
                    }
                    continue;
                }
                int reach = board.ReachableCount(b.Color);
                if (!force && reach == 0) continue;
                int sameColor = 0;
                for (int s = 0; s < g.SlotCount; s++)
                    if (g.SlotAt(s) is Crate docked && (docked.IsMultiColor ? docked.Carries(b.Color) : docked.Color == b.Color)) sameColor++;
                double score = reach / (1.0 + sameColor) + (force ? board.RemainingOf(b.Color) * 1e-3 : 0);
                if (score > bestScore)
                {
                    bestScore = score;
                    best = c;
                }
            }
            return best;
        }
    }

    /// <summary>
    /// cube-hunt randomWinRate: the share of games won by a careless player who taps a random crate whenever a slot is
    /// free. 1 = cannot lose, 0 = needs real planning. Game k is seeded with <c>seed + 101k</c>.
    /// </summary>
    public static class RandomPlayer
    {
        public const int DefaultGames = 24;

        /// <summary>The level's win rate, played with its rules (a level with mechanics, Task 42, plays by them).</summary>
        public static double WinRate(LevelDefinition level, int games = DefaultGames, long seed = 1, CancellationToken cancel = default) =>
            WinRate(level.Picture, level.Edges, level.SlotCount, level.Tray, games, seed, null, cancel, level.ToBoardRules(), level.CargoCapacity());

        /// <param name="results">If given (length &gt;= games), receives each game's outcome.</param>
        /// <param name="rules">The board's extra rules (Task 42); null: none, as cube-hunt.</param>
        /// <param name="cargoCapacity">Cubes a truck hauls in one trip (Task 48); 1: classic.</param>
        public static double WinRate(PictureDefinition picture, OpenEdges edges, int slotCount, TrayDefinition tray, int games = DefaultGames, long seed = 1,
            bool[] results = null, CancellationToken cancel = default, BoardRules rules = null, int cargoCapacity = 1)
        {
            if (games <= 0) throw new ArgumentOutOfRangeException(nameof(games));
            List<IReadOnlyList<CrateSpec>> specs = GameFactory.Specs(tray);
            int wins = 0;
            for (int k = 0; k < games; k++)
            {
                cancel.ThrowIfCancellationRequested();
                var game = new GameEngine(picture.CreateBoard(edges, rules), specs, slotCount, cargoCapacity);
                bool won = Play(game, new Mulberry32(seed + k * 101L));
                if (results != null) results[k] = won;
                if (won) wins++;
            }
            return (double)wins / games;
        }

        /// <summary>One careless game. True if won.</summary>
        /// <param name="record">If given, receives every tap, in order (Task 59).</param>
        public static bool Play(GameEngine g, Mulberry32 rng, List<SolutionTap> record = null)
        {
            GameState s = g.State;
            int ticks = 0;
            var columns = new int[s.ColumnCount];
            while (g.Status == GameStatus.Playing)
            {
                int taps = 0;
                while (g.Status == GameStatus.Playing && s.HasFreeSlot())
                {
                    int n = 0;
                    for (int c = 0; c < s.ColumnCount; c++)
                        if (s.ColumnLength(c) > 0) columns[n++] = c;
                    if (n == 0) break;
                    int column = columns[rng.NextIndex(n)];
                    record?.Add(new SolutionTap(ticks, column));
                    g.Tap(column);
                    taps++;
                }
                if (g.Status != GameStatus.Playing) break;
                // TypeScript would loop forever here: no tap, nothing sent, so the next round is the same. Only a tray
                // whose truck counts do not match the picture can get here (I-01); the generator never makes one.
                if (g.StepQuietly() == 0 && taps == 0 && g.Status == GameStatus.Playing) break;
                ticks++;
            }
            return g.Status == GameStatus.Won;
        }
    }
}
