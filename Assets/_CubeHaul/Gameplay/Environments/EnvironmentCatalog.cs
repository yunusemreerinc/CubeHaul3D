using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using CubeHaul.Gameplay.Grid;
using CubeHaul.Gameplay.Visual;
using CubeHaul.Levels.Json;

namespace CubeHaul.Gameplay.Environments
{
    /// <summary>The ambient particles of an environment (Task 39): none, or a few drifting things beside the board, on wide screens.</summary>
    public enum AmbientKind
    {
        None,
        Leaves,
        Petals,
        Dust,
        Snow,
        Bubbles,
        Confetti,
    }

    /// <summary>
    /// One piece of decoration (Task 39, docs/ENVIRONMENTS.md): a kind of prop (<see cref="PropKinds"/>) standing at a
    /// design point (its center, y down), turned by <see cref="Yaw"/> degrees, scaled, painted in a color of the shared
    /// <see cref="EnvironmentPalette"/>, and drawn from the quality level <see cref="Detail"/> up. Immutable.
    /// </summary>
    public sealed class PropPlacement
    {
        public PropPlacement(string kind, double x, double y, string color, QualityTier detail = QualityTier.Low, double yaw = 0, double scale = 1)
        {
            if (!PropKinds.IsKnown(kind)) throw new ArgumentException($"unknown prop kind \"{kind}\"", nameof(kind));
            if (!EnvironmentPalette.IsKnown(color)) throw new ArgumentException($"\"{color}\" is not an environment color", nameof(color));
            if (!(scale >= EnvironmentCatalog.MinScale && scale <= EnvironmentCatalog.MaxScale)) throw new ArgumentOutOfRangeException(nameof(scale));
            if (!(Math.Abs(yaw) <= 360)) throw new ArgumentOutOfRangeException(nameof(yaw));
            if (!(Math.Abs(x) <= EnvironmentCatalog.MaxReach && Math.Abs(y) <= EnvironmentCatalog.MaxReach)) throw new ArgumentOutOfRangeException(nameof(x));
            Kind = kind;
            X = x;
            Y = y;
            Color = color;
            Detail = detail;
            Yaw = yaw;
            Scale = scale;
        }

        public string Kind { get; }
        public double X { get; }
        public double Y { get; }
        public string Color { get; }
        /// <summary>The lowest quality level that draws this prop.</summary>
        public QualityTier Detail { get; }
        public double Yaw { get; }
        public double Scale { get; }

        public bool ContentEquals(PropPlacement o) =>
            o != null && Kind == o.Kind && X == o.X && Y == o.Y && Color == o.Color && Detail == o.Detail && Yaw == o.Yaw && Scale == o.Scale;

        public override string ToString() => FormattableString.Invariant($"{Kind} at ({X}, {Y})");
    }

    /// <summary>
    /// An environment's light (Task 39): the sun's color and strength (its direction is the game's, from the upper left,
    /// the same everywhere) and the three ambient colors. Kept to the shared light language
    /// (<see cref="EnvironmentRules.LightProblems"/>).
    /// </summary>
    public sealed class EnvironmentLight
    {
        public EnvironmentLight(PaletteColor sun, double intensity, PaletteColor sky, PaletteColor equator, PaletteColor ground)
        {
            Sun = sun;
            Intensity = intensity;
            Sky = sky;
            Equator = equator;
            Ground = ground;
        }

        public PaletteColor Sun { get; }
        public double Intensity { get; }
        public PaletteColor Sky { get; }
        public PaletteColor Equator { get; }
        public PaletteColor Ground { get; }

        public bool ContentEquals(EnvironmentLight o) =>
            o != null && Sun.Equals(o.Sun) && Intensity == o.Intensity && Sky.Equals(o.Sky) && Equator.Equals(o.Equator) && Ground.Equals(o.Ground);
    }

    /// <summary>
    /// A theme's surroundings (Task 39, docs/ENVIRONMENTS.md): the ground under the board, its tint, the light, a few
    /// ambient particles and the decoration around the play area. Only a look: nothing here reaches the game's rules,
    /// the routes or the taps. Immutable.
    /// </summary>
    public sealed class EnvironmentDefinition
    {
        public EnvironmentDefinition(string id, string name, GroundKind ground, PaletteColor groundTint, EnvironmentLight light,
            AmbientKind ambient, int ambientCount, IEnumerable<PropPlacement> props)
        {
            if (!EnvironmentCatalog.IsValidId(id)) throw new ArgumentException($"\"{id}\" is not an environment id (a-z, 0-9 and '-')", nameof(id));
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("no name", nameof(name));
            if (ambient == AmbientKind.None ? ambientCount != 0 : ambientCount < 1 || ambientCount > EnvironmentRules.MaxAmbient)
                throw new ArgumentOutOfRangeException(nameof(ambientCount));
            Id = id;
            Name = name;
            Ground = ground;
            GroundTint = groundTint;
            Light = light ?? throw new ArgumentNullException(nameof(light));
            Ambient = ambient;
            AmbientCount = ambientCount;
            Props = (props ?? Enumerable.Empty<PropPlacement>()).ToArray();
            if (Props.Count > EnvironmentRules.MaxProps) throw new ArgumentOutOfRangeException(nameof(props), $"{EnvironmentRules.MaxProps} props at most");
        }

        public string Id { get; }
        public string Name { get; }
        public GroundKind Ground { get; }
        /// <summary>Multiplies the ground texture's color (white: as it is); a theme's table tint multiplies it again.</summary>
        public PaletteColor GroundTint { get; }
        public EnvironmentLight Light { get; }
        public AmbientKind Ambient { get; }
        /// <summary>Ambient particles alive at once at full quality.</summary>
        public int AmbientCount { get; }
        public IReadOnlyList<PropPlacement> Props { get; }

        /// <summary>The props a quality level draws.</summary>
        public IEnumerable<PropPlacement> PropsFor(QualityTier tier) => Props.Where(p => EnvironmentRules.Draws(p, tier));

        public bool ContentEquals(EnvironmentDefinition o) =>
            o != null && Id == o.Id && Name == o.Name && Ground == o.Ground && GroundTint.Equals(o.GroundTint) && Light.ContentEquals(o.Light)
            && Ambient == o.Ambient && AmbientCount == o.AmbientCount && Props.Count == o.Props.Count
            && Props.Zip(o.Props, (a, b) => a.ContentEquals(b)).All(x => x);

        public override string ToString() => $"{Id} ({Name}, {Ground}, {Props.Count} props)";
    }

    /// <summary>
    /// The theme environments (Task 39, docs/ENVIRONMENTS.md), read from <c>Gameplay/Environments/environments.json</c>
    /// (identical to <see cref="Builtin"/>, a test checks): a theme names its environment in themes.json (visual
    /// "environment"); a theme without one, or naming one the catalog does not have, gets <see cref="Default"/>: the
    /// plain wooden table the game always had. Reading is strict: a file with anything wrong or unknown in it (a field
    /// such as "speed" or "hitbox", a prop in the play area, an unknown kind or color, a light off the shared language)
    /// is refused as a whole, with the reasons, and the game keeps <see cref="Builtin"/>. Engine-free.
    /// </summary>
    public sealed class EnvironmentCatalog
    {
        public const string Format = "cubehaul.environments";
        public const int SchemaVersion = 1;
        public const string DefaultId = "table";
        public const double MinScale = 0.5, MaxScale = 2.5;
        /// <summary>Props stand within this distance of the design origin.</summary>
        public const double MaxReach = 2000;

        static readonly Regex IdPattern = new Regex("^[a-z0-9]+(-[a-z0-9]+)*$");

        public static bool IsValidId(string id) => id != null && id.Length <= 40 && IdPattern.IsMatch(id);

        readonly List<EnvironmentDefinition> environments;

        public EnvironmentCatalog(IEnumerable<EnvironmentDefinition> environments)
        {
            this.environments = (environments ?? throw new ArgumentNullException(nameof(environments))).ToList();
            var ids = new HashSet<string>(StringComparer.Ordinal);
            foreach (EnvironmentDefinition e in this.environments)
                if (!ids.Add(e.Id)) throw new ArgumentException($"environment \"{e.Id}\" is listed twice");
            Default = Find(DefaultId) ?? throw new ArgumentException($"no \"{DefaultId}\" environment (the default)");
            if (Default.Props.Count > 0) throw new ArgumentException("the default environment is the plain table: no props");
        }

        public IReadOnlyList<EnvironmentDefinition> Environments => environments;
        /// <summary>The plain wooden table: no props, the game's own light.</summary>
        public EnvironmentDefinition Default { get; }

        public EnvironmentDefinition Find(string id)
        {
            if (id == null) return null;
            foreach (EnvironmentDefinition e in environments)
                if (string.Equals(e.Id, id, StringComparison.Ordinal)) return e;
            return null;
        }

        /// <summary>The environment of this id, else <see cref="Default"/> (no id, or one the catalog does not have).</summary>
        public EnvironmentDefinition Resolve(string id) => Find(id) ?? Default;

        public bool ContentEquals(EnvironmentCatalog o) =>
            o != null && environments.Count == o.environments.Count && environments.Zip(o.environments, (a, b) => a.ContentEquals(b)).All(x => x);

        // ---- The built-in environments ----

        static EnvironmentCatalog builtin;

        /// <summary>The game's environments (the file holds exactly these).</summary>
        public static EnvironmentCatalog Builtin => builtin ?? (builtin = MakeBuiltin());

        static EnvironmentLight Light(string sun, double intensity, string sky, string equator, string ground) =>
            new EnvironmentLight(PaletteColor.Parse(sun), intensity, PaletteColor.Parse(sky), PaletteColor.Parse(equator), PaletteColor.Parse(ground));

        static PropPlacement P(string kind, double x, double y, string color, QualityTier detail = QualityTier.Low, double yaw = 0, double scale = 1) =>
            new PropPlacement(kind, x, y, color, detail, yaw, scale);

        const QualityTier Low = QualityTier.Low, Medium = QualityTier.Medium, High = QualityTier.High;

        static EnvironmentCatalog MakeBuiltin()
        {
            var table = new EnvironmentDefinition(DefaultId, "Table", GroundKind.Wood, PaletteColor.Parse("#ffffff"),
                Light("#fff5e6", 1.15, "#dbd6cc", "#b8a899", "#806b5c"), AmbientKind.None, 0, null);

            // Animals: natural life. Sun-warmed grass, trees, bushes, rocks and a log; a pond and more trees on wide screens.
            var wild = new EnvironmentDefinition("wild", "Wild", GroundKind.Grass, PaletteColor.Parse("#f3ecd2"),
                Light("#fff3e2", 1.18, "#dcd8c4", "#b9ae98", "#7d6d58"), AmbientKind.Leaves, 14, new[]
                {
                    P(PropKinds.Tree, 40, 506, "leaf"), P(PropKinds.Rock, 80, 512, "stone"), P(PropKinds.Bush, 116, 510, "leafDark"),
                    P(PropKinds.Rock, 318, 512, "stoneDark", Low, 30), P(PropKinds.Bush, 346, 512, "leaf"), P(PropKinds.Tree, 384, 506, "savanna"),
                    P(PropKinds.Grass, 5, 150, "leafDark", Medium), P(PropKinds.Grass, 5, 330, "leaf", Medium), P(PropKinds.Grass, 415, 240, "leafDark", Medium),
                    P(PropKinds.Grass, 415, 410, "leaf", Medium), P(PropKinds.Grass, 62, 470, "leaf", Medium), P(PropKinds.Rock, 100, 474, "stone", Medium),
                    P(PropKinds.Grass, 300, 472, "leafDark", Medium), P(PropKinds.Log, 360, 476, "bark", Medium, 8), P(PropKinds.Rock, 403, 476, "stoneDark", Medium, -20),
                    P(PropKinds.Tree, -34, 330, "leafDark", High, 0, 1.1), P(PropKinds.Tree, 470, 300, "savanna", High), P(PropKinds.Pond, -64, 250, "water", High),
                    P(PropKinds.Tree, -40, 120, "leaf", High, 0, 1.2), P(PropKinds.Tree, -36, 400, "leafDark", High), P(PropKinds.Rock, -24, 470, "stone", High),
                    P(PropKinds.Tree, 462, 196, "savanna", High, 0, 1.2), P(PropKinds.Rock, 446, 330, "stoneDark", High, 15), P(PropKinds.Bush, 458, 440, "leaf", High),
                    P(PropKinds.Log, 478, 500, "bark", High, 70), P(PropKinds.Bush, -64, 500, "leafDark", High),
                });

            // Nature: the garden. A fresh lawn, flower beds and clipped hedges, white pickets along the board, stepping stones.
            var garden = new EnvironmentDefinition("garden", "Garden", GroundKind.Grass, PaletteColor.Parse("#ffffff"),
                Light("#fff8ec", 1.15, "#d8dfd0", "#b3b59c", "#6f7458"), AmbientKind.Petals, 16, new[]
                {
                    P(PropKinds.Flowerbed, 54, 505, "petalPink"), P(PropKinds.Hedge, 112, 514, "leafDark"), P(PropKinds.Flower, 16, 516, "petalLilac"),
                    P(PropKinds.Hedge, 326, 514, "leafDark"), P(PropKinds.Flowerbed, 370, 505, "petalYellow"), P(PropKinds.Flower, 406, 517, "petalPink"),
                    P(PropKinds.Fence, 5, 120, "fenceWhite", Medium, 90), P(PropKinds.Fence, 5, 250, "fenceWhite", Medium, 90), P(PropKinds.Fence, 5, 380, "fenceWhite", Medium, 90),
                    P(PropKinds.Fence, 415, 120, "fenceWhite", Medium, 90), P(PropKinds.Fence, 415, 250, "fenceWhite", Medium, 90), P(PropKinds.Fence, 415, 380, "fenceWhite", Medium, 90),
                    P(PropKinds.Stone, 36, 472, "stone", Medium), P(PropKinds.Stone, 66, 476, "stone", Medium, 20), P(PropKinds.Stone, 394, 474, "stone", Medium, -15),
                    P(PropKinds.Flowerbed, 120, 482, "petalLilac", Medium), P(PropKinds.Flowerbed, 302, 482, "petalYellow", Medium),
                    P(PropKinds.Hedge, -40, 260, "leaf", High, 90), P(PropKinds.Tree, -40, 150, "leaf", High), P(PropKinds.Tree, 462, 300, "leafLight", High, 0, 1.1),
                    P(PropKinds.Bench, -40, 420, "woodLight", High, 90), P(PropKinds.Flower, -20, 330, "petalYellow", High), P(PropKinds.Flower, 440, 130, "petalLilac", High),
                    P(PropKinds.Flowerbed, 470, 470, "petalPink", High, 90), P(PropKinds.Pine, -60, 496, "leafDark", High),
                });

            // Cars: a miniature town and garage. Pale paving, street lamps, cones, hydrants and benches; houses and
            // garages on wide screens.
            var town = new EnvironmentDefinition("town", "Town", GroundKind.Tiles, PaletteColor.Parse("#f4f4f6"),
                Light("#f7f8ff", 1.12, "#d6dae2", "#adb0b6", "#73767c"), AmbientKind.None, 0, new[]
                {
                    P(PropKinds.Lamp, 20, 510, "metal"), P(PropKinds.Hydrant, 60, 514, "paintRed"), P(PropKinds.Cone, 112, 516, "coneOrange"),
                    P(PropKinds.Cone, 132, 510, "coneOrange"), P(PropKinds.Cone, 304, 512, "coneOrange"), P(PropKinds.Bench, 352, 514, "woodDark"),
                    P(PropKinds.Lamp, 400, 510, "metal"),
                    P(PropKinds.Bench, 80, 478, "woodDark", Medium), P(PropKinds.Cone, 300, 474, "coneOrange", Medium), P(PropKinds.Hydrant, 380, 474, "paintRed", Medium),
                    P(PropKinds.Fence, 5, 160, "metal", Medium, 90), P(PropKinds.Fence, 5, 340, "metal", Medium, 90),
                    P(PropKinds.Fence, 415, 160, "metal", Medium, 90), P(PropKinds.Fence, 415, 340, "metal", Medium, 90),
                    P(PropKinds.House, -48, 110, "roofRed", High), P(PropKinds.House, -46, 320, "roofBlue", High),
                    P(PropKinds.Garage, 470, 250, "paintBlue", High, 90), P(PropKinds.House, 470, 362, "roofRed", High),
                    P(PropKinds.House, -40, 200, "roofBlue", High), P(PropKinds.Garage, -52, 400, "paintRed", High, 90),
                    P(PropKinds.Lamp, -15, 300, "metal", High), P(PropKinds.Hydrant, -15, 100, "paintRed", High), P(PropKinds.Cone, -20, 480, "coneOrange", High),
                    P(PropKinds.House, 466, 150, "roofRed", High), P(PropKinds.Lamp, 435, 300, "metal", High), P(PropKinds.Cone, 440, 480, "coneOrange", High),
                    P(PropKinds.Bench, 478, 420, "woodDark", High, 90),
                });

            // Letters: a toy and study desk. The table's own wood, pencils and crayons, an eraser, toy letter blocks, a mug,
            // a ruler and a notebook.
            var desk = new EnvironmentDefinition("desk", "Desk", GroundKind.Wood, PaletteColor.Parse("#ffffff"),
                Light("#fff3e3", 1.12, "#ddd6cf", "#b9aa9c", "#7f6a5d"), AmbientKind.Dust, 10, new[]
                {
                    P(PropKinds.Block, 24, 508, "paintBlue"), P(PropKinds.Pencil, 72, 510, "paintYellow", Low, 20), P(PropKinds.Eraser, 126, 514, "eraserPink"),
                    P(PropKinds.Crayon, 312, 520, "paintRed"), P(PropKinds.Mug, 336, 510, "paintGreen"), P(PropKinds.Block, 378, 510, "paintRed"),
                    P(PropKinds.Block, 398, 498, "paintYellow", Low, 15),
                    P(PropKinds.Ruler, 80, 474, "woodLight", Medium), P(PropKinds.Notebook, 352, 482, "paintBlue", Medium, -8), P(PropKinds.Block, 40, 478, "paintGreen", Medium),
                    P(PropKinds.Crayon, 5, 200, "paintGreen", Medium, 90), P(PropKinds.Crayon, 415, 320, "paintBlue", Medium, 90),
                    P(PropKinds.Eraser, 300, 474, "eraserPink", Medium, -12),
                    P(PropKinds.Notebook, -52, 250, "paintRed", High, 6), P(PropKinds.Mug, 455, 120, "paintBlue", High), P(PropKinds.Pencil, -30, 420, "paintGreen", High, 80),
                    P(PropKinds.Block, 460, 400, "paintLilac", High), P(PropKinds.Block, 472, 384, "paintYellow", High, 20), P(PropKinds.Eraser, 440, 260, "eraserPink", High),
                    P(PropKinds.Crayon, -20, 120, "paintYellow", High, 30), P(PropKinds.Notebook, 470, 200, "paintGreen", High, 4), P(PropKinds.Mug, -66, 500, "paintRed", High),
                });

            // Numbers: a colorful workshop. Warm floor tiles, paint cans and jars, toolboxes, brushes and crayons.
            var workshop = new EnvironmentDefinition("workshop", "Workshop", GroundKind.Tiles, PaletteColor.Parse("#f7efe4"),
                Light("#fffaf2", 1.16, "#dcd9e0", "#b6aeb4", "#78707a"), AmbientKind.Dust, 12, new[]
                {
                    P(PropKinds.Can, 30, 510, "paintRed"), P(PropKinds.Can, 56, 516, "paintBlue"), P(PropKinds.Toolbox, 110, 512, "paintGreen"),
                    P(PropKinds.Jar, 320, 514, "paintYellow"), P(PropKinds.Can, 366, 510, "paintYellow"), P(PropKinds.Brush, 395, 520, "woodLight"),
                    P(PropKinds.Toolbox, 388, 480, "paintRed", Medium), P(PropKinds.Brush, 84, 476, "woodLight", Medium, 10), P(PropKinds.Can, 124, 482, "paintGreen", Medium),
                    P(PropKinds.Jar, 302, 476, "paintBlue", Medium), P(PropKinds.Crayon, 5, 300, "paintYellow", Medium, 90), P(PropKinds.Crayon, 415, 180, "paintRed", Medium, 90),
                    P(PropKinds.Jar, 30, 476, "paintLilac", Medium),
                    P(PropKinds.Can, -20, 150, "paintLilac", High), P(PropKinds.Can, -36, 172, "paintBlue", High), P(PropKinds.Toolbox, -46, 300, "paintBlue", High, 90),
                    P(PropKinds.Jar, 440, 120, "paintRed", High), P(PropKinds.Jar, 452, 134, "paintGreen", High), P(PropKinds.Toolbox, 466, 420, "paintYellow", High, 90),
                    P(PropKinds.Brush, -30, 470, "woodDark", High, 70), P(PropKinds.Block, 450, 250, "paintBlue", High), P(PropKinds.Toolbox, -44, 410, "paintLilac", High, 90),
                    P(PropKinds.Can, 478, 500, "paintRed", High),
                });

            // Fruits: an orchard in clover: laden trees, a fruit stall, baskets and big ripe fruit.
            var orchard = new EnvironmentDefinition("orchard", "Orchard", GroundKind.Clover, PaletteColor.Parse("#ffffff"),
                Light("#fcf5ef", 1.15, "#dcd5d1", "#b5a8a1", "#7c6b64"), AmbientKind.Petals, 14, new[]
                {
                    P("fruit-tree", 29.3, 509, "paintRed", scale: 1.15), P("strawberry", 70.6, 503, "paintRed", scale: 1.75), P("pineapple", 108.8, 511.8, "gold", scale: 1.55),
                    P("fruit-basket", 306.3, 509, "paintRed", scale: 1.45), P("watermelon", 351.1, 507.2, "paintRed", scale: 1.7), P("cherries", 397.3, 509, "paintRed", scale: 1.7),
                    P("cherries", 46.2, 479.9, "paintRed", Medium, scale: 0.8), P("grapes", 90.4, 478.9, "plum", Medium, scale: 0.75), P("strawberry", 332.2, 479.8, "paintRed", Medium, scale: 0.8),
                    P("cherries", 376.4, 479.9, "paintRed", Medium, scale: 0.8), P("cherries", 4.8, 140, "paintRed", Medium, 90), P("grapes", 414.6, 175, "plum", Medium, 90),
                    P("strawberry", 4.6, 255, "paintRed", Medium, scale: 0.7), P("cherries", 415.2, 290, "paintRed", Medium, 90), P("grapes", 5.4, 370, "plum", Medium, 90),
                    P("strawberry", 415.4, 405, "paintRed", Medium, scale: 0.7),
                    P("fruit-tree", -35, 170, "pumpkin", High, scale: 1.6), P("fruit-stall", -100, 215, "paintRed", High, scale: 1.6), P("watermelon", -41, 262, "paintRed", High, scale: 1.85),
                    P("fruit-basket", -98.5, 320, "coral", High, scale: 1.9), P("banana", -39.5, 352, "paintYellow", High, scale: 1.9), P("fruit-tree", -97, 420, "rose", High, scale: 1.6),
                    P("pineapple", -38, 440, "gold", High, scale: 1.9), P("grapes", -105, 510, "plum", High, scale: 1.9), P("ladder", -34.5, 512, "woodLight", High, scale: 1.9),
                    P("banana", 459.5, 170, "paintYellow", High, scale: 1.9), P("grapes", 517, 215, "plum", High, scale: 1.9), P("fruit-tree", 458, 262, "pumpkin", High, scale: 1.6),
                    P("fruit-basket", 523, 320, "coral", High, scale: 1.9), P("pineapple", 456.5, 352, "gold", High, scale: 1.9), P("citrus-slice", 521.5, 420, "paintYellow", High, scale: 1.9),
                    P("watermelon", 455, 440, "paintRed", High, scale: 1.85), P("fruit-tree", 522, 506.8, "rose", High, scale: 1.6), P("ladder", 459, 512, "woodLight", High, scale: 1.9),
                });

            // Food: a picnic on a checked cloth: a basket, pizza, burgers and something sweet.
            var picnic = new EnvironmentDefinition("picnic", "Picnic", GroundKind.Gingham, PaletteColor.Parse("#ffffff"),
                Light("#fcf6ef", 1.15, "#dbd5d0", "#b4a9a0", "#7a6d62"), AmbientKind.None, 0, new[]
                {
                    P("burger", 30.8, 508.7, "paintRed", scale: 1.5), P("soda-cup", 71.4, 512.3, "paintRed", scale: 1.7), P("fries", 108.1, 511.5, "paintRed", scale: 1.75),
                    P("ice-cream-cone", 300, 512.7, "petalPink", scale: 1.35), P("pizza", 344.2, 501.2, "paintRed", scale: 1.7), P("donut", 396.7, 508, "rose", scale: 1.7),
                    P("sauce-bottle", 46.2, 478.8, "paintRed", Medium, scale: 0.7), P("donut", 90.4, 477.7, "petalPink", Medium), P("soda-cup", 298.4, 479, "paintBlue", Medium, scale: 0.6),
                    P("sauce-bottle", 407.6, 478.8, "gold", Medium, scale: 0.7), P("sauce-bottle", 5.5, 140, "paintRed", Medium), P("donut", 415.3, 175, "petalPink", Medium, scale: 0.5),
                    P("soda-cup", 4.8, 255, "paintBlue", Medium, scale: 0.8), P("sauce-bottle", 414.5, 290, "gold", Medium), P("sauce-bottle", 5.5, 370, "paintRed", Medium),
                    P("donut", 415.3, 405, "petalPink", Medium, scale: 0.5),
                    P("picnic-basket", -35, 170, "paintRed", High, scale: 1.9), P("pizza", -100, 215, "coral", High, scale: 1.5), P("ice-cream-cone", -41, 262, "mint", High, scale: 1.75),
                    P("burger", -98.5, 320, "paintRed", High, scale: 1.9), P("fries", -39.5, 352, "paintBlue", High, scale: 1.9), P("donut", -97, 420, "rose", High, scale: 1.9),
                    P("hot-dog", -38, 440, "coral", High, scale: 1.75), P("soda-cup", -105, 510, "teal", High, scale: 1.9), P("picnic-basket", -34.5, 508.8, "paintRed", High, scale: 1.9),
                    P("fries", 459.5, 170, "paintBlue", High, scale: 1.9), P("soda-cup", 517, 215, "teal", High, scale: 1.9), P("ice-cream-cone", 458, 262, "mint", High, scale: 1.75),
                    P("donut", 523, 320, "rose", High, scale: 1.9), P("picnic-basket", 456.5, 352, "paintRed", High, scale: 1.9), P("burger", 521.5, 420, "paintRed", High, scale: 1.9),
                    P("hot-dog", 455, 440, "coral", High, scale: 1.75), P("pizza", 522, 504, "coral", High, scale: 1.5), P("fries", 459, 512, "paintBlue", High, scale: 1.9),
                });

            return new EnvironmentCatalog(new[] { table, wild, garden, town, desk, workshop, orchard, picnic }.Concat(ShelfEnvironments.All()));
        }

        // ---- The file ----

        static readonly string[] RootFields = { "format", "schemaVersion", "default", "environments" };
        static readonly string[] EnvironmentFields = { "id", "name", "ground", "groundTint", "light", "ambient", "props" };
        static readonly string[] LightFields = { "sun", "intensity", "sky", "equator", "ground" };
        static readonly string[] AmbientFields = { "kind", "count" };
        static readonly string[] PropFields = { "kind", "x", "y", "color", "detail", "yaw", "scale" };

        public static string GroundName(GroundKind g) => g.ToString().ToLowerInvariant();
        public static string AmbientName(AmbientKind a) => a.ToString().ToLowerInvariant();
        public static string DetailName(QualityTier t) => t.ToString().ToLowerInvariant();

        static bool TryEnum<T>(string text, out T value) where T : struct
        {
            value = default;
            if (string.IsNullOrEmpty(text) || text != text.ToLowerInvariant()) return false;
            foreach (T v in Enum.GetValues(typeof(T)))
                if (v.ToString().ToLowerInvariant() == text)
                {
                    value = v;
                    return true;
                }
            return false;
        }

        /// <summary>The file's text (Read then Write gives the file back).</summary>
        public static string Write(EnvironmentCatalog catalog)
        {
            if (catalog == null) throw new ArgumentNullException(nameof(catalog));
            var sb = new StringBuilder();
            sb.Append("{\n  \"format\": ");
            JsonWriter.WriteString(sb, Format);
            sb.Append(",\n  \"schemaVersion\": ").Append(SchemaVersion.ToString(CultureInfo.InvariantCulture));
            sb.Append(",\n  \"default\": ");
            JsonWriter.WriteString(sb, DefaultId);
            sb.Append(",\n  \"environments\": [");
            for (int i = 0; i < catalog.environments.Count; i++)
            {
                EnvironmentDefinition e = catalog.environments[i];
                sb.Append(i == 0 ? "\n" : ",\n").Append("    {\n      \"id\": ");
                JsonWriter.WriteString(sb, e.Id);
                sb.Append(", \"name\": ");
                JsonWriter.WriteString(sb, e.Name);
                sb.Append(", \"ground\": ");
                JsonWriter.WriteString(sb, GroundName(e.Ground));
                sb.Append(", \"groundTint\": ");
                JsonWriter.WriteString(sb, e.GroundTint.ToString());
                EnvironmentLight l = e.Light;
                sb.Append(",\n      \"light\": { \"sun\": ");
                JsonWriter.WriteString(sb, l.Sun.ToString());
                sb.Append(", \"intensity\": ").Append(JsonWriter.FormatNumber(l.Intensity));
                sb.Append(", \"sky\": ");
                JsonWriter.WriteString(sb, l.Sky.ToString());
                sb.Append(", \"equator\": ");
                JsonWriter.WriteString(sb, l.Equator.ToString());
                sb.Append(", \"ground\": ");
                JsonWriter.WriteString(sb, l.Ground.ToString());
                sb.Append(" },\n      \"ambient\": { \"kind\": ");
                JsonWriter.WriteString(sb, AmbientName(e.Ambient));
                sb.Append(", \"count\": ").Append(e.AmbientCount.ToString(CultureInfo.InvariantCulture));
                sb.Append(" },\n      \"props\": [");
                for (int k = 0; k < e.Props.Count; k++)
                {
                    PropPlacement p = e.Props[k];
                    sb.Append(k == 0 ? "\n" : ",\n").Append("        { \"kind\": ");
                    JsonWriter.WriteString(sb, p.Kind);
                    sb.Append(", \"x\": ").Append(JsonWriter.FormatNumber(p.X));
                    sb.Append(", \"y\": ").Append(JsonWriter.FormatNumber(p.Y));
                    sb.Append(", \"color\": ");
                    JsonWriter.WriteString(sb, p.Color);
                    sb.Append(", \"detail\": ");
                    JsonWriter.WriteString(sb, DetailName(p.Detail));
                    if (p.Yaw != 0) sb.Append(", \"yaw\": ").Append(JsonWriter.FormatNumber(p.Yaw));
                    if (p.Scale != 1) sb.Append(", \"scale\": ").Append(JsonWriter.FormatNumber(p.Scale));
                    sb.Append(" }");
                }
                sb.Append(e.Props.Count > 0 ? "\n      ]\n    }" : "]\n    }");
            }
            sb.Append("\n  ]\n}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Reads an environments file. Null (and the reasons in <paramref name="problems"/>) when anything in it is wrong
        /// or unknown: the whole file is refused, never half used.
        /// </summary>
        public static EnvironmentCatalog Read(string text, out IReadOnlyList<string> problems)
        {
            var list = new List<string>();
            problems = list;
            JsonValue root;
            try
            {
                root = JsonParser.Parse(text ?? "");
            }
            catch (Exception e)
            {
                list.Add("not JSON: " + e.Message);
                return null;
            }
            if (!root.IsObject || root.Get("format")?.String != Format)
            {
                list.Add($"not an environments file (format \"{Format}\")");
                return null;
            }
            Unknown(root, RootFields, "the file", list);
            JsonValue version = root.Get("schemaVersion");
            if (version == null || !version.IsInteger || version.Number < 1 || version.Number > SchemaVersion)
                list.Add($"schemaVersion must be 1..{SchemaVersion}");
            if (root.Get("default")?.String != DefaultId) list.Add($"default must be \"{DefaultId}\"");
            JsonValue envs = root.Get("environments");
            if (envs == null || !envs.IsArray)
            {
                list.Add("no environments list");
                return null;
            }
            var read = new List<EnvironmentDefinition>();
            var ids = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < envs.Items.Count; i++)
            {
                EnvironmentDefinition e = ReadEnvironment(envs.Items[i], $"environment {i + 1}", list);
                if (e == null) continue;
                if (!ids.Add(e.Id)) list.Add($"environment \"{e.Id}\" is listed twice");
                else read.Add(e);
            }
            EnvironmentDefinition table = read.FirstOrDefault(e => e.Id == DefaultId);
            if (table == null) list.Add($"no \"{DefaultId}\" environment (the default)");
            else if (table.Props.Count > 0) list.Add("the default environment is the plain table: no props");
            return list.Count == 0 ? new EnvironmentCatalog(read) : null;
        }

        static void Unknown(JsonValue o, string[] known, string where, List<string> problems)
        {
            foreach (KeyValuePair<string, JsonValue> m in o.Members)
                if (Array.IndexOf(known, m.Key) < 0) problems.Add($"{where}: unknown field \"{m.Key}\" (an environment is only a look)");
        }

        static EnvironmentDefinition ReadEnvironment(JsonValue v, string where, List<string> problems)
        {
            if (!v.IsObject)
            {
                problems.Add(where + " is not an object");
                return null;
            }
            int before = problems.Count;
            string id = v.Get("id")?.String;
            if (!IsValidId(id)) problems.Add($"{where}: id \"{id}\" is not an environment id (a-z, 0-9 and '-')");
            else where = $"environment \"{id}\"";
            Unknown(v, EnvironmentFields, where, problems);
            string name = v.Get("name")?.String;
            if (string.IsNullOrWhiteSpace(name)) problems.Add(where + " has no name");
            if (!TryEnum(v.Get("ground")?.String, out GroundKind ground)) problems.Add($"{where}: ground must be one of {string.Join(", ", Enum.GetNames(typeof(GroundKind))).ToLowerInvariant()}");
            PaletteColor tint = Color(v, "groundTint", where, problems);
            EnvironmentLight light = ReadLight(v.Get("light"), where, problems);
            AmbientKind ambient = AmbientKind.None;
            int count = 0;
            JsonValue a = v.Get("ambient");
            if (a == null || !a.IsObject) problems.Add(where + " has no ambient object");
            else
            {
                Unknown(a, AmbientFields, where + " ambient", problems);
                if (!TryEnum(a.Get("kind")?.String, out ambient)) problems.Add($"{where}: ambient kind must be one of {string.Join(", ", Enum.GetNames(typeof(AmbientKind))).ToLowerInvariant()}");
                JsonValue c = a.Get("count");
                if (c == null || !c.IsInteger || c.Number < 0 || c.Number > EnvironmentRules.MaxAmbient)
                    problems.Add($"{where}: ambient count must be 0..{EnvironmentRules.MaxAmbient}");
                else count = (int)c.Number;
                if ((ambient == AmbientKind.None) != (count == 0)) problems.Add($"{where}: ambient \"none\" has count 0, and only it");
            }
            var props = new List<PropPlacement>();
            JsonValue list = v.Get("props");
            if (list == null || !list.IsArray) problems.Add(where + " has no props list");
            else
            {
                if (list.Items.Count > EnvironmentRules.MaxProps) problems.Add($"{where}: {EnvironmentRules.MaxProps} props at most");
                for (int k = 0; k < list.Items.Count; k++)
                {
                    PropPlacement p = ReadProp(list.Items[k], $"{where} prop {k + 1}", problems);
                    if (p != null) props.Add(p);
                }
            }
            if (problems.Count > before) return null;
            return new EnvironmentDefinition(id, name, ground, tint, light, ambient, count, props);
        }

        static EnvironmentLight ReadLight(JsonValue l, string where, List<string> problems)
        {
            if (l == null || !l.IsObject)
            {
                problems.Add(where + " has no light object");
                return null;
            }
            int before = problems.Count;
            Unknown(l, LightFields, where + " light", problems);
            PaletteColor sun = Color(l, "sun", where + " light", problems);
            JsonValue i = l.Get("intensity");
            double intensity = i != null && i.Kind == JsonKind.Number ? i.Number : double.NaN;
            PaletteColor sky = Color(l, "sky", where + " light", problems), equator = Color(l, "equator", where + " light", problems),
                ground = Color(l, "ground", where + " light", problems);
            if (problems.Count > before) return null;
            var light = new EnvironmentLight(sun, intensity, sky, equator, ground);
            foreach (string p in EnvironmentRules.LightProblems(light)) problems.Add($"{where}: {p}");
            return problems.Count > before ? null : light;
        }

        static PropPlacement ReadProp(JsonValue v, string where, List<string> problems)
        {
            if (!v.IsObject)
            {
                problems.Add(where + " is not an object");
                return null;
            }
            int before = problems.Count;
            Unknown(v, PropFields, where, problems);
            string kind = v.Get("kind")?.String;
            if (!PropKinds.IsKnown(kind)) problems.Add($"{where}: unknown kind \"{kind}\"");
            double x = Number(v, "x", where, problems, double.NaN), y = Number(v, "y", where, problems, double.NaN);
            if (!(Math.Abs(x) <= MaxReach && Math.Abs(y) <= MaxReach)) problems.Add($"{where}: x and y must be within {MaxReach} of the origin");
            string color = v.Get("color")?.String;
            if (!EnvironmentPalette.IsKnown(color)) problems.Add($"{where}: \"{color}\" is not a color of the shared palette");
            QualityTier detail = QualityTier.Low;
            if (!TryEnum(v.Get("detail")?.String, out detail)) problems.Add($"{where}: detail must be one of low, medium, high");
            double yaw = v.Has("yaw") ? Number(v, "yaw", where, problems, 0) : 0;
            if (!(Math.Abs(yaw) <= 360)) problems.Add($"{where}: yaw must be -360..360");
            double scale = v.Has("scale") ? Number(v, "scale", where, problems, 1) : 1;
            if (!(scale >= MinScale && scale <= MaxScale)) problems.Add($"{where}: scale must be {MinScale}..{MaxScale}");
            if (problems.Count > before) return null;
            var p = new PropPlacement(kind, x, y, color, detail, yaw, scale);
            if (!EnvironmentRules.IsClear(p)) problems.Add($"{where}: {p} stands in the play area (board, ramp, slots or tray)");
            return problems.Count > before ? null : p;
        }

        static double Number(JsonValue o, string key, string where, List<string> problems, double fallback)
        {
            JsonValue n = o.Get(key);
            if (n != null && n.Kind == JsonKind.Number && !double.IsNaN(n.Number) && !double.IsInfinity(n.Number)) return n.Number;
            problems.Add($"{where}: {key} is not a number");
            return fallback;
        }

        static PaletteColor Color(JsonValue o, string key, string where, List<string> problems)
        {
            JsonValue c = o.Get(key);
            if (c != null && c.Kind == JsonKind.String && PaletteColor.TryParse(c.String, out PaletteColor parsed) && c.String == parsed.ToString()) return parsed;
            problems.Add($"{where}: {key} is not a #rrggbb color");
            return default;
        }
    }
}
