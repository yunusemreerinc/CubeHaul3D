using System;
using System.Collections.Generic;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Layout;
using CubeHaul.Levels;

namespace CubeHaul.Gameplay.Grid
{
    /// <summary>What the view shows for a cell.</summary>
    public enum CubeState : byte
    {
        /// <summary>No cube: an empty cell of the picture, or a cube already collected.</summary>
        Empty,
        /// <summary>A cube on the board.</summary>
        Present,
        /// <summary>A cube a truck is on its way for: still on the board and still shown (the timing contract).</summary>
        Claimed,
        /// <summary>
        /// A mystery cube whose color is not shown yet (Task 42, docs/MECHANICS.md): on the board, blocking the way, drawn
        /// as a question mark. It becomes <see cref="Present"/> when the board reveals it.
        /// </summary>
        Hidden,
    }

    /// <summary>
    /// The cube field the 3D view draws, engine-free (docs/GRID_VIEW.md): one cube per non-empty cell of
    /// <c>LevelDefinition.picture.cells</c>, addressed by the same row-major cell index as <see cref="Board"/>, its color
    /// the palette entry and its place cube-hunt's cell center (<see cref="DesignLayout.CellCenter"/>). It follows the game
    /// only through <see cref="Sync"/>: a cell the board has emptied loses its cube, a claimed one keeps it, a mystery cube
    /// the board still hides is <see cref="CubeState.Hidden"/> (Task 42), and an iced cube keeps its state but shows its
    /// layers of ice (<see cref="IceOf"/>, Task 43). A key cube shows its key and a locked cube its padlock until the
    /// board opens it, and an empty cell with a closed gate shows the gate (<see cref="KeyOf"/>, <see cref="LockOf"/>,
    /// Task 44). A stacked cell (Task 46) has a second cube under its own (<see cref="UnderOf"/>): <see cref="ColorOf"/> is
    /// the top one, the one a truck takes; once the board has collected it, the one under it is the cell's cube (its color
    /// in <see cref="ColorOf"/>, nothing under it any more). Nothing here (and nothing in the view) uses
    /// physics to decide anything.
    /// </summary>
    public sealed class CubeField
    {
        readonly int[] colors;
        readonly CubeState[] states;
        readonly byte[] ice;
        /// <summary>The key a cube shows (-1: none), Task 44.</summary>
        readonly short[] keys;
        /// <summary>The key of the closed lock a cell shows, on a cube or a gate (-1: none), Task 44.</summary>
        readonly short[] locks;
        /// <summary>The color of the cube under the cell's cube (Task 46), or Cells.Empty.</summary>
        readonly int[] under;
        readonly RectD field;

        public CubeField(PictureDefinition picture) : this(picture, null)
        {
        }

        /// <param name="picture">The level's picture: the top cube of each cell.</param>
        /// <param name="underColors">
        /// Stacked cubes (Task 46): per cell the color of the cube under the picture's cube, or Cells.Empty
        /// (<c>LevelRules.UnderColors</c>); null for none.
        /// </param>
        public CubeField(PictureDefinition picture, int[] underColors)
        {
            if (picture == null) throw new ArgumentNullException(nameof(picture));
            if (picture.Width < 1 || picture.Height < 1 || picture.Cells == null || picture.Cells.Length != picture.Width * picture.Height)
                throw new ArgumentException("picture cells must be width x height", nameof(picture));
            Width = picture.Width;
            Height = picture.Height;
            colors = (int[])picture.Cells.Clone();
            states = new CubeState[colors.Length];
            ice = new byte[colors.Length];
            keys = new short[colors.Length];
            locks = new short[colors.Length];
            for (int i = 0; i < colors.Length; i++) keys[i] = locks[i] = -1;
            Palette = new PaletteColor[picture.Palette.Length];
            for (int c = 0; c < Palette.Length; c++) Palette[c] = PaletteColor.Parse(picture.Palette[c]);
            for (int i = 0; i < colors.Length; i++)
            {
                if (colors[i] == Cells.Empty) continue;
                if (colors[i] < 0 || colors[i] >= Palette.Length) throw new ArgumentException($"cell {i} has color {colors[i]} outside the palette", nameof(picture));
                states[i] = CubeState.Present;
                PresentCount++;
            }
            under = new int[colors.Length];
            for (int i = 0; i < under.Length; i++) under[i] = Cells.Empty;
            if (underColors != null)
            {
                if (underColors.Length != colors.Length) throw new ArgumentException("one color per cell under the picture", nameof(underColors));
                for (int i = 0; i < under.Length; i++)
                {
                    int c = underColors[i];
                    if (c == Cells.Empty) continue;
                    if (colors[i] == Cells.Empty) throw new ArgumentException($"a cube under cell {i}, which has none on top", nameof(underColors));
                    if (c < 0 || c >= Palette.Length) throw new ArgumentException($"the cube under cell {i} has color {c} outside the palette", nameof(underColors));
                    under[i] = c;
                    StackedCount++;
                }
            }
            field = DesignLayout.Field(Width, Height);
            CellSize = field.Width / Width;
        }

        public int Width { get; }
        public int Height { get; }
        public int CellCount => colors.Length;
        public PaletteColor[] Palette { get; }
        /// <summary>Side of a cell, design units.</summary>
        public double CellSize { get; }
        /// <summary>The cube field on the board, design units.</summary>
        public RectD Field => field;

        public int PresentCount { get; private set; }
        public int ClaimedCount { get; private set; }
        /// <summary>Mystery cubes shown as a question mark (Task 42).</summary>
        public int HiddenCount { get; private set; }
        /// <summary>Cubes shown with ice on them (Task 43).</summary>
        public int IcedCount { get; private set; }
        /// <summary>Cubes shown holding a key (Task 44).</summary>
        public int KeyCount { get; private set; }
        /// <summary>Cubes shown locked (Task 44).</summary>
        public int LockedCount { get; private set; }
        /// <summary>Empty cells shown with a closed gate (Task 44).</summary>
        public int GateCount { get; private set; }
        /// <summary>Cubes shown: present, claimed and hidden.</summary>
        public int VisibleCount => PresentCount + ClaimedCount + HiddenCount;
        /// <summary>Cells shown with a second cube under their own (Task 46).</summary>
        public int StackedCount { get; private set; }
        /// <summary>Cubes uncovered so far (their top cube collected, Task 46).</summary>
        public int UncoveredCount { get; private set; }

        /// <summary>The color of the cube shown under this cell's cube (Task 46), or -1: none, or already uncovered.</summary>
        public int UnderOf(int cell) => under[cell];

        /// <summary>Two cubes shown in this cell (Task 46): <see cref="ColorOf"/> on top of <see cref="UnderOf"/>.</summary>
        public bool IsStacked(int cell) => under[cell] != Cells.Empty;

        /// <summary>The color of the cube standing on the ground (Task 46): the one under, or the cell's only cube; -1 for none.</summary>
        public int GroundColorOf(int cell) => under[cell] != Cells.Empty ? under[cell] : colors[cell];

        /// <summary>
        /// Palette index of the cell's cube (its real color, even while it is hidden: a view shows
        /// <see cref="IsHidden"/> cubes as a question mark instead), or -1 for a cell the picture leaves empty.
        /// </summary>
        public int ColorOf(int cell) => colors[cell];

        /// <summary>Layers of ice shown on the cell's cube (Task 43); 0 = none.</summary>
        public int IceOf(int cell) => ice[cell];

        /// <summary>Is the cell's cube shown iced?</summary>
        public bool IsIced(int cell) => ice[cell] != 0;

        /// <summary>The key the cell's cube holds (Task 44): its number on the board, or -1.</summary>
        public int KeyOf(int cell) => keys[cell];

        /// <summary>The key of the lock still closed on the cell (Task 44): on a cube or a gate, or -1.</summary>
        public int LockOf(int cell) => locks[cell];

        /// <summary>A cube shown locked (Task 44).</summary>
        public bool IsLocked(int cell) => locks[cell] >= 0 && colors[cell] != Cells.Empty;

        /// <summary>An empty cell shown with its gate closed (Task 44).</summary>
        public bool IsGate(int cell) => locks[cell] >= 0 && colors[cell] == Cells.Empty;

        public CubeState StateOf(int cell) => states[cell];

        /// <summary>A mystery cube whose color must not be shown yet (Task 42).</summary>
        public bool IsHidden(int cell) => states[cell] == CubeState.Hidden;

        public bool IsVisible(int cell) => states[cell] != CubeState.Empty;

        public int Column(int cell) => cell % Width;
        public int Row(int cell) => cell / Width;

        /// <summary>The cell's center, design units (x right, y down; row 0 is the top, farthest from the ramp).</summary>
        public (double x, double y) DesignCenter(int cell) =>
            (field.X + (cell % Width + 0.5) * CellSize, field.Y + (cell / Width + 0.5) * CellSize);

        /// <summary>The whole cell, design units: the cube stands in its middle, a gap's width short of its sides.</summary>
        public RectD CellRect(int cell) =>
            new RectD(field.X + cell % Width * CellSize, field.Y + cell / Width * CellSize, CellSize, CellSize);

        /// <summary>
        /// How much black goes into a cube's color for the bed under it (Task 18 follow-up, docs/VISUALS.md). Seen at the
        /// camera's pitch, each cube's front face hides the gap to the row in front, but nothing hid the gaps between
        /// columns: the cream board showed through as light stripes. A darker bed of the cube's own color under each
        /// cell makes those gaps read as seams between cubes; when the cube is taken its bed goes too, and the cream
        /// board shows, as in cube-hunt.
        /// </summary>
        public const double BedShade = -0.4;

        /// <summary>The color of the bed under a cube of this palette color.</summary>
        public PaletteColor BedColor(int color) => Palette[color].Shade(BedShade);

        /// <summary>The cell under a design point, or -1 outside the field. The inverse of <see cref="DesignCenter"/>.</summary>
        public int CellAt(double designX, double designY)
        {
            double fx = (designX - field.X) / CellSize, fy = (designY - field.Y) / CellSize;
            if (fx < 0 || fy < 0) return -1;
            int x = (int)fx, y = (int)fy;
            return x < Width && y < Height ? y * Width + x : -1;
        }

        /// <summary>
        /// Brings the field in line with the board: cubes of emptied cells go, cubes of claimed cells stay (marked
        /// claimed), mystery cubes the board hides are hidden and revealed ones present (Task 42), and each cube shows the
        /// ice the board has left on it (Task 43), its key and its lock, and each empty cell its gate while closed
        /// (Task 44). Appends every cell whose state, ice, key or lock changed to <paramref name="changed"/> (if given).
        /// Allocation-free.
        /// </summary>
        public int Sync(Board board, List<int> changed = null)
        {
            if (board == null) throw new ArgumentNullException(nameof(board));
            if (board.CellCount != colors.Length) throw new ArgumentException("board and field have different sizes", nameof(board));
            int n = 0;
            for (int i = 0; i < states.Length; i++)
            {
                CubeState s = states[i];
                if (s == CubeState.Empty)
                {
                    // A collected cube never comes back (I-05); an empty cell only shows its gate until it opens.
                    if (SetMarks(i, -1, colors[i] == Cells.Empty ? board.LockOf(i) : -1))
                    {
                        changed?.Add(i);
                        n++;
                    }
                    continue;
                }
                // A stacked cell whose top cube the board has collected (Task 46): the cube under it is the cell's cube now.
                bool uncovered = under[i] != Cells.Empty && board.UnderOf(i) == Cells.Empty;
                if (uncovered) Uncover(i);
                CubeState now = board.Cell(i) == Cells.Empty ? CubeState.Empty
                    : board.IsClaimed(i) ? CubeState.Claimed
                    : board.IsHidden(i) ? CubeState.Hidden
                    : CubeState.Present;
                int layers = now == CubeState.Empty ? 0 : board.IceLayers(i);
                bool marks = SetMarks(i, now == CubeState.Empty ? -1 : board.KeyOf(i), now == CubeState.Empty ? -1 : board.LockOf(i));
                if (now == s && layers == ice[i] && !uncovered)
                {
                    if (marks)
                    {
                        changed?.Add(i);
                        n++;
                    }
                    continue;
                }
                if (layers != ice[i])
                {
                    if (ice[i] == 0) IcedCount++;
                    else if (layers == 0) IcedCount--;
                    ice[i] = (byte)layers;
                }
                Set(i, now);
                changed?.Add(i);
                n++;
            }
            return n;
        }

        /// <summary>A truck claimed this cell's cube: it stays shown.</summary>
        public bool MarkClaimed(int cell)
        {
            if (states[cell] != CubeState.Present) return false;
            Set(cell, CubeState.Claimed);
            return true;
        }

        /// <summary>
        /// This cell's cube was collected: it is no longer shown. On a stacked cell (Task 46) that is the top one: the cube
        /// under it is the cell's cube now, present.
        /// </summary>
        public bool MarkCollected(int cell)
        {
            if (states[cell] == CubeState.Empty) return false;
            if (under[cell] != Cells.Empty)
            {
                Uncover(cell);
                Set(cell, CubeState.Present);
                return true;
            }
            Set(cell, CubeState.Empty);
            if (ice[cell] != 0)
            {
                ice[cell] = 0;
                IcedCount--;
            }
            SetMarks(cell, -1, -1);
            return true;
        }

        /// <summary>Shows this key and lock on the cell (-1: none); true if either changed.</summary>
        bool SetMarks(int cell, int key, int lck)
        {
            bool cube = colors[cell] != Cells.Empty;
            bool changed = false;
            if (keys[cell] != key)
            {
                if (keys[cell] >= 0) KeyCount--;
                if (key >= 0) KeyCount++;
                keys[cell] = (short)key;
                changed = true;
            }
            if (locks[cell] != lck)
            {
                if (locks[cell] >= 0)
                {
                    if (cube) LockedCount--;
                    else GateCount--;
                }
                if (lck >= 0)
                {
                    if (cube) LockedCount++;
                    else GateCount++;
                }
                locks[cell] = (short)lck;
                changed = true;
            }
            return changed;
        }

        /// <summary>The top cube of a stacked cell is gone (Task 46): the one under it takes its place.</summary>
        void Uncover(int cell)
        {
            colors[cell] = under[cell];
            under[cell] = Cells.Empty;
            StackedCount--;
            UncoveredCount++;
        }

        void Set(int cell, CubeState now)
        {
            CubeState was = states[cell];
            if (was == CubeState.Present) PresentCount--;
            else if (was == CubeState.Claimed) ClaimedCount--;
            else if (was == CubeState.Hidden) HiddenCount--;
            if (now == CubeState.Present) PresentCount++;
            else if (now == CubeState.Claimed) ClaimedCount++;
            else if (now == CubeState.Hidden) HiddenCount++;
            states[cell] = now;
        }
    }
}
