# Joker kamyon — Wild Truck (Görev 34)

**Wild Truck**, oyuncunun tahtada seçtiği bir küp için kamyon gönderen isteğe bağlı bir güçlendirici. Seçilen küp her
renkten olabilir. Joker kamyon, o rengin henüz gönderilmemiş kamyonlarından **tam birinin yerine** geçiyor: fazladan
küp ya da kapasite yaratmıyor.

Varsayılan olarak **kapalı**. Klasik oyun ve 44 klasik bölüm cube-hunt ile birebir aynı kalıyor. Kurallar, kamyon
sırası, kayıt şeması, `published-levels.json`, `themes.json` ve golden/parity fikstürleri değişmedi. Klasik oyun yeni
kodu hiç çağırmıyor.

## 1. Parçalar

| Dosya | Görev |
|---|---|
| `Domain/Crate.cs` | `WildSource`: joker kamyonun hangi kasanın kamyonunun yerine geçtiği. Kasa slotta mı, tepside mi, kalan sayısı, boşaldı mı |
| `Domain/GameEngine.cs` | `FindWildSource` (kasa seçme kuralı, salt sorgu) ve `WildDispatch` (tek adımlık hamle) |
| `Gameplay/Session/GameSession.cs` | `SendWildTruck`, `WildBlockerFor`, `WildTrucksSent`, `WildTruckSent` olayı |
| `Gameplay/Session/DispatchScheduler.cs` | `CancelFlight`: slotuna uçarken boşalan kasanın uçuşu bitiyor |
| `Gameplay/Trucks/TruckMotion.cs` | `Wild`: kamyon oyuncunun gönderdiği joker kamyon mu (kopyada da korunuyor) |
| `Gameplay/Wild/WildTruck.cs` | `WildBlock` (neden) ve `WildTexts`. Motorsuz |
| `Gameplay/Boosters/BoosterPolicy.cs` | `BoosterKind.WildTruck` |
| `Gameplay/Undo/SessionUndo.cs` | Hamleden sonra joker kamyon gönderildiyse o hamle geri alınamıyor (`UndoBlock.WildTruckSince`) |
| `Gameplay/Hud/HudModel.cs` | Tepside boşalan kasanın arkasındakiler bir sıra öne kayıyor (animasyon) |
| `Presentation/Session/GameSessionDriver.cs` | `WildTruckEnabled` (mod), `WildPolicy`, `WildBlocker`, `WildBlockerFor`, `SendWildTruck` |
| `Presentation/Trucks/TruckVisual.cs`, `TruckFleetView.cs` | Joker kamyonun işareti: kabinin üstünde altın renkli bir elmas |
| `UI/Wild/WildTruckController.cs`, `WildPickCatcher.cs` | Alt çubuktaki **Wild**, küp seçme, iptal, neden kartı |
| `UI/GameSceneComposer.cs` | Alt çubukta gizli **Wild** düğmesi; "Wild Truck" katmanı |

## 2. Hamle: tek mantıksal işlem

`GameEngine.WildDispatch(cell)` aynı adımda üç şeyi yapıyor:

1. Seçilen küp **sahipleniliyor** (claim). Normal kamyonlarda olduğu gibi tahtada kalıyor ve arkasındakileri kapatmayı
   sürdürüyor.
2. Aynı renkteki bir kasanın sayısı **bir düşüyor**. Kasa aşağıdaki kuralla seçiliyor.
3. Sayısı sıfıra inen kasa **kalkıyor**:
   - Slottaysa slot boşalıyor. `CrateEmptied` olayı gelir; kasa slotuna uçuyorsa uçuşu bitiyor ve hiç inmiyor.
   - Tepsideyse sütunundan çıkıyor ve arkasındakiler bir sıra öne kayıyor.

Bu üçü ya birlikte oluyor ya hiç olmuyor. Reddedilen bir istek hiçbir şeyi değiştirmiyor.

Kamyon sonra her kamyon gibi yoluna devam ediyor:
- Rampa şeridine giriyor (`TruckFleet.Send`).
- Normal bir kamyonun alacağı yolu kullanıyor (`RoadPathPlanner.PlanTruck`), yani kapalı duvardan geçmiyor.
- Küpüne varınca onu topluyor (`GameEngine.Collect`), yüklüyor ve eve dönüyor.

Slotlar ve bekleme süreleri bu hamleden etkilenmiyor. Kamyonun `Slot` değeri −1.

### Kasa seçme kuralı (deterministik)

Seçilen küpün rengindeki kasalar arasından ilk uygun olan alınıyor:

1. **Slota inmiş kasalar**, en düşük slot numarasından başlayarak.
2. **Tepsideki kasalar**: önce ön sıra, her sırada soldan sağa.
3. **Slotuna hâlâ uçan kasalar**, en son.

Neden bu sıra:
- Slottaki kasa zaten oyunda; onu boşaltmak bir slot açabilir.
- Uçan kasaya en son dokunuluyor, çünkü onu boşaltmak uçuşunu iptal ediyor.

Aynı durumda hep aynı kasa seçiliyor.

**Çok renkli kasa (Görev 45, [MECHANICS.md](MECHANICS.md) §5):** kasa, kamyonu kalan her rengi için o rengin kasası
sayılıyor ve yukarıdaki sırada yerini alıyor. Joker kamyon kasanın yalnızca küpün renginin kotasından bir kamyon
düşüyor; diğer renklerin kotası değişmiyor. Kotası bitmiş renk için kasa kaynak değil: başka rengin kamyonu o küpü
asla taşımıyor. `WildSource.Color` taşınan renk, `CountLeft` kasanın kalan bütün kamyonları. Bütün kotalar bitince
kasa slottan ya da tepsiden çıkıyor.

**Katmanlı küp (Görev 46, [MECHANICS.md](MECHANICS.md) §6):** yığına dokunmak her zaman **üstteki** küpü seçer;
alttaki küp üstteki toplanana dek seçilemez. Üstteki toplanınca alttaki sıradan bir küp gibi seçilir ve kendi renginin
kasasından kamyon alır. Kural değişmedi: joker kamyon `Board`'un hedef ve erişim kurallarını kullanır.

## 3. Muhasebe ve değişmez kural

Her renk için şu eşitlik oyunun her anında geçerli:

> **Henüz gönderilmemiş kamyonlar** (tepsideki ve slotlardaki kasaların o renkteki sayıları; çok renkli kasada o
> rengin kotası) = **sahiplenilmemiş kalan küpler**

Joker kamyon bir küpü sahipleniyor ve aynı renkten bir kamyonu düşüyor; iki taraf birlikte bir azalıyor.

EditMode testleri şunları sınıyor:
- Eşitlik tüm bölümlerin başında geçerli.
- Normal ve joker kamyonların karıştığı tam oyunlarda her 50 karede bir geçerli. Bu oyunlar beş bölümde oynanıyor ve
  sonuna kadar kazanılıyor.
- Gönderilen kamyon sayısı, başlangıçtaki küp sayısına eşit.
- Her küp tam bir kez toplanıyor.
- Boş kasa kalmıyor.

## 4. Ne zaman reddediliyor (`WildBlock`)

| Neden | Ne zaman |
|---|---|
| `Disabled` | Mod kapalı (varsayılan, klasik oyun) |
| `NotPlaying` | Başlangıç ekranı, menü açık ya da oyun duraklatılmış |
| `Locked` | Öğretici sürüyor |
| `Won` | Resim tamamlandı |
| `Stuck` | Oyun tıkandı. Joker kamyon tıkanmış oyunu kurtarmıyor; tıkanma paneli eskisi gibi (Undo, +1 Slot, Retry) |
| `NoneLeft` | Bölüm başına konan sınır doldu |
| `NoCube` | O hücrede küp yok, ya da dokunuş resmin dışında |
| `Claimed` | O küp için zaten bir kamyon yolda |
| `Hidden` | Gizemli küp, rengi henüz açılmadı (Görev 42, [`MECHANICS.md`](MECHANICS.md)); `Unreachable`'dan önce bakılır |
| `Frozen` | Buzlu küp, buzu henüz erimedi (Görev 43, `wild.block.frozen`: "That cube is still frozen."); `Hidden`'dan sonra, `Unreachable`'dan önce bakılır |
| `KeyLocked` | Kilitli küp, anahtarı henüz toplanmadı (Görev 44, `wild.block.key_locked`: "That cube is locked: collect its key first."); `Frozen`'dan sonra, `Unreachable`'dan önce bakılır. Kapı küp olmadığından `NoCube` |
| `Unreachable` | O küpe henüz yol yok; önce önündeki küplerin gitmesi gerekiyor |
| `NoTruckLeft` | O renkten kamyonu kalan kasa yok. Muhasebe doğruyken olmuyor ama yine de denetleniyor |

**Tıkanmış oyun:** Tıkanmış bir oyunu kurtarmak için açık bir kural ve ayrı bir mod gerekirdi. Bu sürümde böyle bir
kurtarma yok, bu yüzden tıkanmış oyunda joker kamyon reddediliyor ve tıkanma ekranının varsayılan davranışı değişmedi.

## 5. Mod ve kullanım

- **Mod:** `GameSessionDriver.WildTruckEnabled` (Inspector'da "Wild Truck"). Varsayılan değeri kapalı. Açılınca alt
  çubukta **Wild** düğmesi görünüyor ve orta düğmeler yer açmak için sıkışıyor:

  | Düğme | Merkezden konum | Genişlik |
  |---|---|---|
  | +1 Slot | −81 | 62 |
  | Hint | −22 | 48 |
  | Undo | +31 | 50 |
  | Wild | +86 | 52 |

  Mod kapalıyken düğme gizli ve alt çubuk eskisiyle aynı. Mod kaydedilmiyor. Görev 35'ten beri alt çubuğu
  `BoosterBar` diziyor (Shuffle ile birlikte açıkken düzen: `SHUFFLE.md` §7).
- **Kullanım:** `GameSessionDriver.WildPolicy` (ortak `BoosterPolicy`). Varsayılan değeri ücretsiz ve sınırsız; bölüm
  başına bir sınır konabiliyor.
  - Yalnızca gerçekten gönderilen joker kamyon bir kullanım sayılıyor. Reddedilen ya da iptal edilen bir seçim bir şey
    harcamıyor.
  - Yeni bölüm ya da yeniden başlatma sayacı sıfırlıyor.
  - Ekonomi entegrasyonu Görev 37'de. Hiçbir şey kaydedilmiyor.
- **Undo ile:** Bir dokunuştan sonra joker kamyon gönderildiyse o dokunuş geri alınamıyor
  (`UndoBlock.WildTruckSince`: "A Wild Truck was sent after that move, so it can't be undone."). Böylece geri alma joker
  kamyonu geri vermiyor. Sonraki dokunuş yine geri alınabiliyor; geri gelen oyunda o joker kamyon gönderilmiş olarak
  kalıyor (`WildTrucksSent`).

## 6. Arayüz

1. **Wild**'a basınca seçme başlıyor. Üstteki kart "Tap a cube for the Wild Truck." diyor ve düğme **Cancel** oluyor.
2. Resimdeki bir küpe dokunmak onu seçiyor. Dokunulan nokta, kameradan atılan ışının küplerin üst yüzü düzlemini kestiği
   yerde hücreye çevriliyor (`WildTruckController.CellAt`).
   - Uygun bir küp seçilirse joker kamyon hemen yola çıkıyor ("Wild Truck on its way!").
   - Uygun olmayan bir küp seçilirse (yolu yok ya da zaten bir kamyon gidiyor) nedeni gösteriliyor ve seçme sürüyor.
3. Resmin dışına dokunmak ya da düğmeye yeniden basmak seçmeyi iptal ediyor ("Wild Truck cancelled.").
4. Oyun oynanmaz hale gelince seçme kendiliğinden bitiyor: kazanma, tıkanma, duraklatma, menü, öğretici, başka bölüm,
   yeniden başlatma ya da geri alma.
5. Seçme sırasında tepsiye dokunulamıyor: tam ekran, görünmez bir yakalayıcı o tek dokunuşu alıyor. Oyunun kendisi ise
   akmaya devam ediyor.
6. Joker kamyon gönderilemiyorsa düğme gri görünüyor ama basılabiliyor; basınca nedeni gösteriliyor.
7. Joker kamyonun kabininin üstünde **altın renkli bir elmas** var (`TruckVisual.SetWild`). Normal kamyonlarda bu
   işaret yok.

## 7. Testler

- **EditMode, `WildTruckTests` (17 test).** Sınadıkları:
  - tüm bölümlerde başlangıç muhasebesi;
  - kasa seçme kuralı: tepside ön sıra önce ve soldan sağa; inmiş slot önce; uçan kasa en son;
  - boşalan kasanın slotu boşaltması ya da tepside arkasındakileri öne kaydırması;
  - boşalan uçan kasanın hiç inmemesi;
  - kamyonun planlanan yolu kullanması ve küpünü bir kez toplaması;
  - redlerin hiçbir şeyi değiştirmemesi;
  - tıkanmış ve kazanılmış oyunlar;
  - kamyonu kalmamış renk;
  - normal ve joker kamyonlarla beş tam oyun;
  - Undo ile etkileşim;
  - kopyanın ve aynı girdinin aynı oyunu vermesi;
  - kullanım sınırı ve metinler.
- **PlayMode, `WildTruckSceneTests` (4 test).** Sınadıkları:
  - mod kapalıyken alt çubuğun eskisi gibi kalması;
  - mod açıkken düğmelerin üst üste binmemesi;
  - ekrandan hücreye dönüşüm;
  - seçme, gönderme ve işaret;
  - neden kartı, iptal ve kullanım sınırı;
  - başlangıç ekranı, öğretici ve tıkanma;
  - Undo ile etkileşim.

```bash
cd Tools/dotnet && dotnet test CubeHaul.Tests --filter "FullyQualifiedName~WildTruckTests"
```

PlayMode testleri yalnızca Unity Test Runner'da çalışıyor.
