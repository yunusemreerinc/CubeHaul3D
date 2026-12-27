using System;

namespace CubeHaul.Gameplay.Visual
{
    /// <summary>
    /// The shelf themes' grounds (docs/ENVIRONMENTS.md §1.3). Each is a function from a point of the 240 x 240 design-unit
    /// tile to a color; everything repeats on whole fractions of 240 or is measured around the tile's edges
    /// (<see cref="Near"/>), so every one tiles without a seam. Pale on purpose: a ground is never the loudest thing on
    /// screen. Engine-free.
    /// </summary>
    public static partial class GroundPattern
    {
        /// <summary>Design units across one repeat (TableView.Repeat).</summary>
        const double Tile = 240;

        delegate (byte r, byte g, byte b) Ink(double x, double y);

        /// <summary>Design units a texel covers: how soft the edges are drawn.</summary>
        [ThreadStatic] static double texel;

        static byte[] Themed(GroundKind kind, int size)
        {
            Check(size);
            texel = Tile / size;
            Ink ink = InkOf(kind);
            var px = new byte[size * size * 4];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                    Put(px, size, x, y, ink((x + 0.5) * texel, (y + 0.5) * texel));
            return px;
        }

        static Ink InkOf(GroundKind kind)
        {
            switch (kind)
            {
                case GroundKind.Sand: return Sand;
                case GroundKind.Snow: return Snow;
                case GroundKind.Water: return Water;
                case GroundKind.Seabed: return Seabed;
                case GroundKind.Moon: return Moon;
                case GroundKind.Stars: return Stars;
                case GroundKind.Clouds: return Clouds;
                case GroundKind.Rain: return Rain;
                case GroundKind.Soil: return Soil;
                case GroundKind.Meadow: return Meadow;
                case GroundKind.Moss: return Moss;
                case GroundKind.Turf: return Turf;
                case GroundKind.Gravel: return Gravel;
                case GroundKind.Cobble: return Cobble;
                case GroundKind.Brick: return Brick;
                case GroundKind.Asphalt: return Asphalt;
                case GroundKind.Concrete: return Concrete;
                case GroundKind.Metal: return Metal;
                case GroundKind.Panels: return Panels;
                case GroundKind.Circuit: return Circuit;
                case GroundKind.Hex: return Hex;
                case GroundKind.Cells: return Cells;
                case GroundKind.Paper: return Paper;
                case GroundKind.Lined: return Lined;
                case GroundKind.Triangles: return Triangles;
                case GroundKind.Map: return Map;
                case GroundKind.Staves: return Staves;
                case GroundKind.Parquet: return Parquet;
                case GroundKind.Carpet: return Carpet;
                case GroundKind.Marble: return Marble;
                case GroundKind.Terrazzo: return Terrazzo;
                case GroundKind.Checker: return Checker;
                case GroundKind.Stripes: return Stripes;
                case GroundKind.Candy: return Candy;
                case GroundKind.Foam: return Foam;
                case GroundKind.Jigsaw: return Jigsaw;
                case GroundKind.Dots: return Dots;
                case GroundKind.Zigzag: return Zigzag;
                case GroundKind.Waves: return Waves;
                case GroundKind.Hearts: return Hearts;
                case GroundKind.Confetti: return Confetti;
                case GroundKind.Cracked: return Cracked;
                case GroundKind.Clover: return Clover;
                case GroundKind.Gingham: return Gingham;
                case GroundKind.Posies: return Posies;
                case GroundKind.Argyle: return Argyle;
                case GroundKind.Pavers: return Pavers;
                case GroundKind.Routes: return Routes;
                case GroundKind.Apps: return Apps;
                case GroundKind.Cardboard: return Cardboard;
                case GroundKind.Quilt: return Quilt;
                case GroundKind.Mended: return Mended;
                case GroundKind.Kilim: return Kilim;
                case GroundKind.Octagons: return Octagons;
                case GroundKind.Aisle: return Aisle;
                case GroundKind.Knit: return Knit;
                case GroundKind.Herringbone: return Herringbone;
                case GroundKind.Burlap: return Burlap;
                case GroundKind.Chat: return Chat;
                case GroundKind.Wayfinding: return Wayfinding;
                case GroundKind.Suds: return Suds;
                case GroundKind.Encaustic: return Encaustic;
                case GroundKind.Sunrise: return Sunrise;
                case GroundKind.Seasons: return Seasons;
                case GroundKind.Beans: return Beans;
                case GroundKind.Bubblewrap: return Bubblewrap;
                case GroundKind.Court: return Court;
                case GroundKind.Keycaps: return Keycaps;
                default: throw new ArgumentOutOfRangeException(nameof(kind));
            }
        }

        // ---- Helpers ----

        static (byte r, byte g, byte b) Rgb(int hex) => ((byte)(hex >> 16), (byte)(hex >> 8), (byte)hex);

        /// <summary>The signed distance a - b around the tile: the shortest way, -120..120.</summary>
        static double Near(double a, double b)
        {
            double d = (a - b) % Tile;
            return d > Tile / 2 ? d - Tile : d < -Tile / 2 ? d + Tile : d;
        }

        /// <summary>How much of a texel lies inside an edge at this signed distance (negative: inside).</summary>
        static double Cover(double distance) => Math.Max(0, Math.Min(1, 0.5 - distance / texel));

        static double Dist(double dx, double dy) => Math.Sqrt(dx * dx + dy * dy);

        /// <summary>A sine of whole periods over the tile.</summary>
        static double Wave(double x, double y, int kx, int ky, double phase = 0) => Math.Sin(2 * Math.PI * ((kx * x + ky * y) / Tile + phase));

        /// <summary>The n-th value 0..1 of cell (i, j) on an n-cell wide tile.</summary>
        static double Rnd(int i, int j, int salt) => (Hash(i * 7 + salt * 31 + 1, j * 13 + salt * 17 + 3, 8192) % 1000) / 1000.0;

        static int Mod(int v, int n) => ((v % n) + n) % n;

        /// <summary>Fine grain: one texel in <paramref name="every"/> a little darker.</summary>
        static double Grain(double x, double y, int every, double amount) =>
            Hash((int)(x / texel), (int)(y / texel), (int)Math.Round(Tile / texel)) % every == 0 ? amount : 0;

        /// <summary>Distances to the nearest and second nearest of n x n scattered points, and the nearest's cell.</summary>
        static (double near, double second, int i, int j) Scatter(double x, double y, int n, int salt)
        {
            double cell = Tile / n;
            int ci = (int)Math.Floor(x / cell), cj = (int)Math.Floor(y / cell);
            double a = double.MaxValue, b = double.MaxValue;
            int ni = 0, nj = 0;
            for (int j = cj - 2; j <= cj + 2; j++)
                for (int i = ci - 2; i <= ci + 2; i++)
                {
                    int wi = Mod(i, n), wj = Mod(j, n);
                    double d = Dist(x - (i + 0.15 + 0.7 * Rnd(wi, wj, salt)) * cell, y - (j + 0.15 + 0.7 * Rnd(wi, wj, salt + 1)) * cell);
                    if (d < a)
                    {
                        b = a;
                        a = d;
                        ni = wi;
                        nj = wj;
                    }
                    else if (d < b) b = d;
                }
            return (a, b, ni, nj);
        }

        /// <summary>Signed distance to a heart about <paramref name="s"/> wide, point down on screen (the tile's y runs up).</summary>
        static double Heart(double dx, double dy, double s)
        {
            double r = s * 0.27, cx = Math.Abs(dx) - r * 0.95;
            double lobes = Dist(cx, dy - r * 0.5) - r;
            double body = Math.Max((Math.Abs(dx) - dy) * 0.7071 - r * 1.32, dy - r * 0.55);
            return Math.Min(lobes, body);
        }

        // ---- Land and water ----

        static (byte, byte, byte) Sand(double x, double y)
        {
            double bend = 0.45 * Wave(x, 0, 2, 0) + 0.25 * Wave(x, 0, 3, 0, 0.3) + 0.2 * Wave(x, y, 1, 1);
            double ripple = Math.Sin(2 * Math.PI * (9 * y / Tile + bend));
            return Shade(Mix(Rgb(0xecdfbf), Rgb(0xdac79e), Math.Max(0, ripple - 0.35) * 1.1), Grain(x, y, 23, -0.05));
        }

        static (byte, byte, byte) Snow(double x, double y)
        {
            double drift = Wave(x, y, 1, 2) * 0.5 + Wave(x, y, 3, -1, 0.2) * 0.35 + Wave(x, y, 2, 3, 0.6) * 0.3;
            (byte, byte, byte) c = Mix(Rgb(0xf3f6fa), Rgb(0xd9e4ef), Math.Max(0, drift));
            (double d, double _, int i, int j) = Scatter(x, y, 9, 5);
            return Mix(c, Rgb(0xffffff), Rnd(i, j, 8) > 0.45 ? Cover(d - 1.4) : 0);
        }

        static (byte, byte, byte) Water(double x, double y)
        {
            (byte, byte, byte) c = Mix(Rgb(0xa8d2e6), Rgb(0x9bc8df), 0.5 + 0.5 * Wave(x, y, 1, 2) * Wave(x, y, 2, -1));
            int row = (int)Math.Floor(y / 20);
            for (int k = row - 1; k <= row + 1; k++)
            {
                int r = Mod(k, 12);
                double line = (k + 0.5) * 20 + 2.6 * Wave(x, 0, 6, 0, Rnd(r, 1, 3));
                double part = Wave(x, 0, 2, 0, Rnd(r, 2, 3)) - 0.25;
                if (part > 0) c = Mix(c, Rgb(0xd9eef7), Cover(Math.Abs(y - line) - 1.5 * Math.Min(1, part * 3)));
            }
            return c;
        }

        static (byte, byte, byte) Seabed(double x, double y)
        {
            double wx = x + 5 * Wave(x, y, 1, 2), wy = y + 5 * Wave(x, y, 2, -1, 0.3);
            (double a, double b, int _, int __) = Scatter(wx, wy, 6, 11);
            (byte, byte, byte) c = Mix(Rgb(0xb4dcd8), Rgb(0xc9e2cf), 0.5 + 0.5 * Wave(x, y, 1, -1));
            return Shade(Mix(c, Rgb(0xe4f6f0), 0.9 * Math.Max(0, 1 - (b - a) / 5)), Grain(x, y, 31, -0.04));
        }

        static (byte, byte, byte) Moon(double x, double y)
        {
            (byte, byte, byte) c = Mix(Rgb(0xdcdae3), Rgb(0xcfcdd9), 0.5 + 0.5 * Wave(x, y, 2, 1) * Wave(x, y, 1, -2));
            for (int j = 0; j < 4; j++)
                for (int i = 0; i < 4; i++)
                {
                    double r = 5 + 15 * Rnd(i, j, 21) * Rnd(j, i, 22);
                    double dx = Near(x, (i + 0.2 + 0.6 * Rnd(i, j, 23)) * 60), dy = Near(y, (j + 0.2 + 0.6 * Rnd(i, j, 24)) * 60);
                    if (Math.Abs(dx) > r + 4 || Math.Abs(dy) > r + 4) continue;
                    double d = Dist(dx, dy);
                    c = Mix(c, Rgb(0xecebf2), Cover(d - r - 2));
                    c = Mix(c, Rgb(0xbdbac9), Cover(d - r));
                    c = Mix(c, Rgb(0xcbc8d6), Cover(Dist(dx + r * 0.12, dy + r * 0.18) - r * 0.84));
                }
            return Shade(c, Grain(x, y, 37, -0.05));
        }

        static (byte, byte, byte) Stars(double x, double y)
        {
            double cloud = 0.5 * Wave(x, y, 1, 1) + 0.35 * Wave(x, y, 2, -1, 0.4) + 0.25 * Wave(x, y, 3, 2, 0.7);
            (byte, byte, byte) c = Mix(Rgb(0xbfc2e4), cloud > 0 ? Rgb(0xd6c5ea) : Rgb(0xaeb8de), Math.Abs(cloud));
            for (int j = 0; j < 7; j++)
                for (int i = 0; i < 7; i++)
                {
                    double cell = Tile / 7, big = Rnd(i, j, 33);
                    double dx = Math.Abs(Near(x, (i + 0.2 + 0.6 * Rnd(i, j, 31)) * cell)), dy = Math.Abs(Near(y, (j + 0.2 + 0.6 * Rnd(i, j, 32)) * cell));
                    if (dx > 9 || dy > 9) continue;
                    // Big ones are four-pointed, the rest are dots.
                    double d = big > 0.72 ? Math.Sqrt(dx) + Math.Sqrt(dy) - 2.7 : Dist(dx, dy) - 0.7 - big;
                    c = Mix(c, big > 0.72 ? Rgb(0xfdf4cf) : Rgb(0xf3f1fb), Cover(d));
                }
            return c;
        }

        static (byte, byte, byte) Clouds(double x, double y)
        {
            (byte, byte, byte) c = Mix(Rgb(0xb9daf0), Rgb(0xc9e3f4), 0.5 + 0.5 * Wave(x, y, 1, 1));
            double d = double.MaxValue, low = double.MaxValue;
            for (int k = 0; k < 6; k++)
            {
                double s = 0.65 + 0.5 * Rnd(k, 3, 41);
                double dx = Near(x, (k % 2 * 120 + 30 + 60 * Rnd(k, 1, 41))) / s, dy = Near(y, k * 40 + 14 * Rnd(k, 2, 41)) / s;
                double puff = Math.Min(Math.Min(Dist(dx + 16, dy) - 9, Dist(dx - 15, dy) - 10), Math.Min(Dist(dx + 4, dy - 6) - 13, Dist(dx - 7, dy - 3) - 11));
                puff = Math.Max(puff, -8 - dy) * s;
                d = Math.Min(d, puff);
                low = Math.Min(low, Math.Max(puff, (dy + 3) * s));
            }
            c = Mix(c, Rgb(0xf7fafd), Cover(d));
            return Mix(c, Rgb(0xe2ecf5), Cover(low));
        }

        static (byte, byte, byte) Rain(double x, double y)
        {
            (byte, byte, byte) c = Mix(Rgb(0xcfdbe6), Rgb(0xdbe4ec), 0.5 + 0.5 * Wave(x, y, 1, 2));
            for (int j = 0; j < 4; j++)
                for (int i = 0; i < 4; i++)
                {
                    double dx = Near(x, (i + 0.25 + 0.5 * Rnd(i, j, 51)) * 60), dy = Near(y, (j + 0.25 + 0.5 * Rnd(i, j, 52)) * 60) * 1.35;
                    if (Math.Abs(dx) > 26 || Math.Abs(dy) > 26) continue;
                    double d = Dist(dx, dy);
                    double r = 8 + 14 * Rnd(i, j, 53);
                    c = Mix(c, Rgb(0xf2f7fa), Cover(Math.Abs(d - r) - 0.8));
                    c = Mix(c, Rgb(0xb4c7d8), Cover(Math.Abs(d - r * 0.55) - 0.8));
                    c = Mix(c, Rgb(0xa9bfd3), Cover(d - 1.6));
                }
            return c;
        }

        static (byte, byte, byte) Soil(double x, double y)
        {
            double row = Math.Cos(2 * Math.PI * 4 * y / Tile + 0.35 * Wave(x, 0, 3, 0));
            (byte, byte, byte) c = Mix(Rgb(0xd9c2a3), row > 0 ? Rgb(0xe5d3b8) : Rgb(0xc4a886), Math.Abs(row));
            // Seedlings along the ridges.
            double dx = Math.Abs(Near(x, Math.Round((x - 12) / 24) * 24 + 12)), dy = Near(y, Math.Round(y / 60) * 60);
            double leaf = Dist((dx - 2.6) / 2.6, (dy - dx * 0.5) / 1.5) - 1;
            return Shade(Mix(c, Rgb(0xa4bf82), Cover(leaf * 1.6)), Grain(x, y, 17, -0.07));
        }

        static (byte, byte, byte) Lawn(double x, double y)
        {
            double mottle = 0.5 * Wave(x, y, 2, 1) * Wave(x, y, -1, 3, 0.25) + 0.5 * Wave(x, y, 5, 0) * Wave(x, y, 2, 4);
            return Mix(GrassBase, mottle > 0 ? GrassLight : GrassDark, Math.Abs(mottle));
        }

        static (byte, byte, byte) Meadow(double x, double y)
        {
            (byte, byte, byte) c = Lawn(x, y);
            for (int j = 0; j < 6; j++)
                for (int i = 0; i < 6; i++)
                {
                    double dx = Near(x, (i + 0.2 + 0.6 * Rnd(i, j, 61)) * 40), dy = Near(y, (j + 0.2 + 0.6 * Rnd(i, j, 62)) * 40), kind = Rnd(i, j, 63);
                    if (Math.Abs(dx) > 6 || Math.Abs(dy) > 6) continue;
                    double d = Dist(dx, dy), petals = d - 3 - 1.1 * Math.Cos(5 * Math.Atan2(dy, dx));
                    c = Mix(c, kind < 0.35 ? Rgb(0xf6f1e8) : kind < 0.65 ? Rgb(0xf0c3cf) : kind < 0.85 ? Rgb(0xd3c4e8) : Rgb(0xf2e0a0), Cover(petals));
                    c = Mix(c, Rgb(0xe9cd7c), Cover(d - 1.3));
                }
            return c;
        }

        static (byte, byte, byte) Clover(double x, double y)
        {
            (byte, byte, byte) c = Mix(Rgb(0xd0dfae), Rgb(0xc3d79f), 0.5 + 0.5 * Wave(x, y, 1, 1) * Wave(x, y, 1, -2, 0.2));
            // A clover reaches less than a cell: only the nine cells around the point can show here.
            for (int cj = (int)(y / 30) - 1, lastJ = cj + 2; cj <= lastJ; cj++)
                for (int ci = (int)(x / 30) - 1, lastI = ci + 2; ci <= lastI; ci++)
                {
                    int i = Mod(ci, 8), j = Mod(cj, 8);
                    double dx = Near(x, (i + 0.15 + 0.7 * Rnd(i, j, 201)) * 30), dy = Near(y, (j + 0.15 + 0.7 * Rnd(i, j, 202)) * 30), kind = Rnd(i, j, 203);
                    double r = 5 + 2.4 * Rnd(i, j, 204);
                    if (Math.Abs(dx) > r + 4 || Math.Abs(dy) > r + 4) continue;
                    double turn = Rnd(i, j, 205) * 2 * Math.PI, leaves = double.MaxValue, veins = double.MaxValue;
                    for (int k = 0; k < 3; k++)
                    {
                        double a = turn + k * 2 * Math.PI / 3, u = dx * Math.Cos(a) + dy * Math.Sin(a), v = dy * Math.Cos(a) - dx * Math.Sin(a);
                        // A leaflet is a heart with its point at the stem; its pale mark crosses the middle.
                        leaves = Math.Min(leaves, Math.Min(Dist(u - r * 0.62, v - r * 0.24), Dist(u - r * 0.62, v + r * 0.24)) - r * 0.36);
                        if (u > 0) veins = Math.Min(veins, Math.Abs(u - r * 0.5 + 0.5 * Math.Abs(v)) - 0.45);
                    }
                    if (kind > 0.86)
                    {
                        // Now and then a flower: a round pale head.
                        c = Mix(c, Rgb(0xf5efe6), Cover(Dist(dx, dy) - 3.6 - 0.5 * Math.Cos(9 * Math.Atan2(dy, dx))));
                        c = Mix(c, Rgb(0xf0ccd3), Cover(Dist(dx, dy) - 1.8));
                        continue;
                    }
                    c = Mix(c, kind < 0.4 ? Rgb(0xaccb8d) : Rgb(0xb8d397), Cover(leaves));
                    c = Mix(c, Rgb(0xd6e5ba), Cover(Math.Max(leaves + 0.8, veins)));
                }
            return c;
        }

        static (byte, byte, byte) Moss(double x, double y)
        {
            (double a, double b, int i, int j) = Scatter(x + 4 * Wave(x, y, 2, 3), y + 4 * Wave(x, y, 3, -2), 8, 71);
            (byte, byte, byte) c = Mix(Rgb(0xb5d0bb), Rgb(0xc8dcc0), Rnd(i, j, 72));
            c = Mix(c, Rgb(0x9dbfac), 0.7 * Math.Max(0, 1 - (b - a) / 4));
            return Mix(c, Rgb(0xf2f3da), Rnd(i, j, 73) > 0.6 ? 0.9 * Cover(Math.Sqrt(Math.Abs(Near(x, i * 30 + 15))) + Math.Sqrt(Math.Abs(Near(y, j * 30 + 15))) - 2.1) : 0);
        }

        static (byte, byte, byte) Turf(double x, double y)
        {
            bool dark = (int)(x / 30) % 2 == 0;
            (byte, byte, byte) c = dark ? Rgb(0xb9d3a0) : Rgb(0xcfe2b6);
            return Shade(c, Grain(x, y, 11, dark ? -0.05 : -0.04));
        }

        static (byte, byte, byte) Gravel(double x, double y)
        {
            (double a, double b, int i, int j) = Scatter(x, y, 17, 81);
            double tone = Rnd(i, j, 82);
            (byte, byte, byte) stone = Mix(Rgb(0xd9d4ca), tone > 0.75 ? Rgb(0xc9b9a4) : Rgb(0xe9e6df), tone);
            return Mix(Rgb(0xb3ada2), Shade(stone, -0.012 * a), Math.Min(1, (b - a) / 2.2));
        }

        static (byte, byte, byte) Cobble(double x, double y)
        {
            int row = (int)(y / 24);
            double sx = (x + (row % 2) * 15) % Tile;
            int col = (int)(sx / 30);
            double dx = Math.Abs(sx - (col + 0.5) * 30), dy = Math.Abs(y - (row + 0.5) * 24);
            double d = Dist(Math.Max(0, dx - 7), Math.Max(0, dy - 4)) - 6.4;
            (byte, byte, byte) stone = Mix(Rgb(0xd6d1c9), Rgb(0xe6e2db), Rnd(col, row, 91));
            return Shade(Mix(Rgb(0xb8b2a9), stone, Cover(d)), Grain(x, y, 41, -0.05) + (d < 0 ? 0.004 * -d : 0));
        }

        static (byte, byte, byte) Brick(double x, double y)
        {
            int row = (int)(y / 20);
            double sx = (x + (row % 2) * 24) % Tile;
            int col = (int)(sx / 48);
            double joint = Math.Min(Math.Min(sx - col * 48, (col + 1) * 48 - sx), Math.Min(y - row * 20, (row + 1) * 20 - y));
            (byte, byte, byte) brick = Mix(Rgb(0xdcb5a0), Rgb(0xe8c8b4), Rnd(col, row, 95));
            return Mix(Rgb(0xefe5da), Shade(brick, Grain(x, y, 29, -0.05)), Cover(1.2 - joint));
        }

        // ---- Streets, halls and machines ----

        static (byte, byte, byte) Asphalt(double x, double y)
        {
            double worn = 0.5 + 0.5 * Wave(x, y, 1, 1) * Wave(x, y, 2, -1);
            return Shade(Mix(Rgb(0xc6c8cd), Rgb(0xd2d3d6), worn), Grain(x, y, 5, -0.05) + Grain(x + 7, y + 3, 7, 0.16));
        }

        static (byte, byte, byte) Concrete(double x, double y)
        {
            int i = (int)(x / 120), j = (int)(y / 120);
            double ex = Math.Min(x - i * 120, (i + 1) * 120 - x), ey = Math.Min(y - j * 120, (j + 1) * 120 - y), edge = Math.Min(ex, ey);
            double stain = Wave(x, y, 2, 3) * Wave(x, y, 3, -1, 0.2);
            (byte, byte, byte) c = Shade(Mix(Rgb(0xdbd9d3), Rgb(0xcfccc5), 0.5 + 0.5 * stain), ((i + j) % 2) * 0.12);
            c = Mix(c, Rgb(0xb1ada5), Cover(Dist(ex - 14, ey - 14) - 2.2));
            return Shade(Mix(c, Rgb(0xa9a59c), Cover(edge - 1)), Grain(x, y, 19, -0.04));
        }

        static (byte, byte, byte) Metal(double x, double y)
        {
            int i = (int)(x / 80), j = (int)(y / 80);
            double ex = Math.Min(x - i * 80, (i + 1) * 80 - x), ey = Math.Min(y - j * 80, (j + 1) * 80 - y), edge = Math.Min(ex, ey);
            (byte, byte, byte) c = Shade(Rgb(0xd2d8df), 0.025 * Wave(0, y, 0, 40) + ((i + 2 * j) % 3) * 0.07);
            // A tread of short slanted bars inside every other plate.
            if ((i + j) % 2 == 0 && edge > 13)
            {
                double u = (x + y) % 20, v = (x - y + Tile) % 20;
                bool flip = ((int)((x + y) / 20) + (int)((x - y + Tile) / 20)) % 2 == 0;
                double bar = flip ? Dist(Math.Max(0, Math.Abs(u - 10) - 5), v - 10) : Dist(Math.Max(0, Math.Abs(v - 10) - 5), u - 10);
                c = Mix(c, Rgb(0xe9edf1), Cover(bar - 1.8));
            }
            double rivet = Dist(ex - 6.5, ey - 6.5);
            c = Mix(c, Rgb(0xaab3bd), Cover(rivet - 2.4));
            c = Mix(c, Rgb(0xe9edf1), Cover(rivet - 1.4));
            return Mix(c, Rgb(0xa7b0ba), Cover(edge - 0.9));
        }

        static (byte, byte, byte) Panels(double x, double y)
        {
            int row = (int)(y / 60);
            double sx = (x + (row % 2) * 60) % Tile;
            int col = (int)(sx / 120);
            double ex = Math.Min(sx - col * 120, (col + 1) * 120 - sx), ey = Math.Min(y - row * 60, (row + 1) * 60 - y);
            double edge = Math.Min(Math.Min(ex, ey), (ex + ey - 12) * 0.7071);
            (byte, byte, byte) c = Mix(Rgb(0xe2e6f0), Rgb(0xd5daea), Rnd(col, row, 101));
            c = Mix(c, Rgb(0xc3cade), Cover(Math.Abs(edge - 7) - 0.7));
            c = Mix(c, Rgb(0xb0b8d2), Cover(edge - 1.2));
            double lamp = Math.Max(Math.Abs(ex - 22) - 5, Math.Abs(ey - 14) - 1.2);
            return Mix(c, (row + col) % 2 == 0 ? Rgb(0xa8d8e2) : Rgb(0xefc9a6), Cover(lamp));
        }

        static (byte, byte, byte) Circuit(double x, double y)
        {
            (byte, byte, byte) c = Shade(Rgb(0xcbe3cb), 0.1 * Wave(x, y, 1, 1));
            for (int k = 0; k < 12; k++)
            {
                if (Math.Abs(Near(y, k * 20 + 10)) > 16) continue;
                // A trace runs across with two 45 degree jogs, there and back.
                double from = 20 + 90 * Rnd(k, 1, 111), to = from + 30 + 70 * Rnd(k, 2, 111), step = k % 3 == 1 ? 10 : -10;
                double jog = Math.Max(0, Math.Min(1, (x - from) / 10)) - Math.Max(0, Math.Min(1, (x - to) / 10));
                double dy = Near(y, k * 20 + 10 + step * jog);
                c = Mix(c, Rgb(0xa3c9a8), Cover(Math.Abs(dy) - 1.1));
                double via = Dist(Near(x, to + 25), Near(y, k * 20 + 10));
                c = Mix(c, Rgb(0xdcc68c), Cover(via - 3.6));
                c = Mix(c, Rgb(0xeef4e8), Cover(via - 1.6));
            }
            for (int k = 0; k < 3; k++)
            {
                double dx = Math.Abs(Near(x, 40 + 80 * k)), dy = Math.Abs(Near(y, 50 + 80 * ((k * 2) % 3)));
                double pin = Math.Max(Math.Abs(dy - 11.5) - 2.5, Math.Max(dx - 11, Math.Abs(dx % 5 - 2.5) - 1));
                c = Mix(c, Rgb(0xc7cbc6), Cover(pin));
                c = Mix(c, Rgb(0x9fb5a6), Cover(Math.Max(dx - 13, dy - 9)));
            }
            return c;
        }

        static (byte, byte, byte) Hex(double x, double y)
        {
            double a = double.MaxValue, b = double.MaxValue;
            int ni = 0, nj = 0, row = (int)Math.Floor(y / 24);
            for (int j = row - 1; j <= row + 2; j++)
                for (int i = -1; i <= 1; i++)
                {
                    double off = Mod(j, 2) * 15;
                    int col = (int)Math.Round((x - off) / 30) + i;
                    double d = Dist(x - col * 30 - off, (y - j * 24) * 1.08);
                    if (d < a)
                    {
                        b = a;
                        a = d;
                        ni = Mod(col, 8);
                        nj = Mod(j, 10);
                    }
                    else if (d < b) b = d;
                }
            (byte, byte, byte) c = Mix(Rgb(0xe3e9ee), Rgb(0xd3dde6), Rnd(ni, nj, 121) > 0.7 ? 1 : 0.15);
            return Mix(c, Rgb(0xb4c3d1), Cover((b - a) / 2 - 1));
        }

        static (byte, byte, byte) Cells(double x, double y)
        {
            double wx = x + 3 * Wave(x, y, 2, 3), wy = y + 3 * Wave(x, y, 3, -2);
            (double a, double b, int i, int j) = Scatter(wx, wy, 5, 131);
            (byte, byte, byte) c = Mix(Rgb(0xf3d3d9), Rgb(0xeedbe6), Rnd(i, j, 132));
            c = Mix(c, Rgb(0xdfa9b8), Cover(a - 8));
            c = Mix(c, Rgb(0xcf93a8), Cover(a - 3.4));
            c = Mix(c, Rgb(0xe2b3c1), Cover((b - a) / 2 - 2.6));
            return Mix(c, Rgb(0xfaeef0), Cover((b - a) / 2 - 1.2));
        }

        // ---- Paper ----

        static (byte, byte, byte) Paper(double x, double y)
        {
            double Line(double v, double every) => Math.Abs((v + every / 2) % every - every / 2);
            double ox = x + 6, oy = y + 6;
            (byte, byte, byte) c = Mix(Rgb(0xf5f3ea), Rgb(0xc9dbe6), 0.8 * Cover(Math.Min(Line(ox, 12), Line(oy, 12)) - 0.45));
            return Mix(c, Rgb(0xa9c4d6), Cover(Math.Min(Line(ox, 60), Line(oy, 60)) - 0.7));
        }

        static (byte, byte, byte) Lined(double x, double y)
        {
            double line = Math.Abs((y % 20) - 10);
            (byte, byte, byte) c = Mix(Shade(Rgb(0xf7f3e6), Grain(x, y, 43, -0.03)), Rgb(0xb5cde0), Cover(line - 0.6));
            c = Mix(c, Rgb(0xe3a7a4), Cover(Math.Abs(x - 36) - 0.8));
            // The binder's holes.
            return Mix(c, Rgb(0xcfc8b8), Cover(Dist(x - 16, (y % 80) - 40) - 4.5));
        }

        static (byte, byte, byte) Triangles(double x, double y)
        {
            double v = y / 40, u = x / 48 - v / 2;
            int i = (int)Math.Floor(u), j = (int)Math.Floor(v);
            double fu = u - i, fv = v - j;
            bool up = fu + fv < 1;
            // Row j is j / 2 cells along: six rows make three whole cells, so the tile closes.
            int k = Mod(i + j / 2 + (j % 2) * 7, 5) * 2 + (up ? 0 : 1);
            int[] inks = { 0xf0dbe2, 0xe6e4f2, 0xf5ecd8, 0xdcebec, 0xf3e4ea, 0xdfe6f3, 0xf7e6da, 0xe4efe2, 0xefe3f0, 0xf6f0e2 };
            double edge = Math.Min(Math.Min(fu, fv), Math.Abs(1 - fu - fv)) * 36;
            return Mix(Rgb(inks[k]), Rgb(0xfdfbf8), Cover(edge - 0.9));
        }

        static (byte, byte, byte) Map(double x, double y)
        {
            double h = 0.5 * Wave(x, y, 1, 1, 0.1) + 0.4 * Wave(x, y, 2, -1, 0.35) + 0.22 * Wave(x, y, 3, 2, 0.6) + 0.12 * Wave(x, y, -5, 4);
            (byte, byte, byte) c = h > 0.22 ? Mix(Rgb(0xe6e2c0), Rgb(0xcfdcae), (h - 0.22) * 1.5) : Mix(Rgb(0xc3dfec), Rgb(0xabd0e4), Math.Min(1, (0.22 - h) * 1.1));
            c = Mix(c, Rgb(0xf6f3e2), Cover(Math.Abs(h - 0.22) * 40 - 1.2));
            double ring = Math.Abs((h + 2) % 0.2 - 0.1) * 40;
            if (h > 0.3 || h < 0.1) c = Mix(c, h > 0.22 ? Rgb(0xbfc89a) : Rgb(0xd3e8f1), 0.7 * Cover(ring - 0.45));
            double grid = Math.Min(Math.Abs((x % 60) - 30), Math.Abs((y % 60) - 30));
            return Mix(c, Rgb(0xf7f5ea), 0.55 * Cover(grid - 0.5));
        }

        static (byte, byte, byte) Staves(double x, double y)
        {
            int staff = (int)(y / 80);
            double v = y - staff * 80;
            (byte, byte, byte) c = Shade(Rgb(0xf4ecdc), Grain(x, y, 47, -0.03));
            if (v > 14 && v < 58) c = Mix(c, Rgb(0xc3b4a4), Cover(Math.Abs((v - 16 + 5) % 10 - 5) - 0.5));
            for (int k = 0; k < 6; k++)
            {
                double nx = k * 40 + 14 + 12 * Rnd(k, staff, 141), ny = 16 + 5 * (int)(1 + 6 * Rnd(k, staff, 142));
                double dx = Near(x, nx), dy = v - ny;
                double head = Dist(dx * 0.94 + dy * 0.34, (dy * 0.94 - dx * 0.34) * 1.5) - 4.6;
                double stem = Math.Max(Math.Abs(dx - 3.7) - 0.6, Math.Abs(dy - 10) - 10);
                double flag = Math.Max(Math.Abs(dx - 6.2 - (20 - dy) * 0.25) - 1.3, Math.Abs(dy - 16.5) - 3.5);
                c = Mix(c, Rgb(0xa596ad), Cover(Math.Min(Math.Min(head, stem), k % 2 == 0 ? flag : 9)));
            }
            return c;
        }

        // ---- Floors ----

        static (byte, byte, byte) Parquet(double x, double y)
        {
            int i = (int)(x / 40), j = (int)(y / 40);
            bool across = (i + j) % 2 == 0;
            double u = across ? x - i * 40 : y - j * 40, v = across ? y - j * 40 : x - i * 40;
            int strip = (int)(v / 10);
            double joint = Math.Min(Math.Min(v - strip * 10, (strip + 1) * 10 - v), Math.Min(u, 40 - u));
            double grain = 0.02 * Math.Sin(v * 4 + Math.Sin(u * 0.15 + strip) * 2);
            (byte, byte, byte) c = Mix(Rgb(0xdcc19c), Rgb(0xe8d3b3), Rnd(i * 4 + strip, j, 151));
            return Mix(Shade(c, grain), Rgb(0xbd9d76), 0.8 * Cover(joint - 0.45));
        }

        static (byte, byte, byte) Carpet(double x, double y)
        {
            double weave = 0.018 * Math.Sin(2 * Math.PI * 60 * x / Tile) * Math.Sin(2 * Math.PI * 60 * y / Tile);
            double cx = Math.Abs(x % 60 - 30), cy = Math.Abs(y % 60 - 30), lattice = Math.Abs(cx + cy - 30) * 0.7071;
            (byte, byte, byte) c = Mix(Rgb(0xe6dad3), Rgb(0xdacac3), cx + cy < 30 ? 1 : 0);
            c = Mix(c, Rgb(0xf3ebdf), Cover(lattice - 1.3));
            double a = Math.Atan2(cy, cx), r = Dist(cx, cy);
            c = Mix(c, Rgb(0xefe4d6), Cover(r - 9 - 4 * Math.Cos(4 * a)));
            c = Mix(c, Rgb(0xcbb5ad), Cover(r - 3.2));
            // The same rosette, smaller, where the lattice crosses.
            double qx = 30 - cx, qy = 30 - cy, q = Dist(qx, qy);
            return Shade(Mix(c, Rgb(0xcbb5ad), Cover(q - 4 - 1.6 * Math.Cos(4 * Math.Atan2(qy, qx)))), weave);
        }

        static (byte, byte, byte) Marble(double x, double y)
        {
            double t = 0.35 * Wave(x, y, 2, 1) + 0.22 * Wave(x, y, -1, 3, 0.3) + 0.14 * Wave(x, y, 5, 2, 0.6) + 0.07 * Wave(x, y, -7, 6);
            double vein = Math.Abs(Math.Sin(Math.PI * ((2 * x + 2 * y) / Tile + t))), thin = Math.Abs(Math.Sin(Math.PI * ((-2 * x + 4 * y) / Tile + 1.7 * t)));
            (byte, byte, byte) c = Mix(Rgb(0xf1efec), Rgb(0xe3e0e0), 0.5 + 0.5 * Wave(x, y, 1, -1));
            c = Mix(c, Rgb(0xc3bfc4), 0.75 * Math.Max(0, 1 - vein * 9));
            c = Mix(c, Rgb(0xd6c7b0), 0.7 * Math.Max(0, 1 - thin * 16));
            double slab = Math.Min(Math.Abs(x % 120 - 60), Math.Abs(y % 120 - 60));
            return Mix(c, Rgb(0xcfcaca), Cover(slab - 0.6));
        }

        static (byte, byte, byte) Terrazzo(double x, double y)
        {
            int[] chips = { 0xb7cbdc, 0xe4c1ac, 0xc7c3bd, 0xd9cda6, 0xa9bfc6, 0xf9f8f4 };
            (double d, double b, int i, int j) = Scatter(x, y, 14, 161);
            double a = Math.PI * Rnd(i, j, 162), cx = (i + 0.15 + 0.7 * Rnd(i, j, 161)) * Tile / 14, cy = (j + 0.15 + 0.7 * Rnd(i, j, 162)) * Tile / 14;
            double dx = Near(x, cx), dy = Near(y, cy), u = Math.Abs(dx * Math.Cos(a) + dy * Math.Sin(a)), v = Math.Abs(dy * Math.Cos(a) - dx * Math.Sin(a));
            double size = 2 + 3.2 * Rnd(i, j, 163);
            double chip = Math.Max(Math.Max(u - size, v - size * 0.65), (u + v) * 0.7071 - size * 0.95);
            chip = Math.Max(chip, (d - b) / 2 + 0.8);
            return Mix(Rgb(0xebe8e2), Rgb(chips[(int)(Rnd(i, j, 164) * 5.99)]), Cover(chip));
        }

        static (byte, byte, byte) Checker(double x, double y)
        {
            int i = (int)(x / 30), j = (int)(y / 30);
            double edge = Math.Min(Math.Min(x - i * 30, (i + 1) * 30 - x), Math.Min(y - j * 30, (j + 1) * 30 - y));
            return Mix((i + j) % 2 == 0 ? Rgb(0xf4efe4) : Rgb(0xcdddd6), Rgb(0xe3e0d6), Cover(edge - 0.5));
        }

        static (byte, byte, byte) Gingham(double x, double y)
        {
            // Woven bands both ways: pale where none passes, half where one does, full where two cross.
            double band(double v)
            {
                double at = v % 40, edge = Math.Min(Math.Abs(at - 20), Math.Min(at, 40 - at));
                return at < 20 ? Cover(-edge) : 1 - Cover(-edge);
            }
            double across = band(x), up = band(y), thread = ((int)(x / texel) + (int)(y / texel)) % 2 == 0 ? 0.03 : -0.03;
            return Mix(Rgb(0xfbf5ea), Rgb(0xe9ab9d), Math.Max(0, 0.34 * (across + up) + (across + up > 0.5 ? thread : 0)));
        }

        static (byte, byte, byte) Stripes(double x, double y)
        {
            // The seventies' wallpaper: four bands bending around each other.
            double v = (y + 14 * Wave(x, 0, 2, 0) + Tile) % 120;
            int[] bands = { 0xf3e8d2, 0xeccba6, 0xe9d9a4, 0xb9d6cf };
            int k = v < 48 ? 0 : 1 + (int)((v - 48) / 24);
            double edge = k == 0 ? Math.Min(v, 48 - v) : Math.Min((v - 48) % 24, 24 - (v - 48) % 24);
            return Mix(Rgb(bands[k]), Rgb(0xfaf4e6), Cover(edge - 1));
        }

        static (byte, byte, byte) Candy(double x, double y)
        {
            double v = (x + y) % 40, edge = Math.Min(Math.Abs(v - 20), Math.Min(v, 40 - v)) * 0.7071;
            (byte, byte, byte) c = v < 20 ? Rgb(0xf0cfe3) : Rgb(0xf8f0f4);
            c = Mix(c, Rgb(0xe6d5a6), Cover(Math.Abs(edge - 3) - 0.5));
            return c;
        }

        /// <summary>Signed distance into the interlocking piece that owns the point, on a grid of <paramref name="n"/> pieces.</summary>
        static (int i, int j, double edge) Piece(double x, double y, int n)
        {
            double cell = Tile / n, knob = cell * 0.13;
            int i = (int)(x / cell), j = (int)(y / cell);
            double edge = Math.Min(Math.Min(x - i * cell, (i + 1) * cell - x), Math.Min(y - j * cell, (j + 1) * cell - y));
            for (int side = 0; side < 4; side++)
            {
                // The knob on the edge between this cell and its neighbor: which of the two it belongs to is the edge's own.
                int di = side == 0 ? -1 : side == 1 ? 1 : 0, dj = side == 2 ? -1 : side == 3 ? 1 : 0;
                int ei = Mod(side == 1 ? i + 1 : i, n), ej = Mod(side == 3 ? j + 1 : j, n);
                bool forward = Rnd(ei, ej, side < 2 ? 171 : 172) > 0.5, mine = forward == (side == 1 || side == 3);
                double cx = (i + 0.5 + di * 0.5) * cell, cy = (j + 0.5 + dj * 0.5) * cell, into = (mine ? 1 : -1) * knob * 0.75;
                double d = Dist(x - cx - di * into, y - cy - dj * into) - knob;
                if (!mine && d < 0) return (Mod(i + di, n), Mod(j + dj, n), -d);
                if (!mine) edge = Math.Min(edge, d);
                else if (d < 0) edge = Math.Max(edge, -d);
            }
            return (i, j, edge);
        }

        static (byte, byte, byte) Foam(double x, double y)
        {
            int[] mats = { 0xf2d2c8, 0xf4e6bd, 0xcfe3cd, 0xcbdcef };
            (int i, int j, double edge) = Piece(x, y, 4);
            (byte, byte, byte) c = Shade(Rgb(mats[(i + 2 * j) % 4]), Grain(x, y, 13, 0.18));
            return Mix(c, Rgb(0xfbf8f2), Cover(edge - 0.8));
        }

        static (byte, byte, byte) Jigsaw(double x, double y)
        {
            (int i, int j, double edge) = Piece(x, y, 6);
            (byte, byte, byte) c = Mix(Rgb(0xe9e2f2), Rgb(0xf5eef0), Rnd(i, j, 175));
            if (Rnd(i, j, 176) > 0.86) c = Rgb(0xd9cdec);
            c = Mix(c, Rgb(0xfdfbfd), Cover(edge - 2));
            return Mix(c, Rgb(0xbfb2d0), Cover(edge - 0.8));
        }

        // ---- Party papers ----

        static (byte, byte, byte) Dots(double x, double y)
        {
            int row = (int)(y / 20);
            double sx = (x + (row % 2) * 20) % 40;
            return Mix(Rgb(0xf6ecd2), (row / 2) % 2 == 0 ? Rgb(0xefd694) : Rgb(0xfdf8ea), Cover(Dist(sx - 20, y - (row + 0.5) * 20) - 5.6));
        }

        static (byte, byte, byte) Zigzag(double x, double y)
        {
            double v = (y + Math.Abs(x % 30 - 15) + Tile) % 40, edge = Math.Min(Math.Abs(v - 20), Math.Min(v, 40 - v)) * 0.7071;
            (byte, byte, byte) c = Mix(v < 20 ? Rgb(0xdde9bd) : Rgb(0xe9d9ee), Rgb(0xfaf8f0), Cover(edge - 1.4));
            return c;
        }

        static (byte, byte, byte) Waves(double x, double y)
        {
            // Overlapping fans, each a wave going out: the lowest row on screen lies on top.
            int row = (int)Math.Floor(y / 20);
            for (int k = row - 1; k <= row; k++)
            {
                double off = Mod(k, 2) * 30, dx = Math.Abs(((x + off) % 60) - 30), d = Dist(dx, y - k * 20);
                if (d > 30) continue;
                (byte, byte, byte) c = (int)(d / 7.5) % 2 == 0 ? Rgb(0xd9e9ee) : Rgb(0xbfdbe4);
                return Mix(c, Rgb(0xf5fafb), Cover(Math.Min(d % 7.5, 7.5 - d % 7.5) - 0.8));
            }
            return Rgb(0xd9e9ee);
        }

        static (byte, byte, byte) Hearts(double x, double y)
        {
            int row = (int)(y / 30);
            double sx = (x + (row % 2) * 20) % 40, dx = sx - 20, dy = y - (row + 0.5) * 30;
            (byte, byte, byte) c = Mix(Rgb(0xf9e4e9), Rgb(0xf6dbe2), 0.5 + 0.5 * Wave(x, y, 1, 1));
            c = Mix(c, row % 2 == 0 ? Rgb(0xeeb5c4) : Rgb(0xfdf4f5), Cover(Heart(dx, dy, 15)));
            return Mix(c, Rgb(0xf0c6d0), Cover(Dist(Math.Abs(dx) - 20, dy) - 1.2));
        }

        static (byte, byte, byte) Posies(double x, double y)
        {
            // A flower in every other place of a half-drop print, carnations and daisies by turns, each with two leaves.
            int row = (int)(y / 40);
            double sx = (x + (row % 2) * 20) % 40, dx = sx - 20, dy = y - (row + 0.5) * 40;
            int column = Mod((int)Math.Floor((x + (row % 2) * 20) / 40), 6);
            (byte, byte, byte) c = Mix(Rgb(0xf0f3e4), Rgb(0xe8eeda), 0.5 + 0.5 * Wave(x, y, 1, -1));
            double u = Math.Abs(dx), up = dy - 3, d = Dist(dx, up), a = Math.Atan2(up, dx);
            c = Mix(c, Rgb(0xb9cf9f), Cover(Math.Max(u - 0.7, Math.Abs(dy + 8) - 6)));
            c = Mix(c, Rgb(0xc3d7ab), Cover(Dist((u - 5) * 0.55, dy + 9 - (u - 5) * 0.45) - 2.1));
            if ((column + row) % 2 == 0)
            {
                // A carnation: a notched edge, two paler folds inside.
                c = Mix(c, Rgb(0xefb3c0), Cover(d - 7.6 - 0.8 * Math.Cos(11 * a)));
                c = Mix(c, Rgb(0xf8d5dc), Cover(Math.Abs(d - 4.4 - 0.7 * Math.Cos(7 * a)) - 0.6));
                c = Mix(c, Rgb(0xe59aac), Cover(d - 1.5));
            }
            else
            {
                c = Mix(c, Rgb(0xfdfaf2), Cover(d - 4.6 - 2.4 * Math.Cos(8 * a)));
                c = Mix(c, Rgb(0xedd48c), Cover(d - 2.1));
            }
            return Mix(c, Rgb(0xf3c9cf), Cover(Dist(20 - u, dy) - 1.3));
        }

        static (byte, byte, byte) Argyle(double x, double y)
        {
            // Diamonds 40 wide and 60 high: every other one pale, the rest blue and sand by turns, a stitched cross over all.
            double u = x / 40 + y / 60, v = x / 40 - y / 60 + 4, across = Math.Sqrt(1 / 1600.0 + 1 / 3600.0);
            int i = (int)Math.Floor(u), j = (int)Math.Floor(v);
            double fu = u - i, fv = v - j;
            (byte, byte, byte) pale = Rgb(0xeff2f3), c = (i + j) % 2 == 0 ? pale : i % 2 == 0 ? Rgb(0xc6d8e6) : Rgb(0xe2dac6);
            c = Mix(c, pale, Cover(Math.Min(Math.Min(fu, 1 - fu), Math.Min(fv, 1 - fv)) / across - 0.8));
            // The stitches: short dashes along both middles.
            double dash(double off, double along) => Math.Max(Math.Abs(off - 0.5) / across - 0.7, Math.Abs(along * 8 % 1 - 0.5) / (8 * across) - 1.2);
            c = Mix(c, Rgb(0xe2c3bc), Cover(Math.Min(dash(fu, fv), dash(fv, fu))));
            return Shade(c, ((int)(x / texel) + (int)(y / texel)) % 2 == 0 ? 0 : -0.012);
        }

        static (byte, byte, byte) Pavers(double x, double y)
        {
            int i = (int)(x / 40), j = (int)(y / 40);
            double u = x - i * 40, v = y - j * 40, edge = Math.Min(Math.Min(u, 40 - u), Math.Min(v, 40 - v));
            if (j == 5)
            {
                // The guide strip: a yellow slab to a square, sixteen studs on each.
                double stud = Dist(u % 10 - 5, v % 10 - 5) - 2.4;
                (byte, byte, byte) slab = Shade(Rgb(0xecdca6), 0.02 * Rnd(i, j, 171));
                slab = Shade(Mix(slab, Rgb(0xdcc887), Cover(stud)), stud < 0 && v % 10 < 5 ? 0.05 : 0);
                return Mix(slab, Rgb(0xc9bd98), Cover(edge - 0.8));
            }
            // Two pavers to a square, lying and standing by turns.
            bool lying = (i + j) % 2 == 0;
            double across = lying ? v : u;
            int half = across < 20 ? 0 : 1;
            edge = Math.Min(edge, Math.Abs(across - 20));
            double tone = Rnd(i * 2 + half, j, 172);
            (byte, byte, byte) c = tone > 0.8 ? Rgb(0xe3cfc4) : Mix(Rgb(0xd8d6d2), Rgb(0xe8e6e1), tone);
            return Shade(Mix(c, Rgb(0xb9b5ae), Cover(edge - 0.9)), Grain(x, y, 173, -0.04));
        }

        static (byte, byte, byte) Routes(double x, double y)
        {
            int i = (int)(x / 40), j = (int)(y / 40);
            double u = x - i * 40, v = y - j * 40, edge = Math.Min(Math.Min(u, 40 - u), Math.Min(v, 40 - v));
            (byte, byte, byte) c = Mix(Rgb(0xdfe1e4), Rgb(0xeae9e6), Rnd(i, j, 181));
            c = Shade(Mix(c, Rgb(0xc6c8cc), Cover(edge - 0.7)), Grain(x, y, 97, -0.05));
            // Three lines, one across, one up and one aslant, all of them going on into the next tile.
            c = Mix(c, Rgb(0xdfb9b0), Cover(Math.Abs(Near(x, y)) * 0.7071 - 3));
            c = Mix(c, Rgb(0xb4cbdf), Cover(Math.Abs(Near(x, 180)) - 3));
            c = Mix(c, Rgb(0xbdd6b8), Cover(Math.Abs(Near(y, 60)) - 3));
            // The stops: big where two lines meet, small along the way.
            double change = Math.Min(Dist(Near(x, 180), Near(y, 60)), Math.Min(Dist(Near(x, 60), Near(y, 60)), Dist(Near(x, 180), Near(y, 180))));
            double stop = Math.Min(Dist(Near(x, 120), Near(y, 60)), Math.Min(Dist(Near(x, 180), Near(y, 120)), Math.Min(Dist(Near(x, 120), Near(y, 120)), Dist(Near(x, 0), Near(y, 0)))));
            c = Mix(Mix(c, Rgb(0xa9adb6), Cover(change - 8)), Rgb(0xf3f2ee), Cover(change - 5.4));
            return Mix(c, Rgb(0xf3f2ee), Cover(stop - 2));
        }

        static (byte, byte, byte) Apps(double x, double y)
        {
            int i = (int)(x / 40), j = (int)(y / 40);
            double u = x - i * 40 - 20, v = y - j * 40 - 20;
            (byte, byte, byte) c = Mix(Rgb(0xe3e4ee), Rgb(0xebeaf1), 0.5 + 0.5 * Wave(x, y, 1, 1));
            // A rounded square to a cell, its corner a circle of 7; one soft color of six.
            double qx = Math.Max(Math.Abs(u) - 7, 0), qy = Math.Max(Math.Abs(v) - 7, 0), tile = Dist(qx, qy) - 7;
            int[] colors = { 0xcfdcef, 0xd3e5d2, 0xefdcd2, 0xddd4ec, 0xf0e6c8, 0xcfe5e3 };
            (byte, byte, byte) app = Rgb(colors[Mod(i + j * 2 + (int)(Rnd(i, j, 191) * 3), 6)]);
            c = Mix(c, Shade(app, v > 8 ? 0.03 : 0), Cover(tile));
            // Its sign, paler than the tile: three lines, a ring, a play sign, a plus or four small squares.
            double sign;
            switch ((int)(Rnd(i, j, 192) * 5))
            {
                case 0: sign = Math.Max(Math.Abs(u) - 7, Math.Abs(Math.Abs(v) < 2.5 ? v : Math.Abs(v) - 5) - 1.2); break;
                case 1: sign = Math.Abs(Dist(u, v) - 5.6) - 1.4; break;
                case 2: sign = Math.Max(-4.5 - u, Math.Abs(v) * 0.86 + (u - 5.5) * 0.5); break;
                case 3: sign = Math.Min(Math.Max(Math.Abs(u) - 6.5, Math.Abs(v) - 1.4), Math.Max(Math.Abs(v) - 6.5, Math.Abs(u) - 1.4)); break;
                default: sign = Math.Max(Math.Abs(Math.Abs(u) - 3.6), Math.Abs(Math.Abs(v) - 3.6)) - 2.2; break;
            }
            return Mix(c, Rgb(0xf4f3f7), Cover(sign));
        }

        static (byte, byte, byte) Cardboard(double x, double y)
        {
            int i = (int)(x / 80), j = (int)(y / 80);
            double u = x - i * 80 - 40, v = y - j * 80 - 40, edge = 40 - Math.Max(Math.Abs(u), Math.Abs(v));
            // The flutes show through, up and down on one sheet, across on the next.
            bool upright = (i + j) % 2 == 0;
            (byte, byte, byte) c = Mix(Rgb(0xe6d3b6), Rgb(0xecdcc3), Rnd(i, j, 201));
            c = Shade(c, 0.012 * Math.Sin((upright ? x : y) * Math.PI / 2.5) + Grain(x, y, 61, -0.04));
            // Clear tape down the middle of a sheet; the sheets' cut edges.
            double tape = Math.Abs(upright ? u : v) - 7;
            c = Mix(c, Rgb(0xf0e6d0), 0.75 * Cover(tape));
            c = Mix(c, Rgb(0xcdb58f), Cover(edge - 0.8));
            // A print beside the tape: two arrows up, a ring with a bar, or a warning diamond.
            double a = upright ? u - 24 : u - 20, b = upright ? v - 18 : v - 24, mark;
            switch ((i * 2 + j) % 3)
            {
                case 0:
                    double s = Math.Abs(a) - 5, stem = Math.Max(Math.Abs(s) - 1.3, Math.Abs(b) - 7);
                    mark = Math.Min(stem, Math.Max(Math.Abs(s) * 0.8 + (b - 9) * 0.6, 3 - b));
                    break;
                case 1: mark = Math.Min(Math.Abs(Dist(a, b) - 7.4) - 1.2, Math.Max(Math.Abs(a - b) * 0.7071 - 1.1, Dist(a, b) - 7)); break;
                default: mark = Math.Min(Math.Abs((Math.Abs(a) + Math.Abs(b)) * 0.7071 - 6.6) - 1.1, Math.Max(Math.Abs(a) - 1, Math.Abs(b) - 3.4)); break;
            }
            return Mix(c, Rgb((i + 2 * j) % 3 == 1 ? 0xd9a999 : 0xc9b08a), 0.9 * Cover(mark));
        }

        static readonly int[] quiltColors = { 0xf6e3c4, 0xd9e6ee, 0xf4d9cf, 0xdfe8d3, 0xe6dcec };

        static (byte, byte, byte) Quilt(double x, double y)
        {
            int i = (int)(x / 40), j = (int)(y / 40);
            double u = x - i * 40 - 20, v = y - j * 40 - 20, edge = 20 - Math.Max(Math.Abs(u), Math.Abs(v));
            int patch = (i * 2 + j) % 5;
            (byte, byte, byte) c = Shade(Rgb(quiltColors[patch]), Grain(x, y, 71, -0.03)), ink = Shade(c, -0.09);
            // Each colour has its own print: a sun, stripes, a moon, dots or nothing.
            double print = 9, r = Dist(u, v);
            switch (patch)
            {
                case 0:
                    double ray = Math.Abs(Math.Sin(4 * Math.Atan2(v, u))) * r;
                    print = Math.Min(r - 4.6, Math.Max(ray - 1.6, Math.Abs(r - 8.4) - 1.8)); break;
                case 1: print = Math.Abs(Math.Abs(u) % 8 - 4) - 0.9; break;
                case 2: print = Math.Max(r - 7, 6.2 - Dist(u - 3.4, v - 2)); break;
                case 3: print = Dist(Math.Abs(Math.Abs(u) - 6) , Math.Abs(Math.Abs(v) - 6)) - 1.9; break;
            }
            c = Mix(c, ink, 0.85 * Cover(Math.Max(print, 5 - edge)));
            // The seam sinks between the patches; a running stitch goes round each.
            c = Shade(c, -0.10 * Math.Max(0, 1 - edge / 2.2));
            double along = Math.Abs(u) > Math.Abs(v) ? v : u;
            return Mix(c, Rgb(0xfffaf2), 0.9 * Cover(Math.Max(Math.Abs(edge - 3.2) - 0.55, Math.Abs((along + 40) % 5 - 2.5) - 1.5)));
        }

        static (byte, byte, byte) Mended(double x, double y)
        {
            int i = (int)(x / 40), j = (int)(y / 40);
            double u = x - i * 40 - 20, v = y - j * 40 - 20, edge = 20 - Math.Max(Math.Abs(u), Math.Abs(v));
            (byte, byte, byte) c = Shade(Mix(Rgb(0xe3e9ee), Rgb(0xedf0f0), Rnd(i, j, 211)), Grain(x, y, 83, -0.025));
            int kind = (i * 3 + j * 5) % 7;
            double turn = 0.5 + Rnd(i, j, 212) * 2.2, a = u * Math.Cos(turn) + v * Math.Sin(turn), b = v * Math.Cos(turn) - u * Math.Sin(turn), r = Dist(u, v);
            // A crack across the tile, forked once.
            double crack = Math.Min(Math.Abs(b - 1.6 * Math.Sin(a * 0.55) - 0.8 * Math.Sin(a * 1.3)) - 0.45, a < 2 ? 9 : Math.Abs(b - (a - 2) * 0.7) - 0.4);
            if (kind == 1 || kind == 4) c = Mix(c, Rgb(0xb9c3cb), 0.9 * Cover(Math.Max(crack, 1.5 - edge)));
            if (kind == 1)
            {
                // The plaster over it: a rounded strip, its pad, and the little holes.
                double along = Math.Max(0, Math.Abs(b) - 8), strip = Dist(along, a) - 4.6;
                double holes = Math.Abs(b) < 5 ? 9 : Dist(Math.Abs(Math.Abs(b) - 8.4) - 1.5, Math.Abs(a) - 1.6) - 0.55;
                c = Mix(c, Rgb(0xf0cfae), Cover(strip));
                c = Mix(c, Rgb(0xf8e6d2), Cover(Math.Max(Math.Abs(b) - 4, Math.Abs(a) - 3.4)));
                c = Mix(c, Rgb(0xd9b08c), 0.8 * Cover(holes));
            }
            else if (kind == 5)
            {
                // Where a cup stood: a ring that does not quite close, and a drip.
                double ring = Math.Abs(r - 8.6) - (0.9 + 0.5 * Math.Sin(Math.Atan2(v, u) + turn));
                c = Mix(c, Rgb(0xd3b698), 0.8 * Cover(Math.Min(ring, Dist(a - 12.4, b) - 1.5)));
            }
            return Mix(c, Rgb(0xcbd4db), Cover(edge - 0.7));
        }

        // A pale kilim: rows of stepped diamonds between narrow bands of little triangles.
        static (byte, byte, byte) Kilim(double x, double y)
        {
            double row = 60, v = y - Math.Floor(y / row) * row;
            int j = (int)Math.Floor(y / row);
            (byte, byte, byte) c = Mix(Rgb(0xf3ebdd), Rgb(0xece2d2), 0.5 + 0.5 * Math.Sin(y * Math.PI * 2 / 3));
            (byte, byte, byte)[] dyes = { Rgb(0xe3b3a6), Rgb(0xb9cbd3), Rgb(0xe6cf9f), Rgb(0xbfd0b4) };
            if (v < 12)
            {
                // The band: a line above and below, and triangles that point up and down by turns.
                double t = x / 12 - Math.Floor(x / 12), up = 1 - Math.Abs(2 * t - 1);
                c = Mix(c, dyes[(j + 1) & 3], 0.75 * Cover((v - 2.4 - 7.2 * up) * 0.7));
                c = Mix(c, Rgb(0xcfae98), 0.8 * Cover(Math.Min(Math.Abs(v - 1), Math.Abs(v - 11)) - 0.6));
            }
            else
            {
                double w = 40, shift = (j & 1) * w / 2, u = x + shift - Math.Floor((x + shift) / w) * w - w / 2, z = v - 36;
                int i = ((int)Math.Floor((x + shift) / w) & 1) * 2;
                // Woven in steps of three: a diamond's edge goes up like stairs.
                double d = Math.Floor(Math.Abs(u) / 3) * 3 + Math.Floor(Math.Abs(z) / 3) * 3;
                if (d < 20) c = Mix(c, dyes[(i + j) & 3], 0.8);
                if (d < 14) c = Mix(Rgb(0xf6efe3), c, 0.12);
                if (d < 8) c = Mix(c, dyes[(i + j + 2) & 3], 0.85);
                double hook = Math.Floor((w / 2 - Math.Abs(u)) / 3) * 3 + Math.Floor((24 - Math.Abs(z)) / 3) * 3;
                if (hook < 6) c = Mix(c, dyes[(i + j + 1) & 3], 0.6);
            }
            return Shade(c, Grain(x, y, 84, -0.03));
        }

        // An old barbershop's floor: octagons, a small square on its point where four of them meet, and snips of hair here and there.
        static (byte, byte, byte) Octagons(double x, double y)
        {
            const double cell = 30;
            int i = (int)Math.Floor(x / cell), j = (int)Math.Floor(y / cell);
            double u = x - i * cell - cell / 2, v = y - j * cell - cell / 2, a = Math.Abs(u), b = Math.Abs(v);
            double cut = (a + b - 21.5) * 0.7071, side = Math.Max(a, b) - 14.4;
            (byte, byte, byte) grout = Rgb(0xd3d9dc);
            (byte, byte, byte) c = Mix(grout, Mix(Rgb(0xf3f1ea), Rgb(0xe9edec), Rnd(i & 7, j & 7, 221)), Cover(Math.Max(cut + 0.5, side)));
            int corner = (int)Math.Floor(x / cell + 0.5) + (int)Math.Floor(y / cell + 0.5);
            c = Mix(c, (corner & 1) == 0 ? Rgb(0xdfa9a4) : Rgb(0xa9bed6), Cover(0.7 - cut));
            int kind = (i * 3 + j * 5) & 7;
            if (kind == 1 || kind == 6)
            {
                // Three short curls, each half a ring turned its own way.
                for (int k = 0; k < 3; k++)
                {
                    double px = u + 6 - 6 * k + 3 * Rnd(i & 7, j & 7, 222 + k), py = v - 5 + 5 * ((k * 2 + j) % 3), ring = Math.Abs(Dist(px, py) - 3.4) - 0.5;
                    double turn = 0.6 + 1.9 * k + 1.2 * Rnd(i & 7, j & 7, 225 + k), open = px * Math.Cos(turn) + py * Math.Sin(turn);
                    c = Mix(c, kind == 1 ? Rgb(0xb59a83) : Rgb(0xa9a39d), 0.85 * Cover(Math.Max(ring, open)));
                }
            }
            return Shade(c, Grain(x, y, 85, -0.025));
        }

        // A grocery's floor: square tiles, and laid into some of them an arrow along the aisle, a bar code or a price tag.
        static (byte, byte, byte) Aisle(double x, double y)
        {
            const double cell = 40;
            int i = (int)Math.Floor(x / cell), j = (int)Math.Floor(y / cell), kind = (((i + 2 * j) % 6) + 6) % 6;
            double u = x - i * cell - cell / 2, v = y - j * cell - cell / 2, a = Math.Abs(u), b = Math.Abs(v);
            (byte, byte, byte) c = Mix(Rgb(0xd5dcd6), ((i + j) & 1) == 0 ? Rgb(0xf2f1e9) : Rgb(0xe8efe7), Cover(Math.Max(a, b) - 19.4));
            if (kind == 0)
            {
                // Two chevrons that point the way.
                double w = Math.Min(Math.Abs(v + 5 - a * 0.8), Math.Abs(v - 4 - a * 0.8)) - 1.8;
                c = Mix(c, Rgb(0xb7d3a6), 0.9 * Cover(Math.Max(w, a - 10)));
            }
            else if (kind == 2)
            {
                // Bars of three widths on a white label.
                double t = u + 11, bar = 9;
                double[] at = { 1.2, 4.4, 7, 10.4, 13.2, 16.6, 19.6 }, wide = { 0.7, 1.3, 0.5, 1.2, 0.6, 1.5, 0.6 };
                for (int k = 0; k < at.Length; k++) bar = Math.Min(bar, Math.Abs(t - at[k]) - wide[k]);
                c = Mix(c, Rgb(0xfbfaf6), Cover(Math.Max(a - 13, b - 9)));
                c = Mix(c, Rgb(0xaeb6bb), Cover(Math.Max(bar, b - 6.5)));
            }
            else if (kind == 4)
            {
                // A price tag: a corner cut away on the left, a hole, and two lines where the price would be.
                double tag = Math.Max(Math.Max(a - 13, b - 8), (b - u - 17) * 0.7071);
                (byte, byte, byte) paint = (j & 1) == 0 ? Rgb(0xf0d79a) : Rgb(0xecbfae);
                c = Mix(c, paint, 0.9 * Cover(tag));
                c = Mix(c, Rgb(0xfbfaf6), Cover(Dist(u + 8.6, v) - 1.8));
                c = Mix(c, Rgb(0xfbfaf6), 0.9 * Cover(Math.Max(Math.Abs(u - 3.5) - 6, Math.Min(Math.Abs(v + 2.6), Math.Abs(v - 2.6)) - 1)));
            }
            return Shade(c, Grain(x, y, 86, -0.025));
        }

        // Twelve stitches by fifteen rows, the lowest row first: a band of dots, a zigzag and a row of hearts.
        static readonly string[] Knitting =
        {
            "............", "a.a.a.a.a.a.", "............", "..b.....b...", ".bbb...bbb..", "bbbbb.bbbbb.", "bb.bb.bb.bb.", "............",
            "cccccccccccc", "............", "d.....d.....", ".d...d.d...d", "..d.d...d.d.", "...d.....d..", "cccccccccccc",
        };

        // A knitted throw: columns of V-shaped stitches, eight units to a row, their colours read from the chart above.
        static (byte, byte, byte) Knit(double x, double y)
        {
            const double wide = 10, tall = 8;
            int i = (int)Math.Floor(x / wide);
            double u = x - i * wide - wide / 2, a = Math.Abs(u), t = y - a * 1.1;
            int j = (int)Math.Floor(t / tall);
            double v = t - j * tall - tall / 2;
            (byte, byte, byte) yarn;
            switch (Knitting[((j % 15) + 15) % 15][((i % 12) + 12) % 12])
            {
                case 'a': yarn = Rgb(0xb4cbdc); break;
                case 'b': yarn = Rgb(0xe9b6ae); break;
                case 'c': yarn = Rgb(0xbdd2ac); break;
                case 'd': yarn = Rgb(0xe8cf93); break;
                default: yarn = Rgb(0xf3ebdd); break;
            }
            // Each leg of the V is a plump slanted loop; the wool goes darker in the gaps round it.
            double leg = Math.Max(Math.Abs(a - 2.5) / 2.5, Math.Abs(v) / (tall / 2));
            return Shade(yarn, -0.1 * Math.Pow(leg, 6) + Grain(x, y, 87, -0.03));
        }

        static (byte, byte, byte) Confetti(double x, double y)
        {
            int[] inks = { 0xe9b3ba, 0xb3cbe6, 0xecd894, 0xb8d8b6, 0xcdbde4, 0xefc6a2 };
            (byte, byte, byte) c = Rgb(0xf5f0f7);
            for (int j = 0; j < 9; j++)
                for (int i = 0; i < 9; i++)
                {
                    double cell = Tile / 9;
                    double dx = Near(x, (i + 0.15 + 0.7 * Rnd(i, j, 181)) * cell), dy = Near(y, (j + 0.15 + 0.7 * Rnd(i, j, 182)) * cell);
                    if (Math.Abs(dx) > 7 || Math.Abs(dy) > 7) continue;
                    double a = Math.PI * Rnd(i, j, 183), kind = Rnd(i, j, 184);
                    double u = dx * Math.Cos(a) + dy * Math.Sin(a), v = dy * Math.Cos(a) - dx * Math.Sin(a);
                    double d = kind < 0.35 ? Dist(dx, dy) - 2.6 : kind < 0.75 ? Math.Max(Math.Abs(u) - 4, Math.Abs(v) - 1.7) : Math.Max(Math.Abs(u) - 5.5, Math.Abs(v - 1.6 * Math.Sin(u)) - 0.9);
                    c = Mix(c, Rgb(inks[(int)(Rnd(i, j, 185) * 5.99)]), Cover(d));
                }
            return c;
        }

        static (byte, byte, byte) Cracked(double x, double y)
        {
            double wx = x + 3 * Wave(x, y, 3, 2) + 1.5 * Wave(x, y, 9, -7), wy = y + 3 * Wave(x, y, -2, 3) + 1.5 * Wave(x, y, 7, 8);
            (double a, double b, int i, int j) = Scatter(wx, wy, 5, 191);
            double edge = (b - a) / 2;
            (byte, byte, byte) c = Shade(Mix(Rgb(0xcfc8c6), Rgb(0xdbd4cf), Rnd(i, j, 192)), Grain(x, y, 15, -0.05));
            c = Mix(c, Rgb(0xe8b896), Math.Max(0, 1 - edge / 5));
            return Mix(c, Rgb(0xf6dfae), Cover(edge - 1.1));
        }
    }
}
