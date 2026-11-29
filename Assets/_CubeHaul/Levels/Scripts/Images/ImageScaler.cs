using System;

namespace CubeHaul.Levels.Images
{
    /// <summary>
    /// Shrinks an image to a small grid for a level picture (Task 21, docs/LEVEL_EDITOR.md), the way cube-hunt's
    /// pictureFromFile sizes it: the longer side becomes <c>maxSide</c> cells, the other in proportion, neither below 4.
    /// Each cell is the area average of the source pixels it covers (partial pixels by their covered fraction), colors
    /// weighted by alpha so see-through pixels do not darken the edges. cube-hunt draws the image on a canvas with
    /// "high" smoothing, which browsers implement differently; this is a box filter of the same purpose. Engine-free.
    /// </summary>
    public static class ImageScaler
    {
        public const int MinSide = 4;

        /// <summary>The grid size for an image of this size: the longer side <paramref name="maxSide"/>, neither below 4.</summary>
        public static (int width, int height) GridSize(int sourceWidth, int sourceHeight, int maxSide)
        {
            if (sourceWidth < 1 || sourceHeight < 1) throw new ArgumentException("an image has at least one pixel");
            if (maxSide < MinSide) throw new ArgumentOutOfRangeException(nameof(maxSide), $"at least {MinSide}");
            double scale = (double)maxSide / Math.Max(sourceWidth, sourceHeight);
            int w = Math.Max(MinSide, Generation.JsMath.RoundToInt(sourceWidth * scale));
            int h = Math.Max(MinSide, Generation.JsMath.RoundToInt(sourceHeight * scale));
            return (w, h);
        }

        /// <summary>
        /// The image at <paramref name="width"/> x <paramref name="height"/>. RGBA bytes, row-major; <paramref name="bottomUp"/>:
        /// the source's row 0 is its bottom (Unity's Texture2D), the result's row 0 is always the top.
        /// </summary>
        public static byte[] Resize(byte[] rgba, int sourceWidth, int sourceHeight, int width, int height, bool bottomUp = false)
        {
            if (rgba == null) throw new ArgumentNullException(nameof(rgba));
            if (rgba.Length < sourceWidth * sourceHeight * 4) throw new ArgumentException("rgba must hold the source's pixels", nameof(rgba));
            var result = new byte[width * height * 4];
            double sx = (double)sourceWidth / width, sy = (double)sourceHeight / height;
            for (int y = 0; y < height; y++)
            {
                double y0 = y * sy, y1 = (y + 1) * sy;
                for (int x = 0; x < width; x++)
                {
                    double x0 = x * sx, x1 = (x + 1) * sx;
                    double r = 0, g = 0, b = 0, a = 0, area = 0;
                    for (int py = (int)Math.Floor(y0); py < Math.Min(sourceHeight, (int)Math.Ceiling(y1)); py++)
                    {
                        double wy = Math.Min(y1, py + 1) - Math.Max(y0, py);
                        if (wy <= 0) continue;
                        int row = bottomUp ? sourceHeight - 1 - py : py;
                        for (int px = (int)Math.Floor(x0); px < Math.Min(sourceWidth, (int)Math.Ceiling(x1)); px++)
                        {
                            double wx = Math.Min(x1, px + 1) - Math.Max(x0, px);
                            if (wx <= 0) continue;
                            double w = wx * wy;
                            int i = (row * sourceWidth + px) * 4;
                            double alpha = rgba[i + 3] / 255.0;
                            r += rgba[i] * alpha * w;
                            g += rgba[i + 1] * alpha * w;
                            b += rgba[i + 2] * alpha * w;
                            a += alpha * w;
                            area += w;
                        }
                    }
                    int o = (y * width + x) * 4;
                    if (a > 0)
                    {
                        result[o] = Byte(r / a);
                        result[o + 1] = Byte(g / a);
                        result[o + 2] = Byte(b / a);
                    }
                    result[o + 3] = area > 0 ? Byte(a / area * 255) : (byte)0;
                }
            }
            return result;
        }

        static byte Byte(double v) => (byte)Math.Max(0, Math.Min(255, Math.Round(v, MidpointRounding.AwayFromZero)));
    }
}
