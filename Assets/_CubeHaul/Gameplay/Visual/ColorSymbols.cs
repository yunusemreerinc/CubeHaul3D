using System;
using System.Collections.Generic;
using CubeHaul.Gameplay.Grid;

namespace CubeHaul.Gameplay.Visual
{
    /// <summary>The shapes that tell colors apart without color (Task 23).</summary>
    public enum SymbolShape
    {
        Circle,
        Square,
        Triangle,
        Diamond,
        Star,
        Plus,
        Cross,
        Heart,
        Hexagon,
        Ring,
        TriangleDown,
        Bars,
    }

    /// <summary>
    /// Color symbols (Task 23, docs/FEEDBACK.md): with the setting on, every cube on the board and every crate in the
    /// tray and the slots carries a symbol for its palette color, so colors that look alike to the player (red and
    /// green, say) are told apart by shape. Palette color k gets shape k (twelve shapes, the most different first); a
    /// thirteenth color and on gets the shape again with one, then two, dots under it. The ink is dark on light colors
    /// and white on dark ones. Shapes are flat triangles in a unit square (x, y in -0.5..0.5, y up, counter-clockwise),
    /// drawn the same way as a mesh on the cubes and as a UI graphic on the crates. Engine-free.
    /// </summary>
    public static class ColorSymbols
    {
        public const int ShapeCount = 12;

        public static SymbolShape ShapeOf(int color) => (SymbolShape)(Math.Max(0, color) % ShapeCount);

        /// <summary>The dots under the shape: 0 for the first twelve colors, 1 for the next twelve, …</summary>
        public static int DotsOf(int color) => Math.Max(0, color) / ShapeCount;

        /// <summary>Dark ink on a light color, white on a dark one.</summary>
        public static bool DarkInk(PaletteColor color) => color.Luminance > 0.55;

        public static readonly PaletteColor Dark = PaletteColor.Parse("#2b2340");
        public static readonly PaletteColor Light = PaletteColor.Parse("#ffffff");

        public static PaletteColor InkFor(PaletteColor color) => DarkInk(color) ? Dark : Light;

        /// <summary>The symbol of palette color <paramref name="color"/>: x, y per vertex, three vertices per triangle.</summary>
        public static float[] Triangles(int color)
        {
            var t = new List<float>();
            int dots = DotsOf(color);
            if (dots == 0) Shape(t, ShapeOf(color), 0, 0, 1);
            else
            {
                // The shape a little smaller and higher, the dots under it.
                Shape(t, ShapeOf(color), 0, 0.1f, 0.78f);
                for (int d = 0; d < dots; d++)
                {
                    float x = (d - (dots - 1) / 2f) * 0.22f;
                    Disc(t, x, -0.4f, 0.08f, 12);
                }
            }
            return t.ToArray();
        }

        /// <summary>
        /// The mystery cube's mark (Task 42, docs/MECHANICS.md): a question mark in the symbols' space (the unit square,
        /// y up), x, y per vertex, three vertices per triangle. It is drawn on every hidden cube whether color symbols are
        /// on or not: it stands for "color unknown", not for a color.
        /// </summary>
        public static float[] QuestionMark()
        {
            var t = new List<float>();
            // The hook: a band from the left, over the top and round to the lower right…
            ArcBand(t, 0, 0.17f, 0.27f, 0.15f, Math.PI * 1.05, -Math.PI * 0.3, 14);
            // …the neck down to the stem, the stem, and the dot.
            Bar(t, 0.062f, -0.02f, 0.072f, 0.06f, Math.Atan2(-0.04, -0.123));
            Rect(t, 0, -0.12f, 0.06f, 0.09f);
            Disc(t, 0, -0.33f, 0.07f, 12);
            return t.ToArray();
        }

        /// <summary>The shape alone, filling the unit square.</summary>
        public static float[] Triangles(SymbolShape shape)
        {
            var t = new List<float>();
            Shape(t, shape, 0, 0, 1);
            return t.ToArray();
        }

        static void Shape(List<float> t, SymbolShape shape, float cx, float cy, float size)
        {
            float r = 0.45f * size;
            switch (shape)
            {
                case SymbolShape.Circle:
                    Disc(t, cx, cy, r, 24);
                    break;
                case SymbolShape.Square:
                    Rect(t, cx, cy, 0.74f * r, 0.74f * r);
                    break;
                case SymbolShape.Triangle:
                    Polygon(t, cx, cy, new[] { (0f, 0.95f), (-0.95f, -0.7f), (0.95f, -0.7f) }, r);
                    break;
                case SymbolShape.TriangleDown:
                    Polygon(t, cx, cy, new[] { (0f, -0.95f), (0.95f, 0.7f), (-0.95f, 0.7f) }, r);
                    break;
                case SymbolShape.Diamond:
                    Polygon(t, cx, cy, new[] { (0f, 1f), (-0.78f, 0f), (0f, -1f), (0.78f, 0f) }, r);
                    break;
                case SymbolShape.Hexagon:
                    Regular(t, cx, cy, r, 6, 0);
                    break;
                case SymbolShape.Star:
                {
                    var pts = new (float, float)[10];
                    for (int k = 0; k < 10; k++)
                    {
                        double a = Math.PI / 2 + k * Math.PI / 5;
                        float rr = k % 2 == 0 ? 1f : 0.42f;
                        pts[k] = ((float)(Math.Cos(a) * rr), (float)(Math.Sin(a) * rr));
                    }
                    Fan(t, cx, cy, pts, r);
                    break;
                }
                case SymbolShape.Plus:
                    Rect(t, cx, cy, 0.95f * r, 0.3f * r);
                    Rect(t, cx, cy, 0.3f * r, 0.95f * r);
                    break;
                case SymbolShape.Cross:
                    Bar(t, cx, cy, r, 0.3f * r, Math.PI / 4);
                    Bar(t, cx, cy, r, 0.3f * r, -Math.PI / 4);
                    break;
                case SymbolShape.Heart:
                    Disc(t, cx - 0.42f * r, cy + 0.3f * r, 0.5f * r, 16);
                    Disc(t, cx + 0.42f * r, cy + 0.3f * r, 0.5f * r, 16);
                    Polygon(t, cx, cy, new[] { (-0.88f, 0.15f), (0f, -0.95f), (0.88f, 0.15f), (0f, 0.4f) }, r);
                    break;
                case SymbolShape.Ring:
                    Annulus(t, cx, cy, r, 0.55f * r, 24);
                    break;
                default: // Bars: three horizontal bars
                    for (int k = -1; k <= 1; k++) Rect(t, cx, cy + k * 0.62f * r, 0.9f * r, 0.17f * r);
                    break;
            }
        }

        static void Add(List<float> t, float ax, float ay, float bx, float by, float cx, float cy)
        {
            // Counter-clockwise.
            if ((bx - ax) * (cy - ay) - (by - ay) * (cx - ax) < 0)
            {
                float x = bx, y = by;
                bx = cx;
                by = cy;
                cx = x;
                cy = y;
            }
            t.Add(ax); t.Add(ay); t.Add(bx); t.Add(by); t.Add(cx); t.Add(cy);
        }

        static void Rect(List<float> t, float cx, float cy, float hw, float hh)
        {
            Add(t, cx - hw, cy - hh, cx + hw, cy - hh, cx + hw, cy + hh);
            Add(t, cx - hw, cy - hh, cx + hw, cy + hh, cx - hw, cy + hh);
        }

        static void Bar(List<float> t, float cx, float cy, float halfLength, float halfWidth, double angle)
        {
            float c = (float)Math.Cos(angle), s = (float)Math.Sin(angle);
            (float, float) P(float u, float v) => (cx + u * c - v * s, cy + u * s + v * c);
            var a = P(-halfLength, -halfWidth);
            var b = P(halfLength, -halfWidth);
            var d = P(halfLength, halfWidth);
            var e = P(-halfLength, halfWidth);
            Add(t, a.Item1, a.Item2, b.Item1, b.Item2, d.Item1, d.Item2);
            Add(t, a.Item1, a.Item2, d.Item1, d.Item2, e.Item1, e.Item2);
        }

        static void Disc(List<float> t, float cx, float cy, float r, int segments) => Regular(t, cx, cy, r, segments, 0);

        static void Regular(List<float> t, float cx, float cy, float r, int sides, double start)
        {
            for (int k = 0; k < sides; k++)
            {
                double a0 = start + 2 * Math.PI * k / sides, a1 = start + 2 * Math.PI * (k + 1) / sides;
                Add(t, cx, cy, cx + r * (float)Math.Cos(a0), cy + r * (float)Math.Sin(a0), cx + r * (float)Math.Cos(a1), cy + r * (float)Math.Sin(a1));
            }
        }

        /// <summary>A band between two radii from angle <paramref name="from"/> to <paramref name="to"/> (radians, either way round).</summary>
        static void ArcBand(List<float> t, float cx, float cy, float outer, float inner, double from, double to, int segments)
        {
            for (int k = 0; k < segments; k++)
            {
                double a0 = from + (to - from) * k / segments, a1 = from + (to - from) * (k + 1) / segments;
                float c0 = (float)Math.Cos(a0), s0 = (float)Math.Sin(a0), c1 = (float)Math.Cos(a1), s1 = (float)Math.Sin(a1);
                Add(t, cx + inner * c0, cy + inner * s0, cx + outer * c0, cy + outer * s0, cx + outer * c1, cy + outer * s1);
                Add(t, cx + inner * c0, cy + inner * s0, cx + outer * c1, cy + outer * s1, cx + inner * c1, cy + inner * s1);
            }
        }

        static void Annulus(List<float> t, float cx, float cy, float outer, float inner, int segments)
        {
            for (int k = 0; k < segments; k++)
            {
                double a0 = 2 * Math.PI * k / segments, a1 = 2 * Math.PI * (k + 1) / segments;
                float c0 = (float)Math.Cos(a0), s0 = (float)Math.Sin(a0), c1 = (float)Math.Cos(a1), s1 = (float)Math.Sin(a1);
                Add(t, cx + inner * c0, cy + inner * s0, cx + outer * c0, cy + outer * s0, cx + outer * c1, cy + outer * s1);
                Add(t, cx + inner * c0, cy + inner * s0, cx + outer * c1, cy + outer * s1, cx + inner * c1, cy + inner * s1);
            }
        }

        /// <summary>A convex polygon (points scaled by r around the center).</summary>
        static void Polygon(List<float> t, float cx, float cy, (float x, float y)[] pts, float r)
        {
            for (int k = 1; k + 1 < pts.Length; k++)
                Add(t, cx + pts[0].x * r, cy + pts[0].y * r, cx + pts[k].x * r, cy + pts[k].y * r, cx + pts[k + 1].x * r, cy + pts[k + 1].y * r);
        }

        /// <summary>A polygon that every point of which sees the center (a star): a fan from the center.</summary>
        static void Fan(List<float> t, float cx, float cy, (float x, float y)[] pts, float r)
        {
            for (int k = 0; k < pts.Length; k++)
            {
                var a = pts[k];
                var b = pts[(k + 1) % pts.Length];
                Add(t, cx, cy, cx + a.x * r, cy + a.y * r, cx + b.x * r, cy + b.y * r);
            }
        }
    }
}
