using System;
using CubeHaul.Gameplay.Visual;

namespace CubeHaul.Gameplay.Grid
{
    /// <summary>
    /// How a mystery cube looks (Task 42, docs/MECHANICS.md), engine-free: while hidden, one gray for every cube whatever
    /// its real color, with a question mark (<see cref="ColorSymbols.QuestionMark"/>) on top; when revealed, its color
    /// at once and a short pop. The look follows the board's rule, never the other way round: the pop changes nothing
    /// in the game, and with reduced motion there is none.
    /// </summary>
    public static class MysteryLook
    {
        /// <summary>The hidden cube's gray: not in any palette's role, the same for every color.</summary>
        public static readonly PaletteColor Cube = PaletteColor.Parse("#7d8592");

        /// <summary>The question mark's ink on <see cref="Cube"/>.</summary>
        public static PaletteColor Ink => ColorSymbols.InkFor(Cube);

        /// <summary>The bed under a hidden cube (as under any cube, a darker tone of its own color).</summary>
        public static PaletteColor Bed => Cube.Shade(CubeField.BedShade);

        /// <summary>How long the reveal pop lasts, seconds.</summary>
        public const double RevealSeconds = 0.3;

        /// <summary>How much bigger the cube gets at the height of the pop.</summary>
        public const double RevealPop = 0.2;

        /// <summary>
        /// The cube's scale <paramref name="t"/> of the way (0..1) through its reveal: 1, up to 1 + <see cref="RevealPop"/>
        /// halfway, back to 1. Always 1 with reduced motion, and outside the pop.
        /// </summary>
        public static double RevealScale(double t, bool reducedMotion) =>
            reducedMotion || double.IsNaN(t) || t <= 0 || t >= 1 ? 1 : 1 + RevealPop * Math.Sin(Math.PI * t);
    }
}
