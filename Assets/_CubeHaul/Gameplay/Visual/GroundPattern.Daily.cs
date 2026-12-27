using System;

namespace CubeHaul.Gameplay.Visual
{
    /// <summary>
    /// The grounds of the everyday shelf themes: shops, bazaar, social media, indoor signs, laundry, chores, weekend, seasons,
    /// cafe, delivery, gym and symbols (docs/ENVIRONMENTS.md §1.3). The same rules as the others: whole repeats over the
    /// tile, pale, no seam.
    /// </summary>
    public static partial class GroundPattern
    {
        /// <summary>Signed distance to a rounded box, <paramref name="hx"/> by <paramref name="hy"/> from its middle, corners of radius <paramref name="r"/>.</summary>
        static double RoundBox(double dx, double dy, double hx, double hy, double r)
        {
            double qx = Math.Abs(dx) - hx + r, qy = Math.Abs(dy) - hy + r;
            return Math.Min(Math.Max(qx, qy), 0) + Dist(Math.Max(qx, 0), Math.Max(qy, 0)) - r;
        }

        /// <summary>Distance to the stroke from (ax, ay) to (bx, by).</summary>
        static double Stroke(double x, double y, double ax, double ay, double bx, double by)
        {
            double ux = bx - ax, uy = by - ay, t = Math.Max(0, Math.Min(1, ((x - ax) * ux + (y - ay) * uy) / (ux * ux + uy * uy)));
            return Dist(x - ax - ux * t, y - ay - uy * t);
        }

        /// <summary>An arrow pointing along +x, <paramref name="s"/> from its middle to its tip.</summary>
        static double Arrow(double x, double y, double s)
        {
            double shaft = Stroke(x, y, -s, 0, s, 0);
            return Math.Min(shaft, Stroke(x, Math.Abs(y), s, 0, s * 0.35, s * 0.65));
        }

        // ---- Neighborhood Shops ----

        static (byte, byte, byte) Herringbone(double x, double y)
        {
            // Bricks of one by two cells of 15: on the diagonal i + j (mod 4) two cells lie flat, two stand up.
            const double cell = 15;
            int i = (int)Math.Floor(x / cell), j = (int)Math.Floor(y / cell), k = Mod(i - j, 4);
            double u = x - i * cell, v = y - j * cell, dx, dy;
            int bi = i, bj = j;
            if (k < 2)
            {
                if (k == 1) { u += cell; bi--; }
                dx = Math.Min(u, 2 * cell - u);
                dy = Math.Min(v, cell - v);
            }
            else
            {
                if (k == 2) { v += cell; bj--; }
                dx = Math.Min(u, cell - u);
                dy = Math.Min(v, 2 * cell - v);
            }
            bi = Mod(bi, 16);
            bj = Mod(bj, 16);
            double tone = Rnd(bi, bj, 301);
            (byte, byte, byte) c = tone < 0.3 ? Rgb(0xe2b8a4) : tone < 0.6 ? Rgb(0xe9c7b2) : tone < 0.85 ? Rgb(0xeed3bf) : Rgb(0xdccbbd);
            double edge = Math.Min(dx, dy);
            c = Shade(c, 0.06 * Math.Max(0, 1 - Math.Abs(edge - 2) / 1.2) + Grain(x, y, 19, -0.05));
            return Mix(c, Rgb(0xf0e6da), Cover(edge - 0.9));
        }

        // ---- Bazaar ----

        static (byte, byte, byte) Burlap(double x, double y)
        {
            const double thread = 5;
            int i = (int)Math.Floor(x / thread), j = (int)Math.Floor(y / thread);
            double u = x / thread - i - 0.5, v = y / thread - j - 0.5;
            bool over = (i + j) % 2 == 0;
            double along = over ? v : u, round = 0.09 * (1 - 4 * along * along);
            (byte, byte, byte) c = Shade(over ? Rgb(0xf0e4c8) : Rgb(0xeadbba), round - 0.05 + 0.03 * (Rnd(i, 0, 311) + Rnd(0, j, 312) - 1));
            // Prints, five units off the weave's own grid: a tomato, a pepper, a lemon and a sprig in turn.
            int ci = (int)Math.Floor(x / 60), cj = (int)Math.Floor(y / 60), kind = Mod(ci + 2 * cj, 4);
            double dx = x - ci * 60 - 30, dy = y - cj * 60 - 30 - (ci % 2 == 0 ? 8 : -8);
            (byte, byte, byte) ink, leaf = Rgb(0xa9bd84);
            double shape, green = double.MaxValue;
            switch (kind)
            {
                case 0:
                    ink = Rgb(0xdd9c88);
                    shape = Dist(dx / 1.1, dy) - 10;
                    green = Dist(dx, dy - 8) - 2.4 - 2.4 * Math.Cos(5 * Math.Atan2(dy - 8, dx));
                    break;
                case 1:
                    ink = Rgb(0xd98f7e);
                    shape = Stroke(dx + 0.05 * dy * dy, dy, 0, 7, 0, -10) - 4.4 * Math.Max(0.12, Math.Min(1, (dy + 13) / 15));
                    green = Math.Min(Stroke(dx, dy, 1, 13, -2, 9) - 1, Dist((dx + 2.6) / 1.5, dy - 8.4) - 3);
                    break;
                case 2:
                    ink = Rgb(0xe6cb74);
                    shape = Math.Min(Dist(dx / 1.3, dy) - 8, Dist(Math.Abs(dx) - 10.6, dy) - 2);
                    green = Dist((dx - 6) / 1.8, dy - 9) - 2.4;
                    break;
                default:
                    ink = leaf;
                    shape = Stroke(dx, dy, 0, -12, 0, 10) - 0.8;
                    for (int k = 0; k < 3; k++) shape = Math.Min(shape, Dist((Math.Abs(dx) - 5) / 1.9, dy + 6 - 7 * k - 0.4 * (Math.Abs(dx) - 5)) - 2.4);
                    break;
            }
            double worn = over ? 0.92 : 0.74;
            c = Mix(c, ink, worn * Cover(shape));
            return Mix(c, leaf, worn * Cover(green));
        }

        // ---- Social Media ----

        static (byte, byte, byte) Chat(double x, double y)
        {
            (byte, byte, byte) c = Mix(Rgb(0xe3e9f8), Rgb(0xdbe3f6), 0.5 + 0.5 * Wave(x, y, 1, 1));
            int row = (int)Math.Floor(y / 40);
            double shift = row % 2 == 0 ? 0 : 40, fx = x + shift;
            int col = (int)Math.Floor(fx / 80);
            int k = Mod(Mod(col, 3) + 2 * row, 6);
            double dx = fx - col * 80 - 40, dy = y - row * 40 - 21;
            bool mine = row % 2 == 1;
            double tail = mine ? dx : -dx;
            // The tail hangs at the sender's end of the bubble.
            double body = Math.Min(RoundBox(dx, dy, 31, 12.5, 9), Math.Max(Math.Max(tail - 29, 17 - tail), Math.Max(dy, (-dy - 18) * 0.8 + 0.55 * (29 - tail))));
            (byte, byte, byte) fill = mine ? (k % 3 == 0 ? Rgb(0xc3d4f3) : Rgb(0xd2caf0)) : Rgb(0xf6f8fd), mark = mine ? Rgb(0xf6f8fd) : Rgb(0xbcc8e6);
            c = Mix(c, Shade(fill, -0.07), Cover(body - 1.2));
            c = Mix(c, fill, Cover(body));
            double sign;
            switch (k)
            {
                case 0: sign = Dist(Math.Abs(Math.Abs(dx) - 6) - 6, dy) - 3; break;
                case 1: sign = Heart(dx + 16, dy, 14); mark = Rgb(0xeab0bd); break;
                case 2: sign = Math.Min(Stroke(dx, dy, -20, 4, 20, 4), Stroke(dx, dy, -20, -4, 6, -4)) - 1.6; break;
                case 3: sign = Math.Min(Stroke(dx, dy, -4, 0, 0, -4), Stroke(dx, dy, 0, -4, 8, 5)) - 1.5; break;
                case 4: sign = Math.Max(Math.Abs(dy) - 1 - 6 * Math.Abs(Math.Sin(dx * 0.9)) * Math.Cos(dx / 14), Math.Max(Math.Abs(dx) - 20, 1.4 - 2.4 * Math.Abs(Math.Sin(dx * Math.PI / 4)))); break;
                default: sign = Math.Min(Stroke(dx, dy, -20, 4, 12, 4), Stroke(dx, dy, -20, -4, 20, -4)) - 1.6; break;
            }
            c = Mix(c, mark, Cover(sign));
            if (k == 1) c = Mix(c, mine ? Rgb(0xf6f8fd) : Rgb(0xbcc8e6), Cover(Math.Min(Stroke(dx, dy, -2, 4, 20, 4), Stroke(dx, dy, -2, -4, 12, -4)) - 1.6));
            return c;
        }

        // ---- Indoor Signs ----

        static (byte, byte, byte) Wayfinding(double x, double y)
        {
            int i = (int)Math.Floor(x / 80), j = (int)Math.Floor(y / 80);
            double u = x - i * 80, v = y - j * 80, joint = Math.Min(Math.Min(u, 80 - u), Math.Min(v, 80 - v));
            (byte, byte, byte) c = Shade(Rgb(0xe4eee7), (Rnd(i, j, 321) - 0.5) * 0.05 + Grain(x, y, 29, -0.05));
            c = Mix(c, Rgb(0xc7d6cc), Cover(joint - 0.8));
            // The guide line climbs the tile in three equal steps, so it runs on without an end.
            double line = double.MaxValue, arrow = double.MaxValue;
            for (int k = 0; k < 3; k++)
            {
                double dx = Near(x, 80 * k + 80), dy = Near(y, 80 * k + 40), ex = Near(x, 80 * k + 120), ey = Near(y, 80 * k + 80);
                line = Math.Min(line, Math.Min(Stroke(dx, dy, -40, 0, 40, 0), Stroke(ex, ey, 0, -40, 0, 40)));
                arrow = Math.Min(arrow, Math.Min(Arrow(dx, dy, 7), Arrow(ey, ex, 7)));
            }
            c = Mix(c, Rgb(0xa9d4bc), Cover(line - 7));
            c = Mix(c, Rgb(0xf3f8f4), Cover(arrow - 1.3));
            // A round sign in each free tile: a way down, no way in, and a pair of feet to wait on.
            double a = Dist(x - 200, y - 40), b = Dist(x - 40, y - 120), d = Dist(x - 120, y - 200);
            c = Mix(c, Rgb(0xefd79a), Cover(a - 21));
            c = Mix(c, Rgb(0xfaf5e6), Cover(Math.Min(Math.Abs(a - 17.4) - 0.9, Arrow(40 - y, x - 200, 9) - 1.7)));
            c = Mix(c, Rgb(0xe7b0a3), Cover(b - 21));
            c = Mix(c, Rgb(0xfaf1ee), Cover(RoundBox(x - 40, y - 120, 13, 3.4, 1.4)));
            c = Mix(c, Rgb(0xaecbe4), Cover(d - 21));
            double foot = Math.Abs(x - 120) - 6, feet = Math.Min(Dist(foot / 0.72, y - 203) - 5.4, Dist(foot, y - 191.6) - 3);
            return Mix(c, Rgb(0xf2f7fb), Cover(feet));
        }

        // ---- Laundry Symbols ----

        static (byte, byte, byte) Suds(double x, double y)
        {
            // Of the bubbles over a point the one with the highest number lies on top, whichever side of the seam it is on.
            double top = -1, reach = 0, hx = 0, hy = 0, tone = 0;
            for (int cj = (int)(y / 24) - 1, lastJ = cj + 2; cj <= lastJ; cj++)
                for (int ci = (int)(x / 24) - 1, lastI = ci + 2; ci <= lastI; ci++)
                {
                    int i = Mod(ci, 10), j = Mod(cj, 10);
                    double order = Rnd(i, j, 331) + 0.0001 * (i + 10 * j);
                    if (order < top) continue;
                    double dx = Near(x, (i + 0.2 + 0.6 * Rnd(i, j, 332)) * 24), dy = Near(y, (j + 0.2 + 0.6 * Rnd(i, j, 333)) * 24), size = 9 + 8 * Rnd(i, j, 334);
                    if (Dist(dx, dy) > size) continue;
                    top = order;
                    reach = size;
                    hx = dx;
                    hy = dy;
                    tone = Rnd(i, j, 335);
                }
            if (top < 0) return Rgb(0xfaf3f6);
            (byte, byte, byte) c = tone < 0.45 ? Rgb(0xf3dbe4) : tone < 0.7 ? Rgb(0xe5e2f4) : Rgb(0xdaebf3);
            // A bubble: clear in the middle, pearly towards its thin wall, a glint at its upper left.
            double r = Dist(hx, hy);
            c = Mix(Mix(c, Rgb(0xfdfafc), 0.85 * Math.Pow(r / reach, 3)), Rgb(0xe2c3d0), 0.7 * Cover(reach - 1.1 - r));
            double glint = Math.Max(Math.Abs(r - reach * 0.66) - 0.9, Math.Max(hx + 1, 1 - hy));
            return Mix(c, Rgb(0xffffff), Cover(glint));
        }

        // ---- Chores ----

        static (byte, byte, byte) Encaustic(double x, double y)
        {
            const double tile = 48;
            int i = (int)Math.Floor(x / tile), j = (int)Math.Floor(y / tile);
            double u = x - (i + 0.5) * tile, v = y - (j + 0.5) * tile, r = Dist(u, v), angle = Math.Atan2(v, u);
            (byte, byte, byte) clay = Rgb(0xe9bfa3), blue = Rgb(0xb3cbd6), cream = Rgb(0xf6ecdf), sand = Rgb(0xecd6b4);
            (byte, byte, byte) c = cream;
            // The corner's quarter star, whole where four tiles meet.
            double cu = tile / 2 - Math.Abs(u), cv = tile / 2 - Math.Abs(v), cr = Dist(cu, cv);
            c = Mix(c, blue, Cover(cr - 15));
            c = Mix(c, cream, Cover(cr - 12.6));
            c = Mix(c, clay, Cover(Math.Sqrt(cu) + Math.Sqrt(cv) - 3.2));
            c = Mix(c, sand, Cover(cr - 2.6));
            // The flower in the middle: eight petals in a ring.
            c = Mix(c, sand, Cover(Math.Abs(r - 17.4) - 0.9));
            c = Mix(c, (i + j) % 2 == 0 ? clay : blue, Cover(r - 9.4 - 4.4 * Math.Cos(8 * angle)));
            c = Mix(c, cream, Cover(r - 5.4));
            c = Mix(c, (i + j) % 2 == 0 ? blue : clay, Cover(r - 3.2));
            c = Shade(c, Grain(x, y, 23, -0.035));
            return Mix(c, Rgb(0xd8c8b6), Cover(Math.Min(cu, cv) - 0.6));
        }

        // ---- Weekend ----

        static (byte, byte, byte) Sunrise(double x, double y)
        {
            const double wide = 60, step = 20;
            // Rows of suns, each row half a sun along and in front of the row above it.
            int top = (int)Math.Floor(y / step);
            for (int k = top - 1; k <= top + 1; k++)
            {
                double cy = k * step, shift = Mod(k, 2) * wide / 2, fx = x - shift;
                int i = (int)Math.Floor(fx / wide);
                double dx = fx - (i + 0.5) * wide, dy = y - cy, r = Dist(dx, dy);
                if (r > 30 + texel || dy < -texel) continue;
                int n = Mod(k, 12), m = Mod(i, 4);
                double tone = Rnd(m, n, 341);
                (byte, byte, byte) sun = tone < 0.45 ? Rgb(0xf4dc9c) : tone < 0.7 ? Rgb(0xf0c9a6) : tone < 0.88 ? Rgb(0xbfdbe2) : Rgb(0xcfdfb4);
                double angle = Math.Atan2(dy, dx), ray = Math.Abs(((angle / Math.PI * 11) % 1 + 1) % 1 - 0.5);
                (byte, byte, byte) c = Rgb(0xfbf3dc);
                c = Mix(c, sun, Cover(Math.Max((ray - 0.24) * r * 0.29, Math.Abs(r - 20.5) - 5.5)));
                c = Mix(c, sun, Cover(r - 12));
                c = Mix(c, Rgb(0xfbf3dc), 0.8 * Cover(Math.Abs(r - 7.4) - 0.8));
                return Mix(c, Rgb(0xe6d3a0), Cover(Math.Abs(r - 29) - 0.9));
            }
            return Rgb(0xfbf3dc);
        }

        // ---- Seasonal Chores ----

        static (byte, byte, byte) Seasons(double x, double y)
        {
            const double cell = 60;
            int i = (int)Math.Floor(x / cell), j = (int)Math.Floor(y / cell), season = Mod(i, 2) + 2 * Mod(j, 2);
            double u = x - (i + 0.5) * cell, v = y - (j + 0.5) * cell, r, angle, shape;
            (byte, byte, byte) back, c;
            switch (season)
            {
                case 0:
                    // Spring: a blossom.
                    back = Rgb(0xd9e6c3);
                    r = Dist(u, v);
                    angle = Math.Atan2(v, u) + 0.3;
                    shape = r - 11 - 4 * Math.Cos(5 * angle);
                    c = Mix(Mix(back, Rgb(0xf4cfd6), Cover(shape)), Rgb(0xf0d78f), Cover(r - 3.6));
                    c = Mix(c, Rgb(0xfaf0ee), Cover(Math.Abs(r - 6) - 0.7));
                    break;
                case 1:
                    // Summer: a sun.
                    back = Rgb(0xf3e4b6);
                    r = Dist(u, v);
                    angle = Math.Atan2(v, u);
                    c = Mix(back, Rgb(0xecc67e), Cover(Math.Max(Math.Abs(r - 14.4) - 3, (Math.Abs(((angle / Math.PI * 5) % 1 + 1) % 1 - 0.5) - 0.2) * 24)));
                    c = Mix(c, Rgb(0xeec97f), Cover(r - 8.6));
                    break;
                case 3:
                    // Autumn: a leaf, on its side.
                    back = Rgb(0xf0d5b8);
                    double a = (u + v) * 0.7071, b = (v - u) * 0.7071;
                    shape = Math.Max(Dist(a, b - 9) - 17, Dist(a, b + 9) - 17);
                    c = Mix(back, Rgb(0xdca27e), Cover(shape));
                    double vein = Math.Min(Stroke(a, b, -19, 0, 11, 0), Math.Abs((Math.Abs(b) - ((a % 6 + 6) % 6)) * 0.7071));
                    c = Mix(c, Rgb(0xf0d5b8), Cover(shape + 1.6) * Cover(vein - 0.6));
                    c = Mix(c, Rgb(0xc98f6c), Cover(Stroke(a, b, -20, 0, -14, 0) - 0.9));
                    break;
                default:
                    // Winter: a snowflake.
                    back = Rgb(0xd3e2ee);
                    r = Dist(u, v);
                    angle = Math.Atan2(v, u);
                    double sector = Math.PI / 3, turn = angle - Math.Round(angle / sector) * sector;
                    double p = r * Math.Cos(turn), q = Math.Abs(r * Math.Sin(turn));
                    shape = Math.Min(Stroke(p, q, 0, 0, 16, 0), Math.Min(Stroke(p, q, 7, 0, 10.4, 4), Stroke(p, q, 11, 0, 14, 3.4)));
                    c = Mix(back, Rgb(0xfafcfe), Cover(shape - 1.1));
                    break;
            }
            // Patches sewn together: a pale seam and stitches inside it.
            double edge = Math.Min(30 - Math.Abs(u), 30 - Math.Abs(v)), along = 30 - Math.Abs(u) < 30 - Math.Abs(v) ? v : u;
            c = Mix(c, Rgb(0xfbf6ec), Cover(edge - 1.6));
            double stitch = Math.Max(Math.Abs(edge - 4.6) - 0.6, Math.Abs(((along + 30) % 6) - 3) - 1.7);
            return Shade(Mix(c, Rgb(0xfbf6ec), Cover(stitch)), Grain(x, y, 31, -0.03));
        }

        // ---- Cafe ----

        static (byte, byte, byte) Beans(double x, double y)
        {
            (byte, byte, byte) c = Mix(Rgb(0xf3e7d6), Rgb(0xeddcc6), 0.5 + 0.5 * Wave(x, y, 1, 2) * Wave(x, y, 2, -1));
            c = Shade(c, 0.02 * Math.Sin(x * Math.PI / 3) * Math.Sin(y * Math.PI / 3));
            for (int k = 0; k < 4; k++)
            {
                double dx = Near(x, 120 * (k % 2) + 34 + 40 * Rnd(k, 1, 351)), dy = Near(y, 120 * (k / 2) + 34 + 40 * Rnd(k, 2, 351)), r = Dist(dx, dy), size = 19 + 7 * Rnd(k, 3, 351);
                if (r > size + 6) continue;
                // The ring a cup left: darker at its edge, broken somewhere.
                double fade = 0.55 + 0.45 * Math.Sin(Math.Atan2(dy, dx) + 6 * Rnd(k, 4, 351));
                c = Mix(c, Rgb(0xd1b08c), fade * Cover(Math.Abs(r - size) - 1.8));
                c = Mix(c, Rgb(0xbd956c), fade * Cover(Math.Abs(r - size - 1.4) - 0.5));
            }
            for (int cj = (int)(y / 40) - 1, lastJ = cj + 2; cj <= lastJ; cj++)
                for (int ci = (int)(x / 40) - 1, lastI = ci + 2; ci <= lastI; ci++)
                {
                    int i = Mod(ci, 6), j = Mod(cj, 6);
                    if (Rnd(i, j, 353) < 0.3) continue;
                    double dx = Near(x, (i + 0.25 + 0.5 * Rnd(i, j, 354)) * 40), dy = Near(y, (j + 0.25 + 0.5 * Rnd(i, j, 355)) * 40);
                    if (Math.Abs(dx) > 11 || Math.Abs(dy) > 11) continue;
                    double turn = Rnd(i, j, 356) * Math.PI, u = dx * Math.Cos(turn) + dy * Math.Sin(turn), v = dy * Math.Cos(turn) - dx * Math.Sin(turn);
                    double bean = Dist(u, v * 1.45) - 8.4;
                    c = Mix(c, Rnd(i, j, 357) < 0.5 ? Rgb(0xc39d78) : Rgb(0xcfae8b), Cover(bean));
                    c = Mix(c, Rgb(0xeddcc6), Cover(Math.Max(bean + 1.2, Math.Abs(v - 1.3 * Math.Sin(u * 0.42)) - 0.8)));
                }
            return c;
        }

        // ---- Delivery ----

        static (byte, byte, byte) Bubblewrap(double x, double y)
        {
            const double wide = 24, tall = 20;
            (byte, byte, byte) c = Mix(Rgb(0xcfe0ec), Rgb(0xd9e7f1), 0.5 + 0.5 * Wave(x, y, 2, 1));
            int row = (int)Math.Floor(y / tall);
            double shift = row % 2 == 0 ? 0 : wide / 2;
            int col = (int)Math.Floor((x + shift) / wide);
            double dx = x + shift - (col + 0.5) * wide, dy = y - (row + 0.5) * tall, r = Dist(dx, dy);
            int i = Mod(col, 10);
            if (Rnd(i, row, 361) > 0.93)
            {
                // Somebody could not resist: a popped one, flat and creased.
                c = Mix(c, Rgb(0xc2d5e4), Cover(Math.Abs(r - 8.4) - 0.6));
                return Mix(c, Rgb(0xb9cddd), Cover(Math.Max(r - 7, Math.Min(Stroke(dx, dy, -5, 2, 4, -3), Stroke(dx, dy, -1, 0, 3, 5)) - 0.6)));
            }
            c = Mix(c, Rgb(0xb4cadb), 0.8 * Cover(Dist(dx - 1, dy + 1.6) - 9));
            c = Mix(c, Mix(Rgb(0xdfecf5), Rgb(0xc6dae9), Dist(dx + 2.4, dy - 2.4) / 12), Cover(r - 8.8));
            return Mix(c, Rgb(0xfbfdff), Cover(Dist((dx + 3) * 0.8, (dy - 3.4) * 1.2) - 2.1));
        }

        // ---- Gym ----

        static (byte, byte, byte) Court(double x, double y)
        {
            int plank = (int)Math.Floor(y / 12);
            double seam = Math.Min(y - plank * 12, (plank + 1) * 12 - y), end = Math.Abs(Near(x, Rnd(plank, 1, 371) * Tile));
            (byte, byte, byte) c = Shade(Rgb(0xd6e9dd), (Rnd(plank, 2, 371) - 0.5) * 0.045);
            c = Mix(c, Rgb(0xc3dbcd), 0.7 * Cover(Math.Min(seam, end) - 0.5));
            // Painted ground inside the ring, then the three games' lines over it.
            double r = Dist(Near(x, 120), Near(y, 120));
            c = Mix(c, Rgb(0xbfe0d0), 0.8 * Cover(r - 44));
            c = Mix(c, Rgb(0x9cc3dc), Cover(Math.Abs(Near(x, 60)) - 1.8));
            c = Mix(c, Rgb(0xebc58c), Cover(Math.Abs(Dist(Near(x, 0), Near(y, 0)) - 62) - 1.8));
            c = Mix(c, Rgb(0xe9a996), Cover(Math.Abs(Near(y, 0)) - 1.8));
            c = Mix(c, Rgb(0xfafcfa), Cover(Math.Abs(r - 44) - 2.4));
            return Mix(c, Rgb(0xfafcfa), Cover(Math.Abs(Near(y, 120)) - 2.4));
        }

        // ---- Symbols ----

        static (byte, byte, byte) Keycaps(double x, double y)
        {
            const double unit = 40;
            int row = (int)Math.Floor(y / unit);
            // Six rows; each begins a little further along, and its last key is a wide one.
            double from = new[] { 0.0, 10, 20, 30, 10, 20 }[row], fx = ((x - from) % Tile + Tile) % Tile, wide = 1;
            int k = (int)Math.Floor(fx / unit);
            if (k >= 4)
            {
                k = 4;
                wide = 2;
            }
            double dx = fx - (k + wide / 2) * unit, dy = y - (row + 0.5) * unit, tone = Rnd(k, row, 381);
            (byte, byte, byte) c = Rgb(0xcdd2e6);
            (byte, byte, byte) cap = wide > 1 ? Rgb(0xc9d3f2) : tone < 0.6 ? Rgb(0xeceffa) : tone < 0.8 ? Rgb(0xdcd6f3) : Rgb(0xd3e6ea);
            c = Mix(c, Shade(cap, -0.12), Cover(RoundBox(dx, dy, wide * unit / 2 - 2, 18, 5)));
            c = Mix(c, cap, Cover(RoundBox(dx, dy - 1.6, wide * unit / 2 - 5, 14.4, 4)));
            dy -= 1.6;
            double ink, ax = Math.Abs(dx), ay = Math.Abs(dy);
            switch (Mod(row * 5 + k, 15) + (wide > 1 ? 100 : 0))
            {
                case 0: case 9: ink = Math.Min(Stroke(ax, ay, 0, 0, 7, 0), Stroke(ax, ay, 0, 0, 0, 7)); break;
                case 1: ink = Stroke(ax, ay, 0, 3, 7, 3); break;
                case 2: ink = Math.Min(Dist(dx, dy + 7), Math.Min(Stroke(dx, dy, 0, -2.4, 0, 0), Math.Min(Stroke(dx, dy, 0, 0, 4, 3), Math.Min(Stroke(dx, dy, 4, 3, 3, 6.6), Math.Min(Stroke(dx, dy, 3, 6.6, -2, 7.4), Stroke(dx, dy, -2, 7.4, -4.4, 4.4)))))); break;
                case 3: ink = Math.Min(Stroke(dx, dy, 0, -1.4, 0, 7), Dist(dx, dy + 7)); break;
                case 5: ink = Math.Min(Stroke(ax, ay, 3, 0, 3, 7), Stroke(ax, ay, 0, 3, 7, 3)); break;
                case 6: ink = Math.Min(Stroke(dx, dy, -5, -7, 5, 7), Math.Min(Math.Abs(Dist(dx + 5, dy - 4.4) - 2), Math.Abs(Dist(dx - 5, dy + 4.4) - 2))); break;
                case 7: ink = Math.Min(Stroke(ax, ay, 0, 0, 0, 7), Stroke(ax, ay, 0, 0, 6, 3.5)); break;
                case 8: ink = Stroke(dx, dy, -4, -7, 4, 7); break;
                case 10: ink = Arrow(dx, dy, 7); break;
                case 11: ink = Arrow(dy, dx, 7); break;
                case 12: ink = Dist(dx, ay - 4) - 0.6; break;
                case 13: ink = Arrow(-dx, dy, 7); break;
                case 14: case 4: ink = Stroke(ax, dy, 6, -3, 0, 4); break;
                default:
                    // The wide ones: enter, tab, shift, the space bar.
                    ink = row % 3 == 0 ? Math.Min(Arrow(-dx, dy + 2, 12), Stroke(dx, dy, 12, -2, 12, 6)) : row % 3 == 1 ? Math.Min(Arrow(dx, dy, 12), Stroke(dx, dy, 16, -5, 16, 5)) : Math.Min(Stroke(dx, dy, -14, -4, 14, -4), Stroke(ax, dy, 14, -4, 14, 2));
                    break;
            }
            return Mix(c, Rgb(0xa3add2), Cover(ink - 1.2));
        }
    }
}
