# Başlangıç bölüm paketi (Görev 22)

İki paket var, bölümlerin her biri kendi `LevelDefinition` dosyasında:

- **Başlangıç paketi (Görev 22):** Animals, Nature ve Cars temalarına beşer özgün bölüm, toplam 15
  (`Levels/Content/level-20-chick.level.json` … `level-34-race-car.level.json`).
- **Animals, Nature, Cars eklemeleri:** 16 hayvan, 15 doğa manzarası ve 16 araç; üç tema da 24 bölüm, yeni bölümler
  eskilerin arasında zorluklarına göre; oyunda (§3 Animals, Nature, Cars).
- **Sayılar 0–99:** cube-hunt'ın sayı bölümlerinin tasarımıyla (`src/levels/numbers.ts`; 10–99 aynı tarzda, 56×40)
  Numbers temasının tamamı, 0'dan 99'a sırayla ve kolaydan uzmana (§3.1, §3.1.1).
- **Harfler A–Z:** cube-hunt'ın harf bölümlerinin tasarımıyla (`src/levels/letters.ts`) Letters temasının tamamı,
  İngiliz alfabesi sırasıyla ve kolaydan uzmana (§3.2).
- **Math:** artıdan türeve 24 matematik işareti (12 yeni), kara tahtada, kolaydan uzmana (§3.3).
- **Geometry:** daireden piramide 24 geometrik şekil (12 yeni), mavi teknik çizim üzerinde, kolaydan uzmana (§3.4).
- **Elements:** periyodik tablonun 118 elementi, atom numarası sırasıyla, kolaydan uzmana (§3.5).
- **Planets:** Güneş, gezegenler, Ay, Plüton, cüce gezegenler ve uydular, 24 gök cismi (13 yeni), gece gökyüzünde, kolaydan uzmana (§3.6).
- **Traffic Signs:** 97 trafik levhası (73 yeni), kolaydan uzmana; rafta (§3.7).
- **Construction:** 24 inşaat makinesi (12 yeni), kolaydan uzmana; rafta (§3.8).
- **Sea Life:** 24 deniz canlısı (12 yeni), kolaydan uzmana; rafta (§3.9).
- **Space:** 24 uzay bölümü (12 yeni; roket, astronot, galaksi…), kolaydan uzmana; rafta (§3.10).
- **Fruits:** 23 meyve (ilki 36×36 bir çilek) ve cube-hunt'ın Watermelon'ı (Nature'dan taşındı), 24 bölüm, kolaydan uzmana; oyunda (§3.11).
- **Vegetables:** 24 sebze (12 yeni), domatesten balkabağına, kolaydan uzmana; rafta (§3.12).
- **Amusement Park:** 24 lunapark bölümü (12 yeni), balonlardan hız trenine, kolaydan uzmana; rafta (§3.13).
- **Food:** 23 yemek ve cube-hunt'ın Ice Cream'i (Nature'dan taşındı), 24 bölüm, kolaydan uzmana; oyunda (§3.14).
- **Boats:** 24 deniz aracı (12 yeni), kanodan yolcu gemisine, kolaydan uzmana; rafta (§3.15).
- **Aircraft:** 24 hava aracı (12 yeni), kâğıt uçaktan yolcu uçağına, kolaydan uzmana; rafta (§3.16).
- **Land Vehicles:** 24 kara aracı (12 yeni), kaykaydan buharlı trene, kolaydan uzmana; rafta (§3.17).
- **Instruments:** 24 müzik aleti (12 yeni), üçgen zilden piyanoya, kolaydan uzmana; rafta (§3.18).
- **Sports:** spor aletleri ve spor sahneleri (tenis kortu, futbol sahası, plaj voleybolu…), 24 bölüm (4 yeni), kolaydan uzmana; rafta (§3.19).
- **New Year:** 24 yılbaşı bölümü (12 yeni), yılbaşı süsünden havai fişeklere, kolaydan uzmana; rafta (§3.20).
- **Halloween:** 24 cadılar bayramı bölümü (12 yeni), şekerden perili eve, kolaydan uzmana; rafta (§3.21).
- **Zoo:** 24 hayvanat bahçesi hayvanı (12 yeni), flamingodan kaplana, kolaydan uzmana; rafta (§3.22).
- **Sky:** 24 gökyüzü bölümü (12 yeni), buluttan kuzey ışıklarına, kolaydan uzmana; rafta (§3.23).
- **Robots:** 24 robot (12 yeni), robot kafasından robot fabrikasına, kolaydan uzmana; rafta (§3.24).
- **Dinosaurs:** dinozor çağından 24 şey (12 yeni), dinozor yumurtasından tarih öncesi vadiye, kolaydan uzmana; rafta (§3.25).
- **Weather:** 24 hava durumu (12 yeni), güneşli günden hava durumu haritasına, kolaydan uzmana; rafta (§3.26).
- **Continents:** yedi kıta, dünya haritası ve 16 deniz, ada ve bölge, 24 bölüm, Avustralya'dan dünya haritasına, kolaydan uzmana; rafta (§3.27).
- **Clocks:** 24 saat ve zaman ölçer (12 yeni), duvar saatinden saatçi dükkanına, kolaydan uzmana; rafta (§3.28).
- **Professions:** 24 meslek (12 yeni), aşçıdan kütüphaneciye, kolaydan uzmana; rafta (§3.29).
- **Energy:** 24 enerji türü ve onu üreten, saklayan ya da taşıyan şeyler (12 yeni), pilden enerji şebekesine, kolaydan uzmana; rafta (§3.30).
- **Buildings:** 24 bina türü (13 yeni), igludan stadyuma, kolaydan uzmana; rafta (§3.31).
- **Retro:** akıllı telefonlardan önceki günlerden 24 eşya (12 yeni), disketten müzik kutusuna, kolaydan uzmana; rafta (§3.32).
- **Spacecraft:** 24 uzay aracı (12 yeni), dönüş kapsülünden uzay limanına, kolaydan uzmana; rafta (§3.33).
- **Emojis:** Unicode'un Smileys & Emotion grubunun 171 emojisinin hepsi, People & Body grubunun 387 emojisi (orta parmak hariç hepsi), Animals & Nature grubunun 160 emojisi, Food & Drink grubunun 131 emojisi, Travel & Places grubunun 219 emojisi, Activities grubunun 85 emojisi, Objects grubunun 266 emojisi ve Symbols grubunun 224 sembolü, 1643 bölüm, kolaydan uzmana; rafta (§3.34).
- **Architecture:** 24 mimari yapı (12 yeni), dikilitaştan amfitiyatroya, kolaydan uzmana; rafta (§3.35).
- **Toys:** oyun odasında 24 oyuncak, kolaydan uzmana; rafta (§3.36).
- **Communication:** eskiden yeniye 24 iletişim aracı, dumanla haberleşmeden akıllı saate, kolaydan uzmana; rafta (§3.37).
- **Computers:** 24 bilgisayar ve bilgisayar parçası, delikli karttan hepsi bir arada bilgisayara, kolaydan uzmana; rafta (§3.38).
- **Kitchenware:** 24 mutfak eşyası, oklavadan baharatlığa, kolaydan uzmana; rafta (§3.39).
- **Garden Tools:** 24 bahçe aleti, sulama kabından dal makasına, kolaydan uzmana; rafta (§3.40).
- **Flowers:** 24 çiçek, papatyadan orkideye, kolaydan uzmana; rafta (§3.41).
- **Plants:** 24 bitki, deve tabanından dev su yosununa, kolaydan uzmana; rafta (§3.42).
- **Gifts:** 24 hediye, hediye kutusundan matruşkaya, kolaydan uzmana; rafta (§3.43).
- **Cells:** 24 hücre ve hücre parçası, mikroskop altında, kolaydan uzmana; rafta (§3.44).
- **Organs:** insan vücudunun 24 organı, anatomi şemasındaki gibi, kolaydan uzmana; rafta (§3.45).
- **Hospital:** hastaneden 24 şey, yataktan helikopter pistine, kolaydan uzmana; rafta (§3.46).
- **School:** okuldan 24 şey, kara tahtadan seksek oyununa, kolaydan uzmana; rafta (§3.47).
- **University:** üniversiteden 24 şey, diplomadan periyodik tabloya, kolaydan uzmana; rafta (§3.48).
- **Factory:** fabrikadan 24 şey, yürüyen banttan boru vanasına, kolaydan uzmana; rafta (§3.49).
- **Airport:** havaalanından 24 şey, biniş kartından can yeleğine, kolaydan uzmana; rafta (§3.50).
- **Library:** kütüphaneden 24 şey, kütüphane kartından self-servis ödünç makinesine, kolaydan uzmana; rafta (§3.51).
- **Museum:** müzeden 24 şey, çivi yazılı tabletten gramofona, kolaydan uzmana; rafta (§3.52).
- **Hotel:** otelden 24 şey, oda numarasından pantolon presine, kolaydan uzmana; rafta (§3.53).
- **Puzzles:** 24 bulmaca, çengel bulmacadan sayı piramidine, kolaydan uzmana; rafta (§3.54).
- **Mythical Creatures:** mitoloji ve halk masallarından 24 yaratık, hidradan kurt adama, kolaydan uzmana; rafta (§3.55).
- **Element Monsters:** altı elementten 24 uydurma canavar, lav yengecinden buz sarkıtı yarasasına, kolaydan uzmana;
  rafta (§3.56).
- **Cute Monsters:** 24 sevimli uydurma canavar, tüylü canavardan yamalı canavara, kolaydan uzmana; rafta (§3.57).
- **LevelsToBeAdded eklemesi:** `LevelsToBeAdded/`'daki 57 tema klasörünün her birinden 10 bölüm, 570 bölüm
  (`active-theme-expansion-2/3/4` klasörleri şimdilik alınmadı). Animals, Nature, Cars, Fruits ve Food'a (oyunda) ve raftaki
  52 temaya (Numbers, Letters ve Elements dışında hepsi) eklendi; her biri temasında eskilerin arasına zorluğuna göre
  yerleşti (§3'teki tablolar ve her bölümün "LevelsToBeAdded eklemesi" maddesi). Yukarıdaki sayılar bu eklemeden
  öncesini anlatıyor: 24 bölümlük temalar artık 34, Traffic Signs 107, Emojis 1653 bölüm.

Toplam 3875 bölüm var: oyunda 197'si (196'sı Animals, Nature, Cars, Letters, Fruits ve Food'da oynanıyor; cube-hunt'ın 29×29 Strawberry'si emekli, §3.11.1), rafta 3678'i (§6). cube-hunt'ın 10 bölümü değişmedi; yayın kilidi bunu denetliyor. Küçük kalan 17 bölüm (başlangıç
paketinin 15'i, Görev 20'den Fish ve Car; Bus da önceden) sonradan daha büyük ve sahneli olarak yeniden çizildi (§1.1);
yayın kilidindeki girdileri yerlerinde, bilerek güncellendi. Bölümlerin hiçbiri C# koduna gömülü değil.
Oyun hepsini dosya olarak buluyor.

| Tema | 1 | 2 | 3 | 4 | 5 |
|---|---|---|---|---|---|
| Animals | <img src="level-pack/chick.png" width="160" alt="Chick"> | <img src="level-pack/frog.png" width="160" alt="Frog"> | <img src="level-pack/turtle.png" width="160" alt="Turtle"> | <img src="level-pack/penguin.png" width="160" alt="Penguin"> | <img src="level-pack/fox.png" width="160" alt="Fox"> |
| Nature | <img src="level-pack/leaf.png" width="160" alt="Leaf"> | <img src="level-pack/tulip.png" width="160" alt="Tulip"> | <img src="level-pack/pine-tree.png" width="160" alt="Pine Tree"> | <img src="level-pack/rainbow.png" width="160" alt="Rainbow"> | <img src="level-pack/sunflower.png" width="160" alt="Sunflower"> |
| Cars | <img src="level-pack/scooter.png" width="160" alt="Scooter"> | <img src="level-pack/taxi.png" width="160" alt="Taxi"> | <img src="level-pack/tractor.png" width="160" alt="Tractor"> | <img src="level-pack/fire-truck.png" width="160" alt="Fire Truck"> | <img src="level-pack/race-car.png" width="160" alt="Race Car"> |
| Letters | <img src="level-pack/letter-a.png" width="160" alt="Letter A"> | <img src="level-pack/letter-g.png" width="160" alt="Letter G"> | <img src="level-pack/letter-m.png" width="160" alt="Letter M"> | <img src="level-pack/letter-s.png" width="160" alt="Letter S"> | <img src="level-pack/letter-z.png" width="160" alt="Letter Z"> |
| Numbers | <img src="level-pack/number-0.png" width="160" alt="Number 0"> | <img src="level-pack/number-2.png" width="160" alt="Number 2"> | <img src="level-pack/number-5.png" width="160" alt="Number 5"> | <img src="level-pack/number-7.png" width="160" alt="Number 7"> | <img src="level-pack/number-9.png" width="160" alt="Number 9"> |

Her önizleme (`docs/level-pack/<id>.png`) şunları gösteriyor:

- bölümün adını, zorluğunu ve boyutlarını,
- tahtayı ve açık kenarlarını (sarı şerit),
- slotları,
- sabit tepsinin bütün kasalarını, renk ve küp sayısıyla.

## 1. Resimler ve telif

Resimlerin hepsi bu proje için sıfırdan çizildi; dışarıdan resim, yazı tipi ya da çizim kullanılmadı:

- **Hayvanlar, doğa, araçlar:** elips, çokgen ve çizgilerle çizildi.
- **Rakamlar ve harfler:** cube-hunt'ın tasarımı (projenin kendi TypeScript oyunu): 32×40 koyu zemin, 5×7 glif, her
  glif pikseli 4×4 küp, üç renk bandı. `Tools/level-art/draw_numbers.py` ve `draw_letters.py` bunları piksel piksel
  aynı çiziyor; kaynaklar `LevelSources/numbers/` ve `LevelSources/letters/`.

### 1.1 Büyütülmüş resimler

İlk çizimde başlangıç paketinin resimleri 109–806 küptü (Scooter 16×12, Leaf 14×16…); Fish ve Car 520 ve 640. Hepsi
`Tools/level-art/draw_bigger_levels.py` ile yeniden çizildi: her biri ızgarasını dolduran bir sahne (gökyüzü, su, çimen,
yol…) ve daha çok ayrıntı (pencereler, farlar, jantlar, bulutlar, çiçekler…), 40×30 ile 50×46 arası, 1200–1840 küp.

```bash
python3 Tools/level-art/draw_bigger_levels.py LevelSources/starter-pack <fish-ve-car-için-klasör>
```

- **Ayarlar:** Her bölümün slot sayısı ve hedefi aynı kaldı. Açık kenar, `shuffle` ve seed, **eski kazanma oranı birebir
  tutacak** şekilde seçildi; böylece temalardaki sıralar değişmedi. Seçilen tepsiyi dikkatli oyuncu ek slotsuz kazanıyor.
- **Paket:** `pack.json`'da `gridSize`, `maxColors`, `edges`, `shuffle` ve `seed` güncellendi;
  `build --replace` bölümleri ve yayın kilidini yeniden yazdı.
- **Fish ve Car:** Paket dışındalar; aynı ayarlarla, aynı çizimden üretilip kendi dosyalarına yazıldı.
- **Zorluklar:** `tiers --redo <id,…>` bu bölümlerin beş zorluğunu yeniden üretti; kilit girdileri yerinde kaldı.
- **Strawberry** (527 küp) cube-hunt'ın 10 bölümünden biri olduğu ve golden testlerle bayt bayt sabit olduğu için
  değişmedi. Sonradan emekliye ayrıldı: Fruits'te yerini 36×36 bir çilek aldı (§3.11.1).

Kaynaklar `LevelSources/starter-pack/<tema>/<id>.png`'de, ızgara çözünürlüğünde: bir piksel bir küp. Saydam
pikseller boş hücre oluyor. İlk sürümü `Tools/level-art/draw_starter_pack.py` çizdi (Pillow gerekir). Betiği
çalıştırmak depodaki PNG'leri piksel piksel aynı veriyor. Bundan sonra kaynak PNG'ler; herhangi bir piksel
editörüyle düzenlenebilir.

`LevelSources/` Unity'nin `Assets/` klasörünün dışında. Resimler oyuna doku olarak girmiyor, yalnızca bölüm
yapımında kullanılıyor.

### 1.2 48×48'e genişletilen resimler

48×36 çizilen bazı resimler yeniden çizilmeden 48×48'e genişletildi: üst satırı tek renk (gökyüzü, uzay, duvar…) ve alt
satırı tek renk (deniz, yol, zemin…) olan bir resmin üst satırı üste 6 kez, alt satırı alta 6 kez eklendi. Sahne
kenarlara doğru sürüyor, resim aynı kalıyor ve yeni renk eklenmiyor; tahtada 1728 yerine 2304 küp var.

```bash
python3 Tools/level-art/pad_to_48x48.py LevelSources/boats
```

- **Hangileri:** Araç bir resmi yalnızca iki kenarı da tek renkse genişletiyor; kenarında çizim olanları (ör. Tugboat'ın
  dumanı) olduğu gibi bırakıp listeliyor. Zaten 48×48 olanı atlıyor, yeniden çalıştırmak bir şey değiştirmiyor.
  Çizim betikleri resimleri 48×36 çiziyor; yeniden çizilirse araç ardından yeniden çalıştırılmalı.
- **Ayarlar:** Her bölümün açık kenarı, `shuffle`'ı ve seed'i eski kazanma oranını tutacak şekilde yeniden seçildi;
  temalardaki sıralar değişmedi. Boats'ta 22 bölüm eski oranını birebir tuttu; Gondola %71'den %67'ye indi (ardındaki
  Submarine de %67). Cars'ın 16 aracının hepsi eski oranını tuttu (Tanker Truck `sides`, Street Sweeper ve Convertible
  `bottom` açık kenarla). Raftaki 1500 bölümden 1497'si eski oranını birebir tuttu; Sea Life'ta Crab %92'den %96'ya
  çıktı (önündeki Jellyfish de %96'dan %100'e), Sky'da Storm Front %62,5'ten %58'e indi. Emojis'te iki bölüm eski
  oranına yalnızca başka bir slot sayısıyla döndü: White Small Square 4 slotla (%96), Military Helmet 6 slotla (%83).
  Seçilen tepsiyi dikkatli oyuncu ek slotsuz kazanıyor.
- **Paket:** `build --replace` bölümleri aynı dosya adları ve kimliklerle yeniden yazdı, yayın kilidindeki yerleri
  korundu. `tiers --redo <id,…>` beş zorluklarını yeniden üretti.
- **Şimdiye kadar:** Boats'un 23 bölümü (§3.15), oyundaki Cars temasının 16 aracı (§3, Cars) ve raftaki 43 temanın
  1500 bölümü (Emojis'in 882'si dahil; her temanın kendi bölümünde). Bu 43 temanın testi, iki kenarı da tek renk
  olan 48×36 resim kalmadığını `AssertDrawn48x36OrPadded` ile denetliyor. Instruments, Professions ve Retro'da
  genişletilecek resim yoktu.

## 2. Bölümler nasıl yapıldı

`LevelSources/starter-pack/pack.json` (`cubehaul.level-pack`) her bölüm için Level Editor'e verilen ayarları
tutuyor:

| Alan | Level Editor'de |
|---|---|
| `image` | **Import PNG…** ile açılan resim |
| `gridSize`, `maxColors`, `alphaThreshold` (varsayılan 128) | **Grid size**, **Max colors**, **See-through below alpha** |
| `levelId`, `name`, `themeId` | Kimlik, ad, tema |
| `edges`, `slotCount` | Açık kenarlar, slot sayısı |
| `seed`, `shuffle`, `targetWinRate`, `columns`, `candidates` | Üretici ayarları |

Bölüm, editörün kullandığı motordan bağımsız kodla yapılıyor:

1. `LevelPack.Build`, resmi `LevelDraft.FromImage` ile okuyor (ölçekleme, kantizasyon) ve ayarları uyguluyor.
2. `Generate` tepsiyi üretiyor (`LevelBaker` / `LevelBuilder`). Aday tepsileri `solveGreedy` doğruluyor; zorluk
   `randomWinRate` ile ölçülüyor.
3. Sonuç `LevelDefinitionWriter`'ın kanonik JSON'u.

Unity'de **Import PNG…** ile aynı resmi ve ayarları vermek bayt bayt aynı dosyayı veriyor; testler bunu iki
yönden de sınıyor (Texture2D'nin alttan yukarı satırlarıyla ve üstten aşağı).

Paketi yeniden kurmak:

```bash
dotnet run --project Tools/dotnet/CubeHaul.LevelPack -- build
```

Araç şunları yapıyor:

- Yeni her bölüm için `level-NN-id.level.json` ve `.meta` dosyasını yazıyor. Zaten var olan bir bölüm bayt bayt
  aynı çıkmalı (yayınlanmış bölüm değişmez); farklıysa araç hata verip duruyor.
- Bölümleri temalarına zorluk sırasıyla yerleştiriyor (`themes.json`, §3).
- Yeni bölümleri yayın kilidinin sonuna ekliyor (`published-levels.json`).
- `LevelLibrary.asset`'i dosya sırasıyla yazıyor.
- Önizlemeleri çiziyor.

Bir bölüm için seed denemek:

```bash
dotnet run --project Tools/dotnet/CubeHaul.LevelPack -- tune fox 1 40
```

Bu komut her seed için doğrulamayı, kazanma oranını, etiketi ve kasa sayısını yazıyor.

Yeni bir paket için: resimleri `LevelSources/<paket>/` altına koyup `pack.json` yazın, ardından
`build LevelSources/<paket>/pack.json` çalıştırın.

## 3. Zorluk sırası

Zorluk ölçüsü oyunun kendi ölçüsü: rastgele oyuncunun 24 oyundaki kazanma oranı (`difficultyMetadata.winRate`).
Etiketler: ≥ %90 Easy, ≥ %65 Medium, ≥ %45 Hard, altı Expert.

- **Paketin beşlisi:** Her temada bir öncekinden kesin olarak daha zor: yaklaşık %100 → %90 → %75 → %58 → %42.
  Son bölüm her temada Expert.
- **Zorluğu artıranlar:** büyüyen ızgara, artan renk sayısı, daralan açık kenarlar (all → sides → bottom), artan
  `shuffle` ve düşen `targetWinRate`. Gerektiğinde slot sayısı da düşürüldü (Frog: 4 slot).
- **Tema sırası:** Bütün temada kazanma oranı hiç artmıyor. Araç yeni bölümleri eski bölümlerin arasına bu kurala
  göre yerleştiriyor. Eşitlikte önce eski bölüm geliyor, eski bölümlerin kendi aralarındaki sırası korunuyor. Bu
  yüzden her temanın ilk bölümü (ve kapağı) aynı kaldı.
- **Rakamlar ve harfler:** Paketleri `"themeOrder": "pack"` ile temayı kendi sırasıyla (0 … 9, A … Z) diziyor. Zorluk
  0'dan 9'a kesin olarak, A'dan Z'ye hiç düşmeden artıyor (§3.1, §3.2).
- **Bölüm adları:** Oyundaki ve raftaki her bölümün adı başka hiçbir bölümünkiyle aynı değil (büyük/küçük harf
  ayırmadan; `StarterPackTests.EveryLevelHasANameOfItsOwn`). Bunun için Space'in roketi **Space Rocket**, Instruments'ın
  üçgeni **Music Triangle**, Elements'in cıvası **Mercury (Hg)**, Spacecraft'ın kargo gemisi **Space Freighter** oldu
  (Cars'ın Rocket'ı, Geometry'nin Triangle'ı, Planets'in Mercury'si ve Boats'un Cargo Ship'i adlarını korudu).

### 3.1 Rakamlar 0–9 (cube-hunt'ın sayı bölümleri)

Resimler cube-hunt'la birebir aynı; açık kenar (alt) ve `shuffle 1` de onunki. cube-hunt bütün rakamlara aynı hedefi
veriyor (0,6). Bu ayarla zorluk 0–9 arasında karışık çıkıyor (Medium/Hard). Burada yalnızca `seed` ve
`targetWinRate` seçildi; böylece Numbers teması 0'da kolay başlayıp 9'da uzmana çıkıyor:
%100 → %96 → %92 → %88 → %83 → %75 → %67 → %58 → %50 → %38.

Yeni tasarım eski sayı bölümlerinin yerini aldı:

- `number-1` … `number-8` dosyaları aynı adla ve yayın kilidindeki aynı yerleriyle yeniden yazıldı. Kilitteki parmak
  izleri güncellendi.
- `number-0` (`level-45`) ve `number-9` (`level-46`) eklendi.

Bu, aracın `--replace` seçeneğiyle ve bilerek yapıldı:

```bash
dotnet run --project Tools/dotnet/CubeHaul.LevelPack -- build LevelSources/numbers/pack.json --replace
```

Bu seçenek olmadan araç, yayınlanmış bir bölüm farklı çıkınca hâlâ durur. Kayıtlar bölüm kimliğini tuttuğu için eski
ilerleme bozulmaz: bitirilmiş bir rakam bölümü bitirilmiş sayılır, yalnızca resmi yeni.
- **Eski kayıtlar:** Kayıt bölüm kimliklerini tutuyor, sırayı tutmuyor (Görev 19). Tamamlanmış bölümler açık
  kalıyor; araya giren yeni bir bölüm, önceki bölüm tamamlanmışsa açık.

#### 3.1.1 Sayılar 10–99

Numbers teması sonradan 0'dan 99'a 100 bölüme çıktı (`number-10` … `number-99`, adları "Number 10" … "Number 99").

- **Resim:** Rakamlarla aynı tarzda (`draw_numbers.py`): koyu zemin, iki 5×7 glif yan yana, her glif pikseli 4×4 küp,
  aralarında bir glif pikseli boşluk, her kenardan 6 küp içeride: 56×40 tahta. Renk bantları sayıyla dönüyor
  (`(n + o) % 5`). 0–9'un resimleri piksel piksel aynı kaldı.
- **Zorluk:** 0'dan 99'a tek bir eğri: %100'den %32 civarına. 100 bölüm 24 oyunla ölçülen basamaklardan fazla olduğu
  için komşu bölümler aynı basamakta olabiliyor; hiçbiri öncekinden kolay değil. Bu yüzden 0–9'un ayarları yeniden
  seçildi (`build --replace`; resimleri aynı, açık kenarları cube-hunt'ınki gibi alt), kilitteki
  girdileri yerinde güncellendi ve beş zorlukları `tiers --redo` ile yeniden üretildi. Bütün sayılar yalnızca alt
  kenardan açılıyor; dikkatli oyuncu her tepsiyi ek slotsuz kazanıyor.


### Animals

İlk sekiz bölüm (cube-hunt'ın Fish, Rubber Duck ve Cat'i, başlangıç paketinin beşi) değişmedi; aralarına zorluklarına
göre 16 hayvan daha eklendi, tema 24 bölüm (`Tools/level-art/draw_animals.py`, kaynaklar `LevelSources/animals/`).

- **Tahta:** Yeni hayvanlar 44×36: açık mavi gökyüzü (`#cdeefd`, palet rengi 0) ve altta bir şerit çimen; 1584 küp,
  6–9 renk.
- **Hayvanlar:** Armadillo, korgi, aksolotl, mirket, bukalemun, ornitorenk, pelikan, deniz papağanı, kızıl panda, lemur,
  deniz gergedanı, sinek kuşu, ağaçkakan, kobay, sincap ve tukan. Hiçbiri Zoo, Sea Life ya da Emojis temalarında
  aynı adla yok.
- **Zorluk:** Hiçbir bölüm öncekinden kolay değil, aynı basamakta en çok iki bölüm var; Fox (%42, Expert) temayı
  kapatıyor. Dikkatli oyuncu her tepsiyi ek slotsuz kazanıyor.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Firefly, Dragonfly, Praying Mantis, Stag Beetle, Flying Squirrel,
  Wombat, Sugar Glider, Echidna, Kingfisher, Shoebill), `LevelsToBeAdded/animals/` paketinden; dosyaları raftakilerden
  sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%96); eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı
  kademede ikiden fazla bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | Fish | `level-11-fish.level.json` | 44×32 | 1408 | 9 | all | 5 | 70 | %100 | Easy |
| 2 | **Chick** | `level-20-chick.level.json` | 40×36 | 1440 | 9 | all | 5 | 63 | %100 | Easy |
| 3 | **Firefly** | `level-3306-animal-firefly.level.json` | 32×26 | 309 | 3 | all | 5 | 28 | %100 | Easy |
| 4 | **Praying Mantis** | `level-3308-animal-praying-mantis.level.json` | 44×36 | 1584 | 6 | all | 5 | 70 | %100 | Easy |
| 5 | **Flying Squirrel** | `level-3310-animal-flying-squirrel.level.json` | 44×36 | 1584 | 8 | all | 5 | 72 | %100 | Easy |
| 6 | **Wombat** | `level-3311-animal-wombat.level.json` | 44×36 | 1584 | 8 | all | 5 | 68 | %100 | Easy |
| 7 | **Echidna** | `level-3313-animal-echidna.level.json` | 44×36 | 1584 | 7 | all | 5 | 68 | %100 | Easy |
| 8 | **Armadillo** | `level-2503-animal-armadillo.level.json` | 44×36 | 1584 | 6 | all | 5 | 64 | %96 | Easy |
| 9 | **Corgi** | `level-2504-animal-corgi.level.json` | 44×36 | 1584 | 7 | all | 5 | 65 | %96 | Easy |
| 10 | **Dragonfly** | `level-3307-animal-dragonfly.level.json` | 44×36 | 1584 | 8 | all | 5 | 66 | %96 | Easy |
| 11 | **Stag Beetle** | `level-3309-animal-stag-beetle.level.json` | 44×36 | 1584 | 7 | all | 5 | 67 | %96 | Easy |
| 12 | **Sugar Glider** | `level-3312-animal-sugar-glider.level.json` | 44×36 | 1584 | 8 | all | 5 | 63 | %96 | Easy |
| 13 | **Kingfisher** | `level-3314-animal-kingfisher.level.json` | 44×36 | 1584 | 10 | all | 5 | 61 | %96 | Easy |
| 14 | **Shoebill** | `level-3315-animal-shoebill.level.json` | 44×36 | 1584 | 9 | all | 5 | 61 | %96 | Easy |
| 15 | **Frog** | `level-21-frog.level.json` | 44×34 | 1496 | 8 | all | 4 | 55 | %92 | Easy |
| 16 | **Axolotl** | `level-2505-animal-axolotl.level.json` | 44×36 | 1584 | 6 | all | 5 | 62 | %92 | Easy |
| 17 | **Meerkat** | `level-2506-animal-meerkat.level.json` | 44×36 | 1584 | 7 | all | 5 | 71 | %88 | Medium |
| 18 | **Chameleon** | `level-2507-animal-chameleon.level.json` | 44×36 | 1584 | 7 | all | 5 | 70 | %88 | Medium |
| 19 | **Platypus** | `level-2508-animal-platypus.level.json` | 44×36 | 1584 | 7 | all | 5 | 64 | %83 | Medium |
| 20 | **Pelican** | `level-2509-animal-pelican.level.json` | 44×36 | 1584 | 9 | all | 5 | 64 | %83 | Medium |
| 21 | **Puffin** | `level-2510-animal-puffin.level.json` | 44×36 | 1584 | 8 | all | 5 | 65 | %79 | Medium |
| 22 | **Turtle** | `level-22-turtle.level.json` | 46×32 | 1472 | 8 | sides | 5 | 64 | %75 | Medium |
| 23 | **Red Panda** | `level-2511-animal-red-panda.level.json` | 44×36 | 1584 | 6 | all | 5 | 60 | %75 | Medium |
| 24 | Rubber Duck | `level-08-rubber-duck.level.json` | 43×43 | 1849 | 6 | bottom | 5 | 60 | %71 | Medium |
| 25 | **Lemur** | `level-2512-animal-lemur.level.json` | 44×36 | 1584 | 7 | all | 5 | 64 | %71 | Medium |
| 26 | **Narwhal** | `level-2513-animal-narwhal.level.json` | 44×36 | 1584 | 8 | all | 5 | 65 | %67 | Medium |
| 27 | **Hummingbird** | `level-2514-animal-hummingbird.level.json` | 44×36 | 1584 | 8 | all | 5 | 67 | %67 | Medium |
| 28 | **Woodpecker** | `level-2515-animal-woodpecker.level.json` | 44×36 | 1584 | 8 | all | 5 | 66 | %62 | Hard |
| 29 | **Guinea Pig** | `level-2516-animal-guinea-pig.level.json` | 44×36 | 1584 | 8 | all | 5 | 66 | %62 | Hard |
| 30 | **Penguin** | `level-23-penguin.level.json` | 36×44 | 1584 | 7 | bottom | 5 | 63 | %58 | Hard |
| 31 | **Squirrel** | `level-2517-animal-squirrel.level.json` | 44×36 | 1584 | 8 | all | 5 | 67 | %54 | Hard |
| 32 | **Toucan** | `level-2518-animal-toucan.level.json` | 44×36 | 1584 | 9 | all | 5 | 66 | %50 | Hard |
| 33 | Cat | `level-05-cat.level.json` | 43×43 | 1849 | 6 | bottom | 5 | 64 | %42 | Expert |
| 34 | **Fox** | `level-24-fox.level.json` | 46×36 | 1656 | 9 | bottom | 5 | 67 | %42 | Expert |

### Nature

Strawberry ve Watermelon Fruits temasına (§3.11; Strawberry sonradan emekliye ayrıldı), Ice Cream Food temasına (§3.14) taşındı; Nature Leaf ile başlıyor.
Kalan dokuz bölüm (cube-hunt'ın Mushroom, Sunset ve Ringed Planet'i, Tulip ile başlangıç paketinin beşi) değişmedi;
aralarına zorluklarına göre 15 doğa manzarası daha eklendi, tema 24 bölüm (`Tools/level-art/draw_nature.py`, kaynaklar
`LevelSources/nature/`).

- **Tahta:** Yeni manzaralar 44×36: açık mavi gökyüzü (`#cdeefd`, palet rengi 0), çoğunda altta çimen; 1584 küp, 5–8
  renk.
- **Manzaralar:** Gayzer, buzul, kanyon, şelale, buzdağı, mağara, meşe palamudu, çam kozalağı, koza, vaha, kaplıca,
  ağaç kütüğü, jeot, çakıl taşları ve bal peteği. Hiçbiri Sky, Weather, Plants ya da Emojis temalarında aynı adla yok.
- **Zorluk:** Hiçbir bölüm öncekinden kolay değil, aynı basamakta en çok iki bölüm var; Sunflower (%42, Expert) temayı
  kapatıyor. Dikkatli oyuncu her tepsiyi ek slotsuz kazanıyor.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Tide Pool, Basalt Columns, Sea Arch, Blue Hole, Salt Flat, Meander, Ice
  Cave, Wind-Sculpted Dunes, Coral Atoll, Hoodoo Spires), `LevelsToBeAdded/nature/` paketinden; dosyaları
  raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%96);
  eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy
  olduğundan aynı kademede ikiden fazla bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Leaf** | `level-25-leaf.level.json` | 36×40 | 1440 | 7 | all | 5 | 68 | %100 | Easy |
| 2 | **Geyser** | `level-2519-nature-geyser.level.json` | 44×36 | 1584 | 7 | all | 5 | 70 | %100 | Easy |
| 3 | **Basalt Columns** | `level-3317-nature-basalt-columns.level.json` | 44×36 | 1584 | 7 | all | 5 | 68 | %100 | Easy |
| 4 | **Ice Cave** | `level-3322-nature-ice-cave.level.json` | 44×36 | 1584 | 6 | all | 5 | 69 | %100 | Easy |
| 5 | **Glacier** | `level-2520-nature-glacier.level.json` | 44×36 | 1584 | 5 | all | 5 | 69 | %96 | Easy |
| 6 | **Canyon** | `level-2521-nature-canyon.level.json` | 44×36 | 1584 | 7 | all | 5 | 64 | %96 | Easy |
| 7 | **Tide Pool** | `level-3316-nature-tide-pool.level.json` | 44×36 | 1584 | 7 | all | 5 | 68 | %96 | Easy |
| 8 | **Sea Arch** | `level-3318-nature-sea-arch.level.json` | 44×36 | 1584 | 7 | all | 5 | 57 | %96 | Easy |
| 9 | **Blue Hole** | `level-3319-nature-blue-hole.level.json` | 44×36 | 1584 | 7 | all | 5 | 58 | %96 | Easy |
| 10 | **Salt Flat** | `level-3320-nature-salt-flat.level.json` | 44×36 | 1584 | 7 | all | 5 | 59 | %96 | Easy |
| 11 | **Meander** | `level-3321-nature-meander.level.json` | 44×36 | 1584 | 6 | all | 5 | 66 | %96 | Easy |
| 12 | **Wind-Sculpted Dunes** | `level-3323-nature-wind-sculpted-dunes.level.json` | 44×36 | 1584 | 7 | all | 5 | 54 | %96 | Easy |
| 13 | **Coral Atoll** | `level-3324-nature-coral-atoll.level.json` | 44×36 | 1584 | 8 | all | 5 | 66 | %96 | Easy |
| 14 | **Hoodoo Spires** | `level-3325-nature-hoodoo-spires.level.json` | 44×36 | 1584 | 8 | all | 5 | 66 | %96 | Easy |
| 15 | **Waterfall** | `level-2522-nature-waterfall.level.json` | 44×36 | 1584 | 6 | all | 5 | 56 | %92 | Easy |
| 16 | **Iceberg** | `level-2523-nature-iceberg.level.json` | 44×36 | 1584 | 6 | all | 5 | 56 | %92 | Easy |
| 17 | **Tulip** | `level-26-tulip.level.json` | 34×44 | 1496 | 8 | all | 5 | 65 | %88 | Medium |
| 18 | **Cave** | `level-2524-nature-cave.level.json` | 44×36 | 1584 | 5 | all | 5 | 57 | %88 | Medium |
| 19 | Mushroom | `level-02-mushroom.level.json` | 36×36 | 1296 | 6 | bottom | 5 | 61 | %83 | Medium |
| 20 | **Acorn** | `level-2525-nature-acorn.level.json` | 44×36 | 1584 | 7 | all | 5 | 59 | %83 | Medium |
| 21 | Cactus | `level-06-cactus.level.json` | 40×43 | 1720 | 6 | bottom | 5 | 72 | %79 | Medium |
| 22 | **Pinecone** | `level-2526-nature-pinecone.level.json` | 44×36 | 1584 | 6 | all | 5 | 58 | %79 | Medium |
| 23 | **Pine Tree** | `level-27-pine-tree.level.json` | 40×46 | 1840 | 7 | bottom | 5 | 67 | %75 | Medium |
| 24 | **Cocoon** | `level-2527-nature-cocoon.level.json` | 44×36 | 1584 | 7 | all | 5 | 67 | %71 | Medium |
| 25 | **Oasis** | `level-2528-nature-oasis.level.json` | 44×36 | 1584 | 7 | all | 5 | 66 | %71 | Medium |
| 26 | **Hot Spring** | `level-2529-nature-hot-spring.level.json` | 44×36 | 1584 | 7 | all | 5 | 65 | %67 | Medium |
| 27 | **Tree Stump** | `level-2530-nature-tree-stump.level.json` | 44×36 | 1584 | 7 | all | 5 | 67 | %62 | Hard |
| 28 | **Geode** | `level-2531-nature-geode.level.json` | 44×36 | 1584 | 7 | all | 5 | 65 | %62 | Hard |
| 29 | **Rainbow** | `level-28-rainbow.level.json` | 48×30 | 1440 | 9 | bottom | 5 | 67 | %58 | Hard |
| 30 | **Pebbles** | `level-2532-nature-pebbles.level.json` | 44×36 | 1584 | 8 | all | 5 | 71 | %58 | Hard |
| 31 | Sunset | `level-03-sunset.level.json` | 36×36 | 1296 | 6 | bottom | 5 | 49 | %54 | Hard |
| 32 | Ringed Planet | `level-04-ringed-planet.level.json` | 46×46 | 2116 | 6 | bottom | 5 | 66 | %50 | Hard |
| 33 | **Honeycomb** | `level-2533-nature-honeycomb.level.json` | 44×36 | 1584 | 8 | all | 5 | 66 | %46 | Hard |
| 34 | **Sunflower** | `level-29-sunflower.level.json` | 36×46 | 1656 | 8 | bottom | 5 | 68 | %42 | Expert |

### Cars

İlk sekiz bölüm (cube-hunt'ın Car, Bus ve Rocket'ı, başlangıç paketinin beşi) değişmedi; aralarına zorluklarına göre
16 araç daha eklendi, tema 24 bölüm (`Tools/level-art/draw_cars.py`, kaynaklar `LevelSources/cars/`).

- **Tahta:** Yeni araçlar 48×48: açık mavi gökyüzü (`#cde9fb`, palet rengi 0) ve altta yol (kum tepesinde, karda ya
  da golf sahasında başka zemin); 2304 küp, 7–11 renk.
- **48×48:** Resimler 48×36 çizildi; `Tools/level-art/pad_to_48x48.py` 16'sının da üstüne 6 satır gökyüzü, altına 6
  satır yol ekledi (§1.2).
- **Araçlar:** Kum arabası, kar motosikleti, ATV, cip, posta kamyoneti, okul otobüsü, tanker, iki katlı otobüs, golf
  arabası, klasik otomobil, yol süpürge aracı, limuzin, dondurma kamyoneti, çekici, üstü açık araba ve araç taşıyıcı tır.
  Hiçbiri Land Vehicles ya da Construction temalarında yok.
- **Zorluk:** Hiçbir bölüm öncekinden kolay değil, aynı basamakta en çok iki bölüm var; Race Car (%42, Expert) temayı
  kapatıyor. Dikkatli oyuncu her tepsiyi ek slotsuz kazanıyor.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (City Microcar, Classic Station Wagon, Sidecar Motorcycle, Racing
  Service Van, Long-Nose Semi, Pickup and Trailer, Road Line Painter, Three-Wheel Delivery Truck, Amphibious Car,
  Single-Cab Track Maintainer), `LevelsToBeAdded/cars/` paketinden; dosyaları raftakilerden sonraki numaralarla.
  Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %96–%33); eski bölümlerin dosyaları ve kendi
  aralarındaki sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı kademede ikiden fazla
  bölüm yan yana gelebiliyor.
  Temayı artık bu eklemeden **Single-Cab Track Maintainer** (%33) kapatıyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | Car | `level-12-car.level.json` | 46×28 | 1288 | 11 | all | 5 | 71 | %100 | Easy |
| 2 | **Scooter** | `level-30-scooter.level.json` | 40×30 | 1200 | 9 | all | 5 | 63 | %100 | Easy |
| 3 | Bus | `level-13-bus.level.json` | 48×30 | 1440 | 10 | sides | 5 | 62 | %96 | Easy |
| 4 | **Dune Buggy** | `level-2534-vehicle-dune-buggy.level.json` | 48×48 | 2304 | 7 | all | 5 | 73 | %96 | Easy |
| 5 | **City Microcar** | `level-3326-vehicle-city-microcar.level.json` | 48×48 | 2304 | 9 | all | 5 | 72 | %96 | Easy |
| 6 | **Taxi** | `level-31-taxi.level.json` | 44×28 | 1232 | 8 | all | 5 | 57 | %92 | Easy |
| 7 | **Snowmobile** | `level-2535-vehicle-snowmobile.level.json` | 48×48 | 2304 | 10 | all | 5 | 70 | %92 | Easy |
| 8 | **Quad Bike** | `level-2536-vehicle-quad-bike.level.json` | 48×48 | 2304 | 7 | all | 5 | 63 | %88 | Medium |
| 9 | **Jeep** | `level-2537-vehicle-jeep.level.json` | 48×48 | 2304 | 8 | all | 5 | 74 | %88 | Medium |
| 10 | **Mail Truck** | `level-2538-vehicle-mail-truck.level.json` | 48×48 | 2304 | 8 | all | 5 | 66 | %83 | Medium |
| 11 | **School Bus** | `level-2539-vehicle-school-bus.level.json` | 48×48 | 2304 | 8 | all | 5 | 66 | %83 | Medium |
| 12 | **Tractor** | `level-32-tractor.level.json` | 44×34 | 1496 | 9 | sides | 5 | 70 | %79 | Medium |
| 13 | **Tanker Truck** | `level-2540-vehicle-tanker-truck.level.json` | 48×48 | 2304 | 8 | sides | 5 | 62 | %79 | Medium |
| 14 | **Double-Decker Bus** | `level-2541-vehicle-double-decker-bus.level.json` | 48×48 | 2304 | 8 | all | 5 | 59 | %75 | Medium |
| 15 | **Golf Cart** | `level-2542-vehicle-golf-cart.level.json` | 48×48 | 2304 | 8 | all | 5 | 70 | %75 | Medium |
| 16 | Rocket | `level-07-rocket.level.json` | 39×46 | 1794 | 6 | bottom | 5 | 65 | %71 | Medium |
| 17 | **Vintage Car** | `level-2543-vehicle-vintage-car.level.json` | 48×48 | 2304 | 8 | all | 5 | 70 | %71 | Medium |
| 18 | **Classic Station Wagon** | `level-3327-vehicle-classic-station-wagon.level.json` | 48×48 | 2304 | 9 | all | 5 | 65 | %71 | Medium |
| 19 | **Street Sweeper** | `level-2544-vehicle-street-sweeper.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 66 | %67 | Medium |
| 20 | **Limousine** | `level-2545-vehicle-limousine.level.json` | 48×48 | 2304 | 9 | all | 5 | 77 | %67 | Medium |
| 21 | **Ice Cream Truck** | `level-2546-vehicle-ice-cream-truck.level.json` | 48×48 | 2304 | 9 | all | 5 | 68 | %62 | Hard |
| 22 | **Sidecar Motorcycle** | `level-3328-vehicle-sidecar-motorcycle.level.json` | 48×48 | 2304 | 9 | all | 5 | 66 | %62 | Hard |
| 23 | **Fire Truck** | `level-33-fire-truck.level.json` | 50×30 | 1500 | 11 | bottom | 5 | 60 | %58 | Hard |
| 24 | **Tow Truck** | `level-2547-vehicle-tow-truck.level.json` | 48×48 | 2304 | 9 | all | 5 | 73 | %58 | Hard |
| 25 | **Convertible** | `level-2548-vehicle-convertible.level.json` | 48×48 | 2304 | 10 | bottom | 5 | 63 | %54 | Hard |
| 26 | **Racing Service Van** | `level-3329-vehicle-racing-service-van.level.json` | 48×48 | 2304 | 9 | sides | 5 | 73 | %54 | Hard |
| 27 | **Car Transporter** | `level-2549-vehicle-car-transporter.level.json` | 48×48 | 2304 | 11 | all | 5 | 73 | %50 | Hard |
| 28 | **Long-Nose Semi** | `level-3330-vehicle-long-nose-semi.level.json` | 48×48 | 2304 | 9 | all | 5 | 66 | %50 | Hard |
| 29 | **Pickup and Trailer** | `level-3331-vehicle-pickup-and-trailer.level.json` | 48×48 | 2304 | 9 | sides | 5 | 68 | %46 | Hard |
| 30 | **Road Line Painter** | `level-3332-vehicle-road-line-painter.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 69 | %46 | Hard |
| 31 | **Race Car** | `level-34-race-car.level.json` | 50×28 | 1400 | 10 | bottom | 5 | 69 | %42 | Expert |
| 32 | **Three-Wheel Delivery Truck** | `level-3333-vehicle-three-wheel-delivery-truck.level.json` | 48×48 | 2304 | 10 | sides | 5 | 73 | %42 | Expert |
| 33 | **Amphibious Car** | `level-3334-vehicle-amphibious-car.level.json` | 48×48 | 2304 | 9 | bottom | 5 | 74 | %38 | Expert |
| 34 | **Single-Cab Track Maintainer** | `level-3335-vehicle-single-cab-track-maintainer.level.json` | 48×48 | 2304 | 9 | bottom | 5 | 72 | %33 | Expert |

### Letters

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Letter A** | `level-14-letter-a.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 70 | %100 | Easy |
| 2 | **Letter B** | `level-15-letter-b.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 74 | %96 | Easy |
| 3 | **Letter C** | `level-16-letter-c.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 73 | %96 | Easy |
| 4 | **Letter D** | `level-35-letter-d.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 71 | %92 | Easy |
| 5 | **Letter E** | `level-36-letter-e.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 67 | %92 | Easy |
| 6 | **Letter F** | `level-37-letter-f.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 66 | %88 | Medium |
| 7 | **Letter G** | `level-38-letter-g.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 71 | %83 | Medium |
| 8 | **Letter H** | `level-39-letter-h.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 70 | %83 | Medium |
| 9 | **Letter I** | `level-47-letter-i.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 67 | %79 | Medium |
| 10 | **Letter J** | `level-48-letter-j.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 73 | %79 | Medium |
| 11 | **Letter K** | `level-49-letter-k.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 74 | %75 | Medium |
| 12 | **Letter L** | `level-50-letter-l.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 70 | %71 | Medium |
| 13 | **Letter M** | `level-51-letter-m.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 72 | %71 | Medium |
| 14 | **Letter N** | `level-52-letter-n.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 72 | %67 | Medium |
| 15 | **Letter O** | `level-53-letter-o.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 66 | %67 | Medium |
| 16 | **Letter P** | `level-54-letter-p.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 69 | %62 | Hard |
| 17 | **Letter Q** | `level-55-letter-q.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 70 | %58 | Hard |
| 18 | **Letter R** | `level-56-letter-r.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 71 | %58 | Hard |
| 19 | **Letter S** | `level-57-letter-s.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 68 | %54 | Hard |
| 20 | **Letter T** | `level-58-letter-t.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 66 | %54 | Hard |
| 21 | **Letter U** | `level-59-letter-u.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 69 | %50 | Hard |
| 22 | **Letter V** | `level-60-letter-v.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 69 | %46 | Hard |
| 23 | **Letter W** | `level-61-letter-w.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 72 | %46 | Hard |
| 24 | **Letter X** | `level-62-letter-x.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 66 | %42 | Expert |
| 25 | **Letter Y** | `level-63-letter-y.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 70 | %42 | Expert |
| 26 | **Letter Z** | `level-64-letter-z.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 66 | %38 | Expert |

### Numbers

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Number 0** | `level-45-number-0.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 73 | %100 | Easy |
| 2 | **Number 1** | `level-17-number-1.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 70 | %96 | Easy |
| 3 | **Number 2** | `level-18-number-2.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 68 | %92 | Easy |
| 4 | **Number 3** | `level-19-number-3.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 72 | %88 | Medium |
| 5 | **Number 4** | `level-40-number-4.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 68 | %83 | Medium |
| 6 | **Number 5** | `level-41-number-5.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 74 | %75 | Medium |
| 7 | **Number 6** | `level-42-number-6.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 71 | %67 | Medium |
| 8 | **Number 7** | `level-43-number-7.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 67 | %58 | Hard |
| 9 | **Number 8** | `level-44-number-8.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 68 | %50 | Hard |
| 10 | **Number 9** | `level-46-number-9.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 72 | %38 | Expert |

### 3.2 Harfler A–Z (cube-hunt'ın harf bölümleri)

Rakamlarla aynı yol: resimler cube-hunt'la birebir aynı (İngiliz alfabesinin 26 harfi; renk bantları harfin sırasıyla
dönüyor), açık kenar alt, `shuffle 1`; yalnızca `seed` ve `targetWinRate` seçildi.

- **Zorluk:** A'da kolay (%100) başlayıp Z'de uzmanda (%38) bitiyor.
- **Neden aynı kademede harfler var:** Zorluk 24 rastgele oyunla ölçülüyor, bu da yaklaşık 16 kademe veriyor. 26 harfin
  her biri bir öncekinden zor olamıyor. Zorluk hiç düşmüyor ve en fazla iki komşu harf aynı kademede.
- **Eski harfler:** `letter-a` … `letter-h` aynı dosyalarda ve kilitteki aynı yerlerinde yeniden yazıldı (`--replace`).
  `letter-i` … `letter-z` (`level-47` … `level-64`) eklendi.
- **Başlangıç paketi:** Harflerini bıraktı; 15 bölümü kaldı.
- **Tema menüsü:** 26 karo dokuz sıra tutuyor, ekrana sığmıyor. Bu yüzden bir temanın bölüm sayfası artık başlığın
  altında dikey kaydırılıyor (`ThemeMenuView.LevelScroll`).

```bash
dotnet run --project Tools/dotnet/CubeHaul.LevelPack -- build LevelSources/letters/pack.json --replace
```

### 3.3 Math: matematik işaretleri

Math teması 24 bölüm: artıdan türeve kadar birer matematik işareti, kara tahtada. Rakam ve harf bölümlerinin üslubunda
çizildi (`Tools/level-art/draw_math.py`, kaynaklar `LevelSources/math/`):

- 40×40 tahta, koyu yeşil zemin (`#1f3a33`, palet rengi 0), 1600 küp.
- İşaretin 16×16'lık glifi; her glif pikseli 2×2 küp, sol üstten 4 küp içeride.
- Üç yatay tebeşir rengi bandı (glif satırları 0–4, 5–10, 11–15); renkler bölümle altı tebeşir rengi arasında dönüyor.
  Eksi gibi tek banda düşen işaretlerde renk sayısı az.

Sıralama en sade işaretten en kalabalığa ve kolaydan uzmana (`themeOrder: "pack"`). Ayarlar her basamağın hedefine en
yakın, dikkatli oyuncunun ek slotsuz kazandığı tepsiyle seçildi.

- **Eklenenler:** Sonradan eklenen 12 bölüm (Therefore, Plus-Minus, Not Equal, Less Than, Greater Than, Fraction,
  Parentheses, Approximately Equal, Exponent, Angle, Factorial ve Empty Set), eskilerin arasına zorluklarına göre
  yerleştirildi; eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, kazanma oranı %100 ile %38 arasında. Hiçbir bölüm
  öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Greater Than or Equal, Less Than or Equal, Cube Root, Proportional To,
  Product Operator, Element Of, Intersection, Union, Subset, Logical Not), `LevelsToBeAdded/math/` paketinden;
  dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları
  %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin
  çoğu Easy olduğundan aynı kademede ikiden fazla bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Plus** | `level-65-math-plus.level.json` | 40×40 | 1600 | 4 | all | 5 | 70 | %100 | Easy |
| 2 | **Less Than or Equal** | `level-3357-math-less-than-or-equal.level.json` | 40×40 | 1600 | 4 | all | 5 | 71 | %100 | Easy |
| 3 | **Proportional To** | `level-3359-math-proportional-to.level.json` | 40×40 | 1600 | 4 | all | 5 | 68 | %100 | Easy |
| 4 | **Union** | `level-3363-math-union.level.json` | 40×40 | 1600 | 4 | all | 5 | 72 | %100 | Easy |
| 5 | **Subset** | `level-3364-math-subset.level.json` | 40×40 | 1600 | 4 | all | 5 | 67 | %100 | Easy |
| 6 | **Logical Not** | `level-3365-math-logical-not.level.json` | 40×40 | 1600 | 4 | all | 5 | 68 | %100 | Easy |
| 7 | **Minus** | `level-66-math-minus.level.json` | 40×40 | 1600 | 2 | all | 5 | 52 | %96 | Easy |
| 8 | **Therefore** | `level-2550-math-therefore.level.json` | 40×40 | 1600 | 4 | all | 5 | 62 | %96 | Easy |
| 9 | **Greater Than or Equal** | `level-3356-math-greater-than-or-equal.level.json` | 40×40 | 1600 | 4 | all | 5 | 57 | %96 | Easy |
| 10 | **Cube Root** | `level-3358-math-cube-root.level.json` | 40×40 | 1600 | 4 | all | 5 | 59 | %96 | Easy |
| 11 | **Product Operator** | `level-3360-math-product.level.json` | 40×40 | 1600 | 4 | all | 5 | 59 | %96 | Easy |
| 12 | **Element Of** | `level-3361-math-element-of.level.json` | 40×40 | 1600 | 4 | all | 5 | 54 | %96 | Easy |
| 13 | **Intersection** | `level-3362-math-intersection.level.json` | 40×40 | 1600 | 4 | all | 5 | 59 | %96 | Easy |
| 14 | **Times** | `level-67-math-times.level.json` | 40×40 | 1600 | 4 | all | 5 | 68 | %92 | Easy |
| 15 | **Plus-Minus** | `level-2551-math-plus-minus.level.json` | 40×40 | 1600 | 4 | all | 5 | 62 | %92 | Easy |
| 16 | **Divide** | `level-68-math-divide.level.json` | 40×40 | 1600 | 4 | all | 5 | 63 | %88 | Medium |
| 17 | **Not Equal** | `level-2552-math-not-equal.level.json` | 40×40 | 1600 | 4 | all | 5 | 63 | %88 | Medium |
| 18 | **Equals** | `level-69-math-equals.level.json` | 40×40 | 1600 | 4 | all | 5 | 60 | %83 | Medium |
| 19 | **Less Than** | `level-2553-math-less-than.level.json` | 40×40 | 1600 | 4 | all | 5 | 53 | %83 | Medium |
| 20 | **Percent** | `level-70-math-percent.level.json` | 40×40 | 1600 | 4 | all | 5 | 64 | %79 | Medium |
| 21 | **Greater Than** | `level-2554-math-greater-than.level.json` | 40×40 | 1600 | 4 | all | 5 | 67 | %79 | Medium |
| 22 | **Square Root** | `level-71-math-square-root.level.json` | 40×40 | 1600 | 4 | all | 5 | 61 | %75 | Medium |
| 23 | **Fraction** | `level-2555-math-fraction.level.json` | 40×40 | 1600 | 4 | all | 5 | 59 | %75 | Medium |
| 24 | **Parentheses** | `level-2556-math-parentheses.level.json` | 40×40 | 1600 | 4 | all | 5 | 61 | %71 | Medium |
| 25 | **Approximately Equal** | `level-2557-math-approximately-equal.level.json` | 40×40 | 1600 | 4 | all | 5 | 68 | %71 | Medium |
| 26 | **Pi** | `level-72-math-pi.level.json` | 40×40 | 1600 | 4 | all | 5 | 69 | %67 | Medium |
| 27 | **Exponent** | `level-2558-math-exponent.level.json` | 40×40 | 1600 | 4 | all | 5 | 67 | %62 | Hard |
| 28 | **Infinity** | `level-73-math-infinity.level.json` | 40×40 | 1600 | 4 | all | 5 | 63 | %58 | Hard |
| 29 | **Angle** | `level-2559-math-angle.level.json` | 40×40 | 1600 | 4 | all | 5 | 63 | %58 | Hard |
| 30 | **Factorial** | `level-2560-math-factorial.level.json` | 40×40 | 1600 | 4 | all | 5 | 68 | %54 | Hard |
| 31 | **Sigma** | `level-74-math-sigma.level.json` | 40×40 | 1600 | 4 | all | 5 | 69 | %50 | Hard |
| 32 | **Empty Set** | `level-2561-math-empty-set.level.json` | 40×40 | 1600 | 4 | all | 5 | 64 | %46 | Hard |
| 33 | **Integral** | `level-75-math-integral.level.json` | 40×40 | 1600 | 4 | bottom | 5 | 62 | %42 | Expert |
| 34 | **Derivative** | `level-76-math-derivative.level.json` | 40×40 | 1600 | 4 | all | 5 | 73 | %38 | Expert |

```bash
python3 Tools/level-art/draw_math.py LevelSources/math
dotnet run --project Tools/dotnet/CubeHaul.LevelPack -- build LevelSources/math/pack.json
dotnet run --project Tools/dotnet/CubeHaul.LevelPack -- tiers
dotnet run --project Tools/dotnet/CubeHaul.LevelPack -- previews
```

Tema `themes.json`'da Numbers'tan sonra geliyor ve 2 Numbers bölümüyle açılıyor; kapağı Plus. Tema menüsü altı ya da daha
çok kartı sığdırmak için kartları alçaltıyor (§3.4).

### 3.4 Geometry: geometrik şekiller

Geometry teması 24 bölüm: daireden piramide birer geometrik şekil, mavi bir teknik çizim (blueprint) üzerinde
(`Tools/level-art/draw_geometry.py`, kaynaklar `LevelSources/geometry/`):

- 40×40 tahta, mavi zemin (`#1b3a5c`, palet rengi 0), 1600 küp.
- Düz şekiller açık renk tek küplük bir çizgiyle çevrili; içleri üç yatay renk bandında (şeklin üst, orta, alt üçte biri).
- Cisimler (küp, piramit) bant yerine üç tonda yüzlerini gösteriyor; piramidin üçüncü tonu yerdeki gölgesi.
- Renkler bölümle altı renk arasında dönüyor; her bölüm 5 renk.

Sıralama en sade şekilden en karmaşığa ve kolaydan uzmana (`themeOrder: "pack"`).

- **Eklenenler:** Sonradan eklenen 12 bölüm (Semicircle, Trapezoid, Parallelogram, Cross Shape, Heptagon, Decagon, Heart
  Shape, Sphere, Cylinder, Cone, Triangular Prism ve Torus), eskilerin arasına zorluklarına göre yerleştirildi; eski
  bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, kazanma oranı %100 ile %38 arasında. Hiçbir bölüm
  öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Nonagon, Dodecagon, Annulus, Three-Petal Rose, Cube Net, Regular
  Tetrahedron, Octahedron, Ellipse Foci, Hemisphere Section, Regular Icosahedron), `LevelsToBeAdded/geometry/`
  paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma
  oranları %96–%96); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 34 bölüm.
  Eklenenlerin çoğu Easy olduğundan aynı kademede ikiden fazla bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Circle** | `level-77-geometry-circle.level.json` | 40×40 | 1600 | 5 | all | 5 | 66 | %100 | Easy |
| 2 | **Square** | `level-78-geometry-square.level.json` | 40×40 | 1600 | 5 | all | 5 | 56 | %96 | Easy |
| 3 | **Semicircle** | `level-2562-geometry-semicircle.level.json` | 40×40 | 1600 | 5 | all | 5 | 59 | %96 | Easy |
| 4 | **Nonagon** | `level-3366-geometry-nonagon.level.json` | 40×40 | 1600 | 5 | all | 5 | 70 | %96 | Easy |
| 5 | **Dodecagon** | `level-3367-geometry-dodecagon.level.json` | 40×40 | 1600 | 5 | all | 5 | 61 | %96 | Easy |
| 6 | **Annulus** | `level-3368-geometry-annulus.level.json` | 40×40 | 1600 | 5 | all | 5 | 55 | %96 | Easy |
| 7 | **Three-Petal Rose** | `level-3369-geometry-three-petal-rose.level.json` | 40×40 | 1600 | 5 | all | 5 | 57 | %96 | Easy |
| 8 | **Cube Net** | `level-3370-geometry-cube-net.level.json` | 40×40 | 1600 | 5 | all | 5 | 63 | %96 | Easy |
| 9 | **Regular Tetrahedron** | `level-3371-geometry-tetrahedron.level.json` | 40×40 | 1600 | 5 | all | 5 | 67 | %96 | Easy |
| 10 | **Octahedron** | `level-3372-geometry-octahedron.level.json` | 40×40 | 1600 | 5 | all | 5 | 62 | %96 | Easy |
| 11 | **Ellipse Foci** | `level-3373-geometry-ellipse-foci.level.json` | 40×40 | 1600 | 5 | all | 5 | 71 | %96 | Easy |
| 12 | **Hemisphere Section** | `level-3374-geometry-hemisphere-section.level.json` | 40×40 | 1600 | 5 | all | 5 | 61 | %96 | Easy |
| 13 | **Regular Icosahedron** | `level-3375-geometry-icosahedron.level.json` | 40×40 | 1600 | 5 | all | 5 | 61 | %96 | Easy |
| 14 | **Triangle** | `level-79-geometry-triangle.level.json` | 40×40 | 1600 | 5 | all | 5 | 64 | %92 | Easy |
| 15 | **Trapezoid** | `level-2563-geometry-trapezoid.level.json` | 40×40 | 1600 | 5 | all | 5 | 57 | %92 | Easy |
| 16 | **Rectangle** | `level-80-geometry-rectangle.level.json` | 40×40 | 1600 | 5 | all | 5 | 65 | %88 | Medium |
| 17 | **Parallelogram** | `level-2564-geometry-parallelogram.level.json` | 40×40 | 1600 | 5 | all | 5 | 67 | %88 | Medium |
| 18 | **Diamond** | `level-81-geometry-diamond.level.json` | 40×40 | 1600 | 5 | all | 5 | 70 | %83 | Medium |
| 19 | **Cross Shape** | `level-2565-geometry-cross-shape.level.json` | 40×40 | 1600 | 5 | all | 5 | 64 | %83 | Medium |
| 20 | **Oval** | `level-82-geometry-oval.level.json` | 40×40 | 1600 | 5 | all | 5 | 66 | %79 | Medium |
| 21 | **Heptagon** | `level-2566-geometry-heptagon.level.json` | 40×40 | 1600 | 5 | all | 5 | 71 | %79 | Medium |
| 22 | **Pentagon** | `level-83-geometry-pentagon.level.json` | 40×40 | 1600 | 5 | all | 5 | 65 | %75 | Medium |
| 23 | **Decagon** | `level-2567-geometry-decagon.level.json` | 40×40 | 1600 | 5 | all | 5 | 60 | %75 | Medium |
| 24 | **Heart Shape** | `level-2568-geometry-heart-shape.level.json` | 40×40 | 1600 | 5 | all | 5 | 63 | %71 | Medium |
| 25 | **Sphere** | `level-2569-geometry-sphere.level.json` | 40×40 | 1600 | 5 | all | 5 | 62 | %71 | Medium |
| 26 | **Hexagon** | `level-84-geometry-hexagon.level.json` | 40×40 | 1600 | 5 | all | 5 | 56 | %67 | Medium |
| 27 | **Cylinder** | `level-2570-geometry-cylinder.level.json` | 40×40 | 1600 | 5 | all | 5 | 69 | %62 | Hard |
| 28 | **Cone** | `level-2571-geometry-cone.level.json` | 40×40 | 1600 | 5 | all | 5 | 58 | %62 | Hard |
| 29 | **Octagon** | `level-85-geometry-octagon.level.json` | 40×40 | 1600 | 5 | all | 5 | 62 | %58 | Hard |
| 30 | **Triangular Prism** | `level-2572-geometry-triangular-prism.level.json` | 40×40 | 1600 | 5 | all | 5 | 63 | %54 | Hard |
| 31 | **Star** | `level-86-geometry-star.level.json` | 40×40 | 1600 | 5 | all | 5 | 72 | %50 | Hard |
| 32 | **Torus** | `level-2573-geometry-torus.level.json` | 40×40 | 1600 | 5 | all | 5 | 67 | %46 | Hard |
| 33 | **Cube** | `level-87-geometry-cube.level.json` | 40×40 | 1600 | 5 | all | 5 | 61 | %42 | Expert |
| 34 | **Pyramid** | `level-88-geometry-pyramid.level.json` | 40×40 | 1600 | 5 | all | 5 | 65 | %38 | Expert |

Tema Math'ten sonra geliyor ve 2 Math bölümüyle açılıyor; kapağı Star. Tema menüsü yedi kartı sayfaya sığdırmak için
kartları alçaltıyor (beş temaya kadar 128, fazlasında en çok 112 piksel; yedide yaklaşık 104).

### 3.5 Elements: periyodik tablo

Elements teması periyodik tablonun 118 elementinin hepsi, atom numarası sırasıyla: her element bir bölüm
(`Tools/level-art/draw_elements.py`, kaynaklar `LevelSources/elements/`).

- Bölüm, elementin tablodaki karesi: 40×40 tahta, koyu zemin (`#1d2333`, palet rengi 0), elementin grubunun renginde
  bir kare ve bir ton koyu kenarı.
- Sol üstte küçük atom numarası (3×5 rakamlar), ortada büyük sembol. Sembolün büyük harfleri harf bölümlerininki
  (`draw_letters.py`'nin `LETTERS` listesi), küçük harfleri aynı tarzda burada çizildi; glif pikseli 3×3 küp. Yazı
  zeminle aynı koyu renkte; her bölüm 3 renk, 1600 küp.
- Grup renkleri: alkali metaller, toprak alkali metaller, geçiş metalleri, diğer metaller, yarı metaller, ametaller,
  halojenler, soy gazlar, lantanitler ve aktinitler.
- Bölümlerin adları elementlerin İngilizce adları (Hydrogen … Oganesson), kimlikleri `element-<sembol>`
  (`element-h`, `element-fe`, `element-og`).

Zorluk atom numarasıyla artıyor: hidrojen %100'den oganesson'a doğru hedef basamaklar %30'a iniyor. 118 bölüm 24
oyunla ölçülen yaklaşık 18 basamağa sığmadığından her bölüm bir öncekinden kesin olarak zor değil; ama hiçbiri bir
öncekinden kolay değil. Dikkatli oyuncu her tepsiyi ek slotsuz kazanıyor.

**Dosya sırası:** Elementlerle bölüm dosyaları `level-89-element-h` … `level-206-element-og` oldu. Metin sırasında
`level-100-…` `level-11-…`'den önce gelirdi; bu yüzden bölüm dosyaları artık her yerde numaralarına göre sıralanıyor
(`LevelFileOrder`: `LevelRepository.LoadDirectory`, Setup'ın kütüphanesi, paket aracı ve testler). 99'a kadarki sıra
değişmedi, yayın kilidi yeni bölümleri sona ekliyor.

Tema Geometry'den sonra geliyor ve 2 Geometry bölümüyle açılıyor; kapağı Fe (demir). 118 karo temanın sayfasında
kayıyor. Tema menüsü sekiz kartı sığdırmak için kartları ve kapak resimlerini alçaltıyor (yaklaşık 90 piksel).

### 3.6 Planets: Güneş Sistemi

Planets teması 24 bölüm: Güneş, sekiz gezegen, Ay ve Plüton; sonradan cüce gezegenler ve büyük uydular eklendi
(`Tools/level-art/draw_planets.py`, kaynaklar `LevelSources/planets/`).

- 44×44 gece gökyüzü (`#0f1530`, palet rengi 0), birkaç yıldız (her bölümde hep aynı yerlerde), ortada gök cismi: 1936 küp, 5–7 renk.
- Ayrıntılar yalnızca basit şekillerle çizildi:
  - Güneş'in lekeleri ve ışınları, Merkür'ün ve Ay'ın kraterleri, Venüs'ün bulut bantları;
  - Dünya'nın denizleri, kıtaları, bulutları ve kutup buzulları; Mars'ın koyu düzlükleri ve kutup başlığı;
  - Jüpiter'in kuşakları ve Büyük Kırmızı Leke'si, Satürn'ün bantları ve önünden geçen halkaları;
  - Uranüs'ün dik halkası, Neptün'ün karanlık lekesi ve beyaz bulutu, Plüton'un açık renkli kalbi.

Sıralama kolaydan uzmana (`themeOrder: "pack"`).

- **Eklenenler:** Sonradan eklenen 13 bölüm (Eris, Haumea, Makemake, Charon, Callisto, Phobos, Europa, Ceres, Io, Titan,
  Triton, Ganymede ve Enceladus), eskilerin arasına zorluklarına göre yerleştirildi; eski bölümlerin dosyaları ve kendi
  aralarındaki sıraları değişmedi.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, kazanma oranı %100 ile %38 arasında. Hiçbir bölüm
  öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Deimos, Oberon, Titania, Ariel, Umbriel, Mimas, Dione, Rhea, Iapetus,
  Tethys), `LevelsToBeAdded/planets/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %96–%92); eski bölümlerin dosyaları ve kendi aralarındaki sıraları
  değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı kademede ikiden fazla bölüm yan yana
  gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Sun** | `level-207-planet-sun.level.json` | 44×44 | 1936 | 6 | all | 5 | 61 | %100 | Easy |
| 2 | **Mercury** | `level-208-planet-mercury.level.json` | 44×44 | 1936 | 5 | all | 5 | 69 | %96 | Easy |
| 3 | **Eris** | `level-2574-planet-eris.level.json` | 44×44 | 1936 | 5 | all | 5 | 59 | %96 | Easy |
| 4 | **Deimos** | `level-3376-planet-deimos.level.json` | 44×44 | 1936 | 7 | all | 5 | 70 | %96 | Easy |
| 5 | **Oberon** | `level-3377-planet-oberon.level.json` | 44×44 | 1936 | 7 | all | 5 | 73 | %96 | Easy |
| 6 | **Titania** | `level-3378-planet-titania.level.json` | 44×44 | 1936 | 7 | all | 5 | 65 | %96 | Easy |
| 7 | **Ariel** | `level-3379-planet-ariel.level.json` | 44×44 | 1936 | 7 | all | 5 | 70 | %96 | Easy |
| 8 | **Umbriel** | `level-3380-planet-umbriel.level.json` | 44×44 | 1936 | 7 | all | 5 | 63 | %96 | Easy |
| 9 | **Mimas** | `level-3381-planet-mimas.level.json` | 44×44 | 1936 | 6 | all | 5 | 65 | %96 | Easy |
| 10 | **Dione** | `level-3382-planet-dione.level.json` | 44×44 | 1936 | 6 | all | 5 | 70 | %96 | Easy |
| 11 | **Rhea** | `level-3383-planet-rhea.level.json` | 44×44 | 1936 | 6 | all | 5 | 67 | %96 | Easy |
| 12 | **Tethys** | `level-3385-planet-tethys.level.json` | 44×44 | 1936 | 7 | all | 5 | 65 | %96 | Easy |
| 13 | **Venus** | `level-209-planet-venus.level.json` | 44×44 | 1936 | 5 | all | 5 | 55 | %92 | Easy |
| 14 | **Haumea** | `level-2575-planet-haumea.level.json` | 44×44 | 1936 | 5 | all | 5 | 65 | %92 | Easy |
| 15 | **Iapetus** | `level-3384-planet-iapetus.level.json` | 44×44 | 1936 | 7 | all | 5 | 62 | %92 | Easy |
| 16 | **Earth** | `level-210-planet-earth.level.json` | 44×44 | 1936 | 6 | all | 5 | 68 | %88 | Medium |
| 17 | **Makemake** | `level-2576-planet-makemake.level.json` | 44×44 | 1936 | 5 | all | 5 | 56 | %88 | Medium |
| 18 | **Moon** | `level-211-planet-moon.level.json` | 44×44 | 1936 | 5 | all | 5 | 58 | %83 | Medium |
| 19 | **Charon** | `level-2577-planet-charon.level.json` | 44×44 | 1936 | 5 | all | 5 | 68 | %83 | Medium |
| 20 | **Callisto** | `level-2578-planet-callisto.level.json` | 44×44 | 1936 | 5 | all | 5 | 69 | %79 | Medium |
| 21 | **Phobos** | `level-2579-planet-phobos.level.json` | 44×44 | 1936 | 5 | all | 5 | 69 | %79 | Medium |
| 22 | **Mars** | `level-212-planet-mars.level.json` | 44×44 | 1936 | 6 | all | 5 | 66 | %75 | Medium |
| 23 | **Europa** | `level-2580-planet-europa.level.json` | 44×44 | 1936 | 5 | all | 5 | 71 | %75 | Medium |
| 24 | **Ceres** | `level-2581-planet-ceres.level.json` | 44×44 | 1936 | 6 | all | 5 | 62 | %71 | Medium |
| 25 | **Io** | `level-2582-planet-io.level.json` | 44×44 | 1936 | 6 | all | 5 | 68 | %71 | Medium |
| 26 | **Jupiter** | `level-213-planet-jupiter.level.json` | 44×44 | 1936 | 7 | all | 5 | 74 | %67 | Medium |
| 27 | **Titan** | `level-2583-planet-titan.level.json` | 44×44 | 1936 | 6 | all | 5 | 70 | %62 | Hard |
| 28 | **Triton** | `level-2584-planet-triton.level.json` | 44×44 | 1936 | 6 | all | 5 | 64 | %62 | Hard |
| 29 | **Saturn** | `level-214-planet-saturn.level.json` | 44×44 | 1936 | 7 | all | 5 | 68 | %58 | Hard |
| 30 | **Ganymede** | `level-2585-planet-ganymede.level.json` | 44×44 | 1936 | 6 | all | 5 | 58 | %54 | Hard |
| 31 | **Enceladus** | `level-2586-planet-enceladus.level.json` | 44×44 | 1936 | 7 | all | 5 | 70 | %54 | Hard |
| 32 | **Uranus** | `level-215-planet-uranus.level.json` | 44×44 | 1936 | 5 | all | 5 | 69 | %50 | Hard |
| 33 | **Neptune** | `level-216-planet-neptune.level.json` | 44×44 | 1936 | 6 | all | 5 | 69 | %42 | Expert |
| 34 | **Pluto** | `level-217-planet-pluto.level.json` | 44×44 | 1936 | 5 | all | 5 | 74 | %38 | Expert |

Tema Elements'ten sonra geliyor ve 2 Elements bölümüyle açılıyor; kapağı Satürn. Tema menüsü dokuz kartı sığdırmak
için kartları yaklaşık 79 piksele indiriyor.

### 3.7 Traffic Signs: trafik işaretleri (rafta)

Traffic Signs teması 97 bölüm: bilinen trafik işaretleri, en sadeden en kalabalığa
(`Tools/level-art/draw_traffic_signs.py`, kaynaklar `LevelSources/traffic-signs/`).

- **Tahta:** 40×40; gökyüzü zemin (`#bfe3f5`, palet rengi 0), ortada direği üzerinde işaret; 1600 küp, 4–7 renk.
- **İşaretler:** Dur, yol ver, giriş yok, park yeri, yaya geçidi, hız sınırı 50, sola dönülmez, U dönüşü yasak, okul
  geçidi, kaygan yol, yol çalışması ve trafik ışığı.
- **Çizim:** Yaygın (Viyana Sözleşmesi) biçim ve renkler, ızgaraya göre sadeleştirildi; yalnızca basit şekiller ve
  küçük piksel yazıtipleri kullanıldı.
- **Eklenenler:** Sonradan eklenen 12 bölüm (One Way, Dead End, No Parking, Narrow Road, Two-Way Traffic, Roundabout,
  Steep Hill, Railroad Crossing, Bicycle Lane, No Overtaking, Falling Rocks ve Deer Crossing), eskilerin arasına
  zorluklarına göre yerleştirildi; eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi.
- **Son eklenenler:** En son eklenen 73 bölüm (No Vehicles, Priority Road, General Danger, Crossroads, Hospital Sign,
  Straight Ahead Only, T-Junction, Side Road, No Stopping, First Aid, Tourist Information, Keep Right, End of Priority
  Road, Minimum Speed, Speed Limit 30, Turn Right Only, Ahead or Right, Dangerous Bend, Road Narrows Right, Crossing
  Countdown, Speed Bump, Give Way to Oncoming, Priority over Oncoming, Pass Either Side, No Right Turn, Width Limit,
  Height Limit, Weight Limit, Double Bend, Motorway Start, End of Motorway, Campsite, Gated Crossing, Tunnel, Low-Flying
  Aircraft, End of Restrictions, No Motor Vehicles, No Buses, Length Limit, Axle Weight Limit, Restaurant, Telephone
  Sign, Icy Road, Crosswind, Hotel Sign, Caravan Site, Bus Stop Sign, No Trucks, No Handcarts, Disabled Parking,
  Pedestrian Path, No Horns, Repair Shop, Filling Station, Cafeteria, Tram Stop, End of Speed Limit, Opening Bridge,
  Tram Crossing, Snow Chains, No Pedestrian Access, No Overtaking for Trucks, Taxi Stand, No Motorcycles, Cattle
  Crossing, No Tractors, No Dangerous Goods, Loose Gravel, Soft Verge, No Cycling, Bridleway, Quayside ve Cycle
  Crossing), yine eskilerin arasına zorluklarına göre yerleştirildi. Gerçek trafik levhalarından bu ızgarada
  okunabilenlerin geri kalanı: uyarı üçgenleri, öncelik levhaları, yasak ve sınırlama levhaları, mecburi yön levhaları,
  duraklama ve engelli parkı, mavi hizmet levhaları. Yeni levhaların sol yönlü eşleri (sola dönüş, soldan git, sola
  viraj…) ve yazılı yön levhaları alınmadı. Emojis temasında aynı adla bulunan dokuzu ayrı adla geldi (Hospital Sign,
  Tourist Information, Motorway Start, Campsite, Telephone Sign, Hotel Sign, Bus Stop Sign, No Pedestrian Access, No
  Cycling).
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, kazanma oranı %100 ile %17 arasında. Hiçbir bölüm öncekinden
  kolay değil; 97 bölüm 24 oyunluk ölçümün kademelerine sığmadığından (Emojis gibi) aynı kademede ikiden çok bölüm yan
  yana gelebiliyor. Dikkatli oyuncu her tepsiyi ek slotsuz kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve traffic-signs`; Planets'tan sonra geliyor, 2 bölümle açılıyor,
  kapağı Stop.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (End of Loose Gravel, Left Lane Ends, End of Road Works, Emergency
  Escape Ramp, Avalanche Zone, Advance Cycle Box, Motorway Diversion Board, EV Charging Direction, Road Checkpoint
  Direction, Variable Speed Display), `LevelsToBeAdded/traffic-signs/` paketinden; dosyaları raftakilerden sonraki
  numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %96–%92); eski bölümlerin dosyaları
  ve kendi aralarındaki sıraları değişmedi. Tema artık 107 bölüm. Eklenenlerin çoğu Easy olduğundan aynı kademede
  ikiden fazla bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Stop** | `level-308-sign-stop.level.json` | 40×40 | 1600 | 4 | all | 5 | 68 | %100 | Easy |
| 2 | **No Vehicles** | `level-2896-sign-no-vehicles.level.json` | 40×40 | 1600 | 4 | all | 5 | 68 | %100 | Easy |
| 3 | **Priority Road** | `level-2897-sign-priority-road.level.json` | 40×40 | 1600 | 4 | all | 5 | 68 | %100 | Easy |
| 4 | **General Danger** | `level-2898-sign-general-danger.level.json` | 40×40 | 1600 | 5 | all | 5 | 67 | %100 | Easy |
| 5 | **Crossroads** | `level-2899-sign-crossroads.level.json` | 40×40 | 1600 | 5 | all | 5 | 71 | %100 | Easy |
| 6 | **Yield** | `level-309-sign-yield.level.json` | 40×40 | 1600 | 4 | all | 5 | 58 | %96 | Easy |
| 7 | **One Way** | `level-2587-sign-one-way.level.json` | 40×40 | 1600 | 4 | all | 5 | 61 | %96 | Easy |
| 8 | **Hospital Sign** | `level-2900-sign-hospital.level.json` | 40×40 | 1600 | 4 | all | 5 | 69 | %96 | Easy |
| 9 | **Straight Ahead Only** | `level-2901-sign-straight-ahead-only.level.json` | 40×40 | 1600 | 4 | all | 5 | 68 | %96 | Easy |
| 10 | **T-Junction** | `level-2902-sign-t-junction.level.json` | 40×40 | 1600 | 5 | all | 5 | 69 | %96 | Easy |
| 11 | **End of Loose Gravel** | `level-3386-sign-end-of-loose-gravel.level.json` | 40×40 | 1600 | 5 | all | 5 | 62 | %96 | Easy |
| 12 | **Left Lane Ends** | `level-3387-sign-left-lane-ends.level.json` | 40×40 | 1600 | 8 | all | 5 | 63 | %96 | Easy |
| 13 | **End of Road Works** | `level-3388-sign-end-of-road-works.level.json` | 40×40 | 1600 | 7 | all | 5 | 70 | %96 | Easy |
| 14 | **Emergency Escape Ramp** | `level-3389-sign-escape-ramp.level.json` | 40×40 | 1600 | 7 | all | 5 | 65 | %96 | Easy |
| 15 | **Avalanche Zone** | `level-3390-sign-avalanche-zone.level.json` | 40×40 | 1600 | 7 | all | 5 | 70 | %96 | Easy |
| 16 | **Advance Cycle Box** | `level-3391-sign-advance-cycle-box.level.json` | 40×40 | 1600 | 7 | all | 5 | 66 | %96 | Easy |
| 17 | **Motorway Diversion Board** | `level-3392-sign-motorway-diversion-board.level.json` | 40×40 | 1600 | 8 | all | 5 | 62 | %96 | Easy |
| 18 | **EV Charging Direction** | `level-3393-sign-ev-charging-direction.level.json` | 40×40 | 1600 | 9 | all | 5 | 65 | %96 | Easy |
| 19 | **Variable Speed Display** | `level-3395-sign-variable-speed-display.level.json` | 40×40 | 1600 | 8 | all | 5 | 65 | %96 | Easy |
| 20 | **No Entry** | `level-310-sign-no-entry.level.json` | 40×40 | 1600 | 4 | all | 5 | 67 | %92 | Easy |
| 21 | **Dead End** | `level-2588-sign-dead-end.level.json` | 40×40 | 1600 | 5 | all | 5 | 68 | %92 | Easy |
| 22 | **Side Road** | `level-2903-sign-side-road.level.json` | 40×40 | 1600 | 5 | all | 5 | 66 | %92 | Easy |
| 23 | **No Stopping** | `level-2904-sign-no-stopping.level.json` | 40×40 | 1600 | 4 | all | 5 | 65 | %92 | Easy |
| 24 | **First Aid** | `level-2905-sign-first-aid.level.json` | 40×40 | 1600 | 5 | all | 5 | 62 | %92 | Easy |
| 25 | **Road Checkpoint Direction** | `level-3394-sign-road-checkpoint-direction.level.json` | 40×40 | 1600 | 10 | all | 5 | 64 | %92 | Easy |
| 26 | **Parking** | `level-311-sign-parking.level.json` | 40×40 | 1600 | 4 | all | 5 | 69 | %88 | Medium |
| 27 | **No Parking** | `level-2589-sign-no-parking.level.json` | 40×40 | 1600 | 4 | all | 5 | 59 | %88 | Medium |
| 28 | **Tourist Information** | `level-2906-sign-information.level.json` | 40×40 | 1600 | 5 | all | 5 | 62 | %88 | Medium |
| 29 | **Keep Right** | `level-2907-sign-keep-right.level.json` | 40×40 | 1600 | 4 | all | 5 | 65 | %88 | Medium |
| 30 | **End of Priority Road** | `level-2908-sign-end-of-priority-road.level.json` | 40×40 | 1600 | 5 | all | 5 | 70 | %88 | Medium |
| 31 | **Pedestrian Crossing** | `level-312-sign-pedestrian-crossing.level.json` | 40×40 | 1600 | 5 | all | 5 | 69 | %83 | Medium |
| 32 | **Narrow Road** | `level-2590-sign-narrow-road.level.json` | 40×40 | 1600 | 5 | all | 5 | 62 | %83 | Medium |
| 33 | **Minimum Speed** | `level-2909-sign-minimum-speed.level.json` | 40×40 | 1600 | 4 | all | 5 | 64 | %83 | Medium |
| 34 | **Speed Limit 30** | `level-2910-sign-speed-limit-30.level.json` | 40×40 | 1600 | 5 | all | 5 | 53 | %83 | Medium |
| 35 | **Turn Right Only** | `level-2911-sign-turn-right-only.level.json` | 40×40 | 1600 | 4 | all | 5 | 67 | %83 | Medium |
| 36 | **Speed Limit 50** | `level-313-sign-speed-limit-50.level.json` | 40×40 | 1600 | 5 | all | 5 | 65 | %79 | Medium |
| 37 | **Two-Way Traffic** | `level-2591-sign-two-way-traffic.level.json` | 40×40 | 1600 | 5 | all | 5 | 62 | %79 | Medium |
| 38 | **Ahead or Right** | `level-2912-sign-ahead-or-right.level.json` | 40×40 | 1600 | 4 | all | 5 | 66 | %79 | Medium |
| 39 | **Dangerous Bend** | `level-2913-sign-dangerous-bend.level.json` | 40×40 | 1600 | 5 | all | 5 | 59 | %79 | Medium |
| 40 | **Road Narrows Right** | `level-2914-sign-road-narrows-right.level.json` | 40×40 | 1600 | 5 | all | 5 | 74 | %79 | Medium |
| 41 | **No Left Turn** | `level-314-sign-no-left-turn.level.json` | 40×40 | 1600 | 5 | all | 5 | 60 | %75 | Medium |
| 42 | **Roundabout** | `level-2592-sign-roundabout.level.json` | 40×40 | 1600 | 4 | all | 5 | 61 | %75 | Medium |
| 43 | **Crossing Countdown** | `level-2915-sign-crossing-countdown.level.json` | 40×40 | 1600 | 4 | all | 5 | 66 | %75 | Medium |
| 44 | **Speed Bump** | `level-2916-sign-speed-bump.level.json` | 40×40 | 1600 | 5 | all | 5 | 66 | %75 | Medium |
| 45 | **Give Way to Oncoming** | `level-2917-sign-give-way-to-oncoming.level.json` | 40×40 | 1600 | 5 | all | 5 | 56 | %75 | Medium |
| 46 | **Steep Hill** | `level-2593-sign-steep-hill.level.json` | 40×40 | 1600 | 5 | all | 5 | 68 | %71 | Medium |
| 47 | **Railroad Crossing** | `level-2594-sign-railroad-crossing.level.json` | 40×40 | 1600 | 5 | all | 5 | 55 | %71 | Medium |
| 48 | **Priority over Oncoming** | `level-2918-sign-priority-over-oncoming.level.json` | 40×40 | 1600 | 5 | all | 5 | 61 | %71 | Medium |
| 49 | **Pass Either Side** | `level-2919-sign-pass-either-side.level.json` | 40×40 | 1600 | 4 | all | 5 | 59 | %71 | Medium |
| 50 | **No Right Turn** | `level-2920-sign-no-right-turn.level.json` | 40×40 | 1600 | 5 | all | 5 | 64 | %71 | Medium |
| 51 | **No U-Turn** | `level-315-sign-no-u-turn.level.json` | 40×40 | 1600 | 5 | all | 5 | 62 | %67 | Medium |
| 52 | **Width Limit** | `level-2921-sign-width-limit.level.json` | 40×40 | 1600 | 5 | all | 5 | 73 | %67 | Medium |
| 53 | **Height Limit** | `level-2922-sign-height-limit.level.json` | 40×40 | 1600 | 5 | all | 5 | 73 | %67 | Medium |
| 54 | **Weight Limit** | `level-2923-sign-weight-limit.level.json` | 40×40 | 1600 | 5 | all | 5 | 73 | %67 | Medium |
| 55 | **Double Bend** | `level-2924-sign-double-bend.level.json` | 40×40 | 1600 | 5 | all | 5 | 65 | %67 | Medium |
| 56 | **Bicycle Lane** | `level-2595-sign-bicycle-lane.level.json` | 40×40 | 1600 | 4 | all | 5 | 59 | %62 | Hard |
| 57 | **No Overtaking** | `level-2596-sign-no-overtaking.level.json` | 40×40 | 1600 | 5 | all | 5 | 64 | %62 | Hard |
| 58 | **Motorway Start** | `level-2925-sign-motorway.level.json` | 40×40 | 1600 | 4 | all | 5 | 67 | %62 | Hard |
| 59 | **End of Motorway** | `level-2926-sign-end-of-motorway.level.json` | 40×40 | 1600 | 5 | all | 5 | 68 | %62 | Hard |
| 60 | **Campsite** | `level-2927-sign-camping.level.json` | 40×40 | 1600 | 5 | all | 5 | 68 | %62 | Hard |
| 61 | **School Crossing** | `level-316-sign-school-crossing.level.json` | 40×40 | 1600 | 5 | all | 5 | 58 | %58 | Hard |
| 62 | **Gated Crossing** | `level-2928-sign-gated-crossing.level.json` | 40×40 | 1600 | 5 | all | 5 | 62 | %58 | Hard |
| 63 | **Tunnel** | `level-2929-sign-tunnel.level.json` | 40×40 | 1600 | 5 | all | 5 | 57 | %58 | Hard |
| 64 | **Low-Flying Aircraft** | `level-2930-sign-low-flying-aircraft.level.json` | 40×40 | 1600 | 5 | all | 5 | 55 | %58 | Hard |
| 65 | **End of Restrictions** | `level-2931-sign-end-of-restrictions.level.json` | 40×40 | 1600 | 4 | all | 5 | 63 | %58 | Hard |
| 66 | **Falling Rocks** | `level-2597-sign-falling-rocks.level.json` | 40×40 | 1600 | 5 | all | 5 | 55 | %54 | Hard |
| 67 | **No Motor Vehicles** | `level-2932-sign-no-motor-vehicles.level.json` | 40×40 | 1600 | 5 | all | 5 | 63 | %54 | Hard |
| 68 | **No Buses** | `level-2933-sign-no-buses.level.json` | 40×40 | 1600 | 5 | all | 5 | 60 | %54 | Hard |
| 69 | **Length Limit** | `level-2934-sign-length-limit.level.json` | 40×40 | 1600 | 5 | all | 5 | 56 | %54 | Hard |
| 70 | **Axle Weight Limit** | `level-2935-sign-axle-weight-limit.level.json` | 40×40 | 1600 | 5 | all | 5 | 64 | %54 | Hard |
| 71 | **Slippery Road** | `level-317-sign-slippery-road.level.json` | 40×40 | 1600 | 5 | all | 5 | 73 | %50 | Hard |
| 72 | **Restaurant** | `level-2936-sign-restaurant.level.json` | 40×40 | 1600 | 5 | all | 5 | 63 | %50 | Hard |
| 73 | **Telephone Sign** | `level-2937-sign-telephone.level.json` | 40×40 | 1600 | 5 | all | 5 | 70 | %50 | Hard |
| 74 | **Icy Road** | `level-2938-sign-icy-road.level.json` | 40×40 | 1600 | 5 | all | 5 | 68 | %50 | Hard |
| 75 | **Crosswind** | `level-2939-sign-crosswind.level.json` | 40×40 | 1600 | 5 | all | 5 | 64 | %50 | Hard |
| 76 | **Deer Crossing** | `level-2598-sign-deer-crossing.level.json` | 40×40 | 1600 | 5 | all | 5 | 60 | %46 | Hard |
| 77 | **Hotel Sign** | `level-2940-sign-hotel.level.json` | 40×40 | 1600 | 5 | all | 5 | 64 | %46 | Hard |
| 78 | **Caravan Site** | `level-2941-sign-caravan-site.level.json` | 40×40 | 1600 | 5 | all | 5 | 71 | %46 | Hard |
| 79 | **Bus Stop Sign** | `level-2942-sign-bus-stop.level.json` | 40×40 | 1600 | 5 | all | 5 | 69 | %46 | Hard |
| 80 | **No Trucks** | `level-2943-sign-no-trucks.level.json` | 40×40 | 1600 | 5 | all | 5 | 61 | %46 | Hard |
| 81 | **Road Works** | `level-318-sign-road-works.level.json` | 40×40 | 1600 | 5 | all | 5 | 59 | %42 | Expert |
| 82 | **No Handcarts** | `level-2944-sign-no-handcarts.level.json` | 40×40 | 1600 | 5 | all | 5 | 61 | %42 | Expert |
| 83 | **Disabled Parking** | `level-2945-sign-disabled-parking.level.json` | 40×40 | 1600 | 4 | all | 5 | 65 | %42 | Expert |
| 84 | **Pedestrian Path** | `level-2946-sign-pedestrian-path.level.json` | 40×40 | 1600 | 4 | all | 5 | 61 | %42 | Expert |
| 85 | **No Horns** | `level-2947-sign-no-horns.level.json` | 40×40 | 1600 | 5 | all | 5 | 67 | %42 | Expert |
| 86 | **Traffic Lights** | `level-319-sign-traffic-lights.level.json` | 40×40 | 1600 | 7 | all | 5 | 67 | %38 | Expert |
| 87 | **Repair Shop** | `level-2948-sign-repair-shop.level.json` | 40×40 | 1600 | 5 | all | 5 | 65 | %38 | Expert |
| 88 | **Filling Station** | `level-2949-sign-filling-station.level.json` | 40×40 | 1600 | 5 | all | 5 | 58 | %38 | Expert |
| 89 | **Cafeteria** | `level-2950-sign-cafeteria.level.json` | 40×40 | 1600 | 5 | all | 5 | 67 | %38 | Expert |
| 90 | **Tram Stop** | `level-2951-sign-tram-stop.level.json` | 40×40 | 1600 | 5 | all | 5 | 66 | %38 | Expert |
| 91 | **End of Speed Limit** | `level-2952-sign-end-of-speed-limit.level.json` | 40×40 | 1600 | 4 | all | 5 | 70 | %33 | Expert |
| 92 | **Opening Bridge** | `level-2953-sign-opening-bridge.level.json` | 40×40 | 1600 | 5 | all | 5 | 59 | %33 | Expert |
| 93 | **Tram Crossing** | `level-2954-sign-tram-crossing.level.json` | 40×40 | 1600 | 5 | all | 5 | 68 | %33 | Expert |
| 94 | **Snow Chains** | `level-2955-sign-snow-chains.level.json` | 40×40 | 1600 | 4 | all | 5 | 58 | %33 | Expert |
| 95 | **No Pedestrian Access** | `level-2956-sign-no-pedestrians.level.json` | 40×40 | 1600 | 5 | all | 5 | 64 | %29 | Expert |
| 96 | **No Overtaking for Trucks** | `level-2957-sign-no-overtaking-trucks.level.json` | 40×40 | 1600 | 5 | all | 5 | 61 | %29 | Expert |
| 97 | **Taxi Stand** | `level-2958-sign-taxi-stand.level.json` | 40×40 | 1600 | 6 | all | 5 | 65 | %29 | Expert |
| 98 | **No Motorcycles** | `level-2959-sign-no-motorcycles.level.json` | 40×40 | 1600 | 5 | all | 5 | 61 | %29 | Expert |
| 99 | **Cattle Crossing** | `level-2960-sign-cattle-crossing.level.json` | 40×40 | 1600 | 5 | all | 5 | 69 | %29 | Expert |
| 100 | **No Tractors** | `level-2961-sign-no-tractors.level.json` | 40×40 | 1600 | 5 | all | 5 | 65 | %25 | Expert |
| 101 | **No Dangerous Goods** | `level-2962-sign-no-dangerous-goods.level.json` | 40×40 | 1600 | 6 | all | 5 | 61 | %25 | Expert |
| 102 | **Loose Gravel** | `level-2963-sign-loose-gravel.level.json` | 40×40 | 1600 | 5 | all | 5 | 65 | %25 | Expert |
| 103 | **Soft Verge** | `level-2964-sign-soft-verge.level.json` | 40×40 | 1600 | 5 | all | 5 | 66 | %25 | Expert |
| 104 | **No Cycling** | `level-2965-sign-no-bicycles.level.json` | 40×40 | 1600 | 5 | all | 5 | 60 | %21 | Expert |
| 105 | **Bridleway** | `level-2966-sign-bridleway.level.json` | 40×40 | 1600 | 4 | all | 5 | 55 | %21 | Expert |
| 106 | **Quayside** | `level-2967-sign-quayside.level.json` | 40×40 | 1600 | 5 | all | 5 | 60 | %17 | Expert |
| 107 | **Cycle Crossing** | `level-2968-sign-cycle-crossing.level.json` | 40×40 | 1600 | 5 | all | 5 | 69 | %17 | Expert |

### 3.8 Construction: inşaat makineleri (rafta)

Construction teması 24 bölüm: bir şantiyede inşaat makineleri, en sadeden en kalabalığa
(`Tools/level-art/draw_construction.py`, kaynaklar `LevelSources/construction/`).

- **Tahta:** 48×48 (6 resim 48×36); toprak üzerinde gökyüzü (`#cdeefd`, palet rengi 0). 2304 küp (48×36 olanlarda 1728),
  6–10 renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (18 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 6 resim 48×36 kaldı: Hard
  Hat, Jackhammer, Pile Driver, Trencher, Drill Rig, Cherry Picker.
- **Makineler:** Damperli kamyon, buldozer, silindir, forklift, beton mikseri, lastikli yükleyici, ekskavatör, kazıcı
  yükleyici, mini yükleyici, asfalt serici, mobil vinç ve kule vinç.
- **Çizim:** Yalnızca basit şekiller kullanıldı.
- **Eklenenler:** Sonradan eklenen 12 bölüm (Hard Hat, Jackhammer, Scissor Lift, Motor Grader, Pile Driver, Trencher,
  Telehandler, Concrete Pump, Drill Rig, Wrecking Ball, Cherry Picker ve Scaffolding), eskilerin arasına zorluklarına
  göre yerleştirildi; eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, kazanma oranı %100 ile %38 arasında. Hiçbir bölüm
  öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve construction`; Traffic Signs'tan sonra gelir, 2 bölümle açılır,
  kapağı ekskavatör.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Crawler Crane, Tunnel Boring Machine, Motor Scraper, Mobile Rock
  Crusher, Pile Load Test Press, Hydraulic Concrete Wall Saw, Asphalt Milling Machine, Ride-On Power Trowel, Site
  Compressor Trailer, Vacuum Panel Lifter), `LevelsToBeAdded/construction/` paketinden; dosyaları raftakilerden
  sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %96–%79); eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı
  kademede ikiden fazla bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Dump Truck** | `level-320-construction-dump-truck.level.json` | 48×48 | 2304 | 8 | all | 5 | 72 | %100 | Easy |
| 2 | **Bulldozer** | `level-321-construction-bulldozer.level.json` | 48×48 | 2304 | 8 | all | 5 | 70 | %96 | Easy |
| 3 | **Hard Hat** | `level-2599-construction-hard-hat.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %96 | Easy |
| 4 | **Crawler Crane** | `level-3396-construction-crawler-crane.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 5 | **Motor Scraper** | `level-3398-construction-motor-scraper.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 6 | **Mobile Rock Crusher** | `level-3399-construction-mobile-rock-crusher.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %96 | Easy |
| 7 | **Hydraulic Concrete Wall Saw** | `level-3401-construction-hydraulic-concrete-wall-saw.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %96 | Easy |
| 8 | **Asphalt Milling Machine** | `level-3402-construction-asphalt-milling-machine.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 9 | **Ride-On Power Trowel** | `level-3403-construction-ride-on-power-trowel.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %96 | Easy |
| 10 | **Site Compressor Trailer** | `level-3404-construction-site-compressor-trailer.level.json` | 48×36 | 1728 | 11 | all | 5 | 62 | %96 | Easy |
| 11 | **Road Roller** | `level-322-construction-road-roller.level.json` | 48×48 | 2304 | 8 | all | 5 | 66 | %92 | Easy |
| 12 | **Jackhammer** | `level-2600-construction-jackhammer.level.json` | 48×36 | 1728 | 6 | all | 5 | 59 | %92 | Easy |
| 13 | **Tunnel Boring Machine** | `level-3397-construction-tunnel-boring-machine.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %92 | Easy |
| 14 | **Vacuum Panel Lifter** | `level-3405-construction-vacuum-panel-lifter.level.json` | 48×36 | 1728 | 13 | all | 5 | 67 | %92 | Easy |
| 15 | **Forklift** | `level-323-construction-forklift.level.json` | 48×48 | 2304 | 8 | all | 5 | 68 | %88 | Medium |
| 16 | **Scissor Lift** | `level-2601-construction-scissor-lift.level.json` | 48×48 | 2304 | 6 | all | 5 | 73 | %88 | Medium |
| 17 | **Cement Mixer** | `level-324-construction-cement-mixer.level.json` | 48×48 | 2304 | 8 | all | 5 | 67 | %83 | Medium |
| 18 | **Motor Grader** | `level-2602-construction-motor-grader.level.json` | 48×48 | 2304 | 8 | all | 5 | 64 | %83 | Medium |
| 19 | **Wheel Loader** | `level-325-construction-wheel-loader.level.json` | 48×48 | 2304 | 8 | all | 5 | 66 | %79 | Medium |
| 20 | **Pile Driver** | `level-2603-construction-pile-driver.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %79 | Medium |
| 21 | **Pile Load Test Press** | `level-3400-construction-pile-load-test-press.level.json` | 48×36 | 1728 | 13 | all | 5 | 61 | %79 | Medium |
| 22 | **Excavator** | `level-326-construction-excavator.level.json` | 48×48 | 2304 | 8 | sides | 5 | 62 | %75 | Medium |
| 23 | **Trencher** | `level-2604-construction-trencher.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %75 | Medium |
| 24 | **Telehandler** | `level-2605-construction-telehandler.level.json` | 48×48 | 2304 | 8 | all | 5 | 65 | %71 | Medium |
| 25 | **Concrete Pump** | `level-2606-construction-concrete-pump.level.json` | 48×48 | 2304 | 8 | all | 5 | 71 | %71 | Medium |
| 26 | **Backhoe Loader** | `level-327-construction-backhoe-loader.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %67 | Medium |
| 27 | **Drill Rig** | `level-2607-construction-drill-rig.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %62 | Hard |
| 28 | **Wrecking Ball** | `level-2608-construction-wrecking-ball.level.json` | 48×48 | 2304 | 8 | all | 5 | 71 | %62 | Hard |
| 29 | **Skid Steer** | `level-328-construction-skid-steer.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 64 | %58 | Hard |
| 30 | **Cherry Picker** | `level-2609-construction-cherry-picker.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %54 | Hard |
| 31 | **Asphalt Paver** | `level-329-construction-asphalt-paver.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 69 | %50 | Hard |
| 32 | **Scaffolding** | `level-2610-construction-scaffolding.level.json` | 48×48 | 2304 | 10 | all | 5 | 74 | %46 | Hard |
| 33 | **Mobile Crane** | `level-330-construction-mobile-crane.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 66 | %42 | Expert |
| 34 | **Tower Crane** | `level-331-construction-tower-crane.level.json` | 48×48 | 2304 | 9 | all | 5 | 70 | %38 | Expert |

### 3.9 Sea Life: deniz canlıları (rafta)

Sea Life teması 24 bölüm: su altında deniz canlıları, en sadeden en kalabalığa (`Tools/level-art/draw_sea_life.py`,
kaynaklar `LevelSources/sea-life/`).

- **Tahta:** 48×48 (2 resim 48×36). Kumlu bir dip üzerinde deniz (`#2f8fd1`, palet rengi 0) ve birkaç kabarcık; deniz
  samuru yüzeyde, açık renkli bir gökyüzünün altında yüzüyor (deniz ilk renk değil); 2304 küp (48×36 olanlarda 1728),
  5–9 renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (22 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 2 resim 48×36 kaldı: Sea
  Anemone, Stingray.
- **Canlılar:** Deniz yıldızı, denizanası, yengeç, denizatı, balon balığı, ahtapot, yunus, balina, köpekbalığı,
  vatoz, ıstakoz ve kalamar.
- **Çizim:** Yalnızca basit şekillerle.
- **Eklenenler:** Sonradan eklenen 12 bölüm (Sea Urchin, Sea Slug, Clam, Manatee, Walrus, Sea Turtle, Anglerfish,
  Swordfish, Sea Otter, Sea Anemone, Hermit Crab ve Moray Eel), eskilerin arasına zorluklarına göre yerleştirildi; eski
  bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, kazanma oranı %100 ile %38 arasında. Hiçbir bölüm
  öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve sea-life`; tema Construction'dan sonra gelir, 2 bölümle açılır,
  kapağı ahtapot.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Cuttlefish, Leafy Seadragon, Sea Cucumber, Lionfish, Balloon Jellyfish,
  Horseshoe Crab, Nautilus, Mantis Shrimp, Sand Dollar, Boxfish), `LevelsToBeAdded/sea-life/` paketinden; dosyaları
  raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%92);
  eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy
  olduğundan aynı kademede ikiden fazla bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Starfish** | `level-332-sea-starfish.level.json` | 48×48 | 2304 | 5 | all | 5 | 72 | %100 | Easy |
| 2 | **Jellyfish** | `level-333-sea-jellyfish.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %100 | Easy |
| 3 | **Leafy Seadragon** | `level-3407-sea-leafy-seadragon.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %100 | Easy |
| 4 | **Sea Urchin** | `level-2611-sea-urchin.level.json` | 48×48 | 2304 | 5 | all | 5 | 65 | %96 | Easy |
| 5 | **Crab** | `level-334-sea-crab.level.json` | 48×48 | 2304 | 7 | all | 5 | 64 | %96 | Easy |
| 6 | **Cuttlefish** | `level-3406-sea-cuttlefish.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 7 | **Sea Cucumber** | `level-3408-sea-sea-cucumber.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 8 | **Lionfish** | `level-3409-sea-lionfish.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 9 | **Balloon Jellyfish** | `level-3410-sea-balloon-jellyfish.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 10 | **Nautilus** | `level-3412-sea-nautilus.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 11 | **Mantis Shrimp** | `level-3413-sea-mantis-shrimp.level.json` | 48×36 | 1728 | 14 | all | 5 | 62 | %96 | Easy |
| 12 | **Sand Dollar** | `level-3414-sea-sand-dollar.level.json` | 48×36 | 1728 | 5 | all | 5 | 60 | %96 | Easy |
| 13 | **Boxfish** | `level-3415-sea-boxfish.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 14 | **Sea Slug** | `level-2612-sea-slug.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %92 | Easy |
| 15 | **Horseshoe Crab** | `level-3411-sea-horseshoe-crab.level.json` | 48×36 | 1728 | 10 | all | 5 | 75 | %92 | Easy |
| 16 | **Seahorse** | `level-335-sea-seahorse.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %88 | Medium |
| 17 | **Clam** | `level-2613-sea-clam.level.json` | 48×48 | 2304 | 7 | all | 5 | 62 | %88 | Medium |
| 18 | **Pufferfish** | `level-336-sea-pufferfish.level.json` | 48×48 | 2304 | 8 | all | 5 | 62 | %83 | Medium |
| 19 | **Manatee** | `level-2614-sea-manatee.level.json` | 48×48 | 2304 | 7 | all | 5 | 68 | %83 | Medium |
| 20 | **Octopus** | `level-337-sea-octopus.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 59 | %79 | Medium |
| 21 | **Walrus** | `level-2615-sea-walrus.level.json` | 48×48 | 2304 | 8 | all | 5 | 67 | %79 | Medium |
| 22 | **Dolphin** | `level-338-sea-dolphin.level.json` | 48×48 | 2304 | 8 | all | 5 | 74 | %75 | Medium |
| 23 | **Sea Turtle** | `level-2616-sea-turtle.level.json` | 48×48 | 2304 | 8 | all | 5 | 70 | %75 | Medium |
| 24 | **Anglerfish** | `level-2617-sea-anglerfish.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 71 | %71 | Medium |
| 25 | **Swordfish** | `level-2618-sea-swordfish.level.json` | 48×48 | 2304 | 9 | all | 5 | 66 | %71 | Medium |
| 26 | **Whale** | `level-339-sea-whale.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 63 | %67 | Medium |
| 27 | **Sea Otter** | `level-2619-sea-otter.level.json` | 48×48 | 2304 | 9 | sides | 5 | 67 | %67 | Medium |
| 28 | **Sea Anemone** | `level-2620-sea-anemone.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %62 | Hard |
| 29 | **Shark** | `level-340-sea-shark.level.json` | 48×48 | 2304 | 8 | sides | 5 | 73 | %58 | Hard |
| 30 | **Hermit Crab** | `level-2621-sea-hermit-crab.level.json` | 48×48 | 2304 | 9 | sides | 5 | 74 | %58 | Hard |
| 31 | **Stingray** | `level-341-sea-stingray.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %50 | Hard |
| 32 | **Moray Eel** | `level-2622-sea-moray-eel.level.json` | 48×48 | 2304 | 9 | all | 5 | 74 | %50 | Hard |
| 33 | **Lobster** | `level-342-sea-lobster.level.json` | 48×48 | 2304 | 7 | all | 5 | 71 | %42 | Expert |
| 34 | **Squid** | `level-343-sea-squid.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 78 | %38 | Expert |

### 3.10 Space: uzay (rafta)

Space teması 24 bölüm: uzayda gezegen dışındaki şeyler, en sadeden en kalabalığa (`Tools/level-art/draw_space.py`,
kaynaklar `LevelSources/space/`). Gezegenlerin kendi teması var (Planets).

- **Tahta:** 48×48 (7 resim 48×36). Birkaç yıldızlı gece gökyüzü (`#141a3a`, palet rengi 0); teleskop ve keşif aracı Ay
  yüzeyinde; ötegezegen tahtanın çoğunu kaplıyor (gökyüzü ilk renk değil); 2304 küp (48×36 olanlarda 1728), 4–10 renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (17 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 7 resim 48×36 kaldı: Space
  Rocket, Alien, Pulsar, Telescope, Space Helmet, Radio Telescope, Exoplanet.
- **Bölümler:** Kayan yıldız, kuyruklu yıldız, roket, UFO, uydu, uzaylı, teleskop, astronot, keşif aracı, uzay mekiği,
  uzay istasyonu ve galaksi.
- **Çizim:** Yalnızca basit şekillerle.
- **Eklenenler:** Sonradan eklenen 12 bölüm (Asteroid, Black Hole, Solar Eclipse, Nebula, Pulsar, Supernova, Wormhole,
  Star Cluster, Space Helmet, Radio Telescope, Exoplanet ve Moon Base), eskilerin arasına zorluklarına göre
  yerleştirildi; eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, kazanma oranı %100 ile %38 arasında. Hiçbir bölüm
  öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve space`; tema Sea Life'tan sonra gelir, 2 bölümle açılır,
  kapağı roket.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Binary Star, Ring Nebula Shell, Spiral Galaxy Pair, Star Formation
  Ring, Gravitational Lens, Interstellar Dust Pillars, Binary Asteroid, Galactic Arm Gaps, Polar Orbits, Double Shadow
  Transit), `LevelsToBeAdded/space/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %96–%71); eski bölümlerin dosyaları ve kendi aralarındaki sıraları
  değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı kademede ikiden fazla bölüm yan yana
  gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Shooting Star** | `level-344-space-shooting-star.level.json` | 48×48 | 2304 | 4 | all | 5 | 71 | %100 | Easy |
| 2 | **Comet** | `level-345-space-comet.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %96 | Easy |
| 3 | **Asteroid** | `level-2623-space-asteroid.level.json` | 48×48 | 2304 | 5 | all | 5 | 63 | %96 | Easy |
| 4 | **Binary Star** | `level-3416-space-binary-star.level.json` | 48×36 | 1728 | 9 | all | 5 | 74 | %96 | Easy |
| 5 | **Ring Nebula Shell** | `level-3417-space-ring-nebula-shell.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %96 | Easy |
| 6 | **Spiral Galaxy Pair** | `level-3418-space-spiral-galaxy-pair.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %96 | Easy |
| 7 | **Binary Asteroid** | `level-3422-space-binary-asteroid.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %96 | Easy |
| 8 | **Galactic Arm Gaps** | `level-3423-space-galactic-arm-gaps.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 9 | **Double Shadow Transit** | `level-3425-space-double-shadow-transit.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 10 | **Space Rocket** | `level-346-space-rocket.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %92 | Easy |
| 11 | **Black Hole** | `level-2624-space-black-hole.level.json` | 48×48 | 2304 | 5 | all | 5 | 62 | %92 | Easy |
| 12 | **Star Formation Ring** | `level-3419-space-star-formation-ring.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %92 | Easy |
| 13 | **Interstellar Dust Pillars** | `level-3421-space-interstellar-dust-pillars.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %92 | Easy |
| 14 | **UFO** | `level-347-space-ufo.level.json` | 48×48 | 2304 | 8 | all | 5 | 69 | %88 | Medium |
| 15 | **Solar Eclipse** | `level-2625-space-solar-eclipse.level.json` | 48×48 | 2304 | 6 | all | 5 | 73 | %88 | Medium |
| 16 | **Satellite** | `level-348-space-satellite.level.json` | 48×48 | 2304 | 9 | all | 5 | 69 | %83 | Medium |
| 17 | **Nebula** | `level-2626-space-nebula.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %83 | Medium |
| 18 | **Alien** | `level-349-space-alien.level.json` | 48×36 | 1728 | 7 | all | 5 | 63 | %79 | Medium |
| 19 | **Pulsar** | `level-2627-space-pulsar.level.json` | 48×36 | 1728 | 6 | all | 5 | 61 | %79 | Medium |
| 20 | **Telescope** | `level-350-space-telescope.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %75 | Medium |
| 21 | **Supernova** | `level-2628-space-supernova.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %75 | Medium |
| 22 | **Wormhole** | `level-2629-space-wormhole.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %71 | Medium |
| 23 | **Star Cluster** | `level-2630-space-star-cluster.level.json` | 48×48 | 2304 | 7 | all | 5 | 74 | %71 | Medium |
| 24 | **Gravitational Lens** | `level-3420-space-gravitational-lens.level.json` | 48×36 | 1728 | 10 | all | 5 | 58 | %71 | Medium |
| 25 | **Polar Orbits** | `level-3424-space-polar-orbits.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %71 | Medium |
| 26 | **Astronaut** | `level-351-space-astronaut.level.json` | 48×48 | 2304 | 10 | all | 5 | 68 | %67 | Medium |
| 27 | **Space Helmet** | `level-2631-space-helmet.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %62 | Hard |
| 28 | **Radio Telescope** | `level-2632-space-radio-telescope.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %62 | Hard |
| 29 | **Rover** | `level-352-space-rover.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 67 | %58 | Hard |
| 30 | **Exoplanet** | `level-2633-space-exoplanet.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %54 | Hard |
| 31 | **Space Shuttle** | `level-353-space-shuttle.level.json` | 48×48 | 2304 | 8 | all | 5 | 65 | %50 | Hard |
| 32 | **Moon Base** | `level-2634-space-moon-base.level.json` | 48×48 | 2304 | 9 | all | 5 | 74 | %46 | Hard |
| 33 | **Space Station** | `level-354-space-station.level.json` | 48×48 | 2304 | 9 | all | 5 | 66 | %42 | Expert |
| 34 | **Galaxy** | `level-355-space-galaxy.level.json` | 48×48 | 2304 | 8 | all | 5 | 73 | %38 | Expert |

### 3.11 Fruits: meyveler (oyunda)

Fruits teması 24 bölüm ve oyunda, Letters'tan sonra. 36×36 bir **Strawberry** ile açılır (§3.11.1), cube-hunt'ın
**Watermelon**'ıyla kapanır. Watermelon Nature temasından taşındı; dosyası cube-hunt'ın, değişmedi (`themeId`
"default"; temasını `themes.json` belirliyor, yayın kilidi aynı). Aralarında 22 meyve var: önce eklenen 10'u ve
sonradan eklenen 12'si, zorluklarına göre iç içe (`Tools/level-art/draw_fruits.py`, kaynaklar `LevelSources/fruits/`).

- **Tahta:** Yeni meyveler 36×36. Krem zemin (`#fff4dc`, palet rengi 0), altında yumuşak bir gölge; 1296 küp, 5–9
  renk.
- **Meyveler:** Elma, kiraz, limon, portakal, armut, muz, şeftali, kivi, üzüm ve ananas; sonradan nar, greyfurt,
  papaya, ahududu, Trabzon hurması, ejder meyvesi, böğürtlen, liçi, erik, incir, çarkıfelek meyvesi ve kayısı.
- **Çizim:** Yalnızca basit şekillerle.
- **Zorluk:** Sonradan eklenen 12 meyve paketin sonunda ama temada zorluklarına göre ilk 10'un arasında (`build`
  yeni bölümü kazanma oranına göre yerleştiriyor; eşitlikte eskisinin arkasına). Hiçbir bölüm öncekinden kolay
  değil, aynı basamakta en çok iki bölüm var; hepsi Strawberry'den (%100) zor değil, Watermelon'dan (%33) kolay.
  Dikkatli oyuncu her tepsiyi ek slotsuz kazanıyor.
- **Tema:** 2 Letters bölümüyle açılır, kapağı yeni Strawberry.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Starfruit, Quince, Loquat, Gooseberry, Redcurrant, Rambutan,
  Mangosteen, Cherimoya, Tamarind, Salak), `LevelsToBeAdded/fruits/` paketinden; dosyaları raftakilerden sonraki
  numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%92); eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı
  kademede ikiden fazla bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Strawberry** | `level-3137-fruit-strawberry.level.json` | 36×36 | 1296 | 6 | all | 5 | 66 | %100 | Easy |
| 2 | **Gooseberry** | `level-3339-fruit-gooseberry.level.json` | 36×36 | 1296 | 7 | all | 5 | 65 | %100 | Easy |
| 3 | **Rambutan** | `level-3341-fruit-rambutan.level.json` | 36×36 | 1296 | 7 | all | 5 | 68 | %100 | Easy |
| 4 | **Apple** | `level-356-fruit-apple.level.json` | 36×36 | 1296 | 6 | all | 5 | 57 | %96 | Easy |
| 5 | **Pomegranate** | `level-2479-fruit-pomegranate.level.json` | 36×36 | 1296 | 5 | all | 5 | 59 | %96 | Easy |
| 6 | **Starfruit** | `level-3336-fruit-starfruit.level.json` | 36×36 | 1296 | 7 | all | 5 | 58 | %96 | Easy |
| 7 | **Quince** | `level-3337-fruit-quince.level.json` | 36×36 | 1296 | 9 | all | 5 | 68 | %96 | Easy |
| 8 | **Loquat** | `level-3338-fruit-loquat.level.json` | 36×36 | 1296 | 8 | all | 5 | 55 | %96 | Easy |
| 9 | **Mangosteen** | `level-3342-fruit-mangosteen.level.json` | 36×36 | 1296 | 10 | all | 5 | 61 | %96 | Easy |
| 10 | **Cherimoya** | `level-3343-fruit-cherimoya.level.json` | 36×36 | 1296 | 9 | all | 5 | 63 | %96 | Easy |
| 11 | **Tamarind** | `level-3344-fruit-tamarind.level.json` | 36×36 | 1296 | 7 | all | 5 | 63 | %96 | Easy |
| 12 | **Salak** | `level-3345-fruit-salak.level.json` | 36×36 | 1296 | 8 | all | 5 | 70 | %96 | Easy |
| 13 | **Cherry** | `level-357-fruit-cherry.level.json` | 36×36 | 1296 | 6 | all | 5 | 66 | %92 | Easy |
| 14 | **Redcurrant** | `level-3340-fruit-redcurrant.level.json` | 36×36 | 1296 | 9 | all | 5 | 65 | %92 | Easy |
| 15 | **Lemon** | `level-358-fruit-lemon.level.json` | 36×36 | 1296 | 5 | bottom | 5 | 67 | %88 | Medium |
| 16 | **Grapefruit** | `level-2480-fruit-grapefruit.level.json` | 36×36 | 1296 | 5 | all | 5 | 60 | %88 | Medium |
| 17 | **Orange** | `level-359-fruit-orange.level.json` | 36×36 | 1296 | 8 | all | 5 | 59 | %83 | Medium |
| 18 | **Pear** | `level-360-fruit-pear.level.json` | 36×36 | 1296 | 6 | all | 5 | 57 | %79 | Medium |
| 19 | **Papaya** | `level-2481-fruit-papaya.level.json` | 36×36 | 1296 | 6 | all | 5 | 54 | %79 | Medium |
| 20 | **Banana** | `level-361-fruit-banana.level.json` | 36×36 | 1296 | 6 | all | 5 | 61 | %75 | Medium |
| 21 | **Raspberry** | `level-2482-fruit-raspberry.level.json` | 36×36 | 1296 | 6 | all | 5 | 58 | %71 | Medium |
| 22 | **Persimmon** | `level-2483-fruit-persimmon.level.json` | 36×36 | 1296 | 6 | all | 5 | 61 | %71 | Medium |
| 23 | **Peach** | `level-362-fruit-peach.level.json` | 36×36 | 1296 | 9 | all | 5 | 62 | %67 | Medium |
| 24 | **Dragon Fruit** | `level-2484-fruit-dragon-fruit.level.json` | 36×36 | 1296 | 6 | all | 5 | 60 | %62 | Hard |
| 25 | **Blackberry** | `level-2485-fruit-blackberry.level.json` | 36×36 | 1296 | 6 | all | 5 | 55 | %62 | Hard |
| 26 | **Kiwi** | `level-363-fruit-kiwi.level.json` | 36×36 | 1296 | 8 | all | 5 | 67 | %58 | Hard |
| 27 | **Lychee** | `level-2486-fruit-lychee.level.json` | 36×36 | 1296 | 6 | all | 5 | 59 | %54 | Hard |
| 28 | **Plum** | `level-2487-fruit-plum.level.json` | 36×36 | 1296 | 7 | all | 5 | 62 | %54 | Hard |
| 29 | **Grapes** | `level-364-fruit-grapes.level.json` | 36×36 | 1296 | 7 | all | 5 | 69 | %50 | Hard |
| 30 | **Fig** | `level-2488-fruit-fig.level.json` | 36×36 | 1296 | 7 | all | 5 | 64 | %46 | Hard |
| 31 | **Passion Fruit** | `level-2489-fruit-passion-fruit.level.json` | 36×36 | 1296 | 7 | all | 5 | 70 | %46 | Hard |
| 32 | **Pineapple** | `level-365-fruit-pineapple.level.json` | 36×36 | 1296 | 6 | all | 5 | 67 | %42 | Expert |
| 33 | **Apricot** | `level-2490-fruit-apricot.level.json` | 36×36 | 1296 | 8 | all | 5 | 57 | %38 | Expert |
| 34 | Watermelon | `level-10-watermelon.level.json` | 46×35 | 1610 | 5 | bottom | 5 | 62 | %33 | Expert |

#### 3.11.1 Çilek: cube-hunt'ınki emekli, yerinde 36×36 bir çilek

cube-hunt'ın Strawberry'si 29×29'du ve 314 hücresi boştu: 527 küp. Bu, Fruits'teki öteki meyvelerin (1296 küp) yarısından
azdı. Ayrıca zor seviyelerde boş arka plan desenle doldurulduğu için küp sayısı Very Easy'den Easy'ye 527'den 841'e
sıçrıyordu. Bunun yerine Fruits'i artık öteki meyveler gibi çizilmiş bir çilek açıyor:

- **Yeni bölüm:** `fruit-strawberry` ("Strawberry"), `draw_fruits.py`'de krem zemin ve yumuşak gölge üzerinde kırmızı
  bir çilek, sarı tohumlar ve yeşil çanak: 36×36, 1296 küp, 6 renk. Dikkatli oyuncu ek slotsuz kazanıyor, kazanma
  oranı %100 (Easy). Beş zorluğu: Very Easy %100, Easy %83, Medium %67, Hard %38, Extreme %21.
- **Eski bölüm emekli:** `strawberry` (`level-01-strawberry.level.json`) cube-hunt'ın 10 bölümünden biri; golden testler,
  TS eşdeğerlik testleri ve sahne testleri onu kullanıyor, yayın kilidi de onu bayt bayt koruyor. Bu yüzden dosyası,
  kilit girdisi ve beş zorluğu yerinde kaldı. `themes.json`'daki yeni `retired` listesinde duruyor: hiçbir tema onu
  listelemiyor ve oyun onu hiç açmıyor; Unlock All ile bile açmıyor ([THEMES.md §4](THEMES.md)).
- **Eski kayıtlar:** Eski çileği bitirmiş bir oyuncunun kaydı okunuyor. Fruits'in ilk bölümü artık yeni çilek ve
  bitirilmemiş sayılıyor. Seçili bölüm eski çilekse oyun, oynanacak ilk bölümde açılıyor.

### 3.12 Vegetables: sebzeler (rafta)

Vegetables teması 24 bölüm: sebzeler, en sadeden en kalabalığa (`Tools/level-art/draw_vegetables.py`, kaynaklar
`LevelSources/vegetables/`).

- **Tahta:** 36×36. Açık yeşil zemin (`#eef6e0`, palet rengi 0), altında yumuşak bir gölge; 1296 küp, 5–9 renk.
- **Sebzeler:** Domates, havuç, patates, soğan, turp, biber, salatalık, patlıcan, mısır, bezelye, brokoli ve
  balkabağı.
- **Çizim:** Yalnızca basit şekillerle.
- **Eklenenler:** Sonradan eklenen 12 bölüm (Asparagus, Cabbage, Zucchini, Beetroot, Lettuce, Cauliflower, Brussels
  Sprouts, Artichoke, Celery, Leek, Green Beans ve Turnip), eskilerin arasına zorluklarına göre yerleştirildi; eski
  bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, kazanma oranı %100 ile %38 arasında. Hiçbir bölüm
  öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve vegetables`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı havuç.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Kohlrabi, Romanesco, Swiss Chard, Okra, Fennel Bulb, Jerusalem
  Artichoke, Watercress, Purple Sweet Potato, Celeriac Cross-Section, Turnip Greens Bunch),
  `LevelsToBeAdded/vegetables/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı kademede ikiden fazla bölüm yan yana
  gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Tomato** | `level-366-vegetable-tomato.level.json` | 36×36 | 1296 | 6 | all | 5 | 69 | %100 | Easy |
| 2 | **Okra** | `level-3429-vegetable-okra.level.json` | 36×36 | 1296 | 8 | all | 5 | 68 | %100 | Easy |
| 3 | **Purple Sweet Potato** | `level-3433-vegetable-purple-sweet-potato.level.json` | 36×36 | 1296 | 7 | all | 5 | 68 | %100 | Easy |
| 4 | **Carrot** | `level-367-vegetable-carrot.level.json` | 36×36 | 1296 | 6 | all | 5 | 54 | %96 | Easy |
| 5 | **Asparagus** | `level-2635-vegetable-asparagus.level.json` | 36×36 | 1296 | 5 | all | 5 | 66 | %96 | Easy |
| 6 | **Kohlrabi** | `level-3426-vegetable-kohlrabi.level.json` | 36×36 | 1296 | 7 | all | 5 | 58 | %96 | Easy |
| 7 | **Romanesco** | `level-3427-vegetable-romanesco.level.json` | 36×36 | 1296 | 8 | all | 5 | 54 | %96 | Easy |
| 8 | **Swiss Chard** | `level-3428-vegetable-swiss-chard.level.json` | 36×36 | 1296 | 9 | all | 5 | 71 | %96 | Easy |
| 9 | **Fennel Bulb** | `level-3430-vegetable-fennel-bulb.level.json` | 36×36 | 1296 | 8 | all | 5 | 53 | %96 | Easy |
| 10 | **Jerusalem Artichoke** | `level-3431-vegetable-jerusalem-artichoke.level.json` | 36×36 | 1296 | 8 | all | 5 | 59 | %96 | Easy |
| 11 | **Watercress** | `level-3432-vegetable-watercress.level.json` | 36×36 | 1296 | 8 | all | 5 | 63 | %96 | Easy |
| 12 | **Celeriac Cross-Section** | `level-3434-vegetable-celeriac-cross-section.level.json` | 36×36 | 1296 | 7 | all | 5 | 63 | %96 | Easy |
| 13 | **Turnip Greens Bunch** | `level-3435-vegetable-turnip-greens-bunch.level.json` | 36×36 | 1296 | 8 | all | 5 | 72 | %96 | Easy |
| 14 | **Potato** | `level-368-vegetable-potato.level.json` | 36×36 | 1296 | 5 | all | 5 | 57 | %92 | Easy |
| 15 | **Cabbage** | `level-2636-vegetable-cabbage.level.json` | 36×36 | 1296 | 5 | all | 5 | 59 | %92 | Easy |
| 16 | **Onion** | `level-369-vegetable-onion.level.json` | 36×36 | 1296 | 6 | all | 5 | 55 | %88 | Medium |
| 17 | **Zucchini** | `level-2637-vegetable-zucchini.level.json` | 36×36 | 1296 | 6 | all | 5 | 63 | %88 | Medium |
| 18 | **Radish** | `level-370-vegetable-radish.level.json` | 36×36 | 1296 | 8 | all | 5 | 56 | %83 | Medium |
| 19 | **Beetroot** | `level-2638-vegetable-beetroot.level.json` | 36×36 | 1296 | 6 | all | 5 | 56 | %83 | Medium |
| 20 | **Pepper** | `level-371-vegetable-pepper.level.json` | 36×36 | 1296 | 7 | all | 5 | 64 | %79 | Medium |
| 21 | **Lettuce** | `level-2639-vegetable-lettuce.level.json` | 36×36 | 1296 | 6 | all | 5 | 63 | %79 | Medium |
| 22 | **Cucumber** | `level-372-vegetable-cucumber.level.json` | 36×36 | 1296 | 6 | all | 5 | 60 | %75 | Medium |
| 23 | **Cauliflower** | `level-2640-vegetable-cauliflower.level.json` | 36×36 | 1296 | 6 | all | 5 | 67 | %75 | Medium |
| 24 | **Brussels Sprouts** | `level-2641-vegetable-brussels-sprouts.level.json` | 36×36 | 1296 | 6 | all | 5 | 61 | %71 | Medium |
| 25 | **Artichoke** | `level-2642-vegetable-artichoke.level.json` | 36×36 | 1296 | 7 | all | 5 | 56 | %71 | Medium |
| 26 | **Eggplant** | `level-373-vegetable-eggplant.level.json` | 36×36 | 1296 | 6 | all | 5 | 68 | %67 | Medium |
| 27 | **Celery** | `level-2643-vegetable-celery.level.json` | 36×36 | 1296 | 7 | all | 5 | 65 | %62 | Hard |
| 28 | **Leek** | `level-2644-vegetable-leek.level.json` | 36×36 | 1296 | 9 | all | 5 | 61 | %62 | Hard |
| 29 | **Corn** | `level-374-vegetable-corn.level.json` | 36×36 | 1296 | 7 | all | 5 | 69 | %58 | Hard |
| 30 | **Green Beans** | `level-2645-vegetable-green-beans.level.json` | 36×36 | 1296 | 7 | all | 5 | 59 | %54 | Hard |
| 31 | **Peas** | `level-375-vegetable-peas.level.json` | 36×36 | 1296 | 7 | all | 5 | 64 | %50 | Hard |
| 32 | **Turnip** | `level-2646-vegetable-turnip.level.json` | 36×36 | 1296 | 8 | all | 5 | 63 | %46 | Hard |
| 33 | **Broccoli** | `level-376-vegetable-broccoli.level.json` | 36×36 | 1296 | 5 | sides | 5 | 63 | %42 | Expert |
| 34 | **Pumpkin** | `level-377-vegetable-pumpkin.level.json` | 36×36 | 1296 | 9 | all | 5 | 63 | %38 | Expert |

### 3.13 Amusement Park: lunapark (rafta)

Amusement Park teması 24 bölüm: lunaparktan görüntüler, en sadeden en kalabalığa
(`Tools/level-art/draw_amusement_park.py`, kaynaklar `LevelSources/amusement-park/`).

- **Tahta:** 48×48 (10 resim 48×36). Çimen üzerinde gökyüzü (`#bde4ff`, palet rengi 0); 2304 küp (48×36 olanlarda 1728),
  5–9 renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (14 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 10 resim 48×36 kaldı:
  Balloons, Cotton Candy, Popcorn, Circus Tent, Bumper Car, Drop Tower, Pirate Ship, Hook-a-Duck, Carousel, Roller
  Coaster.
- **Bölümler:** Balonlar, pamuk şeker, patlamış mısır, bilet, sirk çadırı, çarpışan araba, salıncak, serbest düşüş
  kulesi, salıncak gemi, atlıkarınca, dönme dolap ve hız treni.
- **Çizim:** Yalnızca basit şekillerle.
- **Eklenenler:** Sonradan eklenen 12 bölüm (Log Flume, Bounce House, Candy Apple, Ring Toss, Mini Train, Pendulum Ride,
  Hall of Mirrors, Teacup Ride, Ticket Booth, Water Slide, Hook-a-Duck ve Sky Ride), eskilerin arasına zorluklarına göre
  yerleştirildi; eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, kazanma oranı %100 ile %38 arasında. Hiçbir bölüm
  öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve amusement-park`; tema oyunun temalarının sonuna eklenir,
  2 bölümle açılır, kapağı dönme dolap.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Bottle Knockdown Booth, Game Token Counter, Lake Fountain, Inflatable
  Ball Target, Carousel Platform Shadow, Climbing Ladder Prize Stand, Striped Slide Tower, Pulley Prize Cabinet,
  Illuminated Entrance Arch, Night Amusement Park Panorama), `LevelsToBeAdded/amusement-park/` paketinden; dosyaları
  raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%71);
  eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy
  olduğundan aynı kademede ikiden fazla bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Balloons** | `level-378-park-balloons.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %100 | Easy |
| 2 | **Log Flume** | `level-2683-park-log-flume.level.json` | 48×48 | 2304 | 8 | all | 5 | 71 | %100 | Easy |
| 3 | **Illuminated Entrance Arch** | `level-3444-park-illuminated-entrance-arch.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %100 | Easy |
| 4 | **Cotton Candy** | `level-379-park-cotton-candy.level.json` | 48×36 | 1728 | 6 | sides | 5 | 62 | %96 | Easy |
| 5 | **Bounce House** | `level-2684-park-bounce-house.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %96 | Easy |
| 6 | **Bottle Knockdown Booth** | `level-3436-park-bottle-knockdown-booth.level.json` | 48×36 | 1728 | 12 | all | 5 | 65 | %96 | Easy |
| 7 | **Game Token Counter** | `level-3437-park-game-token-counter.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 8 | **Lake Fountain** | `level-3438-park-lake-fountain.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 9 | **Inflatable Ball Target** | `level-3439-park-inflatable-ball-target.level.json` | 48×36 | 1728 | 13 | all | 5 | 64 | %96 | Easy |
| 10 | **Carousel Platform Shadow** | `level-3440-park-carousel-platform-shadow.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 11 | **Climbing Ladder Prize Stand** | `level-3441-park-climbing-ladder-prize-stand.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %96 | Easy |
| 12 | **Striped Slide Tower** | `level-3442-park-striped-slide-tower.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 13 | **Night Amusement Park Panorama** | `level-3445-park-night-amusement-panorama.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 14 | **Popcorn** | `level-380-park-popcorn.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %92 | Easy |
| 15 | **Candy Apple** | `level-2685-park-candy-apple.level.json` | 48×48 | 2304 | 6 | all | 5 | 65 | %92 | Easy |
| 16 | **Ticket** | `level-381-park-ticket.level.json` | 48×48 | 2304 | 5 | all | 5 | 62 | %88 | Medium |
| 17 | **Ring Toss** | `level-2686-park-ring-toss.level.json` | 48×48 | 2304 | 6 | all | 5 | 65 | %88 | Medium |
| 18 | **Circus Tent** | `level-382-park-circus-tent.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %83 | Medium |
| 19 | **Mini Train** | `level-2687-park-mini-train.level.json` | 48×48 | 2304 | 8 | sides | 5 | 65 | %83 | Medium |
| 20 | **Bumper Car** | `level-383-park-bumper-car.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %79 | Medium |
| 21 | **Pendulum Ride** | `level-2688-park-pendulum-ride.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 64 | %79 | Medium |
| 22 | **Swing Ride** | `level-384-park-swing-ride.level.json` | 48×48 | 2304 | 9 | all | 5 | 67 | %75 | Medium |
| 23 | **Hall of Mirrors** | `level-2689-park-hall-of-mirrors.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %75 | Medium |
| 24 | **Teacup Ride** | `level-2690-park-teacup-ride.level.json` | 48×48 | 2304 | 8 | sides | 5 | 67 | %71 | Medium |
| 25 | **Pulley Prize Cabinet** | `level-3443-park-pulley-prize-cabinet.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %71 | Medium |
| 26 | **Drop Tower** | `level-385-park-drop-tower.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %67 | Medium |
| 27 | **Ticket Booth** | `level-2691-park-ticket-booth.level.json` | 48×48 | 2304 | 8 | all | 5 | 68 | %62 | Hard |
| 28 | **Water Slide** | `level-2692-park-water-slide.level.json` | 48×48 | 2304 | 8 | sides | 5 | 70 | %62 | Hard |
| 29 | **Pirate Ship** | `level-386-park-pirate-ship.level.json` | 48×36 | 1728 | 7 | all | 5 | 63 | %58 | Hard |
| 30 | **Hook-a-Duck** | `level-2693-park-hook-a-duck.level.json` | 48×36 | 1728 | 9 | all | 5 | 59 | %54 | Hard |
| 31 | **Carousel** | `level-387-park-carousel.level.json` | 48×36 | 1728 | 7 | sides | 5 | 64 | %50 | Hard |
| 32 | **Sky Ride** | `level-2694-park-sky-ride.level.json` | 48×48 | 2304 | 9 | sides | 5 | 74 | %46 | Hard |
| 33 | **Ferris Wheel** | `level-388-park-ferris-wheel.level.json` | 48×48 | 2304 | 9 | all | 5 | 65 | %42 | Expert |
| 34 | **Roller Coaster** | `level-389-park-roller-coaster.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %38 | Expert |

### 3.14 Food: yemekler (oyunda)

Food teması 24 bölüm ve oyunda, Fruits'ten sonra. 23 yemek ve cube-hunt'ın **Ice Cream**'i var. Ice Cream Nature
temasından taşındı; dosyası cube-hunt'ın, değişmedi (`themeId` "default"; temasını `themes.json` belirliyor, yayın
kilidi aynı). Bölümler zorluk sırasıyla dizili; Ice Cream (%50) Kebab ile Simit arasında
(`Tools/level-art/draw_food.py`, kaynaklar `LevelSources/food/`).

- **Tahta:** Yeni yemekler 36×36. Sıcak şeftali rengi zemin (`#fde8d7`, palet rengi 0), altında yumuşak bir gölge;
  1296 küp, 5–9 renk.
- **Yemekler:** Kurabiye, donut, patates kızartması, cupcake, sandviç, sosisli, hamburger, pizza, taco, pankek ve suşi;
  sonradan tarçınlı çörek, soğan halkası, cheesecake, brownie, milkshake, makaron, muffin, nachos, kebap, simit,
  lazanya ve omlet.
- **Çizim:** Yalnızca basit şekillerle.
- **Zorluk:** Sonradan eklenen 12 yemek paketin sonunda ama temada zorluklarına göre ilk 11'in arasında; en zoru
  Omelette (%33, Expert) temayı kapatıyor. Hiçbir bölüm öncekinden kolay değil, aynı basamakta en çok iki bölüm var.
  Dikkatli oyuncu her tepsiyi ek slotsuz kazanıyor.
- **Tema:** 2 Fruits bölümüyle açılır, kapağı pizza.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Baklava, Kol Böreği, Mantı Bowl, Hummus Plate, Belgian Waffle, Cheese
  Ravioli, Samosa, Gyoza Fan, Marble Cake, Paella Pan), `LevelsToBeAdded/food/` paketinden; dosyaları raftakilerden
  sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%92); eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı
  kademede ikiden fazla bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Cookie** | `level-390-food-cookie.level.json` | 36×36 | 1296 | 5 | all | 5 | 67 | %100 | Easy |
| 2 | **Kol Böreği** | `level-3347-food-kol-boregi.level.json` | 36×36 | 1296 | 8 | all | 5 | 69 | %100 | Easy |
| 3 | **Donut** | `level-391-food-donut.level.json` | 36×36 | 1296 | 7 | all | 5 | 62 | %96 | Easy |
| 4 | **Cinnamon Roll** | `level-2491-food-cinnamon-roll.level.json` | 36×36 | 1296 | 5 | all | 5 | 62 | %96 | Easy |
| 5 | **Baklava** | `level-3346-food-baklava.level.json` | 36×36 | 1296 | 9 | all | 5 | 66 | %96 | Easy |
| 6 | **Mantı Bowl** | `level-3348-food-manti-bowl.level.json` | 36×36 | 1296 | 10 | all | 5 | 64 | %96 | Easy |
| 7 | **Belgian Waffle** | `level-3350-food-belgian-waffle.level.json` | 36×36 | 1296 | 10 | all | 5 | 62 | %96 | Easy |
| 8 | **Cheese Ravioli** | `level-3351-food-cheese-ravioli.level.json` | 36×36 | 1296 | 10 | all | 5 | 51 | %96 | Easy |
| 9 | **Samosa** | `level-3352-food-samosa.level.json` | 36×36 | 1296 | 9 | all | 5 | 62 | %96 | Easy |
| 10 | **Gyoza Fan** | `level-3353-food-gyoza-fan.level.json` | 36×36 | 1296 | 11 | all | 5 | 60 | %96 | Easy |
| 11 | **Marble Cake** | `level-3354-food-marble-cake.level.json` | 36×36 | 1296 | 9 | all | 5 | 61 | %96 | Easy |
| 12 | **Paella Pan** | `level-3355-food-paella-pan.level.json` | 36×36 | 1296 | 11 | all | 5 | 65 | %96 | Easy |
| 13 | **Fries** | `level-392-food-fries.level.json` | 36×36 | 1296 | 5 | all | 5 | 64 | %92 | Easy |
| 14 | **Hummus Plate** | `level-3349-food-hummus-plate.level.json` | 36×36 | 1296 | 11 | all | 5 | 63 | %92 | Easy |
| 15 | **Cupcake** | `level-393-food-cupcake.level.json` | 36×36 | 1296 | 7 | all | 5 | 61 | %88 | Medium |
| 16 | **Onion Rings** | `level-2492-food-onion-rings.level.json` | 36×36 | 1296 | 6 | all | 5 | 66 | %88 | Medium |
| 17 | **Sandwich** | `level-394-food-sandwich.level.json` | 36×36 | 1296 | 7 | all | 5 | 54 | %83 | Medium |
| 18 | **Hot Dog** | `level-395-food-hot-dog.level.json` | 36×36 | 1296 | 6 | all | 5 | 57 | %79 | Medium |
| 19 | **Cheesecake** | `level-2493-food-cheesecake.level.json` | 36×36 | 1296 | 6 | all | 5 | 56 | %79 | Medium |
| 20 | **Burger** | `level-396-food-burger.level.json` | 36×36 | 1296 | 7 | all | 5 | 66 | %75 | Medium |
| 21 | **Brownie** | `level-2494-food-brownie.level.json` | 36×36 | 1296 | 6 | all | 5 | 61 | %71 | Medium |
| 22 | **Milkshake** | `level-2495-food-milkshake.level.json` | 36×36 | 1296 | 6 | all | 5 | 61 | %71 | Medium |
| 23 | **Pizza** | `level-397-food-pizza.level.json` | 36×36 | 1296 | 6 | all | 5 | 54 | %67 | Medium |
| 24 | **Macaron** | `level-2496-food-macaron.level.json` | 36×36 | 1296 | 7 | all | 5 | 65 | %62 | Hard |
| 25 | **Muffin** | `level-2497-food-muffin.level.json` | 36×36 | 1296 | 7 | all | 5 | 62 | %62 | Hard |
| 26 | **Taco** | `level-398-food-taco.level.json` | 36×36 | 1296 | 7 | all | 5 | 60 | %58 | Hard |
| 27 | **Nachos** | `level-2498-food-nachos.level.json` | 36×36 | 1296 | 7 | all | 5 | 54 | %54 | Hard |
| 28 | **Kebab** | `level-2499-food-kebab.level.json` | 36×36 | 1296 | 7 | all | 5 | 60 | %54 | Hard |
| 29 | Ice Cream | `level-09-ice-cream.level.json` | 36×46 | 1656 | 7 | bottom | 5 | 62 | %50 | Hard |
| 30 | **Simit** | `level-2500-food-simit.level.json` | 36×36 | 1296 | 7 | all | 5 | 61 | %46 | Hard |
| 31 | **Lasagna** | `level-2501-food-lasagna.level.json` | 36×36 | 1296 | 8 | all | 5 | 64 | %46 | Hard |
| 32 | **Pancakes** | `level-399-food-pancakes.level.json` | 36×36 | 1296 | 7 | all | 5 | 60 | %42 | Expert |
| 33 | **Sushi** | `level-400-food-sushi.level.json` | 36×36 | 1296 | 7 | all | 5 | 60 | %38 | Expert |
| 34 | **Omelette** | `level-2502-food-omelette.level.json` | 36×36 | 1296 | 9 | all | 5 | 64 | %33 | Expert |

### 3.15 Boats: deniz araçları (rafta)

Boats teması 24 bölüm: tekneler ve gemiler, en sadeden en kalabalığa (`Tools/level-art/draw_boats.py`, kaynaklar
`LevelSources/boats/`).

- **Tahta:** 48×48 (Tugboat 48×36). Denizin üstünde gökyüzü (`#cfeaff`, palet rengi 0; deniz `#2f7fc1`) ve küçük
  dalgalar; 2304 küp (Tugboat 1728), 7–11 renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı tek renk gökyüzü, alt satırı tek renk deniz olan 23'üne
  `Tools/level-art/pad_to_48x48.py` üste 6 satır gökyüzü, alta 6 satır deniz ekledi (§1.2). Tugboat'ın dumanı üst
  kenara değdiği için 48×36 kaldı.
- **Bölümler:** Kano, sandal, yelkenli, jet ski, sürat teknesi, balıkçı teknesi, römorkör, denizaltı, feribot, yat,
  yük gemisi ve yolcu gemisi.
- **Çizim:** Yalnızca basit şekillerle.
- **Eklenenler:** Sonradan eklenen 12 bölüm (Kayak, Rubber Dinghy, Catamaran, Icebreaker, Lifeboat, Hovercraft, Aircraft
  Carrier, Gondola, Houseboat, Paddle Steamer, Viking Longship ve Dragon Boat), eskilerin arasına zorluklarına göre
  yerleştirildi; eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, kazanma oranı %100 ile %38 arasında. Hiçbir bölüm
  öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve boats`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı yelkenli.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Hydrofoil, Twin-Hull River Barge, Cable-Laying Ship, Floating Crane
  Vessel, Three-Masted Schooner, Oceanographic Vessel, Sidewheel Canal Service Boat, Sailing Trimaran, Offshore Rescue
  Vessel, Seabed Dredger), `LevelsToBeAdded/boats/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin
  arasına zorluklarına göre yerleştirildi (kazanma oranları %96–%96); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı kademede ikiden fazla bölüm yan yana
  gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Canoe** | `level-401-boat-canoe.level.json` | 48×48 | 2304 | 7 | all | 5 | 72 | %100 | Easy |
| 2 | **Rowboat** | `level-402-boat-rowboat.level.json` | 48×48 | 2304 | 7 | all | 5 | 71 | %96 | Easy |
| 3 | **Kayak** | `level-2647-boat-kayak.level.json` | 48×48 | 2304 | 7 | all | 5 | 73 | %96 | Easy |
| 4 | **Hydrofoil** | `level-3446-boat-hydrofoil.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 5 | **Twin-Hull River Barge** | `level-3447-boat-twin-hull-river-barge.level.json` | 48×36 | 1728 | 15 | all | 5 | 68 | %96 | Easy |
| 6 | **Cable-Laying Ship** | `level-3448-boat-cable-laying-ship.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 7 | **Floating Crane Vessel** | `level-3449-boat-floating-crane-vessel.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 8 | **Three-Masted Schooner** | `level-3450-boat-three-masted-schooner.level.json` | 48×36 | 1728 | 12 | all | 5 | 74 | %96 | Easy |
| 9 | **Oceanographic Vessel** | `level-3451-boat-oceanographic-vessel.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 10 | **Sidewheel Canal Service Boat** | `level-3452-boat-canal-sidewheel-service-boat.level.json` | 48×36 | 1728 | 14 | all | 5 | 65 | %96 | Easy |
| 11 | **Sailing Trimaran** | `level-3453-boat-sailing-trimaran.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %96 | Easy |
| 12 | **Offshore Rescue Vessel** | `level-3454-boat-offshore-rescue-vessel.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 13 | **Seabed Dredger** | `level-3455-boat-seabed-dredger.level.json` | 48×36 | 1728 | 14 | all | 5 | 71 | %96 | Easy |
| 14 | **Sailboat** | `level-403-boat-sailboat.level.json` | 48×48 | 2304 | 8 | all | 5 | 66 | %92 | Easy |
| 15 | **Rubber Dinghy** | `level-2648-boat-rubber-dinghy.level.json` | 48×48 | 2304 | 8 | all | 5 | 67 | %92 | Easy |
| 16 | **Jet Ski** | `level-404-boat-jet-ski.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %88 | Medium |
| 17 | **Catamaran** | `level-2649-boat-catamaran.level.json` | 48×48 | 2304 | 8 | all | 5 | 61 | %88 | Medium |
| 18 | **Speedboat** | `level-405-boat-speedboat.level.json` | 48×48 | 2304 | 7 | sides | 5 | 65 | %83 | Medium |
| 19 | **Icebreaker** | `level-2650-boat-icebreaker.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %83 | Medium |
| 20 | **Fishing Boat** | `level-406-boat-fishing-boat.level.json` | 48×48 | 2304 | 10 | all | 5 | 72 | %79 | Medium |
| 21 | **Lifeboat** | `level-2651-boat-lifeboat.level.json` | 48×48 | 2304 | 8 | all | 5 | 68 | %79 | Medium |
| 22 | **Tugboat** | `level-407-boat-tugboat.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %75 | Medium |
| 23 | **Hovercraft** | `level-2652-boat-hovercraft.level.json` | 48×48 | 2304 | 8 | all | 5 | 66 | %75 | Medium |
| 24 | **Aircraft Carrier** | `level-2653-boat-aircraft-carrier.level.json` | 48×48 | 2304 | 8 | sides | 5 | 68 | %71 | Medium |
| 25 | **Gondola** | `level-2654-boat-gondola.level.json` | 48×48 | 2304 | 10 | all | 5 | 71 | %67 | Medium |
| 26 | **Submarine** | `level-408-boat-submarine.level.json` | 48×48 | 2304 | 7 | all | 5 | 70 | %67 | Medium |
| 27 | **Houseboat** | `level-2655-boat-houseboat.level.json` | 48×48 | 2304 | 10 | all | 5 | 66 | %62 | Hard |
| 28 | **Paddle Steamer** | `level-2656-boat-paddle-steamer.level.json` | 48×48 | 2304 | 8 | all | 5 | 68 | %62 | Hard |
| 29 | **Ferry** | `level-409-boat-ferry.level.json` | 48×48 | 2304 | 9 | all | 5 | 70 | %58 | Hard |
| 30 | **Viking Longship** | `level-2657-boat-viking-longship.level.json` | 48×48 | 2304 | 8 | all | 5 | 64 | %54 | Hard |
| 31 | **Dragon Boat** | `level-2658-boat-dragon-boat.level.json` | 48×48 | 2304 | 9 | sides | 5 | 70 | %54 | Hard |
| 32 | **Yacht** | `level-410-boat-yacht.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %50 | Hard |
| 33 | **Cargo Ship** | `level-411-boat-cargo-ship.level.json` | 48×48 | 2304 | 11 | all | 5 | 74 | %42 | Expert |
| 34 | **Cruise Ship** | `level-412-boat-cruise-ship.level.json` | 48×48 | 2304 | 10 | all | 5 | 74 | %38 | Expert |

### 3.16 Aircraft: hava araçları (rafta)

Aircraft teması 24 bölüm: uçan şeyler, en sadeden en kalabalığa (`Tools/level-art/draw_aircraft.py`, kaynaklar
`LevelSources/aircraft/`).

- **Tahta:** 48×48 (2 resim 48×36). Birkaç bulutlu gökyüzü (`#a9d8ff`, palet rengi 0); deniz uçağının altında su; 2304
  küp (48×36 olanlarda 1728), 4–11 renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (22 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 2 resim 48×36 kaldı: Hot
  Air Balloon, Control Tower.
- **Bölümler:** Kâğıt uçak, sıcak hava balonu, zeplin, planör, çift kanatlı uçak, pervaneli uçak, deniz uçağı,
  helikopter, drone, savaş uçağı, kargo uçağı ve yolcu uçağı.
- **Çizim:** Yalnızca basit şekillerle.
- **Eklenenler:** Sonradan eklenen 12 bölüm (Supersonic Jet, Business Jet, Air Ambulance, Gyrocopter, Paraglider,
  Tiltrotor, Hang Glider, Crop Duster, Stunt Plane, Water Bomber, Control Tower ve Airport), eskilerin arasına
  zorluklarına göre yerleştirildi; eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, kazanma oranı %100 ile %38 arasında. Hiçbir bölüm
  öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve aircraft`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı yolcu uçağı.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Motor Glider, Uncrewed Cargo Wing, Twin-Fuselage Carrier, Scientific
  Observation Aircraft, Solar-Powered Aircraft, Stratospheric Research Balloon, Vertical Tail-Sitter, Experimental
  Canard Aircraft, Tandem-Rotor Heavy Helicopter, Amphibious Ultralight), `LevelsToBeAdded/aircraft/` paketinden;
  dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları
  %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin
  çoğu Easy olduğundan aynı kademede ikiden fazla bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Paper Plane** | `level-413-air-paper-plane.level.json` | 48×48 | 2304 | 4 | all | 5 | 71 | %100 | Easy |
| 2 | **Experimental Canard Aircraft** | `level-3463-air-experimental-canard-aircraft.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %100 | Easy |
| 3 | **Hot Air Balloon** | `level-414-air-hot-air-balloon.level.json` | 48×36 | 1728 | 6 | all | 5 | 61 | %96 | Easy |
| 4 | **Supersonic Jet** | `level-2659-air-supersonic-jet.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %96 | Easy |
| 5 | **Motor Glider** | `level-3456-air-motor-glider.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 6 | **Uncrewed Cargo Wing** | `level-3457-air-uncrewed-cargo-wing.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 7 | **Twin-Fuselage Carrier** | `level-3458-air-twin-fuselage-carrier.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %96 | Easy |
| 8 | **Scientific Observation Aircraft** | `level-3459-air-scientific-observation-aircraft.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 9 | **Solar-Powered Aircraft** | `level-3460-air-solar-powered-aircraft.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 10 | **Stratospheric Research Balloon** | `level-3461-air-stratospheric-research-balloon.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 11 | **Vertical Tail-Sitter** | `level-3462-air-vertical-tail-sitter.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 12 | **Tandem-Rotor Heavy Helicopter** | `level-3464-air-tandem-rotor-heavy-helicopter.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 13 | **Amphibious Ultralight** | `level-3465-air-amphibious-ultralight.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %96 | Easy |
| 14 | **Blimp** | `level-415-air-blimp.level.json` | 48×48 | 2304 | 7 | all | 5 | 65 | %92 | Easy |
| 15 | **Business Jet** | `level-2660-air-business-jet.level.json` | 48×48 | 2304 | 5 | all | 5 | 70 | %92 | Easy |
| 16 | **Glider** | `level-416-air-glider.level.json` | 48×48 | 2304 | 5 | all | 5 | 66 | %88 | Medium |
| 17 | **Air Ambulance** | `level-2661-air-ambulance.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %88 | Medium |
| 18 | **Biplane** | `level-417-air-biplane.level.json` | 48×48 | 2304 | 6 | all | 5 | 61 | %83 | Medium |
| 19 | **Gyrocopter** | `level-2662-air-gyrocopter.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %83 | Medium |
| 20 | **Propeller Plane** | `level-418-air-propeller-plane.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %79 | Medium |
| 21 | **Paraglider** | `level-2663-air-paraglider.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %79 | Medium |
| 22 | **Seaplane** | `level-419-air-seaplane.level.json` | 48×48 | 2304 | 7 | all | 5 | 63 | %75 | Medium |
| 23 | **Tiltrotor** | `level-2664-air-tiltrotor.level.json` | 48×48 | 2304 | 6 | all | 5 | 61 | %75 | Medium |
| 24 | **Hang Glider** | `level-2665-air-hang-glider.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %71 | Medium |
| 25 | **Crop Duster** | `level-2666-air-crop-duster.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %71 | Medium |
| 26 | **Helicopter** | `level-420-air-helicopter.level.json` | 48×48 | 2304 | 6 | all | 5 | 74 | %67 | Medium |
| 27 | **Stunt Plane** | `level-2667-air-stunt-plane.level.json` | 48×48 | 2304 | 7 | all | 5 | 63 | %62 | Hard |
| 28 | **Water Bomber** | `level-2668-air-water-bomber.level.json` | 48×48 | 2304 | 8 | all | 5 | 71 | %62 | Hard |
| 29 | **Drone** | `level-421-air-drone.level.json` | 48×48 | 2304 | 7 | all | 5 | 64 | %58 | Hard |
| 30 | **Control Tower** | `level-2669-air-control-tower.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %54 | Hard |
| 31 | **Fighter Jet** | `level-422-air-fighter-jet.level.json` | 48×48 | 2304 | 7 | all | 5 | 68 | %50 | Hard |
| 32 | **Airport** | `level-2670-air-airport.level.json` | 48×48 | 2304 | 11 | all | 5 | 71 | %46 | Hard |
| 33 | **Cargo Plane** | `level-423-air-cargo-plane.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %42 | Expert |
| 34 | **Airliner** | `level-424-air-airliner.level.json` | 48×48 | 2304 | 9 | all | 5 | 70 | %38 | Expert |

### 3.17 Land Vehicles: kara araçları (rafta)

Land Vehicles teması 24 bölüm: karada giden araçlar, en sadeden en kalabalığa
(`Tools/level-art/draw_land_vehicles.py`, kaynaklar `LevelSources/land-vehicles/`). Cars (oyunda) ve Construction
(rafta) temalarındaki araçlar tekrar edilmedi.

- **Tahta:** 48×48 (3 resim 48×36). Şeritli bir yolun (`#7d8597`) üstünde gökyüzü (`#cde9fb`, palet rengi 0); metro
  treni çoğu karanlık tünelinde (gökyüzü ilk renk değil); 2304 küp (48×36 olanlarda 1728), 6–11 renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (21 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 3 resim 48×36 kaldı:
  Snowplow, Funicular, Steam Train.
- **Bölümler:** Kaykay, bisiklet, motosiklet, go-kart, kargo minibüsü, ambulans, polis arabası, karavan, çöp kamyonu,
  canavar kamyon, tramvay ve buharlı tren.
- **Çizim:** Yalnızca basit şekillerle.
- **Eklenenler:** Sonradan eklenen 12 bölüm (Minivan, Armored Truck, Unicycle, Cable Car, Tandem Bicycle, Snowplow,
  Horse Carriage, Subway Train, Rickshaw, Funicular, Food Truck ve Freight Train), eskilerin arasına zorluklarına göre
  yerleştirildi; eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, kazanma oranı %100 ile %38 arasında. Hiçbir bölüm
  öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve land-vehicles`; tema oyunun temalarının sonuna eklenir,
  2 bölümle açılır, kapağı buharlı tren.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Cargo Tricycle, Hand-Pump Rail Draisine, Tracked Runway Maintenance
  Vehicle, Mobile Library, Articulated City Bus, Travel Trailer, Desert Tour Bus, Shuttered Cargo Motorcycle,
  Double-Deck Commuter Train, Side-Opening Exhibition Vehicle), `LevelsToBeAdded/land-vehicles/` paketinden; dosyaları
  raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %96–%38);
  eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy
  olduğundan aynı kademede ikiden fazla bölüm yan yana gelebiliyor.
  Temayı artık bu eklemeden **Mobile Library** (%38) kapatıyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Skateboard** | `level-425-land-skateboard.level.json` | 48×48 | 2304 | 7 | all | 5 | 70 | %100 | Easy |
| 2 | **Bicycle** | `level-426-land-bicycle.level.json` | 48×48 | 2304 | 6 | all | 5 | 58 | %96 | Easy |
| 3 | **Minivan** | `level-2671-land-minivan.level.json` | 48×48 | 2304 | 9 | all | 5 | 68 | %96 | Easy |
| 4 | **Cargo Tricycle** | `level-3466-land-cargo-tricycle.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 5 | **Hand-Pump Rail Draisine** | `level-3467-land-hand-pump-rail-draisine.level.json` | 48×36 | 1728 | 13 | all | 5 | 72 | %96 | Easy |
| 6 | **Tracked Runway Maintenance Vehicle** | `level-3468-land-tracked-runway-maintenance-vehicle.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 7 | **Desert Tour Bus** | `level-3472-land-desert-tour-bus.level.json` | 48×36 | 1728 | 12 | all | 5 | 61 | %96 | Easy |
| 8 | **Shuttered Cargo Motorcycle** | `level-3473-land-shuttered-cargo-motorcycle.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 9 | **Double-Deck Commuter Train** | `level-3474-land-double-deck-commuter-train.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 10 | **Side-Opening Exhibition Vehicle** | `level-3475-land-side-opening-exhibition-vehicle.level.json` | 48×36 | 1728 | 15 | all | 5 | 68 | %96 | Easy |
| 11 | **Motorcycle** | `level-427-land-motorcycle.level.json` | 48×48 | 2304 | 8 | all | 5 | 68 | %92 | Easy |
| 12 | **Armored Truck** | `level-2672-land-armored-truck.level.json` | 48×48 | 2304 | 9 | all | 5 | 63 | %92 | Easy |
| 13 | **Articulated City Bus** | `level-3470-land-articulated-city-bus.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %92 | Easy |
| 14 | **Go-Kart** | `level-428-land-go-kart.level.json` | 48×48 | 2304 | 8 | all | 5 | 71 | %88 | Medium |
| 15 | **Unicycle** | `level-2673-land-unicycle.level.json` | 48×48 | 2304 | 9 | all | 5 | 70 | %88 | Medium |
| 16 | **Delivery Van** | `level-429-land-delivery-van.level.json` | 48×48 | 2304 | 9 | all | 5 | 71 | %83 | Medium |
| 17 | **Cable Car** | `level-2674-land-cable-car.level.json` | 48×48 | 2304 | 8 | sides | 5 | 71 | %83 | Medium |
| 18 | **Ambulance** | `level-430-land-ambulance.level.json` | 48×48 | 2304 | 9 | all | 5 | 71 | %79 | Medium |
| 19 | **Tandem Bicycle** | `level-2675-land-tandem-bicycle.level.json` | 48×48 | 2304 | 9 | sides | 5 | 70 | %79 | Medium |
| 20 | **Police Car** | `level-431-land-police-car.level.json` | 48×48 | 2304 | 9 | all | 5 | 69 | %75 | Medium |
| 21 | **Snowplow** | `level-2676-land-snowplow.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %75 | Medium |
| 22 | **Travel Trailer** | `level-3471-land-travel-trailer.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %75 | Medium |
| 23 | **Horse Carriage** | `level-2677-land-horse-carriage.level.json` | 48×48 | 2304 | 9 | all | 5 | 78 | %71 | Medium |
| 24 | **Subway Train** | `level-2678-land-subway-train.level.json` | 48×48 | 2304 | 10 | all | 5 | 62 | %71 | Medium |
| 25 | **Camper Van** | `level-432-land-camper-van.level.json` | 48×48 | 2304 | 10 | all | 5 | 74 | %67 | Medium |
| 26 | **Rickshaw** | `level-2679-land-rickshaw.level.json` | 48×48 | 2304 | 11 | all | 5 | 75 | %62 | Hard |
| 27 | **Funicular** | `level-2680-land-funicular.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %62 | Hard |
| 28 | **Garbage Truck** | `level-433-land-garbage-truck.level.json` | 48×48 | 2304 | 11 | all | 5 | 70 | %58 | Hard |
| 29 | **Food Truck** | `level-2681-land-food-truck.level.json` | 48×48 | 2304 | 11 | all | 5 | 71 | %54 | Hard |
| 30 | **Freight Train** | `level-2682-land-freight-train.level.json` | 48×48 | 2304 | 11 | all | 5 | 73 | %54 | Hard |
| 31 | **Monster Truck** | `level-434-land-monster-truck.level.json` | 48×48 | 2304 | 10 | all | 5 | 74 | %50 | Hard |
| 32 | **Tram** | `level-435-land-tram.level.json` | 48×48 | 2304 | 9 | all | 5 | 72 | %42 | Expert |
| 33 | **Steam Train** | `level-436-land-steam-train.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %38 | Expert |
| 34 | **Mobile Library** | `level-3469-land-mobile-library.level.json` | 48×36 | 1728 | 15 | all | 5 | 66 | %38 | Expert |

### 3.18 Instruments: müzik aletleri (rafta)

Instruments teması 24 bölüm: müzik aletleri, en sadeden en kalabalığa (`Tools/level-art/draw_instruments.py`,
kaynaklar `LevelSources/instruments/`).

- **Tahta:** 48×36. Ahşap bir sahnenin (`#c8935a`) üstünde lavanta rengi duvar (`#efe6ff`, palet rengi 0); bazı
  bölümlerde küçük notalar; 1728 küp, 5–13 renk.
- **Bölümler:** Üçgen zil, marakas, tef, davul, trompet, ksilofon, gitar, keman, saksafon, arp, akordeon ve piyano.
- **Çizim:** Yalnızca basit şekillerle. Piyanonun kasasında açık renkli bir panel var: tek renkli koyu kasa, Hard
  seviyesini kazanılabilir tepsisi olmayacak kadar zorlaştırıyordu.
- **Eklenenler:** Sonradan eklenen 12 bölüm (Harmonica, French Horn, Cymbals, Clarinet, Tuba, Ukulele, Oboe, Cello,
  Double Bass, Bongo Drums, Bagpipes ve Pipe Organ), eskilerin arasına zorluklarına göre yerleştirildi; eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, kazanma oranı %100 ile %38 arasında. Hiçbir bölüm
  öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve instruments`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı gitar.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Kalimba, Ocarina, Baglama, Oud, Ney Flute, Qanun, Kemence, Steelpan,
  Hurdy-Gurdy, Glass Harmonica), `LevelsToBeAdded/instruments/` paketinden; dosyaları raftakilerden sonraki
  numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%96); eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı
  kademede ikiden fazla bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Music Triangle** | `level-437-music-triangle.level.json` | 48×36 | 1728 | 5 | all | 5 | 72 | %100 | Easy |
| 2 | **Oud** | `level-3479-music-oud.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %100 | Easy |
| 3 | **Maracas** | `level-438-music-maracas.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 4 | **Harmonica** | `level-2695-music-harmonica.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %96 | Easy |
| 5 | **Kalimba** | `level-3476-music-kalimba.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 6 | **Ocarina** | `level-3477-music-ocarina.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %96 | Easy |
| 7 | **Baglama** | `level-3478-music-baglama.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %96 | Easy |
| 8 | **Ney Flute** | `level-3480-music-ney.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %96 | Easy |
| 9 | **Qanun** | `level-3481-music-qanun.level.json` | 48×36 | 1728 | 6 | all | 5 | 61 | %96 | Easy |
| 10 | **Kemence** | `level-3482-music-kemence.level.json` | 48×36 | 1728 | 7 | all | 5 | 59 | %96 | Easy |
| 11 | **Steelpan** | `level-3483-music-steelpan.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 12 | **Hurdy-Gurdy** | `level-3484-music-hurdy-gurdy.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 13 | **Glass Harmonica** | `level-3485-music-glass-harmonica.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 14 | **Tambourine** | `level-439-music-tambourine.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %92 | Easy |
| 15 | **French Horn** | `level-2696-music-french-horn.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %92 | Easy |
| 16 | **Drum** | `level-440-music-drum.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %88 | Medium |
| 17 | **Cymbals** | `level-2697-music-cymbals.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %88 | Medium |
| 18 | **Trumpet** | `level-441-music-trumpet.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %83 | Medium |
| 19 | **Clarinet** | `level-2698-music-clarinet.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %83 | Medium |
| 20 | **Xylophone** | `level-442-music-xylophone.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %79 | Medium |
| 21 | **Tuba** | `level-2699-music-tuba.level.json` | 48×36 | 1728 | 7 | all | 5 | 60 | %79 | Medium |
| 22 | **Guitar** | `level-443-music-guitar.level.json` | 48×36 | 1728 | 7 | sides | 5 | 60 | %75 | Medium |
| 23 | **Ukulele** | `level-2700-music-ukulele.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %75 | Medium |
| 24 | **Oboe** | `level-2701-music-oboe.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %71 | Medium |
| 25 | **Violin** | `level-444-music-violin.level.json` | 48×36 | 1728 | 8 | sides | 5 | 71 | %67 | Medium |
| 26 | **Cello** | `level-2702-music-cello.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %67 | Medium |
| 27 | **Double Bass** | `level-2703-music-double-bass.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %62 | Hard |
| 28 | **Bongo Drums** | `level-2704-music-bongo-drums.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %62 | Hard |
| 29 | **Saxophone** | `level-445-music-saxophone.level.json` | 48×36 | 1728 | 8 | bottom | 5 | 62 | %58 | Hard |
| 30 | **Bagpipes** | `level-2705-music-bagpipes.level.json` | 48×36 | 1728 | 8 | all | 5 | 75 | %54 | Hard |
| 31 | **Harp** | `level-446-music-harp.level.json` | 48×36 | 1728 | 7 | bottom | 5 | 69 | %50 | Hard |
| 32 | **Pipe Organ** | `level-2706-music-pipe-organ.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %46 | Hard |
| 33 | **Accordion** | `level-447-music-accordion.level.json` | 48×36 | 1728 | 8 | all | 5 | 61 | %42 | Expert |
| 34 | **Piano** | `level-448-music-piano.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %38 | Expert |

### 3.19 Sports: spor aletleri ve sporlar (rafta)

Sports teması 24 bölüm: 12 spor aleti ve 8 spor sahnesi, kolaydan zora (`Tools/level-art/draw_sports.py`, kaynaklar
`LevelSources/sports/`).

- **Aletler (12):** Dambıl, futbol topu, basketbol topu, badminton topu, beyzbol, tenis, masa tenisi, golf, bowling,
  boks eldiveni, hokey ve paten. 48×36; çizgili ahşap sahanın (`#d7a46b`) üstünde açık renkli spor salonu duvarı
  (`#e6eef6`, palet rengi 0). Voleybol topu bu ölçekte tanınmadığı için badminton topu kondu.
- **Sahneler (8):** Masa tenisi masası, tenis kortu, futbol kalesi, basketbol potası, futbol sahası, plaj voleybolu,
  yüzme havuzu ve kayak pisti. Her biri 48×36'lık kendi yerini çiziyor (kort, saha, kumsal, havuz, pist).
- **Ekleme:** Sahneler aletlerden sonra eklendi. Alet bölümleri değişmedi (yayın kilidinde). İlk dört sahne aletlerin
  arasındaki zorluk boşluklarına oturdu (%71, %63, %54, %46), son dördü patenden sonra geliyor (%33, %29, %25, %21).
  Tema baştan sona her bölümde biraz daha zor.
- **Renk:** 2304 küp (48×36 olanlarda 1728), 5–10 renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (22 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 2 resim 48×36 kaldı:
  Cricket Bat, Soccer Field.
- **Eklenenler:** Sonradan eklenen 4 bölüm (Rugby Ball, Cricket Bat, Surfboard ve Archery Target), eskilerin arasına
  zorluklarına göre yerleştirildi; eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, kazanma oranı %100 ile %21 arasında. Hiçbir bölüm
  öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve sports`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı futbol topu.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Archery Target Lane, Fencing Piste, Rowing Race Lane, Curling House,
  Cricket Wickets, Baseball Diamond, Rugby Goal Posts, Climbing Wall, Cycle Velodrome, Jumping Hurdles),
  `LevelsToBeAdded/sports/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına
  göre yerleştirildi (kazanma oranları %100–%71); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi.
  Tema artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı kademede ikiden fazla bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Dumbbell** | `level-449-sport-dumbbell.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %100 | Easy |
| 2 | **Curling House** | `level-3489-sport-curling-house.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %100 | Easy |
| 3 | **Rugby Goal Posts** | `level-3492-sport-rugby-posts.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %100 | Easy |
| 4 | **Jumping Hurdles** | `level-3495-sport-jumping-hurdles.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %100 | Easy |
| 5 | **Soccer Ball** | `level-450-sport-soccer-ball.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %96 | Easy |
| 6 | **Archery Target Lane** | `level-3486-sport-archery-target-range.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 7 | **Fencing Piste** | `level-3487-sport-fencing-piste.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %96 | Easy |
| 8 | **Rowing Race Lane** | `level-3488-sport-rowing-race-lane.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 9 | **Cricket Wickets** | `level-3490-sport-cricket-wickets.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 10 | **Baseball Diamond** | `level-3491-sport-baseball-diamond.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %96 | Easy |
| 11 | **Basketball** | `level-451-sport-basketball.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %92 | Easy |
| 12 | **Rugby Ball** | `level-2707-sport-rugby-ball.level.json` | 48×48 | 2304 | 5 | sides | 5 | 66 | %92 | Easy |
| 13 | **Climbing Wall** | `level-3493-sport-climbing-wall.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %92 | Easy |
| 14 | **Shuttlecock** | `level-452-sport-shuttlecock.level.json` | 48×48 | 2304 | 8 | all | 5 | 65 | %88 | Medium |
| 15 | **Baseball** | `level-453-sport-baseball.level.json` | 48×48 | 2304 | 7 | all | 5 | 70 | %83 | Medium |
| 16 | **Tennis** | `level-454-sport-tennis.level.json` | 48×48 | 2304 | 7 | all | 5 | 68 | %79 | Medium |
| 17 | **Ping-Pong** | `level-455-sport-ping-pong.level.json` | 48×48 | 2304 | 9 | all | 5 | 72 | %75 | Medium |
| 18 | **Table Tennis** | `level-461-sport-table-tennis.level.json` | 48×48 | 2304 | 7 | all | 5 | 73 | %71 | Medium |
| 19 | **Cricket Bat** | `level-2708-sport-cricket-bat.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %71 | Medium |
| 20 | **Cycle Velodrome** | `level-3494-sport-cycle-velodrome.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %71 | Medium |
| 21 | **Golf** | `level-456-sport-golf.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 67 | %67 | Medium |
| 22 | **Surfboard** | `level-2709-sport-surfboard.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 70 | %67 | Medium |
| 23 | **Tennis Court** | `level-462-sport-tennis-court.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %62 | Hard |
| 24 | **Bowling** | `level-457-sport-bowling.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 76 | %58 | Hard |
| 25 | **Archery Target** | `level-2710-sport-archery-target.level.json` | 48×48 | 2304 | 9 | all | 5 | 64 | %58 | Hard |
| 26 | **Soccer Goal** | `level-463-sport-soccer-goal.level.json` | 48×48 | 2304 | 6 | all | 5 | 62 | %54 | Hard |
| 27 | **Boxing Glove** | `level-458-sport-boxing-glove.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %50 | Hard |
| 28 | **Basketball Hoop** | `level-464-sport-basketball-hoop.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %46 | Hard |
| 29 | **Hockey** | `level-459-sport-hockey.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 67 | %42 | Expert |
| 30 | **Roller Skate** | `level-460-sport-roller-skate.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 68 | %38 | Expert |
| 31 | **Soccer Field** | `level-465-sport-soccer-field.level.json` | 48×36 | 1728 | 6 | all | 5 | 58 | %33 | Expert |
| 32 | **Beach Volleyball** | `level-466-sport-beach-volleyball.level.json` | 48×48 | 2304 | 10 | all | 5 | 64 | %29 | Expert |
| 33 | **Swimming Pool** | `level-467-sport-swimming-pool.level.json` | 48×48 | 2304 | 7 | all | 5 | 73 | %25 | Expert |
| 34 | **Ski Slope** | `level-468-sport-ski-slope.level.json` | 48×48 | 2304 | 10 | all | 5 | 72 | %21 | Expert |

### 3.20 New Year: yılbaşı (rafta)

New Year teması 24 bölüm: yılbaşından görüntüler, en sadeden en kalabalığa (`Tools/level-art/draw_new_year.py`,
kaynaklar `LevelSources/new-year/`).

- **Tahta:** 48×48 (11 resim 48×36). Karlı bir gece (`#1d2b5a`, palet rengi 0), yerde kar (`#d6e2f5`); 2304 küp (48×36
  olanlarda 1728), 5–11 renk. Kar ilk çizimde beyaza çok yakındı (`#f4f8ff`) ve bazı bölümlerde ikisi tek renge
  birleşiyordu; açık maviye boyandı, kar taneleri de ondan ayrışıyor.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (13 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 11 resim 48×36 kaldı.
- **Bölümler:** Yılbaşı süsü, baston şeker, hediye, çan, Noel Baba şapkası, çorap, zencefilli kurabiye adam, kardan
  adam, ren geyiği, kızak, yılbaşı ağacı ve havai fişekler.
- **Çizim:** Yalnızca basit şekillerle.
- **Eklenenler:** Sonradan eklenen 12 bölüm (Calendar Page, Hot Cocoa, Ice Skates, Mistletoe, Party Horn, Ice Castle,
  Wreath, Paper Lantern, Woolly Scarf, Confetti, Countdown Clock ve Garland), eskilerin arasına zorluklarına göre
  yerleştirildi; eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, kazanma oranı %100 ile %38 arasında. Hiçbir bölüm
  öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve new-year`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı yılbaşı ağacı.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Paper Snowflake Chain, Snowy Village, New Year Market Stall, Snowy
  Window Lights, Midnight Confetti Scene, Cookie Cutter Collection, Year-End Calendar Turn, Lighted Door Wreath,
  Ice-Rink Clock, Rooftop String Lights), `LevelsToBeAdded/new-year/` paketinden; dosyaları raftakilerden sonraki
  numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %96–%83); eski bölümlerin dosyaları
  ve kendi aralarındaki sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı kademede
  ikiden fazla bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Bauble** | `level-469-newyear-bauble.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %100 | Easy |
| 2 | **Candy Cane** | `level-470-newyear-candy-cane.level.json` | 48×48 | 2304 | 5 | all | 5 | 69 | %96 | Easy |
| 3 | **Calendar Page** | `level-2711-newyear-calendar-page.level.json` | 48×48 | 2304 | 6 | all | 5 | 61 | %96 | Easy |
| 4 | **Paper Snowflake Chain** | `level-3496-newyear-paper-snowflake-chain.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %96 | Easy |
| 5 | **New Year Market Stall** | `level-3498-newyear-new-year-market-stall.level.json` | 48×36 | 1728 | 11 | all | 5 | 63 | %96 | Easy |
| 6 | **Snowy Window Lights** | `level-3499-newyear-snowy-window-lights.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 7 | **Cookie Cutter Collection** | `level-3501-newyear-cookie-cutter-collection.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %96 | Easy |
| 8 | **Year-End Calendar Turn** | `level-3502-newyear-year-end-calendar-turn.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 9 | **Ice-Rink Clock** | `level-3504-newyear-ice-rink-clock.level.json` | 48×36 | 1728 | 11 | all | 5 | 63 | %96 | Easy |
| 10 | **Rooftop String Lights** | `level-3505-newyear-rooftop-string-lights.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 11 | **Gift** | `level-471-newyear-gift.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %92 | Easy |
| 12 | **Hot Cocoa** | `level-2712-newyear-hot-cocoa.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %92 | Easy |
| 13 | **Snowy Village** | `level-3497-newyear-snowy-village.level.json` | 48×36 | 1728 | 14 | all | 5 | 65 | %92 | Easy |
| 14 | **Midnight Confetti Scene** | `level-3500-newyear-midnight-confetti-scene.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %92 | Easy |
| 15 | **Bell** | `level-472-newyear-bell.level.json` | 48×36 | 1728 | 8 | all | 5 | 59 | %88 | Medium |
| 16 | **Ice Skates** | `level-2713-newyear-ice-skates.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %88 | Medium |
| 17 | **Santa Hat** | `level-473-newyear-santa-hat.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %83 | Medium |
| 18 | **Mistletoe** | `level-2714-newyear-mistletoe.level.json` | 48×36 | 1728 | 7 | all | 5 | 67 | %83 | Medium |
| 19 | **Lighted Door Wreath** | `level-3503-newyear-lighted-door-wreath.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %83 | Medium |
| 20 | **Stocking** | `level-474-newyear-stocking.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %79 | Medium |
| 21 | **Party Horn** | `level-2715-newyear-party-horn.level.json` | 48×48 | 2304 | 7 | all | 5 | 70 | %79 | Medium |
| 22 | **Gingerbread** | `level-475-newyear-gingerbread.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 58 | %75 | Medium |
| 23 | **Ice Castle** | `level-2716-newyear-ice-castle.level.json` | 48×36 | 1728 | 7 | all | 5 | 71 | %75 | Medium |
| 24 | **Wreath** | `level-2717-newyear-wreath.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %71 | Medium |
| 25 | **Snowman** | `level-476-newyear-snowman.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %67 | Medium |
| 26 | **Paper Lantern** | `level-2718-newyear-paper-lantern.level.json` | 48×36 | 1728 | 7 | all | 5 | 71 | %67 | Medium |
| 27 | **Woolly Scarf** | `level-2719-newyear-woolly-scarf.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %62 | Hard |
| 28 | **Confetti** | `level-2720-newyear-confetti.level.json` | 48×48 | 2304 | 9 | all | 5 | 71 | %62 | Hard |
| 29 | **Reindeer** | `level-477-newyear-reindeer.level.json` | 48×36 | 1728 | 8 | sides | 5 | 65 | %58 | Hard |
| 30 | **Countdown Clock** | `level-2721-newyear-countdown-clock.level.json` | 48×48 | 2304 | 11 | all | 5 | 72 | %54 | Hard |
| 31 | **Sleigh** | `level-478-newyear-sleigh.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 69 | %50 | Hard |
| 32 | **Garland** | `level-2722-newyear-garland.level.json` | 48×48 | 2304 | 11 | all | 5 | 62 | %46 | Hard |
| 33 | **New Year Tree** | `level-479-newyear-tree.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %42 | Expert |
| 34 | **Fireworks** | `level-480-newyear-fireworks.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %38 | Expert |

### 3.21 Halloween: cadılar bayramı (rafta)

Halloween teması 24 bölüm: cadılar bayramından görüntüler, en sadeden en kalabalığa
(`Tools/level-art/draw_halloween.py`, kaynaklar `LevelSources/halloween/`).

- **Tahta:** 48×48 (4 resim 48×36). Koyu bir tepenin (`#1f3a33`) üstünde mor bir gece (`#3b2a5c`, palet rengi 0), birkaç
  yıldız; 2304 küp (48×36 olanlarda 1728), 5–10 renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (20 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 4 resim 48×36 kaldı: Spider
  Web, Cauldron, Scarecrow, Broomstick.
- **Renkler:** Birbirine çok yakın renk yok (her resimde en yakın iki renk arası RGB'de 48 ve üstü). New Year'da kar ile
  beyaz gibi birleşen çiftler bu yüzden çıkmıyor.
- **Bölümler:** Şeker, hayalet, yarasa, cadı şapkası, balkabağı feneri, örümcek ağı, mum, kazan, kara kedi, süpürge,
  baykuş ve perili ev.
- **Çizim:** Yalnızca basit şekillerle.
- **Eklenenler:** Sonradan eklenen 12 bölüm (Skeleton, Candy Corn, Tombstone, Mummy, Magic Potion, Pumpkin Patch,
  Vampire Cape, Raven, Scarecrow, Monster Mask, Spell Book ve Treat Bag), eskilerin arasına zorluklarına göre
  yerleştirildi; eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, kazanma oranı %100 ile %38 arasında. Hiçbir bölüm
  öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve halloween`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı balkabağı feneri.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Pumpkin Mask Workshop, Bat Corridor, Witch’s Bookshelf, Shadowy
  Greenhouse, Candy Corn Jar, Glowing Door Knocker, Foggy Gate Arch, Ghost in the Mirror, Orange Glass Lantern,
  Costume Shop Window), `LevelsToBeAdded/halloween/` paketinden; dosyaları raftakilerden sonraki numaralarla.
  Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%79); eski bölümlerin dosyaları ve kendi
  aralarındaki sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı kademede ikiden fazla
  bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Candy** | `level-481-halloween-candy.level.json` | 48×48 | 2304 | 7 | all | 5 | 70 | %100 | Easy |
| 2 | **Bat Corridor** | `level-3507-halloween-bat-corridor.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %100 | Easy |
| 3 | **Ghost** | `level-482-halloween-ghost.level.json` | 48×48 | 2304 | 5 | bottom | 5 | 72 | %96 | Easy |
| 4 | **Skeleton** | `level-2723-halloween-skeleton.level.json` | 48×48 | 2304 | 5 | bottom | 5 | 68 | %96 | Easy |
| 5 | **Pumpkin Mask Workshop** | `level-3506-halloween-pumpkin-mask-workshop.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 6 | **Shadowy Greenhouse** | `level-3509-halloween-shadowy-greenhouse.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %96 | Easy |
| 7 | **Candy Corn Jar** | `level-3510-halloween-candy-corn-jar.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 8 | **Foggy Gate Arch** | `level-3512-halloween-foggy-gate-arch.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 9 | **Ghost in the Mirror** | `level-3513-halloween-ghost-in-the-mirror.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 10 | **Orange Glass Lantern** | `level-3514-halloween-orange-glass-lantern.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 11 | **Costume Shop Window** | `level-3515-halloween-costume-shop-window.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 12 | **Bat** | `level-483-halloween-bat.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %92 | Easy |
| 13 | **Candy Corn** | `level-2724-halloween-candy-corn.level.json` | 48×48 | 2304 | 6 | all | 5 | 73 | %92 | Easy |
| 14 | **Witch Hat** | `level-484-halloween-witch-hat.level.json` | 48×48 | 2304 | 6 | sides | 5 | 69 | %88 | Medium |
| 15 | **Tombstone** | `level-2725-halloween-tombstone.level.json` | 48×48 | 2304 | 6 | sides | 5 | 65 | %88 | Medium |
| 16 | **Witch’s Bookshelf** | `level-3508-halloween-witchs-bookshelf.level.json` | 48×36 | 1728 | 13 | all | 5 | 76 | %88 | Medium |
| 17 | **Jack-o'-Lantern** | `level-485-halloween-jack-o-lantern.level.json` | 48×48 | 2304 | 7 | all | 5 | 68 | %83 | Medium |
| 18 | **Mummy** | `level-2726-halloween-mummy.level.json` | 48×48 | 2304 | 7 | all | 5 | 64 | %83 | Medium |
| 19 | **Spider Web** | `level-486-halloween-spider-web.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %79 | Medium |
| 20 | **Magic Potion** | `level-2727-halloween-magic-potion.level.json` | 48×48 | 2304 | 7 | all | 5 | 65 | %79 | Medium |
| 21 | **Glowing Door Knocker** | `level-3511-halloween-glowing-door-knocker.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %79 | Medium |
| 22 | **Candle** | `level-487-halloween-candle.level.json` | 48×48 | 2304 | 9 | all | 5 | 69 | %75 | Medium |
| 23 | **Pumpkin Patch** | `level-2728-halloween-pumpkin-patch.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %75 | Medium |
| 24 | **Vampire Cape** | `level-2729-halloween-vampire-cape.level.json` | 48×48 | 2304 | 7 | all | 5 | 63 | %71 | Medium |
| 25 | **Raven** | `level-2730-halloween-raven.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 71 | %71 | Medium |
| 26 | **Cauldron** | `level-488-halloween-cauldron.level.json` | 48×36 | 1728 | 7 | all | 5 | 60 | %67 | Medium |
| 27 | **Scarecrow** | `level-2731-halloween-scarecrow.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %62 | Hard |
| 28 | **Monster Mask** | `level-2732-halloween-monster-mask.level.json` | 48×48 | 2304 | 8 | all | 5 | 72 | %62 | Hard |
| 29 | **Black Cat** | `level-489-halloween-black-cat.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %58 | Hard |
| 30 | **Spell Book** | `level-2733-halloween-spell-book.level.json` | 48×48 | 2304 | 9 | all | 5 | 74 | %54 | Hard |
| 31 | **Broomstick** | `level-490-halloween-broomstick.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %50 | Hard |
| 32 | **Treat Bag** | `level-2734-halloween-treat-bag.level.json` | 48×48 | 2304 | 9 | sides | 5 | 68 | %46 | Hard |
| 33 | **Owl** | `level-491-halloween-owl.level.json` | 48×48 | 2304 | 10 | all | 5 | 65 | %42 | Expert |
| 34 | **Haunted House** | `level-492-halloween-haunted-house.level.json` | 48×48 | 2304 | 7 | all | 5 | 63 | %38 | Expert |

### 3.22 Zoo: hayvanat bahçesi (rafta)

Zoo teması 24 bölüm: hayvanat bahçesi hayvanları, en sadeden en kalabalığa (`Tools/level-art/draw_zoo.py`, kaynaklar
`LevelSources/zoo/`). Animals (oyunda) ve Sea Life (rafta) temalarındaki hayvanlar tekrar edilmedi.

- **Tahta:** 48×48 (10 resim 48×36). Çimenin (`#6cbf4a`) üstünde gökyüzü (`#bfe3f5`, palet rengi 0); suaygırı ve timsah
  suda; 2304 küp (48×36 olanlarda 1728), 4–11 renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (14 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 10 resim 48×36 kaldı:
  Panda, Gazelle, Ostrich, Monkey, Okapi, Giraffe, Komodo Dragon, Lynx, Koala, Kangaroo.
- **Renkler:** Çizim betiği bir resimde birbirine 40'tan yakın (RGB) iki renk bulursa durur; birleşen renk çıkmasın diye.
- **Hayvanlar:** Flamingo, panda, fil, suaygırı, aslan, maymun, zürafa, zebra, koala, kanguru, timsah ve kaplan.
- **Çizim:** Yalnızca basit şekillerle.
- **Eklenenler:** Sonradan eklenen 12 bölüm (Cheetah, Tapir, Gazelle, Warthog, Ostrich, Okapi, Komodo Dragon, Hyena,
  Lynx, Pangolin, Snow Leopard ve Capybara), eskilerin arasına zorluklarına göre yerleştirildi; eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, kazanma oranı %100 ile %38 arasında. Hiçbir bölüm
  öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve zoo`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı aslan.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Bongo Antelope, Silverback Gorilla, White Rhinoceros, Musk Ox, Saiga
  Antelope, Dhole, Arctic Wolf, Red-Crowned Crane, Fossa, Gerenuk), `LevelsToBeAdded/zoo/` paketinden; dosyaları
  raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%96);
  eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy
  olduğundan aynı kademede ikiden fazla bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Flamingo** | `level-493-zoo-flamingo.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %100 | Easy |
| 2 | **Cheetah** | `level-2735-zoo-cheetah.level.json` | 48×48 | 2304 | 5 | all | 5 | 72 | %100 | Easy |
| 3 | **Red-Crowned Crane** | `level-3523-zoo-red-crowned-crane.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %100 | Easy |
| 4 | **Panda** | `level-494-zoo-panda.level.json` | 48×36 | 1728 | 5 | all | 5 | 68 | %96 | Easy |
| 5 | **Tapir** | `level-2736-zoo-tapir.level.json` | 48×48 | 2304 | 5 | all | 5 | 57 | %96 | Easy |
| 6 | **Bongo Antelope** | `level-3516-zoo-bongo-antelope.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 7 | **Silverback Gorilla** | `level-3517-zoo-silverback-gorilla.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %96 | Easy |
| 8 | **White Rhinoceros** | `level-3518-zoo-white-rhinoceros.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 9 | **Musk Ox** | `level-3519-zoo-musk-ox.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 10 | **Saiga Antelope** | `level-3520-zoo-saiga-antelope.level.json` | 48×36 | 1728 | 7 | all | 5 | 60 | %96 | Easy |
| 11 | **Dhole** | `level-3521-zoo-dhole.level.json` | 48×36 | 1728 | 10 | all | 5 | 59 | %96 | Easy |
| 12 | **Arctic Wolf** | `level-3522-zoo-arctic-wolf.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 13 | **Fossa** | `level-3524-zoo-fossa.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %96 | Easy |
| 14 | **Gerenuk** | `level-3525-zoo-gerenuk.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 15 | **Elephant** | `level-495-zoo-elephant.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %92 | Easy |
| 16 | **Gazelle** | `level-2737-zoo-gazelle.level.json` | 48×36 | 1728 | 5 | all | 5 | 62 | %92 | Easy |
| 17 | **Hippo** | `level-496-zoo-hippo.level.json` | 48×48 | 2304 | 6 | all | 5 | 78 | %88 | Medium |
| 18 | **Warthog** | `level-2738-zoo-warthog.level.json` | 48×48 | 2304 | 6 | sides | 5 | 65 | %88 | Medium |
| 19 | **Lion** | `level-497-zoo-lion.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %83 | Medium |
| 20 | **Ostrich** | `level-2739-zoo-ostrich.level.json` | 48×36 | 1728 | 6 | all | 5 | 71 | %83 | Medium |
| 21 | **Monkey** | `level-498-zoo-monkey.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %79 | Medium |
| 22 | **Okapi** | `level-2740-zoo-okapi.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %79 | Medium |
| 23 | **Giraffe** | `level-499-zoo-giraffe.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %75 | Medium |
| 24 | **Komodo Dragon** | `level-2741-zoo-komodo-dragon.level.json` | 48×36 | 1728 | 11 | all | 5 | 63 | %75 | Medium |
| 25 | **Hyena** | `level-2742-zoo-hyena.level.json` | 48×48 | 2304 | 6 | all | 5 | 76 | %71 | Medium |
| 26 | **Lynx** | `level-2743-zoo-lynx.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %71 | Medium |
| 27 | **Zebra** | `level-500-zoo-zebra.level.json` | 48×48 | 2304 | 4 | bottom | 5 | 66 | %67 | Medium |
| 28 | **Pangolin** | `level-2744-zoo-pangolin.level.json` | 48×48 | 2304 | 7 | all | 5 | 75 | %62 | Hard |
| 29 | **Koala** | `level-501-zoo-koala.level.json` | 48×36 | 1728 | 7 | all | 5 | 67 | %58 | Hard |
| 30 | **Snow Leopard** | `level-2745-zoo-snow-leopard.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 72 | %54 | Hard |
| 31 | **Kangaroo** | `level-502-zoo-kangaroo.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %50 | Hard |
| 32 | **Capybara** | `level-2746-zoo-capybara.level.json` | 48×48 | 2304 | 9 | bottom | 5 | 67 | %46 | Hard |
| 33 | **Crocodile** | `level-503-zoo-crocodile.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 58 | %42 | Expert |
| 34 | **Tiger** | `level-504-zoo-tiger.level.json` | 48×48 | 2304 | 7 | all | 5 | 66 | %38 | Expert |

### 3.23 Sky: gökyüzü (rafta)

Sky teması 24 bölüm: gökyüzündeki şeyler ve olaylar, en sadeden en kalabalığa (`Tools/level-art/draw_sky.py`, kaynaklar
`LevelSources/sky/`). Space, Planets, Aircraft (rafta) ve Nature (oyunda; gökkuşağı, gün batımı) temalarındaki
bölümler tekrar edilmedi.

- **Tahta:** 48×48 (9 resim 48×36). Üç gökyüzü var:
  - gündüz (`#8ecdf2`), çimenin üstünde;
  - fırtına (`#5f6f86`), ıslak toprağın üstünde;
  - gece (`#16204a`), koyu bir tepenin üstünde (yarım ayda ıslak tepelerin üstünde).

  Gökyüzü palet rengi 0 (fırtına cephesinde önündeki koyu bulut duvarı); 2304 küp (48×36 olanlarda 1728), 3–11 renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (15 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 9 resim 48×36 kaldı:
  Thundercloud, Sunbeams, Rain Shower, Lightning, Contrail, Half Moon, Sun Halo, Tornado, Constellation.
- **Renkler:** Çizim betiği bir resimde birbirine 40'tan yakın (RGB) iki renk bulursa durur.
- **Bölümler:** Bulut, yağmur damlası, kar tanesi, hilal, şimşek, uçurtma, kuşlar, yağmurda şemsiye, hortum, rüzgâr
  gülü, takımyıldız ve kuzey ışıkları.
- **Çizim:** Yalnızca basit şekillerle.
- **Eklenenler:** Sonradan eklenen 12 bölüm (Thundercloud, Sunbeams, Rain Shower, Mackerel Sky, Contrail, Half Moon,
  Moonrise, Night Sky, Sky Lantern, Sun Halo, Storm Front ve Double Rainbow), eskilerin arasına zorluklarına göre
  yerleştirildi; eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, kazanma oranı %100 ile %38 arasında. Hiçbir bölüm
  öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve sky`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı uçurtma.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Sun Dogs, Nacreous Clouds, Lenticular Cloud, Twilight Rays, Star Trail
  Arc, Noctilucent Clouds, Winged Seed Shower, Lunar Halo, Blue Hour Horizon, Undulating Cloud Deck),
  `LevelsToBeAdded/sky/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre
  yerleştirildi (kazanma oranları %100–%62); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema
  artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı kademede ikiden fazla bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Cloud** | `level-505-sky-cloud.level.json` | 48×48 | 2304 | 3 | all | 5 | 69 | %100 | Easy |
| 2 | **Thundercloud** | `level-2747-sky-thundercloud.level.json` | 48×36 | 1728 | 4 | all | 5 | 69 | %100 | Easy |
| 3 | **Nacreous Clouds** | `level-3527-sky-nacreous-clouds.level.json` | 48×36 | 1728 | 7 | all | 5 | 71 | %100 | Easy |
| 4 | **Twilight Rays** | `level-3529-sky-twilight-rays.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %100 | Easy |
| 5 | **Noctilucent Clouds** | `level-3531-sky-noctilucent-clouds.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %100 | Easy |
| 6 | **Blue Hour Horizon** | `level-3534-sky-blue-hour-horizon.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %100 | Easy |
| 7 | **Undulating Cloud Deck** | `level-3535-sky-undulating-cloud-deck.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %100 | Easy |
| 8 | **Raindrop** | `level-506-sky-raindrop.level.json` | 48×48 | 2304 | 5 | sides | 5 | 76 | %96 | Easy |
| 9 | **Sunbeams** | `level-2748-sky-sunbeams.level.json` | 48×36 | 1728 | 4 | all | 5 | 58 | %96 | Easy |
| 10 | **Sun Dogs** | `level-3526-sky-sun-dogs.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %96 | Easy |
| 11 | **Winged Seed Shower** | `level-3532-sky-winged-seed-shower.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 12 | **Lunar Halo** | `level-3533-sky-lunar-halo.level.json` | 48×36 | 1728 | 7 | all | 5 | 66 | %96 | Easy |
| 13 | **Snowflake** | `level-507-sky-snowflake.level.json` | 48×48 | 2304 | 4 | all | 5 | 67 | %92 | Easy |
| 14 | **Rain Shower** | `level-2749-sky-rain-shower.level.json` | 48×36 | 1728 | 4 | all | 5 | 62 | %92 | Easy |
| 15 | **Crescent Moon** | `level-508-sky-crescent-moon.level.json` | 48×48 | 2304 | 5 | sides | 5 | 74 | %88 | Medium |
| 16 | **Mackerel Sky** | `level-2750-sky-mackerel-sky.level.json` | 48×48 | 2304 | 4 | all | 5 | 73 | %88 | Medium |
| 17 | **Lightning** | `level-509-sky-lightning.level.json` | 48×36 | 1728 | 5 | sides | 5 | 61 | %83 | Medium |
| 18 | **Contrail** | `level-2751-sky-contrail.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %83 | Medium |
| 19 | **Kite** | `level-510-sky-kite.level.json` | 48×48 | 2304 | 7 | all | 5 | 63 | %79 | Medium |
| 20 | **Half Moon** | `level-2752-sky-half-moon.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %79 | Medium |
| 21 | **Birds** | `level-511-sky-birds.level.json` | 48×48 | 2304 | 5 | sides | 5 | 69 | %75 | Medium |
| 22 | **Moonrise** | `level-2753-sky-moonrise.level.json` | 48×48 | 2304 | 5 | sides | 5 | 73 | %75 | Medium |
| 23 | **Night Sky** | `level-2754-sky-night-sky.level.json` | 48×48 | 2304 | 5 | sides | 5 | 68 | %71 | Medium |
| 24 | **Star Trail Arc** | `level-3530-sky-star-trail-arc.level.json` | 48×36 | 1728 | 7 | all | 5 | 61 | %71 | Medium |
| 25 | **Umbrella** | `level-512-sky-umbrella.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %67 | Medium |
| 26 | **Sky Lantern** | `level-2755-sky-lantern.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %67 | Medium |
| 27 | **Sun Halo** | `level-2756-sky-sun-halo.level.json` | 48×36 | 1728 | 6 | all | 5 | 62 | %62 | Hard |
| 28 | **Lenticular Cloud** | `level-3528-sky-lenticular-cloud.level.json` | 48×36 | 1728 | 7 | all | 5 | 60 | %62 | Hard |
| 29 | **Storm Front** | `level-2757-sky-storm-front.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 61 | %58 | Hard |
| 30 | **Tornado** | `level-513-sky-tornado.level.json` | 48×36 | 1728 | 6 | sides | 5 | 64 | %58 | Hard |
| 31 | **Weather Vane** | `level-514-sky-weather-vane.level.json` | 48×48 | 2304 | 7 | all | 5 | 72 | %50 | Hard |
| 32 | **Double Rainbow** | `level-2758-sky-double-rainbow.level.json` | 48×48 | 2304 | 9 | all | 5 | 70 | %46 | Hard |
| 33 | **Constellation** | `level-515-sky-constellation.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %42 | Expert |
| 34 | **Aurora** | `level-516-sky-aurora.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 62 | %38 | Expert |

### 3.24 Robots: robotlar (rafta)

Robots teması 24 bölüm: robotlar, en sadeden en kalabalığa (`Tools/level-art/draw_robots.py`, kaynaklar
`LevelSources/robots/`). Raftaki drone (Aircraft) ve keşif aracı (Space) tekrar edilmedi.

- **Tahta:** 48×48 (9 resim 48×36). Koyu bir zeminin (`#4a5263`) üstünde açık renkli atölye duvarı (`#dfe6ee`, palet
  rengi 0); su altı robotu denizde (`#3f8fd1`), uzay robotu uzayda; 2304 küp (48×36 olanlarda 1728), 6–11 renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (15 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 9 resim 48×36 kaldı: Robot
  Head, Wheel Bot, Robot Dog, Delivery Bot, Giant Robot, Chef Bot, Robot Band, Mech, Robot Factory.
- **Renkler:** Çizim betiği bir resimde birbirine 40'tan yakın (RGB) iki renk bulursa durur.
- **Bölümler:** Robot kafası, tekerlekli robot, robot süpürge, kurmalı robot, robot köpek, robot kol, örümcek robot,
  yardımcı robot, şef robot, jetpaketli robot, dev robot (mech) ve robot fabrikası.
- **Çizim:** Yalnızca basit şekillerle.
- **Eklenenler:** Sonradan eklenen 12 bölüm (Toy Robot, Robot Cat, Drone Bot, Robot Butler, Delivery Bot, Underwater
  Robot, Space Robot, Gardener Bot, Robot Bird, Giant Robot, Robot Band ve Robot Lab), eskilerin arasına zorluklarına
  göre yerleştirildi; eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, kazanma oranı %100 ile %38 arasında. Hiçbir bölüm
  öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve robots`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı tekerlekli robot.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Snake Robot, Walking-Frame Robot, Riveting Robot, Undersea Exploration
  Rover, Window-Cleaning Robot, Maintenance Arm Pair, Robot Insect Group, Folding Exploration Robot, Rail Camera
  Robot, Robot Chess Table), `LevelsToBeAdded/robots/` paketinden; dosyaları raftakilerden sonraki numaralarla.
  Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%96); eski bölümlerin dosyaları ve kendi
  aralarındaki sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı kademede ikiden fazla
  bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Robot Head** | `level-517-robot-robot-head.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %100 | Easy |
| 2 | **Riveting Robot** | `level-3538-robot-riveting-robot.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %100 | Easy |
| 3 | **Maintenance Arm Pair** | `level-3541-robot-maintenance-arm-pair.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %100 | Easy |
| 4 | **Wheel Bot** | `level-518-robot-wheel-bot.level.json` | 48×36 | 1728 | 7 | all | 5 | 61 | %96 | Easy |
| 5 | **Toy Robot** | `level-2759-robot-toy-robot.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %96 | Easy |
| 6 | **Snake Robot** | `level-3536-robot-snake-robot.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 7 | **Walking-Frame Robot** | `level-3537-robot-walking-frame-robot.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 8 | **Undersea Exploration Rover** | `level-3539-robot-undersea-exploration-rover.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 9 | **Window-Cleaning Robot** | `level-3540-robot-window-cleaning-bot.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %96 | Easy |
| 10 | **Robot Insect Group** | `level-3542-robot-robot-insect-group.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 11 | **Folding Exploration Robot** | `level-3543-robot-folding-exploration-robot.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 12 | **Rail Camera Robot** | `level-3544-robot-rail-camera-robot.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 13 | **Robot Chess Table** | `level-3545-robot-robot-chess-table.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 14 | **Vacuum Robot** | `level-519-robot-vacuum-robot.level.json` | 48×48 | 2304 | 7 | sides | 5 | 63 | %92 | Easy |
| 15 | **Robot Cat** | `level-2760-robot-cat.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %92 | Easy |
| 16 | **Wind-Up Robot** | `level-520-robot-wind-up-robot.level.json` | 48×48 | 2304 | 7 | all | 5 | 62 | %88 | Medium |
| 17 | **Drone Bot** | `level-2761-robot-drone-bot.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %88 | Medium |
| 18 | **Robot Dog** | `level-521-robot-robot-dog.level.json` | 48×36 | 1728 | 7 | all | 5 | 63 | %83 | Medium |
| 19 | **Robot Butler** | `level-2762-robot-butler.level.json` | 48×48 | 2304 | 9 | all | 5 | 62 | %83 | Medium |
| 20 | **Robot Arm** | `level-522-robot-robot-arm.level.json` | 48×48 | 2304 | 6 | sides | 5 | 75 | %79 | Medium |
| 21 | **Delivery Bot** | `level-2763-robot-delivery-bot.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %79 | Medium |
| 22 | **Spider Bot** | `level-523-robot-spider-bot.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %75 | Medium |
| 23 | **Underwater Robot** | `level-2764-robot-underwater-robot.level.json` | 48×48 | 2304 | 8 | all | 5 | 61 | %75 | Medium |
| 24 | **Space Robot** | `level-2765-robot-space-robot.level.json` | 48×48 | 2304 | 7 | all | 5 | 74 | %71 | Medium |
| 25 | **Gardener Bot** | `level-2766-robot-gardener-bot.level.json` | 48×48 | 2304 | 11 | all | 5 | 66 | %71 | Medium |
| 26 | **Helper Bot** | `level-524-robot-helper-bot.level.json` | 48×48 | 2304 | 7 | all | 5 | 71 | %67 | Medium |
| 27 | **Robot Bird** | `level-2767-robot-bird.level.json` | 48×48 | 2304 | 9 | all | 5 | 69 | %62 | Hard |
| 28 | **Giant Robot** | `level-2768-robot-giant-robot.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %62 | Hard |
| 29 | **Chef Bot** | `level-525-robot-chef-bot.level.json` | 48×36 | 1728 | 10 | sides | 5 | 69 | %58 | Hard |
| 30 | **Robot Band** | `level-2769-robot-band.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %54 | Hard |
| 31 | **Jetpack Bot** | `level-526-robot-jetpack-bot.level.json` | 48×48 | 2304 | 8 | all | 5 | 68 | %50 | Hard |
| 32 | **Robot Lab** | `level-2770-robot-lab.level.json` | 48×48 | 2304 | 11 | all | 5 | 72 | %46 | Hard |
| 33 | **Mech** | `level-527-robot-mech.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %42 | Expert |
| 34 | **Robot Factory** | `level-528-robot-robot-factory.level.json` | 48×36 | 1728 | 10 | sides | 5 | 74 | %38 | Expert |

### 3.25 Dinosaurs: dinozorlar (rafta)

Dinosaurs teması 24 bölüm: dinozor çağından şeyler, en sadeden en kalabalığa (`Tools/level-art/draw_dinosaurs.py`,
kaynaklar `LevelSources/dinosaurs/`).

- **Tahta:** 48×48 (9 resim 48×36). Kumlu bir zeminin (`#d9b26f`) üstünde açık renkli tarih öncesi gökyüzü (`#cdeef2`);
  plesiozor mavi gökyüzü altında denizde, mozasor derin suda, fosil kazısı kahverengi toprakta (`#a0703a`); 2304 küp
  (48×36 olanlarda 1728), 4–13 renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (15 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 9 resim 48×36 kaldı:
  Ammonite, Dinosaur Nest, Brachiosaurus, Parasaurolophus, Spinosaurus, Hatchling, Fossil Dig, Volcano, Prehistoric
  Valley.
- **Renkler:** Çizim betiği bir resimde birbirine 40'tan yakın (RGB) iki renk bulursa durur.
- **Bölümler:** Dinozor yumurtası, dinozor kafatası, ammonit fosili, stegosaurus, brachiosaurus, triceratops,
  pteranodon, T. rex, ankylosaurus, yumurtadan çıkan yavru, yanardağ ve tarih öncesi vadi.
- **Çizim:** Yalnızca basit şekillerle.
- **Eklenenler:** Sonradan eklenen 12 bölüm (Dinosaur Footprint, Dinosaur Nest, Iguanodon, Diplodocus, Velociraptor,
  Pachycephalosaurus, Parasaurolophus, Archaeopteryx, Plesiosaur, Spinosaurus, Mosasaur ve Fossil Dig), eskilerin
  arasına zorluklarına göre yerleştirildi; eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, kazanma oranı %100 ile %38 arasında. Hiçbir bölüm
  öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve dinosaurs`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı T. rex.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Allosaurus, Oviraptor, Compsognathus, Therizinosaurus, Carnotaurus,
  Megalosaurus, Protoceratops, Styracosaurus, Ouranosaurus, Oviraptor Nest Cross-Section),
  `LevelsToBeAdded/dinosaurs/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına
  göre yerleştirildi (kazanma oranları %100–%92); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi.
  Tema artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı kademede ikiden fazla bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Dinosaur Egg** | `level-529-dino-egg.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %100 | Easy |
| 2 | **Allosaurus** | `level-3546-dino-allosaurus.level.json` | 48×36 | 1728 | 11 | all | 5 | 75 | %100 | Easy |
| 3 | **Styracosaurus** | `level-3553-dino-styracosaurus.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %100 | Easy |
| 4 | **Dinosaur Skull** | `level-530-dino-skull.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %96 | Easy |
| 5 | **Dinosaur Footprint** | `level-2832-dino-footprint.level.json` | 48×48 | 2304 | 4 | all | 5 | 66 | %96 | Easy |
| 6 | **Compsognathus** | `level-3548-dino-compsognathus.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %96 | Easy |
| 7 | **Therizinosaurus** | `level-3549-dino-therizinosaurus.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 8 | **Carnotaurus** | `level-3550-dino-carnotaurus.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 9 | **Megalosaurus** | `level-3551-dino-megalosaurus.level.json` | 48×36 | 1728 | 12 | all | 5 | 63 | %96 | Easy |
| 10 | **Protoceratops** | `level-3552-dino-protoceratops.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 11 | **Ouranosaurus** | `level-3554-dino-ouranosaurus.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 12 | **Oviraptor Nest Cross-Section** | `level-3555-dino-oviraptor-nest-section.level.json` | 48×36 | 1728 | 8 | all | 5 | 58 | %96 | Easy |
| 13 | **Ammonite** | `level-531-dino-ammonite.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %92 | Easy |
| 14 | **Dinosaur Nest** | `level-2833-dino-nest.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %92 | Easy |
| 15 | **Oviraptor** | `level-3547-dino-oviraptor.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %92 | Easy |
| 16 | **Stegosaurus** | `level-532-dino-stegosaurus.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %88 | Medium |
| 17 | **Iguanodon** | `level-2834-dino-iguanodon.level.json` | 48×48 | 2304 | 7 | all | 5 | 64 | %88 | Medium |
| 18 | **Brachiosaurus** | `level-533-dino-brachiosaurus.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %83 | Medium |
| 19 | **Diplodocus** | `level-2835-dino-diplodocus.level.json` | 48×48 | 2304 | 6 | all | 5 | 63 | %83 | Medium |
| 20 | **Triceratops** | `level-534-dino-triceratops.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 63 | %79 | Medium |
| 21 | **Velociraptor** | `level-2836-dino-velociraptor.level.json` | 48×48 | 2304 | 5 | all | 5 | 74 | %79 | Medium |
| 22 | **Pteranodon** | `level-535-dino-pteranodon.level.json` | 48×48 | 2304 | 8 | all | 5 | 72 | %75 | Medium |
| 23 | **Pachycephalosaurus** | `level-2837-dino-pachycephalosaurus.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 68 | %75 | Medium |
| 24 | **Parasaurolophus** | `level-2838-dino-parasaurolophus.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %71 | Medium |
| 25 | **Archaeopteryx** | `level-2839-dino-archaeopteryx.level.json` | 48×48 | 2304 | 9 | all | 5 | 67 | %71 | Medium |
| 26 | **T. Rex** | `level-536-dino-t-rex.level.json` | 48×48 | 2304 | 8 | all | 5 | 67 | %67 | Medium |
| 27 | **Plesiosaur** | `level-2840-dino-plesiosaur.level.json` | 48×48 | 2304 | 13 | sides | 5 | 66 | %67 | Medium |
| 28 | **Spinosaurus** | `level-2841-dino-spinosaurus.level.json` | 48×36 | 1728 | 13 | all | 5 | 75 | %62 | Hard |
| 29 | **Ankylosaurus** | `level-537-dino-ankylosaurus.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 72 | %58 | Hard |
| 30 | **Hatchling** | `level-538-dino-hatchling.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %50 | Hard |
| 31 | **Mosasaur** | `level-2842-dino-mosasaur.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 74 | %50 | Hard |
| 32 | **Fossil Dig** | `level-2843-dino-fossil-dig.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %46 | Hard |
| 33 | **Volcano** | `level-539-dino-volcano.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %42 | Expert |
| 34 | **Prehistoric Valley** | `level-540-dino-prehistoric-valley.level.json` | 48×36 | 1728 | 13 | all | 5 | 67 | %38 | Expert |

### 3.26 Weather: hava durumu (rafta)

Weather teması 24 bölüm: hava durumları, en sadeden en kalabalığa (`Tools/level-art/draw_weather.py`, kaynaklar
`LevelSources/weather/`). Sky'ın bulutu, yağmur damlası, kar tanesi, şimşeği, şemsiyesi, hortumu ve rüzgar gülü,
Nature'ın gökkuşağı ve gün batımı, Planets'ın Güneş'i ve New Year'ın kardan adamı tekrar edilmedi.

- **Tahta:** 48×48 (14 resim 48×36). Her havanın kendi gökyüzü ve zemini: açık gökyüzü çimen üstünde (`#7cc6f2` /
  `#5aa64a`), gri gökyüzü soluk çimen üstünde (`#a7b1c2` / `#4d7a4a`), fırtına koyu çimen üstünde (`#55617a` /
  `#2f4a36`), kış gökyüzü kar üstünde (`#c3d0e6` / `#f7f9fc`), sıcak gökyüzü kum üstünde (`#ffc46b` / `#c98d4f`); 2304
  küp (48×36 olanlarda 1728), 4–11 renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (10 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 14 resim 48×36 kaldı.
- **Renkler:** Çizim betiği bir resimde birbirine 40'tan yakın (RGB) iki renk bulursa durur.
- **Bölümler:** Güneşli gün, parçalı bulutlu, termometre, rüzgar hortumu (windsock), yağmur çizmeleri, dolu, buz
  sarkıtları, sis, kasırga, tipi, sıcak hava dalgası ve hava durumu haritası.
- **Çizim:** Yalnızca basit şekillerle.
- **Eklenenler:** Sonradan eklenen 12 bölüm (Overcast, Drizzle, Frost, Rainbow After Rain, Sleet, Thunderstorm, Rain
  Gauge, Weather Balloon, Dust Storm, Windy Day, Weather Station ve Barometer), eskilerin arasına zorluklarına göre
  yerleştirildi; eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, kazanma oranı %100 ile %38 arasında. Hiçbir bölüm
  öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve weather`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı parçalı bulutlu.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Leaf with Dew, Doppler Radar, Cold Front Map, Warm Front Map, Wind
  Direction Map, Shower Front, Meeting Fronts, Mountain Rain Shadow, Temperature Inversion, Cloud Base Profile),
  `LevelsToBeAdded/weather/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına
  göre yerleştirildi (kazanma oranları %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi.
  Tema artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı kademede ikiden fazla bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Sunny Day** | `level-541-weather-sunny-day.level.json` | 48×36 | 1728 | 5 | all | 5 | 69 | %100 | Easy |
| 2 | **Leaf with Dew** | `level-3556-weather-dew-leaf.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %100 | Easy |
| 3 | **Shower Front** | `level-3561-weather-shower-front.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %100 | Easy |
| 4 | **Mountain Rain Shadow** | `level-3563-weather-rain-shadow.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %100 | Easy |
| 5 | **Temperature Inversion** | `level-3564-weather-temperature-inversion.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %100 | Easy |
| 6 | **Partly Cloudy** | `level-542-weather-partly-cloudy.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %96 | Easy |
| 7 | **Overcast** | `level-2844-weather-overcast.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %96 | Easy |
| 8 | **Doppler Radar** | `level-3557-weather-doppler-radar.level.json` | 48×36 | 1728 | 9 | all | 5 | 60 | %96 | Easy |
| 9 | **Cold Front Map** | `level-3558-weather-cold-front-map.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %96 | Easy |
| 10 | **Warm Front Map** | `level-3559-weather-warm-front-map.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %96 | Easy |
| 11 | **Wind Direction Map** | `level-3560-weather-wind-direction-map.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %96 | Easy |
| 12 | **Meeting Fronts** | `level-3562-weather-meeting-fronts.level.json` | 48×36 | 1728 | 7 | all | 5 | 58 | %96 | Easy |
| 13 | **Cloud Base Profile** | `level-3565-weather-cloud-base-profile.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %96 | Easy |
| 14 | **Thermometer** | `level-543-weather-thermometer.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %92 | Easy |
| 15 | **Drizzle** | `level-2845-weather-drizzle.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %92 | Easy |
| 16 | **Windsock** | `level-544-weather-windsock.level.json` | 48×48 | 2304 | 5 | all | 5 | 71 | %88 | Medium |
| 17 | **Frost** | `level-2846-weather-frost.level.json` | 48×48 | 2304 | 4 | all | 5 | 70 | %88 | Medium |
| 18 | **Rain Boots** | `level-545-weather-rain-boots.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %83 | Medium |
| 19 | **Rainbow After Rain** | `level-2847-weather-rainbow-after-rain.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %83 | Medium |
| 20 | **Sleet** | `level-2848-weather-sleet.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %79 | Medium |
| 21 | **Thunderstorm** | `level-2849-weather-thunderstorm.level.json` | 48×48 | 2304 | 11 | sides | 5 | 64 | %79 | Medium |
| 22 | **Rain Gauge** | `level-2850-weather-rain-gauge.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %75 | Medium |
| 23 | **Weather Balloon** | `level-2851-weather-balloon.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %75 | Medium |
| 24 | **Hail** | `level-546-weather-hail.level.json` | 48×36 | 1728 | 6 | bottom | 5 | 57 | %71 | Medium |
| 25 | **Dust Storm** | `level-2852-weather-dust-storm.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %71 | Medium |
| 26 | **Icicles** | `level-547-weather-icicles.level.json` | 48×48 | 2304 | 7 | all | 5 | 72 | %67 | Medium |
| 27 | **Windy Day** | `level-2853-weather-windy-day.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %67 | Medium |
| 28 | **Fog** | `level-548-weather-fog.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 58 | %62 | Hard |
| 29 | **Weather Station** | `level-2854-weather-station.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 64 | %62 | Hard |
| 30 | **Hurricane** | `level-549-weather-hurricane.level.json` | 48×48 | 2304 | 6 | all | 5 | 62 | %58 | Hard |
| 31 | **Barometer** | `level-2855-weather-barometer.level.json` | 48×48 | 2304 | 8 | all | 5 | 73 | %54 | Hard |
| 32 | **Blizzard** | `level-550-weather-blizzard.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 69 | %50 | Hard |
| 33 | **Heat Wave** | `level-551-weather-heat-wave.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %42 | Expert |
| 34 | **Weather Map** | `level-552-weather-weather-map.level.json` | 48×48 | 2304 | 10 | all | 5 | 75 | %38 | Expert |

### 3.27 Continents: kıtalar (rafta)

Continents teması 24 bölüm: yedi kıta ve sonunda hepsini birlikte gösteren dünya haritası, en sadeden en kalabalığa
(`Tools/level-art/draw_continents.py`, kaynaklar `LevelSources/continents/`).

- **Tahta:** 48×48 (15 resim 48×36). Mavi deniz (`#2f7fd1`) ve üstünde birkaç enlem ya da boylam çizgisi (`#5aa0e6`);
  bir denizi ya da adayı yakından gösteren haritalarda çizgi yok, Karayip Denizi'nde sığ ve ılık deniz (`#3fc9c9`) her
  yeri dolduruyor; 2304 küp (48×36 olanlarda 1728), 4–9 renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (9 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 15 resim 48×36 kaldı.
- **Çizim:** Kıyılar burada kaba boylam/enlem noktalarından çiziliyor ve tahtaya izdüşürülüyor (Antarktika Güney
  Kutbu'nun üstünden). Kıtaların içinde çöller, ormanlar, dağlar, buzlar ve büyük nehirler aşağı yukarı yerlerinde:
  Sahra, Amazon, And Dağları, Alpler, Himalayalar, Nil, Mississippi gibi. Dünya haritasında her kıtanın kendi rengi
  var.
- **Renkler:** Çizim betiği bir resimde birbirine 40'tan yakın (RGB) iki renk bulursa durur.
- **Bölümler:** Avustralya, Antarktika, Afrika, Güney Amerika, Avrupa, Kuzey Amerika, Asya ve dünya haritası.
- **Eklenenler:** Sonradan eklenen 16 bölüm (Pacific Ocean, Indian Ocean, Mediterranean Sea, Caribbean Sea, Atlantic
  Ocean, Madagascar, Greenland, Iceland, Pacific Islands, Southern Ocean, Arctic Ocean, Scandinavia, Iberian Peninsula,
  Borneo, Arabian Peninsula ve Globe), eskilerin arasına zorluklarına göre yerleştirildi; eski bölümlerin dosyaları ve
  kendi aralarındaki sıraları değişmedi.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, kazanma oranı %100 ile %38 arasında. Hiçbir bölüm
  öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve continents`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı dünya haritası.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Alps to the Adriatic, Nile Delta, Andes Belt, Great Lakes, Mekong
  Delta, New Zealand’s Two Islands, Greenland Fjords, Madagascar’s East Coast, Himalayan Arc, Indonesian Archipelago),
  `LevelsToBeAdded/continents/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı kademede ikiden fazla bölüm yan yana
  gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Australia** | `level-553-continent-australia.level.json` | 48×48 | 2304 | 5 | all | 5 | 73 | %100 | Easy |
| 2 | **Pacific Ocean** | `level-2856-continent-pacific-ocean.level.json` | 48×36 | 1728 | 4 | all | 5 | 67 | %100 | Easy |
| 3 | **Alps to the Adriatic** | `level-3566-continent-alps-to-adriatic.level.json` | 48×36 | 1728 | 9 | all | 5 | 74 | %100 | Easy |
| 4 | **Great Lakes** | `level-3569-continent-great-lakes.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %100 | Easy |
| 5 | **Mekong Delta** | `level-3570-continent-mekong-delta.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %100 | Easy |
| 6 | **Himalayan Arc** | `level-3574-continent-himalayan-arc.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %100 | Easy |
| 7 | **Indian Ocean** | `level-2857-continent-indian-ocean.level.json` | 48×36 | 1728 | 4 | all | 5 | 58 | %96 | Easy |
| 8 | **Mediterranean Sea** | `level-2858-continent-mediterranean-sea.level.json` | 48×36 | 1728 | 5 | all | 5 | 54 | %96 | Easy |
| 9 | **Nile Delta** | `level-3567-continent-nile-delta.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 10 | **Andes Belt** | `level-3568-continent-andes-belt.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 11 | **New Zealand’s Two Islands** | `level-3571-continent-new-zealand-islands.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %96 | Easy |
| 12 | **Greenland Fjords** | `level-3572-continent-greenland-fjords.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 13 | **Madagascar’s East Coast** | `level-3573-continent-madagascar-east-coast.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 14 | **Indonesian Archipelago** | `level-3575-continent-indonesian-archipelago.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %96 | Easy |
| 15 | **Antarctica** | `level-554-continent-antarctica.level.json` | 48×48 | 2304 | 5 | all | 5 | 71 | %92 | Easy |
| 16 | **Caribbean Sea** | `level-2859-continent-caribbean-sea.level.json` | 48×36 | 1728 | 4 | all | 5 | 63 | %92 | Easy |
| 17 | **Atlantic Ocean** | `level-2860-continent-atlantic-ocean.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %88 | Medium |
| 18 | **Madagascar** | `level-2861-continent-madagascar.level.json` | 48×48 | 2304 | 9 | all | 5 | 70 | %88 | Medium |
| 19 | **Africa** | `level-555-continent-africa.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %83 | Medium |
| 20 | **Greenland** | `level-2862-continent-greenland.level.json` | 48×48 | 2304 | 5 | all | 5 | 66 | %83 | Medium |
| 21 | **Iceland** | `level-2863-continent-iceland.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %79 | Medium |
| 22 | **South America** | `level-556-continent-south-america.level.json` | 48×48 | 2304 | 7 | all | 5 | 64 | %75 | Medium |
| 23 | **Pacific Islands** | `level-2864-continent-pacific-islands.level.json` | 48×36 | 1728 | 5 | all | 5 | 57 | %75 | Medium |
| 24 | **Southern Ocean** | `level-2865-continent-southern-ocean.level.json` | 48×36 | 1728 | 5 | all | 5 | 66 | %71 | Medium |
| 25 | **Arctic Ocean** | `level-2866-continent-arctic-ocean.level.json` | 48×36 | 1728 | 6 | all | 5 | 71 | %71 | Medium |
| 26 | **Europe** | `level-557-continent-europe.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %67 | Medium |
| 27 | **Scandinavia** | `level-2867-continent-scandinavia.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %67 | Medium |
| 28 | **Iberian Peninsula** | `level-2868-continent-iberian-peninsula.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %62 | Hard |
| 29 | **Borneo** | `level-2869-continent-borneo.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %62 | Hard |
| 30 | **North America** | `level-558-continent-north-america.level.json` | 48×48 | 2304 | 8 | all | 5 | 66 | %58 | Hard |
| 31 | **Arabian Peninsula** | `level-2870-continent-arabian-peninsula.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %54 | Hard |
| 32 | **Asia** | `level-559-continent-asia.level.json` | 48×48 | 2304 | 8 | all | 5 | 74 | %50 | Hard |
| 33 | **Globe** | `level-2871-continent-globe.level.json` | 48×36 | 1728 | 7 | all | 5 | 66 | %46 | Hard |
| 34 | **World Map** | `level-560-continent-world-map.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %38 | Expert |

### 3.28 Clocks: saatler (rafta)

Clocks teması 24 bölüm: saatler ve zaman ölçerler, en sadeden en kalabalığa (`Tools/level-art/draw_clocks.py`, kaynaklar
`LevelSources/clocks/`).

- **Tahta:** 48×48 (6 resim 48×36). İçeride sıcak renkli bir duvar ahşap zeminin üstünde (`#f2e3c6` / `#9c6b3e`); güneş
  saati, saat kulesi ve istasyon saati dışarıda, gökyüzü çimenin üstünde (`#9fd4f5` / `#5aa64a`); 2304 küp (48×36
  olanlarda 1728), 5–12 renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (18 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 6 resim 48×36 kaldı:
  Wristwatch, Clock Radio, Cuckoo Clock, Grandfather Clock, Astronomical Clock, Clock Tower.
- **Renkler:** Çizim betiği bir resimde birbirine 40'tan yakın (RGB) iki renk bulursa durur.
- **Bölümler:** Duvar saati (saat üç), kum saati, çalar saat (yedi), kol saati (ona on var), kronometre, dijital saat
  (07:30), cep saati, güneş saati, guguklu saat (öğlen), sarkaçlı ayaklı saat, saat kulesi ve saatçi dükkanı.
- **Çizim:** Yalnızca basit şekillerle; yuvarlak kadranlar her seferinde aynı yardımcıyla, saati akrep ve yelkovanla
  göstererek.
- **Eklenenler:** Sonradan eklenen 12 bölüm (Kitchen Timer, Candle Clock, Metronome, Water Clock, Flip Clock, Chess
  Clock, Mantel Clock, Clock Radio, Station Clock, Calendar Clock, Atomic Clock ve Astronomical Clock), eskilerin
  arasına zorluklarına göre yerleştirildi; eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, kazanma oranı %100 ile %38 arasında. Hiçbir bölüm
  öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve clocks`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı çalar saat.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Pendulum Mechanism, Twenty-Four-Hour Dial, Moon-Phase Clock, Nixie Tube
  Clock, World Time Display, Rotating-Disc Clock, Ring Dial Clock, Clock Tower Bell Gears, Day-Length Dial,
  Astronomical Shadow Clock), `LevelsToBeAdded/clocks/` paketinden; dosyaları raftakilerden sonraki numaralarla.
  Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %96–%92); eski bölümlerin dosyaları ve kendi
  aralarındaki sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı kademede ikiden fazla
  bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Wall Clock** | `level-561-clock-wall-clock.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %100 | Easy |
| 2 | **Hourglass** | `level-562-clock-hourglass.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %96 | Easy |
| 3 | **Kitchen Timer** | `level-2771-clock-kitchen-timer.level.json` | 48×48 | 2304 | 7 | all | 5 | 70 | %96 | Easy |
| 4 | **Pendulum Mechanism** | `level-3576-clock-pendulum-mechanism.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 5 | **Twenty-Four-Hour Dial** | `level-3577-clock-twenty-four-hour-dial.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 6 | **Moon-Phase Clock** | `level-3578-clock-moon-phase-clock.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 7 | **Nixie Tube Clock** | `level-3579-clock-nixie-tube-clock.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 8 | **World Time Display** | `level-3580-clock-world-time-display.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 9 | **Rotating-Disc Clock** | `level-3581-clock-rotating-disc-clock.level.json` | 48×36 | 1728 | 13 | all | 5 | 68 | %96 | Easy |
| 10 | **Clock Tower Bell Gears** | `level-3583-clock-clock-tower-bell-gears.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %96 | Easy |
| 11 | **Day-Length Dial** | `level-3584-clock-day-length-dial.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 12 | **Astronomical Shadow Clock** | `level-3585-clock-astronomical-shadow-clock.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 13 | **Alarm Clock** | `level-563-clock-alarm-clock.level.json` | 48×48 | 2304 | 6 | all | 5 | 62 | %92 | Easy |
| 14 | **Candle Clock** | `level-2772-clock-candle-clock.level.json` | 48×48 | 2304 | 7 | sides | 5 | 62 | %92 | Easy |
| 15 | **Ring Dial Clock** | `level-3582-clock-ring-dial-clock.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %92 | Easy |
| 16 | **Wristwatch** | `level-564-clock-wristwatch.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %88 | Medium |
| 17 | **Metronome** | `level-2773-clock-metronome.level.json` | 48×48 | 2304 | 7 | all | 5 | 72 | %88 | Medium |
| 18 | **Stopwatch** | `level-565-clock-stopwatch.level.json` | 48×48 | 2304 | 6 | all | 5 | 74 | %83 | Medium |
| 19 | **Water Clock** | `level-2774-clock-water-clock.level.json` | 48×48 | 2304 | 7 | all | 5 | 72 | %83 | Medium |
| 20 | **Digital Clock** | `level-566-clock-digital-clock.level.json` | 48×48 | 2304 | 5 | all | 5 | 73 | %79 | Medium |
| 21 | **Flip Clock** | `level-2775-clock-flip-clock.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %79 | Medium |
| 22 | **Pocket Watch** | `level-567-clock-pocket-watch.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %75 | Medium |
| 23 | **Chess Clock** | `level-2776-clock-chess-clock.level.json` | 48×48 | 2304 | 6 | all | 5 | 59 | %75 | Medium |
| 24 | **Mantel Clock** | `level-2777-clock-mantel-clock.level.json` | 48×48 | 2304 | 8 | all | 5 | 74 | %71 | Medium |
| 25 | **Clock Radio** | `level-2778-clock-radio.level.json` | 48×36 | 1728 | 7 | all | 5 | 66 | %71 | Medium |
| 26 | **Sundial** | `level-568-clock-sundial.level.json` | 48×48 | 2304 | 9 | all | 5 | 65 | %67 | Medium |
| 27 | **Station Clock** | `level-2779-clock-station-clock.level.json` | 48×48 | 2304 | 9 | all | 5 | 66 | %62 | Hard |
| 28 | **Calendar Clock** | `level-2780-clock-calendar-clock.level.json` | 48×48 | 2304 | 8 | all | 5 | 72 | %62 | Hard |
| 29 | **Cuckoo Clock** | `level-569-clock-cuckoo-clock.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %58 | Hard |
| 30 | **Atomic Clock** | `level-2781-clock-atomic-clock.level.json` | 48×48 | 2304 | 10 | all | 5 | 61 | %54 | Hard |
| 31 | **Grandfather Clock** | `level-570-clock-grandfather-clock.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %50 | Hard |
| 32 | **Astronomical Clock** | `level-2782-clock-astronomical-clock.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %46 | Hard |
| 33 | **Clock Tower** | `level-571-clock-clock-tower.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %42 | Expert |
| 34 | **Clock Shop** | `level-572-clock-clock-shop.level.json` | 48×48 | 2304 | 12 | all | 5 | 73 | %38 | Expert |

### 3.29 Professions: meslekler (rafta)

Professions teması 24 bölüm: meslekler, en sadeden en kalabalığa (`Tools/level-art/draw_professions.py`, kaynaklar
`LevelSources/professions/`). Space'in astronotu tekrar edilmedi.

- **Tahta:** 48×36. Her bölüm belden yukarısı görünen bir kişi: mesleğinin şapkası, kıyafeti ve aletleriyle, çalıştığı
  yerin önünde (mutfak, hastane, şantiye, tarla, atölye, sınıf, laboratuvar, kütüphane…); 1728 küp, 6–15 renk.
- **İnsanlar:** Üç ten rengi var (`#f3cfa6`, `#c68642`, `#8d5524`): on, yedi ve yedi kişi.
- **Renkler:** Çizim betiği bir resimde birbirine 40'tan yakın (RGB) iki renk bulursa durur.
- **Bölümler:** Aşçı, doktor, inşaat işçisi, polis, itfaiyeci, çiftçi, ressam, postacı, pilot, öğretmen, bilim insanı ve
  kütüphaneci.
- **Çizim:** Yalnızca basit şekillerle. Pilotun arkasındaki bulutlar ve uzaktaki uçak, en kolay zorluğu kolay
  kalmadığı için çıkarıldı.
- **Eklenenler:** Sonradan eklenen 12 bölüm (Dentist, Baker, Electrician, Plumber, Musician, Veterinarian, Nurse,
  Tailor, Photographer, Lifeguard, Carpenter ve Gardener), eskilerin arasına zorluklarına göre yerleştirildi; eski
  bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, kazanma oranı %100 ile %38 arasında. Hiçbir bölüm
  öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve professions`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı itfaiyeci.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Pastry Counter, Glassmaker’s Furnace, Carpenter’s Workbench, Potter’s
  Wheel, Library Bookbinding Bench, Cartographer’s Desk, Naval Engineer’s Desk, Stage Lighting Console, Watchmaker’s
  Tray, Museum Conservator’s Table), `LevelsToBeAdded/professions/` paketinden; dosyaları raftakilerden sonraki
  numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%96); eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı
  kademede ikiden fazla bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Chef** | `level-573-job-chef.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %100 | Easy |
| 2 | **Carpenter’s Workbench** | `level-3588-job-carpenters-workbench.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %100 | Easy |
| 3 | **Library Bookbinding Bench** | `level-3590-job-library-bookbinding-bench.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %100 | Easy |
| 4 | **Doctor** | `level-574-job-doctor.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 5 | **Dentist** | `level-2783-job-dentist.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %96 | Easy |
| 6 | **Pastry Counter** | `level-3586-job-pastry-counter.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 7 | **Glassmaker’s Furnace** | `level-3587-job-glassmakers-furnace.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 8 | **Potter’s Wheel** | `level-3589-job-potters-wheel.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 9 | **Cartographer’s Desk** | `level-3591-job-cartographers-desk.level.json` | 48×36 | 1728 | 11 | all | 5 | 61 | %96 | Easy |
| 10 | **Naval Engineer’s Desk** | `level-3592-job-naval-engineers-desk.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %96 | Easy |
| 11 | **Stage Lighting Console** | `level-3593-job-stage-lighting-console.level.json` | 48×36 | 1728 | 11 | all | 5 | 61 | %96 | Easy |
| 12 | **Watchmaker’s Tray** | `level-3594-job-watchmakers-tray.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 13 | **Museum Conservator’s Table** | `level-3595-job-museum-conservators-table.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %96 | Easy |
| 14 | **Builder** | `level-575-job-builder.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %92 | Easy |
| 15 | **Baker** | `level-2784-job-baker.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %92 | Easy |
| 16 | **Police Officer** | `level-576-job-police-officer.level.json` | 48×36 | 1728 | 8 | all | 5 | 58 | %88 | Medium |
| 17 | **Electrician** | `level-2785-job-electrician.level.json` | 48×36 | 1728 | 7 | all | 5 | 67 | %88 | Medium |
| 18 | **Firefighter** | `level-577-job-firefighter.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %83 | Medium |
| 19 | **Plumber** | `level-2786-job-plumber.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %83 | Medium |
| 20 | **Farmer** | `level-578-job-farmer.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %79 | Medium |
| 21 | **Musician** | `level-2787-job-musician.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %79 | Medium |
| 22 | **Painter** | `level-579-job-painter.level.json` | 48×36 | 1728 | 14 | all | 5 | 68 | %75 | Medium |
| 23 | **Veterinarian** | `level-2788-job-veterinarian.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %75 | Medium |
| 24 | **Nurse** | `level-2789-job-nurse.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %71 | Medium |
| 25 | **Tailor** | `level-2790-job-tailor.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %71 | Medium |
| 26 | **Mail Carrier** | `level-580-job-mail-carrier.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %67 | Medium |
| 27 | **Photographer** | `level-2791-job-photographer.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %62 | Hard |
| 28 | **Lifeguard** | `level-2792-job-lifeguard.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %62 | Hard |
| 29 | **Pilot** | `level-581-job-pilot.level.json` | 48×36 | 1728 | 7 | all | 5 | 56 | %58 | Hard |
| 30 | **Carpenter** | `level-2793-job-carpenter.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %54 | Hard |
| 31 | **Teacher** | `level-582-job-teacher.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %50 | Hard |
| 32 | **Scientist** | `level-583-job-scientist.level.json` | 48×36 | 1728 | 15 | all | 5 | 76 | %42 | Expert |
| 33 | **Gardener** | `level-2794-job-gardener.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %42 | Expert |
| 34 | **Librarian** | `level-584-job-librarian.level.json` | 48×36 | 1728 | 14 | all | 5 | 69 | %38 | Expert |

### 3.30 Energy: enerji türleri (rafta)

Energy teması 24 bölüm: enerji türleri ve enerjiyi üreten, saklayan ya da taşıyan şeyler, en sadeden en kalabalığa
(`Tools/level-art/draw_energy.py`, kaynaklar `LevelSources/energy/`).

- **Tahta:** 48×48 (8 resim 48×36). Hepsinde gökyüzü (`#9fd4f5`); altında çimen (`#5aa64a`), rüzgar türbininde yeşil
  tepeler (`#4c9a3e`), petrol pompasında çöl kumu (`#e0c07a`), dalga enerjisinde ve gelgit türbininde deniz (`#2f6fd1`);
  2304 küp (48×36 olanlarda 1728), 4–11 renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (16 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 8 resim 48×36 kaldı: Wind
  Turbine, Wind Farm, Hydro Dam, Geothermal Plant, Coal Plant, Water Wheel, Biogas, Power Grid.
- **Renkler:** Çizim betiği bir resimde birbirine 40'tan yakın (RGB) iki renk bulursa durur.
- **Bölümler:** Pil, güneş paneli, rüzgar türbini, petrol pompası, elektrikli araç şarj istasyonu, hidroelektrik barajı,
  nükleer santral, jeotermal santral, dalga enerjisi, kömür santrali, biyogaz ve enerji şebekesi.
- **Çizim:** Yalnızca basit şekillerle.
- **Eklenenler:** Sonradan eklenen 12 bölüm (Power Plug, Fuel Tank, Electric Pylon, Wind Farm, Electric Meter, Solar
  Farm, Generator, Power Bank, Tidal Turbine, Transformer, Water Wheel ve Gas Station), eskilerin arasına zorluklarına
  göre yerleştirildi; eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, kazanma oranı %100 ile %38 arasında. Hiçbir bölüm
  öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve energy`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı rüzgar türbini.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Rooftop Solar Collector, Parabolic Solar Trough, Pumped Storage
  Cross-Section, Flywheel Storage Module, Heat Pump Cycle, Fuel Cell Cutaway, Thermoelectric Panel, Floating Solar
  Farm, Neighborhood Microgrid, Gravity Storage Tower), `LevelsToBeAdded/energy/` paketinden; dosyaları raftakilerden
  sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%71); eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı
  kademede ikiden fazla bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Battery** | `level-585-energy-battery.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %100 | Easy |
| 2 | **Thermoelectric Panel** | `level-3602-energy-thermoelectric-panel.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %100 | Easy |
| 3 | **Solar Panel** | `level-586-energy-solar-panel.level.json` | 48×48 | 2304 | 7 | all | 5 | 66 | %96 | Easy |
| 4 | **Power Plug** | `level-2795-energy-power-plug.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %96 | Easy |
| 5 | **Rooftop Solar Collector** | `level-3596-energy-rooftop-solar-collector.level.json` | 48×36 | 1728 | 14 | all | 5 | 70 | %96 | Easy |
| 6 | **Parabolic Solar Trough** | `level-3597-energy-parabolic-solar-trough.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 7 | **Pumped Storage Cross-Section** | `level-3598-energy-pumped-storage-section.level.json` | 48×36 | 1728 | 13 | all | 5 | 71 | %96 | Easy |
| 8 | **Fuel Cell Cutaway** | `level-3601-energy-fuel-cell-cutaway.level.json` | 48×36 | 1728 | 13 | all | 5 | 75 | %96 | Easy |
| 9 | **Floating Solar Farm** | `level-3603-energy-floating-solar-farm.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 10 | **Neighborhood Microgrid** | `level-3604-energy-neighborhood-microgrid.level.json` | 48×36 | 1728 | 13 | all | 5 | 65 | %96 | Easy |
| 11 | **Gravity Storage Tower** | `level-3605-energy-gravity-storage-tower.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 12 | **Wind Turbine** | `level-587-energy-wind-turbine.level.json` | 48×36 | 1728 | 4 | bottom | 5 | 69 | %92 | Easy |
| 13 | **Fuel Tank** | `level-2796-energy-fuel-tank.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %92 | Easy |
| 14 | **Heat Pump Cycle** | `level-3600-energy-heat-pump-cycle.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %92 | Easy |
| 15 | **Oil Pump** | `level-588-energy-oil-pump.level.json` | 48×48 | 2304 | 7 | all | 5 | 63 | %88 | Medium |
| 16 | **Electric Pylon** | `level-2797-energy-electric-pylon.level.json` | 48×48 | 2304 | 6 | all | 5 | 60 | %88 | Medium |
| 17 | **Charging Station** | `level-589-energy-charging-station.level.json` | 48×48 | 2304 | 10 | all | 5 | 65 | %83 | Medium |
| 18 | **Wind Farm** | `level-2798-energy-wind-farm.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %83 | Medium |
| 19 | **Hydro Dam** | `level-590-energy-hydro-dam.level.json` | 48×36 | 1728 | 9 | all | 5 | 75 | %79 | Medium |
| 20 | **Electric Meter** | `level-2799-energy-electric-meter.level.json` | 48×48 | 2304 | 7 | all | 5 | 60 | %79 | Medium |
| 21 | **Nuclear Plant** | `level-591-energy-nuclear-plant.level.json` | 48×48 | 2304 | 8 | all | 5 | 72 | %75 | Medium |
| 22 | **Solar Farm** | `level-2800-energy-solar-farm.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %75 | Medium |
| 23 | **Generator** | `level-2801-energy-generator.level.json` | 48×48 | 2304 | 8 | all | 5 | 62 | %71 | Medium |
| 24 | **Power Bank** | `level-2802-energy-power-bank.level.json` | 48×48 | 2304 | 8 | all | 5 | 74 | %71 | Medium |
| 25 | **Flywheel Storage Module** | `level-3599-energy-flywheel-storage-module.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %71 | Medium |
| 26 | **Geothermal Plant** | `level-592-energy-geothermal.level.json` | 48×36 | 1728 | 9 | all | 5 | 61 | %67 | Medium |
| 27 | **Tidal Turbine** | `level-2803-energy-tidal-turbine.level.json` | 48×48 | 2304 | 8 | all | 5 | 68 | %62 | Hard |
| 28 | **Transformer** | `level-2804-energy-transformer.level.json` | 48×48 | 2304 | 8 | sides | 5 | 71 | %62 | Hard |
| 29 | **Wave Energy** | `level-593-energy-wave-energy.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %58 | Hard |
| 30 | **Coal Plant** | `level-594-energy-coal-plant.level.json` | 48×36 | 1728 | 10 | sides | 5 | 69 | %50 | Hard |
| 31 | **Water Wheel** | `level-2805-energy-water-wheel.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %50 | Hard |
| 32 | **Gas Station** | `level-2806-energy-gas-station.level.json` | 48×48 | 2304 | 11 | all | 5 | 79 | %46 | Hard |
| 33 | **Biogas** | `level-595-energy-biogas.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %42 | Expert |
| 34 | **Power Grid** | `level-596-energy-power-grid.level.json` | 48×36 | 1728 | 8 | sides | 5 | 68 | %38 | Expert |

### 3.31 Buildings: binalar (rafta)

Buildings teması 24 bölüm: bina türleri, en sadeden en kalabalığa (`Tools/level-art/draw_buildings.py`, kaynaklar
`LevelSources/buildings/`). Halloween'in perili evi, Clocks'un saat kulesi, Geometry'nin piramidi ve Amusement Park'ın
sirk çadırı tekrar edilmedi.

- **Tahta:** 48×48 (10 resim 48×36). Hepsinde gökyüzü (`#9fd4f5`); altında çimen (`#5aa64a`), igloda kar (`#c9d9ee`),
  deniz fenerinde ve asma köprüde deniz (`#2f6fd1`); 2304 küp (48×36 olanlarda 1728), 5–11 renk. Alışveriş merkezi
  otoparksız, çimenin üstünde: tam genişlikte bir yapı en zor zorluğunun yapılmasına izin vermedi.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (14 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 10 resim 48×36 kaldı:
  Lighthouse, Windmill, Skyscraper, Schoolhouse, Treehouse, Fire Station, Castle, Shopping Mall, Pagoda, Stadium.
- **Renkler:** Çizim betiği bir resimde birbirine 40'tan yakın (RGB) iki renk bulursa durur.
- **Bölümler:** İglo, kamp çadırı, kütük ev, deniz feneri, yel değirmeni, gökdelen, ağaç ev, kale, pagoda, asma köprü ve
  stadyum. İlk planda olan cami çıkarıldı.
- **Çizim:** Yalnızca basit şekillerle.
- **Eklenenler:** Sonradan eklenen 13 bölüm (Bungalow, Barn, Apartment Block, Clinic, Museum, Greenhouse, Library,
  Schoolhouse, Thatched Cottage, Train Station, Fire Station, Workshop ve Shopping Mall), eskilerin arasına zorluklarına
  göre yerleştirildi; eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, kazanma oranı %100 ile %38 arasında. Hiçbir bölüm
  öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve buildings`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı kale.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Lantern Greenhouse, Library Reading Room, Colorful Station Facade,
  Covered Market Passage, Canal House, Coastal Hangar, Ice-Rink Dome, Water Tower, Arched Bank Facade, Timber Opera
  House), `LevelsToBeAdded/buildings/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %96–%88); eski bölümlerin dosyaları ve kendi aralarındaki sıraları
  değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı kademede ikiden fazla bölüm yan yana
  gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Igloo** | `level-597-building-igloo.level.json` | 48×48 | 2304 | 5 | all | 5 | 70 | %100 | Easy |
| 2 | **Tent** | `level-598-building-tent.level.json` | 48×48 | 2304 | 7 | all | 5 | 64 | %96 | Easy |
| 3 | **Bungalow** | `level-2819-building-bungalow.level.json` | 48×48 | 2304 | 6 | all | 5 | 62 | %96 | Easy |
| 4 | **Lantern Greenhouse** | `level-3606-building-lantern-greenhouse.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 5 | **Covered Market Passage** | `level-3609-building-market-passage.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 6 | **Canal House** | `level-3610-building-canal-house.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 7 | **Coastal Hangar** | `level-3611-building-coastal-hangar.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 8 | **Ice-Rink Dome** | `level-3612-building-ice-rink-dome.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 9 | **Water Tower** | `level-3613-building-water-tower.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 10 | **Arched Bank Facade** | `level-3614-building-arched-bank-facade.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %96 | Easy |
| 11 | **Timber Opera House** | `level-3615-building-wooden-opera-house.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 12 | **Log Cabin** | `level-599-building-log-cabin.level.json` | 48×48 | 2304 | 7 | all | 5 | 66 | %92 | Easy |
| 13 | **Barn** | `level-2820-building-barn.level.json` | 48×48 | 2304 | 7 | all | 5 | 72 | %92 | Easy |
| 14 | **Lighthouse** | `level-600-building-lighthouse.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %88 | Medium |
| 15 | **Apartment Block** | `level-2821-building-apartment-block.level.json` | 48×48 | 2304 | 8 | all | 5 | 61 | %88 | Medium |
| 16 | **Library Reading Room** | `level-3607-building-library-reading-room.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %88 | Medium |
| 17 | **Colorful Station Facade** | `level-3608-building-colorful-station-facade.level.json` | 48×36 | 1728 | 14 | all | 5 | 70 | %88 | Medium |
| 18 | **Windmill** | `level-601-building-windmill.level.json` | 48×36 | 1728 | 8 | all | 5 | 57 | %83 | Medium |
| 19 | **Clinic** | `level-2822-building-clinic.level.json` | 48×48 | 2304 | 8 | all | 5 | 66 | %83 | Medium |
| 20 | **Museum** | `level-2823-building-museum.level.json` | 48×48 | 2304 | 9 | all | 5 | 72 | %79 | Medium |
| 21 | **Greenhouse** | `level-2824-building-greenhouse.level.json` | 48×48 | 2304 | 9 | all | 5 | 68 | %79 | Medium |
| 22 | **Skyscraper** | `level-602-building-skyscraper.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %75 | Medium |
| 23 | **Library** | `level-2825-building-library.level.json` | 48×48 | 2304 | 10 | all | 5 | 71 | %75 | Medium |
| 24 | **Schoolhouse** | `level-2826-building-schoolhouse.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %71 | Medium |
| 25 | **Thatched Cottage** | `level-2827-building-thatched-cottage.level.json` | 48×48 | 2304 | 10 | all | 5 | 69 | %71 | Medium |
| 26 | **Treehouse** | `level-603-building-treehouse.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %67 | Medium |
| 27 | **Train Station** | `level-2828-building-train-station.level.json` | 48×48 | 2304 | 10 | all | 5 | 75 | %62 | Hard |
| 28 | **Fire Station** | `level-2829-building-fire-station.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %62 | Hard |
| 29 | **Castle** | `level-604-building-castle.level.json` | 48×36 | 1728 | 8 | all | 5 | 57 | %58 | Hard |
| 30 | **Workshop** | `level-2830-building-workshop.level.json` | 48×48 | 2304 | 11 | all | 5 | 73 | %54 | Hard |
| 31 | **Shopping Mall** | `level-2831-building-shopping-mall.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %54 | Hard |
| 32 | **Pagoda** | `level-605-building-pagoda.level.json` | 48×36 | 1728 | 6 | all | 5 | 62 | %50 | Hard |
| 33 | **Suspension Bridge** | `level-606-building-suspension-bridge.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 72 | %42 | Expert |
| 34 | **Stadium** | `level-607-building-stadium.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %38 | Expert |

### 3.32 Retro: retro eşyalar (rafta)

Retro teması 24 bölüm: akıllı telefonlardan önceki günlerden eşyalar, en sadeden en kalabalığa
(`Tools/level-art/draw_retro.py`, kaynaklar `LevelSources/retro/`). Land Vehicles'ın kaykayı ve Sports'un pateni tekrar
edilmedi.

- **Tahta:** 48×36. Turuncu ahşap zeminin (`#c9773e`, tahta araları `#9c5a2c`) üstünde turkuaz bir duvar (`#8fd0c8`); disko
  topu ve paten diskosunda koyu disko duvarı (`#2b2350`), telefon kulübesinde dışarıda kaldırım (`#9aa1ad`); 1728 küp,
  6–12 renk.
- **Renkler:** Çizim betiği bir resimde birbirine 40'tan yakın (RGB) iki renk bulursa durur.
- **Bölümler:** Disket, kaset, lav lambası, çevirmeli telefon, fotoğraf makinesi, tüplü televizyon, oyun kolu, daktilo,
  pikap, teyp (boombox), atari makinesi ve müzik kutusu (jukebox).
- **Çizim:** Yalnızca basit şekillerle.
- **Eklenenler:** Sonradan eklenen 12 bölüm (Video Cassette, Beeper, Game Cartridge, Virtual Pet, Disco Ball, Roller
  Disco, Pocket Calculator, Phone Booth, Instant Camera, Pinball Machine, Overhead Projector ve Slide Projector),
  eskilerin arasına zorluklarına göre yerleştirildi; eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, kazanma oranı %100 ile %38 arasında. Hiçbir bölüm
  öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve retro`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı kaset.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Pocket Handheld Console, Stereo Cartridge, Mechanical Lever Calculator,
  Hand-Crank Film Projector, Portable CD Player, Vintage Picnic Radio, Portable Writing Tablet, Analog Audio Mixer,
  Square Pixel Watch Game, Tabletop Token Changer), `LevelsToBeAdded/retro/` paketinden; dosyaları raftakilerden
  sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %96–%71); eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı
  kademede ikiden fazla bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Floppy Disk** | `level-608-retro-floppy-disk.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %100 | Easy |
| 2 | **Cassette Tape** | `level-609-retro-cassette-tape.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %96 | Easy |
| 3 | **Video Cassette** | `level-2807-retro-video-cassette.level.json` | 48×36 | 1728 | 7 | all | 5 | 61 | %96 | Easy |
| 4 | **Stereo Cartridge** | `level-3617-retro-stereo-cartridge.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 5 | **Mechanical Lever Calculator** | `level-3618-retro-lever-mechanical-calculator.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %96 | Easy |
| 6 | **Hand-Crank Film Projector** | `level-3619-retro-hand-crank-film-projector.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 7 | **Vintage Picnic Radio** | `level-3621-retro-picnic-radio.level.json` | 48×36 | 1728 | 13 | all | 5 | 71 | %96 | Easy |
| 8 | **Square Pixel Watch Game** | `level-3624-retro-pixel-watch-game.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 9 | **Lava Lamp** | `level-610-retro-lava-lamp.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %92 | Easy |
| 10 | **Beeper** | `level-2808-retro-beeper.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %92 | Easy |
| 11 | **Portable Writing Tablet** | `level-3622-retro-portable-writing-tablet.level.json` | 48×36 | 1728 | 11 | all | 5 | 63 | %92 | Easy |
| 12 | **Rotary Phone** | `level-611-retro-rotary-phone.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %88 | Medium |
| 13 | **Game Cartridge** | `level-2809-retro-game-cartridge.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %88 | Medium |
| 14 | **Portable CD Player** | `level-3620-retro-portable-cd-player.level.json` | 48×36 | 1728 | 12 | all | 5 | 74 | %88 | Medium |
| 15 | **Film Camera** | `level-612-retro-film-camera.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %83 | Medium |
| 16 | **Virtual Pet** | `level-2810-retro-virtual-pet.level.json` | 48×36 | 1728 | 8 | all | 5 | 77 | %83 | Medium |
| 17 | **Pocket Handheld Console** | `level-3616-retro-pocket-handheld-console.level.json` | 48×36 | 1728 | 12 | all | 5 | 64 | %83 | Medium |
| 18 | **Analog Audio Mixer** | `level-3623-retro-analog-mixer.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %83 | Medium |
| 19 | **Retro TV** | `level-613-retro-retro-tv.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %79 | Medium |
| 20 | **Disco Ball** | `level-2811-retro-disco-ball.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %79 | Medium |
| 21 | **Joystick** | `level-614-retro-joystick.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %75 | Medium |
| 22 | **Roller Disco** | `level-2812-retro-roller-disco.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %75 | Medium |
| 23 | **Pocket Calculator** | `level-2813-retro-pocket-calculator.level.json` | 48×36 | 1728 | 9 | all | 5 | 58 | %71 | Medium |
| 24 | **Phone Booth** | `level-2814-retro-phone-booth.level.json` | 48×36 | 1728 | 9 | all | 5 | 57 | %71 | Medium |
| 25 | **Tabletop Token Changer** | `level-3625-retro-tabletop-token-changer.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %71 | Medium |
| 26 | **Typewriter** | `level-615-retro-typewriter.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %67 | Medium |
| 27 | **Instant Camera** | `level-2815-retro-instant-camera.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %62 | Hard |
| 28 | **Pinball Machine** | `level-2816-retro-pinball-machine.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %62 | Hard |
| 29 | **Record Player** | `level-616-retro-record-player.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %58 | Hard |
| 30 | **Overhead Projector** | `level-2817-retro-overhead-projector.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %54 | Hard |
| 31 | **Boombox** | `level-617-retro-boombox.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %50 | Hard |
| 32 | **Slide Projector** | `level-2818-retro-slide-projector.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %46 | Hard |
| 33 | **Arcade Machine** | `level-618-retro-arcade-machine.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %42 | Expert |
| 34 | **Jukebox** | `level-619-retro-jukebox.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %38 | Expert |

### 3.33 Spacecraft: uzay araçları (rafta)

Spacecraft teması 24 bölüm: uzay araçları, en sadeden en kalabalığa (`Tools/level-art/draw_spacecraft.py`, kaynaklar
`LevelSources/spacecraft/`). Space'in roketi, UFO'su, uydusu, keşif aracı, uzay mekiği, uzay istasyonu ve teleskobu,
Cars'ın roketi tekrar edilmedi.

- **Tahta:** 48×48 (12 resim 48×36). Yıldızlı uzay (`#0f1640`, yıldızlar `#ffffff`); Ay iniş aracının altında Ay'ın
  yüzeyi, Mars helikopterinin altında Mars, fırlatma rampasının altında Dünya (sonradan eklenen ay arabası, Mars üssü ve
  yer istasyonu da öyle); 2304 küp (48×36 olanlarda 1728), 6–13 renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (12 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 12 resim 48×36 kaldı.
- **Renkler:** Çizim betiği bir resimde birbirine 40'tan yakın (RGB) iki renk bulursa durur.
- **Bölümler:** Dönüş kapsülü, Ay iniş aracı, uzay sondası, güneş yelkeni, kaçış kapsülü, Mars helikopteri, uzay
  uçağı, kargo gemisi (Space Freighter), yıldız savaşçısı, asteroit madencisi, fırlatma rampası ve uzay limanı.
- **Çizim:** Yalnızca basit şekillerle. Uzay limanının kolu önce tahtanın iki kenarına kadar uzanıyordu; Hard zorluğu
  %0'a düşüp Extreme yapılamadığı için iki yanda boşluk bırakıldı.
- **Eklenenler:** Sonradan eklenen 12 bölüm (Space Tug, Space Taxi, Cargo Capsule, Orbital Hotel, Rocket Booster, Lunar
  Rover, Ground Station, Space Elevator, Ion Drive Probe, Space Ark, Mars Base ve Comet Lander), eskilerin arasına
  zorluklarına göre yerleştirildi; eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, kazanma oranı %100 ile %38 arasında. Hiçbir bölüm
  öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve spacecraft`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı yıldız savaşçısı.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (CubeSat, Lunar Orbit Ring, Space Telescope Mirror, Rotating Habitat
  Module, Deep-Space Antenna Craft, Lunar Polar Landing Base, Sample Return Capsule, Gas Giant Atmosphere Probe,
  Orbital Maintenance Platform, Briny-Ice Moon Surface Robot), `LevelsToBeAdded/spacecraft/` paketinden; dosyaları
  raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%88);
  eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy
  olduğundan aynı kademede ikiden fazla bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Capsule** | `level-620-craft-capsule.level.json` | 48×36 | 1728 | 6 | all | 5 | 72 | %100 | Easy |
| 2 | **Sample Return Capsule** | `level-3632-craft-sample-return-capsule.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %100 | Easy |
| 3 | **Lunar Lander** | `level-621-craft-lunar-lander.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %96 | Easy |
| 4 | **Space Tug** | `level-2872-craft-space-tug.level.json` | 48×48 | 2304 | 8 | all | 5 | 59 | %96 | Easy |
| 5 | **Lunar Orbit Ring** | `level-3627-craft-lunar-orbit-ring.level.json` | 48×36 | 1728 | 9 | all | 5 | 75 | %96 | Easy |
| 6 | **Deep-Space Antenna Craft** | `level-3630-craft-deep-space-antenna-craft.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 7 | **Gas Giant Atmosphere Probe** | `level-3633-craft-gas-giant-atmosphere-probe.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 8 | **Orbital Maintenance Platform** | `level-3634-craft-orbital-maintenance-platform.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %96 | Easy |
| 9 | **Briny-Ice Moon Surface Robot** | `level-3635-craft-icy-moon-surface-robot.level.json` | 48×36 | 1728 | 11 | all | 5 | 60 | %96 | Easy |
| 10 | **Space Probe** | `level-622-craft-space-probe.level.json` | 48×36 | 1728 | 8 | all | 5 | 53 | %92 | Easy |
| 11 | **Space Taxi** | `level-2873-craft-space-taxi.level.json` | 48×48 | 2304 | 8 | all | 5 | 70 | %92 | Easy |
| 12 | **Space Telescope Mirror** | `level-3628-craft-space-telescope-mirror.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %92 | Easy |
| 13 | **Lunar Polar Landing Base** | `level-3631-craft-lunar-polar-landing-base.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %92 | Easy |
| 14 | **Solar Sail** | `level-623-craft-solar-sail.level.json` | 48×48 | 2304 | 7 | all | 5 | 63 | %88 | Medium |
| 15 | **Cargo Capsule** | `level-2874-craft-cargo-capsule.level.json` | 48×48 | 2304 | 8 | all | 5 | 70 | %88 | Medium |
| 16 | **CubeSat** | `level-3626-craft-cubesat.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %88 | Medium |
| 17 | **Rotating Habitat Module** | `level-3629-craft-rotating-habitat-module.level.json` | 48×36 | 1728 | 10 | all | 5 | 59 | %88 | Medium |
| 18 | **Escape Pod** | `level-624-craft-escape-pod.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %83 | Medium |
| 19 | **Orbital Hotel** | `level-2875-craft-orbital-hotel.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %83 | Medium |
| 20 | **Mars Helicopter** | `level-625-craft-mars-helicopter.level.json` | 48×36 | 1728 | 8 | all | 5 | 61 | %79 | Medium |
| 21 | **Rocket Booster** | `level-2876-craft-rocket-booster.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %79 | Medium |
| 22 | **Space Plane** | `level-626-craft-space-plane.level.json` | 48×48 | 2304 | 7 | all | 5 | 68 | %75 | Medium |
| 23 | **Lunar Rover** | `level-2877-craft-lunar-rover.level.json` | 48×36 | 1728 | 11 | all | 5 | 75 | %75 | Medium |
| 24 | **Ground Station** | `level-2878-craft-ground-station.level.json` | 48×48 | 2304 | 11 | all | 5 | 67 | %71 | Medium |
| 25 | **Space Elevator** | `level-2879-craft-space-elevator.level.json` | 48×36 | 1728 | 12 | all | 5 | 65 | %71 | Medium |
| 26 | **Space Freighter** | `level-627-craft-cargo-ship.level.json` | 48×48 | 2304 | 10 | all | 5 | 75 | %67 | Medium |
| 27 | **Ion Drive Probe** | `level-2880-craft-ion-drive-probe.level.json` | 48×36 | 1728 | 12 | all | 5 | 62 | %62 | Hard |
| 28 | **Space Ark** | `level-2881-craft-space-ark.level.json` | 48×48 | 2304 | 12 | all | 5 | 65 | %62 | Hard |
| 29 | **Starfighter** | `level-628-craft-starfighter.level.json` | 48×48 | 2304 | 8 | all | 5 | 71 | %58 | Hard |
| 30 | **Mars Base** | `level-2882-craft-mars-base.level.json` | 48×36 | 1728 | 13 | all | 5 | 68 | %54 | Hard |
| 31 | **Asteroid Miner** | `level-629-craft-asteroid-miner.level.json` | 48×48 | 2304 | 11 | all | 5 | 62 | %50 | Hard |
| 32 | **Comet Lander** | `level-2883-craft-comet-lander.level.json` | 48×36 | 1728 | 12 | all | 5 | 63 | %46 | Hard |
| 33 | **Launch Pad** | `level-630-craft-launch-pad.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %42 | Expert |
| 34 | **Space Dock** | `level-631-craft-space-dock.level.json` | 48×48 | 2304 | 12 | all | 5 | 64 | %38 | Expert |

### 3.34 Emojis: emojiler (rafta)

Emojis teması Unicode'un (Emoji 17.0) Smileys & Emotion grubunun 171 emojisinin hepsi: yüz ifadeleri, kafatası ve
canavarlar, kedi ve maymun yüzleri, kalpler, öpücük izi, "100", konuşma ve düşünce balonları, "ZZZ"; People & Body
grubunun orta parmak dışında 387 emojisinin hepsi: el hareketleri (açık el, parmak işaretleri, işaret eden parmaklar,
yumruklar, iki el: alkış, kalp eller, el sıkışma, dua eden eller…, 39 tane), vücut parçaları, bebek, çocuk, yetişkin ve
yaşlılar, saç çeşitleri ve sakallar, jestler (selam, eğilme, omuz silkme…), meslekler, taçlılar, gelin ve damat,
hamileler ve bebek besleyenler, Noel Baba'lar, süper kahramanlar ve masal kişileri (büyücü, peri, vampir, deniz kızı,
cin, zombi…), masaj ve saç kesimi, yürüyen, koşan, diz çöken, beyaz bastonlu ve tekerlekli sandalyedekiler (sağa
bakanlarıyla), dansçılar, sporcular, banyo ve yatak, el ele tutuşan, öpüşen ve kalpli çiftler, 30 aile, siluetler,
ayak izi ve parmak izi; Animals & Nature grubunun 160 emojisinin hepsi: hayvan yüzleri, memeliler, kuşlar,
sürüngenler ve dinozorlar, deniz canlıları, böcekler, çiçekler, ağaçlar ve bitkiler; Food & Drink grubunun 131
emojisinin hepsi: meyveler, sebzeler, ekmekler ve yemekler, Asya yemekleri, tatlılar, içecekler, tabak ve çatal bıçak;
Travel & Places grubunun 219 emojisinin hepsi: küreler ve haritalar, dağlar ve binalar, manzaralar, trenler,
arabalar, gemiler ve uçaklar, her saat ve buçukta saatler, ay evreleri, güneş, yıldızlar ve hava olayları;
Activities grubunun 85 emojisinin hepsi: kutlamalar ve hediyeler, madalyalar ve kupa, spor topları ve araçları, oyunlar
ve oyuncaklar, iskambil renkleri, satranç piyonu, mahjong ve hanafuda, el sanatları; Objects grubunun 266 emojisinin
hepsi: giysiler, ayakkabılar ve şapkalar, hoparlörler, çalgılar, telefonlar ve bilgisayarlar, kameralar, ışıklar,
kitaplar ve kâğıtlar, paralar, zarflar ve posta kutuları, kırtasiye, kilitler ve anahtarlar, aletler, bilim ve tıp
gereçleri, ev eşyaları, mezar taşı, nazar boncuğu, hamsa, moai;
ve Symbols grubunun 224
sembolünün hepsi: tabelalar ve yasak işaretleri, oklar,
dini semboller, 13 burç, müzik çalar düğmeleri, ünlem ve soru işaretleri, tuş kapakları, harfli ve Japonca düğmeler,
renkli daireler, kareler ve elmaslar (`Tools/level-art/draw_emojis.py`, kaynaklar `LevelSources/emojis/`). Middle
Finger (orta parmak) bilerek konmadı. Toplam 1643 bölüm; tema ileride başka emoji grupları da alacak.

- **Tahta:** 48×48 (761 resim 48×36), yumuşak lila zemin (`#d6cdea`) üstünde emoji; 2304 küp (48×36 olanlarda 1728),
  2–10 renk (eller 3–5, insanlar ve vücut 2–10, hayvanlar ve bitkiler 2–9, yiyecek ve içecekler 3–10, seyahat ve yerler
  2–9, aktiviteler 2–9, nesneler 2–8, semboller 2–6).
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (882 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 761 resim 48×36 kaldı.
- **Çizim:** Hiçbir şirketin emoji tasarımı kopyalanmadı; her emoji ne olduğuna göre basit şekillerle burada çizildi.
  Yüzler ortak parçalarla (yüz, göz, ağız, kaş, gözyaşı, el…) kuruluyor; Rolling on the Floor Laughing ve Upside-Down
  Face aynı yüzün döndürülmüşü. Eller parçalardan (avuç, yuvarlak uçlu parmaklar, başparmak) kuruluyor: parçalar önce
  bir piksel büyük kenar renginde, sonra kendi renginde çiziliyor, böylece tek bir kenarlı el oluyor. Emoji ten rengi
  çeşitleri yok; eller yüzler gibi sarı. Hayvanlar ve bitkiler de ortak parçalarla çiziliyor: önden hayvan yüzleri,
  yandan (sola bakan) dört ayaklı gövde, kuş, balık, böcek gövdeleri, sivri yaprak, taç yaprak, sarmal. Yiyecek ve
  içecekler de öyle: sap ve yaprak, tabak, kase, buhar, bardak çizgisi, kupa, çatal ve bıçak. Seyahat ve yerler
  için: dağ, ev, pencere sırası, yandan ve önden araba, tekerlek, tren, gövde, bulut, güneş, ay evresi ve saat
  kadranı (24 saat emojisi aynı kadranda yalnız akrep ve yelkovanla ayrılıyor). Aktiviteler için: patlama ışınları,
  parıltı, madalya, top ve dikiş, bilet, bebek; iskambil renkleri yazı tipinden. Nesneler için: tişört, ayakkabı,
  hoparlör ve ses dalgası, nota, telefon, disk, kitap, sayfa, banknot, zarf, posta kutusu, klasör, takvim, grafik,
  kilit, anahtar, ataç, zincir halkası, alev. İnsanlar için: baş (saç biçimi, sakal, ifade), omuzlar ve göğüs,
  kol ve el; tam boy figürler yandan, eklem noktalarıyla (baş, boyun, kalça, dirsek, el, diz, ayak) bir pozdan
  çiziliyor; sağa bakanlar aynadaki hali. Kadın, erkek ve kişi saç biçimi ve giysi rengiyle ayrılıyor; meslekler ve
  masal kişileri şapka, giysi ve elde tutulan şeyle. Ten rengi çeşitleri yok; insanlar da sarı. Sembollerin çoğu, emojilerdeki gibi yuvarlak köşeli bir karonun üstünde bir
  işaret. Harfler, rakamlar ve karakter olan işaretler (oklar, burçlar, dini semboller, ©, ™…) sistemdeki yazı
  tiplerinden, sığdıkları en büyük boyutta piksele çevrilerek alınıyor: DejaVu Sans ve Serif, FreeFont, Japonca
  düğmeler için WenQuanYi Zen Hei. Tabelaların resimleri, medya düğmeleri ve şekiller burada çiziliyor. Betik bu yazı
  tiplerini ister (Debian/Ubuntu'da `fonts-dejavu`, `fonts-freefont-ttf`, `fonts-wqy-zenhei`).
- **Renkler:** Çizim betiği bir resimde birbirine 40'tan yakın (RGB) iki renk bulursa durur.
- **Adlar:** Unicode'daki İngilizce adlar (Grinning Face, Face with Tears of Joy, Thumbs Up …); kimlikler `emoji-<ad>`.
  Başka bir temada aynı adlı bölüm olan emojinin adının sonuna **Emoji** ekleniyor: Halloween'in Ghost'u ve Space'in
  Alien'ı yüzünden **Ghost Emoji** ve **Alien Emoji**, Math'in Plus, Minus, Divide ve Infinity'si ve Traffic Signs'ın
  No Entry'si yüzünden **Plus Emoji**, **Minus Emoji**, **Divide Emoji**, **Infinity Emoji**, **No Entry Emoji**.
  Animals & Nature'ın 33 emojisi de böyle: Animals, Zoo, Sea Life, Halloween, Nature ve cube-hunt'ın bölümleri yüzünden
  **Cat Emoji**, **Lion Emoji**, **Whale Emoji**, **Bat Emoji**, **Sunflower Emoji**, **Cactus Emoji** … (yüzleri,
  Cat Face, Monkey Face gibi, eklemesiz). zzz **ZZZ**; OK Hand, Love-You Gesture, T-Rex, Two-Hump Camel, Up-Right Arrow,
  Keycap # … Unicode'daki yazılışıyla. Food & Drink'in 26 emojisi de: Fruits, Vegetables, Food, Halloween,
  Amusement Park ve ilk bölümler yüzünden **Grapes Emoji**, **Carrot Emoji**, **Pizza Emoji**, **Candy Emoji**,
  **Watermelon Emoji** … Travel & Places'in 42 emojisi de: Buildings, Land Vehicles, Boats, Aircraft, Space,
  Clocks, Sky, Weather, Nature ve ilk bölümler yüzünden **Castle Emoji**, **Bus Emoji**, **Rocket Emoji**,
  **Rainbow Emoji**, **Alarm Clock Emoji** …; saatler Unicode'daki yazılışıyla **Twelve O'Clock**, **One-Thirty** … Activities'in 10 emojisi de: Sports,
  New Year, Amusement Park, Sky ve Retro yüzünden **Soccer Ball Emoji**, **Tennis Emoji**, **Fireworks Emoji**,
  **Ticket Emoji**, **Kite Emoji**, **Joystick Emoji** …; Unicode'daki yazılışıyla **Jack-O-Lantern**, **Yo-Yo**,
  **Piñata**. Objects'in 13 emojisi de: Instruments, New Year, Energy, Retro, Halloween ve Space yüzünden
  **Guitar Emoji**, **Drum Emoji**, **Bell Emoji**, **Battery Emoji**, **Floppy Disk Emoji**, **Candle Emoji**,
  **Telescope Emoji** …; Unicode'daki yazılışıyla **T-Shirt**, **Woman's Hat**, **DVD**, **X-Ray** … People & Body'nin 7 emojisi de:
  Professions ve Space yüzünden **Teacher Emoji**, **Farmer Emoji**, **Scientist Emoji**, **Pilot Emoji**,
  **Firefighter Emoji**, **Police Officer Emoji**, **Astronaut Emoji** (Man Teacher, Woman Pilot … eklemesiz);
  Unicode'daki yazılışıyla **Breast-Feeding**, **Mrs. Claus**; çiftler ve aileler Unicode'daki gibi kişiler iki
  noktadan sonra: **Kiss: Woman, Man**, **Family: Man, Woman, Girl, Boy**, **Family: Adult, Child** …
- **Zorluk:** Her emojiye karmaşıklığına (renk sayısı, dolu alan) göre %100'den %36'ya bir hedef verildi; her biri
  açık kenar "all" ve birkaç `shuffle`/seed içinden hedefe en yakın, dikkatli oyuncunun ek slotsuz kazandığı tepsiyle
  kuruldu. Tema bölümleri ölçülen zorluğa göre diziyor (`"themeOrder": "pack"`): %100'den (Dotted Line Face) %33'e
  (Woman Mountain Biking). El hareketleri, semboller, hayvanlar, bitkiler, yiyecek ve içecekler, seyahat ve yerler, aktiviteler, nesneler, insanlar ve vücut sonradan aynı yolla ayarlanıp zorluklarına göre aralara girdi; önceki
  bölümlerin dosyaları ve ayarları değişmedi. 1643 bölüm 24 oyunla ölçülen 16 basamağa sığmadığından, Elements gibi, her
  bölüm bir öncekinden kesin olarak zor değil ama hiçbiri bir öncekinden kolay değil.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve emojis`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı Grinning Face. Bölümlerin tam listesi `LevelSources/emojis/pack.json`'da, resimleri
  `docs/theme-sheets`'te.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Telescope and Star, Mug and Rain, Kite and Cloud, Book and Magnifier,
  Turtle and Traffic Light, Jar and Daisy, Thermometer and Snowflake, Wheel and Rainbow, Compass and Wave, Violin and
  Moon), `LevelsToBeAdded/emojis/` paketinden: iki nesnenin yan yana durduğu "pair" resimleri, 48×36, emojilerin lila
  zemini olmadan ve 7–12 renkle (Unicode'un emojilerinden değil, bu yüzden adlarında **Emoji** eki yok). Dosyaları
  raftakilerden sonraki numaralarla (`level-3636-…` – `level-3645-…`). Eskilerin arasına zorluklarına göre
  yerleştirildi (kazanma oranları %100–%92); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema
  artık 1653 bölüm.

### 3.35 Architecture: mimari yapılar (rafta)

Architecture teması 24 bölüm: büyük mimari yapı türleri, en sadeden en kalabalığa (`Tools/level-art/draw_architecture.py`,
kaynaklar `LevelSources/architecture/`). Tek bir ünlü yapı değil, yapı türleri çizildi. Buildings'in iglosu, çadırı,
kulübesi, deniz feneri, yel değirmeni, gökdeleni, ağaç evi, kalesi, pagodası, asma köprüsü ve stadyumu, Geometry'nin
piramidi ve Clocks'un saat kulesi tekrar edilmedi (saat kulesi yerine çan kulesi).

- **Tahta:** 48×48 (18 resim 48×36). Gündüz gökyüzü (`#a9d8f5`), altında yapının durduğu zemin (kum, çimen, yol ya da
  nehir), bazılarında güneş ve bulut; 2304 küp (48×36 olanlarda 1728), 5–12 renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (6 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 18 resim 48×36 kaldı.
- **Renkler:** Çizim betiği bir resimde birbirine 40'tan yakın (RGB) iki renk bulursa durur.
- **Bölümler:** Dikilitaş, taş çember, basamaklı piramit, zafer takı, su kemeri, Yunan tapınağı, çan kulesi, zigurat,
  soğan kubbeler, Gotik katedral, jeodezik kubbe ve amfitiyatro.
- **Çizim:** Yalnızca basit şekillerle; yuvarlak ve sivri kemer, kubbe ve gölgeli yan yüz ortak parçalar.
- **Eklenenler:** Sonradan eklenen 12 bölüm (Spire, Watchtower, Colonnade, Rotunda, Minaret, Stone Bridge, Stilt House,
  Drawbridge, Castle Keep, Cave Dwelling, Forum Ruins ve Glass Dome), eskilerin arasına zorluklarına göre yerleştirildi;
  eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, kazanma oranı %100 ile %38 arasında. Hiçbir bölüm
  öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve architecture`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı Yunan tapınağı.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Pendentive Vault, Cantilever Staircase, Flying Buttress, Two-Storey
  Arcade Courtyard, Conical Tomb Cross-Section, Square-Plan Portico, Fluted Column Order, Shell Roof, Coffered
  Ceiling, Louvered Facade Module), `LevelsToBeAdded/architecture/` paketinden; dosyaları raftakilerden sonraki
  numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%79); eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı
  kademede ikiden fazla bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Obelisk** | `level-2275-arch-obelisk.level.json` | 48×48 | 2304 | 6 | all | 5 | 73 | %100 | Easy |
| 2 | **Spire** | `level-2884-arch-spire.level.json` | 48×36 | 1728 | 5 | all | 5 | 68 | %100 | Easy |
| 3 | **Cantilever Staircase** | `level-3647-arch-cantilever-staircase.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %100 | Easy |
| 4 | **Shell Roof** | `level-3653-arch-shell-roof.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %100 | Easy |
| 5 | **Stone Circle** | `level-2276-arch-stone-circle.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %96 | Easy |
| 6 | **Watchtower** | `level-2885-arch-watchtower.level.json` | 48×36 | 1728 | 7 | all | 5 | 63 | %96 | Easy |
| 7 | **Pendentive Vault** | `level-3646-arch-pendentive-vault.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %96 | Easy |
| 8 | **Flying Buttress** | `level-3648-arch-flying-buttress.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 9 | **Two-Storey Arcade Courtyard** | `level-3649-arch-two-storey-arcaded-courtyard.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 10 | **Conical Tomb Cross-Section** | `level-3650-arch-conical-tomb-cross-section.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 11 | **Square-Plan Portico** | `level-3651-arch-square-plan-portico.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 12 | **Louvered Facade Module** | `level-3655-arch-louvered-facade-module.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %96 | Easy |
| 13 | **Colonnade** | `level-2886-arch-colonnade.level.json` | 48×48 | 2304 | 5 | all | 5 | 66 | %92 | Easy |
| 14 | **Rotunda** | `level-2887-arch-rotunda.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %92 | Easy |
| 15 | **Fluted Column Order** | `level-3652-arch-fluted-column-order.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %92 | Easy |
| 16 | **Step Pyramid** | `level-2277-arch-step-pyramid.level.json` | 48×48 | 2304 | 6 | all | 5 | 65 | %88 | Medium |
| 17 | **Minaret** | `level-2888-arch-minaret.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %88 | Medium |
| 18 | **Triumphal Arch** | `level-2278-arch-triumphal-arch.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %83 | Medium |
| 19 | **Stone Bridge** | `level-2889-arch-stone-bridge.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %83 | Medium |
| 20 | **Aqueduct** | `level-2279-arch-aqueduct.level.json` | 48×48 | 2304 | 5 | all | 5 | 61 | %79 | Medium |
| 21 | **Coffered Ceiling** | `level-3654-arch-coffered-ceiling.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %79 | Medium |
| 22 | **Stilt House** | `level-2890-arch-stilt-house.level.json` | 48×48 | 2304 | 10 | all | 5 | 73 | %75 | Medium |
| 23 | **Drawbridge** | `level-2891-arch-drawbridge.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %75 | Medium |
| 24 | **Greek Temple** | `level-2280-arch-greek-temple.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %71 | Medium |
| 25 | **Castle Keep** | `level-2892-arch-castle-keep.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %71 | Medium |
| 26 | **Bell Tower** | `level-2281-arch-bell-tower.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %67 | Medium |
| 27 | **Ziggurat** | `level-2282-arch-ziggurat.level.json` | 48×48 | 2304 | 7 | all | 5 | 70 | %62 | Hard |
| 28 | **Cave Dwelling** | `level-2893-arch-cave-dwelling.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %58 | Hard |
| 29 | **Forum Ruins** | `level-2894-arch-forum-ruins.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %58 | Hard |
| 30 | **Onion Domes** | `level-2283-arch-onion-domes.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %54 | Hard |
| 31 | **Gothic Cathedral** | `level-2284-arch-gothic-cathedral.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %50 | Hard |
| 32 | **Glass Dome** | `level-2895-arch-glass-dome.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %46 | Hard |
| 33 | **Geodesic Dome** | `level-2285-arch-geodesic-dome.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %42 | Expert |
| 34 | **Amphitheater** | `level-2286-arch-amphitheater.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %38 | Expert |

### 3.36 Toys: oyuncaklar (rafta)

Toys teması 24 bölüm: oyun odasında oyuncaklar, kolaydan uzmana (`Tools/level-art/draw_toys.py`, kaynaklar
`LevelSources/toys/`). Temalar 12 bölümle sınırlı değil; bu tema 24 bölüm. Emojilerin oyuncak ayısı, uçurtması, yo-yosu
ve iç içe bebekleri, Robots'un kurmalı robotu, Amusement Park'ın atlıkarınca atı ve oyundaki lastik ördek (Rubber Duck) tekrar edilmedi; bu yüzden ördeğin adı Toy Duck; bölüm adları bütün
temalarda tek.

- **Tahta:** 48×48 (11 resim 48×36). Krem duvar (`#fbe7c6`) ve altında tahta zemin (`#c98b52`); 2304 küp (48×36
  olanlarda 1728), 5–14 renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (13 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 11 resim 48×36 kaldı.
- **Renkler:** Çizim betiği bir resimde birbirine 40'tan yakın (RGB) iki renk bulursa durur.
- **Bölümler:** Yapı blokları, değnek at, topaç, oyuncak ördek, oyuncak davul, oyuncak tren, oyuncak yelkenli, sallanan at,
  bez bebek, kutudan fırlayan palyaço, bilyeler, çekme köpek, halka kule, kurmalı fare, kaleydoskop, oyuncak asker,
  zıplayan top, şekil kutusu, oyuncak ksilofon, bebek evi, fırıldak, zekâ küpü, peluş tavşan ve kum kovası.
- **Çizim:** Yalnızca basit şekillerle; dışarıdan resim kullanılmadı.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, %100'den %33'e. 24 rastgele oyun yaklaşık 16 kademe
  ölçebildiği için her bölüm bir öncekinden kesin zor olamıyor; Letters'taki kural geçerli: hiçbir bölüm öncekinden
  kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz kazanıyor. Her bölümün
  beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve toys`; tema oyunun temalarının sonuna eklenir, 2 bölümle açılır,
  kapağı sallanan at.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Balance Tower, String Bear Puppet, Marble Run, Magnetic Drawing Board,
  Wooden Train Bridge, Wooden Gliding Game, Rope Step Toy, Overhead Ring Toss, Funhouse Mirror Robot Toy, Cardboard
  Puppet Theatre), `LevelsToBeAdded/toys/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı kademede ikiden fazla bölüm yan yana
  gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Building Blocks** | `level-2287-toy-building-blocks.level.json` | 48×48 | 2304 | 8 | all | 5 | 72 | %100 | Easy |
| 2 | **Hobby Horse** | `level-2288-toy-hobby-horse.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %100 | Easy |
| 3 | **String Bear Puppet** | `level-3657-toy-string-bear-puppet.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %100 | Easy |
| 4 | **Spinning Top** | `level-2289-toy-spinning-top.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %96 | Easy |
| 5 | **Toy Duck** | `level-2290-toy-toy-duck.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %96 | Easy |
| 6 | **Balance Tower** | `level-3656-toy-balance-tower.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 7 | **Marble Run** | `level-3658-toy-marble-run.level.json` | 48×36 | 1728 | 13 | all | 5 | 70 | %96 | Easy |
| 8 | **Magnetic Drawing Board** | `level-3659-toy-magnetic-drawing-board.level.json` | 48×36 | 1728 | 13 | all | 5 | 68 | %96 | Easy |
| 9 | **Wooden Train Bridge** | `level-3660-toy-wooden-train-bridge.level.json` | 48×36 | 1728 | 12 | all | 5 | 62 | %96 | Easy |
| 10 | **Wooden Gliding Game** | `level-3661-toy-wooden-gliding-game.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 11 | **Rope Step Toy** | `level-3662-toy-rope-step-toy.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 12 | **Overhead Ring Toss** | `level-3663-toy-overhead-ring-toss.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 13 | **Funhouse Mirror Robot Toy** | `level-3664-toy-funhouse-mirror-robot.level.json` | 48×36 | 1728 | 12 | all | 5 | 62 | %96 | Easy |
| 14 | **Cardboard Puppet Theatre** | `level-3665-toy-cardboard-puppet-theatre.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 15 | **Toy Drum** | `level-2291-toy-toy-drum.level.json` | 48×36 | 1728 | 7 | all | 5 | 67 | %92 | Easy |
| 16 | **Toy Train** | `level-2292-toy-toy-train.level.json` | 48×48 | 2304 | 10 | all | 5 | 67 | %92 | Easy |
| 17 | **Toy Sailboat** | `level-2293-toy-toy-sailboat.level.json` | 48×48 | 2304 | 8 | all | 5 | 65 | %88 | Medium |
| 18 | **Rocking Horse** | `level-2294-toy-rocking-horse.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %88 | Medium |
| 19 | **Rag Doll** | `level-2295-toy-rag-doll.level.json` | 48×48 | 2304 | 8 | all | 5 | 63 | %83 | Medium |
| 20 | **Jack-in-the-Box** | `level-2296-toy-jack-in-the-box.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %83 | Medium |
| 21 | **Marbles** | `level-2297-toy-marbles.level.json` | 48×48 | 2304 | 9 | bottom | 5 | 69 | %79 | Medium |
| 22 | **Pull-Along Dog** | `level-2298-toy-pull-along-dog.level.json` | 48×48 | 2304 | 7 | all | 5 | 68 | %75 | Medium |
| 23 | **Stacking Rings** | `level-2299-toy-stacking-rings.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %75 | Medium |
| 24 | **Wind-Up Mouse** | `level-2300-toy-wind-up-mouse.level.json` | 48×48 | 2304 | 7 | all | 5 | 62 | %71 | Medium |
| 25 | **Kaleidoscope** | `level-2301-toy-kaleidoscope.level.json` | 48×48 | 2304 | 9 | all | 5 | 74 | %71 | Medium |
| 26 | **Toy Soldier** | `level-2302-toy-toy-soldier.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %67 | Medium |
| 27 | **Bouncy Ball** | `level-2303-toy-bouncy-ball.level.json` | 48×48 | 2304 | 8 | all | 5 | 64 | %58 | Hard |
| 28 | **Shape Sorter** | `level-2304-toy-shape-sorter.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %58 | Hard |
| 29 | **Toy Xylophone** | `level-2305-toy-toy-xylophone.level.json` | 48×36 | 1728 | 14 | all | 5 | 74 | %54 | Hard |
| 30 | **Plush Bunny** | `level-2306-toy-plush-bunny.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %50 | Hard |
| 31 | **Dollhouse** | `level-2307-toy-dollhouse.level.json` | 48×48 | 2304 | 10 | all | 5 | 71 | %50 | Hard |
| 32 | **Pinwheel** | `level-2308-toy-pinwheel.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 72 | %46 | Hard |
| 33 | **Puzzle Cube** | `level-2309-toy-puzzle-cube.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %42 | Expert |
| 34 | **Sand Bucket** | `level-2310-toy-sand-bucket.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %33 | Expert |

### 3.37 Communication: iletişim araçları (rafta)

Communication teması 24 bölüm: eskiden yeniye haber göndermenin yolları, kolaydan uzmana
(`Tools/level-art/draw_communication.py`, kaynaklar `LevelSources/communication/`). Emojilerin telefonu, cep telefonu,
çağrı cihazı, faksı, uydu anteni, radyosu, megafonu ve zarfları, Retro'nun çevirmeli telefonu tekrar edilmedi; bölüm
adları bütün temalarda tek.

- **Tahta:** 48×48 (2 resim 48×36). Açık mavi arka plan (`#cfe0f0`), altında cihazın durduğu yer: masa, çimen, deniz,
  kum ya da kaldırım; 2304 küp (48×36 olanlarda 1728), 5–13 renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (22 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 2 resim 48×36 kaldı:
  Cordless Phone, Smartwatch.
- **Renkler:** Çizim betiği bir resimde birbirine 40'tan yakın (RGB) iki renk bulursa durur.
- **Bölümler:** Teneke kutu telefon, duman işareti, kulaklık, telsiz, işaret lambası, ankesörlü telefon, telgraf anahtarı,
  uydu çanağı, radyo kulesi, konuşan davul, Wi-Fi modem, şişedeki mektup, telsiz telefon, kapaklı telefon, telesekreter,
  web kamerası, amatör telsiz, posta güvercini, akıllı saat, işaret bayrakları, santral, bebek telsizi, diyafon ve akıllı
  telefon.
- **Çizim:** Yalnızca basit şekillerle; dışarıdan resim kullanılmadı.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, %100'den %33'e. Toys ve Letters'taki kural geçerli: hiçbir
  bölüm öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve communication`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı telsiz.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Morse Light Board, Pneumatic Mail Tube, Digital Call Panel, Underwater
  Signal Buoy, Semaphore Signal Tower, Relay Station, Electronic Message Board, Satellite Earth Station, Theatre
  Headset Line, Fiber Light Signal Map), `LevelsToBeAdded/communication/` paketinden; dosyaları raftakilerden sonraki
  numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%29); eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı
  kademede ikiden fazla bölüm yan yana gelebiliyor.
  Temayı artık bu eklemeden **Digital Call Panel** (%29) kapatıyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Tin Can Phone** | `level-2311-comm-tin-can-phone.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %100 | Easy |
| 2 | **Underwater Signal Buoy** | `level-3669-comm-underwater-signal-buoy.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %100 | Easy |
| 3 | **Smoke Signal** | `level-2312-comm-smoke-signal.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %96 | Easy |
| 4 | **Headset** | `level-2313-comm-headset.level.json` | 48×48 | 2304 | 5 | all | 5 | 63 | %96 | Easy |
| 5 | **Morse Light Board** | `level-3666-comm-morse-light-board.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 6 | **Pneumatic Mail Tube** | `level-3667-comm-pneumatic-mail-tube.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %96 | Easy |
| 7 | **Semaphore Signal Tower** | `level-3670-comm-semaphore-signal-tower.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 8 | **Relay Station** | `level-3671-comm-relay-station.level.json` | 48×36 | 1728 | 12 | all | 5 | 59 | %96 | Easy |
| 9 | **Electronic Message Board** | `level-3672-comm-electronic-message-board.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 10 | **Satellite Earth Station** | `level-3673-comm-satellite-earth-station.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 11 | **Theatre Headset Line** | `level-3674-comm-theatre-headset-line.level.json` | 48×36 | 1728 | 9 | all | 5 | 60 | %96 | Easy |
| 12 | **Fiber Light Signal Map** | `level-3675-comm-fiber-light-signal-map.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %96 | Easy |
| 13 | **Walkie-Talkie** | `level-2314-comm-walkie-talkie.level.json` | 48×48 | 2304 | 7 | all | 5 | 70 | %92 | Easy |
| 14 | **Signal Lamp** | `level-2315-comm-signal-lamp.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %88 | Medium |
| 15 | **Payphone** | `level-2316-comm-payphone.level.json` | 48×48 | 2304 | 6 | all | 5 | 59 | %88 | Medium |
| 16 | **Telegraph Key** | `level-2317-comm-telegraph-key.level.json` | 48×48 | 2304 | 7 | all | 5 | 66 | %83 | Medium |
| 17 | **Satellite Dish** | `level-2318-comm-satellite-dish.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %83 | Medium |
| 18 | **Radio Tower** | `level-2319-comm-radio-tower.level.json` | 48×48 | 2304 | 7 | all | 5 | 76 | %79 | Medium |
| 19 | **Talking Drum** | `level-2320-comm-talking-drum.level.json` | 48×48 | 2304 | 6 | all | 5 | 73 | %79 | Medium |
| 20 | **Wi-Fi Router** | `level-2321-comm-wi-fi-router.level.json` | 48×48 | 2304 | 8 | all | 5 | 76 | %75 | Medium |
| 21 | **Message in a Bottle** | `level-2322-comm-message-in-a-bottle.level.json` | 48×48 | 2304 | 7 | sides | 5 | 69 | %75 | Medium |
| 22 | **Cordless Phone** | `level-2323-comm-cordless-phone.level.json` | 48×36 | 1728 | 8 | all | 5 | 59 | %71 | Medium |
| 23 | **Flip Phone** | `level-2324-comm-flip-phone.level.json` | 48×48 | 2304 | 8 | all | 5 | 71 | %67 | Medium |
| 24 | **Answering Machine** | `level-2325-comm-answering-machine.level.json` | 48×48 | 2304 | 8 | all | 5 | 68 | %62 | Hard |
| 25 | **Webcam** | `level-2326-comm-webcam.level.json` | 48×48 | 2304 | 9 | all | 5 | 74 | %58 | Hard |
| 26 | **Ham Radio** | `level-2327-comm-ham-radio.level.json` | 48×48 | 2304 | 8 | all | 5 | 67 | %58 | Hard |
| 27 | **Carrier Pigeon** | `level-2328-comm-carrier-pigeon.level.json` | 48×48 | 2304 | 9 | all | 5 | 72 | %54 | Hard |
| 28 | **Smartwatch** | `level-2329-comm-smartwatch.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %50 | Hard |
| 29 | **Signal Flags** | `level-2330-comm-signal-flags.level.json` | 48×48 | 2304 | 9 | all | 5 | 66 | %50 | Hard |
| 30 | **Switchboard** | `level-2331-comm-switchboard.level.json` | 48×48 | 2304 | 9 | all | 5 | 74 | %46 | Hard |
| 31 | **Baby Monitor** | `level-2332-comm-baby-monitor.level.json` | 48×48 | 2304 | 11 | all | 5 | 66 | %42 | Expert |
| 32 | **Intercom** | `level-2333-comm-intercom.level.json` | 48×48 | 2304 | 12 | all | 5 | 68 | %38 | Expert |
| 33 | **Smartphone** | `level-2334-comm-smartphone.level.json` | 48×48 | 2304 | 13 | all | 5 | 66 | %33 | Expert |
| 34 | **Digital Call Panel** | `level-3668-comm-digital-call-panel.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %29 | Expert |

### 3.38 Computers: bilgisayarlar (rafta)

Computers teması 24 bölüm: bilgisayarlar ve içlerindeki parçalar, kolaydan uzmana (`Tools/level-art/draw_computers.py`,
kaynaklar `LevelSources/computers/`). Hiçbir marka çizilmedi. Emojilerin masaüstü bilgisayarı, dizüstü bilgisayarı,
klavyesi, faresi, yazıcısı ve diski, Retro'nun disketi, Communication'ın web kamerası ve Wi-Fi modemi tekrar edilmedi;
bölüm adları bütün temalarda tek.

- **Tahta:** 48×48 (2 resim 48×36). Lila arka plan (`#ddd6f3`), altında masa (`#a07850`); 2304 küp (48×36 olanlarda
  1728), 5–10 renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (22 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 2 resim 48×36 kaldı: Server
  Rack, All-in-One PC.
- **Renkler:** Çizim betiği bir resimde birbirine 40'tan yakın (RGB) iki renk bulursa durur.
- **Bölümler:** Delikli kart, USB bellek, SSD, RAM, işlemci, sanal gerçeklik gözlüğü, monitör, e-kitap okuyucu, sabit
  disk, sunucu dolabı, soğutma fanı, güç kaynağı, çizim tableti, tarayıcı, mekanik klavye, anakart, kasa, tablet,
  ana bilgisayar (mainframe), ekran kartı, Ethernet kablosu, 3B yazıcı, ağ anahtarı ve hepsi bir arada bilgisayar.
- **Çizim:** Yalnızca basit şekillerle; dışarıdan resim kullanılmadı.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, %100'den %33'e. Toys ve Letters'taki kural geçerli: hiçbir
  bölüm öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve computers`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı anakart.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Optical Disc Drive, Flat Flex Data Cable, Laptop Hinge Cross-Section,
  Magnetic Tape Drive, Graphics Card Fan Array, Liquid Cooling Loop, Shortcut Key Panel, Backup Drive Tower,
  Uninterruptible Power Unit, Mini Computer Cluster), `LevelsToBeAdded/computers/` paketinden; dosyaları raftakilerden
  sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%88); eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı
  kademede ikiden fazla bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Punch Card** | `level-2335-pc-punch-card.level.json` | 48×48 | 2304 | 5 | all | 5 | 69 | %100 | Easy |
| 2 | **Flat Flex Data Cable** | `level-3677-pc-flat-flex-data-cable.level.json` | 48×36 | 1728 | 8 | all | 5 | 73 | %100 | Easy |
| 3 | **Shortcut Key Panel** | `level-3682-pc-shortcut-key-panel.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %100 | Easy |
| 4 | **Mini Computer Cluster** | `level-3685-pc-mini-computer-cluster.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %100 | Easy |
| 5 | **USB Stick** | `level-2336-pc-usb-stick.level.json` | 48×48 | 2304 | 8 | all | 5 | 73 | %96 | Easy |
| 6 | **Solid State Drive** | `level-2337-pc-solid-state-drive.level.json` | 48×48 | 2304 | 7 | all | 5 | 65 | %96 | Easy |
| 7 | **Optical Disc Drive** | `level-3676-pc-optical-disc-drive.level.json` | 48×36 | 1728 | 11 | all | 5 | 63 | %96 | Easy |
| 8 | **Laptop Hinge Cross-Section** | `level-3678-pc-laptop-hinge-section.level.json` | 48×36 | 1728 | 13 | all | 5 | 77 | %96 | Easy |
| 9 | **Graphics Card Fan Array** | `level-3680-pc-graphics-card-fan-array.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 10 | **Liquid Cooling Loop** | `level-3681-pc-liquid-cooling-loop.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 11 | **Uninterruptible Power Unit** | `level-3684-pc-uninterruptible-power-unit.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 12 | **RAM Stick** | `level-2338-pc-ram-stick.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %92 | Easy |
| 13 | **Magnetic Tape Drive** | `level-3679-pc-magnetic-tape-drive.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %92 | Easy |
| 14 | **CPU Chip** | `level-2339-pc-cpu-chip.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %88 | Medium |
| 15 | **VR Headset** | `level-2340-pc-vr-headset.level.json` | 48×48 | 2304 | 7 | all | 5 | 65 | %88 | Medium |
| 16 | **Backup Drive Tower** | `level-3683-pc-backup-drive-tower.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %88 | Medium |
| 17 | **Computer Monitor** | `level-2341-pc-computer-monitor.level.json` | 48×48 | 2304 | 9 | all | 5 | 66 | %83 | Medium |
| 18 | **E-Reader** | `level-2342-pc-e-reader.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %83 | Medium |
| 19 | **Hard Drive** | `level-2343-pc-hard-drive.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %79 | Medium |
| 20 | **Server Rack** | `level-2344-pc-server-rack.level.json` | 48×36 | 1728 | 7 | all | 5 | 71 | %75 | Medium |
| 21 | **Cooling Fan** | `level-2345-pc-cooling-fan.level.json` | 48×48 | 2304 | 7 | all | 5 | 66 | %75 | Medium |
| 22 | **Power Supply** | `level-2346-pc-power-supply.level.json` | 48×48 | 2304 | 8 | all | 5 | 67 | %71 | Medium |
| 23 | **Graphics Tablet** | `level-2347-pc-graphics-tablet.level.json` | 48×48 | 2304 | 7 | all | 5 | 74 | %67 | Medium |
| 24 | **Flatbed Scanner** | `level-2348-pc-flatbed-scanner.level.json` | 48×48 | 2304 | 8 | all | 5 | 65 | %67 | Medium |
| 25 | **Mechanical Keyboard** | `level-2349-pc-mechanical-keyboard.level.json` | 48×48 | 2304 | 8 | all | 5 | 62 | %62 | Hard |
| 26 | **Motherboard** | `level-2350-pc-motherboard.level.json` | 48×48 | 2304 | 7 | all | 5 | 65 | %58 | Hard |
| 27 | **Computer Case** | `level-2351-pc-computer-case.level.json` | 48×48 | 2304 | 9 | all | 5 | 68 | %58 | Hard |
| 28 | **Tablet Computer** | `level-2352-pc-tablet-computer.level.json` | 48×48 | 2304 | 8 | all | 5 | 73 | %54 | Hard |
| 29 | **Mainframe** | `level-2353-pc-mainframe.level.json` | 48×48 | 2304 | 8 | all | 5 | 64 | %50 | Hard |
| 30 | **Graphics Card** | `level-2354-pc-graphics-card.level.json` | 48×48 | 2304 | 9 | all | 5 | 74 | %50 | Hard |
| 31 | **Ethernet Cable** | `level-2355-pc-ethernet-cable.level.json` | 48×48 | 2304 | 10 | all | 5 | 74 | %46 | Hard |
| 32 | **3D Printer** | `level-2356-pc-3d-printer.level.json` | 48×48 | 2304 | 10 | all | 5 | 71 | %42 | Expert |
| 33 | **Network Switch** | `level-2357-pc-network-switch.level.json` | 48×48 | 2304 | 10 | all | 5 | 69 | %38 | Expert |
| 34 | **All-in-One PC** | `level-2358-pc-all-in-one-pc.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %33 | Expert |

### 3.39 Kitchenware: mutfak eşyaları (rafta)

Kitchenware teması 24 bölüm: mutfak aletleri ve mutfak cihazları, kolaydan uzmana (`Tools/level-art/draw_kitchen.py`,
kaynaklar `LevelSources/kitchen/`). Hiçbir marka çizilmedi. Emojilerin çaydanlığı (teapot), mutfak bıçağı, kaşığı,
çatal bıçağı, kâsesi, kavanozu ve tavası (cooking) tekrar edilmedi; bölüm adları bütün temalarda tek.

- **Tahta:** 48×48 (7 resim 48×36). Mint yeşili fayans duvar (`#d6ede4`), altında tezgâh (`#9c7a5a`); 2304 küp (48×36
  olanlarda 1728), 5–9 renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (17 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 7 resim 48×36 kaldı: Oven
  Mitt, Kettle, Ladle, Mortar and Pestle, Grater, French Press, Waffle Iron.
- **Renkler:** Çizim betiği bir resimde birbirine 40'tan yakın (RGB) iki renk bulursa durur.
- **Bölümler:** Oklava, fırın eldiveni, biber değirmeni, çaydanlık, kepçe, havan, çırpma teli, süzgeç, spatula,
  narenciye sıkacağı, stand mikser, tava, yumurta zamanlayıcısı, ekmek kızartma makinesi, rende, sos tenceresi, French
  press, kahve makinesi, waffle makinesi, ölçü kapları, mikrodalga fırın, blender, kesme tahtası ve baharatlık.
- **Çizim:** Yalnızca basit şekillerle; dışarıdan resim kullanılmadı.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, %100'den %33'e. Toys ve Letters'taki kural geçerli: hiçbir
  bölüm öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve kitchen`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı çaydanlık.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Manti Mold, Pressure Cooker, Bamboo Steamer Basket, Salad Spinner,
  Citrus Zester, Strainer Ladle, Cast-Iron Grill, Cake Ring Mold, Fondue Set, Cake Icing Turntable),
  `LevelsToBeAdded/kitchen/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına
  göre yerleştirildi (kazanma oranları %96–%96); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi.
  Tema artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı kademede ikiden fazla bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Rolling Pin** | `level-2359-kit-rolling-pin.level.json` | 48×48 | 2304 | 5 | all | 5 | 71 | %100 | Easy |
| 2 | **Oven Mitt** | `level-2360-kit-oven-mitt.level.json` | 48×36 | 1728 | 5 | all | 5 | 68 | %100 | Easy |
| 3 | **Pepper Mill** | `level-2361-kit-pepper-mill.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %96 | Easy |
| 4 | **Kettle** | `level-2362-kit-kettle.level.json` | 48×36 | 1728 | 5 | all | 5 | 62 | %96 | Easy |
| 5 | **Manti Mold** | `level-3686-kit-manti-mold.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %96 | Easy |
| 6 | **Pressure Cooker** | `level-3687-kit-pressure-cooker.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 7 | **Bamboo Steamer Basket** | `level-3688-kit-bamboo-steamer-basket.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %96 | Easy |
| 8 | **Salad Spinner** | `level-3689-kit-salad-spinner.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %96 | Easy |
| 9 | **Citrus Zester** | `level-3690-kit-citrus-zester.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 10 | **Strainer Ladle** | `level-3691-kit-strainer-ladle.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 11 | **Cast-Iron Grill** | `level-3692-kit-cast-iron-grill.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 12 | **Cake Ring Mold** | `level-3693-kit-cake-ring-mold.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 13 | **Fondue Set** | `level-3694-kit-fondue-set.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 14 | **Cake Icing Turntable** | `level-3695-kit-cake-icing-turntable.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %96 | Easy |
| 15 | **Ladle** | `level-2363-kit-ladle.level.json` | 48×36 | 1728 | 5 | all | 5 | 66 | %92 | Easy |
| 16 | **Mortar and Pestle** | `level-2364-kit-mortar-and-pestle.level.json` | 48×36 | 1728 | 5 | all | 5 | 63 | %88 | Medium |
| 17 | **Whisk** | `level-2365-kit-whisk.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %88 | Medium |
| 18 | **Colander** | `level-2366-kit-colander.level.json` | 48×48 | 2304 | 5 | sides | 5 | 65 | %83 | Medium |
| 19 | **Spatula** | `level-2367-kit-spatula.level.json` | 48×48 | 2304 | 6 | sides | 5 | 72 | %83 | Medium |
| 20 | **Juicer** | `level-2368-kit-juicer.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %79 | Medium |
| 21 | **Stand Mixer** | `level-2369-kit-stand-mixer.level.json` | 48×48 | 2304 | 6 | sides | 5 | 66 | %79 | Medium |
| 22 | **Frying Pan** | `level-2370-kit-frying-pan.level.json` | 48×48 | 2304 | 6 | all | 5 | 61 | %75 | Medium |
| 23 | **Egg Timer** | `level-2371-kit-egg-timer.level.json` | 48×48 | 2304 | 6 | sides | 5 | 64 | %67 | Medium |
| 24 | **Toaster** | `level-2372-kit-toaster.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %67 | Medium |
| 25 | **Grater** | `level-2373-kit-grater.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %62 | Hard |
| 26 | **Saucepan** | `level-2374-kit-saucepan.level.json` | 48×48 | 2304 | 7 | all | 5 | 63 | %58 | Hard |
| 27 | **French Press** | `level-2375-kit-french-press.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %58 | Hard |
| 28 | **Coffee Maker** | `level-2376-kit-coffee-maker.level.json` | 48×48 | 2304 | 7 | all | 5 | 73 | %54 | Hard |
| 29 | **Waffle Iron** | `level-2377-kit-waffle-iron.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %50 | Hard |
| 30 | **Measuring Cups** | `level-2378-kit-measuring-cups.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 61 | %50 | Hard |
| 31 | **Microwave** | `level-2379-kit-microwave.level.json` | 48×48 | 2304 | 8 | all | 5 | 73 | %46 | Hard |
| 32 | **Blender** | `level-2380-kit-blender.level.json` | 48×48 | 2304 | 8 | all | 5 | 75 | %42 | Expert |
| 33 | **Cutting Board** | `level-2381-kit-cutting-board.level.json` | 48×48 | 2304 | 9 | bottom | 5 | 75 | %42 | Expert |
| 34 | **Spice Rack** | `level-2382-kit-spice-rack.level.json` | 48×48 | 2304 | 9 | all | 5 | 71 | %33 | Expert |

### 3.40 Garden Tools: bahçe aletleri (rafta)

Garden Tools teması 24 bölüm: bahçe aletleri, kolaydan uzmana (`Tools/level-art/draw_garden.py`, kaynaklar
`LevelSources/garden/`). Hiçbir marka çizilmedi. Emojilerin küreği, eldiveni, baltası, merdiveni, kovası, kazması,
süpürgesi ve saksı bitkisi tekrar edilmedi; bölüm adları bütün temalarda tek.

- **Tahta:** 48×48 (11 resim 48×36). Açık mavi gökyüzü (`#cde9f7`), altında çimen (`#6dbb45`); 2304 küp (48×36 olanlarda
  1728), 5–10 renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (13 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 11 resim 48×36 kaldı.
- **Renkler:** Çizim betiği bir resimde birbirine 40'tan yakın (RGB) iki renk bulursa durur.
- **Bölümler:** Sulama kabı, dikim çubuğu, bahçe beli, el küreği, el çatalı, yaba, fıskiye, bahçe dizlik taburesi,
  tırmık, tırpan, çapa, çim biçme makinesi, çit kesme makinesi, çit makası, bahçe hortumu, budama makası, motorlu
  testere, kompost kutusu, basınçlı püskürtücü, soğan dikici, el arabası, yaprak üfleyici, tohum paketi ve dal makası.
- **Çizim:** Yalnızca basit şekillerle; dışarıdan resim kullanılmadı.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, %100'den %33'e. Toys ve Letters'taki kural geçerli: hiçbir
  bölüm öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve garden`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı sulama kabı.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Grafting Knife, Seedling Transplanting Spade, Soil Sieve, Seedling
  Marker Board, Pruning Saw, Leaf Basket, Raised Bed Kit, Drip Hose Distributor, Bamboo Trellis, Folding Cold Frame),
  `LevelsToBeAdded/garden/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına
  göre yerleştirildi (kazanma oranları %100–%79); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi.
  Tema artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı kademede ikiden fazla bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Watering Can** | `level-2383-gdn-watering-can.level.json` | 48×48 | 2304 | 5 | all | 5 | 72 | %100 | Easy |
| 2 | **Seedling Marker Board** | `level-3699-gdn-seedling-marker-board.level.json` | 48×36 | 1728 | 9 | all | 5 | 75 | %100 | Easy |
| 3 | **Bamboo Trellis** | `level-3704-gdn-bamboo-trellis.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %100 | Easy |
| 4 | **Dibber** | `level-2384-gdn-dibber.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %96 | Easy |
| 5 | **Garden Spade** | `level-2385-gdn-garden-spade.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %96 | Easy |
| 6 | **Grafting Knife** | `level-3696-gdn-grafting-knife.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 7 | **Soil Sieve** | `level-3698-gdn-soil-sieve.level.json` | 48×36 | 1728 | 7 | all | 5 | 63 | %96 | Easy |
| 8 | **Pruning Saw** | `level-3700-gdn-pruning-saw.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 9 | **Raised Bed Kit** | `level-3702-gdn-raised-bed-kit.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %96 | Easy |
| 10 | **Folding Cold Frame** | `level-3705-gdn-folding-cold-frame.level.json` | 48×36 | 1728 | 11 | all | 5 | 63 | %96 | Easy |
| 11 | **Trowel** | `level-2386-gdn-trowel.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %92 | Easy |
| 12 | **Hand Fork** | `level-2387-gdn-hand-fork.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %92 | Easy |
| 13 | **Seedling Transplanting Spade** | `level-3697-gdn-seedling-transplanting-spade.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %92 | Easy |
| 14 | **Leaf Basket** | `level-3701-gdn-leaf-basket.level.json` | 48×36 | 1728 | 7 | all | 5 | 57 | %92 | Easy |
| 15 | **Pitchfork** | `level-2388-gdn-pitchfork.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %88 | Medium |
| 16 | **Sprinkler** | `level-2389-gdn-sprinkler.level.json` | 48×48 | 2304 | 10 | sides | 5 | 71 | %88 | Medium |
| 17 | **Garden Kneeler** | `level-2390-gdn-garden-kneeler.level.json` | 48×48 | 2304 | 6 | sides | 5 | 63 | %83 | Medium |
| 18 | **Rake** | `level-2391-gdn-rake.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %83 | Medium |
| 19 | **Scythe** | `level-2392-gdn-scythe.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %79 | Medium |
| 20 | **Drip Hose Distributor** | `level-3703-gdn-drip-hose-distributor.level.json` | 48×36 | 1728 | 12 | all | 5 | 61 | %79 | Medium |
| 21 | **Hoe** | `level-2393-gdn-hoe.level.json` | 48×36 | 1728 | 10 | all | 5 | 75 | %75 | Medium |
| 22 | **Lawn Mower** | `level-2394-gdn-lawn-mower.level.json` | 48×36 | 1728 | 7 | all | 5 | 63 | %71 | Medium |
| 23 | **Hedge Trimmer** | `level-2395-gdn-hedge-trimmer.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %71 | Medium |
| 24 | **Hedge Shears** | `level-2396-gdn-hedge-shears.level.json` | 48×48 | 2304 | 7 | sides | 5 | 65 | %67 | Medium |
| 25 | **Garden Hose** | `level-2397-gdn-garden-hose.level.json` | 48×48 | 2304 | 7 | all | 5 | 68 | %67 | Medium |
| 26 | **Pruning Shears** | `level-2398-gdn-pruning-shears.level.json` | 48×36 | 1728 | 7 | all | 5 | 63 | %62 | Hard |
| 27 | **Chainsaw** | `level-2399-gdn-chainsaw.level.json` | 48×48 | 2304 | 7 | all | 5 | 64 | %58 | Hard |
| 28 | **Compost Bin** | `level-2400-gdn-compost-bin.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %54 | Hard |
| 29 | **Pressure Sprayer** | `level-2401-gdn-pressure-sprayer.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 63 | %50 | Hard |
| 30 | **Bulb Planter** | `level-2402-gdn-bulb-planter.level.json` | 48×48 | 2304 | 8 | sides | 5 | 76 | %50 | Hard |
| 31 | **Wheelbarrow** | `level-2403-gdn-wheelbarrow.level.json` | 48×48 | 2304 | 8 | sides | 5 | 71 | %46 | Hard |
| 32 | **Leaf Blower** | `level-2404-gdn-leaf-blower.level.json` | 48×48 | 2304 | 8 | all | 5 | 65 | %42 | Expert |
| 33 | **Seed Packet** | `level-2405-gdn-seed-packet.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %38 | Expert |
| 34 | **Loppers** | `level-2406-gdn-loppers.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %33 | Expert |

### 3.41 Flowers: çiçekler (rafta)

Flowers teması 24 bölüm: çiçekler, kolaydan uzmana (`Tools/level-art/draw_flowers.py`, kaynaklar `LevelSources/flowers/`).
Emojilerin gülü, lalesi, ayçiçeği, nilüferi (Lotus), sümbülü, hibiskusu, çiçek açmış dalı, kiraz çiçeği, beyaz çiçeği,
buketi ve dört yapraklı yoncası tekrar edilmedi; bölüm adları bütün temalarda tek.

- **Tahta:** 48×48 (9 resim 48×36). Açık yeşil arka plan (`#cfe8d4`), altında toprak (`#8a5a3c`); 2304 küp (48×36
  olanlarda 1728), 5–9 renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (15 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 9 resim 48×36 kaldı:
  Carnation, Calla Lily, Magnolia, Morning Glory, Marigold, Dandelion, Bird of Paradise, Forget-Me-Not, Dahlia.
- **Renkler:** Çizim betiği bir resimde birbirine 40'tan yakın (RGB) iki renk bulursa durur.
- **Bölümler:** Papatya, karanfil, kardelen, gala zambağı, gelincik, lavanta, nergis, şakayık, manolya, çan çiçeği,
  gündüzsefası, su zambağı, süsen, kadife çiçeği, karahindiba, leylak, cennet kuşu çiçeği, unutmabeni, hercai menekşe,
  yüksükotu, dalya, çiğdem, acı bakla çiçeği (lupin) ve orkide.
- **Çizim:** Yalnızca basit şekillerle; dışarıdan resim kullanılmadı.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, %100'den %33'e. Toys ve Letters'taki kural geçerli: hiçbir
  bölüm öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve flowers`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı hercai menekşe.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Summer Snowflake, True Lily, Lily of the Valley, Freesia, Crown
  Anemone, Cosmos Flower, Gerbera, Camellia, Zinnia, Fuchsia), `LevelsToBeAdded/flowers/` paketinden; dosyaları
  raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %96–%96);
  eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy
  olduğundan aynı kademede ikiden fazla bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Daisy** | `level-2407-flw-daisy.level.json` | 48×48 | 2304 | 5 | all | 5 | 70 | %100 | Easy |
| 2 | **Carnation** | `level-2408-flw-carnation.level.json` | 48×36 | 1728 | 6 | all | 5 | 72 | %100 | Easy |
| 3 | **Snowdrop** | `level-2409-flw-snowdrop.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %96 | Easy |
| 4 | **Calla Lily** | `level-2410-flw-calla-lily.level.json` | 48×36 | 1728 | 7 | all | 5 | 66 | %96 | Easy |
| 5 | **Summer Snowflake** | `level-3706-flw-summer-snowflake.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 6 | **True Lily** | `level-3707-flw-true-lily.level.json` | 48×36 | 1728 | 11 | all | 5 | 60 | %96 | Easy |
| 7 | **Lily of the Valley** | `level-3708-flw-lily-of-the-valley.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 8 | **Freesia** | `level-3709-flw-freesia.level.json` | 48×36 | 1728 | 8 | all | 5 | 60 | %96 | Easy |
| 9 | **Crown Anemone** | `level-3710-flw-crown-anemone.level.json` | 48×36 | 1728 | 12 | all | 5 | 59 | %96 | Easy |
| 10 | **Cosmos Flower** | `level-3711-flw-cosmos-flower.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 11 | **Gerbera** | `level-3712-flw-gerbera.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 12 | **Camellia** | `level-3713-flw-camellia.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 13 | **Zinnia** | `level-3714-flw-zinnia.level.json` | 48×36 | 1728 | 11 | all | 5 | 61 | %96 | Easy |
| 14 | **Fuchsia** | `level-3715-flw-fuchsia.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 15 | **Poppy** | `level-2411-flw-poppy.level.json` | 48×48 | 2304 | 5 | all | 5 | 62 | %92 | Easy |
| 16 | **Lavender** | `level-2412-flw-lavender.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %92 | Easy |
| 17 | **Daffodil** | `level-2413-flw-daffodil.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %88 | Medium |
| 18 | **Peony** | `level-2414-flw-peony.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %88 | Medium |
| 19 | **Magnolia** | `level-2415-flw-magnolia.level.json` | 48×36 | 1728 | 6 | all | 5 | 71 | %83 | Medium |
| 20 | **Bluebell** | `level-2416-flw-bluebell.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %79 | Medium |
| 21 | **Morning Glory** | `level-2417-flw-morning-glory.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %75 | Medium |
| 22 | **Water Lily** | `level-2418-flw-water-lily.level.json` | 48×48 | 2304 | 7 | all | 5 | 73 | %71 | Medium |
| 23 | **Iris** | `level-2419-flw-iris.level.json` | 48×48 | 2304 | 7 | all | 5 | 77 | %67 | Medium |
| 24 | **Marigold** | `level-2420-flw-marigold.level.json` | 48×36 | 1728 | 7 | all | 5 | 74 | %67 | Medium |
| 25 | **Dandelion** | `level-2421-flw-dandelion.level.json` | 48×36 | 1728 | 7 | all | 5 | 67 | %62 | Hard |
| 26 | **Lilac** | `level-2422-flw-lilac.level.json` | 48×48 | 2304 | 7 | sides | 5 | 66 | %58 | Hard |
| 27 | **Bird of Paradise** | `level-2423-flw-bird-of-paradise.level.json` | 48×36 | 1728 | 7 | all | 5 | 60 | %58 | Hard |
| 28 | **Forget-Me-Not** | `level-2424-flw-forget-me-not.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %54 | Hard |
| 29 | **Pansy** | `level-2425-flw-pansy.level.json` | 48×48 | 2304 | 8 | all | 5 | 76 | %50 | Hard |
| 30 | **Foxglove** | `level-2426-flw-foxglove.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 67 | %50 | Hard |
| 31 | **Dahlia** | `level-2427-flw-dahlia.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %46 | Hard |
| 32 | **Crocus** | `level-2428-flw-crocus.level.json` | 48×48 | 2304 | 9 | all | 5 | 66 | %42 | Expert |
| 33 | **Lupin** | `level-2429-flw-lupin.level.json` | 48×48 | 2304 | 9 | all | 5 | 75 | %38 | Expert |
| 34 | **Orchid** | `level-2430-flw-orchid.level.json` | 48×48 | 2304 | 9 | all | 5 | 70 | %33 | Expert |

### 3.42 Plants: bitkiler (rafta)

Plants teması 24 bölüm: çiçek dışındaki bitkiler, kolaydan uzmana (`Tools/level-art/draw_plants.py`, kaynaklar
`LevelSources/plants/`). Emojilerin kaktüsü, saksı bitkisi, fidesi, otu (Herb), yoncaları, palmiye, çam ve öteki
ağaçları, yaprakları ve mantarları ile Flowers temasının çiçekleri tekrar edilmedi; bölüm adları bütün temalarda tek.

- **Tahta:** 48×48 (15 resim 48×36). Krem arka plan (`#f3e6cf`), altında toprak (`#8c6a48`); 2304 küp (48×36 olanlarda
  1728), 5–9 renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (9 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 15 resim 48×36 kaldı.
- **Renkler:** Çizim betiği bir resimde birbirine 40'tan yakın (RGB) iki renk bulursa durur.
- **Bölümler:** Deve tabanı, aloe vera, bambu, eğrelti otu, çalı topu, pamuk, buğday, ibrik bitkisi, meşe, paşa kılıcı,
  salkım söğüt, sukulent, fesleğen, sarmaşık, para ağacı, yosun, baobab, papirüs, su kamışı, biberiye, bonsai, kurdele
  çiçeği, Venüs sinek kapanı ve dev su yosunu (kelp).
- **Çizim:** Yalnızca basit şekillerle; dışarıdan resim kullanılmadı.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, %100'den %33'e. Toys ve Letters'taki kural geçerli: hiçbir
  bölüm öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve plants`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı deve tabanı.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Ginkgo, Redwood, Rubber Plant, Prickly Pear Cactus, Pilea, Coffee Tree,
  Dracaena, Mint, Rhubarb, Sweet Potato Vine), `LevelsToBeAdded/plants/` paketinden; dosyaları raftakilerden sonraki
  numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%92); eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı
  kademede ikiden fazla bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Monstera** | `level-2431-plt-monstera.level.json` | 48×36 | 1728 | 5 | all | 5 | 70 | %100 | Easy |
| 2 | **Aloe Vera** | `level-2432-plt-aloe-vera.level.json` | 48×36 | 1728 | 5 | all | 5 | 68 | %100 | Easy |
| 3 | **Redwood** | `level-3717-plt-redwood.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %100 | Easy |
| 4 | **Coffee Tree** | `level-3721-plt-coffee-tree.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %100 | Easy |
| 5 | **Dracaena** | `level-3722-plt-dracaena.level.json` | 48×36 | 1728 | 7 | all | 5 | 71 | %100 | Easy |
| 6 | **Bamboo** | `level-2433-plt-bamboo.level.json` | 48×36 | 1728 | 5 | all | 5 | 70 | %96 | Easy |
| 7 | **Ginkgo** | `level-3716-plt-ginkgo.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %96 | Easy |
| 8 | **Rubber Plant** | `level-3718-plt-rubber-plant.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 9 | **Prickly Pear Cactus** | `level-3719-plt-prickly-pear-cactus.level.json` | 48×36 | 1728 | 11 | all | 5 | 61 | %96 | Easy |
| 10 | **Mint** | `level-3723-plt-mint.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %96 | Easy |
| 11 | **Rhubarb** | `level-3724-plt-rhubarb.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %96 | Easy |
| 12 | **Sweet Potato Vine** | `level-3725-plt-sweet-potato-vine.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %96 | Easy |
| 13 | **Fern** | `level-2434-plt-fern.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %92 | Easy |
| 14 | **Pilea** | `level-3720-plt-pilea.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %92 | Easy |
| 15 | **Tumbleweed** | `level-2435-plt-tumbleweed.level.json` | 48×48 | 2304 | 5 | all | 5 | 63 | %88 | Medium |
| 16 | **Cotton Plant** | `level-2436-plt-cotton-plant.level.json` | 48×48 | 2304 | 5 | all | 5 | 71 | %88 | Medium |
| 17 | **Wheat** | `level-2437-plt-wheat.level.json` | 48×36 | 1728 | 5 | all | 5 | 59 | %83 | Medium |
| 18 | **Pitcher Plant** | `level-2438-plt-pitcher-plant.level.json` | 48×36 | 1728 | 5 | all | 5 | 65 | %83 | Medium |
| 19 | **Oak Tree** | `level-2439-plt-oak-tree.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %79 | Medium |
| 20 | **Snake Plant** | `level-2440-plt-snake-plant.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %75 | Medium |
| 21 | **Weeping Willow** | `level-2441-plt-weeping-willow.level.json` | 48×36 | 1728 | 6 | all | 5 | 74 | %71 | Medium |
| 22 | **Succulent** | `level-2442-plt-succulent.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %71 | Medium |
| 23 | **Basil** | `level-2443-plt-basil.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %67 | Medium |
| 24 | **Ivy** | `level-2444-plt-ivy.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %67 | Medium |
| 25 | **Jade Plant** | `level-2445-plt-jade-plant.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %62 | Hard |
| 26 | **Moss** | `level-2446-plt-moss.level.json` | 48×48 | 2304 | 7 | sides | 5 | 65 | %58 | Hard |
| 27 | **Baobab** | `level-2447-plt-baobab.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %58 | Hard |
| 28 | **Papyrus** | `level-2448-plt-papyrus.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %54 | Hard |
| 29 | **Cattail** | `level-2449-plt-cattail.level.json` | 48×48 | 2304 | 7 | sides | 5 | 68 | %50 | Hard |
| 30 | **Rosemary** | `level-2450-plt-rosemary.level.json` | 48×36 | 1728 | 7 | all | 5 | 59 | %50 | Hard |
| 31 | **Bonsai** | `level-2451-plt-bonsai.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %46 | Hard |
| 32 | **Spider Plant** | `level-2452-plt-spider-plant.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %42 | Expert |
| 33 | **Venus Flytrap** | `level-2453-plt-venus-flytrap.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %38 | Expert |
| 34 | **Kelp** | `level-2454-plt-kelp.level.json` | 48×48 | 2304 | 9 | all | 5 | 72 | %33 | Expert |

### 3.43 Gifts: hediyeler (rafta)

Gifts teması 24 bölüm: hediyeler ve hediye paketleri, kolaydan uzmana (`Tools/level-art/draw_gifts.py`, kaynaklar
`LevelSources/gifts/`). Emojilerin paketli hediyesi (Wrapped Gift), kurdelesi, balonu, konfeti patlatıcısı, oyuncak
ayısı ve yüzüğü, New Year temasının hediyesi, yılbaşı topu ve çorabı ile Toys temasının oyuncakları tekrar edilmedi;
bölüm adları bütün temalarda tek.

- **Tahta:** 48×48 (3 resim 48×36). Açık leylak arka plan (`#e2d4f0`), altında mor masa (`#6d4a8f`); 2304 küp (48×36
  olanlarda 1728), 5–9 renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (21 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 3 resim 48×36 kaldı:
  Locket, Mittens, Pinata.
- **Renkler:** Çizim betiği bir resimde birbirine 40'tan yakın (RGB) iki renk bulursa durur.
- **Bölümler:** Hediye kutusu, kurdele fiyonk, hediye etiketi, hediye kartı, tebrik kartı, madalyon, hediye çantası,
  anahtarlık, yüzük kutusu, kumbara, Noel krakeri, eldiven, parfüm, müzik kutusu, advent takvimi, parti şapkası,
  fotoğraf çerçevesi, ambalaj kâğıdı, mücevher kutusu, çikolata kutusu, kar küresi, hediye sepeti, pinyata ve matruşka.
- **Çizim:** Yalnızca basit şekillerle; dışarıdan resim kullanılmadı.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, %100'den %33'e. Toys ve Letters'taki kural geçerli: hiçbir
  bölüm öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve gifts`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı hediye kutusu.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Medal Presentation Box, Letter and Wax Seal, Compartment Tea Box,
  Wooden Toy Gift Box, Seashell Pouch, Embroidered Pouch, Group Photo Album, Ceramic Gift Mug, Jigsaw Gift Package,
  Two-Tone Folding Box), `LevelsToBeAdded/gifts/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin
  arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı kademede ikiden fazla bölüm yan yana
  gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Gift Box** | `level-2455-gft-gift-box.level.json` | 48×48 | 2304 | 5 | all | 5 | 71 | %100 | Easy |
| 2 | **Letter and Wax Seal** | `level-3727-gft-sealed-letter.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %100 | Easy |
| 3 | **Two-Tone Folding Box** | `level-3735-gft-two-tone-folding-box.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %100 | Easy |
| 4 | **Ribbon Bow** | `level-2456-gft-ribbon-bow.level.json` | 48×48 | 2304 | 5 | all | 5 | 72 | %96 | Easy |
| 5 | **Gift Tag** | `level-2457-gft-gift-tag.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %96 | Easy |
| 6 | **Medal Presentation Box** | `level-3726-gft-medal-presentation-box.level.json` | 48×36 | 1728 | 11 | all | 5 | 61 | %96 | Easy |
| 7 | **Compartment Tea Box** | `level-3728-gft-compartment-tea-box.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %96 | Easy |
| 8 | **Wooden Toy Gift Box** | `level-3729-gft-wooden-toy-box-gift.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 9 | **Seashell Pouch** | `level-3730-gft-seashell-pouch.level.json` | 48×36 | 1728 | 7 | all | 5 | 73 | %96 | Easy |
| 10 | **Embroidered Pouch** | `level-3731-gft-embroidered-pouch.level.json` | 48×36 | 1728 | 8 | all | 5 | 58 | %96 | Easy |
| 11 | **Group Photo Album** | `level-3732-gft-group-photo-album.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 12 | **Ceramic Gift Mug** | `level-3733-gft-ceramic-gift-mug.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 13 | **Jigsaw Gift Package** | `level-3734-gft-jigsaw-gift-package.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 14 | **Gift Card** | `level-2458-gft-gift-card.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %92 | Easy |
| 15 | **Greeting Card** | `level-2459-gft-greeting-card.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %88 | Medium |
| 16 | **Locket** | `level-2460-gft-locket.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %88 | Medium |
| 17 | **Gift Bag** | `level-2461-gft-gift-bag.level.json` | 48×48 | 2304 | 7 | all | 5 | 76 | %83 | Medium |
| 18 | **Keychain** | `level-2462-gft-keychain.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %79 | Medium |
| 19 | **Ring Box** | `level-2463-gft-ring-box.level.json` | 48×48 | 2304 | 7 | all | 5 | 68 | %79 | Medium |
| 20 | **Piggy Bank** | `level-2464-gft-piggy-bank.level.json` | 48×48 | 2304 | 7 | all | 5 | 65 | %75 | Medium |
| 21 | **Christmas Cracker** | `level-2465-gft-christmas-cracker.level.json` | 48×48 | 2304 | 7 | all | 5 | 74 | %75 | Medium |
| 22 | **Mittens** | `level-2466-gft-mittens.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %71 | Medium |
| 23 | **Perfume** | `level-2467-gft-perfume.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %67 | Medium |
| 24 | **Music Box** | `level-2468-gft-music-box.level.json` | 48×48 | 2304 | 7 | all | 5 | 68 | %67 | Medium |
| 25 | **Advent Calendar** | `level-2469-gft-advent-calendar.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %62 | Hard |
| 26 | **Party Hat** | `level-2470-gft-party-hat.level.json` | 48×48 | 2304 | 8 | all | 5 | 65 | %58 | Hard |
| 27 | **Photo Frame** | `level-2471-gft-photo-frame.level.json` | 48×48 | 2304 | 8 | all | 5 | 64 | %58 | Hard |
| 28 | **Wrapping Paper** | `level-2472-gft-wrapping-paper.level.json` | 48×48 | 2304 | 8 | sides | 5 | 69 | %54 | Hard |
| 29 | **Jewelry Box** | `level-2473-gft-jewelry-box.level.json` | 48×48 | 2304 | 8 | all | 5 | 62 | %50 | Hard |
| 30 | **Chocolate Box** | `level-2474-gft-chocolate-box.level.json` | 48×48 | 2304 | 8 | all | 5 | 75 | %50 | Hard |
| 31 | **Snow Globe** | `level-2475-gft-snow-globe.level.json` | 48×48 | 2304 | 8 | all | 5 | 66 | %46 | Hard |
| 32 | **Gift Basket** | `level-2476-gft-gift-basket.level.json` | 48×48 | 2304 | 8 | sides | 5 | 73 | %42 | Expert |
| 33 | **Pinata** | `level-2477-gft-pinata.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %38 | Expert |
| 34 | **Matryoshka** | `level-2478-gft-matryoshka.level.json` | 48×48 | 2304 | 9 | all | 5 | 72 | %33 | Expert |

### 3.44 Cells: hücreler (rafta)

Cells teması 24 bölüm: mikroskop altında canlı hücreler ve hücre parçaları, kolaydan uzmana
(`Tools/level-art/draw_cells.py`, kaynaklar `LevelSources/cells/`). Emojilerin mikrobu (Microbe), DNA'sı ve kan damlası
tekrar edilmedi; bölüm adları bütün temalarda tek.

- **Tahta:** 48×48 (2 resim 48×36). Mikroskobun açık krem ışık alanı (`#f3efdc`) üzerinde, boyanmış preparat renkleriyle
  bir hücre; 2304 küp (48×36 olanlarda 1728), 4–7 renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (22 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 2 resim 48×36 kaldı: Egg
  Cell, Stem Cell.
- **Renkler:** Çizim betiği bir resimde birbirine 40'tan yakın (RGB) iki renk bulursa durur.
- **Bölümler:** Hayvan hücresi, bitki hücresi, bakteri, alyuvar, akyuvar, kan pulcukları, sinir hücresi, kas hücresi,
  yağ hücresi, kemik hücresi, deri hücreleri, yumurta hücresi, silli hücre, maya hücresi, amip, paramesyum, öglena,
  diatom, stoma (bekçi hücreleri), kök tüyü hücresi, kök hücre, hücre bölünmesi, mitokondri ve kloroplast.
- **Çizim:** Yalnızca basit şekillerle; dışarıdan resim kullanılmadı.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, %100'den %33'e. Toys ve Letters'taki kural geçerli: hiçbir
  bölüm öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve cells`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı Red Blood Cell.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Root Cap, Wood Vessel Cross-Section, Pollen Tube, Leaf Mesophyll,
  Goblet Cell, Sensory Hair Cell, Osteoclast, Schwann Cell, Striped Algal Colony, Septate Fungal Hyphae),
  `LevelsToBeAdded/cells/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına
  göre yerleştirildi (kazanma oranları %96–%92); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi.
  Tema artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı kademede ikiden fazla bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Red Blood Cell** | `level-2969-cell-red-blood-cell.level.json` | 48×48 | 2304 | 4 | all | 5 | 69 | %100 | Easy |
| 2 | **Muscle Cell** | `level-2970-cell-muscle-cell.level.json` | 48×48 | 2304 | 4 | all | 5 | 69 | %96 | Easy |
| 3 | **Fat Cell** | `level-2971-cell-fat-cell.level.json` | 48×48 | 2304 | 4 | all | 5 | 62 | %96 | Easy |
| 4 | **Root Cap** | `level-3736-cell-root-cap.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 5 | **Wood Vessel Cross-Section** | `level-3737-cell-wood-vessel-section.level.json` | 48×36 | 1728 | 6 | all | 5 | 71 | %96 | Easy |
| 6 | **Pollen Tube** | `level-3738-cell-pollen-tube.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %96 | Easy |
| 7 | **Leaf Mesophyll** | `level-3739-cell-leaf-mesophyll.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %96 | Easy |
| 8 | **Goblet Cell** | `level-3740-cell-goblet-cell.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %96 | Easy |
| 9 | **Sensory Hair Cell** | `level-3741-cell-sensory-hair-cell.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %96 | Easy |
| 10 | **Schwann Cell** | `level-3743-cell-schwann-cell.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 11 | **Striped Algal Colony** | `level-3744-cell-striped-algal-colony.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 12 | **Mitochondrion** | `level-2972-cell-mitochondrion.level.json` | 48×48 | 2304 | 4 | all | 5 | 64 | %92 | Easy |
| 13 | **Osteoclast** | `level-3742-cell-osteoclast.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %92 | Easy |
| 14 | **Septate Fungal Hyphae** | `level-3745-cell-septate-fungal-hyphae.level.json` | 48×36 | 1728 | 7 | all | 5 | 66 | %92 | Easy |
| 15 | **Cell Division** | `level-2973-cell-cell-division.level.json` | 48×48 | 2304 | 4 | all | 5 | 67 | %88 | Medium |
| 16 | **Bone Cell** | `level-2974-cell-bone-cell.level.json` | 48×48 | 2304 | 4 | all | 5 | 67 | %88 | Medium |
| 17 | **Diatom** | `level-2975-cell-diatom.level.json` | 48×48 | 2304 | 4 | all | 5 | 68 | %83 | Medium |
| 18 | **Bacterium** | `level-2976-cell-bacterium.level.json` | 48×48 | 2304 | 5 | all | 5 | 72 | %79 | Medium |
| 19 | **Ciliated Cell** | `level-2977-cell-ciliated-cell.level.json` | 48×48 | 2304 | 5 | all | 5 | 72 | %79 | Medium |
| 20 | **Chloroplast** | `level-2978-cell-chloroplast.level.json` | 48×48 | 2304 | 5 | all | 5 | 72 | %75 | Medium |
| 21 | **Animal Cell** | `level-2979-cell-animal-cell.level.json` | 48×48 | 2304 | 6 | all | 5 | 62 | %71 | Medium |
| 22 | **Egg Cell** | `level-2980-cell-egg-cell.level.json` | 48×36 | 1728 | 6 | all | 5 | 55 | %71 | Medium |
| 23 | **Yeast Cell** | `level-2981-cell-yeast-cell.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %67 | Medium |
| 24 | **Neuron** | `level-2982-cell-neuron.level.json` | 48×48 | 2304 | 5 | all | 5 | 66 | %67 | Medium |
| 25 | **Skin Cells** | `level-2983-cell-skin-cells.level.json` | 48×48 | 2304 | 5 | all | 5 | 69 | %62 | Hard |
| 26 | **Guard Cells** | `level-2984-cell-guard-cells.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %62 | Hard |
| 27 | **Platelets** | `level-2985-cell-platelets.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %58 | Hard |
| 28 | **Euglena** | `level-2986-cell-euglena.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %54 | Hard |
| 29 | **Amoeba** | `level-2987-cell-amoeba.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %50 | Hard |
| 30 | **Plant Cell** | `level-2988-cell-plant-cell.level.json` | 48×48 | 2304 | 7 | all | 5 | 71 | %46 | Hard |
| 31 | **Root Hair Cell** | `level-2989-cell-root-hair-cell.level.json` | 48×48 | 2304 | 6 | all | 5 | 75 | %46 | Hard |
| 32 | **White Blood Cell** | `level-2990-cell-white-blood-cell.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %42 | Expert |
| 33 | **Paramecium** | `level-2991-cell-paramecium.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %38 | Expert |
| 34 | **Stem Cell** | `level-2992-cell-stem-cell.level.json` | 48×36 | 1728 | 5 | all | 5 | 64 | %33 | Expert |

### 3.45 Organs: organlar (rafta)

Organs teması 24 bölüm: insan vücudunun organları, bir okul anatomi şemasındaki gibi, kolaydan uzmana
(`Tools/level-art/draw_organs.py`, kaynaklar `LevelSources/organs/`). Emojilerin beyni (Brain), akciğerleri (Lungs), gözü
(Eye) ve dişi (Tooth) tekrar edilmedi; burada Human Brain, Lungs and Windpipe, Human Eye ve Molar var, bölüm adları
bütün temalarda tek.

- **Tahta:** 48×48 (16 resim 48×36). Şemanın açık klinik mavisi (`#d8ecf2`) üzerinde bir organ; 2304 küp (48×36
  olanlarda 1728), 4–6 renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (8 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 16 resim 48×36 kaldı.
- **Renkler:** Çizim betiği bir resimde birbirine 40'tan yakın (RGB) iki renk bulursa durur.
- **Bölümler:** Kalp, beyin, akciğerler ve soluk borusu, karaciğer, mide, böbrekler, ince bağırsak, kalın bağırsak,
  pankreas, dalak, safra kesesi, mesane, göz, iç kulak, azı dişi, deri, pazı kası, tiroit, yemek borusu, apandis,
  diyafram, omurilik, gırtlak ve bademcikler.
- **Çizim:** Yalnızca basit şekillerle; dışarıdan resim kullanılmadı.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, %100'den %33'e. Toys ve Letters'taki kural geçerli: hiçbir
  bölüm öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve organs`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı Heart.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Biliary Tree, Thymus, Adrenal Glands, Pituitary Gland, Pineal Gland,
  Parathyroid Glands, Salivary Glands, Tongue Surface, Nasal Cavity Cross-Section, Knee Joint Cross-Section),
  `LevelsToBeAdded/organs/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına
  göre yerleştirildi (kazanma oranları %96–%88); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi.
  Tema artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı kademede ikiden fazla bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Heart** | `level-2993-organ-heart.level.json` | 48×36 | 1728 | 4 | all | 5 | 71 | %100 | Easy |
| 2 | **Oesophagus** | `level-2994-organ-oesophagus.level.json` | 48×36 | 1728 | 4 | all | 5 | 70 | %100 | Easy |
| 3 | **Human Brain** | `level-2995-organ-brain.level.json` | 48×36 | 1728 | 4 | all | 5 | 58 | %96 | Easy |
| 4 | **Stomach** | `level-2996-organ-stomach.level.json` | 48×36 | 1728 | 4 | all | 5 | 60 | %96 | Easy |
| 5 | **Biliary Tree** | `level-3746-organ-biliary-tree.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %96 | Easy |
| 6 | **Thymus** | `level-3747-organ-thymus.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 7 | **Adrenal Glands** | `level-3748-organ-adrenal-glands.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 8 | **Pituitary Gland** | `level-3749-organ-pituitary-gland.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 9 | **Pineal Gland** | `level-3750-organ-pineal-gland.level.json` | 48×36 | 1728 | 11 | all | 5 | 63 | %96 | Easy |
| 10 | **Salivary Glands** | `level-3752-organ-salivary-glands.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 11 | **Tongue Surface** | `level-3753-organ-tongue-surface.level.json` | 48×36 | 1728 | 7 | all | 5 | 59 | %96 | Easy |
| 12 | **Nasal Cavity Cross-Section** | `level-3754-organ-nasal-cavity-section.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %96 | Easy |
| 13 | **Knee Joint Cross-Section** | `level-3755-organ-knee-joint-section.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 14 | **Small Intestine** | `level-2997-organ-small-intestine.level.json` | 48×36 | 1728 | 4 | all | 5 | 61 | %92 | Easy |
| 15 | **Skin** | `level-2998-organ-skin.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %92 | Easy |
| 16 | **Large Intestine** | `level-2999-organ-large-intestine.level.json` | 48×36 | 1728 | 4 | all | 5 | 66 | %88 | Medium |
| 17 | **Gallbladder** | `level-3000-organ-gallbladder.level.json` | 48×36 | 1728 | 4 | all | 5 | 53 | %88 | Medium |
| 18 | **Parathyroid Glands** | `level-3751-organ-parathyroid-glands.level.json` | 48×36 | 1728 | 11 | all | 5 | 75 | %88 | Medium |
| 19 | **Bladder** | `level-3001-organ-bladder.level.json` | 48×36 | 1728 | 4 | all | 5 | 60 | %83 | Medium |
| 20 | **Inner Ear** | `level-3002-organ-inner-ear.level.json` | 48×48 | 2304 | 4 | all | 5 | 71 | %79 | Medium |
| 21 | **Appendix** | `level-3003-organ-appendix.level.json` | 48×36 | 1728 | 4 | all | 5 | 69 | %75 | Medium |
| 22 | **Spinal Cord** | `level-3004-organ-spinal-cord.level.json` | 48×36 | 1728 | 4 | all | 5 | 69 | %71 | Medium |
| 23 | **Lungs and Windpipe** | `level-3005-organ-lungs.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %71 | Medium |
| 24 | **Kidneys** | `level-3006-organ-kidneys.level.json` | 48×36 | 1728 | 5 | all | 5 | 70 | %67 | Medium |
| 25 | **Spleen** | `level-3007-organ-spleen.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %62 | Hard |
| 26 | **Biceps** | `level-3008-organ-biceps.level.json` | 48×48 | 2304 | 5 | all | 5 | 61 | %62 | Hard |
| 27 | **Thyroid** | `level-3009-organ-thyroid.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %58 | Hard |
| 28 | **Diaphragm** | `level-3010-organ-diaphragm.level.json` | 48×36 | 1728 | 5 | all | 5 | 66 | %54 | Hard |
| 29 | **Voice Box** | `level-3011-organ-voice-box.level.json` | 48×48 | 2304 | 5 | all | 5 | 71 | %54 | Hard |
| 30 | **Liver** | `level-3012-organ-liver.level.json` | 48×48 | 2304 | 6 | all | 5 | 75 | %50 | Hard |
| 31 | **Pancreas** | `level-3013-organ-pancreas.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %46 | Hard |
| 32 | **Molar** | `level-3014-organ-molar.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 65 | %46 | Hard |
| 33 | **Human Eye** | `level-3015-organ-eye.level.json` | 48×48 | 2304 | 6 | all | 5 | 75 | %42 | Expert |
| 34 | **Tonsils** | `level-3016-organ-tonsils.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %33 | Expert |

### 3.46 Hospital: hastane (rafta)

Hospital teması 24 bölüm: bir hastanenin eşyaları, yataktan helikopter pistine, kolaydan uzmana
(`Tools/level-art/draw_hospital.py`, kaynaklar `LevelSources/hospital/`). Emojilerin stetoskopu (Stethoscope), şırıngası
(Syringe), hapı (Pill), röntgeni (X-Ray), koltuk değneği (Crutch), mikroskobu ve hastanesi (Hospital), Land Vehicles'ın
ambulansı, Professions'ın hemşiresi ve doktoru tekrar edilmedi; bölüm adları bütün temalarda tek. Kızıl haç kullanılmadı:
ilk yardım çantasında yeşil üstüne beyaz haç var.

- **Tahta:** 48×48 (8 resim 48×36). Koğuşların açık nane yeşili (`#d3ece2`) üzerinde bir eşya; 2304 küp (48×36 olanlarda
  1728), 4–6 renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (16 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 8 resim 48×36 kaldı:
  Hospital Gown, Helipad, Medicine Bottle, Operating Lamp, Drip Stand, Heart Monitor, Arm Sling, Oxygen Tank.
- **Renkler:** Çizim betiği bir resimde birbirine 40'tan yakın (RGB) iki renk bulursa durur.
- **Bölümler:** Hasta yatağı, tekerlekli sandalye, sedye, serum askısı, kalp monitörü, ilk yardım çantası, ilaç şişesi,
  neşter, cerrahi maske, eldivenler, ameliyat lambası, kan torbası, alçı, kol askısı, defibrilatör, oksijen tüpü, göz
  tablosu, refleks çekici, tansiyon aleti, yürüteç, kuvöz, MR cihazı, helikopter pisti ve hasta önlüğü.
- **Çizim:** Yalnızca basit şekillerle; dışarıdan resim kullanılmadı.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, %100'den %33'e. Toys ve Letters'taki kural geçerli: hiçbir
  bölüm öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve hospital`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı First Aid Kit.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Pulse Oximeter, Ultrasound Cart, Rolling Privacy Screen, Suture Tray,
  Audiometry Booth, Digital Platform Scale, Adjustable Examination Chair, CT Scanner Ring, Sterile Transport Case,
  Isolation Room Observation Window), `LevelsToBeAdded/hospital/` paketinden; dosyaları raftakilerden sonraki
  numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%79); eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı
  kademede ikiden fazla bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Wheelchair** | `level-3017-hosp-wheelchair.level.json` | 48×48 | 2304 | 4 | all | 5 | 71 | %100 | Easy |
| 2 | **Hospital Gown** | `level-3018-hosp-hospital-gown.level.json` | 48×36 | 1728 | 4 | all | 5 | 68 | %100 | Easy |
| 3 | **Adjustable Examination Chair** | `level-3762-hosp-adjustable-exam-chair.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %100 | Easy |
| 4 | **Medical Gloves** | `level-3019-hosp-medical-gloves.level.json` | 48×48 | 2304 | 4 | all | 5 | 75 | %96 | Easy |
| 5 | **Eye Chart** | `level-3020-hosp-eye-chart.level.json` | 48×48 | 2304 | 4 | all | 5 | 69 | %96 | Easy |
| 6 | **Ultrasound Cart** | `level-3757-hosp-ultrasound-cart.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 7 | **Rolling Privacy Screen** | `level-3758-hosp-rolling-privacy-screen.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %96 | Easy |
| 8 | **Suture Tray** | `level-3759-hosp-suture-tray.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 9 | **Digital Platform Scale** | `level-3761-hosp-digital-scale-platform.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 10 | **CT Scanner Ring** | `level-3763-hosp-ct-scanner-ring.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 11 | **Walking Frame** | `level-3021-hosp-walking-frame.level.json` | 48×48 | 2304 | 4 | all | 5 | 63 | %92 | Easy |
| 12 | **Sterile Transport Case** | `level-3764-hosp-sterile-transport-case.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %92 | Easy |
| 13 | **Helipad** | `level-3022-hosp-helipad.level.json` | 48×36 | 1728 | 4 | all | 5 | 56 | %88 | Medium |
| 14 | **Audiometry Booth** | `level-3760-hosp-audiometry-booth.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %88 | Medium |
| 15 | **First Aid Kit** | `level-3023-hosp-first-aid-kit.level.json` | 48×48 | 2304 | 5 | all | 5 | 70 | %83 | Medium |
| 16 | **Pulse Oximeter** | `level-3756-hosp-pulse-oximeter.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %83 | Medium |
| 17 | **Medicine Bottle** | `level-3024-hosp-medicine-bottle.level.json` | 48×36 | 1728 | 5 | all | 5 | 64 | %79 | Medium |
| 18 | **Surgical Mask** | `level-3025-hosp-surgical-mask.level.json` | 48×48 | 2304 | 5 | all | 5 | 74 | %79 | Medium |
| 19 | **Isolation Room Observation Window** | `level-3765-hosp-isolation-room-observation-window.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %79 | Medium |
| 20 | **Operating Lamp** | `level-3026-hosp-operating-lamp.level.json` | 48×36 | 1728 | 5 | all | 5 | 68 | %75 | Medium |
| 21 | **Blood Bag** | `level-3027-hosp-blood-bag.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %71 | Medium |
| 22 | **Reflex Hammer** | `level-3028-hosp-reflex-hammer.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %71 | Medium |
| 23 | **Blood Pressure Cuff** | `level-3029-hosp-blood-pressure-cuff.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %67 | Medium |
| 24 | **Hospital Bed** | `level-3030-hosp-hospital-bed.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %62 | Hard |
| 25 | **Stretcher** | `level-3031-hosp-stretcher.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %62 | Hard |
| 26 | **Drip Stand** | `level-3032-hosp-drip-stand.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %58 | Hard |
| 27 | **Heart Monitor** | `level-3033-hosp-heart-monitor.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %54 | Hard |
| 28 | **Scalpel** | `level-3034-hosp-scalpel.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %54 | Hard |
| 29 | **Plaster Cast** | `level-3035-hosp-plaster-cast.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %50 | Hard |
| 30 | **Arm Sling** | `level-3036-hosp-arm-sling.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %46 | Hard |
| 31 | **Oxygen Tank** | `level-3037-hosp-oxygen-tank.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %46 | Hard |
| 32 | **Defibrillator** | `level-3038-hosp-defibrillator.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %42 | Expert |
| 33 | **Baby Incubator** | `level-3039-hosp-baby-incubator.level.json` | 48×48 | 2304 | 6 | all | 5 | 74 | %38 | Expert |
| 34 | **MRI Scanner** | `level-3040-hosp-mri-scanner.level.json` | 48×48 | 2304 | 6 | all | 5 | 58 | %33 | Expert |

### 3.47 School: okul (rafta)

School teması 24 bölüm: bir okulun eşyaları, kara tahtadan seksek oyununa, kolaydan uzmana
(`Tools/level-art/draw_school.py`, kaynaklar `LevelSources/school/`). Emojilerin kalemi (Pencil), boya kalemi (Crayon),
sırt çantası (Backpack), defteri (Notebook), kitapları (Books), abaküsü (Abacus), makası (Scissors) ve kebi (Graduation
Cap), Continents'ın küresi (Globe), Cars'ın okul otobüsü (School Bus), Buildings'in okul binası (Schoolhouse) ve
Professions'ın öğretmeni (Teacher) tekrar edilmedi; bölüm adları bütün temalarda tek. Bayrak direğindeki bayrak hiçbir
ülkenin bayrağı değil.

- **Tahta:** 48×48 (4 resim 48×36). Sınıf duvarının açık sarısı (`#f4ecc8`) üzerinde bir eşya; 2304 küp (48×36 olanlarda
  1728), 4–6 renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (20 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 4 resim 48×36 kaldı: Pencil
  Sharpener, Locker, Bookcase, Flagpole.
- **Renkler:** Çizim betiği bir resimde birbirine 40'tan yakın (RGB) iki renk bulursa durur.
- **Bölümler:** Kara tahta, sıra, okul zili, kalem kutusu, silgi, kalemtıraş, cetvel, iletki, gönye, yapıştırıcı,
  beslenme çantası, dolap, su matarası, alıştırma defteri, klasör, zımba, boya paleti, şövale, kitaplık, karne,
  altın yıldız, bayrak direği, seksek ve beher.
- **Çizim:** Yalnızca basit şekillerle; dışarıdan resim ve marka kullanılmadı.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, %100'den %33'e. Toys ve Letters'taki kural geçerli: hiçbir
  bölüm öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve school`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı Chalkboard.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Bead Abacus, Chalk Box, Rotating Letter Wheel, Half-Open Classroom
  Blinds, Class Calendar Pockets, Paper and Scissors Stand, Classroom Reading Rug, Felt Board Shapes, Audio Attendance
  Chart, Music Classroom Note Board), `LevelsToBeAdded/school/` paketinden; dosyaları raftakilerden sonraki
  numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%67); eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı
  kademede ikiden fazla bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Ruler** | `level-3041-school-ruler.level.json` | 48×48 | 2304 | 4 | all | 5 | 68 | %100 | Easy |
| 2 | **Paper and Scissors Stand** | `level-3771-school-paper-and-scissors-stand.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %100 | Easy |
| 3 | **Protractor** | `level-3042-school-protractor.level.json` | 48×48 | 2304 | 4 | all | 5 | 70 | %96 | Easy |
| 4 | **Set Square** | `level-3043-school-set-square.level.json` | 48×48 | 2304 | 4 | all | 5 | 68 | %96 | Easy |
| 5 | **Bead Abacus** | `level-3766-school-bead-abacus.level.json` | 48×36 | 1728 | 9 | all | 5 | 60 | %96 | Easy |
| 6 | **Chalk Box** | `level-3767-school-chalk-box.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 7 | **Rotating Letter Wheel** | `level-3768-school-rotating-letter-wheel.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %96 | Easy |
| 8 | **Half-Open Classroom Blinds** | `level-3769-school-half-open-classroom-blinds.level.json` | 48×36 | 1728 | 10 | all | 5 | 75 | %96 | Easy |
| 9 | **Classroom Reading Rug** | `level-3772-school-classroom-reading-rug.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 10 | **Felt Board Shapes** | `level-3773-school-felt-board-shapes.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 11 | **Music Classroom Note Board** | `level-3775-school-music-class-note-board.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 12 | **Glue Stick** | `level-3044-school-glue-stick.level.json` | 48×48 | 2304 | 4 | all | 5 | 69 | %92 | Easy |
| 13 | **Class Calendar Pockets** | `level-3770-school-class-calendar-pockets.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %92 | Easy |
| 14 | **Gold Star** | `level-3045-school-gold-star.level.json` | 48×48 | 2304 | 4 | all | 5 | 66 | %88 | Medium |
| 15 | **Chalkboard** | `level-3046-school-chalkboard.level.json` | 48×48 | 2304 | 5 | all | 5 | 61 | %88 | Medium |
| 16 | **School Bell** | `level-3047-school-school-bell.level.json` | 48×48 | 2304 | 5 | all | 5 | 75 | %83 | Medium |
| 17 | **Eraser** | `level-3048-school-eraser.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %79 | Medium |
| 18 | **Lunch Box** | `level-3049-school-lunch-box.level.json` | 48×48 | 2304 | 5 | all | 5 | 63 | %79 | Medium |
| 19 | **Water Bottle** | `level-3050-school-water-bottle.level.json` | 48×48 | 2304 | 5 | all | 5 | 74 | %75 | Medium |
| 20 | **Ring Binder** | `level-3051-school-ring-binder.level.json` | 48×48 | 2304 | 5 | all | 5 | 62 | %71 | Medium |
| 21 | **Stapler** | `level-3052-school-stapler.level.json` | 48×48 | 2304 | 5 | all | 5 | 61 | %71 | Medium |
| 22 | **Hopscotch** | `level-3053-school-hopscotch.level.json` | 48×48 | 2304 | 5 | all | 5 | 74 | %67 | Medium |
| 23 | **Audio Attendance Chart** | `level-3774-school-audio-attendance-chart.level.json` | 48×36 | 1728 | 12 | all | 5 | 65 | %67 | Medium |
| 24 | **Beaker** | `level-3054-school-beaker.level.json` | 48×48 | 2304 | 5 | all | 5 | 69 | %62 | Hard |
| 25 | **School Desk** | `level-3055-school-school-desk.level.json` | 48×48 | 2304 | 6 | all | 5 | 60 | %62 | Hard |
| 26 | **Pencil Case** | `level-3056-school-pencil-case.level.json` | 48×48 | 2304 | 6 | all | 5 | 73 | %58 | Hard |
| 27 | **Pencil Sharpener** | `level-3057-school-pencil-sharpener.level.json` | 48×36 | 1728 | 6 | all | 5 | 61 | %54 | Hard |
| 28 | **Locker** | `level-3058-school-locker.level.json` | 48×36 | 1728 | 6 | all | 5 | 72 | %54 | Hard |
| 29 | **Exercise Book** | `level-3059-school-exercise-book.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %50 | Hard |
| 30 | **Paint Palette** | `level-3060-school-paint-palette.level.json` | 48×48 | 2304 | 6 | all | 5 | 75 | %46 | Hard |
| 31 | **Easel** | `level-3061-school-easel.level.json` | 48×48 | 2304 | 6 | all | 5 | 75 | %46 | Hard |
| 32 | **Bookcase** | `level-3062-school-bookcase.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %42 | Expert |
| 33 | **Report Card** | `level-3063-school-report-card.level.json` | 48×48 | 2304 | 6 | all | 5 | 73 | %38 | Expert |
| 34 | **Flagpole** | `level-3064-school-flagpole.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %33 | Expert |

### 3.48 University: üniversite (rafta)

University teması 24 bölüm: bir üniversitenin şeyleri, diplomadan periyodik tabloya, kolaydan uzmana
(`Tools/level-art/draw_university.py`, kaynaklar `LevelSources/university/`). Emojilerin kebi (Graduation Cap),
mikroskobu (Microscope), laboratuvar önlüğü (Lab Coat), petri kabı (Petri Dish) ve gözlüğü (Goggles), Space'in teleskobu
(Telescope), Clocks'un saat kulesi (Clock Tower) ve kum saati (Hourglass), kütüphane (Library) ve School'un şövalesi
(Easel) tekrar edilmedi; bölüm adları bütün temalarda tek. Arma ve flama hiçbir gerçek üniversitenin adı, arması ya
da renkleri değil.

- **Tahta:** 48×48 (10 resim 48×36). Açık lavanta (`#e2def0`) üzerinde bir şey; 2304 küp (48×36 olanlarda 1728), 4–6
  renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (14 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 10 resim 48×36 kaldı:
  Graduation Gown, Laurel Wreath, College Pennant, Pipette, Lanyard, Lectern, Dormitory, Bunsen Burner, Projector
  Screen, Scientific Calculator.
- **Renkler:** Çizim betiği bir resimde birbirine 40'tan yakın (RGB) iki renk bulursa durur.
- **Bölümler:** Diploma, amfi, kürsü, mezuniyet cübbesi, kampüs kapısı, yurt, öğrenci kartı, tez, erlenmeyer,
  bunsen beki, molekül modeli, projeksiyon perdesi, defne çelengi, üniversite arması, masa lambası, bilimsel hesap
  makinesi, beyaz tahta, kampüs haritası, bisiklet park yeri, pipet, periyodik tablo, boyun askısı, duyuru panosu ve
  okul flaması.
- **Çizim:** Yalnızca basit şekillerle; dışarıdan resim ve marka kullanılmadı.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, %100'den %33'e. Toys ve Letters'taki kural geçerli: hiçbir
  bölüm öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve university`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı University Crest.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Specimen Transport Cart, Seminar Seating Plan, Campus Direction Board,
  Observatory Dome Console, Student Society Poster, Greenhouse Data Panel, Workshop Laser Table, Campus Rainwater
  Plan, Geology Field Bag, Campus Exhibition Corridor), `LevelsToBeAdded/university/` paketinden; dosyaları
  raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %96–%8); eski
  bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy
  olduğundan aynı kademede ikiden fazla bölüm yan yana gelebiliyor.
  Temayı artık bu eklemeden **Observatory Dome Console** (%8) kapatıyor.
  Medium zorluğu %46 ile bandının (%55–75) altında: denenen ayarların hiçbiri bantta tepsi vermedi (docs/DIFFICULTY.md).

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Thesis** | `level-3065-uni-thesis.level.json` | 48×48 | 2304 | 4 | all | 5 | 69 | %100 | Easy |
| 2 | **Graduation Gown** | `level-3066-uni-graduation-gown.level.json` | 48×36 | 1728 | 5 | all | 5 | 71 | %100 | Easy |
| 3 | **Laurel Wreath** | `level-3067-uni-laurel-wreath.level.json` | 48×36 | 1728 | 4 | all | 5 | 63 | %96 | Easy |
| 4 | **Diploma** | `level-3068-uni-diploma.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %96 | Easy |
| 5 | **Specimen Transport Cart** | `level-3776-uni-specimen-transport-cart.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 6 | **Seminar Seating Plan** | `level-3777-uni-seminar-seating-plan.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 7 | **Campus Direction Board** | `level-3778-uni-campus-direction-board.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 8 | **Student Society Poster** | `level-3780-uni-student-society-poster.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 9 | **Greenhouse Data Panel** | `level-3781-uni-greenhouse-data-panel.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 10 | **Workshop Laser Table** | `level-3782-uni-workshop-laser-table.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %96 | Easy |
| 11 | **Campus Rainwater Plan** | `level-3783-uni-campus-rainwater-plan.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 12 | **Campus Exhibition Corridor** | `level-3785-uni-campus-exhibition-corridor.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 13 | **Lecture Hall** | `level-3069-uni-lecture-hall.level.json` | 48×48 | 2304 | 5 | all | 5 | 62 | %92 | Easy |
| 14 | **Geology Field Bag** | `level-3784-uni-geology-field-bag.level.json` | 48×36 | 1728 | 13 | all | 5 | 65 | %92 | Easy |
| 15 | **Erlenmeyer Flask** | `level-3070-uni-erlenmeyer-flask.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %88 | Medium |
| 16 | **Bike Rack** | `level-3071-uni-bike-rack.level.json` | 48×48 | 2304 | 5 | all | 5 | 57 | %88 | Medium |
| 17 | **University Crest** | `level-3072-uni-university-crest.level.json` | 48×48 | 2304 | 5 | all | 5 | 66 | %83 | Medium |
| 18 | **Campus Gate** | `level-3073-uni-campus-gate.level.json` | 48×48 | 2304 | 6 | all | 5 | 74 | %79 | Medium |
| 19 | **College Pennant** | `level-3074-uni-college-pennant.level.json` | 48×36 | 1728 | 5 | all | 5 | 69 | %75 | Medium |
| 20 | **Pipette** | `level-3075-uni-pipette.level.json` | 48×36 | 1728 | 6 | all | 5 | 62 | %75 | Medium |
| 21 | **Lanyard** | `level-3076-uni-lanyard.level.json` | 48×36 | 1728 | 5 | all | 5 | 63 | %71 | Medium |
| 22 | **Lectern** | `level-3077-uni-lectern.level.json` | 48×36 | 1728 | 6 | all | 5 | 60 | %71 | Medium |
| 23 | **Dormitory** | `level-3078-uni-dormitory.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %67 | Medium |
| 24 | **Bunsen Burner** | `level-3079-uni-bunsen-burner.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %67 | Medium |
| 25 | **Student ID Card** | `level-3080-uni-student-id-card.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %62 | Hard |
| 26 | **Molecule Model** | `level-3081-uni-molecule-model.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %58 | Hard |
| 27 | **Projector Screen** | `level-3082-uni-projector-screen.level.json` | 48×36 | 1728 | 6 | all | 5 | 62 | %54 | Hard |
| 28 | **Desk Lamp** | `level-3083-uni-desk-lamp.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 71 | %54 | Hard |
| 29 | **Scientific Calculator** | `level-3084-uni-scientific-calculator.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %50 | Hard |
| 30 | **Whiteboard** | `level-3085-uni-whiteboard.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %46 | Hard |
| 31 | **Campus Map** | `level-3086-uni-campus-map.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %46 | Hard |
| 32 | **Periodic Table** | `level-3087-uni-periodic-table.level.json` | 48×48 | 2304 | 6 | all | 5 | 63 | %38 | Expert |
| 33 | **Noticeboard** | `level-3088-uni-noticeboard.level.json` | 48×48 | 2304 | 6 | all | 5 | 61 | %33 | Expert |
| 34 | **Observatory Dome Console** | `level-3779-uni-observatory-dome-console.level.json` | 48×36 | 1728 | 10 | all | 5 | 59 | %8 | Expert |

### 3.49 Factory: fabrika (rafta)

Factory teması 24 bölüm: bir fabrikanın şeyleri, yürüyen banttan boru vanasına, kolaydan uzmana
(`Tools/level-art/draw_factory.py`, kaynaklar `LevelSources/factory/`). Emojilerin fabrikası (Factory), dişlisi (Gear),
İngiliz anahtarı (Wrench), çekici (Hammer), varili (Oil Drum), alet kutusu (Toolbox) ve yeleği (Safety Vest),
Construction'ın forklifti (Forklift) ve baretı (Hard Hat), Robots'un robot kolu (Robot Arm) ve Computers'ın delikli
kartı (Punch Card) tekrar edilmedi; bölüm adları bütün temalarda tek. Hiçbir resimde marka ya da şirket logosu yok.

- **Tahta:** 48×48 (12 resim 48×36). Açık beton grisi (`#e6e1d6`) üzerinde bir şey; 2304 küp (48×36 olanlarda 1728), 5–6
  renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (12 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 12 resim 48×36 kaldı.
- **Renkler:** Çizim betiği bir resimde birbirine 40'tan yakın (RGB) iki renk bulursa durur.
- **Bölümler:** Yürüyen bant, şişeleme hattı, fabrika bacası, makara, transpalet, yağdanlık, karton koli, torna,
  matkap tezgâhı, örs, kaynak maskesi, basınç göstergesi, kontrol paneli, mesai saati, tavan vinci, pota, çelik
  rulo, depolama tankı, soğutma kulesi, konteyner, yükleme rampası, dikiş makinesi, kulaklık ve boru vanası.
- **Çizim:** Yalnızca basit şekillerle; dışarıdan resim ve marka kullanılmadı.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, %100'den %33'e. Toys ve Letters'taki kural geçerli: hiçbir
  bölüm öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve factory`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı Smokestack.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Foam Cutting Bench, Label Printing Drum, Transparent Mold Chamber,
  Paint-Line Hangers, Stamping Die, Oven Roller Line, Parts Counting Tray, Stacked Sieving Machine, Folding Carton
  Feed Line, Robot Inspection Cell), `LevelsToBeAdded/factory/` paketinden; dosyaları raftakilerden sonraki
  numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %96–%88); eski bölümlerin dosyaları
  ve kendi aralarındaki sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı kademede
  ikiden fazla bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Conveyor Belt** | `level-3089-fac-conveyor-belt.level.json` | 48×36 | 1728 | 5 | all | 5 | 69 | %100 | Easy |
| 2 | **Pallet Jack** | `level-3090-fac-pallet-jack.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %96 | Easy |
| 3 | **Oil Can** | `level-3091-fac-oil-can.level.json` | 48×48 | 2304 | 5 | all | 5 | 66 | %96 | Easy |
| 4 | **Foam Cutting Bench** | `level-3786-fac-foam-cutting-bench.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 5 | **Transparent Mold Chamber** | `level-3788-fac-transparent-mold-chamber.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 6 | **Paint-Line Hangers** | `level-3789-fac-paint-line-hangers.level.json` | 48×36 | 1728 | 13 | all | 5 | 67 | %96 | Easy |
| 7 | **Stamping Die** | `level-3790-fac-stamping-die.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 8 | **Oven Roller Line** | `level-3791-fac-oven-roller-line.level.json` | 48×36 | 1728 | 9 | all | 5 | 58 | %96 | Easy |
| 9 | **Parts Counting Tray** | `level-3792-fac-parts-counting-tray.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 10 | **Stacked Sieving Machine** | `level-3793-fac-stacked-sieving-machine.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 11 | **Folding Carton Feed Line** | `level-3794-fac-folding-carton-feed-line.level.json` | 48×36 | 1728 | 13 | all | 5 | 71 | %96 | Easy |
| 12 | **Robot Inspection Cell** | `level-3795-fac-robot-inspection-cell.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 13 | **Cardboard Box** | `level-3092-fac-cardboard-box.level.json` | 48×48 | 2304 | 5 | all | 5 | 70 | %92 | Easy |
| 14 | **Welding Mask** | `level-3093-fac-welding-mask.level.json` | 48×48 | 2304 | 5 | all | 5 | 66 | %88 | Medium |
| 15 | **Steel Coil** | `level-3094-fac-steel-coil.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %88 | Medium |
| 16 | **Label Printing Drum** | `level-3787-fac-label-printing-drum.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %88 | Medium |
| 17 | **Ear Defenders** | `level-3095-fac-ear-defenders.level.json` | 48×48 | 2304 | 5 | all | 5 | 77 | %83 | Medium |
| 18 | **Bottling Line** | `level-3096-fac-bottling-line.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %79 | Medium |
| 19 | **Smokestack** | `level-3097-fac-smokestack.level.json` | 48×36 | 1728 | 6 | all | 5 | 62 | %79 | Medium |
| 20 | **Pulley** | `level-3098-fac-pulley.level.json` | 48×36 | 1728 | 6 | all | 5 | 62 | %75 | Medium |
| 21 | **Lathe** | `level-3099-fac-lathe.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %71 | Medium |
| 22 | **Drill Press** | `level-3100-fac-drill-press.level.json` | 48×36 | 1728 | 6 | all | 5 | 60 | %71 | Medium |
| 23 | **Anvil** | `level-3101-fac-anvil.level.json` | 48×36 | 1728 | 6 | all | 5 | 58 | %67 | Medium |
| 24 | **Cooling Tower** | `level-3102-fac-cooling-tower.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %67 | Medium |
| 25 | **Pressure Gauge** | `level-3103-fac-pressure-gauge.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %62 | Hard |
| 26 | **Control Panel** | `level-3104-fac-control-panel.level.json` | 48×36 | 1728 | 6 | all | 5 | 53 | %62 | Hard |
| 27 | **Time Clock** | `level-3105-fac-time-clock.level.json` | 48×36 | 1728 | 6 | all | 5 | 58 | %58 | Hard |
| 28 | **Overhead Crane** | `level-3106-fac-overhead-crane.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 68 | %54 | Hard |
| 29 | **Crucible** | `level-3107-fac-crucible.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 69 | %54 | Hard |
| 30 | **Storage Tank** | `level-3108-fac-storage-tank.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %50 | Hard |
| 31 | **Shipping Container** | `level-3109-fac-shipping-container.level.json` | 48×48 | 2304 | 6 | all | 5 | 62 | %46 | Hard |
| 32 | **Loading Dock** | `level-3110-fac-loading-dock.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %42 | Expert |
| 33 | **Sewing Machine** | `level-3111-fac-sewing-machine.level.json` | 48×36 | 1728 | 6 | all | 5 | 61 | %38 | Expert |
| 34 | **Pipe Valve** | `level-3112-fac-pipe-valve.level.json` | 48×48 | 2304 | 6 | all | 5 | 77 | %33 | Expert |

### 3.50 Airport: havaalanı (rafta)

Airport teması 24 bölüm: bir havaalanının şeyleri, biniş kartından can yeleğine, kolaydan uzmana
(`Tools/level-art/draw_airport.py`, kaynaklar `LevelSources/airport/`). Emojilerin bavulu (Luggage), bagaj alımı
(Baggage Claim), pasaport kontrolü (Passport Control), gümrüğü (Customs) ve uçağı (Airplane), Aircraft'ın kontrol
kulesi (Control Tower), yolcu uçağı (Airliner) ve helikopteri (Helicopter) ve Weather'ın rüzgâr tulumu (Windsock)
tekrar edilmedi; bölüm adları bütün temalarda tek. Hiçbir resimde havayolu adı, logosu ya da boyası yok; pasaporttaki
arma hiçbir ülkenin değil.

- **Tahta:** 48×48 (11 resim 48×36). Açık gök mavisi (`#dbe9f4`) üzerinde bir şey (uçak penceresinde kabin duvarı bütün
  tahtayı kaplıyor); 2304 küp (48×36 olanlarda 1728), 4–6 renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (13 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 11 resim 48×36 kaldı.
- **Renkler:** Çizim betiği bir resimde birbirine 40'tan yakın (RGB) iki renk bulursa durur.
- **Bölümler:** Biniş kartı, kalkış panosu, pasaport, X-ışını tarayıcı, metal dedektörü, yolcu köprüsü, pist, bagaj
  traktörü, bagaj arabası, uçak çekici, yönlendirme çubukları, radar ekranı, check-in bankosu, boyun yastığı, bavul
  etiketi, uçak merdiveni, hangar, jet motoru, emniyet kemeri işareti, ikram arabası, uçak yemeği, oksijen maskesi, uçak
  penceresi ve can yeleği.
- **Çizim:** Yalnızca basit şekillerle; dışarıdan resim ve marka kullanılmadı.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, %100'den %33'e. Toys ve Letters'taki kural geçerli: hiçbir
  bölüm öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve airport`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı Boarding Pass.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Apron Markings, Baggage Sorting Carousel, Priority Access Gates, Runway
  Turnoff Lights, Flight Map Display, Aircraft Stand Alignment Panel, Terminal Moving Walkways, Aircraft Fuel Service
  Truck, Boarding Lounge Seating, Runway Observation Terrace), `LevelsToBeAdded/airport/` paketinden; dosyaları
  raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%92);
  eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy
  olduğundan aynı kademede ikiden fazla bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Marshalling Wands** | `level-3113-apt-marshalling-wands.level.json` | 48×48 | 2304 | 4 | all | 5 | 69 | %100 | Easy |
| 2 | **Runway** | `level-3114-apt-runway.level.json` | 48×36 | 1728 | 5 | all | 5 | 69 | %100 | Easy |
| 3 | **Boarding Lounge Seating** | `level-3804-apt-boarding-lounge-seating.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %100 | Easy |
| 4 | **Neck Pillow** | `level-3115-apt-neck-pillow.level.json` | 48×48 | 2304 | 4 | all | 5 | 61 | %96 | Easy |
| 5 | **Luggage Tag** | `level-3116-apt-luggage-tag.level.json` | 48×48 | 2304 | 4 | all | 5 | 67 | %96 | Easy |
| 6 | **Apron Markings** | `level-3796-apt-apron-markings.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 7 | **Baggage Sorting Carousel** | `level-3797-apt-baggage-sorting-carousel.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 8 | **Priority Access Gates** | `level-3798-apt-priority-access-gates.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 9 | **Runway Turnoff Lights** | `level-3799-apt-runway-turnoff-lights.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 10 | **Flight Map Display** | `level-3800-apt-flight-map-display.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 11 | **Terminal Moving Walkways** | `level-3802-apt-terminal-moving-walkways.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %96 | Easy |
| 12 | **Aircraft Fuel Service Truck** | `level-3803-apt-aircraft-fuel-service-truck.level.json` | 48×36 | 1728 | 11 | all | 5 | 75 | %96 | Easy |
| 13 | **Runway Observation Terrace** | `level-3805-apt-rooftop-runway-observation-terrace.level.json` | 48×36 | 1728 | 14 | all | 5 | 65 | %96 | Easy |
| 14 | **Boarding Pass** | `level-3117-apt-boarding-pass.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %92 | Easy |
| 15 | **Aircraft Stand Alignment Panel** | `level-3801-apt-aircraft-stand-alignment-panel.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %92 | Easy |
| 16 | **Passport** | `level-3118-apt-passport.level.json` | 48×48 | 2304 | 5 | all | 5 | 72 | %88 | Medium |
| 17 | **Radar Screen** | `level-3119-apt-radar-screen.level.json` | 48×36 | 1728 | 5 | all | 5 | 60 | %83 | Medium |
| 18 | **Boarding Stairs** | `level-3120-apt-boarding-stairs.level.json` | 48×36 | 1728 | 5 | all | 5 | 59 | %79 | Medium |
| 19 | **Airplane Window** | `level-3121-apt-airplane-window.level.json` | 48×48 | 2304 | 5 | all | 5 | 70 | %79 | Medium |
| 20 | **Departure Board** | `level-3122-apt-departure-board.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %75 | Medium |
| 21 | **Pushback Tug** | `level-3123-apt-pushback-tug.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %75 | Medium |
| 22 | **X-Ray Scanner** | `level-3124-apt-x-ray-scanner.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %71 | Medium |
| 23 | **Metal Detector** | `level-3125-apt-metal-detector.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %71 | Medium |
| 24 | **Jet Bridge** | `level-3126-apt-jet-bridge.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %67 | Medium |
| 25 | **Baggage Tractor** | `level-3127-apt-baggage-tractor.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 69 | %67 | Medium |
| 26 | **Luggage Trolley** | `level-3128-apt-luggage-trolley.level.json` | 48×48 | 2304 | 6 | all | 5 | 61 | %62 | Hard |
| 27 | **Check-in Desk** | `level-3129-apt-check-in-desk.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %54 | Hard |
| 28 | **Hangar** | `level-3130-apt-hangar.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %54 | Hard |
| 29 | **Jet Engine** | `level-3131-apt-jet-engine.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %50 | Hard |
| 30 | **Seat Belt Sign** | `level-3132-apt-seat-belt-sign.level.json` | 48×48 | 2304 | 6 | all | 5 | 77 | %46 | Hard |
| 31 | **Drinks Trolley** | `level-3133-apt-drinks-trolley.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %46 | Hard |
| 32 | **In-Flight Meal** | `level-3134-apt-inflight-meal.level.json` | 48×48 | 2304 | 6 | all | 5 | 73 | %42 | Expert |
| 33 | **Oxygen Mask** | `level-3135-apt-oxygen-mask.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %42 | Expert |
| 34 | **Life Vest** | `level-3136-apt-life-vest.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %33 | Expert |

### 3.51 Library: kütüphane (rafta)

Library teması 24 bölüm: bir kütüphanenin şeyleri, kütüphane kartından self-servis ödünç makinesine, kolaydan uzmana
(`Tools/level-art/draw_library.py`, kaynaklar `LevelSources/library/`). Emojilerin kitapları (Books), açık kitabı
(Open Book), kitap ayracı (Bookmark), parşömeni (Scroll), gözlüğü (Glasses), gazetesi (Newspaper) ve kart dizini (Card
Index), Buildings'in kütüphanesi (Library), University'nin masa lambası (Desk Lamp) ve Retro'nun daktilosu (Typewriter)
tekrar edilmedi; bölüm adları bütün temalarda tek. Hiçbir resimde yayınevi ya da kütüphane adı, logosu ya da amblemi
yok.

- **Tahta:** 48×48 (9 resim 48×36). Açık adaçayı yeşili (`#d5e3cf`) üzerinde bir şey; 2304 küp (48×36 olanlarda 1728),
  5–6 renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (15 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 9 resim 48×36 kaldı: Quiet
  Sign, Bean Bag, Card Catalog, Bookshelf, Quill and Inkwell, Book Cart, Circulation Desk, Pop-Up Book, Rare Book.
- **Renkler:** Çizim betiği bir resimde birbirine 40'tan yakın (RGB) iki renk bulursa durur.
- **Bölümler:** Kütüphane kartı, atlas, tarih damgası, okuma koltuğu, çalışma bölmesi, sessizlik levhası, kitap kurdu,
  armut koltuk, kart katalog dolabı, kitaplık, kitap desteği, kitap iade kutusu, tüy kalem ve hokka, kitap arabası,
  sözlük, çizgi roman, ödünç verme bankosu, barkod okuyucu, dergilik, mikrofilm okuyucu, pop-up kitap, nadir kitap,
  tezhipli el yazması ve self-servis ödünç makinesi.
- **Çizim:** Yalnızca basit şekillerle; dışarıdan resim ve marka kullanılmadı.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, %100'den %33'e. Toys ve Letters'taki kural geçerli: hiçbir
  bölüm öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve library`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı Bookshelf.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Bookshelf Dividers, Catalog Letter Blocks, Children’s Corner Cushions,
  Rotating Book Display, Rare Book Cradle, Multi-Arm Reading Lamp, Shelf Aisle Wall Plan, Deep Shelf Ladder, Book
  Preservation Box, Book Return Conveyor), `LevelsToBeAdded/library/` paketinden; dosyaları raftakilerden sonraki
  numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%88); eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı
  kademede ikiden fazla bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Library Card** | `level-3138-lib-library-card.level.json` | 48×48 | 2304 | 5 | all | 5 | 70 | %100 | Easy |
| 2 | **Multi-Arm Reading Lamp** | `level-3811-lib-multi-arm-reading-lamp.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %100 | Easy |
| 3 | **Atlas** | `level-3139-lib-atlas.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %96 | Easy |
| 4 | **Date Stamp** | `level-3140-lib-date-stamp.level.json` | 48×48 | 2304 | 5 | all | 5 | 60 | %96 | Easy |
| 5 | **Catalog Letter Blocks** | `level-3807-lib-catalog-letter-blocks.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 6 | **Rotating Book Display** | `level-3809-lib-rotating-book-display.level.json` | 48×36 | 1728 | 13 | all | 5 | 71 | %96 | Easy |
| 7 | **Rare Book Cradle** | `level-3810-lib-rare-book-cradle.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %96 | Easy |
| 8 | **Deep Shelf Ladder** | `level-3813-lib-deep-shelf-ladder.level.json` | 48×36 | 1728 | 11 | all | 5 | 57 | %96 | Easy |
| 9 | **Book Preservation Box** | `level-3814-lib-book-preservation-box.level.json` | 48×36 | 1728 | 9 | all | 5 | 59 | %96 | Easy |
| 10 | **Book Return Conveyor** | `level-3815-lib-book-return-conveyor.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 11 | **Reading Chair** | `level-3141-lib-reading-chair.level.json` | 48×48 | 2304 | 5 | all | 5 | 61 | %92 | Easy |
| 12 | **Children’s Corner Cushions** | `level-3808-lib-childrens-corner-cushions.level.json` | 48×36 | 1728 | 14 | all | 5 | 71 | %92 | Easy |
| 13 | **Shelf Aisle Wall Plan** | `level-3812-lib-shelf-aisle-wall-plan.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %92 | Easy |
| 14 | **Study Carrel** | `level-3142-lib-study-carrel.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %88 | Medium |
| 15 | **Quiet Sign** | `level-3143-lib-quiet-sign.level.json` | 48×36 | 1728 | 5 | all | 5 | 62 | %88 | Medium |
| 16 | **Bookshelf Dividers** | `level-3806-lib-bookshelf-dividers.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %88 | Medium |
| 17 | **Bookworm** | `level-3144-lib-bookworm.level.json` | 48×48 | 2304 | 5 | all | 5 | 70 | %83 | Medium |
| 18 | **Bean Bag** | `level-3145-lib-bean-bag.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %79 | Medium |
| 19 | **Card Catalog** | `level-3146-lib-card-catalog.level.json` | 48×36 | 1728 | 5 | all | 5 | 58 | %79 | Medium |
| 20 | **Bookshelf** | `level-3147-lib-bookshelf.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %75 | Medium |
| 21 | **Bookends** | `level-3148-lib-bookends.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %71 | Medium |
| 22 | **Book Drop** | `level-3149-lib-book-drop.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %71 | Medium |
| 23 | **Quill and Inkwell** | `level-3150-lib-quill-and-inkwell.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %67 | Medium |
| 24 | **Book Cart** | `level-3151-lib-book-cart.level.json` | 48×36 | 1728 | 6 | all | 5 | 60 | %62 | Hard |
| 25 | **Dictionary** | `level-3152-lib-dictionary.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %62 | Hard |
| 26 | **Comic Book** | `level-3153-lib-comic-book.level.json` | 48×48 | 2304 | 6 | all | 5 | 74 | %58 | Hard |
| 27 | **Circulation Desk** | `level-3154-lib-circulation-desk.level.json` | 48×36 | 1728 | 6 | all | 5 | 71 | %54 | Hard |
| 28 | **Barcode Scanner** | `level-3155-lib-barcode-scanner.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %54 | Hard |
| 29 | **Magazine Rack** | `level-3156-lib-magazine-rack.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %50 | Hard |
| 30 | **Microfilm Reader** | `level-3157-lib-microfilm-reader.level.json` | 48×48 | 2304 | 6 | all | 5 | 61 | %46 | Hard |
| 31 | **Pop-Up Book** | `level-3158-lib-pop-up-book.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %42 | Expert |
| 32 | **Rare Book** | `level-3159-lib-rare-book.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %42 | Expert |
| 33 | **Illuminated Manuscript** | `level-3160-lib-illuminated-manuscript.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %38 | Expert |
| 34 | **Self-Checkout** | `level-3161-lib-self-checkout.level.json` | 48×48 | 2304 | 6 | all | 5 | 61 | %33 | Expert |

### 3.52 Museum: müze (rafta)

Museum teması 24 bölüm: bir müzenin şeyleri, çivi yazılı tabletten gramofona, kolaydan uzmana
(`Tools/level-art/draw_museum.py`, kaynaklar `LevelSources/museum/`). Emojilerin amforası (Amphora), giriş biletleri
(Admission Tickets), çerçeveli resmi (Framed Picture), hazine sandığı (Treasure Chest) ve aynası (Mirror), Halloween'in
mumyası (Mummy) ve iskeleti (Skeleton), Dinosaurs'un ammoniti (Ammonite), Architecture'ın Yunan tapınağı (Greek Temple)
ve zafer takı (Triumphal Arch), Buildings'in müzesi (Museum), Clocks'un cep saati (Pocket Watch), Gifts'in müzik kutusu
(Music Box), School'un şövalesi (Easel), Land Vehicles'ın bisikleti (Bicycle) ve Amusement Park'ın sarkaç salıncağı
(Pendulum Ride) tekrar edilmedi; bölüm adları bütün temalarda tek. Hiçbir resimde müze adı, logosu ya da amblemi yok;
hiçbiri gerçek bir sanat eserinin kopyası değil.

- **Tahta:** 48×48 (13 resim 48×36). Açık leylak rengi galeri duvarı (`#e6dce6`) üzerinde bir şey; 2304 küp (48×36
  olanlarda 1728), 4–6 renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (11 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 13 resim 48×36 kaldı.
- **Renkler:** Çizim betiği bir resimde birbirine 40'tan yakın (RGB) iki renk bulursa durur.
- **Bölümler:** Çivi yazılı tablet, armiller küre, kadife bariyer ipi, zırh takımı, lahit, sesli rehber, asılı mobil,
  duvar halısı, mağara resmi, İon sütunu, skarabe muska, hiyeroglifler, trilobit, usturlap, Foucault sarkacı, çıkrık,
  mozaik, göktaşı, böcek koleksiyonu, dokuma tezgâhı, sekstant, Tesla bobini, galeri bankı ve gramofon.
- **Çizim:** Yalnızca basit şekillerle; dışarıdan resim ve marka kullanılmadı.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, %100'den %29'a. Toys ve Letters'taki kural geçerli: hiçbir
  bölüm öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve museum`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı Suit of Armor.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Ceramic Fragment Reconstruction, Plaster Frieze Panel, Coin Drawer,
  Spectrum Display Filter, Carved Stone Seal, Shadow Play Display, Manuscript Page Layout, Miniature Building Model,
  Restoration Task Lamp, Mechanical Figure Display), `LevelsToBeAdded/museum/` paketinden; dosyaları raftakilerden
  sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %96–%88); eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı
  kademede ikiden fazla bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Cuneiform Tablet** | `level-3162-mus-cuneiform-tablet.level.json` | 48×48 | 2304 | 4 | all | 5 | 70 | %100 | Easy |
| 2 | **Armillary Sphere** | `level-3163-mus-armillary-sphere.level.json` | 48×36 | 1728 | 4 | all | 5 | 68 | %96 | Easy |
| 3 | **Velvet Rope** | `level-3164-mus-velvet-rope.level.json` | 48×36 | 1728 | 5 | all | 5 | 64 | %96 | Easy |
| 4 | **Ceramic Fragment Reconstruction** | `level-3816-mus-ceramic-fragment-reconstruction.level.json` | 48×36 | 1728 | 7 | all | 5 | 73 | %96 | Easy |
| 5 | **Plaster Frieze Panel** | `level-3817-mus-plaster-frieze-panel.level.json` | 48×36 | 1728 | 7 | all | 5 | 63 | %96 | Easy |
| 6 | **Coin Drawer** | `level-3818-mus-coin-drawer.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %96 | Easy |
| 7 | **Spectrum Display Filter** | `level-3819-mus-spectrum-display-filter.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 8 | **Carved Stone Seal** | `level-3820-mus-carved-stone-seal.level.json` | 48×36 | 1728 | 7 | all | 5 | 67 | %96 | Easy |
| 9 | **Shadow Play Display** | `level-3821-mus-shadow-play-display.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %96 | Easy |
| 10 | **Miniature Building Model** | `level-3823-mus-miniature-building-model.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 11 | **Restoration Task Lamp** | `level-3824-mus-restoration-task-lamp.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 12 | **Suit of Armor** | `level-3165-mus-suit-of-armor.level.json` | 48×36 | 1728 | 5 | all | 5 | 66 | %92 | Easy |
| 13 | **Sarcophagus** | `level-3166-mus-sarcophagus.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %92 | Easy |
| 14 | **Mechanical Figure Display** | `level-3825-mus-mechanical-figure-display.level.json` | 48×36 | 1728 | 12 | all | 5 | 65 | %92 | Easy |
| 15 | **Audio Guide** | `level-3167-mus-audio-guide.level.json` | 48×48 | 2304 | 5 | all | 5 | 72 | %88 | Medium |
| 16 | **Hanging Mobile** | `level-3168-mus-hanging-mobile.level.json` | 48×36 | 1728 | 5 | all | 5 | 69 | %88 | Medium |
| 17 | **Manuscript Page Layout** | `level-3822-mus-manuscript-page-layout.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %88 | Medium |
| 18 | **Tapestry** | `level-3169-mus-tapestry.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %83 | Medium |
| 19 | **Cave Painting** | `level-3170-mus-cave-painting.level.json` | 48×48 | 2304 | 5 | all | 5 | 65 | %79 | Medium |
| 20 | **Ionic Column** | `level-3171-mus-ionic-column.level.json` | 48×36 | 1728 | 5 | all | 5 | 66 | %75 | Medium |
| 21 | **Scarab Amulet** | `level-3172-mus-scarab-amulet.level.json` | 48×48 | 2304 | 5 | all | 5 | 66 | %71 | Medium |
| 22 | **Hieroglyphs** | `level-3173-mus-hieroglyphs.level.json` | 48×48 | 2304 | 5 | all | 5 | 71 | %71 | Medium |
| 23 | **Trilobite** | `level-3174-mus-trilobite.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %67 | Medium |
| 24 | **Astrolabe** | `level-3175-mus-astrolabe.level.json` | 48×36 | 1728 | 5 | all | 5 | 61 | %62 | Hard |
| 25 | **Foucault Pendulum** | `level-3176-mus-foucault-pendulum.level.json` | 48×36 | 1728 | 6 | all | 5 | 71 | %62 | Hard |
| 26 | **Spinning Wheel** | `level-3177-mus-spinning-wheel.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %58 | Hard |
| 27 | **Mosaic** | `level-3178-mus-mosaic.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %58 | Hard |
| 28 | **Meteorite** | `level-3179-mus-meteorite.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %54 | Hard |
| 29 | **Insect Collection** | `level-3180-mus-insect-collection.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %54 | Hard |
| 30 | **Weaving Loom** | `level-3181-mus-weaving-loom.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %46 | Hard |
| 31 | **Sextant** | `level-3182-mus-sextant.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %46 | Hard |
| 32 | **Tesla Coil** | `level-3183-mus-tesla-coil.level.json` | 48×36 | 1728 | 6 | all | 5 | 74 | %42 | Expert |
| 33 | **Gallery Bench** | `level-3184-mus-gallery-bench.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 70 | %38 | Expert |
| 34 | **Gramophone** | `level-3185-mus-gramophone.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %29 | Expert |

### 3.53 Hotel: otel (rafta)

Hotel teması 24 bölüm: bir otelin şeyleri, oda numarasından pantolon presine, kolaydan uzmana
(`Tools/level-art/draw_hotel.py`, kaynaklar `LevelSources/hotel/`). Emojilerin oteli (Hotel), resepsiyon zili (Bellhop
Bell), yatağı (Bed), kapısı (Door), anahtarı (Key), asansörü (Elevator), duşu (Shower), sabunu (Soap) ve yüzme havuzu
(Swimming Pool), Traffic Signs'ın otel levhası (Hotel Sign), Airport'un bagaj arabası (Luggage Trolley) ve check-in
bankosu (Check-in Desk), Library'nin ödünç verme bankosu (Circulation Desk) ve Kitchenware'in su ısıtıcısı (Kettle)
tekrar edilmedi; bölüm adları bütün temalarda tek. Hiçbir resimde otel adı, logosu ya da amblemi yok.

- **Tahta:** 48×48 (16 resim 48×36). Açık şeftali rengi (`#f1e0d2`) üzerinde bir şey; 2304 küp (48×36 olanlarda 1728),
  4–6 renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (8 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 16 resim 48×36 kaldı.
- **Renkler:** Çizim betiği bir resimde birbirine 40'tan yakın (RGB) iki renk bulursa durur.
- **Bölümler:** Oda numarası, döner kapı, bornoz, terlikler, rulo havlular, şezlong, yastık şekeri, oda servisi tepsisi,
  saç kurutma makinesi, ütü masası, avize, elbise askısı, jakuzi, kartlı kapı kilidi, rahatsız etmeyin kartı, anahtar
  dolabı, minibar, banyo ürünleri, buz kovası, oda kasası, bavul sehpası, komodin, ısıtmalı servis kabı ve pantolon
  presi.
- **Çizim:** Yalnızca basit şekillerle; dışarıdan resim ve marka kullanılmadı.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, %100'den %33'e. Toys ve Letters'taki kural geçerli: hiçbir
  bölüm öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve hotel`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı Do Not Disturb Sign.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Room Number Wall Index, Floor Plan Foldout Brochure, Miniature Soap
  Basket, Suite Key Envelope, Lobby Umbrella Stand, Luggage Weighing Area, Quiet Vestibule Sign, Reception Mail
  Cubbies, Elevator Button Array, Rooftop Garden Floor Plan), `LevelsToBeAdded/hotel/` paketinden; dosyaları
  raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %96–%79);
  eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy
  olduğundan aynı kademede ikiden fazla bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Room Number** | `level-3186-htl-room-number.level.json` | 48×36 | 1728 | 4 | all | 5 | 67 | %100 | Easy |
| 2 | **Revolving Door** | `level-3187-htl-revolving-door.level.json` | 48×36 | 1728 | 5 | all | 5 | 68 | %96 | Easy |
| 3 | **Bathrobe** | `level-3188-htl-bathrobe.level.json` | 48×36 | 1728 | 5 | all | 5 | 62 | %96 | Easy |
| 4 | **Floor Plan Foldout Brochure** | `level-3827-htl-floor-plan-foldout-brochure.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 5 | **Miniature Soap Basket** | `level-3828-htl-miniature-soap-basket.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %96 | Easy |
| 6 | **Suite Key Envelope** | `level-3829-htl-suite-key-envelope.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %96 | Easy |
| 7 | **Lobby Umbrella Stand** | `level-3830-htl-lobby-umbrella-stand.level.json` | 48×36 | 1728 | 14 | all | 5 | 68 | %96 | Easy |
| 8 | **Luggage Weighing Area** | `level-3831-htl-luggage-weighing-area.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 9 | **Quiet Vestibule Sign** | `level-3832-htl-quiet-vestibule-sign.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 10 | **Reception Mail Cubbies** | `level-3833-htl-reception-mail-cubbies.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 11 | **Elevator Button Array** | `level-3834-htl-elevator-button-array.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 12 | **Rooftop Garden Floor Plan** | `level-3835-htl-rooftop-garden-floor-plan.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 13 | **Slippers** | `level-3189-htl-slippers.level.json` | 48×48 | 2304 | 5 | all | 5 | 61 | %92 | Easy |
| 14 | **Rolled Towels** | `level-3190-htl-rolled-towels.level.json` | 48×36 | 1728 | 5 | all | 5 | 66 | %88 | Medium |
| 15 | **Sun Lounger** | `level-3191-htl-sun-lounger.level.json` | 48×48 | 2304 | 6 | sides | 5 | 63 | %88 | Medium |
| 16 | **Pillow Mint** | `level-3192-htl-pillow-mint.level.json` | 48×48 | 2304 | 5 | all | 5 | 65 | %83 | Medium |
| 17 | **Room Service Tray** | `level-3193-htl-room-service-tray.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %83 | Medium |
| 18 | **Hair Dryer** | `level-3194-htl-hair-dryer.level.json` | 48×36 | 1728 | 5 | all | 5 | 70 | %79 | Medium |
| 19 | **Ironing Board** | `level-3195-htl-ironing-board.level.json` | 48×36 | 1728 | 5 | all | 5 | 70 | %79 | Medium |
| 20 | **Room Number Wall Index** | `level-3826-htl-room-number-wall-index.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %79 | Medium |
| 21 | **Chandelier** | `level-3196-htl-chandelier.level.json` | 48×36 | 1728 | 5 | all | 5 | 72 | %75 | Medium |
| 22 | **Clothes Hanger** | `level-3197-htl-clothes-hanger.level.json` | 48×36 | 1728 | 5 | all | 5 | 72 | %71 | Medium |
| 23 | **Hot Tub** | `level-3198-htl-hot-tub.level.json` | 48×36 | 1728 | 5 | all | 5 | 64 | %71 | Medium |
| 24 | **Key Card Lock** | `level-3199-htl-key-card-lock.level.json` | 48×36 | 1728 | 6 | all | 5 | 71 | %67 | Medium |
| 25 | **Do Not Disturb Sign** | `level-3200-htl-do-not-disturb-sign.level.json` | 48×36 | 1728 | 6 | all | 5 | 74 | %62 | Hard |
| 26 | **Key Rack** | `level-3201-htl-key-rack.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %62 | Hard |
| 27 | **Minibar** | `level-3202-htl-minibar.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %58 | Hard |
| 28 | **Toiletries** | `level-3203-htl-toiletries.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %54 | Hard |
| 29 | **Ice Bucket** | `level-3204-htl-ice-bucket.level.json` | 48×36 | 1728 | 6 | all | 5 | 60 | %54 | Hard |
| 30 | **Room Safe** | `level-3205-htl-room-safe.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %50 | Hard |
| 31 | **Luggage Rack** | `level-3206-htl-luggage-rack.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %46 | Hard |
| 32 | **Nightstand** | `level-3207-htl-nightstand.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %42 | Expert |
| 33 | **Chafing Dish** | `level-3208-htl-chafing-dish.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %38 | Expert |
| 34 | **Trouser Press** | `level-3209-htl-trouser-press.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %33 | Expert |

### 3.54 Puzzles: bulmacalar (rafta)

Puzzles teması 24 bölüm: bulmacalar, çengel bulmacadan sayı piramidine, kolaydan uzmana
(`Tools/level-art/draw_puzzles.py`, kaynaklar `LevelSources/puzzles/`). Emojilerin yapboz parçası (Puzzle Piece) ve soru
işaretleri, Toys'un zeka küpü (Puzzle Cube) tekrar edilmedi; bölüm adları bütün temalarda tek. Hiçbir resimde marka,
logo ya da bir kitaptan veya oyundan alınmış bulmaca yok: ızgaralar, harfler ve rakamlar betiğin kendi küçük yazı
tipiyle çizildi.

- **Tahta:** 48×48 (9 resim 48×36). Açık pembe (`#f7dde6`) üzerinde bir bulmaca (nonogramın sayfası tahtanın tamamını
  kaplıyor); 2304 küp (48×36 olanlarda 1728), 4–6 renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (15 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 9 resim 48×36 kaldı:
  Crossword, Nonogram, Sudoku, Sliding Tile Puzzle, Peg Solitaire, Jigsaw Box, Secret Box, Word Search, Connect the
  Dots.
- **Renkler:** Çizim betiği bir resimde birbirine 40'tan yakın (RGB) iki renk bulursa durur.
- **Bölümler:** Çengel bulmaca, nonogram, kibrit çöpü bulmacası, para üçgeni, köprü bulmacası, sudoku, labirent,
  kaydırmalı sayı bulmacası, pentomino, tek taş, tel bulmaca, geçmeli tahta bulmaca, yapboz kutusu, boru bulmacası,
  sırlı kutu, bilmece tomarı, at turu, tangram, Hanoi kulesi, kelime avı, noktaları birleştirme, farkı bulma, su
  sıralama bulmacası ve sayı piramidi.
- **Çizim:** Yalnızca basit şekillerle; dışarıdan resim ve marka kullanılmadı.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, %100'den %33'e. Toys ve Letters'taki kural geçerli: hiçbir
  bölüm öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve puzzles`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı Jigsaw Box.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Color Domino Chain, Nine Men's Morris Rings, Letter Rotation Wheel,
  Folding Cube Net, Island Edge Matching, Pentagram Paths in a Square, Toy Color Wheel Lock, Number to Shape Chain,
  Light Reflection Puzzle, Pattern Continuation Strips), `LevelsToBeAdded/puzzles/` paketinden; dosyaları
  raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %96–%79);
  eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy
  olduğundan aynı kademede ikiden fazla bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Crossword** | `level-3210-pzl-crossword.level.json` | 48×36 | 1728 | 4 | all | 5 | 63 | %100 | Easy |
| 2 | **Nonogram** | `level-3211-pzl-nonogram.level.json` | 48×36 | 1728 | 4 | all | 5 | 62 | %96 | Easy |
| 3 | **Matchstick Puzzle** | `level-3212-pzl-matchstick-puzzle.level.json` | 48×48 | 2304 | 4 | all | 5 | 67 | %96 | Easy |
| 4 | **Nine Men's Morris Rings** | `level-3837-pzl-nine-mens-morris.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %96 | Easy |
| 5 | **Letter Rotation Wheel** | `level-3838-pzl-letter-wheel.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 6 | **Pentagram Paths in a Square** | `level-3841-pzl-pentagram-paths.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 7 | **Toy Color Wheel Lock** | `level-3842-pzl-color-wheel-lock.level.json` | 48×36 | 1728 | 15 | all | 5 | 64 | %96 | Easy |
| 8 | **Number to Shape Chain** | `level-3843-pzl-number-shape-chain.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 9 | **Light Reflection Puzzle** | `level-3844-pzl-mirror-light-puzzle.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %96 | Easy |
| 10 | **Coin Triangle** | `level-3213-pzl-coin-triangle.level.json` | 48×48 | 2304 | 4 | all | 5 | 68 | %92 | Easy |
| 11 | **Island Edge Matching** | `level-3840-pzl-edge-match-islands.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %92 | Easy |
| 12 | **Pattern Continuation Strips** | `level-3845-pzl-pattern-strips.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %92 | Easy |
| 13 | **Bridges Puzzle** | `level-3214-pzl-bridges-puzzle.level.json` | 48×48 | 2304 | 4 | all | 5 | 66 | %88 | Medium |
| 14 | **Sudoku** | `level-3215-pzl-sudoku.level.json` | 48×36 | 1728 | 5 | all | 5 | 68 | %88 | Medium |
| 15 | **Folding Cube Net** | `level-3839-pzl-folding-cube-net.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %88 | Medium |
| 16 | **Maze** | `level-3216-pzl-maze.level.json` | 48×48 | 2304 | 5 | all | 5 | 70 | %83 | Medium |
| 17 | **Sliding Tile Puzzle** | `level-3217-pzl-sliding-tile-puzzle.level.json` | 48×36 | 1728 | 5 | all | 5 | 66 | %79 | Medium |
| 18 | **Pentomino** | `level-3218-pzl-pentomino.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %79 | Medium |
| 19 | **Color Domino Chain** | `level-3836-pzl-domino-chain.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %79 | Medium |
| 20 | **Peg Solitaire** | `level-3219-pzl-peg-solitaire.level.json` | 48×36 | 1728 | 5 | all | 5 | 63 | %75 | Medium |
| 21 | **Wire Puzzle** | `level-3220-pzl-wire-puzzle.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %71 | Medium |
| 22 | **Burr Puzzle** | `level-3221-pzl-burr-puzzle.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %71 | Medium |
| 23 | **Jigsaw Box** | `level-3222-pzl-jigsaw-box.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %67 | Medium |
| 24 | **Pipe Puzzle** | `level-3223-pzl-pipe-puzzle.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %62 | Hard |
| 25 | **Secret Box** | `level-3224-pzl-secret-box.level.json` | 48×36 | 1728 | 5 | all | 5 | 64 | %62 | Hard |
| 26 | **Riddle Scroll** | `level-3225-pzl-riddle-scroll.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %58 | Hard |
| 27 | **Knight's Tour** | `level-3226-pzl-knights-tour.level.json` | 48×48 | 2304 | 5 | all | 5 | 69 | %54 | Hard |
| 28 | **Tangram** | `level-3227-pzl-tangram.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %54 | Hard |
| 29 | **Tower of Hanoi** | `level-3228-pzl-tower-of-hanoi.level.json` | 48×48 | 2304 | 6 | all | 5 | 74 | %50 | Hard |
| 30 | **Word Search** | `level-3229-pzl-word-search.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %46 | Hard |
| 31 | **Connect the Dots** | `level-3230-pzl-connect-the-dots.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %42 | Expert |
| 32 | **Spot the Difference** | `level-3231-pzl-spot-the-difference.level.json` | 48×48 | 2304 | 6 | all | 5 | 62 | %42 | Expert |
| 33 | **Water Sort Puzzle** | `level-3232-pzl-water-sort-puzzle.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %38 | Expert |
| 34 | **Number Pyramid** | `level-3233-pzl-number-pyramid.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %33 | Expert |

### 3.55 Mythical Creatures: mitolojik yaratıklar (rafta)

Mythical Creatures teması 24 bölüm: mitoloji ve halk masallarından yaratıklar, hidradan kurt adama, kolaydan uzmana
(`Tools/level-art/draw_mythical_creatures.py`, kaynaklar `LevelSources/mythical-creatures/`). Hepsi kimsenin malı
olmayan eski mitlerden ve halk inançlarından; hiçbiri bir filmin, oyunun ya da kitabın tasarımından alınmadı. Emojilerin
ejderhası (Dragon), tek boynuzlu atı (Unicorn), denizkızı (Mermaid), anka kuşu (Phoenix), cini (Genie), perisi (Fairy),
vampiri (Vampire), zombisi (Zombie), trolü (Troll), devi (Ogre), goblini (Goblin) ve elfi (Elf), Halloween'in hayaleti
(Ghost) tekrar edilmedi; bölüm adları bütün temalarda tek.

- **Tahta:** 48×48 (17 resim 48×36). Açık zeytin yeşili (`#e3e6c6`) üzerinde bir yaratık; 2304 küp (48×36 olanlarda
  1728), 5–6 renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (7 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 17 resim 48×36 kaldı.
- **Renkler:** Çizim betiği bir resimde birbirine 40'tan yakın (RGB) iki renk bulursa durur.
- **Bölümler:** Hidra, basilisk, pegasus, kentaur, kerberos, yeti, dokuz kuyruklu tilki (kitsune), kraken, rok kuşu,
  golem, grifon, minotor, deniz yılanı, kiklop, medusa, sfenks, kimera, harpi, şahmeran, qilin, baku, kappa, satir ve
  kurt adam.
- **Çizim:** Yalnızca basit şekillerle; dışarıdan resim ve marka kullanılmadı.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, %100'den %33'e. Toys ve Letters'taki kural geçerli: hiçbir
  bölüm öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve mythical-creatures`; tema oyunun temalarının sonuna
  eklenir, 2 bölümle açılır, kapağı Griffin.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Anka Phoenix, Kelpie, Selkie, Karakoncolos, Tepegoz Cave Medallion,
  Tengu, Bennu Heron, Naga Stone Relief, Makara, Legend of the Dream Deer), `LevelsToBeAdded/mythical-creatures/`
  paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma
  oranları %96–%92); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 34 bölüm.
  Eklenenlerin çoğu Easy olduğundan aynı kademede ikiden fazla bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Hydra** | `level-3234-myt-hydra.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %100 | Easy |
| 2 | **Basilisk** | `level-3235-myt-basilisk.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %100 | Easy |
| 3 | **Pegasus** | `level-3236-myt-pegasus.level.json` | 48×48 | 2304 | 5 | all | 5 | 59 | %96 | Easy |
| 4 | **Centaur** | `level-3237-myt-centaur.level.json` | 48×36 | 1728 | 5 | all | 5 | 69 | %96 | Easy |
| 5 | **Anka Phoenix** | `level-3846-myt-anka.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %96 | Easy |
| 6 | **Kelpie** | `level-3847-myt-kelpie.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 7 | **Selkie** | `level-3848-myt-selkie.level.json` | 48×36 | 1728 | 14 | all | 5 | 69 | %96 | Easy |
| 8 | **Karakoncolos** | `level-3849-myt-karakoncolos.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 9 | **Tengu** | `level-3851-myt-tengu.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %96 | Easy |
| 10 | **Bennu Heron** | `level-3852-myt-bennu.level.json` | 48×36 | 1728 | 14 | all | 5 | 75 | %96 | Easy |
| 11 | **Legend of the Dream Deer** | `level-3855-myt-dream-deer.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 12 | **Cerberus** | `level-3238-myt-cerberus.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %92 | Easy |
| 13 | **Yeti** | `level-3239-myt-yeti.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %92 | Easy |
| 14 | **Tepegoz Cave Medallion** | `level-3850-myt-tepegoz.level.json` | 48×36 | 1728 | 13 | all | 5 | 70 | %92 | Easy |
| 15 | **Naga Stone Relief** | `level-3853-myt-naga-relief.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %92 | Easy |
| 16 | **Makara** | `level-3854-myt-makara.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %92 | Easy |
| 17 | **Kitsune** | `level-3240-myt-kitsune.level.json` | 48×36 | 1728 | 5 | all | 5 | 58 | %88 | Medium |
| 18 | **Kraken** | `level-3241-myt-kraken.level.json` | 48×48 | 2304 | 6 | all | 5 | 65 | %88 | Medium |
| 19 | **Roc** | `level-3242-myt-roc.level.json` | 48×36 | 1728 | 5 | all | 5 | 54 | %83 | Medium |
| 20 | **Golem** | `level-3243-myt-golem.level.json` | 48×36 | 1728 | 5 | all | 5 | 68 | %83 | Medium |
| 21 | **Griffin** | `level-3244-myt-griffin.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %79 | Medium |
| 22 | **Minotaur** | `level-3245-myt-minotaur.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %79 | Medium |
| 23 | **Sea Serpent** | `level-3246-myt-sea-serpent.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %75 | Medium |
| 24 | **Cyclops** | `level-3247-myt-cyclops.level.json` | 48×36 | 1728 | 6 | all | 5 | 58 | %71 | Medium |
| 25 | **Medusa** | `level-3248-myt-medusa.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %67 | Medium |
| 26 | **Sphinx** | `level-3249-myt-sphinx.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %62 | Hard |
| 27 | **Chimera** | `level-3250-myt-chimera.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %62 | Hard |
| 28 | **Harpy** | `level-3251-myt-harpy.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %54 | Hard |
| 29 | **Shahmaran** | `level-3252-myt-shahmaran.level.json` | 48×36 | 1728 | 6 | all | 5 | 58 | %50 | Hard |
| 30 | **Qilin** | `level-3253-myt-qilin.level.json` | 48×36 | 1728 | 6 | all | 5 | 71 | %46 | Hard |
| 31 | **Baku** | `level-3254-myt-baku.level.json` | 48×48 | 2304 | 6 | all | 5 | 73 | %42 | Expert |
| 32 | **Kappa** | `level-3255-myt-kappa.level.json` | 48×36 | 1728 | 6 | all | 5 | 72 | %38 | Expert |
| 33 | **Satyr** | `level-3256-myt-satyr.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %38 | Expert |
| 34 | **Werewolf** | `level-3257-myt-werewolf.level.json` | 48×36 | 1728 | 6 | all | 5 | 60 | %33 | Expert |

### 3.56 Element Monsters: element canavarları (rafta)

Element Monsters teması 24 bölüm: altı elementin (ateş, su, toprak, hava, yıldırım, buz) dörder uydurma canavarı,
lav yengecinden buz sarkıtı yarasasına, kolaydan uzmana (`Tools/level-art/draw_element_monsters.py`, kaynaklar
`LevelSources/element-monsters/`).
Canavarların hepsi bu projenin kendi tasarımı: hiçbiri bir oyunun, çizgi filmin ya da filmin yaratığına göre
çizilmedi; bilinen tasarımlardan (elektrikli fare, kuyruğu yanan kertenkele, sırtında bitki soğanı taşıyan kurbağa gibi)
bilerek uzak duruldu. Başka temalardaki sade yengeç, salyangoz, fok, midye, böcek, su aygırı, kirpi, baykuş, balina,
yılanbalığı, kertenkele, yarasa, mors ve kar tanesi bölümleriyle karışmasın diye her canavarın adı elementini söylüyor;
bölüm adları bütün temalarda tek.

- **Tahta:** 48×48 (17 resim 48×36). Açık kum rengi (`#e9e2cf`) üzerinde bir canavar; 2304 küp (48×36 olanlarda 1728),
  5–6 renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (7 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 17 resim 48×36 kaldı.
- **Renkler:** Çizim betiği bir resimde birbirine 40'tan yakın (RGB) iki renk bulursa durur.
- **Bölümler:** Lav yengeci, dalga vatozu, bulut balina, kıvılcım küresi, yıldırım kertenkelesi, kar tanesi perisi, kor
  cini, alev güvesi, magma salyangozu, kabarcık denizanası, fırtına şahini, midye bekçisi, çakıl böceği, fıskiye foku,
  çamur su aygırı, kristal kirpi, taş baykuş, kasırga ruhu, karahindiba ponponu, buzul morsu, volt yılanbalığı, şimşek
  ateşböceği, kırağı yakı ve buz sarkıtı yarasası.
- **Çizim:** Yalnızca basit şekillerle; dışarıdan resim ve marka kullanılmadı.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, %100'den %33'e. Toys ve Letters'taki kural geçerli: hiçbir
  bölüm öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve element-monsters`; tema oyunun temalarının sonuna
  eklenir, 2 bölümle açılır, kapağı Ember Imp.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Dew Lizard, Hourglass Beetle, Ember Tortoise, Mist Rabbit, Coral
  Knight, Iron Dust Ladybug, Salt Shield Crab, Moss Hood Giant, Pyrite Grasshopper, Rainbow Billfish),
  `LevelsToBeAdded/element-monsters/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı kademede ikiden fazla bölüm yan yana
  gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Lava Crab** | `level-3258-elm-lava-crab.level.json` | 48×48 | 2304 | 5 | all | 5 | 70 | %100 | Easy |
| 2 | **Dew Lizard** | `level-3856-elm-dew-lizard.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %100 | Easy |
| 3 | **Pyrite Grasshopper** | `level-3864-elm-pyrite-grasshopper.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %100 | Easy |
| 4 | **Wave Ray** | `level-3259-elm-wave-ray.level.json` | 48×36 | 1728 | 5 | all | 5 | 57 | %96 | Easy |
| 5 | **Cloud Whale** | `level-3260-elm-cloud-whale.level.json` | 48×36 | 1728 | 5 | all | 5 | 58 | %96 | Easy |
| 6 | **Hourglass Beetle** | `level-3857-elm-hourglass-beetle.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 7 | **Ember Tortoise** | `level-3858-elm-ember-tortoise.level.json` | 48×36 | 1728 | 9 | all | 5 | 59 | %96 | Easy |
| 8 | **Mist Rabbit** | `level-3859-elm-mist-rabbit.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 9 | **Coral Knight** | `level-3860-elm-coral-knight.level.json` | 48×36 | 1728 | 13 | all | 5 | 68 | %96 | Easy |
| 10 | **Iron Dust Ladybug** | `level-3861-elm-iron-dust-ladybug.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 11 | **Salt Shield Crab** | `level-3862-elm-salt-shield-crab.level.json` | 48×36 | 1728 | 13 | all | 5 | 58 | %96 | Easy |
| 12 | **Moss Hood Giant** | `level-3863-elm-moss-hood-giant.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 13 | **Rainbow Billfish** | `level-3865-elm-rainbow-billfish.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 14 | **Spark Orb** | `level-3261-elm-spark-orb.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %92 | Easy |
| 15 | **Lightning Lizard** | `level-3262-elm-lightning-lizard.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %88 | Medium |
| 16 | **Snowflake Sprite** | `level-3263-elm-snowflake-sprite.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %88 | Medium |
| 17 | **Ember Imp** | `level-3264-elm-ember-imp.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %83 | Medium |
| 18 | **Flame Moth** | `level-3265-elm-flame-moth.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %79 | Medium |
| 19 | **Magma Snail** | `level-3266-elm-magma-snail.level.json` | 48×36 | 1728 | 6 | all | 5 | 56 | %79 | Medium |
| 20 | **Bubble Jelly** | `level-3267-elm-bubble-jelly.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %75 | Medium |
| 21 | **Gale Hawk** | `level-3268-elm-gale-hawk.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %75 | Medium |
| 22 | **Clam Guard** | `level-3269-elm-clam-guard.level.json` | 48×36 | 1728 | 6 | all | 5 | 59 | %71 | Medium |
| 23 | **Pebble Beetle** | `level-3270-elm-pebble-beetle.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %67 | Medium |
| 24 | **Fountain Seal** | `level-3271-elm-fountain-seal.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %62 | Hard |
| 25 | **Mud Hippo** | `level-3272-elm-mud-hippo.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %62 | Hard |
| 26 | **Crystal Hedgehog** | `level-3273-elm-crystal-hedgehog.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %58 | Hard |
| 27 | **Stone Owl** | `level-3274-elm-stone-owl.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %58 | Hard |
| 28 | **Whirlwind Spirit** | `level-3275-elm-whirlwind-spirit.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %54 | Hard |
| 29 | **Dandelion Puff** | `level-3276-elm-dandelion-puff.level.json` | 48×36 | 1728 | 6 | all | 5 | 60 | %50 | Hard |
| 30 | **Glacier Walrus** | `level-3277-elm-glacier-walrus.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %50 | Hard |
| 31 | **Volt Eel** | `level-3278-elm-volt-eel.level.json` | 48×36 | 1728 | 6 | all | 5 | 73 | %46 | Hard |
| 32 | **Zap Firefly** | `level-3279-elm-zap-firefly.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %46 | Hard |
| 33 | **Frost Yak** | `level-3280-elm-frost-yak.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %42 | Expert |
| 34 | **Icicle Bat** | `level-3281-elm-icicle-bat.level.json` | 48×36 | 1728 | 6 | all | 5 | 71 | %33 | Expert |

### 3.57 Cute Monsters: sevimli canavarlar (rafta)

Cute Monsters teması 24 bölüm: dost canlısı, uydurma canavarlar, tüylü canavardan yamalı canavara, kolaydan uzmana
(`Tools/level-art/draw_cute_monsters.py`, kaynaklar `LevelSources/cute-monsters/`). Canavarların hepsi bu projenin kendi
tasarımı: hiçbiri bir oyunun, çizgi filmin, filmin ya da oyuncağın canavarına göre çizilmedi; bilinen tasarımlardan
(tek gözlü yeşil top, kurabiye yiyen mavi tüylü canavar, mavi benekli iri canavar, testere ağızlı kutu, yapraktan
şemsiyeli gri orman ruhu gibi) bilerek uzak duruldu. Emojilerdeki uzaylı canavar ve Halloween'deki canavar maskesiyle
karışmasın diye her canavarın adı ne tür bir canavar olduğunu söylüyor; bölüm adları bütün temalarda tek.

- **Tahta:** 48×48 (19 resim 48×36). Açık limon yeşili (`#ecf6c8`) üzerinde bir canavar; 2304 küp (48×36 olanlarda
  1728), 5–6 renk.
- **48×48:** Resimler 48×36 çizildi; üst satırı ve alt satırı tek renk olan resimlere (5 bölüm)
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2). Kenarında çizim olan 19 resim 48×36 kaldı.
- **Renkler:** Çizim betiği bir resimde birbirine 40'tan yakın (RGB) iki renk bulursa durur.
- **Bölümler:** Tüylü canavar, sırık canavar, dişlek canavar, üç gözlü canavar, küçük boynuzlu canavar, çizgili canavar,
  puantiyeli canavar, erişte kollu canavar, ponponlu canavar, minik kanatlı canavar, çorap canavarı, su birikintisi
  canavarı, huysuz canavar, uykucu canavar, balon sakız canavarı, utangaç canavar, dikenli canavar, jöle şeker canavarı,
  antenli canavar, yatak altı canavarı, dolap canavarı, kalbe sarılan canavar, çiçek taçlı canavar ve yamalı canavar.
- **Çizim:** Yalnızca basit şekillerle; dışarıdan resim ve marka kullanılmadı.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, %100'den %33'e. Toys ve Letters'taki kural geçerli: hiçbir
  bölüm öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Dikkatli oyuncu her tepsiyi ek slotsuz
  kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve cute-monsters`; tema oyunun temalarının sonuna
  eklenir, 2 bölümle açılır, kapağı Fuzzy Monster.
- **LevelsToBeAdded eklemesi:** 10 bölüm daha (Fluffy Nightlight, Bow-Eared Monster, Tiny Spring Feet, Marble-Eyed
  Monster, Cloud Fringe Child, Big Slippers Monster, Cube Hat Monster, Daisy with Earrings, Spinning Belly Pocket,
  Lantern-Tailed Monster), `LevelsToBeAdded/cute-monsters/` paketinden; dosyaları raftakilerden sonraki numaralarla.
  Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %96–%83); eski bölümlerin dosyaları ve kendi
  aralarındaki sıraları değişmedi. Tema artık 34 bölüm. Eklenenlerin çoğu Easy olduğundan aynı kademede ikiden fazla
  bölüm yan yana gelebiliyor.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Fuzzy Monster** | `level-3282-cmo-fuzzy-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %100 | Easy |
| 2 | **Lanky Monster** | `level-3283-cmo-lanky-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 69 | %100 | Easy |
| 3 | **Buck-Toothed Monster** | `level-3284-cmo-buck-toothed-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 64 | %96 | Easy |
| 4 | **Three-Eyed Monster** | `level-3285-cmo-three-eyed-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 65 | %96 | Easy |
| 5 | **Fluffy Nightlight** | `level-3866-cmo-fluffy-nightlight.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 6 | **Tiny Spring Feet** | `level-3868-cmo-spring-feet.level.json` | 48×36 | 1728 | 13 | all | 5 | 64 | %96 | Easy |
| 7 | **Cloud Fringe Child** | `level-3870-cmo-cloud-fringe-child.level.json` | 48×36 | 1728 | 14 | all | 5 | 70 | %96 | Easy |
| 8 | **Big Slippers Monster** | `level-3871-cmo-big-slippers.level.json` | 48×36 | 1728 | 14 | all | 5 | 65 | %96 | Easy |
| 9 | **Cube Hat Monster** | `level-3872-cmo-cube-hat.level.json` | 48×36 | 1728 | 14 | all | 5 | 67 | %96 | Easy |
| 10 | **Daisy with Earrings** | `level-3873-cmo-daisy-earring.level.json` | 48×36 | 1728 | 13 | all | 5 | 63 | %96 | Easy |
| 11 | **Spinning Belly Pocket** | `level-3874-cmo-spinning-belly-pocket.level.json` | 48×36 | 1728 | 14 | all | 5 | 62 | %96 | Easy |
| 12 | **Lantern-Tailed Monster** | `level-3875-cmo-lantern-tail.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 13 | **Little Horned Monster** | `level-3286-cmo-little-horned-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 53 | %92 | Easy |
| 14 | **Marble-Eyed Monster** | `level-3869-cmo-marble-eyes.level.json` | 48×36 | 1728 | 14 | all | 5 | 69 | %92 | Easy |
| 15 | **Striped Monster** | `level-3287-cmo-striped-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 62 | %88 | Medium |
| 16 | **Polka-Dot Monster** | `level-3288-cmo-polka-dot-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %88 | Medium |
| 17 | **Noodle-Armed Monster** | `level-3289-cmo-noodle-armed-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 63 | %83 | Medium |
| 18 | **Bow-Eared Monster** | `level-3867-cmo-bow-ears.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %83 | Medium |
| 19 | **Pom-Pom Monster** | `level-3290-cmo-pom-pom-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 71 | %79 | Medium |
| 20 | **Tiny-Winged Monster** | `level-3291-cmo-tiny-winged-monster.level.json` | 48×48 | 2304 | 5 | all | 5 | 69 | %79 | Medium |
| 21 | **Sock Monster** | `level-3292-cmo-sock-monster.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %75 | Medium |
| 22 | **Puddle Monster** | `level-3293-cmo-puddle-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 62 | %71 | Medium |
| 23 | **Grumpy Monster** | `level-3294-cmo-grumpy-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 70 | %67 | Medium |
| 24 | **Sleepy Monster** | `level-3295-cmo-sleepy-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 74 | %62 | Hard |
| 25 | **Bubblegum Monster** | `level-3296-cmo-bubblegum-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 65 | %62 | Hard |
| 26 | **Shy Monster** | `level-3297-cmo-shy-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 63 | %58 | Hard |
| 27 | **Spiky Monster** | `level-3298-cmo-spiky-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %58 | Hard |
| 28 | **Gumdrop Monster** | `level-3299-cmo-gumdrop-monster.level.json` | 48×36 | 1728 | 6 | all | 5 | 71 | %54 | Hard |
| 29 | **Antenna Monster** | `level-3300-cmo-antenna-monster.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %50 | Hard |
| 30 | **Under-the-Bed Monster** | `level-3301-cmo-under-the-bed-monster.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %46 | Hard |
| 31 | **Closet Monster** | `level-3302-cmo-closet-monster.level.json` | 48×36 | 1728 | 6 | all | 5 | 56 | %42 | Expert |
| 32 | **Heart-Hugging Monster** | `level-3303-cmo-heart-hugging-monster.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %42 | Expert |
| 33 | **Flower-Crown Monster** | `level-3304-cmo-flower-crown-monster.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %38 | Expert |
| 34 | **Patchwork Monster** | `level-3305-cmo-patchwork-monster.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %33 | Expert |

## 4. Testler

| Test | Nerede | Ne sınar |
|---|---|---|
| `StarterPackTests` (434) | EditMode + `dotnet test` | Başlangıç paketinin 15 bölümü (3 temada beşer), 0–9 rakamları, A–Z harfleri, Math temasının 12 işareti, Geometry temasının 12 şekli, Elements temasının 118 elementi ve Planets temasının 11 gök cismi (Elements: atom sırasıyla, 40×40, 3 renk, hiçbiri öncekinden kolay değil; Math: artıdan türeve, 40×40 kara tahta; Geometry: daireden piramide, 40×40 blueprint, 5 renk; ikisi de 1600 küp; Numbers ve Letters temaları tam olarak 0…9 ve A…Z, cube-hunt'ın 32×40 tasarımı, koyu zemin, alt kenar; harflerde zorluk hiç düşmüyor, en fazla iki komşu aynı kademede), her biri kendi dosyasında ve kendi temasında. **Editör yolu:** her bölüm resminden ve ayarlarından bayt bayt aynı çıkıyor (sabit tepsi); Texture2D sırasıyla da aynı ızgara; her hücre resmin tam rengi. **Izgara doğrulaması:** okuyucu hata ve uyarı vermiyor; her hücre boş ya da paletten; kullanılmayan renk yok; tepsi her renkten tahtadaki küp kadar kamyon taşıyor; kasa kimlikleri tek. **Çözülebilirlik:** `solveGreedy` kazanıyor ve dosyadaki sonuç oyunun sonucuyla aynı. **Örnek oynanış:** oyunun oturumu (yollar, kamyonlar, yükleme, 1× ve 3× hız) dikkatli oyuncuyla ek slot kullanmadan kazanılıyor, her kasaya bir kez dokunuluyor. Zorluk her temada artıyor; eski bölümler temalarında ve sıralarında. Önizlemeler güncel (piksel piksel). PNG okuyucu/yazıcı; bozuk paket dosyası reddediliyor |
| `StarterPackSceneTests` (5) | **PlayMode** | Her temadan bir bölüm (Fox, Sunflower, Race Car, Letter G, Number 7) oyun sahnesinde başlangıç ekranından "Picture complete!"e kadar oynanıyor. Başlık tema içindeki sırası, tahta bölümün boyutunda ve temanın renginde. Bütün küpler toplanıyor, bütün kamyonlar dönüyor, ek slot gerekmiyor |
| `ThemeMenuSceneTests`, `ProgressSceneTests`, `GameFlowSceneTests`, `ThemeTests`, `LevelRepositoryTests` (değişti) | PlayMode / EditMode | Yeni tema sıraları ("1/8 · Fish", "2/12 · Leaf", "26/26 · Letter Z"). Letters'ın son bölümü Letter Z sahnede baştan sona oynanıyor. `AThemesLevelsScrollWhenTheyDoNotFit`: Letters'ın 26 karosu başlığın altında kayıyor, Z kaydırılınca görünüyor ve gerçek dokunuşu alıyor; sığan tema (Animals) kaymıyor |

**LevelsToBeAdded eklemesi ve testler:** `StarterPack.AddedIds` eklenen 570 bölümü listeliyor. Tema testleri bu
bölümleri kimlik, ad, tema ve sıra olarak da sınıyor; editör yolu, çözülebilirlik ve dikkatli oyuncu testleri de
oyundaki 50'sinde koşuyor. Eklenenler kendi tarzlarıyla çizildi (çoğu 48×36, temanın zemin rengi olmadan, daha çok
renkle). Bu yüzden temanın çizim kuralları (zemin rengi, boyut, renk sayısı) yalnızca eski bölümlere uygulanıyor.
`DifficultyRisesWithinEveryTheme`'de "hiçbir bölüm öncekinden kolay değil" kuralı hepsi için geçerli. "Aynı kademede en
çok iki bölüm" kuralı ise yalnızca eskiler için: eklenenlerin 483'ü %96–100 ile Easy.

**Dikkatli oyuncu (`CarefulPlayer`):** Bir kasaya yalnızca taşıdığı bütün küplere şu an ulaşılabiliyorsa dokunuyor.
Hesaba, aynı renkten yuvadaki kasaların hâlâ alacakları da katılıyor. Hiçbir şey hareket etmiyorsa ve hiçbir kasa
yükleyemiyorsa `solveGreedy`'nin zorunlu seçimini yapıyor. Ek slot kullanmıyor.

3875 bölümün hepsini kazanıyor (testler oyundaki 197'sini sınıyor). Sahnenin gösteri modundaki `AutoPlayer` bazı bölümlerde ek slot kullanıyor; Rocket'ı
(ve Görev 22'deki eski Letter H'yi) ise kaybediyordu. Motor düzeyindeki `solveGreedy` seçimi de oturumda kamyonlar zaman alarak döndüğü için
bazı bölümlerde takılıyor; dikkatli oyuncu bu yüzden eklendi.

## 5. Elle oynanış

Otomatik oynanışlar kuralları ve sahneyi sınıyor. Bölümlerin eğlenceli ve okunur olup olmadığını ise ancak oynayarak
görmek mümkün. Unity'de:

1. **CubeHaul ▸ Setup ▸ Open Game Scene** → Play.
2. Bölümleri açmak için tema menüsünü kullanın. Hepsini hızlıca açmak için sahnedeki `GameSessionDriver`'da
   **Unlock All Levels**'ı işaretleyin.
3. Her temadan en az iki bölüm oynayın: paketin ilk bölümü (Chick, Leaf, Scooter, Letter A, Number 0) ve sonuncusu
   (Fox, Sunflower, Race Car, Letter Z, Number 9). Letters temasının bölüm sayfasını kaydırıp Z'ye ulaşın.
4. Her bölümde bakılacaklar:
   - resim tahtada tanınıyor mu,
   - açık kenarlar ve kamyon yolları doğru mu,
   - bölüm ek slotsuz kazanılabiliyor mu,
   - zorluk temanın önceki bölümlerinden fazla mı.

## 6. Raf: oyuna bağlı olmayan temalar

Geliştirme sırasında oyun altı temayla çalışıyor: **Animals, Nature, Cars, Letters, Fruits, Food** (196 bölüm; emekli Strawberry ile 197 bölüm ve 985 zorluk dosyası).
**Numbers, Math, Geometry, Elements, Planets, Traffic Signs, Construction, Sea Life, Space, Vegetables, Amusement Park, Boats, Aircraft, Land Vehicles, Instruments, Sports, New Year, Halloween, Zoo, Sky, Robots, Dinosaurs, Weather, Continents, Clocks, Professions, Energy, Buildings, Retro, Spacecraft, Emojis, Architecture, Toys, Communication, Computers, Kitchenware, Garden Tools, Flowers, Plants, Gifts, Cells, Organs, Hospital, School, University, Factory, Airport, Library, Museum, Hotel, Puzzles, Mythical Creatures, Element Monsters ve Cute Monsters** (3678 bölüm, 18390 zorluk dosyası) rafta, `LevelShelf/`:

- `Assets` dışında: Unity bunları içe aktarmıyor, `LevelLibrary.asset` listelemiyor, oyun ve bölüm başına testler
  görmüyor. Testler yaklaşık 9.400'den birkaç yüze iniyor.
- Hiçbiri kaybolmadı: dosyalar adlarıyla (numaralarıyla), beş zorluklarıyla, `difficulties.json` girdileri, yayın
  kilidi girdileri ve resimleriyle rafta. Paketleri (`LevelSources/…`) ve çizim betikleri yerinde.
- Bir tema tek komutla oyuna döner; oyunun temalarının sonuna eklenir. Dosyaları `.meta`'larını aynı GUID'lerle geri
  alır, kilitler girdilerini dosya sırasıyla geri alır, `LevelLibrary.asset` ve `docs/levels` güncellenir. Rafa
  kaldırmak da tek komut:

  ```bash
  dotnet run --project Tools/dotnet/CubeHaul.LevelPack -- unshelve planets
  dotnet run --project Tools/dotnet/CubeHaul.LevelPack -- shelve planets
  ```

  Birden çok tema virgülle verilir (`shelve numbers,math`). Hiçbir bölüm yeniden üretilmez; bir temayı alıp geri
  kaldırmak dosyaları bayt bayt aynı bırakır.
- **Yeni bölüm numarası:** Paket aracı ve Level Editor'ün **Add to catalog**'u yeni dosyaya raftakilerden de sonraki
  numarayı veriyor; dönen bir tema dosya adlarıyla çakışmıyor.
- **Raftaki bir paketi yeniden kurmak** (`build LevelSources/numbers/pack.json`) önce temanın oyuna alınmasını ister
  (tema `themes.json`'da olmalı).
- **Testler:** `ShelfTests` rafın eksiksiz olduğunu denetliyor: her raftaki bölümün dosyası, beş zorluğu, kilit
  girdileri ve resmi; oyunla raf arasında ortak tema, bölüm ya da dosya adı yok. Raftaki bölümlerin içeriği oyuna
  döndüklerinde sınanıyor. Paket testleri (`StarterPackTests`) paketleri raftakilerle birlikte bütün olarak
  denetliyor; bölüm başına vakaları yalnızca oyundaki bölümler için koşuyor.

