using System;

namespace CubeHaul.Gameplay.Visual
{
    /// <summary>What the ground under the board is made of (Task 39, docs/ENVIRONMENTS.md).</summary>
    public enum GroundKind
    {
        /// <summary>cube-hunt's light wooden planks (<see cref="WoodPattern"/>): the default table.</summary>
        Wood,
        /// <summary>A soft, mown lawn: light sage with darker tufts.</summary>
        Grass,
        /// <summary>Square pale slabs with thin grout lines (a pavement, a workshop floor).</summary>
        Tiles,

        // The shelf themes' grounds (GroundPattern.Themes.cs).
        Sand, Snow, Water, Seabed, Moon, Stars, Clouds, Rain, Soil, Meadow, Moss, Turf, Gravel, Cobble, Brick, Asphalt,
        Concrete, Metal, Panels, Circuit, Hex, Cells, Paper, Lined, Triangles, Map, Staves, Parquet, Carpet, Marble, Terrazzo,
        Checker, Stripes, Candy, Foam, Jigsaw, Dots, Zigzag, Waves, Hearts, Confetti, Cracked,

        /// <summary>A clover field under fruit trees.</summary>
        Clover,
        /// <summary>A checked picnic cloth.</summary>
        Gingham,
        /// <summary>Mother's Day's printed carnations and daisies.</summary>
        Posies,
        /// <summary>Father's Day's argyle, as knitted into a sweater.</summary>
        Argyle,
        /// <summary>Street's pavement: pavers laid crosswise in pairs, a yellow guide strip with studs along it.</summary>
        Pavers,
        /// <summary>Commute's station floor: pale slabs with a metro map's lines and stops inlaid.</summary>
        Routes,
        /// <summary>UI Icons' home screen: rows of pale, rounded app tiles with a simple sign on each.</summary>
        Apps,
        /// <summary>Labels' packing room: sheets of pale cardboard, taped, with the signs of a box printed on them.</summary>
        Cardboard,
        /// <summary>Morning's bedroom: a pale patchwork quilt, stitched, with suns, moons and stripes on its patches.</summary>
        Quilt,
        /// <summary>Little Troubles' floor: pale tiles, one mended with a sticking plaster, one cracked, one with a coffee ring.</summary>
        Mended,
        /// <summary>Celebrations' courtyard: a pale kilim, rows of stepped diamonds between bands of little triangles.</summary>
        Kilim,
        /// <summary>The barbershop's floor: pale octagon tiles with small red and blue squares between them, a few snips of hair on top.</summary>
        Octagons,
        /// <summary>The grocery's aisle: pale floor tiles, some with an arrow, a bar code or a price tag laid into them.</summary>
        Aisle,
        /// <summary>The craft room's floor: a knitted throw, stitch by stitch, with bands of hearts, zigzags and dots.</summary>
        Knit,
        /// <summary>The shopping street: warm brick paving laid in a herringbone.</summary>
        Herringbone,
        /// <summary>The market: a sackcloth weave printed with tomatoes, peppers and lemons.</summary>
        Burlap,
        /// <summary>The social feed: rows of pale speech bubbles with hearts, dots and lines of text.</summary>
        Chat,
        /// <summary>The lobby: large pale tiles with a green guide line, arrows and footprints set in.</summary>
        Wayfinding,
        /// <summary>The laundry room: soap suds, bubble against bubble.</summary>
        Suds,
        /// <summary>The tidy home: patterned cement tiles, a flower in each and a star where four meet.</summary>
        Encaustic,
        /// <summary>The weekend: rows of half suns, one behind the other.</summary>
        Sunrise,
        /// <summary>The village yard: four patches, blossom, sun, fallen leaves and snowflakes.</summary>
        Seasons,
        /// <summary>The cafe: a pale cloth with coffee beans and the rings cups leave.</summary>
        Beans,
        /// <summary>The depot: bubble wrap, row by row.</summary>
        Bubblewrap,
        /// <summary>The gym hall: a pale mint floor with the lines of three games.</summary>
        Court,
        /// <summary>The keyboard: staggered rows of pale keys with signs on them.</summary>
        Keycaps,
    }

    /// <summary>
    /// The ground textures of the theme environments (Task 39, docs/ENVIRONMENTS.md): square, seamlessly tiling,
    /// deterministic (no randomness: the same bytes on every device and run), light and quiet so the cream board and its
    /// cubes stay the brightest, most colorful thing on screen. RGBA bytes, row 0 at the bottom as Unity's Texture2D.
    /// Engine-free.
    /// </summary>
    public static partial class GroundPattern
    {
        /// <summary>Slabs across a tile of <see cref="Tiles"/> (the texture repeats every 240 design units: 60-unit slabs).</summary>
        public const int Slabs = 4;

        static readonly (byte r, byte g, byte b) GrassBase = (0xc4, 0xd6, 0xa4), GrassDark = (0xa9, 0xc2, 0x88), GrassLight = (0xd2, 0xe0, 0xb4);
        static readonly (byte r, byte g, byte b) Slab = (0xe2, 0xdf, 0xd8), Grout = (0xbf, 0xbb, 0xb3);

        public static byte[] Pixels(GroundKind kind, int size)
        {
            switch (kind)
            {
                case GroundKind.Wood: return WoodPattern.Pixels(size);
                case GroundKind.Grass: return Grass(size);
                case GroundKind.Tiles: return Tiles(size);
                default: return Themed(kind, size);
            }
        }

        static void Check(int size)
        {
            if (size < 32 || size % Slabs != 0) throw new ArgumentOutOfRangeException(nameof(size), "a multiple of 4, at least 32");
        }

        /// <summary>
        /// Lawn: a base green with soft light and dark mottles made of whole periods of sines over the tile (so it tiles),
        /// and short blade strokes from a hash of the wrapped pixel position.
        /// </summary>
        static byte[] Grass(int size)
        {
            Check(size);
            var px = new byte[size * size * 4];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    double u = x / (double)size, v = y / (double)size;
                    double mottle = 0.5 * Math.Sin(2 * Math.PI * (2 * u + v)) * Math.Cos(2 * Math.PI * (3 * v - u))
                        + 0.5 * Math.Sin(2 * Math.PI * (5 * u)) * Math.Sin(2 * Math.PI * (4 * v + 2 * u));
                    (byte r, byte g, byte b) c = mottle > 0.35 ? Mix(GrassBase, GrassLight, (mottle - 0.35) / 0.65)
                        : mottle < -0.35 ? Mix(GrassBase, GrassDark, (-mottle - 0.35) / 0.65) : GrassBase;
                    // A blade: a short vertical stroke where the hash of its foot (wrapped) is small.
                    for (int k = 0; k < 3; k++)
                        if (Hash(x, Wrap(y - k, size), size) % 61 == 0)
                        {
                            c = Mix(c, GrassDark, 0.55 - 0.15 * k);
                            break;
                        }
                    Put(px, size, x, y, c);
                }
            return px;
        }

        /// <summary>Slabs: <see cref="Slabs"/> by <see cref="Slabs"/> pale squares, each a touch lighter or darker, grout between.</summary>
        static byte[] Tiles(int size)
        {
            Check(size);
            int slab = size / Slabs;
            int grout = Math.Max(1, size / 128);
            var px = new byte[size * size * 4];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    int sx = x / slab, sy = y / slab;
                    (byte r, byte g, byte b) c;
                    if (x % slab < grout || y % slab < grout) c = Grout;
                    else
                    {
                        double tone = ((sx * 3 + sy * 5) % 4 - 1.5) * 0.012;
                        double speck = Hash(x, y, size) % 97 == 0 ? -0.05 : 0;
                        c = Shade(Slab, tone + speck);
                    }
                    Put(px, size, x, y, c);
                }
            return px;
        }

        static int Wrap(int v, int size) => ((v % size) + size) % size;

        static uint Hash(int x, int y, int size)
        {
            unchecked
            {
                uint h = (uint)(Wrap(x, size) * 73856093) ^ (uint)(Wrap(y, size) * 19349663);
                h ^= h >> 13;
                h *= 0x5bd1e995;
                h ^= h >> 15;
                return h;
            }
        }

        static (byte, byte, byte) Mix((byte r, byte g, byte b) a, (byte r, byte g, byte b) b, double t)
        {
            t = Math.Max(0, Math.Min(1, t));
            return (Lerp(a.r, b.r, t), Lerp(a.g, b.g, t), Lerp(a.b, b.b, t));
        }

        static byte Lerp(byte a, byte b, double t) => (byte)Math.Round(a + (b - a) * t);

        static (byte, byte, byte) Shade((byte r, byte g, byte b) c, double amount) => (Sh(c.r, amount), Sh(c.g, amount), Sh(c.b, amount));

        static byte Sh(byte v, double amount) =>
            (byte)Math.Max(0, Math.Min(255, Math.Round(amount < 0 ? v * (1 + amount) : v + (255 - v) * amount)));

        static void Put(byte[] px, int size, int x, int y, (byte r, byte g, byte b) c)
        {
            int i = (y * size + x) * 4;
            px[i] = c.r;
            px[i + 1] = c.g;
            px[i + 2] = c.b;
            px[i + 3] = 255;
        }
    }
}
