using System;
using System.Globalization;
using CubeHaul.Domain;

namespace CubeHaul.Levels.Editing
{
    /// <summary>
    /// What new pictures are checked for (Task 60, docs/CONTENT_PACK_100.md): two colours too close to tell the cubes
    /// apart, and a picture that looks like one the game has. Engine-free.
    /// </summary>
    public static class PictureAudit
    {
        /// <summary>The least distance (RGB) between two colours of a new picture.</summary>
        public const double MinColorDistance = 40;

        /// <summary>Two pictures nearer than this (mean RGB distance of their thumbnails) look alike.</summary>
        public const double MinPictureDistance = 50;

        const int Side = 12;

        /// <summary>The distance of the picture's two closest palette colours; infinite with fewer than two.</summary>
        public static double NearestColors(PictureDefinition picture)
        {
            double best = double.PositiveInfinity;
            for (int a = 0; a < picture.Palette.Length; a++)
                for (int b = a + 1; b < picture.Palette.Length; b++)
                    best = Math.Min(best, TierPictures.Distance(Rgb(picture.Palette[a]), Rgb(picture.Palette[b])));
            return best;
        }

        /// <summary>The picture stretched onto 12 x 12 points of its colours, its empty cells white.</summary>
        public static (double r, double g, double b)[] Thumbnail(PictureDefinition picture)
        {
            var colors = new (double r, double g, double b)[picture.Palette.Length];
            for (int i = 0; i < colors.Length; i++) colors[i] = Rgb(picture.Palette[i]);
            var thumb = new (double r, double g, double b)[Side * Side];
            for (int y = 0; y < Side; y++)
                for (int x = 0; x < Side; x++)
                {
                    // The mean of the cells the point covers: at least one.
                    int x0 = x * picture.Width / Side, x1 = Math.Max(x0 + 1, (x + 1) * picture.Width / Side);
                    int y0 = y * picture.Height / Side, y1 = Math.Max(y0 + 1, (y + 1) * picture.Height / Side);
                    double r = 0, g = 0, b = 0;
                    for (int cy = y0; cy < y1; cy++)
                        for (int cx = x0; cx < x1; cx++)
                        {
                            int c = picture.CellAt(cx, cy);
                            (double r, double g, double b) rgb = c == Cells.Empty ? (255, 255, 255) : colors[c];
                            r += rgb.r;
                            g += rgb.g;
                            b += rgb.b;
                        }
                    int n = (x1 - x0) * (y1 - y0);
                    thumb[y * Side + x] = (r / n, g / n, b / n);
                }
            return thumb;
        }

        /// <summary>How different two thumbnails look: the mean RGB distance of their points, 0 for the same.</summary>
        public static double Distance((double r, double g, double b)[] one, (double r, double g, double b)[] other)
        {
            double sum = 0;
            for (int i = 0; i < one.Length; i++) sum += TierPictures.Distance(one[i], other[i]);
            return sum / one.Length;
        }

        static (double r, double g, double b) Rgb(string hex)
        {
            int v = int.Parse(hex.Substring(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
            return ((v >> 16) & 255, (v >> 8) & 255, v & 255);
        }
    }
}
