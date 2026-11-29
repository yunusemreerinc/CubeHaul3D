using System;
using System.Collections.Generic;
using System.Globalization;
using CubeHaul.Domain;
using CubeHaul.Levels.Generation;

namespace CubeHaul.Levels.Images
{
    /// <summary>
    /// cube-hunt's image quantizer (levels/image.ts quantize), ported exactly (Task 21, docs/LEVEL_EDITOR.md): RGBA
    /// pixels to a picture of at most <c>k</c> colors with k-means. Pixels with alpha below 128 (by default) become
    /// empty cells. The start is deterministic: the first opaque pixel, then again and again the pixel farthest from
    /// every chosen center, until <c>k</c> centers or until every pixel is near one (squared distance below 200);
    /// then 12 rounds of k-means. Unused clusters are dropped and the rest numbered in order. Engine-free; the golden
    /// fixture quantize.json pins it to the TypeScript output.
    /// </summary>
    public static class ImageQuantizer
    {
        /// <summary>cube-hunt's alpha cut: pixels below it are see-through.</summary>
        public const int DefaultAlphaThreshold = 128;

        /// <param name="rgba">Row-major RGBA bytes, row 0 at the top (as a canvas reads them).</param>
        public static PictureDefinition Quantize(byte[] rgba, int width, int height, int k, int alphaThreshold = DefaultAlphaThreshold)
        {
            if (rgba == null) throw new ArgumentNullException(nameof(rgba));
            if (width < 1 || height < 1 || rgba.Length < width * height * 4) throw new ArgumentException("rgba must hold width x height pixels", nameof(rgba));
            if (k < 1) throw new ArgumentOutOfRangeException(nameof(k), "at least one color");
            var px = new List<double[]>();
            var idx = new List<int>();
            for (int i = 0; i < width * height; i++)
            {
                if (rgba[i * 4 + 3] < alphaThreshold) continue;
                px.Add(new double[] { rgba[i * 4], rgba[i * 4 + 1], rgba[i * 4 + 2] });
                idx.Add(i);
            }
            var cells = new int[width * height];
            for (int i = 0; i < cells.Length; i++) cells[i] = Cells.Empty;
            if (px.Count == 0) return new PictureDefinition(width, height, cells, new string[0]);

            var centers = new List<double[]> { (double[])px[0].Clone() };
            while (centers.Count < k)
            {
                int far = -1;
                double farD = 0;
                for (int i = 0; i < px.Count; i++)
                {
                    double d = double.PositiveInfinity;
                    foreach (double[] c in centers) d = Math.Min(d, Dist(px[i], c));
                    if (d > farD)
                    {
                        farD = d;
                        far = i;
                    }
                }
                if (far < 0 || farD < 200) break; // the remaining pixels are near-duplicates
                centers.Add((double[])px[far].Clone());
            }

            var assign = new int[px.Count];
            for (int iter = 0; iter < 12; iter++)
            {
                for (int i = 0; i < px.Count; i++)
                {
                    int best = 0;
                    double bestD = double.PositiveInfinity;
                    for (int j = 0; j < centers.Count; j++)
                    {
                        double d = Dist(px[i], centers[j]);
                        if (d < bestD)
                        {
                            bestD = d;
                            best = j;
                        }
                    }
                    assign[i] = best;
                }
                var sum = new double[centers.Count, 4];
                for (int i = 0; i < px.Count; i++)
                {
                    int a = assign[i];
                    sum[a, 0] += px[i][0];
                    sum[a, 1] += px[i][1];
                    sum[a, 2] += px[i][2];
                    sum[a, 3]++;
                }
                for (int j = 0; j < centers.Count; j++)
                    if (sum[j, 3] != 0) centers[j] = new[] { sum[j, 0] / sum[j, 3], sum[j, 1] / sum[j, 3], sum[j, 2] / sum[j, 3] };
            }

            // Drop empty clusters and renumber.
            var used = new SortedSet<int>(assign);
            var remap = new Dictionary<int, int>();
            var palette = new List<string>();
            foreach (int c in used)
            {
                remap[c] = palette.Count;
                palette.Add("#" + Hex(centers[c][0]) + Hex(centers[c][1]) + Hex(centers[c][2]));
            }
            for (int i = 0; i < px.Count; i++) cells[idx[i]] = remap[assign[i]];
            return new PictureDefinition(width, height, cells, palette.ToArray());
        }

        static double Dist(double[] a, double[] b)
        {
            double r = a[0] - b[0], g = a[1] - b[1], bl = a[2] - b[2];
            return r * r + g * g + bl * bl;
        }

        // Math.round(n).toString(16).padStart(2, "0")
        static string Hex(double n) => JsMath.RoundToInt(n).ToString("x", CultureInfo.InvariantCulture).PadLeft(2, '0');
    }
}
