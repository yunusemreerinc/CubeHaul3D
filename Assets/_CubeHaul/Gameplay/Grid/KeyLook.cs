using System;
using System.Collections.Generic;
using CubeHaul.Domain;

namespace CubeHaul.Gameplay.Grid
{
    /// <summary>
    /// How keys and locks look (Task 44, docs/MECHANICS.md), engine-free. Each key has a color (<see cref="ColorOf"/>, by
    /// its number on the board). A key cube carries a round dark badge on its top (<see cref="Badge"/>) ringed in the key's
    /// color (<see cref="BadgeRing"/>) with the key drawn in that color inside it (<see cref="Key"/>); a locked cube the
    /// same badge with a padlock (<see cref="Padlock"/>, its keyhole dark: <see cref="Keyhole"/>). The badge is dark
    /// whatever the cube's color, so a key reads even on a cube of nearly its own color. A gate (a lock on an empty cell)
    /// is a barrier, not a cube: a low dark slab (<see cref="GateHeight"/>) crossed in the key's color
    /// (<see cref="GateTop"/>: a frame and an X) with a smaller padlock badge in the middle (<see cref="GateBadgeScale"/>).
    /// A lock is matched to its key by color and shape at once. When a lock opens its padlock (or gate) goes and a
    /// locked cube plays the short pop (<see cref="MysteryLook.RevealScale"/>; none with reduced motion). The look and its
    /// timing are only shown: the board's rule decides when a lock opens.
    /// </summary>
    public static class KeyLook
    {
        /// <summary>The keys' colors, in key order (then again from the first): gold, silver, copper, violet, green, pink.</summary>
        public static readonly PaletteColor[] Colors =
        {
            PaletteColor.Parse("#f2c14e"),
            PaletteColor.Parse("#c9d3de"),
            PaletteColor.Parse("#d9824b"),
            PaletteColor.Parse("#a77bdb"),
            PaletteColor.Parse("#6cc070"),
            PaletteColor.Parse("#ef7fb0"),
        };

        /// <summary>The dark of every badge, keyhole and gate slab.</summary>
        public static readonly PaletteColor Dark = PaletteColor.Parse("#2b2233");

        /// <summary>The dark badge's radius, in the unit square of a cube's top (inside its flat part).</summary>
        public const float BadgeRadius = 0.32f;

        /// <summary>The width of the key-colored ring round the badge.</summary>
        public const float RingWidth = 0.06f;

        /// <summary>A gate's height against a cube's: low enough to read as a barrier, not a cube.</summary>
        public const float GateHeight = 0.2f;

        /// <summary>A gate's width against a cube's.</summary>
        public const float GateWidth = 0.92f;

        /// <summary>The padlock badge on a gate, against a cube's.</summary>
        public const float GateBadgeScale = 0.6f;

        /// <summary>The width of a gate's frame and cross bars, in the unit square of its top.</summary>
        public const float GateBar = 0.1f;

        /// <summary>The color of this key (its number on the board, 0 up).</summary>
        public static PaletteColor ColorOf(int key)
        {
            if (key < 0) throw new ArgumentOutOfRangeException(nameof(key));
            return Colors[key % Colors.Length];
        }

        /// <summary>
        /// The dark badge, as triangles in the unit square of a cube's top (-0.5..0.5, design y up), x, y per vertex: a
        /// disc of <see cref="BadgeRadius"/> in the middle.
        /// </summary>
        public static float[] Badge()
        {
            var t = new List<float>();
            Ring(t, 0, 0, BadgeRadius + 0.005f, 0, 0, 360, 32); // a hair under the ring: no seam
            return t.ToArray();
        }

        /// <summary>The ring in the key's color round the badge.</summary>
        public static float[] BadgeRing()
        {
            var t = new List<float>();
            Ring(t, 0, 0, BadgeRadius + RingWidth, BadgeRadius, 0, 360, 32);
            return t.ToArray();
        }

        /// <summary>The key, inside the badge: a bow (a ring) on the left, the shaft to the right, two teeth hanging from it.</summary>
        public static float[] Key()
        {
            var t = new List<float>();
            Ring(t, -0.16f, 0.03f, 0.12f, 0.05f, 0, 360, 20);
            Rect(t, -0.06f, 0f, 0.25f, 0.065f);
            Rect(t, 0.13f, -0.1f, 0.175f, 0f);
            Rect(t, 0.205f, -0.07f, 0.25f, 0f);
            return t.ToArray();
        }

        /// <summary>The padlock, inside the badge: a body with the shackle's arch over it.</summary>
        public static float[] Padlock()
        {
            var t = new List<float>();
            Rect(t, -0.16f, -0.19f, 0.16f, 0.05f);
            Ring(t, 0f, 0.05f, 0.115f, 0.065f, 0, 180, 20);
            return t.ToArray();
        }

        /// <summary>The padlock's dark keyhole, over its body: a round head and a slot under it.</summary>
        public static float[] Keyhole()
        {
            var t = new List<float>();
            Ring(t, 0f, -0.05f, 0.04f, 0, 0, 360, 16);
            Rect(t, -0.018f, -0.13f, 0.018f, -0.05f);
            return t.ToArray();
        }

        /// <summary>
        /// A gate's top in the key's color, in the unit square of the gate's top: a frame round the edge and an X from
        /// corner to corner, bars <see cref="GateBar"/> wide, so a gate reads as a crossed-out barrier from any distance.
        /// </summary>
        public static float[] GateTop()
        {
            var t = new List<float>();
            const float e = 0.5f, b = GateBar;
            Rect(t, -e, -e, e, -e + b);
            Rect(t, -e, e - b, e, e);
            Rect(t, -e, -e + b, -e + b, e - b);
            Rect(t, e - b, -e + b, e, e - b);
            Bar(t, -e + b, -e + b, e - b, e - b, b);
            Bar(t, -e + b, e - b, e - b, -e + b, b);
            return t.ToArray();
        }

        /// <summary>A bar of this width from one point to another.</summary>
        static void Bar(List<float> t, float x0, float y0, float x1, float y1, float width)
        {
            float dx = x1 - x0, dy = y1 - y0, len = (float)Math.Sqrt(dx * dx + dy * dy);
            float nx = -dy / len * width / 2, ny = dx / len * width / 2;
            Quad(t, x0 + nx, y0 + ny, x0 - nx, y0 - ny, x1 - nx, y1 - ny, x1 + nx, y1 + ny);
        }

        /// <summary>A ring (or an arc of one, degrees counter-clockwise from +x) between two radii; a disc with inner 0.</summary>
        static void Ring(List<float> t, float cx, float cy, float outer, float inner, float from, float to, int steps)
        {
            int n = Math.Max(2, (int)Math.Ceiling(steps * (to - from) / 360f));
            for (int k = 0; k < n; k++)
            {
                double a0 = (from + (to - from) * k / n) * Math.PI / 180, a1 = (from + (to - from) * (k + 1) / n) * Math.PI / 180;
                float c0 = (float)Math.Cos(a0), s0 = (float)Math.Sin(a0), c1 = (float)Math.Cos(a1), s1 = (float)Math.Sin(a1);
                Quad(t, cx + c0 * inner, cy + s0 * inner, cx + c0 * outer, cy + s0 * outer,
                    cx + c1 * outer, cy + s1 * outer, cx + c1 * inner, cy + s1 * inner);
            }
        }

        static void Rect(List<float> t, float x0, float y0, float x1, float y1) => Quad(t, x0, y0, x1, y0, x1, y1, x0, y1);

        static void Quad(List<float> t, float ax, float ay, float bx, float by, float cx, float cy, float dx, float dy)
        {
            t.AddRange(new[] { ax, ay, bx, by, cx, cy });
            t.AddRange(new[] { ax, ay, cx, cy, dx, dy });
        }
    }
}
