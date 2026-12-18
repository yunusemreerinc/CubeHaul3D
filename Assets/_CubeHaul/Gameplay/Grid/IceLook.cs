using System;
using System.Collections.Generic;
using CubeHaul.Domain;

namespace CubeHaul.Gameplay.Grid
{
    /// <summary>
    /// How an iced cube looks (Task 43, docs/MECHANICS.md), engine-free. The top of the cube is under a slab of pale ice
    /// (<see cref="Cover"/>) with a window in the middle where the cube's color still shows (the color is known; ice is no
    /// secret). Dark ink (<see cref="Marks"/>) outlines the slab and the window and puts one diamond on the ice for each
    /// layer left, so the count is read, not guessed from a thickness. The pale ice and the dark ink are far apart in
    /// brightness: on any cube color one of them stands out (<see cref="Contrast"/>). A layer lost plays the cube's short
    /// pop (<see cref="MysteryLook.RevealScale"/>; none with reduced motion) and takes a diamond away. The look and its
    /// timing are only shown: the board's rule decides when ice breaks.
    /// </summary>
    public static class IceLook
    {
        /// <summary>The ice: a pale, slightly cyan blue, so it is not mistaken for a white cube.</summary>
        public static readonly PaletteColor Ice = PaletteColor.Parse("#bfe9f7");

        /// <summary>The ink of the ice's outline, the window's rim and the layer diamonds: a deep sea blue.</summary>
        public static readonly PaletteColor Edge = PaletteColor.Parse("#164e66");

        /// <summary>Half the slab's side, as a share of the top face (inside the cube's outline, over its rounded rim).</summary>
        public const float Outer = 0.47f;

        /// <summary>Half the window's side: the cube's own color shows through it.</summary>
        public const float Window = 0.2f;

        /// <summary>The dark outline round the slab.</summary>
        public const float OutlineWidth = 0.045f;

        /// <summary>The dark rim round the window.</summary>
        public const float WindowRim = 0.035f;

        /// <summary>Half a layer diamond's diagonal, and the distance between two diamonds' centers.</summary>
        public const float DiamondSize = 0.08f, DiamondGap = 0.18f;

        /// <summary>
        /// The least brightness difference between a cube's color and the ice's colors (<see cref="Contrast"/>) on any
        /// color: halfway between the two, so the ice is clearly seen on every palette.
        /// </summary>
        public static double MinContrast => (Ice.Luminance - Edge.Luminance) / 2;

        /// <summary>How far the brighter-differing of the ice's two colors is from this cube color (0..1).</summary>
        public static double Contrast(PaletteColor cube) =>
            Math.Max(Math.Abs(Ice.Luminance - cube.Luminance), Math.Abs(Edge.Luminance - cube.Luminance));

        /// <summary>
        /// The pale slab as triangles in the unit square (-0.5..0.5, design y up), x, y per vertex: a square ring from
        /// <see cref="Outer"/> in to <see cref="Window"/>. The same for every layer count.
        /// </summary>
        public static float[] Cover()
        {
            var t = new List<float>();
            Ring(t, Outer, Window);
            return t.ToArray();
        }

        /// <summary>
        /// The dark ink for this many layers left, drawn just above <see cref="Cover"/>: the slab's outline, the window's
        /// rim and <paramref name="layers"/> diamonds in the ice below the window (the side nearest the player).
        /// </summary>
        public static float[] Marks(int layers)
        {
            CheckLayers(layers);
            var t = new List<float>();
            Ring(t, Outer, Outer - OutlineWidth);
            Ring(t, Window + WindowRim, Window);
            foreach ((float x, float y) in DiamondCenters(layers))
            {
                float d = DiamondSize;
                Quad(t, x, y - d, x + d, y, x, y + d, x - d, y);
            }
            return t.ToArray();
        }

        /// <summary>The centers of the layer diamonds: in a row, centered, halfway across the ice below the window.</summary>
        public static (float x, float y)[] DiamondCenters(int layers)
        {
            CheckLayers(layers);
            float y = -((Outer - OutlineWidth) + (Window + WindowRim)) / 2;
            var c = new (float, float)[layers];
            for (int k = 0; k < layers; k++) c[k] = ((k - (layers - 1) / 2f) * DiamondGap, y);
            return c;
        }

        static void CheckLayers(int layers)
        {
            if (layers < IceCube.MinLayers || layers > IceCube.MaxLayers) throw new ArgumentOutOfRangeException(nameof(layers));
        }

        /// <summary>A square ring between two half-sides, as four quads.</summary>
        static void Ring(List<float> t, float o, float i)
        {
            Quad(t, -o, -o, o, -o, o, -i, -o, -i); // bottom
            Quad(t, -o, i, o, i, o, o, -o, o); // top
            Quad(t, -o, -i, -i, -i, -i, i, -o, i); // left
            Quad(t, i, -i, o, -i, o, i, i, i); // right
        }

        static void Quad(List<float> t, float ax, float ay, float bx, float by, float cx, float cy, float dx, float dy)
        {
            t.AddRange(new[] { ax, ay, bx, by, cx, cy });
            t.AddRange(new[] { ax, ay, cx, cy, dx, dy });
        }
    }
}
