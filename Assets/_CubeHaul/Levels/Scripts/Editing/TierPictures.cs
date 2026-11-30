using System;
using System.Collections.Generic;
using System.Globalization;
using CubeHaul.Domain;

namespace CubeHaul.Levels.Editing
{
    /// <summary>
    /// A level's picture at a difficulty (docs/DIFFICULTY.md): the harder, the busier its background. Very Easy is the
    /// picture as it is. From Easy on, the background (the colour, or the empty space, most of the picture's edge
    /// is made of) becomes a pattern of several colours: two in stripes for Easy, three in diagonal blocks for Medium,
    /// five in a mosaic of 2 x 2 blocks for Hard, seven cell by cell for Extreme (no cell the colour of the background
    /// cell to its left or above). The picture itself (every other cell) stays as it is. Every
    /// background colour is a cube colour of its own, so a busier background is more to sort: the trucks have more
    /// colours to fetch, and the cubes round the picture are no longer all one colour. The new colours are kept well
    /// apart from the picture's and from each other. Deterministic (the mosaic is seeded by the level id). Engine-free.
    /// </summary>
    public static class TierPictures
    {
        /// <summary>The background's colours at each difficulty (Very Easy keeps the picture's one).</summary>
        public static readonly int[] BackgroundColors = { 1, 2, 3, 5, 7 };

        /// <summary>The least distance (RGB) between a new background colour and any other colour of the picture.</summary>
        public const double MinDistance = 60;

        /// <summary>The picture at difficulty <paramref name="tier"/> (0 Very Easy … 4 Extreme).</summary>
        public static PictureDefinition ForTier(PictureDefinition picture, int tier, string levelId)
        {
            if (picture == null) throw new ArgumentNullException(nameof(picture));
            if (tier <= 0) return picture.DeepCopy();
            tier = Math.Min(tier, BackgroundColors.Length - 1);
            int w = picture.Width, h = picture.Height;
            int backdrop = Backdrop(picture);
            int n = BackgroundColors[tier];

            // The colours of the background: its own first (when it has one), then new ones.
            var palette = new List<string>(picture.Palette);
            var background = new int[n];
            int start = 0;
            if (backdrop != Cells.Empty)
            {
                background[0] = backdrop;
                start = 1;
            }
            List<string> extra = NewColors(picture.Palette, backdrop == Cells.Empty ? null : picture.Palette[backdrop], n - start);
            for (int k = start; k < n; k++)
            {
                background[k] = palette.Count;
                palette.Add(extra[k - start]);
            }

            var cells = (int[])picture.Cells.Clone();
            uint seed = Hash(levelId ?? "");
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    int i = y * w + x;
                    if (cells[i] != backdrop) continue;
                    int pick = Pattern(tier, x, y, n, seed);
                    if (tier >= 4)
                    {
                        // Cell by cell: never the colour of the background cell to the left or above.
                        int left = x > 0 && picture.Cells[i - 1] == backdrop ? Array.IndexOf(background, cells[i - 1]) : -1;
                        int up = y > 0 && picture.Cells[i - w] == backdrop ? Array.IndexOf(background, cells[i - w]) : -1;
                        while (pick == left || pick == up) pick = (pick + 1) % n;
                    }
                    cells[i] = background[pick];
                }
            return Compact(new PictureDefinition(w, h, cells, palette.ToArray()));
        }

        /// <summary>
        /// The background: the value (a colour, or empty) most of the picture's edge cells have. A picture with no
        /// edge (1 cell) has none (-2).
        /// </summary>
        public static int Backdrop(PictureDefinition p)
        {
            var count = new Dictionary<int, int>();
            void Add(int c) => count[c] = count.TryGetValue(c, out int k) ? k + 1 : 1;
            for (int x = 0; x < p.Width; x++)
            {
                Add(p.Cells[x]);
                if (p.Height > 1) Add(p.Cells[(p.Height - 1) * p.Width + x]);
            }
            for (int y = 1; y < p.Height - 1; y++)
            {
                Add(p.Cells[y * p.Width]);
                if (p.Width > 1) Add(p.Cells[y * p.Width + p.Width - 1]);
            }
            int best = -2, most = 0;
            foreach (KeyValuePair<int, int> kv in count)
                if (kv.Value > most || kv.Value == most && kv.Key < best)
                {
                    best = kv.Key;
                    most = kv.Value;
                }
            return best;
        }

        /// <summary>Which background colour a cell takes: stripes (Easy), diagonal blocks (Medium), a mosaic of 2 x 2 blocks (Hard), of cells (Extreme).</summary>
        static int Pattern(int tier, int x, int y, int n, uint seed)
        {
            switch (tier)
            {
                case 1: return ((x + y) / 2) % n;
                case 2: return (x / 2 + y / 2) % n;
                case 3:
                    // 2 x 2 blocks, each a colour picked by a hash of its place (never the same as the block to its left).
                    int bx = x / 2, by = y / 2;
                    int pick = (int)(Mix(seed ^ (uint)(bx * 73856093) ^ (uint)(by * 19349663)) % (uint)n);
                    int left = bx > 0 ? (int)(Mix(seed ^ (uint)((bx - 1) * 73856093) ^ (uint)(by * 19349663)) % (uint)n) : -1;
                    return pick == left ? (pick + 1) % n : pick;
                default:
                    return (int)(Mix(seed ^ 0x9e3779b9u ^ (uint)(x * 73856093) ^ (uint)(y * 19349663)) % (uint)n);
            }
        }

        /// <summary>
        /// <paramref name="count"/> colours far from every colour of <paramref name="palette"/> and from each other:
        /// shades and turns of the background's own colour when it has one, else soft colours for an empty backdrop.
        /// </summary>
        public static List<string> NewColors(IReadOnlyList<string> palette, string backdrop, int count)
        {
            var taken = new List<(double r, double g, double b)>();
            foreach (string hex in palette) taken.Add(Rgb(hex));
            var candidates = new List<(double r, double g, double b)>();
            if (backdrop != null)
            {
                (double r, double g, double b) c = Rgb(backdrop);
                (double hue, double sat, double light) = ToHsl(c);
                foreach (double turn in new[] { 0.0, 40, -40, 80, -80, 120, -120, 160 })
                    foreach (double dl in new[] { 0.0, 0.14, -0.14, 0.26, -0.26 })
                    {
                        if (turn == 0 && dl == 0) continue;
                        candidates.Add(FromHsl(hue + turn, Math.Max(sat, 0.35), Clamp(light + dl, 0.12, 0.88)));
                    }
            }
            foreach (string hex in new[] { "#cfe3f2", "#f2d7e3", "#d9f0d4", "#f3e6c4", "#e0d6f5", "#c4ece8", "#f5cfc4", "#e8e8e8", "#b9c8f0", "#f0c4e0" })
                candidates.Add(Rgb(hex));
            var chosen = new List<string>();
            foreach (double minimum in new[] { MinDistance, 45.0, 30.0, 18.0 })
            {
                foreach ((double r, double g, double b) c in candidates)
                {
                    if (chosen.Count >= count) break;
                    bool far = true;
                    foreach ((double r, double g, double b) t in taken)
                        if (Distance(c, t) < minimum)
                        {
                            far = false;
                            break;
                        }
                    if (!far) continue;
                    taken.Add(c);
                    chosen.Add(Hex(c));
                }
                if (chosen.Count >= count) break;
            }
            if (chosen.Count < count) throw new InvalidOperationException($"no {count} colours far enough from the picture's");
            return chosen;
        }

        /// <summary>The picture without palette colours no cell uses (renumbered in order).</summary>
        static PictureDefinition Compact(PictureDefinition p)
        {
            var used = new bool[p.Palette.Length];
            foreach (int c in p.Cells)
                if (c >= 0) used[c] = true;
            var map = new int[p.Palette.Length];
            var palette = new List<string>();
            for (int k = 0; k < used.Length; k++)
            {
                map[k] = used[k] ? palette.Count : -1;
                if (used[k]) palette.Add(p.Palette[k]);
            }
            var cells = (int[])p.Cells.Clone();
            for (int i = 0; i < cells.Length; i++)
                if (cells[i] >= 0) cells[i] = map[cells[i]];
            return new PictureDefinition(p.Width, p.Height, cells, palette.ToArray());
        }

        // ---- Colour helpers ----

        static (double r, double g, double b) Rgb(string hex)
        {
            int v = int.Parse(hex.Substring(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
            return ((v >> 16) & 255, (v >> 8) & 255, v & 255);
        }

        static string Hex((double r, double g, double b) c) =>
            "#" + B(c.r).ToString("x2", CultureInfo.InvariantCulture) + B(c.g).ToString("x2", CultureInfo.InvariantCulture) + B(c.b).ToString("x2", CultureInfo.InvariantCulture);

        static int B(double v) => (int)Math.Max(0, Math.Min(255, Math.Round(v, MidpointRounding.AwayFromZero)));

        public static double Distance((double r, double g, double b) a, (double r, double g, double b) b) =>
            Math.Sqrt((a.r - b.r) * (a.r - b.r) + (a.g - b.g) * (a.g - b.g) + (a.b - b.b) * (a.b - b.b));

        static double Clamp(double v, double lo, double hi) => Math.Max(lo, Math.Min(hi, v));

        static (double h, double s, double l) ToHsl((double r, double g, double b) c)
        {
            double r = c.r / 255, g = c.g / 255, b = c.b / 255;
            double max = Math.Max(r, Math.Max(g, b)), min = Math.Min(r, Math.Min(g, b));
            double l = (max + min) / 2, h = 0, s = 0;
            if (max > min)
            {
                double d = max - min;
                s = l > 0.5 ? d / (2 - max - min) : d / (max + min);
                if (max == r) h = (g - b) / d + (g < b ? 6 : 0);
                else if (max == g) h = (b - r) / d + 2;
                else h = (r - g) / d + 4;
                h *= 60;
            }
            return (h, s, l);
        }

        static (double r, double g, double b) FromHsl(double h, double s, double l)
        {
            h = ((h % 360) + 360) % 360 / 360;
            double q = l < 0.5 ? l * (1 + s) : l + s - l * s, p = 2 * l - q;
            double T(double t)
            {
                if (t < 0) t += 1;
                if (t > 1) t -= 1;
                if (t < 1.0 / 6) return p + (q - p) * 6 * t;
                if (t < 0.5) return q;
                if (t < 2.0 / 3) return p + (q - p) * (2.0 / 3 - t) * 6;
                return p;
            }
            return (T(h + 1.0 / 3) * 255, T(h) * 255, T(h - 1.0 / 3) * 255);
        }

        static uint Hash(string s)
        {
            uint h = 2166136261;
            foreach (char c in s)
            {
                h ^= c;
                h *= 16777619;
            }
            return h;
        }

        static uint Mix(uint x)
        {
            x ^= x >> 16;
            x *= 0x7feb352d;
            x ^= x >> 15;
            x *= 0x846ca68b;
            x ^= x >> 16;
            return x;
        }
    }
}
