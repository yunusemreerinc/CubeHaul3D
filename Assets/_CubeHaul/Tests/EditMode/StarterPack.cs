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
    /// <item>The Food theme's twenty-three dishes, the cookie to the sushi and twelve more by difficulty (Tools/level-art/draw_food.py); the theme also plays cube-hunt's Ice Cream.</item>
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
    /// <item>The Emojis theme: all 171 Smileys &amp; Emotion emojis, all of People &amp; Body but the middle finger, all of Animals &amp; Nature, Food &amp; Drink, Travel &amp; Places, Activities and Objects, and all 224 Symbols, 1643 emojis in their order of difficulty (Tools/level-art/draw_emojis.py).</item>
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
    /// <item>The Animals theme's sixteen added animals, among its first eight by difficulty (Tools/level-art/draw_animals.py).</item>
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

        /// <summary>The letter levels, A to Z.</summary>
        public static readonly string[] LetterIds = "abcdefghijklmnopqrstuvwxyz".Select(c => "letter-" + c).ToArray();

        /// <summary>The Math theme's levels, plainest sign first.</summary>
        public static readonly string[] MathIds =
            new[] { "plus", "less-than-or-equal", "proportional-to", "union", "subset", "logical-not", "minus",
                    "therefore", "greater-than-or-equal", "cube-root", "product", "element-of", "intersection",
                    "times", "plus-minus", "divide", "not-equal", "equals", "less-than", "percent", "greater-than",
                    "square-root", "fraction", "parentheses", "approximately-equal", "pi", "exponent", "infinity",
                    "angle", "factorial", "sigma", "empty-set", "integral", "derivative" }
                .Select(s => "math-" + s).ToArray();

        /// <summary>The Geometry theme's levels, plainest shape first.</summary>
        public static readonly string[] GeometryIds =
            new[] { "circle", "square", "semicircle", "nonagon", "dodecagon", "annulus", "three-petal-rose",
                    "cube-net", "tetrahedron", "octahedron", "ellipse-foci", "hemisphere-section", "icosahedron",
                    "triangle", "trapezoid", "rectangle", "parallelogram", "diamond", "cross-shape", "oval",
                    "heptagon", "pentagon", "decagon", "heart-shape", "sphere", "hexagon", "cylinder", "cone",
                    "octagon", "triangular-prism", "star", "torus", "cube", "pyramid" }
                .Select(s => "geometry-" + s).ToArray();

        /// <summary>The 118 elements' symbols, in atomic order (1 H … 118 Og).</summary>
        public static readonly string[] ElementSymbols = "H He Li Be B C N O F Ne Na Mg Al Si P S Cl Ar K Ca Sc Ti V Cr Mn Fe Co Ni Cu Zn Ga Ge As Se Br Kr Rb Sr Y Zr Nb Mo Tc Ru Rh Pd Ag Cd In Sn Sb Te I Xe Cs Ba La Ce Pr Nd Pm Sm Eu Gd Tb Dy Ho Er Tm Yb Lu Hf Ta W Re Os Ir Pt Au Hg Tl Pb Bi Po At Rn Fr Ra Ac Th Pa U Np Pu Am Cm Bk Cf Es Fm Md No Lr Rf Db Sg Bh Hs Mt Ds Rg Cn Nh Fl Mc Lv Ts Og".Split(' ');

        /// <summary>The Elements theme's levels, hydrogen first.</summary>
        public static readonly string[] ElementIds = ElementSymbols.Select(s => "element-" + s.ToLowerInvariant()).ToArray();

        /// <summary>The Planets theme's levels, the Sun first.</summary>
        public static readonly string[] PlanetIds =
            new[] { "sun", "mercury", "eris", "deimos", "oberon", "titania", "ariel", "umbriel", "mimas",
                    "dione", "rhea", "tethys", "venus", "haumea", "iapetus", "earth", "makemake", "moon", "charon",
                    "callisto", "phobos", "mars", "europa", "ceres", "io", "jupiter", "titan", "triton", "saturn",
                    "ganymede", "enceladus", "uranus", "neptune", "pluto" }
                .Select(s => "planet-" + s).ToArray();

        /// <summary>The Traffic Signs theme's levels, the plainest sign first.</summary>
        public static readonly string[] SignIds =
            new[] { "stop", "no-vehicles", "priority-road", "general-danger", "crossroads", "yield", "one-way",
                    "hospital", "straight-ahead-only", "t-junction", "end-of-loose-gravel", "left-lane-ends",
                    "end-of-road-works", "escape-ramp", "avalanche-zone", "advance-cycle-box",
                    "motorway-diversion-board", "ev-charging-direction", "variable-speed-display", "no-entry",
                    "dead-end", "side-road", "no-stopping", "first-aid", "road-checkpoint-direction", "parking",
                    "no-parking", "information", "keep-right", "end-of-priority-road", "pedestrian-crossing",
                    "narrow-road", "minimum-speed", "speed-limit-30", "turn-right-only", "speed-limit-50",
                    "two-way-traffic", "ahead-or-right", "dangerous-bend", "road-narrows-right", "no-left-turn",
                    "roundabout", "crossing-countdown", "speed-bump", "give-way-to-oncoming", "steep-hill",
                    "railroad-crossing", "priority-over-oncoming", "pass-either-side", "no-right-turn", "no-u-turn",
                    "width-limit", "height-limit", "weight-limit", "double-bend", "bicycle-lane", "no-overtaking",
                    "motorway", "end-of-motorway", "camping", "school-crossing", "gated-crossing", "tunnel",
                    "low-flying-aircraft", "end-of-restrictions", "falling-rocks", "no-motor-vehicles", "no-buses",
                    "length-limit", "axle-weight-limit", "slippery-road", "restaurant", "telephone", "icy-road",
                    "crosswind", "deer-crossing", "hotel", "caravan-site", "bus-stop", "no-trucks", "road-works",
                    "no-handcarts", "disabled-parking", "pedestrian-path", "no-horns", "traffic-lights",
                    "repair-shop", "filling-station", "cafeteria", "tram-stop", "end-of-speed-limit",
                    "opening-bridge", "tram-crossing", "snow-chains", "no-pedestrians", "no-overtaking-trucks",
                    "taxi-stand", "no-motorcycles", "cattle-crossing", "no-tractors", "no-dangerous-goods",
                    "loose-gravel", "soft-verge", "no-bicycles", "bridleway", "quayside", "cycle-crossing" }
                .Select(s => "sign-" + s).ToArray();

        /// <summary>The Construction theme's levels, the plainest machine first.</summary>
        public static readonly string[] ConstructionIds =
            new[] { "dump-truck", "bulldozer", "hard-hat", "crawler-crane", "motor-scraper",
                    "mobile-rock-crusher", "hydraulic-concrete-wall-saw", "asphalt-milling-machine",
                    "ride-on-power-trowel", "site-compressor-trailer", "road-roller", "jackhammer",
                    "tunnel-boring-machine", "vacuum-panel-lifter", "forklift", "scissor-lift", "cement-mixer",
                    "motor-grader", "wheel-loader", "pile-driver", "pile-load-test-press", "excavator", "trencher",
                    "telehandler", "concrete-pump", "backhoe-loader", "drill-rig", "wrecking-ball", "skid-steer",
                    "cherry-picker", "asphalt-paver", "scaffolding", "mobile-crane", "tower-crane" }
                .Select(s => "construction-" + s).ToArray();

        /// <summary>The Sea Life theme's levels, the plainest creature first.</summary>
        public static readonly string[] SeaIds =
            new[] { "starfish", "jellyfish", "leafy-seadragon", "urchin", "crab", "cuttlefish", "sea-cucumber",
                    "lionfish", "balloon-jellyfish", "nautilus", "mantis-shrimp", "sand-dollar", "boxfish", "slug",
                    "horseshoe-crab", "seahorse", "clam", "pufferfish", "manatee", "octopus", "walrus", "dolphin",
                    "turtle", "anglerfish", "swordfish", "whale", "otter", "anemone", "shark", "hermit-crab",
                    "stingray", "moray-eel", "lobster", "squid" }
                .Select(s => "sea-" + s).ToArray();

        /// <summary>The Space theme's levels, the plainest first.</summary>
        public static readonly string[] SpaceIds =
            new[] { "shooting-star", "comet", "asteroid", "binary-star", "ring-nebula-shell",
                    "spiral-galaxy-pair", "binary-asteroid", "galactic-arm-gaps", "double-shadow-transit", "rocket",
                    "black-hole", "star-formation-ring", "interstellar-dust-pillars", "ufo", "solar-eclipse",
                    "satellite", "nebula", "alien", "pulsar", "telescope", "supernova", "wormhole", "star-cluster",
                    "gravitational-lens", "polar-orbits", "astronaut", "helmet", "radio-telescope", "rover",
                    "exoplanet", "shuttle", "moon-base", "station", "galaxy" }
                .Select(s => "space-" + s).ToArray();

        /// <summary>The Fruits theme's own levels in their pack's order: the first ten, the plainest first, then the twelve added later, the plainest first, then the strawberry that took the place of cube-hunt's, then the ten from LevelsToBeAdded (the theme plays all of them by difficulty, the strawberry first; Watermelon, cube-hunt's, closes it).</summary>
        public static readonly string[] FruitIds =
            new[] { "apple", "cherry", "lemon", "orange", "pear", "banana", "peach", "kiwi", "grapes",
                "pineapple", "pomegranate", "grapefruit", "papaya", "raspberry", "persimmon", "dragon-fruit",
                "blackberry", "lychee", "plum", "fig", "passion-fruit", "apricot", "strawberry", "starfruit",
                "quince", "loquat", "gooseberry", "redcurrant", "rambutan", "mangosteen", "cherimoya", "tamarind",
                "salak" }
                .Select(s => "fruit-" + s).ToArray();

        /// <summary>The Vegetables theme's levels, the plainest first.</summary>
        public static readonly string[] VegetableIds =
            new[] { "tomato", "okra", "purple-sweet-potato", "carrot", "asparagus", "kohlrabi", "romanesco",
                    "swiss-chard", "fennel-bulb", "jerusalem-artichoke", "watercress", "celeriac-cross-section",
                    "turnip-greens-bunch", "potato", "cabbage", "onion", "zucchini", "radish", "beetroot", "pepper",
                    "lettuce", "cucumber", "cauliflower", "brussels-sprouts", "artichoke", "eggplant", "celery",
                    "leek", "corn", "green-beans", "peas", "turnip", "broccoli", "pumpkin" }
                .Select(s => "vegetable-" + s).ToArray();

        /// <summary>The Amusement Park theme's levels, the plainest first.</summary>
        public static readonly string[] ParkIds =
            new[] { "balloons", "log-flume", "illuminated-entrance-arch", "cotton-candy", "bounce-house",
                    "bottle-knockdown-booth", "game-token-counter", "lake-fountain", "inflatable-ball-target",
                    "carousel-platform-shadow", "climbing-ladder-prize-stand", "striped-slide-tower",
                    "night-amusement-panorama", "popcorn", "candy-apple", "ticket", "ring-toss", "circus-tent",
                    "mini-train", "bumper-car", "pendulum-ride", "swing-ride", "hall-of-mirrors", "teacup-ride",
                    "pulley-prize-cabinet", "drop-tower", "ticket-booth", "water-slide", "pirate-ship", "hook-a-duck",
                    "carousel", "sky-ride", "ferris-wheel", "roller-coaster" }
                .Select(s => "park-" + s).ToArray();

        /// <summary>The Food theme's own levels in their pack's order: the first eleven, the plainest first, then the twelve added later, the plainest first, then the ten from LevelsToBeAdded (the theme plays all of them by difficulty, cube-hunt's Ice Cream among them).</summary>
        public static readonly string[] FoodIds =
            new[] { "cookie", "donut", "fries", "cupcake", "sandwich", "hot-dog", "burger", "pizza", "taco",
                "pancakes", "sushi", "cinnamon-roll", "onion-rings", "cheesecake", "brownie", "milkshake", "macaron",
                "muffin", "nachos", "kebab", "simit", "lasagna", "omelette", "baklava", "kol-boregi", "manti-bowl",
                "hummus-plate", "belgian-waffle", "cheese-ravioli", "samosa", "gyoza-fan", "marble-cake", "paella-pan" }
                .Select(s => "food-" + s).ToArray();

        /// <summary>The Animals theme's sixteen added animals in their pack's order, the plainest first, then the ten from LevelsToBeAdded (the theme plays them among its first eight by difficulty).</summary>
        public static readonly string[] AnimalIds =
            new[] { "armadillo", "corgi", "axolotl", "meerkat", "chameleon", "platypus", "pelican", "puffin",
                    "red-panda", "lemur", "narwhal", "hummingbird", "woodpecker", "guinea-pig", "squirrel", "toucan",
                    "firefly", "dragonfly", "praying-mantis", "stag-beetle", "flying-squirrel", "wombat",
                    "sugar-glider", "echidna", "kingfisher", "shoebill" }
                .Select(s => "animal-" + s).ToArray();

        /// <summary>The Nature theme's fifteen added sights in their pack's order, the plainest first, then the ten from LevelsToBeAdded (the theme plays them among its first nine by difficulty).</summary>
        public static readonly string[] NatureIds =
            new[] { "geyser", "glacier", "canyon", "waterfall", "iceberg", "cave", "acorn", "pinecone",
                    "cocoon", "oasis", "hot-spring", "tree-stump", "geode", "pebbles", "honeycomb", "tide-pool",
                    "basalt-columns", "sea-arch", "blue-hole", "salt-flat", "meander", "ice-cave",
                    "wind-sculpted-dunes", "coral-atoll", "hoodoo-spires" }
                .Select(s => "nature-" + s).ToArray();

        /// <summary>The Cars theme's sixteen added vehicles in their pack's order, the plainest first, then the ten from LevelsToBeAdded (the theme plays them among its first eight by difficulty).</summary>
        public static readonly string[] VehicleIds =
            new[] { "dune-buggy", "snowmobile", "quad-bike", "jeep", "mail-truck", "school-bus",
                    "tanker-truck", "double-decker-bus", "golf-cart", "vintage-car", "street-sweeper", "limousine",
                    "ice-cream-truck", "tow-truck", "convertible", "car-transporter", "city-microcar",
                    "classic-station-wagon", "sidecar-motorcycle", "racing-service-van", "long-nose-semi",
                    "pickup-and-trailer", "road-line-painter", "three-wheel-delivery-truck", "amphibious-car",
                    "single-cab-track-maintainer" }
                .Select(s => "vehicle-" + s).ToArray();

        /// <summary>The Boats theme's levels, the plainest first.</summary>
        public static readonly string[] BoatIds =
            new[] { "canoe", "rowboat", "kayak", "hydrofoil", "twin-hull-river-barge", "cable-laying-ship",
                    "floating-crane-vessel", "three-masted-schooner", "oceanographic-vessel",
                    "canal-sidewheel-service-boat", "sailing-trimaran", "offshore-rescue-vessel", "seabed-dredger",
                    "sailboat", "rubber-dinghy", "jet-ski", "catamaran", "speedboat", "icebreaker", "fishing-boat",
                    "lifeboat", "tugboat", "hovercraft", "aircraft-carrier", "gondola", "submarine", "houseboat",
                    "paddle-steamer", "ferry", "viking-longship", "dragon-boat", "yacht", "cargo-ship", "cruise-ship" }
                .Select(s => "boat-" + s).ToArray();

        /// <summary>The Aircraft theme's levels, the plainest first.</summary>
        public static readonly string[] AircraftIds =
            new[] { "paper-plane", "experimental-canard-aircraft", "hot-air-balloon", "supersonic-jet",
                    "motor-glider", "uncrewed-cargo-wing", "twin-fuselage-carrier", "scientific-observation-aircraft",
                    "solar-powered-aircraft", "stratospheric-research-balloon", "vertical-tail-sitter",
                    "tandem-rotor-heavy-helicopter", "amphibious-ultralight", "blimp", "business-jet", "glider",
                    "ambulance", "biplane", "gyrocopter", "propeller-plane", "paraglider", "seaplane", "tiltrotor",
                    "hang-glider", "crop-duster", "helicopter", "stunt-plane", "water-bomber", "drone",
                    "control-tower", "fighter-jet", "airport", "cargo-plane", "airliner" }
                .Select(s => "air-" + s).ToArray();

        /// <summary>The Land Vehicles theme's levels, the plainest first.</summary>
        public static readonly string[] LandIds =
            new[] { "skateboard", "bicycle", "minivan", "cargo-tricycle", "hand-pump-rail-draisine",
                    "tracked-runway-maintenance-vehicle", "desert-tour-bus", "shuttered-cargo-motorcycle",
                    "double-deck-commuter-train", "side-opening-exhibition-vehicle", "motorcycle", "armored-truck",
                    "articulated-city-bus", "go-kart", "unicycle", "delivery-van", "cable-car", "ambulance",
                    "tandem-bicycle", "police-car", "snowplow", "travel-trailer", "horse-carriage", "subway-train",
                    "camper-van", "rickshaw", "funicular", "garbage-truck", "food-truck", "freight-train",
                    "monster-truck", "tram", "steam-train", "mobile-library" }
                .Select(s => "land-" + s).ToArray();

        /// <summary>The Instruments theme's levels, the plainest first.</summary>
        public static readonly string[] InstrumentIds =
            new[] { "triangle", "oud", "maracas", "harmonica", "kalimba", "ocarina", "baglama", "ney", "qanun",
                    "kemence", "steelpan", "hurdy-gurdy", "glass-harmonica", "tambourine", "french-horn", "drum",
                    "cymbals", "trumpet", "clarinet", "xylophone", "tuba", "guitar", "ukulele", "oboe", "violin",
                    "cello", "double-bass", "bongo-drums", "saxophone", "bagpipes", "harp", "pipe-organ", "accordion",
                    "piano" }
                .Select(s => "music-" + s).ToArray();

        /// <summary>The Sports theme's levels, the plainest first.</summary>
        public static readonly string[] SportIds =
            new[] { "dumbbell", "curling-house", "rugby-posts", "jumping-hurdles", "soccer-ball",
                    "archery-target-range", "fencing-piste", "rowing-race-lane", "cricket-wickets",
                    "baseball-diamond", "basketball", "rugby-ball", "climbing-wall", "shuttlecock", "baseball",
                    "tennis", "ping-pong", "table-tennis", "cricket-bat", "cycle-velodrome", "golf", "surfboard",
                    "tennis-court", "bowling", "archery-target", "soccer-goal", "boxing-glove", "basketball-hoop",
                    "hockey", "roller-skate", "soccer-field", "beach-volleyball", "swimming-pool", "ski-slope" }
                .Select(s => "sport-" + s).ToArray();

        /// <summary>The New Year theme's levels, the plainest first.</summary>
        public static readonly string[] NewYearIds =
            new[] { "bauble", "candy-cane", "calendar-page", "paper-snowflake-chain", "new-year-market-stall",
                    "snowy-window-lights", "cookie-cutter-collection", "year-end-calendar-turn", "ice-rink-clock",
                    "rooftop-string-lights", "gift", "hot-cocoa", "snowy-village", "midnight-confetti-scene", "bell",
                    "ice-skates", "santa-hat", "mistletoe", "lighted-door-wreath", "stocking", "party-horn",
                    "gingerbread", "ice-castle", "wreath", "snowman", "paper-lantern", "woolly-scarf", "confetti",
                    "reindeer", "countdown-clock", "sleigh", "garland", "tree", "fireworks" }
                .Select(s => "newyear-" + s).ToArray();

        /// <summary>The Halloween theme's levels, the plainest first.</summary>
        public static readonly string[] HalloweenIds =
            new[] { "candy", "bat-corridor", "ghost", "skeleton", "pumpkin-mask-workshop",
                    "shadowy-greenhouse", "candy-corn-jar", "foggy-gate-arch", "ghost-in-the-mirror",
                    "orange-glass-lantern", "costume-shop-window", "bat", "candy-corn", "witch-hat", "tombstone",
                    "witchs-bookshelf", "jack-o-lantern", "mummy", "spider-web", "magic-potion",
                    "glowing-door-knocker", "candle", "pumpkin-patch", "vampire-cape", "raven", "cauldron",
                    "scarecrow", "monster-mask", "black-cat", "spell-book", "broomstick", "treat-bag", "owl",
                    "haunted-house" }
                .Select(s => "halloween-" + s).ToArray();

        /// <summary>The Zoo theme's levels, the plainest first.</summary>
        public static readonly string[] ZooIds =
            new[] { "flamingo", "cheetah", "red-crowned-crane", "panda", "tapir", "bongo-antelope",
                    "silverback-gorilla", "white-rhinoceros", "musk-ox", "saiga-antelope", "dhole", "arctic-wolf",
                    "fossa", "gerenuk", "elephant", "gazelle", "hippo", "warthog", "lion", "ostrich", "monkey",
                    "okapi", "giraffe", "komodo-dragon", "hyena", "lynx", "zebra", "pangolin", "koala",
                    "snow-leopard", "kangaroo", "capybara", "crocodile", "tiger" }
                .Select(s => "zoo-" + s).ToArray();

        /// <summary>The Sky theme's levels, the plainest first.</summary>
        public static readonly string[] SkyIds =
            new[] { "cloud", "thundercloud", "nacreous-clouds", "twilight-rays", "noctilucent-clouds",
                    "blue-hour-horizon", "undulating-cloud-deck", "raindrop", "sunbeams", "sun-dogs",
                    "winged-seed-shower", "lunar-halo", "snowflake", "rain-shower", "crescent-moon", "mackerel-sky",
                    "lightning", "contrail", "kite", "half-moon", "birds", "moonrise", "night-sky", "star-trail-arc",
                    "umbrella", "lantern", "sun-halo", "lenticular-cloud", "storm-front", "tornado", "weather-vane",
                    "double-rainbow", "constellation", "aurora" }
                .Select(s => "sky-" + s).ToArray();

        /// <summary>The Robots theme's levels, the plainest first.</summary>
        public static readonly string[] RobotIds =
            new[] { "robot-head", "riveting-robot", "maintenance-arm-pair", "wheel-bot", "toy-robot",
                    "snake-robot", "walking-frame-robot", "undersea-exploration-rover", "window-cleaning-bot",
                    "robot-insect-group", "folding-exploration-robot", "rail-camera-robot", "robot-chess-table",
                    "vacuum-robot", "cat", "wind-up-robot", "drone-bot", "robot-dog", "butler", "robot-arm",
                    "delivery-bot", "spider-bot", "underwater-robot", "space-robot", "gardener-bot", "helper-bot",
                    "bird", "giant-robot", "chef-bot", "band", "jetpack-bot", "lab", "mech", "robot-factory" }
                .Select(s => "robot-" + s).ToArray();

        /// <summary>The Dinosaurs theme's levels, the plainest first.</summary>
        public static readonly string[] DinosaurIds =
            new[] { "egg", "allosaurus", "styracosaurus", "skull", "footprint", "compsognathus",
                    "therizinosaurus", "carnotaurus", "megalosaurus", "protoceratops", "ouranosaurus",
                    "oviraptor-nest-section", "ammonite", "nest", "oviraptor", "stegosaurus", "iguanodon",
                    "brachiosaurus", "diplodocus", "triceratops", "velociraptor", "pteranodon", "pachycephalosaurus",
                    "parasaurolophus", "archaeopteryx", "t-rex", "plesiosaur", "spinosaurus", "ankylosaurus",
                    "hatchling", "mosasaur", "fossil-dig", "volcano", "prehistoric-valley" }
                .Select(s => "dino-" + s).ToArray();

        /// <summary>The Weather theme's levels, the plainest first.</summary>
        public static readonly string[] WeatherIds =
            new[] { "sunny-day", "dew-leaf", "shower-front", "rain-shadow", "temperature-inversion",
                    "partly-cloudy", "overcast", "doppler-radar", "cold-front-map", "warm-front-map",
                    "wind-direction-map", "meeting-fronts", "cloud-base-profile", "thermometer", "drizzle",
                    "windsock", "frost", "rain-boots", "rainbow-after-rain", "sleet", "thunderstorm", "rain-gauge",
                    "balloon", "hail", "dust-storm", "icicles", "windy-day", "fog", "station", "hurricane",
                    "barometer", "blizzard", "heat-wave", "weather-map" }
                .Select(s => "weather-" + s).ToArray();

        /// <summary>The Continents theme's levels, the plainest first.</summary>
        public static readonly string[] ContinentIds =
            new[] { "australia", "pacific-ocean", "alps-to-adriatic", "great-lakes", "mekong-delta",
                    "himalayan-arc", "indian-ocean", "mediterranean-sea", "nile-delta", "andes-belt",
                    "new-zealand-islands", "greenland-fjords", "madagascar-east-coast", "indonesian-archipelago",
                    "antarctica", "caribbean-sea", "atlantic-ocean", "madagascar", "africa", "greenland", "iceland",
                    "south-america", "pacific-islands", "southern-ocean", "arctic-ocean", "europe", "scandinavia",
                    "iberian-peninsula", "borneo", "north-america", "arabian-peninsula", "asia", "globe", "world-map" }
                .Select(s => "continent-" + s).ToArray();

        /// <summary>The Clocks theme's levels, the plainest first.</summary>
        public static readonly string[] ClockIds =
            new[] { "wall-clock", "hourglass", "kitchen-timer", "pendulum-mechanism", "twenty-four-hour-dial",
                    "moon-phase-clock", "nixie-tube-clock", "world-time-display", "rotating-disc-clock",
                    "clock-tower-bell-gears", "day-length-dial", "astronomical-shadow-clock", "alarm-clock",
                    "candle-clock", "ring-dial-clock", "wristwatch", "metronome", "stopwatch", "water-clock",
                    "digital-clock", "flip-clock", "pocket-watch", "chess-clock", "mantel-clock", "radio", "sundial",
                    "station-clock", "calendar-clock", "cuckoo-clock", "atomic-clock", "grandfather-clock",
                    "astronomical-clock", "clock-tower", "clock-shop" }
                .Select(s => "clock-" + s).ToArray();

        /// <summary>The Professions theme's levels, the plainest first.</summary>
        public static readonly string[] ProfessionIds =
            new[] { "chef", "carpenters-workbench", "library-bookbinding-bench", "doctor", "dentist",
                    "pastry-counter", "glassmakers-furnace", "potters-wheel", "cartographers-desk",
                    "naval-engineers-desk", "stage-lighting-console", "watchmakers-tray", "museum-conservators-table",
                    "builder", "baker", "police-officer", "electrician", "firefighter", "plumber", "farmer",
                    "musician", "painter", "veterinarian", "nurse", "tailor", "mail-carrier", "photographer",
                    "lifeguard", "pilot", "carpenter", "teacher", "scientist", "gardener", "librarian" }
                .Select(s => "job-" + s).ToArray();

        /// <summary>The Energy theme's levels, the plainest first.</summary>
        public static readonly string[] EnergyIds =
            new[] { "battery", "thermoelectric-panel", "solar-panel", "power-plug", "rooftop-solar-collector",
                    "parabolic-solar-trough", "pumped-storage-section", "fuel-cell-cutaway", "floating-solar-farm",
                    "neighborhood-microgrid", "gravity-storage-tower", "wind-turbine", "fuel-tank", "heat-pump-cycle",
                    "oil-pump", "electric-pylon", "charging-station", "wind-farm", "hydro-dam", "electric-meter",
                    "nuclear-plant", "solar-farm", "generator", "power-bank", "flywheel-storage-module", "geothermal",
                    "tidal-turbine", "transformer", "wave-energy", "coal-plant", "water-wheel", "gas-station",
                    "biogas", "power-grid" }
                .Select(s => "energy-" + s).ToArray();

        /// <summary>The Buildings theme's levels, the plainest first.</summary>
        public static readonly string[] BuildingIds =
            new[] { "igloo", "tent", "bungalow", "lantern-greenhouse", "market-passage", "canal-house",
                    "coastal-hangar", "ice-rink-dome", "water-tower", "arched-bank-facade", "wooden-opera-house",
                    "log-cabin", "barn", "lighthouse", "apartment-block", "library-reading-room",
                    "colorful-station-facade", "windmill", "clinic", "museum", "greenhouse", "skyscraper", "library",
                    "schoolhouse", "thatched-cottage", "treehouse", "train-station", "fire-station", "castle",
                    "workshop", "shopping-mall", "pagoda", "suspension-bridge", "stadium" }
                .Select(s => "building-" + s).ToArray();

        /// <summary>The Retro theme's levels, the plainest first.</summary>
        public static readonly string[] RetroIds =
            new[] { "floppy-disk", "cassette-tape", "video-cassette", "stereo-cartridge",
                    "lever-mechanical-calculator", "hand-crank-film-projector", "picnic-radio", "pixel-watch-game",
                    "lava-lamp", "beeper", "portable-writing-tablet", "rotary-phone", "game-cartridge",
                    "portable-cd-player", "film-camera", "virtual-pet", "pocket-handheld-console", "analog-mixer",
                    "retro-tv", "disco-ball", "joystick", "roller-disco", "pocket-calculator", "phone-booth",
                    "tabletop-token-changer", "typewriter", "instant-camera", "pinball-machine", "record-player",
                    "overhead-projector", "boombox", "slide-projector", "arcade-machine", "jukebox" }
                .Select(s => "retro-" + s).ToArray();

        /// <summary>The Spacecraft theme's levels, the plainest first.</summary>
        public static readonly string[] SpacecraftIds =
            new[] { "capsule", "sample-return-capsule", "lunar-lander", "space-tug", "lunar-orbit-ring",
                    "deep-space-antenna-craft", "gas-giant-atmosphere-probe", "orbital-maintenance-platform",
                    "icy-moon-surface-robot", "space-probe", "space-taxi", "space-telescope-mirror",
                    "lunar-polar-landing-base", "solar-sail", "cargo-capsule", "cubesat", "rotating-habitat-module",
                    "escape-pod", "orbital-hotel", "mars-helicopter", "rocket-booster", "space-plane", "lunar-rover",
                    "ground-station", "space-elevator", "cargo-ship", "ion-drive-probe", "space-ark", "starfighter",
                    "mars-base", "asteroid-miner", "comet-lander", "launch-pad", "space-dock" }
                .Select(s => "craft-" + s).ToArray();

        /// <summary>The Architecture theme's levels, the plainest first.</summary>
        public static readonly string[] ArchitectureIds =
            new[] { "obelisk", "spire", "cantilever-staircase", "shell-roof", "stone-circle", "watchtower",
                    "pendentive-vault", "flying-buttress", "two-storey-arcaded-courtyard",
                    "conical-tomb-cross-section", "square-plan-portico", "louvered-facade-module", "colonnade",
                    "rotunda", "fluted-column-order", "step-pyramid", "minaret", "triumphal-arch", "stone-bridge",
                    "aqueduct", "coffered-ceiling", "stilt-house", "drawbridge", "greek-temple", "castle-keep",
                    "bell-tower", "ziggurat", "cave-dwelling", "forum-ruins", "onion-domes", "gothic-cathedral",
                    "glass-dome", "geodesic-dome", "amphitheater" }
                .Select(s => "arch-" + s).ToArray();

        /// <summary>The Toys theme's levels, the easiest first.</summary>
        public static readonly string[] ToyIds =
            new[] { "building-blocks", "hobby-horse", "string-bear-puppet", "spinning-top", "toy-duck",
                    "balance-tower", "marble-run", "magnetic-drawing-board", "wooden-train-bridge",
                    "wooden-gliding-game", "rope-step-toy", "overhead-ring-toss", "funhouse-mirror-robot",
                    "cardboard-puppet-theatre", "toy-drum", "toy-train", "toy-sailboat", "rocking-horse", "rag-doll",
                    "jack-in-the-box", "marbles", "pull-along-dog", "stacking-rings", "wind-up-mouse", "kaleidoscope",
                    "toy-soldier", "bouncy-ball", "shape-sorter", "toy-xylophone", "plush-bunny", "dollhouse",
                    "pinwheel", "puzzle-cube", "sand-bucket" }
                .Select(s => "toy-" + s).ToArray();

        /// <summary>The Communication theme's levels, the easiest first.</summary>
        public static readonly string[] CommunicationIds =
            new[] { "tin-can-phone", "underwater-signal-buoy", "smoke-signal", "headset", "morse-light-board",
                    "pneumatic-mail-tube", "semaphore-signal-tower", "relay-station", "electronic-message-board",
                    "satellite-earth-station", "theatre-headset-line", "fiber-light-signal-map", "walkie-talkie",
                    "signal-lamp", "payphone", "telegraph-key", "satellite-dish", "radio-tower", "talking-drum",
                    "wi-fi-router", "message-in-a-bottle", "cordless-phone", "flip-phone", "answering-machine",
                    "webcam", "ham-radio", "carrier-pigeon", "smartwatch", "signal-flags", "switchboard",
                    "baby-monitor", "intercom", "smartphone", "digital-call-panel" }
                .Select(s => "comm-" + s).ToArray();

        /// <summary>The Computers theme's levels, the easiest first.</summary>
        public static readonly string[] ComputerIds =
            new[] { "punch-card", "flat-flex-data-cable", "shortcut-key-panel", "mini-computer-cluster",
                    "usb-stick", "solid-state-drive", "optical-disc-drive", "laptop-hinge-section",
                    "graphics-card-fan-array", "liquid-cooling-loop", "uninterruptible-power-unit", "ram-stick",
                    "magnetic-tape-drive", "cpu-chip", "vr-headset", "backup-drive-tower", "computer-monitor",
                    "e-reader", "hard-drive", "server-rack", "cooling-fan", "power-supply", "graphics-tablet",
                    "flatbed-scanner", "mechanical-keyboard", "motherboard", "computer-case", "tablet-computer",
                    "mainframe", "graphics-card", "ethernet-cable", "3d-printer", "network-switch", "all-in-one-pc" }
                .Select(s => "pc-" + s).ToArray();

        /// <summary>The Kitchenware theme's levels, the easiest first.</summary>
        public static readonly string[] KitchenIds =
            new[] { "rolling-pin", "oven-mitt", "pepper-mill", "kettle", "manti-mold", "pressure-cooker",
                    "bamboo-steamer-basket", "salad-spinner", "citrus-zester", "strainer-ladle", "cast-iron-grill",
                    "cake-ring-mold", "fondue-set", "cake-icing-turntable", "ladle", "mortar-and-pestle", "whisk",
                    "colander", "spatula", "juicer", "stand-mixer", "frying-pan", "egg-timer", "toaster", "grater",
                    "saucepan", "french-press", "coffee-maker", "waffle-iron", "measuring-cups", "microwave",
                    "blender", "cutting-board", "spice-rack" }
                .Select(s => "kit-" + s).ToArray();

        /// <summary>The Garden Tools theme's levels, the easiest first.</summary>
        public static readonly string[] GardenIds =
            new[] { "watering-can", "seedling-marker-board", "bamboo-trellis", "dibber", "garden-spade",
                    "grafting-knife", "soil-sieve", "pruning-saw", "raised-bed-kit", "folding-cold-frame", "trowel",
                    "hand-fork", "seedling-transplanting-spade", "leaf-basket", "pitchfork", "sprinkler",
                    "garden-kneeler", "rake", "scythe", "drip-hose-distributor", "hoe", "lawn-mower", "hedge-trimmer",
                    "hedge-shears", "garden-hose", "pruning-shears", "chainsaw", "compost-bin", "pressure-sprayer",
                    "bulb-planter", "wheelbarrow", "leaf-blower", "seed-packet", "loppers" }
                .Select(s => "gdn-" + s).ToArray();

        /// <summary>The Flowers theme's levels, the easiest first.</summary>
        public static readonly string[] FlowerIds =
            new[] { "daisy", "carnation", "snowdrop", "calla-lily", "summer-snowflake", "true-lily",
                    "lily-of-the-valley", "freesia", "crown-anemone", "cosmos-flower", "gerbera", "camellia",
                    "zinnia", "fuchsia", "poppy", "lavender", "daffodil", "peony", "magnolia", "bluebell",
                    "morning-glory", "water-lily", "iris", "marigold", "dandelion", "lilac", "bird-of-paradise",
                    "forget-me-not", "pansy", "foxglove", "dahlia", "crocus", "lupin", "orchid" }
                .Select(s => "flw-" + s).ToArray();

        /// <summary>The Plants theme's levels, the easiest first.</summary>
        public static readonly string[] PlantIds =
            new[] { "monstera", "aloe-vera", "redwood", "coffee-tree", "dracaena", "bamboo", "ginkgo",
                    "rubber-plant", "prickly-pear-cactus", "mint", "rhubarb", "sweet-potato-vine", "fern", "pilea",
                    "tumbleweed", "cotton-plant", "wheat", "pitcher-plant", "oak-tree", "snake-plant",
                    "weeping-willow", "succulent", "basil", "ivy", "jade-plant", "moss", "baobab", "papyrus",
                    "cattail", "rosemary", "bonsai", "spider-plant", "venus-flytrap", "kelp" }
                .Select(s => "plt-" + s).ToArray();

        /// <summary>The Gifts theme's levels, the easiest first.</summary>
        public static readonly string[] GiftIds =
            new[] { "gift-box", "sealed-letter", "two-tone-folding-box", "ribbon-bow", "gift-tag",
                "medal-presentation-box", "compartment-tea-box", "wooden-toy-box-gift", "seashell-pouch",
                "embroidered-pouch", "group-photo-album", "ceramic-gift-mug", "jigsaw-gift-package", "gift-card",
                "greeting-card", "locket", "gift-bag", "keychain", "ring-box", "piggy-bank", "christmas-cracker",
                "mittens", "perfume", "music-box", "advent-calendar", "party-hat", "photo-frame", "wrapping-paper",
                "jewelry-box", "chocolate-box", "snow-globe", "gift-basket", "pinata", "matryoshka" }
                .Select(s => "gft-" + s).ToArray();

        /// <summary>The Cells theme's levels, the easiest first.</summary>
        public static readonly string[] CellIds =
            new[] { "red-blood-cell", "muscle-cell", "fat-cell", "root-cap", "wood-vessel-section",
                "pollen-tube", "leaf-mesophyll", "goblet-cell", "sensory-hair-cell", "schwann-cell",
                "striped-algal-colony", "mitochondrion", "osteoclast", "septate-fungal-hyphae", "cell-division",
                "bone-cell", "diatom", "bacterium", "ciliated-cell", "chloroplast", "animal-cell", "egg-cell",
                "yeast-cell", "neuron", "skin-cells", "guard-cells", "platelets", "euglena", "amoeba", "plant-cell",
                "root-hair-cell", "white-blood-cell", "paramecium", "stem-cell" }
                .Select(s => "cell-" + s).ToArray();

        /// <summary>The Organs theme's levels, the easiest first.</summary>
        public static readonly string[] OrganIds =
            new[] { "heart", "oesophagus", "brain", "stomach", "biliary-tree", "thymus", "adrenal-glands",
                "pituitary-gland", "pineal-gland", "salivary-glands", "tongue-surface", "nasal-cavity-section",
                "knee-joint-section", "small-intestine", "skin", "large-intestine", "gallbladder",
                "parathyroid-glands", "bladder", "inner-ear", "appendix", "spinal-cord", "lungs", "kidneys", "spleen",
                "biceps", "thyroid", "diaphragm", "voice-box", "liver", "pancreas", "molar", "eye", "tonsils" }
                .Select(s => "organ-" + s).ToArray();

        /// <summary>The Hospital theme's levels, the easiest first.</summary>
        public static readonly string[] HospitalIds =
            new[] { "wheelchair", "hospital-gown", "adjustable-exam-chair", "medical-gloves", "eye-chart",
                "ultrasound-cart", "rolling-privacy-screen", "suture-tray", "digital-scale-platform",
                "ct-scanner-ring", "walking-frame", "sterile-transport-case", "helipad", "audiometry-booth",
                "first-aid-kit", "pulse-oximeter", "medicine-bottle", "surgical-mask",
                "isolation-room-observation-window", "operating-lamp", "blood-bag", "reflex-hammer",
                "blood-pressure-cuff", "hospital-bed", "stretcher", "drip-stand", "heart-monitor", "scalpel",
                "plaster-cast", "arm-sling", "oxygen-tank", "defibrillator", "baby-incubator", "mri-scanner" }
                .Select(s => "hosp-" + s).ToArray();

        /// <summary>The School theme's levels, the easiest first.</summary>
        public static readonly string[] SchoolIds =
            new[] { "ruler", "paper-and-scissors-stand", "protractor", "set-square", "bead-abacus",
                "chalk-box", "rotating-letter-wheel", "half-open-classroom-blinds", "classroom-reading-rug",
                "felt-board-shapes", "music-class-note-board", "glue-stick", "class-calendar-pockets", "gold-star",
                "chalkboard", "school-bell", "eraser", "lunch-box", "water-bottle", "ring-binder", "stapler",
                "hopscotch", "audio-attendance-chart", "beaker", "school-desk", "pencil-case", "pencil-sharpener",
                "locker", "exercise-book", "paint-palette", "easel", "bookcase", "report-card", "flagpole" }
                .Select(s => "school-" + s).ToArray();

        /// <summary>The University theme's levels, the easiest first.</summary>
        public static readonly string[] UniversityIds =
            new[] { "thesis", "graduation-gown", "laurel-wreath", "diploma", "specimen-transport-cart",
                "seminar-seating-plan", "campus-direction-board", "student-society-poster", "greenhouse-data-panel",
                "workshop-laser-table", "campus-rainwater-plan", "campus-exhibition-corridor", "lecture-hall",
                "geology-field-bag", "erlenmeyer-flask", "bike-rack", "university-crest", "campus-gate",
                "college-pennant", "pipette", "lanyard", "lectern", "dormitory", "bunsen-burner", "student-id-card",
                "molecule-model", "projector-screen", "desk-lamp", "scientific-calculator", "whiteboard",
                "campus-map", "periodic-table", "noticeboard", "observatory-dome-console" }
                .Select(s => "uni-" + s).ToArray();

        /// <summary>The Factory theme's levels, the easiest first.</summary>
        public static readonly string[] FactoryIds =
            new[] { "conveyor-belt", "pallet-jack", "oil-can", "foam-cutting-bench",
                "transparent-mold-chamber", "paint-line-hangers", "stamping-die", "oven-roller-line",
                "parts-counting-tray", "stacked-sieving-machine", "folding-carton-feed-line", "robot-inspection-cell",
                "cardboard-box", "welding-mask", "steel-coil", "label-printing-drum", "ear-defenders",
                "bottling-line", "smokestack", "pulley", "lathe", "drill-press", "anvil", "cooling-tower",
                "pressure-gauge", "control-panel", "time-clock", "overhead-crane", "crucible", "storage-tank",
                "shipping-container", "loading-dock", "sewing-machine", "pipe-valve" }
                .Select(s => "fac-" + s).ToArray();

        /// <summary>The Airport theme's levels, the easiest first.</summary>
        public static readonly string[] AirportIds =
            new[] { "marshalling-wands", "runway", "boarding-lounge-seating", "neck-pillow", "luggage-tag",
                "apron-markings", "baggage-sorting-carousel", "priority-access-gates", "runway-turnoff-lights",
                "flight-map-display", "terminal-moving-walkways", "aircraft-fuel-service-truck",
                "rooftop-runway-observation-terrace", "boarding-pass", "aircraft-stand-alignment-panel", "passport",
                "radar-screen", "boarding-stairs", "airplane-window", "departure-board", "pushback-tug",
                "x-ray-scanner", "metal-detector", "jet-bridge", "baggage-tractor", "luggage-trolley",
                "check-in-desk", "hangar", "jet-engine", "seat-belt-sign", "drinks-trolley", "inflight-meal",
                "oxygen-mask", "life-vest" }
                .Select(s => "apt-" + s).ToArray();

        /// <summary>The Library theme's levels, the easiest first.</summary>
        public static readonly string[] LibraryIds =
            new[] { "library-card", "multi-arm-reading-lamp", "atlas", "date-stamp", "catalog-letter-blocks",
                "rotating-book-display", "rare-book-cradle", "deep-shelf-ladder", "book-preservation-box",
                "book-return-conveyor", "reading-chair", "childrens-corner-cushions", "shelf-aisle-wall-plan",
                "study-carrel", "quiet-sign", "bookshelf-dividers", "bookworm", "bean-bag", "card-catalog",
                "bookshelf", "bookends", "book-drop", "quill-and-inkwell", "book-cart", "dictionary", "comic-book",
                "circulation-desk", "barcode-scanner", "magazine-rack", "microfilm-reader", "pop-up-book",
                "rare-book", "illuminated-manuscript", "self-checkout" }
                .Select(s => "lib-" + s).ToArray();

        /// <summary>The Museum theme's levels, the easiest first.</summary>
        public static readonly string[] MuseumIds =
            new[] { "cuneiform-tablet", "armillary-sphere", "velvet-rope", "ceramic-fragment-reconstruction",
                "plaster-frieze-panel", "coin-drawer", "spectrum-display-filter", "carved-stone-seal",
                "shadow-play-display", "miniature-building-model", "restoration-task-lamp", "suit-of-armor",
                "sarcophagus", "mechanical-figure-display", "audio-guide", "hanging-mobile", "manuscript-page-layout",
                "tapestry", "cave-painting", "ionic-column", "scarab-amulet", "hieroglyphs", "trilobite", "astrolabe",
                "foucault-pendulum", "spinning-wheel", "mosaic", "meteorite", "insect-collection", "weaving-loom",
                "sextant", "tesla-coil", "gallery-bench", "gramophone" }
                .Select(s => "mus-" + s).ToArray();

        /// <summary>The Hotel theme's levels, the easiest first.</summary>
        public static readonly string[] HotelIds =
            new[] { "room-number", "revolving-door", "bathrobe", "floor-plan-foldout-brochure",
                "miniature-soap-basket", "suite-key-envelope", "lobby-umbrella-stand", "luggage-weighing-area",
                "quiet-vestibule-sign", "reception-mail-cubbies", "elevator-button-array",
                "rooftop-garden-floor-plan", "slippers", "rolled-towels", "sun-lounger", "pillow-mint",
                "room-service-tray", "hair-dryer", "ironing-board", "room-number-wall-index", "chandelier",
                "clothes-hanger", "hot-tub", "key-card-lock", "do-not-disturb-sign", "key-rack", "minibar",
                "toiletries", "ice-bucket", "room-safe", "luggage-rack", "nightstand", "chafing-dish", "trouser-press" }
                .Select(s => "htl-" + s).ToArray();

        /// <summary>The Puzzles theme's levels, the easiest first.</summary>
        public static readonly string[] PuzzleIds =
            new[] { "crossword", "nonogram", "matchstick-puzzle", "nine-mens-morris", "letter-wheel",
                "pentagram-paths", "color-wheel-lock", "number-shape-chain", "mirror-light-puzzle", "coin-triangle",
                "edge-match-islands", "pattern-strips", "bridges-puzzle", "sudoku", "folding-cube-net", "maze",
                "sliding-tile-puzzle", "pentomino", "domino-chain", "peg-solitaire", "wire-puzzle", "burr-puzzle",
                "jigsaw-box", "pipe-puzzle", "secret-box", "riddle-scroll", "knights-tour", "tangram",
                "tower-of-hanoi", "word-search", "connect-the-dots", "spot-the-difference", "water-sort-puzzle",
                "number-pyramid" }
                .Select(s => "pzl-" + s).ToArray();

        /// <summary>The Mythical Creatures theme's levels, the easiest first.</summary>
        public static readonly string[] MythIds =
            new[] { "hydra", "basilisk", "pegasus", "centaur", "anka", "kelpie", "selkie", "karakoncolos",
                "tengu", "bennu", "dream-deer", "cerberus", "yeti", "tepegoz", "naga-relief", "makara", "kitsune",
                "kraken", "roc", "golem", "griffin", "minotaur", "sea-serpent", "cyclops", "medusa", "sphinx",
                "chimera", "harpy", "shahmaran", "qilin", "baku", "kappa", "satyr", "werewolf" }
                .Select(s => "myt-" + s).ToArray();

        /// <summary>The Element Monsters theme's levels, the easiest first.</summary>
        public static readonly string[] ElementMonsterIds =
            new[] { "lava-crab", "dew-lizard", "pyrite-grasshopper", "wave-ray", "cloud-whale",
                "hourglass-beetle", "ember-tortoise", "mist-rabbit", "coral-knight", "iron-dust-ladybug",
                "salt-shield-crab", "moss-hood-giant", "rainbow-billfish", "spark-orb", "lightning-lizard",
                "snowflake-sprite", "ember-imp", "flame-moth", "magma-snail", "bubble-jelly", "gale-hawk",
                "clam-guard", "pebble-beetle", "fountain-seal", "mud-hippo", "crystal-hedgehog", "stone-owl",
                "whirlwind-spirit", "dandelion-puff", "glacier-walrus", "volt-eel", "zap-firefly", "frost-yak",
                "icicle-bat" }
                .Select(s => "elm-" + s).ToArray();

        /// <summary>The Cute Monsters theme's levels, the easiest first.</summary>
        public static readonly string[] CuteMonsterIds =
            new[] { "fuzzy-monster", "lanky-monster", "buck-toothed-monster", "three-eyed-monster",
                "fluffy-nightlight", "spring-feet", "cloud-fringe-child", "big-slippers", "cube-hat", "daisy-earring",
                "spinning-belly-pocket", "lantern-tail", "little-horned-monster", "marble-eyes", "striped-monster",
                "polka-dot-monster", "noodle-armed-monster", "bow-ears", "pom-pom-monster", "tiny-winged-monster",
                "sock-monster", "puddle-monster", "grumpy-monster", "sleepy-monster", "bubblegum-monster",
                "shy-monster", "spiky-monster", "gumdrop-monster", "antenna-monster", "under-the-bed-monster",
                "closet-monster", "heart-hugging-monster", "flower-crown-monster", "patchwork-monster" }
                .Select(s => "cmo-" + s).ToArray();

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
            }.Select(s => "emoji-" + s).ToArray();

        /// <summary>
        /// The 570 levels added from LevelsToBeAdded's theme folders, ten to a theme (docs/LEVEL_PACK.md §3), each among its
        /// theme's earlier levels by difficulty. Most of them are Easy, so a theme has more than two of them in a row on
        /// one step: the step-by-step rule holds for the earlier levels.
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
            "zoo-gerenuk"
        };

        /// <summary>The Sports theme's eight scenes (the sports in their places), added after its twelve pieces of equipment.</summary>
        public static readonly string[] SportSceneIds =
            new[] { "table-tennis", "tennis-court", "soccer-goal", "basketball-hoop", "soccer-field", "beach-volleyball", "swimming-pool", "ski-slope",
                "surfboard" }
                .Select(s => "sport-" + s).ToArray();

        /// <summary>Every pack level, in the game or on the shelf: the starter pack's, the numbers, the letters, the math signs, the shapes, the elements, the planets, the road signs, the machines, the sea creatures, the space things, the fruits, the vegetables, the fairground, the dishes, the boats, the aircraft, the land vehicles, the instruments, the sports, the New Year and Halloween sights, the zoo animals, the sky, the robots, the dinosaurs, the weather, the continents, the clocks, the professions, the kinds of energy, the buildings, the retro things, the spacecraft, the emojis, the structures of architecture, the toys, the ways of sending a message, the computers, the kitchenware, the garden tools, the flowers, the plants, the gifts, the cells, the organs, the hospital things, the school things, the university things, the factory things, the airport things, the library things, the museum things, the hotel things, the puzzles, the mythical creatures, the element monsters, the cute monsters, the added animals, sights of nature and vehicles.</summary>
        public static IEnumerable<string> PackIds => Ids.Concat(NumberIds).Concat(LetterIds).Concat(MathIds).Concat(GeometryIds).Concat(ElementIds).Concat(PlanetIds).Concat(SignIds).Concat(ConstructionIds).Concat(SeaIds).Concat(SpaceIds).Concat(FruitIds).Concat(VegetableIds).Concat(ParkIds).Concat(FoodIds).Concat(BoatIds).Concat(AircraftIds).Concat(LandIds).Concat(InstrumentIds).Concat(SportIds).Concat(NewYearIds).Concat(HalloweenIds).Concat(ZooIds).Concat(SkyIds).Concat(RobotIds).Concat(DinosaurIds).Concat(WeatherIds).Concat(ContinentIds).Concat(ClockIds).Concat(ProfessionIds).Concat(EnergyIds).Concat(BuildingIds).Concat(RetroIds).Concat(SpacecraftIds).Concat(EmojiIds).Concat(ArchitectureIds).Concat(ToyIds).Concat(CommunicationIds).Concat(ComputerIds).Concat(KitchenIds).Concat(GardenIds).Concat(FlowerIds).Concat(PlantIds).Concat(GiftIds).Concat(CellIds).Concat(OrganIds).Concat(HospitalIds).Concat(SchoolIds).Concat(UniversityIds).Concat(FactoryIds).Concat(AirportIds).Concat(LibraryIds).Concat(MuseumIds).Concat(HotelIds).Concat(PuzzleIds).Concat(MythIds).Concat(ElementMonsterIds).Concat(CuteMonsterIds).Concat(AnimalIds).Concat(NatureIds).Concat(VehicleIds);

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
            e = ReadAnimals().Find(levelId);
            if (e != null) return (e, AnimalsFolder);
            e = ReadNature().Find(levelId);
            return e != null ? (e, NatureFolder) : (ReadCars().Find(levelId), CarsFolder);
        }

        public static byte[] Picture(LevelPackEntry entry, string folder) => File.ReadAllBytes(Path.Combine(folder, entry.Image));
    }
}
