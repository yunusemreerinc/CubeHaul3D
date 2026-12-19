using System;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Grid;

namespace CubeHaul.Gameplay.Hud
{
    /// <summary>
    /// How a multi-color crate looks in the tray, the slots and in flight (Task 45, docs/MECHANICS.md), engine-free. Its
    /// body is a neutral gray (<see cref="Body"/>) so it never reads as a crate of one color, and its face holds one
    /// compartment per color, in the crate's order, each in that color with the trucks it has left
    /// (<see cref="Compartment"/>). A color whose quota is spent stays in place, faded (<see cref="SpentAlpha"/>), so the
    /// crate keeps its shape while it empties. The compartments sit above the slot's progress bar. Only shown: the engine
    /// decides which color each truck hauls.
    /// </summary>
    public static class MultiColorLook
    {
        /// <summary>The body of a multi-color crate: a neutral gray, no palette's color.</summary>
        public static readonly PaletteColor Body = PaletteColor.Parse("#5b6270");

        /// <summary>The compartments' band on the face, as shares of its width and height (0 = left, bottom).</summary>
        public const float Pad = 0.08f, Gap = 0.04f, Bottom = 0.36f, Top = 0.9f;

        /// <summary>A spent color's compartment and number: faded, still in place.</summary>
        public const float SpentAlpha = 0.3f;

        /// <summary>Compartment <paramref name="k"/> of <paramref name="n"/>, as shares of the face: x, y (from the bottom), width, height.</summary>
        public static (float x, float y, float width, float height) Compartment(int k, int n)
        {
            if (n < 1) throw new ArgumentOutOfRangeException(nameof(n));
            if (k < 0 || k >= n) throw new ArgumentOutOfRangeException(nameof(k));
            float inner = 1 - 2 * Pad, w = (inner - Gap * (n - 1)) / n;
            return (Pad + k * (w + Gap), Bottom, w, Top - Bottom);
        }

        /// <summary>A compartment's number: no wider than its compartment, no bigger than the crate's count would be.</summary>
        public static float LabelSize(int n, float faceWidth, float faceHeight, float crateLabel)
        {
            (_, _, float w, float h) = Compartment(0, Math.Max(1, n));
            return Math.Max(1, Math.Min(crateLabel * 0.8f, Math.Min(faceWidth * w * 0.75f, faceHeight * h * 0.75f)));
        }

        /// <summary>How a compartment's color and number fade: 1 while the color has trucks left.</summary>
        public static float AlphaOf(Crate crate, int k) => crate.CountAt(k) > 0 ? 1 : SpentAlpha;
    }
}
