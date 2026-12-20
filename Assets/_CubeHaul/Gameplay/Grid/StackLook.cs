using System;

namespace CubeHaul.Gameplay.Grid
{
    /// <summary>
    /// How a stacked cell looks (Task 46, docs/MECHANICS.md), engine-free. While covered, the cube under is a low slab on
    /// the ground (<see cref="UnderHeight"/> of a cube's height): a base the top one stands on, a little smaller
    /// (<see cref="TopScale"/>), so seen from above a rim of the slab shows round it in that cube's own color. A stack is
    /// so only about a third taller than a single cube: from the camera's angle its top cube stays over its own cell instead
    /// of reaching over the row behind, where it would read as that row's cube. Both colors read at a glance: the top one is
    /// the one a truck takes now, the slab the one that comes next; once uncovered the slab grows into a whole cube. The
    /// slab is drawn in its color's shade (<see cref="Covered"/>), as if the top cube shaded it: it never merges with a
    /// whole cube of the same color next to it or behind it, and gets its own color back when uncovered. The look is only
    /// shown: the board's rule decides which cube can be taken.
    /// </summary>
    public static class StackLook
    {
        /// <summary>The top cube's side against the cube under it: small enough to leave a rim of that cube's top in view.</summary>
        public const float TopScale = 0.8f;

        /// <summary>A sliver between the two cubes, against the cube's side, so their faces never fight on screen.</summary>
        public const float Seam = 0.02f;

        /// <summary>The covered cube's height against a cube's: a slab, low enough to read as the base of its stack.</summary>
        public const float UnderHeight = 0.5f;

        /// <summary>How far the covered cube's color is darkened (<see cref="PaletteColor.Shade"/>, toward black).</summary>
        public const double CoveredShade = -0.3;

        /// <summary>The color a covered cube of <paramref name="color"/> is drawn in: the same hue, in shade.</summary>
        public static PaletteColor Covered(PaletteColor color) => color.Shade(CoveredShade);

        /// <summary>Height of the covered cube's center above the board, for cubes of side <paramref name="cubeSize"/>.</summary>
        public static float UnderCenter(float cubeSize)
        {
            if (cubeSize < 0) throw new ArgumentOutOfRangeException(nameof(cubeSize));
            return cubeSize * UnderHeight / 2;
        }

        /// <summary>Height of the top cube's center above the board, for cubes of side <paramref name="cubeSize"/> (any unit).</summary>
        public static float TopCenter(float cubeSize)
        {
            if (cubeSize < 0) throw new ArgumentOutOfRangeException(nameof(cubeSize));
            return cubeSize * (UnderHeight + Seam + TopScale / 2);
        }

        /// <summary>Height of a stacked cell's top above the board: the tallest thing on it.</summary>
        public static float StackTop(float cubeSize)
        {
            if (cubeSize < 0) throw new ArgumentOutOfRangeException(nameof(cubeSize));
            return cubeSize * (UnderHeight + Seam + TopScale);
        }

        /// <summary>The rim of the cube under that shows round the top one, on each side, against the cube's side.</summary>
        public static float Rim => (1 - TopScale) / 2;
    }
}
