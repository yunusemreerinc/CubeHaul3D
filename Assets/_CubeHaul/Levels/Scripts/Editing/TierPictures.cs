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
    ///
    /// A picture whose object has cells of the background's colour inside it (a letter on its tile, a window, a belly) can
    /// ask for a pattern on the outside only (<see cref="Background"/>, <c>difficulties.json</c>'s "outside"): those cells
    /// then stay as they are, so the pattern does not break the object up.
    /// </summary>
    public static class TierPictures
    {
        /// <summary>The background's colours at each difficulty (Very Easy keeps the picture's one).</summary>
        public static readonly int[] BackgroundColors = { 1, 2, 3, 5, 7 };

        /// <summary>The least distance (RGB) between a new background colour and any other colour of the picture.</summary>
        public const double MinDistance = 60;

        /// <summary>
        /// The least difference to the eye (<see cref="Difference"/>) between a new background colour and any other colour of
        /// the picture: closer ones look the same on a small screen, whatever their RGB distance (two bright greens).
        /// </summary>
        public const double MinDifference = 7;

        /// <summary>The picture at difficulty <paramref name="tier"/> (0 Very Easy … 4 Extreme).</summary>
        /// <param name="outsideOnly">The pattern is on the outside only (<see cref="Background"/>).</param>
        public static PictureDefinition ForTier(PictureDefinition picture, int tier, string levelId, bool outsideOnly = false)
        {
            if (picture == null) throw new ArgumentNullException(nameof(picture));
            if (tier <= 0) return picture.DeepCopy();
            tier = Math.Min(tier, BackgroundColors.Length - 1);
            int w = picture.Width, h = picture.Height;
            int backdrop = Backdrop(picture);
            bool[] background = Background(picture, outsideOnly);
            int n = BackgroundColors[tier];

            // The colours of the background: its own first (when it has one), then new ones.
            var palette = new List<string>(picture.Palette);
            var pattern = new int[n];
            int start = 0;
            if (backdrop != Cells.Empty)
            {
                pattern[0] = backdrop;
                start = 1;
            }
            List<string> extra = NewColors(picture.Palette, backdrop == Cells.Empty ? null : picture.Palette[backdrop], n - start);
            for (int k = start; k < n; k++)
            {
                pattern[k] = palette.Count;
                palette.Add(extra[k - start]);
            }

            var cells = (int[])picture.Cells.Clone();
            uint seed = Hash(levelId ?? "");
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    int i = y * w + x;
                    if (!background[i]) continue;
                    int pick = Pattern(tier, x, y, n, seed);
                    if (tier >= 4)
                    {
                        // Cell by cell: never the colour of the background cell to the left or above.
                        int left = x > 0 && background[i - 1] ? Array.IndexOf(pattern, cells[i - 1]) : -1;
                        int up = y > 0 && background[i - w] ? Array.IndexOf(pattern, cells[i - w]) : -1;
                        while (pick == left || pick == up) pick = (pick + 1) % n;
                    }
                    cells[i] = pattern[pick];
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

        /// <summary>
        /// The cells of the background, which a harder difficulty makes busier: every cell of the <see cref="Backdrop"/>'s
        /// value, or with <paramref name="outsideOnly"/> only those joined to the picture's edge through others like them
        /// (left, right, above, below), not the ones the object closes in.
        /// </summary>
        public static bool[] Background(PictureDefinition p, bool outsideOnly = false)
        {
            int w = p.Width, h = p.Height, backdrop = Backdrop(p);
            var background = new bool[p.Cells.Length];
            var found = new Stack<int>();
            void Add(int i)
            {
                if (background[i] || p.Cells[i] != backdrop) return;
                background[i] = true;
                found.Push(i);
            }
            for (int i = 0; i < background.Length; i++)
                if (!outsideOnly || i % w == 0 || i % w == w - 1 || i / w == 0 || i / w == h - 1) Add(i);
            while (outsideOnly && found.Count > 0)
            {
                int i = found.Pop();
                if (i % w > 0) Add(i - 1);
                if (i % w < w - 1) Add(i + 1);
                if (i / w > 0) Add(i - w);
                if (i / w < h - 1) Add(i + w);
            }
            return background;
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
        /// shades and turns of the background's own colour when it has one, else soft colours for an empty backdrop. Far in
        /// RGB and to the eye (<see cref="MinDifference"/>); a crowded palette gets more turns to choose from.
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
            void Choose(double minimum, double difference)
            {
                foreach ((double r, double g, double b) c in candidates)
                {
                    if (chosen.Count >= count) break;
                    bool far = true;
                    (double r, double g, double b) seen = Rgb(Hex(c));
                    foreach ((double r, double g, double b) t in taken)
                        if (Distance(c, t) < minimum || Difference(seen, Rgb(Hex(t))) < difference)
                        {
                            far = false;
                            break;
                        }
                    if (!far) continue;
                    taken.Add(c);
                    chosen.Add(Hex(c));
                }
            }
            foreach (double minimum in new[] { MinDistance, 45.0, 30.0, 18.0 }) Choose(minimum, MinDifference);
            if (chosen.Count < count)
            {
                // Every other turn and shade, all round.
                for (int turn = 0; turn < 360; turn += 20)
                    foreach (double light in new[] { 0.5, 0.35, 0.65, 0.2, 0.8, 0.9 })
                        candidates.Add(FromHsl(turn, 0.6, light));
                Choose(30, MinDifference);
                Choose(18, 5);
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

        /// <summary>How different two colours look (CIEDE2000): under 5 they are hard to tell apart, under 2 the same.</summary>
        public static double Difference((double r, double g, double b) one, (double r, double g, double b) other)
        {
            (double L1, double a1, double b1) = ToLab(one);
            (double L2, double a2, double b2) = ToLab(other);
            double Pow7(double v) => Math.Pow(v, 7);
            double Cos(double degrees) => Math.Cos(degrees * Math.PI / 180);
            double mean = (Math.Sqrt(a1 * a1 + b1 * b1) + Math.Sqrt(a2 * a2 + b2 * b2)) / 2;
            double grey = 1.5 - 0.5 * Math.Sqrt(Pow7(mean) / (Pow7(mean) + Pow7(25)));
            a1 *= grey;
            a2 *= grey;
            double c1 = Math.Sqrt(a1 * a1 + b1 * b1), c2 = Math.Sqrt(a2 * a2 + b2 * b2);
            double h1 = (Math.Atan2(b1, a1) * 180 / Math.PI + 360) % 360, h2 = (Math.Atan2(b2, a2) * 180 / Math.PI + 360) % 360;
            double dh = h2 - h1, hue = h1 + h2;
            if (c1 * c2 == 0) dh = 0;
            else if (Math.Abs(dh) <= 180) hue /= 2;
            else
            {
                dh += dh > 0 ? -360 : 360;
                hue = (hue < 360 ? hue + 360 : hue - 360) / 2;
            }
            double dH = 2 * Math.Sqrt(c1 * c2) * Math.Sin(dh / 2 * Math.PI / 180), L = (L1 + L2) / 2 - 50, C = (c1 + c2) / 2;
            double t = 1 - 0.17 * Cos(hue - 30) + 0.24 * Cos(2 * hue) + 0.32 * Cos(3 * hue + 6) - 0.20 * Cos(4 * hue - 63);
            double l = (L2 - L1) / (1 + 0.015 * L * L / Math.Sqrt(20 + L * L));
            double c = (c2 - c1) / (1 + 0.045 * C), h = dH / (1 + 0.015 * C * t);
            double turn = 60 * Math.Exp(-((hue - 275) / 25) * ((hue - 275) / 25));
            double rotation = -Math.Sin(turn * Math.PI / 180) * 2 * Math.Sqrt(Pow7(C) / (Pow7(C) + Pow7(25)));
            return Math.Sqrt(Math.Max(0, l * l + c * c + h * h + rotation * c * h));
        }

        /// <summary><see cref="Difference((double, double, double), (double, double, double))"/> of two "#rrggbb" colours.</summary>
        public static double Difference(string one, string other) => Difference(Rgb(one), Rgb(other));

        /// <summary>CIE L*a*b* (D65) of an sRGB colour.</summary>
        static (double L, double a, double b) ToLab((double r, double g, double b) c)
        {
            double Linear(double v) => v / 255 <= 0.04045 ? v / 255 / 12.92 : Math.Pow((v / 255 + 0.055) / 1.055, 2.4);
            double F(double t) => t > 216.0 / 24389 ? Math.Pow(t, 1.0 / 3) : (24389.0 / 27 * t + 16) / 116;
            double r = Linear(c.r), g = Linear(c.g), b = Linear(c.b);
            double x = F((0.4124564 * r + 0.3575761 * g + 0.1804375 * b) / 0.95047), y = F(0.2126729 * r + 0.7151522 * g + 0.0721750 * b);
            double z = F((0.0193339 * r + 0.1191920 * g + 0.9503041 * b) / 1.08883);
            return (116 * y - 16, 500 * (x - y), 200 * (y - z));
        }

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
