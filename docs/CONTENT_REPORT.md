# İçerik raporu

Bu dosya üretilir, elle değiştirilmez: `dotnet run -c Release --project Tools/dotnet/CubeHaul.LevelPack -- mechanics report`
(`--check` güncel mi diye bakar). Açıklamalar: [CONTENT_PACK_100.md](CONTENT_PACK_100.md).

## Sayılar

| Ne | Kaç |
|---|---|
| Tema | 6 |
| Oynanan bölüm (menüdeki) | 755 |
| Bunların klasik kurallısı | 695 |
| Bunların mekaniklisi | 60 |
| Emekli bölüm (dosyası duruyor, menüde yok) | 1 |
| Mekanik | 8 |

## Doğrulama

| Klasör | Dosya | Şema/kapasite hatası | Çözülemeyen |
|---|---|---|---|
| `Levels/Content` | 756 | 0 | 0 |
| `Levels/Content/Tiers` (klasik bölümlerin beşer zorluğu) | 3480 | 0 | testlerde |
| `LevelShelf/Content` (raftakiler) | 10225 | 0 | testlerde |
| `LevelShelf/Content/Tiers` | 51125 | 0 | testlerde |

"Çözülemeyen": açgözlü çözücünün, bölümün kendi kurallarıyla ve boostersız bitiremediği bölüm sayısı.

## Temalar

| Tema | Klasik | Mekanikli | Toplam |
|---|---|---|---|
| Animals | 162 | 12 | 174 |
| Nature | 114 | 12 | 126 |
| Cars | 114 | 12 | 126 |
| Letters | 53 | 12 | 65 |
| Fruits | 114 | 12 | 126 |
| Food | 138 | 0 | 138 |

## Mekanikler

| Mekanik | Tek başına | Birlikte |
|---|---|---|
| mystery | 9 | 0 |
| ice | 8 | 0 |
| keys | 5 | 6 |
| multiColor | 7 | 0 |
| stacked | 8 | 0 |
| roads | 5 | 6 |
| bigTrucks | 6 | 0 |
| challenge | 6 | 0 |

## Boyut ve zorluk dağılımı

| Küp | Klasik | Mekanikli |
|---|---|---|
| 0–299 | 0 | 6 |
| 300–599 | 0 | 49 |
| 600–999 | 0 | 5 |
| 1000–1499 | 134 | 0 |
| 1500+ | 561 | 0 |

| Zorluk (24 rastgele oyunun kazanılanı; 4 mekaniklide 960 oyunun; 5 mekaniklide 10000 oyunun) | Klasik | Mekanikli |
|---|---|---|
| Easy | 482 | 15 |
| Medium | 109 | 18 |
| Hard | 74 | 18 |
| Expert | 30 | 9 |

## Mekanikli bölümler

"Rastgele": hiç düşünmeyen oyuncunun kazanma oranı, 240 oyunda. "Boostersız": dikkatli oyuncu 1x ve 3x hızda
booster kullanmadan kazanıyor mu. "Renk": en yakın iki rengin uzaklığı. "Benzer": oyundaki en benzer resim ve uzaklığı.

### Animals

| # | Bölüm | Görev | Mekanik | Resim | Küp | Renk sayısı | Rampa | Rastgele | Dokunuş | Boostersız | Renk | Benzer |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 163 | Spotted Ladybug (`mystery-ladybug`) | intro | mystery | 16×16 | 256 | 4 | 5 | 1.00 | 23 | evet | 156 | `fr3-mamey-sapote` 90 |
| 164 | Owl on a Night Watch (`mystery-night-owl`) | single | mystery | 18×18 | 324 | 7 | 5 | 0.98 | 31 | evet | 59 | `ringed-planet` 77 |
| 165 | Bumblebee in Stripes (`crates-bumble-bee`) | intro | multiColor | 18×16 | 288 | 6 | 5 | 0.93 | 27 | evet | 70 | `nature-tree-stump` 86 |
| 166 | Clownfish at the Reef (`crates-reef-clownfish`) | single | multiColor | 20×16 | 320 | 6 | 5 | 0.87 | 29 | evet | 76 | `fo8-turogomboc-two-crumbed-dumplings` 99 |
| 167 | Turtle with a Secret Shell (`mystery-pond-turtle`) | single | mystery | 20×16 | 320 | 6 | 5 | 0.79 | 28 | evet | 59 | `fr4-pawpaw-dark-seeds` 74 |
| 168 | Zebra in Black and White (`crates-zebra-portrait`) | single | multiColor | 20×18 | 360 | 5 | 5 | 0.74 | 31 | evet | 94 | `race-car` 93 |
| 169 | Hen Hiding Her Eggs (`mystery-nesting-hen`) | single | mystery | 20×18 | 360 | 9 | 5 | 0.68 | 38 | evet | 70 | `nature-geyser` 73 |
| 170 | Parrot of Many Feathers (`crates-parrot-feathers`) | single | multiColor | 18×22 | 396 | 9 | 5 | 0.61 | 36 | evet | 78 | `layers-river-pebbles` 79 |
| 171 | Moth by the Lantern (`mystery-lantern-moth`) | single | mystery | 22×18 | 396 | 7 | 5 | 0.55 | 34 | evet | 74 | `animal-sun-moth` 85 |
| 172 | Tiger Gaze (`crates-tiger-gaze`) | single | multiColor | 22×20 | 440 | 5 | 5 | 0.50 | 39 | evet | 114 | `fruit-kumquat` 103 |
| 173 | Hedgehog in Its Burrow (`mystery-hedgehog-burrow`) | single | mystery | 24×18 | 432 | 8 | 5 | 0.42 | 44 | evet | 57 | `an9-tayra-pale-throat-and-blunt-tail` 100 |
| 174 | Grand Peacock Fan (`mystery-peacock-fan`) | final | mystery | 28×24 | 672 | 9 | 5 | 0.33 | 55 | evet | 72 | `nature-waterfall` 86 |

### Nature

| # | Bölüm | Görev | Mekanik | Resim | Küp | Renk sayısı | Rampa | Rastgele | Dokunuş | Boostersız | Renk | Benzer |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 115 | Feather Caught in Ice (`ice-lost-feather`) | intro | ice | 16×16 | 256 | 6 | 5 | 1.00 | 25 | evet | 70 | `animal-armadillo` 92 |
| 116 | Reeds in a Frozen Pond (`ice-winter-reeds`) | single | ice | 18×18 | 324 | 6 | 5 | 0.96 | 25 | evet | 86 | `na3-freshwater-tufa` 100 |
| 117 | River Pebble Tower (`layers-river-pebbles`) | intro | stacked | 16×16 | 260 | 6 | 5 | 0.95 | 24 | evet | 62 | `animal-shoebill` 69 |
| 118 | Rolling Hills in Layers (`layers-rolling-hills`) | single | stacked | 20×16 | 329 | 7 | 5 | 0.88 | 31 | evet | 66 | `nature-hot-spring` 76 |
| 119 | Snowed-In Cabin (`ice-snowed-cabin`) | single | ice | 20×18 | 360 | 7 | 5 | 0.82 | 34 | evet | 59 | `pine-tree` 93 |
| 120 | Autumn Leaf Pile (`layers-autumn-pile`) | single | stacked | 20×16 | 342 | 6 | 5 | 0.76 | 33 | evet | 79 | `fr5-red-aronia-cluster` 97 |
| 121 | Fish Under the Ice Hole (`ice-fishing-hole`) | single | ice | 20×20 | 400 | 11 | 5 | 0.66 | 37 | evet | 59 | `na7-sharp-arete-two-valleys` 103 |
| 122 | Beaver Dam, Stick on Stick (`layers-beaver-dam`) | single | stacked | 22×18 | 441 | 9 | 5 | 0.57 | 40 | evet | 57 | `fo9-koshari-layered-grains-fried-onion` 97 |
| 123 | Aurora Over a Frozen Lake (`ice-aurora-lake`) | single | ice | 24×18 | 432 | 6 | 5 | 0.57 | 33 | evet | 70 | `na7-sunlit-penitentes` 87 |
| 124 | Coral Shelf (`layers-coral-shelf`) | single | stacked | 22×18 | 422 | 8 | 5 | 0.47 | 41 | evet | 76 | `na4-beach-sand-cusps` 84 |
| 125 | Giant Snow Crystal (`ice-snow-crystal`) | single | ice | 23×23 | 529 | 5 | 5 | 0.39 | 39 | evet | 66 | `water-strider` 87 |
| 126 | Volcano Down to Its Heart (`layers-volcano-heart`) | final | stacked | 28×24 | 727 | 9 | 5 | 0.35 | 57 | evet | 59 | `letter-dotted-i` 67 |

### Cars

| # | Bölüm | Görev | Mekanik | Resim | Küp | Renk sayısı | Rampa | Rastgele | Dokunuş | Boostersız | Renk | Benzer |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 115 | Little Locked Garage (`keys-little-garage`) | intro | keys | 18×16 | 288 | 8 | 5 | 0.97 | 28 | evet | 70 | `animal-shoebill` 101 |
| 116 | Toll Booth Opens (`roads-toll-booth`) | intro | roads | 18×16 | 288 | 7 | 5 | 0.97 | 25 | evet | 70 | `keys-tow-yard` 99 |
| 117 | Patrol Car Keys (`keys-patrol-car`) | single | keys | 22×14 | 308 | 8 | 5 | 0.85 | 27 | evet | 54 | `vehicle-pickup-and-trailer` 88 |
| 118 | Van Out of the Tunnel (`roads-tunnel-van`) | single | roads | 22×16 | 352 | 8 | 5 | 0.87 | 32 | evet | 70 | `na3-polygonal-mudcracks` 99 |
| 119 | Tow Yard Gate (`keys-tow-yard`) | single | keys | 22×18 | 388 | 8 | 5 | 0.75 | 32 | evet | 70 | `fr5-red-aronia-cluster` 97 |
| 120 | Bus on the River Bridge (`roads-river-bridge`) | single | roads | 22×18 | 396 | 8 | 5 | 0.69 | 36 | evet | 54 | `food-kumpir` 85 |
| 121 | Money Truck, Triple Locked (`keys-money-truck`) | single | keys | 24×16 | 384 | 9 | 5 | 0.64 | 33 | evet | 70 | `wagtail` 89 |
| 122 | Ferry Deck Loading (`roads-ferry-deck`) | single | roads | 24×20 | 480 | 8 | 5 | 0.58 | 43 | evet | 70 | `fo3-purple-potato-causa` 106 |
| 123 | Parking Barrier (`crossing-parking-barrier`) | combination | keys + roads | 24×18 | 432 | 8 | 5 | 0.55 | 36 | evet | 70 | `crossing-cellar-crates` 79 |
| 124 | Taxi at the Drawbridge (`crossing-drawbridge-taxi`) | combination | keys + roads | 24×20 | 476 | 9 | 5 | 0.48 | 45 | evet | 59 | `roads-river-bridge` 94 |
| 125 | Pit Stop (`crossing-pit-stop`) | combination | keys + roads | 26×18 | 468 | 8 | 5 | 0.37 | 42 | evet | 75 | `fo5-pastilla-cinnamon-crosshatch` 87 |
| 126 | Grand Garage (`crossing-grand-garage`) | final | keys + roads | 30×24 | 720 | 11 | 5 | 0.34 | 58 | evet | 65 | `an4-numbat-tapered-stripes` 104 |

### Letters

| # | Bölüm | Görev | Mekanik | Resim | Küp | Renk sayısı | Rampa | Rastgele | Dokunuş | Boostersız | Renk | Benzer |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 33 | Small a (`small-a`) | intro | bigTrucks | 20×18 | 360 | 4 | 5 | 1.00 | 33 | evet | 101 | `an7-thorny-devil-false-head` 82 |
| 34 | Small b (`small-b`) | single | bigTrucks | 18×20 | 360 | 4 | 5 | 0.94 | 33 | evet | 70 | `vehicle-jeep` 90 |
| 35 | Small c (`small-c`) | intro | challenge | 20×18 | 360 | 4 | 5 | 0.98 | 29 | evet | 88 | `food-cookie` 72 |
| 36 | Small d (`small-d`) | single | bigTrucks | 20×20 | 400 | 4 | 5 | 0.85 | 35 | evet | 126 | `fo4-medovik-thin-layers` 91 |
| 37 | Small e (`small-e`) | single | challenge | 20×18 | 360 | 5 | 5 | 0.81 | 30 | evet | 96 | `na6-marsh-channel-natural-levees` 102 |
| 38 | Small f (`small-f`) | single | bigTrucks | 18×22 | 396 | 5 | 5 | 0.76 | 34 | evet | 87 | `small-t` 78 |
| 39 | Small g (`small-g`) | single | challenge | 18×22 | 396 | 5 | 5 | 0.66 | 38 | evet | 70 | `animal-lemur` 73 |
| 40 | Small h (`small-h`) | single | bigTrucks | 20×22 | 440 | 5 | 5 | 0.63 | 38 | evet | 125 | `small-n` 68 |
| 41 | Small i (`small-i`) | single | challenge | 18×22 | 396 | 5 | 4 | 0.54 | 32 | evet | 68 | `layers-river-pebbles` 85 |
| 42 | Small j (`small-j`) | single | bigTrucks | 20×22 | 440 | 5 | 5 | 0.50 | 35 | evet | 119 | `small-s` 76 |
| 43 | Small k (`small-k`) | single | challenge | 20×22 | 440 | 6 | 5 | 0.43 | 40 | evet | 86 | `layers-river-pebbles` 90 |
| 65 | a b c on the Shelf (`small-abc`) | final | challenge | 30×22 | 660 | 10 | 5 | 0.35 | 47 | evet | 74 | `an7-ringtail-striped-tail` 93 |

### Fruits

| # | Bölüm | Görev | Mekanik | Resim | Küp | Renk sayısı | Rampa | Rastgele | Dokunuş | Boostersız | Renk | Benzer |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 115 | Jar of Fruit Gumballs (`mystery-gumball-jar`) | single | mystery | 18×20 | 360 | 8 | 5 | 1.00 | 34 | evet | 66 | `vehicle-mail-truck` 95 |
| 116 | Berries on Ice (`ice-berry-bowl`) | single | ice | 20×16 | 320 | 7 | 5 | 0.95 | 24 | evet | 54 | `an5-long-eared-bilby` 102 |
| 117 | Melon Slice in Layers (`layers-melon-slice`) | single | stacked | 22×16 | 364 | 8 | 5 | 0.91 | 34 | evet | 70 | `fo9-sopaipilla-three-fork-holes` 81 |
| 118 | Rainbow Fruit Skewer (`crates-fruit-skewer`) | single | multiColor | 16×24 | 384 | 11 | 5 | 0.78 | 31 | evet | 69 | `layers-river-pebbles` 80 |
| 119 | Orchard Behind the Gate (`keys-orchard-gate`) | single | keys | 24×18 | 428 | 9 | 5 | 0.71 | 41 | evet | 70 | `nature-waterfall` 86 |
| 120 | Juice Stand Rush (`roads-juice-stand`) | single | roads | 24×20 | 480 | 10 | 5 | 0.67 | 45 | evet | 70 | `nature-wind-sculpted-dunes` 98 |
| 121 | Fruit Vending Machine (`mystery-fruit-vending`) | single | mystery | 24×22 | 528 | 11 | 5 | 0.57 | 44 | evet | 69 | `na4-dark-desert-varnish` 105 |
| 122 | Kiwi Ice Pops (`ice-kiwi-pops`) | single | ice | 22×20 | 440 | 7 | 5 | 0.51 | 43 | evet | 59 | `small-p` 90 |
| 123 | Fruit Tart, Two Deep (`layers-fruit-tart`) | single | stacked | 24×18 | 502 | 9 | 5 | 0.47 | 46 | evet | 70 | `food-belgian-waffle` 73 |
| 124 | Picnic Fruit Basket (`crates-picnic-basket`) | single | multiColor | 24×22 | 528 | 9 | 4 | 0.39 | 43 | evet | 74 | `fo5-tequeno-spiral-seam` 73 |
| 125 | Crates in the Fruit Cellar (`crossing-cellar-crates`) | combination | keys + roads | 26×20 | 520 | 8 | 5 | 0.42 | 39 | evet | 74 | `crossing-parking-barrier` 79 |
| 126 | Harvest Market Day (`crossing-harvest-market`) | final | keys + roads | 30×24 | 720 | 12 | 3 | 0.33 | 53 | evet | 69 | `vehicle-school-bus` 79 |

## Denetim özeti

- Boostersız bitmeyen yeni bölüm: 0.
- Birbirine 40'tan yakın iki rengi olan yeni resim: 0.
- Oyundaki bir resme 50'den yakın yeni resim: 0.
- Bir temada art arda iki yeni bölüm arasındaki en büyük zorluk artışı: 0.13 (layers-melon-slice → crates-fruit-skewer).
