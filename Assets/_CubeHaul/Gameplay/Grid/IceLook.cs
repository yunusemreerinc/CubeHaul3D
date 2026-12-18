using System;
using System.Collections.Generic;
using CubeHaul.Domain;

namespace CubeHaul.Gameplay.Grid
{
    /// <summary>
    /// How an iced cube looks (Task 43, docs/MECHANICS.md), engine-free. The whole cube is sealed in a block of ice: a
    /// see-through, glossy, pale blue shell a little larger than the cube (<see cref="ShellScale"/>), the thicker and the
    /// more frosted (<see cref="ShellAlpha"/>) the more layers are left, so the cube's color still shows through it (the
    /// color is known; ice is no secret). On the block's top: white frost streaks (<see cref="Glint"/>) and one dark
    /// diamond with a white rim for each layer left (<see cref="Marks"/>, <see cref="Halos"/>), so the count is read on any
    /// cube color, not guessed. A layer lost plays the cube's short pop (<see cref="MysteryLook.RevealScale"/>; none with
    /// reduced motion), thins the block and takes a diamond away. The look and its timing are only shown: the board's rule
    /// decides when ice breaks.
    /// </summary>
    public static class IceLook
    {
        /// <summary>The ice: a pale, slightly cyan blue, so a block of it is not mistaken for a white cube.</summary>
        public static readonly PaletteColor Ice = PaletteColor.Parse("#8fd3f0");

        /// <summary>The dark ink of the layer diamonds: a deep sea blue.</summary>
        public static readonly PaletteColor Edge = PaletteColor.Parse("#164e66");

        /// <summary>The frost: the diamonds' rims and the streaks on the block.</summary>
        public static readonly PaletteColor Frost = PaletteColor.Parse("#ffffff");

        /// <summary>Half a layer diamond's diagonal, its white rim, and the distance between two diamonds' centers.</summary>
        public const float DiamondSize = 0.095f, DiamondRim = 0.035f, DiamondGap = 0.27f;

        /// <summary>The block's size against the cube's: it wraps the cube, thicker with more layers, and stays in its cell.</summary>
        public static float ShellScale(int layers)
        {
            CheckLayers(layers);
            return 1.05f + 0.02f * (layers - 1);
        }

        /// <summary>How much the block hides of the cube (0 clear .. 1 solid): more layers, more frost.</summary>
        public static float ShellAlpha(int layers)
        {
            CheckLayers(layers);
            return 0.4f + 0.14f * (layers - 1);
        }

        /// <summary>The cube's color as seen through the block: the ice laid over it.</summary>
        public static PaletteColor SeenThrough(PaletteColor cube, int layers)
        {
            float a = ShellAlpha(layers);
            byte Mix(byte c, byte i) => (byte)Math.Round(c + (i - c) * a);
            return new PaletteColor(Mix(cube.R, Ice.R), Mix(cube.G, Ice.G), Mix(cube.B, Ice.B));
        }

        /// <summary>
        /// The dark diamonds for this many layers left, as triangles in the unit square of the block's top (-0.5..0.5,
        /// design y up), x, y per vertex: in a row, centered, on the side nearest the player.
        /// </summary>
        public static float[] Marks(int layers)
        {
            var t = new List<float>();
            foreach ((float x, float y) in DiamondCenters(layers)) Diamond(t, x, y, DiamondSize);
            return t.ToArray();
        }

        /// <summary>The white rims under the diamonds (a larger white diamond under each), drawn just below <see cref="Marks"/>.</summary>
        public static float[] Halos(int layers)
        {
            var t = new List<float>();
            foreach ((float x, float y) in DiamondCenters(layers)) Diamond(t, x, y, DiamondSize + DiamondRim);
            return t.ToArray();
        }

        /// <summary>Two white frost streaks across the block's top-left corner, the same for every layer count.</summary>
        public static float[] Glint()
        {
            var t = new List<float>();
            Bar(t, -0.4f, 0.1f, -0.1f, 0.4f, 0.055f);
            Bar(t, -0.4f, -0.05f, -0.25f, 0.1f, 0.04f);
            return t.ToArray();
        }

        /// <summary>The centers of the layer diamonds: in a row, centered, on the near side of the block's top.</summary>
        public static (float x, float y)[] DiamondCenters(int layers)
        {
            CheckLayers(layers);
            var c = new (float, float)[layers];
            for (int k = 0; k < layers; k++) c[k] = ((k - (layers - 1) / 2f) * DiamondGap, -0.25f);
            return c;
        }

        static void CheckLayers(int layers)
        {
            if (layers < IceCube.MinLayers || layers > IceCube.MaxLayers) throw new ArgumentOutOfRangeException(nameof(layers));
        }

        static void Diamond(List<float> t, float x, float y, float d) => Quad(t, x, y - d, x + d, y, x, y + d, x - d, y);

        /// <summary>A bar of this width from one point to another.</summary>
        static void Bar(List<float> t, float x0, float y0, float x1, float y1, float width)
        {
            float dx = x1 - x0, dy = y1 - y0, len = (float)Math.Sqrt(dx * dx + dy * dy);
            float nx = -dy / len * width / 2, ny = dx / len * width / 2;
            Quad(t, x0 - nx, y0 - ny, x1 - nx, y1 - ny, x1 + nx, y1 + ny, x0 + nx, y0 + ny);
        }

        static void Quad(List<float> t, float ax, float ay, float bx, float by, float cx, float cy, float dx, float dy)
        {
            t.AddRange(new[] { ax, ay, bx, by, cx, cy });
            t.AddRange(new[] { ax, ay, cx, cy, dx, dy });
        }
    }
}
