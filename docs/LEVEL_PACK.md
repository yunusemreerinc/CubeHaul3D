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
- **Neighborhood Shops:** mahalleden 24 dükkân, bakkaldan lokantaya, kolaydan uzmana; rafta (§3.58).
- **Bazaar:** semt pazarından 24 görüntü, çekirdek külahından yazma tezgâhına, kolaydan uzmana; rafta (§3.59).

Toplam 3353 bölüm var: oyunda 147'si (146'sı Animals, Nature, Cars, Letters, Fruits ve Food'da oynanıyor; cube-hunt'ın 29×29 Strawberry'si emekli, §3.11.1), rafta 3206'sı (§6). cube-hunt'ın 10 bölümü değişmedi; yayın kilidi bunu denetliyor. Küçük kalan 17 bölüm (başlangıç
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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | Fish | `level-11-fish.level.json` | 44×32 | 1408 | 9 | all | 5 | 70 | %100 | Easy |
| 2 | **Chick** | `level-20-chick.level.json` | 40×36 | 1440 | 9 | all | 5 | 63 | %100 | Easy |
| 3 | **Armadillo** | `level-2503-animal-armadillo.level.json` | 44×36 | 1584 | 6 | all | 5 | 64 | %96 | Easy |
| 4 | **Corgi** | `level-2504-animal-corgi.level.json` | 44×36 | 1584 | 7 | all | 5 | 65 | %96 | Easy |
| 5 | **Frog** | `level-21-frog.level.json` | 44×34 | 1496 | 8 | all | 4 | 55 | %92 | Easy |
| 6 | **Axolotl** | `level-2505-animal-axolotl.level.json` | 44×36 | 1584 | 6 | all | 5 | 62 | %92 | Easy |
| 7 | **Meerkat** | `level-2506-animal-meerkat.level.json` | 44×36 | 1584 | 7 | all | 5 | 71 | %88 | Medium |
| 8 | **Chameleon** | `level-2507-animal-chameleon.level.json` | 44×36 | 1584 | 7 | all | 5 | 70 | %88 | Medium |
| 9 | **Platypus** | `level-2508-animal-platypus.level.json` | 44×36 | 1584 | 7 | all | 5 | 64 | %83 | Medium |
| 10 | **Pelican** | `level-2509-animal-pelican.level.json` | 44×36 | 1584 | 9 | all | 5 | 64 | %83 | Medium |
| 11 | **Puffin** | `level-2510-animal-puffin.level.json` | 44×36 | 1584 | 8 | all | 5 | 65 | %79 | Medium |
| 12 | **Turtle** | `level-22-turtle.level.json` | 46×32 | 1472 | 8 | sides | 5 | 64 | %75 | Medium |
| 13 | **Red Panda** | `level-2511-animal-red-panda.level.json` | 44×36 | 1584 | 6 | all | 5 | 60 | %75 | Medium |
| 14 | Rubber Duck | `level-08-rubber-duck.level.json` | 43×43 | 1849 | 6 | bottom | 5 | 60 | %71 | Medium |
| 15 | **Lemur** | `level-2512-animal-lemur.level.json` | 44×36 | 1584 | 7 | all | 5 | 64 | %71 | Medium |
| 16 | **Narwhal** | `level-2513-animal-narwhal.level.json` | 44×36 | 1584 | 8 | all | 5 | 65 | %67 | Medium |
| 17 | **Hummingbird** | `level-2514-animal-hummingbird.level.json` | 44×36 | 1584 | 8 | all | 5 | 67 | %67 | Medium |
| 18 | **Woodpecker** | `level-2515-animal-woodpecker.level.json` | 44×36 | 1584 | 8 | all | 5 | 66 | %62 | Hard |
| 19 | **Guinea Pig** | `level-2516-animal-guinea-pig.level.json` | 44×36 | 1584 | 8 | all | 5 | 66 | %62 | Hard |
| 20 | **Penguin** | `level-23-penguin.level.json` | 36×44 | 1584 | 7 | bottom | 5 | 63 | %58 | Hard |
| 21 | **Squirrel** | `level-2517-animal-squirrel.level.json` | 44×36 | 1584 | 8 | all | 5 | 67 | %54 | Hard |
| 22 | **Toucan** | `level-2518-animal-toucan.level.json` | 44×36 | 1584 | 9 | all | 5 | 66 | %50 | Hard |
| 23 | Cat | `level-05-cat.level.json` | 43×43 | 1849 | 6 | bottom | 5 | 64 | %42 | Expert |
| 24 | **Fox** | `level-24-fox.level.json` | 46×36 | 1656 | 9 | bottom | 5 | 67 | %42 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Leaf** | `level-25-leaf.level.json` | 36×40 | 1440 | 7 | all | 5 | 68 | %100 | Easy |
| 2 | **Geyser** | `level-2519-nature-geyser.level.json` | 44×36 | 1584 | 7 | all | 5 | 70 | %100 | Easy |
| 3 | **Glacier** | `level-2520-nature-glacier.level.json` | 44×36 | 1584 | 5 | all | 5 | 69 | %96 | Easy |
| 4 | **Canyon** | `level-2521-nature-canyon.level.json` | 44×36 | 1584 | 7 | all | 5 | 64 | %96 | Easy |
| 5 | **Waterfall** | `level-2522-nature-waterfall.level.json` | 44×36 | 1584 | 6 | all | 5 | 56 | %92 | Easy |
| 6 | **Iceberg** | `level-2523-nature-iceberg.level.json` | 44×36 | 1584 | 6 | all | 5 | 56 | %92 | Easy |
| 7 | **Tulip** | `level-26-tulip.level.json` | 34×44 | 1496 | 8 | all | 5 | 65 | %88 | Medium |
| 8 | **Cave** | `level-2524-nature-cave.level.json` | 44×36 | 1584 | 5 | all | 5 | 57 | %88 | Medium |
| 9 | Mushroom | `level-02-mushroom.level.json` | 36×36 | 1296 | 6 | bottom | 5 | 61 | %83 | Medium |
| 10 | **Acorn** | `level-2525-nature-acorn.level.json` | 44×36 | 1584 | 7 | all | 5 | 59 | %83 | Medium |
| 11 | Cactus | `level-06-cactus.level.json` | 40×43 | 1720 | 6 | bottom | 5 | 72 | %79 | Medium |
| 12 | **Pinecone** | `level-2526-nature-pinecone.level.json` | 44×36 | 1584 | 6 | all | 5 | 58 | %79 | Medium |
| 13 | **Pine Tree** | `level-27-pine-tree.level.json` | 40×46 | 1840 | 7 | bottom | 5 | 67 | %75 | Medium |
| 14 | **Cocoon** | `level-2527-nature-cocoon.level.json` | 44×36 | 1584 | 7 | all | 5 | 67 | %71 | Medium |
| 15 | **Oasis** | `level-2528-nature-oasis.level.json` | 44×36 | 1584 | 7 | all | 5 | 66 | %71 | Medium |
| 16 | **Hot Spring** | `level-2529-nature-hot-spring.level.json` | 44×36 | 1584 | 7 | all | 5 | 65 | %67 | Medium |
| 17 | **Tree Stump** | `level-2530-nature-tree-stump.level.json` | 44×36 | 1584 | 7 | all | 5 | 67 | %62 | Hard |
| 18 | **Geode** | `level-2531-nature-geode.level.json` | 44×36 | 1584 | 7 | all | 5 | 65 | %62 | Hard |
| 19 | **Rainbow** | `level-28-rainbow.level.json` | 48×30 | 1440 | 9 | bottom | 5 | 67 | %58 | Hard |
| 20 | **Pebbles** | `level-2532-nature-pebbles.level.json` | 44×36 | 1584 | 8 | all | 5 | 71 | %58 | Hard |
| 21 | Sunset | `level-03-sunset.level.json` | 36×36 | 1296 | 6 | bottom | 5 | 49 | %54 | Hard |
| 22 | Ringed Planet | `level-04-ringed-planet.level.json` | 46×46 | 2116 | 6 | bottom | 5 | 66 | %50 | Hard |
| 23 | **Honeycomb** | `level-2533-nature-honeycomb.level.json` | 44×36 | 1584 | 8 | all | 5 | 66 | %46 | Hard |
| 24 | **Sunflower** | `level-29-sunflower.level.json` | 36×46 | 1656 | 8 | bottom | 5 | 68 | %42 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | Car | `level-12-car.level.json` | 46×28 | 1288 | 11 | all | 5 | 71 | %100 | Easy |
| 2 | **Scooter** | `level-30-scooter.level.json` | 40×30 | 1200 | 9 | all | 5 | 63 | %100 | Easy |
| 3 | Bus | `level-13-bus.level.json` | 48×30 | 1440 | 10 | sides | 5 | 62 | %96 | Easy |
| 4 | **Dune Buggy** | `level-2534-vehicle-dune-buggy.level.json` | 48×48 | 2304 | 7 | all | 5 | 73 | %96 | Easy |
| 5 | **Taxi** | `level-31-taxi.level.json` | 44×28 | 1232 | 8 | all | 5 | 57 | %92 | Easy |
| 6 | **Snowmobile** | `level-2535-vehicle-snowmobile.level.json` | 48×48 | 2304 | 10 | all | 5 | 70 | %92 | Easy |
| 7 | **Quad Bike** | `level-2536-vehicle-quad-bike.level.json` | 48×48 | 2304 | 7 | all | 5 | 63 | %88 | Medium |
| 8 | **Jeep** | `level-2537-vehicle-jeep.level.json` | 48×48 | 2304 | 8 | all | 5 | 74 | %88 | Medium |
| 9 | **Mail Truck** | `level-2538-vehicle-mail-truck.level.json` | 48×48 | 2304 | 8 | all | 5 | 66 | %83 | Medium |
| 10 | **School Bus** | `level-2539-vehicle-school-bus.level.json` | 48×48 | 2304 | 8 | all | 5 | 66 | %83 | Medium |
| 11 | **Tractor** | `level-32-tractor.level.json` | 44×34 | 1496 | 9 | sides | 5 | 70 | %79 | Medium |
| 12 | **Tanker Truck** | `level-2540-vehicle-tanker-truck.level.json` | 48×48 | 2304 | 8 | sides | 5 | 62 | %79 | Medium |
| 13 | **Double-Decker Bus** | `level-2541-vehicle-double-decker-bus.level.json` | 48×48 | 2304 | 8 | all | 5 | 59 | %75 | Medium |
| 14 | **Golf Cart** | `level-2542-vehicle-golf-cart.level.json` | 48×48 | 2304 | 8 | all | 5 | 70 | %75 | Medium |
| 15 | Rocket | `level-07-rocket.level.json` | 39×46 | 1794 | 6 | bottom | 5 | 65 | %71 | Medium |
| 16 | **Vintage Car** | `level-2543-vehicle-vintage-car.level.json` | 48×48 | 2304 | 8 | all | 5 | 70 | %71 | Medium |
| 17 | **Street Sweeper** | `level-2544-vehicle-street-sweeper.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 66 | %67 | Medium |
| 18 | **Limousine** | `level-2545-vehicle-limousine.level.json` | 48×48 | 2304 | 9 | all | 5 | 77 | %67 | Medium |
| 19 | **Ice Cream Truck** | `level-2546-vehicle-ice-cream-truck.level.json` | 48×48 | 2304 | 9 | all | 5 | 68 | %62 | Hard |
| 20 | **Fire Truck** | `level-33-fire-truck.level.json` | 50×30 | 1500 | 11 | bottom | 5 | 60 | %58 | Hard |
| 21 | **Tow Truck** | `level-2547-vehicle-tow-truck.level.json` | 48×48 | 2304 | 9 | all | 5 | 73 | %58 | Hard |
| 22 | **Convertible** | `level-2548-vehicle-convertible.level.json` | 48×48 | 2304 | 10 | bottom | 5 | 63 | %54 | Hard |
| 23 | **Car Transporter** | `level-2549-vehicle-car-transporter.level.json` | 48×48 | 2304 | 11 | all | 5 | 73 | %50 | Hard |
| 24 | **Race Car** | `level-34-race-car.level.json` | 50×28 | 1400 | 10 | bottom | 5 | 69 | %42 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Plus** | `level-65-math-plus.level.json` | 40×40 | 1600 | 4 | all | 5 | 70 | %100 | Easy |
| 2 | **Minus** | `level-66-math-minus.level.json` | 40×40 | 1600 | 2 | all | 5 | 52 | %96 | Easy |
| 3 | **Therefore** | `level-2550-math-therefore.level.json` | 40×40 | 1600 | 4 | all | 5 | 62 | %96 | Easy |
| 4 | **Times** | `level-67-math-times.level.json` | 40×40 | 1600 | 4 | all | 5 | 68 | %92 | Easy |
| 5 | **Plus-Minus** | `level-2551-math-plus-minus.level.json` | 40×40 | 1600 | 4 | all | 5 | 62 | %92 | Easy |
| 6 | **Divide** | `level-68-math-divide.level.json` | 40×40 | 1600 | 4 | all | 5 | 63 | %88 | Medium |
| 7 | **Not Equal** | `level-2552-math-not-equal.level.json` | 40×40 | 1600 | 4 | all | 5 | 63 | %88 | Medium |
| 8 | **Equals** | `level-69-math-equals.level.json` | 40×40 | 1600 | 4 | all | 5 | 60 | %83 | Medium |
| 9 | **Less Than** | `level-2553-math-less-than.level.json` | 40×40 | 1600 | 4 | all | 5 | 53 | %83 | Medium |
| 10 | **Percent** | `level-70-math-percent.level.json` | 40×40 | 1600 | 4 | all | 5 | 64 | %79 | Medium |
| 11 | **Greater Than** | `level-2554-math-greater-than.level.json` | 40×40 | 1600 | 4 | all | 5 | 67 | %79 | Medium |
| 12 | **Square Root** | `level-71-math-square-root.level.json` | 40×40 | 1600 | 4 | all | 5 | 61 | %75 | Medium |
| 13 | **Fraction** | `level-2555-math-fraction.level.json` | 40×40 | 1600 | 4 | all | 5 | 59 | %75 | Medium |
| 14 | **Parentheses** | `level-2556-math-parentheses.level.json` | 40×40 | 1600 | 4 | all | 5 | 61 | %71 | Medium |
| 15 | **Approximately Equal** | `level-2557-math-approximately-equal.level.json` | 40×40 | 1600 | 4 | all | 5 | 68 | %71 | Medium |
| 16 | **Pi** | `level-72-math-pi.level.json` | 40×40 | 1600 | 4 | all | 5 | 69 | %67 | Medium |
| 17 | **Exponent** | `level-2558-math-exponent.level.json` | 40×40 | 1600 | 4 | all | 5 | 67 | %62 | Hard |
| 18 | **Infinity** | `level-73-math-infinity.level.json` | 40×40 | 1600 | 4 | all | 5 | 63 | %58 | Hard |
| 19 | **Angle** | `level-2559-math-angle.level.json` | 40×40 | 1600 | 4 | all | 5 | 63 | %58 | Hard |
| 20 | **Factorial** | `level-2560-math-factorial.level.json` | 40×40 | 1600 | 4 | all | 5 | 68 | %54 | Hard |
| 21 | **Sigma** | `level-74-math-sigma.level.json` | 40×40 | 1600 | 4 | all | 5 | 69 | %50 | Hard |
| 22 | **Empty Set** | `level-2561-math-empty-set.level.json` | 40×40 | 1600 | 4 | all | 5 | 64 | %46 | Hard |
| 23 | **Integral** | `level-75-math-integral.level.json` | 40×40 | 1600 | 4 | bottom | 5 | 62 | %42 | Expert |
| 24 | **Derivative** | `level-76-math-derivative.level.json` | 40×40 | 1600 | 4 | all | 5 | 73 | %38 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Circle** | `level-77-geometry-circle.level.json` | 40×40 | 1600 | 5 | all | 5 | 66 | %100 | Easy |
| 2 | **Square** | `level-78-geometry-square.level.json` | 40×40 | 1600 | 5 | all | 5 | 56 | %96 | Easy |
| 3 | **Semicircle** | `level-2562-geometry-semicircle.level.json` | 40×40 | 1600 | 5 | all | 5 | 59 | %96 | Easy |
| 4 | **Triangle** | `level-79-geometry-triangle.level.json` | 40×40 | 1600 | 5 | all | 5 | 64 | %92 | Easy |
| 5 | **Trapezoid** | `level-2563-geometry-trapezoid.level.json` | 40×40 | 1600 | 5 | all | 5 | 57 | %92 | Easy |
| 6 | **Rectangle** | `level-80-geometry-rectangle.level.json` | 40×40 | 1600 | 5 | all | 5 | 65 | %88 | Medium |
| 7 | **Parallelogram** | `level-2564-geometry-parallelogram.level.json` | 40×40 | 1600 | 5 | all | 5 | 67 | %88 | Medium |
| 8 | **Diamond** | `level-81-geometry-diamond.level.json` | 40×40 | 1600 | 5 | all | 5 | 70 | %83 | Medium |
| 9 | **Cross Shape** | `level-2565-geometry-cross-shape.level.json` | 40×40 | 1600 | 5 | all | 5 | 64 | %83 | Medium |
| 10 | **Oval** | `level-82-geometry-oval.level.json` | 40×40 | 1600 | 5 | all | 5 | 66 | %79 | Medium |
| 11 | **Heptagon** | `level-2566-geometry-heptagon.level.json` | 40×40 | 1600 | 5 | all | 5 | 71 | %79 | Medium |
| 12 | **Pentagon** | `level-83-geometry-pentagon.level.json` | 40×40 | 1600 | 5 | all | 5 | 65 | %75 | Medium |
| 13 | **Decagon** | `level-2567-geometry-decagon.level.json` | 40×40 | 1600 | 5 | all | 5 | 60 | %75 | Medium |
| 14 | **Heart Shape** | `level-2568-geometry-heart-shape.level.json` | 40×40 | 1600 | 5 | all | 5 | 63 | %71 | Medium |
| 15 | **Sphere** | `level-2569-geometry-sphere.level.json` | 40×40 | 1600 | 5 | all | 5 | 62 | %71 | Medium |
| 16 | **Hexagon** | `level-84-geometry-hexagon.level.json` | 40×40 | 1600 | 5 | all | 5 | 56 | %67 | Medium |
| 17 | **Cylinder** | `level-2570-geometry-cylinder.level.json` | 40×40 | 1600 | 5 | all | 5 | 69 | %62 | Hard |
| 18 | **Cone** | `level-2571-geometry-cone.level.json` | 40×40 | 1600 | 5 | all | 5 | 58 | %62 | Hard |
| 19 | **Octagon** | `level-85-geometry-octagon.level.json` | 40×40 | 1600 | 5 | all | 5 | 62 | %58 | Hard |
| 20 | **Triangular Prism** | `level-2572-geometry-triangular-prism.level.json` | 40×40 | 1600 | 5 | all | 5 | 63 | %54 | Hard |
| 21 | **Star** | `level-86-geometry-star.level.json` | 40×40 | 1600 | 5 | all | 5 | 72 | %50 | Hard |
| 22 | **Torus** | `level-2573-geometry-torus.level.json` | 40×40 | 1600 | 5 | all | 5 | 67 | %46 | Hard |
| 23 | **Cube** | `level-87-geometry-cube.level.json` | 40×40 | 1600 | 5 | all | 5 | 61 | %42 | Expert |
| 24 | **Pyramid** | `level-88-geometry-pyramid.level.json` | 40×40 | 1600 | 5 | all | 5 | 65 | %38 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Sun** | `level-207-planet-sun.level.json` | 44×44 | 1936 | 6 | all | 5 | 61 | %100 | Easy |
| 2 | **Mercury** | `level-208-planet-mercury.level.json` | 44×44 | 1936 | 5 | all | 5 | 69 | %96 | Easy |
| 3 | **Eris** | `level-2574-planet-eris.level.json` | 44×44 | 1936 | 5 | all | 5 | 59 | %96 | Easy |
| 4 | **Venus** | `level-209-planet-venus.level.json` | 44×44 | 1936 | 5 | all | 5 | 55 | %92 | Easy |
| 5 | **Haumea** | `level-2575-planet-haumea.level.json` | 44×44 | 1936 | 5 | all | 5 | 65 | %92 | Easy |
| 6 | **Earth** | `level-210-planet-earth.level.json` | 44×44 | 1936 | 6 | all | 5 | 68 | %88 | Medium |
| 7 | **Makemake** | `level-2576-planet-makemake.level.json` | 44×44 | 1936 | 5 | all | 5 | 56 | %88 | Medium |
| 8 | **Moon** | `level-211-planet-moon.level.json` | 44×44 | 1936 | 5 | all | 5 | 58 | %83 | Medium |
| 9 | **Charon** | `level-2577-planet-charon.level.json` | 44×44 | 1936 | 5 | all | 5 | 68 | %83 | Medium |
| 10 | **Callisto** | `level-2578-planet-callisto.level.json` | 44×44 | 1936 | 5 | all | 5 | 69 | %79 | Medium |
| 11 | **Phobos** | `level-2579-planet-phobos.level.json` | 44×44 | 1936 | 5 | all | 5 | 69 | %79 | Medium |
| 12 | **Mars** | `level-212-planet-mars.level.json` | 44×44 | 1936 | 6 | all | 5 | 66 | %75 | Medium |
| 13 | **Europa** | `level-2580-planet-europa.level.json` | 44×44 | 1936 | 5 | all | 5 | 71 | %75 | Medium |
| 14 | **Ceres** | `level-2581-planet-ceres.level.json` | 44×44 | 1936 | 6 | all | 5 | 62 | %71 | Medium |
| 15 | **Io** | `level-2582-planet-io.level.json` | 44×44 | 1936 | 6 | all | 5 | 68 | %71 | Medium |
| 16 | **Jupiter** | `level-213-planet-jupiter.level.json` | 44×44 | 1936 | 7 | all | 5 | 74 | %67 | Medium |
| 17 | **Titan** | `level-2583-planet-titan.level.json` | 44×44 | 1936 | 6 | all | 5 | 70 | %62 | Hard |
| 18 | **Triton** | `level-2584-planet-triton.level.json` | 44×44 | 1936 | 6 | all | 5 | 64 | %62 | Hard |
| 19 | **Saturn** | `level-214-planet-saturn.level.json` | 44×44 | 1936 | 7 | all | 5 | 68 | %58 | Hard |
| 20 | **Ganymede** | `level-2585-planet-ganymede.level.json` | 44×44 | 1936 | 6 | all | 5 | 58 | %54 | Hard |
| 21 | **Enceladus** | `level-2586-planet-enceladus.level.json` | 44×44 | 1936 | 7 | all | 5 | 70 | %54 | Hard |
| 22 | **Uranus** | `level-215-planet-uranus.level.json` | 44×44 | 1936 | 5 | all | 5 | 69 | %50 | Hard |
| 23 | **Neptune** | `level-216-planet-neptune.level.json` | 44×44 | 1936 | 6 | all | 5 | 69 | %42 | Expert |
| 24 | **Pluto** | `level-217-planet-pluto.level.json` | 44×44 | 1936 | 5 | all | 5 | 74 | %38 | Expert |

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
| 11 | **No Entry** | `level-310-sign-no-entry.level.json` | 40×40 | 1600 | 4 | all | 5 | 67 | %92 | Easy |
| 12 | **Dead End** | `level-2588-sign-dead-end.level.json` | 40×40 | 1600 | 5 | all | 5 | 68 | %92 | Easy |
| 13 | **Side Road** | `level-2903-sign-side-road.level.json` | 40×40 | 1600 | 5 | all | 5 | 66 | %92 | Easy |
| 14 | **No Stopping** | `level-2904-sign-no-stopping.level.json` | 40×40 | 1600 | 4 | all | 5 | 65 | %92 | Easy |
| 15 | **First Aid** | `level-2905-sign-first-aid.level.json` | 40×40 | 1600 | 5 | all | 5 | 62 | %92 | Easy |
| 16 | **Parking** | `level-311-sign-parking.level.json` | 40×40 | 1600 | 4 | all | 5 | 69 | %88 | Medium |
| 17 | **No Parking** | `level-2589-sign-no-parking.level.json` | 40×40 | 1600 | 4 | all | 5 | 59 | %88 | Medium |
| 18 | **Tourist Information** | `level-2906-sign-information.level.json` | 40×40 | 1600 | 5 | all | 5 | 62 | %88 | Medium |
| 19 | **Keep Right** | `level-2907-sign-keep-right.level.json` | 40×40 | 1600 | 4 | all | 5 | 65 | %88 | Medium |
| 20 | **End of Priority Road** | `level-2908-sign-end-of-priority-road.level.json` | 40×40 | 1600 | 5 | all | 5 | 70 | %88 | Medium |
| 21 | **Pedestrian Crossing** | `level-312-sign-pedestrian-crossing.level.json` | 40×40 | 1600 | 5 | all | 5 | 69 | %83 | Medium |
| 22 | **Narrow Road** | `level-2590-sign-narrow-road.level.json` | 40×40 | 1600 | 5 | all | 5 | 62 | %83 | Medium |
| 23 | **Minimum Speed** | `level-2909-sign-minimum-speed.level.json` | 40×40 | 1600 | 4 | all | 5 | 64 | %83 | Medium |
| 24 | **Speed Limit 30** | `level-2910-sign-speed-limit-30.level.json` | 40×40 | 1600 | 5 | all | 5 | 53 | %83 | Medium |
| 25 | **Turn Right Only** | `level-2911-sign-turn-right-only.level.json` | 40×40 | 1600 | 4 | all | 5 | 67 | %83 | Medium |
| 26 | **Speed Limit 50** | `level-313-sign-speed-limit-50.level.json` | 40×40 | 1600 | 5 | all | 5 | 65 | %79 | Medium |
| 27 | **Two-Way Traffic** | `level-2591-sign-two-way-traffic.level.json` | 40×40 | 1600 | 5 | all | 5 | 62 | %79 | Medium |
| 28 | **Ahead or Right** | `level-2912-sign-ahead-or-right.level.json` | 40×40 | 1600 | 4 | all | 5 | 66 | %79 | Medium |
| 29 | **Dangerous Bend** | `level-2913-sign-dangerous-bend.level.json` | 40×40 | 1600 | 5 | all | 5 | 59 | %79 | Medium |
| 30 | **Road Narrows Right** | `level-2914-sign-road-narrows-right.level.json` | 40×40 | 1600 | 5 | all | 5 | 74 | %79 | Medium |
| 31 | **No Left Turn** | `level-314-sign-no-left-turn.level.json` | 40×40 | 1600 | 5 | all | 5 | 60 | %75 | Medium |
| 32 | **Roundabout** | `level-2592-sign-roundabout.level.json` | 40×40 | 1600 | 4 | all | 5 | 61 | %75 | Medium |
| 33 | **Crossing Countdown** | `level-2915-sign-crossing-countdown.level.json` | 40×40 | 1600 | 4 | all | 5 | 66 | %75 | Medium |
| 34 | **Speed Bump** | `level-2916-sign-speed-bump.level.json` | 40×40 | 1600 | 5 | all | 5 | 66 | %75 | Medium |
| 35 | **Give Way to Oncoming** | `level-2917-sign-give-way-to-oncoming.level.json` | 40×40 | 1600 | 5 | all | 5 | 56 | %75 | Medium |
| 36 | **Steep Hill** | `level-2593-sign-steep-hill.level.json` | 40×40 | 1600 | 5 | all | 5 | 68 | %71 | Medium |
| 37 | **Railroad Crossing** | `level-2594-sign-railroad-crossing.level.json` | 40×40 | 1600 | 5 | all | 5 | 55 | %71 | Medium |
| 38 | **Priority over Oncoming** | `level-2918-sign-priority-over-oncoming.level.json` | 40×40 | 1600 | 5 | all | 5 | 61 | %71 | Medium |
| 39 | **Pass Either Side** | `level-2919-sign-pass-either-side.level.json` | 40×40 | 1600 | 4 | all | 5 | 59 | %71 | Medium |
| 40 | **No Right Turn** | `level-2920-sign-no-right-turn.level.json` | 40×40 | 1600 | 5 | all | 5 | 64 | %71 | Medium |
| 41 | **No U-Turn** | `level-315-sign-no-u-turn.level.json` | 40×40 | 1600 | 5 | all | 5 | 62 | %67 | Medium |
| 42 | **Width Limit** | `level-2921-sign-width-limit.level.json` | 40×40 | 1600 | 5 | all | 5 | 73 | %67 | Medium |
| 43 | **Height Limit** | `level-2922-sign-height-limit.level.json` | 40×40 | 1600 | 5 | all | 5 | 73 | %67 | Medium |
| 44 | **Weight Limit** | `level-2923-sign-weight-limit.level.json` | 40×40 | 1600 | 5 | all | 5 | 73 | %67 | Medium |
| 45 | **Double Bend** | `level-2924-sign-double-bend.level.json` | 40×40 | 1600 | 5 | all | 5 | 65 | %67 | Medium |
| 46 | **Bicycle Lane** | `level-2595-sign-bicycle-lane.level.json` | 40×40 | 1600 | 4 | all | 5 | 59 | %62 | Hard |
| 47 | **No Overtaking** | `level-2596-sign-no-overtaking.level.json` | 40×40 | 1600 | 5 | all | 5 | 64 | %62 | Hard |
| 48 | **Motorway Start** | `level-2925-sign-motorway.level.json` | 40×40 | 1600 | 4 | all | 5 | 67 | %62 | Hard |
| 49 | **End of Motorway** | `level-2926-sign-end-of-motorway.level.json` | 40×40 | 1600 | 5 | all | 5 | 68 | %62 | Hard |
| 50 | **Campsite** | `level-2927-sign-camping.level.json` | 40×40 | 1600 | 5 | all | 5 | 68 | %62 | Hard |
| 51 | **School Crossing** | `level-316-sign-school-crossing.level.json` | 40×40 | 1600 | 5 | all | 5 | 58 | %58 | Hard |
| 52 | **Gated Crossing** | `level-2928-sign-gated-crossing.level.json` | 40×40 | 1600 | 5 | all | 5 | 62 | %58 | Hard |
| 53 | **Tunnel** | `level-2929-sign-tunnel.level.json` | 40×40 | 1600 | 5 | all | 5 | 57 | %58 | Hard |
| 54 | **Low-Flying Aircraft** | `level-2930-sign-low-flying-aircraft.level.json` | 40×40 | 1600 | 5 | all | 5 | 55 | %58 | Hard |
| 55 | **End of Restrictions** | `level-2931-sign-end-of-restrictions.level.json` | 40×40 | 1600 | 4 | all | 5 | 63 | %58 | Hard |
| 56 | **Falling Rocks** | `level-2597-sign-falling-rocks.level.json` | 40×40 | 1600 | 5 | all | 5 | 55 | %54 | Hard |
| 57 | **No Motor Vehicles** | `level-2932-sign-no-motor-vehicles.level.json` | 40×40 | 1600 | 5 | all | 5 | 63 | %54 | Hard |
| 58 | **No Buses** | `level-2933-sign-no-buses.level.json` | 40×40 | 1600 | 5 | all | 5 | 60 | %54 | Hard |
| 59 | **Length Limit** | `level-2934-sign-length-limit.level.json` | 40×40 | 1600 | 5 | all | 5 | 56 | %54 | Hard |
| 60 | **Axle Weight Limit** | `level-2935-sign-axle-weight-limit.level.json` | 40×40 | 1600 | 5 | all | 5 | 64 | %54 | Hard |
| 61 | **Slippery Road** | `level-317-sign-slippery-road.level.json` | 40×40 | 1600 | 5 | all | 5 | 73 | %50 | Hard |
| 62 | **Restaurant** | `level-2936-sign-restaurant.level.json` | 40×40 | 1600 | 5 | all | 5 | 63 | %50 | Hard |
| 63 | **Telephone Sign** | `level-2937-sign-telephone.level.json` | 40×40 | 1600 | 5 | all | 5 | 70 | %50 | Hard |
| 64 | **Icy Road** | `level-2938-sign-icy-road.level.json` | 40×40 | 1600 | 5 | all | 5 | 68 | %50 | Hard |
| 65 | **Crosswind** | `level-2939-sign-crosswind.level.json` | 40×40 | 1600 | 5 | all | 5 | 64 | %50 | Hard |
| 66 | **Deer Crossing** | `level-2598-sign-deer-crossing.level.json` | 40×40 | 1600 | 5 | all | 5 | 60 | %46 | Hard |
| 67 | **Hotel Sign** | `level-2940-sign-hotel.level.json` | 40×40 | 1600 | 5 | all | 5 | 64 | %46 | Hard |
| 68 | **Caravan Site** | `level-2941-sign-caravan-site.level.json` | 40×40 | 1600 | 5 | all | 5 | 71 | %46 | Hard |
| 69 | **Bus Stop Sign** | `level-2942-sign-bus-stop.level.json` | 40×40 | 1600 | 5 | all | 5 | 69 | %46 | Hard |
| 70 | **No Trucks** | `level-2943-sign-no-trucks.level.json` | 40×40 | 1600 | 5 | all | 5 | 61 | %46 | Hard |
| 71 | **Road Works** | `level-318-sign-road-works.level.json` | 40×40 | 1600 | 5 | all | 5 | 59 | %42 | Expert |
| 72 | **No Handcarts** | `level-2944-sign-no-handcarts.level.json` | 40×40 | 1600 | 5 | all | 5 | 61 | %42 | Expert |
| 73 | **Disabled Parking** | `level-2945-sign-disabled-parking.level.json` | 40×40 | 1600 | 4 | all | 5 | 65 | %42 | Expert |
| 74 | **Pedestrian Path** | `level-2946-sign-pedestrian-path.level.json` | 40×40 | 1600 | 4 | all | 5 | 61 | %42 | Expert |
| 75 | **No Horns** | `level-2947-sign-no-horns.level.json` | 40×40 | 1600 | 5 | all | 5 | 67 | %42 | Expert |
| 76 | **Traffic Lights** | `level-319-sign-traffic-lights.level.json` | 40×40 | 1600 | 7 | all | 5 | 67 | %38 | Expert |
| 77 | **Repair Shop** | `level-2948-sign-repair-shop.level.json` | 40×40 | 1600 | 5 | all | 5 | 65 | %38 | Expert |
| 78 | **Filling Station** | `level-2949-sign-filling-station.level.json` | 40×40 | 1600 | 5 | all | 5 | 58 | %38 | Expert |
| 79 | **Cafeteria** | `level-2950-sign-cafeteria.level.json` | 40×40 | 1600 | 5 | all | 5 | 67 | %38 | Expert |
| 80 | **Tram Stop** | `level-2951-sign-tram-stop.level.json` | 40×40 | 1600 | 5 | all | 5 | 66 | %38 | Expert |
| 81 | **End of Speed Limit** | `level-2952-sign-end-of-speed-limit.level.json` | 40×40 | 1600 | 4 | all | 5 | 70 | %33 | Expert |
| 82 | **Opening Bridge** | `level-2953-sign-opening-bridge.level.json` | 40×40 | 1600 | 5 | all | 5 | 59 | %33 | Expert |
| 83 | **Tram Crossing** | `level-2954-sign-tram-crossing.level.json` | 40×40 | 1600 | 5 | all | 5 | 68 | %33 | Expert |
| 84 | **Snow Chains** | `level-2955-sign-snow-chains.level.json` | 40×40 | 1600 | 4 | all | 5 | 58 | %33 | Expert |
| 85 | **No Pedestrian Access** | `level-2956-sign-no-pedestrians.level.json` | 40×40 | 1600 | 5 | all | 5 | 64 | %29 | Expert |
| 86 | **No Overtaking for Trucks** | `level-2957-sign-no-overtaking-trucks.level.json` | 40×40 | 1600 | 5 | all | 5 | 61 | %29 | Expert |
| 87 | **Taxi Stand** | `level-2958-sign-taxi-stand.level.json` | 40×40 | 1600 | 6 | all | 5 | 65 | %29 | Expert |
| 88 | **No Motorcycles** | `level-2959-sign-no-motorcycles.level.json` | 40×40 | 1600 | 5 | all | 5 | 61 | %29 | Expert |
| 89 | **Cattle Crossing** | `level-2960-sign-cattle-crossing.level.json` | 40×40 | 1600 | 5 | all | 5 | 69 | %29 | Expert |
| 90 | **No Tractors** | `level-2961-sign-no-tractors.level.json` | 40×40 | 1600 | 5 | all | 5 | 65 | %25 | Expert |
| 91 | **No Dangerous Goods** | `level-2962-sign-no-dangerous-goods.level.json` | 40×40 | 1600 | 6 | all | 5 | 61 | %25 | Expert |
| 92 | **Loose Gravel** | `level-2963-sign-loose-gravel.level.json` | 40×40 | 1600 | 5 | all | 5 | 65 | %25 | Expert |
| 93 | **Soft Verge** | `level-2964-sign-soft-verge.level.json` | 40×40 | 1600 | 5 | all | 5 | 66 | %25 | Expert |
| 94 | **No Cycling** | `level-2965-sign-no-bicycles.level.json` | 40×40 | 1600 | 5 | all | 5 | 60 | %21 | Expert |
| 95 | **Bridleway** | `level-2966-sign-bridleway.level.json` | 40×40 | 1600 | 4 | all | 5 | 55 | %21 | Expert |
| 96 | **Quayside** | `level-2967-sign-quayside.level.json` | 40×40 | 1600 | 5 | all | 5 | 60 | %17 | Expert |
| 97 | **Cycle Crossing** | `level-2968-sign-cycle-crossing.level.json` | 40×40 | 1600 | 5 | all | 5 | 69 | %17 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Dump Truck** | `level-320-construction-dump-truck.level.json` | 48×48 | 2304 | 8 | all | 5 | 72 | %100 | Easy |
| 2 | **Bulldozer** | `level-321-construction-bulldozer.level.json` | 48×48 | 2304 | 8 | all | 5 | 70 | %96 | Easy |
| 3 | **Hard Hat** | `level-2599-construction-hard-hat.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %96 | Easy |
| 4 | **Road Roller** | `level-322-construction-road-roller.level.json` | 48×48 | 2304 | 8 | all | 5 | 66 | %92 | Easy |
| 5 | **Jackhammer** | `level-2600-construction-jackhammer.level.json` | 48×36 | 1728 | 6 | all | 5 | 59 | %92 | Easy |
| 6 | **Forklift** | `level-323-construction-forklift.level.json` | 48×48 | 2304 | 8 | all | 5 | 68 | %88 | Medium |
| 7 | **Scissor Lift** | `level-2601-construction-scissor-lift.level.json` | 48×48 | 2304 | 6 | all | 5 | 73 | %88 | Medium |
| 8 | **Cement Mixer** | `level-324-construction-cement-mixer.level.json` | 48×48 | 2304 | 8 | all | 5 | 67 | %83 | Medium |
| 9 | **Motor Grader** | `level-2602-construction-motor-grader.level.json` | 48×48 | 2304 | 8 | all | 5 | 64 | %83 | Medium |
| 10 | **Wheel Loader** | `level-325-construction-wheel-loader.level.json` | 48×48 | 2304 | 8 | all | 5 | 66 | %79 | Medium |
| 11 | **Pile Driver** | `level-2603-construction-pile-driver.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %79 | Medium |
| 12 | **Excavator** | `level-326-construction-excavator.level.json` | 48×48 | 2304 | 8 | sides | 5 | 62 | %75 | Medium |
| 13 | **Trencher** | `level-2604-construction-trencher.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %75 | Medium |
| 14 | **Telehandler** | `level-2605-construction-telehandler.level.json` | 48×48 | 2304 | 8 | all | 5 | 65 | %71 | Medium |
| 15 | **Concrete Pump** | `level-2606-construction-concrete-pump.level.json` | 48×48 | 2304 | 8 | all | 5 | 71 | %71 | Medium |
| 16 | **Backhoe Loader** | `level-327-construction-backhoe-loader.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %67 | Medium |
| 17 | **Drill Rig** | `level-2607-construction-drill-rig.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %62 | Hard |
| 18 | **Wrecking Ball** | `level-2608-construction-wrecking-ball.level.json` | 48×48 | 2304 | 8 | all | 5 | 71 | %62 | Hard |
| 19 | **Skid Steer** | `level-328-construction-skid-steer.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 64 | %58 | Hard |
| 20 | **Cherry Picker** | `level-2609-construction-cherry-picker.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %54 | Hard |
| 21 | **Asphalt Paver** | `level-329-construction-asphalt-paver.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 69 | %50 | Hard |
| 22 | **Scaffolding** | `level-2610-construction-scaffolding.level.json` | 48×48 | 2304 | 10 | all | 5 | 74 | %46 | Hard |
| 23 | **Mobile Crane** | `level-330-construction-mobile-crane.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 66 | %42 | Expert |
| 24 | **Tower Crane** | `level-331-construction-tower-crane.level.json` | 48×48 | 2304 | 9 | all | 5 | 70 | %38 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Starfish** | `level-332-sea-starfish.level.json` | 48×48 | 2304 | 5 | all | 5 | 72 | %100 | Easy |
| 2 | **Jellyfish** | `level-333-sea-jellyfish.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %100 | Easy |
| 3 | **Sea Urchin** | `level-2611-sea-urchin.level.json` | 48×48 | 2304 | 5 | all | 5 | 65 | %96 | Easy |
| 4 | **Crab** | `level-334-sea-crab.level.json` | 48×48 | 2304 | 7 | all | 5 | 64 | %96 | Easy |
| 5 | **Sea Slug** | `level-2612-sea-slug.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %92 | Easy |
| 6 | **Seahorse** | `level-335-sea-seahorse.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %88 | Medium |
| 7 | **Clam** | `level-2613-sea-clam.level.json` | 48×48 | 2304 | 7 | all | 5 | 62 | %88 | Medium |
| 8 | **Pufferfish** | `level-336-sea-pufferfish.level.json` | 48×48 | 2304 | 8 | all | 5 | 62 | %83 | Medium |
| 9 | **Manatee** | `level-2614-sea-manatee.level.json` | 48×48 | 2304 | 7 | all | 5 | 68 | %83 | Medium |
| 10 | **Octopus** | `level-337-sea-octopus.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 59 | %79 | Medium |
| 11 | **Walrus** | `level-2615-sea-walrus.level.json` | 48×48 | 2304 | 8 | all | 5 | 67 | %79 | Medium |
| 12 | **Dolphin** | `level-338-sea-dolphin.level.json` | 48×48 | 2304 | 8 | all | 5 | 74 | %75 | Medium |
| 13 | **Sea Turtle** | `level-2616-sea-turtle.level.json` | 48×48 | 2304 | 8 | all | 5 | 70 | %75 | Medium |
| 14 | **Anglerfish** | `level-2617-sea-anglerfish.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 71 | %71 | Medium |
| 15 | **Swordfish** | `level-2618-sea-swordfish.level.json` | 48×48 | 2304 | 9 | all | 5 | 66 | %71 | Medium |
| 16 | **Whale** | `level-339-sea-whale.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 63 | %67 | Medium |
| 17 | **Sea Otter** | `level-2619-sea-otter.level.json` | 48×48 | 2304 | 9 | sides | 5 | 67 | %67 | Medium |
| 18 | **Sea Anemone** | `level-2620-sea-anemone.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %62 | Hard |
| 19 | **Shark** | `level-340-sea-shark.level.json` | 48×48 | 2304 | 8 | sides | 5 | 73 | %58 | Hard |
| 20 | **Hermit Crab** | `level-2621-sea-hermit-crab.level.json` | 48×48 | 2304 | 9 | sides | 5 | 74 | %58 | Hard |
| 21 | **Stingray** | `level-341-sea-stingray.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %50 | Hard |
| 22 | **Moray Eel** | `level-2622-sea-moray-eel.level.json` | 48×48 | 2304 | 9 | all | 5 | 74 | %50 | Hard |
| 23 | **Lobster** | `level-342-sea-lobster.level.json` | 48×48 | 2304 | 7 | all | 5 | 71 | %42 | Expert |
| 24 | **Squid** | `level-343-sea-squid.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 78 | %38 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Shooting Star** | `level-344-space-shooting-star.level.json` | 48×48 | 2304 | 4 | all | 5 | 71 | %100 | Easy |
| 2 | **Comet** | `level-345-space-comet.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %96 | Easy |
| 3 | **Asteroid** | `level-2623-space-asteroid.level.json` | 48×48 | 2304 | 5 | all | 5 | 63 | %96 | Easy |
| 4 | **Space Rocket** | `level-346-space-rocket.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %92 | Easy |
| 5 | **Black Hole** | `level-2624-space-black-hole.level.json` | 48×48 | 2304 | 5 | all | 5 | 62 | %92 | Easy |
| 6 | **UFO** | `level-347-space-ufo.level.json` | 48×48 | 2304 | 8 | all | 5 | 69 | %88 | Medium |
| 7 | **Solar Eclipse** | `level-2625-space-solar-eclipse.level.json` | 48×48 | 2304 | 6 | all | 5 | 73 | %88 | Medium |
| 8 | **Satellite** | `level-348-space-satellite.level.json` | 48×48 | 2304 | 9 | all | 5 | 69 | %83 | Medium |
| 9 | **Nebula** | `level-2626-space-nebula.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %83 | Medium |
| 10 | **Alien** | `level-349-space-alien.level.json` | 48×36 | 1728 | 7 | all | 5 | 63 | %79 | Medium |
| 11 | **Pulsar** | `level-2627-space-pulsar.level.json` | 48×36 | 1728 | 6 | all | 5 | 61 | %79 | Medium |
| 12 | **Telescope** | `level-350-space-telescope.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %75 | Medium |
| 13 | **Supernova** | `level-2628-space-supernova.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %75 | Medium |
| 14 | **Wormhole** | `level-2629-space-wormhole.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %71 | Medium |
| 15 | **Star Cluster** | `level-2630-space-star-cluster.level.json` | 48×48 | 2304 | 7 | all | 5 | 74 | %71 | Medium |
| 16 | **Astronaut** | `level-351-space-astronaut.level.json` | 48×48 | 2304 | 10 | all | 5 | 68 | %67 | Medium |
| 17 | **Space Helmet** | `level-2631-space-helmet.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %62 | Hard |
| 18 | **Radio Telescope** | `level-2632-space-radio-telescope.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %62 | Hard |
| 19 | **Rover** | `level-352-space-rover.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 67 | %58 | Hard |
| 20 | **Exoplanet** | `level-2633-space-exoplanet.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %54 | Hard |
| 21 | **Space Shuttle** | `level-353-space-shuttle.level.json` | 48×48 | 2304 | 8 | all | 5 | 65 | %50 | Hard |
| 22 | **Moon Base** | `level-2634-space-moon-base.level.json` | 48×48 | 2304 | 9 | all | 5 | 74 | %46 | Hard |
| 23 | **Space Station** | `level-354-space-station.level.json` | 48×48 | 2304 | 9 | all | 5 | 66 | %42 | Expert |
| 24 | **Galaxy** | `level-355-space-galaxy.level.json` | 48×48 | 2304 | 8 | all | 5 | 73 | %38 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Strawberry** | `level-3137-fruit-strawberry.level.json` | 36×36 | 1296 | 6 | all | 5 | 66 | %100 | Easy |
| 2 | **Apple** | `level-356-fruit-apple.level.json` | 36×36 | 1296 | 6 | all | 5 | 57 | %96 | Easy |
| 3 | **Pomegranate** | `level-2479-fruit-pomegranate.level.json` | 36×36 | 1296 | 5 | all | 5 | 59 | %96 | Easy |
| 4 | **Cherry** | `level-357-fruit-cherry.level.json` | 36×36 | 1296 | 6 | all | 5 | 66 | %92 | Easy |
| 5 | **Lemon** | `level-358-fruit-lemon.level.json` | 36×36 | 1296 | 5 | bottom | 5 | 67 | %88 | Medium |
| 6 | **Grapefruit** | `level-2480-fruit-grapefruit.level.json` | 36×36 | 1296 | 5 | all | 5 | 60 | %88 | Medium |
| 7 | **Orange** | `level-359-fruit-orange.level.json` | 36×36 | 1296 | 8 | all | 5 | 59 | %83 | Medium |
| 8 | **Pear** | `level-360-fruit-pear.level.json` | 36×36 | 1296 | 6 | all | 5 | 57 | %79 | Medium |
| 9 | **Papaya** | `level-2481-fruit-papaya.level.json` | 36×36 | 1296 | 6 | all | 5 | 54 | %79 | Medium |
| 10 | **Banana** | `level-361-fruit-banana.level.json` | 36×36 | 1296 | 6 | all | 5 | 61 | %75 | Medium |
| 11 | **Raspberry** | `level-2482-fruit-raspberry.level.json` | 36×36 | 1296 | 6 | all | 5 | 58 | %71 | Medium |
| 12 | **Persimmon** | `level-2483-fruit-persimmon.level.json` | 36×36 | 1296 | 6 | all | 5 | 61 | %71 | Medium |
| 13 | **Peach** | `level-362-fruit-peach.level.json` | 36×36 | 1296 | 9 | all | 5 | 62 | %67 | Medium |
| 14 | **Dragon Fruit** | `level-2484-fruit-dragon-fruit.level.json` | 36×36 | 1296 | 6 | all | 5 | 60 | %62 | Hard |
| 15 | **Blackberry** | `level-2485-fruit-blackberry.level.json` | 36×36 | 1296 | 6 | all | 5 | 55 | %62 | Hard |
| 16 | **Kiwi** | `level-363-fruit-kiwi.level.json` | 36×36 | 1296 | 8 | all | 5 | 67 | %58 | Hard |
| 17 | **Lychee** | `level-2486-fruit-lychee.level.json` | 36×36 | 1296 | 6 | all | 5 | 59 | %54 | Hard |
| 18 | **Plum** | `level-2487-fruit-plum.level.json` | 36×36 | 1296 | 7 | all | 5 | 62 | %54 | Hard |
| 19 | **Grapes** | `level-364-fruit-grapes.level.json` | 36×36 | 1296 | 7 | all | 5 | 69 | %50 | Hard |
| 20 | **Fig** | `level-2488-fruit-fig.level.json` | 36×36 | 1296 | 7 | all | 5 | 64 | %46 | Hard |
| 21 | **Passion Fruit** | `level-2489-fruit-passion-fruit.level.json` | 36×36 | 1296 | 7 | all | 5 | 70 | %46 | Hard |
| 22 | **Pineapple** | `level-365-fruit-pineapple.level.json` | 36×36 | 1296 | 6 | all | 5 | 67 | %42 | Expert |
| 23 | **Apricot** | `level-2490-fruit-apricot.level.json` | 36×36 | 1296 | 8 | all | 5 | 57 | %38 | Expert |
| 24 | Watermelon | `level-10-watermelon.level.json` | 46×35 | 1610 | 5 | bottom | 5 | 62 | %33 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Tomato** | `level-366-vegetable-tomato.level.json` | 36×36 | 1296 | 6 | all | 5 | 69 | %100 | Easy |
| 2 | **Carrot** | `level-367-vegetable-carrot.level.json` | 36×36 | 1296 | 6 | all | 5 | 54 | %96 | Easy |
| 3 | **Asparagus** | `level-2635-vegetable-asparagus.level.json` | 36×36 | 1296 | 5 | all | 5 | 66 | %96 | Easy |
| 4 | **Potato** | `level-368-vegetable-potato.level.json` | 36×36 | 1296 | 5 | all | 5 | 57 | %92 | Easy |
| 5 | **Cabbage** | `level-2636-vegetable-cabbage.level.json` | 36×36 | 1296 | 5 | all | 5 | 59 | %92 | Easy |
| 6 | **Onion** | `level-369-vegetable-onion.level.json` | 36×36 | 1296 | 6 | all | 5 | 55 | %88 | Medium |
| 7 | **Zucchini** | `level-2637-vegetable-zucchini.level.json` | 36×36 | 1296 | 6 | all | 5 | 63 | %88 | Medium |
| 8 | **Radish** | `level-370-vegetable-radish.level.json` | 36×36 | 1296 | 8 | all | 5 | 56 | %83 | Medium |
| 9 | **Beetroot** | `level-2638-vegetable-beetroot.level.json` | 36×36 | 1296 | 6 | all | 5 | 56 | %83 | Medium |
| 10 | **Pepper** | `level-371-vegetable-pepper.level.json` | 36×36 | 1296 | 7 | all | 5 | 64 | %79 | Medium |
| 11 | **Lettuce** | `level-2639-vegetable-lettuce.level.json` | 36×36 | 1296 | 6 | all | 5 | 63 | %79 | Medium |
| 12 | **Cucumber** | `level-372-vegetable-cucumber.level.json` | 36×36 | 1296 | 6 | all | 5 | 60 | %75 | Medium |
| 13 | **Cauliflower** | `level-2640-vegetable-cauliflower.level.json` | 36×36 | 1296 | 6 | all | 5 | 67 | %75 | Medium |
| 14 | **Brussels Sprouts** | `level-2641-vegetable-brussels-sprouts.level.json` | 36×36 | 1296 | 6 | all | 5 | 61 | %71 | Medium |
| 15 | **Artichoke** | `level-2642-vegetable-artichoke.level.json` | 36×36 | 1296 | 7 | all | 5 | 56 | %71 | Medium |
| 16 | **Eggplant** | `level-373-vegetable-eggplant.level.json` | 36×36 | 1296 | 6 | all | 5 | 68 | %67 | Medium |
| 17 | **Celery** | `level-2643-vegetable-celery.level.json` | 36×36 | 1296 | 7 | all | 5 | 65 | %62 | Hard |
| 18 | **Leek** | `level-2644-vegetable-leek.level.json` | 36×36 | 1296 | 9 | all | 5 | 61 | %62 | Hard |
| 19 | **Corn** | `level-374-vegetable-corn.level.json` | 36×36 | 1296 | 7 | all | 5 | 69 | %58 | Hard |
| 20 | **Green Beans** | `level-2645-vegetable-green-beans.level.json` | 36×36 | 1296 | 7 | all | 5 | 59 | %54 | Hard |
| 21 | **Peas** | `level-375-vegetable-peas.level.json` | 36×36 | 1296 | 7 | all | 5 | 64 | %50 | Hard |
| 22 | **Turnip** | `level-2646-vegetable-turnip.level.json` | 36×36 | 1296 | 8 | all | 5 | 63 | %46 | Hard |
| 23 | **Broccoli** | `level-376-vegetable-broccoli.level.json` | 36×36 | 1296 | 5 | sides | 5 | 63 | %42 | Expert |
| 24 | **Pumpkin** | `level-377-vegetable-pumpkin.level.json` | 36×36 | 1296 | 9 | all | 5 | 63 | %38 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Balloons** | `level-378-park-balloons.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %100 | Easy |
| 2 | **Log Flume** | `level-2683-park-log-flume.level.json` | 48×48 | 2304 | 8 | all | 5 | 71 | %100 | Easy |
| 3 | **Cotton Candy** | `level-379-park-cotton-candy.level.json` | 48×36 | 1728 | 6 | sides | 5 | 62 | %96 | Easy |
| 4 | **Bounce House** | `level-2684-park-bounce-house.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %96 | Easy |
| 5 | **Popcorn** | `level-380-park-popcorn.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %92 | Easy |
| 6 | **Candy Apple** | `level-2685-park-candy-apple.level.json` | 48×48 | 2304 | 6 | all | 5 | 65 | %92 | Easy |
| 7 | **Ticket** | `level-381-park-ticket.level.json` | 48×48 | 2304 | 5 | all | 5 | 62 | %88 | Medium |
| 8 | **Ring Toss** | `level-2686-park-ring-toss.level.json` | 48×48 | 2304 | 6 | all | 5 | 65 | %88 | Medium |
| 9 | **Circus Tent** | `level-382-park-circus-tent.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %83 | Medium |
| 10 | **Mini Train** | `level-2687-park-mini-train.level.json` | 48×48 | 2304 | 8 | sides | 5 | 65 | %83 | Medium |
| 11 | **Bumper Car** | `level-383-park-bumper-car.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %79 | Medium |
| 12 | **Pendulum Ride** | `level-2688-park-pendulum-ride.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 64 | %79 | Medium |
| 13 | **Swing Ride** | `level-384-park-swing-ride.level.json` | 48×48 | 2304 | 9 | all | 5 | 67 | %75 | Medium |
| 14 | **Hall of Mirrors** | `level-2689-park-hall-of-mirrors.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %75 | Medium |
| 15 | **Teacup Ride** | `level-2690-park-teacup-ride.level.json` | 48×48 | 2304 | 8 | sides | 5 | 67 | %71 | Medium |
| 16 | **Drop Tower** | `level-385-park-drop-tower.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %67 | Medium |
| 17 | **Ticket Booth** | `level-2691-park-ticket-booth.level.json` | 48×48 | 2304 | 8 | all | 5 | 68 | %62 | Hard |
| 18 | **Water Slide** | `level-2692-park-water-slide.level.json` | 48×48 | 2304 | 8 | sides | 5 | 70 | %62 | Hard |
| 19 | **Pirate Ship** | `level-386-park-pirate-ship.level.json` | 48×36 | 1728 | 7 | all | 5 | 63 | %58 | Hard |
| 20 | **Hook-a-Duck** | `level-2693-park-hook-a-duck.level.json` | 48×36 | 1728 | 9 | all | 5 | 59 | %54 | Hard |
| 21 | **Carousel** | `level-387-park-carousel.level.json` | 48×36 | 1728 | 7 | sides | 5 | 64 | %50 | Hard |
| 22 | **Sky Ride** | `level-2694-park-sky-ride.level.json` | 48×48 | 2304 | 9 | sides | 5 | 74 | %46 | Hard |
| 23 | **Ferris Wheel** | `level-388-park-ferris-wheel.level.json` | 48×48 | 2304 | 9 | all | 5 | 65 | %42 | Expert |
| 24 | **Roller Coaster** | `level-389-park-roller-coaster.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %38 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Cookie** | `level-390-food-cookie.level.json` | 36×36 | 1296 | 5 | all | 5 | 67 | %100 | Easy |
| 2 | **Donut** | `level-391-food-donut.level.json` | 36×36 | 1296 | 7 | all | 5 | 62 | %96 | Easy |
| 3 | **Cinnamon Roll** | `level-2491-food-cinnamon-roll.level.json` | 36×36 | 1296 | 5 | all | 5 | 62 | %96 | Easy |
| 4 | **Fries** | `level-392-food-fries.level.json` | 36×36 | 1296 | 5 | all | 5 | 64 | %92 | Easy |
| 5 | **Cupcake** | `level-393-food-cupcake.level.json` | 36×36 | 1296 | 7 | all | 5 | 61 | %88 | Medium |
| 6 | **Onion Rings** | `level-2492-food-onion-rings.level.json` | 36×36 | 1296 | 6 | all | 5 | 66 | %88 | Medium |
| 7 | **Sandwich** | `level-394-food-sandwich.level.json` | 36×36 | 1296 | 7 | all | 5 | 54 | %83 | Medium |
| 8 | **Hot Dog** | `level-395-food-hot-dog.level.json` | 36×36 | 1296 | 6 | all | 5 | 57 | %79 | Medium |
| 9 | **Cheesecake** | `level-2493-food-cheesecake.level.json` | 36×36 | 1296 | 6 | all | 5 | 56 | %79 | Medium |
| 10 | **Burger** | `level-396-food-burger.level.json` | 36×36 | 1296 | 7 | all | 5 | 66 | %75 | Medium |
| 11 | **Brownie** | `level-2494-food-brownie.level.json` | 36×36 | 1296 | 6 | all | 5 | 61 | %71 | Medium |
| 12 | **Milkshake** | `level-2495-food-milkshake.level.json` | 36×36 | 1296 | 6 | all | 5 | 61 | %71 | Medium |
| 13 | **Pizza** | `level-397-food-pizza.level.json` | 36×36 | 1296 | 6 | all | 5 | 54 | %67 | Medium |
| 14 | **Macaron** | `level-2496-food-macaron.level.json` | 36×36 | 1296 | 7 | all | 5 | 65 | %62 | Hard |
| 15 | **Muffin** | `level-2497-food-muffin.level.json` | 36×36 | 1296 | 7 | all | 5 | 62 | %62 | Hard |
| 16 | **Taco** | `level-398-food-taco.level.json` | 36×36 | 1296 | 7 | all | 5 | 60 | %58 | Hard |
| 17 | **Nachos** | `level-2498-food-nachos.level.json` | 36×36 | 1296 | 7 | all | 5 | 54 | %54 | Hard |
| 18 | **Kebab** | `level-2499-food-kebab.level.json` | 36×36 | 1296 | 7 | all | 5 | 60 | %54 | Hard |
| 19 | Ice Cream | `level-09-ice-cream.level.json` | 36×46 | 1656 | 7 | bottom | 5 | 62 | %50 | Hard |
| 20 | **Simit** | `level-2500-food-simit.level.json` | 36×36 | 1296 | 7 | all | 5 | 61 | %46 | Hard |
| 21 | **Lasagna** | `level-2501-food-lasagna.level.json` | 36×36 | 1296 | 8 | all | 5 | 64 | %46 | Hard |
| 22 | **Pancakes** | `level-399-food-pancakes.level.json` | 36×36 | 1296 | 7 | all | 5 | 60 | %42 | Expert |
| 23 | **Sushi** | `level-400-food-sushi.level.json` | 36×36 | 1296 | 7 | all | 5 | 60 | %38 | Expert |
| 24 | **Omelette** | `level-2502-food-omelette.level.json` | 36×36 | 1296 | 9 | all | 5 | 64 | %33 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Canoe** | `level-401-boat-canoe.level.json` | 48×48 | 2304 | 7 | all | 5 | 72 | %100 | Easy |
| 2 | **Rowboat** | `level-402-boat-rowboat.level.json` | 48×48 | 2304 | 7 | all | 5 | 71 | %96 | Easy |
| 3 | **Kayak** | `level-2647-boat-kayak.level.json` | 48×48 | 2304 | 7 | all | 5 | 73 | %96 | Easy |
| 4 | **Sailboat** | `level-403-boat-sailboat.level.json` | 48×48 | 2304 | 8 | all | 5 | 66 | %92 | Easy |
| 5 | **Rubber Dinghy** | `level-2648-boat-rubber-dinghy.level.json` | 48×48 | 2304 | 8 | all | 5 | 67 | %92 | Easy |
| 6 | **Jet Ski** | `level-404-boat-jet-ski.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %88 | Medium |
| 7 | **Catamaran** | `level-2649-boat-catamaran.level.json` | 48×48 | 2304 | 8 | all | 5 | 61 | %88 | Medium |
| 8 | **Speedboat** | `level-405-boat-speedboat.level.json` | 48×48 | 2304 | 7 | sides | 5 | 65 | %83 | Medium |
| 9 | **Icebreaker** | `level-2650-boat-icebreaker.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %83 | Medium |
| 10 | **Fishing Boat** | `level-406-boat-fishing-boat.level.json` | 48×48 | 2304 | 10 | all | 5 | 72 | %79 | Medium |
| 11 | **Lifeboat** | `level-2651-boat-lifeboat.level.json` | 48×48 | 2304 | 8 | all | 5 | 68 | %79 | Medium |
| 12 | **Tugboat** | `level-407-boat-tugboat.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %75 | Medium |
| 13 | **Hovercraft** | `level-2652-boat-hovercraft.level.json` | 48×48 | 2304 | 8 | all | 5 | 66 | %75 | Medium |
| 14 | **Aircraft Carrier** | `level-2653-boat-aircraft-carrier.level.json` | 48×48 | 2304 | 8 | sides | 5 | 68 | %71 | Medium |
| 15 | **Gondola** | `level-2654-boat-gondola.level.json` | 48×48 | 2304 | 10 | all | 5 | 71 | %67 | Medium |
| 16 | **Submarine** | `level-408-boat-submarine.level.json` | 48×48 | 2304 | 7 | all | 5 | 70 | %67 | Medium |
| 17 | **Houseboat** | `level-2655-boat-houseboat.level.json` | 48×48 | 2304 | 10 | all | 5 | 66 | %62 | Hard |
| 18 | **Paddle Steamer** | `level-2656-boat-paddle-steamer.level.json` | 48×48 | 2304 | 8 | all | 5 | 68 | %62 | Hard |
| 19 | **Ferry** | `level-409-boat-ferry.level.json` | 48×48 | 2304 | 9 | all | 5 | 70 | %58 | Hard |
| 20 | **Viking Longship** | `level-2657-boat-viking-longship.level.json` | 48×48 | 2304 | 8 | all | 5 | 64 | %54 | Hard |
| 21 | **Dragon Boat** | `level-2658-boat-dragon-boat.level.json` | 48×48 | 2304 | 9 | sides | 5 | 70 | %54 | Hard |
| 22 | **Yacht** | `level-410-boat-yacht.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %50 | Hard |
| 23 | **Cargo Ship** | `level-411-boat-cargo-ship.level.json` | 48×48 | 2304 | 11 | all | 5 | 74 | %42 | Expert |
| 24 | **Cruise Ship** | `level-412-boat-cruise-ship.level.json` | 48×48 | 2304 | 10 | all | 5 | 74 | %38 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Paper Plane** | `level-413-air-paper-plane.level.json` | 48×48 | 2304 | 4 | all | 5 | 71 | %100 | Easy |
| 2 | **Hot Air Balloon** | `level-414-air-hot-air-balloon.level.json` | 48×36 | 1728 | 6 | all | 5 | 61 | %96 | Easy |
| 3 | **Supersonic Jet** | `level-2659-air-supersonic-jet.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %96 | Easy |
| 4 | **Blimp** | `level-415-air-blimp.level.json` | 48×48 | 2304 | 7 | all | 5 | 65 | %92 | Easy |
| 5 | **Business Jet** | `level-2660-air-business-jet.level.json` | 48×48 | 2304 | 5 | all | 5 | 70 | %92 | Easy |
| 6 | **Glider** | `level-416-air-glider.level.json` | 48×48 | 2304 | 5 | all | 5 | 66 | %88 | Medium |
| 7 | **Air Ambulance** | `level-2661-air-ambulance.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %88 | Medium |
| 8 | **Biplane** | `level-417-air-biplane.level.json` | 48×48 | 2304 | 6 | all | 5 | 61 | %83 | Medium |
| 9 | **Gyrocopter** | `level-2662-air-gyrocopter.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %83 | Medium |
| 10 | **Propeller Plane** | `level-418-air-propeller-plane.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %79 | Medium |
| 11 | **Paraglider** | `level-2663-air-paraglider.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %79 | Medium |
| 12 | **Seaplane** | `level-419-air-seaplane.level.json` | 48×48 | 2304 | 7 | all | 5 | 63 | %75 | Medium |
| 13 | **Tiltrotor** | `level-2664-air-tiltrotor.level.json` | 48×48 | 2304 | 6 | all | 5 | 61 | %75 | Medium |
| 14 | **Hang Glider** | `level-2665-air-hang-glider.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %71 | Medium |
| 15 | **Crop Duster** | `level-2666-air-crop-duster.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %71 | Medium |
| 16 | **Helicopter** | `level-420-air-helicopter.level.json` | 48×48 | 2304 | 6 | all | 5 | 74 | %67 | Medium |
| 17 | **Stunt Plane** | `level-2667-air-stunt-plane.level.json` | 48×48 | 2304 | 7 | all | 5 | 63 | %62 | Hard |
| 18 | **Water Bomber** | `level-2668-air-water-bomber.level.json` | 48×48 | 2304 | 8 | all | 5 | 71 | %62 | Hard |
| 19 | **Drone** | `level-421-air-drone.level.json` | 48×48 | 2304 | 7 | all | 5 | 64 | %58 | Hard |
| 20 | **Control Tower** | `level-2669-air-control-tower.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %54 | Hard |
| 21 | **Fighter Jet** | `level-422-air-fighter-jet.level.json` | 48×48 | 2304 | 7 | all | 5 | 68 | %50 | Hard |
| 22 | **Airport** | `level-2670-air-airport.level.json` | 48×48 | 2304 | 11 | all | 5 | 71 | %46 | Hard |
| 23 | **Cargo Plane** | `level-423-air-cargo-plane.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %42 | Expert |
| 24 | **Airliner** | `level-424-air-airliner.level.json` | 48×48 | 2304 | 9 | all | 5 | 70 | %38 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Skateboard** | `level-425-land-skateboard.level.json` | 48×48 | 2304 | 7 | all | 5 | 70 | %100 | Easy |
| 2 | **Bicycle** | `level-426-land-bicycle.level.json` | 48×48 | 2304 | 6 | all | 5 | 58 | %96 | Easy |
| 3 | **Minivan** | `level-2671-land-minivan.level.json` | 48×48 | 2304 | 9 | all | 5 | 68 | %96 | Easy |
| 4 | **Motorcycle** | `level-427-land-motorcycle.level.json` | 48×48 | 2304 | 8 | all | 5 | 68 | %92 | Easy |
| 5 | **Armored Truck** | `level-2672-land-armored-truck.level.json` | 48×48 | 2304 | 9 | all | 5 | 63 | %92 | Easy |
| 6 | **Go-Kart** | `level-428-land-go-kart.level.json` | 48×48 | 2304 | 8 | all | 5 | 71 | %88 | Medium |
| 7 | **Unicycle** | `level-2673-land-unicycle.level.json` | 48×48 | 2304 | 9 | all | 5 | 70 | %88 | Medium |
| 8 | **Delivery Van** | `level-429-land-delivery-van.level.json` | 48×48 | 2304 | 9 | all | 5 | 71 | %83 | Medium |
| 9 | **Cable Car** | `level-2674-land-cable-car.level.json` | 48×48 | 2304 | 8 | sides | 5 | 71 | %83 | Medium |
| 10 | **Ambulance** | `level-430-land-ambulance.level.json` | 48×48 | 2304 | 9 | all | 5 | 71 | %79 | Medium |
| 11 | **Tandem Bicycle** | `level-2675-land-tandem-bicycle.level.json` | 48×48 | 2304 | 9 | sides | 5 | 70 | %79 | Medium |
| 12 | **Police Car** | `level-431-land-police-car.level.json` | 48×48 | 2304 | 9 | all | 5 | 69 | %75 | Medium |
| 13 | **Snowplow** | `level-2676-land-snowplow.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %75 | Medium |
| 14 | **Horse Carriage** | `level-2677-land-horse-carriage.level.json` | 48×48 | 2304 | 9 | all | 5 | 78 | %71 | Medium |
| 15 | **Subway Train** | `level-2678-land-subway-train.level.json` | 48×48 | 2304 | 10 | all | 5 | 62 | %71 | Medium |
| 16 | **Camper Van** | `level-432-land-camper-van.level.json` | 48×48 | 2304 | 10 | all | 5 | 74 | %67 | Medium |
| 17 | **Rickshaw** | `level-2679-land-rickshaw.level.json` | 48×48 | 2304 | 11 | all | 5 | 75 | %62 | Hard |
| 18 | **Funicular** | `level-2680-land-funicular.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %62 | Hard |
| 19 | **Garbage Truck** | `level-433-land-garbage-truck.level.json` | 48×48 | 2304 | 11 | all | 5 | 70 | %58 | Hard |
| 20 | **Food Truck** | `level-2681-land-food-truck.level.json` | 48×48 | 2304 | 11 | all | 5 | 71 | %54 | Hard |
| 21 | **Freight Train** | `level-2682-land-freight-train.level.json` | 48×48 | 2304 | 11 | all | 5 | 73 | %54 | Hard |
| 22 | **Monster Truck** | `level-434-land-monster-truck.level.json` | 48×48 | 2304 | 10 | all | 5 | 74 | %50 | Hard |
| 23 | **Tram** | `level-435-land-tram.level.json` | 48×48 | 2304 | 9 | all | 5 | 72 | %42 | Expert |
| 24 | **Steam Train** | `level-436-land-steam-train.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %38 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Music Triangle** | `level-437-music-triangle.level.json` | 48×36 | 1728 | 5 | all | 5 | 72 | %100 | Easy |
| 2 | **Maracas** | `level-438-music-maracas.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 3 | **Harmonica** | `level-2695-music-harmonica.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %96 | Easy |
| 4 | **Tambourine** | `level-439-music-tambourine.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %92 | Easy |
| 5 | **French Horn** | `level-2696-music-french-horn.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %92 | Easy |
| 6 | **Drum** | `level-440-music-drum.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %88 | Medium |
| 7 | **Cymbals** | `level-2697-music-cymbals.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %88 | Medium |
| 8 | **Trumpet** | `level-441-music-trumpet.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %83 | Medium |
| 9 | **Clarinet** | `level-2698-music-clarinet.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %83 | Medium |
| 10 | **Xylophone** | `level-442-music-xylophone.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %79 | Medium |
| 11 | **Tuba** | `level-2699-music-tuba.level.json` | 48×36 | 1728 | 7 | all | 5 | 60 | %79 | Medium |
| 12 | **Guitar** | `level-443-music-guitar.level.json` | 48×36 | 1728 | 7 | sides | 5 | 60 | %75 | Medium |
| 13 | **Ukulele** | `level-2700-music-ukulele.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %75 | Medium |
| 14 | **Oboe** | `level-2701-music-oboe.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %71 | Medium |
| 15 | **Violin** | `level-444-music-violin.level.json` | 48×36 | 1728 | 8 | sides | 5 | 71 | %67 | Medium |
| 16 | **Cello** | `level-2702-music-cello.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %67 | Medium |
| 17 | **Double Bass** | `level-2703-music-double-bass.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %62 | Hard |
| 18 | **Bongo Drums** | `level-2704-music-bongo-drums.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %62 | Hard |
| 19 | **Saxophone** | `level-445-music-saxophone.level.json` | 48×36 | 1728 | 8 | bottom | 5 | 62 | %58 | Hard |
| 20 | **Bagpipes** | `level-2705-music-bagpipes.level.json` | 48×36 | 1728 | 8 | all | 5 | 75 | %54 | Hard |
| 21 | **Harp** | `level-446-music-harp.level.json` | 48×36 | 1728 | 7 | bottom | 5 | 69 | %50 | Hard |
| 22 | **Pipe Organ** | `level-2706-music-pipe-organ.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %46 | Hard |
| 23 | **Accordion** | `level-447-music-accordion.level.json` | 48×36 | 1728 | 8 | all | 5 | 61 | %42 | Expert |
| 24 | **Piano** | `level-448-music-piano.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %38 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Dumbbell** | `level-449-sport-dumbbell.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %100 | Easy |
| 2 | **Soccer Ball** | `level-450-sport-soccer-ball.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %96 | Easy |
| 3 | **Basketball** | `level-451-sport-basketball.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %92 | Easy |
| 4 | **Rugby Ball** | `level-2707-sport-rugby-ball.level.json` | 48×48 | 2304 | 5 | sides | 5 | 66 | %92 | Easy |
| 5 | **Shuttlecock** | `level-452-sport-shuttlecock.level.json` | 48×48 | 2304 | 8 | all | 5 | 65 | %88 | Medium |
| 6 | **Baseball** | `level-453-sport-baseball.level.json` | 48×48 | 2304 | 7 | all | 5 | 70 | %83 | Medium |
| 7 | **Tennis** | `level-454-sport-tennis.level.json` | 48×48 | 2304 | 7 | all | 5 | 68 | %79 | Medium |
| 8 | **Ping-Pong** | `level-455-sport-ping-pong.level.json` | 48×48 | 2304 | 9 | all | 5 | 72 | %75 | Medium |
| 9 | **Table Tennis** | `level-461-sport-table-tennis.level.json` | 48×48 | 2304 | 7 | all | 5 | 73 | %71 | Medium |
| 10 | **Cricket Bat** | `level-2708-sport-cricket-bat.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %71 | Medium |
| 11 | **Golf** | `level-456-sport-golf.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 67 | %67 | Medium |
| 12 | **Surfboard** | `level-2709-sport-surfboard.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 70 | %67 | Medium |
| 13 | **Tennis Court** | `level-462-sport-tennis-court.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %62 | Hard |
| 14 | **Bowling** | `level-457-sport-bowling.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 76 | %58 | Hard |
| 15 | **Archery Target** | `level-2710-sport-archery-target.level.json` | 48×48 | 2304 | 9 | all | 5 | 64 | %58 | Hard |
| 16 | **Soccer Goal** | `level-463-sport-soccer-goal.level.json` | 48×48 | 2304 | 6 | all | 5 | 62 | %54 | Hard |
| 17 | **Boxing Glove** | `level-458-sport-boxing-glove.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %50 | Hard |
| 18 | **Basketball Hoop** | `level-464-sport-basketball-hoop.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %46 | Hard |
| 19 | **Hockey** | `level-459-sport-hockey.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 67 | %42 | Expert |
| 20 | **Roller Skate** | `level-460-sport-roller-skate.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 68 | %38 | Expert |
| 21 | **Soccer Field** | `level-465-sport-soccer-field.level.json` | 48×36 | 1728 | 6 | all | 5 | 58 | %33 | Expert |
| 22 | **Beach Volleyball** | `level-466-sport-beach-volleyball.level.json` | 48×48 | 2304 | 10 | all | 5 | 64 | %29 | Expert |
| 23 | **Swimming Pool** | `level-467-sport-swimming-pool.level.json` | 48×48 | 2304 | 7 | all | 5 | 73 | %25 | Expert |
| 24 | **Ski Slope** | `level-468-sport-ski-slope.level.json` | 48×48 | 2304 | 10 | all | 5 | 72 | %21 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Bauble** | `level-469-newyear-bauble.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %100 | Easy |
| 2 | **Candy Cane** | `level-470-newyear-candy-cane.level.json` | 48×48 | 2304 | 5 | all | 5 | 69 | %96 | Easy |
| 3 | **Calendar Page** | `level-2711-newyear-calendar-page.level.json` | 48×48 | 2304 | 6 | all | 5 | 61 | %96 | Easy |
| 4 | **Gift** | `level-471-newyear-gift.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %92 | Easy |
| 5 | **Hot Cocoa** | `level-2712-newyear-hot-cocoa.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %92 | Easy |
| 6 | **Bell** | `level-472-newyear-bell.level.json` | 48×36 | 1728 | 8 | all | 5 | 59 | %88 | Medium |
| 7 | **Ice Skates** | `level-2713-newyear-ice-skates.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %88 | Medium |
| 8 | **Santa Hat** | `level-473-newyear-santa-hat.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %83 | Medium |
| 9 | **Mistletoe** | `level-2714-newyear-mistletoe.level.json` | 48×36 | 1728 | 7 | all | 5 | 67 | %83 | Medium |
| 10 | **Stocking** | `level-474-newyear-stocking.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %79 | Medium |
| 11 | **Party Horn** | `level-2715-newyear-party-horn.level.json` | 48×48 | 2304 | 7 | all | 5 | 70 | %79 | Medium |
| 12 | **Gingerbread** | `level-475-newyear-gingerbread.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 58 | %75 | Medium |
| 13 | **Ice Castle** | `level-2716-newyear-ice-castle.level.json` | 48×36 | 1728 | 7 | all | 5 | 71 | %75 | Medium |
| 14 | **Wreath** | `level-2717-newyear-wreath.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %71 | Medium |
| 15 | **Snowman** | `level-476-newyear-snowman.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %67 | Medium |
| 16 | **Paper Lantern** | `level-2718-newyear-paper-lantern.level.json` | 48×36 | 1728 | 7 | all | 5 | 71 | %67 | Medium |
| 17 | **Woolly Scarf** | `level-2719-newyear-woolly-scarf.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %62 | Hard |
| 18 | **Confetti** | `level-2720-newyear-confetti.level.json` | 48×48 | 2304 | 9 | all | 5 | 71 | %62 | Hard |
| 19 | **Reindeer** | `level-477-newyear-reindeer.level.json` | 48×36 | 1728 | 8 | sides | 5 | 65 | %58 | Hard |
| 20 | **Countdown Clock** | `level-2721-newyear-countdown-clock.level.json` | 48×48 | 2304 | 11 | all | 5 | 72 | %54 | Hard |
| 21 | **Sleigh** | `level-478-newyear-sleigh.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 69 | %50 | Hard |
| 22 | **Garland** | `level-2722-newyear-garland.level.json` | 48×48 | 2304 | 11 | all | 5 | 62 | %46 | Hard |
| 23 | **New Year Tree** | `level-479-newyear-tree.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %42 | Expert |
| 24 | **Fireworks** | `level-480-newyear-fireworks.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %38 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Candy** | `level-481-halloween-candy.level.json` | 48×48 | 2304 | 7 | all | 5 | 70 | %100 | Easy |
| 2 | **Ghost** | `level-482-halloween-ghost.level.json` | 48×48 | 2304 | 5 | bottom | 5 | 72 | %96 | Easy |
| 3 | **Skeleton** | `level-2723-halloween-skeleton.level.json` | 48×48 | 2304 | 5 | bottom | 5 | 68 | %96 | Easy |
| 4 | **Bat** | `level-483-halloween-bat.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %92 | Easy |
| 5 | **Candy Corn** | `level-2724-halloween-candy-corn.level.json` | 48×48 | 2304 | 6 | all | 5 | 73 | %92 | Easy |
| 6 | **Witch Hat** | `level-484-halloween-witch-hat.level.json` | 48×48 | 2304 | 6 | sides | 5 | 69 | %88 | Medium |
| 7 | **Tombstone** | `level-2725-halloween-tombstone.level.json` | 48×48 | 2304 | 6 | sides | 5 | 65 | %88 | Medium |
| 8 | **Jack-o'-Lantern** | `level-485-halloween-jack-o-lantern.level.json` | 48×48 | 2304 | 7 | all | 5 | 68 | %83 | Medium |
| 9 | **Mummy** | `level-2726-halloween-mummy.level.json` | 48×48 | 2304 | 7 | all | 5 | 64 | %83 | Medium |
| 10 | **Spider Web** | `level-486-halloween-spider-web.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %79 | Medium |
| 11 | **Magic Potion** | `level-2727-halloween-magic-potion.level.json` | 48×48 | 2304 | 7 | all | 5 | 65 | %79 | Medium |
| 12 | **Candle** | `level-487-halloween-candle.level.json` | 48×48 | 2304 | 9 | all | 5 | 69 | %75 | Medium |
| 13 | **Pumpkin Patch** | `level-2728-halloween-pumpkin-patch.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %75 | Medium |
| 14 | **Vampire Cape** | `level-2729-halloween-vampire-cape.level.json` | 48×48 | 2304 | 7 | all | 5 | 63 | %71 | Medium |
| 15 | **Raven** | `level-2730-halloween-raven.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 71 | %71 | Medium |
| 16 | **Cauldron** | `level-488-halloween-cauldron.level.json` | 48×36 | 1728 | 7 | all | 5 | 60 | %67 | Medium |
| 17 | **Scarecrow** | `level-2731-halloween-scarecrow.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %62 | Hard |
| 18 | **Monster Mask** | `level-2732-halloween-monster-mask.level.json` | 48×48 | 2304 | 8 | all | 5 | 72 | %62 | Hard |
| 19 | **Black Cat** | `level-489-halloween-black-cat.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %58 | Hard |
| 20 | **Spell Book** | `level-2733-halloween-spell-book.level.json` | 48×48 | 2304 | 9 | all | 5 | 74 | %54 | Hard |
| 21 | **Broomstick** | `level-490-halloween-broomstick.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %50 | Hard |
| 22 | **Treat Bag** | `level-2734-halloween-treat-bag.level.json` | 48×48 | 2304 | 9 | sides | 5 | 68 | %46 | Hard |
| 23 | **Owl** | `level-491-halloween-owl.level.json` | 48×48 | 2304 | 10 | all | 5 | 65 | %42 | Expert |
| 24 | **Haunted House** | `level-492-halloween-haunted-house.level.json` | 48×48 | 2304 | 7 | all | 5 | 63 | %38 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Flamingo** | `level-493-zoo-flamingo.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %100 | Easy |
| 2 | **Cheetah** | `level-2735-zoo-cheetah.level.json` | 48×48 | 2304 | 5 | all | 5 | 72 | %100 | Easy |
| 3 | **Panda** | `level-494-zoo-panda.level.json` | 48×36 | 1728 | 5 | all | 5 | 68 | %96 | Easy |
| 4 | **Tapir** | `level-2736-zoo-tapir.level.json` | 48×48 | 2304 | 5 | all | 5 | 57 | %96 | Easy |
| 5 | **Elephant** | `level-495-zoo-elephant.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %92 | Easy |
| 6 | **Gazelle** | `level-2737-zoo-gazelle.level.json` | 48×36 | 1728 | 5 | all | 5 | 62 | %92 | Easy |
| 7 | **Hippo** | `level-496-zoo-hippo.level.json` | 48×48 | 2304 | 6 | all | 5 | 78 | %88 | Medium |
| 8 | **Warthog** | `level-2738-zoo-warthog.level.json` | 48×48 | 2304 | 6 | sides | 5 | 65 | %88 | Medium |
| 9 | **Lion** | `level-497-zoo-lion.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %83 | Medium |
| 10 | **Ostrich** | `level-2739-zoo-ostrich.level.json` | 48×36 | 1728 | 6 | all | 5 | 71 | %83 | Medium |
| 11 | **Monkey** | `level-498-zoo-monkey.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %79 | Medium |
| 12 | **Okapi** | `level-2740-zoo-okapi.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %79 | Medium |
| 13 | **Giraffe** | `level-499-zoo-giraffe.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %75 | Medium |
| 14 | **Komodo Dragon** | `level-2741-zoo-komodo-dragon.level.json` | 48×36 | 1728 | 11 | all | 5 | 63 | %75 | Medium |
| 15 | **Hyena** | `level-2742-zoo-hyena.level.json` | 48×48 | 2304 | 6 | all | 5 | 76 | %71 | Medium |
| 16 | **Lynx** | `level-2743-zoo-lynx.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %71 | Medium |
| 17 | **Zebra** | `level-500-zoo-zebra.level.json` | 48×48 | 2304 | 4 | bottom | 5 | 66 | %67 | Medium |
| 18 | **Pangolin** | `level-2744-zoo-pangolin.level.json` | 48×48 | 2304 | 7 | all | 5 | 75 | %62 | Hard |
| 19 | **Koala** | `level-501-zoo-koala.level.json` | 48×36 | 1728 | 7 | all | 5 | 67 | %58 | Hard |
| 20 | **Snow Leopard** | `level-2745-zoo-snow-leopard.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 72 | %54 | Hard |
| 21 | **Kangaroo** | `level-502-zoo-kangaroo.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %50 | Hard |
| 22 | **Capybara** | `level-2746-zoo-capybara.level.json` | 48×48 | 2304 | 9 | bottom | 5 | 67 | %46 | Hard |
| 23 | **Crocodile** | `level-503-zoo-crocodile.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 58 | %42 | Expert |
| 24 | **Tiger** | `level-504-zoo-tiger.level.json` | 48×48 | 2304 | 7 | all | 5 | 66 | %38 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Cloud** | `level-505-sky-cloud.level.json` | 48×48 | 2304 | 3 | all | 5 | 69 | %100 | Easy |
| 2 | **Thundercloud** | `level-2747-sky-thundercloud.level.json` | 48×36 | 1728 | 4 | all | 5 | 69 | %100 | Easy |
| 3 | **Raindrop** | `level-506-sky-raindrop.level.json` | 48×48 | 2304 | 5 | sides | 5 | 76 | %96 | Easy |
| 4 | **Sunbeams** | `level-2748-sky-sunbeams.level.json` | 48×36 | 1728 | 4 | all | 5 | 58 | %96 | Easy |
| 5 | **Snowflake** | `level-507-sky-snowflake.level.json` | 48×48 | 2304 | 4 | all | 5 | 67 | %92 | Easy |
| 6 | **Rain Shower** | `level-2749-sky-rain-shower.level.json` | 48×36 | 1728 | 4 | all | 5 | 62 | %92 | Easy |
| 7 | **Crescent Moon** | `level-508-sky-crescent-moon.level.json` | 48×48 | 2304 | 5 | sides | 5 | 74 | %88 | Medium |
| 8 | **Mackerel Sky** | `level-2750-sky-mackerel-sky.level.json` | 48×48 | 2304 | 4 | all | 5 | 73 | %88 | Medium |
| 9 | **Lightning** | `level-509-sky-lightning.level.json` | 48×36 | 1728 | 5 | sides | 5 | 61 | %83 | Medium |
| 10 | **Contrail** | `level-2751-sky-contrail.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %83 | Medium |
| 11 | **Kite** | `level-510-sky-kite.level.json` | 48×48 | 2304 | 7 | all | 5 | 63 | %79 | Medium |
| 12 | **Half Moon** | `level-2752-sky-half-moon.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %79 | Medium |
| 13 | **Birds** | `level-511-sky-birds.level.json` | 48×48 | 2304 | 5 | sides | 5 | 69 | %75 | Medium |
| 14 | **Moonrise** | `level-2753-sky-moonrise.level.json` | 48×48 | 2304 | 5 | sides | 5 | 73 | %75 | Medium |
| 15 | **Night Sky** | `level-2754-sky-night-sky.level.json` | 48×48 | 2304 | 5 | sides | 5 | 68 | %71 | Medium |
| 16 | **Umbrella** | `level-512-sky-umbrella.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %67 | Medium |
| 17 | **Sky Lantern** | `level-2755-sky-lantern.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %67 | Medium |
| 18 | **Sun Halo** | `level-2756-sky-sun-halo.level.json` | 48×36 | 1728 | 6 | all | 5 | 62 | %62 | Hard |
| 19 | **Storm Front** | `level-2757-sky-storm-front.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 61 | %58 | Hard |
| 20 | **Tornado** | `level-513-sky-tornado.level.json` | 48×36 | 1728 | 6 | sides | 5 | 64 | %58 | Hard |
| 21 | **Weather Vane** | `level-514-sky-weather-vane.level.json` | 48×48 | 2304 | 7 | all | 5 | 72 | %50 | Hard |
| 22 | **Double Rainbow** | `level-2758-sky-double-rainbow.level.json` | 48×48 | 2304 | 9 | all | 5 | 70 | %46 | Hard |
| 23 | **Constellation** | `level-515-sky-constellation.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %42 | Expert |
| 24 | **Aurora** | `level-516-sky-aurora.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 62 | %38 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Robot Head** | `level-517-robot-robot-head.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %100 | Easy |
| 2 | **Wheel Bot** | `level-518-robot-wheel-bot.level.json` | 48×36 | 1728 | 7 | all | 5 | 61 | %96 | Easy |
| 3 | **Toy Robot** | `level-2759-robot-toy-robot.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %96 | Easy |
| 4 | **Vacuum Robot** | `level-519-robot-vacuum-robot.level.json` | 48×48 | 2304 | 7 | sides | 5 | 63 | %92 | Easy |
| 5 | **Robot Cat** | `level-2760-robot-cat.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %92 | Easy |
| 6 | **Wind-Up Robot** | `level-520-robot-wind-up-robot.level.json` | 48×48 | 2304 | 7 | all | 5 | 62 | %88 | Medium |
| 7 | **Drone Bot** | `level-2761-robot-drone-bot.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %88 | Medium |
| 8 | **Robot Dog** | `level-521-robot-robot-dog.level.json` | 48×36 | 1728 | 7 | all | 5 | 63 | %83 | Medium |
| 9 | **Robot Butler** | `level-2762-robot-butler.level.json` | 48×48 | 2304 | 9 | all | 5 | 62 | %83 | Medium |
| 10 | **Robot Arm** | `level-522-robot-robot-arm.level.json` | 48×48 | 2304 | 6 | sides | 5 | 75 | %79 | Medium |
| 11 | **Delivery Bot** | `level-2763-robot-delivery-bot.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %79 | Medium |
| 12 | **Spider Bot** | `level-523-robot-spider-bot.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %75 | Medium |
| 13 | **Underwater Robot** | `level-2764-robot-underwater-robot.level.json` | 48×48 | 2304 | 8 | all | 5 | 61 | %75 | Medium |
| 14 | **Space Robot** | `level-2765-robot-space-robot.level.json` | 48×48 | 2304 | 7 | all | 5 | 74 | %71 | Medium |
| 15 | **Gardener Bot** | `level-2766-robot-gardener-bot.level.json` | 48×48 | 2304 | 11 | all | 5 | 66 | %71 | Medium |
| 16 | **Helper Bot** | `level-524-robot-helper-bot.level.json` | 48×48 | 2304 | 7 | all | 5 | 71 | %67 | Medium |
| 17 | **Robot Bird** | `level-2767-robot-bird.level.json` | 48×48 | 2304 | 9 | all | 5 | 69 | %62 | Hard |
| 18 | **Giant Robot** | `level-2768-robot-giant-robot.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %62 | Hard |
| 19 | **Chef Bot** | `level-525-robot-chef-bot.level.json` | 48×36 | 1728 | 10 | sides | 5 | 69 | %58 | Hard |
| 20 | **Robot Band** | `level-2769-robot-band.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %54 | Hard |
| 21 | **Jetpack Bot** | `level-526-robot-jetpack-bot.level.json` | 48×48 | 2304 | 8 | all | 5 | 68 | %50 | Hard |
| 22 | **Robot Lab** | `level-2770-robot-lab.level.json` | 48×48 | 2304 | 11 | all | 5 | 72 | %46 | Hard |
| 23 | **Mech** | `level-527-robot-mech.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %42 | Expert |
| 24 | **Robot Factory** | `level-528-robot-robot-factory.level.json` | 48×36 | 1728 | 10 | sides | 5 | 74 | %38 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Dinosaur Egg** | `level-529-dino-egg.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %100 | Easy |
| 2 | **Dinosaur Skull** | `level-530-dino-skull.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %96 | Easy |
| 3 | **Dinosaur Footprint** | `level-2832-dino-footprint.level.json` | 48×48 | 2304 | 4 | all | 5 | 66 | %96 | Easy |
| 4 | **Ammonite** | `level-531-dino-ammonite.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %92 | Easy |
| 5 | **Dinosaur Nest** | `level-2833-dino-nest.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %92 | Easy |
| 6 | **Stegosaurus** | `level-532-dino-stegosaurus.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %88 | Medium |
| 7 | **Iguanodon** | `level-2834-dino-iguanodon.level.json` | 48×48 | 2304 | 7 | all | 5 | 64 | %88 | Medium |
| 8 | **Brachiosaurus** | `level-533-dino-brachiosaurus.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %83 | Medium |
| 9 | **Diplodocus** | `level-2835-dino-diplodocus.level.json` | 48×48 | 2304 | 6 | all | 5 | 63 | %83 | Medium |
| 10 | **Triceratops** | `level-534-dino-triceratops.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 63 | %79 | Medium |
| 11 | **Velociraptor** | `level-2836-dino-velociraptor.level.json` | 48×48 | 2304 | 5 | all | 5 | 74 | %79 | Medium |
| 12 | **Pteranodon** | `level-535-dino-pteranodon.level.json` | 48×48 | 2304 | 8 | all | 5 | 72 | %75 | Medium |
| 13 | **Pachycephalosaurus** | `level-2837-dino-pachycephalosaurus.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 68 | %75 | Medium |
| 14 | **Parasaurolophus** | `level-2838-dino-parasaurolophus.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %71 | Medium |
| 15 | **Archaeopteryx** | `level-2839-dino-archaeopteryx.level.json` | 48×48 | 2304 | 9 | all | 5 | 67 | %71 | Medium |
| 16 | **T. Rex** | `level-536-dino-t-rex.level.json` | 48×48 | 2304 | 8 | all | 5 | 67 | %67 | Medium |
| 17 | **Plesiosaur** | `level-2840-dino-plesiosaur.level.json` | 48×48 | 2304 | 13 | sides | 5 | 66 | %67 | Medium |
| 18 | **Spinosaurus** | `level-2841-dino-spinosaurus.level.json` | 48×36 | 1728 | 13 | all | 5 | 75 | %62 | Hard |
| 19 | **Ankylosaurus** | `level-537-dino-ankylosaurus.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 72 | %58 | Hard |
| 20 | **Hatchling** | `level-538-dino-hatchling.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %50 | Hard |
| 21 | **Mosasaur** | `level-2842-dino-mosasaur.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 74 | %50 | Hard |
| 22 | **Fossil Dig** | `level-2843-dino-fossil-dig.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %46 | Hard |
| 23 | **Volcano** | `level-539-dino-volcano.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %42 | Expert |
| 24 | **Prehistoric Valley** | `level-540-dino-prehistoric-valley.level.json` | 48×36 | 1728 | 13 | all | 5 | 67 | %38 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Sunny Day** | `level-541-weather-sunny-day.level.json` | 48×36 | 1728 | 5 | all | 5 | 69 | %100 | Easy |
| 2 | **Partly Cloudy** | `level-542-weather-partly-cloudy.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %96 | Easy |
| 3 | **Overcast** | `level-2844-weather-overcast.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %96 | Easy |
| 4 | **Thermometer** | `level-543-weather-thermometer.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %92 | Easy |
| 5 | **Drizzle** | `level-2845-weather-drizzle.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %92 | Easy |
| 6 | **Windsock** | `level-544-weather-windsock.level.json` | 48×48 | 2304 | 5 | all | 5 | 71 | %88 | Medium |
| 7 | **Frost** | `level-2846-weather-frost.level.json` | 48×48 | 2304 | 4 | all | 5 | 70 | %88 | Medium |
| 8 | **Rain Boots** | `level-545-weather-rain-boots.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %83 | Medium |
| 9 | **Rainbow After Rain** | `level-2847-weather-rainbow-after-rain.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %83 | Medium |
| 10 | **Sleet** | `level-2848-weather-sleet.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %79 | Medium |
| 11 | **Thunderstorm** | `level-2849-weather-thunderstorm.level.json` | 48×48 | 2304 | 11 | sides | 5 | 64 | %79 | Medium |
| 12 | **Rain Gauge** | `level-2850-weather-rain-gauge.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %75 | Medium |
| 13 | **Weather Balloon** | `level-2851-weather-balloon.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %75 | Medium |
| 14 | **Hail** | `level-546-weather-hail.level.json` | 48×36 | 1728 | 6 | bottom | 5 | 57 | %71 | Medium |
| 15 | **Dust Storm** | `level-2852-weather-dust-storm.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %71 | Medium |
| 16 | **Icicles** | `level-547-weather-icicles.level.json` | 48×48 | 2304 | 7 | all | 5 | 72 | %67 | Medium |
| 17 | **Windy Day** | `level-2853-weather-windy-day.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %67 | Medium |
| 18 | **Fog** | `level-548-weather-fog.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 58 | %62 | Hard |
| 19 | **Weather Station** | `level-2854-weather-station.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 64 | %62 | Hard |
| 20 | **Hurricane** | `level-549-weather-hurricane.level.json` | 48×48 | 2304 | 6 | all | 5 | 62 | %58 | Hard |
| 21 | **Barometer** | `level-2855-weather-barometer.level.json` | 48×48 | 2304 | 8 | all | 5 | 73 | %54 | Hard |
| 22 | **Blizzard** | `level-550-weather-blizzard.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 69 | %50 | Hard |
| 23 | **Heat Wave** | `level-551-weather-heat-wave.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %42 | Expert |
| 24 | **Weather Map** | `level-552-weather-weather-map.level.json` | 48×48 | 2304 | 10 | all | 5 | 75 | %38 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Australia** | `level-553-continent-australia.level.json` | 48×48 | 2304 | 5 | all | 5 | 73 | %100 | Easy |
| 2 | **Pacific Ocean** | `level-2856-continent-pacific-ocean.level.json` | 48×36 | 1728 | 4 | all | 5 | 67 | %100 | Easy |
| 3 | **Indian Ocean** | `level-2857-continent-indian-ocean.level.json` | 48×36 | 1728 | 4 | all | 5 | 58 | %96 | Easy |
| 4 | **Mediterranean Sea** | `level-2858-continent-mediterranean-sea.level.json` | 48×36 | 1728 | 5 | all | 5 | 54 | %96 | Easy |
| 5 | **Antarctica** | `level-554-continent-antarctica.level.json` | 48×48 | 2304 | 5 | all | 5 | 71 | %92 | Easy |
| 6 | **Caribbean Sea** | `level-2859-continent-caribbean-sea.level.json` | 48×36 | 1728 | 4 | all | 5 | 63 | %92 | Easy |
| 7 | **Atlantic Ocean** | `level-2860-continent-atlantic-ocean.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %88 | Medium |
| 8 | **Madagascar** | `level-2861-continent-madagascar.level.json` | 48×48 | 2304 | 9 | all | 5 | 70 | %88 | Medium |
| 9 | **Africa** | `level-555-continent-africa.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %83 | Medium |
| 10 | **Greenland** | `level-2862-continent-greenland.level.json` | 48×48 | 2304 | 5 | all | 5 | 66 | %83 | Medium |
| 11 | **Iceland** | `level-2863-continent-iceland.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %79 | Medium |
| 12 | **South America** | `level-556-continent-south-america.level.json` | 48×48 | 2304 | 7 | all | 5 | 64 | %75 | Medium |
| 13 | **Pacific Islands** | `level-2864-continent-pacific-islands.level.json` | 48×36 | 1728 | 5 | all | 5 | 57 | %75 | Medium |
| 14 | **Southern Ocean** | `level-2865-continent-southern-ocean.level.json` | 48×36 | 1728 | 5 | all | 5 | 66 | %71 | Medium |
| 15 | **Arctic Ocean** | `level-2866-continent-arctic-ocean.level.json` | 48×36 | 1728 | 6 | all | 5 | 71 | %71 | Medium |
| 16 | **Europe** | `level-557-continent-europe.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %67 | Medium |
| 17 | **Scandinavia** | `level-2867-continent-scandinavia.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %67 | Medium |
| 18 | **Iberian Peninsula** | `level-2868-continent-iberian-peninsula.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %62 | Hard |
| 19 | **Borneo** | `level-2869-continent-borneo.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %62 | Hard |
| 20 | **North America** | `level-558-continent-north-america.level.json` | 48×48 | 2304 | 8 | all | 5 | 66 | %58 | Hard |
| 21 | **Arabian Peninsula** | `level-2870-continent-arabian-peninsula.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %54 | Hard |
| 22 | **Asia** | `level-559-continent-asia.level.json` | 48×48 | 2304 | 8 | all | 5 | 74 | %50 | Hard |
| 23 | **Globe** | `level-2871-continent-globe.level.json` | 48×36 | 1728 | 7 | all | 5 | 66 | %46 | Hard |
| 24 | **World Map** | `level-560-continent-world-map.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %38 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Wall Clock** | `level-561-clock-wall-clock.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %100 | Easy |
| 2 | **Hourglass** | `level-562-clock-hourglass.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %96 | Easy |
| 3 | **Kitchen Timer** | `level-2771-clock-kitchen-timer.level.json` | 48×48 | 2304 | 7 | all | 5 | 70 | %96 | Easy |
| 4 | **Alarm Clock** | `level-563-clock-alarm-clock.level.json` | 48×48 | 2304 | 6 | all | 5 | 62 | %92 | Easy |
| 5 | **Candle Clock** | `level-2772-clock-candle-clock.level.json` | 48×48 | 2304 | 7 | sides | 5 | 62 | %92 | Easy |
| 6 | **Wristwatch** | `level-564-clock-wristwatch.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %88 | Medium |
| 7 | **Metronome** | `level-2773-clock-metronome.level.json` | 48×48 | 2304 | 7 | all | 5 | 72 | %88 | Medium |
| 8 | **Stopwatch** | `level-565-clock-stopwatch.level.json` | 48×48 | 2304 | 6 | all | 5 | 74 | %83 | Medium |
| 9 | **Water Clock** | `level-2774-clock-water-clock.level.json` | 48×48 | 2304 | 7 | all | 5 | 72 | %83 | Medium |
| 10 | **Digital Clock** | `level-566-clock-digital-clock.level.json` | 48×48 | 2304 | 5 | all | 5 | 73 | %79 | Medium |
| 11 | **Flip Clock** | `level-2775-clock-flip-clock.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %79 | Medium |
| 12 | **Pocket Watch** | `level-567-clock-pocket-watch.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %75 | Medium |
| 13 | **Chess Clock** | `level-2776-clock-chess-clock.level.json` | 48×48 | 2304 | 6 | all | 5 | 59 | %75 | Medium |
| 14 | **Mantel Clock** | `level-2777-clock-mantel-clock.level.json` | 48×48 | 2304 | 8 | all | 5 | 74 | %71 | Medium |
| 15 | **Clock Radio** | `level-2778-clock-radio.level.json` | 48×36 | 1728 | 7 | all | 5 | 66 | %71 | Medium |
| 16 | **Sundial** | `level-568-clock-sundial.level.json` | 48×48 | 2304 | 9 | all | 5 | 65 | %67 | Medium |
| 17 | **Station Clock** | `level-2779-clock-station-clock.level.json` | 48×48 | 2304 | 9 | all | 5 | 66 | %62 | Hard |
| 18 | **Calendar Clock** | `level-2780-clock-calendar-clock.level.json` | 48×48 | 2304 | 8 | all | 5 | 72 | %62 | Hard |
| 19 | **Cuckoo Clock** | `level-569-clock-cuckoo-clock.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %58 | Hard |
| 20 | **Atomic Clock** | `level-2781-clock-atomic-clock.level.json` | 48×48 | 2304 | 10 | all | 5 | 61 | %54 | Hard |
| 21 | **Grandfather Clock** | `level-570-clock-grandfather-clock.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %50 | Hard |
| 22 | **Astronomical Clock** | `level-2782-clock-astronomical-clock.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %46 | Hard |
| 23 | **Clock Tower** | `level-571-clock-clock-tower.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %42 | Expert |
| 24 | **Clock Shop** | `level-572-clock-clock-shop.level.json` | 48×48 | 2304 | 12 | all | 5 | 73 | %38 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Chef** | `level-573-job-chef.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %100 | Easy |
| 2 | **Doctor** | `level-574-job-doctor.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 3 | **Dentist** | `level-2783-job-dentist.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %96 | Easy |
| 4 | **Builder** | `level-575-job-builder.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %92 | Easy |
| 5 | **Baker** | `level-2784-job-baker.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %92 | Easy |
| 6 | **Police Officer** | `level-576-job-police-officer.level.json` | 48×36 | 1728 | 8 | all | 5 | 58 | %88 | Medium |
| 7 | **Electrician** | `level-2785-job-electrician.level.json` | 48×36 | 1728 | 7 | all | 5 | 67 | %88 | Medium |
| 8 | **Firefighter** | `level-577-job-firefighter.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %83 | Medium |
| 9 | **Plumber** | `level-2786-job-plumber.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %83 | Medium |
| 10 | **Farmer** | `level-578-job-farmer.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %79 | Medium |
| 11 | **Musician** | `level-2787-job-musician.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %79 | Medium |
| 12 | **Painter** | `level-579-job-painter.level.json` | 48×36 | 1728 | 14 | all | 5 | 68 | %75 | Medium |
| 13 | **Veterinarian** | `level-2788-job-veterinarian.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %75 | Medium |
| 14 | **Nurse** | `level-2789-job-nurse.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %71 | Medium |
| 15 | **Tailor** | `level-2790-job-tailor.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %71 | Medium |
| 16 | **Mail Carrier** | `level-580-job-mail-carrier.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %67 | Medium |
| 17 | **Photographer** | `level-2791-job-photographer.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %62 | Hard |
| 18 | **Lifeguard** | `level-2792-job-lifeguard.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %62 | Hard |
| 19 | **Pilot** | `level-581-job-pilot.level.json` | 48×36 | 1728 | 7 | all | 5 | 56 | %58 | Hard |
| 20 | **Carpenter** | `level-2793-job-carpenter.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %54 | Hard |
| 21 | **Teacher** | `level-582-job-teacher.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %50 | Hard |
| 22 | **Scientist** | `level-583-job-scientist.level.json` | 48×36 | 1728 | 15 | all | 5 | 76 | %42 | Expert |
| 23 | **Gardener** | `level-2794-job-gardener.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %42 | Expert |
| 24 | **Librarian** | `level-584-job-librarian.level.json` | 48×36 | 1728 | 14 | all | 5 | 69 | %38 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Battery** | `level-585-energy-battery.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %100 | Easy |
| 2 | **Solar Panel** | `level-586-energy-solar-panel.level.json` | 48×48 | 2304 | 7 | all | 5 | 66 | %96 | Easy |
| 3 | **Power Plug** | `level-2795-energy-power-plug.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %96 | Easy |
| 4 | **Wind Turbine** | `level-587-energy-wind-turbine.level.json` | 48×36 | 1728 | 4 | bottom | 5 | 69 | %92 | Easy |
| 5 | **Fuel Tank** | `level-2796-energy-fuel-tank.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %92 | Easy |
| 6 | **Oil Pump** | `level-588-energy-oil-pump.level.json` | 48×48 | 2304 | 7 | all | 5 | 63 | %88 | Medium |
| 7 | **Electric Pylon** | `level-2797-energy-electric-pylon.level.json` | 48×48 | 2304 | 6 | all | 5 | 60 | %88 | Medium |
| 8 | **Charging Station** | `level-589-energy-charging-station.level.json` | 48×48 | 2304 | 10 | all | 5 | 65 | %83 | Medium |
| 9 | **Wind Farm** | `level-2798-energy-wind-farm.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %83 | Medium |
| 10 | **Hydro Dam** | `level-590-energy-hydro-dam.level.json` | 48×36 | 1728 | 9 | all | 5 | 75 | %79 | Medium |
| 11 | **Electric Meter** | `level-2799-energy-electric-meter.level.json` | 48×48 | 2304 | 7 | all | 5 | 60 | %79 | Medium |
| 12 | **Nuclear Plant** | `level-591-energy-nuclear-plant.level.json` | 48×48 | 2304 | 8 | all | 5 | 72 | %75 | Medium |
| 13 | **Solar Farm** | `level-2800-energy-solar-farm.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %75 | Medium |
| 14 | **Generator** | `level-2801-energy-generator.level.json` | 48×48 | 2304 | 8 | all | 5 | 62 | %71 | Medium |
| 15 | **Power Bank** | `level-2802-energy-power-bank.level.json` | 48×48 | 2304 | 8 | all | 5 | 74 | %71 | Medium |
| 16 | **Geothermal Plant** | `level-592-energy-geothermal.level.json` | 48×36 | 1728 | 9 | all | 5 | 61 | %67 | Medium |
| 17 | **Tidal Turbine** | `level-2803-energy-tidal-turbine.level.json` | 48×48 | 2304 | 8 | all | 5 | 68 | %62 | Hard |
| 18 | **Transformer** | `level-2804-energy-transformer.level.json` | 48×48 | 2304 | 8 | sides | 5 | 71 | %62 | Hard |
| 19 | **Wave Energy** | `level-593-energy-wave-energy.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %58 | Hard |
| 20 | **Coal Plant** | `level-594-energy-coal-plant.level.json` | 48×36 | 1728 | 10 | sides | 5 | 69 | %50 | Hard |
| 21 | **Water Wheel** | `level-2805-energy-water-wheel.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %50 | Hard |
| 22 | **Gas Station** | `level-2806-energy-gas-station.level.json` | 48×48 | 2304 | 11 | all | 5 | 79 | %46 | Hard |
| 23 | **Biogas** | `level-595-energy-biogas.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %42 | Expert |
| 24 | **Power Grid** | `level-596-energy-power-grid.level.json` | 48×36 | 1728 | 8 | sides | 5 | 68 | %38 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Igloo** | `level-597-building-igloo.level.json` | 48×48 | 2304 | 5 | all | 5 | 70 | %100 | Easy |
| 2 | **Tent** | `level-598-building-tent.level.json` | 48×48 | 2304 | 7 | all | 5 | 64 | %96 | Easy |
| 3 | **Bungalow** | `level-2819-building-bungalow.level.json` | 48×48 | 2304 | 6 | all | 5 | 62 | %96 | Easy |
| 4 | **Log Cabin** | `level-599-building-log-cabin.level.json` | 48×48 | 2304 | 7 | all | 5 | 66 | %92 | Easy |
| 5 | **Barn** | `level-2820-building-barn.level.json` | 48×48 | 2304 | 7 | all | 5 | 72 | %92 | Easy |
| 6 | **Lighthouse** | `level-600-building-lighthouse.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %88 | Medium |
| 7 | **Apartment Block** | `level-2821-building-apartment-block.level.json` | 48×48 | 2304 | 8 | all | 5 | 61 | %88 | Medium |
| 8 | **Windmill** | `level-601-building-windmill.level.json` | 48×36 | 1728 | 8 | all | 5 | 57 | %83 | Medium |
| 9 | **Clinic** | `level-2822-building-clinic.level.json` | 48×48 | 2304 | 8 | all | 5 | 66 | %83 | Medium |
| 10 | **Museum** | `level-2823-building-museum.level.json` | 48×48 | 2304 | 9 | all | 5 | 72 | %79 | Medium |
| 11 | **Greenhouse** | `level-2824-building-greenhouse.level.json` | 48×48 | 2304 | 9 | all | 5 | 68 | %79 | Medium |
| 12 | **Skyscraper** | `level-602-building-skyscraper.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %75 | Medium |
| 13 | **Library** | `level-2825-building-library.level.json` | 48×48 | 2304 | 10 | all | 5 | 71 | %75 | Medium |
| 14 | **Schoolhouse** | `level-2826-building-schoolhouse.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %71 | Medium |
| 15 | **Thatched Cottage** | `level-2827-building-thatched-cottage.level.json` | 48×48 | 2304 | 10 | all | 5 | 69 | %71 | Medium |
| 16 | **Treehouse** | `level-603-building-treehouse.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %67 | Medium |
| 17 | **Train Station** | `level-2828-building-train-station.level.json` | 48×48 | 2304 | 10 | all | 5 | 75 | %62 | Hard |
| 18 | **Fire Station** | `level-2829-building-fire-station.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %62 | Hard |
| 19 | **Castle** | `level-604-building-castle.level.json` | 48×36 | 1728 | 8 | all | 5 | 57 | %58 | Hard |
| 20 | **Workshop** | `level-2830-building-workshop.level.json` | 48×48 | 2304 | 11 | all | 5 | 73 | %54 | Hard |
| 21 | **Shopping Mall** | `level-2831-building-shopping-mall.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %54 | Hard |
| 22 | **Pagoda** | `level-605-building-pagoda.level.json` | 48×36 | 1728 | 6 | all | 5 | 62 | %50 | Hard |
| 23 | **Suspension Bridge** | `level-606-building-suspension-bridge.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 72 | %42 | Expert |
| 24 | **Stadium** | `level-607-building-stadium.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %38 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Floppy Disk** | `level-608-retro-floppy-disk.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %100 | Easy |
| 2 | **Cassette Tape** | `level-609-retro-cassette-tape.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %96 | Easy |
| 3 | **Video Cassette** | `level-2807-retro-video-cassette.level.json` | 48×36 | 1728 | 7 | all | 5 | 61 | %96 | Easy |
| 4 | **Lava Lamp** | `level-610-retro-lava-lamp.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %92 | Easy |
| 5 | **Beeper** | `level-2808-retro-beeper.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %92 | Easy |
| 6 | **Rotary Phone** | `level-611-retro-rotary-phone.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %88 | Medium |
| 7 | **Game Cartridge** | `level-2809-retro-game-cartridge.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %88 | Medium |
| 8 | **Film Camera** | `level-612-retro-film-camera.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %83 | Medium |
| 9 | **Virtual Pet** | `level-2810-retro-virtual-pet.level.json` | 48×36 | 1728 | 8 | all | 5 | 77 | %83 | Medium |
| 10 | **Retro TV** | `level-613-retro-retro-tv.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %79 | Medium |
| 11 | **Disco Ball** | `level-2811-retro-disco-ball.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %79 | Medium |
| 12 | **Joystick** | `level-614-retro-joystick.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %75 | Medium |
| 13 | **Roller Disco** | `level-2812-retro-roller-disco.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %75 | Medium |
| 14 | **Pocket Calculator** | `level-2813-retro-pocket-calculator.level.json` | 48×36 | 1728 | 9 | all | 5 | 58 | %71 | Medium |
| 15 | **Phone Booth** | `level-2814-retro-phone-booth.level.json` | 48×36 | 1728 | 9 | all | 5 | 57 | %71 | Medium |
| 16 | **Typewriter** | `level-615-retro-typewriter.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %67 | Medium |
| 17 | **Instant Camera** | `level-2815-retro-instant-camera.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %62 | Hard |
| 18 | **Pinball Machine** | `level-2816-retro-pinball-machine.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %62 | Hard |
| 19 | **Record Player** | `level-616-retro-record-player.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %58 | Hard |
| 20 | **Overhead Projector** | `level-2817-retro-overhead-projector.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %54 | Hard |
| 21 | **Boombox** | `level-617-retro-boombox.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %50 | Hard |
| 22 | **Slide Projector** | `level-2818-retro-slide-projector.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %46 | Hard |
| 23 | **Arcade Machine** | `level-618-retro-arcade-machine.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %42 | Expert |
| 24 | **Jukebox** | `level-619-retro-jukebox.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %38 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Capsule** | `level-620-craft-capsule.level.json` | 48×36 | 1728 | 6 | all | 5 | 72 | %100 | Easy |
| 2 | **Lunar Lander** | `level-621-craft-lunar-lander.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %96 | Easy |
| 3 | **Space Tug** | `level-2872-craft-space-tug.level.json` | 48×48 | 2304 | 8 | all | 5 | 59 | %96 | Easy |
| 4 | **Space Probe** | `level-622-craft-space-probe.level.json` | 48×36 | 1728 | 8 | all | 5 | 53 | %92 | Easy |
| 5 | **Space Taxi** | `level-2873-craft-space-taxi.level.json` | 48×48 | 2304 | 8 | all | 5 | 70 | %92 | Easy |
| 6 | **Solar Sail** | `level-623-craft-solar-sail.level.json` | 48×48 | 2304 | 7 | all | 5 | 63 | %88 | Medium |
| 7 | **Cargo Capsule** | `level-2874-craft-cargo-capsule.level.json` | 48×48 | 2304 | 8 | all | 5 | 70 | %88 | Medium |
| 8 | **Escape Pod** | `level-624-craft-escape-pod.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %83 | Medium |
| 9 | **Orbital Hotel** | `level-2875-craft-orbital-hotel.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %83 | Medium |
| 10 | **Mars Helicopter** | `level-625-craft-mars-helicopter.level.json` | 48×36 | 1728 | 8 | all | 5 | 61 | %79 | Medium |
| 11 | **Rocket Booster** | `level-2876-craft-rocket-booster.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %79 | Medium |
| 12 | **Space Plane** | `level-626-craft-space-plane.level.json` | 48×48 | 2304 | 7 | all | 5 | 68 | %75 | Medium |
| 13 | **Lunar Rover** | `level-2877-craft-lunar-rover.level.json` | 48×36 | 1728 | 11 | all | 5 | 75 | %75 | Medium |
| 14 | **Ground Station** | `level-2878-craft-ground-station.level.json` | 48×48 | 2304 | 11 | all | 5 | 67 | %71 | Medium |
| 15 | **Space Elevator** | `level-2879-craft-space-elevator.level.json` | 48×36 | 1728 | 12 | all | 5 | 65 | %71 | Medium |
| 16 | **Space Freighter** | `level-627-craft-cargo-ship.level.json` | 48×48 | 2304 | 10 | all | 5 | 75 | %67 | Medium |
| 17 | **Ion Drive Probe** | `level-2880-craft-ion-drive-probe.level.json` | 48×36 | 1728 | 12 | all | 5 | 62 | %62 | Hard |
| 18 | **Space Ark** | `level-2881-craft-space-ark.level.json` | 48×48 | 2304 | 12 | all | 5 | 65 | %62 | Hard |
| 19 | **Starfighter** | `level-628-craft-starfighter.level.json` | 48×48 | 2304 | 8 | all | 5 | 71 | %58 | Hard |
| 20 | **Mars Base** | `level-2882-craft-mars-base.level.json` | 48×36 | 1728 | 13 | all | 5 | 68 | %54 | Hard |
| 21 | **Asteroid Miner** | `level-629-craft-asteroid-miner.level.json` | 48×48 | 2304 | 11 | all | 5 | 62 | %50 | Hard |
| 22 | **Comet Lander** | `level-2883-craft-comet-lander.level.json` | 48×36 | 1728 | 12 | all | 5 | 63 | %46 | Hard |
| 23 | **Launch Pad** | `level-630-craft-launch-pad.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %42 | Expert |
| 24 | **Space Dock** | `level-631-craft-space-dock.level.json` | 48×48 | 2304 | 12 | all | 5 | 64 | %38 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Obelisk** | `level-2275-arch-obelisk.level.json` | 48×48 | 2304 | 6 | all | 5 | 73 | %100 | Easy |
| 2 | **Spire** | `level-2884-arch-spire.level.json` | 48×36 | 1728 | 5 | all | 5 | 68 | %100 | Easy |
| 3 | **Stone Circle** | `level-2276-arch-stone-circle.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %96 | Easy |
| 4 | **Watchtower** | `level-2885-arch-watchtower.level.json` | 48×36 | 1728 | 7 | all | 5 | 63 | %96 | Easy |
| 5 | **Colonnade** | `level-2886-arch-colonnade.level.json` | 48×48 | 2304 | 5 | all | 5 | 66 | %92 | Easy |
| 6 | **Rotunda** | `level-2887-arch-rotunda.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %92 | Easy |
| 7 | **Step Pyramid** | `level-2277-arch-step-pyramid.level.json` | 48×48 | 2304 | 6 | all | 5 | 65 | %88 | Medium |
| 8 | **Minaret** | `level-2888-arch-minaret.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %88 | Medium |
| 9 | **Triumphal Arch** | `level-2278-arch-triumphal-arch.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %83 | Medium |
| 10 | **Stone Bridge** | `level-2889-arch-stone-bridge.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %83 | Medium |
| 11 | **Aqueduct** | `level-2279-arch-aqueduct.level.json` | 48×48 | 2304 | 5 | all | 5 | 61 | %79 | Medium |
| 12 | **Stilt House** | `level-2890-arch-stilt-house.level.json` | 48×48 | 2304 | 10 | all | 5 | 73 | %75 | Medium |
| 13 | **Drawbridge** | `level-2891-arch-drawbridge.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %75 | Medium |
| 14 | **Greek Temple** | `level-2280-arch-greek-temple.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %71 | Medium |
| 15 | **Castle Keep** | `level-2892-arch-castle-keep.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %71 | Medium |
| 16 | **Bell Tower** | `level-2281-arch-bell-tower.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %67 | Medium |
| 17 | **Ziggurat** | `level-2282-arch-ziggurat.level.json` | 48×48 | 2304 | 7 | all | 5 | 70 | %62 | Hard |
| 18 | **Cave Dwelling** | `level-2893-arch-cave-dwelling.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %58 | Hard |
| 19 | **Forum Ruins** | `level-2894-arch-forum-ruins.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %58 | Hard |
| 20 | **Onion Domes** | `level-2283-arch-onion-domes.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %54 | Hard |
| 21 | **Gothic Cathedral** | `level-2284-arch-gothic-cathedral.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %50 | Hard |
| 22 | **Glass Dome** | `level-2895-arch-glass-dome.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %46 | Hard |
| 23 | **Geodesic Dome** | `level-2285-arch-geodesic-dome.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %42 | Expert |
| 24 | **Amphitheater** | `level-2286-arch-amphitheater.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %38 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Building Blocks** | `level-2287-toy-building-blocks.level.json` | 48×48 | 2304 | 8 | all | 5 | 72 | %100 | Easy |
| 2 | **Hobby Horse** | `level-2288-toy-hobby-horse.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %100 | Easy |
| 3 | **Spinning Top** | `level-2289-toy-spinning-top.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %96 | Easy |
| 4 | **Toy Duck** | `level-2290-toy-toy-duck.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %96 | Easy |
| 5 | **Toy Drum** | `level-2291-toy-toy-drum.level.json` | 48×36 | 1728 | 7 | all | 5 | 67 | %92 | Easy |
| 6 | **Toy Train** | `level-2292-toy-toy-train.level.json` | 48×48 | 2304 | 10 | all | 5 | 67 | %92 | Easy |
| 7 | **Toy Sailboat** | `level-2293-toy-toy-sailboat.level.json` | 48×48 | 2304 | 8 | all | 5 | 65 | %88 | Medium |
| 8 | **Rocking Horse** | `level-2294-toy-rocking-horse.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %88 | Medium |
| 9 | **Rag Doll** | `level-2295-toy-rag-doll.level.json` | 48×48 | 2304 | 8 | all | 5 | 63 | %83 | Medium |
| 10 | **Jack-in-the-Box** | `level-2296-toy-jack-in-the-box.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %83 | Medium |
| 11 | **Marbles** | `level-2297-toy-marbles.level.json` | 48×48 | 2304 | 9 | bottom | 5 | 69 | %79 | Medium |
| 12 | **Pull-Along Dog** | `level-2298-toy-pull-along-dog.level.json` | 48×48 | 2304 | 7 | all | 5 | 68 | %75 | Medium |
| 13 | **Stacking Rings** | `level-2299-toy-stacking-rings.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %75 | Medium |
| 14 | **Wind-Up Mouse** | `level-2300-toy-wind-up-mouse.level.json` | 48×48 | 2304 | 7 | all | 5 | 62 | %71 | Medium |
| 15 | **Kaleidoscope** | `level-2301-toy-kaleidoscope.level.json` | 48×48 | 2304 | 9 | all | 5 | 74 | %71 | Medium |
| 16 | **Toy Soldier** | `level-2302-toy-toy-soldier.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %67 | Medium |
| 17 | **Bouncy Ball** | `level-2303-toy-bouncy-ball.level.json` | 48×48 | 2304 | 8 | all | 5 | 64 | %58 | Hard |
| 18 | **Shape Sorter** | `level-2304-toy-shape-sorter.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %58 | Hard |
| 19 | **Toy Xylophone** | `level-2305-toy-toy-xylophone.level.json` | 48×36 | 1728 | 14 | all | 5 | 74 | %54 | Hard |
| 20 | **Plush Bunny** | `level-2306-toy-plush-bunny.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %50 | Hard |
| 21 | **Dollhouse** | `level-2307-toy-dollhouse.level.json` | 48×48 | 2304 | 10 | all | 5 | 71 | %50 | Hard |
| 22 | **Pinwheel** | `level-2308-toy-pinwheel.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 72 | %46 | Hard |
| 23 | **Puzzle Cube** | `level-2309-toy-puzzle-cube.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %42 | Expert |
| 24 | **Sand Bucket** | `level-2310-toy-sand-bucket.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %33 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Tin Can Phone** | `level-2311-comm-tin-can-phone.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %100 | Easy |
| 2 | **Smoke Signal** | `level-2312-comm-smoke-signal.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %96 | Easy |
| 3 | **Headset** | `level-2313-comm-headset.level.json` | 48×48 | 2304 | 5 | all | 5 | 63 | %96 | Easy |
| 4 | **Walkie-Talkie** | `level-2314-comm-walkie-talkie.level.json` | 48×48 | 2304 | 7 | all | 5 | 70 | %92 | Easy |
| 5 | **Signal Lamp** | `level-2315-comm-signal-lamp.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %88 | Medium |
| 6 | **Payphone** | `level-2316-comm-payphone.level.json` | 48×48 | 2304 | 6 | all | 5 | 59 | %88 | Medium |
| 7 | **Telegraph Key** | `level-2317-comm-telegraph-key.level.json` | 48×48 | 2304 | 7 | all | 5 | 66 | %83 | Medium |
| 8 | **Satellite Dish** | `level-2318-comm-satellite-dish.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %83 | Medium |
| 9 | **Radio Tower** | `level-2319-comm-radio-tower.level.json` | 48×48 | 2304 | 7 | all | 5 | 76 | %79 | Medium |
| 10 | **Talking Drum** | `level-2320-comm-talking-drum.level.json` | 48×48 | 2304 | 6 | all | 5 | 73 | %79 | Medium |
| 11 | **Wi-Fi Router** | `level-2321-comm-wi-fi-router.level.json` | 48×48 | 2304 | 8 | all | 5 | 76 | %75 | Medium |
| 12 | **Message in a Bottle** | `level-2322-comm-message-in-a-bottle.level.json` | 48×48 | 2304 | 7 | sides | 5 | 69 | %75 | Medium |
| 13 | **Cordless Phone** | `level-2323-comm-cordless-phone.level.json` | 48×36 | 1728 | 8 | all | 5 | 59 | %71 | Medium |
| 14 | **Flip Phone** | `level-2324-comm-flip-phone.level.json` | 48×48 | 2304 | 8 | all | 5 | 71 | %67 | Medium |
| 15 | **Answering Machine** | `level-2325-comm-answering-machine.level.json` | 48×48 | 2304 | 8 | all | 5 | 68 | %62 | Hard |
| 16 | **Webcam** | `level-2326-comm-webcam.level.json` | 48×48 | 2304 | 9 | all | 5 | 74 | %58 | Hard |
| 17 | **Ham Radio** | `level-2327-comm-ham-radio.level.json` | 48×48 | 2304 | 8 | all | 5 | 67 | %58 | Hard |
| 18 | **Carrier Pigeon** | `level-2328-comm-carrier-pigeon.level.json` | 48×48 | 2304 | 9 | all | 5 | 72 | %54 | Hard |
| 19 | **Smartwatch** | `level-2329-comm-smartwatch.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %50 | Hard |
| 20 | **Signal Flags** | `level-2330-comm-signal-flags.level.json` | 48×48 | 2304 | 9 | all | 5 | 66 | %50 | Hard |
| 21 | **Switchboard** | `level-2331-comm-switchboard.level.json` | 48×48 | 2304 | 9 | all | 5 | 74 | %46 | Hard |
| 22 | **Baby Monitor** | `level-2332-comm-baby-monitor.level.json` | 48×48 | 2304 | 11 | all | 5 | 66 | %42 | Expert |
| 23 | **Intercom** | `level-2333-comm-intercom.level.json` | 48×48 | 2304 | 12 | all | 5 | 68 | %38 | Expert |
| 24 | **Smartphone** | `level-2334-comm-smartphone.level.json` | 48×48 | 2304 | 13 | all | 5 | 66 | %33 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Punch Card** | `level-2335-pc-punch-card.level.json` | 48×48 | 2304 | 5 | all | 5 | 69 | %100 | Easy |
| 2 | **USB Stick** | `level-2336-pc-usb-stick.level.json` | 48×48 | 2304 | 8 | all | 5 | 73 | %96 | Easy |
| 3 | **Solid State Drive** | `level-2337-pc-solid-state-drive.level.json` | 48×48 | 2304 | 7 | all | 5 | 65 | %96 | Easy |
| 4 | **RAM Stick** | `level-2338-pc-ram-stick.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %92 | Easy |
| 5 | **CPU Chip** | `level-2339-pc-cpu-chip.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %88 | Medium |
| 6 | **VR Headset** | `level-2340-pc-vr-headset.level.json` | 48×48 | 2304 | 7 | all | 5 | 65 | %88 | Medium |
| 7 | **Computer Monitor** | `level-2341-pc-computer-monitor.level.json` | 48×48 | 2304 | 9 | all | 5 | 66 | %83 | Medium |
| 8 | **E-Reader** | `level-2342-pc-e-reader.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %83 | Medium |
| 9 | **Hard Drive** | `level-2343-pc-hard-drive.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %79 | Medium |
| 10 | **Server Rack** | `level-2344-pc-server-rack.level.json` | 48×36 | 1728 | 7 | all | 5 | 71 | %75 | Medium |
| 11 | **Cooling Fan** | `level-2345-pc-cooling-fan.level.json` | 48×48 | 2304 | 7 | all | 5 | 66 | %75 | Medium |
| 12 | **Power Supply** | `level-2346-pc-power-supply.level.json` | 48×48 | 2304 | 8 | all | 5 | 67 | %71 | Medium |
| 13 | **Graphics Tablet** | `level-2347-pc-graphics-tablet.level.json` | 48×48 | 2304 | 7 | all | 5 | 74 | %67 | Medium |
| 14 | **Flatbed Scanner** | `level-2348-pc-flatbed-scanner.level.json` | 48×48 | 2304 | 8 | all | 5 | 65 | %67 | Medium |
| 15 | **Mechanical Keyboard** | `level-2349-pc-mechanical-keyboard.level.json` | 48×48 | 2304 | 8 | all | 5 | 62 | %62 | Hard |
| 16 | **Motherboard** | `level-2350-pc-motherboard.level.json` | 48×48 | 2304 | 7 | all | 5 | 65 | %58 | Hard |
| 17 | **Computer Case** | `level-2351-pc-computer-case.level.json` | 48×48 | 2304 | 9 | all | 5 | 68 | %58 | Hard |
| 18 | **Tablet Computer** | `level-2352-pc-tablet-computer.level.json` | 48×48 | 2304 | 8 | all | 5 | 73 | %54 | Hard |
| 19 | **Mainframe** | `level-2353-pc-mainframe.level.json` | 48×48 | 2304 | 8 | all | 5 | 64 | %50 | Hard |
| 20 | **Graphics Card** | `level-2354-pc-graphics-card.level.json` | 48×48 | 2304 | 9 | all | 5 | 74 | %50 | Hard |
| 21 | **Ethernet Cable** | `level-2355-pc-ethernet-cable.level.json` | 48×48 | 2304 | 10 | all | 5 | 74 | %46 | Hard |
| 22 | **3D Printer** | `level-2356-pc-3d-printer.level.json` | 48×48 | 2304 | 10 | all | 5 | 71 | %42 | Expert |
| 23 | **Network Switch** | `level-2357-pc-network-switch.level.json` | 48×48 | 2304 | 10 | all | 5 | 69 | %38 | Expert |
| 24 | **All-in-One PC** | `level-2358-pc-all-in-one-pc.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %33 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Rolling Pin** | `level-2359-kit-rolling-pin.level.json` | 48×48 | 2304 | 5 | all | 5 | 71 | %100 | Easy |
| 2 | **Oven Mitt** | `level-2360-kit-oven-mitt.level.json` | 48×36 | 1728 | 5 | all | 5 | 68 | %100 | Easy |
| 3 | **Pepper Mill** | `level-2361-kit-pepper-mill.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %96 | Easy |
| 4 | **Kettle** | `level-2362-kit-kettle.level.json` | 48×36 | 1728 | 5 | all | 5 | 62 | %96 | Easy |
| 5 | **Ladle** | `level-2363-kit-ladle.level.json` | 48×36 | 1728 | 5 | all | 5 | 66 | %92 | Easy |
| 6 | **Mortar and Pestle** | `level-2364-kit-mortar-and-pestle.level.json` | 48×36 | 1728 | 5 | all | 5 | 63 | %88 | Medium |
| 7 | **Whisk** | `level-2365-kit-whisk.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %88 | Medium |
| 8 | **Colander** | `level-2366-kit-colander.level.json` | 48×48 | 2304 | 5 | sides | 5 | 65 | %83 | Medium |
| 9 | **Spatula** | `level-2367-kit-spatula.level.json` | 48×48 | 2304 | 6 | sides | 5 | 72 | %83 | Medium |
| 10 | **Juicer** | `level-2368-kit-juicer.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %79 | Medium |
| 11 | **Stand Mixer** | `level-2369-kit-stand-mixer.level.json` | 48×48 | 2304 | 6 | sides | 5 | 66 | %79 | Medium |
| 12 | **Frying Pan** | `level-2370-kit-frying-pan.level.json` | 48×48 | 2304 | 6 | all | 5 | 61 | %75 | Medium |
| 13 | **Egg Timer** | `level-2371-kit-egg-timer.level.json` | 48×48 | 2304 | 6 | sides | 5 | 64 | %67 | Medium |
| 14 | **Toaster** | `level-2372-kit-toaster.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %67 | Medium |
| 15 | **Grater** | `level-2373-kit-grater.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %62 | Hard |
| 16 | **Saucepan** | `level-2374-kit-saucepan.level.json` | 48×48 | 2304 | 7 | all | 5 | 63 | %58 | Hard |
| 17 | **French Press** | `level-2375-kit-french-press.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %58 | Hard |
| 18 | **Coffee Maker** | `level-2376-kit-coffee-maker.level.json` | 48×48 | 2304 | 7 | all | 5 | 73 | %54 | Hard |
| 19 | **Waffle Iron** | `level-2377-kit-waffle-iron.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %50 | Hard |
| 20 | **Measuring Cups** | `level-2378-kit-measuring-cups.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 61 | %50 | Hard |
| 21 | **Microwave** | `level-2379-kit-microwave.level.json` | 48×48 | 2304 | 8 | all | 5 | 73 | %46 | Hard |
| 22 | **Blender** | `level-2380-kit-blender.level.json` | 48×48 | 2304 | 8 | all | 5 | 75 | %42 | Expert |
| 23 | **Cutting Board** | `level-2381-kit-cutting-board.level.json` | 48×48 | 2304 | 9 | bottom | 5 | 75 | %42 | Expert |
| 24 | **Spice Rack** | `level-2382-kit-spice-rack.level.json` | 48×48 | 2304 | 9 | all | 5 | 71 | %33 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Watering Can** | `level-2383-gdn-watering-can.level.json` | 48×48 | 2304 | 5 | all | 5 | 72 | %100 | Easy |
| 2 | **Dibber** | `level-2384-gdn-dibber.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %96 | Easy |
| 3 | **Garden Spade** | `level-2385-gdn-garden-spade.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %96 | Easy |
| 4 | **Trowel** | `level-2386-gdn-trowel.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %92 | Easy |
| 5 | **Hand Fork** | `level-2387-gdn-hand-fork.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %92 | Easy |
| 6 | **Pitchfork** | `level-2388-gdn-pitchfork.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %88 | Medium |
| 7 | **Sprinkler** | `level-2389-gdn-sprinkler.level.json` | 48×48 | 2304 | 10 | sides | 5 | 71 | %88 | Medium |
| 8 | **Garden Kneeler** | `level-2390-gdn-garden-kneeler.level.json` | 48×48 | 2304 | 6 | sides | 5 | 63 | %83 | Medium |
| 9 | **Rake** | `level-2391-gdn-rake.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %83 | Medium |
| 10 | **Scythe** | `level-2392-gdn-scythe.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %79 | Medium |
| 11 | **Hoe** | `level-2393-gdn-hoe.level.json` | 48×36 | 1728 | 10 | all | 5 | 75 | %75 | Medium |
| 12 | **Lawn Mower** | `level-2394-gdn-lawn-mower.level.json` | 48×36 | 1728 | 7 | all | 5 | 63 | %71 | Medium |
| 13 | **Hedge Trimmer** | `level-2395-gdn-hedge-trimmer.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %71 | Medium |
| 14 | **Hedge Shears** | `level-2396-gdn-hedge-shears.level.json` | 48×48 | 2304 | 7 | sides | 5 | 65 | %67 | Medium |
| 15 | **Garden Hose** | `level-2397-gdn-garden-hose.level.json` | 48×48 | 2304 | 7 | all | 5 | 68 | %67 | Medium |
| 16 | **Pruning Shears** | `level-2398-gdn-pruning-shears.level.json` | 48×36 | 1728 | 7 | all | 5 | 63 | %62 | Hard |
| 17 | **Chainsaw** | `level-2399-gdn-chainsaw.level.json` | 48×48 | 2304 | 7 | all | 5 | 64 | %58 | Hard |
| 18 | **Compost Bin** | `level-2400-gdn-compost-bin.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %54 | Hard |
| 19 | **Pressure Sprayer** | `level-2401-gdn-pressure-sprayer.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 63 | %50 | Hard |
| 20 | **Bulb Planter** | `level-2402-gdn-bulb-planter.level.json` | 48×48 | 2304 | 8 | sides | 5 | 76 | %50 | Hard |
| 21 | **Wheelbarrow** | `level-2403-gdn-wheelbarrow.level.json` | 48×48 | 2304 | 8 | sides | 5 | 71 | %46 | Hard |
| 22 | **Leaf Blower** | `level-2404-gdn-leaf-blower.level.json` | 48×48 | 2304 | 8 | all | 5 | 65 | %42 | Expert |
| 23 | **Seed Packet** | `level-2405-gdn-seed-packet.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %38 | Expert |
| 24 | **Loppers** | `level-2406-gdn-loppers.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %33 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Daisy** | `level-2407-flw-daisy.level.json` | 48×48 | 2304 | 5 | all | 5 | 70 | %100 | Easy |
| 2 | **Carnation** | `level-2408-flw-carnation.level.json` | 48×36 | 1728 | 6 | all | 5 | 72 | %100 | Easy |
| 3 | **Snowdrop** | `level-2409-flw-snowdrop.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %96 | Easy |
| 4 | **Calla Lily** | `level-2410-flw-calla-lily.level.json` | 48×36 | 1728 | 7 | all | 5 | 66 | %96 | Easy |
| 5 | **Poppy** | `level-2411-flw-poppy.level.json` | 48×48 | 2304 | 5 | all | 5 | 62 | %92 | Easy |
| 6 | **Lavender** | `level-2412-flw-lavender.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %92 | Easy |
| 7 | **Daffodil** | `level-2413-flw-daffodil.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %88 | Medium |
| 8 | **Peony** | `level-2414-flw-peony.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %88 | Medium |
| 9 | **Magnolia** | `level-2415-flw-magnolia.level.json` | 48×36 | 1728 | 6 | all | 5 | 71 | %83 | Medium |
| 10 | **Bluebell** | `level-2416-flw-bluebell.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %79 | Medium |
| 11 | **Morning Glory** | `level-2417-flw-morning-glory.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %75 | Medium |
| 12 | **Water Lily** | `level-2418-flw-water-lily.level.json` | 48×48 | 2304 | 7 | all | 5 | 73 | %71 | Medium |
| 13 | **Iris** | `level-2419-flw-iris.level.json` | 48×48 | 2304 | 7 | all | 5 | 77 | %67 | Medium |
| 14 | **Marigold** | `level-2420-flw-marigold.level.json` | 48×36 | 1728 | 7 | all | 5 | 74 | %67 | Medium |
| 15 | **Dandelion** | `level-2421-flw-dandelion.level.json` | 48×36 | 1728 | 7 | all | 5 | 67 | %62 | Hard |
| 16 | **Lilac** | `level-2422-flw-lilac.level.json` | 48×48 | 2304 | 7 | sides | 5 | 66 | %58 | Hard |
| 17 | **Bird of Paradise** | `level-2423-flw-bird-of-paradise.level.json` | 48×36 | 1728 | 7 | all | 5 | 60 | %58 | Hard |
| 18 | **Forget-Me-Not** | `level-2424-flw-forget-me-not.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %54 | Hard |
| 19 | **Pansy** | `level-2425-flw-pansy.level.json` | 48×48 | 2304 | 8 | all | 5 | 76 | %50 | Hard |
| 20 | **Foxglove** | `level-2426-flw-foxglove.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 67 | %50 | Hard |
| 21 | **Dahlia** | `level-2427-flw-dahlia.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %46 | Hard |
| 22 | **Crocus** | `level-2428-flw-crocus.level.json` | 48×48 | 2304 | 9 | all | 5 | 66 | %42 | Expert |
| 23 | **Lupin** | `level-2429-flw-lupin.level.json` | 48×48 | 2304 | 9 | all | 5 | 75 | %38 | Expert |
| 24 | **Orchid** | `level-2430-flw-orchid.level.json` | 48×48 | 2304 | 9 | all | 5 | 70 | %33 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Monstera** | `level-2431-plt-monstera.level.json` | 48×36 | 1728 | 5 | all | 5 | 70 | %100 | Easy |
| 2 | **Aloe Vera** | `level-2432-plt-aloe-vera.level.json` | 48×36 | 1728 | 5 | all | 5 | 68 | %100 | Easy |
| 3 | **Bamboo** | `level-2433-plt-bamboo.level.json` | 48×36 | 1728 | 5 | all | 5 | 70 | %96 | Easy |
| 4 | **Fern** | `level-2434-plt-fern.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %92 | Easy |
| 5 | **Tumbleweed** | `level-2435-plt-tumbleweed.level.json` | 48×48 | 2304 | 5 | all | 5 | 63 | %88 | Medium |
| 6 | **Cotton Plant** | `level-2436-plt-cotton-plant.level.json` | 48×48 | 2304 | 5 | all | 5 | 71 | %88 | Medium |
| 7 | **Wheat** | `level-2437-plt-wheat.level.json` | 48×36 | 1728 | 5 | all | 5 | 59 | %83 | Medium |
| 8 | **Pitcher Plant** | `level-2438-plt-pitcher-plant.level.json` | 48×36 | 1728 | 5 | all | 5 | 65 | %83 | Medium |
| 9 | **Oak Tree** | `level-2439-plt-oak-tree.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %79 | Medium |
| 10 | **Snake Plant** | `level-2440-plt-snake-plant.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %75 | Medium |
| 11 | **Weeping Willow** | `level-2441-plt-weeping-willow.level.json` | 48×36 | 1728 | 6 | all | 5 | 74 | %71 | Medium |
| 12 | **Succulent** | `level-2442-plt-succulent.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %71 | Medium |
| 13 | **Basil** | `level-2443-plt-basil.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %67 | Medium |
| 14 | **Ivy** | `level-2444-plt-ivy.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %67 | Medium |
| 15 | **Jade Plant** | `level-2445-plt-jade-plant.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %62 | Hard |
| 16 | **Moss** | `level-2446-plt-moss.level.json` | 48×48 | 2304 | 7 | sides | 5 | 65 | %58 | Hard |
| 17 | **Baobab** | `level-2447-plt-baobab.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %58 | Hard |
| 18 | **Papyrus** | `level-2448-plt-papyrus.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %54 | Hard |
| 19 | **Cattail** | `level-2449-plt-cattail.level.json` | 48×48 | 2304 | 7 | sides | 5 | 68 | %50 | Hard |
| 20 | **Rosemary** | `level-2450-plt-rosemary.level.json` | 48×36 | 1728 | 7 | all | 5 | 59 | %50 | Hard |
| 21 | **Bonsai** | `level-2451-plt-bonsai.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %46 | Hard |
| 22 | **Spider Plant** | `level-2452-plt-spider-plant.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %42 | Expert |
| 23 | **Venus Flytrap** | `level-2453-plt-venus-flytrap.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %38 | Expert |
| 24 | **Kelp** | `level-2454-plt-kelp.level.json` | 48×48 | 2304 | 9 | all | 5 | 72 | %33 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Gift Box** | `level-2455-gft-gift-box.level.json` | 48×48 | 2304 | 5 | all | 5 | 71 | %100 | Easy |
| 2 | **Ribbon Bow** | `level-2456-gft-ribbon-bow.level.json` | 48×48 | 2304 | 5 | all | 5 | 72 | %96 | Easy |
| 3 | **Gift Tag** | `level-2457-gft-gift-tag.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %96 | Easy |
| 4 | **Gift Card** | `level-2458-gft-gift-card.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %92 | Easy |
| 5 | **Greeting Card** | `level-2459-gft-greeting-card.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %88 | Medium |
| 6 | **Locket** | `level-2460-gft-locket.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %88 | Medium |
| 7 | **Gift Bag** | `level-2461-gft-gift-bag.level.json` | 48×48 | 2304 | 7 | all | 5 | 76 | %83 | Medium |
| 8 | **Keychain** | `level-2462-gft-keychain.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %79 | Medium |
| 9 | **Ring Box** | `level-2463-gft-ring-box.level.json` | 48×48 | 2304 | 7 | all | 5 | 68 | %79 | Medium |
| 10 | **Piggy Bank** | `level-2464-gft-piggy-bank.level.json` | 48×48 | 2304 | 7 | all | 5 | 65 | %75 | Medium |
| 11 | **Christmas Cracker** | `level-2465-gft-christmas-cracker.level.json` | 48×48 | 2304 | 7 | all | 5 | 74 | %75 | Medium |
| 12 | **Mittens** | `level-2466-gft-mittens.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %71 | Medium |
| 13 | **Perfume** | `level-2467-gft-perfume.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %67 | Medium |
| 14 | **Music Box** | `level-2468-gft-music-box.level.json` | 48×48 | 2304 | 7 | all | 5 | 68 | %67 | Medium |
| 15 | **Advent Calendar** | `level-2469-gft-advent-calendar.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %62 | Hard |
| 16 | **Party Hat** | `level-2470-gft-party-hat.level.json` | 48×48 | 2304 | 8 | all | 5 | 65 | %58 | Hard |
| 17 | **Photo Frame** | `level-2471-gft-photo-frame.level.json` | 48×48 | 2304 | 8 | all | 5 | 64 | %58 | Hard |
| 18 | **Wrapping Paper** | `level-2472-gft-wrapping-paper.level.json` | 48×48 | 2304 | 8 | sides | 5 | 69 | %54 | Hard |
| 19 | **Jewelry Box** | `level-2473-gft-jewelry-box.level.json` | 48×48 | 2304 | 8 | all | 5 | 62 | %50 | Hard |
| 20 | **Chocolate Box** | `level-2474-gft-chocolate-box.level.json` | 48×48 | 2304 | 8 | all | 5 | 75 | %50 | Hard |
| 21 | **Snow Globe** | `level-2475-gft-snow-globe.level.json` | 48×48 | 2304 | 8 | all | 5 | 66 | %46 | Hard |
| 22 | **Gift Basket** | `level-2476-gft-gift-basket.level.json` | 48×48 | 2304 | 8 | sides | 5 | 73 | %42 | Expert |
| 23 | **Pinata** | `level-2477-gft-pinata.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %38 | Expert |
| 24 | **Matryoshka** | `level-2478-gft-matryoshka.level.json` | 48×48 | 2304 | 9 | all | 5 | 72 | %33 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Red Blood Cell** | `level-2969-cell-red-blood-cell.level.json` | 48×48 | 2304 | 4 | all | 5 | 69 | %100 | Easy |
| 2 | **Muscle Cell** | `level-2970-cell-muscle-cell.level.json` | 48×48 | 2304 | 4 | all | 5 | 69 | %96 | Easy |
| 3 | **Fat Cell** | `level-2971-cell-fat-cell.level.json` | 48×48 | 2304 | 4 | all | 5 | 62 | %96 | Easy |
| 4 | **Mitochondrion** | `level-2972-cell-mitochondrion.level.json` | 48×48 | 2304 | 4 | all | 5 | 64 | %92 | Easy |
| 5 | **Cell Division** | `level-2973-cell-cell-division.level.json` | 48×48 | 2304 | 4 | all | 5 | 67 | %88 | Medium |
| 6 | **Bone Cell** | `level-2974-cell-bone-cell.level.json` | 48×48 | 2304 | 4 | all | 5 | 67 | %88 | Medium |
| 7 | **Diatom** | `level-2975-cell-diatom.level.json` | 48×48 | 2304 | 4 | all | 5 | 68 | %83 | Medium |
| 8 | **Bacterium** | `level-2976-cell-bacterium.level.json` | 48×48 | 2304 | 5 | all | 5 | 72 | %79 | Medium |
| 9 | **Ciliated Cell** | `level-2977-cell-ciliated-cell.level.json` | 48×48 | 2304 | 5 | all | 5 | 72 | %79 | Medium |
| 10 | **Chloroplast** | `level-2978-cell-chloroplast.level.json` | 48×48 | 2304 | 5 | all | 5 | 72 | %75 | Medium |
| 11 | **Animal Cell** | `level-2979-cell-animal-cell.level.json` | 48×48 | 2304 | 6 | all | 5 | 62 | %71 | Medium |
| 12 | **Egg Cell** | `level-2980-cell-egg-cell.level.json` | 48×36 | 1728 | 6 | all | 5 | 55 | %71 | Medium |
| 13 | **Yeast Cell** | `level-2981-cell-yeast-cell.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %67 | Medium |
| 14 | **Neuron** | `level-2982-cell-neuron.level.json` | 48×48 | 2304 | 5 | all | 5 | 66 | %67 | Medium |
| 15 | **Skin Cells** | `level-2983-cell-skin-cells.level.json` | 48×48 | 2304 | 5 | all | 5 | 69 | %62 | Hard |
| 16 | **Guard Cells** | `level-2984-cell-guard-cells.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %62 | Hard |
| 17 | **Platelets** | `level-2985-cell-platelets.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %58 | Hard |
| 18 | **Euglena** | `level-2986-cell-euglena.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %54 | Hard |
| 19 | **Amoeba** | `level-2987-cell-amoeba.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %50 | Hard |
| 20 | **Plant Cell** | `level-2988-cell-plant-cell.level.json` | 48×48 | 2304 | 7 | all | 5 | 71 | %46 | Hard |
| 21 | **Root Hair Cell** | `level-2989-cell-root-hair-cell.level.json` | 48×48 | 2304 | 6 | all | 5 | 75 | %46 | Hard |
| 22 | **White Blood Cell** | `level-2990-cell-white-blood-cell.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %42 | Expert |
| 23 | **Paramecium** | `level-2991-cell-paramecium.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %38 | Expert |
| 24 | **Stem Cell** | `level-2992-cell-stem-cell.level.json` | 48×36 | 1728 | 5 | all | 5 | 64 | %33 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Heart** | `level-2993-organ-heart.level.json` | 48×36 | 1728 | 4 | all | 5 | 71 | %100 | Easy |
| 2 | **Oesophagus** | `level-2994-organ-oesophagus.level.json` | 48×36 | 1728 | 4 | all | 5 | 70 | %100 | Easy |
| 3 | **Human Brain** | `level-2995-organ-brain.level.json` | 48×36 | 1728 | 4 | all | 5 | 58 | %96 | Easy |
| 4 | **Stomach** | `level-2996-organ-stomach.level.json` | 48×36 | 1728 | 4 | all | 5 | 60 | %96 | Easy |
| 5 | **Small Intestine** | `level-2997-organ-small-intestine.level.json` | 48×36 | 1728 | 4 | all | 5 | 61 | %92 | Easy |
| 6 | **Skin** | `level-2998-organ-skin.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %92 | Easy |
| 7 | **Large Intestine** | `level-2999-organ-large-intestine.level.json` | 48×36 | 1728 | 4 | all | 5 | 66 | %88 | Medium |
| 8 | **Gallbladder** | `level-3000-organ-gallbladder.level.json` | 48×36 | 1728 | 4 | all | 5 | 53 | %88 | Medium |
| 9 | **Bladder** | `level-3001-organ-bladder.level.json` | 48×36 | 1728 | 4 | all | 5 | 60 | %83 | Medium |
| 10 | **Inner Ear** | `level-3002-organ-inner-ear.level.json` | 48×48 | 2304 | 4 | all | 5 | 71 | %79 | Medium |
| 11 | **Appendix** | `level-3003-organ-appendix.level.json` | 48×36 | 1728 | 4 | all | 5 | 69 | %75 | Medium |
| 12 | **Spinal Cord** | `level-3004-organ-spinal-cord.level.json` | 48×36 | 1728 | 4 | all | 5 | 69 | %71 | Medium |
| 13 | **Lungs and Windpipe** | `level-3005-organ-lungs.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %71 | Medium |
| 14 | **Kidneys** | `level-3006-organ-kidneys.level.json` | 48×36 | 1728 | 5 | all | 5 | 70 | %67 | Medium |
| 15 | **Spleen** | `level-3007-organ-spleen.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %62 | Hard |
| 16 | **Biceps** | `level-3008-organ-biceps.level.json` | 48×48 | 2304 | 5 | all | 5 | 61 | %62 | Hard |
| 17 | **Thyroid** | `level-3009-organ-thyroid.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %58 | Hard |
| 18 | **Diaphragm** | `level-3010-organ-diaphragm.level.json` | 48×36 | 1728 | 5 | all | 5 | 66 | %54 | Hard |
| 19 | **Voice Box** | `level-3011-organ-voice-box.level.json` | 48×48 | 2304 | 5 | all | 5 | 71 | %54 | Hard |
| 20 | **Liver** | `level-3012-organ-liver.level.json` | 48×48 | 2304 | 6 | all | 5 | 75 | %50 | Hard |
| 21 | **Pancreas** | `level-3013-organ-pancreas.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %46 | Hard |
| 22 | **Molar** | `level-3014-organ-molar.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 65 | %46 | Hard |
| 23 | **Human Eye** | `level-3015-organ-eye.level.json` | 48×48 | 2304 | 6 | all | 5 | 75 | %42 | Expert |
| 24 | **Tonsils** | `level-3016-organ-tonsils.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %33 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Wheelchair** | `level-3017-hosp-wheelchair.level.json` | 48×48 | 2304 | 4 | all | 5 | 71 | %100 | Easy |
| 2 | **Hospital Gown** | `level-3018-hosp-hospital-gown.level.json` | 48×36 | 1728 | 4 | all | 5 | 68 | %100 | Easy |
| 3 | **Medical Gloves** | `level-3019-hosp-medical-gloves.level.json` | 48×48 | 2304 | 4 | all | 5 | 75 | %96 | Easy |
| 4 | **Eye Chart** | `level-3020-hosp-eye-chart.level.json` | 48×48 | 2304 | 4 | all | 5 | 69 | %96 | Easy |
| 5 | **Walking Frame** | `level-3021-hosp-walking-frame.level.json` | 48×48 | 2304 | 4 | all | 5 | 63 | %92 | Easy |
| 6 | **Helipad** | `level-3022-hosp-helipad.level.json` | 48×36 | 1728 | 4 | all | 5 | 56 | %88 | Medium |
| 7 | **First Aid Kit** | `level-3023-hosp-first-aid-kit.level.json` | 48×48 | 2304 | 5 | all | 5 | 70 | %83 | Medium |
| 8 | **Medicine Bottle** | `level-3024-hosp-medicine-bottle.level.json` | 48×36 | 1728 | 5 | all | 5 | 64 | %79 | Medium |
| 9 | **Surgical Mask** | `level-3025-hosp-surgical-mask.level.json` | 48×48 | 2304 | 5 | all | 5 | 74 | %79 | Medium |
| 10 | **Operating Lamp** | `level-3026-hosp-operating-lamp.level.json` | 48×36 | 1728 | 5 | all | 5 | 68 | %75 | Medium |
| 11 | **Blood Bag** | `level-3027-hosp-blood-bag.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %71 | Medium |
| 12 | **Reflex Hammer** | `level-3028-hosp-reflex-hammer.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %71 | Medium |
| 13 | **Blood Pressure Cuff** | `level-3029-hosp-blood-pressure-cuff.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %67 | Medium |
| 14 | **Hospital Bed** | `level-3030-hosp-hospital-bed.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %62 | Hard |
| 15 | **Stretcher** | `level-3031-hosp-stretcher.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %62 | Hard |
| 16 | **Drip Stand** | `level-3032-hosp-drip-stand.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %58 | Hard |
| 17 | **Heart Monitor** | `level-3033-hosp-heart-monitor.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %54 | Hard |
| 18 | **Scalpel** | `level-3034-hosp-scalpel.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %54 | Hard |
| 19 | **Plaster Cast** | `level-3035-hosp-plaster-cast.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %50 | Hard |
| 20 | **Arm Sling** | `level-3036-hosp-arm-sling.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %46 | Hard |
| 21 | **Oxygen Tank** | `level-3037-hosp-oxygen-tank.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %46 | Hard |
| 22 | **Defibrillator** | `level-3038-hosp-defibrillator.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %42 | Expert |
| 23 | **Baby Incubator** | `level-3039-hosp-baby-incubator.level.json` | 48×48 | 2304 | 6 | all | 5 | 74 | %38 | Expert |
| 24 | **MRI Scanner** | `level-3040-hosp-mri-scanner.level.json` | 48×48 | 2304 | 6 | all | 5 | 58 | %33 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Ruler** | `level-3041-school-ruler.level.json` | 48×48 | 2304 | 4 | all | 5 | 68 | %100 | Easy |
| 2 | **Protractor** | `level-3042-school-protractor.level.json` | 48×48 | 2304 | 4 | all | 5 | 70 | %96 | Easy |
| 3 | **Set Square** | `level-3043-school-set-square.level.json` | 48×48 | 2304 | 4 | all | 5 | 68 | %96 | Easy |
| 4 | **Glue Stick** | `level-3044-school-glue-stick.level.json` | 48×48 | 2304 | 4 | all | 5 | 69 | %92 | Easy |
| 5 | **Gold Star** | `level-3045-school-gold-star.level.json` | 48×48 | 2304 | 4 | all | 5 | 66 | %88 | Medium |
| 6 | **Chalkboard** | `level-3046-school-chalkboard.level.json` | 48×48 | 2304 | 5 | all | 5 | 61 | %88 | Medium |
| 7 | **School Bell** | `level-3047-school-school-bell.level.json` | 48×48 | 2304 | 5 | all | 5 | 75 | %83 | Medium |
| 8 | **Eraser** | `level-3048-school-eraser.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %79 | Medium |
| 9 | **Lunch Box** | `level-3049-school-lunch-box.level.json` | 48×48 | 2304 | 5 | all | 5 | 63 | %79 | Medium |
| 10 | **Water Bottle** | `level-3050-school-water-bottle.level.json` | 48×48 | 2304 | 5 | all | 5 | 74 | %75 | Medium |
| 11 | **Ring Binder** | `level-3051-school-ring-binder.level.json` | 48×48 | 2304 | 5 | all | 5 | 62 | %71 | Medium |
| 12 | **Stapler** | `level-3052-school-stapler.level.json` | 48×48 | 2304 | 5 | all | 5 | 61 | %71 | Medium |
| 13 | **Hopscotch** | `level-3053-school-hopscotch.level.json` | 48×48 | 2304 | 5 | all | 5 | 74 | %67 | Medium |
| 14 | **Beaker** | `level-3054-school-beaker.level.json` | 48×48 | 2304 | 5 | all | 5 | 69 | %62 | Hard |
| 15 | **School Desk** | `level-3055-school-school-desk.level.json` | 48×48 | 2304 | 6 | all | 5 | 60 | %62 | Hard |
| 16 | **Pencil Case** | `level-3056-school-pencil-case.level.json` | 48×48 | 2304 | 6 | all | 5 | 73 | %58 | Hard |
| 17 | **Pencil Sharpener** | `level-3057-school-pencil-sharpener.level.json` | 48×36 | 1728 | 6 | all | 5 | 61 | %54 | Hard |
| 18 | **Locker** | `level-3058-school-locker.level.json` | 48×36 | 1728 | 6 | all | 5 | 72 | %54 | Hard |
| 19 | **Exercise Book** | `level-3059-school-exercise-book.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %50 | Hard |
| 20 | **Paint Palette** | `level-3060-school-paint-palette.level.json` | 48×48 | 2304 | 6 | all | 5 | 75 | %46 | Hard |
| 21 | **Easel** | `level-3061-school-easel.level.json` | 48×48 | 2304 | 6 | all | 5 | 75 | %46 | Hard |
| 22 | **Bookcase** | `level-3062-school-bookcase.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %42 | Expert |
| 23 | **Report Card** | `level-3063-school-report-card.level.json` | 48×48 | 2304 | 6 | all | 5 | 73 | %38 | Expert |
| 24 | **Flagpole** | `level-3064-school-flagpole.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %33 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Thesis** | `level-3065-uni-thesis.level.json` | 48×48 | 2304 | 4 | all | 5 | 69 | %100 | Easy |
| 2 | **Graduation Gown** | `level-3066-uni-graduation-gown.level.json` | 48×36 | 1728 | 5 | all | 5 | 71 | %100 | Easy |
| 3 | **Laurel Wreath** | `level-3067-uni-laurel-wreath.level.json` | 48×36 | 1728 | 4 | all | 5 | 63 | %96 | Easy |
| 4 | **Diploma** | `level-3068-uni-diploma.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %96 | Easy |
| 5 | **Lecture Hall** | `level-3069-uni-lecture-hall.level.json` | 48×48 | 2304 | 5 | all | 5 | 62 | %92 | Easy |
| 6 | **Erlenmeyer Flask** | `level-3070-uni-erlenmeyer-flask.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %88 | Medium |
| 7 | **Bike Rack** | `level-3071-uni-bike-rack.level.json` | 48×48 | 2304 | 5 | all | 5 | 57 | %88 | Medium |
| 8 | **University Crest** | `level-3072-uni-university-crest.level.json` | 48×48 | 2304 | 5 | all | 5 | 66 | %83 | Medium |
| 9 | **Campus Gate** | `level-3073-uni-campus-gate.level.json` | 48×48 | 2304 | 6 | all | 5 | 74 | %79 | Medium |
| 10 | **College Pennant** | `level-3074-uni-college-pennant.level.json` | 48×36 | 1728 | 5 | all | 5 | 69 | %75 | Medium |
| 11 | **Pipette** | `level-3075-uni-pipette.level.json` | 48×36 | 1728 | 6 | all | 5 | 62 | %75 | Medium |
| 12 | **Lanyard** | `level-3076-uni-lanyard.level.json` | 48×36 | 1728 | 5 | all | 5 | 63 | %71 | Medium |
| 13 | **Lectern** | `level-3077-uni-lectern.level.json` | 48×36 | 1728 | 6 | all | 5 | 60 | %71 | Medium |
| 14 | **Dormitory** | `level-3078-uni-dormitory.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %67 | Medium |
| 15 | **Bunsen Burner** | `level-3079-uni-bunsen-burner.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %67 | Medium |
| 16 | **Student ID Card** | `level-3080-uni-student-id-card.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %62 | Hard |
| 17 | **Molecule Model** | `level-3081-uni-molecule-model.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %58 | Hard |
| 18 | **Projector Screen** | `level-3082-uni-projector-screen.level.json` | 48×36 | 1728 | 6 | all | 5 | 62 | %54 | Hard |
| 19 | **Desk Lamp** | `level-3083-uni-desk-lamp.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 71 | %54 | Hard |
| 20 | **Scientific Calculator** | `level-3084-uni-scientific-calculator.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %50 | Hard |
| 21 | **Whiteboard** | `level-3085-uni-whiteboard.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %46 | Hard |
| 22 | **Campus Map** | `level-3086-uni-campus-map.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %46 | Hard |
| 23 | **Periodic Table** | `level-3087-uni-periodic-table.level.json` | 48×48 | 2304 | 6 | all | 5 | 63 | %38 | Expert |
| 24 | **Noticeboard** | `level-3088-uni-noticeboard.level.json` | 48×48 | 2304 | 6 | all | 5 | 61 | %33 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Conveyor Belt** | `level-3089-fac-conveyor-belt.level.json` | 48×36 | 1728 | 5 | all | 5 | 69 | %100 | Easy |
| 2 | **Pallet Jack** | `level-3090-fac-pallet-jack.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %96 | Easy |
| 3 | **Oil Can** | `level-3091-fac-oil-can.level.json` | 48×48 | 2304 | 5 | all | 5 | 66 | %96 | Easy |
| 4 | **Cardboard Box** | `level-3092-fac-cardboard-box.level.json` | 48×48 | 2304 | 5 | all | 5 | 70 | %92 | Easy |
| 5 | **Welding Mask** | `level-3093-fac-welding-mask.level.json` | 48×48 | 2304 | 5 | all | 5 | 66 | %88 | Medium |
| 6 | **Steel Coil** | `level-3094-fac-steel-coil.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %88 | Medium |
| 7 | **Ear Defenders** | `level-3095-fac-ear-defenders.level.json` | 48×48 | 2304 | 5 | all | 5 | 77 | %83 | Medium |
| 8 | **Bottling Line** | `level-3096-fac-bottling-line.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %79 | Medium |
| 9 | **Smokestack** | `level-3097-fac-smokestack.level.json` | 48×36 | 1728 | 6 | all | 5 | 62 | %79 | Medium |
| 10 | **Pulley** | `level-3098-fac-pulley.level.json` | 48×36 | 1728 | 6 | all | 5 | 62 | %75 | Medium |
| 11 | **Lathe** | `level-3099-fac-lathe.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %71 | Medium |
| 12 | **Drill Press** | `level-3100-fac-drill-press.level.json` | 48×36 | 1728 | 6 | all | 5 | 60 | %71 | Medium |
| 13 | **Anvil** | `level-3101-fac-anvil.level.json` | 48×36 | 1728 | 6 | all | 5 | 58 | %67 | Medium |
| 14 | **Cooling Tower** | `level-3102-fac-cooling-tower.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %67 | Medium |
| 15 | **Pressure Gauge** | `level-3103-fac-pressure-gauge.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %62 | Hard |
| 16 | **Control Panel** | `level-3104-fac-control-panel.level.json` | 48×36 | 1728 | 6 | all | 5 | 53 | %62 | Hard |
| 17 | **Time Clock** | `level-3105-fac-time-clock.level.json` | 48×36 | 1728 | 6 | all | 5 | 58 | %58 | Hard |
| 18 | **Overhead Crane** | `level-3106-fac-overhead-crane.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 68 | %54 | Hard |
| 19 | **Crucible** | `level-3107-fac-crucible.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 69 | %54 | Hard |
| 20 | **Storage Tank** | `level-3108-fac-storage-tank.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %50 | Hard |
| 21 | **Shipping Container** | `level-3109-fac-shipping-container.level.json` | 48×48 | 2304 | 6 | all | 5 | 62 | %46 | Hard |
| 22 | **Loading Dock** | `level-3110-fac-loading-dock.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %42 | Expert |
| 23 | **Sewing Machine** | `level-3111-fac-sewing-machine.level.json` | 48×36 | 1728 | 6 | all | 5 | 61 | %38 | Expert |
| 24 | **Pipe Valve** | `level-3112-fac-pipe-valve.level.json` | 48×48 | 2304 | 6 | all | 5 | 77 | %33 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Marshalling Wands** | `level-3113-apt-marshalling-wands.level.json` | 48×48 | 2304 | 4 | all | 5 | 69 | %100 | Easy |
| 2 | **Runway** | `level-3114-apt-runway.level.json` | 48×36 | 1728 | 5 | all | 5 | 69 | %100 | Easy |
| 3 | **Neck Pillow** | `level-3115-apt-neck-pillow.level.json` | 48×48 | 2304 | 4 | all | 5 | 61 | %96 | Easy |
| 4 | **Luggage Tag** | `level-3116-apt-luggage-tag.level.json` | 48×48 | 2304 | 4 | all | 5 | 67 | %96 | Easy |
| 5 | **Boarding Pass** | `level-3117-apt-boarding-pass.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %92 | Easy |
| 6 | **Passport** | `level-3118-apt-passport.level.json` | 48×48 | 2304 | 5 | all | 5 | 72 | %88 | Medium |
| 7 | **Radar Screen** | `level-3119-apt-radar-screen.level.json` | 48×36 | 1728 | 5 | all | 5 | 60 | %83 | Medium |
| 8 | **Boarding Stairs** | `level-3120-apt-boarding-stairs.level.json` | 48×36 | 1728 | 5 | all | 5 | 59 | %79 | Medium |
| 9 | **Airplane Window** | `level-3121-apt-airplane-window.level.json` | 48×48 | 2304 | 5 | all | 5 | 70 | %79 | Medium |
| 10 | **Departure Board** | `level-3122-apt-departure-board.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %75 | Medium |
| 11 | **Pushback Tug** | `level-3123-apt-pushback-tug.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %75 | Medium |
| 12 | **X-Ray Scanner** | `level-3124-apt-x-ray-scanner.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %71 | Medium |
| 13 | **Metal Detector** | `level-3125-apt-metal-detector.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %71 | Medium |
| 14 | **Jet Bridge** | `level-3126-apt-jet-bridge.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %67 | Medium |
| 15 | **Baggage Tractor** | `level-3127-apt-baggage-tractor.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 69 | %67 | Medium |
| 16 | **Luggage Trolley** | `level-3128-apt-luggage-trolley.level.json` | 48×48 | 2304 | 6 | all | 5 | 61 | %62 | Hard |
| 17 | **Check-in Desk** | `level-3129-apt-check-in-desk.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %54 | Hard |
| 18 | **Hangar** | `level-3130-apt-hangar.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %54 | Hard |
| 19 | **Jet Engine** | `level-3131-apt-jet-engine.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %50 | Hard |
| 20 | **Seat Belt Sign** | `level-3132-apt-seat-belt-sign.level.json` | 48×48 | 2304 | 6 | all | 5 | 77 | %46 | Hard |
| 21 | **Drinks Trolley** | `level-3133-apt-drinks-trolley.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %46 | Hard |
| 22 | **In-Flight Meal** | `level-3134-apt-inflight-meal.level.json` | 48×48 | 2304 | 6 | all | 5 | 73 | %42 | Expert |
| 23 | **Oxygen Mask** | `level-3135-apt-oxygen-mask.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %42 | Expert |
| 24 | **Life Vest** | `level-3136-apt-life-vest.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %33 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Library Card** | `level-3138-lib-library-card.level.json` | 48×48 | 2304 | 5 | all | 5 | 70 | %100 | Easy |
| 2 | **Atlas** | `level-3139-lib-atlas.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %96 | Easy |
| 3 | **Date Stamp** | `level-3140-lib-date-stamp.level.json` | 48×48 | 2304 | 5 | all | 5 | 60 | %96 | Easy |
| 4 | **Reading Chair** | `level-3141-lib-reading-chair.level.json` | 48×48 | 2304 | 5 | all | 5 | 61 | %92 | Easy |
| 5 | **Study Carrel** | `level-3142-lib-study-carrel.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %88 | Medium |
| 6 | **Quiet Sign** | `level-3143-lib-quiet-sign.level.json` | 48×36 | 1728 | 5 | all | 5 | 62 | %88 | Medium |
| 7 | **Bookworm** | `level-3144-lib-bookworm.level.json` | 48×48 | 2304 | 5 | all | 5 | 70 | %83 | Medium |
| 8 | **Bean Bag** | `level-3145-lib-bean-bag.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %79 | Medium |
| 9 | **Card Catalog** | `level-3146-lib-card-catalog.level.json` | 48×36 | 1728 | 5 | all | 5 | 58 | %79 | Medium |
| 10 | **Bookshelf** | `level-3147-lib-bookshelf.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %75 | Medium |
| 11 | **Bookends** | `level-3148-lib-bookends.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %71 | Medium |
| 12 | **Book Drop** | `level-3149-lib-book-drop.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %71 | Medium |
| 13 | **Quill and Inkwell** | `level-3150-lib-quill-and-inkwell.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %67 | Medium |
| 14 | **Book Cart** | `level-3151-lib-book-cart.level.json` | 48×36 | 1728 | 6 | all | 5 | 60 | %62 | Hard |
| 15 | **Dictionary** | `level-3152-lib-dictionary.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %62 | Hard |
| 16 | **Comic Book** | `level-3153-lib-comic-book.level.json` | 48×48 | 2304 | 6 | all | 5 | 74 | %58 | Hard |
| 17 | **Circulation Desk** | `level-3154-lib-circulation-desk.level.json` | 48×36 | 1728 | 6 | all | 5 | 71 | %54 | Hard |
| 18 | **Barcode Scanner** | `level-3155-lib-barcode-scanner.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %54 | Hard |
| 19 | **Magazine Rack** | `level-3156-lib-magazine-rack.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %50 | Hard |
| 20 | **Microfilm Reader** | `level-3157-lib-microfilm-reader.level.json` | 48×48 | 2304 | 6 | all | 5 | 61 | %46 | Hard |
| 21 | **Pop-Up Book** | `level-3158-lib-pop-up-book.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %42 | Expert |
| 22 | **Rare Book** | `level-3159-lib-rare-book.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %42 | Expert |
| 23 | **Illuminated Manuscript** | `level-3160-lib-illuminated-manuscript.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %38 | Expert |
| 24 | **Self-Checkout** | `level-3161-lib-self-checkout.level.json` | 48×48 | 2304 | 6 | all | 5 | 61 | %33 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Cuneiform Tablet** | `level-3162-mus-cuneiform-tablet.level.json` | 48×48 | 2304 | 4 | all | 5 | 70 | %100 | Easy |
| 2 | **Armillary Sphere** | `level-3163-mus-armillary-sphere.level.json` | 48×36 | 1728 | 4 | all | 5 | 68 | %96 | Easy |
| 3 | **Velvet Rope** | `level-3164-mus-velvet-rope.level.json` | 48×36 | 1728 | 5 | all | 5 | 64 | %96 | Easy |
| 4 | **Suit of Armor** | `level-3165-mus-suit-of-armor.level.json` | 48×36 | 1728 | 5 | all | 5 | 66 | %92 | Easy |
| 5 | **Sarcophagus** | `level-3166-mus-sarcophagus.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %92 | Easy |
| 6 | **Audio Guide** | `level-3167-mus-audio-guide.level.json` | 48×48 | 2304 | 5 | all | 5 | 72 | %88 | Medium |
| 7 | **Hanging Mobile** | `level-3168-mus-hanging-mobile.level.json` | 48×36 | 1728 | 5 | all | 5 | 69 | %88 | Medium |
| 8 | **Tapestry** | `level-3169-mus-tapestry.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %83 | Medium |
| 9 | **Cave Painting** | `level-3170-mus-cave-painting.level.json` | 48×48 | 2304 | 5 | all | 5 | 65 | %79 | Medium |
| 10 | **Ionic Column** | `level-3171-mus-ionic-column.level.json` | 48×36 | 1728 | 5 | all | 5 | 66 | %75 | Medium |
| 11 | **Scarab Amulet** | `level-3172-mus-scarab-amulet.level.json` | 48×48 | 2304 | 5 | all | 5 | 66 | %71 | Medium |
| 12 | **Hieroglyphs** | `level-3173-mus-hieroglyphs.level.json` | 48×48 | 2304 | 5 | all | 5 | 71 | %71 | Medium |
| 13 | **Trilobite** | `level-3174-mus-trilobite.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %67 | Medium |
| 14 | **Astrolabe** | `level-3175-mus-astrolabe.level.json` | 48×36 | 1728 | 5 | all | 5 | 61 | %62 | Hard |
| 15 | **Foucault Pendulum** | `level-3176-mus-foucault-pendulum.level.json` | 48×36 | 1728 | 6 | all | 5 | 71 | %62 | Hard |
| 16 | **Spinning Wheel** | `level-3177-mus-spinning-wheel.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %58 | Hard |
| 17 | **Mosaic** | `level-3178-mus-mosaic.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %58 | Hard |
| 18 | **Meteorite** | `level-3179-mus-meteorite.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %54 | Hard |
| 19 | **Insect Collection** | `level-3180-mus-insect-collection.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %54 | Hard |
| 20 | **Weaving Loom** | `level-3181-mus-weaving-loom.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %46 | Hard |
| 21 | **Sextant** | `level-3182-mus-sextant.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %46 | Hard |
| 22 | **Tesla Coil** | `level-3183-mus-tesla-coil.level.json` | 48×36 | 1728 | 6 | all | 5 | 74 | %42 | Expert |
| 23 | **Gallery Bench** | `level-3184-mus-gallery-bench.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 70 | %38 | Expert |
| 24 | **Gramophone** | `level-3185-mus-gramophone.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %29 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Room Number** | `level-3186-htl-room-number.level.json` | 48×36 | 1728 | 4 | all | 5 | 67 | %100 | Easy |
| 2 | **Revolving Door** | `level-3187-htl-revolving-door.level.json` | 48×36 | 1728 | 5 | all | 5 | 68 | %96 | Easy |
| 3 | **Bathrobe** | `level-3188-htl-bathrobe.level.json` | 48×36 | 1728 | 5 | all | 5 | 62 | %96 | Easy |
| 4 | **Slippers** | `level-3189-htl-slippers.level.json` | 48×48 | 2304 | 5 | all | 5 | 61 | %92 | Easy |
| 5 | **Rolled Towels** | `level-3190-htl-rolled-towels.level.json` | 48×36 | 1728 | 5 | all | 5 | 66 | %88 | Medium |
| 6 | **Sun Lounger** | `level-3191-htl-sun-lounger.level.json` | 48×48 | 2304 | 6 | sides | 5 | 63 | %88 | Medium |
| 7 | **Pillow Mint** | `level-3192-htl-pillow-mint.level.json` | 48×48 | 2304 | 5 | all | 5 | 65 | %83 | Medium |
| 8 | **Room Service Tray** | `level-3193-htl-room-service-tray.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %83 | Medium |
| 9 | **Hair Dryer** | `level-3194-htl-hair-dryer.level.json` | 48×36 | 1728 | 5 | all | 5 | 70 | %79 | Medium |
| 10 | **Ironing Board** | `level-3195-htl-ironing-board.level.json` | 48×36 | 1728 | 5 | all | 5 | 70 | %79 | Medium |
| 11 | **Chandelier** | `level-3196-htl-chandelier.level.json` | 48×36 | 1728 | 5 | all | 5 | 72 | %75 | Medium |
| 12 | **Clothes Hanger** | `level-3197-htl-clothes-hanger.level.json` | 48×36 | 1728 | 5 | all | 5 | 72 | %71 | Medium |
| 13 | **Hot Tub** | `level-3198-htl-hot-tub.level.json` | 48×36 | 1728 | 5 | all | 5 | 64 | %71 | Medium |
| 14 | **Key Card Lock** | `level-3199-htl-key-card-lock.level.json` | 48×36 | 1728 | 6 | all | 5 | 71 | %67 | Medium |
| 15 | **Do Not Disturb Sign** | `level-3200-htl-do-not-disturb-sign.level.json` | 48×36 | 1728 | 6 | all | 5 | 74 | %62 | Hard |
| 16 | **Key Rack** | `level-3201-htl-key-rack.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %62 | Hard |
| 17 | **Minibar** | `level-3202-htl-minibar.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %58 | Hard |
| 18 | **Toiletries** | `level-3203-htl-toiletries.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %54 | Hard |
| 19 | **Ice Bucket** | `level-3204-htl-ice-bucket.level.json` | 48×36 | 1728 | 6 | all | 5 | 60 | %54 | Hard |
| 20 | **Room Safe** | `level-3205-htl-room-safe.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %50 | Hard |
| 21 | **Luggage Rack** | `level-3206-htl-luggage-rack.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %46 | Hard |
| 22 | **Nightstand** | `level-3207-htl-nightstand.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %42 | Expert |
| 23 | **Chafing Dish** | `level-3208-htl-chafing-dish.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %38 | Expert |
| 24 | **Trouser Press** | `level-3209-htl-trouser-press.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %33 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Crossword** | `level-3210-pzl-crossword.level.json` | 48×36 | 1728 | 4 | all | 5 | 63 | %100 | Easy |
| 2 | **Nonogram** | `level-3211-pzl-nonogram.level.json` | 48×36 | 1728 | 4 | all | 5 | 62 | %96 | Easy |
| 3 | **Matchstick Puzzle** | `level-3212-pzl-matchstick-puzzle.level.json` | 48×48 | 2304 | 4 | all | 5 | 67 | %96 | Easy |
| 4 | **Coin Triangle** | `level-3213-pzl-coin-triangle.level.json` | 48×48 | 2304 | 4 | all | 5 | 68 | %92 | Easy |
| 5 | **Bridges Puzzle** | `level-3214-pzl-bridges-puzzle.level.json` | 48×48 | 2304 | 4 | all | 5 | 66 | %88 | Medium |
| 6 | **Sudoku** | `level-3215-pzl-sudoku.level.json` | 48×36 | 1728 | 5 | all | 5 | 68 | %88 | Medium |
| 7 | **Maze** | `level-3216-pzl-maze.level.json` | 48×48 | 2304 | 5 | all | 5 | 70 | %83 | Medium |
| 8 | **Sliding Tile Puzzle** | `level-3217-pzl-sliding-tile-puzzle.level.json` | 48×36 | 1728 | 5 | all | 5 | 66 | %79 | Medium |
| 9 | **Pentomino** | `level-3218-pzl-pentomino.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %79 | Medium |
| 10 | **Peg Solitaire** | `level-3219-pzl-peg-solitaire.level.json` | 48×36 | 1728 | 5 | all | 5 | 63 | %75 | Medium |
| 11 | **Wire Puzzle** | `level-3220-pzl-wire-puzzle.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %71 | Medium |
| 12 | **Burr Puzzle** | `level-3221-pzl-burr-puzzle.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %71 | Medium |
| 13 | **Jigsaw Box** | `level-3222-pzl-jigsaw-box.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %67 | Medium |
| 14 | **Pipe Puzzle** | `level-3223-pzl-pipe-puzzle.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %62 | Hard |
| 15 | **Secret Box** | `level-3224-pzl-secret-box.level.json` | 48×36 | 1728 | 5 | all | 5 | 64 | %62 | Hard |
| 16 | **Riddle Scroll** | `level-3225-pzl-riddle-scroll.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %58 | Hard |
| 17 | **Knight's Tour** | `level-3226-pzl-knights-tour.level.json` | 48×48 | 2304 | 5 | all | 5 | 69 | %54 | Hard |
| 18 | **Tangram** | `level-3227-pzl-tangram.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %54 | Hard |
| 19 | **Tower of Hanoi** | `level-3228-pzl-tower-of-hanoi.level.json` | 48×48 | 2304 | 6 | all | 5 | 74 | %50 | Hard |
| 20 | **Word Search** | `level-3229-pzl-word-search.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %46 | Hard |
| 21 | **Connect the Dots** | `level-3230-pzl-connect-the-dots.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %42 | Expert |
| 22 | **Spot the Difference** | `level-3231-pzl-spot-the-difference.level.json` | 48×48 | 2304 | 6 | all | 5 | 62 | %42 | Expert |
| 23 | **Water Sort Puzzle** | `level-3232-pzl-water-sort-puzzle.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %38 | Expert |
| 24 | **Number Pyramid** | `level-3233-pzl-number-pyramid.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %33 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Hydra** | `level-3234-myt-hydra.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %100 | Easy |
| 2 | **Basilisk** | `level-3235-myt-basilisk.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %100 | Easy |
| 3 | **Pegasus** | `level-3236-myt-pegasus.level.json` | 48×48 | 2304 | 5 | all | 5 | 59 | %96 | Easy |
| 4 | **Centaur** | `level-3237-myt-centaur.level.json` | 48×36 | 1728 | 5 | all | 5 | 69 | %96 | Easy |
| 5 | **Cerberus** | `level-3238-myt-cerberus.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %92 | Easy |
| 6 | **Yeti** | `level-3239-myt-yeti.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %92 | Easy |
| 7 | **Kitsune** | `level-3240-myt-kitsune.level.json` | 48×36 | 1728 | 5 | all | 5 | 58 | %88 | Medium |
| 8 | **Kraken** | `level-3241-myt-kraken.level.json` | 48×48 | 2304 | 6 | all | 5 | 65 | %88 | Medium |
| 9 | **Roc** | `level-3242-myt-roc.level.json` | 48×36 | 1728 | 5 | all | 5 | 54 | %83 | Medium |
| 10 | **Golem** | `level-3243-myt-golem.level.json` | 48×36 | 1728 | 5 | all | 5 | 68 | %83 | Medium |
| 11 | **Griffin** | `level-3244-myt-griffin.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %79 | Medium |
| 12 | **Minotaur** | `level-3245-myt-minotaur.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %79 | Medium |
| 13 | **Sea Serpent** | `level-3246-myt-sea-serpent.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %75 | Medium |
| 14 | **Cyclops** | `level-3247-myt-cyclops.level.json` | 48×36 | 1728 | 6 | all | 5 | 58 | %71 | Medium |
| 15 | **Medusa** | `level-3248-myt-medusa.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %67 | Medium |
| 16 | **Sphinx** | `level-3249-myt-sphinx.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %62 | Hard |
| 17 | **Chimera** | `level-3250-myt-chimera.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %62 | Hard |
| 18 | **Harpy** | `level-3251-myt-harpy.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %54 | Hard |
| 19 | **Shahmaran** | `level-3252-myt-shahmaran.level.json` | 48×36 | 1728 | 6 | all | 5 | 58 | %50 | Hard |
| 20 | **Qilin** | `level-3253-myt-qilin.level.json` | 48×36 | 1728 | 6 | all | 5 | 71 | %46 | Hard |
| 21 | **Baku** | `level-3254-myt-baku.level.json` | 48×48 | 2304 | 6 | all | 5 | 73 | %42 | Expert |
| 22 | **Kappa** | `level-3255-myt-kappa.level.json` | 48×36 | 1728 | 6 | all | 5 | 72 | %38 | Expert |
| 23 | **Satyr** | `level-3256-myt-satyr.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %38 | Expert |
| 24 | **Werewolf** | `level-3257-myt-werewolf.level.json` | 48×36 | 1728 | 6 | all | 5 | 60 | %33 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Lava Crab** | `level-3258-elm-lava-crab.level.json` | 48×48 | 2304 | 5 | all | 5 | 70 | %100 | Easy |
| 2 | **Wave Ray** | `level-3259-elm-wave-ray.level.json` | 48×36 | 1728 | 5 | all | 5 | 57 | %96 | Easy |
| 3 | **Cloud Whale** | `level-3260-elm-cloud-whale.level.json` | 48×36 | 1728 | 5 | all | 5 | 58 | %96 | Easy |
| 4 | **Spark Orb** | `level-3261-elm-spark-orb.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %92 | Easy |
| 5 | **Lightning Lizard** | `level-3262-elm-lightning-lizard.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %88 | Medium |
| 6 | **Snowflake Sprite** | `level-3263-elm-snowflake-sprite.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %88 | Medium |
| 7 | **Ember Imp** | `level-3264-elm-ember-imp.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %83 | Medium |
| 8 | **Flame Moth** | `level-3265-elm-flame-moth.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %79 | Medium |
| 9 | **Magma Snail** | `level-3266-elm-magma-snail.level.json` | 48×36 | 1728 | 6 | all | 5 | 56 | %79 | Medium |
| 10 | **Bubble Jelly** | `level-3267-elm-bubble-jelly.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %75 | Medium |
| 11 | **Gale Hawk** | `level-3268-elm-gale-hawk.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %75 | Medium |
| 12 | **Clam Guard** | `level-3269-elm-clam-guard.level.json` | 48×36 | 1728 | 6 | all | 5 | 59 | %71 | Medium |
| 13 | **Pebble Beetle** | `level-3270-elm-pebble-beetle.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %67 | Medium |
| 14 | **Fountain Seal** | `level-3271-elm-fountain-seal.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %62 | Hard |
| 15 | **Mud Hippo** | `level-3272-elm-mud-hippo.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %62 | Hard |
| 16 | **Crystal Hedgehog** | `level-3273-elm-crystal-hedgehog.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %58 | Hard |
| 17 | **Stone Owl** | `level-3274-elm-stone-owl.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %58 | Hard |
| 18 | **Whirlwind Spirit** | `level-3275-elm-whirlwind-spirit.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %54 | Hard |
| 19 | **Dandelion Puff** | `level-3276-elm-dandelion-puff.level.json` | 48×36 | 1728 | 6 | all | 5 | 60 | %50 | Hard |
| 20 | **Glacier Walrus** | `level-3277-elm-glacier-walrus.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %50 | Hard |
| 21 | **Volt Eel** | `level-3278-elm-volt-eel.level.json` | 48×36 | 1728 | 6 | all | 5 | 73 | %46 | Hard |
| 22 | **Zap Firefly** | `level-3279-elm-zap-firefly.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %46 | Hard |
| 23 | **Frost Yak** | `level-3280-elm-frost-yak.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %42 | Expert |
| 24 | **Icicle Bat** | `level-3281-elm-icicle-bat.level.json` | 48×36 | 1728 | 6 | all | 5 | 71 | %33 | Expert |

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

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Fuzzy Monster** | `level-3282-cmo-fuzzy-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %100 | Easy |
| 2 | **Lanky Monster** | `level-3283-cmo-lanky-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 69 | %100 | Easy |
| 3 | **Buck-Toothed Monster** | `level-3284-cmo-buck-toothed-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 64 | %96 | Easy |
| 4 | **Three-Eyed Monster** | `level-3285-cmo-three-eyed-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 65 | %96 | Easy |
| 5 | **Little Horned Monster** | `level-3286-cmo-little-horned-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 53 | %92 | Easy |
| 6 | **Striped Monster** | `level-3287-cmo-striped-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 62 | %88 | Medium |
| 7 | **Polka-Dot Monster** | `level-3288-cmo-polka-dot-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %88 | Medium |
| 8 | **Noodle-Armed Monster** | `level-3289-cmo-noodle-armed-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 63 | %83 | Medium |
| 9 | **Pom-Pom Monster** | `level-3290-cmo-pom-pom-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 71 | %79 | Medium |
| 10 | **Tiny-Winged Monster** | `level-3291-cmo-tiny-winged-monster.level.json` | 48×48 | 2304 | 5 | all | 5 | 69 | %79 | Medium |
| 11 | **Sock Monster** | `level-3292-cmo-sock-monster.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %75 | Medium |
| 12 | **Puddle Monster** | `level-3293-cmo-puddle-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 62 | %71 | Medium |
| 13 | **Grumpy Monster** | `level-3294-cmo-grumpy-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 70 | %67 | Medium |
| 14 | **Sleepy Monster** | `level-3295-cmo-sleepy-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 74 | %62 | Hard |
| 15 | **Bubblegum Monster** | `level-3296-cmo-bubblegum-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 65 | %62 | Hard |
| 16 | **Shy Monster** | `level-3297-cmo-shy-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 63 | %58 | Hard |
| 17 | **Spiky Monster** | `level-3298-cmo-spiky-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %58 | Hard |
| 18 | **Gumdrop Monster** | `level-3299-cmo-gumdrop-monster.level.json` | 48×36 | 1728 | 6 | all | 5 | 71 | %54 | Hard |
| 19 | **Antenna Monster** | `level-3300-cmo-antenna-monster.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %50 | Hard |
| 20 | **Under-the-Bed Monster** | `level-3301-cmo-under-the-bed-monster.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %46 | Hard |
| 21 | **Closet Monster** | `level-3302-cmo-closet-monster.level.json` | 48×36 | 1728 | 6 | all | 5 | 56 | %42 | Expert |
| 22 | **Heart-Hugging Monster** | `level-3303-cmo-heart-hugging-monster.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %42 | Expert |
| 23 | **Flower-Crown Monster** | `level-3304-cmo-flower-crown-monster.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %38 | Expert |
| 24 | **Patchwork Monster** | `level-3305-cmo-patchwork-monster.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %33 | Expert |

### 3.58 Neighborhood Shops: mahalle dükkânları (rafta)

Neighborhood Shops teması 24 bölüm: bir mahalle sokağının dükkânları, bakkaldan lokantaya, kolaydan uzmana
(`Tools/level-art/draw_neighborhood.py`, kaynaklar `LevelSources/neighborhood/`). Lostra sandığı dışında her resim bir
dükkân cephesi: tabelada ne satıldığını söyleyen bir resim, tente, vitrinde satılanlar, kapı ve kaldırım. Hiçbir
dükkânın adı, logosu ya da yazısı yok. Mesleklerdeki fırıncı ve terzi, emojilerdeki berber direği ve binalardaki
dükkânlarla karışmasın diye bu tema yalnızca başka temada olmayan dükkânları topluyor; bölüm adları bütün temalarda tek.

- **Tahta:** 48×48. Açık gök mavisi (`#cddff2`) altında bir dükkân; 2304 küp, 4–6 renk.
- **48×48:** Resimler 48×36 çizildi; hepsinin üst satırı (gök) ve alt satırı (kaldırım) tek renk olduğu için
  `Tools/level-art/pad_to_48x48.py` üste 6, alta 6 satır ekledi (§1.2).
- **Renkler:** Çizim betiği bir resimde birbirine 40'tan yakın (RGB) iki renk ya da 6'dan çok renk bulursa durur.
- **Bölümler:** Bakkal, lostra sandığı, manav, çiçekçi, kasap, eczane, kitapçı, oyuncakçı, bisikletçi, anahtarcı,
  gözlükçü, kırtasiye, kuaför, çay ocağı, döner büfesi, kuruyemişçi, kuru temizlemeci, zücaciye, telefoncu, nalbur,
  tuhafiye, aktar, matbaa ve lokanta.
- **Çizim:** Yalnızca basit şekillerle; dışarıdan resim ve marka kullanılmadı.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, %100'den %33'e. Toys ve Letters'taki kural geçerli: hiçbir
  bölüm öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Lostra sandığı az küplü ve kolay çıktığı
  için ikinci sırada. Dikkatli oyuncu her tepsiyi ek slotsuz kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve neighborhood`; tema oyunun temalarının sonuna
  eklenir, 2 bölümle açılır, kapağı Corner Shop.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Corner Shop** | `level-3306-nbh-corner-shop.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %100 | Easy |
| 2 | **Shoeshine Box** | `level-3307-nbh-shoeshine-box.level.json` | 48×48 | 2304 | 6 | all | 5 | 75 | %96 | Easy |
| 3 | **Greengrocer** | `level-3308-nbh-greengrocer.level.json` | 48×48 | 2304 | 6 | all | 5 | 65 | %96 | Easy |
| 4 | **Florist** | `level-3309-nbh-florist.level.json` | 48×48 | 2304 | 6 | all | 5 | 62 | %92 | Easy |
| 5 | **Butcher Shop** | `level-3310-nbh-butcher-shop.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %88 | Medium |
| 6 | **Pharmacy** | `level-3311-nbh-pharmacy.level.json` | 48×48 | 2304 | 5 | all | 5 | 73 | %88 | Medium |
| 7 | **Bookshop** | `level-3312-nbh-bookshop.level.json` | 48×48 | 2304 | 6 | all | 5 | 59 | %83 | Medium |
| 8 | **Toy Shop** | `level-3313-nbh-toy-shop.level.json` | 48×48 | 2304 | 6 | all | 5 | 63 | %83 | Medium |
| 9 | **Bike Shop** | `level-3314-nbh-bike-shop.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %79 | Medium |
| 10 | **Locksmith** | `level-3315-nbh-locksmith.level.json` | 48×48 | 2304 | 5 | all | 5 | 66 | %79 | Medium |
| 11 | **Optician** | `level-3316-nbh-optician.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %75 | Medium |
| 12 | **Stationery Shop** | `level-3317-nbh-stationery-shop.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %71 | Medium |
| 13 | **Hair Salon** | `level-3318-nbh-hair-salon.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %71 | Medium |
| 14 | **Tea House** | `level-3319-nbh-tea-house.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %67 | Medium |
| 15 | **Doner Shop** | `level-3320-nbh-doner-shop.level.json` | 48×48 | 2304 | 5 | all | 5 | 71 | %62 | Hard |
| 16 | **Nut Shop** | `level-3321-nbh-nut-shop.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %62 | Hard |
| 17 | **Dry Cleaner** | `level-3322-nbh-dry-cleaner.level.json` | 48×48 | 2304 | 5 | all | 5 | 66 | %58 | Hard |
| 18 | **Glassware Shop** | `level-3323-nbh-glassware-shop.level.json` | 48×48 | 2304 | 4 | all | 5 | 60 | %54 | Hard |
| 19 | **Phone Shop** | `level-3324-nbh-phone-shop.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %54 | Hard |
| 20 | **Hardware Store** | `level-3325-nbh-hardware-store.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %50 | Hard |
| 21 | **Haberdashery** | `level-3326-nbh-haberdashery.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %46 | Hard |
| 22 | **Herbalist** | `level-3327-nbh-herbalist.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %42 | Expert |
| 23 | **Print Shop** | `level-3328-nbh-print-shop.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %38 | Expert |
| 24 | **Diner** | `level-3329-nbh-diner.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %33 | Expert |


### 3.59 Bazaar: semt pazarı (rafta)

Bazaar teması 24 bölüm: haftalık semt pazarından görüntüler, çekirdek külahından yazma tezgâhına, kolaydan uzmana
(`Tools/level-art/draw_bazaar.py`, kaynaklar `LevelSources/bazaar/`). Pazarın eşyaları (tente, terazi ağırlıkları, pazar
arabası, file, kese kağıdı, bozuk para kutusu), tezgâhları (fidan, dantel, çömlek, yazma, tencere tava) ve anları
(pazar kurulumu, bağıran pazarcı, akşamüstü indirimi). Hiçbir tezgâhta yazı, marka ya da fiyat yok; indirim aşağı oklu
bir etiketle gösteriliyor. Emojilerdeki alışveriş arabası ve terazi ile, henüz eklenmeyen paketlerdeki balık pazarı ve
yılbaşı tezgâhıyla karışmasın diye bölüm adları bütün temalarda tek.

- **Tahta:** 48×48. Açık saman rengi (`#f4e9d3`) üzerinde bir pazar görüntüsü; 2304 küp, 4–6 renk.
- **48×48:** Resimler 48×36 çizildi; hepsinin üst ve alt satırı tek renk olduğu için `Tools/level-art/pad_to_48x48.py`
  üste 6, alta 6 satır ekledi (§1.2).
- **Renkler:** Çizim betiği bir resimde birbirine 40'tan yakın (RGB) iki renk ya da 6'dan çok renk bulursa durur.
- **Bölümler:** Çekirdek külahı, plastik tabure, meyve kasası, kese kağıdı, terazi ağırlıkları, file, maydanoz demeti,
  çay tepsisi, branda, dantel tezgâhı, çömlek tezgâhı, baharat çuvalları, tente, seyyar lamba, fidan tezgâhı, tadımlık
  dilim, pazar arabası, gözleme sacı, bozuk para kutusu, pazar kurulumu, akşamüstü indirimi, tencere tava tezgâhı,
  bağıran pazarcı ve yazma tezgâhı.
- **Çizim:** Yalnızca basit şekillerle; dışarıdan resim ve marka kullanılmadı.
- **Zorluk:** Bölümler ölçülen kazanma oranına göre sıralı, %100'den %33'e. Toys ve Letters'taki kural geçerli: hiçbir
  bölüm öncekinden kolay değil, aynı kademede en fazla iki bölüm yan yana. Az ayrıntılı resimler (külah, tabure, kasa)
  kolay uçta. Dikkatli oyuncu her tepsiyi ek slotsuz kazanıyor. Her bölümün beş zorluğu kendi aralığında.
- **Yer:** Tema rafta (§6). Oyuna almak için `unshelve bazaar`; tema oyunun temalarının sonuna eklenir, 2 bölümle
  açılır, kapağı Awning.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Seed Cone** | `level-3330-bzr-seed-cone.level.json` | 48×48 | 2304 | 4 | all | 5 | 69 | %100 | Easy |
| 2 | **Plastic Stool** | `level-3331-bzr-plastic-stool.level.json` | 48×48 | 2304 | 5 | all | 5 | 75 | %96 | Easy |
| 3 | **Produce Crate** | `level-3332-bzr-produce-crate.level.json` | 48×48 | 2304 | 5 | all | 5 | 71 | %96 | Easy |
| 4 | **Paper Bag** | `level-3333-bzr-paper-bag.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %92 | Easy |
| 5 | **Scale Weights** | `level-3334-bzr-scale-weights.level.json` | 48×48 | 2304 | 5 | all | 5 | 72 | %88 | Medium |
| 6 | **String Bag** | `level-3335-bzr-string-bag.level.json` | 48×48 | 2304 | 5 | all | 5 | 63 | %88 | Medium |
| 7 | **Parsley Bunch** | `level-3336-bzr-parsley-bunch.level.json` | 48×48 | 2304 | 5 | all | 5 | 72 | %83 | Medium |
| 8 | **Tea Tray** | `level-3337-bzr-tea-tray.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %83 | Medium |
| 9 | **Tarp** | `level-3338-bzr-tarp.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %79 | Medium |
| 10 | **Lace Stall** | `level-3339-bzr-lace-stall.level.json` | 48×48 | 2304 | 5 | all | 5 | 62 | %79 | Medium |
| 11 | **Pottery Stall** | `level-3340-bzr-pottery-stall.level.json` | 48×48 | 2304 | 5 | all | 5 | 72 | %75 | Medium |
| 12 | **Spice Sacks** | `level-3341-bzr-spice-sacks.level.json` | 48×48 | 2304 | 6 | all | 5 | 63 | %71 | Medium |
| 13 | **Awning** | `level-3342-bzr-awning.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %71 | Medium |
| 14 | **Hanging Stall Lamp** | `level-3343-bzr-hanging-stall-lamp.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %67 | Medium |
| 15 | **Sapling Stall** | `level-3344-bzr-sapling-stall.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %62 | Hard |
| 16 | **Tasting Slice** | `level-3345-bzr-tasting-slice.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %62 | Hard |
| 17 | **Shopping Trolley** | `level-3346-bzr-shopping-trolley.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %58 | Hard |
| 18 | **Gozleme Griddle** | `level-3347-bzr-gozleme-griddle.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %54 | Hard |
| 19 | **Cash Tin** | `level-3348-bzr-cash-tin.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %54 | Hard |
| 20 | **Market Setup** | `level-3349-bzr-market-setup.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %50 | Hard |
| 21 | **Closing Time Sale** | `level-3350-bzr-closing-time-sale.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %46 | Hard |
| 22 | **Cookware Stall** | `level-3351-bzr-cookware-stall.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %42 | Expert |
| 23 | **Shouting Vendor** | `level-3352-bzr-shouting-vendor.level.json` | 48×48 | 2304 | 6 | all | 5 | 61 | %38 | Expert |
| 24 | **Headscarf Stall** | `level-3353-bzr-headscarf-stall.level.json` | 48×48 | 2304 | 6 | all | 5 | 63 | %33 | Expert |

## 4. Testler

| Test | Nerede | Ne sınar |
|---|---|---|
| `StarterPackTests` (434) | EditMode + `dotnet test` | Başlangıç paketinin 15 bölümü (3 temada beşer), 0–9 rakamları, A–Z harfleri, Math temasının 12 işareti, Geometry temasının 12 şekli, Elements temasının 118 elementi ve Planets temasının 11 gök cismi (Elements: atom sırasıyla, 40×40, 3 renk, hiçbiri öncekinden kolay değil; Math: artıdan türeve, 40×40 kara tahta; Geometry: daireden piramide, 40×40 blueprint, 5 renk; ikisi de 1600 küp; Numbers ve Letters temaları tam olarak 0…9 ve A…Z, cube-hunt'ın 32×40 tasarımı, koyu zemin, alt kenar; harflerde zorluk hiç düşmüyor, en fazla iki komşu aynı kademede), her biri kendi dosyasında ve kendi temasında. **Editör yolu:** her bölüm resminden ve ayarlarından bayt bayt aynı çıkıyor (sabit tepsi); Texture2D sırasıyla da aynı ızgara; her hücre resmin tam rengi. **Izgara doğrulaması:** okuyucu hata ve uyarı vermiyor; her hücre boş ya da paletten; kullanılmayan renk yok; tepsi her renkten tahtadaki küp kadar kamyon taşıyor; kasa kimlikleri tek. **Çözülebilirlik:** `solveGreedy` kazanıyor ve dosyadaki sonuç oyunun sonucuyla aynı. **Örnek oynanış:** oyunun oturumu (yollar, kamyonlar, yükleme, 1× ve 3× hız) dikkatli oyuncuyla ek slot kullanmadan kazanılıyor, her kasaya bir kez dokunuluyor. Zorluk her temada artıyor; eski bölümler temalarında ve sıralarında. Önizlemeler güncel (piksel piksel). PNG okuyucu/yazıcı; bozuk paket dosyası reddediliyor |
| `StarterPackSceneTests` (5) | **PlayMode** | Her temadan bir bölüm (Fox, Sunflower, Race Car, Letter G, Number 7) oyun sahnesinde başlangıç ekranından "Picture complete!"e kadar oynanıyor. Başlık tema içindeki sırası, tahta bölümün boyutunda ve temanın renginde. Bütün küpler toplanıyor, bütün kamyonlar dönüyor, ek slot gerekmiyor |
| `ThemeMenuSceneTests`, `ProgressSceneTests`, `GameFlowSceneTests`, `ThemeTests`, `LevelRepositoryTests` (değişti) | PlayMode / EditMode | Yeni tema sıraları ("1/8 · Fish", "2/12 · Leaf", "26/26 · Letter Z"). Letters'ın son bölümü Letter Z sahnede baştan sona oynanıyor. `AThemesLevelsScrollWhenTheyDoNotFit`: Letters'ın 26 karosu başlığın altında kayıyor, Z kaydırılınca görünüyor ve gerçek dokunuşu alıyor; sığan tema (Animals) kaymıyor |

**Dikkatli oyuncu (`CarefulPlayer`):** Bir kasaya yalnızca taşıdığı bütün küplere şu an ulaşılabiliyorsa dokunuyor.
Hesaba, aynı renkten yuvadaki kasaların hâlâ alacakları da katılıyor. Hiçbir şey hareket etmiyorsa ve hiçbir kasa
yükleyemiyorsa `solveGreedy`'nin zorunlu seçimini yapıyor. Ek slot kullanmıyor.

3353 bölümün hepsini kazanıyor (testler oyundaki 147'sini sınıyor). Sahnenin gösteri modundaki `AutoPlayer` bazı bölümlerde ek slot kullanıyor; Rocket'ı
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

Geliştirme sırasında oyun altı temayla çalışıyor: **Animals, Nature, Cars, Letters, Fruits, Food** (146 bölüm; emekli Strawberry ile 147 bölüm ve 735 zorluk dosyası).
**Numbers, Math, Geometry, Elements, Planets, Traffic Signs, Construction, Sea Life, Space, Vegetables, Amusement Park, Boats, Aircraft, Land Vehicles, Instruments, Sports, New Year, Halloween, Zoo, Sky, Robots, Dinosaurs, Weather, Continents, Clocks, Professions, Energy, Buildings, Retro, Spacecraft, Emojis, Architecture, Toys, Communication, Computers, Kitchenware, Garden Tools, Flowers, Plants, Gifts, Cells, Organs, Hospital, School, University, Factory, Airport, Library, Museum, Hotel, Puzzles, Mythical Creatures, Element Monsters, Cute Monsters, Neighborhood Shops ve Bazaar** (3206 bölüm, 16030 zorluk dosyası) rafta, `LevelShelf/`:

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

