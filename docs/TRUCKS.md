# Geçici 3D Kamyon ve Hareketi (Görev 14)

Low-poly bir kamyon modeli, renklendirme, havuz ve cube-hunt'taki gibi bir hareket. Kamyon planlanan yoldan
([ROADS.md](ROADS.md)) küpüne gidiyor, küpü yüklüyor, dönüyor ve rampadan tünele iniyor. Ticari ya da dış asset yok:
model Unity'nin yerleşik küp ve silindir mesh'lerinden kuruluyor ve sonradan değiştirilebilir.

## 1. Model

`TruckModelBuilder.Build()`, Editor'de **CubeHaul ▸ Setup ▸ Create Truck Prefab** → `Art/Prefabs/Truck.prefab`
(materyaller `Art/Materials/Truck*.mat`).

| Parça | Hiyerarşi | Renk |
|---|---|---|
| Gövde (şasi) | `Body/Chassis` | Kasanın renginin koyu tonu |
| Kabin | `Cabin/Cab`, `Cabin/Hood`, `Windshield`, `Headlight L/R` | Kasanın rengi; cam ve farlar sabit |
| Yük kasası | `Bed/Floor`, `Side L/R`, `Tailgate` | Kasanın rengi; zemin koyu ton |
| Yük | `Bed/Cargo` (7 birimlik küp) | Kasanın rengi; yalnızca yüklüyken görünür |
| Dört teker | `Wheels/Wheel FL, FR, RL, RR` | Koyu lastik; kamyon ilerledikçe döner |

- **Görev 18 (model sürümü 2):** Kabin ve kaput kasanın renginde, tavanı açık tonda; kasa koyu tonda, ağzı açık tonda. Camlar, ızgara, tampon, stop lambaları ve Low kalitede blob gölge eklendi. Ayrıntılar [VISUALS.md §3](VISUALS.md#3-kamyon-model-sürümü-2).
- **Ölçü:** Bir model birimi bir tasarım birimi. cube-hunt'ın kamyonu gibi 21,4 uzun, 11,4 geniş. Model +Z'ye bakıyor, orijini zeminde. Ekranda `carScale` (hücre boyu / 13, 0,5–1 arası) ile küçülüyor.
- **Fizik:** Collider yok.
- **Modeli değiştirmek:**
  1. Yeni modelin köküne `TruckVisual` ekle.
  2. **Paint**, **Trim**, **Cargo** ve **Wheels** alanlarını doldur.
  3. Bunu `World ▸ Trucks › Prefab`'a ata.

  Oyun kodu modelin içine bakmıyor.
- **Görev 38 (skinler):** Aynı çatıda altı model var: classic, mini, retro, offroad, electric, hauler. Oyuncu
  bunları açıp seçebiliyor. Ayrıntılar [TRUCK_SKINS.md](TRUCK_SKINS.md).
- **Görev 48 (büyük kamyon):** Kapasitesi > 1 olan bölümde her model büyük kamyon olarak çizilir
  (`TruckVisual.SetCapacity`, ölçüler `Gameplay/Trucks/CargoLook`):
  - gövde kapasite başına %5 büyük (`BodyScale`); kasada boyalı **yüksek yan kenarlar** (`Rail L/R/Back`, Play'de
    birleşik gövdenin çocuğu, onunla eğilir);
  - kasanın üstünde kapasite başına bir **pip** (`Pip k`): yüklenen küp renginde dolar, kalan yer soluk
    (`TruckFleetView.PipEmpty`);
  - **kargo ankrajları**: `Bed/Cargo` küpü büyük kamyonda görünmez, çocukları (`Cargo k`) küp başına bir yer olur:
    2 → kasa boyunca iki küp, 3 → üstlerinde bir küp, 4 → 2×2 blok (`CargoLook.Slot`, `Fit`; kasanın içinde,
    çakışmadan). `CargoAnchor(k)` k'ıncı küpün yeri.
  - Parçalar ilk büyük kamyonda yaratılır, havuzla korunur; kapasite 1'de gizlenir (klasik kamyon aynen eskisi).

## 2. Renk ve havuz

- **Renk:** Kamyon, gönderildiği kasanın rengine boyanıyor (cube-hunt'taki gibi). Her renk için tek bir boya ve tek bir koyu ton materyali var; aynı renkteki kamyonlar aynı materyali paylaşıyor.
- **Havuz (`TruckPool`):** Kamyon gönderilince havuzdan alınıyor, tünele inince geri veriliyor. En çok aynı anda yolda olan kadar kamyon üretiliyor.

### Çizim maliyeti

Model yaklaşık 28 parçadan oluşuyor; her biri ayrı bir renderer ve ayrı bir gölge çizimi. Tahtada çok kamyon
olduğunda bu FPS'i düşürüyordu. Play'de kamyon ilk boyandığında (`TruckVisual.SetPaint`) kendi kendine hareket
etmeyen parçalar birleştiriliyor: tekerlekler, kargo küpü ve blob gölge dışındaki her şey tek bir mesh'e giriyor,
malzeme başına bir alt mesh oluyor. Kamyon başına yaklaşık 20 renderer ve gölge çizimi yerine 1 tane kalıyor.

- **Malzeme yuvaları:** Boya, koyu ton ve açık ton yuvaları her gönderimde kasanın rengine göre değişiyor. Cam,
  far ve stop lambası yuvaları sabit kalıyor.
- **Parçalar:** Yerlerinde duruyor, yalnızca renderer'ları kapalı. Modelin yapısı ve `Paint` / `Trim` / `Accent`
  listeleri değişmiyor.
- **Havuz:** Birleştirme kamyon başına bir kez yapılıyor ve havuzdan yeniden kullanımda korunuyor.
- **Editör:** Edit modunda birleştirme yapılmıyor; prefab ve sahne olduğu gibi kalıyor.

## 3. Hareket (`Gameplay/Trucks/TruckMotion`, motordan bağımsız)

`main.ts`'teki araç güncellemesinin portu:

| Davranış | Değer |
|---|---|
| Hız | 200 tasarım birimi/sn (`CAR_SPEED`), oyun hızıyla çarpılır |
| Yol | Rotanın ara noktaları arasında düz; `Out` (tünel → yol → giriş → park), `Home` (aynı yoldan geri → tünel) |
| Dönüş | Burun bir sonraki noktaya en fazla **14 rad/sn** döner (yüklerken küpe doğru 10 rad/sn); köşelerde ani dönüş yok |
| Şerit | Yolda ve rampa önünde gidiş yönünün sağına 5,8 · ölçek kayar; tarlanın içinde ortadan gider (`laneShare`) |
| Varış | Park noktasına gelince `Arrived`: küp o an toplanır (`main.ts pickUp`) |
| Yükleme | 0,42 sn (`LOAD_TIME`); küp yüklemenin %78'inde kasaya iner (`LAND_AT`) |
| Tünel | Çıkarken ilk 28 birimde büyüyerek ve yükselerek görünür olur, inerken küçülerek kaybolur (`RAMP_FADE`) |

Hareket, rotanın kırık çizgisini birebir izliyor ve yumuşaklığı burnun dönüşünden geliyor. Köşeleri yuvarlamak varış
zamanlarını, dolayısıyla hangi küplerin ne zaman açılacağını değiştirirdi (R-07).

**Büyük kamyon (Görev 48, [MECHANICS.md](MECHANICS.md) §8):** yükleme sürerken oturum bir sonraki küpü claim ederse
kamyona bir **bacak** verilir (`ContinueTo`, `RoadPathPlanner.PlanLeg`: park noktasından açık hücrelerden ya da yoldan
dolaşarak, kısa olanı). Yükleme bitince kamyon eve değil bacağa çıkar (`Legs`++, tünel solması yok) ve yeniden yükler.
`Load` kasadaki küp sayısı, `CargoShown` görünen (yüklenen küp `LAND_AT`'ten sonra). Yükleme animasyonu küp başına:
kalkan küp k'ıncı ankraja uçar, iner, kendi toz bulutuyla (`Landings` küp başına bir). Klasik kamyonda hiçbir şey
değişmez.

## 4. Sahnede

- **Bileşen:** `World ▸ Trucks` (`TruckFleetView`).
- **Oyunda (Görev 15):** `Bind(session, grid)` ile bir `GameSession`'ın kamyonlarını gösterir. Kamyonları oturum hareket ettirir, `Render(alpha)` çizer. Varışta küp ızgaradan alınıp kasaya uçar ([SESSION.md](SESSION.md)).
- **Elle:** `Send(route, cube, cellSize, ring, color)` bir kamyon gönderir. Her karede (`AutoStep`) ya da `Step(saniye)` ile ilerler. `Arrived` olayı oyunun `Collect`'ini çağırmak içindir (testler).
- **Otomatik oynatıcı:** Görev 15'ten beri `Game ▸ Game Loop` (`GameSessionDriver › Auto Play`, varsayılan açık).

## 5. Testler

| Test | Nerede | Ne sınar |
|---|---|---|
| `TruckMotionTests` (12) | EditMode + `dotnet test` | Kamyon rotasının uzunluğu / hız sürede varıyor, 0,42 sn yüklüyor, aynı yoldan dönüp tünel noktasında bitiyor. Her karede rotanın üstünde ve dönüşü 14 rad/sn'yi geçmiyor (40 rotada). Yüklerken küpe dönüyor. Yolda sağ şeritte, tarlada ortada. Tünelde görünmüyor. Küp %78'de kasada. `turnToward` kısa yönden dönüyor. Rocket bölümü baştan sona: küp başına bir kamyon, hepsi eve dönüyor |
| `GameAllocationTests.MovingATruckAllocatesNothing` | `dotnet test` | Kamyon hareketi bellek ayırmıyor |
| `BigTruckTests` (22 / 30) | EditMode + `dotnet test` | Bacaklar, `ContinueTo`, `CargoShown`, `CargoLook` yerleşimi ([MECHANICS.md](MECHANICS.md) §13) |
| `BigTruckSceneTests` (3) | **PlayMode** | Büyük kamyonun kenarları, pip'leri, gövde ölçeği; küp küp ankraja yükleme; havuzdan klasik bölüme temiz dönüş |
| `TruckTests` (6) | **PlayMode** | Modelde gövde, kabin, kasa, yük ve 4 teker var, collider yok, ölçüler doğru. Play'de kamyonun sabit parçaları tek renderer'da birleşiyor: en çok 7 renderer çiziliyor, hiçbir köşe kaybolmuyor, alt mesh sayısı malzeme sayısına eşit, boya ve koyu ton yuvalarda, gövde gölge düşürüyor. Sahnede bir kamyon kasanın rengine boyanıyor, rotasını izliyor (model konumu ve yönü hareketle aynı), varınca küp toplanıyor, rampadan tünele iniyor ve havuza dönüyor. Üç tur gönderimde aynı kamyonlar kullanılıyor; tünelde gizlenmiş kamyon da havuza dönüyor. Çilek kamyonlarla baştan sona oynanıyor |

## 6. Elle doğrulama

1. **CubeHaul ▸ Setup ▸ Create Game Scene** → Rebuild. `Art/Prefabs/Truck.prefab` ve `Truck*.mat` oluşur, sahneye `World ▸ Trucks` eklenir.
2. Play (Görev 15'ten beri bölüm kendiliğinden oynanır, [SESSION.md §7](SESSION.md#7-elle-doğrulama)). Kamyonlar rampadan çıkıp yolu izliyor, küplere gidiyor; küpler kamyon varınca kasaya uçuyor, kamyonlar küp kasada geri dönüp rampaya iniyor.
3. Commit: sahne, `Truck.prefab` ve `Truck*.mat` (hepsi `.meta` dosyalarıyla).
