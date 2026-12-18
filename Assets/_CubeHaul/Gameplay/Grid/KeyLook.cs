using System;
using System.Collections.Generic;
using CubeHaul.Domain;

namespace CubeHaul.Gameplay.Grid
{
    /// <summary>
    /// How keys and locks look (Task 44, docs/MECHANICS.md), engine-free. Each key has a color (<see cref="ColorOf"/>, by
    /// its number on the board), unlike any cube's: a key cube carries a key in that color on its top (<see cref="Key"/>),
    /// a locked cube a padlock in it (<see cref="Padlock"/>) and a gate (a lock on an empty cell) is a low slab in it
    /// (<see cref="GateHeight"/>) with the padlock on top, so a lock is matched to its key by color and shape at once.
    /// Every shape has a dark rim (<see cref="KeyRim"/>, <see cref="PadlockRim"/>) so it reads on any cube color. When a
    /// lock opens its padlock (or gate) goes and a locked cube plays the short pop (<see cref="MysteryLook.RevealScale"/>;
    /// none with reduced motion). The look and its timing are only shown: the board's rule decides when a lock opens.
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

        /// <summary>The dark rim round every key and padlock.</summary>
        public static readonly PaletteColor Rim = PaletteColor.Parse("#2b2233");

        /// <summary>The rim's width, in the unit square of a cube's top.</summary>
        public const float RimWidth = 0.04f;

        /// <summary>A gate's height against a cube's: low enough to read as a barrier, not a cube.</summary>
        public const float GateHeight = 0.3f;

        /// <summary>A gate's width against a cube's.</summary>
        public const float GateWidth = 0.92f;

        /// <summary>The color of this key (its number on the board, 0 up).</summary>
        public static PaletteColor ColorOf(int key)
        {
            if (key < 0) throw new ArgumentOutOfRangeException(nameof(key));
            return Colors[key % Colors.Length];
        }

        /// <summary>
        /// The key, as triangles in the unit square of a cube's top (-0.5..0.5, design y up), x, y per vertex: a ring on
        /// the left, the shaft to the right and two teeth hanging from its end.
        /// </summary>
        public static float[] Key() => KeyShape(0);

        /// <summary>The key's dark rim: the same shape, <see cref="RimWidth"/> wider all round (drawn just below it).</summary>
        public static float[] KeyRim() => KeyShape(RimWidth);

        /// <summary>The padlock: a body with the shackle's arch over it, centered on the cube's top.</summary>
        public static float[] Padlock() => PadlockShape(0);

        /// <summary>The padlock's dark rim.</summary>
        public static float[] PadlockRim() => PadlockShape(RimWidth);

        static float[] KeyShape(float pad)
        {
            var t = new List<float>();
            Ring(t, -0.2f, 0f, 0.15f + pad, Math.Max(0.06f - pad, 0f), 0, 360);
            Rect(t, -0.07f - pad, -0.04f - pad, 0.34f + pad, 0.04f + pad);
            Rect(t, 0.2f - pad, -0.17f - pad, 0.25f + pad, -0.04f);
            Rect(t, 0.28f - pad, -0.13f - pad, 0.33f + pad, -0.04f);
            return t.ToArray();
        }

        static float[] PadlockShape(float pad)
        {
            var t = new List<float>();
            Rect(t, -0.21f - pad, -0.3f - pad, 0.21f + pad, 0.03f + pad);
            Ring(t, 0f, 0.03f, 0.15f + pad, Math.Max(0.09f - pad, 0f), 0, 180);
            return t.ToArray();
        }

        /// <summary>A ring (or an arc of one, degrees counter-clockwise from +x) between two radii.</summary>
        static void Ring(List<float> t, float cx, float cy, float outer, float inner, float from, float to)
        {
            const int Steps = 20;
            int n = Math.Max(2, (int)Math.Ceiling(Steps * (to - from) / 360f));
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
