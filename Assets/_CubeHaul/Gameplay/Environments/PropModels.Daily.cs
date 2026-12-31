using System;
using System.Linq;

namespace CubeHaul.Gameplay.Environments
{
    /// <summary>
    /// The decoration of the everyday shelf themes: Neighborhood Shops, Bazaar, Social Media, Indoor Signs, Laundry Symbols,
    /// Chores, Weekend, Seasonal Chores, Cafe, Delivery, Gym and Symbols (docs/ENVIRONMENTS.md §1.4 and §9).
    /// </summary>
    public static partial class PropModels
    {
        /// <summary>n colors in turn.</summary>
        static string Of(int k, params string[] colors) => colors[k % colors.Length];

        /// <summary>A round basket or bucket, wider at its rim: rings, each a little larger than the one under it.</summary>
        static PropPart[] Tub(double x, double z, double w, double h, string color, string rim, double y = 0) =>
            Cyl(x, y + h * 0.25, z, w * 0.84, h * 0.5, color).Concat(Cyl(x, y + h * 0.7, z, w * 0.94, h * 0.5, color)).Concat(Cyl(x, y + h, z, w, h * 0.12, rim)).ToArray();

        /// <summary>The same parts, moved.</summary>
        static PropPart[] Move(PropPart[] parts, double dx, double dz = 0) =>
            parts.Select(p => new PropPart(p.Shape, p.X + dx, p.Y, p.Z + dz, p.W, p.H, p.D, p.Color, p.Pitch, p.Yaw, p.Roll)).ToArray();

        /// <summary>A carrying handle over a tub: three bars.</summary>
        static PropPart[] Handle(double y, double w, double h, double thick, string color) =>
            Both(Box(w / 2, y + h / 2, 0, thick, h, thick, color, 0, 8)).Concat(Box(0, y + h, 0, w, thick, thick, color)).ToArray();

        // ---- Neighborhood Shops ----

        static void Shops()
        {
            Add("corner-shop", Box(0, 1, 0, 30, 2, 20, "concrete"), Box(0, 11, 2, 27, 20, 14, "wallCream"), Box(0, 23.6, 2, 28.6, 5.6, 15), Box(0, 23.6, -5.8, 18, 2.4, 0.6, "snow"), Box(0, 27, 2.6, 30, 1.4, 15, "paper"), Box(0, 27.9, 2.6, 26, 0.8, 11.4, "sand"), Box(7, 29.4, 5, 6, 3.6, 5, "metal"), Ball(-6, 29, 4, 6, "leaf", 4),
                Box(-4.6, 8.4, -5.2, 15, 10, 0.8, "glass"), Box(-4.6, 3, -5.8, 16.4, 1.6, 2, "woodDark"), Row(4, k => Box(-10 + 3.6 * k, 6, -5.8, 2.6, 4 + k % 2, 0.8, Of(k, "coral", "gold", "teal", "paintLilac"))),
                Box(8.8, 7.6, -5.2, 6.4, 12.4, 0.8, "woodDark"), Box(8.8, 9.4, -5.7, 4.2, 6, 0.4, "glass"), Row(7, k => Box(-12.6 + 4.2 * k, 17.4, -8.6, 4.2, 1, 9, k % 2 == 0 ? null : "snow", 0, 0, -24)));
            Add("flower-bucket", Tub(0, 0, 13, 10, "metal", "snow"), Box(0, 5.4, -6, 6, 4, 0.8, "paper"), Ball(0, 12, 0, 14, "leaf", 7),
                Around(5, 4.8, (x, z, a) => Ball(x, 16 + (a > 180 ? -1 : 1), z, 6, a % 144 == 0 ? null : "petalWhite", 5)), Ball(0, 19, 0, 6.6, null, 5.6), Around(5, 4.8, (x, z, a) => Ball(x * 1.08, 18.4 + (a > 180 ? -1 : 1), z * 1.08, 2.2, "gold")), Ball(0, 21.6, 0, 2.4, "gold"));
            Add("gumball-machine", Cyl(0, 1, 0, 13, 2, "charcoal"), Cyl(0, 6, 0, 5, 8, "metal"), Cone(0, 12, 0, 13, 7), Cyl(0, 13.6, 0, 11, 4), Box(0, 13, -5.6, 4, 3.6, 1.4, "metal"), Disc(0, 13.4, -6.6, 2.4, 0.8, "charcoal"),
                Ball(0, 21, 0, 14.4, "glass"), Row(9, k => Ball(4.2 * (k % 3 - 1), 17.2 + 3.6 * (k / 3) - 0.3 * (k % 3 == 1 ? 1 : 0), -5.6 + (k % 3 == 1 ? 0 : 0.9) - (k / 3 == 1 ? 1.2 : 0), 3.9, Of(k, "paintRed", "paintYellow", "paintBlue", "paintGreen", "coneOrange"))), Cyl(0, 27.8, 0, 8, 2.4), Ball(0, 29.6, 0, 3));
            Add("sidewalk-board", Both(Box(7.4, 11, -2.6, 1.6, 23, 1.6, "woodLight", 0, 0, 14)), Both(Box(7.4, 11, 3.4, 1.6, 23, 1.6, "woodLight", 0, 0, -14)), Box(0, 12.6, -2.4, 14, 17, 1, "chalk", 0, 0, 14), Box(0, 21.6, -0.2, 16.4, 1.8, 2, "woodLight", 0, 0, 14), Box(0, 4, -4.6, 16.4, 1.8, 2, "woodLight", 0, 0, 14),
                Box(0, 18.4, -1.7, 9, 1.8, 0.5, null, 0, 0, 14), Row(3, k => Box(-1.2, 15 - 3 * k, -2.5 - 0.75 * k, 8.4 - 1.4 * k, 1, 0.5, "snow", 0, 0, 14)), Row(3, k => Box(5.2, 15 - 3 * k, -2.5 - 0.75 * k, 1.8, 1, 0.5, "gold", 0, 0, 14)));
            Add("shoeshine-box", Box(0, 1, 0, 24, 2, 13, "woodDark"), Box(0, 6, 0, 22, 9, 11), Row(4, k => Disc(-7.5 + 5 * k, 6.2, -5.7, 3.4, 0.8, "gold")), Box(0, 10.8, 0, 24, 1.4, 13, "woodDark"), Box(0, 13, 2, 5, 3.6, 5, "woodDark"), Box(0, 16.2, 1, 5, 2, 10, "brick", 0, 0, 10),
                Both(Cyl(8.4, 14, 1.6, 3.8, 5.4, "charcoal")), Both(Cyl(8.4, 17.4, 1.6, 2.2, 1.8, "gold")), Cyl(-8.4, 12.8, -3.6, 3.8, 2.4, "paintRed"), Cyl(8.4, 12.8, -3.6, 3.8, 2.4, "cocoa"));
            Add("bicycle", Both(Disc(9.4, 6.6, 0, 13.2, 1.4, "charcoal")), Both(Disc(9.4, 6.6, 0, 10.6, 1.8, "paper")), Both(Row(3, k => Box(9.4, 6.6, 0, 10.6, 0.6, 2.2, "metal", 0, 60 * k))), Disc(-1.4, 6.6, 0, 4, 2.4, "gold"),
                Box(-5.4, 6.6, 0, 8.6, 1.3, 1.3), Box(-5.8, 11.2, 0, 1.3, 11.4, 1.3, null, 0, -37), Box(-3, 11, 0, 1.3, 10, 1.3, null, 0, 14), Box(2.6, 10.6, 0, 1.3, 11.6, 1.3, null, 0, -42), Box(1.4, 14.6, 0, 11.4, 1.3, 1.3), Box(8, 12.2, 0, 1.3, 12.6, 1.3, null, 0, 14),
                Box(-4.4, 17.2, 0, 6.4, 1.6, 3.4, "charcoal"), Box(6.4, 19, 0, 1.4, 1.4, 11, "charcoal"), Box(10.4, 15.6, 0, 6, 4.6, 7, "woodLight"), Ball(10.4, 18.6, 0, 5.4, "petalPink", 3.6, 6));
        }

        // ---- Bazaar ----

        static void Bazaar()
        {
            Add("spice-sacks", Row(3, k => Ball(-9.4 + 9.4 * k, 4.6, k == 1 ? -3 : 2, 10.6, "sand", 11)), Row(3, k => Cyl(-9.4 + 9.4 * k, 9, k == 1 ? -3 : 2, 10, 2, "woodLight")),
                Row(3, k => Cone(-9.4 + 9.4 * k, 12.4, k == 1 ? -3 : 2, 8.8, 5.4, Of(k, "paintYellow", null, "leafDark"))), Box(0, 5, -8.4, 4, 4, 0.8, "paper"));
            Add("plastic-stool", Box(0, 15, 0, 14, 2, 14), Cyl(0, 16.1, 0, 4, 0.5, "charcoal"), Box(0, 13, 0, 13, 2.4, 13), Both(Box(6.4, 6.6, -6.2, 2.8, 14, 2.8, null, 0, 7, 7)), Both(Box(6.4, 6.6, 6.2, 2.8, 14, 2.8, null, 0, 7, -7)),
                Box(0, 6.6, -6.8, 12, 1.8, 1.4), Box(0, 6.6, 6.8, 12, 1.8, 1.4), Both(Box(7, 6.6, 0, 1.4, 1.8, 12)));
            Add("market-scale", Box(0, 1.4, 0, 18, 2.8, 11), Cyl(0, 11, 0, 2, 17, "gold"), Ball(0, 20.6, 0, 3.6, "gold"), Box(0, 18.6, 0, 24, 1.4, 1.6, "gold", 0, 6), Row(2, k => Both(Cyl(11.2, 14, k == 0 ? -2 : 2, 0.6, 7, "gold"))), Cyl(-11, 9.6, 0, 11, 1.6, "gold"), Cyl(11, 10.8, 0, 11, 1.6, "gold"),
                Ball(-13, 12.4, -1.4, 4.6, "paintRed"), Ball(-9, 12.4, -1.4, 4.6, "paintRed"), Ball(-11, 12.4, 2, 4.6, "leaf"), Cyl(9.6, 13.4, 0, 4, 4, "metal"), Cyl(9.6, 16, 0, 2, 1.6, "metal"), Cyl(13.4, 12.8, 0, 3, 3, "metal"), Disc(0, 8, -1.6, 5, 1.4, "snow"));
            Add("clay-pots", Ball(-5.4, 7, 1, 13, "brick", 13), Cyl(-5.4, 14.4, 1, 6, 3.4, "brick"), Cyl(-5.4, 16.6, 1, 8, 1.6, "brick"), Move(Both(Box(4.6, 13.4, 0, 1.4, 6, 1.6, "brick", 0, 24)), -5.4, 1),
                Cyl(-5.4, 7.6, 1, 13.4, 1.6), Row(3, k => Ball(-9 + 3.6 * k, 9.8, -4.7 - (k == 1 ? 0.6 : 0), 2, "snow")), Cyl(6.4, 1.4, 1, 6, 2.8, "pumpkin"), Ball(6.4, 5.4, 1, 11, "pumpkin", 7), Cyl(6.4, 8.4, 1, 11.6, 1.4, null), Cyl(6.4, 8.9, 1, 9, 0.8, "cocoa"),
                Cyl(3, 1.6, -7.6, 6, 3.2), Cyl(3, 3.4, -7.6, 7, 1, "snow"), Cyl(3, 3.8, -7.6, 5, 0.6, "cocoa"));
            Add("tea-tray", Cyl(0, 1, 0, 21, 1.4, "metal"), Cyl(0, 1.9, 0, 18.6, 0.8), Both(Box(4.4, 11, -2.6, 0.9, 20, 0.9, "metal", 0, 25, 14)), Box(0, 11, 4.6, 0.9, 20, 0.9, "metal", 0, 0, -26), Ball(0, 20.6, 0, 3.4, "metal"),
                Around(4, 5, (x, z, a) => Cyl(x, 2.8, z, 5.4, 0.7, "snow").Concat(Cyl(x, 5, z, 2.9, 4, "brick")).Concat(Cyl(x, 7.6, z, 3.7, 1.6, "brick")).Concat(Cyl(x, 8.6, z, 3.9, 0.6, "glass")).ToArray()));
            Add("market-trolley", Both(Disc(6.4, 3.4, -1.6, 6.8, 1.8, "charcoal")), Both(Disc(6.4, 3.4, -2.6, 3, 0.6, "metal")), Box(0, 2, 2, 14, 1.2, 8, "metal"), Box(0, 12, 1, 14, 18, 9.6), Row(3, k => Box(0, 6.6 + 5.4 * k, 1, 14.2, 1, 9.8, "snow")), Row(2, k => Box(-3 + 6 * k, 12, 1, 1, 18, 9.8, "snow")),
                Box(0, 21.8, 1, 15, 2, 10.6, "charcoal"), Both(Box(5, 21, 6.8, 1.2, 20, 1.2, "metal")), Box(0, 31, 6.8, 11.4, 1.8, 1.8, "charcoal"), Ball(-3, 24.6, 1, 6, "leaf", 6), Cyl(3.4, 26, 1, 2.6, 9, "sand", -14), Ball(1, 24, -1.6, 5, "coral"));
        }

        // ---- Social Media ----

        static void Social()
        {
            Add("heart-bubble", Box(0, 15, 0, 24, 13, 5), Box(0, 15, 0, 19, 17, 5), Both(Disc(9.4, 21, 0, 5, 5)), Both(Disc(9.4, 9, 0, 5, 5)), Pyr(-5, 4, 0, 7, 8, 5, null, 0, 180), HeartShape(0, 14.4, -2.8, 7.4, 1.4, "snow"));
            Add("bell-badge", Cyl(0, 0.8, 0, 12, 1.6, "woodDark"), Ball(0, 4, 0, 5, "cocoa"), Cyl(0, 6, 0, 18, 2.4, "gold"), Cone(0, 13, 0, 17, 18, "gold"), Cyl(0, 11, 0, 13, 9, "gold"), Dome(0, 18, 0, 13, 6, "gold"), Ball(0, 22.4, 0, 4, "gold"), Ball(7, 18.4, -4, 9), Box(7, 19.4, -8.4, 1.4, 4.4, 0.8, "snow", 0, 0, 20), Both(Box(12.4, 12, 0, 1.2, 6, 1.2, "paper", 0, 20)));
            Add("ring-light", Row(3, k => Box(k == 0 ? 0 : k == 1 ? -4.4 : 4.4, 3.4, k == 0 ? 4 : -1.6, 1.3, 8, 1.3, "charcoal", 0, k == 0 ? 0 : k == 1 ? -44 : 44, k == 0 ? -40 : 0)), Cyl(0, 9, 0, 1.6, 8, "charcoal"), Ring(14, 0, 22, 9.4, (x, y, a) => Box(x, y, 0, 3.4, 4.8, 2.6, null, 0, a)), Ring(14, 0, 22, 9.4, (x, y, a) => Box(x, y, -1.5, 1.8, 4.6, 0.6, "snow", 0, a)),
                Cyl(0, 13.6, 0, 1.4, 3, "charcoal"), Box(0, 22, 0.4, 8, 14, 1.4, "charcoal"), Box(0, 22, -0.5, 6.6, 12, 0.6, "sky"), HeartShape(0, 22, -1, 2.8, 0.6, "rose"));
            Add("photo-camera", Box(0, 8, 0, 25, 14, 8), Box(0, 13.6, 0, 25.4, 3, 8.4, "metal"), Box(0, 16.4, 0, 10, 4, 7, "metal"), Box(0, 16.6, -3.8, 5.4, 2.4, 0.8, "glass"), Cyl(-8.6, 16, 0, 5, 2, "charcoal"), Cyl(8.6, 16, 0, 4, 2.4, "coral"), Disc(0, 7.6, -5.4, 12.6, 4, "charcoal"), Disc(0, 7.6, -8, 10.4, 2.4, "metal"), Disc(0, 7.6, -9.4, 7.6, 1, "night"), Ball(-1.4, 9, -9.8, 2, "snow"), Box(9.4, 9.6, -4.2, 3, 2, 0.6, "gold"));
            Add("photo-prints", Row(3, k => Box(-6 + 6 * k, 10 + (k == 1 ? 1.6 : 0), 2 - 2 * k, 14, 17, 0.9, "snow", 0, 14 - 14 * k)), Row(3, k => Box(-6 + 6 * k, 11.4 + (k == 1 ? 1.6 : 0), 1.4 - 2 * k, 11.4, 11, 0.6, Of(k, "coral", "sky", null), 0, 14 - 14 * k)), Pyr(6, 9, -3.2, 9, 6, 0.6, "leaf", 0, -14), Ball(9.4, 14, -3, 3.4, "gold", 3.4, 1), Box(0, 0.9, 0, 26, 1.8, 7, "woodLight"));
            Add("play-tile", Box(0, 11, 0, 27, 16, 5), Box(0, 11, 0, 23, 20, 5), Both(Disc(11, 18.4, 0, 5, 5)), Both(Disc(11, 3.6, 0, 5, 5)), Pyr(0.8, 11, -2.9, 10, 8.6, 1.6, "snow", 0, -90), Box(0, 3.6, -2.8, 19, 1, 0.6, "snow"), Ball(-4, 3.6, -3, 2.4, "gold"));
            Add("podcast-mic", Cyl(0, 1, 0, 14, 2, "charcoal"), Cyl(0, 6, 0, 1.8, 9, "metal"), Both(Box(5.4, 14, 0, 1.4, 9, 2, "metal")), Box(0, 9.8, 0, 12, 1.4, 2, "metal"), Cyl(0, 14, 0, 7.6, 11), Cyl(0, 19.6, 0, 8.4, 1.4, "gold"), Cyl(0, 22, 0, 7.8, 4, "metal"), Dome(0, 26, 0, 7.8, 4, "metal"), Row(3, k => Box(0, 11.6 + 2.2 * k, -3.9, 4, 0.9, 0.6, "snow")));
            Add("trend-chart", Box(0, 0.9, 0, 28, 1.8, 9, "graphite"), Row(4, k => Box(-9.6 + 6.4 * k, 4 + 2 * k, 0, 4.6, 5 + 4 * k, 5, Of(k, "sky", "paintBlue", "sky", "paintBlue"))), Box(-1, 18.4, -0.4, 21, 1.9, 1.9, null, 0, 32), Pyr(9.4, 24.8, -0.4, 6.4, 6, 2.4, null, 0, -58));
        }

        // ---- Indoor Signs ----

        static void Signs()
        {
            Add("exit-sign", Both(Box(7, 0.8, 0, 2, 1.6, 9, "metal")), Both(Box(7, 7, 0, 1.6, 12, 1.6, "metal")), Box(0, 18, 0, 28, 15, 2.6), Box(8, 17.6, -1.6, 7.4, 11, 0.6, "snow"), Box(9, 17.6, -1.9, 5, 9.6, 0.4, "leafDark"), Disc(-1.6, 22.6, -1.7, 3.2, 0.8, "snow"), Box(-3, 18.8, -1.7, 2.6, 5.6, 0.7, "snow", 0, -18), Box(-0.4, 19.4, -1.7, 4.4, 1.3, 0.7, "snow", 0, 20), Box(-5.6, 19.4, -1.7, 3.6, 1.3, 0.7, "snow", 0, 34),
                Box(-2.6, 14.8, -1.7, 1.6, 4.8, 0.7, "snow", 0, 28), Box(-6.4, 14.8, -1.7, 1.6, 5.4, 0.7, "snow", 0, -46), Row(2, k => Box(-10.6, 17 + 3 * k, -1.7, 2.8, 0.9, 0.7, "snow")));
            Add("fire-extinguisher", Cyl(0, 0.8, 0, 11, 1.6, "charcoal"), Cyl(0, 9, 0, 9.4, 15), Dome(0, 18, 0, 9.4, 4), Cyl(0, 21, 0, 3, 3, "metal"), Box(2.2, 23, 0, 9, 1.3, 2, "charcoal", 0, 12), Box(1.6, 21, 0, 6, 1.3, 2, "charcoal"), Disc(-1.6, 21.6, -1.8, 2.6, 0.8, "gold"), Box(0, 10, -4.7, 5.6, 6.4, 0.8, "snow"), Box(0, 11.4, -5.1, 3.6, 1.2, 0.5), Box(0, 9, -5.1, 3.6, 0.8, 0.5, "charcoal"),
                Cyl(-4.6, 20.4, 0, 1.3, 5, "charcoal", 70), Cyl(-6.8, 14.6, 0, 1.3, 9, "charcoal", 4), Cone(-6.8, 8.4, 0, 3.6, 6, "charcoal"));
            Add("ticket-stand", Cyl(0, 0.8, 0, 12, 1.6, "graphite"), Cyl(0, 8, 0, 2, 14, "metal"), Disc(0, 20, 0, 15, 6), Disc(0, 20, -3.2, 10, 0.8, "snow"), Disc(0, 20, -3.7, 4.6, 0.6, "gold"), Box(0, 11.4, -2.6, 6, 7, 0.7, "paper", 0, 0, 16), Box(0, 11.6, -3.2, 3.4, 1, 0.6, "charcoal", 0, 0, 16), Box(0, 13.6, -1.6, 7, 2, 3.4));
            Add("cctv-post", Cyl(0, 0.8, 0, 11, 1.6, "graphite"), Cyl(0, 13, 0, 1.8, 24, "metal"), Box(0, 25, 0, 5, 1.6, 3, "metal"), Box(1.6, 26.6, -1, 18, 7, 7, "snow", 24, -8), Box(1.2, 30.4, -1, 20, 1.2, 8, null, 24, -8), Disc(9.6, 24.6, -4.6, 5.4, 2, "charcoal"), Ball(9.8, 24.8, -5.8, 3, "sky"), Ball(-3, 27.4, -4.2, 1.6, "paintRed"), Box(0, 13, -1.4, 8, 8, 0.8, "gold"), Box(0, 13.4, -2, 4.4, 2.4, 0.5, "charcoal"), Ball(0, 13.4, -2.2, 1.4, "snow"));
            Add("floor-map", Both(Box(11, 5, 1, 1.8, 10, 1.8, "metal", 0, 0, 16)), Box(0, 12, -0.6, 28, 19, 1.6, null, 0, 0, 34), Box(0, 12.4, -1.3, 25, 16.4, 1, "paper", 0, 0, 34), FloorRoom(-7, 4.4, 9, 5.6, "paintBlue"), FloorRoom(5.4, 4.4, 12, 5.6, "paintGreen"), FloorRoom(-8.4, -4, 6.4, 6, "paintYellow"), FloorRoom(1, -4, 8, 6, "coral"), FloorRoom(9, -4, 5, 6, "paintLilac"),
                Cone(-0.6, 16.6, -4.6, 3.4, 5, "paintRed", 180), Ball(-0.6, 19.6, -4.6, 4.4, "paintRed"));
            Add("sanitizer-post", Cyl(0, 0.8, 0, 12, 1.6, "graphite"), Cyl(0, 8, 0, 1.8, 14, "metal"), Cyl(0, 15, -1, 13, 1.2, "metal"), Cyl(0, 19.4, 0, 7, 8, "ice"), Cyl(0, 18.4, 0, 7.4, 4), Cyl(0, 24.4, 0, 3, 2.4, "snow"), Box(0, 26, -1.6, 2.6, 1.4, 6, "snow"), Ball(0, 17.4, -4.6, 1.8, "sky"), Box(0, 19, -3.8, 1, 3, 0.6, "snow"), Box(0, 19, -3.8, 3, 1, 0.6, "snow"));
            Add("step-stairs", Row(4, k => Box(0, 2 + 2 * k, -7.5 + 5 * k, 21, 4 + 4 * k, 5, "concrete")), Row(4, k => Box(0, 4.2 + 4 * k, -9.4 + 5 * k, 21.2, 0.7, 1.4, "gold")), Both(Row(3, k => Cyl(11, 8 + 6 * k, -8 + 7.6 * k, 1.1, 12, "metal"))), Both(Box(11, 20, -0.4, 1.6, 1.6, 21, null, 0, 0, -38)));
        }

        /// <summary>A room on the floor map's leaning face: <paramref name="v"/> up the face from its middle.</summary>
        static PropPart[] FloorRoom(double x, double v, double w, double h, string color)
        {
            double a = 34 * Math.PI / 180;
            return Box(x, 12.4 + v * Math.Cos(a) + 0.7 * Math.Sin(a), -1.3 + v * Math.Sin(a) - 0.7 * Math.Cos(a), w, h, 0.6, color, 0, 0, 34);
        }

        // ---- Laundry Symbols ----

        static void Laundry()
        {
            Add("washing-machine", Box(0, 12, 0, 21, 23, 17, "snow"), Box(0, 0.6, 0, 19, 1.2, 15, "charcoal"), Box(0, 21, -8.6, 21, 5, 0.8), Disc(-6.6, 21, -9.2, 3.4, 1, "snow"), Box(3.4, 21, -9.1, 9, 2.4, 0.6, "mint"), Disc(0, 10.4, -8.8, 15, 1.6, "metal"), Disc(0, 10.4, -9.6, 11.6, 1.2, "ice"), Box(0, 8, -10, 9.4, 3.4, 0.8, "sky"), Ball(-2, 11, -10, 4, "coral", 3.4, 1.4), Ball(2.2, 10, -10, 3.6, "paintYellow", 3, 1.4),
                Ball(-1.6, 14, -10.2, 1.8, "snow"), Box(0, 24, 0, 21.6, 1, 17.6, "metal"), Ball(-5, 26.4, 1, 7, "petalLilac", 5, 8), Ball(3, 26, 1, 8, null, 4.4, 8));
            Add("laundry-basket", Tub(0, 0, 20, 13, "woodLight", "woodDark"), Row(2, k => Cyl(0, 4 + 5 * k, 0, 18 + 1.6 * k, 0.9, "woodDark")), Ball(-4, 14.6, 1, 11, null, 7), Ball(4.6, 14.4, 2, 10, "snow", 7), Ball(1, 14.6, -4, 10, "paintBlue", 6.4), Box(6.6, 11.6, -7.6, 4.4, 8, 1, "paintYellow", 28, 0, 8), Box(-6, 12.4, -7.8, 3.6, 6, 1, "snow", -28, 0, 8), Box(-6, 11, -8.4, 3.8, 1.2, 0.9, "coral", -28, 0, 8));
            Add("detergent-bottle", Box(0, 9, 0, 14, 17, 8), Both(Disc(5, 17.4, 0, 4, 8)), Box(0, 18, 0, 10, 3, 8), Cyl(-2.6, 21, 0, 6, 4, "snow"), Cyl(-2.6, 23.6, 0, 5, 2, "gold"), Box(4.6, 13.4, 0, 2.6, 6, 8.4, "charcoal"), Box(-1, 7.6, -4.2, 9.4, 9, 0.6, "snow"), Disc(-1, 7.6, -4.7, 5.4, 0.7, "sky"), Ball(0.2, 8.6, -5.2, 1.8, "snow"));
            Add("clothesline", Both(Box(17, 14, 0, 1.8, 28, 1.8, "woodDark")), Both(Box(17, 0.7, 0, 3, 1.4, 9, "woodDark")), Both(Box(17, 26.6, 0, 1.6, 1.6, 8, "woodDark")), Rod(0, 26.4, 0, 34, 0.6, "paper"), Box(-9.4, 20, 0, 9, 12, 1), Move(Both(Box(5.6, 23.4, 0, 5, 4.4, 1, null, 0, 24)), -9.4), Box(-9.4, 20, -0.7, 9, 1.6, 0.4, "snow"),
                Box(2, 19.4, 0, 7.6, 13.4, 0.9, "snow"), Row(2, k => Box(2, 16 + 5 * k, -0.6, 7.6, 1.4, 0.4, "teal")), Row(2, k => Box(9 + 4 * k, 21.6, 0, 2.8, 9, 1, "paintYellow")), Row(2, k => Box(8.2 + 4 * k, 17, -0.4, 4.4, 2.8, 1.2, "coral")), Row(6, k => Box(new[] { -12, -7, -0.6, 4.6, 9, 13 }[k], 26.8, -0.4, 0.9, 2.6, 1.4, "woodLight")));
            Add("steam-iron", Box(3, 1, 0, 17, 1.6, 12, "metal"), One(PartShape.Pyramid, -9.2, 1, 0, 12, 7.6, 1.6, "metal", 90, -90, 0), Box(3, 4.4, 0, 16, 5.6, 10.4), Box(-6, 3.6, 0, 6, 4, 7), Ball(-8, 3.6, 0, 6, null, 4), Box(8.6, 10, 0, 3, 8, 4), Box(1, 14, 0, 17, 2.6, 3, "charcoal"), Box(-6, 10.4, 0, 2.6, 7, 3.6), Disc(2, 5, -5.4, 4, 0.8, "snow"), Ball(-2, 8, 0, 3, "sky", 2.4),
                Cyl(12, 12, 0, 1.2, 7, "charcoal", -50));
            Add("clothes-peg", Both(Box(2.9, 12, 0, 2.8, 20, 4.4, null, 0, -8)), Rod(0, 12, 0, 8.4, 2.6, "metal"), Box(0, 0.6, 0, 11, 1.2, 8, "snow"), Box(0, 3.4, 0, 11, 5, 1, "sky"));
            Add("wash-tub", Tub(0, 0, 23, 10, null, "metal"), Row(6, k => Ball(-7 + 2.8 * k, 10.6 + (k % 2), k % 2 == 0 ? -3.6 : 1, 6.4, "snow", 5)), Ball(-6, 15, -1, 3.6, "ice"), Ball(1, 16.6, -3, 2.6, "ice"), Box(4.6, 13, 3.4, 11, 17, 1.6, "woodLight", 0, -12, 14), Row(4, k => Box(4.4 + 0.5 * k, 11 + 2.8 * k, 2.2 + 0.7 * k, 8.4, 1, 1, "metal", 0, -12, 14)));
        }

        // ---- Chores ----

        static void Chores()
        {
            Add("mop-bucket", Tub(0, 0, 17, 12, null, "snow"), Cyl(0, 12.2, 0, 14, 1, "sky"), Row(4, k => Ball(-4.6 + 3 * k, 12.8, k % 2 == 0 ? -3 : -0.4, 4, "snow", 3)), Cyl(5.4, 20, 2, 1.6, 26, "woodLight", -14), Cyl(2.8, 10, 2, 7, 4, "paper", -14), Ball(8.6, 32.6, 2, 2.4), Handle(9, 17.4, 9, 1, "metal"));
            Add("vacuum-cleaner", Ball(-3, 7, 2, 18, null, 13, 14), Move(Both(Disc(6.6, 3.6, -5, 7, 2, "charcoal")), -3), Dome(-3, 14, 2, 10, 3, "charcoal"), Box(-3, 16.4, 2, 8, 1.4, 2, "charcoal"), Disc(-3, 7.6, -5, 5, 1, "snow"),
                Cyl(5.4, 12, -1, 2, 13, "graphite", -66), Cyl(11.4, 13, -2.6, 1.6, 25, "metal", 14), Cyl(8.2, 25.8, -2.6, 2.4, 6, "charcoal", 14), Box(8.6, 1.4, -4, 12, 2.8, 6, "charcoal"), Box(8.6, 2.9, -4, 9, 0.6, 3.4));
            Add("broom-dustpan", Cyl(-3.4, 18, 2, 1.6, 24, "woodLight", -8), Box(-5, 6.4, 2, 12, 2.4, 3.6), Row(5, k => Box(-9.8 + 2.4 * k, 3, 2, 2.2, 6, 3.4, k % 2 == 0 ? "gold" : "sand", 0, 6 - 3 * k)), Box(6.6, 0.7, -2, 13, 1.4, 11, "paintBlue"), Box(6.6, 2.6, 3.4, 13, 4, 1.2, "paintBlue"), Move(Both(Box(6, 2, -2, 1, 2.6, 11, "paintBlue")), 6.6), Box(6.6, 5.4, 6.4, 2.6, 1.8, 8, "paintBlue", 0, 0, -30),
                Ball(5, 2, -2.4, 4, "stoneDark", 2), Ball(8.6, 1.9, -1, 3, "stone", 1.8), Ball(7, 1.8, -5, 2, "leaf", 1.4));
            Add("trash-bin", Box(0, 9, 0, 13, 17, 12), Box(0, 16, 0, 14.6, 3, 13.4), Row(3, k => Box(-3.8 + 3.8 * k, 8, -6.2, 1.4, 11, 0.8, "charcoal")), Box(0, 23, 5.4, 15, 1.8, 13, null, 0, 0, -58), Both(Disc(6, 2, 5.4, 4, 2, "charcoal")), Ball(-2, 18.6, -1, 9, "charcoal", 6), Ball(3.6, 18.4, 1, 6, "paper", 5), Ball(10.6, 4.6, -3, 9.6, "charcoal", 9.6), Cone(10.6, 10.6, -3, 4, 4, "charcoal", 180), Box(10.6, 9.2, -3, 4.6, 1, 4.6, "coral"));
            Add("dish-rack", Box(0, 0.8, 0, 28, 1.6, 15, "ice"), Row(2, k => Box(0, 6, k == 0 ? -6.6 : 6.6, 27, 0.9, 0.9, "metal")), Both(Box(13.2, 4, 0, 0.9, 6, 14, "metal")), Row(4, k => One(PartShape.Cylinder, -9.4 + 4.6 * k, 9, 0.6, 14, 1.2, 14, k % 2 == 0 ? "snow" : null, 0, 24, 76)), Row(4, k => One(PartShape.Cylinder, -10 + 4.6 * k, 8.9, 0.9, 8.4, 1.2, 8.4, k % 2 == 0 ? null : "snow", 0, 24, 76)),
                Cyl(9.6, 5.4, -3, 6, 7.4, "paintYellow"), Cyl(9.6, 9, -3, 4.6, 0.6, "cocoa"), Cyl(9.4, 6, 4, 5, 9, "metal"), Row(3, k => Box(8 + 1.5 * k, 13, 4, 0.9, 8, 1.4, k == 1 ? "woodDark" : "snow", 0, 6 - 6 * k)));
            Add("sponge-soap", Box(3.4, 2.3, -2, 13, 4.6, 9, "paintYellow", 10), Box(3.4, 5.4, -2, 13, 1.6, 9, "leafDark", 10), Row(4, k => Ball(-1 + 3 * k, 6.6, -2 + (k % 2) * 2, 3.6, "snow", 2.8)), Cyl(-6, 6, 2, 8, 12), Cyl(-6, 13, 2, 5, 2.4), Cyl(-6, 15.4, 2, 2, 3, "snow"), Box(-4.8, 17.2, 2, 5.4, 1.4, 2.4, "snow"), Box(-6, 6, -2.2, 5, 5.6, 0.8, "snow"), Ball(-6, 6, -2.8, 2.6, "paintYellow"), Ball(3, 11.4, 0, 2.6, "ice"), Ball(8, 10, -1, 1.8, "ice"));
            Add("feather-duster", Cyl(0, 1.4, 0, 10, 2.8, "woodDark"), Cyl(0, 7.4, 0, 1.8, 12, "woodLight"), Cyl(0, 13, 0, 3.4, 1.6, "gold"), Around(6, 3.4, (x, z, a) => One(PartShape.Ball, x, 18, z, 6.4, 9.4, 6.4, a % 120 == 0 ? null : "petalWhite", 0, 0, 0)), Ball(0, 23, 0, 9, null, 9));
        }

        // ---- Weekend ----

        static void Weekend()
        {
            Add("hammock", Both(Box(17, 11, 0, 2, 23, 2, "woodDark", 0, -14)), Both(Box(15, 0.8, 0, 3, 1.6, 12, "woodDark")), Box(0, 0.8, 0, 30, 1.6, 2, "woodDark"), Row(9, k => Box(-12.8 + 3.2 * k, 7.6 + 0.052 * (k - 4) * (k - 4) * 10.24, 0, 3.7, 1, k % 2 == 0 ? 11 : 10.7, k % 2 == 0 ? null : "snow", 0, 5.6 * (k - 4))), Both(Row(3, k => Box(16.2, 18, -3 + 3 * k, 6, 0.6, 0.6, "paper", (k - 1) * 28, 46))), Ball(-9, 12.6, 0, 7, "petalYellow", 4, 8), Box(3, 9.6, -1, 6, 1, 7.6, "teal", 12), Box(3, 10, -1, 5.4, 0.6, 7, "paper", 12));
            Add("teapot-set", Cyl(0, 0.7, 0, 25, 1.4, "metal"), Ball(-3, 8, 2, 14, null, 12), Cyl(-3, 13.8, 2, 7, 1.4, "snow"), Ball(-3, 15.6, 2, 3, "gold"), Cyl(5.4, 9.6, 2, 2.6, 9, null, -46), Row(3, k => Box(-10.6 - (k == 1 ? 1.6 : 0), 5 + 3.4 * k, 2, k == 1 ? 1.6 : 4, k == 1 ? 7 : 1.6, 1.8)), Row(3, k => Ball(-6.4 + 3.4 * k, 8.6, -4.4 - (k == 1 ? 0.6 : 0), 2.2, "snow")),
                Row(2, k => Cyl(3 + 6.4 * k, 1.9, -6.6 + 4 * k, 6.4, 0.8, "snow").Concat(Cyl(3 + 6.4 * k, 4.2, -6.6 + 4 * k, 3, 4, "brick")).Concat(Cyl(3 + 6.4 * k, 7, -6.6 + 4 * k, 4, 2, "brick")).Concat(Cyl(3 + 6.4 * k, 8.2, -6.6 + 4 * k, 4.2, 0.7, "glass")).ToArray()));
            Add("popcorn-bucket", Box(0, 7.4, 0, 12.6, 14.8, 11, "snow"), Row(3, k => Box(-4.8 + 4.8 * k, 7.4, 0, 2.6, 15, 11.4)), Box(0, 14.6, 0, 13.6, 1.2, 12), Around(6, 4.2, (x, z, a) => Ball(x, 16.6, z, 5.4, a % 120 == 0 ? "lampLight" : "snow")), Ball(0, 19.4, 0, 6, "lampLight"), Ball(-2.6, 19.4, -2, 3.6, "gold"), Ball(9.4, 1.8, -5, 3.6, "lampLight"), Ball(-9, 1.6, -4, 3.2, "snow"), Box(0, 7.6, -5.9, 6, 6, 0.6, "paper"), StarShape(0, 7.6, -6.3, 2.6, 0.7, "gold"));
            Add("binoculars", Both(Cyl(4.6, 6, 0, 8, 12)), Both(Cyl(4.6, 1.4, 0, 9.6, 2.8, "charcoal")), Both(Cyl(4.6, 14, 0, 5.4, 5, "charcoal")), Both(Cyl(4.6, 16.8, 0, 6.4, 1.4, "metal")), Both(Cyl(4.6, 17.4, 0, 4.6, 0.6, "sky")), Box(0, 9, 0, 3, 5, 4, "metal"), Cyl(0, 13, 0, 3, 3, "gold"), Both(Box(9, 9, -3.4, 1, 11, 1, "bark", 0, 10)));
            Add("beach-parasol", Ball(0, 0.8, 0, 26, "sand", 1.8, 20), Cyl(1, 13, 2, 1.3, 25, "snow", 6), Row(8, k => One(PartShape.Ball, 6.6 * Math.Cos(k * Math.PI / 4), 24.4, 2 + 6.6 * Math.Sin(k * Math.PI / 4), 12.6, 3, 8.4, k % 2 == 0 ? null : "snow", 0, -45 * k, -20)), Ball(0, 27.6, 2, 3.4, null, 2.6), Box(-5, 1.9, -5, 9, 0.7, 13, "teal", 14), Row(2, k => Box(-5 - 1 + 2 * k, 2.2, -8 + 6 * k, 9, 0.5, 1.8, "snow", 14)), Ball(7.4, 4.4, -6, 7.6, "petalYellow"), Ball(7.4, 4.4, -6, 7.9, "coral", 7.9, 2.4));
            Add("backgammon", Box(0, 1.2, -3, 27, 2.4, 13, "woodDark"), Box(0, 2.4, -3, 24.6, 0.6, 11, "wallCream"), Box(0, 9, 4.4, 27, 14, 2.2, "woodDark", 0, 0, 14), Box(0, 9.2, 3.2, 24.6, 11.4, 0.6, "wallCream", 0, 0, 14), Row(8, k => One(PartShape.Pyramid, -10.4 + 2.97 * k, 2.8, -5.6, 2.6, 5.6, 0.5, k % 2 == 0 ? null : "cocoa", 90, 0, 0)), Row(8, k => One(PartShape.Pyramid, -10.4 + 2.97 * k, 6.8, 2.2, 2.6, 5.6, 0.5, k % 2 == 0 ? "cocoa" : null, 14, 0, 0)), Box(0, 2.8, -3, 1.4, 0.8, 12, "woodDark"),
                Row(5, k => Cyl(-10.2 + (k % 2) * 3, 3.4, -1.4 - 2.6 * (k / 2), 2.6, 1.2, "snow")), Row(4, k => Cyl(10.2 - (k % 2) * 3, 3.4, -1.4 - 2.6 * (k / 2), 2.6, 1.2, "charcoal")), Box(3, 4, -1.6, 2.4, 2.4, 2.4, "paper", 20), Box(4, 4, -5, 2.4, 2.4, 2.4, "paper", 50));
            Add("guitar-stand", Both(Box(5, 3, 2, 1.4, 7, 1.4, "charcoal", 0, 30)), Box(0, 9, 4, 1.4, 18, 1.4, "charcoal", 0, 0, -14), Disc(0, 9, 0, 15.6, 4), Disc(0, 17, 0, 12, 4), Disc(0, 9.4, -2.2, 14, 0.5, "sand"), Disc(0, 17, -2.2, 10.4, 0.5, "sand"), Disc(0, 14.4, -2.6, 5, 0.5, "cocoa"), Box(0, 7.6, -2.8, 6.4, 1.4, 0.8, "cocoa"), Box(0, 27, -1, 2.6, 16, 1.8, "woodDark"), Box(0, 35.6, -1, 4, 5, 2.2), Both(Row(2, k => Ball(2.8, 34.6 + 2.4 * k, -1, 1.4, "metal"))), Row(3, k => Box(-0.7 + 0.7 * k, 20, -2.7, 0.3, 27, 0.5, "snow")));
            Add("string-lights", Both(Box(17, 14, 0, 1.6, 28, 1.6, "woodDark")), Both(Cyl(17, 1.6, 0, 7, 3.2, "stone")), Row(8, k => Box(-14.7 + 4.2 * k, 21.6 + 0.0265 * Math.Pow(-14.7 + 4.2 * k, 2), 0, 4.5, 0.6, 0.6, "charcoal", 0, Math.Atan(0.053 * (-14.7 + 4.2 * k)) * 180 / Math.PI)), Row(7, k => Ball(-12.6 + 4.2 * k, 18.8 + 0.0265 * Math.Pow(-12.6 + 4.2 * k, 2), 0, 3.8, Of(k, "lampLight", null, "paintYellow", "teal"), 4.4)));
        }

        // ---- Seasonal Chores ----

        static void Seasons()
        {
            Add("hay-bale", One(PartShape.Cylinder, 0, 9, 0, 18, 19, 18, "gold", 0, 26, 90), Row(3, k => One(PartShape.Cylinder, (-6 + 6 * k) * Math.Cos(26 * Math.PI / 180), 9, (6 - 6 * k) * Math.Sin(26 * Math.PI / 180), 18.3, 0.9, 18.3, null, 0, 26, 90)), Row(3, k => One(PartShape.Cylinder, -8.7 - 0.05 * k, 9, 4.25 + 0.03 * k, 14 - 4.6 * k, 0.8 + 0.3 * k, 14 - 4.6 * k, k % 2 == 0 ? "sand" : "gold", 0, 26, 90)), Row(5, k => Box(-10 + 5 * k, 0.5, -8.6 + (k % 2) * 1.6, 6, 0.7, 0.8, "gold", 30 * k)));
            Add("preserve-jars", Row(3, k => Cyl(-8.6 + 8.6 * k, 6, k == 1 ? -2.4 : 1.6, 8, k == 1 ? 10 : 12, Of(k, "leafLight", "rose", "coral")).Concat(Cyl(-8.6 + 8.6 * k, k == 1 ? 11.6 : 12.8, k == 1 ? -2.4 : 1.6, 8.2, 1.4, "glass")).Concat(Cyl(-8.6 + 8.6 * k, k == 1 ? 12.8 : 14, k == 1 ? -2.4 : 1.6, 9.4, 1.2, k == 1 ? "snow" : null)).Concat(Dome(-8.6 + 8.6 * k, k == 1 ? 14 : 15.2, k == 1 ? -2.4 : 1.6, 7.6, 2, k == 1 ? "snow" : null)).Concat(Box(-8.6 + 8.6 * k, 6, (k == 1 ? -2.4 : 1.6) - 4, 5, 4.4, 0.7, "paper")).ToArray()), Row(3, k => Ball(-8.6 + 8.6 * k, 6, k == 1 ? -7 : -3, 2.2, Of(k, "leafDark", "paintRed", "pumpkin"))));
            Add("pepper-frame", Both(Box(12, 14, 0, 1.8, 28, 1.8, "woodDark")), Both(Box(12, 0.7, 0, 2.4, 1.4, 10, "woodDark")), Rod(0, 27.4, 0, 28, 1.8, "woodDark"), Row(4, k => Cyl(-8.1 + 5.4 * k, 17, 0, 0.5, 20, "paper")), Row(4, k => Row(5, i => Cone(-8.1 + 5.4 * k + (i % 2 == 0 ? -1 : 1), 23 - 3.8 * i, 0, 2.9, 5.6, Of(k, null, "leafDark", null, "pumpkin"), 180 + (i % 2 == 0 ? -26 : 26)))));
            Add("chopping-stump", Cyl(-3, 4.6, 0, 16, 9.2, "bark"), Cyl(-3, 9.4, 0, 14.6, 0.8, "woodLight"), Cyl(-3, 9.7, 0, 8, 0.6, "woodDark"), Cyl(-3, 9.9, 0, 5.4, 0.6, "woodLight"), Box(3.4, 17.4, 0, 17, 1.7, 1.7, "woodDark", 0, 40), Box(-3.2, 12, 0, 6, 5, 1.8, "metal", 0, 40), Box(-1.6, 13.6, 0, 3, 4.4, 2.2, null, 0, 40), Row(3, k => One(PartShape.Cylinder, 11 + (k == 2 ? 0 : k * 5 - 2.5), k == 2 ? 6.6 : 2.6, -2, 5.2, 13, 5.2, "bark", 90, 0, 0)), Row(3, k => Disc(11 + (k == 2 ? 0 : k * 5 - 2.5), k == 2 ? 6.6 : 2.6, -8.6, 4.2, 0.6, "woodLight")));
            Add("copper-cauldron", Row(6, k => Ball(10 * Math.Cos(k * Math.PI / 3), 1.6, 10 * Math.Sin(k * Math.PI / 3), 5.4, "stone", 4)), Row(3, k => Cone(-4.4 + 4.4 * k, 4, -7, 4.4, 7, Of(k, "pumpkin", "gold", "pumpkin"))), Ball(0, 10.4, 0, 22, "brick", 13), Cyl(0, 14.4, 0, 23, 1.8, "pumpkin"), Cyl(0, 15.4, 0, 20.4, 0.8), Ball(-4, 15.8, -3, 3, null, 1.6), Ball(3, 15.8, 4, 4, null, 1.6), Both(Disc(11.6, 13, 0, 3.6, 1.4, "gold")), Cyl(5, 22, 1, 1.7, 18, "woodLight", -28));
            Add("wood-stove", Both(Box(7, 1.6, -4, 1.8, 3.2, 1.8, "charcoal")), Both(Box(7, 1.6, 4, 1.8, 3.2, 1.8, "charcoal")), Box(0, 9.4, 0, 19, 13, 13, "graphite"), Box(0, 16.4, 0, 21, 1.4, 15, "charcoal"), Box(-2, 9.4, -6.7, 10, 8, 0.8, "charcoal"), Box(-2, 9.4, -7.2, 7.6, 5.6, 0.6, "pumpkin"), Pyr(-3.4, 9, -7.6, 3, 4.4, 0.6, "gold"), Pyr(-0.4, 8.6, -7.6, 2.6, 3.6, 0.6, "paintYellow"), Box(6.4, 9.4, -6.9, 1.4, 4, 1, "gold"), Cyl(5.6, 25, 3.4, 4.4, 17, "graphite"), Cyl(5.6, 25, 3.4, 5, 1.4, "metal"), Cyl(5.6, 33.8, 3.4, 5.4, 1.4, "metal"), Ball(-4, 20.4, -0.6, 9, null, 7), Cyl(-4, 24.2, -0.6, 3, 1.4, "snow"), Cyl(1.4, 21.6, -0.6, 1.6, 5, null, -46));
            Add("sheep", Ball(0, 11, 0, 20, "petalWhite", 14, 13), Row(5, k => Ball(-7 + 3.5 * k, 15.4 - 0.5 * Math.Abs(k - 2), k % 2 == 0 ? -2 : 2, 7.6, "snow", 6)), Both(Box(5.4, 2.8, -3, 2.2, 5.6, 2.2, "charcoal")), Both(Box(5.4, 2.8, 3, 2.2, 5.6, 2.2, "charcoal")), Ball(-11, 13.6, -3, 7, "charcoal", 8, 7), Ball(-10.4, 17.4, -2, 6, "snow", 4), Ball(-7.6, 14.6, -5.4, 4, "charcoal", 1.8, 2), Ball(-12, 15, -6.2, 1.6, "snow"), Box(-7.4, 9.6, -5.2, 4, 1.4, 4, null), Ball(-7.8, 8, -7, 2.6, "gold"));
            Add("grape-basket", Tub(0, 0, 18, 10, "woodLight", "woodDark"), Cyl(0, 5, 0, 16.8, 0.9, "woodDark"), Row(9, k => Ball(-5 + 5 * (k % 3), 11.4 + (k % 3 == 1 ? 1.4 : 0), -4.4 + 4.4 * (k / 3), 5.6, k % 4 == 1 ? "leafLight" : null)), Ball(4, 15, 2, 8, "leaf", 1.8, 6), Ball(-4, 14.8, 3, 7, "leafDark", 1.8, 5), Cyl(0, 16.4, 2, 1.2, 4, "bark", 14), Handle(9, 18, 11, 1.4, "woodDark"));
        }

        // ---- Cafe ----

        static void Cafe()
        {
            Add("coffee-cup-togo", Cyl(0, 4, 0, 9.4, 8, "snow"), Cyl(0, 11, 0, 10.6, 8, "snow"), Cyl(0, 9.4, 0, 11.4, 8), HeartShape(0, 9.2, -5.9, 3.8, 0.8, "snow"), Cyl(0, 16, 0, 12.4, 2.4, "cocoa"), Cyl(0, 17.8, 0, 10, 1.8, "cocoa"), Cyl(0, 18.8, -2.6, 2, 0.5, "charcoal"));
            Add("moka-pot", Cone(0, 6, 0, 15, 22, "metal"), Cyl(0, 3.4, 0, 14, 6.8, "metal"), Cyl(0, 9.4, 0, 10, 2.6), Cyl(0, 13, 0, 11, 5, "metal"), Cyl(0, 17, 0, 13, 4.6, "metal"), Cone(0, 20.8, 0, 13, 3.4, "metal"), Ball(0, 23.4, 0, 3.4, "charcoal"), Pyr(-7.4, 17.6, 0, 4, 5, 4, "metal", 0, 60), Box(9.4, 18.6, 0, 6, 1.8, 2.6, "charcoal"), Box(11.6, 14, 0, 1.9, 10, 2.6, "charcoal", 0, 8), Disc(0, 4, -7, 2.4, 1, "gold"));
            Add("espresso-machine", Box(0, 1.2, 0, 28, 2.4, 17, "charcoal"), Box(0, 11, 4, 27, 18, 9), Box(0, 18, -1, 28, 6, 17), Box(0, 21.6, -1, 28.6, 1.2, 17.6, "metal"), Box(0, 2.8, -4.6, 24, 0.8, 7, "metal"), Row(2, k => Cyl(-6 + 12 * k, 13.6, -5, 6, 3, "metal")), Row(2, k => Box(-6 + 12 * k, 12.6, -9.4, 1.8, 1.8, 7, "woodDark")), Row(2, k => Cyl(-6 + 12 * k, 5.4, -5, 5, 4.4, "snow")), Row(2, k => Cyl(-6 + 12 * k, 7.5, -5, 4, 0.5, "cocoa")), Disc(0, 18.4, -9.7, 4.4, 1, "snow"), Row(2, k => Ball(-9 + 18 * k, 18.4, -9.8, 2, "gold")),
                Row(4, k => Cyl(-9.6 + 6.4 * k, 24, 1, 5, 4, k % 2 == 0 ? "snow" : "gold")), Cyl(13.4, 10, -7, 1, 9, "metal", 14));
            Add("cake-dome", Cyl(0, 0.9, 0, 11, 1.8), Cyl(0, 4, 0, 3.4, 5), Cyl(0, 7, 0, 22, 1.6), Cyl(0, 11, 0, 15.4, 6.4, "cocoa"), Cyl(0, 11.4, 0, 15.8, 1.6, "petalPink"), Cyl(0, 14.6, 0, 15.8, 1.4, "snow"), Around(6, 5.4, (x, z, a) => Ball(x, 16, z, 2.8, "paintRed")), Ball(0, 16.4, 0, 3.4, "snow"), Around(10, 9.6, (x, z, a) => Box(x, 14, z, 0.7, 12.4, 0.7, "glass")), Cyl(0, 20.4, 0, 19.6, 0.8, "glass"), Cyl(0, 21.4, 0, 12, 1.4, "glass"), Ball(0, 23.4, 0, 3.2, "gold"));
            Add("bistro-set", Cyl(0, 0.7, 0, 9, 1.4, "charcoal"), Cyl(0, 8, 0, 1.6, 14, "charcoal"), Cyl(0, 15.4, 0, 17, 1.5), Cyl(0, 16.3, 0, 14.6, 0.5, "snow"), Cyl(-3.4, 17, -2, 5.4, 0.7, "snow"), Cyl(-3.4, 18.8, -2, 3.6, 3, "coral"), Cyl(3.6, 19, 1.4, 2.8, 5, "glass"), Cyl(3.6, 22.4, 1.4, 0.7, 4, "leafDark"), Ball(3.6, 25, 1.4, 4, "petalPink", 3.4),
                Both(Cyl(13.4, 9, 0, 8.4, 1.4, "woodLight")), Both(Row(2, k => Box(13.4, 4.4, k == 0 ? -2.8 : 2.8, 5, 8.6, 0.9, "charcoal"))), Both(Box(17, 14.4, 0, 1.2, 10, 7, "woodLight", 0, -8)));
            Add("coffee-sack", Box(0, 8.4, 0, 14, 16.4, 9), Box(0, 17.6, 0, 14.6, 3, 5), Box(0, 19.6, 0, 14, 1.6, 2.4, "gold"), Box(0, 8.4, -4.7, 9.4, 9, 0.7, "paper"), Ball(-0.2, 8.4, -5.2, 5, "cocoa", 6.4, 1.4), Box(-0.2, 8.4, -6, 0.8, 6, 0.6, "paper", 0, 16), Row(5, k => Ball(-9 + 4.4 * k, 1.3, -8 - (k % 2) * 2, 3.6, "cocoa", 2.4, 2.8)), Row(5, k => Box(-9 + 4.4 * k, 2.5, -8 - (k % 2) * 2, 3, 0.4, 0.5, "charcoal", 20 * k)));
            Add("pour-over", Cyl(0, 0.7, 0, 15, 1.4, "woodDark"), Cyl(0, 6, 0, 13, 9, "glass"), Cyl(0, 4.4, 0, 12, 6, "cocoa"), Cyl(0, 11.4, 0, 6, 2.4), Cone(0, 16, 0, 15, 9, null, 180), Cyl(0, 20.4, 0, 15.6, 1), Cyl(0, 20.9, 0, 13, 0.8, "paper"), Cyl(0, 21.3, 0, 9.6, 0.6, "cocoa"), Box(8, 6.4, 0, 1.6, 7, 2, "woodLight"), Both(Box(7.4, 15.4, 0, 3, 1.6, 2)));
        }

        // ---- Delivery ----

        static void Delivery()
        {
            Add("delivery-scooter", Both(Disc(10, 4, 0, 8, 2.4, "charcoal")), Both(Disc(10, 4, 0, 3.6, 2.8, "metal")), Box(0, 5, 0, 12, 1.8, 6), Box(-8, 8.4, 0, 11, 6, 6.4), Ball(-10, 7.6, 0, 11, null, 8, 7), Box(-6, 12, 0, 10, 1.8, 5.6, "charcoal"), Box(6.6, 10.6, 0, 1.8, 13, 7, null, 0, 14), Cyl(8.6, 10.6, 0, 1.8, 13, "metal", 14), Ball(6.4, 17.6, 0, 5, "snow"), Ball(8.6, 17.4, 0, 3, "lampLight"), Box(5.6, 19.6, 0, 1.4, 1.4, 12, "charcoal"), Ball(10.4, 8.4, 0, 8, null, 3, 4),
                Box(-11, 19, 0, 12, 12, 11), Box(-11, 25.4, 0, 12.6, 1.4, 11.6, "snow"), Box(-11, 19, -5.8, 6, 5, 0.6, "snow"), Ball(-11, 19, -6.2, 2.8, "coral"));
            Add("hand-truck", Both(Disc(6.4, 3.2, 2, 6.4, 2, "charcoal")), Both(Box(5.6, 16, 3.4, 1.5, 28, 1.5)), Row(3, k => Box(0, 9 + 8 * k, 3.4, 11, 1.3, 1.3)), Box(0, 30, 3.4, 12.6, 1.8, 1.8, "charcoal"), Box(0, 0.9, -3, 14, 1, 11, "metal"), Box(0, 6, -3, 17, 9.4, 11, "woodLight"), Box(0, 6, -3, 2.6, 9.6, 11.2, "sand"), Box(-0.6, 14, -2.6, 13.6, 6.6, 10, "sand"), Box(-0.6, 14, -2.6, 2.2, 6.8, 10.2, "paper"), Box(0.6, 19.6, -2.4, 9, 4.6, 8, "woodLight"), Box(0.6, 19.6, -2.4, 9.2, 1.2, 8.2, "coral"), Box(5, 5, -8.6, 4, 3, 0.4, "snow"));
            Add("mail-sack", Ball(0, 8, 0, 19, "sand", 17, 15), Cyl(0, 15.6, 0, 11, 3, "sand"), Cyl(0, 15.4, 0, 11.6, 1.2), Cyl(0, 17.4, 0, 13, 1.4, "woodLight"), Box(-2.4, 20, 0, 8, 6, 0.8, "snow", 20, 12), Box(-2.4, 20.6, -0.6, 2, 2, 0.6, "coral", 20, 12), Box(3, 20, 1.4, 7.6, 6, 0.8, "paintBlue", -16, -14), Box(1, 19.4, -3, 7, 5, 0.8, "paper", -10, -4), Box(0, 8.4, -7.6, 8.4, 6, 1), Box(0, 9, -8.2, 6.4, 0.8, 0.6, "snow", 0, 26), Box(0, 9, -8.2, 6.4, 0.8, 0.6, "snow", 0, -26));
            Add("courier-helmet", Ball(0, 9, 0, 19, null, 17, 20), Cyl(0, 2, 0, 16, 4, "charcoal"), Ball(0, 9, -2.6, 17, "charcoal", 7.4, 17), Ball(0, 9.4, -3.6, 15.6, "glass", 5.6, 16), Row(3, k => Box(-3 + 3 * k, 17, 0, 1.6, 1.4, 11, k == 1 ? "snow" : "charcoal")), Both(Ball(9, 7, 1, 4, "metal")), Box(0, 3.6, -8.6, 8, 2.4, 2, null));
            Add("delivery-van", Wheels(9.4, 6.4, 7), Box(-4, 12.4, 0, 24, 17, 15), Box(12, 8.4, 0, 9, 9, 14.6), Box(9.4, 14.6, 0, 6, 6, 14, "glass"), Box(9, 18, 0, 7, 1.4, 14.6), Box(12, 5, 0, 11, 2, 15.4, "charcoal"), Box(16.6, 8, -4.6, 0.8, 2.4, 3, "lampLight"), Box(-5, 13.4, -7.7, 14, 9, 0.6, "snow"), Box(-5, 13, -8.2, 7, 6, 0.7, "woodLight"), Box(-5, 13, -8.6, 1.4, 6.2, 0.5, "coral"), Box(-4, 21.4, 0, 24.6, 1.2, 15.6, "snow"));
            Add("envelope-stack", Box(0, 1.2, 0, 23, 2.4, 16, "gold", 6), Box(0.4, 3.6, 0, 21, 2, 14, null, -8), Box(0, 5.6, 0, 20, 1.6, 13, "snow", 4), Both(Box(4.6, 6.6, 1.6, 11.6, 0.5, 0.9, "metal", 38)), Box(5.6, 6.7, -3.6, 4, 0.6, 3.4, "coral", 4), Box(-5, 6.6, -3.6, 6, 0.5, 0.9, "graphite", 4), Cyl(-7, 8.6, 3, 5, 3.6, "woodDark"), Ball(-7, 12, 3, 4.4, "woodDark"));
            Add("thermal-bag", Box(0, 10, 0, 19, 19, 14), Box(0, 19.8, 0, 19.6, 2, 14.6, "charcoal"), Box(0, 9, -7.3, 14, 9, 0.8, "charcoal"), Box(0, 9.4, -7.8, 11, 6, 0.6, "snow"), HeartShape(0, 8.9, -8.2, 2.8, 0.6, "coral"), Box(0, 15.8, -7.3, 19.2, 1.2, 0.7, "snow"), Handle(20, 8, 4, 1.5, "charcoal"), Both(Box(9.9, 9, 0, 1.4, 14, 4, "charcoal")));
        }

        // ---- Gym ----

        static void Gym()
        {
            Add("treadmill", Box(-1, 2, 0, 32, 3, 13, "graphite"), Box(-2, 3.8, 0, 28, 0.8, 9.6, "charcoal"), Row(5, k => Box(-12 + 5 * k, 4.3, 0, 0.9, 0.4, 9.4, "graphite")), Row(2, k => Box(-1, 3.8, k == 0 ? -5.8 : 5.8, 31, 1.2, 1.6)), Row(2, k => Box(13, 13, k == 0 ? -5.8 : 5.8, 1.8, 21, 1.8, "metal", 0, -8)), Box(14, 24, 0, 3, 8, 14, null, 0, 20), Box(12.4, 24.6, 0, 0.8, 5, 9, "mint", 0, 20), Row(2, k => Rod(9, 19, k == 0 ? -5.8 : 5.8, 9, 1.8, "charcoal")));
            Add("kettlebell", Ball(0, 8.4, 0, 17), Cyl(0, 0.9, 0, 11, 1.8, "charcoal"), Both(Box(5, 18, 0, 2.6, 7, 2.8, "graphite", 0, 12)), Box(0, 21.4, 0, 9.8, 2.8, 2.8, "graphite"), Both(Ball(4.6, 21.2, 0, 3.2, "graphite")), Disc(0, 8.4, -7.8, 8, 1.8, "snow"), Box(0, 8.4, -8.9, 4, 1.3, 0.6, "charcoal"));
            Add("exercise-ball", Ball(-2.4, 10, 0, 20), Row(3, k => One(PartShape.Ball, -2.4, 10, 0, 20.3, 1.2, 20.3, "snow", 0, 0, -40 + 40 * k)), Cyl(10.6, 6, -3, 4.4, 11, "graphite"), Cyl(10.6, 13, -3, 1.2, 5, "metal"), Rod(10.6, 15.6, -3, 7, 1.6, "charcoal"), Box(10.6, 0.6, -3, 8, 1.2, 4, "charcoal"), Cyl(6, 2, -7, 0.9, 9, "charcoal", 80));
            Add("weight-bench", Box(0, 9.4, 0, 13, 2.6, 7), Box(0, 9.4, -5, 8, 2.6, 13), Both(Box(5, 4, -8, 1.6, 8.4, 1.6, "metal")), Both(Box(8.6, 12, 4, 1.8, 24, 1.8, "metal")), Both(Box(8.6, 0.7, 4, 2.4, 1.4, 11, "metal")), Rod(0, 23, 3, 38, 1.4, "metal"), Both(One(PartShape.Cylinder, 14.4, 23, 3, 13, 2, 13, "charcoal", 0, 0, 90)), Both(One(PartShape.Cylinder, 16.6, 23, 3, 10, 2, 10, null, 0, 0, 90)));
            Add("yoga-mat", Box(3, 0.6, 0, 24, 1, 13), One(PartShape.Cylinder, -9, 3.6, 0, 7, 13, 7, null, 90, 0, 0), One(PartShape.Cylinder, -9, 3.6, -0.3, 5, 13, 5, "snow", 90, 0, 0), One(PartShape.Cylinder, -9, 3.6, -0.6, 3, 13, 3, null, 90, 0, 0), Row(6, k => Ball(4 + 3.4 * Math.Cos(k * Math.PI / 3), 1.2, 3.4 * Math.Sin(k * Math.PI / 3), 3.4, "snow", 0.6)), Cyl(12, 5, 3, 5, 9, "sky"), Cyl(12, 10.4, 3, 3.4, 2, "snow"));
            Add("exercise-bike", Both(Box(9, 0.9, 0, 2.6, 1.8, 14, "graphite")), Box(0, 2, 0, 20, 1.8, 2.6, "graphite"), Disc(7, 8, 0, 13, 3, "charcoal"), Disc(7, 8, 0, 8.4, 3.6), Disc(7, 8, 0, 3, 4.2, "snow"), Box(-1, 7.4, 0, 12, 2.4, 2.4, null, 0, 14), Disc(-1, 7, 0, 5, 3.4, "metal"), Both(Box(-1, 5, -2.6, 1.2, 5, 1.2, "charcoal")), Box(-6, 13, 0, 2.2, 14, 2.2, "metal", 0, 10), Box(-7.4, 20.6, 0, 9, 2.4, 6, "charcoal"), Box(6, 17, 0, 2.2, 14, 2.2, "metal", 0, -6), Box(6.8, 24.6, 0, 1.8, 1.8, 13, "charcoal"), Box(7.4, 26.4, 0, 1.4, 5, 6, "mint", 0, 20));
            Add("gym-bag", One(PartShape.Cylinder, 0, 7, 0, 14, 27, 14, null, 0, 0, 90), Both(One(PartShape.Cylinder, 13.8, 7, 0, 12, 1, 12, "charcoal", 0, 0, 90)), Both(One(PartShape.Cylinder, 6.4, 7, 0, 14.4, 1.8, 14.4, "charcoal", 0, 0, 90)), Box(0, 14, 0, 20, 0.8, 1.2, "gold"), Box(0, 6, -7, 8, 6, 1, "snow"), Box(0, 6, -7.6, 5, 1.4, 0.6, "charcoal"), Both(Box(1.6, 6, -7.6, 1.2, 3.4, 0.6, "charcoal")), Handle(12.6, 12, 6, 1.5, "charcoal"));
            Add("shaker-bottle", Cyl(0, 6.4, 0, 9.4, 12.8, "glass"), Cyl(0, 4.8, 0, 9.8, 8), Cyl(0, 14, 0, 10.6, 3.4, "charcoal"), Cyl(2.4, 16.8, 0, 3.4, 2.6, "charcoal"), Box(-2, 17, 0, 5, 1.4, 2.4, "charcoal", 0, 24), Row(3, k => Box(2.6, 6 + 2.4 * k, -4.7, 2.6, 0.6, 0.8, "snow")));
        }

        // ---- Symbols ----

        /// <summary>A key cap of the prop's own color with a pale top; what is printed on it lies at height 8.</summary>
        static PropPart[] KeyCap(double x, double z, double w, double d) =>
            Box(x, 0.8, z, w + 1.6, 1.6, d + 1.6, "graphite").Concat(Box(x, 3.6, z, w, 4.4, d)).Concat(Box(x, 6.2, z, w - 2, 1.8, d - 2)).Concat(Box(x, 7.3, z + 0.2, w - 4, 0.6, d - 4, "snow")).ToArray();

        /// <summary>A stroke printed on a key cap: <paramref name="w"/> across, <paramref name="d"/> up the key.</summary>
        static PropPart[] Ink(double x, double z, double w, double d, double yaw = 0, string color = "charcoal") => Box(x, 7.8, z, w, 0.6, d, color, yaw);

        /// <summary>An arrow printed on a key cap, pointing up the key before its turn.</summary>
        static PropPart[] InkArrow(double x, double z, double turn, string color = "charcoal")
        {
            double a = turn * Math.PI / 180, s = Math.Sin(a), c = Math.Cos(a);
            return Ink(x - s * 1.4, z - c * 1.4, 1.5, 4, turn, color).Concat(One(PartShape.Pyramid, x + s * 1.8, 7.8, z + c * 1.8, 5, 3.6, 0.6, color, 90, turn, 0)).ToArray();
        }

        static void Keys()
        {
            Add("arrow-keys", KeyCap(0, 6.6, 11, 11), InkArrow(0, 6.8, 0), Row(3, k => KeyCap(-13 + 13 * k, -6.4, 11, 11)), Row(3, k => InkArrow(-13 + 13 * k, -6.2, -90 - 90 * k)));
            Add("enter-key", KeyCap(0, 0, 25, 16), Ink(1, -1.4, 13, 1.8), Ink(6.8, 1.2, 1.8, 6), One(PartShape.Pyramid, -6.4, 7.8, -1.4, 6.4, 4.6, 0.6, "charcoal", 90, -90, 0));
            Add("hash-key", KeyCap(0, 0, 17, 17), Row(2, k => Ink(0, -1.6 + 3.8 * k, 9.6, 1.4)), Row(2, k => Ink(-2 + 4 * k, 0.2, 1.4, 9.6, 10)));
            Add("percent-key", KeyCap(0, 0, 17, 17), Ink(0, 0.2, 1.5, 11, 38), Cyl(-3, 7.8, 3, 4.2, 0.6, "charcoal"), Cyl(3, 7.8, -2.6, 4.2, 0.6, "charcoal"), Cyl(-3, 8.1, 3, 1.8, 0.4, "snow"), Cyl(3, 8.1, -2.6, 1.8, 0.4, "snow"));
            Add("space-key", KeyCap(0, 0, 38, 11), Ink(0, -1.4, 13, 1.3), Both(Ink(5.9, 0, 1.3, 3.4)));
            Add("question-mark", Box(0, 0.8, 0, 14, 1.6, 9, "graphite"), Ball(0, 4.6, 0, 5.4), Box(0, 11, 0, 4.4, 5.4, 4.6), Row(8, k => Box(0.2 + 5.6 * Math.Cos((-68 + 32 * k) * Math.PI / 180), 19.4 + 5.6 * Math.Sin((-68 + 32 * k) * Math.PI / 180), 0, 4.4, 4.4, 4.6, null, 0, -68 + 32 * k)));
            Add("exclamation-mark", Box(0, 0.8, 0, 12, 1.6, 9, "graphite"), Ball(0, 4.8, 0, 5.8), Cone(0, 17, 0, 7.4, 24, null, 180), Ball(0, 26.6, 0, 7.6, null, 5.6));
            Add("asterisk-sign", Cyl(0, 0.8, 0, 11, 1.6, "graphite"), Cyl(0, 4, 0, 2, 6, "metal"), Row(3, k => Box(0, 15.6, 0, 4, 19, 4, null, 0, 60 * k)), Disc(0, 15.6, 0, 6, 4.8, "snow"));
        }
    }
}
