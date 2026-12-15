# Animasyon, Efekt ve Oyun Hissi (Görev 40)

Kamyonlara ve kutlamaya küçük, tutarlı mikro animasyonlar eklendi. Hepsi yalnızca görünüş:

- Simülasyona hiçbir şey yazmıyorlar.
- Küpün toplanma anını, hedef seçimini, kamyon hızını ve kazanma anını oyun belirliyor; efektler yalnızca bunları gösteriyor.
- Aynı bölüm aynı dokunuşlarla, efektler açıkken, kapalıyken, Reduced Motion'da ve Low'da kare kare aynı oyunu veriyor.
  Bunu bir PlayMode testi denetliyor (§6).

## 1. Neler eklendi

| Efekt | Ne zaman | Nereden türetiliyor | Kod |
|---|---|---|---|
| Teker dönüşü | Kamyon sürerken (Görev 14'ten beri) | Kat edilen yol (`TruckMotion.Odometer`) | `TruckVisual.Roll` |
| Kalkışta çömelme | Tünelden çıkarken burun hafif kalkıyor | Kat edilen yol, 4–40 birim arası | `TruckFeel.Body` |
| Frende burun eğilmesi | Küpün yanında dururken | Yükleme ilerlemesi (`LoadProgress`) ilk %40 | `TruckFeel.Body` |
| Süspansiyon çökmesi | Küp kasaya inerken gövde hafif çöküp toparlanıyor | `LoadProgress`, LAND_AT'tan sonraki %22 | `TruckFeel.Body` |
| Dönüş kalkışı | Küpü alıp eve dönerken burun hafif kalkıyor | Park noktasından yol boyunca uzaklık (< 30 birim) | `TruckFeel.Body` |
| Kasada squash/settle | Küp yassılıp genişleyerek iniyor, yumuşakça eski boyuna dönüyor (iniş penceresi 1x'te ~5 kare; zıplama orada titreme gibi göründüğü için tek yönlü) | `LoadProgress` (LAND_AT → 1) | `TruckFeel.CargoSettle` |
| Teker tozu | Kamyon tünelden yola tam çıktığında, bir kez | `Fade` 1'e ulaştığında | `ParticleFx.Kick` |
| Kaldırma tozu | Küp tahtadan kalkarken (Görev 18'den beri) | Oturumun `CubeCollected` olayı | `ParticleFx.Dust` |
| İniş pufu | Küp kasaya inerken (Görev 18'den beri) | `CargoVisible` ilk kez doğru olduğunda | `ParticleFx.Puff` |
| Son küp vurgusu | Bölümün son küpü kasaya inince: altın ve küpün renginde parıltı, daha belirgin squash | Toplama anında `Board.Remaining == 0` | `ParticleFx.Sparkle` |
| Kazanma kutlaması | "Picture complete!" açılınca konfeti, 0,45 sn (oyun zamanı) sonra iki yandan ikinci, küçük dalga | Akışın `Won` ekranı | `VisualQualityApplier.Celebrate` |

Gövde hareketleri yalnızca gövdeyi, kasadaki küpü ve Wild Truck işaretini döndürüyor. Tekerler ve blob gölge yolda
kalıyor. Hareketler sınırlı: en çok 0,06 rad (≈3,4°) eğim ve 0,5 model birimi çökme.

## 2. Zamanlama: neden 1x/2x/3x, pause ve undo ile uyumlu

- **Gövde ve kasa animasyonları zamanlayıcı kullanmıyor.** Her biri kamyonun o anki durumunun saf bir fonksiyonu:
  kat edilen yol, yükleme ilerlemesi, park noktasına uzaklık. Bu nedenle:
  - 2x ve 3x'te aynı yolu daha hızlı oynuyor.
  - Oyun durunca duruyor.
  - Undo'dan sonra kamyonun kaldığı yerden aynı pozla sürüyor.
- **Partiküller oyunun saatine bağlı.** Sürücü her karede `TruckFleetView.SetClock(Paused, Speed)` çağırıyor:
  - Pause'da ParticleSystem duraklıyor ve hiçbir parçacık ölmüyor.
  - 2x/3x'te `simulationSpeed` oyunun hızına eşit.
- **Kazanmanın ikinci dalgası da oyun zamanını bekliyor.** Pause'da bekliyor; 3x'te üç kat çabuk geliyor.
- **Her olay bir kez gösteriliyor.** Kamyon başına bayraklar tutuluyor: `Emerged`, `Landed`, `Final`. Undo'dan sonra
  `Adopt` bunları kamyonun durumundan kuruyor; zaten çıkmış bir kamyona ikinci toz, zaten inmiş bir küpe ikinci puf
  verilmiyor.

## 3. Havuz, üst sınır ve iptal

- **Tek havuz:** `ParticleFx` tek bir ParticleSystem. Bütün efektler aynı havuzdan geliyor ve tek draw call'la çiziliyor.
- **Üst sınır:** Aynı anda en çok `VisualProfile.MaxParticles` parçacık yaşıyor. Low 160, Medium 320, High 600
  (Görev 18'deki tek sabit 600'dü). Sınırı aşan istek kırpılıyor; kırpılan sayı `Dropped`'da tutuluyor.
- **İptal:** Restart, undo, yeni bölüm ve tema değişimi aynı yerden geçiyor (`TruckFleetView.Bind`). Orada
  `ParticleFx.Clear()` çağrılıyor ve şunlar oluyor:
  - Yaşayan bütün parçacıklar siliniyor.
  - Bekleyen ikinci dalga iptal ediliyor.
  - Rastgele sayılar tohumdan yeniden başlıyor.
- **Kendi rastgele sayıları:** `ParticleFx` artık `UnityEngine.Random` kullanmıyor; kendi tohumlu `System.Random`'ı
  var (varsayılan tohum 40, `Seed(int)` ile değişir). Oyunun hiçbir yeri bu sayıları okumuyor. Aynı olaylar aynı
  efektleri veriyor, bu da yan yana görüntü karşılaştırmasını mümkün kılıyor (§5).

## 4. Ayarlar

| Ayar | Gövde/kasa hareketi | Teker tozu, son küp parıltısı | Kaldırma tozu, iniş pufu | Konfeti (iki dalga) |
|---|---|---|---|---|
| Normal | Var | Var | Var | Var |
| Reduced Motion | **Yok** (gövde sabit, küp squash'sız) | **Yok** | Var (oyunun temel geri bildirimi) | **Yok** |
| Effects Low | Var | Low payıyla | Low payıyla | 24 + 2×6 |
| Effects Off | Var (Reduced Motion ile kapanır) | **Yok** | **Yok** | **Yok** |

- **Düşük ayarda korunan temel geri bildirim:** Küp tahtadan kalkıyor, kavisle kasaya uçuyor ve kasada görünüyor.
  Kamyon dönüp tünele iniyor. Tepsi ve slot geri bildirimleri (Görev 16/23) sürüyor. Effects Off'ta bile kasadaki küp
  bunu gösteriyor.
- **Renk ve okunabilirlik:**
  - Kasadaki küp tahtadaki küplerle aynı mesh ve malzemede kalıyor.
  - Renk sembolleri (Görev 23) değişmiyor.
  - Son küp parıltısı küpün çevresinde; rengini ya da sembolünü örtmüyor.
  - Altın, oyundaki tek altın olan Wild Truck işaretiyle aynı ton.

## 5. Unity Editor'de sabit tohumlu örnek ve karşılaştırma görüntüsü

Kaynakta gerçek cihaz ölçümü yok, o yüzden bu belge FPS iddiası taşımıyor. Görsel karşılaştırma için:

1. **CubeHaul ▸ Setup ▸ Create Game Scene** → Rebuild, sonra sahneyi aç.
2. Hierarchy'de **Session** (`GameSessionDriver`):
   - **Auto Play**'i aç; kararları otomatik oyuncu verir ve her seferinde aynıdır.
   - **Speed**'i 1 yap.
3. Game penceresini 1080×1920'ye al.
4. Kare adımını sabitlemek için Unity Recorder kullan (**Window ▸ General ▸ Recorder**; paket kurulu değilse Package
   Manager'dan `com.unity.recorder`). Recorder'da kare hızını "Constant" ve 60 fps yap; böylece her kayıt aynı
   karelerden oluşur.
5. Play. `ParticleFx` tohumu 40, her restart'ta yeniden başlar. Aynı ayarla iki kayıt aynı kareleri vermeli.
6. Ayarlar panelinden (dişli) sırayla şunları dene; her biri için aynı kare aralığını kaydet:
   - Normal
   - Reduced Motion
   - Effects Low
   - Effects Off
7. Karşılaştır:
   - Kamyonların konumu ve küplerin sırası her kayıtta aynı olmalı. Simülasyon aynı; bunu §6'daki test kare kare denetliyor.
   - Farklar yalnızca gövde eğimi, squash ve partiküller olmalı.
8. Recorder yoksa Play'den sonra Editor'ün **Pause** ve **Step** düğmeleriyle (Ctrl+Alt+P) kare kare ilerle. Bu yolda
   kare süresi gerçek zamana bağlı, bu yüzden partiküller birebir aynı olmayabilir; kamyon ve küp konumları yine aynıdır.

## 6. Testler

| Test | Nerede | Ne sınar |
|---|---|---|
| `TruckFeelTests` (7) | EditMode + `dotnet test` | Tam bir yolculukta (strawberry, armadillo) kalkış, fren, iniş çökmesi ve dönüş kalkışı var; tünelde dinlenme. Eğim ve çökme sınırlı, 1/240 sn adımda hiçbir sıçrama yok. Reduced Motion'da hep dinlenme ve squash yok. Efekti okumak yolculuğu değiştirmiyor (okunan ve okunmayan kopya aynı). 1x ve 3x aynı noktada aynı poz. Squash iniş anında en geniş, son küpte daha belirgin, hiç daralmadan tek yönlü 1'e dönüyor; 1x'te inişten sonraki karede hâlâ görülüyor. Partikül havuzu Low < Medium < High ≤ 600, Effects Off'ta 0 |
| `FeelSceneTests` (6) | **PlayMode** | **Kabul:** Strawberry'nin bütün oyunu Medium, High, Low, Effects Off, Reduced Motion ve hepsi birden ayarlarında kare kare aynı. Her olay bir efekt: küp başına bir toz ve bir puf, kamyon başına bir teker tozu, tek bir son küp parıltısı; yayılan her parçacık bu hesaba uyuyor; tek kutlama, ikinci dalga bir kez. Restart ve yeni bölüm hiçbir parçacık ve bekleyen dalga bırakmıyor. Reduced Motion'da gövde sabit ve squash yok; toz ve puf kalıyor, konfeti yok. Effects Off'ta tek parçacık yok, küpler yine kasaya iniyor. Pause parçacıkları, pozları ve ikinci dalgayı donduruyor; devam edince dalga geliyor. Aynı tohum aynı parçacıkları veriyor ve havuz sınırı aşılamıyor |

```bash
cd Tools/dotnet && dotnet test CubeHaul.Tests --filter "FullyQualifiedName~TruckFeelTests"
```

PlayMode testleri yalnızca Unity Test Runner'da çalışıyor (**Window ▸ General ▸ Test Runner ▸ PlayMode ▸
FeelSceneTests**); CI PlayMode testlerini çalıştırmıyor.

## 7. Bilinen sınırlar

- **Undo sonrası son küp:** Bir undo, son küpü yüklenmekte olan bir oyunu geri getirirse o küp "son küp" olarak
  işaretlenmiyor; parıltı ve güçlü squash çıkmıyor. Undo kazanılmış oyunda kapalı olduğundan pratikte görülmüyor.
- **Gövde pozu Play modunda:** Gövde pozu yalnızca birleştirilmiş gövdeye (Play modunda, ilk boyamada kurulur)
  uygulanıyor. Edit modunda prefab'ı incelerken gövde dinlenmede.
- **Viraj yatışı yok:** Virajda yatma bilinçli olarak eklenmedi. Rota noktalarında yön aniden değiştiği için yatış
  süreksiz olurdu.
