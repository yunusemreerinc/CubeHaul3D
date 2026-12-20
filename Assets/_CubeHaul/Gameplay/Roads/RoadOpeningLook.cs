using System;

namespace CubeHaul.Gameplay.Roads
{
    /// <summary>
    /// How a road opening opens on screen (Task 47, docs/ROADS.md), engine-free. Its stretch of brick wall sinks into the
    /// ground over <see cref="OpenSeconds"/>, slowly at first and then all at once (ease-in), and is gone; with reduced
    /// motion it goes at once. Restoring a game (undo) puts every wall back as the board has it, without animating. The look
    /// is only shown: the board's rule decides when the way in opens, and the trucks plan on the board, never on the view.
    /// </summary>
    public static class RoadOpeningLook
    {
        /// <summary>How long the wall takes to sink, real seconds.</summary>
        public const double OpenSeconds = 0.6;

        /// <summary>
        /// How far the wall has sunk at <paramref name="t"/> (0..1 of <see cref="OpenSeconds"/>): 0 standing, 1 gone. Reduced
        /// motion: gone as soon as it starts.
        /// </summary>
        public static double Sink(double t, bool reducedMotion)
        {
            if (double.IsNaN(t)) throw new ArgumentOutOfRangeException(nameof(t));
            if (reducedMotion) return t > 0 ? 1 : 0;
            t = Math.Max(0, Math.Min(1, t));
            return t * t * t;
        }

        /// <summary>The wall's height left, out of <paramref name="wallHeight"/>, once it has sunk by <paramref name="sink"/>.</summary>
        public static double HeightLeft(double wallHeight, double sink) => wallHeight * (1 - Math.Max(0, Math.Min(1, sink)));
    }
}
