using System;
using CubeHaul.Domain;

namespace CubeHaul.Levels
{
    /// <summary>
    /// Do a level's mechanics leave a dead end (Tasks 42–44, docs/MECHANICS.md)? Can every mystery cube be revealed,
    /// every iced cube melt, every key be collected and every lock open? Asked of the board itself, with the game's own
    /// rules: every cube that can be collected is collected, in any order, until none can. Collecting only ever opens
    /// space, reveals cubes, takes ice off and opens locks, so what is left at the end is the same in every order: the
    /// cubes no tray and no player could ever clear, and among them the mystery cubes whose rule is never met, the iced
    /// cubes that never melt, the key cubes never reached (a key behind its own lock, or keys locking each other in a
    /// cycle) and the locks they would open. A level with any of those cannot be finished, so the validator rejects it
    /// (MYSTERY_NEVER_REVEALED, ICE_NEVER_MELTS, KEY_NEVER_COLLECTED, LOCK_NEVER_OPENS). Road openings (Task 47) open as
    /// their cube is collected or their key earned, so the same play tells which never open (ROAD_NEVER_OPENS). Whether a given tray
    /// solves the level is the solver's question (<see cref="Generation.GreedySolver"/>), asked separately.
    /// </summary>
    public static class MechanicCheck
    {
        /// <summary>What the check found, by cell.</summary>
        public sealed class Result
        {
            readonly bool[] neverRevealed;
            readonly bool[] revealedAtStart;
            readonly int[] iceLeft;
            readonly bool[] keyLeft;
            readonly bool[] lockLeft;
            readonly bool[] roadLeft;

            internal Result(bool[] neverRevealed, bool[] revealedAtStart, int[] iceLeft, bool[] keyLeft, bool[] lockLeft, bool[] roadLeft, int stranded, int firstStranded)
            {
                this.roadLeft = roadLeft;
                this.neverRevealed = neverRevealed;
                this.revealedAtStart = revealedAtStart;
                this.iceLeft = iceLeft;
                this.keyLeft = keyLeft;
                this.lockLeft = lockLeft;
                Stranded = stranded;
                FirstStranded = firstStranded;
            }

            /// <summary>A mystery cube whose color would never be shown.</summary>
            public bool NeverRevealed(int cell) => neverRevealed[cell];

            /// <summary>A mystery cube shown before the first move (revealed when exposed, and exposed from the start).</summary>
            public bool RevealedAtStart(int cell) => revealedAtStart[cell];

            /// <summary>An iced cube that would never melt (Task 43).</summary>
            public bool NeverMelts(int cell) => iceLeft[cell] > 0;

            /// <summary>Layers of ice that would be left on this cell's cube at the end (0 for a cube that melts).</summary>
            public int IceLeft(int cell) => iceLeft[cell];

            /// <summary>A key cube that would never be collected, so its key is never earned (Task 44).</summary>
            public bool KeyNeverCollected(int cell) => keyLeft[cell];

            /// <summary>A lock (locked cube or gate) that would never open (Task 44).</summary>
            public bool LockNeverOpens(int cell) => lockLeft[cell];

            /// <summary>Road opening <paramref name="k"/> (the level's order) would never open (Task 47).</summary>
            public bool RoadNeverOpens(int k) => roadLeft[k];

            /// <summary>Cubes that could never be collected (the hidden, iced and locked ones, and every cube only they open the way to).</summary>
            public int Stranded { get; }

            /// <summary>The first cell (row-major) whose cube could never be collected, or -1.</summary>
            public int FirstStranded { get; }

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
            var ice = new int[n];
            var keyLeft = new bool[n];
            var lockLeft = new bool[n];
            int first = -1;
            for (int i = 0; i < n; i++)
            {
                if (first < 0 && board.Cell(i) != Cells.Empty) first = i;
                never[i] = board.IsHidden(i);
                ice[i] = board.IceLayers(i);
                keyLeft[i] = board.KeyOf(i) >= 0;
                lockLeft[i] = board.LockOf(i) >= 0;
            }
            var roadLeft = new bool[board.RoadOpeningCount];
            for (int k = 0; k < roadLeft.Length; k++) roadLeft[k] = !board.IsRoadOpen(k);
            return new Result(never, atStart, ice, keyLeft, lockLeft, roadLeft, board.Remaining, first);
        }
    }
}
