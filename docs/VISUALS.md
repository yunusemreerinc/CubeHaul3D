# 3D Görsel Kalite (Görev 18)

Görünümü mobile uygun, stilize bir 3D'ye taşıyan değişiklikler:

- Biraz daha yatık ortografik kamera.
- Yuvarlatılmış, parlak küpler ve ahşap zemin.
- Kabini ve kasası ayrı okunan kamyon.
- Sıcak ışık ve renkli ortam ışığı.
- 3D yol, şerit çizgileri, tuğla duvarlar ve rampa kapısı.
- Küpün kasaya oturması, toz ve iniş partikülleri, kazanınca konfeti.
- URP kalitesi Low, Medium ve High profillerine ayrıldı.

Oyun kuralları, rotalar, hücre ve dokunma alanları değişmedi. Bu görevde yeni kod yalnızca görünümü üretiyor.

## 1. Kamera ve ışık

| | Değer | Not |
|---|---|---|
| Kamera | Ortografik, eğim **55°** (önceden 60°), yaw yok | Küplerin yan yüzleri daha çok görünür. `ScreenLayout`, `HudLayout` ve tepsi/slot UI'si her eğimde hizalı; 14 ekranda 55° ve 60° test ediliyor. Dock'tan aşağısı (slotlar, tepsi) düz çiziliyor, kutular basık görünmüyor |
| Güneş | Sıcak beyaz (1, 0,96, 0,9), şiddet 1,15, sol üstten (52°, −38°), gölge gücü 0,55 | cube-hunt küplerini sol üstten aydınlatır |
| Ortam | Trilight: gökyüzü açık krem, ufuk sıcak, zemin kahverengimsi | Gölgedeki yüzler griye değil sıcak tona düşer |

## 2. Okunaklı küpler

`RoundedCube` (Gameplay, motordan bağımsız): kenarları ve köşeleri yuvarlatılmış birim küp. cube-hunt'taki yuvarlak,
parlak küplerin karşılığı.

- **Yapı:** Her yüzün ortası düz, kenar bandı 0,16 yarıçapla bükülü. Her kenar iki parçadan oluşuyor; normaller yumuşak, böylece ışık kenarların üstünden kayıyor.
- **Boyut:** 216 köşe, 300 üçgen.
- **Malzeme:** Parlaklık (smoothness) 0,62; kenarlarda belirgin bir parıltı oluşuyor.
- **Okunaklılık:** Aynı renkteki iki komşu küp de, gölge olmadan da ayrı okunuyor.
- **Taban:** Her küpün altında, hücresi büyüklüğünde, kendi renginin %40 koyu tonunda mat ve ince bir taban var
  (`CubeField.BedColor`, `GridPresenter`; her renk tek mesh). Kamera eğik baktığı için her küpün ön yüzü önündeki
  sıranın boşluğunu kapatıyor, sütun aralarını ise hiçbir şey kapatmıyordu: krem tahta açık renkli dikey çizgiler
  olarak görünüyordu. Artık bu aralar küpler arasındaki gölge gibi okunuyor. Küp kamyona alınınca ya da toplanınca
  tabanı da kalkıyor ve altta cube-hunt'taki gibi krem tahta görünüyor. Küp boyu, boşluk ve hücre/hitbox mantığı
  değişmedi.
- **Paylaşım:** Tahtadaki bütün küpler bu mesh'i paylaşıyor. Kamyonun kasasındaki küp de tahtadaki küplerle aynı mesh'i ve aynı materyali kullanıyor; kasaya uçan küp indiğinde birebir aynı görünüyor.

## 3. Kamyon (model sürümü 2)

| Parça | Renk | Neden |
|---|---|---|
| Kabin, kaput | Kasanın rengi | Kamyon kendi kasa rengini taşır |
| Tavan | Rengin açık tonu (beyaza %35) | Kabin yukarıdan seçilir |
| Ön cam, yan camlar, arka cam | Koyu cam | Kabin üç yandan "kabin" okunur |
| Izgara, farlar, tampon | Koyu, krem, koyu ton | Önü belli olur |
| Kasa: taban, yanlar, kapak | Rengin koyu tonu | Kasa kabinden ayrı okunur (cube-hunt: `shade(color, −0.55)`) |
| Kasa ağzı | Açık ton | Kasanın kenarı parlar |
| Stop lambaları | Kırmızı | Arkası belli olur |
| Blob gölge | Yarı saydam koyu dörtgen | Yalnızca Low'da, gölge haritası yokken |

- **Genişlik:** 10,8 birim; cube-hunt'ın 11,4 sınırı içinde.
- **Prefab güncellemesi:** `TruckVisual.ModelVersion` eski bir prefab görürse **Create Game Scene**, prefab'ı kendiliğinden yeniden kurar. Elle **Create Truck Prefab** çalıştırmaya gerek yok.

## 4. Yol (`RoadGeometry` → `RoadView`)

main.ts `drawBoard`, `drawWalls` ve `drawTunnel` 3D'ye taşındı:

- **Halka:** ROAD_W (23) genişliğinde asfalt, iki yanda 2'şer bordür. Bordürlerin 2,5 içinde beyaz kenar çizgileri, ortada sarı kesik çizgi (6 dolu, 7 boş). Köşeler cube-hunt'taki gibi yuvarlak (main.ts `loop(out)`: yarıçap `max(1, 8 + out)`); her köşe çeyreği 8 dilimden oluşuyor, kesik çizgi de köşelerde kavisi izliyor.
- **Giriş yolu:** Rampaya inen giriş yolu; bordürleri, kenar çizgileri ve şeritler arasında kesik beyaz çizgiler var.
- **Duvarlar:** Kapalı kenarlarda tuğla duvar (WALL_T 9,5). Yukarıdan bakınca cube-hunt'taki gibi okunur (draw.ts `brickWall`): harç rengi bir başlığın içine iki sıra tuğla oturur, ikinci sıra yarım tuğla kaydırılmıştır, tuğlalar 11 birim uzunluğunda ve 0,9 birim çıkıntılıdır. Işık her tuğlanın üstünü aydınlatıp yanlarını gölgeler. Duvarın gövdesi koyu tuğla rengindedir. Alt kenar açıksa duvar üstte ve iki yanda, yanlar açıksa yalnızca üstte durur. Yükseklik en az 7 birim ve her bölümde küplerin 1,5 birim üstündedir (küpler 0,9 hücre).
- **Rampa kapısı:** Metal çerçeve, koyu tünel ağzı, üstünde sıcak lamba sırası. Eski düz "Ramp" kutusunun yerini aldı.
- **Çizim maliyeti:** Her renk tek mesh, yolun tamamı yaklaşık 10 draw call. Düz katmanlar gölge düşürmez, alır. Duvarlar ve kapı gölge düşürür.

Rotalar `RoadPathPlanner`'dan gelmeye devam ediyor; yol yalnızca görüntü. Test edilenler:

- Kamyonların sürdüğü her nokta ya asfaltta ya da açık kenarda yol ile tarla arasındaki dar şeritte.
- Hiçbir rota duvardan geçmiyor.
- Hiçbir yol parçası küplerin üstüne binmiyor.

## 4b. Ahşap zemin (`WoodPattern` → `TableView`)

cube-hunt'ın arka planı açık renk ahşap kalaslar. Tahtanın hemen altına, kameranın gördüğü her yeri kaplayan geniş bir
zemin serildi. Ekranda kalaslar yukarı doğru uzanıyor. Zemin tek bir quad ve her yönde ekranın çok ötesine uzanıyor
(tahtadan ~8000 tasarım birimi), böylece geniş bir editör Game penceresinde de kenarı görünmüyor.

- **Doku:** Kodla üretilen 256×256 ahşap; dosya yok.
  - 4 dikey kalas, her biri biraz farklı sıcak bir ton.
  - Her kalasın sol kenarında koyu bir derz, yanında açık bir pervaz, boyunca hafif damarlar.
  - Doku yukarı doğru dikişsiz tekrarlanıyor.
- **Ölçek:** Kalaslar yaklaşık 60 tasarım birimi aralıklı (cube-hunt'taki gibi).
- **Gölge:** Zemin tahtanın gölgesini alıyor.
- **Başka zeminler (Görev 39):** Aynı zemin temanın ortamına göre `GroundPattern` ile çim (`grass`), karo
  (`tiles`) ya da raf temalarının 42 dokusundan birini de giyebiliyor. Bunlar da kodla üretiliyor, açık renkli ve
  dikişsiz. Zemin değişince eski doku yok ediliyor. Ayrıntılar [ENVIRONMENTS.md](ENVIRONMENTS.md)'de.

## 5. Efektler (`ParticleFx`)

Tek bir ParticleSystem istek üzerine yayın yapıyor; bütün efektler tek draw call.

| Efekt | Ne zaman | Tam (High) | Low |
|---|---|---|---|
| Toz | Kamyon küpü yerinden kaldırınca (main.ts `pickUp`) | 3 | 2 |
| Puf | Küp kasaya inince (main.ts `landPuff`) | 4 | 2 |
| Konfeti | "Picture complete!" açılınca, resmin renklerinde | 80 | 24 |

- **Kasaya oturma:** Küp kasaya (LAND_AT) biraz yassılıp genişleyerek iner, yükleme bitene kadar eski boyuna yaylanır.
- **Görev 40:** Kamyon gövdesinin süspansiyon hareketleri, teker tozu, son küp parıltısı, kutlamanın ikinci dalgası,
  partikül havuzunun üst sınırı (Low 160, Medium 320, High 600) ve restart/undo/tema değişiminde temizlik eklendi.
  Ayrıntılar [FEEL.md](FEEL.md)'de.
- **Mevcut animasyonlar duruyor:** Görev 15'teki havalanma ve kavis ile Görev 16'daki tepsi ve slot geri bildirimleri (basma, sallanma, iniş halkası, sayı zıplaması) aynen sürüyor.

## 6. Kalite profilleri

`ProjectSettings ▸ Quality`'de artık üç seviye var. Her biri kendi URP asset'ini kullanıyor, renderer ortak:

| | Low | Medium | High |
|---|---|---|---|
| URP asset | `CubeHaul_URP_Low` | `CubeHaul_URP_Medium` | `CubeHaul_URP_High` |
| Gölge haritası | Yok | Sert, 1024 | Yumuşak, 2048 |
| MSAA | Yok | 2× | 4× |
| HDR | Yok | Yok | Var |
| Çözünürlük ölçeği | 1 | 1 | 1 |
| Kamyon altında blob gölge | **Var** | Yok | Yok |
| Partikül payı | %50 (her efekt en az 1) | %75 | %100 |
| Konfeti | 24 | 48 | 80 |
| Aynı anda en çok partikül (Görev 40) | 160 | 320 | 600 |
| Varsayılan | — | Android, iOS | Masaüstü |

**Low'da korunanlar:** Yuvarlak, parlak ve aydınlatılmış küpler, ahşap zemin, yol ve duvarlar, küpün havalanıp kasaya oturması, toz, puf,
konfeti ve kamyonların altında gölge. Çözünürlük her seviyede tam; sayılar keskin kalır, UI ölçekten zaten etkilenmez.

`VisualQualityApplier`, kalite seviyesi değişince seviyenin profilini (`VisualProfile`) uyguluyor: güneşin gölgesi,
blob gölgeler ve partikül payı. Oyun sırasında seviye değiştirilirse bir sonraki karede uygulanıyor.

**Tema ortamları (Görev 39):** Low'da yalnızca rampanın yanındaki birkaç prop çiziliyor; prop gölgesi ve ortam
parçacığı yok. Medium büyük prop'lara gölge ve %75 parçacık veriyor, High hepsini çiziyor. Kalite değişince ortam bir
sonraki karede yeniden kuruluyor ([ENVIRONMENTS.md](ENVIRONMENTS.md) §4).

## 7. Testler

| Test | Nerede | Ne sınar |
|---|---|---|
| `VisualTests` (22) | EditMode + `dotnet test` | 10 bölümde rotalardaki her nokta asfaltta ya da tarlaya yaklaşma şeridinde; hiçbir rota duvardan geçmiyor; yol küplerin üstüne binmiyor; çizgiler asfaltta. Duvarlar tam kapalı kenarlarda (All 0, Sides 1, Bottom 3). Tuğlalar duvarın içinde, iki kaydırmalı sırada, üst üste binmiyor, aralarında harç görünüyor (draw.ts oranı, ~%72 tuğla). Orta çizgi halka boyunca kesik. Yol köşeleri yuvarlak (keskin dış köşe kesik, rotanın döndüğü nokta asfaltta) ve orta çizgi köşelerde kavisi izliyor. Yuvarlak küp kapalı ve yüzleri dışa dönük; her köşe yuvarlak yüzeyde, keskin köşe yok. Ahşap desen sıcak tonlu; derzler, damarlar ve dikişsiz tekrar test ediliyor. Küp tabanları hücreyi tam kaplıyor, komşu tabanlar birleşiyor, renk küpün %40 koyu tonu. Her kalite seviyesi okunurluğu ve efektleri koruyor |
| `HudModelTests` (değişti) | EditMode | Tepsi ve slotlar 14 ekranda hem 55° hem 60° eğimde sığıyor |
| `UnityProjectTests.EachQualityLevelHasItsOwnUrpProfile` | `dotnet test` | Low/Medium/High sırası, her birinin kendi URP asset'i ve ortak renderer'ı; Low'da gölge, MSAA ve HDR yok; Medium sert gölge ve 2× MSAA; High yumuşak gölge ve 4× MSAA; çözünürlük ölçeği 1; telefonlarda Medium, masaüstünde High |
| `VisualSceneTests` (4) | **PlayMode** | **Kabul:** sahne belirgin şekilde 3D (55° ortografik kamera, yuvarlak parlak küpler, ahşap zemin bütün görüntüyü kaplıyor, sıcak ışık ve trilight ortam; yol, çizgiler, rampa kapısı, kapalı kenarlarda tuğla duvarlar). Low'da Low'un URP asset'i, gölge haritası yok, kamyonlarda blob gölge; küpler kasaya uçuyor ve iniyor, toz ve puf çıkıyor, konfeti Low payıyla. High'da yumuşak gölge, blob yok; oyun sırasında Medium'a geçiş bir karede uygulanıyor. Kasadaki küp tahtadaki küplerle aynı; iniyor, yassılıyor, eski boyuna dönüyor |
| `TruckTests` (değişti) | **PlayMode** | Kabin ve kaput kasanın renginde, kasa koyu tonda, tavan ve kasa ağzı açık tonda; camlar, ızgara, tampon, stop lambaları var; blob gölge kapalı başlıyor, gölge düşürmüyor |
| `GameSceneLayoutTests` (değişti) | **PlayMode** | En büyük bölümün yolu, duvarları ve rampa kapısı 7 ekran boyunda çubukların arasında kalıyor |

## 8. Elle doğrulama

1. Projeyi aç. **Edit ▸ Project Settings ▸ Quality**'de Low, Medium ve High olmalı, her birinin URP asset'i ayrı.
2. **CubeHaul ▸ Setup ▸ Create Game Scene** → Rebuild. Kamyon prefab'ı ve `Art/Materials/Particles.mat` kendiliğinden kurulur.
3. Game penceresini dikey bir çözünürlüğe (ör. 1080×1920) al ve Play. Şunlar görünmeli:
   - Ahşap zemin üzerinde yuvarlak, parlak küpler; köşeleri yuvarlak asfalt yol: kenar ve orta çizgiler, giriş yolu, rampa kapısı ile lambaları.
   - 2. bölümden itibaren tuğla duvarlar.
   - Kabini ve kasası ayrı okunan kamyonlar.
   - Küplerin havalanıp kasaya otururken çıkardığı toz ve puf.
   - Kazanınca konfeti.
4. Oyun sırasında Quality seviyesini Low'a al: gölgeler kalkar, kamyonların altında yumuşak gölge çıkar, efektler sürer.
5. Commit:
   - Sahne.
   - `Truck.prefab`; yeni `TruckAccent`, `TruckTail`, `TruckShadow` materyalleri ve `Particles.mat` (`.meta`'larıyla).
   - Unity bir şey değiştirdiyse `ProjectSettings/QualitySettings.asset`.
