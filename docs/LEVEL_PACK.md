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
- **Valentine's Day:** Sevgililer Günü'nden 24 bölüm, Cupid'in okundan aşk tüneline, kolaydan uzmana; rafta (§3.58).
- **Birthday:** doğum günü partisinden 24 bölüm, üç katlı pastadan eşeğe kuyruk takmaya, kolaydan uzmana; rafta (§3.59).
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
- **active-theme-expansion-5 eklemesi:** `LevelsToBeAdded/active-theme-expansion-5`'in 57 paketi, 570 bölüm: Numbers,
  Letters ve Elements dışındaki her temaya 10 bölüm. Oyundaki beş temaya 50, rafa 520 bölüm; yerleşme kuralı aynı
  (§3'teki tablolar ve her bölümün "active-theme-expansion-5 eklemesi" maddesi). 64 bölümlük temalar artık 74 (üçü 64),
  Traffic Signs 147, Emojis 1693 bölüm. 570'in 558'i Easy.
- **Emojis'e ten renkleri:** Emojis'in eli, vücut parçası ya da insanı olan 329 emojisi beşer ten tonunda, 1645 bölüm
  (§3.34'teki "Ten renkleri" maddesi). Emojis artık 3338 bölüm; hepsi rafta.
- **active-theme-expansion-6 eklemesi:** `LevelsToBeAdded/active-theme-expansion-6`'nın 57 paketi, 570 bölüm: yine
  Numbers, Letters ve Elements dışındaki her temaya 10 bölüm (kendi paketleri olan Valentine's Day ve Birthday'e yok).
  Oyundaki beş temaya 50, rafa 520 bölüm; yerleşme kuralı aynı (§3'teki tablolar ve her bölümün "active-theme-expansion-6
  eklemesi" maddesi). 74 bölümlük temalar artık 84 (üçü 74), Traffic Signs 157, Emojis 3348 bölüm. 570'in 557'si Easy,
  13'ü Medium.
- **Bu eklemelerin klasörleri silindi:** `LevelsToBeAdded/` (57 tema klasörü ve `active-theme-expansion-2/3/4/5/6`) artık
  depoda yok; bu belgedeki ve testlerdeki yollar bölümlerin nereden geldiğini anlatıyor. Kaynak resimler ve `pack.json`
  girdileri `LevelSources/`'ta; klasörlerin son hâli git geçmişinde (`b893efdc4`,
  `-6` için `5690067b0`).

Toplam 8548 bölüm var: oyunda 507'si (506'sı Animals, Nature, Cars, Letters, Fruits ve Food'da oynanıyor, 60'ı mekanikli: [CONTENT_PACK_100.md](CONTENT_PACK_100.md); cube-hunt'ın 29×29 Strawberry'si emekli, §3.11.1), rafta 8041'i (§6). cube-hunt'ın 10 bölümü değişmedi; yayın kilidi bunu denetliyor. Küçük kalan 17 bölüm (başlangıç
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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Greater Bilby with a Two-Tone Tail, Spotted Linsang with a
  Banded Tail, Sengi with a Flexible Snout, Striped Tenrec with Yellow Quills, Male Hammer-Headed Bat, Cassowary with
  Casque and Red Wattles, Umbrellabird with a Hanging Wattle, Aye-Aye Reaching into a Branch, Mole Cricket with Shovel
  Forelegs, Bagworm Caterpillar with a Pyramidal Case), `LevelsToBeAdded/`'daki `active-theme-expansion-5/animals/`
  paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma
  oranları %100–%92); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Chinese Water Deer and Curved Tusks, Maned Wolf and Long Black
  Legs, Bornean Bearded Pig, Greater Kudu with Spiral Horns, Pronghorn and Forked Horns, Crested Gecko Lashes and
  Toepads, Bharal on a Rocky Ledge, Crested Porcupine Quills, Markhor with Two Spiral Horns, Sun Bear and the Crescent
  Bib), `LevelsToBeAdded/`'daki `active-theme-expansion-6/animals/` paketinden; dosyaları raftakilerden sonraki
  numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%96); eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 84 bölüm.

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
| 14 | **Striped Tenrec with Yellow Quills** | `level-5659-an5-striped-tenrec.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %100 | Easy |
| 15 | **Umbrellabird with a Hanging Wattle** | `level-5662-an5-umbrellabird-wattle.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %100 | Easy |
| 16 | **Chinese Water Deer and Curved Tusks** | `level-7919-an6-chinese-water-deer-tusks.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %100 | Easy |
| 17 | **Maned Wolf and Long Black Legs** | `level-7920-an6-maned-wolf-long-legs.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %100 | Easy |
| 18 | **Greater Kudu with Spiral Horns** | `level-7922-an6-greater-kudu-body-stripes.level.json` | 48×36 | 1728 | 8 | all | 5 | 74 | %100 | Easy |
| 19 | **Bharal on a Rocky Ledge** | `level-7925-an6-bharal-blue-sheep.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %100 | Easy |
| 20 | **Crested Porcupine Quills** | `level-7926-an6-crested-porcupine-quills.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %100 | Easy |
| 21 | **Armadillo** | `level-2503-animal-armadillo.level.json` | 44×36 | 1584 | 6 | all | 5 | 64 | %96 | Easy |
| 22 | **Corgi** | `level-2504-animal-corgi.level.json` | 44×36 | 1584 | 7 | all | 5 | 65 | %96 | Easy |
| 23 | **Dragonfly** | `level-3307-animal-dragonfly.level.json` | 44×36 | 1584 | 8 | all | 5 | 66 | %96 | Easy |
| 24 | **Stag Beetle** | `level-3309-animal-stag-beetle.level.json` | 44×36 | 1584 | 7 | all | 5 | 67 | %96 | Easy |
| 25 | **Sugar Glider** | `level-3312-animal-sugar-glider.level.json` | 44×36 | 1584 | 8 | all | 5 | 63 | %96 | Easy |
| 26 | **Kingfisher** | `level-3314-animal-kingfisher.level.json` | 44×36 | 1584 | 10 | all | 5 | 61 | %96 | Easy |
| 27 | **Shoebill** | `level-3315-animal-shoebill.level.json` | 44×36 | 1584 | 9 | all | 5 | 61 | %96 | Easy |
| 28 | **Aardvark** | `level-3876-animal-aardvark.level.json` | 48×36 | 1728 | 11 | all | 5 | 61 | %96 | Easy |
| 29 | **Spectacled Bear** | `level-3878-animal-spectacled-bear.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 30 | **Indian Peafowl** | `level-3879-animal-peacock.level.json` | 48×36 | 1728 | 13 | all | 5 | 68 | %96 | Easy |
| 31 | **Striped Skunk** | `level-3880-animal-striped-skunk.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 32 | **Long-Tailed Chinchilla** | `level-3881-animal-long-tailed-chinchilla.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 33 | **Scarlet Ibis** | `level-3882-animal-scarlet-ibis.level.json` | 48×36 | 1728 | 12 | all | 5 | 74 | %96 | Easy |
| 34 | **Millipede** | `level-3884-animal-millipede.level.json` | 48×36 | 1728 | 14 | all | 5 | 66 | %96 | Easy |
| 35 | **Leaf-Tailed Gecko** | `level-3885-animal-leaf-tailed-gecko.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 36 | **White-Tufted Marmoset** | `level-3886-an3-marmoset-ear-tufts.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 37 | **Long-Legged Jerboa** | `level-3887-an3-jerboa-leap.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 38 | **Kakapo Face Disc** | `level-3890-an3-kakapo-face-disc.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 39 | **Flying Fox Wing Cape** | `level-3891-an3-flying-fox-wing-cape.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 40 | **Long-Billed Kiwi** | `level-3893-an3-kiwi-long-bill.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %96 | Easy |
| 41 | **Leaf Insect Wing Veins** | `level-3895-an3-leaf-insect-veins.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %96 | Easy |
| 42 | **Honey Badger with a Silver Mantle** | `level-3896-an4-honey-badger-silver-mantle.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 43 | **Gharial's Long Snout and Tip** | `level-3898-an4-gharial-snout-bulb.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 44 | **Giant Anteater with a Sweeping Tail** | `level-3900-an4-giant-anteater-sweep-tail.level.json` | 48×36 | 1728 | 8 | all | 5 | 59 | %96 | Easy |
| 45 | **Dik-Dik with a Pointed Nose** | `level-3901-an4-dik-dik-pointed-nose.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 46 | **White-Spotted Quoll** | `level-3902-an4-spotted-quoll.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %96 | Easy |
| 47 | **Dormouse with a Bushy Tail** | `level-3903-an4-dormouse-branch-tail.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 48 | **Flying Dragon Lizard's Fan** | `level-3904-an4-draco-fanned-patagium.level.json` | 48×36 | 1728 | 9 | all | 5 | 58 | %96 | Easy |
| 49 | **Common Adder's Dorsal Zigzag** | `level-3905-an4-viper-dorsal-zigzag.level.json` | 48×36 | 1728 | 7 | all | 5 | 58 | %96 | Easy |
| 50 | **Greater Bilby with a Two-Tone Tail** | `level-5656-an5-long-eared-bilby.level.json` | 48×36 | 1728 | 9 | all | 5 | 61 | %96 | Easy |
| 51 | **Spotted Linsang with a Banded Tail** | `level-5657-an5-spotted-linsang.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %96 | Easy |
| 52 | **Sengi with a Flexible Snout** | `level-5658-an5-sengi-flexible-snout.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 53 | **Male Hammer-Headed Bat** | `level-5660-an5-hammer-headed-bat.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 54 | **Cassowary with Casque and Red Wattles** | `level-5661-an5-cassowary-casque.level.json` | 48×36 | 1728 | 13 | all | 5 | 61 | %96 | Easy |
| 55 | **Mole Cricket with Shovel Forelegs** | `level-5664-an5-mole-cricket-shovels.level.json` | 48×36 | 1728 | 5 | all | 5 | 68 | %96 | Easy |
| 56 | **Bagworm Caterpillar with a Pyramidal Case** | `level-5665-an5-bagworm-case.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 57 | **Bornean Bearded Pig** | `level-7921-an6-borneo-bearded-pig.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 58 | **Pronghorn and Forked Horns** | `level-7923-an6-pronghorn-forked-horns.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 59 | **Crested Gecko Lashes and Toepads** | `level-7924-an6-crested-gecko-lashes.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %96 | Easy |
| 60 | **Markhor with Two Spiral Horns** | `level-7927-an6-markhor-double-spiral-horns.level.json` | 48×36 | 1728 | 9 | all | 5 | 60 | %96 | Easy |
| 61 | **Sun Bear and the Crescent Bib** | `level-7928-an6-sun-bear-bib-and-long-tongue.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 62 | **Frog** | `level-21-frog.level.json` | 44×34 | 1496 | 8 | all | 4 | 55 | %92 | Easy |
| 63 | **Axolotl** | `level-2505-animal-axolotl.level.json` | 44×36 | 1584 | 6 | all | 5 | 62 | %92 | Easy |
| 64 | **Sun Moth** | `level-3883-animal-sun-moth.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %92 | Easy |
| 65 | **Long-Eared Desert Hedgehog** | `level-3892-an3-long-eared-hedgehog.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %92 | Easy |
| 66 | **Aye-Aye Reaching into a Branch** | `level-5663-an5-aye-aye-foraging-finger.level.json` | 48×36 | 1728 | 13 | all | 5 | 73 | %92 | Easy |
| 67 | **Meerkat** | `level-2506-animal-meerkat.level.json` | 44×36 | 1584 | 7 | all | 5 | 71 | %88 | Medium |
| 68 | **Chameleon** | `level-2507-animal-chameleon.level.json` | 44×36 | 1584 | 7 | all | 5 | 70 | %88 | Medium |
| 69 | **Platypus** | `level-2508-animal-platypus.level.json` | 44×36 | 1584 | 7 | all | 5 | 64 | %83 | Medium |
| 70 | **Pelican** | `level-2509-animal-pelican.level.json` | 44×36 | 1584 | 9 | all | 5 | 64 | %83 | Medium |
| 71 | **Puffin** | `level-2510-animal-puffin.level.json` | 44×36 | 1584 | 8 | all | 5 | 65 | %79 | Medium |
| 72 | **Turtle** | `level-22-turtle.level.json` | 46×32 | 1472 | 8 | sides | 5 | 64 | %75 | Medium |
| 73 | **Red Panda** | `level-2511-animal-red-panda.level.json` | 44×36 | 1584 | 6 | all | 5 | 60 | %75 | Medium |
| 74 | Rubber Duck | `level-08-rubber-duck.level.json` | 43×43 | 1849 | 6 | bottom | 5 | 60 | %71 | Medium |
| 75 | **Lemur** | `level-2512-animal-lemur.level.json` | 44×36 | 1584 | 7 | all | 5 | 64 | %71 | Medium |
| 76 | **Narwhal** | `level-2513-animal-narwhal.level.json` | 44×36 | 1584 | 8 | all | 5 | 65 | %67 | Medium |
| 77 | **Hummingbird** | `level-2514-animal-hummingbird.level.json` | 44×36 | 1584 | 8 | all | 5 | 67 | %67 | Medium |
| 78 | **Woodpecker** | `level-2515-animal-woodpecker.level.json` | 44×36 | 1584 | 8 | all | 5 | 66 | %62 | Hard |
| 79 | **Guinea Pig** | `level-2516-animal-guinea-pig.level.json` | 44×36 | 1584 | 8 | all | 5 | 66 | %62 | Hard |
| 80 | **Penguin** | `level-23-penguin.level.json` | 36×44 | 1584 | 7 | bottom | 5 | 63 | %58 | Hard |
| 81 | **Squirrel** | `level-2517-animal-squirrel.level.json` | 44×36 | 1584 | 8 | all | 5 | 67 | %54 | Hard |
| 82 | **Toucan** | `level-2518-animal-toucan.level.json` | 44×36 | 1584 | 9 | all | 5 | 66 | %50 | Hard |
| 83 | Cat | `level-05-cat.level.json` | 43×43 | 1849 | 6 | bottom | 5 | 64 | %42 | Expert |
| 84 | **Fox** | `level-24-fox.level.json` | 46×36 | 1656 | 9 | bottom | 5 | 67 | %42 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Exposed Tidal Sand Ridges, Branched Fulgurite in Dark Sand,
  Soil Rings in a Circular Sinkhole, Tombolo Linking Island and Coast, Braided River around Gravel Bars, Glowing
  Mycelium Around a Log, Wind-Exposed Desert Pavement, Joined Stalactite and Stalagmite, Medial Moraine at Two Joining
  Glaciers, Converging Gullies on a Clay Slope), `LevelsToBeAdded/`'daki `active-theme-expansion-5/nature/`
  paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma
  oranları %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Wind-Carved Yardang Ridges, Rocky Karst Spring Fan, Sea Stack
  and Foam Ring, Esker Ridge Across the Plain, River Rock Pothole with a Pebble, Lagoon and Three-Armed Tidal Delta,
  Weathered Corestone and Loose Fragments, Anticline and Syncline Folded Strata, Lake Ice-Push Ridge, Marsh Channel
  and Natural Levees), `LevelsToBeAdded/`'daki `active-theme-expansion-6/nature/` paketinden; dosyaları raftakilerden
  sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%96); eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 84 bölüm.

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
| 18 | **Exposed Tidal Sand Ridges** | `level-5666-na5-tidal-sand-ridges.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %100 | Easy |
| 19 | **Joined Stalactite and Stalagmite** | `level-5673-na5-stalactite-stalagmite-column.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %100 | Easy |
| 20 | **Medial Moraine at Two Joining Glaciers** | `level-5674-na5-medial-moraine-confluence.level.json` | 48×36 | 1728 | 7 | all | 5 | 71 | %100 | Easy |
| 21 | **Converging Gullies on a Clay Slope** | `level-5675-na5-clay-slope-gullies.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %100 | Easy |
| 22 | **Wind-Carved Yardang Ridges** | `level-7929-na6-yardang-tapering-ridges.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %100 | Easy |
| 23 | **Lagoon and Three-Armed Tidal Delta** | `level-7934-na6-lagoon-flood-tide-delta.level.json` | 48×36 | 1728 | 6 | all | 5 | 72 | %100 | Easy |
| 24 | **Weathered Corestone and Loose Fragments** | `level-7935-na6-weathered-corestone-colluvium.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %100 | Easy |
| 25 | **Anticline and Syncline Folded Strata** | `level-7936-na6-anticline-syncline-strata.level.json` | 48×36 | 1728 | 8 | all | 5 | 74 | %100 | Easy |
| 26 | **Glacier** | `level-2520-nature-glacier.level.json` | 44×36 | 1584 | 5 | all | 5 | 69 | %96 | Easy |
| 27 | **Canyon** | `level-2521-nature-canyon.level.json` | 44×36 | 1584 | 7 | all | 5 | 64 | %96 | Easy |
| 28 | **Tide Pool** | `level-3316-nature-tide-pool.level.json` | 44×36 | 1584 | 7 | all | 5 | 68 | %96 | Easy |
| 29 | **Sea Arch** | `level-3318-nature-sea-arch.level.json` | 44×36 | 1584 | 7 | all | 5 | 57 | %96 | Easy |
| 30 | **Blue Hole** | `level-3319-nature-blue-hole.level.json` | 44×36 | 1584 | 7 | all | 5 | 58 | %96 | Easy |
| 31 | **Salt Flat** | `level-3320-nature-salt-flat.level.json` | 44×36 | 1584 | 7 | all | 5 | 59 | %96 | Easy |
| 32 | **Meander** | `level-3321-nature-meander.level.json` | 44×36 | 1584 | 6 | all | 5 | 66 | %96 | Easy |
| 33 | **Wind-Sculpted Dunes** | `level-3323-nature-wind-sculpted-dunes.level.json` | 44×36 | 1584 | 7 | all | 5 | 54 | %96 | Easy |
| 34 | **Coral Atoll** | `level-3324-nature-coral-atoll.level.json` | 44×36 | 1584 | 8 | all | 5 | 66 | %96 | Easy |
| 35 | **Hoodoo Spires** | `level-3325-nature-hoodoo-spires.level.json` | 44×36 | 1584 | 8 | all | 5 | 66 | %96 | Easy |
| 36 | **Glacial Striations** | `level-3907-nature-glacial-striations.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 37 | **Limestone Pavement** | `level-3910-nature-limestone-pavement.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 38 | **Petrified Wood Section** | `level-3911-nature-petrified-wood.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 39 | **Subsidence Lake** | `level-3913-nature-subsidence-lake.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 40 | **Tundra Stone Polygons** | `level-3914-nature-tundra-stone-polygons.level.json` | 48×36 | 1728 | 7 | all | 5 | 61 | %96 | Easy |
| 41 | **Glacial Terminal Moraine Arc** | `level-3917-na3-ring-moraine.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 42 | **Rock Glacier Tongue** | `level-3920-na3-rock-glacier-tongue.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 43 | **Spring-Fed Travertine Terraces** | `level-3922-na3-travertine-terraces.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 44 | **Cliff-Foot Debris Cone** | `level-3925-na3-cliff-debris-cone.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 45 | **Snow Crescent Behind a Rock** | `level-3926-na4-snow-crescent-behind-rock.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %96 | Easy |
| 46 | **Desert Varnish on Stone Islands** | `level-3927-na4-dark-desert-varnish.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %96 | Easy |
| 47 | **Crescent Oxbow Lake** | `level-3929-na4-oxbow-lake-cutoff.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %96 | Easy |
| 48 | **Underwater Pillow Lavas** | `level-3930-na4-underwater-pillow-lavas.level.json` | 48×36 | 1728 | 11 | all | 5 | 60 | %96 | Easy |
| 49 | **Horseshoe Glacial Cirque** | `level-3931-na4-glacial-cirque.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 50 | **Sandstone Cross-Bedding** | `level-3933-na4-sandstone-cross-beds.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 51 | **Branched Fulgurite in Dark Sand** | `level-5667-na5-fulgurite-dark-sand.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 52 | **Soil Rings in a Circular Sinkhole** | `level-5668-na5-sinkhole-soil-rings.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %96 | Easy |
| 53 | **Tombolo Linking Island and Coast** | `level-5669-na5-tombolo-sand-link.level.json` | 48×36 | 1728 | 10 | all | 5 | 59 | %96 | Easy |
| 54 | **Braided River around Gravel Bars** | `level-5670-na5-braided-river-bars.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %96 | Easy |
| 55 | **Glowing Mycelium Around a Log** | `level-5671-na5-glowing-mycelium.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 56 | **Wind-Exposed Desert Pavement** | `level-5672-na5-desert-stone-pavement.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 57 | **Rocky Karst Spring Fan** | `level-7930-na6-karst-spring-fan.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 58 | **Sea Stack and Foam Ring** | `level-7931-na6-sea-stack-foam-ring.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 59 | **Esker Ridge Across the Plain** | `level-7932-na6-esker-gravel-snake.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 60 | **River Rock Pothole with a Pebble** | `level-7933-na6-river-rock-pothole.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 61 | **Lake Ice-Push Ridge** | `level-7937-na6-ice-push-lake-ridge.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 62 | **Marsh Channel and Natural Levees** | `level-7938-na6-marsh-channel-natural-levees.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 63 | **Waterfall** | `level-2522-nature-waterfall.level.json` | 44×36 | 1584 | 6 | all | 5 | 56 | %92 | Easy |
| 64 | **Iceberg** | `level-2523-nature-iceberg.level.json` | 44×36 | 1584 | 6 | all | 5 | 56 | %92 | Easy |
| 65 | **Wave-Cut Platform** | `level-3909-nature-wave-cut-platform.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %92 | Easy |
| 66 | **Sandstone Tafoni Cavities** | `level-3916-na3-sandstone-tafoni.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %92 | Easy |
| 67 | **Tulip** | `level-26-tulip.level.json` | 34×44 | 1496 | 8 | all | 5 | 65 | %88 | Medium |
| 68 | **Cave** | `level-2524-nature-cave.level.json` | 44×36 | 1584 | 5 | all | 5 | 57 | %88 | Medium |
| 69 | Mushroom | `level-02-mushroom.level.json` | 36×36 | 1296 | 6 | bottom | 5 | 61 | %83 | Medium |
| 70 | **Acorn** | `level-2525-nature-acorn.level.json` | 44×36 | 1584 | 7 | all | 5 | 59 | %83 | Medium |
| 71 | Cactus | `level-06-cactus.level.json` | 40×43 | 1720 | 6 | bottom | 5 | 72 | %79 | Medium |
| 72 | **Pinecone** | `level-2526-nature-pinecone.level.json` | 44×36 | 1584 | 6 | all | 5 | 58 | %79 | Medium |
| 73 | **Pine Tree** | `level-27-pine-tree.level.json` | 40×46 | 1840 | 7 | bottom | 5 | 67 | %75 | Medium |
| 74 | **Cocoon** | `level-2527-nature-cocoon.level.json` | 44×36 | 1584 | 7 | all | 5 | 67 | %71 | Medium |
| 75 | **Oasis** | `level-2528-nature-oasis.level.json` | 44×36 | 1584 | 7 | all | 5 | 66 | %71 | Medium |
| 76 | **Hot Spring** | `level-2529-nature-hot-spring.level.json` | 44×36 | 1584 | 7 | all | 5 | 65 | %67 | Medium |
| 77 | **Tree Stump** | `level-2530-nature-tree-stump.level.json` | 44×36 | 1584 | 7 | all | 5 | 67 | %62 | Hard |
| 78 | **Geode** | `level-2531-nature-geode.level.json` | 44×36 | 1584 | 7 | all | 5 | 65 | %62 | Hard |
| 79 | **Rainbow** | `level-28-rainbow.level.json` | 48×30 | 1440 | 9 | bottom | 5 | 67 | %58 | Hard |
| 80 | **Pebbles** | `level-2532-nature-pebbles.level.json` | 44×36 | 1584 | 8 | all | 5 | 71 | %58 | Hard |
| 81 | Sunset | `level-03-sunset.level.json` | 36×36 | 1296 | 6 | bottom | 5 | 49 | %54 | Hard |
| 82 | Ringed Planet | `level-04-ringed-planet.level.json` | 46×46 | 2116 | 6 | bottom | 5 | 66 | %50 | Hard |
| 83 | **Honeycomb** | `level-2533-nature-honeycomb.level.json` | 44×36 | 1584 | 8 | all | 5 | 66 | %46 | Hard |
| 84 | **Sunflower** | `level-29-sunflower.level.json` | 36×46 | 1656 | 8 | bottom | 5 | 68 | %42 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Early Car with Side-Hinged Bonnet, Classic Sedan with
  Fender-Mounted Spare, Sedan with a Reverse-Rake Rear Window, Pillarless Four-Door Two-Tone Hardtop, City Car with a
  Forward-Folding Canvas Roof, Rear Seat with an Underfloor Engine, Long Bonnet with Exposed Side Exhausts,
  Homologation Coupe with Split Bumper, Fifties Car with Horizontal Tailfins, Classic Japanese Coupe with Fender
  Mirrors), `LevelsToBeAdded/`'daki `active-theme-expansion-5/cars/` paketinden; dosyaları raftakilerden sonraki
  numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %96–%88); eski bölümlerin dosyaları
  ve kendi aralarındaki sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (City Car with Forward-Sliding Door, Classic Car with
  Three-Part Rear Glass, Saloon with a Half Rear Fender Skirt, Rear-Engine Coupe with Exposed Radiator, Electric City
  Car with Colored Cabin Trim, Hidden Headlamps Open and Closed, Classic Coupe with Open Rumble Seat, Cutback Coupe
  with a Low Hatch Seam, Picnic Car with Raised Roof Hatch, Family Car with Split Front Lights),
  `LevelsToBeAdded/`'daki `active-theme-expansion-6/cars/` paketinden; dosyaları raftakilerden sonraki numaralarla.
  Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%92); eski bölümlerin dosyaları ve kendi
  aralarındaki sıraları değişmedi. Tema artık 84 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | Car | `level-12-car.level.json` | 46×28 | 1288 | 11 | all | 5 | 71 | %100 | Easy |
| 2 | **Scooter** | `level-30-scooter.level.json` | 40×30 | 1200 | 9 | all | 5 | 63 | %100 | Easy |
| 3 | **Short-Wheelbase Car with Forward-Opening Doors** | `level-3955-ca3-short-wheelbase-forward-doors.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %100 | Easy |
| 4 | **City Car with Forward-Sliding Door** | `level-7939-ca6-forward-sliding-city-door.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %100 | Easy |
| 5 | **Saloon with a Half Rear Fender Skirt** | `level-7941-ca6-rear-fender-skirt.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %100 | Easy |
| 6 | Bus | `level-13-bus.level.json` | 48×30 | 1440 | 10 | sides | 5 | 62 | %96 | Easy |
| 7 | **Dune Buggy** | `level-2534-vehicle-dune-buggy.level.json` | 48×48 | 2304 | 7 | all | 5 | 73 | %96 | Easy |
| 8 | **City Microcar** | `level-3326-vehicle-city-microcar.level.json` | 48×48 | 2304 | 9 | all | 5 | 72 | %96 | Easy |
| 9 | **Gullwing Coupe** | `level-3936-vehicle-gullwing-coupe.level.json` | 48×36 | 1728 | 13 | all | 5 | 65 | %96 | Easy |
| 10 | **Fastback Coupe** | `level-3937-vehicle-fastback-coupe.level.json` | 48×36 | 1728 | 14 | all | 5 | 66 | %96 | Easy |
| 11 | **Pop-Up Headlight Sports Car** | `level-3938-vehicle-popup-headlight-sportscar.level.json` | 48×36 | 1728 | 12 | all | 5 | 74 | %96 | Easy |
| 12 | **Targa-Top Sports Car** | `level-3939-vehicle-targa-sportscar.level.json` | 48×36 | 1728 | 14 | all | 5 | 67 | %96 | Easy |
| 13 | **Panoramic Roof EV Hatchback** | `level-3940-vehicle-glass-roof-ev-hatchback.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 14 | **Open-Top Beach Van** | `level-3941-vehicle-open-top-beach-van.level.json` | 48×36 | 1728 | 14 | all | 5 | 70 | %96 | Easy |
| 15 | **Car with Roof-Rack Skis** | `level-3942-vehicle-ski-roof-car.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 16 | **Teardrop Car with Skirted Wheels** | `level-3946-ca3-teardrop-fender-car.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 17 | **Exposed Engine Hot Rod** | `level-3947-ca3-exposed-engine-hot-rod.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 18 | **Front-Entry Cabin Car** | `level-3948-ca3-front-entry-cabin-car.level.json` | 48×36 | 1728 | 12 | all | 5 | 64 | %96 | Easy |
| 19 | **Split Rear Window Sports Coupe** | `level-3949-ca3-split-rear-window-coupe.level.json` | 48×36 | 1728 | 13 | all | 5 | 71 | %96 | Easy |
| 20 | **Slide-Out Camp Kitchen Car** | `level-3950-ca3-camp-kitchen-car.level.json` | 48×36 | 1728 | 13 | all | 5 | 66 | %96 | Easy |
| 21 | **Salt-Flat Streamliner** | `level-3951-ca3-salt-flat-streamliner.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 22 | **Vintage Half-Track Car** | `level-3952-ca3-vintage-half-track.level.json` | 48×36 | 1728 | 14 | all | 5 | 68 | %96 | Easy |
| 23 | **Tandem Two-Seat Car** | `level-3953-ca3-tandem-two-seat-car.level.json` | 48×36 | 1728 | 14 | all | 5 | 72 | %96 | Easy |
| 24 | **Exoskeleton Track Car** | `level-3954-ca3-exoskeleton-track-car.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 25 | **EV Cutaway with a Sliding Battery Tray** | `level-3957-ca4-sliding-ev-battery-tray.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 26 | **Off-Road Wagon with Split Tailgate** | `level-3958-ca4-split-tailgate-wagon.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 27 | **City EV with Reversible Rear Seats** | `level-3959-ca4-reversible-ev-rear-seats.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %96 | Easy |
| 28 | **Rally Car with Roof Spare-Wheel Cradle** | `level-3960-ca4-rally-roof-spare-cradle.level.json` | 48×36 | 1728 | 13 | all | 5 | 70 | %96 | Easy |
| 29 | **Bidirectional Driver Cabin Concept** | `level-3961-ca4-two-way-driver-cabin.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 30 | **Open Barchetta with Twin Racing Screens** | `level-3962-ca4-barchetta-twin-racing-screens.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %96 | Easy |
| 31 | **Low-Floor Car with Side Platform** | `level-3963-ca4-low-floor-access-platform.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %96 | Easy |
| 32 | **Liftback with a Raised Rear Hatch** | `level-3964-ca4-raised-liftback-hatch.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 33 | **Early Car with Side-Hinged Bonnet** | `level-5676-ca5-side-hinged-bonnet.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 34 | **Classic Sedan with Fender-Mounted Spare** | `level-5677-ca5-fender-mounted-spare.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 35 | **Sedan with a Reverse-Rake Rear Window** | `level-5678-ca5-reverse-rake-rear-window.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 36 | **Pillarless Four-Door Two-Tone Hardtop** | `level-5679-ca5-pillarless-two-tone-hardtop.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 37 | **City Car with a Forward-Folding Canvas Roof** | `level-5680-ca5-forward-folding-canvas-roof.level.json` | 48×36 | 1728 | 14 | all | 5 | 70 | %96 | Easy |
| 38 | **Rear Seat with an Underfloor Engine** | `level-5681-ca5-rear-seat-engine-cutaway.level.json` | 48×36 | 1728 | 13 | all | 5 | 66 | %96 | Easy |
| 39 | **Long Bonnet with Exposed Side Exhausts** | `level-5682-ca5-exposed-side-exhausts.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 40 | **Fifties Car with Horizontal Tailfins** | `level-5684-ca5-horizontal-tailfins.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 41 | **Classic Japanese Coupe with Fender Mirrors** | `level-5685-ca5-fender-mirror-coupe.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 42 | **Classic Car with Three-Part Rear Glass** | `level-7940-ca6-three-piece-rear-glass.level.json` | 48×36 | 1728 | 14 | all | 5 | 69 | %96 | Easy |
| 43 | **Rear-Engine Coupe with Exposed Radiator** | `level-7942-ca6-rear-engine-exposed-radiator.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %96 | Easy |
| 44 | **Hidden Headlamps Open and Closed** | `level-7944-ca6-hidden-headlamp-sedan-pair.level.json` | 48×36 | 1728 | 11 | all | 5 | 62 | %96 | Easy |
| 45 | **Classic Coupe with Open Rumble Seat** | `level-7945-ca6-rumble-seat-open-coupe.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %96 | Easy |
| 46 | **Cutback Coupe with a Low Hatch Seam** | `level-7946-ca6-cutback-city-coupe-hatch.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 47 | **Picnic Car with Raised Roof Hatch** | `level-7947-ca6-picnic-car-upright-hatch-canopy.level.json` | 48×36 | 1728 | 13 | all | 5 | 65 | %96 | Easy |
| 48 | **Family Car with Split Front Lights** | `level-7948-ca6-split-front-family-car.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 49 | **Taxi** | `level-31-taxi.level.json` | 44×28 | 1232 | 8 | all | 5 | 57 | %92 | Easy |
| 50 | **Snowmobile** | `level-2535-vehicle-snowmobile.level.json` | 48×48 | 2304 | 10 | all | 5 | 70 | %92 | Easy |
| 51 | **EV Front Trunk** | `level-3943-vehicle-ev-front-trunk.level.json` | 48×36 | 1728 | 14 | all | 5 | 72 | %92 | Easy |
| 52 | **Short-Bed Crew-Cab Pickup** | `level-3945-vehicle-short-bed-crew-cab.level.json` | 48×36 | 1728 | 13 | all | 5 | 75 | %92 | Easy |
| 53 | **Touring Car with a Vertical Rear Spare** | `level-3956-ca4-rear-spare-touring-car.level.json` | 48×36 | 1728 | 12 | all | 6 | 70 | %92 | Easy |
| 54 | **Electric City Car with Colored Cabin Trim** | `level-7943-ca6-electric-city-car-colored-trim.level.json` | 48×36 | 1728 | 10 | all | 5 | 54 | %92 | Easy |
| 55 | **Quad Bike** | `level-2536-vehicle-quad-bike.level.json` | 48×48 | 2304 | 7 | all | 5 | 63 | %88 | Medium |
| 56 | **Jeep** | `level-2537-vehicle-jeep.level.json` | 48×48 | 2304 | 8 | all | 5 | 74 | %88 | Medium |
| 57 | **Test Car with a Roof Observation Bubble** | `level-3965-ca4-roof-observation-bubble.level.json` | 48×36 | 1728 | 8 | all | 5 | 61 | %88 | Medium |
| 58 | **Homologation Coupe with Split Bumper** | `level-5683-ca5-split-bumper-air-intakes.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %88 | Medium |
| 59 | **Mail Truck** | `level-2538-vehicle-mail-truck.level.json` | 48×48 | 2304 | 8 | all | 5 | 66 | %83 | Medium |
| 60 | **School Bus** | `level-2539-vehicle-school-bus.level.json` | 48×48 | 2304 | 8 | all | 5 | 66 | %83 | Medium |
| 61 | **Glass Canopy Ceremonial Car** | `level-3944-vehicle-glass-canopy-ceremonial-car.level.json` | 48×36 | 1728 | 13 | all | 5 | 71 | %83 | Medium |
| 62 | **Tractor** | `level-32-tractor.level.json` | 44×34 | 1496 | 9 | sides | 5 | 70 | %79 | Medium |
| 63 | **Tanker Truck** | `level-2540-vehicle-tanker-truck.level.json` | 48×48 | 2304 | 8 | sides | 5 | 62 | %79 | Medium |
| 64 | **Double-Decker Bus** | `level-2541-vehicle-double-decker-bus.level.json` | 48×48 | 2304 | 8 | all | 5 | 59 | %75 | Medium |
| 65 | **Golf Cart** | `level-2542-vehicle-golf-cart.level.json` | 48×48 | 2304 | 8 | all | 5 | 70 | %75 | Medium |
| 66 | Rocket | `level-07-rocket.level.json` | 39×46 | 1794 | 6 | bottom | 5 | 65 | %71 | Medium |
| 67 | **Vintage Car** | `level-2543-vehicle-vintage-car.level.json` | 48×48 | 2304 | 8 | all | 5 | 70 | %71 | Medium |
| 68 | **Classic Station Wagon** | `level-3327-vehicle-classic-station-wagon.level.json` | 48×48 | 2304 | 9 | all | 5 | 65 | %71 | Medium |
| 69 | **Street Sweeper** | `level-2544-vehicle-street-sweeper.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 66 | %67 | Medium |
| 70 | **Limousine** | `level-2545-vehicle-limousine.level.json` | 48×48 | 2304 | 9 | all | 5 | 77 | %67 | Medium |
| 71 | **Ice Cream Truck** | `level-2546-vehicle-ice-cream-truck.level.json` | 48×48 | 2304 | 9 | all | 5 | 68 | %62 | Hard |
| 72 | **Sidecar Motorcycle** | `level-3328-vehicle-sidecar-motorcycle.level.json` | 48×48 | 2304 | 9 | all | 5 | 66 | %62 | Hard |
| 73 | **Fire Truck** | `level-33-fire-truck.level.json` | 50×30 | 1500 | 11 | bottom | 5 | 60 | %58 | Hard |
| 74 | **Tow Truck** | `level-2547-vehicle-tow-truck.level.json` | 48×48 | 2304 | 9 | all | 5 | 73 | %58 | Hard |
| 75 | **Convertible** | `level-2548-vehicle-convertible.level.json` | 48×48 | 2304 | 10 | bottom | 5 | 63 | %54 | Hard |
| 76 | **Racing Service Van** | `level-3329-vehicle-racing-service-van.level.json` | 48×48 | 2304 | 9 | sides | 5 | 73 | %54 | Hard |
| 77 | **Car Transporter** | `level-2549-vehicle-car-transporter.level.json` | 48×48 | 2304 | 11 | all | 5 | 73 | %50 | Hard |
| 78 | **Long-Nose Semi** | `level-3330-vehicle-long-nose-semi.level.json` | 48×48 | 2304 | 9 | all | 5 | 66 | %50 | Hard |
| 79 | **Pickup and Trailer** | `level-3331-vehicle-pickup-and-trailer.level.json` | 48×48 | 2304 | 9 | sides | 5 | 68 | %46 | Hard |
| 80 | **Road Line Painter** | `level-3332-vehicle-road-line-painter.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 69 | %46 | Hard |
| 81 | **Race Car** | `level-34-race-car.level.json` | 50×28 | 1400 | 10 | bottom | 5 | 69 | %42 | Expert |
| 82 | **Three-Wheel Delivery Truck** | `level-3333-vehicle-three-wheel-delivery-truck.level.json` | 48×48 | 2304 | 10 | sides | 5 | 73 | %42 | Expert |
| 83 | **Amphibious Car** | `level-3334-vehicle-amphibious-car.level.json` | 48×48 | 2304 | 9 | bottom | 5 | 74 | %38 | Expert |
| 84 | **Single-Cab Track Maintainer** | `level-3335-vehicle-single-cab-track-maintainer.level.json` | 48×48 | 2304 | 9 | bottom | 5 | 72 | %33 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Coin-Toss Probabilities Summing to One, Five Equal Steps
  Between 3 and 8, Three-Value Moving Average Window, Five Evenly Spaced Dot-Plot Values, Quarter, Half and Whole on a
  Shared Scale, Three Fractions in Equal Rings, One-to-One Arrow Mapping, Two Permutations of Three Colored Cards, Odd
  L of Consecutive Squares, Negative Slope with Rise and Run), `LevelsToBeAdded/`'daki
  `active-theme-expansion-5/math/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%92); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Catalan Staircase Paths, Euclidean Tiling of a 13 by 8
  Rectangle, Natural Log Curve and Two Tangents, Two Dice Sums Along Diagonals, Scatter Plot and a Mean Shift, Three
  to Two in Two Equal Rows, Minimum Spanning Tree with Short Edges, Set Difference as a Left Crescent, Equal Area
  under an Inverse Curve, Sliding Window with Three Weights), `LevelsToBeAdded/`'daki `active-theme-expansion-6/math/`
  paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma
  oranları %100–%71); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 84 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Plus** | `level-65-math-plus.level.json` | 40×40 | 1600 | 4 | all | 5 | 70 | %100 | Easy |
| 2 | **Less Than or Equal** | `level-3357-math-less-than-or-equal.level.json` | 40×40 | 1600 | 4 | all | 5 | 71 | %100 | Easy |
| 3 | **Proportional To** | `level-3359-math-proportional-to.level.json` | 40×40 | 1600 | 4 | all | 5 | 68 | %100 | Easy |
| 4 | **Union** | `level-3363-math-union.level.json` | 40×40 | 1600 | 4 | all | 5 | 72 | %100 | Easy |
| 5 | **Subset** | `level-3364-math-subset.level.json` | 40×40 | 1600 | 4 | all | 5 | 67 | %100 | Easy |
| 6 | **Logical Not** | `level-3365-math-logical-not.level.json` | 40×40 | 1600 | 4 | all | 5 | 68 | %100 | Easy |
| 7 | **Five Evenly Spaced Dot-Plot Values** | `level-5709-ma5-five-symmetric-dot-plot.level.json` | 48×36 | 1728 | 7 | all | 5 | 73 | %100 | Easy |
| 8 | **Catalan Staircase Paths** | `level-7969-ma6-catalan-paths-diagonal-boundary.level.json` | 48×36 | 1728 | 7 | all | 5 | 71 | %100 | Easy |
| 9 | **Minus** | `level-66-math-minus.level.json` | 40×40 | 1600 | 2 | all | 5 | 52 | %96 | Easy |
| 10 | **Therefore** | `level-2550-math-therefore.level.json` | 40×40 | 1600 | 4 | all | 5 | 62 | %96 | Easy |
| 11 | **Greater Than or Equal** | `level-3356-math-greater-than-or-equal.level.json` | 40×40 | 1600 | 4 | all | 5 | 57 | %96 | Easy |
| 12 | **Cube Root** | `level-3358-math-cube-root.level.json` | 40×40 | 1600 | 4 | all | 5 | 59 | %96 | Easy |
| 13 | **Product Operator** | `level-3360-math-product.level.json` | 40×40 | 1600 | 4 | all | 5 | 59 | %96 | Easy |
| 14 | **Element Of** | `level-3361-math-element-of.level.json` | 40×40 | 1600 | 4 | all | 5 | 54 | %96 | Easy |
| 15 | **Intersection** | `level-3362-math-intersection.level.json` | 40×40 | 1600 | 4 | all | 5 | 59 | %96 | Easy |
| 16 | **Absolute Value Bars** | `level-4126-math-absolute-value.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 17 | **Per Mille Sign** | `level-4127-math-per-mille.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 18 | **Nabla** | `level-4128-math-nabla.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %96 | Easy |
| 19 | **Partial Derivative** | `level-4129-math-partial-derivative.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %96 | Easy |
| 20 | **Floor and Ceiling Brackets** | `level-4130-math-floor-ceiling.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %96 | Easy |
| 21 | **Universal Quantifier** | `level-4131-math-for-all.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %96 | Easy |
| 22 | **Existential Quantifier** | `level-4132-math-there-exists.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %96 | Easy |
| 23 | **Directed Vector Arrow** | `level-4134-math-directed-vector.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %96 | Easy |
| 24 | **Coordinate Plane Parabola** | `level-4135-math-coordinate-parabola.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 25 | **Function Composition Circle** | `level-4136-ma3-function-composition.level.json` | 48×36 | 1728 | 8 | all | 5 | 59 | %96 | Easy |
| 26 | **Open and Closed Points on a Piecewise Graph** | `level-4139-ma3-piecewise-open-closed.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %96 | Easy |
| 27 | **A Linear Equation on a Balanced Scale** | `level-4141-ma3-linear-equation-balance.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 28 | **Two Equal Manhattan Paths** | `level-4142-ma3-manhattan-equal-paths.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 29 | **Area Rectangles Under a Curve** | `level-4143-ma3-area-rectangles.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %96 | Easy |
| 30 | **Forked Probability Tree** | `level-4144-ma3-forked-probability-tree.level.json` | 48×36 | 1728 | 12 | all | 6 | 71 | %96 | Easy |
| 31 | **Equal-Area Histogram Bars** | `level-4145-ma3-equal-area-histogram.level.json` | 48×36 | 1728 | 13 | all | 5 | 72 | %96 | Easy |
| 32 | **Ten Modulo Seven on a Clock** | `level-4147-ma4-clock-mod-seven.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 33 | **Quartiles and a Median in a Box Plot** | `level-4148-ma4-quartile-box-plot.level.json` | 48×36 | 1728 | 11 | all | 5 | 61 | %96 | Easy |
| 34 | **Color-Linked Fibonacci Pair Sums** | `level-4149-ma4-fibonacci-pair-sum.level.json` | 48×36 | 1728 | 9 | all | 5 | 61 | %96 | Easy |
| 35 | **Two-by-Two Identity Matrix** | `level-4150-ma4-identity-matrix-two.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 36 | **Three Stages of Triangular Numbers** | `level-4151-ma4-triangular-number-dots.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 37 | **Exponential versus Linear Growth** | `level-4153-ma4-exponential-linear-curves.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %96 | Easy |
| 38 | **Closed Walk in a Directed Graph** | `level-4154-ma4-directed-closed-cycle.level.json` | 48×36 | 1728 | 7 | all | 5 | 67 | %96 | Easy |
| 39 | **Reflection Across a Paper Fold** | `level-4155-ma4-dashed-fold-reflection.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 40 | **Coin-Toss Probabilities Summing to One** | `level-5706-ma5-coin-toss-probability-bars.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %96 | Easy |
| 41 | **Three-Value Moving Average Window** | `level-5708-ma5-three-value-moving-window.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %96 | Easy |
| 42 | **Quarter, Half and Whole on a Shared Scale** | `level-5710-ma5-quarter-half-whole-strips.level.json` | 48×36 | 1728 | 8 | all | 5 | 74 | %96 | Easy |
| 43 | **Three Fractions in Equal Rings** | `level-5711-ma5-three-equal-ring-fractions.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %96 | Easy |
| 44 | **One-to-One Arrow Mapping** | `level-5712-ma5-one-to-one-mapping.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %96 | Easy |
| 45 | **Two Permutations of Three Colored Cards** | `level-5713-ma5-two-card-permutations.level.json` | 48×36 | 1728 | 7 | all | 5 | 66 | %96 | Easy |
| 46 | **Odd L of Consecutive Squares** | `level-5714-ma5-odd-square-difference.level.json` | 48×36 | 1728 | 7 | all | 5 | 60 | %96 | Easy |
| 47 | **Negative Slope with Rise and Run** | `level-5715-ma5-negative-slope-rise-run.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %96 | Easy |
| 48 | **Euclidean Tiling of a 13 by 8 Rectangle** | `level-7970-ma6-euclid-thirteen-by-eight-squares.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 49 | **Natural Log Curve and Two Tangents** | `level-7971-ma6-natural-logarithm-tangents.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %96 | Easy |
| 50 | **Scatter Plot and a Mean Shift** | `level-7973-ma6-scatter-outlier-moving-mean.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 51 | **Three to Two in Two Equal Rows** | `level-7974-ma6-three-to-two-equal-grids.level.json` | 48×36 | 1728 | 6 | all | 5 | 57 | %96 | Easy |
| 52 | **Minimum Spanning Tree with Short Edges** | `level-7975-ma6-minimum-spanning-tree-short-edges.level.json` | 48×36 | 1728 | 7 | all | 5 | 72 | %96 | Easy |
| 53 | **Equal Area under an Inverse Curve** | `level-7977-ma6-inverse-proportion-equal-rectangles.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %96 | Easy |
| 54 | **Sliding Window with Three Weights** | `level-7978-ma6-three-weight-moving-convolution.level.json` | 48×36 | 1728 | 8 | all | 6 | 63 | %96 | Easy |
| 55 | **Times** | `level-67-math-times.level.json` | 40×40 | 1600 | 4 | all | 5 | 68 | %92 | Easy |
| 56 | **Plus-Minus** | `level-2551-math-plus-minus.level.json` | 40×40 | 1600 | 4 | all | 5 | 62 | %92 | Easy |
| 57 | **Disjoint Prime-Factor Sets** | `level-4140-ma3-coprime-factors.level.json` | 48×36 | 1728 | 13 | all | 6 | 68 | %92 | Easy |
| 58 | **Four Areas in a Binomial Product** | `level-4146-ma4-binomial-product-areas.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %92 | Easy |
| 59 | **Five Equal Steps Between 3 and 8** | `level-5707-ma5-five-equal-number-line-steps.level.json` | 48×36 | 1728 | 6 | all | 5 | 72 | %92 | Easy |
| 60 | **Set Difference as a Left Crescent** | `level-7976-ma6-set-difference-left-crescent.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %92 | Easy |
| 61 | **Divide** | `level-68-math-divide.level.json` | 40×40 | 1600 | 4 | all | 5 | 63 | %88 | Medium |
| 62 | **Not Equal** | `level-2552-math-not-equal.level.json` | 40×40 | 1600 | 4 | all | 5 | 63 | %88 | Medium |
| 63 | **Three Strokes of an Identity Sign** | `level-4137-ma3-identity-three-strokes.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %88 | Medium |
| 64 | **AND and OR Truth Tables** | `level-4152-ma4-and-or-truth-tables.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %88 | Medium |
| 65 | **Equals** | `level-69-math-equals.level.json` | 40×40 | 1600 | 4 | all | 5 | 60 | %83 | Medium |
| 66 | **Less Than** | `level-2553-math-less-than.level.json` | 40×40 | 1600 | 4 | all | 5 | 53 | %83 | Medium |
| 67 | **Odd and Even Sequences** | `level-4133-math-odd-even-sequences.level.json` | 48×36 | 1728 | 8 | all | 5 | 61 | %83 | Medium |
| 68 | **Three-Dot Because Symbol** | `level-4138-ma3-because-symbol.level.json` | 48×36 | 1728 | 13 | all | 6 | 61 | %83 | Medium |
| 69 | **Percent** | `level-70-math-percent.level.json` | 40×40 | 1600 | 4 | all | 5 | 64 | %79 | Medium |
| 70 | **Greater Than** | `level-2554-math-greater-than.level.json` | 40×40 | 1600 | 4 | all | 5 | 67 | %79 | Medium |
| 71 | **Square Root** | `level-71-math-square-root.level.json` | 40×40 | 1600 | 4 | all | 5 | 61 | %75 | Medium |
| 72 | **Fraction** | `level-2555-math-fraction.level.json` | 40×40 | 1600 | 4 | all | 5 | 59 | %75 | Medium |
| 73 | **Parentheses** | `level-2556-math-parentheses.level.json` | 40×40 | 1600 | 4 | all | 5 | 61 | %71 | Medium |
| 74 | **Approximately Equal** | `level-2557-math-approximately-equal.level.json` | 40×40 | 1600 | 4 | all | 5 | 68 | %71 | Medium |
| 75 | **Two Dice Sums Along Diagonals** | `level-7972-ma6-two-dice-diagonal-sums.level.json` | 48×36 | 1728 | 15 | all | 6 | 74 | %71 | Medium |
| 76 | **Pi** | `level-72-math-pi.level.json` | 40×40 | 1600 | 4 | all | 5 | 69 | %67 | Medium |
| 77 | **Exponent** | `level-2558-math-exponent.level.json` | 40×40 | 1600 | 4 | all | 5 | 67 | %62 | Hard |
| 78 | **Infinity** | `level-73-math-infinity.level.json` | 40×40 | 1600 | 4 | all | 5 | 63 | %58 | Hard |
| 79 | **Angle** | `level-2559-math-angle.level.json` | 40×40 | 1600 | 4 | all | 5 | 63 | %58 | Hard |
| 80 | **Factorial** | `level-2560-math-factorial.level.json` | 40×40 | 1600 | 4 | all | 5 | 68 | %54 | Hard |
| 81 | **Sigma** | `level-74-math-sigma.level.json` | 40×40 | 1600 | 4 | all | 5 | 69 | %50 | Hard |
| 82 | **Empty Set** | `level-2561-math-empty-set.level.json` | 40×40 | 1600 | 4 | all | 5 | 64 | %46 | Hard |
| 83 | **Integral** | `level-75-math-integral.level.json` | 40×40 | 1600 | 4 | bottom | 5 | 62 | %42 | Expert |
| 84 | **Derivative** | `level-76-math-derivative.level.json` | 40×40 | 1600 | 4 | all | 5 | 73 | %38 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Oblique Triangular Bipyramid, Eight-Triangle Octahedron Net,
  Diagonals from One Convex Vertex, Hexagons and Triangles of a Truncated Tetrahedron, Recoloring One of Three Rhombi,
  Opposite Angles in a Cyclic Quadrilateral, Two Trapezoids Form a Parallelogram, Star Gaps in a Regular Pentagon,
  Circular Cross-Section of a Double Cone, Interior Angles: Convex and Concave), `LevelsToBeAdded/`'daki
  `active-theme-expansion-5/geometry/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %96–%92); eski bölümlerin dosyaları ve kendi aralarındaki sıraları
  değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Cavalieri and Equal Horizontal Slices, Cube Section
  Perpendicular to its Body Diagonal, Two Tangents from One Point to a Parabola, Six Sites in a Voronoi Diagram,
  Pentagon Exterior Angles Make a Full Turn, Inscribed Sphere and Face Centers, Archimedean Spiral and Equal Radial
  Spacing, Pedal Triangle and Perpendicular Feet, Four Arcs Forming a Concave Star, Radical Axis through the Common
  Chord), `LevelsToBeAdded/`'daki `active-theme-expansion-6/geometry/` paketinden; dosyaları raftakilerden sonraki
  numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %96–%96); eski bölümlerin dosyaları
  ve kendi aralarındaki sıraları değişmedi. Tema artık 84 bölüm.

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
| 39 | **Oblique Triangular Bipyramid** | `level-5716-ge5-triangular-bipyramid-oblique.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %96 | Easy |
| 40 | **Eight-Triangle Octahedron Net** | `level-5717-ge5-eight-triangle-octahedron-net.level.json` | 48×36 | 1728 | 8 | all | 5 | 61 | %96 | Easy |
| 41 | **Diagonals from One Convex Vertex** | `level-5718-ge5-convex-polygon-diagonal-fan.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 42 | **Hexagons and Triangles of a Truncated Tetrahedron** | `level-5719-ge5-truncated-tetrahedron-faces.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %96 | Easy |
| 43 | **Recoloring One of Three Rhombi** | `level-5720-ge5-three-rhombi-in-hexagon.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %96 | Easy |
| 44 | **Opposite Angles in a Cyclic Quadrilateral** | `level-5721-ge5-cyclic-quadrilateral-opposite-angles.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %96 | Easy |
| 45 | **Two Trapezoids Form a Parallelogram** | `level-5722-ge5-trapezoids-to-parallelogram.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %96 | Easy |
| 46 | **Star Gaps in a Regular Pentagon** | `level-5723-ge5-regular-pentagon-star-gaps.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 47 | **Interior Angles: Convex and Concave** | `level-5725-ge5-convex-concave-interior-arcs.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %96 | Easy |
| 48 | **Cavalieri and Equal Horizontal Slices** | `level-7979-ge6-cavalieri-equal-slices.level.json` | 48×36 | 1728 | 8 | all | 5 | 59 | %96 | Easy |
| 49 | **Cube Section Perpendicular to its Body Diagonal** | `level-7980-ge6-body-diagonal-cube-hexagon.level.json` | 48×36 | 1728 | 7 | all | 5 | 63 | %96 | Easy |
| 50 | **Two Tangents from One Point to a Parabola** | `level-7981-ge6-two-parabola-tangents.level.json` | 48×36 | 1728 | 9 | all | 5 | 60 | %96 | Easy |
| 51 | **Six Sites in a Voronoi Diagram** | `level-7982-ge6-voronoi-six-sites.level.json` | 48×36 | 1728 | 10 | all | 5 | 59 | %96 | Easy |
| 52 | **Pentagon Exterior Angles Make a Full Turn** | `level-7983-ge6-pentagon-exterior-angles-full-turn.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 53 | **Inscribed Sphere and Face Centers** | `level-7984-ge6-cube-inscribed-sphere-contact-points.level.json` | 48×36 | 1728 | 8 | all | 5 | 61 | %96 | Easy |
| 54 | **Archimedean Spiral and Equal Radial Spacing** | `level-7985-ge6-archimedean-spiral-radial-spacing.level.json` | 48×36 | 1728 | 7 | all | 5 | 63 | %96 | Easy |
| 55 | **Pedal Triangle and Perpendicular Feet** | `level-7986-ge6-pedal-triangle-perpendicular-feet.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 56 | **Four Arcs Forming a Concave Star** | `level-7987-ge6-square-four-arcs-star.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %96 | Easy |
| 57 | **Radical Axis through the Common Chord** | `level-7988-ge6-radical-axis-common-chord.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 58 | **Triangle** | `level-79-geometry-triangle.level.json` | 40×40 | 1600 | 5 | all | 5 | 64 | %92 | Easy |
| 59 | **Trapezoid** | `level-2563-geometry-trapezoid.level.json` | 40×40 | 1600 | 5 | all | 5 | 57 | %92 | Easy |
| 60 | **Regular Dodecahedron** | `level-4156-geometry-dodecahedron.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %92 | Easy |
| 61 | **Concentric Squares** | `level-4163-geometry-concentric-squares.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %92 | Easy |
| 62 | **Stereographic Sphere Projection** | `level-4171-ge3-stereographic-sphere.level.json` | 48×36 | 1728 | 12 | all | 6 | 67 | %92 | Easy |
| 63 | **Apollonian Circle Gaps** | `level-4175-ge3-apollonian-circles.level.json` | 48×36 | 1728 | 14 | all | 5 | 74 | %92 | Easy |
| 64 | **Threefold Triskele Rotation** | `level-4177-ge4-triskele-rotation.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %92 | Easy |
| 65 | **Circular Cross-Section of a Double Cone** | `level-5724-ge5-double-cone-circular-section.level.json` | 48×36 | 1728 | 10 | all | 6 | 70 | %92 | Easy |
| 66 | **Rectangle** | `level-80-geometry-rectangle.level.json` | 40×40 | 1600 | 5 | all | 5 | 65 | %88 | Medium |
| 67 | **Parallelogram** | `level-2564-geometry-parallelogram.level.json` | 40×40 | 1600 | 5 | all | 5 | 67 | %88 | Medium |
| 68 | **Diamond** | `level-81-geometry-diamond.level.json` | 40×40 | 1600 | 5 | all | 5 | 70 | %83 | Medium |
| 69 | **Cross Shape** | `level-2565-geometry-cross-shape.level.json` | 40×40 | 1600 | 5 | all | 5 | 64 | %83 | Medium |
| 70 | **Oval** | `level-82-geometry-oval.level.json` | 40×40 | 1600 | 5 | all | 5 | 66 | %79 | Medium |
| 71 | **Heptagon** | `level-2566-geometry-heptagon.level.json` | 40×40 | 1600 | 5 | all | 5 | 71 | %79 | Medium |
| 72 | **Pentagon** | `level-83-geometry-pentagon.level.json` | 40×40 | 1600 | 5 | all | 5 | 65 | %75 | Medium |
| 73 | **Decagon** | `level-2567-geometry-decagon.level.json` | 40×40 | 1600 | 5 | all | 5 | 60 | %75 | Medium |
| 74 | **Heart Shape** | `level-2568-geometry-heart-shape.level.json` | 40×40 | 1600 | 5 | all | 5 | 63 | %71 | Medium |
| 75 | **Sphere** | `level-2569-geometry-sphere.level.json` | 40×40 | 1600 | 5 | all | 5 | 62 | %71 | Medium |
| 76 | **Hexagon** | `level-84-geometry-hexagon.level.json` | 40×40 | 1600 | 5 | all | 5 | 56 | %67 | Medium |
| 77 | **Cylinder** | `level-2570-geometry-cylinder.level.json` | 40×40 | 1600 | 5 | all | 5 | 69 | %62 | Hard |
| 78 | **Cone** | `level-2571-geometry-cone.level.json` | 40×40 | 1600 | 5 | all | 5 | 58 | %62 | Hard |
| 79 | **Octagon** | `level-85-geometry-octagon.level.json` | 40×40 | 1600 | 5 | all | 5 | 62 | %58 | Hard |
| 80 | **Triangular Prism** | `level-2572-geometry-triangular-prism.level.json` | 40×40 | 1600 | 5 | all | 5 | 63 | %54 | Hard |
| 81 | **Star** | `level-86-geometry-star.level.json` | 40×40 | 1600 | 5 | all | 5 | 72 | %50 | Hard |
| 82 | **Torus** | `level-2573-geometry-torus.level.json` | 40×40 | 1600 | 5 | all | 5 | 67 | %46 | Hard |
| 83 | **Cube** | `level-87-geometry-cube.level.json` | 40×40 | 1600 | 5 | all | 5 | 61 | %42 | Expert |
| 84 | **Pyramid** | `level-88-geometry-pyramid.level.json` | 40×40 | 1600 | 5 | all | 5 | 65 | %38 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Daphnis and the Keeler Gap Wakes, Aegaeon inside Saturn's
  G-Ring Arc, Chariklo's Two Narrow Rings, Psyche Radar-Based Shape Model, Despina and Its Shadow over Neptune,
  Methone's Smooth Egg Profile, Elongated 624 Hektor and Its Moon, Shackleton Crater's Permanent Shadow, Valles
  Marineris and Side Canyons, Occator Crater and Its Bright Salt Deposits), `LevelsToBeAdded/`'daki
  `active-theme-expansion-5/planets/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%88); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Margaret at Uranus Periapsis, Polydeuces Trailing Dione, Naiad
  Above and Below Thalassa, Sao in an Inclined Retrograde Orbit, Sedna at a Distant Elongated Orbit, Quaoar and its
  Distant Ring, Cloud Bands over Acidalia Planitia, Mercury and Rembrandt Basin Ridges, Jupiter and Its Four Galilean
  Moons, Pluto and Wright Mons Depression), `LevelsToBeAdded/`'daki `active-theme-expansion-6/planets/` paketinden;
  dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları
  %96–%96); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 84 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Sun** | `level-207-planet-sun.level.json` | 44×44 | 1936 | 6 | all | 5 | 61 | %100 | Easy |
| 2 | **Portia and Uranus's Inner Moon Group** | `level-4208-pl4-portia-inner-moon-group.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %100 | Easy |
| 3 | **Two Lobes of Pluto Moon Kerberos** | `level-4212-pl4-kerberos-two-lobes.level.json` | 48×36 | 1728 | 7 | all | 5 | 71 | %100 | Easy |
| 4 | **Daphnis and the Keeler Gap Wakes** | `level-5726-pl5-daphnis-keeler-wakes.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %100 | Easy |
| 5 | **Aegaeon inside Saturn's G-Ring Arc** | `level-5727-pl5-aegaeon-g-ring-arc.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %100 | Easy |
| 6 | **Valles Marineris and Side Canyons** | `level-5734-pl5-valles-marineris-branches.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %100 | Easy |
| 7 | **Mercury** | `level-208-planet-mercury.level.json` | 44×44 | 1936 | 5 | all | 5 | 69 | %96 | Easy |
| 8 | **Eris** | `level-2574-planet-eris.level.json` | 44×44 | 1936 | 5 | all | 5 | 59 | %96 | Easy |
| 9 | **Deimos** | `level-3376-planet-deimos.level.json` | 44×44 | 1936 | 7 | all | 5 | 70 | %96 | Easy |
| 10 | **Oberon** | `level-3377-planet-oberon.level.json` | 44×44 | 1936 | 7 | all | 5 | 73 | %96 | Easy |
| 11 | **Titania** | `level-3378-planet-titania.level.json` | 44×44 | 1936 | 7 | all | 5 | 65 | %96 | Easy |
| 12 | **Ariel** | `level-3379-planet-ariel.level.json` | 44×44 | 1936 | 7 | all | 5 | 70 | %96 | Easy |
| 13 | **Umbriel** | `level-3380-planet-umbriel.level.json` | 44×44 | 1936 | 7 | all | 5 | 63 | %96 | Easy |
| 14 | **Mimas** | `level-3381-planet-mimas.level.json` | 44×44 | 1936 | 6 | all | 5 | 65 | %96 | Easy |
| 15 | **Dione** | `level-3382-planet-dione.level.json` | 44×44 | 1936 | 6 | all | 5 | 70 | %96 | Easy |
| 16 | **Rhea** | `level-3383-planet-rhea.level.json` | 44×44 | 1936 | 6 | all | 5 | 67 | %96 | Easy |
| 17 | **Tethys** | `level-3385-planet-tethys.level.json` | 44×44 | 1936 | 7 | all | 5 | 65 | %96 | Easy |
| 18 | **Hyperion** | `level-4186-planet-hyperion.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %96 | Easy |
| 19 | **Phoebe** | `level-4187-planet-phoebe.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 20 | **Pan** | `level-4188-planet-pan.level.json` | 48×36 | 1728 | 11 | all | 5 | 62 | %96 | Easy |
| 21 | **Miranda** | `level-4189-planet-miranda.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 22 | **Puck** | `level-4190-planet-puck.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 23 | **Proteus** | `level-4191-planet-proteus.level.json` | 48×36 | 1728 | 7 | all | 5 | 61 | %96 | Easy |
| 24 | **Nereid** | `level-4192-planet-nereid.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 25 | **Vesta** | `level-4193-planet-vesta.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 26 | **Eros** | `level-4194-planet-eros.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 27 | **Atlas Equatorial Ridge** | `level-4196-pl3-atlas-equatorial-ridge.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 28 | **Janus and Epimetheus Shared Orbit** | `level-4197-pl3-janus-epimetheus-coorbit.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 29 | **Nix Irregular Profile** | `level-4198-pl3-nix-irregular-profile.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 30 | **Elongated Amalthea** | `level-4199-pl3-amalthea-profile.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 31 | **Himalia Outer Moon Diagram** | `level-4200-pl3-himalia-outer-moon.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 32 | **Cordelia Beside the Epsilon Ring** | `level-4201-pl3-cordelia-ring-edge.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 33 | **Hippocamp Orbit Diagram** | `level-4202-pl3-hippocamp-orbit-card.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 34 | **Comet 67P Double-Lobed Nucleus** | `level-4203-pl3-comet-67p-nucleus.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 35 | **Bennu Spinning-Top Profile** | `level-4204-pl3-bennu-spinning-top.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %96 | Easy |
| 36 | **Prometheus and the F Ring** | `level-4206-pl4-prometheus-f-ring.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 37 | **Metis at Jupiter's Ring Edge** | `level-4209-pl4-metis-on-jupiter-ring.level.json` | 48×36 | 1728 | 12 | all | 5 | 61 | %96 | Easy |
| 38 | **Thebe's Irregular Features** | `level-4210-pl4-irregular-thebe.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %96 | Easy |
| 39 | **Elongated Pluto Moon Hydra** | `level-4211-pl4-hydra-elongated-moon.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %96 | Easy |
| 40 | **Makemake and Its Faint Moon MK2** | `level-4213-pl4-makemake-mk2-observation.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 41 | **Ryugu's Equatorial Ridge and Boulder** | `level-4214-pl4-ryugu-ridge-boulder.level.json` | 48×36 | 1728 | 7 | all | 5 | 58 | %96 | Easy |
| 42 | **Chariklo's Two Narrow Rings** | `level-5728-pl5-chariklo-double-rings.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 43 | **Psyche Radar-Based Shape Model** | `level-5729-pl5-psyche-radar-shape.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %96 | Easy |
| 44 | **Despina and Its Shadow over Neptune** | `level-5730-pl5-despina-neptune-shadow.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 45 | **Elongated 624 Hektor and Its Moon** | `level-5732-pl5-hektor-elongated-with-moon.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %96 | Easy |
| 46 | **Shackleton Crater's Permanent Shadow** | `level-5733-pl5-shackleton-permanent-shadow.level.json` | 48×36 | 1728 | 6 | all | 5 | 59 | %96 | Easy |
| 47 | **Occator Crater and Its Bright Salt Deposits** | `level-5735-pl5-occator-salt-faculae.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %96 | Easy |
| 48 | **Margaret at Uranus Periapsis** | `level-7989-pl6-margaret-uranus-periapsis.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 49 | **Polydeuces Trailing Dione** | `level-7990-pl6-polydeuces-trailing-dione.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 50 | **Naiad Above and Below Thalassa** | `level-7991-pl6-naiad-thalassa-wave-crossings.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 51 | **Sao in an Inclined Retrograde Orbit** | `level-7992-pl6-sao-neptune-inclined-orbit.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 52 | **Sedna at a Distant Elongated Orbit** | `level-7993-pl6-sedna-elongated-orbit.level.json` | 48×36 | 1728 | 11 | all | 5 | 61 | %96 | Easy |
| 53 | **Quaoar and its Distant Ring** | `level-7994-pl6-quaoar-ring-outside-roche-limit.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %96 | Easy |
| 54 | **Cloud Bands over Acidalia Planitia** | `level-7995-pl6-acidalia-cloud-boundaries.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %96 | Easy |
| 55 | **Mercury and Rembrandt Basin Ridges** | `level-7996-pl6-mercury-rembrandt-basin.level.json` | 48×36 | 1728 | 9 | all | 5 | 74 | %96 | Easy |
| 56 | **Jupiter and Its Four Galilean Moons** | `level-7997-pl6-jupiter-galilean-scale.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 57 | **Pluto and Wright Mons Depression** | `level-7998-pl6-pluto-wright-mons.level.json` | 48×36 | 1728 | 10 | all | 5 | 59 | %96 | Easy |
| 58 | **Venus** | `level-209-planet-venus.level.json` | 44×44 | 1936 | 5 | all | 5 | 55 | %92 | Easy |
| 59 | **Haumea** | `level-2575-planet-haumea.level.json` | 44×44 | 1936 | 5 | all | 5 | 65 | %92 | Easy |
| 60 | **Iapetus** | `level-3384-planet-iapetus.level.json` | 44×44 | 1936 | 7 | all | 5 | 62 | %92 | Easy |
| 61 | **Gonggong Schematic Portrait** | `level-4205-pl3-gonggong-schematic.level.json` | 48×36 | 1728 | 13 | all | 5 | 62 | %92 | Easy |
| 62 | **Telesto Leading Tethys** | `level-4207-pl4-telesto-leading-tethys.level.json` | 48×36 | 1728 | 12 | all | 6 | 59 | %92 | Easy |
| 63 | **Earth** | `level-210-planet-earth.level.json` | 44×44 | 1936 | 6 | all | 5 | 68 | %88 | Medium |
| 64 | **Makemake** | `level-2576-planet-makemake.level.json` | 44×44 | 1936 | 5 | all | 5 | 56 | %88 | Medium |
| 65 | **Didymos and Dimorphos in Relative Scale** | `level-4215-pl4-didymos-dimorphos-scale.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %88 | Medium |
| 66 | **Methone's Smooth Egg Profile** | `level-5731-pl5-methone-smooth-egg.level.json` | 48×36 | 1728 | 8 | all | 5 | 59 | %88 | Medium |
| 67 | **Moon** | `level-211-planet-moon.level.json` | 44×44 | 1936 | 5 | all | 5 | 58 | %83 | Medium |
| 68 | **Charon** | `level-2577-planet-charon.level.json` | 44×44 | 1936 | 5 | all | 5 | 68 | %83 | Medium |
| 69 | **Quaoar** | `level-4195-planet-quaoar.level.json` | 48×36 | 1728 | 13 | all | 5 | 70 | %83 | Medium |
| 70 | **Callisto** | `level-2578-planet-callisto.level.json` | 44×44 | 1936 | 5 | all | 5 | 69 | %79 | Medium |
| 71 | **Phobos** | `level-2579-planet-phobos.level.json` | 44×44 | 1936 | 5 | all | 5 | 69 | %79 | Medium |
| 72 | **Mars** | `level-212-planet-mars.level.json` | 44×44 | 1936 | 6 | all | 5 | 66 | %75 | Medium |
| 73 | **Europa** | `level-2580-planet-europa.level.json` | 44×44 | 1936 | 5 | all | 5 | 71 | %75 | Medium |
| 74 | **Ceres** | `level-2581-planet-ceres.level.json` | 44×44 | 1936 | 6 | all | 5 | 62 | %71 | Medium |
| 75 | **Io** | `level-2582-planet-io.level.json` | 44×44 | 1936 | 6 | all | 5 | 68 | %71 | Medium |
| 76 | **Jupiter** | `level-213-planet-jupiter.level.json` | 44×44 | 1936 | 7 | all | 5 | 74 | %67 | Medium |
| 77 | **Titan** | `level-2583-planet-titan.level.json` | 44×44 | 1936 | 6 | all | 5 | 70 | %62 | Hard |
| 78 | **Triton** | `level-2584-planet-triton.level.json` | 44×44 | 1936 | 6 | all | 5 | 64 | %62 | Hard |
| 79 | **Saturn** | `level-214-planet-saturn.level.json` | 44×44 | 1936 | 7 | all | 5 | 68 | %58 | Hard |
| 80 | **Ganymede** | `level-2585-planet-ganymede.level.json` | 44×44 | 1936 | 6 | all | 5 | 58 | %54 | Hard |
| 81 | **Enceladus** | `level-2586-planet-enceladus.level.json` | 44×44 | 1936 | 7 | all | 5 | 70 | %54 | Hard |
| 82 | **Uranus** | `level-215-planet-uranus.level.json` | 44×44 | 1936 | 5 | all | 5 | 69 | %50 | Hard |
| 83 | **Neptune** | `level-216-planet-neptune.level.json` | 44×44 | 1936 | 6 | all | 5 | 69 | %42 | Expert |
| 84 | **Pluto** | `level-217-planet-pluto.level.json` | 44×44 | 1936 | 5 | all | 5 | 74 | %38 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Dutch Woonerf Entrance, British Low Emission Area Entrance,
  Canadian High-Occupancy Vehicle Lane, Australian Koala Crossing, Norwegian Chain-Fitting Bay, Scenic Lookout
  Direction Panel, Italian ZTL Access Zone, Underground Parking Availability, Swedish Snowmobile Route, French Voie
  Verte Entrance), `LevelsToBeAdded/`'daki `active-theme-expansion-5/traffic-signs/` paketinden; dosyaları
  raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%67);
  eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 147 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Italian Mandatory Roundabout, Norwegian Moose Crossing
  Warning, Turkish Priority Road Diamond, Spanish Minimum Speed Sign, American School Crossing Pentagon, Japanese Stop
  in an Inverted Triangle, German Bicycle Street Entrance, British Oncoming Traffic Priority, French Steep Descent
  Warning, Irish Railway Barrier Warning), `LevelsToBeAdded/`'daki `active-theme-expansion-6/traffic-signs/`
  paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma
  oranları %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 157 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Stop** | `level-308-sign-stop.level.json` | 40×40 | 1600 | 4 | all | 5 | 68 | %100 | Easy |
| 2 | **No Vehicles** | `level-2896-sign-no-vehicles.level.json` | 40×40 | 1600 | 4 | all | 5 | 68 | %100 | Easy |
| 3 | **Priority Road** | `level-2897-sign-priority-road.level.json` | 40×40 | 1600 | 4 | all | 5 | 68 | %100 | Easy |
| 4 | **General Danger** | `level-2898-sign-general-danger.level.json` | 40×40 | 1600 | 5 | all | 5 | 67 | %100 | Easy |
| 5 | **Crossroads** | `level-2899-sign-crossroads.level.json` | 40×40 | 1600 | 5 | all | 5 | 71 | %100 | Easy |
| 6 | **Australian Koala Crossing** | `level-5739-ts5-australian-koala-crossing.level.json` | 48×36 | 1728 | 9 | all | 5 | 75 | %100 | Easy |
| 7 | **Japanese Stop in an Inverted Triangle** | `level-8004-ts6-japanese-inverted-triangle-stop.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %100 | Easy |
| 8 | **Yield** | `level-309-sign-yield.level.json` | 40×40 | 1600 | 4 | all | 5 | 58 | %96 | Easy |
| 9 | **One Way** | `level-2587-sign-one-way.level.json` | 40×40 | 1600 | 4 | all | 5 | 61 | %96 | Easy |
| 10 | **Hospital Sign** | `level-2900-sign-hospital.level.json` | 40×40 | 1600 | 4 | all | 5 | 69 | %96 | Easy |
| 11 | **Straight Ahead Only** | `level-2901-sign-straight-ahead-only.level.json` | 40×40 | 1600 | 4 | all | 5 | 68 | %96 | Easy |
| 12 | **T-Junction** | `level-2902-sign-t-junction.level.json` | 40×40 | 1600 | 5 | all | 5 | 69 | %96 | Easy |
| 13 | **End of Loose Gravel** | `level-3386-sign-end-of-loose-gravel.level.json` | 40×40 | 1600 | 5 | all | 5 | 62 | %96 | Easy |
| 14 | **Left Lane Ends** | `level-3387-sign-left-lane-ends.level.json` | 40×40 | 1600 | 8 | all | 5 | 63 | %96 | Easy |
| 15 | **End of Road Works** | `level-3388-sign-end-of-road-works.level.json` | 40×40 | 1600 | 7 | all | 5 | 70 | %96 | Easy |
| 16 | **Emergency Escape Ramp** | `level-3389-sign-escape-ramp.level.json` | 40×40 | 1600 | 7 | all | 5 | 65 | %96 | Easy |
| 17 | **Avalanche Zone** | `level-3390-sign-avalanche-zone.level.json` | 40×40 | 1600 | 7 | all | 5 | 70 | %96 | Easy |
| 18 | **Advance Cycle Box** | `level-3391-sign-advance-cycle-box.level.json` | 40×40 | 1600 | 7 | all | 5 | 66 | %96 | Easy |
| 19 | **Motorway Diversion Board** | `level-3392-sign-motorway-diversion-board.level.json` | 40×40 | 1600 | 8 | all | 5 | 62 | %96 | Easy |
| 20 | **EV Charging Direction** | `level-3393-sign-ev-charging-direction.level.json` | 40×40 | 1600 | 9 | all | 5 | 65 | %96 | Easy |
| 21 | **Variable Speed Display** | `level-3395-sign-variable-speed-display.level.json` | 40×40 | 1600 | 8 | all | 5 | 65 | %96 | Easy |
| 22 | **Shared Cycle and Pedestrian Path** | `level-4216-sign-shared-cycle-pedestrian-path.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 23 | **Cycle Path Ends** | `level-4217-sign-cycle-path-ends.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 24 | **Accessible Ramp Direction** | `level-4218-sign-accessible-ramp-direction.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %96 | Easy |
| 25 | **Recycling Point Direction** | `level-4219-sign-recycling-point-direction.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 26 | **Rest Area Direction** | `level-4220-sign-rest-area-direction.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 27 | **Car Ferry Direction** | `level-4221-sign-car-ferry-direction.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %96 | Easy |
| 28 | **Pedestrian Zone Start** | `level-4223-sign-pedestrian-zone-start.level.json` | 48×36 | 1728 | 9 | all | 5 | 60 | %96 | Easy |
| 29 | **Park and Ride** | `level-4225-sign-park-and-ride.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %96 | Easy |
| 30 | **Amphibian Crossing** | `level-4226-ts3-frog-crossing.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 31 | **Shallow Water Crossing** | `level-4227-ts3-shallow-ford.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 32 | **Mountain Goat Crossing** | `level-4229-ts3-mountain-goat-crossing.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 33 | **Step-Free Tram Platform Direction** | `level-4230-ts3-step-free-tram-platform.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 34 | **Carpool Meeting Point** | `level-4231-ts3-carpool-meeting-point.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 35 | **Fog Following-Distance Markers** | `level-4232-ts3-fog-following-markers.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 36 | **Road Transitions to Stone Paving** | `level-4234-ts3-road-stone-paving.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %96 | Easy |
| 37 | **Emergency Phone Bay** | `level-4236-ts4-emergency-phone-bay.level.json` | 48×36 | 1728 | 7 | all | 5 | 71 | %96 | Easy |
| 38 | **Road Without a Shoulder** | `level-4237-ts4-no-shoulder-section.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %96 | Easy |
| 39 | **Blind Intersection Road Mirror** | `level-4238-ts4-blind-intersection-mirror.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 40 | **Truck Bypass at a Roundabout** | `level-4239-ts4-truck-bypass-roundabout.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %96 | Easy |
| 41 | **Cycle Bridge Direction** | `level-4240-ts4-cycle-bridge-direction.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %96 | Easy |
| 42 | **Double Bus Stop Panel** | `level-4241-ts4-double-bus-stop-panel.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %96 | Easy |
| 43 | **Drifting Sand Road Warning** | `level-4242-ts4-desert-drifting-sand.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 44 | **Multi-Track Grade Crossing** | `level-4243-ts4-multi-track-crossing.level.json` | 48×36 | 1728 | 7 | all | 5 | 60 | %96 | Easy |
| 45 | **Transit Card Top-Up Point** | `level-4244-ts4-transit-card-top-up.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 46 | **Dutch Woonerf Entrance** | `level-5736-ts5-dutch-woonerf-entry.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 47 | **Canadian High-Occupancy Vehicle Lane** | `level-5738-ts5-canadian-high-occupancy-lane.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %96 | Easy |
| 48 | **Norwegian Chain-Fitting Bay** | `level-5740-ts5-norwegian-chain-fitting-bay.level.json` | 48×36 | 1728 | 9 | all | 5 | 59 | %96 | Easy |
| 49 | **Scenic Lookout Direction Panel** | `level-5741-ts5-scenic-lookout-binocular-panel.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 50 | **Italian ZTL Access Zone** | `level-5742-ts5-italian-ztl-zone.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %96 | Easy |
| 51 | **Underground Parking Availability** | `level-5743-ts5-underground-parking-space-counts.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 52 | **French Voie Verte Entrance** | `level-5745-ts5-french-voie-verte.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %96 | Easy |
| 53 | **Italian Mandatory Roundabout** | `level-7999-ts6-italian-mandatory-roundabout.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %96 | Easy |
| 54 | **Norwegian Moose Crossing Warning** | `level-8000-ts6-norwegian-moose-warning.level.json` | 48×36 | 1728 | 8 | all | 5 | 73 | %96 | Easy |
| 55 | **Turkish Priority Road Diamond** | `level-8001-ts6-turkish-priority-road-diamond.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 56 | **Spanish Minimum Speed Sign** | `level-8002-ts6-spanish-minimum-speed-forty.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %96 | Easy |
| 57 | **American School Crossing Pentagon** | `level-8003-ts6-american-school-crossing-pentagon.level.json` | 48×36 | 1728 | 8 | all | 5 | 60 | %96 | Easy |
| 58 | **German Bicycle Street Entrance** | `level-8005-ts6-german-bicycle-street.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %96 | Easy |
| 59 | **British Oncoming Traffic Priority** | `level-8006-ts6-british-oncoming-traffic-priority.level.json` | 48×36 | 1728 | 9 | all | 5 | 58 | %96 | Easy |
| 60 | **French Steep Descent Warning** | `level-8007-ts6-french-steep-descent.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %96 | Easy |
| 61 | **Irish Railway Barrier Warning** | `level-8008-ts6-irish-railway-barrier-diamond.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %96 | Easy |
| 62 | **No Entry** | `level-310-sign-no-entry.level.json` | 40×40 | 1600 | 4 | all | 5 | 67 | %92 | Easy |
| 63 | **Dead End** | `level-2588-sign-dead-end.level.json` | 40×40 | 1600 | 5 | all | 5 | 68 | %92 | Easy |
| 64 | **Side Road** | `level-2903-sign-side-road.level.json` | 40×40 | 1600 | 5 | all | 5 | 66 | %92 | Easy |
| 65 | **No Stopping** | `level-2904-sign-no-stopping.level.json` | 40×40 | 1600 | 4 | all | 5 | 65 | %92 | Easy |
| 66 | **First Aid** | `level-2905-sign-first-aid.level.json` | 40×40 | 1600 | 5 | all | 5 | 62 | %92 | Easy |
| 67 | **Road Checkpoint Direction** | `level-3394-sign-road-checkpoint-direction.level.json` | 40×40 | 1600 | 10 | all | 5 | 64 | %92 | Easy |
| 68 | **Time Zone Border Change** | `level-4224-sign-time-zone-border.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %92 | Easy |
| 69 | **Tsunami Uphill Evacuation** | `level-4228-ts3-tsunami-uphill-evacuation.level.json` | 48×36 | 1728 | 8 | all | 6 | 62 | %92 | Easy |
| 70 | **Bicycle Repair Pump Direction** | `level-4233-ts3-bicycle-repair-pump.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %92 | Easy |
| 71 | **School Entrance Direction Panel** | `level-4245-ts4-school-entrance-direction.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %92 | Easy |
| 72 | **Parking** | `level-311-sign-parking.level.json` | 40×40 | 1600 | 4 | all | 5 | 69 | %88 | Medium |
| 73 | **No Parking** | `level-2589-sign-no-parking.level.json` | 40×40 | 1600 | 4 | all | 5 | 59 | %88 | Medium |
| 74 | **Tourist Information** | `level-2906-sign-information.level.json` | 40×40 | 1600 | 5 | all | 5 | 62 | %88 | Medium |
| 75 | **Keep Right** | `level-2907-sign-keep-right.level.json` | 40×40 | 1600 | 4 | all | 5 | 65 | %88 | Medium |
| 76 | **End of Priority Road** | `level-2908-sign-end-of-priority-road.level.json` | 40×40 | 1600 | 5 | all | 5 | 70 | %88 | Medium |
| 77 | **Time-Restricted Turn Intersection** | `level-4235-ts3-timed-turn-intersection.level.json` | 48×36 | 1728 | 11 | all | 6 | 59 | %88 | Medium |
| 78 | **Pedestrian Crossing** | `level-312-sign-pedestrian-crossing.level.json` | 40×40 | 1600 | 5 | all | 5 | 69 | %83 | Medium |
| 79 | **Narrow Road** | `level-2590-sign-narrow-road.level.json` | 40×40 | 1600 | 5 | all | 5 | 62 | %83 | Medium |
| 80 | **Minimum Speed** | `level-2909-sign-minimum-speed.level.json` | 40×40 | 1600 | 4 | all | 5 | 64 | %83 | Medium |
| 81 | **Speed Limit 30** | `level-2910-sign-speed-limit-30.level.json` | 40×40 | 1600 | 5 | all | 5 | 53 | %83 | Medium |
| 82 | **Turn Right Only** | `level-2911-sign-turn-right-only.level.json` | 40×40 | 1600 | 4 | all | 5 | 67 | %83 | Medium |
| 83 | **Speed Limit 50** | `level-313-sign-speed-limit-50.level.json` | 40×40 | 1600 | 5 | all | 5 | 65 | %79 | Medium |
| 84 | **Two-Way Traffic** | `level-2591-sign-two-way-traffic.level.json` | 40×40 | 1600 | 5 | all | 5 | 62 | %79 | Medium |
| 85 | **Ahead or Right** | `level-2912-sign-ahead-or-right.level.json` | 40×40 | 1600 | 4 | all | 5 | 66 | %79 | Medium |
| 86 | **Dangerous Bend** | `level-2913-sign-dangerous-bend.level.json` | 40×40 | 1600 | 5 | all | 5 | 59 | %79 | Medium |
| 87 | **Road Narrows Right** | `level-2914-sign-road-narrows-right.level.json` | 40×40 | 1600 | 5 | all | 5 | 74 | %79 | Medium |
| 88 | **No Left Turn** | `level-314-sign-no-left-turn.level.json` | 40×40 | 1600 | 5 | all | 5 | 60 | %75 | Medium |
| 89 | **Roundabout** | `level-2592-sign-roundabout.level.json` | 40×40 | 1600 | 4 | all | 5 | 61 | %75 | Medium |
| 90 | **Crossing Countdown** | `level-2915-sign-crossing-countdown.level.json` | 40×40 | 1600 | 4 | all | 5 | 66 | %75 | Medium |
| 91 | **Speed Bump** | `level-2916-sign-speed-bump.level.json` | 40×40 | 1600 | 5 | all | 5 | 66 | %75 | Medium |
| 92 | **Give Way to Oncoming** | `level-2917-sign-give-way-to-oncoming.level.json` | 40×40 | 1600 | 5 | all | 5 | 56 | %75 | Medium |
| 93 | **Steep Hill** | `level-2593-sign-steep-hill.level.json` | 40×40 | 1600 | 5 | all | 5 | 68 | %71 | Medium |
| 94 | **Railroad Crossing** | `level-2594-sign-railroad-crossing.level.json` | 40×40 | 1600 | 5 | all | 5 | 55 | %71 | Medium |
| 95 | **Priority over Oncoming** | `level-2918-sign-priority-over-oncoming.level.json` | 40×40 | 1600 | 5 | all | 5 | 61 | %71 | Medium |
| 96 | **Pass Either Side** | `level-2919-sign-pass-either-side.level.json` | 40×40 | 1600 | 4 | all | 5 | 59 | %71 | Medium |
| 97 | **No Right Turn** | `level-2920-sign-no-right-turn.level.json` | 40×40 | 1600 | 5 | all | 5 | 64 | %71 | Medium |
| 98 | **Swedish Snowmobile Route** | `level-5744-ts5-swedish-snowmobile-route.level.json` | 48×36 | 1728 | 6 | all | 6 | 57 | %71 | Medium |
| 99 | **No U-Turn** | `level-315-sign-no-u-turn.level.json` | 40×40 | 1600 | 5 | all | 5 | 62 | %67 | Medium |
| 100 | **Width Limit** | `level-2921-sign-width-limit.level.json` | 40×40 | 1600 | 5 | all | 5 | 73 | %67 | Medium |
| 101 | **Height Limit** | `level-2922-sign-height-limit.level.json` | 40×40 | 1600 | 5 | all | 5 | 73 | %67 | Medium |
| 102 | **Weight Limit** | `level-2923-sign-weight-limit.level.json` | 40×40 | 1600 | 5 | all | 5 | 73 | %67 | Medium |
| 103 | **Double Bend** | `level-2924-sign-double-bend.level.json` | 40×40 | 1600 | 5 | all | 5 | 65 | %67 | Medium |
| 104 | **British Low Emission Area Entrance** | `level-5737-ts5-british-low-emission-zone.level.json` | 48×36 | 1728 | 7 | all | 6 | 55 | %67 | Medium |
| 105 | **Bicycle Lane** | `level-2595-sign-bicycle-lane.level.json` | 40×40 | 1600 | 4 | all | 5 | 59 | %62 | Hard |
| 106 | **No Overtaking** | `level-2596-sign-no-overtaking.level.json` | 40×40 | 1600 | 5 | all | 5 | 64 | %62 | Hard |
| 107 | **Motorway Start** | `level-2925-sign-motorway.level.json` | 40×40 | 1600 | 4 | all | 5 | 67 | %62 | Hard |
| 108 | **End of Motorway** | `level-2926-sign-end-of-motorway.level.json` | 40×40 | 1600 | 5 | all | 5 | 68 | %62 | Hard |
| 109 | **Campsite** | `level-2927-sign-camping.level.json` | 40×40 | 1600 | 5 | all | 5 | 68 | %62 | Hard |
| 110 | **School Crossing** | `level-316-sign-school-crossing.level.json` | 40×40 | 1600 | 5 | all | 5 | 58 | %58 | Hard |
| 111 | **Gated Crossing** | `level-2928-sign-gated-crossing.level.json` | 40×40 | 1600 | 5 | all | 5 | 62 | %58 | Hard |
| 112 | **Tunnel** | `level-2929-sign-tunnel.level.json` | 40×40 | 1600 | 5 | all | 5 | 57 | %58 | Hard |
| 113 | **Low-Flying Aircraft** | `level-2930-sign-low-flying-aircraft.level.json` | 40×40 | 1600 | 5 | all | 5 | 55 | %58 | Hard |
| 114 | **End of Restrictions** | `level-2931-sign-end-of-restrictions.level.json` | 40×40 | 1600 | 4 | all | 5 | 63 | %58 | Hard |
| 115 | **Dead-End Cycle Route** | `level-4222-sign-dead-end-cycle-route.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %58 | Hard |
| 116 | **Falling Rocks** | `level-2597-sign-falling-rocks.level.json` | 40×40 | 1600 | 5 | all | 5 | 55 | %54 | Hard |
| 117 | **No Motor Vehicles** | `level-2932-sign-no-motor-vehicles.level.json` | 40×40 | 1600 | 5 | all | 5 | 63 | %54 | Hard |
| 118 | **No Buses** | `level-2933-sign-no-buses.level.json` | 40×40 | 1600 | 5 | all | 5 | 60 | %54 | Hard |
| 119 | **Length Limit** | `level-2934-sign-length-limit.level.json` | 40×40 | 1600 | 5 | all | 5 | 56 | %54 | Hard |
| 120 | **Axle Weight Limit** | `level-2935-sign-axle-weight-limit.level.json` | 40×40 | 1600 | 5 | all | 5 | 64 | %54 | Hard |
| 121 | **Slippery Road** | `level-317-sign-slippery-road.level.json` | 40×40 | 1600 | 5 | all | 5 | 73 | %50 | Hard |
| 122 | **Restaurant** | `level-2936-sign-restaurant.level.json` | 40×40 | 1600 | 5 | all | 5 | 63 | %50 | Hard |
| 123 | **Telephone Sign** | `level-2937-sign-telephone.level.json` | 40×40 | 1600 | 5 | all | 5 | 70 | %50 | Hard |
| 124 | **Icy Road** | `level-2938-sign-icy-road.level.json` | 40×40 | 1600 | 5 | all | 5 | 68 | %50 | Hard |
| 125 | **Crosswind** | `level-2939-sign-crosswind.level.json` | 40×40 | 1600 | 5 | all | 5 | 64 | %50 | Hard |
| 126 | **Deer Crossing** | `level-2598-sign-deer-crossing.level.json` | 40×40 | 1600 | 5 | all | 5 | 60 | %46 | Hard |
| 127 | **Hotel Sign** | `level-2940-sign-hotel.level.json` | 40×40 | 1600 | 5 | all | 5 | 64 | %46 | Hard |
| 128 | **Caravan Site** | `level-2941-sign-caravan-site.level.json` | 40×40 | 1600 | 5 | all | 5 | 71 | %46 | Hard |
| 129 | **Bus Stop Sign** | `level-2942-sign-bus-stop.level.json` | 40×40 | 1600 | 5 | all | 5 | 69 | %46 | Hard |
| 130 | **No Trucks** | `level-2943-sign-no-trucks.level.json` | 40×40 | 1600 | 5 | all | 5 | 61 | %46 | Hard |
| 131 | **Road Works** | `level-318-sign-road-works.level.json` | 40×40 | 1600 | 5 | all | 5 | 59 | %42 | Expert |
| 132 | **No Handcarts** | `level-2944-sign-no-handcarts.level.json` | 40×40 | 1600 | 5 | all | 5 | 61 | %42 | Expert |
| 133 | **Disabled Parking** | `level-2945-sign-disabled-parking.level.json` | 40×40 | 1600 | 4 | all | 5 | 65 | %42 | Expert |
| 134 | **Pedestrian Path** | `level-2946-sign-pedestrian-path.level.json` | 40×40 | 1600 | 4 | all | 5 | 61 | %42 | Expert |
| 135 | **No Horns** | `level-2947-sign-no-horns.level.json` | 40×40 | 1600 | 5 | all | 5 | 67 | %42 | Expert |
| 136 | **Traffic Lights** | `level-319-sign-traffic-lights.level.json` | 40×40 | 1600 | 7 | all | 5 | 67 | %38 | Expert |
| 137 | **Repair Shop** | `level-2948-sign-repair-shop.level.json` | 40×40 | 1600 | 5 | all | 5 | 65 | %38 | Expert |
| 138 | **Filling Station** | `level-2949-sign-filling-station.level.json` | 40×40 | 1600 | 5 | all | 5 | 58 | %38 | Expert |
| 139 | **Cafeteria** | `level-2950-sign-cafeteria.level.json` | 40×40 | 1600 | 5 | all | 5 | 67 | %38 | Expert |
| 140 | **Tram Stop** | `level-2951-sign-tram-stop.level.json` | 40×40 | 1600 | 5 | all | 5 | 66 | %38 | Expert |
| 141 | **End of Speed Limit** | `level-2952-sign-end-of-speed-limit.level.json` | 40×40 | 1600 | 4 | all | 5 | 70 | %33 | Expert |
| 142 | **Opening Bridge** | `level-2953-sign-opening-bridge.level.json` | 40×40 | 1600 | 5 | all | 5 | 59 | %33 | Expert |
| 143 | **Tram Crossing** | `level-2954-sign-tram-crossing.level.json` | 40×40 | 1600 | 5 | all | 5 | 68 | %33 | Expert |
| 144 | **Snow Chains** | `level-2955-sign-snow-chains.level.json` | 40×40 | 1600 | 4 | all | 5 | 58 | %33 | Expert |
| 145 | **No Pedestrian Access** | `level-2956-sign-no-pedestrians.level.json` | 40×40 | 1600 | 5 | all | 5 | 64 | %29 | Expert |
| 146 | **No Overtaking for Trucks** | `level-2957-sign-no-overtaking-trucks.level.json` | 40×40 | 1600 | 5 | all | 5 | 61 | %29 | Expert |
| 147 | **Taxi Stand** | `level-2958-sign-taxi-stand.level.json` | 40×40 | 1600 | 6 | all | 5 | 65 | %29 | Expert |
| 148 | **No Motorcycles** | `level-2959-sign-no-motorcycles.level.json` | 40×40 | 1600 | 5 | all | 5 | 61 | %29 | Expert |
| 149 | **Cattle Crossing** | `level-2960-sign-cattle-crossing.level.json` | 40×40 | 1600 | 5 | all | 5 | 69 | %29 | Expert |
| 150 | **No Tractors** | `level-2961-sign-no-tractors.level.json` | 40×40 | 1600 | 5 | all | 5 | 65 | %25 | Expert |
| 151 | **No Dangerous Goods** | `level-2962-sign-no-dangerous-goods.level.json` | 40×40 | 1600 | 6 | all | 5 | 61 | %25 | Expert |
| 152 | **Loose Gravel** | `level-2963-sign-loose-gravel.level.json` | 40×40 | 1600 | 5 | all | 5 | 65 | %25 | Expert |
| 153 | **Soft Verge** | `level-2964-sign-soft-verge.level.json` | 40×40 | 1600 | 5 | all | 5 | 66 | %25 | Expert |
| 154 | **No Cycling** | `level-2965-sign-no-bicycles.level.json` | 40×40 | 1600 | 5 | all | 5 | 60 | %21 | Expert |
| 155 | **Bridleway** | `level-2966-sign-bridleway.level.json` | 40×40 | 1600 | 4 | all | 5 | 55 | %21 | Expert |
| 156 | **Quayside** | `level-2967-sign-quayside.level.json` | 40×40 | 1600 | 5 | all | 5 | 60 | %17 | Expert |
| 157 | **Cycle Crossing** | `level-2968-sign-cycle-crossing.level.json` | 40×40 | 1600 | 5 | all | 5 | 69 | %17 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Crane-Hung Conical Concrete Bucket, Floor Seam Press with Two
  Rollers, Bridge Girder Travelling Erection Frame, Drill Core Samples in Depth Order, Microtunnelling Cutter and
  Lining Pipes, Portable Foundation Dewatering Pump, Shotcrete Spray along a Curved Tunnel Wall, Standing-Seam Roof
  Crimper, Brick Joint Finishing Roller, Four-Corner Roof Tile Pallet Grab), `LevelsToBeAdded/`'daki
  `active-theme-expansion-5/construction/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%92); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Steel Roof Truss on Low Supports, Open Column Form and Rebar
  Cage, Pile Cap and Three Concrete Supports, Braced Basement Excavation, Precast Stairs Lowered onto a Landing,
  Sliding Wall Form and Guide Rails, Composite Column Wrap and Open Corner, Concrete Boom and S-Shaped Hose, Retaining
  Wall and Drainage Section, Crane Spreader and Two Horizontal Pipes), `LevelsToBeAdded/`'daki
  `active-theme-expansion-6/construction/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 84 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Dump Truck** | `level-320-construction-dump-truck.level.json` | 48×48 | 2304 | 8 | all | 5 | 72 | %100 | Easy |
| 2 | **Plate Compactor** | `level-4249-construction-plate-compactor.level.json` | 48×36 | 1728 | 11 | all | 5 | 75 | %100 | Easy |
| 3 | **Articulated Facade Lift** | `level-4266-cn4-articulated-facade-lift.level.json` | 48×36 | 1728 | 9 | all | 5 | 74 | %100 | Easy |
| 4 | **Scissor Stone Block Grab** | `level-4269-cn4-scissor-block-grab.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %100 | Easy |
| 5 | **Shotcrete Spray along a Curved Tunnel Wall** | `level-5752-co5-shotcrete-spray-tunnel.level.json` | 48×36 | 1728 | 8 | all | 5 | 74 | %100 | Easy |
| 6 | **Brick Joint Finishing Roller** | `level-5754-co5-brick-joint-finishing-roller.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %100 | Easy |
| 7 | **Pile Cap and Three Concrete Supports** | `level-8011-co6-pile-cap-three-supports.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %100 | Easy |
| 8 | **Precast Stairs Lowered onto a Landing** | `level-8013-co6-lowered-prefab-stair.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %100 | Easy |
| 9 | **Retaining Wall and Drainage Section** | `level-8017-co6-retaining-wall-drainage-section.level.json` | 48×36 | 1728 | 10 | all | 5 | 75 | %100 | Easy |
| 10 | **Bulldozer** | `level-321-construction-bulldozer.level.json` | 48×48 | 2304 | 8 | all | 5 | 70 | %96 | Easy |
| 11 | **Hard Hat** | `level-2599-construction-hard-hat.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %96 | Easy |
| 12 | **Crawler Crane** | `level-3396-construction-crawler-crane.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 13 | **Motor Scraper** | `level-3398-construction-motor-scraper.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 14 | **Mobile Rock Crusher** | `level-3399-construction-mobile-rock-crusher.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %96 | Easy |
| 15 | **Hydraulic Concrete Wall Saw** | `level-3401-construction-hydraulic-concrete-wall-saw.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %96 | Easy |
| 16 | **Asphalt Milling Machine** | `level-3402-construction-asphalt-milling-machine.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 17 | **Ride-On Power Trowel** | `level-3403-construction-ride-on-power-trowel.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %96 | Easy |
| 18 | **Site Compressor Trailer** | `level-3404-construction-site-compressor-trailer.level.json` | 48×36 | 1728 | 11 | all | 5 | 62 | %96 | Easy |
| 19 | **Tripod Total Station** | `level-4246-construction-tripod-total-station.level.json` | 48×36 | 1728 | 15 | all | 5 | 73 | %96 | Easy |
| 20 | **Rotary Laser Level** | `level-4247-construction-rotary-laser-level.level.json` | 48×36 | 1728 | 13 | all | 5 | 66 | %96 | Easy |
| 21 | **Mini Concrete Carrier** | `level-4248-construction-mini-concrete-carrier.level.json` | 48×36 | 1728 | 13 | all | 5 | 67 | %96 | Easy |
| 22 | **Trench Compaction Roller** | `level-4250-construction-trench-roller.level.json` | 48×36 | 1728 | 12 | all | 5 | 75 | %96 | Easy |
| 23 | **Slipform Paver** | `level-4252-construction-slipform-paver.level.json` | 48×36 | 1728 | 12 | all | 5 | 65 | %96 | Easy |
| 24 | **Mortar Silo and Pump Line** | `level-4253-construction-mortar-silo-pump.level.json` | 48×36 | 1728 | 14 | all | 5 | 70 | %96 | Easy |
| 25 | **Light Panel Scaffold Cart** | `level-4254-construction-panel-scaffold-cart.level.json` | 48×36 | 1728 | 12 | all | 5 | 76 | %96 | Easy |
| 26 | **Diaphragm Wall Grab** | `level-4256-ct3-diaphragm-wall-grab.level.json` | 48×36 | 1728 | 13 | all | 5 | 58 | %96 | Easy |
| 27 | **Ribbed Steel Tunnel Portal** | `level-4257-ct3-tunnel-steel-ribs.level.json` | 48×36 | 1728 | 10 | all | 5 | 59 | %96 | Easy |
| 28 | **Temporary Sandbag Cofferdam Section** | `level-4258-ct3-sandbag-cofferdam.level.json` | 48×36 | 1728 | 13 | all | 5 | 74 | %96 | Easy |
| 29 | **Concrete Specimen Compression Press** | `level-4259-ct3-concrete-compression-press.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %96 | Easy |
| 30 | **Roof Insulation Roll Cart** | `level-4260-ct3-roof-insulation-cart.level.json` | 48×36 | 1728 | 14 | all | 5 | 71 | %96 | Easy |
| 31 | **Foundation Corner Waterstop** | `level-4261-ct3-corner-waterstop.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 32 | **Spreader Beam over a Precast Girder** | `level-4262-ct3-precast-beam-spreader.level.json` | 48×36 | 1728 | 14 | all | 5 | 76 | %96 | Easy |
| 33 | **Spiral Reinforcement Cage** | `level-4263-ct3-auger-rebar-cage.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 34 | **Temporary Underpinning Needle Beams** | `level-4264-ct3-underpinning-needle-beams.level.json` | 48×36 | 1728 | 13 | all | 5 | 78 | %96 | Easy |
| 35 | **Concrete Shell over Inflated Form** | `level-4265-ct3-inflated-form-concrete-shell.level.json` | 48×36 | 1728 | 12 | all | 5 | 65 | %96 | Easy |
| 36 | **Modular Pipe Trench Box** | `level-4267-cn4-modular-trench-box.level.json` | 48×36 | 1728 | 13 | all | 5 | 76 | %96 | Easy |
| 37 | **Bolted Formwork Corner** | `level-4268-cn4-bolted-formwork-corner.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 38 | **Mobile Panel Storage A-Frame** | `level-4270-cn4-panel-storage-a-frame.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 39 | **Wall Formwork with Opposing Tie Rods** | `level-4271-cn4-wall-formwork-tie-rods.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 40 | **Excavation Marks and Stakes** | `level-4272-cn4-excavation-paint-stakes.level.json` | 48×36 | 1728 | 8 | all | 5 | 61 | %96 | Easy |
| 41 | **Extending Corridor Scaffold** | `level-4273-cn4-telescoping-corridor-scaffold.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 42 | **Floating Floor with Felt Underlay** | `level-4274-cn4-floating-floor-felt.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 43 | **Glass Blocks in a Mortar Panel** | `level-4275-cn4-glass-block-mortar.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 44 | **Crane-Hung Conical Concrete Bucket** | `level-5746-co5-conical-crane-concrete-bucket.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 45 | **Floor Seam Press with Two Rollers** | `level-5747-co5-floor-seam-press-rollers.level.json` | 48×36 | 1728 | 11 | all | 5 | 62 | %96 | Easy |
| 46 | **Bridge Girder Travelling Erection Frame** | `level-5748-co5-bridge-girder-travelling-frame.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %96 | Easy |
| 47 | **Drill Core Samples in Depth Order** | `level-5749-co5-drill-core-sample-rack.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 48 | **Microtunnelling Cutter and Lining Pipes** | `level-5750-co5-microtunnelling-cutter-and-pipes.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 49 | **Portable Foundation Dewatering Pump** | `level-5751-co5-portable-excavation-dewatering-pump.level.json` | 48×36 | 1728 | 12 | all | 5 | 63 | %96 | Easy |
| 50 | **Standing-Seam Roof Crimper** | `level-5753-co5-standing-seam-roof-crimper.level.json` | 48×36 | 1728 | 8 | all | 5 | 61 | %96 | Easy |
| 51 | **Steel Roof Truss on Low Supports** | `level-8009-co6-steel-roof-truss-low-supports.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 52 | **Open Column Form and Rebar Cage** | `level-8010-co6-open-round-column-rebar.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %96 | Easy |
| 53 | **Braced Basement Excavation** | `level-8012-co6-basement-excavation-cross-braces.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 54 | **Sliding Wall Form and Guide Rails** | `level-8014-co6-sliding-wall-form-rails.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 55 | **Composite Column Wrap and Open Corner** | `level-8015-co6-composite-column-corner.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %96 | Easy |
| 56 | **Concrete Boom and S-Shaped Hose** | `level-8016-co6-concrete-boom-s-hose.level.json` | 48×36 | 1728 | 7 | all | 5 | 57 | %96 | Easy |
| 57 | **Crane Spreader and Two Horizontal Pipes** | `level-8018-co6-lifting-spreader-two-pipes.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %96 | Easy |
| 58 | **Road Roller** | `level-322-construction-road-roller.level.json` | 48×48 | 2304 | 8 | all | 5 | 66 | %92 | Easy |
| 59 | **Jackhammer** | `level-2600-construction-jackhammer.level.json` | 48×36 | 1728 | 6 | all | 5 | 59 | %92 | Easy |
| 60 | **Tunnel Boring Machine** | `level-3397-construction-tunnel-boring-machine.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %92 | Easy |
| 61 | **Vacuum Panel Lifter** | `level-3405-construction-vacuum-panel-lifter.level.json` | 48×36 | 1728 | 13 | all | 5 | 67 | %92 | Easy |
| 62 | **Rebar Tying Tool** | `level-4251-construction-rebar-tying-tool.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %92 | Easy |
| 63 | **Sod Roll Laying Machine** | `level-4255-construction-sod-roll-layer.level.json` | 48×36 | 1728 | 15 | all | 5 | 73 | %92 | Easy |
| 64 | **Four-Corner Roof Tile Pallet Grab** | `level-5755-co5-four-corner-roof-tile-grab.level.json` | 48×36 | 1728 | 9 | all | 5 | 57 | %92 | Easy |
| 65 | **Forklift** | `level-323-construction-forklift.level.json` | 48×48 | 2304 | 8 | all | 5 | 68 | %88 | Medium |
| 66 | **Scissor Lift** | `level-2601-construction-scissor-lift.level.json` | 48×48 | 2304 | 6 | all | 5 | 73 | %88 | Medium |
| 67 | **Cement Mixer** | `level-324-construction-cement-mixer.level.json` | 48×48 | 2304 | 8 | all | 5 | 67 | %83 | Medium |
| 68 | **Motor Grader** | `level-2602-construction-motor-grader.level.json` | 48×48 | 2304 | 8 | all | 5 | 64 | %83 | Medium |
| 69 | **Wheel Loader** | `level-325-construction-wheel-loader.level.json` | 48×48 | 2304 | 8 | all | 5 | 66 | %79 | Medium |
| 70 | **Pile Driver** | `level-2603-construction-pile-driver.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %79 | Medium |
| 71 | **Pile Load Test Press** | `level-3400-construction-pile-load-test-press.level.json` | 48×36 | 1728 | 13 | all | 5 | 61 | %79 | Medium |
| 72 | **Excavator** | `level-326-construction-excavator.level.json` | 48×48 | 2304 | 8 | sides | 5 | 62 | %75 | Medium |
| 73 | **Trencher** | `level-2604-construction-trencher.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %75 | Medium |
| 74 | **Telehandler** | `level-2605-construction-telehandler.level.json` | 48×48 | 2304 | 8 | all | 5 | 65 | %71 | Medium |
| 75 | **Concrete Pump** | `level-2606-construction-concrete-pump.level.json` | 48×48 | 2304 | 8 | all | 5 | 71 | %71 | Medium |
| 76 | **Backhoe Loader** | `level-327-construction-backhoe-loader.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %67 | Medium |
| 77 | **Drill Rig** | `level-2607-construction-drill-rig.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %62 | Hard |
| 78 | **Wrecking Ball** | `level-2608-construction-wrecking-ball.level.json` | 48×48 | 2304 | 8 | all | 5 | 71 | %62 | Hard |
| 79 | **Skid Steer** | `level-328-construction-skid-steer.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 64 | %58 | Hard |
| 80 | **Cherry Picker** | `level-2609-construction-cherry-picker.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %54 | Hard |
| 81 | **Asphalt Paver** | `level-329-construction-asphalt-paver.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 69 | %50 | Hard |
| 82 | **Scaffolding** | `level-2610-construction-scaffolding.level.json` | 48×48 | 2304 | 10 | all | 5 | 74 | %46 | Hard |
| 83 | **Mobile Crane** | `level-330-construction-mobile-crane.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 66 | %42 | Expert |
| 84 | **Tower Crane** | `level-331-construction-tower-crane.level.json` | 48×48 | 2304 | 9 | all | 5 | 70 | %38 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Ruby Seadragon with a Curling Tail, Wolf Eel at Its Rock Den,
  Red King Crab with Spiny Shell, Mandarinfish with Blue, Orange and Green Swirls, Purple Sea Pen and Its Slender
  Stalk, Mobula Ray Leaping over the Surface, Striped Marlin with Raised Dorsal Fin, Many-Armed Yellow and Pink Sun
  Star, Spider Conch with Long Shell Fingers, Sea Butterfly with Translucent Shell), `LevelsToBeAdded/`'daki
  `active-theme-expansion-5/sea-life/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%88); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Giant Clam with Turquoise Mantle, Garden Eels in a Seagrass
  Meadow, Red Scorpionfish and Dorsal Spines, Lemon Shark with Two Similar Dorsal Fins, Sea Butterfly with a Clear
  Shell, Blue Dragon Sea Slug and Cerata, Golden Jellyfish and Frilled Arms, Red-Lipped Batfish on the Sand, Black
  Coral and White Polyps, Deep-Sea Armored Shrimp and Clear Antennae), `LevelsToBeAdded/`'daki
  `active-theme-expansion-6/sea-life/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %96–%96); eski bölümlerin dosyaları ve kendi aralarındaki sıraları
  değişmedi. Tema artık 84 bölüm.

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
| 12 | **Mobula Ray Leaping over the Surface** | `level-5761-se5-mobula-surface-leap.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %100 | Easy |
| 13 | **Sea Urchin** | `level-2611-sea-urchin.level.json` | 48×48 | 2304 | 5 | all | 5 | 65 | %96 | Easy |
| 14 | **Crab** | `level-334-sea-crab.level.json` | 48×48 | 2304 | 7 | all | 5 | 64 | %96 | Easy |
| 15 | **Cuttlefish** | `level-3406-sea-cuttlefish.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 16 | **Sea Cucumber** | `level-3408-sea-sea-cucumber.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 17 | **Lionfish** | `level-3409-sea-lionfish.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 18 | **Balloon Jellyfish** | `level-3410-sea-balloon-jellyfish.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 19 | **Nautilus** | `level-3412-sea-nautilus.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 20 | **Mantis Shrimp** | `level-3413-sea-mantis-shrimp.level.json` | 48×36 | 1728 | 14 | all | 5 | 62 | %96 | Easy |
| 21 | **Sand Dollar** | `level-3414-sea-sand-dollar.level.json` | 48×36 | 1728 | 5 | all | 5 | 60 | %96 | Easy |
| 22 | **Boxfish** | `level-3415-sea-boxfish.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 23 | **Garden Eel Colony** | `level-4276-sea-garden-eel-colony.level.json` | 48×36 | 1728 | 9 | all | 5 | 59 | %96 | Easy |
| 24 | **Ocean Sunfish** | `level-4277-sea-ocean-sunfish.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 25 | **Vampire Squid** | `level-4280-sea-vampire-squid.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 26 | **Giant Deep-Sea Isopod** | `level-4282-sea-giant-deep-sea-isopod.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 27 | **Clown Triggerfish** | `level-4284-sea-clown-triggerfish.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 28 | **Pelican Eel** | `level-4285-sea-pelican-eel.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 29 | **Red-Crested Oarfish** | `level-4286-sl3-oarfish-red-crest.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 30 | **Lumpsucker Ventral Suction Disc** | `level-4287-sl3-lumpsucker-suction-disc.level.json` | 48×36 | 1728 | 14 | all | 5 | 72 | %96 | Easy |
| 31 | **Giant Clam Wavy Mantle** | `level-4289-sl3-giant-clam-mantle.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 32 | **Two-Anemone Pom-Pom Crab** | `level-4290-sl3-pom-pom-crab.level.json` | 48×36 | 1728 | 13 | all | 5 | 70 | %96 | Easy |
| 33 | **Wide-Headed Hammerhead Shark** | `level-4291-sl3-hammerhead-shark.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 34 | **Parrotfish Fused Dental Beak** | `level-4292-sl3-parrotfish-fused-beak.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 35 | **Long-Legged Japanese Spider Crab** | `level-4294-sl3-giant-spider-crab.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 36 | **Walking Batfish** | `level-4295-sl3-walking-batfish.level.json` | 48×36 | 1728 | 11 | all | 5 | 61 | %96 | Easy |
| 37 | **Red Handfish with Handlike Fins** | `level-4297-sl4-red-handfish-fins.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 38 | **Red Mullet with Two Barbels** | `level-4299-sl4-red-mullet-two-barbels.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 39 | **Spotted Flamingo Tongue Snail** | `level-4300-sl4-flamingo-tongue-mantle.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 40 | **Unicornfish with a Forehead Horn** | `level-4301-sl4-unicornfish-forehead-horn.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 41 | **Sea Grape Tunicates with Two Siphons** | `level-4303-sl4-sea-grape-two-siphons.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 42 | **Glass Squid in Transparent Profile** | `level-4305-sl4-glass-squid-gut-profile.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %96 | Easy |
| 43 | **Wolf Eel at Its Rock Den** | `level-5757-se5-wolf-eel-rock-den.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 44 | **Red King Crab with Spiny Shell** | `level-5758-se5-red-king-crab-spines.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 45 | **Mandarinfish with Blue, Orange and Green Swirls** | `level-5759-se5-mandarinfish-colored-swirls.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 46 | **Striped Marlin with Raised Dorsal Fin** | `level-5762-se5-striped-marlin-sail.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 47 | **Spider Conch with Long Shell Fingers** | `level-5764-se5-spider-strombus-shell-fingers.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 48 | **Sea Butterfly with Translucent Shell** | `level-5765-se5-sea-butterfly-translucent-shell.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 49 | **Giant Clam with Turquoise Mantle** | `level-8019-sl6-giant-clam-turquoise-mantle.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %96 | Easy |
| 50 | **Garden Eels in a Seagrass Meadow** | `level-8020-sl6-garden-eels-seagrass.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 51 | **Red Scorpionfish and Dorsal Spines** | `level-8021-sl6-red-scorpionfish-spines.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 52 | **Lemon Shark with Two Similar Dorsal Fins** | `level-8022-sl6-lemon-shark-matched-dorsal-fins.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 53 | **Sea Butterfly with a Clear Shell** | `level-8023-sl6-sea-butterfly-clear-shell.level.json` | 48×36 | 1728 | 8 | all | 5 | 57 | %96 | Easy |
| 54 | **Blue Dragon Sea Slug and Cerata** | `level-8024-sl6-blue-dragon-sea-slug-cerata.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %96 | Easy |
| 55 | **Golden Jellyfish and Frilled Arms** | `level-8025-sl6-golden-jellyfish-frilled-arms.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 56 | **Red-Lipped Batfish on the Sand** | `level-8026-sl6-red-lipped-batfish-on-sand.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 57 | **Black Coral and White Polyps** | `level-8027-sl6-black-coral-white-polyps.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %96 | Easy |
| 58 | **Deep-Sea Armored Shrimp and Clear Antennae** | `level-8028-sl6-armored-deep-sea-shrimp.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 59 | **Sea Slug** | `level-2612-sea-slug.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %92 | Easy |
| 60 | **Horseshoe Crab** | `level-3411-sea-horseshoe-crab.level.json` | 48×36 | 1728 | 10 | all | 5 | 75 | %92 | Easy |
| 61 | **Blue Rings on an Octopus** | `level-4296-sl4-blue-ringed-octopus-spots.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %92 | Easy |
| 62 | **Purple Sea Pen and Its Slender Stalk** | `level-5760-se5-purple-sea-pen-stalk.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %92 | Easy |
| 63 | **Many-Armed Yellow and Pink Sun Star** | `level-5763-se5-many-armed-sun-star.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %92 | Easy |
| 64 | **Seahorse** | `level-335-sea-seahorse.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %88 | Medium |
| 65 | **Clam** | `level-2613-sea-clam.level.json` | 48×48 | 2304 | 7 | all | 5 | 62 | %88 | Medium |
| 66 | **Ruby Seadragon with a Curling Tail** | `level-5756-se5-ruby-seadragon-tail.level.json` | 48×36 | 1728 | 13 | all | 5 | 70 | %88 | Medium |
| 67 | **Pufferfish** | `level-336-sea-pufferfish.level.json` | 48×48 | 2304 | 8 | all | 5 | 62 | %83 | Medium |
| 68 | **Manatee** | `level-2614-sea-manatee.level.json` | 48×48 | 2304 | 7 | all | 5 | 68 | %83 | Medium |
| 69 | **Octopus** | `level-337-sea-octopus.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 59 | %79 | Medium |
| 70 | **Walrus** | `level-2615-sea-walrus.level.json` | 48×48 | 2304 | 8 | all | 5 | 67 | %79 | Medium |
| 71 | **Dolphin** | `level-338-sea-dolphin.level.json` | 48×48 | 2304 | 8 | all | 5 | 74 | %75 | Medium |
| 72 | **Sea Turtle** | `level-2616-sea-turtle.level.json` | 48×48 | 2304 | 8 | all | 5 | 70 | %75 | Medium |
| 73 | **Iridescent Comb Jelly** | `level-4283-sea-iridescent-comb-jelly.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %75 | Medium |
| 74 | **Anglerfish** | `level-2617-sea-anglerfish.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 71 | %71 | Medium |
| 75 | **Swordfish** | `level-2618-sea-swordfish.level.json` | 48×48 | 2304 | 9 | all | 5 | 66 | %71 | Medium |
| 76 | **Whale** | `level-339-sea-whale.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 63 | %67 | Medium |
| 77 | **Sea Otter** | `level-2619-sea-otter.level.json` | 48×48 | 2304 | 9 | sides | 5 | 67 | %67 | Medium |
| 78 | **Sea Anemone** | `level-2620-sea-anemone.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %62 | Hard |
| 79 | **Shark** | `level-340-sea-shark.level.json` | 48×48 | 2304 | 8 | sides | 5 | 73 | %58 | Hard |
| 80 | **Hermit Crab** | `level-2621-sea-hermit-crab.level.json` | 48×48 | 2304 | 9 | sides | 5 | 74 | %58 | Hard |
| 81 | **Stingray** | `level-341-sea-stingray.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %50 | Hard |
| 82 | **Moray Eel** | `level-2622-sea-moray-eel.level.json` | 48×48 | 2304 | 9 | all | 5 | 74 | %50 | Hard |
| 83 | **Lobster** | `level-342-sea-lobster.level.json` | 48×48 | 2304 | 7 | all | 5 | 71 | %42 | Expert |
| 84 | **Squid** | `level-343-sea-squid.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 78 | %38 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Omega Centauri Globular Cluster, Saturn Nebula NGC 7009 and
  Its Knots, Bok Globule Against an Emission Nebula, Microlensing Single-Peak Light Curve, X-Ray Binary Stream and
  Accretion Disk, Solar Coronal Hole in Ultraviolet, Small Magellanic Cloud Irregular Star Field, Pulsar Beam Sweeping
  the Observer, Hot Gas Cavities in a Galaxy Cluster, Dust Disk in Two Wavelengths), `LevelsToBeAdded/`'daki
  `active-theme-expansion-5/space/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%92); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Cartwheel Galaxy and Its Spokes, Hubble Galaxy Tuning Fork,
  Pulsar Timing and a Planet Shift, HH 30 Edge-On Disk and Jets, Mira and Its Trailing Tail, Stellar Parallax from Two
  Viewpoints, White Dwarf with Hot and Cool Dust Rings, Sun on the Main Sequence, Depth Map of Local Group Galaxies,
  Jet Cavities in a Galaxy Cluster), `LevelsToBeAdded/`'daki `active-theme-expansion-6/space/` paketinden; dosyaları
  raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%88);
  eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 84 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Shooting Star** | `level-344-space-shooting-star.level.json` | 48×48 | 2304 | 4 | all | 5 | 71 | %100 | Easy |
| 2 | **Brown Dwarf Cloud Bands** | `level-4323-sp3-brown-dwarf-cloud-bands.level.json` | 48×36 | 1728 | 13 | all | 5 | 71 | %100 | Easy |
| 3 | **Barred Spiral Galaxy** | `level-4333-sp4-barred-spiral-galaxy.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %100 | Easy |
| 4 | **Solar Coronal Hole in Ultraviolet** | `level-5771-sp5-euv-solar-coronal-hole.level.json` | 48×36 | 1728 | 11 | all | 6 | 73 | %100 | Easy |
| 5 | **Hot Gas Cavities in a Galaxy Cluster** | `level-5774-sp5-galaxy-cluster-hot-gas-bubbles.level.json` | 48×36 | 1728 | 11 | all | 6 | 72 | %100 | Easy |
| 6 | **HH 30 Edge-On Disk and Jets** | `level-8032-sp6-hh30-edge-on-disk-jets.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %100 | Easy |
| 7 | **Comet** | `level-345-space-comet.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %96 | Easy |
| 8 | **Asteroid** | `level-2623-space-asteroid.level.json` | 48×48 | 2304 | 5 | all | 5 | 63 | %96 | Easy |
| 9 | **Binary Star** | `level-3416-space-binary-star.level.json` | 48×36 | 1728 | 9 | all | 5 | 74 | %96 | Easy |
| 10 | **Ring Nebula Shell** | `level-3417-space-ring-nebula-shell.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %96 | Easy |
| 11 | **Spiral Galaxy Pair** | `level-3418-space-spiral-galaxy-pair.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %96 | Easy |
| 12 | **Binary Asteroid** | `level-3422-space-binary-asteroid.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %96 | Easy |
| 13 | **Galactic Arm Gaps** | `level-3423-space-galactic-arm-gaps.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 14 | **Double Shadow Transit** | `level-3425-space-double-shadow-transit.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 15 | **Wolf–Rayet Wind Bubble** | `level-4308-space-wolf-rayet-wind-bubble.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 16 | **White Dwarf Cooling Track** | `level-4309-space-white-dwarf-cooling-track.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 17 | **Supernova Remnant Shock Shell** | `level-4311-space-supernova-shock-shell.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 18 | **Tidal-Tail Galaxy** | `level-4312-space-tidal-tail-galaxy.level.json` | 48×36 | 1728 | 13 | all | 5 | 72 | %96 | Easy |
| 19 | **Edge-On Dust-Lane Galaxy** | `level-4313-space-edge-on-dust-lane.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 20 | **Galaxy Cluster Filament Network** | `level-4314-space-galaxy-cluster-filaments.level.json` | 48×36 | 1728 | 11 | all | 5 | 61 | %96 | Easy |
| 21 | **Hertzsprung–Russell Main Sequence** | `level-4315-space-hr-main-sequence.level.json` | 48×36 | 1728 | 13 | all | 5 | 73 | %96 | Easy |
| 22 | **Stellar Stream from a Globular Cluster** | `level-4317-sp3-globular-tidal-stream.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 23 | **Oblate Fast-Rotating Star** | `level-4318-sp3-oblate-fast-rotator.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 24 | **Stellar Spot Rotation Sequence** | `level-4319-sp3-starspot-rotation.level.json` | 48×36 | 1728 | 11 | all | 5 | 63 | %96 | Easy |
| 25 | **Herbig-Haro Glowing Knots** | `level-4320-sp3-herbig-haro-knots.level.json` | 48×36 | 1728 | 12 | all | 6 | 61 | %96 | Easy |
| 26 | **X-Shaped Radio Galaxy Lobes** | `level-4321-sp3-x-shaped-radio-lobes.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 27 | **Cellular Solar Granulation** | `level-4325-sp3-solar-granulation.level.json` | 48×36 | 1728 | 5 | all | 5 | 59 | %96 | Easy |
| 28 | **Chromospheric Prominence Loop** | `level-4326-sp4-chromospheric-prominence.level.json` | 48×36 | 1728 | 6 | all | 5 | 62 | %96 | Easy |
| 29 | **Two Minima of an Eclipsing Binary** | `level-4327-sp4-eclipsing-binary-light-curve.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %96 | Easy |
| 30 | **Kilonova Ejecta Layers** | `level-4329-sp4-kilonova-ejecta-layers.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 31 | **Crab Nebula Filaments** | `level-4330-sp4-crab-nebula-filaments.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 32 | **Radial Filaments of a Sunspot** | `level-4332-sp4-sunspot-penumbra.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %96 | Easy |
| 33 | **Microwave Background Temperature Map** | `level-4334-sp4-microwave-temperature-map.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 34 | **Omega Centauri Globular Cluster** | `level-5766-sp5-omega-centauri-cluster.level.json` | 48×36 | 1728 | 11 | all | 6 | 68 | %96 | Easy |
| 35 | **Bok Globule Against an Emission Nebula** | `level-5768-sp5-bok-globule-silhouette.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 36 | **Microlensing Single-Peak Light Curve** | `level-5769-sp5-microlensing-single-peak.level.json` | 48×36 | 1728 | 9 | all | 5 | 59 | %96 | Easy |
| 37 | **Small Magellanic Cloud Irregular Star Field** | `level-5772-sp5-small-magellanic-cloud.level.json` | 48×36 | 1728 | 10 | all | 6 | 72 | %96 | Easy |
| 38 | **Dust Disk in Two Wavelengths** | `level-5775-sp5-dust-disk-two-wavelengths.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %96 | Easy |
| 39 | **Hubble Galaxy Tuning Fork** | `level-8030-sp6-hubble-tuning-fork.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %96 | Easy |
| 40 | **Pulsar Timing and a Planet Shift** | `level-8031-sp6-pulsar-planet-timing-shift.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %96 | Easy |
| 41 | **Sun on the Main Sequence** | `level-8036-sp6-hr-sun-main-sequence.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %96 | Easy |
| 42 | **Jet Cavities in a Galaxy Cluster** | `level-8038-sp6-galaxy-cluster-jet-cavities.level.json` | 48×36 | 1728 | 11 | all | 5 | 62 | %96 | Easy |
| 43 | **Space Rocket** | `level-346-space-rocket.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %92 | Easy |
| 44 | **Black Hole** | `level-2624-space-black-hole.level.json` | 48×48 | 2304 | 5 | all | 5 | 62 | %92 | Easy |
| 45 | **Star Formation Ring** | `level-3419-space-star-formation-ring.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %92 | Easy |
| 46 | **Interstellar Dust Pillars** | `level-3421-space-interstellar-dust-pillars.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %92 | Easy |
| 47 | **Magnetar Magnetic Field Arcs** | `level-4316-sp3-magnetar-field-arcs.level.json` | 48×36 | 1728 | 13 | all | 6 | 72 | %92 | Easy |
| 48 | **Interstellar Absorption Spectrum** | `level-4322-sp3-interstellar-absorption-spectrum.level.json` | 48×36 | 1728 | 13 | all | 6 | 62 | %92 | Easy |
| 49 | **Cat's Eye Nebula Shells** | `level-4324-sp3-cats-eye-shells.level.json` | 48×36 | 1728 | 13 | all | 5 | 62 | %92 | Easy |
| 50 | **Lyman-Alpha Absorption Forest** | `level-4331-sp4-lyman-alpha-forest.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %92 | Easy |
| 51 | **Three Asteroid Occultation Chords** | `level-4335-sp4-asteroid-occultation-chords.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %92 | Easy |
| 52 | **Saturn Nebula NGC 7009 and Its Knots** | `level-5767-sp5-ngc7009-saturn-nebula-knots.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %92 | Easy |
| 53 | **X-Ray Binary Stream and Accretion Disk** | `level-5770-sp5-xray-binary-accretion-stream.level.json` | 48×36 | 1728 | 10 | all | 6 | 67 | %92 | Easy |
| 54 | **Pulsar Beam Sweeping the Observer** | `level-5773-sp5-pulsar-observer-beam.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %92 | Easy |
| 55 | **Mira and Its Trailing Tail** | `level-8033-sp6-mira-red-giant-tail.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %92 | Easy |
| 56 | **Stellar Parallax from Two Viewpoints** | `level-8034-sp6-stellar-parallax-two-viewpoints.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %92 | Easy |
| 57 | **White Dwarf with Hot and Cool Dust Rings** | `level-8035-sp6-white-dwarf-hot-cold-disk.level.json` | 48×36 | 1728 | 12 | all | 5 | 62 | %92 | Easy |
| 58 | **Depth Map of Local Group Galaxies** | `level-8037-sp6-local-group-galaxy-depth.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %92 | Easy |
| 59 | **UFO** | `level-347-space-ufo.level.json` | 48×48 | 2304 | 8 | all | 5 | 69 | %88 | Medium |
| 60 | **Solar Eclipse** | `level-2625-space-solar-eclipse.level.json` | 48×48 | 2304 | 6 | all | 5 | 73 | %88 | Medium |
| 61 | **Cepheid Brightness Curve** | `level-4328-sp4-cepheid-asymmetric-curve.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %88 | Medium |
| 62 | **Cartwheel Galaxy and Its Spokes** | `level-8029-sp6-cartwheel-galaxy-spokes.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %88 | Medium |
| 63 | **Satellite** | `level-348-space-satellite.level.json` | 48×48 | 2304 | 9 | all | 5 | 69 | %83 | Medium |
| 64 | **Nebula** | `level-2626-space-nebula.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %83 | Medium |
| 65 | **Alien** | `level-349-space-alien.level.json` | 48×36 | 1728 | 7 | all | 5 | 63 | %79 | Medium |
| 66 | **Pulsar** | `level-2627-space-pulsar.level.json` | 48×36 | 1728 | 6 | all | 5 | 61 | %79 | Medium |
| 67 | **Telescope** | `level-350-space-telescope.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %75 | Medium |
| 68 | **Supernova** | `level-2628-space-supernova.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %75 | Medium |
| 69 | **Gaps in a Protoplanetary Disk** | `level-4307-space-protoplanetary-disk-gaps.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %75 | Medium |
| 70 | **Wormhole** | `level-2629-space-wormhole.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %71 | Medium |
| 71 | **Star Cluster** | `level-2630-space-star-cluster.level.json` | 48×48 | 2304 | 7 | all | 5 | 74 | %71 | Medium |
| 72 | **Gravitational Lens** | `level-3420-space-gravitational-lens.level.json` | 48×36 | 1728 | 10 | all | 5 | 58 | %71 | Medium |
| 73 | **Polar Orbits** | `level-3424-space-polar-orbits.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %71 | Medium |
| 74 | **Astronaut** | `level-351-space-astronaut.level.json` | 48×48 | 2304 | 10 | all | 5 | 68 | %67 | Medium |
| 75 | **Space Helmet** | `level-2631-space-helmet.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %62 | Hard |
| 76 | **Radio Telescope** | `level-2632-space-radio-telescope.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %62 | Hard |
| 77 | **Interstellar Bow Shock** | `level-4310-space-interstellar-bow-shock.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %62 | Hard |
| 78 | **Rover** | `level-352-space-rover.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 67 | %58 | Hard |
| 79 | **Exoplanet** | `level-2633-space-exoplanet.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %54 | Hard |
| 80 | **Space Shuttle** | `level-353-space-shuttle.level.json` | 48×48 | 2304 | 8 | all | 5 | 65 | %50 | Hard |
| 81 | **Moon Base** | `level-2634-space-moon-base.level.json` | 48×48 | 2304 | 9 | all | 5 | 74 | %46 | Hard |
| 82 | **Protostar Bipolar Outflow** | `level-4306-space-protostar-bipolar-outflow.level.json` | 48×36 | 1728 | 13 | all | 5 | 68 | %46 | Hard |
| 83 | **Space Station** | `level-354-space-station.level.json` | 48×48 | 2304 | 9 | all | 5 | 66 | %42 | Expert |
| 84 | **Galaxy** | `level-355-space-galaxy.level.json` | 48×48 | 2304 | 8 | all | 5 | 73 | %38 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Kiwano with Horned Skin and Green Jelly, Blue Sausage Fruit
  Pods, Split Purple Akebia Pod, Red Aronia with Star-Shaped Tips, Monstera Fruit with Lifting Scales, Pandan Fruit
  with Interlocking Keys, African Monkey Orange with Thick Rind, Bergamot with a Pebbled Rind, Amla with Six Pale
  Green Grooves, Date Cluster with Two Ripening Stages), `LevelsToBeAdded/`'daki `active-theme-expansion-5/fruits/`
  paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma
  oranları %96–%92); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Ripe Bitter Melon with Red Arils, Guabiroba with a Cluster of
  Seeds, Natal Plum with a White Sap Line, Sea Grape Cluster from Green to Purple, Duku and Translucent Segments,
  White Mulberries on the Branch, Two Freckled Mirabelle Halves, Korean Melon with White Grooves, Mamey Sapote and Its
  Glossy Seed, Miracle Berry and Its Single Dark Seed), `LevelsToBeAdded/`'daki `active-theme-expansion-6/fruits/`
  paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma
  oranları %96–%96); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 84 bölüm.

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
| 40 | **Kiwano with Horned Skin and Green Jelly** | `level-5686-fr5-kiwano-horned-jelly.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 41 | **Blue Sausage Fruit Pods** | `level-5687-fr5-blue-sausage-pods.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %96 | Easy |
| 42 | **Split Purple Akebia Pod** | `level-5688-fr5-split-akebia-pod.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 43 | **Red Aronia with Star-Shaped Tips** | `level-5689-fr5-red-aronia-cluster.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %96 | Easy |
| 44 | **Monstera Fruit with Lifting Scales** | `level-5690-fr5-monstera-open-scales.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 45 | **Pandan Fruit with Interlocking Keys** | `level-5691-fr5-pandan-fruit-keys.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 46 | **African Monkey Orange with Thick Rind** | `level-5692-fr5-monkey-orange-sections.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 47 | **Amla with Six Pale Green Grooves** | `level-5694-fr5-amla-six-grooves.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %96 | Easy |
| 48 | **Date Cluster with Two Ripening Stages** | `level-5695-fr5-date-cluster-two-stages.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %96 | Easy |
| 49 | **Ripe Bitter Melon with Red Arils** | `level-7949-fr6-ripe-bitter-melon-red-arils.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 50 | **Guabiroba with a Cluster of Seeds** | `level-7950-fr6-guabiroba-orange-seed-cluster.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 51 | **Natal Plum with a White Sap Line** | `level-7951-fr6-natal-plum-milk-line.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 52 | **Sea Grape Cluster from Green to Purple** | `level-7952-fr6-sea-grapes-green-to-purple.level.json` | 48×36 | 1728 | 11 | all | 5 | 63 | %96 | Easy |
| 53 | **Duku and Translucent Segments** | `level-7953-fr6-duku-translucent-segments.level.json` | 48×36 | 1728 | 11 | all | 5 | 60 | %96 | Easy |
| 54 | **White Mulberries on the Branch** | `level-7954-fr6-white-mulberry-cluster.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 55 | **Two Freckled Mirabelle Halves** | `level-7955-fr6-mirabelle-freckled-halves.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 56 | **Korean Melon with White Grooves** | `level-7956-fr6-korean-melon-white-grooves.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 57 | **Mamey Sapote and Its Glossy Seed** | `level-7957-fr6-mamey-sapote-glossy-seed.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 58 | **Miracle Berry and Its Single Dark Seed** | `level-7958-fr6-miracle-berry-single-seed.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 59 | **Cherry** | `level-357-fruit-cherry.level.json` | 36×36 | 1296 | 6 | all | 5 | 66 | %92 | Easy |
| 60 | **Redcurrant** | `level-3340-fruit-redcurrant.level.json` | 36×36 | 1296 | 9 | all | 5 | 65 | %92 | Easy |
| 61 | **Marula Fruit** | `level-3975-fruit-marula.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %92 | Easy |
| 62 | **Bergamot with a Pebbled Rind** | `level-5693-fr5-bergamot-bumpy-rind.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %92 | Easy |
| 63 | **Lemon** | `level-358-fruit-lemon.level.json` | 36×36 | 1296 | 5 | bottom | 5 | 67 | %88 | Medium |
| 64 | **Grapefruit** | `level-2480-fruit-grapefruit.level.json` | 36×36 | 1296 | 5 | all | 5 | 60 | %88 | Medium |
| 65 | **Orange** | `level-359-fruit-orange.level.json` | 36×36 | 1296 | 8 | all | 5 | 59 | %83 | Medium |
| 66 | **Pear** | `level-360-fruit-pear.level.json` | 36×36 | 1296 | 6 | all | 5 | 57 | %79 | Medium |
| 67 | **Papaya** | `level-2481-fruit-papaya.level.json` | 36×36 | 1296 | 6 | all | 5 | 54 | %79 | Medium |
| 68 | **Banana** | `level-361-fruit-banana.level.json` | 36×36 | 1296 | 6 | all | 5 | 61 | %75 | Medium |
| 69 | **Cornelian Cherry** | `level-3967-fruit-cornelian-cherry.level.json` | 48×36 | 1728 | 13 | all | 5 | 75 | %75 | Medium |
| 70 | **Raspberry** | `level-2482-fruit-raspberry.level.json` | 36×36 | 1296 | 6 | all | 5 | 58 | %71 | Medium |
| 71 | **Persimmon** | `level-2483-fruit-persimmon.level.json` | 36×36 | 1296 | 6 | all | 5 | 61 | %71 | Medium |
| 72 | **Black Sapote** | `level-3974-fruit-black-sapote.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %71 | Medium |
| 73 | **Peach** | `level-362-fruit-peach.level.json` | 36×36 | 1296 | 9 | all | 5 | 62 | %67 | Medium |
| 74 | **Dragon Fruit** | `level-2484-fruit-dragon-fruit.level.json` | 36×36 | 1296 | 6 | all | 5 | 60 | %62 | Hard |
| 75 | **Blackberry** | `level-2485-fruit-blackberry.level.json` | 36×36 | 1296 | 6 | all | 5 | 55 | %62 | Hard |
| 76 | **Kiwi** | `level-363-fruit-kiwi.level.json` | 36×36 | 1296 | 8 | all | 5 | 67 | %58 | Hard |
| 77 | **Lychee** | `level-2486-fruit-lychee.level.json` | 36×36 | 1296 | 6 | all | 5 | 59 | %54 | Hard |
| 78 | **Plum** | `level-2487-fruit-plum.level.json` | 36×36 | 1296 | 7 | all | 5 | 62 | %54 | Hard |
| 79 | **Grapes** | `level-364-fruit-grapes.level.json` | 36×36 | 1296 | 7 | all | 5 | 69 | %50 | Hard |
| 80 | **Fig** | `level-2488-fruit-fig.level.json` | 36×36 | 1296 | 7 | all | 5 | 64 | %46 | Hard |
| 81 | **Passion Fruit** | `level-2489-fruit-passion-fruit.level.json` | 36×36 | 1296 | 7 | all | 5 | 70 | %46 | Hard |
| 82 | **Pineapple** | `level-365-fruit-pineapple.level.json` | 36×36 | 1296 | 6 | all | 5 | 67 | %42 | Expert |
| 83 | **Apricot** | `level-2490-fruit-apricot.level.json` | 36×36 | 1296 | 8 | all | 5 | 57 | %38 | Expert |
| 84 | Watermelon | `level-10-watermelon.level.json` | 46×35 | 1610 | 5 | bottom | 5 | 62 | %33 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Open Cowpea Pod with Black-Eyed Peas, Gai Lan with Thick Stems
  and Bud Clusters, Daikon in Longitudinal Section, Jicama with a White Wedge, Radicchio with a White Vein Star,
  Watermelon Radish with Contrasting Rings, Roasted Piquillo Peppers with Curved Tips, Portuguese Collard with a Wide
  Rib, Round Lemon Cucumber and Seed Furrows, Taro with Purple Flecks and Ringed Skin), `LevelsToBeAdded/`'daki
  `active-theme-expansion-5/vegetables/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%88); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Field Peas in an Open Pod, Jícama Root and White Section,
  Water Spinach and Hollow Stems, Gai Lan Leaves and Pale Buds, Delicata Squash with Green Stripes, Bunch of Curved
  Yardlong Beans, Tatsoi Rosette with Spoon Leaves, Bengal Eggplant and Striped Skin, White Endive with Yellow Tips,
  Bamboo Shoot with Open Brown Sheaths), `LevelsToBeAdded/`'daki `active-theme-expansion-6/vegetables/` paketinden;
  dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları
  %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 84 bölüm.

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
| 9 | **Gai Lan with Thick Stems and Bud Clusters** | `level-5777-ve5-gai-lan-thick-stems.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %100 | Easy |
| 10 | **Field Peas in an Open Pod** | `level-8039-ve6-field-pea-open-pod.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %100 | Easy |
| 11 | **Jícama Root and White Section** | `level-8040-ve6-jicama-crisp-white-section.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %100 | Easy |
| 12 | **Water Spinach and Hollow Stems** | `level-8041-ve6-water-spinach-hollow-stems.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %100 | Easy |
| 13 | **Gai Lan Leaves and Pale Buds** | `level-8042-ve6-gai-lan-flat-leaves-white-buds.level.json` | 48×36 | 1728 | 8 | all | 5 | 73 | %100 | Easy |
| 14 | **Bunch of Curved Yardlong Beans** | `level-8044-ve6-yardlong-beans-bunched-pods.level.json` | 48×36 | 1728 | 8 | all | 5 | 57 | %100 | Easy |
| 15 | **Bengal Eggplant and Striped Skin** | `level-8046-ve6-bengal-eggplant-stripe-calyx.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %100 | Easy |
| 16 | **Carrot** | `level-367-vegetable-carrot.level.json` | 36×36 | 1296 | 6 | all | 5 | 54 | %96 | Easy |
| 17 | **Asparagus** | `level-2635-vegetable-asparagus.level.json` | 36×36 | 1296 | 5 | all | 5 | 66 | %96 | Easy |
| 18 | **Kohlrabi** | `level-3426-vegetable-kohlrabi.level.json` | 36×36 | 1296 | 7 | all | 5 | 58 | %96 | Easy |
| 19 | **Romanesco** | `level-3427-vegetable-romanesco.level.json` | 36×36 | 1296 | 8 | all | 5 | 54 | %96 | Easy |
| 20 | **Swiss Chard** | `level-3428-vegetable-swiss-chard.level.json` | 36×36 | 1296 | 9 | all | 5 | 71 | %96 | Easy |
| 21 | **Fennel Bulb** | `level-3430-vegetable-fennel-bulb.level.json` | 36×36 | 1296 | 8 | all | 5 | 53 | %96 | Easy |
| 22 | **Jerusalem Artichoke** | `level-3431-vegetable-jerusalem-artichoke.level.json` | 36×36 | 1296 | 8 | all | 5 | 59 | %96 | Easy |
| 23 | **Watercress** | `level-3432-vegetable-watercress.level.json` | 36×36 | 1296 | 8 | all | 5 | 63 | %96 | Easy |
| 24 | **Celeriac Cross-Section** | `level-3434-vegetable-celeriac-cross-section.level.json` | 36×36 | 1296 | 7 | all | 5 | 63 | %96 | Easy |
| 25 | **Turnip Greens Bunch** | `level-3435-vegetable-turnip-greens-bunch.level.json` | 36×36 | 1296 | 8 | all | 5 | 72 | %96 | Easy |
| 26 | **Purple Yam** | `level-4336-vegetable-purple-yam.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 27 | **Asparagus Pea** | `level-4337-vegetable-asparagus-pea.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 28 | **Speckled Dry Beans** | `level-4339-vegetable-speckled-dry-beans.level.json` | 48×36 | 1728 | 10 | all | 5 | 59 | %96 | Easy |
| 29 | **Red Endive** | `level-4340-vegetable-red-endive.level.json` | 48×36 | 1728 | 9 | all | 5 | 60 | %96 | Easy |
| 30 | **Baby Bok Choy** | `level-4341-vegetable-baby-bok-choy.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 31 | **Winter Melon Wedge** | `level-4343-vegetable-winter-melon-wedge.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 32 | **Bamboo Shoot** | `level-4344-vegetable-bamboo-shoots.level.json` | 48×36 | 1728 | 8 | all | 5 | 73 | %96 | Easy |
| 33 | **Chioggia Beet Rings** | `level-4346-vg3-chioggia-beet-rings.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 34 | **Luffa Fiber Window** | `level-4347-vg3-luffa-fiber-window.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 35 | **Winged Bean Four-Ridged Pods** | `level-4348-vg3-winged-bean-pods.level.json` | 48×36 | 1728 | 8 | all | 5 | 74 | %96 | Easy |
| 36 | **Bitter Melon Scalloped Section** | `level-4349-vg3-bitter-melon-scallop.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 37 | **Long Black Radish White Core** | `level-4351-vg3-black-radish-white-core.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 38 | **Star-Shaped Pattypan Squash** | `level-4353-vg3-pattypan-squash-star.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 39 | **Fresh Lotus Root Air Channels** | `level-4355-vg3-lotus-root-holes.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 40 | **Red-Stem Vegetable Amaranth** | `level-4356-ve4-red-stem-amaranth.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 41 | **Fresh Fava Beans and White Skins** | `level-4357-ve4-fresh-fava-bean-membranes.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %96 | Easy |
| 42 | **Chayote Half with a Flat Seed** | `level-4358-ve4-chayote-flat-seed.level.json` | 48×36 | 1728 | 9 | all | 5 | 58 | %96 | Easy |
| 43 | **Water Chestnut with a Dark Rim** | `level-4359-ve4-water-chestnut-dark-rim.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 44 | **Spaghetti Squash and Pulled Strands** | `level-4360-ve4-spaghetti-squash-pulled-strands.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 45 | **Wasabi Rhizome with Leaf Scars** | `level-4362-ve4-leaf-scarred-wasabi-rhizome.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %96 | Easy |
| 46 | **Two Layered Tatsoi Rosettes** | `level-4363-ve4-two-tatsoi-rosettes.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %96 | Easy |
| 47 | **Indigo Potato Slice with Yellow Flesh** | `level-4364-ve4-indigo-potato-yellow-core.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %96 | Easy |
| 48 | **Forked Salsify Roots** | `level-4365-ve4-forked-salsify-roots.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 49 | **Open Cowpea Pod with Black-Eyed Peas** | `level-5776-ve5-black-eyed-pea-open-pod.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %96 | Easy |
| 50 | **Daikon in Longitudinal Section** | `level-5778-ve5-daikon-longitudinal-cut.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 51 | **Jicama with a White Wedge** | `level-5779-ve5-jicama-white-wedge.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %96 | Easy |
| 52 | **Roasted Piquillo Peppers with Curved Tips** | `level-5782-ve5-roasted-piquillo-peppers.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 53 | **Portuguese Collard with a Wide Rib** | `level-5783-ve5-portuguese-collard-rib.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %96 | Easy |
| 54 | **Delicata Squash with Green Stripes** | `level-8043-ve6-delicata-squash-longitudinal-stripes.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 55 | **Tatsoi Rosette with Spoon Leaves** | `level-8045-ve6-tatsoi-spoon-leaf-rosette.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 56 | **White Endive with Yellow Tips** | `level-8047-ve6-white-endive-yellow-tips.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 57 | **Bamboo Shoot with Open Brown Sheaths** | `level-8048-ve6-bamboo-shoot-open-sheaths.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 58 | **Potato** | `level-368-vegetable-potato.level.json` | 36×36 | 1296 | 5 | all | 5 | 57 | %92 | Easy |
| 59 | **Cabbage** | `level-2636-vegetable-cabbage.level.json` | 36×36 | 1296 | 5 | all | 5 | 59 | %92 | Easy |
| 60 | **Squash Blossom Bunch** | `level-4345-vegetable-squash-blossom-bunch.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %92 | Easy |
| 61 | **Purple Tomatillo Open Husk** | `level-4350-vg3-purple-tomatillo-husk.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %92 | Easy |
| 62 | **Radicchio with a White Vein Star** | `level-5780-ve5-radicchio-white-vein-star.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %92 | Easy |
| 63 | **Round Lemon Cucumber and Seed Furrows** | `level-5784-ve5-round-lemon-cucumber-slice.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %92 | Easy |
| 64 | **Taro with Purple Flecks and Ringed Skin** | `level-5785-ve5-taro-purple-fleck-section.level.json` | 48×36 | 1728 | 7 | all | 5 | 58 | %92 | Easy |
| 65 | **Onion** | `level-369-vegetable-onion.level.json` | 36×36 | 1296 | 6 | all | 5 | 55 | %88 | Medium |
| 66 | **Zucchini** | `level-2637-vegetable-zucchini.level.json` | 36×36 | 1296 | 6 | all | 5 | 63 | %88 | Medium |
| 67 | **Watermelon Radish with Contrasting Rings** | `level-5781-ve5-watermelon-radish-rings.level.json` | 48×36 | 1728 | 12 | all | 5 | 64 | %88 | Medium |
| 68 | **Radish** | `level-370-vegetable-radish.level.json` | 36×36 | 1296 | 8 | all | 5 | 56 | %83 | Medium |
| 69 | **Beetroot** | `level-2638-vegetable-beetroot.level.json` | 36×36 | 1296 | 6 | all | 5 | 56 | %83 | Medium |
| 70 | **Pepper** | `level-371-vegetable-pepper.level.json` | 36×36 | 1296 | 7 | all | 5 | 64 | %79 | Medium |
| 71 | **Lettuce** | `level-2639-vegetable-lettuce.level.json` | 36×36 | 1296 | 6 | all | 5 | 63 | %79 | Medium |
| 72 | **Cucumber** | `level-372-vegetable-cucumber.level.json` | 36×36 | 1296 | 6 | all | 5 | 60 | %75 | Medium |
| 73 | **Cauliflower** | `level-2640-vegetable-cauliflower.level.json` | 36×36 | 1296 | 6 | all | 5 | 67 | %75 | Medium |
| 74 | **Brussels Sprouts** | `level-2641-vegetable-brussels-sprouts.level.json` | 36×36 | 1296 | 6 | all | 5 | 61 | %71 | Medium |
| 75 | **Artichoke** | `level-2642-vegetable-artichoke.level.json` | 36×36 | 1296 | 7 | all | 5 | 56 | %71 | Medium |
| 76 | **Eggplant** | `level-373-vegetable-eggplant.level.json` | 36×36 | 1296 | 6 | all | 5 | 68 | %67 | Medium |
| 77 | **Celery** | `level-2643-vegetable-celery.level.json` | 36×36 | 1296 | 7 | all | 5 | 65 | %62 | Hard |
| 78 | **Leek** | `level-2644-vegetable-leek.level.json` | 36×36 | 1296 | 9 | all | 5 | 61 | %62 | Hard |
| 79 | **Corn** | `level-374-vegetable-corn.level.json` | 36×36 | 1296 | 7 | all | 5 | 69 | %58 | Hard |
| 80 | **Green Beans** | `level-2645-vegetable-green-beans.level.json` | 36×36 | 1296 | 7 | all | 5 | 59 | %54 | Hard |
| 81 | **Peas** | `level-375-vegetable-peas.level.json` | 36×36 | 1296 | 7 | all | 5 | 64 | %50 | Hard |
| 82 | **Turnip** | `level-2646-vegetable-turnip.level.json` | 36×36 | 1296 | 8 | all | 5 | 63 | %46 | Hard |
| 83 | **Broccoli** | `level-376-vegetable-broccoli.level.json` | 36×36 | 1296 | 5 | sides | 5 | 63 | %42 | Expert |
| 84 | **Pumpkin** | `level-377-vegetable-pumpkin.level.json` | 36×36 | 1296 | 9 | all | 5 | 63 | %38 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Bell and Weight Strength Tester, Vertical Disc Target Wall,
  Octopus Ride and Rotating Seats, Wave Cars on Twin Rails, Chain Claw and Soft Toys, Alternating Tilting Balance
  Tiles, Beanbags and Return Chutes, Water Jets over a Checkered Splash Pad, Pedal Animal Seats around a Hub,
  Sea-Animal Shadows in a Dark Water Ride), `LevelsToBeAdded/`'daki `active-theme-expansion-5/amusement-park/`
  paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma
  oranları %100–%92); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Swinging Gondola on an Oval Track, Rotating Direction Arrows,
  Chair Swing with Unequal Hangers, Park Train Entering the Station, Glass Observation Elevator at Two Heights,
  Carousel Music Box Horse, Two Adjustable Queue Gates, Walkway through Rotating Colored Rings, Rope Rings and Lit
  Targets, Night Train Ticket Booth and Paper Roll), `LevelsToBeAdded/`'daki
  `active-theme-expansion-6/amusement-park/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin
  arasına zorluklarına göre yerleştirildi (kazanma oranları %96–%96); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 84 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Balloons** | `level-378-park-balloons.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %100 | Easy |
| 2 | **Log Flume** | `level-2683-park-log-flume.level.json` | 48×48 | 2304 | 8 | all | 5 | 71 | %100 | Easy |
| 3 | **Illuminated Entrance Arch** | `level-3444-park-illuminated-entrance-arch.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %100 | Easy |
| 4 | **Counter-Rotating Observation Cabins** | `level-4377-am3-counter-rotating-cabins.level.json` | 48×36 | 1728 | 10 | all | 5 | 75 | %100 | Easy |
| 5 | **Octopus Ride and Rotating Seats** | `level-5788-am5-octopus-rotating-riders.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %100 | Easy |
| 6 | **Wave Cars on Twin Rails** | `level-5789-am5-dual-rail-wave-cars.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %100 | Easy |
| 7 | **Alternating Tilting Balance Tiles** | `level-5791-am5-tilting-balance-tiles.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %100 | Easy |
| 8 | **Beanbags and Return Chutes** | `level-5792-am5-beanbag-return-chutes.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %100 | Easy |
| 9 | **Water Jets over a Checkered Splash Pad** | `level-5793-am5-sequenced-splash-pad.level.json` | 48×36 | 1728 | 5 | all | 5 | 69 | %100 | Easy |
| 10 | **Cotton Candy** | `level-379-park-cotton-candy.level.json` | 48×36 | 1728 | 6 | sides | 5 | 62 | %96 | Easy |
| 11 | **Bounce House** | `level-2684-park-bounce-house.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %96 | Easy |
| 12 | **Bottle Knockdown Booth** | `level-3436-park-bottle-knockdown-booth.level.json` | 48×36 | 1728 | 12 | all | 5 | 65 | %96 | Easy |
| 13 | **Game Token Counter** | `level-3437-park-game-token-counter.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 14 | **Lake Fountain** | `level-3438-park-lake-fountain.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 15 | **Inflatable Ball Target** | `level-3439-park-inflatable-ball-target.level.json` | 48×36 | 1728 | 13 | all | 5 | 64 | %96 | Easy |
| 16 | **Carousel Platform Shadow** | `level-3440-park-carousel-platform-shadow.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 17 | **Climbing Ladder Prize Stand** | `level-3441-park-climbing-ladder-prize-stand.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %96 | Easy |
| 18 | **Striped Slide Tower** | `level-3442-park-striped-slide-tower.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 19 | **Night Amusement Park Panorama** | `level-3445-park-night-amusement-panorama.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 20 | **Water-Pistol Duck Race Booth** | `level-4366-park-duck-water-race.level.json` | 48×36 | 1728 | 11 | all | 5 | 61 | %96 | Easy |
| 21 | **Magic Act Stage** | `level-4367-park-magic-act-stage.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 22 | **Jumping Frog Ride** | `level-4368-park-jumping-frog-ride.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %96 | Easy |
| 23 | **Tilting Funhouse Tunnel** | `level-4369-park-tilting-funhouse-tunnel.level.json` | 48×36 | 1728 | 7 | all | 5 | 60 | %96 | Easy |
| 24 | **Interactive Projection Floor** | `level-4370-park-interactive-projection-floor.level.json` | 48×36 | 1728 | 11 | all | 5 | 59 | %96 | Easy |
| 25 | **Spiral Potato Food Stall** | `level-4373-park-spiral-potato-stall.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 26 | **Raised Water Channel Play Table** | `level-4374-park-raised-water-channel-table.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 27 | **Multilevel Climbing Net** | `level-4375-park-multi-level-climbing-net.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 28 | **Single-Seat Pedal Loop** | `level-4376-am3-pedal-loop.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 29 | **Rope-Pull Mini Raft** | `level-4379-am3-rope-pull-mini-raft.level.json` | 48×36 | 1728 | 12 | all | 5 | 65 | %96 | Easy |
| 30 | **Light-Up Rhythm Button Wall** | `level-4380-am3-light-up-rhythm-wall.level.json` | 48×36 | 1728 | 15 | all | 5 | 69 | %96 | Easy |
| 31 | **Padded Jump Mat Course** | `level-4381-am3-padded-jump-lanes.level.json` | 48×36 | 1728 | 12 | all | 5 | 61 | %96 | Easy |
| 32 | **Rotating Disc Step Game** | `level-4382-am3-rotating-platform-game.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 33 | **String-Guided Toy Fish Obstacle** | `level-4383-am3-toy-fish-obstacle.level.json` | 48×36 | 1728 | 11 | all | 5 | 75 | %96 | Easy |
| 34 | **Soft Ball Basket Drop** | `level-4384-am3-soft-ball-basket-drop.level.json` | 48×36 | 1728 | 12 | all | 5 | 75 | %96 | Easy |
| 35 | **Suspended Rings over Foam Blocks** | `level-4385-am3-foam-pit-ring-course.level.json` | 48×36 | 1728 | 14 | all | 5 | 68 | %96 | Easy |
| 36 | **Hand-Cranked Planet Parade** | `level-4386-am4-cranked-planet-parade.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %96 | Easy |
| 37 | **Foosball Booth with Ball Window** | `level-4387-am4-striped-foosball-ball-window.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 38 | **Arena with Illuminated Foot Pedals** | `level-4388-am4-arena-light-pedals.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %96 | Easy |
| 39 | **Animal Height Marker by a Wheel** | `level-4390-am4-animal-height-marker.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %96 | Easy |
| 40 | **Rotary Exit Gate** | `level-4391-am4-rotary-exit-gate.level.json` | 48×36 | 1728 | 7 | all | 5 | 71 | %96 | Easy |
| 41 | **Mechanical Fairground Organ Face** | `level-4392-am4-mechanical-fairground-organ.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 42 | **Low-Speed Kart Ramp Through Foam** | `level-4393-am4-foam-kart-ramp.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 43 | **Double-Deck Park Viewing Cabin** | `level-4394-am4-double-deck-park-cabin.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 44 | **Wire Loop Skill Game** | `level-4395-am4-wire-loop-skill-game.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 45 | **Vertical Disc Target Wall** | `level-5787-am5-vertical-disc-target-wall.level.json` | 48×36 | 1728 | 9 | all | 5 | 61 | %96 | Easy |
| 46 | **Chain Claw and Soft Toys** | `level-5790-am5-chain-claw-soft-toys.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 47 | **Sea-Animal Shadows in a Dark Water Ride** | `level-5795-am5-dark-water-ride-shadows.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %96 | Easy |
| 48 | **Swinging Gondola on an Oval Track** | `level-8049-am6-pendulum-gondola-oval-track.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 49 | **Rotating Direction Arrows** | `level-8050-am6-rotating-directions-sign.level.json` | 48×36 | 1728 | 12 | all | 5 | 61 | %96 | Easy |
| 50 | **Chair Swing with Unequal Hangers** | `level-8051-am6-chair-swing-varied-chains.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 51 | **Park Train Entering the Station** | `level-8052-am6-train-entering-thick-station-arch.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %96 | Easy |
| 52 | **Glass Observation Elevator at Two Heights** | `level-8053-am6-observation-elevator-two-heights.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %96 | Easy |
| 53 | **Carousel Music Box Horse** | `level-8054-am6-carousel-horse-music-box.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %96 | Easy |
| 54 | **Two Adjustable Queue Gates** | `level-8055-am6-two-adjustable-queue-gates.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %96 | Easy |
| 55 | **Walkway through Rotating Colored Rings** | `level-8056-am6-rotating-tunnel-walkway.level.json` | 48×36 | 1728 | 9 | all | 5 | 60 | %96 | Easy |
| 56 | **Rope Rings and Lit Targets** | `level-8057-am6-rising-rope-rings-and-targets.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 57 | **Night Train Ticket Booth and Paper Roll** | `level-8058-am6-night-train-ticket-strip.level.json` | 48×36 | 1728 | 9 | all | 5 | 58 | %96 | Easy |
| 58 | **Popcorn** | `level-380-park-popcorn.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %92 | Easy |
| 59 | **Candy Apple** | `level-2685-park-candy-apple.level.json` | 48×48 | 2304 | 6 | all | 5 | 65 | %92 | Easy |
| 60 | **Rotating Drum Room** | `level-4378-am3-rotating-drum-room.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %92 | Easy |
| 61 | **Paired Mirror Infinity Tunnel** | `level-4389-am4-mirror-infinity-tunnel.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %92 | Easy |
| 62 | **Bell and Weight Strength Tester** | `level-5786-am5-bell-strength-tester.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %92 | Easy |
| 63 | **Pedal Animal Seats around a Hub** | `level-5794-am5-pedal-animal-carousel.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %92 | Easy |
| 64 | **Ticket** | `level-381-park-ticket.level.json` | 48×48 | 2304 | 5 | all | 5 | 62 | %88 | Medium |
| 65 | **Ring Toss** | `level-2686-park-ring-toss.level.json` | 48×48 | 2304 | 6 | all | 5 | 65 | %88 | Medium |
| 66 | **Circus Tent** | `level-382-park-circus-tent.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %83 | Medium |
| 67 | **Mini Train** | `level-2687-park-mini-train.level.json` | 48×48 | 2304 | 8 | sides | 5 | 65 | %83 | Medium |
| 68 | **Bumper Car** | `level-383-park-bumper-car.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %79 | Medium |
| 69 | **Pendulum Ride** | `level-2688-park-pendulum-ride.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 64 | %79 | Medium |
| 70 | **Wristband Check Stand** | `level-4371-park-wristband-check-stand.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %79 | Medium |
| 71 | **Swing Ride** | `level-384-park-swing-ride.level.json` | 48×48 | 2304 | 9 | all | 5 | 67 | %75 | Medium |
| 72 | **Hall of Mirrors** | `level-2689-park-hall-of-mirrors.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %75 | Medium |
| 73 | **Teacup Ride** | `level-2690-park-teacup-ride.level.json` | 48×48 | 2304 | 8 | sides | 5 | 67 | %71 | Medium |
| 74 | **Pulley Prize Cabinet** | `level-3443-park-pulley-prize-cabinet.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %71 | Medium |
| 75 | **Fair Poster Photo Booth** | `level-4372-park-fair-poster-photo-booth.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %71 | Medium |
| 76 | **Drop Tower** | `level-385-park-drop-tower.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %67 | Medium |
| 77 | **Ticket Booth** | `level-2691-park-ticket-booth.level.json` | 48×48 | 2304 | 8 | all | 5 | 68 | %62 | Hard |
| 78 | **Water Slide** | `level-2692-park-water-slide.level.json` | 48×48 | 2304 | 8 | sides | 5 | 70 | %62 | Hard |
| 79 | **Pirate Ship** | `level-386-park-pirate-ship.level.json` | 48×36 | 1728 | 7 | all | 5 | 63 | %58 | Hard |
| 80 | **Hook-a-Duck** | `level-2693-park-hook-a-duck.level.json` | 48×36 | 1728 | 9 | all | 5 | 59 | %54 | Hard |
| 81 | **Carousel** | `level-387-park-carousel.level.json` | 48×36 | 1728 | 7 | sides | 5 | 64 | %50 | Hard |
| 82 | **Sky Ride** | `level-2694-park-sky-ride.level.json` | 48×48 | 2304 | 9 | sides | 5 | 74 | %46 | Hard |
| 83 | **Ferris Wheel** | `level-388-park-ferris-wheel.level.json` | 48×48 | 2304 | 9 | all | 5 | 65 | %42 | Expert |
| 84 | **Roller Coaster** | `level-389-park-roller-coaster.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %38 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Circassian Chicken with Paprika Oil, Stroopwafel with a
  Caramel Seam, Split Scone with Butter and Jam, Karaage with a Lemon Wedge, Satay Skewers on a Banana Leaf, Spanish
  Tortilla with Potato Layers, Almond Pastilla with Cinnamon Lattice, Tequeño with a Spiral Wrap and White Cheese,
  Brigadeiros in Colorful Paper Cups, Lancashire Hotpot in a Crock), `LevelsToBeAdded/`'daki
  `active-theme-expansion-5/food/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%92); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Georgian Lobiani with Bean Filling, Pão de Queijo with Cracked
  Crusts, Khao Soi with Crispy Noodles, Bobotie with an Egg Custard Top, Oyakodon with Egg and Scallions, Pastel de
  Nata with Caramel Spots, Msemen with an Open Layered Corner, Haleem with Fried Onions and Lemon, Spanakopita with a
  Spinach Corner, Layered Halo-Halo with Ube), `LevelsToBeAdded/`'daki `active-theme-expansion-6/food/` paketinden;
  dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları
  %100–%88); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 84 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Cookie** | `level-390-food-cookie.level.json` | 36×36 | 1296 | 5 | all | 5 | 67 | %100 | Easy |
| 2 | **Kol Böreği** | `level-3347-food-kol-boregi.level.json` | 36×36 | 1296 | 8 | all | 5 | 69 | %100 | Easy |
| 3 | **Stroopwafel with a Caramel Seam** | `level-5697-fo5-stroopwafel-caramel-seam.level.json` | 48×36 | 1728 | 8 | all | 5 | 60 | %100 | Easy |
| 4 | **Msemen with an Open Layered Corner** | `level-7965-fo6-msemen-open-layered-corner.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %100 | Easy |
| 5 | **Donut** | `level-391-food-donut.level.json` | 36×36 | 1296 | 7 | all | 5 | 62 | %96 | Easy |
| 6 | **Cinnamon Roll** | `level-2491-food-cinnamon-roll.level.json` | 36×36 | 1296 | 5 | all | 5 | 62 | %96 | Easy |
| 7 | **Baklava** | `level-3346-food-baklava.level.json` | 36×36 | 1296 | 9 | all | 5 | 66 | %96 | Easy |
| 8 | **Mantı Bowl** | `level-3348-food-manti-bowl.level.json` | 36×36 | 1296 | 10 | all | 5 | 64 | %96 | Easy |
| 9 | **Belgian Waffle** | `level-3350-food-belgian-waffle.level.json` | 36×36 | 1296 | 10 | all | 5 | 62 | %96 | Easy |
| 10 | **Cheese Ravioli** | `level-3351-food-cheese-ravioli.level.json` | 36×36 | 1296 | 10 | all | 5 | 51 | %96 | Easy |
| 11 | **Samosa** | `level-3352-food-samosa.level.json` | 36×36 | 1296 | 9 | all | 5 | 62 | %96 | Easy |
| 12 | **Gyoza Fan** | `level-3353-food-gyoza-fan.level.json` | 36×36 | 1296 | 11 | all | 5 | 60 | %96 | Easy |
| 13 | **Marble Cake** | `level-3354-food-marble-cake.level.json` | 36×36 | 1296 | 9 | all | 5 | 61 | %96 | Easy |
| 14 | **Paella Pan** | `level-3355-food-paella-pan.level.json` | 36×36 | 1296 | 11 | all | 5 | 65 | %96 | Easy |
| 15 | **Onigiri** | `level-3996-food-onigiri.level.json` | 48×36 | 1728 | 14 | all | 5 | 68 | %96 | Easy |
| 16 | **Kumpir** | `level-3999-food-kumpir.level.json` | 48×36 | 1728 | 15 | all | 5 | 62 | %96 | Easy |
| 17 | **Churros Cone** | `level-4001-food-churros-cone.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 18 | **Lemon Tart** | `level-4002-food-lemon-tart.level.json` | 48×36 | 1728 | 12 | all | 5 | 65 | %96 | Easy |
| 19 | **Tres Leches Slices** | `level-4003-food-tres-leches-slices.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 20 | **Cracked Creme Brulee** | `level-4006-fo3-creme-brulee-crust.level.json` | 48×36 | 1728 | 15 | all | 5 | 75 | %96 | Easy |
| 21 | **Omurice with a Ketchup Stripe** | `level-4007-fo3-omurice-ketchup.level.json` | 48×36 | 1728 | 15 | all | 5 | 72 | %96 | Easy |
| 22 | **Three-Egg Shakshuka** | `level-4008-fo3-shakshuka-three-eggs.level.json` | 48×36 | 1728 | 13 | all | 6 | 74 | %96 | Easy |
| 23 | **Purple Potato Causa Stack** | `level-4010-fo3-purple-potato-causa.level.json` | 48×36 | 1728 | 15 | all | 5 | 71 | %96 | Easy |
| 24 | **Cold Beet Saltibarsciai** | `level-4011-fo3-beet-saltibarsciai.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 25 | **Fish-Shaped Taiyaki** | `level-4012-fo3-fish-shaped-taiyaki.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 26 | **Boat-Shaped Khachapuri** | `level-4013-fo3-boat-shaped-khachapuri.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 27 | **Layered Mille-Feuille Slice** | `level-4014-fo3-mille-feuille-slice.level.json` | 48×36 | 1728 | 14 | all | 5 | 71 | %96 | Easy |
| 28 | **Nasi Lemak on a Banana Leaf** | `level-4015-fo3-banana-leaf-nasi-lemak.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 29 | **Folded Spinach Gozleme** | `level-4016-fo4-spinach-gozleme-fold.level.json` | 48×36 | 1728 | 12 | all | 5 | 64 | %96 | Easy |
| 30 | **Three Colorful Mochi Halves** | `level-4019-fo4-three-color-mochi-halves.level.json` | 48×36 | 1728 | 15 | all | 5 | 72 | %96 | Easy |
| 31 | **Purple Sticky Rice with Mango** | `level-4020-fo4-purple-sticky-rice-mango.level.json` | 48×36 | 1728 | 14 | all | 5 | 64 | %96 | Easy |
| 32 | **Freekeh Pilaf with a Vegetable Ring** | `level-4021-fo4-freekeh-vegetable-ring.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 33 | **White Idli in a Perforated Tray** | `level-4022-fo4-idli-perforated-tray.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %96 | Easy |
| 34 | **Griddled Arepa with Avocado Filling** | `level-4023-fo4-avocado-filled-arepa.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 35 | **Medovik with Thin Honey Layers** | `level-4024-fo4-medovik-thin-layers.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 36 | **Satay Skewers on a Banana Leaf** | `level-5700-fo5-satay-banana-leaf-fan.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 37 | **Spanish Tortilla with Potato Layers** | `level-5701-fo5-spanish-tortilla-wedge.level.json` | 48×36 | 1728 | 11 | all | 5 | 60 | %96 | Easy |
| 38 | **Tequeño with a Spiral Wrap and White Cheese** | `level-5703-fo5-tequeno-spiral-seam.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 39 | **Brigadeiros in Colorful Paper Cups** | `level-5704-fo5-brigadeiro-paper-cups.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %96 | Easy |
| 40 | **Lancashire Hotpot in a Crock** | `level-5705-fo5-lancashire-hotpot.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 41 | **Georgian Lobiani with Bean Filling** | `level-7959-fo6-georgian-lobiani-bean-cross-section.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 42 | **Pão de Queijo with Cracked Crusts** | `level-7960-fo6-pao-de-queijo-cracked-buns.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %96 | Easy |
| 43 | **Khao Soi with Crispy Noodles** | `level-7961-fo6-khao-soi-crunchy-noodles.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %96 | Easy |
| 44 | **Bobotie with an Egg Custard Top** | `level-7962-fo6-bobotie-egg-custard-top.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %96 | Easy |
| 45 | **Oyakodon with Egg and Scallions** | `level-7963-fo6-oyakodon-egg-and-scallions.level.json` | 48×36 | 1728 | 13 | all | 5 | 60 | %96 | Easy |
| 46 | **Pastel de Nata with Caramel Spots** | `level-7964-fo6-pasteis-de-nata-caramel-top.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 47 | **Haleem with Fried Onions and Lemon** | `level-7966-fo6-haleem-with-fried-onions-and-lemon.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %96 | Easy |
| 48 | **Spanakopita with a Spinach Corner** | `level-7967-fo6-spanakopita-spinach-corner.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %96 | Easy |
| 49 | **Fries** | `level-392-food-fries.level.json` | 36×36 | 1296 | 5 | all | 5 | 64 | %92 | Easy |
| 50 | **Hummus Plate** | `level-3349-food-hummus-plate.level.json` | 36×36 | 1296 | 11 | all | 5 | 63 | %92 | Easy |
| 51 | **Imam Bayildi** | `level-3998-food-imam-bayildi.level.json` | 48×36 | 1728 | 15 | all | 5 | 70 | %92 | Easy |
| 52 | **Preserved-Lemon Chicken Tagine** | `level-4009-fo3-lemon-chicken-tagine.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %92 | Easy |
| 53 | **Flammkuchen Slice with Onions** | `level-4018-fo4-onion-flammkuchen-slice.level.json` | 48×36 | 1728 | 14 | all | 5 | 66 | %92 | Easy |
| 54 | **Olive Khobz with Cross Scores** | `level-4025-fo4-olive-khobz-cross-score.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %92 | Easy |
| 55 | **Circassian Chicken with Paprika Oil** | `level-5696-fo5-circassian-chicken.level.json` | 48×36 | 1728 | 14 | all | 6 | 71 | %92 | Easy |
| 56 | **Split Scone with Butter and Jam** | `level-5698-fo5-scone-jam-butter.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %92 | Easy |
| 57 | **Karaage with a Lemon Wedge** | `level-5699-fo5-karaage-lemon.level.json` | 48×36 | 1728 | 11 | all | 6 | 61 | %92 | Easy |
| 58 | **Almond Pastilla with Cinnamon Lattice** | `level-5702-fo5-pastilla-cinnamon-crosshatch.level.json` | 48×36 | 1728 | 11 | all | 5 | 60 | %92 | Easy |
| 59 | **Cupcake** | `level-393-food-cupcake.level.json` | 36×36 | 1296 | 7 | all | 5 | 61 | %88 | Medium |
| 60 | **Onion Rings** | `level-2492-food-onion-rings.level.json` | 36×36 | 1296 | 6 | all | 5 | 66 | %88 | Medium |
| 61 | **Okonomiyaki with Zigzag Sauce** | `level-4017-fo4-okonomiyaki-zigzag-sauce.level.json` | 48×36 | 1728 | 12 | all | 5 | 58 | %88 | Medium |
| 62 | **Layered Halo-Halo with Ube** | `level-7968-fo6-halo-halo-ube-layered-glass.level.json` | 48×36 | 1728 | 14 | all | 5 | 63 | %88 | Medium |
| 63 | **Sandwich** | `level-394-food-sandwich.level.json` | 36×36 | 1296 | 7 | all | 5 | 54 | %83 | Medium |
| 64 | **Hot Dog** | `level-395-food-hot-dog.level.json` | 36×36 | 1296 | 6 | all | 5 | 57 | %79 | Medium |
| 65 | **Cheesecake** | `level-2493-food-cheesecake.level.json` | 36×36 | 1296 | 6 | all | 5 | 56 | %79 | Medium |
| 66 | **Cilbir Poached Eggs** | `level-4005-food-cilbir.level.json` | 48×36 | 1728 | 14 | all | 5 | 67 | %79 | Medium |
| 67 | **Burger** | `level-396-food-burger.level.json` | 36×36 | 1296 | 7 | all | 5 | 66 | %75 | Medium |
| 68 | **Brownie** | `level-2494-food-brownie.level.json` | 36×36 | 1296 | 6 | all | 5 | 61 | %71 | Medium |
| 69 | **Milkshake** | `level-2495-food-milkshake.level.json` | 36×36 | 1296 | 6 | all | 5 | 61 | %71 | Medium |
| 70 | **Tarhana Soup** | `level-4000-food-tarhana-soup.level.json` | 48×36 | 1728 | 15 | all | 5 | 72 | %71 | Medium |
| 71 | **Pizza** | `level-397-food-pizza.level.json` | 36×36 | 1296 | 6 | all | 5 | 54 | %67 | Medium |
| 72 | **Macaron** | `level-2496-food-macaron.level.json` | 36×36 | 1296 | 7 | all | 5 | 65 | %62 | Hard |
| 73 | **Muffin** | `level-2497-food-muffin.level.json` | 36×36 | 1296 | 7 | all | 5 | 62 | %62 | Hard |
| 74 | **Taco** | `level-398-food-taco.level.json` | 36×36 | 1296 | 7 | all | 5 | 60 | %58 | Hard |
| 75 | **Nachos** | `level-2498-food-nachos.level.json` | 36×36 | 1296 | 7 | all | 5 | 54 | %54 | Hard |
| 76 | **Kebab** | `level-2499-food-kebab.level.json` | 36×36 | 1296 | 7 | all | 5 | 60 | %54 | Hard |
| 77 | Ice Cream | `level-09-ice-cream.level.json` | 36×46 | 1656 | 7 | bottom | 5 | 62 | %50 | Hard |
| 78 | **Simit** | `level-2500-food-simit.level.json` | 36×36 | 1296 | 7 | all | 5 | 61 | %46 | Hard |
| 79 | **Lasagna** | `level-2501-food-lasagna.level.json` | 36×36 | 1296 | 8 | all | 5 | 64 | %46 | Hard |
| 80 | **Pancakes** | `level-399-food-pancakes.level.json` | 36×36 | 1296 | 7 | all | 5 | 60 | %42 | Expert |
| 81 | **Sushi** | `level-400-food-sushi.level.json` | 36×36 | 1296 | 7 | all | 5 | 60 | %38 | Expert |
| 82 | **Focaccia Tray** | `level-4004-food-focaccia-tray.level.json` | 48×36 | 1728 | 15 | all | 5 | 76 | %38 | Expert |
| 83 | **Omelette** | `level-2502-food-omelette.level.json` | 36×36 | 1296 | 9 | all | 5 | 64 | %33 | Expert |
| 84 | **Bibimbap Bowl** | `level-3997-food-bibimbap-bowl.level.json` | 48×36 | 1728 | 15 | all | 5 | 67 | %21 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Local Post Boat and Aft Mail Cabinet, North Sea Lightship with
  Lantern Tower, Indonesian Pinisi with Overlapping Sails, Nile Dahabiya with a Long Open Terrace, Bonito Fishing Boat
  with Spray Pipes, Buoy Inspection Boat with a Foldout Lab Deck, Split-Hull Hopper Barge, Irish Currach with Parallel
  Oars, Finnish Double-Ended Church Rowboat, Venetian Topo with a Low Cargo Deck), `LevelsToBeAdded/`'daki
  `active-theme-expansion-5/boats/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Lake Sailing Kayak with an Outrigger, Egyptian Felucca with
  Lateen Sail, Vaporetto with Open Boarding Deck, Surf Kayak and Its Raised Bow, Lighthouse Service Boat and Open
  Deck, Round Harbor Line-Handling Boat, Double Scull and Crossed Oars, Kerala Vallam with a High Stern, Electric
  Fjord Ferry and Charge Port, Wing-Sail Catamaran and Open Net), `LevelsToBeAdded/`'daki
  `active-theme-expansion-6/boats/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 84 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Canoe** | `level-401-boat-canoe.level.json` | 48×48 | 2304 | 7 | all | 5 | 72 | %100 | Easy |
| 2 | **Polynesian Outrigger Canoe** | `level-4400-boat-polynesian-outrigger-canoe.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %100 | Easy |
| 3 | **Harbor Fireboat** | `level-4402-boat-harbor-fireboat.level.json` | 48×36 | 1728 | 12 | all | 5 | 75 | %100 | Easy |
| 4 | **Baltic Three-Runner Ice Yacht** | `level-4409-bo3-baltic-three-runner-yacht.level.json` | 48×36 | 1728 | 14 | all | 5 | 71 | %100 | Easy |
| 5 | **Titicaca Reed Boat** | `level-4418-bo4-titicaca-reed-boat.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %100 | Easy |
| 6 | **Coastal Freighter with Deck Cranes** | `level-4424-bo4-coastal-freighter-deck-cranes.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %100 | Easy |
| 7 | **North Sea Lightship with Lantern Tower** | `level-5797-bo5-north-sea-lightship.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %100 | Easy |
| 8 | **Bonito Fishing Boat with Spray Pipes** | `level-5800-bo5-bonito-boat-spray-pipes.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %100 | Easy |
| 9 | **Irish Currach with Parallel Oars** | `level-5803-bo5-irish-currach-parallel-oars.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %100 | Easy |
| 10 | **Vaporetto with Open Boarding Deck** | `level-8061-bo6-venice-vaporetto-open-boarding.level.json` | 48×36 | 1728 | 12 | all | 5 | 74 | %100 | Easy |
| 11 | **Surf Kayak and Its Raised Bow** | `level-8062-bo6-surf-kayak-raised-bow.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %100 | Easy |
| 12 | **Kerala Vallam with a High Stern** | `level-8066-bo6-kerala-vallam-raised-stern.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %100 | Easy |
| 13 | **Wing-Sail Catamaran and Open Net** | `level-8068-bo6-wing-sail-catamaran-trampoline.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %100 | Easy |
| 14 | **Rowboat** | `level-402-boat-rowboat.level.json` | 48×48 | 2304 | 7 | all | 5 | 71 | %96 | Easy |
| 15 | **Kayak** | `level-2647-boat-kayak.level.json` | 48×48 | 2304 | 7 | all | 5 | 73 | %96 | Easy |
| 16 | **Hydrofoil** | `level-3446-boat-hydrofoil.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 17 | **Twin-Hull River Barge** | `level-3447-boat-twin-hull-river-barge.level.json` | 48×36 | 1728 | 15 | all | 5 | 68 | %96 | Easy |
| 18 | **Cable-Laying Ship** | `level-3448-boat-cable-laying-ship.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 19 | **Floating Crane Vessel** | `level-3449-boat-floating-crane-vessel.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 20 | **Three-Masted Schooner** | `level-3450-boat-three-masted-schooner.level.json` | 48×36 | 1728 | 12 | all | 5 | 74 | %96 | Easy |
| 21 | **Oceanographic Vessel** | `level-3451-boat-oceanographic-vessel.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 22 | **Sidewheel Canal Service Boat** | `level-3452-boat-canal-sidewheel-service-boat.level.json` | 48×36 | 1728 | 14 | all | 5 | 65 | %96 | Easy |
| 23 | **Sailing Trimaran** | `level-3453-boat-sailing-trimaran.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %96 | Easy |
| 24 | **Offshore Rescue Vessel** | `level-3454-boat-offshore-rescue-vessel.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 25 | **Seabed Dredger** | `level-3455-boat-seabed-dredger.level.json` | 48×36 | 1728 | 14 | all | 5 | 71 | %96 | Easy |
| 26 | **Bow-Ramp Ro-Ro Ship** | `level-4396-boat-bow-ramp-roro.level.json` | 48×36 | 1728 | 14 | all | 5 | 61 | %96 | Easy |
| 27 | **Double-Ended Car Ferry** | `level-4397-boat-double-ended-car-ferry.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 28 | **Sailing Dory** | `level-4398-boat-sailing-dory.level.json` | 48×36 | 1728 | 14 | all | 5 | 69 | %96 | Easy |
| 29 | **Wing-Sail Racing Boat** | `level-4399-boat-wing-sail-racer.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 30 | **High-Freeboard Pilot Boat** | `level-4401-boat-high-freeboard-pilot-boat.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 31 | **Glass-Bottom Tour Boat** | `level-4404-boat-glass-bottom-tour-boat.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %96 | Easy |
| 32 | **Buoy Service Vessel** | `level-4405-boat-buoy-service-vessel.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 33 | **Round Wicker Coracle** | `level-4407-bo3-round-wicker-coracle.level.json` | 48×36 | 1728 | 11 | all | 5 | 57 | %96 | Easy |
| 34 | **Lateen-Sail Nile Felucca** | `level-4408-bo3-nile-felucca.level.json` | 48×36 | 1728 | 13 | all | 5 | 62 | %96 | Easy |
| 35 | **Skin-On-Frame Inuit Umiak** | `level-4410-bo3-inuit-umiak.level.json` | 48×36 | 1728 | 14 | all | 5 | 71 | %96 | Easy |
| 36 | **Log-Sorting Workboat** | `level-4411-bo3-log-sorting-workboat.level.json` | 48×36 | 1728 | 15 | all | 5 | 73 | %96 | Easy |
| 37 | **Wave-Energy Service Catamaran** | `level-4412-bo3-wave-service-catamaran.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 38 | **Passenger Ship Evacuation Slide** | `level-4413-bo3-evacuation-slide-ship.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 39 | **Squid Fishing Boat at Night** | `level-4414-bo3-squid-fishing-lights.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %96 | Easy |
| 40 | **Twin-Scoop Harbor Litter Skimmer** | `level-4415-bo3-harbor-litter-skimmer.level.json` | 48×36 | 1728 | 13 | all | 5 | 62 | %96 | Easy |
| 41 | **Thames Sailing Barge** | `level-4416-bo4-thames-sailing-barge.level.json` | 48×36 | 1728 | 12 | all | 5 | 64 | %96 | Easy |
| 42 | **Fish Processor with Stern Lifeboat** | `level-4417-bo4-stern-lifeboat-fish-processor.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 43 | **Junk with Red Batten Sails** | `level-4419-bo4-red-batten-junk.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 44 | **Self-Righting River Escort Boat** | `level-4420-bo4-self-righting-river-escort.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 45 | **Flat-Bow Pontoon Tow Boat** | `level-4421-bo4-ponton-tow-boat.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 46 | **Mussel Harvest Barge Hatches** | `level-4422-bo4-mussel-harvest-hatches.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 47 | **Stern Ramp Buoy Service Boat** | `level-4423-bo4-stern-ramp-buoy-service.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 48 | **Research Raft with Folding Outriggers** | `level-4425-bo4-folding-research-raft-outriggers.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %96 | Easy |
| 49 | **Local Post Boat and Aft Mail Cabinet** | `level-5796-bo5-local-post-boat-cabinet.level.json` | 48×36 | 1728 | 12 | all | 5 | 63 | %96 | Easy |
| 50 | **Indonesian Pinisi with Overlapping Sails** | `level-5798-bo5-pinisi-tiered-sails.level.json` | 48×36 | 1728 | 13 | all | 5 | 63 | %96 | Easy |
| 51 | **Nile Dahabiya with a Long Open Terrace** | `level-5799-bo5-dahabiya-open-terrace.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 52 | **Buoy Inspection Boat with a Foldout Lab Deck** | `level-5801-bo5-buoy-inspection-foldout-lab.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 53 | **Split-Hull Hopper Barge** | `level-5802-bo5-split-hull-hopper-barge.level.json` | 48×36 | 1728 | 11 | all | 5 | 63 | %96 | Easy |
| 54 | **Finnish Double-Ended Church Rowboat** | `level-5804-bo5-finnish-long-church-rowboat.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 55 | **Venetian Topo with a Low Cargo Deck** | `level-5805-bo5-venetian-topo-low-cargo-deck.level.json` | 48×36 | 1728 | 13 | all | 5 | 70 | %96 | Easy |
| 56 | **Lake Sailing Kayak with an Outrigger** | `level-8059-bo6-lake-kayak-sail-outrigger.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 57 | **Egyptian Felucca with Lateen Sail** | `level-8060-bo6-egyptian-felucca-lateen-sail.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 58 | **Lighthouse Service Boat and Open Deck** | `level-8063-bo6-lighthouse-service-boat.level.json` | 48×36 | 1728 | 14 | all | 5 | 70 | %96 | Easy |
| 59 | **Round Harbor Line-Handling Boat** | `level-8064-bo6-harbor-line-handling-boat.level.json` | 48×36 | 1728 | 13 | all | 5 | 72 | %96 | Easy |
| 60 | **Double Scull and Crossed Oars** | `level-8065-bo6-double-scull-crossed-oars.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 61 | **Electric Fjord Ferry and Charge Port** | `level-8067-bo6-fjord-electric-ferry.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 62 | **Sailboat** | `level-403-boat-sailboat.level.json` | 48×48 | 2304 | 8 | all | 5 | 66 | %92 | Easy |
| 63 | **Rubber Dinghy** | `level-2648-boat-rubber-dinghy.level.json` | 48×48 | 2304 | 8 | all | 5 | 67 | %92 | Easy |
| 64 | **Semi-Submersible Observation Boat** | `level-4403-boat-semi-submersible-observation-boat.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %92 | Easy |
| 65 | **Black Sea Taka High Stem** | `level-4406-bo3-black-sea-taka.level.json` | 48×36 | 1728 | 12 | all | 5 | 64 | %92 | Easy |
| 66 | **Jet Ski** | `level-404-boat-jet-ski.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %88 | Medium |
| 67 | **Catamaran** | `level-2649-boat-catamaran.level.json` | 48×48 | 2304 | 8 | all | 5 | 61 | %88 | Medium |
| 68 | **Speedboat** | `level-405-boat-speedboat.level.json` | 48×48 | 2304 | 7 | sides | 5 | 65 | %83 | Medium |
| 69 | **Icebreaker** | `level-2650-boat-icebreaker.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %83 | Medium |
| 70 | **Fishing Boat** | `level-406-boat-fishing-boat.level.json` | 48×48 | 2304 | 10 | all | 5 | 72 | %79 | Medium |
| 71 | **Lifeboat** | `level-2651-boat-lifeboat.level.json` | 48×48 | 2304 | 8 | all | 5 | 68 | %79 | Medium |
| 72 | **Tugboat** | `level-407-boat-tugboat.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %75 | Medium |
| 73 | **Hovercraft** | `level-2652-boat-hovercraft.level.json` | 48×48 | 2304 | 8 | all | 5 | 66 | %75 | Medium |
| 74 | **Aircraft Carrier** | `level-2653-boat-aircraft-carrier.level.json` | 48×48 | 2304 | 8 | sides | 5 | 68 | %71 | Medium |
| 75 | **Gondola** | `level-2654-boat-gondola.level.json` | 48×48 | 2304 | 10 | all | 5 | 71 | %67 | Medium |
| 76 | **Submarine** | `level-408-boat-submarine.level.json` | 48×48 | 2304 | 7 | all | 5 | 70 | %67 | Medium |
| 77 | **Houseboat** | `level-2655-boat-houseboat.level.json` | 48×48 | 2304 | 10 | all | 5 | 66 | %62 | Hard |
| 78 | **Paddle Steamer** | `level-2656-boat-paddle-steamer.level.json` | 48×48 | 2304 | 8 | all | 5 | 68 | %62 | Hard |
| 79 | **Ferry** | `level-409-boat-ferry.level.json` | 48×48 | 2304 | 9 | all | 5 | 70 | %58 | Hard |
| 80 | **Viking Longship** | `level-2657-boat-viking-longship.level.json` | 48×48 | 2304 | 8 | all | 5 | 64 | %54 | Hard |
| 81 | **Dragon Boat** | `level-2658-boat-dragon-boat.level.json` | 48×48 | 2304 | 9 | sides | 5 | 70 | %54 | Hard |
| 82 | **Yacht** | `level-410-boat-yacht.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %50 | Hard |
| 83 | **Cargo Ship** | `level-411-boat-cargo-ship.level.json` | 48×48 | 2304 | 11 | all | 5 | 74 | %42 | Expert |
| 84 | **Cruise Ship** | `level-412-boat-cruise-ship.level.json` | 48×48 | 2304 | 10 | all | 5 | 74 | %38 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (STOL Utility Plane Landing on Grass, Human-Powered Plane with
  a Canoe Cabin, V-Tail Propeller Touring Plane, Dornier Do X Flying Boat, Civil Cargo Plane with Two Upper Aft Props,
  Glider with Raised Wing Airbrakes, High-Altitude Observation Aircraft with Infrared Pod, Open-Seat Sightseeing
  Biplane, Self-Launching Glider with Folding Propeller, Beluga-Type Bulbous Cargo Aircraft), `LevelsToBeAdded/`'daki
  `active-theme-expansion-5/aircraft/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Powered Paraglider and Pilot Harness, Blended-Wing Passenger
  Aircraft, Parasol Monoplane and Open Struts, Box-Wing Aircraft Front View, Research Aircraft with Pusher Props,
  Aerobatic Biplane with N Struts, Flying-Wing Glider and Tip Fins, Square Test Airframe with Three Props, Twin-Boom
  Survey Aircraft from Behind, Trainer Aircraft with Close-Mounted Float), `LevelsToBeAdded/`'daki
  `active-theme-expansion-6/aircraft/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 84 bölüm.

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
| 12 | **STOL Utility Plane Landing on Grass** | `level-5806-ar5-stol-grass-landing.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %100 | Easy |
| 13 | **V-Tail Propeller Touring Plane** | `level-5808-ar5-v-tail-touring-propeller.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %100 | Easy |
| 14 | **Dornier Do X Flying Boat** | `level-5809-ar5-dornier-do-x-tandem-engines.level.json` | 48×36 | 1728 | 9 | all | 5 | 74 | %100 | Easy |
| 15 | **Glider with Raised Wing Airbrakes** | `level-5811-ar5-glider-wing-airbrakes.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %100 | Easy |
| 16 | **Parasol Monoplane and Open Struts** | `level-8071-af6-parasol-monoplane-open-struts.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %100 | Easy |
| 17 | **Twin-Boom Survey Aircraft from Behind** | `level-8077-af6-twin-boom-survey-aircraft.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %100 | Easy |
| 18 | **Trainer Aircraft with Close-Mounted Float** | `level-8078-af6-trainer-retracted-float-profile.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %100 | Easy |
| 19 | **Hot Air Balloon** | `level-414-air-hot-air-balloon.level.json` | 48×36 | 1728 | 6 | all | 5 | 61 | %96 | Easy |
| 20 | **Supersonic Jet** | `level-2659-air-supersonic-jet.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %96 | Easy |
| 21 | **Motor Glider** | `level-3456-air-motor-glider.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 22 | **Uncrewed Cargo Wing** | `level-3457-air-uncrewed-cargo-wing.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 23 | **Twin-Fuselage Carrier** | `level-3458-air-twin-fuselage-carrier.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %96 | Easy |
| 24 | **Scientific Observation Aircraft** | `level-3459-air-scientific-observation-aircraft.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 25 | **Solar-Powered Aircraft** | `level-3460-air-solar-powered-aircraft.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 26 | **Stratospheric Research Balloon** | `level-3461-air-stratospheric-research-balloon.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 27 | **Vertical Tail-Sitter** | `level-3462-air-vertical-tail-sitter.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 28 | **Tandem-Rotor Heavy Helicopter** | `level-3464-air-tandem-rotor-heavy-helicopter.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 29 | **Amphibious Ultralight** | `level-3465-air-amphibious-ultralight.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %96 | Easy |
| 30 | **Three-Blade Propeller Plane** | `level-4426-air-three-blade-propeller-plane.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 31 | **Asymmetric Experimental Aircraft** | `level-4427-air-asymmetric-experimental-aircraft.level.json` | 48×36 | 1728 | 10 | all | 5 | 56 | %96 | Easy |
| 32 | **Round-Wing Experimental Aircraft** | `level-4428-air-round-wing-experimental-aircraft.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 33 | **Delta-Wing Research Aircraft** | `level-4429-air-delta-wing-research-aircraft.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 34 | **Pusher-Propeller Cabin Sport Aircraft** | `level-4431-air-pusher-propeller-sport-aircraft.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 35 | **Rear-Engine Trijet Airliner** | `level-4432-air-rear-engine-trijet.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %96 | Easy |
| 36 | **Nose-Loading Cargo Plane** | `level-4433-air-nose-loading-cargo-plane.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 37 | **Bubble-Cockpit Observation Helicopter** | `level-4434-air-bubble-cockpit-observation-helicopter.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 38 | **Civil Coaxial Rotor Helicopter** | `level-4435-air-civil-coaxial-helicopter.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 39 | **Wingless Lifting Body Test Aircraft** | `level-4438-af3-wingless-lifting-body.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 40 | **Widebody with Folding Wingtips** | `level-4441-af3-folding-wingtip-airliner.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 41 | **Hybrid Airship with Horizontal Propellers** | `level-4442-af3-hybrid-envelope-airship.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %96 | Easy |
| 42 | **Single-Seat Ducted Air Taxi Concept** | `level-4443-af3-ducted-prop-air-taxi.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 43 | **High-Wing Cargo Glider with Ramp** | `level-4447-ai4-high-wing-cargo-glider.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %96 | Easy |
| 44 | **Unequal Tandem Wing Research Aircraft** | `level-4449-ai4-tandem-wing-research-aircraft.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 45 | **Flight Simulator Instructor Cutaway** | `level-4453-ai4-simulator-instructor-cutaway.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 46 | **Ground-Effect Twin-Fan Prototype** | `level-4454-ai4-ground-effect-twin-fans.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %96 | Easy |
| 47 | **Airbag Landing for a Weather Probe Carrier** | `level-4455-ai4-weather-probe-airbag-carrier.level.json` | 48×36 | 1728 | 12 | all | 5 | 74 | %96 | Easy |
| 48 | **Human-Powered Plane with a Canoe Cabin** | `level-5807-ar5-pedal-powered-kano-cabin.level.json` | 48×36 | 1728 | 11 | all | 5 | 60 | %96 | Easy |
| 49 | **Civil Cargo Plane with Two Upper Aft Props** | `level-5810-ar5-upper-aft-propeller-cargo.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 50 | **High-Altitude Observation Aircraft with Infrared Pod** | `level-5812-ar5-high-altitude-infrared-sensor.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 51 | **Open-Seat Sightseeing Biplane** | `level-5813-ar5-open-seat-sightseeing-biplane.level.json` | 48×36 | 1728 | 12 | all | 5 | 64 | %96 | Easy |
| 52 | **Self-Launching Glider with Folding Propeller** | `level-5814-ar5-self-launch-glider-folding-prop.level.json` | 48×36 | 1728 | 12 | all | 5 | 64 | %96 | Easy |
| 53 | **Beluga-Type Bulbous Cargo Aircraft** | `level-5815-ar5-beluga-bulbous-freight.level.json` | 48×36 | 1728 | 7 | all | 5 | 58 | %96 | Easy |
| 54 | **Powered Paraglider and Pilot Harness** | `level-8069-af6-powered-paraglider-pilot-harness.level.json` | 48×36 | 1728 | 9 | all | 5 | 58 | %96 | Easy |
| 55 | **Blended-Wing Passenger Aircraft** | `level-8070-af6-blended-wing-passenger-concept.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %96 | Easy |
| 56 | **Box-Wing Aircraft Front View** | `level-8072-af6-closed-box-wing-front.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 57 | **Research Aircraft with Pusher Props** | `level-8073-af6-pusher-prop-research-plane.level.json` | 48×36 | 1728 | 12 | all | 5 | 65 | %96 | Easy |
| 58 | **Aerobatic Biplane with N Struts** | `level-8074-af6-biplane-n-shaped-struts.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 59 | **Flying-Wing Glider and Tip Fins** | `level-8075-af6-flying-wing-glider-winglets.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %96 | Easy |
| 60 | **Square Test Airframe with Three Props** | `level-8076-af6-three-parallel-prop-test-frame.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 61 | **Blimp** | `level-415-air-blimp.level.json` | 48×48 | 2304 | 7 | all | 5 | 65 | %92 | Easy |
| 62 | **Business Jet** | `level-2660-air-business-jet.level.json` | 48×48 | 2304 | 5 | all | 5 | 70 | %92 | Easy |
| 63 | **Annular-Wing Aircraft Concept** | `level-4430-air-annular-wing-concept.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %92 | Easy |
| 64 | **Glider** | `level-416-air-glider.level.json` | 48×48 | 2304 | 5 | all | 5 | 66 | %88 | Medium |
| 65 | **Air Ambulance** | `level-2661-air-ambulance.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %88 | Medium |
| 66 | **Four-Rotor Cyclocopter Concept** | `level-4436-af3-four-wheel-cyclocopter.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %88 | Medium |
| 67 | **Biplane** | `level-417-air-biplane.level.json` | 48×48 | 2304 | 6 | all | 5 | 61 | %83 | Medium |
| 68 | **Gyrocopter** | `level-2662-air-gyrocopter.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %83 | Medium |
| 69 | **Propeller Plane** | `level-418-air-propeller-plane.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %79 | Medium |
| 70 | **Paraglider** | `level-2663-air-paraglider.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %79 | Medium |
| 71 | **Seaplane** | `level-419-air-seaplane.level.json` | 48×48 | 2304 | 7 | all | 5 | 63 | %75 | Medium |
| 72 | **Tiltrotor** | `level-2664-air-tiltrotor.level.json` | 48×48 | 2304 | 6 | all | 5 | 61 | %75 | Medium |
| 73 | **Hang Glider** | `level-2665-air-hang-glider.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %71 | Medium |
| 74 | **Crop Duster** | `level-2666-air-crop-duster.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %71 | Medium |
| 75 | **Helicopter** | `level-420-air-helicopter.level.json` | 48×48 | 2304 | 6 | all | 5 | 74 | %67 | Medium |
| 76 | **Stunt Plane** | `level-2667-air-stunt-plane.level.json` | 48×48 | 2304 | 7 | all | 5 | 63 | %62 | Hard |
| 77 | **Water Bomber** | `level-2668-air-water-bomber.level.json` | 48×48 | 2304 | 8 | all | 5 | 71 | %62 | Hard |
| 78 | **Drone** | `level-421-air-drone.level.json` | 48×48 | 2304 | 7 | all | 5 | 64 | %58 | Hard |
| 79 | **Control Tower** | `level-2669-air-control-tower.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %54 | Hard |
| 80 | **Fighter Jet** | `level-422-air-fighter-jet.level.json` | 48×48 | 2304 | 7 | all | 5 | 68 | %50 | Hard |
| 81 | **Tethered Balloon with Camera Ring** | `level-4450-ai4-tethered-observation-balloon.level.json` | 48×36 | 1728 | 10 | all | 6 | 66 | %50 | Hard |
| 82 | **Airport** | `level-2670-air-airport.level.json` | 48×48 | 2304 | 11 | all | 5 | 71 | %46 | Hard |
| 83 | **Cargo Plane** | `level-423-air-cargo-plane.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %42 | Expert |
| 84 | **Airliner** | `level-424-air-airliner.level.json` | 48×48 | 2304 | 9 | all | 5 | 70 | %38 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Historic Streetcar on a Turntable, Hi-Rail Service Truck with
  Lowered Rail Wheels, Articulated Tracked Forest Carrier, Balloon-Tire Coastal Survey Vehicle, Low Recumbent Tadpole
  Trike, Glass-Roof Panoramic Rail Coach, Rural Train Door with Two Boarding Steps, Hillside Handcart with Brake
  Shoes, Vineyard Straddle Harvester, Rubber-Guided Tunnel Maintenance Vehicle), `LevelsToBeAdded/`'daki
  `active-theme-expansion-5/land-vehicles/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %96–%96); eski bölümlerin dosyaları ve kendi aralarındaki sıraları
  değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Snowplow V Blade from the Front, Road-Rail Maintenance Pickup
  and Guide Wheels, Forest Forwarder with an Open Grapple, Warehouse Order Picker and Raised Platform, Six-Wheel
  Amphibious Terrain Vehicle, Rubber-Tired Tram with a Single Guide Rail, Mountain Rack Railway and Center Gear,
  Low-Floor Shuttle with Side Ramp, High-Clearance Vineyard Harvester, Orchard Train and Fruit Crates from Above),
  `LevelsToBeAdded/`'daki `active-theme-expansion-6/land-vehicles/` paketinden; dosyaları raftakilerden sonraki
  numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %96–%71); eski bölümlerin dosyaları
  ve kendi aralarındaki sıraları değişmedi. Tema artık 84 bölüm.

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
| 38 | **Historic Streetcar on a Turntable** | `level-5816-lv5-historic-streetcar-turntable.level.json` | 48×36 | 1728 | 11 | all | 5 | 62 | %96 | Easy |
| 39 | **Hi-Rail Service Truck with Lowered Rail Wheels** | `level-5817-lv5-hi-rail-service-truck.level.json` | 48×36 | 1728 | 13 | all | 5 | 71 | %96 | Easy |
| 40 | **Articulated Tracked Forest Carrier** | `level-5818-lv5-articulated-tracked-forest-carrier.level.json` | 48×36 | 1728 | 14 | all | 5 | 69 | %96 | Easy |
| 41 | **Balloon-Tire Coastal Survey Vehicle** | `level-5819-lv5-balloon-tire-coast-survey.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 42 | **Low Recumbent Tadpole Trike** | `level-5820-lv5-recumbent-tadpole-trike.level.json` | 48×36 | 1728 | 14 | all | 5 | 73 | %96 | Easy |
| 43 | **Glass-Roof Panoramic Rail Coach** | `level-5821-lv5-panoramic-valley-coach.level.json` | 48×36 | 1728 | 14 | all | 5 | 61 | %96 | Easy |
| 44 | **Rural Train Door with Two Boarding Steps** | `level-5822-lv5-rural-train-folded-step-access.level.json` | 48×36 | 1728 | 13 | all | 5 | 70 | %96 | Easy |
| 45 | **Hillside Handcart with Brake Shoes** | `level-5823-lv5-hill-handcart-brake-shoes.level.json` | 48×36 | 1728 | 13 | all | 5 | 71 | %96 | Easy |
| 46 | **Vineyard Straddle Harvester** | `level-5824-lv5-vineyard-straddle-harvester.level.json` | 48×36 | 1728 | 15 | all | 5 | 72 | %96 | Easy |
| 47 | **Rubber-Guided Tunnel Maintenance Vehicle** | `level-5825-lv5-rubber-guided-tunnel-service-vehicle.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 48 | **Snowplow V Blade from the Front** | `level-8079-lv6-snowplow-v-blade-front.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 49 | **Road-Rail Maintenance Pickup and Guide Wheels** | `level-8080-lv6-hi-rail-pickup-wheel-modes.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 50 | **Forest Forwarder with an Open Grapple** | `level-8081-lv6-forest-forwarder-articulated-grapple.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %96 | Easy |
| 51 | **Six-Wheel Amphibious Terrain Vehicle** | `level-8083-lv6-six-wheel-amphibious-atv.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 52 | **Mountain Rack Railway and Center Gear** | `level-8085-lv6-rack-railway-center-gear.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 53 | **Low-Floor Shuttle with Side Ramp** | `level-8086-lv6-accessible-shuttle-side-ramp.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 54 | **High-Clearance Vineyard Harvester** | `level-8087-lv6-vineyard-straddle-harvester.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 55 | **Motorcycle** | `level-427-land-motorcycle.level.json` | 48×48 | 2304 | 8 | all | 5 | 68 | %92 | Easy |
| 56 | **Armored Truck** | `level-2672-land-armored-truck.level.json` | 48×48 | 2304 | 9 | all | 5 | 63 | %92 | Easy |
| 57 | **Articulated City Bus** | `level-3470-land-articulated-city-bus.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %92 | Easy |
| 58 | **Rubber-Tyred Metro** | `level-4459-land-rubber-tyred-metro.level.json` | 48×36 | 1728 | 12 | all | 5 | 77 | %92 | Easy |
| 59 | **Narrow-Street Dual-Station Service Vehicle** | `level-4476-lv4-dual-wheel-street-service.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %92 | Easy |
| 60 | **Warehouse Order Picker and Raised Platform** | `level-8082-lv6-warehouse-order-picker-mast.level.json` | 48×36 | 1728 | 12 | all | 5 | 64 | %92 | Easy |
| 61 | **Rubber-Tired Tram with a Single Guide Rail** | `level-8084-lv6-rubber-tired-tram-center-guide.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %92 | Easy |
| 62 | **Go-Kart** | `level-428-land-go-kart.level.json` | 48×48 | 2304 | 8 | all | 5 | 71 | %88 | Medium |
| 63 | **Unicycle** | `level-2673-land-unicycle.level.json` | 48×48 | 2304 | 9 | all | 5 | 70 | %88 | Medium |
| 64 | **Tunnel Wall Washing Bus** | `level-4471-lv3-tunnel-wall-washer.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %88 | Medium |
| 65 | **Delivery Van** | `level-429-land-delivery-van.level.json` | 48×48 | 2304 | 9 | all | 5 | 71 | %83 | Medium |
| 66 | **Cable Car** | `level-2674-land-cable-car.level.json` | 48×48 | 2304 | 8 | sides | 5 | 71 | %83 | Medium |
| 67 | **Ambulance** | `level-430-land-ambulance.level.json` | 48×48 | 2304 | 9 | all | 5 | 71 | %79 | Medium |
| 68 | **Tandem Bicycle** | `level-2675-land-tandem-bicycle.level.json` | 48×48 | 2304 | 9 | sides | 5 | 70 | %79 | Medium |
| 69 | **Police Car** | `level-431-land-police-car.level.json` | 48×48 | 2304 | 9 | all | 5 | 69 | %75 | Medium |
| 70 | **Snowplow** | `level-2676-land-snowplow.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %75 | Medium |
| 71 | **Travel Trailer** | `level-3471-land-travel-trailer.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %75 | Medium |
| 72 | **Horse Carriage** | `level-2677-land-horse-carriage.level.json` | 48×48 | 2304 | 9 | all | 5 | 78 | %71 | Medium |
| 73 | **Subway Train** | `level-2678-land-subway-train.level.json` | 48×48 | 2304 | 10 | all | 5 | 62 | %71 | Medium |
| 74 | **Orchard Train and Fruit Crates from Above** | `level-8088-lv6-orchard-fruit-crate-train.level.json` | 48×36 | 1728 | 12 | all | 6 | 71 | %71 | Medium |
| 75 | **Camper Van** | `level-432-land-camper-van.level.json` | 48×48 | 2304 | 10 | all | 5 | 74 | %67 | Medium |
| 76 | **Rickshaw** | `level-2679-land-rickshaw.level.json` | 48×48 | 2304 | 11 | all | 5 | 75 | %62 | Hard |
| 77 | **Funicular** | `level-2680-land-funicular.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %62 | Hard |
| 78 | **Garbage Truck** | `level-433-land-garbage-truck.level.json` | 48×48 | 2304 | 11 | all | 5 | 70 | %58 | Hard |
| 79 | **Food Truck** | `level-2681-land-food-truck.level.json` | 48×48 | 2304 | 11 | all | 5 | 71 | %54 | Hard |
| 80 | **Freight Train** | `level-2682-land-freight-train.level.json` | 48×48 | 2304 | 11 | all | 5 | 73 | %54 | Hard |
| 81 | **Monster Truck** | `level-434-land-monster-truck.level.json` | 48×48 | 2304 | 10 | all | 5 | 74 | %50 | Hard |
| 82 | **Tram** | `level-435-land-tram.level.json` | 48×48 | 2304 | 9 | all | 5 | 72 | %42 | Expert |
| 83 | **Steam Train** | `level-436-land-steam-train.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %38 | Expert |
| 84 | **Mobile Library** | `level-3469-land-mobile-library.level.json` | 48×36 | 1728 | 15 | all | 5 | 66 | %38 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Jaw Harp and Vibrating Reed, Tibetan Singing Bowl and Wooden
  Striker, Angklung with Bamboo Tubes, Serpent with Large Finger Holes, Korean Moktak and Its Resonant Slot, Shekere
  with a Beaded Net, Koto Strings and Bridges, Paired Musical Spoons on a Strap, Bowed Saw and Curved Steel Blade,
  Indian Ghatam Clay Percussion Pot), `LevelsToBeAdded/`'daki `active-theme-expansion-5/instruments/` paketinden;
  dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları
  %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Bansuri Wraps and Finger Holes, Estonian Kannel and Fanned
  Strings, Bendir Rim and Two Buzzing Strings, Bombo Legüero with V Lacing, Didgeridoo with a Flared Wooden Bell,
  Alphorn with Upturned Bell, Ghatam Rim and Playing Hands, Kendang with Two Unequal Heads, Japanese Shō and Bamboo
  Pipes, Peruvian Cajón Panel and Rear Sound Hole), `LevelsToBeAdded/`'daki `active-theme-expansion-6/instruments/`
  paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma
  oranları %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 84 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Music Triangle** | `level-437-music-triangle.level.json` | 48×36 | 1728 | 5 | all | 5 | 72 | %100 | Easy |
| 2 | **Oud** | `level-3479-music-oud.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %100 | Easy |
| 3 | **Alphorn and Wooden Stand** | `level-4488-music-alphorn-wooden-stand.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %100 | Easy |
| 4 | **Double-Bend Bass Clarinet** | `level-4504-in3-low-bass-clarinet.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %100 | Easy |
| 5 | **Two-Antenna Theremin** | `level-4505-in3-theremin-antennas.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %100 | Easy |
| 6 | **Rebab with Hide Soundboard** | `level-4507-in4-rebab-hide-soundboard.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %100 | Easy |
| 7 | **Seated Wooden Cajón** | `level-4511-in4-seated-wooden-cajon.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %100 | Easy |
| 8 | **Jaw Harp and Vibrating Reed** | `level-5826-in5-jaw-harp-vibrating-reed.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %100 | Easy |
| 9 | **Serpent with Large Finger Holes** | `level-5829-in5-serpent-wind-instrument.level.json` | 48×36 | 1728 | 7 | all | 5 | 71 | %100 | Easy |
| 10 | **Bansuri Wraps and Finger Holes** | `level-8089-in6-bansuri-wraps-and-finger-holes.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %100 | Easy |
| 11 | **Ghatam Rim and Playing Hands** | `level-8095-in6-ghatam-clay-pot-and-hands.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %100 | Easy |
| 12 | **Japanese Shō and Bamboo Pipes** | `level-8097-in6-japanese-sho-bamboo-pipes.level.json` | 48×36 | 1728 | 6 | all | 5 | 71 | %100 | Easy |
| 13 | **Maracas** | `level-438-music-maracas.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 14 | **Harmonica** | `level-2695-music-harmonica.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %96 | Easy |
| 15 | **Kalimba** | `level-3476-music-kalimba.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 16 | **Ocarina** | `level-3477-music-ocarina.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %96 | Easy |
| 17 | **Baglama** | `level-3478-music-baglama.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %96 | Easy |
| 18 | **Ney Flute** | `level-3480-music-ney.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %96 | Easy |
| 19 | **Qanun** | `level-3481-music-qanun.level.json` | 48×36 | 1728 | 6 | all | 5 | 61 | %96 | Easy |
| 20 | **Kemence** | `level-3482-music-kemence.level.json` | 48×36 | 1728 | 7 | all | 5 | 59 | %96 | Easy |
| 21 | **Steelpan** | `level-3483-music-steelpan.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 22 | **Hurdy-Gurdy** | `level-3484-music-hurdy-gurdy.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 23 | **Glass Harmonica** | `level-3485-music-glass-harmonica.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 24 | **Double-Reed Duduk** | `level-4486-music-double-reed-duduk.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 25 | **Bandoneon** | `level-4487-music-bandoneon.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 26 | **Balafon** | `level-4489-music-balafon.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 27 | **Hang Drum** | `level-4490-music-hang-drum.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 28 | **Bodhrán** | `level-4491-music-bodhran.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 29 | **Erhu** | `level-4493-music-erhu.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 30 | **Nyckelharpa** | `level-4494-music-nyckelharpa.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 31 | **Vibraphone** | `level-4495-music-vibraphone.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 32 | **Dizi Flute Membrane Window** | `level-4496-in3-dizi-membrane-window.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 33 | **Seated Pedal Harmonium** | `level-4498-in3-seated-pedal-harmonium.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 34 | **Single-Resonator Berimbau** | `level-4500-in3-berimbau-gourd.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 35 | **Polished Sousaphone** | `level-4501-in3-sousaphone-wrap.level.json` | 48×36 | 1728 | 10 | all | 5 | 76 | %96 | Easy |
| 36 | **Two-Tongued Teponaztli** | `level-4502-in3-teponaztli-dual-tongue.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %96 | Easy |
| 37 | **Copper Orchestral Timpani** | `level-4503-in3-copper-timpani.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 38 | **Two Rows of an Andean Siku** | `level-4506-in4-andean-siku-two-rows.level.json` | 48×36 | 1728 | 7 | all | 5 | 67 | %96 | Easy |
| 39 | **Theorbo's Extended Bass Strings** | `level-4508-in4-theorbo-extended-bass-strings.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %96 | Easy |
| 40 | **Santur and Two Mallets** | `level-4509-in4-trapezoid-santur-mallets.level.json` | 48×36 | 1728 | 7 | all | 5 | 57 | %96 | Easy |
| 41 | **Floor-Resting Didgeridoo** | `level-4510-in4-long-didgeridoo.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 42 | **Gourd Kora with Split String Fans** | `level-4512-in4-gourd-kora-string-fans.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %96 | Easy |
| 43 | **Taiko with Two Large Sticks** | `level-4513-in4-taiko-two-large-sticks.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 44 | **Jouhikko with a Bowed Frame** | `level-4514-in4-jouhikko-bowed-frame.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %96 | Easy |
| 45 | **Cuíca Friction Drum** | `level-4515-in4-cuica-friction-drum.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %96 | Easy |
| 46 | **Tibetan Singing Bowl and Wooden Striker** | `level-5827-in5-tibetan-singing-bowl.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %96 | Easy |
| 47 | **Angklung with Bamboo Tubes** | `level-5828-in5-angklung-bamboo-frame.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %96 | Easy |
| 48 | **Korean Moktak and Its Resonant Slot** | `level-5830-in5-korean-moktak-slot.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %96 | Easy |
| 49 | **Shekere with a Beaded Net** | `level-5831-in5-shekere-beaded-gourd.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 50 | **Koto Strings and Bridges** | `level-5832-in5-japanese-koto-strings.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %96 | Easy |
| 51 | **Paired Musical Spoons on a Strap** | `level-5833-in5-strapped-musical-spoons.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %96 | Easy |
| 52 | **Bowed Saw and Curved Steel Blade** | `level-5834-in5-bowed-saw-curved-steel.level.json` | 48×36 | 1728 | 9 | all | 5 | 59 | %96 | Easy |
| 53 | **Indian Ghatam Clay Percussion Pot** | `level-5835-in5-indian-ghatam-clay-pot.level.json` | 48×36 | 1728 | 7 | all | 5 | 71 | %96 | Easy |
| 54 | **Estonian Kannel and Fanned Strings** | `level-8090-in6-estonian-kannel-fan-strings.level.json` | 48×36 | 1728 | 7 | all | 5 | 72 | %96 | Easy |
| 55 | **Bendir Rim and Two Buzzing Strings** | `level-8091-in6-bendir-front-back-buzz-strings.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %96 | Easy |
| 56 | **Bombo Legüero with V Lacing** | `level-8092-in6-bombo-leguero-v-lacing.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %96 | Easy |
| 57 | **Didgeridoo with a Flared Wooden Bell** | `level-8093-in6-didgeridoo-flared-wood-bell.level.json` | 48×36 | 1728 | 7 | all | 5 | 59 | %96 | Easy |
| 58 | **Alphorn with Upturned Bell** | `level-8094-in6-alphorn-curved-alpine-bell.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %96 | Easy |
| 59 | **Kendang with Two Unequal Heads** | `level-8096-in6-kendang-two-drum-heads.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %96 | Easy |
| 60 | **Peruvian Cajón Panel and Rear Sound Hole** | `level-8098-in6-peruvian-cajon-panel-sound-hole.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %96 | Easy |
| 61 | **Tambourine** | `level-439-music-tambourine.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %92 | Easy |
| 62 | **French Horn** | `level-2696-music-french-horn.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %92 | Easy |
| 63 | **Sheng Mouth Organ** | `level-4497-in3-sheng-mouth-organ.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %92 | Easy |
| 64 | **Horsehead Morin Khuur** | `level-4499-in3-morin-khuur.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %92 | Easy |
| 65 | **Drum** | `level-440-music-drum.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %88 | Medium |
| 66 | **Cymbals** | `level-2697-music-cymbals.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %88 | Medium |
| 67 | **Trumpet** | `level-441-music-trumpet.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %83 | Medium |
| 68 | **Clarinet** | `level-2698-music-clarinet.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %83 | Medium |
| 69 | **Sitar** | `level-4492-music-sitar.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %83 | Medium |
| 70 | **Xylophone** | `level-442-music-xylophone.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %79 | Medium |
| 71 | **Tuba** | `level-2699-music-tuba.level.json` | 48×36 | 1728 | 7 | all | 5 | 60 | %79 | Medium |
| 72 | **Guitar** | `level-443-music-guitar.level.json` | 48×36 | 1728 | 7 | sides | 5 | 60 | %75 | Medium |
| 73 | **Ukulele** | `level-2700-music-ukulele.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %75 | Medium |
| 74 | **Oboe** | `level-2701-music-oboe.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %71 | Medium |
| 75 | **Violin** | `level-444-music-violin.level.json` | 48×36 | 1728 | 8 | sides | 5 | 71 | %67 | Medium |
| 76 | **Cello** | `level-2702-music-cello.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %67 | Medium |
| 77 | **Double Bass** | `level-2703-music-double-bass.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %62 | Hard |
| 78 | **Bongo Drums** | `level-2704-music-bongo-drums.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %62 | Hard |
| 79 | **Saxophone** | `level-445-music-saxophone.level.json` | 48×36 | 1728 | 8 | bottom | 5 | 62 | %58 | Hard |
| 80 | **Bagpipes** | `level-2705-music-bagpipes.level.json` | 48×36 | 1728 | 8 | all | 5 | 75 | %54 | Hard |
| 81 | **Harp** | `level-446-music-harp.level.json` | 48×36 | 1728 | 7 | bottom | 5 | 69 | %50 | Hard |
| 82 | **Pipe Organ** | `level-2706-music-pipe-organ.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %46 | Hard |
| 83 | **Accordion** | `level-447-music-accordion.level.json` | 48×36 | 1728 | 8 | all | 5 | 61 | %42 | Expert |
| 84 | **Piano** | `level-448-music-piano.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %38 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Rhythmic Gymnastics Ribbon Spiral, Discus Ring and Throw
  Sector, High-Jump Bar and Landing Mat, Pole Vault with Bent Pole, Goalball Court and Tactile Lines, Wheelchair Rugby
  Hub Guards, Netball Hoop and Court Arc, Downhill Bike Wooden Berm, Bandy Ball and Crossed Sticks, Roller Derby Oval
  and Numbered Helmets), `LevelsToBeAdded/`'daki `active-theme-expansion-5/sports/` paketinden; dosyaları
  raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%96);
  eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Korfball Basket and Raised Arm, Jai Alai Cesta and Wall
  Rebound, Futnet with Two Ball Arcs, Cross-Country Relay Exchange Gate, Teqball and the Curved Table, Speed Skating
  Lane Crossover, Table Tennis Diagonal Short Serve, Orienteering Control and Three Routes, Bocce Pallino and Three
  Balls, High Jump Mat and Curved Approach), `LevelsToBeAdded/`'daki `active-theme-expansion-6/sports/` paketinden;
  dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları
  %100–%92); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 84 bölüm.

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
| 14 | **Rhythmic Gymnastics Ribbon Spiral** | `level-5836-sr5-rhythmic-ribbon-spiral.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %100 | Easy |
| 15 | **Wheelchair Rugby Hub Guards** | `level-5841-sr5-rugby-wheelchair-hubguard.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %100 | Easy |
| 16 | **Downhill Bike Wooden Berm** | `level-5843-sr5-downhill-bike-wooden-berm.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %100 | Easy |
| 17 | **Bandy Ball and Crossed Sticks** | `level-5844-sr5-bandy-ball-and-crossed-sticks.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %100 | Easy |
| 18 | **Jai Alai Cesta and Wall Rebound** | `level-8100-st6-jai-alai-cesta-bounce-wall.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %100 | Easy |
| 19 | **Cross-Country Relay Exchange Gate** | `level-8102-st6-ski-relay-exchange-gate.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %100 | Easy |
| 20 | **Teqball and the Curved Table** | `level-8103-st6-teqball-curved-table.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %100 | Easy |
| 21 | **Soccer Ball** | `level-450-sport-soccer-ball.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %96 | Easy |
| 22 | **Archery Target Lane** | `level-3486-sport-archery-target-range.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 23 | **Fencing Piste** | `level-3487-sport-fencing-piste.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %96 | Easy |
| 24 | **Rowing Race Lane** | `level-3488-sport-rowing-race-lane.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 25 | **Cricket Wickets** | `level-3490-sport-cricket-wickets.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 26 | **Baseball Diamond** | `level-3491-sport-baseball-diamond.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %96 | Easy |
| 27 | **Badminton Doubles Court** | `level-4516-sport-badminton-doubles-court.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %96 | Easy |
| 28 | **Rhythmic Gymnastics Disc Podium** | `level-4518-sport-rhythmic-gymnastics-disc-podium.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 29 | **Disc Golf Basket** | `level-4520-sport-disc-golf-basket.level.json` | 48×36 | 1728 | 11 | all | 5 | 59 | %96 | Easy |
| 30 | **Bocce Lanes** | `level-4521-sport-bocce-lanes.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 31 | **Field Hockey Shooting Circle** | `level-4522-sport-field-hockey-circle.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %96 | Easy |
| 32 | **Competition Trampoline** | `level-4523-sport-competition-trampoline.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 33 | **Handball Goal Area** | `level-4524-sport-handball-goal-area.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 34 | **Weightlifting Platform Plates** | `level-4528-st3-lifting-colored-plates.level.json` | 48×36 | 1728 | 14 | all | 5 | 62 | %96 | Easy |
| 35 | **Air Hockey Perforated Surface** | `level-4532-st3-air-hockey-perforations.level.json` | 48×36 | 1728 | 12 | all | 5 | 65 | %96 | Easy |
| 36 | **Six-Pocket Billiards Table** | `level-4533-st3-six-pocket-billiards.level.json` | 48×36 | 1728 | 12 | all | 5 | 64 | %96 | Easy |
| 37 | **Futsal Goal with Three Target Zones** | `level-4536-so4-futsal-three-target-zones.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 38 | **Floorball Goal and Perforated Ball** | `level-4537-so4-floorball-goal-perforated-ball.level.json` | 48×36 | 1728 | 9 | all | 5 | 61 | %96 | Easy |
| 39 | **Two-Lane Speed Climbing Wall** | `level-4538-so4-speed-climbing-wall-two-lanes.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 40 | **Paddleboard with Grip Foot Zones** | `level-4539-so4-paddleboard-grip-foot-zones.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 41 | **Dartboard Triple-Ring Sectors** | `level-4540-so4-dartboard-triple-ring-sectors.level.json` | 48×36 | 1728 | 8 | all | 5 | 60 | %96 | Easy |
| 42 | **Unicycle Cone Slalom** | `level-4541-so4-unicycle-cone-lane.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 43 | **Double Dutch Crossing Ropes** | `level-4544-so4-double-dutch-ropes.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 44 | **Pickleball Paddle and Ball Serve Grid** | `level-4545-so4-pickleball-serve-grid.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %96 | Easy |
| 45 | **Discus Ring and Throw Sector** | `level-5837-sr5-discus-throw-sector.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %96 | Easy |
| 46 | **High-Jump Bar and Landing Mat** | `level-5838-sr5-high-jump-color-mat.level.json` | 48×36 | 1728 | 9 | all | 5 | 59 | %96 | Easy |
| 47 | **Pole Vault with Bent Pole** | `level-5839-sr5-pole-vault-bent-pole.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 48 | **Goalball Court and Tactile Lines** | `level-5840-sr5-goalball-tactile-court.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %96 | Easy |
| 49 | **Netball Hoop and Court Arc** | `level-5842-sr5-netball-hoop-semicircle.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 50 | **Roller Derby Oval and Numbered Helmets** | `level-5845-sr5-roller-derby-track-helmets.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %96 | Easy |
| 51 | **Futnet with Two Ball Arcs** | `level-8101-st6-futnet-two-ball-arcs.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 52 | **Orienteering Control and Three Routes** | `level-8106-st6-orienteering-control-routes.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 53 | **Bocce Pallino and Three Balls** | `level-8107-st6-bocce-pallino-and-three-balls.level.json` | 48×36 | 1728 | 14 | all | 5 | 76 | %96 | Easy |
| 54 | **High Jump Mat and Curved Approach** | `level-8108-st6-high-jump-side-approach.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 55 | **Basketball** | `level-451-sport-basketball.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %92 | Easy |
| 56 | **Rugby Ball** | `level-2707-sport-rugby-ball.level.json` | 48×48 | 2304 | 5 | sides | 5 | 66 | %92 | Easy |
| 57 | **Climbing Wall** | `level-3493-sport-climbing-wall.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %92 | Easy |
| 58 | **Figure Skating Ice Patterns** | `level-4519-sport-figure-skating-ice-patterns.level.json` | 48×36 | 1728 | 7 | all | 5 | 59 | %92 | Easy |
| 59 | **Artistic Swimming Circle** | `level-4527-st3-artistic-swim-circle.level.json` | 48×36 | 1728 | 8 | all | 5 | 58 | %92 | Easy |
| 60 | **Gymnastics Rings on Two Straps** | `level-4543-so4-gymnastics-rings-straps.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %92 | Easy |
| 61 | **Korfball Basket and Raised Arm** | `level-8099-st6-korfball-netless-basket.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %92 | Easy |
| 62 | **Speed Skating Lane Crossover** | `level-8104-st6-speed-skating-crossover-zone.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %92 | Easy |
| 63 | **Table Tennis Diagonal Short Serve** | `level-8105-st6-table-tennis-diagonal-short-serve.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %92 | Easy |
| 64 | **Shuttlecock** | `level-452-sport-shuttlecock.level.json` | 48×48 | 2304 | 8 | all | 5 | 65 | %88 | Medium |
| 65 | **Baseball** | `level-453-sport-baseball.level.json` | 48×48 | 2304 | 7 | all | 5 | 70 | %83 | Medium |
| 66 | **Tennis** | `level-454-sport-tennis.level.json` | 48×48 | 2304 | 7 | all | 5 | 68 | %79 | Medium |
| 67 | **Ping-Pong** | `level-455-sport-ping-pong.level.json` | 48×48 | 2304 | 9 | all | 5 | 72 | %75 | Medium |
| 68 | **Table Tennis** | `level-461-sport-table-tennis.level.json` | 48×48 | 2304 | 7 | all | 5 | 73 | %71 | Medium |
| 69 | **Cricket Bat** | `level-2708-sport-cricket-bat.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %71 | Medium |
| 70 | **Cycle Velodrome** | `level-3494-sport-cycle-velodrome.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %71 | Medium |
| 71 | **Golf** | `level-456-sport-golf.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 67 | %67 | Medium |
| 72 | **Surfboard** | `level-2709-sport-surfboard.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 70 | %67 | Medium |
| 73 | **Tennis Court** | `level-462-sport-tennis-court.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %62 | Hard |
| 74 | **Bowling** | `level-457-sport-bowling.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 76 | %58 | Hard |
| 75 | **Archery Target** | `level-2710-sport-archery-target.level.json` | 48×48 | 2304 | 9 | all | 5 | 64 | %58 | Hard |
| 76 | **Soccer Goal** | `level-463-sport-soccer-goal.level.json` | 48×48 | 2304 | 6 | all | 5 | 62 | %54 | Hard |
| 77 | **Boxing Glove** | `level-458-sport-boxing-glove.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %50 | Hard |
| 78 | **Basketball Hoop** | `level-464-sport-basketball-hoop.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %46 | Hard |
| 79 | **Hockey** | `level-459-sport-hockey.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 67 | %42 | Expert |
| 80 | **Roller Skate** | `level-460-sport-roller-skate.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 68 | %38 | Expert |
| 81 | **Soccer Field** | `level-465-sport-soccer-field.level.json` | 48×36 | 1728 | 6 | all | 5 | 58 | %33 | Expert |
| 82 | **Beach Volleyball** | `level-466-sport-beach-volleyball.level.json` | 48×48 | 2304 | 10 | all | 5 | 64 | %29 | Expert |
| 83 | **Swimming Pool** | `level-467-sport-swimming-pool.level.json` | 48×48 | 2304 | 7 | all | 5 | 73 | %25 | Expert |
| 84 | **Ski Slope** | `level-468-sport-ski-slope.level.json` | 48×48 | 2304 | 10 | all | 5 | 72 | %21 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Letters Sealed for Next Year, Kagami Mochi with a Citrus
  Fruit, Lunar New Year Eight-Compartment Sweets, Georgian Chichilaki Wood Shavings, Catalan L’Home dels Nassos Parade
  Puppet, First Walk Trail Sign and Fabric Ribbon, Suspension Bridge with Two-Color Lights, Midnight Celebration Paper
  Sorting Cart, Rosh Hashanah Apple Slices and Honey, Songkran Silver Bowl with Floating Petals),
  `LevelsToBeAdded/`'daki `active-theme-expansion-5/new-year/` paketinden; dosyaları raftakilerden sonraki
  numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%79); eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (New Year Time Capsule and Rolled Letter, Three Lanterns over a
  Snowy Bridge, Countdown on Fogged Door Glass, Rooftop Paper Numeral Shadows, Painted Cardboard Stars on a Garland,
  First Breakfast and Three Tea Glasses, Three Handmade Ornaments on a Lit Tree, Midnight Drawer with Little Wishes,
  City Lantern with an Asymmetric Year Halo, New Year Bells and Rooftop Motion Rings), `LevelsToBeAdded/`'daki
  `active-theme-expansion-6/new-year/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%92); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 84 bölüm.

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
| 9 | **Suspension Bridge with Two-Color Lights** | `level-5852-ny5-new-year-suspension-bridge-lights.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %100 | Easy |
| 10 | **Rooftop Paper Numeral Shadows** | `level-8112-ny6-rooftop-shadow-numerals.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %100 | Easy |
| 11 | **Painted Cardboard Stars on a Garland** | `level-8113-ny6-painted-cardboard-stars-garland.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %100 | Easy |
| 12 | **Candy Cane** | `level-470-newyear-candy-cane.level.json` | 48×48 | 2304 | 5 | all | 5 | 69 | %96 | Easy |
| 13 | **Calendar Page** | `level-2711-newyear-calendar-page.level.json` | 48×48 | 2304 | 6 | all | 5 | 61 | %96 | Easy |
| 14 | **Paper Snowflake Chain** | `level-3496-newyear-paper-snowflake-chain.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %96 | Easy |
| 15 | **New Year Market Stall** | `level-3498-newyear-new-year-market-stall.level.json` | 48×36 | 1728 | 11 | all | 5 | 63 | %96 | Easy |
| 16 | **Snowy Window Lights** | `level-3499-newyear-snowy-window-lights.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 17 | **Cookie Cutter Collection** | `level-3501-newyear-cookie-cutter-collection.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %96 | Easy |
| 18 | **Year-End Calendar Turn** | `level-3502-newyear-year-end-calendar-turn.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 19 | **Ice-Rink Clock** | `level-3504-newyear-ice-rink-clock.level.json` | 48×36 | 1728 | 11 | all | 5 | 63 | %96 | Easy |
| 20 | **Rooftop String Lights** | `level-3505-newyear-rooftop-string-lights.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 21 | **Twelve Grapes Plate** | `level-4548-newyear-twelve-grapes-plate.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %96 | Easy |
| 22 | **Pop-Up New Year Card** | `level-4551-newyear-popup-new-year-card.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 23 | **Illuminated Street Year Numerals** | `level-4552-newyear-street-new-year-numerals.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 24 | **Light Parade on Ice** | `level-4553-newyear-light-parade-on-ice.level.json` | 48×36 | 1728 | 15 | all | 5 | 72 | %96 | Easy |
| 25 | **Silent Winter Lantern Procession** | `level-4554-newyear-silent-lantern-procession.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 26 | **Vasilopita Slice with a Golden Coin** | `level-4557-ny3-vasilopita-coin-slice.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 27 | **Mochitsuki Rice Mortar** | `level-4559-ny3-mochitsuki-mortar.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %96 | Easy |
| 28 | **Year-End Memory Slip Jar** | `level-4560-ny3-year-memory-jar.level.json` | 48×36 | 1728 | 15 | all | 5 | 68 | %96 | Easy |
| 29 | **New Year Door-Knocking Puppets** | `level-4561-ny3-new-year-door-knock-puppets.level.json` | 48×36 | 1728 | 14 | all | 5 | 72 | %96 | Easy |
| 30 | **Post-Celebration Stage Decoration Shelf** | `level-4564-ny3-post-party-stage-shelf.level.json` | 48×36 | 1728 | 15 | all | 5 | 72 | %96 | Easy |
| 31 | **Japanese New Year Tako Kite** | `level-4567-ny4-japanese-new-year-tako.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 32 | **Korean New Year Yut Board** | `level-4568-ny4-korean-yut-game-board.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 33 | **Lunar New Year Envelopes and Knot** | `level-4569-ny4-lunar-red-envelopes-knot.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 34 | **Nowruz Wheat and Painted Eggs** | `level-4570-ny4-nowruz-wheat-eggs.level.json` | 48×36 | 1728 | 13 | all | 5 | 70 | %96 | Easy |
| 35 | **Rotating Horse Shadow Lantern** | `level-4571-ny4-lantern-rotating-horse-shadow.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 36 | **Desktop Month and Year Rings** | `level-4574-ny4-desktop-month-year-rings.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 37 | **Letters Sealed for Next Year** | `level-5846-ny5-new-year-sealed-letter-box.level.json` | 48×36 | 1728 | 13 | all | 5 | 72 | %96 | Easy |
| 38 | **Kagami Mochi with a Citrus Fruit** | `level-5847-ny5-kagami-mochi-mandarin.level.json` | 48×36 | 1728 | 13 | all | 5 | 57 | %96 | Easy |
| 39 | **Georgian Chichilaki Wood Shavings** | `level-5849-ny5-georgian-chichilaki-shavings.level.json` | 48×36 | 1728 | 11 | all | 5 | 60 | %96 | Easy |
| 40 | **Catalan L’Home dels Nassos Parade Puppet** | `level-5850-ny5-catalan-nassos-parade-puppet.level.json` | 48×36 | 1728 | 13 | all | 5 | 71 | %96 | Easy |
| 41 | **First Walk Trail Sign and Fabric Ribbon** | `level-5851-ny5-first-walk-trail-ribbon.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 42 | **Midnight Celebration Paper Sorting Cart** | `level-5853-ny5-midnight-paper-sorting-cart.level.json` | 48×36 | 1728 | 15 | all | 5 | 72 | %96 | Easy |
| 43 | **Rosh Hashanah Apple Slices and Honey** | `level-5854-ny5-rosh-hashanah-apples-honey.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 44 | **Songkran Silver Bowl with Floating Petals** | `level-5855-ny5-songkran-silver-flower-water-bowl.level.json` | 48×36 | 1728 | 13 | all | 5 | 71 | %96 | Easy |
| 45 | **New Year Time Capsule and Rolled Letter** | `level-8109-ny6-new-year-time-capsule-letter.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 46 | **Three Lanterns over a Snowy Bridge** | `level-8110-ny6-snow-bridge-three-lanterns.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 47 | **First Breakfast and Three Tea Glasses** | `level-8114-ny6-first-breakfast-three-tea-glasses.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 48 | **Three Handmade Ornaments on a Lit Tree** | `level-8115-ny6-handmade-wooden-ornaments-on-tree.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %96 | Easy |
| 49 | **Midnight Drawer with Little Wishes** | `level-8116-ny6-midnight-drawer-wish-papers.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 50 | **City Lantern with an Asymmetric Year Halo** | `level-8117-ny6-city-lantern-asymmetric-year-halo.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %96 | Easy |
| 51 | **New Year Bells and Rooftop Motion Rings** | `level-8118-ny6-rooftop-new-year-bell-rings.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 52 | **Gift** | `level-471-newyear-gift.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %92 | Easy |
| 53 | **Hot Cocoa** | `level-2712-newyear-hot-cocoa.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %92 | Easy |
| 54 | **Snowy Village** | `level-3497-newyear-snowy-village.level.json` | 48×36 | 1728 | 14 | all | 5 | 65 | %92 | Easy |
| 55 | **Midnight Confetti Scene** | `level-3500-newyear-midnight-confetti-scene.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %92 | Easy |
| 56 | **First Sunrise Binocular Stand** | `level-4556-ny3-new-year-sunrise-binoculars.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %92 | Easy |
| 57 | **First New Year Breads from the Night Bakery** | `level-4563-ny3-first-new-year-breads.level.json` | 48×36 | 1728 | 12 | all | 5 | 56 | %92 | Easy |
| 58 | **Countdown on Fogged Door Glass** | `level-8111-ny6-countdown-fogged-glass.level.json` | 48×36 | 1728 | 8 | all | 5 | 59 | %92 | Easy |
| 59 | **Bell** | `level-472-newyear-bell.level.json` | 48×36 | 1728 | 8 | all | 5 | 59 | %88 | Medium |
| 60 | **Ice Skates** | `level-2713-newyear-ice-skates.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %88 | Medium |
| 61 | **New Year Postage Stamp** | `level-4547-newyear-new-year-postage-stamp.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %88 | Medium |
| 62 | **Hogmanay First-Foot Gift** | `level-4558-ny3-hogmanay-first-foot-gift.level.json` | 48×36 | 1728 | 13 | all | 5 | 68 | %88 | Medium |
| 63 | **Santa Hat** | `level-473-newyear-santa-hat.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %83 | Medium |
| 64 | **Mistletoe** | `level-2714-newyear-mistletoe.level.json` | 48×36 | 1728 | 7 | all | 5 | 67 | %83 | Medium |
| 65 | **Lighted Door Wreath** | `level-3503-newyear-lighted-door-wreath.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %83 | Medium |
| 66 | **Stocking** | `level-474-newyear-stocking.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %79 | Medium |
| 67 | **Party Horn** | `level-2715-newyear-party-horn.level.json` | 48×48 | 2304 | 7 | all | 5 | 70 | %79 | Medium |
| 68 | **Lunar New Year Eight-Compartment Sweets** | `level-5848-ny5-lunar-new-year-eight-sweets.level.json` | 48×36 | 1728 | 13 | all | 6 | 68 | %79 | Medium |
| 69 | **Gingerbread** | `level-475-newyear-gingerbread.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 58 | %75 | Medium |
| 70 | **Ice Castle** | `level-2716-newyear-ice-castle.level.json` | 48×36 | 1728 | 7 | all | 5 | 71 | %75 | Medium |
| 71 | **New Year Wish Wall** | `level-4550-newyear-new-year-wish-wall.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %75 | Medium |
| 72 | **Wreath** | `level-2717-newyear-wreath.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %71 | Medium |
| 73 | **Silent Midnight Celebration Signs** | `level-4562-ny3-midnight-silent-signs.level.json` | 48×36 | 1728 | 13 | all | 6 | 70 | %71 | Medium |
| 74 | **Snowman** | `level-476-newyear-snowman.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %67 | Medium |
| 75 | **Paper Lantern** | `level-2718-newyear-paper-lantern.level.json` | 48×36 | 1728 | 7 | all | 5 | 71 | %67 | Medium |
| 76 | **Cozy Winter Picnic** | `level-4555-newyear-cozy-winter-picnic.level.json` | 48×36 | 1728 | 13 | all | 5 | 66 | %67 | Medium |
| 77 | **Woolly Scarf** | `level-2719-newyear-woolly-scarf.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %62 | Hard |
| 78 | **Confetti** | `level-2720-newyear-confetti.level.json` | 48×48 | 2304 | 9 | all | 5 | 71 | %62 | Hard |
| 79 | **Reindeer** | `level-477-newyear-reindeer.level.json` | 48×36 | 1728 | 8 | sides | 5 | 65 | %58 | Hard |
| 80 | **Countdown Clock** | `level-2721-newyear-countdown-clock.level.json` | 48×48 | 2304 | 11 | all | 5 | 72 | %54 | Hard |
| 81 | **Sleigh** | `level-478-newyear-sleigh.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 69 | %50 | Hard |
| 82 | **Garland** | `level-2722-newyear-garland.level.json` | 48×48 | 2304 | 11 | all | 5 | 62 | %46 | Hard |
| 83 | **New Year Tree** | `level-479-newyear-tree.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %42 | Expert |
| 84 | **Fireworks** | `level-480-newyear-fireworks.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %38 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Paper Werewolf and Its Staircase Paw Prints, Scarecrow
  Invitation with a Fold-Out Corn Leaf, Five Translucent Jelly Ghosts, Tombstone Candy Boxes with Clasps, Four Pumpkin
  Eyes in a Front Window, Candy Brooms Tied with a Black Ribbon, Cardboard Door with a Hanging Monster Tongue,
  Translucent Orange Cat Buttons, Witch Hat with Fold-Out Candy Steps, Three Half Masks in a Drawer),
  `LevelsToBeAdded/`'daki `active-theme-expansion-5/halloween/` paketinden; dosyaları raftakilerden sonraki
  numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%88); eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Cat Shadow and a Two-Tone Paper Moon, Glass Jar with Three
  Paper Ghosts, Leaf-Litter Lantern and Fringed Shadow, Bat Costume and Broken Umbrella, Spider Puppet and Giant
  Cardboard Shadow, Cracked Wooden Mask and Orange Lining, Cardboard Hands and Staircase Ribbon, Perforated Cloth with
  Potato Prints, Overturned Costume Basket and Striped Socks, Spooky Story Cards in Dark Envelopes),
  `LevelsToBeAdded/`'daki `active-theme-expansion-6/halloween/` paketinden; dosyaları raftakilerden sonraki
  numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%88); eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 84 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Candy** | `level-481-halloween-candy.level.json` | 48×48 | 2304 | 7 | all | 5 | 70 | %100 | Easy |
| 2 | **Bat Corridor** | `level-3507-halloween-bat-corridor.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %100 | Easy |
| 3 | **Black Cat Shadow on Stairs** | `level-4578-halloween-black-cat-stair-shadow.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %100 | Easy |
| 4 | **Caped Paper Puppet** | `level-4584-halloween-caped-paper-puppet.level.json` | 48×36 | 1728 | 14 | all | 5 | 72 | %100 | Easy |
| 5 | **Oversized Soft Monster Costume Feet** | `level-4598-ha4-oversized-costume-feet.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %100 | Easy |
| 6 | **Glowing Skeleton Gloves on a Stage Line** | `level-4599-ha4-glow-skeleton-gloves.level.json` | 48×36 | 1728 | 6 | all | 5 | 72 | %100 | Easy |
| 7 | **Orange Monster Tracks in Fog** | `level-4600-ha4-orange-monster-tracks-in-fog.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %100 | Easy |
| 8 | **Paper Werewolf and Its Staircase Paw Prints** | `level-5856-ha5-paper-werewolf-stair-shadow.level.json` | 48×36 | 1728 | 10 | all | 5 | 76 | %100 | Easy |
| 9 | **Leaf-Litter Lantern and Fringed Shadow** | `level-8121-ha6-leaf-lantern-fringed-shadow.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %100 | Easy |
| 10 | **Cardboard Hands and Staircase Ribbon** | `level-8125-ha6-cardboard-hands-stair-rail.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %100 | Easy |
| 11 | **Overturned Costume Basket and Striped Socks** | `level-8127-ha6-overturned-costume-basket-striped-socks.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %100 | Easy |
| 12 | **Ghost** | `level-482-halloween-ghost.level.json` | 48×48 | 2304 | 5 | bottom | 5 | 72 | %96 | Easy |
| 13 | **Skeleton** | `level-2723-halloween-skeleton.level.json` | 48×48 | 2304 | 5 | bottom | 5 | 68 | %96 | Easy |
| 14 | **Pumpkin Mask Workshop** | `level-3506-halloween-pumpkin-mask-workshop.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 15 | **Shadowy Greenhouse** | `level-3509-halloween-shadowy-greenhouse.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %96 | Easy |
| 16 | **Candy Corn Jar** | `level-3510-halloween-candy-corn-jar.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 17 | **Foggy Gate Arch** | `level-3512-halloween-foggy-gate-arch.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 18 | **Ghost in the Mirror** | `level-3513-halloween-ghost-in-the-mirror.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 19 | **Orange Glass Lantern** | `level-3514-halloween-orange-glass-lantern.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 20 | **Costume Shop Window** | `level-3515-halloween-costume-shop-window.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 21 | **Toy Skeleton Band** | `level-4577-halloween-toy-skeleton-band.level.json` | 48×36 | 1728 | 11 | all | 5 | 60 | %96 | Easy |
| 22 | **Witch Broom Parking Rack** | `level-4581-halloween-witch-broom-parking-rack.level.json` | 48×36 | 1728 | 14 | all | 5 | 71 | %96 | Easy |
| 23 | **Glowing-Tooth Doorway** | `level-4582-halloween-glowing-tooth-doorway.level.json` | 48×36 | 1728 | 9 | all | 5 | 74 | %96 | Easy |
| 24 | **Pet Costume Parade** | `level-4583-halloween-pet-costume-parade.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 25 | **Rubber-Eye Candy Dispenser** | `level-4586-ha3-rubber-eye-candy-machine.level.json` | 48×36 | 1728 | 15 | all | 5 | 68 | %96 | Easy |
| 26 | **Monster Costume Fitting** | `level-4587-ha3-monster-costume-fitting.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %96 | Easy |
| 27 | **Glow Chalk Labyrinth** | `level-4588-ha3-glow-chalk-labyrinth.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 28 | **Bat-Wing Shadow Fan** | `level-4589-ha3-bat-wing-shadow-fan.level.json` | 48×36 | 1728 | 12 | all | 5 | 63 | %96 | Easy |
| 29 | **Bubbles with Spider Silhouettes** | `level-4590-ha3-spider-silhouette-bubbles.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 30 | **Creaking Crooked Stage Stairs** | `level-4591-ha3-creaking-false-stairs.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 31 | **Foam Monster Jaw Costume Mold** | `level-4592-ha3-foam-jaw-mold.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 32 | **Ghost Radio Theatre Stage** | `level-4593-ha3-ghost-radio-theatre.level.json` | 48×36 | 1728 | 12 | all | 5 | 64 | %96 | Easy |
| 33 | **Toy Train Leaving Ghost Station** | `level-4594-ha3-ghost-station-toy-train.level.json` | 48×36 | 1728 | 14 | all | 5 | 71 | %96 | Easy |
| 34 | **Dried-Leaf Ghosts in a Jar** | `level-4596-ha4-leaf-ghosts-in-jar.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %96 | Easy |
| 35 | **Caramel Apple Stall Reflections** | `level-4597-ha4-caramel-apple-stall-gloss.level.json` | 48×36 | 1728 | 11 | all | 5 | 61 | %96 | Easy |
| 36 | **Four Frames of a Ghost Animation** | `level-4601-ha4-four-frame-ghost-animation.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %96 | Easy |
| 37 | **Accordion Paper Cat at a Window** | `level-4602-ha4-accordion-paper-cat-window.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 38 | **Candy Jar with Ribbon and Skull Label** | `level-4603-ha4-skull-labeled-candy-jar.level.json` | 48×36 | 1728 | 14 | all | 5 | 65 | %96 | Easy |
| 39 | **Carved Turnip Lantern** | `level-4604-ha4-carved-turnip-lantern.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 40 | **Cardboard Witch Shoe with a Striped Sock** | `level-4605-ha4-striped-sock-witch-shoe.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %96 | Easy |
| 41 | **Tombstone Candy Boxes with Clasps** | `level-5859-ha5-tombstone-candy-box-clasps.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 42 | **Candy Brooms Tied with a Black Ribbon** | `level-5861-ha5-black-ribbon-candy-brooms.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 43 | **Cardboard Door with a Hanging Monster Tongue** | `level-5862-ha5-cardboard-door-cloth-tongue.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %96 | Easy |
| 44 | **Witch Hat with Fold-Out Candy Steps** | `level-5864-ha5-witch-hat-opening-to-candy-stairs.level.json` | 48×36 | 1728 | 13 | all | 5 | 70 | %96 | Easy |
| 45 | **Three Half Masks in a Drawer** | `level-5865-ha5-half-mask-drawer-aligned-eyes.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 46 | **Glass Jar with Three Paper Ghosts** | `level-8120-ha6-jar-three-hanging-paper-ghosts.level.json` | 48×36 | 1728 | 13 | all | 5 | 68 | %96 | Easy |
| 47 | **Spider Puppet and Giant Cardboard Shadow** | `level-8123-ha6-spider-puppet-cardboard-shadow.level.json` | 48×36 | 1728 | 7 | all | 5 | 71 | %96 | Easy |
| 48 | **Cracked Wooden Mask and Orange Lining** | `level-8124-ha6-cracked-wooden-mask-orange-lining.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 49 | **Perforated Cloth with Potato Prints** | `level-8126-ha6-perforated-potato-print-cloth.level.json` | 48×36 | 1728 | 9 | all | 5 | 74 | %96 | Easy |
| 50 | **Spooky Story Cards in Dark Envelopes** | `level-8128-ha6-spooky-story-cards-in-dark-envelopes.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 51 | **Bat** | `level-483-halloween-bat.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %92 | Easy |
| 52 | **Candy Corn** | `level-2724-halloween-candy-corn.level.json` | 48×48 | 2304 | 6 | all | 5 | 73 | %92 | Easy |
| 53 | **Paper Hands Behind the Curtain** | `level-4585-halloween-paper-hands-behind-curtain.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %92 | Easy |
| 54 | **Folded Paper Eye Lampshade** | `level-4595-ha3-folded-paper-eye-shade.level.json` | 48×36 | 1728 | 15 | all | 6 | 69 | %92 | Easy |
| 55 | **Scarecrow Invitation with a Fold-Out Corn Leaf** | `level-5857-ha5-scarecrow-foldout-invitation.level.json` | 48×36 | 1728 | 13 | all | 5 | 73 | %92 | Easy |
| 56 | **Five Translucent Jelly Ghosts** | `level-5858-ha5-five-green-jelly-ghosts.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %92 | Easy |
| 57 | **Four Pumpkin Eyes in a Front Window** | `level-5860-ha5-four-glowing-pumpkin-eyes.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %92 | Easy |
| 58 | **Bat Costume and Broken Umbrella** | `level-8122-ha6-broken-umbrella-bat-costume.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %92 | Easy |
| 59 | **Witch Hat** | `level-484-halloween-witch-hat.level.json` | 48×48 | 2304 | 6 | sides | 5 | 69 | %88 | Medium |
| 60 | **Tombstone** | `level-2725-halloween-tombstone.level.json` | 48×48 | 2304 | 6 | sides | 5 | 65 | %88 | Medium |
| 61 | **Witch’s Bookshelf** | `level-3508-halloween-witchs-bookshelf.level.json` | 48×36 | 1728 | 13 | all | 5 | 76 | %88 | Medium |
| 62 | **Translucent Orange Cat Buttons** | `level-5863-ha5-translucent-orange-cat-buttons.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %88 | Medium |
| 63 | **Cat Shadow and a Two-Tone Paper Moon** | `level-8119-ha6-cat-shadow-two-tone-paper-moon.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %88 | Medium |
| 64 | **Jack-o'-Lantern** | `level-485-halloween-jack-o-lantern.level.json` | 48×48 | 2304 | 7 | all | 5 | 68 | %83 | Medium |
| 65 | **Mummy** | `level-2726-halloween-mummy.level.json` | 48×48 | 2304 | 7 | all | 5 | 64 | %83 | Medium |
| 66 | **Spider-Pattern Window Curtain** | `level-4576-halloween-spider-pattern-curtain.level.json` | 48×36 | 1728 | 13 | all | 5 | 63 | %83 | Medium |
| 67 | **Colorful Potion Labels** | `level-4579-halloween-colorful-potion-labels.level.json` | 48×36 | 1728 | 14 | all | 5 | 71 | %83 | Medium |
| 68 | **Spider Web** | `level-486-halloween-spider-web.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %79 | Medium |
| 69 | **Magic Potion** | `level-2727-halloween-magic-potion.level.json` | 48×48 | 2304 | 7 | all | 5 | 65 | %79 | Medium |
| 70 | **Glowing Door Knocker** | `level-3511-halloween-glowing-door-knocker.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %79 | Medium |
| 71 | **Candle** | `level-487-halloween-candle.level.json` | 48×48 | 2304 | 9 | all | 5 | 69 | %75 | Medium |
| 72 | **Pumpkin Patch** | `level-2728-halloween-pumpkin-patch.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %75 | Medium |
| 73 | **Vampire Cape** | `level-2729-halloween-vampire-cape.level.json` | 48×48 | 2304 | 7 | all | 5 | 63 | %71 | Medium |
| 74 | **Raven** | `level-2730-halloween-raven.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 71 | %71 | Medium |
| 75 | **Cauldron** | `level-488-halloween-cauldron.level.json` | 48×36 | 1728 | 7 | all | 5 | 60 | %67 | Medium |
| 76 | **Pumpkin Wall Clock** | `level-4580-halloween-pumpkin-wall-clock.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %67 | Medium |
| 77 | **Scarecrow** | `level-2731-halloween-scarecrow.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %62 | Hard |
| 78 | **Monster Mask** | `level-2732-halloween-monster-mask.level.json` | 48×48 | 2304 | 8 | all | 5 | 72 | %62 | Hard |
| 79 | **Black Cat** | `level-489-halloween-black-cat.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %58 | Hard |
| 80 | **Spell Book** | `level-2733-halloween-spell-book.level.json` | 48×48 | 2304 | 9 | all | 5 | 74 | %54 | Hard |
| 81 | **Broomstick** | `level-490-halloween-broomstick.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %50 | Hard |
| 82 | **Treat Bag** | `level-2734-halloween-treat-bag.level.json` | 48×48 | 2304 | 9 | sides | 5 | 68 | %46 | Hard |
| 83 | **Owl** | `level-491-halloween-owl.level.json` | 48×48 | 2304 | 10 | all | 5 | 65 | %42 | Expert |
| 84 | **Haunted House** | `level-492-halloween-haunted-house.level.json` | 48×48 | 2304 | 7 | all | 5 | 63 | %38 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Malayan Sun Bear with a Pale Chest Mark, Andean Condor with
  White Neck Ruff, Caracal with Long Ear Tufts, Northern Bald Ibis with Curved Bill, Sitatunga with Splayed Hooves,
  Black-Necked Swan and Three Cygnets, New Zealand Wrybill with an Asymmetric Bill, Hoatzin with Blue Face and Spiky
  Crest, American Bison with High Shoulders, Gemsbok with Straight Horns and Face Mask), `LevelsToBeAdded/`'daki
  `active-theme-expansion-5/zoo/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Pygmy Goat Platform with Two Ramps, Jaguar under a Horizontal
  Viewing Window, Rhino Mud Wall and Rubbing Log, Sloth Rope and Side Shelter, Arctic Fox Burrow and Cool Stone
  Pocket, Otter Pool and Half-Submerged Tunnel, Primate Enclosure and Rotating Feed Drums, Crane Nesting Platform by
  Shallow Water, Nocturnal Exhibit with Amber Entrance, Zebra Paddock with a Wide Sliding Gate),
  `LevelsToBeAdded/`'daki `active-theme-expansion-6/zoo/` paketinden; dosyaları raftakilerden sonraki numaralarla.
  Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%96); eski bölümlerin dosyaları ve kendi
  aralarındaki sıraları değişmedi. Tema artık 84 bölüm.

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
| 11 | **Andean Condor with White Neck Ruff** | `level-5867-zo5-andean-condor-white-ruff.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %100 | Easy |
| 12 | **Sitatunga with Splayed Hooves** | `level-5870-zo5-sitatunga-splayed-hooves.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %100 | Easy |
| 13 | **Black-Necked Swan and Three Cygnets** | `level-5871-zo5-black-necked-swan-family.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %100 | Easy |
| 14 | **New Zealand Wrybill with an Asymmetric Bill** | `level-5872-zo5-wrybill-asymmetric-tip.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %100 | Easy |
| 15 | **Hoatzin with Blue Face and Spiky Crest** | `level-5873-zo5-hoatzin-blue-face-crest.level.json` | 48×36 | 1728 | 12 | all | 5 | 74 | %100 | Easy |
| 16 | **Arctic Fox Burrow and Cool Stone Pocket** | `level-8133-zo6-arctic-fox-burrow-cool-pocket.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %100 | Easy |
| 17 | **Panda** | `level-494-zoo-panda.level.json` | 48×36 | 1728 | 5 | all | 5 | 68 | %96 | Easy |
| 18 | **Tapir** | `level-2736-zoo-tapir.level.json` | 48×48 | 2304 | 5 | all | 5 | 57 | %96 | Easy |
| 19 | **Bongo Antelope** | `level-3516-zoo-bongo-antelope.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 20 | **Silverback Gorilla** | `level-3517-zoo-silverback-gorilla.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %96 | Easy |
| 21 | **White Rhinoceros** | `level-3518-zoo-white-rhinoceros.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 22 | **Musk Ox** | `level-3519-zoo-musk-ox.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 23 | **Saiga Antelope** | `level-3520-zoo-saiga-antelope.level.json` | 48×36 | 1728 | 7 | all | 5 | 60 | %96 | Easy |
| 24 | **Dhole** | `level-3521-zoo-dhole.level.json` | 48×36 | 1728 | 10 | all | 5 | 59 | %96 | Easy |
| 25 | **Arctic Wolf** | `level-3522-zoo-arctic-wolf.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 26 | **Fossa** | `level-3524-zoo-fossa.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %96 | Easy |
| 27 | **Gerenuk** | `level-3525-zoo-gerenuk.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 28 | **Pygmy Hippopotamus** | `level-4607-zoo-pygmy-hippopotamus.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 29 | **Short-Antlered Pudu** | `level-4608-zoo-pudu-short-antlers.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 30 | **Greater Kudu Horns** | `level-4609-zoo-greater-kudu-horns.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 31 | **Red-Nosed Mandrill** | `level-4610-zoo-red-nosed-mandrill.level.json` | 48×36 | 1728 | 14 | all | 5 | 68 | %96 | Easy |
| 32 | **Rhinoceros Hornbill** | `level-4611-zoo-rhinoceros-hornbill.level.json` | 48×36 | 1728 | 13 | all | 5 | 63 | %96 | Easy |
| 33 | **Black-and-White Colobus** | `level-4612-zoo-black-white-colobus.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 34 | **Sable Antelope** | `level-4613-zoo-sable-antelope.level.json` | 48×36 | 1728 | 9 | all | 5 | 74 | %96 | Easy |
| 35 | **Golden Takin** | `level-4614-zoo-golden-takin.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %96 | Easy |
| 36 | **White-Handed Gibbon** | `level-4615-zoo-white-handed-gibbon.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %96 | Easy |
| 37 | **Babirusa Upcurved Tusks** | `level-4616-zo3-babirusa-upcurved-tusks.level.json` | 48×36 | 1728 | 11 | all | 5 | 61 | %96 | Easy |
| 38 | **Inflated Siamang Throat Sac** | `level-4618-zo3-siamang-throat-sac.level.json` | 48×36 | 1728 | 12 | all | 5 | 65 | %96 | Easy |
| 39 | **Crowned Pigeon Fan Crest** | `level-4620-zo3-crowned-pigeon-fan.level.json` | 48×36 | 1728 | 13 | all | 5 | 67 | %96 | Easy |
| 40 | **Red River Hog Facial Stripes** | `level-4621-zo3-red-river-hog.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 41 | **Spiral-Horned Addax** | `level-4622-zo3-spiral-horned-addax.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 42 | **Prehensile-Tailed Binturong** | `level-4623-zo3-prehensile-tail-binturong.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 43 | **Pesquet Parrot Bare Face** | `level-4625-zo3-pesquet-bare-faced-parrot.level.json` | 48×36 | 1728 | 13 | all | 5 | 66 | %96 | Easy |
| 44 | **Hirola with a White Eye Rim** | `level-4627-zo4-hirola-white-eye-rim.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %96 | Easy |
| 45 | **Desert Monitor Tail Bands** | `level-4628-zo4-desert-monitor-tail-bands.level.json` | 48×36 | 1728 | 7 | all | 5 | 66 | %96 | Easy |
| 46 | **Female Eclectus Red and Purple Plumage** | `level-4631-zo4-female-eclectus-red-purple.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 47 | **Tayra with a Pale Head** | `level-4632-zo4-tayra-pale-head.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %96 | Easy |
| 48 | **Proboscis Monkey's Long Nose** | `level-4633-zo4-proboscis-monkey-nose.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 49 | **Golden Lion Tamarin on a Branch** | `level-4634-zo4-golden-lion-tamarin.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 50 | **Klipspringer on a Rocky Perch** | `level-4635-zo4-klipspringer-rock-perch.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 51 | **Malayan Sun Bear with a Pale Chest Mark** | `level-5866-zo5-malayan-sun-bear-chest-mark.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %96 | Easy |
| 52 | **Caracal with Long Ear Tufts** | `level-5868-zo5-caracal-ear-tuft-profile.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 53 | **Northern Bald Ibis with Curved Bill** | `level-5869-zo5-northern-bald-ibis-curved-bill.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 54 | **American Bison with High Shoulders** | `level-5874-zo5-american-bison-high-shoulder.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %96 | Easy |
| 55 | **Gemsbok with Straight Horns and Face Mask** | `level-5875-zo5-gemsbok-face-and-straight-horns.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 56 | **Pygmy Goat Platform with Two Ramps** | `level-8129-zo6-pygmy-goat-two-ramp-platform.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 57 | **Jaguar under a Horizontal Viewing Window** | `level-8130-zo6-jaguar-overhead-viewing-glass.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %96 | Easy |
| 58 | **Rhino Mud Wall and Rubbing Log** | `level-8131-zo6-rhino-mud-and-rubbing-log.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 59 | **Sloth Rope and Side Shelter** | `level-8132-zo6-sloth-rope-and-shelter.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 60 | **Otter Pool and Half-Submerged Tunnel** | `level-8134-zo6-otter-half-submerged-play-tunnel.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 61 | **Primate Enclosure and Rotating Feed Drums** | `level-8135-zo6-primate-rotating-feed-drums.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 62 | **Crane Nesting Platform by Shallow Water** | `level-8136-zo6-crane-shallows-nesting-platform.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 63 | **Nocturnal Exhibit with Amber Entrance** | `level-8137-zo6-nocturnal-exhibit-amber-curtain.level.json` | 48×36 | 1728 | 11 | all | 5 | 59 | %96 | Easy |
| 64 | **Zebra Paddock with a Wide Sliding Gate** | `level-8138-zo6-zebra-paddock-sliding-gate.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 65 | **Elephant** | `level-495-zoo-elephant.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %92 | Easy |
| 66 | **Gazelle** | `level-2737-zoo-gazelle.level.json` | 48×36 | 1728 | 5 | all | 5 | 62 | %92 | Easy |
| 67 | **Hippo** | `level-496-zoo-hippo.level.json` | 48×48 | 2304 | 6 | all | 5 | 78 | %88 | Medium |
| 68 | **Warthog** | `level-2738-zoo-warthog.level.json` | 48×48 | 2304 | 6 | sides | 5 | 65 | %88 | Medium |
| 69 | **Lion** | `level-497-zoo-lion.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %83 | Medium |
| 70 | **Ostrich** | `level-2739-zoo-ostrich.level.json` | 48×36 | 1728 | 6 | all | 5 | 71 | %83 | Medium |
| 71 | **Monkey** | `level-498-zoo-monkey.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %79 | Medium |
| 72 | **Okapi** | `level-2740-zoo-okapi.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %79 | Medium |
| 73 | **Giraffe** | `level-499-zoo-giraffe.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %75 | Medium |
| 74 | **Komodo Dragon** | `level-2741-zoo-komodo-dragon.level.json` | 48×36 | 1728 | 11 | all | 5 | 63 | %75 | Medium |
| 75 | **Hyena** | `level-2742-zoo-hyena.level.json` | 48×48 | 2304 | 6 | all | 5 | 76 | %71 | Medium |
| 76 | **Lynx** | `level-2743-zoo-lynx.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %71 | Medium |
| 77 | **Zebra** | `level-500-zoo-zebra.level.json` | 48×48 | 2304 | 4 | bottom | 5 | 66 | %67 | Medium |
| 78 | **Pangolin** | `level-2744-zoo-pangolin.level.json` | 48×48 | 2304 | 7 | all | 5 | 75 | %62 | Hard |
| 79 | **Koala** | `level-501-zoo-koala.level.json` | 48×36 | 1728 | 7 | all | 5 | 67 | %58 | Hard |
| 80 | **Snow Leopard** | `level-2745-zoo-snow-leopard.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 72 | %54 | Hard |
| 81 | **Kangaroo** | `level-502-zoo-kangaroo.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %50 | Hard |
| 82 | **Capybara** | `level-2746-zoo-capybara.level.json` | 48×48 | 2304 | 9 | bottom | 5 | 67 | %46 | Hard |
| 83 | **Crocodile** | `level-503-zoo-crocodile.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 58 | %42 | Expert |
| 84 | **Tiger** | `level-504-zoo-tiger.level.json` | 48×48 | 2304 | 7 | all | 5 | 66 | %38 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Regulus at the Dark Lunar Limb, The Summer Triangle above the
  Horizon, Ursa Minor around Polaris, Mars and Blue Spica, Omega-Shaped Sunset Mirage, City Light Pillars in Ice
  Crystals, Horizontal Arc of a Parhelic Circle, Earthshine Beside the Crescent, Cassiopeia W Pattern, Penumbral Lunar
  Eclipse), `LevelsToBeAdded/`'daki `active-theme-expansion-5/sky/` paketinden; dosyaları raftakilerden sonraki
  numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%92); eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Daytime Moon through a Cloud Gap, Orange City Light Dome, Two
  Bright Gaps in a Dust Band, Alpenglow on a Single Summit, Crossed Contrails at Two Heights, Migrating Birds across
  the Moon, Water Light under a Low Cloud, Matte Blue Inland Horizon, Corona Borealis Star Arc, Boötes and Arcturus),
  `LevelsToBeAdded/`'daki `active-theme-expansion-6/sky/` paketinden; dosyaları raftakilerden sonraki numaralarla.
  Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%96); eski bölümlerin dosyaları ve kendi
  aralarındaki sıraları değişmedi. Tema artık 84 bölüm.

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
| 23 | **City Light Pillars in Ice Crystals** | `level-5881-sk5-ice-crystal-light-pillars.level.json` | 48×36 | 1728 | 13 | all | 5 | 73 | %100 | Easy |
| 24 | **Horizontal Arc of a Parhelic Circle** | `level-5882-sk5-parhelic-circle-horizontal-arc.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %100 | Easy |
| 25 | **Daytime Moon through a Cloud Gap** | `level-8139-sk6-daytime-moon-through-cloud-gap.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %100 | Easy |
| 26 | **Two Bright Gaps in a Dust Band** | `level-8141-sk6-dust-band-islands-of-light.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %100 | Easy |
| 27 | **Alpenglow on a Single Summit** | `level-8142-sk6-alpenglow-on-one-summit.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %100 | Easy |
| 28 | **Crossed Contrails at Two Heights** | `level-8143-sk6-crossed-contrails-at-two-heights.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %100 | Easy |
| 29 | **Water Light under a Low Cloud** | `level-8145-sk6-light-reflected-under-low-cloud.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %100 | Easy |
| 30 | **Matte Blue Inland Horizon** | `level-8146-sk6-matte-blue-inland-horizon.level.json` | 48×36 | 1728 | 7 | all | 5 | 72 | %100 | Easy |
| 31 | **Boötes and Arcturus** | `level-8148-sk6-bootes-arcturus-kite.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %100 | Easy |
| 32 | **Raindrop** | `level-506-sky-raindrop.level.json` | 48×48 | 2304 | 5 | sides | 5 | 76 | %96 | Easy |
| 33 | **Sunbeams** | `level-2748-sky-sunbeams.level.json` | 48×36 | 1728 | 4 | all | 5 | 58 | %96 | Easy |
| 34 | **Sun Dogs** | `level-3526-sky-sun-dogs.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %96 | Easy |
| 35 | **Winged Seed Shower** | `level-3532-sky-winged-seed-shower.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 36 | **Lunar Halo** | `level-3533-sky-lunar-halo.level.json` | 48×36 | 1728 | 7 | all | 5 | 66 | %96 | Easy |
| 37 | **Crescent Venus Near the Moon** | `level-4638-sky-venus-moon-crescents.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %96 | Easy |
| 38 | **Orion's Three Belt Stars** | `level-4639-sky-orion-belt.level.json` | 48×36 | 1728 | 11 | all | 5 | 59 | %96 | Easy |
| 39 | **Zodiacal Light** | `level-4640-sky-zodiacal-light.level.json` | 48×36 | 1728 | 8 | all | 5 | 61 | %96 | Easy |
| 40 | **Gegenschein Night Glow** | `level-4641-sky-gegenschein.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 41 | **Overlapping Eclipse Shadow Bands** | `level-4644-sky-shadow-band-waves.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 42 | **Refracted and Flattened Moon Disc** | `level-4647-sk3-flattened-moon-disc.level.json` | 48×36 | 1728 | 12 | all | 5 | 57 | %96 | Easy |
| 43 | **Three Planets at Equal Altitude** | `level-4648-sk3-three-planets-equal-altitude.level.json` | 48×36 | 1728 | 13 | all | 5 | 62 | %96 | Easy |
| 44 | **Circumhorizontal Arc Near the Horizon** | `level-4651-sk3-circumhorizontal-arc.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 45 | **Moonbow Over Night Rain** | `level-4655-sk3-moonbow.level.json` | 48×36 | 1728 | 12 | all | 5 | 59 | %96 | Easy |
| 46 | **Naked-Eye Pleiades** | `level-4656-sk4-pleiades-naked-eye.level.json` | 48×36 | 1728 | 7 | all | 5 | 71 | %96 | Easy |
| 47 | **Upper Tangent Arc from Ice Crystals** | `level-4659-sk4-upper-tangent-arc.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %96 | Easy |
| 48 | **Color Dispersion at the Solar Rim** | `level-4664-sk4-sun-disc-color-dispersion.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 49 | **Regulus at the Dark Lunar Limb** | `level-5876-sk5-regulus-moon-occultation.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 50 | **Ursa Minor around Polaris** | `level-5878-sk5-ursa-minor-around-polaris.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %96 | Easy |
| 51 | **Mars and Blue Spica** | `level-5879-sk5-mars-and-blue-spica.level.json` | 48×36 | 1728 | 13 | all | 5 | 71 | %96 | Easy |
| 52 | **Omega-Shaped Sunset Mirage** | `level-5880-sk5-omega-sun-mirage.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %96 | Easy |
| 53 | **Earthshine Beside the Crescent** | `level-5883-sk5-earthshine-beside-crescent.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 54 | **Penumbral Lunar Eclipse** | `level-5885-sk5-penumbral-lunar-eclipse.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %96 | Easy |
| 55 | **Orange City Light Dome** | `level-8140-sk6-city-light-dome-star-loss.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 56 | **Migrating Birds across the Moon** | `level-8144-sk6-migrating-birds-across-moon.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %96 | Easy |
| 57 | **Corona Borealis Star Arc** | `level-8147-sk6-corona-borealis-stellar-arc.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %96 | Easy |
| 58 | **Snowflake** | `level-507-sky-snowflake.level.json` | 48×48 | 2304 | 4 | all | 5 | 67 | %92 | Easy |
| 59 | **Rain Shower** | `level-2749-sky-rain-shower.level.json` | 48×36 | 1728 | 4 | all | 5 | 62 | %92 | Easy |
| 60 | **Red Horizon at Moonrise** | `level-4645-sky-red-moonrise-horizon.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %92 | Easy |
| 61 | **Big Dipper Pond Reflection** | `level-4649-sk3-big-dipper-reflection.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %92 | Easy |
| 62 | **The Summer Triangle above the Horizon** | `level-5877-sk5-summer-triangle-three-stars.level.json` | 48×36 | 1728 | 11 | all | 6 | 72 | %92 | Easy |
| 63 | **Cassiopeia W Pattern** | `level-5884-sk5-cassiopeia-w-pattern.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %92 | Easy |
| 64 | **Crescent Moon** | `level-508-sky-crescent-moon.level.json` | 48×48 | 2304 | 5 | sides | 5 | 74 | %88 | Medium |
| 65 | **Mackerel Sky** | `level-2750-sky-mackerel-sky.level.json` | 48×48 | 2304 | 4 | all | 5 | 73 | %88 | Medium |
| 66 | **Brocken Spectre and Glory** | `level-4653-sk3-brocken-glory.level.json` | 48×36 | 1728 | 14 | all | 5 | 65 | %88 | Medium |
| 67 | **Lightning** | `level-509-sky-lightning.level.json` | 48×36 | 1728 | 5 | sides | 5 | 61 | %83 | Medium |
| 68 | **Contrail** | `level-2751-sky-contrail.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %83 | Medium |
| 69 | **Kite** | `level-510-sky-kite.level.json` | 48×48 | 2304 | 7 | all | 5 | 63 | %79 | Medium |
| 70 | **Half Moon** | `level-2752-sky-half-moon.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %79 | Medium |
| 71 | **Birds** | `level-511-sky-birds.level.json` | 48×48 | 2304 | 5 | sides | 5 | 69 | %75 | Medium |
| 72 | **Moonrise** | `level-2753-sky-moonrise.level.json` | 48×48 | 2304 | 5 | sides | 5 | 73 | %75 | Medium |
| 73 | **Night Sky** | `level-2754-sky-night-sky.level.json` | 48×48 | 2304 | 5 | sides | 5 | 68 | %71 | Medium |
| 74 | **Star Trail Arc** | `level-3530-sky-star-trail-arc.level.json` | 48×36 | 1728 | 7 | all | 5 | 61 | %71 | Medium |
| 75 | **Umbrella** | `level-512-sky-umbrella.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %67 | Medium |
| 76 | **Sky Lantern** | `level-2755-sky-lantern.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %67 | Medium |
| 77 | **Sun Halo** | `level-2756-sky-sun-halo.level.json` | 48×36 | 1728 | 6 | all | 5 | 62 | %62 | Hard |
| 78 | **Lenticular Cloud** | `level-3528-sky-lenticular-cloud.level.json` | 48×36 | 1728 | 7 | all | 5 | 60 | %62 | Hard |
| 79 | **Storm Front** | `level-2757-sky-storm-front.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 61 | %58 | Hard |
| 80 | **Tornado** | `level-513-sky-tornado.level.json` | 48×36 | 1728 | 6 | sides | 5 | 64 | %58 | Hard |
| 81 | **Weather Vane** | `level-514-sky-weather-vane.level.json` | 48×48 | 2304 | 7 | all | 5 | 72 | %50 | Hard |
| 82 | **Double Rainbow** | `level-2758-sky-double-rainbow.level.json` | 48×48 | 2304 | 9 | all | 5 | 70 | %46 | Hard |
| 83 | **Constellation** | `level-515-sky-constellation.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %42 | Expert |
| 84 | **Aurora** | `level-516-sky-aurora.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 62 | %38 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Low Shelf Charging Dock Robot, Desktop Robot with a Clear
  Crumb Tube, Vacuum Robot Sorting Hanging Tags, Rolling Cube Robot with Shifting Mass, Robot Felt Arm and Coffee
  Cups, Soft Pipe Inspection Robot, Soft Climbing Robot with Splayed Feet, Algae Sample Robot at a Light Panel, Garden
  Robot Lighting a Tulip, Two-Arm Curtain Helper Robot), `LevelsToBeAdded/`'daki `active-theme-expansion-5/robots/`
  paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma
  oranları %100–%92); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Shore Cleanup Robot and Twin Floats, Low Robot Delivering One
  Ball, Terrace Plant Scanner and UV Sensor, Six-Leg Field Robot on a Log, Seed Sorting Robot and Air Nozzle, Robot
  Hand with Open and Closed Grips, Book Scanner and Air Page Turner, Laundry Robot Folding Opposite Corners, Paper
  Robots Sharing an Aisle, Stage Robot and Tilting Puppet Head), `LevelsToBeAdded/`'daki
  `active-theme-expansion-6/robots/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 84 bölüm.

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
| 9 | **Vacuum Robot Sorting Hanging Tags** | `level-5888-rb5-hanging-sample-tag-vacuum.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %100 | Easy |
| 10 | **Robot Felt Arm and Coffee Cups** | `level-5890-rb5-felt-arm-coffee-line.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %100 | Easy |
| 11 | **Algae Sample Robot at a Light Panel** | `level-5893-rb5-algae-sample-bottles-to-light.level.json` | 48×36 | 1728 | 11 | all | 5 | 75 | %100 | Easy |
| 12 | **Garden Robot Lighting a Tulip** | `level-5894-rb5-tulip-observer-light.level.json` | 48×36 | 1728 | 10 | all | 5 | 80 | %100 | Easy |
| 13 | **Low Robot Delivering One Ball** | `level-8150-rb6-low-robot-sports-ball-basket.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %100 | Easy |
| 14 | **Book Scanner and Air Page Turner** | `level-8155-rb6-book-scanner-air-page-turn.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %100 | Easy |
| 15 | **Wheel Bot** | `level-518-robot-wheel-bot.level.json` | 48×36 | 1728 | 7 | all | 5 | 61 | %96 | Easy |
| 16 | **Toy Robot** | `level-2759-robot-toy-robot.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %96 | Easy |
| 17 | **Snake Robot** | `level-3536-robot-snake-robot.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 18 | **Walking-Frame Robot** | `level-3537-robot-walking-frame-robot.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 19 | **Undersea Exploration Rover** | `level-3539-robot-undersea-exploration-rover.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 20 | **Window-Cleaning Robot** | `level-3540-robot-window-cleaning-bot.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %96 | Easy |
| 21 | **Robot Insect Group** | `level-3542-robot-robot-insect-group.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 22 | **Folding Exploration Robot** | `level-3543-robot-folding-exploration-robot.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 23 | **Rail Camera Robot** | `level-3544-robot-rail-camera-robot.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 24 | **Robot Chess Table** | `level-3545-robot-robot-chess-table.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 25 | **Rug Fringe Straightening Robot** | `level-4666-robot-rug-fringe-straightener.level.json` | 48×36 | 1728 | 11 | all | 5 | 59 | %96 | Easy |
| 26 | **Seedling Placement Row Robot** | `level-4667-robot-seedling-placement-row-robot.level.json` | 48×36 | 1728 | 15 | all | 5 | 70 | %96 | Easy |
| 27 | **Follower Luggage Robot** | `level-4668-robot-follower-luggage-robot.level.json` | 48×36 | 1728 | 13 | all | 5 | 68 | %96 | Easy |
| 28 | **Quadruped Parcel Robot** | `level-4669-robot-quadruped-parcel-robot.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %96 | Easy |
| 29 | **Floating Surface Sampling Robot** | `level-4670-robot-floating-surface-sampler.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 30 | **Rotating-Shell Indoor Rover** | `level-4671-robot-rotating-shell-indoor-rover.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 31 | **Gantry Fabric Inspection Robot** | `level-4674-robot-gantry-fabric-inspection-robot.level.json` | 48×36 | 1728 | 11 | all | 5 | 61 | %96 | Easy |
| 32 | **Two-Sensor Line-Following Robot** | `level-4676-rb3-two-sensor-line-follower.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 33 | **Guarded Inventory Drone** | `level-4679-rb3-guarded-inventory-drone.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 34 | **Passive Gravity Walker Model** | `level-4680-rb3-passive-walker-model.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 35 | **Opening Sphere Collection Robot** | `level-4682-rb3-opening-sphere-collector.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 36 | **Air-Cushion Package Gripper** | `level-4683-rb3-soft-package-gripper.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 37 | **Overhead Plant Shadow Imaging Robot** | `level-4685-rb3-canopy-image-robot.level.json` | 48×36 | 1728 | 11 | all | 6 | 68 | %96 | Easy |
| 38 | **Greenhouse Sample Basket Robot** | `level-4686-rb4-greenhouse-sample-basket-robot.level.json` | 48×36 | 1728 | 12 | all | 5 | 62 | %96 | Easy |
| 39 | **Robot Foot on a Piano Pedal** | `level-4687-rb4-robot-foot-piano-pedal.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 40 | **Inverted-U Seedling Rover** | `level-4688-rb4-inverted-u-seedling-rover.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %96 | Easy |
| 41 | **Soft Robot with Flexing Triangles** | `level-4691-rb4-soft-triangle-walking-robot.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %96 | Easy |
| 42 | **Pendulum Orientation Helper Robot** | `level-4693-rb4-pendulum-orientation-helper.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %96 | Easy |
| 43 | **Warp-Separating Loom Robot** | `level-4694-rb4-loom-warp-fingers-robot.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 44 | **Birdsong Recorder Robot** | `level-4695-rb4-park-birdsong-microphone-robot.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 45 | **Desktop Robot with a Clear Crumb Tube** | `level-5887-rb5-desktop-crumb-tube-robot.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 46 | **Rolling Cube Robot with Shifting Mass** | `level-5889-rb5-rolling-cube-shifting-mass.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %96 | Easy |
| 47 | **Soft Pipe Inspection Robot** | `level-5891-rb5-soft-pipe-inspection-clamp.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 48 | **Soft Climbing Robot with Splayed Feet** | `level-5892-rb5-fabric-climber-fan-feet.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 49 | **Shore Cleanup Robot and Twin Floats** | `level-8149-rb6-shore-cleanup-basket-and-floats.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %96 | Easy |
| 50 | **Terrace Plant Scanner and UV Sensor** | `level-8151-rb6-terrace-plant-scanner-uv-sensor.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 51 | **Six-Leg Field Robot on a Log** | `level-8152-rb6-six-leg-field-robot-on-log.level.json` | 48×36 | 1728 | 7 | all | 5 | 74 | %96 | Easy |
| 52 | **Seed Sorting Robot and Air Nozzle** | `level-8153-rb6-seed-sorter-air-nozzle.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %96 | Easy |
| 53 | **Robot Hand with Open and Closed Grips** | `level-8154-rb6-robot-hand-sewing-two-grips.level.json` | 48×36 | 1728 | 8 | all | 5 | 61 | %96 | Easy |
| 54 | **Laundry Robot Folding Opposite Corners** | `level-8156-rb6-laundry-robot-two-cloth-corners.level.json` | 48×36 | 1728 | 9 | all | 5 | 60 | %96 | Easy |
| 55 | **Paper Robots Sharing an Aisle** | `level-8157-rb6-two-paper-robots-shared-aisle.level.json` | 48×36 | 1728 | 8 | all | 5 | 59 | %96 | Easy |
| 56 | **Stage Robot and Tilting Puppet Head** | `level-8158-rb6-stage-puppet-head-motion.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 57 | **Vacuum Robot** | `level-519-robot-vacuum-robot.level.json` | 48×48 | 2304 | 7 | sides | 5 | 63 | %92 | Easy |
| 58 | **Robot Cat** | `level-2760-robot-cat.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %92 | Easy |
| 59 | **Two-Motor String Drawing Robot** | `level-4684-rb3-suspended-drawing-robot.level.json` | 48×36 | 1728 | 11 | all | 5 | 60 | %92 | Easy |
| 60 | **Rubber-Wheel Tile Texture Robot** | `level-4692-rb4-rubber-wheel-tile-scanner.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %92 | Easy |
| 61 | **Low Shelf Charging Dock Robot** | `level-5886-rb5-low-shelf-charging-dock.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %92 | Easy |
| 62 | **Two-Arm Curtain Helper Robot** | `level-5895-rb5-two-arm-curtain-helper.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %92 | Easy |
| 63 | **Wind-Up Robot** | `level-520-robot-wind-up-robot.level.json` | 48×48 | 2304 | 7 | all | 5 | 62 | %88 | Medium |
| 64 | **Drone Bot** | `level-2761-robot-drone-bot.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %88 | Medium |
| 65 | **Vertical-Rail Library Robot** | `level-4675-robot-vertical-rail-library-robot.level.json` | 48×36 | 1728 | 14 | all | 5 | 62 | %88 | Medium |
| 66 | **Robot Dog** | `level-521-robot-robot-dog.level.json` | 48×36 | 1728 | 7 | all | 5 | 63 | %83 | Medium |
| 67 | **Robot Butler** | `level-2762-robot-butler.level.json` | 48×48 | 2304 | 9 | all | 5 | 62 | %83 | Medium |
| 68 | **Ladder Sign Installation Robot** | `level-4672-robot-ladder-sign-install-robot.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %83 | Medium |
| 69 | **Robot Arm** | `level-522-robot-robot-arm.level.json` | 48×48 | 2304 | 6 | sides | 5 | 75 | %79 | Medium |
| 70 | **Delivery Bot** | `level-2763-robot-delivery-bot.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %79 | Medium |
| 71 | **Spider Bot** | `level-523-robot-spider-bot.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %75 | Medium |
| 72 | **Underwater Robot** | `level-2764-robot-underwater-robot.level.json` | 48×48 | 2304 | 8 | all | 5 | 61 | %75 | Medium |
| 73 | **Space Robot** | `level-2765-robot-space-robot.level.json` | 48×48 | 2304 | 7 | all | 5 | 74 | %71 | Medium |
| 74 | **Gardener Bot** | `level-2766-robot-gardener-bot.level.json` | 48×48 | 2304 | 11 | all | 5 | 66 | %71 | Medium |
| 75 | **Helper Bot** | `level-524-robot-helper-bot.level.json` | 48×48 | 2304 | 7 | all | 5 | 71 | %67 | Medium |
| 76 | **Robot Bird** | `level-2767-robot-bird.level.json` | 48×48 | 2304 | 9 | all | 5 | 69 | %62 | Hard |
| 77 | **Giant Robot** | `level-2768-robot-giant-robot.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %62 | Hard |
| 78 | **Chef Bot** | `level-525-robot-chef-bot.level.json` | 48×36 | 1728 | 10 | sides | 5 | 69 | %58 | Hard |
| 79 | **Dough Cutting Kitchen Robot** | `level-4673-robot-dough-cutting-kitchen-robot.level.json` | 48×36 | 1728 | 14 | all | 5 | 66 | %58 | Hard |
| 80 | **Robot Band** | `level-2769-robot-band.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %54 | Hard |
| 81 | **Jetpack Bot** | `level-526-robot-jetpack-bot.level.json` | 48×48 | 2304 | 8 | all | 5 | 68 | %50 | Hard |
| 82 | **Robot Lab** | `level-2770-robot-lab.level.json` | 48×48 | 2304 | 11 | all | 5 | 72 | %46 | Hard |
| 83 | **Mech** | `level-527-robot-mech.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %42 | Expert |
| 84 | **Robot Factory** | `level-528-robot-robot-factory.level.json` | 48×36 | 1728 | 10 | sides | 5 | 74 | %38 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Edmontosaurus with Broad Bill and Fossil Skin, Pelecanimimus
  with Pelican-Like Throat, Tsintaosaurus with a Tubular Crest, Scelidosaurus with Lateral Armor Rows,
  Eustreptospondylus with Small Forelimbs, Beipiaosaurus with Broad Primitive Feathers, Chasmosaurus Fossil Frill with
  Two Openings, Pinacosaurus with Two Oval Tail-Club Knobs, Leptoceratops with a Small Hornless Frill, Bajadasaurus
  with Forward-Curving Neck Spines), `LevelsToBeAdded/`'daki `active-theme-expansion-5/dinosaurs/` paketinden;
  dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları
  %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Stegouros and Fanned Tail Plates, Vallibonavenatrix and Tall
  Spines, Leaellynasaura and Its Long Tail, Rugops Skull and Rough Nasal Plate, Wiehenvenator and Heavy Hind Limbs,
  Austroraptor and Its Shallow Jaw, Mahakala Curved Claw and Three Toes, Suskityrannus with a Rounded Snout, Minmi
  with Low Head and Narrow Plates, Miragaia Neck and Raised Plate Line), `LevelsToBeAdded/`'daki
  `active-theme-expansion-6/dinosaurs/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 84 bölüm.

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
| 14 | **Pelecanimimus with Pelican-Like Throat** | `level-5897-di5-pelecanimimus-throat-and-crest.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %100 | Easy |
| 15 | **Eustreptospondylus with Small Forelimbs** | `level-5900-di5-eustreptospondylus-small-arms.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %100 | Easy |
| 16 | **Vallibonavenatrix and Tall Spines** | `level-8160-di6-vallibonavenatrix-long-snout-spines.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %100 | Easy |
| 17 | **Leaellynasaura and Its Long Tail** | `level-8161-di6-leaellynasaura-long-flexible-tail.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %100 | Easy |
| 18 | **Wiehenvenator and Heavy Hind Limbs** | `level-8163-di6-wiehenvenator-heavy-hind-limbs.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %100 | Easy |
| 19 | **Austroraptor and Its Shallow Jaw** | `level-8164-di6-austroraptor-long-shallow-jaw.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %100 | Easy |
| 20 | **Miragaia Neck and Raised Plate Line** | `level-8168-di6-miragaia-neck-plate-line.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %100 | Easy |
| 21 | **Dinosaur Skull** | `level-530-dino-skull.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %96 | Easy |
| 22 | **Dinosaur Footprint** | `level-2832-dino-footprint.level.json` | 48×48 | 2304 | 4 | all | 5 | 66 | %96 | Easy |
| 23 | **Compsognathus** | `level-3548-dino-compsognathus.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %96 | Easy |
| 24 | **Therizinosaurus** | `level-3549-dino-therizinosaurus.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 25 | **Carnotaurus** | `level-3550-dino-carnotaurus.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 26 | **Megalosaurus** | `level-3551-dino-megalosaurus.level.json` | 48×36 | 1728 | 12 | all | 5 | 63 | %96 | Easy |
| 27 | **Protoceratops** | `level-3552-dino-protoceratops.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 28 | **Ouranosaurus** | `level-3554-dino-ouranosaurus.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 29 | **Oviraptor Nest Cross-Section** | `level-3555-dino-oviraptor-nest-section.level.json` | 48×36 | 1728 | 8 | all | 5 | 58 | %96 | Easy |
| 30 | **Corythosaurus** | `level-4696-dino-corythosaurus.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %96 | Easy |
| 31 | **Amargasaurus** | `level-4697-dino-amargasaurus.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 32 | **Mamenchisaurus** | `level-4698-dino-mamenchisaurus.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 33 | **Plateosaurus** | `level-4699-dino-plateosaurus.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %96 | Easy |
| 34 | **Pachyrhinosaurus** | `level-4700-dino-pachyrhinosaurus.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 35 | **Nigersaurus** | `level-4701-dino-nigersaurus.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 36 | **Dinosaur Vertebrae Row** | `level-4705-dino-dinosaur-vertebrae.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 37 | **Crown-Horned Kosmoceratops** | `level-4708-di3-kosmoceratops-crown.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 38 | **Muttaburrasaurus Nasal Bulge** | `level-4710-di3-muttaburrasaurus-nasal-profile.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 39 | **Yi Qi Membrane Wings** | `level-4711-di3-yi-qi-membrane-wings.level.json` | 48×36 | 1728 | 11 | all | 5 | 63 | %96 | Easy |
| 40 | **Herrerasaurus Hind-Leg Silhouette** | `level-4712-di3-herrerasaurus-hind-legs.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 41 | **Caudipteryx Tail Fan** | `level-4713-di3-caudipteryx-tail-fan.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 42 | **Feathered Sinosauropteryx** | `level-4714-di3-sinosauropteryx-feathers.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 43 | **Yutyrannus Feathered to the Crown** | `level-4717-di4-yutyrannus-feathered-head.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %96 | Easy |
| 44 | **Shunosaurus Round Tail Club** | `level-4721-di4-shunosaurus-tail-club.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 45 | **Udanoceratops Deep Lower Jaw** | `level-4723-di4-udanoceratops-deep-jaw.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 46 | **Heterodontosaurus Varied Teeth** | `level-4725-di4-heterodontosaurus-varied-teeth.level.json` | 48×36 | 1728 | 9 | all | 5 | 61 | %96 | Easy |
| 47 | **Edmontosaurus with Broad Bill and Fossil Skin** | `level-5896-di5-edmontosaurus-duck-bill-skin.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 48 | **Tsintaosaurus with a Tubular Crest** | `level-5898-di5-tsintaosaurus-tubular-crest.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 49 | **Scelidosaurus with Lateral Armor Rows** | `level-5899-di5-scelidosaurus-lateral-armor.level.json` | 48×36 | 1728 | 8 | all | 5 | 61 | %96 | Easy |
| 50 | **Beipiaosaurus with Broad Primitive Feathers** | `level-5901-di5-beipiaosaurus-primitive-feathers.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 51 | **Chasmosaurus Fossil Frill with Two Openings** | `level-5902-di5-chasmosaurus-frill-fenestrae.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %96 | Easy |
| 52 | **Pinacosaurus with Two Oval Tail-Club Knobs** | `level-5903-di5-pinacosaurus-tail-club-knobs.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 53 | **Leptoceratops with a Small Hornless Frill** | `level-5904-di5-leptoceratops-hornless-frill.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 54 | **Bajadasaurus with Forward-Curving Neck Spines** | `level-5905-di5-bajadasaurus-forward-spines.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 55 | **Stegouros and Fanned Tail Plates** | `level-8159-di6-stegouros-fanned-tail-plates.level.json` | 48×36 | 1728 | 12 | all | 5 | 65 | %96 | Easy |
| 56 | **Rugops Skull and Rough Nasal Plate** | `level-8162-di6-rugops-rough-nasal-plate.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %96 | Easy |
| 57 | **Mahakala Curved Claw and Three Toes** | `level-8165-di6-mahakala-curved-claw-and-toes.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 58 | **Suskityrannus with a Rounded Snout** | `level-8166-di6-suskityrannus-round-snout-small-arms.level.json` | 48×36 | 1728 | 8 | all | 5 | 73 | %96 | Easy |
| 59 | **Minmi with Low Head and Narrow Plates** | `level-8167-di6-minmi-low-head-osteoderms.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 60 | **Ammonite** | `level-531-dino-ammonite.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %92 | Easy |
| 61 | **Dinosaur Nest** | `level-2833-dino-nest.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %92 | Easy |
| 62 | **Oviraptor** | `level-3547-dino-oviraptor.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %92 | Easy |
| 63 | **Microraptor** | `level-4702-dino-microraptor.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %92 | Easy |
| 64 | **Twin-Crested Dilophosaurus** | `level-4706-di3-dilophosaurus-twin-crests.level.json` | 48×36 | 1728 | 12 | all | 5 | 62 | %92 | Easy |
| 65 | **Psittacosaurus Tail Bristles** | `level-4715-di3-psittacosaurus-tail-bristles.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %92 | Easy |
| 66 | **Stegosaurus** | `level-532-dino-stegosaurus.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %88 | Medium |
| 67 | **Iguanodon** | `level-2834-dino-iguanodon.level.json` | 48×48 | 2304 | 7 | all | 5 | 64 | %88 | Medium |
| 68 | **Brachiosaurus** | `level-533-dino-brachiosaurus.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %83 | Medium |
| 69 | **Diplodocus** | `level-2835-dino-diplodocus.level.json` | 48×48 | 2304 | 6 | all | 5 | 63 | %83 | Medium |
| 70 | **Triceratops** | `level-534-dino-triceratops.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 63 | %79 | Medium |
| 71 | **Velociraptor** | `level-2836-dino-velociraptor.level.json` | 48×48 | 2304 | 5 | all | 5 | 74 | %79 | Medium |
| 72 | **Pteranodon** | `level-535-dino-pteranodon.level.json` | 48×48 | 2304 | 8 | all | 5 | 72 | %75 | Medium |
| 73 | **Pachycephalosaurus** | `level-2837-dino-pachycephalosaurus.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 68 | %75 | Medium |
| 74 | **Parasaurolophus** | `level-2838-dino-parasaurolophus.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %71 | Medium |
| 75 | **Archaeopteryx** | `level-2839-dino-archaeopteryx.level.json` | 48×48 | 2304 | 9 | all | 5 | 67 | %71 | Medium |
| 76 | **T. Rex** | `level-536-dino-t-rex.level.json` | 48×48 | 2304 | 8 | all | 5 | 67 | %67 | Medium |
| 77 | **Plesiosaur** | `level-2840-dino-plesiosaur.level.json` | 48×48 | 2304 | 13 | sides | 5 | 66 | %67 | Medium |
| 78 | **Spinosaurus** | `level-2841-dino-spinosaurus.level.json` | 48×36 | 1728 | 13 | all | 5 | 75 | %62 | Hard |
| 79 | **Ankylosaurus** | `level-537-dino-ankylosaurus.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 72 | %58 | Hard |
| 80 | **Hatchling** | `level-538-dino-hatchling.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %50 | Hard |
| 81 | **Mosasaur** | `level-2842-dino-mosasaur.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 74 | %50 | Hard |
| 82 | **Fossil Dig** | `level-2843-dino-fossil-dig.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %46 | Hard |
| 83 | **Volcano** | `level-539-dino-volcano.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %42 | Expert |
| 84 | **Prehistoric Valley** | `level-540-dino-prehistoric-valley.level.json` | 48×36 | 1728 | 13 | all | 5 | 67 | %38 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Daytime Sea-Breeze Circulation, Lake-Effect Snow Band above
  the Shore, Shelf Cloud at a Squall Line, Cold Pool Spreading in Three Directions, Wind Shear at Three Heights,
  Tipping-Bucket Rain Gauge Positions, Cyclone Eyewall and Outer Rainbands, Nighttime Katabatic Valley Flow,
  Convective Mixing-Layer Height, Dry-Air Notch in a Thunderstorm), `LevelsToBeAdded/`'daki
  `active-theme-expansion-5/weather/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Snowfall Merging with a Cloud Base, Haboob across the Desert,
  Pyrocumulus above a Smoke Column, Sea Fog Moving Inland, Polar Low over Open Sea, Cloud Levels Ahead of a Warm
  Front, Radar Rain Bridge between Showers, Sleet at a Layer Boundary, Freezing Rain Glazing Exposed Rock, Stationary
  Rain Band along the Coast), `LevelsToBeAdded/`'daki `active-theme-expansion-6/weather/` paketinden; dosyaları
  raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%92);
  eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 84 bölüm.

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
| 19 | **Daytime Sea-Breeze Circulation** | `level-5906-we5-daytime-sea-breeze-front.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %100 | Easy |
| 20 | **Lake-Effect Snow Band above the Shore** | `level-5907-we5-lake-effect-snow-band.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %100 | Easy |
| 21 | **Shelf Cloud at a Squall Line** | `level-5908-we5-shelf-cloud-gust-front.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %100 | Easy |
| 22 | **Nighttime Katabatic Valley Flow** | `level-5913-we5-katabatic-valley-flow.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %100 | Easy |
| 23 | **Convective Mixing-Layer Height** | `level-5914-we5-convective-mixing-layer-height.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %100 | Easy |
| 24 | **Haboob across the Desert** | `level-8170-we6-haboob-desert-dust-wall.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %100 | Easy |
| 25 | **Sea Fog Moving Inland** | `level-8172-we6-sea-fog-advancing-inland.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %100 | Easy |
| 26 | **Cloud Levels Ahead of a Warm Front** | `level-8174-we6-warm-front-three-cloud-levels.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %100 | Easy |
| 27 | **Stationary Rain Band along the Coast** | `level-8178-we6-stationary-coastal-rain-band.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %100 | Easy |
| 28 | **Partly Cloudy** | `level-542-weather-partly-cloudy.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %96 | Easy |
| 29 | **Overcast** | `level-2844-weather-overcast.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %96 | Easy |
| 30 | **Doppler Radar** | `level-3557-weather-doppler-radar.level.json` | 48×36 | 1728 | 9 | all | 5 | 60 | %96 | Easy |
| 31 | **Cold Front Map** | `level-3558-weather-cold-front-map.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %96 | Easy |
| 32 | **Warm Front Map** | `level-3559-weather-warm-front-map.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %96 | Easy |
| 33 | **Wind Direction Map** | `level-3560-weather-wind-direction-map.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %96 | Easy |
| 34 | **Meeting Fronts** | `level-3562-weather-meeting-fronts.level.json` | 48×36 | 1728 | 7 | all | 5 | 58 | %96 | Easy |
| 35 | **Cloud Base Profile** | `level-3565-weather-cloud-base-profile.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %96 | Easy |
| 36 | **Cup Anemometer** | `level-4727-weather-cup-anemometer.level.json` | 48×36 | 1728 | 14 | all | 5 | 71 | %96 | Easy |
| 37 | **Precipitation Disdrometer** | `level-4728-weather-disdrometer.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %96 | Easy |
| 38 | **Thermograph Paper Drum** | `level-4729-weather-thermograph-drum.level.json` | 48×36 | 1728 | 15 | all | 5 | 71 | %96 | Easy |
| 39 | **Maximum and Minimum Temperatures** | `level-4730-weather-max-min-temperature-chart.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 40 | **Virga from a Cloud** | `level-4731-weather-virga.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 41 | **Mountain Snowline** | `level-4733-weather-mountain-snowline.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %96 | Easy |
| 42 | **Hailstone Cross-Section** | `level-4735-weather-hailstone-layers.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 43 | **Freezing Rain Glaze on a Branch** | `level-4739-we3-freezing-rain-glaze.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 44 | **Foehn Wind Descending a Valley** | `level-4741-we3-foehn-valley-wind.level.json` | 48×36 | 1728 | 13 | all | 5 | 62 | %96 | Easy |
| 45 | **Dust Devil over Dry Ground** | `level-4742-we3-dust-devil.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 46 | **Occluded Front Map** | `level-4750-we4-front-occlusion-map.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 47 | **Freezing Fog Rime on a Wire Fence** | `level-4751-we4-freezing-fog-fence.level.json` | 48×36 | 1728 | 5 | all | 5 | 57 | %96 | Easy |
| 48 | **Raindrop Marks on Dry Ground** | `level-4753-we4-raindrops-mark-dry-ground.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %96 | Easy |
| 49 | **Glider Thermal Lift Gauge** | `level-4754-we4-glider-thermal-gauge.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 50 | **Five-Day Forecast Model Spread** | `level-4755-we4-forecast-model-spread.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %96 | Easy |
| 51 | **Cold Pool Spreading in Three Directions** | `level-5909-we5-three-way-cold-pool.level.json` | 48×36 | 1728 | 9 | all | 5 | 59 | %96 | Easy |
| 52 | **Wind Shear at Three Heights** | `level-5910-we5-three-level-wind-shear.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 53 | **Tipping-Bucket Rain Gauge Positions** | `level-5911-we5-tipping-bucket-rain-gauge.level.json` | 48×36 | 1728 | 11 | all | 5 | 77 | %96 | Easy |
| 54 | **Cyclone Eyewall and Outer Rainbands** | `level-5912-we5-cyclone-eye-and-rainbands.level.json` | 48×36 | 1728 | 7 | all | 5 | 67 | %96 | Easy |
| 55 | **Dry-Air Notch in a Thunderstorm** | `level-5915-we5-dry-air-intrusion-notch.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 56 | **Snowfall Merging with a Cloud Base** | `level-8169-we6-snowfall-merging-with-cloud-base.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 57 | **Pyrocumulus above a Smoke Column** | `level-8171-we6-pyrocumulus-smoke-column.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 58 | **Polar Low over Open Sea** | `level-8173-we6-polar-low-cloud-spiral.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %96 | Easy |
| 59 | **Sleet at a Layer Boundary** | `level-8176-we6-sleet-layer-boundary.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 60 | **Freezing Rain Glazing Exposed Rock** | `level-8177-we6-freezing-rain-rock-glaze.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 61 | **Thermometer** | `level-543-weather-thermometer.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %92 | Easy |
| 62 | **Drizzle** | `level-2845-weather-drizzle.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %92 | Easy |
| 63 | **Stevenson Screen** | `level-4726-weather-stevenson-screen.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %92 | Easy |
| 64 | **Isobaric Pressure Ridge** | `level-4745-we3-isobar-ridge.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %92 | Easy |
| 65 | **Radar Rain Bridge between Showers** | `level-8175-we6-radar-showers-rain-bridge.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %92 | Easy |
| 66 | **Windsock** | `level-544-weather-windsock.level.json` | 48×48 | 2304 | 5 | all | 5 | 71 | %88 | Medium |
| 67 | **Frost** | `level-2846-weather-frost.level.json` | 48×48 | 2304 | 4 | all | 5 | 70 | %88 | Medium |
| 68 | **Rain Boots** | `level-545-weather-rain-boots.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %83 | Medium |
| 69 | **Rainbow After Rain** | `level-2847-weather-rainbow-after-rain.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %83 | Medium |
| 70 | **Sleet** | `level-2848-weather-sleet.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %79 | Medium |
| 71 | **Thunderstorm** | `level-2849-weather-thunderstorm.level.json` | 48×48 | 2304 | 11 | sides | 5 | 64 | %79 | Medium |
| 72 | **Rain Gauge** | `level-2850-weather-rain-gauge.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %75 | Medium |
| 73 | **Weather Balloon** | `level-2851-weather-balloon.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %75 | Medium |
| 74 | **Hail** | `level-546-weather-hail.level.json` | 48×36 | 1728 | 6 | bottom | 5 | 57 | %71 | Medium |
| 75 | **Dust Storm** | `level-2852-weather-dust-storm.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %71 | Medium |
| 76 | **Icicles** | `level-547-weather-icicles.level.json` | 48×48 | 2304 | 7 | all | 5 | 72 | %67 | Medium |
| 77 | **Windy Day** | `level-2853-weather-windy-day.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %67 | Medium |
| 78 | **Fog** | `level-548-weather-fog.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 58 | %62 | Hard |
| 79 | **Weather Station** | `level-2854-weather-station.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 64 | %62 | Hard |
| 80 | **Hurricane** | `level-549-weather-hurricane.level.json` | 48×48 | 2304 | 6 | all | 5 | 62 | %58 | Hard |
| 81 | **Barometer** | `level-2855-weather-barometer.level.json` | 48×48 | 2304 | 8 | all | 5 | 73 | %54 | Hard |
| 82 | **Blizzard** | `level-550-weather-blizzard.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 69 | %50 | Hard |
| 83 | **Heat Wave** | `level-551-weather-heat-wave.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %42 | Expert |
| 84 | **Weather Map** | `level-552-weather-weather-map.level.json` | 48×48 | 2304 | 10 | all | 5 | 75 | %38 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Caspian Sea Shallows and Deep Basin, Drake Passage and the Two
  Facing Shores, Northwestern Lake Victoria and Islands, Bass Strait Between Australia and Tasmania, The Narrow Dover
  Strait, Lakes Managua and Nicaragua, Maldives Atoll Chain, Great Barrier Reef Lagoon and Outer Reef, Lake Malawi in
  the Rift Valley, Isthmus of Tehuantepec), `LevelsToBeAdded/`'daki `active-theme-expansion-5/continents/` paketinden;
  dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları
  %100–%88); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Mackenzie Delta and Five Channels, Caspian Sea and Aral
  Remnants, Bab el-Mandeb and Perim Island, Three Glacial Fjords of Western Patagonia, Øresund and Saltholm Island,
  Shark Bay and Its Long Peninsula, Amery Ice Shelf and Prydz Bay, Yucatán Channel and Western Cuba, Guiana Shield
  between the Orinoco and the Amazon, Gibraltar Between Europe and Africa), `LevelsToBeAdded/`'daki
  `active-theme-expansion-6/continents/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%92); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 84 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Australia** | `level-553-continent-australia.level.json` | 48×48 | 2304 | 5 | all | 5 | 73 | %100 | Easy |
| 2 | **Pacific Ocean** | `level-2856-continent-pacific-ocean.level.json` | 48×36 | 1728 | 4 | all | 5 | 67 | %100 | Easy |
| 3 | **Alps to the Adriatic** | `level-3566-continent-alps-to-adriatic.level.json` | 48×36 | 1728 | 9 | all | 5 | 74 | %100 | Easy |
| 4 | **Great Lakes** | `level-3569-continent-great-lakes.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %100 | Easy |
| 5 | **Mekong Delta** | `level-3570-continent-mekong-delta.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %100 | Easy |
| 6 | **Himalayan Arc** | `level-3574-continent-himalayan-arc.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %100 | Easy |
| 7 | **Zagros Parallel Ridges** | `level-4784-co4-zagros-parallel-ridges.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %100 | Easy |
| 8 | **The Narrow Dover Strait** | `level-5920-ct5-dover-narrow-channel.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %100 | Easy |
| 9 | **Gibraltar Between Europe and Africa** | `level-8188-ct6-gibraltar-europe-africa.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %100 | Easy |
| 10 | **Indian Ocean** | `level-2857-continent-indian-ocean.level.json` | 48×36 | 1728 | 4 | all | 5 | 58 | %96 | Easy |
| 11 | **Mediterranean Sea** | `level-2858-continent-mediterranean-sea.level.json` | 48×36 | 1728 | 5 | all | 5 | 54 | %96 | Easy |
| 12 | **Nile Delta** | `level-3567-continent-nile-delta.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 13 | **Andes Belt** | `level-3568-continent-andes-belt.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 14 | **New Zealand’s Two Islands** | `level-3571-continent-new-zealand-islands.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %96 | Easy |
| 15 | **Greenland Fjords** | `level-3572-continent-greenland-fjords.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 16 | **Madagascar’s East Coast** | `level-3573-continent-madagascar-east-coast.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 17 | **Indonesian Archipelago** | `level-3575-continent-indonesian-archipelago.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %96 | Easy |
| 18 | **Baltic Sea Coasts** | `level-4756-continent-baltic-sea-coasts.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %96 | Easy |
| 19 | **Red Sea Rift** | `level-4757-continent-red-sea-rift.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %96 | Easy |
| 20 | **Bay of Bengal** | `level-4758-continent-bay-of-bengal.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 21 | **Gulf of California** | `level-4759-continent-gulf-of-california.level.json` | 48×36 | 1728 | 6 | all | 5 | 62 | %96 | Easy |
| 22 | **Yucatan Peninsula** | `level-4760-continent-yucatan-peninsula.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %96 | Easy |
| 23 | **Four Main Islands of Japan** | `level-4761-continent-four-main-japanese-islands.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %96 | Easy |
| 24 | **Caucasus Mountain Belt** | `level-4762-continent-caucasus-mountain-belt.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %96 | Easy |
| 25 | **Danube Basin** | `level-4763-continent-danube-basin.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 26 | **Lake Titicaca Basin** | `level-4764-continent-titicaca-basin.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %96 | Easy |
| 27 | **Great Dividing Range of Australia** | `level-4765-continent-great-dividing-range.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 28 | **Horn of Africa Coastal Chart** | `level-4766-co3-horn-of-africa.level.json` | 48×36 | 1728 | 11 | all | 5 | 61 | %96 | Easy |
| 29 | **Strait of Hormuz** | `level-4767-co3-hormuz-strait.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %96 | Easy |
| 30 | **Bering Strait and Facing Headlands** | `level-4768-co3-bering-strait.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 31 | **Canadian Arctic Archipelago Straits** | `level-4769-co3-canadian-arctic-straits.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 32 | **Patagonian Icefields and Fjords** | `level-4770-co3-patagonia-fjords.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 33 | **East Coast of the Korean Peninsula** | `level-4771-co3-korea-east-coast.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 34 | **Sicily and the Strait of Messina** | `level-4772-co3-sicily-messina.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 35 | **Congo Basin Rainforest** | `level-4773-co3-congo-forest-basin.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 36 | **Papua New Guinea and Torres Strait** | `level-4774-co3-papua-torres.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 37 | **Antarctic Peninsula and South Shetland Islands** | `level-4775-co3-antarctic-peninsula.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 38 | **Strait of Gibraltar** | `level-4776-co4-gibraltar-strait.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %96 | Easy |
| 39 | **Suez Passage** | `level-4777-co4-suez-passage.level.json` | 48×36 | 1728 | 8 | all | 5 | 60 | %96 | Easy |
| 40 | **Tibesti Mountains Relief** | `level-4778-co4-tibesti-relief.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %96 | Easy |
| 41 | **Aral Sea in Two Periods** | `level-4779-co4-aral-two-periods.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %96 | Easy |
| 42 | **Atacama Coastal Belt** | `level-4780-co4-atacama-coastal-belt.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %96 | Easy |
| 43 | **Marajó at the Amazon Mouth** | `level-4781-co4-marajo-amazon-mouth.level.json` | 48×36 | 1728 | 7 | all | 5 | 72 | %96 | Easy |
| 44 | **Rhine Delta and North Sea** | `level-4782-co4-rhine-delta-north-sea.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %96 | Easy |
| 45 | **Betsiboka Estuary** | `level-4785-co4-betsiboka-estuary.level.json` | 48×36 | 1728 | 7 | all | 5 | 72 | %96 | Easy |
| 46 | **Drake Passage and the Two Facing Shores** | `level-5917-ct5-drake-passage.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %96 | Easy |
| 47 | **Northwestern Lake Victoria and Islands** | `level-5918-ct5-victoria-northwest-islands.level.json` | 48×36 | 1728 | 11 | all | 5 | 63 | %96 | Easy |
| 48 | **Bass Strait Between Australia and Tasmania** | `level-5919-ct5-bass-strait-tasmania.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 49 | **Lakes Managua and Nicaragua** | `level-5921-ct5-managua-and-nicaragua-lakes.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 50 | **Maldives Atoll Chain** | `level-5922-ct5-maldives-atoll-chain.level.json` | 48×36 | 1728 | 7 | all | 5 | 59 | %96 | Easy |
| 51 | **Great Barrier Reef Lagoon and Outer Reef** | `level-5923-ct5-great-barrier-reef-lagoon.level.json` | 48×36 | 1728 | 7 | all | 6 | 72 | %96 | Easy |
| 52 | **Lake Malawi in the Rift Valley** | `level-5924-ct5-malawi-rift-lake.level.json` | 48×36 | 1728 | 11 | all | 5 | 60 | %96 | Easy |
| 53 | **Isthmus of Tehuantepec** | `level-5925-ct5-tehuantepec-isthmus.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 54 | **Mackenzie Delta and Five Channels** | `level-8179-ct6-mackenzie-delta-five-channels.level.json` | 48×36 | 1728 | 7 | all | 5 | 61 | %96 | Easy |
| 55 | **Three Glacial Fjords of Western Patagonia** | `level-8182-ct6-western-patagonia-fjords.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 56 | **Øresund and Saltholm Island** | `level-8183-ct6-oresund-saltholm-strait.level.json` | 48×36 | 1728 | 9 | all | 5 | 59 | %96 | Easy |
| 57 | **Shark Bay and Its Long Peninsula** | `level-8184-ct6-western-australia-shark-bay.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %96 | Easy |
| 58 | **Amery Ice Shelf and Prydz Bay** | `level-8185-ct6-amery-ice-shelf-bay.level.json` | 48×36 | 1728 | 7 | all | 5 | 71 | %96 | Easy |
| 59 | **Yucatán Channel and Western Cuba** | `level-8186-ct6-yucatan-cuba-channel.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 60 | **Guiana Shield between the Orinoco and the Amazon** | `level-8187-ct6-guiana-shield-between-basins.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %96 | Easy |
| 61 | **Antarctica** | `level-554-continent-antarctica.level.json` | 48×48 | 2304 | 5 | all | 5 | 71 | %92 | Easy |
| 62 | **Caribbean Sea** | `level-2859-continent-caribbean-sea.level.json` | 48×36 | 1728 | 4 | all | 5 | 63 | %92 | Easy |
| 63 | **California Channel Islands** | `level-4783-co4-california-channel-islands.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %92 | Easy |
| 64 | **Caspian Sea and Aral Remnants** | `level-8180-ct6-caspian-with-aral-remnants.level.json` | 48×36 | 1728 | 10 | all | 6 | 67 | %92 | Easy |
| 65 | **Bab el-Mandeb and Perim Island** | `level-8181-ct6-bab-el-mandeb-perim.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %92 | Easy |
| 66 | **Atlantic Ocean** | `level-2860-continent-atlantic-ocean.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %88 | Medium |
| 67 | **Madagascar** | `level-2861-continent-madagascar.level.json` | 48×48 | 2304 | 9 | all | 5 | 70 | %88 | Medium |
| 68 | **Caspian Sea Shallows and Deep Basin** | `level-5916-ct5-caspian-shallow-north-deep-south.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %88 | Medium |
| 69 | **Africa** | `level-555-continent-africa.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %83 | Medium |
| 70 | **Greenland** | `level-2862-continent-greenland.level.json` | 48×48 | 2304 | 5 | all | 5 | 66 | %83 | Medium |
| 71 | **Iceland** | `level-2863-continent-iceland.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %79 | Medium |
| 72 | **South America** | `level-556-continent-south-america.level.json` | 48×48 | 2304 | 7 | all | 5 | 64 | %75 | Medium |
| 73 | **Pacific Islands** | `level-2864-continent-pacific-islands.level.json` | 48×36 | 1728 | 5 | all | 5 | 57 | %75 | Medium |
| 74 | **Southern Ocean** | `level-2865-continent-southern-ocean.level.json` | 48×36 | 1728 | 5 | all | 5 | 66 | %71 | Medium |
| 75 | **Arctic Ocean** | `level-2866-continent-arctic-ocean.level.json` | 48×36 | 1728 | 6 | all | 5 | 71 | %71 | Medium |
| 76 | **Europe** | `level-557-continent-europe.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %67 | Medium |
| 77 | **Scandinavia** | `level-2867-continent-scandinavia.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %67 | Medium |
| 78 | **Iberian Peninsula** | `level-2868-continent-iberian-peninsula.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %62 | Hard |
| 79 | **Borneo** | `level-2869-continent-borneo.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %62 | Hard |
| 80 | **North America** | `level-558-continent-north-america.level.json` | 48×48 | 2304 | 8 | all | 5 | 66 | %58 | Hard |
| 81 | **Arabian Peninsula** | `level-2870-continent-arabian-peninsula.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %54 | Hard |
| 82 | **Asia** | `level-559-continent-asia.level.json` | 48×48 | 2304 | 8 | all | 5 | 74 | %50 | Hard |
| 83 | **Globe** | `level-2871-continent-globe.level.json` | 48×36 | 1728 | 7 | all | 5 | 66 | %46 | Hard |
| 84 | **World Map** | `level-560-continent-world-map.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %38 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Radio Clock and Window Antenna, Single Hand with Two-Tone
  Quarter Marks, Solar Dial and Translucent Cell Ring, Quarter-Hour Mantel Clock with Three Bells, Vertical Moving
  Light Time Display, Atmos Clock and Metal Bellows, Tactile Watch with Raised Hands and Dots, Pocket Hourglass with
  Cycle Beads, Ship Pilot Chronometer on Three Supports, Mean and Apparent Solar-Time Dial), `LevelsToBeAdded/`'daki
  `active-theme-expansion-5/clocks/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %96–%92); eski bölümlerin dosyaları ve kendi aralarındaki sıraları
  değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Gridiron Pendulum with Two Metals, Hourglass with a Sand
  Bridge, Two Time Zones on Sliding Bars, Ship Watch Clock and Uneven Sectors, Horizontal Sundial with Seasonal Lines,
  Hook Escapement in Two Steps, Cuckoo Clock with Pull Weight and Door, Vertical Water Clock and Float, Twin Alarm
  Bells and a Side Key, Digital Clock with Four Display Faces), `LevelsToBeAdded/`'daki
  `active-theme-expansion-6/clocks/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %96–%92); eski bölümlerin dosyaları ve kendi aralarındaki sıraları
  değişmedi. Tema artık 84 bölüm.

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
| 32 | **Radio Clock and Window Antenna** | `level-5926-ck5-radio-time-window-antenna.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 33 | **Single Hand with Two-Tone Quarter Marks** | `level-5927-ck5-one-hand-quarter-hour-dial.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 34 | **Solar Dial and Translucent Cell Ring** | `level-5928-ck5-solar-cell-dial-ring.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 35 | **Quarter-Hour Mantel Clock with Three Bells** | `level-5929-ck5-three-bell-quarter-chime.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 36 | **Vertical Moving Light Time Display** | `level-5930-ck5-vertical-moving-light-time.level.json` | 48×36 | 1728 | 9 | all | 5 | 60 | %96 | Easy |
| 37 | **Atmos Clock and Metal Bellows** | `level-5931-ck5-atmos-clock-metal-bellows.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 38 | **Tactile Watch with Raised Hands and Dots** | `level-5932-ck5-tactile-watch-raised-dial.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 39 | **Mean and Apparent Solar-Time Dial** | `level-5935-ck5-solar-equation-eight-curve.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %96 | Easy |
| 40 | **Gridiron Pendulum with Two Metals** | `level-8189-ck6-gridiron-pendulum-two-metals.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %96 | Easy |
| 41 | **Two Time Zones on Sliding Bars** | `level-8191-ck6-two-zone-sliding-time-bars.level.json` | 48×36 | 1728 | 7 | all | 5 | 67 | %96 | Easy |
| 42 | **Horizontal Sundial with Seasonal Lines** | `level-8193-ck6-horizontal-sundial-seasonal-shadow.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 43 | **Hook Escapement in Two Steps** | `level-8194-ck6-hook-escapement-two-steps.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %96 | Easy |
| 44 | **Cuckoo Clock with Pull Weight and Door** | `level-8195-ck6-cuckoo-clock-weight-and-door.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 45 | **Twin Alarm Bells and a Side Key** | `level-8197-ck6-bell-hammer-side-key.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 46 | **Digital Clock with Four Display Faces** | `level-8198-ck6-four-mode-digital-display-cube.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 47 | **Alarm Clock** | `level-563-clock-alarm-clock.level.json` | 48×48 | 2304 | 6 | all | 5 | 62 | %92 | Easy |
| 48 | **Candle Clock** | `level-2772-clock-candle-clock.level.json` | 48×48 | 2304 | 7 | sides | 5 | 62 | %92 | Easy |
| 49 | **Ring Dial Clock** | `level-3582-clock-ring-dial-clock.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %92 | Easy |
| 50 | **Binary LED Clock** | `level-4786-clock-binary-led-clock.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %92 | Easy |
| 51 | **Open Seconds-Wheel Chronograph** | `level-4788-clock-open-seconds-chronograph.level.json` | 48×36 | 1728 | 12 | all | 5 | 74 | %92 | Easy |
| 52 | **Marble Clock Ramps** | `level-4796-cl3-marble-clock-ramps.level.json` | 48×36 | 1728 | 13 | all | 5 | 76 | %92 | Easy |
| 53 | **Rising Liquid Digit Clock Concept** | `level-4800-cl3-rising-liquid-digits.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %92 | Easy |
| 54 | **Nocturnal Star Dial** | `level-4804-cl3-nocturnal-star-dial.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %92 | Easy |
| 55 | **Single-Hand Weekday Dial** | `level-4805-cl3-weekday-single-hand.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %92 | Easy |
| 56 | **Portable World-Time City Ring** | `level-4806-cl4-world-time-city-ring.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %92 | Easy |
| 57 | **Pocket Hourglass with Cycle Beads** | `level-5933-ck5-pocket-hourglass-cycle-beads.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %92 | Easy |
| 58 | **Ship Pilot Chronometer on Three Supports** | `level-5934-ck5-ship-pilot-chronometer-stand.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %92 | Easy |
| 59 | **Hourglass with a Sand Bridge** | `level-8190-ck6-hourglass-sand-bridge-section.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %92 | Easy |
| 60 | **Ship Watch Clock and Uneven Sectors** | `level-8192-ck6-ship-watch-clock-sectors.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %92 | Easy |
| 61 | **Vertical Water Clock and Float** | `level-8196-ck6-vertical-water-clock-float.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %92 | Easy |
| 62 | **Wristwatch** | `level-564-clock-wristwatch.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %88 | Medium |
| 63 | **Metronome** | `level-2773-clock-metronome.level.json` | 48×48 | 2304 | 7 | all | 5 | 72 | %88 | Medium |
| 64 | **Chain and Weight Clock** | `level-4798-cl3-chain-weight-clock.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %88 | Medium |
| 65 | **Stopwatch** | `level-565-clock-stopwatch.level.json` | 48×48 | 2304 | 6 | all | 5 | 74 | %83 | Medium |
| 66 | **Water Clock** | `level-2774-clock-water-clock.level.json` | 48×48 | 2304 | 7 | all | 5 | 72 | %83 | Medium |
| 67 | **Half-Hour Mechanical Work Counter** | `level-4789-clock-half-hour-work-counter.level.json` | 48×36 | 1728 | 13 | all | 5 | 73 | %83 | Medium |
| 68 | **Digital Clock** | `level-566-clock-digital-clock.level.json` | 48×48 | 2304 | 5 | all | 5 | 73 | %79 | Medium |
| 69 | **Flip Clock** | `level-2775-clock-flip-clock.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %79 | Medium |
| 70 | **Swim Split Start Clock** | `level-4787-clock-swim-split-start-clock.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %79 | Medium |
| 71 | **Pocket Watch** | `level-567-clock-pocket-watch.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %75 | Medium |
| 72 | **Chess Clock** | `level-2776-clock-chess-clock.level.json` | 48×48 | 2304 | 6 | all | 5 | 59 | %75 | Medium |
| 73 | **Mantel Clock** | `level-2777-clock-mantel-clock.level.json` | 48×48 | 2304 | 8 | all | 5 | 74 | %71 | Medium |
| 74 | **Clock Radio** | `level-2778-clock-radio.level.json` | 48×36 | 1728 | 7 | all | 5 | 66 | %71 | Medium |
| 75 | **Sundial** | `level-568-clock-sundial.level.json` | 48×48 | 2304 | 9 | all | 5 | 65 | %67 | Medium |
| 76 | **Station Clock** | `level-2779-clock-station-clock.level.json` | 48×48 | 2304 | 9 | all | 5 | 66 | %62 | Hard |
| 77 | **Calendar Clock** | `level-2780-clock-calendar-clock.level.json` | 48×48 | 2304 | 8 | all | 5 | 72 | %62 | Hard |
| 78 | **Cuckoo Clock** | `level-569-clock-cuckoo-clock.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %58 | Hard |
| 79 | **Linear Strip Clock** | `level-4792-clock-linear-strip-clock.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %58 | Hard |
| 80 | **Atomic Clock** | `level-2781-clock-atomic-clock.level.json` | 48×48 | 2304 | 10 | all | 5 | 61 | %54 | Hard |
| 81 | **Grandfather Clock** | `level-570-clock-grandfather-clock.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %50 | Hard |
| 82 | **Astronomical Clock** | `level-2782-clock-astronomical-clock.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %46 | Hard |
| 83 | **Clock Tower** | `level-571-clock-clock-tower.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %42 | Expert |
| 84 | **Clock Shop** | `level-572-clock-clock-shop.level.json` | 48×48 | 2304 | 12 | all | 5 | 73 | %38 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Clarinet Repair Leak Light, Agronomy Seed Sample Drawer,
  Museum Graphic Designer Wall-Type Mockup, Sign Painter Reflective Samples, Elevator Technician Button Test Panel,
  Voice Director Cue Screen, Urban Forester Diameter Tape, Farrier Bench and Two Horseshoe Sizes, Pool Technician
  Color Comparison Card, Roof Tile Spacing Template), `LevelsToBeAdded/`'daki `active-theme-expansion-5/professions/`
  paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma
  oranları %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Watermark Maker’s Wire Mesh, Upholsterer Setting Four Tuft
  Buttons, Piano Technician’s Tuning Hammer, Foley Footsteps in Sand and Gravel, Tin Embossing and a Wave Pattern,
  Sign Painter and an Open Letter Stencil, Felt Maker and Layered Roll, Shoemaker’s Last and Measuring Tape, Soil
  Researcher’s Profile and Sample Tray, Field Recorder by a Stream), `LevelsToBeAdded/`'daki
  `active-theme-expansion-6/professions/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 84 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Chef** | `level-573-job-chef.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %100 | Easy |
| 2 | **Carpenter’s Workbench** | `level-3588-job-carpenters-workbench.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %100 | Easy |
| 3 | **Library Bookbinding Bench** | `level-3590-job-library-bookbinding-bench.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %100 | Easy |
| 4 | **Numbered Weld Inspection Samples** | `level-4836-pr4-numbered-weld-samples.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %100 | Easy |
| 5 | **Zookeeper's Track Sand Tray** | `level-4838-pr4-zookeeper-track-sand.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %100 | Easy |
| 6 | **Half-Mannequin Costume Fitting** | `level-4843-pr4-costume-fitting-half-mannequin.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %100 | Easy |
| 7 | **Elevator Technician Button Test Panel** | `level-5940-pr5-elevator-button-test-panel.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %100 | Easy |
| 8 | **Urban Forester Diameter Tape** | `level-5942-pr5-urban-tree-diameter-tape.level.json` | 48×36 | 1728 | 7 | all | 5 | 72 | %100 | Easy |
| 9 | **Farrier Bench and Two Horseshoe Sizes** | `level-5943-pr5-farrier-two-horseshoe-sizes.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %100 | Easy |
| 10 | **Roof Tile Spacing Template** | `level-5945-pr5-roof-tile-spacing-template.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %100 | Easy |
| 11 | **Sign Painter and an Open Letter Stencil** | `level-8204-pr6-sign-painter-letter-stencil.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %100 | Easy |
| 12 | **Doctor** | `level-574-job-doctor.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 13 | **Dentist** | `level-2783-job-dentist.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %96 | Easy |
| 14 | **Pastry Counter** | `level-3586-job-pastry-counter.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 15 | **Glassmaker’s Furnace** | `level-3587-job-glassmakers-furnace.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 16 | **Potter’s Wheel** | `level-3589-job-potters-wheel.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 17 | **Cartographer’s Desk** | `level-3591-job-cartographers-desk.level.json` | 48×36 | 1728 | 11 | all | 5 | 61 | %96 | Easy |
| 18 | **Naval Engineer’s Desk** | `level-3592-job-naval-engineers-desk.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %96 | Easy |
| 19 | **Stage Lighting Console** | `level-3593-job-stage-lighting-console.level.json` | 48×36 | 1728 | 11 | all | 5 | 61 | %96 | Easy |
| 20 | **Watchmaker’s Tray** | `level-3594-job-watchmakers-tray.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 21 | **Museum Conservator’s Table** | `level-3595-job-museum-conservators-table.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %96 | Easy |
| 22 | **Beekeeper's Comb Inspection Bench** | `level-4816-job-apiary-comb-bench.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 23 | **Cobbler's Shoe Lasts** | `level-4817-job-cobbler-shoe-lasts.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 24 | **Urban Planner's Model Table** | `level-4818-job-urban-planning-model.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 25 | **Papermaker's Fiber Screen** | `level-4820-job-papermaker-fiber-screen.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 26 | **Translator's Bilingual Desk** | `level-4821-job-translators-bilingual-desk.level.json` | 48×36 | 1728 | 13 | all | 5 | 63 | %96 | Easy |
| 27 | **Florist's Stem Arranging Table** | `level-4822-job-florists-stem-table.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 28 | **Sound Engineer's Studio Patch Panel** | `level-4823-job-sound-engineer-patch-panel.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 29 | **Screen Printer's Frame** | `level-4824-job-screen-printing-frame.level.json` | 48×36 | 1728 | 12 | all | 5 | 61 | %96 | Easy |
| 30 | **Physiotherapist's Balance Equipment** | `level-4825-job-physiotherapist-balance-kit.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 31 | **Cheesemaker's Ripening Racks** | `level-4826-pr3-cheese-ripening-racks.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %96 | Easy |
| 32 | **Dendrochronologist Sample Holder** | `level-4827-pr3-tree-ring-sample-holder.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %96 | Easy |
| 33 | **Voice Actor's Marked Dialogue Script** | `level-4828-pr3-marked-dubbing-script.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 34 | **Soil Scientist Colour Swatches** | `level-4829-pr3-soil-profile-colour-swatches.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %96 | Easy |
| 35 | **Archaeologist's String Grid** | `level-4830-pr3-archaeology-string-grid.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 36 | **Ice Sculptor's Block** | `level-4831-pr3-ice-sculpture-block.level.json` | 48×36 | 1728 | 7 | all | 5 | 57 | %96 | Easy |
| 37 | **Choreographer's Rehearsal Floor** | `level-4832-pr3-choreography-floor-arrows.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 38 | **Basketmaker Forming a Chair Seat** | `level-4833-pr3-wicker-chair-seat.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %96 | Easy |
| 39 | **Perfumer's Paper Strip Fan** | `level-4834-pr3-perfume-test-strip-fan.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 40 | **Metal Type Founder's Sorting Case** | `level-4835-pr3-metal-type-case.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %96 | Easy |
| 41 | **City Archivist's Letter Envelopes** | `level-4837-pr4-city-archive-envelope-table.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 42 | **Ceramic Glaze Test Tablets** | `level-4839-pr4-ceramic-glaze-test-tablets.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 43 | **Subtitle Editor's Two Timecodes** | `level-4840-pr4-subtitle-two-timecodes.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %96 | Easy |
| 44 | **Dressing Practice Button Board** | `level-4841-pr4-dressing-practice-buttons.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %96 | Easy |
| 45 | **Restoration Mortar Texture Cards** | `level-4842-pr4-restoration-mortar-textures.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %96 | Easy |
| 46 | **Three Wooden Hat Blocks** | `level-4844-pr4-three-wooden-hat-blocks.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 47 | **Sign Language Studio Framing** | `level-4845-pr4-sign-language-studio-framing.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 48 | **Clarinet Repair Leak Light** | `level-5936-pr5-clarinet-repair-leak-light.level.json` | 48×36 | 1728 | 8 | all | 5 | 58 | %96 | Easy |
| 49 | **Agronomy Seed Sample Drawer** | `level-5937-pr5-agronomy-seed-drawer.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 50 | **Museum Graphic Designer Wall-Type Mockup** | `level-5938-pr5-museum-wall-type-mockup.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 51 | **Sign Painter Reflective Samples** | `level-5939-pr5-sign-painter-reflective-samples.level.json` | 48×36 | 1728 | 13 | all | 5 | 62 | %96 | Easy |
| 52 | **Voice Director Cue Screen** | `level-5941-pr5-voice-director-cue-screen.level.json` | 48×36 | 1728 | 14 | all | 5 | 70 | %96 | Easy |
| 53 | **Pool Technician Color Comparison Card** | `level-5944-pr5-pool-water-color-card.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %96 | Easy |
| 54 | **Watermark Maker’s Wire Mesh** | `level-8199-pr6-watermark-maker-wire-mesh.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 55 | **Upholsterer Setting Four Tuft Buttons** | `level-8200-pr6-upholsterer-four-tuft-buttons.level.json` | 48×36 | 1728 | 8 | all | 5 | 73 | %96 | Easy |
| 56 | **Piano Technician’s Tuning Hammer** | `level-8201-pr6-piano-tuning-pin-and-hammer.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 57 | **Foley Footsteps in Sand and Gravel** | `level-8202-pr6-foley-footsteps-sand-gravel.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 58 | **Tin Embossing and a Wave Pattern** | `level-8203-pr6-tin-embossing-wave-pattern.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 59 | **Felt Maker and Layered Roll** | `level-8205-pr6-felt-maker-layered-roll.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %96 | Easy |
| 60 | **Shoemaker’s Last and Measuring Tape** | `level-8206-pr6-shoe-last-toe-line-tape.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %96 | Easy |
| 61 | **Soil Researcher’s Profile and Sample Tray** | `level-8207-pr6-soil-profile-sample-tray.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 62 | **Field Recorder by a Stream** | `level-8208-pr6-field-recordist-stream-windshield.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 63 | **Builder** | `level-575-job-builder.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %92 | Easy |
| 64 | **Baker** | `level-2784-job-baker.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %92 | Easy |
| 65 | **Police Officer** | `level-576-job-police-officer.level.json` | 48×36 | 1728 | 8 | all | 5 | 58 | %88 | Medium |
| 66 | **Electrician** | `level-2785-job-electrician.level.json` | 48×36 | 1728 | 7 | all | 5 | 67 | %88 | Medium |
| 67 | **Radio Presenter's Acoustic Booth** | `level-4819-job-radio-presenter-acoustic-booth.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %88 | Medium |
| 68 | **Firefighter** | `level-577-job-firefighter.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %83 | Medium |
| 69 | **Plumber** | `level-2786-job-plumber.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %83 | Medium |
| 70 | **Farmer** | `level-578-job-farmer.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %79 | Medium |
| 71 | **Musician** | `level-2787-job-musician.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %79 | Medium |
| 72 | **Painter** | `level-579-job-painter.level.json` | 48×36 | 1728 | 14 | all | 5 | 68 | %75 | Medium |
| 73 | **Veterinarian** | `level-2788-job-veterinarian.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %75 | Medium |
| 74 | **Nurse** | `level-2789-job-nurse.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %71 | Medium |
| 75 | **Tailor** | `level-2790-job-tailor.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %71 | Medium |
| 76 | **Mail Carrier** | `level-580-job-mail-carrier.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %67 | Medium |
| 77 | **Photographer** | `level-2791-job-photographer.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %62 | Hard |
| 78 | **Lifeguard** | `level-2792-job-lifeguard.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %62 | Hard |
| 79 | **Pilot** | `level-581-job-pilot.level.json` | 48×36 | 1728 | 7 | all | 5 | 56 | %58 | Hard |
| 80 | **Carpenter** | `level-2793-job-carpenter.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %54 | Hard |
| 81 | **Teacher** | `level-582-job-teacher.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %50 | Hard |
| 82 | **Scientist** | `level-583-job-scientist.level.json` | 48×36 | 1728 | 15 | all | 5 | 76 | %42 | Expert |
| 83 | **Gardener** | `level-2794-job-gardener.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %42 | Expert |
| 84 | **Librarian** | `level-584-job-librarian.level.json` | 48×36 | 1728 | 14 | all | 5 | 69 | %38 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Single-Axis Solar Tracker Through a Day, Linear Fresnel
  Mirrors and Common Receiver, Thermally Stratified Water Tank, Induction Generator Rotor Cross-Section, Offshore
  Turbine Tripod Foundation, Oscillating Tidal Hydrofoil and Piston, Battery Charge and Local Demand Dashboard,
  Visible and Infrared Spectral Split, Bidirectional Airflow through Rock Storage, Roof Daylight Tube and Ceiling
  Diffuser), `LevelsToBeAdded/`'daki `active-theme-expansion-5/energy/` paketinden; dosyaları raftakilerden sonraki
  numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%88); eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Thermophotovoltaic Cell and Returned Radiation, Solar Chimney
  and Glazed Collector, Piezoelectric Tile and Electrode Light, Reverse Electrodialysis Membrane Stack, Potential
  Energy at Two Heights, Thermal Storage and Packed-Bed Flow, Triboelectric Charge on Separated Surfaces, Ocean
  Thermal Energy Intakes, Compressed Air Storage and Two Gauges, Regenerative Braking between Metro Trains),
  `LevelsToBeAdded/`'daki `active-theme-expansion-6/energy/` paketinden; dosyaları raftakilerden sonraki numaralarla.
  Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%96); eski bölümlerin dosyaları ve kendi
  aralarındaki sıraları değişmedi. Tema artık 84 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Battery** | `level-585-energy-battery.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %100 | Easy |
| 2 | **Thermoelectric Panel** | `level-3602-energy-thermoelectric-panel.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %100 | Easy |
| 3 | **Thin-Film Solar Cell Layers** | `level-4870-en4-thin-film-cell-layers.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %100 | Easy |
| 4 | **Offshore Turbine Tripod Foundation** | `level-5950-en5-offshore-tripod-foundation.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %100 | Easy |
| 5 | **Oscillating Tidal Hydrofoil and Piston** | `level-5951-en5-oscillating-tidal-hydrofoil.level.json` | 48×36 | 1728 | 13 | all | 5 | 70 | %100 | Easy |
| 6 | **Solar Chimney and Glazed Collector** | `level-8210-en6-solar-chimney-collector-airflow.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %100 | Easy |
| 7 | **Piezoelectric Tile and Electrode Light** | `level-8211-en6-piezo-tile-electrodes.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %100 | Easy |
| 8 | **Solar Panel** | `level-586-energy-solar-panel.level.json` | 48×48 | 2304 | 7 | all | 5 | 66 | %96 | Easy |
| 9 | **Power Plug** | `level-2795-energy-power-plug.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %96 | Easy |
| 10 | **Rooftop Solar Collector** | `level-3596-energy-rooftop-solar-collector.level.json` | 48×36 | 1728 | 14 | all | 5 | 70 | %96 | Easy |
| 11 | **Parabolic Solar Trough** | `level-3597-energy-parabolic-solar-trough.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 12 | **Pumped Storage Cross-Section** | `level-3598-energy-pumped-storage-section.level.json` | 48×36 | 1728 | 13 | all | 5 | 71 | %96 | Easy |
| 13 | **Fuel Cell Cutaway** | `level-3601-energy-fuel-cell-cutaway.level.json` | 48×36 | 1728 | 13 | all | 5 | 75 | %96 | Easy |
| 14 | **Floating Solar Farm** | `level-3603-energy-floating-solar-farm.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 15 | **Neighborhood Microgrid** | `level-3604-energy-neighborhood-microgrid.level.json` | 48×36 | 1728 | 13 | all | 5 | 65 | %96 | Easy |
| 16 | **Gravity Storage Tower** | `level-3605-energy-gravity-storage-tower.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 17 | **Vertical-Axis Wind Turbine** | `level-4846-energy-vertical-axis-turbine.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %96 | Easy |
| 18 | **Underground Hot-Water Storage** | `level-4847-energy-underground-hot-water-store.level.json` | 48×36 | 1728 | 14 | all | 5 | 69 | %96 | Easy |
| 19 | **Molten-Salt Solar Tower** | `level-4848-energy-molten-salt-solar-tower.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 20 | **Shoreline Oscillating Water Column** | `level-4849-energy-shoreline-oscillating-water-column.level.json` | 48×36 | 1728 | 14 | all | 5 | 73 | %96 | Easy |
| 21 | **Compressed Air Storage Section** | `level-4850-energy-compressed-air-storage.level.json` | 48×36 | 1728 | 13 | all | 5 | 73 | %96 | Easy |
| 22 | **Pedal Dynamo** | `level-4851-energy-pedal-dynamo.level.json` | 48×36 | 1728 | 14 | all | 5 | 69 | %96 | Easy |
| 23 | **Twin-Tank Flow Battery** | `level-4852-energy-flow-battery-tanks.level.json` | 48×36 | 1728 | 13 | all | 5 | 74 | %96 | Easy |
| 24 | **Regenerative Braking Display** | `level-4853-energy-regenerative-braking-display.level.json` | 48×36 | 1728 | 12 | all | 5 | 65 | %96 | Easy |
| 25 | **District Heating Main** | `level-4854-energy-district-heating-main.level.json` | 48×36 | 1728 | 14 | all | 5 | 73 | %96 | Easy |
| 26 | **Solar Chimney Collector Roof** | `level-4856-en3-solar-chimney-collector.level.json` | 48×36 | 1728 | 13 | all | 5 | 65 | %96 | Easy |
| 27 | **Screw Turbine with a Fish Pass** | `level-4857-en3-archimedes-screw-fish-pass.level.json` | 48×36 | 1728 | 13 | all | 5 | 63 | %96 | Easy |
| 28 | **Piezoelectric Cantilever from Vibration** | `level-4858-en3-piezoelectric-cantilever.level.json` | 48×36 | 1728 | 15 | all | 5 | 68 | %96 | Easy |
| 29 | **Osmotic Energy Membrane** | `level-4860-en3-osmotic-membrane.level.json` | 48×36 | 1728 | 13 | all | 5 | 66 | %96 | Easy |
| 30 | **Wave Overtopping Basin** | `level-4861-en3-wave-overtopping-basin.level.json` | 48×36 | 1728 | 11 | all | 5 | 62 | %96 | Easy |
| 31 | **Hinged Wave Energy Flap** | `level-4862-en3-hinged-wave-flap.level.json` | 48×36 | 1728 | 15 | all | 5 | 69 | %96 | Easy |
| 32 | **Deep Lake Water Cooling** | `level-4863-en3-deep-lake-cooling.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %96 | Easy |
| 33 | **Phase-Change Roof Storage Panels** | `level-4864-en3-phase-change-roof-panels.level.json` | 48×36 | 1728 | 14 | all | 6 | 71 | %96 | Easy |
| 34 | **Lens-Focused Solar Cooker** | `level-4865-en3-lens-solar-cooker.level.json` | 48×36 | 1728 | 15 | all | 5 | 72 | %96 | Easy |
| 35 | **Bidirectional Electricity Meter** | `level-4866-en4-bidirectional-meter-day-night.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 36 | **Crossflow Waste Heat Recovery** | `level-4867-en4-crossflow-heat-recovery.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %96 | Easy |
| 37 | **Vertical Ground-Source Pipe Loops** | `level-4868-en4-vertical-ground-loop-pairs.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 38 | **Low-Head Weir Turbine** | `level-4869-en4-low-head-weir-turbine.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 39 | **Day–Night Energy Demand Curve** | `level-4871-en4-day-night-demand-curve.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %96 | Easy |
| 40 | **Facade Shade Panels and Sun Angles** | `level-4872-en4-facade-shading-sun-angles.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 41 | **Counterbalanced Funicular Cars** | `level-4873-en4-funicular-counterbalanced-cars.level.json` | 48×36 | 1728 | 14 | all | 5 | 69 | %96 | Easy |
| 42 | **Air and Vapor in a Cooling Tower** | `level-4874-en4-evaporative-cooling-tower.level.json` | 48×36 | 1728 | 7 | all | 5 | 61 | %96 | Easy |
| 43 | **Induction Generator Rotor Cross-Section** | `level-5949-en5-induction-generator-rotor.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 44 | **Battery Charge and Local Demand Dashboard** | `level-5952-en5-battery-charge-vs-demand-dashboard.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 45 | **Bidirectional Airflow through Rock Storage** | `level-5954-en5-rock-bed-air-storage.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 46 | **Roof Daylight Tube and Ceiling Diffuser** | `level-5955-en5-roof-daylight-tube.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 47 | **Thermophotovoltaic Cell and Returned Radiation** | `level-8209-en6-thermophotovoltaic-returning-radiation.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %96 | Easy |
| 48 | **Reverse Electrodialysis Membrane Stack** | `level-8212-en6-reverse-electrodialysis-membranes.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 49 | **Potential Energy at Two Heights** | `level-8213-en6-gravitational-energy-two-heights.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 50 | **Thermal Storage and Packed-Bed Flow** | `level-8214-en6-packed-bed-thermal-storage.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 51 | **Triboelectric Charge on Separated Surfaces** | `level-8215-en6-triboelectric-surfaces-separating.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 52 | **Ocean Thermal Energy Intakes** | `level-8216-en6-otec-warm-and-cold-intakes.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 53 | **Compressed Air Storage and Two Gauges** | `level-8217-en6-compressed-air-two-gauges.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 54 | **Regenerative Braking between Metro Trains** | `level-8218-en6-metro-regenerative-power-transfer.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 55 | **Wind Turbine** | `level-587-energy-wind-turbine.level.json` | 48×36 | 1728 | 4 | bottom | 5 | 69 | %92 | Easy |
| 56 | **Fuel Tank** | `level-2796-energy-fuel-tank.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %92 | Easy |
| 57 | **Heat Pump Cycle** | `level-3600-energy-heat-pump-cycle.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %92 | Easy |
| 58 | **Four Stages of an Organic Rankine Cycle** | `level-4859-en3-organic-rankine-cycle.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %92 | Easy |
| 59 | **Campus Cogeneration Flow** | `level-4875-en4-campus-cogeneration-flow.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %92 | Easy |
| 60 | **Single-Axis Solar Tracker Through a Day** | `level-5946-en5-single-axis-solar-tracker.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %92 | Easy |
| 61 | **Thermally Stratified Water Tank** | `level-5948-en5-stratified-water-tank.level.json` | 48×36 | 1728 | 13 | all | 5 | 74 | %92 | Easy |
| 62 | **Visible and Infrared Spectral Split** | `level-5953-en5-visible-infrared-spectral-split.level.json` | 48×36 | 1728 | 12 | all | 5 | 60 | %92 | Easy |
| 63 | **Oil Pump** | `level-588-energy-oil-pump.level.json` | 48×48 | 2304 | 7 | all | 5 | 63 | %88 | Medium |
| 64 | **Electric Pylon** | `level-2797-energy-electric-pylon.level.json` | 48×48 | 2304 | 6 | all | 5 | 60 | %88 | Medium |
| 65 | **Linear Fresnel Mirrors and Common Receiver** | `level-5947-en5-linear-fresnel-receiver.level.json` | 48×36 | 1728 | 11 | all | 5 | 62 | %88 | Medium |
| 66 | **Charging Station** | `level-589-energy-charging-station.level.json` | 48×48 | 2304 | 10 | all | 5 | 65 | %83 | Medium |
| 67 | **Wind Farm** | `level-2798-energy-wind-farm.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %83 | Medium |
| 68 | **Thermal Storage Oven Bricks** | `level-4855-energy-heat-storage-bricks.level.json` | 48×36 | 1728 | 15 | all | 5 | 68 | %83 | Medium |
| 69 | **Hydro Dam** | `level-590-energy-hydro-dam.level.json` | 48×36 | 1728 | 9 | all | 5 | 75 | %79 | Medium |
| 70 | **Electric Meter** | `level-2799-energy-electric-meter.level.json` | 48×48 | 2304 | 7 | all | 5 | 60 | %79 | Medium |
| 71 | **Nuclear Plant** | `level-591-energy-nuclear-plant.level.json` | 48×48 | 2304 | 8 | all | 5 | 72 | %75 | Medium |
| 72 | **Solar Farm** | `level-2800-energy-solar-farm.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %75 | Medium |
| 73 | **Generator** | `level-2801-energy-generator.level.json` | 48×48 | 2304 | 8 | all | 5 | 62 | %71 | Medium |
| 74 | **Power Bank** | `level-2802-energy-power-bank.level.json` | 48×48 | 2304 | 8 | all | 5 | 74 | %71 | Medium |
| 75 | **Flywheel Storage Module** | `level-3599-energy-flywheel-storage-module.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %71 | Medium |
| 76 | **Geothermal Plant** | `level-592-energy-geothermal.level.json` | 48×36 | 1728 | 9 | all | 5 | 61 | %67 | Medium |
| 77 | **Tidal Turbine** | `level-2803-energy-tidal-turbine.level.json` | 48×48 | 2304 | 8 | all | 5 | 68 | %62 | Hard |
| 78 | **Transformer** | `level-2804-energy-transformer.level.json` | 48×48 | 2304 | 8 | sides | 5 | 71 | %62 | Hard |
| 79 | **Wave Energy** | `level-593-energy-wave-energy.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %58 | Hard |
| 80 | **Coal Plant** | `level-594-energy-coal-plant.level.json` | 48×36 | 1728 | 10 | sides | 5 | 69 | %50 | Hard |
| 81 | **Water Wheel** | `level-2805-energy-water-wheel.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %50 | Hard |
| 82 | **Gas Station** | `level-2806-energy-gas-station.level.json` | 48×48 | 2304 | 11 | all | 5 | 79 | %46 | Hard |
| 83 | **Biogas** | `level-595-energy-biogas.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %42 | Expert |
| 84 | **Power Grid** | `level-596-energy-power-grid.level.json` | 48×36 | 1728 | 8 | sides | 5 | 68 | %38 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Historic Dovecote and Rock Courtyard, Low-Slit Bird Hide with
  External Stair, Courtyard House with a Windcatcher, City Garden Honey House Canopy, Outdoor Pool Office with a
  Facade Clock, School Kitchen Greenhouse and Rain Tank, Historic Fish Auction Hall and Awning, Trail Shelter Between
  Two Slopes, Communal Bread Oven Built Into a Wall, Citrus Packing Building with Opening Sun Windows),
  `LevelsToBeAdded/`'daki `active-theme-expansion-5/buildings/` paketinden; dosyaları raftakilerden sonraki
  numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %96–%92); eski bölümlerin dosyaları
  ve kendi aralarındaki sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Icelandic Turf House on a Slope, Wetland Center and Glass
  Observation Cube, Neighborhood Workshops with Colored Awnings, Seafront Pavilion with Fan-Shaped Eaves, Textile Mill
  with Red Sawtooth Roof, Student Residence around an Oval Courtyard, Adobe Guesthouse with Vent Tower, Gymnasium with
  Four Asymmetrical Porticos, Sloped City Greenhouse and Open Court, Harbor Customs House and Stacked Arches),
  `LevelsToBeAdded/`'daki `active-theme-expansion-6/buildings/` paketinden; dosyaları raftakilerden sonraki
  numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%96); eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 84 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Igloo** | `level-597-building-igloo.level.json` | 48×48 | 2304 | 5 | all | 5 | 70 | %100 | Easy |
| 2 | **Coastal Lifeguard Station Balcony** | `level-4887-bu3-lifeguard-balcony-station.level.json` | 48×36 | 1728 | 14 | all | 5 | 77 | %100 | Easy |
| 3 | **Gymnasium with Four Asymmetrical Porticos** | `level-8226-bu6-gymnasium-four-asymmetrical-porticos.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %100 | Easy |
| 4 | **Tent** | `level-598-building-tent.level.json` | 48×48 | 2304 | 7 | all | 5 | 64 | %96 | Easy |
| 5 | **Bungalow** | `level-2819-building-bungalow.level.json` | 48×48 | 2304 | 6 | all | 5 | 62 | %96 | Easy |
| 6 | **Lantern Greenhouse** | `level-3606-building-lantern-greenhouse.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 7 | **Covered Market Passage** | `level-3609-building-market-passage.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 8 | **Canal House** | `level-3610-building-canal-house.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 9 | **Coastal Hangar** | `level-3611-building-coastal-hangar.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 10 | **Ice-Rink Dome** | `level-3612-building-ice-rink-dome.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 11 | **Water Tower** | `level-3613-building-water-tower.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 12 | **Arched Bank Facade** | `level-3614-building-arched-bank-facade.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %96 | Easy |
| 13 | **Timber Opera House** | `level-3615-building-wooden-opera-house.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 14 | **Public Bath Domes** | `level-4876-building-public-bath-domes.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %96 | Easy |
| 15 | **Alpine A-Frame Shelter** | `level-4877-building-alpine-a-frame-shelter.level.json` | 48×36 | 1728 | 14 | all | 5 | 77 | %96 | Easy |
| 16 | **Terraced Fish Market** | `level-4878-building-terraced-fish-market.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 17 | **Coastal Weather Station** | `level-4879-building-coastal-weather-station.level.json` | 48×36 | 1728 | 13 | all | 5 | 62 | %96 | Easy |
| 18 | **Fire Lookout Hut** | `level-4880-building-fire-lookout-hut.level.json` | 48×36 | 1728 | 15 | all | 5 | 76 | %96 | Easy |
| 19 | **Grain Silos** | `level-4882-building-grain-silos.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 20 | **Old River Customs House** | `level-4883-building-old-river-customs-house.level.json` | 48×36 | 1728 | 14 | all | 5 | 73 | %96 | Easy |
| 21 | **Arcaded Bakery Building** | `level-4885-building-arcaded-bakery-building.level.json` | 48×36 | 1728 | 12 | all | 5 | 75 | %96 | Easy |
| 22 | **North-Light Brick Art Studio** | `level-4886-bu3-north-light-art-studio.level.json` | 48×36 | 1728 | 15 | all | 5 | 70 | %96 | Easy |
| 23 | **Aviary Facade with Colorful Bays** | `level-4888-bu3-aviary-colorful-bays.level.json` | 48×36 | 1728 | 15 | all | 5 | 70 | %96 | Easy |
| 24 | **Mountain Observatory Rotating Dome** | `level-4889-bu3-mountain-rotating-observatory.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 25 | **Earth-Covered Cellar Entrance** | `level-4890-bu3-earth-covered-cellar-entry.level.json` | 48×36 | 1728 | 13 | all | 5 | 62 | %96 | Easy |
| 26 | **Urban Pumping Station and Tubes** | `level-4891-bu3-urban-pump-station.level.json` | 48×36 | 1728 | 13 | all | 5 | 67 | %96 | Easy |
| 27 | **Indoor Riding Arena Opening Facade** | `level-4893-bu3-riding-arena-opening-facade.level.json` | 48×36 | 1728 | 13 | all | 5 | 76 | %96 | Easy |
| 28 | **Fruit Workshop with Roof Drying Racks** | `level-4894-bu3-fruit-drying-workshop.level.json` | 48×36 | 1728 | 15 | all | 5 | 73 | %96 | Easy |
| 29 | **Corner Civil Wedding Hall** | `level-4895-bu3-corner-civil-wedding-hall.level.json` | 48×36 | 1728 | 15 | all | 5 | 68 | %96 | Easy |
| 30 | **Hillside Music Rehearsal Room** | `level-4896-bu4-hillside-music-rehearsal-room.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 31 | **Plant Nursery Store with a Leaf Canopy** | `level-4897-bu4-leaf-canopy-nursery-store.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 32 | **Outdoor Cinema Ticket Kiosk** | `level-4898-bu4-outdoor-cinema-ticket-kiosk.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 33 | **Striped-Brick Public Laundry** | `level-4899-bu4-striped-brick-laundromat.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 34 | **Olive Mill with Glazed Well Courtyard** | `level-4900-bu4-olive-mill-glass-courtyard.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 35 | **Greenhouse Cafe with a Curved Roof** | `level-4901-bu4-curved-roof-greenhouse-cafe.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %96 | Easy |
| 36 | **Floating Water Gauge House** | `level-4902-bu4-floating-water-gauge-house.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 37 | **Stepped Mountain Visitor Centre** | `level-4903-bu4-stepped-mountain-visitor-center.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 38 | **Open Coastal Reading Pavilion** | `level-4904-bu4-open-coastal-reading-pavilion.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 39 | **Coastal Fishing Huts in Long Arches** | `level-4905-bu4-arched-coastal-fishing-huts.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 40 | **Historic Dovecote and Rock Courtyard** | `level-5956-bu5-historic-dovecote-courtyard.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 41 | **Courtyard House with a Windcatcher** | `level-5958-bu5-courtyard-windcatcher-house.level.json` | 48×36 | 1728 | 13 | all | 5 | 68 | %96 | Easy |
| 42 | **City Garden Honey House Canopy** | `level-5959-bu5-city-garden-honey-house.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 43 | **Outdoor Pool Office with a Facade Clock** | `level-5960-bu5-pool-office-facade-clock.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %96 | Easy |
| 44 | **School Kitchen Greenhouse and Rain Tank** | `level-5961-bu5-school-kitchen-greenhouse-rainwater.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 45 | **Historic Fish Auction Hall and Awning** | `level-5962-bu5-fish-auction-arcaded-awning.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 46 | **Trail Shelter Between Two Slopes** | `level-5963-bu5-hiking-shelter-between-slopes.level.json` | 48×36 | 1728 | 13 | all | 5 | 71 | %96 | Easy |
| 47 | **Communal Bread Oven Built Into a Wall** | `level-5964-bu5-communal-bread-oven-house.level.json` | 48×36 | 1728 | 12 | all | 5 | 65 | %96 | Easy |
| 48 | **Citrus Packing Building with Opening Sun Windows** | `level-5965-bu5-citrus-packing-sun-window.level.json` | 48×36 | 1728 | 14 | all | 5 | 72 | %96 | Easy |
| 49 | **Icelandic Turf House on a Slope** | `level-8219-bu6-icelandic-turf-roof-house.level.json` | 48×36 | 1728 | 9 | all | 5 | 59 | %96 | Easy |
| 50 | **Wetland Center and Glass Observation Cube** | `level-8220-bu6-wetlands-observation-cube.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 51 | **Neighborhood Workshops with Colored Awnings** | `level-8221-bu6-stacked-neighborhood-workshop-awnings.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 52 | **Seafront Pavilion with Fan-Shaped Eaves** | `level-8222-bu6-seafront-fan-eave-pavilion.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 53 | **Textile Mill with Red Sawtooth Roof** | `level-8223-bu6-textile-mill-red-sawtooth-roof.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 54 | **Student Residence around an Oval Courtyard** | `level-8224-bu6-student-residence-oval-courtyard.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %96 | Easy |
| 55 | **Adobe Guesthouse with Vent Tower** | `level-8225-bu6-adobe-guesthouse-vent-tower.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %96 | Easy |
| 56 | **Sloped City Greenhouse and Open Court** | `level-8227-bu6-sloped-city-greenhouse.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 57 | **Harbor Customs House and Stacked Arches** | `level-8228-bu6-harbor-customs-stacked-arches.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 58 | **Log Cabin** | `level-599-building-log-cabin.level.json` | 48×48 | 2304 | 7 | all | 5 | 66 | %92 | Easy |
| 59 | **Barn** | `level-2820-building-barn.level.json` | 48×48 | 2304 | 7 | all | 5 | 72 | %92 | Easy |
| 60 | **Striped-Facade City Hall** | `level-4881-building-striped-facade-city-hall.level.json` | 48×36 | 1728 | 13 | all | 5 | 74 | %92 | Easy |
| 61 | **Low-Slit Bird Hide with External Stair** | `level-5957-bu5-low-slit-bird-hide.level.json` | 48×36 | 1728 | 13 | all | 5 | 71 | %92 | Easy |
| 62 | **Lighthouse** | `level-600-building-lighthouse.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %88 | Medium |
| 63 | **Apartment Block** | `level-2821-building-apartment-block.level.json` | 48×48 | 2304 | 8 | all | 5 | 61 | %88 | Medium |
| 64 | **Library Reading Room** | `level-3607-building-library-reading-room.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %88 | Medium |
| 65 | **Colorful Station Facade** | `level-3608-building-colorful-station-facade.level.json` | 48×36 | 1728 | 14 | all | 5 | 70 | %88 | Medium |
| 66 | **Dormitory with Crossing Staircases** | `level-4892-bu3-dormitory-cross-stairs.level.json` | 48×36 | 1728 | 14 | all | 5 | 66 | %88 | Medium |
| 67 | **Windmill** | `level-601-building-windmill.level.json` | 48×36 | 1728 | 8 | all | 5 | 57 | %83 | Medium |
| 68 | **Clinic** | `level-2822-building-clinic.level.json` | 48×48 | 2304 | 8 | all | 5 | 66 | %83 | Medium |
| 69 | **Round-Roof Fishing Cooperative** | `level-4884-building-round-roof-fishing-coop.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %83 | Medium |
| 70 | **Museum** | `level-2823-building-museum.level.json` | 48×48 | 2304 | 9 | all | 5 | 72 | %79 | Medium |
| 71 | **Greenhouse** | `level-2824-building-greenhouse.level.json` | 48×48 | 2304 | 9 | all | 5 | 68 | %79 | Medium |
| 72 | **Skyscraper** | `level-602-building-skyscraper.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %75 | Medium |
| 73 | **Library** | `level-2825-building-library.level.json` | 48×48 | 2304 | 10 | all | 5 | 71 | %75 | Medium |
| 74 | **Schoolhouse** | `level-2826-building-schoolhouse.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %71 | Medium |
| 75 | **Thatched Cottage** | `level-2827-building-thatched-cottage.level.json` | 48×48 | 2304 | 10 | all | 5 | 69 | %71 | Medium |
| 76 | **Treehouse** | `level-603-building-treehouse.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %67 | Medium |
| 77 | **Train Station** | `level-2828-building-train-station.level.json` | 48×48 | 2304 | 10 | all | 5 | 75 | %62 | Hard |
| 78 | **Fire Station** | `level-2829-building-fire-station.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %62 | Hard |
| 79 | **Castle** | `level-604-building-castle.level.json` | 48×36 | 1728 | 8 | all | 5 | 57 | %58 | Hard |
| 80 | **Workshop** | `level-2830-building-workshop.level.json` | 48×48 | 2304 | 11 | all | 5 | 73 | %54 | Hard |
| 81 | **Shopping Mall** | `level-2831-building-shopping-mall.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %54 | Hard |
| 82 | **Pagoda** | `level-605-building-pagoda.level.json` | 48×36 | 1728 | 6 | all | 5 | 62 | %50 | Hard |
| 83 | **Suspension Bridge** | `level-606-building-suspension-bridge.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 72 | %42 | Expert |
| 84 | **Stadium** | `level-607-building-stadium.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %38 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Hand-Crank Mimeograph and Ink Tray, Super Eight Camera and
  Leather Case, Acetate Slide Case with Hinged Glass, Shortwave Receiver with Accordion Antenna, Pocket Television
  with a Brightness Slider, Two-Color Knitting Row Counter, Mechanical Page Number Stamp, Hand-Crank Payroll Slip
  Printer, Pocket Compass with Folding Sight, Green VFD Pocket Calculator), `LevelsToBeAdded/`'daki
  `active-theme-expansion-5/retro/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Mechanical Taximeter with Three Drums, Moving Tape Timer and
  Sliding Needle, Green Portable Word Processor, Paper Tape Reader and Twin Spools, Modular Player with Cassette
  Spring Lid, Slide Viewer and Translucent Film, Analog Detector Gauge with Needle, Embossing Label Maker and Tape,
  Electronic Chessboard and Four Move Lights, Pocket Dictionary and Side Cartridge), `LevelsToBeAdded/`'daki
  `active-theme-expansion-6/retro/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%83); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 84 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Floppy Disk** | `level-608-retro-floppy-disk.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %100 | Easy |
| 2 | **Fold-Out Film Viewer** | `level-4915-retro-folding-film-viewer.level.json` | 48×36 | 1728 | 11 | all | 5 | 62 | %100 | Easy |
| 3 | **Portable Darkroom Photo Enlarger** | `level-4933-re4-darkroom-photo-enlarger.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %100 | Easy |
| 4 | **Hand-Crank Mimeograph and Ink Tray** | `level-5966-re5-mimeograph-ink-drum.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %100 | Easy |
| 5 | **Acetate Slide Case with Hinged Glass** | `level-5968-re5-acetate-slide-glass-case.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %100 | Easy |
| 6 | **Two-Color Knitting Row Counter** | `level-5971-re5-knit-row-counter.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %100 | Easy |
| 7 | **Paper Tape Reader and Twin Spools** | `level-8232-re6-paper-tape-reader-spools.level.json` | 48×36 | 1728 | 7 | all | 5 | 74 | %100 | Easy |
| 8 | **Modular Player with Cassette Spring Lid** | `level-8233-re6-modular-player-spring-cassette-lid.level.json` | 48×36 | 1728 | 11 | all | 5 | 62 | %100 | Easy |
| 9 | **Cassette Tape** | `level-609-retro-cassette-tape.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %96 | Easy |
| 10 | **Video Cassette** | `level-2807-retro-video-cassette.level.json` | 48×36 | 1728 | 7 | all | 5 | 61 | %96 | Easy |
| 11 | **Stereo Cartridge** | `level-3617-retro-stereo-cartridge.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 12 | **Mechanical Lever Calculator** | `level-3618-retro-lever-mechanical-calculator.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %96 | Easy |
| 13 | **Hand-Crank Film Projector** | `level-3619-retro-hand-crank-film-projector.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 14 | **Vintage Picnic Radio** | `level-3621-retro-picnic-radio.level.json` | 48×36 | 1728 | 13 | all | 5 | 71 | %96 | Easy |
| 15 | **Square Pixel Watch Game** | `level-3624-retro-pixel-watch-game.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 16 | **Wooden Slide Rule** | `level-4910-retro-wooden-slide-rule.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 17 | **Telephone Index Box** | `level-4911-retro-telephone-index-box.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 18 | **Chrome-Lever Kitchen Scale** | `level-4912-retro-chrome-lever-kitchen-scale.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 19 | **Folding Desktop Stereoscope** | `level-4916-rt3-folding-stereoscope.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %96 | Easy |
| 20 | **Dashboard Rolling Road Map Reader** | `level-4917-rt3-rolling-road-map-reader.level.json` | 48×36 | 1728 | 12 | all | 5 | 64 | %96 | Easy |
| 21 | **Number-Lift Mechanical Desk Calendar** | `level-4919-rt3-mechanical-desk-calendar.level.json` | 48×36 | 1728 | 11 | all | 5 | 62 | %96 | Easy |
| 22 | **Box Camera with Side Mirror** | `level-4920-rt3-side-mirror-box-camera.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 23 | **Squeeze-Action Mechanical Flashlight** | `level-4921-rt3-squeeze-flashlight.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 24 | **Glowing Tube VU Meter** | `level-4922-rt3-glowing-vu-tube.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %96 | Easy |
| 25 | **Four-Face Photo Flashcube** | `level-4923-rt3-four-face-flashcube.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 26 | **Mechanical Camera Self-Timer** | `level-4924-rt3-mechanical-camera-timer.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 27 | **Vintage Hose Dryer Bonnet** | `level-4925-rt3-vintage-hair-dryer-hood.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 28 | **One-Eye Card Viewer with Side Lid** | `level-4926-re4-one-eye-card-viewer.level.json` | 48×36 | 1728 | 11 | all | 5 | 63 | %96 | Easy |
| 29 | **Mechanical Chain Money Counter** | `level-4927-re4-mechanical-chain-money-counter.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %96 | Easy |
| 30 | **Fuel Pump with Rotating Number Drums** | `level-4928-re4-fuel-pump-number-drums.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 31 | **Electric Typewriter's Replaceable Typeball** | `level-4929-re4-replaceable-typeball.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %96 | Easy |
| 32 | **Stereo Slide Viewer with Two Lenses** | `level-4930-re4-stereo-slide-viewer-lenses.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 33 | **Three-Color CRT Monitor Cutaway** | `level-4931-re4-three-color-crt-cutaway.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %96 | Easy |
| 34 | **Tram Ticket Punch Nose** | `level-4934-re4-tram-ticket-punch-nose.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 35 | **Mechanical Timetable Station Window** | `level-4935-re4-mechanical-station-card-window.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 36 | **Super Eight Camera and Leather Case** | `level-5967-re5-super-eight-camera-leather-case.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 37 | **Shortwave Receiver with Accordion Antenna** | `level-5969-re5-shortwave-window-accordion-antenna.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 38 | **Pocket Television with a Brightness Slider** | `level-5970-re5-pocket-tv-brightness-slider.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 39 | **Mechanical Page Number Stamp** | `level-5972-re5-mechanical-page-number-stamp.level.json` | 48×36 | 1728 | 9 | all | 5 | 61 | %96 | Easy |
| 40 | **Hand-Crank Payroll Slip Printer** | `level-5973-re5-crank-payroll-slip-printer.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %96 | Easy |
| 41 | **Pocket Compass with Folding Sight** | `level-5974-re5-folding-sight-pocket-compass.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 42 | **Green VFD Pocket Calculator** | `level-5975-re5-green-vfd-pocket-calculator.level.json` | 48×36 | 1728 | 7 | all | 6 | 65 | %96 | Easy |
| 43 | **Moving Tape Timer and Sliding Needle** | `level-8230-re6-moving-tape-timer-needle.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 44 | **Green Portable Word Processor** | `level-8231-re6-green-portable-word-processor.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 45 | **Slide Viewer and Translucent Film** | `level-8234-re6-slide-viewer-transparent-frame.level.json` | 48×36 | 1728 | 8 | all | 5 | 60 | %96 | Easy |
| 46 | **Analog Detector Gauge with Needle** | `level-8235-re6-analog-detector-indicator-needle.level.json` | 48×36 | 1728 | 9 | all | 5 | 59 | %96 | Easy |
| 47 | **Embossing Label Maker and Tape** | `level-8236-re6-embossing-label-wheel.level.json` | 48×36 | 1728 | 11 | all | 5 | 63 | %96 | Easy |
| 48 | **Electronic Chessboard and Four Move Lights** | `level-8237-re6-electronic-chess-move-lights.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %96 | Easy |
| 49 | **Lava Lamp** | `level-610-retro-lava-lamp.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %92 | Easy |
| 50 | **Beeper** | `level-2808-retro-beeper.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %92 | Easy |
| 51 | **Portable Writing Tablet** | `level-3622-retro-portable-writing-tablet.level.json` | 48×36 | 1728 | 11 | all | 5 | 63 | %92 | Easy |
| 52 | **Vinyl Brush and Felt Mat** | `level-4908-retro-vinyl-brush-and-felt-mat.level.json` | 48×36 | 1728 | 11 | all | 5 | 62 | %92 | Easy |
| 53 | **Pushbutton Light Meter** | `level-4909-retro-pushbutton-light-meter.level.json` | 48×36 | 1728 | 12 | all | 5 | 60 | %92 | Easy |
| 54 | **Flexible Vinyl Single** | `level-4918-rt3-flexible-vinyl-single.level.json` | 48×36 | 1728 | 11 | all | 5 | 60 | %92 | Easy |
| 55 | **Tube Radio Mirrored Channel Scale** | `level-4932-re4-tube-radio-channel-scale.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %92 | Easy |
| 56 | **Mechanical Taximeter with Three Drums** | `level-8229-re6-mechanical-taximeter-price-drums.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %92 | Easy |
| 57 | **Rotary Phone** | `level-611-retro-rotary-phone.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %88 | Medium |
| 58 | **Game Cartridge** | `level-2809-retro-game-cartridge.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %88 | Medium |
| 59 | **Portable CD Player** | `level-3620-retro-portable-cd-player.level.json` | 48×36 | 1728 | 12 | all | 5 | 74 | %88 | Medium |
| 60 | **Melodic Wall Doorbell** | `level-4906-retro-melodic-wall-doorbell.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %88 | Medium |
| 61 | **Film Camera** | `level-612-retro-film-camera.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %83 | Medium |
| 62 | **Virtual Pet** | `level-2810-retro-virtual-pet.level.json` | 48×36 | 1728 | 8 | all | 5 | 77 | %83 | Medium |
| 63 | **Pocket Handheld Console** | `level-3616-retro-pocket-handheld-console.level.json` | 48×36 | 1728 | 12 | all | 5 | 64 | %83 | Medium |
| 64 | **Analog Audio Mixer** | `level-3623-retro-analog-mixer.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %83 | Medium |
| 65 | **Pocket Dictionary and Side Cartridge** | `level-8238-re6-pocket-dictionary-side-card.level.json` | 48×36 | 1728 | 11 | all | 6 | 64 | %83 | Medium |
| 66 | **Retro TV** | `level-613-retro-retro-tv.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %79 | Medium |
| 67 | **Disco Ball** | `level-2811-retro-disco-ball.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %79 | Medium |
| 68 | **Fabric-Covered Wire Recorder** | `level-4913-retro-fabric-wire-recorder.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %79 | Medium |
| 69 | **Joystick** | `level-614-retro-joystick.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %75 | Medium |
| 70 | **Roller Disco** | `level-2812-retro-roller-disco.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %75 | Medium |
| 71 | **Pocket Calculator** | `level-2813-retro-pocket-calculator.level.json` | 48×36 | 1728 | 9 | all | 5 | 58 | %71 | Medium |
| 72 | **Phone Booth** | `level-2814-retro-phone-booth.level.json` | 48×36 | 1728 | 9 | all | 5 | 57 | %71 | Medium |
| 73 | **Tabletop Token Changer** | `level-3625-retro-tabletop-token-changer.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %71 | Medium |
| 74 | **Typewriter** | `level-615-retro-typewriter.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %67 | Medium |
| 75 | **Instant Camera** | `level-2815-retro-instant-camera.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %62 | Hard |
| 76 | **Pinball Machine** | `level-2816-retro-pinball-machine.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %62 | Hard |
| 77 | **Record Player** | `level-616-retro-record-player.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %58 | Hard |
| 78 | **Antique Coin Ticket Machine** | `level-4907-retro-antique-coin-ticket-machine.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %58 | Hard |
| 79 | **Overhead Projector** | `level-2817-retro-overhead-projector.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %54 | Hard |
| 80 | **Boombox** | `level-617-retro-boombox.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %50 | Hard |
| 81 | **Slide Projector** | `level-2818-retro-slide-projector.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %46 | Hard |
| 82 | **Pocket LCD Address Book** | `level-4914-retro-lcd-pocket-address-book.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %46 | Hard |
| 83 | **Arcade Machine** | `level-618-retro-arcade-machine.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %42 | Expert |
| 84 | **Jukebox** | `level-619-retro-jukebox.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %38 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (NEAR Shoemaker and Eros, New Horizons Dish and Side Power
  Unit, Pioneer 10 Dish and Long Power Booms, Solar Orbiter and Heat Shield Windows, SOHO with Articulated Solar
  Panels, Deep Impact Separating Its Science Modules, Chang’e 4 Rover Deployment Ramp, Lunar Reconnaissance Orbiter
  Side Panel and Dish, Euclid Optical Aperture and Sunshield, BepiColombo Stacked Orbiters and Transfer Panel),
  `LevelsToBeAdded/`'daki `active-theme-expansion-5/spacecraft/` paketinden; dosyaları raftakilerden sonraki
  numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %96–%92); eski bölümlerin dosyaları
  ve kendi aralarındaki sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (JUICE Radar Boom and Solar Arrays, SLIM and Round Lunar
  Landing Pads, LISA Pathfinder and Two Free Masses, TanDEM-X Pair and Shared Radar Swath, Pioneer Venus Multiprobe
  and Four Capsules, Huygens under Its Main Parachute, Solar Orbiter and Heat Shield Apertures, Landsat 8 Long Solar
  Panel and Scanner, Hayabusa2 and Ryugu Sampling Horn, GRACE-FO Pair and Ranging Beam), `LevelsToBeAdded/`'daki
  `active-theme-expansion-6/spacecraft/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 84 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Capsule** | `level-620-craft-capsule.level.json` | 48×36 | 1728 | 6 | all | 5 | 72 | %100 | Easy |
| 2 | **Sample Return Capsule** | `level-3632-craft-sample-return-capsule.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %100 | Easy |
| 3 | **Lunar Telescope Carrier Concept** | `level-4939-craft-lunar-telescope-carrier.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %100 | Easy |
| 4 | **Gaia Circular Sunshield** | `level-4947-sc3-gaia-circular-sunshield.level.json` | 48×36 | 1728 | 13 | all | 5 | 75 | %100 | Easy |
| 5 | **SLIM and Round Lunar Landing Pads** | `level-8240-sc6-slim-lunar-round-landing-pads.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %100 | Easy |
| 6 | **Pioneer Venus Multiprobe and Four Capsules** | `level-8243-sc6-pioneer-venus-four-entry-probes.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %100 | Easy |
| 7 | **Huygens under Its Main Parachute** | `level-8244-sc6-huygens-titan-main-parachute.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %100 | Easy |
| 8 | **Solar Orbiter and Heat Shield Apertures** | `level-8245-sc6-solar-orbiter-six-shield-apertures.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %100 | Easy |
| 9 | **Lunar Lander** | `level-621-craft-lunar-lander.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %96 | Easy |
| 10 | **Space Tug** | `level-2872-craft-space-tug.level.json` | 48×48 | 2304 | 8 | all | 5 | 59 | %96 | Easy |
| 11 | **Lunar Orbit Ring** | `level-3627-craft-lunar-orbit-ring.level.json` | 48×36 | 1728 | 9 | all | 5 | 75 | %96 | Easy |
| 12 | **Deep-Space Antenna Craft** | `level-3630-craft-deep-space-antenna-craft.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 13 | **Gas Giant Atmosphere Probe** | `level-3633-craft-gas-giant-atmosphere-probe.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 14 | **Orbital Maintenance Platform** | `level-3634-craft-orbital-maintenance-platform.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %96 | Easy |
| 15 | **Briny-Ice Moon Surface Robot** | `level-3635-craft-icy-moon-surface-robot.level.json` | 48×36 | 1728 | 11 | all | 5 | 60 | %96 | Easy |
| 16 | **Solar Probe Heat Shield** | `level-4937-craft-solar-probe-heat-shield.level.json` | 48×36 | 1728 | 14 | all | 5 | 70 | %96 | Easy |
| 17 | **Asteroid-Anchored Sampling Arm** | `level-4938-craft-asteroid-sampling-arm.level.json` | 48×36 | 1728 | 11 | all | 5 | 62 | %96 | Easy |
| 18 | **Orbital Fuel Depot Module** | `level-4941-craft-orbital-fuel-depot.level.json` | 48×36 | 1728 | 13 | all | 5 | 60 | %96 | Easy |
| 19 | **Radar Array Earth Observation Satellite** | `level-4942-craft-radar-array-earth-satellite.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %96 | Easy |
| 20 | **Deep-Space Laser Relay** | `level-4943-craft-laser-comms-deep-space-relay.level.json` | 48×36 | 1728 | 14 | all | 5 | 62 | %96 | Easy |
| 21 | **Winged Mars Weather Station Concept** | `level-4944-craft-winged-mars-weather-station.level.json` | 48×36 | 1728 | 13 | all | 5 | 71 | %96 | Easy |
| 22 | **Stardust Open Aerogel Collector** | `level-4946-sc3-stardust-aerogel-panel.level.json` | 48×36 | 1728 | 13 | all | 5 | 74 | %96 | Easy |
| 23 | **Juno Three Solar Panel Arms** | `level-4948-sc3-juno-three-solar-arms.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 24 | **Two Separating Observation Spacecraft** | `level-4949-sc3-separating-mission-pair.level.json` | 48×36 | 1728 | 14 | all | 5 | 71 | %96 | Easy |
| 25 | **Lander Periscope Camera** | `level-4950-sc3-lander-periscope-camera.level.json` | 48×36 | 1728 | 15 | all | 5 | 68 | %96 | Easy |
| 26 | **Deployable Reflective Membrane Antenna** | `level-4951-sc3-deployable-membrane-antenna.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 27 | **Uncrewed Capsule Under Parafoil** | `level-4953-sc3-return-parafoil.level.json` | 48×36 | 1728 | 13 | all | 5 | 66 | %96 | Easy |
| 28 | **Two Tethered Satellites** | `level-4954-sc3-tethered-satellites.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 29 | **Voyager Golden Record Grooves** | `level-4956-sf4-voyager-golden-record.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %96 | Easy |
| 30 | **Huygens Three Parachute Stages** | `level-4958-sf4-huygens-three-parachutes.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %96 | Easy |
| 31 | **MESSENGER at Mercury** | `level-4959-sf4-messenger-mercury-pass.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 32 | **Rosetta Carrying Philae** | `level-4961-sf4-rosetta-philae-carry.level.json` | 48×36 | 1728 | 10 | all | 5 | 59 | %96 | Easy |
| 33 | **XMM-Newton Nested Mirror Rings** | `level-4962-sf4-xmm-newton-nested-mirrors.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %96 | Easy |
| 34 | **Curiosity Mast Twin Lenses** | `level-4963-sf4-curiosity-mast-twin-lenses.level.json` | 48×36 | 1728 | 11 | all | 5 | 62 | %96 | Easy |
| 35 | **Tiangong Junction and Modules** | `level-4964-sf4-tiangong-junction-modules.level.json` | 48×36 | 1728 | 7 | all | 5 | 66 | %96 | Easy |
| 36 | **Apollo Docking Nose** | `level-4965-sf4-apollo-docking-nose.level.json` | 48×36 | 1728 | 9 | all | 5 | 59 | %96 | Easy |
| 37 | **NEAR Shoemaker and Eros** | `level-5976-sc5-near-shoemaker-four-panels.level.json` | 48×36 | 1728 | 11 | all | 5 | 60 | %96 | Easy |
| 38 | **New Horizons Dish and Side Power Unit** | `level-5977-sc5-new-horizons-dish-and-rtg.level.json` | 48×36 | 1728 | 10 | all | 6 | 65 | %96 | Easy |
| 39 | **Solar Orbiter and Heat Shield Windows** | `level-5979-sc5-solar-orbiter-heat-shield-windows.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 40 | **Chang’e 4 Rover Deployment Ramp** | `level-5982-sc5-change-four-lunar-rover-ramp.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 41 | **Lunar Reconnaissance Orbiter Side Panel and Dish** | `level-5983-sc5-lro-side-panel-and-dish.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %96 | Easy |
| 42 | **Euclid Optical Aperture and Sunshield** | `level-5984-sc5-euclid-optical-aperture-and-shield.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 43 | **BepiColombo Stacked Orbiters and Transfer Panel** | `level-5985-sc5-bepicolombo-stacked-orbiters.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 44 | **JUICE Radar Boom and Solar Arrays** | `level-8239-sc6-juice-radar-boom-cross-arrays.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 45 | **LISA Pathfinder and Two Free Masses** | `level-8241-sc6-lisa-pathfinder-test-masses.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 46 | **TanDEM-X Pair and Shared Radar Swath** | `level-8242-sc6-tandem-x-radar-swath.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 47 | **Landsat 8 Long Solar Panel and Scanner** | `level-8246-sc6-landsat-eight-scanner-and-array.level.json` | 48×36 | 1728 | 11 | all | 5 | 62 | %96 | Easy |
| 48 | **Hayabusa2 and Ryugu Sampling Horn** | `level-8247-sc6-hayabusa-two-ryugu-sampler.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 49 | **GRACE-FO Pair and Ranging Beam** | `level-8248-sc6-grace-fo-twin-satellite-ranging.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 50 | **Space Probe** | `level-622-craft-space-probe.level.json` | 48×36 | 1728 | 8 | all | 5 | 53 | %92 | Easy |
| 51 | **Space Taxi** | `level-2873-craft-space-taxi.level.json` | 48×48 | 2304 | 8 | all | 5 | 70 | %92 | Easy |
| 52 | **Space Telescope Mirror** | `level-3628-craft-space-telescope-mirror.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %92 | Easy |
| 53 | **Lunar Polar Landing Base** | `level-3631-craft-lunar-polar-landing-base.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %92 | Easy |
| 54 | **Flower Starshade Concept** | `level-4936-craft-flower-starshade.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %92 | Easy |
| 55 | **Cargo Tug with Deployable Radiators** | `level-4940-craft-radiator-cargo-tug.level.json` | 48×36 | 1728 | 13 | all | 5 | 63 | %92 | Easy |
| 56 | **Sliding Microgravity Sample Cabinet** | `level-4952-sc3-microgravity-sample-cabinet.level.json` | 48×36 | 1728 | 13 | all | 5 | 66 | %92 | Easy |
| 57 | **Spacecraft Star Tracker Baffle** | `level-4955-sc3-star-tracker-baffle.level.json` | 48×36 | 1728 | 12 | all | 6 | 67 | %92 | Easy |
| 58 | **Hayabusa2 Open Rover Carrier** | `level-4960-sf4-hayabusa2-rover-carrier.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %92 | Easy |
| 59 | **Pioneer 10 Dish and Long Power Booms** | `level-5978-sc5-pioneer-10-dish-power-booms.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %92 | Easy |
| 60 | **SOHO with Articulated Solar Panels** | `level-5980-sc5-soho-folded-solar-panels.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %92 | Easy |
| 61 | **Deep Impact Separating Its Science Modules** | `level-5981-sc5-deep-impact-two-science-modules.level.json` | 48×36 | 1728 | 12 | all | 6 | 71 | %92 | Easy |
| 62 | **Solar Sail** | `level-623-craft-solar-sail.level.json` | 48×48 | 2304 | 7 | all | 5 | 63 | %88 | Medium |
| 63 | **Cargo Capsule** | `level-2874-craft-cargo-capsule.level.json` | 48×48 | 2304 | 8 | all | 5 | 70 | %88 | Medium |
| 64 | **CubeSat** | `level-3626-craft-cubesat.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %88 | Medium |
| 65 | **Rotating Habitat Module** | `level-3629-craft-rotating-habitat-module.level.json` | 48×36 | 1728 | 10 | all | 5 | 59 | %88 | Medium |
| 66 | **Cassini Dish and Short Antennas** | `level-4957-sf4-cassini-dish-antennas.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %88 | Medium |
| 67 | **Escape Pod** | `level-624-craft-escape-pod.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %83 | Medium |
| 68 | **Orbital Hotel** | `level-2875-craft-orbital-hotel.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %83 | Medium |
| 69 | **Mars Helicopter** | `level-625-craft-mars-helicopter.level.json` | 48×36 | 1728 | 8 | all | 5 | 61 | %79 | Medium |
| 70 | **Rocket Booster** | `level-2876-craft-rocket-booster.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %79 | Medium |
| 71 | **Space Plane** | `level-626-craft-space-plane.level.json` | 48×48 | 2304 | 7 | all | 5 | 68 | %75 | Medium |
| 72 | **Lunar Rover** | `level-2877-craft-lunar-rover.level.json` | 48×36 | 1728 | 11 | all | 5 | 75 | %75 | Medium |
| 73 | **Ground Station** | `level-2878-craft-ground-station.level.json` | 48×48 | 2304 | 11 | all | 5 | 67 | %71 | Medium |
| 74 | **Space Elevator** | `level-2879-craft-space-elevator.level.json` | 48×36 | 1728 | 12 | all | 5 | 65 | %71 | Medium |
| 75 | **Space Freighter** | `level-627-craft-cargo-ship.level.json` | 48×48 | 2304 | 10 | all | 5 | 75 | %67 | Medium |
| 76 | **Interplanetary Spherical Landing Balloon Concept** | `level-4945-craft-spherical-landing-balloon.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %67 | Medium |
| 77 | **Ion Drive Probe** | `level-2880-craft-ion-drive-probe.level.json` | 48×36 | 1728 | 12 | all | 5 | 62 | %62 | Hard |
| 78 | **Space Ark** | `level-2881-craft-space-ark.level.json` | 48×48 | 2304 | 12 | all | 5 | 65 | %62 | Hard |
| 79 | **Starfighter** | `level-628-craft-starfighter.level.json` | 48×48 | 2304 | 8 | all | 5 | 71 | %58 | Hard |
| 80 | **Mars Base** | `level-2882-craft-mars-base.level.json` | 48×36 | 1728 | 13 | all | 5 | 68 | %54 | Hard |
| 81 | **Asteroid Miner** | `level-629-craft-asteroid-miner.level.json` | 48×48 | 2304 | 11 | all | 5 | 62 | %50 | Hard |
| 82 | **Comet Lander** | `level-2883-craft-comet-lander.level.json` | 48×36 | 1728 | 12 | all | 5 | 63 | %46 | Hard |
| 83 | **Launch Pad** | `level-630-craft-launch-pad.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %42 | Expert |
| 84 | **Space Dock** | `level-631-craft-space-dock.level.json` | 48×48 | 2304 | 12 | all | 5 | 64 | %38 | Expert |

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
  bir piksel büyük kenar renginde, sonra kendi renginde çiziliyor, böylece tek bir kenarlı el oluyor. Eller
  yüzler gibi sarı; ten renkleri ayrı bölümler (aşağıda). Hayvanlar ve bitkiler de ortak parçalarla çiziliyor: önden hayvan yüzleri,
  yandan (sola bakan) dört ayaklı gövde, kuş, balık, böcek gövdeleri, sivri yaprak, taç yaprak, sarmal. Yiyecek ve
  içecekler de öyle: sap ve yaprak, tabak, kase, buhar, bardak çizgisi, kupa, çatal ve bıçak. Seyahat ve yerler
  için: dağ, ev, pencere sırası, yandan ve önden araba, tekerlek, tren, gövde, bulut, güneş, ay evresi ve saat
  kadranı (24 saat emojisi aynı kadranda yalnız akrep ve yelkovanla ayrılıyor). Aktiviteler için: patlama ışınları,
  parıltı, madalya, top ve dikiş, bilet, bebek; iskambil renkleri yazı tipinden. Nesneler için: tişört, ayakkabı,
  hoparlör ve ses dalgası, nota, telefon, disk, kitap, sayfa, banknot, zarf, posta kutusu, klasör, takvim, grafik,
  kilit, anahtar, ataç, zincir halkası, alev. İnsanlar için: baş (saç biçimi, sakal, ifade), omuzlar ve göğüs,
  kol ve el; tam boy figürler yandan, eklem noktalarıyla (baş, boyun, kalça, dirsek, el, diz, ayak) bir pozdan
  çiziliyor; sağa bakanlar aynadaki hali. Kadın, erkek ve kişi saç biçimi ve giysi rengiyle ayrılıyor; meslekler ve
  masal kişileri şapka, giysi ve elde tutulan şeyle. İnsanlar da sarı; ten renkleri ayrı bölümler (aşağıda). Sembollerin çoğu, emojilerdeki gibi yuvarlak köşeli bir karonun üstünde bir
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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha, `LevelsToBeAdded/`'daki `active-theme-expansion-5/emojis/`
  paketinden: aynı tarzda sahneler (Lamb Muting a Bell, Crab and Sunflower Lighthouse, Finned Sock Inside a Bubble…),
  48×36, hepsi Easy (%100–%96). Eskilerin arasına zorluklarına göre yerleştirildi; eski bölümlerin dosyaları ve kendi
  aralarındaki sıraları değişmedi. Tema artık 1693 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha, `LevelsToBeAdded/`'daki `active-theme-expansion-6/emojis/`
  paketinden: bu kez eşya grupları ve simgeler (Inside-Out Umbrella and Sun, Fragile Parcel with Arrow and Glass, Mirror,
  Bow and Handkerchief in a Bag…), 48×36, hepsi Easy (%100–%96). Eskilerin (ten renkleri de dahil) arasına zorluklarına
  göre yerleştirildi; eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 3348 bölüm.
- **Ten renkleri:** Unicode'un ten tonu verdiği People & Body emojilerinden orta parmak dışında hepsi (329: el hareketleri,
  vücut parçaları, insanlar, jestler, meslekler, masal kişileri, sporcular, çiftler), her biri beş tonda: açık,
  orta-açık, orta, orta-koyu, koyu; 1645 bölüm (`Tools/level-art/draw_emoji_skin_tones.py`; dosyalar `level-6274-…` –
  `level-7918-…`). Sarı emojiler olduğu gibi duruyor.
  - **Adlar ve kimlikler:** **Thumbs Up: Light Skin**, **… Medium-Light Skin**, **… Medium Skin**, **… Medium-Dark
    Skin**, **… Dark Skin**; adında iki nokta olanlarda virgülle (**Kiss: Woman, Man, Dark Skin**). "Emoji" eki yok
    (**Teacher: Light Skin**), çünkü tonuyla başka temadaki adla karışmıyor. Kimlikler `emoji-thumbs-up-t1` (açık) …
    `-t5` (koyu): bölüm kimliği zorluk ekiyle (`-very-easy`) birlikte en çok 64 karakter, ad da en çok 64.
  - **Çizim:** `draw_emojis.py`'nin aynı resimleri; o betik teni artık sarıdan ayrı renklerle boyuyor, bu yüzden baret,
    yıldız, kıvılcım gibi sarılar sarı kalıyor (kendi 1643 resmi piksel piksel aynı çıkıyor). Koyu iki tonda saç siyah.
    Tene fazla yakın düşen başka bir renk (kahverengi şapka, hasır şapka, at, sarı saç) ayrılana kadar açılıyor ya da
    koyulaşıyor. Fabrika işçisinin yüzü maskeyle kapalı olduğundan, tonlu olanlarda çalışan eli de görünüyor.
  - **Olmayanlar:** Unicode'un ton vermedikleri (yüzler, aileler, cin, zombi, trol, kayakçı, eskrimci) ve iki kişinin
    farklı tonda olduğu karışık çiftler. İki kişili resimlerde ikisi aynı tonda.
  - **Tahta:** 595'i 48×48, 1050'si 48×36 (sarı eşiyle aynı).
  - **Zorluk:** Hedefler sarı emojinin ölçülen kazanma oranı ve onun bir, iki basamak altı ile üstü; hangi tonun daha
    kolay olduğu emojiden emojiye değişiyor, bu yüzden beş tonun ortalaması aynı (%70). Her ton kendi seed'iyle kuruldu:
    aynı resmin beş tonu ve sarısı altı ayrı bulmaca. Dikkatli oyuncu hepsini 1×, 2× ve 3× hızda ek slotsuz kazanıyor.
    Eski bölümlerin arasına zorluklarına göre, aynı emojinin tonları yan yana gelmeyecek şekilde dağıtıldı; eski
    bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 3338 bölüm, %100'den %29'a (Person
    Mountain Biking: Dark Skin).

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Flat Masonry Arch with Fanned Voussoirs, Curved Herringbone
  Brick Wall, Segmental Arch and Unequal Upper Piers, Masonry Relieving Arch above a Flat Lintel, Alternating Courses
  of a Corbelled Dome, Exposed Timber Wall Tenon Joint, Corner Squinches to an Octagonal Drum, Window Daylight Shelf
  Section, Split Stair Shared Landing, Stone Baluster Drip Edge Profile), `LevelsToBeAdded/`'daki
  `active-theme-expansion-5/architecture/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Low Arch with Herringbone Brickwork, Turning Stair with Fan
  Treads, Butterfly Roof with an Internal Gutter, Folding Timber Scissor Frame, Muqarnas Under a Porch Niche,
  Semicircular Apse and Two Windows, Three-Hinged Timber Arch, Stone Gargoyle Drain Outlet, Arch Impost Block and
  Stone Jamb, Plaza Slopes and a Linear Drain), `LevelsToBeAdded/`'daki `active-theme-expansion-6/architecture/`
  paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma
  oranları %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 84 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Obelisk** | `level-2275-arch-obelisk.level.json` | 48×48 | 2304 | 6 | all | 5 | 73 | %100 | Easy |
| 2 | **Spire** | `level-2884-arch-spire.level.json` | 48×36 | 1728 | 5 | all | 5 | 68 | %100 | Easy |
| 3 | **Cantilever Staircase** | `level-3647-arch-cantilever-staircase.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %100 | Easy |
| 4 | **Shell Roof** | `level-3653-arch-shell-roof.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %100 | Easy |
| 5 | **Ribbed Dome Crown** | `level-5021-ar4-ribbed-dome-crown.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %100 | Easy |
| 6 | **Window Daylight Shelf Section** | `level-6003-ac5-window-daylight-shelf.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %100 | Easy |
| 7 | **Stone Gargoyle Drain Outlet** | `level-8266-ar6-stone-gargoyle-drain-outlet.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %100 | Easy |
| 8 | **Stone Circle** | `level-2276-arch-stone-circle.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %96 | Easy |
| 9 | **Watchtower** | `level-2885-arch-watchtower.level.json` | 48×36 | 1728 | 7 | all | 5 | 63 | %96 | Easy |
| 10 | **Pendentive Vault** | `level-3646-arch-pendentive-vault.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %96 | Easy |
| 11 | **Flying Buttress** | `level-3648-arch-flying-buttress.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 12 | **Two-Storey Arcade Courtyard** | `level-3649-arch-two-storey-arcaded-courtyard.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 13 | **Conical Tomb Cross-Section** | `level-3650-arch-conical-tomb-cross-section.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 14 | **Square-Plan Portico** | `level-3651-arch-square-plan-portico.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 15 | **Louvered Facade Module** | `level-3655-arch-louvered-facade-module.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %96 | Easy |
| 16 | **Muqarnas Niche** | `level-4996-arch-muqarnas-niche.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 17 | **Sawtooth Beam Roof** | `level-4998-arch-sawtooth-beam-roof.level.json` | 48×36 | 1728 | 8 | all | 5 | 73 | %96 | Easy |
| 18 | **Timber Lattice Truss** | `level-4999-arch-timber-lattice-truss.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 19 | **Perforated Brick Sun Screen** | `level-5000-arch-perforated-brick-screen.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 20 | **Freestanding Spiral Ramp** | `level-5001-arch-freestanding-spiral-ramp.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 21 | **Clerestory Basilica Section** | `level-5002-arch-clerestory-basilica-section.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 22 | **Double-Skin Facade** | `level-5003-arch-double-skin-facade.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 23 | **Inverted Foundation Arch Section** | `level-5004-arch-inverted-foundation-arch.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 24 | **Suspended Tensile Membrane** | `level-5005-arch-suspended-tensile-membrane.level.json` | 48×36 | 1728 | 9 | all | 5 | 60 | %96 | Easy |
| 25 | **Timber Centering for a Pointed Arch** | `level-5006-ar3-pointed-arch-centering.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 26 | **Interlocking Reciprocal Timber Beams** | `level-5007-ar3-reciprocal-timber-beams.level.json` | 48×36 | 1728 | 12 | all | 5 | 64 | %96 | Easy |
| 27 | **Beam Bearing Corbel** | `level-5008-ar3-beam-bearing-corbel.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 28 | **Separated Blocks at a Seismic Joint** | `level-5011-ar3-seismic-joint-blocks.level.json` | 48×36 | 1728 | 13 | all | 5 | 70 | %96 | Easy |
| 29 | **Layered Flexible Base Isolator** | `level-5013-ar3-layered-base-isolator.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 30 | **Radial Arch and Keystone** | `level-5016-ar4-radial-keystone-arch.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 31 | **Alternating Brick and Limestone Courses** | `level-5017-ar4-alternating-brick-limestone.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %96 | Easy |
| 32 | **Diagonal Timber Floor on Joists** | `level-5018-ar4-diagonal-timber-floor.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 33 | **Shadow Joint Between Metal and Stone** | `level-5019-ar4-metal-stone-shadow-joint.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 34 | **Corner Window in a Cantilever** | `level-5020-ar4-cantilever-corner-window.level.json` | 48×36 | 1728 | 10 | all | 5 | 59 | %96 | Easy |
| 35 | **King-Post Roof Truss** | `level-5022-ar4-king-post-roof-truss.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 36 | **Cistern Column Bases Above Water** | `level-5023-ar4-cistern-column-bases.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %96 | Easy |
| 37 | **Concealed Roof Valley Gutter** | `level-5024-ar4-concealed-valley-gutter.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 38 | **Gridshell Corner Force Lines** | `level-5025-ar4-gridshell-corner-forces.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 39 | **Flat Masonry Arch with Fanned Voussoirs** | `level-5996-ac5-flat-masonry-arch-voussoirs.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 40 | **Curved Herringbone Brick Wall** | `level-5997-ac5-curved-herringbone-brick-wall.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 41 | **Segmental Arch and Unequal Upper Piers** | `level-5998-ac5-segmental-arch-unequal-piers.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 42 | **Masonry Relieving Arch above a Flat Lintel** | `level-5999-ac5-relieving-arch-over-flat-lintel.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 43 | **Alternating Courses of a Corbelled Dome** | `level-6000-ac5-corbelled-dome-courses.level.json` | 48×36 | 1728 | 10 | all | 6 | 61 | %96 | Easy |
| 44 | **Exposed Timber Wall Tenon Joint** | `level-6001-ac5-open-timber-wall-tenon.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 45 | **Corner Squinches to an Octagonal Drum** | `level-6002-ac5-octagonal-dome-squinches.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 46 | **Split Stair Shared Landing** | `level-6004-ac5-split-stair-common-landing.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 47 | **Stone Baluster Drip Edge Profile** | `level-6005-ac5-stone-baluster-drip-profile.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 48 | **Low Arch with Herringbone Brickwork** | `level-8259-ar6-herringbone-brick-spandrel.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 49 | **Turning Stair with Fan Treads** | `level-8260-ar6-turning-fan-stair-treads.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 50 | **Butterfly Roof with an Internal Gutter** | `level-8261-ar6-butterfly-roof-central-gutter.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 51 | **Folding Timber Scissor Frame** | `level-8262-ar6-scissor-frame-pavilion.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 52 | **Muqarnas Under a Porch Niche** | `level-8263-ar6-muqarnas-porch-niche.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 53 | **Semicircular Apse and Two Windows** | `level-8264-ar6-semicircular-apse-two-windows.level.json` | 48×36 | 1728 | 9 | all | 5 | 60 | %96 | Easy |
| 54 | **Three-Hinged Timber Arch** | `level-8265-ar6-three-hinged-timber-arch.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 55 | **Arch Impost Block and Stone Jamb** | `level-8267-ar6-stone-arch-impost-and-jamb.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %96 | Easy |
| 56 | **Plaza Slopes and a Linear Drain** | `level-8268-ar6-plaza-four-slopes-linear-drain.level.json` | 48×36 | 1728 | 11 | all | 5 | 59 | %96 | Easy |
| 57 | **Colonnade** | `level-2886-arch-colonnade.level.json` | 48×48 | 2304 | 5 | all | 5 | 66 | %92 | Easy |
| 58 | **Rotunda** | `level-2887-arch-rotunda.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %92 | Easy |
| 59 | **Fluted Column Order** | `level-3652-arch-fluted-column-order.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %92 | Easy |
| 60 | **Groin Vault** | `level-4997-arch-groin-vault.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %92 | Easy |
| 61 | **Two-Story Courtyard Light Well** | `level-5009-ar3-courtyard-light-well.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %92 | Easy |
| 62 | **Zigzag Folded Concrete Plate Roof** | `level-5010-ar3-folded-concrete-plate-roof.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %92 | Easy |
| 63 | **Colored Rammed-Earth Wall Layers** | `level-5014-ar3-rammed-earth-layers.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %92 | Easy |
| 64 | **Overlapping Canopy Roof Tiles** | `level-5015-ar3-overlapping-roof-tile-section.level.json` | 48×36 | 1728 | 12 | all | 6 | 74 | %92 | Easy |
| 65 | **Step Pyramid** | `level-2277-arch-step-pyramid.level.json` | 48×48 | 2304 | 6 | all | 5 | 65 | %88 | Medium |
| 66 | **Minaret** | `level-2888-arch-minaret.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %88 | Medium |
| 67 | **Freestanding Hyperbolic Paraboloid Roof** | `level-5012-ar3-hyperbolic-paraboloid-roof.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %88 | Medium |
| 68 | **Triumphal Arch** | `level-2278-arch-triumphal-arch.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %83 | Medium |
| 69 | **Stone Bridge** | `level-2889-arch-stone-bridge.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %83 | Medium |
| 70 | **Aqueduct** | `level-2279-arch-aqueduct.level.json` | 48×48 | 2304 | 5 | all | 5 | 61 | %79 | Medium |
| 71 | **Coffered Ceiling** | `level-3654-arch-coffered-ceiling.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %79 | Medium |
| 72 | **Stilt House** | `level-2890-arch-stilt-house.level.json` | 48×48 | 2304 | 10 | all | 5 | 73 | %75 | Medium |
| 73 | **Drawbridge** | `level-2891-arch-drawbridge.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %75 | Medium |
| 74 | **Greek Temple** | `level-2280-arch-greek-temple.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %71 | Medium |
| 75 | **Castle Keep** | `level-2892-arch-castle-keep.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %71 | Medium |
| 76 | **Bell Tower** | `level-2281-arch-bell-tower.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %67 | Medium |
| 77 | **Ziggurat** | `level-2282-arch-ziggurat.level.json` | 48×48 | 2304 | 7 | all | 5 | 70 | %62 | Hard |
| 78 | **Cave Dwelling** | `level-2893-arch-cave-dwelling.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %58 | Hard |
| 79 | **Forum Ruins** | `level-2894-arch-forum-ruins.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %58 | Hard |
| 80 | **Onion Domes** | `level-2283-arch-onion-domes.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %54 | Hard |
| 81 | **Gothic Cathedral** | `level-2284-arch-gothic-cathedral.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %50 | Hard |
| 82 | **Glass Dome** | `level-2895-arch-glass-dome.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %46 | Hard |
| 83 | **Geodesic Dome** | `level-2285-arch-geodesic-dome.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %42 | Expert |
| 84 | **Amphitheater** | `level-2286-arch-amphitheater.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %38 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Wooden Magnetic Ball Maze, Squeeze Dinosaur with Inflating
  Cheeks, Bead Snake around a Post, Stacked Wooden Star Plates, Wind-Up Bee with Two Wooden Jaws, Jointed Rod Dancing
  Puppet, Rolling Paper Flower with Three Wheels, Pocket Toy with Sliding Pattern Discs, Rolling Wood Caterpillar and
  Bell, Striped Table Game with a Paper Bird), `LevelsToBeAdded/`'daki `active-theme-expansion-5/toys/` paketinden;
  dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları
  %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Bath Toy with Waterwheel and Three Gears, Children’s Weaving
  Frame and Loose Strips, Wooden Balance Toy on Two Rings, Toy Dragon Eggs in Sun and Shade, Toy Camera and Pressable
  Ring, Push Frog and Arm-Lifting Cam, Clear Spiral Tunnel and Large Marble, Spinning Snow Chamber Toy, Spring Ball
  and Upper Ring, Toy Stage and Three Shadow Discs), `LevelsToBeAdded/`'daki `active-theme-expansion-6/toys/`
  paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma
  oranları %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 84 bölüm.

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
| 9 | **Squeeze Dinosaur with Inflating Cheeks** | `level-6007-ty5-squeeze-dinosaur-cheeks.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %100 | Easy |
| 10 | **Bead Snake around a Post** | `level-6008-ty5-bead-snake-around-post.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %100 | Easy |
| 11 | **Stacked Wooden Star Plates** | `level-6009-ty5-wooden-stacked-stars.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %100 | Easy |
| 12 | **Striped Table Game with a Paper Bird** | `level-6015-ty5-striped-paper-bird-racket-game.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %100 | Easy |
| 13 | **Push Frog and Arm-Lifting Cam** | `level-8274-ty6-push-frog-arm-cam.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %100 | Easy |
| 14 | **Spinning Top** | `level-2289-toy-spinning-top.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %96 | Easy |
| 15 | **Toy Duck** | `level-2290-toy-toy-duck.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %96 | Easy |
| 16 | **Balance Tower** | `level-3656-toy-balance-tower.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 17 | **Marble Run** | `level-3658-toy-marble-run.level.json` | 48×36 | 1728 | 13 | all | 5 | 70 | %96 | Easy |
| 18 | **Magnetic Drawing Board** | `level-3659-toy-magnetic-drawing-board.level.json` | 48×36 | 1728 | 13 | all | 5 | 68 | %96 | Easy |
| 19 | **Wooden Train Bridge** | `level-3660-toy-wooden-train-bridge.level.json` | 48×36 | 1728 | 12 | all | 5 | 62 | %96 | Easy |
| 20 | **Wooden Gliding Game** | `level-3661-toy-wooden-gliding-game.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 21 | **Rope Step Toy** | `level-3662-toy-rope-step-toy.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 22 | **Overhead Ring Toss** | `level-3663-toy-overhead-ring-toss.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 23 | **Funhouse Mirror Robot Toy** | `level-3664-toy-funhouse-mirror-robot.level.json` | 48×36 | 1728 | 12 | all | 5 | 62 | %96 | Easy |
| 24 | **Cardboard Puppet Theatre** | `level-3665-toy-cardboard-puppet-theatre.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 25 | **Sticky Stretch Hand** | `level-5026-toy-sticky-stretch-hand.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %96 | Easy |
| 26 | **Opening Clothespin Puppet** | `level-5027-toy-clothespin-puppet.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 27 | **Hula Hoop** | `level-5028-toy-hula-hoop.level.json` | 48×36 | 1728 | 13 | all | 5 | 68 | %96 | Easy |
| 28 | **Cloth Button Finger Puppets** | `level-5029-toy-button-finger-puppets.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 29 | **Water Ring Toss Toy** | `level-5030-toy-water-ring-toss.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 30 | **Yo-Yo String Pattern** | `level-5031-toy-yo-yo-string-pattern.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 31 | **Mini Sandbox Digger Toy** | `level-5032-toy-mini-sandbox-digger.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 32 | **Hopscotch Marker and Cloth Bag** | `level-5033-toy-hopscotch-marker-and-bag.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 33 | **Folding Caterpillar Ball Toy** | `level-5034-toy-folding-caterpillar-ball.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 34 | **Foot-Pumped Foam Rocket Toy** | `level-5036-to3-foam-rocket-foot-pump.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 35 | **Balanced Hanging Bird Figure** | `level-5038-to3-balanced-hanging-bird.level.json` | 48×36 | 1728 | 12 | all | 5 | 74 | %96 | Easy |
| 36 | **Rubber-Driven Helicopter Disc Toy** | `level-5039-to3-rubber-helicopter-disc.level.json` | 48×36 | 1728 | 11 | all | 5 | 63 | %96 | Easy |
| 37 | **Interlocking Gear Drawing Toy** | `level-5040-to3-gear-drawing-toy.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 38 | **Air-Blown Table Football** | `level-5042-to3-air-blown-table-football.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 39 | **Wind-Up Spider Toy** | `level-5043-to3-wind-up-spider-toy.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 40 | **Ball-Sorting Ramp Toy Truck** | `level-5044-to3-ball-sorting-toy-truck.level.json` | 48×36 | 1728 | 13 | all | 5 | 76 | %96 | Easy |
| 41 | **Wooden Sound Activity Board** | `level-5045-to3-wooden-sound-activity-board.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %96 | Easy |
| 42 | **Pull-String Crab Claw Toy** | `level-5048-to4-pull-string-crab-claw.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 43 | **Spinning Balance Fork with Balls** | `level-5051-to4-rotating-balance-fork.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 44 | **Opening Water Wheel Toy** | `level-5052-to4-opening-water-wheel-toy.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 45 | **Magnetic Hourglass Grain Pile** | `level-5054-to4-magnetic-grain-hourglass.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 46 | **Cloth Book with Fruit Pockets** | `level-5055-to4-cloth-book-fruit-pockets.level.json` | 48×36 | 1728 | 13 | all | 5 | 67 | %96 | Easy |
| 47 | **Wooden Magnetic Ball Maze** | `level-6006-ty5-magnetic-wood-ball-maze.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 48 | **Wind-Up Bee with Two Wooden Jaws** | `level-6010-ty5-windup-bee-wooden-clamp.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 49 | **Jointed Rod Dancing Puppet** | `level-6011-ty5-jointed-rod-dancing-puppet.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 50 | **Rolling Paper Flower with Three Wheels** | `level-6012-ty5-rolling-paper-flower.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 51 | **Pocket Toy with Sliding Pattern Discs** | `level-6013-ty5-sliding-pocket-color-discs.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 52 | **Rolling Wood Caterpillar and Bell** | `level-6014-ty5-rolling-caterpillar-bell.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 53 | **Bath Toy with Waterwheel and Three Gears** | `level-8269-ty6-bath-waterwheel-three-gears.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 54 | **Children’s Weaving Frame and Loose Strips** | `level-8270-ty6-childrens-weaving-frame.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %96 | Easy |
| 55 | **Wooden Balance Toy on Two Rings** | `level-8271-ty6-tilted-wood-balance-two-rings.level.json` | 48×36 | 1728 | 8 | all | 5 | 61 | %96 | Easy |
| 56 | **Toy Dragon Eggs in Sun and Shade** | `level-8272-ty6-sun-reactive-dragon-eggs.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 57 | **Toy Camera and Pressable Ring** | `level-8273-ty6-toy-camera-pressable-ring.level.json` | 48×36 | 1728 | 13 | all | 5 | 68 | %96 | Easy |
| 58 | **Clear Spiral Tunnel and Large Marble** | `level-8275-ty6-spiral-tunnel-large-marble.level.json` | 48×36 | 1728 | 10 | all | 5 | 59 | %96 | Easy |
| 59 | **Spinning Snow Chamber Toy** | `level-8276-ty6-toy-weather-snow-chamber.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %96 | Easy |
| 60 | **Spring Ball and Upper Ring** | `level-8277-ty6-spring-balance-ball-upper-ring.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 61 | **Toy Stage and Three Shadow Discs** | `level-8278-ty6-shadow-puppet-disc-stage.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %96 | Easy |
| 62 | **Toy Drum** | `level-2291-toy-toy-drum.level.json` | 48×36 | 1728 | 7 | all | 5 | 67 | %92 | Easy |
| 63 | **Toy Train** | `level-2292-toy-toy-train.level.json` | 48×48 | 2304 | 10 | all | 5 | 67 | %92 | Easy |
| 64 | **Spring Echo Toy Microphone** | `level-5037-to3-spring-echo-microphone.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %92 | Easy |
| 65 | **Two-Arrow Pattern Wheel** | `level-5046-to4-two-arrow-pattern-wheel.level.json` | 48×36 | 1728 | 13 | all | 5 | 70 | %92 | Easy |
| 66 | **Toy Sailboat** | `level-2293-toy-toy-sailboat.level.json` | 48×48 | 2304 | 8 | all | 5 | 65 | %88 | Medium |
| 67 | **Rocking Horse** | `level-2294-toy-rocking-horse.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %88 | Medium |
| 68 | **Rag Doll** | `level-2295-toy-rag-doll.level.json` | 48×48 | 2304 | 8 | all | 5 | 63 | %83 | Medium |
| 69 | **Jack-in-the-Box** | `level-2296-toy-jack-in-the-box.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %83 | Medium |
| 70 | **Marbles** | `level-2297-toy-marbles.level.json` | 48×48 | 2304 | 9 | bottom | 5 | 69 | %79 | Medium |
| 71 | **Pull-Along Dog** | `level-2298-toy-pull-along-dog.level.json` | 48×48 | 2304 | 7 | all | 5 | 68 | %75 | Medium |
| 72 | **Stacking Rings** | `level-2299-toy-stacking-rings.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %75 | Medium |
| 73 | **Magnifying Color Disc Toy** | `level-5035-toy-magnifying-color-disc.level.json` | 48×36 | 1728 | 13 | all | 5 | 73 | %75 | Medium |
| 74 | **Wind-Up Mouse** | `level-2300-toy-wind-up-mouse.level.json` | 48×48 | 2304 | 7 | all | 5 | 62 | %71 | Medium |
| 75 | **Kaleidoscope** | `level-2301-toy-kaleidoscope.level.json` | 48×48 | 2304 | 9 | all | 5 | 74 | %71 | Medium |
| 76 | **Toy Soldier** | `level-2302-toy-toy-soldier.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %67 | Medium |
| 77 | **Bouncy Ball** | `level-2303-toy-bouncy-ball.level.json` | 48×48 | 2304 | 8 | all | 5 | 64 | %58 | Hard |
| 78 | **Shape Sorter** | `level-2304-toy-shape-sorter.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %58 | Hard |
| 79 | **Toy Xylophone** | `level-2305-toy-toy-xylophone.level.json` | 48×36 | 1728 | 14 | all | 5 | 74 | %54 | Hard |
| 80 | **Plush Bunny** | `level-2306-toy-plush-bunny.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %50 | Hard |
| 81 | **Dollhouse** | `level-2307-toy-dollhouse.level.json` | 48×48 | 2304 | 10 | all | 5 | 71 | %50 | Hard |
| 82 | **Pinwheel** | `level-2308-toy-pinwheel.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 72 | %46 | Hard |
| 83 | **Puzzle Cube** | `level-2309-toy-puzzle-cube.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %42 | Expert |
| 84 | **Sand Bucket** | `level-2310-toy-sand-bucket.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %33 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Rail Depot Telephone and Call Crank, Red Glass On-Air News
  Panel, Silent Dance Rehearsal with Light Marks, Colored Cycling Lap Cards, Hotel Drop-Shutter Signal Row, Playground
  Speaking Tube, Seat Caption Display in a Cinema, Rural Mailbox with Raised Red Flag, Hand-Rolled Bus Destination
  Blind, Accessible Voice and Light Call Buttons), `LevelsToBeAdded/`'daki `active-theme-expansion-5/communication/`
  paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma
  oranları %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Coastal Signal Flags in Two Directions, Postal Money Order and
  Tear-Off Edge, Hand Signal Seen from a Crane Cab, Video Call and Muted Speaker Box, Four-State Call Tower, Waveform
  and Aligned Transcript, Bike Courier and Document Satchel, Telephone Panel with Two Connected Jacks, Noticeboard
  Photo and Caption Clips, Open Palm Greeting and Motion Marks), `LevelsToBeAdded/`'daki
  `active-theme-expansion-6/communication/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%88); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 84 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Tin Can Phone** | `level-2311-comm-tin-can-phone.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %100 | Easy |
| 2 | **Underwater Signal Buoy** | `level-3669-comm-underwater-signal-buoy.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %100 | Easy |
| 3 | **Pull-Cord Desk Chime** | `level-5074-cm3-pull-cord-chime.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %100 | Easy |
| 4 | **Two-Texture Cane Route in a Park** | `level-5081-cm4-two-texture-cane-route.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %100 | Easy |
| 5 | **Silent Dance Rehearsal with Light Marks** | `level-6018-cm5-silent-dance-tempo-floor.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %100 | Easy |
| 6 | **Rural Mailbox with Raised Red Flag** | `level-6023-cm5-raised-rural-mail-flag.level.json` | 48×36 | 1728 | 11 | all | 5 | 76 | %100 | Easy |
| 7 | **Coastal Signal Flags in Two Directions** | `level-8279-cm6-coastal-signal-flags-two-directions.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %100 | Easy |
| 8 | **Open Palm Greeting and Motion Marks** | `level-8288-cm6-open-palm-greeting-motion.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %100 | Easy |
| 9 | **Smoke Signal** | `level-2312-comm-smoke-signal.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %96 | Easy |
| 10 | **Headset** | `level-2313-comm-headset.level.json` | 48×48 | 2304 | 5 | all | 5 | 63 | %96 | Easy |
| 11 | **Morse Light Board** | `level-3666-comm-morse-light-board.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 12 | **Pneumatic Mail Tube** | `level-3667-comm-pneumatic-mail-tube.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %96 | Easy |
| 13 | **Semaphore Signal Tower** | `level-3670-comm-semaphore-signal-tower.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 14 | **Relay Station** | `level-3671-comm-relay-station.level.json` | 48×36 | 1728 | 12 | all | 5 | 59 | %96 | Easy |
| 15 | **Electronic Message Board** | `level-3672-comm-electronic-message-board.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 16 | **Satellite Earth Station** | `level-3673-comm-satellite-earth-station.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 17 | **Theatre Headset Line** | `level-3674-comm-theatre-headset-line.level.json` | 48×36 | 1728 | 9 | all | 5 | 60 | %96 | Easy |
| 18 | **Fiber Light Signal Map** | `level-3675-comm-fiber-light-signal-map.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %96 | Easy |
| 19 | **Carbon Microphone Section** | `level-5056-comm-carbon-microphone-section.level.json` | 48×36 | 1728 | 11 | all | 5 | 75 | %96 | Easy |
| 20 | **Magneto Wall Telephone** | `level-5057-comm-magneto-wall-phone.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 21 | **Lighthouse Flash Pattern** | `level-5059-comm-lighthouse-flash-pattern.level.json` | 48×36 | 1728 | 11 | all | 5 | 59 | %96 | Easy |
| 22 | **Punched Telegraph Tape** | `level-5060-comm-punched-telegraph-tape.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %96 | Easy |
| 23 | **Conference Speaker Station** | `level-5061-comm-conference-speaker-station.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 24 | **Portable Live Caption Display** | `level-5063-comm-portable-live-caption-display.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 25 | **Transit Stop Announcement Speaker** | `level-5064-comm-transit-stop-announcement-speaker.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 26 | **Rising-Arm Railway Semaphore** | `level-5066-cm3-rising-rail-semaphore.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 27 | **Bridge Speaking Tube** | `level-5068-cm3-bridge-speaking-tube.level.json` | 48×36 | 1728 | 9 | all | 5 | 59 | %96 | Easy |
| 28 | **Call-Code Desk Printer** | `level-5069-cm3-printed-call-code.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 29 | **Foldable Rescue Ground Marker** | `level-5070-cm3-foldable-rescue-ground-marker.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 30 | **Stadium Horn Megaphone** | `level-5072-cm3-stadium-megaphone.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 31 | **Folding Lifeguard Colour Board** | `level-5073-cm3-lifeguard-folding-board.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 32 | **Parabolic Whisper Dishes at a Bench** | `level-5076-cm4-whispering-benches-dishes.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 33 | **Removable Bus Stop Change Card** | `level-5078-cm4-removable-bus-stop-card.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %96 | Easy |
| 34 | **Interpreter Receiver Language Dial** | `level-5079-cm4-interpretation-receiver-dial.level.json` | 48×36 | 1728 | 11 | all | 5 | 63 | %96 | Easy |
| 35 | **Analog Call Center Note Drum** | `level-5080-cm4-analog-note-drum.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %96 | Easy |
| 36 | **Underwater Hand Signal Card** | `level-5082-cm4-underwater-hand-signal-card.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %96 | Easy |
| 37 | **Exhibit Induction Loop Section** | `level-5083-cm4-exhibit-induction-loop.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 38 | **Tactile and Written Park Map** | `level-5084-cm4-tactile-and-written-park-map.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 39 | **Handheld Dictation Unit** | `level-5085-cm4-handheld-dictation-unit.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 40 | **Rail Depot Telephone and Call Crank** | `level-6016-cm5-rail-depot-crank-phone.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %96 | Easy |
| 41 | **Red Glass On-Air News Panel** | `level-6017-cm5-red-on-air-news-panel.level.json` | 48×36 | 1728 | 8 | all | 5 | 59 | %96 | Easy |
| 42 | **Colored Cycling Lap Cards** | `level-6019-cm5-cycling-lap-color-cards.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 43 | **Hotel Drop-Shutter Signal Row** | `level-6020-cm5-hotel-drop-shutter-indicator.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 44 | **Playground Speaking Tube** | `level-6021-cm5-playground-speaking-tube.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 45 | **Seat Caption Display in a Cinema** | `level-6022-cm5-cinema-seat-caption-display.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 46 | **Hand-Rolled Bus Destination Blind** | `level-6024-cm5-roller-bus-destination-blind.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %96 | Easy |
| 47 | **Accessible Voice and Light Call Buttons** | `level-6025-cm5-accessible-two-call-buttons.level.json` | 48×36 | 1728 | 10 | all | 5 | 58 | %96 | Easy |
| 48 | **Hand Signal Seen from a Crane Cab** | `level-8281-cm6-crane-cabin-hand-signal.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %96 | Easy |
| 49 | **Four-State Call Tower** | `level-8283-cm6-four-segment-call-tower.level.json` | 48×36 | 1728 | 11 | all | 5 | 62 | %96 | Easy |
| 50 | **Bike Courier and Document Satchel** | `level-8285-cm6-bike-courier-document-bag.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 51 | **Telephone Panel with Two Connected Jacks** | `level-8286-cm6-phone-patch-panel-jacks.level.json` | 48×36 | 1728 | 9 | all | 5 | 59 | %96 | Easy |
| 52 | **Noticeboard Photo and Caption Clips** | `level-8287-cm6-noticeboard-photo-and-caption-clips.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %96 | Easy |
| 53 | **Walkie-Talkie** | `level-2314-comm-walkie-talkie.level.json` | 48×48 | 2304 | 7 | all | 5 | 70 | %92 | Easy |
| 54 | **Tactile Braille Direction Strip** | `level-5067-cm3-braille-direction-strip.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %92 | Easy |
| 55 | **Vibrating Stage Rhythm Wristband** | `level-5071-cm3-vibrating-rhythm-band.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %92 | Easy |
| 56 | **Picture Choice Wheel** | `level-5075-cm3-picture-choice-wheel.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %92 | Easy |
| 57 | **Video Call and Muted Speaker Box** | `level-8282-cm6-video-call-speaker-and-muted-box.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %92 | Easy |
| 58 | **Signal Lamp** | `level-2315-comm-signal-lamp.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %88 | Medium |
| 59 | **Payphone** | `level-2316-comm-payphone.level.json` | 48×48 | 2304 | 6 | all | 5 | 59 | %88 | Medium |
| 60 | **Sign Language Video Call Screen** | `level-5062-comm-sign-language-video-screen.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %88 | Medium |
| 61 | **Bilingual Queue Number Display** | `level-5077-cm4-bilingual-queue-display.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %88 | Medium |
| 62 | **Postal Money Order and Tear-Off Edge** | `level-8280-cm6-postal-money-order-perforations.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %88 | Medium |
| 63 | **Waveform and Aligned Transcript** | `level-8284-cm6-waveform-and-transcript-alignment.level.json` | 48×36 | 1728 | 7 | all | 6 | 69 | %88 | Medium |
| 64 | **Telegraph Key** | `level-2317-comm-telegraph-key.level.json` | 48×48 | 2304 | 7 | all | 5 | 66 | %83 | Medium |
| 65 | **Satellite Dish** | `level-2318-comm-satellite-dish.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %83 | Medium |
| 66 | **Radio Tower** | `level-2319-comm-radio-tower.level.json` | 48×48 | 2304 | 7 | all | 5 | 76 | %79 | Medium |
| 67 | **Talking Drum** | `level-2320-comm-talking-drum.level.json` | 48×48 | 2304 | 6 | all | 5 | 73 | %79 | Medium |
| 68 | **Wi-Fi Router** | `level-2321-comm-wi-fi-router.level.json` | 48×48 | 2304 | 8 | all | 5 | 76 | %75 | Medium |
| 69 | **Message in a Bottle** | `level-2322-comm-message-in-a-bottle.level.json` | 48×48 | 2304 | 7 | sides | 5 | 69 | %75 | Medium |
| 70 | **Accessible Communication Tablet** | `level-5058-comm-accessible-communication-tablet.level.json` | 48×36 | 1728 | 13 | all | 5 | 70 | %75 | Medium |
| 71 | **Cordless Phone** | `level-2323-comm-cordless-phone.level.json` | 48×36 | 1728 | 8 | all | 5 | 59 | %71 | Medium |
| 72 | **Stage Cue Light Panel** | `level-5065-comm-stage-cue-light-panel.level.json` | 48×36 | 1728 | 13 | all | 5 | 64 | %71 | Medium |
| 73 | **Flip Phone** | `level-2324-comm-flip-phone.level.json` | 48×48 | 2304 | 8 | all | 5 | 71 | %67 | Medium |
| 74 | **Answering Machine** | `level-2325-comm-answering-machine.level.json` | 48×48 | 2304 | 8 | all | 5 | 68 | %62 | Hard |
| 75 | **Webcam** | `level-2326-comm-webcam.level.json` | 48×48 | 2304 | 9 | all | 5 | 74 | %58 | Hard |
| 76 | **Ham Radio** | `level-2327-comm-ham-radio.level.json` | 48×48 | 2304 | 8 | all | 5 | 67 | %58 | Hard |
| 77 | **Carrier Pigeon** | `level-2328-comm-carrier-pigeon.level.json` | 48×48 | 2304 | 9 | all | 5 | 72 | %54 | Hard |
| 78 | **Smartwatch** | `level-2329-comm-smartwatch.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %50 | Hard |
| 79 | **Signal Flags** | `level-2330-comm-signal-flags.level.json` | 48×48 | 2304 | 9 | all | 5 | 66 | %50 | Hard |
| 80 | **Switchboard** | `level-2331-comm-switchboard.level.json` | 48×48 | 2304 | 9 | all | 5 | 74 | %46 | Hard |
| 81 | **Baby Monitor** | `level-2332-comm-baby-monitor.level.json` | 48×48 | 2304 | 11 | all | 5 | 66 | %42 | Expert |
| 82 | **Intercom** | `level-2333-comm-intercom.level.json` | 48×48 | 2304 | 12 | all | 5 | 68 | %38 | Expert |
| 83 | **Smartphone** | `level-2334-comm-smartphone.level.json` | 48×48 | 2304 | 13 | all | 5 | 66 | %33 | Expert |
| 84 | **Digital Call Panel** | `level-3668-comm-digital-call-panel.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %29 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Magneto-Optical Disk in a Clear Case, CPU Temperature
  Dashboard, Two NVMe Module Edge Lengths, Mini PC under a Sliding Desk, Pen Display Stand Ratchet, Touch Display
  Shortcut Arc, Proof and Print Color Matching, Six-Key Controller with Scroll Ring, Under-Desk U Cable Channel,
  Double-Shot Keycap Cutaway), `LevelsToBeAdded/`'daki `active-theme-expansion-5/computers/` paketinden; dosyaları
  raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%92);
  eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (RAM Riser with Four Modules, Mini Computer and Sliding Mesh
  Filter, Keyboard Matrix Row and Column, Zoomed Pointer and Three Corner Pixels, Window Focus Route Map, Monitor Dock
  with Angled Plugs, Page Layout and Shared Alignment Guides, Three Process Context-Switch Timeline, Optical Encoder
  and Two Reflections, Memory Pages in Three States), `LevelsToBeAdded/`'daki `active-theme-expansion-6/computers/`
  paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma
  oranları %100–%88); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 84 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Punch Card** | `level-2335-pc-punch-card.level.json` | 48×48 | 2304 | 5 | all | 5 | 69 | %100 | Easy |
| 2 | **Flat Flex Data Cable** | `level-3677-pc-flat-flex-data-cable.level.json` | 48×36 | 1728 | 8 | all | 5 | 73 | %100 | Easy |
| 3 | **Shortcut Key Panel** | `level-3682-pc-shortcut-key-panel.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %100 | Easy |
| 4 | **Mini Computer Cluster** | `level-3685-pc-mini-computer-cluster.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %100 | Easy |
| 5 | **Block-Cursor Terminal** | `level-5097-cp3-block-cursor-terminal.level.json` | 48×36 | 1728 | 9 | all | 5 | 61 | %100 | Easy |
| 6 | **Rotary Encoder Waveform Display** | `level-5111-cp4-encoder-waveform-display.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %100 | Easy |
| 7 | **Keyboard on Cork Underlay** | `level-5112-cp4-keyboard-cork-underlay.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %100 | Easy |
| 8 | **Pen Display Stand Ratchet** | `level-6030-cp5-pen-display-stand-ratchet.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %100 | Easy |
| 9 | **RAM Riser with Four Modules** | `level-8289-cp6-ram-riser-four-modules.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %100 | Easy |
| 10 | **USB Stick** | `level-2336-pc-usb-stick.level.json` | 48×48 | 2304 | 8 | all | 5 | 73 | %96 | Easy |
| 11 | **Solid State Drive** | `level-2337-pc-solid-state-drive.level.json` | 48×48 | 2304 | 7 | all | 5 | 65 | %96 | Easy |
| 12 | **Optical Disc Drive** | `level-3676-pc-optical-disc-drive.level.json` | 48×36 | 1728 | 11 | all | 5 | 63 | %96 | Easy |
| 13 | **Laptop Hinge Cross-Section** | `level-3678-pc-laptop-hinge-section.level.json` | 48×36 | 1728 | 13 | all | 5 | 77 | %96 | Easy |
| 14 | **Graphics Card Fan Array** | `level-3680-pc-graphics-card-fan-array.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 15 | **Liquid Cooling Loop** | `level-3681-pc-liquid-cooling-loop.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 16 | **Uninterruptible Power Unit** | `level-3684-pc-uninterruptible-power-unit.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 17 | **Modular Docking Station** | `level-5086-pc-modular-docking-station.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 18 | **Rotating-Hinge E-Ink Notepad** | `level-5087-pc-rotating-eink-notepad.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 19 | **Expansion Card Slots and Computer Case** | `level-5088-pc-expansion-slots-and-case.level.json` | 48×36 | 1728 | 14 | all | 5 | 67 | %96 | Easy |
| 20 | **Portrait Monitor Stand** | `level-5089-pc-portrait-monitor-stand.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 21 | **Stylus Charging Dock** | `level-5091-pc-stylus-charging-dock.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 22 | **Sliding Data Center Drive Tray** | `level-5092-pc-sliding-data-center-drive-tray.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %96 | Easy |
| 23 | **Numbered Cable Patch Panel** | `level-5093-pc-numbered-cable-patch-panel.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 24 | **Modular CPU Cooling Tower** | `level-5094-pc-modular-cpu-cooling-tower.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %96 | Easy |
| 25 | **Processor Vapor Chamber Layers** | `level-5096-cp3-processor-vapor-chamber.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 26 | **Optical Mouse Sensor Cutaway** | `level-5098-cp3-optical-mouse-section.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 27 | **Haptic Surface Pressure Zones** | `level-5099-cp3-haptic-pressure-zones.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %96 | Easy |
| 28 | **Curved Screen Audio Controls** | `level-5100-cp3-curved-audio-display.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 29 | **Trackball with Two Large Buttons** | `level-5101-cp3-dual-button-trackball.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 30 | **Dot Matrix Printer Ribbon Path** | `level-5102-cp3-dot-matrix-ribbon-path.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 31 | **Rotating Digitizer Dial** | `level-5103-cp3-rotating-digitizer-dial.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %96 | Easy |
| 32 | **Rugged Solar Field Terminal** | `level-5105-cp3-rugged-solar-field-terminal.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 33 | **Side-Hinged Webcam Slider** | `level-5106-cp4-side-hinged-webcam-slider.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 34 | **Film Negative Rail Scanner** | `level-5108-cp4-film-negative-rail-scanner.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 35 | **Thermal Transfer Label Printer Head** | `level-5109-cp4-thermal-transfer-label-head.level.json` | 48×36 | 1728 | 6 | all | 5 | 61 | %96 | Easy |
| 36 | **Single-Switch Screen Keyboard** | `level-5110-cp4-single-switch-screen-keyboard.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %96 | Easy |
| 37 | **Dual Keyboard Light Channels** | `level-5113-cp4-dual-keyboard-light-channels.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 38 | **Paired Color Calibration Cards** | `level-5115-cp4-paired-color-calibration-cards.level.json` | 48×36 | 1728 | 13 | all | 5 | 70 | %96 | Easy |
| 39 | **Magneto-Optical Disk in a Clear Case** | `level-6026-cp5-magneto-optical-disk-case.level.json` | 48×36 | 1728 | 12 | all | 5 | 63 | %96 | Easy |
| 40 | **CPU Temperature Dashboard** | `level-6027-cp5-cpu-thermal-dashboard.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 41 | **Two NVMe Module Edge Lengths** | `level-6028-cp5-nvme-two-edge-lengths.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %96 | Easy |
| 42 | **Touch Display Shortcut Arc** | `level-6031-cp5-touch-shortcut-arc.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 43 | **Proof and Print Color Matching** | `level-6032-cp5-proof-print-color-columns.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 44 | **Six-Key Controller with Scroll Ring** | `level-6033-cp5-six-key-ring-presentation-pad.level.json` | 48×36 | 1728 | 13 | all | 5 | 68 | %96 | Easy |
| 45 | **Double-Shot Keycap Cutaway** | `level-6035-cp5-double-shot-keycap-cutaway.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %96 | Easy |
| 46 | **Mini Computer and Sliding Mesh Filter** | `level-8290-cp6-mini-computer-sliding-filter.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %96 | Easy |
| 47 | **Keyboard Matrix Row and Column** | `level-8291-cp6-matrix-keyboard-row-column.level.json` | 48×36 | 1728 | 7 | all | 5 | 63 | %96 | Easy |
| 48 | **Zoomed Pointer and Three Corner Pixels** | `level-8292-cp6-zoomed-cursor-three-pixels.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %96 | Easy |
| 49 | **Window Focus Route Map** | `level-8293-cp6-window-focus-route-map.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 50 | **Page Layout and Shared Alignment Guides** | `level-8295-cp6-offline-layout-two-text-boxes.level.json` | 48×36 | 1728 | 9 | all | 5 | 59 | %96 | Easy |
| 51 | **Three Process Context-Switch Timeline** | `level-8296-cp6-three-process-context-switch-timeline.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 52 | **Optical Encoder and Two Reflections** | `level-8297-cp6-rotating-optical-encoder-ring.level.json` | 48×36 | 1728 | 9 | all | 5 | 61 | %96 | Easy |
| 53 | **RAM Stick** | `level-2338-pc-ram-stick.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %92 | Easy |
| 54 | **Magnetic Tape Drive** | `level-3679-pc-magnetic-tape-drive.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %92 | Easy |
| 55 | **Keyboard Switch Cross-Section** | `level-5090-pc-keyboard-switch-cross-section.level.json` | 48×36 | 1728 | 13 | all | 5 | 65 | %92 | Easy |
| 56 | **KVM Display Switch** | `level-5095-pc-kvm-display-switch.level.json` | 48×36 | 1728 | 12 | all | 5 | 60 | %92 | Easy |
| 57 | **Two-Color Video Editing Timeline** | `level-5107-cp4-video-cut-join-timeline.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %92 | Easy |
| 58 | **Power and Ready Startup Lamps** | `level-5114-cp4-power-and-ready-lamps.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %92 | Easy |
| 59 | **Mini PC under a Sliding Desk** | `level-6029-cp5-desk-slide-mini-pc.level.json` | 48×36 | 1728 | 8 | all | 5 | 58 | %92 | Easy |
| 60 | **Under-Desk U Cable Channel** | `level-6034-cp5-underdesk-u-cable-channel.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %92 | Easy |
| 61 | **CPU Chip** | `level-2339-pc-cpu-chip.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %88 | Medium |
| 62 | **VR Headset** | `level-2340-pc-vr-headset.level.json` | 48×48 | 2304 | 7 | all | 5 | 65 | %88 | Medium |
| 63 | **Backup Drive Tower** | `level-3683-pc-backup-drive-tower.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %88 | Medium |
| 64 | **Multi-Screen Wall Controller** | `level-5104-cp3-multi-display-controller.level.json` | 48×36 | 1728 | 9 | all | 5 | 61 | %88 | Medium |
| 65 | **Monitor Dock with Angled Plugs** | `level-8294-cp6-under-monitor-connection-dock.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %88 | Medium |
| 66 | **Memory Pages in Three States** | `level-8298-cp6-memory-page-three-state-blocks.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %88 | Medium |
| 67 | **Computer Monitor** | `level-2341-pc-computer-monitor.level.json` | 48×48 | 2304 | 9 | all | 5 | 66 | %83 | Medium |
| 68 | **E-Reader** | `level-2342-pc-e-reader.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %83 | Medium |
| 69 | **Hard Drive** | `level-2343-pc-hard-drive.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %79 | Medium |
| 70 | **Server Rack** | `level-2344-pc-server-rack.level.json` | 48×36 | 1728 | 7 | all | 5 | 71 | %75 | Medium |
| 71 | **Cooling Fan** | `level-2345-pc-cooling-fan.level.json` | 48×48 | 2304 | 7 | all | 5 | 66 | %75 | Medium |
| 72 | **Power Supply** | `level-2346-pc-power-supply.level.json` | 48×48 | 2304 | 8 | all | 5 | 67 | %71 | Medium |
| 73 | **Graphics Tablet** | `level-2347-pc-graphics-tablet.level.json` | 48×48 | 2304 | 7 | all | 5 | 74 | %67 | Medium |
| 74 | **Flatbed Scanner** | `level-2348-pc-flatbed-scanner.level.json` | 48×48 | 2304 | 8 | all | 5 | 65 | %67 | Medium |
| 75 | **Mechanical Keyboard** | `level-2349-pc-mechanical-keyboard.level.json` | 48×48 | 2304 | 8 | all | 5 | 62 | %62 | Hard |
| 76 | **Motherboard** | `level-2350-pc-motherboard.level.json` | 48×48 | 2304 | 7 | all | 5 | 65 | %58 | Hard |
| 77 | **Computer Case** | `level-2351-pc-computer-case.level.json` | 48×48 | 2304 | 9 | all | 5 | 68 | %58 | Hard |
| 78 | **Tablet Computer** | `level-2352-pc-tablet-computer.level.json` | 48×48 | 2304 | 8 | all | 5 | 73 | %54 | Hard |
| 79 | **Mainframe** | `level-2353-pc-mainframe.level.json` | 48×48 | 2304 | 8 | all | 5 | 64 | %50 | Hard |
| 80 | **Graphics Card** | `level-2354-pc-graphics-card.level.json` | 48×48 | 2304 | 9 | all | 5 | 74 | %50 | Hard |
| 81 | **Ethernet Cable** | `level-2355-pc-ethernet-cable.level.json` | 48×48 | 2304 | 10 | all | 5 | 74 | %46 | Hard |
| 82 | **3D Printer** | `level-2356-pc-3d-printer.level.json` | 48×48 | 2304 | 10 | all | 5 | 71 | %42 | Expert |
| 83 | **Network Switch** | `level-2357-pc-network-switch.level.json` | 48×48 | 2304 | 10 | all | 5 | 69 | %38 | Expert |
| 84 | **All-in-One PC** | `level-2358-pc-all-in-one-pc.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %33 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Ceramic Milk Saver Disc, Wooden Bread Box with Tambour Slats,
  Triangular Rice Mold and Insert, Pot Lid Spacing Clip, Glass Pitcher and Double-Wire Frother, Metal Crescent Ice
  Mold, Wooden Sushi Plate with Utensil Slots, Divided Oil and Vinegar Pitcher, Folding Mesh Toast Basket, Mushroom
  Brush and Drip Stand), `LevelsToBeAdded/`'daki `active-theme-expansion-5/kitchen/` paketinden; dosyaları
  raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%92);
  eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Rotary Grater and Cheese Ribbons, Tilting Carafe with Two Tea
  Chambers, Bottle Brush with Helical Bristles, Pastry Wheel and Dashed Cut, French Press and Descending Filter,
  Recessed Scale and Square Platform, Dish Rack, Spoon Cup and Drip Tray, Butter Box and Press Wire, Thermos Double
  Wall and Narrow Gap, Knife Block with Two Slot Depths), `LevelsToBeAdded/`'daki `active-theme-expansion-6/kitchen/`
  paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma
  oranları %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 84 bölüm.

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
| 9 | **Metal Crescent Ice Mold** | `level-6041-ki5-crescent-ice-mold.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %100 | Easy |
| 10 | **Divided Oil and Vinegar Pitcher** | `level-6043-ki5-split-oil-vinegar-pitcher.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %100 | Easy |
| 11 | **Knife Block with Two Slot Depths** | `level-8308-kt6-knife-block-two-slot-depths.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %100 | Easy |
| 12 | **Pepper Mill** | `level-2361-kit-pepper-mill.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %96 | Easy |
| 13 | **Kettle** | `level-2362-kit-kettle.level.json` | 48×36 | 1728 | 5 | all | 5 | 62 | %96 | Easy |
| 14 | **Manti Mold** | `level-3686-kit-manti-mold.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %96 | Easy |
| 15 | **Pressure Cooker** | `level-3687-kit-pressure-cooker.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 16 | **Bamboo Steamer Basket** | `level-3688-kit-bamboo-steamer-basket.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %96 | Easy |
| 17 | **Salad Spinner** | `level-3689-kit-salad-spinner.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %96 | Easy |
| 18 | **Citrus Zester** | `level-3690-kit-citrus-zester.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 19 | **Strainer Ladle** | `level-3691-kit-strainer-ladle.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 20 | **Cast-Iron Grill** | `level-3692-kit-cast-iron-grill.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 21 | **Cake Ring Mold** | `level-3693-kit-cake-ring-mold.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 22 | **Fondue Set** | `level-3694-kit-fondue-set.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 23 | **Cake Icing Turntable** | `level-3695-kit-cake-icing-turntable.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %96 | Easy |
| 24 | **Curved Dough Scraper** | `level-5116-kit-curved-dough-scraper.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 25 | **Cheesecloth Straining Frame** | `level-5117-kit-cheesecloth-strainer-frame.level.json` | 48×36 | 1728 | 11 | all | 5 | 75 | %96 | Easy |
| 26 | **Pasta Drying Tree** | `level-5118-kit-pasta-drying-tree.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 27 | **Olive Pitter** | `level-5119-kit-olive-pitter.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 28 | **Tea Strainer and Rest** | `level-5121-kit-tea-strainer-and-rest.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 29 | **Honey Dipper and Comb Tray** | `level-5123-kit-honey-dipper-comb-tray.level.json` | 48×36 | 1728 | 7 | all | 5 | 66 | %96 | Easy |
| 30 | **Crepe Spreader Rod** | `level-5124-kit-crepe-spreader.level.json` | 48×36 | 1728 | 11 | all | 5 | 57 | %96 | Easy |
| 31 | **Dough Proofing Basket** | `level-5125-kit-proofing-dough-basket.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %96 | Easy |
| 32 | **Ridged Bamboo Rolling Mat** | `level-5128-kw3-bamboo-roll-mat.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 33 | **Star and Flower Piping Tips** | `level-5129-kw3-star-flower-piping-bag.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 34 | **Folding-Handle Steam Tray** | `level-5131-kw3-folding-steam-tray.level.json` | 48×36 | 1728 | 7 | all | 5 | 61 | %96 | Easy |
| 35 | **Spider Skimmer above a Frying Pot** | `level-5132-kw3-wire-spider-skimmer.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 36 | **Adjustable Cake Splitting Guide** | `level-5133-kw3-adjustable-cake-guide.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 37 | **Wire Egg Slicer** | `level-5134-kw3-wire-egg-slicer.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %96 | Easy |
| 38 | **Notched Ceramic Tea Bag Hook** | `level-5137-ki4-notched-ceramic-teabag-hook.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 39 | **Multi-Blade Herb Scissors** | `level-5139-ki4-multi-blade-herb-scissors.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 40 | **Three-Spout Sauce Dispenser** | `level-5140-ki4-three-spout-sauce-dispenser.level.json` | 48×36 | 1728 | 10 | all | 5 | 75 | %96 | Easy |
| 41 | **One-Strip Crank Peeler** | `level-5142-ki4-one-strip-crank-peeler.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 42 | **Pineapple Ring Corer** | `level-5143-ki4-pineapple-ring-corer.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 43 | **Ceramic Spoon Rest Groove** | `level-5145-ki4-ceramic-spoon-rest-groove.level.json` | 48×36 | 1728 | 8 | all | 5 | 60 | %96 | Easy |
| 44 | **Ceramic Milk Saver Disc** | `level-6036-ki5-ceramic-milk-saver-disc.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %96 | Easy |
| 45 | **Wooden Bread Box with Tambour Slats** | `level-6037-ki5-tambour-wood-bread-box.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %96 | Easy |
| 46 | **Triangular Rice Mold and Insert** | `level-6038-ki5-triangle-rice-mold-insert.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 47 | **Glass Pitcher and Double-Wire Frother** | `level-6040-ki5-double-wire-milk-frother.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 48 | **Wooden Sushi Plate with Utensil Slots** | `level-6042-ki5-wooden-sushi-chopstick-tray.level.json` | 48×36 | 1728 | 7 | all | 5 | 60 | %96 | Easy |
| 49 | **Folding Mesh Toast Basket** | `level-6044-ki5-folding-mesh-toast-basket.level.json` | 48×36 | 1728 | 8 | all | 5 | 61 | %96 | Easy |
| 50 | **Mushroom Brush and Drip Stand** | `level-6045-ki5-mushroom-brush-drip-stand.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 51 | **Rotary Grater and Cheese Ribbons** | `level-8299-kt6-rotary-grater-cheese-ribbons.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 52 | **Tilting Carafe with Two Tea Chambers** | `level-8300-kt6-tilting-tea-carafe-two-chambers.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %96 | Easy |
| 53 | **Bottle Brush with Helical Bristles** | `level-8301-kt6-bottle-brush-spiral-bristles.level.json` | 48×36 | 1728 | 7 | all | 5 | 71 | %96 | Easy |
| 54 | **Pastry Wheel and Dashed Cut** | `level-8302-kt6-wooden-pastry-wheel-dashed-cut.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 55 | **French Press and Descending Filter** | `level-8303-kt6-french-press-descending-filter.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 56 | **Recessed Scale and Square Platform** | `level-8304-kt6-recessed-scales-square-platform.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 57 | **Dish Rack, Spoon Cup and Drip Tray** | `level-8305-kt6-dish-rack-spoon-drip-tray.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %96 | Easy |
| 58 | **Butter Box and Press Wire** | `level-8306-kt6-butter-box-press-wire.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 59 | **Thermos Double Wall and Narrow Gap** | `level-8307-kt6-thermos-double-wall-vacuum.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %96 | Easy |
| 60 | **Ladle** | `level-2363-kit-ladle.level.json` | 48×36 | 1728 | 5 | all | 5 | 66 | %92 | Easy |
| 61 | **Round Melon Baller** | `level-5130-kw3-melon-baller.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %92 | Easy |
| 62 | **Hand-Cranked Pasta Roller Mouth** | `level-5144-ki4-hand-cranked-pasta-rollers.level.json` | 48×36 | 1728 | 7 | all | 5 | 75 | %92 | Easy |
| 63 | **Pot Lid Spacing Clip** | `level-6039-ki5-pot-lid-spacing-clip.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %92 | Easy |
| 64 | **Mortar and Pestle** | `level-2364-kit-mortar-and-pestle.level.json` | 48×36 | 1728 | 5 | all | 5 | 63 | %88 | Medium |
| 65 | **Whisk** | `level-2365-kit-whisk.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %88 | Medium |
| 66 | **Wide-Mouth Canning Funnel** | `level-5120-kit-wide-mouth-canning-funnel.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %88 | Medium |
| 67 | **Vacuum Jar Lid** | `level-5122-kit-vacuum-jar-lid.level.json` | 48×36 | 1728 | 14 | all | 5 | 68 | %88 | Medium |
| 68 | **Colander** | `level-2366-kit-colander.level.json` | 48×48 | 2304 | 5 | sides | 5 | 65 | %83 | Medium |
| 69 | **Spatula** | `level-2367-kit-spatula.level.json` | 48×48 | 2304 | 6 | sides | 5 | 72 | %83 | Medium |
| 70 | **Juicer** | `level-2368-kit-juicer.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %79 | Medium |
| 71 | **Stand Mixer** | `level-2369-kit-stand-mixer.level.json` | 48×48 | 2304 | 6 | sides | 5 | 66 | %79 | Medium |
| 72 | **Frying Pan** | `level-2370-kit-frying-pan.level.json` | 48×48 | 2304 | 6 | all | 5 | 61 | %75 | Medium |
| 73 | **Egg Timer** | `level-2371-kit-egg-timer.level.json` | 48×48 | 2304 | 6 | sides | 5 | 64 | %67 | Medium |
| 74 | **Toaster** | `level-2372-kit-toaster.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %67 | Medium |
| 75 | **Grater** | `level-2373-kit-grater.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %62 | Hard |
| 76 | **Saucepan** | `level-2374-kit-saucepan.level.json` | 48×48 | 2304 | 7 | all | 5 | 63 | %58 | Hard |
| 77 | **French Press** | `level-2375-kit-french-press.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %58 | Hard |
| 78 | **Coffee Maker** | `level-2376-kit-coffee-maker.level.json` | 48×48 | 2304 | 7 | all | 5 | 73 | %54 | Hard |
| 79 | **Waffle Iron** | `level-2377-kit-waffle-iron.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %50 | Hard |
| 80 | **Measuring Cups** | `level-2378-kit-measuring-cups.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 61 | %50 | Hard |
| 81 | **Microwave** | `level-2379-kit-microwave.level.json` | 48×48 | 2304 | 8 | all | 5 | 73 | %46 | Hard |
| 82 | **Blender** | `level-2380-kit-blender.level.json` | 48×48 | 2304 | 8 | all | 5 | 75 | %42 | Expert |
| 83 | **Cutting Board** | `level-2381-kit-cutting-board.level.json` | 48×48 | 2304 | 9 | bottom | 5 | 75 | %42 | Expert |
| 84 | **Spice Rack** | `level-2382-kit-spice-rack.level.json` | 48×48 | 2304 | 9 | all | 5 | 71 | %33 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Wheelbarrow with Seedling Divider Rack, Long Pruning Hook with
  a Guard, Garden Hose Corner Guide, Grafting Tape Bench Dispenser, Rotary Seed Label Date Stamp, Rain Gutter Strainer
  and Drain Tail, Four-Jaw Flowerpot Clamp, Hinged Stem Measuring Ring, Soil Photo Color Reference Cards, Folding
  Stand for a Mower Bag), `LevelsToBeAdded/`'daki `active-theme-expansion-5/garden/` paketinden; dosyaları
  raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%96);
  eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Sowing Line with Three Spacing Beads, Soil Corer and Layered
  Sample, Root Ball Fork and Narrow Trowel, Garden Nozzle with Three Water Fans, Orchard Branch Spreader and Notches,
  Two-State Leaf Moisture Stakes, Soft Figure-Eight Plant Tie, Seedling Ring with a Two-Ear Latch, Half-Moon Lawn
  Edger and Step, Hose Guide Stake and Soft Roller), `LevelsToBeAdded/`'daki `active-theme-expansion-6/garden/`
  paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma
  oranları %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 84 bölüm.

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
| 9 | **Wheelbarrow with Seedling Divider Rack** | `level-6046-gd5-wheelbarrow-seedling-divider.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %100 | Easy |
| 10 | **Long Pruning Hook with a Guard** | `level-6047-gd5-pruning-hook-protective-mouth.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %100 | Easy |
| 11 | **Hinged Stem Measuring Ring** | `level-6053-gd5-hinged-stem-gauge.level.json` | 48×36 | 1728 | 8 | all | 5 | 73 | %100 | Easy |
| 12 | **Sowing Line with Three Spacing Beads** | `level-8309-gt6-sowing-line-three-spacing-beads.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %100 | Easy |
| 13 | **Garden Nozzle with Three Water Fans** | `level-8312-gt6-garden-nozzle-three-water-fans.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %100 | Easy |
| 14 | **Orchard Branch Spreader and Notches** | `level-8313-gt6-orchard-notched-branch-spreader.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %100 | Easy |
| 15 | **Seedling Ring with a Two-Ear Latch** | `level-8316-gt6-two-ear-seedling-ring-latch.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %100 | Easy |
| 16 | **Dibber** | `level-2384-gdn-dibber.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %96 | Easy |
| 17 | **Garden Spade** | `level-2385-gdn-garden-spade.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %96 | Easy |
| 18 | **Grafting Knife** | `level-3696-gdn-grafting-knife.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 19 | **Soil Sieve** | `level-3698-gdn-soil-sieve.level.json` | 48×36 | 1728 | 7 | all | 5 | 63 | %96 | Easy |
| 20 | **Pruning Saw** | `level-3700-gdn-pruning-saw.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 21 | **Raised Bed Kit** | `level-3702-gdn-raised-bed-kit.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %96 | Easy |
| 22 | **Folding Cold Frame** | `level-3705-gdn-folding-cold-frame.level.json` | 48×36 | 1728 | 11 | all | 5 | 63 | %96 | Easy |
| 23 | **Vegetable Shade-Net Rolls** | `level-5146-gdn-shade-net-rolls.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %96 | Easy |
| 24 | **Tomato Spiral Support** | `level-5147-gdn-tomato-spiral-support.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 25 | **Seed Tape Tray** | `level-5148-gdn-seed-tape-tray.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %96 | Easy |
| 26 | **Rain Barrel Tap** | `level-5149-gdn-rain-barrel-tap.level.json` | 48×36 | 1728 | 14 | all | 5 | 68 | %96 | Easy |
| 27 | **Soil Moisture Dial** | `level-5150-gdn-soil-moisture-dial.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 28 | **Spiked Lawn Aerator Roller** | `level-5151-gdn-spiked-lawn-aerator-roller.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 29 | **Greenhouse Glazing Clip** | `level-5152-gdn-greenhouse-glazing-clip.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %96 | Easy |
| 30 | **Seedling Carry Tray** | `level-5153-gdn-seedling-carry-tray.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 31 | **Fruit Harvesting Net** | `level-5154-gdn-fruit-catching-net.level.json` | 48×36 | 1728 | 13 | all | 5 | 67 | %96 | Easy |
| 32 | **Bird Bath Basin** | `level-5155-gdn-bird-bath-basin.level.json` | 48×36 | 1728 | 13 | all | 5 | 67 | %96 | Easy |
| 33 | **Half-Moon Lawn Edger** | `level-5156-gt3-half-moon-lawn-edger.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 34 | **Branch Stake and Cloth Tie** | `level-5158-gt3-branch-stake-cloth-tie.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 35 | **Stepped Wall Bracket for Hanging Pots** | `level-5159-gt3-angled-pot-bracket.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 36 | **Perforated Sapling Guard Tubes** | `level-5160-gt3-perforated-sapling-guards.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 37 | **Long-Handled Soft-Jaw Snail Picker** | `level-5161-gt3-soft-jaw-snail-picker.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 38 | **Textured Seed-Pressing Roller** | `level-5162-gt3-textured-seed-roller.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 39 | **Balcony Saucer with Drain Channel** | `level-5164-gt3-drain-channel-saucer.level.json` | 48×36 | 1728 | 11 | all | 5 | 62 | %96 | Easy |
| 40 | **Tensioned Raised-Bed Tunnel Cover** | `level-5165-gt3-tensioned-tunnel-cover.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %96 | Easy |
| 41 | **Forked Fruit Thinning Tool** | `level-5166-ga4-forked-fruit-thinner.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 42 | **Four-Prong Soil Row Marker** | `level-5168-ga4-four-prong-row-marker.level.json` | 48×36 | 1728 | 9 | all | 5 | 60 | %96 | Easy |
| 43 | **Crossing Weed Grabber** | `level-5169-ga4-crossing-weed-grabber.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 44 | **Half-Pipe Mulch Spreader** | `level-5170-ga4-half-pipe-mulch-spreader.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 45 | **Freestanding Greenhouse Door Support** | `level-5172-ga4-freestanding-greenhouse-frame.level.json` | 48×36 | 1728 | 9 | all | 5 | 61 | %96 | Easy |
| 46 | **Layered Worm Compost Drawer** | `level-5174-ga4-layered-worm-compost-tray.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %96 | Easy |
| 47 | **Two-Material Glove Drying Rack** | `level-5175-ga4-two-sided-glove-dryer.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 48 | **Garden Hose Corner Guide** | `level-6048-gd5-corner-hose-guide-roller.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %96 | Easy |
| 49 | **Grafting Tape Bench Dispenser** | `level-6049-gd5-grafting-tape-desk-dispenser.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %96 | Easy |
| 50 | **Rotary Seed Label Date Stamp** | `level-6050-gd5-rotary-seed-date-stamp.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 51 | **Rain Gutter Strainer and Drain Tail** | `level-6051-gd5-rain-gutter-strainer-tail.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %96 | Easy |
| 52 | **Four-Jaw Flowerpot Clamp** | `level-6052-gd5-four-jaw-pot-clamp.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 53 | **Soil Photo Color Reference Cards** | `level-6054-gd5-soil-photo-color-cards.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 54 | **Folding Stand for a Mower Bag** | `level-6055-gd5-mower-bag-folding-stand.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %96 | Easy |
| 55 | **Soil Corer and Layered Sample** | `level-8310-gt6-soil-corer-layered-sample.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %96 | Easy |
| 56 | **Root Ball Fork and Narrow Trowel** | `level-8311-gt6-root-ball-fork-and-trowel.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 57 | **Two-State Leaf Moisture Stakes** | `level-8314-gt6-two-state-leaf-moisture-stakes.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 58 | **Soft Figure-Eight Plant Tie** | `level-8315-gt6-soft-figure-eight-plant-tie.level.json` | 48×36 | 1728 | 7 | all | 5 | 67 | %96 | Easy |
| 59 | **Half-Moon Lawn Edger and Step** | `level-8317-gt6-half-moon-lawn-edger.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 60 | **Hose Guide Stake and Soft Roller** | `level-8318-gt6-hose-guide-stake-roller.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 61 | **Trowel** | `level-2386-gdn-trowel.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %92 | Easy |
| 62 | **Hand Fork** | `level-2387-gdn-hand-fork.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %92 | Easy |
| 63 | **Seedling Transplanting Spade** | `level-3697-gdn-seedling-transplanting-spade.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %92 | Easy |
| 64 | **Leaf Basket** | `level-3701-gdn-leaf-basket.level.json` | 48×36 | 1728 | 7 | all | 5 | 57 | %92 | Easy |
| 65 | **Pitchfork** | `level-2388-gdn-pitchfork.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %88 | Medium |
| 66 | **Sprinkler** | `level-2389-gdn-sprinkler.level.json` | 48×48 | 2304 | 10 | sides | 5 | 71 | %88 | Medium |
| 67 | **Garden Kneeler** | `level-2390-gdn-garden-kneeler.level.json` | 48×48 | 2304 | 6 | sides | 5 | 63 | %83 | Medium |
| 68 | **Rake** | `level-2391-gdn-rake.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %83 | Medium |
| 69 | **Scythe** | `level-2392-gdn-scythe.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %79 | Medium |
| 70 | **Drip Hose Distributor** | `level-3703-gdn-drip-hose-distributor.level.json` | 48×36 | 1728 | 12 | all | 5 | 61 | %79 | Medium |
| 71 | **Hoe** | `level-2393-gdn-hoe.level.json` | 48×36 | 1728 | 10 | all | 5 | 75 | %75 | Medium |
| 72 | **Lawn Mower** | `level-2394-gdn-lawn-mower.level.json` | 48×36 | 1728 | 7 | all | 5 | 63 | %71 | Medium |
| 73 | **Hedge Trimmer** | `level-2395-gdn-hedge-trimmer.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %71 | Medium |
| 74 | **Hedge Shears** | `level-2396-gdn-hedge-shears.level.json` | 48×48 | 2304 | 7 | sides | 5 | 65 | %67 | Medium |
| 75 | **Garden Hose** | `level-2397-gdn-garden-hose.level.json` | 48×48 | 2304 | 7 | all | 5 | 68 | %67 | Medium |
| 76 | **Pruning Shears** | `level-2398-gdn-pruning-shears.level.json` | 48×36 | 1728 | 7 | all | 5 | 63 | %62 | Hard |
| 77 | **Chainsaw** | `level-2399-gdn-chainsaw.level.json` | 48×48 | 2304 | 7 | all | 5 | 64 | %58 | Hard |
| 78 | **Compost Bin** | `level-2400-gdn-compost-bin.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %54 | Hard |
| 79 | **Pressure Sprayer** | `level-2401-gdn-pressure-sprayer.level.json` | 48×48 | 2304 | 7 | bottom | 5 | 63 | %50 | Hard |
| 80 | **Bulb Planter** | `level-2402-gdn-bulb-planter.level.json` | 48×48 | 2304 | 8 | sides | 5 | 76 | %50 | Hard |
| 81 | **Wheelbarrow** | `level-2403-gdn-wheelbarrow.level.json` | 48×48 | 2304 | 8 | sides | 5 | 71 | %46 | Hard |
| 82 | **Leaf Blower** | `level-2404-gdn-leaf-blower.level.json` | 48×48 | 2304 | 8 | all | 5 | 65 | %42 | Expert |
| 83 | **Seed Packet** | `level-2405-gdn-seed-packet.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %38 | Expert |
| 84 | **Loppers** | `level-2406-gdn-loppers.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %33 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (California Poppy with Four Cupped Petals, Blue Butterfly Pea
  Banner Petal, Five-Spotted Nemophila, Red Japanese Quince on Bare Branches, Moroccan Lantern Flower with a Petal
  Cage, Yellow Erythronium and Hanging Anthers, Algerian Iris with Bright Yellow Stripe, Flame Lily with Red and
  Yellow Reflexed Petals, Coral Tree with an Upright Red Raceme, Dombeya with a Hanging Pink Flower Head),
  `LevelsToBeAdded/`'daki `active-theme-expansion-5/flowers/` paketinden; dosyaları raftakilerden sonraki numaralarla.
  Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%96); eski bölümlerin dosyaları ve kendi
  aralarındaki sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Snake’s Head Fritillary with a Checkered Bell, Tigridia with
  Three Petals and a Speckled Center, Cardinal Lobelia’s One-Sided Red Flowers, Epimedium and Four Backward Spurs,
  Pompon Dahlia and Nested Petal Rings, Osteospermum with Purple Spoon Petals, White Calla and Its Upright Spadix,
  Black-Eyed Susan Vine and Dark Eye, Scabiosa and Its Pincushion Center, Three Dicentra Hearts on an Arch),
  `LevelsToBeAdded/`'daki `active-theme-expansion-6/flowers/` paketinden; dosyaları raftakilerden sonraki numaralarla.
  Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%92); eski bölümlerin dosyaları ve kendi
  aralarındaki sıraları değişmedi. Tema artık 84 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Daisy** | `level-2407-flw-daisy.level.json` | 48×48 | 2304 | 5 | all | 5 | 70 | %100 | Easy |
| 2 | **Carnation** | `level-2408-flw-carnation.level.json` | 48×36 | 1728 | 6 | all | 5 | 72 | %100 | Easy |
| 3 | **Edelweiss Star of Woolly Bracts** | `level-5188-fl3-edelweiss-star-bracts.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %100 | Easy |
| 4 | **Periwinkle Pinwheels amid Leaves** | `level-5192-fl3-periwinkle-pinwheel.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %100 | Easy |
| 5 | **Creeping Rockrose with a Yellow Center** | `level-5202-fl4-creeping-rockrose-yellow-center.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %100 | Easy |
| 6 | **Clerodendrum White Flower from Red Bracts** | `level-5204-fl4-clerodendrum-white-from-red-pocket.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %100 | Easy |
| 7 | **Silk Tree Pink Stamen Brush** | `level-5205-fl4-silk-tree-pink-stamens.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %100 | Easy |
| 8 | **California Poppy with Four Cupped Petals** | `level-6056-fl5-california-poppy-four-petals.level.json` | 48×36 | 1728 | 8 | all | 5 | 73 | %100 | Easy |
| 9 | **Yellow Erythronium and Hanging Anthers** | `level-6061-fl5-yellow-erythronium-reflexed.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %100 | Easy |
| 10 | **Algerian Iris with Bright Yellow Stripe** | `level-6062-fl5-algerian-iris-yellow-stripe.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %100 | Easy |
| 11 | **Tigridia with Three Petals and a Speckled Center** | `level-8320-fl6-tigridia-three-petals-speckles.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %100 | Easy |
| 12 | **Snowdrop** | `level-2409-flw-snowdrop.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %96 | Easy |
| 13 | **Calla Lily** | `level-2410-flw-calla-lily.level.json` | 48×36 | 1728 | 7 | all | 5 | 66 | %96 | Easy |
| 14 | **Summer Snowflake** | `level-3706-flw-summer-snowflake.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 15 | **True Lily** | `level-3707-flw-true-lily.level.json` | 48×36 | 1728 | 11 | all | 5 | 60 | %96 | Easy |
| 16 | **Lily of the Valley** | `level-3708-flw-lily-of-the-valley.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 17 | **Freesia** | `level-3709-flw-freesia.level.json` | 48×36 | 1728 | 8 | all | 5 | 60 | %96 | Easy |
| 18 | **Crown Anemone** | `level-3710-flw-crown-anemone.level.json` | 48×36 | 1728 | 12 | all | 5 | 59 | %96 | Easy |
| 19 | **Cosmos Flower** | `level-3711-flw-cosmos-flower.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 20 | **Gerbera** | `level-3712-flw-gerbera.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 21 | **Camellia** | `level-3713-flw-camellia.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 22 | **Zinnia** | `level-3714-flw-zinnia.level.json` | 48×36 | 1728 | 11 | all | 5 | 61 | %96 | Easy |
| 23 | **Fuchsia** | `level-3715-flw-fuchsia.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 24 | **Marsh Mallow Flower** | `level-5176-flw-marsh-mallow-flower.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 25 | **Artichoke Flower** | `level-5177-flw-artichoke-flower.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %96 | Easy |
| 26 | **Almond Blossom Branch** | `level-5178-flw-almond-blossom-branch.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 27 | **Himalayan Blue Poppy** | `level-5179-flw-himalayan-blue-poppy.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 28 | **Hoya Flower Sphere** | `level-5180-flw-hoya-flower-sphere.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 29 | **Firebush Flower Cluster** | `level-5181-flw-firebush-flowers.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 30 | **Primrose** | `level-5182-flw-primrose.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 31 | **King Protea** | `level-5183-flw-king-protea.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 32 | **Hydrangea Cluster** | `level-5184-flw-hydrangea-cluster.level.json` | 48×36 | 1728 | 12 | all | 5 | 63 | %96 | Easy |
| 33 | **Purple Passionflower Corona** | `level-5186-fl3-passionflower-purple-corona.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 34 | **Hanging Pink Medinilla Cluster** | `level-5187-fl3-hanging-medinilla.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %96 | Easy |
| 35 | **Blue Echinops Globe** | `level-5189-fl3-echinops-globe.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 36 | **Star Jasmine Five-Petal Spiral** | `level-5190-fl3-star-jasmine-petal-spiral.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 37 | **Pomegranate Flower in Profile** | `level-5191-fl3-pomegranate-flower-profile.level.json` | 48×36 | 1728 | 11 | all | 5 | 62 | %96 | Easy |
| 38 | **Checkered Fritillaria Bell** | `level-5194-fl3-fritillaria-checkered-bell.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 39 | **Viburnum Outer Floret Ring** | `level-5195-fl3-viburnum-outer-florets.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %96 | Easy |
| 40 | **Tigridia with Three Broad Purple Petals** | `level-5196-fl4-tigridia-three-purple-petals.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 41 | **Blue Borage with Dark Anthers** | `level-5198-fl4-blue-borage-dark-anthers.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 42 | **Pink Zephyranthes with Fine Stripes** | `level-5199-fl4-pink-zephyranthes-stripes.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 43 | **Sweet Pea with a Broad Flag Petal** | `level-5200-fl4-sweet-pea-flag-petal.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 44 | **Four Petals of a Clarkia** | `level-5201-fl4-four-petaled-clarkia.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %96 | Easy |
| 45 | **Witch Hazel Ribbon Petals** | `level-5203-fl4-witch-hazel-ribbon-petals.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %96 | Easy |
| 46 | **Blue Butterfly Pea Banner Petal** | `level-6057-fl5-butterfly-pea-banner-petal.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 47 | **Five-Spotted Nemophila** | `level-6058-fl5-nemophila-five-purple-spots.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 48 | **Red Japanese Quince on Bare Branches** | `level-6059-fl5-japanese-quince-red-cups.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 49 | **Moroccan Lantern Flower with a Petal Cage** | `level-6060-fl5-ceropegia-lantern-cage.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 50 | **Flame Lily with Red and Yellow Reflexed Petals** | `level-6063-fl5-flame-lily-reflexed-red-yellow.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %96 | Easy |
| 51 | **Coral Tree with an Upright Red Raceme** | `level-6064-fl5-coral-tree-upright-raceme.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %96 | Easy |
| 52 | **Dombeya with a Hanging Pink Flower Head** | `level-6065-fl5-dombeya-pink-hanging-globe.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 53 | **Snake’s Head Fritillary with a Checkered Bell** | `level-8319-fl6-snakehead-fritillary-checkered-bell.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 54 | **Cardinal Lobelia’s One-Sided Red Flowers** | `level-8321-fl6-cardinal-lobelia-red-lips.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %96 | Easy |
| 55 | **Epimedium and Four Backward Spurs** | `level-8322-fl6-epimedium-four-spurs.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 56 | **Pompon Dahlia and Nested Petal Rings** | `level-8323-fl6-pompon-dahlia-petal-rings.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %96 | Easy |
| 57 | **Osteospermum with Purple Spoon Petals** | `level-8324-fl6-osteospermum-spoon-petals.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 58 | **White Calla and Its Upright Spadix** | `level-8325-fl6-white-calla-spathe-and-spadix.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %96 | Easy |
| 59 | **Black-Eyed Susan Vine and Dark Eye** | `level-8326-fl6-black-eyed-susan-vine-dark-center.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %96 | Easy |
| 60 | **Poppy** | `level-2411-flw-poppy.level.json` | 48×48 | 2304 | 5 | all | 5 | 62 | %92 | Easy |
| 61 | **Lavender** | `level-2412-flw-lavender.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %92 | Easy |
| 62 | **Sensitive Plant Flower** | `level-5185-flw-sensitive-plant-flower.level.json` | 48×36 | 1728 | 11 | all | 5 | 58 | %92 | Easy |
| 63 | **Callistemon Bottlebrush Flowers** | `level-5193-fl3-callistemon-bottlebrush.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %92 | Easy |
| 64 | **White Trillium Over Dark Leaves** | `level-5197-fl4-white-petaled-trillium.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %92 | Easy |
| 65 | **Scabiosa and Its Pincushion Center** | `level-8327-fl6-scabiosa-pincushion-center.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %92 | Easy |
| 66 | **Three Dicentra Hearts on an Arch** | `level-8328-fl6-dicentra-three-bleeding-hearts.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %92 | Easy |
| 67 | **Daffodil** | `level-2413-flw-daffodil.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %88 | Medium |
| 68 | **Peony** | `level-2414-flw-peony.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %88 | Medium |
| 69 | **Magnolia** | `level-2415-flw-magnolia.level.json` | 48×36 | 1728 | 6 | all | 5 | 71 | %83 | Medium |
| 70 | **Bluebell** | `level-2416-flw-bluebell.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %79 | Medium |
| 71 | **Morning Glory** | `level-2417-flw-morning-glory.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %75 | Medium |
| 72 | **Water Lily** | `level-2418-flw-water-lily.level.json` | 48×48 | 2304 | 7 | all | 5 | 73 | %71 | Medium |
| 73 | **Iris** | `level-2419-flw-iris.level.json` | 48×48 | 2304 | 7 | all | 5 | 77 | %67 | Medium |
| 74 | **Marigold** | `level-2420-flw-marigold.level.json` | 48×36 | 1728 | 7 | all | 5 | 74 | %67 | Medium |
| 75 | **Dandelion** | `level-2421-flw-dandelion.level.json` | 48×36 | 1728 | 7 | all | 5 | 67 | %62 | Hard |
| 76 | **Lilac** | `level-2422-flw-lilac.level.json` | 48×48 | 2304 | 7 | sides | 5 | 66 | %58 | Hard |
| 77 | **Bird of Paradise** | `level-2423-flw-bird-of-paradise.level.json` | 48×36 | 1728 | 7 | all | 5 | 60 | %58 | Hard |
| 78 | **Forget-Me-Not** | `level-2424-flw-forget-me-not.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %54 | Hard |
| 79 | **Pansy** | `level-2425-flw-pansy.level.json` | 48×48 | 2304 | 8 | all | 5 | 76 | %50 | Hard |
| 80 | **Foxglove** | `level-2426-flw-foxglove.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 67 | %50 | Hard |
| 81 | **Dahlia** | `level-2427-flw-dahlia.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %46 | Hard |
| 82 | **Crocus** | `level-2428-flw-crocus.level.json` | 48×48 | 2304 | 9 | all | 5 | 66 | %42 | Expert |
| 83 | **Lupin** | `level-2429-flw-lupin.level.json` | 48×48 | 2304 | 9 | all | 5 | 75 | %38 | Expert |
| 84 | **Orchid** | `level-2430-flw-orchid.level.json` | 48×48 | 2304 | 9 | all | 5 | 70 | %33 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Ceropegia Chain of Silver-Veined Hearts, Emerald Begonia with
  Central Silver Spots, Arrowhead Leaves above the Water, Darmera and Its Scalloped Umbrella Leaves, Rhaphidophora
  with Even Leaf Splits, Desert Rose with a Swollen Trunk, Japanese Umbrella Pine Needle Whorls, Four-Leaf Marsilea
  Rosettes, Dwarf Umbrella Sedge with Fan Tips, Purple Perilla with Deep Leaf Veins), `LevelsToBeAdded/`'daki
  `active-theme-expansion-5/plants/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Australian Grass Tree and Its Fanned Crown, Spiral Aloe and
  Five Leaf Arms, Lycopodium with Creeping Stems and Two Cones, Huperzia with Overlapping Leaf Tips, Water Hyacinth
  Floats and Hanging Roots, Araucaria and Horizontal Branch Whorls, Spanish Moss Hanging from a Dark Branch, Silk Tree
  and Opposite Leaflets, Sundew and Droplets along a Round Leaf, Brahmi with Opposite Fleshy Leaves),
  `LevelsToBeAdded/`'daki `active-theme-expansion-6/plants/` paketinden; dosyaları raftakilerden sonraki numaralarla.
  Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%96); eski bölümlerin dosyaları ve kendi
  aralarındaki sıraları değişmedi. Tema artık 84 bölüm.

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
| 9 | **Rhaphidophora with Even Leaf Splits** | `level-6070-pt5-rhaphidophora-even-splits.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %100 | Easy |
| 10 | **Purple Perilla with Deep Leaf Veins** | `level-6075-pt5-purple-perilla-leaf-pair.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %100 | Easy |
| 11 | **Brahmi with Opposite Fleshy Leaves** | `level-8338-pt6-brahmi-opposite-fleshy-leaves.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %100 | Easy |
| 12 | **Bamboo** | `level-2433-plt-bamboo.level.json` | 48×36 | 1728 | 5 | all | 5 | 70 | %96 | Easy |
| 13 | **Ginkgo** | `level-3716-plt-ginkgo.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %96 | Easy |
| 14 | **Rubber Plant** | `level-3718-plt-rubber-plant.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 15 | **Prickly Pear Cactus** | `level-3719-plt-prickly-pear-cactus.level.json` | 48×36 | 1728 | 11 | all | 5 | 61 | %96 | Easy |
| 16 | **Mint** | `level-3723-plt-mint.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %96 | Easy |
| 17 | **Rhubarb** | `level-3724-plt-rhubarb.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %96 | Easy |
| 18 | **Sweet Potato Vine** | `level-3725-plt-sweet-potato-vine.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %96 | Easy |
| 19 | **Clubmoss** | `level-5206-plt-clubmoss.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 20 | **Horsetail Plant** | `level-5207-plt-horsetail.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 21 | **Bird's Nest Fern** | `level-5208-plt-birds-nest-fern.level.json` | 48×36 | 1728 | 9 | all | 5 | 60 | %96 | Easy |
| 22 | **Duckweed Islands** | `level-5209-plt-duckweed-islands.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 23 | **String of Pearls** | `level-5210-plt-string-of-pearls.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 24 | **Red Japanese Maple** | `level-5211-plt-red-japanese-maple.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 25 | **Dwarf Fan Palm** | `level-5212-plt-dwarf-fan-palm.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 26 | **Resurrection Plant Rosette** | `level-5214-plt-resurrection-plant-rosette.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %96 | Easy |
| 27 | **Tillandsia Air Plant** | `level-5215-plt-tillandsia-air-plant.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 28 | **Zebra Calathea Striped Leaves** | `level-5216-pt3-zebra-calathea.level.json` | 48×36 | 1728 | 11 | all | 5 | 60 | %96 | Easy |
| 29 | **Stone-Pair Lithops Leaves** | `level-5217-pt3-lithops-stone-pair.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 30 | **Bald Cypress Knees above Water** | `level-5218-pt3-bald-cypress-knees.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 31 | **Mangrove Arching Stilt Roots** | `level-5219-pt3-mangrove-arched-roots.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %96 | Easy |
| 32 | **Segmented Holiday Cactus** | `level-5220-pt3-segmented-holiday-cactus.level.json` | 48×36 | 1728 | 11 | all | 5 | 62 | %96 | Easy |
| 33 | **Velvety Marimo Spheres** | `level-5221-pt3-marimo-moss-balls.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 34 | **Purple Oxalis with Three Leaflets** | `level-5223-pt3-purple-oxalis.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %96 | Easy |
| 35 | **Shingling Dischidia on a Wall** | `level-5224-pt3-shingling-dischidia.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 36 | **Welwitschia Two Curling Leaves** | `level-5225-pt3-welwitschia-two-leaves.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 37 | **Silver Dichondra Rolled Leaf Rims** | `level-5227-pt4-silver-dichondra-rolled-leaves.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 38 | **Sundew Tentacle Droplets** | `level-5228-pt4-sundew-tentacle-droplets.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %96 | Easy |
| 39 | **Upright Cedar Cone** | `level-5229-pt4-upright-cedar-cone.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %96 | Easy |
| 40 | **Rounded Juvenile Blue Eucalyptus Leaves** | `level-5230-pt4-juvenile-blue-eucalyptus.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 41 | **Carob Pods and Compound Leaves** | `level-5231-pt4-carob-pods-and-leaflets.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %96 | Easy |
| 42 | **Elephant Ear Leaf with Radial Veins** | `level-5232-pt4-elephant-ear-radial-veins.level.json` | 48×36 | 1728 | 5 | all | 5 | 63 | %96 | Easy |
| 43 | **Fittonia with Red Leaf Veins** | `level-5233-pt4-red-veined-fittonia.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %96 | Easy |
| 44 | **Basket Staghorn Fern Forked Fronds** | `level-5234-pt4-staghorn-fern-basket.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 45 | **Ceropegia Chain of Silver-Veined Hearts** | `level-6066-pt5-ceropegia-silver-heart-chain.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %96 | Easy |
| 46 | **Emerald Begonia with Central Silver Spots** | `level-6067-pt5-emerald-begonia-silver-dots.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %96 | Easy |
| 47 | **Arrowhead Leaves above the Water** | `level-6068-pt5-arrowhead-aquatic-leaves.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %96 | Easy |
| 48 | **Darmera and Its Scalloped Umbrella Leaves** | `level-6069-pt5-darmera-scalloped-umbrella.level.json` | 48×36 | 1728 | 7 | all | 5 | 57 | %96 | Easy |
| 49 | **Desert Rose with a Swollen Trunk** | `level-6071-pt5-desert-rose-swollen-caudex.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 50 | **Japanese Umbrella Pine Needle Whorls** | `level-6072-pt5-japanese-umbrella-pine-whorls.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %96 | Easy |
| 51 | **Four-Leaf Marsilea Rosettes** | `level-6073-pt5-marsilea-four-leaf-rosettes.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 52 | **Dwarf Umbrella Sedge with Fan Tips** | `level-6074-pt5-dwarf-umbrella-sedge-fans.level.json` | 48×36 | 1728 | 7 | all | 5 | 66 | %96 | Easy |
| 53 | **Australian Grass Tree and Its Fanned Crown** | `level-8329-pt6-xanthorrhoea-grass-tree-crown.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 54 | **Spiral Aloe and Five Leaf Arms** | `level-8330-pt6-spiral-aloe-five-leaf-arms.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 55 | **Lycopodium with Creeping Stems and Two Cones** | `level-8331-pt6-lycopodium-creeping-stem-strobili.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 56 | **Huperzia with Overlapping Leaf Tips** | `level-8332-pt6-huperzia-layered-leaf-tips.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %96 | Easy |
| 57 | **Water Hyacinth Floats and Hanging Roots** | `level-8333-pt6-water-hyacinth-floating-petioles-roots.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 58 | **Araucaria and Horizontal Branch Whorls** | `level-8334-pt6-araucaria-horizontal-branch-whorls.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %96 | Easy |
| 59 | **Spanish Moss Hanging from a Dark Branch** | `level-8335-pt6-spanish-moss-hanging-tufts.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 60 | **Silk Tree and Opposite Leaflets** | `level-8336-pt6-silk-tree-bipinnate-leaflets.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %96 | Easy |
| 61 | **Sundew and Droplets along a Round Leaf** | `level-8337-pt6-sundew-round-leaf-dew.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 62 | **Fern** | `level-2434-plt-fern.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %92 | Easy |
| 63 | **Pilea** | `level-3720-plt-pilea.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %92 | Easy |
| 64 | **Watermelon Begonia Striped Leaves** | `level-5222-pt3-watermelon-begonia.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %92 | Easy |
| 65 | **Tumbleweed** | `level-2435-plt-tumbleweed.level.json` | 48×48 | 2304 | 5 | all | 5 | 63 | %88 | Medium |
| 66 | **Cotton Plant** | `level-2436-plt-cotton-plant.level.json` | 48×48 | 2304 | 5 | all | 5 | 71 | %88 | Medium |
| 67 | **Wheat** | `level-2437-plt-wheat.level.json` | 48×36 | 1728 | 5 | all | 5 | 59 | %83 | Medium |
| 68 | **Pitcher Plant** | `level-2438-plt-pitcher-plant.level.json` | 48×36 | 1728 | 5 | all | 5 | 65 | %83 | Medium |
| 69 | **Oak Tree** | `level-2439-plt-oak-tree.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %79 | Medium |
| 70 | **Snake Plant** | `level-2440-plt-snake-plant.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %75 | Medium |
| 71 | **Weeping Willow** | `level-2441-plt-weeping-willow.level.json` | 48×36 | 1728 | 6 | all | 5 | 74 | %71 | Medium |
| 72 | **Succulent** | `level-2442-plt-succulent.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %71 | Medium |
| 73 | **Basil** | `level-2443-plt-basil.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %67 | Medium |
| 74 | **Ivy** | `level-2444-plt-ivy.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %67 | Medium |
| 75 | **Jade Plant** | `level-2445-plt-jade-plant.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %62 | Hard |
| 76 | **Moss** | `level-2446-plt-moss.level.json` | 48×48 | 2304 | 7 | sides | 5 | 65 | %58 | Hard |
| 77 | **Baobab** | `level-2447-plt-baobab.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %58 | Hard |
| 78 | **Papyrus** | `level-2448-plt-papyrus.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %54 | Hard |
| 79 | **Cattail** | `level-2449-plt-cattail.level.json` | 48×48 | 2304 | 7 | sides | 5 | 68 | %50 | Hard |
| 80 | **Rosemary** | `level-2450-plt-rosemary.level.json` | 48×36 | 1728 | 7 | all | 5 | 59 | %50 | Hard |
| 81 | **Bonsai** | `level-2451-plt-bonsai.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %46 | Hard |
| 82 | **Spider Plant** | `level-2452-plt-spider-plant.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %42 | Expert |
| 83 | **Venus Flytrap** | `level-2453-plt-venus-flytrap.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %38 | Expert |
| 84 | **Kelp** | `level-2454-plt-kelp.level.json` | 48×48 | 2304 | 9 | all | 5 | 72 | %33 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Wire Card Holder Gift, Fringed Kilim Name Charm, Wooden Spoons
  with Ingredient Names, Folded Bead Bracelet and Star Clasp, Wave Rack for Three Envelopes, Translucent Porcelain
  Portrait, Travel Keepsake Card with Date Windows, Embroidered Bike Seat Cover Pouch, Pull-String Puppet Theater
  Ticket, Green-Glass Candle Display), `LevelsToBeAdded/`'daki `active-theme-expansion-5/gifts/` paketinden; dosyaları
  raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%92);
  eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Stone Box with Three Sky Photos, Pull-Tab Gift Card Window,
  Recycled Paper and Ribbon Reels, Pull-Apart Candy Wrapper Box, Birthday Flags from an Envelope, Pressed Flower
  Bookmark Case, Print Tube and Wide Cardboard Handle, Stitched Cloth Envelope with Wooden Button, Gift Box with a
  Cut-Out Initial, Music Box with a Seasonal Panorama), `LevelsToBeAdded/`'daki `active-theme-expansion-6/gifts/`
  paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma
  oranları %100–%92); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 84 bölüm.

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
| 9 | **Wire Card Holder Gift** | `level-6076-gi5-wire-card-holder-gift.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %100 | Easy |
| 10 | **Wave Rack for Three Envelopes** | `level-6080-gi5-wave-three-envelope-rack.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %100 | Easy |
| 11 | **Embroidered Bike Seat Cover Pouch** | `level-6083-gi5-embroidered-bike-seat-pouch.level.json` | 48×36 | 1728 | 10 | all | 5 | 59 | %100 | Easy |
| 12 | **Birthday Flags from an Envelope** | `level-8343-gi6-birthday-flags-envelope.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %100 | Easy |
| 13 | **Gift Box with a Cut-Out Initial** | `level-8347-gi6-initial-cutout-gift-box.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %100 | Easy |
| 14 | **Ribbon Bow** | `level-2456-gft-ribbon-bow.level.json` | 48×48 | 2304 | 5 | all | 5 | 72 | %96 | Easy |
| 15 | **Gift Tag** | `level-2457-gft-gift-tag.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %96 | Easy |
| 16 | **Medal Presentation Box** | `level-3726-gft-medal-presentation-box.level.json` | 48×36 | 1728 | 11 | all | 5 | 61 | %96 | Easy |
| 17 | **Compartment Tea Box** | `level-3728-gft-compartment-tea-box.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %96 | Easy |
| 18 | **Wooden Toy Gift Box** | `level-3729-gft-wooden-toy-box-gift.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 19 | **Seashell Pouch** | `level-3730-gft-seashell-pouch.level.json` | 48×36 | 1728 | 7 | all | 5 | 73 | %96 | Easy |
| 20 | **Embroidered Pouch** | `level-3731-gft-embroidered-pouch.level.json` | 48×36 | 1728 | 8 | all | 5 | 58 | %96 | Easy |
| 21 | **Group Photo Album** | `level-3732-gft-group-photo-album.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 22 | **Ceramic Gift Mug** | `level-3733-gft-ceramic-gift-mug.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 23 | **Jigsaw Gift Package** | `level-3734-gft-jigsaw-gift-package.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 24 | **Ship-in-a-Bottle Keepsake** | `level-5236-gft-bottled-keepsake-ship.level.json` | 48×36 | 1728 | 11 | all | 5 | 61 | %96 | Easy |
| 25 | **Embroidered Pocket Mirror** | `level-5237-gft-embroidered-pocket-mirror.level.json` | 48×36 | 1728 | 15 | all | 5 | 75 | %96 | Easy |
| 26 | **Self-Opening Celebration Card** | `level-5238-gft-self-opening-celebration-card.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 27 | **Hand-Painted Ceramic Tile Gift** | `level-5240-gft-hand-painted-ceramic-tile.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 28 | **Ribbon-Tied Handmade Notebook** | `level-5241-gft-ribbon-handmade-notebook.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %96 | Easy |
| 29 | **Knitted Bookmark Card** | `level-5242-gft-knitted-bookmark-card.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %96 | Easy |
| 30 | **Seedling Gift Tube** | `level-5243-gft-seedling-gift-tube.level.json` | 48×36 | 1728 | 12 | all | 5 | 62 | %96 | Easy |
| 31 | **Layered Scented Candle Set** | `level-5245-gft-layered-scented-candles.level.json` | 48×36 | 1728 | 13 | all | 5 | 77 | %96 | Easy |
| 32 | **Bent Wire Name Ornament** | `level-5246-gi3-wire-name-ornament.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %96 | Easy |
| 33 | **Fountain Pen and Ink Gift Box** | `level-5248-gi3-fountain-pen-ink-box.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 34 | **Embroidered Hot Water Bottle Cover** | `level-5250-gi3-embroidered-hot-water-cover.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 35 | **Tulip Ceramic Soap Dish Set** | `level-5252-gi3-tulip-ceramic-soap-dish.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 36 | **Sliding Wooden Portrait Gift** | `level-5253-gi3-two-sided-portrait-gift.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 37 | **Handmade Cassette Mixtape Gift** | `level-5254-gi3-cassette-mixtape-gift.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 38 | **Framed Pressed Leaf Gift Set** | `level-5255-gi3-pressed-leaf-frame-set.level.json` | 48×36 | 1728 | 11 | all | 5 | 59 | %96 | Easy |
| 39 | **Two-Sided Mini Table Flag** | `level-5256-gi4-two-sided-table-flag.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %96 | Easy |
| 40 | **Magnetic Birthday Letter Blocks** | `level-5258-gi4-magnetic-birthday-letter-blocks.level.json` | 48×36 | 1728 | 13 | all | 5 | 66 | %96 | Easy |
| 41 | **Tile Pattern Candle Snuffer Set** | `level-5261-gi4-tile-pattern-candle-snuffer.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %96 | Easy |
| 42 | **Needle Case with Colored Thread** | `level-5262-gi4-needle-case-colored-thread.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 43 | **Five-Finger Shadow Puppet Card** | `level-5263-gi4-five-finger-shadow-card.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %96 | Easy |
| 44 | **Moon-Stitch Sleep Mask Gift** | `level-5264-gi4-moon-stitch-sleep-mask.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 45 | **Fringed Kilim Name Charm** | `level-6077-gi5-fringed-kilim-name-charm.level.json` | 48×36 | 1728 | 8 | all | 5 | 73 | %96 | Easy |
| 46 | **Wooden Spoons with Ingredient Names** | `level-6078-gi5-ingredient-name-wooden-spoons.level.json` | 48×36 | 1728 | 5 | all | 5 | 62 | %96 | Easy |
| 47 | **Translucent Porcelain Portrait** | `level-6081-gi5-translucent-porcelain-portrait.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %96 | Easy |
| 48 | **Travel Keepsake Card with Date Windows** | `level-6082-gi5-travel-keepsake-date-windows.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %96 | Easy |
| 49 | **Pull-String Puppet Theater Ticket** | `level-6084-gi5-pull-string-puppet-ticket.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 50 | **Green-Glass Candle Display** | `level-6085-gi5-green-glass-candle-case.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 51 | **Pull-Tab Gift Card Window** | `level-8340-gi6-pull-tab-card-window.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 52 | **Recycled Paper and Ribbon Reels** | `level-8341-gi6-recycled-paper-ribbon-reels.level.json` | 48×36 | 1728 | 8 | all | 5 | 61 | %96 | Easy |
| 53 | **Pull-Apart Candy Wrapper Box** | `level-8342-gi6-candy-wrap-pull-apart-box.level.json` | 48×36 | 1728 | 7 | all | 5 | 59 | %96 | Easy |
| 54 | **Pressed Flower Bookmark Case** | `level-8344-gi6-pressed-flower-bookmark-case.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 55 | **Print Tube and Wide Cardboard Handle** | `level-8345-gi6-wall-print-tube-handle.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %96 | Easy |
| 56 | **Stitched Cloth Envelope with Wooden Button** | `level-8346-gi6-cloth-envelope-stitched-button.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %96 | Easy |
| 57 | **Gift Card** | `level-2458-gft-gift-card.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %92 | Easy |
| 58 | **Stained-Glass Window Gift** | `level-5251-gi3-stained-glass-window-gift.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %92 | Easy |
| 59 | **Porcelain Compass Route Tray** | `level-5260-gi4-porcelain-compass-route-tray.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %92 | Easy |
| 60 | **Folded Bead Bracelet and Star Clasp** | `level-6079-gi5-star-clasp-folded-bead-bracelet.level.json` | 48×36 | 1728 | 11 | all | 5 | 63 | %92 | Easy |
| 61 | **Stone Box with Three Sky Photos** | `level-8339-gi6-stone-box-three-sky-photos.level.json` | 48×36 | 1728 | 14 | all | 5 | 69 | %92 | Easy |
| 62 | **Music Box with a Seasonal Panorama** | `level-8348-gi6-music-box-seasonal-panorama.level.json` | 48×36 | 1728 | 12 | all | 6 | 73 | %92 | Easy |
| 63 | **Greeting Card** | `level-2459-gft-greeting-card.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %88 | Medium |
| 64 | **Locket** | `level-2460-gft-locket.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %88 | Medium |
| 65 | **Turn-Lens Family Photo Box** | `level-5259-gi4-turn-lens-family-photo-box.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %88 | Medium |
| 66 | **Gift Bag** | `level-2461-gft-gift-bag.level.json` | 48×48 | 2304 | 7 | all | 5 | 76 | %83 | Medium |
| 67 | **Keychain** | `level-2462-gft-keychain.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %79 | Medium |
| 68 | **Ring Box** | `level-2463-gft-ring-box.level.json` | 48×48 | 2304 | 7 | all | 5 | 68 | %79 | Medium |
| 69 | **Piggy Bank** | `level-2464-gft-piggy-bank.level.json` | 48×48 | 2304 | 7 | all | 5 | 65 | %75 | Medium |
| 70 | **Christmas Cracker** | `level-2465-gft-christmas-cracker.level.json` | 48×48 | 2304 | 7 | all | 5 | 74 | %75 | Medium |
| 71 | **Mittens** | `level-2466-gft-mittens.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %71 | Medium |
| 72 | **Perfume** | `level-2467-gft-perfume.level.json` | 48×48 | 2304 | 7 | all | 5 | 67 | %67 | Medium |
| 73 | **Music Box** | `level-2468-gft-music-box.level.json` | 48×48 | 2304 | 7 | all | 5 | 68 | %67 | Medium |
| 74 | **Advent Calendar** | `level-2469-gft-advent-calendar.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %62 | Hard |
| 75 | **Party Hat** | `level-2470-gft-party-hat.level.json` | 48×48 | 2304 | 8 | all | 5 | 65 | %58 | Hard |
| 76 | **Photo Frame** | `level-2471-gft-photo-frame.level.json` | 48×48 | 2304 | 8 | all | 5 | 64 | %58 | Hard |
| 77 | **Wrapping Paper** | `level-2472-gft-wrapping-paper.level.json` | 48×48 | 2304 | 8 | sides | 5 | 69 | %54 | Hard |
| 78 | **Framed Concert Ticket Keepsake** | `level-5244-gft-framed-concert-ticket.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %54 | Hard |
| 79 | **Jewelry Box** | `level-2473-gft-jewelry-box.level.json` | 48×48 | 2304 | 8 | all | 5 | 62 | %50 | Hard |
| 80 | **Chocolate Box** | `level-2474-gft-chocolate-box.level.json` | 48×48 | 2304 | 8 | all | 5 | 75 | %50 | Hard |
| 81 | **Snow Globe** | `level-2475-gft-snow-globe.level.json` | 48×48 | 2304 | 8 | all | 5 | 66 | %46 | Hard |
| 82 | **Gift Basket** | `level-2476-gft-gift-basket.level.json` | 48×48 | 2304 | 8 | sides | 5 | 73 | %42 | Expert |
| 83 | **Pinata** | `level-2477-gft-pinata.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %38 | Expert |
| 84 | **Matryoshka** | `level-2478-gft-matryoshka.level.json` | 48×48 | 2304 | 9 | all | 5 | 72 | %33 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Sphagnum Hyaline and Green Cells, Radiolarian Silica Skeleton,
  Coccolithophore Calcite Shields, Renal Mesangial Support around Capillaries, Pancreatic Acinar Cells and Secretory
  Granules, Stellate Pericyte around a Capillary, Lymph Node Germinal Center and Mantle, Bone Marrow Erythroblastic
  Island, Fish Gill Lamella and Capillary Network, Stinging Nettle Trichome), `LevelsToBeAdded/`'daki
  `active-theme-expansion-5/cells/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %96–%92); eski bölümlerin dosyaları ve kendi aralarındaki sıraları
  değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Plant Cell Junction and Middle Lamella, Diatom and Overlapping
  Shell Valves, Euglena Eyespot and Flagellum, Storage Cell and Central Vacuole, Two Layers of Smooth Muscle,
  Chloroplast Mosaic in a Moss Leaf, Yeast Budding Neck and Scar, Plant Cell Wall and Plasmodesma, Sensory Neuron with
  a T Junction, Adipocyte and a Peripheral Nucleus), `LevelsToBeAdded/`'daki `active-theme-expansion-6/cells/`
  paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma
  oranları %100–%88); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 84 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Red Blood Cell** | `level-2969-cell-red-blood-cell.level.json` | 48×48 | 2304 | 4 | all | 5 | 69 | %100 | Easy |
| 2 | **Two Layers of Smooth Muscle** | `level-8353-ce6-smooth-muscle-crossed-layers.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %100 | Easy |
| 3 | **Muscle Cell** | `level-2970-cell-muscle-cell.level.json` | 48×48 | 2304 | 4 | all | 5 | 69 | %96 | Easy |
| 4 | **Fat Cell** | `level-2971-cell-fat-cell.level.json` | 48×48 | 2304 | 4 | all | 5 | 62 | %96 | Easy |
| 5 | **Root Cap** | `level-3736-cell-root-cap.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 6 | **Wood Vessel Cross-Section** | `level-3737-cell-wood-vessel-section.level.json` | 48×36 | 1728 | 6 | all | 5 | 71 | %96 | Easy |
| 7 | **Pollen Tube** | `level-3738-cell-pollen-tube.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %96 | Easy |
| 8 | **Leaf Mesophyll** | `level-3739-cell-leaf-mesophyll.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %96 | Easy |
| 9 | **Goblet Cell** | `level-3740-cell-goblet-cell.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %96 | Easy |
| 10 | **Sensory Hair Cell** | `level-3741-cell-sensory-hair-cell.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %96 | Easy |
| 11 | **Schwann Cell** | `level-3743-cell-schwann-cell.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 12 | **Striped Algal Colony** | `level-3744-cell-striped-algal-colony.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 13 | **Cone Photoreceptor** | `level-5266-cell-cone-photoreceptor.level.json` | 48×36 | 1728 | 12 | all | 5 | 63 | %96 | Easy |
| 14 | **Melanocyte Branches** | `level-5267-cell-melanocyte-branches.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 15 | **Enterocyte Brush Border** | `level-5269-cell-enterocyte-brush-border.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 16 | **Hepatocyte with Lipid Droplets** | `level-5270-cell-hepatocyte-lipid-droplets.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 17 | **Cardiac Cell Junction** | `level-5272-cell-cardiac-cell-junction.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 18 | **Sieve Tube and Companion Cell** | `level-5274-cell-sieve-tube-companion.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 19 | **Spherical Volvox Colony** | `level-5275-cell-volvox-colony.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 20 | **Branching Motor Nerve Terminals** | `level-5276-ce3-motor-axon-terminal.level.json` | 48×36 | 1728 | 12 | all | 5 | 63 | %96 | Easy |
| 21 | **Star-Lobed Micrasterias Desmid** | `level-5277-ce3-micrasterias-desmid.level.json` | 48×36 | 1728 | 7 | all | 5 | 58 | %96 | Easy |
| 22 | **Rod Photoreceptor Outer Segment** | `level-5278-ce3-rod-photoreceptor.level.json` | 48×36 | 1728 | 14 | all | 5 | 73 | %96 | Easy |
| 23 | **Stellate Leaf Trichome** | `level-5279-ce3-stellate-leaf-trichome.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %96 | Easy |
| 24 | **Developing Multinucleated Myotube** | `level-5282-ce3-multinucleated-myotube.level.json` | 48×36 | 1728 | 10 | all | 5 | 59 | %96 | Easy |
| 25 | **Hair Follicle Outer Root Sheath** | `level-5284-ce3-outer-root-sheath.level.json` | 48×36 | 1728 | 12 | all | 5 | 62 | %96 | Easy |
| 26 | **Elongated Endothelial Lining** | `level-5285-ce3-endothelial-lining.level.json` | 48×36 | 1728 | 12 | all | 5 | 64 | %96 | Easy |
| 27 | **Interlocking Podocyte Foot Processes** | `level-5286-ce4-interlocking-podocyte-feet.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 28 | **Ameloblast Layer Facing Enamel** | `level-5287-ce4-enamel-facing-ameloblasts.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 29 | **Megakaryocyte and Platelet Fragments** | `level-5288-ce4-megakaryocyte-platelets.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %96 | Easy |
| 30 | **Chromoplast Clusters in Carrot Tissue** | `level-5290-ce4-carrot-chromoplast-clusters.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %96 | Easy |
| 31 | **Thick-Walled Bamboo Fibers** | `level-5292-ce4-bamboo-thick-wall-fibers.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %96 | Easy |
| 32 | **Hydathode and Leaf-Tip Droplet** | `level-5293-ce4-leaf-hydathode-droplet.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %96 | Easy |
| 33 | **Squid Chromatophore Pigment Sac** | `level-5295-ce4-squid-chromatophore-sac.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 34 | **Sphagnum Hyaline and Green Cells** | `level-6086-cl5-sphagnum-hyaline-cells.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 35 | **Radiolarian Silica Skeleton** | `level-6087-cl5-radiolarian-silica-spokes.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 36 | **Renal Mesangial Support around Capillaries** | `level-6089-cl5-renal-mesangial-support.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 37 | **Pancreatic Acinar Cells and Secretory Granules** | `level-6090-cl5-pancreatic-acinar-cluster.level.json` | 48×36 | 1728 | 10 | all | 6 | 73 | %96 | Easy |
| 38 | **Stellate Pericyte around a Capillary** | `level-6091-cl5-pericyte-around-vessel.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %96 | Easy |
| 39 | **Lymph Node Germinal Center and Mantle** | `level-6092-cl5-lymph-germinal-center.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 40 | **Fish Gill Lamella and Capillary Network** | `level-6094-cl5-fish-gill-lamella-epithelium.level.json` | 48×36 | 1728 | 9 | all | 6 | 71 | %96 | Easy |
| 41 | **Stinging Nettle Trichome** | `level-6095-cl5-stinging-nettle-trichome.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 42 | **Diatom and Overlapping Shell Valves** | `level-8350-ce6-diatom-overlapping-shell-valves.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 43 | **Euglena Eyespot and Flagellum** | `level-8351-ce6-euglena-eyespot-and-flagellum.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 44 | **Storage Cell and Central Vacuole** | `level-8352-ce6-plant-storage-central-vacuole.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 45 | **Chloroplast Mosaic in a Moss Leaf** | `level-8354-ce6-moss-leaf-chloroplast-mosaic.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %96 | Easy |
| 46 | **Plant Cell Wall and Plasmodesma** | `level-8356-ce6-plant-plasmodesma-channel.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 47 | **Sensory Neuron with a T Junction** | `level-8357-ce6-sensory-neuron-t-junction.level.json` | 48×36 | 1728 | 12 | all | 6 | 70 | %96 | Easy |
| 48 | **Adipocyte and a Peripheral Nucleus** | `level-8358-ce6-adipocyte-lipid-droplet.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 49 | **Mitochondrion** | `level-2972-cell-mitochondrion.level.json` | 48×48 | 2304 | 4 | all | 5 | 64 | %92 | Easy |
| 50 | **Osteoclast** | `level-3742-cell-osteoclast.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %92 | Easy |
| 51 | **Septate Fungal Hyphae** | `level-3745-cell-septate-fungal-hyphae.level.json` | 48×36 | 1728 | 7 | all | 5 | 66 | %92 | Easy |
| 52 | **Taste Bud Cell Cluster** | `level-5280-ce3-taste-bud-cells.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %92 | Easy |
| 53 | **Two Cell Types in a Pancreatic Islet** | `level-5283-ce3-pancreatic-islet.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %92 | Easy |
| 54 | **Raised Pollen Exine around Pores** | `level-5289-ce4-raised-pollen-exine.level.json` | 48×36 | 1728 | 13 | all | 6 | 68 | %92 | Easy |
| 55 | **Ringed Starch Grain in an Amyloplast** | `level-5291-ce4-ringed-amyloplast-grain.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %92 | Easy |
| 56 | **Collar Cell of a Sea Sponge** | `level-5294-ce4-sponge-collar-cell.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %92 | Easy |
| 57 | **Coccolithophore Calcite Shields** | `level-6088-cl5-coccolith-calcite-shields.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %92 | Easy |
| 58 | **Bone Marrow Erythroblastic Island** | `level-6093-cl5-erythroblastic-island.level.json` | 48×36 | 1728 | 13 | all | 6 | 67 | %92 | Easy |
| 59 | **Plant Cell Junction and Middle Lamella** | `level-8349-ce6-middle-lamella-plant-junction.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %92 | Easy |
| 60 | **Cell Division** | `level-2973-cell-cell-division.level.json` | 48×48 | 2304 | 4 | all | 5 | 67 | %88 | Medium |
| 61 | **Bone Cell** | `level-2974-cell-bone-cell.level.json` | 48×48 | 2304 | 4 | all | 5 | 67 | %88 | Medium |
| 62 | **Antibody-Secreting Plasma Cell** | `level-5268-cell-plasma-cell.level.json` | 48×36 | 1728 | 13 | all | 5 | 67 | %88 | Medium |
| 63 | **Branching Astrocyte** | `level-5281-ce3-branching-astrocyte.level.json` | 48×36 | 1728 | 12 | all | 5 | 75 | %88 | Medium |
| 64 | **Yeast Budding Neck and Scar** | `level-8355-ce6-yeast-budding-neck-and-scar.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %88 | Medium |
| 65 | **Diatom** | `level-2975-cell-diatom.level.json` | 48×48 | 2304 | 4 | all | 5 | 68 | %83 | Medium |
| 66 | **Onion Epidermal Vacuole** | `level-5273-cell-onion-epidermis-vacuole.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %83 | Medium |
| 67 | **Bacterium** | `level-2976-cell-bacterium.level.json` | 48×48 | 2304 | 5 | all | 5 | 72 | %79 | Medium |
| 68 | **Ciliated Cell** | `level-2977-cell-ciliated-cell.level.json` | 48×48 | 2304 | 5 | all | 5 | 72 | %79 | Medium |
| 69 | **Chloroplast** | `level-2978-cell-chloroplast.level.json` | 48×48 | 2304 | 5 | all | 5 | 72 | %75 | Medium |
| 70 | **Animal Cell** | `level-2979-cell-animal-cell.level.json` | 48×48 | 2304 | 6 | all | 5 | 62 | %71 | Medium |
| 71 | **Egg Cell** | `level-2980-cell-egg-cell.level.json` | 48×36 | 1728 | 6 | all | 5 | 55 | %71 | Medium |
| 72 | **Yeast Cell** | `level-2981-cell-yeast-cell.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %67 | Medium |
| 73 | **Neuron** | `level-2982-cell-neuron.level.json` | 48×48 | 2304 | 5 | all | 5 | 66 | %67 | Medium |
| 74 | **Cartilage Lacuna** | `level-5271-cell-cartilage-lacuna.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %67 | Medium |
| 75 | **Skin Cells** | `level-2983-cell-skin-cells.level.json` | 48×48 | 2304 | 5 | all | 5 | 69 | %62 | Hard |
| 76 | **Guard Cells** | `level-2984-cell-guard-cells.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %62 | Hard |
| 77 | **Platelets** | `level-2985-cell-platelets.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %58 | Hard |
| 78 | **Euglena** | `level-2986-cell-euglena.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %54 | Hard |
| 79 | **Amoeba** | `level-2987-cell-amoeba.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %50 | Hard |
| 80 | **Plant Cell** | `level-2988-cell-plant-cell.level.json` | 48×48 | 2304 | 7 | all | 5 | 71 | %46 | Hard |
| 81 | **Root Hair Cell** | `level-2989-cell-root-hair-cell.level.json` | 48×48 | 2304 | 6 | all | 5 | 75 | %46 | Hard |
| 82 | **White Blood Cell** | `level-2990-cell-white-blood-cell.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %42 | Expert |
| 83 | **Paramecium** | `level-2991-cell-paramecium.level.json` | 48×48 | 2304 | 7 | all | 5 | 69 | %38 | Expert |
| 84 | **Stem Cell** | `level-2992-cell-stem-cell.level.json` | 48×36 | 1728 | 5 | all | 5 | 64 | %33 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Pulmonary Valve with Three Cusps, Two Sesamoids under the Big
  Toe, Crossed Knee Cruciate Ligaments, Descending and Ascending Limbs of Henle, Oblique Section of the Eustachian
  Tube, Alveolar Sac and Capillary Network, Temporomandibular Joint and Articular Disc, Thumb Saddle Joint Contact
  Surfaces, Inferior Oblique Eye Muscle, Cerebellar Arbor Vitae), `LevelsToBeAdded/`'daki
  `active-theme-expansion-5/organs/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %96–%88); eski bölümlerin dosyaları ve kendi aralarındaki sıraları
  değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Carpal Tunnel and Tendon Bundle, Larynx with Open and Closed
  Vocal Folds, Pancreas and the Duodenal Loop, Kidney Calyces and Renal Pelvis, Mesentery Fan and Vessel Branches, Eye
  Anterior Chamber and Iris Angle, Rotator Cuff and Four Tendon Zones, Diaphragm Dome during Breathing, Jaw Joint Disc
  in Two Positions, Cochlea and Three Fluid Chambers), `LevelsToBeAdded/`'daki `active-theme-expansion-6/organs/`
  paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma
  oranları %96–%96); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 84 bölüm.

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
| 39 | **Descending and Ascending Limbs of Henle** | `level-6099-or5-henle-loop-descending-ascending.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %96 | Easy |
| 40 | **Alveolar Sac and Capillary Network** | `level-6101-or5-alveolar-sac-capillaries.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %96 | Easy |
| 41 | **Temporomandibular Joint and Articular Disc** | `level-6102-or5-jaw-joint-articular-disc.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 42 | **Thumb Saddle Joint Contact Surfaces** | `level-6103-or5-thumb-saddle-joint.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 43 | **Inferior Oblique Eye Muscle** | `level-6104-or5-inferior-oblique-eye-muscle.level.json` | 48×36 | 1728 | 13 | all | 5 | 76 | %96 | Easy |
| 44 | **Cerebellar Arbor Vitae** | `level-6105-or5-cerebellar-arbor-vitae.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %96 | Easy |
| 45 | **Carpal Tunnel and Tendon Bundle** | `level-8359-or6-carpal-tunnel-tendon-bundle.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %96 | Easy |
| 46 | **Larynx with Open and Closed Vocal Folds** | `level-8360-or6-larynx-open-and-closed.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 47 | **Pancreas and the Duodenal Loop** | `level-8361-or6-pancreas-duodenal-c-loop.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %96 | Easy |
| 48 | **Kidney Calyces and Renal Pelvis** | `level-8362-or6-kidney-calyces-renal-pelvis.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %96 | Easy |
| 49 | **Mesentery Fan and Vessel Branches** | `level-8363-or6-mesentery-fan-vessels.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %96 | Easy |
| 50 | **Eye Anterior Chamber and Iris Angle** | `level-8364-or6-eye-anterior-chamber-angle.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 51 | **Rotator Cuff and Four Tendon Zones** | `level-8365-or6-rotator-cuff-four-tendon-zones.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 52 | **Diaphragm Dome during Breathing** | `level-8366-or6-diaphragm-breathing-dome.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 53 | **Jaw Joint Disc in Two Positions** | `level-8367-or6-jaw-disc-two-mouth-positions.level.json` | 48×36 | 1728 | 8 | all | 5 | 56 | %96 | Easy |
| 54 | **Cochlea and Three Fluid Chambers** | `level-8368-or6-cochlea-three-fluid-chambers.level.json` | 48×36 | 1728 | 11 | all | 5 | 61 | %96 | Easy |
| 55 | **Small Intestine** | `level-2997-organ-small-intestine.level.json` | 48×36 | 1728 | 4 | all | 5 | 61 | %92 | Easy |
| 56 | **Skin** | `level-2998-organ-skin.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %92 | Easy |
| 57 | **Paired Frontal Sinuses** | `level-5311-or3-paired-frontal-sinuses.level.json` | 48×36 | 1728 | 13 | all | 5 | 68 | %92 | Easy |
| 58 | **Esophageal Hiatus in the Diaphragm** | `level-5315-or3-diaphragmatic-esophageal-hiatus.level.json` | 48×36 | 1728 | 13 | all | 5 | 68 | %92 | Easy |
| 59 | **Butterfly Gray Matter of the Spinal Cord** | `level-5319-or4-spinal-grey-matter-butterfly.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %92 | Easy |
| 60 | **Two Sesamoids under the Big Toe** | `level-6097-or5-hallux-two-sesamoids.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %92 | Easy |
| 61 | **Crossed Knee Cruciate Ligaments** | `level-6098-or5-knee-crossed-cruciate-ligaments.level.json` | 48×36 | 1728 | 12 | all | 6 | 74 | %92 | Easy |
| 62 | **Oblique Section of the Eustachian Tube** | `level-6100-or5-eustachian-tube-oblique-section.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %92 | Easy |
| 63 | **Large Intestine** | `level-2999-organ-large-intestine.level.json` | 48×36 | 1728 | 4 | all | 5 | 66 | %88 | Medium |
| 64 | **Gallbladder** | `level-3000-organ-gallbladder.level.json` | 48×36 | 1728 | 4 | all | 5 | 53 | %88 | Medium |
| 65 | **Parathyroid Glands** | `level-3751-organ-parathyroid-glands.level.json` | 48×36 | 1728 | 11 | all | 5 | 75 | %88 | Medium |
| 66 | **Double Pleural Line and Pleural Space** | `level-5306-or3-pleural-double-line.level.json` | 48×36 | 1728 | 11 | all | 5 | 63 | %88 | Medium |
| 67 | **Pulmonary Valve with Three Cusps** | `level-6096-or5-pulmonary-valve-three-cusps.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %88 | Medium |
| 68 | **Bladder** | `level-3001-organ-bladder.level.json` | 48×36 | 1728 | 4 | all | 5 | 60 | %83 | Medium |
| 69 | **Inner Ear** | `level-3002-organ-inner-ear.level.json` | 48×48 | 2304 | 4 | all | 5 | 71 | %79 | Medium |
| 70 | **Appendix** | `level-3003-organ-appendix.level.json` | 48×36 | 1728 | 4 | all | 5 | 69 | %75 | Medium |
| 71 | **Spinal Cord** | `level-3004-organ-spinal-cord.level.json` | 48×36 | 1728 | 4 | all | 5 | 69 | %71 | Medium |
| 72 | **Lungs and Windpipe** | `level-3005-organ-lungs.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %71 | Medium |
| 73 | **Kidneys** | `level-3006-organ-kidneys.level.json` | 48×36 | 1728 | 5 | all | 5 | 70 | %67 | Medium |
| 74 | **Spleen** | `level-3007-organ-spleen.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %62 | Hard |
| 75 | **Biceps** | `level-3008-organ-biceps.level.json` | 48×48 | 2304 | 5 | all | 5 | 61 | %62 | Hard |
| 76 | **Hip Joint Cross-Section** | `level-5304-organ-hip-joint-section.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %62 | Hard |
| 77 | **Thyroid** | `level-3009-organ-thyroid.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %58 | Hard |
| 78 | **Diaphragm** | `level-3010-organ-diaphragm.level.json` | 48×36 | 1728 | 5 | all | 5 | 66 | %54 | Hard |
| 79 | **Voice Box** | `level-3011-organ-voice-box.level.json` | 48×48 | 2304 | 5 | all | 5 | 71 | %54 | Hard |
| 80 | **Liver** | `level-3012-organ-liver.level.json` | 48×48 | 2304 | 6 | all | 5 | 75 | %50 | Hard |
| 81 | **Pancreas** | `level-3013-organ-pancreas.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %46 | Hard |
| 82 | **Molar** | `level-3014-organ-molar.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 65 | %46 | Hard |
| 83 | **Human Eye** | `level-3015-organ-eye.level.json` | 48×48 | 2304 | 6 | all | 5 | 75 | %42 | Expert |
| 84 | **Tonsils** | `level-3016-organ-tonsils.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %33 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Three-Slot Glove Box Wall Rack, Sliding Occluder Training
  Glasses, Adjustable Physio Foot Platform, Wrist Motion Angle Training Model, Raised Cable Bridge beside an ICU Bed,
  Toy X-Ray Hand Model, Pediatric Queue Number Board, Breathing Exercise Device with Three Indicators, Two-Pocket Room
  Name and Visiting Card, Radiology Apron Flat Storage Rack), `LevelsToBeAdded/`'daki
  `active-theme-expansion-5/hospital/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %96–%96); eski bölümlerin dosyaları ve kendi aralarındaki sıraları
  değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Wristband Printer and Color Bins, Pediatric Height Chart and
  Animal Slider, Two Waiting Chairs and Shaded Armrests, Ward Courtyard Window and Low Reading Bench, Ward Corridor
  with Three Guide Stripes, Supply Cabinet and Color Cards, Bedside Panel and Indicator Buttons, Ward Laundry Cart
  with Two Bags, Exam Stool with Five-Spoke Base, Rehab Parallel Bars and Floor Markings), `LevelsToBeAdded/`'daki
  `active-theme-expansion-6/hospital/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%92); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 84 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Wheelchair** | `level-3017-hosp-wheelchair.level.json` | 48×48 | 2304 | 4 | all | 5 | 71 | %100 | Easy |
| 2 | **Hospital Gown** | `level-3018-hosp-hospital-gown.level.json` | 48×36 | 1728 | 4 | all | 5 | 68 | %100 | Easy |
| 3 | **Adjustable Examination Chair** | `level-3762-hosp-adjustable-exam-chair.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %100 | Easy |
| 4 | **Fold-Out Over-Bed Meal Table** | `level-5341-hs3-fold-out-meal-table.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %100 | Easy |
| 5 | **Roll-In Shower** | `level-5343-hs3-roll-in-shower.level.json` | 48×36 | 1728 | 8 | all | 5 | 74 | %100 | Easy |
| 6 | **Pediatric Mural Corridor** | `level-5350-hp4-pediatric-mural-corridor.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %100 | Easy |
| 7 | **Exam Stool with Five-Spoke Base** | `level-8377-hp6-adjustable-exam-stool-five-spokes.level.json` | 48×36 | 1728 | 7 | all | 5 | 63 | %100 | Easy |
| 8 | **Rehab Parallel Bars and Floor Markings** | `level-8378-hp6-rehab-parallel-bars-markings.level.json` | 48×36 | 1728 | 7 | all | 5 | 71 | %100 | Easy |
| 9 | **Medical Gloves** | `level-3019-hosp-medical-gloves.level.json` | 48×48 | 2304 | 4 | all | 5 | 75 | %96 | Easy |
| 10 | **Eye Chart** | `level-3020-hosp-eye-chart.level.json` | 48×48 | 2304 | 4 | all | 5 | 69 | %96 | Easy |
| 11 | **Ultrasound Cart** | `level-3757-hosp-ultrasound-cart.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 12 | **Rolling Privacy Screen** | `level-3758-hosp-rolling-privacy-screen.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %96 | Easy |
| 13 | **Suture Tray** | `level-3759-hosp-suture-tray.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 14 | **Digital Platform Scale** | `level-3761-hosp-digital-scale-platform.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 15 | **CT Scanner Ring** | `level-3763-hosp-ct-scanner-ring.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 16 | **Infant Length Measuring Board** | `level-5330-hosp-infant-length-board.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 17 | **Portable Ventilator** | `level-5331-hosp-portable-ventilator.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 18 | **Gait Therapy Parallel Bars** | `level-5332-hosp-gait-therapy-parallel-bars.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %96 | Easy |
| 19 | **Maternity Bassinet Cart** | `level-5333-hosp-maternity-bassinet-cart.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 20 | **Hospital Garden Therapy Path** | `level-5335-hosp-hospital-garden-therapy-path.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 21 | **Stretcher Elevator** | `level-5336-hs3-stretcher-elevator.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 22 | **Tilting Magnetic Rehab Board** | `level-5337-hs3-bedside-rehab-board.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 23 | **Height-Sorted Crutch Rack** | `level-5338-hs3-height-sorted-crutches.level.json` | 48×36 | 1728 | 8 | all | 5 | 60 | %96 | Easy |
| 24 | **Daylight Ceiling Panel** | `level-5339-hs3-daylight-ceiling-panel.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %96 | Easy |
| 25 | **Pediatric Bead Play Wall** | `level-5340-hs3-bead-play-wall.level.json` | 48×36 | 1728 | 13 | all | 5 | 65 | %96 | Easy |
| 26 | **Prosthetic Fitting Platform** | `level-5345-hs3-prosthetic-fitting-platform.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %96 | Easy |
| 27 | **Accordion-Base Exam Table** | `level-5346-hp4-accordion-exam-table.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %96 | Easy |
| 28 | **Bedside Pitcher and Cup Stand** | `level-5347-hp4-pitcher-and-cup-stand.level.json` | 48×36 | 1728 | 7 | all | 5 | 60 | %96 | Easy |
| 29 | **Companion Chair Unfolding into a Daybed** | `level-5349-hp4-companion-chair-daybed.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 30 | **Transparent Teaching Joint Models Box** | `level-5351-hp4-joint-models-display-box.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 31 | **Adjustable Wrist Orthosis Model** | `level-5352-hp4-adjustable-wrist-orthosis-model.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 32 | **Transfer Platform Height Indicator** | `level-5353-hp4-transfer-platform-height-indicator.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %96 | Easy |
| 33 | **Touchless Hallway Bin** | `level-5354-hp4-touchless-hallway-bin.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 34 | **Visitor Meeting Corner** | `level-5355-hp4-visitor-meeting-corner.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 35 | **Three-Slot Glove Box Wall Rack** | `level-6106-hp5-three-glove-box-wall-rack.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 36 | **Sliding Occluder Training Glasses** | `level-6107-hp5-sliding-eye-occluder-frame.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 37 | **Adjustable Physio Foot Platform** | `level-6108-hp5-adjustable-rehab-foot-platform.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 38 | **Wrist Motion Angle Training Model** | `level-6109-hp5-wrist-angle-training-model.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %96 | Easy |
| 39 | **Raised Cable Bridge beside an ICU Bed** | `level-6110-hp5-icu-raised-plastic-cable-bridge.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 40 | **Toy X-Ray Hand Model** | `level-6111-hp5-toy-xray-hand-model.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %96 | Easy |
| 41 | **Pediatric Queue Number Board** | `level-6112-hp5-pediatric-color-queue-board.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 42 | **Breathing Exercise Device with Three Indicators** | `level-6113-hp5-three-ball-breathing-device.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 43 | **Two-Pocket Room Name and Visiting Card** | `level-6114-hp5-room-name-visit-card-holder.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 44 | **Radiology Apron Flat Storage Rack** | `level-6115-hp5-radiology-flat-apron-rack.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %96 | Easy |
| 45 | **Wristband Printer and Color Bins** | `level-8369-hp6-wristband-label-printer-stand.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %96 | Easy |
| 46 | **Pediatric Height Chart and Animal Slider** | `level-8370-hp6-pediatric-animal-height-marker.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 47 | **Two Waiting Chairs and Shaded Armrests** | `level-8371-hp6-two-waiting-chairs-armrests.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 48 | **Ward Courtyard Window and Low Reading Bench** | `level-8372-hp6-courtyard-window-reading-bench.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 49 | **Ward Corridor with Three Guide Stripes** | `level-8373-hp6-three-way-corridor-guidance-stripes.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %96 | Easy |
| 50 | **Supply Cabinet and Color Cards** | `level-8374-hp6-sterile-supply-cabinet-color-cards.level.json` | 48×36 | 1728 | 13 | all | 5 | 70 | %96 | Easy |
| 51 | **Ward Laundry Cart with Two Bags** | `level-8376-hp6-ward-laundry-cart-two-bags.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 52 | **Walking Frame** | `level-3021-hosp-walking-frame.level.json` | 48×48 | 2304 | 4 | all | 5 | 63 | %92 | Easy |
| 53 | **Sterile Transport Case** | `level-3764-hosp-sterile-transport-case.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %92 | Easy |
| 54 | **Color Triage Wayfinding Board** | `level-5327-hosp-color-triage-wayfinding.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %92 | Easy |
| 55 | **Surgical Cap Cabinet** | `level-5329-hosp-scrub-cap-cabinet.level.json` | 48×36 | 1728 | 15 | all | 5 | 67 | %92 | Easy |
| 56 | **Ceiling-Rail Patient Lift Sling** | `level-5342-hs3-ceiling-patient-lift.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %92 | Easy |
| 57 | **Handwashing Pictogram Wall** | `level-5344-hs3-handwashing-wall.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %92 | Easy |
| 58 | **Two-Height Reception Counter** | `level-5348-hp4-two-height-reception-desk.level.json` | 48×36 | 1728 | 8 | all | 6 | 72 | %92 | Easy |
| 59 | **Bedside Panel and Indicator Buttons** | `level-8375-hp6-bedside-panel-indicator-row.level.json` | 48×36 | 1728 | 11 | all | 5 | 59 | %92 | Easy |
| 60 | **Helipad** | `level-3022-hosp-helipad.level.json` | 48×36 | 1728 | 4 | all | 5 | 56 | %88 | Medium |
| 61 | **Audiometry Booth** | `level-3760-hosp-audiometry-booth.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %88 | Medium |
| 62 | **Bedside Call Button** | `level-5328-hosp-bedside-call-button.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %88 | Medium |
| 63 | **First Aid Kit** | `level-3023-hosp-first-aid-kit.level.json` | 48×48 | 2304 | 5 | all | 5 | 70 | %83 | Medium |
| 64 | **Pulse Oximeter** | `level-3756-hosp-pulse-oximeter.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %83 | Medium |
| 65 | **Medicine Bottle** | `level-3024-hosp-medicine-bottle.level.json` | 48×36 | 1728 | 5 | all | 5 | 64 | %79 | Medium |
| 66 | **Surgical Mask** | `level-3025-hosp-surgical-mask.level.json` | 48×48 | 2304 | 5 | all | 5 | 74 | %79 | Medium |
| 67 | **Isolation Room Observation Window** | `level-3765-hosp-isolation-room-observation-window.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %79 | Medium |
| 68 | **Operating Lamp** | `level-3026-hosp-operating-lamp.level.json` | 48×36 | 1728 | 5 | all | 5 | 68 | %75 | Medium |
| 69 | **Medicine Drawer Cart** | `level-5326-hosp-medicine-drawer-cart.level.json` | 48×36 | 1728 | 13 | all | 5 | 70 | %75 | Medium |
| 70 | **Blood Bag** | `level-3027-hosp-blood-bag.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %71 | Medium |
| 71 | **Reflex Hammer** | `level-3028-hosp-reflex-hammer.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %71 | Medium |
| 72 | **Blood Pressure Cuff** | `level-3029-hosp-blood-pressure-cuff.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %67 | Medium |
| 73 | **Specimen Drop-Off Window** | `level-5334-hosp-specimen-dropoff-window.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %67 | Medium |
| 74 | **Hospital Bed** | `level-3030-hosp-hospital-bed.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %62 | Hard |
| 75 | **Stretcher** | `level-3031-hosp-stretcher.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %62 | Hard |
| 76 | **Drip Stand** | `level-3032-hosp-drip-stand.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %58 | Hard |
| 77 | **Heart Monitor** | `level-3033-hosp-heart-monitor.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %54 | Hard |
| 78 | **Scalpel** | `level-3034-hosp-scalpel.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %54 | Hard |
| 79 | **Plaster Cast** | `level-3035-hosp-plaster-cast.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %50 | Hard |
| 80 | **Arm Sling** | `level-3036-hosp-arm-sling.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %46 | Hard |
| 81 | **Oxygen Tank** | `level-3037-hosp-oxygen-tank.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %46 | Hard |
| 82 | **Defibrillator** | `level-3038-hosp-defibrillator.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %42 | Expert |
| 83 | **Baby Incubator** | `level-3039-hosp-baby-incubator.level.json` | 48×48 | 2304 | 6 | all | 5 | 74 | %38 | Expert |
| 84 | **MRI Scanner** | `level-3040-hosp-mri-scanner.level.json` | 48×48 | 2304 | 6 | all | 5 | 58 | %33 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Classroom Spring Extension Demonstration, Teacher Wheel with
  Clock and Fractions, Fold-Out Color Matching Foil, Separable Earth-Layer Halves, Clay Tablet Impression in Sand,
  Paper Pointer Tracing a Vibration, Daily Homework Cubbies, Two L-Shaped Art Viewfinder Cards, Three Object
  Silhouette Memory Cards, Tabletop Water Cycle Model), `LevelsToBeAdded/`'daki `active-theme-expansion-5/school/`
  paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma
  oranları %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Classroom Cubby and Backpack Hook, Magnetic Coastline
  Template, Two Thermal Expansion Models, School Rain Gauge and Record Card, Four Rows of Sliding Task Cards, Portable
  Stage and Interlocking Stairs, Pinned Drawing on a Rail, Rotating Picture and Word Board, Fold-Out Study Desk
  Divider, Ceramics Class and Three Clay Impressions), `LevelsToBeAdded/`'daki `active-theme-expansion-6/school/`
  paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma
  oranları %100–%88); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 84 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Ruler** | `level-3041-school-ruler.level.json` | 48×48 | 2304 | 4 | all | 5 | 68 | %100 | Easy |
| 2 | **Paper and Scissors Stand** | `level-3771-school-paper-and-scissors-stand.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %100 | Easy |
| 3 | **Three-Filter Shadow Screen** | `level-5369-sh3-color-filter-shadow-screen.level.json` | 48×36 | 1728 | 10 | all | 5 | 75 | %100 | Easy |
| 4 | **Paper Strip Wind Gauge** | `level-5382-sh4-paper-strip-wind-gauge.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %100 | Easy |
| 5 | **Clay Tablet Impression in Sand** | `level-6120-ss5-clay-tablet-sand-relief.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %100 | Easy |
| 6 | **Portable Stage and Interlocking Stairs** | `level-8384-sh6-portable-stage-interlocking-steps.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %100 | Easy |
| 7 | **Protractor** | `level-3042-school-protractor.level.json` | 48×48 | 2304 | 4 | all | 5 | 70 | %96 | Easy |
| 8 | **Set Square** | `level-3043-school-set-square.level.json` | 48×48 | 2304 | 4 | all | 5 | 68 | %96 | Easy |
| 9 | **Bead Abacus** | `level-3766-school-bead-abacus.level.json` | 48×36 | 1728 | 9 | all | 5 | 60 | %96 | Easy |
| 10 | **Chalk Box** | `level-3767-school-chalk-box.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 11 | **Rotating Letter Wheel** | `level-3768-school-rotating-letter-wheel.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %96 | Easy |
| 12 | **Half-Open Classroom Blinds** | `level-3769-school-half-open-classroom-blinds.level.json` | 48×36 | 1728 | 10 | all | 5 | 75 | %96 | Easy |
| 13 | **Classroom Reading Rug** | `level-3772-school-classroom-reading-rug.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 14 | **Felt Board Shapes** | `level-3773-school-felt-board-shapes.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 15 | **Music Classroom Note Board** | `level-3775-school-music-class-note-board.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 16 | **Clear Place-Value Blocks** | `level-5356-school-clear-place-value-blocks.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 17 | **Paper Punch Filing Corner** | `level-5357-school-paper-punch-filing-corner.level.json` | 48×36 | 1728 | 11 | all | 5 | 60 | %96 | Easy |
| 18 | **Rotating Earth Globe** | `level-5358-school-rotating-earth-globe.level.json` | 48×36 | 1728 | 10 | all | 5 | 76 | %96 | Easy |
| 19 | **Classroom Door Name Strip** | `level-5359-school-classroom-door-name-strip.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 20 | **Science Class Circuit Board** | `level-5361-school-science-class-circuit-board.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 21 | **Read-Aloud Sound Cards** | `level-5362-school-read-aloud-sound-cards.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 22 | **Art Class Drying Rack** | `level-5363-school-art-class-drying-rack.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 23 | **Garden Plant Journal Stand** | `level-5365-school-garden-plant-journal-stand.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %96 | Easy |
| 24 | **Chalk Dust Trough Cross Section** | `level-5366-sh3-chalk-dust-trough.level.json` | 48×36 | 1728 | 8 | all | 5 | 75 | %96 | Easy |
| 25 | **Sliding Colored Reading Ruler** | `level-5367-sh3-sliding-reading-ruler.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 26 | **Embossed Plaque Rubbings** | `level-5368-sh3-embossed-plaque-rubbings.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 27 | **Fountain-Pen Ink Chromatography** | `level-5370-sh3-paper-ink-chromatography.level.json` | 48×36 | 1728 | 14 | all | 5 | 66 | %96 | Easy |
| 28 | **Magnetic Map Puzzle Board** | `level-5372-sh3-magnetic-map-puzzle.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 29 | **Tabletop Pulley Demonstration** | `level-5373-sh3-tabletop-pulley.level.json` | 48×36 | 1728 | 13 | all | 5 | 60 | %96 | Easy |
| 30 | **Punctuation Tokens Between Word Cards** | `level-5375-sh3-punctuation-tokens.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 31 | **Tilted Prism Light Path** | `level-5376-sh4-angled-prism-light-path.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 32 | **Folding Classroom Discussion Table** | `level-5377-sh4-folding-discussion-table.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 33 | **Two-Color Attendance Magnets** | `level-5378-sh4-semicircle-attendance-magnets.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %96 | Easy |
| 34 | **Coding Class Forward-and-Turn Path** | `level-5379-sh4-coding-turn-tile-path.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 35 | **Stacked Transparent Soil Profile** | `level-5380-sh4-stacked-soil-profile-containers.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %96 | Easy |
| 36 | **Magnetic Sentence-Part Strip** | `level-5381-sh4-magnetic-sentence-strip.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 37 | **Water Level Demonstration Bottle** | `level-5383-sh4-pierced-water-pressure-bottle.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 38 | **Accessible School Stairwell Map** | `level-5384-sh4-accessible-school-floor-map.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %96 | Easy |
| 39 | **Adjustable Wide-Grip Art Brush** | `level-5385-sh4-wide-grip-adjustable-brush.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 40 | **Classroom Spring Extension Demonstration** | `level-6116-ss5-two-weights-spring-demo.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %96 | Easy |
| 41 | **Teacher Wheel with Clock and Fractions** | `level-6117-ss5-clock-and-fraction-wheel.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 42 | **Fold-Out Color Matching Foil** | `level-6118-ss5-curved-color-matching-foil.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 43 | **Separable Earth-Layer Halves** | `level-6119-ss5-earth-model-separable-halves.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 44 | **Paper Pointer Tracing a Vibration** | `level-6121-ss5-swinging-paper-trace-card.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %96 | Easy |
| 45 | **Daily Homework Cubbies** | `level-6122-ss5-daily-name-homework-cubbies.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 46 | **Two L-Shaped Art Viewfinder Cards** | `level-6123-ss5-two-l-card-viewfinder.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 47 | **Three Object Silhouette Memory Cards** | `level-6124-ss5-classroom-memory-silhouette-cards.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 48 | **Tabletop Water Cycle Model** | `level-6125-ss5-tabletop-water-cycle-model.level.json` | 48×36 | 1728 | 9 | all | 5 | 60 | %96 | Easy |
| 49 | **Magnetic Coastline Template** | `level-8380-sh6-magnetic-coastline-template.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %96 | Easy |
| 50 | **Two Thermal Expansion Models** | `level-8381-sh6-two-thermal-expansion-models.level.json` | 48×36 | 1728 | 13 | all | 5 | 67 | %96 | Easy |
| 51 | **School Rain Gauge and Record Card** | `level-8382-sh6-school-rain-gauge-record-card.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 52 | **Four Rows of Sliding Task Cards** | `level-8383-sh6-sliding-classroom-task-cards.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 53 | **Pinned Drawing on a Rail** | `level-8385-sh6-pinned-student-drawing-sliding-down.level.json` | 48×36 | 1728 | 9 | all | 5 | 57 | %96 | Easy |
| 54 | **Rotating Picture and Word Board** | `level-8386-sh6-rotating-picture-word-board.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 55 | **Fold-Out Study Desk Divider** | `level-8387-sh6-folding-desk-privacy-panels.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 56 | **Ceramics Class and Three Clay Impressions** | `level-8388-sh6-clay-impressions-ceramics-class.level.json` | 48×36 | 1728 | 7 | all | 5 | 63 | %96 | Easy |
| 57 | **Glue Stick** | `level-3044-school-glue-stick.level.json` | 48×48 | 2304 | 4 | all | 5 | 69 | %92 | Easy |
| 58 | **Class Calendar Pockets** | `level-3770-school-class-calendar-pockets.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %92 | Easy |
| 59 | **Rolling Paper Theatre Script** | `level-5371-sh3-scroll-paper-theatre.level.json` | 48×36 | 1728 | 12 | all | 5 | 63 | %92 | Easy |
| 60 | **Hanging Gym Mat Rack** | `level-5374-sh3-gym-mat-rack.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %92 | Easy |
| 61 | **Gold Star** | `level-3045-school-gold-star.level.json` | 48×48 | 2304 | 4 | all | 5 | 66 | %88 | Medium |
| 62 | **Chalkboard** | `level-3046-school-chalkboard.level.json` | 48×48 | 2304 | 5 | all | 5 | 61 | %88 | Medium |
| 63 | **Classroom Cubby and Backpack Hook** | `level-8379-sh6-classroom-cubby-and-backpack.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %88 | Medium |
| 64 | **School Bell** | `level-3047-school-school-bell.level.json` | 48×48 | 2304 | 5 | all | 5 | 75 | %83 | Medium |
| 65 | **Eraser** | `level-3048-school-eraser.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %79 | Medium |
| 66 | **Lunch Box** | `level-3049-school-lunch-box.level.json` | 48×48 | 2304 | 5 | all | 5 | 63 | %79 | Medium |
| 67 | **Water Bottle** | `level-3050-school-water-bottle.level.json` | 48×48 | 2304 | 5 | all | 5 | 74 | %75 | Medium |
| 68 | **Paper Fraction Strips** | `level-5360-school-paper-fraction-strips.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %75 | Medium |
| 69 | **Ring Binder** | `level-3051-school-ring-binder.level.json` | 48×48 | 2304 | 5 | all | 5 | 62 | %71 | Medium |
| 70 | **Stapler** | `level-3052-school-stapler.level.json` | 48×48 | 2304 | 5 | all | 5 | 61 | %71 | Medium |
| 71 | **Hopscotch** | `level-3053-school-hopscotch.level.json` | 48×48 | 2304 | 5 | all | 5 | 74 | %67 | Medium |
| 72 | **Audio Attendance Chart** | `level-3774-school-audio-attendance-chart.level.json` | 48×36 | 1728 | 12 | all | 5 | 65 | %67 | Medium |
| 73 | **Class Group Duty Board** | `level-5364-school-class-group-duty-board.level.json` | 48×36 | 1728 | 13 | all | 5 | 66 | %67 | Medium |
| 74 | **Beaker** | `level-3054-school-beaker.level.json` | 48×48 | 2304 | 5 | all | 5 | 69 | %62 | Hard |
| 75 | **School Desk** | `level-3055-school-school-desk.level.json` | 48×48 | 2304 | 6 | all | 5 | 60 | %62 | Hard |
| 76 | **Pencil Case** | `level-3056-school-pencil-case.level.json` | 48×48 | 2304 | 6 | all | 5 | 73 | %58 | Hard |
| 77 | **Pencil Sharpener** | `level-3057-school-pencil-sharpener.level.json` | 48×36 | 1728 | 6 | all | 5 | 61 | %54 | Hard |
| 78 | **Locker** | `level-3058-school-locker.level.json` | 48×36 | 1728 | 6 | all | 5 | 72 | %54 | Hard |
| 79 | **Exercise Book** | `level-3059-school-exercise-book.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %50 | Hard |
| 80 | **Paint Palette** | `level-3060-school-paint-palette.level.json` | 48×48 | 2304 | 6 | all | 5 | 75 | %46 | Hard |
| 81 | **Easel** | `level-3061-school-easel.level.json` | 48×48 | 2304 | 6 | all | 5 | 75 | %46 | Hard |
| 82 | **Bookcase** | `level-3062-school-bookcase.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %42 | Expert |
| 83 | **Report Card** | `level-3063-school-report-card.level.json` | 48×48 | 2304 | 6 | all | 5 | 73 | %38 | Expert |
| 84 | **Flagpole** | `level-3064-school-flagpole.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %33 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Four-Square Field Ecology Quadrat, Adjustable Campus Sketch
  Stand, Three-Story Structural Vibration Model, Headphones and Frequency Lesson Chart, Campus Workshop Tool Loan
  Boxes, Architecture Studio Solar Shadow Model, Nested Shared Presentation File Racks, Folding Field Rain Cover and
  Notebook Desk, Historic Audio Route Classroom Map, Two-Layer Bend Test in a Clear Form), `LevelsToBeAdded/`'daki
  `active-theme-expansion-5/university/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%92); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Experimental Forest and Diameter Tags, Archaeology Sample
  Windows and Grid Strings, Model Bridge and Center Load, Student Club Stalls in the Courtyard, Course Registration
  and Two Queues, Campus Radio and Round Microphone, Geology Thin Sections and Lightbox, Flat Files for Fine Arts
  Paper, Lecture Hall Stairs and Central Stage, Residence Study Tables around a Courtyard), `LevelsToBeAdded/`'daki
  `active-theme-expansion-6/university/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 84 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Thesis** | `level-3065-uni-thesis.level.json` | 48×48 | 2304 | 4 | all | 5 | 69 | %100 | Easy |
| 2 | **Graduation Gown** | `level-3066-uni-graduation-gown.level.json` | 48×36 | 1728 | 5 | all | 5 | 71 | %100 | Easy |
| 3 | **Filming Room Directional Tape** | `level-5399-un3-filming-room-floor-tape.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %100 | Easy |
| 4 | **Three-Panel Campus Poster Table** | `level-5407-un4-three-panel-square-poster-table.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %100 | Easy |
| 5 | **Right-Angle Rock Sample Case** | `level-5410-un4-rock-sample-teaching-case.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %100 | Easy |
| 6 | **Nested Shared Presentation File Racks** | `level-6132-un5-nested-shared-presentation-racks.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %100 | Easy |
| 7 | **Folding Field Rain Cover and Notebook Desk** | `level-6133-un5-field-study-rain-cover.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %100 | Easy |
| 8 | **Model Bridge and Center Load** | `level-8391-uv6-model-bridge-test-bench.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %100 | Easy |
| 9 | **Student Club Stalls in the Courtyard** | `level-8392-uv6-student-club-courtyard-stalls.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %100 | Easy |
| 10 | **Course Registration and Two Queues** | `level-8393-uv6-course-registration-two-queues.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %100 | Easy |
| 11 | **Flat Files for Fine Arts Paper** | `level-8396-uv6-fine-arts-flat-file-drawers.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %100 | Easy |
| 12 | **Laurel Wreath** | `level-3067-uni-laurel-wreath.level.json` | 48×36 | 1728 | 4 | all | 5 | 63 | %96 | Easy |
| 13 | **Diploma** | `level-3068-uni-diploma.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %96 | Easy |
| 14 | **Specimen Transport Cart** | `level-3776-uni-specimen-transport-cart.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 15 | **Seminar Seating Plan** | `level-3777-uni-seminar-seating-plan.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 16 | **Campus Direction Board** | `level-3778-uni-campus-direction-board.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 17 | **Student Society Poster** | `level-3780-uni-student-society-poster.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 18 | **Greenhouse Data Panel** | `level-3781-uni-greenhouse-data-panel.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 19 | **Workshop Laser Table** | `level-3782-uni-workshop-laser-table.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %96 | Easy |
| 20 | **Campus Rainwater Plan** | `level-3783-uni-campus-rainwater-plan.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 21 | **Campus Exhibition Corridor** | `level-3785-uni-campus-exhibition-corridor.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 22 | **Plant Specimen Drying Press** | `level-5387-uni-plant-specimen-press.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 23 | **Campus Radio Booth** | `level-5388-uni-campus-radio-booth.level.json` | 48×36 | 1728 | 13 | all | 5 | 66 | %96 | Easy |
| 24 | **Architecture Studio Section Model** | `level-5390-uni-architecture-studio-section-model.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 25 | **Campus Shuttle Stop** | `level-5392-uni-campus-shuttle-stop.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 26 | **Exchange Program Notice Table** | `level-5394-uni-exchange-program-notice-table.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 27 | **Fold-Away Lecture Seat Tablet** | `level-5396-un3-fold-away-lecture-tablet.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 28 | **Archaeology Finds Bag Grid** | `level-5397-un3-archaeology-bag-grid.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %96 | Easy |
| 29 | **Miniature Engineering Wind Tunnel** | `level-5398-un3-miniature-wind-tunnel.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 30 | **Anechoic Wedge Chamber** | `level-5400-un3-anechoic-wedge-chamber.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %96 | Easy |
| 31 | **Design School Material Sample Fan** | `level-5401-un3-material-sample-fan.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 32 | **Communal Campus Kitchen Island** | `level-5402-un3-communal-kitchen-island.level.json` | 48×36 | 1728 | 9 | all | 5 | 62 | %96 | Easy |
| 33 | **Stage Lighting Rail Model** | `level-5403-un3-stage-lighting-rail-model.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %96 | Easy |
| 34 | **Measured Study Garden Plot** | `level-5404-un3-measured-garden-plot.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 35 | **Color-Coded Elective Timetable** | `level-5405-un3-elective-timetable.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 36 | **Wall of Rolled Campus Plans** | `level-5408-un4-rolled-plans-wall-tubes.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %96 | Easy |
| 37 | **Sliding Slope Geology Model** | `level-5409-un4-geology-sliding-slope-model.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 38 | **Acoustic Diffuser Sample Shapes** | `level-5411-un4-acoustic-diffuser-samples.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 39 | **Portable Terrace Teaching Board Lock** | `level-5412-un4-portable-board-terrace-lock.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 40 | **Campus Clubs Notice Prism** | `level-5413-un4-campus-club-notice-prism.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %96 | Easy |
| 41 | **Accessible Lecture Hall Side Route** | `level-5414-un4-accessible-lecture-side-route.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 42 | **Virtual Studio Camera Booth Section** | `level-5415-un4-virtual-studio-camera-booth.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 43 | **Four-Square Field Ecology Quadrat** | `level-6126-un5-ecology-four-square-quadrat.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %96 | Easy |
| 44 | **Adjustable Campus Sketch Stand** | `level-6127-un5-adjustable-campus-sketch-stand.level.json` | 48×36 | 1728 | 9 | all | 5 | 58 | %96 | Easy |
| 45 | **Headphones and Frequency Lesson Chart** | `level-6129-un5-hearing-frequency-teaching-chart.level.json` | 48×36 | 1728 | 7 | all | 5 | 67 | %96 | Easy |
| 46 | **Campus Workshop Tool Loan Boxes** | `level-6130-un5-campus-tool-loan-boxes.level.json` | 48×36 | 1728 | 11 | all | 5 | 62 | %96 | Easy |
| 47 | **Architecture Studio Solar Shadow Model** | `level-6131-un5-architecture-solar-shadow-dome.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %96 | Easy |
| 48 | **Historic Audio Route Classroom Map** | `level-6134-un5-audio-history-route-map.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 49 | **Two-Layer Bend Test in a Clear Form** | `level-6135-un5-layered-sample-bend-mold.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 50 | **Experimental Forest and Diameter Tags** | `level-8389-uv6-experimental-forest-diameter-tags.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %96 | Easy |
| 51 | **Archaeology Sample Windows and Grid Strings** | `level-8390-uv6-archaeology-sample-grid-strings.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %96 | Easy |
| 52 | **Campus Radio and Round Microphone** | `level-8394-uv6-campus-radio-window-microphone.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %96 | Easy |
| 53 | **Geology Thin Sections and Lightbox** | `level-8395-uv6-geology-thin-section-slide-rack.level.json` | 48×36 | 1728 | 13 | all | 5 | 71 | %96 | Easy |
| 54 | **Lecture Hall Stairs and Central Stage** | `level-8397-uv6-lecture-hall-symmetric-stairs.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %96 | Easy |
| 55 | **Residence Study Tables around a Courtyard** | `level-8398-uv6-residence-curved-study-tables.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 56 | **Lecture Hall** | `level-3069-uni-lecture-hall.level.json` | 48×48 | 2304 | 5 | all | 5 | 62 | %92 | Easy |
| 57 | **Geology Field Bag** | `level-3784-uni-geology-field-bag.level.json` | 48×36 | 1728 | 13 | all | 5 | 65 | %92 | Easy |
| 58 | **Student Project Fair Booth** | `level-5391-uni-student-project-fair-booth.level.json` | 48×36 | 1728 | 14 | all | 5 | 73 | %92 | Easy |
| 59 | **Registration Week Queue Kiosk** | `level-5393-uni-registration-queue-kiosk.level.json` | 48×36 | 1728 | 11 | all | 5 | 60 | %92 | Easy |
| 60 | **Three-Story Structural Vibration Model** | `level-6128-un5-three-story-vibration-tower.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %92 | Easy |
| 61 | **Erlenmeyer Flask** | `level-3070-uni-erlenmeyer-flask.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %88 | Medium |
| 62 | **Bike Rack** | `level-3071-uni-bike-rack.level.json` | 48×48 | 2304 | 5 | all | 5 | 57 | %88 | Medium |
| 63 | **Modular Campus Library Seating** | `level-5406-un4-modular-campus-library-seating.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %88 | Medium |
| 64 | **University Crest** | `level-3072-uni-university-crest.level.json` | 48×48 | 2304 | 5 | all | 5 | 66 | %83 | Medium |
| 65 | **Thesis Defense Table** | `level-5386-uni-thesis-defense-table.level.json` | 48×36 | 1728 | 12 | all | 5 | 63 | %83 | Medium |
| 66 | **Campus Gate** | `level-3073-uni-campus-gate.level.json` | 48×48 | 2304 | 6 | all | 5 | 74 | %79 | Medium |
| 67 | **Lab Cabinet Booking Screen** | `level-5389-uni-lab-cabinet-booking-screen.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %79 | Medium |
| 68 | **Graduation Procession Route Sign** | `level-5395-uni-graduation-procession-route-sign.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %79 | Medium |
| 69 | **College Pennant** | `level-3074-uni-college-pennant.level.json` | 48×36 | 1728 | 5 | all | 5 | 69 | %75 | Medium |
| 70 | **Pipette** | `level-3075-uni-pipette.level.json` | 48×36 | 1728 | 6 | all | 5 | 62 | %75 | Medium |
| 71 | **Lanyard** | `level-3076-uni-lanyard.level.json` | 48×36 | 1728 | 5 | all | 5 | 63 | %71 | Medium |
| 72 | **Lectern** | `level-3077-uni-lectern.level.json` | 48×36 | 1728 | 6 | all | 5 | 60 | %71 | Medium |
| 73 | **Dormitory** | `level-3078-uni-dormitory.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %67 | Medium |
| 74 | **Bunsen Burner** | `level-3079-uni-bunsen-burner.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %67 | Medium |
| 75 | **Student ID Card** | `level-3080-uni-student-id-card.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %62 | Hard |
| 76 | **Molecule Model** | `level-3081-uni-molecule-model.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %58 | Hard |
| 77 | **Projector Screen** | `level-3082-uni-projector-screen.level.json` | 48×36 | 1728 | 6 | all | 5 | 62 | %54 | Hard |
| 78 | **Desk Lamp** | `level-3083-uni-desk-lamp.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 71 | %54 | Hard |
| 79 | **Scientific Calculator** | `level-3084-uni-scientific-calculator.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %50 | Hard |
| 80 | **Whiteboard** | `level-3085-uni-whiteboard.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %46 | Hard |
| 81 | **Campus Map** | `level-3086-uni-campus-map.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %46 | Hard |
| 82 | **Periodic Table** | `level-3087-uni-periodic-table.level.json` | 48×48 | 2304 | 6 | all | 5 | 63 | %38 | Expert |
| 83 | **Noticeboard** | `level-3088-uni-noticeboard.level.json` | 48×48 | 2304 | 6 | all | 5 | 61 | %33 | Expert |
| 84 | **Observatory Dome Console** | `level-3779-uni-observatory-dome-console.level.json` | 48×36 | 1728 | 10 | all | 5 | 59 | %8 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Ceramic Glaze Dipping Line, Circular Cord Braider with
  Bobbins, Carton Divider Grid Inserter, Glass Bottle Annealing Tunnel, Optical Glass Sorting Gate, Vertical Hose
  Extrusion Cooling Bath, Film Web Guide with Three Edge Sensors, Double-Groove Carton Creasing Rollers, Vibrating
  Screen for Foundry Sand, Bakery Tray Turnover Hook), `LevelsToBeAdded/`'daki `active-theme-expansion-5/factory/`
  paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma
  oranları %100–%92); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Rubber Sheet through De-Airing Rollers, Chocolate Enrober and
  Twin Curtains, Paper Pulp on a Draining Mesh, Float Glass on a Molten Tin Bath, Ceramics on a Sintering Tray, Cold
  Wire Drawing through Three Dies, Tin Can Seam and Roller Table, Pallet Inspection between Light Gates, Glass Line
  and Air-Cushion Nozzles, Oil-Water Separator and Single Baffle), `LevelsToBeAdded/`'daki
  `active-theme-expansion-6/factory/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%92); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 84 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Conveyor Belt** | `level-3089-fac-conveyor-belt.level.json` | 48×36 | 1728 | 5 | all | 5 | 69 | %100 | Easy |
| 2 | **Belt Sanding Station** | `level-5422-fac-belt-sanding-station.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %100 | Easy |
| 3 | **Three Rollers over Layered Sheet** | `level-5445-fa4-three-rolling-mill-rollers.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %100 | Easy |
| 4 | **Optical Glass Sorting Gate** | `level-6140-fa5-optical-glass-sorting-gate.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %100 | Easy |
| 5 | **Double-Groove Carton Creasing Rollers** | `level-6143-fa5-double-groove-carton-creasing.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %100 | Easy |
| 6 | **Paper Pulp on a Draining Mesh** | `level-8401-fa6-paper-pulp-draining-mesh.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %100 | Easy |
| 7 | **Pallet Jack** | `level-3090-fac-pallet-jack.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %96 | Easy |
| 8 | **Oil Can** | `level-3091-fac-oil-can.level.json` | 48×48 | 2304 | 5 | all | 5 | 66 | %96 | Easy |
| 9 | **Foam Cutting Bench** | `level-3786-fac-foam-cutting-bench.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 10 | **Transparent Mold Chamber** | `level-3788-fac-transparent-mold-chamber.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 11 | **Paint-Line Hangers** | `level-3789-fac-paint-line-hangers.level.json` | 48×36 | 1728 | 13 | all | 5 | 67 | %96 | Easy |
| 12 | **Stamping Die** | `level-3790-fac-stamping-die.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 13 | **Oven Roller Line** | `level-3791-fac-oven-roller-line.level.json` | 48×36 | 1728 | 9 | all | 5 | 58 | %96 | Easy |
| 14 | **Parts Counting Tray** | `level-3792-fac-parts-counting-tray.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 15 | **Stacked Sieving Machine** | `level-3793-fac-stacked-sieving-machine.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 16 | **Folding Carton Feed Line** | `level-3794-fac-folding-carton-feed-line.level.json` | 48×36 | 1728 | 13 | all | 5 | 71 | %96 | Easy |
| 17 | **Robot Inspection Cell** | `level-3795-fac-robot-inspection-cell.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 18 | **Bottle Capping Table** | `level-5416-fac-bottle-capping-table.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 19 | **Wire Spool Winding Line** | `level-5420-fac-wire-spool-line.level.json` | 48×36 | 1728 | 13 | all | 5 | 66 | %96 | Easy |
| 20 | **Box Palletizing Gripper** | `level-5424-fac-box-palletizing-gripper.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %96 | Easy |
| 21 | **Open Glass Bulb Blow Mold** | `level-5426-fa3-glass-bulb-blow-mold.level.json` | 48×36 | 1728 | 13 | all | 5 | 70 | %96 | Easy |
| 22 | **Stepped Wire Drawing Dies** | `level-5428-fa3-wire-drawing-dies.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %96 | Easy |
| 23 | **Paper Pulp Felt and Roller Line** | `level-5429-fa3-paper-felt-rollers.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 24 | **Electrostatic Powder Coating Booth** | `level-5431-fa3-electrostatic-powder-booth.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 25 | **Magnetic Flake Conveyor Separator** | `level-5432-fa3-magnetic-flake-separator.level.json` | 48×36 | 1728 | 14 | all | 5 | 63 | %96 | Easy |
| 26 | **Rotary Dust Extraction Arm** | `level-5433-fa3-rotary-dust-arm.level.json` | 48×36 | 1728 | 14 | all | 5 | 68 | %96 | Easy |
| 27 | **Air-Float Glass Rotation Table** | `level-5434-fa3-air-float-glass-table.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 28 | **Textile Stenter Chain Frame** | `level-5435-fa3-stenter-chain-frame.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 29 | **Media Finishing Drum Cutaway** | `level-5437-fa4-metal-media-finishing-drum.level.json` | 48×36 | 1728 | 7 | all | 5 | 62 | %96 | Easy |
| 30 | **Paired Veneer Glue Rollers** | `level-5438-fa4-paired-veneer-glue-rollers.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 31 | **Bottle Inspection Light Ring** | `level-5439-fa4-bottle-light-ring-inspection.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %96 | Easy |
| 32 | **Ceramic Tile Spacing Gripper** | `level-5440-fa4-tile-spacing-gripper.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 33 | **Hanging Pasta Drying Cabinet** | `level-5441-fa4-hanging-pasta-dryer.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %96 | Easy |
| 34 | **Parts Rack over Plating Bath** | `level-5442-fa4-plating-bath-parts-rack.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %96 | Easy |
| 35 | **Laser-Cut Sheet Sorting Tray** | `level-5443-fa4-laser-cut-sheet-sorting-tray.level.json` | 48×36 | 1728 | 7 | all | 5 | 68 | %96 | Easy |
| 36 | **Bucket Belt Grain Elevator** | `level-5444-fa4-bucket-grain-elevator.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 37 | **Ceramic Glaze Dipping Line** | `level-6136-fa5-ceramic-glaze-dip-line.level.json` | 48×36 | 1728 | 12 | all | 5 | 62 | %96 | Easy |
| 38 | **Carton Divider Grid Inserter** | `level-6138-fa5-carton-divider-grid-inserter.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 39 | **Vertical Hose Extrusion Cooling Bath** | `level-6141-fa5-vertical-hose-cooling-bath.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %96 | Easy |
| 40 | **Film Web Guide with Three Edge Sensors** | `level-6142-fa5-film-web-edge-sensors.level.json` | 48×36 | 1728 | 10 | all | 5 | 59 | %96 | Easy |
| 41 | **Vibrating Screen for Foundry Sand** | `level-6144-fa5-foundry-sand-vibrating-screen.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 42 | **Bakery Tray Turnover Hook** | `level-6145-fa5-bakery-tray-turnover-hook.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %96 | Easy |
| 43 | **Rubber Sheet through De-Airing Rollers** | `level-8399-fa6-rubber-sheet-deairing-rollers.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 44 | **Chocolate Enrober and Twin Curtains** | `level-8400-fa6-chocolate-enrobing-curtains.level.json` | 48×36 | 1728 | 9 | all | 5 | 59 | %96 | Easy |
| 45 | **Float Glass on a Molten Tin Bath** | `level-8402-fa6-float-glass-molten-tin.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %96 | Easy |
| 46 | **Ceramics on a Sintering Tray** | `level-8403-fa6-ceramic-sintering-furnace-tray.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 47 | **Cold Wire Drawing through Three Dies** | `level-8404-fa6-cold-wire-drawing-three-dies.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 48 | **Tin Can Seam and Roller Table** | `level-8405-fa6-tin-can-seam-rollers.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 49 | **Pallet Inspection between Light Gates** | `level-8406-fa6-pallet-inspection-light-gates.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 50 | **Glass Line and Air-Cushion Nozzles** | `level-8407-fa6-glass-line-air-cushion.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 51 | **Cardboard Box** | `level-3092-fac-cardboard-box.level.json` | 48×48 | 2304 | 5 | all | 5 | 70 | %92 | Easy |
| 52 | **Clear-Sheet Thickness Gauge** | `level-5419-fac-clear-sheet-thickness-gauge.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %92 | Easy |
| 53 | **Rotary Drying Drum** | `level-5421-fac-rotary-drying-drum.level.json` | 48×36 | 1728 | 13 | all | 5 | 62 | %92 | Easy |
| 54 | **Honeycomb Cardboard Expander** | `level-5423-fac-honeycomb-cardboard-expander.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %92 | Easy |
| 55 | **PCB Pick-and-Place Head** | `level-5425-fac-pcb-placement-head.level.json` | 48×36 | 1728 | 12 | all | 5 | 64 | %92 | Easy |
| 56 | **Centrifugal Pipe Casting** | `level-5427-fa3-centrifugal-pipe-casting.level.json` | 48×36 | 1728 | 13 | all | 5 | 65 | %92 | Easy |
| 57 | **Tire Tread Vulcanizing Mold** | `level-5430-fa3-tire-tread-vulcanizing-mold.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %92 | Easy |
| 58 | **Textile Color Printing Drums** | `level-5436-fa4-textile-color-print-drums.level.json` | 48×36 | 1728 | 13 | all | 6 | 65 | %92 | Easy |
| 59 | **Circular Cord Braider with Bobbins** | `level-6137-fa5-circular-cord-braider-bobbins.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %92 | Easy |
| 60 | **Glass Bottle Annealing Tunnel** | `level-6139-fa5-bottle-annealing-tunnel.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %92 | Easy |
| 61 | **Oil-Water Separator and Single Baffle** | `level-8408-fa6-oil-water-separator-baffle.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %92 | Easy |
| 62 | **Welding Mask** | `level-3093-fac-welding-mask.level.json` | 48×48 | 2304 | 5 | all | 5 | 66 | %88 | Medium |
| 63 | **Steel Coil** | `level-3094-fac-steel-coil.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %88 | Medium |
| 64 | **Label Printing Drum** | `level-3787-fac-label-printing-drum.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %88 | Medium |
| 65 | **Ear Defenders** | `level-3095-fac-ear-defenders.level.json` | 48×48 | 2304 | 5 | all | 5 | 77 | %83 | Medium |
| 66 | **Bottling Line** | `level-3096-fac-bottling-line.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %79 | Medium |
| 67 | **Smokestack** | `level-3097-fac-smokestack.level.json` | 48×36 | 1728 | 6 | all | 5 | 62 | %79 | Medium |
| 68 | **Pulley** | `level-3098-fac-pulley.level.json` | 48×36 | 1728 | 6 | all | 5 | 62 | %75 | Medium |
| 69 | **Lathe** | `level-3099-fac-lathe.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %71 | Medium |
| 70 | **Drill Press** | `level-3100-fac-drill-press.level.json` | 48×36 | 1728 | 6 | all | 5 | 60 | %71 | Medium |
| 71 | **Sheet-Metal Press Brake** | `level-5417-fac-sheet-metal-press-brake.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %71 | Medium |
| 72 | **Anvil** | `level-3101-fac-anvil.level.json` | 48×36 | 1728 | 6 | all | 5 | 58 | %67 | Medium |
| 73 | **Cooling Tower** | `level-3102-fac-cooling-tower.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %67 | Medium |
| 74 | **Pressure Gauge** | `level-3103-fac-pressure-gauge.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %62 | Hard |
| 75 | **Control Panel** | `level-3104-fac-control-panel.level.json` | 48×36 | 1728 | 6 | all | 5 | 53 | %62 | Hard |
| 76 | **Time Clock** | `level-3105-fac-time-clock.level.json` | 48×36 | 1728 | 6 | all | 5 | 58 | %58 | Hard |
| 77 | **Overhead Crane** | `level-3106-fac-overhead-crane.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 68 | %54 | Hard |
| 78 | **Crucible** | `level-3107-fac-crucible.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 69 | %54 | Hard |
| 79 | **Storage Tank** | `level-3108-fac-storage-tank.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %50 | Hard |
| 80 | **Tube-Squeeze Filling Head** | `level-5418-fac-tube-squeeze-filling-head.level.json` | 48×36 | 1728 | 13 | all | 5 | 68 | %50 | Hard |
| 81 | **Shipping Container** | `level-3109-fac-shipping-container.level.json` | 48×48 | 2304 | 6 | all | 5 | 62 | %46 | Hard |
| 82 | **Loading Dock** | `level-3110-fac-loading-dock.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %42 | Expert |
| 83 | **Sewing Machine** | `level-3111-fac-sewing-machine.level.json` | 48×36 | 1728 | 6 | all | 5 | 61 | %38 | Expert |
| 84 | **Pipe Valve** | `level-3112-fac-pipe-valve.level.json` | 48×48 | 2304 | 6 | all | 5 | 77 | %33 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Curved Baggage Scan Portal, Boarding Gate with Three Queues,
  Rebooking Desks and Queue Number Board, Oversize Baggage Belt for Bicycle Boxes, Aircraft Wash Bay with Water
  Recovery, Snowy Taxiway Reflector Posts, Arrivals Item Pickup under One Light Strip, Windsock and Semicircular
  Service Road, Two-Level Air Cargo Pallet Transfer, Three Runway-View Windows from a Small Terminal),
  `LevelsToBeAdded/`'daki `active-theme-expansion-5/airport/` paketinden; dosyaları raftakilerden sonraki numaralarla.
  Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%92); eski bölümlerin dosyaları ve kendi
  aralarındaki sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Controlled Service Road Crossing, Second Taxi Exit near the
  Far End, Belt Loader at an Aircraft Hold, Night Runway Stop Bar, Transfer Corridor between Terminal Piers, Aircraft
  Potable Water Service Stand, Four Marked Light-Aircraft Tiedowns, Terminal Bus Route to a Remote Stand, Night Stand
  and Two Apron Floodlights, Arrivals with Baggage Carousel and Bridge), `LevelsToBeAdded/`'daki
  `active-theme-expansion-6/airport/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 84 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Marshalling Wands** | `level-3113-apt-marshalling-wands.level.json` | 48×48 | 2304 | 4 | all | 5 | 69 | %100 | Easy |
| 2 | **Runway** | `level-3114-apt-runway.level.json` | 48×36 | 1728 | 5 | all | 5 | 69 | %100 | Easy |
| 3 | **Boarding Lounge Seating** | `level-3804-apt-boarding-lounge-seating.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %100 | Easy |
| 4 | **Runway Approach Light Array** | `level-5450-apt-runway-approach-light-row.level.json` | 48×36 | 1728 | 11 | all | 5 | 76 | %100 | Easy |
| 5 | **Colored Transfer Corridor Stripe** | `level-5459-ap3-transfer-corridor-stripe.level.json` | 48×36 | 1728 | 10 | all | 5 | 77 | %100 | Easy |
| 6 | **Nested Loan Wheelchairs** | `level-5468-ap4-nested-loan-wheelchairs.level.json` | 48×36 | 1728 | 7 | all | 5 | 69 | %100 | Easy |
| 7 | **Ground Air Conditioning Hose** | `level-5472-ap4-ground-air-conditioning-hose.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %100 | Easy |
| 8 | **Snowy Taxiway Reflector Posts** | `level-6151-ap5-snow-taxiway-reflector-posts.level.json` | 48×36 | 1728 | 9 | all | 5 | 70 | %100 | Easy |
| 9 | **Arrivals Item Pickup under One Light Strip** | `level-6152-ap5-arrivals-item-pickup-lightstrip.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %100 | Easy |
| 10 | **Controlled Service Road Crossing** | `level-8409-ap6-runway-service-road-controlled-crossing.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %100 | Easy |
| 11 | **Second Taxi Exit near the Far End** | `level-8410-ap6-far-end-second-taxiway-exit.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %100 | Easy |
| 12 | **Aircraft Potable Water Service Stand** | `level-8414-ap6-aircraft-potable-water-service.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %100 | Easy |
| 13 | **Night Stand and Two Apron Floodlights** | `level-8417-ap6-night-apron-stand-floodlights.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %100 | Easy |
| 14 | **Arrivals with Baggage Carousel and Bridge** | `level-8418-ap6-arrivals-conveyor-overhead-bridge.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %100 | Easy |
| 15 | **Neck Pillow** | `level-3115-apt-neck-pillow.level.json` | 48×48 | 2304 | 4 | all | 5 | 61 | %96 | Easy |
| 16 | **Luggage Tag** | `level-3116-apt-luggage-tag.level.json` | 48×48 | 2304 | 4 | all | 5 | 67 | %96 | Easy |
| 17 | **Apron Markings** | `level-3796-apt-apron-markings.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 18 | **Baggage Sorting Carousel** | `level-3797-apt-baggage-sorting-carousel.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 19 | **Priority Access Gates** | `level-3798-apt-priority-access-gates.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 20 | **Runway Turnoff Lights** | `level-3799-apt-runway-turnoff-lights.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 21 | **Flight Map Display** | `level-3800-apt-flight-map-display.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 22 | **Terminal Moving Walkways** | `level-3802-apt-terminal-moving-walkways.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %96 | Easy |
| 23 | **Aircraft Fuel Service Truck** | `level-3803-apt-aircraft-fuel-service-truck.level.json` | 48×36 | 1728 | 11 | all | 5 | 75 | %96 | Easy |
| 24 | **Runway Observation Terrace** | `level-3805-apt-rooftop-runway-observation-terrace.level.json` | 48×36 | 1728 | 14 | all | 5 | 65 | %96 | Easy |
| 25 | **Boarding Gate Wayfinding Kiosk** | `level-5446-apt-boarding-gate-kiosk.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 26 | **Arrivals Welcome Bench** | `level-5448-apt-arrivals-welcome-bench.level.json` | 48×36 | 1728 | 13 | all | 5 | 67 | %96 | Easy |
| 27 | **Terminal Visitor Welcome Display** | `level-5449-apt-terminal-visitor-welcome-display.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 28 | **Apron Ground Power Cart** | `level-5451-apt-apron-ground-power-cart.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 29 | **Aircraft Wing Deicing Truck** | `level-5452-apt-wing-deicing-truck.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 30 | **Top View of a Runway Inspection Vehicle** | `level-5453-apt-runway-inspection-top-view.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 31 | **Terminal Bus Shelter** | `level-5454-apt-terminal-bus-shelter.level.json` | 48×36 | 1728 | 13 | all | 5 | 73 | %96 | Easy |
| 32 | **Baggage Container Loading Platform** | `level-5455-apt-baggage-container-loader.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 33 | **Red and White Approach Angle Lights** | `level-5456-ap3-approach-angle-lights.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 34 | **Cabin Luggage Sizer at the Counter** | `level-5457-ap3-cabin-luggage-sizer.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 35 | **Counterweighted Terminal Bag Locker** | `level-5458-ap3-counterweighted-locker.level.json` | 48×36 | 1728 | 15 | all | 6 | 70 | %96 | Easy |
| 36 | **Accessible Aircraft Boarding Lift** | `level-5460-ap3-access-ramp-aircraft-lift.level.json` | 48×36 | 1728 | 15 | all | 5 | 75 | %96 | Easy |
| 37 | **Oversize Baggage Ski Rack** | `level-5461-ap3-oversize-ski-rack.level.json` | 48×36 | 1728 | 13 | all | 5 | 64 | %96 | Easy |
| 38 | **Gate Play Area Runway Model** | `level-5462-ap3-gate-runway-play-model.level.json` | 48×36 | 1728 | 13 | all | 5 | 73 | %96 | Easy |
| 39 | **Chocked Aircraft Wheel Close-up** | `level-5463-ap3-chocked-aircraft-wheel.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 40 | **Pushback Crew Towbar and Cones** | `level-5464-ap3-pushback-towbar-cones.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 41 | **Terminal Rainwater Parking Canopy** | `level-5465-ap3-rainwater-parking-canopy.level.json` | 48×36 | 1728 | 14 | all | 5 | 68 | %96 | Easy |
| 42 | **Gate Change Board with Both Codes** | `level-5466-ap4-gate-change-board.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %96 | Easy |
| 43 | **Domestic and International Wayfinding** | `level-5467-ap4-domestic-international-wayfinding.level.json` | 48×36 | 1728 | 8 | all | 5 | 73 | %96 | Easy |
| 44 | **Maintenance Tire and Rim Section Rack** | `level-5469-ap4-wheel-rim-section-rack.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %96 | Easy |
| 45 | **Flatbed Baggage Cart** | `level-5470-ap4-flatbed-baggage-cart.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 46 | **Aircraft Cleaning Platform with Twin Wipers** | `level-5471-ap4-aircraft-cleaning-platform.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 47 | **Lower Return Conveyor for Baggage Trays** | `level-5473-ap4-return-tray-lower-conveyor.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 48 | **Runway Visibility Sensor Heads** | `level-5474-ap4-runway-visibility-sensor-heads.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 49 | **Quiet Departures Waiting Zone** | `level-5475-ap4-quiet-departures-waiting-zone.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %96 | Easy |
| 50 | **Curved Baggage Scan Portal** | `level-6146-ap5-curved-baggage-scan-portal.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %96 | Easy |
| 51 | **Boarding Gate with Three Queues** | `level-6147-ap5-boarding-gate-three-queues.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %96 | Easy |
| 52 | **Rebooking Desks and Queue Number Board** | `level-6148-ap5-rebooking-queue-number-board.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 53 | **Oversize Baggage Belt for Bicycle Boxes** | `level-6149-ap5-bicycle-box-oversize-belt.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 54 | **Aircraft Wash Bay with Water Recovery** | `level-6150-ap5-aircraft-washbay-drain-recovery.level.json` | 48×36 | 1728 | 9 | all | 5 | 61 | %96 | Easy |
| 55 | **Windsock and Semicircular Service Road** | `level-6153-ap5-windsock-semicircular-service-road.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 56 | **Three Runway-View Windows from a Small Terminal** | `level-6155-ap5-three-gates-runway-view-windows.level.json` | 48×36 | 1728 | 5 | all | 6 | 60 | %96 | Easy |
| 57 | **Belt Loader at an Aircraft Hold** | `level-8411-ap6-apron-belt-loader-aircraft-hold.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %96 | Easy |
| 58 | **Night Runway Stop Bar** | `level-8412-ap6-night-runway-stop-bar.level.json` | 48×36 | 1728 | 8 | all | 5 | 61 | %96 | Easy |
| 59 | **Transfer Corridor between Terminal Piers** | `level-8413-ap6-terminal-pier-transfer-corridor.level.json` | 48×36 | 1728 | 9 | all | 5 | 61 | %96 | Easy |
| 60 | **Four Marked Light-Aircraft Tiedowns** | `level-8415-ap6-four-light-aircraft-tiedowns.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %96 | Easy |
| 61 | **Terminal Bus Route to a Remote Stand** | `level-8416-ap6-terminal-bus-remote-stand-route.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 62 | **Boarding Pass** | `level-3117-apt-boarding-pass.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %92 | Easy |
| 63 | **Aircraft Stand Alignment Panel** | `level-3801-apt-aircraft-stand-alignment-panel.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %92 | Easy |
| 64 | **Two-Level Air Cargo Pallet Transfer** | `level-6154-ap5-two-tier-air-cargo-pallets.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %92 | Easy |
| 65 | **Passport** | `level-3118-apt-passport.level.json` | 48×48 | 2304 | 5 | all | 5 | 72 | %88 | Medium |
| 66 | **Lost Baggage Service Shelf** | `level-5447-apt-lost-baggage-shelf.level.json` | 48×36 | 1728 | 14 | all | 5 | 73 | %88 | Medium |
| 67 | **Radar Screen** | `level-3119-apt-radar-screen.level.json` | 48×36 | 1728 | 5 | all | 5 | 60 | %83 | Medium |
| 68 | **Boarding Stairs** | `level-3120-apt-boarding-stairs.level.json` | 48×36 | 1728 | 5 | all | 5 | 59 | %79 | Medium |
| 69 | **Airplane Window** | `level-3121-apt-airplane-window.level.json` | 48×48 | 2304 | 5 | all | 5 | 70 | %79 | Medium |
| 70 | **Departure Board** | `level-3122-apt-departure-board.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %75 | Medium |
| 71 | **Pushback Tug** | `level-3123-apt-pushback-tug.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %75 | Medium |
| 72 | **X-Ray Scanner** | `level-3124-apt-x-ray-scanner.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %71 | Medium |
| 73 | **Metal Detector** | `level-3125-apt-metal-detector.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %71 | Medium |
| 74 | **Jet Bridge** | `level-3126-apt-jet-bridge.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %67 | Medium |
| 75 | **Baggage Tractor** | `level-3127-apt-baggage-tractor.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 69 | %67 | Medium |
| 76 | **Luggage Trolley** | `level-3128-apt-luggage-trolley.level.json` | 48×48 | 2304 | 6 | all | 5 | 61 | %62 | Hard |
| 77 | **Check-in Desk** | `level-3129-apt-check-in-desk.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %54 | Hard |
| 78 | **Hangar** | `level-3130-apt-hangar.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %54 | Hard |
| 79 | **Jet Engine** | `level-3131-apt-jet-engine.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %50 | Hard |
| 80 | **Seat Belt Sign** | `level-3132-apt-seat-belt-sign.level.json` | 48×48 | 2304 | 6 | all | 5 | 77 | %46 | Hard |
| 81 | **Drinks Trolley** | `level-3133-apt-drinks-trolley.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %46 | Hard |
| 82 | **In-Flight Meal** | `level-3134-apt-inflight-meal.level.json` | 48×48 | 2304 | 6 | all | 5 | 73 | %42 | Expert |
| 83 | **Oxygen Mask** | `level-3135-apt-oxygen-mask.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %42 | Expert |
| 84 | **Life Vest** | `level-3136-apt-life-vest.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %33 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Stepped Metal Base for Small Books, Reserved Book Pickup Time
  Basket, Double-Sided Loan Number Marker, V-Cradle Book Scanner and Two Cameras, Garden Book Swap with a Rain Guard,
  Reading Club Window Bookmark Tabs, Slanted Magazine Catalog Drawer, Watermark Viewing Table, Quiet-Study Headphone
  Stand, Reading Light Panel and Usage Card), `LevelsToBeAdded/`'daki `active-theme-expansion-5/library/` paketinden;
  dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları
  %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Open Locker Cubby with a Book, Periodicals Rack and Bound
  Issues, Page Order Bench and Magnifier, Three-Tier Reserved Book Cart, Hexagonal Reading Nook and Low Lamp, Map
  Cabinet Opening into a Work Surface, Shelf Mirror and Two Narrow Lights, Illuminated Shelf Sign and Two Marks,
  Subject Color Plates at a Shelf End, Shaded Reading Carrel and Shared Table), `LevelsToBeAdded/`'daki
  `active-theme-expansion-6/library/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %96–%92); eski bölümlerin dosyaları ve kendi aralarındaki sıraları
  değişmedi. Tema artık 84 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Library Card** | `level-3138-lib-library-card.level.json` | 48×48 | 2304 | 5 | all | 5 | 70 | %100 | Easy |
| 2 | **Multi-Arm Reading Lamp** | `level-3811-lib-multi-arm-reading-lamp.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %100 | Easy |
| 3 | **V-Cradle Book Scanner and Two Cameras** | `level-6159-li5-v-cradle-book-scanner.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %100 | Easy |
| 4 | **Reading Club Window Bookmark Tabs** | `level-6161-li5-reading-club-window-tabs.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %100 | Easy |
| 5 | **Reading Light Panel and Usage Card** | `level-6165-li5-timed-reading-light-panel.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %100 | Easy |
| 6 | **Atlas** | `level-3139-lib-atlas.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %96 | Easy |
| 7 | **Date Stamp** | `level-3140-lib-date-stamp.level.json` | 48×48 | 2304 | 5 | all | 5 | 60 | %96 | Easy |
| 8 | **Catalog Letter Blocks** | `level-3807-lib-catalog-letter-blocks.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 9 | **Rotating Book Display** | `level-3809-lib-rotating-book-display.level.json` | 48×36 | 1728 | 13 | all | 5 | 71 | %96 | Easy |
| 10 | **Rare Book Cradle** | `level-3810-lib-rare-book-cradle.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %96 | Easy |
| 11 | **Deep Shelf Ladder** | `level-3813-lib-deep-shelf-ladder.level.json` | 48×36 | 1728 | 11 | all | 5 | 57 | %96 | Easy |
| 12 | **Book Preservation Box** | `level-3814-lib-book-preservation-box.level.json` | 48×36 | 1728 | 9 | all | 5 | 59 | %96 | Easy |
| 13 | **Book Return Conveyor** | `level-3815-lib-book-return-conveyor.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 14 | **Braille Book Stand** | `level-5476-lib-braille-book-stand.level.json` | 48×36 | 1728 | 9 | all | 5 | 57 | %96 | Easy |
| 15 | **Audiobook Loan Bag** | `level-5477-lib-audiobook-loan-bag.level.json` | 48×36 | 1728 | 12 | all | 5 | 65 | %96 | Easy |
| 16 | **Book Exchange Cabinet** | `level-5478-lib-book-exchange-cabinet.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %96 | Easy |
| 17 | **Dual Newspaper Reading Wings** | `level-5479-lib-dual-newspaper-reading-wings.level.json` | 48×36 | 1728 | 8 | all | 5 | 73 | %96 | Easy |
| 18 | **Rare Paper Repair Grid** | `level-5480-lib-rare-paper-repair-grid.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %96 | Easy |
| 19 | **Comic Box Dividers** | `level-5481-lib-comic-box-dividers.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %96 | Easy |
| 20 | **Seat Booking Number Cubes** | `level-5483-lib-seat-booking-number-cubes.level.json` | 48×36 | 1728 | 13 | all | 5 | 76 | %96 | Easy |
| 21 | **Round Storytime Stage** | `level-5484-lib-round-storytime-stage.level.json` | 48×36 | 1728 | 11 | all | 5 | 60 | %96 | Easy |
| 22 | **Interlibrary Loan Envelope and Coupon** | `level-5486-lb3-interlibrary-loan-envelope.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 23 | **Tilting Atlas Drawer** | `level-5487-lb3-tilting-atlas-drawer.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %96 | Easy |
| 24 | **Low Double-Entry Book Stand** | `level-5490-lb3-double-entry-book-stand.level.json` | 48×36 | 1728 | 12 | all | 5 | 63 | %96 | Easy |
| 25 | **Book Check Gate Footprints** | `level-5491-lb3-book-check-gate.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 26 | **Brush-Lined Shelf Edge** | `level-5492-lb3-brush-shelf-edge.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 27 | **Ceiling Letters for Shelf Navigation** | `level-5494-lb3-ceiling-shelf-letters.level.json` | 48×36 | 1728 | 13 | all | 5 | 67 | %96 | Easy |
| 28 | **Large-Print Books Box** | `level-5496-lb4-large-print-book-box.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 29 | **Magnetic Book-Cover Route Board** | `level-5497-lb4-book-cover-magnetic-route.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %96 | Easy |
| 30 | **Shared Library Puzzle Bench** | `level-5498-lb4-shared-library-puzzle-bench.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %96 | Easy |
| 31 | **Three Paperback Spine Bindings** | `level-5499-lb4-three-paperback-spine-bindings.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 32 | **Low Folding Archive Desk** | `level-5500-lb4-folding-low-archive-desk.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %96 | Easy |
| 33 | **Reading Club Bookmark Tray** | `level-5501-lb4-reading-club-bookmark-tray.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %96 | Easy |
| 34 | **Letter-and-Number Shelf Address** | `level-5502-lb4-letter-number-shelf-address.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 35 | **Pullout Sheet-Music Bags** | `level-5503-lb4-pullout-sheet-music-bags.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %96 | Easy |
| 36 | **Shelf Books with Language Corner Tapes** | `level-5504-lb4-language-corner-shelf-tapes.level.json` | 48×36 | 1728 | 13 | all | 5 | 72 | %96 | Easy |
| 37 | **Thick and Thin Book Donation Slots** | `level-5505-lb4-thick-thin-book-donation-slots.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 38 | **Stepped Metal Base for Small Books** | `level-6156-li5-stepped-metal-book-shelf.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 39 | **Reserved Book Pickup Time Basket** | `level-6157-li5-reserved-book-pickup-basket.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 40 | **Double-Sided Loan Number Marker** | `level-6158-li5-double-sided-loan-wire-marker.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %96 | Easy |
| 41 | **Garden Book Swap with a Rain Guard** | `level-6160-li5-garden-swap-shelf-rainguard.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 42 | **Slanted Magazine Catalog Drawer** | `level-6162-li5-monthly-magazine-drawer.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 43 | **Watermark Viewing Table** | `level-6163-li5-watermark-light-table.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 44 | **Quiet-Study Headphone Stand** | `level-6164-li5-quiet-headphone-stand.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 45 | **Open Locker Cubby with a Book** | `level-8419-lb6-book-in-open-locker-cubby.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 46 | **Page Order Bench and Magnifier** | `level-8421-lb6-binding-page-order-magnifier.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 47 | **Three-Tier Reserved Book Cart** | `level-8422-lb6-reserved-books-three-tier-cart.level.json` | 48×36 | 1728 | 13 | all | 5 | 64 | %96 | Easy |
| 48 | **Hexagonal Reading Nook and Low Lamp** | `level-8423-lb6-hexagonal-childrens-reading-nook.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 49 | **Map Cabinet Opening into a Work Surface** | `level-8424-lb6-map-storage-to-work-surface.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 50 | **Subject Color Plates at a Shelf End** | `level-8427-lb6-subject-color-plates-row-end.level.json` | 48×36 | 1728 | 14 | all | 5 | 75 | %96 | Easy |
| 51 | **Shaded Reading Carrel and Shared Table** | `level-8428-lb6-reading-carrel-and-shared-table.level.json` | 48×36 | 1728 | 9 | all | 5 | 61 | %96 | Easy |
| 52 | **Reading Chair** | `level-3141-lib-reading-chair.level.json` | 48×48 | 2304 | 5 | all | 5 | 61 | %92 | Easy |
| 53 | **Children’s Corner Cushions** | `level-3808-lib-childrens-corner-cushions.level.json` | 48×36 | 1728 | 14 | all | 5 | 71 | %92 | Easy |
| 54 | **Shelf Aisle Wall Plan** | `level-3812-lib-shelf-aisle-wall-plan.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %92 | Easy |
| 55 | **Sliding Shelf of Map Volumes** | `level-5488-lb3-sliding-map-volumes.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %92 | Easy |
| 56 | **Desktop Video Magnifier** | `level-5489-lb3-desktop-video-magnifier.level.json` | 48×36 | 1728 | 11 | all | 5 | 53 | %92 | Easy |
| 57 | **Sealed Newspaper Archive Tubes** | `level-5493-lb3-sealed-newspaper-tubes.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %92 | Easy |
| 58 | **Reading Milestone Wall** | `level-5495-lb3-reading-goal-wall.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %92 | Easy |
| 59 | **Periodicals Rack and Bound Issues** | `level-8420-lb6-periodicals-current-and-bound.level.json` | 48×36 | 1728 | 14 | all | 5 | 69 | %92 | Easy |
| 60 | **Shelf Mirror and Two Narrow Lights** | `level-8425-lb6-shelf-mirror-and-two-light-sources.level.json` | 48×36 | 1728 | 8 | all | 5 | 59 | %92 | Easy |
| 61 | **Illuminated Shelf Sign and Two Marks** | `level-8426-lb6-thin-illuminated-shelf-wayfinding.level.json` | 48×36 | 1728 | 14 | all | 5 | 69 | %92 | Easy |
| 62 | **Study Carrel** | `level-3142-lib-study-carrel.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %88 | Medium |
| 63 | **Quiet Sign** | `level-3143-lib-quiet-sign.level.json` | 48×36 | 1728 | 5 | all | 5 | 62 | %88 | Medium |
| 64 | **Bookshelf Dividers** | `level-3806-lib-bookshelf-dividers.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %88 | Medium |
| 65 | **Library Floor Direction Sign** | `level-5482-lib-library-floor-direction.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %88 | Medium |
| 66 | **Quiet Study Booth** | `level-5485-lib-quiet-study-booth.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %88 | Medium |
| 67 | **Bookworm** | `level-3144-lib-bookworm.level.json` | 48×48 | 2304 | 5 | all | 5 | 70 | %83 | Medium |
| 68 | **Bean Bag** | `level-3145-lib-bean-bag.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %79 | Medium |
| 69 | **Card Catalog** | `level-3146-lib-card-catalog.level.json` | 48×36 | 1728 | 5 | all | 5 | 58 | %79 | Medium |
| 70 | **Bookshelf** | `level-3147-lib-bookshelf.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %75 | Medium |
| 71 | **Bookends** | `level-3148-lib-bookends.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %71 | Medium |
| 72 | **Book Drop** | `level-3149-lib-book-drop.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %71 | Medium |
| 73 | **Quill and Inkwell** | `level-3150-lib-quill-and-inkwell.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %67 | Medium |
| 74 | **Book Cart** | `level-3151-lib-book-cart.level.json` | 48×36 | 1728 | 6 | all | 5 | 60 | %62 | Hard |
| 75 | **Dictionary** | `level-3152-lib-dictionary.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %62 | Hard |
| 76 | **Comic Book** | `level-3153-lib-comic-book.level.json` | 48×48 | 2304 | 6 | all | 5 | 74 | %58 | Hard |
| 77 | **Circulation Desk** | `level-3154-lib-circulation-desk.level.json` | 48×36 | 1728 | 6 | all | 5 | 71 | %54 | Hard |
| 78 | **Barcode Scanner** | `level-3155-lib-barcode-scanner.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %54 | Hard |
| 79 | **Magazine Rack** | `level-3156-lib-magazine-rack.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %50 | Hard |
| 80 | **Microfilm Reader** | `level-3157-lib-microfilm-reader.level.json` | 48×48 | 2304 | 6 | all | 5 | 61 | %46 | Hard |
| 81 | **Pop-Up Book** | `level-3158-lib-pop-up-book.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %42 | Expert |
| 82 | **Rare Book** | `level-3159-lib-rare-book.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %42 | Expert |
| 83 | **Illuminated Manuscript** | `level-3160-lib-illuminated-manuscript.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %38 | Expert |
| 84 | **Self-Checkout** | `level-3161-lib-self-checkout.level.json` | 48×48 | 2304 | 6 | all | 5 | 61 | %33 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Backlit Porcelain Plate and Fine Crack, Forged and Cast Window
  Iron Samples, Illuminated Multilingual City Map Table, Rotating Light on a Solar Barge Relief, Two Lute Soundboard
  Thicknesses, Six Ceramic Glaze Color Tiles, Painting Restoration Transparent Overlays, Museum Rivet and New Joint
  Models, Textile Warp Display Frame, Kinetic Sculpture and Three Leaf Shadows), `LevelsToBeAdded/`'daki
  `active-theme-expansion-5/museum/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%88); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Mechanical Visitor Counter Drums, Fish Fossil and Contrasting
  Stone Layers, Three Audio Guide Headphone Docks, Travel Display Case on Springs, Glass Bead Restoration Pattern,
  Rotating Model and Service Hatch, Archaeological Wood in a Conservation Tank, Plaster Mask and Clear Damage Overlay,
  Historic Textile on a Light Support, Place-Name Display and Opening Flap), `LevelsToBeAdded/`'daki
  `active-theme-expansion-6/museum/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 84 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Cuneiform Tablet** | `level-3162-mus-cuneiform-tablet.level.json` | 48×48 | 2304 | 4 | all | 5 | 70 | %100 | Easy |
| 2 | **Forged and Cast Window Iron Samples** | `level-6167-mu5-forged-cast-window-iron.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %100 | Easy |
| 3 | **Kinetic Sculpture and Three Leaf Shadows** | `level-6175-mu5-kinetic-sculpture-three-leaves.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %100 | Easy |
| 4 | **Fish Fossil and Contrasting Stone Layers** | `level-8430-mu6-fish-fossil-and-stone-strata.level.json` | 48×36 | 1728 | 5 | all | 5 | 69 | %100 | Easy |
| 5 | **Armillary Sphere** | `level-3163-mus-armillary-sphere.level.json` | 48×36 | 1728 | 4 | all | 5 | 68 | %96 | Easy |
| 6 | **Velvet Rope** | `level-3164-mus-velvet-rope.level.json` | 48×36 | 1728 | 5 | all | 5 | 64 | %96 | Easy |
| 7 | **Ceramic Fragment Reconstruction** | `level-3816-mus-ceramic-fragment-reconstruction.level.json` | 48×36 | 1728 | 7 | all | 5 | 73 | %96 | Easy |
| 8 | **Plaster Frieze Panel** | `level-3817-mus-plaster-frieze-panel.level.json` | 48×36 | 1728 | 7 | all | 5 | 63 | %96 | Easy |
| 9 | **Coin Drawer** | `level-3818-mus-coin-drawer.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %96 | Easy |
| 10 | **Spectrum Display Filter** | `level-3819-mus-spectrum-display-filter.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 11 | **Carved Stone Seal** | `level-3820-mus-carved-stone-seal.level.json` | 48×36 | 1728 | 7 | all | 5 | 67 | %96 | Easy |
| 12 | **Shadow Play Display** | `level-3821-mus-shadow-play-display.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %96 | Easy |
| 13 | **Miniature Building Model** | `level-3823-mus-miniature-building-model.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %96 | Easy |
| 14 | **Restoration Task Lamp** | `level-3824-mus-restoration-task-lamp.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 15 | **Touch-and-Sound Fossil Cast** | `level-5506-mus-touch-sound-fossil-cast.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 16 | **Renaissance Pigment Drawer** | `level-5507-mus-renaissance-pigment-drawer.level.json` | 48×36 | 1728 | 12 | all | 5 | 70 | %96 | Easy |
| 17 | **Historic Ceramic Kiln Firing Section** | `level-5509-mus-ceramic-kiln-firing-section.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 18 | **Archaeological Layer Box** | `level-5510-mus-archaeological-layer-box.level.json` | 48×36 | 1728 | 9 | all | 5 | 61 | %96 | Easy |
| 19 | **Panoramic Hall Viewing Model** | `level-5514-mus-panoramic-hall-viewing-model.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 20 | **Tactile Relief Map Table** | `level-5515-mus-tactile-relief-map-table.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 21 | **Wooden Keel Conservation Supports** | `level-5516-mu3-wooden-keel-conservation.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %96 | Easy |
| 22 | **Excavated Herringbone Brick Wall** | `level-5519-mu3-excavated-herringbone.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %96 | Easy |
| 23 | **Opening Optical Panorama Panels** | `level-5520-mu3-opening-optical-panorama.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 24 | **Clay Human Footprint Cast** | `level-5521-mu3-clay-footprint-cast.level.json` | 48×36 | 1728 | 5 | all | 5 | 59 | %96 | Easy |
| 25 | **Woodblock and Fresh Print** | `level-5522-mu3-woodblock-print-comparison.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 26 | **Enlarged Pollen Projection Display** | `level-5523-mu3-enlarged-pollen-display.level.json` | 48×36 | 1728 | 13 | all | 5 | 66 | %96 | Easy |
| 27 | **Spiral Coat Check Rack** | `level-5524-mu3-spiral-coat-rack.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 28 | **Child Visitor Discovery Card Drawer** | `level-5525-mu3-discovery-card-drawer.level.json` | 48×36 | 1728 | 13 | all | 5 | 70 | %96 | Easy |
| 29 | **Historic Wallpaper Sample Layers** | `level-5526-mu4-historic-wallpaper-layers.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 30 | **Wooden Loom Counter Display** | `level-5527-mu4-wooden-loom-counter-display.level.json` | 48×36 | 1728 | 8 | all | 5 | 58 | %96 | Easy |
| 31 | **Lemon Peel Scent Exhibit** | `level-5528-mu4-lemon-peel-scent-exhibit.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 32 | **Historic Microscope Light Path** | `level-5529-mu4-historic-microscope-light-path.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %96 | Easy |
| 33 | **Rotating Two-Sided Medal Pedestal** | `level-5530-mu4-turning-medal-two-sides.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 34 | **Foam Cradle for Glass Art** | `level-5532-mu4-foam-cradle-for-glass.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %96 | Easy |
| 35 | **Opposing Writing Fragments Display** | `level-5533-mu4-opposing-writing-fragments.level.json` | 48×36 | 1728 | 8 | all | 5 | 61 | %96 | Easy |
| 36 | **Curved Visitor Comment Slots** | `level-5535-mu4-curved-visitor-comment-slots.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 37 | **Backlit Porcelain Plate and Fine Crack** | `level-6166-mu5-backlit-cracked-porcelain-plate.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %96 | Easy |
| 38 | **Illuminated Multilingual City Map Table** | `level-6168-mu5-multilingual-city-floor-map.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 39 | **Rotating Light on a Solar Barge Relief** | `level-6169-mu5-rotating-light-solar-barge-relief.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 40 | **Two Lute Soundboard Thicknesses** | `level-6170-mu5-two-lute-soundboards.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %96 | Easy |
| 41 | **Painting Restoration Transparent Overlays** | `level-6172-mu5-painting-restoration-transparent-overlay.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %96 | Easy |
| 42 | **Museum Rivet and New Joint Models** | `level-6173-mu5-museum-rivet-and-joint.level.json` | 48×36 | 1728 | 5 | all | 5 | 66 | %96 | Easy |
| 43 | **Textile Warp Display Frame** | `level-6174-mu5-textile-warp-display-frame.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 44 | **Mechanical Visitor Counter Drums** | `level-8429-mu6-mechanical-visitor-counter-drums.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %96 | Easy |
| 45 | **Three Audio Guide Headphone Docks** | `level-8431-mu6-three-audio-guide-headphone-docks.level.json` | 48×36 | 1728 | 8 | all | 5 | 65 | %96 | Easy |
| 46 | **Travel Display Case on Springs** | `level-8432-mu6-travel-display-case-sprung-platform.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 47 | **Glass Bead Restoration Pattern** | `level-8433-mu6-glass-bead-restoration-pattern.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 48 | **Rotating Model and Service Hatch** | `level-8434-mu6-rotating-archaeology-model-service-hatch.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %96 | Easy |
| 49 | **Archaeological Wood in a Conservation Tank** | `level-8435-mu6-waterlogged-wood-preservation-tank.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 50 | **Plaster Mask and Clear Damage Overlay** | `level-8436-mu6-plaster-mask-damage-overlay.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %96 | Easy |
| 51 | **Historic Textile on a Light Support** | `level-8437-mu6-textile-mount-black-hanger.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 52 | **Place-Name Display and Opening Flap** | `level-8438-mu6-place-name-panel-opening-flap.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 53 | **Suit of Armor** | `level-3165-mus-suit-of-armor.level.json` | 48×36 | 1728 | 5 | all | 5 | 66 | %92 | Easy |
| 54 | **Sarcophagus** | `level-3166-mus-sarcophagus.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %92 | Easy |
| 55 | **Mechanical Figure Display** | `level-3825-mus-mechanical-figure-display.level.json` | 48×36 | 1728 | 12 | all | 5 | 65 | %92 | Easy |
| 56 | **Vintage Road Sign Museum Replica** | `level-5513-mus-vintage-road-sign-replica.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %92 | Easy |
| 57 | **Costume Seam Display Drawer** | `level-5517-mu3-costume-seam-drawer.level.json` | 48×36 | 1728 | 11 | all | 6 | 63 | %92 | Easy |
| 58 | **Hands-On Waterwheel Exhibit** | `level-5518-mu3-hands-on-waterwheel.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %92 | Easy |
| 59 | **Tactile Replica and Original Shelf** | `level-5531-mu4-tactile-replica-display-shelf.level.json` | 48×36 | 1728 | 9 | all | 5 | 56 | %92 | Easy |
| 60 | **Opening Stone Roof Restoration Model** | `level-5534-mu4-opening-stone-roof-model.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %92 | Easy |
| 61 | **Audio Guide** | `level-3167-mus-audio-guide.level.json` | 48×48 | 2304 | 5 | all | 5 | 72 | %88 | Medium |
| 62 | **Hanging Mobile** | `level-3168-mus-hanging-mobile.level.json` | 48×36 | 1728 | 5 | all | 5 | 69 | %88 | Medium |
| 63 | **Manuscript Page Layout** | `level-3822-mus-manuscript-page-layout.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %88 | Medium |
| 64 | **Bronze Casting Mold Display** | `level-5508-mus-bronze-mold-parts-case.level.json` | 48×36 | 1728 | 12 | all | 5 | 75 | %88 | Medium |
| 65 | **Textile Storage Rolls** | `level-5512-mus-textile-storage-rolls.level.json` | 48×36 | 1728 | 14 | all | 5 | 73 | %88 | Medium |
| 66 | **Six Ceramic Glaze Color Tiles** | `level-6171-mu5-six-ceramic-temperature-tiles.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %88 | Medium |
| 67 | **Tapestry** | `level-3169-mus-tapestry.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %83 | Medium |
| 68 | **Cave Painting** | `level-3170-mus-cave-painting.level.json` | 48×48 | 2304 | 5 | all | 5 | 65 | %79 | Medium |
| 69 | **Frame Corner Joint Samples** | `level-5511-mus-frame-joint-samples.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %79 | Medium |
| 70 | **Ionic Column** | `level-3171-mus-ionic-column.level.json` | 48×36 | 1728 | 5 | all | 5 | 66 | %75 | Medium |
| 71 | **Scarab Amulet** | `level-3172-mus-scarab-amulet.level.json` | 48×48 | 2304 | 5 | all | 5 | 66 | %71 | Medium |
| 72 | **Hieroglyphs** | `level-3173-mus-hieroglyphs.level.json` | 48×48 | 2304 | 5 | all | 5 | 71 | %71 | Medium |
| 73 | **Trilobite** | `level-3174-mus-trilobite.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %67 | Medium |
| 74 | **Astrolabe** | `level-3175-mus-astrolabe.level.json` | 48×36 | 1728 | 5 | all | 5 | 61 | %62 | Hard |
| 75 | **Foucault Pendulum** | `level-3176-mus-foucault-pendulum.level.json` | 48×36 | 1728 | 6 | all | 5 | 71 | %62 | Hard |
| 76 | **Spinning Wheel** | `level-3177-mus-spinning-wheel.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %58 | Hard |
| 77 | **Mosaic** | `level-3178-mus-mosaic.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %58 | Hard |
| 78 | **Meteorite** | `level-3179-mus-meteorite.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %54 | Hard |
| 79 | **Insect Collection** | `level-3180-mus-insect-collection.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %54 | Hard |
| 80 | **Weaving Loom** | `level-3181-mus-weaving-loom.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %46 | Hard |
| 81 | **Sextant** | `level-3182-mus-sextant.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %46 | Hard |
| 82 | **Tesla Coil** | `level-3183-mus-tesla-coil.level.json` | 48×36 | 1728 | 6 | all | 5 | 74 | %42 | Expert |
| 83 | **Gallery Bench** | `level-3184-mus-gallery-bench.level.json` | 48×48 | 2304 | 6 | bottom | 5 | 70 | %38 | Expert |
| 84 | **Gramophone** | `level-3185-mus-gramophone.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %29 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Numbered Breakfast Bread Baskets, Two-Sided Lobby Weather
  Board, Two-Tier Window Breakfast Tray, Room Numbers with Two Wall Stripes, Bouquet Pickup Box with Rolled Wrap,
  Two-Level Low Reading Lamp, Flip-Open Restaurant Hours Board, Color-Matched Valet Key Box, Fabric Phone Nook with
  Two Lights, Hotel Picnic Kit Drawer for Children), `LevelsToBeAdded/`'daki `active-theme-expansion-5/hotel/`
  paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma
  oranları %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Folding Luggage Rack and Straps, Night Corridor and Single
  Niche Lamp, Reversible Door Service Hanger, Garden Room with Double Glass Opening, Small Linen Cart with Two
  Baskets, Reception Bike Helmet Rack, Breakfast Jam Rack and Angled Trays, Fold-Down Wall Bed and Low Seat, Suite
  Closet and Sliding Luggage Tray, Breakfast Card in a Low Door Tray), `LevelsToBeAdded/`'daki
  `active-theme-expansion-6/hotel/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%88); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 84 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Room Number** | `level-3186-htl-room-number.level.json` | 48×36 | 1728 | 4 | all | 5 | 67 | %100 | Easy |
| 2 | **Balcony Swimwear Clip Line** | `level-5548-ht3-balcony-swimwear-line.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %100 | Easy |
| 3 | **Wet-Coat Stand with Metal Drip Base** | `level-5561-ht4-wet-coat-drip-stand.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %100 | Easy |
| 4 | **Numbered Breakfast Bread Baskets** | `level-6176-ht5-numbered-breakfast-bread-baskets.level.json` | 48×36 | 1728 | 7 | all | 5 | 72 | %100 | Easy |
| 5 | **Reversible Door Service Hanger** | `level-8441-ht6-reversible-door-service-hanger.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %100 | Easy |
| 6 | **Revolving Door** | `level-3187-htl-revolving-door.level.json` | 48×36 | 1728 | 5 | all | 5 | 68 | %96 | Easy |
| 7 | **Bathrobe** | `level-3188-htl-bathrobe.level.json` | 48×36 | 1728 | 5 | all | 5 | 62 | %96 | Easy |
| 8 | **Floor Plan Foldout Brochure** | `level-3827-htl-floor-plan-foldout-brochure.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 9 | **Miniature Soap Basket** | `level-3828-htl-miniature-soap-basket.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %96 | Easy |
| 10 | **Suite Key Envelope** | `level-3829-htl-suite-key-envelope.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %96 | Easy |
| 11 | **Lobby Umbrella Stand** | `level-3830-htl-lobby-umbrella-stand.level.json` | 48×36 | 1728 | 14 | all | 5 | 68 | %96 | Easy |
| 12 | **Luggage Weighing Area** | `level-3831-htl-luggage-weighing-area.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 13 | **Quiet Vestibule Sign** | `level-3832-htl-quiet-vestibule-sign.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 14 | **Reception Mail Cubbies** | `level-3833-htl-reception-mail-cubbies.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 15 | **Elevator Button Array** | `level-3834-htl-elevator-button-array.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 16 | **Rooftop Garden Floor Plan** | `level-3835-htl-rooftop-garden-floor-plan.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 17 | **Double Luggage Trolley** | `level-5536-htl-double-luggage-trolley.level.json` | 48×36 | 1728 | 13 | all | 5 | 64 | %96 | Easy |
| 18 | **Late Checkout Clock Card** | `level-5537-htl-late-checkout-clock-card.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 19 | **Housekeeping Linen Cart** | `level-5538-htl-housekeeping-linen-cart.level.json` | 48×36 | 1728 | 13 | all | 5 | 62 | %96 | Easy |
| 20 | **Hotel Pillow Menu Card** | `level-5539-htl-hotel-pillow-menu.level.json` | 48×36 | 1728 | 12 | all | 5 | 74 | %96 | Easy |
| 21 | **Hallway Tray Return Rack** | `level-5541-htl-hallway-tray-return-rack.level.json` | 48×36 | 1728 | 11 | all | 5 | 75 | %96 | Easy |
| 22 | **Pool Towel Checkout Stand** | `level-5542-htl-pool-towel-counter.level.json` | 48×36 | 1728 | 12 | all | 5 | 66 | %96 | Easy |
| 23 | **Lobby Book Exchange Basket** | `level-5544-htl-lobby-book-exchange-basket.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 24 | **Connecting Family Suite Doors** | `level-5546-ht3-connecting-family-suite.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 25 | **Terrace Morning Coffee Station** | `level-5549-ht3-terrace-coffee-station.level.json` | 48×36 | 1728 | 13 | all | 5 | 68 | %96 | Easy |
| 26 | **Turndown Quilt Corner** | `level-5550-ht3-turned-down-quilt.level.json` | 48×36 | 1728 | 11 | all | 5 | 62 | %96 | Easy |
| 27 | **Accessible Dual-Height Hangers** | `level-5551-ht3-dual-height-hangers.level.json` | 48×36 | 1728 | 10 | all | 5 | 59 | %96 | Easy |
| 28 | **Floor Bottle Refill Station** | `level-5552-ht3-floor-bottle-refill.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %96 | Easy |
| 29 | **Bicycle Wash and Dry Niche** | `level-5553-ht3-bike-wash-and-dry.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 30 | **Color-Coded Tour Luggage Groups** | `level-5554-ht3-tour-luggage-color-groups.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %96 | Easy |
| 31 | **Glass-Lid Breakfast Bread Drawer** | `level-5555-ht3-glass-lid-bread-drawer.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 32 | **Lobby Phone Charging Shelf** | `level-5556-ht4-lobby-phone-charging-shelf.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 33 | **Rooftop Niche with Two Sunshades** | `level-5557-ht4-rooftop-niche-twin-sunshades.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 34 | **Quiet Workspace Divider** | `level-5558-ht4-quiet-workspace-divider.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 35 | **Window-Side Shoe Dryer** | `level-5559-ht4-window-shoe-dryer.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %96 | Easy |
| 36 | **Wool-and-Cotton Pillow Edge** | `level-5560-ht4-wool-cotton-pillow-edge.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 37 | **Empty Room Tray Return Niche** | `level-5562-ht4-empty-tray-return-niche.level.json` | 48×36 | 1728 | 8 | all | 5 | 62 | %96 | Easy |
| 38 | **Pool Swim Gear Rental Tags** | `level-5563-ht4-swim-rental-tags.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 39 | **Garden Dining Nook Sliding Shade** | `level-5564-ht4-garden-dining-sliding-shade.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 40 | **Reception Walking Neighborhood Map** | `level-5565-ht4-reception-walking-neighborhood-map.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 41 | **Two-Sided Lobby Weather Board** | `level-6177-ht5-flip-lobby-weather-board.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %96 | Easy |
| 42 | **Two-Tier Window Breakfast Tray** | `level-6178-ht5-two-tier-window-breakfast-tray.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 43 | **Room Numbers with Two Wall Stripes** | `level-6179-ht5-room-numbers-two-wall-stripes.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 44 | **Bouquet Pickup Box with Rolled Wrap** | `level-6180-ht5-bouquet-pickup-wrap-box.level.json` | 48×36 | 1728 | 13 | all | 5 | 64 | %96 | Easy |
| 45 | **Two-Level Low Reading Lamp** | `level-6181-ht5-two-level-floor-reading-lamp.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 46 | **Flip-Open Restaurant Hours Board** | `level-6182-ht5-flip-weekly-restaurant-hours.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %96 | Easy |
| 47 | **Color-Matched Valet Key Box** | `level-6183-ht5-valet-key-color-wall-box.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 48 | **Fabric Phone Nook with Two Lights** | `level-6184-ht5-fabric-phone-nook-double-light.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 49 | **Hotel Picnic Kit Drawer for Children** | `level-6185-ht5-children-picnic-kit-drawer.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 50 | **Folding Luggage Rack and Straps** | `level-8439-ht6-luggage-rack-folding-straps.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 51 | **Night Corridor and Single Niche Lamp** | `level-8440-ht6-night-corridor-niche-lamp.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %96 | Easy |
| 52 | **Garden Room with Double Glass Opening** | `level-8442-ht6-garden-room-double-glass-opening.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 53 | **Small Linen Cart with Two Baskets** | `level-8443-ht6-small-linen-cart-clean-and-used.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %96 | Easy |
| 54 | **Fold-Down Wall Bed and Low Seat** | `level-8446-ht6-wall-bed-and-low-seat.level.json` | 48×36 | 1728 | 11 | all | 5 | 75 | %96 | Easy |
| 55 | **Suite Closet and Sliding Luggage Tray** | `level-8447-ht6-suite-closet-slide-out-luggage-tray.level.json` | 48×36 | 1728 | 12 | all | 5 | 65 | %96 | Easy |
| 56 | **Breakfast Card in a Low Door Tray** | `level-8448-ht6-breakfast-card-through-door-tray.level.json` | 48×36 | 1728 | 12 | all | 5 | 65 | %96 | Easy |
| 57 | **Slippers** | `level-3189-htl-slippers.level.json` | 48×48 | 2304 | 5 | all | 5 | 61 | %92 | Easy |
| 58 | **Fold-Down Desk and Covered Outlet** | `level-5547-ht3-fold-down-work-desk.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %92 | Easy |
| 59 | **Breakfast Jam Rack and Angled Trays** | `level-8445-ht6-breakfast-jam-rack-and-trays.level.json` | 48×36 | 1728 | 11 | all | 6 | 65 | %92 | Easy |
| 60 | **Rolled Towels** | `level-3190-htl-rolled-towels.level.json` | 48×36 | 1728 | 5 | all | 5 | 66 | %88 | Medium |
| 61 | **Sun Lounger** | `level-3191-htl-sun-lounger.level.json` | 48×48 | 2304 | 6 | sides | 5 | 63 | %88 | Medium |
| 62 | **Reception Bike Helmet Rack** | `level-8444-ht6-reception-cycling-helmet-rack.level.json` | 48×36 | 1728 | 14 | all | 5 | 62 | %88 | Medium |
| 63 | **Pillow Mint** | `level-3192-htl-pillow-mint.level.json` | 48×48 | 2304 | 5 | all | 5 | 65 | %83 | Medium |
| 64 | **Room Service Tray** | `level-3193-htl-room-service-tray.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %83 | Medium |
| 65 | **Guest Laundry Bag Shelf** | `level-5540-htl-guest-laundry-bag-shelf.level.json` | 48×36 | 1728 | 13 | all | 5 | 75 | %83 | Medium |
| 66 | **Hair Dryer** | `level-3194-htl-hair-dryer.level.json` | 48×36 | 1728 | 5 | all | 5 | 70 | %79 | Medium |
| 67 | **Ironing Board** | `level-3195-htl-ironing-board.level.json` | 48×36 | 1728 | 5 | all | 5 | 70 | %79 | Medium |
| 68 | **Room Number Wall Index** | `level-3826-htl-room-number-wall-index.level.json` | 48×36 | 1728 | 8 | all | 5 | 64 | %79 | Medium |
| 69 | **Chandelier** | `level-3196-htl-chandelier.level.json` | 48×36 | 1728 | 5 | all | 5 | 72 | %75 | Medium |
| 70 | **Clothes Hanger** | `level-3197-htl-clothes-hanger.level.json` | 48×36 | 1728 | 5 | all | 5 | 72 | %71 | Medium |
| 71 | **Hot Tub** | `level-3198-htl-hot-tub.level.json` | 48×36 | 1728 | 5 | all | 5 | 64 | %71 | Medium |
| 72 | **Key Card Lock** | `level-3199-htl-key-card-lock.level.json` | 48×36 | 1728 | 6 | all | 5 | 71 | %67 | Medium |
| 73 | **Breakfast Cereal Dispensers** | `level-5545-htl-breakfast-cereal-dispensers.level.json` | 48×36 | 1728 | 13 | all | 5 | 64 | %67 | Medium |
| 74 | **Do Not Disturb Sign** | `level-3200-htl-do-not-disturb-sign.level.json` | 48×36 | 1728 | 6 | all | 5 | 74 | %62 | Hard |
| 75 | **Key Rack** | `level-3201-htl-key-rack.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %62 | Hard |
| 76 | **Minibar** | `level-3202-htl-minibar.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %58 | Hard |
| 77 | **Conference Room Direction Sign** | `level-5543-htl-conference-room-direction-sign.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %58 | Hard |
| 78 | **Toiletries** | `level-3203-htl-toiletries.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %54 | Hard |
| 79 | **Ice Bucket** | `level-3204-htl-ice-bucket.level.json` | 48×36 | 1728 | 6 | all | 5 | 60 | %54 | Hard |
| 80 | **Room Safe** | `level-3205-htl-room-safe.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %50 | Hard |
| 81 | **Luggage Rack** | `level-3206-htl-luggage-rack.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %46 | Hard |
| 82 | **Nightstand** | `level-3207-htl-nightstand.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %42 | Expert |
| 83 | **Chafing Dish** | `level-3208-htl-chafing-dish.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %38 | Expert |
| 84 | **Trouser Press** | `level-3209-htl-trouser-press.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %33 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Norinori Shaded Dominoes, Gokigen Naname Corner Counts,
  Thermometers with Bulbs and Row Totals, Magnets with Opposite Poles and Totals, Dosun-Fuwari Balloons and Iron
  Balls, Choco Banana Rectangles and Open Cells, Nawabari Cells Touching Region Boundaries, Lighthouses Counting Ships
  in Sight, Snake Path with Row and Column Totals, Binairo Balanced Zeros and Ones), `LevelsToBeAdded/`'daki
  `active-theme-expansion-5/puzzles/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %96–%96); eski bölümlerin dosyaları ve kendi aralarındaki sıraları
  değişmedi. Tema artık 64 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Kurotto Adjacent Cluster Totals, Shimaguni Shaded Islands by
  Room, Mochikoro White Regions and Corner Links, Sashigane Elbows and Inward Arrows, Putteria with One Area per Room,
  Yajisan-Kazusan and a Covered Clue, Barns Loop and a Crossing on Ice, Tatamibari Squares and Oriented Rectangles,
  Sukoro Connected Number Neighbors, Shugaku Futons and Pillow Counts), `LevelsToBeAdded/`'daki
  `active-theme-expansion-6/puzzles/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %96–%96); eski bölümlerin dosyaları ve kendi aralarındaki sıraları
  değişmedi. Tema artık 74 bölüm.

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
| 19 | **Norinori Shaded Dominoes** | `level-6186-pu5-norinori-shaded-dominoes.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %96 | Easy |
| 20 | **Gokigen Naname Corner Counts** | `level-6187-pu5-gokigen-naname-corner-counts.level.json` | 48×36 | 1728 | 8 | all | 5 | 59 | %96 | Easy |
| 21 | **Thermometers with Bulbs and Row Totals** | `level-6188-pu5-thermometers-bulbs-and-totals.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 22 | **Magnets with Opposite Poles and Totals** | `level-6189-pu5-magnets-polar-dominoes.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 23 | **Dosun-Fuwari Balloons and Iron Balls** | `level-6190-pu5-dosun-fuwari-balloon-and-iron.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 24 | **Choco Banana Rectangles and Open Cells** | `level-6191-pu5-choco-banana-rectangles.level.json` | 48×36 | 1728 | 7 | all | 5 | 65 | %96 | Easy |
| 25 | **Nawabari Cells Touching Region Boundaries** | `level-6192-pu5-nawabari-boundary-sides.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 26 | **Lighthouses Counting Ships in Sight** | `level-6193-pu5-lighthouses-ships-in-sight.level.json` | 48×36 | 1728 | 7 | all | 5 | 58 | %96 | Easy |
| 27 | **Snake Path with Row and Column Totals** | `level-6194-pu5-snake-path-row-column-totals.level.json` | 48×36 | 1728 | 7 | all | 5 | 64 | %96 | Easy |
| 28 | **Binairo Balanced Zeros and Ones** | `level-6195-pu5-binairo-balanced-zero-one.level.json` | 48×36 | 1728 | 4 | all | 5 | 58 | %96 | Easy |
| 29 | **Kurotto Adjacent Cluster Totals** | `level-8449-pu6-kurotto-neighbor-cluster-area.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %96 | Easy |
| 30 | **Shimaguni Shaded Islands by Room** | `level-8450-pu6-shimaguni-separated-room-islands.level.json` | 48×36 | 1728 | 8 | all | 5 | 68 | %96 | Easy |
| 31 | **Mochikoro White Regions and Corner Links** | `level-8451-pu6-mochikoro-diagonally-linked-rectangles.level.json` | 48×36 | 1728 | 8 | all | 5 | 57 | %96 | Easy |
| 32 | **Sashigane Elbows and Inward Arrows** | `level-8452-pu6-sashigane-l-shaped-regions.level.json` | 48×36 | 1728 | 9 | all | 5 | 59 | %96 | Easy |
| 33 | **Putteria with One Area per Room** | `level-8453-pu6-putteria-region-areas.level.json` | 48×36 | 1728 | 9 | all | 5 | 66 | %96 | Easy |
| 34 | **Yajisan-Kazusan and a Covered Clue** | `level-8454-pu6-yajisan-kazusan-covered-clue.level.json` | 48×36 | 1728 | 7 | all | 5 | 67 | %96 | Easy |
| 35 | **Barns Loop and a Crossing on Ice** | `level-8455-pu6-barns-loop-with-ice-crossing.level.json` | 48×36 | 1728 | 7 | all | 5 | 61 | %96 | Easy |
| 36 | **Tatamibari Squares and Oriented Rectangles** | `level-8456-pu6-tatamibari-three-room-orientations.level.json` | 48×36 | 1728 | 8 | all | 5 | 77 | %96 | Easy |
| 37 | **Sukoro Connected Number Neighbors** | `level-8457-pu6-sukoro-connected-number-neighbors.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %96 | Easy |
| 38 | **Shugaku Futons and Pillow Counts** | `level-8458-pu6-shugaku-futons-and-pillow-counts.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %96 | Easy |
| 39 | **Coin Triangle** | `level-3213-pzl-coin-triangle.level.json` | 48×48 | 2304 | 4 | all | 5 | 68 | %92 | Easy |
| 40 | **Island Edge Matching** | `level-3840-pzl-edge-match-islands.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %92 | Easy |
| 41 | **Pattern Continuation Strips** | `level-3845-pzl-pattern-strips.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %92 | Easy |
| 42 | **Four Winds Direction Lines** | `level-5568-pzl-four-winds-lines.level.json` | 48×36 | 1728 | 12 | all | 5 | 61 | %92 | Easy |
| 43 | **Hidato Diagonal Count** | `level-5585-pu4-hidato-diagonal-count.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %92 | Easy |
| 44 | **Bridges Puzzle** | `level-3214-pzl-bridges-puzzle.level.json` | 48×48 | 2304 | 4 | all | 5 | 66 | %88 | Medium |
| 45 | **Sudoku** | `level-3215-pzl-sudoku.level.json` | 48×36 | 1728 | 5 | all | 5 | 68 | %88 | Medium |
| 46 | **Folding Cube Net** | `level-3839-pzl-folding-cube-net.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %88 | Medium |
| 47 | **Tents and Trees Puzzle** | `level-5574-pzl-tents-and-trees-grid.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %88 | Medium |
| 48 | **Suguru Irregular Regions** | `level-5584-pu4-suguru-irregular-regions.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %88 | Medium |
| 49 | **Maze** | `level-3216-pzl-maze.level.json` | 48×48 | 2304 | 5 | all | 5 | 70 | %83 | Medium |
| 50 | **Sliding Tile Puzzle** | `level-3217-pzl-sliding-tile-puzzle.level.json` | 48×36 | 1728 | 5 | all | 5 | 66 | %79 | Medium |
| 51 | **Pentomino** | `level-3218-pzl-pentomino.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %79 | Medium |
| 52 | **Color Domino Chain** | `level-3836-pzl-domino-chain.level.json` | 48×36 | 1728 | 10 | all | 5 | 66 | %79 | Medium |
| 53 | **Star Battle Grid** | `level-5573-pzl-star-battle-grid.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %79 | Medium |
| 54 | **Peg Solitaire** | `level-3219-pzl-peg-solitaire.level.json` | 48×36 | 1728 | 5 | all | 5 | 63 | %75 | Medium |
| 55 | **Kakuro Cross Sums** | `level-5566-pzl-kakuro-cross-sums.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %75 | Medium |
| 56 | **Slitherlink Loop** | `level-5572-pzl-slitherlink-loop.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %75 | Medium |
| 57 | **Wire Puzzle** | `level-3220-pzl-wire-puzzle.level.json` | 48×48 | 2304 | 5 | all | 5 | 68 | %71 | Medium |
| 58 | **Burr Puzzle** | `level-3221-pzl-burr-puzzle.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %71 | Medium |
| 59 | **Futoshiki Inequality Grid** | `level-5567-pzl-inequality-futoshiki.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %71 | Medium |
| 60 | **Jigsaw Box** | `level-3222-pzl-jigsaw-box.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %67 | Medium |
| 61 | **Nurikabe Islands and Water** | `level-5570-pzl-nurikabe-water-network.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %67 | Medium |
| 62 | **Yin-Yang Linked Cells** | `level-5571-pzl-yin-yang-linked-cells.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %67 | Medium |
| 63 | **Pipe Puzzle** | `level-3223-pzl-pipe-puzzle.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %62 | Hard |
| 64 | **Secret Box** | `level-3224-pzl-secret-box.level.json` | 48×36 | 1728 | 5 | all | 5 | 64 | %62 | Hard |
| 65 | **Skyscraper Visibility Puzzle** | `level-5569-pzl-skyscraper-visibility-grid.level.json` | 48×36 | 1728 | 10 | all | 5 | 68 | %62 | Hard |
| 66 | **Riddle Scroll** | `level-3225-pzl-riddle-scroll.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %58 | Hard |
| 67 | **Knight's Tour** | `level-3226-pzl-knights-tour.level.json` | 48×48 | 2304 | 5 | all | 5 | 69 | %54 | Hard |
| 68 | **Tangram** | `level-3227-pzl-tangram.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %54 | Hard |
| 69 | **Tower of Hanoi** | `level-3228-pzl-tower-of-hanoi.level.json` | 48×48 | 2304 | 6 | all | 5 | 74 | %50 | Hard |
| 70 | **Word Search** | `level-3229-pzl-word-search.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %46 | Hard |
| 71 | **Connect the Dots** | `level-3230-pzl-connect-the-dots.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %42 | Expert |
| 72 | **Spot the Difference** | `level-3231-pzl-spot-the-difference.level.json` | 48×48 | 2304 | 6 | all | 5 | 62 | %42 | Expert |
| 73 | **Water Sort Puzzle** | `level-3232-pzl-water-sort-puzzle.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %38 | Expert |
| 74 | **Number Pyramid** | `level-3233-pzl-number-pyramid.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %33 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Bronze Talos on the Cretan Shore, Lagarfljot Worm and the Tiny
  Ring, Basque Lamia with Comb and Webbed Feet, Simurgh with Peacock Wings and Lion Paws, Aitvaras Above a Chimney,
  Sang Kancil and the Crocodile Bridge, Umibozu Rising from the Sea, Balor and the Giant Eye, Qalupalik with Seaweed
  Hair, Rusalka and the Linen Reflection), `LevelsToBeAdded/`'daki `active-theme-expansion-5/mythical-creatures/`
  paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma
  oranları %100–%92); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 74 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Basajaun and the Forest Footprint, Afanc and the Heavy Tail,
  Serpopard Relief and Twined Necks, Amemasu and the Spotted Lake Fish, Púca Horse and Hare Shadows, Tatzelwurm and
  Its Trail on an Alpine Slope, Hiisi Elk, Branching Antlers and Ski Tracks, Tsuchinoko and the Barrel-Shaped Body,
  Camahueto and Its Single Bright Horn, Iara and the Two-Tone River Hair), `LevelsToBeAdded/`'daki
  `active-theme-expansion-6/mythical-creatures/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin
  arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%92); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 84 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Hydra** | `level-3234-myt-hydra.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %100 | Easy |
| 2 | **Basilisk** | `level-3235-myt-basilisk.level.json` | 48×36 | 1728 | 6 | all | 5 | 70 | %100 | Easy |
| 3 | **Thunderbird over Storm Clouds** | `level-5589-myt-thunderbird-storm.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %100 | Easy |
| 4 | **Ratatoskr on Yggdrasil** | `level-5596-myt-ratatoskr-yggdrasil.level.json` | 48×36 | 1728 | 12 | all | 5 | 77 | %100 | Easy |
| 5 | **Lagarfljot Worm and the Tiny Ring** | `level-6197-my5-lagarfljot-ring-and-lake-worm.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %100 | Easy |
| 6 | **Sang Kancil and the Crocodile Bridge** | `level-6201-my5-sang-kancil-crocodile-bridge.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %100 | Easy |
| 7 | **Umibozu Rising from the Sea** | `level-6202-my5-umibozu-dark-round-head.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %100 | Easy |
| 8 | **Qalupalik with Seaweed Hair** | `level-6204-my5-qalupalik-seaweed-hair.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %100 | Easy |
| 9 | **Amemasu and the Spotted Lake Fish** | `level-8462-my6-amemasu-spotted-lake-fish.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %100 | Easy |
| 10 | **Tatzelwurm and Its Trail on an Alpine Slope** | `level-8464-my6-tatzelwurm-forelegs-heavy-tail.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %100 | Easy |
| 11 | **Hiisi Elk, Branching Antlers and Ski Tracks** | `level-8465-my6-hiisi-elk-antlers-ski-tracks.level.json` | 48×36 | 1728 | 7 | all | 5 | 70 | %100 | Easy |
| 12 | **Camahueto and Its Single Bright Horn** | `level-8467-my6-camahueto-single-bright-horn.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %100 | Easy |
| 13 | **Pegasus** | `level-3236-myt-pegasus.level.json` | 48×48 | 2304 | 5 | all | 5 | 59 | %96 | Easy |
| 14 | **Centaur** | `level-3237-myt-centaur.level.json` | 48×36 | 1728 | 5 | all | 5 | 69 | %96 | Easy |
| 15 | **Anka Phoenix** | `level-3846-myt-anka.level.json` | 48×36 | 1728 | 8 | all | 5 | 69 | %96 | Easy |
| 16 | **Kelpie** | `level-3847-myt-kelpie.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %96 | Easy |
| 17 | **Selkie** | `level-3848-myt-selkie.level.json` | 48×36 | 1728 | 14 | all | 5 | 69 | %96 | Easy |
| 18 | **Karakoncolos** | `level-3849-myt-karakoncolos.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 19 | **Tengu** | `level-3851-myt-tengu.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %96 | Easy |
| 20 | **Bennu Heron** | `level-3852-myt-bennu.level.json` | 48×36 | 1728 | 14 | all | 5 | 75 | %96 | Easy |
| 21 | **Legend of the Dream Deer** | `level-3855-myt-dream-deer.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 22 | **Black Shuck on a Misty Road** | `level-5586-myt-black-shuck-misty-road.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 23 | **Fish-Tailed Hippocamp** | `level-5587-myt-hippocamp-fish-tail.level.json` | 48×36 | 1728 | 10 | all | 5 | 69 | %96 | Easy |
| 24 | **Two-Headed Gandaberunda** | `level-5588-myt-two-headed-gandaberunda.level.json` | 48×36 | 1728 | 8 | all | 5 | 66 | %96 | Easy |
| 25 | **Tarbh Uisge at a Highland Loch** | `level-5590-myt-tarbh-uisge-highland-loch.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %96 | Easy |
| 26 | **Horned Wolpertinger Rabbit** | `level-5591-myt-horned-wolpertinger.level.json` | 48×36 | 1728 | 9 | all | 5 | 58 | %96 | Easy |
| 27 | **Floating Hitodama Spirit Light** | `level-5593-myt-hitodama-spirit-light.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %96 | Easy |
| 28 | **Hand-Tailed Ahuizotl** | `level-5594-myt-ahuizotl-hand-tail.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 29 | **Abura-Sumashi on a Mountain Path** | `level-5595-myt-abura-sumashi-mountain-path.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 30 | **Leshy, Forest Guardian** | `level-5598-myt-leshy-forest-guardian.level.json` | 48×36 | 1728 | 12 | all | 5 | 71 | %96 | Easy |
| 31 | **Cù-sìth, Green Hound** | `level-5599-myt-cu-sith-green-hound.level.json` | 48×36 | 1728 | 9 | all | 5 | 63 | %96 | Easy |
| 32 | **Lorelei on a Rhine Rock** | `level-5600-myt-lorelei-rhine-rock.level.json` | 48×36 | 1728 | 15 | all | 5 | 73 | %96 | Easy |
| 33 | **Aspidochelone, the Island Beast** | `level-5601-myt-aspidochelone-island.level.json` | 48×36 | 1728 | 14 | all | 5 | 66 | %96 | Easy |
| 34 | **Kasa-obake, the Umbrella Spirit** | `level-5602-myt-kasa-obake.level.json` | 48×36 | 1728 | 13 | all | 5 | 68 | %96 | Easy |
| 35 | **Rokurokubi Under Moonlight** | `level-5603-myt-rokurokubi-long-neck.level.json` | 48×36 | 1728 | 13 | all | 5 | 73 | %96 | Easy |
| 36 | **Kinnara with a Lute** | `level-5604-myt-kinnara-with-lute.level.json` | 48×36 | 1728 | 12 | all | 5 | 69 | %96 | Easy |
| 37 | **Aralez, the Winged Hound** | `level-5605-myt-aralez-winged-hound.level.json` | 48×36 | 1728 | 13 | all | 5 | 75 | %96 | Easy |
| 38 | **Alkarısı on an Anatolian Slope** | `level-5606-my4-alkarisi-mountain-slope.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 39 | **Long-Necked Swan of Tuonela** | `level-5607-my4-tuonela-long-necked-swan.level.json` | 48×36 | 1728 | 8 | all | 5 | 58 | %96 | Easy |
| 40 | **Bakunawa Swallowing the Moon** | `level-5608-my4-bakunawa-moon-mouth.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 41 | **Geryon's Three Silhouettes** | `level-5609-my4-geryon-three-silhouettes.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 42 | **Egyptian Ba Bird** | `level-5610-my4-egyptian-ba-human-headed-bird.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 43 | **Monaciello with Hood and Wide Belt** | `level-5611-my4-monaciello-wide-belt.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 44 | **Anansi in the Web** | `level-5612-my4-anansi-web-center.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %96 | Easy |
| 45 | **Red-Capped Merrow in the Shallows** | `level-5613-my4-merrow-red-cap-shallows.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %96 | Easy |
| 46 | **Winged Kraisorn Singha** | `level-5614-my4-kraisorn-winged-lion.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 47 | **Basque Lamia with Comb and Webbed Feet** | `level-6198-my5-lamia-comb-and-webbed-feet.level.json` | 48×36 | 1728 | 12 | all | 5 | 60 | %96 | Easy |
| 48 | **Aitvaras Above a Chimney** | `level-6200-my5-aitvaras-flame-over-chimney.level.json` | 48×36 | 1728 | 11 | all | 5 | 62 | %96 | Easy |
| 49 | **Balor and the Giant Eye** | `level-6203-my5-balor-giant-eye-profile.level.json` | 48×36 | 1728 | 9 | all | 5 | 74 | %96 | Easy |
| 50 | **Rusalka and the Linen Reflection** | `level-6205-my5-rusalka-linen-river-reflection.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 51 | **Basajaun and the Forest Footprint** | `level-8459-my6-basajaun-forest-footprint.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 52 | **Afanc and the Heavy Tail** | `level-8460-my6-afanc-lake-heavy-tail.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %96 | Easy |
| 53 | **Púca Horse and Hare Shadows** | `level-8463-my6-puca-horse-and-hare-shadows.level.json` | 48×36 | 1728 | 8 | all | 5 | 71 | %96 | Easy |
| 54 | **Tsuchinoko and the Barrel-Shaped Body** | `level-8466-my6-tsuchinoko-barrel-body.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 55 | **Iara and the Two-Tone River Hair** | `level-8468-my6-iara-two-tone-river-hair.level.json` | 48×36 | 1728 | 12 | all | 5 | 64 | %96 | Easy |
| 56 | **Cerberus** | `level-3238-myt-cerberus.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %92 | Easy |
| 57 | **Yeti** | `level-3239-myt-yeti.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %92 | Easy |
| 58 | **Tepegoz Cave Medallion** | `level-3850-myt-tepegoz.level.json` | 48×36 | 1728 | 13 | all | 5 | 70 | %92 | Easy |
| 59 | **Naga Stone Relief** | `level-3853-myt-naga-relief.level.json` | 48×36 | 1728 | 9 | all | 5 | 68 | %92 | Easy |
| 60 | **Makara** | `level-3854-myt-makara.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %92 | Easy |
| 61 | **Bixi Carrying a Stone Stele** | `level-5592-myt-bixi-with-stele.level.json` | 48×36 | 1728 | 13 | all | 5 | 71 | %92 | Easy |
| 62 | **Crocodile-Headed Ammit** | `level-5597-myt-ammit.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %92 | Easy |
| 63 | **Tanuki with a Sealed Pouch** | `level-5615-my4-tanuki-sealed-pouch.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %92 | Easy |
| 64 | **Bronze Talos on the Cretan Shore** | `level-6196-my5-talos-bronze-cretan-shore.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %92 | Easy |
| 65 | **Simurgh with Peacock Wings and Lion Paws** | `level-6199-my5-simurgh-peacock-lion-wings.level.json` | 48×36 | 1728 | 12 | all | 5 | 75 | %92 | Easy |
| 66 | **Serpopard Relief and Twined Necks** | `level-8461-my6-serpopard-twined-neck-relief.level.json` | 48×36 | 1728 | 9 | all | 5 | 57 | %92 | Easy |
| 67 | **Kitsune** | `level-3240-myt-kitsune.level.json` | 48×36 | 1728 | 5 | all | 5 | 58 | %88 | Medium |
| 68 | **Kraken** | `level-3241-myt-kraken.level.json` | 48×48 | 2304 | 6 | all | 5 | 65 | %88 | Medium |
| 69 | **Roc** | `level-3242-myt-roc.level.json` | 48×36 | 1728 | 5 | all | 5 | 54 | %83 | Medium |
| 70 | **Golem** | `level-3243-myt-golem.level.json` | 48×36 | 1728 | 5 | all | 5 | 68 | %83 | Medium |
| 71 | **Griffin** | `level-3244-myt-griffin.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %79 | Medium |
| 72 | **Minotaur** | `level-3245-myt-minotaur.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %79 | Medium |
| 73 | **Sea Serpent** | `level-3246-myt-sea-serpent.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %75 | Medium |
| 74 | **Cyclops** | `level-3247-myt-cyclops.level.json` | 48×36 | 1728 | 6 | all | 5 | 58 | %71 | Medium |
| 75 | **Medusa** | `level-3248-myt-medusa.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %67 | Medium |
| 76 | **Sphinx** | `level-3249-myt-sphinx.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %62 | Hard |
| 77 | **Chimera** | `level-3250-myt-chimera.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %62 | Hard |
| 78 | **Harpy** | `level-3251-myt-harpy.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %54 | Hard |
| 79 | **Shahmaran** | `level-3252-myt-shahmaran.level.json` | 48×36 | 1728 | 6 | all | 5 | 58 | %50 | Hard |
| 80 | **Qilin** | `level-3253-myt-qilin.level.json` | 48×36 | 1728 | 6 | all | 5 | 71 | %46 | Hard |
| 81 | **Baku** | `level-3254-myt-baku.level.json` | 48×48 | 2304 | 6 | all | 5 | 73 | %42 | Expert |
| 82 | **Kappa** | `level-3255-myt-kappa.level.json` | 48×36 | 1728 | 6 | all | 5 | 72 | %38 | Expert |
| 83 | **Satyr** | `level-3256-myt-satyr.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %38 | Expert |
| 84 | **Werewolf** | `level-3257-myt-werewolf.level.json` | 48×36 | 1728 | 6 | all | 5 | 60 | %33 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Basalt Wing Fiddle Insect, Pollen Resin Umbrella Giant, Moss
  Rock Lizard with an Emerald Beam, Striped Smoke Shell Chimney, Quartz Mirror Pill Bug, Sand Monster Antennae and
  Quartz Pebbles, Blue Tuff Troll with Colored Dust, Shark Fin with a Spiral of Foam, Pink Garnet Elephant Ear
  Monster, Arctic Hare and Glowing Mud Paw Prints), `LevelsToBeAdded/`'daki
  `active-theme-expansion-5/element-monsters/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin
  arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 64 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Mountain Pangolin with Opening Mica Plates, Three-Armed Flint
  Creature with Honey Veins, Water Giant with Cracked Clay Ears, Limestone Whisker Seal and Two Bowls, Quartzite
  Starfish with Violet Joints, Sand Sentry with a Pyrite Cube Head, Hematite Turtle and Hinged Silver Plates, Ice
  Violin Monster and Three Frozen Strings, Pumice Dragonfly with Floating Wing Tips, Feldspar Ears and Striped
  Moonlight), `LevelsToBeAdded/`'daki `active-theme-expansion-6/element-monsters/` paketinden; dosyaları raftakilerden
  sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma oranları %100–%96); eski bölümlerin
  dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 74 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Lava Crab** | `level-3258-elm-lava-crab.level.json` | 48×48 | 2304 | 5 | all | 5 | 70 | %100 | Easy |
| 2 | **Dew Lizard** | `level-3856-elm-dew-lizard.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %100 | Easy |
| 3 | **Pyrite Grasshopper** | `level-3864-elm-pyrite-grasshopper.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %100 | Easy |
| 4 | **Salt-Prism Seahorse** | `level-5626-elm4-salt-prism-seahorse.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %100 | Easy |
| 5 | **Crumbling Clay-Marble Hedgehog** | `level-5628-elm4-clay-marble-hedgehog.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %100 | Easy |
| 6 | **Moss Rock Lizard with an Emerald Beam** | `level-6208-elm5-moss-rock-lizard-light.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %100 | Easy |
| 7 | **Striped Smoke Shell Chimney** | `level-6209-elm5-chimney-smoke-shell.level.json` | 48×36 | 1728 | 10 | all | 5 | 74 | %100 | Easy |
| 8 | **Sand Monster Antennae and Quartz Pebbles** | `level-6211-elm5-sand-antennae-quartz-pebbles.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %100 | Easy |
| 9 | **Pink Garnet Elephant Ear Monster** | `level-6214-elm5-garnet-elephant-ear-leaves.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %100 | Easy |
| 10 | **Mountain Pangolin with Opening Mica Plates** | `level-8469-elm6-mica-armor-mountain-pangolin.level.json` | 48×36 | 1728 | 8 | all | 5 | 67 | %100 | Easy |
| 11 | **Hematite Turtle and Hinged Silver Plates** | `level-8475-elm6-hematite-turtle-hinged-plates.level.json` | 48×36 | 1728 | 7 | all | 5 | 71 | %100 | Easy |
| 12 | **Ice Violin Monster and Three Frozen Strings** | `level-8476-elm6-ice-violin-three-frozen-strings.level.json` | 48×36 | 1728 | 8 | all | 5 | 72 | %100 | Easy |
| 13 | **Wave Ray** | `level-3259-elm-wave-ray.level.json` | 48×36 | 1728 | 5 | all | 5 | 57 | %96 | Easy |
| 14 | **Cloud Whale** | `level-3260-elm-cloud-whale.level.json` | 48×36 | 1728 | 5 | all | 5 | 58 | %96 | Easy |
| 15 | **Hourglass Beetle** | `level-3857-elm-hourglass-beetle.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 16 | **Ember Tortoise** | `level-3858-elm-ember-tortoise.level.json` | 48×36 | 1728 | 9 | all | 5 | 59 | %96 | Easy |
| 17 | **Mist Rabbit** | `level-3859-elm-mist-rabbit.level.json` | 48×36 | 1728 | 10 | all | 5 | 64 | %96 | Easy |
| 18 | **Coral Knight** | `level-3860-elm-coral-knight.level.json` | 48×36 | 1728 | 13 | all | 5 | 68 | %96 | Easy |
| 19 | **Iron Dust Ladybug** | `level-3861-elm-iron-dust-ladybug.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %96 | Easy |
| 20 | **Salt Shield Crab** | `level-3862-elm-salt-shield-crab.level.json` | 48×36 | 1728 | 13 | all | 5 | 58 | %96 | Easy |
| 21 | **Moss Hood Giant** | `level-3863-elm-moss-hood-giant.level.json` | 48×36 | 1728 | 11 | all | 5 | 69 | %96 | Easy |
| 22 | **Rainbow Billfish** | `level-3865-elm-rainbow-billfish.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 23 | **Clay-Shell Mole** | `level-5616-elm-clay-shell-mole.level.json` | 48×36 | 1728 | 9 | all | 5 | 64 | %96 | Easy |
| 24 | **Pumice Elephant Calf** | `level-5617-elm-pumice-elephant-calf.level.json` | 48×36 | 1728 | 10 | all | 5 | 60 | %96 | Easy |
| 25 | **Amber-Maned Lion** | `level-5618-elm-amber-mane-lion.level.json` | 48×36 | 1728 | 9 | all | 5 | 69 | %96 | Easy |
| 26 | **Mica-Scaled Salamander** | `level-5619-elm-mica-scale-salamander.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 27 | **Frost-Bearded Rock Hyrax** | `level-5620-elm-frost-beard-rock-hyrax.level.json` | 48×36 | 1728 | 9 | all | 5 | 71 | %96 | Easy |
| 28 | **Coal-Scaled Weasel** | `level-5621-elm-coal-scale-weasel.level.json` | 48×36 | 1728 | 10 | all | 5 | 72 | %96 | Easy |
| 29 | **Quartz-Toothed Mountain Goat** | `level-5622-elm-quartz-toothed-mountain-goat.level.json` | 48×36 | 1728 | 10 | all | 5 | 62 | %96 | Easy |
| 30 | **Shattered Slate-Fin Perch** | `level-5623-elm-shattered-slate-fin-perch.level.json` | 48×36 | 1728 | 10 | all | 5 | 67 | %96 | Easy |
| 31 | **Bubble-Jointed Flamingo** | `level-5624-elm-bubble-jointed-flamingo.level.json` | 48×36 | 1728 | 12 | all | 5 | 64 | %96 | Easy |
| 32 | **Paper-Thin Rock-Wing Pigeon** | `level-5625-elm-paper-thin-rock-wing-pigeon.level.json` | 48×36 | 1728 | 11 | all | 5 | 68 | %96 | Easy |
| 33 | **Frozen-Bubble Ostrich** | `level-5627-elm4-frozen-bubble-ostrich.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 34 | **Ice-Lens Cyclops Frog** | `level-5629-elm4-ice-lens-cyclops-frog.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 35 | **Copper-Foil Bat** | `level-5631-elm4-copper-foil-bat.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 36 | **Pumice-Nosed Seal** | `level-5632-elm4-pumice-nosed-seal.level.json` | 48×36 | 1728 | 12 | all | 5 | 58 | %96 | Easy |
| 37 | **Silver-Droplet Scorpion** | `level-5633-elm4-silver-droplet-scorpion.level.json` | 48×36 | 1728 | 6 | all | 5 | 61 | %96 | Easy |
| 38 | **Salt-Crusted Desert Crane** | `level-5634-elm4-salt-crusted-desert-crane.level.json` | 48×36 | 1728 | 9 | all | 5 | 61 | %96 | Easy |
| 39 | **Stepped-Bubble Glass Locust** | `level-5635-elm4-stepped-bubble-glass-locust.level.json` | 48×36 | 1728 | 9 | all | 5 | 72 | %96 | Easy |
| 40 | **Basalt Wing Fiddle Insect** | `level-6206-elm5-basalt-wing-fiddle-insect.level.json` | 48×36 | 1728 | 10 | all | 5 | 63 | %96 | Easy |
| 41 | **Pollen Resin Umbrella Giant** | `level-6207-elm5-pollen-resin-umbrella-giant.level.json` | 48×36 | 1728 | 10 | all | 5 | 58 | %96 | Easy |
| 42 | **Quartz Mirror Pill Bug** | `level-6210-elm5-quartz-mirror-pill-bug.level.json` | 48×36 | 1728 | 12 | all | 5 | 74 | %96 | Easy |
| 43 | **Blue Tuff Troll with Colored Dust** | `level-6212-elm5-blue-tuff-dust-troll.level.json` | 48×36 | 1728 | 9 | all | 5 | 73 | %96 | Easy |
| 44 | **Shark Fin with a Spiral of Foam** | `level-6213-elm5-foam-spiral-shark-fin.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %96 | Easy |
| 45 | **Arctic Hare and Glowing Mud Paw Prints** | `level-6215-elm5-mud-paw-prints-arctic-hare.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 46 | **Three-Armed Flint Creature with Honey Veins** | `level-8470-elm6-flint-three-arms-honey-veins.level.json` | 48×36 | 1728 | 8 | all | 5 | 63 | %96 | Easy |
| 47 | **Water Giant with Cracked Clay Ears** | `level-8471-elm6-clay-ear-water-giant.level.json` | 48×36 | 1728 | 9 | all | 5 | 65 | %96 | Easy |
| 48 | **Limestone Whisker Seal and Two Bowls** | `level-8472-elm6-limestone-whisker-seal-two-bowls.level.json` | 48×36 | 1728 | 11 | all | 5 | 60 | %96 | Easy |
| 49 | **Quartzite Starfish with Violet Joints** | `level-8473-elm6-quartzite-cave-starfish-violet-joints.level.json` | 48×36 | 1728 | 8 | all | 5 | 59 | %96 | Easy |
| 50 | **Sand Sentry with a Pyrite Cube Head** | `level-8474-elm6-pyrite-cube-sand-sentry.level.json` | 48×36 | 1728 | 8 | all | 5 | 70 | %96 | Easy |
| 51 | **Pumice Dragonfly with Floating Wing Tips** | `level-8477-elm6-pumice-dragonfly-floating-wingtips.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 52 | **Feldspar Ears and Striped Moonlight** | `level-8478-elm6-feldspar-ear-moonlight-stripes.level.json` | 48×36 | 1728 | 9 | all | 5 | 67 | %96 | Easy |
| 53 | **Spark Orb** | `level-3261-elm-spark-orb.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %92 | Easy |
| 54 | **Perforated Lava-Ring Turtle** | `level-5630-elm4-pumice-ring-turtle.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %92 | Easy |
| 55 | **Lightning Lizard** | `level-3262-elm-lightning-lizard.level.json` | 48×48 | 2304 | 5 | all | 5 | 64 | %88 | Medium |
| 56 | **Snowflake Sprite** | `level-3263-elm-snowflake-sprite.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %88 | Medium |
| 57 | **Ember Imp** | `level-3264-elm-ember-imp.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %83 | Medium |
| 58 | **Flame Moth** | `level-3265-elm-flame-moth.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %79 | Medium |
| 59 | **Magma Snail** | `level-3266-elm-magma-snail.level.json` | 48×36 | 1728 | 6 | all | 5 | 56 | %79 | Medium |
| 60 | **Bubble Jelly** | `level-3267-elm-bubble-jelly.level.json` | 48×48 | 2304 | 6 | all | 5 | 68 | %75 | Medium |
| 61 | **Gale Hawk** | `level-3268-elm-gale-hawk.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %75 | Medium |
| 62 | **Clam Guard** | `level-3269-elm-clam-guard.level.json` | 48×36 | 1728 | 6 | all | 5 | 59 | %71 | Medium |
| 63 | **Pebble Beetle** | `level-3270-elm-pebble-beetle.level.json` | 48×48 | 2304 | 6 | all | 5 | 71 | %67 | Medium |
| 64 | **Fountain Seal** | `level-3271-elm-fountain-seal.level.json` | 48×36 | 1728 | 6 | all | 5 | 69 | %62 | Hard |
| 65 | **Mud Hippo** | `level-3272-elm-mud-hippo.level.json` | 48×36 | 1728 | 6 | all | 5 | 66 | %62 | Hard |
| 66 | **Crystal Hedgehog** | `level-3273-elm-crystal-hedgehog.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %58 | Hard |
| 67 | **Stone Owl** | `level-3274-elm-stone-owl.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %58 | Hard |
| 68 | **Whirlwind Spirit** | `level-3275-elm-whirlwind-spirit.level.json` | 48×36 | 1728 | 6 | all | 5 | 65 | %54 | Hard |
| 69 | **Dandelion Puff** | `level-3276-elm-dandelion-puff.level.json` | 48×36 | 1728 | 6 | all | 5 | 60 | %50 | Hard |
| 70 | **Glacier Walrus** | `level-3277-elm-glacier-walrus.level.json` | 48×48 | 2304 | 6 | all | 5 | 69 | %50 | Hard |
| 71 | **Volt Eel** | `level-3278-elm-volt-eel.level.json` | 48×36 | 1728 | 6 | all | 5 | 73 | %46 | Hard |
| 72 | **Zap Firefly** | `level-3279-elm-zap-firefly.level.json` | 48×36 | 1728 | 6 | all | 5 | 63 | %46 | Hard |
| 73 | **Frost Yak** | `level-3280-elm-frost-yak.level.json` | 48×36 | 1728 | 6 | all | 5 | 68 | %42 | Expert |
| 74 | **Icicle Bat** | `level-3281-elm-icicle-bat.level.json` | 48×36 | 1728 | 6 | all | 5 | 71 | %33 | Expert |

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
- **active-theme-expansion-5 eklemesi:** 10 bölüm daha (Accordion Neck and the Gum Box, Sewing Apprentice with a Pedal
  Tail, Honeycomb with Folded Quilt Patches, Three Ears and Yarn Bows, Small Unicorn and Two Air Pockets, Two Antenna
  Lamps and the Missing Stones, The Fluffy Sequin Collector, Little Traveler with the Last Puzzle Piece, Two Paper Cup
  Tunnels, Gardener and the Tiniest Droplet Hat), `LevelsToBeAdded/`'daki `active-theme-expansion-5/cute-monsters/`
  paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına zorluklarına göre yerleştirildi (kazanma
  oranları %100–%96); eski bölümlerin dosyaları ve kendi aralarındaki sıraları değişmedi. Tema artık 64 bölüm.
- **active-theme-expansion-6 eklemesi:** 10 bölüm daha (Big-Nosed Monster Sorting the Mail, Upside-Down Lampshade Hat,
  Six-Fingered Monster with Jam on Its Nose, Turtle Backpack and Spring-Arm Rain Boot, Three Kite Knots around the
  Horns, Numbered Pebbles and a Soft Cushion, A Bell and the Paper Shadow Puppeteer, Big Ears Signaling to Open a Lid,
  Little Helper and the Kiwi Basket Wheel, One-Eyed Collector and a Paper Fish Magnet), `LevelsToBeAdded/`'daki
  `active-theme-expansion-6/cute-monsters/` paketinden; dosyaları raftakilerden sonraki numaralarla. Eskilerin arasına
  zorluklarına göre yerleştirildi (kazanma oranları %100–%92); eski bölümlerin dosyaları ve kendi aralarındaki
  sıraları değişmedi. Tema artık 74 bölüm.

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Fuzzy Monster** | `level-3282-cmo-fuzzy-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %100 | Easy |
| 2 | **Lanky Monster** | `level-3283-cmo-lanky-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 69 | %100 | Easy |
| 3 | **Sewing Apprentice with a Pedal Tail** | `level-6217-cu5-tail-driven-sewing-pedal.level.json` | 48×36 | 1728 | 11 | all | 5 | 72 | %100 | Easy |
| 4 | **Three Ears and Yarn Bows** | `level-6219-cu5-three-ears-with-yarn-bows.level.json` | 48×36 | 1728 | 13 | all | 5 | 71 | %100 | Easy |
| 5 | **Small Unicorn and Two Air Pockets** | `level-6220-cu5-unicorn-two-air-pockets.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %100 | Easy |
| 6 | **Two Antenna Lamps and the Missing Stones** | `level-6221-cu5-two-antenna-lights-stones.level.json` | 48×36 | 1728 | 12 | all | 5 | 72 | %100 | Easy |
| 7 | **The Fluffy Sequin Collector** | `level-6222-cu5-sequins-follow-the-footsteps.level.json` | 48×36 | 1728 | 9 | all | 5 | 74 | %100 | Easy |
| 8 | **Little Traveler with the Last Puzzle Piece** | `level-6223-cu5-last-puzzle-piece-traveler.level.json` | 48×36 | 1728 | 10 | all | 5 | 70 | %100 | Easy |
| 9 | **Gardener and the Tiniest Droplet Hat** | `level-6225-cu5-gardener-tiniest-droplets-hat.level.json` | 48×36 | 1728 | 12 | all | 5 | 75 | %100 | Easy |
| 10 | **A Bell and the Paper Shadow Puppeteer** | `level-8485-cu6-bell-and-paper-shadow-puppeteer.level.json` | 48×36 | 1728 | 10 | all | 5 | 73 | %100 | Easy |
| 11 | **Buck-Toothed Monster** | `level-3284-cmo-buck-toothed-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 64 | %96 | Easy |
| 12 | **Three-Eyed Monster** | `level-3285-cmo-three-eyed-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 65 | %96 | Easy |
| 13 | **Fluffy Nightlight** | `level-3866-cmo-fluffy-nightlight.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %96 | Easy |
| 14 | **Tiny Spring Feet** | `level-3868-cmo-spring-feet.level.json` | 48×36 | 1728 | 13 | all | 5 | 64 | %96 | Easy |
| 15 | **Cloud Fringe Child** | `level-3870-cmo-cloud-fringe-child.level.json` | 48×36 | 1728 | 14 | all | 5 | 70 | %96 | Easy |
| 16 | **Big Slippers Monster** | `level-3871-cmo-big-slippers.level.json` | 48×36 | 1728 | 14 | all | 5 | 65 | %96 | Easy |
| 17 | **Cube Hat Monster** | `level-3872-cmo-cube-hat.level.json` | 48×36 | 1728 | 14 | all | 5 | 67 | %96 | Easy |
| 18 | **Daisy with Earrings** | `level-3873-cmo-daisy-earring.level.json` | 48×36 | 1728 | 13 | all | 5 | 63 | %96 | Easy |
| 19 | **Spinning Belly Pocket** | `level-3874-cmo-spinning-belly-pocket.level.json` | 48×36 | 1728 | 14 | all | 5 | 62 | %96 | Easy |
| 20 | **Lantern-Tailed Monster** | `level-3875-cmo-lantern-tail.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 21 | **Diagonal Backpack Walker** | `level-5636-cmo-backpack-diagonal-walker.level.json` | 48×36 | 1728 | 14 | all | 5 | 76 | %96 | Easy |
| 22 | **Yellow-Striped Rain Boots Monster** | `level-5639-cmo-yellow-striped-rain-boots.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 23 | **Zipper-Pull Spines Monster** | `level-5640-cmo-zipper-pull-spines.level.json` | 48×36 | 1728 | 11 | all | 5 | 70 | %96 | Easy |
| 24 | **Fogged-Glasses Shrinking Monster** | `level-5641-cmo-fogged-glasses-shrinker.level.json` | 48×36 | 1728 | 11 | all | 5 | 74 | %96 | Easy |
| 25 | **Pencil-Case Ears Monster** | `level-5642-cmo-pencil-case-ears.level.json` | 48×36 | 1728 | 15 | all | 5 | 73 | %96 | Easy |
| 26 | **Four-Finger Fan Bearer** | `level-5643-cmo-four-finger-fan-bearer.level.json` | 48×36 | 1728 | 14 | all | 5 | 75 | %96 | Easy |
| 27 | **Little Belly Bell Monster** | `level-5644-cmo-little-belly-bell.level.json` | 48×36 | 1728 | 11 | all | 5 | 71 | %96 | Easy |
| 28 | **Scarf-Wrapped Kite Collector** | `level-5645-cmo-scarf-wrapped-kite-collector.level.json` | 48×36 | 1728 | 13 | all | 5 | 74 | %96 | Easy |
| 29 | **Rainwater for Three Cups** | `level-5646-cu4-rainwater-three-cups.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 30 | **Freeing the Suction-Cup Cheeks** | `level-5647-cu4-suction-cup-cheeks.level.json` | 48×36 | 1728 | 12 | all | 5 | 68 | %96 | Easy |
| 31 | **Hiding Between Triangle Cushions** | `level-5648-cu4-triangle-cushion-hideout.level.json` | 48×36 | 1728 | 13 | all | 5 | 73 | %96 | Easy |
| 32 | **Painting Its Own Shadow** | `level-5649-cu4-painting-its-shadow.level.json` | 48×36 | 1728 | 14 | all | 5 | 72 | %96 | Easy |
| 33 | **Upside-Down Bead Maze** | `level-5650-cu4-upside-down-bead-maze.level.json` | 48×36 | 1728 | 13 | all | 5 | 66 | %96 | Easy |
| 34 | **Sock Busker in a Silver Crescent** | `level-5651-cu4-sock-busker-crescent.level.json` | 48×36 | 1728 | 13 | all | 5 | 70 | %96 | Easy |
| 35 | **Paper-Snow Clown** | `level-5652-cu4-paper-snow-clown.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 36 | **Balloon for the Ceiling Spots** | `level-5653-cu4-balloon-ceiling-spots.level.json` | 48×36 | 1728 | 13 | all | 5 | 69 | %96 | Easy |
| 37 | **Sticky Note Heart** | `level-5654-cu4-sticky-note-heart.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %96 | Easy |
| 38 | **Two-Ribbon Cardboard Elevator** | `level-5655-cu4-ribbon-cardboard-elevator.level.json` | 48×36 | 1728 | 15 | all | 5 | 72 | %96 | Easy |
| 39 | **Accordion Neck and the Gum Box** | `level-6216-cu5-accordion-neck-gum-box.level.json` | 48×36 | 1728 | 11 | all | 5 | 66 | %96 | Easy |
| 40 | **Honeycomb with Folded Quilt Patches** | `level-6218-cu5-honeycomb-quilt-folds.level.json` | 48×36 | 1728 | 11 | all | 5 | 67 | %96 | Easy |
| 41 | **Two Paper Cup Tunnels** | `level-6224-cu5-paper-cup-twin-tunnels.level.json` | 48×36 | 1728 | 12 | all | 5 | 76 | %96 | Easy |
| 42 | **Big-Nosed Monster Sorting the Mail** | `level-8479-cu6-big-nose-sorting-mail.level.json` | 48×36 | 1728 | 14 | all | 5 | 58 | %96 | Easy |
| 43 | **Upside-Down Lampshade Hat** | `level-8480-cu6-lampshade-upside-down-hat.level.json` | 48×36 | 1728 | 12 | all | 5 | 62 | %96 | Easy |
| 44 | **Six-Fingered Monster with Jam on Its Nose** | `level-8481-cu6-jam-nose-six-fingers.level.json` | 48×36 | 1728 | 10 | all | 5 | 61 | %96 | Easy |
| 45 | **Turtle Backpack and Spring-Arm Rain Boot** | `level-8482-cu6-turtle-backpack-spring-rainboot.level.json` | 48×36 | 1728 | 11 | all | 5 | 65 | %96 | Easy |
| 46 | **Three Kite Knots around the Horns** | `level-8483-cu6-kite-knots-around-horns.level.json` | 48×36 | 1728 | 11 | all | 5 | 64 | %96 | Easy |
| 47 | **Big Ears Signaling to Open a Lid** | `level-8486-cu6-big-ears-lid-opening-signal.level.json` | 48×36 | 1728 | 12 | all | 5 | 73 | %96 | Easy |
| 48 | **Little Helper and the Kiwi Basket Wheel** | `level-8487-cu6-shopping-basket-kiwi-wheel.level.json` | 48×36 | 1728 | 14 | all | 5 | 66 | %96 | Easy |
| 49 | **One-Eyed Collector and a Paper Fish Magnet** | `level-8488-cu6-paper-fish-window-magnet.level.json` | 48×36 | 1728 | 10 | all | 5 | 65 | %96 | Easy |
| 50 | **Little Horned Monster** | `level-3286-cmo-little-horned-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 53 | %92 | Easy |
| 51 | **Marble-Eyed Monster** | `level-3869-cmo-marble-eyes.level.json` | 48×36 | 1728 | 14 | all | 5 | 69 | %92 | Easy |
| 52 | **Button-Elbow Monster** | `level-5637-cmo-button-elbow.level.json` | 48×36 | 1728 | 11 | all | 5 | 73 | %92 | Easy |
| 53 | **Numbered Pebbles and a Soft Cushion** | `level-8484-cu6-pebble-collector-numbered-cushion.level.json` | 48×36 | 1728 | 12 | all | 5 | 67 | %92 | Easy |
| 54 | **Striped Monster** | `level-3287-cmo-striped-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 62 | %88 | Medium |
| 55 | **Polka-Dot Monster** | `level-3288-cmo-polka-dot-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %88 | Medium |
| 56 | **Noodle-Armed Monster** | `level-3289-cmo-noodle-armed-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 63 | %83 | Medium |
| 57 | **Bow-Eared Monster** | `level-3867-cmo-bow-ears.level.json` | 48×36 | 1728 | 10 | all | 5 | 71 | %83 | Medium |
| 58 | **Bubble-Head Carrier** | `level-5638-cmo-bubble-head-carrier.level.json` | 48×36 | 1728 | 14 | all | 5 | 68 | %83 | Medium |
| 59 | **Pom-Pom Monster** | `level-3290-cmo-pom-pom-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 71 | %79 | Medium |
| 60 | **Tiny-Winged Monster** | `level-3291-cmo-tiny-winged-monster.level.json` | 48×48 | 2304 | 5 | all | 5 | 69 | %79 | Medium |
| 61 | **Sock Monster** | `level-3292-cmo-sock-monster.level.json` | 48×48 | 2304 | 5 | all | 5 | 67 | %75 | Medium |
| 62 | **Puddle Monster** | `level-3293-cmo-puddle-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 62 | %71 | Medium |
| 63 | **Grumpy Monster** | `level-3294-cmo-grumpy-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 70 | %67 | Medium |
| 64 | **Sleepy Monster** | `level-3295-cmo-sleepy-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 74 | %62 | Hard |
| 65 | **Bubblegum Monster** | `level-3296-cmo-bubblegum-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 65 | %62 | Hard |
| 66 | **Shy Monster** | `level-3297-cmo-shy-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 63 | %58 | Hard |
| 67 | **Spiky Monster** | `level-3298-cmo-spiky-monster.level.json` | 48×36 | 1728 | 5 | all | 5 | 67 | %58 | Hard |
| 68 | **Gumdrop Monster** | `level-3299-cmo-gumdrop-monster.level.json` | 48×36 | 1728 | 6 | all | 5 | 71 | %54 | Hard |
| 69 | **Antenna Monster** | `level-3300-cmo-antenna-monster.level.json` | 48×36 | 1728 | 6 | all | 5 | 67 | %50 | Hard |
| 70 | **Under-the-Bed Monster** | `level-3301-cmo-under-the-bed-monster.level.json` | 48×48 | 2304 | 6 | all | 5 | 66 | %46 | Hard |
| 71 | **Closet Monster** | `level-3302-cmo-closet-monster.level.json` | 48×36 | 1728 | 6 | all | 5 | 56 | %42 | Expert |
| 72 | **Heart-Hugging Monster** | `level-3303-cmo-heart-hugging-monster.level.json` | 48×36 | 1728 | 6 | all | 5 | 64 | %42 | Expert |
| 73 | **Flower-Crown Monster** | `level-3304-cmo-flower-crown-monster.level.json` | 48×48 | 2304 | 6 | all | 5 | 72 | %38 | Expert |
| 74 | **Patchwork Monster** | `level-3305-cmo-patchwork-monster.level.json` | 48×48 | 2304 | 6 | all | 5 | 64 | %33 | Expert |

### 3.58 Valentine's Day: Sevgililer Günü (rafta)

Valentine's Day teması 24 bölüm: 14 Şubat'ın kalpleri, gülleri, tatlıları ve çiftleri, Cupid'in okundan aşk tüneline,
kolaydan uzmana (`Tools/level-art/draw_valentines.py`, kaynaklar `LevelSources/valentines/`). Çizimlerin hepsi bu projenin
kendi çizimi.

- **Çizim:** 48×36 çizildi, `pad_to_48x48.py` ile üst ve alt satır tekrarlanarak 48×48'e tamamlandı; her hücre dolu
  (2304 küp), 6–13 renk. Çoğunun zemini soluk pembe; sahnelerin (akşam yemeği, tünel, bisiklet, şemsiye) kendi zemini var.
- **Başka temalarla çakışma yok:** adların hiçbiri başka bir bölümün adı değil; emojilerin kalpleri ve Gifts'in
  hediyeleri burada tekrarlanmıyor.
- **Zorluk:** kazanma oranı %100'den %33'e iniyor; hiçbir bölüm öncekinden kolay değil, aynı kademede en çok iki bölüm
  var. Dikkatli oyuncu 24 bölümü 1×, 2× ve 3× hızda ek slotsuz kazanıyor. Beş zorluğun hepsi bandında.
- **Tema:** `valentines`, pembe kart, kapak Cupid's Arrow, iki Cute Monsters bölümünden sonra açılıyor. Rafta; oyuna
  almak için `unshelve valentines` (§6).

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Cupid's Arrow** | `level-6226-val-cupids-arrow.level.json` | 48×48 | 2304 | 8 | all | 5 | 72 | %100 | Easy |
| 2 | **Red Rose in a Vase** | `level-6227-val-rose-in-a-vase.level.json` | 48×48 | 2304 | 9 | all | 5 | 72 | %100 | Easy |
| 3 | **Love Potion** | `level-6228-val-love-potion.level.json` | 48×48 | 2304 | 9 | all | 5 | 72 | %96 | Easy |
| 4 | **Valentine Teddy** | `level-6229-val-valentine-teddy.level.json` | 48×48 | 2304 | 8 | all | 5 | 70 | %96 | Easy |
| 5 | **Heart Cake** | `level-6230-val-heart-cake.level.json` | 48×48 | 2304 | 10 | sides | 5 | 73 | %92 | Easy |
| 6 | **Toast for Two** | `level-6231-val-toast-for-two.level.json` | 48×48 | 2304 | 6 | all | 5 | 61 | %92 | Easy |
| 7 | **Swan Couple** | `level-6232-val-swan-couple.level.json` | 48×48 | 2304 | 9 | all | 5 | 76 | %88 | Medium |
| 8 | **Penguin Couple** | `level-6233-val-penguin-couple.level.json` | 48×48 | 2304 | 8 | all | 5 | 71 | %83 | Medium |
| 9 | **Heart Lollipop** | `level-6234-val-heart-lollipop.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %83 | Medium |
| 10 | **Tandem Ride** | `level-6235-val-tandem-ride.level.json` | 48×48 | 2304 | 10 | sides | 5 | 68 | %79 | Medium |
| 11 | **Heart Balloons** | `level-6236-val-heart-balloons.level.json` | 48×48 | 2304 | 8 | bottom | 5 | 71 | %75 | Medium |
| 12 | **Bouquet of Roses** | `level-6237-val-rose-bouquet.level.json` | 48×48 | 2304 | 8 | sides | 5 | 60 | %75 | Medium |
| 13 | **Valentine Mailbox** | `level-6238-val-valentine-mailbox.level.json` | 48×48 | 2304 | 11 | sides | 5 | 73 | %71 | Medium |
| 14 | **Two Lovebirds** | `level-6239-val-lovebirds.level.json` | 48×48 | 2304 | 11 | all | 5 | 76 | %67 | Medium |
| 15 | **February Fourteenth** | `level-6240-val-february-fourteenth.level.json` | 48×48 | 2304 | 8 | all | 5 | 70 | %67 | Medium |
| 16 | **Shared Umbrella** | `level-6241-val-shared-umbrella.level.json` | 48×48 | 2304 | 11 | all | 5 | 63 | %62 | Hard |
| 17 | **Heart Locket** | `level-6242-val-heart-locket.level.json` | 48×48 | 2304 | 8 | sides | 5 | 69 | %58 | Hard |
| 18 | **Carved Heart Tree** | `level-6243-val-carved-heart-tree.level.json` | 48×48 | 2304 | 9 | all | 5 | 74 | %58 | Hard |
| 19 | **Candlelight Dinner** | `level-6244-val-candlelight-dinner.level.json` | 48×48 | 2304 | 11 | sides | 5 | 68 | %54 | Hard |
| 20 | **Heart Latte** | `level-6245-val-heart-latte.level.json` | 48×48 | 2304 | 7 | all | 5 | 71 | %50 | Hard |
| 21 | **Candy Hearts** | `level-6246-val-candy-hearts.level.json` | 48×48 | 2304 | 8 | all | 5 | 59 | %46 | Hard |
| 22 | **Love Lock** | `level-6247-val-love-lock.level.json` | 48×48 | 2304 | 11 | sides | 5 | 71 | %42 | Expert |
| 23 | **Dipped Strawberries** | `level-6248-val-dipped-strawberries.level.json` | 48×48 | 2304 | 8 | sides | 5 | 62 | %38 | Expert |
| 24 | **Tunnel of Love** | `level-6249-val-tunnel-of-love.level.json` | 48×48 | 2304 | 13 | sides | 5 | 63 | %33 | Expert |

### 3.59 Birthday: doğum günü (rafta)

Birthday teması 24 bölüm: bir doğum günü partisinin pastaları, balonları, hediyeleri ve oyunları, üç katlı pastadan
eşeğe kuyruk takmaya, kolaydan uzmana (`Tools/level-art/draw_birthday.py`, kaynaklar `LevelSources/birthday/`).
Çizimlerin hepsi bu projenin kendi çizimi.

- **Çizim:** 48×36 çizildi, `pad_to_48x48.py` ile üst ve alt satır tekrarlanarak 48×48'e tamamlandı; her hücre dolu
  (2304 küp), 5–12 renk. Zeminler bölümden bölüme değişiyor: soluk limon, nane, gökyüzü, lila, lacivert.
- **Başka temalarla çakışma yok:** adların hiçbiri başka bir bölümün adı değil. Gifts'in parti şapkası ve pinyatası,
  New Year'ın konfetisi ve parti düdüğü, emojilerin doğum günü pastası burada tekrarlanmıyor.
- **Zorluk:** kazanma oranı %100'den %33'e iniyor; hiçbir bölüm öncekinden kolay değil, aynı kademede en çok iki bölüm
  var. Dikkatli oyuncu 24 bölümü 1×, 2× ve 3× hızda ek slotsuz kazanıyor. Beş zorluğun hepsi bandında.
- **Tema:** `birthday`, mor kart, kapak Three-Tier Birthday Cake, iki Valentine's Day bölümünden sonra açılıyor. Rafta;
  oyuna almak için `unshelve birthday` (§6).

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Three-Tier Birthday Cake** | `level-6250-bday-three-tier-cake.level.json` | 48×48 | 2304 | 10 | all | 5 | 71 | %100 | Easy |
| 2 | **Musical Chairs** | `level-6251-bday-musical-chairs.level.json` | 48×48 | 2304 | 6 | all | 5 | 70 | %100 | Easy |
| 3 | **Balloon Dog** | `level-6252-bday-balloon-dog.level.json` | 48×48 | 2304 | 5 | sides | 5 | 61 | %96 | Easy |
| 4 | **Stack of Presents** | `level-6253-bday-present-stack.level.json` | 48×48 | 2304 | 9 | all | 5 | 79 | %96 | Easy |
| 5 | **Birthday Train** | `level-6254-bday-birthday-train.level.json` | 48×48 | 2304 | 10 | sides | 5 | 75 | %92 | Easy |
| 6 | **Kitten and Cupcake** | `level-6255-bday-kitten-cupcake.level.json` | 48×48 | 2304 | 10 | sides | 5 | 68 | %92 | Easy |
| 7 | **Birthday Sundae** | `level-6256-bday-birthday-sundae.level.json` | 48×48 | 2304 | 9 | all | 5 | 65 | %88 | Medium |
| 8 | **Bunch of Party Balloons** | `level-6257-bday-party-balloons.level.json` | 48×48 | 2304 | 9 | all | 5 | 62 | %83 | Medium |
| 9 | **Make a Wish** | `level-6258-bday-make-a-wish.level.json` | 48×48 | 2304 | 8 | all | 5 | 73 | %83 | Medium |
| 10 | **Puppy in a Party Hat** | `level-6259-bday-party-puppy.level.json` | 48×48 | 2304 | 8 | all | 5 | 71 | %79 | Medium |
| 11 | **Surprise in the Box** | `level-6260-bday-surprise-box.level.json` | 48×48 | 2304 | 7 | all | 5 | 71 | %75 | Medium |
| 12 | **Slice of Birthday Cake** | `level-6261-bday-cake-slice.level.json` | 48×48 | 2304 | 9 | all | 5 | 71 | %75 | Medium |
| 13 | **Rabbit in the Hat** | `level-6262-bday-rabbit-in-the-hat.level.json` | 48×48 | 2304 | 6 | all | 5 | 67 | %71 | Medium |
| 14 | **Party Clown** | `level-6263-bday-party-clown.level.json` | 48×48 | 2304 | 9 | all | 5 | 73 | %67 | Medium |
| 15 | **Party Punch Bowl** | `level-6264-bday-punch-bowl.level.json` | 48×48 | 2304 | 8 | all | 5 | 71 | %67 | Medium |
| 16 | **Party Bunting** | `level-6265-bday-party-bunting.level.json` | 48×48 | 2304 | 10 | sides | 5 | 66 | %62 | Hard |
| 17 | **Birthday Card** | `level-6266-bday-birthday-card.level.json` | 48×48 | 2304 | 9 | all | 5 | 69 | %58 | Hard |
| 18 | **Party Invitation** | `level-6267-bday-party-invitation.level.json` | 48×48 | 2304 | 10 | all | 5 | 62 | %58 | Hard |
| 19 | **Birthday Badge** | `level-6268-bday-birthday-badge.level.json` | 48×48 | 2304 | 7 | all | 5 | 70 | %54 | Hard |
| 20 | **Paper Party Crown** | `level-6269-bday-paper-crown.level.json` | 48×48 | 2304 | 8 | all | 5 | 69 | %50 | Hard |
| 21 | **Number Ten Balloons** | `level-6270-bday-number-ten.level.json` | 48×48 | 2304 | 8 | all | 5 | 64 | %46 | Hard |
| 22 | **Cake Pops** | `level-6271-bday-cake-pops.level.json` | 48×48 | 2304 | 8 | all | 5 | 63 | %42 | Expert |
| 23 | **Jar of Party Sweets** | `level-6272-bday-sweet-jar.level.json` | 48×48 | 2304 | 12 | all | 5 | 71 | %38 | Expert |
| 24 | **Pin the Tail** | `level-6273-bday-pin-the-tail.level.json` | 48×48 | 2304 | 7 | sides | 5 | 71 | %33 | Expert |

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

**active-theme-expansion-5 eklemesi ve testler:** `AddedIds` bu 570 bölümü de listeliyor (toplam 2920); kurallar ve
listelerin yazılışı aynı (`an5-`, `fo5-` … önekleri). Oyundaki 50'si editör yolu, çözülebilirlik ve dikkatli oyuncu
testlerinde de koşuyor.

**active-theme-expansion-6 eklemesi ve testler:** `AddedIds` bu 570 bölümü de listeliyor (toplam 3490); kurallar aynı
(`an6-`, `fo6-` … önekleri). Dikkatli oyuncu 570'inin hepsini 1× ve 3× hızda ek slotsuz kazanıyor; oyundaki 50'sini
testler de sınıyor.

**Dikkatli oyuncu (`CarefulPlayer`):** Bir kasaya yalnızca taşıdığı bütün küplere şu an ulaşılabiliyorsa dokunuyor.
Hesaba, aynı renkten yuvadaki kasaların hâlâ alacakları da katılıyor. Hiçbir şey hareket etmiyorsa ve hiçbir kasa
yükleyemiyorsa `solveGreedy`'nin zorunlu seçimini yapıyor. Ek slot kullanmıyor.

Oyundaki 507 bölümün hepsini 1× ve 3× hızda kazanıyor (testler bunu sınıyor). Raftaki üç bölümü yalnızca 1× hızda
kaybediyor: Land Vehicles'ın Multi-Axle Heavy Hauler'ı (`land-multi-axle-heavy-hauler`), Airport'un Two-Level Air Cargo
Pallet Transfer'i ve Dinosaurs'ın Edmontosaurus with Broad Bill and Fossil Skin'i; üçünü de `solveGreedy` çözüyor. Sahnenin gösteri modundaki `AutoPlayer` bazı bölümlerde ek slot kullanıyor; Rocket'ı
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

Geliştirme sırasında oyun altı temayla çalışıyor: **Animals, Nature, Cars, Letters, Fruits, Food** (506 bölüm; emekli Strawberry ile 507 bölüm ve klasiklerin 2235 zorluk dosyası).
**Numbers, Math, Geometry, Elements, Planets, Traffic Signs, Construction, Sea Life, Space, Vegetables, Amusement Park, Boats, Aircraft, Land Vehicles, Instruments, Sports, New Year, Halloween, Zoo, Sky, Robots, Dinosaurs, Weather, Continents, Clocks, Professions, Energy, Buildings, Retro, Spacecraft, Emojis, Architecture, Toys, Communication, Computers, Kitchenware, Garden Tools, Flowers, Plants, Gifts, Cells, Organs, Hospital, School, University, Factory, Airport, Library, Museum, Hotel, Puzzles, Mythical Creatures, Element Monsters, Cute Monsters, Valentine's Day ve Birthday** (8041 bölüm, 40205 zorluk dosyası) rafta, `LevelShelf/`:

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

