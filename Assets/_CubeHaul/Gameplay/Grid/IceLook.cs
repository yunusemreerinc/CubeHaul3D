using System;
using System.Collections.Generic;
using CubeHaul.Domain;

namespace CubeHaul.Gameplay.Grid
{
    /// <summary>
    /// How an iced cube looks (Task 43, docs/MECHANICS.md), engine-free: the cube keeps its color (ice is clear, the color
    /// is known) and wears a pale frame of ice on its top, the thicker the more layers are left, with a glint. A layer
    /// lost plays the cube's short pop (<see cref="MysteryLook.RevealScale"/>; none with reduced motion). The look and its
    /// timing are only shown: the board's rule decides when ice breaks.
    /// </summary>
    public static class IceLook
    {
        /// <summary>The ice: pale blue, lighter than any shipped cube so the frame stands out.</summary>
        public static readonly PaletteColor Ice = PaletteColor.Parse("#d9f3ff");

        /// <summary>The frame's width for this many layers, as a share of the top face (0 for none).</summary>
        public static float FrameWidth(int layers) =>
            layers <= 0 ? 0f : 0.07f + 0.06f * (Math.Min(layers, IceCube.MaxLayers) - 1);

        /// <summary>
        /// The ice for this many layers as triangles in the unit square (-0.5..0.5, design y up), x, y per vertex,
        /// counter-clockwise: a square frame <see cref="FrameWidth"/> wide and a short diagonal glint in the top-left corner.
        /// </summary>
        public static float[] Frame(int layers)
        {
            if (layers < IceCube.MinLayers || layers > IceCube.MaxLayers) throw new ArgumentOutOfRangeException(nameof(layers));
            float o = 0.5f, w = FrameWidth(layers), i = o - w;
            var t = new List<float>();
            Quad(t, -o, -o, o, -o, o, -i, -o, -i); // bottom
            Quad(t, -o, i, o, i, o, o, -o, o); // top
            Quad(t, -o, -i, -i, -i, -i, i, -o, i); // left
            Quad(t, i, -i, o, -i, o, i, i, i); // right
            // The glint: a thin bar across the inner top-left corner.
            float g = 0.035f, a = -i + 0.05f, b = i - 0.05f;
            Quad(t, a, b - 0.14f, a + 0.14f, b, a + 0.14f - g, b + g, a - g, b - 0.14f + g);
            return t.ToArray();
        }

        static void Quad(List<float> t, float ax, float ay, float bx, float by, float cx, float cy, float dx, float dy)
        {
            t.AddRange(new[] { ax, ay, bx, by, cx, cy });
            t.AddRange(new[] { ax, ay, cx, cy, dx, dy });
        }
    }
}
