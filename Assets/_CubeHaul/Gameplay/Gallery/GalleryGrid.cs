using System;

namespace CubeHaul.Gameplay.Gallery
{
    /// <summary>
    /// Which cards of a long scrolling grid are on screen, so only those exist (Task 57, docs/GALLERY.md): the gallery
    /// makes <see cref="PoolSize"/> cards and shows card i in slot i modulo that number, whatever the list's length.
    /// Engine-free; lengths are the canvas's units, offsets count down from the list's top.
    /// </summary>
    public readonly struct GalleryGrid
    {
        /// <summary>Rows kept ready above and below the screen.</summary>
        public const int SpareRows = 1;

        public GalleryGrid(int count, int columns, double rowHeight, double lead = 0)
        {
            if (columns < 1) throw new ArgumentOutOfRangeException(nameof(columns));
            if (!(rowHeight > 0)) throw new ArgumentOutOfRangeException(nameof(rowHeight));
            Count = Math.Max(0, count);
            Columns = columns;
            RowHeight = rowHeight;
            Lead = lead;
        }

        public int Count { get; }
        public int Columns { get; }
        public double RowHeight { get; }
        /// <summary>The space above the first row.</summary>
        public double Lead { get; }
        public int Rows => (Count + Columns - 1) / Columns;
        public double Height => Lead + Rows * RowHeight;

        /// <summary>As many columns as fit, within the bounds.</summary>
        public static int ColumnsFor(double width, double cardWidth, int min, int max) =>
            Math.Max(min, Math.Min(max, cardWidth > 0 ? (int)Math.Floor(width / cardWidth) : min));

        /// <summary>The cards needed for a view this tall, however long the list.</summary>
        public int PoolSize(double viewHeight) => Math.Min(Count, Columns * ((int)Math.Ceiling(Math.Max(0, viewHeight) / RowHeight) + 1 + 2 * SpareRows));

        /// <summary>The cards to show when scrolled down by <paramref name="offset"/>: from first up to, not including, end.</summary>
        public void Window(double offset, double viewHeight, out int first, out int end)
        {
            double top = Math.Max(0, Math.Min(offset, Height - viewHeight)) - Lead;
            int firstRow = Math.Max(0, (int)Math.Floor(top / RowHeight) - SpareRows);
            int endRow = Math.Min(Rows, (int)Math.Ceiling((top + Math.Max(0, viewHeight)) / RowHeight) + SpareRows);
            first = Math.Min(Count, firstRow * Columns);
            end = Math.Max(first, Math.Min(Count, endRow * Columns));
        }
    }
}
