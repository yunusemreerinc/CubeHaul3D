using System;
using CubeHaul.Domain;

namespace CubeHaul.Levels
{
    /// <summary>
    /// Can every mystery cube of a level be revealed (Task 42, docs/MECHANICS.md)? Asked of the board itself, with the
    /// game's own rules: every cube that can be collected is collected, in any order, until none can. Collecting only
    /// ever opens space and reveals cubes, so what is left at the end is the same in every order: the cubes no tray and
    /// no player could ever clear, and among them the mystery cubes whose rule is never met. A level with any of those
    /// cannot be finished, so the validator rejects it (MYSTERY_NEVER_REVEALED). Whether a given tray solves the level is
    /// the solver's question (<see cref="Generation.GreedySolver"/>), asked separately.
    /// </summary>
    public static class MysteryCheck
    {
        /// <summary>What the check found, by cell.</summary>
        public sealed class Result
        {
            readonly bool[] neverRevealed;
            readonly bool[] revealedAtStart;

            internal Result(bool[] neverRevealed, bool[] revealedAtStart, int stranded)
            {
                this.neverRevealed = neverRevealed;
                this.revealedAtStart = revealedAtStart;
                Stranded = stranded;
            }

            /// <summary>A mystery cube whose color would never be shown.</summary>
            public bool NeverRevealed(int cell) => neverRevealed[cell];

            /// <summary>A mystery cube shown before the first move (revealed when exposed, and exposed from the start).</summary>
            public bool RevealedAtStart(int cell) => revealedAtStart[cell];

            /// <summary>Cubes that could never be collected (the hidden ones and every cube only they open the way to).</summary>
            public int Stranded { get; }

            /// <summary>Every cube can be collected: the rules leave no dead end.</summary>
            public bool AllClear => Stranded == 0;
        }

        public static Result Analyze(LevelDefinition level)
        {
            if (level == null) throw new ArgumentNullException(nameof(level));
            PictureDefinition p = level.Picture;
            return Analyze(p.Width, p.Height, p.Cells, p.Palette.Length, level.Edges, level.ToBoardRules());
        }

        /// <summary>The check on a picture with these rules (the board's constructor rejects rules that do not fit it).</summary>
        public static Result Analyze(int width, int height, int[] cells, int colorCount, OpenEdges edges, BoardRules rules)
        {
            var board = new Board(width, height, cells, colorCount, edges, rules);
            int n = board.CellCount;
            var atStart = new bool[n];
            for (int k = 0; k < board.RevealedCount; k++) atStart[board.RevealedAt(k)] = true;

            bool progress = true;
            while (progress)
            {
                progress = false;
                for (int color = 0; color < board.ColorCount; color++)
                {
                    while (board.ReachableCount(color) > 0)
                    {
                        int cell = board.PickTarget(color);
                        board.Claim(cell);
                        board.Eat(cell);
                        progress = true;
                    }
                }
            }

            var never = new bool[n];
            for (int i = 0; i < n; i++) never[i] = board.IsHidden(i);
            return new Result(never, atStart, board.Remaining);
        }
    }
}
