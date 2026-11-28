using System;

namespace CubeHaul.Gameplay.Visual
{
    /// <summary>
    /// The wooden table under the board (Task 18, docs/VISUALS.md): cube-hunt's background is light wood planks running
    /// up the screen. A square, seamlessly tiling texture of <see cref="Planks"/> vertical planks: each a slightly
    /// different warm tan, a darker groove on its left edge with a light lip beside it, and faint grain running along it.
    /// Deterministic (no randomness), engine-free: RGBA bytes, row 0 at the bottom as Unity's Texture2D.
    /// </summary>
    public static class WoodPattern
    {
        public const int Planks = 4;
        /// <summary>The planks' base colors (warm tans, like cube-hunt's table).</summary>
        static readonly (byte r, byte g, byte b)[] Tones = { (0xe0, 0xbf, 0x95), (0xd9, 0xb6, 0x8a), (0xe4, 0xc4, 0x9b), (0xdc, 0xba, 0x8f) };
        static readonly (byte r, byte g, byte b) Groove = (0xb7, 0x8f, 0x62);

        public static byte[] Pixels(int size)
        {
            if (size < Planks * 8 || size % Planks != 0) throw new ArgumentOutOfRangeException(nameof(size), "a multiple of 4, at least 32");
            int plank = size / Planks;
            int groove = Math.Max(1, size / 128);
            var px = new byte[size * size * 4];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    int p = x / plank, inPlank = x % plank;
                    (byte r, byte g, byte b) c = Tones[p];
                    double shade;
                    if (inPlank < groove) shade = -1; // the groove between planks
                    else if (inPlank < 2 * groove) shade = 0.06; // a light lip beside it
                    else
                    {
                        // Grain: soft streaks along the plank, wavy, tiling in y (whole periods over the texture).
                        double u = (inPlank + 7 * p) / (double)plank;
                        double wave = Math.Sin(2 * Math.PI * (y / (double)size * 2 + p * 0.25)) * 0.03;
                        double streak = Math.Sin(2 * Math.PI * (u * 6 + wave));
                        shade = -0.035 * Math.Max(0, streak) * Math.Max(0, streak) + 0.012 * Math.Cos(2 * Math.PI * (y / (double)size * 3 + p));
                    }
                    (byte r, byte g, byte b) o = shade < -0.5 ? Groove : (Mix(c.r, shade), Mix(c.g, shade), Mix(c.b, shade));
                    int i = (y * size + x) * 4;
                    px[i] = o.r;
                    px[i + 1] = o.g;
                    px[i + 2] = o.b;
                    px[i + 3] = 255;
                }
            return px;
        }

        static byte Mix(byte v, double amount) =>
            (byte)Math.Max(0, Math.Min(255, Math.Round(amount < 0 ? v * (1 + amount) : v + (255 - v) * amount)));
    }
}
