# Temalar ve tema seçim ekranı (Görev 20)

Altmış dokuz tema var: **Animals, Nature, Cars, Letters, Fruits, Food, Numbers, Math, Geometry, Elements, Planets,
Traffic Signs, Construction, Sea Life, Space, Vegetables, Amusement Park, Boats, Aircraft, Land Vehicles, Instruments,
Sports, New Year, Halloween, Zoo, Sky, Robots, Dinosaurs, Weather, Continents, Clocks, Professions, Energy, Buildings, Retro, Spacecraft, Emojis, Architecture, Toys, Communication, Computers, Kitchenware, Garden Tools, Flowers, Plants, Gifts, Cells, Organs, Hospital, School, University, Factory, Airport, Library, Museum, Hotel, Puzzles, Mythical Creatures, Element Monsters, Cute Monsters, Valentine's Day, Birthday, Mother's Day, Father's Day, Street, Commute, UI Icons, Labels, Morning**. Geliştirme sırasında oyunda yalnızca ilk altısı var; Numbers, Math, Geometry,
Elements, Planets, Traffic Signs, Construction, Sea Life, Space, Vegetables, Amusement Park, Boats, Aircraft, Land Vehicles, Instruments, Sports, New Year, Halloween, Zoo, Sky, Robots, Dinosaurs, Weather, Continents, Clocks, Professions, Energy, Buildings, Retro, Spacecraft, Emojis, Architecture, Toys, Communication, Computers, Kitchenware, Garden Tools, Flowers, Plants, Gifts, Cells, Organs, Hospital, School, University, Factory, Airport, Library, Museum, Hotel, Puzzles, Mythical Creatures, Element Monsters, Cute Monsters, Valentine's Day, Birthday, Mother's Day, Father's Day, Street, Commute, UI Icons, Labels ve Morning rafta ([LEVEL_PACK.md §6](LEVEL_PACK.md))
ve tek komutla oyuna dönüyor. Oyuncu bir tema kartı seçiyor, sonra temanın
içindeki bölümlerden birini. Temalar yalnızca görünüşü değiştiriyor: her temanın bölümleri sıradan bölüm
dosyaları ve hepsi aynı C# `GameEngine` ile oynanıyor. Seçimler ve ilerleme Görev 19'un kayıt sistemiyle
tutuluyor ([PROGRESS.md](PROGRESS.md)).

Bütün temaların bölümleri tema tema tek sayfada: [theme-sheets/README.md](theme-sheets/README.md)
(`python3 Tools/level-art/draw_theme_sheets.py` ile yeniden çiziliyor).

## 1. Parçalar

| Katman | Sınıf | Görev |
|---|---|---|
| Veri | `Levels/themes.json` | Temaların sırası, adı, kilit kuralı (`unlockAfter`), tema içi bölüm sırası (`levels`) ve görünüşü (`visual`); bir de saklanıp oynanmayan emekli bölümler (`retired`, isteğe bağlı) |
| Gameplay (motordan bağımsız) | `ThemeSet` | `themes.json`'ı okuyor. Kullanılamayan girdileri (kimliği olmayan, iki kez geçen tema, bozuk renk, geçersiz `unlockAfter`) atlıyor ya da varsayılan değer veriyor ve `Problems`'a yazıyor; istisna fırlatmıyor |
| Gameplay | `ThemeVisual` | Görünüş: kart rengi ve gölgesi, kapak resmi (temanın bir bölümü), tahta rengi, masa tonu, kamyon varyantı |
| Gameplay | `ThemeLayout` | Temaları bölüm listesine yerleştiriyor. Geçersiz kimlikler aşağıdaki kurallarla ele alınıyor ve `Problems`'a yazılıyor |
| Gameplay | `LevelCatalog` (genişletildi) | Tema içinde sıralı kilit, tema kilidi, tema içi sonraki bölüm, gezinme ve devam etme |
| Presentation | `GameSessionDriver` (genişletildi) | `OpenTheme`, `OpenLevel`: kimlik ya da sıra numarasıyla. Bilinmeyen ya da kilitli olanı oynatmıyor, `false` döndürüyor. Başlık tema içinde sayıyor ("2/3 · Rubber Duck"). Menü açıkken oyun duraklıyor (`Paused`) |
| Presentation | `ThemeVisualApplier` | Oynanan bölümün temasına göre tahta rengini, masa tonunu ve kamyon modelini (varyant → prefab) uyguluyor. Kurallara dokunmuyor |
| UI | `ThemeMenuView` | Tema kartları ve tema içi bölüm ekranı; her açılışta katalogdan (kayıttan) yeniden kuruluyor |
| UI | `GameFlowView` (genişletildi) | Kazanma panelinde, temanın son bölümünden sonra "All themes" |
| Editor | `GameSceneBuilder` | Kütüphaneye `themes.json`'ı bağlıyor; oyun sahnesi Görev 30'dan beri Home'da açılıyor ([NAVIGATION.md](NAVIGATION.md)) |

## 2. Temalar ve bölümler

| Tema | Bölümler (oynanış sırası) | Kilit |
|---|---|---|
| Animals | Fish, Chick, Armadillo, Corgi, Frog, Axolotl, Meerkat, Chameleon, Platypus, Pelican, Puffin, Turtle, Red Panda, Rubber Duck, Lemur, Narwhal, Hummingbird, Woodpecker, Guinea Pig, Penguin, Squirrel, Toucan, Cat, Fox | Baştan açık |
| Nature | Leaf, Geyser, Glacier, Canyon, Waterfall, Iceberg, Tulip, Cave, Mushroom, Acorn, Cactus, Pinecone, Pine Tree, Cocoon, Oasis, Hot Spring, Tree Stump, Geode, Rainbow, Pebbles, Sunset, Ringed Planet, Honeycomb, Sunflower (Strawberry ve Watermelon Fruits'e, Ice Cream Food'a taşındı; Strawberry sonradan emekliye ayrıldı) | 2 Animals bölümü |
| Cars | Car, Scooter, Bus, Dune Buggy, Taxi, Snowmobile, Quad Bike, Jeep, Mail Truck, School Bus, Tractor, Tanker Truck, Double-Decker Bus, Golf Cart, Rocket, Vintage Car, Street Sweeper, Limousine, Ice Cream Truck, Fire Truck, Tow Truck, Convertible, Car Transporter, Race Car | 2 Nature bölümü |
| Letters | Letter A … Letter Z (cube-hunt'ın harf tasarımı, [LEVEL_PACK.md §3.2](LEVEL_PACK.md)) | 2 Cars bölümü |
| Fruits | Strawberry, Apple, Pomegranate, Cherry, Lemon, Grapefruit, Orange, Pear, Papaya, Banana, Raspberry, Persimmon, Peach, Dragon Fruit, Blackberry, Kiwi, Lychee, Plum, Grapes, Fig, Passion Fruit, Pineapple, Apricot, Watermelon (meyveler; Strawberry 36×36, cube-hunt'ın 29×29 Strawberry'sinin yerine; Watermelon cube-hunt'ın, Nature'dan taşındı; [LEVEL_PACK.md §3.11](LEVEL_PACK.md)) | 2 Letters bölümü |
| Food | Cookie, Donut, Cinnamon Roll, Fries, Cupcake, Onion Rings, Sandwich, Hot Dog, Cheesecake, Burger, Brownie, Milkshake, Pizza, Macaron, Muffin, Taco, Nachos, Kebab, Ice Cream, Simit, Lasagna, Pancakes, Sushi, Omelette (yemekler; Ice Cream cube-hunt'ın, Nature'dan taşındı; [LEVEL_PACK.md §3.14](LEVEL_PACK.md)) | 2 Fruits bölümü |
| Numbers | Number 0 … Number 99 (cube-hunt'ın sayı tasarımı, 10–99 aynı tarzda; [LEVEL_PACK.md §3.1](LEVEL_PACK.md)) | 2 Letters bölümü |
| Math | Plus, Minus, Therefore, Times, Plus-Minus, Divide, Not Equal, Equals, Less Than, Percent, Greater Than, Square Root, Fraction, Parentheses, Approximately Equal, Pi, Exponent, Infinity, Angle, Factorial, Sigma, Empty Set, Integral, Derivative (kara tahtada matematik işaretleri, [LEVEL_PACK.md §3.3](LEVEL_PACK.md)) | 2 Numbers bölümü |
| Geometry | Circle, Square, Semicircle, Triangle, Trapezoid, Rectangle, Parallelogram, Diamond, Cross Shape, Oval, Heptagon, Pentagon, Decagon, Heart Shape, Sphere, Hexagon, Cylinder, Cone, Octagon, Triangular Prism, Star, Torus, Cube, Pyramid (mavi teknik çizimde geometrik şekiller, [LEVEL_PACK.md §3.4](LEVEL_PACK.md)) | 2 Math bölümü |
| Elements | Hydrogen … Oganesson: periyodik tablonun 118 elementi, atom numarası sırasıyla ([LEVEL_PACK.md §3.5](LEVEL_PACK.md)) | 2 Geometry bölümü |
| Planets | Sun, Mercury, Eris, Venus, Haumea, Earth, Makemake, Moon, Charon, Callisto, Phobos, Mars, Europa, Ceres, Io, Jupiter, Titan, Triton, Saturn, Ganymede, Enceladus, Uranus, Neptune, Pluto (gece gökyüzünde Güneş Sistemi, [LEVEL_PACK.md §3.6](LEVEL_PACK.md)) | 2 Elements bölümü |
| Traffic Signs | Stop, No Vehicles, Priority Road, General Danger, Crossroads, Yield, One Way, Hospital Sign, Straight Ahead Only, T-Junction, No Entry, Dead End, Side Road, No Stopping, First Aid, Parking, No Parking, Tourist Information, Keep Right, End of Priority Road, Pedestrian Crossing, Narrow Road, Minimum Speed, Speed Limit 30, Turn Right Only, Speed Limit 50, Two-Way Traffic, Ahead or Right, Dangerous Bend, Road Narrows Right, No Left Turn, Roundabout, Crossing Countdown, Speed Bump, Give Way to Oncoming, Steep Hill, Railroad Crossing, Priority over Oncoming, Pass Either Side, No Right Turn, No U-Turn, Width Limit, Height Limit, Weight Limit, Double Bend, Bicycle Lane, No Overtaking, Motorway Start, End of Motorway, Campsite, School Crossing, Gated Crossing, Tunnel, Low-Flying Aircraft, End of Restrictions, Falling Rocks, No Motor Vehicles, No Buses, Length Limit, Axle Weight Limit, Slippery Road, Restaurant, Telephone Sign, Icy Road, Crosswind, Deer Crossing, Hotel Sign, Caravan Site, Bus Stop Sign, No Trucks, Road Works, No Handcarts, Disabled Parking, Pedestrian Path, No Horns, Traffic Lights, Repair Shop, Filling Station, Cafeteria, Tram Stop, End of Speed Limit, Opening Bridge, Tram Crossing, Snow Chains, No Pedestrian Access, No Overtaking for Trucks, Taxi Stand, No Motorcycles, Cattle Crossing, No Tractors, No Dangerous Goods, Loose Gravel, Soft Verge, No Cycling, Bridleway, Quayside, Cycle Crossing (trafik işaretleri, rafta; [LEVEL_PACK.md §3.7](LEVEL_PACK.md)) | 2 Planets bölümü |
| Construction | Dump Truck, Bulldozer, Hard Hat, Road Roller, Jackhammer, Forklift, Scissor Lift, Cement Mixer, Motor Grader, Wheel Loader, Pile Driver, Excavator, Trencher, Telehandler, Concrete Pump, Backhoe Loader, Drill Rig, Wrecking Ball, Skid Steer, Cherry Picker, Asphalt Paver, Scaffolding, Mobile Crane, Tower Crane (inşaat makineleri, rafta; [LEVEL_PACK.md §3.8](LEVEL_PACK.md)) | 2 Traffic Signs bölümü |
| Sea Life | Starfish, Jellyfish, Sea Urchin, Crab, Sea Slug, Seahorse, Clam, Pufferfish, Manatee, Octopus, Walrus, Dolphin, Sea Turtle, Anglerfish, Swordfish, Whale, Sea Otter, Sea Anemone, Shark, Hermit Crab, Stingray, Moray Eel, Lobster, Squid (deniz canlıları, rafta; [LEVEL_PACK.md §3.9](LEVEL_PACK.md)) | 2 Construction bölümü |
| Space | Shooting Star, Comet, Asteroid, Space Rocket, Black Hole, UFO, Solar Eclipse, Satellite, Nebula, Alien, Pulsar, Telescope, Supernova, Wormhole, Star Cluster, Astronaut, Space Helmet, Radio Telescope, Rover, Exoplanet, Space Shuttle, Moon Base, Space Station, Galaxy (uzay, rafta; [LEVEL_PACK.md §3.10](LEVEL_PACK.md)) | 2 Sea Life bölümü |
| Vegetables | Tomato, Carrot, Asparagus, Potato, Cabbage, Onion, Zucchini, Radish, Beetroot, Pepper, Lettuce, Cucumber, Cauliflower, Brussels Sprouts, Artichoke, Eggplant, Celery, Leek, Corn, Green Beans, Peas, Turnip, Broccoli, Pumpkin (sebzeler, rafta; [LEVEL_PACK.md §3.12](LEVEL_PACK.md)) | 2 Space bölümü |
| Amusement Park | Balloons, Log Flume, Cotton Candy, Bounce House, Popcorn, Candy Apple, Ticket, Ring Toss, Circus Tent, Mini Train, Bumper Car, Pendulum Ride, Swing Ride, Hall of Mirrors, Teacup Ride, Drop Tower, Ticket Booth, Water Slide, Pirate Ship, Hook-a-Duck, Carousel, Sky Ride, Ferris Wheel, Roller Coaster (lunapark, rafta; [LEVEL_PACK.md §3.13](LEVEL_PACK.md)) | 2 Vegetables bölümü |
| Boats | Canoe, Rowboat, Kayak, Sailboat, Rubber Dinghy, Jet Ski, Catamaran, Speedboat, Icebreaker, Fishing Boat, Lifeboat, Tugboat, Hovercraft, Aircraft Carrier, Gondola, Submarine, Houseboat, Paddle Steamer, Ferry, Viking Longship, Dragon Boat, Yacht, Cargo Ship, Cruise Ship (deniz araçları, rafta; [LEVEL_PACK.md §3.15](LEVEL_PACK.md)) | 2 Amusement Park bölümü |
| Aircraft | Paper Plane, Hot Air Balloon, Supersonic Jet, Blimp, Business Jet, Glider, Air Ambulance, Biplane, Gyrocopter, Propeller Plane, Paraglider, Seaplane, Tiltrotor, Hang Glider, Crop Duster, Helicopter, Stunt Plane, Water Bomber, Drone, Control Tower, Fighter Jet, Airport, Cargo Plane, Airliner (hava araçları, rafta; [LEVEL_PACK.md §3.16](LEVEL_PACK.md)) | 2 Boats bölümü |
| Land Vehicles | Skateboard, Bicycle, Minivan, Motorcycle, Armored Truck, Go-Kart, Unicycle, Delivery Van, Cable Car, Ambulance, Tandem Bicycle, Police Car, Snowplow, Horse Carriage, Subway Train, Camper Van, Rickshaw, Funicular, Garbage Truck, Food Truck, Freight Train, Monster Truck, Tram, Steam Train (kara araçları, rafta; [LEVEL_PACK.md §3.17](LEVEL_PACK.md)) | 2 Aircraft bölümü |
| Instruments | Music Triangle, Maracas, Harmonica, Tambourine, French Horn, Drum, Cymbals, Trumpet, Clarinet, Xylophone, Tuba, Guitar, Ukulele, Oboe, Violin, Cello, Double Bass, Bongo Drums, Saxophone, Bagpipes, Harp, Pipe Organ, Accordion, Piano (müzik aletleri, rafta; [LEVEL_PACK.md §3.18](LEVEL_PACK.md)) | 2 Land Vehicles bölümü |
| Sports | Dumbbell, Soccer Ball, Basketball, Rugby Ball, Shuttlecock, Baseball, Tennis, Ping-Pong, Table Tennis, Cricket Bat, Golf, Surfboard, Tennis Court, Bowling, Archery Target, Soccer Goal, Boxing Glove, Basketball Hoop, Hockey, Roller Skate, Soccer Field, Beach Volleyball, Swimming Pool, Ski Slope (spor aletleri ve sporlar, rafta; [LEVEL_PACK.md §3.19](LEVEL_PACK.md)) | 2 Instruments bölümü |
| New Year | Bauble, Candy Cane, Calendar Page, Gift, Hot Cocoa, Bell, Ice Skates, Santa Hat, Mistletoe, Stocking, Party Horn, Gingerbread, Ice Castle, Wreath, Snowman, Paper Lantern, Woolly Scarf, Confetti, Reindeer, Countdown Clock, Sleigh, Garland, New Year Tree, Fireworks (yılbaşı, rafta; [LEVEL_PACK.md §3.20](LEVEL_PACK.md)) | 2 Sports bölümü |
| Halloween | Candy, Ghost, Skeleton, Bat, Candy Corn, Witch Hat, Tombstone, Jack-o'-Lantern, Mummy, Spider Web, Magic Potion, Candle, Pumpkin Patch, Vampire Cape, Raven, Cauldron, Scarecrow, Monster Mask, Black Cat, Spell Book, Broomstick, Treat Bag, Owl, Haunted House (cadılar bayramı, rafta; [LEVEL_PACK.md §3.21](LEVEL_PACK.md)) | 2 New Year bölümü |
| Zoo | Flamingo, Cheetah, Panda, Tapir, Elephant, Gazelle, Hippo, Warthog, Lion, Ostrich, Monkey, Okapi, Giraffe, Komodo Dragon, Hyena, Lynx, Zebra, Pangolin, Koala, Snow Leopard, Kangaroo, Capybara, Crocodile, Tiger (hayvanat bahçesi, rafta; [LEVEL_PACK.md §3.22](LEVEL_PACK.md)) | 2 Halloween bölümü |
| Sky | Cloud, Thundercloud, Raindrop, Sunbeams, Snowflake, Rain Shower, Crescent Moon, Mackerel Sky, Lightning, Contrail, Kite, Half Moon, Birds, Moonrise, Night Sky, Umbrella, Sky Lantern, Sun Halo, Storm Front, Tornado, Weather Vane, Double Rainbow, Constellation, Aurora (gökyüzü, rafta; [LEVEL_PACK.md §3.23](LEVEL_PACK.md)) | 2 Zoo bölümü |
| Robots | Robot Head, Wheel Bot, Toy Robot, Vacuum Robot, Robot Cat, Wind-Up Robot, Drone Bot, Robot Dog, Robot Butler, Robot Arm, Delivery Bot, Spider Bot, Underwater Robot, Space Robot, Gardener Bot, Helper Bot, Robot Bird, Giant Robot, Chef Bot, Robot Band, Jetpack Bot, Robot Lab, Mech, Robot Factory (robotlar, rafta; [LEVEL_PACK.md §3.24](LEVEL_PACK.md)) | 2 Sky bölümü |
| Dinosaurs | Dinosaur Egg, Dinosaur Skull, Dinosaur Footprint, Ammonite, Dinosaur Nest, Stegosaurus, Iguanodon, Brachiosaurus, Diplodocus, Triceratops, Velociraptor, Pteranodon, Pachycephalosaurus, Parasaurolophus, Archaeopteryx, T. Rex, Plesiosaur, Spinosaurus, Ankylosaurus, Hatchling, Mosasaur, Fossil Dig, Volcano, Prehistoric Valley (dinozorlar, rafta; [LEVEL_PACK.md §3.25](LEVEL_PACK.md)) | 2 Robots bölümü |
| Weather | Sunny Day, Partly Cloudy, Overcast, Thermometer, Drizzle, Windsock, Frost, Rain Boots, Rainbow After Rain, Sleet, Thunderstorm, Rain Gauge, Weather Balloon, Hail, Dust Storm, Icicles, Windy Day, Fog, Weather Station, Hurricane, Barometer, Blizzard, Heat Wave, Weather Map (hava durumu, rafta; [LEVEL_PACK.md §3.26](LEVEL_PACK.md)) | 2 Dinosaurs bölümü |
| Continents | Australia, Pacific Ocean, Indian Ocean, Mediterranean Sea, Antarctica, Caribbean Sea, Atlantic Ocean, Madagascar, Africa, Greenland, Iceland, South America, Pacific Islands, Southern Ocean, Arctic Ocean, Europe, Scandinavia, Iberian Peninsula, Borneo, North America, Arabian Peninsula, Asia, Globe, World Map (kıtalar ve dünya haritası, rafta; [LEVEL_PACK.md §3.27](LEVEL_PACK.md)) | 2 Weather bölümü |
| Clocks | Wall Clock, Hourglass, Kitchen Timer, Alarm Clock, Candle Clock, Wristwatch, Metronome, Stopwatch, Water Clock, Digital Clock, Flip Clock, Pocket Watch, Chess Clock, Mantel Clock, Clock Radio, Sundial, Station Clock, Calendar Clock, Cuckoo Clock, Atomic Clock, Grandfather Clock, Astronomical Clock, Clock Tower, Clock Shop (saatler, rafta; [LEVEL_PACK.md §3.28](LEVEL_PACK.md)) | 2 Continents bölümü |
| Professions | Chef, Doctor, Dentist, Builder, Baker, Police Officer, Electrician, Firefighter, Plumber, Farmer, Musician, Painter, Veterinarian, Nurse, Tailor, Mail Carrier, Photographer, Lifeguard, Pilot, Carpenter, Teacher, Scientist, Gardener, Librarian (meslekler, rafta; [LEVEL_PACK.md §3.29](LEVEL_PACK.md)) | 2 Clocks bölümü |
| Energy | Battery, Solar Panel, Power Plug, Wind Turbine, Fuel Tank, Oil Pump, Electric Pylon, Charging Station, Wind Farm, Hydro Dam, Electric Meter, Nuclear Plant, Solar Farm, Generator, Power Bank, Geothermal Plant, Tidal Turbine, Transformer, Wave Energy, Coal Plant, Water Wheel, Gas Station, Biogas, Power Grid (enerji türleri, rafta; [LEVEL_PACK.md §3.30](LEVEL_PACK.md)) | 2 Professions bölümü |
| Buildings | Igloo, Tent, Bungalow, Log Cabin, Barn, Lighthouse, Apartment Block, Windmill, Clinic, Museum, Greenhouse, Skyscraper, Library, Schoolhouse, Thatched Cottage, Treehouse, Train Station, Fire Station, Castle, Workshop, Shopping Mall, Pagoda, Suspension Bridge, Stadium (binalar, rafta; [LEVEL_PACK.md §3.31](LEVEL_PACK.md)) | 2 Energy bölümü |
| Retro | Floppy Disk, Cassette Tape, Video Cassette, Lava Lamp, Beeper, Rotary Phone, Game Cartridge, Film Camera, Virtual Pet, Retro TV, Disco Ball, Joystick, Roller Disco, Pocket Calculator, Phone Booth, Typewriter, Instant Camera, Pinball Machine, Record Player, Overhead Projector, Boombox, Slide Projector, Arcade Machine, Jukebox (retro eşyalar, rafta; [LEVEL_PACK.md §3.32](LEVEL_PACK.md)) | 2 Buildings bölümü |
| Spacecraft | Capsule, Lunar Lander, Space Tug, Space Probe, Space Taxi, Solar Sail, Cargo Capsule, Escape Pod, Orbital Hotel, Mars Helicopter, Rocket Booster, Space Plane, Lunar Rover, Ground Station, Space Elevator, Space Freighter, Ion Drive Probe, Space Ark, Starfighter, Mars Base, Asteroid Miner, Comet Lander, Launch Pad, Space Dock (uzay araçları, rafta; [LEVEL_PACK.md §3.33](LEVEL_PACK.md)) | 2 Retro bölümü |
| Emojis | Unicode'un Smileys & Emotion grubunun 171 emojisinin hepsi (yüzler, kedi ve maymun yüzleri, kalpler, konuşma balonları…), People & Body grubunun orta parmak dışında 387 emojisi (eller, vücut parçaları, insanlar, meslekler, masal kişileri, sporcular, çiftler ve aileler), Animals & Nature grubunun 160 hayvan ve bitkisi, Food & Drink grubunun 131 yiyecek ve içeceği, Travel & Places grubunun 219 yer, taşıt, saat ve gök emojisi, Activities grubunun 85 kutlama, spor ve oyun emojisi, Objects grubunun 266 nesnesi ve Symbols grubunun 224 sembolünün hepsi; ayrıca eli ya da insanı olan 329 emoji beş ten renginde (zorluk sırasıyla, rafta; [LEVEL_PACK.md §3.34](LEVEL_PACK.md)) | 2 Spacecraft bölümü |
| Architecture | Obelisk, Spire, Stone Circle, Watchtower, Colonnade, Rotunda, Step Pyramid, Minaret, Triumphal Arch, Stone Bridge, Aqueduct, Stilt House, Drawbridge, Greek Temple, Castle Keep, Bell Tower, Ziggurat, Cave Dwelling, Forum Ruins, Onion Domes, Gothic Cathedral, Glass Dome, Geodesic Dome, Amphitheater (mimari yapılar, rafta; [LEVEL_PACK.md §3.35](LEVEL_PACK.md)) | 2 Emojis bölümü |
| Toys | Building Blocks, Hobby Horse, Spinning Top, Toy Duck, Toy Drum, Toy Train, Toy Sailboat, Rocking Horse, Rag Doll, Jack-in-the-Box, Marbles, Pull-Along Dog, Stacking Rings, Wind-Up Mouse, Kaleidoscope, Toy Soldier, Bouncy Ball, Shape Sorter, Toy Xylophone, Plush Bunny, Dollhouse, Pinwheel, Puzzle Cube, Sand Bucket (24 oyuncak, rafta; [LEVEL_PACK.md §3.36](LEVEL_PACK.md)) | 2 Architecture bölümü |
| Communication | Tin Can Phone, Smoke Signal, Headset, Walkie-Talkie, Signal Lamp, Payphone, Telegraph Key, Satellite Dish, Radio Tower, Talking Drum, Wi-Fi Router, Message in a Bottle, Cordless Phone, Flip Phone, Answering Machine, Webcam, Ham Radio, Carrier Pigeon, Smartwatch, Signal Flags, Switchboard, Baby Monitor, Intercom, Smartphone (24 iletişim aracı, rafta; [LEVEL_PACK.md §3.37](LEVEL_PACK.md)) | 2 Toys bölümü |
| Computers | Punch Card, USB Stick, Solid State Drive, RAM Stick, CPU Chip, VR Headset, Computer Monitor, E-Reader, Hard Drive, Server Rack, Cooling Fan, Power Supply, Graphics Tablet, Flatbed Scanner, Mechanical Keyboard, Motherboard, Computer Case, Tablet Computer, Mainframe, Graphics Card, Ethernet Cable, 3D Printer, Network Switch, All-in-One PC (24 bilgisayar ve parça, rafta; [LEVEL_PACK.md §3.38](LEVEL_PACK.md)) | 2 Communication bölümü |
| Kitchenware | Rolling Pin, Oven Mitt, Pepper Mill, Kettle, Ladle, Mortar and Pestle, Whisk, Colander, Spatula, Juicer, Stand Mixer, Frying Pan, Egg Timer, Toaster, Grater, Saucepan, French Press, Coffee Maker, Waffle Iron, Measuring Cups, Microwave, Blender, Cutting Board, Spice Rack (24 mutfak eşyası, rafta; [LEVEL_PACK.md §3.39](LEVEL_PACK.md)) | 2 Computers bölümü |
| Garden Tools | Watering Can, Dibber, Garden Spade, Trowel, Hand Fork, Pitchfork, Sprinkler, Garden Kneeler, Rake, Scythe, Hoe, Lawn Mower, Hedge Trimmer, Hedge Shears, Garden Hose, Pruning Shears, Chainsaw, Compost Bin, Pressure Sprayer, Bulb Planter, Wheelbarrow, Leaf Blower, Seed Packet, Loppers (24 bahçe aleti, rafta; [LEVEL_PACK.md §3.40](LEVEL_PACK.md)) | 2 Kitchenware bölümü |
| Flowers | Daisy, Carnation, Snowdrop, Calla Lily, Poppy, Lavender, Daffodil, Peony, Magnolia, Bluebell, Morning Glory, Water Lily, Iris, Marigold, Dandelion, Lilac, Bird of Paradise, Forget-Me-Not, Pansy, Foxglove, Dahlia, Crocus, Lupin, Orchid (24 çiçek, rafta; [LEVEL_PACK.md §3.41](LEVEL_PACK.md)) | 2 Garden Tools bölümü |
| Plants | Monstera, Aloe Vera, Bamboo, Fern, Tumbleweed, Cotton Plant, Wheat, Pitcher Plant, Oak Tree, Snake Plant, Weeping Willow, Succulent, Basil, Ivy, Jade Plant, Moss, Baobab, Papyrus, Cattail, Rosemary, Bonsai, Spider Plant, Venus Flytrap, Kelp (24 bitki, rafta; [LEVEL_PACK.md §3.42](LEVEL_PACK.md)) | 2 Flowers bölümü |
| Gifts | Gift Box, Ribbon Bow, Gift Tag, Gift Card, Greeting Card, Locket, Gift Bag, Keychain, Ring Box, Piggy Bank, Christmas Cracker, Mittens, Perfume, Music Box, Advent Calendar, Party Hat, Photo Frame, Wrapping Paper, Jewelry Box, Chocolate Box, Snow Globe, Gift Basket, Pinata, Matryoshka (24 hediye, rafta; [LEVEL_PACK.md §3.43](LEVEL_PACK.md)) | 2 Plants bölümü |
| Cells | Red Blood Cell, Muscle Cell, Fat Cell, Mitochondrion, Cell Division, Bone Cell, Diatom, Bacterium, Ciliated Cell, Chloroplast, Animal Cell, Egg Cell, Yeast Cell, Neuron, Skin Cells, Guard Cells, Platelets, Euglena, Amoeba, Plant Cell, Root Hair Cell, White Blood Cell, Paramecium, Stem Cell (24 hücre, rafta; [LEVEL_PACK.md §3.44](LEVEL_PACK.md)) | 2 Gifts bölümü |
| Organs | Heart, Oesophagus, Human Brain, Stomach, Small Intestine, Skin, Large Intestine, Gallbladder, Bladder, Inner Ear, Appendix, Spinal Cord, Lungs and Windpipe, Kidneys, Spleen, Biceps, Thyroid, Diaphragm, Voice Box, Liver, Pancreas, Molar, Human Eye, Tonsils (24 organ, rafta; [LEVEL_PACK.md §3.45](LEVEL_PACK.md)) | 2 Cells bölümü |
| Hospital | Wheelchair, Hospital Gown, Medical Gloves, Eye Chart, Walking Frame, Helipad, First Aid Kit, Medicine Bottle, Surgical Mask, Operating Lamp, Blood Bag, Reflex Hammer, Blood Pressure Cuff, Hospital Bed, Stretcher, Drip Stand, Heart Monitor, Scalpel, Plaster Cast, Arm Sling, Oxygen Tank, Defibrillator, Baby Incubator, MRI Scanner (24 hastane eşyası, rafta; [LEVEL_PACK.md §3.46](LEVEL_PACK.md)) | 2 Organs bölümü |
| School | Ruler, Protractor, Set Square, Glue Stick, Gold Star, Chalkboard, School Bell, Eraser, Lunch Box, Water Bottle, Ring Binder, Stapler, Hopscotch, Beaker, School Desk, Pencil Case, Pencil Sharpener, Locker, Exercise Book, Paint Palette, Easel, Bookcase, Report Card, Flagpole (24 okul eşyası, rafta; [LEVEL_PACK.md §3.47](LEVEL_PACK.md)) | 2 Hospital bölümü |
| University | Thesis, Graduation Gown, Laurel Wreath, Diploma, Lecture Hall, Erlenmeyer Flask, Bike Rack, University Crest, Campus Gate, College Pennant, Pipette, Lanyard, Lectern, Dormitory, Bunsen Burner, Student ID Card, Molecule Model, Projector Screen, Desk Lamp, Scientific Calculator, Whiteboard, Campus Map, Periodic Table, Noticeboard (24 üniversite şeyi, rafta; [LEVEL_PACK.md §3.48](LEVEL_PACK.md)) | 2 School bölümü |
| Factory | Conveyor Belt, Pallet Jack, Oil Can, Cardboard Box, Welding Mask, Steel Coil, Ear Defenders, Bottling Line, Smokestack, Pulley, Lathe, Drill Press, Anvil, Cooling Tower, Pressure Gauge, Control Panel, Time Clock, Overhead Crane, Crucible, Storage Tank, Shipping Container, Loading Dock, Sewing Machine, Pipe Valve (24 fabrika şeyi, rafta; [LEVEL_PACK.md §3.49](LEVEL_PACK.md)) | 2 University bölümü |
| Airport | Marshalling Wands, Runway, Neck Pillow, Luggage Tag, Boarding Pass, Passport, Radar Screen, Boarding Stairs, Airplane Window, Departure Board, Pushback Tug, X-Ray Scanner, Metal Detector, Jet Bridge, Baggage Tractor, Luggage Trolley, Check-in Desk, Hangar, Jet Engine, Seat Belt Sign, Drinks Trolley, In-Flight Meal, Oxygen Mask, Life Vest (24 havaalanı şeyi, rafta; [LEVEL_PACK.md §3.50](LEVEL_PACK.md)) | 2 Factory bölümü |
| Library | Library Card, Atlas, Date Stamp, Reading Chair, Study Carrel, Quiet Sign, Bookworm, Bean Bag, Card Catalog, Bookshelf, Bookends, Book Drop, Quill and Inkwell, Book Cart, Dictionary, Comic Book, Circulation Desk, Barcode Scanner, Magazine Rack, Microfilm Reader, Pop-Up Book, Rare Book, Illuminated Manuscript, Self-Checkout (24 kütüphane şeyi, rafta; [LEVEL_PACK.md §3.51](LEVEL_PACK.md)) | 2 Airport bölümü |
| Museum | Cuneiform Tablet, Armillary Sphere, Velvet Rope, Suit of Armor, Sarcophagus, Audio Guide, Hanging Mobile, Tapestry, Cave Painting, Ionic Column, Scarab Amulet, Hieroglyphs, Trilobite, Astrolabe, Foucault Pendulum, Spinning Wheel, Mosaic, Meteorite, Insect Collection, Weaving Loom, Sextant, Tesla Coil, Gallery Bench, Gramophone (24 müze şeyi, rafta; [LEVEL_PACK.md §3.52](LEVEL_PACK.md)) | 2 Library bölümü |
| Hotel | Room Number, Revolving Door, Bathrobe, Slippers, Rolled Towels, Sun Lounger, Pillow Mint, Room Service Tray, Hair Dryer, Ironing Board, Chandelier, Clothes Hanger, Hot Tub, Key Card Lock, Do Not Disturb Sign, Key Rack, Minibar, Toiletries, Ice Bucket, Room Safe, Luggage Rack, Nightstand, Chafing Dish, Trouser Press (24 otel şeyi, rafta; [LEVEL_PACK.md §3.53](LEVEL_PACK.md)) | 2 Museum bölümü |
| Puzzles | Crossword, Nonogram, Matchstick Puzzle, Coin Triangle, Bridges Puzzle, Sudoku, Maze, Sliding Tile Puzzle, Pentomino, Peg Solitaire, Wire Puzzle, Burr Puzzle, Jigsaw Box, Pipe Puzzle, Secret Box, Riddle Scroll, Knight's Tour, Tangram, Tower of Hanoi, Word Search, Connect the Dots, Spot the Difference, Water Sort Puzzle, Number Pyramid (24 bulmaca, rafta; [LEVEL_PACK.md §3.54](LEVEL_PACK.md)) | 2 Hotel bölümü |
| Mythical Creatures | Hydra, Basilisk, Pegasus, Centaur, Cerberus, Yeti, Kitsune, Kraken, Roc, Golem, Griffin, Minotaur, Sea Serpent, Cyclops, Medusa, Sphinx, Chimera, Harpy, Shahmaran, Qilin, Baku, Kappa, Satyr, Werewolf (24 mitolojik yaratık, rafta; [LEVEL_PACK.md §3.55](LEVEL_PACK.md)) | 2 Puzzles bölümü |
| Element Monsters | Lava Crab, Wave Ray, Cloud Whale, Spark Orb, Lightning Lizard, Snowflake Sprite, Ember Imp, Flame Moth, Magma Snail, Bubble Jelly, Gale Hawk, Clam Guard, Pebble Beetle, Fountain Seal, Mud Hippo, Crystal Hedgehog, Stone Owl, Whirlwind Spirit, Dandelion Puff, Glacier Walrus, Volt Eel, Zap Firefly, Frost Yak, Icicle Bat (24 element canavarı, rafta; [LEVEL_PACK.md §3.56](LEVEL_PACK.md)) | 2 Mythical Creatures bölümü |
| Cute Monsters | Fuzzy Monster, Lanky Monster, Buck-Toothed Monster, Three-Eyed Monster, Little Horned Monster, Striped Monster, Polka-Dot Monster, Noodle-Armed Monster, Pom-Pom Monster, Tiny-Winged Monster, Sock Monster, Puddle Monster, Grumpy Monster, Sleepy Monster, Bubblegum Monster, Shy Monster, Spiky Monster, Gumdrop Monster, Antenna Monster, Under-the-Bed Monster, Closet Monster, Heart-Hugging Monster, Flower-Crown Monster, Patchwork Monster (24 sevimli canavar, rafta; [LEVEL_PACK.md §3.57](LEVEL_PACK.md)) | 2 Element Monsters bölümü |
| Valentine's Day | Cupid's Arrow, Red Rose in a Vase, Love Potion, Valentine Teddy, Heart Cake, Toast for Two, Swan Couple, Penguin Couple, Heart Lollipop, Tandem Ride, Heart Balloons, Bouquet of Roses, Valentine Mailbox, Two Lovebirds, February Fourteenth, Shared Umbrella, Heart Locket, Carved Heart Tree, Candlelight Dinner, Heart Latte, Candy Hearts, Love Lock, Dipped Strawberries, Tunnel of Love (Sevgililer Günü'nden 24 bölüm, rafta; [LEVEL_PACK.md §3.58](LEVEL_PACK.md)) | 2 Cute Monsters bölümü |
| Birthday | Three-Tier Birthday Cake, Musical Chairs, Balloon Dog, Stack of Presents, Birthday Train, Kitten and Cupcake, Birthday Sundae, Bunch of Party Balloons, Make a Wish, Puppy in a Party Hat, Surprise in the Box, Slice of Birthday Cake, Rabbit in the Hat, Party Clown, Party Punch Bowl, Party Bunting, Birthday Card, Party Invitation, Birthday Badge, Paper Party Crown, Number Ten Balloons, Cake Pops, Jar of Party Sweets, Pin the Tail (doğum günü partisinden 24 bölüm, rafta; [LEVEL_PACK.md §3.59](LEVEL_PACK.md)) | 2 Valentine's Day bölümü |
| Mother's Day | Mother Duck and Ducklings, Walking Hand in Hand, Pram in the Park, Cat and Her Kittens, Crib Under a Mobile, Cake for Mom, Mom's Morning Mug, Mother Hen and Chicks, Tea for Mom and Me, Breakfast in Bed, Feeding the Nestlings, Macaroni Necklace, Elephant and Her Calf, Mother Bear and Cub, Mom's Pocket Apron, Knitting Basket, Kangaroo and Joey, Carnations in Paper, Handprint Flowers, Crayon Card for Mom, Bedtime Story, Drawing on the Fridge, Second Sunday of May, Grandma's Rocking Chair (anneler gününden 24 bölüm, rafta; [LEVEL_PACK.md §3.60](LEVEL_PACK.md)) | 2 Birthday bölümü |
| Father's Day | Penguin Father and Chick, Little Hand, Big Hand, Backyard Barbecue, Building a Tree House, Game of Catch, Lion and His Cub, Mustache Mug, Camping with Dad, Dad's Evening Paper, Pancake Stack for Dad, Wolf and Pup at Moonrise, Washing Dad's Car, Dad's Shaving Shelf, Fishing with Dad, Watch in a Gift Box, Shirt and Tie Card, Flying a Kite with Dad, Seahorse Father and Babies, First Bike Ride, Big Boots, Little Boots, Ride on Dad's Shoulders, Third Sunday of June, Golden Cup for Dad, Dad's Workbench (babalar gününden 24 bölüm, rafta; [LEVEL_PACK.md §3.61](LEVEL_PACK.md)) | 2 Mother's Day bölümü |
| Street | Sidewalk, Grit Bin, Bollard, Street Lamp, Planter Barrier, Recycling Bin, Street Name Sign, Model Bridge and Center Load, Dog Waste Bin, Cat Shelter, Fire Hydrant, Traffic Camera, Signpost, Storm Drain, Manhole Cover, Advertising Column, Pedestrian Light, Street Cabinet, Utility Pole, Newsstand, Parking Meter, Convex Mirror, Vending Machine, Billboard (sokaktan 24 bölüm, rafta; [LEVEL_PACK.md §3.62](LEVEL_PACK.md)) | 2 Father's Day bölümü |
| Commute | Passing the Fare, Stop Request Button, Bus Host Service, Sleeping Passenger, Emergency Hammer, Transit Card, Hand Strap, Transit Token, Tactile Paving, Metro Map, Bus Luggage Hold, Timetable, Pier, Turnstile, Escalator, Standing Passengers, Priority Seat, Train Platform, Bike Share Dock, Route Number Sign, Emergency Brake Handle, Door Open Button, Platform Screen Door, Card Top-Up Machine (toplu taşımadan 24 bölüm, rafta; [LEVEL_PACK.md §3.63](LEVEL_PACK.md)) | 2 Street bölümü |
| UI Icons | Fullscreen, Upload, Hotspot, Dark Mode, Undo, Screen Rotation, Download, Copy, Share, Loading Spinner, Redo, Cursor, Paste, QR Code, Hamburger Menu, NFC, Charging, Toggle Switch, Bluetooth, Cloud Sync, Screenshot, Screen Record, Face Recognition, Power Button (bir ekranın 24 ikonu, rafta; [LEVEL_PACK.md §3.64](LEVEL_PACK.md)) | 2 Commute bölümü |
| Labels | Expiry Date, Dishwasher Safe, Organic Badge, Keep Out of the Sun, Green Dot, Gluten Free, Health Hazard, This Side Up, Explosive, Flammable, Food Safe, Stacking Limit, Energy Label, Vegan Badge, Freezer Safe, Fragile, Battery Disposal, Lactose Free, Gas Under Pressure, Corrosive, Environmental Hazard, Keep Dry, Period After Opening, Electronic Waste (kutuların, gıdaların ve şişelerin 24 etiketi, rafta; [LEVEL_PACK.md §3.65](LEVEL_PACK.md)) | 2 UI Icons bölümü |
| Morning | Buttoning a Shirt, Push-Ups, Shoehorn, Bed Hair, Feeding the Birds, Combing Hair, Bread on the Door, Getting Dressed, Finding the Slippers, School Drop-Off, Feeding the Cat, Contact Lenses, Airing the Room, Opening the Curtains, Snooze Button, Face Washing, Searching for the Card, Unplugging the Phone, Waiting for the Shuttle, Fogged Mirror, Morning Stretch, Making Breakfast, Checking the Weather, Waking Up (bir sabahın 24 anı, rafta; [LEVEL_PACK.md §3.66](LEVEL_PACK.md)) | 2 Labels bölümü |

Görev 60'tan beri Animals, Nature, Cars, Letters ve Fruits'in sonunda on ikişer mekanikli bölüm daha var; liste ve ölçümler
[CONTENT_REPORT.md](CONTENT_REPORT.md)'de. Bu bölümlerin beş zorluğu yoktur, menüde doğrudan açılırlar.

Görev 22'nin başlangıç paketi her temaya beş bölüm ekledi ve bölümleri zorluk sırasına yerleştirdi
([LEVEL_PACK.md](LEVEL_PACK.md)).

Her bölüm beş zorlukta oynanıyor (Very Easy, Easy, Medium, Hard, Extreme); bir zorluk alttakini kazanınca, sonraki
bölüm Very Easy'yi kazanınca açılıyor ([DIFFICULTY.md](DIFFICULTY.md)).

- **Bölüm sırası:** Her temanın ilk bölümü Easy. Tema içinde bölümler kolaydan zora sıralı.
- **Yeni 9 bölüm:** Fish, Car, Bus, A/B/C ve 1/2/3 bu görevde çizildi (Bus sonradan 48×30'luk, daha ayrıntılı bir
  resimle yeniden çizildi; yayın kilidindeki girdisi bilerek güncellendi). Tepsileri mevcut C# üreticisiyle
  (`LevelBaker`) önceden üretildi ve çözülebilir oldukları doğrulandı. Bölüm dosyaları `level-11` … `level-19`,
  temalarını kendi dosyalarında yazıyorlar.
- **cube-hunt'tan gelen 10 bölüm:** Dosyaları TypeScript'in yazdığı gibi bayt bayt aynı kalıyor (golden manifest);
  `themeId` alanları `"default"`. Hangi temada oldukları yalnızca `themes.json`'da yazıyor.
- **Yayın kilidi:** Yeni 9 bölüm yayın kilidine sona eklendi; eski 10 girdi değişmedi ([PROGRESS.md §2](PROGRESS.md)).

## 3. Kilit kuralları

- Bir bölüm, temasında kendinden önceki bölüm tamamlanınca açılıyor; temanın ilk bölümü tema açılınca açılıyor.
- Bir tema, kendinden önceki tema açıksa ve o temadan `unlockAfter` kadar bölüm tamamlanmışsa açılıyor. Önceki
  temada daha az bölüm varsa hepsi yeterli. İlk tema baştan açık.
- Tamamlanmış bölüm ve içinde tamamlanmış bölüm olan tema her zaman açık. Görev 19'dan kalma bir kayıt da böylece
  geçerli kalıyor.
- **Temanın son bölümünü kazanınca:** Kazanma panelinde "All themes" çıkıyor. Seçili bölüm, oynanacak ilk bölüm
  oluyor (çoğu zaman yeni açılan temada).
- **Unlock All Levels:** Test ve tasarım için her temayı ve her bölümü açıyor; kaydedilmiyor.

## 4. Geçersiz kimlikler

| Durum | Ne oluyor |
|---|---|
| Bir tema var olmayan bir bölümü listeliyor | Kimlik atlanıyor, sorun yazılıyor |
| Bir bölüm iki temada listeleniyor | İlk temada kalıyor |
| Bir bölümün dosyası başka bir tema yazıyor | `themes.json`'daki liste geçerli (`"default"` "tema belirtilmemiş" demek) |
| Hiçbir temanın listelemediği bölüm | Dosyasında yazan temanın sonuna ekleniyor. O tema yoksa dışarıda kalıyor ve hiç oynanamıyor; Unlock All ile bile |
| Emekli bölüm (`themes.json`'daki `retired` listesi) | Bilerek dışarıda: dosyası, kilit girdisi ve zorlukları duruyor ama hiç oynanmıyor, Unlock All ile bile. Sorun sayılmıyor; bir tema onu listelerse orada oynanıyor ve sorun yazılıyor, olmayan bir kimlik de sorun. Şu an tek emekli cube-hunt'ın 29×29 Strawberry'si ([LEVEL_PACK.md §3.11.1](LEVEL_PACK.md)) |
| Bölümü olmayan tema | Kartta "Coming soon" yazıyor, açılmıyor |
| `OpenLevel("ghost")`, `OpenTheme("space")`, sınır dışı sıra numarası | `false` dönüyor, Console'a uyarı düşüyor, hiçbir şey değişmiyor |
| Kilitli bölüm ya da tema (kod veya dokunuşla) | Açılmıyor |
| Kayıtta artık olmayan seçili bölüm ya da tamamlanan bölümler | Kayıt okunuyor. Bilinmeyen kimlikler saklanıyor; oyun oynanacak ilk bölümde açılıyor |
| `themes.json` okunamıyor | Temasız devam ediliyor (Görev 19'daki tek liste), Console'a uyarı düşüyor, menü açılmıyor |

`ThemeTests`, sevk edilen `themes.json` ile bölümlerin hiçbir sorun üretmediğini denetliyor.

## 5. Görünüş ve oynanış ayrı

- **Görünüş:** `ThemeVisual` yalnızca renkleri ve modeli tutuyor. Kapak resmi temanın bir bölümünün resmi; tema
  kartları ve bölüm kutuları resimleri küp başına bir piksel olarak gösteriyor.
- **Tahta ve masa:** Tahta rengi ve masa tonu her bölüm başında `ThemeVisualApplier` ile uygulanıyor.
- **Kamyon varyantı:** Her tema `visual.truckVariant` ile bir kamyon varyantı adlandırabiliyor. Varyantın prefab'ı
  `ThemeVisualApplier`'da tanımlanıyor; bilinmeyen varyant standart kamyon oluyor. Sevk edilen temaların hepsi
  `"standard"` kullanıyor.
- **Palet varyantı:** Temanın kendi renkleri `cardColor`, `cardShade`, `boardColor` ve `tableTint`. Bölüm
  resimlerinin renkleri bölüm dosyasında kalıyor, oynanışı etkilemiyor.
- **Ortam (Görev 39, şema 2):**
  - Tema, `visual.environment` ile çevresindeki 3D ortamı adlandırabiliyor: zemin, ışık, dekor ve ortam parçacığı
    ([ENVIRONMENTS.md](ENVIRONMENTS.md)).
  - Animals `wild`, Nature `garden`, Cars `town`, Letters `desk`, Fruits `orchard`, Food `picnic` kullanıyor; raftaki 56 temanın her birinin
    kendi ortamı var. Alanı olmayan tema düz masayı gösteriyor.
  - Bu alanla `schemaVersion` 2 oldu. Şema 1 dosyalar aynen okunuyor; geçersiz bir ortam id'si raporlanıyor ve masa
    kullanılıyor.
- **Oynanış:** Tema motoru değiştirmiyor; her bölüm `LevelDefinition.CreateGame()` ile aynı `GameEngine`'i kuruyor.

## 6. Ekranlar

- **Açılış (oyun sahnesi):** Tema kartları açılıyor. Her kartta şunlar var:
  - kapak resmi,
  - ad,
  - "1/3 levels" ilerlemesi ve çubuğu.

  Kilitli kartta kilit simgesi ve "Win 2 more Animals levels" ipucu görünüyor.
- **Tema içi ekran:** 3 sütunlu ızgara. Her kutuda resim ve numara var. Tamamlanan bölümde yeşil tik var, kilitli
  bölümde kilit simgesi. ‹ ile temalara dönülüyor.
- **Bölüm seçince:** Bölüm başlangıç ekranında açılıyor, menü kapanıyor.
- **Alt çubuk:** "Themes" düğmesi menüyü açıyor. Oyun sürüyorsa × ile oyuna dönülüyor. Menü açıkken oyun duraklıyor.
- **Home (Görev 30):** Tema kartlarında ‹ Home'a götürüyor, ayarlar düğmesi sağa (× 'in soluna) kayıyor. Ayrıntılar
  [NAVIGATION.md](NAVIGATION.md).

## 7. Testler

| Test | Nerede | Ne sınar |
|---|---|---|
| `ThemeTests` (10) | EditMode + `dotnet test` | **Sevk edilen temalar:** dokuz tema sırasıyla; her bölüm tek temada; her temada en az 3 bölüm; ilk bölümler Easy; kapak temanın resmi; `themes.json` ve bölümler sorun üretmiyor. Her tema aynı `GameEngine` ile oynanıyor. **Kilit:** yeni oyuncu Fish'te başlıyor; Animals'tan 2 bölüm Nature'ı açıyor; tema içinde sıralı; son bölümden sonra oynanacak ilk bölüme geçiliyor. Üst çubuk tema içinde kalıyor. Görev 19 kaydı temalarla okunuyor. **Geçersiz kimlikler:** her durum (yukarıdaki tablo) istisnasız ele alınıyor; okunamayan ve bozuk girdili `themes.json` |
| `PublishedLevelsTests`, `LevelRepositoryTests`, golden testler (değişti) | EditMode + `dotnet test` | 19 bölüm; TS eşdeğerlik ve golden testleri cube-hunt'ın 10 bölümünde (`CubeHuntLevels`), kural ve görsel testleri 19 bölümün hepsinde |
| `ThemeMenuSceneTests` (5) | **PlayMode** | **Kabul:** Her kart, bölüm kutusu ve düğme gerçek bir dokunuşla (EventSystem raycast) kendi düğmesine ulaşıyor; menü açıkken alttaki oyun dokunuş almıyor. Menüde 5 kart, kilitler, ipuçları, kapaklar. Kilitli tema ve bölüm açılmıyor. Fish menüden seçilip oynanıyor ve seçim kaydediliyor. Kazanınca menü 1/3 gösteriyor, bölüm işaretli. Oyun yeniden açılınca kayıt ve menü aynı. Letter C kazanılınca "All themes" menüyü açıyor ve Numbers açılmış. Geçersiz ve kilitli kimlikler reddediliyor; kayıtta bilinmeyen kimlikler sorun çıkarmıyor; bozuk `themes.json`'la oyun temasız oynanıyor. Sahne temanın tahta rengini, masa tonunu ve kamyon varyantını alıyor; tema dışı bölüm varsayılan görünüşte |
| `GameFlowSceneTests`, `ProgressSceneTests` (değişti) | **PlayMode** | Temalarla: başlıklar tema içinde ("1/7 · Strawberry", "2/3 · Rubber Duck"); yeni oyuncu Fish'te başlıyor |

## 8. Elle doğrulama

1. **CubeHaul ▸ Setup ▸ Create Game Scene** → **Rebuild**. Bu adım kütüphaneye `themes.json`'ı ve sahneye menüyü
   ekliyor. `GameScene.unity` ve `LevelLibrary.asset`'i commit edin.
2. **CubeHaul ▸ Progress ▸ Reset Saved Progress**, sonra Play:
   - Tema kartları açılmalı; yalnızca Animals açık olmalı.
   - Animals → Fish seçilince bölüm başlangıç ekranında açılmalı.
3. Fish'i kazanın, alt çubuktan **Themes**'e basın: Animals kartında "1/3 levels" görünmeli.
