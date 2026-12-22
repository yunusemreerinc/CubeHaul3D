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
- **active-theme-expansion eklemesi:** `LevelsToBeAdded/active-theme-expansion-2`, `-3` ve `-4`'ün paketleri, 1780
  bölüm: 58 temaya 30'ar bölüm (Cute Monsters, Element Monsters ve Puzzles'a 20'şer; `-3`'te bu üçünün paketi yok) ve
  Numbers'a Roma rakamlarıyla 1–100. Oyundaki beş temaya 150, rafa 1630 bölüm. Her biri temasında eskilerin arasına
  zorluğuna göre yerleşti (§3'teki tablolar ve her bölümün "active-theme-expansion eklemesi" maddesi). 34 bölümlük
  temalar artık 64 (üçü 54), Traffic Signs 137, Numbers 200, Emojis 1683 bölüm. Eklenenlerin çoğu Easy.
- **Bu iki eklemenin klasörleri silindi:** `LevelsToBeAdded/`'daki 57 tema klasörü ve `active-theme-expansion-2/3/4`
  artık depoda yok; bu belgedeki ve testlerdeki yollar bölümlerin nereden geldiğini anlatıyor. Kaynak resimler ve
  `pack.json` girdileri `LevelSources/`'ta; klasörlerin son hâli git geçmişinde (`b893efdc4`). Henüz eklenmeyen
  `active-theme-expansion-5` duruyor.

Toplam 5655 bölüm var: oyunda 347'si (346'sı Animals, Nature, Cars, Letters, Fruits ve Food'da oynanıyor; cube-hunt'ın 29×29 Strawberry'si emekli, §3.11.1), rafta 5308'i (§6). cube-hunt'ın 10 bölümü değişmedi; yayın kilidi bunu denetliyor. Küçük kalan 17 bölüm (başlangıç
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
- **active-theme-expansion eklemesi:** Roma rakamlarıyla 1'den 100'e 100 bölüm daha (`number-roman-001` …
  `number-roman-100`, adları "Roman I (1)" … "Roman C (100)"), `LevelsToBeAdded/active-theme-expansion-3/numbers/`
  paketinden: harfler 25 ya da 31 küp yüksekliğinde, genişlik rakamın uzunluğuyla 30–57 küp, 5 renk, yalnızca alt kenar;
  hepsi Easy (%96–%92). Eskilerin arasına zorluklarına göre yerleştirildi: 0–9'dan sonra 97'si sırayla, XIX, XXXVII ve
  LXXXV (%92) Number 15'ten sonra. 0–99 kendi aralarındaki sırada ve dosyaları değişmedi; Number 99 temayı kapatıyor.
  Tema artık 200 bölüm.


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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Aardvark, Winter Stoat, Spectacled Bear, Indian Peafowl, Striped
  Skunk, Long-Tailed Chinchilla, Scarlet Ibis, Sun Moth, Millipede, Leaf-Tailed Gecko, White-Tufted Marmoset,
  Long-Legged Jerboa, Star-Nosed Mole, Tasmanian Devil Chest Stripe, Kakapo Face Disc, Flying Fox Wing Cape,
  Long-Eared Desert Hedgehog, Long-Billed Kiwi, Blue-Footed Booby Dance, Leaf Insect Wing Veins, Honey Badger with a
  Silver Mantle, Numbat with Tapering Stripes, Gharial's Long Snout and Tip, Secretary Bird's Quill Crest, Giant
  Anteater with a Sweeping Tail, Dik-Dik with a Pointed Nose, White-Spotted Quoll, Dormouse with a Bushy Tail, Flying
  Dragon Lizard's Fan, Common Adder's Dorsal Zigzag), `LevelsToBeAdded/`'daki `active-theme-expansion-2/animals/`,
  `active-theme-expansion-3/animals/` ve `active-theme-expansion-4/animals/` paketlerinden; dosyaları raftakilerden
  sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%92); eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 64 bölüm. Paketteki adı Peacock, raftaki Emojis'in
  Peacock'uyla çakıştığından (her bölümün adı tek) Indian Peafowl oldu.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | Fish | `level-11-fish.level.json` | 44×32 | 1408 | 9 | all | 5 | 70 | %100 | Easy |
| 2 | **Chick** | `level-20-chick.level.json` | 40×36 | 1440 | 9 | all | 5 | 63 | %100 | Easy |
| 3 | **Firefly** | `level-3306-animal-firefly.level.json` | 32×26 | 309 | 3 | all | 5 | 28 | %100 | Easy |
| 4 | **Praying Mantis** | `level-3308-animal-praying-mantis.level.json` | 44×36 | 1584 | 6 | all | 5 | 70 | %100 | Easy |
| 5 | **Flying Squirrel** | `level-3310-animal-flying-squirrel.level.json` | 44×36 | 1584 | 8 | all | 5 | 72 | %100 | Easy |
| 6 | **Wombat** | `level-3311-animal-wombat.level.json` | 44×36 | 1584 | 8 | all | 5 | 68 | %100 | Easy |
| 7 | **Echidna** | `level-3313-animal-echidna.level.json` | 44×36 | 1584 | 7 | all | 5 | 68 | %100 | Easy |
| 8 | **Winter Stoat** | `level-3877-animal-winter-stoat.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %100 | Easy |
| 9 | **Star-Nosed Mole** | `level-3888-an3-star-nosed-mole.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %100 | Easy |
| 10 | **Tasmanian Devil Chest Stripe** | `level-3889-an3-tasmanian-devil-chest-stripe.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %100 | Easy |
| 11 | **Blue-Footed Booby Dance** | `level-3894-an3-blue-footed-booby.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %100 | Easy |
| 12 | **Numbat with Tapering Stripes** | `level-3897-an4-numbat-tapered-stripes.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %100 | Easy |
| 13 | **Secretary Bird's Quill Crest** | `level-3899-an4-secretary-bird-quills.level.json` | 48×36 | 1728 | 9 | all | 5 | 75 | %100 | Easy |
| 14 | **Armadillo** | `level-2503-animal-armadillo.level.json` | 44×36 | 1584 | 6 | all | 5 | 64 | %96 | Easy |
| 15 | **Corgi** | `level-2504-animal-corgi.level.json` | 44×36 | 1584 | 7 | all | 5 | 65 | %96 | Easy |
| 16 | **Dragonfly** | `level-3307-animal-dragonfly.level.json` | 44×36 | 1584 | 8 | all | 5 | 66 | %96 | Easy |
| 17 | **Stag Beetle** | `level-3309-animal-stag-beetle.level.json` | 44×36 | 1584 | 7 | all | 5 | 67 | %96 | Easy |
| 18 | **Sugar Glider** | `level-3312-animal-sugar-glider.level.json` | 44×36 | 1584 | 8 | all | 5 | 63 | %96 | Easy |
| 19 | **Kingfisher** | `level-3314-animal-kingfisher.level.json` | 44×36 | 1584 | 10 | all | 5 | 61 | %96 | Easy |
| 20 | **Shoebill** | `level-3315-animal-shoebill.level.json` | 44×36 | 1584 | 9 | all | 5 | 61 | %96 | Easy |
| 21 | **Aardvark** | `level-3876-animal-aardvark.level.json` | 48×36 | 1728 | 11 | all | 5 | 61 | %96 | Easy |
| 22 | **Spectacled Bear** | `level-3878-animal-spectacled-bear.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 23 | **Indian Peafowl** | `level-3879-animal-peacock.level.json` | 48×36 | 1728 | 13 | all | 5 | 68 | %96 | Easy |
| 24 | **Striped Skunk** | `level-3880-animal-striped-skunk.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 25 | **Long-Tailed Chinchilla** | `level-3881-animal-long-tailed-chinchilla.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 26 | **Scarlet Ibis** | `level-3882-animal-scarlet-ibis.level.json` | 48×36 | 1728 | 12 | all | 5 | 74 | %96 | Easy |
| 27 | **Millipede** | `level-3884-animal-millipede.level.json` | 48×36 | 1728 | 14 | all | 5 | 66 | %96 | Easy |
| 28 | **Leaf-Tailed Gecko** | `level-3885-animal-leaf-tailed-gecko.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 29 | **White-Tufted Marmoset** | `level-3886-an3-marmoset-ear-tufts.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 30 | **Long-Legged Jerboa** | `level-3887-an3-jerboa-leap.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 31 | **Kakapo Face Disc** | `level-3890-an3-kakapo-face-disc.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 32 | **Flying Fox Wing Cape** | `level-3891-an3-flying-fox-wing-cape.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 33 | **Long-Billed Kiwi** | `level-3893-an3-kiwi-long-bill.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %96 | Easy |
| 34 | **Leaf Insect Wing Veins** | `level-3895-an3-leaf-insect-veins.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %96 | Easy |
| 35 | **Honey Badger with a Silver Mantle** | `level-3896-an4-honey-badger-silver-mantle.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 36 | **Gharial's Long Snout and Tip** | `level-3898-an4-gharial-snout-bulb.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 37 | **Giant Anteater with a Sweeping Tail** | `level-3900-an4-giant-anteater-sweep-tail.level.json` | 48×36 | 1728 | 8 | all | 5 | 59 | %96 | Easy |
| 38 | **Dik-Dik with a Pointed Nose** | `level-3901-an4-dik-dik-pointed-nose.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 39 | **White-Spotted Quoll** | `level-3902-an4-spotted-quoll.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %96 | Easy |
| 40 | **Dormouse with a Bushy Tail** | `level-3903-an4-dormouse-branch-tail.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 41 | **Flying Dragon Lizard's Fan** | `level-3904-an4-draco-fanned-patagium.level.json` | 48×36 | 1728 | 9 | all | 5 | 58 | %96 | Easy |
| 42 | **Common Adder's Dorsal Zigzag** | `level-3905-an4-viper-dorsal-zigzag.level.json` | 48×36 | 1728 | 7 | all | 5 | 58 | %96 | Easy |
| 43 | **Frog** | `level-21-frog.level.json` | 44×34 | 1496 | 8 | all | 4 | 55 | %92 | Easy |
| 44 | **Axolotl** | `level-2505-animal-axolotl.level.json` | 44×36 | 1584 | 6 | all | 5 | 62 | %92 | Easy |
| 45 | **Sun Moth** | `level-3883-animal-sun-moth.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %92 | Easy |
| 46 | **Long-Eared Desert Hedgehog** | `level-3892-an3-long-eared-hedgehog.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %92 | Easy |
| 47 | **Meerkat** | `level-2506-animal-meerkat.level.json` | 44×36 | 1584 | 7 | all | 5 | 71 | %88 | Medium |
| 48 | **Chameleon** | `level-2507-animal-chameleon.level.json` | 44×36 | 1584 | 7 | all | 5 | 70 | %88 | Medium |
| 49 | **Platypus** | `level-2508-animal-platypus.level.json` | 44×36 | 1584 | 7 | all | 5 | 64 | %83 | Medium |
| 50 | **Pelican** | `level-2509-animal-pelican.level.json` | 44×36 | 1584 | 9 | all | 5 | 64 | %83 | Medium |
| 51 | **Puffin** | `level-2510-animal-puffin.level.json` | 44×36 | 1584 | 8 | all | 5 | 65 | %79 | Medium |
| 52 | **Turtle** | `level-22-turtle.level.json` | 46×32 | 1472 | 8 | sides | 5 | 64 | %75 | Medium |
| 53 | **Red Panda** | `level-2511-animal-red-panda.level.json` | 44×36 | 1584 | 6 | all | 5 | 60 | %75 | Medium |
| 54 | Rubber Duck | `level-08-rubber-duck.level.json` | 43×43 | 1849 | 6 | bottom | 5 | 60 | %71 | Medium |
| 55 | **Lemur** | `level-2512-animal-lemur.level.json` | 44×36 | 1584 | 7 | all | 5 | 64 | %71 | Medium |
| 56 | **Narwhal** | `level-2513-animal-narwhal.level.json` | 44×36 | 1584 | 8 | all | 5 | 65 | %67 | Medium |
| 57 | **Hummingbird** | `level-2514-animal-hummingbird.level.json` | 44×36 | 1584 | 8 | all | 5 | 67 | %67 | Medium |
| 58 | **Woodpecker** | `level-2515-animal-woodpecker.level.json` | 44×36 | 1584 | 8 | all | 5 | 66 | %62 | Hard |
| 59 | **Guinea Pig** | `level-2516-animal-guinea-pig.level.json` | 44×36 | 1584 | 8 | all | 5 | 66 | %62 | Hard |
| 60 | **Penguin** | `level-23-penguin.level.json` | 36×44 | 1584 | 7 | bottom | 5 | 63 | %58 | Hard |
| 61 | **Squirrel** | `level-2517-animal-squirrel.level.json` | 44×36 | 1584 | 8 | all | 5 | 67 | %54 | Hard |
| 62 | **Toucan** | `level-2518-animal-toucan.level.json` | 44×36 | 1584 | 9 | all | 5 | 66 | %50 | Hard |
| 63 | Cat | `level-05-cat.level.json` | 43×43 | 1849 | 6 | bottom | 5 | 64 | %42 | Expert |
| 64 | **Fox** | `level-24-fox.level.json` | 46×36 | 1656 | 9 | bottom | 5 | 67 | %42 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Obsidian Flow, Glacial Striations, Avalanche Debris Fan,
  Wave-Cut Platform, Limestone Pavement, Petrified Wood Section, Living Root Bridge, Subsidence Lake, Tundra Stone
  Polygons, Inclined Shale Beds, Sandstone Tafoni Cavities, Glacial Terminal Moraine Arc, Sinking Stream at a Karst
  Swallow Hole, Solifluction Terraces, Rock Glacier Tongue, Coastal Blowhole, Spring-Fed Travertine Terraces, Mossy
  Freshwater Tufa, Polygonal Dry Mud Cracks, Cliff-Foot Debris Cone, Snow Crescent Behind a Rock, Desert Varnish on
  Stone Islands, Layered Lava Tube Cutaway, Crescent Oxbow Lake, Underwater Pillow Lavas, Horseshoe Glacial Cirque,
  Striped Slot Canyon, Sandstone Cross-Bedding, Beach Sand Cusps, Raised Fossil Shore Terrace),
  `LevelsToBeAdded/`'daki `active-theme-expansion-2/nature/`, `active-theme-expansion-3/nature/` ve
  `active-theme-expansion-4/nature/` paketlerinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%92); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 64 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Leaf** | `level-25-leaf.level.json` | 36×40 | 1440 | 7 | all | 5 | 68 | %100 | Easy |
| 2 | **Geyser** | `level-2519-nature-geyser.level.json` | 44×36 | 1584 | 7 | all | 5 | 70 | %100 | Easy |
| 3 | **Basalt Columns** | `level-3317-nature-basalt-columns.level.json` | 44×36 | 1584 | 7 | all | 5 | 68 | %100 | Easy |
| 4 | **Ice Cave** | `level-3322-nature-ice-cave.level.json` | 44×36 | 1584 | 6 | all | 5 | 69 | %100 | Easy |
| 5 | **Obsidian Flow** | `level-3906-nature-obsidian-flow.level.json` | 48×36 | 1728 | 12 | all | 5 | 75 | %100 | Easy |
| 6 | **Avalanche Debris Fan** | `level-3908-nature-avalanche-fan.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %100 | Easy |
| 7 | **Living Root Bridge** | `level-3912-nature-living-root-bridge.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %100 | Easy |
| 8 | **Inclined Shale Beds** | `level-3915-nature-inclined-shale.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %100 | Easy |
| 9 | **Sinking Stream at a Karst Swallow Hole** | `level-3918-na3-sinking-stream.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %100 | Easy |
| 10 | **Solifluction Terraces** | `level-3919-na3-solifluction-terraces.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %100 | Easy |
| 11 | **Coastal Blowhole** | `level-3921-na3-coastal-blowhole.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %100 | Easy |
| 12 | **Mossy Freshwater Tufa** | `level-3923-na3-freshwater-tufa.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %100 | Easy |
| 13 | **Polygonal Dry Mud Cracks** | `level-3924-na3-polygonal-mudcracks.level.json` | 48×36 | 1728 | 5 | all | 5 | 69 | %100 | Easy |
| 14 | **Layered Lava Tube Cutaway** | `level-3928-na4-layered-lava-tube.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %100 | Easy |
| 15 | **Striped Slot Canyon** | `level-3932-na4-striped-slot-canyon.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %100 | Easy |
| 16 | **Beach Sand Cusps** | `level-3934-na4-beach-sand-cusps.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %100 | Easy |
| 17 | **Raised Fossil Shore Terrace** | `level-3935-na4-raised-fossil-shore-terrace.level.json` | 48×36 | 1728 | 13 | all | 5 | 74 | %100 | Easy |
| 18 | **Glacier** | `level-2520-nature-glacier.level.json` | 44×36 | 1584 | 5 | all | 5 | 69 | %96 | Easy |
| 19 | **Canyon** | `level-2521-nature-canyon.level.json` | 44×36 | 1584 | 7 | all | 5 | 64 | %96 | Easy |
| 20 | **Tide Pool** | `level-3316-nature-tide-pool.level.json` | 44×36 | 1584 | 7 | all | 5 | 68 | %96 | Easy |
| 21 | **Sea Arch** | `level-3318-nature-sea-arch.level.json` | 44×36 | 1584 | 7 | all | 5 | 57 | %96 | Easy |
| 22 | **Blue Hole** | `level-3319-nature-blue-hole.level.json` | 44×36 | 1584 | 7 | all | 5 | 58 | %96 | Easy |
| 23 | **Salt Flat** | `level-3320-nature-salt-flat.level.json` | 44×36 | 1584 | 7 | all | 5 | 59 | %96 | Easy |
| 24 | **Meander** | `level-3321-nature-meander.level.json` | 44×36 | 1584 | 6 | all | 5 | 66 | %96 | Easy |
| 25 | **Wind-Sculpted Dunes** | `level-3323-nature-wind-sculpted-dunes.level.json` | 44×36 | 1584 | 7 | all | 5 | 54 | %96 | Easy |
| 26 | **Coral Atoll** | `level-3324-nature-coral-atoll.level.json` | 44×36 | 1584 | 8 | all | 5 | 66 | %96 | Easy |
| 27 | **Hoodoo Spires** | `level-3325-nature-hoodoo-spires.level.json` | 44×36 | 1584 | 8 | all | 5 | 66 | %96 | Easy |
| 28 | **Glacial Striations** | `level-3907-nature-glacial-striations.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 29 | **Limestone Pavement** | `level-3910-nature-limestone-pavement.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 30 | **Petrified Wood Section** | `level-3911-nature-petrified-wood.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 31 | **Subsidence Lake** | `level-3913-nature-subsidence-lake.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 32 | **Tundra Stone Polygons** | `level-3914-nature-tundra-stone-polygons.level.json` | 48×36 | 1728 | 7 | all | 5 | 61 | %96 | Easy |
| 33 | **Glacial Terminal Moraine Arc** | `level-3917-na3-ring-moraine.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 34 | **Rock Glacier Tongue** | `level-3920-na3-rock-glacier-tongue.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 35 | **Spring-Fed Travertine Terraces** | `level-3922-na3-travertine-terraces.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 36 | **Cliff-Foot Debris Cone** | `level-3925-na3-cliff-debris-cone.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 37 | **Snow Crescent Behind a Rock** | `level-3926-na4-snow-crescent-behind-rock.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %96 | Easy |
| 38 | **Desert Varnish on Stone Islands** | `level-3927-na4-dark-desert-varnish.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %96 | Easy |
| 39 | **Crescent Oxbow Lake** | `level-3929-na4-oxbow-lake-cutoff.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %96 | Easy |
| 40 | **Underwater Pillow Lavas** | `level-3930-na4-underwater-pillow-lavas.level.json` | 48×36 | 1728 | 11 | all | 5 | 60 | %96 | Easy |
| 41 | **Horseshoe Glacial Cirque** | `level-3931-na4-glacial-cirque.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 42 | **Sandstone Cross-Bedding** | `level-3933-na4-sandstone-cross-beds.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 43 | **Waterfall** | `level-2522-nature-waterfall.level.json` | 44×36 | 1584 | 6 | all | 5 | 56 | %92 | Easy |
| 44 | **Iceberg** | `level-2523-nature-iceberg.level.json` | 44×36 | 1584 | 6 | all | 5 | 56 | %92 | Easy |
| 45 | **Wave-Cut Platform** | `level-3909-nature-wave-cut-platform.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %92 | Easy |
| 46 | **Sandstone Tafoni Cavities** | `level-3916-na3-sandstone-tafoni.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %92 | Easy |
| 47 | **Tulip** | `level-26-tulip.level.json` | 34×44 | 1496 | 8 | all | 5 | 65 | %88 | Medium |
| 48 | **Cave** | `level-2524-nature-cave.level.json` | 44×36 | 1584 | 5 | all | 5 | 57 | %88 | Medium |
| 49 | Mushroom | `level-02-mushroom.level.json` | 36×36 | 1296 | 6 | bottom | 5 | 61 | %83 | Medium |
| 50 | **Acorn** | `level-2525-nature-acorn.level.json` | 44×36 | 1584 | 7 | all | 5 | 59 | %83 | Medium |
| 51 | Cactus | `level-06-cactus.level.json` | 40×43 | 1720 | 6 | bottom | 5 | 72 | %79 | Medium |
| 52 | **Pinecone** | `level-2526-nature-pinecone.level.json` | 44×36 | 1584 | 6 | all | 5 | 58 | %79 | Medium |
| 53 | **Pine Tree** | `level-27-pine-tree.level.json` | 40×46 | 1840 | 7 | bottom | 5 | 67 | %75 | Medium |
| 54 | **Cocoon** | `level-2527-nature-cocoon.level.json` | 44×36 | 1584 | 7 | all | 5 | 67 | %71 | Medium |
| 55 | **Oasis** | `level-2528-nature-oasis.level.json` | 44×36 | 1584 | 7 | all | 5 | 66 | %71 | Medium |
| 56 | **Hot Spring** | `level-2529-nature-hot-spring.level.json` | 44×36 | 1584 | 7 | all | 5 | 65 | %67 | Medium |
| 57 | **Tree Stump** | `level-2530-nature-tree-stump.level.json` | 44×36 | 1584 | 7 | all | 5 | 67 | %62 | Hard |
| 58 | **Geode** | `level-2531-nature-geode.level.json` | 44×36 | 1584 | 7 | all | 5 | 65 | %62 | Hard |
| 59 | **Rainbow** | `level-28-rainbow.level.json` | 48×30 | 1440 | 9 | bottom | 5 | 67 | %58 | Hard |
| 60 | **Pebbles** | `level-2532-nature-pebbles.level.json` | 44×36 | 1584 | 8 | all | 5 | 71 | %58 | Hard |
| 61 | Sunset | `level-03-sunset.level.json` | 36×36 | 1296 | 6 | bottom | 5 | 49 | %54 | Hard |
| 62 | Ringed Planet | `level-04-ringed-planet.level.json` | 46×46 | 2116 | 6 | bottom | 5 | 66 | %50 | Hard |
| 63 | **Honeycomb** | `level-2533-nature-honeycomb.level.json` | 44×36 | 1584 | 8 | all | 5 | 66 | %46 | Hard |
| 64 | **Sunflower** | `level-29-sunflower.level.json` | 36×46 | 1656 | 8 | bottom | 5 | 68 | %42 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Gullwing Coupe, Fastback Coupe, Pop-Up Headlight Sports Car,
  Targa-Top Sports Car, Panoramic Roof EV Hatchback, Open-Top Beach Van, Car with Roof-Rack Skis, EV Front Trunk,
  Glass Canopy Ceremonial Car, Short-Bed Crew-Cab Pickup, Teardrop Car with Skirted Wheels, Exposed Engine Hot Rod,
  Front-Entry Cabin Car, Split Rear Window Sports Coupe, Slide-Out Camp Kitchen Car, Salt-Flat Streamliner, Vintage
  Half-Track Car, Tandem Two-Seat Car, Exoskeleton Track Car, Short-Wheelbase Car with Forward-Opening Doors, Touring
  Car with a Vertical Rear Spare, EV Cutaway with a Sliding Battery Tray, Off-Road Wagon with Split Tailgate, City EV
  with Reversible Rear Seats, Rally Car with Roof Spare-Wheel Cradle, Bidirectional Driver Cabin Concept, Open
  Barchetta with Twin Racing Screens, Low-Floor Car with Side Platform, Liftback with a Raised Rear Hatch, Test Car
  with a Roof Observation Bubble), `LevelsToBeAdded/`'daki `active-theme-expansion-2/cars/`,
  `active-theme-expansion-3/cars/` ve `active-theme-expansion-4/cars/` paketlerinden; dosyaları raftakilerden sonraki
  numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%83); eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 64 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | Car | `level-12-car.level.json` | 46×28 | 1288 | 11 | all | 5 | 71 | %100 | Easy |
| 2 | **Scooter** | `level-30-scooter.level.json` | 40×30 | 1200 | 9 | all | 5 | 63 | %100 | Easy |
| 3 | **Short-Wheelbase Car with Forward-Opening Doors** | `level-3955-ca3-short-wheelbase-forward-doors.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %100 | Easy |
| 4 | Bus | `level-13-bus.level.json` | 48×30 | 1440 | 10 | sides | 5 | 62 | %96 | Easy |
| 5 | **Dune Buggy** | `level-2534-vehicle-dune-buggy.level.json` | 48×48 | 2304 | 7 | all | 5 | 73 | %96 | Easy |
| 6 | **City Microcar** | `level-3326-vehicle-city-microcar.level.json` | 48×48 | 2304 | 9 | all | 5 | 72 | %96 | Easy |
| 7 | **Gullwing Coupe** | `level-3936-vehicle-gullwing-coupe.level.json` | 48×36 | 1728 | 13 | all | 5 | 65 | %96 | Easy |
| 8 | **Fastback Coupe** | `level-3937-vehicle-fastback-coupe.level.json` | 48×36 | 1728 | 14 | all | 5 | 66 | %96 | Easy |
| 9 | **Pop-Up Headlight Sports Car** | `level-3938-vehicle-popup-headlight-sportscar.level.json` | 48×36 | 1728 | 12 | all | 5 | 74 | %96 | Easy |
| 10 | **Targa-Top Sports Car** | `level-3939-vehicle-targa-sportscar.level.json` | 48×36 | 1728 | 14 | all | 5 | 67 | %96 | Easy |
| 11 | **Panoramic Roof EV Hatchback** | `level-3940-vehicle-glass-roof-ev-hatchback.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 12 | **Open-Top Beach Van** | `level-3941-vehicle-open-top-beach-van.level.json` | 48×36 | 1728 | 14 | all | 5 | 70 | %96 | Easy |
| 13 | **Car with Roof-Rack Skis** | `level-3942-vehicle-ski-roof-car.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 14 | **Teardrop Car with Skirted Wheels** | `level-3946-ca3-teardrop-fender-car.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 15 | **Exposed Engine Hot Rod** | `level-3947-ca3-exposed-engine-hot-rod.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 16 | **Front-Entry Cabin Car** | `level-3948-ca3-front-entry-cabin-car.level.json` | 48×36 | 1728 | 12 | all | 5 | 64 | %96 | Easy |
| 17 | **Split Rear Window Sports Coupe** | `level-3949-ca3-split-rear-window-coupe.level.json` | 48×36 | 1728 | 13 | all | 5 | 71 | %96 | Easy |
| 18 | **Slide-Out Camp Kitchen Car** | `level-3950-ca3-camp-kitchen-car.level.json` | 48×36 | 1728 | 13 | all | 5 | 66 | %96 | Easy |
| 19 | **Salt-Flat Streamliner** | `level-3951-ca3-salt-flat-streamliner.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 20 | **Vintage Half-Track Car** | `level-3952-ca3-vintage-half-track.level.json` | 48×36 | 1728 | 14 | all | 5 | 68 | %96 | Easy |
| 21 | **Tandem Two-Seat Car** | `level-3953-ca3-tandem-two-seat-car.level.json` | 48×36 | 1728 | 14 | all | 5 | 72 | %96 | Easy |
| 22 | **Exoskeleton Track Car** | `level-3954-ca3-exoskeleton-track-car.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 23 | **EV Cutaway with a Sliding Battery Tray** | `level-3957-ca4-sliding-ev-battery-tray.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 24 | **Off-Road Wagon with Split Tailgate** | `level-3958-ca4-split-tailgate-wagon.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 25 | **City EV with Reversible Rear Seats** | `level-3959-ca4-reversible-ev-rear-seats.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %96 | Easy |
| 26 | **Rally Car with Roof Spare-Wheel Cradle** | `level-3960-ca4-rally-roof-spare-cradle.level.json` | 48×36 | 1728 | 13 | all | 5 | 70 | %96 | Easy |
| 27 | **Bidirectional Driver Cabin Concept** | `level-3961-ca4-two-way-driver-cabin.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 28 | **Open Barchetta with Twin Racing Screens** | `level-3962-ca4-barchetta-twin-racing-screens.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %96 | Easy |
| 29 | **Low-Floor Car with Side Platform** | `level-3963-ca4-low-floor-access-platform.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %96 | Easy |
| 30 | **Liftback with a Raised Rear Hatch** | `level-3964-ca4-raised-liftback-hatch.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 31 | **Taxi** | `level-31-taxi.level.json` | 44×28 | 1232 | 8 | all | 5 | 57 | %92 | Easy |
| 32 | **Snowmobile** | `level-2535-vehicle-snowmobile.level.json` | 48×48 | 2304 | 10 | all | 5 | 70 | %92 | Easy |
| 33 | **EV Front Trunk** | `level-3943-vehicle-ev-front-trunk.level.json` | 48×36 | 1728 | 14 | all | 5 | 72 | %92 | Easy |
| 34 | **Short-Bed Crew-Cab Pickup** | `level-3945-vehicle-short-bed-crew-cab.level.json` | 48×36 | 1728 | 13 | all | 5 | 75 | %92 | Easy |
| 35 | **Touring Car with a Vertical Rear Spare** | `level-3956-ca4-rear-spare-touring-car.level.json` | 48×36 | 1728 | 12 | all | 6 | 70 | %92 | Easy |
| 36 | **Quad Bike** | `level-2536-vehicle-quad-bike.level.json` | 48×48 | 2304 | 7 | all | 5 | 63 | %88 | Medium |
| 37 | **Jeep** | `level-2537-vehicle-jeep.level.json` | 48×48 | 2304 | 8 | all | 5 | 74 | %88 | Medium |
| 38 | **Test Car with a Roof Observation Bubble** | `level-3965-ca4-roof-observation-bubble.level.json` | 48×36 | 1728 | 8 | all | 5 | 61 | %88 | Medium |
| 39 | **Mail Truck** | `level-2538-vehicle-mail-truck.level.json` | 48×48 | 2304 | 8 | all | 5 | 66 | %83 | Medium |
| 40 | **School Bus** | `level-2539-vehicle-school-bus.level.json` | 48×48 | 2304 | 8 | all | 5 | 66 | %83 | Medium |
| 41 | **Glass Canopy Ceremonial Car** | `level-3944-vehicle-glass-canopy-ceremonial-car.level.json` | 48×36 | 1728 | 13 | all | 5 | 71 | %83 | Medium |
| 42 | **Tractor** | `level-32-tractor.level.json` | 44×34 | 1496 | 9 | sides | 5 | 70 | %79 | Medium |
| 43 | **Tanker Truck** | `level-2540-vehicle-tanker-truck.level.json` | 48×48 | 2304 | 8 | sides | 5 | 62 | %79 | Medium |
| 44 | **Double-Decker Bus** | `level-2541-vehicle-double-decker-bus.level.json` | 48×48 | 2304 | 8 | all | 5 | 59 | %75 | Medium |
| 45 | **Golf Cart** | `level-2542-vehicle-golf-cart.level.json` | 48×48 | 2304 | 8 | all | 5 | 70 | %75 | Medium |
| 46 | Rocket | `level-07-rocket.level.json` | 39×46 | 1794 | 6 | bottom | 5 | 65 | %71 | Medium |
| 47 | **Vintage Car** | `level-2543-vehicle-vintage-car.level.json` | 48×48 | 2304 | 8 | all | 5 | 70 | %71 | Medium |
| 48 | **Classic Station Wagon** | `level-3327-vehicle-classic-station-wagon.level.json` | 48×48 | 2304 | 9 | all | 5 | 65 | %71 | Medium |
| 49 | **Street Sweeper** | `level-2544-vehicle-street-sweeper.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 66 | %67 | Medium |
| 50 | **Limousine** | `level-2545-vehicle-limousine.level.json` | 48×48 | 2304 | 9 | all | 5 | 77 | %67 | Medium |
| 51 | **Ice Cream Truck** | `level-2546-vehicle-ice-cream-truck.level.json` | 48×48 | 2304 | 9 | all | 5 | 68 | %62 | Hard |
| 52 | **Sidecar Motorcycle** | `level-3328-vehicle-sidecar-motorcycle.level.json` | 48×48 | 2304 | 9 | all | 5 | 66 | %62 | Hard |
| 53 | **Fire Truck** | `level-33-fire-truck.level.json` | 50×30 | 1500 | 11 | bottom | 5 | 60 | %58 | Hard |
| 54 | **Tow Truck** | `level-2547-vehicle-tow-truck.level.json` | 48×48 | 2304 | 9 | all | 5 | 73 | %58 | Hard |
| 55 | **Convertible** | `level-2548-vehicle-convertible.level.json` | 48×48 | 2304 | 10 | bottom | 5 | 63 | %54 | Hard |
| 56 | **Racing Service Van** | `level-3329-vehicle-racing-service-van.level.json` | 48×48 | 2304 | 9 | sides | 5 | 73 | %54 | Hard |
| 57 | **Car Transporter** | `level-2549-vehicle-car-transporter.level.json` | 48×48 | 2304 | 11 | all | 5 | 73 | %50 | Hard |
| 58 | **Long-Nose Semi** | `level-3330-vehicle-long-nose-semi.level.json` | 48×48 | 2304 | 9 | all | 5 | 66 | %50 | Hard |
| 59 | **Pickup and Trailer** | `level-3331-vehicle-pickup-and-trailer.level.json` | 48×48 | 2304 | 9 | sides | 5 | 68 | %46 | Hard |
| 60 | **Road Line Painter** | `level-3332-vehicle-road-line-painter.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 69 | %46 | Hard |
| 61 | **Race Car** | `level-34-race-car.level.json` | 50×28 | 1400 | 10 | bottom | 5 | 69 | %42 | Expert |
| 62 | **Three-Wheel Delivery Truck** | `level-3333-vehicle-three-wheel-delivery-truck.level.json` | 48×48 | 2304 | 10 | sides | 5 | 73 | %42 | Expert |
| 63 | **Amphibious Car** | `level-3334-vehicle-amphibious-car.level.json` | 48×48 | 2304 | 9 | bottom | 5 | 74 | %38 | Expert |
| 64 | **Single-Cab Track Maintainer** | `level-3335-vehicle-single-cab-track-maintainer.level.json` | 48×48 | 2304 | 9 | bottom | 5 | 72 | %33 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Absolute Value Bars, Per Mille Sign, Nabla, Partial Derivative,
  Floor and Ceiling Brackets, Universal Quantifier, Existential Quantifier, Odd and Even Sequences, Directed Vector
  Arrow, Coordinate Plane Parabola, Function Composition Circle, Three Strokes of an Identity Sign, Three-Dot Because
  Symbol, Open and Closed Points on a Piecewise Graph, Disjoint Prime-Factor Sets, A Linear Equation on a Balanced
  Scale, Two Equal Manhattan Paths, Area Rectangles Under a Curve, Forked Probability Tree, Equal-Area Histogram Bars,
  Four Areas in a Binomial Product, Ten Modulo Seven on a Clock, Quartiles and a Median in a Box Plot, Color-Linked
  Fibonacci Pair Sums, Two-by-Two Identity Matrix, Three Stages of Triangular Numbers, AND and OR Truth Tables,
  Exponential versus Linear Growth, Closed Walk in a Directed Graph, Reflection Across a Paper Fold),
  `LevelsToBeAdded/`'daki `active-theme-expansion-2/math/`, `active-theme-expansion-3/math/` ve
  `active-theme-expansion-4/math/` paketlerinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %96–%83); eski bölümlerin dosyaları ve kendi aralarındaki sıraları
  değişmedi. Tema artık 64 bölüm.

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
| 14 | **Absolute Value Bars** | `level-4126-math-absolute-value.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 15 | **Per Mille Sign** | `level-4127-math-per-mille.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 16 | **Nabla** | `level-4128-math-nabla.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %96 | Easy |
| 17 | **Partial Derivative** | `level-4129-math-partial-derivative.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %96 | Easy |
| 18 | **Floor and Ceiling Brackets** | `level-4130-math-floor-ceiling.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %96 | Easy |
| 19 | **Universal Quantifier** | `level-4131-math-for-all.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %96 | Easy |
| 20 | **Existential Quantifier** | `level-4132-math-there-exists.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %96 | Easy |
| 21 | **Directed Vector Arrow** | `level-4134-math-directed-vector.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %96 | Easy |
| 22 | **Coordinate Plane Parabola** | `level-4135-math-coordinate-parabola.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 23 | **Function Composition Circle** | `level-4136-ma3-function-composition.level.json` | 48×36 | 1728 | 8 | all | 5 | 59 | %96 | Easy |
| 24 | **Open and Closed Points on a Piecewise Graph** | `level-4139-ma3-piecewise-open-closed.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %96 | Easy |
| 25 | **A Linear Equation on a Balanced Scale** | `level-4141-ma3-linear-equation-balance.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 26 | **Two Equal Manhattan Paths** | `level-4142-ma3-manhattan-equal-paths.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 27 | **Area Rectangles Under a Curve** | `level-4143-ma3-area-rectangles.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %96 | Easy |
| 28 | **Forked Probability Tree** | `level-4144-ma3-forked-probability-tree.level.json` | 48×36 | 1728 | 12 | all | 6 | 71 | %96 | Easy |
| 29 | **Equal-Area Histogram Bars** | `level-4145-ma3-equal-area-histogram.level.json` | 48×36 | 1728 | 13 | all | 5 | 72 | %96 | Easy |
| 30 | **Ten Modulo Seven on a Clock** | `level-4147-ma4-clock-mod-seven.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 31 | **Quartiles and a Median in a Box Plot** | `level-4148-ma4-quartile-box-plot.level.json` | 48×36 | 1728 | 11 | all | 5 | 61 | %96 | Easy |
| 32 | **Color-Linked Fibonacci Pair Sums** | `level-4149-ma4-fibonacci-pair-sum.level.json` | 48×36 | 1728 | 9 | all | 5 | 61 | %96 | Easy |
| 33 | **Two-by-Two Identity Matrix** | `level-4150-ma4-identity-matrix-two.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 34 | **Three Stages of Triangular Numbers** | `level-4151-ma4-triangular-number-dots.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 35 | **Exponential versus Linear Growth** | `level-4153-ma4-exponential-linear-curves.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %96 | Easy |
| 36 | **Closed Walk in a Directed Graph** | `level-4154-ma4-directed-closed-cycle.level.json` | 48×36 | 1728 | 7 | all | 5 | 67 | %96 | Easy |
| 37 | **Reflection Across a Paper Fold** | `level-4155-ma4-dashed-fold-reflection.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 38 | **Times** | `level-67-math-times.level.json` | 40×40 | 1600 | 4 | all | 5 | 68 | %92 | Easy |
| 39 | **Plus-Minus** | `level-2551-math-plus-minus.level.json` | 40×40 | 1600 | 4 | all | 5 | 62 | %92 | Easy |
| 40 | **Disjoint Prime-Factor Sets** | `level-4140-ma3-coprime-factors.level.json` | 48×36 | 1728 | 13 | all | 6 | 68 | %92 | Easy |
| 41 | **Four Areas in a Binomial Product** | `level-4146-ma4-binomial-product-areas.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %92 | Easy |
| 42 | **Divide** | `level-68-math-divide.level.json` | 40×40 | 1600 | 4 | all | 5 | 63 | %88 | Medium |
| 43 | **Not Equal** | `level-2552-math-not-equal.level.json` | 40×40 | 1600 | 4 | all | 5 | 63 | %88 | Medium |
| 44 | **Three Strokes of an Identity Sign** | `level-4137-ma3-identity-three-strokes.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %88 | Medium |
| 45 | **AND and OR Truth Tables** | `level-4152-ma4-and-or-truth-tables.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %88 | Medium |
| 46 | **Equals** | `level-69-math-equals.level.json` | 40×40 | 1600 | 4 | all | 5 | 60 | %83 | Medium |
| 47 | **Less Than** | `level-2553-math-less-than.level.json` | 40×40 | 1600 | 4 | all | 5 | 53 | %83 | Medium |
| 48 | **Odd and Even Sequences** | `level-4133-math-odd-even-sequences.level.json` | 48×36 | 1728 | 8 | all | 5 | 61 | %83 | Medium |
| 49 | **Three-Dot Because Symbol** | `level-4138-ma3-because-symbol.level.json` | 48×36 | 1728 | 13 | all | 6 | 61 | %83 | Medium |
| 50 | **Percent** | `level-70-math-percent.level.json` | 40×40 | 1600 | 4 | all | 5 | 64 | %79 | Medium |
| 51 | **Greater Than** | `level-2554-math-greater-than.level.json` | 40×40 | 1600 | 4 | all | 5 | 67 | %79 | Medium |
| 52 | **Square Root** | `level-71-math-square-root.level.json` | 40×40 | 1600 | 4 | all | 5 | 61 | %75 | Medium |
| 53 | **Fraction** | `level-2555-math-fraction.level.json` | 40×40 | 1600 | 4 | all | 5 | 59 | %75 | Medium |
| 54 | **Parentheses** | `level-2556-math-parentheses.level.json` | 40×40 | 1600 | 4 | all | 5 | 61 | %71 | Medium |
| 55 | **Approximately Equal** | `level-2557-math-approximately-equal.level.json` | 40×40 | 1600 | 4 | all | 5 | 68 | %71 | Medium |
| 56 | **Pi** | `level-72-math-pi.level.json` | 40×40 | 1600 | 4 | all | 5 | 69 | %67 | Medium |
| 57 | **Exponent** | `level-2558-math-exponent.level.json` | 40×40 | 1600 | 4 | all | 5 | 67 | %62 | Hard |
| 58 | **Infinity** | `level-73-math-infinity.level.json` | 40×40 | 1600 | 4 | all | 5 | 63 | %58 | Hard |
| 59 | **Angle** | `level-2559-math-angle.level.json` | 40×40 | 1600 | 4 | all | 5 | 63 | %58 | Hard |
| 60 | **Factorial** | `level-2560-math-factorial.level.json` | 40×40 | 1600 | 4 | all | 5 | 68 | %54 | Hard |
| 61 | **Sigma** | `level-74-math-sigma.level.json` | 40×40 | 1600 | 4 | all | 5 | 69 | %50 | Hard |
| 62 | **Empty Set** | `level-2561-math-empty-set.level.json` | 40×40 | 1600 | 4 | all | 5 | 64 | %46 | Hard |
| 63 | **Integral** | `level-75-math-integral.level.json` | 40×40 | 1600 | 4 | bottom | 5 | 62 | %42 | Expert |
| 64 | **Derivative** | `level-76-math-derivative.level.json` | 40×40 | 1600 | 4 | all | 5 | 73 | %38 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Regular Dodecahedron, Truncated Cone, Truncated Pyramid,
  Crescent from Two Arcs, Reuleaux Triangle, Hexagonal Prism, Reflected Triangles, Concentric Squares, Penrose Tiling,
  Mobius Strip, Four-Cusp Astroid, Cycloid from a Rolling Circle, Borromean Ring Crossings, Alternating Antiprism
  Faces, Square, Hexagon and Dodecagon Tiling, Stereographic Sphere Projection, Three Squares Around a Right Triangle,
  Parabola Focus and Directrix, Ellipse in a Cylinder Plane Cut, Apollonian Circle Gaps, Four Tangencies of an
  Inscribed Circle, Threefold Triskele Rotation, Area-Preserving Dissection, Star from Two Rotated Triangles, Three
  Stages of the Sierpiński Triangle, Triangles with a Common Homothety Center, Hyperbola and Its Asymptotes, First
  Three Koch Snowflake Stages, Rhombi in a Cube Illusion, Color-Coded Square Cupola), `LevelsToBeAdded/`'daki
  `active-theme-expansion-2/geometry/`, `active-theme-expansion-3/geometry/` ve `active-theme-expansion-4/geometry/`
  paketlerinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi
  (kazanma oranları %100–%92); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 64
  bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Circle** | `level-77-geometry-circle.level.json` | 40×40 | 1600 | 5 | all | 5 | 66 | %100 | Easy |
| 2 | **Color-Coded Square Cupola** | `level-4185-ge4-square-cupola-faces.level.json` | 48×36 | 1728 | 12 | all | 5 | 75 | %100 | Easy |
| 3 | **Square** | `level-78-geometry-square.level.json` | 40×40 | 1600 | 5 | all | 5 | 56 | %96 | Easy |
| 4 | **Semicircle** | `level-2562-geometry-semicircle.level.json` | 40×40 | 1600 | 5 | all | 5 | 59 | %96 | Easy |
| 5 | **Nonagon** | `level-3366-geometry-nonagon.level.json` | 40×40 | 1600 | 5 | all | 5 | 70 | %96 | Easy |
| 6 | **Dodecagon** | `level-3367-geometry-dodecagon.level.json` | 40×40 | 1600 | 5 | all | 5 | 61 | %96 | Easy |
| 7 | **Annulus** | `level-3368-geometry-annulus.level.json` | 40×40 | 1600 | 5 | all | 5 | 55 | %96 | Easy |
| 8 | **Three-Petal Rose** | `level-3369-geometry-three-petal-rose.level.json` | 40×40 | 1600 | 5 | all | 5 | 57 | %96 | Easy |
| 9 | **Cube Net** | `level-3370-geometry-cube-net.level.json` | 40×40 | 1600 | 5 | all | 5 | 63 | %96 | Easy |
| 10 | **Regular Tetrahedron** | `level-3371-geometry-tetrahedron.level.json` | 40×40 | 1600 | 5 | all | 5 | 67 | %96 | Easy |
| 11 | **Octahedron** | `level-3372-geometry-octahedron.level.json` | 40×40 | 1600 | 5 | all | 5 | 62 | %96 | Easy |
| 12 | **Ellipse Foci** | `level-3373-geometry-ellipse-foci.level.json` | 40×40 | 1600 | 5 | all | 5 | 71 | %96 | Easy |
| 13 | **Hemisphere Section** | `level-3374-geometry-hemisphere-section.level.json` | 40×40 | 1600 | 5 | all | 5 | 61 | %96 | Easy |
| 14 | **Regular Icosahedron** | `level-3375-geometry-icosahedron.level.json` | 40×40 | 1600 | 5 | all | 5 | 61 | %96 | Easy |
| 15 | **Truncated Cone** | `level-4157-geometry-truncated-cone.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %96 | Easy |
| 16 | **Truncated Pyramid** | `level-4158-geometry-truncated-pyramid.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 17 | **Crescent from Two Arcs** | `level-4159-geometry-crescent-arcs.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 18 | **Reuleaux Triangle** | `level-4160-geometry-reuleaux-triangle.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %96 | Easy |
| 19 | **Hexagonal Prism** | `level-4161-geometry-hexagonal-prism.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 20 | **Reflected Triangles** | `level-4162-geometry-reflected-triangles.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 21 | **Penrose Tiling** | `level-4164-geometry-penrose-tiling.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %96 | Easy |
| 22 | **Mobius Strip** | `level-4165-geometry-mobius-strip.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 23 | **Four-Cusp Astroid** | `level-4166-ge3-four-cusp-astroid.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %96 | Easy |
| 24 | **Cycloid from a Rolling Circle** | `level-4167-ge3-cycloid-rolling-circle.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %96 | Easy |
| 25 | **Borromean Ring Crossings** | `level-4168-ge3-borromean-rings.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %96 | Easy |
| 26 | **Alternating Antiprism Faces** | `level-4169-ge3-alternating-antiprism.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 27 | **Square, Hexagon and Dodecagon Tiling** | `level-4170-ge3-archimedean-tiling.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 28 | **Three Squares Around a Right Triangle** | `level-4172-ge3-pythagorean-squares.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %96 | Easy |
| 29 | **Parabola Focus and Directrix** | `level-4173-ge3-focus-directrix.level.json` | 48×36 | 1728 | 12 | all | 5 | 74 | %96 | Easy |
| 30 | **Ellipse in a Cylinder Plane Cut** | `level-4174-ge3-cylinder-plane-ellipse.level.json` | 48×36 | 1728 | 12 | all | 5 | 57 | %96 | Easy |
| 31 | **Four Tangencies of an Inscribed Circle** | `level-4176-ge4-inscribed-circle-tangencies.level.json` | 48×36 | 1728 | 8 | all | 5 | 75 | %96 | Easy |
| 32 | **Area-Preserving Dissection** | `level-4178-ge4-area-preserving-cut.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 33 | **Star from Two Rotated Triangles** | `level-4179-ge4-hexagram-two-triangles.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %96 | Easy |
| 34 | **Three Stages of the Sierpiński Triangle** | `level-4180-ge4-sierpinski-iterations.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %96 | Easy |
| 35 | **Triangles with a Common Homothety Center** | `level-4181-ge4-centered-homothety.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 36 | **Hyperbola and Its Asymptotes** | `level-4182-ge4-hyperbola-asymptotes.level.json` | 48×36 | 1728 | 8 | all | 5 | 60 | %96 | Easy |
| 37 | **First Three Koch Snowflake Stages** | `level-4183-ge4-koch-three-stages.level.json` | 48×36 | 1728 | 7 | all | 5 | 71 | %96 | Easy |
| 38 | **Rhombi in a Cube Illusion** | `level-4184-ge4-rhombus-cube-illusion.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 39 | **Triangle** | `level-79-geometry-triangle.level.json` | 40×40 | 1600 | 5 | all | 5 | 64 | %92 | Easy |
| 40 | **Trapezoid** | `level-2563-geometry-trapezoid.level.json` | 40×40 | 1600 | 5 | all | 5 | 57 | %92 | Easy |
| 41 | **Regular Dodecahedron** | `level-4156-geometry-dodecahedron.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %92 | Easy |
| 42 | **Concentric Squares** | `level-4163-geometry-concentric-squares.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %92 | Easy |
| 43 | **Stereographic Sphere Projection** | `level-4171-ge3-stereographic-sphere.level.json` | 48×36 | 1728 | 12 | all | 6 | 67 | %92 | Easy |
| 44 | **Apollonian Circle Gaps** | `level-4175-ge3-apollonian-circles.level.json` | 48×36 | 1728 | 14 | all | 5 | 74 | %92 | Easy |
| 45 | **Threefold Triskele Rotation** | `level-4177-ge4-triskele-rotation.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %92 | Easy |
| 46 | **Rectangle** | `level-80-geometry-rectangle.level.json` | 40×40 | 1600 | 5 | all | 5 | 65 | %88 | Medium |
| 47 | **Parallelogram** | `level-2564-geometry-parallelogram.level.json` | 40×40 | 1600 | 5 | all | 5 | 67 | %88 | Medium |
| 48 | **Diamond** | `level-81-geometry-diamond.level.json` | 40×40 | 1600 | 5 | all | 5 | 70 | %83 | Medium |
| 49 | **Cross Shape** | `level-2565-geometry-cross-shape.level.json` | 40×40 | 1600 | 5 | all | 5 | 64 | %83 | Medium |
| 50 | **Oval** | `level-82-geometry-oval.level.json` | 40×40 | 1600 | 5 | all | 5 | 66 | %79 | Medium |
| 51 | **Heptagon** | `level-2566-geometry-heptagon.level.json` | 40×40 | 1600 | 5 | all | 5 | 71 | %79 | Medium |
| 52 | **Pentagon** | `level-83-geometry-pentagon.level.json` | 40×40 | 1600 | 5 | all | 5 | 65 | %75 | Medium |
| 53 | **Decagon** | `level-2567-geometry-decagon.level.json` | 40×40 | 1600 | 5 | all | 5 | 60 | %75 | Medium |
| 54 | **Heart Shape** | `level-2568-geometry-heart-shape.level.json` | 40×40 | 1600 | 5 | all | 5 | 63 | %71 | Medium |
| 55 | **Sphere** | `level-2569-geometry-sphere.level.json` | 40×40 | 1600 | 5 | all | 5 | 62 | %71 | Medium |
| 56 | **Hexagon** | `level-84-geometry-hexagon.level.json` | 40×40 | 1600 | 5 | all | 5 | 56 | %67 | Medium |
| 57 | **Cylinder** | `level-2570-geometry-cylinder.level.json` | 40×40 | 1600 | 5 | all | 5 | 69 | %62 | Hard |
| 58 | **Cone** | `level-2571-geometry-cone.level.json` | 40×40 | 1600 | 5 | all | 5 | 58 | %62 | Hard |
| 59 | **Octagon** | `level-85-geometry-octagon.level.json` | 40×40 | 1600 | 5 | all | 5 | 62 | %58 | Hard |
| 60 | **Triangular Prism** | `level-2572-geometry-triangular-prism.level.json` | 40×40 | 1600 | 5 | all | 5 | 63 | %54 | Hard |
| 61 | **Star** | `level-86-geometry-star.level.json` | 40×40 | 1600 | 5 | all | 5 | 72 | %50 | Hard |
| 62 | **Torus** | `level-2573-geometry-torus.level.json` | 40×40 | 1600 | 5 | all | 5 | 67 | %46 | Hard |
| 63 | **Cube** | `level-87-geometry-cube.level.json` | 40×40 | 1600 | 5 | all | 5 | 61 | %42 | Expert |
| 64 | **Pyramid** | `level-88-geometry-pyramid.level.json` | 40×40 | 1600 | 5 | all | 5 | 65 | %38 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Hyperion, Phoebe, Pan, Miranda, Puck, Proteus, Nereid, Vesta,
  Eros, Quaoar, Atlas Equatorial Ridge, Janus and Epimetheus Shared Orbit, Nix Irregular Profile, Elongated Amalthea,
  Himalia Outer Moon Diagram, Cordelia Beside the Epsilon Ring, Hippocamp Orbit Diagram, Comet 67P Double-Lobed
  Nucleus, Bennu Spinning-Top Profile, Gonggong Schematic Portrait, Prometheus and the F Ring, Telesto Leading Tethys,
  Portia and Uranus's Inner Moon Group, Metis at Jupiter's Ring Edge, Thebe's Irregular Features, Elongated Pluto Moon
  Hydra, Two Lobes of Pluto Moon Kerberos, Makemake and Its Faint Moon MK2, Ryugu's Equatorial Ridge and Boulder,
  Didymos and Dimorphos in Relative Scale), `LevelsToBeAdded/`'daki `active-theme-expansion-2/planets/`,
  `active-theme-expansion-3/planets/` ve `active-theme-expansion-4/planets/` paketlerinden; dosyaları raftakilerden
  sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%83); eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 64 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Sun** | `level-207-planet-sun.level.json` | 44×44 | 1936 | 6 | all | 5 | 61 | %100 | Easy |
| 2 | **Portia and Uranus's Inner Moon Group** | `level-4208-pl4-portia-inner-moon-group.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %100 | Easy |
| 3 | **Two Lobes of Pluto Moon Kerberos** | `level-4212-pl4-kerberos-two-lobes.level.json` | 48×36 | 1728 | 7 | all | 5 | 71 | %100 | Easy |
| 4 | **Mercury** | `level-208-planet-mercury.level.json` | 44×44 | 1936 | 5 | all | 5 | 69 | %96 | Easy |
| 5 | **Eris** | `level-2574-planet-eris.level.json` | 44×44 | 1936 | 5 | all | 5 | 59 | %96 | Easy |
| 6 | **Deimos** | `level-3376-planet-deimos.level.json` | 44×44 | 1936 | 7 | all | 5 | 70 | %96 | Easy |
| 7 | **Oberon** | `level-3377-planet-oberon.level.json` | 44×44 | 1936 | 7 | all | 5 | 73 | %96 | Easy |
| 8 | **Titania** | `level-3378-planet-titania.level.json` | 44×44 | 1936 | 7 | all | 5 | 65 | %96 | Easy |
| 9 | **Ariel** | `level-3379-planet-ariel.level.json` | 44×44 | 1936 | 7 | all | 5 | 70 | %96 | Easy |
| 10 | **Umbriel** | `level-3380-planet-umbriel.level.json` | 44×44 | 1936 | 7 | all | 5 | 63 | %96 | Easy |
| 11 | **Mimas** | `level-3381-planet-mimas.level.json` | 44×44 | 1936 | 6 | all | 5 | 65 | %96 | Easy |
| 12 | **Dione** | `level-3382-planet-dione.level.json` | 44×44 | 1936 | 6 | all | 5 | 70 | %96 | Easy |
| 13 | **Rhea** | `level-3383-planet-rhea.level.json` | 44×44 | 1936 | 6 | all | 5 | 67 | %96 | Easy |
| 14 | **Tethys** | `level-3385-planet-tethys.level.json` | 44×44 | 1936 | 7 | all | 5 | 65 | %96 | Easy |
| 15 | **Hyperion** | `level-4186-planet-hyperion.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %96 | Easy |
| 16 | **Phoebe** | `level-4187-planet-phoebe.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 17 | **Pan** | `level-4188-planet-pan.level.json` | 48×36 | 1728 | 11 | all | 5 | 62 | %96 | Easy |
| 18 | **Miranda** | `level-4189-planet-miranda.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 19 | **Puck** | `level-4190-planet-puck.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 20 | **Proteus** | `level-4191-planet-proteus.level.json` | 48×36 | 1728 | 7 | all | 5 | 61 | %96 | Easy |
| 21 | **Nereid** | `level-4192-planet-nereid.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 22 | **Vesta** | `level-4193-planet-vesta.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 23 | **Eros** | `level-4194-planet-eros.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 24 | **Atlas Equatorial Ridge** | `level-4196-pl3-atlas-equatorial-ridge.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 25 | **Janus and Epimetheus Shared Orbit** | `level-4197-pl3-janus-epimetheus-coorbit.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 26 | **Nix Irregular Profile** | `level-4198-pl3-nix-irregular-profile.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 27 | **Elongated Amalthea** | `level-4199-pl3-amalthea-profile.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 28 | **Himalia Outer Moon Diagram** | `level-4200-pl3-himalia-outer-moon.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 29 | **Cordelia Beside the Epsilon Ring** | `level-4201-pl3-cordelia-ring-edge.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 30 | **Hippocamp Orbit Diagram** | `level-4202-pl3-hippocamp-orbit-card.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 31 | **Comet 67P Double-Lobed Nucleus** | `level-4203-pl3-comet-67p-nucleus.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 32 | **Bennu Spinning-Top Profile** | `level-4204-pl3-bennu-spinning-top.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %96 | Easy |
| 33 | **Prometheus and the F Ring** | `level-4206-pl4-prometheus-f-ring.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 34 | **Metis at Jupiter's Ring Edge** | `level-4209-pl4-metis-on-jupiter-ring.level.json` | 48×36 | 1728 | 12 | all | 5 | 61 | %96 | Easy |
| 35 | **Thebe's Irregular Features** | `level-4210-pl4-irregular-thebe.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %96 | Easy |
| 36 | **Elongated Pluto Moon Hydra** | `level-4211-pl4-hydra-elongated-moon.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %96 | Easy |
| 37 | **Makemake and Its Faint Moon MK2** | `level-4213-pl4-makemake-mk2-observation.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 38 | **Ryugu's Equatorial Ridge and Boulder** | `level-4214-pl4-ryugu-ridge-boulder.level.json` | 48×36 | 1728 | 7 | all | 5 | 58 | %96 | Easy |
| 39 | **Venus** | `level-209-planet-venus.level.json` | 44×44 | 1936 | 5 | all | 5 | 55 | %92 | Easy |
| 40 | **Haumea** | `level-2575-planet-haumea.level.json` | 44×44 | 1936 | 5 | all | 5 | 65 | %92 | Easy |
| 41 | **Iapetus** | `level-3384-planet-iapetus.level.json` | 44×44 | 1936 | 7 | all | 5 | 62 | %92 | Easy |
| 42 | **Gonggong Schematic Portrait** | `level-4205-pl3-gonggong-schematic.level.json` | 48×36 | 1728 | 13 | all | 5 | 62 | %92 | Easy |
| 43 | **Telesto Leading Tethys** | `level-4207-pl4-telesto-leading-tethys.level.json` | 48×36 | 1728 | 12 | all | 6 | 59 | %92 | Easy |
| 44 | **Earth** | `level-210-planet-earth.level.json` | 44×44 | 1936 | 6 | all | 5 | 68 | %88 | Medium |
| 45 | **Makemake** | `level-2576-planet-makemake.level.json` | 44×44 | 1936 | 5 | all | 5 | 56 | %88 | Medium |
| 46 | **Didymos and Dimorphos in Relative Scale** | `level-4215-pl4-didymos-dimorphos-scale.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %88 | Medium |
| 47 | **Moon** | `level-211-planet-moon.level.json` | 44×44 | 1936 | 5 | all | 5 | 58 | %83 | Medium |
| 48 | **Charon** | `level-2577-planet-charon.level.json` | 44×44 | 1936 | 5 | all | 5 | 68 | %83 | Medium |
| 49 | **Quaoar** | `level-4195-planet-quaoar.level.json` | 48×36 | 1728 | 13 | all | 5 | 70 | %83 | Medium |
| 50 | **Callisto** | `level-2578-planet-callisto.level.json` | 44×44 | 1936 | 5 | all | 5 | 69 | %79 | Medium |
| 51 | **Phobos** | `level-2579-planet-phobos.level.json` | 44×44 | 1936 | 5 | all | 5 | 69 | %79 | Medium |
| 52 | **Mars** | `level-212-planet-mars.level.json` | 44×44 | 1936 | 6 | all | 5 | 66 | %75 | Medium |
| 53 | **Europa** | `level-2580-planet-europa.level.json` | 44×44 | 1936 | 5 | all | 5 | 71 | %75 | Medium |
| 54 | **Ceres** | `level-2581-planet-ceres.level.json` | 44×44 | 1936 | 6 | all | 5 | 62 | %71 | Medium |
| 55 | **Io** | `level-2582-planet-io.level.json` | 44×44 | 1936 | 6 | all | 5 | 68 | %71 | Medium |
| 56 | **Jupiter** | `level-213-planet-jupiter.level.json` | 44×44 | 1936 | 7 | all | 5 | 74 | %67 | Medium |
| 57 | **Titan** | `level-2583-planet-titan.level.json` | 44×44 | 1936 | 6 | all | 5 | 70 | %62 | Hard |
| 58 | **Triton** | `level-2584-planet-triton.level.json` | 44×44 | 1936 | 6 | all | 5 | 64 | %62 | Hard |
| 59 | **Saturn** | `level-214-planet-saturn.level.json` | 44×44 | 1936 | 7 | all | 5 | 68 | %58 | Hard |
| 60 | **Ganymede** | `level-2585-planet-ganymede.level.json` | 44×44 | 1936 | 6 | all | 5 | 58 | %54 | Hard |
| 61 | **Enceladus** | `level-2586-planet-enceladus.level.json` | 44×44 | 1936 | 7 | all | 5 | 70 | %54 | Hard |
| 62 | **Uranus** | `level-215-planet-uranus.level.json` | 44×44 | 1936 | 5 | all | 5 | 69 | %50 | Hard |
| 63 | **Neptune** | `level-216-planet-neptune.level.json` | 44×44 | 1936 | 6 | all | 5 | 69 | %42 | Expert |
| 64 | **Pluto** | `level-217-planet-pluto.level.json` | 44×44 | 1936 | 5 | all | 5 | 74 | %38 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Shared Cycle and Pedestrian Path, Cycle Path Ends, Accessible
  Ramp Direction, Recycling Point Direction, Rest Area Direction, Car Ferry Direction, Dead-End Cycle Route,
  Pedestrian Zone Start, Time Zone Border Change, Park and Ride, Amphibian Crossing, Shallow Water Crossing, Tsunami
  Uphill Evacuation, Mountain Goat Crossing, Step-Free Tram Platform Direction, Carpool Meeting Point, Fog
  Following-Distance Markers, Bicycle Repair Pump Direction, Road Transitions to Stone Paving, Time-Restricted Turn
  Intersection, Emergency Phone Bay, Road Without a Shoulder, Blind Intersection Road Mirror, Truck Bypass at a
  Roundabout, Cycle Bridge Direction, Double Bus Stop Panel, Drifting Sand Road Warning, Multi-Track Grade Crossing,
  Transit Card Top-Up Point, School Entrance Direction Panel), `LevelsToBeAdded/`'daki
  `active-theme-expansion-2/traffic-signs/`, `active-theme-expansion-3/traffic-signs/` ve
  `active-theme-expansion-4/traffic-signs/` paketlerinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin
  arasına zorluklarına göre yerleştirildi (kazanma oranları %96–%58); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 137 bölüm.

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
| 20 | **Shared Cycle and Pedestrian Path** | `level-4216-sign-shared-cycle-pedestrian-path.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 21 | **Cycle Path Ends** | `level-4217-sign-cycle-path-ends.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 22 | **Accessible Ramp Direction** | `level-4218-sign-accessible-ramp-direction.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %96 | Easy |
| 23 | **Recycling Point Direction** | `level-4219-sign-recycling-point-direction.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 24 | **Rest Area Direction** | `level-4220-sign-rest-area-direction.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 25 | **Car Ferry Direction** | `level-4221-sign-car-ferry-direction.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %96 | Easy |
| 26 | **Pedestrian Zone Start** | `level-4223-sign-pedestrian-zone-start.level.json` | 48×36 | 1728 | 9 | all | 5 | 60 | %96 | Easy |
| 27 | **Park and Ride** | `level-4225-sign-park-and-ride.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %96 | Easy |
| 28 | **Amphibian Crossing** | `level-4226-ts3-frog-crossing.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 29 | **Shallow Water Crossing** | `level-4227-ts3-shallow-ford.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 30 | **Mountain Goat Crossing** | `level-4229-ts3-mountain-goat-crossing.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 31 | **Step-Free Tram Platform Direction** | `level-4230-ts3-step-free-tram-platform.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 32 | **Carpool Meeting Point** | `level-4231-ts3-carpool-meeting-point.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 33 | **Fog Following-Distance Markers** | `level-4232-ts3-fog-following-markers.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 34 | **Road Transitions to Stone Paving** | `level-4234-ts3-road-stone-paving.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %96 | Easy |
| 35 | **Emergency Phone Bay** | `level-4236-ts4-emergency-phone-bay.level.json` | 48×36 | 1728 | 7 | all | 5 | 71 | %96 | Easy |
| 36 | **Road Without a Shoulder** | `level-4237-ts4-no-shoulder-section.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %96 | Easy |
| 37 | **Blind Intersection Road Mirror** | `level-4238-ts4-blind-intersection-mirror.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 38 | **Truck Bypass at a Roundabout** | `level-4239-ts4-truck-bypass-roundabout.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %96 | Easy |
| 39 | **Cycle Bridge Direction** | `level-4240-ts4-cycle-bridge-direction.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %96 | Easy |
| 40 | **Double Bus Stop Panel** | `level-4241-ts4-double-bus-stop-panel.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %96 | Easy |
| 41 | **Drifting Sand Road Warning** | `level-4242-ts4-desert-drifting-sand.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 42 | **Multi-Track Grade Crossing** | `level-4243-ts4-multi-track-crossing.level.json` | 48×36 | 1728 | 7 | all | 5 | 60 | %96 | Easy |
| 43 | **Transit Card Top-Up Point** | `level-4244-ts4-transit-card-top-up.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 44 | **No Entry** | `level-310-sign-no-entry.level.json` | 40×40 | 1600 | 4 | all | 5 | 67 | %92 | Easy |
| 45 | **Dead End** | `level-2588-sign-dead-end.level.json` | 40×40 | 1600 | 5 | all | 5 | 68 | %92 | Easy |
| 46 | **Side Road** | `level-2903-sign-side-road.level.json` | 40×40 | 1600 | 5 | all | 5 | 66 | %92 | Easy |
| 47 | **No Stopping** | `level-2904-sign-no-stopping.level.json` | 40×40 | 1600 | 4 | all | 5 | 65 | %92 | Easy |
| 48 | **First Aid** | `level-2905-sign-first-aid.level.json` | 40×40 | 1600 | 5 | all | 5 | 62 | %92 | Easy |
| 49 | **Road Checkpoint Direction** | `level-3394-sign-road-checkpoint-direction.level.json` | 40×40 | 1600 | 10 | all | 5 | 64 | %92 | Easy |
| 50 | **Time Zone Border Change** | `level-4224-sign-time-zone-border.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %92 | Easy |
| 51 | **Tsunami Uphill Evacuation** | `level-4228-ts3-tsunami-uphill-evacuation.level.json` | 48×36 | 1728 | 8 | all | 6 | 62 | %92 | Easy |
| 52 | **Bicycle Repair Pump Direction** | `level-4233-ts3-bicycle-repair-pump.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %92 | Easy |
| 53 | **School Entrance Direction Panel** | `level-4245-ts4-school-entrance-direction.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %92 | Easy |
| 54 | **Parking** | `level-311-sign-parking.level.json` | 40×40 | 1600 | 4 | all | 5 | 69 | %88 | Medium |
| 55 | **No Parking** | `level-2589-sign-no-parking.level.json` | 40×40 | 1600 | 4 | all | 5 | 59 | %88 | Medium |
| 56 | **Tourist Information** | `level-2906-sign-information.level.json` | 40×40 | 1600 | 5 | all | 5 | 62 | %88 | Medium |
| 57 | **Keep Right** | `level-2907-sign-keep-right.level.json` | 40×40 | 1600 | 4 | all | 5 | 65 | %88 | Medium |
| 58 | **End of Priority Road** | `level-2908-sign-end-of-priority-road.level.json` | 40×40 | 1600 | 5 | all | 5 | 70 | %88 | Medium |
| 59 | **Time-Restricted Turn Intersection** | `level-4235-ts3-timed-turn-intersection.level.json` | 48×36 | 1728 | 11 | all | 6 | 59 | %88 | Medium |
| 60 | **Pedestrian Crossing** | `level-312-sign-pedestrian-crossing.level.json` | 40×40 | 1600 | 5 | all | 5 | 69 | %83 | Medium |
| 61 | **Narrow Road** | `level-2590-sign-narrow-road.level.json` | 40×40 | 1600 | 5 | all | 5 | 62 | %83 | Medium |
| 62 | **Minimum Speed** | `level-2909-sign-minimum-speed.level.json` | 40×40 | 1600 | 4 | all | 5 | 64 | %83 | Medium |
| 63 | **Speed Limit 30** | `level-2910-sign-speed-limit-30.level.json` | 40×40 | 1600 | 5 | all | 5 | 53 | %83 | Medium |
| 64 | **Turn Right Only** | `level-2911-sign-turn-right-only.level.json` | 40×40 | 1600 | 4 | all | 5 | 67 | %83 | Medium |
| 65 | **Speed Limit 50** | `level-313-sign-speed-limit-50.level.json` | 40×40 | 1600 | 5 | all | 5 | 65 | %79 | Medium |
| 66 | **Two-Way Traffic** | `level-2591-sign-two-way-traffic.level.json` | 40×40 | 1600 | 5 | all | 5 | 62 | %79 | Medium |
| 67 | **Ahead or Right** | `level-2912-sign-ahead-or-right.level.json` | 40×40 | 1600 | 4 | all | 5 | 66 | %79 | Medium |
| 68 | **Dangerous Bend** | `level-2913-sign-dangerous-bend.level.json` | 40×40 | 1600 | 5 | all | 5 | 59 | %79 | Medium |
| 69 | **Road Narrows Right** | `level-2914-sign-road-narrows-right.level.json` | 40×40 | 1600 | 5 | all | 5 | 74 | %79 | Medium |
| 70 | **No Left Turn** | `level-314-sign-no-left-turn.level.json` | 40×40 | 1600 | 5 | all | 5 | 60 | %75 | Medium |
| 71 | **Roundabout** | `level-2592-sign-roundabout.level.json` | 40×40 | 1600 | 4 | all | 5 | 61 | %75 | Medium |
| 72 | **Crossing Countdown** | `level-2915-sign-crossing-countdown.level.json` | 40×40 | 1600 | 4 | all | 5 | 66 | %75 | Medium |
| 73 | **Speed Bump** | `level-2916-sign-speed-bump.level.json` | 40×40 | 1600 | 5 | all | 5 | 66 | %75 | Medium |
| 74 | **Give Way to Oncoming** | `level-2917-sign-give-way-to-oncoming.level.json` | 40×40 | 1600 | 5 | all | 5 | 56 | %75 | Medium |
| 75 | **Steep Hill** | `level-2593-sign-steep-hill.level.json` | 40×40 | 1600 | 5 | all | 5 | 68 | %71 | Medium |
| 76 | **Railroad Crossing** | `level-2594-sign-railroad-crossing.level.json` | 40×40 | 1600 | 5 | all | 5 | 55 | %71 | Medium |
| 77 | **Priority over Oncoming** | `level-2918-sign-priority-over-oncoming.level.json` | 40×40 | 1600 | 5 | all | 5 | 61 | %71 | Medium |
| 78 | **Pass Either Side** | `level-2919-sign-pass-either-side.level.json` | 40×40 | 1600 | 4 | all | 5 | 59 | %71 | Medium |
| 79 | **No Right Turn** | `level-2920-sign-no-right-turn.level.json` | 40×40 | 1600 | 5 | all | 5 | 64 | %71 | Medium |
| 80 | **No U-Turn** | `level-315-sign-no-u-turn.level.json` | 40×40 | 1600 | 5 | all | 5 | 62 | %67 | Medium |
| 81 | **Width Limit** | `level-2921-sign-width-limit.level.json` | 40×40 | 1600 | 5 | all | 5 | 73 | %67 | Medium |
| 82 | **Height Limit** | `level-2922-sign-height-limit.level.json` | 40×40 | 1600 | 5 | all | 5 | 73 | %67 | Medium |
| 83 | **Weight Limit** | `level-2923-sign-weight-limit.level.json` | 40×40 | 1600 | 5 | all | 5 | 73 | %67 | Medium |
| 84 | **Double Bend** | `level-2924-sign-double-bend.level.json` | 40×40 | 1600 | 5 | all | 5 | 65 | %67 | Medium |
| 85 | **Bicycle Lane** | `level-2595-sign-bicycle-lane.level.json` | 40×40 | 1600 | 4 | all | 5 | 59 | %62 | Hard |
| 86 | **No Overtaking** | `level-2596-sign-no-overtaking.level.json` | 40×40 | 1600 | 5 | all | 5 | 64 | %62 | Hard |
| 87 | **Motorway Start** | `level-2925-sign-motorway.level.json` | 40×40 | 1600 | 4 | all | 5 | 67 | %62 | Hard |
| 88 | **End of Motorway** | `level-2926-sign-end-of-motorway.level.json` | 40×40 | 1600 | 5 | all | 5 | 68 | %62 | Hard |
| 89 | **Campsite** | `level-2927-sign-camping.level.json` | 40×40 | 1600 | 5 | all | 5 | 68 | %62 | Hard |
| 90 | **School Crossing** | `level-316-sign-school-crossing.level.json` | 40×40 | 1600 | 5 | all | 5 | 58 | %58 | Hard |
| 91 | **Gated Crossing** | `level-2928-sign-gated-crossing.level.json` | 40×40 | 1600 | 5 | all | 5 | 62 | %58 | Hard |
| 92 | **Tunnel** | `level-2929-sign-tunnel.level.json` | 40×40 | 1600 | 5 | all | 5 | 57 | %58 | Hard |
| 93 | **Low-Flying Aircraft** | `level-2930-sign-low-flying-aircraft.level.json` | 40×40 | 1600 | 5 | all | 5 | 55 | %58 | Hard |
| 94 | **End of Restrictions** | `level-2931-sign-end-of-restrictions.level.json` | 40×40 | 1600 | 4 | all | 5 | 63 | %58 | Hard |
| 95 | **Dead-End Cycle Route** | `level-4222-sign-dead-end-cycle-route.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %58 | Hard |
| 96 | **Falling Rocks** | `level-2597-sign-falling-rocks.level.json` | 40×40 | 1600 | 5 | all | 5 | 55 | %54 | Hard |
| 97 | **No Motor Vehicles** | `level-2932-sign-no-motor-vehicles.level.json` | 40×40 | 1600 | 5 | all | 5 | 63 | %54 | Hard |
| 98 | **No Buses** | `level-2933-sign-no-buses.level.json` | 40×40 | 1600 | 5 | all | 5 | 60 | %54 | Hard |
| 99 | **Length Limit** | `level-2934-sign-length-limit.level.json` | 40×40 | 1600 | 5 | all | 5 | 56 | %54 | Hard |
| 100 | **Axle Weight Limit** | `level-2935-sign-axle-weight-limit.level.json` | 40×40 | 1600 | 5 | all | 5 | 64 | %54 | Hard |
| 101 | **Slippery Road** | `level-317-sign-slippery-road.level.json` | 40×40 | 1600 | 5 | all | 5 | 73 | %50 | Hard |
| 102 | **Restaurant** | `level-2936-sign-restaurant.level.json` | 40×40 | 1600 | 5 | all | 5 | 63 | %50 | Hard |
| 103 | **Telephone Sign** | `level-2937-sign-telephone.level.json` | 40×40 | 1600 | 5 | all | 5 | 70 | %50 | Hard |
| 104 | **Icy Road** | `level-2938-sign-icy-road.level.json` | 40×40 | 1600 | 5 | all | 5 | 68 | %50 | Hard |
| 105 | **Crosswind** | `level-2939-sign-crosswind.level.json` | 40×40 | 1600 | 5 | all | 5 | 64 | %50 | Hard |
| 106 | **Deer Crossing** | `level-2598-sign-deer-crossing.level.json` | 40×40 | 1600 | 5 | all | 5 | 60 | %46 | Hard |
| 107 | **Hotel Sign** | `level-2940-sign-hotel.level.json` | 40×40 | 1600 | 5 | all | 5 | 64 | %46 | Hard |
| 108 | **Caravan Site** | `level-2941-sign-caravan-site.level.json` | 40×40 | 1600 | 5 | all | 5 | 71 | %46 | Hard |
| 109 | **Bus Stop Sign** | `level-2942-sign-bus-stop.level.json` | 40×40 | 1600 | 5 | all | 5 | 69 | %46 | Hard |
| 110 | **No Trucks** | `level-2943-sign-no-trucks.level.json` | 40×40 | 1600 | 5 | all | 5 | 61 | %46 | Hard |
| 111 | **Road Works** | `level-318-sign-road-works.level.json` | 40×40 | 1600 | 5 | all | 5 | 59 | %42 | Expert |
| 112 | **No Handcarts** | `level-2944-sign-no-handcarts.level.json` | 40×40 | 1600 | 5 | all | 5 | 61 | %42 | Expert |
| 113 | **Disabled Parking** | `level-2945-sign-disabled-parking.level.json` | 40×40 | 1600 | 4 | all | 5 | 65 | %42 | Expert |
| 114 | **Pedestrian Path** | `level-2946-sign-pedestrian-path.level.json` | 40×40 | 1600 | 4 | all | 5 | 61 | %42 | Expert |
| 115 | **No Horns** | `level-2947-sign-no-horns.level.json` | 40×40 | 1600 | 5 | all | 5 | 67 | %42 | Expert |
| 116 | **Traffic Lights** | `level-319-sign-traffic-lights.level.json` | 40×40 | 1600 | 7 | all | 5 | 67 | %38 | Expert |
| 117 | **Repair Shop** | `level-2948-sign-repair-shop.level.json` | 40×40 | 1600 | 5 | all | 5 | 65 | %38 | Expert |
| 118 | **Filling Station** | `level-2949-sign-filling-station.level.json` | 40×40 | 1600 | 5 | all | 5 | 58 | %38 | Expert |
| 119 | **Cafeteria** | `level-2950-sign-cafeteria.level.json` | 40×40 | 1600 | 5 | all | 5 | 67 | %38 | Expert |
| 120 | **Tram Stop** | `level-2951-sign-tram-stop.level.json` | 40×40 | 1600 | 5 | all | 5 | 66 | %38 | Expert |
| 121 | **End of Speed Limit** | `level-2952-sign-end-of-speed-limit.level.json` | 40×40 | 1600 | 4 | all | 5 | 70 | %33 | Expert |
| 122 | **Opening Bridge** | `level-2953-sign-opening-bridge.level.json` | 40×40 | 1600 | 5 | all | 5 | 59 | %33 | Expert |
| 123 | **Tram Crossing** | `level-2954-sign-tram-crossing.level.json` | 40×40 | 1600 | 5 | all | 5 | 68 | %33 | Expert |
| 124 | **Snow Chains** | `level-2955-sign-snow-chains.level.json` | 40×40 | 1600 | 4 | all | 5 | 58 | %33 | Expert |
| 125 | **No Pedestrian Access** | `level-2956-sign-no-pedestrians.level.json` | 40×40 | 1600 | 5 | all | 5 | 64 | %29 | Expert |
| 126 | **No Overtaking for Trucks** | `level-2957-sign-no-overtaking-trucks.level.json` | 40×40 | 1600 | 5 | all | 5 | 61 | %29 | Expert |
| 127 | **Taxi Stand** | `level-2958-sign-taxi-stand.level.json` | 40×40 | 1600 | 6 | all | 5 | 65 | %29 | Expert |
| 128 | **No Motorcycles** | `level-2959-sign-no-motorcycles.level.json` | 40×40 | 1600 | 5 | all | 5 | 61 | %29 | Expert |
| 129 | **Cattle Crossing** | `level-2960-sign-cattle-crossing.level.json` | 40×40 | 1600 | 5 | all | 5 | 69 | %29 | Expert |
| 130 | **No Tractors** | `level-2961-sign-no-tractors.level.json` | 40×40 | 1600 | 5 | all | 5 | 65 | %25 | Expert |
| 131 | **No Dangerous Goods** | `level-2962-sign-no-dangerous-goods.level.json` | 40×40 | 1600 | 6 | all | 5 | 61 | %25 | Expert |
| 132 | **Loose Gravel** | `level-2963-sign-loose-gravel.level.json` | 40×40 | 1600 | 5 | all | 5 | 65 | %25 | Expert |
| 133 | **Soft Verge** | `level-2964-sign-soft-verge.level.json` | 40×40 | 1600 | 5 | all | 5 | 66 | %25 | Expert |
| 134 | **No Cycling** | `level-2965-sign-no-bicycles.level.json` | 40×40 | 1600 | 5 | all | 5 | 60 | %21 | Expert |
| 135 | **Bridleway** | `level-2966-sign-bridleway.level.json` | 40×40 | 1600 | 4 | all | 5 | 55 | %21 | Expert |
| 136 | **Quayside** | `level-2967-sign-quayside.level.json` | 40×40 | 1600 | 5 | all | 5 | 60 | %17 | Expert |
| 137 | **Cycle Crossing** | `level-2968-sign-cycle-crossing.level.json` | 40×40 | 1600 | 5 | all | 5 | 69 | %17 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Tripod Total Station, Rotary Laser Level, Mini Concrete Carrier,
  Plate Compactor, Trench Compaction Roller, Rebar Tying Tool, Slipform Paver, Mortar Silo and Pump Line, Light Panel
  Scaffold Cart, Sod Roll Laying Machine, Diaphragm Wall Grab, Ribbed Steel Tunnel Portal, Temporary Sandbag Cofferdam
  Section, Concrete Specimen Compression Press, Roof Insulation Roll Cart, Foundation Corner Waterstop, Spreader Beam
  over a Precast Girder, Spiral Reinforcement Cage, Temporary Underpinning Needle Beams, Concrete Shell over Inflated
  Form, Articulated Facade Lift, Modular Pipe Trench Box, Bolted Formwork Corner, Scissor Stone Block Grab, Mobile
  Panel Storage A-Frame, Wall Formwork with Opposing Tie Rods, Excavation Marks and Stakes, Extending Corridor
  Scaffold, Floating Floor with Felt Underlay, Glass Blocks in a Mortar Panel), `LevelsToBeAdded/`'daki
  `active-theme-expansion-2/construction/`, `active-theme-expansion-3/construction/` ve
  `active-theme-expansion-4/construction/` paketlerinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin
  arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%92); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 64 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Dump Truck** | `level-320-construction-dump-truck.level.json` | 48×48 | 2304 | 8 | all | 5 | 72 | %100 | Easy |
| 2 | **Plate Compactor** | `level-4249-construction-plate-compactor.level.json` | 48×36 | 1728 | 11 | all | 5 | 75 | %100 | Easy |
| 3 | **Articulated Facade Lift** | `level-4266-cn4-articulated-facade-lift.level.json` | 48×36 | 1728 | 9 | all | 5 | 74 | %100 | Easy |
| 4 | **Scissor Stone Block Grab** | `level-4269-cn4-scissor-block-grab.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %100 | Easy |
| 5 | **Bulldozer** | `level-321-construction-bulldozer.level.json` | 48×48 | 2304 | 8 | all | 5 | 70 | %96 | Easy |
| 6 | **Hard Hat** | `level-2599-construction-hard-hat.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %96 | Easy |
| 7 | **Crawler Crane** | `level-3396-construction-crawler-crane.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 8 | **Motor Scraper** | `level-3398-construction-motor-scraper.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 9 | **Mobile Rock Crusher** | `level-3399-construction-mobile-rock-crusher.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %96 | Easy |
| 10 | **Hydraulic Concrete Wall Saw** | `level-3401-construction-hydraulic-concrete-wall-saw.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %96 | Easy |
| 11 | **Asphalt Milling Machine** | `level-3402-construction-asphalt-milling-machine.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 12 | **Ride-On Power Trowel** | `level-3403-construction-ride-on-power-trowel.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %96 | Easy |
| 13 | **Site Compressor Trailer** | `level-3404-construction-site-compressor-trailer.level.json` | 48×36 | 1728 | 11 | all | 5 | 62 | %96 | Easy |
| 14 | **Tripod Total Station** | `level-4246-construction-tripod-total-station.level.json` | 48×36 | 1728 | 15 | all | 5 | 73 | %96 | Easy |
| 15 | **Rotary Laser Level** | `level-4247-construction-rotary-laser-level.level.json` | 48×36 | 1728 | 13 | all | 5 | 66 | %96 | Easy |
| 16 | **Mini Concrete Carrier** | `level-4248-construction-mini-concrete-carrier.level.json` | 48×36 | 1728 | 13 | all | 5 | 67 | %96 | Easy |
| 17 | **Trench Compaction Roller** | `level-4250-construction-trench-roller.level.json` | 48×36 | 1728 | 12 | all | 5 | 75 | %96 | Easy |
| 18 | **Slipform Paver** | `level-4252-construction-slipform-paver.level.json` | 48×36 | 1728 | 12 | all | 5 | 65 | %96 | Easy |
| 19 | **Mortar Silo and Pump Line** | `level-4253-construction-mortar-silo-pump.level.json` | 48×36 | 1728 | 14 | all | 5 | 70 | %96 | Easy |
| 20 | **Light Panel Scaffold Cart** | `level-4254-construction-panel-scaffold-cart.level.json` | 48×36 | 1728 | 12 | all | 5 | 76 | %96 | Easy |
| 21 | **Diaphragm Wall Grab** | `level-4256-ct3-diaphragm-wall-grab.level.json` | 48×36 | 1728 | 13 | all | 5 | 58 | %96 | Easy |
| 22 | **Ribbed Steel Tunnel Portal** | `level-4257-ct3-tunnel-steel-ribs.level.json` | 48×36 | 1728 | 10 | all | 5 | 59 | %96 | Easy |
| 23 | **Temporary Sandbag Cofferdam Section** | `level-4258-ct3-sandbag-cofferdam.level.json` | 48×36 | 1728 | 13 | all | 5 | 74 | %96 | Easy |
| 24 | **Concrete Specimen Compression Press** | `level-4259-ct3-concrete-compression-press.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %96 | Easy |
| 25 | **Roof Insulation Roll Cart** | `level-4260-ct3-roof-insulation-cart.level.json` | 48×36 | 1728 | 14 | all | 5 | 71 | %96 | Easy |
| 26 | **Foundation Corner Waterstop** | `level-4261-ct3-corner-waterstop.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 27 | **Spreader Beam over a Precast Girder** | `level-4262-ct3-precast-beam-spreader.level.json` | 48×36 | 1728 | 14 | all | 5 | 76 | %96 | Easy |
| 28 | **Spiral Reinforcement Cage** | `level-4263-ct3-auger-rebar-cage.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 29 | **Temporary Underpinning Needle Beams** | `level-4264-ct3-underpinning-needle-beams.level.json` | 48×36 | 1728 | 13 | all | 5 | 78 | %96 | Easy |
| 30 | **Concrete Shell over Inflated Form** | `level-4265-ct3-inflated-form-concrete-shell.level.json` | 48×36 | 1728 | 12 | all | 5 | 65 | %96 | Easy |
| 31 | **Modular Pipe Trench Box** | `level-4267-cn4-modular-trench-box.level.json` | 48×36 | 1728 | 13 | all | 5 | 76 | %96 | Easy |
| 32 | **Bolted Formwork Corner** | `level-4268-cn4-bolted-formwork-corner.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 33 | **Mobile Panel Storage A-Frame** | `level-4270-cn4-panel-storage-a-frame.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 34 | **Wall Formwork with Opposing Tie Rods** | `level-4271-cn4-wall-formwork-tie-rods.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 35 | **Excavation Marks and Stakes** | `level-4272-cn4-excavation-paint-stakes.level.json` | 48×36 | 1728 | 8 | all | 5 | 61 | %96 | Easy |
| 36 | **Extending Corridor Scaffold** | `level-4273-cn4-telescoping-corridor-scaffold.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 37 | **Floating Floor with Felt Underlay** | `level-4274-cn4-floating-floor-felt.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 38 | **Glass Blocks in a Mortar Panel** | `level-4275-cn4-glass-block-mortar.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 39 | **Road Roller** | `level-322-construction-road-roller.level.json` | 48×48 | 2304 | 8 | all | 5 | 66 | %92 | Easy |
| 40 | **Jackhammer** | `level-2600-construction-jackhammer.level.json` | 48×36 | 1728 | 6 | all | 5 | 59 | %92 | Easy |
| 41 | **Tunnel Boring Machine** | `level-3397-construction-tunnel-boring-machine.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %92 | Easy |
| 42 | **Vacuum Panel Lifter** | `level-3405-construction-vacuum-panel-lifter.level.json` | 48×36 | 1728 | 13 | all | 5 | 67 | %92 | Easy |
| 43 | **Rebar Tying Tool** | `level-4251-construction-rebar-tying-tool.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %92 | Easy |
| 44 | **Sod Roll Laying Machine** | `level-4255-construction-sod-roll-layer.level.json` | 48×36 | 1728 | 15 | all | 5 | 73 | %92 | Easy |
| 45 | **Forklift** | `level-323-construction-forklift.level.json` | 48×48 | 2304 | 8 | all | 5 | 68 | %88 | Medium |
| 46 | **Scissor Lift** | `level-2601-construction-scissor-lift.level.json` | 48×48 | 2304 | 6 | all | 5 | 73 | %88 | Medium |
| 47 | **Cement Mixer** | `level-324-construction-cement-mixer.level.json` | 48×48 | 2304 | 8 | all | 5 | 67 | %83 | Medium |
| 48 | **Motor Grader** | `level-2602-construction-motor-grader.level.json` | 48×48 | 2304 | 8 | all | 5 | 64 | %83 | Medium |
| 49 | **Wheel Loader** | `level-325-construction-wheel-loader.level.json` | 48×48 | 2304 | 8 | all | 5 | 66 | %79 | Medium |
| 50 | **Pile Driver** | `level-2603-construction-pile-driver.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %79 | Medium |
| 51 | **Pile Load Test Press** | `level-3400-construction-pile-load-test-press.level.json` | 48×36 | 1728 | 13 | all | 5 | 61 | %79 | Medium |
| 52 | **Excavator** | `level-326-construction-excavator.level.json` | 48×48 | 2304 | 8 | sides | 5 | 62 | %75 | Medium |
| 53 | **Trencher** | `level-2604-construction-trencher.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %75 | Medium |
| 54 | **Telehandler** | `level-2605-construction-telehandler.level.json` | 48×48 | 2304 | 8 | all | 5 | 65 | %71 | Medium |
| 55 | **Concrete Pump** | `level-2606-construction-concrete-pump.level.json` | 48×48 | 2304 | 8 | all | 5 | 71 | %71 | Medium |
| 56 | **Backhoe Loader** | `level-327-construction-backhoe-loader.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %67 | Medium |
| 57 | **Drill Rig** | `level-2607-construction-drill-rig.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %62 | Hard |
| 58 | **Wrecking Ball** | `level-2608-construction-wrecking-ball.level.json` | 48×48 | 2304 | 8 | all | 5 | 71 | %62 | Hard |
| 59 | **Skid Steer** | `level-328-construction-skid-steer.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 64 | %58 | Hard |
| 60 | **Cherry Picker** | `level-2609-construction-cherry-picker.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %54 | Hard |
| 61 | **Asphalt Paver** | `level-329-construction-asphalt-paver.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 69 | %50 | Hard |
| 62 | **Scaffolding** | `level-2610-construction-scaffolding.level.json` | 48×48 | 2304 | 10 | all | 5 | 74 | %46 | Hard |
| 63 | **Mobile Crane** | `level-330-construction-mobile-crane.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 66 | %42 | Expert |
| 64 | **Tower Crane** | `level-331-construction-tower-crane.level.json` | 48×48 | 2304 | 9 | all | 5 | 70 | %38 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Garden Eel Colony, Ocean Sunfish, Sea Angel, Marine Tube Worm,
  Vampire Squid, Sea Fan Coral, Giant Deep-Sea Isopod, Iridescent Comb Jelly, Clown Triggerfish, Pelican Eel,
  Red-Crested Oarfish, Lumpsucker Ventral Suction Disc, Atlantic Flying Fish, Giant Clam Wavy Mantle, Two-Anemone
  Pom-Pom Crab, Wide-Headed Hammerhead Shark, Parrotfish Fused Dental Beak, Frilled Siphonophore Colony, Long-Legged
  Japanese Spider Crab, Walking Batfish, Blue Rings on an Octopus, Red Handfish with Handlike Fins, Thresher Shark's
  Long Upper Tail, Red Mullet with Two Barbels, Spotted Flamingo Tongue Snail, Unicornfish with a Forehead Horn,
  Jawfish Peeking from a Burrow, Sea Grape Tunicates with Two Siphons, Purple-and-Cream Feather Star, Glass Squid in
  Transparent Profile), `LevelsToBeAdded/`'daki `active-theme-expansion-2/sea-life/`,
  `active-theme-expansion-3/sea-life/` ve `active-theme-expansion-4/sea-life/` paketlerinden; dosyaları raftakilerden
  sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%75); eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 64 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Starfish** | `level-332-sea-starfish.level.json` | 48×48 | 2304 | 5 | all | 5 | 72 | %100 | Easy |
| 2 | **Jellyfish** | `level-333-sea-jellyfish.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %100 | Easy |
| 3 | **Leafy Seadragon** | `level-3407-sea-leafy-seadragon.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %100 | Easy |
| 4 | **Sea Angel** | `level-4278-sea-sea-angel.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %100 | Easy |
| 5 | **Marine Tube Worm** | `level-4279-sea-marine-tube-worm.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %100 | Easy |
| 6 | **Sea Fan Coral** | `level-4281-sea-sea-fan-coral.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %100 | Easy |
| 7 | **Atlantic Flying Fish** | `level-4288-sl3-atlantic-flyingfish.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %100 | Easy |
| 8 | **Frilled Siphonophore Colony** | `level-4293-sl3-siphonophore-colony.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %100 | Easy |
| 9 | **Thresher Shark's Long Upper Tail** | `level-4298-sl4-thresher-shark-tail.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %100 | Easy |
| 10 | **Jawfish Peeking from a Burrow** | `level-4302-sl4-jawfish-rock-burrow.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %100 | Easy |
| 11 | **Purple-and-Cream Feather Star** | `level-4304-sl4-banded-feather-star.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %100 | Easy |
| 12 | **Sea Urchin** | `level-2611-sea-urchin.level.json` | 48×48 | 2304 | 5 | all | 5 | 65 | %96 | Easy |
| 13 | **Crab** | `level-334-sea-crab.level.json` | 48×48 | 2304 | 7 | all | 5 | 64 | %96 | Easy |
| 14 | **Cuttlefish** | `level-3406-sea-cuttlefish.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 15 | **Sea Cucumber** | `level-3408-sea-sea-cucumber.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 16 | **Lionfish** | `level-3409-sea-lionfish.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 17 | **Balloon Jellyfish** | `level-3410-sea-balloon-jellyfish.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 18 | **Nautilus** | `level-3412-sea-nautilus.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 19 | **Mantis Shrimp** | `level-3413-sea-mantis-shrimp.level.json` | 48×36 | 1728 | 14 | all | 5 | 62 | %96 | Easy |
| 20 | **Sand Dollar** | `level-3414-sea-sand-dollar.level.json` | 48×36 | 1728 | 5 | all | 5 | 60 | %96 | Easy |
| 21 | **Boxfish** | `level-3415-sea-boxfish.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 22 | **Garden Eel Colony** | `level-4276-sea-garden-eel-colony.level.json` | 48×36 | 1728 | 9 | all | 5 | 59 | %96 | Easy |
| 23 | **Ocean Sunfish** | `level-4277-sea-ocean-sunfish.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 24 | **Vampire Squid** | `level-4280-sea-vampire-squid.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 25 | **Giant Deep-Sea Isopod** | `level-4282-sea-giant-deep-sea-isopod.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 26 | **Clown Triggerfish** | `level-4284-sea-clown-triggerfish.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 27 | **Pelican Eel** | `level-4285-sea-pelican-eel.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 28 | **Red-Crested Oarfish** | `level-4286-sl3-oarfish-red-crest.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 29 | **Lumpsucker Ventral Suction Disc** | `level-4287-sl3-lumpsucker-suction-disc.level.json` | 48×36 | 1728 | 14 | all | 5 | 72 | %96 | Easy |
| 30 | **Giant Clam Wavy Mantle** | `level-4289-sl3-giant-clam-mantle.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 31 | **Two-Anemone Pom-Pom Crab** | `level-4290-sl3-pom-pom-crab.level.json` | 48×36 | 1728 | 13 | all | 5 | 70 | %96 | Easy |
| 32 | **Wide-Headed Hammerhead Shark** | `level-4291-sl3-hammerhead-shark.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 33 | **Parrotfish Fused Dental Beak** | `level-4292-sl3-parrotfish-fused-beak.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 34 | **Long-Legged Japanese Spider Crab** | `level-4294-sl3-giant-spider-crab.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 35 | **Walking Batfish** | `level-4295-sl3-walking-batfish.level.json` | 48×36 | 1728 | 11 | all | 5 | 61 | %96 | Easy |
| 36 | **Red Handfish with Handlike Fins** | `level-4297-sl4-red-handfish-fins.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 37 | **Red Mullet with Two Barbels** | `level-4299-sl4-red-mullet-two-barbels.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 38 | **Spotted Flamingo Tongue Snail** | `level-4300-sl4-flamingo-tongue-mantle.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 39 | **Unicornfish with a Forehead Horn** | `level-4301-sl4-unicornfish-forehead-horn.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 40 | **Sea Grape Tunicates with Two Siphons** | `level-4303-sl4-sea-grape-two-siphons.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 41 | **Glass Squid in Transparent Profile** | `level-4305-sl4-glass-squid-gut-profile.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %96 | Easy |
| 42 | **Sea Slug** | `level-2612-sea-slug.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %92 | Easy |
| 43 | **Horseshoe Crab** | `level-3411-sea-horseshoe-crab.level.json` | 48×36 | 1728 | 10 | all | 5 | 75 | %92 | Easy |
| 44 | **Blue Rings on an Octopus** | `level-4296-sl4-blue-ringed-octopus-spots.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %92 | Easy |
| 45 | **Seahorse** | `level-335-sea-seahorse.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %88 | Medium |
| 46 | **Clam** | `level-2613-sea-clam.level.json` | 48×48 | 2304 | 7 | all | 5 | 62 | %88 | Medium |
| 47 | **Pufferfish** | `level-336-sea-pufferfish.level.json` | 48×48 | 2304 | 8 | all | 5 | 62 | %83 | Medium |
| 48 | **Manatee** | `level-2614-sea-manatee.level.json` | 48×48 | 2304 | 7 | all | 5 | 68 | %83 | Medium |
| 49 | **Octopus** | `level-337-sea-octopus.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 59 | %79 | Medium |
| 50 | **Walrus** | `level-2615-sea-walrus.level.json` | 48×48 | 2304 | 8 | all | 5 | 67 | %79 | Medium |
| 51 | **Dolphin** | `level-338-sea-dolphin.level.json` | 48×48 | 2304 | 8 | all | 5 | 74 | %75 | Medium |
| 52 | **Sea Turtle** | `level-2616-sea-turtle.level.json` | 48×48 | 2304 | 8 | all | 5 | 70 | %75 | Medium |
| 53 | **Iridescent Comb Jelly** | `level-4283-sea-iridescent-comb-jelly.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %75 | Medium |
| 54 | **Anglerfish** | `level-2617-sea-anglerfish.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 71 | %71 | Medium |
| 55 | **Swordfish** | `level-2618-sea-swordfish.level.json` | 48×48 | 2304 | 9 | all | 5 | 66 | %71 | Medium |
| 56 | **Whale** | `level-339-sea-whale.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 63 | %67 | Medium |
| 57 | **Sea Otter** | `level-2619-sea-otter.level.json` | 48×48 | 2304 | 9 | sides | 5 | 67 | %67 | Medium |
| 58 | **Sea Anemone** | `level-2620-sea-anemone.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %62 | Hard |
| 59 | **Shark** | `level-340-sea-shark.level.json` | 48×48 | 2304 | 8 | sides | 5 | 73 | %58 | Hard |
| 60 | **Hermit Crab** | `level-2621-sea-hermit-crab.level.json` | 48×48 | 2304 | 9 | sides | 5 | 74 | %58 | Hard |
| 61 | **Stingray** | `level-341-sea-stingray.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %50 | Hard |
| 62 | **Moray Eel** | `level-2622-sea-moray-eel.level.json` | 48×48 | 2304 | 9 | all | 5 | 74 | %50 | Hard |
| 63 | **Lobster** | `level-342-sea-lobster.level.json` | 48×48 | 2304 | 7 | all | 5 | 71 | %42 | Expert |
| 64 | **Squid** | `level-343-sea-squid.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 78 | %38 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Protostar Bipolar Outflow, Gaps in a Protoplanetary Disk,
  Wolf–Rayet Wind Bubble, White Dwarf Cooling Track, Interstellar Bow Shock, Supernova Remnant Shock Shell, Tidal-Tail
  Galaxy, Edge-On Dust-Lane Galaxy, Galaxy Cluster Filament Network, Hertzsprung–Russell Main Sequence, Magnetar
  Magnetic Field Arcs, Stellar Stream from a Globular Cluster, Oblate Fast-Rotating Star, Stellar Spot Rotation
  Sequence, Herbig-Haro Glowing Knots, X-Shaped Radio Galaxy Lobes, Interstellar Absorption Spectrum, Brown Dwarf
  Cloud Bands, Cat's Eye Nebula Shells, Cellular Solar Granulation, Chromospheric Prominence Loop, Two Minima of an
  Eclipsing Binary, Cepheid Brightness Curve, Kilonova Ejecta Layers, Crab Nebula Filaments, Lyman-Alpha Absorption
  Forest, Radial Filaments of a Sunspot, Barred Spiral Galaxy, Microwave Background Temperature Map, Three Asteroid
  Occultation Chords), `LevelsToBeAdded/`'daki `active-theme-expansion-2/space/`, `active-theme-expansion-3/space/` ve
  `active-theme-expansion-4/space/` paketlerinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%46); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 64 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Shooting Star** | `level-344-space-shooting-star.level.json` | 48×48 | 2304 | 4 | all | 5 | 71 | %100 | Easy |
| 2 | **Brown Dwarf Cloud Bands** | `level-4323-sp3-brown-dwarf-cloud-bands.level.json` | 48×36 | 1728 | 13 | all | 5 | 71 | %100 | Easy |
| 3 | **Barred Spiral Galaxy** | `level-4333-sp4-barred-spiral-galaxy.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %100 | Easy |
| 4 | **Comet** | `level-345-space-comet.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %96 | Easy |
| 5 | **Asteroid** | `level-2623-space-asteroid.level.json` | 48×48 | 2304 | 5 | all | 5 | 63 | %96 | Easy |
| 6 | **Binary Star** | `level-3416-space-binary-star.level.json` | 48×36 | 1728 | 9 | all | 5 | 74 | %96 | Easy |
| 7 | **Ring Nebula Shell** | `level-3417-space-ring-nebula-shell.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %96 | Easy |
| 8 | **Spiral Galaxy Pair** | `level-3418-space-spiral-galaxy-pair.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %96 | Easy |
| 9 | **Binary Asteroid** | `level-3422-space-binary-asteroid.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %96 | Easy |
| 10 | **Galactic Arm Gaps** | `level-3423-space-galactic-arm-gaps.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 11 | **Double Shadow Transit** | `level-3425-space-double-shadow-transit.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 12 | **Wolf–Rayet Wind Bubble** | `level-4308-space-wolf-rayet-wind-bubble.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 13 | **White Dwarf Cooling Track** | `level-4309-space-white-dwarf-cooling-track.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 14 | **Supernova Remnant Shock Shell** | `level-4311-space-supernova-shock-shell.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 15 | **Tidal-Tail Galaxy** | `level-4312-space-tidal-tail-galaxy.level.json` | 48×36 | 1728 | 13 | all | 5 | 72 | %96 | Easy |
| 16 | **Edge-On Dust-Lane Galaxy** | `level-4313-space-edge-on-dust-lane.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 17 | **Galaxy Cluster Filament Network** | `level-4314-space-galaxy-cluster-filaments.level.json` | 48×36 | 1728 | 11 | all | 5 | 61 | %96 | Easy |
| 18 | **Hertzsprung–Russell Main Sequence** | `level-4315-space-hr-main-sequence.level.json` | 48×36 | 1728 | 13 | all | 5 | 73 | %96 | Easy |
| 19 | **Stellar Stream from a Globular Cluster** | `level-4317-sp3-globular-tidal-stream.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 20 | **Oblate Fast-Rotating Star** | `level-4318-sp3-oblate-fast-rotator.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 21 | **Stellar Spot Rotation Sequence** | `level-4319-sp3-starspot-rotation.level.json` | 48×36 | 1728 | 11 | all | 5 | 63 | %96 | Easy |
| 22 | **Herbig-Haro Glowing Knots** | `level-4320-sp3-herbig-haro-knots.level.json` | 48×36 | 1728 | 12 | all | 6 | 61 | %96 | Easy |
| 23 | **X-Shaped Radio Galaxy Lobes** | `level-4321-sp3-x-shaped-radio-lobes.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 24 | **Cellular Solar Granulation** | `level-4325-sp3-solar-granulation.level.json` | 48×36 | 1728 | 5 | all | 5 | 59 | %96 | Easy |
| 25 | **Chromospheric Prominence Loop** | `level-4326-sp4-chromospheric-prominence.level.json` | 48×36 | 1728 | 6 | all | 5 | 62 | %96 | Easy |
| 26 | **Two Minima of an Eclipsing Binary** | `level-4327-sp4-eclipsing-binary-light-curve.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %96 | Easy |
| 27 | **Kilonova Ejecta Layers** | `level-4329-sp4-kilonova-ejecta-layers.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 28 | **Crab Nebula Filaments** | `level-4330-sp4-crab-nebula-filaments.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 29 | **Radial Filaments of a Sunspot** | `level-4332-sp4-sunspot-penumbra.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %96 | Easy |
| 30 | **Microwave Background Temperature Map** | `level-4334-sp4-microwave-temperature-map.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 31 | **Space Rocket** | `level-346-space-rocket.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %92 | Easy |
| 32 | **Black Hole** | `level-2624-space-black-hole.level.json` | 48×48 | 2304 | 5 | all | 5 | 62 | %92 | Easy |
| 33 | **Star Formation Ring** | `level-3419-space-star-formation-ring.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %92 | Easy |
| 34 | **Interstellar Dust Pillars** | `level-3421-space-interstellar-dust-pillars.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %92 | Easy |
| 35 | **Magnetar Magnetic Field Arcs** | `level-4316-sp3-magnetar-field-arcs.level.json` | 48×36 | 1728 | 13 | all | 6 | 72 | %92 | Easy |
| 36 | **Interstellar Absorption Spectrum** | `level-4322-sp3-interstellar-absorption-spectrum.level.json` | 48×36 | 1728 | 13 | all | 6 | 62 | %92 | Easy |
| 37 | **Cat's Eye Nebula Shells** | `level-4324-sp3-cats-eye-shells.level.json` | 48×36 | 1728 | 13 | all | 5 | 62 | %92 | Easy |
| 38 | **Lyman-Alpha Absorption Forest** | `level-4331-sp4-lyman-alpha-forest.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %92 | Easy |
| 39 | **Three Asteroid Occultation Chords** | `level-4335-sp4-asteroid-occultation-chords.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %92 | Easy |
| 40 | **UFO** | `level-347-space-ufo.level.json` | 48×48 | 2304 | 8 | all | 5 | 69 | %88 | Medium |
| 41 | **Solar Eclipse** | `level-2625-space-solar-eclipse.level.json` | 48×48 | 2304 | 6 | all | 5 | 73 | %88 | Medium |
| 42 | **Cepheid Brightness Curve** | `level-4328-sp4-cepheid-asymmetric-curve.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %88 | Medium |
| 43 | **Satellite** | `level-348-space-satellite.level.json` | 48×48 | 2304 | 9 | all | 5 | 69 | %83 | Medium |
| 44 | **Nebula** | `level-2626-space-nebula.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %83 | Medium |
| 45 | **Alien** | `level-349-space-alien.level.json` | 48×36 | 1728 | 7 | all | 5 | 63 | %79 | Medium |
| 46 | **Pulsar** | `level-2627-space-pulsar.level.json` | 48×36 | 1728 | 6 | all | 5 | 61 | %79 | Medium |
| 47 | **Telescope** | `level-350-space-telescope.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %75 | Medium |
| 48 | **Supernova** | `level-2628-space-supernova.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %75 | Medium |
| 49 | **Gaps in a Protoplanetary Disk** | `level-4307-space-protoplanetary-disk-gaps.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %75 | Medium |
| 50 | **Wormhole** | `level-2629-space-wormhole.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %71 | Medium |
| 51 | **Star Cluster** | `level-2630-space-star-cluster.level.json` | 48×48 | 2304 | 7 | all | 5 | 74 | %71 | Medium |
| 52 | **Gravitational Lens** | `level-3420-space-gravitational-lens.level.json` | 48×36 | 1728 | 10 | all | 5 | 58 | %71 | Medium |
| 53 | **Polar Orbits** | `level-3424-space-polar-orbits.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %71 | Medium |
| 54 | **Astronaut** | `level-351-space-astronaut.level.json` | 48×48 | 2304 | 10 | all | 5 | 68 | %67 | Medium |
| 55 | **Space Helmet** | `level-2631-space-helmet.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %62 | Hard |
| 56 | **Radio Telescope** | `level-2632-space-radio-telescope.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %62 | Hard |
| 57 | **Interstellar Bow Shock** | `level-4310-space-interstellar-bow-shock.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %62 | Hard |
| 58 | **Rover** | `level-352-space-rover.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 67 | %58 | Hard |
| 59 | **Exoplanet** | `level-2633-space-exoplanet.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %54 | Hard |
| 60 | **Space Shuttle** | `level-353-space-shuttle.level.json` | 48×48 | 2304 | 8 | all | 5 | 65 | %50 | Hard |
| 61 | **Moon Base** | `level-2634-space-moon-base.level.json` | 48×48 | 2304 | 9 | all | 5 | 74 | %46 | Hard |
| 62 | **Protostar Bipolar Outflow** | `level-4306-space-protostar-bipolar-outflow.level.json` | 48×36 | 1728 | 13 | all | 5 | 68 | %46 | Hard |
| 63 | **Space Station** | `level-354-space-station.level.json` | 48×48 | 2304 | 9 | all | 5 | 66 | %42 | Expert |
| 64 | **Galaxy** | `level-355-space-galaxy.level.json` | 48×48 | 2304 | 8 | all | 5 | 73 | %38 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Black Mulberry, Cornelian Cherry, Indian Jujube Cluster, Rosehip
  Branch, Kumquat, Jackfruit Wedge, Buddha's Hand Citron, Feijoa Section, Black Sapote, Marula Fruit, Pepino Melon
  Cross-Section, Longan with an Exposed Dark Seed, Mamey Sapote with Salmon Flesh, Jabuticaba on the Trunk, Spiny Gac
  Fruit in Cross-Section, Bell-Shaped Red Water Apple, Cupuacu Fruit and Creamy Pulp, Pebbled Noni Fruit, Strawberry
  Tree Fruit Cluster, Goldenberry with an Open Husk, Santol with White Segments, Safou with a Green Inner Rim,
  Sapodilla with Glossy Black Seeds, Bilimbi with Its Star-Shaped Cross-Section, Pawpaw with Broad Dark Seeds,
  Bacuri's Thick Shell and White Sections, Pitomba with a Cracked Shell, Acai Berry Cluster, Breadfruit with Its Long
  Core, Tamarillo with Two Dark Seed Chambers), `LevelsToBeAdded/`'daki `active-theme-expansion-2/fruits/`,
  `active-theme-expansion-3/fruits/` ve `active-theme-expansion-4/fruits/` paketlerinden; dosyaları raftakilerden
  sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %96–%71); eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 64 bölüm.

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
| 13 | **Black Mulberry** | `level-3966-fruit-black-mulberry.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %96 | Easy |
| 14 | **Indian Jujube Cluster** | `level-3968-fruit-indian-jujube.level.json` | 48×36 | 1728 | 13 | all | 5 | 75 | %96 | Easy |
| 15 | **Rosehip Branch** | `level-3969-fruit-rosehip-branch.level.json` | 48×36 | 1728 | 12 | all | 5 | 64 | %96 | Easy |
| 16 | **Kumquat** | `level-3970-fruit-kumquat.level.json` | 48×36 | 1728 | 12 | all | 5 | 64 | %96 | Easy |
| 17 | **Jackfruit Wedge** | `level-3971-fruit-jackfruit-wedge.level.json` | 48×36 | 1728 | 11 | all | 5 | 63 | %96 | Easy |
| 18 | **Buddha's Hand Citron** | `level-3972-fruit-buddhas-hand-citron.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %96 | Easy |
| 19 | **Feijoa Section** | `level-3973-fruit-feijoa-section.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 20 | **Pepino Melon Cross-Section** | `level-3976-fr3-pepino-cut.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 21 | **Longan with an Exposed Dark Seed** | `level-3977-fr3-longan-dark-seed.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 22 | **Mamey Sapote with Salmon Flesh** | `level-3978-fr3-mamey-sapote.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 23 | **Jabuticaba on the Trunk** | `level-3979-fr3-jabuticaba-tree.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 24 | **Spiny Gac Fruit in Cross-Section** | `level-3980-fr3-gac-spiny-cut.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 25 | **Bell-Shaped Red Water Apple** | `level-3981-fr3-rose-apple.level.json` | 48×36 | 1728 | 13 | all | 5 | 65 | %96 | Easy |
| 26 | **Cupuacu Fruit and Creamy Pulp** | `level-3982-fr3-cupuacu-split.level.json` | 48×36 | 1728 | 9 | all | 5 | 74 | %96 | Easy |
| 27 | **Pebbled Noni Fruit** | `level-3983-fr3-noni-pebbled-skin.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 28 | **Strawberry Tree Fruit Cluster** | `level-3984-fr3-arbutus-cluster.level.json` | 48×36 | 1728 | 12 | all | 5 | 64 | %96 | Easy |
| 29 | **Goldenberry with an Open Husk** | `level-3985-fr3-goldenberry-husk.level.json` | 48×36 | 1728 | 14 | all | 5 | 61 | %96 | Easy |
| 30 | **Santol with White Segments** | `level-3986-fr4-santol-white-segments.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %96 | Easy |
| 31 | **Safou with a Green Inner Rim** | `level-3987-fr4-safou-green-rim.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 32 | **Sapodilla with Glossy Black Seeds** | `level-3988-fr4-sapodilla-glossy-seeds.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %96 | Easy |
| 33 | **Bilimbi with Its Star-Shaped Cross-Section** | `level-3989-fr4-bilimbi-ridged-star-cut.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %96 | Easy |
| 34 | **Pawpaw with Broad Dark Seeds** | `level-3990-fr4-pawpaw-dark-seeds.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %96 | Easy |
| 35 | **Bacuri's Thick Shell and White Sections** | `level-3991-fr4-bacuri-thick-shell.level.json` | 48×36 | 1728 | 9 | all | 5 | 61 | %96 | Easy |
| 36 | **Pitomba with a Cracked Shell** | `level-3992-fr4-pitomba-cracking-shell.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %96 | Easy |
| 37 | **Acai Berry Cluster** | `level-3993-fr4-acai-berry-branch.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 38 | **Breadfruit with Its Long Core** | `level-3994-fr4-breadfruit-long-core.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 39 | **Tamarillo with Two Dark Seed Chambers** | `level-3995-fr4-tamarillo-seed-chambers.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 40 | **Cherry** | `level-357-fruit-cherry.level.json` | 36×36 | 1296 | 6 | all | 5 | 66 | %92 | Easy |
| 41 | **Redcurrant** | `level-3340-fruit-redcurrant.level.json` | 36×36 | 1296 | 9 | all | 5 | 65 | %92 | Easy |
| 42 | **Marula Fruit** | `level-3975-fruit-marula.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %92 | Easy |
| 43 | **Lemon** | `level-358-fruit-lemon.level.json` | 36×36 | 1296 | 5 | bottom | 5 | 67 | %88 | Medium |
| 44 | **Grapefruit** | `level-2480-fruit-grapefruit.level.json` | 36×36 | 1296 | 5 | all | 5 | 60 | %88 | Medium |
| 45 | **Orange** | `level-359-fruit-orange.level.json` | 36×36 | 1296 | 8 | all | 5 | 59 | %83 | Medium |
| 46 | **Pear** | `level-360-fruit-pear.level.json` | 36×36 | 1296 | 6 | all | 5 | 57 | %79 | Medium |
| 47 | **Papaya** | `level-2481-fruit-papaya.level.json` | 36×36 | 1296 | 6 | all | 5 | 54 | %79 | Medium |
| 48 | **Banana** | `level-361-fruit-banana.level.json` | 36×36 | 1296 | 6 | all | 5 | 61 | %75 | Medium |
| 49 | **Cornelian Cherry** | `level-3967-fruit-cornelian-cherry.level.json` | 48×36 | 1728 | 13 | all | 5 | 75 | %75 | Medium |
| 50 | **Raspberry** | `level-2482-fruit-raspberry.level.json` | 36×36 | 1296 | 6 | all | 5 | 58 | %71 | Medium |
| 51 | **Persimmon** | `level-2483-fruit-persimmon.level.json` | 36×36 | 1296 | 6 | all | 5 | 61 | %71 | Medium |
| 52 | **Black Sapote** | `level-3974-fruit-black-sapote.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %71 | Medium |
| 53 | **Peach** | `level-362-fruit-peach.level.json` | 36×36 | 1296 | 9 | all | 5 | 62 | %67 | Medium |
| 54 | **Dragon Fruit** | `level-2484-fruit-dragon-fruit.level.json` | 36×36 | 1296 | 6 | all | 5 | 60 | %62 | Hard |
| 55 | **Blackberry** | `level-2485-fruit-blackberry.level.json` | 36×36 | 1296 | 6 | all | 5 | 55 | %62 | Hard |
| 56 | **Kiwi** | `level-363-fruit-kiwi.level.json` | 36×36 | 1296 | 8 | all | 5 | 67 | %58 | Hard |
| 57 | **Lychee** | `level-2486-fruit-lychee.level.json` | 36×36 | 1296 | 6 | all | 5 | 59 | %54 | Hard |
| 58 | **Plum** | `level-2487-fruit-plum.level.json` | 36×36 | 1296 | 7 | all | 5 | 62 | %54 | Hard |
| 59 | **Grapes** | `level-364-fruit-grapes.level.json` | 36×36 | 1296 | 7 | all | 5 | 69 | %50 | Hard |
| 60 | **Fig** | `level-2488-fruit-fig.level.json` | 36×36 | 1296 | 7 | all | 5 | 64 | %46 | Hard |
| 61 | **Passion Fruit** | `level-2489-fruit-passion-fruit.level.json` | 36×36 | 1296 | 7 | all | 5 | 70 | %46 | Hard |
| 62 | **Pineapple** | `level-365-fruit-pineapple.level.json` | 36×36 | 1296 | 6 | all | 5 | 67 | %42 | Expert |
| 63 | **Apricot** | `level-2490-fruit-apricot.level.json` | 36×36 | 1296 | 8 | all | 5 | 57 | %38 | Expert |
| 64 | Watermelon | `level-10-watermelon.level.json` | 46×35 | 1610 | 5 | bottom | 5 | 62 | %33 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Purple Yam, Asparagus Pea, Purple Asparagus Tips, Speckled Dry
  Beans, Red Endive, Baby Bok Choy, Samphire, Winter Melon Wedge, Bamboo Shoot, Squash Blossom Bunch, Chioggia Beet
  Rings, Luffa Fiber Window, Winged Bean Four-Ridged Pods, Bitter Melon Scalloped Section, Purple Tomatillo Open Husk,
  Long Black Radish White Core, Komatsuna Leaf Bunch, Star-Shaped Pattypan Squash, Striped Melothria Fruits, Fresh
  Lotus Root Air Channels, Red-Stem Vegetable Amaranth, Fresh Fava Beans and White Skins, Chayote Half with a Flat
  Seed, Water Chestnut with a Dark Rim, Spaghetti Squash and Pulled Strands, Deeply Toothed Mizuna Leaf, Wasabi
  Rhizome with Leaf Scars, Two Layered Tatsoi Rosettes, Indigo Potato Slice with Yellow Flesh, Forked Salsify Roots),
  `LevelsToBeAdded/`'daki `active-theme-expansion-2/vegetables/`, `active-theme-expansion-3/vegetables/` ve
  `active-theme-expansion-4/vegetables/` paketlerinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%92); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 64 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Tomato** | `level-366-vegetable-tomato.level.json` | 36×36 | 1296 | 6 | all | 5 | 69 | %100 | Easy |
| 2 | **Okra** | `level-3429-vegetable-okra.level.json` | 36×36 | 1296 | 8 | all | 5 | 68 | %100 | Easy |
| 3 | **Purple Sweet Potato** | `level-3433-vegetable-purple-sweet-potato.level.json` | 36×36 | 1296 | 7 | all | 5 | 68 | %100 | Easy |
| 4 | **Purple Asparagus Tips** | `level-4338-vegetable-purple-asparagus-tips.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %100 | Easy |
| 5 | **Samphire** | `level-4342-vegetable-samphire.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %100 | Easy |
| 6 | **Komatsuna Leaf Bunch** | `level-4352-vg3-komatsuna-bunch.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %100 | Easy |
| 7 | **Striped Melothria Fruits** | `level-4354-vg3-striped-melothria.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %100 | Easy |
| 8 | **Deeply Toothed Mizuna Leaf** | `level-4361-ve4-mizuna-deep-toothed-leaf.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %100 | Easy |
| 9 | **Carrot** | `level-367-vegetable-carrot.level.json` | 36×36 | 1296 | 6 | all | 5 | 54 | %96 | Easy |
| 10 | **Asparagus** | `level-2635-vegetable-asparagus.level.json` | 36×36 | 1296 | 5 | all | 5 | 66 | %96 | Easy |
| 11 | **Kohlrabi** | `level-3426-vegetable-kohlrabi.level.json` | 36×36 | 1296 | 7 | all | 5 | 58 | %96 | Easy |
| 12 | **Romanesco** | `level-3427-vegetable-romanesco.level.json` | 36×36 | 1296 | 8 | all | 5 | 54 | %96 | Easy |
| 13 | **Swiss Chard** | `level-3428-vegetable-swiss-chard.level.json` | 36×36 | 1296 | 9 | all | 5 | 71 | %96 | Easy |
| 14 | **Fennel Bulb** | `level-3430-vegetable-fennel-bulb.level.json` | 36×36 | 1296 | 8 | all | 5 | 53 | %96 | Easy |
| 15 | **Jerusalem Artichoke** | `level-3431-vegetable-jerusalem-artichoke.level.json` | 36×36 | 1296 | 8 | all | 5 | 59 | %96 | Easy |
| 16 | **Watercress** | `level-3432-vegetable-watercress.level.json` | 36×36 | 1296 | 8 | all | 5 | 63 | %96 | Easy |
| 17 | **Celeriac Cross-Section** | `level-3434-vegetable-celeriac-cross-section.level.json` | 36×36 | 1296 | 7 | all | 5 | 63 | %96 | Easy |
| 18 | **Turnip Greens Bunch** | `level-3435-vegetable-turnip-greens-bunch.level.json` | 36×36 | 1296 | 8 | all | 5 | 72 | %96 | Easy |
| 19 | **Purple Yam** | `level-4336-vegetable-purple-yam.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 20 | **Asparagus Pea** | `level-4337-vegetable-asparagus-pea.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 21 | **Speckled Dry Beans** | `level-4339-vegetable-speckled-dry-beans.level.json` | 48×36 | 1728 | 10 | all | 5 | 59 | %96 | Easy |
| 22 | **Red Endive** | `level-4340-vegetable-red-endive.level.json` | 48×36 | 1728 | 9 | all | 5 | 60 | %96 | Easy |
| 23 | **Baby Bok Choy** | `level-4341-vegetable-baby-bok-choy.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 24 | **Winter Melon Wedge** | `level-4343-vegetable-winter-melon-wedge.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 25 | **Bamboo Shoot** | `level-4344-vegetable-bamboo-shoots.level.json` | 48×36 | 1728 | 8 | all | 5 | 73 | %96 | Easy |
| 26 | **Chioggia Beet Rings** | `level-4346-vg3-chioggia-beet-rings.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 27 | **Luffa Fiber Window** | `level-4347-vg3-luffa-fiber-window.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 28 | **Winged Bean Four-Ridged Pods** | `level-4348-vg3-winged-bean-pods.level.json` | 48×36 | 1728 | 8 | all | 5 | 74 | %96 | Easy |
| 29 | **Bitter Melon Scalloped Section** | `level-4349-vg3-bitter-melon-scallop.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 30 | **Long Black Radish White Core** | `level-4351-vg3-black-radish-white-core.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 31 | **Star-Shaped Pattypan Squash** | `level-4353-vg3-pattypan-squash-star.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 32 | **Fresh Lotus Root Air Channels** | `level-4355-vg3-lotus-root-holes.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 33 | **Red-Stem Vegetable Amaranth** | `level-4356-ve4-red-stem-amaranth.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 34 | **Fresh Fava Beans and White Skins** | `level-4357-ve4-fresh-fava-bean-membranes.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %96 | Easy |
| 35 | **Chayote Half with a Flat Seed** | `level-4358-ve4-chayote-flat-seed.level.json` | 48×36 | 1728 | 9 | all | 5 | 58 | %96 | Easy |
| 36 | **Water Chestnut with a Dark Rim** | `level-4359-ve4-water-chestnut-dark-rim.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 37 | **Spaghetti Squash and Pulled Strands** | `level-4360-ve4-spaghetti-squash-pulled-strands.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 38 | **Wasabi Rhizome with Leaf Scars** | `level-4362-ve4-leaf-scarred-wasabi-rhizome.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %96 | Easy |
| 39 | **Two Layered Tatsoi Rosettes** | `level-4363-ve4-two-tatsoi-rosettes.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %96 | Easy |
| 40 | **Indigo Potato Slice with Yellow Flesh** | `level-4364-ve4-indigo-potato-yellow-core.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %96 | Easy |
| 41 | **Forked Salsify Roots** | `level-4365-ve4-forked-salsify-roots.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 42 | **Potato** | `level-368-vegetable-potato.level.json` | 36×36 | 1296 | 5 | all | 5 | 57 | %92 | Easy |
| 43 | **Cabbage** | `level-2636-vegetable-cabbage.level.json` | 36×36 | 1296 | 5 | all | 5 | 59 | %92 | Easy |
| 44 | **Squash Blossom Bunch** | `level-4345-vegetable-squash-blossom-bunch.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %92 | Easy |
| 45 | **Purple Tomatillo Open Husk** | `level-4350-vg3-purple-tomatillo-husk.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %92 | Easy |
| 46 | **Onion** | `level-369-vegetable-onion.level.json` | 36×36 | 1296 | 6 | all | 5 | 55 | %88 | Medium |
| 47 | **Zucchini** | `level-2637-vegetable-zucchini.level.json` | 36×36 | 1296 | 6 | all | 5 | 63 | %88 | Medium |
| 48 | **Radish** | `level-370-vegetable-radish.level.json` | 36×36 | 1296 | 8 | all | 5 | 56 | %83 | Medium |
| 49 | **Beetroot** | `level-2638-vegetable-beetroot.level.json` | 36×36 | 1296 | 6 | all | 5 | 56 | %83 | Medium |
| 50 | **Pepper** | `level-371-vegetable-pepper.level.json` | 36×36 | 1296 | 7 | all | 5 | 64 | %79 | Medium |
| 51 | **Lettuce** | `level-2639-vegetable-lettuce.level.json` | 36×36 | 1296 | 6 | all | 5 | 63 | %79 | Medium |
| 52 | **Cucumber** | `level-372-vegetable-cucumber.level.json` | 36×36 | 1296 | 6 | all | 5 | 60 | %75 | Medium |
| 53 | **Cauliflower** | `level-2640-vegetable-cauliflower.level.json` | 36×36 | 1296 | 6 | all | 5 | 67 | %75 | Medium |
| 54 | **Brussels Sprouts** | `level-2641-vegetable-brussels-sprouts.level.json` | 36×36 | 1296 | 6 | all | 5 | 61 | %71 | Medium |
| 55 | **Artichoke** | `level-2642-vegetable-artichoke.level.json` | 36×36 | 1296 | 7 | all | 5 | 56 | %71 | Medium |
| 56 | **Eggplant** | `level-373-vegetable-eggplant.level.json` | 36×36 | 1296 | 6 | all | 5 | 68 | %67 | Medium |
| 57 | **Celery** | `level-2643-vegetable-celery.level.json` | 36×36 | 1296 | 7 | all | 5 | 65 | %62 | Hard |
| 58 | **Leek** | `level-2644-vegetable-leek.level.json` | 36×36 | 1296 | 9 | all | 5 | 61 | %62 | Hard |
| 59 | **Corn** | `level-374-vegetable-corn.level.json` | 36×36 | 1296 | 7 | all | 5 | 69 | %58 | Hard |
| 60 | **Green Beans** | `level-2645-vegetable-green-beans.level.json` | 36×36 | 1296 | 7 | all | 5 | 59 | %54 | Hard |
| 61 | **Peas** | `level-375-vegetable-peas.level.json` | 36×36 | 1296 | 7 | all | 5 | 64 | %50 | Hard |
| 62 | **Turnip** | `level-2646-vegetable-turnip.level.json` | 36×36 | 1296 | 8 | all | 5 | 63 | %46 | Hard |
| 63 | **Broccoli** | `level-376-vegetable-broccoli.level.json` | 36×36 | 1296 | 5 | sides | 5 | 63 | %42 | Expert |
| 64 | **Pumpkin** | `level-377-vegetable-pumpkin.level.json` | 36×36 | 1296 | 9 | all | 5 | 63 | %38 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Water-Pistol Duck Race Booth, Magic Act Stage, Jumping Frog
  Ride, Tilting Funhouse Tunnel, Interactive Projection Floor, Wristband Check Stand, Fair Poster Photo Booth, Spiral
  Potato Food Stall, Raised Water Channel Play Table, Multilevel Climbing Net, Single-Seat Pedal Loop,
  Counter-Rotating Observation Cabins, Rotating Drum Room, Rope-Pull Mini Raft, Light-Up Rhythm Button Wall, Padded
  Jump Mat Course, Rotating Disc Step Game, String-Guided Toy Fish Obstacle, Soft Ball Basket Drop, Suspended Rings
  over Foam Blocks, Hand-Cranked Planet Parade, Foosball Booth with Ball Window, Arena with Illuminated Foot Pedals,
  Paired Mirror Infinity Tunnel, Animal Height Marker by a Wheel, Rotary Exit Gate, Mechanical Fairground Organ Face,
  Low-Speed Kart Ramp Through Foam, Double-Deck Park Viewing Cabin, Wire Loop Skill Game), `LevelsToBeAdded/`'daki
  `active-theme-expansion-2/amusement-park/`, `active-theme-expansion-3/amusement-park/` ve
  `active-theme-expansion-4/amusement-park/` paketlerinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin
  arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%71); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 64 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Balloons** | `level-378-park-balloons.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %100 | Easy |
| 2 | **Log Flume** | `level-2683-park-log-flume.level.json` | 48×48 | 2304 | 8 | all | 5 | 71 | %100 | Easy |
| 3 | **Illuminated Entrance Arch** | `level-3444-park-illuminated-entrance-arch.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %100 | Easy |
| 4 | **Counter-Rotating Observation Cabins** | `level-4377-am3-counter-rotating-cabins.level.json` | 48×36 | 1728 | 10 | all | 5 | 75 | %100 | Easy |
| 5 | **Cotton Candy** | `level-379-park-cotton-candy.level.json` | 48×36 | 1728 | 6 | sides | 5 | 62 | %96 | Easy |
| 6 | **Bounce House** | `level-2684-park-bounce-house.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %96 | Easy |
| 7 | **Bottle Knockdown Booth** | `level-3436-park-bottle-knockdown-booth.level.json` | 48×36 | 1728 | 12 | all | 5 | 65 | %96 | Easy |
| 8 | **Game Token Counter** | `level-3437-park-game-token-counter.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 9 | **Lake Fountain** | `level-3438-park-lake-fountain.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 10 | **Inflatable Ball Target** | `level-3439-park-inflatable-ball-target.level.json` | 48×36 | 1728 | 13 | all | 5 | 64 | %96 | Easy |
| 11 | **Carousel Platform Shadow** | `level-3440-park-carousel-platform-shadow.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 12 | **Climbing Ladder Prize Stand** | `level-3441-park-climbing-ladder-prize-stand.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %96 | Easy |
| 13 | **Striped Slide Tower** | `level-3442-park-striped-slide-tower.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 14 | **Night Amusement Park Panorama** | `level-3445-park-night-amusement-panorama.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 15 | **Water-Pistol Duck Race Booth** | `level-4366-park-duck-water-race.level.json` | 48×36 | 1728 | 11 | all | 5 | 61 | %96 | Easy |
| 16 | **Magic Act Stage** | `level-4367-park-magic-act-stage.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 17 | **Jumping Frog Ride** | `level-4368-park-jumping-frog-ride.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %96 | Easy |
| 18 | **Tilting Funhouse Tunnel** | `level-4369-park-tilting-funhouse-tunnel.level.json` | 48×36 | 1728 | 7 | all | 5 | 60 | %96 | Easy |
| 19 | **Interactive Projection Floor** | `level-4370-park-interactive-projection-floor.level.json` | 48×36 | 1728 | 11 | all | 5 | 59 | %96 | Easy |
| 20 | **Spiral Potato Food Stall** | `level-4373-park-spiral-potato-stall.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 21 | **Raised Water Channel Play Table** | `level-4374-park-raised-water-channel-table.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 22 | **Multilevel Climbing Net** | `level-4375-park-multi-level-climbing-net.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 23 | **Single-Seat Pedal Loop** | `level-4376-am3-pedal-loop.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 24 | **Rope-Pull Mini Raft** | `level-4379-am3-rope-pull-mini-raft.level.json` | 48×36 | 1728 | 12 | all | 5 | 65 | %96 | Easy |
| 25 | **Light-Up Rhythm Button Wall** | `level-4380-am3-light-up-rhythm-wall.level.json` | 48×36 | 1728 | 15 | all | 5 | 69 | %96 | Easy |
| 26 | **Padded Jump Mat Course** | `level-4381-am3-padded-jump-lanes.level.json` | 48×36 | 1728 | 12 | all | 5 | 61 | %96 | Easy |
| 27 | **Rotating Disc Step Game** | `level-4382-am3-rotating-platform-game.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 28 | **String-Guided Toy Fish Obstacle** | `level-4383-am3-toy-fish-obstacle.level.json` | 48×36 | 1728 | 11 | all | 5 | 75 | %96 | Easy |
| 29 | **Soft Ball Basket Drop** | `level-4384-am3-soft-ball-basket-drop.level.json` | 48×36 | 1728 | 12 | all | 5 | 75 | %96 | Easy |
| 30 | **Suspended Rings over Foam Blocks** | `level-4385-am3-foam-pit-ring-course.level.json` | 48×36 | 1728 | 14 | all | 5 | 68 | %96 | Easy |
| 31 | **Hand-Cranked Planet Parade** | `level-4386-am4-cranked-planet-parade.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %96 | Easy |
| 32 | **Foosball Booth with Ball Window** | `level-4387-am4-striped-foosball-ball-window.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 33 | **Arena with Illuminated Foot Pedals** | `level-4388-am4-arena-light-pedals.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %96 | Easy |
| 34 | **Animal Height Marker by a Wheel** | `level-4390-am4-animal-height-marker.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %96 | Easy |
| 35 | **Rotary Exit Gate** | `level-4391-am4-rotary-exit-gate.level.json` | 48×36 | 1728 | 7 | all | 5 | 71 | %96 | Easy |
| 36 | **Mechanical Fairground Organ Face** | `level-4392-am4-mechanical-fairground-organ.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 37 | **Low-Speed Kart Ramp Through Foam** | `level-4393-am4-foam-kart-ramp.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 38 | **Double-Deck Park Viewing Cabin** | `level-4394-am4-double-deck-park-cabin.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 39 | **Wire Loop Skill Game** | `level-4395-am4-wire-loop-skill-game.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 40 | **Popcorn** | `level-380-park-popcorn.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %92 | Easy |
| 41 | **Candy Apple** | `level-2685-park-candy-apple.level.json` | 48×48 | 2304 | 6 | all | 5 | 65 | %92 | Easy |
| 42 | **Rotating Drum Room** | `level-4378-am3-rotating-drum-room.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %92 | Easy |
| 43 | **Paired Mirror Infinity Tunnel** | `level-4389-am4-mirror-infinity-tunnel.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %92 | Easy |
| 44 | **Ticket** | `level-381-park-ticket.level.json` | 48×48 | 2304 | 5 | all | 5 | 62 | %88 | Medium |
| 45 | **Ring Toss** | `level-2686-park-ring-toss.level.json` | 48×48 | 2304 | 6 | all | 5 | 65 | %88 | Medium |
| 46 | **Circus Tent** | `level-382-park-circus-tent.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %83 | Medium |
| 47 | **Mini Train** | `level-2687-park-mini-train.level.json` | 48×48 | 2304 | 8 | sides | 5 | 65 | %83 | Medium |
| 48 | **Bumper Car** | `level-383-park-bumper-car.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %79 | Medium |
| 49 | **Pendulum Ride** | `level-2688-park-pendulum-ride.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 64 | %79 | Medium |
| 50 | **Wristband Check Stand** | `level-4371-park-wristband-check-stand.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %79 | Medium |
| 51 | **Swing Ride** | `level-384-park-swing-ride.level.json` | 48×48 | 2304 | 9 | all | 5 | 67 | %75 | Medium |
| 52 | **Hall of Mirrors** | `level-2689-park-hall-of-mirrors.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %75 | Medium |
| 53 | **Teacup Ride** | `level-2690-park-teacup-ride.level.json` | 48×48 | 2304 | 8 | sides | 5 | 67 | %71 | Medium |
| 54 | **Pulley Prize Cabinet** | `level-3443-park-pulley-prize-cabinet.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %71 | Medium |
| 55 | **Fair Poster Photo Booth** | `level-4372-park-fair-poster-photo-booth.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %71 | Medium |
| 56 | **Drop Tower** | `level-385-park-drop-tower.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %67 | Medium |
| 57 | **Ticket Booth** | `level-2691-park-ticket-booth.level.json` | 48×48 | 2304 | 8 | all | 5 | 68 | %62 | Hard |
| 58 | **Water Slide** | `level-2692-park-water-slide.level.json` | 48×48 | 2304 | 8 | sides | 5 | 70 | %62 | Hard |
| 59 | **Pirate Ship** | `level-386-park-pirate-ship.level.json` | 48×36 | 1728 | 7 | all | 5 | 63 | %58 | Hard |
| 60 | **Hook-a-Duck** | `level-2693-park-hook-a-duck.level.json` | 48×36 | 1728 | 9 | all | 5 | 59 | %54 | Hard |
| 61 | **Carousel** | `level-387-park-carousel.level.json` | 48×36 | 1728 | 7 | sides | 5 | 64 | %50 | Hard |
| 62 | **Sky Ride** | `level-2694-park-sky-ride.level.json` | 48×48 | 2304 | 9 | sides | 5 | 74 | %46 | Hard |
| 63 | **Ferris Wheel** | `level-388-park-ferris-wheel.level.json` | 48×48 | 2304 | 9 | all | 5 | 65 | %42 | Expert |
| 64 | **Roller Coaster** | `level-389-park-roller-coaster.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %38 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Onigiri, Bibimbap Bowl, Imam Bayildi, Kumpir, Tarhana Soup,
  Churros Cone, Lemon Tart, Tres Leches Slices, Focaccia Tray, Cilbir Poached Eggs, Cracked Creme Brulee, Omurice with
  a Ketchup Stripe, Three-Egg Shakshuka, Preserved-Lemon Chicken Tagine, Purple Potato Causa Stack, Cold Beet
  Saltibarsciai, Fish-Shaped Taiyaki, Boat-Shaped Khachapuri, Layered Mille-Feuille Slice, Nasi Lemak on a Banana
  Leaf, Folded Spinach Gozleme, Okonomiyaki with Zigzag Sauce, Flammkuchen Slice with Onions, Three Colorful Mochi
  Halves, Purple Sticky Rice with Mango, Freekeh Pilaf with a Vegetable Ring, White Idli in a Perforated Tray,
  Griddled Arepa with Avocado Filling, Medovik with Thin Honey Layers, Olive Khobz with Cross Scores),
  `LevelsToBeAdded/`'daki `active-theme-expansion-2/food/`, `active-theme-expansion-3/food/` ve
  `active-theme-expansion-4/food/` paketlerinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %96–%21); eski bölümlerin dosyaları ve kendi aralarındaki sıraları
  değişmedi. Tema artık 64 bölüm.
  Temayı artık bu eklemeden **Bibimbap Bowl** (%21) kapatıyor.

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
| 13 | **Onigiri** | `level-3996-food-onigiri.level.json` | 48×36 | 1728 | 14 | all | 5 | 68 | %96 | Easy |
| 14 | **Kumpir** | `level-3999-food-kumpir.level.json` | 48×36 | 1728 | 15 | all | 5 | 62 | %96 | Easy |
| 15 | **Churros Cone** | `level-4001-food-churros-cone.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 16 | **Lemon Tart** | `level-4002-food-lemon-tart.level.json` | 48×36 | 1728 | 12 | all | 5 | 65 | %96 | Easy |
| 17 | **Tres Leches Slices** | `level-4003-food-tres-leches-slices.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 18 | **Cracked Creme Brulee** | `level-4006-fo3-creme-brulee-crust.level.json` | 48×36 | 1728 | 15 | all | 5 | 75 | %96 | Easy |
| 19 | **Omurice with a Ketchup Stripe** | `level-4007-fo3-omurice-ketchup.level.json` | 48×36 | 1728 | 15 | all | 5 | 72 | %96 | Easy |
| 20 | **Three-Egg Shakshuka** | `level-4008-fo3-shakshuka-three-eggs.level.json` | 48×36 | 1728 | 13 | all | 6 | 74 | %96 | Easy |
| 21 | **Purple Potato Causa Stack** | `level-4010-fo3-purple-potato-causa.level.json` | 48×36 | 1728 | 15 | all | 5 | 71 | %96 | Easy |
| 22 | **Cold Beet Saltibarsciai** | `level-4011-fo3-beet-saltibarsciai.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 23 | **Fish-Shaped Taiyaki** | `level-4012-fo3-fish-shaped-taiyaki.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 24 | **Boat-Shaped Khachapuri** | `level-4013-fo3-boat-shaped-khachapuri.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 25 | **Layered Mille-Feuille Slice** | `level-4014-fo3-mille-feuille-slice.level.json` | 48×36 | 1728 | 14 | all | 5 | 71 | %96 | Easy |
| 26 | **Nasi Lemak on a Banana Leaf** | `level-4015-fo3-banana-leaf-nasi-lemak.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 27 | **Folded Spinach Gozleme** | `level-4016-fo4-spinach-gozleme-fold.level.json` | 48×36 | 1728 | 12 | all | 5 | 64 | %96 | Easy |
| 28 | **Three Colorful Mochi Halves** | `level-4019-fo4-three-color-mochi-halves.level.json` | 48×36 | 1728 | 15 | all | 5 | 72 | %96 | Easy |
| 29 | **Purple Sticky Rice with Mango** | `level-4020-fo4-purple-sticky-rice-mango.level.json` | 48×36 | 1728 | 14 | all | 5 | 64 | %96 | Easy |
| 30 | **Freekeh Pilaf with a Vegetable Ring** | `level-4021-fo4-freekeh-vegetable-ring.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 31 | **White Idli in a Perforated Tray** | `level-4022-fo4-idli-perforated-tray.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %96 | Easy |
| 32 | **Griddled Arepa with Avocado Filling** | `level-4023-fo4-avocado-filled-arepa.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 33 | **Medovik with Thin Honey Layers** | `level-4024-fo4-medovik-thin-layers.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 34 | **Fries** | `level-392-food-fries.level.json` | 36×36 | 1296 | 5 | all | 5 | 64 | %92 | Easy |
| 35 | **Hummus Plate** | `level-3349-food-hummus-plate.level.json` | 36×36 | 1296 | 11 | all | 5 | 63 | %92 | Easy |
| 36 | **Imam Bayildi** | `level-3998-food-imam-bayildi.level.json` | 48×36 | 1728 | 15 | all | 5 | 70 | %92 | Easy |
| 37 | **Preserved-Lemon Chicken Tagine** | `level-4009-fo3-lemon-chicken-tagine.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %92 | Easy |
| 38 | **Flammkuchen Slice with Onions** | `level-4018-fo4-onion-flammkuchen-slice.level.json` | 48×36 | 1728 | 14 | all | 5 | 66 | %92 | Easy |
| 39 | **Olive Khobz with Cross Scores** | `level-4025-fo4-olive-khobz-cross-score.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %92 | Easy |
| 40 | **Cupcake** | `level-393-food-cupcake.level.json` | 36×36 | 1296 | 7 | all | 5 | 61 | %88 | Medium |
| 41 | **Onion Rings** | `level-2492-food-onion-rings.level.json` | 36×36 | 1296 | 6 | all | 5 | 66 | %88 | Medium |
| 42 | **Okonomiyaki with Zigzag Sauce** | `level-4017-fo4-okonomiyaki-zigzag-sauce.level.json` | 48×36 | 1728 | 12 | all | 5 | 58 | %88 | Medium |
| 43 | **Sandwich** | `level-394-food-sandwich.level.json` | 36×36 | 1296 | 7 | all | 5 | 54 | %83 | Medium |
| 44 | **Hot Dog** | `level-395-food-hot-dog.level.json` | 36×36 | 1296 | 6 | all | 5 | 57 | %79 | Medium |
| 45 | **Cheesecake** | `level-2493-food-cheesecake.level.json` | 36×36 | 1296 | 6 | all | 5 | 56 | %79 | Medium |
| 46 | **Cilbir Poached Eggs** | `level-4005-food-cilbir.level.json` | 48×36 | 1728 | 14 | all | 5 | 67 | %79 | Medium |
| 47 | **Burger** | `level-396-food-burger.level.json` | 36×36 | 1296 | 7 | all | 5 | 66 | %75 | Medium |
| 48 | **Brownie** | `level-2494-food-brownie.level.json` | 36×36 | 1296 | 6 | all | 5 | 61 | %71 | Medium |
| 49 | **Milkshake** | `level-2495-food-milkshake.level.json` | 36×36 | 1296 | 6 | all | 5 | 61 | %71 | Medium |
| 50 | **Tarhana Soup** | `level-4000-food-tarhana-soup.level.json` | 48×36 | 1728 | 15 | all | 5 | 72 | %71 | Medium |
| 51 | **Pizza** | `level-397-food-pizza.level.json` | 36×36 | 1296 | 6 | all | 5 | 54 | %67 | Medium |
| 52 | **Macaron** | `level-2496-food-macaron.level.json` | 36×36 | 1296 | 7 | all | 5 | 65 | %62 | Hard |
| 53 | **Muffin** | `level-2497-food-muffin.level.json` | 36×36 | 1296 | 7 | all | 5 | 62 | %62 | Hard |
| 54 | **Taco** | `level-398-food-taco.level.json` | 36×36 | 1296 | 7 | all | 5 | 60 | %58 | Hard |
| 55 | **Nachos** | `level-2498-food-nachos.level.json` | 36×36 | 1296 | 7 | all | 5 | 54 | %54 | Hard |
| 56 | **Kebab** | `level-2499-food-kebab.level.json` | 36×36 | 1296 | 7 | all | 5 | 60 | %54 | Hard |
| 57 | Ice Cream | `level-09-ice-cream.level.json` | 36×46 | 1656 | 7 | bottom | 5 | 62 | %50 | Hard |
| 58 | **Simit** | `level-2500-food-simit.level.json` | 36×36 | 1296 | 7 | all | 5 | 61 | %46 | Hard |
| 59 | **Lasagna** | `level-2501-food-lasagna.level.json` | 36×36 | 1296 | 8 | all | 5 | 64 | %46 | Hard |
| 60 | **Pancakes** | `level-399-food-pancakes.level.json` | 36×36 | 1296 | 7 | all | 5 | 60 | %42 | Expert |
| 61 | **Sushi** | `level-400-food-sushi.level.json` | 36×36 | 1296 | 7 | all | 5 | 60 | %38 | Expert |
| 62 | **Focaccia Tray** | `level-4004-food-focaccia-tray.level.json` | 48×36 | 1728 | 15 | all | 5 | 76 | %38 | Expert |
| 63 | **Omelette** | `level-2502-food-omelette.level.json` | 36×36 | 1296 | 9 | all | 5 | 64 | %33 | Expert |
| 64 | **Bibimbap Bowl** | `level-3997-food-bibimbap-bowl.level.json` | 48×36 | 1728 | 15 | all | 5 | 67 | %21 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Bow-Ramp Ro-Ro Ship, Double-Ended Car Ferry, Sailing Dory,
  Wing-Sail Racing Boat, Polynesian Outrigger Canoe, High-Freeboard Pilot Boat, Harbor Fireboat, Semi-Submersible
  Observation Boat, Glass-Bottom Tour Boat, Buoy Service Vessel, Black Sea Taka High Stem, Round Wicker Coracle,
  Lateen-Sail Nile Felucca, Baltic Three-Runner Ice Yacht, Skin-On-Frame Inuit Umiak, Log-Sorting Workboat,
  Wave-Energy Service Catamaran, Passenger Ship Evacuation Slide, Squid Fishing Boat at Night, Twin-Scoop Harbor
  Litter Skimmer, Thames Sailing Barge, Fish Processor with Stern Lifeboat, Titicaca Reed Boat, Junk with Red Batten
  Sails, Self-Righting River Escort Boat, Flat-Bow Pontoon Tow Boat, Mussel Harvest Barge Hatches, Stern Ramp Buoy
  Service Boat, Coastal Freighter with Deck Cranes, Research Raft with Folding Outriggers), `LevelsToBeAdded/`'daki
  `active-theme-expansion-2/boats/`, `active-theme-expansion-3/boats/` ve `active-theme-expansion-4/boats/`
  paketlerinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi
  (kazanma oranları %100–%92); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 64
  bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Canoe** | `level-401-boat-canoe.level.json` | 48×48 | 2304 | 7 | all | 5 | 72 | %100 | Easy |
| 2 | **Polynesian Outrigger Canoe** | `level-4400-boat-polynesian-outrigger-canoe.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %100 | Easy |
| 3 | **Harbor Fireboat** | `level-4402-boat-harbor-fireboat.level.json` | 48×36 | 1728 | 12 | all | 5 | 75 | %100 | Easy |
| 4 | **Baltic Three-Runner Ice Yacht** | `level-4409-bo3-baltic-three-runner-yacht.level.json` | 48×36 | 1728 | 14 | all | 5 | 71 | %100 | Easy |
| 5 | **Titicaca Reed Boat** | `level-4418-bo4-titicaca-reed-boat.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %100 | Easy |
| 6 | **Coastal Freighter with Deck Cranes** | `level-4424-bo4-coastal-freighter-deck-cranes.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %100 | Easy |
| 7 | **Rowboat** | `level-402-boat-rowboat.level.json` | 48×48 | 2304 | 7 | all | 5 | 71 | %96 | Easy |
| 8 | **Kayak** | `level-2647-boat-kayak.level.json` | 48×48 | 2304 | 7 | all | 5 | 73 | %96 | Easy |
| 9 | **Hydrofoil** | `level-3446-boat-hydrofoil.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 10 | **Twin-Hull River Barge** | `level-3447-boat-twin-hull-river-barge.level.json` | 48×36 | 1728 | 15 | all | 5 | 68 | %96 | Easy |
| 11 | **Cable-Laying Ship** | `level-3448-boat-cable-laying-ship.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 12 | **Floating Crane Vessel** | `level-3449-boat-floating-crane-vessel.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 13 | **Three-Masted Schooner** | `level-3450-boat-three-masted-schooner.level.json` | 48×36 | 1728 | 12 | all | 5 | 74 | %96 | Easy |
| 14 | **Oceanographic Vessel** | `level-3451-boat-oceanographic-vessel.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 15 | **Sidewheel Canal Service Boat** | `level-3452-boat-canal-sidewheel-service-boat.level.json` | 48×36 | 1728 | 14 | all | 5 | 65 | %96 | Easy |
| 16 | **Sailing Trimaran** | `level-3453-boat-sailing-trimaran.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %96 | Easy |
| 17 | **Offshore Rescue Vessel** | `level-3454-boat-offshore-rescue-vessel.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 18 | **Seabed Dredger** | `level-3455-boat-seabed-dredger.level.json` | 48×36 | 1728 | 14 | all | 5 | 71 | %96 | Easy |
| 19 | **Bow-Ramp Ro-Ro Ship** | `level-4396-boat-bow-ramp-roro.level.json` | 48×36 | 1728 | 14 | all | 5 | 61 | %96 | Easy |
| 20 | **Double-Ended Car Ferry** | `level-4397-boat-double-ended-car-ferry.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 21 | **Sailing Dory** | `level-4398-boat-sailing-dory.level.json` | 48×36 | 1728 | 14 | all | 5 | 69 | %96 | Easy |
| 22 | **Wing-Sail Racing Boat** | `level-4399-boat-wing-sail-racer.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 23 | **High-Freeboard Pilot Boat** | `level-4401-boat-high-freeboard-pilot-boat.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 24 | **Glass-Bottom Tour Boat** | `level-4404-boat-glass-bottom-tour-boat.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %96 | Easy |
| 25 | **Buoy Service Vessel** | `level-4405-boat-buoy-service-vessel.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 26 | **Round Wicker Coracle** | `level-4407-bo3-round-wicker-coracle.level.json` | 48×36 | 1728 | 11 | all | 5 | 57 | %96 | Easy |
| 27 | **Lateen-Sail Nile Felucca** | `level-4408-bo3-nile-felucca.level.json` | 48×36 | 1728 | 13 | all | 5 | 62 | %96 | Easy |
| 28 | **Skin-On-Frame Inuit Umiak** | `level-4410-bo3-inuit-umiak.level.json` | 48×36 | 1728 | 14 | all | 5 | 71 | %96 | Easy |
| 29 | **Log-Sorting Workboat** | `level-4411-bo3-log-sorting-workboat.level.json` | 48×36 | 1728 | 15 | all | 5 | 73 | %96 | Easy |
| 30 | **Wave-Energy Service Catamaran** | `level-4412-bo3-wave-service-catamaran.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 31 | **Passenger Ship Evacuation Slide** | `level-4413-bo3-evacuation-slide-ship.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 32 | **Squid Fishing Boat at Night** | `level-4414-bo3-squid-fishing-lights.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %96 | Easy |
| 33 | **Twin-Scoop Harbor Litter Skimmer** | `level-4415-bo3-harbor-litter-skimmer.level.json` | 48×36 | 1728 | 13 | all | 5 | 62 | %96 | Easy |
| 34 | **Thames Sailing Barge** | `level-4416-bo4-thames-sailing-barge.level.json` | 48×36 | 1728 | 12 | all | 5 | 64 | %96 | Easy |
| 35 | **Fish Processor with Stern Lifeboat** | `level-4417-bo4-stern-lifeboat-fish-processor.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 36 | **Junk with Red Batten Sails** | `level-4419-bo4-red-batten-junk.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 37 | **Self-Righting River Escort Boat** | `level-4420-bo4-self-righting-river-escort.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 38 | **Flat-Bow Pontoon Tow Boat** | `level-4421-bo4-ponton-tow-boat.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 39 | **Mussel Harvest Barge Hatches** | `level-4422-bo4-mussel-harvest-hatches.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 40 | **Stern Ramp Buoy Service Boat** | `level-4423-bo4-stern-ramp-buoy-service.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 41 | **Research Raft with Folding Outriggers** | `level-4425-bo4-folding-research-raft-outriggers.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %96 | Easy |
| 42 | **Sailboat** | `level-403-boat-sailboat.level.json` | 48×48 | 2304 | 8 | all | 5 | 66 | %92 | Easy |
| 43 | **Rubber Dinghy** | `level-2648-boat-rubber-dinghy.level.json` | 48×48 | 2304 | 8 | all | 5 | 67 | %92 | Easy |
| 44 | **Semi-Submersible Observation Boat** | `level-4403-boat-semi-submersible-observation-boat.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %92 | Easy |
| 45 | **Black Sea Taka High Stem** | `level-4406-bo3-black-sea-taka.level.json` | 48×36 | 1728 | 12 | all | 5 | 64 | %92 | Easy |
| 46 | **Jet Ski** | `level-404-boat-jet-ski.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %88 | Medium |
| 47 | **Catamaran** | `level-2649-boat-catamaran.level.json` | 48×48 | 2304 | 8 | all | 5 | 61 | %88 | Medium |
| 48 | **Speedboat** | `level-405-boat-speedboat.level.json` | 48×48 | 2304 | 7 | sides | 5 | 65 | %83 | Medium |
| 49 | **Icebreaker** | `level-2650-boat-icebreaker.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %83 | Medium |
| 50 | **Fishing Boat** | `level-406-boat-fishing-boat.level.json` | 48×48 | 2304 | 10 | all | 5 | 72 | %79 | Medium |
| 51 | **Lifeboat** | `level-2651-boat-lifeboat.level.json` | 48×48 | 2304 | 8 | all | 5 | 68 | %79 | Medium |
| 52 | **Tugboat** | `level-407-boat-tugboat.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %75 | Medium |
| 53 | **Hovercraft** | `level-2652-boat-hovercraft.level.json` | 48×48 | 2304 | 8 | all | 5 | 66 | %75 | Medium |
| 54 | **Aircraft Carrier** | `level-2653-boat-aircraft-carrier.level.json` | 48×48 | 2304 | 8 | sides | 5 | 68 | %71 | Medium |
| 55 | **Gondola** | `level-2654-boat-gondola.level.json` | 48×48 | 2304 | 10 | all | 5 | 71 | %67 | Medium |
| 56 | **Submarine** | `level-408-boat-submarine.level.json` | 48×48 | 2304 | 7 | all | 5 | 70 | %67 | Medium |
| 57 | **Houseboat** | `level-2655-boat-houseboat.level.json` | 48×48 | 2304 | 10 | all | 5 | 66 | %62 | Hard |
| 58 | **Paddle Steamer** | `level-2656-boat-paddle-steamer.level.json` | 48×48 | 2304 | 8 | all | 5 | 68 | %62 | Hard |
| 59 | **Ferry** | `level-409-boat-ferry.level.json` | 48×48 | 2304 | 9 | all | 5 | 70 | %58 | Hard |
| 60 | **Viking Longship** | `level-2657-boat-viking-longship.level.json` | 48×48 | 2304 | 8 | all | 5 | 64 | %54 | Hard |
| 61 | **Dragon Boat** | `level-2658-boat-dragon-boat.level.json` | 48×48 | 2304 | 9 | sides | 5 | 70 | %54 | Hard |
| 62 | **Yacht** | `level-410-boat-yacht.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %50 | Hard |
| 63 | **Cargo Ship** | `level-411-boat-cargo-ship.level.json` | 48×48 | 2304 | 11 | all | 5 | 74 | %42 | Expert |
| 64 | **Cruise Ship** | `level-412-boat-cruise-ship.level.json` | 48×48 | 2304 | 10 | all | 5 | 74 | %38 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Three-Blade Propeller Plane, Asymmetric Experimental Aircraft,
  Round-Wing Experimental Aircraft, Delta-Wing Research Aircraft, Annular-Wing Aircraft Concept, Pusher-Propeller
  Cabin Sport Aircraft, Rear-Engine Trijet Airliner, Nose-Loading Cargo Plane, Bubble-Cockpit Observation Helicopter,
  Civil Coaxial Rotor Helicopter, Four-Rotor Cyclocopter Concept, Intermeshing-Rotor Synchropter, Wingless Lifting
  Body Test Aircraft, Forward-Swept Wing Research Aircraft, Long Strut-Braced Test Wing, Widebody with Folding
  Wingtips, Hybrid Airship with Horizontal Propellers, Single-Seat Ducted Air Taxi Concept, Polar Research Skiplane,
  Twin-Boom Panoramic Survey Plane, Three-Surface Test Aircraft, High-Wing Cargo Glider with Ramp, Tailless Electric
  Glider from Above, Unequal Tandem Wing Research Aircraft, Tethered Balloon with Camera Ring, Research Drone with
  Solar Cowl, Glider with a Red Tow Rope, Flight Simulator Instructor Cutaway, Ground-Effect Twin-Fan Prototype,
  Airbag Landing for a Weather Probe Carrier), `LevelsToBeAdded/`'daki `active-theme-expansion-2/aircraft/`,
  `active-theme-expansion-3/aircraft/` ve `active-theme-expansion-4/aircraft/` paketlerinden; dosyaları raftakilerden
  sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%50); eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 64 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Paper Plane** | `level-413-air-paper-plane.level.json` | 48×48 | 2304 | 4 | all | 5 | 71 | %100 | Easy |
| 2 | **Experimental Canard Aircraft** | `level-3463-air-experimental-canard-aircraft.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %100 | Easy |
| 3 | **Intermeshing-Rotor Synchropter** | `level-4437-af3-intermeshing-rotors.level.json` | 48×36 | 1728 | 14 | all | 5 | 72 | %100 | Easy |
| 4 | **Forward-Swept Wing Research Aircraft** | `level-4439-af3-forward-swept-wing.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %100 | Easy |
| 5 | **Long Strut-Braced Test Wing** | `level-4440-af3-strut-braced-long-wing.level.json` | 48×36 | 1728 | 13 | all | 5 | 73 | %100 | Easy |
| 6 | **Polar Research Skiplane** | `level-4444-af3-polar-skiplane.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %100 | Easy |
| 7 | **Twin-Boom Panoramic Survey Plane** | `level-4445-af3-twin-boom-survey-plane.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %100 | Easy |
| 8 | **Three-Surface Test Aircraft** | `level-4446-ai4-three-surface-test-aircraft.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %100 | Easy |
| 9 | **Tailless Electric Glider from Above** | `level-4448-ai4-tailless-electric-glider.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %100 | Easy |
| 10 | **Research Drone with Solar Cowl** | `level-4451-ai4-solar-cowl-research-drone.level.json` | 48×36 | 1728 | 8 | all | 5 | 75 | %100 | Easy |
| 11 | **Glider with a Red Tow Rope** | `level-4452-ai4-glider-red-tow-rope.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %100 | Easy |
| 12 | **Hot Air Balloon** | `level-414-air-hot-air-balloon.level.json` | 48×36 | 1728 | 6 | all | 5 | 61 | %96 | Easy |
| 13 | **Supersonic Jet** | `level-2659-air-supersonic-jet.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %96 | Easy |
| 14 | **Motor Glider** | `level-3456-air-motor-glider.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 15 | **Uncrewed Cargo Wing** | `level-3457-air-uncrewed-cargo-wing.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 16 | **Twin-Fuselage Carrier** | `level-3458-air-twin-fuselage-carrier.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %96 | Easy |
| 17 | **Scientific Observation Aircraft** | `level-3459-air-scientific-observation-aircraft.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 18 | **Solar-Powered Aircraft** | `level-3460-air-solar-powered-aircraft.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 19 | **Stratospheric Research Balloon** | `level-3461-air-stratospheric-research-balloon.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 20 | **Vertical Tail-Sitter** | `level-3462-air-vertical-tail-sitter.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 21 | **Tandem-Rotor Heavy Helicopter** | `level-3464-air-tandem-rotor-heavy-helicopter.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 22 | **Amphibious Ultralight** | `level-3465-air-amphibious-ultralight.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %96 | Easy |
| 23 | **Three-Blade Propeller Plane** | `level-4426-air-three-blade-propeller-plane.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 24 | **Asymmetric Experimental Aircraft** | `level-4427-air-asymmetric-experimental-aircraft.level.json` | 48×36 | 1728 | 10 | all | 5 | 56 | %96 | Easy |
| 25 | **Round-Wing Experimental Aircraft** | `level-4428-air-round-wing-experimental-aircraft.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 26 | **Delta-Wing Research Aircraft** | `level-4429-air-delta-wing-research-aircraft.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 27 | **Pusher-Propeller Cabin Sport Aircraft** | `level-4431-air-pusher-propeller-sport-aircraft.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 28 | **Rear-Engine Trijet Airliner** | `level-4432-air-rear-engine-trijet.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %96 | Easy |
| 29 | **Nose-Loading Cargo Plane** | `level-4433-air-nose-loading-cargo-plane.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 30 | **Bubble-Cockpit Observation Helicopter** | `level-4434-air-bubble-cockpit-observation-helicopter.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 31 | **Civil Coaxial Rotor Helicopter** | `level-4435-air-civil-coaxial-helicopter.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 32 | **Wingless Lifting Body Test Aircraft** | `level-4438-af3-wingless-lifting-body.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 33 | **Widebody with Folding Wingtips** | `level-4441-af3-folding-wingtip-airliner.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 34 | **Hybrid Airship with Horizontal Propellers** | `level-4442-af3-hybrid-envelope-airship.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %96 | Easy |
| 35 | **Single-Seat Ducted Air Taxi Concept** | `level-4443-af3-ducted-prop-air-taxi.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 36 | **High-Wing Cargo Glider with Ramp** | `level-4447-ai4-high-wing-cargo-glider.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %96 | Easy |
| 37 | **Unequal Tandem Wing Research Aircraft** | `level-4449-ai4-tandem-wing-research-aircraft.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 38 | **Flight Simulator Instructor Cutaway** | `level-4453-ai4-simulator-instructor-cutaway.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 39 | **Ground-Effect Twin-Fan Prototype** | `level-4454-ai4-ground-effect-twin-fans.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %96 | Easy |
| 40 | **Airbag Landing for a Weather Probe Carrier** | `level-4455-ai4-weather-probe-airbag-carrier.level.json` | 48×36 | 1728 | 12 | all | 5 | 74 | %96 | Easy |
| 41 | **Blimp** | `level-415-air-blimp.level.json` | 48×48 | 2304 | 7 | all | 5 | 65 | %92 | Easy |
| 42 | **Business Jet** | `level-2660-air-business-jet.level.json` | 48×48 | 2304 | 5 | all | 5 | 70 | %92 | Easy |
| 43 | **Annular-Wing Aircraft Concept** | `level-4430-air-annular-wing-concept.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %92 | Easy |
| 44 | **Glider** | `level-416-air-glider.level.json` | 48×48 | 2304 | 5 | all | 5 | 66 | %88 | Medium |
| 45 | **Air Ambulance** | `level-2661-air-ambulance.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %88 | Medium |
| 46 | **Four-Rotor Cyclocopter Concept** | `level-4436-af3-four-wheel-cyclocopter.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %88 | Medium |
| 47 | **Biplane** | `level-417-air-biplane.level.json` | 48×48 | 2304 | 6 | all | 5 | 61 | %83 | Medium |
| 48 | **Gyrocopter** | `level-2662-air-gyrocopter.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %83 | Medium |
| 49 | **Propeller Plane** | `level-418-air-propeller-plane.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %79 | Medium |
| 50 | **Paraglider** | `level-2663-air-paraglider.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %79 | Medium |
| 51 | **Seaplane** | `level-419-air-seaplane.level.json` | 48×48 | 2304 | 7 | all | 5 | 63 | %75 | Medium |
| 52 | **Tiltrotor** | `level-2664-air-tiltrotor.level.json` | 48×48 | 2304 | 6 | all | 5 | 61 | %75 | Medium |
| 53 | **Hang Glider** | `level-2665-air-hang-glider.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %71 | Medium |
| 54 | **Crop Duster** | `level-2666-air-crop-duster.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %71 | Medium |
| 55 | **Helicopter** | `level-420-air-helicopter.level.json` | 48×48 | 2304 | 6 | all | 5 | 74 | %67 | Medium |
| 56 | **Stunt Plane** | `level-2667-air-stunt-plane.level.json` | 48×48 | 2304 | 7 | all | 5 | 63 | %62 | Hard |
| 57 | **Water Bomber** | `level-2668-air-water-bomber.level.json` | 48×48 | 2304 | 8 | all | 5 | 71 | %62 | Hard |
| 58 | **Drone** | `level-421-air-drone.level.json` | 48×48 | 2304 | 7 | all | 5 | 64 | %58 | Hard |
| 59 | **Control Tower** | `level-2669-air-control-tower.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %54 | Hard |
| 60 | **Fighter Jet** | `level-422-air-fighter-jet.level.json` | 48×48 | 2304 | 7 | all | 5 | 68 | %50 | Hard |
| 61 | **Tethered Balloon with Camera Ring** | `level-4450-ai4-tethered-observation-balloon.level.json` | 48×36 | 1728 | 10 | all | 6 | 66 | %50 | Hard |
| 62 | **Airport** | `level-2670-air-airport.level.json` | 48×48 | 2304 | 11 | all | 5 | 71 | %46 | Hard |
| 63 | **Cargo Plane** | `level-423-air-cargo-plane.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %42 | Expert |
| 64 | **Airliner** | `level-424-air-airliner.level.json` | 48×48 | 2304 | 9 | all | 5 | 70 | %38 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Street Kiosk Trailer, Sewer Inspection Van, City Trolleybus,
  Rubber-Tyred Metro, Miniature Garden Railway, Maglev Train, Bicycle Pet Trailer, Electric Street Shuttle Pod, Rail
  Snow-Broom Car, Multi-Axle Heavy Hauler, Suspended Monorail, Rubber-Tired City Tour Train, Low-Profile Electric Mine
  Locomotive, Two-Wheel Recumbent Bicycle, Rail Switch Panel Work Train, Tunnel Wall Washing Bus, Sideways-Wheel
  Walking Aid Concept, Low Greenhouse Row Harvester, Gullwing Beehive Transport Trailer, Dog Sled with Twin-Ski
  Trailer, Narrow-Street Dual-Station Service Vehicle, Four-Trailer Orchard Train, Historic Lidded Handcart,
  Penny-Farthing Bicycle, Mountain Rack Railway Locomotive, Rail Survey Car with Turntable, Amphibious Bus Coming
  Ashore, Electric Park Maintenance Trike, Asymmetric Funicular Service Cabin, Tracked Nursery Cart with Upright
  Tubes), `LevelsToBeAdded/`'daki `active-theme-expansion-2/land-vehicles/`, `active-theme-expansion-3/land-vehicles/`
  ve `active-theme-expansion-4/land-vehicles/` paketlerinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin
  arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%88); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 64 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Skateboard** | `level-425-land-skateboard.level.json` | 48×48 | 2304 | 7 | all | 5 | 70 | %100 | Easy |
| 2 | **Four-Trailer Orchard Train** | `level-4477-lv4-orchard-four-trailer-train.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %100 | Easy |
| 3 | **Bicycle** | `level-426-land-bicycle.level.json` | 48×48 | 2304 | 6 | all | 5 | 58 | %96 | Easy |
| 4 | **Minivan** | `level-2671-land-minivan.level.json` | 48×48 | 2304 | 9 | all | 5 | 68 | %96 | Easy |
| 5 | **Cargo Tricycle** | `level-3466-land-cargo-tricycle.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 6 | **Hand-Pump Rail Draisine** | `level-3467-land-hand-pump-rail-draisine.level.json` | 48×36 | 1728 | 13 | all | 5 | 72 | %96 | Easy |
| 7 | **Tracked Runway Maintenance Vehicle** | `level-3468-land-tracked-runway-maintenance-vehicle.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 8 | **Desert Tour Bus** | `level-3472-land-desert-tour-bus.level.json` | 48×36 | 1728 | 12 | all | 5 | 61 | %96 | Easy |
| 9 | **Shuttered Cargo Motorcycle** | `level-3473-land-shuttered-cargo-motorcycle.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 10 | **Double-Deck Commuter Train** | `level-3474-land-double-deck-commuter-train.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 11 | **Side-Opening Exhibition Vehicle** | `level-3475-land-side-opening-exhibition-vehicle.level.json` | 48×36 | 1728 | 15 | all | 5 | 68 | %96 | Easy |
| 12 | **Street Kiosk Trailer** | `level-4456-land-street-kiosk-trailer.level.json` | 48×36 | 1728 | 14 | all | 5 | 74 | %96 | Easy |
| 13 | **Sewer Inspection Van** | `level-4457-land-sewer-inspection-van.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 14 | **City Trolleybus** | `level-4458-land-city-trolleybus.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %96 | Easy |
| 15 | **Miniature Garden Railway** | `level-4460-land-miniature-garden-train.level.json` | 48×36 | 1728 | 14 | all | 5 | 66 | %96 | Easy |
| 16 | **Maglev Train** | `level-4461-land-maglev-train.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 17 | **Bicycle Pet Trailer** | `level-4462-land-bicycle-pet-trailer.level.json` | 48×36 | 1728 | 15 | all | 5 | 76 | %96 | Easy |
| 18 | **Electric Street Shuttle Pod** | `level-4463-land-electric-street-shuttle-pod.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 19 | **Rail Snow-Broom Car** | `level-4464-land-rail-snow-broom.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 20 | **Multi-Axle Heavy Hauler** | `level-4465-land-multi-axle-heavy-hauler.level.json` | 48×36 | 1728 | 14 | all | 5 | 71 | %96 | Easy |
| 21 | **Suspended Monorail** | `level-4466-lv3-suspended-monorail.level.json` | 48×36 | 1728 | 14 | all | 5 | 71 | %96 | Easy |
| 22 | **Rubber-Tired City Tour Train** | `level-4467-lv3-rubber-tired-tour-train.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 23 | **Low-Profile Electric Mine Locomotive** | `level-4468-lv3-low-mine-locomotive.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 24 | **Two-Wheel Recumbent Bicycle** | `level-4469-lv3-two-wheel-recumbent-bicycle.level.json` | 48×36 | 1728 | 14 | all | 5 | 72 | %96 | Easy |
| 25 | **Rail Switch Panel Work Train** | `level-4470-lv3-rail-switch-work-train.level.json` | 48×36 | 1728 | 14 | all | 5 | 72 | %96 | Easy |
| 26 | **Sideways-Wheel Walking Aid Concept** | `level-4472-lv3-sideways-rollator-concept.level.json` | 48×36 | 1728 | 13 | all | 5 | 72 | %96 | Easy |
| 27 | **Low Greenhouse Row Harvester** | `level-4473-lv3-greenhouse-low-harvester.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 28 | **Gullwing Beehive Transport Trailer** | `level-4474-lv3-beehive-transport-trailer.level.json` | 48×36 | 1728 | 14 | all | 5 | 74 | %96 | Easy |
| 29 | **Dog Sled with Twin-Ski Trailer** | `level-4475-lv3-dog-sled-ski-trailer.level.json` | 48×36 | 1728 | 13 | all | 5 | 63 | %96 | Easy |
| 30 | **Historic Lidded Handcart** | `level-4478-lv4-covered-historic-handcart.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 31 | **Penny-Farthing Bicycle** | `level-4479-lv4-penny-farthing-front-wheel.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 32 | **Mountain Rack Railway Locomotive** | `level-4480-lv4-rack-rail-mountain-engine.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 33 | **Rail Survey Car with Turntable** | `level-4481-lv4-rail-survey-turntable.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 34 | **Amphibious Bus Coming Ashore** | `level-4482-lv4-amphibious-bus-landing.level.json` | 48×36 | 1728 | 11 | all | 5 | 62 | %96 | Easy |
| 35 | **Electric Park Maintenance Trike** | `level-4483-lv4-electric-park-maintenance-trike.level.json` | 48×36 | 1728 | 14 | all | 5 | 68 | %96 | Easy |
| 36 | **Asymmetric Funicular Service Cabin** | `level-4484-lv4-asymmetric-funicular-service-cabin.level.json` | 48×36 | 1728 | 13 | all | 5 | 60 | %96 | Easy |
| 37 | **Tracked Nursery Cart with Upright Tubes** | `level-4485-lv4-tracked-nursery-pipe-cart.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 38 | **Motorcycle** | `level-427-land-motorcycle.level.json` | 48×48 | 2304 | 8 | all | 5 | 68 | %92 | Easy |
| 39 | **Armored Truck** | `level-2672-land-armored-truck.level.json` | 48×48 | 2304 | 9 | all | 5 | 63 | %92 | Easy |
| 40 | **Articulated City Bus** | `level-3470-land-articulated-city-bus.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %92 | Easy |
| 41 | **Rubber-Tyred Metro** | `level-4459-land-rubber-tyred-metro.level.json` | 48×36 | 1728 | 12 | all | 5 | 77 | %92 | Easy |
| 42 | **Narrow-Street Dual-Station Service Vehicle** | `level-4476-lv4-dual-wheel-street-service.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %92 | Easy |
| 43 | **Go-Kart** | `level-428-land-go-kart.level.json` | 48×48 | 2304 | 8 | all | 5 | 71 | %88 | Medium |
| 44 | **Unicycle** | `level-2673-land-unicycle.level.json` | 48×48 | 2304 | 9 | all | 5 | 70 | %88 | Medium |
| 45 | **Tunnel Wall Washing Bus** | `level-4471-lv3-tunnel-wall-washer.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %88 | Medium |
| 46 | **Delivery Van** | `level-429-land-delivery-van.level.json` | 48×48 | 2304 | 9 | all | 5 | 71 | %83 | Medium |
| 47 | **Cable Car** | `level-2674-land-cable-car.level.json` | 48×48 | 2304 | 8 | sides | 5 | 71 | %83 | Medium |
| 48 | **Ambulance** | `level-430-land-ambulance.level.json` | 48×48 | 2304 | 9 | all | 5 | 71 | %79 | Medium |
| 49 | **Tandem Bicycle** | `level-2675-land-tandem-bicycle.level.json` | 48×48 | 2304 | 9 | sides | 5 | 70 | %79 | Medium |
| 50 | **Police Car** | `level-431-land-police-car.level.json` | 48×48 | 2304 | 9 | all | 5 | 69 | %75 | Medium |
| 51 | **Snowplow** | `level-2676-land-snowplow.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %75 | Medium |
| 52 | **Travel Trailer** | `level-3471-land-travel-trailer.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %75 | Medium |
| 53 | **Horse Carriage** | `level-2677-land-horse-carriage.level.json` | 48×48 | 2304 | 9 | all | 5 | 78 | %71 | Medium |
| 54 | **Subway Train** | `level-2678-land-subway-train.level.json` | 48×48 | 2304 | 10 | all | 5 | 62 | %71 | Medium |
| 55 | **Camper Van** | `level-432-land-camper-van.level.json` | 48×48 | 2304 | 10 | all | 5 | 74 | %67 | Medium |
| 56 | **Rickshaw** | `level-2679-land-rickshaw.level.json` | 48×48 | 2304 | 11 | all | 5 | 75 | %62 | Hard |
| 57 | **Funicular** | `level-2680-land-funicular.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %62 | Hard |
| 58 | **Garbage Truck** | `level-433-land-garbage-truck.level.json` | 48×48 | 2304 | 11 | all | 5 | 70 | %58 | Hard |
| 59 | **Food Truck** | `level-2681-land-food-truck.level.json` | 48×48 | 2304 | 11 | all | 5 | 71 | %54 | Hard |
| 60 | **Freight Train** | `level-2682-land-freight-train.level.json` | 48×48 | 2304 | 11 | all | 5 | 73 | %54 | Hard |
| 61 | **Monster Truck** | `level-434-land-monster-truck.level.json` | 48×48 | 2304 | 10 | all | 5 | 74 | %50 | Hard |
| 62 | **Tram** | `level-435-land-tram.level.json` | 48×48 | 2304 | 9 | all | 5 | 72 | %42 | Expert |
| 63 | **Steam Train** | `level-436-land-steam-train.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %38 | Expert |
| 64 | **Mobile Library** | `level-3469-land-mobile-library.level.json` | 48×36 | 1728 | 15 | all | 5 | 66 | %38 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Double-Reed Duduk, Bandoneon, Alphorn and Wooden Stand, Balafon,
  Hang Drum, Bodhrán, Sitar, Erhu, Nyckelharpa, Vibraphone, Dizi Flute Membrane Window, Sheng Mouth Organ, Seated
  Pedal Harmonium, Horsehead Morin Khuur, Single-Resonator Berimbau, Polished Sousaphone, Two-Tongued Teponaztli,
  Copper Orchestral Timpani, Double-Bend Bass Clarinet, Two-Antenna Theremin, Two Rows of an Andean Siku, Rebab with
  Hide Soundboard, Theorbo's Extended Bass Strings, Santur and Two Mallets, Floor-Resting Didgeridoo, Seated Wooden
  Cajón, Gourd Kora with Split String Fans, Taiko with Two Large Sticks, Jouhikko with a Bowed Frame, Cuíca Friction
  Drum), `LevelsToBeAdded/`'daki `active-theme-expansion-2/instruments/`, `active-theme-expansion-3/instruments/` ve
  `active-theme-expansion-4/instruments/` paketlerinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin
  arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%83); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 64 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Music Triangle** | `level-437-music-triangle.level.json` | 48×36 | 1728 | 5 | all | 5 | 72 | %100 | Easy |
| 2 | **Oud** | `level-3479-music-oud.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %100 | Easy |
| 3 | **Alphorn and Wooden Stand** | `level-4488-music-alphorn-wooden-stand.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %100 | Easy |
| 4 | **Double-Bend Bass Clarinet** | `level-4504-in3-low-bass-clarinet.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %100 | Easy |
| 5 | **Two-Antenna Theremin** | `level-4505-in3-theremin-antennas.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %100 | Easy |
| 6 | **Rebab with Hide Soundboard** | `level-4507-in4-rebab-hide-soundboard.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %100 | Easy |
| 7 | **Seated Wooden Cajón** | `level-4511-in4-seated-wooden-cajon.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %100 | Easy |
| 8 | **Maracas** | `level-438-music-maracas.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 9 | **Harmonica** | `level-2695-music-harmonica.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %96 | Easy |
| 10 | **Kalimba** | `level-3476-music-kalimba.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 11 | **Ocarina** | `level-3477-music-ocarina.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %96 | Easy |
| 12 | **Baglama** | `level-3478-music-baglama.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %96 | Easy |
| 13 | **Ney Flute** | `level-3480-music-ney.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %96 | Easy |
| 14 | **Qanun** | `level-3481-music-qanun.level.json` | 48×36 | 1728 | 6 | all | 5 | 61 | %96 | Easy |
| 15 | **Kemence** | `level-3482-music-kemence.level.json` | 48×36 | 1728 | 7 | all | 5 | 59 | %96 | Easy |
| 16 | **Steelpan** | `level-3483-music-steelpan.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 17 | **Hurdy-Gurdy** | `level-3484-music-hurdy-gurdy.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 18 | **Glass Harmonica** | `level-3485-music-glass-harmonica.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 19 | **Double-Reed Duduk** | `level-4486-music-double-reed-duduk.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 20 | **Bandoneon** | `level-4487-music-bandoneon.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 21 | **Balafon** | `level-4489-music-balafon.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 22 | **Hang Drum** | `level-4490-music-hang-drum.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 23 | **Bodhrán** | `level-4491-music-bodhran.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 24 | **Erhu** | `level-4493-music-erhu.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 25 | **Nyckelharpa** | `level-4494-music-nyckelharpa.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 26 | **Vibraphone** | `level-4495-music-vibraphone.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 27 | **Dizi Flute Membrane Window** | `level-4496-in3-dizi-membrane-window.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 28 | **Seated Pedal Harmonium** | `level-4498-in3-seated-pedal-harmonium.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 29 | **Single-Resonator Berimbau** | `level-4500-in3-berimbau-gourd.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 30 | **Polished Sousaphone** | `level-4501-in3-sousaphone-wrap.level.json` | 48×36 | 1728 | 10 | all | 5 | 76 | %96 | Easy |
| 31 | **Two-Tongued Teponaztli** | `level-4502-in3-teponaztli-dual-tongue.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %96 | Easy |
| 32 | **Copper Orchestral Timpani** | `level-4503-in3-copper-timpani.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 33 | **Two Rows of an Andean Siku** | `level-4506-in4-andean-siku-two-rows.level.json` | 48×36 | 1728 | 7 | all | 5 | 67 | %96 | Easy |
| 34 | **Theorbo's Extended Bass Strings** | `level-4508-in4-theorbo-extended-bass-strings.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %96 | Easy |
| 35 | **Santur and Two Mallets** | `level-4509-in4-trapezoid-santur-mallets.level.json` | 48×36 | 1728 | 7 | all | 5 | 57 | %96 | Easy |
| 36 | **Floor-Resting Didgeridoo** | `level-4510-in4-long-didgeridoo.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 37 | **Gourd Kora with Split String Fans** | `level-4512-in4-gourd-kora-string-fans.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %96 | Easy |
| 38 | **Taiko with Two Large Sticks** | `level-4513-in4-taiko-two-large-sticks.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 39 | **Jouhikko with a Bowed Frame** | `level-4514-in4-jouhikko-bowed-frame.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %96 | Easy |
| 40 | **Cuíca Friction Drum** | `level-4515-in4-cuica-friction-drum.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %96 | Easy |
| 41 | **Tambourine** | `level-439-music-tambourine.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %92 | Easy |
| 42 | **French Horn** | `level-2696-music-french-horn.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %92 | Easy |
| 43 | **Sheng Mouth Organ** | `level-4497-in3-sheng-mouth-organ.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %92 | Easy |
| 44 | **Horsehead Morin Khuur** | `level-4499-in3-morin-khuur.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %92 | Easy |
| 45 | **Drum** | `level-440-music-drum.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %88 | Medium |
| 46 | **Cymbals** | `level-2697-music-cymbals.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %88 | Medium |
| 47 | **Trumpet** | `level-441-music-trumpet.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %83 | Medium |
| 48 | **Clarinet** | `level-2698-music-clarinet.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %83 | Medium |
| 49 | **Sitar** | `level-4492-music-sitar.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %83 | Medium |
| 50 | **Xylophone** | `level-442-music-xylophone.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %79 | Medium |
| 51 | **Tuba** | `level-2699-music-tuba.level.json` | 48×36 | 1728 | 7 | all | 5 | 60 | %79 | Medium |
| 52 | **Guitar** | `level-443-music-guitar.level.json` | 48×36 | 1728 | 7 | sides | 5 | 60 | %75 | Medium |
| 53 | **Ukulele** | `level-2700-music-ukulele.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %75 | Medium |
| 54 | **Oboe** | `level-2701-music-oboe.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %71 | Medium |
| 55 | **Violin** | `level-444-music-violin.level.json` | 48×36 | 1728 | 8 | sides | 5 | 71 | %67 | Medium |
| 56 | **Cello** | `level-2702-music-cello.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %67 | Medium |
| 57 | **Double Bass** | `level-2703-music-double-bass.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %62 | Hard |
| 58 | **Bongo Drums** | `level-2704-music-bongo-drums.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %62 | Hard |
| 59 | **Saxophone** | `level-445-music-saxophone.level.json` | 48×36 | 1728 | 8 | bottom | 5 | 62 | %58 | Hard |
| 60 | **Bagpipes** | `level-2705-music-bagpipes.level.json` | 48×36 | 1728 | 8 | all | 5 | 75 | %54 | Hard |
| 61 | **Harp** | `level-446-music-harp.level.json` | 48×36 | 1728 | 7 | bottom | 5 | 69 | %50 | Hard |
| 62 | **Pipe Organ** | `level-2706-music-pipe-organ.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %46 | Hard |
| 63 | **Accordion** | `level-447-music-accordion.level.json` | 48×36 | 1728 | 8 | all | 5 | 61 | %42 | Expert |
| 64 | **Piano** | `level-448-music-piano.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %38 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Badminton Doubles Court, Balance Board Course, Rhythmic
  Gymnastics Disc Podium, Figure Skating Ice Patterns, Disc Golf Basket, Bocce Lanes, Field Hockey Shooting Circle,
  Competition Trampoline, Handball Goal Area, Cross-Country Ski Turn, Speed-Skating Crossover on Ice, Artistic
  Swimming Circle, Weightlifting Platform Plates, Wall-to-Wall Parkour, Red and Green Canoe Slalom Gates, Sailing Race
  with Two Buoys, Air Hockey Perforated Surface, Six-Pocket Billiards Table, Squash Front-Wall Target Stripes, Banked
  Ice Luge Bend, Futsal Goal with Three Target Zones, Floorball Goal and Perforated Ball, Two-Lane Speed Climbing
  Wall, Paddleboard with Grip Foot Zones, Dartboard Triple-Ring Sectors, Unicycle Cone Slalom, Wheelchair Basketball
  Tire Tracks, Gymnastics Rings on Two Straps, Double Dutch Crossing Ropes, Pickleball Paddle and Ball Serve Grid),
  `LevelsToBeAdded/`'daki `active-theme-expansion-2/sports/`, `active-theme-expansion-3/sports/` ve
  `active-theme-expansion-4/sports/` paketlerinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%92); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 64 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Dumbbell** | `level-449-sport-dumbbell.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %100 | Easy |
| 2 | **Curling House** | `level-3489-sport-curling-house.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %100 | Easy |
| 3 | **Rugby Goal Posts** | `level-3492-sport-rugby-posts.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %100 | Easy |
| 4 | **Jumping Hurdles** | `level-3495-sport-jumping-hurdles.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %100 | Easy |
| 5 | **Balance Board Course** | `level-4517-sport-balance-board-course.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %100 | Easy |
| 6 | **Cross-Country Ski Turn** | `level-4525-sport-cross-country-ski-turn.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %100 | Easy |
| 7 | **Speed-Skating Crossover on Ice** | `level-4526-st3-speed-skate-crossover.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %100 | Easy |
| 8 | **Wall-to-Wall Parkour** | `level-4529-st3-wall-to-wall-parkour.level.json` | 48×36 | 1728 | 13 | all | 5 | 71 | %100 | Easy |
| 9 | **Red and Green Canoe Slalom Gates** | `level-4530-st3-kayak-slalom-gates.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %100 | Easy |
| 10 | **Sailing Race with Two Buoys** | `level-4531-st3-sailing-race-buoys.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %100 | Easy |
| 11 | **Squash Front-Wall Target Stripes** | `level-4534-st3-squash-front-target.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %100 | Easy |
| 12 | **Banked Ice Luge Bend** | `level-4535-st3-banked-ice-luge.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %100 | Easy |
| 13 | **Wheelchair Basketball Tire Tracks** | `level-4542-so4-wheelchair-basketball-tracks.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %100 | Easy |
| 14 | **Soccer Ball** | `level-450-sport-soccer-ball.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %96 | Easy |
| 15 | **Archery Target Lane** | `level-3486-sport-archery-target-range.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 16 | **Fencing Piste** | `level-3487-sport-fencing-piste.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %96 | Easy |
| 17 | **Rowing Race Lane** | `level-3488-sport-rowing-race-lane.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 18 | **Cricket Wickets** | `level-3490-sport-cricket-wickets.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 19 | **Baseball Diamond** | `level-3491-sport-baseball-diamond.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %96 | Easy |
| 20 | **Badminton Doubles Court** | `level-4516-sport-badminton-doubles-court.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %96 | Easy |
| 21 | **Rhythmic Gymnastics Disc Podium** | `level-4518-sport-rhythmic-gymnastics-disc-podium.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 22 | **Disc Golf Basket** | `level-4520-sport-disc-golf-basket.level.json` | 48×36 | 1728 | 11 | all | 5 | 59 | %96 | Easy |
| 23 | **Bocce Lanes** | `level-4521-sport-bocce-lanes.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 24 | **Field Hockey Shooting Circle** | `level-4522-sport-field-hockey-circle.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %96 | Easy |
| 25 | **Competition Trampoline** | `level-4523-sport-competition-trampoline.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 26 | **Handball Goal Area** | `level-4524-sport-handball-goal-area.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 27 | **Weightlifting Platform Plates** | `level-4528-st3-lifting-colored-plates.level.json` | 48×36 | 1728 | 14 | all | 5 | 62 | %96 | Easy |
| 28 | **Air Hockey Perforated Surface** | `level-4532-st3-air-hockey-perforations.level.json` | 48×36 | 1728 | 12 | all | 5 | 65 | %96 | Easy |
| 29 | **Six-Pocket Billiards Table** | `level-4533-st3-six-pocket-billiards.level.json` | 48×36 | 1728 | 12 | all | 5 | 64 | %96 | Easy |
| 30 | **Futsal Goal with Three Target Zones** | `level-4536-so4-futsal-three-target-zones.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 31 | **Floorball Goal and Perforated Ball** | `level-4537-so4-floorball-goal-perforated-ball.level.json` | 48×36 | 1728 | 9 | all | 5 | 61 | %96 | Easy |
| 32 | **Two-Lane Speed Climbing Wall** | `level-4538-so4-speed-climbing-wall-two-lanes.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 33 | **Paddleboard with Grip Foot Zones** | `level-4539-so4-paddleboard-grip-foot-zones.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 34 | **Dartboard Triple-Ring Sectors** | `level-4540-so4-dartboard-triple-ring-sectors.level.json` | 48×36 | 1728 | 8 | all | 5 | 60 | %96 | Easy |
| 35 | **Unicycle Cone Slalom** | `level-4541-so4-unicycle-cone-lane.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 36 | **Double Dutch Crossing Ropes** | `level-4544-so4-double-dutch-ropes.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 37 | **Pickleball Paddle and Ball Serve Grid** | `level-4545-so4-pickleball-serve-grid.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %96 | Easy |
| 38 | **Basketball** | `level-451-sport-basketball.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %92 | Easy |
| 39 | **Rugby Ball** | `level-2707-sport-rugby-ball.level.json` | 48×48 | 2304 | 5 | sides | 5 | 66 | %92 | Easy |
| 40 | **Climbing Wall** | `level-3493-sport-climbing-wall.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %92 | Easy |
| 41 | **Figure Skating Ice Patterns** | `level-4519-sport-figure-skating-ice-patterns.level.json` | 48×36 | 1728 | 7 | all | 5 | 59 | %92 | Easy |
| 42 | **Artistic Swimming Circle** | `level-4527-st3-artistic-swim-circle.level.json` | 48×36 | 1728 | 8 | all | 5 | 58 | %92 | Easy |
| 43 | **Gymnastics Rings on Two Straps** | `level-4543-so4-gymnastics-rings-straps.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %92 | Easy |
| 44 | **Shuttlecock** | `level-452-sport-shuttlecock.level.json` | 48×48 | 2304 | 8 | all | 5 | 65 | %88 | Medium |
| 45 | **Baseball** | `level-453-sport-baseball.level.json` | 48×48 | 2304 | 7 | all | 5 | 70 | %83 | Medium |
| 46 | **Tennis** | `level-454-sport-tennis.level.json` | 48×48 | 2304 | 7 | all | 5 | 68 | %79 | Medium |
| 47 | **Ping-Pong** | `level-455-sport-ping-pong.level.json` | 48×48 | 2304 | 9 | all | 5 | 72 | %75 | Medium |
| 48 | **Table Tennis** | `level-461-sport-table-tennis.level.json` | 48×48 | 2304 | 7 | all | 5 | 73 | %71 | Medium |
| 49 | **Cricket Bat** | `level-2708-sport-cricket-bat.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %71 | Medium |
| 50 | **Cycle Velodrome** | `level-3494-sport-cycle-velodrome.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %71 | Medium |
| 51 | **Golf** | `level-456-sport-golf.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 67 | %67 | Medium |
| 52 | **Surfboard** | `level-2709-sport-surfboard.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 70 | %67 | Medium |
| 53 | **Tennis Court** | `level-462-sport-tennis-court.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %62 | Hard |
| 54 | **Bowling** | `level-457-sport-bowling.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 76 | %58 | Hard |
| 55 | **Archery Target** | `level-2710-sport-archery-target.level.json` | 48×48 | 2304 | 9 | all | 5 | 64 | %58 | Hard |
| 56 | **Soccer Goal** | `level-463-sport-soccer-goal.level.json` | 48×48 | 2304 | 6 | all | 5 | 62 | %54 | Hard |
| 57 | **Boxing Glove** | `level-458-sport-boxing-glove.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %50 | Hard |
| 58 | **Basketball Hoop** | `level-464-sport-basketball-hoop.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %46 | Hard |
| 59 | **Hockey** | `level-459-sport-hockey.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 67 | %42 | Expert |
| 60 | **Roller Skate** | `level-460-sport-roller-skate.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 68 | %38 | Expert |
| 61 | **Soccer Field** | `level-465-sport-soccer-field.level.json` | 48×36 | 1728 | 6 | all | 5 | 58 | %33 | Expert |
| 62 | **Beach Volleyball** | `level-466-sport-beach-volleyball.level.json` | 48×48 | 2304 | 10 | all | 5 | 64 | %29 | Expert |
| 63 | **Swimming Pool** | `level-467-sport-swimming-pool.level.json` | 48×48 | 2304 | 7 | all | 5 | 73 | %25 | Expert |
| 64 | **Ski Slope** | `level-468-sport-ski-slope.level.json` | 48×48 | 2304 | 10 | all | 5 | 72 | %21 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (New Year Concert Balconies, New Year Postage Stamp, Twelve
  Grapes Plate, Japanese Kadomatsu Decoration, New Year Wish Wall, Pop-Up New Year Card, Illuminated Street Year
  Numerals, Light Parade on Ice, Silent Winter Lantern Procession, Cozy Winter Picnic, First Sunrise Binocular Stand,
  Vasilopita Slice with a Golden Coin, Hogmanay First-Foot Gift, Mochitsuki Rice Mortar, Year-End Memory Slip Jar, New
  Year Door-Knocking Puppets, Silent Midnight Celebration Signs, First New Year Breads from the Night Bakery,
  Post-Celebration Stage Decoration Shelf, New Year Pomegranate-Breaking Tradition, Midnight Harbor Light Boats,
  Japanese New Year Tako Kite, Korean New Year Yut Board, Lunar New Year Envelopes and Knot, Nowruz Wheat and Painted
  Eggs, Rotating Horse Shadow Lantern, First Ski Tracks of the Year, Two Date Stamps at Midnight, Desktop Month and
  Year Rings, Snow Signs and Their Long Shadows), `LevelsToBeAdded/`'daki `active-theme-expansion-2/new-year/`,
  `active-theme-expansion-3/new-year/` ve `active-theme-expansion-4/new-year/` paketlerinden; dosyaları raftakilerden
  sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%67); eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 64 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Bauble** | `level-469-newyear-bauble.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %100 | Easy |
| 2 | **New Year Concert Balconies** | `level-4546-newyear-new-year-concert-balconies.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %100 | Easy |
| 3 | **Japanese Kadomatsu Decoration** | `level-4549-newyear-kadomatsu-decoration.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %100 | Easy |
| 4 | **New Year Pomegranate-Breaking Tradition** | `level-4565-ny3-pomegranate-breaking-custom.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %100 | Easy |
| 5 | **Midnight Harbor Light Boats** | `level-4566-ny4-midnight-harbor-light-boats.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %100 | Easy |
| 6 | **First Ski Tracks of the Year** | `level-4572-ny4-first-ski-tracks.level.json` | 48×36 | 1728 | 8 | all | 5 | 74 | %100 | Easy |
| 7 | **Two Date Stamps at Midnight** | `level-4573-ny4-telescope-two-date-stamps.level.json` | 48×36 | 1728 | 8 | all | 5 | 74 | %100 | Easy |
| 8 | **Snow Signs and Their Long Shadows** | `level-4575-ny4-snow-signs-shadow-installation.level.json` | 48×36 | 1728 | 7 | all | 5 | 73 | %100 | Easy |
| 9 | **Candy Cane** | `level-470-newyear-candy-cane.level.json` | 48×48 | 2304 | 5 | all | 5 | 69 | %96 | Easy |
| 10 | **Calendar Page** | `level-2711-newyear-calendar-page.level.json` | 48×48 | 2304 | 6 | all | 5 | 61 | %96 | Easy |
| 11 | **Paper Snowflake Chain** | `level-3496-newyear-paper-snowflake-chain.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %96 | Easy |
| 12 | **New Year Market Stall** | `level-3498-newyear-new-year-market-stall.level.json` | 48×36 | 1728 | 11 | all | 5 | 63 | %96 | Easy |
| 13 | **Snowy Window Lights** | `level-3499-newyear-snowy-window-lights.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 14 | **Cookie Cutter Collection** | `level-3501-newyear-cookie-cutter-collection.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %96 | Easy |
| 15 | **Year-End Calendar Turn** | `level-3502-newyear-year-end-calendar-turn.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 16 | **Ice-Rink Clock** | `level-3504-newyear-ice-rink-clock.level.json` | 48×36 | 1728 | 11 | all | 5 | 63 | %96 | Easy |
| 17 | **Rooftop String Lights** | `level-3505-newyear-rooftop-string-lights.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 18 | **Twelve Grapes Plate** | `level-4548-newyear-twelve-grapes-plate.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %96 | Easy |
| 19 | **Pop-Up New Year Card** | `level-4551-newyear-popup-new-year-card.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 20 | **Illuminated Street Year Numerals** | `level-4552-newyear-street-new-year-numerals.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 21 | **Light Parade on Ice** | `level-4553-newyear-light-parade-on-ice.level.json` | 48×36 | 1728 | 15 | all | 5 | 72 | %96 | Easy |
| 22 | **Silent Winter Lantern Procession** | `level-4554-newyear-silent-lantern-procession.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 23 | **Vasilopita Slice with a Golden Coin** | `level-4557-ny3-vasilopita-coin-slice.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 24 | **Mochitsuki Rice Mortar** | `level-4559-ny3-mochitsuki-mortar.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %96 | Easy |
| 25 | **Year-End Memory Slip Jar** | `level-4560-ny3-year-memory-jar.level.json` | 48×36 | 1728 | 15 | all | 5 | 68 | %96 | Easy |
| 26 | **New Year Door-Knocking Puppets** | `level-4561-ny3-new-year-door-knock-puppets.level.json` | 48×36 | 1728 | 14 | all | 5 | 72 | %96 | Easy |
| 27 | **Post-Celebration Stage Decoration Shelf** | `level-4564-ny3-post-party-stage-shelf.level.json` | 48×36 | 1728 | 15 | all | 5 | 72 | %96 | Easy |
| 28 | **Japanese New Year Tako Kite** | `level-4567-ny4-japanese-new-year-tako.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 29 | **Korean New Year Yut Board** | `level-4568-ny4-korean-yut-game-board.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 30 | **Lunar New Year Envelopes and Knot** | `level-4569-ny4-lunar-red-envelopes-knot.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 31 | **Nowruz Wheat and Painted Eggs** | `level-4570-ny4-nowruz-wheat-eggs.level.json` | 48×36 | 1728 | 13 | all | 5 | 70 | %96 | Easy |
| 32 | **Rotating Horse Shadow Lantern** | `level-4571-ny4-lantern-rotating-horse-shadow.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 33 | **Desktop Month and Year Rings** | `level-4574-ny4-desktop-month-year-rings.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 34 | **Gift** | `level-471-newyear-gift.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %92 | Easy |
| 35 | **Hot Cocoa** | `level-2712-newyear-hot-cocoa.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %92 | Easy |
| 36 | **Snowy Village** | `level-3497-newyear-snowy-village.level.json` | 48×36 | 1728 | 14 | all | 5 | 65 | %92 | Easy |
| 37 | **Midnight Confetti Scene** | `level-3500-newyear-midnight-confetti-scene.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %92 | Easy |
| 38 | **First Sunrise Binocular Stand** | `level-4556-ny3-new-year-sunrise-binoculars.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %92 | Easy |
| 39 | **First New Year Breads from the Night Bakery** | `level-4563-ny3-first-new-year-breads.level.json` | 48×36 | 1728 | 12 | all | 5 | 56 | %92 | Easy |
| 40 | **Bell** | `level-472-newyear-bell.level.json` | 48×36 | 1728 | 8 | all | 5 | 59 | %88 | Medium |
| 41 | **Ice Skates** | `level-2713-newyear-ice-skates.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %88 | Medium |
| 42 | **New Year Postage Stamp** | `level-4547-newyear-new-year-postage-stamp.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %88 | Medium |
| 43 | **Hogmanay First-Foot Gift** | `level-4558-ny3-hogmanay-first-foot-gift.level.json` | 48×36 | 1728 | 13 | all | 5 | 68 | %88 | Medium |
| 44 | **Santa Hat** | `level-473-newyear-santa-hat.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %83 | Medium |
| 45 | **Mistletoe** | `level-2714-newyear-mistletoe.level.json` | 48×36 | 1728 | 7 | all | 5 | 67 | %83 | Medium |
| 46 | **Lighted Door Wreath** | `level-3503-newyear-lighted-door-wreath.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %83 | Medium |
| 47 | **Stocking** | `level-474-newyear-stocking.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %79 | Medium |
| 48 | **Party Horn** | `level-2715-newyear-party-horn.level.json` | 48×48 | 2304 | 7 | all | 5 | 70 | %79 | Medium |
| 49 | **Gingerbread** | `level-475-newyear-gingerbread.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 58 | %75 | Medium |
| 50 | **Ice Castle** | `level-2716-newyear-ice-castle.level.json` | 48×36 | 1728 | 7 | all | 5 | 71 | %75 | Medium |
| 51 | **New Year Wish Wall** | `level-4550-newyear-new-year-wish-wall.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %75 | Medium |
| 52 | **Wreath** | `level-2717-newyear-wreath.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %71 | Medium |
| 53 | **Silent Midnight Celebration Signs** | `level-4562-ny3-midnight-silent-signs.level.json` | 48×36 | 1728 | 13 | all | 6 | 70 | %71 | Medium |
| 54 | **Snowman** | `level-476-newyear-snowman.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %67 | Medium |
| 55 | **Paper Lantern** | `level-2718-newyear-paper-lantern.level.json` | 48×36 | 1728 | 7 | all | 5 | 71 | %67 | Medium |
| 56 | **Cozy Winter Picnic** | `level-4555-newyear-cozy-winter-picnic.level.json` | 48×36 | 1728 | 13 | all | 5 | 66 | %67 | Medium |
| 57 | **Woolly Scarf** | `level-2719-newyear-woolly-scarf.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %62 | Hard |
| 58 | **Confetti** | `level-2720-newyear-confetti.level.json` | 48×48 | 2304 | 9 | all | 5 | 71 | %62 | Hard |
| 59 | **Reindeer** | `level-477-newyear-reindeer.level.json` | 48×36 | 1728 | 8 | sides | 5 | 65 | %58 | Hard |
| 60 | **Countdown Clock** | `level-2721-newyear-countdown-clock.level.json` | 48×48 | 2304 | 11 | all | 5 | 72 | %54 | Hard |
| 61 | **Sleigh** | `level-478-newyear-sleigh.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 69 | %50 | Hard |
| 62 | **Garland** | `level-2722-newyear-garland.level.json` | 48×48 | 2304 | 11 | all | 5 | 62 | %46 | Hard |
| 63 | **New Year Tree** | `level-479-newyear-tree.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %42 | Expert |
| 64 | **Fireworks** | `level-480-newyear-fireworks.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %38 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Spider-Pattern Window Curtain, Toy Skeleton Band, Black Cat
  Shadow on Stairs, Colorful Potion Labels, Pumpkin Wall Clock, Witch Broom Parking Rack, Glowing-Tooth Doorway, Pet
  Costume Parade, Caped Paper Puppet, Paper Hands Behind the Curtain, Rubber-Eye Candy Dispenser, Monster Costume
  Fitting, Glow Chalk Labyrinth, Bat-Wing Shadow Fan, Bubbles with Spider Silhouettes, Creaking Crooked Stage Stairs,
  Foam Monster Jaw Costume Mold, Ghost Radio Theatre Stage, Toy Train Leaving Ghost Station, Folded Paper Eye
  Lampshade, Dried-Leaf Ghosts in a Jar, Caramel Apple Stall Reflections, Oversized Soft Monster Costume Feet, Glowing
  Skeleton Gloves on a Stage Line, Orange Monster Tracks in Fog, Four Frames of a Ghost Animation, Accordion Paper Cat
  at a Window, Candy Jar with Ribbon and Skull Label, Carved Turnip Lantern, Cardboard Witch Shoe with a Striped
  Sock), `LevelsToBeAdded/`'daki `active-theme-expansion-2/halloween/`, `active-theme-expansion-3/halloween/` ve
  `active-theme-expansion-4/halloween/` paketlerinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%67); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 64 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Candy** | `level-481-halloween-candy.level.json` | 48×48 | 2304 | 7 | all | 5 | 70 | %100 | Easy |
| 2 | **Bat Corridor** | `level-3507-halloween-bat-corridor.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %100 | Easy |
| 3 | **Black Cat Shadow on Stairs** | `level-4578-halloween-black-cat-stair-shadow.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %100 | Easy |
| 4 | **Caped Paper Puppet** | `level-4584-halloween-caped-paper-puppet.level.json` | 48×36 | 1728 | 14 | all | 5 | 72 | %100 | Easy |
| 5 | **Oversized Soft Monster Costume Feet** | `level-4598-ha4-oversized-costume-feet.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %100 | Easy |
| 6 | **Glowing Skeleton Gloves on a Stage Line** | `level-4599-ha4-glow-skeleton-gloves.level.json` | 48×36 | 1728 | 6 | all | 5 | 72 | %100 | Easy |
| 7 | **Orange Monster Tracks in Fog** | `level-4600-ha4-orange-monster-tracks-in-fog.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %100 | Easy |
| 8 | **Ghost** | `level-482-halloween-ghost.level.json` | 48×48 | 2304 | 5 | bottom | 5 | 72 | %96 | Easy |
| 9 | **Skeleton** | `level-2723-halloween-skeleton.level.json` | 48×48 | 2304 | 5 | bottom | 5 | 68 | %96 | Easy |
| 10 | **Pumpkin Mask Workshop** | `level-3506-halloween-pumpkin-mask-workshop.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 11 | **Shadowy Greenhouse** | `level-3509-halloween-shadowy-greenhouse.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %96 | Easy |
| 12 | **Candy Corn Jar** | `level-3510-halloween-candy-corn-jar.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 13 | **Foggy Gate Arch** | `level-3512-halloween-foggy-gate-arch.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 14 | **Ghost in the Mirror** | `level-3513-halloween-ghost-in-the-mirror.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 15 | **Orange Glass Lantern** | `level-3514-halloween-orange-glass-lantern.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 16 | **Costume Shop Window** | `level-3515-halloween-costume-shop-window.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 17 | **Toy Skeleton Band** | `level-4577-halloween-toy-skeleton-band.level.json` | 48×36 | 1728 | 11 | all | 5 | 60 | %96 | Easy |
| 18 | **Witch Broom Parking Rack** | `level-4581-halloween-witch-broom-parking-rack.level.json` | 48×36 | 1728 | 14 | all | 5 | 71 | %96 | Easy |
| 19 | **Glowing-Tooth Doorway** | `level-4582-halloween-glowing-tooth-doorway.level.json` | 48×36 | 1728 | 9 | all | 5 | 74 | %96 | Easy |
| 20 | **Pet Costume Parade** | `level-4583-halloween-pet-costume-parade.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 21 | **Rubber-Eye Candy Dispenser** | `level-4586-ha3-rubber-eye-candy-machine.level.json` | 48×36 | 1728 | 15 | all | 5 | 68 | %96 | Easy |
| 22 | **Monster Costume Fitting** | `level-4587-ha3-monster-costume-fitting.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %96 | Easy |
| 23 | **Glow Chalk Labyrinth** | `level-4588-ha3-glow-chalk-labyrinth.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 24 | **Bat-Wing Shadow Fan** | `level-4589-ha3-bat-wing-shadow-fan.level.json` | 48×36 | 1728 | 12 | all | 5 | 63 | %96 | Easy |
| 25 | **Bubbles with Spider Silhouettes** | `level-4590-ha3-spider-silhouette-bubbles.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 26 | **Creaking Crooked Stage Stairs** | `level-4591-ha3-creaking-false-stairs.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 27 | **Foam Monster Jaw Costume Mold** | `level-4592-ha3-foam-jaw-mold.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 28 | **Ghost Radio Theatre Stage** | `level-4593-ha3-ghost-radio-theatre.level.json` | 48×36 | 1728 | 12 | all | 5 | 64 | %96 | Easy |
| 29 | **Toy Train Leaving Ghost Station** | `level-4594-ha3-ghost-station-toy-train.level.json` | 48×36 | 1728 | 14 | all | 5 | 71 | %96 | Easy |
| 30 | **Dried-Leaf Ghosts in a Jar** | `level-4596-ha4-leaf-ghosts-in-jar.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %96 | Easy |
| 31 | **Caramel Apple Stall Reflections** | `level-4597-ha4-caramel-apple-stall-gloss.level.json` | 48×36 | 1728 | 11 | all | 5 | 61 | %96 | Easy |
| 32 | **Four Frames of a Ghost Animation** | `level-4601-ha4-four-frame-ghost-animation.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %96 | Easy |
| 33 | **Accordion Paper Cat at a Window** | `level-4602-ha4-accordion-paper-cat-window.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 34 | **Candy Jar with Ribbon and Skull Label** | `level-4603-ha4-skull-labeled-candy-jar.level.json` | 48×36 | 1728 | 14 | all | 5 | 65 | %96 | Easy |
| 35 | **Carved Turnip Lantern** | `level-4604-ha4-carved-turnip-lantern.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 36 | **Cardboard Witch Shoe with a Striped Sock** | `level-4605-ha4-striped-sock-witch-shoe.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %96 | Easy |
| 37 | **Bat** | `level-483-halloween-bat.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %92 | Easy |
| 38 | **Candy Corn** | `level-2724-halloween-candy-corn.level.json` | 48×48 | 2304 | 6 | all | 5 | 73 | %92 | Easy |
| 39 | **Paper Hands Behind the Curtain** | `level-4585-halloween-paper-hands-behind-curtain.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %92 | Easy |
| 40 | **Folded Paper Eye Lampshade** | `level-4595-ha3-folded-paper-eye-shade.level.json` | 48×36 | 1728 | 15 | all | 6 | 69 | %92 | Easy |
| 41 | **Witch Hat** | `level-484-halloween-witch-hat.level.json` | 48×48 | 2304 | 6 | sides | 5 | 69 | %88 | Medium |
| 42 | **Tombstone** | `level-2725-halloween-tombstone.level.json` | 48×48 | 2304 | 6 | sides | 5 | 65 | %88 | Medium |
| 43 | **Witch’s Bookshelf** | `level-3508-halloween-witchs-bookshelf.level.json` | 48×36 | 1728 | 13 | all | 5 | 76 | %88 | Medium |
| 44 | **Jack-o'-Lantern** | `level-485-halloween-jack-o-lantern.level.json` | 48×48 | 2304 | 7 | all | 5 | 68 | %83 | Medium |
| 45 | **Mummy** | `level-2726-halloween-mummy.level.json` | 48×48 | 2304 | 7 | all | 5 | 64 | %83 | Medium |
| 46 | **Spider-Pattern Window Curtain** | `level-4576-halloween-spider-pattern-curtain.level.json` | 48×36 | 1728 | 13 | all | 5 | 63 | %83 | Medium |
| 47 | **Colorful Potion Labels** | `level-4579-halloween-colorful-potion-labels.level.json` | 48×36 | 1728 | 14 | all | 5 | 71 | %83 | Medium |
| 48 | **Spider Web** | `level-486-halloween-spider-web.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %79 | Medium |
| 49 | **Magic Potion** | `level-2727-halloween-magic-potion.level.json` | 48×48 | 2304 | 7 | all | 5 | 65 | %79 | Medium |
| 50 | **Glowing Door Knocker** | `level-3511-halloween-glowing-door-knocker.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %79 | Medium |
| 51 | **Candle** | `level-487-halloween-candle.level.json` | 48×48 | 2304 | 9 | all | 5 | 69 | %75 | Medium |
| 52 | **Pumpkin Patch** | `level-2728-halloween-pumpkin-patch.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %75 | Medium |
| 53 | **Vampire Cape** | `level-2729-halloween-vampire-cape.level.json` | 48×48 | 2304 | 7 | all | 5 | 63 | %71 | Medium |
| 54 | **Raven** | `level-2730-halloween-raven.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 71 | %71 | Medium |
| 55 | **Cauldron** | `level-488-halloween-cauldron.level.json` | 48×36 | 1728 | 7 | all | 5 | 60 | %67 | Medium |
| 56 | **Pumpkin Wall Clock** | `level-4580-halloween-pumpkin-wall-clock.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %67 | Medium |
| 57 | **Scarecrow** | `level-2731-halloween-scarecrow.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %62 | Hard |
| 58 | **Monster Mask** | `level-2732-halloween-monster-mask.level.json` | 48×48 | 2304 | 8 | all | 5 | 72 | %62 | Hard |
| 59 | **Black Cat** | `level-489-halloween-black-cat.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %58 | Hard |
| 60 | **Spell Book** | `level-2733-halloween-spell-book.level.json` | 48×48 | 2304 | 9 | all | 5 | 74 | %54 | Hard |
| 61 | **Broomstick** | `level-490-halloween-broomstick.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %50 | Hard |
| 62 | **Treat Bag** | `level-2734-halloween-treat-bag.level.json` | 48×48 | 2304 | 9 | sides | 5 | 68 | %46 | Hard |
| 63 | **Owl** | `level-491-halloween-owl.level.json` | 48×48 | 2304 | 10 | all | 5 | 65 | %42 | Expert |
| 64 | **Haunted House** | `level-492-halloween-haunted-house.level.json` | 48×48 | 2304 | 7 | all | 5 | 63 | %38 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (African Wild Ass, Pygmy Hippopotamus, Short-Antlered Pudu,
  Greater Kudu Horns, Red-Nosed Mandrill, Rhinoceros Hornbill, Black-and-White Colobus, Sable Antelope, Golden Takin,
  White-Handed Gibbon, Babirusa Upcurved Tusks, Long-Legged Patagonian Mara, Inflated Siamang Throat Sac, African
  Spoonbill Flat Bill, Crowned Pigeon Fan Crest, Red River Hog Facial Stripes, Spiral-Horned Addax, Prehensile-Tailed
  Binturong, Red-Legged Seriema, Pesquet Parrot Bare Face, High-Shouldered Nile Lechwe, Hirola with a White Eye Rim,
  Desert Monitor Tail Bands, Southern Tamandua with a Dark Vest, Black Cockatoo with Red Tail Bars, Female Eclectus
  Red and Purple Plumage, Tayra with a Pale Head, Proboscis Monkey's Long Nose, Golden Lion Tamarin on a Branch,
  Klipspringer on a Rocky Perch), `LevelsToBeAdded/`'daki `active-theme-expansion-2/zoo/`,
  `active-theme-expansion-3/zoo/` ve `active-theme-expansion-4/zoo/` paketlerinden; dosyaları raftakilerden sonraki
  numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%96); eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 64 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Flamingo** | `level-493-zoo-flamingo.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %100 | Easy |
| 2 | **Cheetah** | `level-2735-zoo-cheetah.level.json` | 48×48 | 2304 | 5 | all | 5 | 72 | %100 | Easy |
| 3 | **Red-Crowned Crane** | `level-3523-zoo-red-crowned-crane.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %100 | Easy |
| 4 | **African Wild Ass** | `level-4606-zoo-african-wild-ass.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %100 | Easy |
| 5 | **Long-Legged Patagonian Mara** | `level-4617-zo3-patagonian-mara.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %100 | Easy |
| 6 | **African Spoonbill Flat Bill** | `level-4619-zo3-african-spoonbill.level.json` | 48×36 | 1728 | 14 | all | 5 | 73 | %100 | Easy |
| 7 | **Red-Legged Seriema** | `level-4624-zo3-red-legged-seriema.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %100 | Easy |
| 8 | **High-Shouldered Nile Lechwe** | `level-4626-zo4-nile-lechwe-high-shoulder.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %100 | Easy |
| 9 | **Southern Tamandua with a Dark Vest** | `level-4629-zo4-tamandua-vest-mark.level.json` | 48×36 | 1728 | 8 | all | 5 | 74 | %100 | Easy |
| 10 | **Black Cockatoo with Red Tail Bars** | `level-4630-zo4-black-cockatoo-red-tail.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %100 | Easy |
| 11 | **Panda** | `level-494-zoo-panda.level.json` | 48×36 | 1728 | 5 | all | 5 | 68 | %96 | Easy |
| 12 | **Tapir** | `level-2736-zoo-tapir.level.json` | 48×48 | 2304 | 5 | all | 5 | 57 | %96 | Easy |
| 13 | **Bongo Antelope** | `level-3516-zoo-bongo-antelope.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 14 | **Silverback Gorilla** | `level-3517-zoo-silverback-gorilla.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %96 | Easy |
| 15 | **White Rhinoceros** | `level-3518-zoo-white-rhinoceros.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 16 | **Musk Ox** | `level-3519-zoo-musk-ox.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 17 | **Saiga Antelope** | `level-3520-zoo-saiga-antelope.level.json` | 48×36 | 1728 | 7 | all | 5 | 60 | %96 | Easy |
| 18 | **Dhole** | `level-3521-zoo-dhole.level.json` | 48×36 | 1728 | 10 | all | 5 | 59 | %96 | Easy |
| 19 | **Arctic Wolf** | `level-3522-zoo-arctic-wolf.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 20 | **Fossa** | `level-3524-zoo-fossa.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %96 | Easy |
| 21 | **Gerenuk** | `level-3525-zoo-gerenuk.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 22 | **Pygmy Hippopotamus** | `level-4607-zoo-pygmy-hippopotamus.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 23 | **Short-Antlered Pudu** | `level-4608-zoo-pudu-short-antlers.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 24 | **Greater Kudu Horns** | `level-4609-zoo-greater-kudu-horns.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 25 | **Red-Nosed Mandrill** | `level-4610-zoo-red-nosed-mandrill.level.json` | 48×36 | 1728 | 14 | all | 5 | 68 | %96 | Easy |
| 26 | **Rhinoceros Hornbill** | `level-4611-zoo-rhinoceros-hornbill.level.json` | 48×36 | 1728 | 13 | all | 5 | 63 | %96 | Easy |
| 27 | **Black-and-White Colobus** | `level-4612-zoo-black-white-colobus.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 28 | **Sable Antelope** | `level-4613-zoo-sable-antelope.level.json` | 48×36 | 1728 | 9 | all | 5 | 74 | %96 | Easy |
| 29 | **Golden Takin** | `level-4614-zoo-golden-takin.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %96 | Easy |
| 30 | **White-Handed Gibbon** | `level-4615-zoo-white-handed-gibbon.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %96 | Easy |
| 31 | **Babirusa Upcurved Tusks** | `level-4616-zo3-babirusa-upcurved-tusks.level.json` | 48×36 | 1728 | 11 | all | 5 | 61 | %96 | Easy |
| 32 | **Inflated Siamang Throat Sac** | `level-4618-zo3-siamang-throat-sac.level.json` | 48×36 | 1728 | 12 | all | 5 | 65 | %96 | Easy |
| 33 | **Crowned Pigeon Fan Crest** | `level-4620-zo3-crowned-pigeon-fan.level.json` | 48×36 | 1728 | 13 | all | 5 | 67 | %96 | Easy |
| 34 | **Red River Hog Facial Stripes** | `level-4621-zo3-red-river-hog.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 35 | **Spiral-Horned Addax** | `level-4622-zo3-spiral-horned-addax.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 36 | **Prehensile-Tailed Binturong** | `level-4623-zo3-prehensile-tail-binturong.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 37 | **Pesquet Parrot Bare Face** | `level-4625-zo3-pesquet-bare-faced-parrot.level.json` | 48×36 | 1728 | 13 | all | 5 | 66 | %96 | Easy |
| 38 | **Hirola with a White Eye Rim** | `level-4627-zo4-hirola-white-eye-rim.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %96 | Easy |
| 39 | **Desert Monitor Tail Bands** | `level-4628-zo4-desert-monitor-tail-bands.level.json` | 48×36 | 1728 | 7 | all | 5 | 66 | %96 | Easy |
| 40 | **Female Eclectus Red and Purple Plumage** | `level-4631-zo4-female-eclectus-red-purple.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 41 | **Tayra with a Pale Head** | `level-4632-zo4-tayra-pale-head.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %96 | Easy |
| 42 | **Proboscis Monkey's Long Nose** | `level-4633-zo4-proboscis-monkey-nose.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 43 | **Golden Lion Tamarin on a Branch** | `level-4634-zo4-golden-lion-tamarin.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 44 | **Klipspringer on a Rocky Perch** | `level-4635-zo4-klipspringer-rock-perch.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 45 | **Elephant** | `level-495-zoo-elephant.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %92 | Easy |
| 46 | **Gazelle** | `level-2737-zoo-gazelle.level.json` | 48×36 | 1728 | 5 | all | 5 | 62 | %92 | Easy |
| 47 | **Hippo** | `level-496-zoo-hippo.level.json` | 48×48 | 2304 | 6 | all | 5 | 78 | %88 | Medium |
| 48 | **Warthog** | `level-2738-zoo-warthog.level.json` | 48×48 | 2304 | 6 | sides | 5 | 65 | %88 | Medium |
| 49 | **Lion** | `level-497-zoo-lion.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %83 | Medium |
| 50 | **Ostrich** | `level-2739-zoo-ostrich.level.json` | 48×36 | 1728 | 6 | all | 5 | 71 | %83 | Medium |
| 51 | **Monkey** | `level-498-zoo-monkey.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %79 | Medium |
| 52 | **Okapi** | `level-2740-zoo-okapi.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %79 | Medium |
| 53 | **Giraffe** | `level-499-zoo-giraffe.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %75 | Medium |
| 54 | **Komodo Dragon** | `level-2741-zoo-komodo-dragon.level.json` | 48×36 | 1728 | 11 | all | 5 | 63 | %75 | Medium |
| 55 | **Hyena** | `level-2742-zoo-hyena.level.json` | 48×48 | 2304 | 6 | all | 5 | 76 | %71 | Medium |
| 56 | **Lynx** | `level-2743-zoo-lynx.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %71 | Medium |
| 57 | **Zebra** | `level-500-zoo-zebra.level.json` | 48×48 | 2304 | 4 | bottom | 5 | 66 | %67 | Medium |
| 58 | **Pangolin** | `level-2744-zoo-pangolin.level.json` | 48×48 | 2304 | 7 | all | 5 | 75 | %62 | Hard |
| 59 | **Koala** | `level-501-zoo-koala.level.json` | 48×36 | 1728 | 7 | all | 5 | 67 | %58 | Hard |
| 60 | **Snow Leopard** | `level-2745-zoo-snow-leopard.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 72 | %54 | Hard |
| 61 | **Kangaroo** | `level-502-zoo-kangaroo.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %50 | Hard |
| 62 | **Capybara** | `level-2746-zoo-capybara.level.json` | 48×48 | 2304 | 9 | bottom | 5 | 67 | %46 | Hard |
| 63 | **Crocodile** | `level-503-zoo-crocodile.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 58 | %42 | Expert |
| 64 | **Tiger** | `level-504-zoo-tiger.level.json` | 48×48 | 2304 | 7 | all | 5 | 66 | %38 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Green Flash on the Horizon, Earth's Shadow at Dawn, Crescent
  Venus Near the Moon, Orion's Three Belt Stars, Zodiacal Light, Gegenschein Night Glow, Milky Way Great Rift, Night
  Airglow Bands, Overlapping Eclipse Shadow Bands, Red Horizon at Moonrise, Mercury Alone in Twilight, Refracted and
  Flattened Moon Disc, Three Planets at Equal Altitude, Big Dipper Pond Reflection, Circumzenithal Arc Overhead,
  Circumhorizontal Arc Near the Horizon, Golden Sun Pillar, Brocken Spectre and Glory, Atmospheric Diamond Dust,
  Moonbow Over Night Rain, Naked-Eye Pleiades, Five Stars of the Northern Cross, Triangle of a Mountain Shadow at
  Twilight, Upper Tangent Arc from Ice Crystals, Diffraction Corona in Thin Cloud, Red Sprites above a Distant Storm,
  Five Twinkling Horizon Stars, Aircraft Shadow over a Cloud Field, Color Dispersion at the Solar Rim, Three Lakeside
  Tree Shadows), `LevelsToBeAdded/`'daki `active-theme-expansion-2/sky/`, `active-theme-expansion-3/sky/` ve
  `active-theme-expansion-4/sky/` paketlerinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%88); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 64 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Cloud** | `level-505-sky-cloud.level.json` | 48×48 | 2304 | 3 | all | 5 | 69 | %100 | Easy |
| 2 | **Thundercloud** | `level-2747-sky-thundercloud.level.json` | 48×36 | 1728 | 4 | all | 5 | 69 | %100 | Easy |
| 3 | **Nacreous Clouds** | `level-3527-sky-nacreous-clouds.level.json` | 48×36 | 1728 | 7 | all | 5 | 71 | %100 | Easy |
| 4 | **Twilight Rays** | `level-3529-sky-twilight-rays.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %100 | Easy |
| 5 | **Noctilucent Clouds** | `level-3531-sky-noctilucent-clouds.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %100 | Easy |
| 6 | **Blue Hour Horizon** | `level-3534-sky-blue-hour-horizon.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %100 | Easy |
| 7 | **Undulating Cloud Deck** | `level-3535-sky-undulating-cloud-deck.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %100 | Easy |
| 8 | **Green Flash on the Horizon** | `level-4636-sky-green-flash.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %100 | Easy |
| 9 | **Earth's Shadow at Dawn** | `level-4637-sky-earth-shadow-dawn.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %100 | Easy |
| 10 | **Milky Way Great Rift** | `level-4642-sky-milky-way-rift.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %100 | Easy |
| 11 | **Night Airglow Bands** | `level-4643-sky-airglow-bands.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %100 | Easy |
| 12 | **Mercury Alone in Twilight** | `level-4646-sk3-mercury-at-dusk.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %100 | Easy |
| 13 | **Circumzenithal Arc Overhead** | `level-4650-sk3-circumzenithal-arc.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %100 | Easy |
| 14 | **Golden Sun Pillar** | `level-4652-sk3-sun-pillar-gold.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %100 | Easy |
| 15 | **Atmospheric Diamond Dust** | `level-4654-sk3-diamond-dust.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %100 | Easy |
| 16 | **Five Stars of the Northern Cross** | `level-4657-sk4-northern-cross-five-stars.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %100 | Easy |
| 17 | **Triangle of a Mountain Shadow at Twilight** | `level-4658-sk4-twilight-mountain-shadow.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %100 | Easy |
| 18 | **Diffraction Corona in Thin Cloud** | `level-4660-sk4-thin-cloud-corona.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %100 | Easy |
| 19 | **Red Sprites above a Distant Storm** | `level-4661-sk4-red-sprite-cluster.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %100 | Easy |
| 20 | **Five Twinkling Horizon Stars** | `level-4662-sk4-five-horizon-stars.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %100 | Easy |
| 21 | **Aircraft Shadow over a Cloud Field** | `level-4663-sk4-aircraft-shadow-clouds.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %100 | Easy |
| 22 | **Three Lakeside Tree Shadows** | `level-4665-sk4-lakeside-tree-shadow-times.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %100 | Easy |
| 23 | **Raindrop** | `level-506-sky-raindrop.level.json` | 48×48 | 2304 | 5 | sides | 5 | 76 | %96 | Easy |
| 24 | **Sunbeams** | `level-2748-sky-sunbeams.level.json` | 48×36 | 1728 | 4 | all | 5 | 58 | %96 | Easy |
| 25 | **Sun Dogs** | `level-3526-sky-sun-dogs.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %96 | Easy |
| 26 | **Winged Seed Shower** | `level-3532-sky-winged-seed-shower.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 27 | **Lunar Halo** | `level-3533-sky-lunar-halo.level.json` | 48×36 | 1728 | 7 | all | 5 | 66 | %96 | Easy |
| 28 | **Crescent Venus Near the Moon** | `level-4638-sky-venus-moon-crescents.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %96 | Easy |
| 29 | **Orion's Three Belt Stars** | `level-4639-sky-orion-belt.level.json` | 48×36 | 1728 | 11 | all | 5 | 59 | %96 | Easy |
| 30 | **Zodiacal Light** | `level-4640-sky-zodiacal-light.level.json` | 48×36 | 1728 | 8 | all | 5 | 61 | %96 | Easy |
| 31 | **Gegenschein Night Glow** | `level-4641-sky-gegenschein.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 32 | **Overlapping Eclipse Shadow Bands** | `level-4644-sky-shadow-band-waves.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 33 | **Refracted and Flattened Moon Disc** | `level-4647-sk3-flattened-moon-disc.level.json` | 48×36 | 1728 | 12 | all | 5 | 57 | %96 | Easy |
| 34 | **Three Planets at Equal Altitude** | `level-4648-sk3-three-planets-equal-altitude.level.json` | 48×36 | 1728 | 13 | all | 5 | 62 | %96 | Easy |
| 35 | **Circumhorizontal Arc Near the Horizon** | `level-4651-sk3-circumhorizontal-arc.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 36 | **Moonbow Over Night Rain** | `level-4655-sk3-moonbow.level.json` | 48×36 | 1728 | 12 | all | 5 | 59 | %96 | Easy |
| 37 | **Naked-Eye Pleiades** | `level-4656-sk4-pleiades-naked-eye.level.json` | 48×36 | 1728 | 7 | all | 5 | 71 | %96 | Easy |
| 38 | **Upper Tangent Arc from Ice Crystals** | `level-4659-sk4-upper-tangent-arc.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %96 | Easy |
| 39 | **Color Dispersion at the Solar Rim** | `level-4664-sk4-sun-disc-color-dispersion.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 40 | **Snowflake** | `level-507-sky-snowflake.level.json` | 48×48 | 2304 | 4 | all | 5 | 67 | %92 | Easy |
| 41 | **Rain Shower** | `level-2749-sky-rain-shower.level.json` | 48×36 | 1728 | 4 | all | 5 | 62 | %92 | Easy |
| 42 | **Red Horizon at Moonrise** | `level-4645-sky-red-moonrise-horizon.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %92 | Easy |
| 43 | **Big Dipper Pond Reflection** | `level-4649-sk3-big-dipper-reflection.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %92 | Easy |
| 44 | **Crescent Moon** | `level-508-sky-crescent-moon.level.json` | 48×48 | 2304 | 5 | sides | 5 | 74 | %88 | Medium |
| 45 | **Mackerel Sky** | `level-2750-sky-mackerel-sky.level.json` | 48×48 | 2304 | 4 | all | 5 | 73 | %88 | Medium |
| 46 | **Brocken Spectre and Glory** | `level-4653-sk3-brocken-glory.level.json` | 48×36 | 1728 | 14 | all | 5 | 65 | %88 | Medium |
| 47 | **Lightning** | `level-509-sky-lightning.level.json` | 48×36 | 1728 | 5 | sides | 5 | 61 | %83 | Medium |
| 48 | **Contrail** | `level-2751-sky-contrail.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %83 | Medium |
| 49 | **Kite** | `level-510-sky-kite.level.json` | 48×48 | 2304 | 7 | all | 5 | 63 | %79 | Medium |
| 50 | **Half Moon** | `level-2752-sky-half-moon.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %79 | Medium |
| 51 | **Birds** | `level-511-sky-birds.level.json` | 48×48 | 2304 | 5 | sides | 5 | 69 | %75 | Medium |
| 52 | **Moonrise** | `level-2753-sky-moonrise.level.json` | 48×48 | 2304 | 5 | sides | 5 | 73 | %75 | Medium |
| 53 | **Night Sky** | `level-2754-sky-night-sky.level.json` | 48×48 | 2304 | 5 | sides | 5 | 68 | %71 | Medium |
| 54 | **Star Trail Arc** | `level-3530-sky-star-trail-arc.level.json` | 48×36 | 1728 | 7 | all | 5 | 61 | %71 | Medium |
| 55 | **Umbrella** | `level-512-sky-umbrella.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %67 | Medium |
| 56 | **Sky Lantern** | `level-2755-sky-lantern.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %67 | Medium |
| 57 | **Sun Halo** | `level-2756-sky-sun-halo.level.json` | 48×36 | 1728 | 6 | all | 5 | 62 | %62 | Hard |
| 58 | **Lenticular Cloud** | `level-3528-sky-lenticular-cloud.level.json` | 48×36 | 1728 | 7 | all | 5 | 60 | %62 | Hard |
| 59 | **Storm Front** | `level-2757-sky-storm-front.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 61 | %58 | Hard |
| 60 | **Tornado** | `level-513-sky-tornado.level.json` | 48×36 | 1728 | 6 | sides | 5 | 64 | %58 | Hard |
| 61 | **Weather Vane** | `level-514-sky-weather-vane.level.json` | 48×48 | 2304 | 7 | all | 5 | 72 | %50 | Hard |
| 62 | **Double Rainbow** | `level-2758-sky-double-rainbow.level.json` | 48×48 | 2304 | 9 | all | 5 | 70 | %46 | Hard |
| 63 | **Constellation** | `level-515-sky-constellation.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %42 | Expert |
| 64 | **Aurora** | `level-516-sky-aurora.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 62 | %38 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Rug Fringe Straightening Robot, Seedling Placement Row Robot,
  Follower Luggage Robot, Quadruped Parcel Robot, Floating Surface Sampling Robot, Rotating-Shell Indoor Rover, Ladder
  Sign Installation Robot, Dough Cutting Kitchen Robot, Gantry Fabric Inspection Robot, Vertical-Rail Library Robot,
  Two-Sensor Line-Following Robot, Robot Pincer Patching a Sail, Wheelless Educational Spring Robot, Guarded Inventory
  Drone, Passive Gravity Walker Model, Magnetic Table-Edge Climber, Opening Sphere Collection Robot, Air-Cushion
  Package Gripper, Two-Motor String Drawing Robot, Overhead Plant Shadow Imaging Robot, Greenhouse Sample Basket
  Robot, Robot Foot on a Piano Pedal, Inverted-U Seedling Rover, Practice Arm with Joint Tracking, Two-Finger Block
  Sorting Robot, Soft Robot with Flexing Triangles, Rubber-Wheel Tile Texture Robot, Pendulum Orientation Helper
  Robot, Warp-Separating Loom Robot, Birdsong Recorder Robot), `LevelsToBeAdded/`'daki
  `active-theme-expansion-2/robots/`, `active-theme-expansion-3/robots/` ve `active-theme-expansion-4/robots/`
  paketlerinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi
  (kazanma oranları %100–%58); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 64
  bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Robot Head** | `level-517-robot-robot-head.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %100 | Easy |
| 2 | **Riveting Robot** | `level-3538-robot-riveting-robot.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %100 | Easy |
| 3 | **Maintenance Arm Pair** | `level-3541-robot-maintenance-arm-pair.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %100 | Easy |
| 4 | **Robot Pincer Patching a Sail** | `level-4677-rb3-sail-patch-pincer.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %100 | Easy |
| 5 | **Wheelless Educational Spring Robot** | `level-4678-rb3-spring-jumper.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %100 | Easy |
| 6 | **Magnetic Table-Edge Climber** | `level-4681-rb3-magnetic-edge-climber.level.json` | 48×36 | 1728 | 12 | all | 5 | 76 | %100 | Easy |
| 7 | **Practice Arm with Joint Tracking** | `level-4689-rb4-joint-tracking-practice-arm.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %100 | Easy |
| 8 | **Two-Finger Block Sorting Robot** | `level-4690-rb4-display-block-sorting-robot.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %100 | Easy |
| 9 | **Wheel Bot** | `level-518-robot-wheel-bot.level.json` | 48×36 | 1728 | 7 | all | 5 | 61 | %96 | Easy |
| 10 | **Toy Robot** | `level-2759-robot-toy-robot.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %96 | Easy |
| 11 | **Snake Robot** | `level-3536-robot-snake-robot.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 12 | **Walking-Frame Robot** | `level-3537-robot-walking-frame-robot.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 13 | **Undersea Exploration Rover** | `level-3539-robot-undersea-exploration-rover.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 14 | **Window-Cleaning Robot** | `level-3540-robot-window-cleaning-bot.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %96 | Easy |
| 15 | **Robot Insect Group** | `level-3542-robot-robot-insect-group.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 16 | **Folding Exploration Robot** | `level-3543-robot-folding-exploration-robot.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 17 | **Rail Camera Robot** | `level-3544-robot-rail-camera-robot.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 18 | **Robot Chess Table** | `level-3545-robot-robot-chess-table.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 19 | **Rug Fringe Straightening Robot** | `level-4666-robot-rug-fringe-straightener.level.json` | 48×36 | 1728 | 11 | all | 5 | 59 | %96 | Easy |
| 20 | **Seedling Placement Row Robot** | `level-4667-robot-seedling-placement-row-robot.level.json` | 48×36 | 1728 | 15 | all | 5 | 70 | %96 | Easy |
| 21 | **Follower Luggage Robot** | `level-4668-robot-follower-luggage-robot.level.json` | 48×36 | 1728 | 13 | all | 5 | 68 | %96 | Easy |
| 22 | **Quadruped Parcel Robot** | `level-4669-robot-quadruped-parcel-robot.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %96 | Easy |
| 23 | **Floating Surface Sampling Robot** | `level-4670-robot-floating-surface-sampler.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 24 | **Rotating-Shell Indoor Rover** | `level-4671-robot-rotating-shell-indoor-rover.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 25 | **Gantry Fabric Inspection Robot** | `level-4674-robot-gantry-fabric-inspection-robot.level.json` | 48×36 | 1728 | 11 | all | 5 | 61 | %96 | Easy |
| 26 | **Two-Sensor Line-Following Robot** | `level-4676-rb3-two-sensor-line-follower.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 27 | **Guarded Inventory Drone** | `level-4679-rb3-guarded-inventory-drone.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 28 | **Passive Gravity Walker Model** | `level-4680-rb3-passive-walker-model.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 29 | **Opening Sphere Collection Robot** | `level-4682-rb3-opening-sphere-collector.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 30 | **Air-Cushion Package Gripper** | `level-4683-rb3-soft-package-gripper.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 31 | **Overhead Plant Shadow Imaging Robot** | `level-4685-rb3-canopy-image-robot.level.json` | 48×36 | 1728 | 11 | all | 6 | 68 | %96 | Easy |
| 32 | **Greenhouse Sample Basket Robot** | `level-4686-rb4-greenhouse-sample-basket-robot.level.json` | 48×36 | 1728 | 12 | all | 5 | 62 | %96 | Easy |
| 33 | **Robot Foot on a Piano Pedal** | `level-4687-rb4-robot-foot-piano-pedal.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 34 | **Inverted-U Seedling Rover** | `level-4688-rb4-inverted-u-seedling-rover.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %96 | Easy |
| 35 | **Soft Robot with Flexing Triangles** | `level-4691-rb4-soft-triangle-walking-robot.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %96 | Easy |
| 36 | **Pendulum Orientation Helper Robot** | `level-4693-rb4-pendulum-orientation-helper.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %96 | Easy |
| 37 | **Warp-Separating Loom Robot** | `level-4694-rb4-loom-warp-fingers-robot.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 38 | **Birdsong Recorder Robot** | `level-4695-rb4-park-birdsong-microphone-robot.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 39 | **Vacuum Robot** | `level-519-robot-vacuum-robot.level.json` | 48×48 | 2304 | 7 | sides | 5 | 63 | %92 | Easy |
| 40 | **Robot Cat** | `level-2760-robot-cat.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %92 | Easy |
| 41 | **Two-Motor String Drawing Robot** | `level-4684-rb3-suspended-drawing-robot.level.json` | 48×36 | 1728 | 11 | all | 5 | 60 | %92 | Easy |
| 42 | **Rubber-Wheel Tile Texture Robot** | `level-4692-rb4-rubber-wheel-tile-scanner.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %92 | Easy |
| 43 | **Wind-Up Robot** | `level-520-robot-wind-up-robot.level.json` | 48×48 | 2304 | 7 | all | 5 | 62 | %88 | Medium |
| 44 | **Drone Bot** | `level-2761-robot-drone-bot.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %88 | Medium |
| 45 | **Vertical-Rail Library Robot** | `level-4675-robot-vertical-rail-library-robot.level.json` | 48×36 | 1728 | 14 | all | 5 | 62 | %88 | Medium |
| 46 | **Robot Dog** | `level-521-robot-robot-dog.level.json` | 48×36 | 1728 | 7 | all | 5 | 63 | %83 | Medium |
| 47 | **Robot Butler** | `level-2762-robot-butler.level.json` | 48×48 | 2304 | 9 | all | 5 | 62 | %83 | Medium |
| 48 | **Ladder Sign Installation Robot** | `level-4672-robot-ladder-sign-install-robot.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %83 | Medium |
| 49 | **Robot Arm** | `level-522-robot-robot-arm.level.json` | 48×48 | 2304 | 6 | sides | 5 | 75 | %79 | Medium |
| 50 | **Delivery Bot** | `level-2763-robot-delivery-bot.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %79 | Medium |
| 51 | **Spider Bot** | `level-523-robot-spider-bot.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %75 | Medium |
| 52 | **Underwater Robot** | `level-2764-robot-underwater-robot.level.json` | 48×48 | 2304 | 8 | all | 5 | 61 | %75 | Medium |
| 53 | **Space Robot** | `level-2765-robot-space-robot.level.json` | 48×48 | 2304 | 7 | all | 5 | 74 | %71 | Medium |
| 54 | **Gardener Bot** | `level-2766-robot-gardener-bot.level.json` | 48×48 | 2304 | 11 | all | 5 | 66 | %71 | Medium |
| 55 | **Helper Bot** | `level-524-robot-helper-bot.level.json` | 48×48 | 2304 | 7 | all | 5 | 71 | %67 | Medium |
| 56 | **Robot Bird** | `level-2767-robot-bird.level.json` | 48×48 | 2304 | 9 | all | 5 | 69 | %62 | Hard |
| 57 | **Giant Robot** | `level-2768-robot-giant-robot.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %62 | Hard |
| 58 | **Chef Bot** | `level-525-robot-chef-bot.level.json` | 48×36 | 1728 | 10 | sides | 5 | 69 | %58 | Hard |
| 59 | **Dough Cutting Kitchen Robot** | `level-4673-robot-dough-cutting-kitchen-robot.level.json` | 48×36 | 1728 | 14 | all | 5 | 66 | %58 | Hard |
| 60 | **Robot Band** | `level-2769-robot-band.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %54 | Hard |
| 61 | **Jetpack Bot** | `level-526-robot-jetpack-bot.level.json` | 48×48 | 2304 | 8 | all | 5 | 68 | %50 | Hard |
| 62 | **Robot Lab** | `level-2770-robot-lab.level.json` | 48×48 | 2304 | 11 | all | 5 | 72 | %46 | Hard |
| 63 | **Mech** | `level-527-robot-mech.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %42 | Expert |
| 64 | **Robot Factory** | `level-528-robot-robot-factory.level.json` | 48×36 | 1728 | 10 | sides | 5 | 74 | %38 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Corythosaurus, Amargasaurus, Mamenchisaurus, Plateosaurus,
  Pachyrhinosaurus, Nigersaurus, Microraptor, Australovenator, Dinosaur Bone Bed, Dinosaur Vertebrae Row, Twin-Crested
  Dilophosaurus, Hump-Backed Deinocheirus, Crown-Horned Kosmoceratops, Kentrosaurus Shoulder Spikes, Muttaburrasaurus
  Nasal Bulge, Yi Qi Membrane Wings, Herrerasaurus Hind-Leg Silhouette, Caudipteryx Tail Fan, Feathered
  Sinosauropteryx, Psittacosaurus Tail Bristles, Borealopelta Armor and Shoulder Spike, Yutyrannus Feathered to the
  Crown, Mononykus Single Forelimb Claw, Concavenator's Tall Back Hump, Sauropelta's Long Neck Spikes, Shunosaurus
  Round Tail Club, Masiakasaurus Forward Teeth, Udanoceratops Deep Lower Jaw, Baryonyx Long Snout and Thumb Claw,
  Heterodontosaurus Varied Teeth), `LevelsToBeAdded/`'daki `active-theme-expansion-2/dinosaurs/`,
  `active-theme-expansion-3/dinosaurs/` ve `active-theme-expansion-4/dinosaurs/` paketlerinden; dosyaları
  raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%92);
  eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 64 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Dinosaur Egg** | `level-529-dino-egg.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %100 | Easy |
| 2 | **Allosaurus** | `level-3546-dino-allosaurus.level.json` | 48×36 | 1728 | 11 | all | 5 | 75 | %100 | Easy |
| 3 | **Styracosaurus** | `level-3553-dino-styracosaurus.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %100 | Easy |
| 4 | **Australovenator** | `level-4703-dino-australovenator.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %100 | Easy |
| 5 | **Dinosaur Bone Bed** | `level-4704-dino-dinosaur-bone-bed.level.json` | 48×36 | 1728 | 8 | all | 5 | 74 | %100 | Easy |
| 6 | **Hump-Backed Deinocheirus** | `level-4707-di3-deinocheirus-duck-bill.level.json` | 48×36 | 1728 | 11 | all | 5 | 75 | %100 | Easy |
| 7 | **Kentrosaurus Shoulder Spikes** | `level-4709-di3-kentrosaurus-shoulder-spikes.level.json` | 48×36 | 1728 | 14 | all | 5 | 71 | %100 | Easy |
| 8 | **Borealopelta Armor and Shoulder Spike** | `level-4716-di4-borealopelta-armor-and-spike.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %100 | Easy |
| 9 | **Mononykus Single Forelimb Claw** | `level-4718-di4-mononykus-single-claw.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %100 | Easy |
| 10 | **Concavenator's Tall Back Hump** | `level-4719-di4-concavenator-back-hump.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %100 | Easy |
| 11 | **Sauropelta's Long Neck Spikes** | `level-4720-di4-sauropelta-neck-spikes.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %100 | Easy |
| 12 | **Masiakasaurus Forward Teeth** | `level-4722-di4-masiakasaurus-forward-teeth.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %100 | Easy |
| 13 | **Baryonyx Long Snout and Thumb Claw** | `level-4724-di4-baryonyx-snout-thumb-claw.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %100 | Easy |
| 14 | **Dinosaur Skull** | `level-530-dino-skull.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %96 | Easy |
| 15 | **Dinosaur Footprint** | `level-2832-dino-footprint.level.json` | 48×48 | 2304 | 4 | all | 5 | 66 | %96 | Easy |
| 16 | **Compsognathus** | `level-3548-dino-compsognathus.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %96 | Easy |
| 17 | **Therizinosaurus** | `level-3549-dino-therizinosaurus.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 18 | **Carnotaurus** | `level-3550-dino-carnotaurus.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 19 | **Megalosaurus** | `level-3551-dino-megalosaurus.level.json` | 48×36 | 1728 | 12 | all | 5 | 63 | %96 | Easy |
| 20 | **Protoceratops** | `level-3552-dino-protoceratops.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 21 | **Ouranosaurus** | `level-3554-dino-ouranosaurus.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 22 | **Oviraptor Nest Cross-Section** | `level-3555-dino-oviraptor-nest-section.level.json` | 48×36 | 1728 | 8 | all | 5 | 58 | %96 | Easy |
| 23 | **Corythosaurus** | `level-4696-dino-corythosaurus.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %96 | Easy |
| 24 | **Amargasaurus** | `level-4697-dino-amargasaurus.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 25 | **Mamenchisaurus** | `level-4698-dino-mamenchisaurus.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 26 | **Plateosaurus** | `level-4699-dino-plateosaurus.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %96 | Easy |
| 27 | **Pachyrhinosaurus** | `level-4700-dino-pachyrhinosaurus.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 28 | **Nigersaurus** | `level-4701-dino-nigersaurus.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 29 | **Dinosaur Vertebrae Row** | `level-4705-dino-dinosaur-vertebrae.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 30 | **Crown-Horned Kosmoceratops** | `level-4708-di3-kosmoceratops-crown.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 31 | **Muttaburrasaurus Nasal Bulge** | `level-4710-di3-muttaburrasaurus-nasal-profile.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 32 | **Yi Qi Membrane Wings** | `level-4711-di3-yi-qi-membrane-wings.level.json` | 48×36 | 1728 | 11 | all | 5 | 63 | %96 | Easy |
| 33 | **Herrerasaurus Hind-Leg Silhouette** | `level-4712-di3-herrerasaurus-hind-legs.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 34 | **Caudipteryx Tail Fan** | `level-4713-di3-caudipteryx-tail-fan.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 35 | **Feathered Sinosauropteryx** | `level-4714-di3-sinosauropteryx-feathers.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 36 | **Yutyrannus Feathered to the Crown** | `level-4717-di4-yutyrannus-feathered-head.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %96 | Easy |
| 37 | **Shunosaurus Round Tail Club** | `level-4721-di4-shunosaurus-tail-club.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 38 | **Udanoceratops Deep Lower Jaw** | `level-4723-di4-udanoceratops-deep-jaw.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 39 | **Heterodontosaurus Varied Teeth** | `level-4725-di4-heterodontosaurus-varied-teeth.level.json` | 48×36 | 1728 | 9 | all | 5 | 61 | %96 | Easy |
| 40 | **Ammonite** | `level-531-dino-ammonite.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %92 | Easy |
| 41 | **Dinosaur Nest** | `level-2833-dino-nest.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %92 | Easy |
| 42 | **Oviraptor** | `level-3547-dino-oviraptor.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %92 | Easy |
| 43 | **Microraptor** | `level-4702-dino-microraptor.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %92 | Easy |
| 44 | **Twin-Crested Dilophosaurus** | `level-4706-di3-dilophosaurus-twin-crests.level.json` | 48×36 | 1728 | 12 | all | 5 | 62 | %92 | Easy |
| 45 | **Psittacosaurus Tail Bristles** | `level-4715-di3-psittacosaurus-tail-bristles.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %92 | Easy |
| 46 | **Stegosaurus** | `level-532-dino-stegosaurus.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %88 | Medium |
| 47 | **Iguanodon** | `level-2834-dino-iguanodon.level.json` | 48×48 | 2304 | 7 | all | 5 | 64 | %88 | Medium |
| 48 | **Brachiosaurus** | `level-533-dino-brachiosaurus.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %83 | Medium |
| 49 | **Diplodocus** | `level-2835-dino-diplodocus.level.json` | 48×48 | 2304 | 6 | all | 5 | 63 | %83 | Medium |
| 50 | **Triceratops** | `level-534-dino-triceratops.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 63 | %79 | Medium |
| 51 | **Velociraptor** | `level-2836-dino-velociraptor.level.json` | 48×48 | 2304 | 5 | all | 5 | 74 | %79 | Medium |
| 52 | **Pteranodon** | `level-535-dino-pteranodon.level.json` | 48×48 | 2304 | 8 | all | 5 | 72 | %75 | Medium |
| 53 | **Pachycephalosaurus** | `level-2837-dino-pachycephalosaurus.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 68 | %75 | Medium |
| 54 | **Parasaurolophus** | `level-2838-dino-parasaurolophus.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %71 | Medium |
| 55 | **Archaeopteryx** | `level-2839-dino-archaeopteryx.level.json` | 48×48 | 2304 | 9 | all | 5 | 67 | %71 | Medium |
| 56 | **T. Rex** | `level-536-dino-t-rex.level.json` | 48×48 | 2304 | 8 | all | 5 | 67 | %67 | Medium |
| 57 | **Plesiosaur** | `level-2840-dino-plesiosaur.level.json` | 48×48 | 2304 | 13 | sides | 5 | 66 | %67 | Medium |
| 58 | **Spinosaurus** | `level-2841-dino-spinosaurus.level.json` | 48×36 | 1728 | 13 | all | 5 | 75 | %62 | Hard |
| 59 | **Ankylosaurus** | `level-537-dino-ankylosaurus.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 72 | %58 | Hard |
| 60 | **Hatchling** | `level-538-dino-hatchling.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %50 | Hard |
| 61 | **Mosasaur** | `level-2842-dino-mosasaur.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 74 | %50 | Hard |
| 62 | **Fossil Dig** | `level-2843-dino-fossil-dig.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %46 | Hard |
| 63 | **Volcano** | `level-539-dino-volcano.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %42 | Expert |
| 64 | **Prehistoric Valley** | `level-540-dino-prehistoric-valley.level.json` | 48×36 | 1728 | 13 | all | 5 | 67 | %38 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Stevenson Screen, Cup Anemometer, Precipitation Disdrometer,
  Thermograph Paper Drum, Maximum and Minimum Temperatures, Virga from a Cloud, Steam Fog over a Lake, Mountain
  Snowline, Urban Heat Island Profile, Hailstone Cross-Section, Ship-Induced Cloud Tracks, Mountain Cap Cloud,
  Wind-Rolled Snow Cylinders, Freezing Rain Glaze on a Branch, Microburst Wind Outflow, Foehn Wind Descending a
  Valley, Dust Devil over Dry Ground, Frost Flowers on Snow, Storm Cornice Cross-Section, Isobaric Pressure Ridge,
  Three Stages of Cumulus Growth, Hanging Mammatus Pouches, Kelvin–Helmholtz Cloud Waves, Cloud Streets in an Arctic
  Outbreak, Occluded Front Map, Freezing Fog Rime on a Wire Fence, Layered Valley Fog Islands, Raindrop Marks on Dry
  Ground, Glider Thermal Lift Gauge, Five-Day Forecast Model Spread), `LevelsToBeAdded/`'daki
  `active-theme-expansion-2/weather/`, `active-theme-expansion-3/weather/` ve `active-theme-expansion-4/weather/`
  paketlerinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi
  (kazanma oranları %100–%92); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 64
  bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Sunny Day** | `level-541-weather-sunny-day.level.json` | 48×36 | 1728 | 5 | all | 5 | 69 | %100 | Easy |
| 2 | **Leaf with Dew** | `level-3556-weather-dew-leaf.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %100 | Easy |
| 3 | **Shower Front** | `level-3561-weather-shower-front.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %100 | Easy |
| 4 | **Mountain Rain Shadow** | `level-3563-weather-rain-shadow.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %100 | Easy |
| 5 | **Temperature Inversion** | `level-3564-weather-temperature-inversion.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %100 | Easy |
| 6 | **Steam Fog over a Lake** | `level-4732-weather-steam-fog-lake.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %100 | Easy |
| 7 | **Urban Heat Island Profile** | `level-4734-weather-urban-heat-island.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %100 | Easy |
| 8 | **Ship-Induced Cloud Tracks** | `level-4736-we3-ship-cloud-tracks.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %100 | Easy |
| 9 | **Mountain Cap Cloud** | `level-4737-we3-mountain-cap-cloud.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %100 | Easy |
| 10 | **Wind-Rolled Snow Cylinders** | `level-4738-we3-snow-rollers.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %100 | Easy |
| 11 | **Microburst Wind Outflow** | `level-4740-we3-microburst-outflow.level.json` | 48×36 | 1728 | 12 | all | 5 | 74 | %100 | Easy |
| 12 | **Frost Flowers on Snow** | `level-4743-we3-frost-flowers.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %100 | Easy |
| 13 | **Storm Cornice Cross-Section** | `level-4744-we3-wind-snow-cornice.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %100 | Easy |
| 14 | **Three Stages of Cumulus Growth** | `level-4746-we4-cumulus-three-growth-stages.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %100 | Easy |
| 15 | **Hanging Mammatus Pouches** | `level-4747-we4-hanging-mammatus-pouches.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %100 | Easy |
| 16 | **Kelvin–Helmholtz Cloud Waves** | `level-4748-we4-kelvin-helmholtz-cloud-waves.level.json` | 48×36 | 1728 | 5 | all | 5 | 69 | %100 | Easy |
| 17 | **Cloud Streets in an Arctic Outbreak** | `level-4749-we4-arctic-cloud-streets.level.json` | 48×36 | 1728 | 5 | all | 5 | 71 | %100 | Easy |
| 18 | **Layered Valley Fog Islands** | `level-4752-we4-layered-valley-fog.level.json` | 48×36 | 1728 | 7 | all | 5 | 71 | %100 | Easy |
| 19 | **Partly Cloudy** | `level-542-weather-partly-cloudy.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %96 | Easy |
| 20 | **Overcast** | `level-2844-weather-overcast.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %96 | Easy |
| 21 | **Doppler Radar** | `level-3557-weather-doppler-radar.level.json` | 48×36 | 1728 | 9 | all | 5 | 60 | %96 | Easy |
| 22 | **Cold Front Map** | `level-3558-weather-cold-front-map.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %96 | Easy |
| 23 | **Warm Front Map** | `level-3559-weather-warm-front-map.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %96 | Easy |
| 24 | **Wind Direction Map** | `level-3560-weather-wind-direction-map.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %96 | Easy |
| 25 | **Meeting Fronts** | `level-3562-weather-meeting-fronts.level.json` | 48×36 | 1728 | 7 | all | 5 | 58 | %96 | Easy |
| 26 | **Cloud Base Profile** | `level-3565-weather-cloud-base-profile.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %96 | Easy |
| 27 | **Cup Anemometer** | `level-4727-weather-cup-anemometer.level.json` | 48×36 | 1728 | 14 | all | 5 | 71 | %96 | Easy |
| 28 | **Precipitation Disdrometer** | `level-4728-weather-disdrometer.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %96 | Easy |
| 29 | **Thermograph Paper Drum** | `level-4729-weather-thermograph-drum.level.json` | 48×36 | 1728 | 15 | all | 5 | 71 | %96 | Easy |
| 30 | **Maximum and Minimum Temperatures** | `level-4730-weather-max-min-temperature-chart.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 31 | **Virga from a Cloud** | `level-4731-weather-virga.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 32 | **Mountain Snowline** | `level-4733-weather-mountain-snowline.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %96 | Easy |
| 33 | **Hailstone Cross-Section** | `level-4735-weather-hailstone-layers.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 34 | **Freezing Rain Glaze on a Branch** | `level-4739-we3-freezing-rain-glaze.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 35 | **Foehn Wind Descending a Valley** | `level-4741-we3-foehn-valley-wind.level.json` | 48×36 | 1728 | 13 | all | 5 | 62 | %96 | Easy |
| 36 | **Dust Devil over Dry Ground** | `level-4742-we3-dust-devil.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 37 | **Occluded Front Map** | `level-4750-we4-front-occlusion-map.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 38 | **Freezing Fog Rime on a Wire Fence** | `level-4751-we4-freezing-fog-fence.level.json` | 48×36 | 1728 | 5 | all | 5 | 57 | %96 | Easy |
| 39 | **Raindrop Marks on Dry Ground** | `level-4753-we4-raindrops-mark-dry-ground.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %96 | Easy |
| 40 | **Glider Thermal Lift Gauge** | `level-4754-we4-glider-thermal-gauge.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 41 | **Five-Day Forecast Model Spread** | `level-4755-we4-forecast-model-spread.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %96 | Easy |
| 42 | **Thermometer** | `level-543-weather-thermometer.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %92 | Easy |
| 43 | **Drizzle** | `level-2845-weather-drizzle.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %92 | Easy |
| 44 | **Stevenson Screen** | `level-4726-weather-stevenson-screen.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %92 | Easy |
| 45 | **Isobaric Pressure Ridge** | `level-4745-we3-isobar-ridge.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %92 | Easy |
| 46 | **Windsock** | `level-544-weather-windsock.level.json` | 48×48 | 2304 | 5 | all | 5 | 71 | %88 | Medium |
| 47 | **Frost** | `level-2846-weather-frost.level.json` | 48×48 | 2304 | 4 | all | 5 | 70 | %88 | Medium |
| 48 | **Rain Boots** | `level-545-weather-rain-boots.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %83 | Medium |
| 49 | **Rainbow After Rain** | `level-2847-weather-rainbow-after-rain.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %83 | Medium |
| 50 | **Sleet** | `level-2848-weather-sleet.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %79 | Medium |
| 51 | **Thunderstorm** | `level-2849-weather-thunderstorm.level.json` | 48×48 | 2304 | 11 | sides | 5 | 64 | %79 | Medium |
| 52 | **Rain Gauge** | `level-2850-weather-rain-gauge.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %75 | Medium |
| 53 | **Weather Balloon** | `level-2851-weather-balloon.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %75 | Medium |
| 54 | **Hail** | `level-546-weather-hail.level.json` | 48×36 | 1728 | 6 | bottom | 5 | 57 | %71 | Medium |
| 55 | **Dust Storm** | `level-2852-weather-dust-storm.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %71 | Medium |
| 56 | **Icicles** | `level-547-weather-icicles.level.json` | 48×48 | 2304 | 7 | all | 5 | 72 | %67 | Medium |
| 57 | **Windy Day** | `level-2853-weather-windy-day.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %67 | Medium |
| 58 | **Fog** | `level-548-weather-fog.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 58 | %62 | Hard |
| 59 | **Weather Station** | `level-2854-weather-station.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 64 | %62 | Hard |
| 60 | **Hurricane** | `level-549-weather-hurricane.level.json` | 48×48 | 2304 | 6 | all | 5 | 62 | %58 | Hard |
| 61 | **Barometer** | `level-2855-weather-barometer.level.json` | 48×48 | 2304 | 8 | all | 5 | 73 | %54 | Hard |
| 62 | **Blizzard** | `level-550-weather-blizzard.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 69 | %50 | Hard |
| 63 | **Heat Wave** | `level-551-weather-heat-wave.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %42 | Expert |
| 64 | **Weather Map** | `level-552-weather-weather-map.level.json` | 48×48 | 2304 | 10 | all | 5 | 75 | %38 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Baltic Sea Coasts, Red Sea Rift, Bay of Bengal, Gulf of
  California, Yucatan Peninsula, Four Main Islands of Japan, Caucasus Mountain Belt, Danube Basin, Lake Titicaca
  Basin, Great Dividing Range of Australia, Horn of Africa Coastal Chart, Strait of Hormuz, Bering Strait and Facing
  Headlands, Canadian Arctic Archipelago Straits, Patagonian Icefields and Fjords, East Coast of the Korean Peninsula,
  Sicily and the Strait of Messina, Congo Basin Rainforest, Papua New Guinea and Torres Strait, Antarctic Peninsula
  and South Shetland Islands, Strait of Gibraltar, Suez Passage, Tibesti Mountains Relief, Aral Sea in Two Periods,
  Atacama Coastal Belt, Marajó at the Amazon Mouth, Rhine Delta and North Sea, California Channel Islands, Zagros
  Parallel Ridges, Betsiboka Estuary), `LevelsToBeAdded/`'daki `active-theme-expansion-2/continents/`,
  `active-theme-expansion-3/continents/` ve `active-theme-expansion-4/continents/` paketlerinden; dosyaları
  raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%92);
  eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 64 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Australia** | `level-553-continent-australia.level.json` | 48×48 | 2304 | 5 | all | 5 | 73 | %100 | Easy |
| 2 | **Pacific Ocean** | `level-2856-continent-pacific-ocean.level.json` | 48×36 | 1728 | 4 | all | 5 | 67 | %100 | Easy |
| 3 | **Alps to the Adriatic** | `level-3566-continent-alps-to-adriatic.level.json` | 48×36 | 1728 | 9 | all | 5 | 74 | %100 | Easy |
| 4 | **Great Lakes** | `level-3569-continent-great-lakes.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %100 | Easy |
| 5 | **Mekong Delta** | `level-3570-continent-mekong-delta.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %100 | Easy |
| 6 | **Himalayan Arc** | `level-3574-continent-himalayan-arc.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %100 | Easy |
| 7 | **Zagros Parallel Ridges** | `level-4784-co4-zagros-parallel-ridges.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %100 | Easy |
| 8 | **Indian Ocean** | `level-2857-continent-indian-ocean.level.json` | 48×36 | 1728 | 4 | all | 5 | 58 | %96 | Easy |
| 9 | **Mediterranean Sea** | `level-2858-continent-mediterranean-sea.level.json` | 48×36 | 1728 | 5 | all | 5 | 54 | %96 | Easy |
| 10 | **Nile Delta** | `level-3567-continent-nile-delta.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 11 | **Andes Belt** | `level-3568-continent-andes-belt.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 12 | **New Zealand’s Two Islands** | `level-3571-continent-new-zealand-islands.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %96 | Easy |
| 13 | **Greenland Fjords** | `level-3572-continent-greenland-fjords.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 14 | **Madagascar’s East Coast** | `level-3573-continent-madagascar-east-coast.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 15 | **Indonesian Archipelago** | `level-3575-continent-indonesian-archipelago.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %96 | Easy |
| 16 | **Baltic Sea Coasts** | `level-4756-continent-baltic-sea-coasts.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %96 | Easy |
| 17 | **Red Sea Rift** | `level-4757-continent-red-sea-rift.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %96 | Easy |
| 18 | **Bay of Bengal** | `level-4758-continent-bay-of-bengal.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 19 | **Gulf of California** | `level-4759-continent-gulf-of-california.level.json` | 48×36 | 1728 | 6 | all | 5 | 62 | %96 | Easy |
| 20 | **Yucatan Peninsula** | `level-4760-continent-yucatan-peninsula.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %96 | Easy |
| 21 | **Four Main Islands of Japan** | `level-4761-continent-four-main-japanese-islands.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %96 | Easy |
| 22 | **Caucasus Mountain Belt** | `level-4762-continent-caucasus-mountain-belt.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %96 | Easy |
| 23 | **Danube Basin** | `level-4763-continent-danube-basin.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 24 | **Lake Titicaca Basin** | `level-4764-continent-titicaca-basin.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %96 | Easy |
| 25 | **Great Dividing Range of Australia** | `level-4765-continent-great-dividing-range.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 26 | **Horn of Africa Coastal Chart** | `level-4766-co3-horn-of-africa.level.json` | 48×36 | 1728 | 11 | all | 5 | 61 | %96 | Easy |
| 27 | **Strait of Hormuz** | `level-4767-co3-hormuz-strait.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %96 | Easy |
| 28 | **Bering Strait and Facing Headlands** | `level-4768-co3-bering-strait.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 29 | **Canadian Arctic Archipelago Straits** | `level-4769-co3-canadian-arctic-straits.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 30 | **Patagonian Icefields and Fjords** | `level-4770-co3-patagonia-fjords.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 31 | **East Coast of the Korean Peninsula** | `level-4771-co3-korea-east-coast.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 32 | **Sicily and the Strait of Messina** | `level-4772-co3-sicily-messina.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 33 | **Congo Basin Rainforest** | `level-4773-co3-congo-forest-basin.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 34 | **Papua New Guinea and Torres Strait** | `level-4774-co3-papua-torres.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 35 | **Antarctic Peninsula and South Shetland Islands** | `level-4775-co3-antarctic-peninsula.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 36 | **Strait of Gibraltar** | `level-4776-co4-gibraltar-strait.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %96 | Easy |
| 37 | **Suez Passage** | `level-4777-co4-suez-passage.level.json` | 48×36 | 1728 | 8 | all | 5 | 60 | %96 | Easy |
| 38 | **Tibesti Mountains Relief** | `level-4778-co4-tibesti-relief.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %96 | Easy |
| 39 | **Aral Sea in Two Periods** | `level-4779-co4-aral-two-periods.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %96 | Easy |
| 40 | **Atacama Coastal Belt** | `level-4780-co4-atacama-coastal-belt.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %96 | Easy |
| 41 | **Marajó at the Amazon Mouth** | `level-4781-co4-marajo-amazon-mouth.level.json` | 48×36 | 1728 | 7 | all | 5 | 72 | %96 | Easy |
| 42 | **Rhine Delta and North Sea** | `level-4782-co4-rhine-delta-north-sea.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %96 | Easy |
| 43 | **Betsiboka Estuary** | `level-4785-co4-betsiboka-estuary.level.json` | 48×36 | 1728 | 7 | all | 5 | 72 | %96 | Easy |
| 44 | **Antarctica** | `level-554-continent-antarctica.level.json` | 48×48 | 2304 | 5 | all | 5 | 71 | %92 | Easy |
| 45 | **Caribbean Sea** | `level-2859-continent-caribbean-sea.level.json` | 48×36 | 1728 | 4 | all | 5 | 63 | %92 | Easy |
| 46 | **California Channel Islands** | `level-4783-co4-california-channel-islands.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %92 | Easy |
| 47 | **Atlantic Ocean** | `level-2860-continent-atlantic-ocean.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %88 | Medium |
| 48 | **Madagascar** | `level-2861-continent-madagascar.level.json` | 48×48 | 2304 | 9 | all | 5 | 70 | %88 | Medium |
| 49 | **Africa** | `level-555-continent-africa.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %83 | Medium |
| 50 | **Greenland** | `level-2862-continent-greenland.level.json` | 48×48 | 2304 | 5 | all | 5 | 66 | %83 | Medium |
| 51 | **Iceland** | `level-2863-continent-iceland.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %79 | Medium |
| 52 | **South America** | `level-556-continent-south-america.level.json` | 48×48 | 2304 | 7 | all | 5 | 64 | %75 | Medium |
| 53 | **Pacific Islands** | `level-2864-continent-pacific-islands.level.json` | 48×36 | 1728 | 5 | all | 5 | 57 | %75 | Medium |
| 54 | **Southern Ocean** | `level-2865-continent-southern-ocean.level.json` | 48×36 | 1728 | 5 | all | 5 | 66 | %71 | Medium |
| 55 | **Arctic Ocean** | `level-2866-continent-arctic-ocean.level.json` | 48×36 | 1728 | 6 | all | 5 | 71 | %71 | Medium |
| 56 | **Europe** | `level-557-continent-europe.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %67 | Medium |
| 57 | **Scandinavia** | `level-2867-continent-scandinavia.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %67 | Medium |
| 58 | **Iberian Peninsula** | `level-2868-continent-iberian-peninsula.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %62 | Hard |
| 59 | **Borneo** | `level-2869-continent-borneo.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %62 | Hard |
| 60 | **North America** | `level-558-continent-north-america.level.json` | 48×48 | 2304 | 8 | all | 5 | 66 | %58 | Hard |
| 61 | **Arabian Peninsula** | `level-2870-continent-arabian-peninsula.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %54 | Hard |
| 62 | **Asia** | `level-559-continent-asia.level.json` | 48×48 | 2304 | 8 | all | 5 | 74 | %50 | Hard |
| 63 | **Globe** | `level-2871-continent-globe.level.json` | 48×36 | 1728 | 7 | all | 5 | 66 | %46 | Hard |
| 64 | **World Map** | `level-560-continent-world-map.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %38 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Binary LED Clock, Swim Split Start Clock, Open Seconds-Wheel
  Chronograph, Half-Hour Mechanical Work Counter, Color-Sector Visual Timer, Tide Dial, Linear Strip Clock, Mainspring
  Barrel Section, Rotating Mechanical Time Blocks, Three-Dial Regulator Clock, Marble Clock Ramps, Tilted Equatorial
  Sundial, Chain and Weight Clock, Marked Oil-Lamp Reservoir, Rising Liquid Digit Clock Concept, Mirrored Barber
  Clock, Word-Matrix Clock, Quartz Tuning Fork Cutaway, Nocturnal Star Dial, Single-Hand Weekday Dial, Portable
  World-Time City Ring, Desk Clock with an Hourly Flag, Annual Calendar Band on Two Rollers, Station Clock Minute
  Light Ring, Escapement Fork Close-Up, Electric Seconds-Step Coil, Wide-Swing Experimental Pendulum, Morning and
  Evening Alarm Hands, Rear Winding and Drive Ring, Digital Day Ring with Sun and Shade), `LevelsToBeAdded/`'daki
  `active-theme-expansion-2/clocks/`, `active-theme-expansion-3/clocks/` ve `active-theme-expansion-4/clocks/`
  paketlerinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi
  (kazanma oranları %100–%58); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 64
  bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Wall Clock** | `level-561-clock-wall-clock.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %100 | Easy |
| 2 | **Escapement Fork Close-Up** | `level-4810-cl4-escapement-fork-closeup.level.json` | 48×36 | 1728 | 8 | all | 5 | 74 | %100 | Easy |
| 3 | **Hourglass** | `level-562-clock-hourglass.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %96 | Easy |
| 4 | **Kitchen Timer** | `level-2771-clock-kitchen-timer.level.json` | 48×48 | 2304 | 7 | all | 5 | 70 | %96 | Easy |
| 5 | **Pendulum Mechanism** | `level-3576-clock-pendulum-mechanism.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 6 | **Twenty-Four-Hour Dial** | `level-3577-clock-twenty-four-hour-dial.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 7 | **Moon-Phase Clock** | `level-3578-clock-moon-phase-clock.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 8 | **Nixie Tube Clock** | `level-3579-clock-nixie-tube-clock.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 9 | **World Time Display** | `level-3580-clock-world-time-display.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 10 | **Rotating-Disc Clock** | `level-3581-clock-rotating-disc-clock.level.json` | 48×36 | 1728 | 13 | all | 5 | 68 | %96 | Easy |
| 11 | **Clock Tower Bell Gears** | `level-3583-clock-clock-tower-bell-gears.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %96 | Easy |
| 12 | **Day-Length Dial** | `level-3584-clock-day-length-dial.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 13 | **Astronomical Shadow Clock** | `level-3585-clock-astronomical-shadow-clock.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 14 | **Color-Sector Visual Timer** | `level-4790-clock-color-sector-visual-timer.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 15 | **Tide Dial** | `level-4791-clock-tide-dial.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 16 | **Mainspring Barrel Section** | `level-4793-clock-mainspring-barrel-section.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 17 | **Rotating Mechanical Time Blocks** | `level-4794-clock-rotating-time-blocks.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 18 | **Three-Dial Regulator Clock** | `level-4795-clock-three-dial-regulator.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 19 | **Tilted Equatorial Sundial** | `level-4797-cl3-tilted-equatorial-dial.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 20 | **Marked Oil-Lamp Reservoir** | `level-4799-cl3-oil-lamp-reservoir-clock.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 21 | **Mirrored Barber Clock** | `level-4801-cl3-mirrored-barber-clock.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 22 | **Word-Matrix Clock** | `level-4802-cl3-word-matrix-clock.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %96 | Easy |
| 23 | **Quartz Tuning Fork Cutaway** | `level-4803-cl3-quartz-fork-cutaway.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %96 | Easy |
| 24 | **Desk Clock with an Hourly Flag** | `level-4807-cl4-hourly-color-flag-clock.level.json` | 48×36 | 1728 | 10 | all | 5 | 75 | %96 | Easy |
| 25 | **Annual Calendar Band on Two Rollers** | `level-4808-cl4-annual-calendar-scroll.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 26 | **Station Clock Minute Light Ring** | `level-4809-cl4-station-minute-light-ring.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %96 | Easy |
| 27 | **Electric Seconds-Step Coil** | `level-4811-cl4-electric-step-seconds-coil.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %96 | Easy |
| 28 | **Wide-Swing Experimental Pendulum** | `level-4812-cl4-experiment-wide-swing-pendulum.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %96 | Easy |
| 29 | **Morning and Evening Alarm Hands** | `level-4813-cl4-morning-evening-alarm-hands.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %96 | Easy |
| 30 | **Rear Winding and Drive Ring** | `level-4814-cl4-rear-winding-drive-ring.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 31 | **Digital Day Ring with Sun and Shade** | `level-4815-cl4-digital-sun-shade-day-ring.level.json` | 48×36 | 1728 | 10 | all | 6 | 62 | %96 | Easy |
| 32 | **Alarm Clock** | `level-563-clock-alarm-clock.level.json` | 48×48 | 2304 | 6 | all | 5 | 62 | %92 | Easy |
| 33 | **Candle Clock** | `level-2772-clock-candle-clock.level.json` | 48×48 | 2304 | 7 | sides | 5 | 62 | %92 | Easy |
| 34 | **Ring Dial Clock** | `level-3582-clock-ring-dial-clock.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %92 | Easy |
| 35 | **Binary LED Clock** | `level-4786-clock-binary-led-clock.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %92 | Easy |
| 36 | **Open Seconds-Wheel Chronograph** | `level-4788-clock-open-seconds-chronograph.level.json` | 48×36 | 1728 | 12 | all | 5 | 74 | %92 | Easy |
| 37 | **Marble Clock Ramps** | `level-4796-cl3-marble-clock-ramps.level.json` | 48×36 | 1728 | 13 | all | 5 | 76 | %92 | Easy |
| 38 | **Rising Liquid Digit Clock Concept** | `level-4800-cl3-rising-liquid-digits.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %92 | Easy |
| 39 | **Nocturnal Star Dial** | `level-4804-cl3-nocturnal-star-dial.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %92 | Easy |
| 40 | **Single-Hand Weekday Dial** | `level-4805-cl3-weekday-single-hand.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %92 | Easy |
| 41 | **Portable World-Time City Ring** | `level-4806-cl4-world-time-city-ring.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %92 | Easy |
| 42 | **Wristwatch** | `level-564-clock-wristwatch.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %88 | Medium |
| 43 | **Metronome** | `level-2773-clock-metronome.level.json` | 48×48 | 2304 | 7 | all | 5 | 72 | %88 | Medium |
| 44 | **Chain and Weight Clock** | `level-4798-cl3-chain-weight-clock.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %88 | Medium |
| 45 | **Stopwatch** | `level-565-clock-stopwatch.level.json` | 48×48 | 2304 | 6 | all | 5 | 74 | %83 | Medium |
| 46 | **Water Clock** | `level-2774-clock-water-clock.level.json` | 48×48 | 2304 | 7 | all | 5 | 72 | %83 | Medium |
| 47 | **Half-Hour Mechanical Work Counter** | `level-4789-clock-half-hour-work-counter.level.json` | 48×36 | 1728 | 13 | all | 5 | 73 | %83 | Medium |
| 48 | **Digital Clock** | `level-566-clock-digital-clock.level.json` | 48×48 | 2304 | 5 | all | 5 | 73 | %79 | Medium |
| 49 | **Flip Clock** | `level-2775-clock-flip-clock.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %79 | Medium |
| 50 | **Swim Split Start Clock** | `level-4787-clock-swim-split-start-clock.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %79 | Medium |
| 51 | **Pocket Watch** | `level-567-clock-pocket-watch.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %75 | Medium |
| 52 | **Chess Clock** | `level-2776-clock-chess-clock.level.json` | 48×48 | 2304 | 6 | all | 5 | 59 | %75 | Medium |
| 53 | **Mantel Clock** | `level-2777-clock-mantel-clock.level.json` | 48×48 | 2304 | 8 | all | 5 | 74 | %71 | Medium |
| 54 | **Clock Radio** | `level-2778-clock-radio.level.json` | 48×36 | 1728 | 7 | all | 5 | 66 | %71 | Medium |
| 55 | **Sundial** | `level-568-clock-sundial.level.json` | 48×48 | 2304 | 9 | all | 5 | 65 | %67 | Medium |
| 56 | **Station Clock** | `level-2779-clock-station-clock.level.json` | 48×48 | 2304 | 9 | all | 5 | 66 | %62 | Hard |
| 57 | **Calendar Clock** | `level-2780-clock-calendar-clock.level.json` | 48×48 | 2304 | 8 | all | 5 | 72 | %62 | Hard |
| 58 | **Cuckoo Clock** | `level-569-clock-cuckoo-clock.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %58 | Hard |
| 59 | **Linear Strip Clock** | `level-4792-clock-linear-strip-clock.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %58 | Hard |
| 60 | **Atomic Clock** | `level-2781-clock-atomic-clock.level.json` | 48×48 | 2304 | 10 | all | 5 | 61 | %54 | Hard |
| 61 | **Grandfather Clock** | `level-570-clock-grandfather-clock.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %50 | Hard |
| 62 | **Astronomical Clock** | `level-2782-clock-astronomical-clock.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %46 | Hard |
| 63 | **Clock Tower** | `level-571-clock-clock-tower.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %42 | Expert |
| 64 | **Clock Shop** | `level-572-clock-clock-shop.level.json` | 48×48 | 2304 | 12 | all | 5 | 73 | %38 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Beekeeper's Comb Inspection Bench, Cobbler's Shoe Lasts, Urban
  Planner's Model Table, Radio Presenter's Acoustic Booth, Papermaker's Fiber Screen, Translator's Bilingual Desk,
  Florist's Stem Arranging Table, Sound Engineer's Studio Patch Panel, Screen Printer's Frame, Physiotherapist's
  Balance Equipment, Cheesemaker's Ripening Racks, Dendrochronologist Sample Holder, Voice Actor's Marked Dialogue
  Script, Soil Scientist Colour Swatches, Archaeologist's String Grid, Ice Sculptor's Block, Choreographer's Rehearsal
  Floor, Basketmaker Forming a Chair Seat, Perfumer's Paper Strip Fan, Metal Type Founder's Sorting Case, Numbered
  Weld Inspection Samples, City Archivist's Letter Envelopes, Zookeeper's Track Sand Tray, Ceramic Glaze Test Tablets,
  Subtitle Editor's Two Timecodes, Dressing Practice Button Board, Restoration Mortar Texture Cards, Half-Mannequin
  Costume Fitting, Three Wooden Hat Blocks, Sign Language Studio Framing), `LevelsToBeAdded/`'daki
  `active-theme-expansion-2/professions/`, `active-theme-expansion-3/professions/` ve
  `active-theme-expansion-4/professions/` paketlerinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin
  arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%88); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 64 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Chef** | `level-573-job-chef.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %100 | Easy |
| 2 | **Carpenter’s Workbench** | `level-3588-job-carpenters-workbench.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %100 | Easy |
| 3 | **Library Bookbinding Bench** | `level-3590-job-library-bookbinding-bench.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %100 | Easy |
| 4 | **Numbered Weld Inspection Samples** | `level-4836-pr4-numbered-weld-samples.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %100 | Easy |
| 5 | **Zookeeper's Track Sand Tray** | `level-4838-pr4-zookeeper-track-sand.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %100 | Easy |
| 6 | **Half-Mannequin Costume Fitting** | `level-4843-pr4-costume-fitting-half-mannequin.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %100 | Easy |
| 7 | **Doctor** | `level-574-job-doctor.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 8 | **Dentist** | `level-2783-job-dentist.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %96 | Easy |
| 9 | **Pastry Counter** | `level-3586-job-pastry-counter.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 10 | **Glassmaker’s Furnace** | `level-3587-job-glassmakers-furnace.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 11 | **Potter’s Wheel** | `level-3589-job-potters-wheel.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 12 | **Cartographer’s Desk** | `level-3591-job-cartographers-desk.level.json` | 48×36 | 1728 | 11 | all | 5 | 61 | %96 | Easy |
| 13 | **Naval Engineer’s Desk** | `level-3592-job-naval-engineers-desk.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %96 | Easy |
| 14 | **Stage Lighting Console** | `level-3593-job-stage-lighting-console.level.json` | 48×36 | 1728 | 11 | all | 5 | 61 | %96 | Easy |
| 15 | **Watchmaker’s Tray** | `level-3594-job-watchmakers-tray.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 16 | **Museum Conservator’s Table** | `level-3595-job-museum-conservators-table.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %96 | Easy |
| 17 | **Beekeeper's Comb Inspection Bench** | `level-4816-job-apiary-comb-bench.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 18 | **Cobbler's Shoe Lasts** | `level-4817-job-cobbler-shoe-lasts.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 19 | **Urban Planner's Model Table** | `level-4818-job-urban-planning-model.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 20 | **Papermaker's Fiber Screen** | `level-4820-job-papermaker-fiber-screen.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 21 | **Translator's Bilingual Desk** | `level-4821-job-translators-bilingual-desk.level.json` | 48×36 | 1728 | 13 | all | 5 | 63 | %96 | Easy |
| 22 | **Florist's Stem Arranging Table** | `level-4822-job-florists-stem-table.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 23 | **Sound Engineer's Studio Patch Panel** | `level-4823-job-sound-engineer-patch-panel.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 24 | **Screen Printer's Frame** | `level-4824-job-screen-printing-frame.level.json` | 48×36 | 1728 | 12 | all | 5 | 61 | %96 | Easy |
| 25 | **Physiotherapist's Balance Equipment** | `level-4825-job-physiotherapist-balance-kit.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 26 | **Cheesemaker's Ripening Racks** | `level-4826-pr3-cheese-ripening-racks.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %96 | Easy |
| 27 | **Dendrochronologist Sample Holder** | `level-4827-pr3-tree-ring-sample-holder.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %96 | Easy |
| 28 | **Voice Actor's Marked Dialogue Script** | `level-4828-pr3-marked-dubbing-script.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 29 | **Soil Scientist Colour Swatches** | `level-4829-pr3-soil-profile-colour-swatches.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %96 | Easy |
| 30 | **Archaeologist's String Grid** | `level-4830-pr3-archaeology-string-grid.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 31 | **Ice Sculptor's Block** | `level-4831-pr3-ice-sculpture-block.level.json` | 48×36 | 1728 | 7 | all | 5 | 57 | %96 | Easy |
| 32 | **Choreographer's Rehearsal Floor** | `level-4832-pr3-choreography-floor-arrows.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 33 | **Basketmaker Forming a Chair Seat** | `level-4833-pr3-wicker-chair-seat.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %96 | Easy |
| 34 | **Perfumer's Paper Strip Fan** | `level-4834-pr3-perfume-test-strip-fan.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 35 | **Metal Type Founder's Sorting Case** | `level-4835-pr3-metal-type-case.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %96 | Easy |
| 36 | **City Archivist's Letter Envelopes** | `level-4837-pr4-city-archive-envelope-table.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 37 | **Ceramic Glaze Test Tablets** | `level-4839-pr4-ceramic-glaze-test-tablets.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 38 | **Subtitle Editor's Two Timecodes** | `level-4840-pr4-subtitle-two-timecodes.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %96 | Easy |
| 39 | **Dressing Practice Button Board** | `level-4841-pr4-dressing-practice-buttons.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %96 | Easy |
| 40 | **Restoration Mortar Texture Cards** | `level-4842-pr4-restoration-mortar-textures.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %96 | Easy |
| 41 | **Three Wooden Hat Blocks** | `level-4844-pr4-three-wooden-hat-blocks.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 42 | **Sign Language Studio Framing** | `level-4845-pr4-sign-language-studio-framing.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 43 | **Builder** | `level-575-job-builder.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %92 | Easy |
| 44 | **Baker** | `level-2784-job-baker.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %92 | Easy |
| 45 | **Police Officer** | `level-576-job-police-officer.level.json` | 48×36 | 1728 | 8 | all | 5 | 58 | %88 | Medium |
| 46 | **Electrician** | `level-2785-job-electrician.level.json` | 48×36 | 1728 | 7 | all | 5 | 67 | %88 | Medium |
| 47 | **Radio Presenter's Acoustic Booth** | `level-4819-job-radio-presenter-acoustic-booth.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %88 | Medium |
| 48 | **Firefighter** | `level-577-job-firefighter.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %83 | Medium |
| 49 | **Plumber** | `level-2786-job-plumber.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %83 | Medium |
| 50 | **Farmer** | `level-578-job-farmer.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %79 | Medium |
| 51 | **Musician** | `level-2787-job-musician.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %79 | Medium |
| 52 | **Painter** | `level-579-job-painter.level.json` | 48×36 | 1728 | 14 | all | 5 | 68 | %75 | Medium |
| 53 | **Veterinarian** | `level-2788-job-veterinarian.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %75 | Medium |
| 54 | **Nurse** | `level-2789-job-nurse.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %71 | Medium |
| 55 | **Tailor** | `level-2790-job-tailor.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %71 | Medium |
| 56 | **Mail Carrier** | `level-580-job-mail-carrier.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %67 | Medium |
| 57 | **Photographer** | `level-2791-job-photographer.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %62 | Hard |
| 58 | **Lifeguard** | `level-2792-job-lifeguard.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %62 | Hard |
| 59 | **Pilot** | `level-581-job-pilot.level.json` | 48×36 | 1728 | 7 | all | 5 | 56 | %58 | Hard |
| 60 | **Carpenter** | `level-2793-job-carpenter.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %54 | Hard |
| 61 | **Teacher** | `level-582-job-teacher.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %50 | Hard |
| 62 | **Scientist** | `level-583-job-scientist.level.json` | 48×36 | 1728 | 15 | all | 5 | 76 | %42 | Expert |
| 63 | **Gardener** | `level-2794-job-gardener.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %42 | Expert |
| 64 | **Librarian** | `level-584-job-librarian.level.json` | 48×36 | 1728 | 14 | all | 5 | 69 | %38 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Vertical-Axis Wind Turbine, Underground Hot-Water Storage,
  Molten-Salt Solar Tower, Shoreline Oscillating Water Column, Compressed Air Storage Section, Pedal Dynamo, Twin-Tank
  Flow Battery, Regenerative Braking Display, District Heating Main, Thermal Storage Oven Bricks, Solar Chimney
  Collector Roof, Screw Turbine with a Fish Pass, Piezoelectric Cantilever from Vibration, Four Stages of an Organic
  Rankine Cycle, Osmotic Energy Membrane, Wave Overtopping Basin, Hinged Wave Energy Flap, Deep Lake Water Cooling,
  Phase-Change Roof Storage Panels, Lens-Focused Solar Cooker, Bidirectional Electricity Meter, Crossflow Waste Heat
  Recovery, Vertical Ground-Source Pipe Loops, Low-Head Weir Turbine, Thin-Film Solar Cell Layers, Day–Night Energy
  Demand Curve, Facade Shade Panels and Sun Angles, Counterbalanced Funicular Cars, Air and Vapor in a Cooling Tower,
  Campus Cogeneration Flow), `LevelsToBeAdded/`'daki `active-theme-expansion-2/energy/`,
  `active-theme-expansion-3/energy/` ve `active-theme-expansion-4/energy/` paketlerinden; dosyaları raftakilerden
  sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%83); eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 64 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Battery** | `level-585-energy-battery.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %100 | Easy |
| 2 | **Thermoelectric Panel** | `level-3602-energy-thermoelectric-panel.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %100 | Easy |
| 3 | **Thin-Film Solar Cell Layers** | `level-4870-en4-thin-film-cell-layers.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %100 | Easy |
| 4 | **Solar Panel** | `level-586-energy-solar-panel.level.json` | 48×48 | 2304 | 7 | all | 5 | 66 | %96 | Easy |
| 5 | **Power Plug** | `level-2795-energy-power-plug.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %96 | Easy |
| 6 | **Rooftop Solar Collector** | `level-3596-energy-rooftop-solar-collector.level.json` | 48×36 | 1728 | 14 | all | 5 | 70 | %96 | Easy |
| 7 | **Parabolic Solar Trough** | `level-3597-energy-parabolic-solar-trough.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 8 | **Pumped Storage Cross-Section** | `level-3598-energy-pumped-storage-section.level.json` | 48×36 | 1728 | 13 | all | 5 | 71 | %96 | Easy |
| 9 | **Fuel Cell Cutaway** | `level-3601-energy-fuel-cell-cutaway.level.json` | 48×36 | 1728 | 13 | all | 5 | 75 | %96 | Easy |
| 10 | **Floating Solar Farm** | `level-3603-energy-floating-solar-farm.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 11 | **Neighborhood Microgrid** | `level-3604-energy-neighborhood-microgrid.level.json` | 48×36 | 1728 | 13 | all | 5 | 65 | %96 | Easy |
| 12 | **Gravity Storage Tower** | `level-3605-energy-gravity-storage-tower.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 13 | **Vertical-Axis Wind Turbine** | `level-4846-energy-vertical-axis-turbine.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %96 | Easy |
| 14 | **Underground Hot-Water Storage** | `level-4847-energy-underground-hot-water-store.level.json` | 48×36 | 1728 | 14 | all | 5 | 69 | %96 | Easy |
| 15 | **Molten-Salt Solar Tower** | `level-4848-energy-molten-salt-solar-tower.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 16 | **Shoreline Oscillating Water Column** | `level-4849-energy-shoreline-oscillating-water-column.level.json` | 48×36 | 1728 | 14 | all | 5 | 73 | %96 | Easy |
| 17 | **Compressed Air Storage Section** | `level-4850-energy-compressed-air-storage.level.json` | 48×36 | 1728 | 13 | all | 5 | 73 | %96 | Easy |
| 18 | **Pedal Dynamo** | `level-4851-energy-pedal-dynamo.level.json` | 48×36 | 1728 | 14 | all | 5 | 69 | %96 | Easy |
| 19 | **Twin-Tank Flow Battery** | `level-4852-energy-flow-battery-tanks.level.json` | 48×36 | 1728 | 13 | all | 5 | 74 | %96 | Easy |
| 20 | **Regenerative Braking Display** | `level-4853-energy-regenerative-braking-display.level.json` | 48×36 | 1728 | 12 | all | 5 | 65 | %96 | Easy |
| 21 | **District Heating Main** | `level-4854-energy-district-heating-main.level.json` | 48×36 | 1728 | 14 | all | 5 | 73 | %96 | Easy |
| 22 | **Solar Chimney Collector Roof** | `level-4856-en3-solar-chimney-collector.level.json` | 48×36 | 1728 | 13 | all | 5 | 65 | %96 | Easy |
| 23 | **Screw Turbine with a Fish Pass** | `level-4857-en3-archimedes-screw-fish-pass.level.json` | 48×36 | 1728 | 13 | all | 5 | 63 | %96 | Easy |
| 24 | **Piezoelectric Cantilever from Vibration** | `level-4858-en3-piezoelectric-cantilever.level.json` | 48×36 | 1728 | 15 | all | 5 | 68 | %96 | Easy |
| 25 | **Osmotic Energy Membrane** | `level-4860-en3-osmotic-membrane.level.json` | 48×36 | 1728 | 13 | all | 5 | 66 | %96 | Easy |
| 26 | **Wave Overtopping Basin** | `level-4861-en3-wave-overtopping-basin.level.json` | 48×36 | 1728 | 11 | all | 5 | 62 | %96 | Easy |
| 27 | **Hinged Wave Energy Flap** | `level-4862-en3-hinged-wave-flap.level.json` | 48×36 | 1728 | 15 | all | 5 | 69 | %96 | Easy |
| 28 | **Deep Lake Water Cooling** | `level-4863-en3-deep-lake-cooling.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %96 | Easy |
| 29 | **Phase-Change Roof Storage Panels** | `level-4864-en3-phase-change-roof-panels.level.json` | 48×36 | 1728 | 14 | all | 6 | 71 | %96 | Easy |
| 30 | **Lens-Focused Solar Cooker** | `level-4865-en3-lens-solar-cooker.level.json` | 48×36 | 1728 | 15 | all | 5 | 72 | %96 | Easy |
| 31 | **Bidirectional Electricity Meter** | `level-4866-en4-bidirectional-meter-day-night.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 32 | **Crossflow Waste Heat Recovery** | `level-4867-en4-crossflow-heat-recovery.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %96 | Easy |
| 33 | **Vertical Ground-Source Pipe Loops** | `level-4868-en4-vertical-ground-loop-pairs.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 34 | **Low-Head Weir Turbine** | `level-4869-en4-low-head-weir-turbine.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 35 | **Day–Night Energy Demand Curve** | `level-4871-en4-day-night-demand-curve.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %96 | Easy |
| 36 | **Facade Shade Panels and Sun Angles** | `level-4872-en4-facade-shading-sun-angles.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 37 | **Counterbalanced Funicular Cars** | `level-4873-en4-funicular-counterbalanced-cars.level.json` | 48×36 | 1728 | 14 | all | 5 | 69 | %96 | Easy |
| 38 | **Air and Vapor in a Cooling Tower** | `level-4874-en4-evaporative-cooling-tower.level.json` | 48×36 | 1728 | 7 | all | 5 | 61 | %96 | Easy |
| 39 | **Wind Turbine** | `level-587-energy-wind-turbine.level.json` | 48×36 | 1728 | 4 | bottom | 5 | 69 | %92 | Easy |
| 40 | **Fuel Tank** | `level-2796-energy-fuel-tank.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %92 | Easy |
| 41 | **Heat Pump Cycle** | `level-3600-energy-heat-pump-cycle.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %92 | Easy |
| 42 | **Four Stages of an Organic Rankine Cycle** | `level-4859-en3-organic-rankine-cycle.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %92 | Easy |
| 43 | **Campus Cogeneration Flow** | `level-4875-en4-campus-cogeneration-flow.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %92 | Easy |
| 44 | **Oil Pump** | `level-588-energy-oil-pump.level.json` | 48×48 | 2304 | 7 | all | 5 | 63 | %88 | Medium |
| 45 | **Electric Pylon** | `level-2797-energy-electric-pylon.level.json` | 48×48 | 2304 | 6 | all | 5 | 60 | %88 | Medium |
| 46 | **Charging Station** | `level-589-energy-charging-station.level.json` | 48×48 | 2304 | 10 | all | 5 | 65 | %83 | Medium |
| 47 | **Wind Farm** | `level-2798-energy-wind-farm.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %83 | Medium |
| 48 | **Thermal Storage Oven Bricks** | `level-4855-energy-heat-storage-bricks.level.json` | 48×36 | 1728 | 15 | all | 5 | 68 | %83 | Medium |
| 49 | **Hydro Dam** | `level-590-energy-hydro-dam.level.json` | 48×36 | 1728 | 9 | all | 5 | 75 | %79 | Medium |
| 50 | **Electric Meter** | `level-2799-energy-electric-meter.level.json` | 48×48 | 2304 | 7 | all | 5 | 60 | %79 | Medium |
| 51 | **Nuclear Plant** | `level-591-energy-nuclear-plant.level.json` | 48×48 | 2304 | 8 | all | 5 | 72 | %75 | Medium |
| 52 | **Solar Farm** | `level-2800-energy-solar-farm.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %75 | Medium |
| 53 | **Generator** | `level-2801-energy-generator.level.json` | 48×48 | 2304 | 8 | all | 5 | 62 | %71 | Medium |
| 54 | **Power Bank** | `level-2802-energy-power-bank.level.json` | 48×48 | 2304 | 8 | all | 5 | 74 | %71 | Medium |
| 55 | **Flywheel Storage Module** | `level-3599-energy-flywheel-storage-module.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %71 | Medium |
| 56 | **Geothermal Plant** | `level-592-energy-geothermal.level.json` | 48×36 | 1728 | 9 | all | 5 | 61 | %67 | Medium |
| 57 | **Tidal Turbine** | `level-2803-energy-tidal-turbine.level.json` | 48×48 | 2304 | 8 | all | 5 | 68 | %62 | Hard |
| 58 | **Transformer** | `level-2804-energy-transformer.level.json` | 48×48 | 2304 | 8 | sides | 5 | 71 | %62 | Hard |
| 59 | **Wave Energy** | `level-593-energy-wave-energy.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %58 | Hard |
| 60 | **Coal Plant** | `level-594-energy-coal-plant.level.json` | 48×36 | 1728 | 10 | sides | 5 | 69 | %50 | Hard |
| 61 | **Water Wheel** | `level-2805-energy-water-wheel.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %50 | Hard |
| 62 | **Gas Station** | `level-2806-energy-gas-station.level.json` | 48×48 | 2304 | 11 | all | 5 | 79 | %46 | Hard |
| 63 | **Biogas** | `level-595-energy-biogas.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %42 | Expert |
| 64 | **Power Grid** | `level-596-energy-power-grid.level.json` | 48×36 | 1728 | 8 | sides | 5 | 68 | %38 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Public Bath Domes, Alpine A-Frame Shelter, Terraced Fish Market,
  Coastal Weather Station, Fire Lookout Hut, Striped-Facade City Hall, Grain Silos, Old River Customs House,
  Round-Roof Fishing Cooperative, Arcaded Bakery Building, North-Light Brick Art Studio, Coastal Lifeguard Station
  Balcony, Aviary Facade with Colorful Bays, Mountain Observatory Rotating Dome, Earth-Covered Cellar Entrance, Urban
  Pumping Station and Tubes, Dormitory with Crossing Staircases, Indoor Riding Arena Opening Facade, Fruit Workshop
  with Roof Drying Racks, Corner Civil Wedding Hall, Hillside Music Rehearsal Room, Plant Nursery Store with a Leaf
  Canopy, Outdoor Cinema Ticket Kiosk, Striped-Brick Public Laundry, Olive Mill with Glazed Well Courtyard, Greenhouse
  Cafe with a Curved Roof, Floating Water Gauge House, Stepped Mountain Visitor Centre, Open Coastal Reading Pavilion,
  Coastal Fishing Huts in Long Arches), `LevelsToBeAdded/`'daki `active-theme-expansion-2/buildings/`,
  `active-theme-expansion-3/buildings/` ve `active-theme-expansion-4/buildings/` paketlerinden; dosyaları
  raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%83);
  eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 64 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Igloo** | `level-597-building-igloo.level.json` | 48×48 | 2304 | 5 | all | 5 | 70 | %100 | Easy |
| 2 | **Coastal Lifeguard Station Balcony** | `level-4887-bu3-lifeguard-balcony-station.level.json` | 48×36 | 1728 | 14 | all | 5 | 77 | %100 | Easy |
| 3 | **Tent** | `level-598-building-tent.level.json` | 48×48 | 2304 | 7 | all | 5 | 64 | %96 | Easy |
| 4 | **Bungalow** | `level-2819-building-bungalow.level.json` | 48×48 | 2304 | 6 | all | 5 | 62 | %96 | Easy |
| 5 | **Lantern Greenhouse** | `level-3606-building-lantern-greenhouse.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 6 | **Covered Market Passage** | `level-3609-building-market-passage.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 7 | **Canal House** | `level-3610-building-canal-house.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 8 | **Coastal Hangar** | `level-3611-building-coastal-hangar.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 9 | **Ice-Rink Dome** | `level-3612-building-ice-rink-dome.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 10 | **Water Tower** | `level-3613-building-water-tower.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 11 | **Arched Bank Facade** | `level-3614-building-arched-bank-facade.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %96 | Easy |
| 12 | **Timber Opera House** | `level-3615-building-wooden-opera-house.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 13 | **Public Bath Domes** | `level-4876-building-public-bath-domes.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %96 | Easy |
| 14 | **Alpine A-Frame Shelter** | `level-4877-building-alpine-a-frame-shelter.level.json` | 48×36 | 1728 | 14 | all | 5 | 77 | %96 | Easy |
| 15 | **Terraced Fish Market** | `level-4878-building-terraced-fish-market.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 16 | **Coastal Weather Station** | `level-4879-building-coastal-weather-station.level.json` | 48×36 | 1728 | 13 | all | 5 | 62 | %96 | Easy |
| 17 | **Fire Lookout Hut** | `level-4880-building-fire-lookout-hut.level.json` | 48×36 | 1728 | 15 | all | 5 | 76 | %96 | Easy |
| 18 | **Grain Silos** | `level-4882-building-grain-silos.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 19 | **Old River Customs House** | `level-4883-building-old-river-customs-house.level.json` | 48×36 | 1728 | 14 | all | 5 | 73 | %96 | Easy |
| 20 | **Arcaded Bakery Building** | `level-4885-building-arcaded-bakery-building.level.json` | 48×36 | 1728 | 12 | all | 5 | 75 | %96 | Easy |
| 21 | **North-Light Brick Art Studio** | `level-4886-bu3-north-light-art-studio.level.json` | 48×36 | 1728 | 15 | all | 5 | 70 | %96 | Easy |
| 22 | **Aviary Facade with Colorful Bays** | `level-4888-bu3-aviary-colorful-bays.level.json` | 48×36 | 1728 | 15 | all | 5 | 70 | %96 | Easy |
| 23 | **Mountain Observatory Rotating Dome** | `level-4889-bu3-mountain-rotating-observatory.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 24 | **Earth-Covered Cellar Entrance** | `level-4890-bu3-earth-covered-cellar-entry.level.json` | 48×36 | 1728 | 13 | all | 5 | 62 | %96 | Easy |
| 25 | **Urban Pumping Station and Tubes** | `level-4891-bu3-urban-pump-station.level.json` | 48×36 | 1728 | 13 | all | 5 | 67 | %96 | Easy |
| 26 | **Indoor Riding Arena Opening Facade** | `level-4893-bu3-riding-arena-opening-facade.level.json` | 48×36 | 1728 | 13 | all | 5 | 76 | %96 | Easy |
| 27 | **Fruit Workshop with Roof Drying Racks** | `level-4894-bu3-fruit-drying-workshop.level.json` | 48×36 | 1728 | 15 | all | 5 | 73 | %96 | Easy |
| 28 | **Corner Civil Wedding Hall** | `level-4895-bu3-corner-civil-wedding-hall.level.json` | 48×36 | 1728 | 15 | all | 5 | 68 | %96 | Easy |
| 29 | **Hillside Music Rehearsal Room** | `level-4896-bu4-hillside-music-rehearsal-room.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 30 | **Plant Nursery Store with a Leaf Canopy** | `level-4897-bu4-leaf-canopy-nursery-store.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 31 | **Outdoor Cinema Ticket Kiosk** | `level-4898-bu4-outdoor-cinema-ticket-kiosk.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 32 | **Striped-Brick Public Laundry** | `level-4899-bu4-striped-brick-laundromat.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 33 | **Olive Mill with Glazed Well Courtyard** | `level-4900-bu4-olive-mill-glass-courtyard.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 34 | **Greenhouse Cafe with a Curved Roof** | `level-4901-bu4-curved-roof-greenhouse-cafe.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %96 | Easy |
| 35 | **Floating Water Gauge House** | `level-4902-bu4-floating-water-gauge-house.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 36 | **Stepped Mountain Visitor Centre** | `level-4903-bu4-stepped-mountain-visitor-center.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 37 | **Open Coastal Reading Pavilion** | `level-4904-bu4-open-coastal-reading-pavilion.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 38 | **Coastal Fishing Huts in Long Arches** | `level-4905-bu4-arched-coastal-fishing-huts.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 39 | **Log Cabin** | `level-599-building-log-cabin.level.json` | 48×48 | 2304 | 7 | all | 5 | 66 | %92 | Easy |
| 40 | **Barn** | `level-2820-building-barn.level.json` | 48×48 | 2304 | 7 | all | 5 | 72 | %92 | Easy |
| 41 | **Striped-Facade City Hall** | `level-4881-building-striped-facade-city-hall.level.json` | 48×36 | 1728 | 13 | all | 5 | 74 | %92 | Easy |
| 42 | **Lighthouse** | `level-600-building-lighthouse.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %88 | Medium |
| 43 | **Apartment Block** | `level-2821-building-apartment-block.level.json` | 48×48 | 2304 | 8 | all | 5 | 61 | %88 | Medium |
| 44 | **Library Reading Room** | `level-3607-building-library-reading-room.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %88 | Medium |
| 45 | **Colorful Station Facade** | `level-3608-building-colorful-station-facade.level.json` | 48×36 | 1728 | 14 | all | 5 | 70 | %88 | Medium |
| 46 | **Dormitory with Crossing Staircases** | `level-4892-bu3-dormitory-cross-stairs.level.json` | 48×36 | 1728 | 14 | all | 5 | 66 | %88 | Medium |
| 47 | **Windmill** | `level-601-building-windmill.level.json` | 48×36 | 1728 | 8 | all | 5 | 57 | %83 | Medium |
| 48 | **Clinic** | `level-2822-building-clinic.level.json` | 48×48 | 2304 | 8 | all | 5 | 66 | %83 | Medium |
| 49 | **Round-Roof Fishing Cooperative** | `level-4884-building-round-roof-fishing-coop.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %83 | Medium |
| 50 | **Museum** | `level-2823-building-museum.level.json` | 48×48 | 2304 | 9 | all | 5 | 72 | %79 | Medium |
| 51 | **Greenhouse** | `level-2824-building-greenhouse.level.json` | 48×48 | 2304 | 9 | all | 5 | 68 | %79 | Medium |
| 52 | **Skyscraper** | `level-602-building-skyscraper.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %75 | Medium |
| 53 | **Library** | `level-2825-building-library.level.json` | 48×48 | 2304 | 10 | all | 5 | 71 | %75 | Medium |
| 54 | **Schoolhouse** | `level-2826-building-schoolhouse.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %71 | Medium |
| 55 | **Thatched Cottage** | `level-2827-building-thatched-cottage.level.json` | 48×48 | 2304 | 10 | all | 5 | 69 | %71 | Medium |
| 56 | **Treehouse** | `level-603-building-treehouse.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %67 | Medium |
| 57 | **Train Station** | `level-2828-building-train-station.level.json` | 48×48 | 2304 | 10 | all | 5 | 75 | %62 | Hard |
| 58 | **Fire Station** | `level-2829-building-fire-station.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %62 | Hard |
| 59 | **Castle** | `level-604-building-castle.level.json` | 48×36 | 1728 | 8 | all | 5 | 57 | %58 | Hard |
| 60 | **Workshop** | `level-2830-building-workshop.level.json` | 48×48 | 2304 | 11 | all | 5 | 73 | %54 | Hard |
| 61 | **Shopping Mall** | `level-2831-building-shopping-mall.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %54 | Hard |
| 62 | **Pagoda** | `level-605-building-pagoda.level.json` | 48×36 | 1728 | 6 | all | 5 | 62 | %50 | Hard |
| 63 | **Suspension Bridge** | `level-606-building-suspension-bridge.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 72 | %42 | Expert |
| 64 | **Stadium** | `level-607-building-stadium.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %38 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Melodic Wall Doorbell, Antique Coin Ticket Machine, Vinyl Brush
  and Felt Mat, Pushbutton Light Meter, Wooden Slide Rule, Telephone Index Box, Chrome-Lever Kitchen Scale,
  Fabric-Covered Wire Recorder, Pocket LCD Address Book, Fold-Out Film Viewer, Folding Desktop Stereoscope, Dashboard
  Rolling Road Map Reader, Flexible Vinyl Single, Number-Lift Mechanical Desk Calendar, Box Camera with Side Mirror,
  Squeeze-Action Mechanical Flashlight, Glowing Tube VU Meter, Four-Face Photo Flashcube, Mechanical Camera
  Self-Timer, Vintage Hose Dryer Bonnet, One-Eye Card Viewer with Side Lid, Mechanical Chain Money Counter, Fuel Pump
  with Rotating Number Drums, Electric Typewriter's Replaceable Typeball, Stereo Slide Viewer with Two Lenses,
  Three-Color CRT Monitor Cutaway, Tube Radio Mirrored Channel Scale, Portable Darkroom Photo Enlarger, Tram Ticket
  Punch Nose, Mechanical Timetable Station Window), `LevelsToBeAdded/`'daki `active-theme-expansion-2/retro/`,
  `active-theme-expansion-3/retro/` ve `active-theme-expansion-4/retro/` paketlerinden; dosyaları raftakilerden
  sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%46); eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 64 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Floppy Disk** | `level-608-retro-floppy-disk.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %100 | Easy |
| 2 | **Fold-Out Film Viewer** | `level-4915-retro-folding-film-viewer.level.json` | 48×36 | 1728 | 11 | all | 5 | 62 | %100 | Easy |
| 3 | **Portable Darkroom Photo Enlarger** | `level-4933-re4-darkroom-photo-enlarger.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %100 | Easy |
| 4 | **Cassette Tape** | `level-609-retro-cassette-tape.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %96 | Easy |
| 5 | **Video Cassette** | `level-2807-retro-video-cassette.level.json` | 48×36 | 1728 | 7 | all | 5 | 61 | %96 | Easy |
| 6 | **Stereo Cartridge** | `level-3617-retro-stereo-cartridge.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 7 | **Mechanical Lever Calculator** | `level-3618-retro-lever-mechanical-calculator.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %96 | Easy |
| 8 | **Hand-Crank Film Projector** | `level-3619-retro-hand-crank-film-projector.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 9 | **Vintage Picnic Radio** | `level-3621-retro-picnic-radio.level.json` | 48×36 | 1728 | 13 | all | 5 | 71 | %96 | Easy |
| 10 | **Square Pixel Watch Game** | `level-3624-retro-pixel-watch-game.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 11 | **Wooden Slide Rule** | `level-4910-retro-wooden-slide-rule.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 12 | **Telephone Index Box** | `level-4911-retro-telephone-index-box.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 13 | **Chrome-Lever Kitchen Scale** | `level-4912-retro-chrome-lever-kitchen-scale.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 14 | **Folding Desktop Stereoscope** | `level-4916-rt3-folding-stereoscope.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %96 | Easy |
| 15 | **Dashboard Rolling Road Map Reader** | `level-4917-rt3-rolling-road-map-reader.level.json` | 48×36 | 1728 | 12 | all | 5 | 64 | %96 | Easy |
| 16 | **Number-Lift Mechanical Desk Calendar** | `level-4919-rt3-mechanical-desk-calendar.level.json` | 48×36 | 1728 | 11 | all | 5 | 62 | %96 | Easy |
| 17 | **Box Camera with Side Mirror** | `level-4920-rt3-side-mirror-box-camera.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 18 | **Squeeze-Action Mechanical Flashlight** | `level-4921-rt3-squeeze-flashlight.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 19 | **Glowing Tube VU Meter** | `level-4922-rt3-glowing-vu-tube.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %96 | Easy |
| 20 | **Four-Face Photo Flashcube** | `level-4923-rt3-four-face-flashcube.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 21 | **Mechanical Camera Self-Timer** | `level-4924-rt3-mechanical-camera-timer.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 22 | **Vintage Hose Dryer Bonnet** | `level-4925-rt3-vintage-hair-dryer-hood.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 23 | **One-Eye Card Viewer with Side Lid** | `level-4926-re4-one-eye-card-viewer.level.json` | 48×36 | 1728 | 11 | all | 5 | 63 | %96 | Easy |
| 24 | **Mechanical Chain Money Counter** | `level-4927-re4-mechanical-chain-money-counter.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %96 | Easy |
| 25 | **Fuel Pump with Rotating Number Drums** | `level-4928-re4-fuel-pump-number-drums.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 26 | **Electric Typewriter's Replaceable Typeball** | `level-4929-re4-replaceable-typeball.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %96 | Easy |
| 27 | **Stereo Slide Viewer with Two Lenses** | `level-4930-re4-stereo-slide-viewer-lenses.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 28 | **Three-Color CRT Monitor Cutaway** | `level-4931-re4-three-color-crt-cutaway.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %96 | Easy |
| 29 | **Tram Ticket Punch Nose** | `level-4934-re4-tram-ticket-punch-nose.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 30 | **Mechanical Timetable Station Window** | `level-4935-re4-mechanical-station-card-window.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 31 | **Lava Lamp** | `level-610-retro-lava-lamp.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %92 | Easy |
| 32 | **Beeper** | `level-2808-retro-beeper.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %92 | Easy |
| 33 | **Portable Writing Tablet** | `level-3622-retro-portable-writing-tablet.level.json` | 48×36 | 1728 | 11 | all | 5 | 63 | %92 | Easy |
| 34 | **Vinyl Brush and Felt Mat** | `level-4908-retro-vinyl-brush-and-felt-mat.level.json` | 48×36 | 1728 | 11 | all | 5 | 62 | %92 | Easy |
| 35 | **Pushbutton Light Meter** | `level-4909-retro-pushbutton-light-meter.level.json` | 48×36 | 1728 | 12 | all | 5 | 60 | %92 | Easy |
| 36 | **Flexible Vinyl Single** | `level-4918-rt3-flexible-vinyl-single.level.json` | 48×36 | 1728 | 11 | all | 5 | 60 | %92 | Easy |
| 37 | **Tube Radio Mirrored Channel Scale** | `level-4932-re4-tube-radio-channel-scale.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %92 | Easy |
| 38 | **Rotary Phone** | `level-611-retro-rotary-phone.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %88 | Medium |
| 39 | **Game Cartridge** | `level-2809-retro-game-cartridge.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %88 | Medium |
| 40 | **Portable CD Player** | `level-3620-retro-portable-cd-player.level.json` | 48×36 | 1728 | 12 | all | 5 | 74 | %88 | Medium |
| 41 | **Melodic Wall Doorbell** | `level-4906-retro-melodic-wall-doorbell.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %88 | Medium |
| 42 | **Film Camera** | `level-612-retro-film-camera.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %83 | Medium |
| 43 | **Virtual Pet** | `level-2810-retro-virtual-pet.level.json` | 48×36 | 1728 | 8 | all | 5 | 77 | %83 | Medium |
| 44 | **Pocket Handheld Console** | `level-3616-retro-pocket-handheld-console.level.json` | 48×36 | 1728 | 12 | all | 5 | 64 | %83 | Medium |
| 45 | **Analog Audio Mixer** | `level-3623-retro-analog-mixer.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %83 | Medium |
| 46 | **Retro TV** | `level-613-retro-retro-tv.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %79 | Medium |
| 47 | **Disco Ball** | `level-2811-retro-disco-ball.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %79 | Medium |
| 48 | **Fabric-Covered Wire Recorder** | `level-4913-retro-fabric-wire-recorder.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %79 | Medium |
| 49 | **Joystick** | `level-614-retro-joystick.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %75 | Medium |
| 50 | **Roller Disco** | `level-2812-retro-roller-disco.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %75 | Medium |
| 51 | **Pocket Calculator** | `level-2813-retro-pocket-calculator.level.json` | 48×36 | 1728 | 9 | all | 5 | 58 | %71 | Medium |
| 52 | **Phone Booth** | `level-2814-retro-phone-booth.level.json` | 48×36 | 1728 | 9 | all | 5 | 57 | %71 | Medium |
| 53 | **Tabletop Token Changer** | `level-3625-retro-tabletop-token-changer.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %71 | Medium |
| 54 | **Typewriter** | `level-615-retro-typewriter.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %67 | Medium |
| 55 | **Instant Camera** | `level-2815-retro-instant-camera.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %62 | Hard |
| 56 | **Pinball Machine** | `level-2816-retro-pinball-machine.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %62 | Hard |
| 57 | **Record Player** | `level-616-retro-record-player.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %58 | Hard |
| 58 | **Antique Coin Ticket Machine** | `level-4907-retro-antique-coin-ticket-machine.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %58 | Hard |
| 59 | **Overhead Projector** | `level-2817-retro-overhead-projector.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %54 | Hard |
| 60 | **Boombox** | `level-617-retro-boombox.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %50 | Hard |
| 61 | **Slide Projector** | `level-2818-retro-slide-projector.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %46 | Hard |
| 62 | **Pocket LCD Address Book** | `level-4914-retro-lcd-pocket-address-book.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %46 | Hard |
| 63 | **Arcade Machine** | `level-618-retro-arcade-machine.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %42 | Expert |
| 64 | **Jukebox** | `level-619-retro-jukebox.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %38 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Flower Starshade Concept, Solar Probe Heat Shield,
  Asteroid-Anchored Sampling Arm, Lunar Telescope Carrier Concept, Cargo Tug with Deployable Radiators, Orbital Fuel
  Depot Module, Radar Array Earth Observation Satellite, Deep-Space Laser Relay, Winged Mars Weather Station Concept,
  Interplanetary Spherical Landing Balloon Concept, Stardust Open Aerogel Collector, Gaia Circular Sunshield, Juno
  Three Solar Panel Arms, Two Separating Observation Spacecraft, Lander Periscope Camera, Deployable Reflective
  Membrane Antenna, Sliding Microgravity Sample Cabinet, Uncrewed Capsule Under Parafoil, Two Tethered Satellites,
  Spacecraft Star Tracker Baffle, Voyager Golden Record Grooves, Cassini Dish and Short Antennas, Huygens Three
  Parachute Stages, MESSENGER at Mercury, Hayabusa2 Open Rover Carrier, Rosetta Carrying Philae, XMM-Newton Nested
  Mirror Rings, Curiosity Mast Twin Lenses, Tiangong Junction and Modules, Apollo Docking Nose),
  `LevelsToBeAdded/`'daki `active-theme-expansion-2/spacecraft/`, `active-theme-expansion-3/spacecraft/` ve
  `active-theme-expansion-4/spacecraft/` paketlerinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%67); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 64 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Capsule** | `level-620-craft-capsule.level.json` | 48×36 | 1728 | 6 | all | 5 | 72 | %100 | Easy |
| 2 | **Sample Return Capsule** | `level-3632-craft-sample-return-capsule.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %100 | Easy |
| 3 | **Lunar Telescope Carrier Concept** | `level-4939-craft-lunar-telescope-carrier.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %100 | Easy |
| 4 | **Gaia Circular Sunshield** | `level-4947-sc3-gaia-circular-sunshield.level.json` | 48×36 | 1728 | 13 | all | 5 | 75 | %100 | Easy |
| 5 | **Lunar Lander** | `level-621-craft-lunar-lander.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %96 | Easy |
| 6 | **Space Tug** | `level-2872-craft-space-tug.level.json` | 48×48 | 2304 | 8 | all | 5 | 59 | %96 | Easy |
| 7 | **Lunar Orbit Ring** | `level-3627-craft-lunar-orbit-ring.level.json` | 48×36 | 1728 | 9 | all | 5 | 75 | %96 | Easy |
| 8 | **Deep-Space Antenna Craft** | `level-3630-craft-deep-space-antenna-craft.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 9 | **Gas Giant Atmosphere Probe** | `level-3633-craft-gas-giant-atmosphere-probe.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 10 | **Orbital Maintenance Platform** | `level-3634-craft-orbital-maintenance-platform.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %96 | Easy |
| 11 | **Briny-Ice Moon Surface Robot** | `level-3635-craft-icy-moon-surface-robot.level.json` | 48×36 | 1728 | 11 | all | 5 | 60 | %96 | Easy |
| 12 | **Solar Probe Heat Shield** | `level-4937-craft-solar-probe-heat-shield.level.json` | 48×36 | 1728 | 14 | all | 5 | 70 | %96 | Easy |
| 13 | **Asteroid-Anchored Sampling Arm** | `level-4938-craft-asteroid-sampling-arm.level.json` | 48×36 | 1728 | 11 | all | 5 | 62 | %96 | Easy |
| 14 | **Orbital Fuel Depot Module** | `level-4941-craft-orbital-fuel-depot.level.json` | 48×36 | 1728 | 13 | all | 5 | 60 | %96 | Easy |
| 15 | **Radar Array Earth Observation Satellite** | `level-4942-craft-radar-array-earth-satellite.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %96 | Easy |
| 16 | **Deep-Space Laser Relay** | `level-4943-craft-laser-comms-deep-space-relay.level.json` | 48×36 | 1728 | 14 | all | 5 | 62 | %96 | Easy |
| 17 | **Winged Mars Weather Station Concept** | `level-4944-craft-winged-mars-weather-station.level.json` | 48×36 | 1728 | 13 | all | 5 | 71 | %96 | Easy |
| 18 | **Stardust Open Aerogel Collector** | `level-4946-sc3-stardust-aerogel-panel.level.json` | 48×36 | 1728 | 13 | all | 5 | 74 | %96 | Easy |
| 19 | **Juno Three Solar Panel Arms** | `level-4948-sc3-juno-three-solar-arms.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 20 | **Two Separating Observation Spacecraft** | `level-4949-sc3-separating-mission-pair.level.json` | 48×36 | 1728 | 14 | all | 5 | 71 | %96 | Easy |
| 21 | **Lander Periscope Camera** | `level-4950-sc3-lander-periscope-camera.level.json` | 48×36 | 1728 | 15 | all | 5 | 68 | %96 | Easy |
| 22 | **Deployable Reflective Membrane Antenna** | `level-4951-sc3-deployable-membrane-antenna.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 23 | **Uncrewed Capsule Under Parafoil** | `level-4953-sc3-return-parafoil.level.json` | 48×36 | 1728 | 13 | all | 5 | 66 | %96 | Easy |
| 24 | **Two Tethered Satellites** | `level-4954-sc3-tethered-satellites.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 25 | **Voyager Golden Record Grooves** | `level-4956-sf4-voyager-golden-record.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %96 | Easy |
| 26 | **Huygens Three Parachute Stages** | `level-4958-sf4-huygens-three-parachutes.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %96 | Easy |
| 27 | **MESSENGER at Mercury** | `level-4959-sf4-messenger-mercury-pass.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 28 | **Rosetta Carrying Philae** | `level-4961-sf4-rosetta-philae-carry.level.json` | 48×36 | 1728 | 10 | all | 5 | 59 | %96 | Easy |
| 29 | **XMM-Newton Nested Mirror Rings** | `level-4962-sf4-xmm-newton-nested-mirrors.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %96 | Easy |
| 30 | **Curiosity Mast Twin Lenses** | `level-4963-sf4-curiosity-mast-twin-lenses.level.json` | 48×36 | 1728 | 11 | all | 5 | 62 | %96 | Easy |
| 31 | **Tiangong Junction and Modules** | `level-4964-sf4-tiangong-junction-modules.level.json` | 48×36 | 1728 | 7 | all | 5 | 66 | %96 | Easy |
| 32 | **Apollo Docking Nose** | `level-4965-sf4-apollo-docking-nose.level.json` | 48×36 | 1728 | 9 | all | 5 | 59 | %96 | Easy |
| 33 | **Space Probe** | `level-622-craft-space-probe.level.json` | 48×36 | 1728 | 8 | all | 5 | 53 | %92 | Easy |
| 34 | **Space Taxi** | `level-2873-craft-space-taxi.level.json` | 48×48 | 2304 | 8 | all | 5 | 70 | %92 | Easy |
| 35 | **Space Telescope Mirror** | `level-3628-craft-space-telescope-mirror.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %92 | Easy |
| 36 | **Lunar Polar Landing Base** | `level-3631-craft-lunar-polar-landing-base.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %92 | Easy |
| 37 | **Flower Starshade Concept** | `level-4936-craft-flower-starshade.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %92 | Easy |
| 38 | **Cargo Tug with Deployable Radiators** | `level-4940-craft-radiator-cargo-tug.level.json` | 48×36 | 1728 | 13 | all | 5 | 63 | %92 | Easy |
| 39 | **Sliding Microgravity Sample Cabinet** | `level-4952-sc3-microgravity-sample-cabinet.level.json` | 48×36 | 1728 | 13 | all | 5 | 66 | %92 | Easy |
| 40 | **Spacecraft Star Tracker Baffle** | `level-4955-sc3-star-tracker-baffle.level.json` | 48×36 | 1728 | 12 | all | 6 | 67 | %92 | Easy |
| 41 | **Hayabusa2 Open Rover Carrier** | `level-4960-sf4-hayabusa2-rover-carrier.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %92 | Easy |
| 42 | **Solar Sail** | `level-623-craft-solar-sail.level.json` | 48×48 | 2304 | 7 | all | 5 | 63 | %88 | Medium |
| 43 | **Cargo Capsule** | `level-2874-craft-cargo-capsule.level.json` | 48×48 | 2304 | 8 | all | 5 | 70 | %88 | Medium |
| 44 | **CubeSat** | `level-3626-craft-cubesat.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %88 | Medium |
| 45 | **Rotating Habitat Module** | `level-3629-craft-rotating-habitat-module.level.json` | 48×36 | 1728 | 10 | all | 5 | 59 | %88 | Medium |
| 46 | **Cassini Dish and Short Antennas** | `level-4957-sf4-cassini-dish-antennas.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %88 | Medium |
| 47 | **Escape Pod** | `level-624-craft-escape-pod.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %83 | Medium |
| 48 | **Orbital Hotel** | `level-2875-craft-orbital-hotel.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %83 | Medium |
| 49 | **Mars Helicopter** | `level-625-craft-mars-helicopter.level.json` | 48×36 | 1728 | 8 | all | 5 | 61 | %79 | Medium |
| 50 | **Rocket Booster** | `level-2876-craft-rocket-booster.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %79 | Medium |
| 51 | **Space Plane** | `level-626-craft-space-plane.level.json` | 48×48 | 2304 | 7 | all | 5 | 68 | %75 | Medium |
| 52 | **Lunar Rover** | `level-2877-craft-lunar-rover.level.json` | 48×36 | 1728 | 11 | all | 5 | 75 | %75 | Medium |
| 53 | **Ground Station** | `level-2878-craft-ground-station.level.json` | 48×48 | 2304 | 11 | all | 5 | 67 | %71 | Medium |
| 54 | **Space Elevator** | `level-2879-craft-space-elevator.level.json` | 48×36 | 1728 | 12 | all | 5 | 65 | %71 | Medium |
| 55 | **Space Freighter** | `level-627-craft-cargo-ship.level.json` | 48×48 | 2304 | 10 | all | 5 | 75 | %67 | Medium |
| 56 | **Interplanetary Spherical Landing Balloon Concept** | `level-4945-craft-spherical-landing-balloon.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %67 | Medium |
| 57 | **Ion Drive Probe** | `level-2880-craft-ion-drive-probe.level.json` | 48×36 | 1728 | 12 | all | 5 | 62 | %62 | Hard |
| 58 | **Space Ark** | `level-2881-craft-space-ark.level.json` | 48×48 | 2304 | 12 | all | 5 | 65 | %62 | Hard |
| 59 | **Starfighter** | `level-628-craft-starfighter.level.json` | 48×48 | 2304 | 8 | all | 5 | 71 | %58 | Hard |
| 60 | **Mars Base** | `level-2882-craft-mars-base.level.json` | 48×36 | 1728 | 13 | all | 5 | 68 | %54 | Hard |
| 61 | **Asteroid Miner** | `level-629-craft-asteroid-miner.level.json` | 48×48 | 2304 | 11 | all | 5 | 62 | %50 | Hard |
| 62 | **Comet Lander** | `level-2883-craft-comet-lander.level.json` | 48×36 | 1728 | 12 | all | 5 | 63 | %46 | Hard |
| 63 | **Launch Pad** | `level-630-craft-launch-pad.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %42 | Expert |
| 64 | **Space Dock** | `level-631-craft-space-dock.level.json` | 48×48 | 2304 | 12 | all | 5 | 64 | %38 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha, `LevelsToBeAdded/`'daki `active-theme-expansion-2/emojis/`,
  `-3/emojis/` ve `-4/emojis/` paketlerinden: yine Unicode'un emojilerinden olmayan sahneler (Snail Tea Under an
  Umbrella, Penguin with Backpack and Compass, Octopus Playing Bagpipes to a Pineapple…), 48×36, hepsi Easy (%100–%92).
  Eskilerin arasına zorluklarına göre yerleştirildi; eski bölümlerin dosyaları ve kendi aralarındaki sıraları
  değişmedi. Tema artık 1683 bölüm.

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Muqarnas Niche, Groin Vault, Sawtooth Beam Roof, Timber Lattice
  Truss, Perforated Brick Sun Screen, Freestanding Spiral Ramp, Clerestory Basilica Section, Double-Skin Facade,
  Inverted Foundation Arch Section, Suspended Tensile Membrane, Timber Centering for a Pointed Arch, Interlocking
  Reciprocal Timber Beams, Beam Bearing Corbel, Two-Story Courtyard Light Well, Zigzag Folded Concrete Plate Roof,
  Separated Blocks at a Seismic Joint, Freestanding Hyperbolic Paraboloid Roof, Layered Flexible Base Isolator,
  Colored Rammed-Earth Wall Layers, Overlapping Canopy Roof Tiles, Radial Arch and Keystone, Alternating Brick and
  Limestone Courses, Diagonal Timber Floor on Joists, Shadow Joint Between Metal and Stone, Corner Window in a
  Cantilever, Ribbed Dome Crown, King-Post Roof Truss, Cistern Column Bases Above Water, Concealed Roof Valley Gutter,
  Gridshell Corner Force Lines), `LevelsToBeAdded/`'daki `active-theme-expansion-2/architecture/`,
  `active-theme-expansion-3/architecture/` ve `active-theme-expansion-4/architecture/` paketlerinden; dosyaları
  raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%88);
  eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 64 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Obelisk** | `level-2275-arch-obelisk.level.json` | 48×48 | 2304 | 6 | all | 5 | 73 | %100 | Easy |
| 2 | **Spire** | `level-2884-arch-spire.level.json` | 48×36 | 1728 | 5 | all | 5 | 68 | %100 | Easy |
| 3 | **Cantilever Staircase** | `level-3647-arch-cantilever-staircase.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %100 | Easy |
| 4 | **Shell Roof** | `level-3653-arch-shell-roof.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %100 | Easy |
| 5 | **Ribbed Dome Crown** | `level-5021-ar4-ribbed-dome-crown.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %100 | Easy |
| 6 | **Stone Circle** | `level-2276-arch-stone-circle.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %96 | Easy |
| 7 | **Watchtower** | `level-2885-arch-watchtower.level.json` | 48×36 | 1728 | 7 | all | 5 | 63 | %96 | Easy |
| 8 | **Pendentive Vault** | `level-3646-arch-pendentive-vault.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %96 | Easy |
| 9 | **Flying Buttress** | `level-3648-arch-flying-buttress.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 10 | **Two-Storey Arcade Courtyard** | `level-3649-arch-two-storey-arcaded-courtyard.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 11 | **Conical Tomb Cross-Section** | `level-3650-arch-conical-tomb-cross-section.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 12 | **Square-Plan Portico** | `level-3651-arch-square-plan-portico.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 13 | **Louvered Facade Module** | `level-3655-arch-louvered-facade-module.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %96 | Easy |
| 14 | **Muqarnas Niche** | `level-4996-arch-muqarnas-niche.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 15 | **Sawtooth Beam Roof** | `level-4998-arch-sawtooth-beam-roof.level.json` | 48×36 | 1728 | 8 | all | 5 | 73 | %96 | Easy |
| 16 | **Timber Lattice Truss** | `level-4999-arch-timber-lattice-truss.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 17 | **Perforated Brick Sun Screen** | `level-5000-arch-perforated-brick-screen.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 18 | **Freestanding Spiral Ramp** | `level-5001-arch-freestanding-spiral-ramp.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 19 | **Clerestory Basilica Section** | `level-5002-arch-clerestory-basilica-section.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 20 | **Double-Skin Facade** | `level-5003-arch-double-skin-facade.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 21 | **Inverted Foundation Arch Section** | `level-5004-arch-inverted-foundation-arch.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 22 | **Suspended Tensile Membrane** | `level-5005-arch-suspended-tensile-membrane.level.json` | 48×36 | 1728 | 9 | all | 5 | 60 | %96 | Easy |
| 23 | **Timber Centering for a Pointed Arch** | `level-5006-ar3-pointed-arch-centering.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 24 | **Interlocking Reciprocal Timber Beams** | `level-5007-ar3-reciprocal-timber-beams.level.json` | 48×36 | 1728 | 12 | all | 5 | 64 | %96 | Easy |
| 25 | **Beam Bearing Corbel** | `level-5008-ar3-beam-bearing-corbel.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 26 | **Separated Blocks at a Seismic Joint** | `level-5011-ar3-seismic-joint-blocks.level.json` | 48×36 | 1728 | 13 | all | 5 | 70 | %96 | Easy |
| 27 | **Layered Flexible Base Isolator** | `level-5013-ar3-layered-base-isolator.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 28 | **Radial Arch and Keystone** | `level-5016-ar4-radial-keystone-arch.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 29 | **Alternating Brick and Limestone Courses** | `level-5017-ar4-alternating-brick-limestone.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %96 | Easy |
| 30 | **Diagonal Timber Floor on Joists** | `level-5018-ar4-diagonal-timber-floor.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 31 | **Shadow Joint Between Metal and Stone** | `level-5019-ar4-metal-stone-shadow-joint.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 32 | **Corner Window in a Cantilever** | `level-5020-ar4-cantilever-corner-window.level.json` | 48×36 | 1728 | 10 | all | 5 | 59 | %96 | Easy |
| 33 | **King-Post Roof Truss** | `level-5022-ar4-king-post-roof-truss.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 34 | **Cistern Column Bases Above Water** | `level-5023-ar4-cistern-column-bases.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %96 | Easy |
| 35 | **Concealed Roof Valley Gutter** | `level-5024-ar4-concealed-valley-gutter.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 36 | **Gridshell Corner Force Lines** | `level-5025-ar4-gridshell-corner-forces.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 37 | **Colonnade** | `level-2886-arch-colonnade.level.json` | 48×48 | 2304 | 5 | all | 5 | 66 | %92 | Easy |
| 38 | **Rotunda** | `level-2887-arch-rotunda.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %92 | Easy |
| 39 | **Fluted Column Order** | `level-3652-arch-fluted-column-order.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %92 | Easy |
| 40 | **Groin Vault** | `level-4997-arch-groin-vault.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %92 | Easy |
| 41 | **Two-Story Courtyard Light Well** | `level-5009-ar3-courtyard-light-well.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %92 | Easy |
| 42 | **Zigzag Folded Concrete Plate Roof** | `level-5010-ar3-folded-concrete-plate-roof.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %92 | Easy |
| 43 | **Colored Rammed-Earth Wall Layers** | `level-5014-ar3-rammed-earth-layers.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %92 | Easy |
| 44 | **Overlapping Canopy Roof Tiles** | `level-5015-ar3-overlapping-roof-tile-section.level.json` | 48×36 | 1728 | 12 | all | 6 | 74 | %92 | Easy |
| 45 | **Step Pyramid** | `level-2277-arch-step-pyramid.level.json` | 48×48 | 2304 | 6 | all | 5 | 65 | %88 | Medium |
| 46 | **Minaret** | `level-2888-arch-minaret.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %88 | Medium |
| 47 | **Freestanding Hyperbolic Paraboloid Roof** | `level-5012-ar3-hyperbolic-paraboloid-roof.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %88 | Medium |
| 48 | **Triumphal Arch** | `level-2278-arch-triumphal-arch.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %83 | Medium |
| 49 | **Stone Bridge** | `level-2889-arch-stone-bridge.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %83 | Medium |
| 50 | **Aqueduct** | `level-2279-arch-aqueduct.level.json` | 48×48 | 2304 | 5 | all | 5 | 61 | %79 | Medium |
| 51 | **Coffered Ceiling** | `level-3654-arch-coffered-ceiling.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %79 | Medium |
| 52 | **Stilt House** | `level-2890-arch-stilt-house.level.json` | 48×48 | 2304 | 10 | all | 5 | 73 | %75 | Medium |
| 53 | **Drawbridge** | `level-2891-arch-drawbridge.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %75 | Medium |
| 54 | **Greek Temple** | `level-2280-arch-greek-temple.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %71 | Medium |
| 55 | **Castle Keep** | `level-2892-arch-castle-keep.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %71 | Medium |
| 56 | **Bell Tower** | `level-2281-arch-bell-tower.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %67 | Medium |
| 57 | **Ziggurat** | `level-2282-arch-ziggurat.level.json` | 48×48 | 2304 | 7 | all | 5 | 70 | %62 | Hard |
| 58 | **Cave Dwelling** | `level-2893-arch-cave-dwelling.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %58 | Hard |
| 59 | **Forum Ruins** | `level-2894-arch-forum-ruins.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %58 | Hard |
| 60 | **Onion Domes** | `level-2283-arch-onion-domes.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %54 | Hard |
| 61 | **Gothic Cathedral** | `level-2284-arch-gothic-cathedral.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %50 | Hard |
| 62 | **Glass Dome** | `level-2895-arch-glass-dome.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %46 | Hard |
| 63 | **Geodesic Dome** | `level-2285-arch-geodesic-dome.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %42 | Expert |
| 64 | **Amphitheater** | `level-2286-arch-amphitheater.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %38 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Sticky Stretch Hand, Opening Clothespin Puppet, Hula Hoop, Cloth
  Button Finger Puppets, Water Ring Toss Toy, Yo-Yo String Pattern, Mini Sandbox Digger Toy, Hopscotch Marker and
  Cloth Bag, Folding Caterpillar Ball Toy, Magnifying Color Disc Toy, Foot-Pumped Foam Rocket Toy, Spring Echo Toy
  Microphone, Balanced Hanging Bird Figure, Rubber-Driven Helicopter Disc Toy, Interlocking Gear Drawing Toy, Push-Up
  String Giraffe Toy, Air-Blown Table Football, Wind-Up Spider Toy, Ball-Sorting Ramp Toy Truck, Wooden Sound Activity
  Board, Two-Arrow Pattern Wheel, Fizzing Floating Bath Capsule, Pull-String Crab Claw Toy, Beanbags Bouncing on
  Stretched Cloth, Two-Piece Wooden Toy Flute, Spinning Balance Fork with Balls, Opening Water Wheel Toy, Press-Open
  Wooden Flower Toy, Magnetic Hourglass Grain Pile, Cloth Book with Fruit Pockets), `LevelsToBeAdded/`'daki
  `active-theme-expansion-2/toys/`, `active-theme-expansion-3/toys/` ve `active-theme-expansion-4/toys/`
  paketlerinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi
  (kazanma oranları %100–%75); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 64
  bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Building Blocks** | `level-2287-toy-building-blocks.level.json` | 48×48 | 2304 | 8 | all | 5 | 72 | %100 | Easy |
| 2 | **Hobby Horse** | `level-2288-toy-hobby-horse.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %100 | Easy |
| 3 | **String Bear Puppet** | `level-3657-toy-string-bear-puppet.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %100 | Easy |
| 4 | **Push-Up String Giraffe Toy** | `level-5041-to3-push-up-toy-giraffe.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %100 | Easy |
| 5 | **Fizzing Floating Bath Capsule** | `level-5047-to4-fizzing-bath-capsule.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %100 | Easy |
| 6 | **Beanbags Bouncing on Stretched Cloth** | `level-5049-to4-bouncing-beanbags-on-cloth.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %100 | Easy |
| 7 | **Two-Piece Wooden Toy Flute** | `level-5050-to4-two-piece-wooden-flute.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %100 | Easy |
| 8 | **Press-Open Wooden Flower Toy** | `level-5053-to4-press-open-flower-clicker.level.json` | 48×36 | 1728 | 12 | all | 5 | 76 | %100 | Easy |
| 9 | **Spinning Top** | `level-2289-toy-spinning-top.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %96 | Easy |
| 10 | **Toy Duck** | `level-2290-toy-toy-duck.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %96 | Easy |
| 11 | **Balance Tower** | `level-3656-toy-balance-tower.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 12 | **Marble Run** | `level-3658-toy-marble-run.level.json` | 48×36 | 1728 | 13 | all | 5 | 70 | %96 | Easy |
| 13 | **Magnetic Drawing Board** | `level-3659-toy-magnetic-drawing-board.level.json` | 48×36 | 1728 | 13 | all | 5 | 68 | %96 | Easy |
| 14 | **Wooden Train Bridge** | `level-3660-toy-wooden-train-bridge.level.json` | 48×36 | 1728 | 12 | all | 5 | 62 | %96 | Easy |
| 15 | **Wooden Gliding Game** | `level-3661-toy-wooden-gliding-game.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 16 | **Rope Step Toy** | `level-3662-toy-rope-step-toy.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 17 | **Overhead Ring Toss** | `level-3663-toy-overhead-ring-toss.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 18 | **Funhouse Mirror Robot Toy** | `level-3664-toy-funhouse-mirror-robot.level.json` | 48×36 | 1728 | 12 | all | 5 | 62 | %96 | Easy |
| 19 | **Cardboard Puppet Theatre** | `level-3665-toy-cardboard-puppet-theatre.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 20 | **Sticky Stretch Hand** | `level-5026-toy-sticky-stretch-hand.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %96 | Easy |
| 21 | **Opening Clothespin Puppet** | `level-5027-toy-clothespin-puppet.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 22 | **Hula Hoop** | `level-5028-toy-hula-hoop.level.json` | 48×36 | 1728 | 13 | all | 5 | 68 | %96 | Easy |
| 23 | **Cloth Button Finger Puppets** | `level-5029-toy-button-finger-puppets.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 24 | **Water Ring Toss Toy** | `level-5030-toy-water-ring-toss.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 25 | **Yo-Yo String Pattern** | `level-5031-toy-yo-yo-string-pattern.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 26 | **Mini Sandbox Digger Toy** | `level-5032-toy-mini-sandbox-digger.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 27 | **Hopscotch Marker and Cloth Bag** | `level-5033-toy-hopscotch-marker-and-bag.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 28 | **Folding Caterpillar Ball Toy** | `level-5034-toy-folding-caterpillar-ball.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 29 | **Foot-Pumped Foam Rocket Toy** | `level-5036-to3-foam-rocket-foot-pump.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 30 | **Balanced Hanging Bird Figure** | `level-5038-to3-balanced-hanging-bird.level.json` | 48×36 | 1728 | 12 | all | 5 | 74 | %96 | Easy |
| 31 | **Rubber-Driven Helicopter Disc Toy** | `level-5039-to3-rubber-helicopter-disc.level.json` | 48×36 | 1728 | 11 | all | 5 | 63 | %96 | Easy |
| 32 | **Interlocking Gear Drawing Toy** | `level-5040-to3-gear-drawing-toy.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 33 | **Air-Blown Table Football** | `level-5042-to3-air-blown-table-football.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 34 | **Wind-Up Spider Toy** | `level-5043-to3-wind-up-spider-toy.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 35 | **Ball-Sorting Ramp Toy Truck** | `level-5044-to3-ball-sorting-toy-truck.level.json` | 48×36 | 1728 | 13 | all | 5 | 76 | %96 | Easy |
| 36 | **Wooden Sound Activity Board** | `level-5045-to3-wooden-sound-activity-board.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %96 | Easy |
| 37 | **Pull-String Crab Claw Toy** | `level-5048-to4-pull-string-crab-claw.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 38 | **Spinning Balance Fork with Balls** | `level-5051-to4-rotating-balance-fork.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 39 | **Opening Water Wheel Toy** | `level-5052-to4-opening-water-wheel-toy.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 40 | **Magnetic Hourglass Grain Pile** | `level-5054-to4-magnetic-grain-hourglass.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 41 | **Cloth Book with Fruit Pockets** | `level-5055-to4-cloth-book-fruit-pockets.level.json` | 48×36 | 1728 | 13 | all | 5 | 67 | %96 | Easy |
| 42 | **Toy Drum** | `level-2291-toy-toy-drum.level.json` | 48×36 | 1728 | 7 | all | 5 | 67 | %92 | Easy |
| 43 | **Toy Train** | `level-2292-toy-toy-train.level.json` | 48×48 | 2304 | 10 | all | 5 | 67 | %92 | Easy |
| 44 | **Spring Echo Toy Microphone** | `level-5037-to3-spring-echo-microphone.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %92 | Easy |
| 45 | **Two-Arrow Pattern Wheel** | `level-5046-to4-two-arrow-pattern-wheel.level.json` | 48×36 | 1728 | 13 | all | 5 | 70 | %92 | Easy |
| 46 | **Toy Sailboat** | `level-2293-toy-toy-sailboat.level.json` | 48×48 | 2304 | 8 | all | 5 | 65 | %88 | Medium |
| 47 | **Rocking Horse** | `level-2294-toy-rocking-horse.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %88 | Medium |
| 48 | **Rag Doll** | `level-2295-toy-rag-doll.level.json` | 48×48 | 2304 | 8 | all | 5 | 63 | %83 | Medium |
| 49 | **Jack-in-the-Box** | `level-2296-toy-jack-in-the-box.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %83 | Medium |
| 50 | **Marbles** | `level-2297-toy-marbles.level.json` | 48×48 | 2304 | 9 | bottom | 5 | 69 | %79 | Medium |
| 51 | **Pull-Along Dog** | `level-2298-toy-pull-along-dog.level.json` | 48×48 | 2304 | 7 | all | 5 | 68 | %75 | Medium |
| 52 | **Stacking Rings** | `level-2299-toy-stacking-rings.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %75 | Medium |
| 53 | **Magnifying Color Disc Toy** | `level-5035-toy-magnifying-color-disc.level.json` | 48×36 | 1728 | 13 | all | 5 | 73 | %75 | Medium |
| 54 | **Wind-Up Mouse** | `level-2300-toy-wind-up-mouse.level.json` | 48×48 | 2304 | 7 | all | 5 | 62 | %71 | Medium |
| 55 | **Kaleidoscope** | `level-2301-toy-kaleidoscope.level.json` | 48×48 | 2304 | 9 | all | 5 | 74 | %71 | Medium |
| 56 | **Toy Soldier** | `level-2302-toy-toy-soldier.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %67 | Medium |
| 57 | **Bouncy Ball** | `level-2303-toy-bouncy-ball.level.json` | 48×48 | 2304 | 8 | all | 5 | 64 | %58 | Hard |
| 58 | **Shape Sorter** | `level-2304-toy-shape-sorter.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %58 | Hard |
| 59 | **Toy Xylophone** | `level-2305-toy-toy-xylophone.level.json` | 48×36 | 1728 | 14 | all | 5 | 74 | %54 | Hard |
| 60 | **Plush Bunny** | `level-2306-toy-plush-bunny.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %50 | Hard |
| 61 | **Dollhouse** | `level-2307-toy-dollhouse.level.json` | 48×48 | 2304 | 10 | all | 5 | 71 | %50 | Hard |
| 62 | **Pinwheel** | `level-2308-toy-pinwheel.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 72 | %46 | Hard |
| 63 | **Puzzle Cube** | `level-2309-toy-puzzle-cube.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %42 | Expert |
| 64 | **Sand Bucket** | `level-2310-toy-sand-bucket.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %33 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Carbon Microphone Section, Magneto Wall Telephone, Accessible
  Communication Tablet, Lighthouse Flash Pattern, Punched Telegraph Tape, Conference Speaker Station, Sign Language
  Video Call Screen, Portable Live Caption Display, Transit Stop Announcement Speaker, Stage Cue Light Panel,
  Rising-Arm Railway Semaphore, Tactile Braille Direction Strip, Bridge Speaking Tube, Call-Code Desk Printer,
  Foldable Rescue Ground Marker, Vibrating Stage Rhythm Wristband, Stadium Horn Megaphone, Folding Lifeguard Colour
  Board, Pull-Cord Desk Chime, Picture Choice Wheel, Parabolic Whisper Dishes at a Bench, Bilingual Queue Number
  Display, Removable Bus Stop Change Card, Interpreter Receiver Language Dial, Analog Call Center Note Drum,
  Two-Texture Cane Route in a Park, Underwater Hand Signal Card, Exhibit Induction Loop Section, Tactile and Written
  Park Map, Handheld Dictation Unit), `LevelsToBeAdded/`'daki `active-theme-expansion-2/communication/`,
  `active-theme-expansion-3/communication/` ve `active-theme-expansion-4/communication/` paketlerinden; dosyaları
  raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%71);
  eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 64 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Tin Can Phone** | `level-2311-comm-tin-can-phone.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %100 | Easy |
| 2 | **Underwater Signal Buoy** | `level-3669-comm-underwater-signal-buoy.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %100 | Easy |
| 3 | **Pull-Cord Desk Chime** | `level-5074-cm3-pull-cord-chime.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %100 | Easy |
| 4 | **Two-Texture Cane Route in a Park** | `level-5081-cm4-two-texture-cane-route.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %100 | Easy |
| 5 | **Smoke Signal** | `level-2312-comm-smoke-signal.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %96 | Easy |
| 6 | **Headset** | `level-2313-comm-headset.level.json` | 48×48 | 2304 | 5 | all | 5 | 63 | %96 | Easy |
| 7 | **Morse Light Board** | `level-3666-comm-morse-light-board.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 8 | **Pneumatic Mail Tube** | `level-3667-comm-pneumatic-mail-tube.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %96 | Easy |
| 9 | **Semaphore Signal Tower** | `level-3670-comm-semaphore-signal-tower.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 10 | **Relay Station** | `level-3671-comm-relay-station.level.json` | 48×36 | 1728 | 12 | all | 5 | 59 | %96 | Easy |
| 11 | **Electronic Message Board** | `level-3672-comm-electronic-message-board.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 12 | **Satellite Earth Station** | `level-3673-comm-satellite-earth-station.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 13 | **Theatre Headset Line** | `level-3674-comm-theatre-headset-line.level.json` | 48×36 | 1728 | 9 | all | 5 | 60 | %96 | Easy |
| 14 | **Fiber Light Signal Map** | `level-3675-comm-fiber-light-signal-map.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %96 | Easy |
| 15 | **Carbon Microphone Section** | `level-5056-comm-carbon-microphone-section.level.json` | 48×36 | 1728 | 11 | all | 5 | 75 | %96 | Easy |
| 16 | **Magneto Wall Telephone** | `level-5057-comm-magneto-wall-phone.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 17 | **Lighthouse Flash Pattern** | `level-5059-comm-lighthouse-flash-pattern.level.json` | 48×36 | 1728 | 11 | all | 5 | 59 | %96 | Easy |
| 18 | **Punched Telegraph Tape** | `level-5060-comm-punched-telegraph-tape.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %96 | Easy |
| 19 | **Conference Speaker Station** | `level-5061-comm-conference-speaker-station.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 20 | **Portable Live Caption Display** | `level-5063-comm-portable-live-caption-display.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 21 | **Transit Stop Announcement Speaker** | `level-5064-comm-transit-stop-announcement-speaker.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 22 | **Rising-Arm Railway Semaphore** | `level-5066-cm3-rising-rail-semaphore.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 23 | **Bridge Speaking Tube** | `level-5068-cm3-bridge-speaking-tube.level.json` | 48×36 | 1728 | 9 | all | 5 | 59 | %96 | Easy |
| 24 | **Call-Code Desk Printer** | `level-5069-cm3-printed-call-code.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 25 | **Foldable Rescue Ground Marker** | `level-5070-cm3-foldable-rescue-ground-marker.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 26 | **Stadium Horn Megaphone** | `level-5072-cm3-stadium-megaphone.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 27 | **Folding Lifeguard Colour Board** | `level-5073-cm3-lifeguard-folding-board.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 28 | **Parabolic Whisper Dishes at a Bench** | `level-5076-cm4-whispering-benches-dishes.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 29 | **Removable Bus Stop Change Card** | `level-5078-cm4-removable-bus-stop-card.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %96 | Easy |
| 30 | **Interpreter Receiver Language Dial** | `level-5079-cm4-interpretation-receiver-dial.level.json` | 48×36 | 1728 | 11 | all | 5 | 63 | %96 | Easy |
| 31 | **Analog Call Center Note Drum** | `level-5080-cm4-analog-note-drum.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %96 | Easy |
| 32 | **Underwater Hand Signal Card** | `level-5082-cm4-underwater-hand-signal-card.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %96 | Easy |
| 33 | **Exhibit Induction Loop Section** | `level-5083-cm4-exhibit-induction-loop.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 34 | **Tactile and Written Park Map** | `level-5084-cm4-tactile-and-written-park-map.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 35 | **Handheld Dictation Unit** | `level-5085-cm4-handheld-dictation-unit.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 36 | **Walkie-Talkie** | `level-2314-comm-walkie-talkie.level.json` | 48×48 | 2304 | 7 | all | 5 | 70 | %92 | Easy |
| 37 | **Tactile Braille Direction Strip** | `level-5067-cm3-braille-direction-strip.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %92 | Easy |
| 38 | **Vibrating Stage Rhythm Wristband** | `level-5071-cm3-vibrating-rhythm-band.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %92 | Easy |
| 39 | **Picture Choice Wheel** | `level-5075-cm3-picture-choice-wheel.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %92 | Easy |
| 40 | **Signal Lamp** | `level-2315-comm-signal-lamp.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %88 | Medium |
| 41 | **Payphone** | `level-2316-comm-payphone.level.json` | 48×48 | 2304 | 6 | all | 5 | 59 | %88 | Medium |
| 42 | **Sign Language Video Call Screen** | `level-5062-comm-sign-language-video-screen.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %88 | Medium |
| 43 | **Bilingual Queue Number Display** | `level-5077-cm4-bilingual-queue-display.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %88 | Medium |
| 44 | **Telegraph Key** | `level-2317-comm-telegraph-key.level.json` | 48×48 | 2304 | 7 | all | 5 | 66 | %83 | Medium |
| 45 | **Satellite Dish** | `level-2318-comm-satellite-dish.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %83 | Medium |
| 46 | **Radio Tower** | `level-2319-comm-radio-tower.level.json` | 48×48 | 2304 | 7 | all | 5 | 76 | %79 | Medium |
| 47 | **Talking Drum** | `level-2320-comm-talking-drum.level.json` | 48×48 | 2304 | 6 | all | 5 | 73 | %79 | Medium |
| 48 | **Wi-Fi Router** | `level-2321-comm-wi-fi-router.level.json` | 48×48 | 2304 | 8 | all | 5 | 76 | %75 | Medium |
| 49 | **Message in a Bottle** | `level-2322-comm-message-in-a-bottle.level.json` | 48×48 | 2304 | 7 | sides | 5 | 69 | %75 | Medium |
| 50 | **Accessible Communication Tablet** | `level-5058-comm-accessible-communication-tablet.level.json` | 48×36 | 1728 | 13 | all | 5 | 70 | %75 | Medium |
| 51 | **Cordless Phone** | `level-2323-comm-cordless-phone.level.json` | 48×36 | 1728 | 8 | all | 5 | 59 | %71 | Medium |
| 52 | **Stage Cue Light Panel** | `level-5065-comm-stage-cue-light-panel.level.json` | 48×36 | 1728 | 13 | all | 5 | 64 | %71 | Medium |
| 53 | **Flip Phone** | `level-2324-comm-flip-phone.level.json` | 48×48 | 2304 | 8 | all | 5 | 71 | %67 | Medium |
| 54 | **Answering Machine** | `level-2325-comm-answering-machine.level.json` | 48×48 | 2304 | 8 | all | 5 | 68 | %62 | Hard |
| 55 | **Webcam** | `level-2326-comm-webcam.level.json` | 48×48 | 2304 | 9 | all | 5 | 74 | %58 | Hard |
| 56 | **Ham Radio** | `level-2327-comm-ham-radio.level.json` | 48×48 | 2304 | 8 | all | 5 | 67 | %58 | Hard |
| 57 | **Carrier Pigeon** | `level-2328-comm-carrier-pigeon.level.json` | 48×48 | 2304 | 9 | all | 5 | 72 | %54 | Hard |
| 58 | **Smartwatch** | `level-2329-comm-smartwatch.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %50 | Hard |
| 59 | **Signal Flags** | `level-2330-comm-signal-flags.level.json` | 48×48 | 2304 | 9 | all | 5 | 66 | %50 | Hard |
| 60 | **Switchboard** | `level-2331-comm-switchboard.level.json` | 48×48 | 2304 | 9 | all | 5 | 74 | %46 | Hard |
| 61 | **Baby Monitor** | `level-2332-comm-baby-monitor.level.json` | 48×48 | 2304 | 11 | all | 5 | 66 | %42 | Expert |
| 62 | **Intercom** | `level-2333-comm-intercom.level.json` | 48×48 | 2304 | 12 | all | 5 | 68 | %38 | Expert |
| 63 | **Smartphone** | `level-2334-comm-smartphone.level.json` | 48×48 | 2304 | 13 | all | 5 | 66 | %33 | Expert |
| 64 | **Digital Call Panel** | `level-3668-comm-digital-call-panel.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %29 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Modular Docking Station, Rotating-Hinge E-Ink Notepad, Expansion
  Card Slots and Computer Case, Portrait Monitor Stand, Keyboard Switch Cross-Section, Stylus Charging Dock, Sliding
  Data Center Drive Tray, Numbered Cable Patch Panel, Modular CPU Cooling Tower, KVM Display Switch, Processor Vapor
  Chamber Layers, Block-Cursor Terminal, Optical Mouse Sensor Cutaway, Haptic Surface Pressure Zones, Curved Screen
  Audio Controls, Trackball with Two Large Buttons, Dot Matrix Printer Ribbon Path, Rotating Digitizer Dial,
  Multi-Screen Wall Controller, Rugged Solar Field Terminal, Side-Hinged Webcam Slider, Two-Color Video Editing
  Timeline, Film Negative Rail Scanner, Thermal Transfer Label Printer Head, Single-Switch Screen Keyboard, Rotary
  Encoder Waveform Display, Keyboard on Cork Underlay, Dual Keyboard Light Channels, Power and Ready Startup Lamps,
  Paired Color Calibration Cards), `LevelsToBeAdded/`'daki `active-theme-expansion-2/computers/`,
  `active-theme-expansion-3/computers/` ve `active-theme-expansion-4/computers/` paketlerinden; dosyaları
  raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%88);
  eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 64 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Punch Card** | `level-2335-pc-punch-card.level.json` | 48×48 | 2304 | 5 | all | 5 | 69 | %100 | Easy |
| 2 | **Flat Flex Data Cable** | `level-3677-pc-flat-flex-data-cable.level.json` | 48×36 | 1728 | 8 | all | 5 | 73 | %100 | Easy |
| 3 | **Shortcut Key Panel** | `level-3682-pc-shortcut-key-panel.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %100 | Easy |
| 4 | **Mini Computer Cluster** | `level-3685-pc-mini-computer-cluster.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %100 | Easy |
| 5 | **Block-Cursor Terminal** | `level-5097-cp3-block-cursor-terminal.level.json` | 48×36 | 1728 | 9 | all | 5 | 61 | %100 | Easy |
| 6 | **Rotary Encoder Waveform Display** | `level-5111-cp4-encoder-waveform-display.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %100 | Easy |
| 7 | **Keyboard on Cork Underlay** | `level-5112-cp4-keyboard-cork-underlay.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %100 | Easy |
| 8 | **USB Stick** | `level-2336-pc-usb-stick.level.json` | 48×48 | 2304 | 8 | all | 5 | 73 | %96 | Easy |
| 9 | **Solid State Drive** | `level-2337-pc-solid-state-drive.level.json` | 48×48 | 2304 | 7 | all | 5 | 65 | %96 | Easy |
| 10 | **Optical Disc Drive** | `level-3676-pc-optical-disc-drive.level.json` | 48×36 | 1728 | 11 | all | 5 | 63 | %96 | Easy |
| 11 | **Laptop Hinge Cross-Section** | `level-3678-pc-laptop-hinge-section.level.json` | 48×36 | 1728 | 13 | all | 5 | 77 | %96 | Easy |
| 12 | **Graphics Card Fan Array** | `level-3680-pc-graphics-card-fan-array.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 13 | **Liquid Cooling Loop** | `level-3681-pc-liquid-cooling-loop.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 14 | **Uninterruptible Power Unit** | `level-3684-pc-uninterruptible-power-unit.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 15 | **Modular Docking Station** | `level-5086-pc-modular-docking-station.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 16 | **Rotating-Hinge E-Ink Notepad** | `level-5087-pc-rotating-eink-notepad.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 17 | **Expansion Card Slots and Computer Case** | `level-5088-pc-expansion-slots-and-case.level.json` | 48×36 | 1728 | 14 | all | 5 | 67 | %96 | Easy |
| 18 | **Portrait Monitor Stand** | `level-5089-pc-portrait-monitor-stand.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 19 | **Stylus Charging Dock** | `level-5091-pc-stylus-charging-dock.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 20 | **Sliding Data Center Drive Tray** | `level-5092-pc-sliding-data-center-drive-tray.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %96 | Easy |
| 21 | **Numbered Cable Patch Panel** | `level-5093-pc-numbered-cable-patch-panel.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 22 | **Modular CPU Cooling Tower** | `level-5094-pc-modular-cpu-cooling-tower.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %96 | Easy |
| 23 | **Processor Vapor Chamber Layers** | `level-5096-cp3-processor-vapor-chamber.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 24 | **Optical Mouse Sensor Cutaway** | `level-5098-cp3-optical-mouse-section.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 25 | **Haptic Surface Pressure Zones** | `level-5099-cp3-haptic-pressure-zones.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %96 | Easy |
| 26 | **Curved Screen Audio Controls** | `level-5100-cp3-curved-audio-display.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 27 | **Trackball with Two Large Buttons** | `level-5101-cp3-dual-button-trackball.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 28 | **Dot Matrix Printer Ribbon Path** | `level-5102-cp3-dot-matrix-ribbon-path.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 29 | **Rotating Digitizer Dial** | `level-5103-cp3-rotating-digitizer-dial.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %96 | Easy |
| 30 | **Rugged Solar Field Terminal** | `level-5105-cp3-rugged-solar-field-terminal.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 31 | **Side-Hinged Webcam Slider** | `level-5106-cp4-side-hinged-webcam-slider.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 32 | **Film Negative Rail Scanner** | `level-5108-cp4-film-negative-rail-scanner.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 33 | **Thermal Transfer Label Printer Head** | `level-5109-cp4-thermal-transfer-label-head.level.json` | 48×36 | 1728 | 6 | all | 5 | 61 | %96 | Easy |
| 34 | **Single-Switch Screen Keyboard** | `level-5110-cp4-single-switch-screen-keyboard.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %96 | Easy |
| 35 | **Dual Keyboard Light Channels** | `level-5113-cp4-dual-keyboard-light-channels.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 36 | **Paired Color Calibration Cards** | `level-5115-cp4-paired-color-calibration-cards.level.json` | 48×36 | 1728 | 13 | all | 5 | 70 | %96 | Easy |
| 37 | **RAM Stick** | `level-2338-pc-ram-stick.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %92 | Easy |
| 38 | **Magnetic Tape Drive** | `level-3679-pc-magnetic-tape-drive.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %92 | Easy |
| 39 | **Keyboard Switch Cross-Section** | `level-5090-pc-keyboard-switch-cross-section.level.json` | 48×36 | 1728 | 13 | all | 5 | 65 | %92 | Easy |
| 40 | **KVM Display Switch** | `level-5095-pc-kvm-display-switch.level.json` | 48×36 | 1728 | 12 | all | 5 | 60 | %92 | Easy |
| 41 | **Two-Color Video Editing Timeline** | `level-5107-cp4-video-cut-join-timeline.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %92 | Easy |
| 42 | **Power and Ready Startup Lamps** | `level-5114-cp4-power-and-ready-lamps.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %92 | Easy |
| 43 | **CPU Chip** | `level-2339-pc-cpu-chip.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %88 | Medium |
| 44 | **VR Headset** | `level-2340-pc-vr-headset.level.json` | 48×48 | 2304 | 7 | all | 5 | 65 | %88 | Medium |
| 45 | **Backup Drive Tower** | `level-3683-pc-backup-drive-tower.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %88 | Medium |
| 46 | **Multi-Screen Wall Controller** | `level-5104-cp3-multi-display-controller.level.json` | 48×36 | 1728 | 9 | all | 5 | 61 | %88 | Medium |
| 47 | **Computer Monitor** | `level-2341-pc-computer-monitor.level.json` | 48×48 | 2304 | 9 | all | 5 | 66 | %83 | Medium |
| 48 | **E-Reader** | `level-2342-pc-e-reader.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %83 | Medium |
| 49 | **Hard Drive** | `level-2343-pc-hard-drive.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %79 | Medium |
| 50 | **Server Rack** | `level-2344-pc-server-rack.level.json` | 48×36 | 1728 | 7 | all | 5 | 71 | %75 | Medium |
| 51 | **Cooling Fan** | `level-2345-pc-cooling-fan.level.json` | 48×48 | 2304 | 7 | all | 5 | 66 | %75 | Medium |
| 52 | **Power Supply** | `level-2346-pc-power-supply.level.json` | 48×48 | 2304 | 8 | all | 5 | 67 | %71 | Medium |
| 53 | **Graphics Tablet** | `level-2347-pc-graphics-tablet.level.json` | 48×48 | 2304 | 7 | all | 5 | 74 | %67 | Medium |
| 54 | **Flatbed Scanner** | `level-2348-pc-flatbed-scanner.level.json` | 48×48 | 2304 | 8 | all | 5 | 65 | %67 | Medium |
| 55 | **Mechanical Keyboard** | `level-2349-pc-mechanical-keyboard.level.json` | 48×48 | 2304 | 8 | all | 5 | 62 | %62 | Hard |
| 56 | **Motherboard** | `level-2350-pc-motherboard.level.json` | 48×48 | 2304 | 7 | all | 5 | 65 | %58 | Hard |
| 57 | **Computer Case** | `level-2351-pc-computer-case.level.json` | 48×48 | 2304 | 9 | all | 5 | 68 | %58 | Hard |
| 58 | **Tablet Computer** | `level-2352-pc-tablet-computer.level.json` | 48×48 | 2304 | 8 | all | 5 | 73 | %54 | Hard |
| 59 | **Mainframe** | `level-2353-pc-mainframe.level.json` | 48×48 | 2304 | 8 | all | 5 | 64 | %50 | Hard |
| 60 | **Graphics Card** | `level-2354-pc-graphics-card.level.json` | 48×48 | 2304 | 9 | all | 5 | 74 | %50 | Hard |
| 61 | **Ethernet Cable** | `level-2355-pc-ethernet-cable.level.json` | 48×48 | 2304 | 10 | all | 5 | 74 | %46 | Hard |
| 62 | **3D Printer** | `level-2356-pc-3d-printer.level.json` | 48×48 | 2304 | 10 | all | 5 | 71 | %42 | Expert |
| 63 | **Network Switch** | `level-2357-pc-network-switch.level.json` | 48×48 | 2304 | 10 | all | 5 | 69 | %38 | Expert |
| 64 | **All-in-One PC** | `level-2358-pc-all-in-one-pc.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %33 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Curved Dough Scraper, Cheesecloth Straining Frame, Pasta Drying
  Tree, Olive Pitter, Wide-Mouth Canning Funnel, Tea Strainer and Rest, Vacuum Jar Lid, Honey Dipper and Comb Tray,
  Crepe Spreader Rod, Dough Proofing Basket, Wavy-Base Potato Masher, Double-Hinged Nutcracker, Ridged Bamboo Rolling
  Mat, Star and Flower Piping Tips, Round Melon Baller, Folding-Handle Steam Tray, Spider Skimmer above a Frying Pot,
  Adjustable Cake Splitting Guide, Wire Egg Slicer, Multi-Ring Egg Portion Pan, Wavy Vegetable Strip Cutter, Notched
  Ceramic Tea Bag Hook, Fixed-Handle Cheese Planer, Multi-Blade Herb Scissors, Three-Spout Sauce Dispenser, Spring
  Cookie Press, One-Strip Crank Peeler, Pineapple Ring Corer, Hand-Cranked Pasta Roller Mouth, Ceramic Spoon Rest
  Groove), `LevelsToBeAdded/`'daki `active-theme-expansion-2/kitchen/`, `active-theme-expansion-3/kitchen/` ve
  `active-theme-expansion-4/kitchen/` paketlerinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%88); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 64 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Rolling Pin** | `level-2359-kit-rolling-pin.level.json` | 48×48 | 2304 | 5 | all | 5 | 71 | %100 | Easy |
| 2 | **Oven Mitt** | `level-2360-kit-oven-mitt.level.json` | 48×36 | 1728 | 5 | all | 5 | 68 | %100 | Easy |
| 3 | **Wavy-Base Potato Masher** | `level-5126-kw3-wavy-potato-masher.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %100 | Easy |
| 4 | **Double-Hinged Nutcracker** | `level-5127-kw3-double-hinge-nutcracker.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %100 | Easy |
| 5 | **Multi-Ring Egg Portion Pan** | `level-5135-kw3-multi-ring-egg-pan.level.json` | 48×36 | 1728 | 14 | all | 5 | 64 | %100 | Easy |
| 6 | **Wavy Vegetable Strip Cutter** | `level-5136-ki4-wavy-vegetable-strip-cutter.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %100 | Easy |
| 7 | **Fixed-Handle Cheese Planer** | `level-5138-ki4-fixed-handle-cheese-planer.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %100 | Easy |
| 8 | **Spring Cookie Press** | `level-5141-ki4-spring-cookie-press.level.json` | 48×36 | 1728 | 8 | all | 5 | 73 | %100 | Easy |
| 9 | **Pepper Mill** | `level-2361-kit-pepper-mill.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %96 | Easy |
| 10 | **Kettle** | `level-2362-kit-kettle.level.json` | 48×36 | 1728 | 5 | all | 5 | 62 | %96 | Easy |
| 11 | **Manti Mold** | `level-3686-kit-manti-mold.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %96 | Easy |
| 12 | **Pressure Cooker** | `level-3687-kit-pressure-cooker.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 13 | **Bamboo Steamer Basket** | `level-3688-kit-bamboo-steamer-basket.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %96 | Easy |
| 14 | **Salad Spinner** | `level-3689-kit-salad-spinner.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %96 | Easy |
| 15 | **Citrus Zester** | `level-3690-kit-citrus-zester.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 16 | **Strainer Ladle** | `level-3691-kit-strainer-ladle.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 17 | **Cast-Iron Grill** | `level-3692-kit-cast-iron-grill.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 18 | **Cake Ring Mold** | `level-3693-kit-cake-ring-mold.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 19 | **Fondue Set** | `level-3694-kit-fondue-set.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 20 | **Cake Icing Turntable** | `level-3695-kit-cake-icing-turntable.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %96 | Easy |
| 21 | **Curved Dough Scraper** | `level-5116-kit-curved-dough-scraper.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 22 | **Cheesecloth Straining Frame** | `level-5117-kit-cheesecloth-strainer-frame.level.json` | 48×36 | 1728 | 11 | all | 5 | 75 | %96 | Easy |
| 23 | **Pasta Drying Tree** | `level-5118-kit-pasta-drying-tree.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 24 | **Olive Pitter** | `level-5119-kit-olive-pitter.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 25 | **Tea Strainer and Rest** | `level-5121-kit-tea-strainer-and-rest.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 26 | **Honey Dipper and Comb Tray** | `level-5123-kit-honey-dipper-comb-tray.level.json` | 48×36 | 1728 | 7 | all | 5 | 66 | %96 | Easy |
| 27 | **Crepe Spreader Rod** | `level-5124-kit-crepe-spreader.level.json` | 48×36 | 1728 | 11 | all | 5 | 57 | %96 | Easy |
| 28 | **Dough Proofing Basket** | `level-5125-kit-proofing-dough-basket.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %96 | Easy |
| 29 | **Ridged Bamboo Rolling Mat** | `level-5128-kw3-bamboo-roll-mat.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 30 | **Star and Flower Piping Tips** | `level-5129-kw3-star-flower-piping-bag.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 31 | **Folding-Handle Steam Tray** | `level-5131-kw3-folding-steam-tray.level.json` | 48×36 | 1728 | 7 | all | 5 | 61 | %96 | Easy |
| 32 | **Spider Skimmer above a Frying Pot** | `level-5132-kw3-wire-spider-skimmer.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 33 | **Adjustable Cake Splitting Guide** | `level-5133-kw3-adjustable-cake-guide.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 34 | **Wire Egg Slicer** | `level-5134-kw3-wire-egg-slicer.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %96 | Easy |
| 35 | **Notched Ceramic Tea Bag Hook** | `level-5137-ki4-notched-ceramic-teabag-hook.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 36 | **Multi-Blade Herb Scissors** | `level-5139-ki4-multi-blade-herb-scissors.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 37 | **Three-Spout Sauce Dispenser** | `level-5140-ki4-three-spout-sauce-dispenser.level.json` | 48×36 | 1728 | 10 | all | 5 | 75 | %96 | Easy |
| 38 | **One-Strip Crank Peeler** | `level-5142-ki4-one-strip-crank-peeler.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 39 | **Pineapple Ring Corer** | `level-5143-ki4-pineapple-ring-corer.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 40 | **Ceramic Spoon Rest Groove** | `level-5145-ki4-ceramic-spoon-rest-groove.level.json` | 48×36 | 1728 | 8 | all | 5 | 60 | %96 | Easy |
| 41 | **Ladle** | `level-2363-kit-ladle.level.json` | 48×36 | 1728 | 5 | all | 5 | 66 | %92 | Easy |
| 42 | **Round Melon Baller** | `level-5130-kw3-melon-baller.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %92 | Easy |
| 43 | **Hand-Cranked Pasta Roller Mouth** | `level-5144-ki4-hand-cranked-pasta-rollers.level.json` | 48×36 | 1728 | 7 | all | 5 | 75 | %92 | Easy |
| 44 | **Mortar and Pestle** | `level-2364-kit-mortar-and-pestle.level.json` | 48×36 | 1728 | 5 | all | 5 | 63 | %88 | Medium |
| 45 | **Whisk** | `level-2365-kit-whisk.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %88 | Medium |
| 46 | **Wide-Mouth Canning Funnel** | `level-5120-kit-wide-mouth-canning-funnel.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %88 | Medium |
| 47 | **Vacuum Jar Lid** | `level-5122-kit-vacuum-jar-lid.level.json` | 48×36 | 1728 | 14 | all | 5 | 68 | %88 | Medium |
| 48 | **Colander** | `level-2366-kit-colander.level.json` | 48×48 | 2304 | 5 | sides | 5 | 65 | %83 | Medium |
| 49 | **Spatula** | `level-2367-kit-spatula.level.json` | 48×48 | 2304 | 6 | sides | 5 | 72 | %83 | Medium |
| 50 | **Juicer** | `level-2368-kit-juicer.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %79 | Medium |
| 51 | **Stand Mixer** | `level-2369-kit-stand-mixer.level.json` | 48×48 | 2304 | 6 | sides | 5 | 66 | %79 | Medium |
| 52 | **Frying Pan** | `level-2370-kit-frying-pan.level.json` | 48×48 | 2304 | 6 | all | 5 | 61 | %75 | Medium |
| 53 | **Egg Timer** | `level-2371-kit-egg-timer.level.json` | 48×48 | 2304 | 6 | sides | 5 | 64 | %67 | Medium |
| 54 | **Toaster** | `level-2372-kit-toaster.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %67 | Medium |
| 55 | **Grater** | `level-2373-kit-grater.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %62 | Hard |
| 56 | **Saucepan** | `level-2374-kit-saucepan.level.json` | 48×48 | 2304 | 7 | all | 5 | 63 | %58 | Hard |
| 57 | **French Press** | `level-2375-kit-french-press.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %58 | Hard |
| 58 | **Coffee Maker** | `level-2376-kit-coffee-maker.level.json` | 48×48 | 2304 | 7 | all | 5 | 73 | %54 | Hard |
| 59 | **Waffle Iron** | `level-2377-kit-waffle-iron.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %50 | Hard |
| 60 | **Measuring Cups** | `level-2378-kit-measuring-cups.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 61 | %50 | Hard |
| 61 | **Microwave** | `level-2379-kit-microwave.level.json` | 48×48 | 2304 | 8 | all | 5 | 73 | %46 | Hard |
| 62 | **Blender** | `level-2380-kit-blender.level.json` | 48×48 | 2304 | 8 | all | 5 | 75 | %42 | Expert |
| 63 | **Cutting Board** | `level-2381-kit-cutting-board.level.json` | 48×48 | 2304 | 9 | bottom | 5 | 75 | %42 | Expert |
| 64 | **Spice Rack** | `level-2382-kit-spice-rack.level.json` | 48×48 | 2304 | 9 | all | 5 | 71 | %33 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Vegetable Shade-Net Rolls, Tomato Spiral Support, Seed Tape
  Tray, Rain Barrel Tap, Soil Moisture Dial, Spiked Lawn Aerator Roller, Greenhouse Glazing Clip, Seedling Carry Tray,
  Fruit Harvesting Net, Bird Bath Basin, Half-Moon Lawn Edger, Double-Sided Star Hoe, Branch Stake and Cloth Tie,
  Stepped Wall Bracket for Hanging Pots, Perforated Sapling Guard Tubes, Long-Handled Soft-Jaw Snail Picker, Textured
  Seed-Pressing Roller, Shaded Herb Drying Rack, Balcony Saucer with Drain Channel, Tensioned Raised-Bed Tunnel Cover,
  Forked Fruit Thinning Tool, Flexible Orchid Pot Clip, Four-Prong Soil Row Marker, Crossing Weed Grabber, Half-Pipe
  Mulch Spreader, Gutter Collecting Water Between Pots, Freestanding Greenhouse Door Support, Cactus Grabber with
  Detachable Tips, Layered Worm Compost Drawer, Two-Material Glove Drying Rack), `LevelsToBeAdded/`'daki
  `active-theme-expansion-2/garden/`, `active-theme-expansion-3/garden/` ve `active-theme-expansion-4/garden/`
  paketlerinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi
  (kazanma oranları %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 64
  bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Watering Can** | `level-2383-gdn-watering-can.level.json` | 48×48 | 2304 | 5 | all | 5 | 72 | %100 | Easy |
| 2 | **Seedling Marker Board** | `level-3699-gdn-seedling-marker-board.level.json` | 48×36 | 1728 | 9 | all | 5 | 75 | %100 | Easy |
| 3 | **Bamboo Trellis** | `level-3704-gdn-bamboo-trellis.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %100 | Easy |
| 4 | **Double-Sided Star Hoe** | `level-5157-gt3-double-sided-star-hoe.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %100 | Easy |
| 5 | **Shaded Herb Drying Rack** | `level-5163-gt3-shade-herb-drying-rack.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %100 | Easy |
| 6 | **Flexible Orchid Pot Clip** | `level-5167-ga4-flexible-orchid-pot-clip.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %100 | Easy |
| 7 | **Gutter Collecting Water Between Pots** | `level-5171-ga4-between-pot-water-gutter.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %100 | Easy |
| 8 | **Cactus Grabber with Detachable Tips** | `level-5173-ga4-replaceable-cactus-grabber-tips.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %100 | Easy |
| 9 | **Dibber** | `level-2384-gdn-dibber.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %96 | Easy |
| 10 | **Garden Spade** | `level-2385-gdn-garden-spade.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %96 | Easy |
| 11 | **Grafting Knife** | `level-3696-gdn-grafting-knife.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 12 | **Soil Sieve** | `level-3698-gdn-soil-sieve.level.json` | 48×36 | 1728 | 7 | all | 5 | 63 | %96 | Easy |
| 13 | **Pruning Saw** | `level-3700-gdn-pruning-saw.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 14 | **Raised Bed Kit** | `level-3702-gdn-raised-bed-kit.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %96 | Easy |
| 15 | **Folding Cold Frame** | `level-3705-gdn-folding-cold-frame.level.json` | 48×36 | 1728 | 11 | all | 5 | 63 | %96 | Easy |
| 16 | **Vegetable Shade-Net Rolls** | `level-5146-gdn-shade-net-rolls.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %96 | Easy |
| 17 | **Tomato Spiral Support** | `level-5147-gdn-tomato-spiral-support.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 18 | **Seed Tape Tray** | `level-5148-gdn-seed-tape-tray.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %96 | Easy |
| 19 | **Rain Barrel Tap** | `level-5149-gdn-rain-barrel-tap.level.json` | 48×36 | 1728 | 14 | all | 5 | 68 | %96 | Easy |
| 20 | **Soil Moisture Dial** | `level-5150-gdn-soil-moisture-dial.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 21 | **Spiked Lawn Aerator Roller** | `level-5151-gdn-spiked-lawn-aerator-roller.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 22 | **Greenhouse Glazing Clip** | `level-5152-gdn-greenhouse-glazing-clip.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %96 | Easy |
| 23 | **Seedling Carry Tray** | `level-5153-gdn-seedling-carry-tray.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 24 | **Fruit Harvesting Net** | `level-5154-gdn-fruit-catching-net.level.json` | 48×36 | 1728 | 13 | all | 5 | 67 | %96 | Easy |
| 25 | **Bird Bath Basin** | `level-5155-gdn-bird-bath-basin.level.json` | 48×36 | 1728 | 13 | all | 5 | 67 | %96 | Easy |
| 26 | **Half-Moon Lawn Edger** | `level-5156-gt3-half-moon-lawn-edger.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 27 | **Branch Stake and Cloth Tie** | `level-5158-gt3-branch-stake-cloth-tie.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 28 | **Stepped Wall Bracket for Hanging Pots** | `level-5159-gt3-angled-pot-bracket.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 29 | **Perforated Sapling Guard Tubes** | `level-5160-gt3-perforated-sapling-guards.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 30 | **Long-Handled Soft-Jaw Snail Picker** | `level-5161-gt3-soft-jaw-snail-picker.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 31 | **Textured Seed-Pressing Roller** | `level-5162-gt3-textured-seed-roller.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 32 | **Balcony Saucer with Drain Channel** | `level-5164-gt3-drain-channel-saucer.level.json` | 48×36 | 1728 | 11 | all | 5 | 62 | %96 | Easy |
| 33 | **Tensioned Raised-Bed Tunnel Cover** | `level-5165-gt3-tensioned-tunnel-cover.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %96 | Easy |
| 34 | **Forked Fruit Thinning Tool** | `level-5166-ga4-forked-fruit-thinner.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 35 | **Four-Prong Soil Row Marker** | `level-5168-ga4-four-prong-row-marker.level.json` | 48×36 | 1728 | 9 | all | 5 | 60 | %96 | Easy |
| 36 | **Crossing Weed Grabber** | `level-5169-ga4-crossing-weed-grabber.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 37 | **Half-Pipe Mulch Spreader** | `level-5170-ga4-half-pipe-mulch-spreader.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 38 | **Freestanding Greenhouse Door Support** | `level-5172-ga4-freestanding-greenhouse-frame.level.json` | 48×36 | 1728 | 9 | all | 5 | 61 | %96 | Easy |
| 39 | **Layered Worm Compost Drawer** | `level-5174-ga4-layered-worm-compost-tray.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %96 | Easy |
| 40 | **Two-Material Glove Drying Rack** | `level-5175-ga4-two-sided-glove-dryer.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 41 | **Trowel** | `level-2386-gdn-trowel.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %92 | Easy |
| 42 | **Hand Fork** | `level-2387-gdn-hand-fork.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %92 | Easy |
| 43 | **Seedling Transplanting Spade** | `level-3697-gdn-seedling-transplanting-spade.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %92 | Easy |
| 44 | **Leaf Basket** | `level-3701-gdn-leaf-basket.level.json` | 48×36 | 1728 | 7 | all | 5 | 57 | %92 | Easy |
| 45 | **Pitchfork** | `level-2388-gdn-pitchfork.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %88 | Medium |
| 46 | **Sprinkler** | `level-2389-gdn-sprinkler.level.json` | 48×48 | 2304 | 10 | sides | 5 | 71 | %88 | Medium |
| 47 | **Garden Kneeler** | `level-2390-gdn-garden-kneeler.level.json` | 48×48 | 2304 | 6 | sides | 5 | 63 | %83 | Medium |
| 48 | **Rake** | `level-2391-gdn-rake.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %83 | Medium |
| 49 | **Scythe** | `level-2392-gdn-scythe.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %79 | Medium |
| 50 | **Drip Hose Distributor** | `level-3703-gdn-drip-hose-distributor.level.json` | 48×36 | 1728 | 12 | all | 5 | 61 | %79 | Medium |
| 51 | **Hoe** | `level-2393-gdn-hoe.level.json` | 48×36 | 1728 | 10 | all | 5 | 75 | %75 | Medium |
| 52 | **Lawn Mower** | `level-2394-gdn-lawn-mower.level.json` | 48×36 | 1728 | 7 | all | 5 | 63 | %71 | Medium |
| 53 | **Hedge Trimmer** | `level-2395-gdn-hedge-trimmer.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %71 | Medium |
| 54 | **Hedge Shears** | `level-2396-gdn-hedge-shears.level.json` | 48×48 | 2304 | 7 | sides | 5 | 65 | %67 | Medium |
| 55 | **Garden Hose** | `level-2397-gdn-garden-hose.level.json` | 48×48 | 2304 | 7 | all | 5 | 68 | %67 | Medium |
| 56 | **Pruning Shears** | `level-2398-gdn-pruning-shears.level.json` | 48×36 | 1728 | 7 | all | 5 | 63 | %62 | Hard |
| 57 | **Chainsaw** | `level-2399-gdn-chainsaw.level.json` | 48×48 | 2304 | 7 | all | 5 | 64 | %58 | Hard |
| 58 | **Compost Bin** | `level-2400-gdn-compost-bin.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %54 | Hard |
| 59 | **Pressure Sprayer** | `level-2401-gdn-pressure-sprayer.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 63 | %50 | Hard |
| 60 | **Bulb Planter** | `level-2402-gdn-bulb-planter.level.json` | 48×48 | 2304 | 8 | sides | 5 | 76 | %50 | Hard |
| 61 | **Wheelbarrow** | `level-2403-gdn-wheelbarrow.level.json` | 48×48 | 2304 | 8 | sides | 5 | 71 | %46 | Hard |
| 62 | **Leaf Blower** | `level-2404-gdn-leaf-blower.level.json` | 48×48 | 2304 | 8 | all | 5 | 65 | %42 | Expert |
| 63 | **Seed Packet** | `level-2405-gdn-seed-packet.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %38 | Expert |
| 64 | **Loppers** | `level-2406-gdn-loppers.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %33 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Marsh Mallow Flower, Artichoke Flower, Almond Blossom Branch,
  Himalayan Blue Poppy, Hoya Flower Sphere, Firebush Flower Cluster, Primrose, King Protea, Hydrangea Cluster,
  Sensitive Plant Flower, Purple Passionflower Corona, Hanging Pink Medinilla Cluster, Edelweiss Star of Woolly
  Bracts, Blue Echinops Globe, Star Jasmine Five-Petal Spiral, Pomegranate Flower in Profile, Periwinkle Pinwheels
  amid Leaves, Callistemon Bottlebrush Flowers, Checkered Fritillaria Bell, Viburnum Outer Floret Ring, Tigridia with
  Three Broad Purple Petals, White Trillium Over Dark Leaves, Blue Borage with Dark Anthers, Pink Zephyranthes with
  Fine Stripes, Sweet Pea with a Broad Flag Petal, Four Petals of a Clarkia, Creeping Rockrose with a Yellow Center,
  Witch Hazel Ribbon Petals, Clerodendrum White Flower from Red Bracts, Silk Tree Pink Stamen Brush),
  `LevelsToBeAdded/`'daki `active-theme-expansion-2/flowers/`, `active-theme-expansion-3/flowers/` ve
  `active-theme-expansion-4/flowers/` paketlerinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%92); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 64 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Daisy** | `level-2407-flw-daisy.level.json` | 48×48 | 2304 | 5 | all | 5 | 70 | %100 | Easy |
| 2 | **Carnation** | `level-2408-flw-carnation.level.json` | 48×36 | 1728 | 6 | all | 5 | 72 | %100 | Easy |
| 3 | **Edelweiss Star of Woolly Bracts** | `level-5188-fl3-edelweiss-star-bracts.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %100 | Easy |
| 4 | **Periwinkle Pinwheels amid Leaves** | `level-5192-fl3-periwinkle-pinwheel.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %100 | Easy |
| 5 | **Creeping Rockrose with a Yellow Center** | `level-5202-fl4-creeping-rockrose-yellow-center.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %100 | Easy |
| 6 | **Clerodendrum White Flower from Red Bracts** | `level-5204-fl4-clerodendrum-white-from-red-pocket.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %100 | Easy |
| 7 | **Silk Tree Pink Stamen Brush** | `level-5205-fl4-silk-tree-pink-stamens.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %100 | Easy |
| 8 | **Snowdrop** | `level-2409-flw-snowdrop.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %96 | Easy |
| 9 | **Calla Lily** | `level-2410-flw-calla-lily.level.json` | 48×36 | 1728 | 7 | all | 5 | 66 | %96 | Easy |
| 10 | **Summer Snowflake** | `level-3706-flw-summer-snowflake.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 11 | **True Lily** | `level-3707-flw-true-lily.level.json` | 48×36 | 1728 | 11 | all | 5 | 60 | %96 | Easy |
| 12 | **Lily of the Valley** | `level-3708-flw-lily-of-the-valley.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 13 | **Freesia** | `level-3709-flw-freesia.level.json` | 48×36 | 1728 | 8 | all | 5 | 60 | %96 | Easy |
| 14 | **Crown Anemone** | `level-3710-flw-crown-anemone.level.json` | 48×36 | 1728 | 12 | all | 5 | 59 | %96 | Easy |
| 15 | **Cosmos Flower** | `level-3711-flw-cosmos-flower.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 16 | **Gerbera** | `level-3712-flw-gerbera.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 17 | **Camellia** | `level-3713-flw-camellia.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 18 | **Zinnia** | `level-3714-flw-zinnia.level.json` | 48×36 | 1728 | 11 | all | 5 | 61 | %96 | Easy |
| 19 | **Fuchsia** | `level-3715-flw-fuchsia.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 20 | **Marsh Mallow Flower** | `level-5176-flw-marsh-mallow-flower.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 21 | **Artichoke Flower** | `level-5177-flw-artichoke-flower.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %96 | Easy |
| 22 | **Almond Blossom Branch** | `level-5178-flw-almond-blossom-branch.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 23 | **Himalayan Blue Poppy** | `level-5179-flw-himalayan-blue-poppy.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 24 | **Hoya Flower Sphere** | `level-5180-flw-hoya-flower-sphere.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 25 | **Firebush Flower Cluster** | `level-5181-flw-firebush-flowers.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 26 | **Primrose** | `level-5182-flw-primrose.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 27 | **King Protea** | `level-5183-flw-king-protea.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 28 | **Hydrangea Cluster** | `level-5184-flw-hydrangea-cluster.level.json` | 48×36 | 1728 | 12 | all | 5 | 63 | %96 | Easy |
| 29 | **Purple Passionflower Corona** | `level-5186-fl3-passionflower-purple-corona.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 30 | **Hanging Pink Medinilla Cluster** | `level-5187-fl3-hanging-medinilla.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %96 | Easy |
| 31 | **Blue Echinops Globe** | `level-5189-fl3-echinops-globe.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 32 | **Star Jasmine Five-Petal Spiral** | `level-5190-fl3-star-jasmine-petal-spiral.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 33 | **Pomegranate Flower in Profile** | `level-5191-fl3-pomegranate-flower-profile.level.json` | 48×36 | 1728 | 11 | all | 5 | 62 | %96 | Easy |
| 34 | **Checkered Fritillaria Bell** | `level-5194-fl3-fritillaria-checkered-bell.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 35 | **Viburnum Outer Floret Ring** | `level-5195-fl3-viburnum-outer-florets.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %96 | Easy |
| 36 | **Tigridia with Three Broad Purple Petals** | `level-5196-fl4-tigridia-three-purple-petals.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 37 | **Blue Borage with Dark Anthers** | `level-5198-fl4-blue-borage-dark-anthers.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 38 | **Pink Zephyranthes with Fine Stripes** | `level-5199-fl4-pink-zephyranthes-stripes.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 39 | **Sweet Pea with a Broad Flag Petal** | `level-5200-fl4-sweet-pea-flag-petal.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 40 | **Four Petals of a Clarkia** | `level-5201-fl4-four-petaled-clarkia.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %96 | Easy |
| 41 | **Witch Hazel Ribbon Petals** | `level-5203-fl4-witch-hazel-ribbon-petals.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %96 | Easy |
| 42 | **Poppy** | `level-2411-flw-poppy.level.json` | 48×48 | 2304 | 5 | all | 5 | 62 | %92 | Easy |
| 43 | **Lavender** | `level-2412-flw-lavender.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %92 | Easy |
| 44 | **Sensitive Plant Flower** | `level-5185-flw-sensitive-plant-flower.level.json` | 48×36 | 1728 | 11 | all | 5 | 58 | %92 | Easy |
| 45 | **Callistemon Bottlebrush Flowers** | `level-5193-fl3-callistemon-bottlebrush.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %92 | Easy |
| 46 | **White Trillium Over Dark Leaves** | `level-5197-fl4-white-petaled-trillium.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %92 | Easy |
| 47 | **Daffodil** | `level-2413-flw-daffodil.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %88 | Medium |
| 48 | **Peony** | `level-2414-flw-peony.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %88 | Medium |
| 49 | **Magnolia** | `level-2415-flw-magnolia.level.json` | 48×36 | 1728 | 6 | all | 5 | 71 | %83 | Medium |
| 50 | **Bluebell** | `level-2416-flw-bluebell.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %79 | Medium |
| 51 | **Morning Glory** | `level-2417-flw-morning-glory.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %75 | Medium |
| 52 | **Water Lily** | `level-2418-flw-water-lily.level.json` | 48×48 | 2304 | 7 | all | 5 | 73 | %71 | Medium |
| 53 | **Iris** | `level-2419-flw-iris.level.json` | 48×48 | 2304 | 7 | all | 5 | 77 | %67 | Medium |
| 54 | **Marigold** | `level-2420-flw-marigold.level.json` | 48×36 | 1728 | 7 | all | 5 | 74 | %67 | Medium |
| 55 | **Dandelion** | `level-2421-flw-dandelion.level.json` | 48×36 | 1728 | 7 | all | 5 | 67 | %62 | Hard |
| 56 | **Lilac** | `level-2422-flw-lilac.level.json` | 48×48 | 2304 | 7 | sides | 5 | 66 | %58 | Hard |
| 57 | **Bird of Paradise** | `level-2423-flw-bird-of-paradise.level.json` | 48×36 | 1728 | 7 | all | 5 | 60 | %58 | Hard |
| 58 | **Forget-Me-Not** | `level-2424-flw-forget-me-not.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %54 | Hard |
| 59 | **Pansy** | `level-2425-flw-pansy.level.json` | 48×48 | 2304 | 8 | all | 5 | 76 | %50 | Hard |
| 60 | **Foxglove** | `level-2426-flw-foxglove.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 67 | %50 | Hard |
| 61 | **Dahlia** | `level-2427-flw-dahlia.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %46 | Hard |
| 62 | **Crocus** | `level-2428-flw-crocus.level.json` | 48×48 | 2304 | 9 | all | 5 | 66 | %42 | Expert |
| 63 | **Lupin** | `level-2429-flw-lupin.level.json` | 48×48 | 2304 | 9 | all | 5 | 75 | %38 | Expert |
| 64 | **Orchid** | `level-2430-flw-orchid.level.json` | 48×48 | 2304 | 9 | all | 5 | 70 | %33 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Clubmoss, Horsetail Plant, Bird's Nest Fern, Duckweed Islands,
  String of Pearls, Red Japanese Maple, Dwarf Fan Palm, Cork Oak Bark, Resurrection Plant Rosette, Tillandsia Air
  Plant, Zebra Calathea Striped Leaves, Stone-Pair Lithops Leaves, Bald Cypress Knees above Water, Mangrove Arching
  Stilt Roots, Segmented Holiday Cactus, Velvety Marimo Spheres, Watermelon Begonia Striped Leaves, Purple Oxalis with
  Three Leaflets, Shingling Dischidia on a Wall, Welwitschia Two Curling Leaves, Kalanchoe with Leaf-Edge Plantlets,
  Silver Dichondra Rolled Leaf Rims, Sundew Tentacle Droplets, Upright Cedar Cone, Rounded Juvenile Blue Eucalyptus
  Leaves, Carob Pods and Compound Leaves, Elephant Ear Leaf with Radial Veins, Fittonia with Red Leaf Veins, Basket
  Staghorn Fern Forked Fronds, Wollemi Pine Flat Leaf Rows), `LevelsToBeAdded/`'daki
  `active-theme-expansion-2/plants/`, `active-theme-expansion-3/plants/` ve `active-theme-expansion-4/plants/`
  paketlerinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi
  (kazanma oranları %100–%92); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 64
  bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Monstera** | `level-2431-plt-monstera.level.json` | 48×36 | 1728 | 5 | all | 5 | 70 | %100 | Easy |
| 2 | **Aloe Vera** | `level-2432-plt-aloe-vera.level.json` | 48×36 | 1728 | 5 | all | 5 | 68 | %100 | Easy |
| 3 | **Redwood** | `level-3717-plt-redwood.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %100 | Easy |
| 4 | **Coffee Tree** | `level-3721-plt-coffee-tree.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %100 | Easy |
| 5 | **Dracaena** | `level-3722-plt-dracaena.level.json` | 48×36 | 1728 | 7 | all | 5 | 71 | %100 | Easy |
| 6 | **Cork Oak Bark** | `level-5213-plt-cork-oak-bark.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %100 | Easy |
| 7 | **Kalanchoe with Leaf-Edge Plantlets** | `level-5226-pt4-kalanchoe-leaf-plantlets.level.json` | 48×36 | 1728 | 6 | all | 5 | 72 | %100 | Easy |
| 8 | **Wollemi Pine Flat Leaf Rows** | `level-5235-pt4-wollemi-two-flat-leaf-rows.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %100 | Easy |
| 9 | **Bamboo** | `level-2433-plt-bamboo.level.json` | 48×36 | 1728 | 5 | all | 5 | 70 | %96 | Easy |
| 10 | **Ginkgo** | `level-3716-plt-ginkgo.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %96 | Easy |
| 11 | **Rubber Plant** | `level-3718-plt-rubber-plant.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 12 | **Prickly Pear Cactus** | `level-3719-plt-prickly-pear-cactus.level.json` | 48×36 | 1728 | 11 | all | 5 | 61 | %96 | Easy |
| 13 | **Mint** | `level-3723-plt-mint.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %96 | Easy |
| 14 | **Rhubarb** | `level-3724-plt-rhubarb.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %96 | Easy |
| 15 | **Sweet Potato Vine** | `level-3725-plt-sweet-potato-vine.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %96 | Easy |
| 16 | **Clubmoss** | `level-5206-plt-clubmoss.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 17 | **Horsetail Plant** | `level-5207-plt-horsetail.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 18 | **Bird's Nest Fern** | `level-5208-plt-birds-nest-fern.level.json` | 48×36 | 1728 | 9 | all | 5 | 60 | %96 | Easy |
| 19 | **Duckweed Islands** | `level-5209-plt-duckweed-islands.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 20 | **String of Pearls** | `level-5210-plt-string-of-pearls.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 21 | **Red Japanese Maple** | `level-5211-plt-red-japanese-maple.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 22 | **Dwarf Fan Palm** | `level-5212-plt-dwarf-fan-palm.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 23 | **Resurrection Plant Rosette** | `level-5214-plt-resurrection-plant-rosette.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %96 | Easy |
| 24 | **Tillandsia Air Plant** | `level-5215-plt-tillandsia-air-plant.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 25 | **Zebra Calathea Striped Leaves** | `level-5216-pt3-zebra-calathea.level.json` | 48×36 | 1728 | 11 | all | 5 | 60 | %96 | Easy |
| 26 | **Stone-Pair Lithops Leaves** | `level-5217-pt3-lithops-stone-pair.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 27 | **Bald Cypress Knees above Water** | `level-5218-pt3-bald-cypress-knees.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 28 | **Mangrove Arching Stilt Roots** | `level-5219-pt3-mangrove-arched-roots.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %96 | Easy |
| 29 | **Segmented Holiday Cactus** | `level-5220-pt3-segmented-holiday-cactus.level.json` | 48×36 | 1728 | 11 | all | 5 | 62 | %96 | Easy |
| 30 | **Velvety Marimo Spheres** | `level-5221-pt3-marimo-moss-balls.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 31 | **Purple Oxalis with Three Leaflets** | `level-5223-pt3-purple-oxalis.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %96 | Easy |
| 32 | **Shingling Dischidia on a Wall** | `level-5224-pt3-shingling-dischidia.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 33 | **Welwitschia Two Curling Leaves** | `level-5225-pt3-welwitschia-two-leaves.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 34 | **Silver Dichondra Rolled Leaf Rims** | `level-5227-pt4-silver-dichondra-rolled-leaves.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 35 | **Sundew Tentacle Droplets** | `level-5228-pt4-sundew-tentacle-droplets.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %96 | Easy |
| 36 | **Upright Cedar Cone** | `level-5229-pt4-upright-cedar-cone.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %96 | Easy |
| 37 | **Rounded Juvenile Blue Eucalyptus Leaves** | `level-5230-pt4-juvenile-blue-eucalyptus.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 38 | **Carob Pods and Compound Leaves** | `level-5231-pt4-carob-pods-and-leaflets.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %96 | Easy |
| 39 | **Elephant Ear Leaf with Radial Veins** | `level-5232-pt4-elephant-ear-radial-veins.level.json` | 48×36 | 1728 | 5 | all | 5 | 63 | %96 | Easy |
| 40 | **Fittonia with Red Leaf Veins** | `level-5233-pt4-red-veined-fittonia.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %96 | Easy |
| 41 | **Basket Staghorn Fern Forked Fronds** | `level-5234-pt4-staghorn-fern-basket.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 42 | **Fern** | `level-2434-plt-fern.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %92 | Easy |
| 43 | **Pilea** | `level-3720-plt-pilea.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %92 | Easy |
| 44 | **Watermelon Begonia Striped Leaves** | `level-5222-pt3-watermelon-begonia.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %92 | Easy |
| 45 | **Tumbleweed** | `level-2435-plt-tumbleweed.level.json` | 48×48 | 2304 | 5 | all | 5 | 63 | %88 | Medium |
| 46 | **Cotton Plant** | `level-2436-plt-cotton-plant.level.json` | 48×48 | 2304 | 5 | all | 5 | 71 | %88 | Medium |
| 47 | **Wheat** | `level-2437-plt-wheat.level.json` | 48×36 | 1728 | 5 | all | 5 | 59 | %83 | Medium |
| 48 | **Pitcher Plant** | `level-2438-plt-pitcher-plant.level.json` | 48×36 | 1728 | 5 | all | 5 | 65 | %83 | Medium |
| 49 | **Oak Tree** | `level-2439-plt-oak-tree.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %79 | Medium |
| 50 | **Snake Plant** | `level-2440-plt-snake-plant.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %75 | Medium |
| 51 | **Weeping Willow** | `level-2441-plt-weeping-willow.level.json` | 48×36 | 1728 | 6 | all | 5 | 74 | %71 | Medium |
| 52 | **Succulent** | `level-2442-plt-succulent.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %71 | Medium |
| 53 | **Basil** | `level-2443-plt-basil.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %67 | Medium |
| 54 | **Ivy** | `level-2444-plt-ivy.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %67 | Medium |
| 55 | **Jade Plant** | `level-2445-plt-jade-plant.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %62 | Hard |
| 56 | **Moss** | `level-2446-plt-moss.level.json` | 48×48 | 2304 | 7 | sides | 5 | 65 | %58 | Hard |
| 57 | **Baobab** | `level-2447-plt-baobab.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %58 | Hard |
| 58 | **Papyrus** | `level-2448-plt-papyrus.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %54 | Hard |
| 59 | **Cattail** | `level-2449-plt-cattail.level.json` | 48×48 | 2304 | 7 | sides | 5 | 68 | %50 | Hard |
| 60 | **Rosemary** | `level-2450-plt-rosemary.level.json` | 48×36 | 1728 | 7 | all | 5 | 59 | %50 | Hard |
| 61 | **Bonsai** | `level-2451-plt-bonsai.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %46 | Hard |
| 62 | **Spider Plant** | `level-2452-plt-spider-plant.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %42 | Expert |
| 63 | **Venus Flytrap** | `level-2453-plt-venus-flytrap.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %38 | Expert |
| 64 | **Kelp** | `level-2454-plt-kelp.level.json` | 48×48 | 2304 | 9 | all | 5 | 72 | %33 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Ship-in-a-Bottle Keepsake, Embroidered Pocket Mirror,
  Self-Opening Celebration Card, Clear-Drawer Chocolate Tablet Set, Hand-Painted Ceramic Tile Gift, Ribbon-Tied
  Handmade Notebook, Knitted Bookmark Card, Seedling Gift Tube, Framed Concert Ticket Keepsake, Layered Scented Candle
  Set, Bent Wire Name Ornament, Metal Leaf Bookend Gift, Fountain Pen and Ink Gift Box, Miniature Go Stone Pouch,
  Embroidered Hot Water Bottle Cover, Stained-Glass Window Gift, Tulip Ceramic Soap Dish Set, Sliding Wooden Portrait
  Gift, Handmade Cassette Mixtape Gift, Framed Pressed Leaf Gift Set, Two-Sided Mini Table Flag, Three-Lid Keepsake
  Box, Magnetic Birthday Letter Blocks, Turn-Lens Family Photo Box, Porcelain Compass Route Tray, Tile Pattern Candle
  Snuffer Set, Needle Case with Colored Thread, Five-Finger Shadow Puppet Card, Moon-Stitch Sleep Mask Gift, Carved
  Two-Piece Stone Phone Stand), `LevelsToBeAdded/`'daki `active-theme-expansion-2/gifts/`,
  `active-theme-expansion-3/gifts/` ve `active-theme-expansion-4/gifts/` paketlerinden; dosyaları raftakilerden
  sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%54); eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 64 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Gift Box** | `level-2455-gft-gift-box.level.json` | 48×48 | 2304 | 5 | all | 5 | 71 | %100 | Easy |
| 2 | **Letter and Wax Seal** | `level-3727-gft-sealed-letter.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %100 | Easy |
| 3 | **Two-Tone Folding Box** | `level-3735-gft-two-tone-folding-box.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %100 | Easy |
| 4 | **Clear-Drawer Chocolate Tablet Set** | `level-5239-gft-clear-drawer-chocolate-set.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %100 | Easy |
| 5 | **Metal Leaf Bookend Gift** | `level-5247-gi3-metal-leaf-bookend.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %100 | Easy |
| 6 | **Miniature Go Stone Pouch** | `level-5249-gi3-miniature-go-pouch.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %100 | Easy |
| 7 | **Three-Lid Keepsake Box** | `level-5257-gi4-three-lid-keepsake-box.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %100 | Easy |
| 8 | **Carved Two-Piece Stone Phone Stand** | `level-5265-gi4-carved-stone-phone-stand.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %100 | Easy |
| 9 | **Ribbon Bow** | `level-2456-gft-ribbon-bow.level.json` | 48×48 | 2304 | 5 | all | 5 | 72 | %96 | Easy |
| 10 | **Gift Tag** | `level-2457-gft-gift-tag.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %96 | Easy |
| 11 | **Medal Presentation Box** | `level-3726-gft-medal-presentation-box.level.json` | 48×36 | 1728 | 11 | all | 5 | 61 | %96 | Easy |
| 12 | **Compartment Tea Box** | `level-3728-gft-compartment-tea-box.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %96 | Easy |
| 13 | **Wooden Toy Gift Box** | `level-3729-gft-wooden-toy-box-gift.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 14 | **Seashell Pouch** | `level-3730-gft-seashell-pouch.level.json` | 48×36 | 1728 | 7 | all | 5 | 73 | %96 | Easy |
| 15 | **Embroidered Pouch** | `level-3731-gft-embroidered-pouch.level.json` | 48×36 | 1728 | 8 | all | 5 | 58 | %96 | Easy |
| 16 | **Group Photo Album** | `level-3732-gft-group-photo-album.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 17 | **Ceramic Gift Mug** | `level-3733-gft-ceramic-gift-mug.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 18 | **Jigsaw Gift Package** | `level-3734-gft-jigsaw-gift-package.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 19 | **Ship-in-a-Bottle Keepsake** | `level-5236-gft-bottled-keepsake-ship.level.json` | 48×36 | 1728 | 11 | all | 5 | 61 | %96 | Easy |
| 20 | **Embroidered Pocket Mirror** | `level-5237-gft-embroidered-pocket-mirror.level.json` | 48×36 | 1728 | 15 | all | 5 | 75 | %96 | Easy |
| 21 | **Self-Opening Celebration Card** | `level-5238-gft-self-opening-celebration-card.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 22 | **Hand-Painted Ceramic Tile Gift** | `level-5240-gft-hand-painted-ceramic-tile.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 23 | **Ribbon-Tied Handmade Notebook** | `level-5241-gft-ribbon-handmade-notebook.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %96 | Easy |
| 24 | **Knitted Bookmark Card** | `level-5242-gft-knitted-bookmark-card.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %96 | Easy |
| 25 | **Seedling Gift Tube** | `level-5243-gft-seedling-gift-tube.level.json` | 48×36 | 1728 | 12 | all | 5 | 62 | %96 | Easy |
| 26 | **Layered Scented Candle Set** | `level-5245-gft-layered-scented-candles.level.json` | 48×36 | 1728 | 13 | all | 5 | 77 | %96 | Easy |
| 27 | **Bent Wire Name Ornament** | `level-5246-gi3-wire-name-ornament.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %96 | Easy |
| 28 | **Fountain Pen and Ink Gift Box** | `level-5248-gi3-fountain-pen-ink-box.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 29 | **Embroidered Hot Water Bottle Cover** | `level-5250-gi3-embroidered-hot-water-cover.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 30 | **Tulip Ceramic Soap Dish Set** | `level-5252-gi3-tulip-ceramic-soap-dish.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 31 | **Sliding Wooden Portrait Gift** | `level-5253-gi3-two-sided-portrait-gift.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 32 | **Handmade Cassette Mixtape Gift** | `level-5254-gi3-cassette-mixtape-gift.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 33 | **Framed Pressed Leaf Gift Set** | `level-5255-gi3-pressed-leaf-frame-set.level.json` | 48×36 | 1728 | 11 | all | 5 | 59 | %96 | Easy |
| 34 | **Two-Sided Mini Table Flag** | `level-5256-gi4-two-sided-table-flag.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %96 | Easy |
| 35 | **Magnetic Birthday Letter Blocks** | `level-5258-gi4-magnetic-birthday-letter-blocks.level.json` | 48×36 | 1728 | 13 | all | 5 | 66 | %96 | Easy |
| 36 | **Tile Pattern Candle Snuffer Set** | `level-5261-gi4-tile-pattern-candle-snuffer.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %96 | Easy |
| 37 | **Needle Case with Colored Thread** | `level-5262-gi4-needle-case-colored-thread.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 38 | **Five-Finger Shadow Puppet Card** | `level-5263-gi4-five-finger-shadow-card.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %96 | Easy |
| 39 | **Moon-Stitch Sleep Mask Gift** | `level-5264-gi4-moon-stitch-sleep-mask.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 40 | **Gift Card** | `level-2458-gft-gift-card.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %92 | Easy |
| 41 | **Stained-Glass Window Gift** | `level-5251-gi3-stained-glass-window-gift.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %92 | Easy |
| 42 | **Porcelain Compass Route Tray** | `level-5260-gi4-porcelain-compass-route-tray.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %92 | Easy |
| 43 | **Greeting Card** | `level-2459-gft-greeting-card.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %88 | Medium |
| 44 | **Locket** | `level-2460-gft-locket.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %88 | Medium |
| 45 | **Turn-Lens Family Photo Box** | `level-5259-gi4-turn-lens-family-photo-box.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %88 | Medium |
| 46 | **Gift Bag** | `level-2461-gft-gift-bag.level.json` | 48×48 | 2304 | 7 | all | 5 | 76 | %83 | Medium |
| 47 | **Keychain** | `level-2462-gft-keychain.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %79 | Medium |
| 48 | **Ring Box** | `level-2463-gft-ring-box.level.json` | 48×48 | 2304 | 7 | all | 5 | 68 | %79 | Medium |
| 49 | **Piggy Bank** | `level-2464-gft-piggy-bank.level.json` | 48×48 | 2304 | 7 | all | 5 | 65 | %75 | Medium |
| 50 | **Christmas Cracker** | `level-2465-gft-christmas-cracker.level.json` | 48×48 | 2304 | 7 | all | 5 | 74 | %75 | Medium |
| 51 | **Mittens** | `level-2466-gft-mittens.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %71 | Medium |
| 52 | **Perfume** | `level-2467-gft-perfume.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %67 | Medium |
| 53 | **Music Box** | `level-2468-gft-music-box.level.json` | 48×48 | 2304 | 7 | all | 5 | 68 | %67 | Medium |
| 54 | **Advent Calendar** | `level-2469-gft-advent-calendar.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %62 | Hard |
| 55 | **Party Hat** | `level-2470-gft-party-hat.level.json` | 48×48 | 2304 | 8 | all | 5 | 65 | %58 | Hard |
| 56 | **Photo Frame** | `level-2471-gft-photo-frame.level.json` | 48×48 | 2304 | 8 | all | 5 | 64 | %58 | Hard |
| 57 | **Wrapping Paper** | `level-2472-gft-wrapping-paper.level.json` | 48×48 | 2304 | 8 | sides | 5 | 69 | %54 | Hard |
| 58 | **Framed Concert Ticket Keepsake** | `level-5244-gft-framed-concert-ticket.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %54 | Hard |
| 59 | **Jewelry Box** | `level-2473-gft-jewelry-box.level.json` | 48×48 | 2304 | 8 | all | 5 | 62 | %50 | Hard |
| 60 | **Chocolate Box** | `level-2474-gft-chocolate-box.level.json` | 48×48 | 2304 | 8 | all | 5 | 75 | %50 | Hard |
| 61 | **Snow Globe** | `level-2475-gft-snow-globe.level.json` | 48×48 | 2304 | 8 | all | 5 | 66 | %46 | Hard |
| 62 | **Gift Basket** | `level-2476-gft-gift-basket.level.json` | 48×48 | 2304 | 8 | sides | 5 | 73 | %42 | Expert |
| 63 | **Pinata** | `level-2477-gft-pinata.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %38 | Expert |
| 64 | **Matryoshka** | `level-2478-gft-matryoshka.level.json` | 48×48 | 2304 | 9 | all | 5 | 72 | %33 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Cone Photoreceptor, Melanocyte Branches, Antibody-Secreting
  Plasma Cell, Enterocyte Brush Border, Hepatocyte with Lipid Droplets, Cartilage Lacuna, Cardiac Cell Junction, Onion
  Epidermal Vacuole, Sieve Tube and Companion Cell, Spherical Volvox Colony, Branching Motor Nerve Terminals,
  Star-Lobed Micrasterias Desmid, Rod Photoreceptor Outer Segment, Stellate Leaf Trichome, Taste Bud Cell Cluster,
  Branching Astrocyte, Developing Multinucleated Myotube, Two Cell Types in a Pancreatic Islet, Hair Follicle Outer
  Root Sheath, Elongated Endothelial Lining, Interlocking Podocyte Foot Processes, Ameloblast Layer Facing Enamel,
  Megakaryocyte and Platelet Fragments, Raised Pollen Exine around Pores, Chromoplast Clusters in Carrot Tissue,
  Ringed Starch Grain in an Amyloplast, Thick-Walled Bamboo Fibers, Hydathode and Leaf-Tip Droplet, Collar Cell of a
  Sea Sponge, Squid Chromatophore Pigment Sac), `LevelsToBeAdded/`'daki `active-theme-expansion-2/cells/`,
  `active-theme-expansion-3/cells/` ve `active-theme-expansion-4/cells/` paketlerinden; dosyaları raftakilerden
  sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %96–%67); eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 64 bölüm.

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
| 12 | **Cone Photoreceptor** | `level-5266-cell-cone-photoreceptor.level.json` | 48×36 | 1728 | 12 | all | 5 | 63 | %96 | Easy |
| 13 | **Melanocyte Branches** | `level-5267-cell-melanocyte-branches.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 14 | **Enterocyte Brush Border** | `level-5269-cell-enterocyte-brush-border.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 15 | **Hepatocyte with Lipid Droplets** | `level-5270-cell-hepatocyte-lipid-droplets.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 16 | **Cardiac Cell Junction** | `level-5272-cell-cardiac-cell-junction.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 17 | **Sieve Tube and Companion Cell** | `level-5274-cell-sieve-tube-companion.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 18 | **Spherical Volvox Colony** | `level-5275-cell-volvox-colony.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 19 | **Branching Motor Nerve Terminals** | `level-5276-ce3-motor-axon-terminal.level.json` | 48×36 | 1728 | 12 | all | 5 | 63 | %96 | Easy |
| 20 | **Star-Lobed Micrasterias Desmid** | `level-5277-ce3-micrasterias-desmid.level.json` | 48×36 | 1728 | 7 | all | 5 | 58 | %96 | Easy |
| 21 | **Rod Photoreceptor Outer Segment** | `level-5278-ce3-rod-photoreceptor.level.json` | 48×36 | 1728 | 14 | all | 5 | 73 | %96 | Easy |
| 22 | **Stellate Leaf Trichome** | `level-5279-ce3-stellate-leaf-trichome.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %96 | Easy |
| 23 | **Developing Multinucleated Myotube** | `level-5282-ce3-multinucleated-myotube.level.json` | 48×36 | 1728 | 10 | all | 5 | 59 | %96 | Easy |
| 24 | **Hair Follicle Outer Root Sheath** | `level-5284-ce3-outer-root-sheath.level.json` | 48×36 | 1728 | 12 | all | 5 | 62 | %96 | Easy |
| 25 | **Elongated Endothelial Lining** | `level-5285-ce3-endothelial-lining.level.json` | 48×36 | 1728 | 12 | all | 5 | 64 | %96 | Easy |
| 26 | **Interlocking Podocyte Foot Processes** | `level-5286-ce4-interlocking-podocyte-feet.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 27 | **Ameloblast Layer Facing Enamel** | `level-5287-ce4-enamel-facing-ameloblasts.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 28 | **Megakaryocyte and Platelet Fragments** | `level-5288-ce4-megakaryocyte-platelets.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %96 | Easy |
| 29 | **Chromoplast Clusters in Carrot Tissue** | `level-5290-ce4-carrot-chromoplast-clusters.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %96 | Easy |
| 30 | **Thick-Walled Bamboo Fibers** | `level-5292-ce4-bamboo-thick-wall-fibers.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %96 | Easy |
| 31 | **Hydathode and Leaf-Tip Droplet** | `level-5293-ce4-leaf-hydathode-droplet.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %96 | Easy |
| 32 | **Squid Chromatophore Pigment Sac** | `level-5295-ce4-squid-chromatophore-sac.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 33 | **Mitochondrion** | `level-2972-cell-mitochondrion.level.json` | 48×48 | 2304 | 4 | all | 5 | 64 | %92 | Easy |
| 34 | **Osteoclast** | `level-3742-cell-osteoclast.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %92 | Easy |
| 35 | **Septate Fungal Hyphae** | `level-3745-cell-septate-fungal-hyphae.level.json` | 48×36 | 1728 | 7 | all | 5 | 66 | %92 | Easy |
| 36 | **Taste Bud Cell Cluster** | `level-5280-ce3-taste-bud-cells.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %92 | Easy |
| 37 | **Two Cell Types in a Pancreatic Islet** | `level-5283-ce3-pancreatic-islet.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %92 | Easy |
| 38 | **Raised Pollen Exine around Pores** | `level-5289-ce4-raised-pollen-exine.level.json` | 48×36 | 1728 | 13 | all | 6 | 68 | %92 | Easy |
| 39 | **Ringed Starch Grain in an Amyloplast** | `level-5291-ce4-ringed-amyloplast-grain.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %92 | Easy |
| 40 | **Collar Cell of a Sea Sponge** | `level-5294-ce4-sponge-collar-cell.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %92 | Easy |
| 41 | **Cell Division** | `level-2973-cell-cell-division.level.json` | 48×48 | 2304 | 4 | all | 5 | 67 | %88 | Medium |
| 42 | **Bone Cell** | `level-2974-cell-bone-cell.level.json` | 48×48 | 2304 | 4 | all | 5 | 67 | %88 | Medium |
| 43 | **Antibody-Secreting Plasma Cell** | `level-5268-cell-plasma-cell.level.json` | 48×36 | 1728 | 13 | all | 5 | 67 | %88 | Medium |
| 44 | **Branching Astrocyte** | `level-5281-ce3-branching-astrocyte.level.json` | 48×36 | 1728 | 12 | all | 5 | 75 | %88 | Medium |
| 45 | **Diatom** | `level-2975-cell-diatom.level.json` | 48×48 | 2304 | 4 | all | 5 | 68 | %83 | Medium |
| 46 | **Onion Epidermal Vacuole** | `level-5273-cell-onion-epidermis-vacuole.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %83 | Medium |
| 47 | **Bacterium** | `level-2976-cell-bacterium.level.json` | 48×48 | 2304 | 5 | all | 5 | 72 | %79 | Medium |
| 48 | **Ciliated Cell** | `level-2977-cell-ciliated-cell.level.json` | 48×48 | 2304 | 5 | all | 5 | 72 | %79 | Medium |
| 49 | **Chloroplast** | `level-2978-cell-chloroplast.level.json` | 48×48 | 2304 | 5 | all | 5 | 72 | %75 | Medium |
| 50 | **Animal Cell** | `level-2979-cell-animal-cell.level.json` | 48×48 | 2304 | 6 | all | 5 | 62 | %71 | Medium |
| 51 | **Egg Cell** | `level-2980-cell-egg-cell.level.json` | 48×36 | 1728 | 6 | all | 5 | 55 | %71 | Medium |
| 52 | **Yeast Cell** | `level-2981-cell-yeast-cell.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %67 | Medium |
| 53 | **Neuron** | `level-2982-cell-neuron.level.json` | 48×48 | 2304 | 5 | all | 5 | 66 | %67 | Medium |
| 54 | **Cartilage Lacuna** | `level-5271-cell-cartilage-lacuna.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %67 | Medium |
| 55 | **Skin Cells** | `level-2983-cell-skin-cells.level.json` | 48×48 | 2304 | 5 | all | 5 | 69 | %62 | Hard |
| 56 | **Guard Cells** | `level-2984-cell-guard-cells.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %62 | Hard |
| 57 | **Platelets** | `level-2985-cell-platelets.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %58 | Hard |
| 58 | **Euglena** | `level-2986-cell-euglena.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %54 | Hard |
| 59 | **Amoeba** | `level-2987-cell-amoeba.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %50 | Hard |
| 60 | **Plant Cell** | `level-2988-cell-plant-cell.level.json` | 48×48 | 2304 | 7 | all | 5 | 71 | %46 | Hard |
| 61 | **Root Hair Cell** | `level-2989-cell-root-hair-cell.level.json` | 48×48 | 2304 | 6 | all | 5 | 75 | %46 | Hard |
| 62 | **White Blood Cell** | `level-2990-cell-white-blood-cell.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %42 | Expert |
| 63 | **Paramecium** | `level-2991-cell-paramecium.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %38 | Expert |
| 64 | **Stem Cell** | `level-2992-cell-stem-cell.level.json` | 48×36 | 1728 | 5 | all | 5 | 64 | %33 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Lacrimal Gland and Duct, Aortic Arch, Front View of the Coronary
  Vessels, Middle Ear Ossicles, Foot Arch and Plantar Fascia, Carpal Tunnel, Gum and Periodontium Section, Fingernail
  Bed, Hip Joint Cross-Section, Shoulder Rotator Cuff, Double Pleural Line and Pleural Space, Foveal Pit in the
  Macula, Kidney Cortex and Medulla, Splenic Capsule and Pulp, Trachea C-Shaped Cartilage Rings, Paired Frontal
  Sinuses, Epiglottis Closing Over the Airway, Two Intercostal Muscle Layers, Pyloric Ring at the Stomach Outlet,
  Esophageal Hiatus in the Diaphragm, Suspensory Fibers of the Eye Lens, Three Branches at the Porta Hepatis,
  Interatrial Septum Cross-Section, Butterfly Gray Matter of the Spinal Cord, Achilles Tendon at the Heel Bone, Villi
  Along an Intestinal Fold, Honeycomb Mastoid Air Cells, Semilunar Valves in a Vein, Acromioclavicular Joint, Thin
  Layers at the Front of the Cornea), `LevelsToBeAdded/`'daki `active-theme-expansion-2/organs/`,
  `active-theme-expansion-3/organs/` ve `active-theme-expansion-4/organs/` paketlerinden; dosyaları raftakilerden
  sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %96–%62); eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 64 bölüm.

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
| 14 | **Lacrimal Gland and Duct** | `level-5296-organ-lacrimal-gland-duct.level.json` | 48×36 | 1728 | 15 | all | 5 | 70 | %96 | Easy |
| 15 | **Aortic Arch** | `level-5297-organ-aortic-arch.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %96 | Easy |
| 16 | **Front View of the Coronary Vessels** | `level-5298-organ-coronary-vessels-front.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 17 | **Middle Ear Ossicles** | `level-5299-organ-auditory-ossicles.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 18 | **Foot Arch and Plantar Fascia** | `level-5300-organ-foot-arch-plantar-fascia.level.json` | 48×36 | 1728 | 12 | all | 5 | 61 | %96 | Easy |
| 19 | **Carpal Tunnel** | `level-5301-organ-carpal-tunnel.level.json` | 48×36 | 1728 | 13 | all | 5 | 71 | %96 | Easy |
| 20 | **Gum and Periodontium Section** | `level-5302-organ-tooth-periodontium.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %96 | Easy |
| 21 | **Fingernail Bed** | `level-5303-organ-nail-bed.level.json` | 48×36 | 1728 | 12 | all | 5 | 74 | %96 | Easy |
| 22 | **Shoulder Rotator Cuff** | `level-5305-organ-rotator-cuff.level.json` | 48×36 | 1728 | 13 | all | 5 | 71 | %96 | Easy |
| 23 | **Foveal Pit in the Macula** | `level-5307-or3-foveal-pit.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %96 | Easy |
| 24 | **Kidney Cortex and Medulla** | `level-5308-or3-renal-cortex-medulla.level.json` | 48×36 | 1728 | 10 | all | 5 | 59 | %96 | Easy |
| 25 | **Splenic Capsule and Pulp** | `level-5309-or3-splenic-pulp.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 26 | **Trachea C-Shaped Cartilage Rings** | `level-5310-or3-tracheal-c-rings.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 27 | **Epiglottis Closing Over the Airway** | `level-5312-or3-closing-epiglottis.level.json` | 48×36 | 1728 | 12 | all | 5 | 74 | %96 | Easy |
| 28 | **Two Intercostal Muscle Layers** | `level-5313-or3-intercostal-muscle-layers.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 29 | **Pyloric Ring at the Stomach Outlet** | `level-5314-or3-pyloric-ring.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 30 | **Suspensory Fibers of the Eye Lens** | `level-5316-or4-lens-suspensory-fibers.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 31 | **Three Branches at the Porta Hepatis** | `level-5317-or4-porta-hepatis-branches.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 32 | **Interatrial Septum Cross-Section** | `level-5318-or4-atrial-septum-section.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 33 | **Achilles Tendon at the Heel Bone** | `level-5320-or4-achilles-heel-attachment.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 34 | **Villi Along an Intestinal Fold** | `level-5321-or4-intestinal-villi-silhouettes.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 35 | **Honeycomb Mastoid Air Cells** | `level-5322-or4-mastoid-air-cells.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 36 | **Semilunar Valves in a Vein** | `level-5323-or4-venous-semilunar-valves.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %96 | Easy |
| 37 | **Acromioclavicular Joint** | `level-5324-or4-acromioclavicular-joint.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 38 | **Thin Layers at the Front of the Cornea** | `level-5325-or4-cornea-layer-section.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 39 | **Small Intestine** | `level-2997-organ-small-intestine.level.json` | 48×36 | 1728 | 4 | all | 5 | 61 | %92 | Easy |
| 40 | **Skin** | `level-2998-organ-skin.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %92 | Easy |
| 41 | **Paired Frontal Sinuses** | `level-5311-or3-paired-frontal-sinuses.level.json` | 48×36 | 1728 | 13 | all | 5 | 68 | %92 | Easy |
| 42 | **Esophageal Hiatus in the Diaphragm** | `level-5315-or3-diaphragmatic-esophageal-hiatus.level.json` | 48×36 | 1728 | 13 | all | 5 | 68 | %92 | Easy |
| 43 | **Butterfly Gray Matter of the Spinal Cord** | `level-5319-or4-spinal-grey-matter-butterfly.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %92 | Easy |
| 44 | **Large Intestine** | `level-2999-organ-large-intestine.level.json` | 48×36 | 1728 | 4 | all | 5 | 66 | %88 | Medium |
| 45 | **Gallbladder** | `level-3000-organ-gallbladder.level.json` | 48×36 | 1728 | 4 | all | 5 | 53 | %88 | Medium |
| 46 | **Parathyroid Glands** | `level-3751-organ-parathyroid-glands.level.json` | 48×36 | 1728 | 11 | all | 5 | 75 | %88 | Medium |
| 47 | **Double Pleural Line and Pleural Space** | `level-5306-or3-pleural-double-line.level.json` | 48×36 | 1728 | 11 | all | 5 | 63 | %88 | Medium |
| 48 | **Bladder** | `level-3001-organ-bladder.level.json` | 48×36 | 1728 | 4 | all | 5 | 60 | %83 | Medium |
| 49 | **Inner Ear** | `level-3002-organ-inner-ear.level.json` | 48×48 | 2304 | 4 | all | 5 | 71 | %79 | Medium |
| 50 | **Appendix** | `level-3003-organ-appendix.level.json` | 48×36 | 1728 | 4 | all | 5 | 69 | %75 | Medium |
| 51 | **Spinal Cord** | `level-3004-organ-spinal-cord.level.json` | 48×36 | 1728 | 4 | all | 5 | 69 | %71 | Medium |
| 52 | **Lungs and Windpipe** | `level-3005-organ-lungs.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %71 | Medium |
| 53 | **Kidneys** | `level-3006-organ-kidneys.level.json` | 48×36 | 1728 | 5 | all | 5 | 70 | %67 | Medium |
| 54 | **Spleen** | `level-3007-organ-spleen.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %62 | Hard |
| 55 | **Biceps** | `level-3008-organ-biceps.level.json` | 48×48 | 2304 | 5 | all | 5 | 61 | %62 | Hard |
| 56 | **Hip Joint Cross-Section** | `level-5304-organ-hip-joint-section.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %62 | Hard |
| 57 | **Thyroid** | `level-3009-organ-thyroid.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %58 | Hard |
| 58 | **Diaphragm** | `level-3010-organ-diaphragm.level.json` | 48×36 | 1728 | 5 | all | 5 | 66 | %54 | Hard |
| 59 | **Voice Box** | `level-3011-organ-voice-box.level.json` | 48×48 | 2304 | 5 | all | 5 | 71 | %54 | Hard |
| 60 | **Liver** | `level-3012-organ-liver.level.json` | 48×48 | 2304 | 6 | all | 5 | 75 | %50 | Hard |
| 61 | **Pancreas** | `level-3013-organ-pancreas.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %46 | Hard |
| 62 | **Molar** | `level-3014-organ-molar.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 65 | %46 | Hard |
| 63 | **Human Eye** | `level-3015-organ-eye.level.json` | 48×48 | 2304 | 6 | all | 5 | 75 | %42 | Expert |
| 64 | **Tonsils** | `level-3016-organ-tonsils.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %33 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Medicine Drawer Cart, Color Triage Wayfinding Board, Bedside
  Call Button, Surgical Cap Cabinet, Infant Length Measuring Board, Portable Ventilator, Gait Therapy Parallel Bars,
  Maternity Bassinet Cart, Specimen Drop-Off Window, Hospital Garden Therapy Path, Stretcher Elevator, Tilting
  Magnetic Rehab Board, Height-Sorted Crutch Rack, Daylight Ceiling Panel, Pediatric Bead Play Wall, Fold-Out Over-Bed
  Meal Table, Ceiling-Rail Patient Lift Sling, Roll-In Shower, Handwashing Pictogram Wall, Prosthetic Fitting
  Platform, Accordion-Base Exam Table, Bedside Pitcher and Cup Stand, Two-Height Reception Counter, Companion Chair
  Unfolding into a Daybed, Pediatric Mural Corridor, Transparent Teaching Joint Models Box, Adjustable Wrist Orthosis
  Model, Transfer Platform Height Indicator, Touchless Hallway Bin, Visitor Meeting Corner), `LevelsToBeAdded/`'daki
  `active-theme-expansion-2/hospital/`, `active-theme-expansion-3/hospital/` ve `active-theme-expansion-4/hospital/`
  paketlerinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi
  (kazanma oranları %100–%67); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 64
  bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Wheelchair** | `level-3017-hosp-wheelchair.level.json` | 48×48 | 2304 | 4 | all | 5 | 71 | %100 | Easy |
| 2 | **Hospital Gown** | `level-3018-hosp-hospital-gown.level.json` | 48×36 | 1728 | 4 | all | 5 | 68 | %100 | Easy |
| 3 | **Adjustable Examination Chair** | `level-3762-hosp-adjustable-exam-chair.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %100 | Easy |
| 4 | **Fold-Out Over-Bed Meal Table** | `level-5341-hs3-fold-out-meal-table.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %100 | Easy |
| 5 | **Roll-In Shower** | `level-5343-hs3-roll-in-shower.level.json` | 48×36 | 1728 | 8 | all | 5 | 74 | %100 | Easy |
| 6 | **Pediatric Mural Corridor** | `level-5350-hp4-pediatric-mural-corridor.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %100 | Easy |
| 7 | **Medical Gloves** | `level-3019-hosp-medical-gloves.level.json` | 48×48 | 2304 | 4 | all | 5 | 75 | %96 | Easy |
| 8 | **Eye Chart** | `level-3020-hosp-eye-chart.level.json` | 48×48 | 2304 | 4 | all | 5 | 69 | %96 | Easy |
| 9 | **Ultrasound Cart** | `level-3757-hosp-ultrasound-cart.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 10 | **Rolling Privacy Screen** | `level-3758-hosp-rolling-privacy-screen.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %96 | Easy |
| 11 | **Suture Tray** | `level-3759-hosp-suture-tray.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 12 | **Digital Platform Scale** | `level-3761-hosp-digital-scale-platform.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 13 | **CT Scanner Ring** | `level-3763-hosp-ct-scanner-ring.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 14 | **Infant Length Measuring Board** | `level-5330-hosp-infant-length-board.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 15 | **Portable Ventilator** | `level-5331-hosp-portable-ventilator.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 16 | **Gait Therapy Parallel Bars** | `level-5332-hosp-gait-therapy-parallel-bars.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %96 | Easy |
| 17 | **Maternity Bassinet Cart** | `level-5333-hosp-maternity-bassinet-cart.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 18 | **Hospital Garden Therapy Path** | `level-5335-hosp-hospital-garden-therapy-path.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 19 | **Stretcher Elevator** | `level-5336-hs3-stretcher-elevator.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 20 | **Tilting Magnetic Rehab Board** | `level-5337-hs3-bedside-rehab-board.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 21 | **Height-Sorted Crutch Rack** | `level-5338-hs3-height-sorted-crutches.level.json` | 48×36 | 1728 | 8 | all | 5 | 60 | %96 | Easy |
| 22 | **Daylight Ceiling Panel** | `level-5339-hs3-daylight-ceiling-panel.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %96 | Easy |
| 23 | **Pediatric Bead Play Wall** | `level-5340-hs3-bead-play-wall.level.json` | 48×36 | 1728 | 13 | all | 5 | 65 | %96 | Easy |
| 24 | **Prosthetic Fitting Platform** | `level-5345-hs3-prosthetic-fitting-platform.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %96 | Easy |
| 25 | **Accordion-Base Exam Table** | `level-5346-hp4-accordion-exam-table.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %96 | Easy |
| 26 | **Bedside Pitcher and Cup Stand** | `level-5347-hp4-pitcher-and-cup-stand.level.json` | 48×36 | 1728 | 7 | all | 5 | 60 | %96 | Easy |
| 27 | **Companion Chair Unfolding into a Daybed** | `level-5349-hp4-companion-chair-daybed.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 28 | **Transparent Teaching Joint Models Box** | `level-5351-hp4-joint-models-display-box.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 29 | **Adjustable Wrist Orthosis Model** | `level-5352-hp4-adjustable-wrist-orthosis-model.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 30 | **Transfer Platform Height Indicator** | `level-5353-hp4-transfer-platform-height-indicator.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %96 | Easy |
| 31 | **Touchless Hallway Bin** | `level-5354-hp4-touchless-hallway-bin.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 32 | **Visitor Meeting Corner** | `level-5355-hp4-visitor-meeting-corner.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 33 | **Walking Frame** | `level-3021-hosp-walking-frame.level.json` | 48×48 | 2304 | 4 | all | 5 | 63 | %92 | Easy |
| 34 | **Sterile Transport Case** | `level-3764-hosp-sterile-transport-case.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %92 | Easy |
| 35 | **Color Triage Wayfinding Board** | `level-5327-hosp-color-triage-wayfinding.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %92 | Easy |
| 36 | **Surgical Cap Cabinet** | `level-5329-hosp-scrub-cap-cabinet.level.json` | 48×36 | 1728 | 15 | all | 5 | 67 | %92 | Easy |
| 37 | **Ceiling-Rail Patient Lift Sling** | `level-5342-hs3-ceiling-patient-lift.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %92 | Easy |
| 38 | **Handwashing Pictogram Wall** | `level-5344-hs3-handwashing-wall.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %92 | Easy |
| 39 | **Two-Height Reception Counter** | `level-5348-hp4-two-height-reception-desk.level.json` | 48×36 | 1728 | 8 | all | 6 | 72 | %92 | Easy |
| 40 | **Helipad** | `level-3022-hosp-helipad.level.json` | 48×36 | 1728 | 4 | all | 5 | 56 | %88 | Medium |
| 41 | **Audiometry Booth** | `level-3760-hosp-audiometry-booth.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %88 | Medium |
| 42 | **Bedside Call Button** | `level-5328-hosp-bedside-call-button.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %88 | Medium |
| 43 | **First Aid Kit** | `level-3023-hosp-first-aid-kit.level.json` | 48×48 | 2304 | 5 | all | 5 | 70 | %83 | Medium |
| 44 | **Pulse Oximeter** | `level-3756-hosp-pulse-oximeter.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %83 | Medium |
| 45 | **Medicine Bottle** | `level-3024-hosp-medicine-bottle.level.json` | 48×36 | 1728 | 5 | all | 5 | 64 | %79 | Medium |
| 46 | **Surgical Mask** | `level-3025-hosp-surgical-mask.level.json` | 48×48 | 2304 | 5 | all | 5 | 74 | %79 | Medium |
| 47 | **Isolation Room Observation Window** | `level-3765-hosp-isolation-room-observation-window.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %79 | Medium |
| 48 | **Operating Lamp** | `level-3026-hosp-operating-lamp.level.json` | 48×36 | 1728 | 5 | all | 5 | 68 | %75 | Medium |
| 49 | **Medicine Drawer Cart** | `level-5326-hosp-medicine-drawer-cart.level.json` | 48×36 | 1728 | 13 | all | 5 | 70 | %75 | Medium |
| 50 | **Blood Bag** | `level-3027-hosp-blood-bag.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %71 | Medium |
| 51 | **Reflex Hammer** | `level-3028-hosp-reflex-hammer.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %71 | Medium |
| 52 | **Blood Pressure Cuff** | `level-3029-hosp-blood-pressure-cuff.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %67 | Medium |
| 53 | **Specimen Drop-Off Window** | `level-5334-hosp-specimen-dropoff-window.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %67 | Medium |
| 54 | **Hospital Bed** | `level-3030-hosp-hospital-bed.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %62 | Hard |
| 55 | **Stretcher** | `level-3031-hosp-stretcher.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %62 | Hard |
| 56 | **Drip Stand** | `level-3032-hosp-drip-stand.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %58 | Hard |
| 57 | **Heart Monitor** | `level-3033-hosp-heart-monitor.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %54 | Hard |
| 58 | **Scalpel** | `level-3034-hosp-scalpel.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %54 | Hard |
| 59 | **Plaster Cast** | `level-3035-hosp-plaster-cast.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %50 | Hard |
| 60 | **Arm Sling** | `level-3036-hosp-arm-sling.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %46 | Hard |
| 61 | **Oxygen Tank** | `level-3037-hosp-oxygen-tank.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %46 | Hard |
| 62 | **Defibrillator** | `level-3038-hosp-defibrillator.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %42 | Expert |
| 63 | **Baby Incubator** | `level-3039-hosp-baby-incubator.level.json` | 48×48 | 2304 | 6 | all | 5 | 74 | %38 | Expert |
| 64 | **MRI Scanner** | `level-3040-hosp-mri-scanner.level.json` | 48×48 | 2304 | 6 | all | 5 | 58 | %33 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Clear Place-Value Blocks, Paper Punch Filing Corner, Rotating
  Earth Globe, Classroom Door Name Strip, Paper Fraction Strips, Science Class Circuit Board, Read-Aloud Sound Cards,
  Art Class Drying Rack, Class Group Duty Board, Garden Plant Journal Stand, Chalk Dust Trough Cross Section, Sliding
  Colored Reading Ruler, Embossed Plaque Rubbings, Three-Filter Shadow Screen, Fountain-Pen Ink Chromatography,
  Rolling Paper Theatre Script, Magnetic Map Puzzle Board, Tabletop Pulley Demonstration, Hanging Gym Mat Rack,
  Punctuation Tokens Between Word Cards, Tilted Prism Light Path, Folding Classroom Discussion Table, Two-Color
  Attendance Magnets, Coding Class Forward-and-Turn Path, Stacked Transparent Soil Profile, Magnetic Sentence-Part
  Strip, Paper Strip Wind Gauge, Water Level Demonstration Bottle, Accessible School Stairwell Map, Adjustable
  Wide-Grip Art Brush), `LevelsToBeAdded/`'daki `active-theme-expansion-2/school/`, `active-theme-expansion-3/school/`
  ve `active-theme-expansion-4/school/` paketlerinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%67); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 64 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Ruler** | `level-3041-school-ruler.level.json` | 48×48 | 2304 | 4 | all | 5 | 68 | %100 | Easy |
| 2 | **Paper and Scissors Stand** | `level-3771-school-paper-and-scissors-stand.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %100 | Easy |
| 3 | **Three-Filter Shadow Screen** | `level-5369-sh3-color-filter-shadow-screen.level.json` | 48×36 | 1728 | 10 | all | 5 | 75 | %100 | Easy |
| 4 | **Paper Strip Wind Gauge** | `level-5382-sh4-paper-strip-wind-gauge.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %100 | Easy |
| 5 | **Protractor** | `level-3042-school-protractor.level.json` | 48×48 | 2304 | 4 | all | 5 | 70 | %96 | Easy |
| 6 | **Set Square** | `level-3043-school-set-square.level.json` | 48×48 | 2304 | 4 | all | 5 | 68 | %96 | Easy |
| 7 | **Bead Abacus** | `level-3766-school-bead-abacus.level.json` | 48×36 | 1728 | 9 | all | 5 | 60 | %96 | Easy |
| 8 | **Chalk Box** | `level-3767-school-chalk-box.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 9 | **Rotating Letter Wheel** | `level-3768-school-rotating-letter-wheel.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %96 | Easy |
| 10 | **Half-Open Classroom Blinds** | `level-3769-school-half-open-classroom-blinds.level.json` | 48×36 | 1728 | 10 | all | 5 | 75 | %96 | Easy |
| 11 | **Classroom Reading Rug** | `level-3772-school-classroom-reading-rug.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 12 | **Felt Board Shapes** | `level-3773-school-felt-board-shapes.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 13 | **Music Classroom Note Board** | `level-3775-school-music-class-note-board.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 14 | **Clear Place-Value Blocks** | `level-5356-school-clear-place-value-blocks.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 15 | **Paper Punch Filing Corner** | `level-5357-school-paper-punch-filing-corner.level.json` | 48×36 | 1728 | 11 | all | 5 | 60 | %96 | Easy |
| 16 | **Rotating Earth Globe** | `level-5358-school-rotating-earth-globe.level.json` | 48×36 | 1728 | 10 | all | 5 | 76 | %96 | Easy |
| 17 | **Classroom Door Name Strip** | `level-5359-school-classroom-door-name-strip.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 18 | **Science Class Circuit Board** | `level-5361-school-science-class-circuit-board.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 19 | **Read-Aloud Sound Cards** | `level-5362-school-read-aloud-sound-cards.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 20 | **Art Class Drying Rack** | `level-5363-school-art-class-drying-rack.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 21 | **Garden Plant Journal Stand** | `level-5365-school-garden-plant-journal-stand.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %96 | Easy |
| 22 | **Chalk Dust Trough Cross Section** | `level-5366-sh3-chalk-dust-trough.level.json` | 48×36 | 1728 | 8 | all | 5 | 75 | %96 | Easy |
| 23 | **Sliding Colored Reading Ruler** | `level-5367-sh3-sliding-reading-ruler.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 24 | **Embossed Plaque Rubbings** | `level-5368-sh3-embossed-plaque-rubbings.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 25 | **Fountain-Pen Ink Chromatography** | `level-5370-sh3-paper-ink-chromatography.level.json` | 48×36 | 1728 | 14 | all | 5 | 66 | %96 | Easy |
| 26 | **Magnetic Map Puzzle Board** | `level-5372-sh3-magnetic-map-puzzle.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 27 | **Tabletop Pulley Demonstration** | `level-5373-sh3-tabletop-pulley.level.json` | 48×36 | 1728 | 13 | all | 5 | 60 | %96 | Easy |
| 28 | **Punctuation Tokens Between Word Cards** | `level-5375-sh3-punctuation-tokens.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 29 | **Tilted Prism Light Path** | `level-5376-sh4-angled-prism-light-path.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 30 | **Folding Classroom Discussion Table** | `level-5377-sh4-folding-discussion-table.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 31 | **Two-Color Attendance Magnets** | `level-5378-sh4-semicircle-attendance-magnets.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %96 | Easy |
| 32 | **Coding Class Forward-and-Turn Path** | `level-5379-sh4-coding-turn-tile-path.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 33 | **Stacked Transparent Soil Profile** | `level-5380-sh4-stacked-soil-profile-containers.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %96 | Easy |
| 34 | **Magnetic Sentence-Part Strip** | `level-5381-sh4-magnetic-sentence-strip.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 35 | **Water Level Demonstration Bottle** | `level-5383-sh4-pierced-water-pressure-bottle.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 36 | **Accessible School Stairwell Map** | `level-5384-sh4-accessible-school-floor-map.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %96 | Easy |
| 37 | **Adjustable Wide-Grip Art Brush** | `level-5385-sh4-wide-grip-adjustable-brush.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 38 | **Glue Stick** | `level-3044-school-glue-stick.level.json` | 48×48 | 2304 | 4 | all | 5 | 69 | %92 | Easy |
| 39 | **Class Calendar Pockets** | `level-3770-school-class-calendar-pockets.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %92 | Easy |
| 40 | **Rolling Paper Theatre Script** | `level-5371-sh3-scroll-paper-theatre.level.json` | 48×36 | 1728 | 12 | all | 5 | 63 | %92 | Easy |
| 41 | **Hanging Gym Mat Rack** | `level-5374-sh3-gym-mat-rack.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %92 | Easy |
| 42 | **Gold Star** | `level-3045-school-gold-star.level.json` | 48×48 | 2304 | 4 | all | 5 | 66 | %88 | Medium |
| 43 | **Chalkboard** | `level-3046-school-chalkboard.level.json` | 48×48 | 2304 | 5 | all | 5 | 61 | %88 | Medium |
| 44 | **School Bell** | `level-3047-school-school-bell.level.json` | 48×48 | 2304 | 5 | all | 5 | 75 | %83 | Medium |
| 45 | **Eraser** | `level-3048-school-eraser.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %79 | Medium |
| 46 | **Lunch Box** | `level-3049-school-lunch-box.level.json` | 48×48 | 2304 | 5 | all | 5 | 63 | %79 | Medium |
| 47 | **Water Bottle** | `level-3050-school-water-bottle.level.json` | 48×48 | 2304 | 5 | all | 5 | 74 | %75 | Medium |
| 48 | **Paper Fraction Strips** | `level-5360-school-paper-fraction-strips.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %75 | Medium |
| 49 | **Ring Binder** | `level-3051-school-ring-binder.level.json` | 48×48 | 2304 | 5 | all | 5 | 62 | %71 | Medium |
| 50 | **Stapler** | `level-3052-school-stapler.level.json` | 48×48 | 2304 | 5 | all | 5 | 61 | %71 | Medium |
| 51 | **Hopscotch** | `level-3053-school-hopscotch.level.json` | 48×48 | 2304 | 5 | all | 5 | 74 | %67 | Medium |
| 52 | **Audio Attendance Chart** | `level-3774-school-audio-attendance-chart.level.json` | 48×36 | 1728 | 12 | all | 5 | 65 | %67 | Medium |
| 53 | **Class Group Duty Board** | `level-5364-school-class-group-duty-board.level.json` | 48×36 | 1728 | 13 | all | 5 | 66 | %67 | Medium |
| 54 | **Beaker** | `level-3054-school-beaker.level.json` | 48×48 | 2304 | 5 | all | 5 | 69 | %62 | Hard |
| 55 | **School Desk** | `level-3055-school-school-desk.level.json` | 48×48 | 2304 | 6 | all | 5 | 60 | %62 | Hard |
| 56 | **Pencil Case** | `level-3056-school-pencil-case.level.json` | 48×48 | 2304 | 6 | all | 5 | 73 | %58 | Hard |
| 57 | **Pencil Sharpener** | `level-3057-school-pencil-sharpener.level.json` | 48×36 | 1728 | 6 | all | 5 | 61 | %54 | Hard |
| 58 | **Locker** | `level-3058-school-locker.level.json` | 48×36 | 1728 | 6 | all | 5 | 72 | %54 | Hard |
| 59 | **Exercise Book** | `level-3059-school-exercise-book.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %50 | Hard |
| 60 | **Paint Palette** | `level-3060-school-paint-palette.level.json` | 48×48 | 2304 | 6 | all | 5 | 75 | %46 | Hard |
| 61 | **Easel** | `level-3061-school-easel.level.json` | 48×48 | 2304 | 6 | all | 5 | 75 | %46 | Hard |
| 62 | **Bookcase** | `level-3062-school-bookcase.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %42 | Expert |
| 63 | **Report Card** | `level-3063-school-report-card.level.json` | 48×48 | 2304 | 6 | all | 5 | 73 | %38 | Expert |
| 64 | **Flagpole** | `level-3064-school-flagpole.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %33 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Thesis Defense Table, Plant Specimen Drying Press, Campus Radio
  Booth, Lab Cabinet Booking Screen, Architecture Studio Section Model, Student Project Fair Booth, Campus Shuttle
  Stop, Registration Week Queue Kiosk, Exchange Program Notice Table, Graduation Procession Route Sign, Fold-Away
  Lecture Seat Tablet, Archaeology Finds Bag Grid, Miniature Engineering Wind Tunnel, Filming Room Directional Tape,
  Anechoic Wedge Chamber, Design School Material Sample Fan, Communal Campus Kitchen Island, Stage Lighting Rail
  Model, Measured Study Garden Plot, Color-Coded Elective Timetable, Modular Campus Library Seating, Three-Panel
  Campus Poster Table, Wall of Rolled Campus Plans, Sliding Slope Geology Model, Right-Angle Rock Sample Case,
  Acoustic Diffuser Sample Shapes, Portable Terrace Teaching Board Lock, Campus Clubs Notice Prism, Accessible Lecture
  Hall Side Route, Virtual Studio Camera Booth Section), `LevelsToBeAdded/`'daki
  `active-theme-expansion-2/university/`, `active-theme-expansion-3/university/` ve
  `active-theme-expansion-4/university/` paketlerinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%79); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 64 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Thesis** | `level-3065-uni-thesis.level.json` | 48×48 | 2304 | 4 | all | 5 | 69 | %100 | Easy |
| 2 | **Graduation Gown** | `level-3066-uni-graduation-gown.level.json` | 48×36 | 1728 | 5 | all | 5 | 71 | %100 | Easy |
| 3 | **Filming Room Directional Tape** | `level-5399-un3-filming-room-floor-tape.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %100 | Easy |
| 4 | **Three-Panel Campus Poster Table** | `level-5407-un4-three-panel-square-poster-table.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %100 | Easy |
| 5 | **Right-Angle Rock Sample Case** | `level-5410-un4-rock-sample-teaching-case.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %100 | Easy |
| 6 | **Laurel Wreath** | `level-3067-uni-laurel-wreath.level.json` | 48×36 | 1728 | 4 | all | 5 | 63 | %96 | Easy |
| 7 | **Diploma** | `level-3068-uni-diploma.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %96 | Easy |
| 8 | **Specimen Transport Cart** | `level-3776-uni-specimen-transport-cart.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 9 | **Seminar Seating Plan** | `level-3777-uni-seminar-seating-plan.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 10 | **Campus Direction Board** | `level-3778-uni-campus-direction-board.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 11 | **Student Society Poster** | `level-3780-uni-student-society-poster.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 12 | **Greenhouse Data Panel** | `level-3781-uni-greenhouse-data-panel.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 13 | **Workshop Laser Table** | `level-3782-uni-workshop-laser-table.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %96 | Easy |
| 14 | **Campus Rainwater Plan** | `level-3783-uni-campus-rainwater-plan.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 15 | **Campus Exhibition Corridor** | `level-3785-uni-campus-exhibition-corridor.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 16 | **Plant Specimen Drying Press** | `level-5387-uni-plant-specimen-press.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 17 | **Campus Radio Booth** | `level-5388-uni-campus-radio-booth.level.json` | 48×36 | 1728 | 13 | all | 5 | 66 | %96 | Easy |
| 18 | **Architecture Studio Section Model** | `level-5390-uni-architecture-studio-section-model.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 19 | **Campus Shuttle Stop** | `level-5392-uni-campus-shuttle-stop.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 20 | **Exchange Program Notice Table** | `level-5394-uni-exchange-program-notice-table.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 21 | **Fold-Away Lecture Seat Tablet** | `level-5396-un3-fold-away-lecture-tablet.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 22 | **Archaeology Finds Bag Grid** | `level-5397-un3-archaeology-bag-grid.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %96 | Easy |
| 23 | **Miniature Engineering Wind Tunnel** | `level-5398-un3-miniature-wind-tunnel.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 24 | **Anechoic Wedge Chamber** | `level-5400-un3-anechoic-wedge-chamber.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %96 | Easy |
| 25 | **Design School Material Sample Fan** | `level-5401-un3-material-sample-fan.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 26 | **Communal Campus Kitchen Island** | `level-5402-un3-communal-kitchen-island.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %96 | Easy |
| 27 | **Stage Lighting Rail Model** | `level-5403-un3-stage-lighting-rail-model.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %96 | Easy |
| 28 | **Measured Study Garden Plot** | `level-5404-un3-measured-garden-plot.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 29 | **Color-Coded Elective Timetable** | `level-5405-un3-elective-timetable.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 30 | **Wall of Rolled Campus Plans** | `level-5408-un4-rolled-plans-wall-tubes.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %96 | Easy |
| 31 | **Sliding Slope Geology Model** | `level-5409-un4-geology-sliding-slope-model.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 32 | **Acoustic Diffuser Sample Shapes** | `level-5411-un4-acoustic-diffuser-samples.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 33 | **Portable Terrace Teaching Board Lock** | `level-5412-un4-portable-board-terrace-lock.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 34 | **Campus Clubs Notice Prism** | `level-5413-un4-campus-club-notice-prism.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %96 | Easy |
| 35 | **Accessible Lecture Hall Side Route** | `level-5414-un4-accessible-lecture-side-route.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 36 | **Virtual Studio Camera Booth Section** | `level-5415-un4-virtual-studio-camera-booth.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 37 | **Lecture Hall** | `level-3069-uni-lecture-hall.level.json` | 48×48 | 2304 | 5 | all | 5 | 62 | %92 | Easy |
| 38 | **Geology Field Bag** | `level-3784-uni-geology-field-bag.level.json` | 48×36 | 1728 | 13 | all | 5 | 65 | %92 | Easy |
| 39 | **Student Project Fair Booth** | `level-5391-uni-student-project-fair-booth.level.json` | 48×36 | 1728 | 14 | all | 5 | 73 | %92 | Easy |
| 40 | **Registration Week Queue Kiosk** | `level-5393-uni-registration-queue-kiosk.level.json` | 48×36 | 1728 | 11 | all | 5 | 60 | %92 | Easy |
| 41 | **Erlenmeyer Flask** | `level-3070-uni-erlenmeyer-flask.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %88 | Medium |
| 42 | **Bike Rack** | `level-3071-uni-bike-rack.level.json` | 48×48 | 2304 | 5 | all | 5 | 57 | %88 | Medium |
| 43 | **Modular Campus Library Seating** | `level-5406-un4-modular-campus-library-seating.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %88 | Medium |
| 44 | **University Crest** | `level-3072-uni-university-crest.level.json` | 48×48 | 2304 | 5 | all | 5 | 66 | %83 | Medium |
| 45 | **Thesis Defense Table** | `level-5386-uni-thesis-defense-table.level.json` | 48×36 | 1728 | 12 | all | 5 | 63 | %83 | Medium |
| 46 | **Campus Gate** | `level-3073-uni-campus-gate.level.json` | 48×48 | 2304 | 6 | all | 5 | 74 | %79 | Medium |
| 47 | **Lab Cabinet Booking Screen** | `level-5389-uni-lab-cabinet-booking-screen.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %79 | Medium |
| 48 | **Graduation Procession Route Sign** | `level-5395-uni-graduation-procession-route-sign.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %79 | Medium |
| 49 | **College Pennant** | `level-3074-uni-college-pennant.level.json` | 48×36 | 1728 | 5 | all | 5 | 69 | %75 | Medium |
| 50 | **Pipette** | `level-3075-uni-pipette.level.json` | 48×36 | 1728 | 6 | all | 5 | 62 | %75 | Medium |
| 51 | **Lanyard** | `level-3076-uni-lanyard.level.json` | 48×36 | 1728 | 5 | all | 5 | 63 | %71 | Medium |
| 52 | **Lectern** | `level-3077-uni-lectern.level.json` | 48×36 | 1728 | 6 | all | 5 | 60 | %71 | Medium |
| 53 | **Dormitory** | `level-3078-uni-dormitory.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %67 | Medium |
| 54 | **Bunsen Burner** | `level-3079-uni-bunsen-burner.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %67 | Medium |
| 55 | **Student ID Card** | `level-3080-uni-student-id-card.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %62 | Hard |
| 56 | **Molecule Model** | `level-3081-uni-molecule-model.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %58 | Hard |
| 57 | **Projector Screen** | `level-3082-uni-projector-screen.level.json` | 48×36 | 1728 | 6 | all | 5 | 62 | %54 | Hard |
| 58 | **Desk Lamp** | `level-3083-uni-desk-lamp.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 71 | %54 | Hard |
| 59 | **Scientific Calculator** | `level-3084-uni-scientific-calculator.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %50 | Hard |
| 60 | **Whiteboard** | `level-3085-uni-whiteboard.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %46 | Hard |
| 61 | **Campus Map** | `level-3086-uni-campus-map.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %46 | Hard |
| 62 | **Periodic Table** | `level-3087-uni-periodic-table.level.json` | 48×48 | 2304 | 6 | all | 5 | 63 | %38 | Expert |
| 63 | **Noticeboard** | `level-3088-uni-noticeboard.level.json` | 48×48 | 2304 | 6 | all | 5 | 61 | %33 | Expert |
| 64 | **Observatory Dome Console** | `level-3779-uni-observatory-dome-console.level.json` | 48×36 | 1728 | 10 | all | 5 | 59 | %8 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Bottle Capping Table, Sheet-Metal Press Brake, Tube-Squeeze
  Filling Head, Clear-Sheet Thickness Gauge, Wire Spool Winding Line, Rotary Drying Drum, Belt Sanding Station,
  Honeycomb Cardboard Expander, Box Palletizing Gripper, PCB Pick-and-Place Head, Open Glass Bulb Blow Mold,
  Centrifugal Pipe Casting, Stepped Wire Drawing Dies, Paper Pulp Felt and Roller Line, Tire Tread Vulcanizing Mold,
  Electrostatic Powder Coating Booth, Magnetic Flake Conveyor Separator, Rotary Dust Extraction Arm, Air-Float Glass
  Rotation Table, Textile Stenter Chain Frame, Textile Color Printing Drums, Media Finishing Drum Cutaway, Paired
  Veneer Glue Rollers, Bottle Inspection Light Ring, Ceramic Tile Spacing Gripper, Hanging Pasta Drying Cabinet, Parts
  Rack over Plating Bath, Laser-Cut Sheet Sorting Tray, Bucket Belt Grain Elevator, Three Rollers over Layered Sheet),
  `LevelsToBeAdded/`'daki `active-theme-expansion-2/factory/`, `active-theme-expansion-3/factory/` ve
  `active-theme-expansion-4/factory/` paketlerinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%50); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 64 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Conveyor Belt** | `level-3089-fac-conveyor-belt.level.json` | 48×36 | 1728 | 5 | all | 5 | 69 | %100 | Easy |
| 2 | **Belt Sanding Station** | `level-5422-fac-belt-sanding-station.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %100 | Easy |
| 3 | **Three Rollers over Layered Sheet** | `level-5445-fa4-three-rolling-mill-rollers.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %100 | Easy |
| 4 | **Pallet Jack** | `level-3090-fac-pallet-jack.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %96 | Easy |
| 5 | **Oil Can** | `level-3091-fac-oil-can.level.json` | 48×48 | 2304 | 5 | all | 5 | 66 | %96 | Easy |
| 6 | **Foam Cutting Bench** | `level-3786-fac-foam-cutting-bench.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 7 | **Transparent Mold Chamber** | `level-3788-fac-transparent-mold-chamber.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 8 | **Paint-Line Hangers** | `level-3789-fac-paint-line-hangers.level.json` | 48×36 | 1728 | 13 | all | 5 | 67 | %96 | Easy |
| 9 | **Stamping Die** | `level-3790-fac-stamping-die.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 10 | **Oven Roller Line** | `level-3791-fac-oven-roller-line.level.json` | 48×36 | 1728 | 9 | all | 5 | 58 | %96 | Easy |
| 11 | **Parts Counting Tray** | `level-3792-fac-parts-counting-tray.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 12 | **Stacked Sieving Machine** | `level-3793-fac-stacked-sieving-machine.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 13 | **Folding Carton Feed Line** | `level-3794-fac-folding-carton-feed-line.level.json` | 48×36 | 1728 | 13 | all | 5 | 71 | %96 | Easy |
| 14 | **Robot Inspection Cell** | `level-3795-fac-robot-inspection-cell.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 15 | **Bottle Capping Table** | `level-5416-fac-bottle-capping-table.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 16 | **Wire Spool Winding Line** | `level-5420-fac-wire-spool-line.level.json` | 48×36 | 1728 | 13 | all | 5 | 66 | %96 | Easy |
| 17 | **Box Palletizing Gripper** | `level-5424-fac-box-palletizing-gripper.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %96 | Easy |
| 18 | **Open Glass Bulb Blow Mold** | `level-5426-fa3-glass-bulb-blow-mold.level.json` | 48×36 | 1728 | 13 | all | 5 | 70 | %96 | Easy |
| 19 | **Stepped Wire Drawing Dies** | `level-5428-fa3-wire-drawing-dies.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %96 | Easy |
| 20 | **Paper Pulp Felt and Roller Line** | `level-5429-fa3-paper-felt-rollers.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 21 | **Electrostatic Powder Coating Booth** | `level-5431-fa3-electrostatic-powder-booth.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 22 | **Magnetic Flake Conveyor Separator** | `level-5432-fa3-magnetic-flake-separator.level.json` | 48×36 | 1728 | 14 | all | 5 | 63 | %96 | Easy |
| 23 | **Rotary Dust Extraction Arm** | `level-5433-fa3-rotary-dust-arm.level.json` | 48×36 | 1728 | 14 | all | 5 | 68 | %96 | Easy |
| 24 | **Air-Float Glass Rotation Table** | `level-5434-fa3-air-float-glass-table.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 25 | **Textile Stenter Chain Frame** | `level-5435-fa3-stenter-chain-frame.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 26 | **Media Finishing Drum Cutaway** | `level-5437-fa4-metal-media-finishing-drum.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %96 | Easy |
| 27 | **Paired Veneer Glue Rollers** | `level-5438-fa4-paired-veneer-glue-rollers.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 28 | **Bottle Inspection Light Ring** | `level-5439-fa4-bottle-light-ring-inspection.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %96 | Easy |
| 29 | **Ceramic Tile Spacing Gripper** | `level-5440-fa4-tile-spacing-gripper.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 30 | **Hanging Pasta Drying Cabinet** | `level-5441-fa4-hanging-pasta-dryer.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %96 | Easy |
| 31 | **Parts Rack over Plating Bath** | `level-5442-fa4-plating-bath-parts-rack.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %96 | Easy |
| 32 | **Laser-Cut Sheet Sorting Tray** | `level-5443-fa4-laser-cut-sheet-sorting-tray.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %96 | Easy |
| 33 | **Bucket Belt Grain Elevator** | `level-5444-fa4-bucket-grain-elevator.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 34 | **Cardboard Box** | `level-3092-fac-cardboard-box.level.json` | 48×48 | 2304 | 5 | all | 5 | 70 | %92 | Easy |
| 35 | **Clear-Sheet Thickness Gauge** | `level-5419-fac-clear-sheet-thickness-gauge.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %92 | Easy |
| 36 | **Rotary Drying Drum** | `level-5421-fac-rotary-drying-drum.level.json` | 48×36 | 1728 | 13 | all | 5 | 62 | %92 | Easy |
| 37 | **Honeycomb Cardboard Expander** | `level-5423-fac-honeycomb-cardboard-expander.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %92 | Easy |
| 38 | **PCB Pick-and-Place Head** | `level-5425-fac-pcb-placement-head.level.json` | 48×36 | 1728 | 12 | all | 5 | 64 | %92 | Easy |
| 39 | **Centrifugal Pipe Casting** | `level-5427-fa3-centrifugal-pipe-casting.level.json` | 48×36 | 1728 | 13 | all | 5 | 65 | %92 | Easy |
| 40 | **Tire Tread Vulcanizing Mold** | `level-5430-fa3-tire-tread-vulcanizing-mold.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %92 | Easy |
| 41 | **Textile Color Printing Drums** | `level-5436-fa4-textile-color-print-drums.level.json` | 48×36 | 1728 | 13 | all | 6 | 65 | %92 | Easy |
| 42 | **Welding Mask** | `level-3093-fac-welding-mask.level.json` | 48×48 | 2304 | 5 | all | 5 | 66 | %88 | Medium |
| 43 | **Steel Coil** | `level-3094-fac-steel-coil.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %88 | Medium |
| 44 | **Label Printing Drum** | `level-3787-fac-label-printing-drum.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %88 | Medium |
| 45 | **Ear Defenders** | `level-3095-fac-ear-defenders.level.json` | 48×48 | 2304 | 5 | all | 5 | 77 | %83 | Medium |
| 46 | **Bottling Line** | `level-3096-fac-bottling-line.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %79 | Medium |
| 47 | **Smokestack** | `level-3097-fac-smokestack.level.json` | 48×36 | 1728 | 6 | all | 5 | 62 | %79 | Medium |
| 48 | **Pulley** | `level-3098-fac-pulley.level.json` | 48×36 | 1728 | 6 | all | 5 | 62 | %75 | Medium |
| 49 | **Lathe** | `level-3099-fac-lathe.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %71 | Medium |
| 50 | **Drill Press** | `level-3100-fac-drill-press.level.json` | 48×36 | 1728 | 6 | all | 5 | 60 | %71 | Medium |
| 51 | **Sheet-Metal Press Brake** | `level-5417-fac-sheet-metal-press-brake.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %71 | Medium |
| 52 | **Anvil** | `level-3101-fac-anvil.level.json` | 48×36 | 1728 | 6 | all | 5 | 58 | %67 | Medium |
| 53 | **Cooling Tower** | `level-3102-fac-cooling-tower.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %67 | Medium |
| 54 | **Pressure Gauge** | `level-3103-fac-pressure-gauge.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %62 | Hard |
| 55 | **Control Panel** | `level-3104-fac-control-panel.level.json` | 48×36 | 1728 | 6 | all | 5 | 53 | %62 | Hard |
| 56 | **Time Clock** | `level-3105-fac-time-clock.level.json` | 48×36 | 1728 | 6 | all | 5 | 58 | %58 | Hard |
| 57 | **Overhead Crane** | `level-3106-fac-overhead-crane.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 68 | %54 | Hard |
| 58 | **Crucible** | `level-3107-fac-crucible.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 69 | %54 | Hard |
| 59 | **Storage Tank** | `level-3108-fac-storage-tank.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %50 | Hard |
| 60 | **Tube-Squeeze Filling Head** | `level-5418-fac-tube-squeeze-filling-head.level.json` | 48×36 | 1728 | 13 | all | 5 | 68 | %50 | Hard |
| 61 | **Shipping Container** | `level-3109-fac-shipping-container.level.json` | 48×48 | 2304 | 6 | all | 5 | 62 | %46 | Hard |
| 62 | **Loading Dock** | `level-3110-fac-loading-dock.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %42 | Expert |
| 63 | **Sewing Machine** | `level-3111-fac-sewing-machine.level.json` | 48×36 | 1728 | 6 | all | 5 | 61 | %38 | Expert |
| 64 | **Pipe Valve** | `level-3112-fac-pipe-valve.level.json` | 48×48 | 2304 | 6 | all | 5 | 77 | %33 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Boarding Gate Wayfinding Kiosk, Lost Baggage Service Shelf,
  Arrivals Welcome Bench, Terminal Visitor Welcome Display, Runway Approach Light Array, Apron Ground Power Cart,
  Aircraft Wing Deicing Truck, Top View of a Runway Inspection Vehicle, Terminal Bus Shelter, Baggage Container
  Loading Platform, Red and White Approach Angle Lights, Cabin Luggage Sizer at the Counter, Counterweighted Terminal
  Bag Locker, Colored Transfer Corridor Stripe, Accessible Aircraft Boarding Lift, Oversize Baggage Ski Rack, Gate
  Play Area Runway Model, Chocked Aircraft Wheel Close-up, Pushback Crew Towbar and Cones, Terminal Rainwater Parking
  Canopy, Gate Change Board with Both Codes, Domestic and International Wayfinding, Nested Loan Wheelchairs,
  Maintenance Tire and Rim Section Rack, Flatbed Baggage Cart, Aircraft Cleaning Platform with Twin Wipers, Ground Air
  Conditioning Hose, Lower Return Conveyor for Baggage Trays, Runway Visibility Sensor Heads, Quiet Departures Waiting
  Zone), `LevelsToBeAdded/`'daki `active-theme-expansion-2/airport/`, `active-theme-expansion-3/airport/` ve
  `active-theme-expansion-4/airport/` paketlerinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%88); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 64 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Marshalling Wands** | `level-3113-apt-marshalling-wands.level.json` | 48×48 | 2304 | 4 | all | 5 | 69 | %100 | Easy |
| 2 | **Runway** | `level-3114-apt-runway.level.json` | 48×36 | 1728 | 5 | all | 5 | 69 | %100 | Easy |
| 3 | **Boarding Lounge Seating** | `level-3804-apt-boarding-lounge-seating.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %100 | Easy |
| 4 | **Runway Approach Light Array** | `level-5450-apt-runway-approach-light-row.level.json` | 48×36 | 1728 | 11 | all | 5 | 76 | %100 | Easy |
| 5 | **Colored Transfer Corridor Stripe** | `level-5459-ap3-transfer-corridor-stripe.level.json` | 48×36 | 1728 | 10 | all | 5 | 77 | %100 | Easy |
| 6 | **Nested Loan Wheelchairs** | `level-5468-ap4-nested-loan-wheelchairs.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %100 | Easy |
| 7 | **Ground Air Conditioning Hose** | `level-5472-ap4-ground-air-conditioning-hose.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %100 | Easy |
| 8 | **Neck Pillow** | `level-3115-apt-neck-pillow.level.json` | 48×48 | 2304 | 4 | all | 5 | 61 | %96 | Easy |
| 9 | **Luggage Tag** | `level-3116-apt-luggage-tag.level.json` | 48×48 | 2304 | 4 | all | 5 | 67 | %96 | Easy |
| 10 | **Apron Markings** | `level-3796-apt-apron-markings.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 11 | **Baggage Sorting Carousel** | `level-3797-apt-baggage-sorting-carousel.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 12 | **Priority Access Gates** | `level-3798-apt-priority-access-gates.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 13 | **Runway Turnoff Lights** | `level-3799-apt-runway-turnoff-lights.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 14 | **Flight Map Display** | `level-3800-apt-flight-map-display.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 15 | **Terminal Moving Walkways** | `level-3802-apt-terminal-moving-walkways.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %96 | Easy |
| 16 | **Aircraft Fuel Service Truck** | `level-3803-apt-aircraft-fuel-service-truck.level.json` | 48×36 | 1728 | 11 | all | 5 | 75 | %96 | Easy |
| 17 | **Runway Observation Terrace** | `level-3805-apt-rooftop-runway-observation-terrace.level.json` | 48×36 | 1728 | 14 | all | 5 | 65 | %96 | Easy |
| 18 | **Boarding Gate Wayfinding Kiosk** | `level-5446-apt-boarding-gate-kiosk.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 19 | **Arrivals Welcome Bench** | `level-5448-apt-arrivals-welcome-bench.level.json` | 48×36 | 1728 | 13 | all | 5 | 67 | %96 | Easy |
| 20 | **Terminal Visitor Welcome Display** | `level-5449-apt-terminal-visitor-welcome-display.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 21 | **Apron Ground Power Cart** | `level-5451-apt-apron-ground-power-cart.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 22 | **Aircraft Wing Deicing Truck** | `level-5452-apt-wing-deicing-truck.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 23 | **Top View of a Runway Inspection Vehicle** | `level-5453-apt-runway-inspection-top-view.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 24 | **Terminal Bus Shelter** | `level-5454-apt-terminal-bus-shelter.level.json` | 48×36 | 1728 | 13 | all | 5 | 73 | %96 | Easy |
| 25 | **Baggage Container Loading Platform** | `level-5455-apt-baggage-container-loader.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 26 | **Red and White Approach Angle Lights** | `level-5456-ap3-approach-angle-lights.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 27 | **Cabin Luggage Sizer at the Counter** | `level-5457-ap3-cabin-luggage-sizer.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 28 | **Counterweighted Terminal Bag Locker** | `level-5458-ap3-counterweighted-locker.level.json` | 48×36 | 1728 | 15 | all | 6 | 70 | %96 | Easy |
| 29 | **Accessible Aircraft Boarding Lift** | `level-5460-ap3-access-ramp-aircraft-lift.level.json` | 48×36 | 1728 | 15 | all | 5 | 75 | %96 | Easy |
| 30 | **Oversize Baggage Ski Rack** | `level-5461-ap3-oversize-ski-rack.level.json` | 48×36 | 1728 | 13 | all | 5 | 64 | %96 | Easy |
| 31 | **Gate Play Area Runway Model** | `level-5462-ap3-gate-runway-play-model.level.json` | 48×36 | 1728 | 13 | all | 5 | 73 | %96 | Easy |
| 32 | **Chocked Aircraft Wheel Close-up** | `level-5463-ap3-chocked-aircraft-wheel.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 33 | **Pushback Crew Towbar and Cones** | `level-5464-ap3-pushback-towbar-cones.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 34 | **Terminal Rainwater Parking Canopy** | `level-5465-ap3-rainwater-parking-canopy.level.json` | 48×36 | 1728 | 14 | all | 5 | 68 | %96 | Easy |
| 35 | **Gate Change Board with Both Codes** | `level-5466-ap4-gate-change-board.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %96 | Easy |
| 36 | **Domestic and International Wayfinding** | `level-5467-ap4-domestic-international-wayfinding.level.json` | 48×36 | 1728 | 8 | all | 5 | 73 | %96 | Easy |
| 37 | **Maintenance Tire and Rim Section Rack** | `level-5469-ap4-wheel-rim-section-rack.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %96 | Easy |
| 38 | **Flatbed Baggage Cart** | `level-5470-ap4-flatbed-baggage-cart.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 39 | **Aircraft Cleaning Platform with Twin Wipers** | `level-5471-ap4-aircraft-cleaning-platform.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 40 | **Lower Return Conveyor for Baggage Trays** | `level-5473-ap4-return-tray-lower-conveyor.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 41 | **Runway Visibility Sensor Heads** | `level-5474-ap4-runway-visibility-sensor-heads.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 42 | **Quiet Departures Waiting Zone** | `level-5475-ap4-quiet-departures-waiting-zone.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %96 | Easy |
| 43 | **Boarding Pass** | `level-3117-apt-boarding-pass.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %92 | Easy |
| 44 | **Aircraft Stand Alignment Panel** | `level-3801-apt-aircraft-stand-alignment-panel.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %92 | Easy |
| 45 | **Passport** | `level-3118-apt-passport.level.json` | 48×48 | 2304 | 5 | all | 5 | 72 | %88 | Medium |
| 46 | **Lost Baggage Service Shelf** | `level-5447-apt-lost-baggage-shelf.level.json` | 48×36 | 1728 | 14 | all | 5 | 73 | %88 | Medium |
| 47 | **Radar Screen** | `level-3119-apt-radar-screen.level.json` | 48×36 | 1728 | 5 | all | 5 | 60 | %83 | Medium |
| 48 | **Boarding Stairs** | `level-3120-apt-boarding-stairs.level.json` | 48×36 | 1728 | 5 | all | 5 | 59 | %79 | Medium |
| 49 | **Airplane Window** | `level-3121-apt-airplane-window.level.json` | 48×48 | 2304 | 5 | all | 5 | 70 | %79 | Medium |
| 50 | **Departure Board** | `level-3122-apt-departure-board.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %75 | Medium |
| 51 | **Pushback Tug** | `level-3123-apt-pushback-tug.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %75 | Medium |
| 52 | **X-Ray Scanner** | `level-3124-apt-x-ray-scanner.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %71 | Medium |
| 53 | **Metal Detector** | `level-3125-apt-metal-detector.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %71 | Medium |
| 54 | **Jet Bridge** | `level-3126-apt-jet-bridge.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %67 | Medium |
| 55 | **Baggage Tractor** | `level-3127-apt-baggage-tractor.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 69 | %67 | Medium |
| 56 | **Luggage Trolley** | `level-3128-apt-luggage-trolley.level.json` | 48×48 | 2304 | 6 | all | 5 | 61 | %62 | Hard |
| 57 | **Check-in Desk** | `level-3129-apt-check-in-desk.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %54 | Hard |
| 58 | **Hangar** | `level-3130-apt-hangar.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %54 | Hard |
| 59 | **Jet Engine** | `level-3131-apt-jet-engine.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %50 | Hard |
| 60 | **Seat Belt Sign** | `level-3132-apt-seat-belt-sign.level.json` | 48×48 | 2304 | 6 | all | 5 | 77 | %46 | Hard |
| 61 | **Drinks Trolley** | `level-3133-apt-drinks-trolley.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %46 | Hard |
| 62 | **In-Flight Meal** | `level-3134-apt-inflight-meal.level.json` | 48×48 | 2304 | 6 | all | 5 | 73 | %42 | Expert |
| 63 | **Oxygen Mask** | `level-3135-apt-oxygen-mask.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %42 | Expert |
| 64 | **Life Vest** | `level-3136-apt-life-vest.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %33 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Braille Book Stand, Audiobook Loan Bag, Book Exchange Cabinet,
  Dual Newspaper Reading Wings, Rare Paper Repair Grid, Comic Box Dividers, Library Floor Direction Sign, Seat Booking
  Number Cubes, Round Storytime Stage, Quiet Study Booth, Interlibrary Loan Envelope and Coupon, Tilting Atlas Drawer,
  Sliding Shelf of Map Volumes, Desktop Video Magnifier, Low Double-Entry Book Stand, Book Check Gate Footprints,
  Brush-Lined Shelf Edge, Sealed Newspaper Archive Tubes, Ceiling Letters for Shelf Navigation, Reading Milestone
  Wall, Large-Print Books Box, Magnetic Book-Cover Route Board, Shared Library Puzzle Bench, Three Paperback Spine
  Bindings, Low Folding Archive Desk, Reading Club Bookmark Tray, Letter-and-Number Shelf Address, Pullout Sheet-Music
  Bags, Shelf Books with Language Corner Tapes, Thick and Thin Book Donation Slots), `LevelsToBeAdded/`'daki
  `active-theme-expansion-2/library/`, `active-theme-expansion-3/library/` ve `active-theme-expansion-4/library/`
  paketlerinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi
  (kazanma oranları %96–%88); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 64 bölüm.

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
| 11 | **Braille Book Stand** | `level-5476-lib-braille-book-stand.level.json` | 48×36 | 1728 | 9 | all | 5 | 57 | %96 | Easy |
| 12 | **Audiobook Loan Bag** | `level-5477-lib-audiobook-loan-bag.level.json` | 48×36 | 1728 | 12 | all | 5 | 65 | %96 | Easy |
| 13 | **Book Exchange Cabinet** | `level-5478-lib-book-exchange-cabinet.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %96 | Easy |
| 14 | **Dual Newspaper Reading Wings** | `level-5479-lib-dual-newspaper-reading-wings.level.json` | 48×36 | 1728 | 8 | all | 5 | 73 | %96 | Easy |
| 15 | **Rare Paper Repair Grid** | `level-5480-lib-rare-paper-repair-grid.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %96 | Easy |
| 16 | **Comic Box Dividers** | `level-5481-lib-comic-box-dividers.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %96 | Easy |
| 17 | **Seat Booking Number Cubes** | `level-5483-lib-seat-booking-number-cubes.level.json` | 48×36 | 1728 | 13 | all | 5 | 76 | %96 | Easy |
| 18 | **Round Storytime Stage** | `level-5484-lib-round-storytime-stage.level.json` | 48×36 | 1728 | 11 | all | 5 | 60 | %96 | Easy |
| 19 | **Interlibrary Loan Envelope and Coupon** | `level-5486-lb3-interlibrary-loan-envelope.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 20 | **Tilting Atlas Drawer** | `level-5487-lb3-tilting-atlas-drawer.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %96 | Easy |
| 21 | **Low Double-Entry Book Stand** | `level-5490-lb3-double-entry-book-stand.level.json` | 48×36 | 1728 | 12 | all | 5 | 63 | %96 | Easy |
| 22 | **Book Check Gate Footprints** | `level-5491-lb3-book-check-gate.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 23 | **Brush-Lined Shelf Edge** | `level-5492-lb3-brush-shelf-edge.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 24 | **Ceiling Letters for Shelf Navigation** | `level-5494-lb3-ceiling-shelf-letters.level.json` | 48×36 | 1728 | 13 | all | 5 | 67 | %96 | Easy |
| 25 | **Large-Print Books Box** | `level-5496-lb4-large-print-book-box.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 26 | **Magnetic Book-Cover Route Board** | `level-5497-lb4-book-cover-magnetic-route.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %96 | Easy |
| 27 | **Shared Library Puzzle Bench** | `level-5498-lb4-shared-library-puzzle-bench.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %96 | Easy |
| 28 | **Three Paperback Spine Bindings** | `level-5499-lb4-three-paperback-spine-bindings.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 29 | **Low Folding Archive Desk** | `level-5500-lb4-folding-low-archive-desk.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 30 | **Reading Club Bookmark Tray** | `level-5501-lb4-reading-club-bookmark-tray.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %96 | Easy |
| 31 | **Letter-and-Number Shelf Address** | `level-5502-lb4-letter-number-shelf-address.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 32 | **Pullout Sheet-Music Bags** | `level-5503-lb4-pullout-sheet-music-bags.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %96 | Easy |
| 33 | **Shelf Books with Language Corner Tapes** | `level-5504-lb4-language-corner-shelf-tapes.level.json` | 48×36 | 1728 | 13 | all | 5 | 72 | %96 | Easy |
| 34 | **Thick and Thin Book Donation Slots** | `level-5505-lb4-thick-thin-book-donation-slots.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 35 | **Reading Chair** | `level-3141-lib-reading-chair.level.json` | 48×48 | 2304 | 5 | all | 5 | 61 | %92 | Easy |
| 36 | **Children’s Corner Cushions** | `level-3808-lib-childrens-corner-cushions.level.json` | 48×36 | 1728 | 14 | all | 5 | 71 | %92 | Easy |
| 37 | **Shelf Aisle Wall Plan** | `level-3812-lib-shelf-aisle-wall-plan.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %92 | Easy |
| 38 | **Sliding Shelf of Map Volumes** | `level-5488-lb3-sliding-map-volumes.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %92 | Easy |
| 39 | **Desktop Video Magnifier** | `level-5489-lb3-desktop-video-magnifier.level.json` | 48×36 | 1728 | 11 | all | 5 | 53 | %92 | Easy |
| 40 | **Sealed Newspaper Archive Tubes** | `level-5493-lb3-sealed-newspaper-tubes.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %92 | Easy |
| 41 | **Reading Milestone Wall** | `level-5495-lb3-reading-goal-wall.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %92 | Easy |
| 42 | **Study Carrel** | `level-3142-lib-study-carrel.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %88 | Medium |
| 43 | **Quiet Sign** | `level-3143-lib-quiet-sign.level.json` | 48×36 | 1728 | 5 | all | 5 | 62 | %88 | Medium |
| 44 | **Bookshelf Dividers** | `level-3806-lib-bookshelf-dividers.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %88 | Medium |
| 45 | **Library Floor Direction Sign** | `level-5482-lib-library-floor-direction.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %88 | Medium |
| 46 | **Quiet Study Booth** | `level-5485-lib-quiet-study-booth.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %88 | Medium |
| 47 | **Bookworm** | `level-3144-lib-bookworm.level.json` | 48×48 | 2304 | 5 | all | 5 | 70 | %83 | Medium |
| 48 | **Bean Bag** | `level-3145-lib-bean-bag.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %79 | Medium |
| 49 | **Card Catalog** | `level-3146-lib-card-catalog.level.json` | 48×36 | 1728 | 5 | all | 5 | 58 | %79 | Medium |
| 50 | **Bookshelf** | `level-3147-lib-bookshelf.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %75 | Medium |
| 51 | **Bookends** | `level-3148-lib-bookends.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %71 | Medium |
| 52 | **Book Drop** | `level-3149-lib-book-drop.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %71 | Medium |
| 53 | **Quill and Inkwell** | `level-3150-lib-quill-and-inkwell.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %67 | Medium |
| 54 | **Book Cart** | `level-3151-lib-book-cart.level.json` | 48×36 | 1728 | 6 | all | 5 | 60 | %62 | Hard |
| 55 | **Dictionary** | `level-3152-lib-dictionary.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %62 | Hard |
| 56 | **Comic Book** | `level-3153-lib-comic-book.level.json` | 48×48 | 2304 | 6 | all | 5 | 74 | %58 | Hard |
| 57 | **Circulation Desk** | `level-3154-lib-circulation-desk.level.json` | 48×36 | 1728 | 6 | all | 5 | 71 | %54 | Hard |
| 58 | **Barcode Scanner** | `level-3155-lib-barcode-scanner.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %54 | Hard |
| 59 | **Magazine Rack** | `level-3156-lib-magazine-rack.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %50 | Hard |
| 60 | **Microfilm Reader** | `level-3157-lib-microfilm-reader.level.json` | 48×48 | 2304 | 6 | all | 5 | 61 | %46 | Hard |
| 61 | **Pop-Up Book** | `level-3158-lib-pop-up-book.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %42 | Expert |
| 62 | **Rare Book** | `level-3159-lib-rare-book.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %42 | Expert |
| 63 | **Illuminated Manuscript** | `level-3160-lib-illuminated-manuscript.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %38 | Expert |
| 64 | **Self-Checkout** | `level-3161-lib-self-checkout.level.json` | 48×48 | 2304 | 6 | all | 5 | 61 | %33 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Touch-and-Sound Fossil Cast, Renaissance Pigment Drawer, Bronze
  Casting Mold Display, Historic Ceramic Kiln Firing Section, Archaeological Layer Box, Frame Corner Joint Samples,
  Textile Storage Rolls, Vintage Road Sign Museum Replica, Panoramic Hall Viewing Model, Tactile Relief Map Table,
  Wooden Keel Conservation Supports, Costume Seam Display Drawer, Hands-On Waterwheel Exhibit, Excavated Herringbone
  Brick Wall, Opening Optical Panorama Panels, Clay Human Footprint Cast, Woodblock and Fresh Print, Enlarged Pollen
  Projection Display, Spiral Coat Check Rack, Child Visitor Discovery Card Drawer, Historic Wallpaper Sample Layers,
  Wooden Loom Counter Display, Lemon Peel Scent Exhibit, Historic Microscope Light Path, Rotating Two-Sided Medal
  Pedestal, Tactile Replica and Original Shelf, Foam Cradle for Glass Art, Opposing Writing Fragments Display, Opening
  Stone Roof Restoration Model, Curved Visitor Comment Slots), `LevelsToBeAdded/`'daki
  `active-theme-expansion-2/museum/`, `active-theme-expansion-3/museum/` ve `active-theme-expansion-4/museum/`
  paketlerinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi
  (kazanma oranları %96–%79); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 64 bölüm.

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
| 12 | **Touch-and-Sound Fossil Cast** | `level-5506-mus-touch-sound-fossil-cast.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 13 | **Renaissance Pigment Drawer** | `level-5507-mus-renaissance-pigment-drawer.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 14 | **Historic Ceramic Kiln Firing Section** | `level-5509-mus-ceramic-kiln-firing-section.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 15 | **Archaeological Layer Box** | `level-5510-mus-archaeological-layer-box.level.json` | 48×36 | 1728 | 9 | all | 5 | 61 | %96 | Easy |
| 16 | **Panoramic Hall Viewing Model** | `level-5514-mus-panoramic-hall-viewing-model.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 17 | **Tactile Relief Map Table** | `level-5515-mus-tactile-relief-map-table.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 18 | **Wooden Keel Conservation Supports** | `level-5516-mu3-wooden-keel-conservation.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %96 | Easy |
| 19 | **Excavated Herringbone Brick Wall** | `level-5519-mu3-excavated-herringbone.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %96 | Easy |
| 20 | **Opening Optical Panorama Panels** | `level-5520-mu3-opening-optical-panorama.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 21 | **Clay Human Footprint Cast** | `level-5521-mu3-clay-footprint-cast.level.json` | 48×36 | 1728 | 5 | all | 5 | 59 | %96 | Easy |
| 22 | **Woodblock and Fresh Print** | `level-5522-mu3-woodblock-print-comparison.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 23 | **Enlarged Pollen Projection Display** | `level-5523-mu3-enlarged-pollen-display.level.json` | 48×36 | 1728 | 13 | all | 5 | 66 | %96 | Easy |
| 24 | **Spiral Coat Check Rack** | `level-5524-mu3-spiral-coat-rack.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 25 | **Child Visitor Discovery Card Drawer** | `level-5525-mu3-discovery-card-drawer.level.json` | 48×36 | 1728 | 13 | all | 5 | 70 | %96 | Easy |
| 26 | **Historic Wallpaper Sample Layers** | `level-5526-mu4-historic-wallpaper-layers.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 27 | **Wooden Loom Counter Display** | `level-5527-mu4-wooden-loom-counter-display.level.json` | 48×36 | 1728 | 8 | all | 5 | 58 | %96 | Easy |
| 28 | **Lemon Peel Scent Exhibit** | `level-5528-mu4-lemon-peel-scent-exhibit.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 29 | **Historic Microscope Light Path** | `level-5529-mu4-historic-microscope-light-path.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %96 | Easy |
| 30 | **Rotating Two-Sided Medal Pedestal** | `level-5530-mu4-turning-medal-two-sides.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 31 | **Foam Cradle for Glass Art** | `level-5532-mu4-foam-cradle-for-glass.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %96 | Easy |
| 32 | **Opposing Writing Fragments Display** | `level-5533-mu4-opposing-writing-fragments.level.json` | 48×36 | 1728 | 8 | all | 5 | 61 | %96 | Easy |
| 33 | **Curved Visitor Comment Slots** | `level-5535-mu4-curved-visitor-comment-slots.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 34 | **Suit of Armor** | `level-3165-mus-suit-of-armor.level.json` | 48×36 | 1728 | 5 | all | 5 | 66 | %92 | Easy |
| 35 | **Sarcophagus** | `level-3166-mus-sarcophagus.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %92 | Easy |
| 36 | **Mechanical Figure Display** | `level-3825-mus-mechanical-figure-display.level.json` | 48×36 | 1728 | 12 | all | 5 | 65 | %92 | Easy |
| 37 | **Vintage Road Sign Museum Replica** | `level-5513-mus-vintage-road-sign-replica.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %92 | Easy |
| 38 | **Costume Seam Display Drawer** | `level-5517-mu3-costume-seam-drawer.level.json` | 48×36 | 1728 | 11 | all | 6 | 63 | %92 | Easy |
| 39 | **Hands-On Waterwheel Exhibit** | `level-5518-mu3-hands-on-waterwheel.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %92 | Easy |
| 40 | **Tactile Replica and Original Shelf** | `level-5531-mu4-tactile-replica-display-shelf.level.json` | 48×36 | 1728 | 9 | all | 5 | 56 | %92 | Easy |
| 41 | **Opening Stone Roof Restoration Model** | `level-5534-mu4-opening-stone-roof-model.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %92 | Easy |
| 42 | **Audio Guide** | `level-3167-mus-audio-guide.level.json` | 48×48 | 2304 | 5 | all | 5 | 72 | %88 | Medium |
| 43 | **Hanging Mobile** | `level-3168-mus-hanging-mobile.level.json` | 48×36 | 1728 | 5 | all | 5 | 69 | %88 | Medium |
| 44 | **Manuscript Page Layout** | `level-3822-mus-manuscript-page-layout.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %88 | Medium |
| 45 | **Bronze Casting Mold Display** | `level-5508-mus-bronze-mold-parts-case.level.json` | 48×36 | 1728 | 12 | all | 5 | 75 | %88 | Medium |
| 46 | **Textile Storage Rolls** | `level-5512-mus-textile-storage-rolls.level.json` | 48×36 | 1728 | 14 | all | 5 | 73 | %88 | Medium |
| 47 | **Tapestry** | `level-3169-mus-tapestry.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %83 | Medium |
| 48 | **Cave Painting** | `level-3170-mus-cave-painting.level.json` | 48×48 | 2304 | 5 | all | 5 | 65 | %79 | Medium |
| 49 | **Frame Corner Joint Samples** | `level-5511-mus-frame-joint-samples.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %79 | Medium |
| 50 | **Ionic Column** | `level-3171-mus-ionic-column.level.json` | 48×36 | 1728 | 5 | all | 5 | 66 | %75 | Medium |
| 51 | **Scarab Amulet** | `level-3172-mus-scarab-amulet.level.json` | 48×48 | 2304 | 5 | all | 5 | 66 | %71 | Medium |
| 52 | **Hieroglyphs** | `level-3173-mus-hieroglyphs.level.json` | 48×48 | 2304 | 5 | all | 5 | 71 | %71 | Medium |
| 53 | **Trilobite** | `level-3174-mus-trilobite.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %67 | Medium |
| 54 | **Astrolabe** | `level-3175-mus-astrolabe.level.json` | 48×36 | 1728 | 5 | all | 5 | 61 | %62 | Hard |
| 55 | **Foucault Pendulum** | `level-3176-mus-foucault-pendulum.level.json` | 48×36 | 1728 | 6 | all | 5 | 71 | %62 | Hard |
| 56 | **Spinning Wheel** | `level-3177-mus-spinning-wheel.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %58 | Hard |
| 57 | **Mosaic** | `level-3178-mus-mosaic.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %58 | Hard |
| 58 | **Meteorite** | `level-3179-mus-meteorite.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %54 | Hard |
| 59 | **Insect Collection** | `level-3180-mus-insect-collection.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %54 | Hard |
| 60 | **Weaving Loom** | `level-3181-mus-weaving-loom.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %46 | Hard |
| 61 | **Sextant** | `level-3182-mus-sextant.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %46 | Hard |
| 62 | **Tesla Coil** | `level-3183-mus-tesla-coil.level.json` | 48×36 | 1728 | 6 | all | 5 | 74 | %42 | Expert |
| 63 | **Gallery Bench** | `level-3184-mus-gallery-bench.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 70 | %38 | Expert |
| 64 | **Gramophone** | `level-3185-mus-gramophone.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %29 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Double Luggage Trolley, Late Checkout Clock Card, Housekeeping
  Linen Cart, Hotel Pillow Menu Card, Guest Laundry Bag Shelf, Hallway Tray Return Rack, Pool Towel Checkout Stand,
  Conference Room Direction Sign, Lobby Book Exchange Basket, Breakfast Cereal Dispensers, Connecting Family Suite
  Doors, Fold-Down Desk and Covered Outlet, Balcony Swimwear Clip Line, Terrace Morning Coffee Station, Turndown Quilt
  Corner, Accessible Dual-Height Hangers, Floor Bottle Refill Station, Bicycle Wash and Dry Niche, Color-Coded Tour
  Luggage Groups, Glass-Lid Breakfast Bread Drawer, Lobby Phone Charging Shelf, Rooftop Niche with Two Sunshades,
  Quiet Workspace Divider, Window-Side Shoe Dryer, Wool-and-Cotton Pillow Edge, Wet-Coat Stand with Metal Drip Base,
  Empty Room Tray Return Niche, Pool Swim Gear Rental Tags, Garden Dining Nook Sliding Shade, Reception Walking
  Neighborhood Map), `LevelsToBeAdded/`'daki `active-theme-expansion-2/hotel/`, `active-theme-expansion-3/hotel/` ve
  `active-theme-expansion-4/hotel/` paketlerinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%58); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 64 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Room Number** | `level-3186-htl-room-number.level.json` | 48×36 | 1728 | 4 | all | 5 | 67 | %100 | Easy |
| 2 | **Balcony Swimwear Clip Line** | `level-5548-ht3-balcony-swimwear-line.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %100 | Easy |
| 3 | **Wet-Coat Stand with Metal Drip Base** | `level-5561-ht4-wet-coat-drip-stand.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %100 | Easy |
| 4 | **Revolving Door** | `level-3187-htl-revolving-door.level.json` | 48×36 | 1728 | 5 | all | 5 | 68 | %96 | Easy |
| 5 | **Bathrobe** | `level-3188-htl-bathrobe.level.json` | 48×36 | 1728 | 5 | all | 5 | 62 | %96 | Easy |
| 6 | **Floor Plan Foldout Brochure** | `level-3827-htl-floor-plan-foldout-brochure.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 7 | **Miniature Soap Basket** | `level-3828-htl-miniature-soap-basket.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %96 | Easy |
| 8 | **Suite Key Envelope** | `level-3829-htl-suite-key-envelope.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %96 | Easy |
| 9 | **Lobby Umbrella Stand** | `level-3830-htl-lobby-umbrella-stand.level.json` | 48×36 | 1728 | 14 | all | 5 | 68 | %96 | Easy |
| 10 | **Luggage Weighing Area** | `level-3831-htl-luggage-weighing-area.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 11 | **Quiet Vestibule Sign** | `level-3832-htl-quiet-vestibule-sign.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 12 | **Reception Mail Cubbies** | `level-3833-htl-reception-mail-cubbies.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 13 | **Elevator Button Array** | `level-3834-htl-elevator-button-array.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 14 | **Rooftop Garden Floor Plan** | `level-3835-htl-rooftop-garden-floor-plan.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 15 | **Double Luggage Trolley** | `level-5536-htl-double-luggage-trolley.level.json` | 48×36 | 1728 | 13 | all | 5 | 64 | %96 | Easy |
| 16 | **Late Checkout Clock Card** | `level-5537-htl-late-checkout-clock-card.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 17 | **Housekeeping Linen Cart** | `level-5538-htl-housekeeping-linen-cart.level.json` | 48×36 | 1728 | 13 | all | 5 | 62 | %96 | Easy |
| 18 | **Hotel Pillow Menu Card** | `level-5539-htl-hotel-pillow-menu.level.json` | 48×36 | 1728 | 12 | all | 5 | 74 | %96 | Easy |
| 19 | **Hallway Tray Return Rack** | `level-5541-htl-hallway-tray-return-rack.level.json` | 48×36 | 1728 | 11 | all | 5 | 75 | %96 | Easy |
| 20 | **Pool Towel Checkout Stand** | `level-5542-htl-pool-towel-counter.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %96 | Easy |
| 21 | **Lobby Book Exchange Basket** | `level-5544-htl-lobby-book-exchange-basket.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 22 | **Connecting Family Suite Doors** | `level-5546-ht3-connecting-family-suite.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 23 | **Terrace Morning Coffee Station** | `level-5549-ht3-terrace-coffee-station.level.json` | 48×36 | 1728 | 13 | all | 5 | 68 | %96 | Easy |
| 24 | **Turndown Quilt Corner** | `level-5550-ht3-turned-down-quilt.level.json` | 48×36 | 1728 | 11 | all | 5 | 62 | %96 | Easy |
| 25 | **Accessible Dual-Height Hangers** | `level-5551-ht3-dual-height-hangers.level.json` | 48×36 | 1728 | 10 | all | 5 | 59 | %96 | Easy |
| 26 | **Floor Bottle Refill Station** | `level-5552-ht3-floor-bottle-refill.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %96 | Easy |
| 27 | **Bicycle Wash and Dry Niche** | `level-5553-ht3-bike-wash-and-dry.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 28 | **Color-Coded Tour Luggage Groups** | `level-5554-ht3-tour-luggage-color-groups.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %96 | Easy |
| 29 | **Glass-Lid Breakfast Bread Drawer** | `level-5555-ht3-glass-lid-bread-drawer.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 30 | **Lobby Phone Charging Shelf** | `level-5556-ht4-lobby-phone-charging-shelf.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 31 | **Rooftop Niche with Two Sunshades** | `level-5557-ht4-rooftop-niche-twin-sunshades.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 32 | **Quiet Workspace Divider** | `level-5558-ht4-quiet-workspace-divider.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 33 | **Window-Side Shoe Dryer** | `level-5559-ht4-window-shoe-dryer.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %96 | Easy |
| 34 | **Wool-and-Cotton Pillow Edge** | `level-5560-ht4-wool-cotton-pillow-edge.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 35 | **Empty Room Tray Return Niche** | `level-5562-ht4-empty-tray-return-niche.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %96 | Easy |
| 36 | **Pool Swim Gear Rental Tags** | `level-5563-ht4-swim-rental-tags.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 37 | **Garden Dining Nook Sliding Shade** | `level-5564-ht4-garden-dining-sliding-shade.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 38 | **Reception Walking Neighborhood Map** | `level-5565-ht4-reception-walking-neighborhood-map.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 39 | **Slippers** | `level-3189-htl-slippers.level.json` | 48×48 | 2304 | 5 | all | 5 | 61 | %92 | Easy |
| 40 | **Fold-Down Desk and Covered Outlet** | `level-5547-ht3-fold-down-work-desk.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %92 | Easy |
| 41 | **Rolled Towels** | `level-3190-htl-rolled-towels.level.json` | 48×36 | 1728 | 5 | all | 5 | 66 | %88 | Medium |
| 42 | **Sun Lounger** | `level-3191-htl-sun-lounger.level.json` | 48×48 | 2304 | 6 | sides | 5 | 63 | %88 | Medium |
| 43 | **Pillow Mint** | `level-3192-htl-pillow-mint.level.json` | 48×48 | 2304 | 5 | all | 5 | 65 | %83 | Medium |
| 44 | **Room Service Tray** | `level-3193-htl-room-service-tray.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %83 | Medium |
| 45 | **Guest Laundry Bag Shelf** | `level-5540-htl-guest-laundry-bag-shelf.level.json` | 48×36 | 1728 | 13 | all | 5 | 75 | %83 | Medium |
| 46 | **Hair Dryer** | `level-3194-htl-hair-dryer.level.json` | 48×36 | 1728 | 5 | all | 5 | 70 | %79 | Medium |
| 47 | **Ironing Board** | `level-3195-htl-ironing-board.level.json` | 48×36 | 1728 | 5 | all | 5 | 70 | %79 | Medium |
| 48 | **Room Number Wall Index** | `level-3826-htl-room-number-wall-index.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %79 | Medium |
| 49 | **Chandelier** | `level-3196-htl-chandelier.level.json` | 48×36 | 1728 | 5 | all | 5 | 72 | %75 | Medium |
| 50 | **Clothes Hanger** | `level-3197-htl-clothes-hanger.level.json` | 48×36 | 1728 | 5 | all | 5 | 72 | %71 | Medium |
| 51 | **Hot Tub** | `level-3198-htl-hot-tub.level.json` | 48×36 | 1728 | 5 | all | 5 | 64 | %71 | Medium |
| 52 | **Key Card Lock** | `level-3199-htl-key-card-lock.level.json` | 48×36 | 1728 | 6 | all | 5 | 71 | %67 | Medium |
| 53 | **Breakfast Cereal Dispensers** | `level-5545-htl-breakfast-cereal-dispensers.level.json` | 48×36 | 1728 | 13 | all | 5 | 64 | %67 | Medium |
| 54 | **Do Not Disturb Sign** | `level-3200-htl-do-not-disturb-sign.level.json` | 48×36 | 1728 | 6 | all | 5 | 74 | %62 | Hard |
| 55 | **Key Rack** | `level-3201-htl-key-rack.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %62 | Hard |
| 56 | **Minibar** | `level-3202-htl-minibar.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %58 | Hard |
| 57 | **Conference Room Direction Sign** | `level-5543-htl-conference-room-direction-sign.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %58 | Hard |
| 58 | **Toiletries** | `level-3203-htl-toiletries.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %54 | Hard |
| 59 | **Ice Bucket** | `level-3204-htl-ice-bucket.level.json` | 48×36 | 1728 | 6 | all | 5 | 60 | %54 | Hard |
| 60 | **Room Safe** | `level-3205-htl-room-safe.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %50 | Hard |
| 61 | **Luggage Rack** | `level-3206-htl-luggage-rack.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %46 | Hard |
| 62 | **Nightstand** | `level-3207-htl-nightstand.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %42 | Expert |
| 63 | **Chafing Dish** | `level-3208-htl-chafing-dish.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %38 | Expert |
| 64 | **Trouser Press** | `level-3209-htl-trouser-press.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %33 | Expert |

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
- **active-theme-expansion eklemesi:** 20 bölüm daha (Kakuro Cross Sums, Futoshiki Inequality Grid, Four Winds
  Direction Lines, Skyscraper Visibility Puzzle, Nurikabe Islands and Water, Yin-Yang Linked Cells, Slitherlink Loop,
  Star Battle Grid, Tents and Trees Puzzle, Shikaku Rectangle Partition, Fillomino Region Sizes, Numberlink Disjoint
  Paths, Shakashaka White Rectangles, Kropki White and Black Dots, KenKen Cage Operations, Akari Lamps and Walls,
  Tetravex Matching Tiles, Yajilin Arrow and Closed Loop, Suguru Irregular Regions, Hidato Diagonal Count),
  `LevelsToBeAdded/`'daki `active-theme-expansion-2/puzzles/` ve `active-theme-expansion-4/puzzles/` paketlerinden;
  dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları
  %100–%62); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 54 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Crossword** | `level-3210-pzl-crossword.level.json` | 48×36 | 1728 | 4 | all | 5 | 63 | %100 | Easy |
| 2 | **Shakashaka White Rectangles** | `level-5578-pu4-shakashaka-white-rectangles.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %100 | Easy |
| 3 | **Nonogram** | `level-3211-pzl-nonogram.level.json` | 48×36 | 1728 | 4 | all | 5 | 62 | %96 | Easy |
| 4 | **Matchstick Puzzle** | `level-3212-pzl-matchstick-puzzle.level.json` | 48×48 | 2304 | 4 | all | 5 | 67 | %96 | Easy |
| 5 | **Nine Men's Morris Rings** | `level-3837-pzl-nine-mens-morris.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %96 | Easy |
| 6 | **Letter Rotation Wheel** | `level-3838-pzl-letter-wheel.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 7 | **Pentagram Paths in a Square** | `level-3841-pzl-pentagram-paths.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 8 | **Toy Color Wheel Lock** | `level-3842-pzl-color-wheel-lock.level.json` | 48×36 | 1728 | 15 | all | 5 | 64 | %96 | Easy |
| 9 | **Number to Shape Chain** | `level-3843-pzl-number-shape-chain.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 10 | **Light Reflection Puzzle** | `level-3844-pzl-mirror-light-puzzle.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %96 | Easy |
| 11 | **Shikaku Rectangle Partition** | `level-5575-pzl-shikaku-rectangles.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 12 | **Fillomino Region Sizes** | `level-5576-pu4-fillomino-region-sizes.level.json` | 48×36 | 1728 | 10 | all | 6 | 64 | %96 | Easy |
| 13 | **Numberlink Disjoint Paths** | `level-5577-pu4-numberlink-disjoint-paths.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 14 | **Kropki White and Black Dots** | `level-5579-pu4-kropki-white-black-dots.level.json` | 48×36 | 1728 | 6 | all | 5 | 62 | %96 | Easy |
| 15 | **KenKen Cage Operations** | `level-5580-pu4-kenken-cage-operations.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 16 | **Akari Lamps and Walls** | `level-5581-pu4-akari-light-stops-at-wall.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %96 | Easy |
| 17 | **Tetravex Matching Tiles** | `level-5582-pu4-tetravex-four-matching-tiles.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %96 | Easy |
| 18 | **Yajilin Arrow and Closed Loop** | `level-5583-pu4-yajilin-arrow-loop.level.json` | 48×36 | 1728 | 8 | all | 5 | 60 | %96 | Easy |
| 19 | **Coin Triangle** | `level-3213-pzl-coin-triangle.level.json` | 48×48 | 2304 | 4 | all | 5 | 68 | %92 | Easy |
| 20 | **Island Edge Matching** | `level-3840-pzl-edge-match-islands.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %92 | Easy |
| 21 | **Pattern Continuation Strips** | `level-3845-pzl-pattern-strips.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %92 | Easy |
| 22 | **Four Winds Direction Lines** | `level-5568-pzl-four-winds-lines.level.json` | 48×36 | 1728 | 12 | all | 5 | 61 | %92 | Easy |
| 23 | **Hidato Diagonal Count** | `level-5585-pu4-hidato-diagonal-count.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %92 | Easy |
| 24 | **Bridges Puzzle** | `level-3214-pzl-bridges-puzzle.level.json` | 48×48 | 2304 | 4 | all | 5 | 66 | %88 | Medium |
| 25 | **Sudoku** | `level-3215-pzl-sudoku.level.json` | 48×36 | 1728 | 5 | all | 5 | 68 | %88 | Medium |
| 26 | **Folding Cube Net** | `level-3839-pzl-folding-cube-net.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %88 | Medium |
| 27 | **Tents and Trees Puzzle** | `level-5574-pzl-tents-and-trees-grid.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %88 | Medium |
| 28 | **Suguru Irregular Regions** | `level-5584-pu4-suguru-irregular-regions.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %88 | Medium |
| 29 | **Maze** | `level-3216-pzl-maze.level.json` | 48×48 | 2304 | 5 | all | 5 | 70 | %83 | Medium |
| 30 | **Sliding Tile Puzzle** | `level-3217-pzl-sliding-tile-puzzle.level.json` | 48×36 | 1728 | 5 | all | 5 | 66 | %79 | Medium |
| 31 | **Pentomino** | `level-3218-pzl-pentomino.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %79 | Medium |
| 32 | **Color Domino Chain** | `level-3836-pzl-domino-chain.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %79 | Medium |
| 33 | **Star Battle Grid** | `level-5573-pzl-star-battle-grid.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %79 | Medium |
| 34 | **Peg Solitaire** | `level-3219-pzl-peg-solitaire.level.json` | 48×36 | 1728 | 5 | all | 5 | 63 | %75 | Medium |
| 35 | **Kakuro Cross Sums** | `level-5566-pzl-kakuro-cross-sums.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %75 | Medium |
| 36 | **Slitherlink Loop** | `level-5572-pzl-slitherlink-loop.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %75 | Medium |
| 37 | **Wire Puzzle** | `level-3220-pzl-wire-puzzle.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %71 | Medium |
| 38 | **Burr Puzzle** | `level-3221-pzl-burr-puzzle.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %71 | Medium |
| 39 | **Futoshiki Inequality Grid** | `level-5567-pzl-inequality-futoshiki.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %71 | Medium |
| 40 | **Jigsaw Box** | `level-3222-pzl-jigsaw-box.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %67 | Medium |
| 41 | **Nurikabe Islands and Water** | `level-5570-pzl-nurikabe-water-network.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %67 | Medium |
| 42 | **Yin-Yang Linked Cells** | `level-5571-pzl-yin-yang-linked-cells.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %67 | Medium |
| 43 | **Pipe Puzzle** | `level-3223-pzl-pipe-puzzle.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %62 | Hard |
| 44 | **Secret Box** | `level-3224-pzl-secret-box.level.json` | 48×36 | 1728 | 5 | all | 5 | 64 | %62 | Hard |
| 45 | **Skyscraper Visibility Puzzle** | `level-5569-pzl-skyscraper-visibility-grid.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %62 | Hard |
| 46 | **Riddle Scroll** | `level-3225-pzl-riddle-scroll.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %58 | Hard |
| 47 | **Knight's Tour** | `level-3226-pzl-knights-tour.level.json` | 48×48 | 2304 | 5 | all | 5 | 69 | %54 | Hard |
| 48 | **Tangram** | `level-3227-pzl-tangram.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %54 | Hard |
| 49 | **Tower of Hanoi** | `level-3228-pzl-tower-of-hanoi.level.json` | 48×48 | 2304 | 6 | all | 5 | 74 | %50 | Hard |
| 50 | **Word Search** | `level-3229-pzl-word-search.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %46 | Hard |
| 51 | **Connect the Dots** | `level-3230-pzl-connect-the-dots.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %42 | Expert |
| 52 | **Spot the Difference** | `level-3231-pzl-spot-the-difference.level.json` | 48×48 | 2304 | 6 | all | 5 | 62 | %42 | Expert |
| 53 | **Water Sort Puzzle** | `level-3232-pzl-water-sort-puzzle.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %38 | Expert |
| 54 | **Number Pyramid** | `level-3233-pzl-number-pyramid.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %33 | Expert |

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
- **active-theme-expansion eklemesi:** 30 bölüm daha (Black Shuck on a Misty Road, Fish-Tailed Hippocamp, Two-Headed
  Gandaberunda, Thunderbird over Storm Clouds, Tarbh Uisge at a Highland Loch, Horned Wolpertinger Rabbit, Bixi
  Carrying a Stone Stele, Floating Hitodama Spirit Light, Hand-Tailed Ahuizotl, Abura-Sumashi on a Mountain Path,
  Ratatoskr on Yggdrasil, Crocodile-Headed Ammit, Leshy, Forest Guardian, Cù-sìth, Green Hound, Lorelei on a Rhine
  Rock, Aspidochelone, the Island Beast, Kasa-obake, the Umbrella Spirit, Rokurokubi Under Moonlight, Kinnara with a
  Lute, Aralez, the Winged Hound, Alkarısı on an Anatolian Slope, Long-Necked Swan of Tuonela, Bakunawa Swallowing the
  Moon, Geryon's Three Silhouettes, Egyptian Ba Bird, Monaciello with Hood and Wide Belt, Anansi in the Web,
  Red-Capped Merrow in the Shallows, Winged Kraisorn Singha, Tanuki with a Sealed Pouch), `LevelsToBeAdded/`'daki
  `active-theme-expansion-2/mythical-creatures/`, `active-theme-expansion-3/mythical-creatures/` ve
  `active-theme-expansion-4/mythical-creatures/` paketlerinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin
  arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%92); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 64 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Hydra** | `level-3234-myt-hydra.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %100 | Easy |
| 2 | **Basilisk** | `level-3235-myt-basilisk.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %100 | Easy |
| 3 | **Thunderbird over Storm Clouds** | `level-5589-myt-thunderbird-storm.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %100 | Easy |
| 4 | **Ratatoskr on Yggdrasil** | `level-5596-myt-ratatoskr-yggdrasil.level.json` | 48×36 | 1728 | 12 | all | 5 | 77 | %100 | Easy |
| 5 | **Pegasus** | `level-3236-myt-pegasus.level.json` | 48×48 | 2304 | 5 | all | 5 | 59 | %96 | Easy |
| 6 | **Centaur** | `level-3237-myt-centaur.level.json` | 48×36 | 1728 | 5 | all | 5 | 69 | %96 | Easy |
| 7 | **Anka Phoenix** | `level-3846-myt-anka.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %96 | Easy |
| 8 | **Kelpie** | `level-3847-myt-kelpie.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 9 | **Selkie** | `level-3848-myt-selkie.level.json` | 48×36 | 1728 | 14 | all | 5 | 69 | %96 | Easy |
| 10 | **Karakoncolos** | `level-3849-myt-karakoncolos.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 11 | **Tengu** | `level-3851-myt-tengu.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %96 | Easy |
| 12 | **Bennu Heron** | `level-3852-myt-bennu.level.json` | 48×36 | 1728 | 14 | all | 5 | 75 | %96 | Easy |
| 13 | **Legend of the Dream Deer** | `level-3855-myt-dream-deer.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 14 | **Black Shuck on a Misty Road** | `level-5586-myt-black-shuck-misty-road.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 15 | **Fish-Tailed Hippocamp** | `level-5587-myt-hippocamp-fish-tail.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 16 | **Two-Headed Gandaberunda** | `level-5588-myt-two-headed-gandaberunda.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %96 | Easy |
| 17 | **Tarbh Uisge at a Highland Loch** | `level-5590-myt-tarbh-uisge-highland-loch.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %96 | Easy |
| 18 | **Horned Wolpertinger Rabbit** | `level-5591-myt-horned-wolpertinger.level.json` | 48×36 | 1728 | 9 | all | 5 | 58 | %96 | Easy |
| 19 | **Floating Hitodama Spirit Light** | `level-5593-myt-hitodama-spirit-light.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 20 | **Hand-Tailed Ahuizotl** | `level-5594-myt-ahuizotl-hand-tail.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 21 | **Abura-Sumashi on a Mountain Path** | `level-5595-myt-abura-sumashi-mountain-path.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 22 | **Leshy, Forest Guardian** | `level-5598-myt-leshy-forest-guardian.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 23 | **Cù-sìth, Green Hound** | `level-5599-myt-cu-sith-green-hound.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %96 | Easy |
| 24 | **Lorelei on a Rhine Rock** | `level-5600-myt-lorelei-rhine-rock.level.json` | 48×36 | 1728 | 15 | all | 5 | 73 | %96 | Easy |
| 25 | **Aspidochelone, the Island Beast** | `level-5601-myt-aspidochelone-island.level.json` | 48×36 | 1728 | 14 | all | 5 | 66 | %96 | Easy |
| 26 | **Kasa-obake, the Umbrella Spirit** | `level-5602-myt-kasa-obake.level.json` | 48×36 | 1728 | 13 | all | 5 | 68 | %96 | Easy |
| 27 | **Rokurokubi Under Moonlight** | `level-5603-myt-rokurokubi-long-neck.level.json` | 48×36 | 1728 | 13 | all | 5 | 73 | %96 | Easy |
| 28 | **Kinnara with a Lute** | `level-5604-myt-kinnara-with-lute.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 29 | **Aralez, the Winged Hound** | `level-5605-myt-aralez-winged-hound.level.json` | 48×36 | 1728 | 13 | all | 5 | 75 | %96 | Easy |
| 30 | **Alkarısı on an Anatolian Slope** | `level-5606-my4-alkarisi-mountain-slope.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 31 | **Long-Necked Swan of Tuonela** | `level-5607-my4-tuonela-long-necked-swan.level.json` | 48×36 | 1728 | 8 | all | 5 | 58 | %96 | Easy |
| 32 | **Bakunawa Swallowing the Moon** | `level-5608-my4-bakunawa-moon-mouth.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 33 | **Geryon's Three Silhouettes** | `level-5609-my4-geryon-three-silhouettes.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 34 | **Egyptian Ba Bird** | `level-5610-my4-egyptian-ba-human-headed-bird.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 35 | **Monaciello with Hood and Wide Belt** | `level-5611-my4-monaciello-wide-belt.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 36 | **Anansi in the Web** | `level-5612-my4-anansi-web-center.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %96 | Easy |
| 37 | **Red-Capped Merrow in the Shallows** | `level-5613-my4-merrow-red-cap-shallows.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %96 | Easy |
| 38 | **Winged Kraisorn Singha** | `level-5614-my4-kraisorn-winged-lion.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 39 | **Cerberus** | `level-3238-myt-cerberus.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %92 | Easy |
| 40 | **Yeti** | `level-3239-myt-yeti.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %92 | Easy |
| 41 | **Tepegoz Cave Medallion** | `level-3850-myt-tepegoz.level.json` | 48×36 | 1728 | 13 | all | 5 | 70 | %92 | Easy |
| 42 | **Naga Stone Relief** | `level-3853-myt-naga-relief.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %92 | Easy |
| 43 | **Makara** | `level-3854-myt-makara.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %92 | Easy |
| 44 | **Bixi Carrying a Stone Stele** | `level-5592-myt-bixi-with-stele.level.json` | 48×36 | 1728 | 13 | all | 5 | 71 | %92 | Easy |
| 45 | **Crocodile-Headed Ammit** | `level-5597-myt-ammit.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %92 | Easy |
| 46 | **Tanuki with a Sealed Pouch** | `level-5615-my4-tanuki-sealed-pouch.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %92 | Easy |
| 47 | **Kitsune** | `level-3240-myt-kitsune.level.json` | 48×36 | 1728 | 5 | all | 5 | 58 | %88 | Medium |
| 48 | **Kraken** | `level-3241-myt-kraken.level.json` | 48×48 | 2304 | 6 | all | 5 | 65 | %88 | Medium |
| 49 | **Roc** | `level-3242-myt-roc.level.json` | 48×36 | 1728 | 5 | all | 5 | 54 | %83 | Medium |
| 50 | **Golem** | `level-3243-myt-golem.level.json` | 48×36 | 1728 | 5 | all | 5 | 68 | %83 | Medium |
| 51 | **Griffin** | `level-3244-myt-griffin.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %79 | Medium |
| 52 | **Minotaur** | `level-3245-myt-minotaur.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %79 | Medium |
| 53 | **Sea Serpent** | `level-3246-myt-sea-serpent.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %75 | Medium |
| 54 | **Cyclops** | `level-3247-myt-cyclops.level.json` | 48×36 | 1728 | 6 | all | 5 | 58 | %71 | Medium |
| 55 | **Medusa** | `level-3248-myt-medusa.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %67 | Medium |
| 56 | **Sphinx** | `level-3249-myt-sphinx.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %62 | Hard |
| 57 | **Chimera** | `level-3250-myt-chimera.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %62 | Hard |
| 58 | **Harpy** | `level-3251-myt-harpy.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %54 | Hard |
| 59 | **Shahmaran** | `level-3252-myt-shahmaran.level.json` | 48×36 | 1728 | 6 | all | 5 | 58 | %50 | Hard |
| 60 | **Qilin** | `level-3253-myt-qilin.level.json` | 48×36 | 1728 | 6 | all | 5 | 71 | %46 | Hard |
| 61 | **Baku** | `level-3254-myt-baku.level.json` | 48×48 | 2304 | 6 | all | 5 | 73 | %42 | Expert |
| 62 | **Kappa** | `level-3255-myt-kappa.level.json` | 48×36 | 1728 | 6 | all | 5 | 72 | %38 | Expert |
| 63 | **Satyr** | `level-3256-myt-satyr.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %38 | Expert |
| 64 | **Werewolf** | `level-3257-myt-werewolf.level.json` | 48×36 | 1728 | 6 | all | 5 | 60 | %33 | Expert |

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
- **active-theme-expansion eklemesi:** 20 bölüm daha (Clay-Shell Mole, Pumice Elephant Calf, Amber-Maned Lion,
  Mica-Scaled Salamander, Frost-Bearded Rock Hyrax, Coal-Scaled Weasel, Quartz-Toothed Mountain Goat, Shattered
  Slate-Fin Perch, Bubble-Jointed Flamingo, Paper-Thin Rock-Wing Pigeon, Salt-Prism Seahorse, Frozen-Bubble Ostrich,
  Crumbling Clay-Marble Hedgehog, Ice-Lens Cyclops Frog, Perforated Lava-Ring Turtle, Copper-Foil Bat, Pumice-Nosed
  Seal, Silver-Droplet Scorpion, Salt-Crusted Desert Crane, Stepped-Bubble Glass Locust), `LevelsToBeAdded/`'daki
  `active-theme-expansion-2/element-monsters/` ve `active-theme-expansion-4/element-monsters/` paketlerinden;
  dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları
  %100–%92); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 54 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Lava Crab** | `level-3258-elm-lava-crab.level.json` | 48×48 | 2304 | 5 | all | 5 | 70 | %100 | Easy |
| 2 | **Dew Lizard** | `level-3856-elm-dew-lizard.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %100 | Easy |
| 3 | **Pyrite Grasshopper** | `level-3864-elm-pyrite-grasshopper.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %100 | Easy |
| 4 | **Salt-Prism Seahorse** | `level-5626-elm4-salt-prism-seahorse.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %100 | Easy |
| 5 | **Crumbling Clay-Marble Hedgehog** | `level-5628-elm4-clay-marble-hedgehog.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %100 | Easy |
| 6 | **Wave Ray** | `level-3259-elm-wave-ray.level.json` | 48×36 | 1728 | 5 | all | 5 | 57 | %96 | Easy |
| 7 | **Cloud Whale** | `level-3260-elm-cloud-whale.level.json` | 48×36 | 1728 | 5 | all | 5 | 58 | %96 | Easy |
| 8 | **Hourglass Beetle** | `level-3857-elm-hourglass-beetle.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 9 | **Ember Tortoise** | `level-3858-elm-ember-tortoise.level.json` | 48×36 | 1728 | 9 | all | 5 | 59 | %96 | Easy |
| 10 | **Mist Rabbit** | `level-3859-elm-mist-rabbit.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 11 | **Coral Knight** | `level-3860-elm-coral-knight.level.json` | 48×36 | 1728 | 13 | all | 5 | 68 | %96 | Easy |
| 12 | **Iron Dust Ladybug** | `level-3861-elm-iron-dust-ladybug.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 13 | **Salt Shield Crab** | `level-3862-elm-salt-shield-crab.level.json` | 48×36 | 1728 | 13 | all | 5 | 58 | %96 | Easy |
| 14 | **Moss Hood Giant** | `level-3863-elm-moss-hood-giant.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 15 | **Rainbow Billfish** | `level-3865-elm-rainbow-billfish.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 16 | **Clay-Shell Mole** | `level-5616-elm-clay-shell-mole.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 17 | **Pumice Elephant Calf** | `level-5617-elm-pumice-elephant-calf.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 18 | **Amber-Maned Lion** | `level-5618-elm-amber-mane-lion.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %96 | Easy |
| 19 | **Mica-Scaled Salamander** | `level-5619-elm-mica-scale-salamander.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 20 | **Frost-Bearded Rock Hyrax** | `level-5620-elm-frost-beard-rock-hyrax.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 21 | **Coal-Scaled Weasel** | `level-5621-elm-coal-scale-weasel.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 22 | **Quartz-Toothed Mountain Goat** | `level-5622-elm-quartz-toothed-mountain-goat.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 23 | **Shattered Slate-Fin Perch** | `level-5623-elm-shattered-slate-fin-perch.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 24 | **Bubble-Jointed Flamingo** | `level-5624-elm-bubble-jointed-flamingo.level.json` | 48×36 | 1728 | 12 | all | 5 | 64 | %96 | Easy |
| 25 | **Paper-Thin Rock-Wing Pigeon** | `level-5625-elm-paper-thin-rock-wing-pigeon.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 26 | **Frozen-Bubble Ostrich** | `level-5627-elm4-frozen-bubble-ostrich.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 27 | **Ice-Lens Cyclops Frog** | `level-5629-elm4-ice-lens-cyclops-frog.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 28 | **Copper-Foil Bat** | `level-5631-elm4-copper-foil-bat.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 29 | **Pumice-Nosed Seal** | `level-5632-elm4-pumice-nosed-seal.level.json` | 48×36 | 1728 | 12 | all | 5 | 58 | %96 | Easy |
| 30 | **Silver-Droplet Scorpion** | `level-5633-elm4-silver-droplet-scorpion.level.json` | 48×36 | 1728 | 6 | all | 5 | 61 | %96 | Easy |
| 31 | **Salt-Crusted Desert Crane** | `level-5634-elm4-salt-crusted-desert-crane.level.json` | 48×36 | 1728 | 9 | all | 5 | 61 | %96 | Easy |
| 32 | **Stepped-Bubble Glass Locust** | `level-5635-elm4-stepped-bubble-glass-locust.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 33 | **Spark Orb** | `level-3261-elm-spark-orb.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %92 | Easy |
| 34 | **Perforated Lava-Ring Turtle** | `level-5630-elm4-pumice-ring-turtle.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %92 | Easy |
| 35 | **Lightning Lizard** | `level-3262-elm-lightning-lizard.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %88 | Medium |
| 36 | **Snowflake Sprite** | `level-3263-elm-snowflake-sprite.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %88 | Medium |
| 37 | **Ember Imp** | `level-3264-elm-ember-imp.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %83 | Medium |
| 38 | **Flame Moth** | `level-3265-elm-flame-moth.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %79 | Medium |
| 39 | **Magma Snail** | `level-3266-elm-magma-snail.level.json` | 48×36 | 1728 | 6 | all | 5 | 56 | %79 | Medium |
| 40 | **Bubble Jelly** | `level-3267-elm-bubble-jelly.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %75 | Medium |
| 41 | **Gale Hawk** | `level-3268-elm-gale-hawk.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %75 | Medium |
| 42 | **Clam Guard** | `level-3269-elm-clam-guard.level.json` | 48×36 | 1728 | 6 | all | 5 | 59 | %71 | Medium |
| 43 | **Pebble Beetle** | `level-3270-elm-pebble-beetle.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %67 | Medium |
| 44 | **Fountain Seal** | `level-3271-elm-fountain-seal.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %62 | Hard |
| 45 | **Mud Hippo** | `level-3272-elm-mud-hippo.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %62 | Hard |
| 46 | **Crystal Hedgehog** | `level-3273-elm-crystal-hedgehog.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %58 | Hard |
| 47 | **Stone Owl** | `level-3274-elm-stone-owl.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %58 | Hard |
| 48 | **Whirlwind Spirit** | `level-3275-elm-whirlwind-spirit.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %54 | Hard |
| 49 | **Dandelion Puff** | `level-3276-elm-dandelion-puff.level.json` | 48×36 | 1728 | 6 | all | 5 | 60 | %50 | Hard |
| 50 | **Glacier Walrus** | `level-3277-elm-glacier-walrus.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %50 | Hard |
| 51 | **Volt Eel** | `level-3278-elm-volt-eel.level.json` | 48×36 | 1728 | 6 | all | 5 | 73 | %46 | Hard |
| 52 | **Zap Firefly** | `level-3279-elm-zap-firefly.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %46 | Hard |
| 53 | **Frost Yak** | `level-3280-elm-frost-yak.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %42 | Expert |
| 54 | **Icicle Bat** | `level-3281-elm-icicle-bat.level.json` | 48×36 | 1728 | 6 | all | 5 | 71 | %33 | Expert |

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
- **active-theme-expansion eklemesi:** 20 bölüm daha (Diagonal Backpack Walker, Button-Elbow Monster, Bubble-Head
  Carrier, Yellow-Striped Rain Boots Monster, Zipper-Pull Spines Monster, Fogged-Glasses Shrinking Monster,
  Pencil-Case Ears Monster, Four-Finger Fan Bearer, Little Belly Bell Monster, Scarf-Wrapped Kite Collector, Rainwater
  for Three Cups, Freeing the Suction-Cup Cheeks, Hiding Between Triangle Cushions, Painting Its Own Shadow,
  Upside-Down Bead Maze, Sock Busker in a Silver Crescent, Paper-Snow Clown, Balloon for the Ceiling Spots, Sticky
  Note Heart, Two-Ribbon Cardboard Elevator), `LevelsToBeAdded/`'daki `active-theme-expansion-2/cute-monsters/` ve
  `active-theme-expansion-4/cute-monsters/` paketlerinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin
  arasına zorluklarına göre yerleştirildi (kazanma oranları %96–%83); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 54 bölüm.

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
| 13 | **Diagonal Backpack Walker** | `level-5636-cmo-backpack-diagonal-walker.level.json` | 48×36 | 1728 | 14 | all | 5 | 76 | %96 | Easy |
| 14 | **Yellow-Striped Rain Boots Monster** | `level-5639-cmo-yellow-striped-rain-boots.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 15 | **Zipper-Pull Spines Monster** | `level-5640-cmo-zipper-pull-spines.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 16 | **Fogged-Glasses Shrinking Monster** | `level-5641-cmo-fogged-glasses-shrinker.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %96 | Easy |
| 17 | **Pencil-Case Ears Monster** | `level-5642-cmo-pencil-case-ears.level.json` | 48×36 | 1728 | 15 | all | 5 | 73 | %96 | Easy |
| 18 | **Four-Finger Fan Bearer** | `level-5643-cmo-four-finger-fan-bearer.level.json` | 48×36 | 1728 | 14 | all | 5 | 75 | %96 | Easy |
| 19 | **Little Belly Bell Monster** | `level-5644-cmo-little-belly-bell.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 20 | **Scarf-Wrapped Kite Collector** | `level-5645-cmo-scarf-wrapped-kite-collector.level.json` | 48×36 | 1728 | 13 | all | 5 | 74 | %96 | Easy |
| 21 | **Rainwater for Three Cups** | `level-5646-cu4-rainwater-three-cups.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 22 | **Freeing the Suction-Cup Cheeks** | `level-5647-cu4-suction-cup-cheeks.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 23 | **Hiding Between Triangle Cushions** | `level-5648-cu4-triangle-cushion-hideout.level.json` | 48×36 | 1728 | 13 | all | 5 | 73 | %96 | Easy |
| 24 | **Painting Its Own Shadow** | `level-5649-cu4-painting-its-shadow.level.json` | 48×36 | 1728 | 14 | all | 5 | 72 | %96 | Easy |
| 25 | **Upside-Down Bead Maze** | `level-5650-cu4-upside-down-bead-maze.level.json` | 48×36 | 1728 | 13 | all | 5 | 66 | %96 | Easy |
| 26 | **Sock Busker in a Silver Crescent** | `level-5651-cu4-sock-busker-crescent.level.json` | 48×36 | 1728 | 13 | all | 5 | 70 | %96 | Easy |
| 27 | **Paper-Snow Clown** | `level-5652-cu4-paper-snow-clown.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 28 | **Balloon for the Ceiling Spots** | `level-5653-cu4-balloon-ceiling-spots.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %96 | Easy |
| 29 | **Sticky Note Heart** | `level-5654-cu4-sticky-note-heart.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 30 | **Two-Ribbon Cardboard Elevator** | `level-5655-cu4-ribbon-cardboard-elevator.level.json` | 48×36 | 1728 | 15 | all | 5 | 72 | %96 | Easy |
| 31 | **Little Horned Monster** | `level-3286-cmo-little-horned-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 53 | %92 | Easy |
| 32 | **Marble-Eyed Monster** | `level-3869-cmo-marble-eyes.level.json` | 48×36 | 1728 | 14 | all | 5 | 69 | %92 | Easy |
| 33 | **Button-Elbow Monster** | `level-5637-cmo-button-elbow.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %92 | Easy |
| 34 | **Striped Monster** | `level-3287-cmo-striped-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 62 | %88 | Medium |
| 35 | **Polka-Dot Monster** | `level-3288-cmo-polka-dot-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %88 | Medium |
| 36 | **Noodle-Armed Monster** | `level-3289-cmo-noodle-armed-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 63 | %83 | Medium |
| 37 | **Bow-Eared Monster** | `level-3867-cmo-bow-ears.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %83 | Medium |
| 38 | **Bubble-Head Carrier** | `level-5638-cmo-bubble-head-carrier.level.json` | 48×36 | 1728 | 14 | all | 5 | 68 | %83 | Medium |
| 39 | **Pom-Pom Monster** | `level-3290-cmo-pom-pom-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 71 | %79 | Medium |
| 40 | **Tiny-Winged Monster** | `level-3291-cmo-tiny-winged-monster.level.json` | 48×48 | 2304 | 5 | all | 5 | 69 | %79 | Medium |
| 41 | **Sock Monster** | `level-3292-cmo-sock-monster.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %75 | Medium |
| 42 | **Puddle Monster** | `level-3293-cmo-puddle-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 62 | %71 | Medium |
| 43 | **Grumpy Monster** | `level-3294-cmo-grumpy-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 70 | %67 | Medium |
| 44 | **Sleepy Monster** | `level-3295-cmo-sleepy-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 74 | %62 | Hard |
| 45 | **Bubblegum Monster** | `level-3296-cmo-bubblegum-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 65 | %62 | Hard |
| 46 | **Shy Monster** | `level-3297-cmo-shy-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 63 | %58 | Hard |
| 47 | **Spiky Monster** | `level-3298-cmo-spiky-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %58 | Hard |
| 48 | **Gumdrop Monster** | `level-3299-cmo-gumdrop-monster.level.json` | 48×36 | 1728 | 6 | all | 5 | 71 | %54 | Hard |
| 49 | **Antenna Monster** | `level-3300-cmo-antenna-monster.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %50 | Hard |
| 50 | **Under-the-Bed Monster** | `level-3301-cmo-under-the-bed-monster.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %46 | Hard |
| 51 | **Closet Monster** | `level-3302-cmo-closet-monster.level.json` | 48×36 | 1728 | 6 | all | 5 | 56 | %42 | Expert |
| 52 | **Heart-Hugging Monster** | `level-3303-cmo-heart-hugging-monster.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %42 | Expert |
| 53 | **Flower-Crown Monster** | `level-3304-cmo-flower-crown-monster.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %38 | Expert |
| 54 | **Patchwork Monster** | `level-3305-cmo-patchwork-monster.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %33 | Expert |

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

**active-theme-expansion eklemesi ve testler:** `AddedIds` `active-theme-expansion-2`, `-3` ve `-4`'ün 1780 bölümünü
de listeliyor (toplam 2350); aynı kurallar onlar için de geçerli (oyundaki 150'si editör yolu, çözülebilirlik ve dikkatli
oyuncu testlerinde de koşuyor). 1780'in 1679'u Easy. Bu eklenenlerin kimlikleri başka öneklerle (`an3-`, `an4-` …)
olduğundan `StarterPack`'te raf temalarının listeleri tam kimliklerle yazıldı; oyundaki beş temanın ve Emojis'in
listelerine eklenenler sona eklendi. Numbers'ın Roma rakamları `StarterPack.RomanIds`'de; testler 0–99'un kendi
aralarındaki sırasını ve temanın paket sırasıyla aynı olduğunu sınıyor.

**Dikkatli oyuncu (`CarefulPlayer`):** Bir kasaya yalnızca taşıdığı bütün küplere şu an ulaşılabiliyorsa dokunuyor.
Hesaba, aynı renkten yuvadaki kasaların hâlâ alacakları da katılıyor. Hiçbir şey hareket etmiyorsa ve hiçbir kasa
yükleyemiyorsa `solveGreedy`'nin zorunlu seçimini yapıyor. Ek slot kullanmıyor.

5655 bölümün hepsini kazanıyor (testler oyundaki 347'sini sınıyor). Sahnenin gösteri modundaki `AutoPlayer` bazı bölümlerde ek slot kullanıyor; Rocket'ı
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

Geliştirme sırasında oyun altı temayla çalışıyor: **Animals, Nature, Cars, Letters, Fruits, Food** (346 bölüm; emekli Strawberry ile 347 bölüm ve 1735 zorluk dosyası).
**Numbers, Math, Geometry, Elements, Planets, Traffic Signs, Construction, Sea Life, Space, Vegetables, Amusement Park, Boats, Aircraft, Land Vehicles, Instruments, Sports, New Year, Halloween, Zoo, Sky, Robots, Dinosaurs, Weather, Continents, Clocks, Professions, Energy, Buildings, Retro, Spacecraft, Emojis, Architecture, Toys, Communication, Computers, Kitchenware, Garden Tools, Flowers, Plants, Gifts, Cells, Organs, Hospital, School, University, Factory, Airport, Library, Museum, Hotel, Puzzles, Mythical Creatures, Element Monsters ve Cute Monsters** (5308 bölüm, 26540 zorluk dosyası) rafta, `LevelShelf/`:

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

