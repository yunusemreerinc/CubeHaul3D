using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Themes;
using CubeHaul.Levels;
using CubeHaul.Levels.Editing;
using CubeHaul.Levels.Generation;
using CubeHaul.Levels.Images;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Task 22 acceptance (docs/LEVEL_PACK.md): new levels, each its own level file made from a picture with the Level
    /// Editor's code: the starter pack (five per theme for Animals, Nature, Cars and Letters) and the digits 0 to 9
    /// (cube-hunt's design). Each has a baked tray that the editor gives again from the
    /// picture and settings, a valid grid, and is solved by the game's greedy check and played to the win by the game's
    /// session. Difficulty rises within every theme; the earlier levels are all kept; every preview matches its level.
    /// </summary>
    public class StarterPackTests
    {
        const double Dt = 1 / 60.0;

        // Every level and theme, in the game and on the shelf: a shelved pack is still checked whole (its per-level
        // cases run for the game's levels only).
        static LevelRepository Repo() => TestLevels.Everything;
        static ThemeSet Themes() => TestLevels.AllThemes;

        /// <summary>
        /// The board of every classic level, in the game and on the shelf: 48 x 48, every cell filled. Pictures drawn at another
        /// size were grown to it, the drawing as it was (docs/LEVEL_PACK.md §1.2, §1.6).
        /// </summary>
        static void AssertFull48x48(LevelDefinition level) =>
            Assert.That((level.Picture.Width, level.Picture.Height, level.Picture.CubeCount), Is.EqualTo((48, 48, 48 * 48)), level.LevelId);

        [Test]
        public void EveryClassicLevelInTheGameIs48By48AndItsDifficultiesToo()
        {
            string[] classic = TestLevels.Themes.Themes.SelectMany(t => t.LevelIds).Where(TestLevels.IsClassic).ToArray();
            Assert.That(classic.Length, Is.EqualTo(905));
            foreach (string id in classic)
            {
                AssertFull48x48(TestLevels.Content.Get(id));
                foreach (string key in DifficultyTiers.Keys) AssertFull48x48(TestLevels.Tiers.Get(id + "-" + key));
            }
        }

        static string FileText(string levelId)
        {
            string file = Path.Combine(TestLevels.ContentDir, TestLevels.FileOf(levelId));
            return File.ReadAllText(file).Replace("\r\n", "\n");
        }

        [Test]
        public void FiveNewLevelsPerThemeEachInItsOwnFile()
        {
            LevelPack pack = StarterPack.Read();
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.Ids));
            foreach (string theme in StarterPack.Themes)
                Assert.That(pack.Levels.Count(e => e.ThemeId == theme), Is.EqualTo(5), theme);
            LevelRepository repo = Repo();
            ThemeSet themes = Themes();
            foreach (LevelPackEntry e in pack.Levels)
            {
                Assert.That(CubeHuntLevels.IsPorted(e.LevelId), Is.False, e.LevelId + " is new");
                Assert.That(File.Exists(Path.Combine(StarterPack.Folder, e.Image)), Is.True, e.LevelId + ": its picture");
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId + ": a level file of its own");
                Assert.That(level.ThemeId, Is.EqualTo(e.ThemeId));
                Assert.That(level.Name, Is.EqualTo(e.Name));
                Assert.That(themes.Find(e.ThemeId).LevelIds, Does.Contain(e.LevelId), e.LevelId + " is played in its theme");
            }
            // Nothing about a level is in code: the game finds them as files, as it finds every level. cube-hunt's ten,
            // Task 20's nine, Task 22's twenty-five files (letter-d to -h and number-4 to -8 since remade as cube-hunt's
            // characters), number-0 and number-9, letter-i to letter-z, the twelve math signs, the twelve shapes, the
            // 118 elements, the eleven planets, the numbers 10 to 99 (in the game and on the shelf).
            Assert.That(repo.Count, Is.EqualTo(CubeHuntLevels.Ids.Length + 21 + 72 + 6 + 24 + 24 + 24 + 24 + 24 + 24 + 24 + 24 + 24 + 24 + 24 + 9 + 25 + 2 + 18 + 12 + 12 + 118 + 11 + 90 + 12 + 12 + 12 + 12 + 22 + 12 + 12 + 23 + 12 + 12 + 12 + 12 + 20 + 12 + 12 + 12 + 12 + 12 + 12 + 12 + 8 + 12 + 12 + 12 + 11 + 12 + 12 + 1643 + 12 + 24 + 24 + 24 + 24 + 24 + 24 + 24 + 24 + 16 + 15 + 16 + 12 + 12 + 13 + 12 + 12 + 12 + 12 + 12 + 12 + 12 + 12 + 12 + 12 + 12 + 12 + 4 + 12 + 12 + 12 + 12 + 12 + 12 + 12 + 13 + 12 + 12 + 12 + 16 + 12 + 73 + 24 + 24 + 24 + 24 + 24 + 24 + 24 + 24 + 24 + 24 + 24 + 24 + 24 + 24 + 1 + 570 + 1780 + 570 + 570 + 570 + 24 + 24 + 1645 + 60 + 24 + 24 + 24 + 24 + 24 + 24 + 24 + 24 + 24 + 24 + 24 + 48 + 24 + 24 + 1140 + 26 + 74 + 74 + 301 + 1692 + 25 * 26 + 12 + 2350 + 24), "the road signs, the machines, the sea creatures and the space things, twelve each, the twenty-two fruits, the twelve vegetables, the twelve fairground sights, the twenty-three dishes, the twelve boats, the twelve aircraft, the twelve land vehicles, the twelve instruments, the twenty sports levels, the twelve New Year sights, the twelve Halloween sights, the twelve zoo animals, the twelve sky levels, the twelve robots, the twelve dinosaur levels, the twelve kinds of weather, the eight continent levels, the twelve clocks, the twelve jobs, the twelve kinds of energy, the eleven buildings, the twelve retro things, the twelve spacecraft, the 1643 emojis, the twelve structures of architecture, the twenty-four toys, the twenty-four ways of sending a message, the twenty-four computers, the twenty-four kitchen tools, the twenty-four garden tools, the twenty-four flowers, the twenty-four plants, the twenty-four gifts, the sixteen added animals, the fifteen added sights of nature, the sixteen added vehicles, the math signs, shapes, bodies of the Solar System and road signs added to reach 24 (twelve, twelve, thirteen and twelve), and the machines, sea creatures, space things, vegetables, boats, aircraft, land vehicles, fairground sights, instruments, New Year sights, Halloween sights, zoo animals, sky sights, robots, clocks, jobs, energy sources, retro things, dinosaurs, kinds of weather, spacecraft and buildings of the past added to reach 24 (twelve each), with the four sports levels, the thirteen buildings and the sixteen seas, islands and lands added to reach 24, and the 73 road signs added last, and the twenty-four cells, and the twenty-four organs, and the twenty-four hospital things, and the twenty-four school things, and the twenty-four university things, and the twenty-four factory things, and the twenty-four airport things, and the twenty-four library things, and the twenty-four museum things, and the twenty-four hotel things, and the twenty-four puzzles, and the twenty-four mythical creatures, and the twenty-four element monsters, and the twenty-four cute monsters, and the strawberry in the place of cube-hunt's, and the 570 from LevelsToBeAdded, ten to a theme, the 1780 from its active-theme-expansion-2, -3 and -4, the 570 from -5, and the 570 from -6, and the twenty-four things of Valentine's Day, and the twenty-four of a birthday party, and the twenty-four of Mother's Day, and the twenty-four of Father's Day, and the twenty-four of Street, and the twenty-four neighborhood shops, and the twenty-four bazaar sights, and the twenty-four of Social Media, and the twenty-four indoor signs, and the twenty-four laundry symbols, and the twenty-four chores, and the twenty-four of the Weekend, and the twenty-four seasonal chores, and the twenty-four of the Cafe, and the twenty-four of Delivery, and the twenty-four of Commute, and the twenty-four of UI Icons, and the twenty-four of Labels, and the twenty-four of Morning, the twenty-four of Little Troubles, the twenty-four of Celebrations, the twenty-four of the Barbershop, the twenty-four of the Grocery, the forty-eight more animals, the twenty-four Hobbies and the twenty-four more dishes, and the twenty-four of the Gym, the six Turkish letters, the seventy-two Symbols, the twenty-one small letters, the 1140 from LevelsToBeAdded's active-theme-expansion-8 and -9, twenty to a theme, the twenty-six animals that bring Animals to two hundred, the seventy-four sights that bring Nature to two hundred, and the seventy-four that bring Cars there, and the 1692 that bring forty-seven shelved themes to one hundred and fifty, thirty-six each, the twenty-six each that brought twenty-five themes of the shelf from twenty-four to fifty, and the twelve dishes that bring Food to a hundred and fifty, the 2350 that bring the forty-seven on to two hundred, fifty each, and the twenty-four fruits that bring Fruits to a hundred and fifty");
        }

        [Test]
        public void TheNumbersZeroToNinetyNineAreLevelsInNumericOrder()
        {
            LevelPack pack = StarterPack.ReadNumbers();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            // 0 to 99 in order, and the Roman numerals I to C (LevelsToBeAdded/active-theme-expansion-3) among them by difficulty.
            Assert.That(pack.Levels.Select(e => e.LevelId).Where(id => !StarterPack.RomanIds.Contains(id)), Is.EqualTo(StarterPack.NumberIds));
            Assert.That(pack.Levels.Select(e => e.LevelId).Where(id => StarterPack.RomanIds.Contains(id)), Is.EquivalentTo(StarterPack.RomanIds));
            IReadOnlyList<string> numbers = Themes().Find("numbers").LevelIds;
            Assert.That(numbers, Is.EqualTo(pack.Levels.Select(e => e.LevelId)), "the theme plays the pack's order");
            Assert.That(numbers.Where(id => !StarterPack.RomanIds.Contains(id)), Is.EqualTo(StarterPack.NumberIds), "the Numbers theme is 0 to 99, 0 first");
            LevelRepository repo = Repo();
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("numbers", e.Name)));
                // LevelsToBeAdded's levels have art of their own (docs/LEVEL_PACK.md): what follows is the earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId)) continue;
                // cube-hunt's design: a dark background and the digits in three color bands, one glyph or two side by side.
                int number = int.Parse(e.LevelId.Substring("number-".Length), System.Globalization.CultureInfo.InvariantCulture);
                Assert.That(e.Name, Is.EqualTo("Number " + number));
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette.Length, Is.EqualTo(4));
                Assert.That(level.Picture.Palette[0], Is.EqualTo("#252b50"), "the background");
            }
        }

        [Test]
        public void TheMathSignsAreLevelsFromPlusToTheDerivative()
        {
            LevelPack pack = StarterPack.ReadMath();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.MathIds));
            ThemeDefinition math = Themes().Find("math");
            Assert.That(math.Name, Is.EqualTo("Math"));
            Assert.That(math.LevelIds, Is.EqualTo(StarterPack.MathIds), "the Math theme is the 200 signs, plus first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "numbers").Skip(1).First(), Is.EqualTo("math"), "after Numbers");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EqualTo(new[] { "Plus", "Less Than or Equal",
                "Proportional To", "Union", "Subset", "Logical Not", "Five Evenly Spaced Dot-Plot Values",
                "Catalan Staircase Paths", "Square Numbers and the Odd Gnomon", "Four Bars in a Halving Sequence",
                "Inverse Functions Across the Diagonal", "Pascal fifth-row mirror", "Three-Outcome Color Wheel",
                "Ruler and a Yellow Pencil", "Tally Marks Carved in Bark", "Bar Chart and Rising Arrow",
                "Slide Rule in a Case", "Coin Stacks Growing Taller", "Kangaroo Jumps by Threes",
                "Percent Sign Bicycle", "Times Sign Scissors", "Square Root of a Carrot", "Minus", "Therefore",
                "Greater Than or Equal", "Cube Root", "Product Operator", "Element Of", "Intersection",
                "Absolute Value Bars", "Per Mille Sign", "Nabla", "Partial Derivative", "Floor and Ceiling Brackets",
                "Universal Quantifier", "Existential Quantifier", "Directed Vector Arrow", "Coordinate Plane Parabola",
                "Function Composition Circle", "Open and Closed Points on a Piecewise Graph",
                "A Linear Equation on a Balanced Scale", "Two Equal Manhattan Paths", "Area Rectangles Under a Curve",
                "Forked Probability Tree", "Equal-Area Histogram Bars", "Ten Modulo Seven on a Clock",
                "Quartiles and a Median in a Box Plot", "Color-Linked Fibonacci Pair Sums",
                "Two-by-Two Identity Matrix", "Three Stages of Triangular Numbers", "Exponential versus Linear Growth",
                "Closed Walk in a Directed Graph", "Reflection Across a Paper Fold",
                "Coin-Toss Probabilities Summing to One", "Three-Value Moving Average Window",
                "Quarter, Half and Whole on a Shared Scale", "Three Fractions in Equal Rings",
                "One-to-One Arrow Mapping", "Two Permutations of Three Colored Cards", "Odd L of Consecutive Squares",
                "Negative Slope with Rise and Run", "Euclidean Tiling of a 13 by 8 Rectangle",
                "Natural Log Curve and Two Tangents", "Scatter Plot and a Mean Shift", "Three to Two in Two Equal Rows",
                "Minimum Spanning Tree with Short Edges", "Equal Area under an Inverse Curve",
                "Sliding Window with Three Weights", "Weighted Average as a Balance Point", "Maximum of Two Lines",
                "Four Counters in Three Pigeonholes", "Nested Table with Row and Column Totals",
                "Five Counters in a Cyclic Shift", "Similar Triangle Areas", "Equal totals in stacked bars",
                "Median of Seven Stones", "Geometric Series Slices", "Two Taps, Equal Rates",
                "Convex hull and inner pair", "3-4-5 Triangle Squares", "One Data Set, Two Histograms",
                "Crossing Chord Regions", "Sign chart and zero crossing", "Three-Stop Route Graph",
                "Square Turned 45 Degrees", "Average Without the Outlier", "Complement outside two sets",
                "Compass Drawing a Circle", "Frog Hops on a Number Line", "Hopscotch Numbers in Chalk",
                "Half Price Tag", "Climber on a Line Graph", "Sine Wave Roller Coaster", "Matchstick Equation",
                "Number Cards in Order", "Rocket Counting Down from 3", "Times", "Plus-Minus",
                "Disjoint Prime-Factor Sets", "Four Areas in a Binomial Product", "Five Equal Steps Between 3 and 8",
                "Set Difference as a Left Crescent", "Eratosthenes Sieve: Two and Three",
                "Calkin–Wilf Tree: First Three Fractions", "Odd and even color stairs", "Twin Summit Contours",
                "Times Table Crossing", "Three-Piece Rectangle Area", "Abacus with Bright Beads", "Clear Protractor",
                "Pi Baked on a Pie", "Treasure Map Coordinates", "Pizza in Equal Quarters", "Graph Paper Heart",
                "Green Set Square", "Curly Measuring Tape", "Octopus Counting to Eight", "Super Zero Takes Off",
                "Divide", "Not Equal", "Three Strokes of an Identity Sign", "AND and OR Truth Tables",
                "Roman Numeral Twelve", "Hand Showing Five Fingers", "Homework with a Gold Star", "Wizard of Numbers",
                "Snake Curled into Infinity", "Mouse Calculating Cheese", "Plus Sign First Aid Bear", "Equals",
                "Less Than", "Odd and Even Sequences", "Three-Dot Because Symbol", "Domino Double Count",
                "Cake Cut into Eighths", "Thermometer Below Zero", "Balloons One to Four", "Seesaw Two Mice and a Cat",
                "One Plus Two Scoops", "Exercise Book and Compass", "Window Panes Three by Four", "Dice Tower of Five",
                "Equal Sign Sandwich", "Percent", "Greater Than", "Calculator Showing 425", "Rabbit Family Doubling",
                "Cube Stack Three Cubed", "Chalkboard Two Plus Two", "Cookie Minus One Bite",
                "Battery at Three Quarters", "Factor Tree with Apples", "Square Root", "Fraction",
                "Chocolate Bar Three by Four", "Crocodile Greater-Than Jaws", "Ladybug with Mirrored Dots",
                "Robot Solving for X", "Jersey Number Ten", "Giraffe Height Chart", "Parentheses",
                "Approximately Equal", "Two Dice Sums Along Diagonals", "Three Apples on a Scale",
                "Rolled Dice Make Eleven", "Golden Spiral Seashell", "Caterpillar Counts to Five", "Sudoku Corner",
                "Sunflower by a Ruler", "Parking Lot Array", "Half Moon Half Sun", "Pi", "Measuring Cup Half Full",
                "Infinity Racing Track", "Cake Topped with an Eight", "Spider Web Polar Graph", "Pirate Shaped Like Pi",
                "Exponent", "Magic Square of Fifteen", "Ten Frame with Counters", "Owl Teacher with a Pointer",
                "Even Number Train", "Venn Diagram of Fruit", "Gumball Machine Probability", "Infinity", "Angle",
                "One Two Three Toy Blocks", "Counting Sheep to Three", "Flour on a Kitchen Scale",
                "Billiard Triangle of Ten", "Chick Counting Her Eggs", "Factorial", "Pie Chart and a Lifted Slice",
                "Target with Five and Ten", "Sigma", "A Dozen Eggs in a Carton", "Muffin Tin Two by Three", "Empty Set",
                "Integral", "Derivative" }));
            LevelRepository repo = Repo();
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("math", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // A chalkboard: 48 x 48, a dark green background and the sign in up to three chalk colours.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette.Length, Is.InRange(2, 4));
                Assert.That(level.Picture.Palette[0], Is.EqualTo("#1f3a33"), "the chalkboard");
            }
        }

        [Test]
        public void TheGeometryShapesAreLevelsFromTheCircleToThePyramid()
        {
            LevelPack pack = StarterPack.ReadGeometry();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.GeometryIds));
            ThemeDefinition geometry = Themes().Find("geometry");
            Assert.That(geometry.Name, Is.EqualTo("Geometry"));
            Assert.That(geometry.LevelIds, Is.EqualTo(StarterPack.GeometryIds), "the Geometry theme is the 200 shapes, the circle first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "math").Skip(1).First(), Is.EqualTo("geometry"), "after Math");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EqualTo(new[] { "Circle", "Color-Coded Square Cupola",
                "Bridge Arch and Vertical Tangents", "Square Hole, Diamond Shadow", "Dihedral Angle Faces",
                "Two-Stage Pythagoras Tree", "Isometric Block Staircase", "Low-Poly Mountain Lake",
                "Rainbow Chevron Zigzag", "Triangle Tents at Dusk", "Slanted Candy Stripes", "Interlocking Arrows",
                "Shark Fins of Triangles", "Snowman of Three Spheres", "Square", "Semicircle", "Nonagon", "Dodecagon",
                "Annulus", "Three-Petal Rose", "Cube Net", "Regular Tetrahedron", "Octahedron", "Ellipse Foci",
                "Hemisphere Section", "Regular Icosahedron", "Truncated Cone", "Truncated Pyramid",
                "Crescent from Two Arcs", "Reuleaux Triangle", "Hexagonal Prism", "Reflected Triangles",
                "Penrose Tiling", "Mobius Strip", "Four-Cusp Astroid", "Cycloid from a Rolling Circle",
                "Borromean Ring Crossings", "Alternating Antiprism Faces", "Square, Hexagon and Dodecagon Tiling",
                "Three Squares Around a Right Triangle", "Parabola Focus and Directrix",
                "Ellipse in a Cylinder Plane Cut", "Four Tangencies of an Inscribed Circle",
                "Area-Preserving Dissection", "Star from Two Rotated Triangles",
                "Three Stages of the Sierpiński Triangle", "Triangles with a Common Homothety Center",
                "Hyperbola and Its Asymptotes", "First Three Koch Snowflake Stages", "Rhombi in a Cube Illusion",
                "Oblique Triangular Bipyramid", "Eight-Triangle Octahedron Net", "Diagonals from One Convex Vertex",
                "Hexagons and Triangles of a Truncated Tetrahedron", "Recoloring One of Three Rhombi",
                "Opposite Angles in a Cyclic Quadrilateral", "Two Trapezoids Form a Parallelogram",
                "Star Gaps in a Regular Pentagon", "Interior Angles: Convex and Concave",
                "Cavalieri and Equal Horizontal Slices", "Cube Section Perpendicular to its Body Diagonal",
                "Two Tangents from One Point to a Parabola", "Six Sites in a Voronoi Diagram",
                "Pentagon Exterior Angles Make a Full Turn", "Inscribed Sphere and Face Centers",
                "Archimedean Spiral and Equal Radial Spacing", "Pedal Triangle and Perpendicular Feet",
                "Four Arcs Forming a Concave Star", "Radical Axis through the Common Chord",
                "Kite with Perpendicular Diagonals", "Four-Inlet Equilateral Star Polygon",
                "Nested Parallelograms with a Quarter Turn", "Cone with an Oblique Elliptic Section",
                "Reuleaux Pentagon and Its Five Arcs", "Truncated Cube and Four Top Triangles",
                "Triangular Prism and Two Shadows", "Three Tangent Circles", "Two Hexagon Partitions",
                "Trapezoid midsegment", "Coaxial Cylinder Section", "Triangle median lengths",
                "Angle Bisectors and Incircle", "Dodecahedron half-net", "Midpoint Parallelogram",
                "Ellipse drawn with two foci", "Two Prisms, One Step", "Cone and Three Sections",
                "Tetrahedron with a Cut Tip", "Cycloid cusps and wheel", "Four common tangents",
                "Hexagonal Prism Two Views", "Gap Between Three Circles", "Tangram Swan", "Pinwheel Quilt Block",
                "Three-Colour Honeycomb", "Sunburst of Wedges", "Pyramid of Shiny Spheres", "Half-Circle Sunset",
                "Isometric Cube Tower", "Six-Petal Compass Flower", "Rhombus Star Tile", "Triangle", "Trapezoid",
                "Regular Dodecahedron", "Concentric Squares", "Stereographic Sphere Projection",
                "Apollonian Circle Gaps", "Threefold Triskele Rotation", "Circular Cross-Section of a Double Cone",
                "Two Ellipses with One Tangency Point", "Overlapping Pentagons", "Star Inside a Gold Circle",
                "Shaded Ball on a Grid Floor", "String Art Corner Curves", "Yin and Yang Halves", "Square Elephant",
                "Triangle Pine Forest", "Folded Paper Plane", "Tangram Bunny Rabbit", "Cone Party Hats",
                "Isometric Little House", "Rectangle", "Parallelogram", "Regular Heptagon and Equal Sectors",
                "Six Rings and a Bullseye", "Bauhaus Poster", "Kaleidoscope Snowflake", "Boxy Spiral Maze",
                "Warped Checkerboard", "Tartan of Crossing Bands", "Octagon Umbrella from Above", "Wireframe Globe",
                "Bear Made of Circles", "Lion in a Square Frame", "Diamond", "Cross Shape", "Tangram Boat at Sea",
                "Origami Crane from Triangles", "Folded Paper Fan", "Checkered Sphere", "Log Cabin Quilt Block",
                "Tangram House with Chimney", "Triangle Mosaic Parrot", "Interlaced Celtic Ring", "Crystal Cluster",
                "Oval", "Heptagon", "Tilted Shapes Composition", "Endless Square Knot", "Low-Poly Fox Face",
                "Dog Built from Blocks", "Moroccan Lattice Tile", "Diamond Kite with Bow Tail", "Four-Circle Clover",
                "Faceted Ruby Heart", "Pentagon", "Decagon", "Nested Hexagon Tunnel", "Fish Made of Triangles",
                "Argyle Diamond Knit", "Cat Inside a Circle", "Hexagon Hive and a Bee", "Half-Circle Turtle",
                "Low-Poly Blue Whale", "Heart Shape", "Sphere", "Tangram Kitty Sitting", "Cut Gem from Above",
                "Windmill of Four Trapezoids", "Owl of Circles and Triangles", "Nested Rainbow Arches",
                "Pentagon Birdhouse", "Low-Poly Penguin", "Hexagon Honey Jar", "Hexagon", "Eight-Pointed Mosaic Star",
                "Fish-Scale Tile Wall", "Square Spiral Snail", "Three Cylinder Tins", "Low-Poly Green Apple",
                "Cylinder", "Cone", "Rose Window of Circles", "Robot Built of Basic Shapes", "Ball Block and Cone",
                "Overlapping Tinted Squares", "Octagon", "Spirograph Flower", "Train of Circles and Squares",
                "Herringbone Floor Tiles", "Pinwheel on a Stick", "Pink Petal Mandala", "Cube Shaped Juggler",
                "Triangular Prism", "Folded Triangle Frame", "Squiggles Dots and Triangles", "Star", "Torus", "Cube",
                "Pyramid" }));
            LevelRepository repo = Repo();
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("geometry", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // A blueprint: 48 x 48, a blue background, the shape in a light outline and three colours.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette.Length, Is.EqualTo(5));
                Assert.That(level.Picture.Palette[0], Is.EqualTo("#1b3a5c"), "the blueprint");
            }
        }

        [Test]
        public void EveryLevelHasANameOfItsOwn()
        {
            // In the game and on the shelf, no two levels share a name (whatever the case): a player choosing a level
            // never meets two of the same name. Where two would have, the newer one says what it is (Space Rocket,
            // Music Triangle, Mercury (Hg), Space Freighter).
            LevelRepository repo = Repo();
            var names = Themes().Themes.SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name).ToList();
            Assert.That(names, Has.Count.GreaterThan(600));
            var twice = names.GroupBy(n => n.ToLowerInvariant()).Where(g => g.Count() > 1).Select(g => g.First()).ToList();
            Assert.That(twice, Is.Empty, "names used more than once");
        }

        [Test]
        public void TheLevelsFromExpansionsEightAndNineHaveNamesThatFitOnALine()
        {
            // The names of active-theme-expansion-8 and -9's levels (an8-…, sl9-…) were cut to 28 letters before they
            // were published: the level bar and the theme menu's tiles show them whole. Some earlier names are longer.
            string[] ids = StarterPack.AddedIds.Where(id => System.Text.RegularExpressions.Regex.IsMatch(id, "^[a-z]{2}[89]-")).ToArray();
            Assert.That(ids.Length, Is.EqualTo(1140));
            LevelRepository repo = Repo();
            foreach (string id in ids) Assert.That(repo.Get(id).Name.Length, Is.LessThanOrEqualTo(28), id);
        }

        [Test]
        public void TheElementsAreLevelsInAtomicOrder()
        {
            LevelPack pack = StarterPack.ReadElements();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.ElementIds));
            ThemeDefinition elements = Themes().Find("elements");
            Assert.That(elements.Name, Is.EqualTo("Elements"));
            Assert.That(elements.LevelIds, Is.EqualTo(StarterPack.ElementIds), "the Elements theme is the 118 elements, hydrogen first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "geometry").Skip(1).First(), Is.EqualTo("elements"), "after Geometry");
            Assert.That(StarterPack.ElementIds.Length, Is.EqualTo(118));
            Assert.That(pack.Levels.Select(e => e.Name).Take(3), Is.EqualTo(new[] { "Hydrogen", "Helium", "Lithium" }));
            Assert.That((pack.Find("element-fe").Name, pack.Find("element-au").Name, pack.Find("element-og").Name), Is.EqualTo(("Iron", "Gold", "Oganesson")));
            Assert.That(pack.Find("element-hg").Name, Is.EqualTo("Mercury (Hg)"), "Mercury is also a planet");
            LevelRepository repo = Repo();
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("elements", e.Name)));
                // LevelsToBeAdded's levels have art of their own (docs/LEVEL_PACK.md): what follows is the earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId)) continue;
                // An element's square: 48 x 48, a dark background (also the ink of the symbol), its group's fill and rim.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette.Length, Is.EqualTo(3));
                Assert.That(level.Picture.Palette[0], Is.EqualTo("#1d2333"), "the background");
            }
        }

        [Test]
        public void ThePlanetsAreLevelsFromTheSunOutToPluto()
        {
            LevelPack pack = StarterPack.ReadPlanets();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.PlanetIds));
            ThemeDefinition planets = Themes().Find("planets");
            Assert.That(planets.Name, Is.EqualTo("Planets"));
            Assert.That(planets.LevelIds, Is.EqualTo(StarterPack.PlanetIds), "the Planets theme is the Sun out to Pluto");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "elements").Skip(1).First(), Is.EqualTo("planets"), "after Elements");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EqualTo(new[] { "Sun",
                "Portia and Uranus's Inner Moon Group", "Two Lobes of Pluto Moon Kerberos",
                "Daphnis and the Keeler Gap Wakes", "Aegaeon inside Saturn's G-Ring Arc",
                "Valles Marineris and Side Canyons", "Venus: Aramaiti Corona", "Maat Mons lava fans",
                "Cthulhu Plains Ice Hills", "Europa Double Ice Bands", "Triton plume over icy ground",
                "Ceres Ahuna Mons Slopes", "Lightning on Cloudy Venus", "Volcano Erupting on Io",
                "Ringed Giant at Dusk", "Pizza Moon Rising", "Jungle World and Two Moons", "Mouse on the Cheese Moon",
                "Uranus Rolling on Its Side", "Skater on a Planet Ring", "Mercury", "Eris", "Deimos", "Oberon",
                "Titania", "Ariel", "Umbriel", "Mimas", "Dione", "Rhea", "Tethys", "Hyperion", "Phoebe", "Pan",
                "Miranda", "Puck", "Proteus", "Nereid", "Vesta", "Eros", "Atlas Equatorial Ridge",
                "Janus and Epimetheus Shared Orbit", "Nix Irregular Profile", "Elongated Amalthea",
                "Himalia Outer Moon Diagram", "Cordelia Beside the Epsilon Ring", "Hippocamp Orbit Diagram",
                "Comet 67P Double-Lobed Nucleus", "Bennu Spinning-Top Profile", "Prometheus and the F Ring",
                "Metis at Jupiter's Ring Edge", "Thebe's Irregular Features", "Elongated Pluto Moon Hydra",
                "Makemake and Its Faint Moon MK2", "Ryugu's Equatorial Ridge and Boulder",
                "Chariklo's Two Narrow Rings", "Psyche Radar-Based Shape Model", "Despina and Its Shadow over Neptune",
                "Elongated 624 Hektor and Its Moon", "Shackleton Crater's Permanent Shadow",
                "Occator Crater and Its Bright Salt Deposits", "Margaret at Uranus Periapsis",
                "Polydeuces Trailing Dione", "Naiad Above and Below Thalassa", "Sao in an Inclined Retrograde Orbit",
                "Sedna at a Distant Elongated Orbit", "Quaoar and its Distant Ring",
                "Cloud Bands over Acidalia Planitia", "Mercury and Rembrandt Basin Ridges",
                "Jupiter and Its Four Galilean Moons", "Pluto and Wright Mons Depression",
                "Mercury: Cunningham Crater Rays", "Mars: Gale Crater and Aeolis Mons", "Mars: Medusae Fossae Ridges",
                "Jupiter: Equatorial Cloud Burst", "Tethys and the Odysseus Basin", "Proteus and the Pharos Rim",
                "Ceres: Haulani Crater and Opposing Rays", "Kepler-10b: Illuminated Lava Hemisphere",
                "Utopia Planitia Frost", "Rachmaninoff Basin Ring", "Kleopatra and Its Moons",
                "Pallene faint dust ring", "Siarnaq's Inclined Orbit", "Nereid's Stretched Orbit",
                "Deimos regolith crater pair", "Mercury Caloris Antipode", "Venus Maxwell Montes Summit",
                "Mars White Rock in Pollack", "Miranda's Verona Rupes", "Vallis Schröteri Rille",
                "Great Red Spot Close Up", "Olympus Mons at Sunset", "Two Planets About to Collide",
                "Big Smile of Saturn", "Alien Kicking a Moon", "Mercury by the Fiery Sun", "Castle on a Small Planet",
                "Lighthouse on a Tiny World", "Venus", "Haumea", "Iapetus", "Gonggong Schematic Portrait",
                "Telesto Leading Tethys", "Uranus: Desdemona and Cressida", "TRAPPIST-1e's Fourth Orbit",
                "Two-Tone Iapetus Ridge", "Haumea Edge-On Ring", "Earthrise over the Moon", "Fish Under the Europa Ice",
                "Two Suns over a Desert World", "Planet Parade over the Pines", "Watermelon World",
                "Rover Exploring Mars", "Rabbit Asleep on the Moon", "Venus Crossing the Sun", "Total Solar Eclipse",
                "Camel on a Desert World", "Earth", "Makemake", "Didymos and Dimorphos in Relative Scale",
                "Methone's Smooth Egg Profile", "Orrery on a Brass Stand", "Pluto Shows Its Heart",
                "Moon Phases in an Arc", "Whale in a Water World", "Solar System Birthday Cake",
                "Earth in a Snow Globe", "Space Turtle with a World", "Solar System on a String",
                "Bear Juggling Planets", "Crystal Planet", "Honeycomb Planet", "Moon", "Charon", "Quaoar",
                "Lollipop Candy Planet", "Sun and Eight Small Planets", "Planet Wrapped in a Scarf",
                "Planets at the Bowling Alley", "Planet Sundae", "Disco Ball World", "Earth as a Hot-Air Balloon",
                "Bear Hug for the Earth", "Callisto", "Phobos", "Cube-Shaped Planet", "Glazed Donut Planet",
                "Kite Flying on a Small World", "Cowboy Lassoing the Moon", "Comet Passing a Blue World",
                "Christmas Bauble Planet", "Stack of Planet Plushies", "Swing Hanging from the Moon",
                "Bag of Planet Marbles", "Mars", "Europa", "Saturn with a Hula Hoop", "Cracked Lava Planet",
                "City Lights on Night Earth", "Flag Planted on Mars", "Glowing Moon Base", "Snail with a Planet Shell",
                "Earth with a Bandage", "Ceres", "Io", "School Globe on a Desk", "Tiny World with One Tree",
                "Binary Planets Holding Hands", "Mushroom Planet", "Neptune with a Trident", "Planet from the Cockpit",
                "Astronaut Watering a Planet", "Jupiter", "Mars Garden Under Glass", "Earth Wearing Sunglasses",
                "Ball of Yarn Planet", "Planet in a Bottle", "Titan", "Triton", "World of Floating Isles",
                "Moon Face Winking", "Kitten Batting at Jupiter", "Saturn in a Top Hat", "Planet with Cat Ears",
                "Planet Charm Necklace", "Saturn", "Methane Lake on Titan", "Planet Mobile over a Crib",
                "Planet Hatching from an Egg", "Telescope Aimed at Saturn", "Planet Night-Light",
                "Teapot Pouring Out Planets", "Ganymede", "Enceladus", "Earth Listening to Music", "Uranus",
                "Sailing a Water World", "Neptune", "Pluto" }));
            LevelRepository repo = Repo();
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("planets", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // A body on the night sky: 48 x 48, every cell filled, the sky the first colour.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette[0], Is.EqualTo("#0f1530"), "the night sky");
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 7));
            }
        }

        [Test]
        public void TheTrafficSignsAreLevelsFromStopToTheCycleCrossing()
        {
            LevelPack pack = StarterPack.ReadSigns();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.SignIds));
            ThemeDefinition signs = Themes().Find("traffic-signs");
            Assert.That(signs.Name, Is.EqualTo("Traffic Signs"));
            Assert.That(signs.LevelIds, Is.EqualTo(StarterPack.SignIds), "the theme is the 200 signs, stop first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "planets").Skip(1).First(), Is.EqualTo("traffic-signs"), "after Planets");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EqualTo(new[] { "Stop", "No Vehicles", "Priority Road",
                "General Danger", "Crossroads", "Australian Koala Crossing", "Japanese Stop in an Inverted Triangle",
                "No Audible Warning", "Wet-Weather Speed Supplement", "Reflective Flip Panel", "Penguin Crossing",
                "Yield", "One Way", "Hospital Sign", "Straight Ahead Only", "T-Junction", "End of Loose Gravel",
                "Left Lane Ends", "End of Road Works", "Emergency Escape Ramp", "Avalanche Zone", "Advance Cycle Box",
                "Motorway Diversion Board", "EV Charging Direction", "Variable Speed Display",
                "Shared Cycle and Pedestrian Path", "Cycle Path Ends", "Accessible Ramp Direction",
                "Recycling Point Direction", "Rest Area Direction", "Car Ferry Direction", "Pedestrian Zone Start",
                "Park and Ride", "Amphibian Crossing", "Shallow Water Crossing", "Mountain Goat Crossing",
                "Step-Free Tram Platform Direction", "Carpool Meeting Point", "Fog Following-Distance Markers",
                "Road Transitions to Stone Paving", "Emergency Phone Bay", "Road Without a Shoulder",
                "Blind Intersection Road Mirror", "Truck Bypass at a Roundabout", "Cycle Bridge Direction",
                "Double Bus Stop Panel", "Drifting Sand Road Warning", "Multi-Track Grade Crossing",
                "Transit Card Top-Up Point", "Dutch Woonerf Entrance", "Canadian High-Occupancy Vehicle Lane",
                "Norwegian Chain-Fitting Bay", "Scenic Lookout Direction Panel", "Italian ZTL Access Zone",
                "Underground Parking Availability", "French Voie Verte Entrance", "Italian Mandatory Roundabout",
                "Norwegian Moose Crossing Warning", "Turkish Priority Road Diamond", "Spanish Minimum Speed Sign",
                "American School Crossing Pentagon", "German Bicycle Street Entrance",
                "British Oncoming Traffic Priority", "French Steep Descent Warning", "Irish Railway Barrier Warning",
                "Priority Route Junction Plate", "Time-Limited Parking", "Sloping Shoulder Warning",
                "Following Distance Panel", "Overhead Clearance Bar", "End of the Built-Up Area",
                "U-Turn around a Small Island", "Mud Spray and Slippery Road Warning", "Pedestrian works detour",
                "Right-Turn Lane Selection", "Trailer Axle Load at Curb", "End of speed zone", "Dead End with Footpath",
                "Park and ride double panel", "Two-way bicycle crossing", "Descent low gear reminder",
                "Forklift Crossing", "Campsite Distance Sign", "Junction Branch and Bay", "Blue Loading Bay Stop",
                "Flooded Road Warning", "Tram Rail Cyclist Warning", "Road Threshold and Step",
                "Tunnel Lane Cross and Arrow", "Pedestrian Route to Pier", "Step-Free Ramp and Wheel",
                "Kangaroo Crossing", "Camel Crossing", "No Entry", "Dead End", "Side Road", "No Stopping", "First Aid",
                "Road Checkpoint Direction", "Time Zone Border Change", "Tsunami Uphill Evacuation",
                "Bicycle Repair Pump Direction", "School Entrance Direction Panel", "Split Service-Hours Plate",
                "Duck Family Crossing", "Parking", "No Parking", "Tourist Information", "Keep Right",
                "End of Priority Road", "Time-Restricted Turn Intersection", "Hedgehog Crossing", "Pedestrian Crossing",
                "Narrow Road", "Minimum Speed", "Speed Limit 30", "Turn Right Only", "Airport Sign", "Speed Limit 50",
                "Two-Way Traffic", "Ahead or Right", "Dangerous Bend", "Road Narrows Right", "No Scooters",
                "No Left Turn", "Roundabout", "Crossing Countdown", "Speed Bump", "Give Way to Oncoming",
                "Elderly Crossing", "Steep Hill", "Railroad Crossing", "Priority over Oncoming", "Pass Either Side",
                "No Right Turn", "Swedish Snowmobile Route", "Traffic Queue Ahead", "No U-Turn", "Width Limit",
                "Height Limit", "Weight Limit", "Double Bend", "British Low Emission Area Entrance", "No Drones",
                "Bicycle Lane", "No Overtaking", "Motorway Start", "End of Motorway", "Campsite", "Playground Ahead",
                "School Crossing", "Gated Crossing", "Tunnel", "Low-Flying Aircraft", "End of Restrictions",
                "Dead-End Cycle Route", "Turn Left Only", "Falling Rocks", "No Motor Vehicles", "No Buses",
                "Length Limit", "Axle Weight Limit", "Slippery Road", "Restaurant", "Telephone Sign", "Icy Road",
                "Crosswind", "Picnic Area", "Deer Crossing", "Hotel Sign", "Caravan Site", "Bus Stop Sign", "No Trucks",
                "Road Works", "No Handcarts", "Disabled Parking", "Pedestrian Path", "No Horns", "Traffic Lights",
                "Repair Shop", "Filling Station", "Cafeteria", "Tram Stop", "End of Speed Limit", "Opening Bridge",
                "Tram Crossing", "Snow Chains", "No Pedestrian Access", "No Overtaking for Trucks", "Taxi Stand",
                "No Motorcycles", "Cattle Crossing", "No Tractors", "No Dangerous Goods", "Loose Gravel", "Soft Verge",
                "No Cycling", "Bridleway", "Quayside", "Cycle Crossing" }));
            LevelRepository repo = Repo();
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("traffic-signs", e.Name)));
                // LevelsToBeAdded's levels have art of their own (docs/LEVEL_PACK.md): what follows is the earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId)) continue;
                // A sign on its post against the sky: 48 x 48, every cell filled, the sky the first colour.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette[0], Is.EqualTo("#bfe3f5"), "the sky");
                Assert.That(level.Picture.Palette.Length, Is.InRange(4, 7));
            }
        }

        [Test]
        public void TheConstructionMachinesAreLevelsFromTheDumpTruckToTheTowerCrane()
        {
            LevelPack pack = StarterPack.ReadConstruction();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.ConstructionIds));
            ThemeDefinition construction = Themes().Find("construction");
            Assert.That(construction.Name, Is.EqualTo("Construction"));
            Assert.That(construction.LevelIds, Is.EqualTo(StarterPack.ConstructionIds), "the theme is the 200 machines, the dump truck first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "traffic-signs").Skip(1).First(), Is.EqualTo("construction"), "after Traffic Signs");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EqualTo(new[] { "Dump Truck", "Plate Compactor",
                "Articulated Facade Lift", "Scissor Stone Block Grab", "Shotcrete Spray along a Curved Tunnel Wall",
                "Brick Joint Finishing Roller", "Pile Cap and Three Concrete Supports",
                "Precast Stairs Lowered onto a Landing", "Retaining Wall and Drainage Section",
                "Mobile Mortar Mixer and Swivel", "Wheelbarrow with Two Support Legs", "Peel-Back Insulation Layers",
                "Scaffold Screw Foot", "Split Threshold Joint", "Perforated Formwork Plate",
                "Screed and mortar boundary", "Expansion Joint Slip Gap", "Concrete Corner and Spacers",
                "Plaster Corner Mesh", "String Line Around Masonry", "Cable Channel with Isolators",
                "Perforated Stair Nosing", "Row of Traffic Cones", "Yellow Tape Measure", "Tunnel Under a Mountain",
                "Sledgehammer on Rubble", "Penguin Building an Igloo", "Ladder by a Blue Wall", "Robot Laying Bricks",
                "Ants Raising a Tower", "Bulldozer", "Hard Hat", "Crawler Crane", "Motor Scraper",
                "Mobile Rock Crusher", "Hydraulic Concrete Wall Saw", "Asphalt Milling Machine", "Ride-On Power Trowel",
                "Site Compressor Trailer", "Tripod Total Station", "Rotary Laser Level", "Mini Concrete Carrier",
                "Trench Compaction Roller", "Slipform Paver", "Mortar Silo and Pump Line", "Light Panel Scaffold Cart",
                "Diaphragm Wall Grab", "Ribbed Steel Tunnel Portal", "Temporary Sandbag Cofferdam Section",
                "Concrete Specimen Compression Press", "Roof Insulation Roll Cart", "Foundation Corner Waterstop",
                "Spreader Beam over a Precast Girder", "Spiral Reinforcement Cage",
                "Temporary Underpinning Needle Beams", "Concrete Shell over Inflated Form", "Modular Pipe Trench Box",
                "Bolted Formwork Corner", "Mobile Panel Storage A-Frame", "Wall Formwork with Opposing Tie Rods",
                "Excavation Marks and Stakes", "Extending Corridor Scaffold", "Floating Floor with Felt Underlay",
                "Glass Blocks in a Mortar Panel", "Crane-Hung Conical Concrete Bucket",
                "Floor Seam Press with Two Rollers", "Bridge Girder Travelling Erection Frame",
                "Drill Core Samples in Depth Order", "Microtunnelling Cutter and Lining Pipes",
                "Portable Foundation Dewatering Pump", "Standing-Seam Roof Crimper", "Steel Roof Truss on Low Supports",
                "Open Column Form and Rebar Cage", "Braced Basement Excavation", "Sliding Wall Form and Guide Rails",
                "Composite Column Wrap and Open Corner", "Concrete Boom and S-Shaped Hose",
                "Crane Spreader and Two Horizontal Pipes", "Downpipe Elbows and Wall Clamp",
                "Double Suction Glass Carrier", "Fire Door Threshold Seal and Spring",
                "Plaster Corner Bead and Perforated Flange", "Site String Line and Plumb Bob",
                "Rolling Site Gate and Rail", "Temporary Site Power Box", "Laser Plumb Ceiling Hangers",
                "Oval Two-Pipe Sleeve", "Door frame leveling line", "Tile spacing clip and wedge",
                "Window Corner Protector", "Suspended flexible vent duct", "Flush Tile-Wood Threshold",
                "Block Lifting Clamp Ears", "Excavation Level Notches", "Bricklayer Building a Wall",
                "Wooden House Frame", "Beaver Building a Dam", "Bolt and Hex Nut", "Neat Stack of Red Bricks",
                "Big Dam Holding a Lake", "Copper Pipes and a Valve", "Gravel Heap and a Spade",
                "Crane Hook and a Piano", "Road Roller", "Jackhammer", "Tunnel Boring Machine", "Vacuum Panel Lifter",
                "Rebar Tying Tool", "Sod Roll Laying Machine", "Four-Corner Roof Tile Pallet Grab",
                "Corner Waterproofing Overlap", "Paint Roller on a Pink Wall", "Lunch on a Steel Beam",
                "Scrap Magnet at Work", "Bucket Full of Fresh Earth", "Cat Napping in a Barrow",
                "Row of Open Paint Cans", "Shiny Adjustable Wrench", "Brick Wall with a Window Gap",
                "Hanging Striped Wallpaper", "Mole with a Power Drill", "Forklift", "Scissor Lift",
                "Worker Digging Warning Sign", "Muddy Yellow Boots", "House Blueprint Drawing",
                "Blue Site Office Cabin", "Little Digger at Sunset", "Bulldozer Pushing Snow", "Blue Portable Toilet",
                "Treehouse Under Construction", "Toy Digger in a Sandbox", "Noisy Site Generator", "Cement Mixer",
                "Motor Grader", "Claw Hammer and Three Nails", "Spirit Level on a Shelf", "Orange Safety Vest",
                "Skip Full of Rubble", "Detour Arrow Board", "Circular Saw in a Plank", "Woodpecker Carpenter",
                "Coffee on the Blueprints", "Keys to a New House", "Wheel Loader", "Pile Driver",
                "Pile Load Test Press", "Cordless Drill at the Wall", "Roofer Laying Red Tiles", "Welder Behind a Mask",
                "Crane Lifting a Big Heart", "Teddy Bear Builder", "Mesh Fence and Warning", "Fitting Solar Panels",
                "Wooden Mallet and Chisel", "Excavator", "Trencher", "Handsaw Cutting a Plank",
                "Trowel with Wet Mortar", "Cement Bags on a Pallet", "Full Leather Tool Belt", "Pair of Work Gloves",
                "Safety Goggles and a Mask", "Crowbar Opening a Crate", "Telehandler", "Concrete Pump",
                "Red Metal Toolbox", "Night Shift Floodlights", "Open Manhole and Barriers", "Pliers and Loose Wires",
                "Window Cleaners Up High", "Giant Cable Reel", "Backhoe Loader", "Stacked Drainage Pipes",
                "Site Dog in a Hard Hat", "Yellow Ear Defenders", "Flagger with a Stop Paddle",
                "Concrete Truck for Ducks", "Drill Rig", "Wrecking Ball", "Stepladder with a Paint Can",
                "Window Hoisted by a Crane", "Foreman with a Radio", "Amber Beacon Flashing",
                "Plunger and Red Dynamite", "Skid Steer", "Crossed Pickaxe and Shovel", "Concrete Mixer Drum Close-Up",
                "Smiling Mixer Truck", "Log Cabin Going Up", "Crane Reaching for the Moon", "Cherry Picker",
                "Half-Built Skyscraper", "Mosaic Floor Half Laid", "Asphalt Paver", "Half-Finished Bridge",
                "Angle Grinder and Sparks", "Scaffolding", "Mobile Crane", "Tower Crane" }));
            LevelRepository repo = Repo();
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("construction", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // A machine on a building site: 48 x 48, sky over
                // dirt, every cell filled, the sky the first colour.
                AssertFull48x48(level);
                // Deeper where the pale one was taken for another light colour of the machine (docs/LEVEL_PACK.md §1.3).
                bool pale = new[] { "construction-hard-hat", "construction-jackhammer", "construction-forklift", "construction-scissor-lift" }.Contains(e.LevelId);
                Assert.That(level.Picture.Palette[0], Is.EqualTo(pale ? "#cdeefd" : "#a9dcf5"), e.LevelId + ": the sky");
                Assert.That(level.Picture.Palette.Length, Is.InRange(6, 10));
            }
        }

        [Test]
        public void TheSeaCreaturesAreLevelsFromTheStarfishToTheSquid()
        {
            LevelPack pack = StarterPack.ReadSea();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.SeaIds));
            ThemeDefinition sea = Themes().Find("sea-life");
            Assert.That(sea.Name, Is.EqualTo("Sea Life"));
            Assert.That(sea.LevelIds, Is.EqualTo(StarterPack.SeaIds), "the theme is the 200 creatures, the starfish first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "construction").Skip(1).First(), Is.EqualTo("sea-life"), "after Construction");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EqualTo(new[] { "Starfish", "Jellyfish", "Leafy Seadragon",
                "Sea Angel", "Marine Tube Worm", "Sea Fan Coral", "Atlantic Flying Fish", "Frilled Siphonophore Colony",
                "Thresher Shark's Long Upper Tail", "Jawfish Peeking from a Burrow", "Purple-and-Cream Feather Star",
                "Mobula Ray Leaping over the Surface", "Paired Christmas Tree Worms",
                "Hatchetfish and Belly Photophores", "Rasping Sea Slug and Frilled Gills",
                "Brittle Star and Tapered Arm Segments", "Laysan Albatross over a Wave", "Tube Anemone Twin Rings",
                "Ocean sunfish opposed fins", "Anglerfish Glowing Lure", "Banded Pipefish in Seagrass",
                "Weedy Sargassumfish", "Sand Dollar Star and Slits", "Arrow Squid Fin Tip",
                "Chiton Foot and Shell Plates", "Three Tube Sponge Openings", "Sea Spider Open Spaces",
                "Clownfish in the Anemone", "Orca Leaping", "Whale Shark and Snorkeler", "Octopus Chef at Work",
                "Sandcastle with a Starfish", "Polar Bear Going for a Dip", "Fencing Swordfish",
                "Hermit Crab in a Teacup", "Sea Urchin", "Crab", "Cuttlefish", "Sea Cucumber", "Lionfish",
                "Balloon Jellyfish", "Nautilus", "Mantis Shrimp", "Sand Dollar", "Boxfish", "Garden Eel Colony",
                "Ocean Sunfish", "Vampire Squid", "Giant Deep-Sea Isopod", "Clown Triggerfish", "Pelican Eel",
                "Red-Crested Oarfish", "Lumpsucker Ventral Suction Disc", "Giant Clam Wavy Mantle",
                "Two-Anemone Pom-Pom Crab", "Wide-Headed Hammerhead Shark", "Parrotfish Fused Dental Beak",
                "Long-Legged Japanese Spider Crab", "Walking Batfish", "Red Handfish with Handlike Fins",
                "Red Mullet with Two Barbels", "Spotted Flamingo Tongue Snail", "Unicornfish with a Forehead Horn",
                "Sea Grape Tunicates with Two Siphons", "Glass Squid in Transparent Profile",
                "Wolf Eel at Its Rock Den", "Red King Crab with Spiny Shell",
                "Mandarinfish with Blue, Orange and Green Swirls", "Striped Marlin with Raised Dorsal Fin",
                "Spider Conch with Long Shell Fingers", "Sea Butterfly with Translucent Shell",
                "Giant Clam with Turquoise Mantle", "Garden Eels in a Seagrass Meadow",
                "Red Scorpionfish and Dorsal Spines", "Lemon Shark with Two Similar Dorsal Fins",
                "Sea Butterfly with a Clear Shell", "Blue Dragon Sea Slug and Cerata",
                "Golden Jellyfish and Frilled Arms", "Red-Lipped Batfish on the Sand", "Black Coral and White Polyps",
                "Deep-Sea Armored Shrimp and Clear Antennae", "Porpita Blue Button and Tentacles",
                "Clingfish Ventral Suction Disc", "Sea Violet Tunicate and Paired Siphons",
                "Heart Urchin Test and Five Petals", "Sea Cucumber with Two Feeding Fans", "Cuttlefish Front Arms",
                "Sea Urchin Pedicellariae", "Lionfish brown fin fan", "Zebra Moray in a Rock", "Branching Red Sea Fan",
                "Horseshoe worm feeding crown", "Ringed seal at an ice hole", "Cup Sponge Rim Pores",
                "Sea Angel Wing Pair", "Monk Seal Chest Patch", "Narwhal Under the Ice", "School of Sardines",
                "Emperor Penguin Dive", "Baby Seal on the Ice", "Shark Brushing Its Teeth", "Whale Spouting a Heart",
                "Seagull Stealing a Chip", "Sea Turtle on a Surfboard", "Narwhals Crossing Horns", "Sea Slug",
                "Horseshoe Crab", "Blue Rings on an Octopus", "Purple Sea Pen and Its Slender Stalk",
                "Many-Armed Yellow and Pink Sun Star", "Beluga Blowing a Ring", "Cleaner Shrimp on an Eel",
                "Giant Kelp Forest", "Diver Meets a Grouper", "Goldfish in a Round Bowl", "Anchor in the Seaweed",
                "Squid Writing with Ink", "Striped Angelfish", "Diver Snapping a Photo", "Starfish Sunbathing",
                "Seahorse", "Clam", "Ruby Seadragon with a Curling Tail", "Sperm Whale and Squid",
                "Manta Ray from Below", "Sea Snake Ribbon", "Spotted Eagle Ray Shadow", "Sunken Galleon",
                "Oyster with a Shining Pearl", "Bottled Letter on the Waves", "Shell Collection on Sand",
                "Fish Tank with a Castle", "Clownfish Close Up", "Pufferfish", "Manatee", "Tide Pool Window",
                "Seahorses and the Moon", "Sea Lion and a Ball", "Crab Band on the Beach", "Little Red Submarine",
                "Baby Turtles Race to Sea", "Fish Caught in a Net", "Puffin with a Beak of Fish",
                "Bubbles over a Sleepy Clam", "Octopus", "Walrus", "Lanternfish at Midnight", "Message from a Conch",
                "Limpets and a Sea Spider", "Coral Castle", "Dolphin Through a Hoop", "Sea Snail on Red Coral",
                "Two Fish Blowing a Kiss", "Flying Fish over a Canoe", "Dolphin", "Sea Turtle", "Iridescent Comb Jelly",
                "Coral Reef Garden", "Deep Submersible Lights", "Mermaid on a Rock", "Penguins on an Ice Floe",
                "Kraken Hugging a Ship", "Fish with Rainbow Scales", "Anglerfish", "Swordfish", "Blue Tang Pair",
                "Sea Turtle from Above", "Pink Sea Slug Smile", "Pelican and a Pouch of Fish",
                "Treasure Chest of Pearls", "Pufferfish Birthday Party", "Crab in a Yellow Bucket",
                "Seal Under an Umbrella", "Whale", "Sea Otter", "Puffed-Up Porcupinefish", "Plankton Under the Lens",
                "Mussels on a Rope", "Otters Holding Paws", "Fish Bones on a Plate", "Lobster in a Bow Tie",
                "Sea Anemone", "Hermit Crab in a Tin Can", "Starry Night Stingrays", "Old Brass Diving Helmet",
                "Jellyfish Like Umbrellas", "Stingray Flying a Kite", "Shark", "Hermit Crab", "Lobster Trap Visitor",
                "Octopus Holding a Jar", "Crab on the Drums", "Pink Axolotl Smile", "Tentacle Waving Hello",
                "Butterflyfish Quartet", "Whale Asleep by Moonlight", "Stingray", "Moray Eel", "Lobster", "Squid" }));
            LevelRepository repo = Repo();
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("sea-life", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // A creature under water: 48 x 48, sea over sand,
                // every cell filled, the sea in every picture (the first colour of all but the Sea Otter, floating at
                // the surface under a pale sky).
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette, Does.Contain("#2f8fd1"), "the sea");
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 9));
            }
        }

        [Test]
        public void TheSpaceThingsAreLevelsFromTheShootingStarToTheGalaxy()
        {
            LevelPack pack = StarterPack.ReadSpace();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.SpaceIds));
            ThemeDefinition space = Themes().Find("space");
            Assert.That(space.Name, Is.EqualTo("Space"));
            Assert.That(space.LevelIds, Is.EqualTo(StarterPack.SpaceIds), "the theme is the 200, the shooting star first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "sea-life").Skip(1).First(), Is.EqualTo("space"), "after Sea Life");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EqualTo(new[] { "Shooting Star", "Brown Dwarf Cloud Bands",
                "Barred Spiral Galaxy", "Solar Coronal Hole in Ultraviolet", "Hot Gas Cavities in a Galaxy Cluster",
                "HH 30 Edge-On Disk and Jets", "Bok Globule in a Bright Nebula", "Barnard 68 Dark Void",
                "Carina Star in Dust Cavity", "Alien Bubble Bath", "Heart-Shaped Nebula", "Little Stargazer on a Roof",
                "Milky Way over a Lake", "Crater Hit by a Meteor", "Footprints to a Flag",
                "Lighthouse on a Tiny Planet", "Comet", "Asteroid", "Binary Star", "Ring Nebula Shell",
                "Spiral Galaxy Pair", "Binary Asteroid", "Galactic Arm Gaps", "Double Shadow Transit",
                "Wolf–Rayet Wind Bubble", "White Dwarf Cooling Track", "Supernova Remnant Shock Shell",
                "Tidal-Tail Galaxy", "Edge-On Dust-Lane Galaxy", "Galaxy Cluster Filament Network",
                "Hertzsprung–Russell Main Sequence", "Stellar Stream from a Globular Cluster",
                "Oblate Fast-Rotating Star", "Stellar Spot Rotation Sequence", "Herbig-Haro Glowing Knots",
                "X-Shaped Radio Galaxy Lobes", "Cellular Solar Granulation", "Chromospheric Prominence Loop",
                "Two Minima of an Eclipsing Binary", "Kilonova Ejecta Layers", "Crab Nebula Filaments",
                "Radial Filaments of a Sunspot", "Microwave Background Temperature Map",
                "Omega Centauri Globular Cluster", "Bok Globule Against an Emission Nebula",
                "Microlensing Single-Peak Light Curve", "Small Magellanic Cloud Irregular Star Field",
                "Dust Disk in Two Wavelengths", "Hubble Galaxy Tuning Fork", "Pulsar Timing and a Planet Shift",
                "Sun on the Main Sequence", "Jet Cavities in a Galaxy Cluster", "Vela Pulsar, Bow Arcs and Jet",
                "V838 Monocerotis Light Echo", "Einstein Cross: Four Quasar Images", "SN 1006 with Opposing Shells",
                "Cat's Eye Nebula and Outer Rings", "Sagittarius A*: An Asymmetric Ring", "Messier 82 and Red Outflows",
                "NGC 1365 bar and dust lanes", "Polaris triple star system", "Stephan's Quintet Shock Arc",
                "Betelgeuse southern dimming", "IC 405 red filaments", "Pleione's Inclined Disk",
                "Three Solar Granules", "NGC 4565 Needle Galaxy", "Hourglass Planetary Nebula", "Three Lensing Arcs",
                "Centaurus A Dust Lane", "Rho Ophiuchi Dust Branch", "Holmberg II superbubble rim",
                "M87 Jet Bright Knots", "Binary Eclipse Light Dips", "Coronal Hole at the Limb",
                "Astronaut on a Moon Swing", "Galaxy in a Glass Jar", "Rocket Lifting off at Dawn",
                "Moon with a Flag and a Duck", "Galaxy Sneakers", "The Big Dipper", "Bed Shaped Like a Rocket",
                "Launch Tower at Night", "Night Sky Chess Knight", "Space Rocket", "Black Hole", "Star Formation Ring",
                "Interstellar Dust Pillars", "Magnetar Magnetic Field Arcs", "Interstellar Absorption Spectrum",
                "Cat's Eye Nebula Shells", "Lyman-Alpha Absorption Forest", "Three Asteroid Occultation Chords",
                "Saturn Nebula NGC 7009 and Its Knots", "X-Ray Binary Stream and Accretion Disk",
                "Pulsar Beam Sweeping the Observer", "Mira and Its Trailing Tail",
                "Stellar Parallax from Two Viewpoints", "White Dwarf with Hot and Cool Dust Rings",
                "Depth Map of Local Group Galaxies", "Kemble's Cascade and the Open Cluster",
                "Brown Dwarf with a Dark Cloud Band", "R Aquarii Curved Jet", "Meteor Shower over a Tent",
                "Friendly Martian Wave", "Pizza Slice in Orbit", "Boot Print in Moon Dust", "Saucer over the Pyramids",
                "Martian Ice Cream Stand", "Hello from an Astronaut", "Sleepy Star on a Cloud",
                "Alien Walking a Space Dog", "Filling Station in Space", "Bathtub Drain Black Hole", "UFO",
                "Solar Eclipse", "Cepheid Brightness Curve", "Cartwheel Galaxy and Its Spokes",
                "Arp 273 rose and companion", "Space Cat Chasing a Star", "Earth from the Ship Window",
                "Sun Bear Constellation", "Crayon Drawing of a Rocket", "Astronaut and a Snail Race", "Retro Ray Gun",
                "Kitten Floating in a Suit", "Space Suit on a Hanger", "Pixel Alien Arcade", "Star Caught in a Glove",
                "Two Rockets in Love", "Satellite", "Nebula", "Cow Beamed Up by a Saucer", "Cracking Alien Egg",
                "Alien Mail from Far Away", "Dancing Star Family", "Astronaut DJ on the Moon",
                "Capsule Under Parachutes", "Pirate Ship on Starlight", "Train Steaming past Saturn",
                "Robot Dog on Mars", "Alien", "Pulsar", "Garden Inside a Space Dome", "Rainbow Space Bus Tour",
                "Black Hole Swallows a Star", "Cheeseburger in Orbit", "Rocket Delivering Tomatoes",
                "Stars Kept in a Jar", "Surfing on a Comet Tail", "Cosmonaut Blowing Bubbles", "Telescope", "Supernova",
                "Gaps in a Protoplanetary Disk", "Brave Space Dog in a Helmet", "Moon Made of Cheese",
                "Mountain Observatory Dome", "Gold-Legged Moon Lander", "Octopus Among the Stars",
                "Monkey in a Space Capsule", "Doughnut Space Station", "Wormhole", "Star Cluster", "Gravitational Lens",
                "Polar Orbits", "Astronaut Fishing for Stars", "Riding a Comet Like a Horse", "Jade Rabbit on the Moon",
                "Saucer Stuck in a Tree", "Saucer Carrying a Gift", "Owl Peering at Saturn",
                "Ringed Planet in Headphones", "Astronaut", "Planting a Flag on the Moon", "Giant Telescope Eye",
                "Yellow Taxi among the Stars", "Alien Strumming a Guitar", "Dinosaur Lost in Space", "Space Helmet",
                "Radio Telescope", "Interstellar Bow Shock", "Cosmic Whale and Its Calf", "Skating on the Saturn Rings",
                "Space Jellyfish Drifting", "Flowers Growing in a Helmet", "Moon Buggy Racing By", "Penguin Astronaut",
                "Rover", "Alien in a Flying Teacup", "Golf Shot on the Moon", "Astronaut Hugging a Star", "Exoplanet",
                "Mission Control Screens", "Martian Family Portrait", "Space Shuttle", "Alien Abducts a Pumpkin",
                "Moon Base", "Protostar Bipolar Outflow", "Space Station", "Galaxy" }));
            LevelRepository repo = Repo();
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("space", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // Out in space: 48 x 48, a starry night sky,
                // every cell filled, the sky in every picture (the first colour of all but the Exoplanet, which fills
                // most of its board).
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette, Does.Contain("#141a3a"), "the night sky");
                Assert.That(level.Picture.Palette.Length, Is.InRange(4, 10));
            }
        }

        [Test]
        public void TheFruitsAreLevelsFromTheStrawberryToTheWatermelon()
        {
            LevelPack pack = StarterPack.ReadFruits();
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.FruitIds));
            Assert.That(pack.Levels.Select(e => e.Name), Is.EqualTo(new[] { "Apple", "Cherry", "Lemon", "Orange",
                "Pear", "Banana", "Peach", "Kiwi", "Grapes", "Pineapple", "Pomegranate", "Grapefruit", "Papaya",
                "Raspberry", "Persimmon", "Dragon Fruit", "Blackberry", "Lychee", "Plum", "Fig", "Passion Fruit",
                "Apricot", "Strawberry", "Starfruit", "Quince", "Loquat", "Gooseberry", "Redcurrant", "Rambutan",
                "Mangosteen", "Cherimoya", "Tamarind", "Salak", "Black Mulberry", "Cornelian Cherry",
                "Indian Jujube Cluster", "Rosehip Branch", "Kumquat", "Jackfruit Wedge", "Buddha's Hand Citron",
                "Feijoa Section", "Black Sapote", "Marula Fruit", "Pepino Melon Cross-Section",
                "Longan with an Exposed Dark Seed", "Mamey Sapote with Salmon Flesh", "Jabuticaba on the Trunk",
                "Spiny Gac Fruit in Cross-Section", "Bell-Shaped Red Water Apple", "Cupuacu Fruit and Creamy Pulp",
                "Pebbled Noni Fruit", "Strawberry Tree Fruit Cluster", "Goldenberry with an Open Husk",
                "Santol with White Segments", "Safou with a Green Inner Rim", "Sapodilla with Glossy Black Seeds",
                "Bilimbi with Its Star-Shaped Cross-Section", "Pawpaw with Broad Dark Seeds",
                "Bacuri's Thick Shell and White Sections", "Pitomba with a Cracked Shell", "Acai Berry Cluster",
                "Breadfruit with Its Long Core", "Tamarillo with Two Dark Seed Chambers",
                "Kiwano with Horned Skin and Green Jelly", "Blue Sausage Fruit Pods", "Split Purple Akebia Pod",
                "Red Aronia with Star-Shaped Tips", "Monstera Fruit with Lifting Scales",
                "Pandan Fruit with Interlocking Keys", "African Monkey Orange with Thick Rind",
                "Bergamot with a Pebbled Rind", "Amla with Six Pale Green Grooves",
                "Date Cluster with Two Ripening Stages", "Ripe Bitter Melon with Red Arils",
                "Guabiroba with a Cluster of Seeds", "Natal Plum with a White Sap Line",
                "Sea Grape Cluster from Green to Purple", "Duku and Translucent Segments",
                "White Mulberries on the Branch", "Two Freckled Mirabelle Halves", "Korean Melon with White Grooves",
                "Mamey Sapote and Its Glossy Seed", "Miracle Berry and Its Single Dark Seed",
                "Kepel with Two Large Seeds", "Uvaia with a Golden Taper", "Salal Berries with Calyx Stars",
                "Arazá with a Cluster of Large Seeds", "Dried Monk Fruit and Inner Fibers",
                "Atemoya and its Lobed Skin", "Tamarillo with Red Seed Rows", "Pequi Shell with Yellow Fruit Pockets",
                "White Sapote and its Long Seed", "Cocona with Small Seed Chambers", "Biriba blunt yellow bumps",
                "Naranjilla Green Chambers", "Bignay Ripening Cluster", "Bael Fruit Cut Open",
                "Umbu fibrous single pit", "Achacha with White Flesh", "Bacupari translucent segment",
                "Spiky Cempedak and Pods", "Sapucaia Pod with Its Lid", "Wax apple bell and dimple",
                "Pitanga with eight red lobes", "Ilama with Pink Flesh", "Marang lobes in a hairy rind",
                "Jocote long fibrous pit", "Rambai Cluster", "Calamondin Segments", "Cocoplum with Pink Flesh",
                "Cherry Laurel Berries", "Golden Wampi", "Medlar with Open Calyx",
                "Durian", "Soursop", "Pink Guava", "Peeled Clementine", "Blood Orange", "Cantaloupe", "Honeydew",
                "Pomelo", "Cranberry Bog", "Blackcurrants", "Elderberries", "Sea Buckthorn", "Cloudberry",
                "Finger Lime", "Mango Hedgehog", "Coconut with a Straw", "Avocado Halves", "Limes and Mint",
                "Punnet of Blueberries", "Bunch of Bananas", "Square Watermelon", "Pineapple Rings",
                "Apple with a Worm", "Fruit Salad" }));
            ThemeSet themes = Themes();
            ThemeDefinition fruits = themes.Find("fruits");
            Assert.That(fruits.Name, Is.EqualTo("Fruits"));
            Assert.That(TestLevels.Themes.Themes.Select(t => t.ThemeId).SkipWhile(t => t != "letters").Skip(1).First(), Is.EqualTo("fruits"), "in the game, after Letters");
            Assert.That(fruits.Visual.Cover, Is.EqualTo("fruit-strawberry"));
            // A 36 x 36 strawberry first, in the place of cube-hunt's 29 x 29 one (retired: its file stays, no theme plays it),
            // and cube-hunt's Watermelon last, moved from Nature (its file unchanged: themes.json places it); the 22 fruits
            // between them by difficulty, the twelve added later LevelsToBeAdded's ten and its expansions' eighty among them (114 in all),
            // and the twenty-four that bring the theme to a hundred and fifty with the mechanics' twelve.
            Assert.That(TestLevels.ClassicOf("fruits"), Is.EqualTo(new[] {
                "fruit-strawberry", "fruit-gooseberry", "fruit-rambutan", "fr7-salal-calyx-stars", "fruit-apple",
                "fruit-pomegranate", "fruit-starfruit", "fruit-quince", "fruit-loquat", "fruit-mangosteen",
                "fruit-cherimoya", "fruit-tamarind", "fruit-salak", "fruit-black-mulberry", "fruit-indian-jujube",
                "fruit-rosehip-branch", "fruit-kumquat", "fruit-jackfruit-wedge", "fruit-buddhas-hand-citron",
                "fruit-feijoa-section", "fr3-pepino-cut", "fr3-longan-dark-seed", "fr3-mamey-sapote",
                "fr3-jabuticaba-tree", "fr3-gac-spiny-cut", "fr3-rose-apple", "fr3-cupuacu-split",
                "fr3-noni-pebbled-skin", "fr3-arbutus-cluster", "fr3-goldenberry-husk", "fr4-santol-white-segments",
                "fr4-safou-green-rim", "fr4-sapodilla-glossy-seeds", "fr4-bilimbi-ridged-star-cut",
                "fr4-pawpaw-dark-seeds", "fr4-bacuri-thick-shell", "fr4-pitomba-cracking-shell",
                "fr4-acai-berry-branch", "fr4-breadfruit-long-core", "fr4-tamarillo-seed-chambers",
                "fr5-kiwano-horned-jelly", "fr5-blue-sausage-pods", "fr5-split-akebia-pod", "fr5-red-aronia-cluster",
                "fr5-monstera-open-scales", "fr5-pandan-fruit-keys", "fr5-monkey-orange-sections",
                "fr5-amla-six-grooves", "fr5-date-cluster-two-stages", "fr6-ripe-bitter-melon-red-arils",
                "fr6-guabiroba-orange-seed-cluster", "fr6-natal-plum-milk-line", "fr6-sea-grapes-green-to-purple",
                "fr6-duku-translucent-segments", "fr6-white-mulberry-cluster", "fr6-mirabelle-freckled-halves",
                "fr6-korean-melon-white-grooves", "fr6-mamey-sapote-glossy-seed", "fr6-miracle-berry-single-seed",
                "fr7-kepel-two-seeds", "fr7-uvaia-golden-fruit", "fr7-araza-seed-cluster",
                "fr7-dried-monk-fruit-fibers", "fr7-atemoya-lobed-skin", "fr7-tamarillo-long-cut",
                "fr7-pequi-open-shell", "fr7-white-sapote-seed", "fr7-cocona-orange-seed-chambers",
                "fr8-biriba-blunt-yellow-bumps", "fr8-naranjilla-green-seed-chambers",
                "fr8-bael-hard-shell-cross-section", "fr8-umbu-fibrous-single-pit",
                "fr8-achacha-point-and-white-flesh", "fr8-bacupari-translucent-segment",
                "fr8-cempedak-spiky-border-and-pods", "fr8-sapucaia-lid-and-three-chambers",
                "fr8-wax-apple-bell-and-dimple", "fr9-pitanga-eight-red-ribs", "fr9-ilama-pink-flesh-dark-seed",
                "fr9-marang-pulp-and-hairy-rind", "fr9-rambai-cluster-three-white-lobes",
                "fr9-cocoplum-matte-skin-pink-flesh", "fr9-cherry-laurel-berry-raceme",
                "fr9-wampi-golden-skin-two-dark-seeds", "fr9-medlar-open-calyx-wings", "fruit-cherry",
                "fruit-redcurrant", "fruit-marula", "fr5-bergamot-bumpy-rind", "fr8-bignay-color-gradient-cluster",
                "fr9-jocote-fibrous-long-pit", "fr9-calamondin-translucent-segments", "fruit-lemon",
                "fruit-grapefruit", "honeydew", "cranberry-bog", "fruit-orange", "finger-lime", "limes-and-mint",
                "fruit-pear", "fruit-papaya", "peeled-clementine", "square-watermelon", "fruit-banana",
                "fruit-cornelian-cherry", "elderberries", "banana-bunch", "fruit-raspberry", "fruit-persimmon",
                "fruit-black-sapote", "blood-orange", "pomelo", "fruit-peach", "soursop", "avocado-halves",
                "fruit-dragon-fruit", "fruit-blackberry", "pink-guava", "blackcurrants", "fruit-kiwi", "cantaloupe",
                "coconut-with-a-straw", "fruit-lychee", "fruit-plum", "sea-buckthorn", "blueberry-punnet",
                "fruit-grapes", "mango-hedgehog", "fruit-salad", "fruit-fig", "fruit-passion-fruit", "cloudberry",
                "apple-with-a-worm", "fruit-pineapple", "durian", "pineapple-rings", "fruit-apricot", "watermelon" }));
            Assert.That(fruits.LevelIds.Count, Is.EqualTo(150), "with the mechanics' twelve");
            Assert.That(themes.Retired, Is.EqualTo(new[] { "strawberry" }), "cube-hunt's Strawberry is kept, not played");
            Assert.That(themes.Themes.SelectMany(t => t.LevelIds), Does.Not.Contain("strawberry"));
            Assert.That(themes.Find("nature").LevelIds, Does.Not.Contain("watermelon"));
            LevelRepository repo = Repo();
            Assert.That(repo.Get("strawberry").ThemeId, Is.EqualTo(ThemeLayout.UnassignedTheme));
            Assert.That(repo.Get("watermelon").ThemeId, Is.EqualTo(ThemeLayout.UnassignedTheme));
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That(TestLevels.InGame(e.LevelId), Is.True, e.LevelId + " is in the game");
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("fruits", e.Name)));
                // LevelsToBeAdded's levels have art of their own (docs/LEVEL_PACK.md): what follows is the earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId)) continue;
                if (StarterPack.FruitsTo150Ids.Contains(e.LevelId))
                {
                    // The last twenty-four, each on a ground of its own: 48 x 48, every cell filled.
                    AssertFull48x48(level);
                    Assert.That(level.Picture.Palette.Length, Is.InRange(8, 14), e.LevelId);
                    continue;
                }
                // A fruit on a cream board with a soft shadow, the cream the first colour.
                AssertFull48x48(level);
                Assert.That(level.Picture.CubeCount, Is.GreaterThan(repo.Get("strawberry").Picture.CubeCount), "more cubes than cube-hunt's 527");
                Assert.That(level.Picture.Palette[0], Is.EqualTo("#fff4dc"), "the cream board");
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 9));
            }
        }

        [Test]
        public void TheVegetablesAreLevelsFromTheTomatoToThePumpkin()
        {
            LevelPack pack = StarterPack.ReadVegetables();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.VegetableIds));
            ThemeDefinition vegetables = Themes().Find("vegetables");
            Assert.That(vegetables.Name, Is.EqualTo("Vegetables"));
            Assert.That(vegetables.LevelIds, Is.EqualTo(StarterPack.VegetableIds), "the theme is the 200, the tomato first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "space").Skip(1).First(), Is.EqualTo("vegetables"), "on the shelf, after Space");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EqualTo(new[] { "Tomato", "Okra", "Purple Sweet Potato",
                "Purple Asparagus Tips", "Samphire", "Komatsuna Leaf Bunch", "Striped Melothria Fruits",
                "Deeply Toothed Mizuna Leaf", "Gai Lan with Thick Stems and Bud Clusters", "Field Peas in an Open Pod",
                "Jícama Root and White Section", "Water Spinach and Hollow Stems", "Gai Lan Leaves and Pale Buds",
                "Bunch of Curved Yardlong Beans", "Bengal Eggplant and Striped Skin",
                "Jerusalem Artichoke Long Section", "Celtuce Stem and Pale Green Slice", "Red Chicory and Pale Veins",
                "Leaf Beet Seedling and Cotyledons", "Scottish Kale and Curled Leaves", "Moringa pod triangular cut",
                "Pea Shoot Tendril", "Arugula Pointed Lobes", "Superhero Carrot in a Cape", "King Eggplant on a Throne",
                "Leek Knight and Radish Foe", "Green Bean Jump Rope", "Cucumber Crocodile", "Parsnip Wizard",
                "Mr. Pickle with a Mustache", "Onion Ring Toss", "Carrot", "Asparagus", "Kohlrabi", "Romanesco",
                "Swiss Chard", "Fennel Bulb", "Jerusalem Artichoke", "Watercress", "Celeriac Cross-Section",
                "Turnip Greens Bunch", "Purple Yam", "Asparagus Pea", "Speckled Dry Beans", "Red Endive",
                "Baby Bok Choy", "Winter Melon Wedge", "Bamboo Shoot", "Chioggia Beet Rings", "Luffa Fiber Window",
                "Winged Bean Four-Ridged Pods", "Bitter Melon Scalloped Section", "Long Black Radish White Core",
                "Star-Shaped Pattypan Squash", "Fresh Lotus Root Air Channels", "Red-Stem Vegetable Amaranth",
                "Fresh Fava Beans and White Skins", "Chayote Half with a Flat Seed", "Water Chestnut with a Dark Rim",
                "Spaghetti Squash and Pulled Strands", "Wasabi Rhizome with Leaf Scars", "Two Layered Tatsoi Rosettes",
                "Indigo Potato Slice with Yellow Flesh", "Forked Salsify Roots", "Open Cowpea Pod with Black-Eyed Peas",
                "Daikon in Longitudinal Section", "Jicama with a White Wedge",
                "Roasted Piquillo Peppers with Curved Tips", "Portuguese Collard with a Wide Rib",
                "Delicata Squash with Green Stripes", "Tatsoi Rosette with Spoon Leaves",
                "White Endive with Yellow Tips", "Bamboo Shoot with Open Brown Sheaths", "Red Komatsuna with Vein Fan",
                "Peruvian Olluco and Purple Speckles", "Burgundy Chard and Broad Midrib",
                "White Eggplant with Long Calyx", "Parsnip and Yellow Core", "Curled Wood Ear",
                "Garlic scape and single loop", "White radish pink veins", "Purple Kohlrabi Stalks",
                "Agretti loop and pale roots", "Purple Cauliflower Clusters", "Celeriac Knobs and Cut Face",
                "Oca Tuber Eyes and Slice", "Crosne Swollen Segments", "Leek Two Leaf Fans", "Black Carrot Purple Ring",
                "Samphire Short Side Shoot", "Romano Bean Pod Seed Bumps", "Pumpkin Seed and Slice",
                "Celery Rib and Leaves", "Big Salad Bowl Toss", "Beetroot with a Heart Slice",
                "Pulling Up a Giant Turnip", "Chopping Carrots on a Board", "Onion with Many Jackets",
                "Carrot Nose Snowman Swap", "Tomato Ladybug on a Leaf", "Leek Broom Sweeping Up", "Pea Pod Submarine",
                "Potato", "Cabbage", "Squash Blossom Bunch", "Purple Tomatillo Open Husk",
                "Radicchio with a White Vein Star", "Round Lemon Cucumber and Seed Furrows",
                "Taro with Purple Flecks and Ringed Skin", "Root Parsley and Leaf Rosette", "Zucchini and Its Blossom",
                "Grilled Corn on a Stick", "Garlic Scaring a Vampire", "Ginger Root and Hot Tea",
                "Turban Squash Harvest", "Corn Popping into Popcorn", "Cabbage Patch Umbrella",
                "Vegetable Face on a Plate", "Turnip Juggling Peas", "Squash Family Canoe", "Tiny House in a Turnip",
                "Onion", "Zucchini", "Watermelon Radish with Contrasting Rings", "Vegetable Express Train",
                "Cauliflower Sheep Flock", "Bowl of Beet Soup", "Glass of Carrot Juice", "Eggplant Opera Singer",
                "Mushroom and Pepper Dance", "Garlic Cloves Choir", "Salad Spinner Whirl", "Two Beans in a Hammock",
                "Radish", "Beetroot", "Broccoli Forest Hikers", "Rabbit Stealing a Cabbage", "Box of Golden Fries",
                "Cherry Tomatoes on the Vine", "Pumpkin Patch Wagon", "Broccoli Lifting Weights",
                "Carrot Top Flower Vase", "Zucchini Racing Car", "Kohlrabi Alien Landing", "Artichoke Dragon Egg",
                "Pepper", "Lettuce", "Grilled Vegetable Skewers", "Potato Family Portrait", "Juicy Tomato Cut in Half",
                "Sleeping Pea in a Pod Bed", "Radish Taking a Bubble Bath", "Cherry Tomato Traffic Light",
                "Horseradish in Cowboy Boots", "Scarecrow in the Lettuce Bed", "Cucumber", "Cauliflower",
                "Farm Crate of Vegetables", "Chili Pepper Breathing Fire", "Vegetable Market Umbrella",
                "Carrot Rocket Lift Off", "Tomato on a Skateboard", "Beet Blushing with a Bouquet",
                "Sweet Potato Campfire", "Brussels Sprouts", "Artichoke", "Five Peas Smiling in a Pod",
                "Ratatouille Spiral Dish", "Snail Dining on Lettuce", "Pumpkin Hot Air Balloon",
                "Shopping Trolley of Greens", "Chili Peppers on a String", "Radish Ballerinas", "Eggplant",
                "Crying Over an Onion", "Smiling Stuffed Peppers", "Spinach Strong Arm", "Pepper Lantern at Night",
                "Carrot Keyboard Keys", "Celery", "Leek", "Cucumber Slices at the Spa", "Caterpillar on a Cabbage",
                "Stack of Sliced Vegetables", "Asparagus Pencil Case", "Bell Pepper Shower Cap", "Corn",
                "Pumpkin Soup in a Pumpkin", "Okra Slices Like Stars", "Lettuce Hat Fashion Show", "Potato Sack Race",
                "Mole Stealing a Carrot", "Green Beans", "Pickle Jar on the Shelf", "Cauliflower Cloud Rain", "Peas",
                "Celery Stick Boats", "Turnip", "Broccoli", "Pumpkin" }));
            LevelRepository repo = Repo();
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("vegetables", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // A vegetable on a pale green board with a soft shadow: 48 x 48, every cell filled, the board the first colour.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette[0], Is.EqualTo("#eef6e0"), "the pale green board");
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 9));
            }
        }

        [Test]
        public void TheAmusementParkIsLevelsFromTheBalloonsToTheRollerCoaster()
        {
            LevelPack pack = StarterPack.ReadPark();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.ParkIds));
            ThemeDefinition park = Themes().Find("amusement-park");
            Assert.That(park.Name, Is.EqualTo("Amusement Park"));
            Assert.That(park.LevelIds, Is.EqualTo(StarterPack.ParkIds), "the theme is the 200, the balloons first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "vegetables").Skip(1).First(), Is.EqualTo("amusement-park"), "on the shelf, after Vegetables");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EqualTo(new[] { "Balloons", "Log Flume",
                "Illuminated Entrance Arch", "Counter-Rotating Observation Cabins", "Octopus Ride and Rotating Seats",
                "Wave Cars on Twin Rails", "Alternating Tilting Balance Tiles", "Beanbags and Return Chutes",
                "Water Jets over a Checkered Splash Pad", "Park Train and Rounded Last Car",
                "Hammer Game and Three Holsters", "Mini Boat Station", "Curled Ticket Strip",
                "Star Token Counting Track", "Mini Cars and Barriers", "Carousel Pole and Footrest",
                "Light Maze Turning Panel", "Red Balloon Dog", "Strongman Lifting Weights", "Ladybug Kiddie Ride",
                "Ride Height Chart Giraffe", "Shooting Gallery Ducks", "Laser Tag Duel", "Giant Slide on a Mat",
                "Roller Coaster Night Lights", "Cotton Candy", "Bounce House", "Bottle Knockdown Booth",
                "Game Token Counter", "Lake Fountain", "Inflatable Ball Target", "Carousel Platform Shadow",
                "Climbing Ladder Prize Stand", "Striped Slide Tower", "Night Amusement Park Panorama",
                "Water-Pistol Duck Race Booth", "Magic Act Stage", "Jumping Frog Ride", "Tilting Funhouse Tunnel",
                "Interactive Projection Floor", "Spiral Potato Food Stall", "Raised Water Channel Play Table",
                "Multilevel Climbing Net", "Single-Seat Pedal Loop", "Rope-Pull Mini Raft",
                "Light-Up Rhythm Button Wall", "Padded Jump Mat Course", "Rotating Disc Step Game",
                "String-Guided Toy Fish Obstacle", "Soft Ball Basket Drop", "Suspended Rings over Foam Blocks",
                "Hand-Cranked Planet Parade", "Foosball Booth with Ball Window", "Arena with Illuminated Foot Pedals",
                "Animal Height Marker by a Wheel", "Rotary Exit Gate", "Mechanical Fairground Organ Face",
                "Low-Speed Kart Ramp Through Foam", "Double-Deck Park Viewing Cabin", "Wire Loop Skill Game",
                "Vertical Disc Target Wall", "Chain Claw and Soft Toys", "Sea-Animal Shadows in a Dark Water Ride",
                "Swinging Gondola on an Oval Track", "Rotating Direction Arrows", "Chair Swing with Unequal Hangers",
                "Park Train Entering the Station", "Glass Observation Elevator at Two Heights",
                "Carousel Music Box Horse", "Two Adjustable Queue Gates", "Walkway through Rotating Colored Rings",
                "Rope Rings and Lit Targets", "Night Train Ticket Booth and Paper Roll",
                "Gondola with a Lowered Summer Shutter", "Coin Digger over the Square Pit",
                "Show Schedule and Ticket Punch", "Mini River Ride Lock and Two Gates",
                "Ring Toss and Three Wall Hooks", "Carnival Balloon Cabinet", "Shadow Stage and Tempo Sign",
                "Photo Booth Flash", "Gondola secondary swing arm", "Bubble arch and soap fan",
                "Circus Curtain and Stairs", "Cloth fish prize and hook", "Chair Swing Splayed Chains",
                "Mini Train Ticket Return", "Rope Game Paired Pulleys", "Marble Race Track Fork",
                "Tower Target Three Discs", "Water Target Tilted Flag", "Awning Wristband Color Row",
                "Laughing Clown Gate", "Green Dragon Coaster", "Swan Pedal Boats", "Tiger Face Paint",
                "Chair Lift over the Park", "Steam Organ Carousel Horse", "Trick Monkey on a Ball",
                "Fair Goose with a Ribbon", "Juggling Seal with Hoops", "Popcorn", "Candy Apple", "Rotating Drum Room",
                "Paired Mirror Infinity Tunnel", "Bell and Weight Strength Tester", "Pedal Animal Seats around a Hub",
                "Family Train Leaving a Themed Tunnel", "Three Rising Targets", "Ball Race Curved Sockets",
                "Coaster Loop at Sunset", "Fortune Teller Booth", "Bungee Trampoline Jump", "Folded Park Map",
                "Pirate Swing Boat", "Log Flume Lift Hill", "Goat Petting Corner", "Water Slide Tangle",
                "Parachute Drop Seats", "Cowboy Shootout Cutouts", "Ticket", "Ring Toss", "Mini Golf Windmill Hole",
                "Waving Bear Mascot", "Bubble Machine Fun", "Whack-a-Mole Table", "Giant Teddy Won at the Fair",
                "Mirror Maze Lost Boy", "Kiddie Train in the Tunnel", "Zip Line over the Lagoon",
                "Viking Longship Swing", "Marching Band Tuba Player", "Circus Tent", "Mini Train",
                "Fireworks over the Castle", "Giant Swirl Lollipop", "Flower Parade Float", "Churros in a Paper Cone",
                "Bumper Car Crash", "Drop Tower Scream", "Candy Apple Row", "Caterpillar Coaster Hill",
                "Fun Fair Spinning Chairs", "Bumper Car", "Pendulum Ride", "Wristband Check Stand",
                "Ice Cream Tricycle", "Goldfish in a Prize Bag", "Prize Wheel Spin", "Candy Floss Cloud",
                "Spooky Ghost Train Engine", "Cotton Candy Poodle", "Snow Cone in Three Colors", "Bingo Night Cards",
                "Swing Ride", "Hall of Mirrors", "Carousel Unicorn", "Screaming Front Row Riders",
                "Wobbly Funhouse Mirror", "Tunnel of Love Boat", "Park Fountain with Pigeons", "Merry Trampoline Foxes",
                "Ferris Wheel Gondola View", "Clown Car Overflow", "Teacup Ride", "Pulley Prize Cabinet",
                "Fair Poster Photo Booth", "Haunted House Ride", "Rainbow Slush Cup", "Spinning Saucer Ride",
                "Clown Shoes and a Bow Tie", "Swing Ride at Full Spin", "Balloon Dart Wall", "Hippo Mouth Ball Toss",
                "Magician Rabbit Show", "Drop Tower", "Coin-Op Rocket Ride", "Entry Tickets and a Map Pin",
                "Ring Toss Bottles", "Cup of Loaded Fries", "Parade Drummer Bear", "Ticket Booth", "Water Slide",
                "Hot Dog Stand", "Juggler on a Unicycle", "Ice Lolly Seesaw", "Spin Art Splatter Booth", "Pirate Ship",
                "Teddy Bear Prize Wall", "Roller Coaster Photo Booth", "Plush Alien Claw Machine",
                "Giant Chess on the Plaza", "Hook-a-Duck", "Splashdown Log Plunge", "Popcorn Cart on Wheels",
                "Carousel", "Ticket Booth Moustache Man", "Sky Ride", "Ferris Wheel", "Roller Coaster" }));
            LevelRepository repo = Repo();
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("amusement-park", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // A fairground sight: 48 x 48, sky over grass,
                // every cell filled, the sky the first colour.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette[0], Is.EqualTo("#bde4ff"), "the sky");
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 10));
            }
        }

        [Test]
        public void TheFoodIsLevelsFromTheCookieToTheOmeletteWithTheIceCreamAmongThem()
        {
            LevelPack pack = StarterPack.ReadFood();
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.FoodIds));
            Assert.That(pack.Levels.Select(e => e.Name), Is.EqualTo(new[] { "Cookie", "Donut", "Fries", "Cupcake",
                "Sandwich", "Hot Dog", "Burger", "Pizza", "Taco", "Pancakes", "Sushi", "Cinnamon Roll", "Onion Rings",
                "Cheesecake", "Brownie", "Milkshake", "Macaron", "Muffin", "Nachos", "Kebab", "Simit", "Lasagna",
                "Omelette", "Baklava", "Kol Böreği", "Mantı Bowl", "Hummus Plate", "Belgian Waffle", "Cheese Ravioli",
                "Samosa", "Gyoza Fan", "Marble Cake", "Paella Pan", "Onigiri", "Bibimbap Bowl", "Imam Bayildi",
                "Kumpir", "Tarhana Soup", "Churros Cone", "Lemon Tart", "Tres Leches Slices", "Focaccia Tray",
                "Cilbir Poached Eggs", "Cracked Creme Brulee", "Omurice with a Ketchup Stripe", "Three-Egg Shakshuka",
                "Preserved-Lemon Chicken Tagine", "Purple Potato Causa Stack", "Cold Beet Saltibarsciai",
                "Fish-Shaped Taiyaki", "Boat-Shaped Khachapuri", "Layered Mille-Feuille Slice",
                "Nasi Lemak on a Banana Leaf", "Folded Spinach Gozleme", "Okonomiyaki with Zigzag Sauce",
                "Flammkuchen Slice with Onions", "Three Colorful Mochi Halves", "Purple Sticky Rice with Mango",
                "Freekeh Pilaf with a Vegetable Ring", "White Idli in a Perforated Tray",
                "Griddled Arepa with Avocado Filling", "Medovik with Thin Honey Layers",
                "Olive Khobz with Cross Scores", "Circassian Chicken with Paprika Oil",
                "Stroopwafel with a Caramel Seam", "Split Scone with Butter and Jam", "Karaage with a Lemon Wedge",
                "Satay Skewers on a Banana Leaf", "Spanish Tortilla with Potato Layers",
                "Almond Pastilla with Cinnamon Lattice", "Tequeño with a Spiral Wrap and White Cheese",
                "Brigadeiros in Colorful Paper Cups", "Lancashire Hotpot in a Crock",
                "Georgian Lobiani with Bean Filling", "Pão de Queijo with Cracked Crusts",
                "Khao Soi with Crispy Noodles", "Bobotie with an Egg Custard Top", "Oyakodon with Egg and Scallions",
                "Pastel de Nata with Caramel Spots", "Msemen with an Open Layered Corner",
                "Haleem with Fried Onions and Lemon", "Spanakopita with a Spinach Corner",
                "Layered Halo-Halo with Ube", "Ethiopian Firfir on Injera", "Esquites with Corn, Cheese and Lime",
                "Icelandic Kleinur with a Twisted Knot", "Belgian Stoemp with Vegetable Pieces",
                "Prebranac with Baked Beans and Onions", "Serabi Pancake and its Toasted Rim",
                "Ondeh-Ondeh with Palm Sugar Filling", "Maultaschen with Crimped Edges",
                "Sukuma Wiki with Tomato Strips", "Kroppkakor and Onion Filling", "Stuffed Mussels", "Lahmacun",
                "Kokoreç", "Fish Sandwich", "Tantuni", "Maraş Ice Cream", "Çiğ Köfte", "Lokma", "Bici Bici",
                "Fried Mussels", "Chickpea Pilaf", "Liver Skewer", "Açma", "Meatball Sandwich", "Çiğ Börek", "Pişi",
                "Tulumba", "Boyoz", "Patso", "Şambali", "Leblebi", "Şıra", "Walnut Sucuk", "Künefe",
                "Manoushe Zaatar Flatbread", "Strukli curled cheese layer", "Hoto Noodles and Squash",
                "Banh xeo fold and sprouts", "Picarones with Syrup", "Saltah foam and red rim",
                "Turogomboc Dumplings", "Chebakia with Sesame", "Talo with Cheese Filling",
                "Tahdig crisp base and rice", "Khinkali pleated pouch", "Mapo tofu and red chili oil",
                "Bungeoppang Bean Filling", "Cachapa with White Cheese", "Sopaipilla with fork holes",
                "Pupusa with purple cabbage", "Fesenjan with Pomegranate", "Koshari with Crisp Onions",
                "Ningyoyaki Face Cakes", "Calzone with Crimped Edge",
                "Döner", "İskender", "Yaprak Sarma", "İçli Köfte", "Ramen", "Spaghetti and Meatballs",
                "Dim Sum Basket", "T-Bone Steak", "Roast Chicken", "Tiramisu", "Profiteroles", "Banana Split" }));
            ThemeDefinition food = TestLevels.Themes.Find("food");
            Assert.That(food.Name, Is.EqualTo("Food"));
            Assert.That(TestLevels.Themes.Themes.Last().ThemeId, Is.EqualTo("food"), "in the game, after Fruits");
            Assert.That(food.Visual.Cover, Is.EqualTo("food-pizza"));
            // cube-hunt's Ice Cream, moved from Nature (its file unchanged: themes.json places it), among the 23 dishes by
            // its difficulty; the twelve added later LevelsToBeAdded's ten and its expansions' eighty among them (114 in all),
            // the twenty-four more street dishes and sweets (138), and the twelve that bring the theme to a hundred and fifty;
            // the Cookie still opens the theme and the Bibimbap Bowl closes it.
            Assert.That(food.LevelIds, Is.EqualTo(new[] {
                "food-cookie", "food-kol-boregi", "fo5-stroopwafel-caramel-seam", "fo6-msemen-open-layered-corner",
                "fo7-ondeh-ondeh-palm-sugar", "fish-sandwich", "meatball-sandwich", "fo9-sopaipilla-three-fork-holes",
                "food-donut", "food-cinnamon-roll", "food-baklava", "food-manti-bowl", "food-belgian-waffle",
                "food-cheese-ravioli", "food-samosa", "food-gyoza-fan", "food-marble-cake", "food-paella-pan",
                "food-onigiri", "food-kumpir", "food-churros-cone", "food-lemon-tart", "food-tres-leches-slices",
                "fo3-creme-brulee-crust", "fo3-omurice-ketchup", "fo3-shakshuka-three-eggs",
                "fo3-purple-potato-causa", "fo3-beet-saltibarsciai", "fo3-fish-shaped-taiyaki",
                "fo3-boat-shaped-khachapuri", "fo3-mille-feuille-slice", "fo3-banana-leaf-nasi-lemak",
                "fo4-spinach-gozleme-fold", "fo4-three-color-mochi-halves", "fo4-purple-sticky-rice-mango",
                "fo4-freekeh-vegetable-ring", "fo4-idli-perforated-tray", "fo4-avocado-filled-arepa",
                "fo4-medovik-thin-layers", "fo5-satay-banana-leaf-fan", "fo5-spanish-tortilla-wedge",
                "fo5-tequeno-spiral-seam", "fo5-brigadeiro-paper-cups", "fo5-lancashire-hotpot",
                "fo6-georgian-lobiani-bean-cross-section", "fo6-pao-de-queijo-cracked-buns",
                "fo6-khao-soi-crunchy-noodles", "fo6-bobotie-egg-custard-top", "fo6-oyakodon-egg-and-scallions",
                "fo6-pasteis-de-nata-caramel-top", "fo6-haleem-with-fried-onions-and-lemon",
                "fo6-spanakopita-spinach-corner", "fo7-ethiopian-firfir-injera", "fo7-esquites-corn-cup",
                "fo7-kleinur-loop-knot", "fo7-stoemp-vegetable-mash", "fo7-prebranac-bean-casserole",
                "fo7-serabi-pancake-bowl", "fo7-maultaschen-crimped-seams", "fo7-sukuma-wiki-greens",
                "fo7-kroppkakor-potato-dumpling", "chickpea-pilaf", "acma", "fo8-banh-xeo-fold-and-sprouts",
                "fo8-picarones-two-rings-and-syrup", "fo8-turogomboc-two-crumbed-dumplings",
                "fo8-chebakia-gold-folds-and-sesame", "fo8-talo-folded-cheese-and-red-filling",
                "fo8-tahdig-crisp-base-and-rice", "fo9-khinkali-pleated-rounded-pouch",
                "fo9-mapo-tofu-white-cubes-red-oil", "fo9-bungeoppang-tail-and-bean-filling",
                "fo9-cachapa-folded-corn-and-cheese", "fo9-pupusa-blisters-purple-cabbage",
                "fo9-fesenjan-walnut-sauce-pomegranate", "fo9-koshari-layered-grains-fried-onion",
                "fo9-ningyoyaki-embossed-face-bean-paste", "fo9-calzone-crimped-edge-two-vents", "food-fries",
                "food-hummus-plate", "food-imam-bayildi", "fo3-lemon-chicken-tagine", "fo4-onion-flammkuchen-slice",
                "fo4-olive-khobz-cross-score", "fo5-circassian-chicken", "fo5-scone-jam-butter", "fo5-karaage-lemon",
                "fo5-pastilla-cinnamon-crosshatch", "boyoz", "patso", "fo8-strukli-curled-cheese-layer",
                "fo8-hoto-noodle-strips-and-squash", "food-cupcake", "food-onion-rings",
                "fo4-okonomiyaki-zigzag-sauce", "fo6-halo-halo-ube-layered-glass", "lokma",
                "fo8-manoushe-curled-zaatar-flatbread", "fo8-saltah-foam-and-red-rim", "tiramisu", "food-sandwich",
                "maras-ice-cream", "tulumba", "doner", "food-hot-dog", "food-cheesecake", "food-cilbir", "tantuni",
                "t-bone-steak", "food-burger", "sira", "kunefe", "banana-split", "food-brownie", "food-milkshake",
                "food-tarhana-soup", "lahmacun", "roast-chicken", "food-pizza", "fried-mussels", "walnut-sucuk",
                "icli-kofte", "food-macaron", "food-muffin", "liver-skewer", "yaprak-sarma", "food-taco", "kokorec",
                "cig-borek", "dim-sum", "food-nachos", "food-kebab", "cig-kofte", "spaghetti-and-meatballs",
                "ice-cream", "leblebi", "iskender", "food-simit", "food-lasagna", "bici-bici", "profiteroles",
                "food-pancakes", "stuffed-mussels", "ramen", "food-sushi", "food-focaccia-tray", "sambali",
                "food-omelette", "pisi", "food-bibimbap-bowl" }));
            Assert.That(TestLevels.Themes.Find("nature").LevelIds, Does.Not.Contain("ice-cream"));
            LevelRepository repo = Repo();
            Assert.That(repo.Get("ice-cream").ThemeId, Is.EqualTo(ThemeLayout.UnassignedTheme));
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That(TestLevels.InGame(e.LevelId), Is.True, e.LevelId + " is in the game");
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("food", e.Name)));
                // LevelsToBeAdded's levels have art of their own (docs/LEVEL_PACK.md): what follows is the earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId)) continue;
                if (StarterPack.MoreFoodIds.Contains(e.LevelId))
                {
                    // The twenty-four more, each where it is sold or served: 48 x 48, every cell filled.
                    Assert.That((level.Picture.Width, level.Picture.Height), Is.EqualTo((48, 48)), e.LevelId);
                    Assert.That(level.Picture.CubeCount, Is.EqualTo(48 * 48), e.LevelId);
                    Assert.That(level.Picture.Palette.Length, Is.InRange(7, 12), e.LevelId);
                    continue;
                }
                if (StarterPack.FoodTo150Ids.Contains(e.LevelId))
                {
                    // The last twelve, each on a ground of its own: 48 x 48, every cell filled.
                    AssertFull48x48(level);
                    Assert.That(level.Picture.Palette.Length, Is.InRange(10, 14), e.LevelId);
                    continue;
                }
                // A dish on a warm peach board with a soft shadow, the peach the first colour.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette[0], Is.EqualTo("#fde8d7"), "the peach board");
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 9));
            }
        }

        [Test]
        public void TheAnimalsAreTheFirstEightWithSixteenMoreAmongThemByDifficulty()
        {
            LevelPack pack = StarterPack.ReadAnimals();
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.AnimalIds));
            Assert.That(pack.Levels.Select(e => e.Name), Is.EqualTo(new[] { "Armadillo", "Corgi", "Axolotl",
                "Meerkat", "Chameleon", "Platypus", "Pelican", "Puffin", "Red Panda", "Lemur", "Narwhal",
                "Hummingbird", "Woodpecker", "Guinea Pig", "Squirrel", "Toucan", "Firefly", "Dragonfly",
                "Praying Mantis", "Stag Beetle", "Flying Squirrel", "Wombat", "Sugar Glider", "Echidna", "Kingfisher",
                "Shoebill", "Aardvark", "Winter Stoat", "Spectacled Bear", "Indian Peafowl", "Striped Skunk",
                "Long-Tailed Chinchilla", "Scarlet Ibis", "Sun Moth", "Millipede", "Leaf-Tailed Gecko",
                "White-Tufted Marmoset", "Long-Legged Jerboa", "Star-Nosed Mole", "Tasmanian Devil Chest Stripe",
                "Kakapo Face Disc", "Flying Fox Wing Cape", "Long-Eared Desert Hedgehog", "Long-Billed Kiwi",
                "Blue-Footed Booby Dance", "Leaf Insect Wing Veins", "Honey Badger with a Silver Mantle",
                "Numbat with Tapering Stripes", "Gharial's Long Snout and Tip", "Secretary Bird's Quill Crest",
                "Giant Anteater with a Sweeping Tail", "Dik-Dik with a Pointed Nose", "White-Spotted Quoll",
                "Dormouse with a Bushy Tail", "Flying Dragon Lizard's Fan", "Common Adder's Dorsal Zigzag",
                "Greater Bilby with a Two-Tone Tail", "Spotted Linsang with a Banded Tail",
                "Sengi with a Flexible Snout", "Striped Tenrec with Yellow Quills", "Male Hammer-Headed Bat",
                "Cassowary with Casque and Red Wattles", "Umbrellabird with a Hanging Wattle",
                "Aye-Aye Reaching into a Branch", "Mole Cricket with Shovel Forelegs",
                "Bagworm Caterpillar with a Pyramidal Case", "Chinese Water Deer and Curved Tusks",
                "Maned Wolf and Long Black Legs", "Bornean Bearded Pig", "Greater Kudu with Spiral Horns",
                "Pronghorn and Forked Horns", "Crested Gecko Lashes and Toepads", "Bharal on a Rocky Ledge",
                "Crested Porcupine Quills", "Markhor with Two Spiral Horns", "Sun Bear and the Crescent Bib",
                "Solenodon and its Jointed Snout", "Pika Carrying a Bundle of Grass", "Blesbok with a White Blaze",
                "North American Fisher on a Log", "Thorny Devil and False Head", "Silky Anteater and its Curled Tail",
                "Ringtail and Long Banded Tail", "Kagu with a Crested Head and Striped Wing",
                "Duiker with a Dark Forelock", "Four-Eyed Opossum and Pale Eye Spots", "Hoopoe", "Rhinoceros Beetle",
                "Seagull", "Louse", "Leaf Insect", "Robin", "Stork", "Wagtail", "Starling", "Stink Bug", "Magpie",
                "Turtle Dove", "Jay", "Flea", "Fruit Fly", "Cormorant", "Carp", "Kestrel", "Stick Insect",
                "Great Tit", "Mole", "Finch", "Hornet", "Silverfish", "Bedbug", "Tick", "Bee-Eater", "Heron", "Coot",
                "Water Strider", "Earwig", "Swallow", "Tarantula", "Jackdaw", "Cicada", "Termite", "Cockchafer",
                "Nightingale", "Bumblebee", "Pill Bug", "Black Widow", "Weasel", "Marten", "Sparrow", "Aphid",
                "Centipede", "Horsefly", "Wasp", "Aardwolf and Erect Mane", "Black-Backed Jackal",
                "Red Rock Wallaby on a Ledge", "Fennec with Dark Ear Tips", "Yellow-Cheeked Gibbon",
                "Red-Faced Uakari", "Gelada with Red Chest Patch", "Gundi in a Rock Crevice",
                "Kokako and Blue Wattles", "Rock Hyrax in the Sun", "Binturong tail and whiskers",
                "Saiga wide drooping nose", "Tarsier amber eyes", "Short-Horned Takin", "Leaping Springhare",
                "Musk ox horn boss and coat", "Pale-Throated Tayra", "Cuban Hutia on a Branch", "Striped Nyala",
                "White-Tailed Zorilla",
                "Dalmatian", "Husky", "Dachshund", "Pug", "Kangal", "Siamese Cat", "Van Cat", "Alpaca",
                "Highland Cow", "Ibex", "Puma", "Serval", "Wolverine", "Coati", "Marmot", "Emu", "Macaw", "Budgie",
                "Kookaburra", "Vulture", "Barn Owl", "Pheasant", "Mallard", "Cobra", "Iguana", "Fire Salamander" }));
            ThemeDefinition animals = TestLevels.Themes.Find("animals");
            Assert.That(TestLevels.Themes.Themes.First().ThemeId, Is.EqualTo("animals"), "in the game, first");
            // The first eight (cube-hunt's Fish, Rubber Duck and Cat, the starter pack's five; their files unchanged) and
            // the sixteen added animals and LevelsToBeAdded's ten and its expansions' eighty among them by difficulty (114 in all),
            // the forty-eight more birds, insects and small animals (162 with the last expansions' twenty), and the twenty-six
            // that bring the theme to two hundred with Task 60's twelve (188); the Fox still closes the classics.
            Assert.That(TestLevels.ClassicOf("animals"), Is.EqualTo(new[] {
                "fish", "chick", "animal-firefly", "animal-praying-mantis", "animal-flying-squirrel", "animal-wombat",
                "animal-echidna", "animal-winter-stoat", "an3-star-nosed-mole", "an3-tasmanian-devil-chest-stripe",
                "an3-blue-footed-booby", "an4-numbat-tapered-stripes", "an4-secretary-bird-quills",
                "an5-striped-tenrec", "an5-umbrellabird-wattle", "an6-chinese-water-deer-tusks",
                "an6-maned-wolf-long-legs", "an6-greater-kudu-body-stripes", "an6-bharal-blue-sheep",
                "an6-crested-porcupine-quills", "an7-solenodon-long-snout", "an7-blesbok-white-blaze",
                "an7-fisher-long-tail", "an7-silky-anteater-curled-tail", "an7-kagu-striped-wing",
                "an7-duiker-forelock", "an7-four-eyed-opossum", "hoopoe", "rhinoceros-beetle", "seagull", "louse",
                "an8-aardwolf-erect-mane", "an8-black-backed-jackal-saddle", "an8-red-rock-wallaby-ledge",
                "an8-gundi-rock-grip", "an8-rock-hyrax-sunning", "an9-binturong-branch-tail-and-whiskers",
                "an9-cuban-hutia-cheeks-grasp", "an9-nyala-side-stripes-yellow-legs",
                "an9-zorilla-split-forehead-and-tail", "coati", "animal-armadillo", "animal-corgi",
                "animal-dragonfly", "animal-stag-beetle", "animal-sugar-glider", "animal-kingfisher",
                "animal-shoebill", "animal-aardvark", "animal-spectacled-bear", "animal-peacock",
                "animal-striped-skunk", "animal-long-tailed-chinchilla", "animal-scarlet-ibis", "animal-millipede",
                "animal-leaf-tailed-gecko", "an3-marmoset-ear-tufts", "an3-jerboa-leap", "an3-kakapo-face-disc",
                "an3-flying-fox-wing-cape", "an3-kiwi-long-bill", "an3-leaf-insect-veins",
                "an4-honey-badger-silver-mantle", "an4-gharial-snout-bulb", "an4-giant-anteater-sweep-tail",
                "an4-dik-dik-pointed-nose", "an4-spotted-quoll", "an4-dormouse-branch-tail",
                "an4-draco-fanned-patagium", "an4-viper-dorsal-zigzag", "an5-long-eared-bilby", "an5-spotted-linsang",
                "an5-sengi-flexible-snout", "an5-hammer-headed-bat", "an5-cassowary-casque",
                "an5-mole-cricket-shovels", "an5-bagworm-case", "an6-borneo-bearded-pig",
                "an6-pronghorn-forked-horns", "an6-crested-gecko-lashes", "an6-markhor-double-spiral-horns",
                "an6-sun-bear-bib-and-long-tongue", "an7-pika-hay-bundle", "an7-thorny-devil-false-head",
                "an7-ringtail-striped-tail", "leaf-insect", "robin", "stork", "wagtail", "an8-fennec-dark-ear-tips",
                "an8-yellow-cheeked-gibbon-hanging-arm", "an8-uakari-red-face", "an8-gelada-red-chest-patch",
                "an8-kokako-blue-wattles", "an9-saiga-wide-drooping-nose", "an9-tarsier-amber-eyes-nose-bridge",
                "an9-takin-high-shoulder-short-horns", "an9-springhare-long-hind-feet",
                "an9-musk-ox-horn-boss-and-coat", "an9-tayra-pale-throat-and-blunt-tail", "highland-cow", "frog",
                "animal-axolotl", "animal-sun-moth", "an3-long-eared-hedgehog", "an5-aye-aye-foraging-finger",
                "starling", "stink-bug", "magpie", "turtle-dove", "ibex", "pheasant", "animal-meerkat",
                "animal-chameleon", "jay", "flea", "fruit-fly", "cormorant", "dachshund", "marmot", "animal-platypus",
                "animal-pelican", "carp", "kestrel", "stick-insect", "great-tit", "dalmatian", "iguana",
                "animal-puffin", "mole", "finch", "hornet", "silverfish", "husky", "mallard", "turtle",
                "animal-red-panda", "bedbug", "tick", "bee-eater", "kookaburra", "barn-owl", "rubber-duck",
                "animal-lemur", "heron", "coot", "water-strider", "pug", "macaw", "animal-narwhal",
                "animal-hummingbird", "earwig", "swallow", "tarantula", "emu", "vulture", "animal-woodpecker",
                "animal-guinea-pig", "jackdaw", "cicada", "termite", "alpaca", "budgie", "penguin", "cockchafer",
                "nightingale", "bumblebee", "siamese-cat", "cobra", "animal-squirrel", "pill-bug", "black-widow",
                "weasel", "kangal", "wolverine", "animal-toucan", "marten", "sparrow", "aphid", "van-cat", "serval",
                "centipede", "horsefly", "wasp", "puma", "fire-salamander", "cat", "fox" }));
            Assert.That(animals.LevelIds.Count, Is.EqualTo(200), "with the mechanics' twelve");
            LevelRepository repo = Repo();
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That(TestLevels.InGame(e.LevelId), Is.True, e.LevelId + " is in the game");
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("animals", e.Name)));
                // LevelsToBeAdded's levels have art of their own (docs/LEVEL_PACK.md): what follows is the earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId)) continue;
                if (StarterPack.MoreAnimalIds.Contains(e.LevelId) || StarterPack.AnimalsTo200Ids.Contains(e.LevelId))
                {
                    // The forty-eight and the twenty-six more, each where it is met: 48 x 48, every cell filled.
                    Assert.That((level.Picture.Width, level.Picture.Height), Is.EqualTo((48, 48)), e.LevelId);
                    Assert.That(level.Picture.CubeCount, Is.EqualTo(48 * 48), e.LevelId);
                    Assert.That(level.Picture.Palette.Length, Is.InRange(5, 12), e.LevelId);
                    continue;
                }
                // An animal under a pale sky on a strip of grass, the sky the first colour.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette[0], Is.EqualTo("#cdeefd"), "the sky");
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 9));
            }
        }

        [Test]
        public void TheNatureIsTheFirstNineWithFifteenMoreAmongThemByDifficulty()
        {
            LevelPack pack = StarterPack.ReadNature();
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.NatureIds));
            Assert.That(pack.Levels.Select(e => e.Name), Is.EqualTo(new[] { "Geyser", "Glacier", "Canyon",
                "Waterfall", "Iceberg", "Cave", "Acorn", "Pinecone", "Cocoon", "Oasis", "Hot Spring", "Tree Stump",
                "Geode", "Pebbles", "Honeycomb", "Tide Pool", "Basalt Columns", "Sea Arch", "Blue Hole", "Salt Flat",
                "Meander", "Ice Cave", "Wind-Sculpted Dunes", "Coral Atoll", "Hoodoo Spires", "Obsidian Flow",
                "Glacial Striations", "Avalanche Debris Fan", "Wave-Cut Platform", "Limestone Pavement",
                "Petrified Wood Section", "Living Root Bridge", "Subsidence Lake", "Tundra Stone Polygons",
                "Inclined Shale Beds", "Sandstone Tafoni Cavities", "Glacial Terminal Moraine Arc",
                "Sinking Stream at a Karst Swallow Hole", "Solifluction Terraces", "Rock Glacier Tongue",
                "Coastal Blowhole", "Spring-Fed Travertine Terraces", "Mossy Freshwater Tufa",
                "Polygonal Dry Mud Cracks", "Cliff-Foot Debris Cone", "Snow Crescent Behind a Rock",
                "Desert Varnish on Stone Islands", "Layered Lava Tube Cutaway", "Crescent Oxbow Lake",
                "Underwater Pillow Lavas", "Horseshoe Glacial Cirque", "Striped Slot Canyon",
                "Sandstone Cross-Bedding", "Beach Sand Cusps", "Raised Fossil Shore Terrace",
                "Exposed Tidal Sand Ridges", "Branched Fulgurite in Dark Sand", "Soil Rings in a Circular Sinkhole",
                "Tombolo Linking Island and Coast", "Braided River around Gravel Bars",
                "Glowing Mycelium Around a Log", "Wind-Exposed Desert Pavement", "Joined Stalactite and Stalagmite",
                "Medial Moraine at Two Joining Glaciers", "Converging Gullies on a Clay Slope",
                "Wind-Carved Yardang Ridges", "Rocky Karst Spring Fan", "Sea Stack and Foam Ring",
                "Esker Ridge Across the Plain", "River Rock Pothole with a Pebble",
                "Lagoon and Three-Armed Tidal Delta", "Weathered Corestone and Loose Fragments",
                "Anticline and Syncline Folded Strata", "Lake Ice-Push Ridge", "Marsh Channel and Natural Levees",
                "Alluvial Fan with Three Channels", "Sharp Arête Between Two Valleys",
                "Limestone Grooves and a Shared Hollow", "Sunlit Penitente Ice Blades", "Two Barchan Sand Dunes",
                "Pressure Ridge in Dry Salt Crust", "Pingo with a Split Crest", "Three Wave Ridges on a Lakeshore",
                "River Pebbles Tilted by a Flood", "Submerged Forest Stumps", "Rockfall Impact Pits",
                "Wave-Cut Rock Notch", "Dark Lava Dike in Pale Rock", "Broken Ice Dam Flood", "Bubbling Mud Pot",
                "Wind-Eroded Pedestal Rock", "Temporary Lake between Dunes", "Landslide Scar and Debris",
                "Submarine Canyon Edge", "Ice Wedge in a Rock Fissure", "Three Hexagonal Basalt Tops",
                "Turquoise Travertine Pools", "Curled Drying Clay", "Wind-shaped snow cornice",
                "Shadowed Sinkhole Lake", "Honeycomb Sandstone", "Cave Calcite Waterline",
                "Glacial erratic on pale sand", "Meander with Scroll Bars", "Needle ice lifting bare soil",
                "Porcini", "Chanterelles", "Morel", "Ink Caps", "Bracket Fungus", "Fairy Ring", "Coral Fungus",
                "Indigo Milk Cap", "Oak Leaf", "Rose Hips", "Rowan Berries", "Milkweed Pod", "Pussy Willow",
                "Hazel Catkins", "Teasel", "Larch Cones", "Sprouting Acorn", "Dragon's Blood Tree", "Birch Grove",
                "Wisteria", "Hollow Tree", "Roots Under an Oak", "Windswept Tree", "One Tree, Four Seasons",
                "Joshua Tree", "Forest Path", "Inside an Anthill", "Termite Mound", "Paper Wasp Nest",
                "Weaver Bird's Nest", "Rabbit Burrow", "Frogspawn", "Shed Antler", "Monarch Chrysalis",
                "Firefly Meadow", "Glow-Worm Cave", "Scallop Shell", "Queen Conch", "Cowrie Shells", "Sea Glass",
                "Driftwood", "Mermaid's Purse", "Whirlpool", "Glowing Bay", "Amethyst Cluster", "Pyrite Cubes",
                "Malachite", "Agate Slice", "Gypsum Rose", "Watermelon Tourmaline", "Fire Opal", "Fluorite",
                "Mosquito in Amber", "Gold in Quartz", "Cave of Crystals", "Fjord", "Alpine Lake",
                "Savanna at Sunset", "Lavender Rows", "Poppy Field", "Rice Terraces", "Crater Lake",
                "Lava Into the Sea", "Black Smoker", "Frozen Waterfall", "Karst Towers", "Rainbow Mountains",
                "Balanced Rock", "Prismatic Spring", "Misty Firs", "Stepping Stones", "Ice Bubbles",
                "Above the Clouds", "Desert Buttes" }));
            // The first nine (cube-hunt's Mushroom, Sunset and Ringed Planet, the starter pack's five, Tulip among them;
            // their files unchanged) and the fifteen added sights and LevelsToBeAdded's ten and its expansions' eighty among them by difficulty (114 in all),
            // and the seventy-four that bring the theme to two hundred with Task 60's twelve (188); the Leaf still opens the
            // theme and the Sunflower closes the classics.
            Assert.That(TestLevels.ClassicOf("nature"), Is.EqualTo(new[] {
                "leaf", "nature-geyser", "nature-basalt-columns", "nature-ice-cave", "nature-obsidian-flow",
                "nature-avalanche-fan", "nature-living-root-bridge", "nature-inclined-shale", "na3-sinking-stream",
                "na3-solifluction-terraces", "na3-coastal-blowhole", "na3-freshwater-tufa", "na3-polygonal-mudcracks",
                "na4-layered-lava-tube", "na4-striped-slot-canyon", "na4-beach-sand-cusps",
                "na4-raised-fossil-shore-terrace", "na5-tidal-sand-ridges", "na5-stalactite-stalagmite-column",
                "na5-medial-moraine-confluence", "na5-clay-slope-gullies", "na6-yardang-tapering-ridges",
                "na6-lagoon-flood-tide-delta", "na6-weathered-corestone-colluvium", "na6-anticline-syncline-strata",
                "na7-alluvial-fan-three-branches", "na7-sharp-arete-two-valleys", "na7-sunlit-penitentes",
                "na7-paired-barchan-dunes", "na7-salt-pressure-ridge", "na7-pingo-split-crest",
                "na7-flood-imbricated-pebbles", "na8-dark-lava-dike-crosscut",
                "na8-spring-flood-ice-dam-three-breaks", "na8-temporary-interdune-lake",
                "na8-submarine-canyon-shelf-edge", "na8-ice-wedge-in-rock-fissure",
                "na9-drying-clay-plate-curled-edges", "na9-cave-waterline-calcite-band", "glowing-bay", "misty-firs",
                "ice-bubbles", "above-the-clouds", "nature-glacier", "nature-canyon", "nature-tide-pool",
                "nature-sea-arch", "nature-blue-hole", "nature-salt-flat", "nature-meander",
                "nature-wind-sculpted-dunes", "nature-coral-atoll", "nature-hoodoo-spires",
                "nature-glacial-striations", "nature-limestone-pavement", "nature-petrified-wood",
                "nature-subsidence-lake", "nature-tundra-stone-polygons", "na3-ring-moraine",
                "na3-rock-glacier-tongue", "na3-travertine-terraces", "na3-cliff-debris-cone",
                "na4-snow-crescent-behind-rock", "na4-dark-desert-varnish", "na4-oxbow-lake-cutoff",
                "na4-underwater-pillow-lavas", "na4-glacial-cirque", "na4-sandstone-cross-beds",
                "na5-fulgurite-dark-sand", "na5-sinkhole-soil-rings", "na5-tombolo-sand-link",
                "na5-braided-river-bars", "na5-glowing-mycelium", "na5-desert-stone-pavement", "na6-karst-spring-fan",
                "na6-sea-stack-foam-ring", "na6-esker-gravel-snake", "na6-river-rock-pothole",
                "na6-ice-push-lake-ridge", "na6-marsh-channel-natural-levees", "na7-limestone-runoff-grooves",
                "na7-lake-parallel-wave-ridges", "na7-submerged-forest-stumps", "na8-rockfall-three-impact-pits",
                "na8-wave-cut-coastal-notch", "na8-mud-pot-three-bubbles", "na8-wind-eroded-mushroom-rock",
                "na8-landslide-scar-and-debris-tongue", "na9-basalt-column-three-hexagonal-tops",
                "na9-travertine-overflow-terraces", "na9-sinkhole-lake-layered-shadow",
                "na9-sandstone-honeycomb-weathering", "na9-glacial-erratic-pale-sand-contact",
                "na9-river-meander-two-pale-scrolls", "coral-fungus", "shed-antler", "amethyst-cluster",
                "pyrite-cubes", "alpine-lake", "karst-towers", "nature-waterfall", "nature-iceberg",
                "nature-wave-cut-platform", "na3-sandstone-tafoni", "na9-wind-carved-snow-cornice",
                "na9-needle-ice-lifting-bare-soil", "ink-caps", "milkweed-pod", "sprouting-acorn", "whirlpool",
                "fjord", "savanna", "lavender-rows", "frozen-waterfall", "tulip", "nature-cave", "oak-leaf",
                "hazel-catkins", "birch-grove", "four-seasons-tree", "joshua-tree", "black-smoker", "desert-buttes",
                "mushroom", "nature-acorn", "rowan-berries", "oak-roots", "windswept-tree", "scallop-shell",
                "fluorite", "gold-in-quartz", "crystal-cave", "cactus", "nature-pinecone", "morel", "anthill",
                "firefly-meadow", "glow-worm-cave", "poppy-field", "rice-terraces", "pine-tree", "chanterelles",
                "fairy-ring", "rabbit-burrow", "mermaids-purse", "amber-mosquito", "crater-lake", "nature-cocoon",
                "nature-oasis", "porcini", "teasel", "termite-mound", "queen-conch", "malachite", "nature-hot-spring",
                "bracket-fungus", "indigo-milk-cap", "larch-cones", "gypsum-rose", "watermelon-tourmaline",
                "nature-tree-stump", "nature-geode", "pussy-willow", "monarch-chrysalis", "driftwood",
                "rainbow-mountains", "balanced-rock", "rainbow", "nature-pebbles", "rose-hips", "dragon-blood-tree",
                "wisteria", "forest-path", "sea-glass", "sunset", "wasp-nest", "weaver-nest", "frogspawn",
                "agate-slice", "stepping-stones", "ringed-planet", "hollow-tree", "fire-opal", "lava-into-the-sea",
                "nature-honeycomb", "cowries", "prismatic-spring", "sunflower" }));
            Assert.That(Themes().Find("nature").LevelIds.Count, Is.EqualTo(200), "with the mechanics' twelve");
            LevelRepository repo = Repo();
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That(TestLevels.InGame(e.LevelId), Is.True, e.LevelId + " is in the game");
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("nature", e.Name)));
                // LevelsToBeAdded's levels have art of their own (docs/LEVEL_PACK.md): what follows is the earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId)) continue;
                if (StarterPack.NatureTo200Ids.Contains(e.LevelId))
                {
                    // The seventy-four more, each under a sky or on a ground of its own: 48 x 48, every cell filled.
                    AssertFull48x48(level);
                    Assert.That(level.Picture.Palette.Length, Is.InRange(5, 14), e.LevelId);
                    continue;
                }
                // A sight under a pale sky, the sky the first colour.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette[0], Is.EqualTo("#cdeefd"), "the sky");
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 8));
            }
        }

        [Test]
        public void TheCarsAreTheFirstEightWithSixteenMoreAmongThemByDifficulty()
        {
            LevelPack pack = StarterPack.ReadCars();
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.VehicleIds));
            Assert.That(pack.Levels.Select(e => e.Name), Is.EqualTo(new[] { "Dune Buggy", "Snowmobile", "Quad Bike",
                "Jeep", "Mail Truck", "School Bus", "Tanker Truck", "Double-Decker Bus", "Golf Cart", "Vintage Car",
                "Street Sweeper", "Limousine", "Ice Cream Truck", "Tow Truck", "Convertible", "Car Transporter",
                "City Microcar", "Classic Station Wagon", "Sidecar Motorcycle", "Racing Service Van",
                "Long-Nose Semi", "Pickup and Trailer", "Road Line Painter", "Three-Wheel Delivery Truck",
                "Amphibious Car", "Single-Cab Track Maintainer", "Gullwing Coupe", "Fastback Coupe",
                "Pop-Up Headlight Sports Car", "Targa-Top Sports Car", "Panoramic Roof EV Hatchback",
                "Open-Top Beach Van", "Car with Roof-Rack Skis", "EV Front Trunk", "Glass Canopy Ceremonial Car",
                "Short-Bed Crew-Cab Pickup", "Teardrop Car with Skirted Wheels", "Exposed Engine Hot Rod",
                "Front-Entry Cabin Car", "Split Rear Window Sports Coupe", "Slide-Out Camp Kitchen Car",
                "Salt-Flat Streamliner", "Vintage Half-Track Car", "Tandem Two-Seat Car", "Exoskeleton Track Car",
                "Short-Wheelbase Car with Forward-Opening Doors", "Touring Car with a Vertical Rear Spare",
                "EV Cutaway with a Sliding Battery Tray", "Off-Road Wagon with Split Tailgate",
                "City EV with Reversible Rear Seats", "Rally Car with Roof Spare-Wheel Cradle",
                "Bidirectional Driver Cabin Concept", "Open Barchetta with Twin Racing Screens",
                "Low-Floor Car with Side Platform", "Liftback with a Raised Rear Hatch",
                "Test Car with a Roof Observation Bubble", "Early Car with Side-Hinged Bonnet",
                "Classic Sedan with Fender-Mounted Spare", "Sedan with a Reverse-Rake Rear Window",
                "Pillarless Four-Door Two-Tone Hardtop", "City Car with a Forward-Folding Canvas Roof",
                "Rear Seat with an Underfloor Engine", "Long Bonnet with Exposed Side Exhausts",
                "Homologation Coupe with Split Bumper", "Fifties Car with Horizontal Tailfins",
                "Classic Japanese Coupe with Fender Mirrors", "City Car with Forward-Sliding Door",
                "Classic Car with Three-Part Rear Glass", "Saloon with a Half Rear Fender Skirt",
                "Rear-Engine Coupe with Exposed Radiator", "Electric City Car with Colored Cabin Trim",
                "Hidden Headlamps Open and Closed", "Classic Coupe with Open Rumble Seat",
                "Cutback Coupe with a Low Hatch Seam", "Picnic Car with Raised Roof Hatch",
                "Family Car with Split Front Lights", "Classic Sedan with Opposed Wipers",
                "Hatchback with Hinged Quarter Glass", "Adventure Car and Folding Rear Step",
                "City SUV with Split Headlamps", "Vintage Car Spring-Loaded Fuel Cover",
                "Family Car and Trailer Tow Ball", "Electric Car with Four Solar Roof Panels",
                "Aerodynamic Sedan with Camera Arms", "Compact Car with Opposed Doors",
                "Two Positions of Flush Door Handles", "Classic split hood hinges", "Bi-color fog lamp channel",
                "Slanted B pillar trim", "Low trunk floor", "Sliding roof rack feet", "Front-open hood scoop",
                "U-shaped wind deflector", "Uneven window beltlines", "Independent reversing lamps",
                "Dual-roll cargo cover", "Recessed parked wiper arms", "Triangular Quarter Window",
                "Wheel Air Curtain", "Flush tow hook cover", "Mud Flap with Two Mounts",
                "Door Handle Latch Cutaway", "Rear Window Dot Fade", "Raised Hood Rubber Stops",
                "Mirror welcome light oval", "Wheel Cover and Spring Clip",
                "Steam Car", "The First Motorcar", "Brass-Era Tourer", "Art Deco Coupe", "Thirties Sedan at Night",
                "Lowrider", "Hot Rod in Flames", "Muscle Car", "Wooden Wagon and Surfboards", "Supercar, Doors Up",
                "Roof Tent Camp", "Safari Car", "Dragster", "Stock Car on the Banking", "Drift from Above",
                "Rally Jump", "Endurance Racer at Dusk", "Soapbox Racer", "Solar Racer", "Jet Record Car",
                "Rock Crawler", "Demolition Derby", "Pedal Car", "Flying Car", "Driverless Taxi", "Chopper",
                "Motocross Jump", "Racing Motorcycle", "Pizza Moped", "Dolmuş", "Black Cab", "Log Truck",
                "Watermelon Truck", "Moving Day Truck", "Desert Road Train", "Painted Truck", "Milk Truck",
                "Open-Top Bus", "Flower Van", "Horse Box", "Snow Groomer", "Giant Mining Truck", "Lifeguard Truck",
                "News Van", "Car Under the Snow", "Car Wash", "Drive-In Cinema", "Car on a Lift", "Mountain Hairpins",
                "Cloverleaf Junction", "Traffic Jam", "Headlights in the Fog", "Light Trails",
                "Rain on the Windshield", "Tree on the Roof", "Packed for the Holidays", "Dog in the Car Window",
                "Scrapyard", "Car Tower", "Crash Test", "Steering Wheel", "Speedometer", "V8 Engine", "Piston",
                "Spark Plug", "Gear Stick", "Alloy Wheel", "Winter Tyre in Chains", "Car Battery", "Car Key",
                "Brake Disc", "Air Freshener", "Fuzzy Dice", "Child Car Seat" }));
            // The first eight (cube-hunt's Car, Bus and Rocket, the starter pack's five; their files unchanged) and the
            // sixteen added vehicles and LevelsToBeAdded's ten and its expansions' eighty among them by difficulty (114 in all),
            // and the seventy-four that bring the theme to two hundred with Task 60's twelve (188); the Car still opens the
            // theme and LevelsToBeAdded's Single-Cab Track Maintainer closes the classics.
            Assert.That(TestLevels.ClassicOf("cars"), Is.EqualTo(new[] {
                "car", "scooter", "ca3-short-wheelbase-forward-doors", "ca6-forward-sliding-city-door",
                "ca6-rear-fender-skirt", "ca7-opposed-rear-doors", "ca8-u-shaped-wind-deflector",
                "ca9-mirror-puddle-oval-on-curb", "jet-car", "motocross-jump", "fog-headlights", "light-trails",
                "bus", "vehicle-dune-buggy", "vehicle-city-microcar", "vehicle-gullwing-coupe",
                "vehicle-fastback-coupe", "vehicle-popup-headlight-sportscar", "vehicle-targa-sportscar",
                "vehicle-glass-roof-ev-hatchback", "vehicle-open-top-beach-van", "vehicle-ski-roof-car",
                "ca3-teardrop-fender-car", "ca3-exposed-engine-hot-rod", "ca3-front-entry-cabin-car",
                "ca3-split-rear-window-coupe", "ca3-camp-kitchen-car", "ca3-salt-flat-streamliner",
                "ca3-vintage-half-track", "ca3-tandem-two-seat-car", "ca3-exoskeleton-track-car",
                "ca4-sliding-ev-battery-tray", "ca4-split-tailgate-wagon", "ca4-reversible-ev-rear-seats",
                "ca4-rally-roof-spare-cradle", "ca4-two-way-driver-cabin", "ca4-barchetta-twin-racing-screens",
                "ca4-low-floor-access-platform", "ca4-raised-liftback-hatch", "ca5-side-hinged-bonnet",
                "ca5-fender-mounted-spare", "ca5-reverse-rake-rear-window", "ca5-pillarless-two-tone-hardtop",
                "ca5-forward-folding-canvas-roof", "ca5-rear-seat-engine-cutaway", "ca5-exposed-side-exhausts",
                "ca5-horizontal-tailfins", "ca5-fender-mirror-coupe", "ca6-three-piece-rear-glass",
                "ca6-rear-engine-exposed-radiator", "ca6-hidden-headlamp-sedan-pair", "ca6-rumble-seat-open-coupe",
                "ca6-cutback-city-coupe-hatch", "ca6-picnic-car-upright-hatch-canopy", "ca6-split-front-family-car",
                "ca7-opposed-wiper-sedan", "ca7-hinged-quarter-glass", "ca7-split-lamp-city-suv",
                "ca7-spring-fuel-cover", "ca7-rear-tow-ball", "ca7-four-panel-solar-roof", "ca7-flush-door-handles",
                "ca8-classic-split-hood-hinges", "ca8-bi-color-fog-lamp-channel", "ca8-slanted-b-pillar-trim",
                "ca8-low-trunk-floor", "ca8-sliding-roof-rack-feet", "ca8-front-open-hood-scoop",
                "ca8-uneven-window-beltlines", "ca8-dual-roll-cargo-cover", "ca9-recessed-parked-wiper-arms",
                "ca9-wheel-air-curtain-water-deflection", "ca9-flush-tow-hook-swing-cap",
                "ca9-mud-flap-two-mounting-points", "ca9-door-handle-latch-section",
                "ca9-quarter-glass-ceramic-dot-fade", "ca9-raised-hood-paired-rubber-stops",
                "ca9-classic-wheel-cover-open-clip", "flame-hot-rod", "stock-car", "chopper", "log-truck",
                "car-under-snow", "taxi", "vehicle-snowmobile", "vehicle-ev-front-trunk",
                "vehicle-short-bed-crew-cab", "ca4-rear-spare-touring-car", "ca6-electric-city-car-colored-trim",
                "ca7-camera-mirror-sedan", "ca8-independent-reverse-lamps", "ca9-fixed-triangle-window-divider",
                "thirties-sedan", "lowrider", "rally-jump", "demolition-derby", "racing-motorcycle",
                "lifeguard-truck", "steering-wheel", "vehicle-quad-bike", "vehicle-jeep",
                "ca4-roof-observation-bubble", "ca5-split-bumper-air-intakes", "ca7-folding-rear-bumper-step",
                "art-deco-coupe", "endurance-racer", "mining-truck", "mountain-hairpins", "spark-plug",
                "air-freshener", "fuzzy-dice", "vehicle-mail-truck", "vehicle-school-bus",
                "vehicle-glass-canopy-ceremonial-car", "steam-car", "muscle-car", "pizza-moped", "moving-truck",
                "road-train", "open-top-bus", "car-key", "tractor", "vehicle-tanker-truck", "wedge-supercar",
                "drift-car", "snow-groomer", "tree-on-the-roof", "speedometer", "snow-chains", "car-battery",
                "vehicle-double-decker-bus", "vehicle-golf-cart", "brass-tourer", "safari-car", "dragster",
                "pedal-car", "news-van", "child-seat", "rocket", "vehicle-vintage-car",
                "vehicle-classic-station-wagon", "first-motorcar", "roof-tent-camp", "solar-racer", "flower-van",
                "dog-in-the-window", "scrapyard", "vehicle-street-sweeper", "vehicle-limousine", "surf-wagon",
                "horse-box", "crash-test", "alloy-wheel", "brake-disc", "vehicle-ice-cream-truck",
                "vehicle-sidecar-motorcycle", "soapbox-racer", "watermelon-truck", "car-on-a-lift", "cloverleaf",
                "v8-engine", "fire-truck", "vehicle-tow-truck", "flying-car", "driverless-taxi", "car-wash",
                "rainy-windshield", "holiday-luggage", "vehicle-convertible", "vehicle-racing-service-van",
                "rock-crawler", "milk-truck", "drive-in-cinema", "piston", "gear-stick", "vehicle-car-transporter",
                "vehicle-long-nose-semi", "dolmus", "black-cab", "painted-truck", "vehicle-pickup-and-trailer",
                "vehicle-road-line-painter", "traffic-jam", "car-tower", "race-car",
                "vehicle-three-wheel-delivery-truck", "vehicle-amphibious-car", "vehicle-single-cab-track-maintainer" }));
            Assert.That(Themes().Find("cars").LevelIds.Count, Is.EqualTo(200), "with the mechanics' twelve");
            var others = Themes().Find("land-vehicles").LevelIds.Concat(Themes().Find("construction").LevelIds).Select(id => Repo().Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty, "none of them is a Land Vehicles or Construction level");
            LevelRepository repo = Repo();
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That(TestLevels.InGame(e.LevelId), Is.True, e.LevelId + " is in the game");
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("cars", e.Name)));
                // LevelsToBeAdded's levels have art of their own (docs/LEVEL_PACK.md): what follows is the earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId)) continue;
                if (StarterPack.CarsTo200Ids.Contains(e.LevelId))
                {
                    // The seventy-four more, each on a ground of its own: 48 x 48, every cell filled.
                    AssertFull48x48(level);
                    Assert.That(level.Picture.Palette.Length, Is.InRange(8, 14), e.LevelId);
                    continue;
                }
                // A vehicle under a pale sky on a road (or sand, snow or grass): 48 x 48 (drawn 48 x 36, then six more rows of
                // sky above and six of road below by Tools/level-art/pad_to_48x48.py), every cell filled, the sky the first colour.
                Assert.That((level.Picture.Width, level.Picture.Height), Is.EqualTo((48, 48)));
                Assert.That(level.Picture.CubeCount, Is.EqualTo(48 * 48));
                Assert.That(level.Picture.Palette[0], Is.EqualTo("#cde9fb"), "the sky");
                Assert.That(level.Picture.Palette.Length, Is.InRange(7, 11));
            }
        }

        [Test]
        public void TheBoatsAreLevelsFromTheCanoeToTheCruiseShip()
        {
            LevelPack pack = StarterPack.ReadBoats();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.BoatIds));
            ThemeDefinition boats = Themes().Find("boats");
            Assert.That(boats.Name, Is.EqualTo("Boats"));
            Assert.That(boats.LevelIds, Is.EqualTo(StarterPack.BoatIds), "the theme is the 200, the canoe first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "amusement-park").Skip(1).First(), Is.EqualTo("boats"), "on the shelf, after Amusement Park");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EqualTo(new[] { "Canoe", "Polynesian Outrigger Canoe",
                "Harbor Fireboat", "Baltic Three-Runner Ice Yacht", "Titicaca Reed Boat",
                "Coastal Freighter with Deck Cranes", "North Sea Lightship with Lantern Tower",
                "Bonito Fishing Boat with Spray Pipes", "Irish Currach with Parallel Oars",
                "Vaporetto with Open Boarding Deck", "Surf Kayak and Its Raised Bow", "Kerala Vallam with a High Stern",
                "Wing-Sail Catamaran and Open Net", "Hand-Towed Canal Boat", "Viking Knarr and Open Cargo Hold",
                "Swim Coaching Boat and Ladder", "Survey Boat and Sounding Arm", "Night Fishing Boat and Guide Lights",
                "Harbor Launch with Round Portholes", "Racing Yacht and Bulb Keel in Dry Dock",
                "Riverboat Shore Charger", "Research buoy and stern rail", "Bilge keels on tidal flats",
                "Lifeboat Folding Arm", "Pedal Water Bike", "Kick-Up Canoe Rudder", "Sail Training Boom End",
                "Hanging Rubber Dock Fender", "Boarding Ladder at Waterline", "Oyster Basket Wooden Pivot",
                "Old Iron Anchor", "Four-Funnel Ocean Liner", "Sailboat in a Storm", "Painted Canal Narrowboat",
                "Cardboard Box Pirate Ship", "Dragon Boat with Paddlers", "Octopus Hugging a Sailboat",
                "Ship Cat Chasing a Crab", "Penguins Adrift at Sunset", "Rowboat", "Kayak", "Hydrofoil",
                "Twin-Hull River Barge", "Cable-Laying Ship", "Floating Crane Vessel", "Three-Masted Schooner",
                "Oceanographic Vessel", "Sidewheel Canal Service Boat", "Sailing Trimaran", "Offshore Rescue Vessel",
                "Seabed Dredger", "Bow-Ramp Ro-Ro Ship", "Double-Ended Car Ferry", "Sailing Dory",
                "Wing-Sail Racing Boat", "High-Freeboard Pilot Boat", "Glass-Bottom Tour Boat", "Buoy Service Vessel",
                "Round Wicker Coracle", "Lateen-Sail Nile Felucca", "Skin-On-Frame Inuit Umiak", "Log-Sorting Workboat",
                "Wave-Energy Service Catamaran", "Passenger Ship Evacuation Slide", "Squid Fishing Boat at Night",
                "Twin-Scoop Harbor Litter Skimmer", "Thames Sailing Barge", "Fish Processor with Stern Lifeboat",
                "Junk with Red Batten Sails", "Self-Righting River Escort Boat", "Flat-Bow Pontoon Tow Boat",
                "Mussel Harvest Barge Hatches", "Stern Ramp Buoy Service Boat", "Research Raft with Folding Outriggers",
                "Local Post Boat and Aft Mail Cabinet", "Indonesian Pinisi with Overlapping Sails",
                "Nile Dahabiya with a Long Open Terrace", "Buoy Inspection Boat with a Foldout Lab Deck",
                "Split-Hull Hopper Barge", "Finnish Double-Ended Church Rowboat", "Venetian Topo with a Low Cargo Deck",
                "Lake Sailing Kayak with an Outrigger", "Egyptian Felucca with Lateen Sail",
                "Lighthouse Service Boat and Open Deck", "Round Harbor Line-Handling Boat",
                "Double Scull and Crossed Oars", "Electric Fjord Ferry and Charge Port", "Two-Chamber Inflatable Boat",
                "Lake Boat with Transom Steps", "Cargo Barge with a Chained Stern Gate", "Water taxi with a side ramp",
                "Parallel rowboat oar sockets", "Life Raft with Canopy", "Catamaran cabin bridge deck",
                "Pilot boat transfer step", "Flush Helm Seat Latch", "Ferry Towline Fairleads", "Bow Deck Side Drains",
                "Reflective Life Raft Patches", "Dredger Open Spoil Basket", "Ship in a Bottle", "Captain's Spyglass",
                "Bamboo Raft on the River", "Motorboat on a Trailer", "Duck Shaped Tour Boat",
                "Catamaran Skimming the Bay", "Canoe Carried Overhead", "Rowboat Full of Apples",
                "Lotus Boat with a Lantern", "Sailboat", "Rubber Dinghy", "Semi-Submersible Observation Boat",
                "Black Sea Taka High Stem", "Binnacle Compass", "Barge of the Pharaoh", "Boat in a Canal Lock",
                "Whale Beside the Boat", "Gondolier with a Long Oar", "Steamboat with a Big Wheel",
                "Ice Breaker in the Arctic", "Viking Shield Row", "Container Ship Stacked High",
                "Windsurfer in the Sunset", "Jet Ski", "Catamaran", "Brass Ship Propeller", "Shipwreck on the Seabed",
                "Lobster Boat and Traps", "Yellow Mini Submarine", "Bathtub Sailing a Storm", "Cruise Ship at Night",
                "Foghorn Lightship", "Surfboard Rack by the Dock", "Two Hulls in a Dry Dock", "Diver Below the Hull",
                "Speedboat", "Icebreaker", "Folded Paper Boat", "Greek Trireme", "Bow of a Tanker Ahead",
                "Inflatable Flamingo Float", "Cannon Poking Out a Porthole", "Hovercraft on the Sand",
                "Crab Steering a Paper Ship", "Lobster Claw Anchor Chain", "Fishing Boat", "Lifeboat",
                "Skull Flag Galleon", "Ship's Helm at Sea", "Lookout in the Crow Nest", "Fishing Trawler and Gulls",
                "Rubber Dinghy and Paddles", "Koi Beside a Wooden Skiff", "Teapot Houseboat", "Paddle Board Yoga Pose",
                "Tugboat", "Hovercraft", "Castaway's Log Raft", "Marina from Above", "Lanterns on the Water",
                "Kitten Captain at the Helm", "Ferry Loading Cars", "Hammock Between Two Masts",
                "Moored at a Palm Island", "Aircraft Carrier", "Swamp Airboat", "Mermaid Figurehead",
                "Floating Market Boat", "Tugboat Tooting Its Horn", "Submarine Periscope View",
                "Oars Crossed on a Crest", "Otter Beside a Yellow Kayak", "Gondola", "Submarine", "Banana Boat Ride",
                "Explorer's Caravel", "Waiter on a Floating Cafe", "Messenger Gull on a Buoy",
                "Message from a Signal Lamp", "Houseboat", "Paddle Steamer", "Ghost Ship in the Fog",
                "Rowing Eight from Above", "Remote Control Boat Pond", "Ropes and Knots Board",
                "Sailor Hat and Striped Shirt", "Ferry", "Swan Pedal Boat", "Sextant on a Chart",
                "Frog on a Lily Pad Raft", "Speedboat Jumping a Wave", "Lifeboat Hanging on Davits", "Viking Longship",
                "Dragon Boat", "Lighthouse and White Sail", "Yacht", "Harbor Life Ring", "Jet Ski Spray Turn",
                "Cargo Ship", "Cruise Ship" }));
            LevelRepository repo = Repo();
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("boats", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // A boat on the water: sky over the sea, every cell filled, the sky the first colour. 48 x 48.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette[0], Is.EqualTo("#cfeaff"), "the sky");
                Assert.That(level.Picture.Palette, Does.Contain("#2f7fc1"), "the sea");
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 12));
            }
        }

        [Test]
        public void TheAircraftAreLevelsFromThePaperPlaneToTheAirliner()
        {
            LevelPack pack = StarterPack.ReadAircraft();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.AircraftIds));
            ThemeDefinition aircraft = Themes().Find("aircraft");
            Assert.That(aircraft.Name, Is.EqualTo("Aircraft"));
            Assert.That(aircraft.LevelIds, Is.EqualTo(StarterPack.AircraftIds), "the theme is the 200, the paper plane first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "boats").Skip(1).First(), Is.EqualTo("aircraft"), "on the shelf, after Boats");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EqualTo(new[] { "Paper Plane",
                "Experimental Canard Aircraft", "Intermeshing-Rotor Synchropter",
                "Forward-Swept Wing Research Aircraft", "Long Strut-Braced Test Wing", "Polar Research Skiplane",
                "Twin-Boom Panoramic Survey Plane", "Three-Surface Test Aircraft",
                "Tailless Electric Glider from Above", "Research Drone with Solar Cowl", "Glider with a Red Tow Rope",
                "STOL Utility Plane Landing on Grass", "V-Tail Propeller Touring Plane", "Dornier Do X Flying Boat",
                "Glider with Raised Wing Airbrakes", "Parasol Monoplane and Open Struts",
                "Twin-Boom Survey Aircraft from Behind", "Trainer Aircraft with Close-Mounted Float",
                "Radial-Engine Cargo Aircraft Exhaust", "Seaplane with Wingtip Floats",
                "Short-Nosed Twin-Prop Airliner", "Open-Cockpit Training Glider", "Inverted Gull Wing Test Aircraft",
                "Regional Airliner and Cargo Hatch", "Sailplane with Wheel and Wingtip Skids",
                "Research Carrier with Empty Test Mounts", "Wind Tunnel Flow Trails", "Helicopter Rotor Hub Joints",
                "Hydrogen Plane Cutaway", "Glider Wingtip Wheel", "Floatplane Walk Strip",
                "Basket Flexible Landing Foot", "Ejection Seat", "Landing at Sunset", "Deck Catapult Launch",
                "Passenger Jet above Clouds", "Runway Glow under the Stars", "Solar Plane above the Sea",
                "Stairs Rolled to the Door", "Hot Air Balloon", "Supersonic Jet", "Motor Glider", "Uncrewed Cargo Wing",
                "Twin-Fuselage Carrier", "Scientific Observation Aircraft", "Solar-Powered Aircraft",
                "Stratospheric Research Balloon", "Vertical Tail-Sitter", "Tandem-Rotor Heavy Helicopter",
                "Amphibious Ultralight", "Three-Blade Propeller Plane", "Asymmetric Experimental Aircraft",
                "Round-Wing Experimental Aircraft", "Delta-Wing Research Aircraft",
                "Pusher-Propeller Cabin Sport Aircraft", "Rear-Engine Trijet Airliner", "Nose-Loading Cargo Plane",
                "Bubble-Cockpit Observation Helicopter", "Civil Coaxial Rotor Helicopter",
                "Wingless Lifting Body Test Aircraft", "Widebody with Folding Wingtips",
                "Hybrid Airship with Horizontal Propellers", "Single-Seat Ducted Air Taxi Concept",
                "High-Wing Cargo Glider with Ramp", "Unequal Tandem Wing Research Aircraft",
                "Flight Simulator Instructor Cutaway", "Ground-Effect Twin-Fan Prototype",
                "Airbag Landing for a Weather Probe Carrier", "Human-Powered Plane with a Canoe Cabin",
                "Civil Cargo Plane with Two Upper Aft Props", "High-Altitude Observation Aircraft with Infrared Pod",
                "Open-Seat Sightseeing Biplane", "Self-Launching Glider with Folding Propeller",
                "Beluga-Type Bulbous Cargo Aircraft", "Powered Paraglider and Pilot Harness",
                "Blended-Wing Passenger Aircraft", "Box-Wing Aircraft Front View",
                "Research Aircraft with Pusher Props", "Aerobatic Biplane with N Struts",
                "Flying-Wing Glider and Tip Fins", "Square Test Airframe with Three Props",
                "Helicopter Fenestron Tail Cross-Section", "Light Aircraft Honeycomb Wing Cutaway",
                "Delta wing gear bay doors", "Parked Prop Plane Stairs", "Removable Cargo Deck",
                "Glider tow release and cover", "Research aircraft radar dome", "Two trainer flight controls",
                "Cowling Oil Inspection Flap", "Cabin Window Shade Tab", "Nose Probes and Panel",
                "Cargo Ramp Grip Area", "Four-Engine Training Model", "Smoke Trail Formation", "Stealth Flying Wing",
                "Midair Refueling", "Rescue Winch Helicopter", "Plane Writing a Heart", "Autogyro over the Desert",
                "Skis on a Bush Plane", "Toucan Tail Jungle Jet", "Night Mail Plane and Moon", "Blimp", "Business Jet",
                "Annular-Wing Aircraft Concept", "Wing Static Discharge Tips", "Round Parachute", "Airfield Windsock",
                "Parcel Drone", "Drone Race Gate", "Seaplane on a Mountain Lake", "Airliner Nose Head On",
                "Landing Gear and Tire", "Giraffe in a Cargo Plane", "Fire Plane Dropping Water",
                "Pelican Shaped Cargo Plane", "Glider", "Air Ambulance", "Four-Rotor Cyclocopter Concept",
                "Tail Rudder Hinge Recess", "Wingsuit Flyer", "Carved Wooden Propeller", "Sky Crane and Container",
                "Cockpit Altimeter", "Paper Airplane in the Class", "Bear Flying a Biplane", "Control Tower at Dusk",
                "Crop Duster over Sunflowers", "Jet Engine Cutaway", "Birds Flying Past a Plane", "Biplane",
                "Gyrocopter", "Red Triplane", "Model Plane and Remote", "Air Race Pylon Turn", "Wing Walker",
                "Red and White Helicopter", "Hang Glider over the Hills", "Kite Shaped Like a Plane",
                "Airmail Stamp Biplane", "Ostrich Dreaming of Wings", "Propeller Plane", "Paraglider",
                "Cockpit Fan and Window Slits", "Plane in the Hangar", "Artificial Horizon", "Bamboo Copter Toy",
                "Wind Tunnel Model Test", "Sky Divers Holding Hands", "Glider Towed by a Rope",
                "Octocopter Carrying a Cake", "Dragonfly Meets a Drone", "Seaplane", "Tiltrotor", "Montgolfier Balloon",
                "Balloon Festival", "Airship over the City", "Owl Wearing Pilot Goggles", "Ultralight Trike at Sunrise",
                "Windy Day Paper Helicopters", "Ace with a White Scarf", "Hang Glider", "Crop Duster", "Jetpack Pilot",
                "Leonardo Air Screw", "Helicopter Water Bucket", "Fighter Jet from Above",
                "Checkered Flying Saucer Prop", "Airship Docked at a Mast", "Flying Carpet next to a Jet", "Helicopter",
                "Banner Tow Plane", "Turbofan Engine", "Safety Card in the Seat Back", "Moth Man Gliding Suit",
                "Ground Crew Waving Wands", "Stunt Plane", "Water Bomber", "Flying Cap and Goggles",
                "View from the Window Seat", "Pilot Cat in Aviators", "Shark Teeth Nose Art", "Toy Blocks Airport",
                "Drone", "Balsa Glider Kit", "Breaking the Sound Barrier", "Blimp with a Smile",
                "Inflatable Plane Bouncy Ride", "Fan Propeller Close Up", "Control Tower", "Flying Car over the City",
                "Camel Painted on a Jet Tail", "Fighter Jet", "Tethered Balloon with Camera Ring",
                "Golden Pilot Wings Badge", "Inflight Meal on a Tray", "Airport", "Cargo Plane", "Airliner" }));
            LevelRepository repo = Repo();
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("aircraft", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // In the sky: 48 x 48, a few clouds, every cell
                // filled, the sky the first colour.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette[0], Is.EqualTo("#a9d8ff"), "the sky");
                Assert.That(level.Picture.Palette.Length, Is.InRange(4, 11));
            }
        }

        [Test]
        public void TheLandVehiclesAreLevelsFromTheSkateboardToTheSteamTrain()
        {
            LevelPack pack = StarterPack.ReadLand();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.LandIds));
            ThemeDefinition land = Themes().Find("land-vehicles");
            Assert.That(land.Name, Is.EqualTo("Land Vehicles"));
            Assert.That(land.LevelIds, Is.EqualTo(StarterPack.LandIds), "the theme is the 200, the skateboard first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "aircraft").Skip(1).First(), Is.EqualTo("land-vehicles"), "on the shelf, after Aircraft");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EqualTo(new[] { "Skateboard", "Four-Trailer Orchard Train",
                "Electric Neighborhood Trike with Basket", "Pallet Jack with Two Front Rollers",
                "Mine Maintenance Wagon with Split Roof", "Bicycle Trailer Twin Joint", "Electric Garden Tug",
                "Underground Service Wagon", "Stair-climbing delivery cart", "Sweeper beside a raised curb",
                "Rail Cart Balance Plates", "Orchard Picking Platform", "Refuse Handcart Foot Brakes",
                "Curb Lifter Jaws", "Tram Trip Card Flap", "Self-Balancing Scooter", "Rocket Sled on Rails",
                "Farm Hay Wagon Ride", "Bicycle with a Flower Basket", "Hot Rod with Flames", "Shark Painted Race Car",
                "Husky Team Pulling a Sled", "Ice Resurfacer at the Rink", "Bicycle", "Minivan", "Cargo Tricycle",
                "Hand-Pump Rail Draisine", "Tracked Runway Maintenance Vehicle", "Desert Tour Bus",
                "Shuttered Cargo Motorcycle", "Double-Deck Commuter Train", "Side-Opening Exhibition Vehicle",
                "Street Kiosk Trailer", "Sewer Inspection Van", "City Trolleybus", "Miniature Garden Railway",
                "Maglev Train", "Bicycle Pet Trailer", "Electric Street Shuttle Pod", "Rail Snow-Broom Car",
                "Multi-Axle Heavy Hauler", "Suspended Monorail", "Rubber-Tired City Tour Train",
                "Low-Profile Electric Mine Locomotive", "Two-Wheel Recumbent Bicycle", "Rail Switch Panel Work Train",
                "Sideways-Wheel Walking Aid Concept", "Low Greenhouse Row Harvester",
                "Gullwing Beehive Transport Trailer", "Dog Sled with Twin-Ski Trailer", "Historic Lidded Handcart",
                "Penny-Farthing Bicycle", "Mountain Rack Railway Locomotive", "Rail Survey Car with Turntable",
                "Amphibious Bus Coming Ashore", "Electric Park Maintenance Trike", "Asymmetric Funicular Service Cabin",
                "Tracked Nursery Cart with Upright Tubes", "Historic Streetcar on a Turntable",
                "Hi-Rail Service Truck with Lowered Rail Wheels", "Articulated Tracked Forest Carrier",
                "Balloon-Tire Coastal Survey Vehicle", "Low Recumbent Tadpole Trike", "Glass-Roof Panoramic Rail Coach",
                "Rural Train Door with Two Boarding Steps", "Hillside Handcart with Brake Shoes",
                "Vineyard Straddle Harvester", "Rubber-Guided Tunnel Maintenance Vehicle",
                "Snowplow V Blade from the Front", "Road-Rail Maintenance Pickup and Guide Wheels",
                "Forest Forwarder with an Open Grapple", "Six-Wheel Amphibious Terrain Vehicle",
                "Mountain Rack Railway and Center Gear", "Low-Floor Shuttle with Side Ramp",
                "High-Clearance Vineyard Harvester", "Rail Inspection Car and Measuring Arm",
                "Path Sweeper and Brush Fender", "Glass Delivery Truck with A-Frame", "Camp Shuttle with Folding Steps",
                "Curb Maintenance Fork Carrier", "Minibus Battery Panel", "Trail carrier and nose skid",
                "Sports field line marker", "Glass Collection Cart", "Touring Bike Strapped Rack",
                "Metrobus bellows outer fold", "Two-Tier Bicycle Trailer", "Milk Cart Bottle Dividers",
                "Transit Door Deploying Step", "Mobile Library Shelf Flap", "Service Truck Corner Roller",
                "Ox Cart of Hay", "Camel Caravan Cart", "Reindeer Sleigh Ride", "Moon Buggy Racer",
                "Banana Car Going Bananas", "Cheese Wheel Cart Mouse", "Bamboo Cart and Panda",
                "Dinosaur Skeleton Transport", "Tandem Bike for Two", "Motorcycle", "Armored Truck",
                "Articulated City Bus", "Rubber-Tyred Metro", "Narrow-Street Dual-Station Service Vehicle",
                "Warehouse Order Picker and Raised Platform", "Rubber-Tired Tram with a Single Guide Rail",
                "Tracked Snow Survey Carrier", "Roman Chariot", "Old Tank in the Park", "Logging Truck",
                "Airport Luggage Scooter", "Bamboo Scooter with Chickens", "Monster Truck Crushing Cars",
                "Pink Limousine and Palms", "Tuk Tuk in the Rain", "Recumbent Trike Racer", "Forklift Raising a Piano",
                "Jeep Climbing a Rock", "Go-Kart", "Unicycle", "Tunnel Wall Washing Bus", "Snow Groomer at Night",
                "Train Leaving a Tunnel", "Street Food Tricycle", "Ladder Engine at a Blaze",
                "Bulldozer Pushing Hearts", "Sheep Filling a Pickup", "Go Kart Chasing a Chicken",
                "Toast Camper on a Beach", "Wind-Up Car with a Key", "Delivery Van", "Cable Car", "Baby Stroller",
                "Soapbox Derby Racer", "Car Carrier Truck", "Cargo Bike with Two Kids", "Garbage Truck with a Grin",
                "Taxi Covered in Snow", "Elephant on a Scooter", "Tram on a Steep Hill", "Shoe Shaped Parade Car",
                "Ambulance", "Tandem Bicycle", "Hoverboard Ride", "Little Red Wagon", "Covered Wagon",
                "Golden Royal Coach", "Snail Towing a Caravan", "Ambulance with Lights On",
                "Double Decker Bus Side View", "Cactus Delivery Van", "Lemon Shaped Juice Truck", "Police Car",
                "Snowplow", "Travel Trailer", "Mototaxi with a Canopy", "Two-Story Camper Bus",
                "Zebra-Striped Safari Jeep", "Penguin on a Snowmobile", "Steam Tractor at the Fair",
                "Mobile Library Bus", "Beetle Shaped City Car", "Horse Carriage", "Subway Train",
                "Orchard Train and Fruit Crates from Above", "Circus Lion Wagon", "Diesel Locomotive",
                "Fire Engine Dalmatian", "Puppy in a Motorbike Sidecar", "Donkey Cart of Melons",
                "Skateboarding Bulldog", "Camper Van", "Ice Cream Bicycle", "Steam Roller on New Road",
                "Milk Float with Bottles", "Gold Armored Bank Truck", "Rickshaw Runner", "Rickshaw", "Funicular",
                "Combine Harvester", "Toll Gate Barrier", "Racing Turtle on Wheels", "Cement Mixer Spiral Drum",
                "Traffic Jam from Above", "Garbage Truck", "Mine Cart Full of Gold", "Electric Car at the Charger",
                "Dog Hanging out the Car", "Police Motorbike Escort", "Market Van Full of Oranges", "Food Truck",
                "Freight Train", "Tractor in a Snowy Lane", "Cheetah Overtaking a Scooter", "Monster Truck",
                "Scooter Full of Balloons", "Tram", "Steam Train", "Mobile Library" }));
            // None of them is a Cars or Construction level.
            var others = Themes().Find("cars").LevelIds.Concat(Themes().Find("construction").LevelIds).Select(id => Repo().Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            LevelRepository repo = Repo();
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("land-vehicles", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // On the road: 48 x 48, sky over a road, every
                // cell filled, the sky in every picture (the first colour of all but the Subway Train, mostly its dark
                // tunnel).
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette, Does.Contain("#cde9fb"), "the sky");
                Assert.That(level.Picture.Palette, Does.Contain("#7d8597"), "the road");
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 12));
            }
        }

        [Test]
        public void TheInstrumentsAreLevelsFromTheTriangleToThePiano()
        {
            LevelPack pack = StarterPack.ReadInstruments();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.InstrumentIds));
            ThemeDefinition instruments = Themes().Find("instruments");
            Assert.That(instruments.Name, Is.EqualTo("Instruments"));
            Assert.That(instruments.LevelIds, Is.EqualTo(StarterPack.InstrumentIds), "the theme is the 200, the triangle first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "land-vehicles").Skip(1).First(), Is.EqualTo("instruments"), "on the shelf, after Land Vehicles");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EqualTo(new[] { "Music Triangle", "Oud",
                "Alphorn and Wooden Stand", "Double-Bend Bass Clarinet", "Two-Antenna Theremin",
                "Rebab with Hide Soundboard", "Seated Wooden Cajón", "Jaw Harp and Vibrating Reed",
                "Serpent with Large Finger Holes", "Bansuri Wraps and Finger Holes", "Ghatam Rim and Playing Hands",
                "Japanese Shō and Bamboo Pipes", "Ciaramella and Flared Bell", "Bass Clarinet and Upturned Bell",
                "Cabasa and Parallel Chain Rings", "Drum Brush and Flat Wire Fan", "Dulcian and Curved Bocal",
                "Single-String Dan Bau", "Kamancheh Spike and Bow", "Güiro Tapered Grooves",
                "Xaphoon Bamboo Mouthpiece", "Nay Beveled Rim Notch", "Chang Harp String Posts", "Djembe Rope Lacing",
                "Campanelli Metal Bars", "Trombone at Full Slide", "Squeezing the Concertina", "Giant Treble Clef",
                "Harp with Angel Wings", "Alpine Horn on the Meadow", "Ocarina Shaped Like a Bird",
                "Nose Flute Islander", "Robot Drummer Solo", "Maracas", "Harmonica", "Kalimba", "Ocarina", "Baglama",
                "Ney Flute", "Qanun", "Kemence", "Steelpan", "Hurdy-Gurdy", "Glass Harmonica", "Double-Reed Duduk",
                "Bandoneon", "Balafon", "Hang Drum", "Bodhrán", "Erhu", "Nyckelharpa", "Vibraphone",
                "Dizi Flute Membrane Window", "Seated Pedal Harmonium", "Single-Resonator Berimbau",
                "Polished Sousaphone", "Two-Tongued Teponaztli", "Copper Orchestral Timpani",
                "Two Rows of an Andean Siku", "Theorbo's Extended Bass Strings", "Santur and Two Mallets",
                "Floor-Resting Didgeridoo", "Gourd Kora with Split String Fans", "Taiko with Two Large Sticks",
                "Jouhikko with a Bowed Frame", "Cuíca Friction Drum", "Tibetan Singing Bowl and Wooden Striker",
                "Angklung with Bamboo Tubes", "Korean Moktak and Its Resonant Slot", "Shekere with a Beaded Net",
                "Koto Strings and Bridges", "Paired Musical Spoons on a Strap", "Bowed Saw and Curved Steel Blade",
                "Indian Ghatam Clay Percussion Pot", "Estonian Kannel and Fanned Strings",
                "Bendir Rim and Two Buzzing Strings", "Bombo Legüero with V Lacing",
                "Didgeridoo with a Flared Wooden Bell", "Alphorn with Upturned Bell", "Kendang with Two Unequal Heads",
                "Peruvian Cajón Panel and Rear Sound Hole", "Shankobyz Oval Frame and Reed",
                "Bordonua with Five String Pairs", "Slit Wood Block and Round Mallet", "Haegeum, Two Strings and Bow",
                "Pipa Pear Body, Frets and Pegs", "Tambourine Frame with Brass Jingles", "Viola da Gamba Peg Holes",
                "Javanese bonang in two rows", "Agogo long and short bells", "Gadulka pear body and pegs",
                "Trapezoid Psaltery Strings", "Udu drum and side opening", "Horn Mute Felt Pads",
                "Didgeridoo Bent Open End", "Felt Cymbal Tongs", "Accordion Bellows Folds", "Mouse Living in a Tuba",
                "Cat Walking on Piano Keys", "Triangle-Body Balalaika", "Heavy Metal Skull Bass",
                "Acoustic Guitar by the Fire", "Black Cat Tuning a Fiddle", "Treble Clef Flower Garden",
                "Giant Floor Piano Dance", "Triangle Ting", "Tambourine", "French Horn", "Sheng Mouth Organ",
                "Horsehead Morin Khuur", "Water Drum and Gourd", "Rock Drum Kit", "Neon Keytar Solo",
                "Old Church Bell Tower", "Conch Shell Horn Call", "French Horn Curl", "Didgeridoo by Red Rocks",
                "Electric Guitar Lightning", "Bass Drum with a Face", "Jaw Harp Cowboy", "Hurdy-Gurdy with a Crank",
                "Drum", "Cymbals", "Bluegrass Banjo", "One-Man Band", "Castanets and a Red Fan", "Rainbow Glockenspiel",
                "Cactus Shaking Maracas", "Cello and a Single Rose", "Cymbal Crash Monkey", "Tambourine with Ribbons",
                "Hanging Wind Chimes", "Bell Ringer on a Rope", "Trumpet", "Clarinet", "Sitar",
                "Grand Piano from Above", "Golden Lyre with Laurel", "Violin in a Velvet Case",
                "Steel Tongue Drum Lotus", "Piano Keys Zebra", "Grandma at the Organ", "Rain Stick and Parrot",
                "Conductor with a Baton", "Harmonica in the Hands", "Xylophone", "Tuba", "Flying V Electric Guitar",
                "School Recorder and Music", "Hedgehog Playing the Violin", "Ukulele on the Sand",
                "Sitar with Peacock Head", "Viola Duck Quartet", "Lute Under a Balcony", "Guitar", "Ukulele",
                "Cobra and the Charmer Flute", "Glowing Diner Jukebox", "Cowbell in a Green Meadow",
                "Accordion Playing Walrus", "Bagpipes on a Green Hill", "Frog Chorus at the Pond",
                "Tin Can Marching Drum", "Oboe", "DJ Turntable Spin", "Faun with Pan Pipes",
                "Shamisen and Cherry Petals", "Elephant Blowing a Bugle", "Toy Xylophone Caterpillar",
                "Trumpet Blowing Bubbles", "Kalimba on a Coconut", "Chinese Lion Dance Drum", "Violin", "Cello",
                "Vintage Stage Microphone", "Silent Film Theater Organist", "Saxophone in Blue Smoke",
                "Synth with Patch Cables", "Theremin Ghost Duet", "Double Bass", "Bongo Drums",
                "Mariachi Trumpet Salute", "Bongo-Playing Octopus", "Penny Whistle Leprechaun", "Vuvuzela Football Fan",
                "Water Glasses Melody", "Saxophone", "Monkey with a Street Organ", "Sleigh Bells on Leather",
                "Highland Piper at Dusk", "Snare Drum and Sticks", "Turntable Pizza Record", "Old Gramophone and a Hen",
                "Bagpipes", "Great Bronze Gong", "Music Box Ballerina", "Harp", "Pipe Organ", "Accordion", "Piano" }));
            LevelRepository repo = Repo();
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("instruments", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // On stage: 48 x 48, a lavender wall over a wooden stage, every cell filled, the wall the first colour.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette[0], Is.EqualTo("#efe6ff"), "the wall");
                Assert.That(level.Picture.Palette, Does.Contain("#c8935a"), "the stage");
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 13));
            }
        }

        /// <summary>
        /// Sports and Robots whose pale wall was taken for another light colour in the picture: their wall is
        /// bluer (docs/LEVEL_PACK.md §1.3).
        /// </summary>
        static readonly HashSet<string> BluerWalls = new HashSet<string>
        {
            "sport-dumbbell", "sport-soccer-ball", "sport-basketball", "sport-rugby-ball", "sport-shuttlecock",
            "sport-baseball", "sport-tennis", "sport-ping-pong", "sport-cricket-bat", "sport-golf",
            "sport-surfboard", "sport-bowling", "sport-archery-target", "sport-boxing-glove", "sport-hockey",
            "sport-roller-skate", "robot-drone-bot", "robot-butler", "robot-delivery-bot", "robot-helper-bot",
            "robot-chef-bot", "robot-band"
        };

        [Test]
        public void TheSportsAreLevelsFromTheDumbbellToTheSkiSlope()
        {
            LevelPack pack = StarterPack.ReadSports();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.SportIds));
            ThemeDefinition sports = Themes().Find("sports");
            Assert.That(sports.Name, Is.EqualTo("Sports"));
            Assert.That(sports.LevelIds, Is.EqualTo(StarterPack.SportIds), "the theme is the 200, the dumbbell first, none easier than the one before");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "instruments").Skip(1).First(), Is.EqualTo("sports"), "on the shelf, after Instruments");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EqualTo(new[] { "Dumbbell", "Curling House",
                "Rugby Goal Posts", "Jumping Hurdles", "Balance Board Course", "Cross-Country Ski Turn",
                "Speed-Skating Crossover on Ice", "Wall-to-Wall Parkour", "Red and Green Canoe Slalom Gates",
                "Sailing Race with Two Buoys", "Squash Front-Wall Target Stripes", "Banked Ice Luge Bend",
                "Wheelchair Basketball Tire Tracks", "Rhythmic Gymnastics Ribbon Spiral", "Wheelchair Rugby Hub Guards",
                "Downhill Bike Wooden Berm", "Bandy Ball and Crossed Sticks", "Jai Alai Cesta and Wall Rebound",
                "Cross-Country Relay Exchange Gate", "Teqball and the Curved Table",
                "Curling Delivery and Sliding Foot", "Rowing Shell and Opposed Oars", "Sailing Slalom and Buoy Wake",
                "Figure Skates with Toothed Blade Guards", "Mountain Run Checkpoint", "Canoe slalom gates and turn",
                "Long Jump Tape Measure", "Roller hockey crossed sticks", "Fencing Footwork Distance",
                "Cricket Airborne Bail", "Diving Board Alignment", "Ski Tracks Double Arc", "Barbell Two Collars",
                "Rowing Oar Two Wakes", "Short-Track Curb Blocks", "Ski Jumper in the Air", "Runner Breaking the Tape",
                "Golf Ball at the Hole", "Relay Baton Handoff", "Hurdles Cleared in a Leap", "Shuttlecock over the Net",
                "Archer Aiming at Dawn", "Water Ski Pyramid", "Soccer Ball", "Archery Target Lane", "Fencing Piste",
                "Rowing Race Lane", "Cricket Wickets", "Baseball Diamond", "Badminton Doubles Court",
                "Rhythmic Gymnastics Disc Podium", "Disc Golf Basket", "Bocce Lanes", "Field Hockey Shooting Circle",
                "Competition Trampoline", "Handball Goal Area", "Weightlifting Platform Plates",
                "Air Hockey Perforated Surface", "Six-Pocket Billiards Table", "Futsal Goal with Three Target Zones",
                "Floorball Goal and Perforated Ball", "Two-Lane Speed Climbing Wall",
                "Paddleboard with Grip Foot Zones", "Dartboard Triple-Ring Sectors", "Unicycle Cone Slalom",
                "Double Dutch Crossing Ropes", "Pickleball Paddle and Ball Serve Grid", "Discus Ring and Throw Sector",
                "High-Jump Bar and Landing Mat", "Pole Vault with Bent Pole", "Goalball Court and Tactile Lines",
                "Netball Hoop and Court Arc", "Roller Derby Oval and Numbered Helmets", "Futnet with Two Ball Arcs",
                "Orienteering Control and Three Routes", "Bocce Pallino and Three Balls",
                "High Jump Mat and Curved Approach", "Track Cycling on the Inside Line",
                "Small-Sided Football Corner Pass", "Sepak Takraw Rattan Ball and Net",
                "Five Wooden Skittles and Heavy Ball", "Disc Golf Basket with a Yellow Disc",
                "Badminton Racket and Flared Shuttle", "Synchronized Swimming Feet", "Table Tennis Bounce",
                "Table curling empty center", "Tennis String Gauge", "Rhythmic Hoop and Hand",
                "Badminton Net Tension Cord", "Velodrome Banked Line", "Sand Volleyball Block",
                "Surfer Inside the Barrel", "Sumo Wrestlers Face Off", "Show Jumping over a Wall", "Cheer Pom-Pom Jump",
                "Scuba Hockey Underwater", "Sack Race Kangaroo", "Roller Skate Sunset", "Diver off the High Board",
                "Otter Skipping Stones", "Mountain Biker Mid-Air", "Basketball", "Rugby Ball", "Climbing Wall",
                "Figure Skating Ice Patterns", "Artistic Swimming Circle", "Gymnastics Rings on Two Straps",
                "Korfball Basket and Raised Arm", "Speed Skating Lane Crossover", "Table Tennis Diagonal Short Serve",
                "Climbing Foot Pocket", "Arrow Splitting an Apple", "Strongman Overhead Press",
                "Goalkeeper Diving Save", "Water Polo Shot", "Ball Rolling for a Strike", "Ski Lift with Two Bears",
                "Arm Wrestling Crab and Bear", "Medal Cookie with a Bite", "Cricket Bat and Stumps", "Shuttlecock",
                "Butterfly Stroke Splash", "Stadium Under Floodlights", "Wheelchair Racer Sprint",
                "Tennis Racket and a Ball", "Whale Water Polo Keeper", "Football Boots Hung Up",
                "Flying Disc Dog Catch", "Trail Runner and a Fox", "Baseball", "Karate Flying Kick",
                "Kayak in White Water", "Glove Catching a Baseball", "Snowboard over the Peaks",
                "Fencing Duel Silhouettes", "Giant Pumpkin Regatta", "Chess Boxing Gloves", "Baton Twirler in a Parade",
                "Lawn Bowls near the Jack", "Baseball Cap and Mitt", "Tennis", "Three-Step Winners Podium",
                "American Football Helmet", "Ping-Pong Panda", "Ball Spinning on a Finger", "Judo Belts on Hooks",
                "Netball Hoop Giraffe", "Table Tennis Cat Ready", "Ping-Pong", "Foosball Red and Blue",
                "Giant Foam Finger Fan", "Beach Kite Surfer", "Curling Stone and Brooms",
                "Rugby Ball through the Posts", "Climber on a Color Wall", "Beach Volleyball Dive",
                "Paddle Board Race Dogs", "Table Tennis", "Cricket Bat", "Cycle Velodrome",
                "Half-Pipe Skateboard Trick", "Masked Wrestler Pose", "Hammer Thrower Spinning", "Gymnast on the Rings",
                "Ice Hockey Face-Off", "Torch Relay Runner", "Sprinting Cheetah on a Track", "Golf", "Surfboard",
                "Slam Dunk Moment", "Referee Whistle and Cards", "Penalty Kick into the Net", "Scoreboard at Home Run",
                "Podium of Hamsters", "Tennis Court", "Golden Champion Trophy", "Tug of War on the Grass",
                "Pole Vault over a Cloud", "Trophy Full of Popcorn", "Roller Derby Star Helmet", "Bowling",
                "Archery Target", "Boxing Ring Corner", "Four-Person Bobsleigh", "Jockey and Racehorse",
                "Sumo Frog Stomp", "Street Football Friends", "Soccer Goal", "Cyclists on a Mountain Pass",
                "Darts Board Bullseye", "Boxing Glove", "Goalie Mask with Fangs", "Snorkel Race in the Lagoon",
                "Basketball Hoop", "Hockey", "Roller Skate", "Soccer Field", "Beach Volleyball", "Swimming Pool",
                "Ski Slope" }));
            LevelRepository repo = Repo();
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("sports", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // 48 x 48, every cell filled. The equipment is in
                // the gym (a pale wall over a wooden court, the wall the first colour); each scene paints its own
                // place: a court, a pitch, a beach, a pool, a slope, a wave.
                AssertFull48x48(level);
                if (!StarterPack.SportSceneIds.Contains(e.LevelId))
                {
                    Assert.That(level.Picture.Palette[0], Is.EqualTo(BluerWalls.Contains(e.LevelId) ? "#bfe0ea" : "#e6eef6"), e.LevelId + ": the wall");
                    Assert.That(level.Picture.Palette, Does.Contain("#d7a46b"), "the court");
                }
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 10));
            }
        }

        [Test]
        public void TheNewYearIsLevelsFromTheBaubleToTheFireworks()
        {
            LevelPack pack = StarterPack.ReadNewYear();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.NewYearIds));
            ThemeDefinition newYear = Themes().Find("new-year");
            Assert.That(newYear.Name, Is.EqualTo("New Year"));
            Assert.That(newYear.LevelIds, Is.EqualTo(StarterPack.NewYearIds), "the theme is the 200, the bauble first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "sports").Skip(1).First(), Is.EqualTo("new-year"), "on the shelf, after Sports");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EqualTo(new[] { "Bauble", "New Year Concert Balconies",
                "Japanese Kadomatsu Decoration", "New Year Pomegranate-Breaking Tradition",
                "Midnight Harbor Light Boats", "First Ski Tracks of the Year", "Two Date Stamps at Midnight",
                "Snow Signs and Their Long Shadows", "Suspension Bridge with Two-Color Lights",
                "Rooftop Paper Numeral Shadows", "Painted Cardboard Stars on a Garland",
                "Full and Empty Winter Feeder Rings", "Neighbor Greeting Scroll with Three Rings",
                "Tinsel and Empty Photo Clips", "Roof Bell and Year Block", "Old Page and Blank Note",
                "Snow-Slipped New Year House", "Shared Wish Box Two Openings", "New Year Branch Light Clips",
                "Champagne Cork Pop", "First Sunrise by the Sea", "Snow Leopard Cub and Gift",
                "Two Snow Hares and a Moon", "Alpaca with a Festive Scarf", "Snow Shoveling Squirrel",
                "Fox Curled in the Snow", "Sledding Hippo", "Chimney Stork with a Parcel", "Candy Cane",
                "Calendar Page", "Paper Snowflake Chain", "New Year Market Stall", "Snowy Window Lights",
                "Cookie Cutter Collection", "Year-End Calendar Turn", "Ice-Rink Clock", "Rooftop String Lights",
                "Twelve Grapes Plate", "Pop-Up New Year Card", "Illuminated Street Year Numerals",
                "Light Parade on Ice", "Silent Winter Lantern Procession", "Vasilopita Slice with a Golden Coin",
                "Mochitsuki Rice Mortar", "Year-End Memory Slip Jar", "New Year Door-Knocking Puppets",
                "Post-Celebration Stage Decoration Shelf", "Japanese New Year Tako Kite", "Korean New Year Yut Board",
                "Lunar New Year Envelopes and Knot", "Nowruz Wheat and Painted Eggs", "Rotating Horse Shadow Lantern",
                "Desktop Month and Year Rings", "Letters Sealed for Next Year", "Kagami Mochi with a Citrus Fruit",
                "Georgian Chichilaki Wood Shavings", "Catalan L’Home dels Nassos Parade Puppet",
                "First Walk Trail Sign and Fabric Ribbon", "Midnight Celebration Paper Sorting Cart",
                "Rosh Hashanah Apple Slices and Honey", "Songkran Silver Bowl with Floating Petals",
                "New Year Time Capsule and Rolled Letter", "Three Lanterns over a Snowy Bridge",
                "First Breakfast and Three Tea Glasses", "Three Handmade Ornaments on a Lit Tree",
                "Midnight Drawer with Little Wishes", "City Lantern with an Asymmetric Year Halo",
                "New Year Bells and Rooftop Motion Rings", "New Year Paper Wish Boat",
                "New Year Sign with Sliding Digits", "New Year Bus Stop Mittens", "Two Gold Stars on Balcony Glass",
                "Lunar New Year Door Couplets", "Midnight and Three Paper Spirals", "New Year calendar first week",
                "Three felt stars at the door", "Two Party Cone Hats", "Winter Boots and Snow Map",
                "Three Town Square Lanterns", "Mitten, Ticket and Snowball", "Pinecone name-card holder",
                "Tree Light Cable Paper Rings", "First-Day Train Window Date", "Winter Bottle Wish Ribbon",
                "Melting Ice Sculpture", "Snow Globe Empty Pedestal", "Cookie Carton Heart Window",
                "Santa Stuck in the Chimney", "Polar Bear in a Scarf", "Toy Nutcracker Guard",
                "Snowman Band on the Square", "Midnight Mice and Cheese", "Ice Castle Ballroom",
                "Frozen Fountain Square", "Dachshund in Jingle Bells", "Bunny Writing Resolutions", "Gift", "Hot Cocoa",
                "Snowy Village", "Midnight Confetti Scene", "First Sunrise Binocular Stand",
                "First New Year Breads from the Night Bakery", "Countdown on Fogged Door Glass",
                "Snow hut with window bunting", "New Year Flip Calendar", "Fireworks over the Bridge",
                "Hot Chocolate at the Rink", "Rocket Firework Fuse", "Countdown Numbers Parade", "Wreath with a Robin",
                "Singing Carolers in Snow", "Snow Plow Clearing Main St", "Snowflake Under a Glass",
                "Nutcracker Mouse Duel", "Midnight Rooftop Party", "Bell", "Ice Skates", "New Year Postage Stamp",
                "Hogmanay First-Foot Gift", "Snow-Track Greeting Card", "Snowy Cabin with a Lit Tree",
                "Skating Penguins in Pairs", "Star on Top of the Tree", "Hedgehog in a Woolly Hat", "Gift Wrapped Car",
                "Moose Wearing Ornaments", "Advent Calendar Doors", "Toy Train around the Tree",
                "Rooster Calling the New Day", "Santa Hat", "Mistletoe", "Lighted Door Wreath",
                "Midnight Kiss by the Clock", "Gingerbread House with Snow", "Party Cat in Paper Glasses",
                "Yule Log on a Platter", "Skating Otter Figure Eight", "Ice Fishing by Lantern",
                "Mittens Drying on a Line", "Badger Ringing a Hand Bell", "Warm Socks by a Wood Stove", "Stocking",
                "Party Horn", "Lunar New Year Eight-Compartment Sweets", "Ferris Wheel on New Year Eve",
                "Snowball Fort Battle", "Train Arriving in New Snow", "Penguin Delivering Presents",
                "Tree Made of Books", "Ginger Cookie Couple", "Paper Chain and Bunting", "Elf Painting a Rocking Horse",
                "Gingerbread", "Ice Castle", "New Year Wish Wall", "Golden Dragon and Lanterns",
                "Owl Family in Santa Hats", "Lucky Pig with a Clover", "Countdown Alarm Clock", "Sugar Plum Tower Cake",
                "Snow Globe with a Whale", "Snow Chess King", "Wreath", "Silent Midnight Celebration Signs",
                "Snow Angel in Moonlight", "Sledding Down Star Hill", "Cat Under the Fairy Lights",
                "Star Lantern on a Sled", "Snowy Bus Stop Bear", "Panda and a Lucky Envelope",
                "Lanterns in a Snow Tunnel", "Snowman", "Paper Lantern", "Cozy Winter Picnic",
                "Snow Globe Skyline Shake", "Sparkler Writing Hooray", "Starry Night Ski Cabin",
                "Toboggan Team of Turtles", "Wishing Tree with Ribbons", "Woolly Scarf", "Confetti",
                "Cat Tangled in Tree Lights", "Stockings over the Fire", "Reindeer Tangled in Lights",
                "New Year Crackers", "Yeti Sharing Hot Cocoa", "Reindeer", "Glasses Raised at Midnight",
                "Orange and Clove Garland", "Cat Knocking off a Bauble", "Cinnamon Star Cookies",
                "Cream-Topped Spice Latte", "Countdown Clock", "Robin on a Snowy Postbox", "Golden Bell Duet", "Sleigh",
                "Lion Dance Parade", "Garland", "New Year Tree", "Fireworks" }));
            LevelRepository repo = Repo();
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("new-year", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // A snowy night: 48 x 48, every cell filled, the
                // night the first colour, the snow kept apart from white.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette[0], Is.EqualTo("#1d2b5a"), "the night");
                Assert.That(level.Picture.Palette, Does.Contain("#d6e2f5"), "the snow");
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 12));
            }
        }

        [Test]
        public void TheHalloweenIsLevelsFromTheCandyToTheHauntedHouse()
        {
            LevelPack pack = StarterPack.ReadHalloween();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.HalloweenIds));
            ThemeDefinition halloween = Themes().Find("halloween");
            Assert.That(halloween.Name, Is.EqualTo("Halloween"));
            Assert.That(halloween.LevelIds, Is.EqualTo(StarterPack.HalloweenIds), "the theme is the 200, the candy first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "new-year").Skip(1).First(), Is.EqualTo("halloween"), "on the shelf, after New Year");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EqualTo(new[] { "Candy", "Bat Corridor",
                "Black Cat Shadow on Stairs", "Caped Paper Puppet", "Oversized Soft Monster Costume Feet",
                "Glowing Skeleton Gloves on a Stage Line", "Orange Monster Tracks in Fog",
                "Paper Werewolf and Its Staircase Paw Prints", "Leaf-Litter Lantern and Fringed Shadow",
                "Cardboard Hands and Staircase Ribbon", "Overturned Costume Basket and Striped Socks",
                "Violet Candle Tray and Skeleton Hand", "Puppet Rods and Long-Finger Shadow",
                "Incense Smoke around a Halloween Key Ring", "Jack-o'-Lantern Shadows", "Wax moon trio around a flame",
                "Lid of Purple Streamers", "Bone Cutout Candle Shadow", "Folding Cardboard Hat",
                "Square Candy Box Inner Wings", "Crooked Manor on the Hill", "Ghost Dog with a Bone",
                "Toffee Apples on Parade", "Haunted Carnival Clown", "Skeleton Dog Walk", "Franken Fridge Magnet",
                "Poison Ivy Teapot", "Scarecrow Dancing at Dusk", "Eyeball Gumball Machine", "Ghost", "Skeleton",
                "Pumpkin Mask Workshop", "Shadowy Greenhouse", "Candy Corn Jar", "Foggy Gate Arch",
                "Ghost in the Mirror", "Orange Glass Lantern", "Costume Shop Window", "Toy Skeleton Band",
                "Witch Broom Parking Rack", "Glowing-Tooth Doorway", "Pet Costume Parade", "Rubber-Eye Candy Dispenser",
                "Monster Costume Fitting", "Glow Chalk Labyrinth", "Bat-Wing Shadow Fan",
                "Bubbles with Spider Silhouettes", "Creaking Crooked Stage Stairs", "Foam Monster Jaw Costume Mold",
                "Ghost Radio Theatre Stage", "Toy Train Leaving Ghost Station", "Dried-Leaf Ghosts in a Jar",
                "Caramel Apple Stall Reflections", "Four Frames of a Ghost Animation",
                "Accordion Paper Cat at a Window", "Candy Jar with Ribbon and Skull Label", "Carved Turnip Lantern",
                "Cardboard Witch Shoe with a Striped Sock", "Tombstone Candy Boxes with Clasps",
                "Candy Brooms Tied with a Black Ribbon", "Cardboard Door with a Hanging Monster Tongue",
                "Witch Hat with Fold-Out Candy Steps", "Three Half Masks in a Drawer",
                "Glass Jar with Three Paper Ghosts", "Spider Puppet and Giant Cardboard Shadow",
                "Cracked Wooden Mask and Orange Lining", "Perforated Cloth with Potato Prints",
                "Spooky Story Cards in Dark Envelopes", "Goblin Wall Mask with Diagonal Eyes",
                "Folded Bat Cape with Red Lining", "Spider Door Knocker and Letter Slot",
                "Chalk Footprints into Pumpkin Paint", "Patched Ghost Treat Bag", "Candy Token Bell",
                "Witch Hat with Windblown Cloth Bands", "Winged Paper Mask", "Three Patched Ghosts",
                "Orange-Stitched Purple Cape", "Candy bowl and owl handle", "Face Paint Costume Shelf",
                "Glowing Bat Garland", "Black Cat Paw Stamp", "Folded Cape in the Rain", "Door Handle Fabric Spider",
                "Pumpkin Mask Cheek Ribbons", "Night Walk Bag Web Reflector", "Raven Ornament Brush Strokes",
                "Cloth Moth White Eyespots", "Werewolf Howling at Midnight", "Ghost with a Red Balloon",
                "Pumpkin Coach and Bat Team", "Cracked Porcelain Doll", "Bat Family Hanging Around",
                "Vampire Brushing Fangs", "Owl Bat and Moon Trio", "Cobweb Chandelier", "Moth Lamp and Creepy Eyes",
                "Black Lace Fan and Mask", "Bat", "Candy Corn", "Paper Hands Behind the Curtain",
                "Folded Paper Eye Lampshade", "Scarecrow Invitation with a Fold-Out Corn Leaf",
                "Five Translucent Jelly Ghosts", "Four Pumpkin Eyes in a Front Window",
                "Bat Costume and Broken Umbrella", "Mini Gravestone Sign", "Witch Crossing the Full Moon",
                "Friendly Giant Spider", "Ghost Galleon in the Sky", "Invisible Man in a Hat", "Haunted Dollhouse",
                "Skeleton Key Hotel Desk", "Cat Shadow on the Wall", "Witch Hat Cat Tower", "Spooky Sock Puppets",
                "Witch Hat", "Tombstone", "Witch’s Bookshelf", "Translucent Orange Cat Buttons",
                "Cat Shadow and a Two-Tone Paper Moon", "Count in a High Collar", "Skull Holding a Rose",
                "Haunted Tree with a Face", "Shelf of Spooky Potions", "Black Cat on a Broomstick",
                "Mummy Unrolling Toilet Paper", "Candy Corn Trio on a Fence", "Scary Popcorn Movie Night",
                "Spooky Hot Air Balloon", "Bubbling Green Ooze Bath", "Jack-o'-Lantern", "Mummy",
                "Spider-Pattern Window Curtain", "Colorful Potion Labels", "Jack-o-Lantern in a Top Hat",
                "Kitten on a Grinning Pumpkin", "Three Kids in Costume", "Ghost in the Laundry",
                "Ghoul with a Bowl of Candy", "Haunted Merry Mirror", "Cauldron Cake with Worms",
                "Jester Skull Playing Card", "Spider Web", "Magic Potion", "Glowing Door Knocker", "Mad Scientist Brew",
                "Poisoned Green Apple", "Pirate Ghost and a Parrot", "Trick or Treat Door", "Lantern Jar of Fireflies",
                "Monster Under the Bed", "Possum Playing Dead", "Pumpkin Spider Hybrid", "Candle", "Pumpkin Patch",
                "Cemetery Gate at Moonrise", "Frog Soaking in a Cauldron", "Caterpillar of Candy Skulls",
                "Werewolf Getting a Haircut", "Cupcake with Eyeballs", "Foggy Graveyard Lamplight",
                "Broken Window Ghost Hand", "Bat Wing Umbrella", "Vampire Cape", "Raven", "Floating Eyeball Creature",
                "Plague Doctor Beak Mask", "Vampire Rising from a Coffin", "Witch Boots, Striped Socks",
                "Pumpkin Stack Totem", "Ghost Blowing Out Candles", "Wizard Frog and a Spell Book", "Cauldron",
                "Pumpkin Wall Clock", "Zombie Hand from the Grave", "Grim Reaper at the Gate", "Crow on a Crooked Sign",
                "Devil Chili Pepper", "Sleepy Vampire in a Hammock", "Scarecrow", "Monster Mask",
                "Dancing Skeleton Party", "Sweet Haul of Trick-or-Treat", "Spider Knitting a Web Scarf",
                "Zombie Chef Special", "Grumpy Gargoyle on a Ledge", "Black Cat", "Owl and the Spell Candle",
                "Bone Key and a Creaky Lock", "Snake Charmed Skull", "Creature Feature Ice Cream", "Spell Book",
                "Crystal Ball Vision", "Raven Delivering a Letter", "Broomstick", "Mummy Cat Unwrapping", "Treat Bag",
                "Owl", "Haunted House" }));
            LevelRepository repo = Repo();
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("halloween", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // A purple night over a dark hill: 48 x 48, every
                // cell filled, the night the first colour.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette[0], Is.EqualTo("#3b2a5c"), "the night");
                Assert.That(level.Picture.Palette, Does.Contain("#1f3a33"), "the hill");
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 11));
            }
        }

        [Test]
        public void TheZooIsLevelsFromTheFlamingoToTheTiger()
        {
            LevelPack pack = StarterPack.ReadZoo();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.ZooIds));
            ThemeDefinition zoo = Themes().Find("zoo");
            Assert.That(zoo.Name, Is.EqualTo("Zoo"));
            Assert.That(zoo.LevelIds, Is.EqualTo(StarterPack.ZooIds), "the theme is the 200, the flamingo first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "halloween").Skip(1).First(), Is.EqualTo("zoo"), "on the shelf, after Halloween");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EqualTo(new[] { "Flamingo", "Cheetah", "Red-Crowned Crane",
                "African Wild Ass", "Long-Legged Patagonian Mara", "African Spoonbill Flat Bill", "Red-Legged Seriema",
                "High-Shouldered Nile Lechwe", "Southern Tamandua with a Dark Vest",
                "Black Cockatoo with Red Tail Bars", "Andean Condor with White Neck Ruff",
                "Sitatunga with Splayed Hooves", "Black-Necked Swan and Three Cygnets",
                "New Zealand Wrybill with an Asymmetric Bill", "Hoatzin with Blue Face and Spiky Crest",
                "Arctic Fox Burrow and Cool Stone Pocket", "Nocturnal House with Nest Boxes", "Deer Feeding Passage",
                "Penguin Ramp with Windbreak", "Rescue Pond with Hanging Baskets", "Visitor Ramp and Burrow Entrance",
                "Chimp Habitat Log Swing", "Two-Shelf Zoo Feed Cart", "Red Light Night Watch",
                "Elephant Shade Hay Basket", "Red Panda Offset Platforms", "Penguin Shore Stone Nests",
                "Nocturnal Aviary Curtain", "Rabbit Tunnel Entrances", "Monkey Habitat Woven Bridge",
                "Anteater and the Ant Line", "Penguin Waddle Line", "Seal Feeding Time", "Komodo Dragon Sunning",
                "Puffin Parade with Fish", "Sea Lion Balancing a Ring", "Quokka with a Pink Hibiscus",
                "Cassowary with a Blue Neck", "Panda", "Tapir", "Bongo Antelope", "Silverback Gorilla",
                "White Rhinoceros", "Musk Ox", "Saiga Antelope", "Dhole", "Arctic Wolf", "Fossa", "Gerenuk",
                "Pygmy Hippopotamus", "Short-Antlered Pudu", "Greater Kudu Horns", "Red-Nosed Mandrill",
                "Rhinoceros Hornbill", "Black-and-White Colobus", "Sable Antelope", "Golden Takin",
                "White-Handed Gibbon", "Babirusa Upcurved Tusks", "Inflated Siamang Throat Sac",
                "Crowned Pigeon Fan Crest", "Red River Hog Facial Stripes", "Spiral-Horned Addax",
                "Prehensile-Tailed Binturong", "Pesquet Parrot Bare Face", "Hirola with a White Eye Rim",
                "Desert Monitor Tail Bands", "Female Eclectus Red and Purple Plumage", "Tayra with a Pale Head",
                "Proboscis Monkey's Long Nose", "Golden Lion Tamarin on a Branch", "Klipspringer on a Rocky Perch",
                "Malayan Sun Bear with a Pale Chest Mark", "Caracal with Long Ear Tufts",
                "Northern Bald Ibis with Curved Bill", "American Bison with High Shoulders",
                "Gemsbok with Straight Horns and Face Mask", "Pygmy Goat Platform with Two Ramps",
                "Jaguar under a Horizontal Viewing Window", "Rhino Mud Wall and Rubbing Log",
                "Sloth Rope and Side Shelter", "Otter Pool and Half-Submerged Tunnel",
                "Primate Enclosure and Rotating Feed Drums", "Crane Nesting Platform by Shallow Water",
                "Nocturnal Exhibit with Amber Entrance", "Zebra Paddock with a Wide Sliding Gate",
                "Keeper Passage with Double Gates", "Otter Dive above a Glass Walkway", "Large Animal Shower Bay",
                "Animal Care Examination Area", "Arboretum and Animal Loop Sign", "Antelope overlook wire ramp",
                "Tortoise on a Warm Stone", "Bird Rehab Net Passage", "Rodent Habitat Drains",
                "Aviary Waterer and Trees", "Butterfly House Feeders", "Feather Shaft Table",
                "Deer Habitat Log Crossing", "Low Aquarium Window", "Rear-Fill Hay Slot", "Duck Pond Island Corner",
                "Armadillo Rolled Up", "Polar Bear Plunge", "Gorilla with a Flower", "Camel Rides Today",
                "Panda Cub Slide", "Kiwi Bird Night House", "Skunk Warning Stripes", "Otter Slide Splash",
                "Mole Rat Tunnel Window", "Elephant", "Gazelle", "Porcupine Quills Up", "Chameleon on a Branch",
                "Crocodile and Plover", "Elephant Shower Time", "Giraffe Licking an Ice Cream",
                "Zebra Crossing at the Zoo", "Beaver Dam Exhibit", "Parrot Ordering a Coffee", "Gecko on the Glass",
                "Hippo", "Warthog", "Ring-Tailed Lemur Sunbath", "Giant Tortoise and Child", "Joey in the Pouch",
                "Frog House Window", "Rhino with an Oxpecker", "Tapir and Her Striped Calf", "Warthog Mud Mask",
                "Binoculars on the Aviary", "Alpaca Haircut Day", "Gorilla Baby on Dad", "Lion", "Ostrich",
                "Meerkat Lookouts", "Hippo Yawn", "Snack Kiosk at the Zoo", "Tiger Cub with a Ball",
                "Snoozing Crocodile Smile", "Hedgehog Nursery Blanket", "Gibbon Hanging by One Arm",
                "Chinchilla Dust Bath", "Monkey", "Okapi", "Peacock Display Yard", "Toucan at Feeding Time",
                "Parrot Show on a Trike", "Tiger in the Tall Grass", "Zebra and Ostrich Friends",
                "Ostrich Egg Omelet Sign", "Kangaroo Boxing Clinic", "Meerkat Selfie Time", "Okapi in the Rainforest",
                "Orangutan Under a Big Leaf", "Giraffe", "Komodo Dragon", "Zoo Keeper and the Hose",
                "Bat Cave at the Zoo", "Flamingo Pair in Love", "Walrus Blowing Kisses", "Peacock Ice Cream Queue",
                "Bald Eagle on a Keeper Glove", "Yak with a Flower Crown", "Hyena", "Lynx", "Sloth on a Slow Afternoon",
                "Red Panda in the Bamboo", "Lion Cub Yawn", "Capybara Hot Bath", "Flamingo Ballet Lesson",
                "Vet Weighing a Tortoise", "Caiman and Rubber Duck", "Mandrill Face Paint", "Zebra", "Koala Nap",
                "Raccoon Food Thief", "Lemur Conga Line", "Arctic Fox Window Peek", "Zoo Map and a Lost Mitten",
                "Pangolin", "Giraffes at the Tall Feeder", "Moose by the Zoo Lake", "Lion Behind a Keeper Sign",
                "Bison in the Snow Yard", "Python Around the Keeper", "Koala", "Zoo Entrance Gate",
                "Otters Holding Hands", "Monkeys Swinging on Vines", "Toy Train Tour of the Zoo",
                "Seahorse Aquarium Wing", "Snow Leopard", "Snake Charm Terrarium", "Kangaroo", "Baby Bats in Blankets",
                "Capybara", "Crocodile", "Tiger" }));
            // None of them is an Animals or Sea Life level.
            var others = Themes().Find("animals").LevelIds.Concat(Themes().Find("sea-life").LevelIds).Select(id => Repo().Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            LevelRepository repo = Repo();
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("zoo", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // At the zoo: 48 x 48, sky over grass (the
                // hippo's pool covers it all), every cell filled, the sky the first colour.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette[0], Is.EqualTo("#bfe3f5"), "the sky");
                Assert.That(level.Picture.Palette.Contains("#6cbf4a") || level.Picture.Palette.Contains("#3f8fd1"), Is.True, e.LevelId + ": grass or water");
                Assert.That(level.Picture.Palette.Length, Is.InRange(4, 11));
            }
        }

        [Test]
        public void TheSkyIsLevelsFromTheCloudToTheAurora()
        {
            LevelPack pack = StarterPack.ReadSky();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.SkyIds));
            ThemeDefinition sky = Themes().Find("sky");
            Assert.That(sky.Name, Is.EqualTo("Sky"));
            Assert.That(sky.LevelIds, Is.EqualTo(StarterPack.SkyIds), "the theme is the 200, the cloud first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "zoo").Skip(1).First(), Is.EqualTo("sky"), "on the shelf, after Zoo");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EqualTo(new[] { "Cloud", "Thundercloud", "Nacreous Clouds",
                "Twilight Rays", "Noctilucent Clouds", "Blue Hour Horizon", "Undulating Cloud Deck",
                "Green Flash on the Horizon", "Earth's Shadow at Dawn", "Milky Way Great Rift", "Night Airglow Bands",
                "Mercury Alone in Twilight", "Circumzenithal Arc Overhead", "Golden Sun Pillar",
                "Atmospheric Diamond Dust", "Five Stars of the Northern Cross",
                "Triangle of a Mountain Shadow at Twilight", "Diffraction Corona in Thin Cloud",
                "Red Sprites above a Distant Storm", "Five Twinkling Horizon Stars",
                "Aircraft Shadow over a Cloud Field", "Three Lakeside Tree Shadows",
                "City Light Pillars in Ice Crystals", "Horizontal Arc of a Parhelic Circle",
                "Daytime Moon through a Cloud Gap", "Two Bright Gaps in a Dust Band", "Alpenglow on a Single Summit",
                "Crossed Contrails at Two Heights", "Water Light under a Low Cloud", "Matte Blue Inland Horizon",
                "Boötes and Arcturus", "Morning Light Pillar and Two Bands", "Red Sun Under a Low Cloud Bank",
                "Sunset Disk with a Detached Mirage", "Total Eclipse with a Pink Prominence",
                "Stars Through a Cloud Dome", "Anticrepuscular Rays Above the Eastern Horizon",
                "Moon and Saturn Meeting", "Crescent Above Tidal Fog", "Eclipse Through Leaves",
                "Palm Frond and Low Moon", "Orion's Red and Blue Stars", "Cherry-Colored Twilight",
                "Mars Venus and a young Moon", "Green Flash on a Cloud Edge", "Daylight First-Quarter Moon",
                "Winter Violet Twilight", "Earth Shadow, Belt of Venus", "Airport Cloud-Base Glow",
                "Hill Shadow in Morning Fog", "Stork Nest at Sunrise", "Cat on the Roof at Dusk",
                "Bat Swarm at Twilight", "Flock of Starlings at Sunset", "Planets Lined Up at Dawn", "Peregrine Dive",
                "Campfire Sparks to the Stars", "Glider Shadow on the Dunes", "Mars Rising over the Desert", "Raindrop",
                "Sunbeams", "Sun Dogs", "Winged Seed Shower", "Lunar Halo", "Crescent Venus Near the Moon",
                "Orion's Three Belt Stars", "Zodiacal Light", "Gegenschein Night Glow",
                "Overlapping Eclipse Shadow Bands", "Refracted and Flattened Moon Disc",
                "Three Planets at Equal Altitude", "Circumhorizontal Arc Near the Horizon", "Moonbow Over Night Rain",
                "Naked-Eye Pleiades", "Upper Tangent Arc from Ice Crystals", "Color Dispersion at the Solar Rim",
                "Regulus at the Dark Lunar Limb", "Ursa Minor around Polaris", "Mars and Blue Spica",
                "Omega-Shaped Sunset Mirage", "Earthshine Beside the Crescent", "Penumbral Lunar Eclipse",
                "Orange City Light Dome", "Migrating Birds across the Moon", "Corona Borealis Star Arc",
                "Summer Triangle and Milky Way", "Two Parallel Satellite Trails", "Red-Lit Altocumulus",
                "Venus reflected in a puddle", "Lunar corona half-ring", "Zodiacal Light Cone",
                "Three Satellite Tracks", "Flying Geese in a Wedge", "Skyscrapers Above the Fog", "Skywriting a Smile",
                "Whale Cloud at Golden Hour", "Rainbow Slide for Elves", "Windmill Turning at Dusk",
                "Aurora Fox Running", "Cloud Shepherd with a Crook", "Snowflake", "Rain Shower",
                "Red Horizon at Moonrise", "Big Dipper Pond Reflection", "The Summer Triangle above the Horizon",
                "Cassiopeia W Pattern", "Mars and Aldebaran", "Wide Lunar Halo", "Dandelion Seeds in a Breeze",
                "Cloud Castle in the Sky", "Gliders Circling a Thermal", "Fireflies Under the Big Sky",
                "Balloon Dog Floating Away", "Sun and Moon Playing Chess", "Cable Car into the Clouds",
                "Fishing from a Crescent", "Bees Spelling Hi", "Albatross over a Stormy Sea", "Snow Geese over the Ice",
                "Crescent Moon", "Mackerel Sky", "Brocken Spectre and Glory", "Circumpolar Star Trails",
                "Split Meteor Train", "Angel Resting on a Cloud", "Parrots at a Jungle Dawn",
                "Sea of Clouds and a Temple", "Cloud Sofa and a Good Book", "Floating Island Waterfall",
                "Zodiac Twins in Stars", "Giant Eagle and an Elephant", "Lightning", "Contrail",
                "Lightning Hits a Lone Tree", "Crescent Moon Hammock", "Star-Filled Night Camper",
                "Comet over a Snowy Village", "Sun Yawning over the Hills", "Hot Air Balloon Pineapple",
                "Long Ladder Up to the Moon", "Dove with an Olive Twig", "Hummingbird and a Sunbeam",
                "Paper Lanterns Drifting Up", "Kite", "Half Moon", "Aurora over a Glass Igloo",
                "Skydiving Team Star Shape", "Superhero Flying Above Town", "Seagull on a Mooring Post",
                "Sunspots and a Solar Flare", "Parachuting Penguins", "Sky Whale with a Town on Top",
                "Pig with Paper Wings", "Wind Horse Prayer Kite", "Birds", "Moonrise", "Pink Flamingo Flyover",
                "Umbrella Floating Away", "Snail Cloud Carrying a House", "Stargazing Foxes on a Hill",
                "Meteor Umbrella Stand", "Storks Dropping off Babies", "Night Sky", "Star Trail Arc",
                "Owl Flying Across the Moon", "Cloud Shaped Like a Sheep", "Zeppelin Among Sunset Clouds",
                "Hawk Circling a Cornfield", "Thunder God Drum Cloud", "Cherub Aiming at a Cloud",
                "Pigeon Post over Chimneys", "Umbrella", "Sky Lantern", "Snowy Owl in the Polar Night",
                "Two Kites with Ribbon Tails", "Raindrops on a Windowpane", "Weather Satellite Passing",
                "Cloud Factory Chimneys", "Tree House among the Clouds", "Sun Halo", "Lenticular Cloud",
                "Paper Lanterns over a River", "Swallows Under the Eaves", "Sleepy Cloud in a Nightcap",
                "Kite Fight over the Roofs", "Peach Lifted by Balloons", "Contrails Making a Grid", "Storm Front",
                "Tornado", "Striped Hot Air Balloon", "Eagle Above the Canyon", "Winged Horse in the Clouds",
                "Lighthouse Beam through Rain", "Crane Lifting the Crescent", "Sunset Seen from an Igloo",
                "Night Train Crossing the Sky", "Weather Vane", "Double Rainbow", "Constellation", "Aurora" }));
            // None of them is a Space, Planets, Aircraft or Nature level.
            var others = new[] { "space", "planets", "aircraft", "nature" }.SelectMany(t => Themes().Find(t).LevelIds).Select(id => Repo().Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            // A day sky over grass, a stormy one over wet ground or a night one over a dark hill.
            var skies = new Dictionary<string, string> { ["#8ecdf2"] = "#5aa64a", ["#5f6f86"] = "#33503a", ["#16204a"] = "#2e4a3c" };
            LevelRepository repo = Repo();
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("sky", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // 48 x 48, every cell filled, the sky the first
                // colour (the storm front's wall of cloud before it) and its own ground under it (the wet hills under
                // the half moon).
                string own = e.LevelId == "sky-storm-front" ? "#5f6f86" : level.Picture.Palette[0];
                AssertFull48x48(level);
                Assert.That(skies.Keys, Does.Contain(own), e.LevelId + ": a sky");
                Assert.That(level.Picture.Palette, Does.Contain(e.LevelId == "sky-half-moon" ? "#33503a" : skies[own]), e.LevelId + ": its ground");
                Assert.That(level.Picture.Palette.Length, Is.InRange(3, 11));
            }
        }

        [Test]
        public void TheRobotsAreLevelsFromTheRobotHeadToTheRobotFactory()
        {
            LevelPack pack = StarterPack.ReadRobots();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.RobotIds));
            ThemeDefinition robots = Themes().Find("robots");
            Assert.That(robots.Name, Is.EqualTo("Robots"));
            Assert.That(robots.LevelIds, Is.EqualTo(StarterPack.RobotIds), "the theme is the 200, the robot head first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "sky").Skip(1).First(), Is.EqualTo("robots"), "on the shelf, after Sky");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EqualTo(new[] { "Robot Head", "Riveting Robot",
                "Maintenance Arm Pair", "Robot Pincer Patching a Sail", "Wheelless Educational Spring Robot",
                "Magnetic Table-Edge Climber", "Practice Arm with Joint Tracking", "Two-Finger Block Sorting Robot",
                "Vacuum Robot Sorting Hanging Tags", "Robot Felt Arm and Coffee Cups",
                "Algae Sample Robot at a Light Panel", "Garden Robot Lighting a Tulip", "Low Robot Delivering One Ball",
                "Book Scanner and Air Page Turner", "Delta Package Sorting Arm", "Gutter Robot with Side Brush",
                "Seagrass Camera Crawler", "Rock Rover Wheel Arms", "Greenhouse monorail camera",
                "Wash Robot Blue Ring", "Pipe Robot Wheel Levels", "Seed Robot Pivot Nozzle",
                "Pirate Robot and Parrot Bot", "Robot Penguin on Skis", "Robot Watering the Tulips",
                "Laundry Folding Robot", "Robot Painting a Fence", "Quadcopter Robot Spy", "Robot Sloth on a Cable",
                "Wheel Bot", "Toy Robot", "Snake Robot", "Walking-Frame Robot", "Undersea Exploration Rover",
                "Window-Cleaning Robot", "Robot Insect Group", "Folding Exploration Robot", "Rail Camera Robot",
                "Robot Chess Table", "Rug Fringe Straightening Robot", "Seedling Placement Row Robot",
                "Follower Luggage Robot", "Quadruped Parcel Robot", "Floating Surface Sampling Robot",
                "Rotating-Shell Indoor Rover", "Gantry Fabric Inspection Robot", "Two-Sensor Line-Following Robot",
                "Guarded Inventory Drone", "Passive Gravity Walker Model", "Opening Sphere Collection Robot",
                "Air-Cushion Package Gripper", "Overhead Plant Shadow Imaging Robot", "Greenhouse Sample Basket Robot",
                "Robot Foot on a Piano Pedal", "Inverted-U Seedling Rover", "Soft Robot with Flexing Triangles",
                "Pendulum Orientation Helper Robot", "Warp-Separating Loom Robot", "Birdsong Recorder Robot",
                "Desktop Robot with a Clear Crumb Tube", "Rolling Cube Robot with Shifting Mass",
                "Soft Pipe Inspection Robot", "Soft Climbing Robot with Splayed Feet",
                "Shore Cleanup Robot and Twin Floats", "Terrace Plant Scanner and UV Sensor",
                "Six-Leg Field Robot on a Log", "Seed Sorting Robot and Air Nozzle",
                "Robot Hand with Open and Closed Grips", "Laundry Robot Folding Opposite Corners",
                "Paper Robots Sharing an Aisle", "Stage Robot and Tilting Puppet Head",
                "Field Robot with Two Weeding Cameras", "Delivery Robot Climbing a Threshold",
                "Transport Robot and Two Dock Contacts", "Maintenance Robot with Reshaping Track",
                "Paint Inspector with Magnetic Feet", "Project Robot with Tilted Face Screen",
                "Gym robot with raised mop", "Warehouse Loader in Its Bay", "Curtain Robot Twin Reels",
                "Traffic Counting Robot", "Information robot map dock", "Desk Bot with Pencil Head",
                "Rail Cleaner Robot Arm", "Park Sweeper Robot Brushes", "Fruit Crate Adjustable Grips",
                "Stock Counter Tilting Camera", "Window Cleaner Vacuum Pads", "Terrace Watering Clear Tank",
                "Library Robot Side Card Port", "Hall Robot Felt Floor Discs", "Balcony Cleaner Edge Lights",
                "Robo-Rex on the Loose", "Robot Asleep on Its Charger", "Cowboy Robot at High Noon",
                "Turtle Robot Solar Shell", "Robot Ice Cream Seller", "Octopus Robot Typing Fast",
                "Battery Buddy Recharge", "Robot Hand Crushing a Can", "Robot Posting a Letter",
                "Robot Caterpillar Crane", "Robot Ice Skater Pair", "Vacuum Robot", "Robot Cat",
                "Two-Motor String Drawing Robot", "Rubber-Wheel Tile Texture Robot", "Low Shelf Charging Dock Robot",
                "Two-Arm Curtain Helper Robot", "Soft Gripper with Three Curved Fingers", "Knight Robot in Steel Armor",
                "Elephant Water Robot", "Robot Fishing for Bolts", "Robot Mouse and Cheese Wheel",
                "Vacuum Robot with Kitten", "Robot Surfing a Data Wave", "Umbrella Drone in the Rain",
                "Robot Jellyfish Night Light", "Robot on the Telephone", "Wind-Up Robot", "Drone Bot",
                "Vertical-Rail Library Robot", "Vintage Tin Robot Box", "Clockwork Goldfish",
                "Firefighter Robot and Hose", "Baby Robot with a Rattle", "Robot Kung Fu Crane Stance",
                "Robot Diver Meets Anglerfish", "Windup Robot Band Leader", "Robot Bee Pollinating",
                "Skipping Rope Robot Kids", "Ladybug Robot Window Washer", "Robot Baby Dino Egg", "Robot Dog",
                "Robot Butler", "Ladder Sign Installation Robot", "Robot Barista Latte Art", "Juggling Circus Robot",
                "Robot Astronomer at Night", "Robot Bees and a Metal Hive", "Disco Dancing Robot",
                "Robot Dragonfly on a Reed", "Giant Robot Foot and Beetle", "Camera Robot Taking a Photo",
                "Robot King on a Scrap Throne", "Robot Arm", "Delivery Bot", "Robot Mending Its Heart",
                "Robot Handshake with a Kid", "Robot Lion Tamer Act", "Robot Chef Flipping Eggs",
                "Rusty Robot Sprouting Ivy", "Robot Goalie in the Net", "Robot Mail Carrier Bike",
                "Robot Cactus in a Pot", "Spider Bot", "Underwater Robot", "Snail Bot with a Gear Shell",
                "Ballerina Robot Twirl", "Robot Reading to Its Cat", "Robot Owl with Gear Eyes", "Robot Skeleton X-Ray",
                "Robot Puppeteer Strings", "Robot Nesting Dolls", "Space Robot", "Gardener Bot",
                "Samurai Robot with a Katana", "Broken Robot in the Junkyard", "One-Eyed Cube Robot",
                "Magnet Hand Crane Bot", "Hovering Delivery Robot", "Robot Twins Playing Cards",
                "Spring Jump Robot Frog", "Helper Bot", "Robot Offering a Flower", "Robot Nurse with a Syringe",
                "Robot Choir with Songbooks", "Robot Fortune Teller", "Robot Dog Chasing Its Tail", "Robot Bird",
                "Giant Robot", "Boxing Robots Round One", "Robot Gorilla on a Tower", "Lawn Mower Robot and Daisy",
                "Robot Teacher with Numbers", "Robot Window Shopper", "Chef Bot", "Dough Cutting Kitchen Robot",
                "Robot Painting a Portrait", "Robot Vending Machine", "Robot Wearing a Party Hat",
                "Robot Lifting an Elephant", "Robot Band", "Steel Butterfly Drone", "Robot DJ Mixing Gears",
                "Jetpack Bot", "Space Mining Robot", "Robot Lab", "Mech", "Robot Factory" }));
            LevelRepository repo = Repo();
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("robots", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // In the workshop: 48 x 48, a pale wall over a
                // dark floor, every cell filled, the wall the first colour (the underwater robot's sea and the space
                // robot's space instead, with no floor in space).
                bool sea = e.LevelId == "robot-underwater-robot", space = e.LevelId == "robot-space-robot";
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette[0], Is.EqualTo(sea ? "#3f8fd1" : space ? "#1d2333" : BluerWalls.Contains(e.LevelId) ? "#c4d1e0" : "#dfe6ee"), e.LevelId + ": the wall");
                if (!space) Assert.That(level.Picture.Palette, Does.Contain("#4a5263"), e.LevelId + ": the floor");
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 11));
            }
        }

        [Test]
        public void TheDinosaursAreLevelsFromTheDinosaurEggToThePrehistoricValley()
        {
            LevelPack pack = StarterPack.ReadDinosaurs();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.DinosaurIds));
            ThemeDefinition dinosaurs = Themes().Find("dinosaurs");
            Assert.That(dinosaurs.Name, Is.EqualTo("Dinosaurs"));
            Assert.That(dinosaurs.LevelIds, Is.EqualTo(StarterPack.DinosaurIds), "the theme is the 200, the dinosaur egg first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "robots").Skip(1).First(), Is.EqualTo("dinosaurs"), "on the shelf, after Robots");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EqualTo(new[] { "Dinosaur Egg", "Allosaurus",
                "Styracosaurus", "Australovenator", "Dinosaur Bone Bed", "Hump-Backed Deinocheirus",
                "Kentrosaurus Shoulder Spikes", "Borealopelta Armor and Shoulder Spike",
                "Mononykus Single Forelimb Claw", "Concavenator's Tall Back Hump", "Sauropelta's Long Neck Spikes",
                "Masiakasaurus Forward Teeth", "Baryonyx Long Snout and Thumb Claw",
                "Pelecanimimus with Pelican-Like Throat", "Eustreptospondylus with Small Forelimbs",
                "Vallibonavenatrix and Tall Spines", "Leaellynasaura and Its Long Tail",
                "Wiehenvenator and Heavy Hind Limbs", "Austroraptor and Its Shallow Jaw",
                "Miragaia Neck and Raised Plate Line", "Limusaurus: Beak and Elongated Heel",
                "Lesothosaurus and Short Forelimbs", "Kulindadromeus and Leg Feather Tufts",
                "Saichania and Rows of Armor", "Oryctodromeus and Burrow Opening", "Mononykus and Its Single Claw",
                "Lambeosaurus and Hatchet Crest", "Sinosauropteryx with a Banded Tail",
                "Jakapil and Low Oval Armor Plates", "Iguanacolossus hooflike toes", "Dryosaurus Running Profile",
                "Epidexipteryx Streamers", "Notocolossus Foot Bones", "Falcarius Reaching Forearms",
                "Rapetosaurus Calf Long Neck", "Shuvuuia Single Large Claw", "Elaphrosaurus Long Legs",
                "Supersaurus Whiplash Tail", "Coelophysis Pack", "Dino at the Waterhole", "Cave Paint Dinosaur",
                "Longneck Eating a Rainbow", "Dino Doctor Check-Up", "Velociraptor Chess Match",
                "Dino Bandaid on the Tail", "Dinosaur Skull", "Dinosaur Footprint", "Compsognathus", "Therizinosaurus",
                "Carnotaurus", "Megalosaurus", "Protoceratops", "Ouranosaurus", "Oviraptor Nest Cross-Section",
                "Corythosaurus", "Amargasaurus", "Mamenchisaurus", "Plateosaurus", "Pachyrhinosaurus", "Nigersaurus",
                "Dinosaur Vertebrae Row", "Crown-Horned Kosmoceratops", "Muttaburrasaurus Nasal Bulge",
                "Yi Qi Membrane Wings", "Herrerasaurus Hind-Leg Silhouette", "Caudipteryx Tail Fan",
                "Feathered Sinosauropteryx", "Yutyrannus Feathered to the Crown", "Shunosaurus Round Tail Club",
                "Udanoceratops Deep Lower Jaw", "Heterodontosaurus Varied Teeth",
                "Edmontosaurus with Broad Bill and Fossil Skin", "Tsintaosaurus with a Tubular Crest",
                "Scelidosaurus with Lateral Armor Rows", "Beipiaosaurus with Broad Primitive Feathers",
                "Chasmosaurus Fossil Frill with Two Openings", "Pinacosaurus with Two Oval Tail-Club Knobs",
                "Leptoceratops with a Small Hornless Frill", "Bajadasaurus with Forward-Curving Neck Spines",
                "Stegouros and Fanned Tail Plates", "Rugops Skull and Rough Nasal Plate",
                "Mahakala Curved Claw and Three Toes", "Suskityrannus with a Rounded Snout",
                "Minmi with Low Head and Narrow Plates", "Pisanosaurus Jaw Fossil", "Masiakasaurus Front Teeth",
                "Diabloceratops frill horns", "Einiosaurus Curved Horn", "Halszkaraptor Long Neck",
                "Bonitasaura wide flat jaw", "Nothronychus Curved Claws", "Gasparinisaura Round Eye",
                "Atlasaurus High Shoulders", "Skorpiovenator Jaw Pits", "Yinlong Eyesocket and Beak",
                "Argentinosaurus and a Palm", "Dino Skeleton on Show", "Meteor over the Valley", "Dino Tracks in Mud",
                "Raptor on Roller Skates", "Baryonyx Ice Hole Fishing", "Giant Dino Leg and Explorer",
                "Tyrannosaur Tea Time", "Moonlit Brachiosaur Lake", "Ammonite", "Dinosaur Nest", "Oviraptor",
                "Microraptor", "Twin-Crested Dilophosaurus", "Psittacosaurus Tail Bristles",
                "Maiasaura mud nest and eggs", "Mother and Baby Longneck", "Ichthyosaur and Ammonites",
                "Saddle on a Styracosaur", "Volcano Escape", "Dino Bakery Queue", "Skeleton Dance of a Raptor",
                "Volcano Barbecue Party", "Hadrosaur Herd Crossing", "Suchomimus Canoe Ride",
                "Dino Footprint Swimming Pool", "Stegosaurus", "Iguanodon", "Triceratops Family",
                "Stegosaurus in the Rain", "Troodon Reading Tracks", "Spinosaurus Catches a Fish",
                "Dinosaur Bones Lollipop", "Mosasaur Jumping a Ring", "Oviraptor Hugging Its Eggs",
                "Dino Tooth Fairy Visit", "Dino Park Jeep Escape", "Dino Bathtime Bubbles", "Brachiosaurus",
                "Diplodocus", "Tree-Climbing Rahonavis", "Dino Parade by Moonlight", "Ceratosaurus Roar",
                "Dino Jaw of Saw Teeth", "Stegosaurus Plate Xylophone", "Dino Egg Carton", "Pterosaur Postman",
                "Dino Mobile over the Crib", "Dino Shadow in the Window", "Triceratops", "Velociraptor",
                "Dimetrodon with Its Sail", "Carnivore Tooth Display", "Therizinosaur Claws",
                "Parasaur Jazz Trumpet Crest", "Microraptor Four Wings", "Compsognathus Flock Picnic",
                "Cracked Egg Frying Pan", "Quetzalcoatlus Airline", "Pteranodon", "Pachycephalosaurus",
                "Pterosaur Cliff Nest", "Dino Bone Brush Dig", "Toy Dino Lineup", "Amber with a Dino Feather",
                "Brachiosaur Crane Driver", "Ankylosaurus Knitted Shell", "Dino Delivering Pizza",
                "Dilophosaurus with a Fan", "Parasaurolophus", "Archaeopteryx", "Giganotosaurus at Dusk",
                "Ankylosaur Tail Swing", "Triceratops Birthday Cake", "Dino Traffic Jam", "Protoceratops Sand Nap",
                "Archaeopteryx Weathercock", "T. Rex", "Plesiosaur", "Styracosaurus Face On",
                "Dino Fossil in Limestone", "Carnotaurus Horns Up Close", "Plesiosaur and a Sailboat",
                "Styraco Umbrella Frill", "Dinosaur Egg Easter Hunt", "Spinosaurus", "Troodon with Night Eyes",
                "Sleepy Dino and Stars", "Dino Skateboard Half Pipe", "Allosaurus Flossing Teeth",
                "Kentrosaurus Cactus Costume", "Ankylosaurus", "Gallimimus on the Run", "Deinonychus Leaping",
                "T-Rex Stuck in a Sweater", "Diplodocus Bridge for Mice", "Pachycephalosaurus Headbutt",
                "Dino Hatching by the Nest", "Dino Magnet on a Fridge", "Hatchling", "Mosasaur",
                "Dino Stamp on a Passport", "Fossil Dig", "Volcano", "Prehistoric Valley" }));
            LevelRepository repo = Repo();
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("dinosaurs", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // 48 x 48, a pale prehistoric sky over sandy
                // ground, every cell filled (the plesiosaur's sea under a blue sky, the mosasaur deep under water, the
                // fossil dig's brown earth).
                string sky = e.LevelId == "dino-plesiosaur" ? "#7fc8f0" : e.LevelId == "dino-mosasaur" ? "#1f4f8a" : "#cdeef2";
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette, Does.Contain(sky), e.LevelId + ": the sky");
                Assert.That(level.Picture.Palette, Does.Contain(e.LevelId == "dino-fossil-dig" ? "#a0703a" : "#d9b26f"), e.LevelId + ": the sand");
                Assert.That(level.Picture.Palette.Length, Is.InRange(4, 13));
            }
        }

        [Test]
        public void TheWeatherIsLevelsFromTheSunnyDayToTheWeatherMap()
        {
            LevelPack pack = StarterPack.ReadWeather();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.WeatherIds));
            ThemeDefinition weather = Themes().Find("weather");
            Assert.That(weather.Name, Is.EqualTo("Weather"));
            Assert.That(weather.LevelIds, Is.EqualTo(StarterPack.WeatherIds), "the theme is the 200, the sunny day first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "dinosaurs").Skip(1).First(), Is.EqualTo("weather"), "on the shelf, after Dinosaurs");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EqualTo(new[] { "Sunny Day", "Leaf with Dew",
                "Shower Front", "Mountain Rain Shadow", "Temperature Inversion", "Steam Fog over a Lake",
                "Urban Heat Island Profile", "Ship-Induced Cloud Tracks", "Mountain Cap Cloud",
                "Wind-Rolled Snow Cylinders", "Microburst Wind Outflow", "Frost Flowers on Snow",
                "Storm Cornice Cross-Section", "Three Stages of Cumulus Growth", "Hanging Mammatus Pouches",
                "Kelvin–Helmholtz Cloud Waves", "Cloud Streets in an Arctic Outbreak", "Layered Valley Fog Islands",
                "Daytime Sea-Breeze Circulation", "Lake-Effect Snow Band above the Shore",
                "Shelf Cloud at a Squall Line", "Nighttime Katabatic Valley Flow", "Convective Mixing-Layer Height",
                "Haboob across the Desert", "Sea Fog Moving Inland", "Cloud Levels Ahead of a Warm Front",
                "Stationary Rain Band along the Coast", "Ice Pellets at a Wet Road Edge",
                "Curved Shelf Cloud Leading Edge", "Sunlit Rain Curtain", "Windward Rime on a Wire",
                "Mountain Cap Cloud with a Long Skirt", "Snow Front with a Clear Opening",
                "Mountain Wind Shadow and Two Cloud Bands", "Wind-Scoured Open Patches in Snow",
                "Snowmelt in the Gutter", "Wet snow on top of a branch", "Gaps in the Coastal Fog",
                "Drifting Snow at a Fence", "Dew Drop at Leaf Tip", "Virga Before Ground", "Shelf Cloud and Rain Wall",
                "Drying Wheel Tracks", "Ice Pellet Craters", "Frost at Shadow Line", "Angry Thunder Cloud",
                "Ice-Coated Tree at Sunrise", "Autumn Gust in the Park", "Morning Mist on Tea Hills",
                "Cloud Watering a Cactus", "Foggy Bridge at Dawn", "Cherry Blossom Shower", "Snow Melt Waterfall",
                "Cirrus Mare Tails", "Ice Storm Power Line", "Partly Cloudy", "Overcast", "Doppler Radar",
                "Cold Front Map", "Warm Front Map", "Wind Direction Map", "Meeting Fronts", "Cloud Base Profile",
                "Cup Anemometer", "Precipitation Disdrometer", "Thermograph Paper Drum",
                "Maximum and Minimum Temperatures", "Virga from a Cloud", "Mountain Snowline",
                "Hailstone Cross-Section", "Freezing Rain Glaze on a Branch", "Foehn Wind Descending a Valley",
                "Dust Devil over Dry Ground", "Occluded Front Map", "Freezing Fog Rime on a Wire Fence",
                "Raindrop Marks on Dry Ground", "Glider Thermal Lift Gauge", "Five-Day Forecast Model Spread",
                "Cold Pool Spreading in Three Directions", "Wind Shear at Three Heights",
                "Tipping-Bucket Rain Gauge Positions", "Cyclone Eyewall and Outer Rainbands",
                "Dry-Air Notch in a Thunderstorm", "Snowfall Merging with a Cloud Base",
                "Pyrocumulus above a Smoke Column", "Polar Low over Open Sea", "Sleet at a Layer Boundary",
                "Freezing Rain Glazing Exposed Rock", "Minimum–Maximum Thermometer Markers", "Spreading Anvil Cloud",
                "Wind bending breath vapor", "Storm Spray and Foam Line", "Edge of a Rain Shower",
                "Snow Gauge in a Drift", "Heatwave Shimmer", "Three Icicles on a Roof", "Hailstone Layer Section",
                "Fern Frost on Glass", "Sea Smoke Plumes", "Tornado and a Farmhouse", "Cracked Drought Ground",
                "Stormy Waves at the Pier", "Cloud with a Zipper", "Winter Sun Through Icicles",
                "Sunset After the Storm", "Melting Snow on a Tin Roof", "Thermometer", "Drizzle", "Stevenson Screen",
                "Isobaric Pressure Ridge", "Radar Rain Bridge between Showers", "Hail Shaft beside a Clear Gap",
                "Lightning over the City", "Sunbeams Through the Clouds", "Dewdrops on a Spider Web",
                "Ring Around the Winter Moon", "Tornado Tossing a Cow", "Penguin Selling Sunscreen",
                "Hurricane Eye and Arrows", "Sandstorm and a Camel", "Heat Wave Lizard Fan", "Dust Devil on the Farm",
                "Windsock", "Frost", "Puddle Jump in Yellow Boots", "Waterspout Beside a Boat",
                "Groundhog Checks the Spring", "Ball Lightning in the Barn", "Rainbow in a Bucket",
                "Lightning Rod on a Steeple", "Puddle Reflecting the City", "Rain Chain into a Pot",
                "Solar Panel Sunflower Roof", "Snow Leopard Weather Watch", "Rain Boots", "Rainbow After Rain",
                "Lighthouse in Thick Fog", "Kite Caught by the Wind", "Snow Plough at Dawn",
                "Gale Turns an Umbrella Out", "Snowflake Catching Fox", "Snowed-In Mailbox",
                "Cloud Factory Cotton Mill", "Storm in a Teacup", "Monsoon Market Crossing", "Sleet", "Thunderstorm",
                "Sun in Cool Sunglasses", "Smoke on a Frosty Day", "Snow Day School Closed", "Ice Cream Melting Fast",
                "Sun Peeking behind a Cloud", "Kitten Chasing a Sun Spot", "Hail in a Helmet",
                "Cool Breeze Ceiling Fan Cat", "Rain Gauge", "Weather Balloon", "Snowman Melting in the Sun",
                "Double Rainbow over a Valley", "Typhoon Swirl from Space", "Barometer Needle on Storm",
                "Gust Steals a Hat", "Jet Stream Goldfish", "Sunflower Following the Sun", "Hail", "Dust Storm",
                "Four Seasons Weather Wheel", "Hail on the Cafe Umbrella", "Cloud Watching on a Hill",
                "Windsock in a Strong Breeze", "Mud Boots by the Door", "Weather Balloon and a Bird",
                "Raindrop Choir on a Wire", "Icicles", "Windy Day", "Great Crystal Snowflake",
                "Barometer Frog on a Ladder", "Umbrella Stand Parrot", "Bear Checking the Forecast",
                "Blizzard Husky Rescue", "Fog", "Weather Station", "Umbrella in a Downpour", "Penguin in a Cold Snap",
                "Thermometer on a Hot Day", "Sunny Side Up Morning", "Squirrel in an Autumn Breeze", "Hurricane",
                "Rooster Weather Vane", "Raindrops on the Window", "Duck Family in the Drizzle",
                "Cold Front Meets Warm", "Autumn Leaf Boats", "Barometer", "Sun and Rain Are Friends",
                "Frosty Window Smiley", "Blizzard", "Weather Report on TV", "Heat Wave", "Weather Map" }));
            // None of them is a Sky, Nature, Planets or New Year level.
            var others = new[] { "sky", "nature", "planets", "new-year" }.SelectMany(t => Themes().Find(t).LevelIds).Select(id => Repo().Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            // Each sky over its own ground: a clear day over grass, a grey one over dull grass, a storm over dark grass,
            // a winter sky over snow or a hot one over sand.
            var skies = new Dictionary<string, string> { ["#7cc6f2"] = "#5aa64a", ["#a7b1c2"] = "#4d7a4a", ["#55617a"] = "#2f4a36", ["#c3d0e6"] = "#f7f9fc", ["#ffc46b"] = "#c98d4f" };
            LevelRepository repo = Repo();
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("weather", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // 48 x 48, every cell filled.
                AssertFull48x48(level);
                // (A storm can gather over a grey day, a weather station's clouds can be grey: some sky has its own ground.)
                Assert.That(skies.Keys.Any(k => level.Picture.Palette.Contains(k) && level.Picture.Palette.Contains(skies[k])), Is.True, e.LevelId + ": a sky over its own ground");
                Assert.That(level.Picture.Palette.Length, Is.InRange(4, 11));
            }
        }

        [Test]
        public void TheContinentsAreLevelsFromAustraliaToTheWorldMap()
        {
            LevelPack pack = StarterPack.ReadContinents();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.ContinentIds));
            ThemeDefinition continents = Themes().Find("continents");
            Assert.That(continents.Name, Is.EqualTo("Continents"));
            Assert.That(continents.LevelIds, Is.EqualTo(StarterPack.ContinentIds), "the theme is the 200, Australia first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "weather").Skip(1).First(), Is.EqualTo("continents"), "on the shelf, after Weather");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EqualTo(new[] { "Australia", "Pacific Ocean",
                "Alps to the Adriatic", "Great Lakes", "Mekong Delta", "Himalayan Arc", "Zagros Parallel Ridges",
                "The Narrow Dover Strait", "Gibraltar Between Europe and Africa",
                "Congo Basin and the Kasai Confluence", "Great Basin and Three Interior Drainages",
                "Bunger Hills: Three Ice-Free Lakes", "Tunisia and Sicily across the Mediterranean",
                "Darién Isthmus between Two Coasts", "Chesapeake Bay Inlets", "Rhône delta and two branches",
                "High Atlas Foothills", "Chiloé and Chacao waterway", "Spencer Gulf Peninsulas",
                "Scoresby Sund inner channels", "Ross Sea and ice shelf line", "Lombok Strait Relief",
                "Guianas Sediment Plume", "Baikal and Olkhon Island", "Kakadu Wetland and Plateau",
                "McMurdo and Ross Island", "Saloum Delta Salt Basins", "Sundarbans Mangrove Channels",
                "Red Canyon River Bend", "Baobabs at Dusk", "Rice Terraces and a Hut", "Kilts at the Loch",
                "Fjord Horse with a Braid", "Silk Road Caravan Night", "Ice Core Scientists",
                "Flamingos on a Salt Flat", "Indian Ocean", "Mediterranean Sea", "Nile Delta", "Andes Belt",
                "New Zealand’s Two Islands", "Greenland Fjords", "Madagascar’s East Coast", "Indonesian Archipelago",
                "Baltic Sea Coasts", "Red Sea Rift", "Bay of Bengal", "Gulf of California", "Yucatan Peninsula",
                "Four Main Islands of Japan", "Caucasus Mountain Belt", "Danube Basin", "Lake Titicaca Basin",
                "Great Dividing Range of Australia", "Horn of Africa Coastal Chart", "Strait of Hormuz",
                "Bering Strait and Facing Headlands", "Canadian Arctic Archipelago Straits",
                "Patagonian Icefields and Fjords", "East Coast of the Korean Peninsula",
                "Sicily and the Strait of Messina", "Congo Basin Rainforest", "Papua New Guinea and Torres Strait",
                "Antarctic Peninsula and South Shetland Islands", "Strait of Gibraltar", "Suez Passage",
                "Tibesti Mountains Relief", "Aral Sea in Two Periods", "Atacama Coastal Belt",
                "Marajó at the Amazon Mouth", "Rhine Delta and North Sea", "Betsiboka Estuary",
                "Drake Passage and the Two Facing Shores", "Northwestern Lake Victoria and Islands",
                "Bass Strait Between Australia and Tasmania", "Lakes Managua and Nicaragua", "Maldives Atoll Chain",
                "Great Barrier Reef Lagoon and Outer Reef", "Lake Malawi in the Rift Valley", "Isthmus of Tehuantepec",
                "Mackenzie Delta and Five Channels", "Three Glacial Fjords of Western Patagonia",
                "Øresund and Saltholm Island", "Shark Bay and Its Long Peninsula", "Amery Ice Shelf and Prydz Bay",
                "Yucatán Channel and Western Cuba", "Guiana Shield between the Orinoco and the Amazon",
                "Baltic Sea: Bothnia and Finland", "São Francisco River and the Brazilian Coast",
                "Mekong Delta and Three Mouths", "Marlborough Sounds and Narrow Inlets", "Skeleton Coast cold current",
                "Lena delta and three lobes", "Wadden Sea Tidal Channel", "Anticosti and Two Passages",
                "Okavango Inland Fan", "Valdés Isthmus and Two Gulfs", "Compass Rose at Sea",
                "Snowy Peak and Pink Blossom", "Elephant below Kilimanjaro", "Savanna Watering Hole",
                "Hula Dancer on a Beach", "Penguins Around a Flagpole", "Kiwi and a Silver Fern",
                "Desert Fort in the Maghreb", "Antarctica", "Caribbean Sea", "California Channel Islands",
                "Caspian Sea and Aral Remnants", "Bab el-Mandeb and Perim Island", "Kimberley Coast, Bays and Islets",
                "Giant Panda in Bamboo", "Camel Crossing the Sahara", "Tulips by a Dutch Canal", "Koala in a Gum Tree",
                "Bactrian Camels of the Gobi", "Taj at Sunrise", "Alps Cheese and a Cowbell", "Iceberg Seen from Below",
                "Kids Spinning a Big Globe", "Atlantic Ocean", "Madagascar", "Caspian Sea Shallows and Deep Basin",
                "Llama in the High Andes", "Kids Hug the Planet", "Maple Forest and a Canoe",
                "Gondola Under a Stone Bridge", "Torii Gate in the Tide", "Windmill and a Wooden Clog",
                "Maasai Warriors Jumping", "Pampas Gaucho on Horseback", "Toucan Carrying a Suitcase", "Africa",
                "Greenland", "Pangaea Supercontinent", "Two Plates and a Volcano", "Earth from the South Pole",
                "Reef Islands from Above", "Lion Cub under an Acacia", "Pyramids and a Sphinx",
                "Passport Full of Stamps", "Matryoshka on a Snowy Square", "Totem Pole by the Inlet",
                "Bollywood Elephant Parade", "Iceland", "Easter Island Stone Heads", "Red Ship in a Deep Fjord",
                "Viking Ship to Greenland", "Carnival Mask of Rio", "Coral Atoll Turtle Map", "Condor over Patagonia",
                "Cuckoo in the Black Forest", "Chalet in the Dolomites", "South America", "Pacific Islands",
                "Horseshoe Waterfall", "Heart-Shaped Atoll", "The Boot of Italy", "Moose Beside a Northern Lake",
                "Sydney Harbor Sails", "Aurora over a Turf House", "Tango Shoes and a Rose", "Komodo Dragon Island Map",
                "Southern Ocean", "Arctic Ocean", "Giraffe on the Map of Africa", "Jigsaw of the Continents",
                "Toucan over the Amazon", "Gorilla in the Congo Mist", "Orca by a Totem Canoe",
                "Bagan Temples in the Mist", "Snorkeler at a Barrier Reef", "Europe", "Scandinavia",
                "Parchment World Map", "Prayer Flags at Base Camp", "Machu Picchu and an Alpaca",
                "Jaguar on a Mossy Log", "Floating Market Fruit", "Iberian Peninsula", "Borneo",
                "Emperor Penguin and Chick", "Bison on the Great Plains", "Reindeer Herder of Lapland",
                "Koala Mail from Down Under", "Mongolian Eagle Hunter", "North America", "Kangaroo on Australia",
                "Fairy Chimneys and Balloons", "Cowboy Boots on the Prairie", "Walrus on the Greenland Ice",
                "Swiss Army of Snowmen", "Arabian Peninsula", "Yurt on the Steppe", "Africa Shaped Balloon", "Asia",
                "Polar Bear on an Ice Floe", "Great Wall Winding Hills", "Globe", "World Map" }));
            LevelRepository repo = Repo();
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("continents", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // 48 x 48, every cell filled: the blue sea with
                // lines of latitude or longitude (none on the close-up maps of a sea or an island; the Caribbean's warm
                // shallow sea fills its map).
                bool closeUp = new[] { "continent-mediterranean-sea", "continent-caribbean-sea", "continent-madagascar",
                    "continent-iceland", "continent-iberian-peninsula", "continent-arabian-peninsula" }.Contains(e.LevelId);
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette, Does.Contain(e.LevelId == "continent-caribbean-sea" ? "#3fc9c9" : "#2f7fd1"), e.LevelId + ": the sea");
                if (!closeUp) Assert.That(level.Picture.Palette, Does.Contain("#5aa0e6"), e.LevelId + ": the grid lines");
                Assert.That(level.Picture.Palette.Length, Is.InRange(4, 10));
            }
        }

        [Test]
        public void TheClocksAreLevelsFromTheWallClockToTheClockShop()
        {
            LevelPack pack = StarterPack.ReadClocks();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.ClockIds));
            ThemeDefinition clocks = Themes().Find("clocks");
            Assert.That(clocks.Name, Is.EqualTo("Clocks"));
            Assert.That(clocks.LevelIds, Is.EqualTo(StarterPack.ClockIds), "the theme is the 200, the wall clock first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "continents").Skip(1).First(), Is.EqualTo("clocks"), "on the shelf, after Continents");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EqualTo(new[] { "Wall Clock", "Escapement Fork Close-Up",
                "Prayer Time Clock with Five Sectors", "Lantern Clock Lens", "Travel Clock Folding Prop",
                "Display Case Pendulum Weight", "Cat Clock Swinging Its Tail", "Melting Clock in the Desert",
                "Lighthouse Clock by the Sea", "Station Clock in Steam", "Ladybug Wall Clock",
                "Crocodile Swallows a Clock", "Kitchen Plate Clock", "Popcorn Movie Countdown", "Hourglass",
                "Kitchen Timer", "Pendulum Mechanism", "Twenty-Four-Hour Dial", "Moon-Phase Clock", "Nixie Tube Clock",
                "World Time Display", "Rotating-Disc Clock", "Clock Tower Bell Gears", "Day-Length Dial",
                "Astronomical Shadow Clock", "Color-Sector Visual Timer", "Tide Dial", "Mainspring Barrel Section",
                "Rotating Mechanical Time Blocks", "Three-Dial Regulator Clock", "Tilted Equatorial Sundial",
                "Marked Oil-Lamp Reservoir", "Mirrored Barber Clock", "Word-Matrix Clock", "Quartz Tuning Fork Cutaway",
                "Desk Clock with an Hourly Flag", "Annual Calendar Band on Two Rollers",
                "Station Clock Minute Light Ring", "Electric Seconds-Step Coil", "Wide-Swing Experimental Pendulum",
                "Morning and Evening Alarm Hands", "Rear Winding and Drive Ring", "Digital Day Ring with Sun and Shade",
                "Radio Clock and Window Antenna", "Single Hand with Two-Tone Quarter Marks",
                "Solar Dial and Translucent Cell Ring", "Quarter-Hour Mantel Clock with Three Bells",
                "Vertical Moving Light Time Display", "Atmos Clock and Metal Bellows",
                "Tactile Watch with Raised Hands and Dots", "Mean and Apparent Solar-Time Dial",
                "Gridiron Pendulum with Two Metals", "Two Time Zones on Sliding Bars",
                "Horizontal Sundial with Seasonal Lines", "Hook Escapement in Two Steps",
                "Cuckoo Clock with Pull Weight and Door", "Twin Alarm Bells and a Side Key",
                "Digital Clock with Four Display Faces", "Marine Clock with Hinged Brass Cover",
                "Clock and Two-Faced Winding Tab", "Twin Dials on a Triangular Wall Mount", "Timer with Two Lap Splits",
                "Flip Alarm Clock and Snooze Symbol", "Master Clock Linking Two Dials",
                "Synchronous Rail Clock and Twin Terminals", "Backlit Platform Clock", "Dive watch three bezel marks",
                "Jumping Numeral Clock Gear", "Hybrid clock side readouts", "Workbench timer magnet plate",
                "Tilting Corner Wall Clock", "Three-Window Calendar Clock", "Two-Way Crown Stage Counter",
                "Worksite Clock Rubber Corner", "Teaching Clock Double Ring", "Single-Hand Clock Even Ticks",
                "Weekly Timer Removable Tabs", "Rotating Disc Reading Slot", "Desk Clock Clear Charge Wing",
                "Orange Slice Kitchen Clock", "Bicycle Wheel Clock", "Cactus Clock at High Noon",
                "Bamboo Water Drip Clock", "Elephant with a Trunk Clock", "Alarm Clock Running Late",
                "Mantel Clock and Candles", "Kangaroo Stopwatch Race", "Bedside Clock and Teddy", "Alarm Clock",
                "Candle Clock", "Ring Dial Clock", "Binary LED Clock", "Open Seconds-Wheel Chronograph",
                "Marble Clock Ramps", "Rising Liquid Digit Clock Concept", "Nocturnal Star Dial",
                "Single-Hand Weekday Dial", "Portable World-Time City Ring", "Pocket Hourglass with Cycle Beads",
                "Ship Pilot Chronometer on Three Supports", "Hourglass with a Sand Bridge",
                "Ship Watch Clock and Uneven Sectors", "Vertical Water Clock and Float",
                "Framed Hourglass with a Swivel Handle", "Station Clock Icy Crown", "Seven in the Morning Digits",
                "Yellow School Bell and Clock", "Beach Umbrella Shadow Clock", "Ship Wheel Clock",
                "Clock Faced Sunflower", "Egg Timer in the Kitchen", "Robot Belly Clock", "What Time Is It Dandelion",
                "Turtle Hare Finish Clock", "Wristwatch", "Metronome", "Chain and Weight Clock",
                "Mantel Clock and Escapement Window", "Window Sundial Summer Lines", "Clear Dial with Three Gears",
                "Ringing Red Alarm Clock", "Interlocking Brass Gears", "Turtle Carrying a Slow Clock",
                "Rocket Ship Wall Clock", "Cactus Alarm Desert Morning", "Lighthouse Keeper Time Ball",
                "Seven Segment Good Morning", "Time Capsule in the Garden", "Zeppelin Clock Advert",
                "Chocolate Coin Watch", "Stopwatch", "Water Clock", "Half-Hour Mechanical Work Counter",
                "Frosted Donut Clock", "Grandfather Clock with a Cat", "Snow-Covered Street Clock",
                "Chess Knight Clock Face", "Pocket Watch on a Chain", "Knight Guarding the Dial",
                "Parking Meter in the Rain", "Koala Hugging a Clock", "Sleeping Dragon Egg Timer", "Digital Clock",
                "Flip Clock", "Swim Split Start Clock", "Vinyl Record Wall Clock", "Pizza Timer Countdown",
                "Teddy Bear Lullaby Clock", "Midnight Pumpkin Coach", "Clock Face Full Moon Wolf",
                "Pancake Stack Breakfast Time", "Old Phone Dial Clock", "Fairy Ring Mushroom Clock", "Pocket Watch",
                "Chess Clock", "Clockwork Heart Ticking", "City Clock Tower at Night", "White Rabbit Running Late",
                "Cuckoo House in the Alps", "Ballerina Music Box Clock", "Hamster Wheel Clock", "Mantel Clock",
                "Clock Radio", "Owl Clock in the Nursery", "Coffee Break Clock", "Fish-Shaped Bathroom Clock",
                "Clockwork Songbird", "Kid Learning to Tell Time", "Reindeer Antler Clock",
                "Balloon Seller Clock Square", "Ship Porthole Clock", "Sundial", "Sun and Moon Half Dial",
                "Mouse Running up the Clock", "Snail Shell Clock", "Spaceship Dashboard Clock",
                "Wooden Clock Workshop Cat", "Station Clock", "Calendar Clock", "Pirate Hourglass and Skull",
                "Skeleton Watch Movement", "Clock Tower under Fireworks", "Butterfly Wing Clocks",
                "Sundial in the Rose Garden", "Cuckoo Clock", "Linear Strip Clock", "Sporty Watch on a Wrist",
                "Watchmaker at the Loupe", "Hourglass on a Beach Towel", "Penguin Waiting by the Clock",
                "Ice Cube Clock Melting", "Atomic Clock", "Winged Clock Flying By", "Sand Timer with Fish",
                "Waterfall Mill Clock", "Grandfather Clock", "Dragon Guarding an Hourglass", "Astronomical Clock",
                "Clock Tower", "Clock Shop" }));
            LevelRepository repo = Repo();
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("clocks", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // 48 x 48, every cell filled: indoors a warm wall
                // over a wooden floor, the sundial, the clock tower and the station clock outdoors under the sky over
                // grass.
                AssertFull48x48(level);
                bool outdoors = e.LevelId == "clock-sundial" || e.LevelId == "clock-clock-tower" || e.LevelId == "clock-station-clock";
                Assert.That(level.Picture.Palette, Does.Contain(outdoors ? "#9fd4f5" : "#f2e3c6"), e.LevelId + ": the sky or the wall");
                Assert.That(level.Picture.Palette, Does.Contain(outdoors ? "#5aa64a" : "#9c6b3e"), e.LevelId + ": the grass or the floor");
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 12));
            }
        }

        [Test]
        public void TheProfessionsAreLevelsFromTheChefToTheLibrarian()
        {
            LevelPack pack = StarterPack.ReadProfessions();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.ProfessionIds));
            ThemeDefinition professions = Themes().Find("professions");
            Assert.That(professions.Name, Is.EqualTo("Professions"));
            Assert.That(professions.LevelIds, Is.EqualTo(StarterPack.ProfessionIds), "the theme is the 200, the chef first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "clocks").Skip(1).First(), Is.EqualTo("professions"), "on the shelf, after Clocks");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EqualTo(new[] { "Chef", "Carpenter’s Workbench",
                "Library Bookbinding Bench", "Numbered Weld Inspection Samples", "Zookeeper's Track Sand Tray",
                "Half-Mannequin Costume Fitting", "Elevator Technician Button Test Panel",
                "Urban Forester Diameter Tape", "Farrier Bench and Two Horseshoe Sizes", "Roof Tile Spacing Template",
                "Sign Painter and an Open Letter Stencil", "Porcelain Restoration Guide Strips", "Fresco Photographer",
                "Mine survey cord and markers", "Baker's Proofing Cloth", "Puppet Maker Fabric Joints",
                "Paver Mallet and Sand", "Radio Foley Heel Blocks", "Illustrator's Pose Card", "Music Box Maker's Comb",
                "Fisherman in a Yellow Hat", "Blacksmith at the Anvil", "Barista Pouring Latte Art",
                "Street Sweeper in Autumn", "Judge with a Gavel", "Weather Reporter in a Storm",
                "Sheep Shearer with Wool Pile", "Gardener Trimming a Swan", "Doctor", "Dentist", "Pastry Counter",
                "Glassmaker’s Furnace", "Potter’s Wheel", "Cartographer’s Desk", "Naval Engineer’s Desk",
                "Stage Lighting Console", "Watchmaker’s Tray", "Museum Conservator’s Table",
                "Beekeeper's Comb Inspection Bench", "Cobbler's Shoe Lasts", "Urban Planner's Model Table",
                "Papermaker's Fiber Screen", "Translator's Bilingual Desk", "Florist's Stem Arranging Table",
                "Sound Engineer's Studio Patch Panel", "Screen Printer's Frame", "Physiotherapist's Balance Equipment",
                "Cheesemaker's Ripening Racks", "Dendrochronologist Sample Holder",
                "Voice Actor's Marked Dialogue Script", "Soil Scientist Colour Swatches", "Archaeologist's String Grid",
                "Ice Sculptor's Block", "Choreographer's Rehearsal Floor", "Basketmaker Forming a Chair Seat",
                "Perfumer's Paper Strip Fan", "Metal Type Founder's Sorting Case", "City Archivist's Letter Envelopes",
                "Ceramic Glaze Test Tablets", "Subtitle Editor's Two Timecodes", "Dressing Practice Button Board",
                "Restoration Mortar Texture Cards", "Three Wooden Hat Blocks", "Sign Language Studio Framing",
                "Clarinet Repair Leak Light", "Agronomy Seed Sample Drawer", "Museum Graphic Designer Wall-Type Mockup",
                "Sign Painter Reflective Samples", "Voice Director Cue Screen", "Pool Technician Color Comparison Card",
                "Watermark Maker’s Wire Mesh", "Upholsterer Setting Four Tuft Buttons",
                "Piano Technician’s Tuning Hammer", "Foley Footsteps in Sand and Gravel",
                "Tin Embossing and a Wave Pattern", "Felt Maker and Layered Roll",
                "Shoemaker’s Last and Measuring Tape", "Soil Researcher’s Profile and Sample Tray",
                "Field Recorder by a Stream", "Optician Lens Edger and Jig", "Scenic Door Flat with Open Center",
                "Hydrographer Map and Line Clamp", "City Archivist and Flat Paper Weight",
                "Customs Three-Compartment Inspection Tray", "Kiln Technician and Three Test Cones",
                "Costume Pattern Cutter and Pattern Stack", "Cartographer and Two Leveling Points",
                "Tram Inspector Route Ring and Checklist", "Water sample transport tray", "Botanical Illustrator Lens",
                "Watch restorer three gears", "Tailor's Thread Loops", "Dispatch Planner's Route",
                "Curtain Maker Weight Strip", "Beekeeper's Hive Notes", "Glassworker Cork Clamp",
                "Soil Samples Two Depth Caps", "Expo Stand Locking Ring", "Cycle Guide Distance Cords",
                "Waiter Balancing a Tray", "Sushi Chef at the Counter", "Robot Engineer with a Wrench",
                "Florist Behind Tulips", "Zookeeper Feeding a Seal", "Gondolier under a Bridge",
                "Chimney Sweep at Dusk", "Lifeguard in the High Chair", "Candy Cook Pulling Taffy",
                "Kitchen Porter Plate Tower", "Builder", "Baker", "Map Restorer Glass Weight",
                "Barber with a Striped Pole", "Stage Magician and a Rabbit", "Lumberjack with an Axe",
                "Dog Trainer and a Hoop", "Orchestra Conductor Baton", "Umpire Calls Strike Three",
                "Puppeteer Behind the Curtain", "Park Ranger Campfire Talk", "Perfumer Smelling a Rose",
                "Police Officer", "Electrician", "Radio Presenter's Acoustic Booth", "Ballet Dancer on Stage",
                "Shepherd with a Lamb", "Game Developer at Night", "Beekeeper in a Veil", "Vet Checking a Puppy",
                "Diver Counting Coral", "Toy Maker Painting a Horse", "Train Cleaner Foam Party",
                "Glacier Guide with Ice Axe", "Ambulance Driver at Dawn", "Firefighter", "Plumber",
                "Train Driver in a Blue Cap", "Fossil Hunter with a Skull", "Ice Cream Seller and a Cone",
                "Kite Maker Painting a Dragon", "Potter at the Wheel", "Goalkeeper Coach Whistle",
                "Cheese Master in the Cellar", "Waiter Pouring Grape Juice", "Trapeze Artist in Flight",
                "Cartoonist Drawing a Cat", "Farmer", "Musician", "Director with a Megaphone", "Circus Clown Portrait",
                "Fashion Designer Sketching", "Tailor Measuring a Suit", "Circus Ringmaster Top Hat",
                "Archaeologist Brushing a Pot", "Ice Sculptor with a Chisel", "Painter", "Veterinarian",
                "Miner with a Headlamp", "Surgeon in Green Scrubs", "Sailor with a Spyglass",
                "Chemist with Bubbling Flasks", "Librarian with a Tall Stack", "Plumber Under the Sink",
                "Jeweller with a Big Ruby", "Space Engineer on the Gantry", "Nurse", "Tailor", "Window Cleaner up High",
                "Cowboy Rancher Close-Up", "News Anchor on Air", "Pilot with Aviator Goggles",
                "Farmer on a Red Tractor", "Night Baker Delivery Bike", "Window Display Artist", "Mail Carrier",
                "Bus Driver at the Wheel", "Newspaper Seller in a Cap", "Astronaut Fixing a Satellite",
                "Baker with Fresh Loaves", "Photographer", "Lifeguard", "Deep-Sea Diver in Brass",
                "Mountain Guide with a Rope", "Mail Carrier on a Scooter", "Mechanic under a Blue Car",
                "Referee with a Yellow Card", "Pilot", "Detective with a Magnifier", "Traffic Officer Saying Stop",
                "Photographer in a Hide", "Carpenter Sawing a Plank", "Radio Host On Air", "Carpenter",
                "Hairdresser and a Pink Bob", "Chess Coach Thinking Hard", "Teacher", "Firefighter on the Ladder",
                "Scientist", "Gardener", "Librarian" }));
            // None of them is a level of Space (its astronaut).
            var space = Themes().Find("space").LevelIds.Select(id => Repo().Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(space), Is.Empty);
            // Each a person with one of three skin tones: seven, seven and ten people.
            var skins = new[] { "#f3cfa6", "#c68642", "#8d5524" };
            var tones = new List<string>();
            LevelRepository repo = Repo();
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("professions", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                AssertFull48x48(level);
                tones.Add(skins.Single(level.Picture.Palette.Contains));
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 15));
            }
            Assert.That(tones.GroupBy(t => t).Select(g => g.Count()), Is.EqualTo(new[] { 7, 7, 10 }));
        }

        [Test]
        public void TheKindsOfEnergyAreLevelsFromTheBatteryToThePowerGrid()
        {
            LevelPack pack = StarterPack.ReadEnergy();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.EnergyIds));
            ThemeDefinition energy = Themes().Find("energy");
            Assert.That(energy.Name, Is.EqualTo("Energy"));
            Assert.That(energy.LevelIds, Is.EqualTo(StarterPack.EnergyIds), "the theme is the 200, the battery first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "professions").Skip(1).First(), Is.EqualTo("energy"), "on the shelf, after Professions");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EqualTo(new[] { "Battery", "Thermoelectric Panel",
                "Thin-Film Solar Cell Layers", "Offshore Turbine Tripod Foundation",
                "Oscillating Tidal Hydrofoil and Piston", "Solar Chimney and Glazed Collector",
                "Piezoelectric Tile and Electrode Light", "Wind Turbine Blade at Two Pitch Angles",
                "Hydro reservoir level marks", "Panel appliance demand trace", "Wind Turbine Wake",
                "Heat at Cup Lid Opening", "Flexible Panel in Shade", "Campfire under the Stars",
                "Hamster Wheel Generator", "Spinning Atom", "Power Lines and Starlings", "Beaver Dam Power Station",
                "Sun Rises over Coal Hills", "Magnet Train Above Rails", "Charge Cable Heart", "Solar Panel",
                "Power Plug", "Rooftop Solar Collector", "Parabolic Solar Trough", "Pumped Storage Cross-Section",
                "Fuel Cell Cutaway", "Floating Solar Farm", "Neighborhood Microgrid", "Gravity Storage Tower",
                "Vertical-Axis Wind Turbine", "Underground Hot-Water Storage", "Molten-Salt Solar Tower",
                "Shoreline Oscillating Water Column", "Compressed Air Storage Section", "Pedal Dynamo",
                "Twin-Tank Flow Battery", "Regenerative Braking Display", "District Heating Main",
                "Solar Chimney Collector Roof", "Screw Turbine with a Fish Pass",
                "Piezoelectric Cantilever from Vibration", "Osmotic Energy Membrane", "Wave Overtopping Basin",
                "Hinged Wave Energy Flap", "Deep Lake Water Cooling", "Phase-Change Roof Storage Panels",
                "Lens-Focused Solar Cooker", "Bidirectional Electricity Meter", "Crossflow Waste Heat Recovery",
                "Vertical Ground-Source Pipe Loops", "Low-Head Weir Turbine", "Day–Night Energy Demand Curve",
                "Facade Shade Panels and Sun Angles", "Counterbalanced Funicular Cars",
                "Air and Vapor in a Cooling Tower", "Induction Generator Rotor Cross-Section",
                "Battery Charge and Local Demand Dashboard", "Bidirectional Airflow through Rock Storage",
                "Roof Daylight Tube and Ceiling Diffuser", "Thermophotovoltaic Cell and Returned Radiation",
                "Reverse Electrodialysis Membrane Stack", "Potential Energy at Two Heights",
                "Thermal Storage and Packed-Bed Flow", "Triboelectric Charge on Separated Surfaces",
                "Ocean Thermal Energy Intakes", "Compressed Air Storage and Two Gauges",
                "Regenerative Braking between Metro Trains", "Thermoelectric Hot and Cold Blocks",
                "Thermal Bridge through Insulation", "Trombe Wall and Two Air Vents",
                "Micro Hydro Turbine Spiral Casing", "Double-Glazed Solar Dryer", "Temperature Gradient along a Rod",
                "Winter window reflector", "Counterflow Heat Exchanger", "Solar Buffer Staircase",
                "Folding Panel Scissor Frame", "Two-Beam Lamp Reflector", "Heat Pump In-Out Display",
                "Compressed Foam Heat Zones", "Flue Heat Recovery Loop", "Solar Thermal Collector Loop",
                "Loaded Spring Positions", "Bicycle Dynamo and Headlight", "Double-Glazing Air Gap",
                "Wave Buoy Pulley Positions", "Regenerative Braking Flow", "Greenhouse Water Barrel",
                "Lightning Bolt Badge", "Cooling Towers at Dawn", "Electric Eel in the Dark", "Water Mill Wheel Splash",
                "Sunflowers Watching a Panel", "Wood Pellets and a Fox", "Gym Treadmill Lights Town",
                "Cow Powered Biogas Dome", "Dandelion Turbines", "Waterwheel Mouse House", "Wind Turbine", "Fuel Tank",
                "Heat Pump Cycle", "Four Stages of an Organic Rankine Cycle", "Campus Cogeneration Flow",
                "Single-Axis Solar Tracker Through a Day", "Thermally Stratified Water Tank",
                "Visible and Infrared Spectral Split", "Smart Meter with Two Time Windows",
                "Stratified Thermal Water Tank", "Coal Cart in the Mine", "Hot Spring Monkeys", "Red Petrol Can",
                "Green Leaf Power Plug", "Hydro Dam in the Canyon", "Geothermal Turtle", "Tidal Turbine and a Seal",
                "Solar Kettle Camp Breakfast", "Oil Pump", "Electric Pylon",
                "Linear Fresnel Mirrors and Common Receiver", "Production and Demand Peak Chart",
                "Lemon Battery Experiment", "Old Oil Lamp by a Window", "Blue Gas Burner Ring",
                "Recharging Sleepy Phone", "Dynamite Box and Plunger", "Sleepy Cat on a Router",
                "Peat Digger and a Donkey", "Snowman Needs a Cooler", "Owl Checks the Meter",
                "Cabin with a Smoking Stove", "Charging Station", "Wind Farm", "Thermal Storage Oven Bricks",
                "House with a Solar Roof", "Electric Car on Charge", "Tesla Coil Sparks", "Oil Rig in Rough Seas",
                "Firefly Lantern in a Jar", "Kettle Steam Spins a Fan", "Nuclear Fusion Doughnut",
                "Toaster Power Lift Off", "Wave Pool Generator Ducks", "Hydro Dam", "Electric Meter",
                "Plug Meets Socket", "Static Hair-Raising Ball", "Banana Runner Boost", "Charging Up a Superhero",
                "Battery Birthday Cake", "Hand Crank Flashlight", "Campfire Popcorn Pop", "Nuclear Plant", "Solar Farm",
                "Dripping Candle", "City Lights at Night", "Solar Oven Baking Cookies", "Lightning in a Bottle",
                "Red Hot Electric Heater", "Plug Snake Charmer", "Octopus Plug Overload", "Generator", "Power Bank",
                "Flywheel Storage Module", "Three Cheerful Batteries", "Red Horseshoe Magnet",
                "Power Station Control Board", "Potato Clock Experiment", "Lighthouse Run by the Waves",
                "Gas Lamp Street at Dusk", "Nuclear Glow Goldfish", "Geothermal Plant", "Glowing Idea Bulb",
                "Turbines in a Tulip Field", "Sun in Sunglasses", "Steam Turbine Dragon", "Solar Umbrella Beach Nap",
                "Robot Plugs Itself In", "Tidal Turbine", "Transformer", "Cat on a Warm Radiator",
                "Wood Stove on a Snowy Day", "Prairie Wind Pump", "Switch Flipped to On", "Energy Saving Bulb Ghost",
                "Green City on a Battery", "Firewood Stack and a Robin", "Wave Energy", "Corn Turned into Fuel",
                "Bike Powered Blender", "Lava Lamp Reactor Core", "Wind-Up Key Cat", "Fizzy Energy Drink Can",
                "Windmill Blade on a Truck", "Coal Plant", "Water Wheel", "Volcano with a Socket", "Gas Station",
                "Biogas", "Power Grid" }));
            LevelRepository repo = Repo();
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("energy", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // 48 x 48, every cell filled: the sky over grass
                // (the wind turbine's hills cover it all), the oil pump's desert sand or the sea of the waves and the
                // tidal turbine.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette, Does.Contain("#9fd4f5"), e.LevelId + ": the sky");
                string ground = e.LevelId == "energy-oil-pump" ? "#e0c07a" : e.LevelId == "energy-wave-energy" || e.LevelId == "energy-tidal-turbine" ? "#2f6fd1" : e.LevelId == "energy-wind-turbine" ? "#4c9a3e" :
                    e.LevelId == "energy-electric-pylon" || e.LevelId == "energy-charging-station" || e.LevelId == "energy-biogas" ? "#86bf5a" : "#5aa64a";
                Assert.That(level.Picture.Palette, Does.Contain(ground), e.LevelId + ": its ground");
                Assert.That(level.Picture.Palette.Length, Is.InRange(4, 12));
            }
        }

        [Test]
        public void TheBuildingsAreLevelsFromTheIglooToTheStadium()
        {
            LevelPack pack = StarterPack.ReadBuildings();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.BuildingIds));
            ThemeDefinition buildings = Themes().Find("buildings");
            Assert.That(buildings.Name, Is.EqualTo("Buildings"));
            Assert.That(buildings.LevelIds, Is.EqualTo(StarterPack.BuildingIds), "the theme is the 200, the igloo first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "energy").Skip(1).First(), Is.EqualTo("buildings"), "on the shelf, after Energy");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EqualTo(new[] { "Igloo",
                "Coastal Lifeguard Station Balcony", "Gymnasium with Four Asymmetrical Porticos",
                "Canal Footbridge Watch Post", "Raised Floodplain Clinic", "Ceramics Workshop with Three Roofs",
                "Mountain Shelter Chimneys", "Retracting Market Stall", "Northlight Exhibition Window",
                "Sewing Workshop Drying Frame", "Row of Beach Huts", "Twin Minarets at Sunset", "Wooden Stave Church",
                "Haystack Barn and a Rooster", "Chinatown Gate Lanterns", "Ant Hill Apartments",
                "Mirror Skyscraper Birds", "Tent", "Bungalow", "Lantern Greenhouse", "Covered Market Passage",
                "Canal House", "Coastal Hangar", "Ice-Rink Dome", "Water Tower", "Arched Bank Facade",
                "Timber Opera House", "Public Bath Domes", "Alpine A-Frame Shelter", "Terraced Fish Market",
                "Coastal Weather Station", "Fire Lookout Hut", "Grain Silos", "Old River Customs House",
                "Arcaded Bakery Building", "North-Light Brick Art Studio", "Aviary Facade with Colorful Bays",
                "Mountain Observatory Rotating Dome", "Earth-Covered Cellar Entrance",
                "Urban Pumping Station and Tubes", "Indoor Riding Arena Opening Facade",
                "Fruit Workshop with Roof Drying Racks", "Corner Civil Wedding Hall", "Hillside Music Rehearsal Room",
                "Plant Nursery Store with a Leaf Canopy", "Outdoor Cinema Ticket Kiosk", "Striped-Brick Public Laundry",
                "Olive Mill with Glazed Well Courtyard", "Greenhouse Cafe with a Curved Roof",
                "Floating Water Gauge House", "Stepped Mountain Visitor Centre", "Open Coastal Reading Pavilion",
                "Coastal Fishing Huts in Long Arches", "Historic Dovecote and Rock Courtyard",
                "Courtyard House with a Windcatcher", "City Garden Honey House Canopy",
                "Outdoor Pool Office with a Facade Clock", "School Kitchen Greenhouse and Rain Tank",
                "Historic Fish Auction Hall and Awning", "Trail Shelter Between Two Slopes",
                "Communal Bread Oven Built Into a Wall", "Citrus Packing Building with Opening Sun Windows",
                "Icelandic Turf House on a Slope", "Wetland Center and Glass Observation Cube",
                "Neighborhood Workshops with Colored Awnings", "Seafront Pavilion with Fan-Shaped Eaves",
                "Textile Mill with Red Sawtooth Roof", "Student Residence around an Oval Courtyard",
                "Adobe Guesthouse with Vent Tower", "Sloped City Greenhouse and Open Court",
                "Harbor Customs House and Stacked Arches", "Tobacco Barn with Square Vents",
                "Small Observatory with Dome Slit", "Laundry with Two North Rooflights",
                "Corner Post Office with Curved Entrance", "Listing Booth and Blue Eave",
                "Paper Store with Four Roof Vents", "Covered Market with Four Glazed Arches",
                "Photo Studio Northlight Roof", "Wave-Roof Shelter", "City Archive Air Gallery",
                "Lakeside Tea Room on Piles", "Nursery Sunroom Courtyard", "Bike Rental Twin Windows",
                "Neighborhood Parcel Lockers", "Guesthouse Curved Balcony", "Bakery Dough Door",
                "Coastal Lookout Louvres", "Milk Collection Station", "Snow Station Double Entry",
                "Split-Level Hillside Apiary", "Pond Station Gauge Window", "Winter Bench Wind Screen",
                "Leaning Marble Tower", "Bamboo Hut over the Lagoon", "Town Hall Clock Tower",
                "Windmill Bakery at Sunrise", "Canal Houses in a Row", "Jungle Ruin Elevator", "Ferris Wheel Hotel",
                "Blue-Shuttered Cave House", "Snowy Village Church", "Log Cabin", "Barn", "Striped-Facade City Hall",
                "Low-Slit Bird Hide with External Stair", "Rural Dispensary Rain Eave", "Long-Haired Maiden Tower",
                "Toadstool Cottage", "Snow-Covered Chalet", "Glass Tower with Clouds", "Birdhouse on a Branch",
                "Skyscraper Giraffe Peek", "Japanese Castle in Blossom", "Apartment Cats at Dusk",
                "Hobby Shed with a Rocket", "Lighthouse", "Apartment Block", "Library Reading Room",
                "Colorful Station Facade", "Dormitory with Crossing Staircases", "Toy Shop with a Teddy",
                "Blue Lamp Police Station", "Teapot-Shaped Tea House", "Cat in a Ground-Floor Window",
                "Rainbow Stairs to a Door", "Glass Greenhouse at Dawn", "Castle Gate Drawbridge",
                "Aquarium Tunnel Visitors", "Cupcake Bakery Rooftop", "Factory Loft with a Garden",
                "Dog Grooming Salon", "Windmill", "Clinic", "Round-Roof Fishing Cooperative", "Old Picture Palace",
                "Desert Palace, Gold Domes", "Saucer-Top Observation Tower", "Garage with an Open Door",
                "Fire Station with a Pole", "Ballet Theatre at Night", "Circus Big Top from Above",
                "Hot Dog Shaped Snack Stand", "Pineapple Smoothie Bar", "Village Well and Cottage", "Museum",
                "Greenhouse", "Gingerbread House", "Round Door in a Grassy Hill", "Brick Row House in Autumn",
                "Space Needle Snow Globe", "Clocktower Stork Nest", "Floating Market Stilt House",
                "Recycled Bottle House", "Skyscraper", "Library", "Little Pizzeria", "Candy Store with a Lollipop",
                "Cheerful Houseboat", "Lifeguard Tower at Noon", "Pet Shop Window Puppies", "Mail Office with a Pigeon",
                "Bus Shelter in the Rain", "Ruined Abbey and Ravens", "Parking Garage Spiral", "Schoolhouse",
                "Thatched Cottage", "White House with a Blue Dome", "Upside-Down House", "Balcony Full of Geraniums",
                "Igloo Village with a Dog", "Grand Library Steps", "Gas Station at the Crossroad",
                "Crooked Wizard Tower", "Treehouse", "Tiny House on Wheels", "Museum with a Dino Banner",
                "Under Construction Giraffe", "Row of Silos and a Tractor", "Train Station", "Fire Station",
                "Dog in a Red Kennel", "Barbershop on Main Street", "Sunken Temple Courtyard", "Dollhouse Cutaway",
                "Swimming Pool on a Rooftop", "Castle", "Corner Cafe", "Flower Shop Window", "Nursery Rhyme Shoe House",
                "Lighthouse Keeper Cottage", "Observatory under the Comet", "Workshop", "Shopping Mall",
                "Cosy Bookshop", "Ski Lodge Cable Station", "Pagoda", "Treehouse with a Rope Ladder",
                "Suspension Bridge", "Stadium" }));
            // None of them is a Halloween, Clocks, Geometry or Amusement Park level (the haunted house, the clock tower,
            // the pyramid, the circus tent).
            var others = new[] { "halloween", "clocks", "geometry", "amusement-park" }.SelectMany(t => Themes().Find(t).LevelIds).Select(id => Repo().Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            LevelRepository repo = Repo();
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("buildings", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // 48 x 48, every cell filled: the sky over grass,
                // the igloo's snow or the sea under the lighthouse and the bridge.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette, Does.Contain("#9fd4f5"), e.LevelId + ": the sky");
                string ground = e.LevelId == "building-igloo" ? "#c9d9ee" : e.LevelId == "building-lighthouse" || e.LevelId == "building-suspension-bridge" ? "#2f6fd1" : "#5aa64a";
                Assert.That(level.Picture.Palette, Does.Contain(ground), e.LevelId + ": its ground");
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 11));
            }
        }

        [Test]
        public void TheRetroThingsAreLevelsFromTheFloppyDiskToTheJukebox()
        {
            LevelPack pack = StarterPack.ReadRetro();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.RetroIds));
            ThemeDefinition retro = Themes().Find("retro");
            Assert.That(retro.Name, Is.EqualTo("Retro"));
            Assert.That(retro.LevelIds, Is.EqualTo(StarterPack.RetroIds), "the theme is the 200, the floppy disk first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "buildings").Skip(1).First(), Is.EqualTo("retro"), "on the shelf, after Buildings");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EqualTo(new[] { "Floppy Disk", "Fold-Out Film Viewer",
                "Portable Darkroom Photo Enlarger", "Hand-Crank Mimeograph and Ink Tray",
                "Acetate Slide Case with Hinged Glass", "Two-Color Knitting Row Counter",
                "Paper Tape Reader and Twin Spools", "Modular Player with Cassette Spring Lid",
                "Typewriter Eraser and Brush", "Microfilm Reader and Spool", "Slide Box Numbered Frames",
                "Ticket Punch Long Stop Slot", "Penny-Farthing Gentleman", "Three-Stripe Rocket Pop",
                "Seventies Rainbow Stripes", "Hula Hoop Girl", "Groovy Flower Curtains", "Dance Floor Lights",
                "Retro Ray Cat Poster", "Old Map and a Motorbike", "Cassette Tape", "Video Cassette",
                "Stereo Cartridge", "Mechanical Lever Calculator", "Hand-Crank Film Projector", "Vintage Picnic Radio",
                "Square Pixel Watch Game", "Wooden Slide Rule", "Telephone Index Box", "Chrome-Lever Kitchen Scale",
                "Folding Desktop Stereoscope", "Dashboard Rolling Road Map Reader",
                "Number-Lift Mechanical Desk Calendar", "Box Camera with Side Mirror",
                "Squeeze-Action Mechanical Flashlight", "Glowing Tube VU Meter", "Four-Face Photo Flashcube",
                "Mechanical Camera Self-Timer", "Vintage Hose Dryer Bonnet", "One-Eye Card Viewer with Side Lid",
                "Mechanical Chain Money Counter", "Fuel Pump with Rotating Number Drums",
                "Electric Typewriter's Replaceable Typeball", "Stereo Slide Viewer with Two Lenses",
                "Three-Color CRT Monitor Cutaway", "Tram Ticket Punch Nose", "Mechanical Timetable Station Window",
                "Super Eight Camera and Leather Case", "Shortwave Receiver with Accordion Antenna",
                "Pocket Television with a Brightness Slider", "Mechanical Page Number Stamp",
                "Hand-Crank Payroll Slip Printer", "Pocket Compass with Folding Sight", "Green VFD Pocket Calculator",
                "Moving Tape Timer and Sliding Needle", "Green Portable Word Processor",
                "Slide Viewer and Translucent Film", "Analog Detector Gauge with Needle",
                "Embossing Label Maker and Tape", "Electronic Chessboard and Four Move Lights",
                "Magnetic Tape Splicing Block", "Film Negative Frame and Two Clips", "Hand-Crank Duplicator",
                "Slide Projector with Angled Slot", "Hand Stitch Counter with Perforated Rolls",
                "Wind-Up Kitchen Timer and Front Dial", "Mechanical Nameplate with Five Keys",
                "Vending Machine and Two Button Rows", "Portable Chess Clock with Two Plungers",
                "Vintage TV channel dial", "Film camera rewind strip", "Travel Radio with Compass",
                "Portable typography wheel", "Tape calculator hinged cover", "Binocular large focus wheel",
                "Vintage shutter arrow switch", "Film Projector Sprocket", "Pocket Radio Battery Spring",
                "Wind-Up Clock Key Wing", "Pivoting Tube Thermometer", "Wall Intercom Grille",
                "Rotary Phone Number Ring", "Pocket Abacus Edge Marks", "Desk Fan Direction Key", "Peace and Daisies",
                "Crooner at a Chrome Mic", "Disco Dancer in Flares", "Brass-Horn Gramophone", "Wavy Lava Blob Poster",
                "Soda Fountain Jerk", "Polka Dot Dress Form", "Sputnik Lamp Living Room", "Lunar Landing on TV",
                "Roll-Up Window Beagle", "Sock Hop Saddle Shoes", "Lava Lamp", "Beeper", "Portable Writing Tablet",
                "Vinyl Brush and Felt Mat", "Pushbutton Light Meter", "Flexible Vinyl Single",
                "Tube Radio Mirrored Channel Scale", "Mechanical Taximeter with Three Drums", "Four-Digit Water Meter",
                "Vertical Cassette Deck", "Two-Straw Milkshake", "Neon Sunset Highway", "Flame-Painted Hot Rod",
                "Boombox on a Shoulder", "Yo-Yo Champion", "Record Player Turtle", "Glow Stick Bears",
                "Checkerboard Skate Shoe", "Whistling Kettle Fifties", "Silent Film Hat and Cane", "Rotary Phone",
                "Game Cartridge", "Portable CD Player", "Melodic Wall Doorbell", "White Roller Skate",
                "Two-Button Game Pad", "Diner Counter Stools", "Pinball Flippers and Bumpers",
                "Jukebox Glowing at Night", "Hippie Cat with Round Shades", "Cruising Car at the Beach",
                "Cowgirl Pin-Up Sign", "Zoetrope Running Horse", "Film Camera", "Virtual Pet",
                "Pocket Handheld Console", "Analog Audio Mixer", "Pocket Dictionary and Side Cartridge",
                "Pixel Alien Attack", "Cat-Eye Sunglasses", "Tin Toy Ray Gun", "Comic Book Pow", "Starburst Wall Clock",
                "Typewriter with a Daisy", "Box Camera and a Snapshot", "Trolley Diner Burger", "Bowling Alley Strike",
                "Accordion Polka Poster", "Retro TV", "Disco Ball", "Fabric-Covered Wire Recorder",
                "Drive-In Movie Night", "Twisty Colour Cube", "Dial Radio on a Shelf", "Kitchen Wall Cuckoo Cat",
                "Ice Cream Truck Jingle", "Game Cartridge Blow", "Cocktail Umbrella Coconut", "Joystick",
                "Roller Disco", "Smiley Button Badge", "Television Colour Bars", "Triple Seven Slot Machine",
                "Toy Robot on a Lunch Box", "Mix Tape Ribbon Heart", "Space Hopper Race", "Sunset Strip Motel Sign",
                "Telephone Booth Snow Queue", "Pocket Calculator", "Phone Booth", "Tabletop Token Changer",
                "Bubblegum Ball Machine", "Cardboard 3-D Glasses", "Suitcase Full of Stickers", "Roller Disco Flamingo",
                "Vinyl Record Flying Saucer", "Hot Air Popcorn Cart", "Wood Panel Station Wagon",
                "Matchbox Cars on a Rug", "Typewriter", "Flower Power Camper Van", "Mint Green Scooter",
                "Chrome Toaster Waffles", "Paddle Game in the Dark", "Bell Bottom Jeans on a Line", "Instant Camera",
                "Pinball Machine", "Pink Bedroom Telephone", "Floppy Disk Sandwich", "Brick Cell Phone",
                "TV Dinner Tray", "Record Player", "Antique Coin Ticket Machine", "Neon Diner Sign",
                "Mixtape with a Heart", "Fuzzy Dice on a Mirror", "Viewfinder Slide Reel", "Kids at the Record Shop",
                "Rotary Phone Octopus", "Overhead Projector", "Boombox", "Slide Projector", "Pocket LCD Address Book",
                "Arcade Machine", "Jukebox" }));
            // None of them is a Land Vehicles or Sports level (the skateboard, the roller skate).
            var others = new[] { "land-vehicles", "sports" }.SelectMany(t => Themes().Find(t).LevelIds).Select(id => Repo().Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            LevelRepository repo = Repo();
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("retro", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // 48 x 48, every cell filled: a teal wall (the disco's dark one for the disco ball and the roller disco)
                // over an orange wooden floor (the phone booth's pavement outside).
                bool disco = e.LevelId == "retro-disco-ball" || e.LevelId == "retro-roller-disco";
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette, Does.Contain(disco ? "#2b2350" : "#8fd0c8"), e.LevelId + ": the wall");
                Assert.That(level.Picture.Palette, Does.Contain(e.LevelId == "retro-phone-booth" ? "#9aa1ad" : "#c9773e"), e.LevelId + ": the floor");
                Assert.That(level.Picture.Palette.Length, Is.InRange(6, 12));
            }
        }

        [Test]
        public void TheSpacecraftAreLevelsFromTheCapsuleToTheSpaceDock()
        {
            LevelPack pack = StarterPack.ReadSpacecraft();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.SpacecraftIds));
            ThemeDefinition spacecraft = Themes().Find("spacecraft");
            Assert.That(spacecraft.Name, Is.EqualTo("Spacecraft"));
            Assert.That(spacecraft.LevelIds, Is.EqualTo(StarterPack.SpacecraftIds), "the theme is the 200, the capsule first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "retro").Skip(1).First(), Is.EqualTo("spacecraft"), "on the shelf, after Retro");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EqualTo(new[] { "Capsule", "Sample Return Capsule",
                "Lunar Telescope Carrier Concept", "Gaia Circular Sunshield", "SLIM and Round Lunar Landing Pads",
                "Pioneer Venus Multiprobe and Four Capsules", "Huygens under Its Main Parachute",
                "Solar Orbiter and Heat Shield Apertures", "Lunar Retroreflector with Three Cells",
                "Lander and Dark Rangefinder Face", "Lander Ladder and V Brace", "Probe Telemetry Bay",
                "Lunar rover and antenna yoke", "Optical Hood Light Baffles", "Dust Collector Bracket",
                "Sample Box Colored Seal", "Star Tracker Covers", "Docking Alignment Targets",
                "Satellite Cable Guide Arm", "Cartoon Shuttle Landing", "Space Station over the Earth",
                "Asteroid Digger with a Drill", "Tiny Ship at a Ring World", "Origami Star Cruiser",
                "Astronaut Hammock Nap", "Catapult Launched Capsule", "Red Barn Rocket Launch", "Gas Giant Fuel Scoop",
                "Lunar Lander", "Space Tug", "Lunar Orbit Ring", "Deep-Space Antenna Craft",
                "Gas Giant Atmosphere Probe", "Orbital Maintenance Platform", "Briny-Ice Moon Surface Robot",
                "Solar Probe Heat Shield", "Asteroid-Anchored Sampling Arm", "Orbital Fuel Depot Module",
                "Radar Array Earth Observation Satellite", "Deep-Space Laser Relay",
                "Winged Mars Weather Station Concept", "Stardust Open Aerogel Collector", "Juno Three Solar Panel Arms",
                "Two Separating Observation Spacecraft", "Lander Periscope Camera",
                "Deployable Reflective Membrane Antenna", "Uncrewed Capsule Under Parafoil", "Two Tethered Satellites",
                "Voyager Golden Record Grooves", "Huygens Three Parachute Stages", "MESSENGER at Mercury",
                "Rosetta Carrying Philae", "XMM-Newton Nested Mirror Rings", "Curiosity Mast Twin Lenses",
                "Tiangong Junction and Modules", "Apollo Docking Nose", "NEAR Shoemaker and Eros",
                "New Horizons Dish and Side Power Unit", "Solar Orbiter and Heat Shield Windows",
                "Chang’e 4 Rover Deployment Ramp", "Lunar Reconnaissance Orbiter Side Panel and Dish",
                "Euclid Optical Aperture and Sunshield", "BepiColombo Stacked Orbiters and Transfer Panel",
                "JUICE Radar Boom and Solar Arrays", "LISA Pathfinder and Two Free Masses",
                "TanDEM-X Pair and Shared Radar Swath", "Landsat 8 Long Solar Panel and Scanner",
                "Hayabusa2 and Ryugu Sampling Horn", "GRACE-FO Pair and Ranging Beam",
                "Folding Sunshield with Edge Blocks", "Spacecraft Power Unit with Three Radiator Fins",
                "Spacecraft Magnetometer Boom", "Capsule with Twin Flotation Bags",
                "Microprobe Slot Cover and Solar Panels", "Spacecraft Thermal Blanket Flap",
                "Ion Drive and Two Power Leads", "Micrometeoroid Shield Layers", "Cargo crate grapple ring",
                "Tank Pressure Dials", "Capsule Night Light Panels", "Tapered Satellite Reflectors",
                "Heat shield open tile edge", "Lunar Mapper Twin Covers", "Swiveling probe camera ring",
                "Satellite Battery Drawer", "Capsule Landing Cushion", "Station Window Dual Shutters",
                "Lunar Sample Foam Fit", "Nose-Art Shark Starfighter", "Old Balloon-Tank Moon Rocket",
                "Triple-Booster Heavy Rocket", "Dragonfly-Winged Probe", "Banana Shaped Starship",
                "Shuttle Riding a Jumbo Jet", "Mars Base with a Snowman", "Window Seat over Jupiter",
                "Turtle Shell Star Barge", "Racing Number Seven Rocket", "Space Probe", "Space Taxi",
                "Space Telescope Mirror", "Lunar Polar Landing Base", "Flower Starshade Concept",
                "Cargo Tug with Deployable Radiators", "Sliding Microgravity Sample Cabinet",
                "Spacecraft Star Tracker Baffle", "Hayabusa2 Open Rover Carrier",
                "Pioneer 10 Dish and Long Power Booms", "SOHO with Articulated Solar Panels",
                "Deep Impact Separating Its Science Modules", "Pink Bubble Scooter in Space", "Teapot-Shaped Spaceship",
                "Steampunk Brass Spaceship", "Snail-Shell Explorer Craft", "Steam Locomotive to Saturn",
                "Pirate Galleon in a Nebula", "Blueprint of a Starfighter", "Lava Planet Escape Pod",
                "Meteor Shield Umbrella", "Solar Sail", "Cargo Capsule", "CubeSat", "Rotating Habitat Module",
                "Cassini Dish and Short Antennas", "Saucer Parked in a Cornfield", "Cockpit View of Hyperspace",
                "Night Launch over Palm Trees", "Pilot Penguin in the Cockpit", "Submarine in the Stars",
                "Jellyfish Organic Ship", "Spaceport Departure Gate", "Butterfly Wing Solar Ship",
                "Doughnut Station with a Bite", "Tow Truck of the Galaxy", "Escape Pod", "Orbital Hotel",
                "Mars Rover Takes a Selfie", "Solar Kite Among the Stars", "Generation Ship with a Park",
                "Comet Surfing Cosmonaut", "Twin Sun Desert Landing", "Dock Worker and a Giant Nut",
                "Night Sky Ferry Terminal", "Toy Box Shuttle Launch", "Wormhole Tunnel Racer", "Mars Helicopter",
                "Rocket Booster", "Retro Red Rocket on the Moon", "Space Container Ship", "Paper Model Shuttle Kit",
                "Moon Bus Crossing a Crater", "Hedgehog Satellite", "Koi Fish Star Liner", "Emergency Sneeze in Orbit",
                "Snow Globe Space Colony", "Space Plane", "Lunar Rover", "Inflatable Space Hotel",
                "Robot Arm and Satellite", "Escape from a Dying Star", "Ladybug Space Pod", "Ice Cream Cone Rocket",
                "Asteroid Bus Stop", "Walnut Shell Lifeboat", "Space Elevator Cable Car", "Ground Station",
                "Space Elevator", "Two Capsules Docking", "Ship Inside a Giant Hangar", "Moon Lander Lemonade Stand",
                "Cargo Ship of Pizza Boxes", "Rubber Duck Space Probe", "Cockpit Dashboard Cat", "Space Freighter",
                "Interplanetary Spherical Landing Balloon Concept", "Laser Mining the Blue Comet",
                "Kids Cardboard Spaceship", "Flying Carpet Shuttle", "Packed Rocket Locker", "Ion Drive Probe",
                "Space Ark", "Mission Patch with an Eagle", "Whale-Shaped Cargo Ship", "Space Junk Collector",
                "Crab Claw Salvage Ship", "Rocket Wash Station", "Starfighter", "Golden Lander on Spider Legs",
                "Satellite Repair Walk", "Alien Taxi Cab", "Rocket Garden at Sunset", "Countdown Clock and Rocket",
                "Mars Base", "Bee-Striped Patrol Ship", "Mothership Beam over a City", "Octopus Pilot Joystick",
                "Asteroid Miner", "Comet Lander", "Launch Pad", "Space Dock" }));
            // None of them is a level of Space (its rocket, UFO, satellite, rover, shuttle, station and telescope),
            // Planets or Aircraft.
            var others = new[] { "space", "planets", "aircraft" }.SelectMany(t => Themes().Find(t).LevelIds).Select(id => Repo().Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            LevelRepository repo = Repo();
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("spacecraft", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // 48 x 48, every cell filled: starry space, over
                // the Moon, Mars or the Earth where a craft lands or lifts off.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette, Does.Contain("#0f1640"), e.LevelId + ": space");
                Assert.That(level.Picture.Palette, Does.Contain("#ffffff"), e.LevelId + ": the stars");
                Assert.That(level.Picture.Palette.Length, Is.InRange(6, 13));
            }
        }

        [Test]
        public void TheArchitectureIsLevelsFromTheObeliskToTheAmphitheater()
        {
            LevelPack pack = StarterPack.ReadArchitecture();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.ArchitectureIds));
            ThemeDefinition architecture = Themes().Find("architecture");
            Assert.That(architecture.Name, Is.EqualTo("Architecture"));
            Assert.That(architecture.LevelIds, Is.EqualTo(StarterPack.ArchitectureIds), "the theme is the 200, the obelisk first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "emojis").Skip(1).First(), Is.EqualTo("architecture"), "on the shelf, after Emojis");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EqualTo(new[] { "Obelisk", "Spire", "Cantilever Staircase",
                "Shell Roof", "Ribbed Dome Crown", "Window Daylight Shelf Section", "Stone Gargoyle Drain Outlet",
                "Dentil Course beneath a Cornice", "Roof Ridge Section", "Curved Bracket and Joists",
                "Arcade Corner Brick Bonds", "Terrace Step Cavity", "Brick Relieving Arch", "Stone Bridge Cutwater",
                "Tapered Stone Hearth Hood", "Iron Lattice Tower at Dusk", "Red Bridge in the Fog",
                "Checkered Hall of Pillars", "Igloo Blocks Going Up", "Aqueduct over the Vineyard",
                "Skylight Ballet Hall", "Stepwell Zigzag Stairs", "Desert Hotel Sand Castle", "Stone Circle",
                "Watchtower", "Pendentive Vault", "Flying Buttress", "Two-Storey Arcade Courtyard",
                "Conical Tomb Cross-Section", "Square-Plan Portico", "Louvered Facade Module", "Muqarnas Niche",
                "Sawtooth Beam Roof", "Timber Lattice Truss", "Perforated Brick Sun Screen", "Freestanding Spiral Ramp",
                "Clerestory Basilica Section", "Double-Skin Facade", "Inverted Foundation Arch Section",
                "Suspended Tensile Membrane", "Timber Centering for a Pointed Arch",
                "Interlocking Reciprocal Timber Beams", "Beam Bearing Corbel", "Separated Blocks at a Seismic Joint",
                "Layered Flexible Base Isolator", "Radial Arch and Keystone", "Alternating Brick and Limestone Courses",
                "Diagonal Timber Floor on Joists", "Shadow Joint Between Metal and Stone",
                "Corner Window in a Cantilever", "King-Post Roof Truss", "Cistern Column Bases Above Water",
                "Concealed Roof Valley Gutter", "Gridshell Corner Force Lines",
                "Flat Masonry Arch with Fanned Voussoirs", "Curved Herringbone Brick Wall",
                "Segmental Arch and Unequal Upper Piers", "Masonry Relieving Arch above a Flat Lintel",
                "Alternating Courses of a Corbelled Dome", "Exposed Timber Wall Tenon Joint",
                "Corner Squinches to an Octagonal Drum", "Split Stair Shared Landing",
                "Stone Baluster Drip Edge Profile", "Low Arch with Herringbone Brickwork",
                "Turning Stair with Fan Treads", "Butterfly Roof with an Internal Gutter",
                "Folding Timber Scissor Frame", "Muqarnas Under a Porch Niche", "Semicircular Apse and Two Windows",
                "Three-Hinged Timber Arch", "Arch Impost Block and Stone Jamb", "Plaza Slopes and a Linear Drain",
                "Relieving Arch Behind a Broad Arch", "Inverted T Stair Plan around a Courtyard",
                "Roof Ribs and Sloping Piers", "Rear X Braces and Two Floor Lines",
                "Cable Canopy with Empty Guide Ring", "Rotating Shade Louver End Profile", "Tudor Arch over a Window",
                "Pediment and Two Unequal Blind Niches", "Pentagonal Stone Inlay and Center Stone",
                "Opposed barrel vault section", "Sloped sill and drip groove", "Wide Window Stone Lintel",
                "Toothed stone corner bond", "Hip Roof Timber Frame", "Three-Tier Stone Arcade", "Hidden Stone Cramp",
                "Timber Capital Dovetail", "Suspension Deck Truss Voids", "Rain Niche and Watercourse",
                "Great Wall over Green Hills", "Rose City Cliff Facade", "Art Deco Skyscraper Crown",
                "Half-Timbered Gable", "Open-Air Theatre by the Sea", "Log Cabin Joinery", "Rope Bridge Towers",
                "Sliding Paper Doors", "Drawing Compass and an Arch", "Cable Bridge Cats", "Cliff Monastery Basket",
                "Colonnade", "Rotunda", "Fluted Column Order", "Groin Vault", "Two-Story Courtyard Light Well",
                "Zigzag Folded Concrete Plate Roof", "Colored Rammed-Earth Wall Layers",
                "Overlapping Canopy Roof Tiles", "Carved stone diamond screen", "Ogee Arches on Slim Piers",
                "Double-Shell Dome on Piers", "White Marble Mausoleum", "Concert Hall of White Shells",
                "Twin-Tower Drawbridge", "Red and White Arches", "Cat Asleep on a Capital", "Sunrise Stone Circle",
                "Escalator in a Glass Atrium", "Brutalist Tower with Ivy", "Ancient Harbor Lighthouse", "Step Pyramid",
                "Minaret", "Freestanding Hyperbolic Paraboloid Roof", "Sphinx and a Pyramid",
                "Sunbeam through an Oculus", "Glass Pyramid at Night", "Mosaic Dome from Below",
                "Colosseum Kitten Gladiator", "Mushroom Shaped Opera House", "Cairn and Stone Cottage",
                "Tree Growing Through a House", "Ziggurat Garden Steps", "Triumphal Arch", "Stone Bridge",
                "Red Shrine Gate in the Sea", "Scrolled Column Capital", "Split Temple Gate",
                "House Model on Blue Plans", "Zigzag Pleated Opera Roof", "Greek Key Courtyard Cat",
                "Round Window Seat", "Model Maker and a Tiny City", "Winter Palace Ballroom",
                "Cantilever House Waterfall", "Snail Shell Spiral Library", "Aqueduct", "Coffered Ceiling",
                "Courtyard and Blue Fountain", "Hanging Gardens Terrace", "Covered Bridge over a Creek",
                "Seven-Storey Red Pagoda Gate", "Spiral Minaret", "Mud Mosque at Noon", "Parasol Pine Roman Villa",
                "Tensile Tent Pavilion", "Stilt House", "Drawbridge", "Tall Steel Gateway Arch", "White Spiral Museum",
                "Bauhaus Shapes Facade", "Beehive Trulli Houses", "Snowy Onion Domes", "Triumphal Arch Fireworks",
                "Greek Temple", "Castle Keep", "Spiral Stairs from Above", "Turquoise Tiled Portal",
                "Parliament Clock at Dusk", "Caryatid Porch Maidens", "Toy Brick Bridge", "Keystone Falls into Place",
                "Bell Tower", "Roman Arena in Ruins", "Round Moon Gate Garden", "Porthole House on Stilts",
                "Glass Bridge over a Gorge", "Rooftop Chimney Village", "Underwater Glass Dome City", "Ziggurat",
                "Stacked Container Homes", "Concrete Honeycomb Flats", "Flying Buttress Cathedral",
                "Gargoyle in the Rain", "Bamboo Scaffold Tower", "Cave Dwelling", "Forum Ruins", "Jungle Step Temple",
                "Sand-Drip Cathedral Spires", "Tower Crane Lifts a Dome", "Zen Pavilion over a Pond",
                "Serenade under a Balcony", "Onion Domes", "Kiva Ladder Village", "Gothic Cathedral",
                "Pagoda in Autumn Maples", "Glass Dome", "Geodesic Dome", "Amphitheater" }));
            // None of them is a level of Buildings (its castle, pagoda, lighthouse, bridge, stadium…), Geometry (its
            // pyramid) or Clocks (its clock tower).
            var others = new[] { "buildings", "geometry", "clocks" }.SelectMany(t => Themes().Find(t).LevelIds).Select(id => Repo().Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            LevelRepository repo = Repo();
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("architecture", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // 48 x 48, every cell filled: a structure under a
                // daytime sky.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette, Does.Contain("#a9d8f5"), e.LevelId + ": the sky");
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 12));
            }
        }

        [Test]
        public void TheToysAreTwentyFourLevelsInAPlayroomByDifficulty()
        {
            LevelPack pack = StarterPack.ReadToys();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.ToyIds));
            ThemeDefinition toys = Themes().Find("toys");
            Assert.That(toys.Name, Is.EqualTo("Toys"));
            Assert.That(toys.LevelIds, Is.EqualTo(StarterPack.ToyIds), "the theme is the two hundred, the easiest first");
            Assert.That(toys.LevelIds.Count, Is.GreaterThan(12), "a theme is not held to twelve levels");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "architecture").Skip(1).First(), Is.EqualTo("toys"), "on the shelf, after Architecture");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EquivalentTo(new[] { "Building Blocks", "Spinning Top",
                "Toy Duck", "Toy Drum", "Rocking Horse", "Toy Train", "Jack-in-the-Box", "Rag Doll", "Toy Sailboat",
                "Pull-Along Dog", "Stacking Rings", "Hobby Horse", "Wind-Up Mouse", "Kaleidoscope", "Marbles",
                "Bouncy Ball", "Shape Sorter", "Toy Xylophone", "Dollhouse", "Toy Soldier", "Pinwheel", "Puzzle Cube",
                "Plush Bunny", "Sand Bucket", "Balance Tower", "String Bear Puppet", "Marble Run",
                "Magnetic Drawing Board", "Wooden Train Bridge", "Wooden Gliding Game", "Rope Step Toy",
                "Overhead Ring Toss", "Funhouse Mirror Robot Toy", "Cardboard Puppet Theatre", "Sticky Stretch Hand",
                "Opening Clothespin Puppet", "Hula Hoop", "Cloth Button Finger Puppets", "Water Ring Toss Toy",
                "Yo-Yo String Pattern", "Mini Sandbox Digger Toy", "Hopscotch Marker and Cloth Bag",
                "Folding Caterpillar Ball Toy", "Magnifying Color Disc Toy", "Foot-Pumped Foam Rocket Toy",
                "Spring Echo Toy Microphone", "Balanced Hanging Bird Figure", "Rubber-Driven Helicopter Disc Toy",
                "Interlocking Gear Drawing Toy", "Push-Up String Giraffe Toy", "Air-Blown Table Football",
                "Wind-Up Spider Toy", "Ball-Sorting Ramp Toy Truck", "Wooden Sound Activity Board",
                "Two-Arrow Pattern Wheel", "Fizzing Floating Bath Capsule", "Pull-String Crab Claw Toy",
                "Beanbags Bouncing on Stretched Cloth", "Two-Piece Wooden Toy Flute",
                "Spinning Balance Fork with Balls", "Opening Water Wheel Toy", "Press-Open Wooden Flower Toy",
                "Magnetic Hourglass Grain Pile", "Cloth Book with Fruit Pockets", "Wooden Magnetic Ball Maze",
                "Squeeze Dinosaur with Inflating Cheeks", "Bead Snake around a Post", "Stacked Wooden Star Plates",
                "Wind-Up Bee with Two Wooden Jaws", "Jointed Rod Dancing Puppet",
                "Rolling Paper Flower with Three Wheels", "Pocket Toy with Sliding Pattern Discs",
                "Rolling Wood Caterpillar and Bell", "Striped Table Game with a Paper Bird",
                "Bath Toy with Waterwheel and Three Gears", "Children’s Weaving Frame and Loose Strips",
                "Wooden Balance Toy on Two Rings", "Toy Dragon Eggs in Sun and Shade",
                "Toy Camera and Pressable Ring", "Push Frog and Arm-Lifting Cam",
                "Clear Spiral Tunnel and Large Marble", "Spinning Snow Chamber Toy", "Spring Ball and Upper Ring",
                "Toy Stage and Three Shadow Discs", "Marble Drum with Color Window", "Cloth Cube and Button Sleeves",
                "Toy Bench with Rising Wooden Beads", "Rubber-Band Paddle Toy", "Toy Wagon with Two Sliding Doors",
                "Bent Wire Balance Ring", "Laced Matching Pawns in a Short Tube",
                "Cardboard Flashlight and Shadow Disks", "Foam Step Tower and Doorway", "Jointed Wooden Pull Snake",
                "Rope bridge sliding pawns", "Striped Puppet Pocket", "Wooden Toy Helicopter",
                "Ostrich Puppet Lift Spool", "Cloth Book Hidden Rocket", "Steerable Trailer Hitch Ring",
                "Three-Face Star Puzzle Cube", "Toy push pin tipping a disc", "Soft Toy Windmill",
                "Toy Castle Drawbridge", "Toy Rescue Ship", "Snap Balance Toy Rings", "Cardboard Binoculars",
                "Sand gear toy central crank", "Block Greenhouse Two Props", "Wooden Rotary Maze Discs",
                "Cardboard Ship Fold Door", "Threading Toy Back Row", "Balance Bird Weighted Wings",
                "Mini Train Tail Light",
                "Teddy Tea Party", "Slinky Walking Downstairs", "Neon Water Blaster", "Remote Control Monster Truck",
                "Rolling Toy Telephone", "Soap Bubble Wand", "Arcade Claw Machine", "Little Yellow Toy Crane",
                "Clay Dough Creatures", "Toy Cash Register", "Pair of Walkie-Talkies", "Gumball Machine",
                "Plush Purple Octopus", "Patchwork Elephant Plush", "Wooden Sword and Shield", "Roly-Poly Bell Clown",
                "Kid in a Ball Pit", "Alphabet Block Tower", "Ride-On Red Racer", "Ark with Toy Animals",
                "Tin Rocket on Wheels", "Fortune-Telling Magic Ball", "Parachute Man Toy", "Toy Garage with a Ramp",
                "Bucket of Building Bricks", "Dart Blaster and Cans", "Dinosaur Bath Squirter", "Wooden Toy Sheriff",
                "Ant Farm Window", "Sock Monkey", "Foam Dinosaur Puzzle Mat", "Paper Airplane Squadron",
                "Robot Dog Toy on a Key", "Bowling Set of Penguins", "Toy Castle Knight and Horse",
                "Plastic Snake in a Nut Can",
                "Jack in the Box Frog", "Wooden Train on a Loop", "Rocking Horse by the Fire", "Spinning Top Stripes",
                "Marble Run Maze", "Puppet Theatre Show", "Yellow Duck Pull Toy", "Stacking Rings Giraffe",
                "Kite Shop Dragon", "Toy Piano Recital Mouse", "Foam Glider over the Yard", "Shape Sorter Cube",
                "Water Bath Tugboat", "Ragdoll with Button Eyes", "Race Track with a Loop", "Finger Puppet Hand",
                "Walking Wooden Duck Family", "Bubble Machine Party", "Domino Spiral Falling", "Toy Soldier Drummer",
                "Plush Shark Cuddle", "Robot Arm Toy Grabs Candy", "Felt Food Picnic", "Hobby Horse Race",
                "Nesting Dolls on a Shelf", "Tin Drum and Trumpet", "Magnetic Drawing Board Cat",
                "Build a Snowman Plush Kit", "Mini Skateboard Ramp", "Parrot Hand Puppet", "Cardboard Box Castle",
                "Trampoline Teddy Bounce", "Crayon Box Kids", "Helicopter on a String", "Kitten in a Toy Basket",
                "Dominoes and a Little Dog", "Lunar Rover Toy Set", "Balance Bike Beagle", "Sand Bucket and Molds",
                "Paper Doll Chain", "Snap Together Dino Skeleton", "Musical Merry Ponies", "Glow in the Dark Stars",
                "Wind-Up Chattering Teeth", "Plush Cactus in a Pot", "Bath Crayon Whale", "Builder Kit Ferris Wheel",
                "Slingshot and Paper Targets", "Spring Snake Surprise Gift", "Marching Penguin Slide Toy" }));
            // None of them is a level of another theme (the emojis' teddy bear, kite, yo-yo and nesting dolls, Robots'
            // wind-up robot, Amusement Park's carousel horse, the first levels' rubber duck…): every level name is its own.
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "toys").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("toys", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // 48 x 48, every cell filled: a toy in a
                // playroom, a cream wall over a wooden floor.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette, Does.Contain("#fbe7c6"), e.LevelId + ": the wall");
                Assert.That(level.Picture.Palette, Does.Contain("#c98b52"), e.LevelId + ": the floor");
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 14));
            }
        }

        [Test]
        public void TheCommunicationIsTwentyFourWaysOfSendingAMessageByDifficulty()
        {
            LevelPack pack = StarterPack.ReadCommunication();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.CommunicationIds));
            ThemeDefinition communication = Themes().Find("communication");
            Assert.That(communication.Name, Is.EqualTo("Communication"));
            Assert.That(communication.LevelIds, Is.EqualTo(StarterPack.CommunicationIds), "the theme is the two hundred, the easiest first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "toys").Skip(1).First(), Is.EqualTo("communication"), "on the shelf, after Toys");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EquivalentTo(new[] { "Tin Can Phone", "Smoke Signal",
                "Carrier Pigeon", "Signal Flags", "Telegraph Key", "Signal Lamp", "Walkie-Talkie", "Smartphone",
                "Smartwatch", "Ham Radio", "Switchboard", "Payphone", "Cordless Phone", "Satellite Dish",
                "Radio Tower", "Webcam", "Headset", "Intercom", "Message in a Bottle", "Flip Phone",
                "Answering Machine", "Wi-Fi Router", "Talking Drum", "Baby Monitor", "Morse Light Board",
                "Pneumatic Mail Tube", "Digital Call Panel", "Underwater Signal Buoy", "Semaphore Signal Tower",
                "Relay Station", "Electronic Message Board", "Satellite Earth Station", "Theatre Headset Line",
                "Fiber Light Signal Map", "Carbon Microphone Section", "Magneto Wall Telephone",
                "Accessible Communication Tablet", "Lighthouse Flash Pattern", "Punched Telegraph Tape",
                "Conference Speaker Station", "Sign Language Video Call Screen", "Portable Live Caption Display",
                "Transit Stop Announcement Speaker", "Stage Cue Light Panel", "Rising-Arm Railway Semaphore",
                "Tactile Braille Direction Strip", "Bridge Speaking Tube", "Call-Code Desk Printer",
                "Foldable Rescue Ground Marker", "Vibrating Stage Rhythm Wristband", "Stadium Horn Megaphone",
                "Folding Lifeguard Colour Board", "Pull-Cord Desk Chime", "Picture Choice Wheel",
                "Parabolic Whisper Dishes at a Bench", "Bilingual Queue Number Display",
                "Removable Bus Stop Change Card", "Interpreter Receiver Language Dial",
                "Analog Call Center Note Drum", "Two-Texture Cane Route in a Park", "Underwater Hand Signal Card",
                "Exhibit Induction Loop Section", "Tactile and Written Park Map", "Handheld Dictation Unit",
                "Rail Depot Telephone and Call Crank", "Red Glass On-Air News Panel",
                "Silent Dance Rehearsal with Light Marks", "Colored Cycling Lap Cards",
                "Hotel Drop-Shutter Signal Row", "Playground Speaking Tube", "Seat Caption Display in a Cinema",
                "Rural Mailbox with Raised Red Flag", "Hand-Rolled Bus Destination Blind",
                "Accessible Voice and Light Call Buttons", "Coastal Signal Flags in Two Directions",
                "Postal Money Order and Tear-Off Edge", "Hand Signal Seen from a Crane Cab",
                "Video Call and Muted Speaker Box", "Four-State Call Tower", "Waveform and Aligned Transcript",
                "Bike Courier and Document Satchel", "Telephone Panel with Two Connected Jacks",
                "Noticeboard Photo and Caption Clips", "Open Palm Greeting and Motion Marks",
                "Wired Desk Bell and Call Plate", "Semaphore Training Card with Two Poses",
                "Village Speaking Tube and Recessed Mouthpiece", "Message Counter and Sliding Direction Strips",
                "Apartment Buzzer and Nameplates", "Silent Notification Hand and Direction Arrow",
                "Wall Intercom and Conduit", "Answering Machine and Empty Cassette Bay",
                "Wind and Signal Pennant Frame", "Wired Stage Talkback Handset", "Mailbox Raised Flag Signal",
                "Paired Envelope Stamp Halves", "Outdoor Podium Question Lamp", "Right-Angle Mast Pennant",
                "Emergency phone sonic rings", "Folded Calendar Alarm", "Radio Club Mic Clip",
                "Meeting Room Status Disc", "Mechanical call board slider", "Heavy Envelope Mail Slot",
                "Backstage speaking tube", "Sign language hand shapes", "Hallway Two-Room Flip Card",
                "Phone Desk Lit Note Cover", "Carbonless Copy Perforation", "Magnetic Turn-Taking Tower",
                "Emergency Call Canopy Ear", "Raised Dot Door Sign Rows", "Courier Belt Pouch",
                "Whisper Pipe Two Mouthpieces",
                "Love Letter with a Wax Seal", "Two Talking Speech Bubbles", "Red Megaphone Shout",
                "Parrot Repeating Hello", "Whispering a Secret", "Little Mail Truck", "Red Pillar Post Box",
                "Extra Extra Newspaper", "Envelope with Wings", "Happy, Sad and Angry Faces", "Wall of Picture Writing",
                "Neon Open Sign", "Chat on a Phone Screen", "Quill Writing on a Scroll", "Beach Postcard with a Stamp",
                "Radio Host in Headphones", "Dancing Honeybee", "Wolf Howling at the Moon", "Dolphin Sonar Chat",
                "Sailing Ship Postage Stamp", "Paper Plane Note", "Town Crier with a Bell", "I Love You Hand Sign",
                "Signal Flare over a Raft", "Cat on a Video Call", "Big Blue Hashtag", "Golden At Sign",
                "Question Meets Exclamation", "Studio Microphone Close-Up", "Owl with a Letter",
                "Roadside Billboard Burger", "Morse Lamp at a Cabin Window", "Tin Megaphone Cheerleader",
                "Walking Fingers on a Phone", "Lighthouse Talking to a Ship", "Giant Pencil Signing a Name",
                "Carrier Pigeon over Rooftops", "Tin Can Phone Friends", "Smoke Signals at Sunset",
                "Bottle Note on the Waves", "Old Switchboard Operator", "Radio Dish and Green Aliens",
                "Sheep Passing a Rumor", "Flag Signals on a Ship Deck", "Courier Bike with Parcels",
                "Dog Howls down the Hall", "Braille Alphabet Fingertips", "Fax Machine Spitting Paper",
                "Semaphore Penguins", "Talk Show Sofa", "Carved Tree Heart Initials", "Sky Writing Airplane",
                "Cat and Fish Negotiate", "Phone Booth on a Hilltop", "Sign Language Alphabet", "Book Club Owls",
                "Lunch Bell Ringing", "Running Telegram Boy", "Translator Robot with Flags", "Snail Mail Delivery",
                "Gossiping Garden Flowers", "Cave Painter at Work", "Text Message Fireworks", "Library Shush Mouse",
                "Pen Pals across the Ocean", "Applause Sign On Air", "Elephant Trumpets Hello",
                "Typing Ellipsis Dragon", "Newsboy Cat on a Corner", "Baby Monitor Lullaby", "Ham Radio Hamster",
                "Lantern Code on the Moor", "Alphabet Soup Message", "Surprise Party Whisper", "Whale Song Sheet Music",
                "Post Office Boxes Wall", "Skier Yodels in the Alps", "Classroom Chalk Note", "Jungle Drum Messenger",
                "Lost Kitten Poster", "Parade Banner Ducks", "Doorbell Ding Dong Dog", "Two Kites with Messages",
                "Garden Wall Chat", "Satellite Call from a Desert", "Cheese Moon Mouse Telegraph" }));
            // None of them is a level of another theme (the emojis' telephone, mobile phone, pager, fax machine,
            // satellite antenna and radio, Retro's rotary phone…): every level name is its own.
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "communication").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("communication", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // 48 x 48, every cell filled: a device over a
                // pale blue backdrop, on a desk or on the ground.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette, Does.Contain("#cfe0f0"), e.LevelId + ": the backdrop");
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 14));
            }
        }

        [Test]
        public void TheComputersAreTwentyFourMachinesAndPartsByDifficulty()
        {
            LevelPack pack = StarterPack.ReadComputers();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.ComputerIds));
            ThemeDefinition computers = Themes().Find("computers");
            Assert.That(computers.Name, Is.EqualTo("Computers"));
            Assert.That(computers.LevelIds, Is.EqualTo(StarterPack.ComputerIds), "the theme is the two hundred, the easiest first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "communication").Skip(1).First(), Is.EqualTo("computers"), "on the shelf, after Communication");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EquivalentTo(new[] { "Punch Card", "USB Stick",
                "RAM Stick", "CPU Chip", "Cooling Fan", "Hard Drive", "Solid State Drive", "Graphics Card",
                "Motherboard", "Power Supply", "Computer Case", "Computer Monitor", "Mechanical Keyboard",
                "Graphics Tablet", "Tablet Computer", "E-Reader", "Server Rack", "Mainframe", "Network Switch",
                "Ethernet Cable", "VR Headset", "3D Printer", "Flatbed Scanner", "All-in-One PC",
                "Optical Disc Drive", "Flat Flex Data Cable", "Laptop Hinge Cross-Section", "Magnetic Tape Drive",
                "Graphics Card Fan Array", "Liquid Cooling Loop", "Shortcut Key Panel", "Backup Drive Tower",
                "Uninterruptible Power Unit", "Mini Computer Cluster", "Modular Docking Station",
                "Rotating-Hinge E-Ink Notepad", "Expansion Card Slots and Computer Case", "Portrait Monitor Stand",
                "Keyboard Switch Cross-Section", "Stylus Charging Dock", "Sliding Data Center Drive Tray",
                "Numbered Cable Patch Panel", "Modular CPU Cooling Tower", "KVM Display Switch",
                "Processor Vapor Chamber Layers", "Block-Cursor Terminal", "Optical Mouse Sensor Cutaway",
                "Haptic Surface Pressure Zones", "Curved Screen Audio Controls", "Trackball with Two Large Buttons",
                "Dot Matrix Printer Ribbon Path", "Rotating Digitizer Dial", "Multi-Screen Wall Controller",
                "Rugged Solar Field Terminal", "Side-Hinged Webcam Slider", "Two-Color Video Editing Timeline",
                "Film Negative Rail Scanner", "Thermal Transfer Label Printer Head", "Single-Switch Screen Keyboard",
                "Rotary Encoder Waveform Display", "Keyboard on Cork Underlay", "Dual Keyboard Light Channels",
                "Power and Ready Startup Lamps", "Paired Color Calibration Cards",
                "Magneto-Optical Disk in a Clear Case", "CPU Temperature Dashboard", "Two NVMe Module Edge Lengths",
                "Mini PC under a Sliding Desk", "Pen Display Stand Ratchet", "Touch Display Shortcut Arc",
                "Proof and Print Color Matching", "Six-Key Controller with Scroll Ring", "Under-Desk U Cable Channel",
                "Double-Shot Keycap Cutaway", "RAM Riser with Four Modules", "Mini Computer and Sliding Mesh Filter",
                "Keyboard Matrix Row and Column", "Zoomed Pointer and Three Corner Pixels", "Window Focus Route Map",
                "Monitor Dock with Angled Plugs", "Page Layout and Shared Alignment Guides",
                "Three Process Context-Switch Timeline", "Optical Encoder and Two Reflections",
                "Memory Pages in Three States", "Power Button with Two Alignment Tabs",
                "Laptop Cooling Stand with Two Ducts", "Two-Part Ribbon Cable Connector",
                "Keyboard X-Link Switch Cutaway", "CAD Model and Three Coordinate Axes",
                "Expanded Folder Tree with Two Branches", "Dual Card Reader and Swivel Cover",
                "Magnetic Webcam Privacy Slider", "Pixel Pattern and Compressed Data Strip",
                "Processor Queue and One Core", "Graphics Card Power Diagram", "Two-Color Keyboard Test",
                "Stylus Stand Spare Tip Cap", "Server Rack Support Rails", "Expansion Card Gold Edge",
                "Fan with three frame struts", "Dual Monitor Arm Hinge", "Audio Editor Waveforms",
                "Server Cover and Vents", "Ring Buffer Head and Tail", "Rectangle resize handles",
                "Mouse Lens and Skates", "Drive Drawer Spring Clips", "Webcam Privacy Slider",
                "Tablet Rotating Corner Marks", "Monitor Cable Notch", "Heatsink Fan and Three Fins",
                "File Preview Page Corners", "E-Paper Single Row Inversion", "USB Connector Guide Key",
                "Smiling Laptop", "Giant Arrow Pointer", "Stuffed Yellow Folder", "Recycle Bin of Paper Balls",
                "Ladybug in the Code", "Kitten Asleep on a Keyboard", "Rainbow Gaming Keyboard",
                "Hourglass Wait Cursor", "Pixel Art Editor", "Uploading to the Cloud", "Padlocked Screen",
                "Shield against a Green Virus", "Angle Brackets on a Screen", "Mouse Meets a Computer Mouse",
                "Coffee Spill on a Laptop", "Stack of Pop-Up Windows", "Sad Face Error Screen",
                "Loading Bar Almost Full", "Green Hills Desktop", "Printer with a Rainbow Page",
                "Streamer Desk at Night", "Microchip with a Brain", "New Mail Envelope Icon", "Music Player Equaliser",
                "Chess against the Machine", "Spilling Paint Bucket Tool", "Glowing Power Symbol", "Emoji Keys",
                "Snake Game with an Apple", "Astronaut Cat Wallpaper", "Thumb Drive Key Ring",
                "Robot Vacuum for Data Dust", "Video Game Racing Screen", "Old Computer Full of Flowers",
                "Binary Waterfall", "Tablet with a Drawn Flower",
                "Penguin Coding by Lamplight", "Data Center Aisle", "Cat Wallpaper Times Nine",
                "Retro Desktop Tower Dragon", "Trash Can Icon Raccoon", "Cable Spaghetti Bowl",
                "Robot Hand Shakes Cursor", "Signal Bars Umbrella", "Ghost in the Old Monitor", "Bug Net Programmer",
                "Keyboard Piano Duet", "Floppy Disk Stack Tower", "Turtle Waits for Download", "Joystick Ninja",
                "Motherboard City at Night", "Download Bucket Brigade", "Astronaut Repairs a Server",
                "Mouse Pad Ice Rink", "Hacker Hoodie Hedgehog", "Junk Mail in a Can", "Magnifying a Pixel Bug",
                "Printer Jam Accordion", "Screen Time Snooze Cat", "CD Rainbow Shine", "Laptop Campsite",
                "Game Over Gravestone", "Cloud Storage Attic", "Switch Box Ethernet Snakes", "Painting a Blue Screen",
                "Smartwatch Jogger", "Folder Family Photo", "Firewall with Flames", "Memory Stick Surfboards",
                "Chatbot Tea Party", "Tablet Cookbook Mess", "Kid in Virtual Goggles", "Loading Spinner Flower",
                "Ergonomic Chair Race", "Trackball Crystal Ball", "Server Room Snowman", "Gold Pixel Trophy",
                "Antivirus Ladybug Army", "Mainframe Tape Reels", "Password Sticky Notes", "Drone Delivers a Mouse",
                "Night Owl Dual Monitors", "Code Brackets Butterfly", "Backpack Full of Gadgets",
                "Caps Lock Shouting Key", "Coin Jar Mining Rig" }));
            // None of them is a level of another theme (the emojis' desktop computer, laptop, keyboard, computer mouse,
            // printer and computer disk, Retro's floppy disk, Communication's webcam…): every level name is its own.
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "computers").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("computers", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // 48 x 48, every cell filled: a machine or a part
                // over a lavender backdrop, on a desk.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette, Does.Contain("#ddd6f3"), e.LevelId + ": the backdrop");
                Assert.That(level.Picture.Palette, Does.Contain("#a07850"), e.LevelId + ": the desk");
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 10));
            }
        }

        [Test]
        public void TheKitchenwareIsTwentyFourToolsAndAppliancesByDifficulty()
        {
            LevelPack pack = StarterPack.ReadKitchen();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.KitchenIds));
            ThemeDefinition kitchen = Themes().Find("kitchen");
            Assert.That(kitchen.Name, Is.EqualTo("Kitchenware"));
            Assert.That(kitchen.LevelIds, Is.EqualTo(StarterPack.KitchenIds), "the theme is the two hundred, the easiest first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "computers").Skip(1).First(), Is.EqualTo("kitchen"), "on the shelf, after Computers");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EquivalentTo(new[] { "Rolling Pin", "Whisk", "Spatula",
                "Ladle", "Colander", "Grater", "Frying Pan", "Saucepan", "Kettle", "Toaster", "Blender",
                "Stand Mixer", "Microwave", "Oven Mitt", "Cutting Board", "Measuring Cups", "Pepper Mill",
                "Coffee Maker", "French Press", "Waffle Iron", "Mortar and Pestle", "Egg Timer", "Juicer",
                "Spice Rack", "Manti Mold", "Pressure Cooker", "Bamboo Steamer Basket", "Salad Spinner",
                "Citrus Zester", "Strainer Ladle", "Cast-Iron Grill", "Cake Ring Mold", "Fondue Set",
                "Cake Icing Turntable", "Curved Dough Scraper", "Cheesecloth Straining Frame", "Pasta Drying Tree",
                "Olive Pitter", "Wide-Mouth Canning Funnel", "Tea Strainer and Rest", "Vacuum Jar Lid",
                "Honey Dipper and Comb Tray", "Crepe Spreader Rod", "Dough Proofing Basket",
                "Wavy-Base Potato Masher", "Double-Hinged Nutcracker", "Ridged Bamboo Rolling Mat",
                "Star and Flower Piping Tips", "Round Melon Baller", "Folding-Handle Steam Tray",
                "Spider Skimmer above a Frying Pot", "Adjustable Cake Splitting Guide", "Wire Egg Slicer",
                "Multi-Ring Egg Portion Pan", "Wavy Vegetable Strip Cutter", "Notched Ceramic Tea Bag Hook",
                "Fixed-Handle Cheese Planer", "Multi-Blade Herb Scissors", "Three-Spout Sauce Dispenser",
                "Spring Cookie Press", "One-Strip Crank Peeler", "Pineapple Ring Corer",
                "Hand-Cranked Pasta Roller Mouth", "Ceramic Spoon Rest Groove", "Ceramic Milk Saver Disc",
                "Wooden Bread Box with Tambour Slats", "Triangular Rice Mold and Insert", "Pot Lid Spacing Clip",
                "Glass Pitcher and Double-Wire Frother", "Metal Crescent Ice Mold",
                "Wooden Sushi Plate with Utensil Slots", "Divided Oil and Vinegar Pitcher",
                "Folding Mesh Toast Basket", "Mushroom Brush and Drip Stand", "Rotary Grater and Cheese Ribbons",
                "Tilting Carafe with Two Tea Chambers", "Bottle Brush with Helical Bristles",
                "Pastry Wheel and Dashed Cut", "French Press and Descending Filter",
                "Recessed Scale and Square Platform", "Dish Rack, Spoon Cup and Drip Tray",
                "Butter Box and Press Wire", "Thermos Double Wall and Narrow Gap", "Knife Block with Two Slot Depths",
                "Butter Mold with Six Grooves", "Folding Probe Thermometer", "Coconut Cradle and Wooden Mallet",
                "Springform Pan and Open Latch", "Pizza Peel Sliding onto a Baking Stone",
                "Hand Mill and Knurled Adjustment Ring", "Tart Pan with Baking Weights",
                "U-Frame Peeler with Moving Blades", "Tea Drain Tray and Pullout Drawer",
                "Folding Dish Rack and Interlocking Supports", "Three-Tooth Pastry Cutter",
                "Pasta skimmer with six holes", "Cooling rack crossed feet", "Cutting Board with Drawer",
                "Oven Peel Folding Stand", "Thermos handle folding spoon", "Wire cake layer slicer",
                "Pitcher Filter Ring", "Wavy Silicone Trivet", "Knife guide and two angles",
                "Stone mortar and pestle rest", "Serving Cover Open Steam Ear", "Noodle Drying Rollers",
                "Yogurt Strainer Drain", "Jar Lid Date Card Strip", "Spice Cap Two Hole Sizes",
                "Bread Slicer Flexible Walls", "Pan Peek Lid and Spring Grip", "Teapot Twin Strainers",
                "Mixing Bowl Ring Notches",
                "Chef Hat and Mustache", "Pancake Flip", "Soup Pot Boiling Over", "Open Fridge",
                "Turkey in the Oven Glass", "Ice Cube Tray", "Kissing Salt and Pepper", "Dish Soap Bubbles",
                "Checkered Kitchen Apron", "Mouse Under the Cheese Dome", "Cookie Jar Raid", "Half Dozen Eggs",
                "Open Recipe Book", "Kitchen Scale with Apples", "Wok over High Flame", "Fruit Bowl on Blue Tiles",
                "Pizza in a Brick Oven", "Gingerbread on a Tray", "Cat Eyeing the Fish Plate",
                "Honey Jar with Gingham Lid", "Fridge Magnet Drawing", "Wobbly Dish Tower", "Tulip Tea Glass and Sugar",
                "Coffee Pot on Hot Sand", "Fried Egg Smile", "Cupcakes in the Tin", "Fresh Bread and Wheat",
                "Garlic Braid on a Nail", "Copper Pans on the Wall", "Herbs at the Kitchen Window",
                "Rubber Gloves and a Sponge", "Robot Chef Tasting Soup", "Popcorn Bursting the Lid",
                "Cherry Cake on a Stand", "Lunch Box with Star Rice", "Teapot Pouring at Sunset",
                "Octopus Washing Dishes", "Spaghetti Fork Twirl", "Toast Popping with Joy", "Whisk Tornado Batter",
                "Avocado Toast Smile", "Chopping Board Carrot Army", "Night Snack Fridge Light",
                "Mixer Bowl Cookie Dough", "Pepper Mill and Steak", "Juicer and Orange Slices", "Bread Oven Peel",
                "Cactus Oven Mitts", "Salad Bowl Swimming Pool", "Iron Skillet Cornbread", "Kitchen Timer Tomato",
                "Sushi Rolling Mat", "Blender Volcano", "Grandma Rolling Dough", "Coffee Bean Mountain",
                "Pickle Jar Aquarium", "Knife Block Castle", "Chocolate Fountain Party", "Ladle Moon over Stew",
                "Crab in a Chef Hat", "Corn Cob Butter Slide", "Baking Soda Rocket", "Cheese Grater Skyscraper",
                "Macaron Tower Mouse", "Waffle Iron Steam", "Measuring Cup Lighthouse", "Hedgehog Fruit Kebab",
                "Dumpling Steamer Basket", "Egg Timer Beach Chair", "Vegetable Orchestra", "Honey Dipper Bee Crew",
                "Ice Cream Maker Penguin", "Crepe Flying to the Ceiling", "Jam Jar Sunset Shelf",
                "Cookbook Hot Air Balloon", "Banana Bunch Hammock Hook", "Soap Suds Rubber Duck Sink",
                "Peas Escaping the Pod", "Microwave Dinner Disco", "Nutcracker Squirrel Cook", "Gumbo Pot Alligator",
                "Cutlery Drawer Sardines", "Flour Cloud Baker Kid", "Pasta Shapes Alphabet", "Ice Cube Penguin Party",
                "Rolling Cheese Wheel Chase" }));
            // None of them is a level of another theme (the emojis' teapot, kitchen knife, spoon, jar and cooking pan…):
            // every level name is its own.
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "kitchen").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("kitchen", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // 48 x 48, every cell filled: a kitchen tool
                // against a mint wall, on a worktop.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette, Does.Contain("#d6ede4"), e.LevelId + ": the wall");
                Assert.That(level.Picture.Palette, Does.Contain("#9c7a5a"), e.LevelId + ": the worktop");
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 9));
            }
        }

        [Test]
        public void TheGardenToolsAreTwentyFourToolsByDifficulty()
        {
            LevelPack pack = StarterPack.ReadGarden();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.GardenIds));
            ThemeDefinition garden = Themes().Find("garden");
            Assert.That(garden.Name, Is.EqualTo("Garden Tools"));
            Assert.That(garden.LevelIds, Is.EqualTo(StarterPack.GardenIds), "the theme is the two hundred, the easiest first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "kitchen").Skip(1).First(), Is.EqualTo("garden"), "on the shelf, after Kitchenware");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EquivalentTo(new[] { "Garden Spade", "Rake", "Hoe",
                "Trowel", "Hand Fork", "Pitchfork", "Pruning Shears", "Hedge Shears", "Loppers", "Watering Can",
                "Wheelbarrow", "Garden Hose", "Sprinkler", "Lawn Mower", "Leaf Blower", "Hedge Trimmer", "Chainsaw",
                "Seed Packet", "Compost Bin", "Pressure Sprayer", "Scythe", "Dibber", "Garden Kneeler",
                "Bulb Planter", "Grafting Knife", "Seedling Transplanting Spade", "Soil Sieve",
                "Seedling Marker Board", "Pruning Saw", "Leaf Basket", "Raised Bed Kit", "Drip Hose Distributor",
                "Bamboo Trellis", "Folding Cold Frame", "Vegetable Shade-Net Rolls", "Tomato Spiral Support",
                "Seed Tape Tray", "Rain Barrel Tap", "Soil Moisture Dial", "Spiked Lawn Aerator Roller",
                "Greenhouse Glazing Clip", "Seedling Carry Tray", "Fruit Harvesting Net", "Bird Bath Basin",
                "Half-Moon Lawn Edger", "Double-Sided Star Hoe", "Branch Stake and Cloth Tie",
                "Stepped Wall Bracket for Hanging Pots", "Perforated Sapling Guard Tubes",
                "Long-Handled Soft-Jaw Snail Picker", "Textured Seed-Pressing Roller", "Shaded Herb Drying Rack",
                "Balcony Saucer with Drain Channel", "Tensioned Raised-Bed Tunnel Cover",
                "Forked Fruit Thinning Tool", "Flexible Orchid Pot Clip", "Four-Prong Soil Row Marker",
                "Crossing Weed Grabber", "Half-Pipe Mulch Spreader", "Gutter Collecting Water Between Pots",
                "Freestanding Greenhouse Door Support", "Cactus Grabber with Detachable Tips",
                "Layered Worm Compost Drawer", "Two-Material Glove Drying Rack",
                "Wheelbarrow with Seedling Divider Rack", "Long Pruning Hook with a Guard",
                "Garden Hose Corner Guide", "Grafting Tape Bench Dispenser", "Rotary Seed Label Date Stamp",
                "Rain Gutter Strainer and Drain Tail", "Four-Jaw Flowerpot Clamp", "Hinged Stem Measuring Ring",
                "Soil Photo Color Reference Cards", "Folding Stand for a Mower Bag",
                "Sowing Line with Three Spacing Beads", "Soil Corer and Layered Sample",
                "Root Ball Fork and Narrow Trowel", "Garden Nozzle with Three Water Fans",
                "Orchard Branch Spreader and Notches", "Two-State Leaf Moisture Stakes",
                "Soft Figure-Eight Plant Tie", "Seedling Ring with a Two-Ear Latch", "Half-Moon Lawn Edger and Step",
                "Hose Guide Stake and Soft Roller", "Espalier Fruit Branch between Two Wires", "T-Handle Soil Auger",
                "Drip Line Emitters and End Plug", "Leaf Collection Net and Loop Handles",
                "Seedling and Root Pouch Cutaway", "Cold Frame with Three Hinges", "Three Sloped Seed Trays and Tags",
                "Water-Dividing Stone and Flower Borders", "Greenhouse Roof Vent and Opening Arm",
                "Green Roof Wedge with Retention Layers", "Short-Tined Hand Fork", "Wooden Seedling Markers",
                "Curved-Wire Leaf Collector", "Fruit Crate Lifted Sieve", "Mower Cut Line Guide",
                "Flowerbed Drip Clip", "Seedling block press mold", "Hand Spreader Color Dial",
                "Mist Sprayer Trigger", "T-Leveler in a Seed Bed", "Curved fruit net grip",
                "Winter Cover Corner Vent", "Fruit Catch Ring and Drain", "Self-Watering Fill Lines",
                "Rain Barrel Sediment Cup", "Seedling Strap Growth Tongue", "Reversible Plant Label",
                "Drip Box Unequal Outlets", "Compost Lid Temperature Slot", "Three Fence Pot Clips",
                "Garden Gnome with a Rake", "Scarecrow over the Corn Row", "Bee on a Big Sunflower",
                "Ladybird on a Rose Leaf", "Winding Stepping Stones", "Rope Swing in the Apple Tree",
                "Greenhouse Glowing at Night", "White Fence and Hollyhocks", "Painted Birdhouse",
                "Koi in the Garden Pond", "Mole Popping Out of the Lawn", "Snail Race on a Brick",
                "Butterfly over the Lavender", "Rose Arch and Gate", "Plastic Lawn Flamingos", "Prize Giant Pumpkin",
                "Straw Beehive and Clover", "Old Garden Shed", "Nap in the Garden Hammock", "Mossy Sundial at Noon",
                "Raked Zen Sand Garden", "Topiary Swan and Ball", "Tree House with a Ladder", "Muddy Boots at the Door",
                "Hedgehog in the Leaf Pile", "Ladder in the Cherry Tree", "Strawberry Tower Pot",
                "Cherub Garden Fountain", "Earthworm Underground", "Paper Lanterns on a Wire", "Garden Grill Party",
                "Straw Hat and Garden Gloves", "Iron Bench Under Blossom", "Kiddie Pool on the Grass",
                "Robot Lawn Mower at Work", "Cat Asleep Among Tulips",
                "Watering Can Elephant", "Wheelbarrow of Pumpkins", "Frog Under a Mushroom", "Robin on a Spade Handle",
                "Cabbage Patch Caterpillar", "Garden Hose Snake", "Plum Tree and a Basket", "Rain Barrel Duckling",
                "Vine Covered Archway Cat", "Tomato Cage Jailbreak", "Bird Bath Splash", "Carrot Rows from Below",
                "Trellis of Runner Beans", "Lawn Chair Gnome Nap", "Night Garden Moths", "Compost Heap Party Worms",
                "Kite Caught in the Pear Tree", "Potting Bench Chaos", "Dandelion Parachute Mouse",
                "Stone Lion and Ivy", "Swing Set Sunset Shadow", "Giant Sunflower Treehouse", "Pigeon Loft in the Yard",
                "Bee Hotel Check In", "Strawberry Thief Blackbird", "Glass Cloche Seedlings", "Croquet on the Green",
                "Cherry Picking Crow Crew", "Hopscotch Garden Path", "Snowy Vegetable Plot", "Greenhouse Tomato Tycoon",
                "Lily Pond Stepping Frog", "Painted Flower Pots Row", "Secret Garden Keyhole", "Zucchini Race Cars",
                "Autumn Rake Hedgehog", "Peacock on the Lawn", "Water Lily Fairy Lamp", "Kids Planting a Tiny Oak",
                "Mosaic Snail Table", "Tool Shed Wall Shapes", "Pumpkin Carriage Coach", "Wind Chime Songbird",
                "Topiary Dinosaur Trim", "Seed Packet Windowsill", "Ladybug Umbrella Table",
                "Overgrown Bicycle Planter", "Mole Town Underground", "Maze Hedge from the Sky",
                "Scarecrow Selfie with Crows" }));
            // None of them is a level of another theme (the emojis' shovel, gloves, axe, ladder, bucket, pick, broom and
            // potted plant): every level name is its own.
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "garden").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("garden", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // 48 x 48, every cell filled: a garden tool under
                // a pale sky, on the grass.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette, Does.Contain("#cde9f7"), e.LevelId + ": the sky");
                Assert.That(level.Picture.Palette, Does.Contain("#6dbb45"), e.LevelId + ": the grass");
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 10));
            }
        }

        [Test]
        public void TheFlowersAreTwentyFourFlowersByDifficulty()
        {
            LevelPack pack = StarterPack.ReadFlowers();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.FlowerIds));
            ThemeDefinition flowers = Themes().Find("flowers");
            Assert.That(flowers.Name, Is.EqualTo("Flowers"));
            Assert.That(flowers.LevelIds, Is.EqualTo(StarterPack.FlowerIds), "the theme is the two hundred, the easiest first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "garden").Skip(1).First(), Is.EqualTo("flowers"), "on the shelf, after Garden Tools");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EquivalentTo(new[] { "Daisy", "Poppy", "Lavender", "Iris",
                "Daffodil", "Dandelion", "Carnation", "Peony", "Marigold", "Lilac", "Magnolia", "Bluebell",
                "Snowdrop", "Crocus", "Pansy", "Foxglove", "Dahlia", "Water Lily", "Morning Glory", "Forget-Me-Not",
                "Bird of Paradise", "Lupin", "Calla Lily", "Orchid", "Summer Snowflake", "True Lily",
                "Lily of the Valley", "Freesia", "Crown Anemone", "Cosmos Flower", "Gerbera", "Camellia", "Zinnia",
                "Fuchsia", "Marsh Mallow Flower", "Artichoke Flower", "Almond Blossom Branch", "Himalayan Blue Poppy",
                "Hoya Flower Sphere", "Firebush Flower Cluster", "Primrose", "King Protea", "Hydrangea Cluster",
                "Sensitive Plant Flower", "Purple Passionflower Corona", "Hanging Pink Medinilla Cluster",
                "Edelweiss Star of Woolly Bracts", "Blue Echinops Globe", "Star Jasmine Five-Petal Spiral",
                "Pomegranate Flower in Profile", "Periwinkle Pinwheels amid Leaves",
                "Callistemon Bottlebrush Flowers", "Checkered Fritillaria Bell", "Viburnum Outer Floret Ring",
                "Tigridia with Three Broad Purple Petals", "White Trillium Over Dark Leaves",
                "Blue Borage with Dark Anthers", "Pink Zephyranthes with Fine Stripes",
                "Sweet Pea with a Broad Flag Petal", "Four Petals of a Clarkia",
                "Creeping Rockrose with a Yellow Center", "Witch Hazel Ribbon Petals",
                "Clerodendrum White Flower from Red Bracts", "Silk Tree Pink Stamen Brush",
                "California Poppy with Four Cupped Petals", "Blue Butterfly Pea Banner Petal",
                "Five-Spotted Nemophila", "Red Japanese Quince on Bare Branches",
                "Moroccan Lantern Flower with a Petal Cage", "Yellow Erythronium and Hanging Anthers",
                "Algerian Iris with Bright Yellow Stripe", "Flame Lily with Red and Yellow Reflexed Petals",
                "Coral Tree with an Upright Red Raceme", "Dombeya with a Hanging Pink Flower Head",
                "Snake’s Head Fritillary with a Checkered Bell", "Tigridia with Three Petals and a Speckled Center",
                "Cardinal Lobelia’s One-Sided Red Flowers", "Epimedium and Four Backward Spurs",
                "Pompon Dahlia and Nested Petal Rings", "Osteospermum with Purple Spoon Petals",
                "White Calla and Its Upright Spadix", "Black-Eyed Susan Vine and Dark Eye",
                "Scabiosa and Its Pincushion Center", "Three Dicentra Hearts on an Arch",
                "Physostegia with Opposite Pink Tubes", "Dierama: Bells on a Wiry Stem",
                "Night Phlox Face and Red Tube", "Azalea Filaments and Throat Blotch",
                "Star Magnolia and Narrow White Petals", "Spring Gentian Five-Pointed Flower",
                "Streptocarpus and Its Striped Throat", "Nerine Reflexed Petals and Anthers",
                "Mexican Orange Blossom and Yellow Anthers", "Red Primrose with Three Flower Tiers",
                "Liatris Purple Tufts", "Nigella and Seed Capsule", "Galanthus Green Mark",
                "Centranthus Pink Clusters", "Night-Blooming Hylocereus", "Orlaya Outward Edge Petals",
                "Cerinthe Overlapping Bracts", "Clivia Fan of Closed Buds", "Night Violet Two Openings",
                "Cistus five wrinkled petals", "Iris Reticulata Guides", "Stephanotis Star Cluster",
                "Stephanotis Pinwheel", "Armeria Pink Dome", "Scarlet Sage Paired Tubes", "Limnanthes Yellow Center",
                "Scarlet Cardinal Flower", "Chocolate Cosmos Pollen Ring", "Tulbaghia Stars and Buds",
                "Eryngium Spiked Blue Head",
                "Sunflowers in a Blue Vase", "Tulip Field and a Windmill", "Rose Under a Glass Dome",
                "Cherry Branch by the Moon", "Hibiscus with a Long Stamen", "Bumblebee in a Clover Patch",
                "Flower Crown for a Queen", "Hummingbird at a Red Trumpet", "Pressed Flower in a Frame",
                "Flower Cart at the Corner", "Bluebell Wood Path", "Wedding Bouquet with Pearls",
                "Poppies in Golden Wheat", "Hyacinth in a Glass Bulb Jar", "Wisteria over a Garden Gate",
                "Ikebana with a Single Lily", "Flower Clock in the Square", "Daisy Chain Necklace",
                "Snowdrops Under the Snow", "Mandala of Lotus Petals", "Fox Hiding in Foxgloves",
                "Blossoms Floating Downstream", "Delft Vase of Anemones", "Flower Truck Full of Blooms",
                "Anthurium Shiny Red Heart", "Chrysanthemum Firework", "Hanging Petunia Basket",
                "Plumeria Lei on the Sand", "Amaryllis in a Tin Can", "Cornflowers and a Ladybird",
                "Butterfly on a Lilac Cone", "Edelweiss on a Cliff Edge", "Protea Crown in Firelight",
                "Rainbow Row of Tulips", "Vine of Blue Morning Bells", "Child Holding a Giant Daisy",
                "Cat Sniffing a Daisy", "Balloon Bunch of Tulips", "Orchid in a Glass Globe",
                "Dragonfly on a Water Iris", "Gorilla with a Bouquet", "Watering a Cracked Desert",
                "Sundew Trap and a Fly", "Passion Flower Clockwork", "Violin and Scattered Petals",
                "Snail on a Sunflower Head", "Flower Shop Delivery Bike", "Poppy Field Parachute", "Jasmine Tea Pour",
                "Magnolia Branch and Wren", "Flower Frog Prince", "Carnation Milkshake", "Firefly and a Moonflower",
                "Zinnia Garden from Above", "Picnic Vase and Ants", "Marigold Lantern Night", "Lavender Sachet Bunny",
                "Hydrangea Beach Cottage", "Flower Press Book Stack", "Pitcher of Garden Roses",
                "Crocus Breaking the Ice", "Tulip Shaped Hot Tub", "Alpine Gentian Goat", "Dandelion Wish Kid",
                "Black Cat in White Lilies", "Petal Skirt Ballerinas", "Bonsai Azalea in Bloom",
                "Sweet Pea Trellis Ladder", "Cone Flower Goldfinch", "Mirror Lake Water Lilies",
                "Rose Window of Petals", "Cactus Flower Sombrero", "Blue Blossoms in a Letter",
                "Dragon Guarding a Rose", "Camellia Kimono Sleeve", "Flower Pot Robot", "Snapdragon Puppet Jaws",
                "Queen Anne Lace Umbrella", "Bouquet on a Night Train", "Flamenco Fan of Roses",
                "Anemone Umbrella Parade", "Nasturtium Salad Plate", "Flower Girl Scatters Petals",
                "Petunia Trumpet Duet", "Corsage in a Shell Box", "Tulip Bulb Treasure Chest" }));
            // None of them is a level of another theme (the emojis' rose, tulip, sunflower, lotus, hyacinth, hibiscus,
            // blossom, cherry blossom and bouquet): every level name is its own.
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "flowers").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("flowers", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // 48 x 48, every cell filled: a flower against a
                // soft green background, in a bed of earth.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette, Does.Contain("#cfe8d4"), e.LevelId + ": the background");
                Assert.That(level.Picture.Palette, Does.Contain("#8a5a3c"), e.LevelId + ": the earth");
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 9));
            }
        }

        [Test]
        public void ThePlantsAreTwentyFourPlantsByDifficulty()
        {
            LevelPack pack = StarterPack.ReadPlants();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.PlantIds));
            ThemeDefinition plants = Themes().Find("plants");
            Assert.That(plants.Name, Is.EqualTo("Plants"));
            Assert.That(plants.LevelIds, Is.EqualTo(StarterPack.PlantIds), "the theme is the two hundred, the easiest first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "flowers").Skip(1).First(), Is.EqualTo("plants"), "on the shelf, after Flowers");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EquivalentTo(new[] { "Fern", "Moss", "Ivy", "Bamboo",
                "Aloe Vera", "Succulent", "Monstera", "Snake Plant", "Bonsai", "Venus Flytrap", "Pitcher Plant",
                "Basil", "Wheat", "Cattail", "Kelp", "Oak Tree", "Weeping Willow", "Baobab", "Jade Plant",
                "Spider Plant", "Cotton Plant", "Papyrus", "Rosemary", "Tumbleweed", "Ginkgo", "Redwood",
                "Rubber Plant", "Prickly Pear Cactus", "Pilea", "Coffee Tree", "Dracaena", "Mint", "Rhubarb",
                "Sweet Potato Vine", "Clubmoss", "Horsetail Plant", "Bird's Nest Fern", "Duckweed Islands",
                "String of Pearls", "Red Japanese Maple", "Dwarf Fan Palm", "Cork Oak Bark",
                "Resurrection Plant Rosette", "Tillandsia Air Plant", "Zebra Calathea Striped Leaves",
                "Stone-Pair Lithops Leaves", "Bald Cypress Knees above Water", "Mangrove Arching Stilt Roots",
                "Segmented Holiday Cactus", "Velvety Marimo Spheres", "Watermelon Begonia Striped Leaves",
                "Purple Oxalis with Three Leaflets", "Shingling Dischidia on a Wall",
                "Welwitschia Two Curling Leaves", "Kalanchoe with Leaf-Edge Plantlets",
                "Silver Dichondra Rolled Leaf Rims", "Sundew Tentacle Droplets", "Upright Cedar Cone",
                "Rounded Juvenile Blue Eucalyptus Leaves", "Carob Pods and Compound Leaves",
                "Elephant Ear Leaf with Radial Veins", "Fittonia with Red Leaf Veins",
                "Basket Staghorn Fern Forked Fronds", "Wollemi Pine Flat Leaf Rows",
                "Ceropegia Chain of Silver-Veined Hearts", "Emerald Begonia with Central Silver Spots",
                "Arrowhead Leaves above the Water", "Darmera and Its Scalloped Umbrella Leaves",
                "Rhaphidophora with Even Leaf Splits", "Desert Rose with a Swollen Trunk",
                "Japanese Umbrella Pine Needle Whorls", "Four-Leaf Marsilea Rosettes",
                "Dwarf Umbrella Sedge with Fan Tips", "Purple Perilla with Deep Leaf Veins",
                "Australian Grass Tree and Its Fanned Crown", "Spiral Aloe and Five Leaf Arms",
                "Lycopodium with Creeping Stems and Two Cones", "Huperzia with Overlapping Leaf Tips",
                "Water Hyacinth Floats and Hanging Roots", "Araucaria and Horizontal Branch Whorls",
                "Spanish Moss Hanging from a Dark Branch", "Silk Tree and Opposite Leaflets",
                "Sundew and Droplets along a Round Leaf", "Brahmi with Opposite Fleshy Leaves",
                "Bulbophyllum and Linked Pseudobulbs", "Selaginella Tiny Leaf Fans",
                "Fern Underside and Parallel Sori Rows", "Reed Rhizome and Air Channels",
                "Wax Myrtle and Its Coated Berries", "Trimmed Boxwood Twig and Paired Leaves",
                "Succulent Rosette and Dry Leaf Skirt", "Filamentous Alga Cell Row",
                "Cattail and Dense Cylindrical Head", "Trailing Ivy and Clinging Aerial Roots",
                "Spiny Aralia compound leaves", "Tatar Maple Red Samaras", "Bamboo Node Sheaths",
                "Agave Three-Tier Stalk", "Sempervivum Runner Rosette", "Jerusalem Artichoke Tubers",
                "Star Moss in a Stone Crack", "Creeping Fig Growth Forms", "Paris quadrifolia leaf wheel",
                "Maritime Pine Scale and Seed", "Banyan Root Columns", "Holly Leaves and Lone Berry",
                "Saguaro Ribbed Arms", "Stewartia Cinnamon Bark", "Prickly Pear Pad Pair",
                "Beaucarnea Bulb and Leaves", "Cycad Fiddlehead", "Rainbow Eucalyptus Bark",
                "Magnolia Fuzzy Bud Case", "Water Lettuce and Roots",
                "Lucky Four-Leaf Clover", "Desert in a Glass Terrarium", "Dandelion Clock Blowing",
                "Avocado Pit over a Glass", "Bean Climbing a Spiral Pole", "Thirsty Plant with a Straw",
                "Living Wall of Ferns", "Banana Plant with a Heart", "Pineapple Growing in a Field",
                "Potatoes Under Their Plant", "Peanuts Below the Ground", "Olive Branch in Sunlight",
                "One Tree in Four Seasons", "Acorn Becoming an Oak", "Leaf Under a Magnifier", "Scottish Thistle",
                "Palm Seedling from a Coconut", "Joshua Tree at Dusk", "Dragon Blood Tree", "Fan of the Travelers Palm",
                "Lemon Tree on a Terrace", "Barrel Cactus in Bloom", "Lotus Pads and a Dragonfly",
                "Aquarium Plants and a Snail", "Chia Hair Clay Head", "Autumn Maple Leaf", "Blue Spruce Cone Cluster",
                "Hanging Fern Basket", "Mimosa Leaf Folding Shy", "Hops Climbing a String", "Sugarcane and a Cut Slice",
                "Mistletoe in a Bare Tree", "Tree Rings of an Old Trunk", "Moon Cactus Trio", "Mint in an Old Teacup",
                "Road Through a Giant Sequoia",
                "Monstera and a Tree Frog", "Succulent Rosette Spiral", "Sloth Hugging a Cecropia",
                "Seedlings in Egg Shells", "Mangrove Roots and Crabs", "Pitcher Plant Cocktail Bar",
                "Cactus Giving Free Hugs", "Spider Plant Parachutes", "Baobab Tree House Moon", "Onion Bulb Dreams",
                "Kelp Forest Otters", "Lawn Face with a Haircut", "Redwood and a Tiny Hiker", "Mushroom Log Orchestra",
                "Corn Stalk Skyline", "Ivy Swallowing a Statue", "Pumpkin Vine Time Lapse", "Aloe Pot Genie",
                "Tumbleweed in a Ghost Town", "Coffee Cherries on a Branch", "Upside Down Hanging Tomato",
                "Bamboo Panda Ladder", "Water Hyacinth Canoe", "Seed Rocket to Mars", "Plant Nursery Babies",
                "Agave and Hummingbird", "Wheat Sheaf Mouse Nest", "Potted Fern on a Skateboard", "Root Maze Ant Queen",
                "Papaya Tree Parrots", "Venus Flytrap Dentist", "Snow Peas in Winter Hats", "Driftwood Air Plants",
                "Jack and the Bean Cloud", "Moss Ball Aquarium Trio", "Chili Pepper Plant Fiesta",
                "Autumn Ginkgo Fan Leaves", "Raincoat Kid in Giant Leaves", "Thorn Bush Hedgehog Cafe",
                "Singing Thistle on a Hill", "Mountain Goat and Juniper", "Tree Stump Chess Board",
                "Lemongrass Tea Ceremony", "Kale and Beet Boxing Match", "Cotton Plant Cloud Farm",
                "Rubber Plant Office Hour", "Lichen Map on a Boulder", "Walking Palm Vacation",
                "Glowing Spores in a Cave", "Beanstalk Yoga Class" }));
            // None of them is a level of another theme (the emojis' cactus, potted plant, seedling, herb, shamrock, trees,
            // leaves and mushrooms, or a flower of the Flowers theme): every level name is its own.
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "plants").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("plants", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // 48 x 48, every cell filled: a plant against a
                // warm cream background, on brown earth.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette, Does.Contain("#f3e6cf"), e.LevelId + ": the background");
                Assert.That(level.Picture.Palette, Does.Contain("#8c6a48"), e.LevelId + ": the earth");
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 9));
            }
        }

        [Test]
        public void TheGiftsAreTwentyFourGiftsByDifficulty()
        {
            LevelPack pack = StarterPack.ReadGifts();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.GiftIds));
            ThemeDefinition gifts = Themes().Find("gifts");
            Assert.That(gifts.Name, Is.EqualTo("Gifts"));
            Assert.That(gifts.LevelIds, Is.EqualTo(StarterPack.GiftIds), "the theme is the two hundred, the easiest first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "plants").Skip(1).First(), Is.EqualTo("gifts"), "on the shelf, after Plants");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EquivalentTo(new[] { "Gift Box", "Gift Bag", "Gift Card",
                "Gift Tag", "Greeting Card", "Wrapping Paper", "Ribbon Bow", "Chocolate Box", "Jewelry Box",
                "Ring Box", "Perfume", "Snow Globe", "Music Box", "Pinata", "Gift Basket", "Party Hat", "Photo Frame",
                "Locket", "Piggy Bank", "Matryoshka", "Advent Calendar", "Christmas Cracker", "Keychain", "Mittens",
                "Medal Presentation Box", "Letter and Wax Seal", "Compartment Tea Box", "Wooden Toy Gift Box",
                "Seashell Pouch", "Embroidered Pouch", "Group Photo Album", "Ceramic Gift Mug", "Jigsaw Gift Package",
                "Two-Tone Folding Box", "Ship-in-a-Bottle Keepsake", "Embroidered Pocket Mirror",
                "Self-Opening Celebration Card", "Clear-Drawer Chocolate Tablet Set",
                "Hand-Painted Ceramic Tile Gift", "Ribbon-Tied Handmade Notebook", "Knitted Bookmark Card",
                "Seedling Gift Tube", "Framed Concert Ticket Keepsake", "Layered Scented Candle Set",
                "Bent Wire Name Ornament", "Metal Leaf Bookend Gift", "Fountain Pen and Ink Gift Box",
                "Miniature Go Stone Pouch", "Embroidered Hot Water Bottle Cover", "Stained-Glass Window Gift",
                "Tulip Ceramic Soap Dish Set", "Sliding Wooden Portrait Gift", "Handmade Cassette Mixtape Gift",
                "Framed Pressed Leaf Gift Set", "Two-Sided Mini Table Flag", "Three-Lid Keepsake Box",
                "Magnetic Birthday Letter Blocks", "Turn-Lens Family Photo Box", "Porcelain Compass Route Tray",
                "Tile Pattern Candle Snuffer Set", "Needle Case with Colored Thread",
                "Five-Finger Shadow Puppet Card", "Moon-Stitch Sleep Mask Gift", "Carved Two-Piece Stone Phone Stand",
                "Wire Card Holder Gift", "Fringed Kilim Name Charm", "Wooden Spoons with Ingredient Names",
                "Folded Bead Bracelet and Star Clasp", "Wave Rack for Three Envelopes",
                "Translucent Porcelain Portrait", "Travel Keepsake Card with Date Windows",
                "Embroidered Bike Seat Cover Pouch", "Pull-String Puppet Theater Ticket",
                "Green-Glass Candle Display", "Stone Box with Three Sky Photos", "Pull-Tab Gift Card Window",
                "Recycled Paper and Ribbon Reels", "Pull-Apart Candy Wrapper Box", "Birthday Flags from an Envelope",
                "Pressed Flower Bookmark Case", "Print Tube and Wide Cardboard Handle",
                "Stitched Cloth Envelope with Wooden Button", "Gift Box with a Cut-Out Initial",
                "Music Box with a Seasonal Panorama", "Wax-Paper Soap and Tucked Leaf",
                "Confetti Envelope and Pull-Out Paper Fan", "Gift with Three Cords and Square Seal",
                "Flip Box with Three Front Compartments", "Kraft Bag with Oval Window", "Map-Cut Gift Tag and Tie",
                "Donation Bag with Repair Patch", "Drawer Gift Box with Cloth Pull",
                "Three-Corner Wrap and Dried Flower", "Fluffy Socks and Notched Band", "Navy pouch and two tassels",
                "Shawl Package Carry Loop", "Fabric Wrap Double Bow Knot", "Wooden Keepsake Pop-Up Legs",
                "Metal tag box ribbon pocket", "Keepsake Box Tissue Rows", "Embossed Fabric Envelope",
                "Gift Thermos and Cards", "Gift frame and hanging ring", "Ceramic Gift with Card",
                "Felt Fish Gift Lid", "Gift Candle Fabric Bands", "Folding Greeting Badge", "Glass Gift Carton Brace",
                "Pull-Out Translucent Card", "Bottle Gift Stone Paper Tray", "Dried Flower Gift Box",
                "Jewelry Card Chain Notch", "Photo Removable Frame Band", "Thank-You Rosette Seal",
                "Teddy Bear with a Big Bow", "Tall Stack of Presents", "Kitten Popping Out of a Box",
                "Rose Bouquet in Brown Paper", "Heart Box of Chocolates", "Toy Car Tied with a Ribbon",
                "Balloons Lifting a Present", "Puppy in a Ribboned Basket", "Bicycle with a Birthday Bow",
                "Crown on a Velvet Cushion", "Wristwatch in an Open Case", "Sack Spilling Christmas Toys",
                "Message in a Sea Bottle", "Rabbit with a Carrot Cake", "Drone Dropping Off a Gift",
                "Present on the Doorstep", "Mystery Question Mark Box", "Two Hearts Mug Set",
                "Cactus with a Gift Ribbon", "Pirate Treasure as a Gift", "New House Key on a Ribbon",
                "Stork Delivering a Bundle", "Love Letter in the Mailbox", "Fruit Hamper with Cellophane",
                "Martian with a Birthday Gift", "Knitted Sweater with a Heart", "Bunny Slippers Gift Pair",
                "Skateboard Wrapped in Dots", "Hands Exchanging a Present", "Headphones in a Gift Box",
                "Paint Set with a Gold Bow", "Robot Unwrapping a Parcel", "Paper Crane with a Wish",
                "Lollipop Bunch in a Jar", "Train Set Around a Present", "Penguin Hugging a Gift",
                "Giraffe Wrapped in Paper", "Gift Wrapped Guitar", "Ladder of Tiny Presents", "Whale of a Gift",
                "Secret Santa Name Jar", "Umbrella Tied with a Bow", "Ring Box Sunrise", "Cake Slice to Go",
                "Kid Shaking a Mystery Box", "Panda with a Bamboo Gift", "Candy Cane Bouquet",
                "Telescope for a Stargazer", "Birthday Goat Eats the Bow", "Hanukkah Dreidel and Coins",
                "Present in a Snow Globe", "Ballet Shoes on a Ribbon", "Goldfish Bag Present",
                "Soap and Towel Spa Hamper", "Hot Air Balloon Gift Drop", "Wrapped Bone for a Good Dog",
                "Lantern Festival Parcel Boat", "Mitten Pair on a String", "Fortune Cookie Surprise",
                "Gift Shop Window Display", "Octopus Wrapping Station", "Seahorse with a Pearl Gift",
                "Magic Rabbit Hat Gift", "Football in a Gift Net", "Heart Lock and Two Keys",
                "Rocking Chair for Grandpa", "Piggy Bank with a Bow Tie", "Festive Yak Delivery",
                "Perfume Bottle and Pearls", "Snowman Carrying Packages", "Record Album for a Friend",
                "Shooting Star in a Bag", "Tea Set for Two Bears", "Elf Boot Full of Treats",
                "Camera Flash Birthday Hat", "Cactus Terrarium Present", "Comet Ribbon Around Earth",
                "Kitten and Yarn Parcel", "Fire Engine in a Gift Box", "Scarf Wrapped Teapot",
                "Treehouse Birthday Parcel", "Bow Tied Around a Pine", "Fishing Rod for Mom",
                "Gingerbread House Package", "Kangaroo Pouch Presents", "Present Maze for a Mouse" }));
            // None of them is a level of another theme (the emojis' wrapped gift, ribbon, balloon, party popper, teddy bear
            // and ring, the New Year theme's gift, bauble and stocking, or a toy): every level name is its own.
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "gifts").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("gifts", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // 48 x 48, every cell filled: a gift against a
                // pale lilac background, on a plum table.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette, Does.Contain("#e2d4f0"), e.LevelId + ": the background");
                Assert.That(level.Picture.Palette, Does.Contain("#6d4a8f"), e.LevelId + ": the table");
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 9));
            }
        }

        [Test]
        public void TheCellsAreTwentyFourCellsByDifficulty()
        {
            LevelPack pack = StarterPack.ReadCells();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.CellIds));
            ThemeDefinition cells = Themes().Find("cells");
            Assert.That(cells.Name, Is.EqualTo("Cells"));
            Assert.That(cells.LevelIds, Is.EqualTo(StarterPack.CellIds), "the theme is the two hundred, the easiest first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "gifts").Skip(1).First(), Is.EqualTo("cells"), "on the shelf, after Gifts");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EquivalentTo(new[] { "Animal Cell", "Plant Cell",
                "Bacterium", "Red Blood Cell", "White Blood Cell", "Platelets", "Neuron", "Muscle Cell", "Fat Cell",
                "Bone Cell", "Skin Cells", "Egg Cell", "Ciliated Cell", "Yeast Cell", "Amoeba", "Paramecium",
                "Euglena", "Diatom", "Guard Cells", "Root Hair Cell", "Stem Cell", "Cell Division", "Mitochondrion",
                "Chloroplast", "Root Cap", "Wood Vessel Cross-Section", "Pollen Tube", "Leaf Mesophyll",
                "Goblet Cell", "Sensory Hair Cell", "Osteoclast", "Schwann Cell", "Striped Algal Colony",
                "Septate Fungal Hyphae", "Cone Photoreceptor", "Melanocyte Branches",
                "Antibody-Secreting Plasma Cell", "Enterocyte Brush Border", "Hepatocyte with Lipid Droplets",
                "Cartilage Lacuna", "Cardiac Cell Junction", "Onion Epidermal Vacuole",
                "Sieve Tube and Companion Cell", "Spherical Volvox Colony", "Branching Motor Nerve Terminals",
                "Star-Lobed Micrasterias Desmid", "Rod Photoreceptor Outer Segment", "Stellate Leaf Trichome",
                "Taste Bud Cell Cluster", "Branching Astrocyte", "Developing Multinucleated Myotube",
                "Two Cell Types in a Pancreatic Islet", "Hair Follicle Outer Root Sheath",
                "Elongated Endothelial Lining", "Interlocking Podocyte Foot Processes",
                "Ameloblast Layer Facing Enamel", "Megakaryocyte and Platelet Fragments",
                "Raised Pollen Exine around Pores", "Chromoplast Clusters in Carrot Tissue",
                "Ringed Starch Grain in an Amyloplast", "Thick-Walled Bamboo Fibers",
                "Hydathode and Leaf-Tip Droplet", "Collar Cell of a Sea Sponge", "Squid Chromatophore Pigment Sac",
                "Sphagnum Hyaline and Green Cells", "Radiolarian Silica Skeleton", "Coccolithophore Calcite Shields",
                "Renal Mesangial Support around Capillaries", "Pancreatic Acinar Cells and Secretory Granules",
                "Stellate Pericyte around a Capillary", "Lymph Node Germinal Center and Mantle",
                "Bone Marrow Erythroblastic Island", "Fish Gill Lamella and Capillary Network",
                "Stinging Nettle Trichome", "Plant Cell Junction and Middle Lamella",
                "Diatom and Overlapping Shell Valves", "Euglena Eyespot and Flagellum",
                "Storage Cell and Central Vacuole", "Two Layers of Smooth Muscle",
                "Chloroplast Mosaic in a Moss Leaf", "Yeast Budding Neck and Scar", "Plant Cell Wall and Plasmodesma",
                "Sensory Neuron with a T Junction", "Adipocyte and a Peripheral Nucleus",
                "Stoma and Open Guard Cells", "Root Cap and Sloughing Cells", "Lens Fibers and the Central Suture",
                "Red Blood Cells in a Narrow Capillary", "Red Cell Membrane with Two Projections",
                "Skeletal Muscle Fibre and Striations", "Seed Tissue and Protein Bodies",
                "Airway Cells with Leaning Cilia", "Cambium Layers Growing in Two Directions",
                "Hair Cell and Stepped Stereocilia", "Taste bud and apical pore", "Osteocytes and Canaliculi",
                "Palisade and Spongy Layers", "Xylem Spiral Thickenings", "Ameloblasts and Enamel",
                "Rods and cones in the retina", "Synaptic Gap", "Onion root anaphase", "Flattened Keratinocytes",
                "Spindle-Shaped Fibroblast", "Muscle-to-Tendon Transition", "Goblet Cell Basal Nucleus",
                "Stoma and Guard Cells", "Goat Blood Cells", "Cartilage Lacunae", "Root Tip Cell Zones",
                "Muscle Filament Bands", "Lens Fibers and Nuclei", "Ciliated Epithelium", "Root Hair in the Soil",
                "Microscope on a Lab Bench", "Petri Dish of Bright Spots", "Twisted DNA Ladder", "Pair of Chromosomes",
                "Purple Spiky Virus", "Bacteriophage Landing", "Antibodies Catching a Germ",
                "White Cell Eats a Microbe", "Water Bear under the Lens", "Cell Splitting in Four Steps",
                "Rush Hour in a Blood Vessel", "Nucleus with Tiny Pores", "Golgi Pancake Stack",
                "Ribosomes on a String", "Gatekeeper in the Membrane", "Cell Built Like a Town",
                "Jelly Cell Model on a Plate", "Green Trumpet Animal", "Hydra Waving Its Arms",
                "Bell Animals on Curly Stalks", "Spiral Green Pond Threads", "Pipette Dropping Blue Dye",
                "Rack of Bright Test Tubes", "Glowing Nerve Network", "Butterfly Wing Scales",
                "Frogspawn with Tadpoles", "Mould on a Slice of Bread", "Ant Giant under a Magnifier",
                "Happy Cell with a Crown", "Mitochondrion Power Station", "Diatom Snowflake Jewels",
                "Sour Dough Yeast Bubbles", "Heart Muscle Fibres in Pink", "Cell Cake with Candy Parts",
                "Two Rod Germs Dancing", "Green Cells of a Water Leaf",
                "Platelet Repair Crew", "Amoeba Goes Bowling", "Neuron Handshake Spark", "Sunny Chloroplast Kitchen",
                "Paramecium Rowing Team", "Blood Type Drops", "Microscope View of Onion", "Bacteria Bubble Bath",
                "Stem Cell Career Fair", "Yeast Cell Bakery Party", "Pond Tadpole Race", "Vacuole Water Balloon",
                "Lysosome Cleanup Truck", "Mitochondria Hamster Wheels", "Giant Axon Squid Lab",
                "Cell Wall Brick Layers", "Flu Virus in a Spotlight", "Flagellum Motorboat", "Sugar Crystal Ant Lunch",
                "Cilia Carpet Ride", "Fat Cell Sumo Match", "Virus Costume Halloween", "Bread Mold Forest",
                "Egg Cell and a Crown of Rays", "Plasma Lava Lamp", "Scientist Meets a Huge Cell", "Microbe Tug of War",
                "Protein Ribbon Roller", "Cell Phone with Real Cells", "Spore Dandelion Puff", "Cryo Freezer Cell Nap",
                "Blood Drop Escalator", "Algae Ball Christmas Tree", "Nerve Cell Lightning Tree", "Immune Cell Knight",
                "Leaf Pore Opening Mouth", "Cheese Culture Mouse Lab", "Taste Bud Ice Cream Tour", "Plankton Jewel Box",
                "Cell Membrane Beach Balls", "Nucleus Library of Genes", "Snowflake Yeast Skiers",
                "Kidney Cell Water Slide", "Germ Jail Behind Soap", "Cell Division Twin Balloons",
                "Zebrafish Egg Nursery", "Bacteria Birthday Chain", "Spider Silk Cell Factory",
                "Magnified Salt and Sand", "T Cell Detective Badge" }));
            // None of them is a level of another theme (the emojis' microbe, DNA and drop of blood): every level name is its own.
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "cells").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("cells", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // 48 x 48, every cell filled: a cell under the
                // microscope, on the pale cream field of light.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette, Does.Contain("#f3efdc"), e.LevelId + ": the field of light");
                Assert.That(level.Picture.Palette.Length, Is.InRange(4, 9));
            }
        }

        [Test]
        public void TheOrgansAreTwentyFourOrgansByDifficulty()
        {
            LevelPack pack = StarterPack.ReadOrgans();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.OrganIds));
            ThemeDefinition organs = Themes().Find("organs");
            Assert.That(organs.Name, Is.EqualTo("Organs"));
            Assert.That(organs.LevelIds, Is.EqualTo(StarterPack.OrganIds), "the theme is the two hundred, the easiest first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "cells").Skip(1).First(), Is.EqualTo("organs"), "on the shelf, after Cells");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EquivalentTo(new[] { "Heart", "Human Brain",
                "Lungs and Windpipe", "Liver", "Stomach", "Kidneys", "Small Intestine", "Large Intestine", "Pancreas",
                "Spleen", "Gallbladder", "Bladder", "Human Eye", "Inner Ear", "Molar", "Skin", "Biceps", "Thyroid",
                "Oesophagus", "Appendix", "Diaphragm", "Spinal Cord", "Voice Box", "Tonsils", "Biliary Tree",
                "Thymus", "Adrenal Glands", "Pituitary Gland", "Pineal Gland", "Parathyroid Glands",
                "Salivary Glands", "Tongue Surface", "Nasal Cavity Cross-Section", "Knee Joint Cross-Section",
                "Lacrimal Gland and Duct", "Aortic Arch", "Front View of the Coronary Vessels", "Middle Ear Ossicles",
                "Foot Arch and Plantar Fascia", "Carpal Tunnel", "Gum and Periodontium Section", "Fingernail Bed",
                "Hip Joint Cross-Section", "Shoulder Rotator Cuff", "Double Pleural Line and Pleural Space",
                "Foveal Pit in the Macula", "Kidney Cortex and Medulla", "Splenic Capsule and Pulp",
                "Trachea C-Shaped Cartilage Rings", "Paired Frontal Sinuses", "Epiglottis Closing Over the Airway",
                "Two Intercostal Muscle Layers", "Pyloric Ring at the Stomach Outlet",
                "Esophageal Hiatus in the Diaphragm", "Suspensory Fibers of the Eye Lens",
                "Three Branches at the Porta Hepatis", "Interatrial Septum Cross-Section",
                "Butterfly Gray Matter of the Spinal Cord", "Achilles Tendon at the Heel Bone",
                "Villi Along an Intestinal Fold", "Honeycomb Mastoid Air Cells", "Semilunar Valves in a Vein",
                "Acromioclavicular Joint", "Thin Layers at the Front of the Cornea",
                "Pulmonary Valve with Three Cusps", "Two Sesamoids under the Big Toe",
                "Crossed Knee Cruciate Ligaments", "Descending and Ascending Limbs of Henle",
                "Oblique Section of the Eustachian Tube", "Alveolar Sac and Capillary Network",
                "Temporomandibular Joint and Articular Disc", "Thumb Saddle Joint Contact Surfaces",
                "Inferior Oblique Eye Muscle", "Cerebellar Arbor Vitae", "Carpal Tunnel and Tendon Bundle",
                "Larynx with Open and Closed Vocal Folds", "Pancreas and the Duodenal Loop",
                "Kidney Calyces and Renal Pelvis", "Mesentery Fan and Vessel Branches",
                "Eye Anterior Chamber and Iris Angle", "Rotator Cuff and Four Tendon Zones",
                "Diaphragm Dome during Breathing", "Jaw Joint Disc in Two Positions",
                "Cochlea and Three Fluid Chambers", "Circumvallate Papilla and Trench", "Auricle: Helix and Lobule",
                "Lacrimal Sac and Nasolacrimal Duct", "Splenic Pulp Islands and Trabeculae",
                "Nasal Conchae and Air Channels", "Intestinal Villi and Lymphoid Patch",
                "Patella and the Tapered Patellar Ligament", "Liver Lobes and Gallbladder",
                "Elbow Joint Capsule and Bone Ends", "Nail Root and Lunula", "Oblique Ureter Entry",
                "Asymmetric Lung Fissures", "Epiglottis in Two Positions", "Vertebral Canal Section",
                "Soft palate and uvula", "Colon and Small Intestine", "Xiphoid and costal junctions",
                "Pancreas Tail and Spleen", "Heart valve and chordae fan", "Hip socket and cartilage rim",
                "Optic Disc and Vessels", "Empty and Full Bladder", "Three semicircular canals",
                "Upper molar and three roots", "Unequal Diaphragm Domes", "Pylorus and Duodenum",
                "Plantar Fascia and Foot Arch", "Pancreatic and Bile Ducts", "Thyroid Lobes and Isthmus",
                "Carpal Tunnel Cross-Section",
                "Jogging Heart", "Clever Brain in Glasses", "Lungs Like Two Trees", "Rumbling Tummy",
                "Two Kidney Bean Friends", "Superhero Liver", "Skull in Profile", "Rib Cage X-Ray", "Hand Bones X-Ray",
                "Foot Bones in a Sock Shape", "Spine Poster with Colours", "Blue Eye with Long Lashes",
                "Ear Full of Music", "Giant Sneeze", "Tongue Sticking Out", "Brushing the Big Front Teeth",
                "See-Through Torso Model", "Heartbeat on a Monitor", "Anatomical Heart in Bloom", "Brain Maze",
                "Folded Intestine Snake", "Pelvis Bone Butterfly", "Knee Meets a Reflex Hammer", "Flexing Strong Arm",
                "Inky Fingerprint", "Eye Test Letter Chart", "Stethoscope on a Heart", "Brain Scan Slice",
                "Smile with Shiny Braces", "Weightlifting Brain", "Dog Bone and a Femur", "Five Toes and a Plaster",
                "Windpipe Saxophone", "Nose Smelling a Rose", "Skeleton Waving Hello", "Baby Teeth in a Row",
                "Heart Lifting Dumbbells", "Brain on a Bicycle", "Lungs Blowing a Trumpet", "Stomach Roller Coaster",
                "Kidney Bean Bath Time", "Liver Cleaning Windows", "Skull with Flower Crown", "Ribs as a Xylophone",
                "Eyeball Hot Air Balloon", "Ear Shaped Snail", "Nose Detective Smells Pie", "Tooth King on a Throne",
                "Toothbrush and a Giant Molar", "Intestine Hedge Maze", "Hand Bones Waving Hello",
                "Spine Train on the Track", "Foot Kicking a Football", "Muscle Arm Wrestling Octopus",
                "Skeleton Playing Drums", "Heart Plumbing with Pipes", "Pancreas Candy Factory",
                "Bladder Water Balloon Toss", "Blood Red Cell Ferris Wheel", "Tongue Water Slide",
                "Brain Gym Jump Rope", "X Ray Cat and Its Bones", "Gallbladder Green Pear",
                "Two Hearts Sharing Earphones", "Eye Lashes at the Salon", "Skeleton Dog Digging",
                "Hair Under a Giant Comb", "Doctor Listening to a Tummy", "Cheek Blush Apples",
                "Nerves as Christmas Lights", "Knee Joint Robot Repair", "Yawning Mouth Cave",
                "Appendix the Little Worm", "Skin Under the Sun Cream", "Ghost X Ray Checkup", "Hiccup Frog Tummy",
                "Jaw of Dominoes", "Immune Tonsil Gatekeepers", "Belly Button Galaxy", "Fingers Dressed for Winter",
                "Hip Bone Rocking Horse", "Heart Umbrella for Lungs", "Shadow Puppet Hands", "Snore Nose Trombone",
                "Lung Butterfly in a Garden", "Brain Jigsaw Puzzle" }));
            // None of them is a level of another theme (the emojis' brain, lungs, eye and tooth): every level name is its own.
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "organs").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("organs", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // 48 x 48, every cell filled: an organ as in an
                // anatomy chart, on a pale clinic blue.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette, Does.Contain("#d8ecf2"), e.LevelId + ": the chart's blue");
                Assert.That(level.Picture.Palette.Length, Is.InRange(4, 9));
            }
        }

        [Test]
        public void TheHospitalIsTwentyFourHospitalThingsByDifficulty()
        {
            LevelPack pack = StarterPack.ReadHospital();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.HospitalIds));
            ThemeDefinition hospital = Themes().Find("hospital");
            Assert.That(hospital.Name, Is.EqualTo("Hospital"));
            Assert.That(hospital.LevelIds, Is.EqualTo(StarterPack.HospitalIds), "the theme is the two hundred, the easiest first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "organs").Skip(1).First(), Is.EqualTo("hospital"), "on the shelf, after Organs");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EquivalentTo(new[] { "Hospital Bed", "Wheelchair",
                "Stretcher", "Drip Stand", "Heart Monitor", "First Aid Kit", "Medicine Bottle", "Scalpel",
                "Surgical Mask", "Medical Gloves", "Operating Lamp", "Blood Bag", "Plaster Cast", "Arm Sling",
                "Defibrillator", "Oxygen Tank", "Eye Chart", "Reflex Hammer", "Blood Pressure Cuff", "Walking Frame",
                "Baby Incubator", "MRI Scanner", "Helipad", "Hospital Gown", "Pulse Oximeter", "Ultrasound Cart",
                "Rolling Privacy Screen", "Suture Tray", "Audiometry Booth", "Digital Platform Scale",
                "Adjustable Examination Chair", "CT Scanner Ring", "Sterile Transport Case",
                "Isolation Room Observation Window", "Medicine Drawer Cart", "Color Triage Wayfinding Board",
                "Bedside Call Button", "Surgical Cap Cabinet", "Infant Length Measuring Board", "Portable Ventilator",
                "Gait Therapy Parallel Bars", "Maternity Bassinet Cart", "Specimen Drop-Off Window",
                "Hospital Garden Therapy Path", "Stretcher Elevator", "Tilting Magnetic Rehab Board",
                "Height-Sorted Crutch Rack", "Daylight Ceiling Panel", "Pediatric Bead Play Wall",
                "Fold-Out Over-Bed Meal Table", "Ceiling-Rail Patient Lift Sling", "Roll-In Shower",
                "Handwashing Pictogram Wall", "Prosthetic Fitting Platform", "Accordion-Base Exam Table",
                "Bedside Pitcher and Cup Stand", "Two-Height Reception Counter",
                "Companion Chair Unfolding into a Daybed", "Pediatric Mural Corridor",
                "Transparent Teaching Joint Models Box", "Adjustable Wrist Orthosis Model",
                "Transfer Platform Height Indicator", "Touchless Hallway Bin", "Visitor Meeting Corner",
                "Three-Slot Glove Box Wall Rack", "Sliding Occluder Training Glasses",
                "Adjustable Physio Foot Platform", "Wrist Motion Angle Training Model",
                "Raised Cable Bridge beside an ICU Bed", "Toy X-Ray Hand Model", "Pediatric Queue Number Board",
                "Breathing Exercise Device with Three Indicators", "Two-Pocket Room Name and Visiting Card",
                "Radiology Apron Flat Storage Rack", "Wristband Printer and Color Bins",
                "Pediatric Height Chart and Animal Slider", "Two Waiting Chairs and Shaded Armrests",
                "Ward Courtyard Window and Low Reading Bench", "Ward Corridor with Three Guide Stripes",
                "Supply Cabinet and Color Cards", "Bedside Panel and Indicator Buttons",
                "Ward Laundry Cart with Two Bags", "Exam Stool with Five-Spoke Base",
                "Rehab Parallel Bars and Floor Markings", "Nurses Station and Patient Room Plan",
                "Pneumatic Capsule and Wall Socket", "Audiometry Booth and Thick Door Seal",
                "Rehab Pedal, Straps and Return Spring", "Visitor Sleeper Chair and Open Footrest",
                "Pharmacy Bins behind a Sliding Label Rail", "Emergency Waiting Screen with Three Numbers",
                "Hospital Recycling Bins and Texture Marks", "Specimen Window and Steel Ledge",
                "Exam Form Hook and Face Shield", "Pharmacy label magnetic arms", "Physio Foam Balancers",
                "Elbow soap lever and basin", "Ambulance Stretcher Path", "Child Wristband Size Card",
                "Physio Elastic Band Guide", "Eye Exam Rotating Occluder", "Patient Chair Footrest",
                "Bedside Tray Spreading Base", "Rehab Course Surface Divider", "Waiting Room Shade Screen",
                "X-Ray Waiting Room", "Rehab dual force step plates", "Hospital Garden Crossing",
                "Cold-Chain Box Meter", "Lit Vision Test Rings", "Fluid Chart Sliding Marker",
                "Hearing Booth Occupied Light", "Infant Measuring Mat", "Exam Lamp Lowering Shield",
                "Hospital with a Red Cross", "Ambulance with Its Lights On", "Kind Nurse with a Heart",
                "Doctor Listening to Teddy", "Syringe and a Vaccine Vial", "Tower of Colourful Pills",
                "Broken Leg in Traction", "Flowers on the Bedside Table", "Newborn in a Blanket",
                "Skeleton in the X-Ray Room", "Plaster Strips in a Pattern", "Pharmacy Green Cross Sign",
                "Get Well Balloons", "Dentist Chair with a Lamp", "Masked Surgeons Looking Down",
                "Goldfish in the Waiting Room", "Thermometer under the Tongue", "Helicopter on the Roof",
                "Wheelchair Race Champion", "Blood Donor Smiling Drop", "Bandaged Mummy Patient", "Ward of Three Beds",
                "Robot Helper with Medicine", "Ice Pack on a Bumped Head", "Cat Nurse with a Clipboard",
                "Window with a Paper Rainbow", "Ear Check with a Light", "Fruit Jelly Hospital Tray",
                "Crossed Crutches Emblem", "Lift to the Children Ward", "Doctor Bag with Gold Clasp",
                "Sleeping Patient and a Moon", "Smiling Tooth with Floss", "Medical Snake Staff",
                "Kid with a Lollipop Reward", "Warm Soup in a Hospital Bowl",
                "Hospital on a Sunny Hill", "Teddy with an Arm Sling", "Medicine Cabinet Mirror",
                "Paramedics Carry a Stretcher", "Waiting Room Aquarium", "Nurse Pushing a Giant Pill",
                "Cactus Needle Nurse", "Rooftop Helipad at Night", "Baby Feet Footprints", "Doctor Giraffe Too Tall",
                "Parrot with a Beak Bandage", "X Ray of a Present", "Flu Shot Superhero", "Chicken Pox Dots Kid",
                "Sneezing Elephant Tissue", "Hospital Cook Soup Cart", "Kids Ward Ceiling Stars", "Ostrich Neck Brace",
                "Get Well Card Wall", "Robot Surgeon Steady Hands", "Big Plaster on the Moon",
                "Lion Gets a Haircut Check", "Hospital Gift Shop Shelf", "Mouse in a Plaster Cast",
                "Nebulizer Dragon Mask", "Bandaged Umbrella Repair", "Hospital Laundry Sheet Ghost",
                "Snowman with a Cold", "Ambulance Boat in a Canal", "Nurse Station Night Shift",
                "Stork Flying over Hospital", "Sloth on a Hospital Trolley", "Vitamin Fruit Parade",
                "Turtle with a Cracked Shell", "Hospital Bracelet Tag", "Dental Chair Crocodile",
                "Heart Beat Fireworks", "Doctor Fox House Call", "Recovery Room Jigsaw Time", "Ladybugs in a Cot",
                "Physio Ball Balance Bear", "Medicine Spoon and Honey", "Hospital Corridor Race Cars",
                "Snake Wearing Long Plaster", "Hospital Window Cat Visitor", "Blood Donor Cookie Break",
                "Operating Lamp Flower", "Doctor on Roller Skates", "Measuring a Baby Elephant",
                "Hospital Bus Stop in Snow" }));
            // None of them is a level of another theme (the emojis' stethoscope, syringe and hospital, the ambulance, the
            // nurse and the doctor): every level name is its own.
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "hospital").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("hospital", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // 48 x 48, every cell filled: a hospital thing on
                // the pale mint of the wards.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette, Does.Contain("#d3ece2"), e.LevelId + ": the wards' mint");
                Assert.That(level.Picture.Palette.Length, Is.InRange(4, 9));
            }
        }

        [Test]
        public void TheSchoolIsTwentyFourSchoolThingsByDifficulty()
        {
            LevelPack pack = StarterPack.ReadSchool();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.SchoolIds));
            ThemeDefinition school = Themes().Find("school");
            Assert.That(school.Name, Is.EqualTo("School"));
            Assert.That(school.LevelIds, Is.EqualTo(StarterPack.SchoolIds), "the theme is the two hundred, the easiest first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "hospital").Skip(1).First(), Is.EqualTo("school"), "on the shelf, after Hospital");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EquivalentTo(new[] { "Chalkboard", "School Desk",
                "School Bell", "Pencil Case", "Eraser", "Pencil Sharpener", "Ruler", "Protractor", "Set Square",
                "Glue Stick", "Lunch Box", "Locker", "Water Bottle", "Exercise Book", "Ring Binder", "Stapler",
                "Paint Palette", "Easel", "Bookcase", "Report Card", "Gold Star", "Flagpole", "Hopscotch", "Beaker",
                "Bead Abacus", "Chalk Box", "Rotating Letter Wheel", "Half-Open Classroom Blinds",
                "Class Calendar Pockets", "Paper and Scissors Stand", "Classroom Reading Rug", "Felt Board Shapes",
                "Audio Attendance Chart", "Music Classroom Note Board", "Clear Place-Value Blocks",
                "Paper Punch Filing Corner", "Rotating Earth Globe", "Classroom Door Name Strip",
                "Paper Fraction Strips", "Science Class Circuit Board", "Read-Aloud Sound Cards",
                "Art Class Drying Rack", "Class Group Duty Board", "Garden Plant Journal Stand",
                "Chalk Dust Trough Cross Section", "Sliding Colored Reading Ruler", "Embossed Plaque Rubbings",
                "Three-Filter Shadow Screen", "Fountain-Pen Ink Chromatography", "Rolling Paper Theatre Script",
                "Magnetic Map Puzzle Board", "Tabletop Pulley Demonstration", "Hanging Gym Mat Rack",
                "Punctuation Tokens Between Word Cards", "Tilted Prism Light Path",
                "Folding Classroom Discussion Table", "Two-Color Attendance Magnets",
                "Coding Class Forward-and-Turn Path", "Stacked Transparent Soil Profile",
                "Magnetic Sentence-Part Strip", "Paper Strip Wind Gauge", "Water Level Demonstration Bottle",
                "Accessible School Stairwell Map", "Adjustable Wide-Grip Art Brush",
                "Classroom Spring Extension Demonstration", "Teacher Wheel with Clock and Fractions",
                "Fold-Out Color Matching Foil", "Separable Earth-Layer Halves", "Clay Tablet Impression in Sand",
                "Paper Pointer Tracing a Vibration", "Daily Homework Cubbies", "Two L-Shaped Art Viewfinder Cards",
                "Three Object Silhouette Memory Cards", "Tabletop Water Cycle Model",
                "Classroom Cubby and Backpack Hook", "Magnetic Coastline Template", "Two Thermal Expansion Models",
                "School Rain Gauge and Record Card", "Four Rows of Sliding Task Cards",
                "Portable Stage and Interlocking Stairs", "Pinned Drawing on a Rail",
                "Rotating Picture and Word Board", "Fold-Out Study Desk Divider",
                "Ceramics Class and Three Clay Impressions", "Composition Book and Handwriting Lines",
                "Attendance Board with Three Magnet Slots", "Outdoor Lesson Circle with Five Seats",
                "Science Desk and Lower Oval Tray", "Locker and Three Gym Shoes", "Sliding Name Attendance Strip",
                "Fraction Pockets with Three Cards", "School Weather Display with Folding Wings",
                "Low Classroom Sensory Drawer", "Project Display Twine and Three Clips", "Seedling Height Chart",
                "Window Plant Measure", "Supply Box Name Slot", "Desk Corner Pencil Trap", "Classroom Door Magnets",
                "School Loan-Card Separator", "World map removable grips", "Two Spaced Classroom Chairs",
                "Classroom coat rack heights", "Multiplication answer strips", "Double semicircle angle card",
                "Atlas with Magnetic Bars", "Triangular Prism Turn Cards", "Syllable Gap Slider",
                "Canteen Queue Front Arrow", "Classroom Chart Dividers", "Class Library Slip Tray",
                "School Shadow Puppet Handle", "Classroom Window Color Cards", "Proverb Tile Two Empty Slots",
                "Stuffed Red Backpack", "Apple on a Pile of Books", "Three Classmates Waving",
                "Crayon Box Standing Open", "Erupting Volcano Experiment", "Spelling Bee Champion",
                "Paper Planes in Class", "Times Table Seven Poster", "Recess Football Match", "Library Corner Bean Bag",
                "Goldfish Bowl on the Desk", "Chemistry Class Goggles", "Lost Tooth in the Classroom",
                "Globe and a Toy Plane", "Triangle and Drum Lesson", "Snowball Fight at Break Time",
                "Lemonade and Cookies Lunch", "Coloured Chalk Rainbow", "Playground Slide and Swing",
                "Report with an A Plus", "Bell Rings for Home Time", "Zebra Crossing Lollipop Lady",
                "Sandpit Castle and a Spade", "Sharpened Pencil Rocket", "Autumn Walk to School",
                "Frog in the Science Jar", "Skipping Rope in the Yard", "Christmas Play Star Costume",
                "Friendship Handprint Tree", "Magnet Letters on a Fridge", "Chess Club Knight",
                "Clay Dinosaur on a Desk", "Umbrellas at the School Gate", "Sleepy Student on a Desk",
                "Paint Pots and a Brush", "Hopscotch on the Playground",
                "Yellow School Bus Front", "Art Room Paint Splash", "Recorder Concert Trio", "School Camp Tent",
                "Ruler and Triangle Castle", "Hamster in the Classroom", "Snack Time Juice Box",
                "Library Corner Caterpillar", "Kids in a Cardboard Rocket", "Blackboard Full of Doodles",
                "PE Class Hoop Octopus", "Glue Stick and Scissors", "Costume Day Little Pirate",
                "Measuring Height on the Door", "Crossing Duck Family", "Magnifier over an Ink Blot",
                "Maths Cubes Staircase", "Singing Assembly Hall", "Bike Shed Rainbow Row", "Nature Table Treasures",
                "Snow Day Closed Gate", "Teacher Owl Flash Cards", "Tug of Yarn Knitting Club", "Solar System Mobile",
                "Sports Day Sack Race", "Lunch Tray Smiley Food", "Bee Spelling Flowers", "Paper Chain Snowmen",
                "Calculator Robot Pal", "Puddle Jump at Break", "Science Fair Ribbon Plant", "School Guitar Lesson Cat",
                "Times Table Ladybugs", "Hallway Coat Pegs", "Parachute Game Circle", "Wobbly Stack of Chairs",
                "Goodbye Summer School Sun", "Abacus on a Windowsill", "School Photo Say Cheese",
                "Compass Drawing Flower", "Show and Tell Tarantula", "Wind Chime of Spoons", "Fire Drill Line Up",
                "Origami Fox and Frog", "Geography Volcano Map", "Homework Eaten by the Dog", "Hopscotch Frog Champion",
                "Choir Bird on a Music Stand", "Class Jar of Ladybird Beans", "Umbrella Dance Rehearsal" }));
            // None of them is a level of another theme (the emojis' pencil, backpack and books, the globe, the school bus,
            // the schoolhouse and the teacher): every level name is its own.
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "school").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("school", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // 48 x 48, every cell filled: a school thing on
                // the pale yellow of the classroom wall.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette, Does.Contain("#f4ecc8"), e.LevelId + ": the classroom wall");
                Assert.That(level.Picture.Palette.Length, Is.InRange(4, 9));
            }
        }

        [Test]
        public void TheUniversityIsTwentyFourUniversityThingsByDifficulty()
        {
            LevelPack pack = StarterPack.ReadUniversity();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.UniversityIds));
            ThemeDefinition university = Themes().Find("university");
            Assert.That(university.Name, Is.EqualTo("University"));
            Assert.That(university.LevelIds, Is.EqualTo(StarterPack.UniversityIds), "the theme is the two hundred, the easiest first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "school").Skip(1).First(), Is.EqualTo("university"), "on the shelf, after School");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EquivalentTo(new[] { "Diploma", "Lecture Hall", "Lectern",
                "Graduation Gown", "Campus Gate", "Dormitory", "Student ID Card", "Thesis", "Erlenmeyer Flask",
                "Bunsen Burner", "Molecule Model", "Projector Screen", "Laurel Wreath", "University Crest",
                "Desk Lamp", "Scientific Calculator", "Whiteboard", "Campus Map", "Bike Rack", "Pipette",
                "Periodic Table", "Lanyard", "Noticeboard", "College Pennant", "Specimen Transport Cart",
                "Seminar Seating Plan", "Campus Direction Board", "Observatory Dome Console",
                "Student Society Poster", "Greenhouse Data Panel", "Workshop Laser Table", "Campus Rainwater Plan",
                "Geology Field Bag", "Campus Exhibition Corridor", "Thesis Defense Table",
                "Plant Specimen Drying Press", "Campus Radio Booth", "Lab Cabinet Booking Screen",
                "Architecture Studio Section Model", "Student Project Fair Booth", "Campus Shuttle Stop",
                "Registration Week Queue Kiosk", "Exchange Program Notice Table", "Graduation Procession Route Sign",
                "Fold-Away Lecture Seat Tablet", "Archaeology Finds Bag Grid", "Miniature Engineering Wind Tunnel",
                "Filming Room Directional Tape", "Anechoic Wedge Chamber", "Design School Material Sample Fan",
                "Communal Campus Kitchen Island", "Stage Lighting Rail Model", "Measured Study Garden Plot",
                "Color-Coded Elective Timetable", "Modular Campus Library Seating", "Three-Panel Campus Poster Table",
                "Wall of Rolled Campus Plans", "Sliding Slope Geology Model", "Right-Angle Rock Sample Case",
                "Acoustic Diffuser Sample Shapes", "Portable Terrace Teaching Board Lock",
                "Campus Clubs Notice Prism", "Accessible Lecture Hall Side Route",
                "Virtual Studio Camera Booth Section", "Four-Square Field Ecology Quadrat",
                "Adjustable Campus Sketch Stand", "Three-Story Structural Vibration Model",
                "Headphones and Frequency Lesson Chart", "Campus Workshop Tool Loan Boxes",
                "Architecture Studio Solar Shadow Model", "Nested Shared Presentation File Racks",
                "Folding Field Rain Cover and Notebook Desk", "Historic Audio Route Classroom Map",
                "Two-Layer Bend Test in a Clear Form", "Experimental Forest and Diameter Tags",
                "Archaeology Sample Windows and Grid Strings", "Model Bridge and Center Load",
                "Student Club Stalls in the Courtyard", "Course Registration and Two Queues",
                "Campus Radio and Round Microphone", "Geology Thin Sections and Lightbox",
                "Flat Files for Fine Arts Paper", "Lecture Hall Stairs and Central Stage",
                "Residence Study Tables around a Courtyard", "Study Room Reservation Display",
                "Studio Model with Six Contour Layers", "Corridor Case with Two Posters",
                "Electronics Lab Bench and Probe Hanger", "Dormitory Key Desk with Three Drawers",
                "Botanical Herbarium Press and Label", "Reversible Whiteboard on a Thin Stand",
                "Campus Wayfinding with Three Routes", "Student Club Equipment Cage and Hooks",
                "Lecture Hall Folding Tablet Arms", "Dual-Channel Hydraulics Lab", "Graduation Robe and Caps",
                "Student Club Stub Sorter", "Hydraulics Pipe Elbow", "Material Flex Test Sheet",
                "Stage Light and Curtain Box", "Two-Shadow Building Study", "Campus Dorm Model",
                "Electronics Bench Probes", "Architecture Studio Rail", "Lecture Screen Straps",
                "Lecture Camera and Mic", "Exchange Office Color Map", "Project Display Hook Strip",
                "Attendance Card Split Guide", "Photo Contest Curtain", "Community Bookshelf Band",
                "Campus Door Arrow Tablet", "Magnetic pendulum endpoints", "Today's Campus Route",
                "Caps Thrown into the Air", "Proud Graduate Portrait", "Owl Professor with a Scroll",
                "Ivy-Covered College Hall", "All-Night Study Lamp", "Rowing Team in a Long Boat",
                "Skateboarder on Campus Steps", "Coffee and Lecture Notes", "Chemistry Flask Explosion",
                "Dorm Bunk Beds", "Banner of Shield and Lion", "Exam Hall Clock and Desks",
                "Bicycle with a Book Basket", "Philosopher Statue Thinking", "Rocket Club Model Launch",
                "Globe Trotter Exchange Bag", "Debate Club Podiums", "Student Band in a Garage",
                "Physics Pendulum Swing", "Mascot Bulldog in a Jersey", "Library Ladder and a Student",
                "Robot Arm Engineering Lab", "Astronomy Night on the Roof", "Law Scales on a Book",
                "Nursing Student with a Dummy", "Painting Class Easel Circle", "Ancient Pot Dig Site",
                "Frisbee on the Quad", "Lab Coats on Pegs", "First Day Campus Map Bear", "Golden Trophy of Knowledge",
                "Beaker Coffee with Foam", "Marching Band Tuba", "Campus Squirrel and a Bagel", "Solar Race Car Team",
                "Heart Model in the Classroom",
                "Clock Tower over the Quad", "Hedgehog in a Lecture Hall", "Wind Tunnel Model Plane",
                "Roommates and a Goldfish", "Geology Rock Hammer", "Language Lab Parrots", "Lab Glove Thumbs Up",
                "Campus Bus in the Rain", "Traffic Cone Statue Prank", "Orchestra Cello Practice",
                "Trebuchet Engineering Test", "Cheer Squad Pom Poms", "Anatomy Skeleton in a Scarf",
                "Hackathon Pizza Pile", "Law Library Gargoyle", "Telescope Time Cat Student",
                "Student Market Plant Sale", "Drama Masks Spotlight", "Barista Physics Foam Atom",
                "Snowball Fight on Campus", "Graduation Duck Parade", "Marine Biology Touch Tank",
                "Jazz Club Saxophone Night", "Dorm Window Lights", "Economics Piggy Graph", "Fencing Club Duel",
                "Solar Oven Cookie Test", "Student Radio Foxes", "Mountain of Essay Paper", "Breakfast Club Toaster",
                "Ivy Gate at Autumn", "Glowing Jellyfish Lab", "Student Juggling Deadlines", "Archery Club Bullseye",
                "Poster Wall of Clubs", "Microchip City Skyline", "Statistics Dice Tower", "Robot Football Semi Final",
                "Paper Cup Coffee Queue", "Professor Moustache Portrait", "Library Fines Dragon",
                "Climbing Society Wall", "Ethics Debate Scarecrows", "Film Class Clapper Cat",
                "Quantum Cat in Two Boxes", "Dean Opening a Time Gate", "Volleyball Net Seagull",
                "Laundry Day Mountain", "Exam Luck Gnome", "Thermos on the Lab Bench" }));
            // None of them is a level of another theme (the emojis' graduation cap, microscope, lab coat, petri dish and
            // goggles, Space's telescope, the clocks' clock tower, the library and School's easel): every level name is its own.
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "university").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("university", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // 48 x 48, every cell filled: a university thing
                // on a pale lavender.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette, Does.Contain("#e2def0"), e.LevelId + ": the pale lavender");
                Assert.That(level.Picture.Palette.Length, Is.InRange(4, 9));
            }
        }

        [Test]
        public void TheFactoryIsTwentyFourFactoryThingsByDifficulty()
        {
            LevelPack pack = StarterPack.ReadFactory();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.FactoryIds));
            ThemeDefinition factory = Themes().Find("factory");
            Assert.That(factory.Name, Is.EqualTo("Factory"));
            Assert.That(factory.LevelIds, Is.EqualTo(StarterPack.FactoryIds), "the theme is the two hundred, the easiest first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "university").Skip(1).First(), Is.EqualTo("factory"), "on the shelf, after University");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EquivalentTo(new[] { "Conveyor Belt", "Bottling Line",
                "Smokestack", "Pulley", "Pallet Jack", "Oil Can", "Cardboard Box", "Lathe", "Drill Press", "Anvil",
                "Welding Mask", "Pressure Gauge", "Control Panel", "Time Clock", "Overhead Crane", "Crucible",
                "Steel Coil", "Storage Tank", "Cooling Tower", "Shipping Container", "Loading Dock", "Sewing Machine",
                "Ear Defenders", "Pipe Valve", "Foam Cutting Bench", "Label Printing Drum",
                "Transparent Mold Chamber", "Paint-Line Hangers", "Stamping Die", "Oven Roller Line",
                "Parts Counting Tray", "Stacked Sieving Machine", "Folding Carton Feed Line", "Robot Inspection Cell",
                "Bottle Capping Table", "Sheet-Metal Press Brake", "Tube-Squeeze Filling Head",
                "Clear-Sheet Thickness Gauge", "Wire Spool Winding Line", "Rotary Drying Drum",
                "Belt Sanding Station", "Honeycomb Cardboard Expander", "Box Palletizing Gripper",
                "PCB Pick-and-Place Head", "Open Glass Bulb Blow Mold", "Centrifugal Pipe Casting",
                "Stepped Wire Drawing Dies", "Paper Pulp Felt and Roller Line", "Tire Tread Vulcanizing Mold",
                "Electrostatic Powder Coating Booth", "Magnetic Flake Conveyor Separator",
                "Rotary Dust Extraction Arm", "Air-Float Glass Rotation Table", "Textile Stenter Chain Frame",
                "Textile Color Printing Drums", "Media Finishing Drum Cutaway", "Paired Veneer Glue Rollers",
                "Bottle Inspection Light Ring", "Ceramic Tile Spacing Gripper", "Hanging Pasta Drying Cabinet",
                "Parts Rack over Plating Bath", "Laser-Cut Sheet Sorting Tray", "Bucket Belt Grain Elevator",
                "Three Rollers over Layered Sheet", "Ceramic Glaze Dipping Line",
                "Circular Cord Braider with Bobbins", "Carton Divider Grid Inserter", "Glass Bottle Annealing Tunnel",
                "Optical Glass Sorting Gate", "Vertical Hose Extrusion Cooling Bath",
                "Film Web Guide with Three Edge Sensors", "Double-Groove Carton Creasing Rollers",
                "Vibrating Screen for Foundry Sand", "Bakery Tray Turnover Hook",
                "Rubber Sheet through De-Airing Rollers", "Chocolate Enrober and Twin Curtains",
                "Paper Pulp on a Draining Mesh", "Float Glass on a Molten Tin Bath", "Ceramics on a Sintering Tray",
                "Cold Wire Drawing through Three Dies", "Tin Can Seam and Roller Table",
                "Pallet Inspection between Light Gates", "Glass Line and Air-Cushion Nozzles",
                "Oil-Water Separator and Single Baffle", "Bottle Label Inspection Rollers",
                "Tile Molds and a Three-Lane Conveyor", "Glass Cutting Table and Rail Head",
                "Enclosed Laser Scan Cabinet", "Polishing Tumbler and Mixed Media", "Sheet Shear and Back Stop",
                "Air Caster Load Platform", "Factory Floor Cable Channel Junction", "Glaze Bath and Three Cup Forks",
                "Weaving Loom Shuttle and Warp", "Foam Block Safety Buffer", "Flat carton folding template",
                "Pallet Transfer Turntable", "Filling Line Photoeyes", "Glass Corner Damping Pad",
                "Textile Hem Guide Foot", "Polishing Stand Rollers", "Suction Cups Place a Card",
                "Color Sensor Dark Backdrop", "Glass Jar Toothed Guides", "Right-Angle Conveyor",
                "Rotary tool head three slots", "Side LED Scratch Check", "Fruit Weight Sorting Line",
                "Metal swarf oil separator", "Smooth and Grooved Rollers", "Paint Hopper Drip Catch",
                "Half-Drum Part Turnover", "Three Elastic Pockets", "Crate-Sorting Rollers",
                "Factory at Sunrise", "Gumdrop Machine", "Robot Arms Building a Car", "Chocolate River Pouring",
                "Teddy Bears on the Line", "Big Red Emergency Button", "Workers Changing Shifts", "Cookie Cutter Press",
                "Forklift Carrying Crates", "Steam Whistle at Noon", "Gears Inside a Glass Case",
                "Bottles of Orange Soda", "Glassblower and a Red Vase", "Giant Yarn Spools",
                "Jam Jars with Gingham Lids", "Toy Robots Coming off a Belt", "Hot Steel Ladle Pour", "Paper Roll Mill",
                "Hard Hat Lunch Break", "Recycling Bale of Cans", "Candle Dipping Rack", "Magnet over a Scrap Car",
                "Shoe Factory Sneaker", "Warehouse Shelves of Boxes", "Tin Truck Spray Booth", "Ice Cream Cone Filler",
                "Lightbulb Testing Panel", "Pasta Machine Ribbons", "Worker Cat on a Hoist",
                "Smoke Ring Chimney Chorus", "Big Cheese Wheel Press", "Paint Mixing Vats", "Umbrella Assembly Hooks",
                "Oven Full of Gingerbread", "Inventor and Blueprint Bot", "Balloon Factory Blow-Up",
                "Crayon Factory Rainbow Line", "Moon Cheese Mine Works", "Robot Bees Honey Plant",
                "Sock Sorting Octopus", "Clouds Made to Order", "Duckling Quality Control",
                "Steel Mill Sparks at Night", "Bubble Wrap Popping Monkey", "Wooden Clog Workshop",
                "Gravity Ball Chute Maze", "Inflatable Flamingo Line", "Mirror Polishing Peacock",
                "Giant Magnet and Spoons", "Popcorn Silo Explosion", "Forest Pencil Sawmill",
                "Ice Lolly Freezer Tunnel", "Night Shift Owl Foreman", "Shampoo Bottle Parade", "Train Wheel Foundry",
                "Toothpaste Tube Filling", "Car Seat Fluff Machine", "Dominoes of Cereal Boxes",
                "Steam Organ Engine Hall", "Plush Shark Stitching", "Gear Shaped Cookie Cutter",
                "Kite Factory on the Cliff", "Tin Soldier Paint Line", "Giant Ladle of Soup Stars",
                "Hamster Powered Generator", "Paint Can Rainbow Spill", "Balloon Dog Assembly",
                "Chocolate Egg Wrapping", "Conveyor Belt Sushi Cats", "Rocket Engine Test Fire", "Umbrella Stripe Loom",
                "Bouncing Ball Inspector", "Wind Turbine Blade Hall", "Vending Machine Birth", "Glow Stick Mixing Room",
                "Brick Kiln and Dragon Helper", "Snow Shovel Forge", "Cardboard Box Fort Warehouse",
                "Perfume Fountain Filling", "Recycling Robot Arm Flower", "Bicycle Bell Tuning Mouse",
                "Cuckoo Spring Loading", "Rubber Boot Mould Press", "Tiny Town Snow Globe Shop",
                "Cotton Candy Cloud Vat", "Lunchtime Whistle Dinosaur" }));
            // None of them is a level of another theme (the emojis' factory, gear, wrench, oil drum and safety vest, the
            // construction forklift and hard hat, the robot arm and the punch card): every level name is its own.
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "factory").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("factory", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // 48 x 48, every cell filled: a factory thing on
                // a pale concrete grey.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette, Does.Contain("#e6e1d6"), e.LevelId + ": the concrete floor");
                Assert.That(level.Picture.Palette.Length, Is.InRange(4, 9));
            }
        }

        [Test]
        public void TheAirportIsTwentyFourAirportThingsByDifficulty()
        {
            LevelPack pack = StarterPack.ReadAirport();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.AirportIds));
            ThemeDefinition airport = Themes().Find("airport");
            Assert.That(airport.Name, Is.EqualTo("Airport"));
            Assert.That(airport.LevelIds, Is.EqualTo(StarterPack.AirportIds), "the theme is the two hundred, the easiest first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "factory").Skip(1).First(), Is.EqualTo("airport"), "on the shelf, after Factory");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EquivalentTo(new[] { "Boarding Pass", "Departure Board",
                "Passport", "X-Ray Scanner", "Metal Detector", "Jet Bridge", "Runway", "Baggage Tractor",
                "Luggage Trolley", "Pushback Tug", "Marshalling Wands", "Radar Screen", "Check-in Desk",
                "Neck Pillow", "Luggage Tag", "Boarding Stairs", "Hangar", "Jet Engine", "Seat Belt Sign",
                "Drinks Trolley", "In-Flight Meal", "Oxygen Mask", "Airplane Window", "Life Vest", "Apron Markings",
                "Baggage Sorting Carousel", "Priority Access Gates", "Runway Turnoff Lights", "Flight Map Display",
                "Aircraft Stand Alignment Panel", "Terminal Moving Walkways", "Aircraft Fuel Service Truck",
                "Boarding Lounge Seating", "Runway Observation Terrace", "Boarding Gate Wayfinding Kiosk",
                "Lost Baggage Service Shelf", "Arrivals Welcome Bench", "Terminal Visitor Welcome Display",
                "Runway Approach Light Array", "Apron Ground Power Cart", "Aircraft Wing Deicing Truck",
                "Top View of a Runway Inspection Vehicle", "Terminal Bus Shelter",
                "Baggage Container Loading Platform", "Red and White Approach Angle Lights",
                "Cabin Luggage Sizer at the Counter", "Counterweighted Terminal Bag Locker",
                "Colored Transfer Corridor Stripe", "Accessible Aircraft Boarding Lift", "Oversize Baggage Ski Rack",
                "Gate Play Area Runway Model", "Chocked Aircraft Wheel Close-up", "Pushback Crew Towbar and Cones",
                "Terminal Rainwater Parking Canopy", "Gate Change Board with Both Codes",
                "Domestic and International Wayfinding", "Nested Loan Wheelchairs",
                "Maintenance Tire and Rim Section Rack", "Flatbed Baggage Cart",
                "Aircraft Cleaning Platform with Twin Wipers", "Ground Air Conditioning Hose",
                "Lower Return Conveyor for Baggage Trays", "Runway Visibility Sensor Heads",
                "Quiet Departures Waiting Zone", "Curved Baggage Scan Portal", "Boarding Gate with Three Queues",
                "Rebooking Desks and Queue Number Board", "Oversize Baggage Belt for Bicycle Boxes",
                "Aircraft Wash Bay with Water Recovery", "Snowy Taxiway Reflector Posts",
                "Arrivals Item Pickup under One Light Strip", "Windsock and Semicircular Service Road",
                "Two-Level Air Cargo Pallet Transfer", "Three Runway-View Windows from a Small Terminal",
                "Controlled Service Road Crossing", "Second Taxi Exit near the Far End",
                "Belt Loader at an Aircraft Hold", "Night Runway Stop Bar",
                "Transfer Corridor between Terminal Piers", "Aircraft Potable Water Service Stand",
                "Four Marked Light-Aircraft Tiedowns", "Terminal Bus Route to a Remote Stand",
                "Night Stand and Two Apron Floodlights", "Arrivals with Baggage Carousel and Bridge",
                "Terminal with Two Control Lanes", "Baggage Cart Coupling Hooks",
                "Runway Holding Point with Four Yellow Lines", "Apron Wheel Chock Station",
                "Airport Snowplow and Low Blade", "Two-Sided Terminal Timetable",
                "Yellow Cones from a Departing Aircraft", "Runway-End Arrestor Bed Blocks",
                "Coiled Cable at Ground Power Station", "Visual Docking Guidance and Nose Markings",
                "Stepped baggage handoff", "High and Low Pallet Routes", "Two-Level Terminal Seating",
                "Apron Power Cart Chocks", "Revolving Terminal Entrance", "Crossed Closed Taxiways",
                "Baggage Loading Route", "Two-Height Boarding Bridges", "Windsock Visibility Sensor",
                "Apron Water Hose Reel", "Night stand number and cones", "Baggage Train Lock Pin",
                "High and Low Terminal Signs", "Jetway Window Docking Mark", "Closed Grass Runway Wedge",
                "Inset Amber Service Lights", "Tower Balcony Wind Indicator", "Apron Gate Badge Reader",
                "Passenger Lift Support Pads", "Winter Tug Heated Windshield",
                "Jet Taking Off at Sunset", "Control Tower in the Clouds", "Suitcase Covered in Stickers",
                "Pilot with Golden Stripes", "Kids Watching Planes Land", "Globe Circled by a Plane",
                "Happy Airplane Face", "Cat in a Travel Carrier", "Paper Map and a Camera", "Little Propeller Plane",
                "Traveller Asleep at the Gate", "Snow Plane with a Red Nose", "Neon Terminal Arrow Sign",
                "Helicopter on a Yellow Pad", "Radar Dish Turning", "Runway Lights at Night", "Flight Attendant Waving",
                "Dog Sniffing a Suitcase", "Window Seat Above the Sea", "Tug Pulling a Jumbo Jet",
                "Balloons by the Tower", "Passport Stamp Collection", "Bears in the Cockpit",
                "Stack of Holiday Luggage", "Open-Nosed Cargo Plane", "Rainy Takeoff with Umbrella",
                "Penguin with a Boarding Pass", "Gate Number Five at Dawn", "Jumbo Jet Belly Overhead",
                "Sightseeing Biplane Loop", "Chef Loading Meal Boxes", "Arrivals Hug with Flowers",
                "Solar Plane Gliding", "Rainbow over the Runway", "Teddy Waiting on a Suitcase",
                "Wind Sock Against the Sky",
                "Jet over Snowy Peaks", "Baggage Carousel Hedgehog", "Air Traffic Parrot", "Airport Fire Truck Arch",
                "Propeller Close Up", "Cat Pilot in the Clouds", "Duty Free Giant Chocolate",
                "Passport Control Penguins", "Plane Shaped Vegetable Cart", "Security Scan Teddy",
                "Window Blind Sunrise Seat", "Runway Rabbits with Batons", "Lost Luggage Cactus",
                "Moon Landing Terminal", "Cloud Wash Plane Shower", "Flag Waving Welcome Crowd",
                "Seaplane in a Quiet Bay", "Kite Caught on a Wing", "Top View Jets on the Apron",
                "Snail Express Check In", "Night Cargo Moon Crates", "Airport Sniffer Beagle",
                "Glider over Patchwork Fields", "Coffee Cup Takeoff", "Giraffe at Low Ceiling Gate",
                "Snow Plough Convoy", "Hot Dog Stand Terminal Two", "Jet Bridge Caterpillar", "Parachute Mail Delivery",
                "Sleepy Koala Layover", "Helicopter Lifting a Piano", "Travel Pillow Flamingo", "Landing Gear Close Up",
                "Banner Plane Happy Day", "Tiny Plane in a Puddle", "Moustache Plane Poster", "Duck Crew Walking",
                "Balloon and Jet Race", "Waiting Cat on a Suitcase", "Runway Foxes at Dusk", "Mechanic in a Jet Engine",
                "Arrivals Board of Animals", "Zebra Crossing for Planes", "Inflight Movie Popcorn",
                "Umbrella Stand for Pilots", "Cloud Shaped Like a Plane", "Tower Wearing a Scarf",
                "Paper Plane Gate Zero", "Goose V over the Airfield", "Model Plane Rubber Band" }));
            // None of them is a level of another theme (the emojis' luggage, baggage claim, passport control, customs and
            // airplane, the aircraft's control tower and airliner and the weather's windsock): every level name is its own.
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "airport").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("airport", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // 48 x 48, every cell filled: an airport thing on
                // a pale sky blue (but the airplane window, whose cabin wall fills the board).
                AssertFull48x48(level);
                if (e.LevelId != "apt-airplane-window")
                    Assert.That(level.Picture.Palette, Does.Contain("#dbe9f4"), e.LevelId + ": the pale sky");
                Assert.That(level.Picture.Palette.Length, Is.InRange(4, 9));
            }
        }

        [Test]
        public void TheLibraryIsTwentyFourLibraryThingsByDifficulty()
        {
            LevelPack pack = StarterPack.ReadLibrary();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.LibraryIds));
            ThemeDefinition library = Themes().Find("library");
            Assert.That(library.Name, Is.EqualTo("Library"));
            Assert.That(library.LevelIds, Is.EqualTo(StarterPack.LibraryIds), "the theme is the two hundred, the easiest first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "airport").Skip(1).First(), Is.EqualTo("library"), "on the shelf, after Airport");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EquivalentTo(new[] { "Library Card", "Atlas",
                "Date Stamp", "Reading Chair", "Study Carrel", "Quiet Sign", "Bookworm", "Bean Bag", "Card Catalog",
                "Bookshelf", "Bookends", "Book Drop", "Quill and Inkwell", "Book Cart", "Dictionary", "Comic Book",
                "Circulation Desk", "Barcode Scanner", "Magazine Rack", "Microfilm Reader", "Pop-Up Book",
                "Rare Book", "Illuminated Manuscript", "Self-Checkout", "Bookshelf Dividers", "Catalog Letter Blocks",
                "Children’s Corner Cushions", "Rotating Book Display", "Rare Book Cradle", "Multi-Arm Reading Lamp",
                "Shelf Aisle Wall Plan", "Deep Shelf Ladder", "Book Preservation Box", "Book Return Conveyor",
                "Braille Book Stand", "Audiobook Loan Bag", "Book Exchange Cabinet", "Dual Newspaper Reading Wings",
                "Rare Paper Repair Grid", "Comic Box Dividers", "Library Floor Direction Sign",
                "Seat Booking Number Cubes", "Round Storytime Stage", "Quiet Study Booth",
                "Interlibrary Loan Envelope and Coupon", "Tilting Atlas Drawer", "Sliding Shelf of Map Volumes",
                "Desktop Video Magnifier", "Low Double-Entry Book Stand", "Book Check Gate Footprints",
                "Brush-Lined Shelf Edge", "Sealed Newspaper Archive Tubes", "Ceiling Letters for Shelf Navigation",
                "Reading Milestone Wall", "Large-Print Books Box", "Magnetic Book-Cover Route Board",
                "Shared Library Puzzle Bench", "Three Paperback Spine Bindings", "Low Folding Archive Desk",
                "Reading Club Bookmark Tray", "Letter-and-Number Shelf Address", "Pullout Sheet-Music Bags",
                "Shelf Books with Language Corner Tapes", "Thick and Thin Book Donation Slots",
                "Stepped Metal Base for Small Books", "Reserved Book Pickup Time Basket",
                "Double-Sided Loan Number Marker", "V-Cradle Book Scanner and Two Cameras",
                "Garden Book Swap with a Rain Guard", "Reading Club Window Bookmark Tabs",
                "Slanted Magazine Catalog Drawer", "Watermark Viewing Table", "Quiet-Study Headphone Stand",
                "Reading Light Panel and Usage Card", "Open Locker Cubby with a Book",
                "Periodicals Rack and Bound Issues", "Page Order Bench and Magnifier",
                "Three-Tier Reserved Book Cart", "Hexagonal Reading Nook and Low Lamp",
                "Map Cabinet Opening into a Work Surface", "Shelf Mirror and Two Narrow Lights",
                "Illuminated Shelf Sign and Two Marks", "Subject Color Plates at a Shelf End",
                "Shaded Reading Carrel and Shared Table", "Braille Library Shelf Label",
                "Face-Out Children's Bookshelf", "Book Return Slot and Two Books",
                "Bookbinding Cradle with Two Knots", "Cabinet Drawer for Embossed Pages",
                "Cross Stand with Two Volumes", "Quiet Reading Lamp with Short Neck",
                "Two-Piece Cloth Rare Book Cradle", "Library Cards at the Turnstile",
                "Library Cart with Letter Pocket and Bookend", "Quiet Study Desk Divider",
                "Library Ladder Rubber Feet", "Yellow-Banded Magazines", "Book Barcode Pocket States",
                "Return Shelf Date Magnets", "Clear Textbook Divider", "Labeled Returns Shelf",
                "Journal Boxes and Date Bar", "Round Book Tower", "Story Time Book Cushions",
                "Page Damage Check Card", "Book Scanner Glass Wings", "Book Care Check Cards",
                "Library Inventory Bands", "E-Reader Magnifier", "Children's Display Shelf",
                "Archive Box Corner Guard", "Newspaper Archive Sleeves", "Checkout Oval Light States",
                "Book Club Pull-Out Note Tab",
                "Owl Librarian on a Shelf", "Open Book with a Castle", "Tall Tower of Books",
                "Reading Nook by the Window", "Mouse Reading by Candlelight", "Rainbow Row of Spines",
                "Librarian Says Hush", "Bookshop Cat in a Box", "Spiral Library Staircase", "Bookworm and a Fruit Book",
                "Magic Book Glowing Open", "Kids on a Flying Book", "Robot Sorting Books",
                "Green Lamp on a Reading Desk", "Giant Encyclopedia Volume A", "Dragon Guarding the Books",
                "Library on Wheels", "Bookmark with a Tassel", "Night Library with Moon Dome",
                "Elephant Carrying Books", "Snail Carrying a Bookshelf", "Comic Hero Reading Corner",
                "Poem Page with a Rose", "Treasure Map in an Old Book", "Penguins at Storytime",
                "Typewriter Writing a Story", "Headphones on an Audio Book", "Umbrella Stand and Wet Books",
                "Ghost Reading a Spooky Tale", "Stained Glass Reading Hall", "Book Return Robot Mouth",
                "Coffee Beside a Thick Novel", "Library Ladder on Rails", "Fox Under a Book Tent",
                "Lighthouse Shaped Bookcase", "Paper Boat from a Page",
                "Library on a Snowy Evening", "Octopus Reading Eight Books", "Book Bench in the Park",
                "Caterpillar Made of Books", "Giant Ink Bottle and Quill", "Cat Asleep on the Keyboard",
                "Secret Door Behind Shelves", "Elf on a Rolling Ladder", "Books Flying South",
                "Alphabet Soup Story Corner", "Reading Glasses on a Hill", "Mummy Overdue Notice",
                "Puppy Chewing a Dictionary", "Quiet Please Sloth Sign", "Fairy Tale Forest Pop Up", "Old Map Drawers",
                "Robot Dusting Old Volumes", "Book Tower of Pisa", "Vampire Bookworm at Midnight",
                "Bamboo Scroll Panda", "Date Stamp Close Up", "Hammock Strung from Shelves", "Whale Mail Bookshop Boat",
                "Pop Star Pig on a Book Cover", "Jam Stain on a Page", "Ladder up to the Moon Shelf",
                "Jigsaw Map on the Rug", "Microfilm Reader Alien", "Autumn Leaf Bookmarks", "Hot Chocolate Reading Mug",
                "Goat Eating the Newspaper", "Knight Reading to a Dragon", "Bear Hug Around a Big Book",
                "Lava Lamp Poetry Night", "Shelf Elephants Bookends", "Tortoise Carrying Novels",
                "Paper Lantern Reading Garden", "Encyclopedia Steps for a Hen", "Glow Worm Night Reader",
                "Origami Books Mobile", "Detective Cat Reads Clues", "Recipe Book Rising Dough",
                "Skylight Dome Reading Room", "Alphabet Blocks and a Bunny", "Typewritten Love Poem Hearts",
                "Library Ship in a Bottle", "Umbrella Made of Pages", "Spider Web Between Books",
                "Sun and Moon Story Scroll", "Mole Reading Underground" }));
            // None of them is a level of another theme (the emojis' books, open book, bookmark, scroll, glasses, newspaper
            // and card index, the buildings' library, the university's desk lamp and the retro typewriter): every level
            // name is its own.
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "library").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("library", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // 48 x 48, every cell filled: a library thing on
                // a pale sage green.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette, Does.Contain("#d5e3cf"), e.LevelId + ": the pale sage");
                Assert.That(level.Picture.Palette.Length, Is.InRange(4, 9));
            }
        }

        [Test]
        public void TheMuseumIsTwentyFourMuseumThingsByDifficulty()
        {
            LevelPack pack = StarterPack.ReadMuseum();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.MuseumIds));
            ThemeDefinition museum = Themes().Find("museum");
            Assert.That(museum.Name, Is.EqualTo("Museum"));
            Assert.That(museum.LevelIds, Is.EqualTo(StarterPack.MuseumIds), "the theme is the two hundred, the easiest first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "library").Skip(1).First(), Is.EqualTo("museum"), "on the shelf, after Library");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EquivalentTo(new[] { "Cuneiform Tablet",
                "Armillary Sphere", "Velvet Rope", "Suit of Armor", "Sarcophagus", "Audio Guide", "Hanging Mobile",
                "Tapestry", "Cave Painting", "Ionic Column", "Scarab Amulet", "Hieroglyphs", "Trilobite", "Astrolabe",
                "Foucault Pendulum", "Spinning Wheel", "Mosaic", "Meteorite", "Insect Collection", "Weaving Loom",
                "Sextant", "Tesla Coil", "Gallery Bench", "Gramophone", "Ceramic Fragment Reconstruction",
                "Plaster Frieze Panel", "Coin Drawer", "Spectrum Display Filter", "Carved Stone Seal",
                "Shadow Play Display", "Manuscript Page Layout", "Miniature Building Model", "Restoration Task Lamp",
                "Mechanical Figure Display", "Touch-and-Sound Fossil Cast", "Renaissance Pigment Drawer",
                "Bronze Casting Mold Display", "Historic Ceramic Kiln Firing Section", "Archaeological Layer Box",
                "Frame Corner Joint Samples", "Textile Storage Rolls", "Vintage Road Sign Museum Replica",
                "Panoramic Hall Viewing Model", "Tactile Relief Map Table", "Wooden Keel Conservation Supports",
                "Costume Seam Display Drawer", "Hands-On Waterwheel Exhibit", "Excavated Herringbone Brick Wall",
                "Opening Optical Panorama Panels", "Clay Human Footprint Cast", "Woodblock and Fresh Print",
                "Enlarged Pollen Projection Display", "Spiral Coat Check Rack", "Child Visitor Discovery Card Drawer",
                "Historic Wallpaper Sample Layers", "Wooden Loom Counter Display", "Lemon Peel Scent Exhibit",
                "Historic Microscope Light Path", "Rotating Two-Sided Medal Pedestal",
                "Tactile Replica and Original Shelf", "Foam Cradle for Glass Art",
                "Opposing Writing Fragments Display", "Opening Stone Roof Restoration Model",
                "Curved Visitor Comment Slots", "Backlit Porcelain Plate and Fine Crack",
                "Forged and Cast Window Iron Samples", "Illuminated Multilingual City Map Table",
                "Rotating Light on a Solar Barge Relief", "Two Lute Soundboard Thicknesses",
                "Six Ceramic Glaze Color Tiles", "Painting Restoration Transparent Overlays",
                "Museum Rivet and New Joint Models", "Textile Warp Display Frame",
                "Kinetic Sculpture and Three Leaf Shadows", "Mechanical Visitor Counter Drums",
                "Fish Fossil and Contrasting Stone Layers", "Three Audio Guide Headphone Docks",
                "Travel Display Case on Springs", "Glass Bead Restoration Pattern",
                "Rotating Model and Service Hatch", "Archaeological Wood in a Conservation Tank",
                "Plaster Mask and Clear Damage Overlay", "Historic Textile on a Light Support",
                "Place-Name Display and Opening Flap", "Tactile Relief Map and Open-Hand Symbol",
                "Painted Pot and Padded Spacers", "Display Case and Tilted Light Baffle",
                "Exhibit Demonstration with Four Light Angles", "Fossil Transport Tray with Stitched Padding",
                "Padded Gallery Object Sled", "Storage Cabinet Thermograph", "Finds on Three Steps with Label Strip",
                "Gallery Plan with Offset Partitions", "Replica Seal and Clay Practice Squares",
                "Aged Paper Fiber Repair", "Exhibit Footprint Routes", "Stone Head Soft Supports",
                "Stone Relief Reflectors", "Mask reflected from the rear", "Waxed Crate and Plaque",
                "Bronze bell strapped to tray", "Paper seal between two panes", "Excavation Drawing Scale",
                "Fossil fish guide points", "Empty Vitrine Cradle", "Fossil Leaf and Mirror",
                "Pedestal Angle Reflectors", "Clear Artifact Info Card", "Artifact Crate Dust Cuff",
                "Ceramic Repair Test Strip", "Textile Tension Template", "Archaeology Condition Tags",
                "Glass Artifact Shelf Light", "Stone Vessel Measuring Frame",
                "T-Rex Skeleton in the Hall", "Museum with Tall Columns", "Golden Pharaoh Mask",
                "Mummy Peeking from a Coffin", "Kids Under a Whale Skeleton", "Armless Marble Statue",
                "Greek Vase with Runners", "Dinosaur Egg Nest Display", "Moon Rock Under a Dome",
                "Abstract Shapes Painting", "Knight on Horseback Display", "Explorer Canoe on the Wall",
                "Caveman Family Diorama", "Ancient Crown on Velvet", "Giant Ammonite Shell", "School Trip at the Dino",
                "Laser Beams Around a Gem", "Totem Pole with Three Faces", "Woolly Mammoth in Ice", "Dodo Bird Exhibit",
                "Sunflowers in Oil Paint", "Statue of a Thinking Ape", "Viking Ship in the Museum",
                "Night Guard with a Torch", "Colourful Kite Exhibition", "Butterfly Wall Specimens",
                "Steam Engine in the Hall", "Clay Army Soldier", "Old Diving Suit", "Museum Shop Dino Toys",
                "Compass Rose Floor", "Puppet Theatre Exhibit", "Cat Statue with Earrings",
                "Robot Guide in the Gallery", "Hand Prints on a Cave Wall", "Big Ticket with a Dinosaur",
                "Museum Steps at Sunset", "Triceratops Skull on Show", "Golden Cat of the Nile", "Jade Dragon Plate",
                "Knight Armour for a Dog", "Meteorite with Aliens Inside", "Portrait of a Hen Duchess",
                "Three Giant Ammonites", "Guard Napping by a Rope", "Egyptian Boat Wall Mural",
                "Hologram Stegosaurus Guide", "Vase Repaired with Gold", "Kids Sketching a Statue",
                "Space Suit in a Glass Case", "Sabre Tooth Cat Diorama", "Dinosaur Footprint Trail",
                "Ancient Greek Helmet", "Modern Art Cube Stack", "Beetle Collection Tray", "Roman Coin Giant",
                "Flying Machine on Strings", "Cave Bear and Torch Light", "Tapestry of a White Deer",
                "Pearl Diver Helmet Bubbles", "Painter Snail Splash Canvas", "Crystal Cave Exhibit",
                "Giant Squid in a Tank", "Explorer Tent and Lantern", "Samurai Armour Stand",
                "Penguins Visit the Ice Age", "Marble Bust in Headphones", "Old Map with Sea Serpent",
                "Gramophone Horn Garden", "Nesting Dolls Family", "Woolly Rhino in Blizzard", "Neon Sculpture Flamingo",
                "Bone Puzzle Floor Kids", "Porcelain Elephant Vase", "Red Biplane Ceiling Hall",
                "Amber with a Dragonfly", "Time Travel Exhibit Portal", "Mask of a Smiling Sun",
                "Museum Mouse Cheese Painting", "High Wheel Bicycle of 1880", "Spotlight on a Banana",
                "Inca Llama Gold Figure", "Cleaner Dusting a Dinosaur", "Lighthouse Lens Exhibit",
                "Planetarium Dome Show", "Seashell Spiral Room" }));
            // None of them is a level of another theme (the emojis' amphora, admission tickets, framed picture, treasure
            // chest and mirror, Halloween's mummy and skeleton, the dinosaurs' ammonite, architecture's Greek temple and
            // triumphal arch, the buildings' museum, the clocks' pocket watch, the gifts' music box, the school's easel,
            // the land vehicles' bicycle and the fairground's pendulum ride): every level name is its own.
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "museum").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("museum", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // 48 x 48, every cell filled: a museum thing on a
                // pale mauve gallery wall.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette, Does.Contain("#e6dce6"), e.LevelId + ": the gallery wall");
                Assert.That(level.Picture.Palette.Length, Is.InRange(4, 9));
            }
        }

        [Test]
        public void TheHotelIsTwentyFourHotelThingsByDifficulty()
        {
            LevelPack pack = StarterPack.ReadHotel();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.HotelIds));
            ThemeDefinition hotel = Themes().Find("hotel");
            Assert.That(hotel.Name, Is.EqualTo("Hotel"));
            Assert.That(hotel.LevelIds, Is.EqualTo(StarterPack.HotelIds), "the theme is the two hundred, the easiest first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "museum").Skip(1).First(), Is.EqualTo("hotel"), "on the shelf, after Museum");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EquivalentTo(new[] { "Room Number", "Revolving Door",
                "Bathrobe", "Slippers", "Rolled Towels", "Sun Lounger", "Pillow Mint", "Room Service Tray",
                "Hair Dryer", "Ironing Board", "Chandelier", "Clothes Hanger", "Hot Tub", "Key Card Lock",
                "Do Not Disturb Sign", "Key Rack", "Minibar", "Toiletries", "Ice Bucket", "Room Safe", "Luggage Rack",
                "Nightstand", "Chafing Dish", "Trouser Press", "Room Number Wall Index",
                "Floor Plan Foldout Brochure", "Miniature Soap Basket", "Suite Key Envelope", "Lobby Umbrella Stand",
                "Luggage Weighing Area", "Quiet Vestibule Sign", "Reception Mail Cubbies", "Elevator Button Array",
                "Rooftop Garden Floor Plan", "Double Luggage Trolley", "Late Checkout Clock Card",
                "Housekeeping Linen Cart", "Hotel Pillow Menu Card", "Guest Laundry Bag Shelf",
                "Hallway Tray Return Rack", "Pool Towel Checkout Stand", "Conference Room Direction Sign",
                "Lobby Book Exchange Basket", "Breakfast Cereal Dispensers", "Connecting Family Suite Doors",
                "Fold-Down Desk and Covered Outlet", "Balcony Swimwear Clip Line", "Terrace Morning Coffee Station",
                "Turndown Quilt Corner", "Accessible Dual-Height Hangers", "Floor Bottle Refill Station",
                "Bicycle Wash and Dry Niche", "Color-Coded Tour Luggage Groups", "Glass-Lid Breakfast Bread Drawer",
                "Lobby Phone Charging Shelf", "Rooftop Niche with Two Sunshades", "Quiet Workspace Divider",
                "Window-Side Shoe Dryer", "Wool-and-Cotton Pillow Edge", "Wet-Coat Stand with Metal Drip Base",
                "Empty Room Tray Return Niche", "Pool Swim Gear Rental Tags", "Garden Dining Nook Sliding Shade",
                "Reception Walking Neighborhood Map", "Numbered Breakfast Bread Baskets",
                "Two-Sided Lobby Weather Board", "Two-Tier Window Breakfast Tray",
                "Room Numbers with Two Wall Stripes", "Bouquet Pickup Box with Rolled Wrap",
                "Two-Level Low Reading Lamp", "Flip-Open Restaurant Hours Board", "Color-Matched Valet Key Box",
                "Fabric Phone Nook with Two Lights", "Hotel Picnic Kit Drawer for Children",
                "Folding Luggage Rack and Straps", "Night Corridor and Single Niche Lamp",
                "Reversible Door Service Hanger", "Garden Room with Double Glass Opening",
                "Small Linen Cart with Two Baskets", "Reception Bike Helmet Rack",
                "Breakfast Jam Rack and Angled Trays", "Fold-Down Wall Bed and Low Seat",
                "Suite Closet and Sliding Luggage Tray", "Breakfast Card in a Low Door Tray",
                "Sheer and Blackout Hotel Curtains", "Hotel Key and Wooden Compartment Tray",
                "Window Map and Key Card on a Line", "Courtyard Carafe and Drain Tray",
                "Room Control Panel with One Lit Button", "Breakfast Hours on Two Flip Panels",
                "Semicircular Twin-Room Desk", "Lower Reception Counter and Eye-Level Arrow",
                "Pool Towel Hamper with Divider", "Elevator Floor Number and Three Directions",
                "Lobby Umbrella Stand Drain", "Laundry Bag Label Clip", "Folding Shower Seat", "Twin-Lid Key Basket",
                "Nested Room Service Trays", "Luggage Rack Cloth", "Breakfast Bread Lid Arm",
                "Reception Luggage Tickets", "Breakfast Jam Cart", "Wall ironing board cabinet",
                "Garden Lounger Shade Sign", "Hot and Cold Room Service", "Swiveling Reception Tablet",
                "Quiet Mode Room Bell", "Hallway Tray Return Shelf", "Winter Coat Hook Drip Tray",
                "Room Cleaning Status Card", "Minibar Divider Cap Strip", "Garden Umbrella Base Band",
                "Lobby Fountain Path Lights",
                "Grand Hotel at Night", "Bellhop with a Big Smile", "Golden Reception Bell", "Towel Swan on the Bed",
                "Poolside Flamingo Float", "Breakfast Tray in Bed", "Suitcase Hopping on a Bed",
                "Beach Hotel with Palm Trees", "Elevator Full of Animals", "Hotel Cat on the Front Desk",
                "Rooftop Pool under Stars", "Room Key with a Red Tag", "Spa Mask and Cucumbers", "Ice Hotel Bedroom",
                "Chef Hat over a Silver Dish", "Hotel Lobby Christmas Tree", "Maid Cart Duckling Parade",
                "Honeymoon Suite Hearts", "Treehouse Hotel Room", "Capsule Hotel Pods", "Ghost in the Haunted Hotel",
                "Pancake Stack at the Buffet", "Hotel Shuttle Bus", "Dripping Lobby Umbrella", "Pillow Fight Feathers",
                "Mountain Chalet Hotel", "Robot Receptionist", "Curtain Opening to Mountains",
                "Dog Guest with a Sun Hat", "Underwater Hotel Window", "Old Hotel Telephone",
                "Snoring Giant in a Small Bed", "Hotel Flags in the Breeze", "Jacuzzi Bears Relaxing",
                "Bath Full of Rubber Ducks", "Concierge Parrot",
                "Hotel Shaped Like a Shoe", "Octopus Room Cleaning", "Cactus Motel Neon Sign",
                "Bellhop Kangaroo Express", "Egg in a Dressing Gown", "Poolside Flamingo Waiter",
                "Hallway of Coloured Doors", "Snowman Checking Out", "Penthouse Bath with a View",
                "Camel Parking at the Oasis", "Towel Elephant on the Bed", "Spiral Staircase Cat",
                "Lobby Goldfish Fountain", "Night Porter Owl", "Welcome Fruit Pineapple", "Igloo Hotel Under Aurora",
                "Mouse Suite Behind the Wall", "Yoga Class on the Terrace", "Vintage Key Rack",
                "Four Poster Bed for a Queen", "Ice Cream Room Service", "Pelican Bell Captain",
                "Balcony Serenade Guitarist", "Dolphin Swim Up Bar", "Haunted Elevator Skeleton",
                "Mountain Cable Car Hotel", "Laundry Cart Joyride", "Chandelier Made of Icicles",
                "Chess Match by the Fireplace", "Seahorse Bathroom Tap", "Kid Jumping on the Bed",
                "Snail Resort with a View", "Sunken Ship Honeymoon Suite", "Porter Ants Carry a Trunk",
                "Revolving Door Dizzy Dog", "Beehive Hotel Sign", "Glass Elevator over the Sea",
                "Pirate Captain at Reception", "Room Tray Lobster Surprise", "Sleepy Traveller at Night",
                "Starfish on the Sun Lounger", "Toy Hotel for Teddies", "Garden Maze Fountain Hotel",
                "Midnight Snack Raccoon", "Doorman in the Snowstorm", "Gold Lion Door Knocker", "Umbrella Drinks Trio",
                "Old Piano Bar Night", "Palm Tree Lights Christmas", "Hedgehog in the Sauna" }));
            // None of them is a level of another theme (the emojis' hotel, bellhop bell, bed, door, key, elevator, shower,
            // soap and swimming pool, the road signs' hotel sign, the airport's luggage trolley and check-in desk, the
            // library's circulation desk and the kitchen's kettle): every level name is its own.
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "hotel").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("hotel", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // 48 x 48, every cell filled: a hotel thing on a
                // pale peach.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette, Does.Contain("#f1e0d2"), e.LevelId + ": the pale peach");
                Assert.That(level.Picture.Palette.Length, Is.InRange(4, 9));
            }
        }

        [Test]
        public void ThePuzzlesAreTwentyFourPuzzlesByDifficulty()
        {
            LevelPack pack = StarterPack.ReadPuzzles();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.PuzzleIds));
            ThemeDefinition puzzles = Themes().Find("puzzles");
            Assert.That(puzzles.Name, Is.EqualTo("Puzzles"));
            Assert.That(puzzles.LevelIds, Is.EqualTo(StarterPack.PuzzleIds), "the theme is the two hundred, the easiest first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "hotel").Skip(1).First(), Is.EqualTo("puzzles"), "on the shelf, after Hotel");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EquivalentTo(new[] { "Crossword", "Nonogram",
                "Matchstick Puzzle", "Coin Triangle", "Bridges Puzzle", "Sudoku", "Maze", "Sliding Tile Puzzle",
                "Pentomino", "Peg Solitaire", "Wire Puzzle", "Burr Puzzle", "Jigsaw Box", "Pipe Puzzle", "Secret Box",
                "Riddle Scroll", "Knight's Tour", "Tangram", "Tower of Hanoi", "Word Search", "Connect the Dots",
                "Spot the Difference", "Water Sort Puzzle", "Number Pyramid", "Color Domino Chain",
                "Nine Men's Morris Rings", "Letter Rotation Wheel", "Folding Cube Net", "Island Edge Matching",
                "Pentagram Paths in a Square", "Toy Color Wheel Lock", "Number to Shape Chain",
                "Light Reflection Puzzle", "Pattern Continuation Strips", "Kakuro Cross Sums",
                "Futoshiki Inequality Grid", "Four Winds Direction Lines", "Skyscraper Visibility Puzzle",
                "Nurikabe Islands and Water", "Yin-Yang Linked Cells", "Slitherlink Loop", "Star Battle Grid",
                "Tents and Trees Puzzle", "Shikaku Rectangle Partition", "Fillomino Region Sizes",
                "Numberlink Disjoint Paths", "Shakashaka White Rectangles", "Kropki White and Black Dots",
                "KenKen Cage Operations", "Akari Lamps and Walls", "Tetravex Matching Tiles",
                "Yajilin Arrow and Closed Loop", "Suguru Irregular Regions", "Hidato Diagonal Count",
                "Norinori Shaded Dominoes", "Gokigen Naname Corner Counts", "Thermometers with Bulbs and Row Totals",
                "Magnets with Opposite Poles and Totals", "Dosun-Fuwari Balloons and Iron Balls",
                "Choco Banana Rectangles and Open Cells", "Nawabari Cells Touching Region Boundaries",
                "Lighthouses Counting Ships in Sight", "Snake Path with Row and Column Totals",
                "Binairo Balanced Zeros and Ones", "Kurotto Adjacent Cluster Totals",
                "Shimaguni Shaded Islands by Room", "Mochikoro White Regions and Corner Links",
                "Sashigane Elbows and Inward Arrows", "Putteria with One Area per Room",
                "Yajisan-Kazusan and a Covered Clue", "Barns Loop and a Crossing on Ice",
                "Tatamibari Squares and Oriented Rectangles", "Sukoro Connected Number Neighbors",
                "Shugaku Futons and Pillow Counts", "Nurimisaki: Capes and Run Lengths", "Dominosa: Six Unique Pairs",
                "Uso-one: One False Clue in Each Room", "Lohkous: Two Blocks and Run Lengths",
                "Voxas: Matching Length and Orientation", "Heteromino: Straight and Bent Triominoes",
                "Kakurasu: Weighted Row and Column Totals", "Doppelblock: Sum between Two Blocks",
                "Scrin: Rectangle Corner Loop", "Aqre: Region Counts and Run Breaks", "Room and Reason Shared Door",
                "Nondango diagonal gap", "Stitches Across Two Walls", "Ayeheya Half-Turn Groups",
                "Haisu Two-Room Route", "Kazunori Three Pairs", "Tentaisho rotational regions",
                "Heyablock single room gate", "Oyakodori Two Nest Paths", "Corral seven visible cells",
                "Araf L Region", "Hashi Bridge Junction", "Skyscrapers Sightlines", "Tile Route Turning Pieces",
                "Chokona Four Marked Cells", "Palindrome Number Strips", "Double-U Closed Path",
                "Knapp Daneben 3 with 2 and 4", "Parquet Matching Pieces", "Contour Island Approaches",
                "Which Cup Hides the Ball", "Round Maze", "Tangram Rabbit", "Garden Hedge Maze",
                "Nine Dots, Four Lines", "Square Spiral Maze", "Riddle of the Sphinx", "Crooked Wall Tiles",
                "Ball Pyramid Puzzle", "Wooden Elephant Jigsaw", "Mate in One", "Bridge and Torch Riddle",
                "Tangram Sailboat", "Is It a Knot", "Honeycomb Numbers", "Nuts and Bolts Sorting",
                "Sprouts Pencil Game", "Kite and Dart Tiles", "Dots and Dashes Message", "Impossible Triangle",
                "Three Switches, One Bulb", "Eight Queens", "Crates in the Warehouse", "Snail Climbing a Well",
                "Two Doors and Two Guards", "Matchstick Fish", "Three Jugs of Water", "Missing Square Triangle",
                "Word Ladder", "Two Hourglasses Riddle", "World Map Jigsaw", "Draw the Other Half",
                "Balance the Shapes", "Surrounded Go Stones", "Who Owns What Logic Grid", "Clipped Chessboard",
                "Match the Shadow", "Treasure Map Riddle", "Domino Tiling", "Parking Lot Escape", "Seven-Piece Cube",
                "Dots and Boxes", "Edge Pieces First", "Odd One Out", "Horseshoes and Ring", "Color by Number Parrot",
                "Diagonal Sudoku", "Which Key Fits the Lock", "Four-Number Padlock", "Color Flood Grid",
                "Flags and Mines", "Tangram Cat", "Four-Color Map", "Seven Bridges Walk", "Two Faces or a Vase",
                "Which Line Is Longer", "Find the False Coin", "Frogs Switching Lily Pads", "How Many Triangles",
                "Secret Shape Cipher", "Rope and Ring Puzzle", "Killer Sudoku Cages", "Fold and Punch", "Magic Square",
                "Escape Room Door", "Word Snake", "Tilting Ball Maze", "Arrow-Word Puzzle", "Shapes and Colors Square",
                "Battleships Puzzle", "Which Way Does It Turn", "Mouse and Cheese Maze", "Wolf, Goat and Cabbage",
                "Missing Letter Word", "Checkers Jump", "Triangle Peg Game", "Tic-Tac-Toe Winning Move",
                "Turn Off All the Lights", "Fish That Fit Together", "What Time Comes Next", "Combination Safe Dial",
                "Two Dice Riddle", "Round Jigsaw", "Last Missing Piece", "Ball Sort Tubes", "Magic Triangle",
                "Fruit Sudoku", "Growing Squares Spiral", "Fruit Equation", "Four-Piece T Puzzle", "Wooden Snake Cube",
                "Samurai Sudoku", "Whose Balloon Is It", "Find the Hidden Objects", "Anagram Tiles", "Heart Tangram" }));
            // None of them is a level of another theme (the emojis' puzzle piece and question marks, the toys' puzzle
            // cube): every level name is its own.
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "puzzles").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("puzzles", e.Name)));
                // LevelsToBeAdded's levels have art of their own (docs/LEVEL_PACK.md): what follows is the earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId)) continue;
                if (StarterPack.ShelfTo200Ids.Contains(e.LevelId))
                {
                    // The ninety-six more, each on a ground of its own: 48 x 48, every cell filled.
                    AssertFull48x48(level);
                    Assert.That(level.Picture.Palette.Length, Is.InRange(4, 10), e.LevelId);
                    continue;
                }
                // 48 x 48, every cell filled: a puzzle, most on a
                // pale pink (the nonogram's page fills its board).
                AssertFull48x48(level);
                if (e.LevelId != "pzl-nonogram") Assert.That(level.Picture.Palette, Does.Contain("#f7dde6"), e.LevelId + ": the pale pink");
                Assert.That(level.Picture.Palette.Length, Is.InRange(4, 9));
            }
        }

        [Test]
        public void TheMythicalCreaturesAreTwentyFourCreaturesByDifficulty()
        {
            LevelPack pack = StarterPack.ReadMyths();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.MythIds));
            ThemeDefinition myths = Themes().Find("mythical-creatures");
            Assert.That(myths.Name, Is.EqualTo("Mythical Creatures"));
            Assert.That(myths.LevelIds, Is.EqualTo(StarterPack.MythIds), "the theme is the two hundred, the easiest first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "puzzles").Skip(1).First(), Is.EqualTo("mythical-creatures"), "on the shelf, after Puzzles");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EquivalentTo(new[] { "Hydra", "Basilisk", "Pegasus",
                "Centaur", "Cerberus", "Yeti", "Kitsune", "Kraken", "Roc", "Golem", "Griffin", "Minotaur",
                "Sea Serpent", "Cyclops", "Medusa", "Sphinx", "Chimera", "Harpy", "Shahmaran", "Qilin", "Baku",
                "Kappa", "Satyr", "Werewolf", "Anka Phoenix", "Kelpie", "Selkie", "Karakoncolos",
                "Tepegoz Cave Medallion", "Tengu", "Bennu Heron", "Naga Stone Relief", "Makara",
                "Legend of the Dream Deer", "Black Shuck on a Misty Road", "Fish-Tailed Hippocamp",
                "Two-Headed Gandaberunda", "Thunderbird over Storm Clouds", "Tarbh Uisge at a Highland Loch",
                "Horned Wolpertinger Rabbit", "Bixi Carrying a Stone Stele", "Floating Hitodama Spirit Light",
                "Hand-Tailed Ahuizotl", "Abura-Sumashi on a Mountain Path", "Ratatoskr on Yggdrasil",
                "Crocodile-Headed Ammit", "Leshy, Forest Guardian", "Cù-sìth, Green Hound", "Lorelei on a Rhine Rock",
                "Aspidochelone, the Island Beast", "Kasa-obake, the Umbrella Spirit", "Rokurokubi Under Moonlight",
                "Kinnara with a Lute", "Aralez, the Winged Hound", "Alkarısı on an Anatolian Slope",
                "Long-Necked Swan of Tuonela", "Bakunawa Swallowing the Moon", "Geryon's Three Silhouettes",
                "Egyptian Ba Bird", "Monaciello with Hood and Wide Belt", "Anansi in the Web",
                "Red-Capped Merrow in the Shallows", "Winged Kraisorn Singha", "Tanuki with a Sealed Pouch",
                "Bronze Talos on the Cretan Shore", "Lagarfljot Worm and the Tiny Ring",
                "Basque Lamia with Comb and Webbed Feet", "Simurgh with Peacock Wings and Lion Paws",
                "Aitvaras Above a Chimney", "Sang Kancil and the Crocodile Bridge", "Umibozu Rising from the Sea",
                "Balor and the Giant Eye", "Qalupalik with Seaweed Hair", "Rusalka and the Linen Reflection",
                "Basajaun and the Forest Footprint", "Afanc and the Heavy Tail", "Serpopard Relief and Twined Necks",
                "Amemasu and the Spotted Lake Fish", "Púca Horse and Hare Shadows",
                "Tatzelwurm and Its Trail on an Alpine Slope", "Hiisi Elk, Branching Antlers and Ski Tracks",
                "Tsuchinoko and the Barrel-Shaped Body", "Camahueto and Its Single Bright Horn",
                "Iara and the Two-Tone River Hair", "Icelandic Nykur with Reversed Hooves",
                "Latvian Pūķis with an Ash-Colored Wing", "Korean Imugi in a Cave",
                "Finnish Näkki at the Water's Edge", "Japanese Nurikabe and Thin Feet",
                "Korean Bul Gae and Two Sky Lights", "Greek Amphisbaena with Two Heads",
                "Sicilian Colapesce and the Pillar", "Slovenian Zlatorog and Mountain Flowers",
                "Irish Clurichaun at the Barrel Rim", "Thai Kinnari's Bright Tail", "Impundulu and Lightning",
                "Camazotz long-eared cave bat", "Dripping Each-Uisce", "Vodník and upturned cup",
                "Bean-Nighe Waterside Cloth", "Cŵn Annwn Red Ears and Fog", "Laumė Lakeside Spread Linen",
                "Huma Flight and Long Shadow", "Karkadann at the salt shore", "Shōjō with a Sake Cup",
                "Dokkaebi and bridge lantern", "Kratt with Rake Arms", "Kulshedra in Storm Clouds",
                "Jackalope Small Antlers", "Akaname at the Bath", "Winged Lion Sharabha", "Alux with a Reed Bag",
                "Turul Overhead Tail Fan", "Zburător and three red tips",
                "Red Dragon on Its Hoard", "Chinese Cloud Dragon", "Unicorn Under a Rainbow", "Phoenix Rising from Ash",
                "Mermaid on a Moonlit Rock", "Forest Fairy on a Mushroom", "Leprechaun and Pot of Gold",
                "Genie Out of the Lamp", "Frost Giant and Ice Axe", "Banshee over the Moor", "Jade Temple Lion Guard",
                "Nine-Headed Snake Crown", "Trojan Horse at the Gate", "Owl of Athena", "Sleipnir, Eight-Legged Horse",
                "Green Man of Oak Leaves", "Kitsune Mask and Flames", "Giant on a Beanstalk",
                "Three Fates and the Thread", "Scylla and the Strait", "Enchanted Frog Prince", "Gnome Home in a Stump",
                "Lightning Hammer of Thor", "Sandman with a Dream Sack", "Water Dragon Fountain",
                "Spider Queen Arachne", "Quetzalcoatl on the Steps", "Cyclops Shepherd and Sheep",
                "Cockatrice Hatching", "Will-o-the-Wisp Lantern", "World Turtle with an Island",
                "Bigfoot Crossing Sign", "Nisse and Winter Porridge", "Sun Chariot of Helios", "Griffin Crest Shield",
                "Yeti with a Snow Cone",
                "Green Dragon and a Tower", "Baby Kraken Hugging a Ship", "Pegasus over the Clouds",
                "Medusa in Sunglasses", "Griffin Guarding Golden Eggs", "Water Nymph on a Lily Pad",
                "Cerberus and Three Bowls", "Thunderbird in a Storm", "Selkie on Moonlit Rocks",
                "Minotaur Lost in the Maze", "Jackalope in the Meadow", "Djinn Carpet Merchant", "Ice Phoenix Rising",
                "Troll Under the Stone Bridge", "Dragon Hatching from an Egg", "Forest Centaur Archer",
                "Imp Stealing Cookies", "Loch Serpent in the Mist", "Dwarf Miner with a Gem",
                "Cloud Giant Blowing Wind", "Cat Sith Under the Moon", "Baku Eating a Nightmare",
                "Treasure Guardian Golem", "Mermaid Hair Salon Crab", "Wolf Howling into a Star",
                "Basilisk Wearing a Blindfold", "Moon Rabbit Pounding Rice", "Sphinx Kitten by a Pyramid",
                "Fire Sprites Toasting Bread", "Hippogriff Racing the Wind", "Gorgon Statue Garden",
                "Roc Carrying an Elephant", "Pixie Riding a Dragonfly", "Chimera Family Portrait",
                "Earth Titan Holding the Sky", "Water Dragon Waterfall", "Tooth Fairy with a Sack",
                "Ogre Chef Stirring Stew", "Snow Maiden Skating", "Werewolf in a Cardigan", "Green Forest Dryad",
                "Shadow Monster Under Bed", "Rainbow Serpent in the Sky", "Gargoyle Eating Ice Cream",
                "Valkyrie on a Winged Horse", "Lantern Yokai with a Tongue", "Merlion Fountain at Dusk",
                "Leshy Hiding Behind a Birch", "Dragon Knitting a Scarf", "Hydra Choir Practice" }));
            // None of them is a level of another theme (the emojis' dragon, unicorn, mermaid, phoenix, genie, fairy,
            // vampire, zombie, troll, ogre, goblin and elf, Halloween's ghost): every level name is its own.
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "mythical-creatures").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("mythical-creatures", e.Name)));
                // LevelsToBeAdded's levels, the thirty-six that bring the theme to 150 (ShelfTo150Tests) and the fifty that
                // bring it to 200 (ShelfFrom150To200Tests) have art of their own (docs/LEVEL_PACK.md): what follows is the
                // earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId) || ShelfTo150Tests.Ids.Contains(e.LevelId) || ShelfFrom150To200Tests.Ids.Contains(e.LevelId)) continue;
                // 48 x 48, every cell filled: a creature on a
                // pale olive.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette, Does.Contain("#e3e6c6"), e.LevelId + ": the pale olive");
                Assert.That(level.Picture.Palette.Length, Is.InRange(4, 9));
            }
        }

        [Test]
        public void TheElementMonstersAreTwentyFourMonstersByDifficulty()
        {
            LevelPack pack = StarterPack.ReadElementMonsters();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.ElementMonsterIds));
            ThemeDefinition monsters = Themes().Find("element-monsters");
            Assert.That(monsters.Name, Is.EqualTo("Element Monsters"));
            Assert.That(monsters.LevelIds, Is.EqualTo(StarterPack.ElementMonsterIds), "the theme is the two hundred, the easiest first");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "mythical-creatures").Skip(1).First(), Is.EqualTo("element-monsters"), "on the shelf, after Mythical Creatures");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EquivalentTo(new[] { "Lava Crab", "Wave Ray",
                "Cloud Whale", "Spark Orb", "Lightning Lizard", "Snowflake Sprite", "Ember Imp", "Flame Moth",
                "Magma Snail", "Bubble Jelly", "Gale Hawk", "Clam Guard", "Pebble Beetle", "Fountain Seal",
                "Mud Hippo", "Crystal Hedgehog", "Stone Owl", "Whirlwind Spirit", "Dandelion Puff", "Glacier Walrus",
                "Volt Eel", "Zap Firefly", "Frost Yak", "Icicle Bat", "Dew Lizard", "Hourglass Beetle",
                "Ember Tortoise", "Mist Rabbit", "Coral Knight", "Iron Dust Ladybug", "Salt Shield Crab",
                "Moss Hood Giant", "Pyrite Grasshopper", "Rainbow Billfish", "Clay-Shell Mole",
                "Pumice Elephant Calf", "Amber-Maned Lion", "Mica-Scaled Salamander", "Frost-Bearded Rock Hyrax",
                "Coal-Scaled Weasel", "Quartz-Toothed Mountain Goat", "Shattered Slate-Fin Perch",
                "Bubble-Jointed Flamingo", "Paper-Thin Rock-Wing Pigeon", "Salt-Prism Seahorse",
                "Frozen-Bubble Ostrich", "Crumbling Clay-Marble Hedgehog", "Ice-Lens Cyclops Frog",
                "Perforated Lava-Ring Turtle", "Copper-Foil Bat", "Pumice-Nosed Seal", "Silver-Droplet Scorpion",
                "Salt-Crusted Desert Crane", "Stepped-Bubble Glass Locust", "Basalt Wing Fiddle Insect",
                "Pollen Resin Umbrella Giant", "Moss Rock Lizard with an Emerald Beam", "Striped Smoke Shell Chimney",
                "Quartz Mirror Pill Bug", "Sand Monster Antennae and Quartz Pebbles",
                "Blue Tuff Troll with Colored Dust", "Shark Fin with a Spiral of Foam",
                "Pink Garnet Elephant Ear Monster", "Arctic Hare and Glowing Mud Paw Prints",
                "Mountain Pangolin with Opening Mica Plates", "Three-Armed Flint Creature with Honey Veins",
                "Water Giant with Cracked Clay Ears", "Limestone Whisker Seal and Two Bowls",
                "Quartzite Starfish with Violet Joints", "Sand Sentry with a Pyrite Cube Head",
                "Hematite Turtle and Hinged Silver Plates", "Ice Violin Monster and Three Frozen Strings",
                "Pumice Dragonfly with Floating Wing Tips", "Feldspar Ears and Striped Moonlight",
                "Bismuth Creature with Three Shoulder Terraces", "Spiral Iron Monster and Heavy Ring",
                "Copper Monster with Green Patina", "Tungsten Monster with a Heavy Footprint",
                "Xenon Glass Face with Three Cells", "Sulfur Monster with Layered Slabs",
                "Boron Creature with Diagonal Crystal Spines", "Argon Balloon with Silver Chain",
                "Magnesium Creature with Curled Ribbon Ears", "Lead Plate Creature with Two Matte Streaks",
                "Cadmium Yellow Cape", "Scandium Ceramic Roofs", "Dysprosium Shell Shoulders",
                "Indium Notched Shoulder", "Gallium Melting Fingertips", "Vanadium Bridge Hooks",
                "Aluminium Folding Plates", "Fluorine Green Ribbons", "Iridium Shoulder Glints",
                "Germanium Pale Seam", "Tellurium Two-Tone Collar", "Rhodium Turning Mirror Ears",
                "Samarium Detachable Arm", "Calcium Shell Water Pores", "Erbium Pink Clear Belly Ring",
                "Terbium Green-Light Cape", "Holmium Cream Veins", "Cerium Folded Chest Plate",
                "Titanium Oxide Bands", "Krypton Twin-Light Eye",
                "Canyon Camel", "Comet Hare", "Foam Swan", "Ice-Tusk Narwhal", "Jet-Stream Swallow", "Mist Heron",
                "Pinecone Pangolin", "Tsunami Shark", "Flame-Quilled Porcupine", "Geyser Elephant", "Wave Horse",
                "Volcano Rhino", "Waterfall Dragon", "Oak Guardian", "Storm Crow", "Sunfire Lion", "Terracotta Horse",
                "Aurora Serpent", "Shadow Panther", "Ash Phoenix", "Deep-Glow Anglerfish", "Frost Wolf",
                "Raincloud Frog", "Hailstone Penguin", "Mercury Slime", "Avalanche Ram", "Iceberg-Shelled Crab",
                "Cinder Cat", "Dewdrop Slime", "Magma Worm", "Bamboo Panda", "Nebula Whale", "Frozen Lantern Ghost",
                "Bonfire Bear", "Glacier Mammoth", "Brook Otter", "Petal Fairy", "Wind-Spiral Snail",
                "Autumn Leaf Squirrel", "Ruby Scarab", "Tide-Shell Turtle", "Cloud Sheep", "Furnace Golem",
                "Plasma Globe Ghost", "Lightning-Striped Tiger", "Stalactite Troll", "Plug-Tailed Goblin",
                "Thunderhorn Bull", "Emerald Mantis", "Whirlpool Octopus", "Circuit Snake", "Light Bulb Moth",
                "Battery Beetle", "Air-Puffed Blowfish", "Moss Sloth", "Snowflake Stag", "Frost Spider", "Magnet Crab",
                "Sapphire Peacock", "Geode Tortoise", "Cherry Blossom Crane", "Ember Fox", "Frostwing Dragon",
                "Thorn-Vine Serpent", "Candle Imp", "Diamond-Backed Snake", "Fossil Fish Ghost", "Blizzard Owl",
                "Prism Chameleon", "Gear-Shelled Snail", "Kite Ray", "Steam Lizard", "Hearth Hound", "Static-Fur Cat",
                "Kelp Serpent", "Leaf-Antlered Deer", "Fern Raptor", "Toadstool Ogre", "Amethyst Bat",
                "Obsidian Scorpion", "Firework Bird", "Cactus Owl", "Bronze Gorilla", "Flytrap Dragon",
                "Pumpkin Vine Golem", "Sand Tunnel Worm", "Radio Wave Bat", "Void Squid", "Ice Block Golem",
                "Cyclone Genie", "Lava Toad", "Neon Gecko", "Breeze Butterfly", "Smoke Serpent", "Lotus Koi",
                "Moonlight Moth" }));
            // None of them is a level of another theme (the plain crab, snail, seal, clam, beetle, hippo, hedgehog, owl,
            // whale, eel, lizard, bat, walrus and snowflake are): every level name is its own.
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "element-monsters").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("element-monsters", e.Name)));
                // LevelsToBeAdded's levels have art of their own (docs/LEVEL_PACK.md): what follows is the earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId)) continue;
                if (StarterPack.ShelfTo200Ids.Contains(e.LevelId))
                {
                    // The ninety-six more, each on a ground of its own: 48 x 48, every cell filled.
                    AssertFull48x48(level);
                    Assert.That(level.Picture.Palette.Length, Is.InRange(4, 10), e.LevelId);
                    continue;
                }
                // 48 x 48, every cell filled: a monster on a pale
                // sand.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette, Does.Contain("#e9e2cf"), e.LevelId + ": the pale sand");
                Assert.That(level.Picture.Palette.Length, Is.InRange(4, 9));
            }
        }

        [Test]
        public void TheCuteMonstersAreTwentyFourMonstersByDifficulty()
        {
            LevelPack pack = StarterPack.ReadCuteMonsters();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.CuteMonsterIds));
            ThemeDefinition monsters = Themes().Find("cute-monsters");
            Assert.That(monsters.Name, Is.EqualTo("Cute Monsters"));
            Assert.That(monsters.LevelIds, Is.EqualTo(StarterPack.CuteMonsterIds), "the theme is the two hundred, the easiest first");
            Assert.That(ThemeBefore("valentines"), Is.EqualTo("cute-monsters"), "on the shelf, after Element Monsters");
            Assert.That(pack.Levels.Select(e => e.Name), Is.EquivalentTo(new[] { "Fuzzy Monster", "Lanky Monster",
                "Buck-Toothed Monster", "Three-Eyed Monster", "Little Horned Monster", "Striped Monster",
                "Polka-Dot Monster", "Noodle-Armed Monster", "Pom-Pom Monster", "Tiny-Winged Monster", "Sock Monster",
                "Puddle Monster", "Grumpy Monster", "Sleepy Monster", "Bubblegum Monster", "Shy Monster",
                "Spiky Monster", "Gumdrop Monster", "Antenna Monster", "Under-the-Bed Monster", "Closet Monster",
                "Heart-Hugging Monster", "Flower-Crown Monster", "Patchwork Monster", "Fluffy Nightlight",
                "Bow-Eared Monster", "Tiny Spring Feet", "Marble-Eyed Monster", "Cloud Fringe Child",
                "Big Slippers Monster", "Cube Hat Monster", "Daisy with Earrings", "Spinning Belly Pocket",
                "Lantern-Tailed Monster", "Diagonal Backpack Walker", "Button-Elbow Monster", "Bubble-Head Carrier",
                "Yellow-Striped Rain Boots Monster", "Zipper-Pull Spines Monster", "Fogged-Glasses Shrinking Monster",
                "Pencil-Case Ears Monster", "Four-Finger Fan Bearer", "Little Belly Bell Monster",
                "Scarf-Wrapped Kite Collector", "Rainwater for Three Cups", "Freeing the Suction-Cup Cheeks",
                "Hiding Between Triangle Cushions", "Painting Its Own Shadow", "Upside-Down Bead Maze",
                "Sock Busker in a Silver Crescent", "Paper-Snow Clown", "Balloon for the Ceiling Spots",
                "Sticky Note Heart", "Two-Ribbon Cardboard Elevator", "Accordion Neck and the Gum Box",
                "Sewing Apprentice with a Pedal Tail", "Honeycomb with Folded Quilt Patches",
                "Three Ears and Yarn Bows", "Small Unicorn and Two Air Pockets",
                "Two Antenna Lamps and the Missing Stones", "The Fluffy Sequin Collector",
                "Little Traveler with the Last Puzzle Piece", "Two Paper Cup Tunnels",
                "Gardener and the Tiniest Droplet Hat", "Big-Nosed Monster Sorting the Mail",
                "Upside-Down Lampshade Hat", "Six-Fingered Monster with Jam on Its Nose",
                "Turtle Backpack and Spring-Arm Rain Boot", "Three Kite Knots around the Horns",
                "Numbered Pebbles and a Soft Cushion", "A Bell and the Paper Shadow Puppeteer",
                "Big Ears Signaling to Open a Lid", "Little Helper and the Kiwi Basket Wheel",
                "One-Eyed Collector and a Paper Fish Magnet", "Woolly Creature and Pocket Teacup",
                "Hazelnut Creature with a Two-Tone Tuft", "Upside-Down Mushroom-Cap Smile",
                "Round Creature with an Oversized Baking Mitt", "Twin Tails and Three Little Pinecones",
                "Melting Snowflake and a Curled Nose", "Yarn-Ball Creature with Flat Paws",
                "Three Eyes Peeking out of a Pouch", "Thistle Creature with Rain Beads",
                "Chalk Creature at the Board Edge", "Two-Tongued Fluffy Monster", "Furry Ears Under a Pot",
                "Hazelnut Boat Monster", "Two paws peeling a sticker", "Chalk Monster at the Window",
                "Side-Eye with a Fabric Tag", "Flat Nose and Wooden Pegs", "Belly Bucket Monster",
                "Wool Hat on a Chair", "Three Eyes and a Clothespin", "Two-Button Tipping Shoulder",
                "Three Fingers, Giant Needle", "Windblown Tail and Leaf Stem", "Tea Strainer Backpack",
                "Cardboard Shoe Three Toes", "Tall Ears in a Cup Collar", "Hat Monster's Reflection",
                "Three-Armed Leafy Monster", "Nose Over Secret Door Star", "Peeking Saltshaker Monster",
                "Sneezing Monster", "Ice-Skating Monster", "Hot-Air Balloon Monster", "Bubble Bath Monster",
                "Big-Footed Monster", "Zigzag Monster", "Chef Monster", "Noodle Bowl Monster", "Hatching Monster",
                "Raindrop Monster", "Sunflower Monster", "Leaf Pile Monster", "Guitarist Monster",
                "Thundercloud Monster", "Strawberry Monster", "Sofa Monster", "Mop-Haired Monster", "Wizard Monster",
                "Glow-in-the-Dark Monster", "Pretzel Monster", "Caped Hero Monster", "Rocket-Riding Monster",
                "Pillow Fort Monster", "Bookworm Monster", "Hide-and-Seek Monster", "Broccoli Monster",
                "Four-Armed Monster", "Pond Monster", "Spiral-Tailed Monster", "Teapot Monster", "Suitcase Monster",
                "Mailbox Monster", "Tissue Box Monster", "Seaweed-Haired Monster", "Fishing Monster", "Sweater Monster",
                "Mohawk Monster", "Moustache Monster", "Diving Monster", "Monster with Braces", "Tricycle Monster",
                "Moon Hammock Monster", "Toasted Marshmallow Monster", "Wobbly Jelly Monster", "Cowboy Monster",
                "Rainbow-Bellied Monster", "Avocado Monster", "Surfing Monster", "Toothbrushing Monster",
                "Long-Necked Monster", "Acorn-Capped Monster", "Little King Monster", "Drumming Monster",
                "Jump Rope Monster", "Big-Mouthed Monster", "Little Yeti Monster", "Toast Monster", "Soap Bar Monster",
                "Laundry Basket Monster", "Party Hat Monster", "Pancake Stack Monster", "Long-Tongued Monster",
                "Hula Hoop Monster", "Dandelion-Puff Monster", "Popcorn Monster", "Coil-Bodied Monster",
                "Star-Shaped Monster", "Astronaut Monster", "Alarm Clock Monster", "Detective Monster",
                "Skateboarding Monster", "Beehive Monster", "Swinging Monster", "Boom Box Monster",
                "Ear-Flying Monster", "Taco Monster", "Trampoline Monster", "Two-Headed Monster", "Seedling Monster",
                "Cherry Twin Monsters", "Juggling Monster", "Pineapple Monster", "Sushi Roll Monster",
                "Button-Eyed Ragdoll Monster", "Snowball Stack Monster", "Cactus Monster", "Many-Eyed Monster",
                "Umbrella Monster", "Cube-Shaped Monster", "Dust Bunny Monster", "Caterpillar Monster",
                "Cupcake Monster", "Pirate Monster", "Six-Legged Monster", "Pickle Jar Monster", "Ice Lolly Monster" }));
            // None of them is a level of another theme (the emojis' alien monster and Halloween's monster mask are):
            // every level name is its own.
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "cute-monsters").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("cute-monsters", e.Name)));
                // LevelsToBeAdded's levels have art of their own (docs/LEVEL_PACK.md): what follows is the earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId)) continue;
                if (StarterPack.ShelfTo200Ids.Contains(e.LevelId))
                {
                    // The ninety-six more, each on a ground of its own: 48 x 48, every cell filled.
                    AssertFull48x48(level);
                    Assert.That(level.Picture.Palette.Length, Is.InRange(4, 10), e.LevelId);
                    continue;
                }
                // 48 x 48, every cell filled: a monster on a pale
                // lime.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette, Does.Contain("#ecf6c8"), e.LevelId + ": the pale lime");
                Assert.That(level.Picture.Palette.Length, Is.InRange(4, 9));
            }
        }

        static string ThemeBefore(string themeId)
        {
            List<string> ids = Themes().Themes.Select(t => t.ThemeId).ToList();
            return ids[ids.IndexOf(themeId) - 1];
        }

        [Test]
        public void ValentinesDayIsFiftyThingsByDifficulty()
        {
            LevelPack pack = StarterPack.ReadValentines();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.ValentineIds));
            ThemeDefinition valentines = Themes().Find("valentines");
            Assert.That(valentines.Name, Is.EqualTo("Valentine's Day"));
            Assert.That(valentines.LevelIds, Is.EqualTo(StarterPack.ValentineIds), "the theme is the fifty, the easiest first");
            Assert.That(valentines.Visual.Cover, Is.EqualTo("val-cupids-arrow"));
            Assert.That(ThemeBefore("birthday"), Is.EqualTo("valentines"), "on the shelf, after Cute Monsters");
            // The twenty-six that brought the theme to fifty (Tools/level-art/draw_valentines_to_50.py), and the first twenty-four around them.
            string[] added =
            {
                "Two Foxes", "Two Mugs, One Heart", "Heart-Shaped Cloud", "String of Paper Hearts",
                "Love Note in a Bottle", "Heart in the Snow", "Hedgehogs in Love", "Top of the Big Wheel",
                "Box of Chocolates", "Heart in the Window", "Letter Sealed with Wax", "Heart-Shaped Pizza",
                "Picnic for Two", "Heart Kite", "Heart Cookies", "Ring in a Box", "Pair on a Park Bench",
                "Rose Petal Path", "Key to My Heart", "Heart Waffles", "Serenade at the Balcony", "Cross-Stitch Heart",
                "Cats with Heart Tails", "Heart Balloon Ride", "Heart on the Keys", "Giraffe Kiss"
            };
            Assert.That(pack.Levels.Select(e => e.Name).Where(added.Contains), Is.EqualTo(added));
            Assert.That(pack.Levels.Select(e => e.Name).Where(n => !added.Contains(n)), Is.EqualTo(new[] { "Cupid's Arrow", "Red Rose in a Vase", "Love Potion", "Valentine Teddy", "Heart Cake",
                "Toast for Two", "Swan Couple", "Penguin Couple", "Heart Lollipop", "Tandem Ride", "Heart Balloons",
                "Bouquet of Roses", "Valentine Mailbox", "Two Lovebirds", "February Fourteenth", "Shared Umbrella",
                "Heart Locket", "Carved Heart Tree", "Candlelight Dinner", "Heart Latte", "Candy Hearts", "Love Lock",
                "Dipped Strawberries", "Tunnel of Love" }));
            // None of them is a level of another theme (the emojis' hearts and the gifts' ring box, locket and chocolate
            // box are): every level name is its own.
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "valentines").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others, StringComparer.OrdinalIgnoreCase), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("valentines", e.Name)));
                // Every picture was made 48 x 48, every cell filled.
                Assert.That((level.Picture.Width, level.Picture.Height), Is.EqualTo((48, 48)), e.LevelId);
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 14), e.LevelId);
            }
        }

        [Test]
        public void TheBirthdayIsFiftyPartyThingsByDifficulty()
        {
            LevelPack pack = StarterPack.ReadBirthday();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.BirthdayIds));
            ThemeDefinition birthday = Themes().Find("birthday");
            Assert.That(birthday.Name, Is.EqualTo("Birthday"));
            Assert.That(birthday.LevelIds, Is.EqualTo(StarterPack.BirthdayIds), "the theme is the fifty, the easiest first");
            Assert.That(birthday.Visual.Cover, Is.EqualTo("bday-three-tier-cake"));
            Assert.That(ThemeBefore("birthday"), Is.EqualTo("valentines"), "on the shelf, after Valentine's Day");
            // The twenty-six that brought the theme to fifty (Tools/level-art/draw_birthday_to_50.py), and the first twenty-four around them.
            string[] added =
            {
                "Birthday Dance Floor", "Dog Steals the Cake", "Dinosaur Cake", "Balloon Arch", "Bouncy Castle",
                "Birthday Donut Tower", "Cupcake Stand", "Party Sack Race", "Party Goody Bags", "Rocket Cake",
                "Party Treasure Hunt", "Giant Lollipops", "Face Painted like a Tiger", "Birthday Magic Show",
                "Unicorn Cake", "Row of Party Hats", "Bubbles at the Party", "Birthday Puppet Show",
                "Blowing Out the Candles", "Pass the Parcel", "Robot in a Party Hat", "Party Blower", "Party Plate",
                "Birthday on the Calendar", "Party Photo Booth", "Number Five Cake"
            };
            Assert.That(pack.Levels.Select(e => e.Name).Where(added.Contains), Is.EqualTo(added));
            Assert.That(pack.Levels.Select(e => e.Name).Where(n => !added.Contains(n)), Is.EqualTo(new[] { "Three-Tier Birthday Cake", "Musical Chairs", "Balloon Dog", "Stack of Presents", "Birthday Train",
                "Kitten and Cupcake", "Birthday Sundae", "Bunch of Party Balloons", "Make a Wish",
                "Puppy in a Party Hat", "Surprise in the Box", "Slice of Birthday Cake", "Rabbit in the Hat",
                "Party Clown", "Party Punch Bowl", "Party Bunting", "Birthday Card", "Party Invitation",
                "Birthday Badge", "Paper Party Crown", "Number Ten Balloons", "Cake Pops", "Jar of Party Sweets",
                "Pin the Tail" }));
            // None of them is a level of another theme (the gifts' party hat and pinata, the emojis' birthday cake and
            // New Year's confetti and party horn are): every level name is its own.
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "birthday").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others, StringComparer.OrdinalIgnoreCase), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("birthday", e.Name)));
                // Every picture was made 48 x 48, every cell filled.
                Assert.That((level.Picture.Width, level.Picture.Height), Is.EqualTo((48, 48)), e.LevelId);
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 14), e.LevelId);
            }
        }

        [Test]
        public void TheMothersDayIsFiftyThingsOfTheDayByDifficulty()
        {
            LevelPack pack = StarterPack.ReadMothersDay();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.MothersDayIds));
            ThemeDefinition mothersDay = Themes().Find("mothers-day");
            Assert.That(mothersDay.Name, Is.EqualTo("Mother's Day"));
            Assert.That(mothersDay.LevelIds, Is.EqualTo(StarterPack.MothersDayIds), "the theme is the fifty, the easiest first");
            Assert.That(mothersDay.Visual.Cover, Is.EqualTo("mom-carnations"));
            Assert.That(mothersDay.Visual.Environment, Is.EqualTo("mothers-garden"));
            Assert.That(ThemeBefore("mothers-day"), Is.EqualTo("birthday"), "on the shelf, after Birthday");
            // The twenty-six that brought the theme to fifty (Tools/level-art/draw_mothers_day_to_50.py), and the first twenty-four around them.
            string[] added =
            {
                "Whale and Her Calf", "Ewe and Lamb", "Mare and Foal", "Mom's Sewing Machine", "Plaiting Her Hair",
                "Planting with Mom", "Swan and Her Cygnets", "Push on the Swing", "Koala on Mom's Back",
                "Mom's Photo Album", "Owl and Her Owlets", "Hug for Mom", "Bubble Bath for Mom",
                "Heart Necklace for Mom", "Scarf Mom Knitted", "Baking with Mom", "Balloon for Mom",
                "Slippers with a Bow", "Baby in a Sling", "Flower Crown", "Under Mom's Umbrella", "Super Mom",
                "Giraffe and Her Little One", "Hand-Painted Vase", "Tulips for Mom", "Lullaby by the Window"
            };
            Assert.That(pack.Levels.Select(e => e.Name).Where(added.Contains), Is.EqualTo(added));
            Assert.That(pack.Levels.Select(e => e.Name).Where(n => !added.Contains(n)), Is.EqualTo(new[] { "Mother Duck and Ducklings", "Walking Hand in Hand", "Pram in the Park",
                "Cat and Her Kittens", "Crib Under a Mobile", "Cake for Mom", "Mom's Morning Mug",
                "Mother Hen and Chicks", "Tea for Mom and Me", "Breakfast in Bed", "Feeding the Nestlings",
                "Macaroni Necklace", "Elephant and Her Calf", "Mother Bear and Cub", "Mom's Pocket Apron",
                "Knitting Basket", "Kangaroo and Joey", "Carnations in Paper", "Handprint Flowers",
                "Crayon Card for Mom", "Bedtime Story", "Drawing on the Fridge", "Second Sunday of May",
                "Grandma's Rocking Chair" }));
            // None of them is a level of another theme (Valentine's roses, the gifts' mug and perfume, the emojis' family are).
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "mothers-day").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others, StringComparer.OrdinalIgnoreCase), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("mothers-day", e.Name)));
                // Every picture was drawn 48 x 48, every cell filled.
                Assert.That((level.Picture.Width, level.Picture.Height), Is.EqualTo((48, 48)), e.LevelId);
                Assert.That(level.Picture.Cells, Has.None.LessThan(0), e.LevelId);
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 14), e.LevelId);
            }
        }

        [Test]
        public void TheFathersDayIsFiftyThingsOfTheDayByDifficulty()
        {
            LevelPack pack = StarterPack.ReadFathersDay();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.FathersDayIds));
            ThemeDefinition fathersDay = Themes().Find("fathers-day");
            Assert.That(fathersDay.Name, Is.EqualTo("Father's Day"));
            Assert.That(fathersDay.LevelIds, Is.EqualTo(StarterPack.FathersDayIds), "the theme is the fifty, the easiest first");
            Assert.That(fathersDay.Visual.Cover, Is.EqualTo("dad-shirt-card"));
            Assert.That(fathersDay.Visual.Environment, Is.EqualTo("dads-backyard"));
            Assert.That(ThemeBefore("fathers-day"), Is.EqualTo("mothers-day"), "on the shelf, after Mother's Day");
            // The twenty-six that brought the theme to fifty (Tools/level-art/draw_fathers_day_to_50.py), and the first twenty-four around them.
            string[] added =
            {
                "Fox and His Kit", "Number One Dad Medal", "Sandcastle with Dad", "Snowman with Dad",
                "Elephant Shower with Dad", "Mowing with Dad's Machine", "Chess with Dad", "Football with Dad",
                "Dad's Toolbox", "Dad's Old Car", "Gorilla and Little One", "Dad Asleep on the Sofa",
                "Grandpa's Hat and Moustache", "Striped Socks for Dad", "Swimming Lesson", "Drawer of Bow Ties",
                "High Five", "Rowing with Dad", "First Tie", "Dad's Record Player", "Eagle Father and Eaglet",
                "Dad's Reading Glasses", "Grill Apron", "Dad's Favourite Cap", "Super Dad", "Train Set on the Floor"
            };
            Assert.That(pack.Levels.Select(e => e.Name).Where(added.Contains), Is.EqualTo(added));
            Assert.That(pack.Levels.Select(e => e.Name).Where(n => !added.Contains(n)), Is.EqualTo(new[] { "Penguin Father and Chick", "Little Hand, Big Hand", "Backyard Barbecue",
                "Building a Tree House", "Game of Catch", "Lion and His Cub", "Mustache Mug",
                "Camping with Dad", "Dad's Evening Paper", "Pancake Stack for Dad",
                "Wolf and Pup at Moonrise", "Washing Dad's Car", "Dad's Shaving Shelf", "Fishing with Dad",
                "Watch in a Gift Box", "Shirt and Tie Card", "Flying a Kite with Dad",
                "Seahorse Father and Babies", "First Bike Ride", "Big Boots, Little Boots",
                "Ride on Dad's Shoulders", "Third Sunday of June", "Golden Cup for Dad", "Dad's Workbench" }));
            // None of them is a level of another theme (the wardrobe's necktie, the sports' trophy, the sky's kite are).
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "fathers-day").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others, StringComparer.OrdinalIgnoreCase), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("fathers-day", e.Name)));
                // Every picture was drawn 48 x 48, every cell filled.
                Assert.That((level.Picture.Width, level.Picture.Height), Is.EqualTo((48, 48)), e.LevelId);
                Assert.That(level.Picture.Cells, Has.None.LessThan(0), e.LevelId);
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 15), e.LevelId);
            }
        }

        [Test]
        public void TheStreetIsFiftyThingsOfAStreetByDifficulty()
        {
            LevelPack pack = StarterPack.ReadStreet();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.StreetIds));
            ThemeDefinition street = Themes().Find("street");
            Assert.That(street.Name, Is.EqualTo("Street"));
            Assert.That(street.LevelIds, Is.EqualTo(StarterPack.StreetIds), "the theme is the fifty, the easiest first");
            Assert.That(street.Visual.Cover, Is.EqualTo("street-lamp"));
            Assert.That(street.Visual.Environment, Is.EqualTo("street-corner"));
            Assert.That(ThemeBefore("street"), Is.EqualTo("fathers-day"));
            // The twenty-six that brought the theme to fifty (Tools/level-art/draw_street_to_50.py), and the first twenty-four around them.
            string[] added =
            {
                "Street Fountain Tap", "Tree in the Pavement", "Charging Post", "Hump in the Road",
                "Statue and Pigeons", "Roadworks", "Pavement Cafe", "Bottle Bank", "Post Box on the Corner",
                "Hanging Flower Baskets", "Fountain on the Square", "Zebra Crossing", "Chestnut Cart",
                "Puddle After the Rain", "Washing across the Alley", "Street Clock", "Umbrella Street", "Painted Wall",
                "Bikes at the Railings", "Painted Steps", "Street Sweeper's Cart", "Telephone Box", "Book Exchange Box",
                "Hopscotch on the Pavement", "Simit Cart", "Cash Machine in the Wall"
            };
            Assert.That(pack.Levels.Select(e => e.Name).Where(added.Contains), Is.EqualTo(added));
            Assert.That(pack.Levels.Select(e => e.Name).Where(n => !added.Contains(n)), Is.EqualTo(new[] { "Sidewalk", "Grit Bin", "Bollard", "Street Lamp", "Planter Barrier", "Recycling Bin",
                "Street Name Sign", "Bench", "Dog Waste Bin", "Cat Shelter", "Fire Hydrant",
                "Traffic Camera", "Signpost", "Storm Drain", "Manhole Cover", "Advertising Column",
                "Pedestrian Light", "Street Cabinet", "Utility Pole", "Newsstand", "Parking Meter",
                "Convex Mirror", "Vending Machine", "Billboard" }));
            // None of them is a level of another theme (the signs' parking and pedestrian crossing, the fruits' vending machine are).
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "street").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others, StringComparer.OrdinalIgnoreCase), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("street", e.Name)));
                // Every picture was drawn 48 x 48, every cell filled.
                Assert.That((level.Picture.Width, level.Picture.Height), Is.EqualTo((48, 48)), e.LevelId);
                Assert.That(level.Picture.Cells, Has.None.LessThan(0), e.LevelId);
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 15), e.LevelId);
            }
        }

        [Test]
        public void TheNeighborhoodShopsAreFiftyShopsByDifficulty()
        {
            LevelPack pack = StarterPack.ReadNeighborhood();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.NeighborhoodIds));
            ThemeDefinition shops = Themes().Find("neighborhood");
            Assert.That(shops.Name, Is.EqualTo("Neighborhood Shops"));
            Assert.That(shops.LevelIds, Is.EqualTo(StarterPack.NeighborhoodIds), "the theme is the fifty, the easiest first");
            Assert.That(shops.Visual.Environment, Is.EqualTo("shopping-street"));
            Assert.That(ThemeBefore("neighborhood"), Is.EqualTo("street"), "on the shelf, after Street");
            // The twenty-six that brought the theme to fifty (Tools/level-art/draw_neighborhood_to_50.py), and the first twenty-four around them.
            string[] added =
            {
                "Pet Shop", "Playground", "Ice Cream Parlour", "Car Wash on the Avenue", "Coffee Roaster",
                "Vet on the Corner", "Engine in the Fire Station", "Music Shop", "Tailor's Window", "Fishmonger",
                "Watchmaker", "Post Office on the Square", "Pizzeria", "Bank on the Corner", "Plant Nursery",
                "Corner Bakery", "Photo Studio", "Cheese Shop", "Laundrette", "Primary School", "Record Shop",
                "Sweet Shop", "Cobbler", "Antique Shop", "Dentist's Sign", "Hat Shop"
            };
            Assert.That(pack.Levels.Select(e => e.Name).Where(added.Contains), Is.EqualTo(added));
            Assert.That(pack.Levels.Select(e => e.Name).Where(n => !added.Contains(n)), Is.EquivalentTo(new[] { "Corner Shop", "Greengrocer",
                "Butcher Shop", "Hair Salon", "Pharmacy", "Florist", "Stationery Shop", "Tea House", "Shoeshine Box",
                "Dry Cleaner", "Hardware Store", "Locksmith", "Nut Shop", "Doner Shop", "Toy Shop", "Phone Shop",
                "Optician", "Glassware Shop", "Haberdashery", "Bookshop", "Herbalist", "Print Shop", "Bike Shop",
                "Diner" }));
            // None of them is a level of another theme (the jobs' baker and tailor and the emojis' barber pole are):
            // every level name is its own.
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "neighborhood").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("neighborhood", e.Name)));
                // 48 x 48, every cell filled: a shop under a
                // pale sky.
                AssertFull48x48(level);
                if (added.Contains(e.Name))
                {
                    // The added ones have backgrounds of their own.
                    Assert.That(level.Picture.Palette.Length, Is.InRange(5, 14), e.LevelId);
                    continue;
                }
                Assert.That(level.Picture.Palette, Does.Contain("#cddff2"), e.LevelId + ": the pale sky");
                Assert.That(level.Picture.Palette.Length, Is.InRange(4, 9));
            }
        }

        [Test]
        public void TheBazaarIsFiftySightsOfAStreetMarketByDifficulty()
        {
            LevelPack pack = StarterPack.ReadBazaar();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.BazaarIds));
            ThemeDefinition bazaar = Themes().Find("bazaar");
            Assert.That(bazaar.Name, Is.EqualTo("Bazaar"));
            Assert.That(bazaar.LevelIds, Is.EqualTo(StarterPack.BazaarIds), "the theme is the fifty, the easiest first");
            Assert.That(bazaar.Visual.Environment, Is.EqualTo("market-day"));
            Assert.That(ThemeBefore("bazaar"), Is.EqualTo("neighborhood"), "on the shelf, after Neighborhood Shops");
            // The twenty-six that brought the theme to fifty (Tools/level-art/draw_bazaar_to_50.py), and the first twenty-four around them.
            string[] added =
            {
                "Pyramid of Tomatoes", "Market from Above", "Pickle Tubs", "Hanging Scale", "Fish on Ice",
                "Wheels of Cheese", "Lemonade Seller", "Buckets of Cut Flowers", "Box of Chicks", "Basket Stall",
                "Sock Stall", "Cat under the Stall", "Honey Jar Stall", "Corn on the Coals", "Village Bread Stall",
                "Trays of Eggs", "Rail of Dresses", "Strings of Dried Aubergines", "Porter's Basket", "Toy Stall",
                "Crates of Apples", "Watermelon Stall", "Price on a Stick", "Rug Seller", "Copper Stall", "Olive Stall"
            };
            Assert.That(pack.Levels.Select(e => e.Name).Where(added.Contains), Is.EqualTo(added));
            Assert.That(pack.Levels.Select(e => e.Name).Where(n => !added.Contains(n)), Is.EquivalentTo(new[] { "Awning", "Scale Weights",
                "Shopping Trolley", "String Bag", "Spice Sacks", "Parsley Bunch", "Gozleme Griddle", "Tea Tray",
                "Produce Crate", "Plastic Stool", "Hanging Stall Lamp", "Tarp", "Tasting Slice", "Paper Bag",
                "Sapling Stall", "Lace Stall", "Pottery Stall", "Shouting Vendor", "Market Setup", "Closing Time Sale",
                "Seed Cone", "Headscarf Stall", "Cookware Stall", "Cash Tin" }));
            // None of them is a level of another theme (the emojis' shopping cart and balance scale are): every level name
            // is its own.
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "bazaar").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("bazaar", e.Name)));
                // 48 x 48, every cell filled: a sight of the
                // market on a pale straw.
                AssertFull48x48(level);
                if (added.Contains(e.Name))
                {
                    // The added ones have backgrounds of their own.
                    Assert.That(level.Picture.Palette.Length, Is.InRange(5, 14), e.LevelId);
                    continue;
                }
                Assert.That(level.Picture.Palette, Does.Contain("#f4e9d3"), e.LevelId + ": the pale straw");
                Assert.That(level.Picture.Palette.Length, Is.InRange(4, 9));
            }
        }

        [Test]
        public void TheSocialMediaAreFiftyThingsOfAPhoneByDifficulty()
        {
            LevelPack pack = StarterPack.ReadSocial();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.SocialIds));
            ThemeDefinition social = Themes().Find("social");
            Assert.That(social.Name, Is.EqualTo("Social Media"));
            Assert.That(social.LevelIds, Is.EqualTo(StarterPack.SocialIds), "the theme is the fifty, the easiest first");
            Assert.That(social.Visual.Environment, Is.EqualTo("social-feed"));
            Assert.That(ThemeBefore("social"), Is.EqualTo("bazaar"), "on the shelf, after Bazaar");
            // The twenty-six that brought the theme to fifty (Tools/level-art/draw_social_to_50.py), and the first twenty-four around them.
            string[] added =
            {
                "Blocked User", "New Followers", "Pinned Message", "Verified Badge", "Double Tap", "Hashtag", "Mention",
                "Saved Posts", "Muted Chat", "Check In Here", "Dance Video", "Photo Before Eating", "Share the Post",
                "Event Invite", "Vanishing Photo", "Selfie Stick", "Memories", "Link in the Bio", "Friends Online",
                "Screen Time", "Friend Request", "Cat-Ear Filter", "Missed Call", "Ring Light", "Birthday Reminder",
                "Comment Thread"
            };
            Assert.That(pack.Levels.Select(e => e.Name).Where(added.Contains), Is.EqualTo(added));
            Assert.That(pack.Levels.Select(e => e.Name).Where(n => !added.Contains(n)), Is.EquivalentTo(new[] { "Read Receipts", "Typing Indicator", "Trending Arrow", "Notification Badge", "Follow Button", "Voice Message",
                "Story Ring", "Profile Picture", "Sticker", "Last Seen", "Poll", "Floating Hearts", "Photo Filter",
                "Live Stream", "Emoji Reaction", "GIF", "Verification Code", "Photo Carousel", "Video Call",
                "Group Chat", "Timeline", "Audio Room", "Post Grid", "Spoiler Blur" }));
            // None of them is a level of another theme (the emojis' bell, speech balloon and two hearts are): every
            // level name is its own.
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "social").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("social", e.Name)));
                // 48 x 48, every cell filled: a thing of
                // social media on a pale periwinkle.
                AssertFull48x48(level);
                if (added.Contains(e.Name))
                {
                    // The added ones have backgrounds of their own.
                    Assert.That(level.Picture.Palette.Length, Is.InRange(5, 14), e.LevelId);
                    continue;
                }
                Assert.That(level.Picture.Palette, Does.Contain("#d9e1fa"), e.LevelId + ": the pale periwinkle");
                Assert.That(level.Picture.Palette.Length, Is.InRange(4, 9));
            }
        }

        [Test]
        public void TheIndoorSignsAreFiftySignsOfABuildingByDifficulty()
        {
            LevelPack pack = StarterPack.ReadIndoorSigns();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.IndoorSignIds));
            ThemeDefinition signs = Themes().Find("indoor-signs");
            Assert.That(signs.Name, Is.EqualTo("Indoor Signs"));
            Assert.That(signs.LevelIds, Is.EqualTo(StarterPack.IndoorSignIds), "the theme is the fifty, the easiest first");
            Assert.That(signs.Visual.Environment, Is.EqualTo("public-lobby"));
            Assert.That(ThemeBefore("indoor-signs"), Is.EqualTo("social"), "on the shelf, after Social Media");
            // The twenty-six that brought the theme to fifty (Tools/level-art/draw_indoor_signs_to_50.py), and the first twenty-four around them.
            string[] added =
            {
                "Third Floor", "Ring the Bell", "Toilets", "Reserved", "First Aid Point", "Baby Changing",
                "Fire Hose Reel", "No Smoking Indoors", "Cloakroom", "Guide Dogs Welcome", "Lift", "Step-Free Route",
                "Information Desk", "Electric Shock Risk", "Fitting Rooms", "Phones Off", "No Running",
                "Keep the Door Shut", "Fire Extinguisher Sign", "Meeting in Progress", "Watch Your Head",
                "Showers This Way", "Pay Here", "Lost and Found", "Drinking Water", "Quiet Please"
            };
            Assert.That(pack.Levels.Select(e => e.Name).Where(added.Contains), Is.EqualTo(added));
            Assert.That(pack.Levels.Select(e => e.Name).Where(n => !added.Contains(n)), Is.EquivalentTo(new[] { "Emergency Exit", "Push Sign", "Pull Sign", "Stairs Sign", "Open Sign", "Closed Sign", "Fire Alarm",
                "Wet Floor", "No Pets", "No Food or Drink", "No Photography", "Remove Shoes", "Do Not Touch",
                "Staff Only", "Assembly Point", "Nursing Room", "Wash Your Hands", "CCTV Sign", "Take a Number",
                "Prayer Room", "Mind the Step", "Occupied or Vacant", "Opening Hours", "You Are Here Map" }));
            // None of them is a level of another theme (the hotel's Do Not Disturb Sign and the traffic signs are
            // others): every level name is its own.
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "indoor-signs").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("indoor-signs", e.Name)));
                // 48 x 48, every cell filled: a sign on a
                // pale mint wall.
                AssertFull48x48(level);
                if (added.Contains(e.Name))
                {
                    // The added ones have backgrounds of their own.
                    Assert.That(level.Picture.Palette.Length, Is.InRange(5, 14), e.LevelId);
                    continue;
                }
                Assert.That(level.Picture.Palette, Does.Contain("#d6ebe0"), e.LevelId + ": the pale mint wall");
                Assert.That(level.Picture.Palette.Length, Is.InRange(4, 9));
            }
        }

        [Test]
        public void TheLaundrySymbolsAreFiftyCareLabelsByDifficulty()
        {
            LevelPack pack = StarterPack.ReadLaundrySymbols();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.LaundrySymbolIds));
            ThemeDefinition laundry = Themes().Find("laundry-symbols");
            Assert.That(laundry.Name, Is.EqualTo("Laundry Symbols"));
            Assert.That(laundry.LevelIds, Is.EqualTo(StarterPack.LaundrySymbolIds), "the theme is the fifty, the easiest first");
            Assert.That(laundry.Visual.Environment, Is.EqualTo("laundry-room"));
            Assert.That(ThemeBefore("laundry-symbols"), Is.EqualTo("indoor-signs"), "on the shelf, after Indoor Signs");
            // The twenty-six that brought the theme to fifty (Tools/level-art/draw_laundry_symbols_to_50.py), and the first twenty-four around them.
            string[] added =
            {
                "Wash at 50", "Iron Without Steam", "Iron with Steam", "Dry Out of the Sun", "Wash at 20",
                "Very Gentle Wash", "Tumble Dry High", "Do Not Wet Clean", "Iron Under a Cloth", "Slow Spin",
                "Easy-Care Wash", "Drip Dry in Shade", "Gentle Dry Clean", "Do Not Soak", "Wool Wash", "Wash at 70",
                "Close the Zips", "Tumble Dry Without Heat", "Do Not Wring", "Use a Laundry Bag", "Reshape While Damp",
                "Half Load Only", "Wash with Like Colours", "Wash Inside Out", "Cold Wash", "Dry Flat in Shade"
            };
            Assert.That(pack.Levels.Select(e => e.Name).Where(added.Contains), Is.EqualTo(added));
            Assert.That(pack.Levels.Select(e => e.Name).Where(n => !added.Contains(n)), Is.EquivalentTo(new[] { "Bleach Allowed", "Wash at 30", "Line Dry", "Iron Low", "Dry Flat", "Non-Chlorine Bleach", "Wash at 40",
                "Drip Dry", "Gentle Wash", "Hand Wash Symbol", "Iron Medium", "Tumble Dry Low", "Do Not Wash",
                "Wash at 90", "Do Not Iron", "Wet Clean", "Tumble Dry Normal", "Wash at 60", "Do Not Bleach",
                "Dry in Shade", "Iron High", "Do Not Dry Clean", "Dry Clean", "Do Not Tumble Dry" }));
            // None of them is a level of another theme (Iron and Clothes Hanger, of other themes, are things, not
            // symbols): every level name is its own.
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "laundry-symbols").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("laundry-symbols", e.Name)));
                // 48 x 48, every cell filled: a care label on
                // a pale rose.
                AssertFull48x48(level);
                if (added.Contains(e.Name))
                {
                    // The added ones have backgrounds of their own.
                    Assert.That(level.Picture.Palette.Length, Is.InRange(5, 14), e.LevelId);
                    continue;
                }
                Assert.That(level.Picture.Palette, Does.Contain("#f3d7df"), e.LevelId + ": the pale rose");
                Assert.That(level.Picture.Palette.Length, Is.InRange(4, 9));
            }
        }

        [Test]
        public void TheChoresAreFiftyJobsByDifficulty()
        {
            LevelPack pack = StarterPack.ReadChores();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.ChoreIds));
            ThemeDefinition chores = Themes().Find("chores");
            Assert.That(chores.Name, Is.EqualTo("Chores"));
            Assert.That(chores.LevelIds, Is.EqualTo(StarterPack.ChoreIds), "the theme is the fifty, the easiest first");
            Assert.That(chores.Visual.Environment, Is.EqualTo("tidy-home"));
            Assert.That(ThemeBefore("chores"), Is.EqualTo("laundry-symbols"), "on the shelf, after Laundry Symbols");
            // The twenty-six that brought the theme to fifty (Tools/level-art/draw_chores_to_50.py), and the first twenty-four around them.
            string[] added =
            {
                "Vacuuming the Rug", "Raking the Yard", "Mowing the Lawn", "Painting the Wall", "Mopping the Floor",
                "Making the Bed Neatly", "Cleaning the Litter Box", "Descaling the Kettle", "Watering the Houseplants",
                "Filling the Compost", "Polishing the Mirror", "Sweeping the Steps", "Cobweb in the Corner",
                "Chore Chart", "Sorting the Recycling", "Cleaning the Windows", "Pairing the Socks",
                "Wiping Out the Fridge", "Changing a Light Bulb", "Scrubbing the Bathtub", "Hanging a Picture",
                "Beating the Rug", "Dusting the Shelf", "Starting the Washing", "Loading the Dishwasher",
                "Ironing a Shirt"
            };
            Assert.That(pack.Levels.Select(e => e.Name).Where(added.Contains), Is.EqualTo(added));
            Assert.That(pack.Levels.Select(e => e.Name).Where(n => !added.Contains(n)), Is.EquivalentTo(new[] { "Taking Out Trash", "Washing Balcony", "Kneading Dough", "Repotting Plant", "Folding Laundry",
                "Duvet Cover Struggle", "Fluffing Pillows", "Sewing a Button", "Polishing Shoes",
                "Chopping Vegetables", "Washing Dishes", "Hanging Laundry", "Shopping List", "Clearing the Table",
                "Seasonal Wardrobe Swap", "Pet Bath", "Tidying Toys", "Setting the Table", "Hanging Curtains",
                "Sorting Laundry", "Drying Dishes", "Cleaning Oven", "Organizing Closet", "Organizing Pantry" }));
            // None of them is a level of another theme (the kitchen's things are tools; these are the jobs): every
            // level name is its own.
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "chores").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("chores", e.Name)));
                // 48 x 48, every cell filled: a job about
                // the house on a pale peach.
                AssertFull48x48(level);
                if (added.Contains(e.Name))
                {
                    // The added ones have backgrounds of their own.
                    Assert.That(level.Picture.Palette.Length, Is.InRange(5, 14), e.LevelId);
                    continue;
                }
                Assert.That(level.Picture.Palette, Does.Contain("#fbe1cf"), e.LevelId + ": the pale peach");
                Assert.That(level.Picture.Palette.Length, Is.InRange(4, 9));
            }
        }

        [Test]
        public void TheWeekendIsFiftyWaysToSpendADayOffByDifficulty()
        {
            LevelPack pack = StarterPack.ReadWeekend();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.WeekendIds));
            ThemeDefinition weekend = Themes().Find("weekend");
            Assert.That(weekend.Name, Is.EqualTo("Weekend"));
            Assert.That(weekend.LevelIds, Is.EqualTo(StarterPack.WeekendIds), "the theme is the fifty, the easiest first");
            Assert.That(weekend.Visual.Environment, Is.EqualTo("day-off"));
            Assert.That(ThemeBefore("weekend"), Is.EqualTo("chores"), "on the shelf, after Chores");
            // The twenty-six that brought the theme to fifty (Tools/level-art/draw_weekend_to_50.py), and the first twenty-four around them.
            string[] added =
            {
                "Ferry to the Island", "Apple Picking", "Ice Skating Afternoon", "Trip to the Zoo", "Bowling Evening",
                "Morning at the Dog Park", "Stargazing Night", "Mini Golf", "Saturday Bike Ride",
                "Songs by the Campfire", "Canoe on the Lake", "Day at the Pool", "Book in a Hammock", "Pizza Night",
                "Jigsaw on the Table", "Picnic in the Park", "Night at the Funfair", "Photo Walk", "Long Bubble Bath",
                "Museum Day", "Weekend Road Trip", "Lakeside Fishing", "Open-Air Cinema", "Baking Day", "Library Visit",
                "Chess in the Park"
            };
            Assert.That(pack.Levels.Select(e => e.Name).Where(added.Contains), Is.EqualTo(added));
            Assert.That(pack.Levels.Select(e => e.Name).Where(n => !added.Contains(n)), Is.EquivalentTo(new[]
            {
                "Seaside Walk", "Friends Meetup", "Forest Hike", "Tree Planting", "Sleeping In", "Coffee Fortune",
                "Movie Night", "Beach Cleanup", "Tea Time", "Birdwatching", "Afternoon Nap", "Gardening Day",
                "Tea Garden", "Shelter Visit", "Concert", "Pajama Day", "Flea Market", "Karaoke Night",
                "Rainy Day In", "Family Sunday Dinner", "Long Breakfast", "Balcony Coffee", "Game Night",
                "Street Festival"
            }));
            // None of them is a level of another theme (the chores are the week's work; these are its rest): every
            // level name is its own.
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "weekend").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("weekend", e.Name)));
                // 48 x 48, every cell filled: a way to spend a day
                // off, with the theme's pale lemon as its light.
                AssertFull48x48(level);
                if (added.Contains(e.Name))
                {
                    // The added ones have backgrounds of their own.
                    Assert.That(level.Picture.Palette.Length, Is.InRange(5, 14), e.LevelId);
                    continue;
                }
                Assert.That(level.Picture.Palette, Does.Contain("#fbf0b8"), e.LevelId + ": the pale lemon");
                Assert.That(level.Picture.Palette.Length, Is.InRange(4, 9));
            }
        }

        [Test]
        public void TheSeasonalChoresAreFiftyJobsOfTheYearByDifficulty()
        {
            LevelPack pack = StarterPack.ReadSeasonalChores();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.SeasonalChoreIds));
            ThemeDefinition seasonal = Themes().Find("seasonal-chores");
            Assert.That(seasonal.Name, Is.EqualTo("Seasonal Chores"));
            Assert.That(seasonal.LevelIds, Is.EqualTo(StarterPack.SeasonalChoreIds), "the theme is the fifty, the easiest first");
            Assert.That(seasonal.Visual.Environment, Is.EqualTo("village-yard"));
            Assert.That(ThemeBefore("seasonal-chores"), Is.EqualTo("weekend"), "on the shelf, after Weekend");
            // The twenty-six that brought the theme to fifty (Tools/level-art/draw_seasonal_chores_to_50.py), and the first twenty-four around them.
            string[] added =
            {
                "Sowing the Seeds", "Snow off the Roof", "Milling the Flour", "Airing the Quilts", "Digging Potatoes",
                "Braiding Onions", "Churning Butter", "Cotton Picking", "Reaping the Wheat", "Sunflower Harvest",
                "Apricots on the Roof", "Sweeping the Chimney", "Taking the Honey", "Strawberry Picking",
                "Pruning the Trees", "Cherry Picking", "Whitewashing the Wall", "Pumpkins for Winter", "Making Cheese",
                "Boiling Soap", "Winter Tyres", "Fixing the Fly Screen", "Ploughing the Field", "Corn Harvest",
                "Seedlings on the Sill", "Painting the Boat"
            };
            Assert.That(pack.Levels.Select(e => e.Name).Where(added.Contains), Is.EqualTo(added));
            Assert.That(pack.Levels.Select(e => e.Name).Where(n => !added.Contains(n)), Is.EquivalentTo(new[]
            {
                "Walnut Harvest", "Tea Picking", "Shoveling Snow", "Making Tomato Paste", "Pickling", "Making Jam",
                "Cutting Noodles", "Highland Migration", "Boiling Molasses", "Chopping Firewood", "Grape Harvest",
                "Sheep Shearing", "Olive Harvest", "Hazelnut Picking", "Hay Bale", "Sun Drying Tomatoes",
                "Pepper String", "Setting Up Stove", "Winter Coal", "Spring Cleaning", "Carpet Washing",
                "Sorting Beans", "Rolling Yufka", "Drying Grapes"
            }));
            // None of them is a level of another theme (Chores has the work of every week, Weekend the days
            // off; these come round once a year): every level name is its own.
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "seasonal-chores").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("seasonal-chores", e.Name)));
                // 48 x 48, every cell filled: a job of the
                // year, on the theme's pale sage.
                AssertFull48x48(level);
                if (added.Contains(e.Name))
                {
                    // The added ones have backgrounds of their own.
                    Assert.That(level.Picture.Palette.Length, Is.InRange(5, 14), e.LevelId);
                    continue;
                }
                Assert.That(level.Picture.Palette, Does.Contain("#e2e8cb"), e.LevelId + ": the pale sage");
                Assert.That(level.Picture.Palette.Length, Is.InRange(4, 9));
            }
        }

        [Test]
        public void TheCafeIsFiftyThingsOnAndAroundItsTablesByDifficulty()
        {
            LevelPack pack = StarterPack.ReadCafe();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.CafeIds));
            ThemeDefinition cafe = Themes().Find("cafe");
            Assert.That(cafe.Name, Is.EqualTo("Cafe"));
            Assert.That(cafe.LevelIds, Is.EqualTo(StarterPack.CafeIds), "the theme is the fifty, the easiest first");
            Assert.That(cafe.Visual.Environment, Is.EqualTo("coffee-corner"));
            Assert.That(ThemeBefore("cafe"), Is.EqualTo("seasonal-chores"), "on the shelf, after Seasonal Chores");
            // The twenty-six that brought the theme to fifty (Tools/level-art/draw_cafe_to_50.py), and the first twenty-four around them.
            string[] added =
            {
                "Cafe Cat", "Pendant Lamps", "Tea Infuser", "Affogato", "Iced Coffee", "Slice of Cheesecake",
                "Croissant on a Plate", "Cocoa with Marshmallows", "Coffee in the Press", "Laptop Corner",
                "Layered Latte", "Rosetta in the Foam", "Siphon Brewer", "Cinnamon Sticks", "Loyalty Card",
                "Portafilter", "Cold Drip Tower", "Window Seat", "Coffee Tamper", "Cookie Jar", "Two to Take Away",
                "Cafe Terrace", "Espresso Machine", "Berry Waffle", "Turkish Coffee", "Coffee Grinder"
            };
            Assert.That(pack.Levels.Select(e => e.Name).Where(added.Contains), Is.EqualTo(added));
            Assert.That(pack.Levels.Select(e => e.Name).Where(n => !added.Contains(n)), Is.EquivalentTo(new[]
            {
                "Paper Cup", "Barista", "Table Flower", "Cafe Menu", "Sugar Cube", "Coffee Stirrer", "Tip Jar",
                "Pour Over", "Moka Pot", "Cup Lid", "Napkin Holder", "Cup Sleeve", "Coffee Beans", "Milk Frother",
                "Serving Tray", "Order Pager", "Cake Dome", "Bar Stool", "Named Cup", "Coffee Bag",
                "Coffee Ring Stain", "Chocolate Syrup", "Saucer", "Table Number"
            }));
            // None of them is a level of another theme (Kitchen has the coffee maker of a home,
            // here is what a cafe has): every level name is its own.
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "cafe").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("cafe", e.Name)));
                // 48 x 48, every cell filled: a thing
                // of the cafe, on the theme's pale latte.
                AssertFull48x48(level);
                if (added.Contains(e.Name))
                {
                    // The added ones have backgrounds of their own.
                    Assert.That(level.Picture.Palette.Length, Is.InRange(5, 14), e.LevelId);
                    continue;
                }
                Assert.That(level.Picture.Palette, Does.Contain("#f5e2cb"), e.LevelId + ": the pale latte");
                Assert.That(level.Picture.Palette.Length, Is.InRange(4, 9));
            }
        }

        [Test]
        public void DeliveryIsFiftyThingsAParcelMeetsByDifficulty()
        {
            LevelPack pack = StarterPack.ReadDelivery();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.DeliveryIds));
            ThemeDefinition delivery = Themes().Find("delivery");
            Assert.That(delivery.Name, Is.EqualTo("Delivery"));
            Assert.That(delivery.LevelIds, Is.EqualTo(StarterPack.DeliveryIds), "the theme is the fifty, the easiest first");
            Assert.That(delivery.Visual.Environment, Is.EqualTo("dispatch-depot"));
            Assert.That(ThemeBefore("delivery"), Is.EqualTo("cafe"), "on the shelf, after Cafe");
            // The twenty-six that brought the theme to fifty (Tools/level-art/draw_delivery_to_50.py), and the first twenty-four around them.
            string[] added =
            {
                "Piano Delivery", "Delivery Robot", "Van Full of Parcels", "Courier on a Scooter",
                "Parcels by Cargo Bike", "Containers at Sea", "Courier on the Door Camera", "Gift-Wrapping Desk",
                "Scanning the Parcel", "Pizza at the Door", "Left with the Neighbour", "Delivery in the Rain",
                "Parcel by Drone", "Five Stars for the Courier", "Weighing the Parcel", "Parcel Lockers",
                "Cold Delivery Box", "Parcels by Plane", "Parcel Tied with String", "Groceries at the Door",
                "Flower Delivery", "Cat in the Empty Box", "Dog Behind the Gate", "Looking for Number Seven",
                "Forklift and Pallet", "Sorting Belt"
            };
            Assert.That(pack.Levels.Select(e => e.Name).Where(added.Contains), Is.EqualTo(added));
            Assert.That(pack.Levels.Select(e => e.Name).Where(n => !added.Contains(n)), Is.EquivalentTo(new[]
            {
                "Wrong Address", "Hand Truck", "Courier", "Box Stack", "Delivery Bag", "Packing Tape", "Bubble Wrap",
                "Parcel Box", "Doorstep Parcel", "Mail Sack", "Parcel Tracking", "Signature Pad", "Damaged Box",
                "Cash on Delivery", "Return Label", "Unboxing", "Packing Peanuts", "Missed Delivery Note",
                "Letter Slot", "Padded Envelope", "Courier Helmet", "Packing Station", "Warehouse Shelves",
                "Poly Mailer"
            }));
            // None of them is a level of another theme (the parcels, not the vans that carry them): every
            // level name is its own.
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "delivery").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("delivery", e.Name)));
                // 48 x 48, every cell filled: a thing
                // a parcel meets, on the theme's pale ice blue.
                AssertFull48x48(level);
                if (added.Contains(e.Name))
                {
                    // The added ones have backgrounds of their own.
                    Assert.That(level.Picture.Palette.Length, Is.InRange(5, 14), e.LevelId);
                    continue;
                }
                Assert.That(level.Picture.Palette, Does.Contain("#d6e4f0"), e.LevelId + ": the pale ice blue");
                Assert.That(level.Picture.Palette.Length, Is.InRange(4, 9));
            }
        }

        [Test]
        public void TheCommuteIsFiftyThingsOfPublicTransportByDifficulty()
        {
            LevelPack pack = StarterPack.ReadCommute();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.CommuteIds));
            ThemeDefinition commute = Themes().Find("commute");
            Assert.That(commute.Name, Is.EqualTo("Commute"));
            Assert.That(commute.LevelIds, Is.EqualTo(StarterPack.CommuteIds), "the theme is the fifty, the easiest first");
            Assert.That(commute.Visual.Cover, Is.EqualTo("metro-map"));
            Assert.That(commute.Visual.Environment, Is.EqualTo("metro-station"));
            Assert.That(ThemeBefore("commute"), Is.EqualTo("delivery"));
            // The twenty-six that brought the theme to fifty (Tools/level-art/draw_commute_to_50.py), and the first twenty-four around them.
            string[] added =
            {
                "Minibus Dashboard", "Gulls behind the Ferry", "Bridge in the Morning", "Chasing the Bus",
                "Mind the Gap", "Level Crossing", "Folding Bike", "Scooter to Work", "Metro Pulling In",
                "Last Metro Home", "Stuck in Rush Hour", "Taxi Rank", "Cable Car over the Bay", "Wet Umbrellas",
                "Sharing a Car", "Lights in the Tunnel", "Seat by the Window", "Waiting at the Bus Stop",
                "Coffee on the Way", "Funicular up the Hill", "Music on the Ride", "Busker in the Underpass",
                "Tram down the Street", "Next Buses", "Reading on the Train", "Bus Driver"
            };
            Assert.That(pack.Levels.Select(e => e.Name).Where(added.Contains), Is.EqualTo(added));
            Assert.That(pack.Levels.Select(e => e.Name).Where(n => !added.Contains(n)), Is.EqualTo(new[] { "Passing the Fare", "Stop Request Button", "Bus Host Service", "Sleeping Passenger", "Emergency Hammer", "Transit Card",
                "Hand Strap", "Transit Token", "Tactile Paving", "Metro Map", "Bus Luggage Hold", "Timetable",
                "Pier", "Turnstile", "Escalator", "Standing Passengers", "Priority Seat", "Train Platform",
                "Bike Share Dock", "Route Number Sign", "Emergency Brake Handle", "Door Open Button", "Platform Screen Door", "Card Top-Up Machine" }));
            // None of them is a level of another theme (the emojis' metro and bus stop, the land vehicles' subway train are).
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "commute").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others, StringComparer.OrdinalIgnoreCase), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("commute", e.Name)));
                // Every picture was drawn 48 x 48, every cell filled.
                Assert.That((level.Picture.Width, level.Picture.Height), Is.EqualTo((48, 48)), e.LevelId);
                Assert.That(level.Picture.Cells, Has.None.LessThan(0), e.LevelId);
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 15), e.LevelId);
            }
        }

        [Test]
        public void TheUiIconsAreFiftySignsOfAScreenByDifficulty()
        {
            LevelPack pack = StarterPack.ReadUiIcons();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.UiIconIds));
            ThemeDefinition icons = Themes().Find("ui-icons");
            Assert.That(icons.Name, Is.EqualTo("UI Icons"));
            Assert.That(icons.LevelIds, Is.EqualTo(StarterPack.UiIconIds), "the theme is the fifty, the easiest first");
            Assert.That(icons.Visual.Cover, Is.EqualTo("cursor"));
            Assert.That(icons.Visual.Environment, Is.EqualTo("home-screen"));
            Assert.That(ThemeBefore("ui-icons"), Is.EqualTo("commute"));
            // The twenty-six that brought the theme to fifty (Tools/level-art/draw_ui_icons_to_50.py), and the first twenty-four around them.
            string[] added =
            {
                "Settings", "Copy the Link", "Search", "Airplane Mode", "Volume Up", "Wi-Fi Signal", "Zoom In",
                "Color Picker", "Print the Page", "Equalizer", "Brightness", "Fingerprint Unlock", "Mute", "Crop",
                "Location", "Show Password", "Voice Input", "Delete", "Bookmark This Page", "Torch On", "Drag and Drop",
                "Save", "Do Not Disturb", "Home Screen", "Filter the List", "Layers"
            };
            Assert.That(pack.Levels.Select(e => e.Name).Where(added.Contains), Is.EqualTo(added));
            Assert.That(pack.Levels.Select(e => e.Name).Where(n => !added.Contains(n)), Is.EqualTo(new[] { "Fullscreen", "Upload", "Hotspot", "Dark Mode", "Undo", "Screen Rotation",
                "Download", "Copy", "Share", "Loading Spinner", "Redo", "Cursor",
                "Paste", "QR Code", "Hamburger Menu", "NFC", "Charging", "Toggle Switch",
                "Bluetooth", "Cloud Sync", "Screenshot", "Screen Record", "Face Recognition", "Power Button" }));
            // None of them is a level of another theme (the computers' power button with two alignment tabs and block-cursor terminal are).
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "ui-icons").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others, StringComparer.OrdinalIgnoreCase), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("ui-icons", e.Name)));
                // Every picture was drawn 48 x 48, every cell filled.
                Assert.That((level.Picture.Width, level.Picture.Height), Is.EqualTo((48, 48)), e.LevelId);
                Assert.That(level.Picture.Cells, Has.None.LessThan(0), e.LevelId);
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 14), e.LevelId);
            }
        }

        [Test]
        public void TheLabelsAreFiftyLabelsOfBoxesFoodAndBottlesByDifficulty()
        {
            LevelPack pack = StarterPack.ReadLabels();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.LabelIds));
            ThemeDefinition labels = Themes().Find("labels");
            Assert.That(labels.Name, Is.EqualTo("Labels"));
            Assert.That(labels.LevelIds, Is.EqualTo(StarterPack.LabelIds), "the theme is the fifty, the easiest first");
            Assert.That(labels.Visual.Cover, Is.EqualTo("fragile"));
            Assert.That(labels.Visual.Environment, Is.EqualTo("packing-room"));
            Assert.That(ThemeBefore("labels"), Is.EqualTo("ui-icons"));
            // The twenty-six that brought the theme to fifty (Tools/level-art/draw_labels_to_50.py), and the first twenty-four around them.
            string[] added =
            {
                "Keep Out of Reach of Children", "Pure Cotton", "Plastic Code One", "Serve Chilled", "Toxic",
                "Waterproof", "Price Tag", "Half-Price Sticker", "Sugar Free", "Three Chillies Hot", "Barcode Sticker",
                "Put It in the Bin", "Do Not Stack", "Shake Well", "Cruelty Free", "Keep Between Two and Eight",
                "Centre of Gravity", "Do Not Open with a Knife", "Microwave Safe", "Size Medium", "Contains Nuts",
                "Nutrition Facts", "Two-Person Lift", "Handmade Tag", "Oven Safe", "Not for Under Threes"
            };
            Assert.That(pack.Levels.Select(e => e.Name).Where(added.Contains), Is.EqualTo(added));
            Assert.That(pack.Levels.Select(e => e.Name).Where(n => !added.Contains(n)), Is.EqualTo(new[] { "Expiry Date", "Dishwasher Safe", "Organic Badge", "Keep Out of the Sun", "Green Dot", "Gluten Free",
                "Health Hazard", "This Side Up", "Explosive", "Flammable", "Food Safe", "Stacking Limit",
                "Energy Label", "Vegan Badge", "Freezer Safe", "Fragile", "Battery Disposal", "Lactose Free",
                "Gas Under Pressure", "Corrosive", "Environmental Hazard", "Keep Dry", "Period After Opening", "Electronic Waste" }));
            // None of them is a level of another theme (the emojis' label and recycling symbol, the museum's and the library's labels are).
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "labels").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others, StringComparer.OrdinalIgnoreCase), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("labels", e.Name)));
                // Every picture was drawn 48 x 48, every cell filled.
                Assert.That((level.Picture.Width, level.Picture.Height), Is.EqualTo((48, 48)), e.LevelId);
                Assert.That(level.Picture.Cells, Has.None.LessThan(0), e.LevelId);
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 14), e.LevelId);
            }
        }

        [Test]
        public void TheMorningIsFiftyMomentsByDifficulty()
        {
            LevelPack pack = StarterPack.ReadMorning();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.MorningIds));
            ThemeDefinition morning = Themes().Find("morning");
            Assert.That(morning.Name, Is.EqualTo("Morning"));
            Assert.That(morning.LevelIds, Is.EqualTo(StarterPack.MorningIds), "the theme is the fifty, the easiest first");
            Assert.That(morning.Visual.Cover, Is.EqualTo("snooze-button"));
            Assert.That(morning.Visual.Environment, Is.EqualTo("morning-bedroom"));
            Assert.That(ThemeBefore("morning"), Is.EqualTo("labels"));
            // The twenty-six that brought the theme to fifty (Tools/level-art/draw_morning_to_50.py), and the first twenty-four around them.
            string[] added =
            {
                "Sunrise over the Roofs", "Knotting the Tie", "Soft-Boiled Egg", "Tying the Laces", "Squeezing Oranges",
                "Watering the Pots", "Rooster at Dawn", "Brushing Teeth", "Morning Shower", "Taking Vitamins",
                "First Coffee", "Bowl of Cereal", "Dew on the Web", "Icy Windscreen", "Making the Bed",
                "Locking the Door", "Blow-Drying", "Morning Run", "Toast Pops Up", "Morning Headlines",
                "Packing the Lunchbox", "Ironing the Shirt", "Running for the Bus", "Sun Salutation", "List for Today",
                "Morning Dog Walk"
            };
            Assert.That(pack.Levels.Select(e => e.Name).Where(added.Contains), Is.EqualTo(added));
            Assert.That(pack.Levels.Select(e => e.Name).Where(n => !added.Contains(n)), Is.EqualTo(new[] { "Buttoning a Shirt", "Push-Ups", "Shoehorn", "Bed Hair", "Feeding the Birds", "Combing Hair",
                "Bread on the Door", "Getting Dressed", "Finding the Slippers", "School Drop-Off", "Feeding the Cat", "Contact Lenses",
                "Airing the Room", "Opening the Curtains", "Snooze Button", "Face Washing", "Searching for the Card", "Unplugging the Phone",
                "Waiting for the Shuttle", "Fogged Mirror", "Morning Stretch", "Making Breakfast", "Checking the Weather", "Waking Up" }));
            // None of them is a level of another theme (the hotel's slippers and curtains, the clocks' alarm clock and the emojis' mirror are).
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "morning").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others, StringComparer.OrdinalIgnoreCase), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("morning", e.Name)));
                // Every picture was drawn 48 x 48, every cell filled.
                Assert.That((level.Picture.Width, level.Picture.Height), Is.EqualTo((48, 48)), e.LevelId);
                Assert.That(level.Picture.Cells, Has.None.LessThan(0), e.LevelId);
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 15), e.LevelId);
            }
        }

        [Test]
        public void TheLittleTroublesAreFiftyByDifficulty()
        {
            LevelPack pack = StarterPack.ReadLittleTroubles();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.LittleTroubleIds));
            ThemeDefinition troubles = Themes().Find("little-troubles");
            Assert.That(troubles.Name, Is.EqualTo("Little Troubles"));
            Assert.That(troubles.LevelIds, Is.EqualTo(StarterPack.LittleTroubleIds), "the theme is the fifty, the easiest first");
            Assert.That(troubles.Visual.Cover, Is.EqualTo("spilled-coffee"));
            Assert.That(troubles.Visual.Environment, Is.EqualTo("mishap-corner"));
            Assert.That(ThemeBefore("little-troubles"), Is.EqualTo("morning"));
            // The twenty-six that brought the theme to fifty (Tools/level-art/draw_little_troubles_to_50.py), and the first twenty-four around them.
            string[] added =
            {
                "Broken Heel", "Snack Stuck in the Machine", "Wet Paint", "Fogged Glasses", "Gum on the Shoe",
                "Sauce on the Shirt", "Dropped Ice Cream", "Lost Button", "Missing Sock", "Melted Chocolate",
                "Mosquito at Night", "Balloon That Got Away", "Cracked Phone", "Overflowing Sink", "Empty Toilet Roll",
                "Lid That Will Not Open", "Cat on the Keyboard", "Surprise from a Pigeon", "Shrunken Sweater",
                "Splinter", "Snapped Pencil", "Sunburn", "Parking Ticket", "Keys Down the Drain", "Inside-Out Umbrella",
                "Tangled Earphones"
            };
            Assert.That(pack.Levels.Select(e => e.Name).Where(added.Contains), Is.EqualTo(added));
            Assert.That(pack.Levels.Select(e => e.Name).Where(n => !added.Contains(n)), Is.EqualTo(new[] { "Puddle Splash", "Upside-Down USB", "Stuck Zipper", "Water Cut Off", "Stubbed Toe", "Dripping Faucet",
                "Broken Glass", "Burnt Tongue", "No Internet", "Flat Tire", "Forgotten Password", "Frozen Screen",
                "Spilled Coffee", "Caught in the Rain", "Shoe Blister", "Burnt Toast", "Missed Dolmus", "Torn Bag",
                "Broken Elevator", "Power Outage", "Paper Jam", "Long Queue", "Locked Out", "Paper Cut" }));
            // None of them is a level of another theme (the emojis' elevator and tired face are).
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "little-troubles").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others, StringComparer.OrdinalIgnoreCase), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("little-troubles", e.Name)));
                // Every picture was drawn 48 x 48, every cell filled.
                Assert.That((level.Picture.Width, level.Picture.Height), Is.EqualTo((48, 48)), e.LevelId);
                Assert.That(level.Picture.Cells, Has.None.LessThan(0), e.LevelId);
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 14), e.LevelId);
            }
        }

        [Test]
        public void TheCelebrationsAreFiftyByDifficulty()
        {
            LevelPack pack = StarterPack.ReadCelebrations();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.CelebrationIds));
            ThemeDefinition feasts = Themes().Find("celebrations");
            Assert.That(feasts.Name, Is.EqualTo("Celebrations"));
            Assert.That(feasts.LevelIds, Is.EqualTo(StarterPack.CelebrationIds), "the theme is the fifty, the easiest first");
            Assert.That(feasts.Visual.Cover, Is.EqualTo("wedding-gold"));
            Assert.That(feasts.Visual.Environment, Is.EqualTo("festive-courtyard"));
            Assert.That(ThemeBefore("celebrations"), Is.EqualTo("little-troubles"));
            // The twenty-six that brought the theme to fifty (Tools/level-art/draw_celebrations_to_50.py), and the first twenty-four around them.
            string[] added =
            {
                "Bowl of Eid Sweets", "Day of Colours", "Ramadan Drummer", "Opening a New Door",
                "Three-Tier Wedding Cake", "Caps in the Air", "Painted Eggs", "Holiday Pocket Money", "Lantern Walk",
                "Paper Dragon Parade", "First Dance", "Diploma and Ribbon", "Baby Shower", "Round the Maypole",
                "Harvest Supper", "Golden Anniversary", "Lion Dance", "Confetti Popper", "Paper Lanterns Afloat",
                "Row of Oil Lamps", "Throwing the Bouquet", "Rings on a Cushion", "Star Pinata", "Children's Day Ring",
                "Tins on a String", "Retirement Party"
            };
            Assert.That(pack.Levels.Select(e => e.Name).Where(added.Contains), Is.EqualTo(added));
            Assert.That(pack.Levels.Select(e => e.Name).Where(n => !added.Contains(n)), Is.EqualTo(new[] { "Eid al-Adha", "Hidirellez Wish Tree", "Youth Day Torch", "Wedding Dress", "Henna Night", "Holiday Shoes",
                "Number Candles", "Iftar Table", "Kandil Simit", "Housewarming Bread and Salt", "Nowruz Bonfire", "Davul and Zurna",
                "Wedding Gold", "First Tooth Wheat", "Kissing an Elder's Hand", "Bridal Car", "Ramadan Pide", "Wedding Favor",
                "Cutting the Promise Ribbon", "Salty Coffee", "Lohusa Sherbet", "Ashure", "Halay Handkerchief", "Engagement Tray" }));
            // None of them is a level of another theme (the food's simit and the birthday's number ten are other pictures).
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "celebrations").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others, StringComparer.OrdinalIgnoreCase), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("celebrations", e.Name)));
                // Every picture was drawn 48 x 48, every cell filled.
                Assert.That((level.Picture.Width, level.Picture.Height), Is.EqualTo((48, 48)), e.LevelId);
                Assert.That(level.Picture.Cells, Has.None.LessThan(0), e.LevelId);
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 14), e.LevelId);
            }
        }

        [Test]
        public void TheBarbershopIsFiftyByDifficulty()
        {
            LevelPack pack = StarterPack.ReadBarbershop();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.BarbershopIds));
            ThemeDefinition barber = Themes().Find("barbershop");
            Assert.That(barber.Name, Is.EqualTo("Barbershop"));
            Assert.That(barber.LevelIds, Is.EqualTo(StarterPack.BarbershopIds), "the theme is the fifty, the easiest first");
            Assert.That(barber.Visual.Cover, Is.EqualTo("barber-chair"));
            Assert.That(barber.Visual.Environment, Is.EqualTo("barber-corner"));
            Assert.That(ThemeBefore("barbershop"), Is.EqualTo("celebrations"));
            // The twenty-six that brought the theme to fifty (Tools/level-art/draw_barbershop_to_50.py), and the first twenty-four around them.
            string[] added =
            {
                "Mohawk", "Lemon Cologne", "Hair Straightener", "Afro Pick", "Curling Iron", "Shaving Brush Stand",
                "Sweeping Up the Hair", "Tea While You Wait", "Ponytail", "Handlebar Mustache", "Barber's Tool Belt",
                "Appointment Book", "Water Spray Bottle", "Waiting Chairs", "Sectioning Clips", "Hair Rollers",
                "Barbershop Window", "Hair Wax Tin", "Thinning Scissors", "Dreadlocks", "Round Brush", "Fade Cut",
                "Look at the Back", "Jar of Combs", "Alum Block", "First Haircut"
            };
            Assert.That(pack.Levels.Select(e => e.Name).Where(added.Contains), Is.EqualTo(added));
            Assert.That(pack.Levels.Select(e => e.Name).Where(n => !added.Contains(n)), Is.EqualTo(new[] { "Shaving Foam", "Neck Strip", "Neck Duster", "Lock of Cut Hair", "Barber Cape", "Threading",
                "Hot Towel", "Braid", "Beard Trim", "Kids Barber Seat", "Barber Chair", "Ear Hair Flame",
                "Highlight Foils", "Waxing", "Razor Strop", "Shaving Bowl", "Hair Clipper", "Hood Dryer",
                "Shampoo Chair", "Beard Oil", "Hair Bun", "Clipper Guards", "Hair Dye Bowl", "Hairstyle Poster" }));
            // None of them is a level of another theme (the emojis' barber pole and razor are other pictures).
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "barbershop").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others, StringComparer.OrdinalIgnoreCase), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("barbershop", e.Name)));
                // Every picture was drawn 48 x 48, every cell filled.
                Assert.That((level.Picture.Width, level.Picture.Height), Is.EqualTo((48, 48)), e.LevelId);
                Assert.That(level.Picture.Cells, Has.None.LessThan(0), e.LevelId);
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 14), e.LevelId);
            }
        }

        [Test]
        public void TheGroceryIsFiftyByDifficulty()
        {
            LevelPack pack = StarterPack.ReadGrocery();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.GroceryIds));
            ThemeDefinition grocery = Themes().Find("grocery");
            Assert.That(grocery.Name, Is.EqualTo("Grocery"));
            Assert.That(grocery.LevelIds, Is.EqualTo(StarterPack.GroceryIds), "the theme is the fifty, the easiest first");
            Assert.That(grocery.Visual.Cover, Is.EqualTo("sunflower-oil"));
            Assert.That(grocery.Visual.Environment, Is.EqualTo("grocery-aisle"));
            Assert.That(ThemeBefore("grocery"), Is.EqualTo("barbershop"));
            // The twenty-six that brought the theme to fifty (Tools/level-art/draw_grocery_to_50.py), and the first twenty-four around them.
            string[] added =
            {
                "Dish Soap", "Till Receipt", "Tin of Cat Food", "Shopping Basket", "Carton of Milk", "Grape Vinegar",
                "Tub of Yogurt", "Packet of Biscuits", "Jar of Gherkins", "Pack of Toilet Rolls",
                "White Cheese in Brine", "Jar of Honey", "Bag of Rice", "Frozen Peas", "Hazelnut Spread",
                "Washing Powder", "Kitchen Sponges", "Tin of Tuna", "Box of Cereal", "Ice Cream Tub", "Mayonnaise",
                "Box of Ten Eggs", "Tin of Tomato Paste", "Jar of Olives", "Light Bulb in a Box", "Packet of Spaghetti"
            };
            Assert.That(pack.Levels.Select(e => e.Name).Where(added.Contains), Is.EqualTo(added));
            Assert.That(pack.Levels.Select(e => e.Name).Where(n => !added.Contains(n)), Is.EqualTo(new[] { "Ketchup", "Mustard", "Water Jug", "Bag of Sugar", "Bag of Flour", "Yeast Packet",
                "Chewing Gum", "Zip Bag", "Semolina", "Box of Matches", "Cling Film", "Red and Green Lentils",
                "Olive Oil", "Tahini Halva", "Tea Packet", "Coffee Jar", "Chickpeas", "Aluminium Foil",
                "Bag of Chips", "Bulgur", "Sunflower Oil", "Paper Towel", "Chili Flakes", "Baking Powder" }));
            // None of them is a level of another theme.
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "grocery").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others, StringComparer.OrdinalIgnoreCase), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("grocery", e.Name)));
                // Every picture was drawn 48 x 48, every cell filled.
                Assert.That((level.Picture.Width, level.Picture.Height), Is.EqualTo((48, 48)), e.LevelId);
                Assert.That(level.Picture.Cells, Has.None.LessThan(0), e.LevelId);
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 14), e.LevelId);
            }
        }

        [Test]
        public void TheHobbiesAreFiftyByDifficulty()
        {
            LevelPack pack = StarterPack.ReadHobbies();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.HobbyIds));
            ThemeDefinition hobbies = Themes().Find("hobbies");
            Assert.That(hobbies.Name, Is.EqualTo("Hobbies"));
            Assert.That(hobbies.LevelIds, Is.EqualTo(StarterPack.HobbyIds), "the theme is the fifty, the easiest first");
            Assert.That(hobbies.Visual.Cover, Is.EqualTo("embroidery-hoop"));
            Assert.That(hobbies.Visual.Environment, Is.EqualTo("craft-room"));
            Assert.That(ThemeBefore("hobbies"), Is.EqualTo("grocery"), "on the shelf, after the Grocery");
            // The twenty-six that brought the theme to fifty (Tools/level-art/draw_hobbies_to_50.py), and the first twenty-four around them.
            string[] added =
            {
                "Patchwork Quilt", "Record Collecting", "Whittling", "Juggling", "Keeping Bees", "Trimming a Bonsai",
                "Candle Making", "Drone Flying", "Metal Detecting", "Building a Bottle Ship", "Card Tricks",
                "Pressed Flowers", "Fly Tying", "String Art", "Soap Making", "Throwing Clay", "Table Loom",
                "Watercolor Painting", "Yo-Yo Tricks", "Fossil Hunting", "Tie-Dye", "Kite Making",
                "Furnishing a Dollhouse", "Brush Lettering", "Model Railway", "Mosaic Making"
            };
            Assert.That(pack.Levels.Select(e => e.Name).Where(added.Contains), Is.EqualTo(added));
            Assert.That(pack.Levels.Select(e => e.Name).Where(n => !added.Contains(n)), Is.EqualTo(new[] { "Origami", "Knitting Needles", "Macrame", "Birdhouse Building", "Miniature Painting", "Pyrography",
                "Sand Art", "RC Car", "Leatherwork", "Model Airplane", "Needle Felting", "Terrarium",
                "Cross-Stitch", "Crochet Hook", "Embroidery Hoop", "Beading", "Paper Quilling", "Linocut",
                "Coin Album", "Ebru Marbling", "Darkroom", "Scrapbooking", "Painted Rocks", "Stamp Album" }));
            // None of them is a level of another theme.
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "hobbies").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others, StringComparer.OrdinalIgnoreCase), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("hobbies", e.Name)));
                // Every picture was drawn 48 x 48, every cell filled.
                Assert.That((level.Picture.Width, level.Picture.Height), Is.EqualTo((48, 48)), e.LevelId);
                Assert.That(level.Picture.Cells, Has.None.LessThan(0), e.LevelId);
                Assert.That(level.Picture.Palette.Length, Is.InRange(5, 14), e.LevelId);
            }
        }

        [Test]
        public void TheGymIsFiftyThingsToTrainWithByDifficulty()
        {
            LevelPack pack = StarterPack.ReadGym();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.GymIds));
            ThemeDefinition gym = Themes().Find("gym");
            Assert.That(gym.Name, Is.EqualTo("Gym"));
            Assert.That(gym.LevelIds, Is.EqualTo(StarterPack.GymIds), "the theme is the fifty, the easiest first");
            Assert.That(gym.Visual.Environment, Is.EqualTo("gym-hall"));
            Assert.That(ThemeBefore("gym"), Is.EqualTo("hobbies"), "on the shelf, after Hobbies");
            // The twenty-six that brought the theme to fifty (Tools/level-art/draw_gym_to_50.py), and the first twenty-four around them.
            string[] added =
            {
                "Hand Gripper", "Measuring the Waist", "Ankle Weights", "Towel and Bottle", "Rowing Machine",
                "Sled Push", "Speed Bag", "Tire Flip", "Balance Board", "Gym Lockers", "Sauna", "Training Gloves",
                "Heavy Bag", "Dumbbell Rack", "Stair Climber", "Deadlift", "Pulse Watch", "Jump onto the Box",
                "Weight Stack Pin", "Flexing at the Mirror", "Lat Pulldown", "Workout Plan", "Sandbag Carry", "Plank",
                "Weigh-In", "Interval Timer"
            };
            Assert.That(pack.Levels.Select(e => e.Name).Where(added.Contains), Is.EqualTo(added));
            Assert.That(pack.Levels.Select(e => e.Name).Where(n => !added.Contains(n)), Is.EquivalentTo(new[]
            {
                "Treadmill", "Exercise Bike", "Elliptical Trainer", "Battle Ropes", "Aerobic Step", "Weight Bench",
                "Exercise Ball", "Yoga Mat", "Leg Press", "Kettlebell", "Jump Rope", "Resistance Band",
                "Weight Plate", "Squat Rack", "Foam Roller", "Medicine Ball", "Pull Up Bar", "Suspension Trainer",
                "Protein Bar", "Gym Bag", "Protein Shaker", "Ab Roller", "Chalk Bag", "Lifting Belt"
            }));
            // None of them is a level of another theme (Sports has the games and their fields, here
            // is the room to train in): every level name is its own.
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "gym").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("gym", e.Name)));
                // 48 x 48, every cell filled: a thing
                // to train with, on the theme's pale mint.
                AssertFull48x48(level);
                if (added.Contains(e.Name))
                {
                    // The added ones have backgrounds of their own.
                    Assert.That(level.Picture.Palette.Length, Is.InRange(5, 14), e.LevelId);
                    continue;
                }
                Assert.That(level.Picture.Palette, Does.Contain("#cdeee0"), e.LevelId + ": the pale mint");
                Assert.That(level.Picture.Palette.Length, Is.InRange(4, 9));
            }
        }

        [Test]
        public void TheSymbolsAreSeventyTwoKeysOfAKeyboardByDifficulty()
        {
            LevelPack pack = StarterPack.ReadSymbols();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.SymbolIds));
            ThemeDefinition symbols = Themes().Find("symbols");
            Assert.That(symbols.Name, Is.EqualTo("Symbols"));
            Assert.That(symbols.LevelIds, Is.EqualTo(StarterPack.SymbolIds), "the theme is the seventy-two, the easiest first");
            Assert.That(symbols.Visual.Environment, Is.EqualTo("big-keyboard"));
            Assert.That(ThemeBefore("symbols"), Is.EqualTo("gym"), "on the shelf, after Gym");
            Assert.That(Themes().Themes.Last().ThemeId, Is.EqualTo("symbols"));
            Assert.That(pack.Levels.Select(e => e.Name), Is.EquivalentTo(new[]
            {
                "Inverted Question Mark", "Underscore", "Enter Key", "Vertical Bar", "Comma", "Guillemets",
                "Section Sign", "Pound Sign", "Lira Sign", "Hash Sign", "Space Bar", "Shift Key", "Backtick",
                "Rupee Sign", "Round Brackets", "Left Arrow Key", "Ellipsis", "Acute Accent", "Semicolon",
                "Question Mark", "Plus Sign", "Dollar Sign", "Diaeresis", "Equals Sign", "Degree Sign", "Control Key",
                "Apostrophe", "Menu Key", "Colon", "Ampersand", "Exclamation Mark", "Angle Brackets",
                "Inverted Exclamation Mark", "Down Arrow Key", "E Acute", "Tilde", "Period", "Euro Sign",
                "Up Arrow Key", "Fn Key", "Hyphen", "Quotation Marks", "Backslash", "At Sign", "Asterisk", "Tab Key",
                "Right Arrow Key", "End Key", "Yen Sign", "Page Down Key", "Caret", "Percent Sign", "Pilcrow",
                "Function Keys", "One Half Sign", "Scroll Lock Key", "Page Up Key", "Caps Lock Key", "Backspace Key",
                "Num Lock Key", "Media Keys", "Home Key", "Slash", "Alt Gr Key", "Insert Key", "Escape Key",
                "Square Brackets", "Delete Key", "Alt Key", "Pause Key", "Print Screen Key", "Curly Braces"
            }));
            // None of them is a level of another theme (Math has its signs, Emojis its keycaps):
            // every level name is its own.
            LevelRepository repo = Repo();
            var others = Themes().Themes.Where(t => t.ThemeId != "symbols").SelectMany(t => t.LevelIds).Select(id => repo.Get(id).Name);
            Assert.That(pack.Levels.Select(e => e.Name).Intersect(others), Is.Empty);
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("symbols", e.Name)));
                // 48 x 48, every cell filled: a key or a few, on the theme's pale blue.
                Assert.That((level.Picture.Width, level.Picture.Height, level.Picture.CubeCount), Is.EqualTo((48, 48, 48 * 48)), e.LevelId);
                Assert.That(level.Picture.Palette, Does.Contain("#d9e2f5"), e.LevelId + ": the pale blue");
                Assert.That(level.Picture.Palette.Length, Is.InRange(4, 9));
            }
        }

        [Test]
        public void TheEmojisAreTheSmileysAndEmotionEmojisThePeopleAndBodyEmojisTheAnimalsAndNatureTheFoodAndDrinkTheTravelAndPlacesTheActivitiesTheObjectsAndTheSymbolsByDifficulty()
        {
            LevelPack pack = StarterPack.ReadEmojis();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EquivalentTo(StarterPack.EmojiIds.Concat(StarterPack.EmojiToneIds)), "every Smileys & Emotion emoji, every People & Body emoji but the middle finger, every Animals & Nature emoji, every Food & Drink emoji, every Travel & Places emoji, every Activities emoji, every Object and every Symbol, once, and the skin tones");
            Assert.That(pack.Find("emoji-middle-finger"), Is.Null, "the one hand gesture left out");
            ThemeDefinition emojis = Themes().Find("emojis");
            Assert.That(emojis.Name, Is.EqualTo("Emojis"));
            Assert.That(emojis.LevelIds, Is.EqualTo(pack.Levels.Select(e => e.LevelId)), "the theme plays the pack's order");
            Assert.That(Themes().Themes.Select(t => t.ThemeId).SkipWhile(t => t != "spacecraft").Skip(1).First(), Is.EqualTo("emojis"), "on the shelf, after Spacecraft");
            Assert.That((pack.Find("emoji-grinning-face").Name, pack.Find("emoji-face-with-tears-of-joy").Name, pack.Find("emoji-zzz").Name),
                Is.EqualTo(("Grinning Face", "Face with Tears of Joy", "ZZZ")));
            // Halloween has a Ghost and Space an Alien.
            Assert.That((pack.Find("emoji-ghost").Name, pack.Find("emoji-alien").Name), Is.EqualTo(("Ghost Emoji", "Alien Emoji")));
            Assert.That((pack.Find("emoji-thumbs-up").Name, pack.Find("emoji-ok-hand").Name, pack.Find("emoji-love-you-gesture").Name),
                Is.EqualTo(("Thumbs Up", "OK Hand", "Love-You Gesture")));
            Assert.That((pack.Find("emoji-keycap-number-sign").Name, pack.Find("emoji-japanese-here-button").Name, pack.Find("emoji-up-right-arrow").Name),
                Is.EqualTo(("Keycap #", "Japanese Here Button", "Up-Right Arrow")));
            Assert.That((pack.Find("emoji-t-rex").Name, pack.Find("emoji-two-hump-camel").Name, pack.Find("emoji-leaf-fluttering-in-wind").Name),
                Is.EqualTo(("T-Rex", "Two-Hump Camel", "Leaf Fluttering in Wind")));
            // Animals, Zoo, Sea Life, Halloween and Nature have a Cat, a Lion, a Whale, a Bat and a Sunflower.
            Assert.That(new[] { "cat", "lion", "whale", "bat", "sunflower" }.Select(id => pack.Find("emoji-" + id).Name),
                Is.EqualTo(new[] { "Cat Emoji", "Lion Emoji", "Whale Emoji", "Bat Emoji", "Sunflower Emoji" }));
            Assert.That((pack.Find("emoji-cat-face").Name, pack.Find("emoji-dog").Name), Is.EqualTo(("Cat Face", "Dog")), "no other theme has these");
            // Fruits has Grapes, Vegetables a Carrot, Food a Pizza, Halloween Candy, and the first levels a Watermelon.
            Assert.That(new[] { "grapes", "carrot", "pizza", "candy", "watermelon" }.Select(id => pack.Find("emoji-" + id).Name),
                Is.EqualTo(new[] { "Grapes Emoji", "Carrot Emoji", "Pizza Emoji", "Candy Emoji", "Watermelon Emoji" }));
            Assert.That((pack.Find("emoji-red-apple").Name, pack.Find("emoji-ear-of-corn").Name, pack.Find("emoji-teacup-without-handle").Name),
                Is.EqualTo(("Red Apple", "Ear of Corn", "Teacup Without Handle")), "no other theme has these");
            // Buildings has a Castle, the first levels a Bus and a Rocket, Nature a Rainbow and Clocks an Alarm Clock.
            Assert.That(new[] { "castle", "bus", "rocket", "rainbow", "alarm-clock" }.Select(id => pack.Find("emoji-" + id).Name),
                Is.EqualTo(new[] { "Castle Emoji", "Bus Emoji", "Rocket Emoji", "Rainbow Emoji", "Alarm Clock Emoji" }));
            Assert.That((pack.Find("emoji-twelve-o-clock").Name, pack.Find("emoji-one-thirty").Name, pack.Find("emoji-snow-capped-mountain").Name, pack.Find("emoji-globe-showing-europe-africa").Name),
                Is.EqualTo(("Twelve O'Clock", "One-Thirty", "Snow-Capped Mountain", "Globe Showing Europe-Africa")), "Unicode's spelling");
            // Sports has a Soccer Ball and Tennis, New Year Fireworks, Sky a Kite and Retro a Joystick.
            Assert.That(new[] { "soccer-ball", "tennis", "fireworks", "kite", "joystick" }.Select(id => pack.Find("emoji-" + id).Name),
                Is.EqualTo(new[] { "Soccer Ball Emoji", "Tennis Emoji", "Fireworks Emoji", "Kite Emoji", "Joystick Emoji" }));
            Assert.That((pack.Find("emoji-jack-o-lantern").Name, pack.Find("emoji-yo-yo").Name, pack.Find("emoji-pinata").Name, pack.Find("emoji-1st-place-medal").Name),
                Is.EqualTo(("Jack-O-Lantern", "Yo-Yo", "Piñata", "1st Place Medal")), "Unicode's spelling");
            // Instruments has a Guitar and a Drum, Energy a Battery, Retro a Floppy Disk and Halloween a Candle.
            Assert.That(new[] { "guitar", "drum", "battery", "floppy-disk", "candle" }.Select(id => pack.Find("emoji-" + id).Name),
                Is.EqualTo(new[] { "Guitar Emoji", "Drum Emoji", "Battery Emoji", "Floppy Disk Emoji", "Candle Emoji" }));
            Assert.That((pack.Find("emoji-t-shirt").Name, pack.Find("emoji-woman-s-hat").Name, pack.Find("emoji-dvd").Name, pack.Find("emoji-x-ray").Name),
                Is.EqualTo(("T-Shirt", "Woman's Hat", "DVD", "X-Ray")), "Unicode's spelling");
            // Professions has a Teacher, a Farmer, a Pilot and a Firefighter, Space an Astronaut.
            Assert.That(new[] { "teacher", "farmer", "pilot", "firefighter", "astronaut" }.Select(id => pack.Find("emoji-" + id).Name),
                Is.EqualTo(new[] { "Teacher Emoji", "Farmer Emoji", "Pilot Emoji", "Firefighter Emoji", "Astronaut Emoji" }));
            Assert.That((pack.Find("emoji-man-teacher").Name, pack.Find("emoji-woman-astronaut").Name, pack.Find("emoji-ninja").Name),
                Is.EqualTo(("Man Teacher", "Woman Astronaut", "Ninja")), "no other theme has these");
            Assert.That((pack.Find("emoji-breast-feeding").Name, pack.Find("emoji-mrs-claus").Name, pack.Find("emoji-person-gesturing-no").Name),
                Is.EqualTo(("Breast-Feeding", "Mrs. Claus", "Person Gesturing No")), "Unicode's spelling");
            Assert.That((pack.Find("emoji-kiss-woman-man").Name, pack.Find("emoji-family-man-woman-girl-boy").Name, pack.Find("emoji-family-adult-child").Name),
                Is.EqualTo(("Kiss: Woman, Man", "Family: Man, Woman, Girl, Boy", "Family: Adult, Child")), "Unicode's names, with the people after a colon");
            // Math has a Plus, Minus, Divide and Infinity, Traffic Signs a No Entry.
            Assert.That(new[] { "plus", "minus", "divide", "infinity", "no-entry" }.Select(id => pack.Find("emoji-" + id).Name),
                Is.EqualTo(new[] { "Plus Emoji", "Minus Emoji", "Divide Emoji", "Infinity Emoji", "No Entry Emoji" }));
            LevelRepository repo = Repo();
            double last = 1.0;
            foreach (LevelPackEntry e in pack.Levels)
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("emojis", e.Name)));
                // LevelsToBeAdded's levels have art of their own (docs/LEVEL_PACK.md): what follows is the earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId)) continue;
                // 48 x 48, every cell filled: the emoji on soft
                // lilac.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette, Does.Contain("#d6cdea"), e.LevelId + ": the lilac background");
                Assert.That(level.Picture.Palette.Length, Is.InRange(2, 10));
                // By difficulty: never easier than the one before.
                Assert.That(level.DifficultyMetadata.WinRate, Is.LessThanOrEqualTo(last), e.LevelId);
                last = level.DifficultyMetadata.WinRate;
            }
        }

        [Test]
        public void TheEmojisWithASkinToneAreLevelsInAllFive()
        {
            LevelPack pack = StarterPack.ReadEmojis();
            LevelRepository repo = Repo();
            string[] tones = { "Light", "Medium-Light", "Medium", "Medium-Dark", "Dark" };
            string[] skins = { "#fbdcc4", "#edbf94", "#cf9a66", "#a86c42", "#7a4a32" };
            Assert.That(StarterPack.EmojiToneBases.Length, Is.EqualTo(329));
            Assert.That(pack.Levels.Count(e => Regex.IsMatch(e.LevelId, "-t[1-5]$")), Is.EqualTo(329 * 5));
            Assert.That((pack.Find("emoji-thumbs-up-t1").Name, pack.Find("emoji-teacher-t5").Name, pack.Find("emoji-kiss-woman-man-t3").Name),
                Is.EqualTo(("Thumbs Up: Light Skin", "Teacher: Dark Skin", "Kiss: Woman, Man, Medium Skin")));
            foreach (string b in StarterPack.EmojiToneBases)
            {
                LevelDefinition yellow = repo.Get("emoji-" + b);
                Assert.That(yellow, Is.Not.Null, b + ": the yellow one is a level too");
                var trays = new HashSet<string> { Tray(yellow) };
                for (int t = 0; t < 5; t++)
                {
                    string id = $"emoji-{b}-t{t + 1}";
                    LevelDefinition level = repo.Get(id);
                    Assert.That(level.Name, Does.EndWith(" " + tones[t] + " Skin"), id);
                    Assert.That((level.Picture.Width, level.Picture.Height), Is.EqualTo((yellow.Picture.Width, yellow.Picture.Height)), id + ": the same drawing");
                    Assert.That(level.Picture.Palette, Does.Contain(skins[t]), id + ": in its tone");
                    Assert.That(skins.Count(c => level.Picture.Palette.Contains(c)), Is.EqualTo(1), id + ": and in no other");
                    Assert.That(trays.Add(Tray(level)), Is.True, id + ": a puzzle of its own, not another tone's in other colours");
                }
            }
        }

        /// <summary>The crates of a level's tray, column by column (colour numbers and counts).</summary>
        static string Tray(LevelDefinition level) =>
            string.Join("|", level.Tray.Columns.Select(c => string.Join(" ", c.Select(x => $"{x.Color}:{x.Count}"))));

        [Test]
        public void TheLettersAToZAreLevelsInAlphabeticalOrder()
        {
            LevelPack pack = StarterPack.ReadLetters();
            Assert.That(pack.ThemeOrder, Is.EqualTo(LevelPack.OrderByPack));
            Assert.That(pack.Levels.Select(e => e.LevelId), Is.EqualTo(StarterPack.LetterIds.Concat(StarterPack.SmallLetterIds)));
            Assert.That(TestLevels.ClassicOf("letters"), Is.EqualTo(StarterPack.LetterIds.Concat(StarterPack.SmallLetterIds)), "the Letters theme is the English alphabet, A first, then the six Turkish letters, then the small ones");
            LevelRepository repo = Repo();
            foreach (LevelPackEntry e in pack.Levels.Take(StarterPack.LetterIds.Length))
            {
                LevelDefinition level = repo.Get(e.LevelId);
                Assert.That(level, Is.Not.Null, e.LevelId);
                Assert.That((level.ThemeId, level.Name), Is.EqualTo(("letters", e.Name)));
                // LevelsToBeAdded's levels have art of their own (docs/LEVEL_PACK.md): what follows is the earlier levels'.
                if (StarterPack.AddedIds.Contains(e.LevelId)) continue;
                int turkish = System.Array.IndexOf(StarterPack.TurkishLetterIds, e.LevelId);
                Assert.That(level.Name, Is.EqualTo("Letter " + (turkish >= 0 ? "ÇĞİÖŞÜ".Substring(turkish, 1) : e.LevelId.Substring(7).ToUpperInvariant())));
                // cube-hunt's design: a dark background and the letter in three color bands (the Turkish ones' marks too).
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette.Length, Is.EqualTo(4));
                Assert.That(level.Picture.Palette[0], Is.EqualTo("#252b50"), "the background");
                Assert.That(level.Edges, Is.EqualTo(OpenEdges.Bottom));
            }
        }

        [Test]
        public void TheSmallLettersGoOnFromTheMechanicPacksAToK()
        {
            LevelRepository repo = Repo();
            string[] theme = Themes().Find("letters").LevelIds.ToArray(), small = StarterPack.SmallLetterIds;
            string[] aToK = "abcdefghijk".Select(c => "small-" + c).ToArray();
            Assert.That(theme.Skip(StarterPack.LetterIds.Length), Is.EqualTo(aToK.Concat(small).Concat(new[] { "small-abc" })), "after k, before the theme's final");
            // Every letter of the English and the Turkish alphabet, big and small.
            string[] names = theme.Select(id => repo.Get(id).Name).ToArray();
            Assert.That(names.Where(n => n.StartsWith("Letter ")).Select(n => n.Substring(7)), Is.EquivalentTo("ABCDEFGHIJKLMNOPQRSTUVWXYZÇĞİÖŞÜ".Select(c => c.ToString())));
            Assert.That(names.Where(n => n.StartsWith("Small ")).Select(n => n.Substring(6)), Is.EquivalentTo("abcdefghijklmnopqrstuvwxyzçğıöşü".Select(c => c.ToString())));
            double[] win = small.Select(id => repo.Get(id).DifficultyMetadata.WinRate).ToArray();
            for (int i = 1; i < win.Length; i++)
            {
                Assert.That(win[i], Is.LessThanOrEqualTo(win[i - 1]), small[i] + ": never easier than the one before");
                if (i >= 2) Assert.That(win[i], Is.LessThan(win[i - 2]), small[i] + ": at most two on one step");
            }
            Assert.That(repo.Get(small[0]).DifficultyMetadata.Label, Is.EqualTo(DifficultyLabel.Easy));
            Assert.That(repo.Get(small[small.Length - 1]).DifficultyMetadata.Label, Is.EqualTo(DifficultyLabel.Expert));
            var thumbs = TestLevels.Content.LevelIds.ToDictionary(id => id, id => PictureAudit.Thumbnail(repo.Get(id).Picture));
            foreach (string id in small)
            {
                LevelDefinition level = repo.Get(id);
                Assert.That(level.ThemeId, Is.EqualTo("letters"));
                Assert.That(level.HasMechanics, Is.False, id + ": the classic rules, with five difficulties");
                // The capitals' board, a letter and its shadow over a scene, every cell filled.
                AssertFull48x48(level);
                Assert.That(level.Picture.Palette.Length, Is.InRange(4, 6), id);
                Assert.That(PictureAudit.NearestColors(level.Picture), Is.GreaterThanOrEqualTo(PictureAudit.MinColorDistance), id);
                foreach (var other in thumbs)
                    if (other.Key != id)
                        Assert.That(PictureAudit.Distance(thumbs[id], other.Value), Is.GreaterThan(PictureAudit.MinPictureDistance), id + " and " + other.Key);
            }
        }

        static IEnumerable<TestCaseData> Ids => TestLevels.Cases(StarterPack.AllIds);

        /// <summary>
        /// The level file is exactly what the Level Editor makes of the picture with the pack's settings: Import PNG
        /// (as Unity's Texture2D gives the pixels, bottom row first, and top row first as the tools read them), the
        /// settings, Generate tray. So the tray is fixed and anyone can make the level again.
        /// </summary>
        [TestCaseSource(nameof(Ids))]
        public void TheLevelIsWhatTheLevelEditorMakesOfItsPicture(string levelId)
        {
            (LevelPackEntry entry, string folder) = StarterPack.Find(levelId);
            LevelDraft draft = LevelPack.Build(entry, StarterPack.Picture(entry, folder), out List<string> problems);
            Assert.That(problems, Is.Empty, string.Join("; ", problems));
            string text = FileText(levelId);
            Assert.That(draft.ToJson(), Is.EqualTo(text), "the shipped file is the editor's output, byte for byte");

            // As in Unity: the same pixels bottom row first.
            RgbaImage image = PngCodec.Decode(StarterPack.Picture(entry, folder));
            int row = image.Width * 4;
            var flipped = new byte[image.Rgba.Length];
            for (int y = 0; y < image.Height; y++) Buffer.BlockCopy(image.Rgba, y * row, flipped, (image.Height - 1 - y) * row, row);
            LevelDraft inUnity = LevelPack.Draft(entry, flipped, image.Width, image.Height, bottomUp: true);
            Assert.That((inUnity.Width, inUnity.Height), Is.EqualTo((draft.Width, draft.Height)));
            Assert.That(inUnity.Palette, Is.EqualTo(draft.Palette), "Import PNG in the Level Editor gives the same colors");
            Assert.That(inUnity.Picture.Cells, Is.EqualTo(draft.Picture.Cells), "and the same grid");

            // The picture is drawn one pixel per cube: the grid is the picture.
            Assert.That((draft.Width, draft.Height), Is.EqualTo((image.Width, image.Height)));
            for (int i = 0; i < image.Width * image.Height; i++)
            {
                int cell = draft.Picture.Cells[i];
                if (image.Rgba[i * 4 + 3] < entry.AlphaThreshold)
                {
                    Assert.That(cell, Is.EqualTo(Cells.Empty));
                    continue;
                }
                string hex = $"#{image.Rgba[i * 4]:x2}{image.Rgba[i * 4 + 1]:x2}{image.Rgba[i * 4 + 2]:x2}";
                Assert.That(draft.Palette[cell], Is.EqualTo(hex), $"cell {i % image.Width},{i / image.Width} keeps its exact color");
            }
        }

        /// <summary>Grid validation, the baked tray and the automatic solvability check.</summary>
        [TestCaseSource(nameof(Ids))]
        public void TheLevelIsValidAndSolvable(string levelId)
        {
            LevelReadResult read = LevelDefinitionReader.Read(FileText(levelId));
            Assert.That(read.Ok, Is.True, string.Join("; ", read.Errors.Select(e => e.ToString())));
            Assert.That(read.Warnings, Is.Empty, string.Join("; ", read.Warnings.Select(e => e.ToString())));
            LevelDefinition level = read.Level;
            Assert.That(level.HasStaticTray, Is.True, "the tray is baked into the file");

            // The grid: every cell empty or a palette color; every color used; one truck per cube of each color.
            PictureDefinition p = level.Picture;
            Assert.That(p.Cells.Length, Is.EqualTo(p.Width * p.Height));
            Assert.That(p.Cells.All(c => c == Cells.Empty || (c >= 0 && c < p.Palette.Length)), Is.True);
            int[] cubes = new int[p.Palette.Length], trucks = new int[p.Palette.Length];
            foreach (int c in p.Cells)
                if (c != Cells.Empty) cubes[c]++;
            foreach (BlockDefinition b in level.Tray.Columns.SelectMany(c => c)) trucks[b.Color] += b.Count;
            Assert.That(cubes.All(n => n > 0), Is.True, "no unused palette color");
            Assert.That(trucks, Is.EqualTo(cubes), "the tray carries exactly the board's cubes, color by color");
            Assert.That(level.Tray.Columns.SelectMany(c => c).Select(b => b.Id).Distinct().Count(), Is.EqualTo(level.Tray.Columns.Sum(c => c.Length)), "crate ids unique");

            // Solvable: the game's greedy player clears the board, as the file records.
            SolveResult greedy = GreedySolver.Solve(level);
            Assert.That(greedy.Solved, Is.True, "solveGreedy wins it");
            DifficultyMetadata d = level.DifficultyMetadata;
            Assert.That(d, Is.Not.Null);
            Assert.That(d.Greedy.Solved, Is.True);
            Assert.That((d.Greedy.Ticks, d.Greedy.Taps), Is.EqualTo((greedy.Ticks, greedy.Taps)), "the recorded check is the game's");
            Assert.That(d.Label, Is.EqualTo(DifficultyLabels.FromWinRate(d.WinRate)));
        }

        static IEnumerable<TestCaseData> PackAtBothSpeeds() =>
            StarterPack.AllIds.SelectMany(id => new[] { TestLevels.Tag(new TestCaseData(id, 1), id), TestLevels.Tag(new TestCaseData(id, 3), id) });

        /// <summary>
        /// A sample play-through in the game's own session (trucks driving out on the roads, cubes loaded, trucks coming
        /// home, with the scene's timing) by a careful player: won without the +1 Slot booster, at speed 1 and 3.
        /// </summary>
        [TestCaseSource(nameof(PackAtBothSpeeds))]
        public void TheGameSessionPlaysItToTheWin(string levelId, int speed)
        {
            LevelDefinition level = Repo().Get(levelId);
            GameSession s = GameSession.For(level);
            s.SetSpeed(speed);
            int slots = s.Game.State.SlotCount, taps = 0, frames = 0;
            while (!(s.Game.Status == GameStatus.Won && s.TrucksOut == 0) && s.Game.Status != GameStatus.Stuck && frames++ < 400_000)
            {
                taps += CarefulPlayer.Act(s);
                s.Advance(Dt);
            }
            Assert.That(s.Game.Status, Is.EqualTo(GameStatus.Won), $"{levelId}: after {taps} taps");
            Assert.That(s.Game.Board.Remaining, Is.Zero, "every cube collected");
            Assert.That(s.TrucksOut, Is.Zero, "every truck home");
            Assert.That(s.SlotBoostUsed, Is.False);
            Assert.That(s.Game.State.SlotCount, Is.EqualTo(slots), "won without the booster");
            Assert.That(taps, Is.EqualTo(level.Tray.Columns.Sum(c => c.Length)), "every crate tapped once");
        }

        static IEnumerable<TestCaseData> ShippedLevels => TestLevels.Cases(TestLevels.Content.LevelIds);

        /// <summary>
        /// The careful player wins every shipped level, the earlier ones too (Rocket included): a level a test (all of
        /// them in one test took longer than Unity's three minutes a test).
        /// </summary>
        [TestCaseSource(nameof(ShippedLevels))]
        public void TheCarefulPlayerWinsTheShippedLevel(string id)
        {
            GameSession s = GameSession.For(Repo().Get(id));
            s.SetSpeed(3);
            Assert.That((CarefulPlayer.Play(s, Dt), s.TrucksOut, s.SlotBoostUsed), Is.EqualTo((GameStatus.Won, 0, false)), id);
        }

        /// <summary>The themes whose levels may share a difficulty step, two in a row at most: the letters and the themes of 24 (those of fifty: four, below).</summary>
        static readonly HashSet<string> StepByStep = new HashSet<string>
        {
            "letters", "animals", "nature", "cars", "fruits", "food", "toys", "communication", "computers", "kitchen", "garden", "flowers",
            "plants", "gifts", "cells", "organs", "hospital", "school", "university", "factory", "airport", "library", "museum", "hotel", "puzzles", "mythical-creatures", "element-monsters", "cute-monsters", "valentines", "birthday", "mothers-day", "fathers-day", "street", "neighborhood", "bazaar", "social", "indoor-signs", "laundry-symbols", "chores", "weekend", "seasonal-chores", "cafe", "delivery", "gym", "commute", "ui-icons", "labels", "morning", "little-troubles", "celebrations", "barbershop", "grocery", "hobbies", "math", "geometry", "planets", "traffic-signs", "construction", "sea-life", "space",
            "vegetables", "boats", "aircraft", "land-vehicles", "amusement-park", "instruments", "new-year", "halloween", "sports", "zoo", "sky", "robots", "clocks", "professions", "energy", "retro", "buildings", "dinosaurs", "weather", "spacecraft", "continents", "architecture",
        };

        /// <summary>The themes of the shelf that went from twenty-four levels to fifty: at most four in a row on one step.</summary>
        static readonly HashSet<string> Fifty = new HashSet<string>
        {
            "valentines", "birthday", "mothers-day", "fathers-day", "street", "neighborhood", "bazaar", "social",
            "indoor-signs", "laundry-symbols", "chores", "weekend", "seasonal-chores", "cafe", "delivery", "commute",
            "ui-icons", "labels", "morning", "little-troubles", "celebrations", "barbershop", "grocery", "hobbies",
            "gym",
        };

        /// <summary>How many of a theme's levels come from the level packs (the rest are cube-hunt's).</summary>
        static int PackLength(string themeId)
        {
            switch (themeId)
            {
                case "numbers": return 100;
                case "letters": return 32;
                case "elements": return 118;
                case "emojis": return 1643 + 1645;
                case "fruits": return 23;
                case "food": return 23;
                case "animals": case "cars": return 21;
                case "nature": return 20;
                case "traffic-signs": return 97;
                case "symbols": return 72;
                default: return Fifty.Contains(themeId) ? 50 : StepByStep.Contains(themeId) ? 24 : 12;
            }
        }

        [Test]
        public void DifficultyRisesWithinEveryTheme()
        {
            LevelRepository repo = Repo();
            foreach (ThemeDefinition theme in Themes().Themes)
            {
                // Task 60's levels start easy again with each new rule, after these: ContentPackTests has their curve. So do the
                // small letters after its a to k: TheSmallLettersGoOnFromTheMechanicPacksAToK has theirs.
                string[] classic = theme.LevelIds.Where(id => !repo.Get(id).HasMechanics && !StarterPack.SmallLetterIds.Contains(id)).ToArray();
                double[] win = classic.Select(id => repo.Get(id).DifficultyMetadata.WinRate).ToArray();
                for (int i = 1; i < win.Length; i++)
                    Assert.That(win[i], Is.LessThanOrEqualTo(win[i - 1]), $"{theme.ThemeId}: {classic[i]} is not easier than {classic[i - 1]}");
                // A pack's levels (the starter pack's five, the twelve robots…): each harder than the one before, up to Expert.
                // The 32 letters and the themes of 24 cannot each be harder (24 random games measure about 16 steps): never
                // easier, and at most two levels in a row on the same step.
                // The 5200 levels added from LevelsToBeAdded (mostly Easy, ten, then eighty more, to a theme) are left out
                // of these: never easier (above) holds for them too, but not two to a step. So are the forty-eight more
                // animals, three or four to a step from 100% to 46%, the twenty-six after them, at most two to a step from
                // 100% to 46%, the seventy-four more sights of nature and the seventy-four more of Cars, two to eight to a step from
                // 100% to 46%, the twenty-four more dishes, from 100% to 33%, the twelve after them and the twenty-four more fruits, from 88% to 42%, the 301 that bring four shelved themes to two
                // hundred, the thirty-six each that bring forty-seven to one hundred and fifty, from 100% to 50%, and the fifty
                // each that bring those on to two hundred, from 100% to 50%.
                double[] pack = theme.LevelIds.Where(id => StarterPack.PackIds.Contains(id) && !StarterPack.ClassicIds.Contains(id) && !StarterPack.AddedIds.Contains(id) && !StarterPack.MoreAnimalIds.Contains(id) && !StarterPack.AnimalsTo200Ids.Contains(id) && !StarterPack.NatureTo200Ids.Contains(id) && !StarterPack.CarsTo200Ids.Contains(id) && !ShelfTo150Tests.Ids.Contains(id) && !ShelfFrom150To200Tests.Ids.Contains(id) && !StarterPack.ShelfTo200Ids.Contains(id) && !StarterPack.MoreFoodIds.Contains(id) && !StarterPack.FoodTo150Ids.Contains(id) && !StarterPack.FruitsTo150Ids.Contains(id) && !StarterPack.SmallLetterIds.Contains(id)).Select(id => repo.Get(id).DifficultyMetadata.WinRate).ToArray();
                Assert.That(pack.Length, Is.EqualTo(PackLength(theme.ThemeId)), theme.ThemeId);
                for (int i = 1; i < pack.Length; i++)
                {
                    // The 118 elements, the 100 numbers, the emojis, the 97 road signs and the 72 symbols cannot each be
                    // harder either (nor two to a step): never easier (checked above for every theme) is all.
                    if (theme.ThemeId == "elements" || theme.ThemeId == "numbers" || theme.ThemeId == "emojis" || theme.ThemeId == "traffic-signs" || theme.ThemeId == "symbols") continue;
                    if (!StepByStep.Contains(theme.ThemeId)) Assert.That(pack[i], Is.LessThan(pack[i - 1]), theme.ThemeId + ": strictly harder");
                    // Fifty levels on about 16 steps: up to four to a step.
                    else if (Fifty.Contains(theme.ThemeId)) { if (i >= 4) Assert.That(pack[i], Is.LessThan(pack[i - 4]), $"{theme.ThemeId}: five in a row on one step at {theme.LevelIds[i]}"); }
                    else if (i >= 2) Assert.That(pack[i] < pack[i - 1] || pack[i - 1] < pack[i - 2], Is.True, $"{theme.ThemeId}: three in a row on one step at {theme.LevelIds[i]}");
                }
                Assert.That(DifficultyLabels.FromWinRate(pack[pack.Length - 1]), Is.EqualTo(DifficultyLabel.Expert), theme.ThemeId + " ends on an Expert level");
                Assert.That(repo.Get(theme.LevelIds[0]).DifficultyMetadata.Label, Is.EqualTo(DifficultyLabel.Easy), theme.ThemeId + " starts easy");
            }
            // Letters and numbers keep their natural order.
            ThemeSet themes = Themes();
            Assert.That(TestLevels.ClassicOf("letters"), Is.EqualTo("abcdefghijklmnopqrstuvwxyz".Select(c => "letter-" + c).Concat(StarterPack.TurkishLetterIds).Concat(StarterPack.SmallLetterIds)));
            Assert.That(themes.Find("numbers").LevelIds.Where(id => !StarterPack.RomanIds.Contains(id)), Is.EqualTo(Enumerable.Range(0, 100).Select(n => "number-" + n)));
        }

        [Test]
        public void TheEarlierLevelsAreKeptInTheirThemes()
        {
            LevelRepository repo = Repo();
            ThemeSet themes = Themes();
            var earlier = new Dictionary<string, string[]>
            {
                ["animals"] = new[] { "fish", "rubber-duck", "cat" },
                ["nature"] = new[] { "mushroom", "cactus", "sunset", "ringed-planet" },
                ["fruits"] = new[] { "watermelon" },
                ["food"] = new[] { "ice-cream" },
                ["cars"] = new[] { "car", "bus", "rocket" },
                ["letters"] = new[] { "letter-a", "letter-b", "letter-c" },
                ["numbers"] = new[] { "number-1", "number-2", "number-3" },
            };
            foreach (KeyValuePair<string, string[]> t in earlier)
            {
                Assert.That(t.Value.All(id => repo.Get(id) != null), Is.True, t.Key);
                // Still in their theme and in the same order among themselves; the first level of each theme stays first
                // (Numbers now opens on 0: its digits were remade after cube-hunt's and number-0 put before them; Nature on
                // Leaf: Strawberry and Watermelon moved to Fruits, which Watermelon closes, and Ice Cream to Food, which opens
                // on the Cookie; Fruits opens on a 36 x 36 strawberry, in the place of cube-hunt's, now retired).
                Assert.That(themes.Find(t.Key).LevelIds.Where(t.Value.Contains), Is.EqualTo(t.Value), t.Key);
                Assert.That(themes.Find(t.Key).LevelIds[0], Is.EqualTo(t.Key == "numbers" ? "number-0" : t.Key == "nature" ? "leaf" : t.Key == "food" ? "food-cookie" : t.Key == "fruits" ? "fruit-strawberry" : t.Value[0]));
            }
            // cube-hunt's Strawberry is kept (its file, its lock entry, its difficulties) but no theme plays it.
            Assert.That(repo.Get("strawberry"), Is.Not.Null);
            Assert.That(themes.Retired, Does.Contain("strawberry"));
            Assert.That(CubeHuntLevels.Ids.All(id => repo.Get(id) != null), Is.True, "cube-hunt's ten");
        }

        /// <summary>docs/level-pack/&lt;id&gt;.png shows the level as it is (drawn again here, compared pixel by pixel).</summary>
        [TestCaseSource(nameof(Ids))]
        public void ThePreviewShowsTheLevel(string levelId)
        {
            LevelDefinition level = Repo().Get(levelId);
            // The theme that plays it: cube-hunt's ten name none of the game's in their files.
            string board = Themes().Themes.First(t => t.LevelIds.Contains(levelId)).Visual.BoardColor.ToString();
            RgbaImage expected = LevelPreview.Render(level, board);
            Assert.That(File.Exists(StarterPack.PreviewPath(levelId)), Is.True, "run the pack tool's build to draw it");
            RgbaImage shipped = PngCodec.Decode(File.ReadAllBytes(StarterPack.PreviewPath(levelId)));
            Assert.That((shipped.Width, shipped.Height), Is.EqualTo((expected.Width, expected.Height)));
            Assert.That(shipped.Rgba.SequenceEqual(expected.Rgba), Is.True, "the preview is up to date");
        }

        [Test]
        public void PngCodecReadsWhatItWritesAndRefusesBrokenFiles()
        {
            var rgba = new byte[7 * 5 * 4];
            var rng = new Random(22);
            rng.NextBytes(rgba);
            var image = new RgbaImage(7, 5, rgba);
            byte[] png = PngCodec.Encode(image);
            Assert.That(PngCodec.IsPng(png), Is.True);
            RgbaImage back = PngCodec.Decode(png);
            Assert.That((back.Width, back.Height), Is.EqualTo((7, 5)));
            Assert.That(back.Rgba, Is.EqualTo(rgba));

            byte[] damaged = (byte[])png.Clone();
            damaged[damaged.Length / 2] ^= 0xff;
            Assert.Throws<FormatException>(() => PngCodec.Decode(damaged));
            Assert.Throws<FormatException>(() => PngCodec.Decode(png.Take(png.Length - 20).ToArray()));
            Assert.Throws<FormatException>(() => PngCodec.Decode(new byte[] { 1, 2, 3 }));
            // The pack's pictures are saved as palette PNGs by image editors; they read too.
            foreach (string id in StarterPack.AllIds)
            {
                (LevelPackEntry e, string folder) = StarterPack.Find(id);
                Assert.That(PngCodec.Decode(StarterPack.Picture(e, folder)).Width, Is.GreaterThan(0), e.Image);
            }
        }

        [Test]
        public void ABadPackFileIsRefusedWithItsProblems()
        {
            Assert.Throws<FormatException>(() => LevelPack.Read("{ nope"));
            Assert.Throws<FormatException>(() => LevelPack.Read("{\"format\": \"something-else\"}"));
            var e = Assert.Throws<FormatException>(() => LevelPack.Read(
                "{\"format\": \"cubehaul.level-pack\", \"schemaVersion\": 1, \"levels\": [" +
                "{\"levelId\": \"Bad Id\", \"name\": \"x\", \"themeId\": \"animals\", \"image\": \"a.png\", \"edges\": \"left\", \"slotCount\": 9}]}"));
            StringAssert.Contains("levelId", e.Message);
            StringAssert.Contains("edges", e.Message);
            StringAssert.Contains("slotCount", e.Message);
        }
    }
}
