using System;
using System.Collections.Generic;
using System.Linq;

namespace CubeHaul.Gameplay.Environments
{
    /// <summary>The solids a prop model is made of: Unity's cube and cylinder, and a ball, a cone, a pyramid and a dome made in code (PropBuilder).</summary>
    public enum PartShape
    {
        Box,
        Cylinder,
        Ball,
        Cone,
        Pyramid,
        /// <summary>The upper half of a ball, flat side down.</summary>
        Dome,
    }

    /// <summary>
    /// One solid of a prop model, design units: centered at (<see cref="X"/>, <see cref="Y"/> up, <see cref="Z"/> towards
    /// the far side), <see cref="W"/> across, <see cref="H"/> along its own axis, <see cref="D"/> deep, turned as Unity's
    /// <c>Quaternion.Euler(Pitch, Yaw, Roll)</c>. <see cref="Color"/> null: the prop's own color.
    /// </summary>
    public readonly struct PropPart
    {
        public PropPart(PartShape shape, double x, double y, double z, double w, double h, double d, string color, double pitch, double yaw, double roll)
        {
            Shape = shape;
            X = x;
            Y = y;
            Z = z;
            W = w;
            H = h;
            D = d;
            Color = color;
            Pitch = pitch;
            Yaw = yaw;
            Roll = roll;
        }

        public PartShape Shape { get; }
        public double X { get; }
        public double Y { get; }
        public double Z { get; }
        public double W { get; }
        public double H { get; }
        public double D { get; }
        public string Color { get; }
        public double Pitch { get; }
        public double Yaw { get; }
        public double Roll { get; }

        /// <summary>Half the size of the part's turned box along x, y and z (what Unity's Renderer.bounds gives).</summary>
        public (double x, double y, double z) Reach()
        {
            const double Rad = Math.PI / 180;
            double cx = Math.Cos(Pitch * Rad), sx = Math.Sin(Pitch * Rad), cy = Math.Cos(Yaw * Rad), sy = Math.Sin(Yaw * Rad);
            double cz = Math.Cos(Roll * Rad), sz = Math.Sin(Roll * Rad);
            // Ry * Rx * Rz, Unity's order; the reach of a turned box is the absolute matrix times its half size.
            double w = W / 2, h = H / 2, d = D / 2;
            return (Math.Abs(cy * cz + sy * sx * sz) * w + Math.Abs(sy * sx * cz - cy * sz) * h + Math.Abs(sy * cx) * d,
                Math.Abs(cx * sz) * w + Math.Abs(cx * cz) * h + Math.Abs(sx) * d,
                Math.Abs(cy * sx * sz - sy * cz) * w + Math.Abs(sy * sz + cy * sx * cz) * h + Math.Abs(cy * cx) * d);
        }
    }

    /// <summary>
    /// The decoration of the shelf themes, Fruits and Food as plain data (docs/ENVIRONMENTS.md §1.4): each kind a short list of solids, original
    /// to this game, built by the presentation's PropBuilder. A kind's box (<see cref="PropShape"/>) is measured from its
    /// parts, so a model can never stick out of it, and the model is moved to stand on the ground in its middle. Models face
    /// the camera (-z). Engine-free.
    /// </summary>
    public static partial class PropModels
    {
        static readonly Dictionary<string, PropPart[]> Models = new Dictionary<string, PropPart[]>(StringComparer.Ordinal);
        static readonly List<PropShape> Measured = new List<PropShape>();

        /// <summary>Every model's box, in order.</summary>
        public static IReadOnlyList<PropShape> Shapes => Measured;

        public static bool TryGet(string kind, out IReadOnlyList<PropPart> parts)
        {
            bool found = Models.TryGetValue(kind ?? "", out PropPart[] p);
            parts = p;
            return found;
        }

        static void Add(string kind, params PropPart[][] parts)
        {
            PropPart[] all = parts.SelectMany(p => p).ToArray();
            double x0 = double.MaxValue, y0 = double.MaxValue, z0 = double.MaxValue, x1 = double.MinValue, y1 = double.MinValue, z1 = double.MinValue;
            foreach (PropPart p in all)
            {
                (double rx, double ry, double rz) = p.Reach();
                x0 = Math.Min(x0, p.X - rx);
                x1 = Math.Max(x1, p.X + rx);
                y0 = Math.Min(y0, p.Y - ry);
                y1 = Math.Max(y1, p.Y + ry);
                z0 = Math.Min(z0, p.Z - rz);
                z1 = Math.Max(z1, p.Z + rz);
            }
            // Every model stands on the ground in the middle of its box, whatever its parts were drawn around.
            double cx = (x0 + x1) / 2, cz = (z0 + z1) / 2;
            all = all.Select(p => new PropPart(p.Shape, p.X - cx, p.Y - y0, p.Z - cz, p.W, p.H, p.D, p.Color, p.Pitch, p.Yaw, p.Roll)).ToArray();
            Models.Add(kind, all);
            Measured.Add(new PropShape(kind, Math.Round(x1 - x0, 3), Math.Round(z1 - z0, 3), Math.Round(y1 - y0, 3)));
        }

        // ---- Solids ----

        static PropPart[] One(PartShape s, double x, double y, double z, double w, double h, double d, string color, double pitch, double yaw, double roll) =>
            new[] { new PropPart(s, x, y, z, w, h, d, color, pitch, yaw, roll) };

        static PropPart[] Box(double x, double y, double z, double w, double h, double d, string color = null, double yaw = 0, double roll = 0, double pitch = 0) =>
            One(PartShape.Box, x, y, z, w, h, d, color, pitch, yaw, roll);

        /// <summary>An upright cylinder.</summary>
        static PropPart[] Cyl(double x, double y, double z, double w, double h, string color = null, double roll = 0, double pitch = 0) =>
            One(PartShape.Cylinder, x, y, z, w, h, w, color, pitch, 0, roll);

        /// <summary>A cylinder lying along x.</summary>
        static PropPart[] Rod(double x, double y, double z, double length, double w, string color = null) =>
            One(PartShape.Cylinder, x, y, z, w, length, w, color, 0, 0, 90);

        /// <summary>A disc facing the camera (a wheel, a dial): a cylinder lying along z.</summary>
        static PropPart[] Disc(double x, double y, double z, double w, double thick, string color = null) =>
            One(PartShape.Cylinder, x, y, z, w, thick, w, color, 90, 0, 0);

        static PropPart[] Ball(double x, double y, double z, double w, string color = null, double h = 0, double d = 0) =>
            One(PartShape.Ball, x, y, z, w, h > 0 ? h : w, d > 0 ? d : w, color, 0, 0, 0);

        static PropPart[] Cone(double x, double y, double z, double w, double h, string color = null, double roll = 0, double pitch = 0) =>
            One(PartShape.Cone, x, y, z, w, h, w, color, pitch, 0, roll);

        static PropPart[] Pyr(double x, double y, double z, double w, double h, double d, string color = null, double yaw = 0, double roll = 0, double pitch = 0) =>
            One(PartShape.Pyramid, x, y, z, w, h, d, color, pitch, yaw, roll);

        static PropPart[] Dome(double x, double y, double z, double w, double h, string color = null, double d = 0) =>
            One(PartShape.Dome, x, y, z, w, h, d > 0 ? d : w, color, 0, 0, 0);

        /// <summary>The same part to the left and to the right (its roll mirrored).</summary>
        static PropPart[] Both(PropPart[] one) =>
            one.SelectMany(p => new[] { p, new PropPart(p.Shape, -p.X, p.Y, p.Z, p.W, p.H, p.D, p.Color, p.Pitch, -p.Yaw, -p.Roll) }).ToArray();

        /// <summary>A part for each of n steps.</summary>
        static PropPart[] Row(int n, Func<int, PropPart[]> part) => Enumerable.Range(0, n).SelectMany(part).ToArray();

        /// <summary>n parts around the point (x, y) facing the camera (petals, teeth, spokes); the part gets the angle in degrees, 0 to the right.</summary>
        static PropPart[] Ring(int n, double x, double y, double radius, Func<double, double, double, PropPart[]> part) =>
            Row(n, k =>
            {
                double a = 360.0 * k / n, r = a * Math.PI / 180;
                return part(x + radius * Math.Cos(r), y + radius * Math.Sin(r), a);
            });

        /// <summary>The same around an upright axis: (x, z, angle).</summary>
        static PropPart[] Around(int n, double radius, Func<double, double, double, PropPart[]> part) => Ring(n, 0, 0, radius, part);

        /// <summary>A five-pointed star facing the camera, its points <paramref name="s"/> from the center.</summary>
        static PropPart[] StarShape(double x, double y, double z, double s, double thick, string color = null) =>
            Row(5, k =>
            {
                double a = (90 + 72 * k) * Math.PI / 180;
                return Pyr(x + 0.52 * s * Math.Cos(a), y + 0.52 * s * Math.Sin(a), z, 0.72 * s, 0.96 * s, thick, color, 0, 72 * k);
            }).Concat(Disc(x, y, z, 0.8 * s, thick, color)).ToArray();

        /// <summary>A heart facing the camera, <paramref name="s"/> across its square, its point at the bottom.</summary>
        static PropPart[] HeartShape(double x, double y, double z, double s, double thick, string color = null)
        {
            double k = s * 0.3536;
            return Box(x, y, z, s, s, thick, color, 0, 45).Concat(Disc(x - k, y + k, z, s, thick, color)).Concat(Disc(x + k, y + k, z, s, thick, color)).ToArray();
        }

        /// <summary>
        /// A feature on a ball's side turned to the camera (55 degrees down): <paramref name="dx"/>, <paramref name="dy"/>
        /// from the middle of the face as the player sees it. The ball: its center's height and its radius.
        /// </summary>
        static PropPart[] OnFace(double y, double radius, double dx, double dy, double w, string color, double h = 0)
        {
            double sin = Math.Sin(55 * Math.PI / 180), cos = Math.Cos(55 * Math.PI / 180), n = Math.Sqrt(radius * radius - dx * dx - dy * dy);
            return One(PartShape.Ball, dx, y + dy * cos + n * sin, dy * sin - n * cos, w, h > 0 ? h : w, 1.6, color, 55, 0, 0);
        }

        static PropPart[] Wheels(double x, double z, double w, double thick = 2) =>
            Both(Disc(x, w / 2, -z, w, thick, "charcoal")).Concat(Both(Disc(x, w / 2, z, w, thick, "charcoal"))).ToArray();

        static PropModels()
        {
            Learning();
            Outside();
            Travel();
            Creatures();
            Parties();
            Indoors();
            Treats();
            Family();
            Fathers();
            Street();
            Commute();
            Icons();
            Packing();
            Bedroom();
            Mishaps();
            Celebrations();
            Barbershop();
            Grocery();
            Hobbies();
            // PropModels.Daily.cs
            Shops();
            Bazaar();
            Social();
            Signs();
            Laundry();
            Chores();
            Weekend();
            Seasons();
            Cafe();
            Delivery();
            Gym();
            Keys();
        }

        // ---- Mathematics, geometry, science, school ----

        static void Learning()
        {
            Add("abacus", Box(0, 1, 0, 30, 2, 8, "woodDark"), Both(Box(14, 14, 0, 2, 25, 3, "woodDark")), Box(0, 27, 0, 30, 2, 3, "woodDark"),
                Row(4, k => Rod(0, 6 + 5.5 * k, 0, 27, 0.7, "metal")),
                Row(4, k => Row(4, i => Ball((i < 1 + k ? -11 + 3.6 * i : 11 - 3.6 * (3 - i)), 6 + 5.5 * k, 0, 4.4, new[] { "paintRed", "paintYellow", "paintBlue", "paintGreen" }[k], 4.8))));
            Add("plus-sign", Box(0, 10, 0, 20, 7, 7), Box(0, 10, 0, 7, 20, 7));
            Add("times-sign", Box(0, 9.55, 0, 21, 6, 7, null, 0, 45), Box(0, 9.55, 0, 21, 6, 7, null, 0, -45));
            Add("equals-sign", Box(0, 3, 0, 18, 4, 7), Box(0, 12, 0, 18, 4, 7), Both(Box(7, 7.5, 0, 1, 5, 2, "paper")), Box(0, 0.5, 0, 16, 1, 8, "paper"));
            Add("dice", Box(0, 6, 0, 12, 12, 12), Disc(0, 6, -6, 3, 0.4, "paper"), Both(Cyl(3, 12, 3, 2.6, 0.4, "paper")), Both(Cyl(3, 12, -3, 2.6, 0.4, "paper")), Cyl(0, 12, 0, 2.6, 0.4, "paper"));
            Add("chalkboard", Both(Box(12, 12, 1, 2, 24, 2, "woodDark")), Box(0, 19, 0, 34, 22, 2, "woodLight"), Box(0, 19, -0.8, 31, 19, 1.4, "chalk"),
                Box(-7, 22, -1.6, 9, 1.4, 0.4, "snow"), Box(-7, 18, -1.6, 12, 1.4, 0.4, "snow"), Box(8, 20, -1.6, 1.4, 8, 0.4, "snow"), Box(8, 20, -1.6, 8, 1.4, 0.4, "snow"), Box(0, 8.4, -2, 26, 1, 3, "woodDark"));

            Add("pyramid", Pyr(0, 11, 0, 24, 22, 24), Box(0, 0.4, 0, 25, 0.8, 25, "paper"));
            Add("cone-solid", Cone(0, 12, 0, 18, 24), Cyl(0, 0.4, 0, 20, 0.8, "paper"));
            Add("ball-solid", Ball(0, 9.4, 0, 18), Cyl(0, 0.6, 0, 11, 1.2, "paper"));
            Add("cube-stack", Box(0, 6, 0, 12, 12, 12), Box(0, 16, 0, 8, 8, 8, "paper", 30), Box(0, 22.5, 0, 5, 5, 5, null, 60));
            Add("star-solid", Cyl(0, 1, 0, 11, 2, "paper"), StarShape(0, 14, 0, 11, 5), Cyl(0, 3.6, 0, 1.6, 5, "metal"));
            Add("compass", Both(Box(4, 13, 0, 1.8, 26, 1.8, "metal", 0, 17)), Disc(0, 26, 0, 5, 3), Box(0, 30, 0, 1.6, 6, 1.6, "graphite"), Box(0, 13, 0.4, 8, 1.2, 1.2));

            Add("flask", Cone(0, 8, 0, 17, 16), Cyl(0, 1, 0, 17, 2), Cyl(0, 15, 0, 5, 12, "glass"), Cyl(0, 21.4, 0, 6.6, 1.4, "snow"), Ball(3, 24, 0, 2.6, "paper"), Ball(-1, 26.5, 0, 1.8, "paper"));
            Add("round-flask", Ball(0, 8.5, 0, 16), Cyl(0, 0.7, 0, 10, 1.4, "metal"), Cyl(0, 18.5, 0, 4.4, 9, "glass"), Cyl(0, 23, 0, 6, 1.2, "snow"));
            Add("test-tubes", Box(0, 1, 0, 26, 2, 9, "woodLight"), Box(0, 9, 0, 26, 1.6, 9, "woodLight"), Both(Box(12.2, 5, 0, 1.6, 8, 9, "woodLight")),
                Row(4, k => Cyl(-8.4 + 5.6 * k, 6.5, 0, 3.6, 10, new[] { "coral", "gold", "teal", "plum" }[k])), Row(4, k => Cyl(-8.4 + 5.6 * k, 14.5, 0, 3.8, 6, "glass")));
            Add("element-tile", Box(0, 9, 0, 18, 18, 4), Box(0, 9, -2.1, 15, 15, 0.4, "paper"), Box(-2.5, 8, -2.4, 6, 8, 0.4), Box(-2, 8, -2.6, 3, 4, 0.4, "paper"), Box(4, 6.5, -2.4, 3.4, 5, 0.4), Box(-4, 14.4, -2.4, 4, 1.4, 0.4));
            Add("atom", Cyl(0, 1, 0, 11, 2, "graphite"), Cyl(0, 5, 0, 1.6, 8, "metal"), Ball(0, 15, 0, 7), Row(3, k => Box(0, 15, 0, 25, 0.9, 5, "metal", 0, -60 + 60 * k)),
                Ball(12, 15, 0, 3.4, "paintBlue"), Both(Ball(6, 25.4, 0, 3.4, "paintBlue")));

            Add("microscope", Box(0, 1.5, 0, 16, 3, 18, "charcoal"), Box(0, 12, 6, 4, 20, 4), Box(0, 9, -1, 12, 1.4, 12, "charcoal"), Box(0, 21, 2, 4.4, 4, 10), Cyl(0, 17.5, -3, 4.6, 12, "snow"), Cyl(0, 26, -3, 3.6, 6, "charcoal"),
                Cyl(0, 11, -3, 2.4, 2, "metal"), Both(Rod(3.2, 14, 6, 2, 4, "metal")));
            Add("petri-dish", Cyl(0, 1.2, 0, 17, 2.4, "glass"), Cyl(0, 2, 0, 14.6, 1.4, "snow"), Ball(-2.6, 2.7, 1.6, 5.4, null, 1.6), Ball(3, 2.7, -2, 4, null, 1.4), Ball(3, 2.7, 3.4, 2.6, "plum", 1.2));
            Add("cell-model", Ball(0, 6, 0, 24, null, 12, 22), Ball(1, 10, -3, 9, "rose", 7), Ball(1, 13, -4, 3.6, "plum", 2.4), Both(Ball(7.5, 9, 1, 4.4, "gold", 3)), Ball(-2, 11, 5, 4, "teal", 3));
            Add("virus", Ball(0, 11, 0, 12), Ring(8, 0, 11, 7.4, (x, y, a) => Cyl(x, y, 0, 1.4, 4, null, a - 90)), Ring(8, 0, 11, 9.4, (x, y, a) => Ball(x, y, 0, 3, "gold")), Cyl(0, 14, -6, 1.6, 3, null, 0, -60));

            Add("school-bus", Box(0, 9.5, 0, 34, 12, 14, "gold"), Box(-1, 17, 0, 31, 4, 13, "gold"), Box(0, 13, -7.1, 27, 4, 0.4, "glass"), Box(0, 7, -7.1, 34, 1.2, 0.4, "charcoal"), Box(15, 11, 0, 5, 5, 12, "glass"), Wheels(9.5, 6.4, 7));
            Add("backpack", Box(0, 9, 0, 17, 18, 9), Ball(0, 18, 0, 17, null, 8, 9), Box(0, 6.5, -5, 12, 8, 3, "paper"), Box(0, 9.6, -6.7, 9, 1, 0.6, "gold"), Both(Box(9, 7, 0, 2.4, 9, 5, "paper")), Box(0, 22.4, 0, 5, 1.6, 1.6));
            Add("apple", Ball(0, 6.5, 0, 14, null, 13), Cyl(0.4, 14, 0, 1.2, 4, "bark", -10), Ball(3.4, 14.6, 0, 5, "leaf", 1.6, 2.6));
            Add("globe", Cyl(0, 1, 0, 13, 2, "woodDark"), Cyl(0, 4, 0, 2, 5, "metal"), Ball(0, 15.5, 0, 18), Ball(-3, 18, -5, 8, "leaf", 7, 7), Ball(4, 12, -5.6, 6, "leaf", 7, 6), Ball(3.5, 21, -2, 6, "leaf", 4, 6), Cyl(0, 25.4, 0, 2, 2.4, "metal"));
            Add("grad-cap", Cyl(0, 3.5, 0, 14, 7), Box(0, 7.7, 0, 20, 1.2, 20, null, 45), Ball(0, 8.7, 0, 2, "gold"), Box(6, 8.6, -3, 12, 0.6, 0.8, "gold", 26), Box(11.4, 5.4, -5.6, 1.6, 6, 1.6, "gold"));
            Add("diploma", Rod(0, 3.4, 0, 26, 6.4, "paper"), Rod(0, 3.4, 0, 4, 7), Disc(0, 4, -4, 6, 1, "gold"), Both(Box(1.8, 1.6, -4.4, 2, 3.2, 0.6)));
            Add("book-stack", Box(0, 2.2, 0, 26, 4.4, 18), Box(0.8, 2.2, -0.6, 25.4, 3, 17.6, "paper"), Box(-1, 6.4, 0, 23, 4, 17, "paintBlue", 8), Box(1, 10.2, 0, 21, 3.6, 15, "gold", -7), Box(0, 13.6, 0, 18, 3.2, 14, "teal", 4));
            Add("campus-hall", Box(0, 1.2, 0, 40, 2.4, 24, "stone"), Box(0, 12, 2, 34, 19, 17, "wallCream"), Row(5, k => Cyl(-14 + 7 * k, 11.5, -8.4, 2.6, 18.4, "snow")), Box(0, 22, -1, 38, 2.6, 22, "snow"),
                Box(0, 25.5, 1, 26, 5, 16, "stone"), Dome(0, 31, 1, 14, 7), Cyl(0, 36, 1, 1.6, 3, "gold"), Box(0, 7.5, -6.7, 5, 11, 0.6, "woodDark"));
        }

        // ---- Space, weather, land, farm, park ----

        static void Outside()
        {
            Add("ringed-planet", Cyl(0, 1, 0, 11, 2, "graphite"), Cyl(0, 5, 0, 1.4, 8, "metal"), Ball(0, 17, 0, 17), Cyl(0, 17, 0, 29, 0.8, "gold", 16), Cyl(0, 17.1, 0, 23, 1.1, "night", 16), Ball(0, 17, 0, 17.4, null, 6));
            Add("small-planet", Cyl(0, 0.8, 0, 8, 1.6, "graphite"), Cyl(0, 4, 0, 1.2, 6, "metal"), Ball(0, 12, 0, 13), Ball(-2.4, 14.6, -4, 5, "paper", 3.4), Ball(3, 10, -4.4, 4.6, "stone", 3.6));
            Add("sun-model", Cyl(0, 0.8, 0, 10, 1.6, "graphite"), Cyl(0, 4.4, 0, 1.6, 7, "metal"), Ball(0, 17, 0, 14, "paintYellow"), Ring(8, 0, 17, 10, (x, y, a) => Pyr(x, y, 0, 4, 5, 2, "gold", 0, a - 90)));
            Add("telescope", Both(Box(5, 7, 0, 1.4, 15, 1.4, "woodDark", 0, 24)), Box(0, 7, 5, 1.4, 15, 1.4, "woodDark", 0, 0, -20), Cyl(0, 15, 0, 3, 3, "metal"),
                Cyl(0, 20, 0, 6, 22, null, -62), Cyl(11.6, 26.2, 0, 7.4, 4, "metal", -62), Cyl(-10.6, 14.4, 0, 3.6, 4, "charcoal", -62));
            Add("rocket", Cyl(0, 17, 0, 11, 22, "snow"), Cone(0, 33, 0, 11, 11), Cyl(0, 5, 0, 7, 3, "charcoal"), Both(Pyr(7, 9, 0, 6, 14, 2)), Pyr(0, 9, -7, 2, 14, 6), Disc(0, 22, -5.4, 6, 1, "metal"), Disc(0, 22, -5.8, 4, 1, "ice"), Cyl(0, 11, 0, 11.4, 2),
                Cone(0, 2.5, 0, 6, 5, "pumpkin"));
            Add("moon-dome", Cyl(0, 1.5, 0, 28, 3, "metal"), Dome(0, 9, 0, 26, 13, "snow"), Box(0, 5, -12, 9, 10, 6, "metal"), Box(0, 4.4, -15.2, 6, 8, 0.6), Both(Ball(8, 10, -8, 4, "ice", 4, 3)), Cyl(0, 18, 0, 1, 5, "metal"), Ball(0, 20.6, 0, 2.4));
            Add("flag", Cyl(-5, 10, 0, 1.2, 20, "metal"), Box(1.4, 15.8, 0, 11.8, 7.4, 0.8), Ball(-5, 20.4, 0, 2, "gold"), Cyl(-5, 0.6, 0, 6, 1.2, "stone"), Box(1.4, 15.8, 0, 12, 2, 1, "snow"));
            Add("radar-dish", Box(0, 1.5, 0, 12, 3, 12, "graphite"), Cyl(0, 7, 0, 3, 9, "metal"), Cyl(0, 17, -1, 22, 1.6, "snow", 0, -50), Cyl(0, 18, -2.2, 17, 1.4, null, 0, -50), Cyl(0, 21, -5.4, 1, 9, "metal", 0, -50), Ball(0, 23.6, -8.6, 2.6, "coral"));
            Add("space-rock", Ball(0, 4, 0, 13, null, 9, 11), Ball(4, 6, -1, 7, null, 7), Cyl(-2.6, 7.6, -2.2, 3.6, 1.2, "charcoal"), Cyl(4.6, 9, -1.6, 2.4, 1, "charcoal"));

            Add("umbrella", Cyl(0, 9, 0, 1.2, 18, "woodDark"), Dome(0, 20, 0, 18, 7), Cyl(0, 25, 0, 1, 3, "woodDark"), Around(8, 7.6, (x, z, a) => One(PartShape.Ball, x, 19, z, 15, 3.4, 9.6, a % 90 == 0 ? null : "paper", 0, -a, -20)), Box(1.6, 0.6, 0, 4, 1.2, 1.2, "woodDark"));
            Add("rain-cloud", Ball(0, 20, 0, 16, "snow", 12), Both(Ball(8, 18, 0, 12, "snow", 9)), Ball(4, 23, 1, 11, "snow", 9), Box(0, 16, 0, 20, 3, 9), Row(4, k => Cyl(-7.5 + 5 * k, k % 2 == 0 ? 8 : 6, 0, 1.4, k % 2 == 0 ? 16 : 12, "sky")));
            Add("wind-vane", Cyl(0, 11, 0, 1.4, 22, "charcoal"), Cyl(0, 1, 0, 9, 2, "stone"), Rod(0, 23, 0, 18, 1.4), Pyr(11, 23, 0, 6, 5, 2, null, 0, -90), Box(-8.6, 23, 0, 5, 6, 1), Box(0, 17, 0, 12, 1, 1, "charcoal"), Box(0, 17, 0, 1, 1, 12, "charcoal"), Ball(0, 26, 0, 3.4, "gold"));
            Add("anemometer", Cyl(0, 1, 0, 8, 2, "stone"), Cyl(0, 11, 0, 1.4, 20, "metal"), Box(0, 21.6, 0, 20, 0.8, 0.8, "metal"), Box(0, 21.6, 0, 0.8, 0.8, 18, "metal"), Both(Ball(10, 21.6, 0, 5.4)), Ball(0, 21.6, 9, 5.4), Ball(0, 21.6, -9, 5.4));
            Add("cloud", Ball(0, 7, 0, 17, "snow", 14, 13), Both(Ball(8.6, 5, 0, 13, "snow", 10, 11)), Ball(5, 9.6, 0, 11, "snow", 10), Box(0, 1.6, 0, 22, 3.2, 9, "glass"));
            Add("kite", Box(0, 21, 0, 14, 14, 1, null, 0, 45), Box(0, 21, -0.6, 19.6, 0.8, 0.6, "paper"), Box(0, 21, -0.6, 0.8, 19.6, 0.6, "paper"), Cyl(0, 5.6, 0, 0.8, 11, "woodDark"), Both(Pyr(2, 9, 0, 3, 4, 1, "gold", 0, 90)), Both(Pyr(2, 5, 0, 3, 4, 1, "rose", 0, 90)), Cyl(0, 0.6, 0, 6, 1.2, "woodDark"));
            Add("hot-air-balloon", Ball(0, 27, 0, 22, null, 23), Ball(0, 27, 0, 22.4, "paper", 6), Cyl(0, 15.6, 0, 9, 3, "paper"), Both(Cyl(3.2, 10, -3, 0.6, 10, "bark")), Both(Cyl(3.2, 10, 3, 0.6, 10, "bark")), Box(0, 3.2, 0, 8.6, 6.4, 8.6, "woodLight"), Box(0, 6.4, 0, 9.4, 1.2, 9.4, "woodDark"));
            Add("rainbow", Row(4, k => RainbowBand(15 - 2.4 * k, new[] { "coral", "gold", "leafLight", "sky" }[k])), Both(Ball(12, 3.4, 0, 12, "snow", 7, 8)), Both(Ball(8, 3, -1.4, 8, "snow", 6)));

            Add("carrot", Cone(0, 5, 0, 8, 10, "pumpkin", 180), Ball(0, 9.4, 0, 8, "pumpkin", 4), Cyl(0, 14, 0, 1.6, 8, "leaf"), Both(Cyl(2.4, 13.4, 0, 1.6, 8, "leafDark", -24)), Cyl(0, 13, -1.8, 1.4, 6, "leafLight", 0, -24), Cyl(0, 0.8, 0, 12, 1.6, "soil"));
            Add("cabbage", Ball(0, 6, 0, 12, "leafLight", 11), Around(6, 5, (x, z, a) => Ball(x, 4, z, 8, "leaf", 7)), Cyl(0, 0.8, 0, 13, 1.6, "soil"));
            Add("crop-crate", Box(0, 1, 0, 26, 2, 15, "woodDark"), Box(0, 3.4, -7, 26, 2.4, 1, "woodLight"), Box(0, 6.8, -7, 26, 2.4, 1, "woodLight"), Box(0, 5, 7, 26, 7, 1, "woodLight"), Both(Box(12.5, 5, 0, 1, 7, 14, "woodLight")),
                Row(4, k => Ball(-9 + 6 * k, 7.6, -2.6, 6.6)), Row(3, k => Ball(-6 + 6 * k, 8.6, 3, 6.6)));
            Add("scarecrow", Cyl(0, 12, 0, 1.8, 24, "bark"), Box(0, 18, 0, 26, 1.8, 1.8, "bark"), Box(0, 15.6, -0.4, 11, 11, 5), Both(Box(8.6, 18, -0.2, 8, 4.4, 4)), Ball(0, 25.4, -0.4, 8, "sand"), Cyl(0, 29, -0.4, 13, 1, "gold"), Cone(0, 32, -0.4, 8, 6, "gold"), Box(0, 13, -3.1, 4, 4, 0.4, "paintYellow"), Both(Ball(1.7, 26, -4, 1.2, "charcoal")));
            Add("barn", Box(0, 9, 0, 30, 18, 24), Pyr(0, 23, 0, 34, 10, 27, "charcoal"), Box(0, 6.5, -12.2, 12, 13, 0.6, "snow"), Box(0, 6.5, -12.5, 10, 11, 0.6), Box(0, 6.5, -12.9, 13.5, 1.2, 0.4, "snow", 0, 45), Box(0, 6.5, -12.9, 13.5, 1.2, 0.4, "snow", 0, -45), Box(0, 16, -12.2, 5, 3.4, 0.6, "snow"));

            Add("giant-mushroom", Cyl(0, 9, 0, 6, 18, "petalWhite"), Dome(0, 21, 0, 21, 9), Cyl(0, 16.4, 0, 20, 1, "paper"), Ball(0, 25, -2, 5, "snow", 2.6), Both(Ball(6, 22.4, -2.6, 4.4, "snow", 2.8)), Ball(0.6, 20.4, -8.6, 4, "snow", 3), Ball(6, 2, -3, 5, null, 4), Ball(0, 0.6, 0, 12, "leaf", 1.6));
            Add("tulip", Cyl(0, 6, 0, 1.4, 12, "leafDark"), Ball(0, 15, 0, 8, null, 9), Both(Cone(2.4, 18.4, 0, 4, 5)), Cone(0, 18.8, -1.4, 4, 5), Both(Ball(2.6, 5, 0, 2.6, "leaf", 10, 1.6)));
            Add("sunflower", Cyl(0, 11, 0, 1.6, 22, "leafDark"), Ring(10, 0, 24, 6.4, (x, y, a) => Ball(x, y, 0, 5.4, "paintYellow", 5.4, 1.8)), Disc(0, 24, -0.4, 9, 2.4, "cocoa"), Both(Ball(4, 10, 0, 8, "leaf", 2.4, 4)));
            Add("daisy", Cyl(0, 4.5, 0, 1.2, 9, "leafDark"), Ring(8, 0, 12, 3.8, (x, y, a) => Ball(x, y, 0, 3.6, null, 3.6, 1.4)), Disc(0, 12, -0.4, 4, 1.8, "gold"), Ball(2.2, 4, 0, 4, "leaf", 1.4, 2));
            Add("beehive", Cyl(0, 1, 0, 14, 2, "woodDark"), Row(5, k => Ball(0, 5 + 4 * k, 0, new[] { 15.0, 16.5, 15, 12, 7.5 }[k], k % 2 == 0 ? "gold" : "sand", 6)), Disc(0, 7.4, -7.4, 4.4, 1.6, "cocoa"), Both(Ball(10, 20, -2, 2.6, "paintYellow", 2, 2)));

            Add("watering-can", Cyl(0, 6, 0, 13, 12), Cyl(0, 12.2, 0, 11, 0.8, "charcoal"), Cyl(9.6, 9, 0, 2.2, 13, null, -48), Cyl(15, 14, 0, 6, 1.6, "metal", -48), Both(Box(4.4, 15.4, 0, 1.4, 6, 1.4)), Box(0, 18.4, 0, 10, 1.4, 1.4), Box(-9, 7, 0, 5, 1.4, 1.4), Box(-11.4, 5, 0, 1.4, 5, 1.4), Box(-9, 3, 0, 5, 1.4, 1.4));
            Add("wheelbarrow", Pyr(1, 9, 0, 22, 14, 16, null, 0, 180), Box(1, 14.4, 0, 22, 1.6, 16), Ball(1, 15, 0, 19, "soil", 5, 13), Disc(12.4, 3.6, 0, 7.2, 2.4, "charcoal"), Row(2, k => Rod(-3, 7, k == 0 ? -5 : 5, 28, 1.2, "woodDark")), Row(2, k => Box(-6, 3.4, k == 0 ? -5 : 5, 1.4, 6.8, 1.4, "metal")));
            Add("potted-plant", Cyl(0, 3.6, 0, 9, 7.2, "brick"), Cyl(0, 7.4, 0, 11, 1.8, "brick"), Ball(0, 13.6, 0, 11), Both(Ball(4.4, 11.4, -1, 7)), Ball(1, 17.6, 0, 7, "leafLight"));
            Add("shovel", Cyl(0, 15, 0, 1.6, 20, "woodLight"), Box(0, 25.4, 0, 6.4, 1.6, 1.6), Box(0, 4, 0, 8, 7, 1.4, "metal"), Ball(0, 1.6, 0, 9, "soil", 3.2));
            Add("cactus", Cyl(0, 3, 0, 10, 6, "brick"), Cyl(0, 6.2, 0, 11.4, 1.4, "brick"), Cyl(0, 14, 0, 6.4, 15), Ball(0, 21.6, 0, 6.4), Both(Rod(4.6, 12.8, 0, 5, 3)), Both(Cyl(7, 15.6, 0, 3, 6)), Both(Ball(7, 18.6, 0, 3)), Ball(0, 25, 0, 3.4, "petalPink", 2.4));
            Add("monstera", Cyl(0, 4, 0, 10, 8, "paper"), Cyl(0, 8, 0, 11, 1.4, "sand"), Both(Cyl(3.4, 14, 0, 1, 13, "leafDark", -28)), Cyl(0, 15, 0, 1, 14, "leafDark"), Both(Ball(8.6, 20, 0, 11, null, 8, 3)), Ball(0, 25, 0.6, 12, null, 9, 3), Both(Ball(5, 13.4, -3, 8, "leaf", 6, 2.4)));
            Add("bonsai", Box(0, 2, 0, 18, 4, 11, "navy"), Box(0, 4.2, 0, 16, 0.8, 9, "soil"), Cyl(-1, 8.4, 0, 2.6, 9, "bark", 18), Cyl(1, 14, 0, 2, 7, "bark", -30), Ball(-5.6, 14.6, 0, 11, null, 5.4), Ball(5.4, 19, 0, 13, null, 6.4), Ball(-1, 22.6, 0, 9, "leaf", 5));
            Add("glasshouse", Box(0, 1, 0, 32, 2, 22, "stone"), Box(0, 9, 0, 30, 14, 20, "glass"), Pyr(0, 20, 0, 32, 8, 22, "ice"), Row(5, k => Box(-14 + 7 * k, 9, -10.2, 1, 14, 0.6, "snow")), Box(0, 16, 0, 31, 1, 21, "snow"), Box(0, 7, -10.4, 6, 10, 0.4, "leaf"), Ball(0, 24, 0, 2, "snow"));

            Add("ferris-wheel", Both(Box(6, 12, 3, 1.8, 26, 1.8, "metal", 0, 24)), Both(Box(6, 12, -3, 1.8, 26, 1.8, "metal", 0, 24)), Ring(6, 0, 23, 0, (x, y, a) => Box(0, 23, 0, 28, 0.9, 1, "snow", 0, a / 2)), Ring(12, 0, 23, 14, (x, y, a) => Box(x, y, 0, 1.2, 7.4, 1.4, null, 0, a)),
                Row(6, k => Ball(14 * Math.Cos(k * Math.PI / 3), 22 + 14 * Math.Sin(k * Math.PI / 3), 0, 5.4, new[] { "paintRed", "paintYellow", "paintBlue", "paintGreen", "paintLilac", "coral" }[k])), Disc(0, 23, 0, 5, 4, "gold"), Box(0, 0.6, 0, 26, 1.2, 10, "stone"));
            Add("circus-tent", Cyl(0, 6, 0, 26, 12, "paper"), Around(8, 12.4, (x, z, a) => Box(x, 6, z, 4.6, 12, 1.6, null, 90 - a)), Cone(0, 18.5, 0, 31, 13), Cone(0, 19.6, 0, 16, 12, "paper"), Cyl(0, 27, 0, 0.8, 6, "metal"), Box(2.6, 28.8, 0, 5, 2.6, 0.6, "gold"), Pyr(0, 5, -13.2, 7, 10, 2, "charcoal"));
            Add("balloons", Cyl(0, 1.4, 0, 5, 2.8, "stone"), Cyl(0, 10, 0, 0.5, 16, "graphite"), Both(Cyl(2.8, 9, 0, 0.5, 15, "graphite", -20)), Both(Ball(6.4, 20, 0, 9, null, 11)), Ball(0, 24.4, 0, 9.6, "paintYellow", 12), Ball(0, 17.6, -3.6, 8, "paintBlue", 9.6));
            Add("popcorn-cart", Box(0, 8, 0, 18, 9, 11), Both(Disc(6, 3.6, -5.8, 7.2, 1, "gold")), Box(0, 17, 0, 15, 9, 9, "glass"), Ball(0, 15, 0, 13, "petalYellow", 6, 8), Pyr(0, 24, 0, 21, 5, 14), Box(0, 21.4, 0, 19, 1.4, 12, "paper"), Both(Box(7.6, 17, -4.6, 1, 9, 1, "gold")));

            Add("wind-turbine", Cyl(0, 14, 0, 2.6, 28, "snow"), Cyl(0, 0.8, 0, 8, 1.6, "stone"), Disc(0, 28, -1, 3.6, 5, "metal"), Row(3, k => Blade(28, 13, 90 + 120 * k)), Ball(0, 28, -3.8, 3));
            Add("solar-panel", Both(Box(9, 4, 2, 1.4, 8, 1.4, "metal")), Box(0, 9, 0, 28, 1.4, 17, "snow", 0, 0, -32), Box(0, 9.7, -0.5, 26, 1.2, 15, null, 0, 0, -32), Row(3, k => Box(-6.5 + 6.5 * k, 10.1, -0.7, 0.6, 1.2, 15, "snow", 0, 0, -32)), Box(0, 10.1, -0.7, 26, 1.2, 0.6, "snow", 0, 0, -32), Box(0, 0.6, 1, 22, 1.2, 8, "stone"));
            Add("battery", Cyl(0, 9, 0, 11, 18, "charcoal"), Cyl(0, 13.6, 0, 11.4, 9), Cyl(0, 19, 0, 4.4, 2.4, "metal"), Box(0, 14, -5.7, 5, 1.4, 0.8, "snow"), Box(0, 14, -5.7, 1.4, 5, 0.8, "snow"));
            Add("pylon", Both(Box(4, 14, 0, 1.4, 29, 1.4, null, 0, 13)), Box(0, 8, 0, 11, 1, 1), Box(0, 15, 0, 8, 1, 1), Box(0, 21, 0, 22, 1.2, 1.2), Box(0, 27, 0, 16, 1.2, 1.2), Both(Cyl(10, 19, 0, 1.6, 3.4, "teal")), Both(Cyl(7, 25, 0, 1.6, 3.4, "teal")), Box(0, 8, 0, 14, 0.8, 0.8, null, 0, 38), Box(0, 8, 0, 14, 0.8, 0.8, null, 0, -38), Pyr(0, 30.6, 0, 2.6, 5, 2.6));
        }

        /// <summary>One band of a rainbow standing on the ground: short boxes along half a circle.</summary>
        static PropPart[] RainbowBand(double radius, string color) =>
            Row(9, k =>
            {
                double a = Math.PI * (k + 0.5) / 9;
                return Box(radius * Math.Cos(a), 1 + radius * Math.Sin(a), 0, 2.5, radius * 0.38, 3, color, 0, a * 180 / Math.PI);
            });

        /// <summary>A windmill's blade from a hub at this height, along the angle.</summary>
        static PropPart[] Blade(double y, double length, double angle)
        {
            double r = angle * Math.PI / 180;
            return Box(length / 2 * Math.Cos(r), y + length / 2 * Math.Sin(r), -3, length, 2, 0.7, "snow", 0, angle);
        }

        // ---- Streets, building, travel ----

        static void Travel()
        {
            Add("stop-sign", Cyl(0, 9, 0, 1.4, 18, "metal"), Row(2, k => Box(0, 22, 0, 13, 13, 1, "snow", 0, 45 * k)), Row(2, k => Box(0, 22, -0.6, 11.6, 11.6, 0.6, null, 0, 45 * k)), Box(0, 22, -1.1, 10, 2.4, 0.5, "snow"), Cyl(0, 0.6, 0, 6, 1.2, "stone"));
            Add("warning-sign", Cyl(0, 8, 0, 1.4, 16, "metal"), Pyr(0, 20.6, 0, 18, 15, 1.4), Pyr(0, 20, -0.5, 13, 10.6, 1.6, "snow"), Box(0, 19.4, -1.2, 1.6, 4, 0.6, "charcoal"), Box(0, 16.3, -1.3, 1.6, 1.4, 0.6, "charcoal"), Cyl(0, 0.6, 0, 6, 1.2, "stone"));
            Add("round-sign", Cyl(0, 8, 0, 1.4, 16, "metal"), Disc(0, 20, 0, 14, 1.2), Disc(0, 20, -0.4, 10.6, 1.4, "snow"), Box(0, 20, -1.2, 7, 2, 0.6, "charcoal"), Cyl(0, 0.6, 0, 6, 1.2, "stone"));
            Add("traffic-light", Cyl(0, 8, 0, 1.8, 16, "graphite"), Box(0, 23, 0, 8, 18, 6, "charcoal"), Disc(0, 28.4, -3, 4.6, 1.2, "paintRed"), Disc(0, 23, -3, 4.6, 1.2, "paintYellow"), Disc(0, 17.6, -3, 4.6, 1.2, "paintGreen"), Cyl(0, 0.8, 0, 7, 1.6, "stone"), Box(0, 32.4, 0, 9, 0.8, 7, "graphite"));
            Add("road-barrier", Both(Box(10, 5, 0, 1.6, 10, 6, "metal")), Box(0, 9, 0, 28, 4.2, 1.6, "snow"), Row(4, k => Box(-9.6 + 6.4 * k, 9, -0.3, 2.6, 4.4, 1.6, null)), Both(Ball(10, 12.4, 0, 3, "gold")));

            Add("excavator", Box(0, 2.6, 0, 24, 5.2, 14, "charcoal"), Both(Disc(9, 2.6, -7, 4, 0.6, "metal")), Box(-3, 9.4, 0, 16, 8, 12), Box(-5, 16.4, 0, 9, 7, 9, "glass"), Box(-5, 20.4, 0, 10, 1.2, 10), Box(7, 17, 0, 2.6, 17, 2.6, null, 0, -34), Box(14, 18, 0, 2.2, 13, 2.2, null, 0, 24), Box(16, 10.6, 0, 6, 5, 7, "graphite"));
            Add("tower-crane", Box(0, 1.2, 0, 11, 2.4, 11, "concrete"), Box(0, 18, 0, 3.4, 32, 3.4), Row(5, k => Box(0, 6 + 6 * k, -1.8, 4.4, 0.8, 0.6, "snow", 0, k % 2 == 0 ? 40 : -40)), Box(3, 34, 0, 30, 2.2, 2.2), Box(-10, 31.6, 0, 5, 4, 4, "concrete"), Pyr(0, 38, 0, 3.4, 6, 3.4), Cyl(13, 28, 0, 0.6, 10, "graphite"), Box(13, 22, 0, 5, 3, 3, "brick"), Box(3, 31, -1.6, 4, 4, 3, "glass"));
            Add("brick-pile", Box(0, 0.8, 0, 26, 1.6, 14, "woodDark"), Row(3, k => Box(-8 + 8 * k, 3.6, 0, 7.4, 4, 13, "brick")), Row(3, k => Box(-8 + 8 * k, 8, 0, 7.4, 4, 13, "coral")), Row(2, k => Box(-4 + 8 * k, 12.4, 0, 7.4, 4, 13, "brick")));
            Add("cement-mixer", Box(0, 5, 0, 14, 1.8, 9, "metal"), Both(Box(6, 3, 0, 1.6, 6, 9, "metal")), Ball(0, 13, 0, 15, null, 15), Cyl(4.6, 18, 0, 8.6, 6, null, -40), Cyl(6.8, 20.6, 0, 6.6, 1.2, "charcoal", -40), Both(Disc(7, 2.6, -4.6, 5.2, 1.4, "charcoal")));
            Add("pipe-stack", Row(3, k => Disc(-8 + 8 * k, 4, 0, 8, 22)), Row(3, k => Disc(-8 + 8 * k, 4, -0.2, 5.6, 22, "charcoal")), Row(2, k => Disc(-4 + 8 * k, 10.9, 0, 8, 22)), Row(2, k => Disc(-4 + 8 * k, 10.9, -0.2, 5.6, 22, "charcoal")));

            Add("sailboat", Ball(0, 4, 0, 30, null, 8, 11), Box(0, 6.6, 0, 26, 1.6, 9, "woodLight"), Cyl(0, 20, 0, 1.2, 27, "woodDark"), Pyr(5.6, 20, 0, 10, 22, 0.8, "snow"), Pyr(-5, 18, 0, 8.6, 17, 0.8, "coral"), Box(2.4, 34.4, 0, 4.4, 2, 0.6, "gold"));
            Add("lighthouse", Cyl(0, 1.5, 0, 18, 3, "stone"), Row(4, k => Cyl(0, 6.4 + 6.6 * k, 0, 12 - 1.3 * k, 6.6, k % 2 == 0 ? "snow" : null)), Cyl(0, 30, 0, 10.4, 1.2, "charcoal"), Cyl(0, 32.6, 0, 5.4, 4.4, "lampLight"), Cone(0, 37, 0, 8.4, 4.6), Box(0, 6, -6, 3.4, 6, 1, "woodDark"));
            Add("buoy", Cyl(0, 2, 0, 13, 4), Cyl(0, 3, 0, 13.4, 1.2, "snow"), Cone(0, 11, 0, 9, 14), Cyl(0, 10, 0, 5.8, 2.4, "snow"), Ball(0, 19, 0, 3.6, "gold"));
            Add("anchor", Box(0, 10, 0, 2.6, 18, 2.2), Ball(0, 20.6, 0, 5), Ball(0, 20.6, -1.4, 2.4, "paper"), Box(0, 16, 0, 12, 2, 2), Both(Box(4.6, 3, 0, 9.4, 2.6, 2.2, null, 0, 24)), Both(Pyr(9, 6.6, 0, 5, 5, 2.4)));
            Add("bollard", Cyl(0, 4, 0, 6, 8), Cyl(0, 8.6, 0, 8.6, 2.2), Cyl(0, 2.6, 0, 8, 2.4, "sand"), Cyl(0, 4.6, 0, 7.4, 1.6, "sand"));

            Add("propeller-plane", Ball(0, 8, 0, 32, null, 8, 8), Box(3, 9.4, 0, 7, 1.2, 34, "snow"), Box(-13, 9, 0, 4, 1, 13, "snow"), Box(-13.4, 12.6, 0, 4.4, 7, 1, "snow"), Ball(4, 11.6, 0, 8, "glass", 5, 5.4), Rod(16, 8, 0, 1, 3, "charcoal"), Box(16.8, 8, 0, 0.6, 11, 1.6, "charcoal"), Disc(4, 2, -4, 4, 1.4, "charcoal"), Disc(4, 2, 4, 4, 1.4, "charcoal"), Box(4, 4, 0, 1, 3, 8, "metal"));
            Add("windsock", Cyl(-8, 12, 0, 1.2, 24, "metal"), Cyl(-8, 0.6, 0, 6, 1.2, "stone"), Row(4, k => Rod(-4.6 + 4.6 * k, 22 - 0.7 * k, 0, 4.6, 6.4 - 0.9 * k, k % 2 == 0 ? null : "snow")));
            Add("hangar", Box(0, 6, 0, 36, 12, 25.6, "metal"), One(PartShape.Cylinder, 0, 12, 0, 36, 26, 20, "sky", 90, 0, 0), Box(0, 7, -13.2, 24, 14, 0.4, "charcoal"), Both(Box(9.6, 7, -13.5, 5.6, 14, 0.4)), Box(0, 17, -13.2, 12, 3, 0.6, "snow"));
            Add("control-tower", Cyl(0, 11, 0, 8, 22, "snow"), Cyl(0, 1, 0, 14, 2, "concrete"), Cyl(0, 23.4, 0, 13, 2), Cyl(0, 27, 0, 14, 5.4, "glass"), Cyl(0, 30.6, 0, 16, 1.8), Cyl(0, 34, 0, 1, 6, "metal"), Ball(0, 37, 0, 2.2, "coral"), Cyl(0, 14, 0, 8.4, 2));
            Add("suitcase", Box(0, 10, 0, 16, 18, 7), Both(Box(4.6, 10, 0, 1, 18.4, 7.4, "charcoal")), Both(Box(2.6, 21.4, 1, 1, 5, 1, "metal")), Box(0, 24, 1, 7, 1.2, 1.6, "charcoal"), Both(Ball(6, 1, 0, 2, "charcoal")), Box(0, 11, -3.7, 5, 4, 0.4, "paper"));
            Add("luggage-cart", Box(0, 3.4, 0, 28, 1.8, 14, "gold"), Both(Box(13, 15, 0, 1.4, 24, 1.4, "gold")), Box(0, 27, 0, 27.4, 1.6, 1.6, "gold"), Both(Ball(11, 1.4, -5, 2.8, "charcoal")), Both(Ball(11, 1.4, 5, 2.8, "charcoal")), Box(-4, 9.6, 0, 14, 10.6, 9), Box(-3, 17.6, 0, 11, 5.6, 7, "paintYellow"), Box(8, 8, 0, 7, 8, 9, "teal"));
            Add("rope-stand", Both(Cyl(9, 1, 0, 6, 2)), Both(Cyl(9, 7, 0, 1.6, 12)), Both(Ball(9, 13.6, 0, 3.2)), Both(Cyl(6.4, 10.4, 0, 1.4, 5.6, "rose", 112)), Rod(0, 9.2, 0, 8.6, 1.4, "rose"));

            Add("steam-engine", Rod(3, 11, 0, 20, 10), Box(-10, 12.4, 0, 9, 15, 12), Box(-10, 20.6, 0, 11, 1.6, 14, "charcoal"), Box(-10, 15.4, -6.1, 5, 4.4, 0.4, "glass"), Box(0, 5.4, 0, 30, 3, 10, "charcoal"), Cyl(9, 18.6, 0, 3.4, 7, "charcoal"), Cyl(9, 22.4, 0, 5, 1.6, "charcoal"), Ball(3, 16.4, 0, 4.4, "gold"), Row(3, k => Disc(-9 + 8.4 * k, 3.6, -5.6, 7.2, 1.4, "gold")), Row(3, k => Disc(-9 + 8.4 * k, 3.6, 5.6, 7.2, 1.4, "gold")), Pyr(15, 3, 0, 5, 6, 9, "metal"), Rod(13.2, 11, 0, 1, 7, "metal"));
            Add("rail-track", Row(6, k => Box(-17.5 + 7 * k, 0.6, 0, 3, 1.2, 14, "woodDark")), Box(0, 1.8, -4.4, 42, 1.2, 1.2, "metal"), Box(0, 1.8, 4.4, 42, 1.2, 1.2, "metal"));
            Add("rail-signal", Cyl(0, 14, 0, 1.8, 28, "snow"), Cyl(0, 0.8, 0, 7, 1.6, "stone"), Box(5, 25, 0, 11, 3, 1, null, 0, 20), Box(7, 25.8, -0.5, 2, 3, 0.8, "snow", 0, 20), Disc(-2.4, 23, -0.4, 3.6, 1.6, "paintGreen"), Ball(0, 28.6, 0, 3));
            Add("city-bus", Box(0, 10, 0, 36, 15, 13), Box(0, 13, -6.6, 32, 5, 0.4, "glass"), Box(0, 17.8, 0, 34, 1.4, 11, "snow"), Box(18, 12, 0, 0.6, 7, 11, "glass"), Box(0, 7.4, -6.6, 36, 1.4, 0.4, "snow"), Wheels(11, 6, 7));

            Add("skyscraper", Box(0, 14, 0, 16, 28, 14), Box(0, 31, 0, 11, 7, 10), Cyl(0, 38, 0, 1.2, 7, "metal"), Row(5, k => Box(0, 4.6 + 5 * k, -7.1, 12.6, 2.2, 0.4, "lampLight")), Box(0, 31, -5.1, 8, 2.2, 0.4, "lampLight"), Box(0, 0.6, 0, 19, 1.2, 17, "stone"));
            Add("fort", Box(0, 8, 0, 24, 16, 16), Both(Cyl(13, 11, -3, 9, 22)), Both(Cone(13, 26.6, -3, 11.4, 9.4, "roofRed")), Row(4, k => Box(-7.5 + 5 * k, 17.4, -7, 2.6, 3, 2)), Box(0, 5, -8.2, 7, 10, 0.6, "woodDark"), Both(Box(13, 13, -7.6, 1.8, 4, 0.6, "charcoal")), Cyl(0, 22, 2, 0.8, 12, "metal"), Box(2.6, 26, 2, 5, 3, 0.6, "gold"));
            Add("shop", Box(0, 9, 0, 28, 18, 18, "wallCream"), Box(0, 19, 0, 30, 2.4, 20), Row(5, k => Box(-11.2 + 5.6 * k, 12.4, -11, 5.6, 1.2, 6, k % 2 == 0 ? null : "snow", 0, 0, -22)), Box(-5, 6.6, -9.2, 13, 7, 0.6, "glass"), Box(8, 5.4, -9.2, 6, 10.6, 0.6, "woodDark"), Box(0, 22.4, -7, 16, 4.4, 1.4, "paper"));

            Add("column", Box(0, 1.2, 0, 12, 2.4, 12), Cyl(0, 15, 0, 7.4, 26), Around(8, 3.6, (x, z, a) => Cyl(x, 15, z, 1.6, 26, "snow")), Cyl(0, 28.6, 0, 10, 1.8), Box(0, 30.6, 0, 12.4, 2.4, 12.4));
            Add("broken-column", Box(0, 1.2, 0, 12, 2.4, 12), Cyl(0, 8, 0, 7.4, 12), Around(8, 3.6, (x, z, a) => Cyl(x, 7 + x * 0.3, z, 1.6, 11, "snow")), Cyl(0, 14, 0, 6.8, 2, null, 14));
            Add("temple", Box(0, 1, 0, 38, 2, 24, "stone"), Box(0, 3, 0, 35, 2, 21), Row(5, k => Cyl(-14 + 7 * k, 12, -8, 3, 16, "snow")), Row(5, k => Cyl(-14 + 7 * k, 12, 8, 3, 16, "snow")), Box(0, 12, 1, 24, 16, 11, "stone"), Box(0, 21.4, 0, 35, 2.8, 21), Pyr(0, 26.4, 0, 36, 7.6, 22));
            Add("stone-arch", Both(Box(10, 9, 0, 6, 18, 8)), Row(7, k => ArchStone(k)), Both(Box(10, 0.8, 0, 8, 1.6, 10, "stone")));
            Add("obelisk", Box(0, 1.5, 0, 12, 3, 12), Box(0, 17, 0, 6, 28, 6), Box(0, 10, -0.4, 6.8, 14, 6.2), Pyr(0, 33.6, 0, 6, 5.4, 6, "gold"), Row(3, k => Box(0, 9 + 6 * k, -3.6, 3, 2, 0.6, "stone")));

            Add("signpost", Cyl(0, 13, 0, 1.8, 26, "woodDark"), Box(3, 22.6, -0.6, 15, 4, 1.4), Pyr(12, 22.6, -0.6, 4, 3, 1.4, null, 0, -90), Box(-3, 17, -0.6, 14, 4, 1.4, "sky"), Pyr(-11.4, 17, -0.6, 4, 3, 1.4, "sky", 0, 90), Box(2, 11.4, -0.6, 12, 4, 1.4, "gold"), Ball(0, 26.6, 0, 3, "gold"), Ball(0, 0.8, 0, 9, "stone", 1.6));
            Add("map-pin", Ball(0, 20, 0, 14), Cone(0, 8.6, 0, 11.4, 17, null, 180), Ball(0, 20.6, -4, 8, "snow"), Cyl(0, 0.3, 0, 11, 0.6, "stone"));
            Add("compass-rose", Cyl(0, 1, 0, 22, 2, "woodDark"), Cyl(0, 1.8, 0, 19, 1.4, "paper"), Pyr(0, 3, 4.6, 4, 9, 1.4, null, 0, 0, 90), Pyr(0, 3, -4.6, 4, 9, 1.4, "navy", 0, 0, -90), Both(Pyr(4.4, 2.8, 0, 3, 8, 1, "gold", 0, -90)), Ball(0, 3.4, 0, 2.6, "gold"));

            Add("phone-booth", Box(0, 1, 0, 15, 2, 15), Box(0, 14, 0, 12, 25, 12, "glass"), Both(Box(6, 14, -6, 1.8, 25, 1.8)), Both(Box(6, 14, 6, 1.8, 25, 1.8)), Row(4, k => Box(0, 6 + 5.4 * k, -6.2, 12, 0.8, 0.8)), Box(0, 14, -6.2, 0.8, 24, 0.8), Box(0, 28.4, 0, 15, 4.4, 15), Box(0, 28.6, -7.5, 11, 2.2, 0.4, "snow"), Dome(0, 31.6, 0, 13, 2.4));
            Add("mailbox", Cyl(0, 6, 0, 2.4, 12, "woodDark"), Box(0, 14.6, 0, 10, 6, 16), Disc(0, 17.6, 0, 10, 16), Box(0, 16.4, -8.2, 7, 1.2, 0.6, "charcoal"), Box(5.6, 20.4, 1, 0.8, 7, 1.2, "gold"), Box(5.6, 22.6, -1.6, 0.8, 3, 4.4, "gold"), Ball(0, 0.6, 0, 8, "stone", 1.2));
            Add("radio-tower", Both(Box(4.4, 13, 0, 1.4, 27, 1.4, null, 0, 16)), Box(0, 5, 0, 13, 1.2, 1.2, "snow"), Box(0, 12, 0, 9, 1.2, 1.2, "snow"), Box(0, 19, 0, 5.4, 1.2, 1.2, "snow"), Cyl(0, 30, 0, 1.2, 11, "metal"), Ball(0, 35.6, 0, 2.6, "coral"), RadioArc(4.6), RadioArc(8), Box(0, 0.6, 0, 14, 1.2, 6, "stone"));
            Add("telephone", Box(0, 3.4, 0, 18, 6.8, 13), Pyr(0, 9, 1, 15, 8, 11), Cyl(0, 7.6, -3, 8.4, 2, "paper", 0, -30), Cyl(0, 8.2, -3.3, 3.4, 2, null, 0, -30), Rod(0, 14.4, 1.4, 20, 3.2, "charcoal"), Both(Ball(9.4, 13, 1.4, 6, "charcoal", 5.4)), Both(Box(4.4, 12, 1.4, 1.6, 3, 4, "metal")));
        }

        static PropPart[] ArchStone(int k)
        {
            double a = Math.PI * (k + 0.5) / 7;
            return Box(10 * Math.Cos(a), 17.6 + 9 * Math.Sin(a), 0, 6, 5.4, k % 2 == 0 ? 8 : 8.4, k % 2 == 0 ? null : "stone", 0, a * 180 / Math.PI);
        }

        /// <summary>A radio wave's arcs to both sides of the mast's tip.</summary>
        static PropPart[] RadioArc(double r) =>
            Row(3, k =>
            {
                double a = (k - 1) * 28.0, t = a * Math.PI / 180;
                return Both(Box(r * Math.Cos(t), 34 + r * Math.Sin(t), 0, 0.9, r * 0.55, 0.9, "sky", 0, a));
            });

        // ---- Sea life, animals, monsters ----

        static void Creatures()
        {
            Add("coral", Cyl(0, 6, 0, 4, 12), Both(Cyl(4, 11, 0, 3, 11, null, -34)), Both(Ball(7, 15.6, 0, 4)), Ball(0, 13, 0, 5), Cyl(0, 11, -3, 2.6, 9, null, 0, -36), Ball(0, 15, -5.6, 3.6), Both(Cyl(6.4, 7.4, 1, 2.4, 6, null, -60)), Both(Ball(9, 8.6, 1, 3.4)), Ball(0, 1, 0, 13, "sand", 2.6));
            Add("fan-coral", Ball(0, 1, 0, 11, "sand", 2.6), Row(7, k => Cyl(9 * Math.Sin((k - 3) * 0.33), 10 * Math.Cos((k - 3) * 0.33) + 1, 0, 1.6, 17, null, -(k - 3) * 19)), Row(5, k => Ball(16 * Math.Sin((k - 2) * 0.42), 17 * Math.Cos((k - 2) * 0.42) + 2, 0, 3.4)));
            Add("seaweed", Row(3, k => Row(5, i => Ball(-5 + 5 * k + (i % 2 == 0 ? 0.9 : -0.9), 3 + (4 + 0.8 * (k % 2)) * i, k % 2 * 2 - 1, 3.4, k % 2 == 0 ? null : "leafDark", 6.4, 2))), Ball(0, 0.8, 0, 14, "sand", 2));
            Add("starfish", Ball(0, 1.6, 0, 7, null, 3.2), Around(5, 5, (x, z, a) => One(PartShape.Ball, x, 1.4, z, 10, 2.6, 4, null, 0, -a, 0)), Around(5, 5, (x, z, a) => Ball(x, 2.6, z, 1.6, "paper", 1)));
            Add("seashell", Row(5, k => One(PartShape.Ball, -5.6 + 2.8 * k, 6 - Math.Abs(k - 2) * 0.7, 0, 4.2, 12, 4, null, 0, 0, (2 - k) * 14)), Box(0, 1.4, 0, 7, 2.8, 4), Ball(0, 3, -3, 3.4, "snow"));
            Add("treasure-chest", Box(0, 4.6, 0, 20, 9.2, 13, "woodDark"), Rod(0, 9.6, 0, 20, 12.6, "bark"), Both(Box(7, 8, 0, 1.8, 16.2, 13.6, "gold")), Box(0, 9, -6.8, 4, 4.4, 1, "gold"), Ball(0, 1, -8, 3, "gold", 1.6));

            Add("giraffe", Both(Box(4.4, 5.6, -2, 2, 11, 2, "sand")), Both(Box(4.4, 5.6, 2, 2, 11, 2, "sand")), Box(0, 13.4, 0, 14, 7, 7, "sand"), Box(7, 23, 0, 3.6, 18, 3.6, "sand", 0, -10), Box(10.4, 32, 0, 8, 4.4, 4.4, "sand"), Row(2, k => Cyl(7.4 + 2 * k, 35, 0, 0.8, 3, "woodDark")), Row(3, k => Box(-4 + 4 * k, 14 - k % 2, -3.6, 2.4, 2.8, 0.4, "brick")), Row(3, k => Box(6 + 1 * k, 19 + 4 * k, -1.9, 1.8, 2, 0.4, "brick")), Box(-7.4, 13, 0, 1, 6, 1, "brick", 0, -14));
            Add("elephant", Both(Box(5, 3.6, -3, 4, 7.2, 4)), Both(Box(5, 3.6, 3, 4, 7.2, 4)), Ball(-1, 12, 0, 21, null, 14, 14), Ball(9.4, 14, 0, 11), Ball(7.4, 14, -6, 7, "petalPink", 9, 2), Ball(7.4, 14.4, 5.6, 7, null, 9, 2), Cyl(14.6, 9, 0, 2.8, 9, null, 14), Cyl(15.2, 4.4, 0, 2.4, 3.6, null, -30), Cyl(13, 10, -2.6, 1.2, 4.4, "snow", 50), Ball(12.6, 16, -4, 1.4, "charcoal"));
            Add("palm", Cyl(-1, 8, 0, 2.8, 16, "bark", -6), Cyl(0.6, 21, 0, 2.4, 11, "bark", -4), Around(7, 6, (x, z, a) => One(PartShape.Ball, x, 26.4, z, 13, 1.8, 4, null, 0, -a, -20)), Ball(0, 27, 0, 4), Both(Ball(1.8, 24.6, -1.8, 2.6, "cocoa")));
            Add("zoo-gate", Both(Box(14, 9, 0, 6, 18, 6, "stone")), Both(Box(14, 18.8, 0, 7.4, 1.6, 7.4, "stoneDark")), Box(0, 22, 0, 34, 6, 2), Box(0, 22, -1.2, 28, 3.6, 0.4, "paper"), Row(6, k => Box(-8.6 + 3.45 * k, 6, 0, 1, 12, 1, "metal")), Box(0, 10, 0, 21, 1, 1, "metal"));

            Add("dinosaur", Both(Box(3, 4, -2.6, 3.6, 8, 3.6)), Both(Box(3, 4, 2.6, 3.6, 8, 3.6)), Ball(0, 12, 0, 18, null, 12, 11), Ball(-10, 9.6, 0, 11, null, 5.4, 5), Ball(-14.6, 7.6, 0, 7, null, 2.8, 2.8), Cyl(8.4, 18.6, 0, 4.4, 13, null, -24), Ball(12, 25.4, 0, 9.4, null, 6, 6), Ball(13.4, 26.8, -2.8, 1.4, "charcoal"), Row(5, k => Pyr(-10 + 4 * k, 15.6 + (k > 0 && k < 4 ? 2.6 : 0) - (k == 0 ? 2 : 0), 0, 3.4, 4, 1.6, "gold")));
            Add("dino-egg", Ball(0, 7.6, 0, 11.6, null, 15), Ball(-2, 10, -4.4, 3.4, "teal", 3), Ball(2.8, 6, -5, 3, "teal", 2.6), Ball(1.4, 12.6, -2.6, 2.6, "teal", 2), Around(9, 6.4, (x, z, a) => One(PartShape.Box, x, 1.2, z, 8, 1.6, 1.6, "savanna", 0, 90 - a + 20, 6)));
            Add("fern", Around(8, 5, (x, z, a) => One(PartShape.Ball, x, 5, z, 13, 1.6, 3.6, null, 0, -a, 24)), Ball(0, 3, 0, 5, "leafDark", 6));
            Add("volcano", Cone(0, 13, 0, 38, 26, "cocoa"), Cyl(0, 20.4, 0, 9.4, 3, "charcoal"), Cyl(0, 21.4, 0, 7, 2.4, "coral"), Box(2, 15, -6.4, 2.6, 13, 1.6, "pumpkin", 0, 0, 36), Box(-4, 17, -4.6, 2, 8, 1.6, "coral", 0, -10, 36), Ball(0, 26, 0, 7, "stone"), Ball(3.4, 30.4, 0, 8.4, "concrete"), Ball(-1, 34.6, 0, 6, "snow"));
            Add("bones", Rod(0, 3, 0, 14, 2.6, "petalWhite"), Both(Ball(7.4, 4.4, 0, 4, "petalWhite")), Both(Ball(7.4, 2, 0, 4, "petalWhite")), Ball(0, 0.6, 0, 18, "sand", 1.2, 9));

            Add("robot", Box(0, 13, 0, 13, 12, 9), Box(0, 24, 0, 11, 8, 8, "metal"), Both(Disc(2.6, 25, -4.1, 2.6, 0.6, "ice")), Box(0, 21.8, -4.1, 5, 0.9, 0.5, "charcoal"), Cyl(0, 29.6, 0, 0.8, 4, "metal"), Ball(0, 32, 0, 2.4, "coral"), Both(Cyl(8, 13, 0, 2.6, 10, "metal")), Both(Ball(8, 7.6, 0, 3.6)), Both(Box(3.4, 3.6, 0, 4, 7.2, 5, "metal")), Both(Box(3.4, 1, -1, 5, 2, 7)), Box(0, 14, -4.6, 7, 5, 0.4, "paper"), Both(Ball(1.8, 14, -4.8, 1.6, "gold")));
            Add("gear", Disc(0, 11, 0, 16, 4), Ring(8, 0, 11, 8.6, (x, y, a) => Box(x, y, 0, 4.4, 4.2, 4, null, 0, a)), Disc(0, 11, -0.4, 6, 4, "charcoal"), Box(0, 0.6, 0, 14, 1.2, 7, "graphite"));
            Add("control-panel", Box(0, 5, 1, 24, 10, 10, "charcoal"), Box(0, 11.4, -1, 24, 1.8, 13, null, 0, 0, -28), Row(4, k => Ball(-8 + 5.4 * k, 11.8, -3.4, 2.4, new[] { "paintRed", "gold", "paintGreen", "sky" }[k])), Box(0, 18, 4, 18, 11, 1.6, "graphite"), Box(0, 18, 3, 15.6, 8.6, 0.8, "ice"), Row(3, k => Box(-4 + 4 * k, 15.6 + k, 2.5, 2, 3 + 2 * k, 0.4, "teal")));
            Add("robot-dog", Box(0, 9, 0, 17, 6.4, 6.6), Both(Box(6.4, 3, -2.4, 2.2, 6, 2.2, "metal")), Both(Box(6.4, 3, 2.4, 2.2, 6, 2.2, "metal")), Box(10, 14.4, 0, 8, 7, 7, "metal"), Box(10, 14.8, -3.6, 5, 2.4, 0.4, "ice"), Row(2, k => Box(8, 19, k == 0 ? -2.6 : 2.6, 2, 3, 1.4)), Cyl(-9.4, 14, 0, 1, 6, "metal", 24), Ball(-10.8, 17, 0, 2.2, "coral"));

            Add("fuzzy-monster", Ball(0, 11, 0, 19, null, 20, 16), Ring(9, 0, 11, 9.4, (x, y, a) => Cone(x, y, 0, 4.4, 5, null, a - 90)), Ball(0, 14.4, -6.4, 9, "snow", 9, 5), Ball(0, 14.4, -8.6, 4.4, "charcoal", 4.4, 2), Box(0, 7.4, -7.6, 7, 1.2, 1, "charcoal"), Both(Pyr(2, 6.4, -7.8, 1.6, 1.8, 0.8, "snow", 0, 180)), Both(Ball(4.4, 1.2, -2, 6, null, 2.4)), Both(Cone(5, 22, 0, 3.4, 5, "gold", -18)));
            Add("eye-stalk-monster", Ball(0, 6, 0, 17, null, 12, 14), Row(3, k => Cyl(-5 + 5 * k, 14 + (k == 1 ? 3 : 0), 0, 1.6, 8 + (k == 1 ? 6 : 0), null, (1 - k) * 12)), Row(3, k => Ball(-6 + 6 * k, 19 + (k == 1 ? 6 : 0), 0, 5.4, "snow")), Row(3, k => Ball(-6 + 6 * k, 19 + (k == 1 ? 6 : 0), -2, 2.6, "charcoal")), Ball(0, 5.6, -5.6, 8, "rose", 4, 3), Both(Ball(6.4, 7.4, -4, 2, "paper")));
            Add("horned-monster", Box(0, 9, 0, 15, 16, 11), Ball(0, 17, 0, 15, null, 9, 11), Both(Cone(5.4, 24, 0, 4, 7, "paper", -24)), Both(Ball(3, 16.4, -4.6, 4.4, "snow", 4.4, 3)), Both(Ball(3, 16.4, -6, 2, "charcoal")), Box(0, 9.4, -5.6, 8, 3.4, 0.6, "charcoal"), Row(3, k => Box(-2.4 + 2.4 * k, 10.4, -5.9, 1.4, 1.6, 0.4, "snow")), Both(Ball(8.6, 9, 0, 4, null, 8)), Both(Box(3.6, 0.8, -1, 4.6, 1.6, 9)));
            Add("monster-door", Box(0, 16, 0, 19, 32, 3, "woodDark"), Box(0, 15.4, -1, 15.4, 29, 2.6), Both(Box(3.6, 22, -2.4, 5, 9, 0.6, "paper")), Both(Box(3.6, 9.4, -2.4, 5, 10, 0.6, "paper")), Ball(5.8, 15, -3, 2.2, "gold"), Ball(0, 0.4, -3, 15, "stone", 0.8, 6));

            Add("crystal", One(PartShape.Box, 0, 9, 0, 6.4, 18, 6.4, null, 0, 45, 0), Pyr(0, 21, 0, 6.4, 6, 6.4, null, 45), Both(Box(5.6, 6, -1, 4, 12, 4, null, 0, -20)), Both(Pyr(8.2, 13.2, -1, 4, 4, 4, null, 0, -20)), Box(0, 4, -5, 3.4, 8, 3.4, "snow", 30, 0, -14), Ball(0, 0.8, 0, 17, "stone", 2.4));
            Add("wizard-tower", Cyl(0, 11, 0, 12, 22, "stone"), Cyl(0, 22.6, 0, 15, 3, "stoneDark"), Cone(0, 32, 0, 18, 16), Ball(0, 40.6, 0, 3, "gold"), Box(0, 4.4, -6, 4.4, 8.8, 0.8, "woodDark"), Both(Box(2.6, 16, -5.8, 2, 4, 0.8, "lampLight")), Cyl(8, 14, 0, 5, 8, "stone"), Cone(8, 20.4, 0, 7, 6));
            Add("dolmen", Both(Box(8, 7.4, 0, 5.4, 15, 8)), Box(0, 17, 0, 27, 4.6, 10), Both(Ball(8, 0.8, -3, 9, "leaf", 2)), Ball(-5, 19.6, 0, 8, "leaf", 1.4));
            Add("dragon-egg", Ball(0, 9, 0, 13, null, 17), Row(3, k => Around(6 - k, 5.4 - 1.5 * k, (x, z, a) => Pyr(x * 0.98, 7.4 + 3.8 * k, z * 0.98, 3, 3.4, 1.8, "gold", 90 - a))), Around(6, 6, (x, z, a) => Ball(x, 1.4, z, 6, "stone", 3.4)));

            Add("flame", Ball(0, 7, 0, 12, "coral", 13), Cone(0, 16.4, 0, 9.6, 13, "coral"), Both(Cone(4.6, 11.6, 0, 5.4, 10, "coral", -14)), Ball(0, 6, -2.6, 8.4, "pumpkin", 9), Cone(0, 12, -2.6, 6, 8, "pumpkin"), Ball(0, 4.6, -4.6, 4.6, "lampLight", 6), Ball(0, 0.9, 0, 15, "charcoal", 2.2));
            Add("ice-crystal", Box(0, 9, 0, 5, 18, 5, "ice", 45), Pyr(0, 21, 0, 5, 6, 5, "ice", 45), Around(5, 5, (x, z, a) => Pyr(x, 6, z, 4.4, 12, 4.4, a % 144 == 0 ? "snow" : "sky", a)), Ball(0, 0.8, 0, 17, "snow", 2.4));
            Add("lightning", Box(3, 24, 0, 6, 13, 3, "gold", 0, -24), Box(0, 16.6, 0, 13, 4, 3, "gold", 0, 14), Pyr(-2, 8.6, 0, 6, 16, 3, "gold", 0, 156), Ball(0, 0.9, 0, 13, "night", 2.4));
            Add("rock-golem", Box(0, 11, 0, 14, 11, 10), Box(0, 20, -0.6, 9, 7.4, 8, null, 10), Both(Box(9.4, 10.4, 0, 5, 11, 6, "stoneDark", 0, 8)), Both(Box(4, 3, 0, 5.4, 6, 7, "stoneDark")), Both(Box(2, 20.4, -5, 1.8, 1.4, 1, "pumpkin")), Box(0, 11, -5.2, 1.4, 6, 0.6, "pumpkin", 0, 24), Ball(-4, 16.8, 0, 7, "leaf", 1.6), Ball(1.6, 24, 0, 6, "leaf", 1.4));
        }

        // ---- Holidays, toys, music, sport ----

        static void Parties()
        {
            Add("christmas-tree", Cyl(0, 2.6, 0, 4, 5.2, "bark"), Cone(0, 10, 0, 21, 13), Cone(0, 18.6, 0, 16.6, 11.6), Cone(0, 26.4, 0, 11.6, 10), Row(5, k => Ball(-7 + 3.5 * k, 7 + (k % 2) * 1.4, -6.6 + Math.Abs(k - 2) * 1.2, 2.4, new[] { "paintRed", "gold", "paintBlue", "gold", "paintRed" }[k])), Row(3, k => Ball(-4 + 4 * k, 15.6 + k % 2, -5.4 + Math.Abs(k - 1), 2.2, k == 1 ? "paintRed" : "gold")), Ball(0, 23.6, -3.8, 2, "paintBlue"), Row(2, k => Box(0, 32.6, 0, 3.6, 3.6, 1.4, "gold", 0, 45 * k)));
            Add("snowman", Ball(0, 6.4, 0, 15, "snow", 13.4), Ball(0, 16, 0, 11, "snow"), Ball(0, 23.6, 0, 8, "snow"), Cyl(0, 27, 0, 10, 1, "charcoal"), Cyl(0, 30, 0, 6.4, 5.4, "charcoal"), Cyl(0, 28.2, 0, 6.8, 1.4), Cone(0, 23.4, -5, 1.8, 4, "pumpkin", 0, -90), Both(Ball(1.6, 25, -3.4, 1, "charcoal")), Cyl(0, 20.4, 0, 8.4, 1.8), Box(3, 17.4, -4.4, 2, 5, 1), Both(Cyl(8, 18.6, 0, 0.9, 9, "bark", -56)), Row(2, k => Ball(0, 14 + 3.4 * k, -5.2, 1.2, "charcoal")));
            Add("candy-cane", Row(6, k => Cyl(-3, 2 + 3.4 * k, 0, 3, 3.4, k % 2 == 0 ? null : "snow")), CaneHook(), Ball(-3, 0.8, 0, 9, "snow", 1.6));
            Add("present", Box(0, 6, 0, 15, 12, 15), Box(0, 13, 0, 16.4, 3, 16.4), Box(0, 7.2, 0, 3, 14.8, 16.8, "paper"), Box(0, 7.2, 0, 16.8, 14.8, 3, "paper"), Both(Ball(3.2, 16.4, 0, 6, "paper", 3.4, 3)), Ball(0, 16, 0, 2.8, "paper"));
            Add("sled", Rod(0, 1, -4.4, 26, 1.4, "metal"), Rod(0, 1, 4.4, 26, 1.4, "metal"), Row(3, k => Box(-8 + 8 * k, 3.6, 0, 1.4, 4, 9, "metal")), Row(3, k => Box(0, 6.2, -4 + 4 * k, 26, 1.4, 3.2)), Box(12.4, 7.4, 0, 1.4, 3, 11, "woodDark"));

            Add("jack-o-lantern", Ball(0, 6.6, 0, 11, "coneOrange", 13), Both(Ball(4, 6.4, 0, 9, "pumpkin", 12, 12)), Cyl(0.6, 14, 0, 2.2, 4, "leafDark", -12), Both(Pyr(3, 8.4, -5.6, 3.4, 3, 1.4, "lampLight")), Box(0, 4, -6, 7, 1.8, 1, "lampLight"), Both(Box(2, 4.8, -6.1, 1.2, 1.2, 1, "pumpkin")));
            Add("tombstone", Box(0, 1, 0, 14, 2, 7, "soil"), Box(0, 8, 0, 11, 13, 3.4), Disc(0, 14.4, 0, 11, 3.4), Box(0, 13.6, -1.8, 1.4, 6, 0.6, "charcoal"), Box(0, 14.6, -1.8, 4.4, 1.4, 0.6, "charcoal"), Both(Ball(5.4, 1.4, -2, 4, "leafDark", 2.6)));
            Add("witch-hat", Cyl(0, 0.8, 0, 22, 1.6), Cone(0, 10, 0, 13, 17), Cyl(0, 2.8, 0, 12.6, 2.8, "coneOrange"), Box(0, 2.8, -6.3, 4, 3, 0.8, "gold"), Cone(2.6, 20, 0, 4.4, 8, null, -40));
            Add("dead-tree", Cyl(0, 9, 0, 4, 18), Both(Cyl(4.6, 19.6, 0, 2.2, 12, null, -42)), Cyl(-7.6, 26, 0, 1.4, 6, null, -10), Cyl(8, 26.4, 0, 1.4, 6, null, 14), Cyl(1, 22, 0, 2, 10, null, -8), Cyl(5, 13, -2, 1.6, 7, null, -64), Ball(0, 0.8, 0, 10, "leafDark", 1.8));
            Add("ghost", Cyl(0, 7, 0, 12, 12, "snow"), Ball(0, 13, 0, 12, "snow", 13), Around(6, 4.4, (x, z, a) => Ball(x, 1.6, z, 4.4, "snow", 3.2)), Both(OnFace(13, 6, 2.2, 0.6, 2.2, "charcoal", 3.2)), OnFace(13, 6, 0, -2.8, 2.2, "charcoal", 2.6), Both(Ball(6.6, 10, -1, 4, "snow", 3)));

            Add("heart", HeartShape(0, 11, 0, 12, 5), Cyl(0, 1.2, 0, 10, 2.4, "paper"));
            Add("heart-balloon", HeartShape(0, 24, 0, 11, 5), Pyr(0, 15.4, 0, 3, 2.4, 2), Cyl(0, 8, 0, 0.6, 15, "graphite"), Box(0, 1.6, 0, 6, 3.2, 6, "paper"));
            Add("rose-vase", Cyl(0, 5, 0, 7, 10, "glass"), Cyl(0, 10.2, 0, 5.4, 1, "snow"), Cyl(0, 15, 0, 1, 11, "leafDark"), Both(Cyl(2.6, 14, 0, 0.9, 10, "leafDark", -22)), Ball(0, 22, 0, 7), Ball(0, 24.4, 0, 4, "coral", 3), Both(Ball(5.4, 19.6, 0, 6)), Both(Ball(5.4, 21.6, 0, 3.4, "coral", 2.6)), Both(Ball(2.8, 13, -1.4, 4, "leaf", 1.8)));
            Add("love-letter", Box(0, 8, 0, 23, 15, 1.6, "paper", 0, 0, 14), Both(Box(5, 10.6, -1.6, 13, 0.8, 0.6, "stone", 0, 32, 14)), HeartShape(0, 7, -2.6, 4, 1.2), Box(0, 0.6, 2, 16, 1.2, 5, "woodLight"));
            Add("heart-tree", Cyl(0, 7, 0, 3.6, 14, "bark"), HeartShape(0, 22, 0, 15, 9), Both(Ball(9, 27, -4.6, 3.4, "paper", 3.4, 2)), Ball(0, 20, -4.8, 3.6, "paper", 3.6, 2), Ball(0, 0.8, 0, 11, "leaf", 1.8));

            Add("cake", Cyl(0, 0.8, 0, 26, 1.6, "paper"), Cyl(0, 5.6, 0, 22, 8), Cyl(0, 9.8, 0, 22.4, 1.6, "snow"), Cyl(0, 14, 0, 15.4, 7.4, "petalYellow"), Cyl(0, 17.6, 0, 15.8, 1.4, "snow"), Row(3, k => Cyl(-4 + 4 * k, 21.4, 0, 1.3, 6.4, new[] { "paintBlue", "paintRed", "paintGreen" }[k])), Row(3, k => Ball(-4 + 4 * k, 25.6, 0, 1.8, "lampLight", 2.8)), Around(10, 10.8, (x, z, a) => Ball(x, 8.6, z, 2.6, "snow")), Around(8, 7.6, (x, z, a) => Ball(x, 10.8, z, 2, "rose")));
            Add("party-hat", Cone(0, 10, 0, 14, 20), Ball(0, 20.6, 0, 4.4, "paper"), Cyl(0, 0.8, 0, 14.8, 1.6, "paper"), Ball(-2, 5, -5, 2.6, "gold", 2.6, 1.6), Ball(2.8, 6.4, -4, 2.4, "paintBlue", 2.4, 1.6), Ball(-0.6, 11.6, -3, 2.2, "paper", 2.2, 1.4));
            Add("cupcake", Cyl(0, 3.6, 0, 10, 7.2), Around(10, 5, (x, z, a) => Cyl(x, 3.6, z, 1.2, 7.2, "paper")), Ball(0, 8.6, 0, 13, "snow", 6), Ball(0, 11.6, 0, 9.6, "snow", 5), Ball(0, 14, 0, 6, "snow", 4), Ball(0, 16.6, 0, 3.6, "paintRed"));
            Add("gift-bag", Box(0, 8.6, 0, 14, 17, 7), Box(0, 16.6, 0, 14.4, 1.2, 7.4, "paper"), Both(Box(3.4, 20, 0, 0.9, 6, 0.9, "gold")), Box(0, 22.6, 0, 7.6, 0.9, 0.9, "gold"), HeartShape(0, 7.4, -3.7, 4.6, 0.8, "paper"), Both(Pyr(3, 18, 0, 6, 5, 3, "snow")));
            Add("ribbon-bow", Both(Ball(6.6, 7, 0, 12, null, 9, 5)), Both(Ball(7, 7, -1.8, 6, "paper", 4.6, 3)), Ball(0, 6.6, -0.6, 5.4), Both(Box(4, 2.4, 0, 3.4, 6.4, 1.6, null, 0, 34)));

            Add("teddy-bear", Ball(0, 8, 0, 13, null, 13), Ball(0, 18.4, 0, 11), Both(Ball(4.6, 23, 0, 4.4)), Ball(0, 17, -4.6, 5, "sand", 4, 3), Ball(0, 17.8, -6, 1.8, "charcoal", 1.4), Both(Ball(2.2, 19.6, -4.6, 1.3, "charcoal")), Ball(0, 7.6, -4, 8, "sand", 8, 6), Both(Ball(5.6, 2.6, -4.6, 5.4, null, 5.4, 6)), Both(Ball(7, 10.6, -1, 4.4, null, 7)), Both(Pyr(1.8, 13.4, -5.4, 2.8, 3, 1.4, "coral", 0, 90)));
            Add("ring-stack", Cyl(0, 0.8, 0, 15, 1.6, "woodLight"), Row(5, k => Ball(0, 3.4 + 3.5 * k, 0, 14.6 - 2 * k, new[] { "paintRed", "coneOrange", "paintYellow", "paintGreen", "paintBlue" }[k], 4)), Ball(0, 21.4, 0, 4.4, "paintLilac"));
            Add("spinning-top", Cone(0, 6, 0, 16, 11, null, 180), Cyl(0, 12, 0, 16, 2.4, "paintYellow"), Cyl(0, 14, 0, 11, 1.8), Cyl(0, 17.6, 0, 1.8, 6, "woodDark"), Ball(0, 20.8, 0, 3, "woodDark"), Cyl(0, 0.3, 0, 8, 0.6, "stone"));
            Add("rocking-horse", Row(2, k => Ball(0, 1.8, k == 0 ? -4 : 4, 30, "woodDark", 3.6, 1.8)), Both(Box(5.4, 6.4, -2.6, 2, 9, 2)), Both(Box(5.4, 6.4, 2.6, 2, 9, 2)), Ball(0, 12.6, 0, 18, null, 8, 8), Cyl(7.4, 17.4, 0, 4.4, 9, null, -24), Ball(11, 22, 0, 9, null, 5, 5), Box(5, 20, 0, 1.8, 10, 2.4, "brick", 0, -24), Box(0, 16.2, 0, 7, 1.8, 8.4, "coral"), Cyl(-9.6, 13, 0, 2, 7, "brick", -36));

            Add("drum", Cyl(0, 6.6, 0, 19, 10), Cyl(0, 11.8, 0, 20, 1.6, "gold"), Cyl(0, 1.4, 0, 20, 1.6, "gold"), Cyl(0, 12.6, 0, 18, 0.8, "paper"), Around(8, 9.6, (x, z, a) => Cyl(x, 6.6, z, 0.8, 10, "snow")), Row(2, k => One(PartShape.Cylinder, 0, 14.4 + k, -1 + 2 * k, 1.2, 19, 1.2, "woodLight", 0, 28 - 56 * k, 86)));
            Add("grand-piano", Box(0, 11, 0, 27, 5, 13), Ball(0, 11, 5, 27, null, 5, 15), Box(0, 9.8, -8, 25, 2, 4.4, "snow"), Row(9, k => Box(-11 + 2.75 * k, 11, -7.4, 1.2, 0.8, 2.6, "charcoal")), Both(Box(11.4, 4.4, -5, 2, 8.8, 2)), Box(0, 4.4, 8, 2, 8.8, 2), Box(0, 21, 5, 25, 16, 1, null, 0, 0, 18), Box(0, 15.4, -3, 12, 5, 0.6, "paper"));
            Add("music-note", Ball(-5.4, 3.4, 0, 8, null, 6, 5), Ball(7.4, 4.6, 0, 8, null, 6, 5), Box(-2, 13, 0, 1.6, 20, 1.6), Box(10.8, 14.2, 0, 1.6, 20, 1.6), Box(4.4, 23.4, 0, 14.4, 3.8, 1.8, null, 0, 5), Cyl(0, 0.3, 0, 15, 0.6, "paper"));
            Add("music-stand", Around(3, 4, (x, z, a) => One(PartShape.Box, x, 1.4, z, 9, 1, 1, "charcoal", 0, -a, 0)), Cyl(0, 9, 0, 1.2, 17, "charcoal"), Box(0, 20.6, 0, 18, 11, 1, null, 0, 0, 22), Both(Box(4.2, 21, -1, 7.6, 9.4, 0.6, "paper", 0, 0, 22)), Row(3, k => Both(Box(4.2, 18.6 + 2.4 * k, -2.2 + k, 5.4, 0.6, 0.5, "charcoal", 0, 0, 22))));
            Add("speaker", Box(0, 13, 0, 15, 26, 11, "charcoal"), Disc(0, 8.4, -5.4, 11, 1.2, "graphite"), Disc(0, 8.4, -5.8, 7.4, 1.2), Disc(0, 8.4, -6.2, 3, 1.2, "charcoal"), Disc(0, 19.4, -5.4, 7.4, 1.2, "graphite"), Disc(0, 19.4, -5.8, 3.8, 1.2), Box(0, 26.2, 0, 15.6, 0.8, 11.6, "graphite"));

            Add("football", Ball(0, 7, 0, 14, "snow"), Disc(0, 7, -6.4, 4.6, 1.2, "charcoal"), Both(Ball(5, 10, -3.6, 3.6, "charcoal")), Both(Ball(3.4, 2.8, -4, 3.4, "charcoal")), Ball(0, 13, -1.6, 4.4, "charcoal", 2.2));
            Add("goal", Both(Cyl(17, 9, -4, 1.6, 18, "snow")), Rod(0, 18, -4, 35.6, 1.6, "snow"), Both(Box(17, 9, 1, 0.8, 0.8, 17, "metal", 0, 0, 55)), Row(9, k => Box(-16 + 4 * k, 8, 4, 0.4, 16, 0.4, "glass")), Row(4, k => Box(0, 2 + 4.4 * k, 4, 33, 0.4, 0.4, "glass")), Rod(0, 0.6, 5, 34, 1.2, "metal"));
            Add("trophy", Box(0, 2, 0, 12, 4, 10, "woodDark"), Cyl(0, 6.4, 0, 3, 5, "gold"), Ball(0, 15, 0, 13, "gold", 14), Cyl(0, 19.6, 0, 13.6, 4.4, "gold"), Cyl(0, 21.9, 0, 11.4, 0.6, "cocoa"), Both(Box(8.4, 17, 0, 1.4, 8, 1.6, "gold")), Both(Box(7, 20.6, 0, 3.6, 1.4, 1.6, "gold")), Both(Box(6.6, 13, 0, 4, 1.4, 1.6, "gold")), Box(0, 2, -5.1, 7, 2, 0.4, "paper"));
            Add("basketball-hoop", Box(0, 1.2, 2, 14, 2.4, 11, "charcoal"), Cyl(0, 14, 5, 2.2, 26, "metal"), Box(0, 28, 1.4, 21, 13, 1.2, "snow"), Box(0, 26.6, 0.6, 8, 6, 0.6), Cyl(0, 23.6, -4.4, 9, 1, "coneOrange"), Cyl(0, 23.8, -4.4, 7, 1, "paper"), Cone(0, 20.6, -4.4, 8, 6, "glass", 180), Box(0, 25, 3.4, 1.6, 1.6, 4, "metal"));
            Add("basketball", Ball(0, 6, 0, 12, "coneOrange"), Cyl(0, 6, 0, 12.2, 0.7, "charcoal"), Rod(0, 6, 0, 0.7, 12.2, "charcoal"));
            Add("dumbbell", Rod(0, 4.4, 0, 20, 2, "metal"), Both(Rod(6.6, 4.4, 0, 3, 8.8)), Both(Rod(9.4, 4.4, 0, 2.6, 6.6, "charcoal")));

            Add("smiley", Ball(0, 10, 0, 19), Both(OnFace(10, 9.5, 3.4, 3, 2.6, "charcoal", 4.4)), Row(7, k => OnFace(10, 9.5, 5.4 * Math.Sin((k - 3) * 0.38), -0.6 - 4.6 * Math.Cos((k - 3) * 0.38), 1.9, "charcoal")),
                Both(OnFace(10, 9.5, 6.6, -1, 3, "rose", 2)), Cyl(0, 0.5, 0, 9, 1, "paper"));
            Add("speech-bubble", Box(0, 15, 0, 23, 13, 4), Both(Disc(11.4, 15, 0, 13, 4)), Pyr(-6, 5.4, 0, 9, 10.8, 4, null, 0, 180), Row(3, k => Ball(-7 + 7 * k, 15, -2, 3.4, "snow")));
            Add("star", StarShape(0, 12, 0, 11, 4), Both(Ball(1.6, 13, -2.2, 1.2, "charcoal", 2, 1)), Cyl(0, 1, 0, 11, 2, "paper"));
        }

        /// <summary>The bent top of a candy cane.</summary>
        static PropPart[] CaneHook() =>
            Row(5, k =>
            {
                double a = Math.PI * (4.5 - k) / 5;
                return One(PartShape.Cylinder, 1.4 + 4.4 * Math.Cos(a), 20.6 + 4.4 * Math.Sin(a), 0, 3, 3.4, 3, k % 2 == 0 ? null : "snow", 0, 0, a * 180 / Math.PI);
            });

        // ---- Rooms, shops, hospital, factory ----

        static void Indoors()
        {
            Add("alarm-clock", Disc(0, 11, 0, 17, 6), Disc(0, 11, -1.6, 14, 4, "paper"), Box(0, 13.4, -3.8, 1.2, 5.6, 0.6, "charcoal"), Box(2, 11, -3.8, 4.6, 1.2, 0.6, "charcoal"), Both(Ball(5.4, 20.4, 0, 7, "gold", 5.4)), Box(0, 22, 0, 1.6, 3.4, 1.6, "charcoal"), Both(Box(5.4, 2, 0, 1.8, 5, 2, "charcoal", 0, 26)), Ring(4, 0, 11, 5.6, (x, y, a) => Ball(x, y, -3.6, 1.3, "charcoal")));
            Add("grandfather-clock", Box(0, 2, 0, 15, 4, 10), Box(0, 15, 0, 11, 24, 8), Box(0, 30, 0, 14, 11, 9.4), Disc(0, 30, -4.6, 9.4, 1, "paper"), Box(0, 31.4, -5.3, 0.9, 3.6, 0.5, "charcoal"), Box(1.2, 30, -5.3, 3, 0.9, 0.5, "charcoal"), Box(0, 14.6, -4.1, 7, 18, 0.4, "glass"), Box(0, 17, -4.5, 0.8, 12, 0.4, "gold"), Disc(0, 10, -4.6, 5, 0.8, "gold"), Pyr(0, 37.4, 0, 14, 4, 9.4));
            Add("hourglass", Cyl(0, 1, 0, 14, 2), Cyl(0, 25, 0, 14, 2), Cone(0, 8, 0, 11, 12, "glass"), Cone(0, 18, 0, 11, 12, "glass", 180), Cone(0, 4.6, -0.4, 9.6, 5, "gold"), Around(3, 6, (x, z, a) => Cyl(x, 13, -z, 1.2, 23, "woodDark")));

            Add("hard-hat", Dome(0, 6.4, 0, 17, 9.6, null, 19), Cyl(0, 1.6, -1, 20, 1.6), Dome(0, 7, 0, 5, 10.8, "paper", 20), Box(0, 4.4, -9.2, 5, 4, 1, "paper"));
            Add("chef-hat", Cyl(0, 5, 0, 12, 10, "snow"), Around(6, 5, (x, z, a) => Ball(x, 13, z, 10, "snow")), Ball(0, 15.6, 0, 11, "snow"), Cyl(0, 1.6, 0, 12.6, 3.2));
            Add("easel", Both(Box(6, 13, 0, 1.6, 27, 1.6, "woodDark", 0, 14)), Box(0, 13, 5, 1.6, 26, 1.6, "woodDark", 0, 0, -16), Box(0, 17, -1.6, 19, 14, 1.4, "paper"), Box(0, 9, -1.8, 18, 1.6, 3, "woodDark"), Box(0, 13.6, -2.5, 16, 5, 0.6, "leaf"), Box(0, 19.4, -2.5, 16, 6.6, 0.6, "sky"), Ball(4.4, 20, -2.8, 3.6, "gold", 3.6, 1));
            Add("briefcase", Box(0, 7, 0, 20, 13, 6), Box(0, 9, -0.1, 20.4, 1, 6.4, "gold"), Both(Box(3, 14.6, 0, 1.2, 3, 1.4, "cocoa")), Box(0, 16, 0, 7.2, 1.2, 1.4, "cocoa"), Both(Box(5.4, 9, -3.4, 2, 2.4, 0.6, "gold")));
            Add("anvil", Box(0, 2, 0, 15, 4, 9), Box(0, 6, 0, 8, 5, 6), Box(1, 10.4, 0, 17, 5, 8), Cone(-11, 11, 0, 5, 7, null, 90), Box(3, 16, 0, 3, 3, 3, "metal"), Box(7, 16, 0, 10, 1.6, 1.6, "woodLight"));

            Add("arcade-cabinet", Box(0, 5.6, 0, 16, 11.2, 14), Box(0, 13, -2, 16, 3, 13, "charcoal", 0, 0, -12), Box(0, 21, 3, 16, 14, 8), Box(0, 20.4, -1.4, 13, 10, 1, "night", 0, 0, 12), Row(3, k => Box(-3.6 + 3.6 * k, 19 + 2 * (k % 2), -2.2, 2.2, 2.2, 0.6, new[] { "coral", "lime", "gold" }[k])), Box(0, 29.6, 0, 16, 5, 13), Box(0, 29.6, -6.6, 13, 3, 0.4, "lampLight"), Cyl(-4, 16, -5, 0.9, 3, "metal"), Ball(-4, 17.8, -5, 2.4, "coral"), Row(2, k => Ball(2.4 + 3 * k, 15, -5, 1.8, k == 0 ? "gold" : "teal", 1.4)));
            Add("cassette", Box(0, 8, 0, 23, 15, 3.4), Box(0, 9.4, -1.8, 19, 9, 0.4, "paper"), Box(0, 8.8, -2.1, 12, 4.4, 0.4, "charcoal"), Both(Disc(3.6, 8.8, -2.3, 3.6, 0.6, "snow")), Box(0, 2.6, -1.8, 13, 3, 0.6, "charcoal"), Box(0, 12.4, -2.1, 17, 1.2, 0.4, "coral"));
            Add("old-tv", Box(0, 11, 0, 23, 16, 13), Box(-2.4, 11, -6.5, 15.6, 12.6, 0.8, "charcoal"), Ball(-2.4, 11, -6.6, 14, "ice", 11, 2), Disc(8.4, 14, -6.8, 3, 1, "paper"), Disc(8.4, 9.6, -6.8, 3, 1, "paper"), Both(Cyl(3.4, 23, 0, 0.7, 9, "metal", -28)), Both(Ball(5.6, 27, 0, 1.6, "metal")), Both(Cyl(8, 1.6, 0, 1.6, 3.2, "woodDark")));
            Add("boombox", Box(0, 7.6, 0, 27, 14, 7), Both(Disc(8.4, 7, -3.6, 9.4, 0.8, "charcoal")), Both(Disc(8.4, 7, -4, 5, 0.8, "metal")), Box(0, 6, -3.6, 6, 5, 0.6, "paper"), Box(0, 11.8, -3.6, 9, 1.8, 0.6, "charcoal"), Both(Box(10, 16.6, 0, 1.4, 4.4, 1.4, "metal")), Box(0, 18.6, 0, 21.4, 1.4, 1.4, "metal"), Row(4, k => Box(-4.5 + 3 * k, 15, 0, 2, 1, 3, "gold")));

            Add("space-shuttle", Cyl(0, 17, 0, 10, 24, "snow"), Ball(0, 29, 0, 10, "snow", 12), Both(Pyr(8.4, 10, 1, 11, 18, 1.8, "metal")), Box(0, 9, 5.6, 1.4, 10, 5), Both(Cyl(2.6, 3.4, 0, 4, 4, "charcoal")), Box(0, 28, -4.6, 5, 2.4, 1.2, "night"), Box(0, 17, -5, 2, 12, 0.6), Cyl(0, 0.7, 0, 15, 1.4, "graphite"));
            Add("satellite", Cyl(0, 0.8, 0, 11, 1.6, "graphite"), Cyl(0, 6, 0, 1.4, 10, "metal"), Box(0, 15, 0, 8, 9, 7, "gold"), Both(Box(12, 15, 0, 13, 7.4, 0.8)), Both(Box(12, 15, -0.5, 13, 0.6, 0.4, "snow")), Both(Box(12, 15, -0.5, 0.6, 7.4, 0.4, "snow")), Both(Box(5, 15, 0, 2.4, 1.2, 1.2, "metal")), Cone(0, 22, 0, 8, 4, "snow", 180), Cyl(0, 25, 0, 0.7, 4, "metal"));
            Add("space-capsule", Cone(0, 12, 0, 20, 22, "snow"), Cyl(0, 2.6, 0, 20, 3), Cyl(0, 18, 0, 8, 3), Cyl(0, 22, 0, 3.6, 3.4, "charcoal"), Both(Disc(3, 11, -5.4, 3.6, 2, "ice")), Around(4, 9, (x, z, a) => Box(x, 0.7, z, 3, 1.4, 3, "metal")), Box(0, 6.4, -7.8, 5, 4, 1, "charcoal"));
            Add("ufo", Around(3, 6, (x, z, a) => Cyl(x, 2.6, z, 1.2, 5.2, "metal")), Ball(0, 8.4, 0, 28, null, 7), Ball(0, 12, 0, 13, "glass", 11), Cyl(0, 8.4, 0, 28.4, 0.9, "metal"), Around(8, 11.4, (x, z, a) => Ball(x, 10.2, z, 2.2, a % 90 == 0 ? "lampLight" : "coral")), Ball(0, 12.6, 0, 5, "lime", 6));
            Add("fuel-tank", Rod(0, 9, 0, 24, 12), Both(Ball(12, 9, 0, 5, null, 12, 12)), Both(Box(7, 2, 0, 2.4, 4, 11, "metal")), Both(Rod(5, 9, 0, 1.4, 12.4, "snow")), Cyl(0, 15.6, 0, 3, 2.4, "metal"), Box(0, 9, -6.2, 5, 4, 0.6, "snow"));

            Add("monitor", Box(0, 0.7, 0, 13, 1.4, 9, "graphite"), Box(0, 4, 1, 2.4, 6, 2, "graphite"), Box(0, 15, 0, 27, 17, 2, "charcoal"), Box(0, 15.4, -1.1, 24.6, 14, 0.4), Row(4, k => Box(-5 + (k % 2) * 2, 19.6 - 2.8 * k, -1.4, 11 - 2 * (k % 3), 1.1, 0.3, "snow")), Box(8.4, 16, -1.4, 4.4, 5, 0.3, "gold"));
            Add("microchip", Box(0, 3, 0, 18, 4.4, 18, "charcoal"), Cyl(0, 5.3, 0, 9, 0.6, "metal"), Ball(-6.4, 5.2, -6.4, 1.8, "snow", 0.8), Row(5, k => Both(Box(10, 1.4, -6.8 + 3.4 * k, 3, 2.8, 1.4, "gold"))), Row(5, k => Box(-6.8 + 3.4 * k, 1.4, -10, 1.4, 2.8, 3, "gold")), Row(5, k => Box(-6.8 + 3.4 * k, 1.4, 10, 1.4, 2.8, 3, "gold")));
            Add("keyboard", Box(0, 1.2, 0, 32, 2.4, 12, "graphite"), Row(3, j => Row(9, i => Box(-13.6 + 3.4 * i, 2.8, 3.4 - 3 * j, 2.6, 1.2, 2.2, (i + j) % 5 == 0 ? null : "snow"))), Box(0, 2.8, -4.6, 15, 1.2, 1.8, "snow"));
            Add("computer-mouse", Ball(0, 2.8, 0, 8, null, 5.6, 12), Box(0, 5.2, -3, 1, 1, 3, "charcoal"), Box(0, 1.2, 7, 0.8, 0.8, 4, "charcoal"));
            Add("server-rack", Box(0, 16, 0, 16, 32, 13, "charcoal"), Row(6, k => Box(0, 4.4 + 4.8 * k, -6.6, 13, 3.6, 0.6, "graphite")), Row(6, k => Ball(-4.6, 4.4 + 4.8 * k, -7, 1.4, k % 3 == 0 ? "coral" : "lime")), Row(6, k => Box(2, 4.4 + 4.8 * k, -7, 6, 0.8, 0.4)), Box(0, 32.4, 0, 16.6, 0.8, 13.6));

            Add("kettle", Ball(0, 7.6, 0, 16, null, 15), Cyl(0, 0.7, 0, 13, 1.4, "charcoal"), Cyl(0, 14.6, 0, 7, 1.4), Ball(0, 16.4, 0, 3, "charcoal"), Cyl(9.6, 10, 0, 2.8, 9, null, -40), Both(Box(5.4, 17.4, 0, 1.4, 6, 1.4, "charcoal", 0, 14)), Box(0, 20.6, 0, 10.4, 1.6, 1.6, "charcoal"));
            Add("cooking-pot", Cyl(0, 6, 0, 17, 11), Cyl(0, 12, 0, 18, 1.4, "metal"), Ball(0, 12.4, 0, 16.6, "metal", 5), Ball(0, 15.8, 0, 3.4, "charcoal"), Both(Box(10.4, 8.6, 0, 4, 1.8, 5, "charcoal")));
            Add("rolling-pin", Rod(0, 3, 0, 21, 6, "woodLight"), Both(Rod(12.6, 3, 0, 4.4, 2.6)), Both(Ball(15, 3, 0, 3.4)));
            Add("salt-shaker", Cyl(0, 6, 0, 8, 12, "glass"), Cyl(0, 4, 0, 7, 8, "snow"), Ball(0, 12.6, 0, 8.4, "metal", 7), Row(3, k => Ball(-1.8 + 1.8 * k, 15.8, -0.6, 0.9, "charcoal", 0.8)), Box(0, 6, -4.1, 3.6, 4, 0.6));
            Add("stove", Box(0, 9, 0, 21, 18, 17, "snow"), Box(0, 18.5, 0, 21.6, 1.2, 17.4, "charcoal"), Both(Cyl(5, 19.4, -4, 6, 0.8, "graphite")), Both(Cyl(5, 19.4, 4, 6, 0.8, "graphite")), Box(0, 7.6, -8.6, 16, 9.4, 0.6), Box(0, 7.6, -9, 12, 6, 0.4, "charcoal"), Row(4, k => Disc(-6.6 + 4.4 * k, 15.2, -8.8, 2.4, 0.8, "charcoal")), Box(0, 22.4, 8, 21, 7, 1.2, "snow"));

            Add("heart-organ", Ball(0, 11, 0, 16, "rose", 18, 13), Cone(1, 5, 0, 12, 10, "rose", 180), Both(Ball(4.4, 16.4, 0, 8.6, "coral", 9)), Cyl(-2, 22, 0, 4.4, 8, "paintRed"), Cyl(3.4, 21.4, 0, 3.6, 7, "paintBlue"), Rod(1.4, 25, 0, 6, 3.4, "paintRed"), Cyl(0, 0.6, 0, 11, 1.2, "graphite"));
            Add("brain", Both(Ball(4, 10, 0, 11, null, 12, 17)), Row(3, k => Both(Ball(5.4, 12.6, -5 + 5 * k, 6.6, "petalPink", 6))), Both(Ball(4, 9, -7, 6, "petalPink", 6, 4)), Ball(0, 4.6, 5, 7, "coral", 5), Cyl(0, 3, 1.4, 3, 6, "coral"), Cyl(0, 0.6, 0, 13, 1.2, "graphite"));
            Add("bone", Cyl(0, 13, 0, 4, 17, "petalWhite"), Both(Ball(2.4, 22, 0, 6, "petalWhite")), Both(Ball(2.4, 4.4, 0, 6, "petalWhite")), Box(0, 0.8, 0, 13, 1.6, 9, "graphite"));
            Add("anatomy-torso", Box(0, 1, 0, 15, 2, 11, "graphite"), Box(0, 12, 0, 15, 20, 8, "skin"), Both(Ball(8.4, 20, 0, 6, "skin")), Cyl(0, 23, 0, 5, 3, "skin"), Ball(0, 28, 0, 9, "skin", 10), Both(Ball(3.2, 17, -4, 5, "petalPink", 8, 2)), Ball(1, 14.6, -4.6, 3.6, "paintRed", 4, 2), Ball(0, 9, -4, 9, "coral", 6, 2));

            Add("ambulance", Box(-3, 11, 0, 25, 16, 14, "snow"), Box(13, 8, 0, 9, 10, 13, "snow"), Box(13.6, 13, 0, 7, 5, 12, "glass"), Box(-3, 8, -7.1, 25, 2.6, 0.4), Box(-3, 13.6, -7.2, 6.4, 2, 0.5), Box(-3, 13.6, -7.2, 2, 6.4, 0.5), Box(-1, 20, 0, 6, 2, 8, "coral"), Wheels(10, 6.4, 7));
            Add("first-aid-kit", Box(0, 7, 0, 20, 14, 8), Disc(0, 7.4, -4, 10.6, 0.8, "snow"), Box(0, 7.4, -4.6, 7, 2.2, 0.6, "paintRed"), Box(0, 7.4, -4.6, 2.2, 7, 0.6, "paintRed"), Both(Box(3.4, 15.4, 0, 1.4, 3, 1.6, "charcoal")), Box(0, 17, 0, 8, 1.4, 1.6, "charcoal"));
            Add("hospital-bed", Box(0, 7, 0, 32, 2, 14, "metal"), Box(0, 9.6, 0, 30, 3.4, 13, "snow"), Box(3.6, 11.6, 0, 22, 1.4, 13.6), Box(-11.4, 12, 0, 6, 2.6, 10, "snow"), Box(-16, 10, 0, 1.4, 13, 14, "metal"), Box(16, 8, 0, 1.4, 9, 14, "metal"), Both(Ball(13.4, 1.6, -5, 3.2, "charcoal")), Both(Ball(13.4, 1.6, 5, 3.2, "charcoal")), Both(Box(13.4, 4.4, 0, 1.4, 4, 11, "metal")));
            Add("drip-stand", Around(4, 3.4, (x, z, a) => One(PartShape.Box, x, 1.2, z, 7, 1, 1, "metal", 0, -a, 0)), Cyl(0, 15, 0, 1.2, 28, "metal"), Rod(0, 29, 0, 11, 1.1, "metal"), Box(4, 23.6, 0, 6, 8.4, 2.4, "ice"), Box(4, 21.6, 0, 6.2, 4, 2.6), Cyl(4, 14, 0, 0.6, 11, "snow"));

            Add("smokestack-factory", Box(0, 8, 0, 36, 16, 20), Row(3, k => Pyr(-12 + 12 * k, 19, 0, 12, 6, 20, "charcoal")), Both(Cyl(11, 26, 5, 5, 20, "brick")), Both(Cyl(11, 33, 5, 5.4, 3, "snow")), Row(4, k => Box(-12 + 8 * k, 8, -10.1, 5, 5, 0.4, "lampLight")), Ball(11, 38, 5, 6, "concrete", 5), Ball(-11, 38, 5, 6, "concrete", 5));
            Add("conveyor", Box(0, 7, 0, 38, 2.6, 11, "charcoal"), Both(Disc(19, 7, 0, 2.6, 10.7, "metal")), Both(Box(13, 3, -4, 1.6, 6, 1.6, "metal")), Both(Box(13, 3, 4, 1.6, 6, 1.6, "metal")), Box(0, 7, -5.8, 38, 1.4, 0.6), Row(3, k => Box(-12 + 12 * k, 11.6, 0, 7, 6.6, 7, k == 1 ? "gold" : "woodLight")));
            Add("oil-drum", Cyl(0, 8, 0, 12, 16), Row(3, k => Cyl(0, 1 + 7 * k, 0, 12.8, 1.4, "charcoal")), Cyl(3, 16.3, 0, 2.4, 0.8, "metal"), Box(0, 9.6, -6, 5, 5, 0.8, "gold", 0, 45));
            Add("forklift", Box(-2, 6.6, 0, 18, 8, 12), Box(-9.4, 9, 0, 5, 7, 12.4, "charcoal"), Row(2, k => Box(-8 + 12 * k, 15.6, 0, 1.2, 11, 11, "charcoal")), Box(-2, 21.4, 0, 14.4, 1.2, 12, "charcoal"), Box(9, 13, 0, 2, 25, 9, "graphite"), Row(2, k => Box(14.6, 2, k == 0 ? -3 : 3, 10, 1.2, 2, "metal")), Box(14.6, 6.2, 0, 8.6, 7, 9, "woodLight"), Row(2, k => Row(2, i => Disc(-7 + 11 * k, 3, i == 0 ? -6 : 6, 6, 1.8, "charcoal"))));
            Add("wooden-crate", Box(0, 6.5, 0, 13, 13, 13, "woodLight"), Both(Box(5.7, 6.5, -6.6, 1.8, 13.2, 0.8, "woodDark")), Box(0, 1, -6.6, 13.2, 1.8, 0.8, "woodDark"), Box(0, 12, -6.6, 13.2, 1.8, 0.8, "woodDark"), Box(0, 6.5, -6.5, 14, 1.8, 0.6, "woodDark", 0, 42), Both(Box(5.7, 13, 0, 1.8, 0.8, 13.2, "woodDark")));

            Add("bookshelf", Box(0, 16, 4, 26, 32, 1.4, "woodDark"), Both(Box(12.4, 16, 0, 1.6, 32, 9, "woodDark")), Row(5, k => Box(0, 0.8 + 7.7 * k, 0, 26, 1.6, 9, "woodDark")), Row(4, j => Row(7, i => Box(-9.6 + 3.2 * i, 4.2 + 7.7 * j - 0.4 * ((i + j) % 3), -0.4, 2.7, 5.6 - 0.8 * ((i + j) % 3), 6.4, new[] { "paintRed", "paintBlue", "gold", "teal", "paintLilac" }[(i + 2 * j) % 5]))));
            Add("reading-lamp", Cyl(0, 0.9, 0, 11, 1.8), Cyl(-2, 9, 0, 1.4, 16, "gold", 10), Cyl(0, 18.4, 0, 1.4, 8, "gold", -56), Cone(4.4, 19.4, 0, 12, 8), Ball(4.4, 15.4, 0, 5, "lampLight"));
            Add("open-book", Both(Box(7, 2.4, 0, 14.4, 1, 19, null, 0, 12)), Both(Box(6.7, 3.6, 0, 13, 1.8, 17.4, "paper", 0, 12)), Row(5, k => Both(Box(6.8, 4.7, 5.4 - 2.7 * k, 9, 0.4, 0.8, "stone", 0, 12))), Box(1.4, 3.4, -9.4, 1.6, 0.8, 5, "coral"));
            Add("armchair", Box(0, 5, 0, 17, 6, 15), Box(0, 13, 6, 17, 15, 4), Both(Box(9.4, 7.4, 0, 4, 9, 15)), Box(0, 8.8, -0.9, 14, 2.4, 12.8, "paper"), Both(Box(8.4, 1, -5.6, 2, 2, 2, "woodDark")), Both(Box(8.4, 1, 5.6, 2, 2, 2, "woodDark")));

            Add("knight-armor", Box(0, 1.4, 0, 15, 2.8, 12, "woodDark"), Both(Box(3, 8, 0, 4, 11, 4.4, "metal")), Box(0, 18.4, 0, 12, 11, 7, "metal"), Both(Ball(7.6, 22, 0, 5.4)), Both(Cyl(8, 16.4, 0, 3, 9, "metal")), Ball(0, 27.6, 0, 8, "metal", 9), Box(0, 28, -3.8, 6, 1.4, 0.8, "charcoal"), Ball(0, 33, 1, 3, "coral", 6, 5), Cyl(11, 17, -1, 1, 30, "woodDark"), Cone(11, 33.6, -1, 2.8, 5, "metal"), Box(-9.4, 14, -2.4, 7, 9, 1.4), Box(0, 18.4, -3.7, 1.2, 9, 0.6, "gold"));
            Add("vase", Cyl(0, 0.9, 0, 8, 1.8), Ball(0, 9, 0, 14, null, 15), Cyl(0, 17, 0, 5.4, 5), Cyl(0, 19.8, 0, 8, 1.4), Cyl(0, 9.6, 0, 14.4, 1.6, "navy"), Cyl(0, 6.4, 0, 13.4, 1, "navy"), Both(Box(5.6, 16, 0, 1.4, 6, 1.6, null, 0, 20)));
            Add("display-case", Box(0, 5, 0, 17, 10, 14, "woodDark"), Box(0, 10.6, 0, 18, 1.4, 15, "gold"), Box(0, 17.6, 0, 15.6, 12.6, 12.6, "glass"), Box(0, 24.4, 0, 17, 1.4, 14, "gold"), Box(0, 5.4, -7.2, 8, 3, 0.6, "paper"), Ball(0, 18, -6, 7, null, 8, 3));
            Add("framed-painting", Both(Box(7, 7, 1, 1.4, 14, 1.4, "woodDark")), Box(0, 18, 0, 25, 19, 2, "gold"), Box(0, 18, -1, 21, 15, 0.8, "sky"), Box(0, 13.4, -1.4, 21, 5.8, 0.6, "leaf"), Ball(5, 21.6, -1.4, 4.4, "lampLight", 4.4, 1), Pyr(-4, 18.4, -1.6, 9, 6, 0.6));

            Add("service-bell", Cyl(0, 0.9, 0, 15, 1.8, "charcoal"), Dome(0, 6.2, 0, 13.6, 9, "gold"), Cyl(0, 11.4, 0, 1.6, 2.4, "metal"), Ball(0, 12.8, 0, 3, "metal", 2));
            Add("hotel-bed", Box(0, 4, 0, 30, 5, 18, "woodDark"), Box(1, 8.4, 0, 28, 4.4, 17, "snow"), Box(6, 10, 0, 18.4, 2, 18), Row(2, k => Box(-9, 11.6, k == 0 ? -4.2 : 4.2, 6.6, 2.6, 7, "paper")), Box(-15.4, 11, 0, 2, 19, 19, "woodDark"), Both(Box(13, 0.9, -7, 2, 1.8, 2, "woodDark")), Both(Box(13, 0.9, 7, 2, 1.8, 2, "woodDark")));
            Add("key-tag", Disc(-5.4, 11, 0, 11, 2, "gold"), Disc(-5.4, 11, -0.4, 5.4, 2.2, "charcoal"), Box(6, 11, 0, 14, 2.6, 2, "gold"), Row(2, k => Box(9 + 3 * k, 8.4, 0, 1.8, 3.6, 2, "gold")), Box(0, 2, 0, 20, 4, 7), Box(0, 2, -3.6, 9, 2, 0.4, "paper"), Both(Cyl(5.6, 5, 0, 1.4, 3, "metal")));
            Add("room-door", Box(0, 16, 0, 19, 32, 3, "woodLight"), Box(0, 15.4, -1, 15.4, 29, 2.6), Disc(0, 23.4, -2.4, 5.4, 0.8, "gold"), Ball(5.4, 14, -3, 2.2, "gold"), Box(5.4, 9.4, -2.8, 3.4, 6.4, 0.6, "coral"), Box(0, 0.4, -5, 15, 0.8, 7, "teal"));

            Add("jigsaw-piece", Box(0, 9.4, 0, 16, 16, 4), Disc(0, 19, 0, 6.4, 4), Disc(9.4, 9.4, 0, 6.4, 4), Disc(-6.6, 9.4, -0.4, 6, 4, "paper"), Disc(0, 3.4, -0.4, 5.6, 4, "paper"), Box(0, 0.7, 0, 18, 1.4, 8, "woodDark"));
            Add("puzzle-cube", Box(0, 8, 0, 15, 15, 15, "charcoal"), Row(3, i => Row(3, j => Box(-4.9 + 4.9 * i, 3.1 + 4.9 * j, -7.6, 4.3, 4.3, 0.6, new[] { "paintRed", "paintBlue", "paintYellow", "paintGreen", "snow" }[(i * 2 + j * 3) % 5]))), Row(3, i => Row(3, j => Box(-4.9 + 4.9 * i, 15.6, -4.9 + 4.9 * j, 4.3, 0.6, 4.3, new[] { "snow", "coneOrange", "paintGreen", "paintYellow", "paintBlue" }[(i + j * 2) % 5]))), Box(0, 0.4, 0, 13, 0.8, 13, "charcoal"));
            Add("chess-pawn", Cyl(0, 1.2, 0, 12, 2.4), Cyl(0, 3.4, 0, 9.6, 2), Cone(0, 10, 0, 8, 14), Cyl(0, 14.4, 0, 6.6, 1.4), Ball(0, 18, 0, 7.4));
            Add("chess-rook", Cyl(0, 1.2, 0, 13, 2.4), Cyl(0, 3.4, 0, 10.6, 2), Cyl(0, 11, 0, 7.6, 14), Cyl(0, 19, 0, 10.4, 3), Around(6, 4.2, (x, z, a) => Box(x, 21.8, z, 2.6, 2.8, 2.6, null, 90 - a)));
        }

        // ---- Fruits and food ----

        /// <summary>A handle from side to side: short boxes along half a circle.</summary>
        static PropPart[] Hoop(double y, double radius, double height, double thick, string color) =>
            Row(7, k =>
            {
                double a = Math.PI * (k + 0.5) / 7;
                return Box(radius * Math.Cos(a), y + height * Math.Sin(a), 0, thick, radius * 0.5, thick, color, 0, Math.Atan2(height * Math.Sin(a), radius * Math.Cos(a)) * 180 / Math.PI);
            });

        /// <summary>A banana hanging in an arc in front of the plane z, its ends up.</summary>
        static PropPart[] Banana(double x, double y, double z, double r) =>
            Row(7, k =>
            {
                double t = k / 6.0, a = Math.PI * (1.12 + 0.76 * t), w = 2.8 + 2.4 * Math.Sin(Math.PI * t);
                return One(PartShape.Ball, x + r * Math.Cos(a), y + r * Math.Sin(a), z, w, r * 0.72, w, null, 0, 0, a * 180 / Math.PI);
            }).Concat(Row(2, k => Ball(x + (k == 0 ? -0.98 : 0.98) * r, y - 0.2 * r, z, 1.8, "cocoa", 2.4))).ToArray();

        static void Treats()
        {
            Add("fruit-tree", Cyl(0, 6, 0, 4, 12, "bark"), Ball(0, 21, 0, 21, "leaf", 18), Both(Ball(7, 17, 0, 14, "leafDark", 12)), Ball(-5, 22.6, -8.6, 4.4), Ball(4.4, 25, -7.4, 4.4), Ball(8.6, 17.6, -6.4, 4.4), Ball(-9.6, 16.6, -5.4, 4.4),
                Ball(0.4, 17, -10, 4.4), Ball(-1.6, 29, -4.4, 4.4), Ball(7.4, 2, -3, 4.4), Cyl(0, 0.8, 0, 13, 1.6, "leafLight"));
            Add("fruit-basket", Cyl(0, 4.6, 0, 19, 9.2, "woodLight"), Row(3, k => Cyl(0, 1 + 3 * k, 0, 19.8, 1, "woodDark")), Cyl(0, 9.4, 0, 21, 1.6, "woodLight"), Both(Ball(5.4, 11.4, -2.6, 8)), Ball(0, 12, -4.6, 7.4, "pumpkin"), Ball(-3, 12, 4, 8, "leafLight"),
                Ball(4, 12, 4, 7.6, "paintYellow"), Ball(0, 15, 0, 7.4), Hoop(9.6, 9.6, 12, 1.5, "woodDark"));
            Add("watermelon", Ball(0, 8.5, 0, 17, "leafDark"), Row(5, k => One(PartShape.Ball, 0, 8.5, 0, 2.8, 17.4, 17.5, "leafLight", 0, 18 + 36 * k, 0)), Cyl(0, 18, 0, 1.2, 3, "bark", 20),
                Box(13, 1.2, -6, 14, 2.4, 5, "leafDark"), Box(13, 2.8, -6, 13.4, 1.2, 4.9, "paper"), Pyr(13, 9.6, -6, 13, 12.6, 4.8), Ball(11, 5.6, -8.1, 1.1, "charcoal", 1.8), Ball(15, 5.6, -8.1, 1.1, "charcoal", 1.8), Ball(13, 8.8, -7.6, 1.1, "charcoal", 1.8));
            Add("pineapple", Ball(0, 9, 0, 13, null, 18), Row(3, j => Around(7, 5.9 - Math.Abs(j - 1) * 0.7, (x, z, a) => Box(x, 4.8 + 4.2 * j, z, 1.7, 1.7, 1.7, "pumpkin", 90 - a, 45))), Cone(0, 22, 0, 4.4, 11, "leafDark"), Both(Cone(2.8, 20.4, 0, 3.8, 9.6, "leaf", -30)),
                Cone(0, 19.8, -2.6, 3.8, 8.6, "leafLight", 0, -34), Both(Cone(4.6, 18, -0.8, 3, 7, "leafDark", -58)));
            // Lying down, its tip to the camera.
            Add("strawberry", Cone(0, 6.6, -3.4, 13.4, 14, null, 0, -90), Ball(0, 6.6, 4, 13.4, null, 13.4, 9), Row(5, k => Box(-4.8 + 2.4 * k, 12.4 - Math.Abs(k - 2) * 1.6, 6, 2.6, 1.2, 7, "leaf", -24 + 12 * k)), Cyl(0, 11, 9.4, 1.5, 6, "leafDark", 0, 60),
                Row(3, k => Ball(-3.6 + 3.6 * k, 11.6 - Math.Abs(k - 1) * 1.1, 0.4, 1.2, "petalYellow", 1, 1.8)), Both(Ball(2, 10.4, -3.2, 1.2, "petalYellow", 1, 1.8)), Ball(0, 9.2, -6.2, 1.2, "petalYellow", 1, 1.8));
            Add("banana", Banana(0, 13, 1.6, 11), Banana(0, 14.4, -2.4, 10));
            Add("cherries", Both(Ball(5, 5, 0, 10)), Cyl(-2.8, 13.6, 0, 0.9, 10, "leafDark", -18), Cyl(2.8, 13.6, 0, 0.9, 10, "leafDark", 18), Ball(0, 18.4, 0, 2.2, "bark"), Ball(4.8, 18.8, 0, 8.4, "leaf", 2.2, 4.4), Both(Ball(3.6, 7.2, -3.6, 2, "paper", 1.6)));
            Add("citrus-slice", Disc(0, 9, 0, 18, 3.6), Disc(0, 9, 0, 15.6, 4.2, "paper"), Ring(8, 0, 9, 4.6, (x, y, a) => Ball(x, y, -2, 4.2, null, 4.2, 1.4)), Dome(9, 0, 2.4, 13, 6), Box(0, 0.6, 0, 9, 1.2, 6, "leaf"));
            Add("grapes", Row(4, k => Ball(-6.6 + 4.4 * k, 15, 0, 5.6)), Row(3, k => Ball(-4.4 + 4.4 * k, 11.4, -1.6, 5.6)), Row(2, k => Ball(-2.2 + 4.4 * k, 7.6, -1, 5.6)), Row(3, k => Ball(-4.4 + 4.4 * k, 14, -3.4, 5.2)), Ball(0, 3.8, 0, 5.4),
                Cyl(0, 19.4, 0, 1.4, 5, "bark"), Ball(4.4, 18.6, -0.6, 8, "leaf", 2.4, 6), Ball(-4, 18.4, -0.6, 6, "leafDark", 2.2, 5));
            Add("fruit-stall", Both(Box(15, 13, 6, 1.6, 26, 1.6, "woodDark")), Both(Box(15, 10, -7, 1.6, 20, 1.6, "woodDark")), Box(0, 5, -1, 30, 10, 13, "woodLight"), Box(0, 9.6, -7.8, 31, 1.4, 1, "woodDark"), Box(0, 3.6, -7.7, 31, 1, 0.6, "woodDark"),
                Row(5, k => Ball(-11.6 + 5.8 * k, 11.6, -4, 5.6, new[] { null, "pumpkin", "leafLight", "paintYellow", null }[k])), Row(5, k => Ball(-11.6 + 5.8 * k, 12.6, 1.4, 5.6, new[] { "paintYellow", null, "plum", "pumpkin", "leafLight" }[k])),
                Row(6, k => Box(-14 + 5.6 * k, 24, -0.6, 5.6, 1.2, 18, k % 2 == 0 ? null : "snow", 0, 0, -20)));
            Add("ladder", Both(Cyl(5, 15, 0, 1.5, 31, "woodLight", 5, 16)), Row(6, k => Rod(0, 3.6 + 4.8 * k, -3.4 + 1.38 * k, 12 - 0.8 * k, 1.3, "woodDark")));

            Add("pizza", Cyl(0, 0.8, 0, 28, 1.6, "woodDark"), Box(17, 0.8, 0, 9, 1.6, 4.4, "woodDark"), Cyl(0, 2.4, 0, 25, 1.8, "pumpkin"), Cyl(0, 3.1, 0, 21.6, 1.4, "petalYellow"), Around(6, 7, (x, z, a) => Cyl(x, 3.9, z, 4.8, 0.8)), Cyl(0, 3.9, 0, 4.8, 0.8),
                Around(6, 3.8, (x, z, a) => Ball(z, 4, x, 2.6, "leaf", 0.9, 1.4)), Row(3, k => Box(0, 3.95, 0, 23.4, 0.3, 0.5, "sand", 15 + 60 * k)));
            Add("burger", Cyl(0, 2, 0, 19, 4, "pumpkin"), Around(9, 7.8, (x, z, a) => Ball(x, 5, z, 5.6, "leafLight", 2)), Cyl(0, 7, 0, 19.6, 3, "cocoa"), Box(0, 8.9, 0, 15.4, 0.8, 15.4, "petalYellow", 45), Cyl(0, 10.2, 0, 18.4, 1.8), Dome(0, 15.6, 0, 20, 9, "pumpkin"),
                Ball(0, 20.2, 0, 1.6, "paper", 0.9), Both(Ball(4.4, 19, -2, 1.6, "paper", 0.9)), Both(Ball(2.2, 19, -5, 1.6, "paper", 0.9)), Ball(0, 17.4, -7.4, 1.6, "paper", 1));
            Add("hot-dog", Row(2, k => Ball(0, 4, k == 0 ? -3.6 : 3.6, 26, "sand", 7, 6.4)), Rod(0, 6.4, 0, 25, 5.4), Both(Ball(12.5, 6.4, 0, 5.4)), Row(8, k => Box(-8.8 + 2.5 * k, 9.2, 0, 3.4, 0.9, 1, "gold", k % 2 == 0 ? 42 : -42)), Box(0, 0.5, 0, 30, 1, 15, "paper"));
            Add("ice-cream-cone", Cone(0, 7.4, 0, 9.6, 14.8, "sand", 180), Cyl(0, 14.8, 0, 10.6, 1.8, "pumpkin"), Ball(0, 18.4, 0, 12), Around(6, 4.6, (x, z, a) => Ball(x, 15.6, z, 4.4, null, 3)), Ball(0, 25, 0, 9.6, "petalWhite"), Ball(0, 30, 0, 4, "paintRed"),
                Box(3.4, 29.4, 1, 1.4, 9, 1.4, "cocoa", 0, -20), Cyl(0, 1.4, 0, 8, 2.8, "metal"));
            Add("donut", Around(10, 6.4, (x, z, a) => Ball(x, 3.4, z, 7.8, "sand", 6.8)), Around(10, 6.4, (x, z, a) => Ball(x, 5, z, 7.2, null, 5)), Around(9, 6.4, (x, z, a) => Box(x, 7.4, z, 2, 0.7, 0.8, new[] { "paper", "gold", "paintBlue" }[(int)(a / 40) % 3], a * 2)));
            Add("fries", Box(0, 6.5, 0, 14, 13, 8), Box(0, 13, 3.6, 14, 5, 1), Both(Box(6.6, 13.4, 0.6, 1, 3, 6.8)), Ball(0, 7, -4, 7, "paper", 7, 1), Row(6, k => Box(-5 + 2 * k, 14 + (k * 5 % 4), -2, 1.7, 13, 1.7, "petalYellow", 0, 6 - 2.4 * k)),
                Row(5, k => Box(-4.2 + 2.1 * k, 16.4 + (k * 3 % 4), 1.2, 1.7, 13, 1.7, "gold", 0, 5 - 2.6 * k)));
            Add("soda-cup", Cyl(0, 8, 0, 10, 16, "paper"), Cyl(0, 8, 0, 10.6, 7), Cyl(0, 16.4, 0, 11.6, 1.6, "snow"), Cyl(0, 17.4, 0, 9, 1, "snow"), Cyl(1.6, 21, 0, 1.2, 9, "paintRed", -14), Rod(4.6, 25.2, 0, 4.4, 1.2, "paintRed"));
            Add("picnic-basket", Box(0, 6, 0, 26, 12, 16, "woodLight"), Row(3, k => Box(0, 2.4 + 3.6 * k, 0, 26.6, 1, 16.6, "woodDark")), Row(5, k => Box(-10 + 5 * k, 5.9, -8.1, 1.2, 11.8, 0.6, "woodDark")), Box(0, 12.6, 3.4, 27.4, 1.4, 9.6, "woodLight"),
                Box(0, 12.8, -3.4, 25, 1.6, 8), Box(0, 10.8, -8.5, 25, 3, 0.6), Hoop(12, 12.4, 12, 1.7, "woodDark"));
            Add("sauce-bottle", Cyl(0, 6.6, 0, 8.6, 13.2), Dome(0, 14.8, 0, 8.6, 3.4), Cone(0, 19, 0, 4, 6.4, "paper"), Box(0, 6.4, -4.3, 5.4, 5.4, 0.6, "paper"), Ball(0, 6.4, -4.6, 3, null, 3, 0.8));
        }

        // ---- Mother's Day ----

        /// <summary>A carnation's head: ruffled petals (boxes, few triangles) round a ball, a paler tuft on top.</summary>
        static PropPart[] Carnation(double x, double y, double z, string color = null, string middle = "petalPink") =>
            Ball(x, y, z, 7.4, color, 5.4).Concat(Around(9, 3.3, (dx, dz, a) => Box(x + dx, y + 0.3, z + dz, 2.7, 2.7, 2.7, color, 45 - a, 45)))
                .Concat(Around(6, 1.7, (dx, dz, a) => Box(x + dx, y + 2.3, z + dz, 1.7, 1.7, 1.7, middle, 45 - a, 45))).ToArray();

        /// <summary>A ball of yarn with two strands wound round it.</summary>
        static PropPart[] Yarn(double x, double y, double z, double w, string color, string strand) =>
            Ball(x, y, z, w, color).Concat(Row(3, k => One(PartShape.Ball, x, y, z, w * 1.03, w * 1.03, w * 0.12, strand, 20, -40 + 40 * k, 30))).ToArray();

        static void Family()
        {
            Add("pram", Row(2, k => Both(Disc(7, 3.8, k == 0 ? -5.4 : 5.4, 7.6, 1.4, "charcoal"))), Both(Disc(7, 3.8, -6.3, 4.6, 0.6, "paper")), Box(0, 5, 0, 15, 1.2, 9, "metal"),
                Ball(0, 9.4, 0, 20, null, 8, 12), Box(0, 11.6, 0, 21, 6.2, 12), Box(0, 15, 0, 21.8, 1.2, 12.8, "paper"), Ball(-5.6, 15.4, 0, 11.4, null, 15, 12.6), Row(2, k => One(PartShape.Ball, -5.6, 15.4, 0, 1.2, 15.6, 13.2, "paper", 0, 0, -14 + 40 * k)),
                Ball(5, 15.2, 0, 10, "petalYellow", 3.6, 10), Ball(1.4, 17.4, -1.4, 4.6, "skin"), Row(2, k => Box(12.6, 17.6, k == 0 ? -5 : 5, 1.1, 8.4, 1.1, "metal", 0, -42)), Disc(15.4, 20.6, 0, 1.7, 12, "woodDark"),
                HeartShape(0, 11, -6.4, 4.4, 0.8, "paper"));
            Add("carnation-pot", Cyl(0, 4, 0, 11.6, 8, "fenceWhite"), Cyl(0, 8.4, 0, 13.4, 1.6, "fenceWhite"), Cyl(0, 9, 0, 11.6, 0.8, "soil"), HeartShape(0, 4.2, -6, 4.4, 0.9, "rose"),
                Cyl(0, 14, 1, 1, 11, "leafDark"), Both(Cyl(3.2, 13, 0, 1, 10, "leafDark", -28)), Cyl(0, 12, -3, 1, 6, "leafDark", 0, -18), Both(Ball(4.4, 10.6, -2, 7, "leaf", 2, 3)),
                Carnation(0, 20.4, 1), Carnation(-6, 18, 0, "petalPink", "paper"), Carnation(6, 18, 0, "petalPink", "paper"), Carnation(0, 15.4, -4.4, "paper"));
            Add("breakfast-tray", Both(Box(11, 1.4, 0, 1.6, 2.8, 15, "woodDark")), Box(0, 3.4, 0, 28, 1.4, 18, "woodLight"), Both(Box(13.6, 5, 0, 1.4, 2.6, 18.6, "woodDark")), Row(2, k => Box(0, 4.6, k == 0 ? -8.8 : 8.8, 28, 1.6, 1, "woodDark")),
                Cyl(-5.4, 4.6, -1.6, 12.4, 1), Cyl(-5.4, 5.2, -1.6, 9.6, 0.6, "snow"), Ball(-4.8, 5.6, -2, 4, "gold", 2.8), Row(2, k => Box(-7 + 5 * k, 7, 6, 4.6, 5, 1.6, "pumpkin", 0, 0, 14)),
                Cyl(7, 7.4, -4, 6.4, 6), Cyl(7, 10.4, -4, 5.2, 0.6, "cocoa"), Box(11, 7.6, -4, 2.4, 3.2, 1.2), Cyl(7, 7.4, 4.6, 3.6, 6.6, "glass"), Cyl(7, 12, 4.6, 0.8, 5, "leafDark"), Carnation(7, 15.4, 4.6, "rose"));
            Add("heart-mug", Cyl(0, 0.7, 0, 20, 1.4, "paper"), Cyl(0, 8.6, 0, 14, 15), Cyl(0, 16.2, 0, 14.8, 1.2, "paper"), Cyl(0, 16.7, 0, 12, 0.8, "cocoa"),
                Row(7, k => Box(6.8 + 4.8 * Math.Cos((-75 + 25 * k) * Math.PI / 180), 8.8 + 4.8 * Math.Sin((-75 + 25 * k) * Math.PI / 180), 0, 1.9, 2.8, 2.2, null, 0, -75 + 25 * k)), HeartShape(0, 9, -7, 7.6, 1.2, "paper"));
            Add("duck-family", Ball(-2, 6.4, 3, 18, "snow", 11.6, 12), Cone(-11, 9.6, 3, 5, 7, "snow", 52), Cyl(5, 12.6, 3, 5, 9, "snow", -10), Ball(6.2, 18.4, 3, 8, "snow"), Cyl(5, 12.2, 3, 6.2, 2, null, -10), Box(11, 17.6, 3, 5, 1.5, 3.8, "coneOrange"),
                Ball(8.4, 19.6, -0.4, 1.3, "charcoal"), Ball(-3, 7.4, -2.4, 11, "stone", 6.4, 2.6), Row(3, k => Ball(-9.4 + 9 * k, 2.8, -7, 6.6, "petalYellow", 5.6, 5.4)), Row(3, k => Ball(-7.2 + 9 * k, 6.4, -7, 4, "petalYellow")),
                Row(3, k => Box(-4.8 + 9 * k, 6.2, -7, 2, 0.9, 1.6, "coneOrange")), Row(3, k => Ball(-6.6 + 9 * k, 7, -8.8, 0.8, "charcoal")));
            Add("knitting-basket", Cyl(0, 4.6, 0, 19, 9.2, "woodLight"), Row(3, k => Cyl(0, 1.2 + 3 * k, 0, 19.8, 1, "woodDark")), Cyl(0, 9.4, 0, 21, 1.6, "woodDark"),
                Yarn(-5, 12, -1.6, 9, null, "paper"), Yarn(5, 12, -1.6, 9, "teal", "paper"), Yarn(0, 13, 4, 9.6, "petalYellow", "gold"), Both(Cyl(5.4, 19, 1, 0.9, 17, "metal", -26)), Both(Ball(9.2, 26.8, 1, 2.2, "paintRed")));
            Add("rocking-chair", Both(Row(9, k => Box(6.6, 1 + 0.032 * Math.Pow(-10 + 2.5 * k, 2), -10 + 2.5 * k, 1.5, 1.3, 3, "woodDark", 0, 0, -Math.Atan(0.064 * (-10 + 2.5 * k)) * 180 / Math.PI))), Both(Box(6.6, 5.4, -5, 1.4, 8, 1.4, "woodDark")), Both(Box(6.6, 5.4, 5, 1.4, 8, 1.4, "woodDark")),
                Box(0, 9.4, 0, 15.4, 1.6, 14, "woodDark"), Box(0, 11, -0.6, 13, 2, 12), Both(Box(6.8, 18, 6.6, 1.5, 18, 1.5, "woodDark")), Row(3, k => Box(-3.6 + 3.6 * k, 18, 6.8, 1.2, 16, 1, "woodLight")), Box(0, 27, 6.6, 16.4, 3.4, 1.8, "woodDark"),
                Box(0, 17, 5.2, 10, 9, 1.6), HeartShape(0, 16.6, 4.2, 4.6, 0.8, "paper"), Both(Box(7, 15.4, 0, 2, 1.2, 13, "woodDark")), Both(Box(7, 12.6, -5.4, 1.3, 5, 1.3, "woodDark")));
        }

        // ---- Father's Day ----

        static void Fathers()
        {
            Add("barbecue-grill", Both(Cyl(6.4, 5.6, -3.4, 1.4, 12, "metal", 12)), Cyl(0, 5.6, 6, 1.4, 12, "metal"), Both(Disc(7.6, 2, -3.4, 4, 1.2, "charcoal")), One(PartShape.Dome, 0, 13.4, 0, 21, 8, 21, null, 180, 0, 0),
                Cyl(0, 17.6, 0, 21.6, 1, "charcoal"), Row(3, k => Rod(-4.4, 18.9, -5 + 3.4 * k, 7.4, 2, "brick")), Row(2, k => Cyl(4.8, 18.8, -3.6 + 5.4 * k, 4.8, 1.5, "cocoa")), One(PartShape.Dome, 0, 25, 11, 21, 9, 21, null, 65, 0, 0),
                Box(0, 24.4, 20, 5, 1.2, 1.2, "woodDark"), Box(14.4, 17, 0, 8, 1.2, 11, "woodLight"), Cyl(14.4, 20, 1, 2.6, 5, "paintYellow"), Cone(14.4, 23.6, 1, 2.2, 2.4, "paintYellow"));
            Add("fishing-bucket", Cyl(0, 5.4, 0, 12.4, 10.8), Cyl(0, 10.8, 0, 13.6, 1.4, "metal"), Cyl(0, 11.2, 0, 11.6, 1, "water"), Cyl(0, 3, 0, 12.8, 1, "metal"),
                Ball(-1.8, 13.4, 0, 5, "coral", 9, 3.4), Pyr(-1.8, 19, 0, 7.4, 4.6, 1.8, "coral", 0, 180), Ball(2.8, 12.8, 1.6, 4.4, "teal", 7, 3), Pyr(2.8, 17.4, 1.6, 6, 4, 1.6, "teal", 0, 180),
                Cyl(10.6, 16, 3, 1.2, 32, "woodDark", -12), Cyl(8, 4, 3, 1.9, 7, "cocoa", -12), Disc(8.8, 8.6, 1.6, 3.2, 1.6, "graphite"), Box(13.9, 21, 1.6, 0.4, 20, 0.4, "paper"), Ball(13.9, 10.4, 1.6, 2.6, "paintRed"));
            Add("shirt-and-tie", Box(0, 13, 0, 18, 26, 6), Both(Box(11, 16.4, 0, 4.4, 19, 5, null, 0, 12)), Both(Box(12.9, 7, 0, 4.8, 2.2, 5.4, "paper", 0, 12)), Both(Box(3.6, 26, -2.4, 7.8, 3.4, 2.8, "paper", 0, -30)), Box(0, 26.4, 1.4, 9, 2.8, 3, "paper"),
                Pyr(0, 23.4, -3.6, 4.6, 4.4, 1.6, "paintRed", 0, 180), Box(0, 15.4, -3.5, 3.8, 13, 0.9, "paintRed"), Pyr(0, 7, -3.5, 5.4, 4, 1.3, "paintRed", 0, 180), Row(4, k => Box(0, 11 + 3 * k, -4, 4, 0.9, 0.4, "gold", 0, 24)),
                Box(5.6, 16.4, -3.2, 5, 5.4, 0.7, "paper"), Box(6.8, 19.6, -3.3, 0.8, 2.6, 0.6, "gold"), Row(3, k => Box(-5.4, 6 + 6 * k, -3.2, 1.2, 1.2, 0.5, "paper")));
            Add("mustache-mug", Cyl(0, 0.7, 0, 20, 1.4, "woodLight"), Cyl(0, 8.6, 0, 14, 15), Cyl(0, 16.2, 0, 14.8, 1.2, "paper"), Cyl(0, 16.7, 0, 12, 0.8, "cocoa"),
                Row(7, k => Box(6.8 + 4.8 * Math.Cos((-75 + 25 * k) * Math.PI / 180), 8.8 + 4.8 * Math.Sin((-75 + 25 * k) * Math.PI / 180), 0, 1.9, 2.8, 2.2, null, 0, -75 + 25 * k)),
                Both(One(PartShape.Ball, 2.5, 7.4, -6.7, 5.6, 3.4, 2, "charcoal", 0, 0, -16)), Both(Cone(5.4, 7.6, -5.6, 1.8, 3, "charcoal", -38)), Both(Disc(2.6, 12, -6.6, 3, 1, "paper")), Both(Disc(2.6, 11.8, -7, 1.4, 1, "charcoal")));
            Add("camp-tent", Pyr(0, 11, 0, 27, 22, 23), Pyr(0, 7.4, -4.7, 11, 14.8, 15, "cocoa"), Both(Box(7, 0.8, -13, 1.2, 1.6, 1.2, "woodDark")), Cyl(0, 23.6, 0, 0.9, 5, "woodDark"), Pyr(2.4, 25, 0, 2.4, 4.4, 0.6, "paintRed", 0, -90),
                Box(0, 0.4, 0, 28, 0.8, 24, "sand"), Box(0, 1.4, -12.4, 8, 1.4, 3, "paintRed"));
            Add("campfire", Row(8, k => Box(7 * Math.Cos(k * Math.PI / 4), 1.2, 7 * Math.Sin(k * Math.PI / 4), 3.6, 2.6, 3.2, k % 2 == 0 ? "stone" : "stoneDark", 20 - 45 * k)), Row(3, k => Box(0, 2.4, 0, 12, 2, 2, "bark", 30 + 60 * k)),
                Cone(0, 8, 0, 7, 12), Both(Cone(2.4, 6.4, 1, 4.4, 8, "coneOrange", -14)), Cone(0, 6.8, -2.4, 4, 8, "petalYellow"));
            Add("penguin-pair", Ball(-3, 9.4, 1, 14, "navy", 19, 12), Ball(-3, 8.6, -1.6, 10.4, "snow", 15, 9), Ball(-3, 20.4, 1, 9.6, "navy"), Row(2, k => Ball(-4.8 + 3.6 * k, 21.4, -3, 1.4, "snow")),
                Cone(-3, 19.8, -4.6, 2.4, 3.6, "coneOrange", 0, -90), Row(2, k => Box(-6 + 6 * k, 0.6, -4.4, 4.2, 1.2, 4, "coneOrange")), Row(2, k => One(PartShape.Ball, k == 0 ? -10 : 4, 11, 1, 2.6, 12, 6, "navy", 0, 0, k == 0 ? -18 : 18)),
                Box(-3, 14.9, -5.2, 6.4, 2.4, 1.4), Ball(8, 5.2, -3, 8.4, "graphite", 10, 7.4), Ball(8, 11.4, -3, 6.2, "snow"), Ball(8, 12.6, -2.6, 6, "charcoal", 4.6), Row(2, k => Ball(6.7 + 2.6 * k, 11.6, -5.8, 0.9, "charcoal")), Cone(8, 10.6, -6.2, 1.6, 2, "coneOrange", 0, -90));
        }

        // ---- Street ----

        static void Street()
        {
            Add("newsstand", Box(0, 1, 0, 26, 2, 15, "stone"), Box(0, 13, 3, 24, 22, 8), Both(Box(11, 14, -4, 2, 24, 7)), Box(0, 8, -4, 22, 12, 6), Box(0, 14.6, -4.6, 24, 1.4, 8, "woodLight"), Box(0, 20, -1.2, 20, 9, 0.8, "wallCream"),
                Row(6, k => Box(-11.25 + 4.5 * k, 26.4, -5.4, 4.5, 1.4, 11, k % 2 == 0 ? "paintRed" : "paper", 0, 0, -24)), Box(0, 29.6, 3, 24, 5, 7), Box(0, 29.8, -0.8, 17, 2.6, 0.6, "gold"),
                Row(4, k => Box(-8.1 + 5.4 * k, 8.2, -7.3, 4.4, 8, 0.6, "paper")), Row(4, k => Box(-8.1 + 5.4 * k, 11, -7.7, 3.4, 1.2, 0.4, "charcoal")), Row(4, k => Box(-8.1 + 5.4 * k, 7.4, -7.7, 3.4, 3.4, 0.4, k % 2 == 0 ? "sky" : "coral")),
                Row(4, k => Box(-7.5 + 5 * k, 15.8, -4.6, 3.8, 1.2, 5, k % 2 == 0 ? "paintYellow" : "paintBlue")));
            Add("parking-meter", Cyl(0, 0.6, 0, 6, 1.2, "charcoal"), Cyl(0, 9, 0, 1.8, 17, "graphite"), Box(0, 21, 0, 8, 9, 5), Disc(0, 25.4, 0, 8, 5), Disc(0, 25.4, -2.7, 6.2, 0.6, "paper"), Box(0.8, 26.4, -3.2, 0.8, 3, 0.4, "paintRed", 0, -30),
                Box(-1.7, 20, -2.7, 3, 4.4, 0.6, "paper"), Box(2, 21.4, -2.7, 2.4, 1, 0.6, "charcoal"), Disc(2, 18.8, -2.7, 2, 0.8, "gold"));
            Add("ad-column", Cyl(0, 1.6, 0, 15, 3.2, "stoneDark"), Cyl(0, 15, 0, 13, 25, "wallCream"), Cyl(0, 28, 0, 16, 2, null), One(PartShape.Dome, 0, 29, 0, 15, 9, 15, null, 0, 0, 0), Ball(0, 34.4, 0, 2.6, "gold"),
                Row(3, k => Box(6.4 * Math.Sin((k - 1) * 0.95), 20.4, -6.4 * Math.Cos((k - 1) * 0.95), 5.4, 8.4, 0.8, k == 0 ? "paintYellow" : k == 1 ? "paintRed" : "teal", 54.4 * (1 - k))),
                Row(3, k => Box(6.4 * Math.Sin((k - 1) * 0.95), 10, -6.4 * Math.Cos((k - 1) * 0.95), 5.4, 9, 0.8, k == 0 ? "paintLilac" : k == 1 ? "sky" : "coral", 54.4 * (1 - k))),
                Disc(0, 21.2, -7, 3.4, 0.6, "paper"), Box(0, 7.4, -7, 3.6, 1, 0.6, "paper"));
            Add("vending-machine", Box(0, 15, 0, 17, 29, 11), Box(0, 0.8, 0, 15, 1.6, 10, "charcoal"), Box(-2.2, 17, -5.6, 11, 18, 0.8, "night"), Box(0, 28, -5.7, 15, 2.6, 0.8, "paper"), Row(3, k => Box(-2.2, 9.6 + 5.8 * k, -6.2, 11, 0.7, 1, "metal")),
                Row(12, k => Box(-6.2 + 2.7 * (k % 4), 11.8 + 5.8 * (k / 4), -6.2, 1.7, 3.6, 1, new[] { "coneOrange", "paintGreen", "paintYellow", "sky", "rose" }[k * 3 % 5])), Box(5.8, 19.6, -5.8, 2.6, 6, 0.8, "metal"), Box(5.8, 14.6, -5.8, 2.6, 1, 0.8, "gold"), Box(-2.2, 4.6, -5.7, 9, 3.4, 0.8, "charcoal"));
            Add("cat-house", Both(Box(8, 1, 2, 2, 2, 9, "woodDark")), Box(0, 9.6, 2, 20, 15, 10, "woodLight"), Row(3, k => Box(0, 6 + 3.6 * k, -3.2, 20, 0.6, 0.5, "woodDark")), Box(0, 19.6, -0.9, 23, 1.4, 7.6, null, 0, 0, -38), Box(0, 19.6, 4.9, 23, 1.4, 7.6, null, 0, 0, 38), Box(0, 22, 2, 23, 1.4, 1.6, "woodDark"),
                Box(-4, 7.4, -3.4, 8.8, 9.6, 0.8, "charcoal"), Disc(-4, 12.2, -3.4, 8.8, 0.8, "charcoal"), Disc(5.4, 11, -3.4, 5, 0.8, "lampLight"), Box(5.4, 11, -3.9, 0.7, 5, 0.4, "woodDark"), Box(5.4, 11, -3.9, 5, 0.7, 0.4, "woodDark"),
                Ball(-4, 3.6, -8, 6.4, "pumpkin", 7.2, 5.4), Ball(-4, 8.6, -9, 5.6, "pumpkin", 5), Row(2, k => Cone(-5.8 + 3.6 * k, 11.4, -8.8, 2.2, 2.8, "pumpkin")), Row(2, k => Box(-5.2 + 2.4 * k, 9.2, -11.6, 0.9, 1, 0.5, "charcoal")), Box(-4, 7.9, -11.7, 0.9, 0.7, 0.5, "petalPink"),
                Row(2, k => Ball(-5.6 + 3.2 * k, 0.9, -10.8, 2, "paper", 1.6)), Rod(-0.4, 1, -7, 5, 1.4, "pumpkin"), Cyl(6.6, 1, -8.6, 5, 2, "paintBlue"), Cyl(6.6, 2, -8.6, 4, 0.4, "water"));
            Add("bottle-bank", Cyl(0, 6.6, 0, 18, 13.2), One(PartShape.Dome, 0, 13.2, 0, 18, 18, 18, null, 0, 0, 0), Cyl(0, 0.9, 0, 18.8, 1.8, "charcoal"), Cyl(0, 13.2, 0, 18.6, 1.2, "charcoal"), Cyl(0, 22.8, 0, 2.6, 2.4, "charcoal"), Disc(0, 16.8, -7.2, 5, 1.8, "charcoal"),
                Row(3, k => Box(3 * Math.Sin(k * 2.0944), 6.8 + 3 * Math.Cos(k * 2.0944), -9.1, 5, 1.6, 0.7, "paper", 0, -120 * k)), Row(3, k => Pyr(3 * Math.Sin(k * 2.0944) + 2.8 * Math.Cos(k * 2.0944), 6.8 + 3 * Math.Cos(k * 2.0944) - 2.8 * Math.Sin(k * 2.0944), -9.1, 3, 2.2, 0.8, "paper", 0, -90 - 120 * k)));
            Add("walk-light", Cyl(0, 0.8, 0, 6, 1.6, "charcoal"), Cyl(0, 9, 0, 1.8, 17, "graphite"), Box(0, 24, 0, 9, 16, 6, "charcoal"), Disc(0, 28, -3.1, 6, 0.8, "paintRed"), Disc(0, 20, -3.1, 6, 0.8, "paintGreen"), Box(0, 28, -3.7, 1.4, 3.4, 0.5, "paper"),
                Box(0, 20.2, -3.7, 1.4, 2.6, 0.5, "paper"), Both(Box(0.8, 18.4, -3.7, 0.7, 2, 0.5, "paper", 0, 26)), Both(Box(1.1, 20.6, -3.7, 0.6, 2, 0.5, "paper", 0, 34)), Box(0, 32.2, -1.6, 9, 0.8, 4, "charcoal"), Box(0, 24, -3.6, 8, 0.8, 1.2, "graphite"), Box(0, 11, -1.4, 3.6, 5, 2.4), Disc(0, 11.6, -2.8, 1.6, 0.6, "paper"));
        }

        // ---- Public transport ----

        static void Commute()
        {
            Add("turnstile", Both(Box(10, 9, 0, 6, 18, 15)), Both(Box(10, 18.4, 0, 6.6, 1.2, 15.6, "metal")), Both(Box(10, 1, 0, 6.6, 2, 15.6, "charcoal")), Both(Box(10, 11.6, -7.7, 4, 5, 0.6, "charcoal")),
                Box(-10, 11.6, -8.1, 3, 1.2, 0.4, "leafLight"), Pyr(-10, 12.9, -8.1, 3, 1.8, 0.4, "leafLight"), Box(10, 11.6, -8.1, 3.4, 1, 0.4, "paintRed", 0, 45), Box(10, 11.6, -8.1, 3.4, 1, 0.4, "paintRed", 0, -45), Both(Disc(10, 6, -7.7, 3, 0.6, "gold")),
                Ball(-6.4, 13, -2, 4.4, "graphite"), Rod(-0.4, 13, -2, 11.6, 1.5, "metal"), Box(-4.6, 17.4, -2, 1.5, 8, 1.5, "metal", 0, -22), Box(-4.6, 8.6, -2, 1.5, 8, 1.5, "metal", 0, 22));
            Add("ticket-machine", Box(0, 14, 0, 16, 28, 10), Box(0, 1, 0, 16.8, 2, 10.8, "charcoal"), Box(0, 29.4, 0, 17, 3, 11, "paintYellow"), Box(-5.4, 29.4, -5.7, 3.4, 2, 0.5, "paper"), Box(2, 29.4, -5.7, 8, 0.9, 0.5, "charcoal"),
                Box(-2, 20.6, -5.2, 10, 9, 0.8, "charcoal"), Box(-2, 20.6, -5.6, 8.8, 7.8, 0.6, "sky"), Row(2, k => Box(-4.2 + 4.4 * k, 18.4, -6, 3.4, 1.8, 0.4, k == 0 ? "paintGreen" : "coral")), Box(-2, 22.4, -6, 6.6, 1, 0.4, "paper"),
                Row(9, k => Box(4.6 + 1.3 * (k % 3), 20.4 + 1.5 * (k / 3), -5.3, 0.9, 1, 0.8, "paper")), Box(5.9, 16.4, -5.3, 2.4, 1, 0.8, "charcoal"),
                Box(-3.6, 11, -5.3, 7, 1.4, 0.8, "charcoal"), Box(-3.6, 9.6, -6.2, 5.4, 3, 0.4, "leafLight"), Box(4.4, 11, -5.3, 4.6, 1.4, 0.8, "charcoal"), Box(4.4, 9.4, -6.2, 3.4, 3.4, 0.4, "paintBlue"), Box(0, 4.6, -5.3, 9, 3, 0.8, "charcoal"));
            Add("escalator", Row(7, k => Box(-10.5 + 3.5 * k, 1.5 + 1.5 * k, 0, 3.5, 3 + 3 * k, 9, "graphite")), Row(7, k => Box(-10.5 + 3.5 * k, 3.3 + 3 * k, 0, 3.5, 0.7, 9, "paintYellow")),
                Box(14.6, 11, 0, 4, 22, 9, "graphite"), Box(14.6, 22.3, 0, 4, 0.7, 9, "paintYellow"),
                Row(2, z => Box(0.4, 12.6, -5.4 + 10.8 * z, 27, 10, 1.6, null, 0, 40.6)), Row(2, z => Box(-0.6, 17.4, -5.4 + 10.8 * z, 29, 1.6, 2.2, "charcoal", 0, 40.6)), Row(2, z => Box(14.4, 26.8, -5.4 + 10.8 * z, 6.6, 1.6, 2.2, "charcoal")), Row(2, z => Box(14.8, 15, -5.4 + 10.8 * z, 4.6, 23, 1.6)),
                Disc(12.4, 7, -6.4, 8, 0.8, "paper"), Box(12.4, 6, -6.9, 1.6, 3.4, 0.5, "paintGreen"), Pyr(12.4, 8.8, -6.9, 4.6, 2.8, 0.5, "paintGreen"));
            Add("metro-car", Box(0, 12.4, 2, 22, 19, 14), Rod(0, 21.4, 2, 21, 5, "metal"), Box(0, 21.2, 2, 21, 2, 13.6, "metal"), Box(0, 15.8, -5.2, 18, 8, 0.8, "charcoal"), Both(Box(4.5, 15.8, -5.6, 7.8, 6.6, 0.6, "glass")), Box(0, 21, -5.2, 11, 2.2, 0.8, "charcoal"), Box(0, 21, -5.7, 6.4, 0.9, 0.4, "lampLight"),
                Box(0, 9.6, -5.2, 22, 1.8, 0.8, "paper"), Both(Disc(7.6, 6.6, -5.2, 3.6, 1.2, "lampLight")), Box(0, 5.6, -5.4, 6, 3, 1.4, "charcoal"), Box(0, 2.4, 2, 19, 2, 13, "charcoal"),
                Both(Box(7, 1.2, -1, 1.4, 1.2, 21, "metal")), Row(4, k => Box(0, 0.5, -9 + 6 * k, 19, 1, 2.4, "woodDark")));
            Add("route-map", Both(Box(12, 12, 1, 1.8, 24, 1.8, "graphite")), Both(Box(12, 0.6, 1, 5, 1.2, 6, "charcoal")), Box(0, 18, 0, 26, 19, 1.8), Box(0, 17.2, -1, 23.6, 15, 0.6, "snow"), Box(0, 26, -1, 9, 1.2, 0.5, "paper"),
                Box(0, 18, -1.5, 20, 1.3, 0.5, "paintGreen"), Box(-3, 17.4, -1.6, 1.3, 12.6, 0.5, "paintBlue"), Box(3, 17.4, -1.7, 1.3, 16.4, 0.5, "paintRed", 0, -45), Row(3, k => Disc(-9 + 9.2 * k + (k == 1 ? 3 : 0), 18, -2, 2.4, 0.6, "charcoal")), Disc(-3, 18, -2, 2.8, 0.6, "charcoal"), Disc(-3, 18, -2.4, 1.6, 0.4, "paper"),
                Disc(3.2, 18, -2.4, 1.6, 0.4, "paper"), Disc(-3, 12.4, -2, 2.2, 0.6, "charcoal"), Disc(-3, 22.8, -2, 2.2, 0.6, "charcoal"), Disc(7.6, 22.4, -2, 2.2, 0.6, "charcoal"));
            Add("platform-clock", Cyl(0, 0.8, 0, 7, 1.6, "charcoal"), Cyl(0, 11, 0, 1.8, 20, "graphite"), Disc(0, 25, 0, 13, 4), Disc(0, 25, -2.1, 10.6, 0.6, "snow"), Ring(4, 0, 25, 4.2, (x, y, a) => Box(x, y, -2.5, 1, 1, 0.4, "charcoal")), Box(0, 26.7, -2.6, 0.9, 3.8, 0.4, "charcoal"), Box(1.2, 25, -2.6, 2.8, 0.9, 0.4, "charcoal"), Disc(0, 25, -2.9, 1.2, 0.4, "paintRed"),
                Box(0, 14.4, -1, 13, 4, 1.6), Box(-1, 14.4, -1.9, 7, 0.9, 0.4, "paper"), Pyr(3.6, 14.4, -1.9, 2.8, 2.6, 0.4, "paper", 0, -90));
            Add("token-stack", Row(4, k => Cyl(-3.4 + (k % 2) * 0.6, 0.8 + 1.6 * k, 0, 8, 1.4)), Row(2, k => Cyl(5 - 0.5 * k, 0.8 + 1.6 * k, 1, 8, 1.4)), Cyl(-2.8, 6.4, 0, 5.4, 0.4, "paper"), Cyl(4.5, 3.2, 1, 5.4, 0.4, "paper"), Box(-2.8, 6.8, 0, 3.2, 0.4, 1.8, "charcoal"), Box(4.5, 3.6, 1, 3.2, 0.4, 1.8, "charcoal"));
        }

        // ---- The signs of a screen ----

        static void Icons()
        {
            Add("smartphone", Box(0, 1.2, 1, 12, 2.4, 9, "charcoal"), Box(0, 16.4, 0, 16, 29, 2.6), Box(0, 16.8, -1.2, 14, 24.6, 0.8, "night"), Box(0, 27.6, -1.8, 4, 0.9, 0.4, "charcoal"), Box(0, 25, -1.8, 9, 1.4, 0.4, "paper"),
                Row(9, k => Box(-4.2 + 4.2 * (k % 3), 21.4 - 4.4 * (k / 3), -1.9, 3.1, 3.1, 0.6, new[] { "paintRed", "paintYellow", "paintGreen", "sky", "paintLilac", "coneOrange", "teal", "rose", "lime" }[k])), Box(0, 7.6, -1.9, 11.4, 3.4, 0.6, "graphite"), Row(3, k => Box(-3.4 + 3.4 * k, 7.6, -2.3, 2.2, 2.2, 0.4, k == 1 ? "leafLight" : "paper")));
            Add("toggle", Both(Disc(6, 7, 0, 14, 5)), Box(0, 7, 0, 12, 14, 5), Both(Disc(6, 7, -1.6, 11.6, 3, "leafLight")), Box(0, 7, -1.6, 12, 11.6, 3, "leafLight"), Disc(6, 7, -3.4, 10, 2.4, "snow"), Box(-5, 7, -3.2, 1.4, 5, 0.6, "snow"));
            Add("cursor-arrow", Cyl(0, 0.7, 0, 10, 1.4, "charcoal"), Row(8, k => Box(-6.5 + (8.4 - 1.05 * k) * 0.5 + 0.55 * k * 0.5 - 0.25 * k + 3, 9 + 2 * k, 0, 13.4 - 1.7 * k, 2.1, 3)), Box(1.6, 5.4, 0, 3.6, 9, 3, null, 0, 24),
                Row(6, k => Box(-3.4 - 0.12 * k, 11 + 2 * k, -1.7, 1.6, 2.1, 0.5, "snow")));
            Add("download-tray", Both(Box(11.4, 6, 0, 3, 10, 12)), Box(0, 2, 0, 25.8, 4, 12), Both(Box(11.4, 11.4, 0, 3.6, 1, 12.6, "paper")), Box(0, 2.2, -6.2, 8, 1.4, 0.6, "paper"), Box(0, 21, 0, 6, 11, 4, "paintGreen"), Pyr(0, 11.4, 0, 16, 9, 4, "paintGreen", 0, 180), Box(-2, 21, -2.2, 1.2, 9, 0.5, "snow"));
            Add("power-key", Cyl(0, 1.2, 0, 14, 2.4, "charcoal"), Disc(0, 13.4, 0, 22, 4, "graphite"), Disc(0, 13.4, -1.4, 18.6, 3), Ring(20, 0, 13, 5.6, (x, y, a) => a > 55 && a < 125 ? new PropPart[0] : Box(x, y, -3.2, 1.6, 2.1, 0.8, "snow", 0, a)), Box(0, 17, -3.2, 1.8, 7.4, 0.8, "snow"));
            Add("wifi-router", Box(0, 3, 0, 24, 5, 13), Box(0, 0.4, 0, 20, 0.8, 11, "charcoal"), Row(4, k => Box(-7.5 + 5 * k, 3.4, -6.6, 1.8, 1, 0.5, k == 3 ? "coral" : "leafLight")), Both(Cyl(10, 13, 4, 1.7, 16, "charcoal")), Both(Ball(10, 21, 4, 2.4, "charcoal")),
                Ball(0, 10, 0, 3, "paintBlue"), Row(2, r => Row(7, k => Box((6 + 4.6 * r) * Math.Sin((k - 3) * 0.26), 10 + (6 + 4.6 * r) * Math.Cos((k - 3) * 0.26), 0, 1.6 + 1.2 * (r + 0.4), 1.7, 1.7, "paintBlue", 0, -(k - 3) * 14.9))));
            Add("file-folder", Box(-6.4, 18.6, 1.6, 10, 4, 1.4), Box(0, 9.4, 1.6, 26, 17, 1.4), Box(1, 12.4, 0.2, 22, 14, 0.8, "snow", 0, 3), Box(2, 11.4, -0.8, 22, 14, 0.8, "paper", 0, -3), Row(3, k => Box(0, 17 - 2.2 * k, -1.3, 14 - 3 * k, 0.8, 0.4, "graphite")), Box(0, 6.6, -2.4, 27, 13, 1.4, null, 0, 0, -10), Box(-7, 7.6, -3.4, 7, 3, 0.6, "paper", 0, 0, -10));
        }

        // ---- A packing room ----

        static void Packing()
        {
            Add("parcel", Box(0, 8, 0, 20, 16, 16, "woodLight"), Box(0, 16.1, 0, 5, 0.5, 16.2, "wallCream"), Box(0, 13.4, -8.1, 5, 5.4, 0.5, "wallCream"), Box(-5.4, 7, -8.2, 7, 9, 0.6), Box(-5.4, 7, -8.6, 5.4, 7.4, 0.4, "paper"),
                Box(-5.4, 9, -8.9, 3.4, 3, 0.4), Box(-5.4, 6.6, -8.9, 0.9, 3, 0.4), Box(-5.4, 4.6, -8.9, 3, 0.8, 0.4), Row(2, k => Box(4.4 + 3.6 * k, 6, -8.2, 1, 5, 0.5, "woodDark")), Row(2, k => Pyr(4.4 + 3.6 * k, 9.6, -8.2, 3, 2.8, 0.5, "woodDark")), Box(6.2, 2.8, -8.2, 7, 0.8, 0.5, "woodDark"));
            Add("open-box", Box(0, 6, 0, 19, 12, 15, "woodLight"), Box(0, 12.1, 0, 17, 0.6, 13, "woodDark"), Both(Box(12.2, 12.6, 0, 7.4, 0.9, 15, "woodLight", 0, -22)), Box(0, 13.6, 9.4, 19, 0.9, 6, "woodLight", 0, 0, -30), Box(0, 9.6, -8.8, 19, 6.4, 0.9, "woodLight", 0, 0, 14),
                Row(9, k => Ball(-6.4 + 6.4 * (k % 3), 12.8, -4 + 4 * (k / 3), 4.2, k % 2 == 0 ? "snow" : "paper", 2.6)), Box(-2, 15.4, 1, 6, 6, 5, null, 14), Box(-2, 18.6, 1, 2, 0.6, 5.2, "gold", 14), Box(0, 3.4, -7.7, 8, 3, 0.5, "paper"));
            Add("tape-gun", Box(0, 0.8, 0, 22, 1.6, 9, "charcoal"), Box(-1, 3.4, 0, 17, 4, 7), Disc(-2, 10, 0, 14, 5, "coneOrange"), Disc(-2, 10, 0, 9, 5.6, "paper"), Disc(-2, 10, 0, 6.4, 6.2), Box(6.6, 10.4, 0, 9, 0.7, 4.8, "coneOrange", 0, -24), Box(10, 7, 0, 1.6, 5, 7, "metal"), Row(4, k => Pyr(10, 10, -2.6 + 1.75 * k, 1.4, 1.6, 1.6, "metal")));
            Add("pallet-stack", Row(3, k => Box(-10 + 10 * k, 1.4, 0, 3, 2.8, 17, "woodDark")), Row(5, k => Box(0, 3.4, -7.2 + 3.6 * k, 25, 1.2, 2.6, "bark")), Both(Box(6, 9, 0, 11.4, 10, 14, "woodLight")), Both(Box(6, 9, -7.1, 2.4, 10.1, 0.4, "wallCream")), Both(Box(6, 14.1, 0, 2.4, 0.4, 14.1, "wallCream")), Box(0, 19, 0.6, 12, 9.6, 12, "woodLight"), Box(0, 23.9, 0.6, 2.6, 0.4, 12.2, "wallCream"),
                Box(0, 19, -5.6, 7, 6.4, 0.5), Box(0, 19, -6, 4.4, 4.4, 0.4, "paper", 0, 45), Box(0, 19.4, -6.4, 0.9, 2.6, 0.4, "charcoal"), Both(Box(9.4, 7.6, -7.3, 2.6, 3, 0.4, "paper")));
            Add("label-roll", Box(0, 0.8, 0, 16, 1.6, 12, "charcoal"), Both(Box(7, 7.6, 1, 1.4, 13, 5)), Rod(0, 11, 1, 15, 2, "metal"), Rod(0, 11, 1, 11.6, 11, "paper"), Rod(0, 11, 1, 12.2, 5, "woodDark"), Box(0, 6.4, -4.6, 11.6, 9.4, 0.5, "paper"), Box(0, 1.9, -7.4, 11.6, 0.5, 6, "paper"),
                Row(2, k => Box(0, 8.6 - 4.6 * k, -5, 8, 3.4, 0.5, k == 0 ? "paintRed" : "paintGreen")), Row(2, k => Box(0, 8.6 - 4.6 * k, -5.4, 4.6, 0.9, 0.4, "snow")), Box(0, 2.3, -8, 8, 0.4, 3, "paintYellow"));
            Add("hazard-stand", Cyl(0, 0.8, 0, 9, 1.6, "charcoal"), Cyl(0, 6, 0, 1.8, 10, "metal"), Box(0, 20, 0, 15.4, 15.4, 1.8, null, 0, 45), Box(0, 20, -0.9, 12, 12, 0.8, "snow", 0, 45), Ball(0, 17.8, -1.6, 6, "coneOrange", 6, 1.6), Cone(-0.2, 22.2, -1.6, 5.4, 7.4, "coneOrange"), Cone(2.2, 20.4, -1.7, 2.8, 5, "coneOrange", -14), Cone(-2.3, 20, -1.7, 2.6, 4.4, "coneOrange", 14), Ball(0, 17.4, -2.2, 3.2, "gold", 3.6, 1.2), Box(0, 13.8, -1.5, 6, 0.9, 0.5, "charcoal"));
            Add("spray-can", Cyl(0, 8, 0, 8, 16), Cyl(0, 0.5, 0, 8.4, 1, "metal"), Dome(0, 16, 0, 8, 5, "metal"), Cyl(0, 19.4, 0, 3.6, 3, "snow"), Box(0, 19.8, -1.8, 1, 1, 0.8, "charcoal"), Cyl(0, 13.6, 0, 8.2, 1.4, "snow"), Box(0, 7.4, -3.9, 4.4, 4.4, 0.8, "paintRed", 0, 45), Box(0, 7.4, -4.2, 3, 3, 0.6, "snow", 0, 45), Box(0, 7.4, -4.6, 0.8, 2, 0.4, "charcoal"));
            Add("milk-carton", Box(0, 8, 0, 9, 16, 9, "snow"), Box(0, 3.4, 0, 9.2, 5, 9.2), Box(0, 18.2, -2.2, 9, 0.8, 6.4, null, 0, 0, -45), Box(0, 18.2, 2.2, 9, 0.8, 6.4, null, 0, 0, 45), Box(0, 21.2, 0, 9, 2.6, 1), Disc(0, 18.4, -3, 2.8, 1.6, "paintRed"), Ball(-1.6, 11.8, -4.4, 3.4, "charcoal", 2.8, 0.8), Ball(2.2, 9, -4.4, 2.6, "charcoal", 2.2, 0.8), Box(0, 3.4, -4.7, 6, 1.2, 0.4, "snow"));
        }

        // ---- A bedroom in the morning ----

        static void Bedroom()
        {
            Add("unmade-bed", Box(0, 3, 0, 23, 4, 22, "woodDark"), Both(Box(10.4, 1, -10, 2, 2, 2, "woodDark")), Box(0, 10, 11, 24, 18, 1.8, "woodDark"), Box(0, 6.8, 0, 22, 4, 21, "snow"), Both(Box(5.2, 10, 7, 9, 3, 6, "paper", 6)), Box(-1, 9.8, -3.4, 23.4, 2.6, 14.4), Box(-3, 11.4, 3, 18, 2.4, 4.4, "wallCream", -9),
                Box(5.4, 11.6, -4, 9, 1.8, 7, null, 28), Box(-1, 5.6, -10.9, 23.4, 7, 1), Row(3, k => Box(-8 + 7 * k, 11.3, -6, 2, 0.5, 9, "wallCream")));
            Add("curtain-window", Box(0, 1, 0, 24, 2, 5, "woodDark"), Box(0, 13, 1, 20, 22, 1.6, "snow"), Both(Box(4.4, 13, 0, 7.4, 18.6, 0.6, "sky")), Ball(-3.6, 16.4, -0.4, 6.4, "gold", 6.4, 0.6), Box(0, 5.6, -0.4, 16.4, 4, 0.5, "leafLight"), Box(0, 13, -0.6, 1.4, 20, 0.6, "snow"), Rod(0, 25.4, -1.4, 28, 1.4, "gold"), Both(Ball(14, 25.4, -1.4, 2.4, "gold")),
                Both(Box(10.6, 14.4, -1.4, 6, 21.4, 1.8)), Both(Box(11, 5.4, -1.4, 4.4, 6, 1.6)), Both(Box(10.4, 9.4, -2.4, 6.4, 1.2, 0.8, "gold")), Both(Row(2, k => Box(9 + 3 * k, 18, -2.5, 0.8, 13, 0.4, "wallCream"))));
            Add("nightstand", Box(0, 6.6, 0, 17, 11, 13, "woodLight"), Box(0, 12.6, 0, 19, 1.2, 14.4, "woodDark"), Row(2, k => Box(0, 4.4 + 5 * k, -6.7, 14, 4, 0.5, "bark")), Row(2, k => Ball(0, 4.4 + 5 * k, -7.4, 1.6, "gold")), Both(Box(7, 0.6, -5, 2, 1.4, 2, "woodDark")), Cyl(-4.4, 13.8, 1, 5, 1.2, "metal"), Cyl(-4.4, 17, 1, 1.2, 6, "metal"), Cyl(-4.4, 21.6, 1, 8.6, 5.4),
                Cyl(-4.4, 24.5, 1, 6, 0.6, "lampLight"), Box(4.6, 15.6, -1.6, 8, 4.8, 3.6, "paintRed"), Box(4.6, 15.4, -3.5, 6.2, 3, 0.4, "night"), Row(3, k => Box(2.8 + 1.8 * k, 15.4, -3.8, 1, 1.8, 0.3, "lime")), Box(4.6, 18.4, -1.6, 5.4, 0.9, 2, "gold"));
            Add("slippers", Both(Box(4.6, 0.8, 0, 7, 1.6, 15, "wallCream")), Both(Ball(4.6, 1, -6.4, 7, "wallCream", 1.7, 7)), Both(Ball(4.6, 1, 6.6, 7, "wallCream", 1.7, 7)), Both(Ball(4.6, 2.2, -4.4, 7.8, null, 6.4, 11)), Both(Ball(4.6, 5.4, -5.4, 2.8, "snow")));
            Add("standing-mirror", Both(Box(7.6, 0.9, 0, 2, 1.8, 11, "woodDark")), Both(Box(8.6, 10, 0, 1.4, 19, 1.8, "woodDark")), Both(Ball(8.6, 20, 0, 2.4, "gold")), Disc(0, 18.4, 0, 14.6, 1.8), Box(0, 11.6, 0, 14.6, 13.6, 1.8), Disc(0, 18.4, -0.8, 12, 1.2, "glass"), Box(0, 12, -0.8, 12, 12, 1.2, "glass"), Box(-2.4, 16.4, -1.6, 1.4, 9, 0.3, "snow", 0, -28), Box(1, 13.4, -1.6, 1, 7, 0.3, "snow", 0, -28));
            Add("toaster", Box(0, 6.4, 0, 20, 10, 10), Box(0, 11.4, 0, 18, 1.4, 8.4, "metal"), Both(Box(8.4, 0.7, 0, 2, 1.4, 9, "charcoal")), Row(2, k => Box(0, 12.2, -2 + 4 * k, 14.4, 0.5, 2.4, "night")), Row(2, k => Box(0, 14.6, -2 + 4 * k, 11, 5.6, 1.5, "cocoa")), Row(2, k => Box(0, 14.4, -2.7 + 4 * k, 9, 4.4, 0.6, "sand")), Both(Row(2, k => Ball(3.4, 17.2, -2 + 4 * k, 5, "cocoa", 3, 1.5))),
                Box(10.8, 8, 0, 2.4, 1.6, 3.4, "charcoal"), Box(0, 4.4, -5.2, 17, 1, 0.5, "metal"), Row(3, k => Ball(-5 + 5 * k, 7.6, -5.2, 2, k == 1 ? "gold" : "snow", 2, 1)));
            Add("cat-bowl", Cyl(0, 0.6, 0, 15, 1.2, "charcoal"), Cyl(0, 3, 0, 14, 4.6), Cyl(0, 5.4, 0, 12.4, 0.8, "snow"), Dome(0, 5.4, 0, 11, 3.4, "cocoa"), Ring(6, 0, 0, 3.4, (x, z, a) => Ball(x, 7.6, z, 2.4, "woodDark")), Ball(0, 8.6, 0, 2.6, "bark"), Ball(0, 2.8, -7, 3, "snow", 2.4, 0.8), Row(3, k => Ball(-1.8 + 1.8 * k, 4.6, -6.9, 1.2, "snow", 1.2, 0.8)));
            Add("ironing-board", Both(Box(3.4, 6.4, 0, 1.2, 15, 1.2, "metal", 0, 42)), Both(Box(5.6, 0.6, 0, 1.4, 1.2, 9, "charcoal")), Box(-2, 13, 0, 20, 1.6, 8.4), Ball(8, 13, 0, 8.4, null, 1.6, 8.4), Row(4, k => Box(-10 + 5 * k, 13.9, 0, 1.4, 0.3, 8.5, "wallCream")), Box(-4.4, 14.6, 0, 9, 1.2, 6.4, "metal"), Box(-4, 16.6, 0, 7.4, 3, 5, "paintBlue"), Box(-4, 20.4, 0, 7.4, 1.4, 1.8, "charcoal"), Row(2, k => Box(-7 + 6 * k, 19, 0, 1.4, 2.4, 1.6, "charcoal")));
        }

        // ---- A day when nothing goes right ----

        static void Mishaps()
        {
            Add("spilled-mug", Ball(-7, 0.5, -1, 16, "cocoa", 1, 12), Ball(-12, 0.5, -5, 8, "cocoa", 1, 6), Ball(-3, 0.6, -6, 7, "cocoa", 1, 5), Rod(4, 5.4, 0, 11, 10.4), Rod(-1.8, 5.4, 0, 0.8, 11, "snow"), Rod(-2.1, 5.4, 0, 0.6, 8.6, "cocoa"), Rod(9.8, 5.4, 0, 0.8, 10.6, "snow"),
                Box(4, 11.4, 0, 6.6, 1.4, 1.8), Rod(4, 5.4, 0, 2.4, 10.7, "snow"));
            Add("flat-tire", Box(0, 1.8, 0, 19, 3.6, 8, "charcoal"), Disc(0, 9, 0, 18, 7.4, "charcoal"), Disc(0, 9.4, -0.6, 11.6, 7.4, "metal"), Disc(0, 9.4, -0.9, 9, 7.4), Disc(0, 9.4, -1.4, 3.4, 7.4, "snow"), Row(5, k => Ball(3.2 * Math.Cos(k * Math.PI * 0.4), 9.4 + 3.2 * Math.Sin(k * Math.PI * 0.4), -4.9, 1.4, "graphite")),
                Box(8, 1.4, -4.6, 5, 0.8, 0.8, "metal", 0, 24), Box(10.2, 2.4, -4.6, 0.9, 2.4, 2, "metal", 0, 24));
            Add("torn-bag", Box(0, 10, 0, 13, 13, 8, "woodLight"), Row(4, k => Pyr(-4.9 + 3.25 * k, 17.6, 0, 3.25, 3, 8, "woodLight")), Box(0, 11, -4.1, 13.1, 3, 0.4), Both(Box(3.4, 20.4, -2, 1, 6, 0.6, "woodDark", 0, 12)), Box(0, 23.2, -2, 6, 1, 0.6, "woodDark"), Box(-1, 3.4, 0, 10, 3, 7, "night"),
                Ball(-6.4, 2.6, -5, 5.2, "pumpkin"), Ball(0.4, 2.4, -7, 4.8, "paintRed"), Ball(6.8, 2.6, -4.4, 5.2, "pumpkin"), Ball(9.6, 2, 1, 4, "leafLight"), Box(-10, 1.4, 1, 3, 2.6, 9, "sand", 24), Ball(0.4, 4.9, -7, 1.4, "leaf"));
            Add("broken-umbrella", Ball(0, 0.5, 0, 20, "water", 0.9, 15), Cyl(0, 9, 0, 1.2, 18, "metal"), Row(8, k => { double a = k * Math.PI / 4, x = Math.Sin(a), z = Math.Cos(a); return Box(6.4 * x, 9.4, 6.4 * z, 7.6, 1, 9, k % 2 == 0 ? null : "snow", k * 45, 0, k == 3 ? 24 : -24); }),
                Row(8, k => { double a = (k + 0.5) * Math.PI / 4; return Ball(11 * Math.Sin(a), 11.4, 11 * Math.Cos(a), 1.4, "metal"); }), Cyl(0, 18.6, 0, 2.2, 3, "woodDark"), Box(1.6, 20.4, 0, 4.4, 1.6, 1.8, "woodDark"), Box(3.4, 19, 0, 1.4, 2.6, 1.8, "woodDark"), Box(9.4, 10, -9, 0.7, 8, 0.7, "metal", 0, -40));
            Add("candlestick", Cyl(0, 0.8, 0, 14, 1.6), Cyl(0, 2, 0, 11, 1, "gold"), Cyl(0, 3.6, 0, 6, 2.4), Cyl(0, 9.6, 0, 4.6, 11, "snow"), Ball(1.8, 11.4, -1.6, 1.8, "snow", 5), Ball(-2, 13, -1, 1.6, "snow", 4), Cyl(0, 15.6, 0, 0.7, 1.6, "charcoal"), Ball(0, 18, 0, 4, "coneOrange", 5), Cone(0, 21.2, 0, 3.4, 5, "coneOrange"), Ball(0, 17.6, -1, 2.4, "lampLight", 3.6), Box(8, 2.2, 0, 4, 1.2, 1.4));
            Add("leaky-tap", Box(0, 1, 5, 14, 2, 8, "stone"), Cyl(0, 10, 6, 3.6, 18, "metal"), Box(0, 18.4, 2, 3.4, 3.4, 11, "metal"), Cyl(0, 16.2, -3, 3.2, 3.6, "metal"), Cyl(0, 21, 5, 1.6, 3, "graphite"), Cyl(0, 22.8, 5, 9, 1.8), Cyl(0, 23.9, 5, 5.4, 0.5, "snow"), Ball(0, 24, 5, 3), Ball(0, 12, -3, 2.2, "water", 3.2), Cyl(0, 3.2, -3, 11, 6), Cyl(0, 6.3, -3, 11.6, 0.8, "snow"), Cyl(0, 6.6, -3, 9.6, 0.5, "water"), Ball(6.4, 0.4, -7, 7, "water", 0.7, 5));
            Add("jammed-printer", Box(0, 6, 0, 23, 11, 15), Box(0, 12, 1.6, 21, 1.4, 12, "graphite"), Box(0, 18, 6, 15, 12, 0.8, "snow", 0, 0, 12), Row(3, k => Box(0, 15.4 + 2.4 * k, 4.9 - 0.4 * k, 10, 0.7, 0.4, "ice")), Box(0, 5, -7.5, 17, 4, 0.5, "night"), Box(-2.6, 4.6, -9, 8, 3, 4.4, "snow", 18, 14), Box(3.2, 4, -9.6, 7, 2.6, 5, "paper", -22, -12), Pyr(0, 6, -9.4, 5, 3.6, 4, "snow", 30),
                Box(7.4, 10, -7.6, 4, 1.6, 0.5, "paintRed"), Box(-8.4, 10, -7.6, 1.6, 1.6, 0.5, "lime"), Both(Box(9, 0.4, -5, 3, 0.8, 3, "charcoal")));
            Add("wet-floor-sign", Box(0, 10, -3, 12, 19, 1.4, null, 0, 0, 14), Box(0, 10, 3, 12, 19, 1.4, null, 0, 0, -14), Box(0, 19.6, 0, 6, 1.4, 1.8, "charcoal"), Pyr(0, 13, -4.2, 8, 7, 0.8, "charcoal", 0, 0, 14), Pyr(0, 12.8, -4.8, 5, 4.4, 0.8, "gold", 0, 0, 14), Box(0, 6, -5.2, 7, 1.2, 0.6, "charcoal", 0, 0, 14), Box(0, 3.6, -5.8, 7, 1.2, 0.6, "charcoal", 0, 0, 14), Ball(-3, 0.4, -9, 12, "water", 0.7, 5));
        }

        static void Celebrations()
        {
            Add("coffee-tray", Cyl(0, 1, 0, 24, 1.6, "gold"), Cyl(0, 2, 0, 21, 0.6, "metal"), Cyl(-3.6, 2.8, -1, 12, 0.9, "snow"), Cyl(-3.6, 6.6, -1, 8.4, 7), Cyl(-3.6, 10.2, -1, 9, 0.8, "gold"), Cyl(-3.6, 10.5, -1, 7.4, 0.5, "cocoa"), Box(-9, 6.8, -1, 2.4, 4, 1.2, "gold"),
                Cyl(6.6, 5.6, 1, 5, 6.6, "ice"), Cyl(6.6, 9.8, 1, 5.2, 2, "graphite"), Row(3, k => Ball(5.6 + k, 10.9, 0.4 + 0.6 * (k % 2), 0.6, "charcoal")), Row(4, k => Ball(2 + 1.5 * k, 2.6, -7 + 0.8 * k, 1, "snow")), Box(3.6, 3.2, -4.6, 3, 1.8, 3, "petalPink", 20));
            Add("henna-tray", Cyl(0, 1, 0, 25, 1.6, "metal"), Cyl(0, 2, 0, 22, 0.6), Cyl(0, 4, 0, 10, 4, "gold"), Dome(0, 5.6, 0, 9, 5, "soil"), Cyl(0, 10.4, 0, 3, 0.6, "gold"), Around(6, 8.4, (x, z, a) => Cyl(x, 5.4, z, 1.8, 6.4, "snow")), Around(6, 8.4, (x, z, a) => Ball(x, 10, z, 1.8, "coneOrange", 3)), Around(6, 8.4, (x, z, a) => Ball(x, 9.7, z, 1.1, "lampLight", 2)),
                Around(12, 11.6, (x, z, a) => Ball(x, 2.4, z, 1.8, "paintRed")));
            Add("pide-basket", Cyl(0, 3, 0, 22, 5, "woodLight"), Cyl(0, 5.8, 0, 23.4, 1.4, "woodDark"), Cyl(0, 6.6, 0, 20, 1, "snow"), Cyl(0, 8, 0, 18, 2.4, "gold"), Cyl(0, 9.2, 0, 14.4, 0.8, "pumpkin"), Row(3, k => Box(-4 + 4 * k, 9.7, 0, 0.8, 0.5, 13, "bark")), Row(3, k => Box(0, 9.7, -4 + 4 * k, 13, 0.5, 0.8, "bark")), Around(8, 8, (x, z, a) => Ball(x, 9.5, z, 0.9, "wallCream")), Box(0, 3, -10.4, 9, 5, 2, null), Box(0, 3, -11.5, 9.1, 1, 0.3, "gold"));
            Add("sugar-almonds", Cyl(0, 0.8, 0, 11, 1.4, "gold"), Ball(0, 6.6, 0, 13, "petalWhite", 11.6), Ball(0, 6.4, -1.2, 11.8, null, 9.4), Cyl(0, 12.4, 0, 4.4, 2, "gold"), Cone(0, 16.4, 0, 9, 7, "petalWhite", 180), Both(Box(3.8, 12.6, -2, 4.6, 3, 1.4, null, 0, 24)), Both(Box(2, 9.6, -5.6, 1.4, 4, 0.8, null, 0, 16)), Row(3, k => Ball(-3 + 3 * k, 5.4 + (k % 2) * 2, -6.2, 2.4, "petalWhite", 1.8)));
            Add("bridal-car", Box(0, 6.4, 0, 25, 6, 12, "snow"), Box(-1.6, 11, 0, 13.6, 4.4, 9.6, "night"), Box(-1.6, 13.5, 0, 11.4, 1, 8.4, "snow"), Box(-1.6, 11, 0, 1.2, 4.6, 9.9, "snow"), Both(Disc(7.6, 3.6, -5, 7, 2.6, "charcoal")), Both(Disc(7.6, 3.6, -5.4, 3.4, 2.6, "metal")), Both(Disc(7.6, 3.6, 5, 7, 2.6, "charcoal")), Box(0, 7.4, -6.2, 25.2, 1.2, 0.4), Both(Pyr(3, 8, -6.6, 4, 5, 1, null, 0, 90)), Ball(0, 8, -6.8, 2.2, "gold"),
                Row(4, k => Ball(-6 + 3 * k, 14.8, 0, 3, k % 2 == 0 ? "petalPink" : "petalYellow")), Box(12.6, 7, -3.4, 0.5, 1.8, 2.4, "lampLight"), Box(0, 4, 0, 26, 1, 12.4, "metal"));
            Add("wish-tree", Cyl(0, 6, 0, 4.4, 12, "bark"), Box(-3.6, 12, 0, 1.8, 8, 1.8, "bark", 0, 40), Box(3.6, 12, 0, 1.8, 8, 1.8, "bark", 0, -40), Ball(-6.4, 18, 0, 13, "leafDark", 11), Ball(6.4, 18, 0, 13, "leafDark", 11), Ball(0, 22, 0, 14, "leaf", 12), Row(7, k => Box(-10.5 + 3.5 * k, 13.4 + 2.6 * (k % 3), -6.2, 1.4, 6, 0.6, k % 3 == 0 ? null : k % 3 == 1 ? "snow" : "petalYellow")), Row(4, k => Box(-6 + 4 * k, 21.6 + (k % 2), -6.4, 1.3, 4.6, 0.6, k % 2 == 0 ? "paintRed" : "petalPink")), Row(3, k => Ball(-5 + 5 * k, 0.8, -4, 3, "stone", 1.8)));
            Add("festive-torch", Cyl(0, 0.8, 0, 8, 1.6, "stone"), Cyl(0, 7.6, 0, 2.4, 13, "metal"), Cyl(0, 7, 0, 3, 1.6), Cone(0, 15.6, 0, 7.4, 5, "gold", 180), Cyl(0, 18.2, 0, 7.8, 0.9, "bark"), Ball(0, 20.4, 0, 5.4, "paintRed", 5), Cone(0, 24.2, 0, 4.6, 6.4, "paintRed"), Ball(0, 20.2, -1.6, 3.6, "coneOrange", 4.6), Ball(0, 19.8, -2.8, 2, "lampLight", 3));
        }

        static void Barbershop()
        {
            Add("barber-pole", Cyl(0, 1, 0, 9, 2, "metal"), Cyl(0, 3.2, 0, 7.4, 2.6, "gold"), Cyl(0, 12.6, 0, 6, 17, "snow"), Row(4, k => Cyl(0, 6.4 + 4.2 * k, 0, 6.3, 1.3, "paintRed", 24)), Row(4, k => Cyl(0, 8.5 + 4.2 * k, 0, 6.3, 1.3, "paintBlue", 24)), Cyl(0, 22.2, 0, 7.4, 2.4, "gold"), Ball(0, 25, 0, 5.6), Ball(-1.2, 26, -1.8, 1.4, "snow"));
            Add("barber-seat", Cyl(0, 0.8, 0, 17, 1.6, "metal"), Cyl(0, 4, 0, 4, 6, "metal"), Box(0, 8, 0, 14, 3.4, 13), Box(0, 15.6, 5.4, 13, 12.4, 3, null, 0, 0, -8), Box(0, 15.6, 3.6, 9, 8.6, 1, "wallCream", 0, 0, -8), Box(0, 24.2, 7, 7.6, 4.4, 2.8), Cyl(0, 22, 6.6, 1.6, 2.6, "metal"), Both(Box(8, 12.4, 0.4, 2.2, 1.8, 11, "snow")), Both(Box(8, 9.4, 1.6, 1.4, 5, 1.6, "metal")),
                Box(0, 3, -9.4, 10, 1, 4.4, "metal", 0, 0, 14), Both(Box(3.6, 5, -7.6, 1, 4.6, 1, "metal", 0, 0, 24)), Row(3, k => Box(0, 12.6 + 3 * k, 2.6 + 0.4 * k, 9.2, 0.5, 0.5, null, 0, 0, -8)));
            Add("shaving-set", Cyl(-4, 3.6, 0, 13, 6.4), Cyl(-4, 0.6, 0, 9, 1.2), Cyl(-4, 5, 0, 13.2, 1, "snow"), Cyl(-4, 7, 0, 13.6, 0.8, "gold"), Ball(-6, 8, -1, 7, "snow", 5), Ball(-1.8, 8, -0.6, 7, "snow", 5.4), Ball(-4, 9.6, 1, 6.4, "snow", 5.6), Ball(-3.6, 12.4, 0.6, 3.4, "snow"), Cyl(8.4, 3.2, -1, 4.4, 6.2, "paintRed"), Cyl(8.4, 6.8, -1, 5, 1.2, "gold"), Cone(8.4, 10, -1, 7, 6.4, "sand", 180), Dome(8.4, 12.4, -1, 6.8, 2.6, "wallCream"));
            Add("comb-jar", Cyl(0, 0.7, 0, 10, 1.4, "metal"), Cyl(0, 6, 0, 8.6, 9.4, "water"), Cyl(0, 12, 0, 8.8, 2.8, "ice"), Cyl(0, 13.8, 0, 9.4, 1, "metal"), Box(-1.8, 16.4, 0.6, 2.4, 7, 0.9, null, 0, 14), Box(1.8, 17, -0.4, 2.4, 8, 0.9, "charcoal", 0, -10), Row(3, k => Box(-3.9 - 0.25 * k, 15.4 + 1.6 * k, 0.6, 1.8, 0.6, 0.8, null, 0, 14)), Box(0, 6.6, -4.3, 4.4, 3.4, 0.4, "snow"), Box(0, 6.6, -4.6, 2.4, 0.9, 0.3, "paintRed"));
            Add("towel-stack", Box(0, 0.7, 0, 23, 1.4, 17, "woodLight"), Row(2, k => Rod(0, 5, -3.9 + 7.8 * k, 19, 7.4, k == 0 ? "snow" : null)), Rod(0, 11.4, 0, 19, 7.4), Both(Rod(5.4, 5, -3.9, 1.6, 7.7)), Both(Rod(5.4, 11.4, 0, 1.6, 7.7, "snow")), Both(Rod(9.4, 5, -3.9, 0.6, 5, "ice")), Both(Rod(9.4, 11.4, 0, 0.6, 5, "snow")), Box(0, 14.8, -1.6, 7, 0.6, 3, "leaf", 20), Ball(0, 15.6, -1.4, 2.6, "petalWhite", 1.6));
            Add("salon-dryer", Cyl(4, 0.8, 4, 14, 1.6, "metal"), Cyl(6, 13, 6, 2, 24, "metal"), Box(3, 24.4, 4, 7.4, 1.8, 3, "metal", 24), Dome(-1, 16.4, 0, 17, 9), Cyl(-1, 15.6, 0, 17.4, 1.8, "snow"), Cyl(-1, 14.6, 0, 14, 0.8, "graphite"), Ball(-4, 21, -5.4, 3, "snow", 1.6), Cyl(-1, 25.4, 0, 5, 1.4, "gold"));
            Add("water-spray", Cyl(0, 5, 0, 8, 10), Dome(0, 10, 0, 8, 3.6), Cyl(0, 13.8, 0, 3, 2, "snow"), Box(0, 16, -1.4, 3, 3, 7, "charcoal"), Box(0, 13.6, -3.4, 1.2, 3.4, 1.2, "charcoal", 0, 0, 20), Cyl(0, 16, -5.4, 1.6, 1.6, "gold", 0, 90), Box(0, 5, -4, 4.4, 4.6, 0.5, "snow"), Ball(0, 5, -4.4, 2.2, "water", 2.8));
        }

        static void Grocery()
        {
            Add("can-pyramid", Row(3, k => Cyl(-7.4 + 7.4 * k, 4, 0, 7, 8)), Row(3, k => Cyl(-7.4 + 7.4 * k, 4, 0, 7.2, 3.4, "snow")), Row(3, k => Cyl(-7.4 + 7.4 * k, 8.1, 0, 7, 0.5, "metal")), Row(2, k => Cyl(-3.7 + 7.4 * k, 12.4, 0, 7, 8)), Row(2, k => Cyl(-3.7 + 7.4 * k, 12.4, 0, 7.2, 3.4, "snow")), Row(2, k => Cyl(-3.7 + 7.4 * k, 16.5, 0, 7, 0.5, "metal")),
                Row(3, k => Ball(-7.4 + 7.4 * k, 4, -3.5, 2.4, "paintGreen", 2.4, 0.8)), Row(2, k => Ball(-3.7 + 7.4 * k, 12.4, -3.5, 2.4, "paintGreen", 2.4, 0.8)));
            Add("flour-bag", Box(0, 7, 0, 12, 14, 8, "wallCream"), Box(0, 15, 0, 11, 2.4, 6, "snow"), Box(0, 16.6, 0, 11.4, 1.4, 3, "snow"), Box(0, 3, 0, 12.3, 2.4, 8.3), Box(0, 12.6, 0, 12.3, 1, 8.3), Ball(0, 8, -4, 6.4, "gold", 6.4, 0.8), Box(0, 8, -4.6, 0.8, 5.4, 0.4, "bark"), Row(3, k => Box(0, 6.8 + 1.6 * k, -4.7, 3.2, 0.7, 0.4, "bark")));
            Add("oil-bottle", Cyl(0, 6, 0, 8, 12, "petalYellow"), Cone(0, 13.8, 0, 8, 4.4, "petalYellow"), Cyl(0, 15, 0, 3.4, 3, "petalYellow"), Cyl(0, 17.4, 0, 4, 2.4), Cyl(0, 6, 0, 8.3, 6, "snow"), Ball(0, 6, -4.1, 4.4, "coneOrange", 4.4, 0.8), Ball(0, 6, -4.5, 2, "bark", 2, 0.6));
            Add("shopping-basket", Box(0, 1, 0, 20, 1.6, 12), Box(0, 5, -6, 21, 7, 1), Box(0, 5, 6, 21, 7, 1), Both(Box(10.4, 5, 0, 1, 7, 12)), Box(0, 8.8, 0, 22.4, 1.2, 14, "charcoal"), Box(0, 9, 0, 19.6, 1.2, 11.4, "wallCream"), Both(Box(10, 13, 0, 1, 8, 1, "metal")), Box(0, 17, 0, 21, 1.2, 1.2, "metal"), Ball(-6, 10.6, -1, 6, "paintRed"), Ball(-0.6, 10.4, 2, 5.4, "leafLight"), Box(5, 12, 0, 4.4, 8, 4, "paintBlue", 12), Box(5, 16.6, 0, 4, 1.4, 2, "snow", 12), Rod(-1.4, 11.4, -3, 9, 2.6, "sand"),
                Row(4, k => Box(-7.5 + 5 * k, 4.8, -6.6, 2.4, 3.4, 0.3, "charcoal")));
            Add("shopping-cart", Both(Ball(6.6, 1.4, -6, 2.8, "charcoal")), Both(Ball(6.6, 1.4, 6, 2.8, "charcoal")), Both(Box(6.6, 3.4, 0, 1, 1, 14, "metal")), Both(Box(6.6, 6.4, 5.4, 1, 6, 1, "metal")), Box(0, 9, 0, 15, 1, 15, "metal"), Box(0, 13, -7.6, 15, 8, 0.8, "metal"), Both(Box(7.4, 13, 0, 0.8, 8, 15, "metal")), Box(0, 14, 7.6, 15, 10, 0.8, "metal"), Box(0, 20, 9, 17, 1.8, 1.8), Row(4, k => Box(-5.4 + 3.6 * k, 13, -8.1, 0.7, 7, 0.4, "graphite")),
                Box(-3.4, 14.6, 1, 6, 10, 6, "petalYellow", 8), Box(3.6, 13, -2, 5, 7, 6, "paintRed"), Ball(-3, 15, -4, 5.4, "leafLight"), Cyl(3.6, 15, 4, 4.4, 10, "snow"));
            Add("grocery-shelf", Both(Box(11.4, 12, 2, 1.4, 24, 8, "woodDark")), Box(0, 12, 5.6, 22, 24, 1, "wallCream"), Row(3, k => Box(0, 1 + 8 * k, 1.4, 22, 1.4, 9, "woodLight")), Box(0, 24.4, 2, 24.4, 1.4, 9), Row(4, k => Cyl(-8.1 + 5.4 * k, 4.6, 0.4, 4.4, 6, k % 2 == 0 ? "paintRed" : "teal")), Row(4, k => Box(-8.1 + 5.4 * k, 12.8, 0.4, 4.2, 6.4, 4, k % 2 == 0 ? "petalYellow" : "paintBlue")), Row(3, k => Box(-7 + 7 * k, 20.4, 0.4, 5.4, 5.6, 4, k == 1 ? "paintGreen" : "coral")), Row(3, k => Box(-6 + 6 * k, 1 + 8 * (k % 3), -3.3, 3, 1.6, 0.3, "gold")));
            Add("refill-jug", Cyl(0, 8, 0, 13, 15, "water"), Cone(0, 17.4, 0, 13, 5, "water"), Cyl(0, 19, 0, 4.4, 3, "water"), Cyl(0, 21, 0, 5, 1.8), Row(3, k => Cyl(0, 3.4 + 4.6 * k, 0, 13.4, 0.9, "paintBlue")), Box(0, 8, -6.5, 6.4, 3.4, 0.5, "snow"), Ball(0, 8, -6.9, 2.2, "water", 2.8, 0.6), Box(0, 22.4, -1.4, 1.6, 1.8, 6, "snow"), Box(0, 21, -4.4, 1.2, 2.6, 1.2, "snow"));
        }

        static void Hobbies()
        {
            Add("yarn-ball", Ball(0, 7, 0, 14), Row(3, k => Cyl(0, 7 + 2.6 * (k - 1), 0, k == 1 ? 14.4 : 13.3, 0.8, "snow", 24)), Row(3, k => Cyl(2.4 * (k - 1), 7, 0, k == 1 ? 14.3 : 13.2, 0.7, "wallCream", -62)),
                Box(-3.6, 14, 1, 1.3, 17, 1.3, "woodLight", 0, 26), Box(3.6, 14, 1, 1.3, 17, 1.3, "woodLight", 0, -26), Ball(-7.3, 21.6, 1, 3, "gold"), Ball(7.3, 21.6, 1, 3, "gold"), Cyl(6.4, 0.5, -7, 5.4, 0.9), Cyl(6.4, 0.8, -7, 2.6, 0.7, "snow"));
            Add("button-jar", Cyl(0, 6.5, 0, 11, 12.6, "ice"), Cyl(0, 14, 0, 10, 3), Cyl(0, 15.6, 0, 10.6, 0.8, "snow"), Ball(-2.8, 3.6, -4.2, 3.4, "paintRed", 3.4, 1.6), Ball(1.4, 3.2, -4.8, 3.4, "petalYellow", 3.4, 1.6), Ball(3.6, 6.4, -3.8, 3.4, "paintGreen", 3.4, 1.6),
                Ball(-0.8, 6.9, -4.8, 3.4, "paintLilac", 3.4, 1.6), Ball(-3.6, 9.6, -3.6, 3.2, "coneOrange", 3.2, 1.6), Ball(1.6, 10.2, -4.6, 3.2, "paintBlue", 3.2, 1.6), Cyl(6, 0.6, -6, 4.2, 1.1, "coral"), Cyl(6, 1.1, -6, 1.6, 0.4, "snow"), Cyl(-6.2, 0.6, -5.6, 4, 1.1, "teal"), Cyl(-6.2, 1.1, -5.6, 1.4, 0.4, "snow"));
            Add("paper-crane", Pyr(0, 4, 0, 13, 8, 8), Pyr(-6.5, 8, 0, 3.4, 15, 3.4, null, 0, 35), Pyr(-12, 13.2, 0, 2.2, 5, 2.4, "gold", 0, 112), Pyr(7, 8, 0, 3.6, 15, 3, null, 0, -42),
                Pyr(0, 12, 4, 10, 16, 1.4, null, 0, 0, 28), Pyr(0, 10, -5, 10, 16, 1.4, null, 0, 0, -58), Pyr(0, 9.8, -4.4, 5, 12, 1.8, "snow", 0, 0, -58));
            // The hoop leans back 40 degrees, so its flower is seen from above.
            Add("hoop-stand", Box(0, 1, 2, 17, 2, 11, "woodDark"), Both(Box(6.4, 7, 4, 1.8, 12, 1.8, "woodDark")), Cyl(0, 13, 0, 22, 1.8, "woodLight", 0, -50), Cyl(0, 13.4, -0.4, 18.6, 1.8, "snow", 0, -50), Box(0, 21.6, 7.4, 3, 2, 2, "metal"),
                Ball(0, 15.6, 0.2, 4, "petalYellow", 3, 3), Ring(5, 0, 1.6, 4, (px, py, deg) => Ball(px, 14.2 + 0.766 * py, -1 + 0.643 * py, 4.2, null, 2.4, 2.8)), Box(0, 10.6, -3.6, 1, 6.4, 0.8, "leaf", 0, 0, 40), Ball(-2.8, 10.6, -4, 4, "leaf", 1.6, 2), Ball(2.8, 9.8, -4.6, 4, "leaf", 1.6, 2));
            Add("display-plane", Cyl(0, 0.8, 2, 11, 1.6, "woodDark"), Cyl(0, 5.4, 2, 1.6, 9, "metal"), Cyl(0, 12, 0, 5.6, 19, null, 0, 90), Dome(0, 14.4, -1, 4, 2.8, "ice"), Box(0, 10.4, -3, 27, 1, 5.4, "snow"), Box(0, 17.8, -3, 27, 1, 5.4), Both(Box(8, 14, -3, 0.8, 7, 0.8, "woodLight")), Both(Box(3, 15.6, -3, 0.8, 4, 0.8, "woodLight")),
                Box(0, 13, 8.4, 10, 0.8, 3.6), Box(0, 15.6, 8.6, 0.8, 5.4, 3.6, "snow"), Cyl(0, 12, -9.8, 6, 1.8, "metal", 0, 90), Ball(0, 12, -11.2, 2, "gold"), Box(0, 12, -11, 1.4, 11, 0.6, "woodDark", 0, 24), Both(Ball(3.4, 7.8, -4, 3, "charcoal", 3, 1.6)));
            Add("nest-box", Box(0, 6, 1, 2.4, 12, 2.4, "woodDark"), Box(0, 0.8, 1, 9, 1.6, 9, "woodDark"), Box(0, 17, 1, 11, 11, 9, "wallCream"), Box(-3.6, 24.4, 1, 10.4, 1.4, 12, null, 0, 38), Box(3.6, 24.4, 1, 10.4, 1.4, 12, null, 0, -38), Box(0, 22.6, 1, 7, 3.4, 8.6, "wallCream"),
                Cyl(0, 18.6, -3.6, 5, 0.6, "charcoal", 0, 90), Box(0, 14, -4.8, 1.2, 1.2, 4, "woodLight"), Ball(0, 16.4, -6, 4, "petalYellow"), Ball(0, 19, -6.4, 3, "petalYellow"), Cone(0, 19, -8.4, 1.2, 2, "coneOrange", 0, -90), Both(Ball(0.8, 19.6, -7.6, 0.7, "charcoal")));
            Add("hand-loom", Both(Box(9.4, 13, 0, 1.8, 26, 2.6, "woodDark")), Both(Box(9.4, 0.9, 0, 2.6, 1.8, 12, "woodDark")), Cyl(0, 24, 0, 2.4, 21, "woodLight", 90), Cyl(0, 4, 0, 2.4, 21, "woodLight", 90), Row(8, k => Box(-7 + 2 * k, 14, -0.2, 0.6, 19, 0.6, "snow")), Box(0, 8, -0.4, 15.4, 6.4, 1.2),
                Box(0, 8, -0.7, 15.6, 1.4, 1.2, "petalYellow"), Box(0, 5.4, -0.7, 15.6, 1, 1.2, "snow"), Box(0, 10.6, -0.7, 15.6, 1, 1.2, "snow"), Box(0, 14.4, -1.2, 18, 1.2, 1.6, "woodLight"), Ball(5, 16.4, -1.6, 4, "coral", 2.4, 2));
        }
    }
}
