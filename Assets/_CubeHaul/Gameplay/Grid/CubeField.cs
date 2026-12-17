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
    /// layers of ice (<see cref="IceOf"/>, Task 43). Nothing here (and nothing in the view) uses
    /// physics to decide anything.
    /// </summary>
    public sealed class CubeField
    {
        readonly int[] colors;
        readonly CubeState[] states;
        readonly byte[] ice;
        readonly RectD field;

        public CubeField(PictureDefinition picture)
        {
            if (picture == null) throw new ArgumentNullException(nameof(picture));
            if (picture.Width < 1 || picture.Height < 1 || picture.Cells == null || picture.Cells.Length != picture.Width * picture.Height)
                throw new ArgumentException("picture cells must be width x height", nameof(picture));
            Width = picture.Width;
            Height = picture.Height;
            colors = (int[])picture.Cells.Clone();
            states = new CubeState[colors.Length];
            ice = new byte[colors.Length];
            Palette = new PaletteColor[picture.Palette.Length];
            for (int c = 0; c < Palette.Length; c++) Palette[c] = PaletteColor.Parse(picture.Palette[c]);
            for (int i = 0; i < colors.Length; i++)
            {
                if (colors[i] == Cells.Empty) continue;
                if (colors[i] < 0 || colors[i] >= Palette.Length) throw new ArgumentException($"cell {i} has color {colors[i]} outside the palette", nameof(picture));
                states[i] = CubeState.Present;
                PresentCount++;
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
        /// <summary>Cubes shown: present, claimed and hidden.</summary>
        public int VisibleCount => PresentCount + ClaimedCount + HiddenCount;

        /// <summary>
        /// Palette index of the cell's cube (its real color, even while it is hidden: a view shows
        /// <see cref="IsHidden"/> cubes as a question mark instead), or -1 for a cell the picture leaves empty.
        /// </summary>
        public int ColorOf(int cell) => colors[cell];

        /// <summary>Layers of ice shown on the cell's cube (Task 43); 0 = none.</summary>
        public int IceOf(int cell) => ice[cell];

        /// <summary>Is the cell's cube shown iced?</summary>
        public bool IsIced(int cell) => ice[cell] != 0;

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
        /// ice the board has left on it (Task 43). Appends every cell whose state or ice changed to
        /// <paramref name="changed"/> (if given). Allocation-free.
        /// </summary>
        public int Sync(Board board, List<int> changed = null)
        {
            if (board == null) throw new ArgumentNullException(nameof(board));
            if (board.CellCount != colors.Length) throw new ArgumentException("board and field have different sizes", nameof(board));
            int n = 0;
            for (int i = 0; i < states.Length; i++)
            {
                CubeState s = states[i];
                if (s == CubeState.Empty) continue; // a collected cube never comes back (I-05)
                CubeState now = board.Cell(i) == Cells.Empty ? CubeState.Empty
                    : board.IsClaimed(i) ? CubeState.Claimed
                    : board.IsHidden(i) ? CubeState.Hidden
                    : CubeState.Present;
                int layers = now == CubeState.Empty ? 0 : board.IceLayers(i);
                if (now == s && layers == ice[i]) continue;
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

        /// <summary>This cell's cube was collected: it is no longer shown.</summary>
        public bool MarkCollected(int cell)
        {
            if (states[cell] == CubeState.Empty) return false;
            Set(cell, CubeState.Empty);
            if (ice[cell] != 0)
            {
                ice[cell] = 0;
                IcedCount--;
            }
            return true;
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
