using System;
using CubeHaul.Domain;

namespace CubeHaul.Gameplay.Trucks
{
    /// <summary>
    /// How a big truck (Task 48, docs/TRUCKS.md) shows its load: where each cube sits in the bed, how big, the body's size
    /// and the capacity pips over the bed. Pure numbers for the view (TruckVisual, TruckFleetView), so they are tested
    /// without Unity. A truck of one cube looks exactly as before: one cube at the bed's cargo anchor, scale 1, no pips.
    ///
    /// Places are in the single cube's own units, from its center (the model's cargo anchor): x across the truck, y up,
    /// z forward. Cubes rest on the bed floor (half a cube below the anchor), touching, inside the bed (8.8 x 11.4 model
    /// units against a 7-unit cube): two in a row along the bed, a third on top of them, four in a 2 x 2 block.
    /// </summary>
    public static class CargoLook
    {
        /// <summary>The gap between cubes in the bed, as a share of their size.</summary>
        public const double Gap = 0.02;

        /// <summary>Capacity clamped to what a truck can be (1 to GameEngine.MaxCargoCapacity).</summary>
        public static int Clamp(int capacity) => Math.Max(1, Math.Min(GameEngine.MaxCargoCapacity, capacity));

        /// <summary>The truck's size against a classic one: a little bigger per extra cube it hauls.</summary>
        public static double BodyScale(int capacity) => 1 + 0.05 * (Clamp(capacity) - 1);

        /// <summary>A cube's size in the bed against the single cube: they shrink to fit two in a row, or four in a block.</summary>
        public static double Fit(int capacity)
        {
            switch (Clamp(capacity))
            {
                case 1: return 1;
                case 4: return 0.6;
                default: return 0.7;
            }
        }

        /// <summary>
        /// Where the <paramref name="k"/>-th cube loaded (0 first) sits, in single-cube units from the cargo anchor; its
        /// size is <see cref="Fit"/>. The first cubes go on the floor, front first.
        /// </summary>
        public static void Slot(int capacity, int k, out double x, out double y, out double z)
        {
            int c = Clamp(capacity);
            if (k < 0 || k >= c) throw new ArgumentOutOfRangeException(nameof(k));
            double s = Fit(c), step = s * (0.5 + Gap / 2), floor = (s - 1) / 2;
            x = 0;
            y = floor;
            z = 0;
            if (c == 1) return;
            if (c == 4)
            {
                x = (k % 2 == 0 ? -1 : 1) * step;
                z = (k < 2 ? 1 : -1) * step;
                return;
            }
            if (k < 2) z = (k == 0 ? 1 : -1) * step;
            else y = floor + s * (1 + Gap);
        }

        /// <summary>How many capacity pips float over the bed: one per cube it can haul, none for a truck of one cube.</summary>
        public static int PipCount(int capacity) => Clamp(capacity) > 1 ? Clamp(capacity) : 0;

        /// <summary>The <paramref name="k"/>-th pip's place across the truck, model units (the row is centered).</summary>
        public static double PipX(int capacity, int k) => (k - (Clamp(capacity) - 1) / 2.0) * PipSpacing;

        /// <summary>Pips are this far apart and this big, model units, at <see cref="PipHeight"/> over the ground.</summary>
        public const double PipSpacing = 2.8, PipSize = 1.8, PipHeight = 16.5;

        /// <summary>Filled pips: the cubes showing in the bed; the rest are the room left.</summary>
        public static int PipsFilled(TruckMotion m) => m == null ? 0 : Math.Min(PipCount(m.Capacity), m.CargoShown);
    }
}
