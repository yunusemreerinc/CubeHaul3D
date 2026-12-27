using System.Collections.Generic;
using System.IO;
using System.Linq;
using CubeHaul.Levels.Editing;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// The level packs (docs/LEVEL_PACK.md), made from the pictures in LevelSources with the Level Editor's code:
    /// <list type="bullet">
    /// <item>Task 22's starter pack: 15 levels, five for each of Animals, Nature and Cars (easiest first).</item>
    /// <item>The digit levels 0 to 9 and the letter levels A to Z (cube-hunt's design), each in its own pack, in order.</item>
    /// <item>The Math theme's twelve signs, plus to the derivative, on a chalkboard (Tools/level-art/draw_math.py).</item>
    /// <item>The Geometry theme's twelve shapes, circle to the pyramid, on a blueprint (Tools/level-art/draw_geometry.py).</item>
    /// <item>The Elements theme: the 118 elements of the periodic table in atomic order (Tools/level-art/draw_elements.py).</item>
    /// <item>The Planets theme: the Sun out to Pluto, with the Moon after the Earth (Tools/level-art/draw_planets.py).</item>
    /// <item>The Traffic Signs theme: 97 road signs, stop to the cycle crossing (Tools/level-art/draw_traffic_signs.py).</item>
    /// <item>The Construction theme: twelve machines, the dump truck to the tower crane (Tools/level-art/draw_construction.py).</item>
    /// <item>The Sea Life theme: twelve sea creatures, the starfish to the squid (Tools/level-art/draw_sea_life.py).</item>
    /// <item>The Space theme: twelve things out in space, the shooting star to the galaxy (Tools/level-art/draw_space.py).</item>
    /// <item>The Fruits theme's twenty-two fruits, the apple to the pineapple and twelve more by difficulty (Tools/level-art/draw_fruits.py); the theme also plays cube-hunt's Strawberry and Watermelon.</item>
    /// <item>The Vegetables theme: twelve vegetables, the tomato to the pumpkin (Tools/level-art/draw_vegetables.py).</item>
    /// <item>The Amusement Park theme: twelve fairground sights, the balloons to the roller coaster (Tools/level-art/draw_amusement_park.py).</item>
    /// <item>The Food theme's twenty-three dishes, the cookie to the sushi and twelve more by difficulty (Tools/level-art/draw_food.py),
    /// and twenty-four more, Turkey's street dishes and sweets (Tools/level-art/draw_food_street.py); the theme also plays cube-hunt's Ice Cream.</item>
    /// <item>The Boats theme: twelve boats and ships, the canoe to the cruise ship (Tools/level-art/draw_boats.py).</item>
    /// <item>The Aircraft theme: twelve things that fly, the paper plane to the airliner (Tools/level-art/draw_aircraft.py).</item>
    /// <item>The Land Vehicles theme: twelve vehicles on land, the skateboard to the steam train (Tools/level-art/draw_land_vehicles.py).</item>
    /// <item>The Instruments theme: twelve musical instruments, the triangle to the piano (Tools/level-art/draw_instruments.py).</item>
    /// <item>The Sports theme: twelve pieces of sports equipment and eight sports in their places, the dumbbell to the ski slope (Tools/level-art/draw_sports.py).</item>
    /// <item>The New Year theme: twelve New Year sights, the bauble to the fireworks (Tools/level-art/draw_new_year.py).</item>
    /// <item>The Halloween theme: twelve Halloween sights, the candy to the haunted house (Tools/level-art/draw_halloween.py).</item>
    /// <item>The Zoo theme: twelve zoo animals, the flamingo to the tiger (Tools/level-art/draw_zoo.py).</item>
    /// <item>The Sky theme: twelve things in the sky, the cloud to the aurora (Tools/level-art/draw_sky.py).</item>
    /// <item>The Robots theme: twelve robots, the robot head to the robot factory (Tools/level-art/draw_robots.py).</item>
    /// <item>The Dinosaurs theme: twelve things from the age of the dinosaurs, the dinosaur egg to the prehistoric valley (Tools/level-art/draw_dinosaurs.py).</item>
    /// <item>The Weather theme: twelve kinds of weather, the sunny day to the weather map (Tools/level-art/draw_weather.py).</item>
    /// <item>The Continents theme: the seven continents, Australia to Asia, and the world map (Tools/level-art/draw_continents.py).</item>
    /// <item>The Clocks theme: twelve clocks and ways of telling the time, the wall clock to the clock shop (Tools/level-art/draw_clocks.py).</item>
    /// <item>The Professions theme: twelve jobs, the chef to the librarian (Tools/level-art/draw_professions.py).</item>
    /// <item>The Energy theme: twelve kinds of energy and what makes, stores or carries it, the battery to the power grid (Tools/level-art/draw_energy.py).</item>
    /// <item>The Buildings theme: eleven kinds of building, the igloo to the stadium (Tools/level-art/draw_buildings.py).</item>
    /// <item>The Retro theme: twelve things from before smartphones, the floppy disk to the jukebox (Tools/level-art/draw_retro.py).</item>
    /// <item>The Spacecraft theme: twelve spacecraft, the capsule to the space dock (Tools/level-art/draw_spacecraft.py).</item>
    /// <item>The Emojis theme: all 171 Smileys &amp; Emotion emojis, all of People &amp; Body but the middle finger, all of Animals &amp; Nature, Food &amp; Drink, Travel &amp; Places, Activities and Objects, and all 224 Symbols, 1643 emojis, and 329 of them (hands, body parts, people) in five skin tones, in their order of difficulty (Tools/level-art/draw_emojis.py, draw_emoji_skin_tones.py).</item>
    /// <item>The Architecture theme: twelve kinds of great structure, the obelisk to the amphitheater (Tools/level-art/draw_architecture.py).</item>
    /// <item>The Toys theme: twenty-four toys in a playroom, by difficulty (Tools/level-art/draw_toys.py).</item>
    /// <item>The Communication theme: twenty-four ways of sending a message, old and new, by difficulty (Tools/level-art/draw_communication.py).</item>
    /// <item>The Computers theme: twenty-four computers and the parts inside them, by difficulty (Tools/level-art/draw_computers.py).</item>
    /// <item>The Kitchenware theme: twenty-four kitchen tools and appliances, by difficulty (Tools/level-art/draw_kitchen.py).</item>
    /// <item>The Garden Tools theme: twenty-four garden tools, by difficulty (Tools/level-art/draw_garden.py).</item>
    /// <item>The Flowers theme: twenty-four flowers, by difficulty (Tools/level-art/draw_flowers.py).</item>
    /// <item>The Plants theme: twenty-four plants, by difficulty (Tools/level-art/draw_plants.py).</item>
    /// <item>The Gifts theme: twenty-four gifts and gift wrappings, by difficulty (Tools/level-art/draw_gifts.py).</item>
    /// <item>The Cells theme: twenty-four cells and cell parts under the microscope, by difficulty (Tools/level-art/draw_cells.py).</item>
    /// <item>The Organs theme: twenty-four organs of the human body, by difficulty (Tools/level-art/draw_organs.py).</item>
    /// <item>The Hospital theme: twenty-four things of a hospital, by difficulty (Tools/level-art/draw_hospital.py).</item>
    /// <item>The School theme: twenty-four things of a school, by difficulty (Tools/level-art/draw_school.py).</item>
    /// <item>The University theme: twenty-four things of a university, by difficulty (Tools/level-art/draw_university.py).</item>
    /// <item>The Factory theme: twenty-four things of a factory, by difficulty (Tools/level-art/draw_factory.py).</item>
    /// <item>The Airport theme: twenty-four things of an airport, by difficulty (Tools/level-art/draw_airport.py).</item>
    /// <item>The Library theme: twenty-four things of a library, by difficulty (Tools/level-art/draw_library.py).</item>
    /// <item>The Museum theme: twenty-four things of a museum, by difficulty (Tools/level-art/draw_museum.py).</item>
    /// <item>The Hotel theme: twenty-four things of a hotel, by difficulty (Tools/level-art/draw_hotel.py).</item>
    /// <item>The Puzzles theme: twenty-four puzzles, by difficulty (Tools/level-art/draw_puzzles.py).</item>
    /// <item>The Mythical Creatures theme: twenty-four creatures of myth and folklore, by difficulty
    /// (Tools/level-art/draw_mythical_creatures.py).</item>
    /// <item>The Element Monsters theme: twenty-four made-up monsters of six elements, by difficulty
    /// (Tools/level-art/draw_element_monsters.py).</item>
    /// <item>The Cute Monsters theme: twenty-four friendly made-up monsters, by difficulty
    /// (Tools/level-art/draw_cute_monsters.py).</item>
    /// <item>The Valentine's Day theme: twenty-four things of the fourteenth of February, by difficulty
    /// (Tools/level-art/draw_valentines.py).</item>
    /// <item>The Birthday theme: twenty-four things of a birthday party, by difficulty (Tools/level-art/draw_birthday.py).</item>
    /// <item>The Mother's Day theme: twenty-four things of a Mother's Day, by difficulty (Tools/level-art/draw_mothers_day.py).</item>
    /// <item>The Father's Day theme: twenty-four things of a Father's Day, by difficulty (Tools/level-art/draw_fathers_day.py).</item>
    /// <item>The Street theme: twenty-four things that stand on a street, by difficulty (Tools/level-art/draw_street.py).</item>
    /// <item>The Neighborhood Shops theme: twenty-four shops of a neighbourhood street, by difficulty
    /// (Tools/level-art/draw_neighborhood.py).</item>
    /// <item>The Bazaar theme: twenty-four sights of a neighbourhood street market, by difficulty
    /// (Tools/level-art/draw_bazaar.py).</item>
    /// <item>The Social Media theme: twenty-four things of social media and chats, by difficulty
    /// (Tools/level-art/draw_social.py).</item>
    /// <item>The Indoor Signs theme: twenty-four signs seen inside a building, by difficulty
    /// (Tools/level-art/draw_indoor_signs.py).</item>
    /// <item>The Laundry Symbols theme: twenty-four things a care label says, by difficulty
    /// (Tools/level-art/draw_laundry_symbols.py).</item>
    /// <item>The Chores theme: twenty-four jobs about the house, by difficulty (Tools/level-art/draw_chores.py).</item>
    /// <item>The Weekend theme: twenty-four ways to spend a day off, by difficulty
    /// (Tools/level-art/draw_weekend.py).</item>
    /// <item>The Seasonal Chores theme: twenty-four jobs that come round once a year, by difficulty
    /// (Tools/level-art/draw_seasonal_chores.py).</item>
    /// <item>The Cafe theme: twenty-four things seen in a cafe, by difficulty
    /// (Tools/level-art/draw_cafe.py).</item>
    /// <item>The Delivery theme: twenty-four things a parcel meets on its way, by difficulty
    /// (Tools/level-art/draw_delivery.py).</item>
    /// <item>The Commute theme: twenty-four things of public transport, by difficulty (Tools/level-art/draw_commute.py).</item>
    /// <item>The UI Icons theme: twenty-four signs of a screen, by difficulty (Tools/level-art/draw_ui_icons.py).</item>
    /// <item>The Labels theme: twenty-four labels of boxes, food and bottles, by difficulty (Tools/level-art/draw_labels.py).</item>
    /// <item>The Morning theme: twenty-four moments of a morning, by difficulty (Tools/level-art/draw_morning.py).</item>
    /// <item>The Little Troubles theme: twenty-four small things that go wrong, by difficulty (Tools/level-art/draw_little_troubles.py).</item>
    /// <item>The Celebrations theme: twenty-four things of feasts and family days in Turkey, by difficulty (Tools/level-art/draw_celebrations.py).</item>
    /// <item>The Barbershop theme: twenty-four things of the barber's and the hairdresser's, by difficulty (Tools/level-art/draw_barbershop.py).</item>
    /// <item>The Grocery theme: twenty-four things from a grocery's shelves, by difficulty (Tools/level-art/draw_grocery.py).</item>
    /// <item>The Hobbies theme: twenty-four hobbies and what they make, by difficulty (Tools/level-art/draw_hobbies.py).</item>
    /// <item>The Gym theme: twenty-four things of a gym, by difficulty
    /// (Tools/level-art/draw_gym.py).</item>
    /// <item>The Symbols theme: seventy-two keys of a keyboard, by difficulty
    /// (Tools/level-art/draw_symbols.py).</item>
    /// <item>The Animals theme's sixteen added animals, among its first eight by difficulty (Tools/level-art/draw_animals.py),
    /// and its forty-eight more birds, insects, spiders and small animals (Tools/level-art/draw_animals_more.py).</item>
    /// <item>The Nature theme's fifteen added sights of nature, among its first nine by difficulty (Tools/level-art/draw_nature.py).</item>
    /// <item>The Cars theme's sixteen added vehicles, among its first eight by difficulty (Tools/level-art/draw_cars.py).</item>
    /// </list>
    /// </summary>
    static class StarterPack
    {
        public static readonly string[] Ids =
        {
            "chick", "frog", "turtle", "penguin", "fox",
            "leaf", "tulip", "pine-tree", "rainbow", "sunflower",
            "scooter", "taxi", "tractor", "fire-truck", "race-car",
        };

        public static readonly string[] Themes = { "animals", "nature", "cars" };

        /// <summary>The number levels, 0 to 99 (the digits, then the two-digit numbers).</summary>
        public static readonly string[] NumberIds = Enumerable.Range(0, 100).Select(d => "number-" + d).ToArray();

        /// <summary>
        /// The Roman numerals I to C, added from LevelsToBeAdded/active-theme-expansion-3/numbers: the Numbers theme plays
        /// them among 0 to 99 by difficulty.
        /// </summary>
        public static readonly string[] RomanIds = Enumerable.Range(1, 100).Select(n => "number-roman-" + n.ToString("000", System.Globalization.CultureInfo.InvariantCulture)).ToArray();

        /// <summary>The letters Turkish has and English has not: Ç, Ğ, İ, Ö, Ş and Ü, after Z (their files after Task 60's).</summary>
        public static readonly string[] TurkishLetterIds = { "letter-c-cedilla", "letter-g-breve", "letter-dotted-i", "letter-o-umlaut", "letter-s-cedilla", "letter-u-umlaut" };

        /// <summary>The letter levels, A to Z, then the six Turkish letters.</summary>
        public static readonly string[] LetterIds = "abcdefghijklmnopqrstuvwxyz".Select(c => "letter-" + c).Concat(TurkishLetterIds).ToArray();

        /// <summary>The small letters after Task 60's a to k: l to z, then ç, ğ, ı, ö, ş and ü, before the theme's final.</summary>
        public static readonly string[] SmallLetterIds = "lmnopqrstuvwxyz".Select(c => "small-" + c)
            .Concat(new[] { "small-c-cedilla", "small-g-breve", "small-dotless-i", "small-o-umlaut", "small-s-cedilla", "small-u-umlaut" }).ToArray();

        /// <summary>The Math theme's levels, plainest sign first.</summary>
        public static readonly string[] MathIds =
            new[] { "math-plus", "math-less-than-or-equal", "math-proportional-to", "math-union", "math-subset",
                    "math-logical-not", "ma5-five-symmetric-dot-plot", "ma6-catalan-paths-diagonal-boundary",
                    "ma7-square-number-gnomon", "ma7-half-ratio-four-bars", "ma7-inverse-functions-reflected-steps",
                    "math-minus", "math-therefore", "math-greater-than-or-equal", "math-cube-root", "math-product",
                    "math-element-of", "math-intersection", "math-absolute-value", "math-per-mille", "math-nabla",
                    "math-partial-derivative", "math-floor-ceiling", "math-for-all", "math-there-exists",
                    "math-directed-vector", "math-coordinate-parabola", "ma3-function-composition",
                    "ma3-piecewise-open-closed", "ma3-linear-equation-balance", "ma3-manhattan-equal-paths",
                    "ma3-area-rectangles", "ma3-forked-probability-tree", "ma3-equal-area-histogram",
                    "ma4-clock-mod-seven", "ma4-quartile-box-plot", "ma4-fibonacci-pair-sum",
                    "ma4-identity-matrix-two", "ma4-triangular-number-dots", "ma4-exponential-linear-curves",
                    "ma4-directed-closed-cycle", "ma4-dashed-fold-reflection", "ma5-coin-toss-probability-bars",
                    "ma5-three-value-moving-window", "ma5-quarter-half-whole-strips",
                    "ma5-three-equal-ring-fractions", "ma5-one-to-one-mapping", "ma5-two-card-permutations",
                    "ma5-odd-square-difference", "ma5-negative-slope-rise-run",
                    "ma6-euclid-thirteen-by-eight-squares", "ma6-natural-logarithm-tangents",
                    "ma6-scatter-outlier-moving-mean", "ma6-three-to-two-equal-grids",
                    "ma6-minimum-spanning-tree-short-edges", "ma6-inverse-proportion-equal-rectangles",
                    "ma6-three-weight-moving-convolution", "ma7-weighted-average-balance", "ma7-maximum-of-two-lines",
                    "ma7-pigeonhole-four-three", "ma7-nested-table-row-column-sums", "ma7-cyclic-shift-five-counters",
                    "math-times", "math-plus-minus", "ma3-coprime-factors", "ma4-binomial-product-areas",
                    "ma5-five-equal-number-line-steps", "ma6-set-difference-left-crescent",
                    "ma7-eratosthenes-first-filters", "ma7-calkin-wilf-first-three", "math-divide", "math-not-equal",
                    "ma3-identity-three-strokes", "ma4-and-or-truth-tables", "math-equals", "math-less-than",
                    "math-odd-even-sequences", "ma3-because-symbol", "math-percent", "math-greater-than",
                    "math-square-root", "math-fraction", "math-parentheses", "math-approximately-equal",
                    "ma6-two-dice-diagonal-sums", "math-pi", "math-exponent", "math-infinity", "math-angle",
                    "math-factorial", "math-sigma", "math-empty-set", "math-integral", "math-derivative" };

        /// <summary>The Geometry theme's levels, plainest shape first.</summary>
        public static readonly string[] GeometryIds =
            new[] { "geometry-circle", "ge4-square-cupola-faces", "ge7-bridge-arch-tangent", "geometry-square",
                    "geometry-semicircle", "geometry-nonagon", "geometry-dodecagon", "geometry-annulus",
                    "geometry-three-petal-rose", "geometry-cube-net", "geometry-tetrahedron", "geometry-octahedron",
                    "geometry-ellipse-foci", "geometry-hemisphere-section", "geometry-icosahedron",
                    "geometry-truncated-cone", "geometry-truncated-pyramid", "geometry-crescent-arcs",
                    "geometry-reuleaux-triangle", "geometry-hexagonal-prism", "geometry-reflected-triangles",
                    "geometry-penrose-tiling", "geometry-mobius-strip", "ge3-four-cusp-astroid",
                    "ge3-cycloid-rolling-circle", "ge3-borromean-rings", "ge3-alternating-antiprism",
                    "ge3-archimedean-tiling", "ge3-pythagorean-squares", "ge3-focus-directrix",
                    "ge3-cylinder-plane-ellipse", "ge4-inscribed-circle-tangencies", "ge4-area-preserving-cut",
                    "ge4-hexagram-two-triangles", "ge4-sierpinski-iterations", "ge4-centered-homothety",
                    "ge4-hyperbola-asymptotes", "ge4-koch-three-stages", "ge4-rhombus-cube-illusion",
                    "ge5-triangular-bipyramid-oblique", "ge5-eight-triangle-octahedron-net",
                    "ge5-convex-polygon-diagonal-fan", "ge5-truncated-tetrahedron-faces",
                    "ge5-three-rhombi-in-hexagon", "ge5-cyclic-quadrilateral-opposite-angles",
                    "ge5-trapezoids-to-parallelogram", "ge5-regular-pentagon-star-gaps",
                    "ge5-convex-concave-interior-arcs", "ge6-cavalieri-equal-slices",
                    "ge6-body-diagonal-cube-hexagon", "ge6-two-parabola-tangents", "ge6-voronoi-six-sites",
                    "ge6-pentagon-exterior-angles-full-turn", "ge6-cube-inscribed-sphere-contact-points",
                    "ge6-archimedean-spiral-radial-spacing", "ge6-pedal-triangle-perpendicular-feet",
                    "ge6-square-four-arcs-star", "ge6-radical-axis-common-chord", "ge7-kite-perpendicular-diagonals",
                    "ge7-four-notched-star-polygon", "ge7-parallelograms-quarter-turn", "ge7-cone-oblique-ellipse",
                    "ge7-reuleaux-five-arcs", "ge7-truncated-cube-four-corners", "ge7-triangular-prism-two-shadows",
                    "geometry-triangle", "geometry-trapezoid", "geometry-dodecahedron", "geometry-concentric-squares",
                    "ge3-stereographic-sphere", "ge3-apollonian-circles", "ge4-triskele-rotation",
                    "ge5-double-cone-circular-section", "ge7-ellipses-one-tangent-point", "geometry-rectangle",
                    "geometry-parallelogram", "ge7-heptagon-equal-sectors", "geometry-diamond",
                    "geometry-cross-shape", "geometry-oval", "geometry-heptagon", "geometry-pentagon",
                    "geometry-decagon", "geometry-heart-shape", "geometry-sphere", "geometry-hexagon",
                    "geometry-cylinder", "geometry-cone", "geometry-octagon", "geometry-triangular-prism",
                    "geometry-star", "geometry-torus", "geometry-cube", "geometry-pyramid" };

        /// <summary>The 118 elements' symbols, in atomic order (1 H … 118 Og).</summary>
        public static readonly string[] ElementSymbols = "H He Li Be B C N O F Ne Na Mg Al Si P S Cl Ar K Ca Sc Ti V Cr Mn Fe Co Ni Cu Zn Ga Ge As Se Br Kr Rb Sr Y Zr Nb Mo Tc Ru Rh Pd Ag Cd In Sn Sb Te I Xe Cs Ba La Ce Pr Nd Pm Sm Eu Gd Tb Dy Ho Er Tm Yb Lu Hf Ta W Re Os Ir Pt Au Hg Tl Pb Bi Po At Rn Fr Ra Ac Th Pa U Np Pu Am Cm Bk Cf Es Fm Md No Lr Rf Db Sg Bh Hs Mt Ds Rg Cn Nh Fl Mc Lv Ts Og".Split(' ');

        /// <summary>The Elements theme's levels, hydrogen first.</summary>
        public static readonly string[] ElementIds = ElementSymbols.Select(s => "element-" + s.ToLowerInvariant()).ToArray();

        /// <summary>The Planets theme's levels, the Sun first.</summary>
        public static readonly string[] PlanetIds =
            new[] { "planet-sun", "pl4-portia-inner-moon-group", "pl4-kerberos-two-lobes", "pl5-daphnis-keeler-wakes",
                    "pl5-aegaeon-g-ring-arc", "pl5-valles-marineris-branches", "pl7-venus-aramaiti-corona",
                    "planet-mercury", "planet-eris", "planet-deimos", "planet-oberon", "planet-titania",
                    "planet-ariel", "planet-umbriel", "planet-mimas", "planet-dione", "planet-rhea", "planet-tethys",
                    "planet-hyperion", "planet-phoebe", "planet-pan", "planet-miranda", "planet-puck",
                    "planet-proteus", "planet-nereid", "planet-vesta", "planet-eros", "pl3-atlas-equatorial-ridge",
                    "pl3-janus-epimetheus-coorbit", "pl3-nix-irregular-profile", "pl3-amalthea-profile",
                    "pl3-himalia-outer-moon", "pl3-cordelia-ring-edge", "pl3-hippocamp-orbit-card",
                    "pl3-comet-67p-nucleus", "pl3-bennu-spinning-top", "pl4-prometheus-f-ring",
                    "pl4-metis-on-jupiter-ring", "pl4-irregular-thebe", "pl4-hydra-elongated-moon",
                    "pl4-makemake-mk2-observation", "pl4-ryugu-ridge-boulder", "pl5-chariklo-double-rings",
                    "pl5-psyche-radar-shape", "pl5-despina-neptune-shadow", "pl5-hektor-elongated-with-moon",
                    "pl5-shackleton-permanent-shadow", "pl5-occator-salt-faculae", "pl6-margaret-uranus-periapsis",
                    "pl6-polydeuces-trailing-dione", "pl6-naiad-thalassa-wave-crossings",
                    "pl6-sao-neptune-inclined-orbit", "pl6-sedna-elongated-orbit",
                    "pl6-quaoar-ring-outside-roche-limit", "pl6-acidalia-cloud-boundaries",
                    "pl6-mercury-rembrandt-basin", "pl6-jupiter-galilean-scale", "pl6-pluto-wright-mons",
                    "pl7-mercury-cunningham-rays", "pl7-gale-aeolis-mons", "pl7-medusae-fossae-ridges",
                    "pl7-jupiter-equator-cloud-burst", "pl7-tethys-odysseus-basin", "pl7-proteus-pharos-rim",
                    "pl7-haulani-ceres-rays", "pl7-kepler-10b-lava-side", "planet-venus", "planet-haumea",
                    "planet-iapetus", "pl3-gonggong-schematic", "pl4-telesto-leading-tethys",
                    "pl7-uranus-two-inner-moons", "planet-earth", "planet-makemake", "pl4-didymos-dimorphos-scale",
                    "pl5-methone-smooth-egg", "planet-moon", "planet-charon", "planet-quaoar", "planet-callisto",
                    "planet-phobos", "planet-mars", "planet-europa", "planet-ceres", "planet-io", "planet-jupiter",
                    "planet-titan", "planet-triton", "planet-saturn", "planet-ganymede", "planet-enceladus",
                    "planet-uranus", "planet-neptune", "planet-pluto" };

        /// <summary>The Traffic Signs theme's levels, the plainest sign first.</summary>
        public static readonly string[] SignIds =
            new[] { "sign-stop", "sign-no-vehicles", "sign-priority-road", "sign-general-danger", "sign-crossroads",
                    "ts5-australian-koala-crossing", "ts6-japanese-inverted-triangle-stop", "ts7-no-horn",
                    "ts7-wet-weather-speed-panel", "sign-yield", "sign-one-way", "sign-hospital",
                    "sign-straight-ahead-only", "sign-t-junction", "sign-end-of-loose-gravel", "sign-left-lane-ends",
                    "sign-end-of-road-works", "sign-escape-ramp", "sign-avalanche-zone", "sign-advance-cycle-box",
                    "sign-motorway-diversion-board", "sign-ev-charging-direction", "sign-variable-speed-display",
                    "sign-shared-cycle-pedestrian-path", "sign-cycle-path-ends", "sign-accessible-ramp-direction",
                    "sign-recycling-point-direction", "sign-rest-area-direction", "sign-car-ferry-direction",
                    "sign-pedestrian-zone-start", "sign-park-and-ride", "ts3-frog-crossing", "ts3-shallow-ford",
                    "ts3-mountain-goat-crossing", "ts3-step-free-tram-platform", "ts3-carpool-meeting-point",
                    "ts3-fog-following-markers", "ts3-road-stone-paving", "ts4-emergency-phone-bay",
                    "ts4-no-shoulder-section", "ts4-blind-intersection-mirror", "ts4-truck-bypass-roundabout",
                    "ts4-cycle-bridge-direction", "ts4-double-bus-stop-panel", "ts4-desert-drifting-sand",
                    "ts4-multi-track-crossing", "ts4-transit-card-top-up", "ts5-dutch-woonerf-entry",
                    "ts5-canadian-high-occupancy-lane", "ts5-norwegian-chain-fitting-bay",
                    "ts5-scenic-lookout-binocular-panel", "ts5-italian-ztl-zone",
                    "ts5-underground-parking-space-counts", "ts5-french-voie-verte",
                    "ts6-italian-mandatory-roundabout", "ts6-norwegian-moose-warning",
                    "ts6-turkish-priority-road-diamond", "ts6-spanish-minimum-speed-forty",
                    "ts6-american-school-crossing-pentagon", "ts6-german-bicycle-street",
                    "ts6-british-oncoming-traffic-priority", "ts6-french-steep-descent",
                    "ts6-irish-railway-barrier-diamond", "ts7-bent-priority-junction", "ts7-time-limited-parking",
                    "ts7-soft-shoulder-tilt", "ts7-minimum-following-distance", "ts7-overhead-clearance-bar",
                    "ts7-end-of-built-up-area", "ts7-u-turn-island-panel", "ts7-mud-spray-warning", "sign-no-entry",
                    "sign-dead-end", "sign-side-road", "sign-no-stopping", "sign-first-aid",
                    "sign-road-checkpoint-direction", "sign-time-zone-border", "ts3-tsunami-uphill-evacuation",
                    "ts3-bicycle-repair-pump", "ts4-school-entrance-direction", "sign-parking", "sign-no-parking",
                    "sign-information", "sign-keep-right", "sign-end-of-priority-road", "ts3-timed-turn-intersection",
                    "sign-pedestrian-crossing", "sign-narrow-road", "sign-minimum-speed", "sign-speed-limit-30",
                    "sign-turn-right-only", "sign-speed-limit-50", "sign-two-way-traffic", "sign-ahead-or-right",
                    "sign-dangerous-bend", "sign-road-narrows-right", "sign-no-left-turn", "sign-roundabout",
                    "sign-crossing-countdown", "sign-speed-bump", "sign-give-way-to-oncoming", "sign-steep-hill",
                    "sign-railroad-crossing", "sign-priority-over-oncoming", "sign-pass-either-side",
                    "sign-no-right-turn", "ts5-swedish-snowmobile-route", "sign-no-u-turn", "sign-width-limit",
                    "sign-height-limit", "sign-weight-limit", "sign-double-bend", "ts5-british-low-emission-zone",
                    "sign-bicycle-lane", "sign-no-overtaking", "sign-motorway", "sign-end-of-motorway",
                    "sign-camping", "sign-school-crossing", "sign-gated-crossing", "sign-tunnel",
                    "sign-low-flying-aircraft", "sign-end-of-restrictions", "sign-dead-end-cycle-route",
                    "sign-falling-rocks", "sign-no-motor-vehicles", "sign-no-buses", "sign-length-limit",
                    "sign-axle-weight-limit", "sign-slippery-road", "sign-restaurant", "sign-telephone",
                    "sign-icy-road", "sign-crosswind", "sign-deer-crossing", "sign-hotel", "sign-caravan-site",
                    "sign-bus-stop", "sign-no-trucks", "sign-road-works", "sign-no-handcarts",
                    "sign-disabled-parking", "sign-pedestrian-path", "sign-no-horns", "sign-traffic-lights",
                    "sign-repair-shop", "sign-filling-station", "sign-cafeteria", "sign-tram-stop",
                    "sign-end-of-speed-limit", "sign-opening-bridge", "sign-tram-crossing", "sign-snow-chains",
                    "sign-no-pedestrians", "sign-no-overtaking-trucks", "sign-taxi-stand", "sign-no-motorcycles",
                    "sign-cattle-crossing", "sign-no-tractors", "sign-no-dangerous-goods", "sign-loose-gravel",
                    "sign-soft-verge", "sign-no-bicycles", "sign-bridleway", "sign-quayside", "sign-cycle-crossing" };

        /// <summary>The Construction theme's levels, the plainest machine first.</summary>
        public static readonly string[] ConstructionIds =
            new[] { "construction-dump-truck", "construction-plate-compactor", "cn4-articulated-facade-lift",
                    "cn4-scissor-block-grab", "co5-shotcrete-spray-tunnel", "co5-brick-joint-finishing-roller",
                    "co6-pile-cap-three-supports", "co6-lowered-prefab-stair", "co6-retaining-wall-drainage-section",
                    "co7-mobile-mortar-mixer-swivel", "co7-one-wheel-barrow", "co7-insulation-peel-corner",
                    "construction-bulldozer", "construction-hard-hat", "construction-crawler-crane",
                    "construction-motor-scraper", "construction-mobile-rock-crusher",
                    "construction-hydraulic-concrete-wall-saw", "construction-asphalt-milling-machine",
                    "construction-ride-on-power-trowel", "construction-site-compressor-trailer",
                    "construction-tripod-total-station", "construction-rotary-laser-level",
                    "construction-mini-concrete-carrier", "construction-trench-roller", "construction-slipform-paver",
                    "construction-mortar-silo-pump", "construction-panel-scaffold-cart", "ct3-diaphragm-wall-grab",
                    "ct3-tunnel-steel-ribs", "ct3-sandbag-cofferdam", "ct3-concrete-compression-press",
                    "ct3-roof-insulation-cart", "ct3-corner-waterstop", "ct3-precast-beam-spreader",
                    "ct3-auger-rebar-cage", "ct3-underpinning-needle-beams", "ct3-inflated-form-concrete-shell",
                    "cn4-modular-trench-box", "cn4-bolted-formwork-corner", "cn4-panel-storage-a-frame",
                    "cn4-wall-formwork-tie-rods", "cn4-excavation-paint-stakes", "cn4-telescoping-corridor-scaffold",
                    "cn4-floating-floor-felt", "cn4-glass-block-mortar", "co5-conical-crane-concrete-bucket",
                    "co5-floor-seam-press-rollers", "co5-bridge-girder-travelling-frame",
                    "co5-drill-core-sample-rack", "co5-microtunnelling-cutter-and-pipes",
                    "co5-portable-excavation-dewatering-pump", "co5-standing-seam-roof-crimper",
                    "co6-steel-roof-truss-low-supports", "co6-open-round-column-rebar",
                    "co6-basement-excavation-cross-braces", "co6-sliding-wall-form-rails",
                    "co6-composite-column-corner", "co6-concrete-boom-s-hose", "co6-lifting-spreader-two-pipes",
                    "co7-gutter-elbows-wall-clamp", "co7-double-suction-glass-grip", "co7-fire-door-threshold-seal",
                    "co7-perforated-corner-bead", "co7-string-line-and-plumb-bob", "co7-rolling-site-gate",
                    "co7-temporary-power-box", "construction-road-roller", "construction-jackhammer",
                    "construction-tunnel-boring-machine", "construction-vacuum-panel-lifter",
                    "construction-rebar-tying-tool", "construction-sod-roll-layer", "co5-four-corner-roof-tile-grab",
                    "construction-forklift", "construction-scissor-lift", "construction-cement-mixer",
                    "construction-motor-grader", "construction-wheel-loader", "construction-pile-driver",
                    "construction-pile-load-test-press", "construction-excavator", "construction-trencher",
                    "construction-telehandler", "construction-concrete-pump", "construction-backhoe-loader",
                    "construction-drill-rig", "construction-wrecking-ball", "construction-skid-steer",
                    "construction-cherry-picker", "construction-asphalt-paver", "construction-scaffolding",
                    "construction-mobile-crane", "construction-tower-crane" };

        /// <summary>The Sea Life theme's levels, the plainest creature first.</summary>
        public static readonly string[] SeaIds =
            new[] { "sea-starfish", "sea-jellyfish", "sea-leafy-seadragon", "sea-sea-angel", "sea-marine-tube-worm",
                    "sea-sea-fan-coral", "sl3-atlantic-flyingfish", "sl3-siphonophore-colony",
                    "sl4-thresher-shark-tail", "sl4-jawfish-rock-burrow", "sl4-banded-feather-star",
                    "se5-mobula-surface-leap", "sl7-christmas-tree-worm-pair", "sl7-hatchetfish-photophores",
                    "sl7-rasping-sea-slug-frilled-gills", "sl7-brittle-star-arm-segments",
                    "sl7-laysan-albatross-wave-flight", "sea-urchin", "sea-crab", "sea-cuttlefish",
                    "sea-sea-cucumber", "sea-lionfish", "sea-balloon-jellyfish", "sea-nautilus", "sea-mantis-shrimp",
                    "sea-sand-dollar", "sea-boxfish", "sea-garden-eel-colony", "sea-ocean-sunfish",
                    "sea-vampire-squid", "sea-giant-deep-sea-isopod", "sea-clown-triggerfish", "sea-pelican-eel",
                    "sl3-oarfish-red-crest", "sl3-lumpsucker-suction-disc", "sl3-giant-clam-mantle",
                    "sl3-pom-pom-crab", "sl3-hammerhead-shark", "sl3-parrotfish-fused-beak", "sl3-giant-spider-crab",
                    "sl3-walking-batfish", "sl4-red-handfish-fins", "sl4-red-mullet-two-barbels",
                    "sl4-flamingo-tongue-mantle", "sl4-unicornfish-forehead-horn", "sl4-sea-grape-two-siphons",
                    "sl4-glass-squid-gut-profile", "se5-wolf-eel-rock-den", "se5-red-king-crab-spines",
                    "se5-mandarinfish-colored-swirls", "se5-striped-marlin-sail", "se5-spider-strombus-shell-fingers",
                    "se5-sea-butterfly-translucent-shell", "sl6-giant-clam-turquoise-mantle",
                    "sl6-garden-eels-seagrass", "sl6-red-scorpionfish-spines", "sl6-lemon-shark-matched-dorsal-fins",
                    "sl6-sea-butterfly-clear-shell", "sl6-blue-dragon-sea-slug-cerata",
                    "sl6-golden-jellyfish-frilled-arms", "sl6-red-lipped-batfish-on-sand",
                    "sl6-black-coral-white-polyps", "sl6-armored-deep-sea-shrimp", "sl7-porpita-blue-button-colony",
                    "sl7-clingfish-ventral-suction-disc", "sl7-sea-violet-two-siphons",
                    "sl7-heart-urchin-five-petals", "sl7-sea-cucumber-feeding-fans", "sea-slug", "sea-horseshoe-crab",
                    "sl4-blue-ringed-octopus-spots", "se5-purple-sea-pen-stalk", "se5-many-armed-sun-star",
                    "sea-seahorse", "sea-clam", "se5-ruby-seadragon-tail", "sea-pufferfish", "sea-manatee",
                    "sea-octopus", "sea-walrus", "sea-dolphin", "sea-turtle", "sea-iridescent-comb-jelly",
                    "sea-anglerfish", "sea-swordfish", "sea-whale", "sea-otter", "sea-anemone", "sea-shark",
                    "sea-hermit-crab", "sea-stingray", "sea-moray-eel", "sea-lobster", "sea-squid" };

        /// <summary>The Space theme's levels, the plainest first.</summary>
        public static readonly string[] SpaceIds =
            new[] { "space-shooting-star", "sp3-brown-dwarf-cloud-bands", "sp4-barred-spiral-galaxy",
                    "sp5-euv-solar-coronal-hole", "sp5-galaxy-cluster-hot-gas-bubbles", "sp6-hh30-edge-on-disk-jets",
                    "sp7-bok-globule-silhouette", "space-comet", "space-asteroid", "space-binary-star",
                    "space-ring-nebula-shell", "space-spiral-galaxy-pair", "space-binary-asteroid",
                    "space-galactic-arm-gaps", "space-double-shadow-transit", "space-wolf-rayet-wind-bubble",
                    "space-white-dwarf-cooling-track", "space-supernova-shock-shell", "space-tidal-tail-galaxy",
                    "space-edge-on-dust-lane", "space-galaxy-cluster-filaments", "space-hr-main-sequence",
                    "sp3-globular-tidal-stream", "sp3-oblate-fast-rotator", "sp3-starspot-rotation",
                    "sp3-herbig-haro-knots", "sp3-x-shaped-radio-lobes", "sp3-solar-granulation",
                    "sp4-chromospheric-prominence", "sp4-eclipsing-binary-light-curve", "sp4-kilonova-ejecta-layers",
                    "sp4-crab-nebula-filaments", "sp4-sunspot-penumbra", "sp4-microwave-temperature-map",
                    "sp5-omega-centauri-cluster", "sp5-bok-globule-silhouette", "sp5-microlensing-single-peak",
                    "sp5-small-magellanic-cloud", "sp5-dust-disk-two-wavelengths", "sp6-hubble-tuning-fork",
                    "sp6-pulsar-planet-timing-shift", "sp6-hr-sun-main-sequence", "sp6-galaxy-cluster-jet-cavities",
                    "sp7-vela-pulsar-arcs-jet", "sp7-v838-light-echo", "sp7-einstein-cross-four-images",
                    "sp7-sn1006-opposing-shells", "sp7-cats-eye-outer-rings", "sp7-sagittarius-a-asymmetric-ring",
                    "sp7-m82-red-outflows", "space-rocket", "space-black-hole", "space-star-formation-ring",
                    "space-interstellar-dust-pillars", "sp3-magnetar-field-arcs",
                    "sp3-interstellar-absorption-spectrum", "sp3-cats-eye-shells", "sp4-lyman-alpha-forest",
                    "sp4-asteroid-occultation-chords", "sp5-ngc7009-saturn-nebula-knots",
                    "sp5-xray-binary-accretion-stream", "sp5-pulsar-observer-beam", "sp6-mira-red-giant-tail",
                    "sp6-stellar-parallax-two-viewpoints", "sp6-white-dwarf-hot-cold-disk",
                    "sp6-local-group-galaxy-depth", "sp7-kemble-cascade-cluster", "sp7-brown-dwarf-cloud-band",
                    "space-ufo", "space-solar-eclipse", "sp4-cepheid-asymmetric-curve", "sp6-cartwheel-galaxy-spokes",
                    "space-satellite", "space-nebula", "space-alien", "space-pulsar", "space-telescope",
                    "space-supernova", "space-protoplanetary-disk-gaps", "space-wormhole", "space-star-cluster",
                    "space-gravitational-lens", "space-polar-orbits", "space-astronaut", "space-helmet",
                    "space-radio-telescope", "space-interstellar-bow-shock", "space-rover", "space-exoplanet",
                    "space-shuttle", "space-moon-base", "space-protostar-bipolar-outflow", "space-station",
                    "space-galaxy" };

        /// <summary>The Fruits theme's own levels in their pack's order: the first ten, the plainest first, then the twelve added later, the plainest first, then the strawberry that took the place of cube-hunt's, then the ten from LevelsToBeAdded (the theme plays all of them by difficulty, the strawberry first; Watermelon, cube-hunt's, closes it).</summary>
        public static readonly string[] FruitIds =
            new[] { "apple", "cherry", "lemon", "orange", "pear", "banana", "peach", "kiwi", "grapes",
                "pineapple", "pomegranate", "grapefruit", "papaya", "raspberry", "persimmon", "dragon-fruit",
                "blackberry", "lychee", "plum", "fig", "passion-fruit", "apricot", "strawberry", "starfruit",
                "quince", "loquat", "gooseberry", "redcurrant", "rambutan", "mangosteen", "cherimoya", "tamarind",
                "salak" }
                .Select(s => "fruit-" + s)
                .Concat(new[] { "fruit-black-mulberry", "fruit-cornelian-cherry", "fruit-indian-jujube",
                    "fruit-rosehip-branch", "fruit-kumquat", "fruit-jackfruit-wedge", "fruit-buddhas-hand-citron",
                    "fruit-feijoa-section", "fruit-black-sapote", "fruit-marula", "fr3-pepino-cut",
                    "fr3-longan-dark-seed", "fr3-mamey-sapote", "fr3-jabuticaba-tree", "fr3-gac-spiny-cut",
                    "fr3-rose-apple", "fr3-cupuacu-split", "fr3-noni-pebbled-skin", "fr3-arbutus-cluster",
                    "fr3-goldenberry-husk", "fr4-santol-white-segments", "fr4-safou-green-rim",
                    "fr4-sapodilla-glossy-seeds", "fr4-bilimbi-ridged-star-cut", "fr4-pawpaw-dark-seeds",
                    "fr4-bacuri-thick-shell", "fr4-pitomba-cracking-shell", "fr4-acai-berry-branch",
                    "fr4-breadfruit-long-core", "fr4-tamarillo-seed-chambers", "fr5-kiwano-horned-jelly",
                    "fr5-blue-sausage-pods", "fr5-split-akebia-pod", "fr5-red-aronia-cluster",
                    "fr5-monstera-open-scales", "fr5-pandan-fruit-keys", "fr5-monkey-orange-sections",
                    "fr5-bergamot-bumpy-rind", "fr5-amla-six-grooves", "fr5-date-cluster-two-stages",
                    "fr6-ripe-bitter-melon-red-arils", "fr6-guabiroba-orange-seed-cluster",
                    "fr6-natal-plum-milk-line", "fr6-sea-grapes-green-to-purple", "fr6-duku-translucent-segments",
                    "fr6-white-mulberry-cluster", "fr6-mirabelle-freckled-halves", "fr6-korean-melon-white-grooves",
                    "fr6-mamey-sapote-glossy-seed", "fr6-miracle-berry-single-seed", "fr7-kepel-two-seeds",
                    "fr7-uvaia-golden-fruit", "fr7-salal-calyx-stars", "fr7-araza-seed-cluster",
                    "fr7-dried-monk-fruit-fibers", "fr7-atemoya-lobed-skin", "fr7-tamarillo-long-cut",
                    "fr7-pequi-open-shell", "fr7-white-sapote-seed", "fr7-cocona-orange-seed-chambers" }).ToArray();

        /// <summary>The Vegetables theme's levels, the plainest first.</summary>
        public static readonly string[] VegetableIds =
            new[] { "vegetable-tomato", "vegetable-okra", "vegetable-purple-sweet-potato",
                    "vegetable-purple-asparagus-tips", "vegetable-samphire", "vg3-komatsuna-bunch",
                    "vg3-striped-melothria", "ve4-mizuna-deep-toothed-leaf", "ve5-gai-lan-thick-stems",
                    "ve6-field-pea-open-pod", "ve6-jicama-crisp-white-section", "ve6-water-spinach-hollow-stems",
                    "ve6-gai-lan-flat-leaves-white-buds", "ve6-yardlong-beans-bunched-pods",
                    "ve6-bengal-eggplant-stripe-calyx", "vg7-jerusalem-artichoke-long-section",
                    "vg7-celtuce-stem-and-section", "vg7-red-chicory-two-leaves", "vg7-leaf-beet-cotyledons",
                    "vg7-scottish-kale-narrow-curled-leaves", "vegetable-carrot", "vegetable-asparagus",
                    "vegetable-kohlrabi", "vegetable-romanesco", "vegetable-swiss-chard", "vegetable-fennel-bulb",
                    "vegetable-jerusalem-artichoke", "vegetable-watercress", "vegetable-celeriac-cross-section",
                    "vegetable-turnip-greens-bunch", "vegetable-purple-yam", "vegetable-asparagus-pea",
                    "vegetable-speckled-dry-beans", "vegetable-red-endive", "vegetable-baby-bok-choy",
                    "vegetable-winter-melon-wedge", "vegetable-bamboo-shoots", "vg3-chioggia-beet-rings",
                    "vg3-luffa-fiber-window", "vg3-winged-bean-pods", "vg3-bitter-melon-scallop",
                    "vg3-black-radish-white-core", "vg3-pattypan-squash-star", "vg3-lotus-root-holes",
                    "ve4-red-stem-amaranth", "ve4-fresh-fava-bean-membranes", "ve4-chayote-flat-seed",
                    "ve4-water-chestnut-dark-rim", "ve4-spaghetti-squash-pulled-strands",
                    "ve4-leaf-scarred-wasabi-rhizome", "ve4-two-tatsoi-rosettes", "ve4-indigo-potato-yellow-core",
                    "ve4-forked-salsify-roots", "ve5-black-eyed-pea-open-pod", "ve5-daikon-longitudinal-cut",
                    "ve5-jicama-white-wedge", "ve5-roasted-piquillo-peppers", "ve5-portuguese-collard-rib",
                    "ve6-delicata-squash-longitudinal-stripes", "ve6-tatsoi-spoon-leaf-rosette",
                    "ve6-white-endive-yellow-tips", "ve6-bamboo-shoot-open-sheaths", "vg7-red-komatsuna-vein-fan",
                    "vg7-peruvian-olluco-purple-speckles", "vg7-burgundy-chard-broad-midrib",
                    "vg7-white-eggplant-green-calyx", "vegetable-potato", "vegetable-cabbage",
                    "vegetable-squash-blossom-bunch", "vg3-purple-tomatillo-husk", "ve5-radicchio-white-vein-star",
                    "ve5-round-lemon-cucumber-slice", "ve5-taro-purple-fleck-section", "vg7-root-parsley-taper",
                    "vegetable-onion", "vegetable-zucchini", "ve5-watermelon-radish-rings", "vegetable-radish",
                    "vegetable-beetroot", "vegetable-pepper", "vegetable-lettuce", "vegetable-cucumber",
                    "vegetable-cauliflower", "vegetable-brussels-sprouts", "vegetable-artichoke",
                    "vegetable-eggplant", "vegetable-celery", "vegetable-leek", "vegetable-corn",
                    "vegetable-green-beans", "vegetable-peas", "vegetable-turnip", "vegetable-broccoli",
                    "vegetable-pumpkin" };

        /// <summary>The Amusement Park theme's levels, the plainest first.</summary>
        public static readonly string[] ParkIds =
            new[] { "park-balloons", "park-log-flume", "park-illuminated-entrance-arch",
                    "am3-counter-rotating-cabins", "am5-octopus-rotating-riders", "am5-dual-rail-wave-cars",
                    "am5-tilting-balance-tiles", "am5-beanbag-return-chutes", "am5-sequenced-splash-pad",
                    "am7-train-rounded-last-car", "am7-hammer-game-three-hollows", "park-cotton-candy",
                    "park-bounce-house", "park-bottle-knockdown-booth", "park-game-token-counter",
                    "park-lake-fountain", "park-inflatable-ball-target", "park-carousel-platform-shadow",
                    "park-climbing-ladder-prize-stand", "park-striped-slide-tower", "park-night-amusement-panorama",
                    "park-duck-water-race", "park-magic-act-stage", "park-jumping-frog-ride",
                    "park-tilting-funhouse-tunnel", "park-interactive-projection-floor", "park-spiral-potato-stall",
                    "park-raised-water-channel-table", "park-multi-level-climbing-net", "am3-pedal-loop",
                    "am3-rope-pull-mini-raft", "am3-light-up-rhythm-wall", "am3-padded-jump-lanes",
                    "am3-rotating-platform-game", "am3-toy-fish-obstacle", "am3-soft-ball-basket-drop",
                    "am3-foam-pit-ring-course", "am4-cranked-planet-parade", "am4-striped-foosball-ball-window",
                    "am4-arena-light-pedals", "am4-animal-height-marker", "am4-rotary-exit-gate",
                    "am4-mechanical-fairground-organ", "am4-foam-kart-ramp", "am4-double-deck-park-cabin",
                    "am4-wire-loop-skill-game", "am5-vertical-disc-target-wall", "am5-chain-claw-soft-toys",
                    "am5-dark-water-ride-shadows", "am6-pendulum-gondola-oval-track", "am6-rotating-directions-sign",
                    "am6-chair-swing-varied-chains", "am6-train-entering-thick-station-arch",
                    "am6-observation-elevator-two-heights", "am6-carousel-horse-music-box",
                    "am6-two-adjustable-queue-gates", "am6-rotating-tunnel-walkway",
                    "am6-rising-rope-rings-and-targets", "am6-night-train-ticket-strip", "am7-gondola-summer-shutter",
                    "am7-coin-digger-square-pit", "am7-show-schedule-ticket-punch", "am7-mini-river-lock",
                    "am7-hook-wall-three-rings", "am7-carnival-balloon-cabinet", "am7-shadow-platform-tempo-sign",
                    "park-popcorn", "park-candy-apple", "am3-rotating-drum-room", "am4-mirror-infinity-tunnel",
                    "am5-bell-strength-tester", "am5-pedal-animal-carousel", "am7-family-train-tunnel-exit",
                    "park-ticket", "park-ring-toss", "park-circus-tent", "park-mini-train", "park-bumper-car",
                    "park-pendulum-ride", "park-wristband-check-stand", "park-swing-ride", "park-hall-of-mirrors",
                    "park-teacup-ride", "park-pulley-prize-cabinet", "park-fair-poster-photo-booth",
                    "park-drop-tower", "park-ticket-booth", "park-water-slide", "park-pirate-ship",
                    "park-hook-a-duck", "park-carousel", "park-sky-ride", "park-ferris-wheel", "park-roller-coaster" };

        /// <summary>
        /// The Food theme's twenty-four more: Turkey's street dishes, bakery and sweets, in their pack's order
        /// (Tools/level-art/draw_food_street.py). Published after every other level; the theme plays them by difficulty.
        /// </summary>
        public static readonly string[] MoreFoodIds =
            {
                "stuffed-mussels", "lahmacun", "kokorec", "fish-sandwich", "tantuni", "maras-ice-cream", "cig-kofte",
                "lokma", "bici-bici", "fried-mussels", "chickpea-pilaf", "liver-skewer", "acma", "meatball-sandwich",
                "cig-borek", "pisi", "tulumba", "boyoz", "patso", "sambali", "leblebi", "sira", "walnut-sucuk",
                "kunefe"
            };

        /// <summary>The Food theme's own levels in their pack's order: the first eleven, the plainest first, then the twelve added later, the plainest first, then the ten from LevelsToBeAdded (the theme plays all of them by difficulty, cube-hunt's Ice Cream among them).</summary>
        public static readonly string[] FoodIds =
            new[] { "cookie", "donut", "fries", "cupcake", "sandwich", "hot-dog", "burger", "pizza", "taco",
                "pancakes", "sushi", "cinnamon-roll", "onion-rings", "cheesecake", "brownie", "milkshake", "macaron",
                "muffin", "nachos", "kebab", "simit", "lasagna", "omelette", "baklava", "kol-boregi", "manti-bowl",
                "hummus-plate", "belgian-waffle", "cheese-ravioli", "samosa", "gyoza-fan", "marble-cake", "paella-pan" }
                .Select(s => "food-" + s)
                .Concat(new[] { "food-onigiri", "food-bibimbap-bowl", "food-imam-bayildi", "food-kumpir",
                    "food-tarhana-soup", "food-churros-cone", "food-lemon-tart", "food-tres-leches-slices",
                    "food-focaccia-tray", "food-cilbir", "fo3-creme-brulee-crust", "fo3-omurice-ketchup",
                    "fo3-shakshuka-three-eggs", "fo3-lemon-chicken-tagine", "fo3-purple-potato-causa",
                    "fo3-beet-saltibarsciai", "fo3-fish-shaped-taiyaki", "fo3-boat-shaped-khachapuri",
                    "fo3-mille-feuille-slice", "fo3-banana-leaf-nasi-lemak", "fo4-spinach-gozleme-fold",
                    "fo4-okonomiyaki-zigzag-sauce", "fo4-onion-flammkuchen-slice", "fo4-three-color-mochi-halves",
                    "fo4-purple-sticky-rice-mango", "fo4-freekeh-vegetable-ring", "fo4-idli-perforated-tray",
                    "fo4-avocado-filled-arepa", "fo4-medovik-thin-layers", "fo4-olive-khobz-cross-score",
                    "fo5-circassian-chicken", "fo5-stroopwafel-caramel-seam", "fo5-scone-jam-butter",
                    "fo5-karaage-lemon", "fo5-satay-banana-leaf-fan", "fo5-spanish-tortilla-wedge",
                    "fo5-pastilla-cinnamon-crosshatch", "fo5-tequeno-spiral-seam", "fo5-brigadeiro-paper-cups",
                    "fo5-lancashire-hotpot", "fo6-georgian-lobiani-bean-cross-section",
                    "fo6-pao-de-queijo-cracked-buns", "fo6-khao-soi-crunchy-noodles", "fo6-bobotie-egg-custard-top",
                    "fo6-oyakodon-egg-and-scallions", "fo6-pasteis-de-nata-caramel-top",
                    "fo6-msemen-open-layered-corner", "fo6-haleem-with-fried-onions-and-lemon",
                    "fo6-spanakopita-spinach-corner", "fo6-halo-halo-ube-layered-glass",
                    "fo7-ethiopian-firfir-injera", "fo7-esquites-corn-cup", "fo7-kleinur-loop-knot",
                    "fo7-stoemp-vegetable-mash", "fo7-prebranac-bean-casserole", "fo7-serabi-pancake-bowl",
                    "fo7-ondeh-ondeh-palm-sugar", "fo7-maultaschen-crimped-seams", "fo7-sukuma-wiki-greens",
                    "fo7-kroppkakor-potato-dumpling" }).Concat(MoreFoodIds).ToArray();

        /// <summary>
        /// The Animals theme's forty-eight more: birds, small mammals, a carp, insects and spiders, in their pack's order
        /// (Tools/level-art/draw_animals_more.py). Published after every other level; the theme plays them by difficulty.
        /// </summary>
        public static readonly string[] MoreAnimalIds =
            {
                "hoopoe", "rhinoceros-beetle", "seagull", "louse", "leaf-insect", "robin", "stork", "wagtail",
                "starling", "stink-bug", "magpie", "turtle-dove", "jay", "flea", "fruit-fly", "cormorant", "carp",
                "kestrel", "stick-insect", "great-tit", "mole", "finch", "hornet", "silverfish", "bedbug", "tick",
                "bee-eater", "heron", "coot", "water-strider", "earwig", "swallow", "tarantula", "jackdaw", "cicada",
                "termite", "cockchafer", "nightingale", "bumblebee", "pill-bug", "black-widow", "weasel", "marten",
                "sparrow", "aphid", "centipede", "horsefly", "wasp"
            };

        /// <summary>The Animals theme's sixteen added animals in their pack's order, the plainest first, then the ten from LevelsToBeAdded (the theme plays them among its first eight by difficulty).</summary>
        public static readonly string[] AnimalIds =
            new[] { "armadillo", "corgi", "axolotl", "meerkat", "chameleon", "platypus", "pelican", "puffin",
                    "red-panda", "lemur", "narwhal", "hummingbird", "woodpecker", "guinea-pig", "squirrel", "toucan",
                    "firefly", "dragonfly", "praying-mantis", "stag-beetle", "flying-squirrel", "wombat",
                    "sugar-glider", "echidna", "kingfisher", "shoebill" }
                .Select(s => "animal-" + s)
                .Concat(new[] { "animal-aardvark", "animal-winter-stoat", "animal-spectacled-bear", "animal-peacock",
                    "animal-striped-skunk", "animal-long-tailed-chinchilla", "animal-scarlet-ibis", "animal-sun-moth",
                    "animal-millipede", "animal-leaf-tailed-gecko", "an3-marmoset-ear-tufts", "an3-jerboa-leap",
                    "an3-star-nosed-mole", "an3-tasmanian-devil-chest-stripe", "an3-kakapo-face-disc",
                    "an3-flying-fox-wing-cape", "an3-long-eared-hedgehog", "an3-kiwi-long-bill",
                    "an3-blue-footed-booby", "an3-leaf-insect-veins", "an4-honey-badger-silver-mantle",
                    "an4-numbat-tapered-stripes", "an4-gharial-snout-bulb", "an4-secretary-bird-quills",
                    "an4-giant-anteater-sweep-tail", "an4-dik-dik-pointed-nose", "an4-spotted-quoll",
                    "an4-dormouse-branch-tail", "an4-draco-fanned-patagium", "an4-viper-dorsal-zigzag",
                    "an5-long-eared-bilby", "an5-spotted-linsang", "an5-sengi-flexible-snout", "an5-striped-tenrec",
                    "an5-hammer-headed-bat", "an5-cassowary-casque", "an5-umbrellabird-wattle",
                    "an5-aye-aye-foraging-finger", "an5-mole-cricket-shovels", "an5-bagworm-case",
                    "an6-chinese-water-deer-tusks", "an6-maned-wolf-long-legs", "an6-borneo-bearded-pig",
                    "an6-greater-kudu-body-stripes", "an6-pronghorn-forked-horns", "an6-crested-gecko-lashes",
                    "an6-bharal-blue-sheep", "an6-crested-porcupine-quills", "an6-markhor-double-spiral-horns",
                    "an6-sun-bear-bib-and-long-tongue", "an7-solenodon-long-snout", "an7-pika-hay-bundle",
                    "an7-blesbok-white-blaze", "an7-fisher-long-tail", "an7-thorny-devil-false-head",
                    "an7-silky-anteater-curled-tail", "an7-ringtail-striped-tail", "an7-kagu-striped-wing",
                    "an7-duiker-forelock", "an7-four-eyed-opossum" }).Concat(MoreAnimalIds).ToArray();

        /// <summary>The Nature theme's fifteen added sights in their pack's order, the plainest first, then the ten from LevelsToBeAdded (the theme plays them among its first nine by difficulty).</summary>
        public static readonly string[] NatureIds =
            new[] { "geyser", "glacier", "canyon", "waterfall", "iceberg", "cave", "acorn", "pinecone",
                    "cocoon", "oasis", "hot-spring", "tree-stump", "geode", "pebbles", "honeycomb", "tide-pool",
                    "basalt-columns", "sea-arch", "blue-hole", "salt-flat", "meander", "ice-cave",
                    "wind-sculpted-dunes", "coral-atoll", "hoodoo-spires" }
                .Select(s => "nature-" + s)
                .Concat(new[] { "nature-obsidian-flow", "nature-glacial-striations", "nature-avalanche-fan",
                    "nature-wave-cut-platform", "nature-limestone-pavement", "nature-petrified-wood",
                    "nature-living-root-bridge", "nature-subsidence-lake", "nature-tundra-stone-polygons",
                    "nature-inclined-shale", "na3-sandstone-tafoni", "na3-ring-moraine", "na3-sinking-stream",
                    "na3-solifluction-terraces", "na3-rock-glacier-tongue", "na3-coastal-blowhole",
                    "na3-travertine-terraces", "na3-freshwater-tufa", "na3-polygonal-mudcracks",
                    "na3-cliff-debris-cone", "na4-snow-crescent-behind-rock", "na4-dark-desert-varnish",
                    "na4-layered-lava-tube", "na4-oxbow-lake-cutoff", "na4-underwater-pillow-lavas",
                    "na4-glacial-cirque", "na4-striped-slot-canyon", "na4-sandstone-cross-beds",
                    "na4-beach-sand-cusps", "na4-raised-fossil-shore-terrace", "na5-tidal-sand-ridges",
                    "na5-fulgurite-dark-sand", "na5-sinkhole-soil-rings", "na5-tombolo-sand-link",
                    "na5-braided-river-bars", "na5-glowing-mycelium", "na5-desert-stone-pavement",
                    "na5-stalactite-stalagmite-column", "na5-medial-moraine-confluence", "na5-clay-slope-gullies",
                    "na6-yardang-tapering-ridges", "na6-karst-spring-fan", "na6-sea-stack-foam-ring",
                    "na6-esker-gravel-snake", "na6-river-rock-pothole", "na6-lagoon-flood-tide-delta",
                    "na6-weathered-corestone-colluvium", "na6-anticline-syncline-strata", "na6-ice-push-lake-ridge",
                    "na6-marsh-channel-natural-levees", "na7-alluvial-fan-three-branches",
                    "na7-sharp-arete-two-valleys", "na7-limestone-runoff-grooves", "na7-sunlit-penitentes",
                    "na7-paired-barchan-dunes", "na7-salt-pressure-ridge", "na7-pingo-split-crest",
                    "na7-lake-parallel-wave-ridges", "na7-flood-imbricated-pebbles", "na7-submerged-forest-stumps" }).ToArray();

        /// <summary>The Cars theme's sixteen added vehicles in their pack's order, the plainest first, then the ten from LevelsToBeAdded (the theme plays them among its first eight by difficulty).</summary>
        public static readonly string[] VehicleIds =
            new[] { "dune-buggy", "snowmobile", "quad-bike", "jeep", "mail-truck", "school-bus",
                    "tanker-truck", "double-decker-bus", "golf-cart", "vintage-car", "street-sweeper", "limousine",
                    "ice-cream-truck", "tow-truck", "convertible", "car-transporter", "city-microcar",
                    "classic-station-wagon", "sidecar-motorcycle", "racing-service-van", "long-nose-semi",
                    "pickup-and-trailer", "road-line-painter", "three-wheel-delivery-truck", "amphibious-car",
                    "single-cab-track-maintainer" }
                .Select(s => "vehicle-" + s)
                .Concat(new[] { "vehicle-gullwing-coupe", "vehicle-fastback-coupe",
                    "vehicle-popup-headlight-sportscar", "vehicle-targa-sportscar", "vehicle-glass-roof-ev-hatchback",
                    "vehicle-open-top-beach-van", "vehicle-ski-roof-car", "vehicle-ev-front-trunk",
                    "vehicle-glass-canopy-ceremonial-car", "vehicle-short-bed-crew-cab", "ca3-teardrop-fender-car",
                    "ca3-exposed-engine-hot-rod", "ca3-front-entry-cabin-car", "ca3-split-rear-window-coupe",
                    "ca3-camp-kitchen-car", "ca3-salt-flat-streamliner", "ca3-vintage-half-track",
                    "ca3-tandem-two-seat-car", "ca3-exoskeleton-track-car", "ca3-short-wheelbase-forward-doors",
                    "ca4-rear-spare-touring-car", "ca4-sliding-ev-battery-tray", "ca4-split-tailgate-wagon",
                    "ca4-reversible-ev-rear-seats", "ca4-rally-roof-spare-cradle", "ca4-two-way-driver-cabin",
                    "ca4-barchetta-twin-racing-screens", "ca4-low-floor-access-platform", "ca4-raised-liftback-hatch",
                    "ca4-roof-observation-bubble", "ca5-side-hinged-bonnet", "ca5-fender-mounted-spare",
                    "ca5-reverse-rake-rear-window", "ca5-pillarless-two-tone-hardtop",
                    "ca5-forward-folding-canvas-roof", "ca5-rear-seat-engine-cutaway", "ca5-exposed-side-exhausts",
                    "ca5-split-bumper-air-intakes", "ca5-horizontal-tailfins", "ca5-fender-mirror-coupe",
                    "ca6-forward-sliding-city-door", "ca6-three-piece-rear-glass", "ca6-rear-fender-skirt",
                    "ca6-rear-engine-exposed-radiator", "ca6-electric-city-car-colored-trim",
                    "ca6-hidden-headlamp-sedan-pair", "ca6-rumble-seat-open-coupe", "ca6-cutback-city-coupe-hatch",
                    "ca6-picnic-car-upright-hatch-canopy", "ca6-split-front-family-car", "ca7-opposed-wiper-sedan",
                    "ca7-hinged-quarter-glass", "ca7-folding-rear-bumper-step", "ca7-split-lamp-city-suv",
                    "ca7-spring-fuel-cover", "ca7-rear-tow-ball", "ca7-four-panel-solar-roof",
                    "ca7-camera-mirror-sedan", "ca7-opposed-rear-doors", "ca7-flush-door-handles" }).ToArray();

        /// <summary>The Boats theme's levels, the plainest first.</summary>
        public static readonly string[] BoatIds =
            new[] { "boat-canoe", "boat-polynesian-outrigger-canoe", "boat-harbor-fireboat",
                    "bo3-baltic-three-runner-yacht", "bo4-titicaca-reed-boat", "bo4-coastal-freighter-deck-cranes",
                    "bo5-north-sea-lightship", "bo5-bonito-boat-spray-pipes", "bo5-irish-currach-parallel-oars",
                    "bo6-venice-vaporetto-open-boarding", "bo6-surf-kayak-raised-bow",
                    "bo6-kerala-vallam-raised-stern", "bo6-wing-sail-catamaran-trampoline",
                    "bo7-canal-hand-towed-boat", "bo7-knarr-wide-cargo-hold", "bo7-swim-coach-boarding-ladder",
                    "bo7-survey-boat-sounding-arm", "bo7-night-fishing-boat-guide-lights",
                    "bo7-harbor-launch-round-ports", "bo7-racing-yacht-bulb-keel", "boat-rowboat", "boat-kayak",
                    "boat-hydrofoil", "boat-twin-hull-river-barge", "boat-cable-laying-ship",
                    "boat-floating-crane-vessel", "boat-three-masted-schooner", "boat-oceanographic-vessel",
                    "boat-canal-sidewheel-service-boat", "boat-sailing-trimaran", "boat-offshore-rescue-vessel",
                    "boat-seabed-dredger", "boat-bow-ramp-roro", "boat-double-ended-car-ferry", "boat-sailing-dory",
                    "boat-wing-sail-racer", "boat-high-freeboard-pilot-boat", "boat-glass-bottom-tour-boat",
                    "boat-buoy-service-vessel", "bo3-round-wicker-coracle", "bo3-nile-felucca", "bo3-inuit-umiak",
                    "bo3-log-sorting-workboat", "bo3-wave-service-catamaran", "bo3-evacuation-slide-ship",
                    "bo3-squid-fishing-lights", "bo3-harbor-litter-skimmer", "bo4-thames-sailing-barge",
                    "bo4-stern-lifeboat-fish-processor", "bo4-red-batten-junk", "bo4-self-righting-river-escort",
                    "bo4-ponton-tow-boat", "bo4-mussel-harvest-hatches", "bo4-stern-ramp-buoy-service",
                    "bo4-folding-research-raft-outriggers", "bo5-local-post-boat-cabinet", "bo5-pinisi-tiered-sails",
                    "bo5-dahabiya-open-terrace", "bo5-buoy-inspection-foldout-lab", "bo5-split-hull-hopper-barge",
                    "bo5-finnish-long-church-rowboat", "bo5-venetian-topo-low-cargo-deck",
                    "bo6-lake-kayak-sail-outrigger", "bo6-egyptian-felucca-lateen-sail",
                    "bo6-lighthouse-service-boat", "bo6-harbor-line-handling-boat", "bo6-double-scull-crossed-oars",
                    "bo6-fjord-electric-ferry", "bo7-inflatable-boat-two-chambers", "bo7-lake-boat-transom-steps",
                    "bo7-barge-stern-gate-chains", "boat-sailboat", "boat-rubber-dinghy",
                    "boat-semi-submersible-observation-boat", "bo3-black-sea-taka", "boat-jet-ski", "boat-catamaran",
                    "boat-speedboat", "boat-icebreaker", "boat-fishing-boat", "boat-lifeboat", "boat-tugboat",
                    "boat-hovercraft", "boat-aircraft-carrier", "boat-gondola", "boat-submarine", "boat-houseboat",
                    "boat-paddle-steamer", "boat-ferry", "boat-viking-longship", "boat-dragon-boat", "boat-yacht",
                    "boat-cargo-ship", "boat-cruise-ship" };

        /// <summary>The Aircraft theme's levels, the plainest first.</summary>
        public static readonly string[] AircraftIds =
            new[] { "air-paper-plane", "air-experimental-canard-aircraft", "af3-intermeshing-rotors",
                    "af3-forward-swept-wing", "af3-strut-braced-long-wing", "af3-polar-skiplane",
                    "af3-twin-boom-survey-plane", "ai4-three-surface-test-aircraft", "ai4-tailless-electric-glider",
                    "ai4-solar-cowl-research-drone", "ai4-glider-red-tow-rope", "ar5-stol-grass-landing",
                    "ar5-v-tail-touring-propeller", "ar5-dornier-do-x-tandem-engines", "ar5-glider-wing-airbrakes",
                    "af6-parasol-monoplane-open-struts", "af6-twin-boom-survey-aircraft",
                    "af6-trainer-retracted-float-profile", "af7-radial-cargo-engine-exhaust",
                    "af7-seaplane-outrigger-floats", "af7-twin-prop-short-nose", "af7-open-cockpit-training-glider",
                    "af7-inverted-gull-wing-test-plane", "af7-regional-airliner-cargo-hatch",
                    "af7-sailplane-wheel-wingtip-skids", "af7-test-aircraft-empty-mounts", "air-hot-air-balloon",
                    "air-supersonic-jet", "air-motor-glider", "air-uncrewed-cargo-wing", "air-twin-fuselage-carrier",
                    "air-scientific-observation-aircraft", "air-solar-powered-aircraft",
                    "air-stratospheric-research-balloon", "air-vertical-tail-sitter",
                    "air-tandem-rotor-heavy-helicopter", "air-amphibious-ultralight",
                    "air-three-blade-propeller-plane", "air-asymmetric-experimental-aircraft",
                    "air-round-wing-experimental-aircraft", "air-delta-wing-research-aircraft",
                    "air-pusher-propeller-sport-aircraft", "air-rear-engine-trijet", "air-nose-loading-cargo-plane",
                    "air-bubble-cockpit-observation-helicopter", "air-civil-coaxial-helicopter",
                    "af3-wingless-lifting-body", "af3-folding-wingtip-airliner", "af3-hybrid-envelope-airship",
                    "af3-ducted-prop-air-taxi", "ai4-high-wing-cargo-glider", "ai4-tandem-wing-research-aircraft",
                    "ai4-simulator-instructor-cutaway", "ai4-ground-effect-twin-fans",
                    "ai4-weather-probe-airbag-carrier", "ar5-pedal-powered-kano-cabin",
                    "ar5-upper-aft-propeller-cargo", "ar5-high-altitude-infrared-sensor",
                    "ar5-open-seat-sightseeing-biplane", "ar5-self-launch-glider-folding-prop",
                    "ar5-beluga-bulbous-freight", "af6-powered-paraglider-pilot-harness",
                    "af6-blended-wing-passenger-concept", "af6-closed-box-wing-front",
                    "af6-pusher-prop-research-plane", "af6-biplane-n-shaped-struts",
                    "af6-flying-wing-glider-winglets", "af6-three-parallel-prop-test-frame",
                    "af7-fenestron-ducted-tail-rotor", "af7-honeycomb-wing-cutaway", "air-blimp", "air-business-jet",
                    "air-annular-wing-concept", "air-glider", "air-ambulance", "af3-four-wheel-cyclocopter",
                    "air-biplane", "air-gyrocopter", "air-propeller-plane", "air-paraglider", "air-seaplane",
                    "air-tiltrotor", "air-hang-glider", "air-crop-duster", "air-helicopter", "air-stunt-plane",
                    "air-water-bomber", "air-drone", "air-control-tower", "air-fighter-jet",
                    "ai4-tethered-observation-balloon", "air-airport", "air-cargo-plane", "air-airliner" };

        /// <summary>The Land Vehicles theme's levels, the plainest first.</summary>
        public static readonly string[] LandIds =
            new[] { "land-skateboard", "lv4-orchard-four-trailer-train", "lv7-electric-trike-basket",
                    "lv7-pallet-jack-front-rollers", "lv7-split-roof-mine-wagon", "lv7-bike-trailer-twin-joint",
                    "land-bicycle", "land-minivan", "land-cargo-tricycle", "land-hand-pump-rail-draisine",
                    "land-tracked-runway-maintenance-vehicle", "land-desert-tour-bus",
                    "land-shuttered-cargo-motorcycle", "land-double-deck-commuter-train",
                    "land-side-opening-exhibition-vehicle", "land-street-kiosk-trailer", "land-sewer-inspection-van",
                    "land-city-trolleybus", "land-miniature-garden-train", "land-maglev-train",
                    "land-bicycle-pet-trailer", "land-electric-street-shuttle-pod", "land-rail-snow-broom",
                    "land-multi-axle-heavy-hauler", "lv3-suspended-monorail", "lv3-rubber-tired-tour-train",
                    "lv3-low-mine-locomotive", "lv3-two-wheel-recumbent-bicycle", "lv3-rail-switch-work-train",
                    "lv3-sideways-rollator-concept", "lv3-greenhouse-low-harvester", "lv3-beehive-transport-trailer",
                    "lv3-dog-sled-ski-trailer", "lv4-covered-historic-handcart", "lv4-penny-farthing-front-wheel",
                    "lv4-rack-rail-mountain-engine", "lv4-rail-survey-turntable", "lv4-amphibious-bus-landing",
                    "lv4-electric-park-maintenance-trike", "lv4-asymmetric-funicular-service-cabin",
                    "lv4-tracked-nursery-pipe-cart", "lv5-historic-streetcar-turntable", "lv5-hi-rail-service-truck",
                    "lv5-articulated-tracked-forest-carrier", "lv5-balloon-tire-coast-survey",
                    "lv5-recumbent-tadpole-trike", "lv5-panoramic-valley-coach", "lv5-rural-train-folded-step-access",
                    "lv5-hill-handcart-brake-shoes", "lv5-vineyard-straddle-harvester",
                    "lv5-rubber-guided-tunnel-service-vehicle", "lv6-snowplow-v-blade-front",
                    "lv6-hi-rail-pickup-wheel-modes", "lv6-forest-forwarder-articulated-grapple",
                    "lv6-six-wheel-amphibious-atv", "lv6-rack-railway-center-gear",
                    "lv6-accessible-shuttle-side-ramp", "lv6-vineyard-straddle-harvester",
                    "lv7-rail-inspection-measurement-arm", "lv7-path-sweeper-brush-fender",
                    "lv7-glass-delivery-truck-a-frame", "lv7-camp-shuttle-folding-steps",
                    "lv7-curb-maintenance-fork-carrier", "land-motorcycle", "land-armored-truck",
                    "land-articulated-city-bus", "land-rubber-tyred-metro", "lv4-dual-wheel-street-service",
                    "lv6-warehouse-order-picker-mast", "lv6-rubber-tired-tram-center-guide",
                    "lv7-snow-survey-tracked-carrier", "land-go-kart", "land-unicycle", "lv3-tunnel-wall-washer",
                    "land-delivery-van", "land-cable-car", "land-ambulance", "land-tandem-bicycle", "land-police-car",
                    "land-snowplow", "land-travel-trailer", "land-horse-carriage", "land-subway-train",
                    "lv6-orchard-fruit-crate-train", "land-camper-van", "land-rickshaw", "land-funicular",
                    "land-garbage-truck", "land-food-truck", "land-freight-train", "land-monster-truck", "land-tram",
                    "land-steam-train", "land-mobile-library" };

        /// <summary>The Instruments theme's levels, the plainest first.</summary>
        public static readonly string[] InstrumentIds =
            new[] { "music-triangle", "music-oud", "music-alphorn-wooden-stand", "in3-low-bass-clarinet",
                    "in3-theremin-antennas", "in4-rebab-hide-soundboard", "in4-seated-wooden-cajon",
                    "in5-jaw-harp-vibrating-reed", "in5-serpent-wind-instrument",
                    "in6-bansuri-wraps-and-finger-holes", "in6-ghatam-clay-pot-and-hands",
                    "in6-japanese-sho-bamboo-pipes", "in7-ciaramella-flared-bell", "in7-bass-clarinet-crooked-neck",
                    "in7-cabasa-chain-rings", "in7-drum-brush-wire-fan", "music-maracas", "music-harmonica",
                    "music-kalimba", "music-ocarina", "music-baglama", "music-ney", "music-qanun", "music-kemence",
                    "music-steelpan", "music-hurdy-gurdy", "music-glass-harmonica", "music-double-reed-duduk",
                    "music-bandoneon", "music-balafon", "music-hang-drum", "music-bodhran", "music-erhu",
                    "music-nyckelharpa", "music-vibraphone", "in3-dizi-membrane-window", "in3-seated-pedal-harmonium",
                    "in3-berimbau-gourd", "in3-sousaphone-wrap", "in3-teponaztli-dual-tongue", "in3-copper-timpani",
                    "in4-andean-siku-two-rows", "in4-theorbo-extended-bass-strings", "in4-trapezoid-santur-mallets",
                    "in4-long-didgeridoo", "in4-gourd-kora-string-fans", "in4-taiko-two-large-sticks",
                    "in4-jouhikko-bowed-frame", "in4-cuica-friction-drum", "in5-tibetan-singing-bowl",
                    "in5-angklung-bamboo-frame", "in5-korean-moktak-slot", "in5-shekere-beaded-gourd",
                    "in5-japanese-koto-strings", "in5-strapped-musical-spoons", "in5-bowed-saw-curved-steel",
                    "in5-indian-ghatam-clay-pot", "in6-estonian-kannel-fan-strings",
                    "in6-bendir-front-back-buzz-strings", "in6-bombo-leguero-v-lacing",
                    "in6-didgeridoo-flared-wood-bell", "in6-alphorn-curved-alpine-bell", "in6-kendang-two-drum-heads",
                    "in6-peruvian-cajon-panel-sound-hole", "in7-shankobyz-oval-frame",
                    "in7-bordonua-five-string-pairs", "in7-wood-block-slit-mallet", "in7-haegeum-two-strings-bow",
                    "in7-pipa-pear-body-and-pegs", "in7-tambourine-brass-jingle-cross-section", "music-tambourine",
                    "music-french-horn", "in3-sheng-mouth-organ", "in3-morin-khuur", "music-drum", "music-cymbals",
                    "music-trumpet", "music-clarinet", "music-sitar", "music-xylophone", "music-tuba", "music-guitar",
                    "music-ukulele", "music-oboe", "music-violin", "music-cello", "music-double-bass",
                    "music-bongo-drums", "music-saxophone", "music-bagpipes", "music-harp", "music-pipe-organ",
                    "music-accordion", "music-piano" };

        /// <summary>The Sports theme's levels, the plainest first.</summary>
        public static readonly string[] SportIds =
            new[] { "sport-dumbbell", "sport-curling-house", "sport-rugby-posts", "sport-jumping-hurdles",
                    "sport-balance-board-course", "sport-cross-country-ski-turn", "st3-speed-skate-crossover",
                    "st3-wall-to-wall-parkour", "st3-kayak-slalom-gates", "st3-sailing-race-buoys",
                    "st3-squash-front-target", "st3-banked-ice-luge", "so4-wheelchair-basketball-tracks",
                    "sr5-rhythmic-ribbon-spiral", "sr5-rugby-wheelchair-hubguard", "sr5-downhill-bike-wooden-berm",
                    "sr5-bandy-ball-and-crossed-sticks", "st6-jai-alai-cesta-bounce-wall",
                    "st6-ski-relay-exchange-gate", "st6-teqball-curved-table", "st7-curling-delivery-slide",
                    "st7-rowing-overhead-opposed-oars", "st7-sailing-slalom-wake", "st7-figure-skating-blade-guards",
                    "sport-soccer-ball", "sport-archery-target-range", "sport-fencing-piste",
                    "sport-rowing-race-lane", "sport-cricket-wickets", "sport-baseball-diamond",
                    "sport-badminton-doubles-court", "sport-rhythmic-gymnastics-disc-podium",
                    "sport-disc-golf-basket", "sport-bocce-lanes", "sport-field-hockey-circle",
                    "sport-competition-trampoline", "sport-handball-goal-area", "st3-lifting-colored-plates",
                    "st3-air-hockey-perforations", "st3-six-pocket-billiards", "so4-futsal-three-target-zones",
                    "so4-floorball-goal-perforated-ball", "so4-speed-climbing-wall-two-lanes",
                    "so4-paddleboard-grip-foot-zones", "so4-dartboard-triple-ring-sectors", "so4-unicycle-cone-lane",
                    "so4-double-dutch-ropes", "so4-pickleball-serve-grid", "sr5-discus-throw-sector",
                    "sr5-high-jump-color-mat", "sr5-pole-vault-bent-pole", "sr5-goalball-tactile-court",
                    "sr5-netball-hoop-semicircle", "sr5-roller-derby-track-helmets", "st6-futnet-two-ball-arcs",
                    "st6-orienteering-control-routes", "st6-bocce-pallino-and-three-balls",
                    "st6-high-jump-side-approach", "st7-track-cycling-banked-line", "st7-football-corner-pass",
                    "st7-sepak-takraw-rattan-and-net", "st7-wooden-skittles-heavy-ball",
                    "st7-disc-golf-basket-yellow-disc", "st7-badminton-racket-and-shuttle", "sport-basketball",
                    "sport-rugby-ball", "sport-climbing-wall", "sport-figure-skating-ice-patterns",
                    "st3-artistic-swim-circle", "so4-gymnastics-rings-straps", "st6-korfball-netless-basket",
                    "st6-speed-skating-crossover-zone", "st6-table-tennis-diagonal-short-serve", "sport-shuttlecock",
                    "sport-baseball", "sport-tennis", "sport-ping-pong", "sport-table-tennis", "sport-cricket-bat",
                    "sport-cycle-velodrome", "sport-golf", "sport-surfboard", "sport-tennis-court", "sport-bowling",
                    "sport-archery-target", "sport-soccer-goal", "sport-boxing-glove", "sport-basketball-hoop",
                    "sport-hockey", "sport-roller-skate", "sport-soccer-field", "sport-beach-volleyball",
                    "sport-swimming-pool", "sport-ski-slope" };

        /// <summary>The New Year theme's levels, the plainest first.</summary>
        public static readonly string[] NewYearIds =
            new[] { "newyear-bauble", "newyear-new-year-concert-balconies", "newyear-kadomatsu-decoration",
                    "ny3-pomegranate-breaking-custom", "ny4-midnight-harbor-light-boats", "ny4-first-ski-tracks",
                    "ny4-telescope-two-date-stamps", "ny4-snow-signs-shadow-installation",
                    "ny5-new-year-suspension-bridge-lights", "ny6-rooftop-shadow-numerals",
                    "ny6-painted-cardboard-stars-garland", "ny7-winter-bird-feeder-rings",
                    "ny7-neighbor-greeting-scroll-rings", "ny7-tinsel-and-empty-photo-clips", "newyear-candy-cane",
                    "newyear-calendar-page", "newyear-paper-snowflake-chain", "newyear-new-year-market-stall",
                    "newyear-snowy-window-lights", "newyear-cookie-cutter-collection",
                    "newyear-year-end-calendar-turn", "newyear-ice-rink-clock", "newyear-rooftop-string-lights",
                    "newyear-twelve-grapes-plate", "newyear-popup-new-year-card", "newyear-street-new-year-numerals",
                    "newyear-light-parade-on-ice", "newyear-silent-lantern-procession", "ny3-vasilopita-coin-slice",
                    "ny3-mochitsuki-mortar", "ny3-year-memory-jar", "ny3-new-year-door-knock-puppets",
                    "ny3-post-party-stage-shelf", "ny4-japanese-new-year-tako", "ny4-korean-yut-game-board",
                    "ny4-lunar-red-envelopes-knot", "ny4-nowruz-wheat-eggs", "ny4-lantern-rotating-horse-shadow",
                    "ny4-desktop-month-year-rings", "ny5-new-year-sealed-letter-box", "ny5-kagami-mochi-mandarin",
                    "ny5-georgian-chichilaki-shavings", "ny5-catalan-nassos-parade-puppet",
                    "ny5-first-walk-trail-ribbon", "ny5-midnight-paper-sorting-cart",
                    "ny5-rosh-hashanah-apples-honey", "ny5-songkran-silver-flower-water-bowl",
                    "ny6-new-year-time-capsule-letter", "ny6-snow-bridge-three-lanterns",
                    "ny6-first-breakfast-three-tea-glasses", "ny6-handmade-wooden-ornaments-on-tree",
                    "ny6-midnight-drawer-wish-papers", "ny6-city-lantern-asymmetric-year-halo",
                    "ny6-rooftop-new-year-bell-rings", "ny7-new-year-paper-wish-boat", "ny7-sliding-new-year-digits",
                    "ny7-bus-stop-mittens-and-star", "ny7-gold-stars-on-balcony-glass",
                    "ny7-lunar-new-year-couplet-door", "ny7-midnight-three-paper-spirals", "newyear-gift",
                    "newyear-hot-cocoa", "newyear-snowy-village", "newyear-midnight-confetti-scene",
                    "ny3-new-year-sunrise-binoculars", "ny3-first-new-year-breads", "ny6-countdown-fogged-glass",
                    "newyear-bell", "newyear-ice-skates", "newyear-new-year-postage-stamp",
                    "ny3-hogmanay-first-foot-gift", "ny7-snow-track-window-greeting-card", "newyear-santa-hat",
                    "newyear-mistletoe", "newyear-lighted-door-wreath", "newyear-stocking", "newyear-party-horn",
                    "ny5-lunar-new-year-eight-sweets", "newyear-gingerbread", "newyear-ice-castle",
                    "newyear-new-year-wish-wall", "newyear-wreath", "ny3-midnight-silent-signs", "newyear-snowman",
                    "newyear-paper-lantern", "newyear-cozy-winter-picnic", "newyear-woolly-scarf", "newyear-confetti",
                    "newyear-reindeer", "newyear-countdown-clock", "newyear-sleigh", "newyear-garland",
                    "newyear-tree", "newyear-fireworks" };

        /// <summary>The Halloween theme's levels, the plainest first.</summary>
        public static readonly string[] HalloweenIds =
            new[] { "halloween-candy", "halloween-bat-corridor", "halloween-black-cat-stair-shadow",
                    "halloween-caped-paper-puppet", "ha4-oversized-costume-feet", "ha4-glow-skeleton-gloves",
                    "ha4-orange-monster-tracks-in-fog", "ha5-paper-werewolf-stair-shadow",
                    "ha6-leaf-lantern-fringed-shadow", "ha6-cardboard-hands-stair-rail",
                    "ha6-overturned-costume-basket-striped-socks", "ha7-candle-tray-skeleton-hand",
                    "ha7-puppet-rods-long-finger-shadow", "ha7-incense-key-ring", "halloween-ghost",
                    "halloween-skeleton", "halloween-pumpkin-mask-workshop", "halloween-shadowy-greenhouse",
                    "halloween-candy-corn-jar", "halloween-foggy-gate-arch", "halloween-ghost-in-the-mirror",
                    "halloween-orange-glass-lantern", "halloween-costume-shop-window", "halloween-toy-skeleton-band",
                    "halloween-witch-broom-parking-rack", "halloween-glowing-tooth-doorway",
                    "halloween-pet-costume-parade", "ha3-rubber-eye-candy-machine", "ha3-monster-costume-fitting",
                    "ha3-glow-chalk-labyrinth", "ha3-bat-wing-shadow-fan", "ha3-spider-silhouette-bubbles",
                    "ha3-creaking-false-stairs", "ha3-foam-jaw-mold", "ha3-ghost-radio-theatre",
                    "ha3-ghost-station-toy-train", "ha4-leaf-ghosts-in-jar", "ha4-caramel-apple-stall-gloss",
                    "ha4-four-frame-ghost-animation", "ha4-accordion-paper-cat-window", "ha4-skull-labeled-candy-jar",
                    "ha4-carved-turnip-lantern", "ha4-striped-sock-witch-shoe", "ha5-tombstone-candy-box-clasps",
                    "ha5-black-ribbon-candy-brooms", "ha5-cardboard-door-cloth-tongue",
                    "ha5-witch-hat-opening-to-candy-stairs", "ha5-half-mask-drawer-aligned-eyes",
                    "ha6-jar-three-hanging-paper-ghosts", "ha6-spider-puppet-cardboard-shadow",
                    "ha6-cracked-wooden-mask-orange-lining", "ha6-perforated-potato-print-cloth",
                    "ha6-spooky-story-cards-in-dark-envelopes", "ha7-goblin-wall-mask", "ha7-bat-cape-red-lining",
                    "ha7-spider-letter-slot-knocker", "ha7-chalk-footprints-into-pumpkin-paint",
                    "ha7-patched-ghost-trick-or-treat-bag", "ha7-candy-token-door-bell",
                    "ha7-witch-hat-three-wind-bands", "halloween-bat", "halloween-candy-corn",
                    "halloween-paper-hands-behind-curtain", "ha3-folded-paper-eye-shade",
                    "ha5-scarecrow-foldout-invitation", "ha5-five-green-jelly-ghosts",
                    "ha5-four-glowing-pumpkin-eyes", "ha6-broken-umbrella-bat-costume", "halloween-witch-hat",
                    "halloween-tombstone", "halloween-witchs-bookshelf", "ha5-translucent-orange-cat-buttons",
                    "ha6-cat-shadow-two-tone-paper-moon", "halloween-jack-o-lantern", "halloween-mummy",
                    "halloween-spider-pattern-curtain", "halloween-colorful-potion-labels", "halloween-spider-web",
                    "halloween-magic-potion", "halloween-glowing-door-knocker", "halloween-candle",
                    "halloween-pumpkin-patch", "halloween-vampire-cape", "halloween-raven", "halloween-cauldron",
                    "halloween-pumpkin-wall-clock", "halloween-scarecrow", "halloween-monster-mask",
                    "halloween-black-cat", "halloween-spell-book", "halloween-broomstick", "halloween-treat-bag",
                    "halloween-owl", "halloween-haunted-house" };

        /// <summary>The Zoo theme's levels, the plainest first.</summary>
        public static readonly string[] ZooIds =
            new[] { "zoo-flamingo", "zoo-cheetah", "zoo-red-crowned-crane", "zoo-african-wild-ass",
                    "zo3-patagonian-mara", "zo3-african-spoonbill", "zo3-red-legged-seriema",
                    "zo4-nile-lechwe-high-shoulder", "zo4-tamandua-vest-mark", "zo4-black-cockatoo-red-tail",
                    "zo5-andean-condor-white-ruff", "zo5-sitatunga-splayed-hooves", "zo5-black-necked-swan-family",
                    "zo5-wrybill-asymmetric-tip", "zo5-hoatzin-blue-face-crest", "zo6-arctic-fox-burrow-cool-pocket",
                    "zo7-nocturnal-house-nest-boxes", "zo7-deer-feed-passage", "zo7-penguin-ramp-windbreak",
                    "zo7-rescue-pond-hanging-baskets", "zo7-visitor-ramp-burrow", "zoo-panda", "zoo-tapir",
                    "zoo-bongo-antelope", "zoo-silverback-gorilla", "zoo-white-rhinoceros", "zoo-musk-ox",
                    "zoo-saiga-antelope", "zoo-dhole", "zoo-arctic-wolf", "zoo-fossa", "zoo-gerenuk",
                    "zoo-pygmy-hippopotamus", "zoo-pudu-short-antlers", "zoo-greater-kudu-horns",
                    "zoo-red-nosed-mandrill", "zoo-rhinoceros-hornbill", "zoo-black-white-colobus",
                    "zoo-sable-antelope", "zoo-golden-takin", "zoo-white-handed-gibbon",
                    "zo3-babirusa-upcurved-tusks", "zo3-siamang-throat-sac", "zo3-crowned-pigeon-fan",
                    "zo3-red-river-hog", "zo3-spiral-horned-addax", "zo3-prehensile-tail-binturong",
                    "zo3-pesquet-bare-faced-parrot", "zo4-hirola-white-eye-rim", "zo4-desert-monitor-tail-bands",
                    "zo4-female-eclectus-red-purple", "zo4-tayra-pale-head", "zo4-proboscis-monkey-nose",
                    "zo4-golden-lion-tamarin", "zo4-klipspringer-rock-perch", "zo5-malayan-sun-bear-chest-mark",
                    "zo5-caracal-ear-tuft-profile", "zo5-northern-bald-ibis-curved-bill",
                    "zo5-american-bison-high-shoulder", "zo5-gemsbok-face-and-straight-horns",
                    "zo6-pygmy-goat-two-ramp-platform", "zo6-jaguar-overhead-viewing-glass",
                    "zo6-rhino-mud-and-rubbing-log", "zo6-sloth-rope-and-shelter",
                    "zo6-otter-half-submerged-play-tunnel", "zo6-primate-rotating-feed-drums",
                    "zo6-crane-shallows-nesting-platform", "zo6-nocturnal-exhibit-amber-curtain",
                    "zo6-zebra-paddock-sliding-gate", "zo7-staff-double-gate-passage", "zo7-otter-glass-tunnel-dive",
                    "zo7-large-animal-shower-bay", "zo7-animal-dental-care-table",
                    "zo7-arboretum-and-animal-loop-sign", "zoo-elephant", "zoo-gazelle", "zoo-hippo", "zoo-warthog",
                    "zoo-lion", "zoo-ostrich", "zoo-monkey", "zoo-okapi", "zoo-giraffe", "zoo-komodo-dragon",
                    "zoo-hyena", "zoo-lynx", "zoo-zebra", "zoo-pangolin", "zoo-koala", "zoo-snow-leopard",
                    "zoo-kangaroo", "zoo-capybara", "zoo-crocodile", "zoo-tiger" };

        /// <summary>The Sky theme's levels, the plainest first.</summary>
        public static readonly string[] SkyIds =
            new[] { "sky-cloud", "sky-thundercloud", "sky-nacreous-clouds", "sky-twilight-rays",
                    "sky-noctilucent-clouds", "sky-blue-hour-horizon", "sky-undulating-cloud-deck", "sky-green-flash",
                    "sky-earth-shadow-dawn", "sky-milky-way-rift", "sky-airglow-bands", "sk3-mercury-at-dusk",
                    "sk3-circumzenithal-arc", "sk3-sun-pillar-gold", "sk3-diamond-dust",
                    "sk4-northern-cross-five-stars", "sk4-twilight-mountain-shadow", "sk4-thin-cloud-corona",
                    "sk4-red-sprite-cluster", "sk4-five-horizon-stars", "sk4-aircraft-shadow-clouds",
                    "sk4-lakeside-tree-shadow-times", "sk5-ice-crystal-light-pillars",
                    "sk5-parhelic-circle-horizontal-arc", "sk6-daytime-moon-through-cloud-gap",
                    "sk6-dust-band-islands-of-light", "sk6-alpenglow-on-one-summit",
                    "sk6-crossed-contrails-at-two-heights", "sk6-light-reflected-under-low-cloud",
                    "sk6-matte-blue-inland-horizon", "sk6-bootes-arcturus-kite", "sk7-morning-pillar-two-bands",
                    "sk7-red-sun-under-low-cloud", "sk7-sunset-detached-mirage", "sk7-eclipse-pink-prominence",
                    "sk7-cloud-dome-star-window", "sk7-anticrepuscular-rays", "sky-raindrop", "sky-sunbeams",
                    "sky-sun-dogs", "sky-winged-seed-shower", "sky-lunar-halo", "sky-venus-moon-crescents",
                    "sky-orion-belt", "sky-zodiacal-light", "sky-gegenschein", "sky-shadow-band-waves",
                    "sk3-flattened-moon-disc", "sk3-three-planets-equal-altitude", "sk3-circumhorizontal-arc",
                    "sk3-moonbow", "sk4-pleiades-naked-eye", "sk4-upper-tangent-arc", "sk4-sun-disc-color-dispersion",
                    "sk5-regulus-moon-occultation", "sk5-ursa-minor-around-polaris", "sk5-mars-and-blue-spica",
                    "sk5-omega-sun-mirage", "sk5-earthshine-beside-crescent", "sk5-penumbral-lunar-eclipse",
                    "sk6-city-light-dome-star-loss", "sk6-migrating-birds-across-moon",
                    "sk6-corona-borealis-stellar-arc", "sk7-summer-triangle-milky-way", "sk7-paired-satellite-trails",
                    "sky-snowflake", "sky-rain-shower", "sky-red-moonrise-horizon", "sk3-big-dipper-reflection",
                    "sk5-summer-triangle-three-stars", "sk5-cassiopeia-w-pattern", "sk7-mars-and-aldebaran",
                    "sky-crescent-moon", "sky-mackerel-sky", "sk3-brocken-glory", "sk7-circumpolar-long-exposure",
                    "sky-lightning", "sky-contrail", "sky-kite", "sky-half-moon", "sky-birds", "sky-moonrise",
                    "sky-night-sky", "sky-star-trail-arc", "sky-umbrella", "sky-lantern", "sky-sun-halo",
                    "sky-lenticular-cloud", "sky-storm-front", "sky-tornado", "sky-weather-vane",
                    "sky-double-rainbow", "sky-constellation", "sky-aurora" };

        /// <summary>The Robots theme's levels, the plainest first.</summary>
        public static readonly string[] RobotIds =
            new[] { "robot-robot-head", "robot-riveting-robot", "robot-maintenance-arm-pair", "rb3-sail-patch-pincer",
                    "rb3-spring-jumper", "rb3-magnetic-edge-climber", "rb4-joint-tracking-practice-arm",
                    "rb4-display-block-sorting-robot", "rb5-hanging-sample-tag-vacuum", "rb5-felt-arm-coffee-line",
                    "rb5-algae-sample-bottles-to-light", "rb5-tulip-observer-light",
                    "rb6-low-robot-sports-ball-basket", "rb6-book-scanner-air-page-turn",
                    "rb7-delta-package-sorting-arm", "rb7-gutter-inspection-brush-robot",
                    "rb7-seagrass-camera-crawler", "robot-wheel-bot", "robot-toy-robot", "robot-snake-robot",
                    "robot-walking-frame-robot", "robot-undersea-exploration-rover", "robot-window-cleaning-bot",
                    "robot-robot-insect-group", "robot-folding-exploration-robot", "robot-rail-camera-robot",
                    "robot-robot-chess-table", "robot-rug-fringe-straightener", "robot-seedling-placement-row-robot",
                    "robot-follower-luggage-robot", "robot-quadruped-parcel-robot", "robot-floating-surface-sampler",
                    "robot-rotating-shell-indoor-rover", "robot-gantry-fabric-inspection-robot",
                    "rb3-two-sensor-line-follower", "rb3-guarded-inventory-drone", "rb3-passive-walker-model",
                    "rb3-opening-sphere-collector", "rb3-soft-package-gripper", "rb3-canopy-image-robot",
                    "rb4-greenhouse-sample-basket-robot", "rb4-robot-foot-piano-pedal",
                    "rb4-inverted-u-seedling-rover", "rb4-soft-triangle-walking-robot",
                    "rb4-pendulum-orientation-helper", "rb4-loom-warp-fingers-robot",
                    "rb4-park-birdsong-microphone-robot", "rb5-desktop-crumb-tube-robot",
                    "rb5-rolling-cube-shifting-mass", "rb5-soft-pipe-inspection-clamp", "rb5-fabric-climber-fan-feet",
                    "rb6-shore-cleanup-basket-and-floats", "rb6-terrace-plant-scanner-uv-sensor",
                    "rb6-six-leg-field-robot-on-log", "rb6-seed-sorter-air-nozzle", "rb6-robot-hand-sewing-two-grips",
                    "rb6-laundry-robot-two-cloth-corners", "rb6-two-paper-robots-shared-aisle",
                    "rb6-stage-puppet-head-motion", "rb7-field-weeder-two-cameras", "rb7-step-climbing-delivery-bot",
                    "rb7-square-dock-two-contacts", "rb7-polygon-track-maintenance-bot",
                    "rb7-magnetic-wall-paint-inspector", "rb7-project-robot-tilted-display", "robot-vacuum-robot",
                    "robot-cat", "rb3-suspended-drawing-robot", "rb4-rubber-wheel-tile-scanner",
                    "rb5-low-shelf-charging-dock", "rb5-two-arm-curtain-helper", "rb7-three-finger-soft-gripper",
                    "robot-wind-up-robot", "robot-drone-bot", "robot-vertical-rail-library-robot", "robot-robot-dog",
                    "robot-butler", "robot-ladder-sign-install-robot", "robot-robot-arm", "robot-delivery-bot",
                    "robot-spider-bot", "robot-underwater-robot", "robot-space-robot", "robot-gardener-bot",
                    "robot-helper-bot", "robot-bird", "robot-giant-robot", "robot-chef-bot",
                    "robot-dough-cutting-kitchen-robot", "robot-band", "robot-jetpack-bot", "robot-lab", "robot-mech",
                    "robot-robot-factory" };

        /// <summary>The Dinosaurs theme's levels, the plainest first.</summary>
        public static readonly string[] DinosaurIds =
            new[] { "dino-egg", "dino-allosaurus", "dino-styracosaurus", "dino-australovenator",
                    "dino-dinosaur-bone-bed", "di3-deinocheirus-duck-bill", "di3-kentrosaurus-shoulder-spikes",
                    "di4-borealopelta-armor-and-spike", "di4-mononykus-single-claw", "di4-concavenator-back-hump",
                    "di4-sauropelta-neck-spikes", "di4-masiakasaurus-forward-teeth", "di4-baryonyx-snout-thumb-claw",
                    "di5-pelecanimimus-throat-and-crest", "di5-eustreptospondylus-small-arms",
                    "di6-vallibonavenatrix-long-snout-spines", "di6-leaellynasaura-long-flexible-tail",
                    "di6-wiehenvenator-heavy-hind-limbs", "di6-austroraptor-long-shallow-jaw",
                    "di6-miragaia-neck-plate-line", "di7-limusaurus-beak-and-heel",
                    "di7-lesothosaurus-small-forward-head", "di7-kulindadromeus-leg-tufts",
                    "di7-saichania-three-armor-rows", "di7-oryctodromeus-burrow-entrance",
                    "di7-mononykus-single-claw", "di7-lambeosaurus-hatchet-crest", "di7-sinosauropteryx-banded-tail",
                    "di7-jakapil-low-armor-plates", "dino-skull", "dino-footprint", "dino-compsognathus",
                    "dino-therizinosaurus", "dino-carnotaurus", "dino-megalosaurus", "dino-protoceratops",
                    "dino-ouranosaurus", "dino-oviraptor-nest-section", "dino-corythosaurus", "dino-amargasaurus",
                    "dino-mamenchisaurus", "dino-plateosaurus", "dino-pachyrhinosaurus", "dino-nigersaurus",
                    "dino-dinosaur-vertebrae", "di3-kosmoceratops-crown", "di3-muttaburrasaurus-nasal-profile",
                    "di3-yi-qi-membrane-wings", "di3-herrerasaurus-hind-legs", "di3-caudipteryx-tail-fan",
                    "di3-sinosauropteryx-feathers", "di4-yutyrannus-feathered-head", "di4-shunosaurus-tail-club",
                    "di4-udanoceratops-deep-jaw", "di4-heterodontosaurus-varied-teeth",
                    "di5-edmontosaurus-duck-bill-skin", "di5-tsintaosaurus-tubular-crest",
                    "di5-scelidosaurus-lateral-armor", "di5-beipiaosaurus-primitive-feathers",
                    "di5-chasmosaurus-frill-fenestrae", "di5-pinacosaurus-tail-club-knobs",
                    "di5-leptoceratops-hornless-frill", "di5-bajadasaurus-forward-spines",
                    "di6-stegouros-fanned-tail-plates", "di6-rugops-rough-nasal-plate",
                    "di6-mahakala-curved-claw-and-toes", "di6-suskityrannus-round-snout-small-arms",
                    "di6-minmi-low-head-osteoderms", "di7-pisanosaurus-jaw-fossil", "dino-ammonite", "dino-nest",
                    "dino-oviraptor", "dino-microraptor", "di3-dilophosaurus-twin-crests",
                    "di3-psittacosaurus-tail-bristles", "dino-stegosaurus", "dino-iguanodon", "dino-brachiosaurus",
                    "dino-diplodocus", "dino-triceratops", "dino-velociraptor", "dino-pteranodon",
                    "dino-pachycephalosaurus", "dino-parasaurolophus", "dino-archaeopteryx", "dino-t-rex",
                    "dino-plesiosaur", "dino-spinosaurus", "dino-ankylosaurus", "dino-hatchling", "dino-mosasaur",
                    "dino-fossil-dig", "dino-volcano", "dino-prehistoric-valley" };

        /// <summary>The Weather theme's levels, the plainest first.</summary>
        public static readonly string[] WeatherIds =
            new[] { "weather-sunny-day", "weather-dew-leaf", "weather-shower-front", "weather-rain-shadow",
                    "weather-temperature-inversion", "weather-steam-fog-lake", "weather-urban-heat-island",
                    "we3-ship-cloud-tracks", "we3-mountain-cap-cloud", "we3-snow-rollers", "we3-microburst-outflow",
                    "we3-frost-flowers", "we3-wind-snow-cornice", "we4-cumulus-three-growth-stages",
                    "we4-hanging-mammatus-pouches", "we4-kelvin-helmholtz-cloud-waves", "we4-arctic-cloud-streets",
                    "we4-layered-valley-fog", "we5-daytime-sea-breeze-front", "we5-lake-effect-snow-band",
                    "we5-shelf-cloud-gust-front", "we5-katabatic-valley-flow", "we5-convective-mixing-layer-height",
                    "we6-haboob-desert-dust-wall", "we6-sea-fog-advancing-inland",
                    "we6-warm-front-three-cloud-levels", "we6-stationary-coastal-rain-band",
                    "we7-ice-pellet-road-edge", "we7-shelf-cloud-leading-edge", "we7-sunlit-rain-curtain",
                    "we7-rime-on-windward-wire", "we7-mountain-cap-cloud", "we7-snow-front-opening",
                    "we7-mountain-wind-shadow", "we7-wind-scoured-snow-islands", "weather-partly-cloudy",
                    "weather-overcast", "weather-doppler-radar", "weather-cold-front-map", "weather-warm-front-map",
                    "weather-wind-direction-map", "weather-meeting-fronts", "weather-cloud-base-profile",
                    "weather-cup-anemometer", "weather-disdrometer", "weather-thermograph-drum",
                    "weather-max-min-temperature-chart", "weather-virga", "weather-mountain-snowline",
                    "weather-hailstone-layers", "we3-freezing-rain-glaze", "we3-foehn-valley-wind", "we3-dust-devil",
                    "we4-front-occlusion-map", "we4-freezing-fog-fence", "we4-raindrops-mark-dry-ground",
                    "we4-glider-thermal-gauge", "we4-forecast-model-spread", "we5-three-way-cold-pool",
                    "we5-three-level-wind-shear", "we5-tipping-bucket-rain-gauge", "we5-cyclone-eye-and-rainbands",
                    "we5-dry-air-intrusion-notch", "we6-snowfall-merging-with-cloud-base",
                    "we6-pyrocumulus-smoke-column", "we6-polar-low-cloud-spiral", "we6-sleet-layer-boundary",
                    "we6-freezing-rain-rock-glaze", "we7-minimum-maximum-markers", "weather-thermometer",
                    "weather-drizzle", "weather-stevenson-screen", "we3-isobar-ridge",
                    "we6-radar-showers-rain-bridge", "we7-hail-shaft-clear-gap", "weather-windsock", "weather-frost",
                    "weather-rain-boots", "weather-rainbow-after-rain", "weather-sleet", "weather-thunderstorm",
                    "weather-rain-gauge", "weather-balloon", "weather-hail", "weather-dust-storm", "weather-icicles",
                    "weather-windy-day", "weather-fog", "weather-station", "weather-hurricane", "weather-barometer",
                    "weather-blizzard", "weather-heat-wave", "weather-weather-map" };

        /// <summary>The Continents theme's levels, the plainest first.</summary>
        public static readonly string[] ContinentIds =
            new[] { "continent-australia", "continent-pacific-ocean", "continent-alps-to-adriatic",
                    "continent-great-lakes", "continent-mekong-delta", "continent-himalayan-arc",
                    "co4-zagros-parallel-ridges", "ct5-dover-narrow-channel", "ct6-gibraltar-europe-africa",
                    "ct7-congo-kasai-confluence", "ct7-great-basin-three-interior-drainages",
                    "ct7-bunger-hills-three-lakes", "ct7-tunisia-sicily-narrow-water",
                    "ct7-darien-isthmus-two-coasts", "continent-indian-ocean", "continent-mediterranean-sea",
                    "continent-nile-delta", "continent-andes-belt", "continent-new-zealand-islands",
                    "continent-greenland-fjords", "continent-madagascar-east-coast",
                    "continent-indonesian-archipelago", "continent-baltic-sea-coasts", "continent-red-sea-rift",
                    "continent-bay-of-bengal", "continent-gulf-of-california", "continent-yucatan-peninsula",
                    "continent-four-main-japanese-islands", "continent-caucasus-mountain-belt",
                    "continent-danube-basin", "continent-titicaca-basin", "continent-great-dividing-range",
                    "co3-horn-of-africa", "co3-hormuz-strait", "co3-bering-strait", "co3-canadian-arctic-straits",
                    "co3-patagonia-fjords", "co3-korea-east-coast", "co3-sicily-messina", "co3-congo-forest-basin",
                    "co3-papua-torres", "co3-antarctic-peninsula", "co4-gibraltar-strait", "co4-suez-passage",
                    "co4-tibesti-relief", "co4-aral-two-periods", "co4-atacama-coastal-belt",
                    "co4-marajo-amazon-mouth", "co4-rhine-delta-north-sea", "co4-betsiboka-estuary",
                    "ct5-drake-passage", "ct5-victoria-northwest-islands", "ct5-bass-strait-tasmania",
                    "ct5-managua-and-nicaragua-lakes", "ct5-maldives-atoll-chain", "ct5-great-barrier-reef-lagoon",
                    "ct5-malawi-rift-lake", "ct5-tehuantepec-isthmus", "ct6-mackenzie-delta-five-channels",
                    "ct6-western-patagonia-fjords", "ct6-oresund-saltholm-strait", "ct6-western-australia-shark-bay",
                    "ct6-amery-ice-shelf-bay", "ct6-yucatan-cuba-channel", "ct6-guiana-shield-between-basins",
                    "ct7-baltic-two-gulfs", "ct7-sao-francisco-curve", "ct7-mekong-three-delta-mouths",
                    "ct7-marlborough-sounds-inlets", "continent-antarctica", "continent-caribbean-sea",
                    "co4-california-channel-islands", "ct6-caspian-with-aral-remnants", "ct6-bab-el-mandeb-perim",
                    "ct7-kimberley-bays-and-islets", "continent-atlantic-ocean", "continent-madagascar",
                    "ct5-caspian-shallow-north-deep-south", "continent-africa", "continent-greenland",
                    "continent-iceland", "continent-south-america", "continent-pacific-islands",
                    "continent-southern-ocean", "continent-arctic-ocean", "continent-europe", "continent-scandinavia",
                    "continent-iberian-peninsula", "continent-borneo", "continent-north-america",
                    "continent-arabian-peninsula", "continent-asia", "continent-globe", "continent-world-map" };

        /// <summary>The Clocks theme's levels, the plainest first.</summary>
        public static readonly string[] ClockIds =
            new[] { "clock-wall-clock", "cl4-escapement-fork-closeup", "ck7-prayer-time-five-sectors",
                    "clock-hourglass", "clock-kitchen-timer", "clock-pendulum-mechanism",
                    "clock-twenty-four-hour-dial", "clock-moon-phase-clock", "clock-nixie-tube-clock",
                    "clock-world-time-display", "clock-rotating-disc-clock", "clock-clock-tower-bell-gears",
                    "clock-day-length-dial", "clock-astronomical-shadow-clock", "clock-color-sector-visual-timer",
                    "clock-tide-dial", "clock-mainspring-barrel-section", "clock-rotating-time-blocks",
                    "clock-three-dial-regulator", "cl3-tilted-equatorial-dial", "cl3-oil-lamp-reservoir-clock",
                    "cl3-mirrored-barber-clock", "cl3-word-matrix-clock", "cl3-quartz-fork-cutaway",
                    "cl4-hourly-color-flag-clock", "cl4-annual-calendar-scroll", "cl4-station-minute-light-ring",
                    "cl4-electric-step-seconds-coil", "cl4-experiment-wide-swing-pendulum",
                    "cl4-morning-evening-alarm-hands", "cl4-rear-winding-drive-ring",
                    "cl4-digital-sun-shade-day-ring", "ck5-radio-time-window-antenna",
                    "ck5-one-hand-quarter-hour-dial", "ck5-solar-cell-dial-ring", "ck5-three-bell-quarter-chime",
                    "ck5-vertical-moving-light-time", "ck5-atmos-clock-metal-bellows",
                    "ck5-tactile-watch-raised-dial", "ck5-solar-equation-eight-curve",
                    "ck6-gridiron-pendulum-two-metals", "ck6-two-zone-sliding-time-bars",
                    "ck6-horizontal-sundial-seasonal-shadow", "ck6-hook-escapement-two-steps",
                    "ck6-cuckoo-clock-weight-and-door", "ck6-bell-hammer-side-key",
                    "ck6-four-mode-digital-display-cube", "ck7-marine-clock-hinged-brass-cover",
                    "ck7-two-faced-winding-tab", "ck7-twin-dials-on-wall-wedge", "ck7-two-split-lap-timer",
                    "ck7-flip-alarm-snooze", "ck7-museum-master-clock-two-dials",
                    "ck7-rail-synchronous-clock-terminals", "clock-alarm-clock", "clock-candle-clock",
                    "clock-ring-dial-clock", "clock-binary-led-clock", "clock-open-seconds-chronograph",
                    "cl3-marble-clock-ramps", "cl3-rising-liquid-digits", "cl3-nocturnal-star-dial",
                    "cl3-weekday-single-hand", "cl4-world-time-city-ring", "ck5-pocket-hourglass-cycle-beads",
                    "ck5-ship-pilot-chronometer-stand", "ck6-hourglass-sand-bridge-section",
                    "ck6-ship-watch-clock-sectors", "ck6-vertical-water-clock-float", "ck7-hourglass-swivel-handle",
                    "clock-wristwatch", "clock-metronome", "cl3-chain-weight-clock",
                    "ck7-mantel-clock-escapement-window", "clock-stopwatch", "clock-water-clock",
                    "clock-half-hour-work-counter", "clock-digital-clock", "clock-flip-clock",
                    "clock-swim-split-start-clock", "clock-pocket-watch", "clock-chess-clock", "clock-mantel-clock",
                    "clock-radio", "clock-sundial", "clock-station-clock", "clock-calendar-clock",
                    "clock-cuckoo-clock", "clock-linear-strip-clock", "clock-atomic-clock", "clock-grandfather-clock",
                    "clock-astronomical-clock", "clock-clock-tower", "clock-clock-shop" };

        /// <summary>The Professions theme's levels, the plainest first.</summary>
        public static readonly string[] ProfessionIds =
            new[] { "job-chef", "job-carpenters-workbench", "job-library-bookbinding-bench",
                    "pr4-numbered-weld-samples", "pr4-zookeeper-track-sand", "pr4-costume-fitting-half-mannequin",
                    "pr5-elevator-button-test-panel", "pr5-urban-tree-diameter-tape",
                    "pr5-farrier-two-horseshoe-sizes", "pr5-roof-tile-spacing-template",
                    "pr6-sign-painter-letter-stencil", "pr7-porcelain-restorer-guide-strips", "job-doctor",
                    "job-dentist", "job-pastry-counter", "job-glassmakers-furnace", "job-potters-wheel",
                    "job-cartographers-desk", "job-naval-engineers-desk", "job-stage-lighting-console",
                    "job-watchmakers-tray", "job-museum-conservators-table", "job-apiary-comb-bench",
                    "job-cobbler-shoe-lasts", "job-urban-planning-model", "job-papermaker-fiber-screen",
                    "job-translators-bilingual-desk", "job-florists-stem-table", "job-sound-engineer-patch-panel",
                    "job-screen-printing-frame", "job-physiotherapist-balance-kit", "pr3-cheese-ripening-racks",
                    "pr3-tree-ring-sample-holder", "pr3-marked-dubbing-script", "pr3-soil-profile-colour-swatches",
                    "pr3-archaeology-string-grid", "pr3-ice-sculpture-block", "pr3-choreography-floor-arrows",
                    "pr3-wicker-chair-seat", "pr3-perfume-test-strip-fan", "pr3-metal-type-case",
                    "pr4-city-archive-envelope-table", "pr4-ceramic-glaze-test-tablets", "pr4-subtitle-two-timecodes",
                    "pr4-dressing-practice-buttons", "pr4-restoration-mortar-textures", "pr4-three-wooden-hat-blocks",
                    "pr4-sign-language-studio-framing", "pr5-clarinet-repair-leak-light", "pr5-agronomy-seed-drawer",
                    "pr5-museum-wall-type-mockup", "pr5-sign-painter-reflective-samples",
                    "pr5-voice-director-cue-screen", "pr5-pool-water-color-card", "pr6-watermark-maker-wire-mesh",
                    "pr6-upholsterer-four-tuft-buttons", "pr6-piano-tuning-pin-and-hammer",
                    "pr6-foley-footsteps-sand-gravel", "pr6-tin-embossing-wave-pattern",
                    "pr6-felt-maker-layered-roll", "pr6-shoe-last-toe-line-tape", "pr6-soil-profile-sample-tray",
                    "pr6-field-recordist-stream-windshield", "pr7-optician-lens-edge-jig",
                    "pr7-stage-door-flat-cutout", "pr7-hydrographer-map-and-clamp", "pr7-city-archivist-paper-weight",
                    "pr7-customs-three-compartment-tray", "pr7-kiln-pyrometric-cones", "pr7-costume-pattern-stack",
                    "pr7-cartographer-leveling-points", "pr7-tram-inspector-route-ring", "job-builder", "job-baker",
                    "job-police-officer", "job-electrician", "job-radio-presenter-acoustic-booth", "job-firefighter",
                    "job-plumber", "job-farmer", "job-musician", "job-painter", "job-veterinarian", "job-nurse",
                    "job-tailor", "job-mail-carrier", "job-photographer", "job-lifeguard", "job-pilot",
                    "job-carpenter", "job-teacher", "job-scientist", "job-gardener", "job-librarian" };

        /// <summary>The Energy theme's levels, the plainest first.</summary>
        public static readonly string[] EnergyIds =
            new[] { "energy-battery", "energy-thermoelectric-panel", "en4-thin-film-cell-layers",
                    "en5-offshore-tripod-foundation", "en5-oscillating-tidal-hydrofoil",
                    "en6-solar-chimney-collector-airflow", "en6-piezo-tile-electrodes",
                    "en7-wind-blade-two-pitch-angles", "energy-solar-panel", "energy-power-plug",
                    "energy-rooftop-solar-collector", "energy-parabolic-solar-trough",
                    "energy-pumped-storage-section", "energy-fuel-cell-cutaway", "energy-floating-solar-farm",
                    "energy-neighborhood-microgrid", "energy-gravity-storage-tower", "energy-vertical-axis-turbine",
                    "energy-underground-hot-water-store", "energy-molten-salt-solar-tower",
                    "energy-shoreline-oscillating-water-column", "energy-compressed-air-storage",
                    "energy-pedal-dynamo", "energy-flow-battery-tanks", "energy-regenerative-braking-display",
                    "energy-district-heating-main", "en3-solar-chimney-collector", "en3-archimedes-screw-fish-pass",
                    "en3-piezoelectric-cantilever", "en3-osmotic-membrane", "en3-wave-overtopping-basin",
                    "en3-hinged-wave-flap", "en3-deep-lake-cooling", "en3-phase-change-roof-panels",
                    "en3-lens-solar-cooker", "en4-bidirectional-meter-day-night", "en4-crossflow-heat-recovery",
                    "en4-vertical-ground-loop-pairs", "en4-low-head-weir-turbine", "en4-day-night-demand-curve",
                    "en4-facade-shading-sun-angles", "en4-funicular-counterbalanced-cars",
                    "en4-evaporative-cooling-tower", "en5-induction-generator-rotor",
                    "en5-battery-charge-vs-demand-dashboard", "en5-rock-bed-air-storage", "en5-roof-daylight-tube",
                    "en6-thermophotovoltaic-returning-radiation", "en6-reverse-electrodialysis-membranes",
                    "en6-gravitational-energy-two-heights", "en6-packed-bed-thermal-storage",
                    "en6-triboelectric-surfaces-separating", "en6-otec-warm-and-cold-intakes",
                    "en6-compressed-air-two-gauges", "en6-metro-regenerative-power-transfer",
                    "en7-thermoelectric-hot-cold-blocks", "en7-wall-thermal-bridge", "en7-trombe-wall-air-gaps",
                    "en7-micro-hydro-spiral-casing", "en7-solar-dryer-double-glazing", "en7-heat-gradient-along-rod",
                    "energy-wind-turbine", "energy-fuel-tank", "energy-heat-pump-cycle", "en3-organic-rankine-cycle",
                    "en4-campus-cogeneration-flow", "en5-single-axis-solar-tracker", "en5-stratified-water-tank",
                    "en5-visible-infrared-spectral-split", "en7-smart-meter-two-windows",
                    "en7-stratified-thermal-water-tank", "energy-oil-pump", "energy-electric-pylon",
                    "en5-linear-fresnel-receiver", "en7-production-demand-peaks", "energy-charging-station",
                    "energy-wind-farm", "energy-heat-storage-bricks", "energy-hydro-dam", "energy-electric-meter",
                    "energy-nuclear-plant", "energy-solar-farm", "energy-generator", "energy-power-bank",
                    "energy-flywheel-storage-module", "energy-geothermal", "energy-tidal-turbine",
                    "energy-transformer", "energy-wave-energy", "energy-coal-plant", "energy-water-wheel",
                    "energy-gas-station", "energy-biogas", "energy-power-grid" };

        /// <summary>The Buildings theme's levels, the plainest first.</summary>
        public static readonly string[] BuildingIds =
            new[] { "building-igloo", "bu3-lifeguard-balcony-station", "bu6-gymnasium-four-asymmetrical-porticos",
                    "bu7-canal-footbridge-watch-post", "bu7-floodplain-clinic-open-ground",
                    "bu7-ceramics-workshop-three-roofs", "building-tent", "building-bungalow",
                    "building-lantern-greenhouse", "building-market-passage", "building-canal-house",
                    "building-coastal-hangar", "building-ice-rink-dome", "building-water-tower",
                    "building-arched-bank-facade", "building-wooden-opera-house", "building-public-bath-domes",
                    "building-alpine-a-frame-shelter", "building-terraced-fish-market",
                    "building-coastal-weather-station", "building-fire-lookout-hut", "building-grain-silos",
                    "building-old-river-customs-house", "building-arcaded-bakery-building",
                    "bu3-north-light-art-studio", "bu3-aviary-colorful-bays", "bu3-mountain-rotating-observatory",
                    "bu3-earth-covered-cellar-entry", "bu3-urban-pump-station", "bu3-riding-arena-opening-facade",
                    "bu3-fruit-drying-workshop", "bu3-corner-civil-wedding-hall", "bu4-hillside-music-rehearsal-room",
                    "bu4-leaf-canopy-nursery-store", "bu4-outdoor-cinema-ticket-kiosk",
                    "bu4-striped-brick-laundromat", "bu4-olive-mill-glass-courtyard",
                    "bu4-curved-roof-greenhouse-cafe", "bu4-floating-water-gauge-house",
                    "bu4-stepped-mountain-visitor-center", "bu4-open-coastal-reading-pavilion",
                    "bu4-arched-coastal-fishing-huts", "bu5-historic-dovecote-courtyard",
                    "bu5-courtyard-windcatcher-house", "bu5-city-garden-honey-house", "bu5-pool-office-facade-clock",
                    "bu5-school-kitchen-greenhouse-rainwater", "bu5-fish-auction-arcaded-awning",
                    "bu5-hiking-shelter-between-slopes", "bu5-communal-bread-oven-house",
                    "bu5-citrus-packing-sun-window", "bu6-icelandic-turf-roof-house", "bu6-wetlands-observation-cube",
                    "bu6-stacked-neighborhood-workshop-awnings", "bu6-seafront-fan-eave-pavilion",
                    "bu6-textile-mill-red-sawtooth-roof", "bu6-student-residence-oval-courtyard",
                    "bu6-adobe-guesthouse-vent-tower", "bu6-sloped-city-greenhouse",
                    "bu6-harbor-customs-stacked-arches", "bu7-tobacco-barn-square-vents",
                    "bu7-small-observatory-slit", "bu7-laundry-two-rooflights", "bu7-corner-post-office-glass",
                    "bu7-assignment-booth-blue-eave", "bu7-paper-store-four-vents", "bu7-covered-market-four-arches",
                    "building-log-cabin", "building-barn", "building-striped-facade-city-hall",
                    "bu5-low-slit-bird-hide", "building-lighthouse", "building-apartment-block",
                    "building-library-reading-room", "building-colorful-station-facade", "bu3-dormitory-cross-stairs",
                    "building-windmill", "building-clinic", "building-round-roof-fishing-coop", "building-museum",
                    "building-greenhouse", "building-skyscraper", "building-library", "building-schoolhouse",
                    "building-thatched-cottage", "building-treehouse", "building-train-station",
                    "building-fire-station", "building-castle", "building-workshop", "building-shopping-mall",
                    "building-pagoda", "building-suspension-bridge", "building-stadium" };

        /// <summary>The Retro theme's levels, the plainest first.</summary>
        public static readonly string[] RetroIds =
            new[] { "retro-floppy-disk", "retro-folding-film-viewer", "re4-darkroom-photo-enlarger",
                    "re5-mimeograph-ink-drum", "re5-acetate-slide-glass-case", "re5-knit-row-counter",
                    "re6-paper-tape-reader-spools", "re6-modular-player-spring-cassette-lid",
                    "re7-typewriter-eraser-brush", "retro-cassette-tape", "retro-video-cassette",
                    "retro-stereo-cartridge", "retro-lever-mechanical-calculator", "retro-hand-crank-film-projector",
                    "retro-picnic-radio", "retro-pixel-watch-game", "retro-wooden-slide-rule",
                    "retro-telephone-index-box", "retro-chrome-lever-kitchen-scale", "rt3-folding-stereoscope",
                    "rt3-rolling-road-map-reader", "rt3-mechanical-desk-calendar", "rt3-side-mirror-box-camera",
                    "rt3-squeeze-flashlight", "rt3-glowing-vu-tube", "rt3-four-face-flashcube",
                    "rt3-mechanical-camera-timer", "rt3-vintage-hair-dryer-hood", "re4-one-eye-card-viewer",
                    "re4-mechanical-chain-money-counter", "re4-fuel-pump-number-drums", "re4-replaceable-typeball",
                    "re4-stereo-slide-viewer-lenses", "re4-three-color-crt-cutaway", "re4-tram-ticket-punch-nose",
                    "re4-mechanical-station-card-window", "re5-super-eight-camera-leather-case",
                    "re5-shortwave-window-accordion-antenna", "re5-pocket-tv-brightness-slider",
                    "re5-mechanical-page-number-stamp", "re5-crank-payroll-slip-printer",
                    "re5-folding-sight-pocket-compass", "re5-green-vfd-pocket-calculator",
                    "re6-moving-tape-timer-needle", "re6-green-portable-word-processor",
                    "re6-slide-viewer-transparent-frame", "re6-analog-detector-indicator-needle",
                    "re6-embossing-label-wheel", "re6-electronic-chess-move-lights", "re7-magnetic-tape-splice-block",
                    "re7-negative-holding-frame-clips", "re7-hand-crank-copy-machine", "re7-slide-projector-hood",
                    "re7-hand-stitch-counter-paper-rolls", "re7-retro-wind-up-kitchen-timer",
                    "re7-mechanical-nameplate-five-keys", "re7-vending-window-two-button-rows",
                    "re7-portable-chess-clock-plungers", "retro-lava-lamp", "retro-beeper",
                    "retro-portable-writing-tablet", "retro-vinyl-brush-and-felt-mat", "retro-pushbutton-light-meter",
                    "rt3-flexible-vinyl-single", "re4-tube-radio-channel-scale",
                    "re6-mechanical-taximeter-price-drums", "retro-rotary-phone", "retro-game-cartridge",
                    "retro-portable-cd-player", "retro-melodic-wall-doorbell", "retro-film-camera",
                    "retro-virtual-pet", "retro-pocket-handheld-console", "retro-analog-mixer",
                    "re6-pocket-dictionary-side-card", "retro-retro-tv", "retro-disco-ball",
                    "retro-fabric-wire-recorder", "retro-joystick", "retro-roller-disco", "retro-pocket-calculator",
                    "retro-phone-booth", "retro-tabletop-token-changer", "retro-typewriter", "retro-instant-camera",
                    "retro-pinball-machine", "retro-record-player", "retro-antique-coin-ticket-machine",
                    "retro-overhead-projector", "retro-boombox", "retro-slide-projector",
                    "retro-lcd-pocket-address-book", "retro-arcade-machine", "retro-jukebox" };

        /// <summary>The Spacecraft theme's levels, the plainest first.</summary>
        public static readonly string[] SpacecraftIds =
            new[] { "craft-capsule", "craft-sample-return-capsule", "craft-lunar-telescope-carrier",
                    "sc3-gaia-circular-sunshield", "sc6-slim-lunar-round-landing-pads",
                    "sc6-pioneer-venus-four-entry-probes", "sc6-huygens-titan-main-parachute",
                    "sc6-solar-orbiter-six-shield-apertures", "sc7-lunar-retroreflector-three-cells",
                    "sc7-lander-dark-laser-face", "sc7-lander-ladder-v-brace", "craft-lunar-lander",
                    "craft-space-tug", "craft-lunar-orbit-ring", "craft-deep-space-antenna-craft",
                    "craft-gas-giant-atmosphere-probe", "craft-orbital-maintenance-platform",
                    "craft-icy-moon-surface-robot", "craft-solar-probe-heat-shield", "craft-asteroid-sampling-arm",
                    "craft-orbital-fuel-depot", "craft-radar-array-earth-satellite",
                    "craft-laser-comms-deep-space-relay", "craft-winged-mars-weather-station",
                    "sc3-stardust-aerogel-panel", "sc3-juno-three-solar-arms", "sc3-separating-mission-pair",
                    "sc3-lander-periscope-camera", "sc3-deployable-membrane-antenna", "sc3-return-parafoil",
                    "sc3-tethered-satellites", "sf4-voyager-golden-record", "sf4-huygens-three-parachutes",
                    "sf4-messenger-mercury-pass", "sf4-rosetta-philae-carry", "sf4-xmm-newton-nested-mirrors",
                    "sf4-curiosity-mast-twin-lenses", "sf4-tiangong-junction-modules", "sf4-apollo-docking-nose",
                    "sc5-near-shoemaker-four-panels", "sc5-new-horizons-dish-and-rtg",
                    "sc5-solar-orbiter-heat-shield-windows", "sc5-change-four-lunar-rover-ramp",
                    "sc5-lro-side-panel-and-dish", "sc5-euclid-optical-aperture-and-shield",
                    "sc5-bepicolombo-stacked-orbiters", "sc6-juice-radar-boom-cross-arrays",
                    "sc6-lisa-pathfinder-test-masses", "sc6-tandem-x-radar-swath",
                    "sc6-landsat-eight-scanner-and-array", "sc6-hayabusa-two-ryugu-sampler",
                    "sc6-grace-fo-twin-satellite-ranging", "sc7-folded-sunshield-edge-blocks",
                    "sc7-rtg-three-radiator-fins", "sc7-magnetometer-boom", "sc7-capsule-two-flotation-bags",
                    "sc7-microprobe-slot-and-panels", "sc7-open-thermal-blanket-flap", "sc7-ion-drive-glowing-ring",
                    "craft-space-probe", "craft-space-taxi", "craft-space-telescope-mirror",
                    "craft-lunar-polar-landing-base", "craft-flower-starshade", "craft-radiator-cargo-tug",
                    "sc3-microgravity-sample-cabinet", "sc3-star-tracker-baffle", "sf4-hayabusa2-rover-carrier",
                    "sc5-pioneer-10-dish-power-booms", "sc5-soho-folded-solar-panels",
                    "sc5-deep-impact-two-science-modules", "craft-solar-sail", "craft-cargo-capsule", "craft-cubesat",
                    "craft-rotating-habitat-module", "sf4-cassini-dish-antennas", "craft-escape-pod",
                    "craft-orbital-hotel", "craft-mars-helicopter", "craft-rocket-booster", "craft-space-plane",
                    "craft-lunar-rover", "craft-ground-station", "craft-space-elevator", "craft-cargo-ship",
                    "craft-spherical-landing-balloon", "craft-ion-drive-probe", "craft-space-ark",
                    "craft-starfighter", "craft-mars-base", "craft-asteroid-miner", "craft-comet-lander",
                    "craft-launch-pad", "craft-space-dock" };

        /// <summary>The Architecture theme's levels, the plainest first.</summary>
        public static readonly string[] ArchitectureIds =
            new[] { "arch-obelisk", "arch-spire", "arch-cantilever-staircase", "arch-shell-roof",
                    "ar4-ribbed-dome-crown", "ac5-window-daylight-shelf", "ar6-stone-gargoyle-drain-outlet",
                    "ar7-dentil-cornice-course", "arch-stone-circle", "arch-watchtower", "arch-pendentive-vault",
                    "arch-flying-buttress", "arch-two-storey-arcaded-courtyard", "arch-conical-tomb-cross-section",
                    "arch-square-plan-portico", "arch-louvered-facade-module", "arch-muqarnas-niche",
                    "arch-sawtooth-beam-roof", "arch-timber-lattice-truss", "arch-perforated-brick-screen",
                    "arch-freestanding-spiral-ramp", "arch-clerestory-basilica-section", "arch-double-skin-facade",
                    "arch-inverted-foundation-arch", "arch-suspended-tensile-membrane", "ar3-pointed-arch-centering",
                    "ar3-reciprocal-timber-beams", "ar3-beam-bearing-corbel", "ar3-seismic-joint-blocks",
                    "ar3-layered-base-isolator", "ar4-radial-keystone-arch", "ar4-alternating-brick-limestone",
                    "ar4-diagonal-timber-floor", "ar4-metal-stone-shadow-joint", "ar4-cantilever-corner-window",
                    "ar4-king-post-roof-truss", "ar4-cistern-column-bases", "ar4-concealed-valley-gutter",
                    "ar4-gridshell-corner-forces", "ac5-flat-masonry-arch-voussoirs",
                    "ac5-curved-herringbone-brick-wall", "ac5-segmental-arch-unequal-piers",
                    "ac5-relieving-arch-over-flat-lintel", "ac5-corbelled-dome-courses", "ac5-open-timber-wall-tenon",
                    "ac5-octagonal-dome-squinches", "ac5-split-stair-common-landing",
                    "ac5-stone-baluster-drip-profile", "ar6-herringbone-brick-spandrel",
                    "ar6-turning-fan-stair-treads", "ar6-butterfly-roof-central-gutter", "ar6-scissor-frame-pavilion",
                    "ar6-muqarnas-porch-niche", "ar6-semicircular-apse-two-windows", "ar6-three-hinged-timber-arch",
                    "ar6-stone-arch-impost-and-jamb", "ar6-plaza-four-slopes-linear-drain",
                    "ar7-relieving-arch-wall-section", "ar7-inverted-t-courtyard-stairs",
                    "ar7-sloping-piers-roof-ribs", "ar7-rear-x-braces-two-floors", "ar7-cable-canopy-central-ring",
                    "ar7-rotating-awning-louvers", "ar7-tudor-window-arch", "ar7-pediment-two-blind-niches",
                    "ar7-pentagonal-stone-inlay", "arch-colonnade", "arch-rotunda", "arch-fluted-column-order",
                    "arch-groin-vault", "ar3-courtyard-light-well", "ar3-folded-concrete-plate-roof",
                    "ar3-rammed-earth-layers", "ar3-overlapping-roof-tile-section", "arch-step-pyramid",
                    "arch-minaret", "ar3-hyperbolic-paraboloid-roof", "arch-triumphal-arch", "arch-stone-bridge",
                    "arch-aqueduct", "arch-coffered-ceiling", "arch-stilt-house", "arch-drawbridge",
                    "arch-greek-temple", "arch-castle-keep", "arch-bell-tower", "arch-ziggurat", "arch-cave-dwelling",
                    "arch-forum-ruins", "arch-onion-domes", "arch-gothic-cathedral", "arch-glass-dome",
                    "arch-geodesic-dome", "arch-amphitheater" };

        /// <summary>The Toys theme's levels, the easiest first.</summary>
        public static readonly string[] ToyIds =
            new[] { "toy-building-blocks", "toy-hobby-horse", "toy-string-bear-puppet", "to3-push-up-toy-giraffe",
                    "to4-fizzing-bath-capsule", "to4-bouncing-beanbags-on-cloth", "to4-two-piece-wooden-flute",
                    "to4-press-open-flower-clicker", "ty5-squeeze-dinosaur-cheeks", "ty5-bead-snake-around-post",
                    "ty5-wooden-stacked-stars", "ty5-striped-paper-bird-racket-game", "ty6-push-frog-arm-cam",
                    "ty7-rubber-band-paddle-toy", "ty7-foam-stair-tower-door", "ty7-pull-string-wooden-snake",
                    "toy-spinning-top", "toy-toy-duck", "toy-balance-tower", "toy-marble-run",
                    "toy-magnetic-drawing-board", "toy-wooden-train-bridge", "toy-wooden-gliding-game",
                    "toy-rope-step-toy", "toy-overhead-ring-toss", "toy-funhouse-mirror-robot",
                    "toy-cardboard-puppet-theatre", "toy-sticky-stretch-hand", "toy-clothespin-puppet",
                    "toy-hula-hoop", "toy-button-finger-puppets", "toy-water-ring-toss", "toy-yo-yo-string-pattern",
                    "toy-mini-sandbox-digger", "toy-hopscotch-marker-and-bag", "toy-folding-caterpillar-ball",
                    "to3-foam-rocket-foot-pump", "to3-balanced-hanging-bird", "to3-rubber-helicopter-disc",
                    "to3-gear-drawing-toy", "to3-air-blown-table-football", "to3-wind-up-spider-toy",
                    "to3-ball-sorting-toy-truck", "to3-wooden-sound-activity-board", "to4-pull-string-crab-claw",
                    "to4-rotating-balance-fork", "to4-opening-water-wheel-toy", "to4-magnetic-grain-hourglass",
                    "to4-cloth-book-fruit-pockets", "ty5-magnetic-wood-ball-maze", "ty5-windup-bee-wooden-clamp",
                    "ty5-jointed-rod-dancing-puppet", "ty5-rolling-paper-flower", "ty5-sliding-pocket-color-discs",
                    "ty5-rolling-caterpillar-bell", "ty6-bath-waterwheel-three-gears", "ty6-childrens-weaving-frame",
                    "ty6-tilted-wood-balance-two-rings", "ty6-sun-reactive-dragon-eggs",
                    "ty6-toy-camera-pressable-ring", "ty6-spiral-tunnel-large-marble", "ty6-toy-weather-snow-chamber",
                    "ty6-spring-balance-ball-upper-ring", "ty6-shadow-puppet-disc-stage",
                    "ty7-marble-drum-color-window", "ty7-cloth-cube-button-sleeves", "ty7-toy-bead-piston-bench",
                    "ty7-toy-wagon-sliding-doors", "ty7-bent-wire-balance-ring", "ty7-laced-matching-pawns",
                    "ty7-cardboard-flashlight-shadow-disks", "toy-toy-drum", "toy-toy-train",
                    "to3-spring-echo-microphone", "to4-two-arrow-pattern-wheel", "toy-toy-sailboat",
                    "toy-rocking-horse", "toy-rag-doll", "toy-jack-in-the-box", "toy-marbles", "toy-pull-along-dog",
                    "toy-stacking-rings", "toy-magnifying-color-disc", "toy-wind-up-mouse", "toy-kaleidoscope",
                    "toy-toy-soldier", "toy-bouncy-ball", "toy-shape-sorter", "toy-toy-xylophone", "toy-plush-bunny",
                    "toy-dollhouse", "toy-pinwheel", "toy-puzzle-cube", "toy-sand-bucket" };

        /// <summary>The Communication theme's levels, the easiest first.</summary>
        public static readonly string[] CommunicationIds =
            new[] { "comm-tin-can-phone", "comm-underwater-signal-buoy", "cm3-pull-cord-chime",
                    "cm4-two-texture-cane-route", "cm5-silent-dance-tempo-floor", "cm5-raised-rural-mail-flag",
                    "cm6-coastal-signal-flags-two-directions", "cm6-open-palm-greeting-motion",
                    "cm7-wind-and-signal-pennants", "comm-smoke-signal", "comm-headset", "comm-morse-light-board",
                    "comm-pneumatic-mail-tube", "comm-semaphore-signal-tower", "comm-relay-station",
                    "comm-electronic-message-board", "comm-satellite-earth-station", "comm-theatre-headset-line",
                    "comm-fiber-light-signal-map", "comm-carbon-microphone-section", "comm-magneto-wall-phone",
                    "comm-lighthouse-flash-pattern", "comm-punched-telegraph-tape", "comm-conference-speaker-station",
                    "comm-portable-live-caption-display", "comm-transit-stop-announcement-speaker",
                    "cm3-rising-rail-semaphore", "cm3-bridge-speaking-tube", "cm3-printed-call-code",
                    "cm3-foldable-rescue-ground-marker", "cm3-stadium-megaphone", "cm3-lifeguard-folding-board",
                    "cm4-whispering-benches-dishes", "cm4-removable-bus-stop-card",
                    "cm4-interpretation-receiver-dial", "cm4-analog-note-drum", "cm4-underwater-hand-signal-card",
                    "cm4-exhibit-induction-loop", "cm4-tactile-and-written-park-map", "cm4-handheld-dictation-unit",
                    "cm5-rail-depot-crank-phone", "cm5-red-on-air-news-panel", "cm5-cycling-lap-color-cards",
                    "cm5-hotel-drop-shutter-indicator", "cm5-playground-speaking-tube",
                    "cm5-cinema-seat-caption-display", "cm5-roller-bus-destination-blind",
                    "cm5-accessible-two-call-buttons", "cm6-crane-cabin-hand-signal", "cm6-four-segment-call-tower",
                    "cm6-bike-courier-document-bag", "cm6-phone-patch-panel-jacks",
                    "cm6-noticeboard-photo-and-caption-clips", "cm7-wired-desk-bell-call-plate",
                    "cm7-semaphore-two-poses", "cm7-curved-speaking-tube", "cm7-sliding-message-direction-strips",
                    "cm7-apartment-entry-buzzer-names", "cm7-silent-panel-open-hand-arrow",
                    "cm7-wall-intercom-two-buttons", "cm7-answering-machine-empty-cassette-bay",
                    "cm7-wired-stage-intercom", "comm-walkie-talkie", "cm3-braille-direction-strip",
                    "cm3-vibrating-rhythm-band", "cm3-picture-choice-wheel", "cm6-video-call-speaker-and-muted-box",
                    "comm-signal-lamp", "comm-payphone", "comm-sign-language-video-screen",
                    "cm4-bilingual-queue-display", "cm6-postal-money-order-perforations",
                    "cm6-waveform-and-transcript-alignment", "comm-telegraph-key", "comm-satellite-dish",
                    "comm-radio-tower", "comm-talking-drum", "comm-wi-fi-router", "comm-message-in-a-bottle",
                    "comm-accessible-communication-tablet", "comm-cordless-phone", "comm-stage-cue-light-panel",
                    "comm-flip-phone", "comm-answering-machine", "comm-webcam", "comm-ham-radio",
                    "comm-carrier-pigeon", "comm-smartwatch", "comm-signal-flags", "comm-switchboard",
                    "comm-baby-monitor", "comm-intercom", "comm-smartphone", "comm-digital-call-panel" };

        /// <summary>The Computers theme's levels, the easiest first.</summary>
        public static readonly string[] ComputerIds =
            new[] { "pc-punch-card", "pc-flat-flex-data-cable", "pc-shortcut-key-panel", "pc-mini-computer-cluster",
                    "cp3-block-cursor-terminal", "cp4-encoder-waveform-display", "cp4-keyboard-cork-underlay",
                    "cp5-pen-display-stand-ratchet", "cp6-ram-riser-four-modules",
                    "cp7-panel-power-button-alignment-tabs", "cp7-laptop-cooling-stand-two-ducts",
                    "cp7-two-piece-ribbon-connector", "cp7-keyboard-exposed-x-switch", "cp7-magnetic-webcam-slider",
                    "pc-usb-stick", "pc-solid-state-drive", "pc-optical-disc-drive", "pc-laptop-hinge-section",
                    "pc-graphics-card-fan-array", "pc-liquid-cooling-loop", "pc-uninterruptible-power-unit",
                    "pc-modular-docking-station", "pc-rotating-eink-notepad", "pc-expansion-slots-and-case",
                    "pc-portrait-monitor-stand", "pc-stylus-charging-dock", "pc-sliding-data-center-drive-tray",
                    "pc-numbered-cable-patch-panel", "pc-modular-cpu-cooling-tower", "cp3-processor-vapor-chamber",
                    "cp3-optical-mouse-section", "cp3-haptic-pressure-zones", "cp3-curved-audio-display",
                    "cp3-dual-button-trackball", "cp3-dot-matrix-ribbon-path", "cp3-rotating-digitizer-dial",
                    "cp3-rugged-solar-field-terminal", "cp4-side-hinged-webcam-slider",
                    "cp4-film-negative-rail-scanner", "cp4-thermal-transfer-label-head",
                    "cp4-single-switch-screen-keyboard", "cp4-dual-keyboard-light-channels",
                    "cp4-paired-color-calibration-cards", "cp5-magneto-optical-disk-case",
                    "cp5-cpu-thermal-dashboard", "cp5-nvme-two-edge-lengths", "cp5-touch-shortcut-arc",
                    "cp5-proof-print-color-columns", "cp5-six-key-ring-presentation-pad",
                    "cp5-double-shot-keycap-cutaway", "cp6-mini-computer-sliding-filter",
                    "cp6-matrix-keyboard-row-column", "cp6-zoomed-cursor-three-pixels", "cp6-window-focus-route-map",
                    "cp6-offline-layout-two-text-boxes", "cp6-three-process-context-switch-timeline",
                    "cp6-rotating-optical-encoder-ring", "cp7-cad-rotating-model-axes",
                    "cp7-card-reader-open-swivel-cover", "cp7-processor-queue-three-tasks", "pc-ram-stick",
                    "pc-magnetic-tape-drive", "pc-keyboard-switch-cross-section", "pc-kvm-display-switch",
                    "cp4-video-cut-join-timeline", "cp4-power-and-ready-lamps", "cp5-desk-slide-mini-pc",
                    "cp5-underdesk-u-cable-channel", "pc-cpu-chip", "pc-vr-headset", "pc-backup-drive-tower",
                    "cp3-multi-display-controller", "cp6-under-monitor-connection-dock",
                    "cp6-memory-page-three-state-blocks", "cp7-file-tree-two-expanded-rows",
                    "cp7-pixel-run-length-strip", "pc-computer-monitor", "pc-e-reader", "pc-hard-drive",
                    "pc-server-rack", "pc-cooling-fan", "pc-power-supply", "pc-graphics-tablet", "pc-flatbed-scanner",
                    "pc-mechanical-keyboard", "pc-motherboard", "pc-computer-case", "pc-tablet-computer",
                    "pc-mainframe", "pc-graphics-card", "pc-ethernet-cable", "pc-3d-printer", "pc-network-switch",
                    "pc-all-in-one-pc" };

        /// <summary>The Kitchenware theme's levels, the easiest first.</summary>
        public static readonly string[] KitchenIds =
            new[] { "kit-rolling-pin", "kit-oven-mitt", "kw3-wavy-potato-masher", "kw3-double-hinge-nutcracker",
                    "kw3-multi-ring-egg-pan", "ki4-wavy-vegetable-strip-cutter", "ki4-fixed-handle-cheese-planer",
                    "ki4-spring-cookie-press", "ki5-crescent-ice-mold", "ki5-split-oil-vinegar-pitcher",
                    "kt6-knife-block-two-slot-depths", "kt7-coconut-cradle-wooden-mallet",
                    "kt7-folding-dish-rack-interlock", "kit-pepper-mill", "kit-kettle", "kit-manti-mold",
                    "kit-pressure-cooker", "kit-bamboo-steamer-basket", "kit-salad-spinner", "kit-citrus-zester",
                    "kit-strainer-ladle", "kit-cast-iron-grill", "kit-cake-ring-mold", "kit-fondue-set",
                    "kit-cake-icing-turntable", "kit-curved-dough-scraper", "kit-cheesecloth-strainer-frame",
                    "kit-pasta-drying-tree", "kit-olive-pitter", "kit-tea-strainer-and-rest",
                    "kit-honey-dipper-comb-tray", "kit-crepe-spreader", "kit-proofing-dough-basket",
                    "kw3-bamboo-roll-mat", "kw3-star-flower-piping-bag", "kw3-folding-steam-tray",
                    "kw3-wire-spider-skimmer", "kw3-adjustable-cake-guide", "kw3-wire-egg-slicer",
                    "ki4-notched-ceramic-teabag-hook", "ki4-multi-blade-herb-scissors",
                    "ki4-three-spout-sauce-dispenser", "ki4-one-strip-crank-peeler", "ki4-pineapple-ring-corer",
                    "ki4-ceramic-spoon-rest-groove", "ki5-ceramic-milk-saver-disc", "ki5-tambour-wood-bread-box",
                    "ki5-triangle-rice-mold-insert", "ki5-double-wire-milk-frother",
                    "ki5-wooden-sushi-chopstick-tray", "ki5-folding-mesh-toast-basket",
                    "ki5-mushroom-brush-drip-stand", "kt6-rotary-grater-cheese-ribbons",
                    "kt6-tilting-tea-carafe-two-chambers", "kt6-bottle-brush-spiral-bristles",
                    "kt6-wooden-pastry-wheel-dashed-cut", "kt6-french-press-descending-filter",
                    "kt6-recessed-scales-square-platform", "kt6-dish-rack-spoon-drip-tray",
                    "kt6-butter-box-press-wire", "kt6-thermos-double-wall-vacuum", "kt7-butter-six-groove-mold",
                    "kt7-folding-probe-thermometer", "kt7-springform-latch-and-wall", "kt7-pizza-peel-and-stone",
                    "kt7-hand-mill-knurled-ring", "kt7-tart-pan-baking-weights", "kt7-u-frame-peeler-blades",
                    "kt7-tea-drain-tray-four-slats", "kit-ladle", "kw3-melon-baller",
                    "ki4-hand-cranked-pasta-rollers", "ki5-pot-lid-spacing-clip", "kit-mortar-and-pestle",
                    "kit-whisk", "kit-wide-mouth-canning-funnel", "kit-vacuum-jar-lid", "kit-colander", "kit-spatula",
                    "kit-juicer", "kit-stand-mixer", "kit-frying-pan", "kit-egg-timer", "kit-toaster", "kit-grater",
                    "kit-saucepan", "kit-french-press", "kit-coffee-maker", "kit-waffle-iron", "kit-measuring-cups",
                    "kit-microwave", "kit-blender", "kit-cutting-board", "kit-spice-rack" };

        /// <summary>The Garden Tools theme's levels, the easiest first.</summary>
        public static readonly string[] GardenIds =
            new[] { "gdn-watering-can", "gdn-seedling-marker-board", "gdn-bamboo-trellis",
                    "gt3-double-sided-star-hoe", "gt3-shade-herb-drying-rack", "ga4-flexible-orchid-pot-clip",
                    "ga4-between-pot-water-gutter", "ga4-replaceable-cactus-grabber-tips",
                    "gd5-wheelbarrow-seedling-divider", "gd5-pruning-hook-protective-mouth", "gd5-hinged-stem-gauge",
                    "gt6-sowing-line-three-spacing-beads", "gt6-garden-nozzle-three-water-fans",
                    "gt6-orchard-notched-branch-spreader", "gt6-two-ear-seedling-ring-latch",
                    "gt7-drip-irrigation-caps-end-plug", "gt7-sloped-seed-trays-tags", "gt7-green-roof-layer-wedge",
                    "gdn-dibber", "gdn-garden-spade", "gdn-grafting-knife", "gdn-soil-sieve", "gdn-pruning-saw",
                    "gdn-raised-bed-kit", "gdn-folding-cold-frame", "gdn-shade-net-rolls",
                    "gdn-tomato-spiral-support", "gdn-seed-tape-tray", "gdn-rain-barrel-tap",
                    "gdn-soil-moisture-dial", "gdn-spiked-lawn-aerator-roller", "gdn-greenhouse-glazing-clip",
                    "gdn-seedling-carry-tray", "gdn-fruit-catching-net", "gdn-bird-bath-basin",
                    "gt3-half-moon-lawn-edger", "gt3-branch-stake-cloth-tie", "gt3-angled-pot-bracket",
                    "gt3-perforated-sapling-guards", "gt3-soft-jaw-snail-picker", "gt3-textured-seed-roller",
                    "gt3-drain-channel-saucer", "gt3-tensioned-tunnel-cover", "ga4-forked-fruit-thinner",
                    "ga4-four-prong-row-marker", "ga4-crossing-weed-grabber", "ga4-half-pipe-mulch-spreader",
                    "ga4-freestanding-greenhouse-frame", "ga4-layered-worm-compost-tray", "ga4-two-sided-glove-dryer",
                    "gd5-corner-hose-guide-roller", "gd5-grafting-tape-desk-dispenser", "gd5-rotary-seed-date-stamp",
                    "gd5-rain-gutter-strainer-tail", "gd5-four-jaw-pot-clamp", "gd5-soil-photo-color-cards",
                    "gd5-mower-bag-folding-stand", "gt6-soil-corer-layered-sample", "gt6-root-ball-fork-and-trowel",
                    "gt6-two-state-leaf-moisture-stakes", "gt6-soft-figure-eight-plant-tie",
                    "gt6-half-moon-lawn-edger", "gt6-hose-guide-stake-roller", "gt7-espalier-between-two-wires",
                    "gt7-biodegradable-seedling-root-pouch", "gt7-cold-frame-three-hinges",
                    "gt7-water-dividing-garden-stone", "gt7-greenhouse-auto-vent-arm", "gdn-trowel", "gdn-hand-fork",
                    "gdn-seedling-transplanting-spade", "gdn-leaf-basket", "gt7-t-handle-soil-auger",
                    "gt7-rectangular-leaf-net-loops", "gdn-pitchfork", "gdn-sprinkler", "gdn-garden-kneeler",
                    "gdn-rake", "gdn-scythe", "gdn-drip-hose-distributor", "gdn-hoe", "gdn-lawn-mower",
                    "gdn-hedge-trimmer", "gdn-hedge-shears", "gdn-garden-hose", "gdn-pruning-shears", "gdn-chainsaw",
                    "gdn-compost-bin", "gdn-pressure-sprayer", "gdn-bulb-planter", "gdn-wheelbarrow",
                    "gdn-leaf-blower", "gdn-seed-packet", "gdn-loppers" };

        /// <summary>The Flowers theme's levels, the easiest first.</summary>
        public static readonly string[] FlowerIds =
            new[] { "flw-daisy", "flw-carnation", "fl3-edelweiss-star-bracts", "fl3-periwinkle-pinwheel",
                    "fl4-creeping-rockrose-yellow-center", "fl4-clerodendrum-white-from-red-pocket",
                    "fl4-silk-tree-pink-stamens", "fl5-california-poppy-four-petals",
                    "fl5-yellow-erythronium-reflexed", "fl5-algerian-iris-yellow-stripe",
                    "fl6-tigridia-three-petals-speckles", "fl7-physostegia-opposite-pink-tubes",
                    "fl7-star-magnolia-white-petals", "fl7-spring-gentian-five-points",
                    "fl7-streptocarpus-striped-throat", "fl7-red-primrose-three-tiers", "flw-snowdrop",
                    "flw-calla-lily", "flw-summer-snowflake", "flw-true-lily", "flw-lily-of-the-valley",
                    "flw-freesia", "flw-crown-anemone", "flw-cosmos-flower", "flw-gerbera", "flw-camellia",
                    "flw-zinnia", "flw-fuchsia", "flw-marsh-mallow-flower", "flw-artichoke-flower",
                    "flw-almond-blossom-branch", "flw-himalayan-blue-poppy", "flw-hoya-flower-sphere",
                    "flw-firebush-flowers", "flw-primrose", "flw-king-protea", "flw-hydrangea-cluster",
                    "fl3-passionflower-purple-corona", "fl3-hanging-medinilla", "fl3-echinops-globe",
                    "fl3-star-jasmine-petal-spiral", "fl3-pomegranate-flower-profile",
                    "fl3-fritillaria-checkered-bell", "fl3-viburnum-outer-florets",
                    "fl4-tigridia-three-purple-petals", "fl4-blue-borage-dark-anthers",
                    "fl4-pink-zephyranthes-stripes", "fl4-sweet-pea-flag-petal", "fl4-four-petaled-clarkia",
                    "fl4-witch-hazel-ribbon-petals", "fl5-butterfly-pea-banner-petal",
                    "fl5-nemophila-five-purple-spots", "fl5-japanese-quince-red-cups", "fl5-ceropegia-lantern-cage",
                    "fl5-flame-lily-reflexed-red-yellow", "fl5-coral-tree-upright-raceme",
                    "fl5-dombeya-pink-hanging-globe", "fl6-snakehead-fritillary-checkered-bell",
                    "fl6-cardinal-lobelia-red-lips", "fl6-epimedium-four-spurs", "fl6-pompon-dahlia-petal-rings",
                    "fl6-osteospermum-spoon-petals", "fl6-white-calla-spathe-and-spadix",
                    "fl6-black-eyed-susan-vine-dark-center", "fl7-dierama-drooping-bells",
                    "fl7-zaluzianskya-night-white-face", "fl7-azalea-filaments-and-blotch",
                    "fl7-nerine-reflexed-petals", "fl7-mexican-orange-white-blossom", "flw-poppy", "flw-lavender",
                    "flw-sensitive-plant-flower", "fl3-callistemon-bottlebrush", "fl4-white-petaled-trillium",
                    "fl6-scabiosa-pincushion-center", "fl6-dicentra-three-bleeding-hearts", "flw-daffodil",
                    "flw-peony", "flw-magnolia", "flw-bluebell", "flw-morning-glory", "flw-water-lily", "flw-iris",
                    "flw-marigold", "flw-dandelion", "flw-lilac", "flw-bird-of-paradise", "flw-forget-me-not",
                    "flw-pansy", "flw-foxglove", "flw-dahlia", "flw-crocus", "flw-lupin", "flw-orchid" };

        /// <summary>The Plants theme's levels, the easiest first.</summary>
        public static readonly string[] PlantIds =
            new[] { "plt-monstera", "plt-aloe-vera", "plt-redwood", "plt-coffee-tree", "plt-dracaena",
                    "plt-cork-oak-bark", "pt4-kalanchoe-leaf-plantlets", "pt4-wollemi-two-flat-leaf-rows",
                    "pt5-rhaphidophora-even-splits", "pt5-purple-perilla-leaf-pair",
                    "pt6-brahmi-opposite-fleshy-leaves", "pt7-bulbophyllum-linked-pseudobulbs",
                    "pt7-selaginella-tiny-leaf-fans", "pt7-succulent-dry-leaf-skirt",
                    "pt7-cattail-dense-cylindrical-head", "pt7-ivy-clinging-aerial-roots", "plt-bamboo", "plt-ginkgo",
                    "plt-rubber-plant", "plt-prickly-pear-cactus", "plt-mint", "plt-rhubarb", "plt-sweet-potato-vine",
                    "plt-clubmoss", "plt-horsetail", "plt-birds-nest-fern", "plt-duckweed-islands",
                    "plt-string-of-pearls", "plt-red-japanese-maple", "plt-dwarf-fan-palm",
                    "plt-resurrection-plant-rosette", "plt-tillandsia-air-plant", "pt3-zebra-calathea",
                    "pt3-lithops-stone-pair", "pt3-bald-cypress-knees", "pt3-mangrove-arched-roots",
                    "pt3-segmented-holiday-cactus", "pt3-marimo-moss-balls", "pt3-purple-oxalis",
                    "pt3-shingling-dischidia", "pt3-welwitschia-two-leaves", "pt4-silver-dichondra-rolled-leaves",
                    "pt4-sundew-tentacle-droplets", "pt4-upright-cedar-cone", "pt4-juvenile-blue-eucalyptus",
                    "pt4-carob-pods-and-leaflets", "pt4-elephant-ear-radial-veins", "pt4-red-veined-fittonia",
                    "pt4-staghorn-fern-basket", "pt5-ceropegia-silver-heart-chain", "pt5-emerald-begonia-silver-dots",
                    "pt5-arrowhead-aquatic-leaves", "pt5-darmera-scalloped-umbrella",
                    "pt5-desert-rose-swollen-caudex", "pt5-japanese-umbrella-pine-whorls",
                    "pt5-marsilea-four-leaf-rosettes", "pt5-dwarf-umbrella-sedge-fans",
                    "pt6-xanthorrhoea-grass-tree-crown", "pt6-spiral-aloe-five-leaf-arms",
                    "pt6-lycopodium-creeping-stem-strobili", "pt6-huperzia-layered-leaf-tips",
                    "pt6-water-hyacinth-floating-petioles-roots", "pt6-araucaria-horizontal-branch-whorls",
                    "pt6-spanish-moss-hanging-tufts", "pt6-silk-tree-bipinnate-leaflets", "pt6-sundew-round-leaf-dew",
                    "pt7-fern-underside-sori-rows", "pt7-reed-rhizome-air-channels", "pt7-wax-myrtle-berries",
                    "pt7-trimmed-boxwood-twig", "plt-fern", "plt-pilea", "pt3-watermelon-begonia",
                    "pt7-filamentous-alga-cell-row", "plt-tumbleweed", "plt-cotton-plant", "plt-wheat",
                    "plt-pitcher-plant", "plt-oak-tree", "plt-snake-plant", "plt-weeping-willow", "plt-succulent",
                    "plt-basil", "plt-ivy", "plt-jade-plant", "plt-moss", "plt-baobab", "plt-papyrus", "plt-cattail",
                    "plt-rosemary", "plt-bonsai", "plt-spider-plant", "plt-venus-flytrap", "plt-kelp" };

        /// <summary>The Gifts theme's levels, the easiest first.</summary>
        public static readonly string[] GiftIds =
            new[] { "gft-gift-box", "gft-sealed-letter", "gft-two-tone-folding-box", "gft-clear-drawer-chocolate-set",
                    "gi3-metal-leaf-bookend", "gi3-miniature-go-pouch", "gi4-three-lid-keepsake-box",
                    "gi4-carved-stone-phone-stand", "gi5-wire-card-holder-gift", "gi5-wave-three-envelope-rack",
                    "gi5-embroidered-bike-seat-pouch", "gi6-birthday-flags-envelope", "gi6-initial-cutout-gift-box",
                    "gi7-sock-pair-notched-band", "gft-ribbon-bow", "gft-gift-tag", "gft-medal-presentation-box",
                    "gft-compartment-tea-box", "gft-wooden-toy-box-gift", "gft-seashell-pouch",
                    "gft-embroidered-pouch", "gft-group-photo-album", "gft-ceramic-gift-mug",
                    "gft-jigsaw-gift-package", "gft-bottled-keepsake-ship", "gft-embroidered-pocket-mirror",
                    "gft-self-opening-celebration-card", "gft-hand-painted-ceramic-tile",
                    "gft-ribbon-handmade-notebook", "gft-knitted-bookmark-card", "gft-seedling-gift-tube",
                    "gft-layered-scented-candles", "gi3-wire-name-ornament", "gi3-fountain-pen-ink-box",
                    "gi3-embroidered-hot-water-cover", "gi3-tulip-ceramic-soap-dish", "gi3-two-sided-portrait-gift",
                    "gi3-cassette-mixtape-gift", "gi3-pressed-leaf-frame-set", "gi4-two-sided-table-flag",
                    "gi4-magnetic-birthday-letter-blocks", "gi4-tile-pattern-candle-snuffer",
                    "gi4-needle-case-colored-thread", "gi4-five-finger-shadow-card", "gi4-moon-stitch-sleep-mask",
                    "gi5-fringed-kilim-name-charm", "gi5-ingredient-name-wooden-spoons",
                    "gi5-translucent-porcelain-portrait", "gi5-travel-keepsake-date-windows",
                    "gi5-pull-string-puppet-ticket", "gi5-green-glass-candle-case", "gi6-pull-tab-card-window",
                    "gi6-recycled-paper-ribbon-reels", "gi6-candy-wrap-pull-apart-box",
                    "gi6-pressed-flower-bookmark-case", "gi6-wall-print-tube-handle",
                    "gi6-cloth-envelope-stitched-button", "gi7-wax-paper-soap-and-leaf",
                    "gi7-confetti-envelope-paper-fan", "gi7-flip-box-three-front-compartments",
                    "gi7-kraft-bag-oval-window", "gi7-map-cut-gift-tag", "gi7-patchwork-donation-bag",
                    "gi7-pull-drawer-gift-sleeve", "gi7-three-corner-wrap-dried-flower", "gft-gift-card",
                    "gi3-stained-glass-window-gift", "gi4-porcelain-compass-route-tray",
                    "gi5-star-clasp-folded-bead-bracelet", "gi6-stone-box-three-sky-photos",
                    "gi6-music-box-seasonal-panorama", "gi7-three-flat-cords-square-seal", "gft-greeting-card",
                    "gft-locket", "gi4-turn-lens-family-photo-box", "gft-gift-bag", "gft-keychain", "gft-ring-box",
                    "gft-piggy-bank", "gft-christmas-cracker", "gft-mittens", "gft-perfume", "gft-music-box",
                    "gft-advent-calendar", "gft-party-hat", "gft-photo-frame", "gft-wrapping-paper",
                    "gft-framed-concert-ticket", "gft-jewelry-box", "gft-chocolate-box", "gft-snow-globe",
                    "gft-gift-basket", "gft-pinata", "gft-matryoshka" };

        /// <summary>The Cells theme's levels, the easiest first.</summary>
        public static readonly string[] CellIds =
            new[] { "cell-red-blood-cell", "ce6-smooth-muscle-crossed-layers", "ce7-stoma-open-guard-cell-pair",
                    "ce7-airway-epithelium-beating-cilia", "ce7-hair-cell-stereocilia-steps", "cell-muscle-cell",
                    "cell-fat-cell", "cell-root-cap", "cell-wood-vessel-section", "cell-pollen-tube",
                    "cell-leaf-mesophyll", "cell-goblet-cell", "cell-sensory-hair-cell", "cell-schwann-cell",
                    "cell-striped-algal-colony", "cell-cone-photoreceptor", "cell-melanocyte-branches",
                    "cell-enterocyte-brush-border", "cell-hepatocyte-lipid-droplets", "cell-cardiac-cell-junction",
                    "cell-sieve-tube-companion", "cell-volvox-colony", "ce3-motor-axon-terminal",
                    "ce3-micrasterias-desmid", "ce3-rod-photoreceptor", "ce3-stellate-leaf-trichome",
                    "ce3-multinucleated-myotube", "ce3-outer-root-sheath", "ce3-endothelial-lining",
                    "ce4-interlocking-podocyte-feet", "ce4-enamel-facing-ameloblasts", "ce4-megakaryocyte-platelets",
                    "ce4-carrot-chromoplast-clusters", "ce4-bamboo-thick-wall-fibers", "ce4-leaf-hydathode-droplet",
                    "ce4-squid-chromatophore-sac", "cl5-sphagnum-hyaline-cells", "cl5-radiolarian-silica-spokes",
                    "cl5-renal-mesangial-support", "cl5-pancreatic-acinar-cluster", "cl5-pericyte-around-vessel",
                    "cl5-lymph-germinal-center", "cl5-fish-gill-lamella-epithelium", "cl5-stinging-nettle-trichome",
                    "ce6-diatom-overlapping-shell-valves", "ce6-euglena-eyespot-and-flagellum",
                    "ce6-plant-storage-central-vacuole", "ce6-moss-leaf-chloroplast-mosaic",
                    "ce6-plant-plasmodesma-channel", "ce6-sensory-neuron-t-junction", "ce6-adipocyte-lipid-droplet",
                    "ce7-root-cap-shedding-cells", "ce7-erythrocytes-capillary-three-stages",
                    "ce7-erythrocyte-membrane-projections", "ce7-skeletal-muscle-striations",
                    "ce7-seed-storage-protein-bodies", "ce7-cambium-growth-two-directions", "cell-mitochondrion",
                    "cell-osteoclast", "cell-septate-fungal-hyphae", "ce3-taste-bud-cells", "ce3-pancreatic-islet",
                    "ce4-raised-pollen-exine", "ce4-ringed-amyloplast-grain", "ce4-sponge-collar-cell",
                    "cl5-coccolith-calcite-shields", "cl5-erythroblastic-island", "ce6-middle-lamella-plant-junction",
                    "ce7-lens-fibers-suture", "cell-cell-division", "cell-bone-cell", "cell-plasma-cell",
                    "ce3-branching-astrocyte", "ce6-yeast-budding-neck-and-scar", "cell-diatom",
                    "cell-onion-epidermis-vacuole", "cell-bacterium", "cell-ciliated-cell", "cell-chloroplast",
                    "cell-animal-cell", "cell-egg-cell", "cell-yeast-cell", "cell-neuron", "cell-cartilage-lacuna",
                    "cell-skin-cells", "cell-guard-cells", "cell-platelets", "cell-euglena", "cell-amoeba",
                    "cell-plant-cell", "cell-root-hair-cell", "cell-white-blood-cell", "cell-paramecium",
                    "cell-stem-cell" };

        /// <summary>The Organs theme's levels, the easiest first.</summary>
        public static readonly string[] OrganIds =
            new[] { "organ-heart", "organ-oesophagus", "or7-nasal-conchae-air-channels",
                    "or7-intestinal-villi-lymphoid-patch", "or7-patella-tapered-ligament", "or7-elbow-joint-capsule",
                    "or7-nail-root-and-lunula", "organ-brain", "organ-stomach", "organ-biliary-tree", "organ-thymus",
                    "organ-adrenal-glands", "organ-pituitary-gland", "organ-pineal-gland", "organ-salivary-glands",
                    "organ-tongue-surface", "organ-nasal-cavity-section", "organ-knee-joint-section",
                    "organ-lacrimal-gland-duct", "organ-aortic-arch", "organ-coronary-vessels-front",
                    "organ-auditory-ossicles", "organ-foot-arch-plantar-fascia", "organ-carpal-tunnel",
                    "organ-tooth-periodontium", "organ-nail-bed", "organ-rotator-cuff", "or3-foveal-pit",
                    "or3-renal-cortex-medulla", "or3-splenic-pulp", "or3-tracheal-c-rings", "or3-closing-epiglottis",
                    "or3-intercostal-muscle-layers", "or3-pyloric-ring", "or4-lens-suspensory-fibers",
                    "or4-porta-hepatis-branches", "or4-atrial-septum-section", "or4-achilles-heel-attachment",
                    "or4-intestinal-villi-silhouettes", "or4-mastoid-air-cells", "or4-venous-semilunar-valves",
                    "or4-acromioclavicular-joint", "or4-cornea-layer-section", "or5-henle-loop-descending-ascending",
                    "or5-alveolar-sac-capillaries", "or5-jaw-joint-articular-disc", "or5-thumb-saddle-joint",
                    "or5-inferior-oblique-eye-muscle", "or5-cerebellar-arbor-vitae",
                    "or6-carpal-tunnel-tendon-bundle", "or6-larynx-open-and-closed", "or6-pancreas-duodenal-c-loop",
                    "or6-kidney-calyces-renal-pelvis", "or6-mesentery-fan-vessels", "or6-eye-anterior-chamber-angle",
                    "or6-rotator-cuff-four-tendon-zones", "or6-diaphragm-breathing-dome",
                    "or6-jaw-disc-two-mouth-positions", "or6-cochlea-three-fluid-chambers",
                    "or7-circumvallate-papilla-trench", "or7-ear-helix-and-lobule", "or7-tear-sac-nasolacrimal-duct",
                    "or7-splenic-pulp-islands", "or7-liver-lobes-gallbladder", "organ-small-intestine", "organ-skin",
                    "or3-paired-frontal-sinuses", "or3-diaphragmatic-esophageal-hiatus",
                    "or4-spinal-grey-matter-butterfly", "or5-hallux-two-sesamoids",
                    "or5-knee-crossed-cruciate-ligaments", "or5-eustachian-tube-oblique-section",
                    "organ-large-intestine", "organ-gallbladder", "organ-parathyroid-glands",
                    "or3-pleural-double-line", "or5-pulmonary-valve-three-cusps", "organ-bladder", "organ-inner-ear",
                    "organ-appendix", "organ-spinal-cord", "organ-lungs", "organ-kidneys", "organ-spleen",
                    "organ-biceps", "organ-hip-joint-section", "organ-thyroid", "organ-diaphragm", "organ-voice-box",
                    "organ-liver", "organ-pancreas", "organ-molar", "organ-eye", "organ-tonsils" };

        /// <summary>The Hospital theme's levels, the easiest first.</summary>
        public static readonly string[] HospitalIds =
            new[] { "hosp-wheelchair", "hosp-hospital-gown", "hosp-adjustable-exam-chair", "hs3-fold-out-meal-table",
                    "hs3-roll-in-shower", "hp4-pediatric-mural-corridor", "hp6-adjustable-exam-stool-five-spokes",
                    "hp6-rehab-parallel-bars-markings", "hp7-nurses-desk-room-plan",
                    "hp7-rehab-pedal-straps-and-spring", "hosp-medical-gloves", "hosp-eye-chart",
                    "hosp-ultrasound-cart", "hosp-rolling-privacy-screen", "hosp-suture-tray",
                    "hosp-digital-scale-platform", "hosp-ct-scanner-ring", "hosp-infant-length-board",
                    "hosp-portable-ventilator", "hosp-gait-therapy-parallel-bars", "hosp-maternity-bassinet-cart",
                    "hosp-hospital-garden-therapy-path", "hs3-stretcher-elevator", "hs3-bedside-rehab-board",
                    "hs3-height-sorted-crutches", "hs3-daylight-ceiling-panel", "hs3-bead-play-wall",
                    "hs3-prosthetic-fitting-platform", "hp4-accordion-exam-table", "hp4-pitcher-and-cup-stand",
                    "hp4-companion-chair-daybed", "hp4-joint-models-display-box",
                    "hp4-adjustable-wrist-orthosis-model", "hp4-transfer-platform-height-indicator",
                    "hp4-touchless-hallway-bin", "hp4-visitor-meeting-corner", "hp5-three-glove-box-wall-rack",
                    "hp5-sliding-eye-occluder-frame", "hp5-adjustable-rehab-foot-platform",
                    "hp5-wrist-angle-training-model", "hp5-icu-raised-plastic-cable-bridge",
                    "hp5-toy-xray-hand-model", "hp5-pediatric-color-queue-board", "hp5-three-ball-breathing-device",
                    "hp5-room-name-visit-card-holder", "hp5-radiology-flat-apron-rack",
                    "hp6-wristband-label-printer-stand", "hp6-pediatric-animal-height-marker",
                    "hp6-two-waiting-chairs-armrests", "hp6-courtyard-window-reading-bench",
                    "hp6-three-way-corridor-guidance-stripes", "hp6-sterile-supply-cabinet-color-cards",
                    "hp6-ward-laundry-cart-two-bags", "hp7-pneumatic-sample-capsule",
                    "hp7-audiometry-booth-door-seal", "hp7-visitor-sleeper-chair-open",
                    "hp7-pharmacy-label-rail-open-bins", "hp7-emergency-three-queue-numbers",
                    "hp7-hospital-recycling-two-textures", "hp7-face-shield-and-exam-form-hook", "hosp-walking-frame",
                    "hosp-sterile-transport-case", "hosp-color-triage-wayfinding", "hosp-scrub-cap-cabinet",
                    "hs3-ceiling-patient-lift", "hs3-handwashing-wall", "hp4-two-height-reception-desk",
                    "hp6-bedside-panel-indicator-row", "hosp-helipad", "hosp-audiometry-booth",
                    "hosp-bedside-call-button", "hosp-first-aid-kit", "hosp-pulse-oximeter",
                    "hp7-specimen-window-metal-ledge", "hosp-medicine-bottle", "hosp-surgical-mask",
                    "hosp-isolation-room-observation-window", "hosp-operating-lamp", "hosp-medicine-drawer-cart",
                    "hosp-blood-bag", "hosp-reflex-hammer", "hosp-blood-pressure-cuff",
                    "hosp-specimen-dropoff-window", "hosp-hospital-bed", "hosp-stretcher", "hosp-drip-stand",
                    "hosp-heart-monitor", "hosp-scalpel", "hosp-plaster-cast", "hosp-arm-sling", "hosp-oxygen-tank",
                    "hosp-defibrillator", "hosp-baby-incubator", "hosp-mri-scanner" };

        /// <summary>The School theme's levels, the easiest first.</summary>
        public static readonly string[] SchoolIds =
            new[] { "school-ruler", "school-paper-and-scissors-stand", "sh3-color-filter-shadow-screen",
                    "sh4-paper-strip-wind-gauge", "ss5-clay-tablet-sand-relief",
                    "sh6-portable-stage-interlocking-steps", "sh7-science-desk-oval-tray",
                    "sh7-project-display-twine-three-clips", "school-protractor", "school-set-square",
                    "school-bead-abacus", "school-chalk-box", "school-rotating-letter-wheel",
                    "school-half-open-classroom-blinds", "school-classroom-reading-rug", "school-felt-board-shapes",
                    "school-music-class-note-board", "school-clear-place-value-blocks",
                    "school-paper-punch-filing-corner", "school-rotating-earth-globe",
                    "school-classroom-door-name-strip", "school-science-class-circuit-board",
                    "school-read-aloud-sound-cards", "school-art-class-drying-rack",
                    "school-garden-plant-journal-stand", "sh3-chalk-dust-trough", "sh3-sliding-reading-ruler",
                    "sh3-embossed-plaque-rubbings", "sh3-paper-ink-chromatography", "sh3-magnetic-map-puzzle",
                    "sh3-tabletop-pulley", "sh3-punctuation-tokens", "sh4-angled-prism-light-path",
                    "sh4-folding-discussion-table", "sh4-semicircle-attendance-magnets", "sh4-coding-turn-tile-path",
                    "sh4-stacked-soil-profile-containers", "sh4-magnetic-sentence-strip",
                    "sh4-pierced-water-pressure-bottle", "sh4-accessible-school-floor-map",
                    "sh4-wide-grip-adjustable-brush", "ss5-two-weights-spring-demo", "ss5-clock-and-fraction-wheel",
                    "ss5-curved-color-matching-foil", "ss5-earth-model-separable-halves",
                    "ss5-swinging-paper-trace-card", "ss5-daily-name-homework-cubbies", "ss5-two-l-card-viewfinder",
                    "ss5-classroom-memory-silhouette-cards", "ss5-tabletop-water-cycle-model",
                    "sh6-magnetic-coastline-template", "sh6-two-thermal-expansion-models",
                    "sh6-school-rain-gauge-record-card", "sh6-sliding-classroom-task-cards",
                    "sh6-pinned-student-drawing-sliding-down", "sh6-rotating-picture-word-board",
                    "sh6-folding-desk-privacy-panels", "sh6-clay-impressions-ceramics-class",
                    "sh7-composition-book-handwriting-lines", "sh7-attendance-board-three-magnets",
                    "sh7-locker-pe-three-shoes", "sh7-classroom-slide-attendance-strip",
                    "sh7-school-weather-display-folding-wings", "sh7-sensory-supplies-low-drawer",
                    "school-glue-stick", "school-class-calendar-pockets", "sh3-scroll-paper-theatre",
                    "sh3-gym-mat-rack", "sh7-outdoor-lesson-five-seats", "sh7-fraction-pockets-three-fourths",
                    "school-gold-star", "school-chalkboard", "sh6-classroom-cubby-and-backpack", "school-school-bell",
                    "school-eraser", "school-lunch-box", "school-water-bottle", "school-paper-fraction-strips",
                    "school-ring-binder", "school-stapler", "school-hopscotch", "school-audio-attendance-chart",
                    "school-class-group-duty-board", "school-beaker", "school-school-desk", "school-pencil-case",
                    "school-pencil-sharpener", "school-locker", "school-exercise-book", "school-paint-palette",
                    "school-easel", "school-bookcase", "school-report-card", "school-flagpole" };

        /// <summary>The University theme's levels, the easiest first.</summary>
        public static readonly string[] UniversityIds =
            new[] { "uni-thesis", "uni-graduation-gown", "un3-filming-room-floor-tape",
                    "un4-three-panel-square-poster-table", "un4-rock-sample-teaching-case",
                    "un5-nested-shared-presentation-racks", "un5-field-study-rain-cover",
                    "uv6-model-bridge-test-bench", "uv6-student-club-courtyard-stalls",
                    "uv6-course-registration-two-queues", "uv6-fine-arts-flat-file-drawers",
                    "uv7-study-room-reservation-display", "uv7-studio-six-contour-model-layers",
                    "uv7-dorm-key-desk-three-drawers", "uv7-reversible-whiteboard-stand", "uni-laurel-wreath",
                    "uni-diploma", "uni-specimen-transport-cart", "uni-seminar-seating-plan",
                    "uni-campus-direction-board", "uni-student-society-poster", "uni-greenhouse-data-panel",
                    "uni-workshop-laser-table", "uni-campus-rainwater-plan", "uni-campus-exhibition-corridor",
                    "uni-plant-specimen-press", "uni-campus-radio-booth", "uni-architecture-studio-section-model",
                    "uni-campus-shuttle-stop", "uni-exchange-program-notice-table", "un3-fold-away-lecture-tablet",
                    "un3-archaeology-bag-grid", "un3-miniature-wind-tunnel", "un3-anechoic-wedge-chamber",
                    "un3-material-sample-fan", "un3-communal-kitchen-island", "un3-stage-lighting-rail-model",
                    "un3-measured-garden-plot", "un3-elective-timetable", "un4-rolled-plans-wall-tubes",
                    "un4-geology-sliding-slope-model", "un4-acoustic-diffuser-samples",
                    "un4-portable-board-terrace-lock", "un4-campus-club-notice-prism",
                    "un4-accessible-lecture-side-route", "un4-virtual-studio-camera-booth",
                    "un5-ecology-four-square-quadrat", "un5-adjustable-campus-sketch-stand",
                    "un5-hearing-frequency-teaching-chart", "un5-campus-tool-loan-boxes",
                    "un5-architecture-solar-shadow-dome", "un5-audio-history-route-map",
                    "un5-layered-sample-bend-mold", "uv6-experimental-forest-diameter-tags",
                    "uv6-archaeology-sample-grid-strings", "uv6-campus-radio-window-microphone",
                    "uv6-geology-thin-section-slide-rack", "uv6-lecture-hall-symmetric-stairs",
                    "uv6-residence-curved-study-tables", "uv7-corridor-glass-two-posters",
                    "uv7-electronics-lab-bench-probe-hanger", "uv7-botanical-herbarium-press",
                    "uv7-campus-wayfinding-three-routes", "uv7-student-club-equipment-cage",
                    "uv7-lecture-hall-folding-writing-tables", "uni-lecture-hall", "uni-geology-field-bag",
                    "uni-student-project-fair-booth", "uni-registration-queue-kiosk",
                    "un5-three-story-vibration-tower", "uni-erlenmeyer-flask", "uni-bike-rack",
                    "un4-modular-campus-library-seating", "uni-university-crest", "uni-thesis-defense-table",
                    "uni-campus-gate", "uni-lab-cabinet-booking-screen", "uni-graduation-procession-route-sign",
                    "uni-college-pennant", "uni-pipette", "uni-lanyard", "uni-lectern", "uni-dormitory",
                    "uni-bunsen-burner", "uni-student-id-card", "uni-molecule-model", "uni-projector-screen",
                    "uni-desk-lamp", "uni-scientific-calculator", "uni-whiteboard", "uni-campus-map",
                    "uni-periodic-table", "uni-noticeboard", "uni-observatory-dome-console" };

        /// <summary>The Factory theme's levels, the easiest first.</summary>
        public static readonly string[] FactoryIds =
            new[] { "fac-conveyor-belt", "fac-belt-sanding-station", "fa4-three-rolling-mill-rollers",
                    "fa5-optical-glass-sorting-gate", "fa5-double-groove-carton-creasing",
                    "fa6-paper-pulp-draining-mesh", "fa7-air-caster-load-platform",
                    "fa7-modular-floor-cable-junction", "fa7-ceramic-glaze-three-cup-carrier", "fac-pallet-jack",
                    "fac-oil-can", "fac-foam-cutting-bench", "fac-transparent-mold-chamber", "fac-paint-line-hangers",
                    "fac-stamping-die", "fac-oven-roller-line", "fac-parts-counting-tray",
                    "fac-stacked-sieving-machine", "fac-folding-carton-feed-line", "fac-robot-inspection-cell",
                    "fac-bottle-capping-table", "fac-wire-spool-line", "fac-box-palletizing-gripper",
                    "fa3-glass-bulb-blow-mold", "fa3-wire-drawing-dies", "fa3-paper-felt-rollers",
                    "fa3-electrostatic-powder-booth", "fa3-magnetic-flake-separator", "fa3-rotary-dust-arm",
                    "fa3-air-float-glass-table", "fa3-stenter-chain-frame", "fa4-metal-media-finishing-drum",
                    "fa4-paired-veneer-glue-rollers", "fa4-bottle-light-ring-inspection", "fa4-tile-spacing-gripper",
                    "fa4-hanging-pasta-dryer", "fa4-plating-bath-parts-rack", "fa4-laser-cut-sheet-sorting-tray",
                    "fa4-bucket-grain-elevator", "fa5-ceramic-glaze-dip-line", "fa5-carton-divider-grid-inserter",
                    "fa5-vertical-hose-cooling-bath", "fa5-film-web-edge-sensors",
                    "fa5-foundry-sand-vibrating-screen", "fa5-bakery-tray-turnover-hook",
                    "fa6-rubber-sheet-deairing-rollers", "fa6-chocolate-enrobing-curtains",
                    "fa6-float-glass-molten-tin", "fa6-ceramic-sintering-furnace-tray",
                    "fa6-cold-wire-drawing-three-dies", "fa6-tin-can-seam-rollers",
                    "fa6-pallet-inspection-light-gates", "fa6-glass-line-air-cushion",
                    "fa7-bottle-label-inspection-rollers", "fa7-tile-mold-three-lane-conveyor",
                    "fa7-glass-cutting-head-on-rail", "fa7-tumbler-polish-media", "fa7-sheet-shear-blade-gap",
                    "fa7-loom-shuttle-and-warp", "fac-cardboard-box", "fac-clear-sheet-thickness-gauge",
                    "fac-rotary-drying-drum", "fac-honeycomb-cardboard-expander", "fac-pcb-placement-head",
                    "fa3-centrifugal-pipe-casting", "fa3-tire-tread-vulcanizing-mold",
                    "fa4-textile-color-print-drums", "fa5-circular-cord-braider-bobbins",
                    "fa5-bottle-annealing-tunnel", "fa6-oil-water-separator-baffle", "fa7-enclosed-laser-scanner",
                    "fac-welding-mask", "fac-steel-coil", "fac-label-printing-drum", "fac-ear-defenders",
                    "fac-bottling-line", "fac-smokestack", "fac-pulley", "fac-lathe", "fac-drill-press",
                    "fac-sheet-metal-press-brake", "fac-anvil", "fac-cooling-tower", "fac-pressure-gauge",
                    "fac-control-panel", "fac-time-clock", "fac-overhead-crane", "fac-crucible", "fac-storage-tank",
                    "fac-tube-squeeze-filling-head", "fac-shipping-container", "fac-loading-dock",
                    "fac-sewing-machine", "fac-pipe-valve" };

        /// <summary>The Airport theme's levels, the easiest first.</summary>
        public static readonly string[] AirportIds =
            new[] { "apt-marshalling-wands", "apt-runway", "apt-boarding-lounge-seating",
                    "apt-runway-approach-light-row", "ap3-transfer-corridor-stripe", "ap4-nested-loan-wheelchairs",
                    "ap4-ground-air-conditioning-hose", "ap5-snow-taxiway-reflector-posts",
                    "ap5-arrivals-item-pickup-lightstrip", "ap6-runway-service-road-controlled-crossing",
                    "ap6-far-end-second-taxiway-exit", "ap6-aircraft-potable-water-service",
                    "ap6-night-apron-stand-floodlights", "ap6-arrivals-conveyor-overhead-bridge",
                    "ap7-baggage-carts-coupling-hooks", "apt-neck-pillow", "apt-luggage-tag", "apt-apron-markings",
                    "apt-baggage-sorting-carousel", "apt-priority-access-gates", "apt-runway-turnoff-lights",
                    "apt-flight-map-display", "apt-terminal-moving-walkways", "apt-aircraft-fuel-service-truck",
                    "apt-rooftop-runway-observation-terrace", "apt-boarding-gate-kiosk", "apt-arrivals-welcome-bench",
                    "apt-terminal-visitor-welcome-display", "apt-apron-ground-power-cart", "apt-wing-deicing-truck",
                    "apt-runway-inspection-top-view", "apt-terminal-bus-shelter", "apt-baggage-container-loader",
                    "ap3-approach-angle-lights", "ap3-cabin-luggage-sizer", "ap3-counterweighted-locker",
                    "ap3-access-ramp-aircraft-lift", "ap3-oversize-ski-rack", "ap3-gate-runway-play-model",
                    "ap3-chocked-aircraft-wheel", "ap3-pushback-towbar-cones", "ap3-rainwater-parking-canopy",
                    "ap4-gate-change-board", "ap4-domestic-international-wayfinding", "ap4-wheel-rim-section-rack",
                    "ap4-flatbed-baggage-cart", "ap4-aircraft-cleaning-platform", "ap4-return-tray-lower-conveyor",
                    "ap4-runway-visibility-sensor-heads", "ap4-quiet-departures-waiting-zone",
                    "ap5-curved-baggage-scan-portal", "ap5-boarding-gate-three-queues",
                    "ap5-rebooking-queue-number-board", "ap5-bicycle-box-oversize-belt",
                    "ap5-aircraft-washbay-drain-recovery", "ap5-windsock-semicircular-service-road",
                    "ap5-three-gates-runway-view-windows", "ap6-apron-belt-loader-aircraft-hold",
                    "ap6-night-runway-stop-bar", "ap6-terminal-pier-transfer-corridor",
                    "ap6-four-light-aircraft-tiedowns", "ap6-terminal-bus-remote-stand-route",
                    "ap7-terminal-two-control-lanes", "ap7-runway-hold-four-markings",
                    "ap7-apron-wheel-chock-station", "ap7-airport-snowplow-low-blade", "ap7-departure-view-cones",
                    "ap7-runway-end-arrestor-blocks", "ap7-ground-power-coiled-cable",
                    "ap7-docking-guidance-green-sequence", "apt-boarding-pass", "apt-aircraft-stand-alignment-panel",
                    "ap5-two-tier-air-cargo-pallets", "ap7-terminal-two-timetable-faces", "apt-passport",
                    "apt-lost-baggage-shelf", "apt-radar-screen", "apt-boarding-stairs", "apt-airplane-window",
                    "apt-departure-board", "apt-pushback-tug", "apt-x-ray-scanner", "apt-metal-detector",
                    "apt-jet-bridge", "apt-baggage-tractor", "apt-luggage-trolley", "apt-check-in-desk", "apt-hangar",
                    "apt-jet-engine", "apt-seat-belt-sign", "apt-drinks-trolley", "apt-inflight-meal",
                    "apt-oxygen-mask", "apt-life-vest" };

        /// <summary>The Library theme's levels, the easiest first.</summary>
        public static readonly string[] LibraryIds =
            new[] { "lib-library-card", "lib-multi-arm-reading-lamp", "li5-v-cradle-book-scanner",
                    "li5-reading-club-window-tabs", "li5-timed-reading-light-panel",
                    "lb7-bookbinding-repair-cradle-knots", "lb7-embossed-pages-drawer-cabinet",
                    "lb7-cross-stand-for-two-volumes", "lb7-quiet-reading-lamp-short-neck",
                    "lb7-library-cart-pocket-and-bookend", "lib-atlas", "lib-date-stamp", "lib-catalog-letter-blocks",
                    "lib-rotating-book-display", "lib-rare-book-cradle", "lib-deep-shelf-ladder",
                    "lib-book-preservation-box", "lib-book-return-conveyor", "lib-braille-book-stand",
                    "lib-audiobook-loan-bag", "lib-book-exchange-cabinet", "lib-dual-newspaper-reading-wings",
                    "lib-rare-paper-repair-grid", "lib-comic-box-dividers", "lib-seat-booking-number-cubes",
                    "lib-round-storytime-stage", "lb3-interlibrary-loan-envelope", "lb3-tilting-atlas-drawer",
                    "lb3-double-entry-book-stand", "lb3-book-check-gate", "lb3-brush-shelf-edge",
                    "lb3-ceiling-shelf-letters", "lb4-large-print-book-box", "lb4-book-cover-magnetic-route",
                    "lb4-shared-library-puzzle-bench", "lb4-three-paperback-spine-bindings",
                    "lb4-folding-low-archive-desk", "lb4-reading-club-bookmark-tray",
                    "lb4-letter-number-shelf-address", "lb4-pullout-sheet-music-bags",
                    "lb4-language-corner-shelf-tapes", "lb4-thick-thin-book-donation-slots",
                    "li5-stepped-metal-book-shelf", "li5-reserved-book-pickup-basket",
                    "li5-double-sided-loan-wire-marker", "li5-garden-swap-shelf-rainguard",
                    "li5-monthly-magazine-drawer", "li5-watermark-light-table", "li5-quiet-headphone-stand",
                    "lb6-book-in-open-locker-cubby", "lb6-binding-page-order-magnifier",
                    "lb6-reserved-books-three-tier-cart", "lb6-hexagonal-childrens-reading-nook",
                    "lb6-map-storage-to-work-surface", "lb6-subject-color-plates-row-end",
                    "lb6-reading-carrel-and-shared-table", "lb7-braille-shelf-end-label",
                    "lb7-childrens-forward-facing-books", "lb7-return-slot-two-books",
                    "lb7-rare-book-two-piece-cradle", "lb7-library-membership-cards-turnstile", "lib-reading-chair",
                    "lib-childrens-corner-cushions", "lib-shelf-aisle-wall-plan", "lb3-sliding-map-volumes",
                    "lb3-desktop-video-magnifier", "lb3-sealed-newspaper-tubes", "lb3-reading-goal-wall",
                    "lb6-periodicals-current-and-bound", "lb6-shelf-mirror-and-two-light-sources",
                    "lb6-thin-illuminated-shelf-wayfinding", "lib-study-carrel", "lib-quiet-sign",
                    "lib-bookshelf-dividers", "lib-library-floor-direction", "lib-quiet-study-booth", "lib-bookworm",
                    "lib-bean-bag", "lib-card-catalog", "lib-bookshelf", "lib-bookends", "lib-book-drop",
                    "lib-quill-and-inkwell", "lib-book-cart", "lib-dictionary", "lib-comic-book",
                    "lib-circulation-desk", "lib-barcode-scanner", "lib-magazine-rack", "lib-microfilm-reader",
                    "lib-pop-up-book", "lib-rare-book", "lib-illuminated-manuscript", "lib-self-checkout" };

        /// <summary>The Museum theme's levels, the easiest first.</summary>
        public static readonly string[] MuseumIds =
            new[] { "mus-cuneiform-tablet", "mu5-forged-cast-window-iron", "mu5-kinetic-sculpture-three-leaves",
                    "mu6-fish-fossil-and-stone-strata", "mu7-tactile-relief-map-open-hand",
                    "mu7-display-case-tilted-light-baffle", "mu7-gallery-movable-object-sled", "mus-armillary-sphere",
                    "mus-velvet-rope", "mus-ceramic-fragment-reconstruction", "mus-plaster-frieze-panel",
                    "mus-coin-drawer", "mus-spectrum-display-filter", "mus-carved-stone-seal",
                    "mus-shadow-play-display", "mus-miniature-building-model", "mus-restoration-task-lamp",
                    "mus-touch-sound-fossil-cast", "mus-renaissance-pigment-drawer",
                    "mus-ceramic-kiln-firing-section", "mus-archaeological-layer-box",
                    "mus-panoramic-hall-viewing-model", "mus-tactile-relief-map-table",
                    "mu3-wooden-keel-conservation", "mu3-excavated-herringbone", "mu3-opening-optical-panorama",
                    "mu3-clay-footprint-cast", "mu3-woodblock-print-comparison", "mu3-enlarged-pollen-display",
                    "mu3-spiral-coat-rack", "mu3-discovery-card-drawer", "mu4-historic-wallpaper-layers",
                    "mu4-wooden-loom-counter-display", "mu4-lemon-peel-scent-exhibit",
                    "mu4-historic-microscope-light-path", "mu4-turning-medal-two-sides", "mu4-foam-cradle-for-glass",
                    "mu4-opposing-writing-fragments", "mu4-curved-visitor-comment-slots",
                    "mu5-backlit-cracked-porcelain-plate", "mu5-multilingual-city-floor-map",
                    "mu5-rotating-light-solar-barge-relief", "mu5-two-lute-soundboards",
                    "mu5-painting-restoration-transparent-overlay", "mu5-museum-rivet-and-joint",
                    "mu5-textile-warp-display-frame", "mu6-mechanical-visitor-counter-drums",
                    "mu6-three-audio-guide-headphone-docks", "mu6-travel-display-case-sprung-platform",
                    "mu6-glass-bead-restoration-pattern", "mu6-rotating-archaeology-model-service-hatch",
                    "mu6-waterlogged-wood-preservation-tank", "mu6-plaster-mask-damage-overlay",
                    "mu6-textile-mount-black-hanger", "mu6-place-name-panel-opening-flap",
                    "mu7-painted-pot-padded-spacers", "mu7-exhibit-four-light-angles",
                    "mu7-fossil-padded-tray-stitching", "mu7-storage-cabinet-thermograph",
                    "mu7-gallery-plan-offset-walls", "mu7-educator-replica-stamp-and-clay", "mus-suit-of-armor",
                    "mus-sarcophagus", "mus-mechanical-figure-display", "mus-vintage-road-sign-replica",
                    "mu3-costume-seam-drawer", "mu3-hands-on-waterwheel", "mu4-tactile-replica-display-shelf",
                    "mu4-opening-stone-roof-model", "mu7-three-step-find-label-strip", "mus-audio-guide",
                    "mus-hanging-mobile", "mus-manuscript-page-layout", "mus-bronze-mold-parts-case",
                    "mus-textile-storage-rolls", "mu5-six-ceramic-temperature-tiles", "mus-tapestry",
                    "mus-cave-painting", "mus-frame-joint-samples", "mus-ionic-column", "mus-scarab-amulet",
                    "mus-hieroglyphs", "mus-trilobite", "mus-astrolabe", "mus-foucault-pendulum",
                    "mus-spinning-wheel", "mus-mosaic", "mus-meteorite", "mus-insect-collection", "mus-weaving-loom",
                    "mus-sextant", "mus-tesla-coil", "mus-gallery-bench", "mus-gramophone" };

        /// <summary>The Hotel theme's levels, the easiest first.</summary>
        public static readonly string[] HotelIds =
            new[] { "htl-room-number", "ht3-balcony-swimwear-line", "ht4-wet-coat-drip-stand",
                    "ht5-numbered-breakfast-bread-baskets", "ht6-reversible-door-service-hanger",
                    "ht7-accessible-lower-reception-desk", "ht7-pool-towel-hamper-divider",
                    "ht7-elevator-floor-three-directions", "htl-revolving-door", "htl-bathrobe",
                    "htl-floor-plan-foldout-brochure", "htl-miniature-soap-basket", "htl-suite-key-envelope",
                    "htl-lobby-umbrella-stand", "htl-luggage-weighing-area", "htl-quiet-vestibule-sign",
                    "htl-reception-mail-cubbies", "htl-elevator-button-array", "htl-rooftop-garden-floor-plan",
                    "htl-double-luggage-trolley", "htl-late-checkout-clock-card", "htl-housekeeping-linen-cart",
                    "htl-hotel-pillow-menu", "htl-hallway-tray-return-rack", "htl-pool-towel-counter",
                    "htl-lobby-book-exchange-basket", "ht3-connecting-family-suite", "ht3-terrace-coffee-station",
                    "ht3-turned-down-quilt", "ht3-dual-height-hangers", "ht3-floor-bottle-refill",
                    "ht3-bike-wash-and-dry", "ht3-tour-luggage-color-groups", "ht3-glass-lid-bread-drawer",
                    "ht4-lobby-phone-charging-shelf", "ht4-rooftop-niche-twin-sunshades",
                    "ht4-quiet-workspace-divider", "ht4-window-shoe-dryer", "ht4-wool-cotton-pillow-edge",
                    "ht4-empty-tray-return-niche", "ht4-swim-rental-tags", "ht4-garden-dining-sliding-shade",
                    "ht4-reception-walking-neighborhood-map", "ht5-flip-lobby-weather-board",
                    "ht5-two-tier-window-breakfast-tray", "ht5-room-numbers-two-wall-stripes",
                    "ht5-bouquet-pickup-wrap-box", "ht5-two-level-floor-reading-lamp",
                    "ht5-flip-weekly-restaurant-hours", "ht5-valet-key-color-wall-box",
                    "ht5-fabric-phone-nook-double-light", "ht5-children-picnic-kit-drawer",
                    "ht6-luggage-rack-folding-straps", "ht6-night-corridor-niche-lamp",
                    "ht6-garden-room-double-glass-opening", "ht6-small-linen-cart-clean-and-used",
                    "ht6-wall-bed-and-low-seat", "ht6-suite-closet-slide-out-luggage-tray",
                    "ht6-breakfast-card-through-door-tray", "ht7-hotel-sheer-blackout-curtains",
                    "ht7-wooden-hotel-key-tray", "ht7-hotel-window-clip-map-and-card",
                    "ht7-room-panel-single-lit-button", "ht7-breakfast-hours-flip-panels",
                    "ht7-hotel-semicircle-shared-desk", "htl-slippers", "ht3-fold-down-work-desk",
                    "ht6-breakfast-jam-rack-and-trays", "ht7-courtyard-carafe-and-drip-tray", "htl-rolled-towels",
                    "htl-sun-lounger", "ht6-reception-cycling-helmet-rack", "htl-pillow-mint",
                    "htl-room-service-tray", "htl-guest-laundry-bag-shelf", "htl-hair-dryer", "htl-ironing-board",
                    "htl-room-number-wall-index", "htl-chandelier", "htl-clothes-hanger", "htl-hot-tub",
                    "htl-key-card-lock", "htl-breakfast-cereal-dispensers", "htl-do-not-disturb-sign", "htl-key-rack",
                    "htl-minibar", "htl-conference-room-direction-sign", "htl-toiletries", "htl-ice-bucket",
                    "htl-room-safe", "htl-luggage-rack", "htl-nightstand", "htl-chafing-dish", "htl-trouser-press" };

        /// <summary>The Puzzles theme's levels, the easiest first.</summary>
        public static readonly string[] PuzzleIds =
            new[] { "pzl-crossword", "pu4-shakashaka-white-rectangles", "pzl-nonogram", "pzl-matchstick-puzzle",
                    "pzl-nine-mens-morris", "pzl-letter-wheel", "pzl-pentagram-paths", "pzl-color-wheel-lock",
                    "pzl-number-shape-chain", "pzl-mirror-light-puzzle", "pzl-shikaku-rectangles",
                    "pu4-fillomino-region-sizes", "pu4-numberlink-disjoint-paths", "pu4-kropki-white-black-dots",
                    "pu4-kenken-cage-operations", "pu4-akari-light-stops-at-wall", "pu4-tetravex-four-matching-tiles",
                    "pu4-yajilin-arrow-loop", "pu5-norinori-shaded-dominoes", "pu5-gokigen-naname-corner-counts",
                    "pu5-thermometers-bulbs-and-totals", "pu5-magnets-polar-dominoes",
                    "pu5-dosun-fuwari-balloon-and-iron", "pu5-choco-banana-rectangles", "pu5-nawabari-boundary-sides",
                    "pu5-lighthouses-ships-in-sight", "pu5-snake-path-row-column-totals",
                    "pu5-binairo-balanced-zero-one", "pu6-kurotto-neighbor-cluster-area",
                    "pu6-shimaguni-separated-room-islands", "pu6-mochikoro-diagonally-linked-rectangles",
                    "pu6-sashigane-l-shaped-regions", "pu6-putteria-region-areas", "pu6-yajisan-kazusan-covered-clue",
                    "pu6-barns-loop-with-ice-crossing", "pu6-tatamibari-three-room-orientations",
                    "pu6-sukoro-connected-number-neighbors", "pu6-shugaku-futons-and-pillow-counts",
                    "pu7-nurimisaki-capes-and-lengths", "pu7-uso-one-one-false-per-room",
                    "pu7-lohkous-two-blocks-run-lengths", "pu7-heteromino-straight-elbow-pieces",
                    "pu7-kakurasu-weighted-value-strips", "pu7-doppelblock-two-blocks-sum",
                    "pu7-scrin-diagonal-rectangle-loop", "pzl-coin-triangle", "pzl-edge-match-islands",
                    "pzl-pattern-strips", "pzl-four-winds-lines", "pu4-hidato-diagonal-count",
                    "pu7-dominosa-six-pairs", "pu7-voxas-size-orientation-dots", "pu7-aqre-region-counts-and-breaks",
                    "pzl-bridges-puzzle", "pzl-sudoku", "pzl-folding-cube-net", "pzl-tents-and-trees-grid",
                    "pu4-suguru-irregular-regions", "pzl-maze", "pzl-sliding-tile-puzzle", "pzl-pentomino",
                    "pzl-domino-chain", "pzl-star-battle-grid", "pzl-peg-solitaire", "pzl-kakuro-cross-sums",
                    "pzl-slitherlink-loop", "pzl-wire-puzzle", "pzl-burr-puzzle", "pzl-inequality-futoshiki",
                    "pzl-jigsaw-box", "pzl-nurikabe-water-network", "pzl-yin-yang-linked-cells", "pzl-pipe-puzzle",
                    "pzl-secret-box", "pzl-skyscraper-visibility-grid", "pzl-riddle-scroll", "pzl-knights-tour",
                    "pzl-tangram", "pzl-tower-of-hanoi", "pzl-word-search", "pzl-connect-the-dots",
                    "pzl-spot-the-difference", "pzl-water-sort-puzzle", "pzl-number-pyramid" };

        /// <summary>The Mythical Creatures theme's levels, the easiest first.</summary>
        public static readonly string[] MythIds =
            new[] { "myt-hydra", "myt-basilisk", "myt-thunderbird-storm", "myt-ratatoskr-yggdrasil",
                    "my5-lagarfljot-ring-and-lake-worm", "my5-sang-kancil-crocodile-bridge",
                    "my5-umibozu-dark-round-head", "my5-qalupalik-seaweed-hair", "my6-amemasu-spotted-lake-fish",
                    "my6-tatzelwurm-forelegs-heavy-tail", "my6-hiisi-elk-antlers-ski-tracks",
                    "my6-camahueto-single-bright-horn", "my7-nykur-reversed-hooves", "my7-nakki-water-ring",
                    "my7-bul-gae-two-sky-lights", "my7-amphisbaena-two-heads", "my7-zlatorog-golden-horns",
                    "myt-pegasus", "myt-centaur", "myt-anka", "myt-kelpie", "myt-selkie", "myt-karakoncolos",
                    "myt-tengu", "myt-bennu", "myt-dream-deer", "myt-black-shuck-misty-road",
                    "myt-hippocamp-fish-tail", "myt-two-headed-gandaberunda", "myt-tarbh-uisge-highland-loch",
                    "myt-horned-wolpertinger", "myt-hitodama-spirit-light", "myt-ahuizotl-hand-tail",
                    "myt-abura-sumashi-mountain-path", "myt-leshy-forest-guardian", "myt-cu-sith-green-hound",
                    "myt-lorelei-rhine-rock", "myt-aspidochelone-island", "myt-kasa-obake",
                    "myt-rokurokubi-long-neck", "myt-kinnara-with-lute", "myt-aralez-winged-hound",
                    "my4-alkarisi-mountain-slope", "my4-tuonela-long-necked-swan", "my4-bakunawa-moon-mouth",
                    "my4-geryon-three-silhouettes", "my4-egyptian-ba-human-headed-bird", "my4-monaciello-wide-belt",
                    "my4-anansi-web-center", "my4-merrow-red-cap-shallows", "my4-kraisorn-winged-lion",
                    "my5-lamia-comb-and-webbed-feet", "my5-aitvaras-flame-over-chimney",
                    "my5-balor-giant-eye-profile", "my5-rusalka-linen-river-reflection",
                    "my6-basajaun-forest-footprint", "my6-afanc-lake-heavy-tail", "my6-puca-horse-and-hare-shadows",
                    "my6-tsuchinoko-barrel-body", "my6-iara-two-tone-river-hair", "my7-pukis-ash-wing-rooftop",
                    "my7-imugi-coiled-cave", "my7-nurikabe-stone-wall-figure", "my7-colapesce-underwater-pillar",
                    "my7-clurichaun-barrel-rim", "myt-cerberus", "myt-yeti", "myt-tepegoz", "myt-naga-relief",
                    "myt-makara", "myt-bixi-with-stele", "myt-ammit", "my4-tanuki-sealed-pouch",
                    "my5-talos-bronze-cretan-shore", "my5-simurgh-peacock-lion-wings",
                    "my6-serpopard-twined-neck-relief", "myt-kitsune", "myt-kraken", "myt-roc", "myt-golem",
                    "myt-griffin", "myt-minotaur", "myt-sea-serpent", "myt-cyclops", "myt-medusa", "myt-sphinx",
                    "myt-chimera", "myt-harpy", "myt-shahmaran", "myt-qilin", "myt-baku", "myt-kappa", "myt-satyr",
                    "myt-werewolf" };

        /// <summary>The Element Monsters theme's levels, the easiest first.</summary>
        public static readonly string[] ElementMonsterIds =
            new[] { "elm-lava-crab", "elm-dew-lizard", "elm-pyrite-grasshopper", "elm4-salt-prism-seahorse",
                    "elm4-clay-marble-hedgehog", "elm5-moss-rock-lizard-light", "elm5-chimney-smoke-shell",
                    "elm5-sand-antennae-quartz-pebbles", "elm5-garnet-elephant-ear-leaves",
                    "elm6-mica-armor-mountain-pangolin", "elm6-hematite-turtle-hinged-plates",
                    "elm6-ice-violin-three-frozen-strings", "elm7-sulfur-layered-slabs",
                    "elm7-boron-diagonal-crystal-spines", "elm-wave-ray", "elm-cloud-whale", "elm-hourglass-beetle",
                    "elm-ember-tortoise", "elm-mist-rabbit", "elm-coral-knight", "elm-iron-dust-ladybug",
                    "elm-salt-shield-crab", "elm-moss-hood-giant", "elm-rainbow-billfish", "elm-clay-shell-mole",
                    "elm-pumice-elephant-calf", "elm-amber-mane-lion", "elm-mica-scale-salamander",
                    "elm-frost-beard-rock-hyrax", "elm-coal-scale-weasel", "elm-quartz-toothed-mountain-goat",
                    "elm-shattered-slate-fin-perch", "elm-bubble-jointed-flamingo", "elm-paper-thin-rock-wing-pigeon",
                    "elm4-frozen-bubble-ostrich", "elm4-ice-lens-cyclops-frog", "elm4-copper-foil-bat",
                    "elm4-pumice-nosed-seal", "elm4-silver-droplet-scorpion", "elm4-salt-crusted-desert-crane",
                    "elm4-stepped-bubble-glass-locust", "elm5-basalt-wing-fiddle-insect",
                    "elm5-pollen-resin-umbrella-giant", "elm5-quartz-mirror-pill-bug", "elm5-blue-tuff-dust-troll",
                    "elm5-foam-spiral-shark-fin", "elm5-mud-paw-prints-arctic-hare",
                    "elm6-flint-three-arms-honey-veins", "elm6-clay-ear-water-giant",
                    "elm6-limestone-whisker-seal-two-bowls", "elm6-quartzite-cave-starfish-violet-joints",
                    "elm6-pyrite-cube-sand-sentry", "elm6-pumice-dragonfly-floating-wingtips",
                    "elm6-feldspar-ear-moonlight-stripes", "elm7-bismuth-terrace-shoulder",
                    "elm7-iron-spiral-heavy-ring", "elm7-copper-patina-split-body", "elm7-tungsten-crater-step",
                    "elm7-xenon-glass-face-three-cells", "elm7-argon-balloon-silver-chain",
                    "elm7-magnesium-curled-ribbon-ears", "elm7-lead-plate-two-matte-lines", "elm-spark-orb",
                    "elm4-pumice-ring-turtle", "elm-lightning-lizard", "elm-snowflake-sprite", "elm-ember-imp",
                    "elm-flame-moth", "elm-magma-snail", "elm-bubble-jelly", "elm-gale-hawk", "elm-clam-guard",
                    "elm-pebble-beetle", "elm-fountain-seal", "elm-mud-hippo", "elm-crystal-hedgehog",
                    "elm-stone-owl", "elm-whirlwind-spirit", "elm-dandelion-puff", "elm-glacier-walrus",
                    "elm-volt-eel", "elm-zap-firefly", "elm-frost-yak", "elm-icicle-bat" };

        /// <summary>The Cute Monsters theme's levels, the easiest first.</summary>
        public static readonly string[] CuteMonsterIds =
            new[] { "cmo-fuzzy-monster", "cmo-lanky-monster", "cu5-tail-driven-sewing-pedal",
                    "cu5-three-ears-with-yarn-bows", "cu5-unicorn-two-air-pockets", "cu5-two-antenna-lights-stones",
                    "cu5-sequins-follow-the-footsteps", "cu5-last-puzzle-piece-traveler",
                    "cu5-gardener-tiniest-droplets-hat", "cu6-bell-and-paper-shadow-puppeteer",
                    "cu7-chalkboard-side-monster", "cmo-buck-toothed-monster", "cmo-three-eyed-monster",
                    "cmo-fluffy-nightlight", "cmo-spring-feet", "cmo-cloud-fringe-child", "cmo-big-slippers",
                    "cmo-cube-hat", "cmo-daisy-earring", "cmo-spinning-belly-pocket", "cmo-lantern-tail",
                    "cmo-backpack-diagonal-walker", "cmo-yellow-striped-rain-boots", "cmo-zipper-pull-spines",
                    "cmo-fogged-glasses-shrinker", "cmo-pencil-case-ears", "cmo-four-finger-fan-bearer",
                    "cmo-little-belly-bell", "cmo-scarf-wrapped-kite-collector", "cu4-rainwater-three-cups",
                    "cu4-suction-cup-cheeks", "cu4-triangle-cushion-hideout", "cu4-painting-its-shadow",
                    "cu4-upside-down-bead-maze", "cu4-sock-busker-crescent", "cu4-paper-snow-clown",
                    "cu4-balloon-ceiling-spots", "cu4-sticky-note-heart", "cu4-ribbon-cardboard-elevator",
                    "cu5-accordion-neck-gum-box", "cu5-honeycomb-quilt-folds", "cu5-paper-cup-twin-tunnels",
                    "cu6-big-nose-sorting-mail", "cu6-lampshade-upside-down-hat", "cu6-jam-nose-six-fingers",
                    "cu6-turtle-backpack-spring-rainboot", "cu6-kite-knots-around-horns",
                    "cu6-big-ears-lid-opening-signal", "cu6-shopping-basket-kiwi-wheel",
                    "cu6-paper-fish-window-magnet", "cu7-wool-pocket-teacup", "cu7-upside-down-mushroom-smile",
                    "cu7-oversized-baking-mitt", "cu7-twin-tails-three-mini-cones",
                    "cu7-melting-snowflake-curled-nose", "cu7-yarn-ball-flat-paws", "cu7-three-eyed-bag-pouch",
                    "cu7-thistle-monster-rain-beads", "cmo-little-horned-monster", "cmo-marble-eyes",
                    "cmo-button-elbow", "cu6-pebble-collector-numbered-cushion", "cu7-hazelnut-two-tone-tuft",
                    "cmo-striped-monster", "cmo-polka-dot-monster", "cmo-noodle-armed-monster", "cmo-bow-ears",
                    "cmo-bubble-head-carrier", "cmo-pom-pom-monster", "cmo-tiny-winged-monster", "cmo-sock-monster",
                    "cmo-puddle-monster", "cmo-grumpy-monster", "cmo-sleepy-monster", "cmo-bubblegum-monster",
                    "cmo-shy-monster", "cmo-spiky-monster", "cmo-gumdrop-monster", "cmo-antenna-monster",
                    "cmo-under-the-bed-monster", "cmo-closet-monster", "cmo-heart-hugging-monster",
                    "cmo-flower-crown-monster", "cmo-patchwork-monster" };

        /// <summary>The Valentine's Day theme's levels, the easiest first.</summary>
        public static readonly string[] ValentineIds =
            new[] { "val-cupids-arrow", "val-rose-in-a-vase", "val-love-potion", "val-valentine-teddy",
                    "val-heart-cake", "val-toast-for-two", "val-swan-couple", "val-penguin-couple",
                    "val-heart-lollipop", "val-tandem-ride", "val-heart-balloons", "val-rose-bouquet",
                    "val-valentine-mailbox", "val-lovebirds", "val-february-fourteenth", "val-shared-umbrella",
                    "val-heart-locket", "val-carved-heart-tree", "val-candlelight-dinner", "val-heart-latte",
                    "val-candy-hearts", "val-love-lock", "val-dipped-strawberries", "val-tunnel-of-love" };

        /// <summary>The Birthday theme's levels, the easiest first.</summary>
        public static readonly string[] BirthdayIds =
            new[] { "bday-three-tier-cake", "bday-musical-chairs", "bday-balloon-dog", "bday-present-stack",
                    "bday-birthday-train", "bday-kitten-cupcake", "bday-birthday-sundae", "bday-party-balloons",
                    "bday-make-a-wish", "bday-party-puppy", "bday-surprise-box", "bday-cake-slice",
                    "bday-rabbit-in-the-hat", "bday-party-clown", "bday-punch-bowl", "bday-party-bunting",
                    "bday-birthday-card", "bday-party-invitation", "bday-birthday-badge", "bday-paper-crown",
                    "bday-number-ten", "bday-cake-pops", "bday-sweet-jar", "bday-pin-the-tail" };

        /// <summary>The Mother's Day theme's levels, the easiest first.</summary>
        public static readonly string[] MothersDayIds =
            new[] { "mom-duck-family", "mom-hand-in-hand", "mom-pram-in-the-park", "mom-cat-and-kittens",
                    "mom-crib-mobile", "mom-mom-cake", "mom-moms-mug", "mom-hen-and-chicks",
                    "mom-tea-for-mom", "mom-breakfast-in-bed", "mom-nestlings", "mom-macaroni-necklace",
                    "mom-elephant-calf", "mom-bear-cub", "mom-moms-apron", "mom-knitting-basket",
                    "mom-kangaroo-joey", "mom-carnations", "mom-handprint-flowers", "mom-crayon-card",
                    "mom-bedtime-story", "mom-fridge-drawing", "mom-second-sunday", "mom-rocking-chair" };

        /// <summary>The Father's Day theme's levels, the easiest first.</summary>
        public static readonly string[] FathersDayIds =
            new[] { "dad-penguin-father", "dad-little-hand", "dad-barbecue", "dad-tree-house",
                    "dad-game-of-catch", "dad-lion-cub", "dad-mustache-mug", "dad-camping-night",
                    "dad-evening-paper", "dad-pancake-stack", "dad-wolf-and-pup", "dad-car-wash",
                    "dad-shaving-shelf", "dad-fishing-trip", "dad-watch-gift", "dad-shirt-card",
                    "dad-kite-day", "dad-seahorse-father", "dad-first-bike-ride", "dad-two-pairs-of-boots",
                    "dad-shoulder-ride", "dad-third-sunday", "dad-dad-cup", "dad-workbench" };

        /// <summary>The Street theme's levels, the easiest first.</summary>
        public static readonly string[] StreetIds =
            new[] { "sidewalk", "grit-bin", "bollard", "street-lamp", "planter-barrier", "recycling-bin",
                    "street-name-sign", "bench", "dog-waste-bin", "cat-shelter", "fire-hydrant",
                    "traffic-camera", "signpost", "storm-drain", "manhole-cover", "advertising-column",
                    "pedestrian-light", "street-cabinet", "utility-pole", "newsstand", "parking-meter",
                    "convex-mirror", "vending-machine", "billboard" };

        /// <summary>The Neighborhood Shops theme's levels, the easiest first.</summary>
        public static readonly string[] NeighborhoodIds =
            new[] { "corner-shop", "shoeshine-box", "greengrocer", "florist", "butcher-shop", "pharmacy", "bookshop",
                "toy-shop", "bike-shop", "locksmith", "optician", "stationery-shop", "hair-salon", "tea-house",
                "doner-shop", "nut-shop", "dry-cleaner", "glassware-shop", "phone-shop", "hardware-store",
                "haberdashery", "herbalist", "print-shop", "diner" }
                .Select(s => "nbh-" + s).ToArray();

        /// <summary>The Bazaar theme's levels, the easiest first.</summary>
        public static readonly string[] BazaarIds =
            new[] { "seed-cone", "plastic-stool", "produce-crate", "paper-bag", "scale-weights", "string-bag",
                "parsley-bunch", "tea-tray", "tarp", "lace-stall", "pottery-stall", "spice-sacks", "awning",
                "hanging-stall-lamp", "sapling-stall", "tasting-slice", "shopping-trolley", "gozleme-griddle",
                "cash-tin", "market-setup", "closing-time-sale", "cookware-stall", "shouting-vendor",
                "headscarf-stall" }
                .Select(s => "bzr-" + s).ToArray();

        /// <summary>The Social Media theme's levels, the easiest first.</summary>
        public static readonly string[] SocialIds =
            new[] { "read-receipts", "typing-indicator", "trending-arrow", "notification-badge", "follow-button",
                "voice-message", "story-ring", "profile-picture", "sticker", "last-seen", "poll", "floating-hearts",
                "photo-filter", "live-stream", "emoji-reaction", "gif", "verification-code", "photo-carousel",
                "video-call", "group-chat", "timeline", "audio-room", "post-grid", "spoiler-blur" }
                .Select(s => "soc-" + s).ToArray();

        /// <summary>The Indoor Signs theme's levels, the easiest first.</summary>
        public static readonly string[] IndoorSignIds =
            new[] { "emergency-exit", "push-sign", "pull-sign", "stairs-sign", "open-sign", "closed-sign",
                "fire-alarm", "wet-floor", "no-pets", "no-food-or-drink", "no-photography", "remove-shoes",
                "do-not-touch", "staff-only", "assembly-point", "nursing-room", "wash-your-hands", "cctv-sign",
                "take-a-number", "prayer-room", "mind-the-step", "occupied-vacant", "opening-hours",
                "you-are-here-map" }
                .Select(s => "ins-" + s).ToArray();

        /// <summary>The Laundry Symbols theme's levels, the easiest first.</summary>
        public static readonly string[] LaundrySymbolIds =
            new[] { "bleach-allowed", "wash-30", "line-dry", "iron-low", "dry-flat", "non-chlorine-bleach", "wash-40",
                "drip-dry", "gentle-wash", "hand-wash-symbol", "iron-medium", "tumble-dry-low", "do-not-wash",
                "wash-90", "do-not-iron", "wet-clean", "tumble-dry-normal", "wash-60", "do-not-bleach",
                "dry-in-shade", "iron-high", "do-not-dry-clean", "dry-clean", "do-not-tumble-dry" }
                .Select(s => "lau-" + s).ToArray();

        /// <summary>The Chores theme's levels, the easiest first.</summary>
        public static readonly string[] ChoreIds =
            new[] { "taking-out-trash", "washing-balcony", "kneading-dough", "repotting-plant", "folding-laundry",
                "duvet-cover-struggle", "fluffing-pillows", "sewing-a-button", "polishing-shoes",
                "chopping-vegetables", "washing-dishes", "hanging-laundry", "shopping-list", "clearing-the-table",
                "seasonal-wardrobe-swap", "pet-bath", "tidying-toys", "setting-the-table", "hanging-curtains",
                "sorting-laundry", "drying-dishes", "cleaning-oven", "organizing-closet", "organizing-pantry" }
                .Select(s => "cho-" + s).ToArray();

        /// <summary>The Weekend theme's levels, the easiest first.</summary>
        public static readonly string[] WeekendIds =
            new[] { "seaside-walk", "friends-meetup", "forest-hike", "tree-planting", "sleeping-in", "coffee-fortune",
                "movie-night", "beach-cleanup", "tea-time", "birdwatching", "afternoon-nap", "gardening-day",
                "tea-garden", "shelter-visit", "concert", "pajama-day", "flea-market", "karaoke-night",
                "rainy-day-in", "family-sunday-dinner", "long-breakfast", "balcony-coffee", "game-night",
                "street-festival" }
                .Select(s => "wkd-" + s).ToArray();

        /// <summary>The Seasonal Chores theme's levels, the easiest first.</summary>
        public static readonly string[] SeasonalChoreIds =
            new[] { "walnut-harvest", "tea-picking", "shoveling-snow", "making-tomato-paste", "pickling",
                "making-jam", "cutting-noodles", "highland-migration", "boiling-molasses", "chopping-firewood",
                "grape-harvest", "sheep-shearing", "olive-harvest", "hazelnut-picking", "hay-bale",
                "sun-drying-tomatoes", "pepper-string", "setting-up-stove", "winter-coal", "spring-cleaning",
                "carpet-washing", "sorting-beans", "rolling-yufka", "drying-grapes" }
                .Select(s => "szn-" + s).ToArray();

        /// <summary>The Cafe theme's levels, the easiest first.</summary>
        public static readonly string[] CafeIds =
            new[] { "paper-cup", "barista", "table-flower", "cafe-menu", "sugar-cube", "coffee-stirrer", "tip-jar",
                "pour-over", "moka-pot", "cup-lid", "napkin-holder", "cup-sleeve", "coffee-beans", "milk-frother",
                "serving-tray", "order-pager", "cake-dome", "bar-stool", "named-cup", "coffee-bag",
                "coffee-ring-stain", "chocolate-syrup", "saucer", "table-number" }
                .Select(s => "caf-" + s).ToArray();

        /// <summary>The Delivery theme's levels, the easiest first.</summary>
        public static readonly string[] DeliveryIds =
            new[] { "wrong-address", "hand-truck", "courier", "box-stack", "delivery-bag", "packing-tape",
                "bubble-wrap", "parcel-box", "doorstep-parcel", "mail-sack", "parcel-tracking", "signature-pad",
                "damaged-box", "cash-on-delivery", "return-label", "unboxing", "packing-peanuts",
                "missed-delivery-note", "letter-slot", "padded-envelope", "courier-helmet", "packing-station",
                "warehouse-shelves", "poly-mailer" }
                .Select(s => "dlv-" + s).ToArray();

        /// <summary>The Emojis theme's levels in Unicode's order, the Smileys &amp; Emotion group, People &amp; Body, Animals &amp; Nature, Food &amp; Drink, Travel &amp; Places, Activities, Objects and the Symbols (the theme plays them by difficulty).</summary>
        public static readonly string[] EmojiIds =
            new[] {
            "grinning-face", "grinning-face-with-big-eyes", "grinning-face-with-smiling-eyes",
            "beaming-face-with-smiling-eyes", "grinning-squinting-face", "grinning-face-with-sweat",
            "rolling-on-the-floor-laughing", "face-with-tears-of-joy", "slightly-smiling-face",
            "upside-down-face", "melting-face", "winking-face", "smiling-face-with-smiling-eyes",
            "smiling-face-with-halo", "smiling-face-with-hearts", "smiling-face-with-heart-eyes",
            "star-struck", "face-blowing-a-kiss", "kissing-face", "smiling-face",
            "kissing-face-with-closed-eyes", "kissing-face-with-smiling-eyes", "smiling-face-with-tear",
            "face-savoring-food", "face-with-tongue", "winking-face-with-tongue", "zany-face",
            "squinting-face-with-tongue", "money-mouth-face", "smiling-face-with-open-hands",
            "face-with-hand-over-mouth", "face-with-open-eyes-and-hand-over-mouth", "face-with-peeking-eye",
            "shushing-face", "thinking-face", "saluting-face", "zipper-mouth-face",
            "face-with-raised-eyebrow", "neutral-face", "expressionless-face", "face-without-mouth",
            "dotted-line-face", "face-in-clouds", "smirking-face", "unamused-face", "face-with-rolling-eyes",
            "grimacing-face", "face-exhaling", "lying-face", "shaking-face", "head-shaking-horizontally",
            "head-shaking-vertically", "relieved-face", "pensive-face", "sleepy-face", "drooling-face",
            "sleeping-face", "face-with-bags-under-eyes", "face-with-medical-mask", "face-with-thermometer",
            "face-with-head-bandage", "nauseated-face", "face-vomiting", "sneezing-face", "hot-face",
            "cold-face", "woozy-face", "face-with-crossed-out-eyes", "face-with-spiral-eyes",
            "exploding-head", "cowboy-hat-face", "partying-face", "disguised-face",
            "smiling-face-with-sunglasses", "nerd-face", "face-with-monocle", "confused-face",
            "face-with-diagonal-mouth", "worried-face", "slightly-frowning-face", "frowning-face",
            "face-with-open-mouth", "hushed-face", "astonished-face", "flushed-face", "distorted-face",
            "pleading-face", "face-holding-back-tears", "frowning-face-with-open-mouth", "anguished-face",
            "fearful-face", "anxious-face-with-sweat", "sad-but-relieved-face", "crying-face",
            "loudly-crying-face", "face-screaming-in-fear", "confounded-face", "persevering-face",
            "disappointed-face", "downcast-face-with-sweat", "weary-face", "tired-face", "yawning-face",
            "face-with-steam-from-nose", "enraged-face", "angry-face", "face-with-symbols-on-mouth",
            "smiling-face-with-horns", "angry-face-with-horns", "skull", "skull-and-crossbones",
            "pile-of-poo", "clown-face", "ogre", "goblin", "ghost", "alien", "alien-monster", "robot",
            "grinning-cat", "grinning-cat-with-smiling-eyes", "cat-with-tears-of-joy",
            "smiling-cat-with-heart-eyes", "cat-with-wry-smile", "kissing-cat", "weary-cat", "crying-cat",
            "pouting-cat", "see-no-evil-monkey", "hear-no-evil-monkey", "speak-no-evil-monkey", "love-letter",
            "heart-with-arrow", "heart-with-ribbon", "sparkling-heart", "growing-heart", "beating-heart",
            "revolving-hearts", "two-hearts", "heart-decoration", "heart-exclamation", "broken-heart",
            "heart-on-fire", "mending-heart", "red-heart", "pink-heart", "orange-heart", "yellow-heart",
            "green-heart", "blue-heart", "light-blue-heart", "purple-heart", "brown-heart", "black-heart",
            "grey-heart", "white-heart", "kiss-mark", "hundred-points", "anger-symbol", "fight-cloud",
            "collision", "dizzy", "sweat-droplets", "dashing-away", "hole", "speech-balloon",
            "eye-in-speech-bubble", "left-speech-bubble", "right-anger-bubble", "thought-balloon", "zzz",
            // People & Body: the hand gestures (all but the middle finger)
            "waving-hand", "raised-back-of-hand", "hand-with-fingers-splayed", "raised-hand", "vulcan-salute",
            "rightwards-hand", "leftwards-hand", "palm-down-hand", "palm-up-hand", "leftwards-pushing-hand",
            "rightwards-pushing-hand", "ok-hand", "pinched-fingers", "pinching-hand", "victory-hand",
            "crossed-fingers", "hand-with-index-finger-and-thumb-crossed", "love-you-gesture",
            "sign-of-the-horns", "call-me-hand", "backhand-index-pointing-left",
            "backhand-index-pointing-right", "backhand-index-pointing-up", "backhand-index-pointing-down",
            "index-pointing-up", "index-pointing-at-the-viewer", "thumbs-up", "thumbs-down", "raised-fist",
            "oncoming-fist", "left-facing-fist", "right-facing-fist", "clapping-hands", "raising-hands",
            "heart-hands", "open-hands", "palms-up-together", "handshake", "folded-hands",
            // People & Body: the body parts, people, roles, fantasy people, activities, sports, couples and families
            "writing-hand", "nail-polish", "selfie", "flexed-biceps", "mechanical-arm", "mechanical-leg", "leg",
            "foot", "ear", "ear-with-hearing-aid", "nose", "brain", "anatomical-heart", "lungs", "tooth", "bone",
            "eyes", "eye", "tongue", "mouth", "biting-lip", "baby", "child", "boy", "girl", "person",
            "person-blond-hair", "man", "person-beard", "man-beard", "woman-beard", "man-red-hair", "man-curly-hair",
            "man-white-hair", "man-bald", "woman", "woman-red-hair", "person-red-hair", "woman-curly-hair",
            "person-curly-hair", "woman-white-hair", "person-white-hair", "woman-bald", "person-bald",
            "woman-blond-hair", "man-blond-hair", "older-person", "old-man", "old-woman", "person-frowning",
            "man-frowning", "woman-frowning", "person-pouting", "man-pouting", "woman-pouting", "person-gesturing-no",
            "man-gesturing-no", "woman-gesturing-no", "person-gesturing-ok", "man-gesturing-ok", "woman-gesturing-ok",
            "person-tipping-hand", "man-tipping-hand", "woman-tipping-hand", "person-raising-hand",
            "man-raising-hand", "woman-raising-hand", "deaf-person", "deaf-man", "deaf-woman", "person-bowing",
            "man-bowing", "woman-bowing", "person-facepalming", "man-facepalming", "woman-facepalming",
            "person-shrugging", "man-shrugging", "woman-shrugging", "health-worker", "man-health-worker",
            "woman-health-worker", "student", "man-student", "woman-student", "teacher", "man-teacher",
            "woman-teacher", "judge", "man-judge", "woman-judge", "farmer", "man-farmer", "woman-farmer", "cook",
            "man-cook", "woman-cook", "mechanic", "man-mechanic", "woman-mechanic", "factory-worker",
            "man-factory-worker", "woman-factory-worker", "office-worker", "man-office-worker", "woman-office-worker",
            "scientist", "man-scientist", "woman-scientist", "technologist", "man-technologist", "woman-technologist",
            "singer", "man-singer", "woman-singer", "artist", "man-artist", "woman-artist", "pilot", "man-pilot",
            "woman-pilot", "astronaut", "man-astronaut", "woman-astronaut", "firefighter", "man-firefighter",
            "woman-firefighter", "police-officer", "man-police-officer", "woman-police-officer", "detective",
            "man-detective", "woman-detective", "guard", "man-guard", "woman-guard", "ninja", "construction-worker",
            "man-construction-worker", "woman-construction-worker", "person-with-crown", "prince", "princess",
            "person-wearing-turban", "man-wearing-turban", "woman-wearing-turban", "person-with-skullcap",
            "woman-with-headscarf", "person-in-tuxedo", "man-in-tuxedo", "woman-in-tuxedo", "person-with-veil",
            "man-with-veil", "woman-with-veil", "pregnant-woman", "pregnant-man", "pregnant-person", "breast-feeding",
            "woman-feeding-baby", "man-feeding-baby", "person-feeding-baby", "baby-angel", "santa-claus", "mrs-claus",
            "mx-claus", "superhero", "man-superhero", "woman-superhero", "supervillain", "man-supervillain",
            "woman-supervillain", "mage", "man-mage", "woman-mage", "fairy", "man-fairy", "woman-fairy", "vampire",
            "man-vampire", "woman-vampire", "merperson", "merman", "mermaid", "elf", "man-elf", "woman-elf", "genie",
            "man-genie", "woman-genie", "zombie", "man-zombie", "woman-zombie", "troll", "hairy-creature",
            "person-getting-massage", "man-getting-massage", "woman-getting-massage", "person-getting-haircut",
            "man-getting-haircut", "woman-getting-haircut", "person-walking", "man-walking", "woman-walking",
            "person-walking-facing-right", "woman-walking-facing-right", "man-walking-facing-right",
            "person-standing", "man-standing", "woman-standing", "person-kneeling", "man-kneeling", "woman-kneeling",
            "person-kneeling-facing-right", "woman-kneeling-facing-right", "man-kneeling-facing-right",
            "person-with-white-cane", "person-with-white-cane-facing-right", "man-with-white-cane",
            "man-with-white-cane-facing-right", "woman-with-white-cane", "woman-with-white-cane-facing-right",
            "person-in-motorized-wheelchair", "person-in-motorized-wheelchair-facing-right",
            "man-in-motorized-wheelchair", "man-in-motorized-wheelchair-facing-right",
            "woman-in-motorized-wheelchair", "woman-in-motorized-wheelchair-facing-right",
            "person-in-manual-wheelchair", "person-in-manual-wheelchair-facing-right", "man-in-manual-wheelchair",
            "man-in-manual-wheelchair-facing-right", "woman-in-manual-wheelchair",
            "woman-in-manual-wheelchair-facing-right", "person-running", "man-running", "woman-running",
            "person-running-facing-right", "woman-running-facing-right", "man-running-facing-right", "ballet-dancer",
            "woman-dancing", "man-dancing", "person-in-suit-levitating", "people-with-bunny-ears",
            "men-with-bunny-ears", "women-with-bunny-ears", "person-in-steamy-room", "man-in-steamy-room",
            "woman-in-steamy-room", "person-climbing", "man-climbing", "woman-climbing", "person-fencing",
            "horse-racing", "skier", "snowboarder", "person-golfing", "man-golfing", "woman-golfing",
            "person-surfing", "man-surfing", "woman-surfing", "person-rowing-boat", "man-rowing-boat",
            "woman-rowing-boat", "person-swimming", "man-swimming", "woman-swimming", "person-bouncing-ball",
            "man-bouncing-ball", "woman-bouncing-ball", "person-lifting-weights", "man-lifting-weights",
            "woman-lifting-weights", "person-biking", "man-biking", "woman-biking", "person-mountain-biking",
            "man-mountain-biking", "woman-mountain-biking", "person-cartwheeling", "man-cartwheeling",
            "woman-cartwheeling", "people-wrestling", "men-wrestling", "women-wrestling", "person-playing-water-polo",
            "man-playing-water-polo", "woman-playing-water-polo", "person-playing-handball", "man-playing-handball",
            "woman-playing-handball", "person-juggling", "man-juggling", "woman-juggling", "person-in-lotus-position",
            "man-in-lotus-position", "woman-in-lotus-position", "person-taking-bath", "person-in-bed",
            "people-holding-hands", "women-holding-hands", "woman-and-man-holding-hands", "men-holding-hands", "kiss",
            "kiss-woman-man", "kiss-man-man", "kiss-woman-woman", "couple-with-heart", "couple-with-heart-woman-man",
            "couple-with-heart-man-man", "couple-with-heart-woman-woman", "family-man-woman-boy",
            "family-man-woman-girl", "family-man-woman-girl-boy", "family-man-woman-boy-boy",
            "family-man-woman-girl-girl", "family-man-man-boy", "family-man-man-girl", "family-man-man-girl-boy",
            "family-man-man-boy-boy", "family-man-man-girl-girl", "family-woman-woman-boy", "family-woman-woman-girl",
            "family-woman-woman-girl-boy", "family-woman-woman-boy-boy", "family-woman-woman-girl-girl",
            "family-man-boy", "family-man-boy-boy", "family-man-girl", "family-man-girl-boy", "family-man-girl-girl",
            "family-woman-boy", "family-woman-boy-boy", "family-woman-girl", "family-woman-girl-boy",
            "family-woman-girl-girl", "speaking-head", "bust-in-silhouette", "busts-in-silhouette", "people-hugging",
            "family", "family-adult-adult-child", "family-adult-adult-child-child", "family-adult-child",
            "family-adult-child-child", "footprints", "fingerprint",
            // Animals & Nature
            "monkey-face", "monkey", "gorilla", "orangutan", "dog-face", "dog", "guide-dog", "service-dog",
            "poodle", "wolf", "fox", "raccoon", "cat-face", "cat", "black-cat", "lion", "tiger-face", "tiger",
            "leopard", "horse-face", "moose", "donkey", "horse", "unicorn", "zebra", "deer", "bison",
            "cow-face", "ox", "water-buffalo", "cow", "pig-face", "pig", "boar", "pig-nose", "ram", "ewe",
            "goat", "camel", "two-hump-camel", "llama", "giraffe", "elephant", "mammoth", "rhinoceros",
            "hippopotamus", "mouse-face", "mouse", "rat", "hamster", "rabbit-face", "rabbit", "chipmunk",
            "beaver", "hedgehog", "bat", "bear", "polar-bear", "koala", "panda", "sloth", "otter", "skunk",
            "kangaroo", "badger", "paw-prints", "turkey", "chicken", "rooster", "hatching-chick", "baby-chick",
            "front-facing-baby-chick", "bird", "penguin", "dove", "eagle", "duck", "swan", "owl", "dodo",
            "feather", "flamingo", "peacock", "parrot", "wing", "black-bird", "goose", "phoenix", "frog",
            "crocodile", "turtle", "lizard", "snake", "dragon-face", "dragon", "sauropod", "t-rex",
            "spouting-whale", "whale", "dolphin", "orca", "seal", "fish", "tropical-fish", "blowfish", "shark",
            "octopus", "spiral-shell", "coral", "jellyfish", "crab", "lobster", "shrimp", "squid", "oyster",
            "snail", "butterfly", "bug", "ant", "honeybee", "beetle", "lady-beetle", "cricket", "cockroach",
            "spider", "spider-web", "scorpion", "mosquito", "fly", "worm", "microbe", "bouquet",
            "cherry-blossom", "white-flower", "lotus", "rosette", "rose", "wilted-flower", "hibiscus",
            "sunflower", "blossom", "tulip", "hyacinth", "seedling", "potted-plant", "evergreen-tree",
            "deciduous-tree", "palm-tree", "cactus", "sheaf-of-rice", "herb", "shamrock", "four-leaf-clover",
            "maple-leaf", "fallen-leaf", "leaf-fluttering-in-wind", "empty-nest", "nest-with-eggs", "mushroom",
            "leafless-tree",
            // Food & Drink
            "grapes", "melon", "watermelon", "tangerine", "lemon", "lime", "banana", "pineapple", "mango",
            "red-apple", "green-apple", "pear", "peach", "cherries", "strawberry", "blueberries", "kiwi-fruit",
            "tomato", "olive", "coconut", "avocado", "eggplant", "potato", "carrot", "ear-of-corn", "hot-pepper",
            "bell-pepper", "cucumber", "leafy-green", "broccoli", "garlic", "onion", "peanuts", "beans", "chestnut",
            "ginger-root", "pea-pod", "brown-mushroom", "root-vegetable", "bread", "croissant", "baguette-bread",
            "flatbread", "pretzel", "bagel", "pancakes", "waffle", "cheese-wedge", "meat-on-bone", "poultry-leg",
            "cut-of-meat", "bacon", "hamburger", "french-fries", "pizza", "hot-dog", "sandwich", "taco", "burrito",
            "tamale", "stuffed-flatbread", "falafel", "egg", "cooking", "shallow-pan-of-food", "pot-of-food",
            "fondue", "bowl-with-spoon", "green-salad", "popcorn", "butter", "salt", "canned-food", "bento-box",
            "rice-cracker", "rice-ball", "cooked-rice", "curry-rice", "steaming-bowl", "spaghetti",
            "roasted-sweet-potato", "oden", "sushi", "fried-shrimp", "fish-cake-with-swirl", "moon-cake", "dango",
            "dumpling", "fortune-cookie", "takeout-box", "soft-ice-cream", "shaved-ice", "ice-cream", "doughnut",
            "cookie", "birthday-cake", "shortcake", "cupcake", "pie", "chocolate-bar", "candy", "lollipop",
            "custard", "honey-pot", "baby-bottle", "glass-of-milk", "hot-beverage", "teapot",
            "teacup-without-handle", "sake", "bottle-with-popping-cork", "wine-glass", "cocktail-glass",
            "tropical-drink", "beer-mug", "clinking-beer-mugs", "clinking-glasses", "tumbler-glass",
            "pouring-liquid", "cup-with-straw", "bubble-tea", "beverage-box", "mate", "ice", "chopsticks",
            "fork-and-knife-with-plate", "fork-and-knife", "spoon", "kitchen-knife", "jar", "amphora",
            // Travel & Places
            "globe-showing-europe-africa", "globe-showing-americas", "globe-showing-asia-australia",
            "globe-with-meridians", "world-map", "map-of-japan", "compass", "snow-capped-mountain", "mountain",
            "landslide", "volcano", "mount-fuji", "camping", "beach-with-umbrella", "desert", "desert-island",
            "national-park", "stadium", "classical-building", "building-construction", "brick", "rock", "wood",
            "hut", "houses", "derelict-house", "house", "house-with-garden", "office-building",
            "japanese-post-office", "post-office", "hospital", "bank", "hotel", "love-hotel", "convenience-store",
            "school", "department-store", "factory", "japanese-castle", "castle", "wedding", "tokyo-tower",
            "statue-of-liberty", "church", "mosque", "hindu-temple", "synagogue", "shinto-shrine", "kaaba",
            "fountain", "tent", "foggy", "night-with-stars", "cityscape", "sunrise-over-mountains", "sunrise",
            "cityscape-at-dusk", "sunset", "bridge-at-night", "hot-springs", "carousel-horse", "playground-slide",
            "ferris-wheel", "roller-coaster", "barber-pole", "circus-tent", "locomotive", "railway-car",
            "high-speed-train", "bullet-train", "train", "metro", "light-rail", "station", "tram", "monorail",
            "mountain-railway", "tram-car", "bus", "oncoming-bus", "trolleybus", "minibus", "ambulance",
            "fire-engine", "police-car", "oncoming-police-car", "taxi", "oncoming-taxi", "automobile",
            "oncoming-automobile", "sport-utility-vehicle", "pickup-truck", "delivery-truck", "articulated-lorry",
            "tractor", "racing-car", "motorcycle", "motor-scooter", "manual-wheelchair", "motorized-wheelchair",
            "auto-rickshaw", "bicycle", "kick-scooter", "skateboard", "roller-skate", "bus-stop", "motorway",
            "railway-track", "oil-drum", "fuel-pump", "wheel", "police-car-light", "horizontal-traffic-light",
            "vertical-traffic-light", "stop-sign", "construction", "anchor", "ring-buoy", "sailboat", "canoe",
            "speedboat", "passenger-ship", "ferry", "motor-boat", "ship", "airplane", "small-airplane",
            "airplane-departure", "airplane-arrival", "parachute", "seat", "helicopter", "suspension-railway",
            "mountain-cableway", "aerial-tramway", "satellite", "rocket", "flying-saucer", "bellhop-bell",
            "luggage", "hourglass-done", "hourglass-not-done", "watch", "alarm-clock", "stopwatch", "timer-clock",
            "mantelpiece-clock", "twelve-o-clock", "twelve-thirty", "one-o-clock", "one-thirty", "two-o-clock",
            "two-thirty", "three-o-clock", "three-thirty", "four-o-clock", "four-thirty", "five-o-clock",
            "five-thirty", "six-o-clock", "six-thirty", "seven-o-clock", "seven-thirty", "eight-o-clock",
            "eight-thirty", "nine-o-clock", "nine-thirty", "ten-o-clock", "ten-thirty", "eleven-o-clock",
            "eleven-thirty", "new-moon", "waxing-crescent-moon", "first-quarter-moon", "waxing-gibbous-moon",
            "full-moon", "waning-gibbous-moon", "last-quarter-moon", "waning-crescent-moon", "crescent-moon",
            "new-moon-face", "first-quarter-moon-face", "last-quarter-moon-face", "thermometer", "sun",
            "full-moon-face", "sun-with-face", "ringed-planet", "star", "glowing-star", "shooting-star",
            "milky-way", "cloud", "sun-behind-cloud", "cloud-with-lightning-and-rain", "sun-behind-small-cloud",
            "sun-behind-large-cloud", "sun-behind-rain-cloud", "cloud-with-rain", "cloud-with-snow",
            "cloud-with-lightning", "tornado", "fog", "wind-face", "cyclone", "rainbow", "closed-umbrella",
            "umbrella", "umbrella-with-rain-drops", "umbrella-on-ground", "high-voltage", "snowflake", "snowman",
            "snowman-without-snow", "comet", "fire", "droplet", "water-wave",
            // Activities
            "jack-o-lantern", "christmas-tree", "fireworks", "sparkler", "firecracker", "sparkles", "balloon",
            "party-popper", "confetti-ball", "tanabata-tree", "pine-decoration", "japanese-dolls", "carp-streamer",
            "wind-chime", "moon-viewing-ceremony", "red-envelope", "ribbon", "wrapped-gift", "reminder-ribbon",
            "admission-tickets", "ticket", "military-medal", "trophy", "sports-medal", "1st-place-medal",
            "2nd-place-medal", "3rd-place-medal", "soccer-ball", "baseball", "softball", "basketball", "volleyball",
            "american-football", "rugby-football", "tennis", "flying-disc", "bowling", "cricket-game", "field-hockey",
            "ice-hockey", "lacrosse", "ping-pong", "badminton", "boxing-glove", "martial-arts-uniform", "goal-net",
            "flag-in-hole", "ice-skate", "fishing-pole", "diving-mask", "running-shirt", "skis", "sled",
            "curling-stone", "bullseye", "yo-yo", "kite", "water-pistol", "pool-8-ball", "crystal-ball", "magic-wand",
            "video-game", "joystick", "slot-machine", "game-die", "puzzle-piece", "teddy-bear", "pinata",
            "mirror-ball", "nesting-dolls", "spade-suit", "heart-suit", "diamond-suit", "club-suit", "chess-pawn",
            "joker", "mahjong-red-dragon", "flower-playing-cards", "performing-arts", "framed-picture",
            "artist-palette", "thread", "sewing-needle", "yarn", "knot",
            // Objects
            "glasses", "sunglasses", "goggles", "lab-coat", "safety-vest", "necktie", "t-shirt", "jeans", "scarf",
            "gloves", "coat", "socks", "dress", "kimono", "sari", "one-piece-swimsuit", "briefs", "shorts", "bikini",
            "woman-s-clothes", "folding-hand-fan", "purse", "handbag", "clutch-bag", "shopping-bags", "backpack",
            "thong-sandal", "man-s-shoe", "running-shoe", "hiking-boot", "flat-shoe", "high-heeled-shoe",
            "woman-s-sandal", "ballet-shoes", "woman-s-boot", "hair-pick", "crown", "woman-s-hat", "top-hat",
            "graduation-cap", "billed-cap", "military-helmet", "rescue-worker-s-helmet", "prayer-beads", "lipstick",
            "ring", "gem-stone", "muted-speaker", "speaker-low-volume", "speaker-medium-volume",
            "speaker-high-volume", "loudspeaker", "megaphone", "postal-horn", "bell", "bell-with-slash",
            "musical-score", "musical-note", "musical-notes", "studio-microphone", "level-slider", "control-knobs",
            "microphone", "headphone", "radio", "saxophone", "trumpet", "trombone", "accordion", "guitar",
            "musical-keyboard", "violin", "banjo", "drum", "long-drum", "maracas", "flute", "harp", "mobile-phone",
            "mobile-phone-with-arrow", "telephone", "telephone-receiver", "pager", "fax-machine", "battery",
            "low-battery", "electric-plug", "laptop", "desktop-computer", "printer", "keyboard", "computer-mouse",
            "trackball", "computer-disk", "floppy-disk", "optical-disk", "dvd", "abacus", "movie-camera",
            "film-frames", "film-projector", "clapper-board", "television", "camera", "camera-with-flash",
            "video-camera", "videocassette", "magnifying-glass-tilted-left", "magnifying-glass-tilted-right",
            "candle", "light-bulb", "flashlight", "red-paper-lantern", "diya-lamp", "notebook-with-decorative-cover",
            "closed-book", "open-book", "green-book", "blue-book", "orange-book", "books", "notebook", "ledger",
            "page-with-curl", "scroll", "page-facing-up", "newspaper", "rolled-up-newspaper", "bookmark-tabs",
            "bookmark", "label", "coin", "money-bag", "treasure-chest", "yen-banknote", "dollar-banknote",
            "euro-banknote", "pound-banknote", "money-with-wings", "credit-card", "receipt",
            "chart-increasing-with-yen", "envelope", "e-mail", "incoming-envelope", "envelope-with-arrow",
            "outbox-tray", "inbox-tray", "package", "closed-mailbox-with-raised-flag",
            "closed-mailbox-with-lowered-flag", "open-mailbox-with-raised-flag", "open-mailbox-with-lowered-flag",
            "postbox", "ballot-box-with-ballot", "pencil", "black-nib", "fountain-pen", "pen", "paintbrush", "crayon",
            "memo", "briefcase", "file-folder", "open-file-folder", "card-index-dividers", "calendar",
            "tear-off-calendar", "spiral-notepad", "spiral-calendar", "card-index", "chart-increasing",
            "chart-decreasing", "bar-chart", "clipboard", "pushpin", "round-pushpin", "paperclip",
            "linked-paperclips", "straight-ruler", "triangular-ruler", "scissors", "card-file-box", "file-cabinet",
            "wastebasket", "locked", "unlocked", "locked-with-pen", "locked-with-key", "key", "old-key", "hammer",
            "axe", "pick", "hammer-and-pick", "hammer-and-wrench", "dagger", "crossed-swords", "bomb", "boomerang",
            "bow-and-arrow", "shield", "carpentry-saw", "wrench", "screwdriver", "nut-and-bolt", "gear", "clamp",
            "balance-scale", "white-cane", "link", "broken-chain", "chains", "hook", "toolbox", "magnet", "ladder",
            "shovel", "alembic", "test-tube", "petri-dish", "dna", "microscope", "telescope", "satellite-antenna",
            "syringe", "drop-of-blood", "pill", "adhesive-bandage", "crutch", "stethoscope", "x-ray", "door",
            "elevator", "mirror", "window", "bed", "couch-and-lamp", "chair", "toilet", "plunger", "shower",
            "bathtub", "mouse-trap", "razor", "lotion-bottle", "safety-pin", "broom", "basket", "roll-of-paper",
            "bucket", "soap", "bubbles", "toothbrush", "sponge", "fire-extinguisher", "shopping-cart", "cigarette",
            "coffin", "headstone", "funeral-urn", "nazar-amulet", "hamsa", "moai", "placard", "identification-card",
            // Symbols
            "atm-sign", "litter-in-bin-sign", "potable-water", "wheelchair-symbol", "men-s-room",
            "women-s-room", "restroom", "baby-symbol", "water-closet", "passport-control", "customs",
            "baggage-claim", "left-luggage", "warning", "children-crossing", "no-entry", "prohibited",
            "no-bicycles", "no-smoking", "no-littering", "non-potable-water", "no-pedestrians",
            "no-mobile-phones", "no-one-under-eighteen", "radioactive", "biohazard", "up-arrow",
            "up-right-arrow", "right-arrow", "down-right-arrow", "down-arrow", "down-left-arrow",
            "left-arrow", "up-left-arrow", "up-down-arrow", "left-right-arrow", "right-arrow-curving-left",
            "left-arrow-curving-right", "right-arrow-curving-up", "right-arrow-curving-down",
            "clockwise-vertical-arrows", "counterclockwise-arrows-button", "back-arrow", "end-arrow",
            "on-arrow", "soon-arrow", "top-arrow", "place-of-worship", "atom-symbol", "om", "star-of-david",
            "wheel-of-dharma", "yin-yang", "latin-cross", "orthodox-cross", "star-and-crescent",
            "peace-symbol", "menorah", "dotted-six-pointed-star", "khanda", "aries", "taurus", "gemini",
            "cancer", "leo", "virgo", "libra", "scorpio", "sagittarius", "capricorn", "aquarius", "pisces",
            "ophiuchus", "shuffle-tracks-button", "repeat-button", "repeat-single-button", "play-button",
            "fast-forward-button", "next-track-button", "play-or-pause-button", "reverse-button",
            "fast-reverse-button", "last-track-button", "upwards-button", "fast-up-button",
            "downwards-button", "fast-down-button", "pause-button", "stop-button", "record-button",
            "eject-button", "cinema", "dim-button", "bright-button", "antenna-bars", "wireless",
            "vibration-mode", "mobile-phone-off", "female-sign", "male-sign", "transgender-symbol",
            "multiply", "plus", "minus", "divide", "heavy-equals-sign", "infinity", "double-exclamation-mark",
            "exclamation-question-mark", "red-question-mark", "white-question-mark", "white-exclamation-mark",
            "red-exclamation-mark", "wavy-dash", "currency-exchange", "heavy-dollar-sign", "medical-symbol",
            "recycling-symbol", "fleur-de-lis", "trident-emblem", "name-badge",
            "japanese-symbol-for-beginner", "hollow-red-circle", "check-mark-button", "check-box-with-check",
            "check-mark", "cross-mark", "cross-mark-button", "curly-loop", "double-curly-loop",
            "part-alternation-mark", "eight-spoked-asterisk", "eight-pointed-star", "sparkle", "copyright",
            "registered", "trade-mark", "splatter", "keycap-number-sign", "keycap-asterisk", "keycap-0",
            "keycap-1", "keycap-2", "keycap-3", "keycap-4", "keycap-5", "keycap-6", "keycap-7", "keycap-8",
            "keycap-9", "keycap-10", "input-latin-uppercase", "input-latin-lowercase", "input-numbers",
            "input-symbols", "input-latin-letters", "a-button", "ab-button", "b-button", "cl-button",
            "cool-button", "free-button", "information", "id-button", "circled-m", "new-button", "ng-button",
            "o-button", "ok-button", "p-button", "sos-button", "up-button", "vs-button",
            "japanese-here-button", "japanese-service-charge-button", "japanese-monthly-amount-button",
            "japanese-not-free-of-charge-button", "japanese-reserved-button", "japanese-bargain-button",
            "japanese-discount-button", "japanese-free-of-charge-button", "japanese-prohibited-button",
            "japanese-acceptable-button", "japanese-application-button", "japanese-passing-grade-button",
            "japanese-vacancy-button", "japanese-congratulations-button", "japanese-secret-button",
            "japanese-open-for-business-button", "japanese-no-vacancy-button", "red-circle", "orange-circle",
            "yellow-circle", "green-circle", "blue-circle", "purple-circle", "brown-circle", "black-circle",
            "white-circle", "red-square", "orange-square", "yellow-square", "green-square", "blue-square",
            "purple-square", "brown-square", "black-large-square", "white-large-square",
            "black-medium-square", "white-medium-square", "black-medium-small-square",
            "white-medium-small-square", "black-small-square", "white-small-square", "large-orange-diamond",
            "large-blue-diamond", "small-orange-diamond", "small-blue-diamond", "red-triangle-pointed-up",
            "red-triangle-pointed-down", "diamond-with-a-dot", "radio-button", "white-square-button",
            "black-square-button",
            // Added from LevelsToBeAdded/emojis (docs/LEVEL_PACK.md §3.34).
            "pair-telescope-star", "pair-mug-rain", "pair-kite-cloud", "pair-book-magnifier",
            "pair-turtle-traffic-light", "pair-jar-daisy", "pair-thermometer-snowflake", "pair-wheel-rainbow",
            "pair-compass-wave", "pair-violin-moon"
            }.Select(s => "emoji-" + s)
            // Added from LevelsToBeAdded/active-theme-expansion-2, -3, -4, -5, -6 and -7 (docs/LEVEL_PACK.md §3.34).
            .Concat(new[] { "emoji-scene-snail-tea-umbrella", "emoji-scene-penguin-compass-backpack",
                "emoji-scene-octopus-bagpipe-pineapple", "emoji-scene-robot-shades-ice-cream",
                "emoji-scene-paper-boat-boot-lightning", "emoji-scene-cactus-ticket-fast-train",
                "emoji-scene-sleeping-pear-stroller", "emoji-scene-mouse-kite-cheese",
                "emoji-scene-cat-flips-crescent-pancake", "emoji-scene-duck-paints-snowmans-scarf",
                "em3-hedgehog-magnet-buttons", "em3-squirrel-mushroom-umbrella", "em3-lantern-moth-note",
                "em3-frog-spool-ladder", "em3-banana-skate-traffic-light", "em3-dragon-telescope-bubble",
                "em3-crow-lemon-key", "em3-seal-under-towel", "em3-grasshopper-shoe-jump-rope",
                "em3-ant-cookie-stairs", "em4-duck-watermelon-fan", "em4-skating-moustache-cloud",
                "em4-beaver-bricks-to-moon", "em4-pepper-sunglasses-snow-wall", "em4-sparrow-in-open-candy-cane",
                "em4-raven-paints-mirror-star", "em4-coffee-filter-crab-hat", "em4-red-bean-glove",
                "em4-elephant-waters-music", "em4-giraffe-bouncing-color-socks", "em5-lamb-mutes-bell",
                "em5-ferret-balloon-leaf-stars", "em5-crab-sunflower-lighthouse", "em5-skating-pear-leaf-sail",
                "em5-umbrella-popcorn-cloud", "em5-bees-paint-yellow-path", "em5-panda-kettle-pinwheels",
                "em5-robot-lentil-potato-freckles", "em5-flamingo-shades-a-flowerpot",
                "em5-finned-sock-in-gum-bubble", "em6-inside-out-umbrella-sun", "em6-compass-ruler-pencil-triangle",
                "em6-climbing-shoe-chalk-mountain", "em6-hand-magnifier-and-stone", "em6-nap-crescents-and-mute",
                "em6-fragile-parcel-arrow-and-glass", "em6-leaf-charge-and-bicycle-route",
                "em6-brush-blank-canvas-three-drops", "em6-mirror-bow-handkerchief-bag",
                "em6-beach-bag-sunscreen-bottle-cap", "em7-face-slipped-round-glasses", "em7-face-deflating-cheeks",
                "em7-bird-inspecting-coin", "em7-face-crooked-paper-cap", "em7-face-half-open-zipper",
                "em7-face-heart-cheek-spot", "em7-alert-cat-raised-cap", "em7-warm-face-red-flask",
                "em7-shy-face-behind-letter", "em7-face-clip-and-stop-hand" }).ToArray();

        /// <summary>The People &amp; Body emojis Unicode gives skin tones (all it gives them, but the middle finger): each is a level in five tones.</summary>
        public static readonly string[] EmojiToneBases =
        {
            "waving-hand", "raised-back-of-hand", "hand-with-fingers-splayed", "raised-hand", "vulcan-salute",
            "rightwards-hand", "leftwards-hand", "palm-down-hand", "palm-up-hand", "leftwards-pushing-hand",
            "rightwards-pushing-hand", "ok-hand", "pinched-fingers", "pinching-hand", "victory-hand", "crossed-fingers",
            "hand-with-index-finger-and-thumb-crossed", "love-you-gesture", "sign-of-the-horns", "call-me-hand",
            "backhand-index-pointing-left", "backhand-index-pointing-right", "backhand-index-pointing-up",
            "backhand-index-pointing-down", "index-pointing-up", "index-pointing-at-the-viewer", "thumbs-up",
            "thumbs-down", "raised-fist", "oncoming-fist", "left-facing-fist", "right-facing-fist", "clapping-hands",
            "raising-hands", "heart-hands", "open-hands", "palms-up-together", "handshake", "folded-hands",
            "writing-hand", "nail-polish", "selfie", "flexed-biceps", "leg", "foot", "ear", "ear-with-hearing-aid",
            "nose", "baby", "child", "boy", "girl", "person", "person-blond-hair", "man", "person-beard", "man-beard",
            "woman-beard", "man-red-hair", "man-curly-hair", "man-white-hair", "man-bald", "woman", "woman-red-hair",
            "person-red-hair", "woman-curly-hair", "person-curly-hair", "woman-white-hair", "person-white-hair",
            "woman-bald", "person-bald", "woman-blond-hair", "man-blond-hair", "older-person", "old-man", "old-woman",
            "person-frowning", "man-frowning", "woman-frowning", "person-pouting", "man-pouting", "woman-pouting",
            "person-gesturing-no", "man-gesturing-no", "woman-gesturing-no", "person-gesturing-ok", "man-gesturing-ok",
            "woman-gesturing-ok", "person-tipping-hand", "man-tipping-hand", "woman-tipping-hand",
            "person-raising-hand", "man-raising-hand", "woman-raising-hand", "deaf-person", "deaf-man", "deaf-woman",
            "person-bowing", "man-bowing", "woman-bowing", "person-facepalming", "man-facepalming", "woman-facepalming",
            "person-shrugging", "man-shrugging", "woman-shrugging", "health-worker", "man-health-worker",
            "woman-health-worker", "student", "man-student", "woman-student", "teacher", "man-teacher", "woman-teacher",
            "judge", "man-judge", "woman-judge", "farmer", "man-farmer", "woman-farmer", "cook", "man-cook",
            "woman-cook", "mechanic", "man-mechanic", "woman-mechanic", "factory-worker", "man-factory-worker",
            "woman-factory-worker", "office-worker", "man-office-worker", "woman-office-worker", "scientist",
            "man-scientist", "woman-scientist", "technologist", "man-technologist", "woman-technologist", "singer",
            "man-singer", "woman-singer", "artist", "man-artist", "woman-artist", "pilot", "man-pilot", "woman-pilot",
            "astronaut", "man-astronaut", "woman-astronaut", "firefighter", "man-firefighter", "woman-firefighter",
            "police-officer", "man-police-officer", "woman-police-officer", "detective", "man-detective",
            "woman-detective", "guard", "man-guard", "woman-guard", "ninja", "construction-worker",
            "man-construction-worker", "woman-construction-worker", "person-with-crown", "prince", "princess",
            "person-wearing-turban", "man-wearing-turban", "woman-wearing-turban", "person-with-skullcap",
            "woman-with-headscarf", "person-in-tuxedo", "man-in-tuxedo", "woman-in-tuxedo", "person-with-veil",
            "man-with-veil", "woman-with-veil", "pregnant-woman", "pregnant-man", "pregnant-person", "breast-feeding",
            "woman-feeding-baby", "man-feeding-baby", "person-feeding-baby", "baby-angel", "santa-claus", "mrs-claus",
            "mx-claus", "superhero", "man-superhero", "woman-superhero", "supervillain", "man-supervillain",
            "woman-supervillain", "mage", "man-mage", "woman-mage", "fairy", "man-fairy", "woman-fairy", "vampire",
            "man-vampire", "woman-vampire", "merperson", "merman", "mermaid", "elf", "man-elf", "woman-elf",
            "person-getting-massage", "man-getting-massage", "woman-getting-massage", "person-getting-haircut",
            "man-getting-haircut", "woman-getting-haircut", "person-walking", "man-walking", "woman-walking",
            "person-walking-facing-right", "woman-walking-facing-right", "man-walking-facing-right", "person-standing",
            "man-standing", "woman-standing", "person-kneeling", "man-kneeling", "woman-kneeling",
            "person-kneeling-facing-right", "woman-kneeling-facing-right", "man-kneeling-facing-right",
            "person-with-white-cane", "person-with-white-cane-facing-right", "man-with-white-cane",
            "man-with-white-cane-facing-right", "woman-with-white-cane", "woman-with-white-cane-facing-right",
            "person-in-motorized-wheelchair", "person-in-motorized-wheelchair-facing-right",
            "man-in-motorized-wheelchair", "man-in-motorized-wheelchair-facing-right", "woman-in-motorized-wheelchair",
            "woman-in-motorized-wheelchair-facing-right", "person-in-manual-wheelchair",
            "person-in-manual-wheelchair-facing-right", "man-in-manual-wheelchair",
            "man-in-manual-wheelchair-facing-right", "woman-in-manual-wheelchair",
            "woman-in-manual-wheelchair-facing-right", "person-running", "man-running", "woman-running",
            "person-running-facing-right", "woman-running-facing-right", "man-running-facing-right", "ballet-dancer",
            "woman-dancing", "man-dancing", "person-in-suit-levitating", "people-with-bunny-ears",
            "men-with-bunny-ears", "women-with-bunny-ears", "person-in-steamy-room", "man-in-steamy-room",
            "woman-in-steamy-room", "person-climbing", "man-climbing", "woman-climbing", "horse-racing", "snowboarder",
            "person-golfing", "man-golfing", "woman-golfing", "person-surfing", "man-surfing", "woman-surfing",
            "person-rowing-boat", "man-rowing-boat", "woman-rowing-boat", "person-swimming", "man-swimming",
            "woman-swimming", "person-bouncing-ball", "man-bouncing-ball", "woman-bouncing-ball",
            "person-lifting-weights", "man-lifting-weights", "woman-lifting-weights", "person-biking", "man-biking",
            "woman-biking", "person-mountain-biking", "man-mountain-biking", "woman-mountain-biking",
            "person-cartwheeling", "man-cartwheeling", "woman-cartwheeling", "people-wrestling", "men-wrestling",
            "women-wrestling", "person-playing-water-polo", "man-playing-water-polo", "woman-playing-water-polo",
            "person-playing-handball", "man-playing-handball", "woman-playing-handball", "person-juggling",
            "man-juggling", "woman-juggling", "person-in-lotus-position", "man-in-lotus-position",
            "woman-in-lotus-position", "person-taking-bath", "person-in-bed", "people-holding-hands",
            "women-holding-hands", "woman-and-man-holding-hands", "men-holding-hands", "kiss", "kiss-woman-man",
            "kiss-man-man", "kiss-woman-woman", "couple-with-heart", "couple-with-heart-woman-man",
            "couple-with-heart-man-man", "couple-with-heart-woman-woman",
        };

        /// <summary>The Commute theme's levels, the easiest first.</summary>
        public static readonly string[] CommuteIds =
        {
            "passing-the-fare", "stop-request-button", "bus-host-service", "sleeping-passenger", "emergency-hammer", "transit-card",
            "hand-strap", "transit-token", "tactile-paving", "metro-map", "bus-luggage-hold", "timetable",
            "pier", "turnstile", "escalator", "standing-passengers", "priority-seat", "train-platform",
            "bike-share-dock", "route-number-sign", "emergency-brake-handle", "door-open-button", "platform-screen-door", "card-top-up-machine",
        };

        /// <summary>The UI Icons theme's levels, the easiest first.</summary>
        public static readonly string[] UiIconIds =
        {
            "fullscreen", "upload", "hotspot", "dark-mode", "undo", "screen-rotation",
            "download", "copy", "share", "loading-spinner", "redo", "cursor",
            "paste", "qr-code", "hamburger-menu", "nfc", "charging-icon", "toggle-switch",
            "bluetooth", "cloud-sync", "screenshot", "screen-record", "face-id", "power-button",
        };

        /// <summary>The Labels theme's levels, the easiest first.</summary>
        public static readonly string[] LabelIds =
        {
            "expiry-date", "dishwasher-safe", "organic-badge", "keep-out-of-sun", "green-dot", "gluten-free",
            "health-hazard", "this-side-up", "explosive", "flammable", "food-safe", "stacking-limit",
            "energy-label", "vegan-badge", "freezer-safe", "fragile", "battery-disposal", "lactose-free",
            "gas-under-pressure", "corrosive", "environmental-hazard", "keep-dry", "period-after-opening", "weee-bin",
        };

        /// <summary>The Morning theme's levels, the easiest first.</summary>
        public static readonly string[] MorningIds =
        {
            "buttoning-shirt", "push-ups", "shoehorn", "bed-hair", "feeding-birds", "combing-hair",
            "bread-hanger", "getting-dressed", "finding-slippers", "school-drop-off", "feeding-the-cat", "contact-lenses",
            "airing-the-room", "opening-curtains", "snooze-button", "face-washing", "searching-for-card", "unplugging-phone",
            "waiting-for-shuttle", "fogged-mirror", "morning-stretch", "making-breakfast", "checking-weather", "waking-up",
        };

        /// <summary>The Little Troubles theme's levels, the easiest first.</summary>
        public static readonly string[] LittleTroubleIds =
        {
            "puddle-splash", "upside-down-usb", "stuck-zipper", "water-cut", "stubbed-toe", "dripping-faucet",
            "broken-glass", "burnt-tongue", "no-internet", "flat-tire", "forgotten-password", "frozen-screen",
            "spilled-coffee", "caught-in-rain", "shoe-blister", "burnt-toast", "missed-dolmus", "torn-bag",
            "broken-elevator", "power-outage", "paper-jam", "long-queue", "locked-out", "paper-cut",
        };

        /// <summary>The Celebrations theme's levels, the easiest first.</summary>
        public static readonly string[] CelebrationIds =
        {
            "eid-al-adha", "wish-tree", "youth-day-torch", "wedding-dress", "henna-night", "holiday-shoes",
            "number-candles", "iftar-table", "kandil-simit", "housewarming-bread-salt", "nowruz-bonfire", "davul-zurna",
            "wedding-gold", "dis-bugdayi", "hand-kissing", "bridal-car", "ramadan-pide", "wedding-favor",
            "promise-ribbon-cutting", "salty-coffee", "lohusa-sherbet", "ashure", "halay-handkerchief", "engagement-tray",
        };

        /// <summary>The Barbershop theme's levels, the easiest first.</summary>
        public static readonly string[] BarbershopIds =
        {
            "shaving-foam", "neck-strip", "neck-duster", "cut-hair", "barber-cape", "threading",
            "hot-towel", "braid", "beard-trim", "kids-barber-seat", "barber-chair", "ear-hair-flame",
            "highlight-foils", "waxing", "razor-strop", "shaving-bowl", "hair-clipper", "hood-dryer",
            "shampoo-chair", "beard-oil", "hair-bun", "clipper-guards", "hair-dye-bowl", "hairstyle-poster",
        };

        /// <summary>The Grocery theme's levels, the easiest first.</summary>
        public static readonly string[] GroceryIds =
        {
            "ketchup", "mustard", "water-jug", "sugar-bag", "flour", "yeast-packet",
            "chewing-gum", "zip-bag", "semolina", "matches", "cling-film", "lentils",
            "olive-oil", "tahini-halva", "tea-packet", "coffee-jar", "chickpeas", "aluminium-foil",
            "chips-bag", "bulgur", "sunflower-oil", "paper-towel", "chili-flakes", "baking-powder",
        };

        /// <summary>The Hobbies theme's levels, the easiest first.</summary>
        public static readonly string[] HobbyIds =
        {
            "origami", "knitting-needles", "macrame", "birdhouse-building", "miniature-painting", "pyrography",
            "sand-art", "rc-car", "leatherwork", "model-airplane", "needle-felting", "terrarium",
            "cross-stitch", "crochet-hook", "embroidery-hoop", "beading", "paper-quilling", "linocut",
            "coin-album", "ebru-marbling", "darkroom", "scrapbooking", "painted-rocks", "stamp-album",
        };

        /// <summary>The Gym theme's levels, the easiest first.</summary>
        public static readonly string[] GymIds =
            new[] { "treadmill", "exercise-bike", "elliptical-trainer", "battle-ropes", "aerobic-step",
                "weight-bench", "exercise-ball", "yoga-mat", "leg-press", "kettlebell", "jump-rope",
                "resistance-band", "weight-plate", "squat-rack", "foam-roller", "medicine-ball", "pull-up-bar",
                "suspension-trainer", "protein-bar", "gym-bag", "protein-shaker", "ab-roller", "chalk-bag",
                "lifting-belt" }
                .Select(s => "gym-" + s).ToArray();

        /// <summary>The Symbols theme's levels, the easiest first.</summary>
        public static readonly string[] SymbolIds =
            new[] { "inverted-question-mark", "underscore", "enter-key", "vertical-bar", "comma", "guillemets",
                "section-sign", "pound-sign", "lira-sign", "hash-sign", "space-bar", "shift-key", "backtick",
                "rupee-sign", "round-brackets", "left-arrow-key", "ellipsis", "acute-accent", "semicolon",
                "question-mark", "plus-sign", "dollar-sign", "diaeresis", "equals-sign", "degree-sign", "control-key",
                "apostrophe", "menu-key", "colon", "ampersand", "exclamation-mark", "angle-brackets",
                "inverted-exclamation-mark", "down-arrow-key", "e-acute", "tilde", "period", "euro-sign",
                "up-arrow-key", "fn-key", "hyphen", "quotation-marks", "backslash", "at-sign", "asterisk", "tab-key",
                "right-arrow-key", "end-key", "yen-sign", "page-down-key", "caret", "percent-sign", "pilcrow",
                "function-keys", "one-half-sign", "scroll-lock-key", "page-up-key", "caps-lock-key", "backspace-key",
                "num-lock-key", "media-keys", "home-key", "slash", "alt-gr-key", "insert-key", "escape-key",
                "square-brackets", "delete-key", "alt-key", "pause-key", "print-screen-key", "curly-braces" }
                .Select(s => "sym-" + s).ToArray();

        /// <summary>Those emojis' levels in the five skin tones, -t1 (light) to -t5 (dark) (docs/LEVEL_PACK.md §3.34, Tools/level-art/draw_emoji_skin_tones.py).</summary>
        public static readonly string[] EmojiToneIds =
            EmojiToneBases.SelectMany(b => Enumerable.Range(1, 5).Select(t => $"emoji-{b}-t{t}")).ToArray();

        /// <summary>
        /// The 4060 levels added from LevelsToBeAdded (docs/LEVEL_PACK.md §3): its theme folders' 570, ten to a theme,
        /// active-theme-expansion-2, -3 and -4's 1780 and active-theme-expansion-5's, -6's and -7's 570 each, ten to a
        /// theme again, each among its theme's earlier levels by difficulty. Most of them are Easy, so a theme has more
        /// than two of them in a row on one step: the step-by-step rule holds for the earlier levels.
        /// </summary>
        public static readonly HashSet<string> AddedIds = new HashSet<string>
        {
            "air-motor-glider", "air-uncrewed-cargo-wing", "air-twin-fuselage-carrier",
            "air-scientific-observation-aircraft", "air-solar-powered-aircraft",
            "air-stratospheric-research-balloon", "air-vertical-tail-sitter", "air-experimental-canard-aircraft",
            "air-tandem-rotor-heavy-helicopter", "air-amphibious-ultralight",
            "apt-apron-markings", "apt-baggage-sorting-carousel", "apt-priority-access-gates",
            "apt-runway-turnoff-lights", "apt-flight-map-display", "apt-aircraft-stand-alignment-panel",
            "apt-terminal-moving-walkways", "apt-aircraft-fuel-service-truck", "apt-boarding-lounge-seating",
            "apt-rooftop-runway-observation-terrace",
            "park-bottle-knockdown-booth", "park-game-token-counter", "park-lake-fountain",
            "park-inflatable-ball-target", "park-carousel-platform-shadow", "park-climbing-ladder-prize-stand",
            "park-striped-slide-tower", "park-pulley-prize-cabinet", "park-illuminated-entrance-arch",
            "park-night-amusement-panorama",
            "animal-firefly", "animal-dragonfly", "animal-praying-mantis", "animal-stag-beetle",
            "animal-flying-squirrel", "animal-wombat", "animal-sugar-glider", "animal-echidna",
            "animal-kingfisher", "animal-shoebill",
            "arch-pendentive-vault", "arch-cantilever-staircase", "arch-flying-buttress",
            "arch-two-storey-arcaded-courtyard", "arch-conical-tomb-cross-section", "arch-square-plan-portico",
            "arch-fluted-column-order", "arch-shell-roof", "arch-coffered-ceiling", "arch-louvered-facade-module",
            "boat-hydrofoil", "boat-twin-hull-river-barge", "boat-cable-laying-ship",
            "boat-floating-crane-vessel", "boat-three-masted-schooner", "boat-oceanographic-vessel",
            "boat-canal-sidewheel-service-boat", "boat-sailing-trimaran", "boat-offshore-rescue-vessel",
            "boat-seabed-dredger",
            "building-lantern-greenhouse", "building-library-reading-room", "building-colorful-station-facade",
            "building-market-passage", "building-canal-house", "building-coastal-hangar",
            "building-ice-rink-dome", "building-water-tower", "building-arched-bank-facade",
            "building-wooden-opera-house",
            "vehicle-city-microcar", "vehicle-classic-station-wagon", "vehicle-sidecar-motorcycle",
            "vehicle-racing-service-van", "vehicle-long-nose-semi", "vehicle-pickup-and-trailer",
            "vehicle-road-line-painter", "vehicle-three-wheel-delivery-truck", "vehicle-amphibious-car",
            "vehicle-single-cab-track-maintainer",
            "cell-root-cap", "cell-wood-vessel-section", "cell-pollen-tube", "cell-leaf-mesophyll",
            "cell-goblet-cell", "cell-sensory-hair-cell", "cell-osteoclast", "cell-schwann-cell",
            "cell-striped-algal-colony", "cell-septate-fungal-hyphae",
            "clock-pendulum-mechanism", "clock-twenty-four-hour-dial", "clock-moon-phase-clock",
            "clock-nixie-tube-clock", "clock-world-time-display", "clock-rotating-disc-clock",
            "clock-ring-dial-clock", "clock-clock-tower-bell-gears", "clock-day-length-dial",
            "clock-astronomical-shadow-clock",
            "comm-morse-light-board", "comm-pneumatic-mail-tube", "comm-digital-call-panel",
            "comm-underwater-signal-buoy", "comm-semaphore-signal-tower", "comm-relay-station",
            "comm-electronic-message-board", "comm-satellite-earth-station", "comm-theatre-headset-line",
            "comm-fiber-light-signal-map",
            "pc-optical-disc-drive", "pc-flat-flex-data-cable", "pc-laptop-hinge-section",
            "pc-magnetic-tape-drive", "pc-graphics-card-fan-array", "pc-liquid-cooling-loop",
            "pc-shortcut-key-panel", "pc-backup-drive-tower", "pc-uninterruptible-power-unit",
            "pc-mini-computer-cluster",
            "construction-crawler-crane", "construction-tunnel-boring-machine", "construction-motor-scraper",
            "construction-mobile-rock-crusher", "construction-pile-load-test-press",
            "construction-hydraulic-concrete-wall-saw", "construction-asphalt-milling-machine",
            "construction-ride-on-power-trowel", "construction-site-compressor-trailer",
            "construction-vacuum-panel-lifter",
            "continent-alps-to-adriatic", "continent-nile-delta", "continent-andes-belt", "continent-great-lakes",
            "continent-mekong-delta", "continent-new-zealand-islands", "continent-greenland-fjords",
            "continent-madagascar-east-coast", "continent-himalayan-arc", "continent-indonesian-archipelago",
            "cmo-fluffy-nightlight", "cmo-bow-ears", "cmo-spring-feet", "cmo-marble-eyes",
            "cmo-cloud-fringe-child", "cmo-big-slippers", "cmo-cube-hat", "cmo-daisy-earring",
            "cmo-spinning-belly-pocket", "cmo-lantern-tail",
            "dino-allosaurus", "dino-oviraptor", "dino-compsognathus", "dino-therizinosaurus", "dino-carnotaurus",
            "dino-megalosaurus", "dino-protoceratops", "dino-styracosaurus", "dino-ouranosaurus",
            "dino-oviraptor-nest-section",
            "elm-dew-lizard", "elm-hourglass-beetle", "elm-ember-tortoise", "elm-mist-rabbit", "elm-coral-knight",
            "elm-iron-dust-ladybug", "elm-salt-shield-crab", "elm-moss-hood-giant", "elm-pyrite-grasshopper",
            "elm-rainbow-billfish",
            "emoji-pair-telescope-star", "emoji-pair-mug-rain", "emoji-pair-kite-cloud",
            "emoji-pair-book-magnifier", "emoji-pair-turtle-traffic-light", "emoji-pair-jar-daisy",
            "emoji-pair-thermometer-snowflake", "emoji-pair-wheel-rainbow", "emoji-pair-compass-wave",
            "emoji-pair-violin-moon",
            "energy-rooftop-solar-collector", "energy-parabolic-solar-trough", "energy-pumped-storage-section",
            "energy-flywheel-storage-module", "energy-heat-pump-cycle", "energy-fuel-cell-cutaway",
            "energy-thermoelectric-panel", "energy-floating-solar-farm", "energy-neighborhood-microgrid",
            "energy-gravity-storage-tower",
            "fac-foam-cutting-bench", "fac-label-printing-drum", "fac-transparent-mold-chamber",
            "fac-paint-line-hangers", "fac-stamping-die", "fac-oven-roller-line", "fac-parts-counting-tray",
            "fac-stacked-sieving-machine", "fac-folding-carton-feed-line", "fac-robot-inspection-cell",
            "flw-summer-snowflake", "flw-true-lily", "flw-lily-of-the-valley", "flw-freesia", "flw-crown-anemone",
            "flw-cosmos-flower", "flw-gerbera", "flw-camellia", "flw-zinnia", "flw-fuchsia",
            "food-baklava", "food-kol-boregi", "food-manti-bowl", "food-hummus-plate", "food-belgian-waffle",
            "food-cheese-ravioli", "food-samosa", "food-gyoza-fan", "food-marble-cake", "food-paella-pan",
            "fruit-starfruit", "fruit-quince", "fruit-loquat", "fruit-gooseberry", "fruit-redcurrant",
            "fruit-rambutan", "fruit-mangosteen", "fruit-cherimoya", "fruit-tamarind", "fruit-salak",
            "gdn-grafting-knife", "gdn-seedling-transplanting-spade", "gdn-soil-sieve",
            "gdn-seedling-marker-board", "gdn-pruning-saw", "gdn-leaf-basket", "gdn-raised-bed-kit",
            "gdn-drip-hose-distributor", "gdn-bamboo-trellis", "gdn-folding-cold-frame",
            "geometry-nonagon", "geometry-dodecagon", "geometry-annulus", "geometry-three-petal-rose",
            "geometry-cube-net", "geometry-tetrahedron", "geometry-octahedron", "geometry-ellipse-foci",
            "geometry-hemisphere-section", "geometry-icosahedron",
            "gft-medal-presentation-box", "gft-sealed-letter", "gft-compartment-tea-box",
            "gft-wooden-toy-box-gift", "gft-seashell-pouch", "gft-embroidered-pouch", "gft-group-photo-album",
            "gft-ceramic-gift-mug", "gft-jigsaw-gift-package", "gft-two-tone-folding-box",
            "halloween-pumpkin-mask-workshop", "halloween-bat-corridor", "halloween-witchs-bookshelf",
            "halloween-shadowy-greenhouse", "halloween-candy-corn-jar", "halloween-glowing-door-knocker",
            "halloween-foggy-gate-arch", "halloween-ghost-in-the-mirror", "halloween-orange-glass-lantern",
            "halloween-costume-shop-window",
            "hosp-pulse-oximeter", "hosp-ultrasound-cart", "hosp-rolling-privacy-screen", "hosp-suture-tray",
            "hosp-audiometry-booth", "hosp-digital-scale-platform", "hosp-adjustable-exam-chair",
            "hosp-ct-scanner-ring", "hosp-sterile-transport-case", "hosp-isolation-room-observation-window",
            "htl-room-number-wall-index", "htl-floor-plan-foldout-brochure", "htl-miniature-soap-basket",
            "htl-suite-key-envelope", "htl-lobby-umbrella-stand", "htl-luggage-weighing-area",
            "htl-quiet-vestibule-sign", "htl-reception-mail-cubbies", "htl-elevator-button-array",
            "htl-rooftop-garden-floor-plan",
            "music-kalimba", "music-ocarina", "music-baglama", "music-oud", "music-ney", "music-qanun",
            "music-kemence", "music-steelpan", "music-hurdy-gurdy", "music-glass-harmonica",
            "kit-manti-mold", "kit-pressure-cooker", "kit-bamboo-steamer-basket", "kit-salad-spinner",
            "kit-citrus-zester", "kit-strainer-ladle", "kit-cast-iron-grill", "kit-cake-ring-mold",
            "kit-fondue-set", "kit-cake-icing-turntable",
            "land-cargo-tricycle", "land-hand-pump-rail-draisine", "land-tracked-runway-maintenance-vehicle",
            "land-mobile-library", "land-articulated-city-bus", "land-travel-trailer", "land-desert-tour-bus",
            "land-shuttered-cargo-motorcycle", "land-double-deck-commuter-train",
            "land-side-opening-exhibition-vehicle",
            "lib-bookshelf-dividers", "lib-catalog-letter-blocks", "lib-childrens-corner-cushions",
            "lib-rotating-book-display", "lib-rare-book-cradle", "lib-multi-arm-reading-lamp",
            "lib-shelf-aisle-wall-plan", "lib-deep-shelf-ladder", "lib-book-preservation-box",
            "lib-book-return-conveyor",
            "math-greater-than-or-equal", "math-less-than-or-equal", "math-cube-root", "math-proportional-to",
            "math-product", "math-element-of", "math-intersection", "math-union", "math-subset",
            "math-logical-not",
            "mus-ceramic-fragment-reconstruction", "mus-plaster-frieze-panel", "mus-coin-drawer",
            "mus-spectrum-display-filter", "mus-carved-stone-seal", "mus-shadow-play-display",
            "mus-manuscript-page-layout", "mus-miniature-building-model", "mus-restoration-task-lamp",
            "mus-mechanical-figure-display",
            "myt-anka", "myt-kelpie", "myt-selkie", "myt-karakoncolos", "myt-tepegoz", "myt-tengu", "myt-bennu",
            "myt-naga-relief", "myt-makara", "myt-dream-deer",
            "nature-tide-pool", "nature-basalt-columns", "nature-sea-arch", "nature-blue-hole",
            "nature-salt-flat", "nature-meander", "nature-ice-cave", "nature-wind-sculpted-dunes",
            "nature-coral-atoll", "nature-hoodoo-spires",
            "newyear-paper-snowflake-chain", "newyear-snowy-village", "newyear-new-year-market-stall",
            "newyear-snowy-window-lights", "newyear-midnight-confetti-scene", "newyear-cookie-cutter-collection",
            "newyear-year-end-calendar-turn", "newyear-lighted-door-wreath", "newyear-ice-rink-clock",
            "newyear-rooftop-string-lights",
            "organ-biliary-tree", "organ-thymus", "organ-adrenal-glands", "organ-pituitary-gland",
            "organ-pineal-gland", "organ-parathyroid-glands", "organ-salivary-glands", "organ-tongue-surface",
            "organ-nasal-cavity-section", "organ-knee-joint-section",
            "planet-deimos", "planet-oberon", "planet-titania", "planet-ariel", "planet-umbriel", "planet-mimas",
            "planet-dione", "planet-rhea", "planet-iapetus", "planet-tethys",
            "plt-ginkgo", "plt-redwood", "plt-rubber-plant", "plt-prickly-pear-cactus", "plt-pilea",
            "plt-coffee-tree", "plt-dracaena", "plt-mint", "plt-rhubarb", "plt-sweet-potato-vine",
            "job-pastry-counter", "job-glassmakers-furnace", "job-carpenters-workbench", "job-potters-wheel",
            "job-library-bookbinding-bench", "job-cartographers-desk", "job-naval-engineers-desk",
            "job-stage-lighting-console", "job-watchmakers-tray", "job-museum-conservators-table",
            "pzl-domino-chain", "pzl-nine-mens-morris", "pzl-letter-wheel", "pzl-folding-cube-net",
            "pzl-edge-match-islands", "pzl-pentagram-paths", "pzl-color-wheel-lock", "pzl-number-shape-chain",
            "pzl-mirror-light-puzzle", "pzl-pattern-strips",
            "retro-pocket-handheld-console", "retro-stereo-cartridge", "retro-lever-mechanical-calculator",
            "retro-hand-crank-film-projector", "retro-portable-cd-player", "retro-picnic-radio",
            "retro-portable-writing-tablet", "retro-analog-mixer", "retro-pixel-watch-game",
            "retro-tabletop-token-changer",
            "robot-snake-robot", "robot-walking-frame-robot", "robot-riveting-robot",
            "robot-undersea-exploration-rover", "robot-window-cleaning-bot", "robot-maintenance-arm-pair",
            "robot-robot-insect-group", "robot-folding-exploration-robot", "robot-rail-camera-robot",
            "robot-robot-chess-table",
            "school-bead-abacus", "school-chalk-box", "school-rotating-letter-wheel",
            "school-half-open-classroom-blinds", "school-class-calendar-pockets",
            "school-paper-and-scissors-stand", "school-classroom-reading-rug", "school-felt-board-shapes",
            "school-audio-attendance-chart", "school-music-class-note-board",
            "sea-cuttlefish", "sea-leafy-seadragon", "sea-sea-cucumber", "sea-lionfish", "sea-balloon-jellyfish",
            "sea-horseshoe-crab", "sea-nautilus", "sea-mantis-shrimp", "sea-sand-dollar", "sea-boxfish",
            "sky-sun-dogs", "sky-nacreous-clouds", "sky-lenticular-cloud", "sky-twilight-rays",
            "sky-star-trail-arc", "sky-noctilucent-clouds", "sky-winged-seed-shower", "sky-lunar-halo",
            "sky-blue-hour-horizon", "sky-undulating-cloud-deck",
            "space-binary-star", "space-ring-nebula-shell", "space-spiral-galaxy-pair",
            "space-star-formation-ring", "space-gravitational-lens", "space-interstellar-dust-pillars",
            "space-binary-asteroid", "space-galactic-arm-gaps", "space-polar-orbits",
            "space-double-shadow-transit",
            "craft-cubesat", "craft-lunar-orbit-ring", "craft-space-telescope-mirror",
            "craft-rotating-habitat-module", "craft-deep-space-antenna-craft", "craft-lunar-polar-landing-base",
            "craft-sample-return-capsule", "craft-gas-giant-atmosphere-probe",
            "craft-orbital-maintenance-platform", "craft-icy-moon-surface-robot",
            "sport-archery-target-range", "sport-fencing-piste", "sport-rowing-race-lane", "sport-curling-house",
            "sport-cricket-wickets", "sport-baseball-diamond", "sport-rugby-posts", "sport-climbing-wall",
            "sport-cycle-velodrome", "sport-jumping-hurdles",
            "toy-balance-tower", "toy-string-bear-puppet", "toy-marble-run", "toy-magnetic-drawing-board",
            "toy-wooden-train-bridge", "toy-wooden-gliding-game", "toy-rope-step-toy", "toy-overhead-ring-toss",
            "toy-funhouse-mirror-robot", "toy-cardboard-puppet-theatre",
            "sign-end-of-loose-gravel", "sign-left-lane-ends", "sign-end-of-road-works", "sign-escape-ramp",
            "sign-avalanche-zone", "sign-advance-cycle-box", "sign-motorway-diversion-board",
            "sign-ev-charging-direction", "sign-road-checkpoint-direction", "sign-variable-speed-display",
            "uni-specimen-transport-cart", "uni-seminar-seating-plan", "uni-campus-direction-board",
            "uni-observatory-dome-console", "uni-student-society-poster", "uni-greenhouse-data-panel",
            "uni-workshop-laser-table", "uni-campus-rainwater-plan", "uni-geology-field-bag",
            "uni-campus-exhibition-corridor",
            "vegetable-kohlrabi", "vegetable-romanesco", "vegetable-swiss-chard", "vegetable-okra",
            "vegetable-fennel-bulb", "vegetable-jerusalem-artichoke", "vegetable-watercress",
            "vegetable-purple-sweet-potato", "vegetable-celeriac-cross-section", "vegetable-turnip-greens-bunch",
            "weather-dew-leaf", "weather-doppler-radar", "weather-cold-front-map", "weather-warm-front-map",
            "weather-wind-direction-map", "weather-shower-front", "weather-meeting-fronts", "weather-rain-shadow",
            "weather-temperature-inversion", "weather-cloud-base-profile",
            "zoo-bongo-antelope", "zoo-silverback-gorilla", "zoo-white-rhinoceros", "zoo-musk-ox",
            "zoo-saiga-antelope", "zoo-dhole", "zoo-arctic-wolf", "zoo-red-crowned-crane", "zoo-fossa",
            "zoo-gerenuk",
            // active-theme-expansion-2, -3 and -4: thirty to a theme (twenty for Cute Monsters, Element Monsters and Puzzles),
            // and Numbers' hundred Roman numerals.
            "air-three-blade-propeller-plane", "air-asymmetric-experimental-aircraft",
            "air-round-wing-experimental-aircraft", "air-delta-wing-research-aircraft", "air-annular-wing-concept",
            "air-pusher-propeller-sport-aircraft", "air-rear-engine-trijet", "air-nose-loading-cargo-plane",
            "air-bubble-cockpit-observation-helicopter", "air-civil-coaxial-helicopter", "af3-four-wheel-cyclocopter",
            "af3-intermeshing-rotors", "af3-wingless-lifting-body", "af3-forward-swept-wing",
            "af3-strut-braced-long-wing", "af3-folding-wingtip-airliner", "af3-hybrid-envelope-airship",
            "af3-ducted-prop-air-taxi", "af3-polar-skiplane", "af3-twin-boom-survey-plane",
            "ai4-three-surface-test-aircraft", "ai4-high-wing-cargo-glider", "ai4-tailless-electric-glider",
            "ai4-tandem-wing-research-aircraft", "ai4-tethered-observation-balloon", "ai4-solar-cowl-research-drone",
            "ai4-glider-red-tow-rope", "ai4-simulator-instructor-cutaway", "ai4-ground-effect-twin-fans",
            "ai4-weather-probe-airbag-carrier",
            "apt-boarding-gate-kiosk", "apt-lost-baggage-shelf", "apt-arrivals-welcome-bench",
            "apt-terminal-visitor-welcome-display", "apt-runway-approach-light-row", "apt-apron-ground-power-cart",
            "apt-wing-deicing-truck", "apt-runway-inspection-top-view", "apt-terminal-bus-shelter",
            "apt-baggage-container-loader", "ap3-approach-angle-lights", "ap3-cabin-luggage-sizer",
            "ap3-counterweighted-locker", "ap3-transfer-corridor-stripe", "ap3-access-ramp-aircraft-lift",
            "ap3-oversize-ski-rack", "ap3-gate-runway-play-model", "ap3-chocked-aircraft-wheel",
            "ap3-pushback-towbar-cones", "ap3-rainwater-parking-canopy", "ap4-gate-change-board",
            "ap4-domestic-international-wayfinding", "ap4-nested-loan-wheelchairs", "ap4-wheel-rim-section-rack",
            "ap4-flatbed-baggage-cart", "ap4-aircraft-cleaning-platform", "ap4-ground-air-conditioning-hose",
            "ap4-return-tray-lower-conveyor", "ap4-runway-visibility-sensor-heads",
            "ap4-quiet-departures-waiting-zone",
            "park-duck-water-race", "park-magic-act-stage", "park-jumping-frog-ride", "park-tilting-funhouse-tunnel",
            "park-interactive-projection-floor", "park-wristband-check-stand", "park-fair-poster-photo-booth",
            "park-spiral-potato-stall", "park-raised-water-channel-table", "park-multi-level-climbing-net",
            "am3-pedal-loop", "am3-counter-rotating-cabins", "am3-rotating-drum-room", "am3-rope-pull-mini-raft",
            "am3-light-up-rhythm-wall", "am3-padded-jump-lanes", "am3-rotating-platform-game",
            "am3-toy-fish-obstacle", "am3-soft-ball-basket-drop", "am3-foam-pit-ring-course",
            "am4-cranked-planet-parade", "am4-striped-foosball-ball-window", "am4-arena-light-pedals",
            "am4-mirror-infinity-tunnel", "am4-animal-height-marker", "am4-rotary-exit-gate",
            "am4-mechanical-fairground-organ", "am4-foam-kart-ramp", "am4-double-deck-park-cabin",
            "am4-wire-loop-skill-game",
            "animal-aardvark", "animal-winter-stoat", "animal-spectacled-bear", "animal-peacock",
            "animal-striped-skunk", "animal-long-tailed-chinchilla", "animal-scarlet-ibis", "animal-sun-moth",
            "animal-millipede", "animal-leaf-tailed-gecko", "an3-marmoset-ear-tufts", "an3-jerboa-leap",
            "an3-star-nosed-mole", "an3-tasmanian-devil-chest-stripe", "an3-kakapo-face-disc",
            "an3-flying-fox-wing-cape", "an3-long-eared-hedgehog", "an3-kiwi-long-bill", "an3-blue-footed-booby",
            "an3-leaf-insect-veins", "an4-honey-badger-silver-mantle", "an4-numbat-tapered-stripes",
            "an4-gharial-snout-bulb", "an4-secretary-bird-quills", "an4-giant-anteater-sweep-tail",
            "an4-dik-dik-pointed-nose", "an4-spotted-quoll", "an4-dormouse-branch-tail", "an4-draco-fanned-patagium",
            "an4-viper-dorsal-zigzag",
            "arch-muqarnas-niche", "arch-groin-vault", "arch-sawtooth-beam-roof", "arch-timber-lattice-truss",
            "arch-perforated-brick-screen", "arch-freestanding-spiral-ramp", "arch-clerestory-basilica-section",
            "arch-double-skin-facade", "arch-inverted-foundation-arch", "arch-suspended-tensile-membrane",
            "ar3-pointed-arch-centering", "ar3-reciprocal-timber-beams", "ar3-beam-bearing-corbel",
            "ar3-courtyard-light-well", "ar3-folded-concrete-plate-roof", "ar3-seismic-joint-blocks",
            "ar3-hyperbolic-paraboloid-roof", "ar3-layered-base-isolator", "ar3-rammed-earth-layers",
            "ar3-overlapping-roof-tile-section", "ar4-radial-keystone-arch", "ar4-alternating-brick-limestone",
            "ar4-diagonal-timber-floor", "ar4-metal-stone-shadow-joint", "ar4-cantilever-corner-window",
            "ar4-ribbed-dome-crown", "ar4-king-post-roof-truss", "ar4-cistern-column-bases",
            "ar4-concealed-valley-gutter", "ar4-gridshell-corner-forces",
            "boat-bow-ramp-roro", "boat-double-ended-car-ferry", "boat-sailing-dory", "boat-wing-sail-racer",
            "boat-polynesian-outrigger-canoe", "boat-high-freeboard-pilot-boat", "boat-harbor-fireboat",
            "boat-semi-submersible-observation-boat", "boat-glass-bottom-tour-boat", "boat-buoy-service-vessel",
            "bo3-black-sea-taka", "bo3-round-wicker-coracle", "bo3-nile-felucca", "bo3-baltic-three-runner-yacht",
            "bo3-inuit-umiak", "bo3-log-sorting-workboat", "bo3-wave-service-catamaran", "bo3-evacuation-slide-ship",
            "bo3-squid-fishing-lights", "bo3-harbor-litter-skimmer", "bo4-thames-sailing-barge",
            "bo4-stern-lifeboat-fish-processor", "bo4-titicaca-reed-boat", "bo4-red-batten-junk",
            "bo4-self-righting-river-escort", "bo4-ponton-tow-boat", "bo4-mussel-harvest-hatches",
            "bo4-stern-ramp-buoy-service", "bo4-coastal-freighter-deck-cranes", "bo4-folding-research-raft-outriggers",
            "building-public-bath-domes", "building-alpine-a-frame-shelter", "building-terraced-fish-market",
            "building-coastal-weather-station", "building-fire-lookout-hut", "building-striped-facade-city-hall",
            "building-grain-silos", "building-old-river-customs-house", "building-round-roof-fishing-coop",
            "building-arcaded-bakery-building", "bu3-north-light-art-studio", "bu3-lifeguard-balcony-station",
            "bu3-aviary-colorful-bays", "bu3-mountain-rotating-observatory", "bu3-earth-covered-cellar-entry",
            "bu3-urban-pump-station", "bu3-dormitory-cross-stairs", "bu3-riding-arena-opening-facade",
            "bu3-fruit-drying-workshop", "bu3-corner-civil-wedding-hall", "bu4-hillside-music-rehearsal-room",
            "bu4-leaf-canopy-nursery-store", "bu4-outdoor-cinema-ticket-kiosk", "bu4-striped-brick-laundromat",
            "bu4-olive-mill-glass-courtyard", "bu4-curved-roof-greenhouse-cafe", "bu4-floating-water-gauge-house",
            "bu4-stepped-mountain-visitor-center", "bu4-open-coastal-reading-pavilion",
            "bu4-arched-coastal-fishing-huts",
            "vehicle-gullwing-coupe", "vehicle-fastback-coupe", "vehicle-popup-headlight-sportscar",
            "vehicle-targa-sportscar", "vehicle-glass-roof-ev-hatchback", "vehicle-open-top-beach-van",
            "vehicle-ski-roof-car", "vehicle-ev-front-trunk", "vehicle-glass-canopy-ceremonial-car",
            "vehicle-short-bed-crew-cab", "ca3-teardrop-fender-car", "ca3-exposed-engine-hot-rod",
            "ca3-front-entry-cabin-car", "ca3-split-rear-window-coupe", "ca3-camp-kitchen-car",
            "ca3-salt-flat-streamliner", "ca3-vintage-half-track", "ca3-tandem-two-seat-car",
            "ca3-exoskeleton-track-car", "ca3-short-wheelbase-forward-doors", "ca4-rear-spare-touring-car",
            "ca4-sliding-ev-battery-tray", "ca4-split-tailgate-wagon", "ca4-reversible-ev-rear-seats",
            "ca4-rally-roof-spare-cradle", "ca4-two-way-driver-cabin", "ca4-barchetta-twin-racing-screens",
            "ca4-low-floor-access-platform", "ca4-raised-liftback-hatch", "ca4-roof-observation-bubble",
            "cell-cone-photoreceptor", "cell-melanocyte-branches", "cell-plasma-cell", "cell-enterocyte-brush-border",
            "cell-hepatocyte-lipid-droplets", "cell-cartilage-lacuna", "cell-cardiac-cell-junction",
            "cell-onion-epidermis-vacuole", "cell-sieve-tube-companion", "cell-volvox-colony",
            "ce3-motor-axon-terminal", "ce3-micrasterias-desmid", "ce3-rod-photoreceptor",
            "ce3-stellate-leaf-trichome", "ce3-taste-bud-cells", "ce3-branching-astrocyte",
            "ce3-multinucleated-myotube", "ce3-pancreatic-islet", "ce3-outer-root-sheath", "ce3-endothelial-lining",
            "ce4-interlocking-podocyte-feet", "ce4-enamel-facing-ameloblasts", "ce4-megakaryocyte-platelets",
            "ce4-raised-pollen-exine", "ce4-carrot-chromoplast-clusters", "ce4-ringed-amyloplast-grain",
            "ce4-bamboo-thick-wall-fibers", "ce4-leaf-hydathode-droplet", "ce4-sponge-collar-cell",
            "ce4-squid-chromatophore-sac",
            "clock-binary-led-clock", "clock-swim-split-start-clock", "clock-open-seconds-chronograph",
            "clock-half-hour-work-counter", "clock-color-sector-visual-timer", "clock-tide-dial",
            "clock-linear-strip-clock", "clock-mainspring-barrel-section", "clock-rotating-time-blocks",
            "clock-three-dial-regulator", "cl3-marble-clock-ramps", "cl3-tilted-equatorial-dial",
            "cl3-chain-weight-clock", "cl3-oil-lamp-reservoir-clock", "cl3-rising-liquid-digits",
            "cl3-mirrored-barber-clock", "cl3-word-matrix-clock", "cl3-quartz-fork-cutaway",
            "cl3-nocturnal-star-dial", "cl3-weekday-single-hand", "cl4-world-time-city-ring",
            "cl4-hourly-color-flag-clock", "cl4-annual-calendar-scroll", "cl4-station-minute-light-ring",
            "cl4-escapement-fork-closeup", "cl4-electric-step-seconds-coil", "cl4-experiment-wide-swing-pendulum",
            "cl4-morning-evening-alarm-hands", "cl4-rear-winding-drive-ring", "cl4-digital-sun-shade-day-ring",
            "comm-carbon-microphone-section", "comm-magneto-wall-phone", "comm-accessible-communication-tablet",
            "comm-lighthouse-flash-pattern", "comm-punched-telegraph-tape", "comm-conference-speaker-station",
            "comm-sign-language-video-screen", "comm-portable-live-caption-display",
            "comm-transit-stop-announcement-speaker", "comm-stage-cue-light-panel", "cm3-rising-rail-semaphore",
            "cm3-braille-direction-strip", "cm3-bridge-speaking-tube", "cm3-printed-call-code",
            "cm3-foldable-rescue-ground-marker", "cm3-vibrating-rhythm-band", "cm3-stadium-megaphone",
            "cm3-lifeguard-folding-board", "cm3-pull-cord-chime", "cm3-picture-choice-wheel",
            "cm4-whispering-benches-dishes", "cm4-bilingual-queue-display", "cm4-removable-bus-stop-card",
            "cm4-interpretation-receiver-dial", "cm4-analog-note-drum", "cm4-two-texture-cane-route",
            "cm4-underwater-hand-signal-card", "cm4-exhibit-induction-loop", "cm4-tactile-and-written-park-map",
            "cm4-handheld-dictation-unit",
            "pc-modular-docking-station", "pc-rotating-eink-notepad", "pc-expansion-slots-and-case",
            "pc-portrait-monitor-stand", "pc-keyboard-switch-cross-section", "pc-stylus-charging-dock",
            "pc-sliding-data-center-drive-tray", "pc-numbered-cable-patch-panel", "pc-modular-cpu-cooling-tower",
            "pc-kvm-display-switch", "cp3-processor-vapor-chamber", "cp3-block-cursor-terminal",
            "cp3-optical-mouse-section", "cp3-haptic-pressure-zones", "cp3-curved-audio-display",
            "cp3-dual-button-trackball", "cp3-dot-matrix-ribbon-path", "cp3-rotating-digitizer-dial",
            "cp3-multi-display-controller", "cp3-rugged-solar-field-terminal", "cp4-side-hinged-webcam-slider",
            "cp4-video-cut-join-timeline", "cp4-film-negative-rail-scanner", "cp4-thermal-transfer-label-head",
            "cp4-single-switch-screen-keyboard", "cp4-encoder-waveform-display", "cp4-keyboard-cork-underlay",
            "cp4-dual-keyboard-light-channels", "cp4-power-and-ready-lamps", "cp4-paired-color-calibration-cards",
            "construction-tripod-total-station", "construction-rotary-laser-level",
            "construction-mini-concrete-carrier", "construction-plate-compactor", "construction-trench-roller",
            "construction-rebar-tying-tool", "construction-slipform-paver", "construction-mortar-silo-pump",
            "construction-panel-scaffold-cart", "construction-sod-roll-layer", "ct3-diaphragm-wall-grab",
            "ct3-tunnel-steel-ribs", "ct3-sandbag-cofferdam", "ct3-concrete-compression-press",
            "ct3-roof-insulation-cart", "ct3-corner-waterstop", "ct3-precast-beam-spreader", "ct3-auger-rebar-cage",
            "ct3-underpinning-needle-beams", "ct3-inflated-form-concrete-shell", "cn4-articulated-facade-lift",
            "cn4-modular-trench-box", "cn4-bolted-formwork-corner", "cn4-scissor-block-grab",
            "cn4-panel-storage-a-frame", "cn4-wall-formwork-tie-rods", "cn4-excavation-paint-stakes",
            "cn4-telescoping-corridor-scaffold", "cn4-floating-floor-felt", "cn4-glass-block-mortar",
            "continent-baltic-sea-coasts", "continent-red-sea-rift", "continent-bay-of-bengal",
            "continent-gulf-of-california", "continent-yucatan-peninsula", "continent-four-main-japanese-islands",
            "continent-caucasus-mountain-belt", "continent-danube-basin", "continent-titicaca-basin",
            "continent-great-dividing-range", "co3-horn-of-africa", "co3-hormuz-strait", "co3-bering-strait",
            "co3-canadian-arctic-straits", "co3-patagonia-fjords", "co3-korea-east-coast", "co3-sicily-messina",
            "co3-congo-forest-basin", "co3-papua-torres", "co3-antarctic-peninsula", "co4-gibraltar-strait",
            "co4-suez-passage", "co4-tibesti-relief", "co4-aral-two-periods", "co4-atacama-coastal-belt",
            "co4-marajo-amazon-mouth", "co4-rhine-delta-north-sea", "co4-california-channel-islands",
            "co4-zagros-parallel-ridges", "co4-betsiboka-estuary",
            "cmo-backpack-diagonal-walker", "cmo-button-elbow", "cmo-bubble-head-carrier",
            "cmo-yellow-striped-rain-boots", "cmo-zipper-pull-spines", "cmo-fogged-glasses-shrinker",
            "cmo-pencil-case-ears", "cmo-four-finger-fan-bearer", "cmo-little-belly-bell",
            "cmo-scarf-wrapped-kite-collector", "cu4-rainwater-three-cups", "cu4-suction-cup-cheeks",
            "cu4-triangle-cushion-hideout", "cu4-painting-its-shadow", "cu4-upside-down-bead-maze",
            "cu4-sock-busker-crescent", "cu4-paper-snow-clown", "cu4-balloon-ceiling-spots", "cu4-sticky-note-heart",
            "cu4-ribbon-cardboard-elevator",
            "dino-corythosaurus", "dino-amargasaurus", "dino-mamenchisaurus", "dino-plateosaurus",
            "dino-pachyrhinosaurus", "dino-nigersaurus", "dino-microraptor", "dino-australovenator",
            "dino-dinosaur-bone-bed", "dino-dinosaur-vertebrae", "di3-dilophosaurus-twin-crests",
            "di3-deinocheirus-duck-bill", "di3-kosmoceratops-crown", "di3-kentrosaurus-shoulder-spikes",
            "di3-muttaburrasaurus-nasal-profile", "di3-yi-qi-membrane-wings", "di3-herrerasaurus-hind-legs",
            "di3-caudipteryx-tail-fan", "di3-sinosauropteryx-feathers", "di3-psittacosaurus-tail-bristles",
            "di4-borealopelta-armor-and-spike", "di4-yutyrannus-feathered-head", "di4-mononykus-single-claw",
            "di4-concavenator-back-hump", "di4-sauropelta-neck-spikes", "di4-shunosaurus-tail-club",
            "di4-masiakasaurus-forward-teeth", "di4-udanoceratops-deep-jaw", "di4-baryonyx-snout-thumb-claw",
            "di4-heterodontosaurus-varied-teeth",
            "elm-clay-shell-mole", "elm-pumice-elephant-calf", "elm-amber-mane-lion", "elm-mica-scale-salamander",
            "elm-frost-beard-rock-hyrax", "elm-coal-scale-weasel", "elm-quartz-toothed-mountain-goat",
            "elm-shattered-slate-fin-perch", "elm-bubble-jointed-flamingo", "elm-paper-thin-rock-wing-pigeon",
            "elm4-salt-prism-seahorse", "elm4-frozen-bubble-ostrich", "elm4-clay-marble-hedgehog",
            "elm4-ice-lens-cyclops-frog", "elm4-pumice-ring-turtle", "elm4-copper-foil-bat", "elm4-pumice-nosed-seal",
            "elm4-silver-droplet-scorpion", "elm4-salt-crusted-desert-crane", "elm4-stepped-bubble-glass-locust",
            "emoji-scene-snail-tea-umbrella", "emoji-scene-penguin-compass-backpack",
            "emoji-scene-octopus-bagpipe-pineapple", "emoji-scene-robot-shades-ice-cream",
            "emoji-scene-paper-boat-boot-lightning", "emoji-scene-cactus-ticket-fast-train",
            "emoji-scene-sleeping-pear-stroller", "emoji-scene-mouse-kite-cheese",
            "emoji-scene-cat-flips-crescent-pancake", "emoji-scene-duck-paints-snowmans-scarf",
            "em3-hedgehog-magnet-buttons", "em3-squirrel-mushroom-umbrella", "em3-lantern-moth-note",
            "em3-frog-spool-ladder", "em3-banana-skate-traffic-light", "em3-dragon-telescope-bubble",
            "em3-crow-lemon-key", "em3-seal-under-towel", "em3-grasshopper-shoe-jump-rope", "em3-ant-cookie-stairs",
            "em4-duck-watermelon-fan", "em4-skating-moustache-cloud", "em4-beaver-bricks-to-moon",
            "em4-pepper-sunglasses-snow-wall", "em4-sparrow-in-open-candy-cane", "em4-raven-paints-mirror-star",
            "em4-coffee-filter-crab-hat", "em4-red-bean-glove", "em4-elephant-waters-music",
            "em4-giraffe-bouncing-color-socks",
            "energy-vertical-axis-turbine", "energy-underground-hot-water-store", "energy-molten-salt-solar-tower",
            "energy-shoreline-oscillating-water-column", "energy-compressed-air-storage", "energy-pedal-dynamo",
            "energy-flow-battery-tanks", "energy-regenerative-braking-display", "energy-district-heating-main",
            "energy-heat-storage-bricks", "en3-solar-chimney-collector", "en3-archimedes-screw-fish-pass",
            "en3-piezoelectric-cantilever", "en3-organic-rankine-cycle", "en3-osmotic-membrane",
            "en3-wave-overtopping-basin", "en3-hinged-wave-flap", "en3-deep-lake-cooling",
            "en3-phase-change-roof-panels", "en3-lens-solar-cooker", "en4-bidirectional-meter-day-night",
            "en4-crossflow-heat-recovery", "en4-vertical-ground-loop-pairs", "en4-low-head-weir-turbine",
            "en4-thin-film-cell-layers", "en4-day-night-demand-curve", "en4-facade-shading-sun-angles",
            "en4-funicular-counterbalanced-cars", "en4-evaporative-cooling-tower", "en4-campus-cogeneration-flow",
            "fac-bottle-capping-table", "fac-sheet-metal-press-brake", "fac-tube-squeeze-filling-head",
            "fac-clear-sheet-thickness-gauge", "fac-wire-spool-line", "fac-rotary-drying-drum",
            "fac-belt-sanding-station", "fac-honeycomb-cardboard-expander", "fac-box-palletizing-gripper",
            "fac-pcb-placement-head", "fa3-glass-bulb-blow-mold", "fa3-centrifugal-pipe-casting",
            "fa3-wire-drawing-dies", "fa3-paper-felt-rollers", "fa3-tire-tread-vulcanizing-mold",
            "fa3-electrostatic-powder-booth", "fa3-magnetic-flake-separator", "fa3-rotary-dust-arm",
            "fa3-air-float-glass-table", "fa3-stenter-chain-frame", "fa4-textile-color-print-drums",
            "fa4-metal-media-finishing-drum", "fa4-paired-veneer-glue-rollers", "fa4-bottle-light-ring-inspection",
            "fa4-tile-spacing-gripper", "fa4-hanging-pasta-dryer", "fa4-plating-bath-parts-rack",
            "fa4-laser-cut-sheet-sorting-tray", "fa4-bucket-grain-elevator", "fa4-three-rolling-mill-rollers",
            "flw-marsh-mallow-flower", "flw-artichoke-flower", "flw-almond-blossom-branch",
            "flw-himalayan-blue-poppy", "flw-hoya-flower-sphere", "flw-firebush-flowers", "flw-primrose",
            "flw-king-protea", "flw-hydrangea-cluster", "flw-sensitive-plant-flower",
            "fl3-passionflower-purple-corona", "fl3-hanging-medinilla", "fl3-edelweiss-star-bracts",
            "fl3-echinops-globe", "fl3-star-jasmine-petal-spiral", "fl3-pomegranate-flower-profile",
            "fl3-periwinkle-pinwheel", "fl3-callistemon-bottlebrush", "fl3-fritillaria-checkered-bell",
            "fl3-viburnum-outer-florets", "fl4-tigridia-three-purple-petals", "fl4-white-petaled-trillium",
            "fl4-blue-borage-dark-anthers", "fl4-pink-zephyranthes-stripes", "fl4-sweet-pea-flag-petal",
            "fl4-four-petaled-clarkia", "fl4-creeping-rockrose-yellow-center", "fl4-witch-hazel-ribbon-petals",
            "fl4-clerodendrum-white-from-red-pocket", "fl4-silk-tree-pink-stamens",
            "food-onigiri", "food-bibimbap-bowl", "food-imam-bayildi", "food-kumpir", "food-tarhana-soup",
            "food-churros-cone", "food-lemon-tart", "food-tres-leches-slices", "food-focaccia-tray", "food-cilbir",
            "fo3-creme-brulee-crust", "fo3-omurice-ketchup", "fo3-shakshuka-three-eggs", "fo3-lemon-chicken-tagine",
            "fo3-purple-potato-causa", "fo3-beet-saltibarsciai", "fo3-fish-shaped-taiyaki",
            "fo3-boat-shaped-khachapuri", "fo3-mille-feuille-slice", "fo3-banana-leaf-nasi-lemak",
            "fo4-spinach-gozleme-fold", "fo4-okonomiyaki-zigzag-sauce", "fo4-onion-flammkuchen-slice",
            "fo4-three-color-mochi-halves", "fo4-purple-sticky-rice-mango", "fo4-freekeh-vegetable-ring",
            "fo4-idli-perforated-tray", "fo4-avocado-filled-arepa", "fo4-medovik-thin-layers",
            "fo4-olive-khobz-cross-score",
            "fruit-black-mulberry", "fruit-cornelian-cherry", "fruit-indian-jujube", "fruit-rosehip-branch",
            "fruit-kumquat", "fruit-jackfruit-wedge", "fruit-buddhas-hand-citron", "fruit-feijoa-section",
            "fruit-black-sapote", "fruit-marula", "fr3-pepino-cut", "fr3-longan-dark-seed", "fr3-mamey-sapote",
            "fr3-jabuticaba-tree", "fr3-gac-spiny-cut", "fr3-rose-apple", "fr3-cupuacu-split",
            "fr3-noni-pebbled-skin", "fr3-arbutus-cluster", "fr3-goldenberry-husk", "fr4-santol-white-segments",
            "fr4-safou-green-rim", "fr4-sapodilla-glossy-seeds", "fr4-bilimbi-ridged-star-cut",
            "fr4-pawpaw-dark-seeds", "fr4-bacuri-thick-shell", "fr4-pitomba-cracking-shell", "fr4-acai-berry-branch",
            "fr4-breadfruit-long-core", "fr4-tamarillo-seed-chambers",
            "gdn-shade-net-rolls", "gdn-tomato-spiral-support", "gdn-seed-tape-tray", "gdn-rain-barrel-tap",
            "gdn-soil-moisture-dial", "gdn-spiked-lawn-aerator-roller", "gdn-greenhouse-glazing-clip",
            "gdn-seedling-carry-tray", "gdn-fruit-catching-net", "gdn-bird-bath-basin", "gt3-half-moon-lawn-edger",
            "gt3-double-sided-star-hoe", "gt3-branch-stake-cloth-tie", "gt3-angled-pot-bracket",
            "gt3-perforated-sapling-guards", "gt3-soft-jaw-snail-picker", "gt3-textured-seed-roller",
            "gt3-shade-herb-drying-rack", "gt3-drain-channel-saucer", "gt3-tensioned-tunnel-cover",
            "ga4-forked-fruit-thinner", "ga4-flexible-orchid-pot-clip", "ga4-four-prong-row-marker",
            "ga4-crossing-weed-grabber", "ga4-half-pipe-mulch-spreader", "ga4-between-pot-water-gutter",
            "ga4-freestanding-greenhouse-frame", "ga4-replaceable-cactus-grabber-tips",
            "ga4-layered-worm-compost-tray", "ga4-two-sided-glove-dryer",
            "geometry-dodecahedron", "geometry-truncated-cone", "geometry-truncated-pyramid",
            "geometry-crescent-arcs", "geometry-reuleaux-triangle", "geometry-hexagonal-prism",
            "geometry-reflected-triangles", "geometry-concentric-squares", "geometry-penrose-tiling",
            "geometry-mobius-strip", "ge3-four-cusp-astroid", "ge3-cycloid-rolling-circle", "ge3-borromean-rings",
            "ge3-alternating-antiprism", "ge3-archimedean-tiling", "ge3-stereographic-sphere",
            "ge3-pythagorean-squares", "ge3-focus-directrix", "ge3-cylinder-plane-ellipse", "ge3-apollonian-circles",
            "ge4-inscribed-circle-tangencies", "ge4-triskele-rotation", "ge4-area-preserving-cut",
            "ge4-hexagram-two-triangles", "ge4-sierpinski-iterations", "ge4-centered-homothety",
            "ge4-hyperbola-asymptotes", "ge4-koch-three-stages", "ge4-rhombus-cube-illusion",
            "ge4-square-cupola-faces",
            "gft-bottled-keepsake-ship", "gft-embroidered-pocket-mirror", "gft-self-opening-celebration-card",
            "gft-clear-drawer-chocolate-set", "gft-hand-painted-ceramic-tile", "gft-ribbon-handmade-notebook",
            "gft-knitted-bookmark-card", "gft-seedling-gift-tube", "gft-framed-concert-ticket",
            "gft-layered-scented-candles", "gi3-wire-name-ornament", "gi3-metal-leaf-bookend",
            "gi3-fountain-pen-ink-box", "gi3-miniature-go-pouch", "gi3-embroidered-hot-water-cover",
            "gi3-stained-glass-window-gift", "gi3-tulip-ceramic-soap-dish", "gi3-two-sided-portrait-gift",
            "gi3-cassette-mixtape-gift", "gi3-pressed-leaf-frame-set", "gi4-two-sided-table-flag",
            "gi4-three-lid-keepsake-box", "gi4-magnetic-birthday-letter-blocks", "gi4-turn-lens-family-photo-box",
            "gi4-porcelain-compass-route-tray", "gi4-tile-pattern-candle-snuffer", "gi4-needle-case-colored-thread",
            "gi4-five-finger-shadow-card", "gi4-moon-stitch-sleep-mask", "gi4-carved-stone-phone-stand",
            "halloween-spider-pattern-curtain", "halloween-toy-skeleton-band", "halloween-black-cat-stair-shadow",
            "halloween-colorful-potion-labels", "halloween-pumpkin-wall-clock", "halloween-witch-broom-parking-rack",
            "halloween-glowing-tooth-doorway", "halloween-pet-costume-parade", "halloween-caped-paper-puppet",
            "halloween-paper-hands-behind-curtain", "ha3-rubber-eye-candy-machine", "ha3-monster-costume-fitting",
            "ha3-glow-chalk-labyrinth", "ha3-bat-wing-shadow-fan", "ha3-spider-silhouette-bubbles",
            "ha3-creaking-false-stairs", "ha3-foam-jaw-mold", "ha3-ghost-radio-theatre",
            "ha3-ghost-station-toy-train", "ha3-folded-paper-eye-shade", "ha4-leaf-ghosts-in-jar",
            "ha4-caramel-apple-stall-gloss", "ha4-oversized-costume-feet", "ha4-glow-skeleton-gloves",
            "ha4-orange-monster-tracks-in-fog", "ha4-four-frame-ghost-animation", "ha4-accordion-paper-cat-window",
            "ha4-skull-labeled-candy-jar", "ha4-carved-turnip-lantern", "ha4-striped-sock-witch-shoe",
            "hosp-medicine-drawer-cart", "hosp-color-triage-wayfinding", "hosp-bedside-call-button",
            "hosp-scrub-cap-cabinet", "hosp-infant-length-board", "hosp-portable-ventilator",
            "hosp-gait-therapy-parallel-bars", "hosp-maternity-bassinet-cart", "hosp-specimen-dropoff-window",
            "hosp-hospital-garden-therapy-path", "hs3-stretcher-elevator", "hs3-bedside-rehab-board",
            "hs3-height-sorted-crutches", "hs3-daylight-ceiling-panel", "hs3-bead-play-wall",
            "hs3-fold-out-meal-table", "hs3-ceiling-patient-lift", "hs3-roll-in-shower", "hs3-handwashing-wall",
            "hs3-prosthetic-fitting-platform", "hp4-accordion-exam-table", "hp4-pitcher-and-cup-stand",
            "hp4-two-height-reception-desk", "hp4-companion-chair-daybed", "hp4-pediatric-mural-corridor",
            "hp4-joint-models-display-box", "hp4-adjustable-wrist-orthosis-model",
            "hp4-transfer-platform-height-indicator", "hp4-touchless-hallway-bin", "hp4-visitor-meeting-corner",
            "htl-double-luggage-trolley", "htl-late-checkout-clock-card", "htl-housekeeping-linen-cart",
            "htl-hotel-pillow-menu", "htl-guest-laundry-bag-shelf", "htl-hallway-tray-return-rack",
            "htl-pool-towel-counter", "htl-conference-room-direction-sign", "htl-lobby-book-exchange-basket",
            "htl-breakfast-cereal-dispensers", "ht3-connecting-family-suite", "ht3-fold-down-work-desk",
            "ht3-balcony-swimwear-line", "ht3-terrace-coffee-station", "ht3-turned-down-quilt",
            "ht3-dual-height-hangers", "ht3-floor-bottle-refill", "ht3-bike-wash-and-dry",
            "ht3-tour-luggage-color-groups", "ht3-glass-lid-bread-drawer", "ht4-lobby-phone-charging-shelf",
            "ht4-rooftop-niche-twin-sunshades", "ht4-quiet-workspace-divider", "ht4-window-shoe-dryer",
            "ht4-wool-cotton-pillow-edge", "ht4-wet-coat-drip-stand", "ht4-empty-tray-return-niche",
            "ht4-swim-rental-tags", "ht4-garden-dining-sliding-shade", "ht4-reception-walking-neighborhood-map",
            "music-double-reed-duduk", "music-bandoneon", "music-alphorn-wooden-stand", "music-balafon",
            "music-hang-drum", "music-bodhran", "music-sitar", "music-erhu", "music-nyckelharpa", "music-vibraphone",
            "in3-dizi-membrane-window", "in3-sheng-mouth-organ", "in3-seated-pedal-harmonium", "in3-morin-khuur",
            "in3-berimbau-gourd", "in3-sousaphone-wrap", "in3-teponaztli-dual-tongue", "in3-copper-timpani",
            "in3-low-bass-clarinet", "in3-theremin-antennas", "in4-andean-siku-two-rows", "in4-rebab-hide-soundboard",
            "in4-theorbo-extended-bass-strings", "in4-trapezoid-santur-mallets", "in4-long-didgeridoo",
            "in4-seated-wooden-cajon", "in4-gourd-kora-string-fans", "in4-taiko-two-large-sticks",
            "in4-jouhikko-bowed-frame", "in4-cuica-friction-drum",
            "kit-curved-dough-scraper", "kit-cheesecloth-strainer-frame", "kit-pasta-drying-tree", "kit-olive-pitter",
            "kit-wide-mouth-canning-funnel", "kit-tea-strainer-and-rest", "kit-vacuum-jar-lid",
            "kit-honey-dipper-comb-tray", "kit-crepe-spreader", "kit-proofing-dough-basket", "kw3-wavy-potato-masher",
            "kw3-double-hinge-nutcracker", "kw3-bamboo-roll-mat", "kw3-star-flower-piping-bag", "kw3-melon-baller",
            "kw3-folding-steam-tray", "kw3-wire-spider-skimmer", "kw3-adjustable-cake-guide", "kw3-wire-egg-slicer",
            "kw3-multi-ring-egg-pan", "ki4-wavy-vegetable-strip-cutter", "ki4-notched-ceramic-teabag-hook",
            "ki4-fixed-handle-cheese-planer", "ki4-multi-blade-herb-scissors", "ki4-three-spout-sauce-dispenser",
            "ki4-spring-cookie-press", "ki4-one-strip-crank-peeler", "ki4-pineapple-ring-corer",
            "ki4-hand-cranked-pasta-rollers", "ki4-ceramic-spoon-rest-groove",
            "land-street-kiosk-trailer", "land-sewer-inspection-van", "land-city-trolleybus",
            "land-rubber-tyred-metro", "land-miniature-garden-train", "land-maglev-train", "land-bicycle-pet-trailer",
            "land-electric-street-shuttle-pod", "land-rail-snow-broom", "land-multi-axle-heavy-hauler",
            "lv3-suspended-monorail", "lv3-rubber-tired-tour-train", "lv3-low-mine-locomotive",
            "lv3-two-wheel-recumbent-bicycle", "lv3-rail-switch-work-train", "lv3-tunnel-wall-washer",
            "lv3-sideways-rollator-concept", "lv3-greenhouse-low-harvester", "lv3-beehive-transport-trailer",
            "lv3-dog-sled-ski-trailer", "lv4-dual-wheel-street-service", "lv4-orchard-four-trailer-train",
            "lv4-covered-historic-handcart", "lv4-penny-farthing-front-wheel", "lv4-rack-rail-mountain-engine",
            "lv4-rail-survey-turntable", "lv4-amphibious-bus-landing", "lv4-electric-park-maintenance-trike",
            "lv4-asymmetric-funicular-service-cabin", "lv4-tracked-nursery-pipe-cart",
            "lib-braille-book-stand", "lib-audiobook-loan-bag", "lib-book-exchange-cabinet",
            "lib-dual-newspaper-reading-wings", "lib-rare-paper-repair-grid", "lib-comic-box-dividers",
            "lib-library-floor-direction", "lib-seat-booking-number-cubes", "lib-round-storytime-stage",
            "lib-quiet-study-booth", "lb3-interlibrary-loan-envelope", "lb3-tilting-atlas-drawer",
            "lb3-sliding-map-volumes", "lb3-desktop-video-magnifier", "lb3-double-entry-book-stand",
            "lb3-book-check-gate", "lb3-brush-shelf-edge", "lb3-sealed-newspaper-tubes", "lb3-ceiling-shelf-letters",
            "lb3-reading-goal-wall", "lb4-large-print-book-box", "lb4-book-cover-magnetic-route",
            "lb4-shared-library-puzzle-bench", "lb4-three-paperback-spine-bindings", "lb4-folding-low-archive-desk",
            "lb4-reading-club-bookmark-tray", "lb4-letter-number-shelf-address", "lb4-pullout-sheet-music-bags",
            "lb4-language-corner-shelf-tapes", "lb4-thick-thin-book-donation-slots",
            "math-absolute-value", "math-per-mille", "math-nabla", "math-partial-derivative", "math-floor-ceiling",
            "math-for-all", "math-there-exists", "math-odd-even-sequences", "math-directed-vector",
            "math-coordinate-parabola", "ma3-function-composition", "ma3-identity-three-strokes",
            "ma3-because-symbol", "ma3-piecewise-open-closed", "ma3-coprime-factors", "ma3-linear-equation-balance",
            "ma3-manhattan-equal-paths", "ma3-area-rectangles", "ma3-forked-probability-tree",
            "ma3-equal-area-histogram", "ma4-binomial-product-areas", "ma4-clock-mod-seven", "ma4-quartile-box-plot",
            "ma4-fibonacci-pair-sum", "ma4-identity-matrix-two", "ma4-triangular-number-dots",
            "ma4-and-or-truth-tables", "ma4-exponential-linear-curves", "ma4-directed-closed-cycle",
            "ma4-dashed-fold-reflection",
            "mus-touch-sound-fossil-cast", "mus-renaissance-pigment-drawer", "mus-bronze-mold-parts-case",
            "mus-ceramic-kiln-firing-section", "mus-archaeological-layer-box", "mus-frame-joint-samples",
            "mus-textile-storage-rolls", "mus-vintage-road-sign-replica", "mus-panoramic-hall-viewing-model",
            "mus-tactile-relief-map-table", "mu3-wooden-keel-conservation", "mu3-costume-seam-drawer",
            "mu3-hands-on-waterwheel", "mu3-excavated-herringbone", "mu3-opening-optical-panorama",
            "mu3-clay-footprint-cast", "mu3-woodblock-print-comparison", "mu3-enlarged-pollen-display",
            "mu3-spiral-coat-rack", "mu3-discovery-card-drawer", "mu4-historic-wallpaper-layers",
            "mu4-wooden-loom-counter-display", "mu4-lemon-peel-scent-exhibit", "mu4-historic-microscope-light-path",
            "mu4-turning-medal-two-sides", "mu4-tactile-replica-display-shelf", "mu4-foam-cradle-for-glass",
            "mu4-opposing-writing-fragments", "mu4-opening-stone-roof-model", "mu4-curved-visitor-comment-slots",
            "myt-black-shuck-misty-road", "myt-hippocamp-fish-tail", "myt-two-headed-gandaberunda",
            "myt-thunderbird-storm", "myt-tarbh-uisge-highland-loch", "myt-horned-wolpertinger",
            "myt-bixi-with-stele", "myt-hitodama-spirit-light", "myt-ahuizotl-hand-tail",
            "myt-abura-sumashi-mountain-path", "myt-ratatoskr-yggdrasil", "myt-ammit", "myt-leshy-forest-guardian",
            "myt-cu-sith-green-hound", "myt-lorelei-rhine-rock", "myt-aspidochelone-island", "myt-kasa-obake",
            "myt-rokurokubi-long-neck", "myt-kinnara-with-lute", "myt-aralez-winged-hound",
            "my4-alkarisi-mountain-slope", "my4-tuonela-long-necked-swan", "my4-bakunawa-moon-mouth",
            "my4-geryon-three-silhouettes", "my4-egyptian-ba-human-headed-bird", "my4-monaciello-wide-belt",
            "my4-anansi-web-center", "my4-merrow-red-cap-shallows", "my4-kraisorn-winged-lion",
            "my4-tanuki-sealed-pouch",
            "nature-obsidian-flow", "nature-glacial-striations", "nature-avalanche-fan", "nature-wave-cut-platform",
            "nature-limestone-pavement", "nature-petrified-wood", "nature-living-root-bridge",
            "nature-subsidence-lake", "nature-tundra-stone-polygons", "nature-inclined-shale", "na3-sandstone-tafoni",
            "na3-ring-moraine", "na3-sinking-stream", "na3-solifluction-terraces", "na3-rock-glacier-tongue",
            "na3-coastal-blowhole", "na3-travertine-terraces", "na3-freshwater-tufa", "na3-polygonal-mudcracks",
            "na3-cliff-debris-cone", "na4-snow-crescent-behind-rock", "na4-dark-desert-varnish",
            "na4-layered-lava-tube", "na4-oxbow-lake-cutoff", "na4-underwater-pillow-lavas", "na4-glacial-cirque",
            "na4-striped-slot-canyon", "na4-sandstone-cross-beds", "na4-beach-sand-cusps",
            "na4-raised-fossil-shore-terrace",
            "newyear-new-year-concert-balconies", "newyear-new-year-postage-stamp", "newyear-twelve-grapes-plate",
            "newyear-kadomatsu-decoration", "newyear-new-year-wish-wall", "newyear-popup-new-year-card",
            "newyear-street-new-year-numerals", "newyear-light-parade-on-ice", "newyear-silent-lantern-procession",
            "newyear-cozy-winter-picnic", "ny3-new-year-sunrise-binoculars", "ny3-vasilopita-coin-slice",
            "ny3-hogmanay-first-foot-gift", "ny3-mochitsuki-mortar", "ny3-year-memory-jar",
            "ny3-new-year-door-knock-puppets", "ny3-midnight-silent-signs", "ny3-first-new-year-breads",
            "ny3-post-party-stage-shelf", "ny3-pomegranate-breaking-custom", "ny4-midnight-harbor-light-boats",
            "ny4-japanese-new-year-tako", "ny4-korean-yut-game-board", "ny4-lunar-red-envelopes-knot",
            "ny4-nowruz-wheat-eggs", "ny4-lantern-rotating-horse-shadow", "ny4-first-ski-tracks",
            "ny4-telescope-two-date-stamps", "ny4-desktop-month-year-rings", "ny4-snow-signs-shadow-installation",
            "number-roman-001", "number-roman-002", "number-roman-003", "number-roman-004", "number-roman-005",
            "number-roman-006", "number-roman-007", "number-roman-008", "number-roman-009", "number-roman-010",
            "number-roman-011", "number-roman-012", "number-roman-013", "number-roman-014", "number-roman-015",
            "number-roman-016", "number-roman-017", "number-roman-018", "number-roman-019", "number-roman-020",
            "number-roman-021", "number-roman-022", "number-roman-023", "number-roman-024", "number-roman-025",
            "number-roman-026", "number-roman-027", "number-roman-028", "number-roman-029", "number-roman-030",
            "number-roman-031", "number-roman-032", "number-roman-033", "number-roman-034", "number-roman-035",
            "number-roman-036", "number-roman-037", "number-roman-038", "number-roman-039", "number-roman-040",
            "number-roman-041", "number-roman-042", "number-roman-043", "number-roman-044", "number-roman-045",
            "number-roman-046", "number-roman-047", "number-roman-048", "number-roman-049", "number-roman-050",
            "number-roman-051", "number-roman-052", "number-roman-053", "number-roman-054", "number-roman-055",
            "number-roman-056", "number-roman-057", "number-roman-058", "number-roman-059", "number-roman-060",
            "number-roman-061", "number-roman-062", "number-roman-063", "number-roman-064", "number-roman-065",
            "number-roman-066", "number-roman-067", "number-roman-068", "number-roman-069", "number-roman-070",
            "number-roman-071", "number-roman-072", "number-roman-073", "number-roman-074", "number-roman-075",
            "number-roman-076", "number-roman-077", "number-roman-078", "number-roman-079", "number-roman-080",
            "number-roman-081", "number-roman-082", "number-roman-083", "number-roman-084", "number-roman-085",
            "number-roman-086", "number-roman-087", "number-roman-088", "number-roman-089", "number-roman-090",
            "number-roman-091", "number-roman-092", "number-roman-093", "number-roman-094", "number-roman-095",
            "number-roman-096", "number-roman-097", "number-roman-098", "number-roman-099", "number-roman-100",
            "organ-lacrimal-gland-duct", "organ-aortic-arch", "organ-coronary-vessels-front",
            "organ-auditory-ossicles", "organ-foot-arch-plantar-fascia", "organ-carpal-tunnel",
            "organ-tooth-periodontium", "organ-nail-bed", "organ-hip-joint-section", "organ-rotator-cuff",
            "or3-pleural-double-line", "or3-foveal-pit", "or3-renal-cortex-medulla", "or3-splenic-pulp",
            "or3-tracheal-c-rings", "or3-paired-frontal-sinuses", "or3-closing-epiglottis",
            "or3-intercostal-muscle-layers", "or3-pyloric-ring", "or3-diaphragmatic-esophageal-hiatus",
            "or4-lens-suspensory-fibers", "or4-porta-hepatis-branches", "or4-atrial-septum-section",
            "or4-spinal-grey-matter-butterfly", "or4-achilles-heel-attachment", "or4-intestinal-villi-silhouettes",
            "or4-mastoid-air-cells", "or4-venous-semilunar-valves", "or4-acromioclavicular-joint",
            "or4-cornea-layer-section",
            "planet-hyperion", "planet-phoebe", "planet-pan", "planet-miranda", "planet-puck", "planet-proteus",
            "planet-nereid", "planet-vesta", "planet-eros", "planet-quaoar", "pl3-atlas-equatorial-ridge",
            "pl3-janus-epimetheus-coorbit", "pl3-nix-irregular-profile", "pl3-amalthea-profile",
            "pl3-himalia-outer-moon", "pl3-cordelia-ring-edge", "pl3-hippocamp-orbit-card", "pl3-comet-67p-nucleus",
            "pl3-bennu-spinning-top", "pl3-gonggong-schematic", "pl4-prometheus-f-ring", "pl4-telesto-leading-tethys",
            "pl4-portia-inner-moon-group", "pl4-metis-on-jupiter-ring", "pl4-irregular-thebe",
            "pl4-hydra-elongated-moon", "pl4-kerberos-two-lobes", "pl4-makemake-mk2-observation",
            "pl4-ryugu-ridge-boulder", "pl4-didymos-dimorphos-scale",
            "plt-clubmoss", "plt-horsetail", "plt-birds-nest-fern", "plt-duckweed-islands", "plt-string-of-pearls",
            "plt-red-japanese-maple", "plt-dwarf-fan-palm", "plt-cork-oak-bark", "plt-resurrection-plant-rosette",
            "plt-tillandsia-air-plant", "pt3-zebra-calathea", "pt3-lithops-stone-pair", "pt3-bald-cypress-knees",
            "pt3-mangrove-arched-roots", "pt3-segmented-holiday-cactus", "pt3-marimo-moss-balls",
            "pt3-watermelon-begonia", "pt3-purple-oxalis", "pt3-shingling-dischidia", "pt3-welwitschia-two-leaves",
            "pt4-kalanchoe-leaf-plantlets", "pt4-silver-dichondra-rolled-leaves", "pt4-sundew-tentacle-droplets",
            "pt4-upright-cedar-cone", "pt4-juvenile-blue-eucalyptus", "pt4-carob-pods-and-leaflets",
            "pt4-elephant-ear-radial-veins", "pt4-red-veined-fittonia", "pt4-staghorn-fern-basket",
            "pt4-wollemi-two-flat-leaf-rows",
            "job-apiary-comb-bench", "job-cobbler-shoe-lasts", "job-urban-planning-model",
            "job-radio-presenter-acoustic-booth", "job-papermaker-fiber-screen", "job-translators-bilingual-desk",
            "job-florists-stem-table", "job-sound-engineer-patch-panel", "job-screen-printing-frame",
            "job-physiotherapist-balance-kit", "pr3-cheese-ripening-racks", "pr3-tree-ring-sample-holder",
            "pr3-marked-dubbing-script", "pr3-soil-profile-colour-swatches", "pr3-archaeology-string-grid",
            "pr3-ice-sculpture-block", "pr3-choreography-floor-arrows", "pr3-wicker-chair-seat",
            "pr3-perfume-test-strip-fan", "pr3-metal-type-case", "pr4-numbered-weld-samples",
            "pr4-city-archive-envelope-table", "pr4-zookeeper-track-sand", "pr4-ceramic-glaze-test-tablets",
            "pr4-subtitle-two-timecodes", "pr4-dressing-practice-buttons", "pr4-restoration-mortar-textures",
            "pr4-costume-fitting-half-mannequin", "pr4-three-wooden-hat-blocks", "pr4-sign-language-studio-framing",
            "pzl-kakuro-cross-sums", "pzl-inequality-futoshiki", "pzl-four-winds-lines",
            "pzl-skyscraper-visibility-grid", "pzl-nurikabe-water-network", "pzl-yin-yang-linked-cells",
            "pzl-slitherlink-loop", "pzl-star-battle-grid", "pzl-tents-and-trees-grid", "pzl-shikaku-rectangles",
            "pu4-fillomino-region-sizes", "pu4-numberlink-disjoint-paths", "pu4-shakashaka-white-rectangles",
            "pu4-kropki-white-black-dots", "pu4-kenken-cage-operations", "pu4-akari-light-stops-at-wall",
            "pu4-tetravex-four-matching-tiles", "pu4-yajilin-arrow-loop", "pu4-suguru-irregular-regions",
            "pu4-hidato-diagonal-count",
            "retro-melodic-wall-doorbell", "retro-antique-coin-ticket-machine", "retro-vinyl-brush-and-felt-mat",
            "retro-pushbutton-light-meter", "retro-wooden-slide-rule", "retro-telephone-index-box",
            "retro-chrome-lever-kitchen-scale", "retro-fabric-wire-recorder", "retro-lcd-pocket-address-book",
            "retro-folding-film-viewer", "rt3-folding-stereoscope", "rt3-rolling-road-map-reader",
            "rt3-flexible-vinyl-single", "rt3-mechanical-desk-calendar", "rt3-side-mirror-box-camera",
            "rt3-squeeze-flashlight", "rt3-glowing-vu-tube", "rt3-four-face-flashcube", "rt3-mechanical-camera-timer",
            "rt3-vintage-hair-dryer-hood", "re4-one-eye-card-viewer", "re4-mechanical-chain-money-counter",
            "re4-fuel-pump-number-drums", "re4-replaceable-typeball", "re4-stereo-slide-viewer-lenses",
            "re4-three-color-crt-cutaway", "re4-tube-radio-channel-scale", "re4-darkroom-photo-enlarger",
            "re4-tram-ticket-punch-nose", "re4-mechanical-station-card-window",
            "robot-rug-fringe-straightener", "robot-seedling-placement-row-robot", "robot-follower-luggage-robot",
            "robot-quadruped-parcel-robot", "robot-floating-surface-sampler", "robot-rotating-shell-indoor-rover",
            "robot-ladder-sign-install-robot", "robot-dough-cutting-kitchen-robot",
            "robot-gantry-fabric-inspection-robot", "robot-vertical-rail-library-robot",
            "rb3-two-sensor-line-follower", "rb3-sail-patch-pincer", "rb3-spring-jumper",
            "rb3-guarded-inventory-drone", "rb3-passive-walker-model", "rb3-magnetic-edge-climber",
            "rb3-opening-sphere-collector", "rb3-soft-package-gripper", "rb3-suspended-drawing-robot",
            "rb3-canopy-image-robot", "rb4-greenhouse-sample-basket-robot", "rb4-robot-foot-piano-pedal",
            "rb4-inverted-u-seedling-rover", "rb4-joint-tracking-practice-arm", "rb4-display-block-sorting-robot",
            "rb4-soft-triangle-walking-robot", "rb4-rubber-wheel-tile-scanner", "rb4-pendulum-orientation-helper",
            "rb4-loom-warp-fingers-robot", "rb4-park-birdsong-microphone-robot",
            "school-clear-place-value-blocks", "school-paper-punch-filing-corner", "school-rotating-earth-globe",
            "school-classroom-door-name-strip", "school-paper-fraction-strips", "school-science-class-circuit-board",
            "school-read-aloud-sound-cards", "school-art-class-drying-rack", "school-class-group-duty-board",
            "school-garden-plant-journal-stand", "sh3-chalk-dust-trough", "sh3-sliding-reading-ruler",
            "sh3-embossed-plaque-rubbings", "sh3-color-filter-shadow-screen", "sh3-paper-ink-chromatography",
            "sh3-scroll-paper-theatre", "sh3-magnetic-map-puzzle", "sh3-tabletop-pulley", "sh3-gym-mat-rack",
            "sh3-punctuation-tokens", "sh4-angled-prism-light-path", "sh4-folding-discussion-table",
            "sh4-semicircle-attendance-magnets", "sh4-coding-turn-tile-path", "sh4-stacked-soil-profile-containers",
            "sh4-magnetic-sentence-strip", "sh4-paper-strip-wind-gauge", "sh4-pierced-water-pressure-bottle",
            "sh4-accessible-school-floor-map", "sh4-wide-grip-adjustable-brush",
            "sea-garden-eel-colony", "sea-ocean-sunfish", "sea-sea-angel", "sea-marine-tube-worm",
            "sea-vampire-squid", "sea-sea-fan-coral", "sea-giant-deep-sea-isopod", "sea-iridescent-comb-jelly",
            "sea-clown-triggerfish", "sea-pelican-eel", "sl3-oarfish-red-crest", "sl3-lumpsucker-suction-disc",
            "sl3-atlantic-flyingfish", "sl3-giant-clam-mantle", "sl3-pom-pom-crab", "sl3-hammerhead-shark",
            "sl3-parrotfish-fused-beak", "sl3-siphonophore-colony", "sl3-giant-spider-crab", "sl3-walking-batfish",
            "sl4-blue-ringed-octopus-spots", "sl4-red-handfish-fins", "sl4-thresher-shark-tail",
            "sl4-red-mullet-two-barbels", "sl4-flamingo-tongue-mantle", "sl4-unicornfish-forehead-horn",
            "sl4-jawfish-rock-burrow", "sl4-sea-grape-two-siphons", "sl4-banded-feather-star",
            "sl4-glass-squid-gut-profile",
            "sky-green-flash", "sky-earth-shadow-dawn", "sky-venus-moon-crescents", "sky-orion-belt",
            "sky-zodiacal-light", "sky-gegenschein", "sky-milky-way-rift", "sky-airglow-bands",
            "sky-shadow-band-waves", "sky-red-moonrise-horizon", "sk3-mercury-at-dusk", "sk3-flattened-moon-disc",
            "sk3-three-planets-equal-altitude", "sk3-big-dipper-reflection", "sk3-circumzenithal-arc",
            "sk3-circumhorizontal-arc", "sk3-sun-pillar-gold", "sk3-brocken-glory", "sk3-diamond-dust", "sk3-moonbow",
            "sk4-pleiades-naked-eye", "sk4-northern-cross-five-stars", "sk4-twilight-mountain-shadow",
            "sk4-upper-tangent-arc", "sk4-thin-cloud-corona", "sk4-red-sprite-cluster", "sk4-five-horizon-stars",
            "sk4-aircraft-shadow-clouds", "sk4-sun-disc-color-dispersion", "sk4-lakeside-tree-shadow-times",
            "space-protostar-bipolar-outflow", "space-protoplanetary-disk-gaps", "space-wolf-rayet-wind-bubble",
            "space-white-dwarf-cooling-track", "space-interstellar-bow-shock", "space-supernova-shock-shell",
            "space-tidal-tail-galaxy", "space-edge-on-dust-lane", "space-galaxy-cluster-filaments",
            "space-hr-main-sequence", "sp3-magnetar-field-arcs", "sp3-globular-tidal-stream",
            "sp3-oblate-fast-rotator", "sp3-starspot-rotation", "sp3-herbig-haro-knots", "sp3-x-shaped-radio-lobes",
            "sp3-interstellar-absorption-spectrum", "sp3-brown-dwarf-cloud-bands", "sp3-cats-eye-shells",
            "sp3-solar-granulation", "sp4-chromospheric-prominence", "sp4-eclipsing-binary-light-curve",
            "sp4-cepheid-asymmetric-curve", "sp4-kilonova-ejecta-layers", "sp4-crab-nebula-filaments",
            "sp4-lyman-alpha-forest", "sp4-sunspot-penumbra", "sp4-barred-spiral-galaxy",
            "sp4-microwave-temperature-map", "sp4-asteroid-occultation-chords",
            "craft-flower-starshade", "craft-solar-probe-heat-shield", "craft-asteroid-sampling-arm",
            "craft-lunar-telescope-carrier", "craft-radiator-cargo-tug", "craft-orbital-fuel-depot",
            "craft-radar-array-earth-satellite", "craft-laser-comms-deep-space-relay",
            "craft-winged-mars-weather-station", "craft-spherical-landing-balloon", "sc3-stardust-aerogel-panel",
            "sc3-gaia-circular-sunshield", "sc3-juno-three-solar-arms", "sc3-separating-mission-pair",
            "sc3-lander-periscope-camera", "sc3-deployable-membrane-antenna", "sc3-microgravity-sample-cabinet",
            "sc3-return-parafoil", "sc3-tethered-satellites", "sc3-star-tracker-baffle", "sf4-voyager-golden-record",
            "sf4-cassini-dish-antennas", "sf4-huygens-three-parachutes", "sf4-messenger-mercury-pass",
            "sf4-hayabusa2-rover-carrier", "sf4-rosetta-philae-carry", "sf4-xmm-newton-nested-mirrors",
            "sf4-curiosity-mast-twin-lenses", "sf4-tiangong-junction-modules", "sf4-apollo-docking-nose",
            "sport-badminton-doubles-court", "sport-balance-board-course", "sport-rhythmic-gymnastics-disc-podium",
            "sport-figure-skating-ice-patterns", "sport-disc-golf-basket", "sport-bocce-lanes",
            "sport-field-hockey-circle", "sport-competition-trampoline", "sport-handball-goal-area",
            "sport-cross-country-ski-turn", "st3-speed-skate-crossover", "st3-artistic-swim-circle",
            "st3-lifting-colored-plates", "st3-wall-to-wall-parkour", "st3-kayak-slalom-gates",
            "st3-sailing-race-buoys", "st3-air-hockey-perforations", "st3-six-pocket-billiards",
            "st3-squash-front-target", "st3-banked-ice-luge", "so4-futsal-three-target-zones",
            "so4-floorball-goal-perforated-ball", "so4-speed-climbing-wall-two-lanes",
            "so4-paddleboard-grip-foot-zones", "so4-dartboard-triple-ring-sectors", "so4-unicycle-cone-lane",
            "so4-wheelchair-basketball-tracks", "so4-gymnastics-rings-straps", "so4-double-dutch-ropes",
            "so4-pickleball-serve-grid",
            "toy-sticky-stretch-hand", "toy-clothespin-puppet", "toy-hula-hoop", "toy-button-finger-puppets",
            "toy-water-ring-toss", "toy-yo-yo-string-pattern", "toy-mini-sandbox-digger",
            "toy-hopscotch-marker-and-bag", "toy-folding-caterpillar-ball", "toy-magnifying-color-disc",
            "to3-foam-rocket-foot-pump", "to3-spring-echo-microphone", "to3-balanced-hanging-bird",
            "to3-rubber-helicopter-disc", "to3-gear-drawing-toy", "to3-push-up-toy-giraffe",
            "to3-air-blown-table-football", "to3-wind-up-spider-toy", "to3-ball-sorting-toy-truck",
            "to3-wooden-sound-activity-board", "to4-two-arrow-pattern-wheel", "to4-fizzing-bath-capsule",
            "to4-pull-string-crab-claw", "to4-bouncing-beanbags-on-cloth", "to4-two-piece-wooden-flute",
            "to4-rotating-balance-fork", "to4-opening-water-wheel-toy", "to4-press-open-flower-clicker",
            "to4-magnetic-grain-hourglass", "to4-cloth-book-fruit-pockets",
            "sign-shared-cycle-pedestrian-path", "sign-cycle-path-ends", "sign-accessible-ramp-direction",
            "sign-recycling-point-direction", "sign-rest-area-direction", "sign-car-ferry-direction",
            "sign-dead-end-cycle-route", "sign-pedestrian-zone-start", "sign-time-zone-border", "sign-park-and-ride",
            "ts3-frog-crossing", "ts3-shallow-ford", "ts3-tsunami-uphill-evacuation", "ts3-mountain-goat-crossing",
            "ts3-step-free-tram-platform", "ts3-carpool-meeting-point", "ts3-fog-following-markers",
            "ts3-bicycle-repair-pump", "ts3-road-stone-paving", "ts3-timed-turn-intersection",
            "ts4-emergency-phone-bay", "ts4-no-shoulder-section", "ts4-blind-intersection-mirror",
            "ts4-truck-bypass-roundabout", "ts4-cycle-bridge-direction", "ts4-double-bus-stop-panel",
            "ts4-desert-drifting-sand", "ts4-multi-track-crossing", "ts4-transit-card-top-up",
            "ts4-school-entrance-direction",
            "uni-thesis-defense-table", "uni-plant-specimen-press", "uni-campus-radio-booth",
            "uni-lab-cabinet-booking-screen", "uni-architecture-studio-section-model",
            "uni-student-project-fair-booth", "uni-campus-shuttle-stop", "uni-registration-queue-kiosk",
            "uni-exchange-program-notice-table", "uni-graduation-procession-route-sign",
            "un3-fold-away-lecture-tablet", "un3-archaeology-bag-grid", "un3-miniature-wind-tunnel",
            "un3-filming-room-floor-tape", "un3-anechoic-wedge-chamber", "un3-material-sample-fan",
            "un3-communal-kitchen-island", "un3-stage-lighting-rail-model", "un3-measured-garden-plot",
            "un3-elective-timetable", "un4-modular-campus-library-seating", "un4-three-panel-square-poster-table",
            "un4-rolled-plans-wall-tubes", "un4-geology-sliding-slope-model", "un4-rock-sample-teaching-case",
            "un4-acoustic-diffuser-samples", "un4-portable-board-terrace-lock", "un4-campus-club-notice-prism",
            "un4-accessible-lecture-side-route", "un4-virtual-studio-camera-booth",
            "vegetable-purple-yam", "vegetable-asparagus-pea", "vegetable-purple-asparagus-tips",
            "vegetable-speckled-dry-beans", "vegetable-red-endive", "vegetable-baby-bok-choy", "vegetable-samphire",
            "vegetable-winter-melon-wedge", "vegetable-bamboo-shoots", "vegetable-squash-blossom-bunch",
            "vg3-chioggia-beet-rings", "vg3-luffa-fiber-window", "vg3-winged-bean-pods", "vg3-bitter-melon-scallop",
            "vg3-purple-tomatillo-husk", "vg3-black-radish-white-core", "vg3-komatsuna-bunch",
            "vg3-pattypan-squash-star", "vg3-striped-melothria", "vg3-lotus-root-holes", "ve4-red-stem-amaranth",
            "ve4-fresh-fava-bean-membranes", "ve4-chayote-flat-seed", "ve4-water-chestnut-dark-rim",
            "ve4-spaghetti-squash-pulled-strands", "ve4-mizuna-deep-toothed-leaf", "ve4-leaf-scarred-wasabi-rhizome",
            "ve4-two-tatsoi-rosettes", "ve4-indigo-potato-yellow-core", "ve4-forked-salsify-roots",
            "weather-stevenson-screen", "weather-cup-anemometer", "weather-disdrometer", "weather-thermograph-drum",
            "weather-max-min-temperature-chart", "weather-virga", "weather-steam-fog-lake",
            "weather-mountain-snowline", "weather-urban-heat-island", "weather-hailstone-layers",
            "we3-ship-cloud-tracks", "we3-mountain-cap-cloud", "we3-snow-rollers", "we3-freezing-rain-glaze",
            "we3-microburst-outflow", "we3-foehn-valley-wind", "we3-dust-devil", "we3-frost-flowers",
            "we3-wind-snow-cornice", "we3-isobar-ridge", "we4-cumulus-three-growth-stages",
            "we4-hanging-mammatus-pouches", "we4-kelvin-helmholtz-cloud-waves", "we4-arctic-cloud-streets",
            "we4-front-occlusion-map", "we4-freezing-fog-fence", "we4-layered-valley-fog",
            "we4-raindrops-mark-dry-ground", "we4-glider-thermal-gauge", "we4-forecast-model-spread",
            "zoo-african-wild-ass", "zoo-pygmy-hippopotamus", "zoo-pudu-short-antlers", "zoo-greater-kudu-horns",
            "zoo-red-nosed-mandrill", "zoo-rhinoceros-hornbill", "zoo-black-white-colobus", "zoo-sable-antelope",
            "zoo-golden-takin", "zoo-white-handed-gibbon", "zo3-babirusa-upcurved-tusks", "zo3-patagonian-mara",
            "zo3-siamang-throat-sac", "zo3-african-spoonbill", "zo3-crowned-pigeon-fan", "zo3-red-river-hog",
            "zo3-spiral-horned-addax", "zo3-prehensile-tail-binturong", "zo3-red-legged-seriema",
            "zo3-pesquet-bare-faced-parrot", "zo4-nile-lechwe-high-shoulder", "zo4-hirola-white-eye-rim",
            "zo4-desert-monitor-tail-bands", "zo4-tamandua-vest-mark", "zo4-black-cockatoo-red-tail",
            "zo4-female-eclectus-red-purple", "zo4-tayra-pale-head", "zo4-proboscis-monkey-nose",
            "zo4-golden-lion-tamarin", "zo4-klipspringer-rock-perch",
            // active-theme-expansion-5: ten to a theme.
            "ar5-stol-grass-landing", "ar5-pedal-powered-kano-cabin", "ar5-v-tail-touring-propeller",
            "ar5-dornier-do-x-tandem-engines", "ar5-upper-aft-propeller-cargo", "ar5-glider-wing-airbrakes",
            "ar5-high-altitude-infrared-sensor", "ar5-open-seat-sightseeing-biplane",
            "ar5-self-launch-glider-folding-prop", "ar5-beluga-bulbous-freight",
            "ap5-curved-baggage-scan-portal", "ap5-boarding-gate-three-queues", "ap5-rebooking-queue-number-board",
            "ap5-bicycle-box-oversize-belt", "ap5-aircraft-washbay-drain-recovery",
            "ap5-snow-taxiway-reflector-posts", "ap5-arrivals-item-pickup-lightstrip",
            "ap5-windsock-semicircular-service-road", "ap5-two-tier-air-cargo-pallets",
            "ap5-three-gates-runway-view-windows",
            "am5-bell-strength-tester", "am5-vertical-disc-target-wall", "am5-octopus-rotating-riders",
            "am5-dual-rail-wave-cars", "am5-chain-claw-soft-toys", "am5-tilting-balance-tiles",
            "am5-beanbag-return-chutes", "am5-sequenced-splash-pad", "am5-pedal-animal-carousel",
            "am5-dark-water-ride-shadows",
            "an5-long-eared-bilby", "an5-spotted-linsang", "an5-sengi-flexible-snout", "an5-striped-tenrec",
            "an5-hammer-headed-bat", "an5-cassowary-casque", "an5-umbrellabird-wattle", "an5-aye-aye-foraging-finger",
            "an5-mole-cricket-shovels", "an5-bagworm-case",
            "ac5-flat-masonry-arch-voussoirs", "ac5-curved-herringbone-brick-wall",
            "ac5-segmental-arch-unequal-piers", "ac5-relieving-arch-over-flat-lintel", "ac5-corbelled-dome-courses",
            "ac5-open-timber-wall-tenon", "ac5-octagonal-dome-squinches", "ac5-window-daylight-shelf",
            "ac5-split-stair-common-landing", "ac5-stone-baluster-drip-profile",
            "bo5-local-post-boat-cabinet", "bo5-north-sea-lightship", "bo5-pinisi-tiered-sails",
            "bo5-dahabiya-open-terrace", "bo5-bonito-boat-spray-pipes", "bo5-buoy-inspection-foldout-lab",
            "bo5-split-hull-hopper-barge", "bo5-irish-currach-parallel-oars", "bo5-finnish-long-church-rowboat",
            "bo5-venetian-topo-low-cargo-deck",
            "bu5-historic-dovecote-courtyard", "bu5-low-slit-bird-hide", "bu5-courtyard-windcatcher-house",
            "bu5-city-garden-honey-house", "bu5-pool-office-facade-clock", "bu5-school-kitchen-greenhouse-rainwater",
            "bu5-fish-auction-arcaded-awning", "bu5-hiking-shelter-between-slopes", "bu5-communal-bread-oven-house",
            "bu5-citrus-packing-sun-window",
            "ca5-side-hinged-bonnet", "ca5-fender-mounted-spare", "ca5-reverse-rake-rear-window",
            "ca5-pillarless-two-tone-hardtop", "ca5-forward-folding-canvas-roof", "ca5-rear-seat-engine-cutaway",
            "ca5-exposed-side-exhausts", "ca5-split-bumper-air-intakes", "ca5-horizontal-tailfins",
            "ca5-fender-mirror-coupe",
            "cl5-sphagnum-hyaline-cells", "cl5-radiolarian-silica-spokes", "cl5-coccolith-calcite-shields",
            "cl5-renal-mesangial-support", "cl5-pancreatic-acinar-cluster", "cl5-pericyte-around-vessel",
            "cl5-lymph-germinal-center", "cl5-erythroblastic-island", "cl5-fish-gill-lamella-epithelium",
            "cl5-stinging-nettle-trichome",
            "ck5-radio-time-window-antenna", "ck5-one-hand-quarter-hour-dial", "ck5-solar-cell-dial-ring",
            "ck5-three-bell-quarter-chime", "ck5-vertical-moving-light-time", "ck5-atmos-clock-metal-bellows",
            "ck5-tactile-watch-raised-dial", "ck5-pocket-hourglass-cycle-beads", "ck5-ship-pilot-chronometer-stand",
            "ck5-solar-equation-eight-curve",
            "cm5-rail-depot-crank-phone", "cm5-red-on-air-news-panel", "cm5-silent-dance-tempo-floor",
            "cm5-cycling-lap-color-cards", "cm5-hotel-drop-shutter-indicator", "cm5-playground-speaking-tube",
            "cm5-cinema-seat-caption-display", "cm5-raised-rural-mail-flag", "cm5-roller-bus-destination-blind",
            "cm5-accessible-two-call-buttons",
            "cp5-magneto-optical-disk-case", "cp5-cpu-thermal-dashboard", "cp5-nvme-two-edge-lengths",
            "cp5-desk-slide-mini-pc", "cp5-pen-display-stand-ratchet", "cp5-touch-shortcut-arc",
            "cp5-proof-print-color-columns", "cp5-six-key-ring-presentation-pad", "cp5-underdesk-u-cable-channel",
            "cp5-double-shot-keycap-cutaway",
            "co5-conical-crane-concrete-bucket", "co5-floor-seam-press-rollers", "co5-bridge-girder-travelling-frame",
            "co5-drill-core-sample-rack", "co5-microtunnelling-cutter-and-pipes",
            "co5-portable-excavation-dewatering-pump", "co5-shotcrete-spray-tunnel", "co5-standing-seam-roof-crimper",
            "co5-brick-joint-finishing-roller", "co5-four-corner-roof-tile-grab",
            "ct5-caspian-shallow-north-deep-south", "ct5-drake-passage", "ct5-victoria-northwest-islands",
            "ct5-bass-strait-tasmania", "ct5-dover-narrow-channel", "ct5-managua-and-nicaragua-lakes",
            "ct5-maldives-atoll-chain", "ct5-great-barrier-reef-lagoon", "ct5-malawi-rift-lake",
            "ct5-tehuantepec-isthmus",
            "cu5-accordion-neck-gum-box", "cu5-tail-driven-sewing-pedal", "cu5-honeycomb-quilt-folds",
            "cu5-three-ears-with-yarn-bows", "cu5-unicorn-two-air-pockets", "cu5-two-antenna-lights-stones",
            "cu5-sequins-follow-the-footsteps", "cu5-last-puzzle-piece-traveler", "cu5-paper-cup-twin-tunnels",
            "cu5-gardener-tiniest-droplets-hat",
            "di5-edmontosaurus-duck-bill-skin", "di5-pelecanimimus-throat-and-crest",
            "di5-tsintaosaurus-tubular-crest", "di5-scelidosaurus-lateral-armor", "di5-eustreptospondylus-small-arms",
            "di5-beipiaosaurus-primitive-feathers", "di5-chasmosaurus-frill-fenestrae",
            "di5-pinacosaurus-tail-club-knobs", "di5-leptoceratops-hornless-frill", "di5-bajadasaurus-forward-spines",
            "elm5-basalt-wing-fiddle-insect", "elm5-pollen-resin-umbrella-giant", "elm5-moss-rock-lizard-light",
            "elm5-chimney-smoke-shell", "elm5-quartz-mirror-pill-bug", "elm5-sand-antennae-quartz-pebbles",
            "elm5-blue-tuff-dust-troll", "elm5-foam-spiral-shark-fin", "elm5-garnet-elephant-ear-leaves",
            "elm5-mud-paw-prints-arctic-hare",
            "em5-lamb-mutes-bell", "em5-ferret-balloon-leaf-stars", "em5-crab-sunflower-lighthouse",
            "em5-skating-pear-leaf-sail", "em5-umbrella-popcorn-cloud", "em5-bees-paint-yellow-path",
            "em5-panda-kettle-pinwheels", "em5-robot-lentil-potato-freckles", "em5-flamingo-shades-a-flowerpot",
            "em5-finned-sock-in-gum-bubble",
            "en5-single-axis-solar-tracker", "en5-linear-fresnel-receiver", "en5-stratified-water-tank",
            "en5-induction-generator-rotor", "en5-offshore-tripod-foundation", "en5-oscillating-tidal-hydrofoil",
            "en5-battery-charge-vs-demand-dashboard", "en5-visible-infrared-spectral-split",
            "en5-rock-bed-air-storage", "en5-roof-daylight-tube",
            "fa5-ceramic-glaze-dip-line", "fa5-circular-cord-braider-bobbins", "fa5-carton-divider-grid-inserter",
            "fa5-bottle-annealing-tunnel", "fa5-optical-glass-sorting-gate", "fa5-vertical-hose-cooling-bath",
            "fa5-film-web-edge-sensors", "fa5-double-groove-carton-creasing", "fa5-foundry-sand-vibrating-screen",
            "fa5-bakery-tray-turnover-hook",
            "fl5-california-poppy-four-petals", "fl5-butterfly-pea-banner-petal", "fl5-nemophila-five-purple-spots",
            "fl5-japanese-quince-red-cups", "fl5-ceropegia-lantern-cage", "fl5-yellow-erythronium-reflexed",
            "fl5-algerian-iris-yellow-stripe", "fl5-flame-lily-reflexed-red-yellow", "fl5-coral-tree-upright-raceme",
            "fl5-dombeya-pink-hanging-globe",
            "fo5-circassian-chicken", "fo5-stroopwafel-caramel-seam", "fo5-scone-jam-butter", "fo5-karaage-lemon",
            "fo5-satay-banana-leaf-fan", "fo5-spanish-tortilla-wedge", "fo5-pastilla-cinnamon-crosshatch",
            "fo5-tequeno-spiral-seam", "fo5-brigadeiro-paper-cups", "fo5-lancashire-hotpot",
            "fr5-kiwano-horned-jelly", "fr5-blue-sausage-pods", "fr5-split-akebia-pod", "fr5-red-aronia-cluster",
            "fr5-monstera-open-scales", "fr5-pandan-fruit-keys", "fr5-monkey-orange-sections",
            "fr5-bergamot-bumpy-rind", "fr5-amla-six-grooves", "fr5-date-cluster-two-stages",
            "gd5-wheelbarrow-seedling-divider", "gd5-pruning-hook-protective-mouth", "gd5-corner-hose-guide-roller",
            "gd5-grafting-tape-desk-dispenser", "gd5-rotary-seed-date-stamp", "gd5-rain-gutter-strainer-tail",
            "gd5-four-jaw-pot-clamp", "gd5-hinged-stem-gauge", "gd5-soil-photo-color-cards",
            "gd5-mower-bag-folding-stand",
            "ge5-triangular-bipyramid-oblique", "ge5-eight-triangle-octahedron-net",
            "ge5-convex-polygon-diagonal-fan", "ge5-truncated-tetrahedron-faces", "ge5-three-rhombi-in-hexagon",
            "ge5-cyclic-quadrilateral-opposite-angles", "ge5-trapezoids-to-parallelogram",
            "ge5-regular-pentagon-star-gaps", "ge5-double-cone-circular-section", "ge5-convex-concave-interior-arcs",
            "gi5-wire-card-holder-gift", "gi5-fringed-kilim-name-charm", "gi5-ingredient-name-wooden-spoons",
            "gi5-star-clasp-folded-bead-bracelet", "gi5-wave-three-envelope-rack",
            "gi5-translucent-porcelain-portrait", "gi5-travel-keepsake-date-windows",
            "gi5-embroidered-bike-seat-pouch", "gi5-pull-string-puppet-ticket", "gi5-green-glass-candle-case",
            "ha5-paper-werewolf-stair-shadow", "ha5-scarecrow-foldout-invitation", "ha5-five-green-jelly-ghosts",
            "ha5-tombstone-candy-box-clasps", "ha5-four-glowing-pumpkin-eyes", "ha5-black-ribbon-candy-brooms",
            "ha5-cardboard-door-cloth-tongue", "ha5-translucent-orange-cat-buttons",
            "ha5-witch-hat-opening-to-candy-stairs", "ha5-half-mask-drawer-aligned-eyes",
            "hp5-three-glove-box-wall-rack", "hp5-sliding-eye-occluder-frame", "hp5-adjustable-rehab-foot-platform",
            "hp5-wrist-angle-training-model", "hp5-icu-raised-plastic-cable-bridge", "hp5-toy-xray-hand-model",
            "hp5-pediatric-color-queue-board", "hp5-three-ball-breathing-device", "hp5-room-name-visit-card-holder",
            "hp5-radiology-flat-apron-rack",
            "ht5-numbered-breakfast-bread-baskets", "ht5-flip-lobby-weather-board",
            "ht5-two-tier-window-breakfast-tray", "ht5-room-numbers-two-wall-stripes", "ht5-bouquet-pickup-wrap-box",
            "ht5-two-level-floor-reading-lamp", "ht5-flip-weekly-restaurant-hours", "ht5-valet-key-color-wall-box",
            "ht5-fabric-phone-nook-double-light", "ht5-children-picnic-kit-drawer",
            "in5-jaw-harp-vibrating-reed", "in5-tibetan-singing-bowl", "in5-angklung-bamboo-frame",
            "in5-serpent-wind-instrument", "in5-korean-moktak-slot", "in5-shekere-beaded-gourd",
            "in5-japanese-koto-strings", "in5-strapped-musical-spoons", "in5-bowed-saw-curved-steel",
            "in5-indian-ghatam-clay-pot",
            "ki5-ceramic-milk-saver-disc", "ki5-tambour-wood-bread-box", "ki5-triangle-rice-mold-insert",
            "ki5-pot-lid-spacing-clip", "ki5-double-wire-milk-frother", "ki5-crescent-ice-mold",
            "ki5-wooden-sushi-chopstick-tray", "ki5-split-oil-vinegar-pitcher", "ki5-folding-mesh-toast-basket",
            "ki5-mushroom-brush-drip-stand",
            "lv5-historic-streetcar-turntable", "lv5-hi-rail-service-truck", "lv5-articulated-tracked-forest-carrier",
            "lv5-balloon-tire-coast-survey", "lv5-recumbent-tadpole-trike", "lv5-panoramic-valley-coach",
            "lv5-rural-train-folded-step-access", "lv5-hill-handcart-brake-shoes", "lv5-vineyard-straddle-harvester",
            "lv5-rubber-guided-tunnel-service-vehicle",
            "li5-stepped-metal-book-shelf", "li5-reserved-book-pickup-basket", "li5-double-sided-loan-wire-marker",
            "li5-v-cradle-book-scanner", "li5-garden-swap-shelf-rainguard", "li5-reading-club-window-tabs",
            "li5-monthly-magazine-drawer", "li5-watermark-light-table", "li5-quiet-headphone-stand",
            "li5-timed-reading-light-panel",
            "ma5-coin-toss-probability-bars", "ma5-five-equal-number-line-steps", "ma5-three-value-moving-window",
            "ma5-five-symmetric-dot-plot", "ma5-quarter-half-whole-strips", "ma5-three-equal-ring-fractions",
            "ma5-one-to-one-mapping", "ma5-two-card-permutations", "ma5-odd-square-difference",
            "ma5-negative-slope-rise-run",
            "mu5-backlit-cracked-porcelain-plate", "mu5-forged-cast-window-iron", "mu5-multilingual-city-floor-map",
            "mu5-rotating-light-solar-barge-relief", "mu5-two-lute-soundboards", "mu5-six-ceramic-temperature-tiles",
            "mu5-painting-restoration-transparent-overlay", "mu5-museum-rivet-and-joint",
            "mu5-textile-warp-display-frame", "mu5-kinetic-sculpture-three-leaves",
            "my5-talos-bronze-cretan-shore", "my5-lagarfljot-ring-and-lake-worm", "my5-lamia-comb-and-webbed-feet",
            "my5-simurgh-peacock-lion-wings", "my5-aitvaras-flame-over-chimney", "my5-sang-kancil-crocodile-bridge",
            "my5-umibozu-dark-round-head", "my5-balor-giant-eye-profile", "my5-qalupalik-seaweed-hair",
            "my5-rusalka-linen-river-reflection",
            "na5-tidal-sand-ridges", "na5-fulgurite-dark-sand", "na5-sinkhole-soil-rings", "na5-tombolo-sand-link",
            "na5-braided-river-bars", "na5-glowing-mycelium", "na5-desert-stone-pavement",
            "na5-stalactite-stalagmite-column", "na5-medial-moraine-confluence", "na5-clay-slope-gullies",
            "ny5-new-year-sealed-letter-box", "ny5-kagami-mochi-mandarin", "ny5-lunar-new-year-eight-sweets",
            "ny5-georgian-chichilaki-shavings", "ny5-catalan-nassos-parade-puppet", "ny5-first-walk-trail-ribbon",
            "ny5-new-year-suspension-bridge-lights", "ny5-midnight-paper-sorting-cart",
            "ny5-rosh-hashanah-apples-honey", "ny5-songkran-silver-flower-water-bowl",
            "or5-pulmonary-valve-three-cusps", "or5-hallux-two-sesamoids", "or5-knee-crossed-cruciate-ligaments",
            "or5-henle-loop-descending-ascending", "or5-eustachian-tube-oblique-section",
            "or5-alveolar-sac-capillaries", "or5-jaw-joint-articular-disc", "or5-thumb-saddle-joint",
            "or5-inferior-oblique-eye-muscle", "or5-cerebellar-arbor-vitae",
            "pl5-daphnis-keeler-wakes", "pl5-aegaeon-g-ring-arc", "pl5-chariklo-double-rings",
            "pl5-psyche-radar-shape", "pl5-despina-neptune-shadow", "pl5-methone-smooth-egg",
            "pl5-hektor-elongated-with-moon", "pl5-shackleton-permanent-shadow", "pl5-valles-marineris-branches",
            "pl5-occator-salt-faculae",
            "pt5-ceropegia-silver-heart-chain", "pt5-emerald-begonia-silver-dots", "pt5-arrowhead-aquatic-leaves",
            "pt5-darmera-scalloped-umbrella", "pt5-rhaphidophora-even-splits", "pt5-desert-rose-swollen-caudex",
            "pt5-japanese-umbrella-pine-whorls", "pt5-marsilea-four-leaf-rosettes", "pt5-dwarf-umbrella-sedge-fans",
            "pt5-purple-perilla-leaf-pair",
            "pr5-clarinet-repair-leak-light", "pr5-agronomy-seed-drawer", "pr5-museum-wall-type-mockup",
            "pr5-sign-painter-reflective-samples", "pr5-elevator-button-test-panel", "pr5-voice-director-cue-screen",
            "pr5-urban-tree-diameter-tape", "pr5-farrier-two-horseshoe-sizes", "pr5-pool-water-color-card",
            "pr5-roof-tile-spacing-template",
            "pu5-norinori-shaded-dominoes", "pu5-gokigen-naname-corner-counts", "pu5-thermometers-bulbs-and-totals",
            "pu5-magnets-polar-dominoes", "pu5-dosun-fuwari-balloon-and-iron", "pu5-choco-banana-rectangles",
            "pu5-nawabari-boundary-sides", "pu5-lighthouses-ships-in-sight", "pu5-snake-path-row-column-totals",
            "pu5-binairo-balanced-zero-one",
            "re5-mimeograph-ink-drum", "re5-super-eight-camera-leather-case", "re5-acetate-slide-glass-case",
            "re5-shortwave-window-accordion-antenna", "re5-pocket-tv-brightness-slider", "re5-knit-row-counter",
            "re5-mechanical-page-number-stamp", "re5-crank-payroll-slip-printer", "re5-folding-sight-pocket-compass",
            "re5-green-vfd-pocket-calculator",
            "rb5-low-shelf-charging-dock", "rb5-desktop-crumb-tube-robot", "rb5-hanging-sample-tag-vacuum",
            "rb5-rolling-cube-shifting-mass", "rb5-felt-arm-coffee-line", "rb5-soft-pipe-inspection-clamp",
            "rb5-fabric-climber-fan-feet", "rb5-algae-sample-bottles-to-light", "rb5-tulip-observer-light",
            "rb5-two-arm-curtain-helper",
            "ss5-two-weights-spring-demo", "ss5-clock-and-fraction-wheel", "ss5-curved-color-matching-foil",
            "ss5-earth-model-separable-halves", "ss5-clay-tablet-sand-relief", "ss5-swinging-paper-trace-card",
            "ss5-daily-name-homework-cubbies", "ss5-two-l-card-viewfinder", "ss5-classroom-memory-silhouette-cards",
            "ss5-tabletop-water-cycle-model",
            "se5-ruby-seadragon-tail", "se5-wolf-eel-rock-den", "se5-red-king-crab-spines",
            "se5-mandarinfish-colored-swirls", "se5-purple-sea-pen-stalk", "se5-mobula-surface-leap",
            "se5-striped-marlin-sail", "se5-many-armed-sun-star", "se5-spider-strombus-shell-fingers",
            "se5-sea-butterfly-translucent-shell",
            "sk5-regulus-moon-occultation", "sk5-summer-triangle-three-stars", "sk5-ursa-minor-around-polaris",
            "sk5-mars-and-blue-spica", "sk5-omega-sun-mirage", "sk5-ice-crystal-light-pillars",
            "sk5-parhelic-circle-horizontal-arc", "sk5-earthshine-beside-crescent", "sk5-cassiopeia-w-pattern",
            "sk5-penumbral-lunar-eclipse",
            "sp5-omega-centauri-cluster", "sp5-ngc7009-saturn-nebula-knots", "sp5-bok-globule-silhouette",
            "sp5-microlensing-single-peak", "sp5-xray-binary-accretion-stream", "sp5-euv-solar-coronal-hole",
            "sp5-small-magellanic-cloud", "sp5-pulsar-observer-beam", "sp5-galaxy-cluster-hot-gas-bubbles",
            "sp5-dust-disk-two-wavelengths",
            "sc5-near-shoemaker-four-panels", "sc5-new-horizons-dish-and-rtg", "sc5-pioneer-10-dish-power-booms",
            "sc5-solar-orbiter-heat-shield-windows", "sc5-soho-folded-solar-panels",
            "sc5-deep-impact-two-science-modules", "sc5-change-four-lunar-rover-ramp", "sc5-lro-side-panel-and-dish",
            "sc5-euclid-optical-aperture-and-shield", "sc5-bepicolombo-stacked-orbiters",
            "sr5-rhythmic-ribbon-spiral", "sr5-discus-throw-sector", "sr5-high-jump-color-mat",
            "sr5-pole-vault-bent-pole", "sr5-goalball-tactile-court", "sr5-rugby-wheelchair-hubguard",
            "sr5-netball-hoop-semicircle", "sr5-downhill-bike-wooden-berm", "sr5-bandy-ball-and-crossed-sticks",
            "sr5-roller-derby-track-helmets",
            "ty5-magnetic-wood-ball-maze", "ty5-squeeze-dinosaur-cheeks", "ty5-bead-snake-around-post",
            "ty5-wooden-stacked-stars", "ty5-windup-bee-wooden-clamp", "ty5-jointed-rod-dancing-puppet",
            "ty5-rolling-paper-flower", "ty5-sliding-pocket-color-discs", "ty5-rolling-caterpillar-bell",
            "ty5-striped-paper-bird-racket-game",
            "ts5-dutch-woonerf-entry", "ts5-british-low-emission-zone", "ts5-canadian-high-occupancy-lane",
            "ts5-australian-koala-crossing", "ts5-norwegian-chain-fitting-bay", "ts5-scenic-lookout-binocular-panel",
            "ts5-italian-ztl-zone", "ts5-underground-parking-space-counts", "ts5-swedish-snowmobile-route",
            "ts5-french-voie-verte",
            "un5-ecology-four-square-quadrat", "un5-adjustable-campus-sketch-stand",
            "un5-three-story-vibration-tower", "un5-hearing-frequency-teaching-chart", "un5-campus-tool-loan-boxes",
            "un5-architecture-solar-shadow-dome", "un5-nested-shared-presentation-racks",
            "un5-field-study-rain-cover", "un5-audio-history-route-map", "un5-layered-sample-bend-mold",
            "ve5-black-eyed-pea-open-pod", "ve5-gai-lan-thick-stems", "ve5-daikon-longitudinal-cut",
            "ve5-jicama-white-wedge", "ve5-radicchio-white-vein-star", "ve5-watermelon-radish-rings",
            "ve5-roasted-piquillo-peppers", "ve5-portuguese-collard-rib", "ve5-round-lemon-cucumber-slice",
            "ve5-taro-purple-fleck-section",
            "we5-daytime-sea-breeze-front", "we5-lake-effect-snow-band", "we5-shelf-cloud-gust-front",
            "we5-three-way-cold-pool", "we5-three-level-wind-shear", "we5-tipping-bucket-rain-gauge",
            "we5-cyclone-eye-and-rainbands", "we5-katabatic-valley-flow", "we5-convective-mixing-layer-height",
            "we5-dry-air-intrusion-notch",
            "zo5-malayan-sun-bear-chest-mark", "zo5-andean-condor-white-ruff", "zo5-caracal-ear-tuft-profile",
            "zo5-northern-bald-ibis-curved-bill", "zo5-sitatunga-splayed-hooves", "zo5-black-necked-swan-family",
            "zo5-wrybill-asymmetric-tip", "zo5-hoatzin-blue-face-crest", "zo5-american-bison-high-shoulder",
            "zo5-gemsbok-face-and-straight-horns",
            // active-theme-expansion-6: ten to a theme.
            "af6-powered-paraglider-pilot-harness", "af6-blended-wing-passenger-concept",
            "af6-parasol-monoplane-open-struts", "af6-closed-box-wing-front", "af6-pusher-prop-research-plane",
            "af6-biplane-n-shaped-struts", "af6-flying-wing-glider-winglets", "af6-three-parallel-prop-test-frame",
            "af6-twin-boom-survey-aircraft", "af6-trainer-retracted-float-profile",
            "ap6-runway-service-road-controlled-crossing", "ap6-far-end-second-taxiway-exit",
            "ap6-apron-belt-loader-aircraft-hold", "ap6-night-runway-stop-bar", "ap6-terminal-pier-transfer-corridor",
            "ap6-aircraft-potable-water-service", "ap6-four-light-aircraft-tiedowns",
            "ap6-terminal-bus-remote-stand-route", "ap6-night-apron-stand-floodlights",
            "ap6-arrivals-conveyor-overhead-bridge",
            "am6-pendulum-gondola-oval-track", "am6-rotating-directions-sign", "am6-chair-swing-varied-chains",
            "am6-train-entering-thick-station-arch", "am6-observation-elevator-two-heights",
            "am6-carousel-horse-music-box", "am6-two-adjustable-queue-gates", "am6-rotating-tunnel-walkway",
            "am6-rising-rope-rings-and-targets", "am6-night-train-ticket-strip",
            "an6-chinese-water-deer-tusks", "an6-maned-wolf-long-legs", "an6-borneo-bearded-pig",
            "an6-greater-kudu-body-stripes", "an6-pronghorn-forked-horns", "an6-crested-gecko-lashes",
            "an6-bharal-blue-sheep", "an6-crested-porcupine-quills", "an6-markhor-double-spiral-horns",
            "an6-sun-bear-bib-and-long-tongue",
            "ar6-herringbone-brick-spandrel", "ar6-turning-fan-stair-treads", "ar6-butterfly-roof-central-gutter",
            "ar6-scissor-frame-pavilion", "ar6-muqarnas-porch-niche", "ar6-semicircular-apse-two-windows",
            "ar6-three-hinged-timber-arch", "ar6-stone-gargoyle-drain-outlet", "ar6-stone-arch-impost-and-jamb",
            "ar6-plaza-four-slopes-linear-drain",
            "bo6-lake-kayak-sail-outrigger", "bo6-egyptian-felucca-lateen-sail", "bo6-venice-vaporetto-open-boarding",
            "bo6-surf-kayak-raised-bow", "bo6-lighthouse-service-boat", "bo6-harbor-line-handling-boat",
            "bo6-double-scull-crossed-oars", "bo6-kerala-vallam-raised-stern", "bo6-fjord-electric-ferry",
            "bo6-wing-sail-catamaran-trampoline",
            "bu6-icelandic-turf-roof-house", "bu6-wetlands-observation-cube",
            "bu6-stacked-neighborhood-workshop-awnings", "bu6-seafront-fan-eave-pavilion",
            "bu6-textile-mill-red-sawtooth-roof", "bu6-student-residence-oval-courtyard",
            "bu6-adobe-guesthouse-vent-tower", "bu6-gymnasium-four-asymmetrical-porticos",
            "bu6-sloped-city-greenhouse", "bu6-harbor-customs-stacked-arches",
            "ca6-forward-sliding-city-door", "ca6-three-piece-rear-glass", "ca6-rear-fender-skirt",
            "ca6-rear-engine-exposed-radiator", "ca6-electric-city-car-colored-trim",
            "ca6-hidden-headlamp-sedan-pair", "ca6-rumble-seat-open-coupe", "ca6-cutback-city-coupe-hatch",
            "ca6-picnic-car-upright-hatch-canopy", "ca6-split-front-family-car",
            "ce6-middle-lamella-plant-junction", "ce6-diatom-overlapping-shell-valves",
            "ce6-euglena-eyespot-and-flagellum", "ce6-plant-storage-central-vacuole",
            "ce6-smooth-muscle-crossed-layers", "ce6-moss-leaf-chloroplast-mosaic", "ce6-yeast-budding-neck-and-scar",
            "ce6-plant-plasmodesma-channel", "ce6-sensory-neuron-t-junction", "ce6-adipocyte-lipid-droplet",
            "ck6-gridiron-pendulum-two-metals", "ck6-hourglass-sand-bridge-section", "ck6-two-zone-sliding-time-bars",
            "ck6-ship-watch-clock-sectors", "ck6-horizontal-sundial-seasonal-shadow", "ck6-hook-escapement-two-steps",
            "ck6-cuckoo-clock-weight-and-door", "ck6-vertical-water-clock-float", "ck6-bell-hammer-side-key",
            "ck6-four-mode-digital-display-cube",
            "cm6-coastal-signal-flags-two-directions", "cm6-postal-money-order-perforations",
            "cm6-crane-cabin-hand-signal", "cm6-video-call-speaker-and-muted-box", "cm6-four-segment-call-tower",
            "cm6-waveform-and-transcript-alignment", "cm6-bike-courier-document-bag", "cm6-phone-patch-panel-jacks",
            "cm6-noticeboard-photo-and-caption-clips", "cm6-open-palm-greeting-motion",
            "cp6-ram-riser-four-modules", "cp6-mini-computer-sliding-filter", "cp6-matrix-keyboard-row-column",
            "cp6-zoomed-cursor-three-pixels", "cp6-window-focus-route-map", "cp6-under-monitor-connection-dock",
            "cp6-offline-layout-two-text-boxes", "cp6-three-process-context-switch-timeline",
            "cp6-rotating-optical-encoder-ring", "cp6-memory-page-three-state-blocks",
            "co6-steel-roof-truss-low-supports", "co6-open-round-column-rebar", "co6-pile-cap-three-supports",
            "co6-basement-excavation-cross-braces", "co6-lowered-prefab-stair", "co6-sliding-wall-form-rails",
            "co6-composite-column-corner", "co6-concrete-boom-s-hose", "co6-retaining-wall-drainage-section",
            "co6-lifting-spreader-two-pipes",
            "ct6-mackenzie-delta-five-channels", "ct6-caspian-with-aral-remnants", "ct6-bab-el-mandeb-perim",
            "ct6-western-patagonia-fjords", "ct6-oresund-saltholm-strait", "ct6-western-australia-shark-bay",
            "ct6-amery-ice-shelf-bay", "ct6-yucatan-cuba-channel", "ct6-guiana-shield-between-basins",
            "ct6-gibraltar-europe-africa",
            "cu6-big-nose-sorting-mail", "cu6-lampshade-upside-down-hat", "cu6-jam-nose-six-fingers",
            "cu6-turtle-backpack-spring-rainboot", "cu6-kite-knots-around-horns",
            "cu6-pebble-collector-numbered-cushion", "cu6-bell-and-paper-shadow-puppeteer",
            "cu6-big-ears-lid-opening-signal", "cu6-shopping-basket-kiwi-wheel", "cu6-paper-fish-window-magnet",
            "di6-stegouros-fanned-tail-plates", "di6-vallibonavenatrix-long-snout-spines",
            "di6-leaellynasaura-long-flexible-tail", "di6-rugops-rough-nasal-plate",
            "di6-wiehenvenator-heavy-hind-limbs", "di6-austroraptor-long-shallow-jaw",
            "di6-mahakala-curved-claw-and-toes", "di6-suskityrannus-round-snout-small-arms",
            "di6-minmi-low-head-osteoderms", "di6-miragaia-neck-plate-line",
            "elm6-mica-armor-mountain-pangolin", "elm6-flint-three-arms-honey-veins", "elm6-clay-ear-water-giant",
            "elm6-limestone-whisker-seal-two-bowls", "elm6-quartzite-cave-starfish-violet-joints",
            "elm6-pyrite-cube-sand-sentry", "elm6-hematite-turtle-hinged-plates",
            "elm6-ice-violin-three-frozen-strings", "elm6-pumice-dragonfly-floating-wingtips",
            "elm6-feldspar-ear-moonlight-stripes",
            "em6-inside-out-umbrella-sun", "em6-compass-ruler-pencil-triangle", "em6-climbing-shoe-chalk-mountain",
            "em6-hand-magnifier-and-stone", "em6-nap-crescents-and-mute", "em6-fragile-parcel-arrow-and-glass",
            "em6-leaf-charge-and-bicycle-route", "em6-brush-blank-canvas-three-drops",
            "em6-mirror-bow-handkerchief-bag", "em6-beach-bag-sunscreen-bottle-cap",
            "en6-thermophotovoltaic-returning-radiation", "en6-solar-chimney-collector-airflow",
            "en6-piezo-tile-electrodes", "en6-reverse-electrodialysis-membranes",
            "en6-gravitational-energy-two-heights", "en6-packed-bed-thermal-storage",
            "en6-triboelectric-surfaces-separating", "en6-otec-warm-and-cold-intakes",
            "en6-compressed-air-two-gauges", "en6-metro-regenerative-power-transfer",
            "fa6-rubber-sheet-deairing-rollers", "fa6-chocolate-enrobing-curtains", "fa6-paper-pulp-draining-mesh",
            "fa6-float-glass-molten-tin", "fa6-ceramic-sintering-furnace-tray", "fa6-cold-wire-drawing-three-dies",
            "fa6-tin-can-seam-rollers", "fa6-pallet-inspection-light-gates", "fa6-glass-line-air-cushion",
            "fa6-oil-water-separator-baffle",
            "fl6-snakehead-fritillary-checkered-bell", "fl6-tigridia-three-petals-speckles",
            "fl6-cardinal-lobelia-red-lips", "fl6-epimedium-four-spurs", "fl6-pompon-dahlia-petal-rings",
            "fl6-osteospermum-spoon-petals", "fl6-white-calla-spathe-and-spadix",
            "fl6-black-eyed-susan-vine-dark-center", "fl6-scabiosa-pincushion-center",
            "fl6-dicentra-three-bleeding-hearts",
            "fo6-georgian-lobiani-bean-cross-section", "fo6-pao-de-queijo-cracked-buns",
            "fo6-khao-soi-crunchy-noodles", "fo6-bobotie-egg-custard-top", "fo6-oyakodon-egg-and-scallions",
            "fo6-pasteis-de-nata-caramel-top", "fo6-msemen-open-layered-corner",
            "fo6-haleem-with-fried-onions-and-lemon", "fo6-spanakopita-spinach-corner",
            "fo6-halo-halo-ube-layered-glass",
            "fr6-ripe-bitter-melon-red-arils", "fr6-guabiroba-orange-seed-cluster", "fr6-natal-plum-milk-line",
            "fr6-sea-grapes-green-to-purple", "fr6-duku-translucent-segments", "fr6-white-mulberry-cluster",
            "fr6-mirabelle-freckled-halves", "fr6-korean-melon-white-grooves", "fr6-mamey-sapote-glossy-seed",
            "fr6-miracle-berry-single-seed",
            "gt6-sowing-line-three-spacing-beads", "gt6-soil-corer-layered-sample", "gt6-root-ball-fork-and-trowel",
            "gt6-garden-nozzle-three-water-fans", "gt6-orchard-notched-branch-spreader",
            "gt6-two-state-leaf-moisture-stakes", "gt6-soft-figure-eight-plant-tie",
            "gt6-two-ear-seedling-ring-latch", "gt6-half-moon-lawn-edger", "gt6-hose-guide-stake-roller",
            "ge6-cavalieri-equal-slices", "ge6-body-diagonal-cube-hexagon", "ge6-two-parabola-tangents",
            "ge6-voronoi-six-sites", "ge6-pentagon-exterior-angles-full-turn",
            "ge6-cube-inscribed-sphere-contact-points", "ge6-archimedean-spiral-radial-spacing",
            "ge6-pedal-triangle-perpendicular-feet", "ge6-square-four-arcs-star", "ge6-radical-axis-common-chord",
            "gi6-stone-box-three-sky-photos", "gi6-pull-tab-card-window", "gi6-recycled-paper-ribbon-reels",
            "gi6-candy-wrap-pull-apart-box", "gi6-birthday-flags-envelope", "gi6-pressed-flower-bookmark-case",
            "gi6-wall-print-tube-handle", "gi6-cloth-envelope-stitched-button", "gi6-initial-cutout-gift-box",
            "gi6-music-box-seasonal-panorama",
            "ha6-cat-shadow-two-tone-paper-moon", "ha6-jar-three-hanging-paper-ghosts",
            "ha6-leaf-lantern-fringed-shadow", "ha6-broken-umbrella-bat-costume",
            "ha6-spider-puppet-cardboard-shadow", "ha6-cracked-wooden-mask-orange-lining",
            "ha6-cardboard-hands-stair-rail", "ha6-perforated-potato-print-cloth",
            "ha6-overturned-costume-basket-striped-socks", "ha6-spooky-story-cards-in-dark-envelopes",
            "hp6-wristband-label-printer-stand", "hp6-pediatric-animal-height-marker",
            "hp6-two-waiting-chairs-armrests", "hp6-courtyard-window-reading-bench",
            "hp6-three-way-corridor-guidance-stripes", "hp6-sterile-supply-cabinet-color-cards",
            "hp6-bedside-panel-indicator-row", "hp6-ward-laundry-cart-two-bags",
            "hp6-adjustable-exam-stool-five-spokes", "hp6-rehab-parallel-bars-markings",
            "ht6-luggage-rack-folding-straps", "ht6-night-corridor-niche-lamp", "ht6-reversible-door-service-hanger",
            "ht6-garden-room-double-glass-opening", "ht6-small-linen-cart-clean-and-used",
            "ht6-reception-cycling-helmet-rack", "ht6-breakfast-jam-rack-and-trays", "ht6-wall-bed-and-low-seat",
            "ht6-suite-closet-slide-out-luggage-tray", "ht6-breakfast-card-through-door-tray",
            "in6-bansuri-wraps-and-finger-holes", "in6-estonian-kannel-fan-strings",
            "in6-bendir-front-back-buzz-strings", "in6-bombo-leguero-v-lacing", "in6-didgeridoo-flared-wood-bell",
            "in6-alphorn-curved-alpine-bell", "in6-ghatam-clay-pot-and-hands", "in6-kendang-two-drum-heads",
            "in6-japanese-sho-bamboo-pipes", "in6-peruvian-cajon-panel-sound-hole",
            "kt6-rotary-grater-cheese-ribbons", "kt6-tilting-tea-carafe-two-chambers",
            "kt6-bottle-brush-spiral-bristles", "kt6-wooden-pastry-wheel-dashed-cut",
            "kt6-french-press-descending-filter", "kt6-recessed-scales-square-platform",
            "kt6-dish-rack-spoon-drip-tray", "kt6-butter-box-press-wire", "kt6-thermos-double-wall-vacuum",
            "kt6-knife-block-two-slot-depths",
            "lv6-snowplow-v-blade-front", "lv6-hi-rail-pickup-wheel-modes",
            "lv6-forest-forwarder-articulated-grapple", "lv6-warehouse-order-picker-mast",
            "lv6-six-wheel-amphibious-atv", "lv6-rubber-tired-tram-center-guide", "lv6-rack-railway-center-gear",
            "lv6-accessible-shuttle-side-ramp", "lv6-vineyard-straddle-harvester", "lv6-orchard-fruit-crate-train",
            "lb6-book-in-open-locker-cubby", "lb6-periodicals-current-and-bound", "lb6-binding-page-order-magnifier",
            "lb6-reserved-books-three-tier-cart", "lb6-hexagonal-childrens-reading-nook",
            "lb6-map-storage-to-work-surface", "lb6-shelf-mirror-and-two-light-sources",
            "lb6-thin-illuminated-shelf-wayfinding", "lb6-subject-color-plates-row-end",
            "lb6-reading-carrel-and-shared-table",
            "ma6-catalan-paths-diagonal-boundary", "ma6-euclid-thirteen-by-eight-squares",
            "ma6-natural-logarithm-tangents", "ma6-two-dice-diagonal-sums", "ma6-scatter-outlier-moving-mean",
            "ma6-three-to-two-equal-grids", "ma6-minimum-spanning-tree-short-edges",
            "ma6-set-difference-left-crescent", "ma6-inverse-proportion-equal-rectangles",
            "ma6-three-weight-moving-convolution",
            "mu6-mechanical-visitor-counter-drums", "mu6-fish-fossil-and-stone-strata",
            "mu6-three-audio-guide-headphone-docks", "mu6-travel-display-case-sprung-platform",
            "mu6-glass-bead-restoration-pattern", "mu6-rotating-archaeology-model-service-hatch",
            "mu6-waterlogged-wood-preservation-tank", "mu6-plaster-mask-damage-overlay",
            "mu6-textile-mount-black-hanger", "mu6-place-name-panel-opening-flap",
            "my6-basajaun-forest-footprint", "my6-afanc-lake-heavy-tail", "my6-serpopard-twined-neck-relief",
            "my6-amemasu-spotted-lake-fish", "my6-puca-horse-and-hare-shadows", "my6-tatzelwurm-forelegs-heavy-tail",
            "my6-hiisi-elk-antlers-ski-tracks", "my6-tsuchinoko-barrel-body", "my6-camahueto-single-bright-horn",
            "my6-iara-two-tone-river-hair",
            "na6-yardang-tapering-ridges", "na6-karst-spring-fan", "na6-sea-stack-foam-ring",
            "na6-esker-gravel-snake", "na6-river-rock-pothole", "na6-lagoon-flood-tide-delta",
            "na6-weathered-corestone-colluvium", "na6-anticline-syncline-strata", "na6-ice-push-lake-ridge",
            "na6-marsh-channel-natural-levees",
            "ny6-new-year-time-capsule-letter", "ny6-snow-bridge-three-lanterns", "ny6-countdown-fogged-glass",
            "ny6-rooftop-shadow-numerals", "ny6-painted-cardboard-stars-garland",
            "ny6-first-breakfast-three-tea-glasses", "ny6-handmade-wooden-ornaments-on-tree",
            "ny6-midnight-drawer-wish-papers", "ny6-city-lantern-asymmetric-year-halo",
            "ny6-rooftop-new-year-bell-rings",
            "or6-carpal-tunnel-tendon-bundle", "or6-larynx-open-and-closed", "or6-pancreas-duodenal-c-loop",
            "or6-kidney-calyces-renal-pelvis", "or6-mesentery-fan-vessels", "or6-eye-anterior-chamber-angle",
            "or6-rotator-cuff-four-tendon-zones", "or6-diaphragm-breathing-dome", "or6-jaw-disc-two-mouth-positions",
            "or6-cochlea-three-fluid-chambers",
            "pl6-margaret-uranus-periapsis", "pl6-polydeuces-trailing-dione", "pl6-naiad-thalassa-wave-crossings",
            "pl6-sao-neptune-inclined-orbit", "pl6-sedna-elongated-orbit", "pl6-quaoar-ring-outside-roche-limit",
            "pl6-acidalia-cloud-boundaries", "pl6-mercury-rembrandt-basin", "pl6-jupiter-galilean-scale",
            "pl6-pluto-wright-mons",
            "pt6-xanthorrhoea-grass-tree-crown", "pt6-spiral-aloe-five-leaf-arms",
            "pt6-lycopodium-creeping-stem-strobili", "pt6-huperzia-layered-leaf-tips",
            "pt6-water-hyacinth-floating-petioles-roots", "pt6-araucaria-horizontal-branch-whorls",
            "pt6-spanish-moss-hanging-tufts", "pt6-silk-tree-bipinnate-leaflets", "pt6-sundew-round-leaf-dew",
            "pt6-brahmi-opposite-fleshy-leaves",
            "pr6-watermark-maker-wire-mesh", "pr6-upholsterer-four-tuft-buttons", "pr6-piano-tuning-pin-and-hammer",
            "pr6-foley-footsteps-sand-gravel", "pr6-tin-embossing-wave-pattern", "pr6-sign-painter-letter-stencil",
            "pr6-felt-maker-layered-roll", "pr6-shoe-last-toe-line-tape", "pr6-soil-profile-sample-tray",
            "pr6-field-recordist-stream-windshield",
            "pu6-kurotto-neighbor-cluster-area", "pu6-shimaguni-separated-room-islands",
            "pu6-mochikoro-diagonally-linked-rectangles", "pu6-sashigane-l-shaped-regions",
            "pu6-putteria-region-areas", "pu6-yajisan-kazusan-covered-clue", "pu6-barns-loop-with-ice-crossing",
            "pu6-tatamibari-three-room-orientations", "pu6-sukoro-connected-number-neighbors",
            "pu6-shugaku-futons-and-pillow-counts",
            "re6-mechanical-taximeter-price-drums", "re6-moving-tape-timer-needle",
            "re6-green-portable-word-processor", "re6-paper-tape-reader-spools",
            "re6-modular-player-spring-cassette-lid", "re6-slide-viewer-transparent-frame",
            "re6-analog-detector-indicator-needle", "re6-embossing-label-wheel", "re6-electronic-chess-move-lights",
            "re6-pocket-dictionary-side-card",
            "rb6-shore-cleanup-basket-and-floats", "rb6-low-robot-sports-ball-basket",
            "rb6-terrace-plant-scanner-uv-sensor", "rb6-six-leg-field-robot-on-log", "rb6-seed-sorter-air-nozzle",
            "rb6-robot-hand-sewing-two-grips", "rb6-book-scanner-air-page-turn",
            "rb6-laundry-robot-two-cloth-corners", "rb6-two-paper-robots-shared-aisle", "rb6-stage-puppet-head-motion",
            "sh6-classroom-cubby-and-backpack", "sh6-magnetic-coastline-template", "sh6-two-thermal-expansion-models",
            "sh6-school-rain-gauge-record-card", "sh6-sliding-classroom-task-cards",
            "sh6-portable-stage-interlocking-steps", "sh6-pinned-student-drawing-sliding-down",
            "sh6-rotating-picture-word-board", "sh6-folding-desk-privacy-panels",
            "sh6-clay-impressions-ceramics-class",
            "sl6-giant-clam-turquoise-mantle", "sl6-garden-eels-seagrass", "sl6-red-scorpionfish-spines",
            "sl6-lemon-shark-matched-dorsal-fins", "sl6-sea-butterfly-clear-shell", "sl6-blue-dragon-sea-slug-cerata",
            "sl6-golden-jellyfish-frilled-arms", "sl6-red-lipped-batfish-on-sand", "sl6-black-coral-white-polyps",
            "sl6-armored-deep-sea-shrimp",
            "sk6-daytime-moon-through-cloud-gap", "sk6-city-light-dome-star-loss", "sk6-dust-band-islands-of-light",
            "sk6-alpenglow-on-one-summit", "sk6-crossed-contrails-at-two-heights", "sk6-migrating-birds-across-moon",
            "sk6-light-reflected-under-low-cloud", "sk6-matte-blue-inland-horizon", "sk6-corona-borealis-stellar-arc",
            "sk6-bootes-arcturus-kite",
            "sp6-cartwheel-galaxy-spokes", "sp6-hubble-tuning-fork", "sp6-pulsar-planet-timing-shift",
            "sp6-hh30-edge-on-disk-jets", "sp6-mira-red-giant-tail", "sp6-stellar-parallax-two-viewpoints",
            "sp6-white-dwarf-hot-cold-disk", "sp6-hr-sun-main-sequence", "sp6-local-group-galaxy-depth",
            "sp6-galaxy-cluster-jet-cavities",
            "sc6-juice-radar-boom-cross-arrays", "sc6-slim-lunar-round-landing-pads",
            "sc6-lisa-pathfinder-test-masses", "sc6-tandem-x-radar-swath", "sc6-pioneer-venus-four-entry-probes",
            "sc6-huygens-titan-main-parachute", "sc6-solar-orbiter-six-shield-apertures",
            "sc6-landsat-eight-scanner-and-array", "sc6-hayabusa-two-ryugu-sampler",
            "sc6-grace-fo-twin-satellite-ranging",
            "st6-korfball-netless-basket", "st6-jai-alai-cesta-bounce-wall", "st6-futnet-two-ball-arcs",
            "st6-ski-relay-exchange-gate", "st6-teqball-curved-table", "st6-speed-skating-crossover-zone",
            "st6-table-tennis-diagonal-short-serve", "st6-orienteering-control-routes",
            "st6-bocce-pallino-and-three-balls", "st6-high-jump-side-approach",
            "ty6-bath-waterwheel-three-gears", "ty6-childrens-weaving-frame", "ty6-tilted-wood-balance-two-rings",
            "ty6-sun-reactive-dragon-eggs", "ty6-toy-camera-pressable-ring", "ty6-push-frog-arm-cam",
            "ty6-spiral-tunnel-large-marble", "ty6-toy-weather-snow-chamber", "ty6-spring-balance-ball-upper-ring",
            "ty6-shadow-puppet-disc-stage",
            "ts6-italian-mandatory-roundabout", "ts6-norwegian-moose-warning", "ts6-turkish-priority-road-diamond",
            "ts6-spanish-minimum-speed-forty", "ts6-american-school-crossing-pentagon",
            "ts6-japanese-inverted-triangle-stop", "ts6-german-bicycle-street",
            "ts6-british-oncoming-traffic-priority", "ts6-french-steep-descent", "ts6-irish-railway-barrier-diamond",
            "uv6-experimental-forest-diameter-tags", "uv6-archaeology-sample-grid-strings",
            "uv6-model-bridge-test-bench", "uv6-student-club-courtyard-stalls", "uv6-course-registration-two-queues",
            "uv6-campus-radio-window-microphone", "uv6-geology-thin-section-slide-rack",
            "uv6-fine-arts-flat-file-drawers", "uv6-lecture-hall-symmetric-stairs",
            "uv6-residence-curved-study-tables",
            "ve6-field-pea-open-pod", "ve6-jicama-crisp-white-section", "ve6-water-spinach-hollow-stems",
            "ve6-gai-lan-flat-leaves-white-buds", "ve6-delicata-squash-longitudinal-stripes",
            "ve6-yardlong-beans-bunched-pods", "ve6-tatsoi-spoon-leaf-rosette", "ve6-bengal-eggplant-stripe-calyx",
            "ve6-white-endive-yellow-tips", "ve6-bamboo-shoot-open-sheaths",
            "we6-snowfall-merging-with-cloud-base", "we6-haboob-desert-dust-wall", "we6-pyrocumulus-smoke-column",
            "we6-sea-fog-advancing-inland", "we6-polar-low-cloud-spiral", "we6-warm-front-three-cloud-levels",
            "we6-radar-showers-rain-bridge", "we6-sleet-layer-boundary", "we6-freezing-rain-rock-glaze",
            "we6-stationary-coastal-rain-band",
            "zo6-pygmy-goat-two-ramp-platform", "zo6-jaguar-overhead-viewing-glass", "zo6-rhino-mud-and-rubbing-log",
            "zo6-sloth-rope-and-shelter", "zo6-arctic-fox-burrow-cool-pocket", "zo6-otter-half-submerged-play-tunnel",
            "zo6-primate-rotating-feed-drums", "zo6-crane-shallows-nesting-platform",
            "zo6-nocturnal-exhibit-amber-curtain", "zo6-zebra-paddock-sliding-gate",
            // active-theme-expansion-7: ten to a theme.
            "af7-fenestron-ducted-tail-rotor", "af7-radial-cargo-engine-exhaust", "af7-seaplane-outrigger-floats",
            "af7-twin-prop-short-nose", "af7-open-cockpit-training-glider", "af7-inverted-gull-wing-test-plane",
            "af7-regional-airliner-cargo-hatch", "af7-sailplane-wheel-wingtip-skids", "af7-honeycomb-wing-cutaway",
            "af7-test-aircraft-empty-mounts",
            "ap7-terminal-two-control-lanes", "ap7-baggage-carts-coupling-hooks", "ap7-runway-hold-four-markings",
            "ap7-apron-wheel-chock-station", "ap7-airport-snowplow-low-blade", "ap7-terminal-two-timetable-faces",
            "ap7-departure-view-cones", "ap7-runway-end-arrestor-blocks", "ap7-ground-power-coiled-cable",
            "ap7-docking-guidance-green-sequence",
            "am7-train-rounded-last-car", "am7-gondola-summer-shutter", "am7-coin-digger-square-pit",
            "am7-hammer-game-three-hollows", "am7-show-schedule-ticket-punch", "am7-mini-river-lock",
            "am7-family-train-tunnel-exit", "am7-hook-wall-three-rings", "am7-carnival-balloon-cabinet",
            "am7-shadow-platform-tempo-sign",
            "an7-solenodon-long-snout", "an7-pika-hay-bundle", "an7-blesbok-white-blaze", "an7-fisher-long-tail",
            "an7-thorny-devil-false-head", "an7-silky-anteater-curled-tail", "an7-ringtail-striped-tail",
            "an7-kagu-striped-wing", "an7-duiker-forelock", "an7-four-eyed-opossum",
            "ar7-dentil-cornice-course", "ar7-relieving-arch-wall-section", "ar7-inverted-t-courtyard-stairs",
            "ar7-sloping-piers-roof-ribs", "ar7-rear-x-braces-two-floors", "ar7-cable-canopy-central-ring",
            "ar7-rotating-awning-louvers", "ar7-tudor-window-arch", "ar7-pediment-two-blind-niches",
            "ar7-pentagonal-stone-inlay",
            "bo7-canal-hand-towed-boat", "bo7-inflatable-boat-two-chambers", "bo7-lake-boat-transom-steps",
            "bo7-knarr-wide-cargo-hold", "bo7-swim-coach-boarding-ladder", "bo7-survey-boat-sounding-arm",
            "bo7-barge-stern-gate-chains", "bo7-night-fishing-boat-guide-lights", "bo7-harbor-launch-round-ports",
            "bo7-racing-yacht-bulb-keel",
            "bu7-tobacco-barn-square-vents", "bu7-canal-footbridge-watch-post", "bu7-small-observatory-slit",
            "bu7-laundry-two-rooflights", "bu7-corner-post-office-glass", "bu7-assignment-booth-blue-eave",
            "bu7-paper-store-four-vents", "bu7-covered-market-four-arches", "bu7-floodplain-clinic-open-ground",
            "bu7-ceramics-workshop-three-roofs",
            "ca7-opposed-wiper-sedan", "ca7-hinged-quarter-glass", "ca7-folding-rear-bumper-step",
            "ca7-split-lamp-city-suv", "ca7-spring-fuel-cover", "ca7-rear-tow-ball", "ca7-four-panel-solar-roof",
            "ca7-camera-mirror-sedan", "ca7-opposed-rear-doors", "ca7-flush-door-handles",
            "ce7-stoma-open-guard-cell-pair", "ce7-root-cap-shedding-cells", "ce7-lens-fibers-suture",
            "ce7-erythrocytes-capillary-three-stages", "ce7-erythrocyte-membrane-projections",
            "ce7-skeletal-muscle-striations", "ce7-seed-storage-protein-bodies",
            "ce7-airway-epithelium-beating-cilia", "ce7-cambium-growth-two-directions",
            "ce7-hair-cell-stereocilia-steps",
            "ck7-marine-clock-hinged-brass-cover", "ck7-mantel-clock-escapement-window", "ck7-two-faced-winding-tab",
            "ck7-twin-dials-on-wall-wedge", "ck7-hourglass-swivel-handle", "ck7-prayer-time-five-sectors",
            "ck7-two-split-lap-timer", "ck7-flip-alarm-snooze", "ck7-museum-master-clock-two-dials",
            "ck7-rail-synchronous-clock-terminals",
            "cm7-wired-desk-bell-call-plate", "cm7-semaphore-two-poses", "cm7-curved-speaking-tube",
            "cm7-sliding-message-direction-strips", "cm7-apartment-entry-buzzer-names",
            "cm7-silent-panel-open-hand-arrow", "cm7-wall-intercom-two-buttons",
            "cm7-answering-machine-empty-cassette-bay", "cm7-wind-and-signal-pennants", "cm7-wired-stage-intercom",
            "cp7-panel-power-button-alignment-tabs", "cp7-laptop-cooling-stand-two-ducts",
            "cp7-two-piece-ribbon-connector", "cp7-keyboard-exposed-x-switch", "cp7-cad-rotating-model-axes",
            "cp7-file-tree-two-expanded-rows", "cp7-card-reader-open-swivel-cover", "cp7-magnetic-webcam-slider",
            "cp7-pixel-run-length-strip", "cp7-processor-queue-three-tasks",
            "co7-mobile-mortar-mixer-swivel", "co7-gutter-elbows-wall-clamp", "co7-double-suction-glass-grip",
            "co7-fire-door-threshold-seal", "co7-perforated-corner-bead", "co7-string-line-and-plumb-bob",
            "co7-one-wheel-barrow", "co7-rolling-site-gate", "co7-insulation-peel-corner", "co7-temporary-power-box",
            "ct7-congo-kasai-confluence", "ct7-baltic-two-gulfs", "ct7-sao-francisco-curve",
            "ct7-great-basin-three-interior-drainages", "ct7-kimberley-bays-and-islets",
            "ct7-bunger-hills-three-lakes", "ct7-mekong-three-delta-mouths", "ct7-tunisia-sicily-narrow-water",
            "ct7-marlborough-sounds-inlets", "ct7-darien-isthmus-two-coasts",
            "cu7-wool-pocket-teacup", "cu7-hazelnut-two-tone-tuft", "cu7-upside-down-mushroom-smile",
            "cu7-oversized-baking-mitt", "cu7-twin-tails-three-mini-cones", "cu7-melting-snowflake-curled-nose",
            "cu7-yarn-ball-flat-paws", "cu7-three-eyed-bag-pouch", "cu7-thistle-monster-rain-beads",
            "cu7-chalkboard-side-monster",
            "di7-limusaurus-beak-and-heel", "di7-lesothosaurus-small-forward-head", "di7-kulindadromeus-leg-tufts",
            "di7-saichania-three-armor-rows", "di7-oryctodromeus-burrow-entrance", "di7-mononykus-single-claw",
            "di7-lambeosaurus-hatchet-crest", "di7-pisanosaurus-jaw-fossil", "di7-sinosauropteryx-banded-tail",
            "di7-jakapil-low-armor-plates",
            "elm7-bismuth-terrace-shoulder", "elm7-iron-spiral-heavy-ring", "elm7-copper-patina-split-body",
            "elm7-tungsten-crater-step", "elm7-xenon-glass-face-three-cells", "elm7-sulfur-layered-slabs",
            "elm7-boron-diagonal-crystal-spines", "elm7-argon-balloon-silver-chain",
            "elm7-magnesium-curled-ribbon-ears", "elm7-lead-plate-two-matte-lines",
            "em7-face-slipped-round-glasses", "em7-face-deflating-cheeks", "em7-bird-inspecting-coin",
            "em7-face-crooked-paper-cap", "em7-face-half-open-zipper", "em7-face-heart-cheek-spot",
            "em7-alert-cat-raised-cap", "em7-warm-face-red-flask", "em7-shy-face-behind-letter",
            "em7-face-clip-and-stop-hand",
            "en7-thermoelectric-hot-cold-blocks", "en7-wall-thermal-bridge", "en7-smart-meter-two-windows",
            "en7-trombe-wall-air-gaps", "en7-stratified-thermal-water-tank", "en7-micro-hydro-spiral-casing",
            "en7-wind-blade-two-pitch-angles", "en7-solar-dryer-double-glazing", "en7-production-demand-peaks",
            "en7-heat-gradient-along-rod",
            "fa7-bottle-label-inspection-rollers", "fa7-tile-mold-three-lane-conveyor",
            "fa7-glass-cutting-head-on-rail", "fa7-enclosed-laser-scanner", "fa7-tumbler-polish-media",
            "fa7-sheet-shear-blade-gap", "fa7-air-caster-load-platform", "fa7-modular-floor-cable-junction",
            "fa7-ceramic-glaze-three-cup-carrier", "fa7-loom-shuttle-and-warp",
            "fl7-physostegia-opposite-pink-tubes", "fl7-dierama-drooping-bells", "fl7-zaluzianskya-night-white-face",
            "fl7-azalea-filaments-and-blotch", "fl7-star-magnolia-white-petals", "fl7-spring-gentian-five-points",
            "fl7-streptocarpus-striped-throat", "fl7-nerine-reflexed-petals", "fl7-mexican-orange-white-blossom",
            "fl7-red-primrose-three-tiers",
            "fo7-ethiopian-firfir-injera", "fo7-esquites-corn-cup", "fo7-kleinur-loop-knot",
            "fo7-stoemp-vegetable-mash", "fo7-prebranac-bean-casserole", "fo7-serabi-pancake-bowl",
            "fo7-ondeh-ondeh-palm-sugar", "fo7-maultaschen-crimped-seams", "fo7-sukuma-wiki-greens",
            "fo7-kroppkakor-potato-dumpling",
            "fr7-kepel-two-seeds", "fr7-uvaia-golden-fruit", "fr7-salal-calyx-stars", "fr7-araza-seed-cluster",
            "fr7-dried-monk-fruit-fibers", "fr7-atemoya-lobed-skin", "fr7-tamarillo-long-cut", "fr7-pequi-open-shell",
            "fr7-white-sapote-seed", "fr7-cocona-orange-seed-chambers",
            "gt7-espalier-between-two-wires", "gt7-t-handle-soil-auger", "gt7-drip-irrigation-caps-end-plug",
            "gt7-rectangular-leaf-net-loops", "gt7-biodegradable-seedling-root-pouch", "gt7-cold-frame-three-hinges",
            "gt7-sloped-seed-trays-tags", "gt7-water-dividing-garden-stone", "gt7-greenhouse-auto-vent-arm",
            "gt7-green-roof-layer-wedge",
            "ge7-kite-perpendicular-diagonals", "ge7-four-notched-star-polygon", "ge7-heptagon-equal-sectors",
            "ge7-bridge-arch-tangent", "ge7-parallelograms-quarter-turn", "ge7-cone-oblique-ellipse",
            "ge7-reuleaux-five-arcs", "ge7-truncated-cube-four-corners", "ge7-triangular-prism-two-shadows",
            "ge7-ellipses-one-tangent-point",
            "gi7-wax-paper-soap-and-leaf", "gi7-confetti-envelope-paper-fan", "gi7-three-flat-cords-square-seal",
            "gi7-flip-box-three-front-compartments", "gi7-kraft-bag-oval-window", "gi7-map-cut-gift-tag",
            "gi7-patchwork-donation-bag", "gi7-pull-drawer-gift-sleeve", "gi7-three-corner-wrap-dried-flower",
            "gi7-sock-pair-notched-band",
            "ha7-goblin-wall-mask", "ha7-candle-tray-skeleton-hand", "ha7-puppet-rods-long-finger-shadow",
            "ha7-incense-key-ring", "ha7-bat-cape-red-lining", "ha7-spider-letter-slot-knocker",
            "ha7-chalk-footprints-into-pumpkin-paint", "ha7-patched-ghost-trick-or-treat-bag",
            "ha7-candy-token-door-bell", "ha7-witch-hat-three-wind-bands",
            "hp7-nurses-desk-room-plan", "hp7-pneumatic-sample-capsule", "hp7-audiometry-booth-door-seal",
            "hp7-rehab-pedal-straps-and-spring", "hp7-visitor-sleeper-chair-open",
            "hp7-pharmacy-label-rail-open-bins", "hp7-emergency-three-queue-numbers",
            "hp7-hospital-recycling-two-textures", "hp7-specimen-window-metal-ledge",
            "hp7-face-shield-and-exam-form-hook",
            "ht7-hotel-sheer-blackout-curtains", "ht7-wooden-hotel-key-tray", "ht7-hotel-window-clip-map-and-card",
            "ht7-courtyard-carafe-and-drip-tray", "ht7-room-panel-single-lit-button",
            "ht7-breakfast-hours-flip-panels", "ht7-hotel-semicircle-shared-desk",
            "ht7-accessible-lower-reception-desk", "ht7-pool-towel-hamper-divider",
            "ht7-elevator-floor-three-directions",
            "in7-ciaramella-flared-bell", "in7-bass-clarinet-crooked-neck", "in7-shankobyz-oval-frame",
            "in7-cabasa-chain-rings", "in7-drum-brush-wire-fan", "in7-bordonua-five-string-pairs",
            "in7-wood-block-slit-mallet", "in7-haegeum-two-strings-bow", "in7-pipa-pear-body-and-pegs",
            "in7-tambourine-brass-jingle-cross-section",
            "kt7-butter-six-groove-mold", "kt7-folding-probe-thermometer", "kt7-coconut-cradle-wooden-mallet",
            "kt7-springform-latch-and-wall", "kt7-pizza-peel-and-stone", "kt7-hand-mill-knurled-ring",
            "kt7-tart-pan-baking-weights", "kt7-u-frame-peeler-blades", "kt7-tea-drain-tray-four-slats",
            "kt7-folding-dish-rack-interlock",
            "lv7-electric-trike-basket", "lv7-pallet-jack-front-rollers", "lv7-split-roof-mine-wagon",
            "lv7-rail-inspection-measurement-arm", "lv7-path-sweeper-brush-fender", "lv7-snow-survey-tracked-carrier",
            "lv7-glass-delivery-truck-a-frame", "lv7-bike-trailer-twin-joint", "lv7-camp-shuttle-folding-steps",
            "lv7-curb-maintenance-fork-carrier",
            "lb7-braille-shelf-end-label", "lb7-childrens-forward-facing-books", "lb7-return-slot-two-books",
            "lb7-bookbinding-repair-cradle-knots", "lb7-embossed-pages-drawer-cabinet",
            "lb7-cross-stand-for-two-volumes", "lb7-quiet-reading-lamp-short-neck", "lb7-rare-book-two-piece-cradle",
            "lb7-library-membership-cards-turnstile", "lb7-library-cart-pocket-and-bookend",
            "ma7-eratosthenes-first-filters", "ma7-square-number-gnomon", "ma7-calkin-wilf-first-three",
            "ma7-weighted-average-balance", "ma7-half-ratio-four-bars", "ma7-maximum-of-two-lines",
            "ma7-inverse-functions-reflected-steps", "ma7-pigeonhole-four-three", "ma7-nested-table-row-column-sums",
            "ma7-cyclic-shift-five-counters",
            "mu7-tactile-relief-map-open-hand", "mu7-painted-pot-padded-spacers",
            "mu7-display-case-tilted-light-baffle", "mu7-exhibit-four-light-angles",
            "mu7-fossil-padded-tray-stitching", "mu7-gallery-movable-object-sled", "mu7-storage-cabinet-thermograph",
            "mu7-three-step-find-label-strip", "mu7-gallery-plan-offset-walls", "mu7-educator-replica-stamp-and-clay",
            "my7-nykur-reversed-hooves", "my7-pukis-ash-wing-rooftop", "my7-imugi-coiled-cave",
            "my7-nakki-water-ring", "my7-nurikabe-stone-wall-figure", "my7-bul-gae-two-sky-lights",
            "my7-amphisbaena-two-heads", "my7-colapesce-underwater-pillar", "my7-zlatorog-golden-horns",
            "my7-clurichaun-barrel-rim",
            "na7-alluvial-fan-three-branches", "na7-sharp-arete-two-valleys", "na7-limestone-runoff-grooves",
            "na7-sunlit-penitentes", "na7-paired-barchan-dunes", "na7-salt-pressure-ridge", "na7-pingo-split-crest",
            "na7-lake-parallel-wave-ridges", "na7-flood-imbricated-pebbles", "na7-submerged-forest-stumps",
            "ny7-new-year-paper-wish-boat", "ny7-winter-bird-feeder-rings", "ny7-sliding-new-year-digits",
            "ny7-bus-stop-mittens-and-star", "ny7-gold-stars-on-balcony-glass", "ny7-lunar-new-year-couplet-door",
            "ny7-midnight-three-paper-spirals", "ny7-neighbor-greeting-scroll-rings",
            "ny7-snow-track-window-greeting-card", "ny7-tinsel-and-empty-photo-clips",
            "or7-circumvallate-papilla-trench", "or7-ear-helix-and-lobule", "or7-tear-sac-nasolacrimal-duct",
            "or7-splenic-pulp-islands", "or7-nasal-conchae-air-channels", "or7-intestinal-villi-lymphoid-patch",
            "or7-patella-tapered-ligament", "or7-liver-lobes-gallbladder", "or7-elbow-joint-capsule",
            "or7-nail-root-and-lunula",
            "pl7-mercury-cunningham-rays", "pl7-gale-aeolis-mons", "pl7-medusae-fossae-ridges",
            "pl7-venus-aramaiti-corona", "pl7-jupiter-equator-cloud-burst", "pl7-tethys-odysseus-basin",
            "pl7-proteus-pharos-rim", "pl7-uranus-two-inner-moons", "pl7-haulani-ceres-rays",
            "pl7-kepler-10b-lava-side",
            "pt7-bulbophyllum-linked-pseudobulbs", "pt7-selaginella-tiny-leaf-fans", "pt7-fern-underside-sori-rows",
            "pt7-reed-rhizome-air-channels", "pt7-wax-myrtle-berries", "pt7-trimmed-boxwood-twig",
            "pt7-succulent-dry-leaf-skirt", "pt7-filamentous-alga-cell-row", "pt7-cattail-dense-cylindrical-head",
            "pt7-ivy-clinging-aerial-roots",
            "pr7-porcelain-restorer-guide-strips", "pr7-optician-lens-edge-jig", "pr7-stage-door-flat-cutout",
            "pr7-hydrographer-map-and-clamp", "pr7-city-archivist-paper-weight", "pr7-customs-three-compartment-tray",
            "pr7-kiln-pyrometric-cones", "pr7-costume-pattern-stack", "pr7-cartographer-leveling-points",
            "pr7-tram-inspector-route-ring",
            "pu7-nurimisaki-capes-and-lengths", "pu7-dominosa-six-pairs", "pu7-uso-one-one-false-per-room",
            "pu7-lohkous-two-blocks-run-lengths", "pu7-voxas-size-orientation-dots",
            "pu7-heteromino-straight-elbow-pieces", "pu7-kakurasu-weighted-value-strips",
            "pu7-doppelblock-two-blocks-sum", "pu7-scrin-diagonal-rectangle-loop", "pu7-aqre-region-counts-and-breaks",
            "re7-magnetic-tape-splice-block", "re7-typewriter-eraser-brush", "re7-negative-holding-frame-clips",
            "re7-hand-crank-copy-machine", "re7-slide-projector-hood", "re7-hand-stitch-counter-paper-rolls",
            "re7-retro-wind-up-kitchen-timer", "re7-mechanical-nameplate-five-keys",
            "re7-vending-window-two-button-rows", "re7-portable-chess-clock-plungers",
            "rb7-delta-package-sorting-arm", "rb7-three-finger-soft-gripper", "rb7-field-weeder-two-cameras",
            "rb7-gutter-inspection-brush-robot", "rb7-step-climbing-delivery-bot", "rb7-seagrass-camera-crawler",
            "rb7-square-dock-two-contacts", "rb7-polygon-track-maintenance-bot", "rb7-magnetic-wall-paint-inspector",
            "rb7-project-robot-tilted-display",
            "sh7-composition-book-handwriting-lines", "sh7-attendance-board-three-magnets",
            "sh7-outdoor-lesson-five-seats", "sh7-science-desk-oval-tray", "sh7-locker-pe-three-shoes",
            "sh7-classroom-slide-attendance-strip", "sh7-fraction-pockets-three-fourths",
            "sh7-school-weather-display-folding-wings", "sh7-sensory-supplies-low-drawer",
            "sh7-project-display-twine-three-clips",
            "sl7-christmas-tree-worm-pair", "sl7-hatchetfish-photophores", "sl7-porpita-blue-button-colony",
            "sl7-clingfish-ventral-suction-disc", "sl7-sea-violet-two-siphons", "sl7-heart-urchin-five-petals",
            "sl7-rasping-sea-slug-frilled-gills", "sl7-brittle-star-arm-segments", "sl7-laysan-albatross-wave-flight",
            "sl7-sea-cucumber-feeding-fans",
            "sk7-morning-pillar-two-bands", "sk7-red-sun-under-low-cloud", "sk7-sunset-detached-mirage",
            "sk7-summer-triangle-milky-way", "sk7-mars-and-aldebaran", "sk7-eclipse-pink-prominence",
            "sk7-paired-satellite-trails", "sk7-cloud-dome-star-window", "sk7-circumpolar-long-exposure",
            "sk7-anticrepuscular-rays",
            "sp7-vela-pulsar-arcs-jet", "sp7-v838-light-echo", "sp7-bok-globule-silhouette",
            "sp7-einstein-cross-four-images", "sp7-sn1006-opposing-shells", "sp7-cats-eye-outer-rings",
            "sp7-sagittarius-a-asymmetric-ring", "sp7-kemble-cascade-cluster", "sp7-m82-red-outflows",
            "sp7-brown-dwarf-cloud-band",
            "sc7-lunar-retroreflector-three-cells", "sc7-folded-sunshield-edge-blocks", "sc7-rtg-three-radiator-fins",
            "sc7-lander-dark-laser-face", "sc7-magnetometer-boom", "sc7-capsule-two-flotation-bags",
            "sc7-microprobe-slot-and-panels", "sc7-open-thermal-blanket-flap", "sc7-ion-drive-glowing-ring",
            "sc7-lander-ladder-v-brace",
            "st7-curling-delivery-slide", "st7-rowing-overhead-opposed-oars", "st7-sailing-slalom-wake",
            "st7-track-cycling-banked-line", "st7-football-corner-pass", "st7-sepak-takraw-rattan-and-net",
            "st7-wooden-skittles-heavy-ball", "st7-disc-golf-basket-yellow-disc", "st7-figure-skating-blade-guards",
            "st7-badminton-racket-and-shuttle",
            "ty7-marble-drum-color-window", "ty7-cloth-cube-button-sleeves", "ty7-toy-bead-piston-bench",
            "ty7-rubber-band-paddle-toy", "ty7-toy-wagon-sliding-doors", "ty7-bent-wire-balance-ring",
            "ty7-laced-matching-pawns", "ty7-cardboard-flashlight-shadow-disks", "ty7-foam-stair-tower-door",
            "ty7-pull-string-wooden-snake",
            "ts7-bent-priority-junction", "ts7-no-horn", "ts7-time-limited-parking", "ts7-soft-shoulder-tilt",
            "ts7-minimum-following-distance", "ts7-overhead-clearance-bar", "ts7-wet-weather-speed-panel",
            "ts7-end-of-built-up-area", "ts7-u-turn-island-panel", "ts7-mud-spray-warning",
            "uv7-study-room-reservation-display", "uv7-studio-six-contour-model-layers",
            "uv7-corridor-glass-two-posters", "uv7-electronics-lab-bench-probe-hanger",
            "uv7-dorm-key-desk-three-drawers", "uv7-botanical-herbarium-press", "uv7-reversible-whiteboard-stand",
            "uv7-campus-wayfinding-three-routes", "uv7-student-club-equipment-cage",
            "uv7-lecture-hall-folding-writing-tables",
            "vg7-jerusalem-artichoke-long-section", "vg7-celtuce-stem-and-section", "vg7-red-chicory-two-leaves",
            "vg7-red-komatsuna-vein-fan", "vg7-peruvian-olluco-purple-speckles", "vg7-leaf-beet-cotyledons",
            "vg7-burgundy-chard-broad-midrib", "vg7-scottish-kale-narrow-curled-leaves",
            "vg7-white-eggplant-green-calyx", "vg7-root-parsley-taper",
            "we7-hail-shaft-clear-gap", "we7-ice-pellet-road-edge", "we7-shelf-cloud-leading-edge",
            "we7-sunlit-rain-curtain", "we7-rime-on-windward-wire", "we7-mountain-cap-cloud",
            "we7-minimum-maximum-markers", "we7-snow-front-opening", "we7-mountain-wind-shadow",
            "we7-wind-scoured-snow-islands",
            "zo7-staff-double-gate-passage", "zo7-otter-glass-tunnel-dive", "zo7-nocturnal-house-nest-boxes",
            "zo7-deer-feed-passage", "zo7-large-animal-shower-bay", "zo7-penguin-ramp-windbreak",
            "zo7-animal-dental-care-table", "zo7-arboretum-and-animal-loop-sign", "zo7-rescue-pond-hanging-baskets",
            "zo7-visitor-ramp-burrow"
        };

        /// <summary>The Sports theme's eight scenes (the sports in their places), added after its twelve pieces of equipment.</summary>
        public static readonly string[] SportSceneIds =
            new[] { "table-tennis", "tennis-court", "soccer-goal", "basketball-hoop", "soccer-field", "beach-volleyball", "swimming-pool", "ski-slope",
                "surfboard" }
                .Select(s => "sport-" + s).ToArray();

        /// <summary>Every pack level, in the game or on the shelf: the starter pack's, the numbers, the letters, the math signs, the shapes, the elements, the planets, the road signs, the machines, the sea creatures, the space things, the fruits, the vegetables, the fairground, the dishes, the boats, the aircraft, the land vehicles, the instruments, the sports, the New Year and Halloween sights, the zoo animals, the sky, the robots, the dinosaurs, the weather, the continents, the clocks, the professions, the kinds of energy, the buildings, the retro things, the spacecraft, the emojis, the structures of architecture, the toys, the ways of sending a message, the computers, the kitchenware, the garden tools, the flowers, the plants, the gifts, the cells, the organs, the hospital things, the school things, the university things, the factory things, the airport things, the library things, the museum things, the hotel things, the puzzles, the mythical creatures, the element monsters, the cute monsters, the added animals, sights of nature and vehicles.</summary>
        public static IEnumerable<string> PackIds => Ids.Concat(NumberIds).Concat(RomanIds).Concat(LetterIds).Concat(SmallLetterIds).Concat(MathIds).Concat(GeometryIds).Concat(ElementIds).Concat(PlanetIds).Concat(SignIds).Concat(ConstructionIds).Concat(SeaIds).Concat(SpaceIds).Concat(FruitIds).Concat(VegetableIds).Concat(ParkIds).Concat(FoodIds).Concat(BoatIds).Concat(AircraftIds).Concat(LandIds).Concat(InstrumentIds).Concat(SportIds).Concat(NewYearIds).Concat(HalloweenIds).Concat(ZooIds).Concat(SkyIds).Concat(RobotIds).Concat(DinosaurIds).Concat(WeatherIds).Concat(ContinentIds).Concat(ClockIds).Concat(ProfessionIds).Concat(EnergyIds).Concat(BuildingIds).Concat(RetroIds).Concat(SpacecraftIds).Concat(EmojiIds).Concat(EmojiToneIds).Concat(ArchitectureIds).Concat(ToyIds).Concat(CommunicationIds).Concat(ComputerIds).Concat(KitchenIds).Concat(GardenIds).Concat(FlowerIds).Concat(PlantIds).Concat(GiftIds).Concat(CellIds).Concat(OrganIds).Concat(HospitalIds).Concat(SchoolIds).Concat(UniversityIds).Concat(FactoryIds).Concat(AirportIds).Concat(LibraryIds).Concat(MuseumIds).Concat(HotelIds).Concat(PuzzleIds).Concat(MythIds).Concat(ElementMonsterIds).Concat(CuteMonsterIds).Concat(ValentineIds).Concat(BirthdayIds).Concat(MothersDayIds).Concat(FathersDayIds).Concat(StreetIds).Concat(NeighborhoodIds).Concat(BazaarIds).Concat(SocialIds).Concat(IndoorSignIds).Concat(LaundrySymbolIds).Concat(ChoreIds).Concat(WeekendIds).Concat(SeasonalChoreIds).Concat(CafeIds).Concat(DeliveryIds).Concat(AnimalIds).Concat(NatureIds).Concat(VehicleIds).Concat(CommuteIds).Concat(UiIconIds).Concat(LabelIds).Concat(MorningIds).Concat(LittleTroubleIds).Concat(CelebrationIds).Concat(BarbershopIds).Concat(GroceryIds).Concat(HobbyIds).Concat(GymIds).Concat(SymbolIds);

        /// <summary>The pack levels in the game (the shelved themes' are left out: docs/LEVEL_PACK.md §6).</summary>
        public static IEnumerable<string> AllIds => PackIds.Where(TestLevels.InGame);

        public static string Folder => ProjectPaths.Of("LevelSources/starter-pack");
        public static string NumbersFolder => ProjectPaths.Of("LevelSources/numbers");
        public static string LettersFolder => ProjectPaths.Of("LevelSources/letters");
        public static string MathFolder => ProjectPaths.Of("LevelSources/math");
        public static LevelPack ReadMath() => LevelPack.Read(File.ReadAllText(Path.Combine(MathFolder, "pack.json")));
        public static string GeometryFolder => ProjectPaths.Of("LevelSources/geometry");
        public static LevelPack ReadGeometry() => LevelPack.Read(File.ReadAllText(Path.Combine(GeometryFolder, "pack.json")));
        public static string ElementsFolder => ProjectPaths.Of("LevelSources/elements");
        public static LevelPack ReadElements() => LevelPack.Read(File.ReadAllText(Path.Combine(ElementsFolder, "pack.json")));
        public static string PlanetsFolder => ProjectPaths.Of("LevelSources/planets");
        public static LevelPack ReadPlanets() => LevelPack.Read(File.ReadAllText(Path.Combine(PlanetsFolder, "pack.json")));
        public static string SignsFolder => ProjectPaths.Of("LevelSources/traffic-signs");
        public static LevelPack ReadSigns() => LevelPack.Read(File.ReadAllText(Path.Combine(SignsFolder, "pack.json")));
        public static string ConstructionFolder => ProjectPaths.Of("LevelSources/construction");
        public static LevelPack ReadConstruction() => LevelPack.Read(File.ReadAllText(Path.Combine(ConstructionFolder, "pack.json")));
        public static string SeaFolder => ProjectPaths.Of("LevelSources/sea-life");
        public static LevelPack ReadSea() => LevelPack.Read(File.ReadAllText(Path.Combine(SeaFolder, "pack.json")));
        public static string SpaceFolder => ProjectPaths.Of("LevelSources/space");
        public static LevelPack ReadSpace() => LevelPack.Read(File.ReadAllText(Path.Combine(SpaceFolder, "pack.json")));
        public static string FruitsFolder => ProjectPaths.Of("LevelSources/fruits");
        public static LevelPack ReadFruits() => LevelPack.Read(File.ReadAllText(Path.Combine(FruitsFolder, "pack.json")));
        public static string VegetablesFolder => ProjectPaths.Of("LevelSources/vegetables");
        public static LevelPack ReadVegetables() => LevelPack.Read(File.ReadAllText(Path.Combine(VegetablesFolder, "pack.json")));
        public static string ParkFolder => ProjectPaths.Of("LevelSources/amusement-park");
        public static LevelPack ReadPark() => LevelPack.Read(File.ReadAllText(Path.Combine(ParkFolder, "pack.json")));
        public static string AnimalsFolder => ProjectPaths.Of("LevelSources/animals");
        public static LevelPack ReadAnimals() => LevelPack.Read(File.ReadAllText(Path.Combine(AnimalsFolder, "pack.json")));
        public static string NatureFolder => ProjectPaths.Of("LevelSources/nature");
        public static LevelPack ReadNature() => LevelPack.Read(File.ReadAllText(Path.Combine(NatureFolder, "pack.json")));
        public static string CarsFolder => ProjectPaths.Of("LevelSources/cars");
        public static LevelPack ReadCars() => LevelPack.Read(File.ReadAllText(Path.Combine(CarsFolder, "pack.json")));
        public static string FoodFolder => ProjectPaths.Of("LevelSources/food");
        public static LevelPack ReadFood() => LevelPack.Read(File.ReadAllText(Path.Combine(FoodFolder, "pack.json")));
        public static string BoatsFolder => ProjectPaths.Of("LevelSources/boats");
        public static LevelPack ReadBoats() => LevelPack.Read(File.ReadAllText(Path.Combine(BoatsFolder, "pack.json")));
        public static string AircraftFolder => ProjectPaths.Of("LevelSources/aircraft");
        public static LevelPack ReadAircraft() => LevelPack.Read(File.ReadAllText(Path.Combine(AircraftFolder, "pack.json")));
        public static string LandFolder => ProjectPaths.Of("LevelSources/land-vehicles");
        public static LevelPack ReadLand() => LevelPack.Read(File.ReadAllText(Path.Combine(LandFolder, "pack.json")));
        public static string InstrumentsFolder => ProjectPaths.Of("LevelSources/instruments");
        public static LevelPack ReadInstruments() => LevelPack.Read(File.ReadAllText(Path.Combine(InstrumentsFolder, "pack.json")));
        public static string SportsFolder => ProjectPaths.Of("LevelSources/sports");
        public static LevelPack ReadSports() => LevelPack.Read(File.ReadAllText(Path.Combine(SportsFolder, "pack.json")));
        public static string NewYearFolder => ProjectPaths.Of("LevelSources/new-year");
        public static LevelPack ReadNewYear() => LevelPack.Read(File.ReadAllText(Path.Combine(NewYearFolder, "pack.json")));
        public static string HalloweenFolder => ProjectPaths.Of("LevelSources/halloween");
        public static LevelPack ReadHalloween() => LevelPack.Read(File.ReadAllText(Path.Combine(HalloweenFolder, "pack.json")));
        public static string ZooFolder => ProjectPaths.Of("LevelSources/zoo");
        public static LevelPack ReadZoo() => LevelPack.Read(File.ReadAllText(Path.Combine(ZooFolder, "pack.json")));
        public static string SkyFolder => ProjectPaths.Of("LevelSources/sky");
        public static LevelPack ReadSky() => LevelPack.Read(File.ReadAllText(Path.Combine(SkyFolder, "pack.json")));
        public static string RobotsFolder => ProjectPaths.Of("LevelSources/robots");
        public static LevelPack ReadRobots() => LevelPack.Read(File.ReadAllText(Path.Combine(RobotsFolder, "pack.json")));
        public static string DinosaursFolder => ProjectPaths.Of("LevelSources/dinosaurs");
        public static LevelPack ReadDinosaurs() => LevelPack.Read(File.ReadAllText(Path.Combine(DinosaursFolder, "pack.json")));
        public static string WeatherFolder => ProjectPaths.Of("LevelSources/weather");
        public static LevelPack ReadWeather() => LevelPack.Read(File.ReadAllText(Path.Combine(WeatherFolder, "pack.json")));
        public static string ContinentsFolder => ProjectPaths.Of("LevelSources/continents");
        public static LevelPack ReadContinents() => LevelPack.Read(File.ReadAllText(Path.Combine(ContinentsFolder, "pack.json")));
        public static string ClocksFolder => ProjectPaths.Of("LevelSources/clocks");
        public static LevelPack ReadClocks() => LevelPack.Read(File.ReadAllText(Path.Combine(ClocksFolder, "pack.json")));
        public static string ProfessionsFolder => ProjectPaths.Of("LevelSources/professions");
        public static LevelPack ReadProfessions() => LevelPack.Read(File.ReadAllText(Path.Combine(ProfessionsFolder, "pack.json")));
        public static string EnergyFolder => ProjectPaths.Of("LevelSources/energy");
        public static LevelPack ReadEnergy() => LevelPack.Read(File.ReadAllText(Path.Combine(EnergyFolder, "pack.json")));
        public static string BuildingsFolder => ProjectPaths.Of("LevelSources/buildings");
        public static LevelPack ReadBuildings() => LevelPack.Read(File.ReadAllText(Path.Combine(BuildingsFolder, "pack.json")));
        public static string RetroFolder => ProjectPaths.Of("LevelSources/retro");
        public static LevelPack ReadRetro() => LevelPack.Read(File.ReadAllText(Path.Combine(RetroFolder, "pack.json")));
        public static string SpacecraftFolder => ProjectPaths.Of("LevelSources/spacecraft");
        public static LevelPack ReadSpacecraft() => LevelPack.Read(File.ReadAllText(Path.Combine(SpacecraftFolder, "pack.json")));
        public static string EmojisFolder => ProjectPaths.Of("LevelSources/emojis");
        public static LevelPack ReadEmojis() => LevelPack.Read(File.ReadAllText(Path.Combine(EmojisFolder, "pack.json")));
        public static string ArchitectureFolder => ProjectPaths.Of("LevelSources/architecture");
        public static LevelPack ReadArchitecture() => LevelPack.Read(File.ReadAllText(Path.Combine(ArchitectureFolder, "pack.json")));
        public static string ToysFolder => ProjectPaths.Of("LevelSources/toys");
        public static LevelPack ReadToys() => LevelPack.Read(File.ReadAllText(Path.Combine(ToysFolder, "pack.json")));
        public static string CommunicationFolder => ProjectPaths.Of("LevelSources/communication");
        public static LevelPack ReadCommunication() => LevelPack.Read(File.ReadAllText(Path.Combine(CommunicationFolder, "pack.json")));
        public static string ComputersFolder => ProjectPaths.Of("LevelSources/computers");
        public static LevelPack ReadComputers() => LevelPack.Read(File.ReadAllText(Path.Combine(ComputersFolder, "pack.json")));
        public static string KitchenFolder => ProjectPaths.Of("LevelSources/kitchen");
        public static LevelPack ReadKitchen() => LevelPack.Read(File.ReadAllText(Path.Combine(KitchenFolder, "pack.json")));
        public static string GardenFolder => ProjectPaths.Of("LevelSources/garden");
        public static LevelPack ReadGarden() => LevelPack.Read(File.ReadAllText(Path.Combine(GardenFolder, "pack.json")));
        public static string FlowersFolder => ProjectPaths.Of("LevelSources/flowers");
        public static LevelPack ReadFlowers() => LevelPack.Read(File.ReadAllText(Path.Combine(FlowersFolder, "pack.json")));
        public static string PlantsFolder => ProjectPaths.Of("LevelSources/plants");
        public static LevelPack ReadPlants() => LevelPack.Read(File.ReadAllText(Path.Combine(PlantsFolder, "pack.json")));
        public static string GiftsFolder => ProjectPaths.Of("LevelSources/gifts");
        public static LevelPack ReadGifts() => LevelPack.Read(File.ReadAllText(Path.Combine(GiftsFolder, "pack.json")));
        public static string CellsFolder => ProjectPaths.Of("LevelSources/cells");
        public static LevelPack ReadCells() => LevelPack.Read(File.ReadAllText(Path.Combine(CellsFolder, "pack.json")));
        public static string OrgansFolder => ProjectPaths.Of("LevelSources/organs");
        public static LevelPack ReadOrgans() => LevelPack.Read(File.ReadAllText(Path.Combine(OrgansFolder, "pack.json")));
        public static string HospitalFolder => ProjectPaths.Of("LevelSources/hospital");
        public static LevelPack ReadHospital() => LevelPack.Read(File.ReadAllText(Path.Combine(HospitalFolder, "pack.json")));
        public static string SchoolFolder => ProjectPaths.Of("LevelSources/school");
        public static LevelPack ReadSchool() => LevelPack.Read(File.ReadAllText(Path.Combine(SchoolFolder, "pack.json")));
        public static string UniversityFolder => ProjectPaths.Of("LevelSources/university");
        public static LevelPack ReadUniversity() => LevelPack.Read(File.ReadAllText(Path.Combine(UniversityFolder, "pack.json")));
        public static string FactoryFolder => ProjectPaths.Of("LevelSources/factory");
        public static LevelPack ReadFactory() => LevelPack.Read(File.ReadAllText(Path.Combine(FactoryFolder, "pack.json")));
        public static string AirportFolder => ProjectPaths.Of("LevelSources/airport");
        public static LevelPack ReadAirport() => LevelPack.Read(File.ReadAllText(Path.Combine(AirportFolder, "pack.json")));
        public static string LibraryFolder => ProjectPaths.Of("LevelSources/library");
        public static LevelPack ReadLibrary() => LevelPack.Read(File.ReadAllText(Path.Combine(LibraryFolder, "pack.json")));
        public static string MuseumFolder => ProjectPaths.Of("LevelSources/museum");
        public static LevelPack ReadMuseum() => LevelPack.Read(File.ReadAllText(Path.Combine(MuseumFolder, "pack.json")));
        public static string HotelFolder => ProjectPaths.Of("LevelSources/hotel");
        public static LevelPack ReadHotel() => LevelPack.Read(File.ReadAllText(Path.Combine(HotelFolder, "pack.json")));
        public static string PuzzlesFolder => ProjectPaths.Of("LevelSources/puzzles");
        public static LevelPack ReadPuzzles() => LevelPack.Read(File.ReadAllText(Path.Combine(PuzzlesFolder, "pack.json")));
        public static string MythFolder => ProjectPaths.Of("LevelSources/mythical-creatures");
        public static LevelPack ReadMyths() => LevelPack.Read(File.ReadAllText(Path.Combine(MythFolder, "pack.json")));
        public static string ElementMonstersFolder => ProjectPaths.Of("LevelSources/element-monsters");
        public static LevelPack ReadElementMonsters() => LevelPack.Read(File.ReadAllText(Path.Combine(ElementMonstersFolder, "pack.json")));
        public static string CuteMonstersFolder => ProjectPaths.Of("LevelSources/cute-monsters");
        public static LevelPack ReadCuteMonsters() => LevelPack.Read(File.ReadAllText(Path.Combine(CuteMonstersFolder, "pack.json")));
        public static string ValentinesFolder => ProjectPaths.Of("LevelSources/valentines");
        public static LevelPack ReadValentines() => LevelPack.Read(File.ReadAllText(Path.Combine(ValentinesFolder, "pack.json")));
        public static string BirthdayFolder => ProjectPaths.Of("LevelSources/birthday");
        public static LevelPack ReadBirthday() => LevelPack.Read(File.ReadAllText(Path.Combine(BirthdayFolder, "pack.json")));

        public static string MothersDayFolder => ProjectPaths.Of("LevelSources/mothers-day");
        public static LevelPack ReadMothersDay() => LevelPack.Read(File.ReadAllText(Path.Combine(MothersDayFolder, "pack.json")));

        public static string FathersDayFolder => ProjectPaths.Of("LevelSources/fathers-day");
        public static LevelPack ReadFathersDay() => LevelPack.Read(File.ReadAllText(Path.Combine(FathersDayFolder, "pack.json")));

        public static string StreetFolder => ProjectPaths.Of("LevelSources/street");
        public static LevelPack ReadStreet() => LevelPack.Read(File.ReadAllText(Path.Combine(StreetFolder, "pack.json")));
        public static string NeighborhoodFolder => ProjectPaths.Of("LevelSources/neighborhood");
        public static LevelPack ReadNeighborhood() => LevelPack.Read(File.ReadAllText(Path.Combine(NeighborhoodFolder, "pack.json")));
        public static string BazaarFolder => ProjectPaths.Of("LevelSources/bazaar");
        public static LevelPack ReadBazaar() => LevelPack.Read(File.ReadAllText(Path.Combine(BazaarFolder, "pack.json")));
        public static string SocialFolder => ProjectPaths.Of("LevelSources/social");
        public static LevelPack ReadSocial() => LevelPack.Read(File.ReadAllText(Path.Combine(SocialFolder, "pack.json")));
        public static string IndoorSignFolder => ProjectPaths.Of("LevelSources/indoor-signs");
        public static LevelPack ReadIndoorSigns() => LevelPack.Read(File.ReadAllText(Path.Combine(IndoorSignFolder, "pack.json")));
        public static string LaundrySymbolFolder => ProjectPaths.Of("LevelSources/laundry-symbols");
        public static LevelPack ReadLaundrySymbols() => LevelPack.Read(File.ReadAllText(Path.Combine(LaundrySymbolFolder, "pack.json")));
        public static string ChoreFolder => ProjectPaths.Of("LevelSources/chores");
        public static LevelPack ReadChores() => LevelPack.Read(File.ReadAllText(Path.Combine(ChoreFolder, "pack.json")));
        public static string WeekendFolder => ProjectPaths.Of("LevelSources/weekend");
        public static LevelPack ReadWeekend() => LevelPack.Read(File.ReadAllText(Path.Combine(WeekendFolder, "pack.json")));
        public static string SeasonalChoreFolder => ProjectPaths.Of("LevelSources/seasonal-chores");
        public static LevelPack ReadSeasonalChores() => LevelPack.Read(File.ReadAllText(Path.Combine(SeasonalChoreFolder, "pack.json")));
        public static string CafeFolder => ProjectPaths.Of("LevelSources/cafe");
        public static LevelPack ReadCafe() => LevelPack.Read(File.ReadAllText(Path.Combine(CafeFolder, "pack.json")));
        public static string DeliveryFolder => ProjectPaths.Of("LevelSources/delivery");
        public static LevelPack ReadDelivery() => LevelPack.Read(File.ReadAllText(Path.Combine(DeliveryFolder, "pack.json")));

        public static string CommuteFolder => ProjectPaths.Of("LevelSources/commute");
        public static LevelPack ReadCommute() => LevelPack.Read(File.ReadAllText(Path.Combine(CommuteFolder, "pack.json")));

        public static string UiIconsFolder => ProjectPaths.Of("LevelSources/ui-icons");
        public static LevelPack ReadUiIcons() => LevelPack.Read(File.ReadAllText(Path.Combine(UiIconsFolder, "pack.json")));

        public static string LabelsFolder => ProjectPaths.Of("LevelSources/labels");
        public static LevelPack ReadLabels() => LevelPack.Read(File.ReadAllText(Path.Combine(LabelsFolder, "pack.json")));

        public static string MorningFolder => ProjectPaths.Of("LevelSources/morning");
        public static LevelPack ReadMorning() => LevelPack.Read(File.ReadAllText(Path.Combine(MorningFolder, "pack.json")));

        public static string LittleTroublesFolder => ProjectPaths.Of("LevelSources/little-troubles");
        public static LevelPack ReadLittleTroubles() => LevelPack.Read(File.ReadAllText(Path.Combine(LittleTroublesFolder, "pack.json")));

        public static string CelebrationsFolder => ProjectPaths.Of("LevelSources/celebrations");
        public static LevelPack ReadCelebrations() => LevelPack.Read(File.ReadAllText(Path.Combine(CelebrationsFolder, "pack.json")));

        public static string BarbershopFolder => ProjectPaths.Of("LevelSources/barbershop");
        public static LevelPack ReadBarbershop() => LevelPack.Read(File.ReadAllText(Path.Combine(BarbershopFolder, "pack.json")));

        public static string GroceryFolder => ProjectPaths.Of("LevelSources/grocery");
        public static LevelPack ReadGrocery() => LevelPack.Read(File.ReadAllText(Path.Combine(GroceryFolder, "pack.json")));

        public static string HobbiesFolder => ProjectPaths.Of("LevelSources/hobbies");
        public static LevelPack ReadHobbies() => LevelPack.Read(File.ReadAllText(Path.Combine(HobbiesFolder, "pack.json")));

        public static string GymFolder => ProjectPaths.Of("LevelSources/gym");
        public static LevelPack ReadGym() => LevelPack.Read(File.ReadAllText(Path.Combine(GymFolder, "pack.json")));
        public static string SymbolFolder => ProjectPaths.Of("LevelSources/symbols");
        public static LevelPack ReadSymbols() => LevelPack.Read(File.ReadAllText(Path.Combine(SymbolFolder, "pack.json")));
        public static string LettersPackPath => Path.Combine(LettersFolder, "pack.json");
        public static LevelPack ReadLetters() => LevelPack.Read(File.ReadAllText(LettersPackPath));
        public static string PackPath => Path.Combine(Folder, "pack.json");
        public static string NumbersPackPath => Path.Combine(NumbersFolder, "pack.json");
        public static string PreviewPath(string levelId) => ProjectPaths.Of("docs/level-pack/" + levelId + ".png");

        public static LevelPack Read() => LevelPack.Read(File.ReadAllText(PackPath));
        public static LevelPack ReadNumbers() => LevelPack.Read(File.ReadAllText(NumbersPackPath));

        /// <summary>A pack level's entry and the folder its picture is in.</summary>
        public static (LevelPackEntry entry, string folder) Find(string levelId)
        {
            LevelPackEntry e = Read().Find(levelId);
            if (e != null) return (e, Folder);
            e = ReadNumbers().Find(levelId);
            if (e != null) return (e, NumbersFolder);
            e = ReadLetters().Find(levelId);
            if (e != null) return (e, LettersFolder);
            e = ReadMath().Find(levelId);
            if (e != null) return (e, MathFolder);
            e = ReadGeometry().Find(levelId);
            if (e != null) return (e, GeometryFolder);
            e = ReadElements().Find(levelId);
            if (e != null) return (e, ElementsFolder);
            e = ReadPlanets().Find(levelId);
            if (e != null) return (e, PlanetsFolder);
            e = ReadSigns().Find(levelId);
            if (e != null) return (e, SignsFolder);
            e = ReadConstruction().Find(levelId);
            if (e != null) return (e, ConstructionFolder);
            e = ReadSea().Find(levelId);
            if (e != null) return (e, SeaFolder);
            e = ReadSpace().Find(levelId);
            if (e != null) return (e, SpaceFolder);
            e = ReadFruits().Find(levelId);
            if (e != null) return (e, FruitsFolder);
            e = ReadVegetables().Find(levelId);
            if (e != null) return (e, VegetablesFolder);
            e = ReadPark().Find(levelId);
            if (e != null) return (e, ParkFolder);
            e = ReadFood().Find(levelId);
            if (e != null) return (e, FoodFolder);
            e = ReadBoats().Find(levelId);
            if (e != null) return (e, BoatsFolder);
            e = ReadAircraft().Find(levelId);
            if (e != null) return (e, AircraftFolder);
            e = ReadLand().Find(levelId);
            if (e != null) return (e, LandFolder);
            e = ReadInstruments().Find(levelId);
            if (e != null) return (e, InstrumentsFolder);
            e = ReadSports().Find(levelId);
            if (e != null) return (e, SportsFolder);
            e = ReadNewYear().Find(levelId);
            if (e != null) return (e, NewYearFolder);
            e = ReadHalloween().Find(levelId);
            if (e != null) return (e, HalloweenFolder);
            e = ReadZoo().Find(levelId);
            if (e != null) return (e, ZooFolder);
            e = ReadSky().Find(levelId);
            if (e != null) return (e, SkyFolder);
            e = ReadRobots().Find(levelId);
            if (e != null) return (e, RobotsFolder);
            e = ReadDinosaurs().Find(levelId);
            if (e != null) return (e, DinosaursFolder);
            e = ReadWeather().Find(levelId);
            if (e != null) return (e, WeatherFolder);
            e = ReadContinents().Find(levelId);
            if (e != null) return (e, ContinentsFolder);
            e = ReadClocks().Find(levelId);
            if (e != null) return (e, ClocksFolder);
            e = ReadProfessions().Find(levelId);
            if (e != null) return (e, ProfessionsFolder);
            e = ReadEnergy().Find(levelId);
            if (e != null) return (e, EnergyFolder);
            e = ReadBuildings().Find(levelId);
            if (e != null) return (e, BuildingsFolder);
            e = ReadRetro().Find(levelId);
            if (e != null) return (e, RetroFolder);
            e = ReadSpacecraft().Find(levelId);
            if (e != null) return (e, SpacecraftFolder);
            e = ReadEmojis().Find(levelId);
            if (e != null) return (e, EmojisFolder);
            e = ReadArchitecture().Find(levelId);
            if (e != null) return (e, ArchitectureFolder);
            e = ReadToys().Find(levelId);
            if (e != null) return (e, ToysFolder);
            e = ReadCommunication().Find(levelId);
            if (e != null) return (e, CommunicationFolder);
            e = ReadComputers().Find(levelId);
            if (e != null) return (e, ComputersFolder);
            e = ReadKitchen().Find(levelId);
            if (e != null) return (e, KitchenFolder);
            e = ReadGarden().Find(levelId);
            if (e != null) return (e, GardenFolder);
            e = ReadFlowers().Find(levelId);
            if (e != null) return (e, FlowersFolder);
            e = ReadPlants().Find(levelId);
            if (e != null) return (e, PlantsFolder);
            e = ReadGifts().Find(levelId);
            if (e != null) return (e, GiftsFolder);
            e = ReadCells().Find(levelId);
            if (e != null) return (e, CellsFolder);
            e = ReadOrgans().Find(levelId);
            if (e != null) return (e, OrgansFolder);
            e = ReadHospital().Find(levelId);
            if (e != null) return (e, HospitalFolder);
            e = ReadSchool().Find(levelId);
            if (e != null) return (e, SchoolFolder);
            e = ReadUniversity().Find(levelId);
            if (e != null) return (e, UniversityFolder);
            e = ReadFactory().Find(levelId);
            if (e != null) return (e, FactoryFolder);
            e = ReadAirport().Find(levelId);
            if (e != null) return (e, AirportFolder);
            e = ReadLibrary().Find(levelId);
            if (e != null) return (e, LibraryFolder);
            e = ReadMuseum().Find(levelId);
            if (e != null) return (e, MuseumFolder);
            e = ReadHotel().Find(levelId);
            if (e != null) return (e, HotelFolder);
            e = ReadPuzzles().Find(levelId);
            if (e != null) return (e, PuzzlesFolder);
            e = ReadMyths().Find(levelId);
            if (e != null) return (e, MythFolder);
            e = ReadElementMonsters().Find(levelId);
            if (e != null) return (e, ElementMonstersFolder);
            e = ReadCuteMonsters().Find(levelId);
            if (e != null) return (e, CuteMonstersFolder);
            e = ReadValentines().Find(levelId);
            if (e != null) return (e, ValentinesFolder);
            e = ReadBirthday().Find(levelId);
            if (e != null) return (e, BirthdayFolder);
            e = ReadMothersDay().Find(levelId);
            if (e != null) return (e, MothersDayFolder);
            e = ReadFathersDay().Find(levelId);
            if (e != null) return (e, FathersDayFolder);
            e = ReadStreet().Find(levelId);
            if (e != null) return (e, StreetFolder);
            e = ReadNeighborhood().Find(levelId);
            if (e != null) return (e, NeighborhoodFolder);
            e = ReadBazaar().Find(levelId);
            if (e != null) return (e, BazaarFolder);
            e = ReadSocial().Find(levelId);
            if (e != null) return (e, SocialFolder);
            e = ReadIndoorSigns().Find(levelId);
            if (e != null) return (e, IndoorSignFolder);
            e = ReadLaundrySymbols().Find(levelId);
            if (e != null) return (e, LaundrySymbolFolder);
            e = ReadChores().Find(levelId);
            if (e != null) return (e, ChoreFolder);
            e = ReadWeekend().Find(levelId);
            if (e != null) return (e, WeekendFolder);
            e = ReadSeasonalChores().Find(levelId);
            if (e != null) return (e, SeasonalChoreFolder);
            e = ReadCafe().Find(levelId);
            if (e != null) return (e, CafeFolder);
            e = ReadDelivery().Find(levelId);
            if (e != null) return (e, DeliveryFolder);
            e = ReadCommute().Find(levelId);
            if (e != null) return (e, CommuteFolder);
            e = ReadUiIcons().Find(levelId);
            if (e != null) return (e, UiIconsFolder);
            e = ReadLabels().Find(levelId);
            if (e != null) return (e, LabelsFolder);
            e = ReadMorning().Find(levelId);
            if (e != null) return (e, MorningFolder);
            e = ReadLittleTroubles().Find(levelId);
            if (e != null) return (e, LittleTroublesFolder);
            e = ReadCelebrations().Find(levelId);
            if (e != null) return (e, CelebrationsFolder);
            e = ReadBarbershop().Find(levelId);
            if (e != null) return (e, BarbershopFolder);
            e = ReadGrocery().Find(levelId);
            if (e != null) return (e, GroceryFolder);
            e = ReadHobbies().Find(levelId);
            if (e != null) return (e, HobbiesFolder);
            e = ReadGym().Find(levelId);
            if (e != null) return (e, GymFolder);
            e = ReadSymbols().Find(levelId);
            if (e != null) return (e, SymbolFolder);
            e = ReadAnimals().Find(levelId);
            if (e != null) return (e, AnimalsFolder);
            e = ReadNature().Find(levelId);
            return e != null ? (e, NatureFolder) : (ReadCars().Find(levelId), CarsFolder);
        }

        public static byte[] Picture(LevelPackEntry entry, string folder) => File.ReadAllBytes(Path.Combine(folder, entry.Image));
    }
}
