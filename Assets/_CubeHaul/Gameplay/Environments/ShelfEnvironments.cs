using System.Collections.Generic;
using CubeHaul.Gameplay.Grid;
using CubeHaul.Gameplay.Visual;

namespace CubeHaul.Gameplay.Environments
{
    /// <summary>
    /// The environments of the shelf themes (LevelShelf/themes.json), one for each theme that had none: its own ground
    /// and decoration, and a light leaning to its colors, built from <see cref="PropModels"/>. Part of
    /// <see cref="EnvironmentCatalog.Builtin"/>, held to the same rules (docs/ENVIRONMENTS.md): Low stands beside the
    /// ramp on every phone, Medium adds small things around it and along the board, High fills the sides on tablets and
    /// wide windows.
    /// </summary>
    static class ShelfEnvironments
    {
        const QualityTier Medium = QualityTier.Medium, High = QualityTier.High;

        static EnvironmentLight Light(string sun, double intensity, string sky, string equator, string ground) =>
            new EnvironmentLight(PaletteColor.Parse(sun), intensity, PaletteColor.Parse(sky), PaletteColor.Parse(equator), PaletteColor.Parse(ground));

        static PropPlacement P(string kind, double x, double y, string color, QualityTier detail = QualityTier.Low, double yaw = 0, double scale = 1) =>
            new PropPlacement(kind, x, y, color, detail, yaw, scale);

        static EnvironmentDefinition Make(string id, string name, GroundKind ground, string tint, EnvironmentLight light, AmbientKind ambient, int count,
            params PropPlacement[] props) =>
            new EnvironmentDefinition(id, name, ground, PaletteColor.Parse(tint), light, ambient, count, props);

        public static IEnumerable<EnvironmentDefinition> All()
        {
            // Math. Squared paper, an abacus, the signs of arithmetic and dice.
            yield return Make("math-class", "Math Class", GroundKind.Paper, "#ffffff",
                Light("#f8f7f1", 1.15, "#d5d8d4", "#acaca4", "#707169"), AmbientKind.Dust, 10,
                P("abacus", 33.4, 514.6, "woodLight", scale: 1.75), P("plus-sign", 83.2, 503, "paintRed", scale: 1.75), P("dice", 117.4, 509, "paintBlue", scale: 1.75),
                P("times-sign", 306.1, 509, "paintYellow", scale: 1.6), P("chalkboard", 353.4, 511, "chalk", scale: 1.6), P("equals-sign", 399.8, 509, "paintGreen", scale: 1.6),
                P("dice", 46.2, 478.3, "paintLilac", Medium), P("pencil", 90.4, 470, "paintYellow", Medium, scale: 0.7), P("plus-sign", 332.2, 480, "paintGreen", Medium, scale: 0.85),
                P("eraser", 376.4, 470, "eraserPink", Medium), P("dice", 4.7, 140, "paintLilac", Medium, scale: 0.85), P("pencil", 412.2, 175, "paintYellow", Medium, 90),
                P("plus-sign", 6.3, 255, "paintGreen", Medium, 90), P("eraser", 413.7, 290, "eraserPink", Medium, 90), P("dice", 4.7, 370, "paintLilac", Medium, scale: 0.85),
                P("pencil", 412.2, 405, "paintYellow", Medium, 90),
                P("chalkboard", -35, 170, "chalk", High, scale: 1.55), P("abacus", -100, 215, "woodLight", High, scale: 1.8), P("times-sign", -41, 262, "paintRed", High, scale: 1.9),
                P("notebook", -98.5, 320, "paintBlue", High, scale: 1.25), P("plus-sign", -39.5, 352, "paintLilac", High, scale: 1.9), P("equals-sign", -97, 420, "coral", High, scale: 1.9),
                P("book-stack", -38, 440, "paintRed", High, scale: 1.9), P("chalkboard", -105, 510, "chalk", High, scale: 1.55), P("abacus", -34.5, 512, "woodLight", High, scale: 1.8),
                P("plus-sign", 459.5, 170, "paintLilac", High, scale: 1.9), P("chalkboard", 517, 215, "chalk", High, scale: 1.55), P("notebook", 458, 262, "paintBlue", High, scale: 1.25),
                P("book-stack", 523, 320, "paintRed", High, scale: 1.9), P("times-sign", 456.5, 352, "paintRed", High, scale: 1.9), P("equals-sign", 521.5, 420, "coral", High, scale: 1.9),
                P("abacus", 455, 440, "woodLight", High, scale: 1.8), P("plus-sign", 522, 510, "paintLilac", High, scale: 1.9), P("chalkboard", 459, 512, "chalk", High, scale: 1.55));

            // Geometry. A floor of triangles with solids standing on it.
            yield return Make("shapes", "Shapes", GroundKind.Triangles, "#ffffff",
                Light("#fcf5f1", 1.15, "#dcd4d3", "#b5a7a3", "#7c6b67"), AmbientKind.None, 0,
                P("pyramid", 27.6, 508.1, "paintBlue", scale: 1.35), P("cone-solid", 68.6, 507.9, "coral", scale: 1.45), P("ball-solid", 108.6, 509, "paintYellow", scale: 1.75),
                P("star-solid", 316.8, 512, "gold", scale: 1.75), P("compass", 362.7, 518.4, "metal", scale: 1.75), P("cube-stack", 398.5, 511.3, "paintLilac", scale: 1.7),
                P("ball-solid", 46.2, 479.2, "teal", Medium, scale: 0.7), P("ruler", 90.4, 470, "woodLight", Medium, scale: 0.5), P("cube-stack", 332.2, 478.6, "paintGreen", Medium, scale: 0.6),
                P("cone-solid", 376.4, 478.7, "paintBlue", Medium, scale: 0.55), P("ball-solid", 4.9, 140, "teal", Medium, scale: 0.55), P("ruler", 413.7, 175, "woodLight", Medium, 90),
                P("cube-stack", 4.7, 255, "paintGreen", Medium, scale: 0.85), P("cone-solid", 415.2, 290, "paintBlue", Medium, scale: 0.5), P("ball-solid", 4.9, 370, "teal", Medium, scale: 0.55),
                P("ruler", 413.7, 405, "woodLight", Medium, 90),
                P("pyramid", -35, 170, "teal", High, scale: 1.8), P("cube-stack", -100, 215, "coral", High, scale: 1.9), P("ball-solid", -41, 262, "paintLilac", High, scale: 1.9),
                P("cone-solid", -98.5, 320, "gold", High, scale: 1.9), P("star-solid", -39.5, 352, "rose", High, scale: 1.9), P("compass", -97, 420, "metal", High, scale: 1.9),
                P("pyramid", -38, 440, "paintYellow", High, scale: 1.8), P("pyramid", -105, 502.5, "teal", High, scale: 1.8), P("cube-stack", -34.5, 512, "coral", High, scale: 1.9),
                P("star-solid", 459.5, 170, "rose", High, scale: 1.9), P("pyramid", 517, 215, "teal", High, scale: 1.8), P("cone-solid", 458, 262, "gold", High, scale: 1.9),
                P("pyramid", 523, 320, "paintYellow", High, scale: 1.8), P("ball-solid", 456.5, 352, "paintLilac", High, scale: 1.9), P("compass", 521.5, 420, "metal", High, scale: 1.9),
                P("cube-stack", 455, 440, "coral", High, scale: 1.9), P("star-solid", 522, 510, "rose", High, scale: 1.9), P("pyramid", 459, 502.5, "teal", High, scale: 1.8));

            // Elements. Hexagon tiles, flasks, test tubes and tiles of the periodic table.
            yield return Make("chemistry-lab", "Chemistry Lab", GroundKind.Hex, "#ffffff",
                Light("#f9f7f2", 1.15, "#d6d7d6", "#adaba7", "#716f6c"), AmbientKind.Bubbles, 12,
                P("flask", 25.9, 509, "coral", scale: 1.4), P("element-tile", 66.6, 503, "paintBlue", scale: 1.75), P("round-flask", 108.2, 509.2, "teal", scale: 1.6),
                P("atom", 312.1, 510.8, "paintYellow", scale: 1.6), P("test-tubes", 359.1, 503, "woodLight", scale: 1.6), P("element-tile", 399.4, 509, "gold", scale: 1.6),
                P("jar", 46.2, 473, "paintGreen", Medium), P("round-flask", 90.4, 479, "plum", Medium, scale: 0.6), P("element-tile", 332.2, 479.4, "paintGreen", Medium, scale: 0.95),
                P("jar", 376.4, 473, "paintRed", Medium), P("jar", 5.8, 140, "paintGreen", Medium), P("round-flask", 415.4, 175, "plum", Medium, scale: 0.65),
                P("element-tile", 7.4, 255, "paintGreen", Medium, 90), P("jar", 414.2, 290, "paintRed", Medium), P("jar", 5.8, 370, "paintGreen", Medium),
                P("round-flask", 415.4, 405, "plum", Medium, scale: 0.65),
                P("test-tubes", -35, 170, "woodLight", High, scale: 1.9), P("atom", -100, 215, "coral", High, scale: 1.9), P("flask", -41, 262, "paintBlue", High, scale: 1.9),
                P("element-tile", -98.5, 320, "paintLilac", High, scale: 1.9), P("round-flask", -39.5, 352, "gold", High, scale: 1.9), P("element-tile", -97, 420, "coral", High, scale: 1.9),
                P("flask", -38, 440, "teal", High, scale: 1.9), P("test-tubes", -105, 510, "woodLight", High, scale: 1.9), P("atom", -34.5, 512, "coral", High, scale: 1.9),
                P("round-flask", 459.5, 170, "gold", High, scale: 1.9), P("test-tubes", 517, 215, "woodLight", High, scale: 1.9), P("element-tile", 458, 262, "paintLilac", High, scale: 1.9),
                P("flask", 523, 320, "teal", High, scale: 1.9), P("flask", 456.5, 352, "paintBlue", High, scale: 1.9), P("element-tile", 521.5, 420, "coral", High, scale: 1.9),
                P("atom", 455, 440, "coral", High, scale: 1.9), P("round-flask", 522, 509.8, "gold", High, scale: 1.9), P("test-tubes", 459, 512, "woodLight", High, scale: 1.9));

            // Planets. A sky map with the planets on their stands and a telescope.
            yield return Make("orrery", "Orrery", GroundKind.Stars, "#ffffff",
                Light("#faf6f2", 1.15, "#d8d5d7", "#b0a9a8", "#756d6d"), AmbientKind.Dust, 14,
                P("ringed-planet", 27.6, 508.3, "paintYellow", scale: 1.15), P("small-planet", 65.5, 503, "paintBlue", scale: 1.75), P("sun-model", 105.5, 511.5, "gold", scale: 1.45),
                P("small-planet", 306.2, 509, "coral", scale: 1.75), P("telescope", 347.7, 513.6, "navy", scale: 1.5), P("ringed-planet", 394, 508.3, "teal", scale: 1.15),
                P("small-planet", 46.2, 478.8, "paintLilac", Medium, scale: 0.75), P("small-planet", 90.4, 478.8, "sand", Medium, scale: 0.75), P("small-planet", 332.2, 478.8, "teal", Medium, scale: 0.75),
                P("small-planet", 376.4, 478.8, "paintLilac", Medium, scale: 0.75), P("small-planet", 4.6, 140, "paintLilac", Medium, scale: 0.8), P("small-planet", 415.4, 175, "sand", Medium, scale: 0.8),
                P("small-planet", 4.6, 255, "teal", Medium, scale: 0.8), P("small-planet", 415.4, 290, "paintLilac", Medium, scale: 0.8), P("small-planet", 4.6, 370, "sand", Medium, scale: 0.8),
                P("small-planet", 415.4, 405, "teal", Medium, scale: 0.8),
                P("sun-model", -35, 170, "gold", High, scale: 1.9), P("ringed-planet", -100, 215, "paintBlue", High, scale: 1.55), P("telescope", -41, 262, "plum", High, scale: 1.9),
                P("small-planet", -98.5, 320, "coral", High, scale: 1.9), P("ringed-planet", -39.5, 352, "rose", High, scale: 1.55), P("small-planet", -97, 420, "mint", High, scale: 1.9),
                P("ringed-planet", -38, 440, "sand", High, scale: 1.55), P("sun-model", -105, 510, "gold", High, scale: 1.9), P("ringed-planet", -34.5, 502.5, "paintBlue", High, scale: 1.55),
                P("ringed-planet", 459.5, 170, "rose", High, scale: 1.55), P("sun-model", 517, 215, "gold", High, scale: 1.9), P("small-planet", 458, 262, "coral", High, scale: 1.9),
                P("ringed-planet", 523, 320, "sand", High, scale: 1.55), P("telescope", 456.5, 352, "plum", High, scale: 1.9), P("small-planet", 521.5, 420, "mint", High, scale: 1.9),
                P("ringed-planet", 455, 440, "paintBlue", High, scale: 1.55), P("ringed-planet", 522, 502.5, "rose", High, scale: 1.55), P("sun-model", 459, 511.7, "gold", High, scale: 1.9));

            // Traffic Signs. Asphalt, road signs, a traffic light and barriers.
            yield return Make("crossroads", "Crossroads", GroundKind.Asphalt, "#ffffff",
                Light("#fbf6ee", 1.15, "#dad6cf", "#b3aa9e", "#786e61"), AmbientKind.None, 0,
                P("stop-sign", 22.5, 516.7, "paintRed", scale: 1.7), P("cone", 48.5, 503, "coneOrange", scale: 1.75), P("road-barrier", 83.3, 509, "paintRed", scale: 1.75),
                P("traffic-light", 120.9, 516.8, "graphite", scale: 1.6), P("warning-sign", 309.1, 513, "paintYellow", scale: 1.75), P("round-sign", 344.5, 511.1, "paintBlue", scale: 1.75),
                P("cone", 368.6, 509, "coneOrange", scale: 1.75), P("stop-sign", 396, 516.7, "paintRed", scale: 1.7),
                P("cone", 46.2, 470, "coneOrange", Medium), P("hydrant", 90.4, 470, "paintRed", Medium), P("cone", 332.2, 470, "coneOrange", Medium),
                P("cone", 376.4, 470, "coneOrange", Medium), P("cone", 7.3, 140, "coneOrange", Medium), P("hydrant", 412.7, 175, "paintRed", Medium),
                P("cone", 7.3, 255, "coneOrange", Medium), P("cone", 412.7, 290, "coneOrange", Medium), P("hydrant", 7.3, 370, "paintRed", Medium),
                P("cone", 412.7, 405, "coneOrange", Medium),
                P("traffic-light", -35, 170, "graphite", High, scale: 1.9), P("warning-sign", -100, 215, "paintYellow", High, scale: 1.9), P("road-barrier", -41, 262, "coneOrange", High, scale: 1.9),
                P("round-sign", -98.5, 320, "paintRed", High, scale: 1.9), P("stop-sign", -39.5, 352, "paintRed", High, scale: 1.9), P("lamp", -97, 420, "metal", High, scale: 1.9),
                P("round-sign", -38, 440, "paintBlue", High, scale: 1.9), P("road-barrier", -105, 510, "paintRed", High, scale: 1.9), P("traffic-light", -34.5, 512, "graphite", High, scale: 1.9),
                P("stop-sign", 459.5, 170, "paintRed", High, scale: 1.9), P("road-barrier", 517, 215, "paintRed", High, scale: 1.9), P("road-barrier", 458, 262, "coneOrange", High, scale: 1.9),
                P("lamp", 523, 320, "metal", High, scale: 1.9), P("traffic-light", 456.5, 352, "graphite", High, scale: 1.9), P("round-sign", 521.5, 420, "paintRed", High, scale: 1.9),
                P("round-sign", 455, 440, "paintBlue", High, scale: 1.9), P("warning-sign", 522, 510, "paintYellow", High, scale: 1.9), P("stop-sign", 459, 512, "paintRed", High, scale: 1.9));

            // Construction. Gravel, an excavator, a tower crane, bricks and pipes.
            yield return Make("building-site", "Building Site", GroundKind.Gravel, "#fff4e0",
                Light("#fbf6ee", 1.15, "#dad6cf", "#b2aa9e", "#786e60"), AmbientKind.Dust, 16,
                P("excavator", 38.4, 509.7, "paintYellow", scale: 1.6), P("brick-pile", 98.6, 503, "brick", scale: 1.75), P("cone", 304.3, 509, "coneOrange", scale: 1.75),
                P("tower-crane", 340.9, 514.4, "gold", scale: 1.2), P("cement-mixer", 389.1, 509.2, "paintYellow", scale: 1.65),
                P("cone", 46.2, 470, "coneOrange", Medium), P("pipe-stack", 90.4, 479.5, "concrete", Medium, scale: 0.75), P("cone", 332.2, 470, "coneOrange", Medium),
                P("toolbox", 376.4, 476.2, "paintRed", Medium, scale: 0.9), P("cone", 7.3, 140, "coneOrange", Medium), P("pipe-stack", 416.2, 175, "concrete", Medium, scale: 0.5),
                P("cone", 7.3, 255, "coneOrange", Medium), P("toolbox", 415.3, 290, "paintRed", Medium, 90, 0.85), P("cone", 7.3, 370, "coneOrange", Medium),
                P("pipe-stack", 416.2, 405, "concrete", Medium, scale: 0.5),
                P("tower-crane", -35, 170, "gold", High, scale: 1.55), P("brick-pile", -100, 215, "brick", High, scale: 1.9), P("excavator", -41, 262, "gold", High, scale: 1.7),
                P("pipe-stack", -98.5, 320, "teal", High, scale: 1.9), P("cement-mixer", -39.5, 352, "coral", High, scale: 1.9), P("road-barrier", -97, 420, "coneOrange", High, scale: 1.9),
                P("excavator", -38, 440, "paintYellow", High, scale: 1.7), P("wooden-crate", -105, 510, "woodLight", High, scale: 1.9), P("tower-crane", -34.5, 512, "gold", High, scale: 1.55),
                P("cement-mixer", 459.5, 170, "coral", High, scale: 1.9), P("wooden-crate", 517, 215, "woodLight", High, scale: 1.9), P("excavator", 458, 262, "gold", High, scale: 1.7),
                P("road-barrier", 523, 320, "coneOrange", High, scale: 1.9), P("tower-crane", 456.5, 352, "gold", High, scale: 1.55), P("pipe-stack", 521.5, 420, "teal", High, scale: 1.9),
                P("excavator", 455, 440, "paintYellow", High, scale: 1.7), P("brick-pile", 522, 510, "brick", High, scale: 1.9), P("cement-mixer", 459, 510.8, "coral", High, scale: 1.9));

            // Sea Life. The shallow seabed: corals, sea plants, shells and a chest.
            yield return Make("reef", "Reef", GroundKind.Seabed, "#ffffff",
                Light("#f9f7f2", 1.15, "#d6d7d6", "#adaba7", "#716f6c"), AmbientKind.Bubbles, 20,
                P("coral", 29.1, 509, "coral", scale: 1.75), P("starfish", 74.1, 503, "pumpkin", scale: 1.75), P("seaweed", 112.5, 510.8, "leaf", scale: 1.6),
                P("fan-coral", 314.7, 509, "petalLilac", scale: 1.55), P("seashell", 359.3, 503, "petalPink", scale: 1.55), P("coral", 397.1, 509, "rose", scale: 1.55),
                P("starfish", 46.2, 473.3, "paintRed", Medium), P("seashell", 90.4, 477, "petalYellow", Medium), P("rock", 332.2, 472, "stone", Medium),
                P("starfish", 376.4, 473.3, "petalLilac", Medium), P("starfish", 5, 140, "paintRed", Medium, scale: 0.5), P("seashell", 413.6, 175, "petalYellow", Medium, 90),
                P("rock", 4.7, 255, "stone", Medium, scale: 0.85), P("starfish", 415, 290, "petalLilac", Medium, scale: 0.5), P("starfish", 5, 370, "paintRed", Medium, scale: 0.5),
                P("seashell", 413.6, 405, "petalYellow", Medium, 90),
                P("fan-coral", -35, 170, "coral", High, scale: 1.75), P("seaweed", -100, 215, "leaf", High, scale: 1.9), P("treasure-chest", -41, 262, "gold", High, scale: 1.9),
                P("coral", -98.5, 320, "paintYellow", High, scale: 1.9), P("seaweed", -39.5, 352, "teal", High, scale: 1.9), P("coral", -97, 420, "paintLilac", High, scale: 1.9),
                P("space-rock", -38, 440, "stone", High, scale: 1.9), P("fan-coral", -105, 510, "rose", High, scale: 1.75), P("fan-coral", -34.5, 512, "coral", High, scale: 1.75),
                P("seaweed", 459.5, 170, "teal", High, scale: 1.9), P("fan-coral", 517, 215, "rose", High, scale: 1.75), P("treasure-chest", 458, 262, "gold", High, scale: 1.9),
                P("coral", 523, 320, "paintLilac", High, scale: 1.9), P("fan-coral", 456.5, 352, "coral", High, scale: 1.75), P("coral", 521.5, 420, "paintYellow", High, scale: 1.9),
                P("space-rock", 455, 440, "stone", High, scale: 1.9), P("seaweed", 522, 510, "leaf", High, scale: 1.9), P("seaweed", 459, 511.7, "teal", High, scale: 1.9));

            // Space. The cratered moon with a rocket, a dome, a flag and a dish.
            yield return Make("moon-base", "Moon Base", GroundKind.Moon, "#ffffff",
                Light("#faf6f2", 1.15, "#d7d6d7", "#b0a9a7", "#756e6d"), AmbientKind.Dust, 12,
                P("rocket", 27.1, 511.9, "paintRed", scale: 1.15), P("space-rock", 65.5, 503, "stone", scale: 1.75), P("flag", 105.9, 509, "paintBlue", scale: 1.75),
                P("moon-dome", 324.9, 507.3, "coral", scale: 1.2), P("radar-dish", 380.4, 509.9, "sky", scale: 1.5),
                P("space-rock", 46.2, 475.5, "stoneDark", Medium), P("stone", 90.4, 470, "concrete", Medium), P("space-rock", 332.2, 475.5, "stone", Medium),
                P("space-rock", 376.4, 475.5, "stoneDark", Medium), P("space-rock", 4.6, 140, "stoneDark", Medium, scale: 0.75), P("stone", 414.7, 175, "concrete", Medium),
                P("space-rock", 4.6, 255, "stone", Medium, scale: 0.75), P("space-rock", 415.4, 290, "stoneDark", Medium, scale: 0.75), P("stone", 5.3, 370, "concrete", Medium),
                P("space-rock", 415.4, 405, "stone", Medium, scale: 0.75),
                P("moon-dome", -35, 170, "paintBlue", High, scale: 1.55), P("radar-dish", -100, 215, "teal", High, scale: 1.9), P("rocket", -41, 262, "paintBlue", High, scale: 1.5),
                P("space-rock", -98.5, 320, "stoneDark", High, scale: 1.9), P("flag", -39.5, 352, "coral", High, scale: 1.9), P("moon-dome", -97, 420, "gold", High, scale: 1.55),
                P("rocket", -38, 440, "coneOrange", High, scale: 1.5), P("space-rock", -105, 510, "stone", High, scale: 1.9), P("moon-dome", -34.5, 502.1, "paintBlue", High, scale: 1.55),
                P("flag", 459.5, 170, "coral", High, scale: 1.9), P("space-rock", 517, 215, "stone", High, scale: 1.9), P("rocket", 458, 262, "paintBlue", High, scale: 1.5),
                P("moon-dome", 523, 320, "gold", High, scale: 1.55), P("moon-dome", 456.5, 352, "paintBlue", High, scale: 1.55), P("space-rock", 521.5, 420, "stoneDark", High, scale: 1.9),
                P("rocket", 455, 440, "coneOrange", High, scale: 1.5), P("radar-dish", 522, 509.2, "teal", High, scale: 1.9), P("flag", 459, 512, "coral", High, scale: 1.9));

            // Vegetables. Furrows with seedlings, vegetables, a scarecrow and crates.
            yield return Make("farm", "Farm", GroundKind.Soil, "#ffffff",
                Light("#f9f7ef", 1.15, "#d6d7d1", "#aeaca1", "#727164"), AmbientKind.Leaves, 10,
                P("carrot", 23.2, 509, "pumpkin", scale: 1.75), P("scarecrow", 62.2, 512.6, "paintBlue", scale: 1.3), P("cabbage", 106.6, 509, "leaf", scale: 1.75),
                P("crop-crate", 317.5, 509, "paintRed", scale: 1.75), P("carrot", 359.5, 503, "pumpkin", scale: 1.75), P("cabbage", 394.5, 509, "leafLight", scale: 1.75),
                P("cabbage", 46.2, 479.8, "leafLight", Medium), P("carrot", 90.4, 479.2, "pumpkin", Medium, scale: 0.8), P("cabbage", 332.2, 479.8, "leaf", Medium),
                P("cabbage", 376.4, 479.8, "leafLight", Medium), P("cabbage", 4.9, 140, "leafLight", Medium, scale: 0.55), P("carrot", 415.3, 175, "pumpkin", Medium, scale: 0.85),
                P("cabbage", 4.9, 255, "leaf", Medium, scale: 0.55), P("cabbage", 415.1, 290, "leafLight", Medium, scale: 0.55), P("carrot", 4.7, 370, "pumpkin", Medium, scale: 0.85),
                P("cabbage", 415.1, 405, "leaf", Medium, scale: 0.55),
                P("barn", -35, 170, "paintRed", High, scale: 1.55), P("crop-crate", -100, 215, "pumpkin", High, scale: 1.9), P("scarecrow", -41, 262, "coral", High, scale: 1.7),
                P("hedge", -98.5, 320, "leafDark", High, scale: 1.8), P("crop-crate", -39.5, 352, "paintYellow", High, scale: 1.9), P("wheelbarrow", -97, 420, "paintGreen", High, scale: 1.6),
                P("barn", -38, 440, "brick", High, scale: 1.55), P("tree", -105, 510, "leaf", High, scale: 1.55), P("barn", -34.5, 504.1, "paintRed", High, scale: 1.55),
                P("crop-crate", 459.5, 170, "paintYellow", High, scale: 1.9), P("tree", 517, 215, "leaf", High, scale: 1.55), P("scarecrow", 458, 262, "coral", High, scale: 1.7),
                P("wheelbarrow", 523, 320, "paintGreen", High, scale: 1.6), P("barn", 456.5, 352, "paintRed", High, scale: 1.55), P("hedge", 521.5, 420, "leafDark", High, scale: 1.8),
                P("barn", 455, 440, "brick", High, scale: 1.55), P("crop-crate", 522, 510, "pumpkin", High, scale: 1.9), P("crop-crate", 459, 510.8, "paintYellow", High, scale: 1.9));

            // Amusement Park. A cobbled fairground: a big wheel, a tent, balloons and popcorn.
            yield return Make("funfair", "Funfair", GroundKind.Cobble, "#fff6dc",
                Light("#fbf6f3", 1.15, "#d9d5d7", "#b2a8a8", "#776c6d"), AmbientKind.Confetti, 16,
                P("balloons", 26.3, 511.7, "paintRed", scale: 1.45), P("circus-tent", 67, 504.2, "paintRed"), P("popcorn-cart", 108.3, 510.5, "paintBlue", scale: 1.55),
                P("ferris-wheel", 314.1, 514.3, "paintBlue", scale: 1.3), P("balloons", 357.9, 511.7, "paintLilac", scale: 1.45), P("popcorn-cart", 396.4, 510.5, "coral", scale: 1.55),
                P("balloons", 46.2, 478.3, "teal", Medium, scale: 0.5), P("bench", 90.4, 470, "woodDark", Medium), P("star", 332.2, 480, "gold", Medium, scale: 0.7),
                P("balloons", 376.4, 478.3, "teal", Medium, scale: 0.5), P("balloons", 4.8, 140, "teal", Medium, 90, 0.8), P("bench", 413.2, 175, "woodDark", Medium, 90),
                P("star", 4.6, 255, "gold", Medium, 90, 0.95), P("balloons", 415.2, 290, "teal", Medium, 90, 0.8), P("bench", 6.8, 370, "woodDark", Medium, 90),
                P("star", 415.4, 405, "gold", Medium, 90, 0.95),
                P("ferris-wheel", -35, 170, "coral", High, scale: 1.6), P("circus-tent", -100, 215, "paintBlue", High, scale: 1.45), P("popcorn-cart", -41, 262, "paintRed", High, scale: 1.9),
                P("balloons", -98.5, 320, "paintYellow", High, scale: 1.9), P("circus-tent", -39.5, 352, "paintYellow", High, scale: 1.45), P("lamp", -97, 420, "metal", High, scale: 1.9),
                P("ferris-wheel", -38, 440, "paintLilac", High, scale: 1.6), P("ferris-wheel", -105, 510, "coral", High, scale: 1.6), P("circus-tent", -34.5, 502.5, "paintBlue", High, scale: 1.45),
                P("circus-tent", 459.5, 170, "paintYellow", High, scale: 1.45), P("ferris-wheel", 517, 215, "coral", High, scale: 1.6), P("balloons", 458, 262, "paintYellow", High, scale: 1.9),
                P("ferris-wheel", 523, 320, "paintLilac", High, scale: 1.6), P("popcorn-cart", 456.5, 352, "paintRed", High, scale: 1.9), P("lamp", 521.5, 420, "metal", High, scale: 1.9),
                P("circus-tent", 455, 440, "paintBlue", High, scale: 1.45), P("circus-tent", 522, 502.5, "paintYellow", High, scale: 1.45), P("ferris-wheel", 459, 512, "coral", High, scale: 1.6));

            // Boats. Open water, a sailboat, buoys and a lighthouse.
            yield return Make("harbour", "Harbour", GroundKind.Water, "#ffffff",
                Light("#f9f7f2", 1.15, "#d6d7d6", "#aeaba7", "#726f6c"), AmbientKind.None, 0,
                P("sailboat", 34.8, 513.8, "paintBlue", scale: 1.35), P("buoy", 80.2, 506.7, "paintRed", scale: 1.75), P("bollard", 113, 509, "graphite", scale: 1.75),
                P("anchor", 318.5, 509, "navy", scale: 1.75), P("lighthouse", 360.9, 511.7, "paintRed", scale: 1.1), P("buoy", 394.9, 509, "paintGreen", scale: 1.75),
                P("buoy", 46.2, 479.2, "paintYellow", Medium, scale: 0.7), P("bollard", 90.4, 474, "woodDark", Medium), P("buoy", 332.2, 479.2, "paintRed", Medium, scale: 0.7),
                P("buoy", 376.4, 479.2, "paintYellow", Medium, scale: 0.7), P("buoy", 4.8, 140, "paintYellow", Medium, scale: 0.75), P("bollard", 414.5, 175, "woodDark", Medium),
                P("buoy", 4.8, 255, "paintRed", Medium, scale: 0.75), P("buoy", 415.2, 290, "paintYellow", Medium, scale: 0.75), P("bollard", 5.5, 370, "woodDark", Medium),
                P("buoy", 415.2, 405, "paintRed", Medium, scale: 0.75),
                P("lighthouse", -35, 170, "paintRed", High, scale: 1.45), P("sailboat", -100, 215, "paintGreen", High, scale: 1.75), P("buoy", -41, 262, "coral", High, scale: 1.9),
                P("sailboat", -98.5, 320, "navy", High, scale: 1.75), P("anchor", -39.5, 352, "graphite", High, scale: 1.9), P("lighthouse", -97, 420, "teal", High, scale: 1.45),
                P("sailboat", -38, 440, "paintRed", High, scale: 1.75), P("lighthouse", -105, 510, "paintRed", High, scale: 1.45), P("sailboat", -34.5, 512, "paintGreen", High, scale: 1.75),
                P("anchor", 459.5, 170, "graphite", High, scale: 1.9), P("lighthouse", 517, 215, "paintRed", High, scale: 1.45), P("sailboat", 458, 262, "navy", High, scale: 1.75),
                P("sailboat", 523, 320, "paintRed", High, scale: 1.75), P("buoy", 456.5, 352, "coral", High, scale: 1.9), P("lighthouse", 521.5, 420, "teal", High, scale: 1.45),
                P("sailboat", 455, 440, "paintGreen", High, scale: 1.75), P("anchor", 522, 510, "graphite", High, scale: 1.9), P("lighthouse", 459, 511.9, "paintRed", High, scale: 1.45));

            // Aircraft. A mown airfield with little planes, windsocks and a hangar.
            yield return Make("airfield", "Airfield", GroundKind.Turf, "#f3f7ff",
                Light("#f9f7f2", 1.15, "#d6d7d6", "#aeaaa7", "#726f6c"), AmbientKind.None, 0,
                P("propeller-plane", 39.1, 503.8, "paintRed", scale: 1.25), P("windsock", 96.9, 508.3, "coneOrange", scale: 1.75), P("windsock", 312, 509, "coneOrange", scale: 1.75),
                P("propeller-plane", 358.7, 503, "paintBlue", scale: 1.25), P("flag", 399.2, 509, "paintRed", scale: 1.75),
                P("cone", 46.2, 470, "coneOrange", Medium), P("cone", 90.4, 470, "coneOrange", Medium), P("flag", 332.2, 479.5, "paintRed", Medium, scale: 0.8),
                P("cone", 376.4, 470, "coneOrange", Medium), P("cone", 7.3, 140, "coneOrange", Medium), P("cone", 412.7, 175, "coneOrange", Medium),
                P("flag", 6.8, 255, "paintRed", Medium, 90), P("cone", 412.7, 290, "coneOrange", Medium), P("cone", 7.3, 370, "coneOrange", Medium),
                P("flag", 413.2, 405, "paintRed", Medium, 90),
                P("hangar", -35, 170, "paintRed", High, scale: 1.5), P("propeller-plane", -100, 215, "paintYellow", High, scale: 1.35), P("control-tower", -41, 262, "paintBlue", High, scale: 1.55),
                P("hangar", -98.5, 320, "paintBlue", High, scale: 1.5), P("propeller-plane", -39.5, 352, "paintGreen", High, scale: 1.35), P("windsock", -97, 420, "coral", High, scale: 1.9),
                P("propeller-plane", -38, 440, "coral", High, scale: 1.35), P("hangar", -105, 505, "paintRed", High, scale: 1.5), P("propeller-plane", -34.5, 502.1, "paintYellow", High, scale: 1.35),
                P("propeller-plane", 459.5, 170, "paintGreen", High, scale: 1.35), P("hangar", 517, 215, "paintRed", High, scale: 1.5), P("hangar", 458, 262, "paintBlue", High, scale: 1.5),
                P("propeller-plane", 523, 320, "coral", High, scale: 1.35), P("control-tower", 456.5, 352, "paintBlue", High, scale: 1.55), P("windsock", 521.5, 420, "coral", High, scale: 1.9),
                P("propeller-plane", 455, 440, "paintYellow", High, scale: 1.35), P("propeller-plane", 522, 502.1, "paintGreen", High, scale: 1.35), P("hangar", 459, 505, "paintRed", High, scale: 1.5));

            // Land Vehicles. Ballast, a steam engine, sleepers and rails, signals and a bus.
            yield return Make("railway", "Railway", GroundKind.Gravel, "#f2f4fb",
                Light("#fcf5f0", 1.15, "#dcd5d2", "#b5a8a1", "#7c6c64"), AmbientKind.None, 0,
                P("rail-signal", 30.8, 515.7, "paintRed", scale: 1.7), P("steam-engine", 88.7, 509.9, "paintGreen", scale: 1.7), P("city-bus", 316.9, 509, "paintRed", scale: 1.45),
                P("road-barrier", 368, 503, "paintRed", scale: 1.45), P("rail-signal", 403.7, 509, "paintYellow", scale: 1.45),
                P("rail-track", 46.2, 470, "metal", Medium, scale: 0.55), P("cone", 90.4, 470, "coneOrange", Medium), P("rail-track", 332.2, 470, "metal", Medium, scale: 0.55),
                P("rail-track", 376.4, 470, "metal", Medium, scale: 0.55), P("rail-track", 4.6, 140, "metal", Medium, 90, 0.75), P("cone", 412.7, 175, "coneOrange", Medium),
                P("rail-track", 4.6, 255, "metal", Medium, 90, 0.75), P("rail-track", 415.4, 290, "metal", Medium, 90, 0.75), P("cone", 7.3, 370, "coneOrange", Medium),
                P("rail-track", 415.4, 405, "metal", Medium, 90, 0.75),
                P("steam-engine", -35, 170, "paintBlue", High, scale: 1.6), P("city-bus", -100, 215, "paintYellow", High, scale: 1.45), P("rail-track", -41, 262, "metal", High, scale: 1.25),
                P("house", -98.5, 320, "roofRed", High, scale: 1.45), P("steam-engine", -39.5, 352, "paintRed", High, scale: 1.6), P("rail-signal", -97, 420, "coral", High, scale: 1.9),
                P("school-bus", -38, 440, "gold", High, scale: 1.55), P("rail-track", -105, 510, "metal", High, scale: 1.25), P("steam-engine", -34.5, 512, "paintBlue", High, scale: 1.6),
                P("steam-engine", 459.5, 170, "paintRed", High, scale: 1.6), P("rail-track", 517, 215, "metal", High, scale: 1.25), P("rail-track", 458, 262, "metal", High, scale: 1.25),
                P("rail-signal", 523, 320, "coral", High, scale: 1.9), P("steam-engine", 456.5, 352, "paintBlue", High, scale: 1.6), P("house", 521.5, 420, "roofRed", High, scale: 1.45),
                P("school-bus", 455, 440, "gold", High, scale: 1.55), P("city-bus", 522, 510, "paintYellow", High, scale: 1.45), P("steam-engine", 459, 512, "paintRed", High, scale: 1.6));

            // Instruments. Sheet music underfoot, drums, notes, a stand and speakers.
            yield return Make("stage", "Stage", GroundKind.Staves, "#ffffff",
                Light("#fbf6f3", 1.15, "#d9d5d7", "#b2a8a8", "#776c6d"), AmbientKind.None, 0,
                P("drum", 28.6, 507.5, "paintRed", scale: 1.75), P("music-note", 72.5, 510.4, "paintBlue", scale: 1.55), P("speaker", 111.5, 511.2, "paintYellow", scale: 1.6),
                P("music-stand", 324.2, 509.7, "metal", scale: 1.55), P("grand-piano", 378.6, 506.7, "woodDark", scale: 1.2),
                P("music-note", 46.2, 478.4, "plum", Medium, scale: 0.55), P("drum", 90.4, 479.5, "paintBlue", Medium, scale: 0.75), P("music-note", 332.2, 478.4, "coral", Medium, scale: 0.55),
                P("music-note", 376.4, 478.4, "plum", Medium, scale: 0.55), P("music-note", 4.5, 140, "plum", Medium, scale: 0.5), P("drum", 415.2, 175, "paintBlue", Medium, scale: 0.5),
                P("music-note", 4.5, 255, "coral", Medium, scale: 0.5), P("music-note", 415.5, 290, "plum", Medium, scale: 0.5), P("drum", 4.8, 370, "paintBlue", Medium, scale: 0.5),
                P("music-note", 415.5, 405, "coral", Medium, scale: 0.5),
                P("grand-piano", -35, 170, "navy", High, scale: 1.7), P("speaker", -100, 215, "teal", High, scale: 1.9), P("drum", -41, 262, "paintGreen", High, scale: 1.9),
                P("music-stand", -98.5, 320, "gold", High, scale: 1.9), P("music-note", -39.5, 352, "rose", High, scale: 1.9), P("speaker", -97, 420, "coral", High, scale: 1.9),
                P("drum", -38, 440, "paintYellow", High, scale: 1.9), P("grand-piano", -105, 505.7, "navy", High, scale: 1.7), P("speaker", -34.5, 512, "teal", High, scale: 1.9),
                P("music-note", 459.5, 170, "rose", High, scale: 1.9), P("grand-piano", 517, 215, "navy", High, scale: 1.7), P("music-stand", 458, 262, "gold", High, scale: 1.9),
                P("drum", 523, 320, "paintYellow", High, scale: 1.9), P("drum", 456.5, 352, "paintGreen", High, scale: 1.9), P("speaker", 521.5, 420, "coral", High, scale: 1.9),
                P("speaker", 455, 440, "teal", High, scale: 1.9), P("music-note", 522, 510, "rose", High, scale: 1.9), P("grand-piano", 459, 505.7, "navy", High, scale: 1.7));

            // Sports. A striped pitch with balls, a goal, a hoop and a trophy.
            yield return Make("stadium", "Stadium", GroundKind.Turf, "#ffffff",
                Light("#f8f7f1", 1.15, "#d5d8d4", "#acaca4", "#707169"), AmbientKind.None, 0,
                P("football", 27.1, 509, "snow", scale: 1.75), P("trophy", 69.1, 509.4, "gold", scale: 1.75), P("basketball", 109.5, 509, "coneOrange", scale: 1.75),
                P("goal", 332, 509, "snow", scale: 1.75), P("basketball-hoop", 391.1, 512, "coral", scale: 1.25),
                P("basketball", 46.2, 478.3, "coneOrange", Medium), P("dumbbell", 90.4, 473.2, "paintBlue", Medium), P("football", 332.2, 479, "snow", Medium, scale: 0.9),
                P("flag", 376.4, 479.5, "paintYellow", Medium, scale: 0.8), P("basketball", 4.6, 140, "coneOrange", Medium, scale: 0.85), P("dumbbell", 414.6, 175, "paintBlue", Medium, 90),
                P("football", 4.6, 255, "snow", Medium, scale: 0.75), P("flag", 413.2, 290, "paintYellow", Medium, 90), P("basketball", 4.6, 370, "coneOrange", Medium, scale: 0.85),
                P("dumbbell", 414.6, 405, "paintBlue", Medium, 90),
                P("goal", -35, 170, "snow", High, scale: 1.5), P("trophy", -100, 215, "gold", High, scale: 1.9), P("basketball-hoop", -41, 262, "paintBlue", High, scale: 1.65),
                P("football", -98.5, 320, "snow", High, scale: 1.9), P("bench", -39.5, 352, "woodDark", High, scale: 1.9), P("dumbbell", -97, 420, "paintRed", High, scale: 1.9),
                P("goal", -38, 440, "snow", High, scale: 1.5), P("basketball", -105, 510, "coneOrange", High, scale: 1.9), P("goal", -34.5, 512, "snow", High, scale: 1.5),
                P("bench", 459.5, 170, "woodDark", High, scale: 1.9), P("basketball", 517, 215, "coneOrange", High, scale: 1.9), P("basketball-hoop", 458, 262, "paintBlue", High, scale: 1.65),
                P("dumbbell", 523, 320, "paintRed", High, scale: 1.9), P("goal", 456.5, 352, "snow", High, scale: 1.5), P("football", 521.5, 420, "snow", High, scale: 1.9),
                P("goal", 455, 440, "snow", High, scale: 1.5), P("trophy", 522, 510, "gold", High, scale: 1.9), P("bench", 459, 512, "woodDark", High, scale: 1.9));

            // New Year. Fresh snow, decorated trees, a snowman and presents.
            yield return Make("winter", "Winter", GroundKind.Snow, "#ffffff",
                Light("#fcf5f0", 1.15, "#dcd5d2", "#b5a8a2", "#7c6c65"), AmbientKind.Snow, 28,
                P("christmas-tree", 26.1, 509, "leafDark", scale: 1.1), P("present", 65.9, 505.3, "paintRed", scale: 1.75), P("candy-cane", 107.3, 512.9, "paintRed", scale: 1.75),
                P("snowman", 313.9, 511.2, "paintRed", scale: 1.3), P("present", 356.5, 505.3, "paintBlue", scale: 1.75), P("christmas-tree", 395.1, 509, "leaf", scale: 1.1),
                P("candy-cane", 46.2, 478.6, "paintRed", Medium, scale: 0.6), P("present", 90.4, 478.7, "gold", Medium, scale: 0.7), P("candy-cane", 332.2, 478.6, "paintGreen", Medium, scale: 0.6),
                P("candy-cane", 376.4, 478.6, "paintRed", Medium, scale: 0.6), P("candy-cane", 5.3, 140, "paintRed", Medium, 90), P("present", 415.2, 175, "gold", Medium, scale: 0.6),
                P("candy-cane", 5.3, 255, "paintGreen", Medium, 90), P("candy-cane", 414.7, 290, "paintRed", Medium, 90), P("present", 4.8, 370, "gold", Medium, scale: 0.6),
                P("candy-cane", 414.7, 405, "paintGreen", Medium, 90),
                P("christmas-tree", -35, 170, "leafDark", High, scale: 1.5), P("snowman", -100, 215, "paintGreen", High, scale: 1.75), P("sled", -41, 262, "paintRed", High, scale: 1.9),
                P("house", -98.5, 320, "roofRed", High, scale: 1.45), P("christmas-tree", -39.5, 352, "leaf", High, scale: 1.5), P("present", -97, 420, "paintLilac", High, scale: 1.9),
                P("pine", -38, 440, "leafDark", High, scale: 1.5), P("snowman", -105, 510, "paintBlue", High, scale: 1.75), P("christmas-tree", -34.5, 509.2, "leafDark", High, scale: 1.5),
                P("christmas-tree", 459.5, 170, "leaf", High, scale: 1.5), P("snowman", 517, 215, "paintBlue", High, scale: 1.75), P("sled", 458, 262, "paintRed", High, scale: 1.9),
                P("present", 523, 320, "paintLilac", High, scale: 1.9), P("christmas-tree", 456.5, 352, "leafDark", High, scale: 1.5), P("house", 521.5, 420, "roofRed", High, scale: 1.45),
                P("pine", 455, 440, "leafDark", High, scale: 1.5), P("snowman", 522, 510, "paintGreen", High, scale: 1.75), P("christmas-tree", 459, 509.2, "leaf", High, scale: 1.5));

            // Halloween. Moonlit cobbles, lanterns, graves, a ghost and bare trees.
            yield return Make("graveyard", "Graveyard", GroundKind.Cobble, "#ece2f6",
                Light("#fcf6ef", 1.15, "#dad6d0", "#b3a99f", "#796d61"), AmbientKind.Leaves, 14,
                P("jack-o-lantern", 27.8, 509, "pumpkin", scale: 1.75), P("tombstone", 67.5, 503, "stone", scale: 1.75), P("witch-hat", 107.2, 509, "plum", scale: 1.35),
                P("ghost", 311.8, 509, "snow", scale: 1.75), P("dead-tree", 352.7, 513.9, "bark", scale: 1.6), P("jack-o-lantern", 393.4, 509, "pumpkin", scale: 1.75),
                P("jack-o-lantern", 46.2, 479, "pumpkin", Medium, scale: 0.85), P("tombstone", 90.4, 478.9, "stoneDark", Medium, scale: 0.8), P("rock", 332.2, 472, "stoneDark", Medium),
                P("jack-o-lantern", 376.4, 479, "pumpkin", Medium, scale: 0.85), P("jack-o-lantern", 4.7, 140, "pumpkin", Medium, scale: 0.6), P("tombstone", 413.9, 175, "stoneDark", Medium, 90),
                P("rock", 4.7, 255, "stoneDark", Medium, scale: 0.85), P("jack-o-lantern", 415.3, 290, "pumpkin", Medium, scale: 0.6), P("tombstone", 6.1, 370, "stoneDark", Medium, 90),
                P("rock", 415.3, 405, "stoneDark", Medium, scale: 0.85),
                P("dead-tree", -35, 170, "cocoa", High, scale: 1.9), P("ghost", -100, 215, "snow", High, scale: 1.9), P("tombstone", -41, 262, "stone", High, scale: 1.9),
                P("witch-hat", -98.5, 320, "night", High, scale: 1.9), P("jack-o-lantern", -39.5, 352, "pumpkin", High, scale: 1.9), P("dead-tree", -97, 420, "bark", High, scale: 1.9),
                P("fence", -38, 440, "charcoal", High, scale: 1.8), P("tombstone", -105, 510, "stoneDark", High, scale: 1.9), P("dead-tree", -34.5, 512, "cocoa", High, scale: 1.9),
                P("jack-o-lantern", 459.5, 170, "pumpkin", High, scale: 1.9), P("tombstone", 517, 215, "stoneDark", High, scale: 1.9), P("tombstone", 458, 262, "stone", High, scale: 1.9),
                P("dead-tree", 523, 320, "bark", High, scale: 1.9), P("dead-tree", 456.5, 352, "cocoa", High, scale: 1.9), P("witch-hat", 521.5, 420, "night", High, scale: 1.9),
                P("fence", 455, 440, "charcoal", High, scale: 1.8), P("ghost", 522, 510, "snow", High, scale: 1.9), P("jack-o-lantern", 459, 512, "pumpkin", High, scale: 1.9));

            // Zoo. Zoo lawns with a giraffe, an elephant, palms and the gate.
            yield return Make("zoo", "Zoo", GroundKind.Grass, "#f8f0dc",
                Light("#fbf6ee", 1.15, "#dad6d0", "#b3a99f", "#796e61"), AmbientKind.Leaves, 10,
                P("giraffe", 23, 516.7, "sand", scale: 1.45), P("palm", 59.1, 507, "leaf", scale: 1.15), P("elephant", 103.6, 509, "stone", scale: 1.75),
                P("zoo-gate", 331.3, 509, "leaf", scale: 1.75), P("palm", 390.6, 507, "leafDark", scale: 1.15),
                P("bush", 46.2, 475, "leaf", Medium), P("rock", 90.4, 472, "stone", Medium), P("grass", 332.2, 470, "leafDark", Medium),
                P("stone", 376.4, 470, "stone", Medium), P("bush", 4.6, 140, "leaf", Medium, scale: 0.75), P("rock", 415.3, 175, "stone", Medium, scale: 0.85),
                P("grass", 6.3, 255, "leafDark", Medium), P("stone", 414.7, 290, "stone", Medium), P("bush", 4.6, 370, "leaf", Medium, scale: 0.75),
                P("rock", 415.3, 405, "stone", Medium, scale: 0.85),
                P("elephant", -35, 170, "stoneDark", High, scale: 1.85), P("palm", -100, 215, "leaf", High, scale: 1.65), P("giraffe", -41, 262, "sand", High, scale: 1.8),
                P("zoo-gate", -98.5, 320, "coral", High, scale: 1.5), P("palm", -39.5, 352, "leafLight", High, scale: 1.65), P("pond", -97, 420, "water", High, scale: 1.15),
                P("giraffe", -38, 440, "gold", High, scale: 1.8), P("elephant", -105, 510, "sky", High, scale: 1.85), P("elephant", -34.5, 512, "stoneDark", High, scale: 1.85),
                P("palm", 459.5, 170, "leafLight", High, scale: 1.65), P("elephant", 517, 215, "sky", High, scale: 1.85), P("giraffe", 458, 262, "sand", High, scale: 1.8),
                P("pond", 523, 320, "water", High, scale: 1.15), P("elephant", 456.5, 352, "stoneDark", High, scale: 1.85), P("zoo-gate", 521.5, 420, "coral", High, scale: 1.5),
                P("giraffe", 455, 440, "gold", High, scale: 1.8), P("palm", 522, 504.3, "leaf", High, scale: 1.65), P("palm", 459, 504.3, "leafLight", High, scale: 1.65));

            // Sky. Above the clouds: kites, balloons and a rainbow.
            yield return Make("sky-high", "Sky High", GroundKind.Clouds, "#ffffff",
                Light("#f9f7f2", 1.15, "#d5d7d6", "#adaba7", "#71706c"), AmbientKind.None, 0,
                P("cloud", 33.2, 509, "snow", scale: 1.75), P("hot-air-balloon", 77.1, 510.8, "paintRed", scale: 1.05), P("kite", 111.4, 516.2, "paintBlue", scale: 1.7),
                P("rainbow", 315.3, 509, "coral", scale: 1.35), P("hot-air-balloon", 356.4, 510.8, "paintYellow", scale: 1.05), P("cloud", 393.6, 509, "snow", scale: 1.35),
                P("cloud", 46.2, 475.8, "snow", Medium, scale: 0.75), P("kite", 90.4, 478.6, "coral", Medium, scale: 0.55), P("cloud", 332.2, 475.8, "snow", Medium, scale: 0.75),
                P("cloud", 376.4, 475.8, "snow", Medium, scale: 0.75), P("cloud", 4.6, 140, "snow", Medium, 90, 0.8), P("kite", 413.2, 175, "coral", Medium, 90),
                P("cloud", 4.6, 255, "snow", Medium, 90, 0.8), P("cloud", 415.4, 290, "snow", Medium, 90, 0.8), P("kite", 6.8, 370, "coral", Medium, 90),
                P("cloud", 415.4, 405, "snow", Medium, 90, 0.8),
                P("hot-air-balloon", -35, 170, "paintBlue", High, scale: 1.4), P("cloud", -100, 215, "snow", High, scale: 1.75), P("rainbow", -41, 262, "coral", High, scale: 1.5),
                P("kite", -98.5, 320, "paintGreen", High, scale: 1.9), P("hot-air-balloon", -39.5, 352, "paintLilac", High, scale: 1.4), P("cloud", -97, 420, "snow", High, scale: 1.75),
                P("hot-air-balloon", -38, 440, "coral", High, scale: 1.4), P("hot-air-balloon", -105, 509.3, "paintBlue", High, scale: 1.4), P("cloud", -34.5, 512, "snow", High, scale: 1.75),
                P("hot-air-balloon", 459.5, 170, "paintLilac", High, scale: 1.4), P("hot-air-balloon", 517, 215, "paintBlue", High, scale: 1.4), P("kite", 458, 262, "paintGreen", High, scale: 1.9),
                P("hot-air-balloon", 523, 320, "coral", High, scale: 1.4), P("rainbow", 456.5, 352, "coral", High, scale: 1.5), P("cloud", 521.5, 420, "snow", High, scale: 1.75),
                P("cloud", 455, 440, "snow", High, scale: 1.75), P("hot-air-balloon", 522, 509.3, "paintLilac", High, scale: 1.4), P("hot-air-balloon", 459, 509.3, "paintBlue", High, scale: 1.4));

            // Robots. Tread plates, robots, gears and a control panel.
            yield return Make("robot-lab", "Robot Lab", GroundKind.Metal, "#ffffff",
                Light("#faf6f1", 1.15, "#d8d6d4", "#b0aaa4", "#756e69"), AmbientKind.None, 0,
                P("robot", 20.6, 514.1, "paintBlue", scale: 1.45), P("gear", 59, 503, "gold", scale: 1.75), P("robot-dog", 106, 509, "coral", scale: 1.75),
                P("gear", 311.4, 509, "teal", scale: 1.75), P("control-panel", 357.2, 509.7, "paintGreen", scale: 1.7), P("robot", 398.3, 514.1, "paintYellow", scale: 1.45),
                P("gear", 46.2, 479, "coral", Medium, scale: 0.75), P("battery", 90.4, 479.6, "paintGreen", Medium, scale: 0.75), P("gear", 332.2, 479, "metal", Medium, scale: 0.75),
                P("toolbox", 376.4, 476.2, "paintBlue", Medium, scale: 0.9), P("gear", 6.3, 140, "coral", Medium, 90), P("battery", 415.3, 175, "paintGreen", Medium, scale: 0.9),
                P("gear", 6.3, 255, "metal", Medium, 90), P("toolbox", 415.3, 290, "paintBlue", Medium, 90, 0.85), P("gear", 6.3, 370, "coral", Medium, 90),
                P("battery", 415.3, 405, "paintGreen", Medium, scale: 0.9),
                P("robot", -35, 170, "coral", High, scale: 1.85), P("control-panel", -100, 215, "navy", High, scale: 1.9), P("gear", -41, 262, "paintBlue", High, scale: 1.9),
                P("robot-dog", -98.5, 320, "teal", High, scale: 1.9), P("robot", -39.5, 352, "paintLilac", High, scale: 1.85), P("battery", -97, 420, "gold", High, scale: 1.9),
                P("gear", -38, 440, "gold", High, scale: 1.9), P("robot", -105, 510, "mint", High, scale: 1.85), P("robot", -34.5, 512, "coral", High, scale: 1.85),
                P("robot", 459.5, 170, "paintLilac", High, scale: 1.85), P("robot", 517, 215, "mint", High, scale: 1.85), P("gear", 458, 262, "paintBlue", High, scale: 1.9),
                P("battery", 523, 320, "gold", High, scale: 1.9), P("robot", 456.5, 352, "coral", High, scale: 1.85), P("robot-dog", 521.5, 420, "teal", High, scale: 1.9),
                P("gear", 455, 440, "gold", High, scale: 1.9), P("control-panel", 522, 510, "navy", High, scale: 1.9), P("robot", 459, 512, "paintLilac", High, scale: 1.85));

            // Dinosaurs. Rippled sand, dinosaurs, a nest, ferns and a volcano.
            yield return Make("jurassic", "Jurassic", GroundKind.Sand, "#ffffff",
                Light("#faf7ef", 1.15, "#d7d7d1", "#afaba0", "#747063"), AmbientKind.Dust, 12,
                P("fern", 22.9, 508.1, "leaf", scale: 1.5), P("dinosaur", 70.9, 509.5, "paintGreen", scale: 1.5), P("dino-egg", 115.5, 509, "petalYellow", scale: 1.5),
                P("volcano", 308.8, 509, "cocoa", scale: 0.8), P("bones", 348, 503, "petalWhite", scale: 1.75), P("fern", 391.7, 505.3, "leafDark", scale: 1.75),
                P("bones", 46.2, 470.9, "petalWhite", Medium), P("rock", 90.4, 472, "stone", Medium), P("dino-egg", 332.2, 479.4, "mint", Medium, scale: 0.8),
                P("bones", 376.4, 470.9, "petalWhite", Medium), P("bones", 5.3, 140, "petalWhite", Medium, 90), P("rock", 415.3, 175, "stone", Medium, scale: 0.85),
                P("dino-egg", 4.8, 255, "mint", Medium, scale: 0.55), P("fern", 415.8, 290, "leaf", Medium, scale: 0.5), P("bones", 5.3, 370, "petalWhite", Medium, 90),
                P("rock", 415.3, 405, "stone", Medium, scale: 0.85),
                P("volcano", -35, 170, "cocoa", High, scale: 1.2), P("dinosaur", -100, 215, "coral", High, scale: 1.55), P("palm", -41, 262, "leaf", High, scale: 1.65),
                P("dino-egg", -98.5, 320, "petalPink", High, scale: 1.9), P("dinosaur", -39.5, 352, "plum", High, scale: 1.55), P("fern", -97, 420, "leaf", High, scale: 1.9),
                P("dinosaur", -38, 440, "teal", High, scale: 1.55), P("palm", -105, 504.3, "leafDark", High, scale: 1.65), P("volcano", -34.5, 502.2, "cocoa", High, scale: 1.2),
                P("dinosaur", 459.5, 170, "plum", High, scale: 1.55), P("palm", 517, 215, "leafDark", High, scale: 1.65), P("palm", 458, 262, "leaf", High, scale: 1.65),
                P("fern", 523, 320, "leaf", High, scale: 1.9), P("volcano", 456.5, 352, "cocoa", High, scale: 1.2), P("dino-egg", 521.5, 420, "petalPink", High, scale: 1.9),
                P("dinosaur", 455, 440, "teal", High, scale: 1.55), P("dinosaur", 522, 510, "coral", High, scale: 1.55), P("dinosaur", 459, 512, "plum", High, scale: 1.55));

            // Weather. Rain rings on wet ground, umbrellas, clouds and wind gauges.
            yield return Make("weather-station", "Weather Station", GroundKind.Rain, "#ffffff",
                Light("#fbf6ee", 1.15, "#dad6cf", "#b3aa9e", "#786e61"), AmbientKind.None, 0,
                P("umbrella", 24.2, 508.2, "paintRed", scale: 1.1), P("anemometer", 64, 505.4, "teal", scale: 1.3), P("rain-cloud", 107.2, 510.1, "snow", scale: 1.45),
                P("wind-vane", 311.7, 512.5, "coral", scale: 1.6), P("umbrella", 354.1, 504.5, "paintYellow", scale: 1.1), P("sun-model", 394.9, 511.5, "gold", scale: 1.45),
                P("cloud", 46.2, 475.8, "snow", Medium, scale: 0.75), P("cloud", 90.4, 475.8, "snow", Medium, scale: 0.75), P("cloud", 332.2, 475.8, "snow", Medium, scale: 0.75),
                P("cloud", 376.4, 475.8, "snow", Medium, scale: 0.75), P("cloud", 4.6, 140, "snow", Medium, 90, 0.8), P("cloud", 415.4, 175, "snow", Medium, 90, 0.8),
                P("cloud", 4.6, 255, "snow", Medium, 90, 0.8), P("cloud", 415.4, 290, "snow", Medium, 90, 0.8), P("cloud", 4.6, 370, "snow", Medium, 90, 0.8),
                P("cloud", 415.4, 405, "snow", Medium, 90, 0.8),
                P("rain-cloud", -35, 170, "snow", High, scale: 1.9), P("umbrella", -100, 215, "coral", High, scale: 1.5), P("wind-vane", -41, 262, "paintBlue", High, scale: 1.9),
                P("sun-model", -98.5, 320, "gold", High, scale: 1.9), P("cloud", -39.5, 352, "snow", High, scale: 1.75), P("anemometer", -97, 420, "coral", High, scale: 1.9),
                P("radar-dish", -38, 440, "sky", High, scale: 1.9), P("umbrella", -105, 502.2, "teal", High, scale: 1.5), P("rain-cloud", -34.5, 509.8, "snow", High, scale: 1.9),
                P("cloud", 459.5, 170, "snow", High, scale: 1.75), P("umbrella", 517, 215, "teal", High, scale: 1.5), P("wind-vane", 458, 262, "paintBlue", High, scale: 1.9),
                P("anemometer", 523, 320, "coral", High, scale: 1.9), P("rain-cloud", 456.5, 352, "snow", High, scale: 1.9), P("sun-model", 521.5, 420, "gold", High, scale: 1.9),
                P("radar-dish", 455, 440, "sky", High, scale: 1.9), P("umbrella", 522, 502.2, "coral", High, scale: 1.5), P("cloud", 459, 512, "snow", High, scale: 1.75));

            // Continents. A map with coasts and contours, a globe, pins and signposts.
            yield return Make("atlas", "Atlas", GroundKind.Map, "#ffffff",
                Light("#f9f7f2", 1.15, "#d6d7d6", "#aeaaa7", "#726f6c"), AmbientKind.None, 0,
                P("globe", 25.7, 509, "paintBlue", scale: 1.4), P("map-pin", 60.8, 510.4, "paintRed", scale: 1.5), P("compass-rose", 102.7, 505.8, "coral", scale: 1.75),
                P("signpost", 318.9, 514, "paintRed", scale: 1.7), P("map-pin", 362.3, 510.4, "paintYellow", scale: 1.5), P("globe", 395.9, 509, "sky", scale: 1.4),
                P("map-pin", 46.2, 479, "paintGreen", Medium, scale: 0.55), P("compass-rose", 90.4, 475.7, "paintBlue", Medium), P("map-pin", 332.2, 479, "coral", Medium, scale: 0.55),
                P("map-pin", 376.4, 479, "paintGreen", Medium, scale: 0.55), P("map-pin", 4.6, 140, "paintGreen", Medium, scale: 0.75), P("compass-rose", 415.7, 175, "paintBlue", Medium, scale: 0.5),
                P("map-pin", 4.6, 255, "coral", Medium, scale: 0.75), P("map-pin", 415.4, 290, "paintGreen", Medium, scale: 0.75), P("compass-rose", 4.3, 370, "paintBlue", Medium, scale: 0.5),
                P("map-pin", 415.4, 405, "coral", Medium, scale: 0.75),
                P("globe", -35, 170, "water", High, scale: 1.9), P("signpost", -100, 215, "paintGreen", High, scale: 1.9), P("suitcase", -41, 262, "woodDark", High, scale: 1.9),
                P("compass-rose", -98.5, 320, "gold", High, scale: 1.9), P("map-pin", -39.5, 352, "rose", High, scale: 1.9), P("sailboat", -97, 420, "paintRed", High, scale: 1.75),
                P("globe", -38, 440, "teal", High, scale: 1.9), P("pyramid", -105, 502.5, "sand", High, scale: 1.8), P("globe", -34.5, 507.9, "water", High, scale: 1.9),
                P("map-pin", 459.5, 170, "rose", High, scale: 1.9), P("pyramid", 517, 215, "sand", High, scale: 1.8), P("suitcase", 458, 262, "woodDark", High, scale: 1.9),
                P("sailboat", 523, 320, "paintRed", High, scale: 1.75), P("globe", 456.5, 352, "water", High, scale: 1.9), P("compass-rose", 521.5, 420, "gold", High, scale: 1.9),
                P("globe", 455, 440, "teal", High, scale: 1.9), P("signpost", 522, 510, "paintGreen", High, scale: 1.9), P("map-pin", 459, 510.8, "rose", High, scale: 1.9));

            // Clocks. A parquet floor, clocks of all kinds and an hourglass.
            yield return Make("clock-shop", "Clock Shop", GroundKind.Parquet, "#ffffff",
                Light("#fcf6ef", 1.15, "#dbd5d1", "#b5a8a1", "#7b6c64"), AmbientKind.None, 0,
                P("alarm-clock", 31.8, 509, "paintRed", scale: 1.75), P("grandfather-clock", 71.9, 514.4, "woodDark", scale: 1.25), P("hourglass", 107.6, 511.4, "gold", scale: 1.6),
                P("gear", 316.2, 509, "gold", scale: 1.75), P("alarm-clock", 362, 508, "teal", scale: 1.75), P("grandfather-clock", 398.3, 514.4, "brick", scale: 1.25),
                P("gear", 46.2, 479, "metal", Medium, scale: 0.75), P("alarm-clock", 90.4, 479.8, "paintYellow", Medium, scale: 0.7), P("gear", 332.2, 479, "coral", Medium, scale: 0.75),
                P("gear", 376.4, 479, "metal", Medium, scale: 0.75), P("gear", 6.3, 140, "metal", Medium, 90), P("alarm-clock", 414.1, 175, "paintYellow", Medium, 90),
                P("gear", 6.3, 255, "coral", Medium, 90), P("gear", 413.7, 290, "metal", Medium, 90), P("alarm-clock", 5.9, 370, "paintYellow", Medium, 90),
                P("gear", 413.7, 405, "coral", Medium, 90),
                P("grandfather-clock", -35, 170, "cocoa", High, scale: 1.6), P("hourglass", -100, 215, "woodDark", High, scale: 1.9), P("alarm-clock", -41, 262, "paintBlue", High, scale: 1.9),
                P("gear", -98.5, 320, "gold", High, scale: 1.9), P("grandfather-clock", -39.5, 352, "woodDark", High, scale: 1.6), P("alarm-clock", -97, 420, "paintLilac", High, scale: 1.9),
                P("hourglass", -38, 440, "teal", High, scale: 1.9), P("grandfather-clock", -105, 510, "cocoa", High, scale: 1.6), P("hourglass", -34.5, 511.7, "woodDark", High, scale: 1.9),
                P("grandfather-clock", 459.5, 170, "woodDark", High, scale: 1.6), P("grandfather-clock", 517, 215, "cocoa", High, scale: 1.6), P("gear", 458, 262, "gold", High, scale: 1.9),
                P("hourglass", 523, 320, "teal", High, scale: 1.9), P("alarm-clock", 456.5, 352, "paintBlue", High, scale: 1.9), P("alarm-clock", 521.5, 420, "paintLilac", High, scale: 1.9),
                P("hourglass", 455, 440, "woodDark", High, scale: 1.9), P("grandfather-clock", 522, 510, "woodDark", High, scale: 1.6), P("grandfather-clock", 459, 512, "cocoa", High, scale: 1.6));

            // Professions. A tiled hall with the things people work with.
            yield return Make("job-fair", "Job Fair", GroundKind.Tiles, "#f3f0fb",
                Light("#f9f6f2", 1.15, "#d7d6d6", "#afaaa6", "#736f6b"), AmbientKind.None, 0,
                P("chef-hat", 25.5, 509, "sky", scale: 1.6), P("hard-hat", 67.4, 503, "paintYellow", scale: 1.75), P("easel", 109.5, 511.3, "woodDark", scale: 1.6),
                P("briefcase", 308.2, 509, "woodDark", scale: 1.7), P("anvil", 352.8, 503, "graphite", scale: 1.7), P("hard-hat", 397.2, 507.1, "coral", scale: 1.7),
                P("toolbox", 46.2, 476.2, "paintRed", Medium, scale: 0.9), P("briefcase", 90.4, 479.5, "brick", Medium), P("brush", 332.2, 470, "woodLight", Medium, scale: 0.9),
                P("hard-hat", 376.4, 479.9, "paintBlue", Medium, scale: 0.9), P("hard-hat", 4.8, 140, "paintBlue", Medium, scale: 0.5), P("toolbox", 415.3, 175, "paintRed", Medium, 90, 0.85),
                P("briefcase", 6.4, 255, "brick", Medium, 90), P("brush", 412.2, 290, "woodLight", Medium, 90), P("hard-hat", 4.8, 370, "paintBlue", Medium, scale: 0.5),
                P("toolbox", 415.3, 405, "paintRed", Medium, 90, 0.85),
                P("easel", -35, 170, "woodDark", High, scale: 1.9), P("briefcase", -100, 215, "cocoa", High, scale: 1.9), P("chef-hat", -41, 262, "paintRed", High, scale: 1.9),
                P("first-aid-kit", -98.5, 320, "paintRed", High, scale: 1.9), P("toolbox", -39.5, 352, "paintGreen", High, scale: 1.9), P("anvil", -97, 420, "graphite", High, scale: 1.9),
                P("music-stand", -38, 440, "metal", High, scale: 1.9), P("microscope", -105, 508.4, "paintBlue", High, scale: 1.85), P("easel", -34.5, 512, "woodDark", High, scale: 1.9),
                P("toolbox", 459.5, 170, "paintGreen", High, scale: 1.9), P("microscope", 517, 215, "paintBlue", High, scale: 1.85), P("chef-hat", 458, 262, "paintRed", High, scale: 1.9),
                P("anvil", 523, 320, "graphite", High, scale: 1.9), P("easel", 456.5, 352, "woodDark", High, scale: 1.9), P("first-aid-kit", 521.5, 420, "paintRed", High, scale: 1.9),
                P("music-stand", 455, 440, "metal", High, scale: 1.9), P("briefcase", 522, 510, "cocoa", High, scale: 1.9), P("toolbox", 459, 512, "paintGreen", High, scale: 1.9));

            // Energy. A green hill with wind turbines, solar panels and batteries.
            yield return Make("power-park", "Power Park", GroundKind.Grass, "#e8f7ee",
                Light("#f9f7f0", 1.15, "#d5d8d3", "#adaca3", "#707166"), AmbientKind.None, 0,
                P("wind-turbine", 24.4, 515.7, "snow", scale: 1.25), P("battery", 57.7, 504.3, "paintGreen", scale: 1.75), P("solar-panel", 100.8, 509, "navy", scale: 1.75),
                P("pylon", 316.5, 519.3, "metal", scale: 1.75), P("wind-turbine", 361.8, 515.7, "snow", scale: 1.25), P("battery", 397.7, 509, "paintYellow", scale: 1.75),
                P("battery", 46.2, 479.6, "coral", Medium, scale: 0.75), P("bush", 90.4, 475, "leaf", Medium), P("battery", 332.2, 479.6, "teal", Medium, scale: 0.75),
                P("battery", 376.4, 479.6, "coral", Medium, scale: 0.75), P("battery", 4.7, 140, "coral", Medium, scale: 0.9), P("bush", 415.4, 175, "leaf", Medium, scale: 0.75),
                P("battery", 4.7, 255, "teal", Medium, scale: 0.9), P("battery", 415.3, 290, "coral", Medium, scale: 0.9), P("bush", 4.6, 370, "leaf", Medium, scale: 0.75),
                P("battery", 415.3, 405, "teal", Medium, scale: 0.9),
                P("wind-turbine", -35, 170, "snow", High, scale: 1.55), P("solar-panel", -100, 215, "paintBlue", High, scale: 1.9), P("pylon", -41, 262, "metal", High, scale: 1.9),
                P("battery", -98.5, 320, "paintGreen", High, scale: 1.9), P("wind-turbine", -39.5, 352, "snow", High, scale: 1.55), P("tree", -97, 420, "leaf", High, scale: 1.55),
                P("solar-panel", -38, 440, "navy", High, scale: 1.9), P("pylon", -105, 510, "graphite", High, scale: 1.9), P("wind-turbine", -34.5, 512, "snow", High, scale: 1.55),
                P("wind-turbine", 459.5, 170, "snow", High, scale: 1.55), P("pylon", 517, 215, "graphite", High, scale: 1.9), P("pylon", 458, 262, "metal", High, scale: 1.9),
                P("tree", 523, 320, "leaf", High, scale: 1.55), P("wind-turbine", 456.5, 352, "snow", High, scale: 1.55), P("battery", 521.5, 420, "paintGreen", High, scale: 1.9),
                P("solar-panel", 455, 440, "navy", High, scale: 1.9), P("solar-panel", 522, 510, "paintBlue", High, scale: 1.9), P("wind-turbine", 459, 512, "snow", High, scale: 1.55));

            // Buildings. City slabs, towers, a fort, shops and street trees.
            yield return Make("old-town", "Old Town", GroundKind.Concrete, "#fffaf0",
                Light("#fbf6f0", 1.15, "#d9d6d2", "#b1aaa2", "#776e66"), AmbientKind.None, 0,
                P("skyscraper", 21.9, 511.1, "paintBlue", scale: 1.05), P("tree", 53.2, 510.4, "leaf", scale: 1.15), P("fort", 98.8, 510.1, "stone", scale: 1.3),
                P("shop", 318.8, 509, "paintRed", scale: 1.3), P("skyscraper", 361.6, 511.1, "coral", scale: 1.05), P("tree", 395.3, 510.4, "leafLight", scale: 1.15),
                P("bench", 46.2, 470, "woodDark", Medium), P("hydrant", 90.4, 470, "paintRed", Medium), P("bush", 332.2, 475, "leaf", Medium),
                P("bench", 376.4, 470, "woodDark", Medium), P("bench", 6.8, 140, "woodDark", Medium, 90), P("hydrant", 412.7, 175, "paintRed", Medium),
                P("bush", 4.6, 255, "leaf", Medium, scale: 0.75), P("bench", 413.2, 290, "woodDark", Medium, 90), P("hydrant", 7.3, 370, "paintRed", Medium),
                P("bush", 415.4, 405, "leaf", Medium, scale: 0.75),
                P("fort", -35, 170, "stoneDark", High, scale: 1.4), P("skyscraper", -100, 215, "teal", High, scale: 1.4), P("shop", -41, 262, "paintGreen", High, scale: 1.8),
                P("house", -98.5, 320, "roofRed", High, scale: 1.45), P("skyscraper", -39.5, 352, "paintLilac", High, scale: 1.4), P("shop", -97, 420, "paintYellow", High, scale: 1.8),
                P("house", -38, 440, "roofBlue", High, scale: 1.45), P("skyscraper", -105, 510, "sand", High, scale: 1.4), P("fort", -34.5, 512, "stoneDark", High, scale: 1.4),
                P("skyscraper", 459.5, 170, "paintLilac", High, scale: 1.4), P("skyscraper", 517, 215, "sand", High, scale: 1.4), P("shop", 458, 262, "paintGreen", High, scale: 1.8),
                P("shop", 523, 320, "paintYellow", High, scale: 1.8), P("fort", 456.5, 352, "stoneDark", High, scale: 1.4), P("house", 521.5, 420, "roofRed", High, scale: 1.45),
                P("house", 455, 440, "roofBlue", High, scale: 1.45), P("skyscraper", 522, 510, "teal", High, scale: 1.4), P("skyscraper", 459, 512, "paintLilac", High, scale: 1.4));

            // Retro. Seventies stripes, an arcade machine, a tape and an old TV.
            yield return Make("arcade", "Arcade", GroundKind.Stripes, "#ffffff",
                Light("#fcf6ef", 1.15, "#dbd5d0", "#b4a99f", "#7a6d62"), AmbientKind.None, 0,
                P("arcade-cabinet", 17.6, 510.5, "paintBlue", scale: 1.3), P("cassette", 54.3, 503, "paintYellow", scale: 1.75), P("boombox", 104.2, 509, "coral", scale: 1.75),
                P("old-tv", 312.6, 510.9, "woodLight", scale: 1.5), P("arcade-cabinet", 349.6, 510.5, "rose", scale: 1.3), P("cassette", 389.5, 509, "teal", scale: 1.75),
                P("cassette", 46.2, 477.1, "paintRed", Medium), P("dice", 90.4, 478.3, "paintGreen", Medium), P("cassette", 332.2, 477.1, "paintLilac", Medium),
                P("cassette", 376.4, 477.1, "paintRed", Medium), P("cassette", 7.7, 140, "paintRed", Medium, 90), P("dice", 415.3, 175, "paintGreen", Medium, scale: 0.85),
                P("cassette", 7.7, 255, "paintLilac", Medium, 90), P("cassette", 412.3, 290, "paintRed", Medium, 90), P("dice", 4.7, 370, "paintGreen", Medium, scale: 0.85),
                P("cassette", 412.3, 405, "paintLilac", Medium, 90),
                P("old-tv", -35, 170, "coral", High, scale: 1.9), P("arcade-cabinet", -100, 215, "paintGreen", High, scale: 1.75), P("boombox", -41, 262, "teal", High, scale: 1.9),
                P("cassette", -98.5, 320, "gold", High, scale: 1.9), P("arcade-cabinet", -39.5, 352, "plum", High, scale: 1.75), P("old-tv", -97, 420, "paintBlue", High, scale: 1.9),
                P("boombox", -38, 440, "paintRed", High, scale: 1.9), P("old-tv", -105, 510, "coral", High, scale: 1.9), P("arcade-cabinet", -34.5, 511.3, "paintGreen", High, scale: 1.75),
                P("arcade-cabinet", 459.5, 170, "plum", High, scale: 1.75), P("old-tv", 517, 215, "coral", High, scale: 1.9), P("cassette", 458, 262, "gold", High, scale: 1.9),
                P("boombox", 523, 320, "paintRed", High, scale: 1.9), P("boombox", 456.5, 352, "teal", High, scale: 1.9), P("old-tv", 521.5, 420, "paintBlue", High, scale: 1.9),
                P("arcade-cabinet", 455, 440, "paintGreen", High, scale: 1.75), P("arcade-cabinet", 522, 510, "plum", High, scale: 1.75), P("old-tv", 459, 511.6, "coral", High, scale: 1.9));

            // Spacecraft. A lit hangar deck with a shuttle, a satellite, a capsule and a saucer.
            yield return Make("hangar-bay", "Hangar Bay", GroundKind.Panels, "#ffffff",
                Light("#faf6f2", 1.15, "#d8d6d6", "#b0a9a7", "#756e6c"), AmbientKind.None, 0,
                P("space-capsule", 38.6, 509, "coral", scale: 1.4), P("space-shuttle", 93.7, 512.1, "paintBlue", scale: 1.25), P("satellite", 319.6, 509, "navy", scale: 1.55),
                P("battery", 362, 503, "coral", scale: 1.55), P("ufo", 394.9, 505.8, "teal", scale: 1.35),
                P("fuel-tank", 46.2, 478.5, "paintYellow", Medium, scale: 0.8), P("battery", 90.4, 479.6, "sky", Medium, scale: 0.75), P("fuel-tank", 332.2, 478.5, "coral", Medium, scale: 0.8),
                P("gear", 376.4, 479, "metal", Medium, scale: 0.75), P("fuel-tank", 4.7, 140, "paintYellow", Medium, 90, 0.8), P("battery", 415.3, 175, "sky", Medium, scale: 0.9),
                P("fuel-tank", 4.7, 255, "coral", Medium, 90, 0.8), P("gear", 413.7, 290, "metal", Medium, 90), P("fuel-tank", 4.7, 370, "paintYellow", Medium, 90, 0.8),
                P("battery", 415.3, 405, "sky", Medium, scale: 0.9),
                P("space-shuttle", -35, 170, "coral", High, scale: 1.65), P("ufo", -100, 215, "paintLilac", High, scale: 1.6), P("fuel-tank", -41, 262, "gold", High, scale: 1.85),
                P("satellite", -98.5, 320, "paintBlue", High, scale: 1.45), P("space-capsule", -39.5, 352, "teal", High, scale: 1.9), P("space-shuttle", -97, 420, "gold", High, scale: 1.65),
                P("control-panel", -38, 440, "navy", High, scale: 1.9), P("ufo", -105, 502.3, "paintGreen", High, scale: 1.6), P("space-shuttle", -34.5, 512, "coral", High, scale: 1.65),
                P("space-capsule", 459.5, 170, "teal", High, scale: 1.9), P("ufo", 517, 215, "paintGreen", High, scale: 1.6), P("fuel-tank", 458, 262, "gold", High, scale: 1.85),
                P("space-shuttle", 523, 320, "gold", High, scale: 1.65), P("space-shuttle", 456.5, 352, "coral", High, scale: 1.65), P("satellite", 521.5, 420, "paintBlue", High, scale: 1.45),
                P("control-panel", 455, 440, "navy", High, scale: 1.9), P("ufo", 522, 502.3, "paintLilac", High, scale: 1.6), P("space-capsule", 459, 505.1, "teal", High, scale: 1.9));

            // Emojis. Polka dots, smiling faces, hearts, stars and speech bubbles.
            yield return Make("emoji-square", "Emoji Square", GroundKind.Dots, "#ffffff",
                Light("#fbf6ee", 1.15, "#dad6cf", "#b2aa9e", "#786e60"), AmbientKind.Confetti, 14,
                P("smiley", 22.4, 509, "paintYellow", scale: 1.55), P("heart", 61.8, 504.5, "paintRed", scale: 1.75), P("star", 106.9, 509, "gold", scale: 1.75),
                P("speech-bubble", 317.9, 509, "paintBlue", scale: 1.5), P("smiley", 364, 504, "paintYellow", scale: 1.5), P("heart", 398.6, 509, "paintLilac", scale: 1.5),
                P("star", 46.2, 480, "coral", Medium, scale: 0.7), P("smiley", 90.4, 479.7, "paintYellow", Medium, scale: 0.65), P("heart", 332.2, 479.7, "paintGreen", Medium, scale: 0.75),
                P("star", 376.4, 480, "coral", Medium, scale: 0.7), P("star", 4.6, 140, "coral", Medium, 90, 0.95), P("smiley", 415.4, 175, "paintYellow", Medium, scale: 0.55),
                P("heart", 4.8, 255, "paintGreen", Medium, 90), P("star", 415.4, 290, "coral", Medium, 90, 0.95), P("smiley", 4.6, 370, "paintYellow", Medium, scale: 0.55),
                P("heart", 415.2, 405, "paintGreen", Medium, 90),
                P("smiley", -35, 170, "paintYellow", High, scale: 1.9), P("speech-bubble", -100, 215, "paintGreen", High, scale: 1.5), P("star", -41, 262, "gold", High, scale: 1.9),
                P("heart", -98.5, 320, "rose", High, scale: 1.9), P("smiley", -39.5, 352, "gold", High, scale: 1.9), P("speech-bubble", -97, 420, "paintLilac", High, scale: 1.5),
                P("star", -38, 440, "paintBlue", High, scale: 1.9), P("heart", -105, 510, "paintRed", High, scale: 1.9), P("smiley", -34.5, 506.4, "paintYellow", High, scale: 1.9),
                P("smiley", 459.5, 170, "gold", High, scale: 1.9), P("heart", 517, 215, "paintRed", High, scale: 1.9), P("star", 458, 262, "gold", High, scale: 1.9),
                P("speech-bubble", 523, 320, "paintLilac", High, scale: 1.5), P("smiley", 456.5, 352, "paintYellow", High, scale: 1.9), P("heart", 521.5, 420, "rose", High, scale: 1.9),
                P("star", 455, 440, "paintBlue", High, scale: 1.9), P("speech-bubble", 522, 510, "paintGreen", High, scale: 1.5), P("smiley", 459, 506.4, "gold", High, scale: 1.9));

            // Architecture. Marble slabs, columns, an arch, an obelisk and a temple.
            yield return Make("ancient-ruins", "Ancient Ruins", GroundKind.Marble, "#fff8e8",
                Light("#fbf6ef", 1.15, "#dad6d1", "#b2a9a0", "#786e63"), AmbientKind.Dust, 10,
                P("column", 29.4, 511.8, "wallCream", scale: 1.4), P("broken-column", 68.4, 503, "wallCream", scale: 1.75), P("obelisk", 106.4, 513.6, "sand", scale: 1.3),
                P("stone-arch", 320.9, 514, "wallCream", scale: 1.6), P("column", 364.4, 511.8, "wallCream", scale: 1.4), P("broken-column", 396, 509, "stone", scale: 1.75),
                P("broken-column", 46.2, 479.6, "sand", Medium, scale: 0.9), P("stone", 90.4, 470, "stone", Medium), P("rock", 332.2, 472, "wallCream", Medium),
                P("bush", 376.4, 475, "leaf", Medium), P("broken-column", 4.7, 140, "sand", Medium, scale: 0.85), P("stone", 414.7, 175, "stone", Medium),
                P("rock", 4.7, 255, "wallCream", Medium, scale: 0.85), P("bush", 415.4, 290, "leaf", Medium, scale: 0.75), P("broken-column", 4.7, 370, "sand", Medium, scale: 0.85),
                P("stone", 414.7, 405, "stone", Medium),
                P("temple", -35, 170, "wallCream", High, scale: 1.4), P("column", -100, 215, "snow", High, scale: 1.85), P("stone-arch", -41, 262, "sand", High, scale: 1.9),
                P("obelisk", -98.5, 320, "coral", High, scale: 1.7), P("temple", -39.5, 352, "coral", High, scale: 1.4), P("pine", -97, 420, "leafDark", High, scale: 1.5),
                P("broken-column", -38, 440, "stone", High, scale: 1.9), P("column", -105, 510, "sand", High, scale: 1.85), P("temple", -34.5, 508.2, "wallCream", High, scale: 1.4),
                P("temple", 459.5, 170, "coral", High, scale: 1.4), P("column", 517, 215, "sand", High, scale: 1.85), P("stone-arch", 458, 262, "sand", High, scale: 1.9),
                P("pine", 523, 320, "leafDark", High, scale: 1.5), P("temple", 456.5, 352, "wallCream", High, scale: 1.4), P("obelisk", 521.5, 420, "coral", High, scale: 1.7),
                P("broken-column", 455, 440, "stone", High, scale: 1.9), P("column", 522, 510, "snow", High, scale: 1.85), P("temple", 459, 508.2, "coral", High, scale: 1.4));

            // Toys. Foam mats, a teddy, stacking rings, a top and a rocking horse.
            yield return Make("playroom", "Playroom", GroundKind.Foam, "#ffffff",
                Light("#fcf5f2", 1.15, "#dbd4d7", "#b4a7a7", "#7a6b6d"), AmbientKind.None, 0,
                P("teddy-bear", 31, 510.4, "woodLight", scale: 1.6), P("ring-stack", 73.5, 509.9, "gold", scale: 1.65), P("block", 109.9, 509, "paintBlue", scale: 1.75),
                P("spinning-top", 308.1, 509, "paintRed", scale: 1.65), P("rocking-horse", 356.9, 510.8, "sand", scale: 1.75), P("block", 401.3, 509, "paintYellow", scale: 1.75),
                P("block", 46.2, 475, "paintGreen", Medium), P("spinning-top", 90.4, 479.7, "paintBlue", Medium, scale: 0.65), P("block", 332.2, 475, "paintRed", Medium),
                P("ring-stack", 376.4, 478.7, "gold", Medium, scale: 0.6), P("block", 4.8, 140, "paintGreen", Medium), P("spinning-top", 415.4, 175, "paintBlue", Medium, scale: 0.65),
                P("block", 4.8, 255, "paintRed", Medium), P("ring-stack", 415.4, 290, "gold", Medium, scale: 0.7), P("block", 4.8, 370, "paintGreen", Medium),
                P("spinning-top", 415.4, 405, "paintBlue", Medium, scale: 0.65),
                P("rocking-horse", -35, 170, "woodLight", High, scale: 1.75), P("teddy-bear", -100, 215, "petalPink", High, scale: 1.9), P("ring-stack", -41, 262, "gold", High, scale: 1.9),
                P("block", -98.5, 320, "paintLilac", High, scale: 1.9), P("steam-engine", -39.5, 352, "paintRed", High, scale: 1.6), P("spinning-top", -97, 420, "teal", High, scale: 1.9),
                P("teddy-bear", -38, 440, "sand", High, scale: 1.9), P("robot", -105, 510, "paintBlue", High, scale: 1.85), P("rocking-horse", -34.5, 512, "woodLight", High, scale: 1.75),
                P("steam-engine", 459.5, 170, "paintRed", High, scale: 1.6), P("robot", 517, 215, "paintBlue", High, scale: 1.85), P("ring-stack", 458, 262, "gold", High, scale: 1.9),
                P("spinning-top", 523, 320, "teal", High, scale: 1.9), P("rocking-horse", 456.5, 352, "woodLight", High, scale: 1.75), P("block", 521.5, 420, "paintLilac", High, scale: 1.9),
                P("teddy-bear", 455, 440, "sand", High, scale: 1.9), P("teddy-bear", 522, 510, "petalPink", High, scale: 1.9), P("steam-engine", 459, 512, "paintRed", High, scale: 1.6));

            // Communication. Radio waves underfoot, a phone booth, a mailbox and a mast.
            yield return Make("signal-street", "Signal Street", GroundKind.Waves, "#ffffff",
                Light("#f8f7f1", 1.15, "#d4d8d5", "#abaca5", "#6f716a"), AmbientKind.None, 0,
                P("phone-booth", 24, 511.1, "paintRed", scale: 1.3), P("mailbox", 55.6, 508.7, "paintBlue", scale: 1.55), P("telephone", 99, 509, "paintYellow", scale: 1.75),
                P("radio-tower", 310.1, 516.8, "paintRed", scale: 1.35), P("telephone", 355.8, 503, "teal", scale: 1.75), P("mailbox", 398.3, 509, "coral", scale: 1.55),
                P("telephone", 46.2, 479.4, "paintLilac", Medium, scale: 0.85), P("speech-bubble", 90.4, 475.8, "sky", Medium, scale: 0.65), P("mailbox", 332.2, 479.4, "paintGreen", Medium, scale: 0.6),
                P("telephone", 376.4, 479.4, "paintLilac", Medium, scale: 0.85), P("telephone", 4.7, 140, "paintLilac", Medium, 90, 0.75), P("speech-bubble", 413.1, 175, "sky", Medium, 90),
                P("mailbox", 4.6, 255, "paintGreen", Medium, scale: 0.95), P("telephone", 415.3, 290, "paintLilac", Medium, 90, 0.75), P("speech-bubble", 7, 370, "sky", Medium, 90),
                P("mailbox", 415.4, 405, "paintGreen", Medium, scale: 0.95),
                P("radio-tower", -35, 170, "paintBlue", High, scale: 1.65), P("phone-booth", -100, 215, "coral", High, scale: 1.75), P("radar-dish", -41, 262, "teal", High, scale: 1.9),
                P("mailbox", -98.5, 320, "gold", High, scale: 1.9), P("speech-bubble", -39.5, 352, "paintYellow", High, scale: 1.5), P("telephone", -97, 420, "rose", High, scale: 1.9),
                P("phone-booth", -38, 440, "paintRed", High, scale: 1.75), P("radio-tower", -105, 510, "coral", High, scale: 1.65), P("radio-tower", -34.5, 512, "paintBlue", High, scale: 1.65),
                P("speech-bubble", 459.5, 170, "paintYellow", High, scale: 1.5), P("radio-tower", 517, 215, "coral", High, scale: 1.65), P("radar-dish", 458, 262, "teal", High, scale: 1.9),
                P("telephone", 523, 320, "rose", High, scale: 1.9), P("radio-tower", 456.5, 352, "paintBlue", High, scale: 1.65), P("mailbox", 521.5, 420, "gold", High, scale: 1.9),
                P("phone-booth", 455, 440, "paintRed", High, scale: 1.75), P("phone-booth", 522, 510, "coral", High, scale: 1.75), P("speech-bubble", 459, 512, "paintYellow", High, scale: 1.5));

            // Computers. A circuit board, screens, chips, a keyboard and servers.
            yield return Make("circuit-board", "Circuit Board", GroundKind.Circuit, "#ffffff",
                Light("#faf7ee", 1.15, "#d7d7cf", "#afab9e", "#747060"), AmbientKind.None, 0,
                P("monitor", 30.4, 509, "sky", scale: 1.75), P("microchip", 79.9, 503, "charcoal", scale: 1.75), P("server-rack", 117, 512.7, "lime", scale: 1.35),
                P("keyboard", 324.1, 509, "coral", scale: 1.75), P("server-rack", 373.5, 512.7, "sky", scale: 1.35), P("computer-mouse", 401.9, 509, "snow", scale: 1.75),
                P("computer-mouse", 46.2, 473.2, "paintRed", Medium), P("computer-mouse", 90.4, 473.2, "paintBlue", Medium), P("computer-mouse", 332.2, 473.2, "paintRed", Medium),
                P("microchip", 376.4, 477.1, "charcoal", Medium), P("computer-mouse", 5.8, 140, "paintRed", Medium), P("microchip", 415.9, 175, "charcoal", Medium, scale: 0.5),
                P("computer-mouse", 5.8, 255, "paintBlue", Medium), P("computer-mouse", 414.2, 290, "paintRed", Medium), P("microchip", 4.1, 370, "charcoal", Medium, scale: 0.5),
                P("computer-mouse", 414.2, 405, "paintBlue", Medium),
                P("server-rack", -35, 170, "gold", High, scale: 1.75), P("monitor", -100, 215, "mint", High, scale: 1.9), P("microchip", -41, 262, "charcoal", High, scale: 1.9),
                P("keyboard", -98.5, 320, "teal", High, scale: 1.65), P("server-rack", -39.5, 352, "coral", High, scale: 1.75), P("monitor", -97, 420, "paintLilac", High, scale: 1.9),
                P("keyboard", -38, 440, "paintBlue", High, scale: 1.65), P("robot", -105, 510, "paintGreen", High, scale: 1.85), P("server-rack", -34.5, 512, "gold", High, scale: 1.75),
                P("server-rack", 459.5, 170, "coral", High, scale: 1.75), P("robot", 517, 215, "paintGreen", High, scale: 1.85), P("microchip", 458, 262, "charcoal", High, scale: 1.9),
                P("monitor", 523, 320, "paintLilac", High, scale: 1.9), P("server-rack", 456.5, 352, "gold", High, scale: 1.75), P("keyboard", 521.5, 420, "teal", High, scale: 1.65),
                P("keyboard", 455, 440, "paintBlue", High, scale: 1.65), P("monitor", 522, 510, "mint", High, scale: 1.9), P("server-rack", 459, 512, "coral", High, scale: 1.75));

            // Kitchenware. A checkered floor, pots, a kettle, a rolling pin and a stove.
            yield return Make("kitchen", "Kitchen", GroundKind.Checker, "#ffffff",
                Light("#fbf6ee", 1.15, "#dad6cf", "#b2aa9e", "#786e60"), AmbientKind.None, 0,
                P("cooking-pot", 32.3, 509, "paintRed", scale: 1.75), P("kettle", 81.8, 508.6, "paintBlue", scale: 1.7), P("salt-shaker", 117.1, 509, "charcoal", scale: 1.75),
                P("stove", 306.4, 509, "paintGreen", scale: 1.4), P("rolling-pin", 350.3, 503, "paintRed", scale: 1.4), P("cooking-pot", 396.3, 509, "teal", scale: 1.4),
                P("salt-shaker", 46.2, 479.5, "paintRed", Medium, scale: 0.95), P("mug", 90.4, 476, "paintYellow", Medium), P("jar", 332.2, 473, "paintGreen", Medium),
                P("mug", 376.4, 476, "paintBlue", Medium), P("salt-shaker", 5.6, 140, "paintRed", Medium), P("mug", 415.2, 175, "paintYellow", Medium),
                P("jar", 5.8, 255, "paintGreen", Medium), P("mug", 415.2, 290, "paintBlue", Medium), P("salt-shaker", 5.6, 370, "paintRed", Medium),
                P("mug", 415.2, 405, "paintYellow", Medium),
                P("stove", -35, 170, "coral", High, scale: 1.9), P("kettle", -100, 215, "paintYellow", High, scale: 1.9), P("cooking-pot", -41, 262, "paintGreen", High, scale: 1.9),
                P("chef-hat", -98.5, 320, "paintRed", High, scale: 1.9), P("jar", -39.5, 352, "paintRed", High, scale: 1.9), P("stove", -97, 420, "paintBlue", High, scale: 1.9),
                P("rolling-pin", -38, 440, "woodDark", High, scale: 1.6), P("kettle", -105, 509.8, "coral", High, scale: 1.9), P("stove", -34.5, 508, "coral", High, scale: 1.9),
                P("jar", 459.5, 170, "paintRed", High, scale: 1.9), P("kettle", 517, 215, "coral", High, scale: 1.9), P("cooking-pot", 458, 262, "paintGreen", High, scale: 1.9),
                P("stove", 523, 320, "paintBlue", High, scale: 1.9), P("stove", 456.5, 352, "coral", High, scale: 1.9), P("chef-hat", 521.5, 420, "paintRed", High, scale: 1.9),
                P("rolling-pin", 455, 440, "woodDark", High, scale: 1.6), P("kettle", 522, 509.8, "paintYellow", High, scale: 1.9), P("jar", 459, 512, "paintRed", High, scale: 1.9));

            // Garden Tools. A brick yard, a watering can, a wheelbarrow and pots.
            yield return Make("potting-yard", "Potting Yard", GroundKind.Brick, "#ffffff",
                Light("#faf7ef", 1.15, "#d8d7d0", "#b0ab9f", "#757062"), AmbientKind.Leaves, 12,
                P("watering-can", 36.4, 509, "paintGreen", scale: 1.75), P("potted-plant", 85.6, 505.2, "leaf", scale: 1.75), P("shovel", 116.7, 512.3, "gold", scale: 1.75),
                P("wheelbarrow", 314.7, 509, "paintRed", scale: 1.45), P("potted-plant", 354.9, 503, "leafDark", scale: 1.45), P("watering-can", 392.7, 509, "paintBlue", scale: 1.45),
                P("potted-plant", 46.2, 479.9, "leafLight", Medium, scale: 0.75), P("shovel", 90.4, 480, "coral", Medium, scale: 0.65), P("potted-plant", 332.2, 479.9, "leaf", Medium, scale: 0.75),
                P("potted-plant", 376.4, 479.9, "leafLight", Medium, scale: 0.75), P("potted-plant", 4.7, 140, "leafLight", Medium, scale: 0.65), P("shovel", 414.7, 175, "coral", Medium),
                P("potted-plant", 4.7, 255, "leaf", Medium, scale: 0.65), P("potted-plant", 415.3, 290, "leafLight", Medium, scale: 0.65), P("shovel", 5.3, 370, "coral", Medium),
                P("potted-plant", 415.3, 405, "leaf", Medium, scale: 0.65),
                P("wheelbarrow", -35, 170, "paintBlue", High, scale: 1.6), P("watering-can", -100, 215, "coral", High, scale: 1.8), P("hedge", -41, 262, "leafDark", High, scale: 1.8),
                P("potted-plant", -98.5, 320, "leaf", High, scale: 1.9), P("glasshouse", -39.5, 352, "snow", High, scale: 1.65), P("shovel", -97, 420, "gold", High, scale: 1.9),
                P("wheelbarrow", -38, 440, "paintGreen", High, scale: 1.6), P("flowerbed", -105, 510, "petalPink", High, scale: 1.9), P("wheelbarrow", -34.5, 512, "paintBlue", High, scale: 1.6),
                P("glasshouse", 459.5, 170, "snow", High, scale: 1.65), P("flowerbed", 517, 215, "petalPink", High, scale: 1.9), P("hedge", 458, 262, "leafDark", High, scale: 1.8),
                P("shovel", 523, 320, "gold", High, scale: 1.9), P("wheelbarrow", 456.5, 352, "paintBlue", High, scale: 1.6), P("potted-plant", 521.5, 420, "leaf", High, scale: 1.9),
                P("wheelbarrow", 455, 440, "paintGreen", High, scale: 1.6), P("watering-can", 522, 510, "coral", High, scale: 1.8), P("glasshouse", 459, 506.9, "snow", High, scale: 1.65));

            // Flowers. A meadow in bloom: tulips, sunflowers, daisies and a hive.
            yield return Make("meadow", "Meadow", GroundKind.Meadow, "#ffffff",
                Light("#fcf5f1", 1.15, "#dcd4d4", "#b5a7a4", "#7c6b68"), AmbientKind.Petals, 20,
                P("tulip", 25.5, 509, "paintRed", scale: 1.75), P("sunflower", 65.4, 517.7, "paintYellow", scale: 1.7), P("daisy", 107.4, 509, "petalWhite", scale: 1.75),
                P("daisy", 311.5, 509, "petalPink", scale: 1.75), P("beehive", 354.6, 508.6, "gold", scale: 1.55), P("tulip", 395.6, 509, "petalLilac", scale: 1.75),
                P("daisy", 46.2, 478.8, "petalWhite", Medium), P("tulip", 90.4, 479, "petalYellow", Medium, scale: 0.75), P("flower", 332.2, 470, "petalPink", Medium),
                P("daisy", 376.4, 478.8, "petalLilac", Medium), P("daisy", 8.7, 140, "petalWhite", Medium, 90), P("tulip", 414.6, 175, "petalYellow", Medium),
                P("flower", 6.8, 255, "petalPink", Medium), P("daisy", 411.3, 290, "petalLilac", Medium, 90), P("daisy", 8.7, 370, "petalWhite", Medium, 90),
                P("tulip", 414.6, 405, "petalYellow", Medium),
                P("sunflower", -35, 170, "gold", High, scale: 1.9), P("tulip", -100, 215, "rose", High, scale: 1.9), P("flowerbed", -41, 262, "petalLilac", High, scale: 1.9),
                P("beehive", -98.5, 320, "gold", High, scale: 1.9), P("sunflower", -39.5, 352, "paintYellow", High, scale: 1.9), P("tulip", -97, 420, "coral", High, scale: 1.9),
                P("flowerbed", -38, 440, "petalYellow", High, scale: 1.9), P("daisy", -105, 510, "petalPink", High, scale: 1.9), P("sunflower", -34.5, 512, "gold", High, scale: 1.9),
                P("sunflower", 459.5, 170, "paintYellow", High, scale: 1.9), P("daisy", 517, 215, "petalPink", High, scale: 1.9), P("flowerbed", 458, 262, "petalLilac", High, scale: 1.9),
                P("tulip", 523, 320, "coral", High, scale: 1.9), P("sunflower", 456.5, 352, "gold", High, scale: 1.9), P("beehive", 521.5, 420, "gold", High, scale: 1.9),
                P("flowerbed", 455, 440, "petalYellow", High, scale: 1.9), P("tulip", 522, 510, "rose", High, scale: 1.9), P("sunflower", 459, 512, "paintYellow", High, scale: 1.9));

            // Plants. A greenhouse bench with a monstera, cacti and bonsai.
            yield return Make("greenhouse", "Greenhouse", GroundKind.Wood, "#eef8e8",
                Light("#f9f7f0", 1.15, "#d5d8d3", "#adaca2", "#707166"), AmbientKind.Leaves, 8,
                P("monstera", 28.5, 512.9, "leafDark", scale: 1.55), P("cactus", 70.4, 512.8, "leaf", scale: 1.7), P("bonsai", 109.4, 510.7, "leaf", scale: 1.65),
                P("cactus", 306.1, 512.8, "teal", scale: 1.7), P("bonsai", 345.1, 510.7, "leafDark", scale: 1.65), P("monstera", 391.5, 512.9, "leaf", scale: 1.55),
                P("cactus", 46.2, 479.1, "leafLight", Medium, scale: 0.6), P("potted-plant", 90.4, 479.9, "leaf", Medium, scale: 0.75), P("cactus", 332.2, 479.1, "chalk", Medium, scale: 0.6),
                P("cactus", 376.4, 479.1, "leafLight", Medium, scale: 0.6), P("cactus", 4.7, 140, "leafLight", Medium, scale: 0.6), P("potted-plant", 415.3, 175, "leaf", Medium, scale: 0.65),
                P("cactus", 4.7, 255, "chalk", Medium, scale: 0.6), P("cactus", 415.3, 290, "leafLight", Medium, scale: 0.6), P("potted-plant", 4.7, 370, "leaf", Medium, scale: 0.65),
                P("cactus", 415.3, 405, "chalk", Medium, scale: 0.6),
                P("glasshouse", -35, 170, "snow", High, scale: 1.65), P("monstera", -100, 215, "leafDark", High, scale: 1.9), P("bonsai", -41, 262, "leaf", High, scale: 1.9),
                P("cactus", -98.5, 320, "leaf", High, scale: 1.9), P("monstera", -39.5, 352, "chalk", High, scale: 1.9), P("potted-plant", -97, 420, "leafLight", High, scale: 1.9),
                P("glasshouse", -38, 440, "snow", High, scale: 1.65), P("bonsai", -105, 510, "petalPink", High, scale: 1.9), P("glasshouse", -34.5, 506.9, "snow", High, scale: 1.65),
                P("monstera", 459.5, 170, "chalk", High, scale: 1.9), P("bonsai", 517, 215, "petalPink", High, scale: 1.9), P("bonsai", 458, 262, "leaf", High, scale: 1.9),
                P("potted-plant", 523, 320, "leafLight", High, scale: 1.9), P("glasshouse", 456.5, 352, "snow", High, scale: 1.65), P("cactus", 521.5, 420, "leaf", High, scale: 1.9),
                P("glasshouse", 455, 440, "snow", High, scale: 1.65), P("monstera", 522, 510, "leafDark", High, scale: 1.9), P("monstera", 459, 512, "chalk", High, scale: 1.9));

            // Gifts. Wrapping paper, presents, bows and gift bags.
            yield return Make("gift-wrap", "Gift Wrap", GroundKind.Candy, "#ffffff",
                Light("#fcf5f2", 1.15, "#dcd4d6", "#b5a7a6", "#7b6a6b"), AmbientKind.Confetti, 12,
                P("gift-bag", 22.2, 509, "paintBlue", scale: 1.75), P("ribbon-bow", 65.4, 503, "paintRed", scale: 1.75), P("present", 110.7, 509, "paintLilac", scale: 1.75),
                P("ribbon-bow", 316.6, 509, "gold", scale: 1.75), P("gift-bag", 359.9, 505.6, "paintGreen", scale: 1.75), P("present", 395.7, 509, "coral", scale: 1.75),
                P("present", 46.2, 478.7, "teal", Medium, scale: 0.7), P("ribbon-bow", 90.4, 474.8, "paintBlue", Medium, scale: 0.95), P("present", 332.2, 478.7, "paintYellow", Medium, scale: 0.7),
                P("present", 376.4, 478.7, "teal", Medium, scale: 0.7), P("present", 4.8, 140, "teal", Medium, scale: 0.6), P("ribbon-bow", 413.1, 175, "paintBlue", Medium, 90),
                P("present", 4.8, 255, "paintYellow", Medium, scale: 0.6), P("present", 415.2, 290, "teal", Medium, scale: 0.6), P("ribbon-bow", 6.9, 370, "paintBlue", Medium, 90),
                P("present", 415.2, 405, "paintYellow", Medium, scale: 0.6),
                P("present", -35, 170, "paintRed", High, scale: 1.9), P("gift-bag", -100, 215, "rose", High, scale: 1.9), P("ribbon-bow", -41, 262, "plum", High, scale: 1.9),
                P("present", -98.5, 320, "paintBlue", High, scale: 1.9), P("gift-bag", -39.5, 352, "gold", High, scale: 1.9), P("teddy-bear", -97, 420, "woodLight", High, scale: 1.9),
                P("present", -38, 440, "mint", High, scale: 1.9), P("gift-bag", -105, 510, "paintLilac", High, scale: 1.9), P("present", -34.5, 509, "paintRed", High, scale: 1.9),
                P("gift-bag", 459.5, 170, "gold", High, scale: 1.9), P("gift-bag", 517, 215, "paintLilac", High, scale: 1.9), P("ribbon-bow", 458, 262, "plum", High, scale: 1.9),
                P("teddy-bear", 523, 320, "woodLight", High, scale: 1.9), P("present", 456.5, 352, "paintRed", High, scale: 1.9), P("present", 521.5, 420, "paintBlue", High, scale: 1.9),
                P("present", 455, 440, "mint", High, scale: 1.9), P("gift-bag", 522, 510, "rose", High, scale: 1.9), P("gift-bag", 459, 512, "gold", High, scale: 1.9));

            // Cells. Living tissue up close, a microscope, dishes and cell models.
            yield return Make("microscope-slide", "Microscope Slide", GroundKind.Cells, "#ffffff",
                Light("#fcf5f0", 1.15, "#dcd4d3", "#b5a7a3", "#7c6b66"), AmbientKind.Bubbles, 14,
                P("cell-model", 29.8, 505.8, "petalPink", scale: 1.75), P("microscope", 69.4, 509.9, "paintBlue", scale: 1.35), P("virus", 107.1, 509, "paintGreen", scale: 1.75),
                P("petri-dish", 306.6, 509, "plum", scale: 1.75), P("cell-model", 348.3, 503, "coral", scale: 1.75), P("virus", 394.1, 509, "paintLilac", scale: 1.75),
                P("virus", 46.2, 478.6, "coral", Medium, scale: 0.65), P("petri-dish", 90.4, 472, "rose", Medium), P("virus", 332.2, 478.6, "teal", Medium, scale: 0.65),
                P("virus", 376.4, 478.6, "coral", Medium, scale: 0.65), P("virus", 4.4, 140, "coral", Medium, scale: 0.5), P("petri-dish", 415.3, 175, "rose", Medium, scale: 0.6),
                P("virus", 4.4, 255, "teal", Medium, scale: 0.5), P("virus", 415.6, 290, "coral", Medium, scale: 0.5), P("petri-dish", 4.7, 370, "rose", Medium, scale: 0.6),
                P("virus", 415.6, 405, "teal", Medium, scale: 0.5),
                P("microscope", -35, 170, "coral", High, scale: 1.85), P("cell-model", -100, 215, "petalLilac", High, scale: 1.9), P("petri-dish", -41, 262, "teal", High, scale: 1.9),
                P("virus", -98.5, 320, "gold", High, scale: 1.9), P("microscope", -39.5, 352, "paintGreen", High, scale: 1.85), P("cell-model", -97, 420, "petalPink", High, scale: 1.9),
                P("test-tubes", -38, 440, "woodLight", High, scale: 1.9), P("petri-dish", -105, 508.9, "coral", High, scale: 1.9), P("microscope", -34.5, 508.4, "coral", High, scale: 1.85),
                P("microscope", 459.5, 170, "paintGreen", High, scale: 1.85), P("petri-dish", 517, 215, "coral", High, scale: 1.9), P("petri-dish", 458, 262, "teal", High, scale: 1.9),
                P("cell-model", 523, 320, "petalPink", High, scale: 1.9), P("microscope", 456.5, 352, "coral", High, scale: 1.85), P("virus", 521.5, 420, "gold", High, scale: 1.9),
                P("test-tubes", 455, 440, "woodLight", High, scale: 1.9), P("cell-model", 522, 504.1, "petalLilac", High, scale: 1.9), P("microscope", 459, 508.4, "paintGreen", High, scale: 1.85));

            // Organs. Rosy tiles with models of a heart, a brain, a bone and a torso.
            yield return Make("anatomy-room", "Anatomy Room", GroundKind.Hex, "#ffeef0",
                Light("#fcf6f1", 1.15, "#dbd5d4", "#b4a8a4", "#7a6c68"), AmbientKind.None, 0,
                P("heart-organ", 27.2, 511.7, "paintRed", scale: 1.6), P("bone", 64.8, 510.2, "petalWhite", scale: 1.75), P("brain", 105.1, 509, "rose", scale: 1.75),
                P("anatomy-torso", 314.9, 514.5, "skin", scale: 1.45), P("bone", 355.1, 510.2, "petalWhite", scale: 1.75), P("heart-organ", 392.7, 511.7, "rose", scale: 1.6),
                P("bone", 46.2, 479.2, "petalWhite", Medium, scale: 0.65), P("jar", 90.4, 473, "rose", Medium), P("bone", 332.2, 479.2, "petalWhite", Medium, scale: 0.65),
                P("bone", 376.4, 479.2, "petalWhite", Medium, scale: 0.65), P("bone", 4.6, 140, "petalWhite", Medium, scale: 0.8), P("jar", 414.2, 175, "rose", Medium),
                P("bone", 4.6, 255, "petalWhite", Medium, scale: 0.8), P("bone", 415.4, 290, "petalWhite", Medium, scale: 0.8), P("jar", 5.8, 370, "rose", Medium),
                P("bone", 415.4, 405, "petalWhite", Medium, scale: 0.8),
                P("anatomy-torso", -35, 170, "skin", High, scale: 1.85), P("brain", -100, 215, "rose", High, scale: 1.9), P("heart-organ", -41, 262, "paintRed", High, scale: 1.9),
                P("bone", -98.5, 320, "petalWhite", High, scale: 1.9), P("microscope", -39.5, 352, "teal", High, scale: 1.85), P("anatomy-torso", -97, 420, "skin", High, scale: 1.85),
                P("brain", -38, 440, "petalPink", High, scale: 1.9), P("heart-organ", -105, 510, "coral", High, scale: 1.9), P("anatomy-torso", -34.5, 512, "skin", High, scale: 1.85),
                P("microscope", 459.5, 170, "teal", High, scale: 1.85), P("heart-organ", 517, 215, "coral", High, scale: 1.9), P("heart-organ", 458, 262, "paintRed", High, scale: 1.9),
                P("anatomy-torso", 523, 320, "skin", High, scale: 1.85), P("anatomy-torso", 456.5, 352, "skin", High, scale: 1.85), P("bone", 521.5, 420, "petalWhite", High, scale: 1.9),
                P("brain", 455, 440, "petalPink", High, scale: 1.9), P("brain", 522, 508.4, "rose", High, scale: 1.9), P("microscope", 459, 508.4, "teal", High, scale: 1.85));

            // Hospital. Mint tiles, an ambulance, a first aid kit, a bed and a drip.
            yield return Make("hospital-ward", "Hospital Ward", GroundKind.Tiles, "#eafaf4",
                Light("#f9f7f1", 1.15, "#d5d8d4", "#adaca4", "#707168"), AmbientKind.None, 0,
                P("first-aid-kit", 23.3, 509, "coral", scale: 1.75), P("ambulance", 74.5, 508.3, "paintRed", scale: 1.75), P("drip-stand", 118.7, 512.2, "rose", scale: 1.5),
                P("hospital-bed", 319.9, 509, "teal", scale: 1.75), P("drip-stand", 364.2, 512.2, "paintBlue", scale: 1.5), P("first-aid-kit", 396.9, 509, "paintGreen", scale: 1.75),
                P("first-aid-kit", 46.2, 479.9, "paintRed", Medium, scale: 0.9), P("jar", 90.4, 473, "paintBlue", Medium), P("mug", 332.2, 476, "mint", Medium),
                P("first-aid-kit", 376.4, 479.9, "paintRed", Medium, scale: 0.9), P("first-aid-kit", 5.4, 140, "paintRed", Medium, 90), P("jar", 414.2, 175, "paintBlue", Medium),
                P("mug", 4.8, 255, "mint", Medium), P("first-aid-kit", 414.6, 290, "paintRed", Medium, 90), P("jar", 5.8, 370, "paintBlue", Medium),
                P("mug", 415.2, 405, "mint", Medium),
                P("ambulance", -35, 170, "paintBlue", High, scale: 1.6), P("hospital-bed", -100, 215, "sky", High, scale: 1.6), P("drip-stand", -41, 262, "rose", High, scale: 1.9),
                P("first-aid-kit", -98.5, 320, "coral", High, scale: 1.9), P("hospital-bed", -39.5, 352, "mint", High, scale: 1.6), P("ambulance", -97, 420, "paintRed", High, scale: 1.6),
                P("drip-stand", -38, 440, "gold", High, scale: 1.9), P("armchair", -105, 510, "teal", High, scale: 1.9), P("ambulance", -34.5, 512, "paintBlue", High, scale: 1.6),
                P("hospital-bed", 459.5, 170, "mint", High, scale: 1.6), P("armchair", 517, 215, "teal", High, scale: 1.9), P("drip-stand", 458, 262, "rose", High, scale: 1.9),
                P("ambulance", 523, 320, "paintRed", High, scale: 1.6), P("ambulance", 456.5, 352, "paintBlue", High, scale: 1.6), P("first-aid-kit", 521.5, 420, "coral", High, scale: 1.9),
                P("drip-stand", 455, 440, "gold", High, scale: 1.9), P("hospital-bed", 522, 510, "sky", High, scale: 1.6), P("hospital-bed", 459, 512, "mint", High, scale: 1.6));

            // School. A notebook page, a school bus, a backpack and an apple.
            yield return Make("classroom", "Classroom", GroundKind.Lined, "#ffffff",
                Light("#fcf6ef", 1.15, "#dbd5d0", "#b4a9a0", "#7a6d62"), AmbientKind.None, 0,
                P("backpack", 31.2, 509.3, "paintRed", scale: 1.75), P("school-bus", 91.5, 504.8, "gold", scale: 1.75), P("chalkboard", 319.1, 512.6, "chalk", scale: 1.65),
                P("apple", 363.7, 503, "paintRed", scale: 1.65), P("backpack", 397.1, 509, "paintBlue", scale: 1.65),
                P("apple", 46.2, 479.6, "paintGreen", Medium, scale: 0.85), P("pencil", 90.4, 470, "paintYellow", Medium, scale: 0.7), P("eraser", 332.2, 470, "eraserPink", Medium),
                P("apple", 376.4, 479.6, "paintRed", Medium, scale: 0.85), P("apple", 4.6, 140, "paintGreen", Medium, scale: 0.75), P("pencil", 412.2, 175, "paintYellow", Medium, 90),
                P("eraser", 6.3, 255, "eraserPink", Medium, 90), P("apple", 415.4, 290, "paintRed", Medium, scale: 0.75), P("apple", 4.6, 370, "paintGreen", Medium, scale: 0.75),
                P("pencil", 412.2, 405, "paintYellow", Medium, 90),
                P("school-bus", -35, 170, "gold", High, scale: 1.55), P("chalkboard", -100, 215, "chalk", High, scale: 1.55), P("globe", -41, 262, "water", High, scale: 1.9),
                P("backpack", -98.5, 320, "paintGreen", High, scale: 1.9), P("book-stack", -39.5, 352, "paintBlue", High, scale: 1.9), P("notebook", -97, 420, "paintRed", High, scale: 1.25),
                P("school-bus", -38, 440, "gold", High, scale: 1.55), P("backpack", -105, 510, "paintLilac", High, scale: 1.9), P("school-bus", -34.5, 512, "gold", High, scale: 1.55),
                P("book-stack", 459.5, 170, "paintBlue", High, scale: 1.9), P("backpack", 517, 215, "paintLilac", High, scale: 1.9), P("globe", 458, 262, "water", High, scale: 1.9),
                P("notebook", 523, 320, "paintRed", High, scale: 1.25), P("school-bus", 456.5, 352, "gold", High, scale: 1.55), P("backpack", 521.5, 420, "paintGreen", High, scale: 1.9),
                P("school-bus", 455, 440, "gold", High, scale: 1.55), P("chalkboard", 522, 510, "chalk", High, scale: 1.55), P("book-stack", 459, 506, "paintBlue", High, scale: 1.9));

            // University. A hall floor, a graduation cap, books, a diploma and the campus.
            yield return Make("campus", "Campus", GroundKind.Parquet, "#efeafc",
                Light("#fbf6f3", 1.15, "#d9d5d7", "#b2a8a8", "#786c6e"), AmbientKind.None, 0,
                P("grad-cap", 25.6, 505.2, "night", scale: 1.4), P("book-stack", 69.1, 503, "paintRed", scale: 1.4), P("diploma", 111, 509, "paintRed", scale: 1.4),
                P("campus-hall", 311.3, 509, "plum"), P("book-stack", 354.1, 503, "paintGreen", scale: 1.3), P("grad-cap", 395.4, 506.6, "plum", scale: 1.3),
                P("diploma", 46.2, 470.1, "paintBlue", Medium, scale: 0.9), P("apple", 90.4, 479.6, "paintRed", Medium, scale: 0.85), P("diploma", 332.2, 470.1, "coral", Medium, scale: 0.9),
                P("diploma", 376.4, 470.1, "paintBlue", Medium, scale: 0.9), P("diploma", 5.7, 140, "paintBlue", Medium, 90), P("apple", 415.4, 175, "paintRed", Medium, scale: 0.75),
                P("diploma", 5.7, 255, "coral", Medium, 90), P("diploma", 414.3, 290, "paintBlue", Medium, 90), P("apple", 4.6, 370, "paintRed", Medium, scale: 0.75),
                P("diploma", 414.3, 405, "coral", Medium, 90),
                P("campus-hall", -35, 170, "navy", High, scale: 1.35), P("grad-cap", -100, 215, "charcoal", High, scale: 1.6), P("book-stack", -41, 262, "paintLilac", High, scale: 1.9),
                P("flask", -98.5, 320, "teal", High, scale: 1.9), P("diploma", -39.5, 352, "paintRed", High, scale: 1.9), P("campus-hall", -97, 420, "coral", High, scale: 1.35),
                P("bookshelf", -38, 440, "woodDark", High, scale: 1.9), P("grad-cap", -105, 502.4, "navy", High, scale: 1.6), P("campus-hall", -34.5, 508.8, "navy", High, scale: 1.35),
                P("diploma", 459.5, 170, "paintRed", High, scale: 1.9), P("grad-cap", 517, 215, "navy", High, scale: 1.6), P("book-stack", 458, 262, "paintLilac", High, scale: 1.9),
                P("campus-hall", 523, 320, "coral", High, scale: 1.35), P("campus-hall", 456.5, 352, "navy", High, scale: 1.35), P("flask", 521.5, 420, "teal", High, scale: 1.9),
                P("bookshelf", 455, 440, "woodDark", High, scale: 1.9), P("grad-cap", 522, 502.4, "charcoal", High, scale: 1.6), P("diploma", 459, 512, "paintRed", High, scale: 1.9));

            // Factory. Warm steel plates, a factory, a conveyor, drums and a forklift.
            yield return Make("factory-floor", "Factory Floor", GroundKind.Metal, "#fff3dc",
                Light("#faf6f1", 1.15, "#d7d6d4", "#b0aaa4", "#746e69"), AmbientKind.None, 0,
                P("oil-drum", 36.5, 509, "paintBlue", scale: 1.75), P("smokestack-factory", 90.8, 511.8, "brick", scale: 1.05), P("forklift", 320.5, 510.4, "paintYellow", scale: 1.6),
                P("oil-drum", 366.1, 503, "paintRed", scale: 1.75), P("wooden-crate", 398.2, 509, "woodLight", scale: 1.75),
                P("oil-drum", 46.2, 479.6, "teal", Medium, scale: 0.85), P("wooden-crate", 90.4, 479.3, "woodLight", Medium, scale: 0.95), P("cone", 332.2, 470, "coneOrange", Medium),
                P("oil-drum", 376.4, 479.6, "teal", Medium, scale: 0.85), P("oil-drum", 4.7, 140, "teal", Medium, scale: 0.8), P("wooden-crate", 415.1, 175, "woodLight", Medium, scale: 0.75),
                P("cone", 7.3, 255, "coneOrange", Medium), P("oil-drum", 415.3, 290, "teal", Medium, scale: 0.8), P("wooden-crate", 4.9, 370, "woodLight", Medium, scale: 0.75),
                P("cone", 412.7, 405, "coneOrange", Medium),
                P("smokestack-factory", -35, 170, "coral", High, scale: 1.4), P("conveyor", -100, 215, "gold", High, scale: 1.3), P("forklift", -41, 262, "coneOrange", High, scale: 1.7),
                P("oil-drum", -98.5, 320, "coral", High, scale: 1.9), P("wooden-crate", -39.5, 352, "woodLight", High, scale: 1.9), P("smokestack-factory", -97, 420, "stone", High, scale: 1.4),
                P("conveyor", -38, 440, "paintRed", High, scale: 1.3), P("gear", -105, 510, "gold", High, scale: 1.9), P("smokestack-factory", -34.5, 510.8, "coral", High, scale: 1.4),
                P("wooden-crate", 459.5, 170, "woodLight", High, scale: 1.9), P("gear", 517, 215, "gold", High, scale: 1.9), P("forklift", 458, 262, "coneOrange", High, scale: 1.7),
                P("smokestack-factory", 523, 320, "stone", High, scale: 1.4), P("smokestack-factory", 456.5, 352, "coral", High, scale: 1.4), P("oil-drum", 521.5, 420, "coral", High, scale: 1.9),
                P("conveyor", 455, 440, "paintRed", High, scale: 1.3), P("conveyor", 522, 510, "gold", High, scale: 1.3), P("wooden-crate", 459, 512, "woodLight", High, scale: 1.9));

            // Airport. A terrazzo hall, suitcases, a luggage cart and the tower.
            yield return Make("terminal", "Terminal", GroundKind.Terrazzo, "#ffffff",
                Light("#f9f7f2", 1.15, "#d5d7d6", "#adaba7", "#71706c"), AmbientKind.None, 0,
                P("suitcase", 29.6, 509, "paintRed", scale: 1.75), P("control-tower", 67.5, 511.6, "paintBlue", scale: 1.15), P("suitcase", 105.3, 509, "teal", scale: 1.75),
                P("luggage-cart", 312.2, 510.8, "paintBlue", scale: 1.5), P("rope-stand", 359.5, 503, "gold", scale: 1.75), P("suitcase", 399.8, 509, "paintYellow", scale: 1.75),
                P("suitcase", 46.2, 479.9, "coral", Medium, scale: 0.7), P("rope-stand", 90.4, 478.2, "gold", Medium), P("suitcase", 332.2, 479.9, "paintLilac", Medium, scale: 0.7),
                P("suitcase", 376.4, 479.9, "coral", Medium, scale: 0.7), P("suitcase", 6, 140, "coral", Medium, 90), P("rope-stand", 413.2, 175, "gold", Medium, 90),
                P("suitcase", 6, 255, "paintLilac", Medium, 90), P("suitcase", 414, 290, "coral", Medium, 90), P("rope-stand", 6.8, 370, "gold", Medium, 90),
                P("suitcase", 414, 405, "paintLilac", Medium, 90),
                P("control-tower", -35, 170, "coral", High, scale: 1.55), P("luggage-cart", -100, 215, "coral", High, scale: 1.9), P("propeller-plane", -41, 262, "paintBlue", High, scale: 1.35),
                P("suitcase", -98.5, 320, "navy", High, scale: 1.9), P("rope-stand", -39.5, 352, "gold", High, scale: 1.9), P("armchair", -97, 420, "sky", High, scale: 1.9),
                P("luggage-cart", -38, 440, "teal", High, scale: 1.9), P("control-tower", -105, 510, "teal", High, scale: 1.55), P("control-tower", -34.5, 512, "coral", High, scale: 1.55),
                P("rope-stand", 459.5, 170, "gold", High, scale: 1.9), P("control-tower", 517, 215, "teal", High, scale: 1.55), P("propeller-plane", 458, 262, "paintBlue", High, scale: 1.35),
                P("armchair", 523, 320, "sky", High, scale: 1.9), P("control-tower", 456.5, 352, "coral", High, scale: 1.55), P("suitcase", 521.5, 420, "navy", High, scale: 1.9),
                P("luggage-cart", 455, 440, "teal", High, scale: 1.9), P("luggage-cart", 522, 510, "coral", High, scale: 1.9), P("rope-stand", 459, 512, "gold", High, scale: 1.9));

            // Library. A green carpet, bookshelves, an open book and a lamp.
            yield return Make("reading-room", "Reading Room", GroundKind.Carpet, "#eaf6ea",
                Light("#f9f7f0", 1.15, "#d6d7d3", "#aeaba3", "#727067"), AmbientKind.Dust, 12,
                P("bookshelf", 25.9, 514.1, "woodDark", scale: 1.5), P("reading-lamp", 64, 507.1, "paintGreen", scale: 1.65), P("open-book", 105.5, 507.3, "paintRed", scale: 1.65),
                P("book-stack", 314.1, 508, "paintBlue", scale: 1.7), P("reading-lamp", 355.7, 508.6, "coral", scale: 1.7), P("bookshelf", 394.1, 514.1, "woodLight", scale: 1.5),
                P("book-stack", 46.2, 478.9, "teal", Medium, scale: 0.75), P("mug", 90.4, 476, "paintRed", Medium), P("open-book", 332.2, 472.9, "gold", Medium, scale: 0.8),
                P("book-stack", 376.4, 478.9, "teal", Medium, scale: 0.75), P("book-stack", 3, 140, "teal", Medium, scale: 0.5), P("mug", 415.2, 175, "paintRed", Medium),
                P("open-book", 2.7, 255, "gold", Medium, scale: 0.5), P("book-stack", 417, 290, "teal", Medium, scale: 0.5), P("mug", 4.8, 370, "paintRed", Medium),
                P("open-book", 417.3, 405, "gold", Medium, scale: 0.5),
                P("bookshelf", -35, 170, "woodDark", High, scale: 1.9), P("armchair", -100, 215, "paintGreen", High, scale: 1.9), P("open-book", -41, 262, "paintBlue", High, scale: 1.9),
                P("bookshelf", -98.5, 320, "woodLight", High, scale: 1.9), P("globe", -39.5, 352, "water", High, scale: 1.9), P("book-stack", -97, 420, "coral", High, scale: 1.9),
                P("reading-lamp", -38, 440, "gold", High, scale: 1.9), P("bookshelf", -105, 510, "woodDark", High, scale: 1.9), P("bookshelf", -34.5, 512, "woodDark", High, scale: 1.9),
                P("globe", 459.5, 170, "water", High, scale: 1.9), P("bookshelf", 517, 215, "woodDark", High, scale: 1.9), P("open-book", 458, 262, "paintBlue", High, scale: 1.9),
                P("book-stack", 523, 320, "coral", High, scale: 1.9), P("bookshelf", 456.5, 352, "woodDark", High, scale: 1.9), P("bookshelf", 521.5, 420, "woodLight", High, scale: 1.9),
                P("reading-lamp", 455, 440, "gold", High, scale: 1.9), P("armchair", 522, 510, "paintGreen", High, scale: 1.9), P("globe", 459, 507.9, "water", High, scale: 1.9));

            // Museum. Polished marble, a knight, vases, a case and paintings.
            yield return Make("museum-hall", "Museum Hall", GroundKind.Marble, "#f6ecf6",
                Light("#fcf6f0", 1.15, "#dbd5d2", "#b4a8a2", "#7a6c66"), AmbientKind.None, 0,
                P("vase", 25.4, 509, "coral", scale: 1.75), P("knight-armor", 66.3, 513.3, "gold", scale: 1.3), P("display-case", 108.4, 509.1, "mint", scale: 1.55),
                P("framed-painting", 313.3, 509.9, "teal", scale: 1.75), P("vase", 353.4, 507.1, "paintBlue", scale: 1.75), P("rope-stand", 392.6, 509, "gold", scale: 1.75),
                P("vase", 46.2, 479.4, "sand", Medium, scale: 0.7), P("rope-stand", 90.4, 478.2, "gold", Medium), P("vase", 332.2, 479.4, "mint", Medium, scale: 0.7),
                P("vase", 376.4, 479.4, "sand", Medium, scale: 0.7), P("vase", 4.7, 140, "sand", Medium, scale: 0.7), P("rope-stand", 413.2, 175, "gold", Medium, 90),
                P("vase", 4.7, 255, "mint", Medium, scale: 0.7), P("vase", 415.3, 290, "sand", Medium, scale: 0.7), P("rope-stand", 6.8, 370, "gold", Medium, 90),
                P("vase", 415.3, 405, "mint", Medium, scale: 0.7),
                P("knight-armor", -35, 170, "paintRed", High, scale: 1.7), P("framed-painting", -100, 215, "brick", High, scale: 1.9), P("display-case", -41, 262, "coral", High, scale: 1.9),
                P("vase", -98.5, 320, "paintLilac", High, scale: 1.9), P("framed-painting", -39.5, 352, "navy", High, scale: 1.9), P("dinosaur", -97, 420, "petalWhite", High, scale: 1.55),
                P("column", -38, 440, "snow", High, scale: 1.85), P("display-case", -105, 510, "gold", High, scale: 1.9), P("knight-armor", -34.5, 512, "paintRed", High, scale: 1.7),
                P("framed-painting", 459.5, 170, "navy", High, scale: 1.9), P("display-case", 517, 215, "gold", High, scale: 1.9), P("display-case", 458, 262, "coral", High, scale: 1.9),
                P("dinosaur", 523, 320, "petalWhite", High, scale: 1.55), P("knight-armor", 456.5, 352, "paintRed", High, scale: 1.7), P("vase", 521.5, 420, "paintLilac", High, scale: 1.9),
                P("column", 455, 440, "snow", High, scale: 1.85), P("framed-painting", 522, 510, "brick", High, scale: 1.9), P("framed-painting", 459, 512, "navy", High, scale: 1.9));

            // Hotel. A red lobby carpet, a service bell, keys, a bed and doors.
            yield return Make("hotel-lobby", "Hotel Lobby", GroundKind.Carpet, "#ffeae6",
                Light("#f8f7f1", 1.15, "#d5d8d5", "#acaca5", "#707169"), AmbientKind.None, 0,
                P("service-bell", 23.2, 509, "gold", scale: 1.75), P("room-door", 59.7, 514.1, "brick", scale: 1.5), P("key-tag", 104, 509, "paintRed", scale: 1.75),
                P("hotel-bed", 316.3, 509, "paintRed", scale: 1.6), P("service-bell", 358.7, 503, "gold", scale: 1.6), P("key-tag", 394.8, 509, "paintBlue", scale: 1.6),
                P("service-bell", 46.2, 479.2, "gold", Medium, scale: 0.9), P("suitcase", 90.4, 479.9, "paintBlue", Medium, scale: 0.7), P("key-tag", 332.2, 479.1, "teal", Medium, scale: 0.95),
                P("service-bell", 376.4, 479.2, "gold", Medium, scale: 0.9), P("service-bell", 4.6, 140, "gold", Medium, scale: 0.7), P("suitcase", 414, 175, "paintBlue", Medium, 90),
                P("key-tag", 6.2, 255, "teal", Medium, 90), P("service-bell", 415.4, 290, "gold", Medium, scale: 0.7), P("suitcase", 6, 370, "paintBlue", Medium, 90),
                P("key-tag", 413.8, 405, "teal", Medium, 90),
                P("room-door", -35, 170, "teal", High, scale: 1.9), P("hotel-bed", -100, 215, "paintBlue", High, scale: 1.7), P("luggage-cart", -41, 262, "paintRed", High, scale: 1.9),
                P("armchair", -98.5, 320, "coral", High, scale: 1.9), P("room-door", -39.5, 352, "plum", High, scale: 1.9), P("hotel-bed", -97, 420, "mint", High, scale: 1.7),
                P("reading-lamp", -38, 440, "gold", High, scale: 1.9), P("key-tag", -105, 510, "gold", High, scale: 1.9), P("room-door", -34.5, 512, "teal", High, scale: 1.9),
                P("room-door", 459.5, 170, "plum", High, scale: 1.9), P("key-tag", 517, 215, "gold", High, scale: 1.9), P("luggage-cart", 458, 262, "paintRed", High, scale: 1.9),
                P("hotel-bed", 523, 320, "mint", High, scale: 1.7), P("room-door", 456.5, 352, "teal", High, scale: 1.9), P("armchair", 521.5, 420, "coral", High, scale: 1.9),
                P("reading-lamp", 455, 440, "gold", High, scale: 1.9), P("hotel-bed", 522, 508.9, "paintBlue", High, scale: 1.7), P("room-door", 459, 512, "plum", High, scale: 1.9));

            // Puzzles. A finished jigsaw, loose pieces, a cube, dice and chessmen.
            yield return Make("puzzle-table", "Puzzle Table", GroundKind.Jigsaw, "#ffffff",
                Light("#fbf6f2", 1.15, "#d9d5d7", "#b1a9a7", "#766d6d"), AmbientKind.None, 0,
                P("jigsaw-piece", 32.2, 509, "paintBlue", scale: 1.75), P("puzzle-cube", 76.4, 503, "charcoal", scale: 1.75), P("chess-pawn", 111.8, 509, "woodLight", scale: 1.75),
                P("chess-rook", 310, 510.6, "woodDark", scale: 1.75), P("jigsaw-piece", 353.4, 504.5, "paintRed", scale: 1.75), P("dice", 395.9, 509, "paintRed", scale: 1.75),
                P("chess-pawn", 46.2, 479.4, "cocoa", Medium, scale: 0.7), P("dice", 90.4, 478.3, "paintGreen", Medium), P("jigsaw-piece", 332.2, 479.6, "gold", Medium, scale: 0.75),
                P("chess-pawn", 376.4, 479.4, "woodLight", Medium, scale: 0.7), P("chess-pawn", 4.7, 140, "cocoa", Medium, scale: 0.85), P("dice", 415.3, 175, "paintGreen", Medium, scale: 0.85),
                P("jigsaw-piece", 5.8, 255, "gold", Medium, 90), P("chess-pawn", 415.3, 290, "woodLight", Medium, scale: 0.85), P("chess-pawn", 4.7, 370, "cocoa", Medium, scale: 0.85),
                P("dice", 415.3, 405, "paintGreen", Medium, scale: 0.85),
                P("puzzle-cube", -35, 170, "charcoal", High, scale: 1.9), P("chess-rook", -100, 215, "woodLight", High, scale: 1.9), P("jigsaw-piece", -41, 262, "paintGreen", High, scale: 1.9),
                P("dice", -98.5, 320, "paintBlue", High, scale: 1.9), P("chess-pawn", -39.5, 352, "cocoa", High, scale: 1.9), P("jigsaw-piece", -97, 420, "paintLilac", High, scale: 1.9),
                P("chess-rook", -38, 440, "cocoa", High, scale: 1.9), P("jigsaw-piece", -105, 510, "coral", High, scale: 1.9), P("puzzle-cube", -34.5, 510.4, "charcoal", High, scale: 1.9),
                P("chess-pawn", 459.5, 170, "cocoa", High, scale: 1.9), P("jigsaw-piece", 517, 215, "coral", High, scale: 1.9), P("jigsaw-piece", 458, 262, "paintGreen", High, scale: 1.9),
                P("jigsaw-piece", 523, 320, "paintLilac", High, scale: 1.9), P("puzzle-cube", 456.5, 352, "charcoal", High, scale: 1.9), P("dice", 521.5, 420, "paintBlue", High, scale: 1.9),
                P("chess-rook", 455, 440, "cocoa", High, scale: 1.9), P("chess-rook", 522, 510, "woodLight", High, scale: 1.9), P("chess-pawn", 459, 512, "cocoa", High, scale: 1.9));

            // Mythical Creatures. Mossy stones, giant mushrooms, crystals, a dolmen and a wizard's tower.
            yield return Make("enchanted-wood", "Enchanted Wood", GroundKind.Moss, "#ffffff",
                Light("#f9f7f1", 1.15, "#d6d7d5", "#aeaba5", "#726f6a"), AmbientKind.Petals, 16,
                P("giant-mushroom", 25.1, 509, "paintRed", scale: 1.3), P("crystal", 65.4, 508, "paintLilac", scale: 1.5), P("dragon-egg", 107.8, 509, "teal", scale: 1.75),
                P("wizard-tower", 318.2, 512.3, "plum", scale: 1.05), P("dolmen", 374, 505.4, "stone", scale: 1.75),
                P("crystal", 46.2, 479.7, "sky", Medium, scale: 0.6), P("giant-mushroom", 90.4, 478.5, "coral", Medium, scale: 0.5), P("fern", 332.2, 479.6, "leaf", Medium),
                P("crystal", 376.4, 479.7, "rose", Medium, scale: 0.6), P("crystal", 4.4, 140, "sky", Medium, scale: 0.5), P("giant-mushroom", 415.4, 175, "coral", Medium, scale: 0.5),
                P("fern", 4.2, 255, "leaf", Medium, scale: 0.5), P("crystal", 415.6, 290, "rose", Medium, scale: 0.5), P("crystal", 4.4, 370, "sky", Medium, scale: 0.5),
                P("giant-mushroom", 415.4, 405, "coral", Medium, scale: 0.5),
                P("wizard-tower", -35, 170, "navy", High, scale: 1.35), P("giant-mushroom", -100, 215, "plum", High, scale: 1.85), P("crystal", -41, 262, "mint", High, scale: 1.9),
                P("dolmen", -98.5, 320, "stoneDark", High, scale: 1.9), P("dragon-egg", -39.5, 352, "rose", High, scale: 1.9), P("giant-mushroom", -97, 420, "coral", High, scale: 1.85),
                P("tree", -38, 440, "chalk", High, scale: 1.55), P("crystal", -105, 508.9, "paintLilac", High, scale: 1.9), P("wizard-tower", -34.5, 512, "navy", High, scale: 1.35),
                P("dragon-egg", 459.5, 170, "rose", High, scale: 1.9), P("crystal", 517, 215, "paintLilac", High, scale: 1.9), P("crystal", 458, 262, "mint", High, scale: 1.9),
                P("giant-mushroom", 523, 320, "coral", High, scale: 1.85), P("wizard-tower", 456.5, 352, "navy", High, scale: 1.35), P("dolmen", 521.5, 420, "stoneDark", High, scale: 1.9),
                P("tree", 455, 440, "chalk", High, scale: 1.55), P("giant-mushroom", 522, 505.5, "plum", High, scale: 1.85), P("dragon-egg", 459, 509.4, "rose", High, scale: 1.9));

            // Element Monsters. Cracked, glowing rock with flames, ice, lightning and golems.
            yield return Make("elemental-rift", "Elemental Rift", GroundKind.Cracked, "#ffffff",
                Light("#faf6f1", 1.15, "#d7d6d5", "#afaaa5", "#746f6a"), AmbientKind.Dust, 18,
                P("flame", 23.8, 509.1, "coral", scale: 1.65), P("ice-crystal", 59.3, 508, "ice", scale: 1.5), P("rock-golem", 103, 511, "stone", scale: 1.75),
                P("lightning", 307, 511.7, "gold", scale: 1.4), P("rock-golem", 350.1, 511, "brick", scale: 1.75), P("flame", 395.6, 509.1, "coral", scale: 1.65),
                P("flame", 46.2, 479.9, "coral", Medium, scale: 0.65), P("rock", 90.4, 472, "stoneDark", Medium), P("ice-crystal", 332.2, 479.7, "ice", Medium, scale: 0.6),
                P("flame", 376.4, 479.9, "coral", Medium, scale: 0.65), P("flame", 4.7, 140, "coral", Medium, scale: 0.6), P("rock", 415.3, 175, "stoneDark", Medium, scale: 0.85),
                P("ice-crystal", 4.7, 255, "ice", Medium, scale: 0.6), P("flame", 415.3, 290, "coral", Medium, scale: 0.6), P("rock", 4.7, 370, "stoneDark", Medium, scale: 0.85),
                P("ice-crystal", 415.3, 405, "ice", Medium, scale: 0.6),
                P("rock-golem", -35, 170, "stone", High, scale: 1.9), P("volcano", -100, 215, "cocoa", High, scale: 1.2), P("ice-crystal", -41, 262, "ice", High, scale: 1.9),
                P("lightning", -98.5, 320, "gold", High, scale: 1.85), P("flame", -39.5, 352, "coral", High, scale: 1.9), P("rock-golem", -97, 420, "chalk", High, scale: 1.9),
                P("crystal", -38, 440, "coral", High, scale: 1.9), P("ice-crystal", -105, 508.9, "ice", High, scale: 1.9), P("rock-golem", -34.5, 512, "stone", High, scale: 1.9),
                P("flame", 459.5, 170, "coral", High, scale: 1.9), P("ice-crystal", 517, 215, "ice", High, scale: 1.9), P("ice-crystal", 458, 262, "ice", High, scale: 1.9),
                P("rock-golem", 523, 320, "chalk", High, scale: 1.9), P("rock-golem", 456.5, 352, "stone", High, scale: 1.9), P("lightning", 521.5, 420, "gold", High, scale: 1.85),
                P("crystal", 455, 440, "coral", High, scale: 1.9), P("volcano", 522, 502.2, "cocoa", High, scale: 1.2), P("flame", 459, 510.8, "coral", High, scale: 1.9));

            // Cute Monsters. A zigzag rug and friendly monsters at the closet door.
            yield return Make("monster-den", "Monster Den", GroundKind.Zigzag, "#ffffff",
                Light("#fbf6f1", 1.15, "#dad5d5", "#b3a8a5", "#786c6a"), AmbientKind.Bubbles, 12,
                P("fuzzy-monster", 28.2, 509.1, "paintLilac", scale: 1.45), P("eye-stalk-monster", 68.4, 510.7, "lime", scale: 1.5), P("horned-monster", 107.7, 511.7, "sky", scale: 1.55),
                P("monster-door", 310, 515.8, "paintBlue", scale: 1.6), P("horned-monster", 350.4, 511.7, "coral", scale: 1.55), P("fuzzy-monster", 392.9, 509.1, "teal", scale: 1.45),
                P("eye-stalk-monster", 46.2, 479.1, "rose", Medium, scale: 0.55), P("fuzzy-monster", 90.4, 479.1, "gold", Medium, scale: 0.55), P("eye-stalk-monster", 332.2, 479.1, "sky", Medium, scale: 0.55),
                P("eye-stalk-monster", 376.4, 479.1, "rose", Medium, scale: 0.55), P("eye-stalk-monster", 4.6, 140, "rose", Medium, scale: 0.6), P("fuzzy-monster", 416.2, 175, "gold", Medium, scale: 0.5),
                P("eye-stalk-monster", 4.6, 255, "sky", Medium, scale: 0.6), P("eye-stalk-monster", 415.4, 290, "rose", Medium, scale: 0.6), P("fuzzy-monster", 3.8, 370, "gold", Medium, scale: 0.5),
                P("eye-stalk-monster", 415.4, 405, "sky", Medium, scale: 0.6),
                P("monster-door", -35, 170, "rose", High, scale: 1.9), P("fuzzy-monster", -100, 215, "rose", High, scale: 1.9), P("horned-monster", -41, 262, "lime", High, scale: 1.9),
                P("eye-stalk-monster", -98.5, 320, "paintLilac", High, scale: 1.9), P("horned-monster", -39.5, 352, "plum", High, scale: 1.9), P("monster-door", -97, 420, "teal", High, scale: 1.9),
                P("fuzzy-monster", -38, 440, "lime", High, scale: 1.9), P("armchair", -105, 510, "coral", High, scale: 1.9), P("monster-door", -34.5, 512, "rose", High, scale: 1.9),
                P("horned-monster", 459.5, 170, "plum", High, scale: 1.9), P("armchair", 517, 215, "coral", High, scale: 1.9), P("horned-monster", 458, 262, "lime", High, scale: 1.9),
                P("monster-door", 523, 320, "teal", High, scale: 1.9), P("monster-door", 456.5, 352, "rose", High, scale: 1.9), P("eye-stalk-monster", 521.5, 420, "paintLilac", High, scale: 1.9),
                P("fuzzy-monster", 455, 440, "lime", High, scale: 1.9), P("fuzzy-monster", 522, 508.3, "rose", High, scale: 1.9), P("horned-monster", 459, 512, "plum", High, scale: 1.9));

            // Valentine's Day. Hearts all over, roses, a love letter and a heart tree.
            yield return Make("love-garden", "Love Garden", GroundKind.Hearts, "#ffffff",
                Light("#fcf5f0", 1.15, "#dcd4d3", "#b5a7a3", "#7c6b67"), AmbientKind.Petals, 22,
                P("rose-vase", 22.9, 510.1, "paintRed", scale: 1.75), P("heart-tree", 62.1, 513.3, "rose", scale: 1.35), P("love-letter", 106.7, 509, "paintRed", scale: 1.75),
                P("heart-balloon", 310.4, 516.8, "paintRed", scale: 1.6), P("rose-vase", 349.6, 510.1, "rose", scale: 1.75), P("heart", 391.6, 509, "rose", scale: 1.75),
                P("heart", 46.2, 479.7, "paintRed", Medium, scale: 0.75), P("love-letter", 90.4, 479.3, "rose", Medium), P("heart", 332.2, 479.7, "petalPink", Medium, scale: 0.75),
                P("heart", 376.4, 479.7, "paintRed", Medium, scale: 0.75), P("heart", 4.8, 140, "paintRed", Medium, 90), P("love-letter", 414.1, 175, "rose", Medium, 90),
                P("heart", 4.8, 255, "petalPink", Medium, 90), P("heart", 415.2, 290, "paintRed", Medium, 90), P("love-letter", 6, 370, "rose", Medium, 90),
                P("heart", 415.2, 405, "petalPink", Medium, 90),
                P("heart-tree", -35, 170, "rose", High, scale: 1.75), P("heart-balloon", -100, 215, "coral", High, scale: 1.9), P("bench", -41, 262, "fenceWhite", High, scale: 1.9),
                P("rose-vase", -98.5, 320, "paintRed", High, scale: 1.9), P("heart-tree", -39.5, 352, "petalPink", High, scale: 1.75), P("heart-balloon", -97, 420, "rose", High, scale: 1.9),
                P("heart", -38, 440, "paintRed", High, scale: 1.9), P("present", -105, 509, "rose", High, scale: 1.9), P("heart-tree", -34.5, 512, "rose", High, scale: 1.75),
                P("heart-tree", 459.5, 170, "petalPink", High, scale: 1.75), P("present", 517, 215, "rose", High, scale: 1.9), P("bench", 458, 262, "fenceWhite", High, scale: 1.9),
                P("heart-balloon", 523, 320, "rose", High, scale: 1.9), P("heart-tree", 456.5, 352, "rose", High, scale: 1.75), P("rose-vase", 521.5, 420, "paintRed", High, scale: 1.9),
                P("heart", 455, 440, "paintRed", High, scale: 1.9), P("heart-balloon", 522, 510, "coral", High, scale: 1.9), P("heart-tree", 459, 512, "petalPink", High, scale: 1.75));

            // Birthday. Confetti, a tiered cake, party hats, cupcakes and presents.
            yield return Make("party", "Party", GroundKind.Confetti, "#ffffff",
                Light("#fbf6f3", 1.15, "#d9d5d7", "#b1a8a8", "#776c6d"), AmbientKind.Confetti, 24,
                P("party-hat", 27.1, 509.9, "paintBlue", scale: 1.7), P("cake", 68.7, 506.6, "petalPink", scale: 1.2), P("cupcake", 109.2, 509, "paintRed", scale: 1.75),
                P("party-hat", 310.3, 509.9, "paintRed", scale: 1.7), P("present", 349.3, 505.3, "paintYellow", scale: 1.75), P("balloons", 391.5, 511.7, "rose", scale: 1.45),
                P("cupcake", 46.2, 479.9, "paintBlue", Medium, scale: 0.8), P("party-hat", 90.4, 479.6, "paintGreen", Medium, scale: 0.65), P("cupcake", 332.2, 479.9, "paintYellow", Medium, scale: 0.8),
                P("cupcake", 376.4, 479.9, "paintBlue", Medium, scale: 0.8), P("cupcake", 4.6, 140, "paintBlue", Medium, scale: 0.8), P("party-hat", 415.4, 175, "paintGreen", Medium, scale: 0.7),
                P("cupcake", 4.6, 255, "paintYellow", Medium, scale: 0.8), P("cupcake", 415.4, 290, "paintBlue", Medium, scale: 0.8), P("party-hat", 4.6, 370, "paintGreen", Medium, scale: 0.7),
                P("cupcake", 415.4, 405, "paintYellow", Medium, scale: 0.8),
                P("cake", -35, 170, "mint", High, scale: 1.7), P("balloons", -100, 215, "paintGreen", High, scale: 1.9), P("present", -41, 262, "paintLilac", High, scale: 1.9),
                P("party-hat", -98.5, 320, "gold", High, scale: 1.9), P("cake", -39.5, 352, "petalLilac", High, scale: 1.7), P("balloons", -97, 420, "coral", High, scale: 1.9),
                P("present", -38, 440, "teal", High, scale: 1.9), P("cupcake", -105, 510, "rose", High, scale: 1.9), P("cake", -34.5, 502.9, "mint", High, scale: 1.7),
                P("cake", 459.5, 170, "petalLilac", High, scale: 1.7), P("cupcake", 517, 215, "rose", High, scale: 1.9), P("present", 458, 262, "paintLilac", High, scale: 1.9),
                P("balloons", 523, 320, "coral", High, scale: 1.9), P("cake", 456.5, 352, "mint", High, scale: 1.7), P("party-hat", 521.5, 420, "gold", High, scale: 1.9),
                P("present", 455, 440, "teal", High, scale: 1.9), P("balloons", 522, 510, "paintGreen", High, scale: 1.9), P("cake", 459, 502.9, "petalLilac", High, scale: 1.7));

            // Mother's Day. A printed flower cloth, carnations, breakfast on a tray, a pram, a duck with her ducklings.
            yield return Make("mothers-garden", "Mother's Garden", GroundKind.Posies, "#ffffff",
                Light("#fcf6ef", 1.15, "#dbd6cf", "#b4a99f", "#7a6d62"), AmbientKind.Petals, 18,
                P("carnation-pot", 24, 509, "paintRed", scale: 1.5), P("breakfast-tray", 67, 507, "paintBlue", scale: 1.4), P("pram", 111, 510, "rose", scale: 1.3),
                P("duck-family", 312, 510, "rose", scale: 1.4), P("heart-mug", 353, 509, "teal", scale: 1.45), P("carnation-pot", 394, 509, "rose", scale: 1.5),
                P("heart-mug", 46.2, 479, "coral", Medium, scale: 0.65), P("carnation-pot", 90.4, 479, "petalPink", Medium, scale: 0.65), P("knitting-basket", 332.2, 479.2, "rose", Medium, scale: 0.55),
                P("carnation-pot", 376.4, 479, "paintRed", Medium, scale: 0.65), P("tulip", 4.8, 140, "rose", Medium, scale: 0.7), P("daisy", 415.2, 175, "snow", Medium, scale: 0.7),
                P("daisy", 4.8, 255, "snow", Medium, scale: 0.7), P("tulip", 415.2, 290, "rose", Medium, scale: 0.7), P("tulip", 4.8, 370, "petalPink", Medium, scale: 0.7),
                P("daisy", 415.2, 405, "snow", Medium, scale: 0.7),
                P("rocking-chair", -38, 170, "coral", High, 25, 1.8), P("knitting-basket", -100, 215, "rose", High, scale: 1.9), P("breakfast-tray", -41, 262, "teal", High, scale: 1.7),
                P("carnation-pot", -98.5, 320, "paintRed", High, scale: 1.9), P("pram", -39.5, 352, "paintBlue", High, scale: 1.9), P("rose-vase", -97, 420, "petalPink", High, scale: 1.9),
                P("duck-family", -38, 440, "paintBlue", High, scale: 1.8), P("rocking-chair", -105, 505, "teal", High, 25, 1.8), P("knitting-basket", -34.5, 502, "coral", High, scale: 1.9),
                P("pram", 459.5, 170, "teal", High, scale: 1.9), P("carnation-pot", 517, 215, "rose", High, scale: 1.9), P("duck-family", 458, 262, "coral", High, scale: 1.8),
                P("rocking-chair", 523, 320, "rose", High, -25, 1.8), P("breakfast-tray", 456.5, 352, "paintYellow", High, scale: 1.7), P("heart-mug", 521.5, 420, "rose", High, scale: 1.9),
                P("knitting-basket", 455, 424, "paintLilac", High, scale: 1.9), P("pram", 522, 510, "rose", High, scale: 1.9), P("rocking-chair", 459, 500, "paintBlue", High, -25, 1.8));

            // Father's Day. A knitted argyle, a barbecue, a shirt with its tie, the day's catch, a tent and a penguin father.
            yield return Make("dads-backyard", "Dad's Backyard", GroundKind.Argyle, "#ffffff",
                Light("#fbf7f0", 1.15, "#d8d7d3", "#b0aba4", "#746e66"), AmbientKind.Leaves, 14,
                P("fishing-bucket", 26, 511, "paintBlue", scale: 1.2), P("barbecue-grill", 68, 508.5, "paintRed", scale: 0.95), P("shirt-and-tie", 111, 510, "sky", scale: 1.25),
                P("mustache-mug", 312, 509, "pumpkin", scale: 1.4), P("camp-tent", 352, 507, "teal", scale: 1.15), P("penguin-pair", 394, 510, "paintRed", scale: 1.35),
                P("mustache-mug", 46.2, 479, "teal", Medium, scale: 0.65), P("campfire", 90.4, 478.5, "paintRed", Medium, scale: 0.75), P("trophy", 332.2, 479.5, "gold", Medium, scale: 0.6),
                P("campfire", 376.4, 478.5, "paintRed", Medium, scale: 0.75), P("football", 4.8, 140, "paper", Medium, scale: 0.6), P("chess-pawn", 415.2, 175, "woodDark", Medium, scale: 0.6),
                P("chess-pawn", 4.8, 255, "navy", Medium, scale: 0.6), P("football", 415.2, 290, "paper", Medium, scale: 0.6), P("chess-pawn", 4.8, 370, "woodDark", Medium, scale: 0.6),
                P("chess-pawn", 415.2, 405, "navy", Medium, scale: 0.6),
                P("camp-tent", -38, 170, "pumpkin", High, scale: 1.6), P("trophy", -100, 215, "gold", High, scale: 1.9), P("barbecue-grill", -41, 262, "teal", High, scale: 1.45),
                P("shirt-and-tie", -98.5, 320, "paintLilac", High, scale: 1.8), P("penguin-pair", -39.5, 352, "paintBlue", High, scale: 1.8), P("campfire", -97, 420, "paintRed", High, scale: 1.9),
                P("armchair", -38, 440, "brick", High, scale: 1.7), P("fishing-bucket", -105, 508, "teal", High, scale: 1.6), P("mustache-mug", -34.5, 502, "coral", High, scale: 1.8),
                P("shirt-and-tie", 459.5, 170, "sky", High, scale: 1.8), P("campfire", 517, 215, "paintRed", High, scale: 1.9), P("armchair", 458, 262, "teal", High, scale: 1.7),
                P("camp-tent", 519, 320, "paintBlue", High, scale: 1.6), P("fishing-bucket", 456.5, 352, "coral", High, scale: 1.6), P("trophy", 521.5, 420, "gold", High, scale: 1.9),
                P("mustache-mug", 455, 428, "pumpkin", High, scale: 1.8), P("barbecue-grill", 522, 505, "paintRed", High, scale: 1.45), P("penguin-pair", 459, 502, "paintYellow", High, scale: 1.7));

            // Street. A pavement of pavers with its guide strip, a newsstand, a vending machine, a house for the street's cats.
            yield return Make("street-corner", "Street Corner", GroundKind.Pavers, "#ffffff",
                Light("#fbf7ef", 1.15, "#d9d7d2", "#b1aba3", "#756f66"), AmbientKind.None, 0,
                P("parking-meter", 22, 512, "paintBlue", scale: 1.3), P("newsstand", 62, 509, "paintGreen", scale: 1.15), P("ad-column", 111, 511, "teal", scale: 1.15),
                P("vending-machine", 311, 511, "paintRed", scale: 1.2), P("cat-house", 353, 507, "teal", scale: 1.2), P("bottle-bank", 396, 510, "paintGreen", scale: 1.2),
                P("hydrant", 46.2, 479, "paintRed", Medium), P("walk-light", 90.4, 480.5, "paintYellow", Medium, scale: 0.55), P("hydrant", 332.2, 479, "paintYellow", Medium),
                P("parking-meter", 376.4, 479.5, "coral", Medium, scale: 0.65), P("parking-meter", 4.8, 140, "paintBlue", Medium, scale: 0.8), P("hydrant", 415.2, 175, "paintRed", Medium),
                P("hydrant", 4.8, 255, "paintYellow", Medium), P("parking-meter", 415.2, 290, "coral", Medium, scale: 0.8), P("walk-light", 4.8, 370, "paintYellow", Medium, scale: 0.7),
                P("hydrant", 415.2, 405, "paintRed", Medium),
                P("newsstand", -38, 170, "paintBlue", High, scale: 1.6), P("ad-column", -100, 215, "paintGreen", High, scale: 1.7), P("bench", -41, 262, "woodDark", High, scale: 1.9),
                P("vending-machine", -98.5, 320, "teal", High, scale: 1.7), P("bottle-bank", -39.5, 352, "paintYellow", High, scale: 1.7), P("lamp", -97, 420, "graphite", High, scale: 1.7),
                P("cat-house", -38, 440, "coral", High, scale: 1.6), P("mailbox", -105, 508, "paintYellow", High, scale: 1.7), P("walk-light", -34.5, 508, "paintYellow", High, scale: 1.7),
                P("cat-house", 459.5, 170, "paintBlue", High, scale: 1.6), P("lamp", 517, 215, "graphite", High, scale: 1.7), P("bottle-bank", 458, 262, "paintBlue", High, scale: 1.7),
                P("newsstand", 519, 320, "coral", High, scale: 1.6), P("walk-light", 456.5, 352, "paintYellow", High, scale: 1.7), P("vending-machine", 521.5, 420, "paintRed", High, scale: 1.7),
                P("bench", 458, 428, "woodLight", High, scale: 1.9), P("ad-column", 522, 505, "teal", High, scale: 1.7), P("parking-meter", 459, 508, "paintBlue", High, scale: 1.8));

            // Commute. A metro station: its map laid into the floor, a turnstile, a ticket machine, a train and the escalator up.
            yield return Make("metro-station", "Metro Station", GroundKind.Routes, "#ffffff",
                Light("#f8f8f6", 1.15, "#d6d9de", "#abadb4", "#70727a"), AmbientKind.None, 0,
                P("turnstile", 27, 510, "paintBlue", scale: 1.25), P("ticket-machine", 70, 511, "teal", scale: 1.25), P("platform-clock", 112, 511, "paintBlue", scale: 1.25),
                P("escalator", 311, 510, "paintRed", scale: 1.05), P("route-map", 353, 511, "paintBlue", scale: 1.25), P("metro-car", 396, 508, "coral", scale: 1.25),
                P("token-stack", 50, 478, "gold", Medium), P("suitcase", 90.4, 480.5, "coral", Medium, scale: 0.6), P("token-stack", 339, 478, "gold", Medium),
                P("suitcase", 376.4, 479.5, "paintGreen", Medium, scale: 0.6), P("platform-clock", 4.8, 140, "paintRed", Medium, scale: 0.7), P("token-stack", 415.2, 175, "gold", Medium, 90, 0.8),
                P("token-stack", 4.8, 255, "gold", Medium, 90, 0.8), P("platform-clock", 415.2, 290, "paintBlue", Medium, scale: 0.7), P("platform-clock", 4.8, 370, "paintGreen", Medium, scale: 0.7),
                P("token-stack", 415.2, 405, "gold", Medium, 90, 0.8),
                P("metro-car", -40, 170, "paintBlue", High, scale: 1.7), P("route-map", -102, 215, "paintGreen", High, scale: 1.7), P("bench", -41, 262, "paintYellow", High, scale: 1.9),
                P("ticket-machine", -98.5, 320, "coral", High, scale: 1.8), P("turnstile", -40, 352, "teal", High, scale: 1.7), P("escalator", -100, 420, "paintBlue", High, scale: 1.6),
                P("platform-clock", -38, 440, "paintRed", High, scale: 1.8), P("suitcase", -105, 508, "paintBlue", High, scale: 1.7), P("luggage-cart", -38, 508, "gold", High, scale: 1.5),
                P("escalator", 461, 170, "teal", High, scale: 1.6), P("platform-clock", 517, 215, "paintYellow", High, scale: 1.8), P("ticket-machine", 458, 262, "paintBlue", High, scale: 1.8),
                P("metro-car", 520, 320, "paintGreen", High, scale: 1.7), P("suitcase", 456.5, 352, "paintLilac", High, scale: 1.7), P("route-map", 521.5, 420, "coral", High, scale: 1.7),
                P("bench", 458, 428, "teal", High, scale: 1.9), P("turnstile", 520, 505, "paintLilac", High, scale: 1.7), P("token-stack", 459, 508, "gold", High, scale: 1.9));

            // UI Icons. A phone's home screen: rows of app tiles, a phone, a switch, a cursor and the other signs standing on it.
            yield return Make("home-screen", "Home Screen", GroundKind.Apps, "#ffffff",
                Light("#f8f7fb", 1.15, "#d8d8e4", "#adacba", "#72717f"), AmbientKind.None, 0,
                P("smartphone", 24, 511, "graphite", scale: 1.2), P("file-folder", 67, 510, "paintYellow", scale: 1.25), P("power-key", 111, 511, "paintRed", scale: 1.25),
                P("wifi-router", 311, 510, "snow", scale: 1.15), P("download-tray", 353, 510, "paintBlue", scale: 1.25), P("cursor-arrow", 398, 511, "paintLilac", scale: 1.35),
                P("toggle", 46.2, 479, "graphite", Medium, scale: 0.7), P("cursor-arrow", 90.4, 480.5, "coral", Medium, scale: 0.65), P("toggle", 332.2, 479, "paintLilac", Medium, scale: 0.7),
                P("power-key", 376.4, 479.5, "teal", Medium, scale: 0.6), P("cursor-arrow", 4.8, 140, "paintBlue", Medium, scale: 0.65), P("smartphone", 415.2, 175, "paintRed", Medium, scale: 0.5),
                P("smartphone", 4.8, 255, "paintGreen", Medium, scale: 0.5), P("cursor-arrow", 415.2, 290, "coral", Medium, scale: 0.65), P("cursor-arrow", 4.8, 370, "paintLilac", Medium, scale: 0.65),
                P("smartphone", 415.2, 405, "paintBlue", Medium, scale: 0.5),
                P("wifi-router", -40, 170, "snow", High, scale: 1.7), P("smartphone", -102, 215, "coral", High, scale: 1.7), P("toggle", -41, 262, "teal", High, scale: 1.9),
                P("file-folder", -98.5, 320, "paintBlue", High, scale: 1.7), P("cursor-arrow", -40, 352, "paintYellow", High, scale: 1.8), P("download-tray", -100, 420, "coral", High, scale: 1.6),
                P("power-key", -38, 440, "paintGreen", High, scale: 1.7), P("speech-bubble", -103, 508, "paintGreen", High, scale: 1.6), P("smartphone", -38, 508, "teal", High, scale: 1.6),
                P("file-folder", 461, 170, "paintYellow", High, scale: 1.7), P("power-key", 517, 215, "paintBlue", High, scale: 1.7), P("smartphone", 458, 262, "paintLilac", High, scale: 1.7),
                P("download-tray", 520, 320, "paintLilac", High, scale: 1.6), P("toggle", 458, 352, "coral", High, scale: 1.9), P("wifi-router", 520, 420, "sky", High, scale: 1.7),
                P("cursor-arrow", 458, 428, "teal", High, scale: 1.8), P("speech-bubble", 519, 505, "coral", High, scale: 1.6), P("power-key", 459, 508, "paintRed", High, scale: 1.7));

            // Labels. A packing room: cardboard underfoot, parcels with their signs, tape, a roll of labels and what the warnings are for.
            yield return Make("packing-room", "Packing Room", GroundKind.Cardboard, "#ffffff",
                Light("#fdf6ea", 1.15, "#dedad2", "#b5ab9d", "#786e62"), AmbientKind.Dust, 8,
                P("parcel", 27, 510, "paintRed", scale: 1.3), P("label-roll", 69, 510, "paintBlue", scale: 1.3), P("hazard-stand", 112, 511, "paintRed", scale: 1.15),
                P("tape-gun", 312, 510, "paintBlue", scale: 1.15), P("pallet-stack", 354, 509, "paintYellow", scale: 1.2), P("open-box", 397, 508, "paintLilac", scale: 1.05),
                P("spray-can", 48, 478.5, "teal", Medium, scale: 0.8), P("milk-carton", 90.4, 479, "paintBlue", Medium, scale: 0.75), P("milk-carton", 332.2, 478.5, "paintGreen", Medium, scale: 0.75),
                P("spray-can", 376.4, 478.5, "coral", Medium, scale: 0.8), P("spray-can", 4.8, 140, "paintBlue", Medium, scale: 0.8), P("milk-carton", 415.2, 175, "paintBlue", Medium, scale: 0.75),
                P("milk-carton", 4.8, 255, "rose", Medium, scale: 0.75), P("spray-can", 415.2, 290, "paintLilac", Medium, scale: 0.8), P("spray-can", 4.8, 370, "paintGreen", Medium, scale: 0.8),
                P("milk-carton", 415.2, 405, "teal", Medium, scale: 0.75),
                P("pallet-stack", -40, 170, "paintRed", High, scale: 1.6), P("hazard-stand", -102, 215, "paintRed", High, scale: 1.7), P("tape-gun", -41, 262, "coral", High, scale: 1.7),
                P("open-box", -98.5, 320, "teal", High, scale: 1.4), P("milk-carton", -40, 352, "paintBlue", High, scale: 1.8), P("parcel", -100, 420, "paintBlue", High, scale: 1.7),
                P("label-roll", -38, 440, "teal", High, scale: 1.8), P("forklift", -103, 508, "paintYellow", High, scale: 1.6), P("spray-can", -36, 508, "coral", High, scale: 1.8),
                P("parcel", 461, 170, "paintGreen", High, scale: 1.7), P("label-roll", 517, 215, "paintLilac", High, scale: 1.8), P("spray-can", 457, 262, "paintBlue", High, scale: 1.8),
                P("pallet-stack", 520, 320, "paintBlue", High, scale: 1.6), P("hazard-stand", 458, 352, "paintRed", High, scale: 1.7), P("tape-gun", 520, 420, "paintGreen", High, scale: 1.7),
                P("open-box", 461, 428, "paintYellow", High, scale: 1.4), P("milk-carton", 520, 505, "paintGreen", High, scale: 1.8), P("parcel", 459, 508, "coral", High, scale: 1.6));

            // Morning. A bedroom just after the alarm: a quilt underfoot, the bed unmade, the curtains open, toast and the cat's bowl.
            yield return Make("morning-bedroom", "Morning Bedroom", GroundKind.Quilt, "#ffffff",
                Light("#fff6e8", 1.15, "#e2dde6", "#b9aca6", "#7c7070"), AmbientKind.Dust, 8,
                P("unmade-bed", 28, 509, "paintBlue", scale: 1.2), P("nightstand", 70, 509, "petalYellow", scale: 1.2), P("slippers", 111, 511, "rose", scale: 1.3),
                P("toaster", 311, 510, "coral", scale: 1.2), P("curtain-window", 353, 509, "paintRed", scale: 1.15), P("standing-mirror", 398, 509, "gold", scale: 1.2),
                P("cat-bowl", 50, 479, "paintRed", Medium, scale: 0.7), P("slippers", 90.4, 479, "paintBlue", Medium, scale: 0.7), P("slippers", 332.2, 479, "paintGreen", Medium, scale: 0.7),
                P("cat-bowl", 376.4, 479, "teal", Medium, scale: 0.75), P("cat-bowl", 4.8, 140, "paintLilac", Medium, scale: 0.55), P("slippers", 415.2, 175, "coral", Medium, scale: 0.5),
                P("slippers", 4.8, 255, "teal", Medium, scale: 0.5), P("cat-bowl", 415.2, 290, "paintBlue", Medium, scale: 0.55), P("cat-bowl", 4.8, 370, "coral", Medium, scale: 0.55),
                P("slippers", 415.2, 405, "paintLilac", Medium, scale: 0.5),
                P("curtain-window", -40, 170, "teal", High, scale: 1.6), P("standing-mirror", -102, 215, "paintBlue", High, scale: 1.7), P("toaster", -41, 262, "paintGreen", High, scale: 1.7),
                P("nightstand", -100, 320, "rose", High, scale: 1.6), P("cat-bowl", -40, 348, "paintBlue", High, scale: 1.8), P("ironing-board", -99, 420, "paintLilac", High, scale: 1.6),
                P("alarm-clock", -38, 440, "paintRed", High, scale: 1.7), P("unmade-bed", -101, 510, "rose", High, scale: 1.6), P("slippers", -39, 503, "paintBlue", High, scale: 1.7),
                P("ironing-board", 461, 170, "paintGreen", High, scale: 1.6), P("unmade-bed", 519, 222, "paintGreen", High, scale: 1.6), P("slippers", 457, 262, "paintLilac", High, scale: 1.8),
                P("curtain-window", 520, 320, "paintLilac", High, scale: 1.6), P("alarm-clock", 458, 350, "teal", High, scale: 1.7), P("standing-mirror", 520, 420, "coral", High, scale: 1.7),
                P("toaster", 461, 432, "paintBlue", High, scale: 1.7), P("nightstand", 520, 508, "paintGreen", High, scale: 1.6), P("cat-bowl", 459, 510, "gold", High, scale: 1.8));

            // Little Troubles. A corner where nothing goes right: mended tiles, a mug on its side, a flat tire, a bag that gave way, a tap that drips.
            yield return Make("mishap-corner", "Mishap Corner", GroundKind.Mended, "#ffffff",
                Light("#fdf7ec", 1.15, "#dcdee2", "#b0b2b4", "#74746e"), AmbientKind.Dust, 8,
                P("jammed-printer", 28, 510, "paintBlue", scale: 1.2), P("spilled-mug", 72, 510, "paintRed", scale: 1.2), P("candlestick", 111, 511, "teal", scale: 1.15),
                P("flat-tire", 311, 510, "coral", scale: 1.25), P("torn-bag", 353, 510, "paintGreen", scale: 1.15), P("leaky-tap", 397, 509, "pumpkin", scale: 1.2),
                P("wet-floor-sign", 50, 478.5, "petalYellow", Medium, scale: 0.6), P("candlestick", 90.4, 479, "rose", Medium, scale: 0.65), P("candlestick", 332.2, 479, "paintBlue", Medium, scale: 0.65),
                P("wet-floor-sign", 376.4, 478.5, "petalYellow", Medium, scale: 0.6), P("candlestick", 4.8, 140, "paintLilac", Medium, scale: 0.5), P("wet-floor-sign", 415.2, 175, "petalYellow", Medium, scale: 0.55),
                P("wet-floor-sign", 4.8, 255, "petalYellow", Medium, scale: 0.55), P("candlestick", 415.2, 290, "teal", Medium, scale: 0.5), P("candlestick", 4.8, 370, "coral", Medium, scale: 0.5),
                P("wet-floor-sign", 415.2, 405, "petalYellow", Medium, scale: 0.55),
                P("broken-umbrella", -41, 170, "paintRed", High, scale: 1.5), P("flat-tire", -102, 215, "paintBlue", High, scale: 1.7), P("leaky-tap", -40, 262, "paintLilac", High, scale: 1.6),
                P("torn-bag", -100, 320, "coral", High, scale: 1.6), P("spilled-mug", -37, 350, "teal", High, scale: 1.6), P("jammed-printer", -100, 420, "paintGreen", High, scale: 1.6),
                P("candlestick", -40, 436, "paintBlue", High, scale: 1.7), P("broken-umbrella", -102, 508, "paintYellow", High, scale: 1.5), P("wet-floor-sign", -39, 502, "petalYellow", High, scale: 1.5),
                P("jammed-printer", 461, 170, "coral", High, scale: 1.6), P("candlestick", 519, 215, "rose", High, scale: 1.7), P("torn-bag", 459, 262, "paintBlue", High, scale: 1.6),
                P("spilled-mug", 522, 320, "paintGreen", High, scale: 1.6), P("broken-umbrella", 460, 352, "paintLilac", High, scale: 1.5), P("leaky-tap", 520, 420, "coral", High, scale: 1.6),
                P("wet-floor-sign", 458, 432, "petalYellow", High, scale: 1.5), P("flat-tire", 520, 506, "paintGreen", High, scale: 1.7), P("spilled-mug", 463, 506, "paintBlue", High, scale: 1.6));

            // Celebrations. A courtyard on a feast day: a kilim spread out, coffee with salt in it, a henna tray, pide, sugared almonds and a wish tree.
            yield return Make("festive-courtyard", "Festive Courtyard", GroundKind.Kilim, "#ffffff",
                Light("#fdf7ec", 1.15, "#dcdee2", "#b0b2b4", "#74746e"), AmbientKind.Dust, 8,
                P("coffee-tray", 28, 510, "paintBlue", scale: 1.15), P("sugar-almonds", 72, 511, "petalPink", scale: 1.2), P("henna-tray", 111, 510, "paintRed", scale: 1.05),
                P("pide-basket", 311, 510, "paintRed", scale: 1.1), P("sugar-almonds", 353, 511, "paintLilac", scale: 1.2), P("coffee-tray", 397, 510, "coral", scale: 1.15),
                P("festive-torch", 50, 478.5, "paintRed", Medium, scale: 0.55), P("sugar-almonds", 90.4, 479, "teal", Medium, scale: 0.65), P("sugar-almonds", 332.2, 479, "coral", Medium, scale: 0.65),
                P("festive-torch", 376.4, 478.5, "paintBlue", Medium, scale: 0.55), P("festive-torch", 4.8, 140, "teal", Medium, scale: 0.55), P("sugar-almonds", 415.2, 175, "petalPink", Medium, scale: 0.55),
                P("sugar-almonds", 4.8, 255, "paintLilac", Medium, scale: 0.55), P("festive-torch", 415.2, 290, "coral", Medium, scale: 0.55), P("festive-torch", 4.8, 370, "paintRed", Medium, scale: 0.55),
                P("sugar-almonds", 415.2, 405, "teal", Medium, scale: 0.55),
                P("wish-tree", -41, 170, "coneOrange", High, scale: 1.6), P("bridal-car", -102, 215, "paintRed", High, scale: 1.7), P("drum", -40, 262, "paintRed", High, scale: 1.6),
                P("henna-tray", -100, 320, "paintRed", High, scale: 1.6), P("festive-torch", -37, 350, "paintBlue", High, scale: 1.7), P("pide-basket", -100, 420, "paintGreen", High, scale: 1.6),
                P("sugar-almonds", -40, 436, "petalPink", High, scale: 1.7), P("wish-tree", -102, 508, "teal", High, scale: 1.6), P("coffee-tray", -40, 503, "paintLilac", High, scale: 1.5),
                P("pide-basket", 461, 170, "coral", High, scale: 1.6), P("wish-tree", 519, 215, "paintLilac", High, scale: 1.6), P("sugar-almonds", 459, 262, "paintBlue", High, scale: 1.7),
                P("drum", 522, 320, "paintBlue", High, scale: 1.6), P("coffee-tray", 460, 352, "paintGreen", High, scale: 1.6), P("bridal-car", 520, 420, "petalPink", High, scale: 1.7),
                P("festive-torch", 458, 432, "coral", High, scale: 1.7), P("henna-tray", 520, 506, "paintLilac", High, scale: 1.6), P("sugar-almonds", 463, 506, "coral", High, scale: 1.7));

            // The barbershop. Octagon tiles with snips of hair, the striped pole, combs in their jar, foam in its bowl, rolled towels and the big chair.
            yield return Make("barber-corner", "Barber Corner", GroundKind.Octagons, "#ffffff",
                Light("#fdf7ec", 1.15, "#dcdee2", "#b0b2b4", "#74746e"), AmbientKind.Dust, 8,
                P("shaving-set", 28, 510, "paintBlue", scale: 1.15), P("comb-jar", 72, 511, "paintRed", scale: 1.2), P("towel-stack", 111, 510, "paintBlue", scale: 1.0),
                P("towel-stack", 311, 510, "coral", scale: 1.0), P("comb-jar", 353, 511, "petalYellow", scale: 1.2), P("shaving-set", 397, 510, "teal", scale: 1.15),
                P("barber-pole", 50, 478.5, "gold", Medium, scale: 0.55), P("water-spray", 90.4, 479, "paintBlue", Medium, scale: 0.7), P("water-spray", 332.2, 479, "coral", Medium, scale: 0.7),
                P("barber-pole", 376.4, 478.5, "gold", Medium, scale: 0.55), P("barber-pole", 4.8, 140, "gold", Medium, scale: 0.55), P("water-spray", 415.2, 175, "teal", Medium, scale: 0.6),
                P("comb-jar", 4.8, 255, "coral", Medium, scale: 0.55), P("barber-pole", 415.2, 290, "gold", Medium, scale: 0.55), P("water-spray", 4.8, 370, "paintLilac", Medium, scale: 0.6),
                P("comb-jar", 415.2, 405, "paintRed", Medium, scale: 0.55),
                P("barber-seat", -41, 170, "paintRed", High, scale: 1.6), P("salon-dryer", -102, 215, "petalPink", High, scale: 1.6), P("barber-pole", -40, 262, "gold", High, scale: 1.7),
                P("towel-stack", -100, 320, "teal", High, scale: 1.5), P("comb-jar", -37, 350, "paintRed", High, scale: 1.7), P("barber-seat", -100, 420, "paintBlue", High, scale: 1.6),
                P("water-spray", -40, 436, "coral", High, scale: 1.8), P("barber-pole", -102, 508, "gold", High, scale: 1.7), P("shaving-set", -40, 503, "paintGreen", High, scale: 1.6),
                P("salon-dryer", 461, 170, "paintBlue", High, scale: 1.6), P("barber-seat", 519, 215, "teal", High, scale: 1.6), P("water-spray", 459, 262, "paintLilac", High, scale: 1.8),
                P("shaving-set", 522, 320, "paintRed", High, scale: 1.6), P("barber-pole", 460, 352, "gold", High, scale: 1.7), P("towel-stack", 520, 420, "petalYellow", High, scale: 1.5),
                P("comb-jar", 458, 432, "paintBlue", High, scale: 1.7), P("salon-dryer", 520, 508, "coral", High, scale: 1.6), P("barber-seat", 463, 506, "paintRed", High, scale: 1.5));

            // The grocery. Tiles with arrows, bar codes and price tags; cans in a pile, flour, sunflower oil, a full basket, a cart and the shelves.
            yield return Make("grocery-aisle", "Grocery Aisle", GroundKind.Aisle, "#ffffff",
                Light("#fdf7ec", 1.15, "#dcdee2", "#b0b2b4", "#74746e"), AmbientKind.Dust, 8,
                P("can-pyramid", 28, 510, "paintRed", scale: 1.15), P("flour-bag", 72, 511, "paintBlue", scale: 1.15), P("oil-bottle", 111, 511, "paintRed", scale: 1.25),
                P("oil-bottle", 311, 511, "paintGreen", scale: 1.25), P("flour-bag", 353, 511, "coral", scale: 1.15), P("can-pyramid", 397, 510, "teal", scale: 1.15),
                P("oil-bottle", 50, 478.5, "paintBlue", Medium, scale: 0.7), P("flour-bag", 90.4, 479, "coral", Medium, scale: 0.65), P("flour-bag", 332.2, 479, "paintGreen", Medium, scale: 0.65),
                P("oil-bottle", 376.4, 478.5, "paintRed", Medium, scale: 0.7), P("oil-bottle", 4.8, 140, "paintRed", Medium, scale: 0.65), P("refill-jug", 415.2, 175, "paintBlue", Medium, scale: 0.55),
                P("flour-bag", 4.8, 255, "teal", Medium, scale: 0.55), P("oil-bottle", 415.2, 290, "paintGreen", Medium, scale: 0.65), P("refill-jug", 4.8, 370, "coral", Medium, scale: 0.55),
                P("flour-bag", 415.2, 405, "paintLilac", Medium, scale: 0.55),
                P("grocery-shelf", -41, 170, "paintGreen", High, scale: 1.5), P("shopping-cart", -102, 215, "paintRed", High, scale: 1.6), P("refill-jug", -40, 262, "paintBlue", High, scale: 1.6),
                P("can-pyramid", -100, 320, "coral", High, scale: 1.7), P("shopping-basket", -37, 350, "paintGreen", High, scale: 1.5), P("grocery-shelf", -100, 420, "paintRed", High, scale: 1.5),
                P("flour-bag", -40, 436, "paintLilac", High, scale: 1.8), P("shopping-cart", -102, 508, "teal", High, scale: 1.6), P("oil-bottle", -40, 503, "coral", High, scale: 1.8),
                P("shopping-cart", 461, 170, "paintBlue", High, scale: 1.6), P("grocery-shelf", 519, 215, "coral", High, scale: 1.5), P("can-pyramid", 459, 262, "petalYellow", High, scale: 1.6),
                P("shopping-basket", 522, 320, "paintRed", High, scale: 1.6), P("flour-bag", 460, 352, "paintBlue", High, scale: 1.8), P("refill-jug", 520, 420, "teal", High, scale: 1.6),
                P("oil-bottle", 458, 432, "paintGreen", High, scale: 1.8), P("shopping-cart", 520, 508, "paintLilac", High, scale: 1.6), P("shopping-basket", 461, 506, "coral", High, scale: 1.5));

            // The hobbies. A knitted throw; wool and needles, a jar of buttons, paper cranes, a hoop, a loom, a birdhouse and a model plane.
            yield return Make("craft-room", "Craft Room", GroundKind.Knit, "#ffffff",
                Light("#fff4e6", 1.15, "#ded8d2", "#b6aca2", "#7c7066"), AmbientKind.Dust, 8,
                P("yarn-ball", 28, 510, "coral", scale: 1.05), P("button-jar", 72, 511, "paintBlue", scale: 1.2), P("paper-crane", 111, 511, "paintRed", scale: 0.95),
                P("paper-crane", 311, 511, "paintGreen", scale: 0.95), P("button-jar", 353, 511, "paintLilac", scale: 1.2), P("yarn-ball", 397, 510, "teal", scale: 1.05),
                P("button-jar", 50, 478.5, "paintRed", Medium, scale: 0.7), P("paper-crane", 90.4, 479, "petalLilac", Medium, scale: 0.55), P("yarn-ball", 332.2, 479, "paintBlue", Medium, scale: 0.55),
                P("button-jar", 376.4, 478.5, "teal", Medium, scale: 0.7), P("button-jar", 4.8, 140, "paintGreen", Medium, scale: 0.55), P("yarn-ball", 415.2, 175, "paintRed", Medium, scale: 0.5),
                P("button-jar", 4.8, 255, "coral", Medium, scale: 0.55), P("button-jar", 415.2, 290, "coral", Medium, scale: 0.55), P("yarn-ball", 4.8, 370, "paintLilac", Medium, scale: 0.5),
                P("button-jar", 415.2, 405, "paintLilac", Medium, scale: 0.55), P("hand-loom", -41, 170, "paintBlue", High, scale: 1.5), P("nest-box", -102, 215, "paintRed", High, scale: 1.5),
                P("paper-crane", -40, 262, "petalLilac", High, scale: 1.7), P("yarn-ball", -100, 320, "coral", High, scale: 1.7), P("hoop-stand", -37, 350, "paintLilac", High, scale: 1.5),
                P("hand-loom", -100, 420, "paintGreen", High, scale: 1.5), P("button-jar", -40, 436, "paintRed", High, scale: 1.8), P("display-plane", -102, 508, "teal", High, scale: 1.5),
                P("yarn-ball", -40, 503, "paintBlue", High, scale: 1.6), P("nest-box", 461, 170, "teal", High, scale: 1.5), P("hand-loom", 519, 215, "coral", High, scale: 1.5),
                P("button-jar", 459, 262, "petalYellow", High, scale: 1.8), P("display-plane", 522, 320, "paintRed", High, scale: 1.5), P("yarn-ball", 460, 352, "paintGreen", High, scale: 1.7),
                P("hoop-stand", 520, 420, "coral", High, scale: 1.5), P("paper-crane", 458, 432, "paintBlue", High, scale: 1.7), P("nest-box", 520, 508, "paintLilac", High, scale: 1.5),
                P("button-jar", 461, 506, "coral", High, scale: 1.8));

            // Neighborhood Shops. A brick street of little shops: a gumball machine, buckets of flowers, a shoeshine box, a bicycle and a chalkboard.
            yield return Make("shopping-street", "Shopping Street", GroundKind.Herringbone, "#ffffff",
                Light("#fcf6ef", 1.15, "#dbd5d1", "#b4a9a1", "#7a6d64"), AmbientKind.None, 0,
                P("flower-bucket", 28.3, 509, "rose", scale: 1.65), P("gumball-machine", 65.4, 511.4, "paintRed", scale: 1.35), P("sidewalk-board", 104.5, 510.4, "paintYellow", scale: 1.75),
                P("shoeshine-box", 318.8, 509, "gold", scale: 1.75), P("flower-bucket", 363.8, 508.7, "petalLilac", scale: 1.65), P("gumball-machine", 397.5, 511.4, "paintBlue", scale: 1.35),
                P("gumball-machine", 46.2, 479.5, "paintGreen", Medium, scale: 0.5), P("flower-bucket", 90.4, 479.7, "coral", Medium, scale: 0.65), P("mailbox", 332.2, 479.4, "paintBlue", Medium, scale: 0.6),
                P("sidewalk-board", 376.4, 479.3, "paintRed", Medium, scale: 0.65), P("gumball-machine", 4.8, 140, "paintGreen", Medium, scale: 0.7), P("flower-bucket", 415.4, 175, "coral", Medium, scale: 0.7),
                P("mailbox", 4.6, 255, "paintBlue", Medium, scale: 0.95), P("sidewalk-board", 415.1, 290, "paintRed", Medium, scale: 0.6), P("gumball-machine", 4.8, 370, "paintGreen", Medium, scale: 0.7),
                P("flower-bucket", 415.4, 405, "coral", Medium, scale: 0.7),
                P("corner-shop", -35, 170, "paintRed", High, scale: 1.6), P("bicycle", -100, 215, "paintBlue", High, scale: 1.65), P("sidewalk-board", -41, 262, "coral", High, scale: 1.9),
                P("corner-shop", -98.5, 320, "paintGreen", High, scale: 1.6), P("gumball-machine", -39.5, 352, "paintRed", High, scale: 1.8), P("corner-shop", -97, 420, "paintBlue", High, scale: 1.6),
                P("flower-bucket", -38, 440, "petalYellow", High, scale: 1.9), P("corner-shop", -105, 506.6, "plum", High, scale: 1.6), P("shoeshine-box", -34.5, 512, "gold", High, scale: 1.9),
                P("gumball-machine", 459.5, 170, "paintRed", High, scale: 1.8), P("corner-shop", 517, 215, "plum", High, scale: 1.6), P("corner-shop", 458, 262, "paintRed", High, scale: 1.6),
                P("corner-shop", 523, 320, "paintGreen", High, scale: 1.6), P("flower-bucket", 456.5, 352, "petalYellow", High, scale: 1.9), P("bicycle", 521.5, 420, "teal", High, scale: 1.65),
                P("sidewalk-board", 455, 440, "coral", High, scale: 1.9), P("corner-shop", 522, 506.6, "paintBlue", High, scale: 1.6), P("shoeshine-box", 459, 512, "gold", High, scale: 1.9));

            // Bazaar. Sackcloth printed with the harvest: spices in sacks, a brass scale, tea on its tray, clay pots, stools and stalls.
            yield return Make("market-day", "Market Day", GroundKind.Burlap, "#ffffff",
                Light("#fcf6ef", 1.15, "#dad6d0", "#b3a99f", "#796d61"), AmbientKind.None, 0,
                P("spice-sacks", 31.9, 509, "paintRed", scale: 1.75), P("tea-tray", 78.1, 505.7, "paintRed", scale: 1.45), P("plastic-stool", 113.7, 509, "paintBlue", scale: 1.75),
                P("market-scale", 316, 509, "paintRed", scale: 1.5), P("clay-pots", 364.3, 503, "teal", scale: 1.5), P("plastic-stool", 400.8, 509, "coral", scale: 1.5),
                P("plastic-stool", 46.2, 479.1, "paintGreen", Medium, scale: 0.75), P("tea-tray", 90.4, 479.5, "paintBlue", Medium, scale: 0.6), P("spice-sacks", 332.2, 479.2, "coral", Medium, scale: 0.8),
                P("plastic-stool", 376.4, 479.1, "paintRed", Medium, scale: 0.75), P("plastic-stool", 4.6, 140, "paintGreen", Medium, scale: 0.6), P("tea-tray", 415.4, 175, "paintBlue", Medium, scale: 0.5),
                P("spice-sacks", 4.6, 255, "coral", Medium, 90, scale: 0.65), P("plastic-stool", 415.4, 290, "paintRed", Medium, scale: 0.6), P("plastic-stool", 4.6, 370, "paintGreen", Medium, scale: 0.6),
                P("tea-tray", 415.4, 405, "paintBlue", Medium, scale: 0.5),
                P("fruit-stall", -35, 170, "paintBlue", High, scale: 1.6), P("market-trolley", -100, 215, "paintRed", High, scale: 1.85), P("spice-sacks", -41, 262, "pumpkin", High, scale: 1.8),
                P("market-scale", -98.5, 320, "teal", High, scale: 1.6), P("fruit-stall", -39.5, 352, "paintRed", High, scale: 1.6), P("clay-pots", -97, 420, "paintBlue", High, scale: 1.9),
                P("plastic-stool", -38, 440, "paintYellow", High, scale: 1.9), P("crop-crate", -105, 510, "paintRed", High, scale: 1.9), P("market-trolley", -34.5, 512, "paintGreen", High, scale: 1.85),
                P("fruit-stall", 459.5, 170, "paintRed", High, scale: 1.6), P("crop-crate", 517, 215, "paintRed", High, scale: 1.9), P("fruit-stall", 458, 262, "paintBlue", High, scale: 1.6),
                P("market-scale", 523, 320, "teal", High, scale: 1.6), P("plastic-stool", 456.5, 352, "paintYellow", High, scale: 1.9), P("fruit-stall", 521.5, 420, "paintGreen", High, scale: 1.6),
                P("spice-sacks", 455, 440, "pumpkin", High, scale: 1.8), P("clay-pots", 522, 507.1, "paintBlue", High, scale: 1.9), P("market-trolley", 459, 512, "paintGreen", High, scale: 1.85));

            // Social Media. Speech bubbles underfoot, a bell with its red badge, a camera, a ring light, a microphone and hearts.
            yield return Make("social-feed", "Social Feed", GroundKind.Chat, "#ffffff",
                Light("#f9f6f3", 1.15, "#d6d6d7", "#aeaaa8", "#726e6e"), AmbientKind.None, 0,
                P("heart-bubble", 29.4, 509, "rose", scale: 1.75), P("bell-badge", 78, 507.4, "paintRed", scale: 1.45), P("podcast-mic", 116.1, 511.1, "paintBlue", scale: 1.5),
                P("photo-camera", 311.8, 509, "paintLilac", scale: 1.65), P("heart-bubble", 357.4, 503, "paintBlue", scale: 1.65), P("ring-light", 398.1, 513.8, "petalPink", scale: 1.45),
                P("podcast-mic", 46.2, 479.2, "teal", Medium, scale: 0.55), P("bell-badge", 90.4, 478.5, "paintRed", Medium, scale: 0.55), P("podcast-mic", 332.2, 479.2, "coral", Medium, scale: 0.55),
                P("bell-badge", 376.4, 478.5, "paintBlue", Medium, scale: 0.55), P("podcast-mic", 4.6, 140, "teal", Medium, scale: 0.75), P("bell-badge", 417.2, 175, "paintRed", Medium, scale: 0.5),
                P("podcast-mic", 4.6, 255, "coral", Medium, scale: 0.75), P("bell-badge", 417.2, 290, "paintBlue", Medium, scale: 0.5), P("podcast-mic", 4.6, 370, "teal", Medium, scale: 0.75),
                P("bell-badge", 417.2, 405, "paintRed", Medium, scale: 0.5),
                P("ring-light", -35, 170, "rose", High, scale: 1.85), P("photo-prints", -100, 215, "paintBlue", High, scale: 1.8), P("play-tile", -41, 262, "paintRed", High, scale: 1.9),
                P("trend-chart", -98.5, 320, "coral", High, scale: 1.9), P("heart-bubble", -39.5, 352, "paintBlue", High, scale: 1.9), P("photo-camera", -97, 420, "teal", High, scale: 1.9),
                P("bell-badge", -38, 440, "paintRed", High, scale: 1.9), P("play-tile", -105, 510, "paintLilac", High, scale: 1.9), P("smartphone", -34.5, 512, "paintBlue", High, scale: 1.9),
                P("heart-bubble", 459.5, 170, "paintBlue", High, scale: 1.9), P("play-tile", 517, 215, "paintLilac", High, scale: 1.9), P("ring-light", 458, 262, "rose", High, scale: 1.85),
                P("trend-chart", 523, 320, "coral", High, scale: 1.9), P("bell-badge", 456.5, 352, "paintRed", High, scale: 1.9), P("podcast-mic", 521.5, 420, "coral", High, scale: 1.9),
                P("play-tile", 455, 440, "paintRed", High, scale: 1.9), P("photo-camera", 522, 510, "teal", High, scale: 1.9), P("smartphone", 459, 512, "paintBlue", High, scale: 1.9));

            // Indoor Signs. A lobby with a green line to follow: the exit sign, an extinguisher, tickets, a camera, a floor map and a few steps.
            yield return Make("public-lobby", "Public Lobby", GroundKind.Wayfinding, "#ffffff",
                Light("#f8f7f1", 1.15, "#d4d8d4", "#acaca4", "#6f7168"), AmbientKind.None, 0,
                P("fire-extinguisher", 33.5, 511.2, "paintRed", scale: 1.75), P("exit-sign", 90.4, 511.1, "paintGreen", scale: 1.75), P("ticket-stand", 313.1, 512.2, "paintRed", scale: 1.6),
                P("sanitizer-post", 350.3, 510.4, "paintBlue", scale: 1.55), P("cctv-post", 389.7, 510.7, "paintBlue", scale: 1.3),
                P("ticket-stand", 46.2, 478.4, "paintBlue", Medium, scale: 0.55), P("sanitizer-post", 90.4, 478.4, "teal", Medium, scale: 0.55), P("fire-extinguisher", 332.2, 479.5, "paintRed", Medium, scale: 0.65),
                P("ticket-stand", 376.4, 478.4, "paintBlue", Medium, scale: 0.55), P("ticket-stand", 4.6, 140, "paintBlue", Medium, scale: 0.7), P("sanitizer-post", 415.4, 175, "teal", Medium, scale: 0.8),
                P("fire-extinguisher", 4.8, 255, "paintRed", Medium, scale: 0.65), P("ticket-stand", 415.4, 290, "paintBlue", Medium, scale: 0.7), P("sanitizer-post", 4.6, 370, "teal", Medium, scale: 0.8),
                P("fire-extinguisher", 415.2, 405, "paintRed", Medium, scale: 0.65),
                P("step-stairs", -35, 170, "paintRed", High, scale: 1.85), P("floor-map", -100, 215, "teal", High, scale: 1.9), P("exit-sign", -41, 262, "paintGreen", High, scale: 1.9),
                P("wet-floor-sign", -98.5, 320, "paintYellow", High, scale: 1.9), P("room-door", -39.5, 352, "paintBlue", High, scale: 1.9), P("cctv-post", -97, 420, "coral", High, scale: 1.75),
                P("ticket-stand", -38, 440, "paintRed", High, scale: 1.9), P("floor-map", -105, 510, "paintBlue", High, scale: 1.9), P("rope-stand", -34.5, 512, "gold", High, scale: 1.9),
                P("room-door", 459.5, 170, "paintBlue", High, scale: 1.9), P("floor-map", 517, 215, "paintBlue", High, scale: 1.9), P("step-stairs", 458, 262, "paintRed", High, scale: 1.85),
                P("wet-floor-sign", 523, 320, "paintYellow", High, scale: 1.9), P("ticket-stand", 456.5, 352, "paintRed", High, scale: 1.9), P("fire-extinguisher", 521.5, 420, "paintRed", High, scale: 1.9),
                P("exit-sign", 455, 440, "paintGreen", High, scale: 1.9), P("cctv-post", 522, 510, "coral", High, scale: 1.75), P("rope-stand", 459, 512, "gold", High, scale: 1.9));

            // Laundry Symbols. Suds from wall to wall: a washing machine, a basket, an iron, detergent, a clothesline and pegs.
            yield return Make("laundry-room", "Laundry Room", GroundKind.Suds, "#ffffff",
                Light("#fcf6f1", 1.15, "#dbd5d3", "#b4a8a3", "#7a6c67"), AmbientKind.Bubbles, 16,
                P("laundry-basket", 31.4, 508.5, "rose", scale: 1.65), P("detergent-bottle", 74.1, 509.8, "paintBlue", scale: 1.75), P("clothes-peg", 110.2, 509, "paintYellow", scale: 1.75),
                P("steam-iron", 319.5, 509, "teal", scale: 1.75), P("clothes-peg", 363, 504.3, "paintRed", scale: 1.75), P("washing-machine", 396, 509.1, "rose", scale: 1.3),
                P("clothes-peg", 46.2, 479.6, "woodLight", Medium, scale: 0.75), P("detergent-bottle", 90.4, 479, "paintGreen", Medium, scale: 0.65), P("clothes-peg", 332.2, 479.6, "paintBlue", Medium, scale: 0.75),
                P("detergent-bottle", 376.4, 479, "rose", Medium, scale: 0.65), P("clothes-peg", 4.7, 140, "woodLight", Medium, scale: 0.9), P("detergent-bottle", 415.4, 175, "paintGreen", Medium, scale: 0.75),
                P("clothes-peg", 4.7, 255, "paintBlue", Medium, scale: 0.9), P("detergent-bottle", 415.4, 290, "rose", Medium, scale: 0.75), P("clothes-peg", 4.7, 370, "woodLight", Medium, scale: 0.9),
                P("detergent-bottle", 415.4, 405, "paintGreen", Medium, scale: 0.75),
                P("clothesline", -35, 170, "rose", High, scale: 1.45), P("washing-machine", -100, 215, "paintBlue", High, scale: 1.8), P("wash-tub", -41, 262, "paintLilac", High, scale: 1.9),
                P("laundry-basket", -98.5, 320, "paintGreen", High, scale: 1.9), P("detergent-bottle", -39.5, 352, "gold", High, scale: 1.9), P("clothesline", -97, 420, "paintBlue", High, scale: 1.45),
                P("towel-stack", -38, 440, "petalPink", High, scale: 1.9), P("washing-machine", -105, 507.1, "teal", High, scale: 1.8), P("steam-iron", -34.5, 512, "paintRed", High, scale: 1.9),
                P("detergent-bottle", 459.5, 170, "gold", High, scale: 1.9), P("washing-machine", 517, 215, "teal", High, scale: 1.8), P("clothesline", 458, 262, "rose", High, scale: 1.45),
                P("laundry-basket", 523, 320, "paintGreen", High, scale: 1.9), P("towel-stack", 456.5, 352, "petalPink", High, scale: 1.9), P("wash-tub", 521.5, 420, "coral", High, scale: 1.9),
                P("wash-tub", 455, 440, "paintLilac", High, scale: 1.9), P("clothesline", 522, 510, "paintBlue", High, scale: 1.45), P("steam-iron", 459, 512, "paintRed", High, scale: 1.9));

            // Chores. Patterned tiles just mopped: a bucket and mop, a broom, a vacuum cleaner, clean dishes and a feather duster.
            yield return Make("tidy-home", "Tidy Home", GroundKind.Encaustic, "#ffffff",
                Light("#fcf6ef", 1.15, "#dbd5d0", "#b4a9a0", "#7a6d62"), AmbientKind.Bubbles, 8,
                P("mop-bucket", 27.2, 511.5, "paintBlue", scale: 1.25), P("feather-duster", 64, 512.4, "petalPink", scale: 1.6), P("trash-bin", 104.3, 509.8, "paintGreen", scale: 1.35),
                P("broom-dustpan", 312.9, 509.3, "paintRed", scale: 1.3), P("sponge-soap", 357.7, 503, "paintGreen", scale: 1.75), P("feather-duster", 397.4, 512.4, "teal", scale: 1.6),
                P("sponge-soap", 46.2, 479.7, "rose", Medium, scale: 0.8), P("feather-duster", 90.4, 478.5, "paintLilac", Medium, scale: 0.55), P("sponge-soap", 332.2, 479.7, "teal", Medium, scale: 0.8),
                P("sponge-soap", 376.4, 479.7, "rose", Medium, scale: 0.8), P("sponge-soap", 4.7, 140, "rose", Medium, scale: 0.5), P("feather-duster", 415.1, 175, "paintLilac", Medium, scale: 0.75),
                P("mop-bucket", 4.9, 255, "paintRed", Medium, scale: 0.5), P("sponge-soap", 415.3, 290, "teal", Medium, scale: 0.5), P("sponge-soap", 4.7, 370, "rose", Medium, scale: 0.5),
                P("feather-duster", 415.1, 405, "paintLilac", Medium, scale: 0.75),
                P("vacuum-cleaner", -35, 170, "paintRed", High, scale: 1.9), P("dish-rack", -100, 215, "paintBlue", High, scale: 1.9), P("mop-bucket", -41, 262, "teal", High, scale: 1.65),
                P("trash-bin", -98.5, 320, "paintGreen", High, scale: 1.85), P("broom-dustpan", -39.5, 352, "gold", High, scale: 1.8), P("vacuum-cleaner", -97, 420, "paintBlue", High, scale: 1.9),
                P("dish-rack", -38, 440, "coral", High, scale: 1.9), P("feather-duster", -105, 510, "petalYellow", High, scale: 1.9), P("trash-bin", -34.5, 508.9, "coral", High, scale: 1.85),
                P("broom-dustpan", 459.5, 170, "gold", High, scale: 1.8), P("feather-duster", 517, 215, "petalYellow", High, scale: 1.9), P("vacuum-cleaner", 458, 262, "paintRed", High, scale: 1.9),
                P("trash-bin", 523, 320, "paintGreen", High, scale: 1.85), P("dish-rack", 456.5, 352, "coral", High, scale: 1.9), P("mop-bucket", 521.5, 420, "paintLilac", High, scale: 1.65),
                P("mop-bucket", 455, 440, "teal", High, scale: 1.65), P("vacuum-cleaner", 522, 509.8, "paintBlue", High, scale: 1.9), P("trash-bin", 459, 508.9, "coral", High, scale: 1.85));

            // Weekend. Rows of little suns: tea for two, popcorn, a board game, a parasol, a guitar and a hammock under the lights.
            yield return Make("day-off", "Day Off", GroundKind.Sunrise, "#ffffff",
                Light("#fbf6ee", 1.15, "#dad6cf", "#b2aa9e", "#786e60"), AmbientKind.None, 0,
                P("teapot-set", 25.2, 506.2, "paintRed", scale: 1.5), P("popcorn-bucket", 68.4, 509.5, "paintRed", scale: 1.75), P("binoculars", 110.7, 509, "teal", scale: 1.75),
                P("guitar-stand", 303, 515.2, "pumpkin", scale: 1.3), P("backgammon", 343.6, 503, "paintRed", scale: 1.75), P("popcorn-bucket", 393.1, 509.5, "paintBlue", scale: 1.75),
                P("popcorn-bucket", 46.2, 478.9, "coral", Medium, scale: 0.65), P("binoculars", 90.4, 479.1, "paintBlue", Medium, scale: 0.85), P("popcorn-bucket", 332.2, 478.9, "paintGreen", Medium, scale: 0.65),
                P("popcorn-bucket", 376.4, 478.9, "coral", Medium, scale: 0.65), P("popcorn-bucket", 4.9, 140, "coral", Medium, 90, scale: 0.75), P("binoculars", 415, 175, "paintBlue", Medium, 90),
                P("popcorn-bucket", 4.9, 255, "paintGreen", Medium, 90, scale: 0.75), P("popcorn-bucket", 415.1, 290, "coral", Medium, 90, scale: 0.75), P("binoculars", 5, 370, "paintBlue", Medium, 90),
                P("popcorn-bucket", 415.1, 405, "paintGreen", Medium, 90, scale: 0.75),
                P("hammock", -35, 170, "paintBlue", High, scale: 1.3), P("beach-parasol", -100, 215, "paintRed", High, scale: 1.6), P("guitar-stand", -41, 262, "brick", High, scale: 1.65),
                P("string-lights", -98.5, 320, "coral", High, scale: 1.3), P("teapot-set", -39.5, 352, "paintBlue", High, scale: 1.8), P("hammock", -97, 420, "paintRed", High, scale: 1.3),
                P("beach-parasol", -38, 440, "teal", High, scale: 1.6), P("backgammon", -105, 509.2, "paintGreen", High, scale: 1.9), P("string-lights", -34.5, 512, "paintGreen", High, scale: 1.3),
                P("teapot-set", 459.5, 170, "paintBlue", High, scale: 1.8), P("backgammon", 517, 215, "paintGreen", High, scale: 1.9), P("hammock", 458, 262, "paintBlue", High, scale: 1.3),
                P("string-lights", 523, 320, "coral", High, scale: 1.3), P("beach-parasol", 456.5, 352, "teal", High, scale: 1.6), P("binoculars", 521.5, 420, "paintRed", High, scale: 1.9),
                P("guitar-stand", 455, 440, "brick", High, scale: 1.65), P("hammock", 522, 510, "paintRed", High, scale: 1.3), P("string-lights", 459, 512, "paintGreen", High, scale: 1.3));

            // Seasonal Chores. Four seasons patched together: jars of jam, grapes, a sheep, strings of peppers, firewood, hay and a cauldron.
            yield return Make("village-yard", "Village Yard", GroundKind.Seasons, "#ffffff",
                Light("#faf7ef", 1.15, "#d8d7d0", "#b0aba0", "#756f62"), AmbientKind.Leaves, 14,
                P("preserve-jars", 41.6, 509, "paintRed", scale: 1.75), P("grape-basket", 99.4, 507.6, "plum", scale: 1.65), P("sheep", 309, 509, "paintRed", scale: 1.45),
                P("preserve-jars", 351.2, 503, "gold", scale: 1.45), P("chopping-stump", 394.7, 509, "paintRed", scale: 1.45),
                P("preserve-jars", 46.2, 479.9, "paintBlue", Medium, scale: 0.85), P("grape-basket", 90.4, 479.3, "leafLight", Medium, scale: 0.65), P("preserve-jars", 332.2, 479.9, "paintGreen", Medium, scale: 0.85),
                P("grape-basket", 376.4, 479.3, "coral", Medium, scale: 0.65), P("preserve-jars", 4.8, 140, "paintBlue", Medium, 90, scale: 0.7), P("grape-basket", 415.4, 175, "leafLight", Medium, scale: 0.5),
                P("preserve-jars", 4.8, 255, "paintGreen", Medium, 90, scale: 0.7), P("grape-basket", 415.4, 290, "coral", Medium, scale: 0.5), P("preserve-jars", 4.8, 370, "paintBlue", Medium, 90, scale: 0.7),
                P("grape-basket", 415.4, 405, "leafLight", Medium, scale: 0.5),
                P("pepper-frame", -35, 170, "paintRed", High, scale: 1.9), P("hay-bale", -100, 215, "woodDark", High, scale: 1.85), P("sheep", -41, 262, "paintBlue", High, scale: 1.9),
                P("copper-cauldron", -98.5, 320, "paintRed", High, scale: 1.65), P("wood-stove", -39.5, 352, "paintRed", High, scale: 1.65), P("chopping-stump", -97, 420, "coral", High, scale: 1.9),
                P("pepper-frame", -38, 440, "rose", High, scale: 1.9), P("grape-basket", -105, 507.9, "plum", High, scale: 1.9), P("hay-bale", -34.5, 502.3, "woodDark", High, scale: 1.85),
                P("wood-stove", 459.5, 170, "paintRed", High, scale: 1.65), P("grape-basket", 517, 215, "plum", High, scale: 1.9), P("pepper-frame", 458, 262, "paintRed", High, scale: 1.9),
                P("copper-cauldron", 523, 320, "paintRed", High, scale: 1.65), P("pepper-frame", 456.5, 352, "rose", High, scale: 1.9), P("copper-cauldron", 521.5, 420, "plum", High, scale: 1.65),
                P("sheep", 455, 440, "paintBlue", High, scale: 1.9), P("chopping-stump", 522, 508.9, "coral", High, scale: 1.9), P("hay-bale", 459, 502.3, "woodDark", High, scale: 1.85));

            // Cafe. Coffee beans and cup rings: a moka pot, a paper cup, a pour-over, a cake under glass and a table for two.
            yield return Make("coffee-corner", "Coffee Corner", GroundKind.Beans, "#ffffff",
                Light("#fbf6f0", 1.15, "#d9d6d1", "#b2a9a1", "#786e64"), AmbientKind.None, 0,
                P("moka-pot", 29.7, 511.2, "paintRed", scale: 1.4), P("coffee-cup-togo", 69.3, 503, "paintGreen", scale: 1.75), P("cake-dome", 107.1, 509, "paintRed", scale: 1.35),
                P("pour-over", 312.1, 509, "coral", scale: 1.7), P("coffee-cup-togo", 349.1, 503, "paintRed", scale: 1.75), P("coffee-sack", 389.5, 509, "brick", scale: 1.75),
                P("coffee-cup-togo", 46.2, 479, "paintBlue", Medium, scale: 0.75), P("coffee-sack", 90.4, 479.8, "teal", Medium, scale: 0.7), P("coffee-cup-togo", 332.2, 479, "gold", Medium, scale: 0.75),
                P("moka-pot", 376.4, 478.8, "coral", Medium, scale: 0.5), P("coffee-cup-togo", 4.8, 140, "paintBlue", Medium, scale: 0.8), P("coffee-sack", 415.5, 175, "teal", Medium, scale: 0.5),
                P("coffee-cup-togo", 4.8, 255, "gold", Medium, scale: 0.8), P("moka-pot", 416.2, 290, "coral", Medium, scale: 0.5), P("coffee-cup-togo", 4.8, 370, "paintBlue", Medium, scale: 0.8),
                P("coffee-sack", 415.5, 405, "teal", Medium, scale: 0.5),
                P("bistro-set", -35, 170, "paintGreen", High, scale: 1.45), P("espresso-machine", -100, 215, "paintRed", High, scale: 1.8), P("coffee-sack", -41, 262, "paintBlue", High, scale: 1.9),
                P("sidewalk-board", -98.5, 320, "coral", High, scale: 1.9), P("cake-dome", -39.5, 352, "petalPink", High, scale: 1.9), P("bistro-set", -97, 420, "coral", High, scale: 1.45),
                P("espresso-machine", -38, 440, "teal", High, scale: 1.8), P("moka-pot", -105, 510, "gold", High, scale: 1.85), P("coffee-cup-togo", -34.5, 512, "brick", High, scale: 1.9),
                P("cake-dome", 459.5, 170, "petalPink", High, scale: 1.9), P("moka-pot", 517, 215, "gold", High, scale: 1.85), P("bistro-set", 458, 262, "paintGreen", High, scale: 1.45),
                P("sidewalk-board", 523, 320, "coral", High, scale: 1.9), P("espresso-machine", 456.5, 352, "teal", High, scale: 1.8), P("pour-over", 521.5, 420, "paintBlue", High, scale: 1.9),
                P("coffee-sack", 455, 440, "paintBlue", High, scale: 1.9), P("bistro-set", 522, 510, "coral", High, scale: 1.45), P("coffee-cup-togo", 459, 512, "brick", High, scale: 1.9));

            // Delivery. Bubble wrap underfoot: a scooter, a loaded hand truck, a sack of mail, a helmet, letters and a van.
            yield return Make("dispatch-depot", "Dispatch Depot", GroundKind.Bubblewrap, "#ffffff",
                Light("#faf7f1", 1.15, "#d7d6d5", "#afaaa5", "#736f6a"), AmbientKind.None, 0,
                P("courier-helmet", 27.5, 507.7, "coneOrange", scale: 1.6), P("mail-sack", 68.7, 508.7, "paintBlue", scale: 1.55), P("thermal-bag", 108.7, 509, "paintRed", scale: 1.55),
                P("parcel", 312.2, 509, "coral", scale: 1.75), P("hand-truck", 352.4, 512.9, "paintBlue", scale: 1.45), P("courier-helmet", 392.7, 507.7, "paintBlue", scale: 1.6),
                P("envelope-stack", 46.2, 479.9, "paintBlue", Medium, scale: 0.85), P("courier-helmet", 90.4, 479.9, "paintRed", Medium, scale: 0.7), P("mail-sack", 332.2, 479.4, "coral", Medium, scale: 0.6),
                P("envelope-stack", 376.4, 479.9, "teal", Medium, scale: 0.85), P("envelope-stack", 3.7, 140, "paintBlue", Medium, scale: 0.5), P("courier-helmet", 415.7, 175, "paintRed", Medium, scale: 0.5),
                P("mail-sack", 4.6, 255, "coral", Medium, scale: 0.55), P("envelope-stack", 416.3, 290, "teal", Medium, scale: 0.5), P("envelope-stack", 3.7, 370, "paintBlue", Medium, scale: 0.5),
                P("courier-helmet", 415.7, 405, "paintRed", Medium, scale: 0.5),
                P("delivery-scooter", -35, 170, "paintRed", High, scale: 1.7), P("delivery-van", -100, 215, "paintBlue", High, scale: 1.55), P("mail-sack", -41, 262, "paintRed", High, scale: 1.9),
                P("hand-truck", -98.5, 320, "coral", High, scale: 1.9), P("envelope-stack", -39.5, 352, "paintBlue", High, scale: 1.9), P("delivery-van", -97, 420, "gold", High, scale: 1.55),
                P("thermal-bag", -38, 440, "teal", High, scale: 1.9), P("delivery-scooter", -105, 510, "teal", High, scale: 1.7), P("parcel", -34.5, 508.7, "paintBlue", High, scale: 1.9),
                P("envelope-stack", 459.5, 170, "paintBlue", High, scale: 1.9), P("delivery-scooter", 517, 215, "teal", High, scale: 1.7), P("delivery-scooter", 458, 262, "paintRed", High, scale: 1.7),
                P("hand-truck", 523, 320, "coral", High, scale: 1.9), P("thermal-bag", 456.5, 352, "teal", High, scale: 1.9), P("courier-helmet", 521.5, 420, "coneOrange", High, scale: 1.9),
                P("mail-sack", 455, 440, "paintRed", High, scale: 1.9), P("delivery-van", 522, 510, "gold", High, scale: 1.55), P("parcel", 459, 508.7, "paintBlue", High, scale: 1.9));

            // Gym. A hall floor with the lines of three games: kettlebells, a ball, a mat, a treadmill, a bench and a bike.
            yield return Make("gym-hall", "Gym Hall", GroundKind.Court, "#ffffff",
                Light("#f9f7f1", 1.15, "#d5d7d3", "#adaba3", "#717067"), AmbientKind.None, 0,
                P("kettlebell", 24.2, 509, "paintRed", scale: 1.55), P("yoga-mat", 71.4, 503, "paintLilac", scale: 1.75), P("shaker-bottle", 114.7, 509, "paintBlue", scale: 1.75),
                P("exercise-ball", 312.6, 509, "coral", scale: 1.55), P("gym-bag", 364.3, 506, "paintBlue", scale: 1.75), P("shaker-bottle", 404.1, 509, "gold", scale: 1.75),
                P("shaker-bottle", 46.2, 479.2, "paintGreen", Medium, scale: 0.8), P("kettlebell", 90.4, 479.1, "paintBlue", Medium, scale: 0.6), P("shaker-bottle", 332.2, 479.2, "coral", Medium, scale: 0.8),
                P("kettlebell", 376.4, 479.1, "gold", Medium, scale: 0.6), P("shaker-bottle", 4.8, 140, "paintGreen", Medium, scale: 0.95), P("kettlebell", 415.3, 175, "paintBlue", Medium, scale: 0.6),
                P("shaker-bottle", 4.8, 255, "coral", Medium, scale: 0.95), P("kettlebell", 415.3, 290, "gold", Medium, scale: 0.6), P("shaker-bottle", 4.8, 370, "paintGreen", Medium, scale: 0.95),
                P("kettlebell", 415.3, 405, "paintBlue", Medium, scale: 0.6),
                P("treadmill", -35, 170, "paintRed", High, scale: 1.55), P("weight-bench", -100, 215, "paintBlue", High, scale: 1.4), P("kettlebell", -41, 262, "teal", High, scale: 1.9),
                P("exercise-bike", -98.5, 320, "paintYellow", High, scale: 1.9), P("exercise-ball", -39.5, 352, "paintLilac", High, scale: 1.9), P("weight-bench", -97, 420, "coral", High, scale: 1.4),
                P("treadmill", -38, 440, "paintBlue", High, scale: 1.55), P("gym-bag", -105, 510, "paintRed", High, scale: 1.85), P("yoga-mat", -34.5, 512, "teal", High, scale: 1.9),
                P("exercise-ball", 459.5, 170, "paintLilac", High, scale: 1.9), P("gym-bag", 517, 215, "paintRed", High, scale: 1.85), P("treadmill", 458, 262, "paintRed", High, scale: 1.55),
                P("exercise-bike", 523, 320, "paintYellow", High, scale: 1.9), P("treadmill", 456.5, 352, "paintBlue", High, scale: 1.55), P("exercise-bike", 521.5, 420, "coral", High, scale: 1.9),
                P("kettlebell", 455, 440, "teal", High, scale: 1.9), P("weight-bench", 522, 510, "coral", High, scale: 1.4), P("yoga-mat", 459, 512, "teal", High, scale: 1.9));

            // Symbols. A keyboard for a floor: key caps with arrows, a hash and a percent sign, a question mark and an exclamation mark.
            yield return Make("big-keyboard", "Big Keyboard", GroundKind.Keycaps, "#ffffff",
                Light("#faf6f3", 1.15, "#d7d6d8", "#afa9a9", "#746e6f"), AmbientKind.None, 0,
                P("question-mark", 18.3, 509, "paintBlue", scale: 1.55), P("arrow-keys", 65.5, 503, "paintLilac", scale: 1.55), P("hash-key", 114.7, 509, "coral", scale: 1.55),
                P("percent-key", 310.8, 508.7, "teal", scale: 1.75), P("exclamation-mark", 345.5, 514.5, "paintRed", scale: 1.65), P("enter-key", 387.2, 509, "paintBlue", scale: 1.75),
                P("exclamation-mark", 46.2, 478.6, "gold", Medium, scale: 0.55), P("exclamation-mark", 90.4, 478.6, "teal", Medium, scale: 0.55), P("hash-key", 332.2, 477.4, "paintGreen", Medium),
                P("exclamation-mark", 376.4, 478.6, "gold", Medium, scale: 0.55), P("hash-key", 4.7, 140, "paintGreen", Medium, scale: 0.55), P("exclamation-mark", 415.3, 175, "gold", Medium, scale: 0.85),
                P("percent-key", 4.7, 255, "paintRed", Medium, scale: 0.55), P("exclamation-mark", 415.3, 290, "teal", Medium, scale: 0.85), P("hash-key", 4.7, 370, "paintGreen", Medium, scale: 0.55),
                P("exclamation-mark", 415.3, 405, "gold", Medium, scale: 0.85),
                P("space-key", -35, 170, "paintBlue", High, scale: 1.35), P("question-mark", -100, 215, "coral", High, scale: 1.9), P("enter-key", -41, 262, "paintGreen", High, scale: 1.9),
                P("asterisk-sign", -98.5, 320, "gold", High, scale: 1.9), P("arrow-keys", -39.5, 352, "teal", High, scale: 1.35), P("exclamation-mark", -97, 420, "rose", High, scale: 1.9),
                P("percent-key", -38, 440, "paintLilac", High, scale: 1.9), P("hash-key", -105, 507.3, "paintYellow", High, scale: 1.9), P("question-mark", -34.5, 512, "plum", High, scale: 1.9),
                P("arrow-keys", 459.5, 170, "teal", High, scale: 1.35), P("hash-key", 517, 215, "paintYellow", High, scale: 1.9), P("space-key", 458, 262, "paintBlue", High, scale: 1.35),
                P("asterisk-sign", 523, 320, "gold", High, scale: 1.9), P("percent-key", 456.5, 352, "paintLilac", High, scale: 1.9), P("space-key", 521.5, 420, "coral", High, scale: 1.35),
                P("enter-key", 455, 440, "paintGreen", High, scale: 1.9), P("exclamation-mark", 522, 510, "rose", High, scale: 1.9), P("question-mark", 459, 512, "plum", High, scale: 1.9));
        }
    }
}
