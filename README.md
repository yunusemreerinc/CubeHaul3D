# CubeHaul3D

## Ana menü ve ekran akışı

Oyun **Home** ekranında açılıyor: ilerleme özeti, **Play / Continue** (kalınan son açık bölüm), **Themes**,
**Garage** ve **Settings**. Akış Home → Temalar → Bölümler → Oyun → Sonuç. Geri tuşu (ESC / Android geri) en üstteki katmanı
kapatıyor. Aktif oyunda çıkmadan önce "Leave this level?" soruluyor. Hızlı çift dokunuş tek bölüm açıyor.
Ayrıntılar: [docs/NAVIGATION.md](docs/NAVIGATION.md).

```bash
cd Tools/dotnet && dotnet test CubeHaul.Tests --filter "FullyQualifiedName~NavigationTests"
```

Sahnedeki akış PlayMode testlerinde (`NavigationSceneTests`); bunlar yalnızca Unity Test Runner'da çalışıyor.

## Etkileşimli öğretici

İlk kez açan oyuncu kısa bir öğreticiyle başlıyor: kendi küçük bölümü, klasik kurallar, 5 adım (aynı renk kasa, kamyonun
küpe gitmesi, toplanan küpün yol açması, slot tıkanması, kalanı bitirmek). Geçerli kasada halka ve ok var. Yanlış
dokunuş reddediliyor ve kısa bir ipucu çıkıyor. **Skip** ile atlanıyor, Home'daki **How to play** ile tekrar
oynanıyor. Bitirmek ya da atlamak kayda `tutorialVersion` olarak yazılıyor (kayıt şeması 2); hiçbir bölümü
tamamlamıyor, ödül vermiyor. Ayrıntılar: [docs/TUTORIAL.md](docs/TUTORIAL.md).

```bash
cd Tools/dotnet && dotnet test CubeHaul.Tests --filter "FullyQualifiedName~TutorialTests"
```

Sahnedeki öğretici PlayMode testlerinde (`TutorialSceneTests`); bunlar yalnızca Unity Test Runner'da çalışıyor.

## İpucu

Oyun sırasında alt çubuktaki **Hint** düğmesi, o anki oyunun bir kopyası üzerinde bir sonraki iyi dokunuşu arıyor ve o
kasayı halkayla gösteriyor. Üstte kısa bir neden yazıyor. Uygun kasa yoksa "bekle" ya da "hamle yok" diyor. Kendisi asla
dokunmuyor. Kuralları, kamyon sırasını ve kaydı değiştirmiyor. Oyun ilerleyince ipucu kalkıyor, geride kalan arama
atılıyor. Öğreticide kapalı. Şimdilik ücretsiz ve sınırsız; ortak bir kullanım kuralı (`BoosterPolicy`) bölüm başına
sınır koyabiliyor. Ayrıntılar: [docs/HINTS.md](docs/HINTS.md).

```bash
cd Tools/dotnet && dotnet test CubeHaul.Tests --filter "FullyQualifiedName~HintTests"
```

Sahnedeki ipucu PlayMode testlerinde (`HintSceneTests`); bunlar yalnızca Unity Test Runner'da çalışıyor.

## Son hamleyi geri alma

Oyun sırasında alt çubuktaki **Undo**, oyunu son kasa dokunuşundan hemen önceki ana döndürüyor: tahta, slotlar, yoldaki
kamyonlar, bekleme süreleri ve hız dahil. Görünümler geri gelen oturumdan yeniden kuruluyor. Yalnızca son hamle bir kez
geri alınıyor. Kazanılmış bölümde, hamleden sonra +1 Slot kullanıldıysa ve öğreticide geri alınamıyor; düğme nedenini
söylüyor. Tıkanma panelinde de var. Şimdilik ücretsiz ve sınırsız. Ayrıntılar: [docs/UNDO.md](docs/UNDO.md).

```bash
cd Tools/dotnet && dotnet test CubeHaul.Tests --filter "FullyQualifiedName~UndoTests"
```

Sahnedeki geri alma PlayMode testlerinde (`UndoSceneTests`); bunlar yalnızca Unity Test Runner'da çalışıyor.

## Joker kamyon (Wild Truck)

İsteğe bağlı bir güçlendirici ve varsayılan olarak **kapalı**: klasik oyun ve klasik bölümler değişmedi. Inspector'da
`GameSessionDriver` → **Wild Truck** ile açılınca alt çubukta **Wild** görünüyor.

- Oyuncu, yolu olan ve henüz kimsenin almadığı herhangi bir renkten bir küpe dokunuyor. Joker kamyon o küpü alıp
  getiriyor.
- Aynı renkteki bir kasanın kamyonlarından birinin yerine geçiyor; kasa belirli bir kuralla seçiliyor. Fazladan küp ya
  da kapasite yaratmıyor.
- Kabininin üstünde altın renkli bir elmas var.
- Tıkanmış ya da kazanılmış oyunda ve öğreticide yok. Resmin dışına dokunmak seçmeyi iptal ediyor; iptal bir şey
  harcamıyor.

Ayrıntılar: [docs/WILD_TRUCK.md](docs/WILD_TRUCK.md).

## Opsiyonel mekanikler: gizemli küpler, buzlu küpler, anahtar ve kilitler, çok renkli kasalar, katmanlı küpler, yol açılmaları, büyük kamyonlar, taktik bütçeli challenge

Şema v2 bölümleri `rules` ile mekanik açabiliyor; ilki **gizemli küp** (Görev 42). Gerçek rengi bölüm verisinde,
görünümü gizli: açılana kadar gri bir soru işareti, yolu kapatır ve kamyon hedefi olmaz. Klasik 44 bölüm v1 olarak
değişmeden kalıyor. Oyunda 60 mekanikli bölüm var (aşağıda, Görev 60). Örnek bölüm (`LevelFormat/examples/mystery-gift.level.json`) yayında değil, Editor'de
**CubeHaul ▸ Levels ▸ Play Mystery Sample** ile oynanıyor. İkincisi **buzlu küp** (Görev 43): 1–3 katman buz, her
ortogonal komşu toplanışında bir katman incelir; eriyene kadar yolu kapatır, sonra normal kamyonla toplanır. Örnek:
`LevelFormat/examples/ice-window.level.json`, **CubeHaul ▸ Levels ▸ Play Ice Sample**. Üçüncüsü **anahtar ve kilit**
(Görev 44): anahtar küpü toplanınca o anahtarın kilitli küpleri ve kapıları açılır. Claim açmaz. Kilitli küpün
kamyonları baştan tepsidedir; kapıdan rota geçmez. Örnek: `LevelFormat/examples/key-vault.level.json`,
**CubeHaul ▸ Levels ▸ Play Keys Sample**. Dördüncüsü **çok renkli kasa** (Görev 45): kasa renk başına bir kota
taşır (ör. 2 kırmızı + 2 turkuaz). Her kamyon, sırayla kotası kalan ve ulaşılabilir küpü olan ilk rengi taşır; yalnızca
o rengin kotası azalır. HUD'da gri gövde ve renk başına bir bölme görünür. Üretici bu kasaları yapmaz. Örnek:
`LevelFormat/examples/mixed-cargo.level.json`, **CubeHaul ▸ Levels ▸ Play Multi-Color Sample**. Beşincisi **katmanlı küp**
(Görev 46): bir hücrede iki küp, üstteki alttakini örter. Alttaki üstteki toplanmadan hedef olmaz; toplanınca hemen
ulaşılabilir ama hücre o da gidene kadar dolu kalır, yol geçmez. Renk kapasitesi iki katmanı sayar. Örnek:
`LevelFormat/examples/layer-cake.level.json`, **CubeHaul ▸ Levels ▸ Play Stacked Sample**. Altıncısı **yol açılması**
(Görev 47): kapalı bir kenardaki duvar, tanımlı bir küp toplanınca ya da bir anahtar kazanılınca kalıcı olarak açılır ve
kamyonlara yeni bir giriş verir; claim yetmez. Yoldaki kamyonlar rotalarını tamamlar, yenileri güncel ağdan gider; duvar
parçası zemine gömülür. Örnek: `LevelFormat/examples/side-door.level.json`, **CubeHaul ▸ Levels ▸ Play Road Sample**.
Yedincisi **büyük kapasiteli kamyon** (Görev 48): `cargoCapacity` (2–4) kadar aynı renk küpü bir turda taşır; her
toplamadan sonra o an ulaşılabilir bir sonraki küpü claim eder, yoksa kısmi yükle döner. Kasa sayısı kuralda yine küp birimidir;
daha az kamyon gider, küp sayısı değişmez. Ekranda kasa göndereceği kamyon sayısını ve köşesinde "×N" rozetini gösterir
(6 küp, kapasite 2 → "3" ve "×2"). Kasada yüksek kenarlar, kapasite pip'leri, küp başına ankraj. Örnek:
`LevelFormat/examples/heavy-haul.level.json`, **CubeHaul ▸ Levels ▸ Play Big Truck Sample**.
Sekizincisi **taktik bütçeli challenge** (Görev 49): tahta klasiktir, kasaya dokunmak ücretsizdir (klasik bölümde her
kasa tam bir kez dokunulduğundan düz bir hamle sınırı anlamsızdır). Bölüm izin verdiği taktiklere (ipucu, undo, Wild
Truck, Shuffle, +1 Slot) maliyet koyar ve hepsine yetmeyen bir bütçe verir; puan yalnızca işe yarayan taktikten düşer,
undo geri vermez, restart dolu başlatır, bütçe bitince oyun normal sürer. Coin'den ayrıdır. Örnek:
`LevelFormat/examples/tactic-budget.level.json`, **CubeHaul ▸ Levels ▸ Play Challenge Sample**. Ayrıntılar:
[docs/CHALLENGE.md](docs/CHALLENGE.md).
Mekanikler şimdilik aynı bölümde birleşmez; tek istisna anahtar + yol. Ayrıntılar: [docs/MECHANICS.md](docs/MECHANICS.md).

**Boss** (Görev 50) bir temanın final bulmacasıdır: arka arkaya 2–3 hazır tahta, her aşamada başka bir mekanik. Aradaki
kazanma yıldız ve coin vermez; ödül yalnız son aşamadan sonra, bir kez verilir. Boss'lar ayrı geliştirme kataloğundadır
(`LevelFormat/bosses`), oyunun bölümleri arasında değildir. **CubeHaul ▸ Levels ▸ Play Boss Sample**. Ayrıntılar:
[docs/BOSS.md](docs/BOSS.md).

**Daily Puzzle** (Görev 51) her UTC günü için, tarihten üretilip doğrulanan offline bir bulmacadır. Kaydı klasik
bölümlerden ayrıdır, ödülü günde bir kezdir. Home'dan açılır. Ayrıntılar: [docs/DAILY.md](docs/DAILY.md).

**Günlük giriş ödülü** (Görev 52) ekonomi açıkken Home'da her UTC günü bir kez alınan coin'dir; gün atlamanın cezası
yoktur. Ayrıntılar: [docs/DAILY_GIFT.md](docs/DAILY_GIFT.md).

**Başarımlar** (Görev 53) kazanılan bölümlerden hesaplanır, bir kez açılır ve bir kez coin verir; Home'dan görülür.
Ayrıntılar: [docs/ACHIEVEMENTS.md](docs/ACHIEVEMENTS.md).

**Haftalık görevler** (Görev 54) her ISO haftası (Pazartesi 00:00 UTC) oyuncunun yapabileceği 2–3 hedef seçer; ödülleri
bir kez alınır, alınmayan ödül kaybolmaz. Ayrıntılar: [docs/WEEKLY.md](docs/WEEKLY.md).

**Endless** (Görev 55) aynı resimlerden seed'li, doğrulanmış ve giderek zorlaşan aşamalar üretir; koşu, en iyi skor ve coin
klasik ilerlemeden ayrıdır. Ayrıntılar: [docs/ENDLESS.md](docs/ENDLESS.md).

**Zorluk seçimi** (Görev 56) Endless koşusunun zorluğunu belirler: Rising, Easy, Medium, Hard ya da Expert. Bantların ölçütleri
`difficulty-bands.json`'dadır; oyunun kendi bölümleri değişmez. Ayrıntılar: [docs/DIFFICULTY_BANDS.md](docs/DIFFICULTY_BANDS.md).

**Galeri** (Görev 57) kazanılan bölümlerin resimlerini yıldızlarıyla gösterir; kazanılmayanlar yer tutucudur. Home'dan açılır,
yalnız okur. Ayrıntılar: [docs/GALLERY.md](docs/GALLERY.md).

**Bölüm editörü** (Görev 21, 59; **CubeHaul ▸ Level Editor**) her mekaniğin bölümünü ve boss'u kod yazmadan yapar, doğrular,
çözümünü gösterir ve dener; kataloğa yalnız doğrulanmış yeni bölüm girer. Ayrıntılar: [docs/LEVEL_EDITOR.md](docs/LEVEL_EDITOR.md).

**İçerik paketi** (Görev 60): oyunda 6 temada **562 bölüm** var, 502'si klasik, 60'ı mekanikli. Mekanikliler beş temanın
sonunda; yeni kural ilk karşılaşmada başlangıç ekranında kısaca anlatılır, hepsi boostersız kazanılır. Ayrıntılar:
[docs/CONTENT_PACK_100.md](docs/CONTENT_PACK_100.md), sayılar: [docs/CONTENT_REPORT.md](docs/CONTENT_REPORT.md), son test
sonuçları: [docs/REGRESSION_REPORT.md](docs/REGRESSION_REPORT.md).

```bash
cd Tools/dotnet && dotnet test CubeHaul.Tests --filter "FullyQualifiedName~ContentPackTests"
```

```bash
cd Tools/dotnet && dotnet test CubeHaul.Tests --filter "FullyQualifiedName~MysteryCubeTests"
```

```bash
cd Tools/dotnet && dotnet test CubeHaul.Tests --filter "FullyQualifiedName~IceCubeTests"
```

```bash
cd Tools/dotnet && dotnet test CubeHaul.Tests --filter "FullyQualifiedName~KeyLockTests"
```

```bash
cd Tools/dotnet && dotnet test CubeHaul.Tests --filter "FullyQualifiedName~MultiColorCrateTests"
```

```bash
cd Tools/dotnet && dotnet test CubeHaul.Tests --filter "FullyQualifiedName~BigTruckTests"
```

```bash
cd Tools/dotnet && dotnet test CubeHaul.Tests --filter "FullyQualifiedName~WildTruckTests"
```

Sahnedeki joker kamyon PlayMode testlerinde (`WildTruckSceneTests`); bunlar yalnızca Unity Test Runner'da çalışıyor.

## Tepsiyi karıştırma (Shuffle)

İsteğe bağlı bir güçlendirici ve varsayılan olarak **kapalı**: klasik oyun ve klasik bölümler değişmedi. Inspector'da
`GameSessionDriver` → **Shuffle** ile açılınca alt çubukta **Shuffle** görünüyor.

- Yalnızca tepsideki kasaların yeri değişiyor. Her sütun uzunluğunu, her kasa kimliğini, rengini ve sayısını koruyor;
  slotlar, yoldaki kamyonlar ve tahta olduğu gibi kalıyor.
- Sıra, oturumun seed'i ve karıştırma sayacıyla Fisher-Yates'ten geliyor. Aynı durum ve seed hep aynı sırayı veriyor;
  önizleme hiçbir şey çekmiyor.
- En fazla 6 sıra deneniyor. Önde hemen başlayabilecek bir kasa olan sıralar ileri oynanıyor ve resmi temizleyen ilk
  sıra seçiliyor. Kart çözüm bulunup bulunmadığını söylüyor; bulunmadıysa bunun bir garanti olmadığını belirtiyor.
- Uygun sıra yoksa, 0–1 kasa kaldıysa, kasaların hepsi aynıysa, oyun tıkanmışsa (kart +1 Slot'u öneriyor), oyun
  kazanılmışsa ya da öğretici sürüyorsa reddediliyor. Ret hiçbir şey harcamıyor.

Ayrıntılar: [docs/SHUFFLE.md](docs/SHUFFLE.md).

```bash
cd Tools/dotnet && dotnet test CubeHaul.Tests --filter "FullyQualifiedName~ShuffleTests"
```

Sahnedeki karıştırma PlayMode testlerinde (`ShuffleSceneTests`); bunlar yalnızca Unity Test Runner'da çalışıyor.

## Yıldızlar

Her kazanılan bölüm 1–3 yıldız alıyor:

| Yıldız | Koşul |
|---|---|
| 1 | Kazanma |
| 2 | En fazla 1 yardımla kazanma |
| 3 | Hiç yardım kullanmadan kazanma |

- Yardım, işe yarayan her güçlendirici kullanımı: ipucu, geri alma, Joker kamyon, karıştırma, +1 Slot.
- Hız, süre, reduced-motion ve önceki denemeler yıldızı etkilemiyor.
- Kazanma paneli yıldızları, nedenini ve en iyiyi gösteriyor; bölüm menüsü her bölümün en iyi yıldızını gösteriyor.
- En iyi yıldız bölüm kimliğiyle kaydediliyor ve düşük skor onu düşürmüyor (kayıt şeması 3).
- Eski kayıtlarda tamamlanan bölümler korunuyor ve 1 yıldızla (legacy) görünüyor.
- Her sonuç benzersiz bir kimlik alıyor; coin ekonomisi açıksa yeni yıldızlar bu kimlikle bir kez ödeniyor.

Ayrıntılar: [docs/STARS.md](docs/STARS.md).

```bash
cd Tools/dotnet && dotnet test CubeHaul.Tests --filter "FullyQualifiedName~StarTests"
```

Sahnedeki yıldız testleri PlayMode'da (`StarSceneTests`); bunlar yalnızca Unity Test Runner'da çalışıyor.

## Coin ekonomisi

Tamamen çevrimdışı, sanal coin ekonomisi: reklam, ödeme, IAP ya da gerçek para yok. Bir özellik bayrağıyla açılıyor
(`GameSessionDriver` → **Economy**) ve **varsayılan olarak kapalı**. Kapalıyken klasik oyun aynen kalıyor: her şey
ücretsiz, +1 Slot bedava, cüzdana dokunulmuyor.

Açıkken:

- Hint 10, Undo 5, Wild Truck 30, Shuffle 20, +1 Slot 25 coin. Bunlar taslak denge değerleri;
  `Gameplay/Economy/economy.json`'da duruyorlar.
- Başlangıçta bir kez 100 coin veriliyor.
- Bir bölümün ilk kazanılması 20, ilk 2 yıldız 10, ilk 3 yıldız 15 coin ediyor. Her kilometre taşı bir kez ödeniyor;
  tekrar oynanış yeni yıldız olmadan coin vermiyor.
- Ücret yalnızca eylem gerçekleşince alınıyor. Reddedilen ya da iptal edilen eylem hiçbir şey harcamıyor. Undo ve
  Restart iade yapmıyor.
- Bakiye asla negatif olmuyor ve taşmıyor.
- Coin'ler ilerlemeyle aynı kayıtta tutuluyor (kayıt şeması 4'ten beri), yani kazanma ve ödülü birbirinden ayrılamıyor.
- Eski kayıtlar korunuyor; daha önce kazanılan bölümler geriye dönük coin vermiyor.

Ayrıntılar: [docs/ECONOMY.md](docs/ECONOMY.md).

```bash
cd Tools/dotnet && dotnet test CubeHaul.Tests --filter "FullyQualifiedName~EconomyTests"
```

Sahnedeki ekonomi testleri PlayMode'da (`EconomySceneTests`); bunlar yalnızca Unity Test Runner'da çalışıyor.

## Kamyon skinleri

Altı özgün low-poly kamyon modeli var: classic, mini, retro, offroad, electric ve hauler. Hepsi kodla, Unity
primitive'lerinden kuruluyor; dış asset kullanılmıyor.

- **Yalnızca görünüş:** Skin kapasite, hız, rota ya da hitbox avantajı vermiyor.
- **Ortak çatı:** Her model aynı pivotta, aynı tekerlek göbeklerinde ve aynı kasa ankrajında. Bu yüzden aynı bölüm
  her skinde aynı oynanıyor ve küp kasanın aynı noktasına oturuyor.
- **Katalog:** `Gameplay/Garage/skins.json`.
- **Açılma:**
  - Varsayılan (`classic`) ücretsiz ve her zaman sahip olunan skin.
  - Diğerleri coin ile (ekonomi açıkken), bölüm sayısıyla, yıldız toplamıyla ya da 3 yıldızlı bölüm sayısıyla
    açılıyor.
- **Kayıt:** Sahiplik ve seçim skin id'siyle kaydediliyor (kayıt şeması 5). Bilinmeyen ya da sahip olunmayan bir
  id varsayılana dönüyor.
- **Garaj:** Home'daki **Garage** ekranında (Görev 41). Aşağıya bakın.
- **Prefab'lar:** **CubeHaul ▸ Setup ▸ Create Truck Skin Prefabs** ile üretiliyor.

Ayrıntılar: [docs/TRUCK_SKINS.md](docs/TRUCK_SKINS.md).

```bash
cd Tools/dotnet && dotnet test CubeHaul.Tests --filter "FullyQualifiedName~GarageTests"
```

Sahnedeki skin testleri PlayMode'da (`TruckSkinTests`); bunlar yalnızca Unity Test Runner'da çalışıyor.

## Kamyon garajı

Home'daki **Garage** düğmesi garajı açıyor. Her skin için bir kart var: kilit durumu, açılma koşulu, coin fiyatı ve
kullanımdaki kamyonun işareti. Seçili kartın kamyonu 3D önizlemede dönüyor.

- **Unlock ve Use ayrı:** Açılan skin kendiliğinden seçilmiyor. Yalnızca sahip olunan skin seçilebiliyor.
- **Satın alma:** Yalnızca oyun içi coin ile ve açık onayla ("Unlock City Mini?"). Çift dokunuş ikinci kez ödemiyor.
  Ödeme SDK'sı yok.
- **Kayıt:** Seçili `skinId` kalıcı; oyun yeniden açılınca aynı skin geliyor. Kayıt başarısız olursa coin ve skin
  bellekte birlikte kalıyor ve sonra birlikte kaydediliyor.
- **Önizleme:** Kendi katmanı (`TruckPreview`, 8), kendi kamerası ve `RenderTexture`'ı. Oyun oturumundan ya da kamyon
  havuzundan hiçbir şey almıyor. Low kalitede daha küçük resim, reduced motion'da dönmüyor.
- **Tema önceliği:** Oyuncunun kendi seçtiği skin, temanın kamyon modelini geçiyor. Yeni model bir sonraki bölümde
  havuza geçiyor.

Ayrıntılar: [docs/GARAGE.md](docs/GARAGE.md).

```bash
cd Tools/dotnet && dotnet test CubeHaul.Tests --filter "FullyQualifiedName~GarageScreenTests"
```

Sahnedeki garaj testleri PlayMode'da (`GarageSceneTests`); bunlar yalnızca Unity Test Runner'da çalışıyor.

## Tema ortamları

Oyundaki her tema, oyun alanının çevresinde kendi 3D ortamını gösteriyor: Animals doğal yaşam (`wild`),
Nature bahçe (`garden`), Cars minyatür şehir ve garaj (`town`), Letters çalışma masası (`desk`), Fruits meyve bahçesi
(`orchard`), Food piknik (`picnic`). Raftaki 71 temanın 59'unun da kendi ortamı hazır (atölye, deniz tabanı, ay
üssü, kış, sınıf…); en yeni 12'sinin henüz yok, onlar düz ahşap masayı gösteriyor.

- **Yalnızca görünüş:** Zemin, ışık, dekor ve ortam parçacığı değişiyor. Rotalar, tahta koordinatları ve dokunmalar
  değişmiyor.
- **Oyun alanı açık:** Dekor tahtanın, rampanın, yolun, slotların, tepsinin ve üst/alt çubukların dışında kalıyor. Bunu 11 ekran oranında
  ve dört kamera açısında testler denetliyor.
- **Veri:** `Gameplay/Environments/environments.json`. Tema, ortamını `themes.json`'da `visual.environment` ile
  adlandırıyor (tema şeması 2). İstenirse bir prefab, kurulan dekorun yerini alabiliyor.
- **Kalite:** Low'da birkaç prop çiziliyor; prop gölgesi ve ortam parçacığı yok. Medium ve High daha fazlasını
  gösteriyor.
- **Lisans:** Dış asset yok, her şey kodla üretiliyor.

Ayrıntılar: [docs/ENVIRONMENTS.md](docs/ENVIRONMENTS.md).

```bash
cd Tools/dotnet && dotnet test CubeHaul.Tests --filter "FullyQualifiedName~EnvironmentTests"
```

## Animasyon ve oyun hissi

Kamyonlar ve kutlama küçük mikro animasyonlar kazandı:

- Kalkışta, frende, küp inerken ve eve dönerken hafif süspansiyon hareketi.
- Kasada squash ve yumuşak oturma.
- Tünelden çıkarken teker tozu.
- Son küpte altın parıltı.
- Kazanınca ikinci bir konfeti dalgası.

Kurallar:

- **Yalnızca görünüş:** Hepsi kamyonun durumundan türetiliyor; simülasyon efektler açıkken ve kapalıyken kare kare aynı.
- **Hız ve pause:** 1x/2x/3x ve pause ile uyumlu.
- **Havuz ve temizlik:** Partiküller üst sınırlı bir havuzda; restart, undo ve tema değişiminde temizleniyor.
- **Ayarlar:** Reduced Motion ve Effects Off yeni efektlerin hepsini kapsıyor.

Ayrıntılar: [docs/FEEL.md](docs/FEEL.md).

```bash
cd Tools/dotnet && dotnet test CubeHaul.Tests --filter "FullyQualifiedName~TruckFeelTests"
```

Sahnedeki ortam testleri PlayMode'da (`EnvironmentSceneTests`); bunlar yalnızca Unity Test Runner'da çalışıyor.

## Kayıt güvenliği

Oyuncunun ilerlemesi (`progress.json`) ve ayarları (`settings.json`) `Application.persistentDataPath`'te tutuluyor.
Her yazma önce `.tmp`'ye yapılıyor, diske yazdırılıp geri okunuyor, sonra yeniden adlandırmayla yerine geçiyor. Bir
önceki geçerli kayıt `.bak` olarak kalıyor, kullanılamayan kayıt `.unreadable` olarak kenara alınıyor. Yazma hangi
adımda kesilirse kesilsin son geçerli kayıt geri yükleniyor. Ayrıntılar: [docs/SAVE_RELIABILITY.md](docs/SAVE_RELIABILITY.md).

- **Editor'de:** **CubeHaul ▸ Progress ▸ Show Saved Progress / Reset Saved Progress / Open Save Folder**.
- **Testler** (kesinti enjeksiyonu, ilerleme ve ayarlar regresyonu):

  ```bash
  cd Tools/dotnet && dotnet test CubeHaul.Tests --filter "FullyQualifiedName~SaveReliabilityTests|FullyQualifiedName~ProgressTests|FullyQualifiedName~FeedbackTests"
  ```

  Sahnedeki kayıt davranışı PlayMode testlerinde (`ProgressSceneTests`, `SettingsSceneTests`); bunlar yalnızca Unity
  Test Runner'da çalışıyor.

## EditMode testleri Unity'nin NUnit'iyle

`dotnet test CubeHaul.Tests` EditMode testlerini NUnit 3.14 ile koşuyor; Unity ise NUnit 3.5 kullanıyor ve bazı
assert'leri farklı değerlendiriyor. Örneğin tuple içindeki bir dizi Unity'de içeriğine göre değil referansa göre
karşılaştırılıyor, bu yüzden 3.14'te geçen bir test Unity'de düşebiliyor. Aynı testler NUnit 3.5 ile de koşuyor; CI'da
`unity-nunit` işleri bu. Ayrıntılar: [docs/UNITY_PROJECT.md](docs/UNITY_PROJECT.md) §6.

```bash
cd Tools/dotnet && dotnet test CubeHaul.UnityNUnitRun
```
