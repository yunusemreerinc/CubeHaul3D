using System;

namespace CubeHaul.Gameplay.Grid
{
    /// <summary>
    /// How a stacked cell looks (Task 46, docs/MECHANICS.md), engine-free. The cube under stands on the ground, as a single
    /// cube does; the top one stands on it, a little smaller (<see cref="TopScale"/>), so seen from above a rim of the cube
    /// under it shows round it in that cube's own color, and from the camera's angle the cell is twice as tall as its
    /// neighbors. Both colors read at a glance: the top one is the one a truck takes now, the rim the one that comes next.
    /// The look is only shown: the board's rule decides which cube can be taken.
    /// </summary>
    public static class StackLook
    {
        /// <summary>The top cube's side against the cube under it: small enough to leave a rim of that cube's top in view.</summary>
        public const float TopScale = 0.8f;

        /// <summary>A sliver between the two cubes, against the cube's side, so their faces never fight on screen.</summary>
        public const float Seam = 0.02f;

        /// <summary>Height of the top cube's center above the board, for cubes of side <paramref name="cubeSize"/> (any unit).</summary>
        public static float TopCenter(float cubeSize)
        {
            if (cubeSize < 0) throw new ArgumentOutOfRangeException(nameof(cubeSize));
            return cubeSize * (1 + Seam + TopScale / 2);
        }

        /// <summary>Height of a stacked cell's top above the board: the tallest thing on it.</summary>
        public static float StackTop(float cubeSize)
        {
            if (cubeSize < 0) throw new ArgumentOutOfRangeException(nameof(cubeSize));
            return cubeSize * (1 + Seam + TopScale);
        }

        /// <summary>The rim of the cube under that shows round the top one, on each side, against the cube's side.</summary>
        public static float Rim => (1 - TopScale) / 2;
    }
}
