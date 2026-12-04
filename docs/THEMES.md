# Temalar ve tema seçim ekranı (Görev 20)

Kırk altı tema var: **Animals, Nature, Cars, Letters, Fruits, Food, Numbers, Math, Geometry, Elements, Planets,
Traffic Signs, Construction, Sea Life, Space, Vegetables, Amusement Park, Boats, Aircraft, Land Vehicles, Instruments,
Sports, New Year, Halloween, Zoo, Sky, Robots, Dinosaurs, Weather, Continents, Clocks, Professions, Energy, Buildings, Retro, Spacecraft, Emojis, Architecture, Toys, Communication, Computers, Kitchenware, Garden Tools, Flowers, Plants, Gifts**. Geliştirme sırasında oyunda yalnızca ilk altısı var; Numbers, Math, Geometry,
Elements, Planets, Traffic Signs, Construction, Sea Life, Space, Vegetables, Amusement Park, Boats, Aircraft, Land Vehicles, Instruments, Sports, New Year, Halloween, Zoo, Sky, Robots, Dinosaurs, Weather, Continents, Clocks, Professions, Energy, Buildings, Retro, Spacecraft, Emojis, Architecture, Toys, Communication, Computers, Kitchenware, Garden Tools, Flowers, Plants ve Gifts rafta ([LEVEL_PACK.md §6](LEVEL_PACK.md))
ve tek komutla oyuna dönüyor. Oyuncu bir tema kartı seçiyor, sonra temanın
içindeki bölümlerden birini. Temalar yalnızca görünüşü değiştiriyor: her temanın bölümleri sıradan bölüm
dosyaları ve hepsi aynı C# `GameEngine` ile oynanıyor. Seçimler ve ilerleme Görev 19'un kayıt sistemiyle
tutuluyor ([PROGRESS.md](PROGRESS.md)).

Bütün temaların bölümleri tema tema tek sayfada: [theme-sheets/README.md](theme-sheets/README.md)
(`python3 Tools/level-art/draw_theme_sheets.py` ile yeniden çiziliyor).

## 1. Parçalar

| Katman | Sınıf | Görev |
|---|---|---|
| Veri | `Levels/themes.json` | Temaların sırası, adı, kilit kuralı (`unlockAfter`), tema içi bölüm sırası (`levels`) ve görünüşü (`visual`) |
| Gameplay (motordan bağımsız) | `ThemeSet` | `themes.json`'ı okuyor. Kullanılamayan girdileri (kimliği olmayan, iki kez geçen tema, bozuk renk, geçersiz `unlockAfter`) atlıyor ya da varsayılan değer veriyor ve `Problems`'a yazıyor; istisna fırlatmıyor |
| Gameplay | `ThemeVisual` | Görünüş: kart rengi ve gölgesi, kapak resmi (temanın bir bölümü), tahta rengi, masa tonu, kamyon varyantı |
| Gameplay | `ThemeLayout` | Temaları bölüm listesine yerleştiriyor. Geçersiz kimlikler aşağıdaki kurallarla ele alınıyor ve `Problems`'a yazılıyor |
| Gameplay | `LevelCatalog` (genişletildi) | Tema içinde sıralı kilit, tema kilidi, tema içi sonraki bölüm, gezinme ve devam etme |
| Presentation | `GameSessionDriver` (genişletildi) | `OpenTheme`, `OpenLevel`: kimlik ya da sıra numarasıyla. Bilinmeyen ya da kilitli olanı oynatmıyor, `false` döndürüyor. Başlık tema içinde sayıyor ("2/3 · Rubber Duck"). Menü açıkken oyun duraklıyor (`Paused`) |
| Presentation | `ThemeVisualApplier` | Oynanan bölümün temasına göre tahta rengini, masa tonunu ve kamyon modelini (varyant → prefab) uyguluyor. Kurallara dokunmuyor |
| UI | `ThemeMenuView` | Tema kartları ve tema içi bölüm ekranı; her açılışta katalogdan (kayıttan) yeniden kuruluyor |
| UI | `GameFlowView` (genişletildi) | Kazanma panelinde, temanın son bölümünden sonra "All themes" |
| Editor | `GameSceneBuilder` | Kütüphaneye `themes.json`'ı bağlıyor; oyun sahnesinde menü açılışta gösteriliyor |

## 2. Temalar ve bölümler

| Tema | Bölümler (oynanış sırası) | Kilit |
|---|---|---|
| Animals | Fish, Chick, Armadillo, Corgi, Frog, Axolotl, Meerkat, Chameleon, Platypus, Pelican, Puffin, Turtle, Red Panda, Rubber Duck, Lemur, Narwhal, Hummingbird, Woodpecker, Guinea Pig, Penguin, Squirrel, Toucan, Cat, Fox | Baştan açık |
| Nature | Leaf, Geyser, Glacier, Canyon, Waterfall, Iceberg, Tulip, Cave, Mushroom, Acorn, Cactus, Pinecone, Pine Tree, Cocoon, Oasis, Hot Spring, Tree Stump, Geode, Rainbow, Pebbles, Sunset, Ringed Planet, Honeycomb, Sunflower (Strawberry ve Watermelon Fruits'e, Ice Cream Food'a taşındı) | 2 Animals bölümü |
| Cars | Car, Scooter, Bus, Dune Buggy, Taxi, Snowmobile, Quad Bike, Jeep, Mail Truck, School Bus, Tractor, Tanker Truck, Double-Decker Bus, Golf Cart, Rocket, Vintage Car, Street Sweeper, Limousine, Ice Cream Truck, Fire Truck, Tow Truck, Convertible, Car Transporter, Race Car | 2 Nature bölümü |
| Letters | Letter A … Letter Z (cube-hunt'ın harf tasarımı, [LEVEL_PACK.md §3.2](LEVEL_PACK.md)) | 2 Cars bölümü |
| Fruits | Strawberry, Apple, Pomegranate, Cherry, Lemon, Grapefruit, Orange, Pear, Papaya, Banana, Raspberry, Persimmon, Peach, Dragon Fruit, Blackberry, Kiwi, Lychee, Plum, Grapes, Fig, Passion Fruit, Pineapple, Apricot, Watermelon (meyveler; Strawberry ve Watermelon cube-hunt'ın, Nature'dan taşındı; [LEVEL_PACK.md §3.11](LEVEL_PACK.md)) | 2 Letters bölümü |
| Food | Cookie, Donut, Cinnamon Roll, Fries, Cupcake, Onion Rings, Sandwich, Hot Dog, Cheesecake, Burger, Brownie, Milkshake, Pizza, Macaron, Muffin, Taco, Nachos, Kebab, Ice Cream, Simit, Lasagna, Pancakes, Sushi, Omelette (yemekler; Ice Cream cube-hunt'ın, Nature'dan taşındı; [LEVEL_PACK.md §3.14](LEVEL_PACK.md)) | 2 Fruits bölümü |
| Numbers | Number 0 … Number 99 (cube-hunt'ın sayı tasarımı, 10–99 aynı tarzda; [LEVEL_PACK.md §3.1](LEVEL_PACK.md)) | 2 Letters bölümü |
| Math | Plus, Minus, Times, Divide, Equals, Percent, Square Root, Pi, Infinity, Sigma, Integral, Derivative (kara tahtada matematik işaretleri, [LEVEL_PACK.md §3.3](LEVEL_PACK.md)) | 2 Numbers bölümü |
| Geometry | Circle, Square, Triangle, Rectangle, Diamond, Oval, Pentagon, Hexagon, Octagon, Star, Cube, Pyramid (mavi teknik çizimde geometrik şekiller, [LEVEL_PACK.md §3.4](LEVEL_PACK.md)) | 2 Math bölümü |
| Elements | Hydrogen … Oganesson: periyodik tablonun 118 elementi, atom numarası sırasıyla ([LEVEL_PACK.md §3.5](LEVEL_PACK.md)) | 2 Geometry bölümü |
| Planets | Sun, Mercury, Venus, Earth, Moon, Mars, Jupiter, Saturn, Uranus, Neptune, Pluto (gece gökyüzünde Güneş Sistemi, [LEVEL_PACK.md §3.6](LEVEL_PACK.md)) | 2 Elements bölümü |
| Traffic Signs | Stop, Yield, No Entry, Parking, Pedestrian Crossing, Speed Limit 50, No Left Turn, No U-Turn, School Crossing, Slippery Road, Road Works, Traffic Lights (trafik işaretleri, rafta; [LEVEL_PACK.md §3.7](LEVEL_PACK.md)) | 2 Planets bölümü |
| Construction | Dump Truck, Bulldozer, Road Roller, Forklift, Cement Mixer, Wheel Loader, Excavator, Backhoe Loader, Skid Steer, Asphalt Paver, Mobile Crane, Tower Crane (inşaat makineleri, rafta; [LEVEL_PACK.md §3.8](LEVEL_PACK.md)) | 2 Traffic Signs bölümü |
| Sea Life | Starfish, Jellyfish, Crab, Seahorse, Pufferfish, Octopus, Dolphin, Whale, Shark, Stingray, Lobster, Squid (deniz canlıları, rafta; [LEVEL_PACK.md §3.9](LEVEL_PACK.md)) | 2 Construction bölümü |
| Space | Shooting Star, Comet, Space Rocket, UFO, Satellite, Alien, Telescope, Astronaut, Rover, Space Shuttle, Space Station, Galaxy (uzay, rafta; [LEVEL_PACK.md §3.10](LEVEL_PACK.md)) | 2 Sea Life bölümü |
| Vegetables | Tomato, Carrot, Potato, Onion, Radish, Pepper, Cucumber, Eggplant, Corn, Peas, Broccoli, Pumpkin (sebzeler, rafta; [LEVEL_PACK.md §3.12](LEVEL_PACK.md)) | 2 Space bölümü |
| Amusement Park | Balloons, Cotton Candy, Popcorn, Ticket, Circus Tent, Bumper Car, Swing Ride, Drop Tower, Pirate Ship, Carousel, Ferris Wheel, Roller Coaster (lunapark, rafta; [LEVEL_PACK.md §3.13](LEVEL_PACK.md)) | 2 Vegetables bölümü |
| Boats | Canoe, Rowboat, Sailboat, Jet Ski, Speedboat, Fishing Boat, Tugboat, Submarine, Ferry, Yacht, Cargo Ship, Cruise Ship (deniz araçları, rafta; [LEVEL_PACK.md §3.15](LEVEL_PACK.md)) | 2 Amusement Park bölümü |
| Aircraft | Paper Plane, Hot Air Balloon, Blimp, Glider, Biplane, Propeller Plane, Seaplane, Helicopter, Drone, Fighter Jet, Cargo Plane, Airliner (hava araçları, rafta; [LEVEL_PACK.md §3.16](LEVEL_PACK.md)) | 2 Boats bölümü |
| Land Vehicles | Skateboard, Bicycle, Motorcycle, Go-Kart, Delivery Van, Ambulance, Police Car, Camper Van, Garbage Truck, Monster Truck, Tram, Steam Train (kara araçları, rafta; [LEVEL_PACK.md §3.17](LEVEL_PACK.md)) | 2 Aircraft bölümü |
| Instruments | Music Triangle, Maracas, Tambourine, Drum, Trumpet, Xylophone, Guitar, Violin, Saxophone, Harp, Accordion, Piano (müzik aletleri, rafta; [LEVEL_PACK.md §3.18](LEVEL_PACK.md)) | 2 Land Vehicles bölümü |
| Sports | Dumbbell, Soccer Ball, Basketball, Shuttlecock, Baseball, Tennis, Ping-Pong, Table Tennis, Golf, Tennis Court, Bowling, Soccer Goal, Boxing Glove, Basketball Hoop, Hockey, Roller Skate, Soccer Field, Beach Volleyball, Swimming Pool, Ski Slope (spor aletleri ve sporlar, rafta; [LEVEL_PACK.md §3.19](LEVEL_PACK.md)) | 2 Instruments bölümü |
| New Year | Bauble, Candy Cane, Gift, Bell, Santa Hat, Stocking, Gingerbread, Snowman, Reindeer, Sleigh, New Year Tree, Fireworks (yılbaşı, rafta; [LEVEL_PACK.md §3.20](LEVEL_PACK.md)) | 2 Sports bölümü |
| Halloween | Candy, Ghost, Bat, Witch Hat, Jack-o'-Lantern, Spider Web, Candle, Cauldron, Black Cat, Broomstick, Owl, Haunted House (cadılar bayramı, rafta; [LEVEL_PACK.md §3.21](LEVEL_PACK.md)) | 2 New Year bölümü |
| Zoo | Flamingo, Panda, Elephant, Hippo, Lion, Monkey, Giraffe, Zebra, Koala, Kangaroo, Crocodile, Tiger (hayvanat bahçesi, rafta; [LEVEL_PACK.md §3.22](LEVEL_PACK.md)) | 2 Halloween bölümü |
| Sky | Cloud, Raindrop, Snowflake, Crescent Moon, Lightning, Kite, Birds, Umbrella, Tornado, Weather Vane, Constellation, Aurora (gökyüzü, rafta; [LEVEL_PACK.md §3.23](LEVEL_PACK.md)) | 2 Zoo bölümü |
| Robots | Robot Head, Wheel Bot, Vacuum Robot, Wind-Up Robot, Robot Dog, Robot Arm, Spider Bot, Helper Bot, Chef Bot, Jetpack Bot, Mech, Robot Factory (robotlar, rafta; [LEVEL_PACK.md §3.24](LEVEL_PACK.md)) | 2 Sky bölümü |
| Dinosaurs | Dinosaur Egg, Dinosaur Skull, Ammonite, Stegosaurus, Brachiosaurus, Triceratops, Pteranodon, T. Rex, Ankylosaurus, Hatchling, Volcano, Prehistoric Valley (dinozorlar, rafta; [LEVEL_PACK.md §3.25](LEVEL_PACK.md)) | 2 Robots bölümü |
| Weather | Sunny Day, Partly Cloudy, Thermometer, Windsock, Rain Boots, Hail, Icicles, Fog, Hurricane, Blizzard, Heat Wave, Weather Map (hava durumu, rafta; [LEVEL_PACK.md §3.26](LEVEL_PACK.md)) | 2 Dinosaurs bölümü |
| Continents | Australia, Antarctica, Africa, South America, Europe, North America, Asia, World Map (kıtalar ve dünya haritası, rafta; [LEVEL_PACK.md §3.27](LEVEL_PACK.md)) | 2 Weather bölümü |
| Clocks | Wall Clock, Hourglass, Alarm Clock, Wristwatch, Stopwatch, Digital Clock, Pocket Watch, Sundial, Cuckoo Clock, Grandfather Clock, Clock Tower, Clock Shop (saatler, rafta; [LEVEL_PACK.md §3.28](LEVEL_PACK.md)) | 2 Continents bölümü |
| Professions | Chef, Doctor, Builder, Police Officer, Firefighter, Farmer, Painter, Mail Carrier, Pilot, Teacher, Scientist, Librarian (meslekler, rafta; [LEVEL_PACK.md §3.29](LEVEL_PACK.md)) | 2 Clocks bölümü |
| Energy | Battery, Solar Panel, Wind Turbine, Oil Pump, Charging Station, Hydro Dam, Nuclear Plant, Geothermal Plant, Wave Energy, Coal Plant, Biogas, Power Grid (enerji türleri, rafta; [LEVEL_PACK.md §3.30](LEVEL_PACK.md)) | 2 Professions bölümü |
| Buildings | Igloo, Tent, Log Cabin, Lighthouse, Windmill, Skyscraper, Treehouse, Castle, Pagoda, Suspension Bridge, Stadium (binalar, rafta; [LEVEL_PACK.md §3.31](LEVEL_PACK.md)) | 2 Energy bölümü |
| Retro | Floppy Disk, Cassette Tape, Lava Lamp, Rotary Phone, Film Camera, Retro TV, Joystick, Typewriter, Record Player, Boombox, Arcade Machine, Jukebox (retro eşyalar, rafta; [LEVEL_PACK.md §3.32](LEVEL_PACK.md)) | 2 Buildings bölümü |
| Spacecraft | Capsule, Lunar Lander, Space Probe, Solar Sail, Escape Pod, Mars Helicopter, Space Plane, Space Freighter, Starfighter, Asteroid Miner, Launch Pad, Space Dock (uzay araçları, rafta; [LEVEL_PACK.md §3.33](LEVEL_PACK.md)) | 2 Retro bölümü |
| Emojis | Unicode'un Smileys & Emotion grubunun 171 emojisinin hepsi (yüzler, kedi ve maymun yüzleri, kalpler, konuşma balonları…), People & Body grubunun orta parmak dışında 387 emojisi (eller, vücut parçaları, insanlar, meslekler, masal kişileri, sporcular, çiftler ve aileler), Animals & Nature grubunun 160 hayvan ve bitkisi, Food & Drink grubunun 131 yiyecek ve içeceği, Travel & Places grubunun 219 yer, taşıt, saat ve gök emojisi, Activities grubunun 85 kutlama, spor ve oyun emojisi, Objects grubunun 266 nesnesi ve Symbols grubunun 224 sembolünün hepsi (zorluk sırasıyla, rafta; [LEVEL_PACK.md §3.34](LEVEL_PACK.md)) | 2 Spacecraft bölümü |
| Architecture | Obelisk, Stone Circle, Step Pyramid, Triumphal Arch, Aqueduct, Greek Temple, Bell Tower, Ziggurat, Onion Domes, Gothic Cathedral, Geodesic Dome, Amphitheater (mimari yapılar, rafta; [LEVEL_PACK.md §3.35](LEVEL_PACK.md)) | 2 Emojis bölümü |
| Toys | Building Blocks, Hobby Horse, Spinning Top, Toy Duck, Toy Drum, Toy Train, Toy Sailboat, Rocking Horse, Rag Doll, Jack-in-the-Box, Marbles, Pull-Along Dog, Stacking Rings, Wind-Up Mouse, Kaleidoscope, Toy Soldier, Bouncy Ball, Shape Sorter, Toy Xylophone, Plush Bunny, Dollhouse, Pinwheel, Puzzle Cube, Sand Bucket (24 oyuncak, rafta; [LEVEL_PACK.md §3.36](LEVEL_PACK.md)) | 2 Architecture bölümü |
| Communication | Tin Can Phone, Smoke Signal, Headset, Walkie-Talkie, Signal Lamp, Payphone, Telegraph Key, Satellite Dish, Radio Tower, Talking Drum, Wi-Fi Router, Message in a Bottle, Cordless Phone, Flip Phone, Answering Machine, Webcam, Ham Radio, Carrier Pigeon, Smartwatch, Signal Flags, Switchboard, Baby Monitor, Intercom, Smartphone (24 iletişim aracı, rafta; [LEVEL_PACK.md §3.37](LEVEL_PACK.md)) | 2 Toys bölümü |
| Computers | Punch Card, USB Stick, Solid State Drive, RAM Stick, CPU Chip, VR Headset, Computer Monitor, E-Reader, Hard Drive, Server Rack, Cooling Fan, Power Supply, Graphics Tablet, Flatbed Scanner, Mechanical Keyboard, Motherboard, Computer Case, Tablet Computer, Mainframe, Graphics Card, Ethernet Cable, 3D Printer, Network Switch, All-in-One PC (24 bilgisayar ve parça, rafta; [LEVEL_PACK.md §3.38](LEVEL_PACK.md)) | 2 Communication bölümü |
| Kitchenware | Rolling Pin, Oven Mitt, Pepper Mill, Kettle, Ladle, Mortar and Pestle, Whisk, Colander, Spatula, Juicer, Stand Mixer, Frying Pan, Egg Timer, Toaster, Grater, Saucepan, French Press, Coffee Maker, Waffle Iron, Measuring Cups, Microwave, Blender, Cutting Board, Spice Rack (24 mutfak eşyası, rafta; [LEVEL_PACK.md §3.39](LEVEL_PACK.md)) | 2 Computers bölümü |
| Garden Tools | Watering Can, Dibber, Garden Spade, Trowel, Hand Fork, Pitchfork, Sprinkler, Garden Kneeler, Rake, Scythe, Hoe, Lawn Mower, Hedge Trimmer, Hedge Shears, Garden Hose, Pruning Shears, Chainsaw, Compost Bin, Pressure Sprayer, Bulb Planter, Wheelbarrow, Leaf Blower, Seed Packet, Loppers (24 bahçe aleti, rafta; [LEVEL_PACK.md §3.40](LEVEL_PACK.md)) | 2 Kitchenware bölümü |
| Flowers | Daisy, Carnation, Snowdrop, Calla Lily, Poppy, Lavender, Daffodil, Peony, Magnolia, Bluebell, Morning Glory, Water Lily, Iris, Marigold, Dandelion, Lilac, Bird of Paradise, Forget-Me-Not, Pansy, Foxglove, Dahlia, Crocus, Lupin, Orchid (24 çiçek, rafta; [LEVEL_PACK.md §3.41](LEVEL_PACK.md)) | 2 Garden Tools bölümü |
| Plants | Monstera, Aloe Vera, Bamboo, Fern, Tumbleweed, Cotton Plant, Wheat, Pitcher Plant, Oak Tree, Snake Plant, Weeping Willow, Succulent, Basil, Ivy, Jade Plant, Moss, Baobab, Papyrus, Cattail, Rosemary, Bonsai, Spider Plant, Venus Flytrap, Kelp (24 bitki, rafta; [LEVEL_PACK.md §3.42](LEVEL_PACK.md)) | 2 Flowers bölümü |
| Gifts | Gift Box, Ribbon Bow, Gift Tag, Gift Card, Greeting Card, Locket, Gift Bag, Keychain, Ring Box, Piggy Bank, Christmas Cracker, Mittens, Perfume, Music Box, Advent Calendar, Party Hat, Photo Frame, Wrapping Paper, Jewelry Box, Chocolate Box, Snow Globe, Gift Basket, Pinata, Matryoshka (24 hediye, rafta; [LEVEL_PACK.md §3.43](LEVEL_PACK.md)) | 2 Plants bölümü |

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
