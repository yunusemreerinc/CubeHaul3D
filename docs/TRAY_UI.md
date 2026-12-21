# Dokunmatik Tepsi ve Slotlar (Görev 16)

cube-hunt'taki tepsi ve slotlar Unity UI (uGUI) ile çiziliyor:

- Kolonlar ve yığınları: öndeki kasa tam boy, arkadakiler küçük ve soluk.
- İlk boş slota uçan renkli kasalar.
- Sayaçlar, ilerleme çubukları ve "blocked" durumu.

Fare ve dokunma, Input System üzerinden aynı yoldan geçiyor ve aynı hamleyi üretiyor. Arayüz oyun mantığını
tekrarlamıyor: neyin nerede olduğunu `GameState`'ten okuyor, hamleyi `GameSession.Tap` → `GameEngine.Tap` ile yapıyor.

> **Kolon sayısı:** Görev metni "dört kolonluk tray" diyor. Mevcut oyunda (cube-hunt @ 559dfd9) ve 10 bölüm dosyasının
> hepsinde tepsi **5 kolon**. Arayüz kolon sayısını bölümün verisinden alıyor: 4 kolonlu bir bölüm aynı kodla çalışır,
> kolonlar ortalanır.

## 1. Parçalar

| Katman | Sınıf | Görev |
|---|---|---|
| Gameplay | `HudModel` | main.ts'nin çizim durumu, motordan bağımsız. Her kasanın dokunulduğu andaki sayısı (ilerleme çubuğu için), uçan kasanın kalktığı yer, kolonların kayması (`columnTargetX`), sıraların yükselmesi, basma çukuru, dolu slotta titreme, iniş, sayı zıplaması, boşalan kasanın ayrılması. Hepsi gerçek zamanda. Kural kararı yok |
| Gameplay | `HudLayout` | Tasarım noktası → ekran. Tepsi ve slotlar main.ts'de tahta ve rampayla aynı 420×900 sayfada. Dock'un üst kenarı (`DesignLayout.HudTop` = 532) kameranın zeminde gösterdiği yerde, rampanın hemen altında. Oradan aşağısı düz çiziliyor: yatay ve düşey ölçek aynı (`ScreenLayout.HudToScreen`), kutular cube-hunt'taki oranlarını koruyor |
| Gameplay | `PaletteColor.Shade`, `Luminance` | draw.ts `shade`, `luminance` |
| Gameplay | `VerticalGradient`, `BandSplitter` | draw.ts'deki `createLinearGradient(0, top, 0, bottom)`: en çok 4 durak. Bir grafiğin üçgenleri durak yüksekliklerinden yatay olarak kesiliyor; köşe sayısı ne olursa olsun gradyan birebir uygulanıyor, sprite'ın yumuşak köşeleri korunuyor |
| UI | `PlayAreaView` | `Canvas ▸ Play Area`: raf, şeritler, kasa yığınları, slot yuvası, slotlar, uçan kasalar, dokunma hedefleri. Her karede `HudModel`'i çizer |
| UI | `CrateWidget` | Bir kasa (draw.ts `pod` + `countLabel`): yumuşak gölge, koyu taban, açık tondan kasa rengine geçen yüz (`shade(+0.22)` → renk 0,6'da → `shade(-0.05)`), aşağı doğru sönen parlaklık bandı (beyaz 0,4 → 0), ince kenar ve sayı. Slottakilerde ilerleme çubuğu ve "beklemede" çizgileri var |
| UI | `CountLabelEffect` | draw.ts `countLabel`. Koyu renklerde: kasa renginin koyu tonunda yuvarlak dış çizgi, daha koyu tonda altında dolu bir gölge, üstte beyaz olup alta doğru kasa rengine dönen yüz. Açık renklerde koyu yazı ve beyaz kenar. Dış çizgi, harflerin bir çember üzerinde 12 kopyası; uGUI'nin 4 çapraz kopyalı `Outline` + `Shadow`'unun çift görünen konturunun yerini aldı |
| UI | `UiGradient` | Herhangi bir uGUI grafiğine dikey gradyan; kasa yüzü, parlaklık, dock, raf, şerit gölgesi ve yuva iç gölgesi |
| UI | `UiDashedOutline` | Yuvanın soluk, kesik kesik çerçevesi (draw.ts `well`: 4 açık, 4 kapalı, 1 birim, köşelerde kıvrılıyor). Sprite'sız bir `Image`; yalnızca mesh'i kendine ait |
| UI | `UiSet` | Tepsi ve slotlar her karede yeniden yerleşiyor; bu yardımcılar değeri yalnızca değiştiyse atıyor. `Image.pixelsPerUnitMultiplier` her atamada mesh'i yeniden kurdurduğu için önceden her karede bütün kasalar (gradyanları ve sayı konturlarıyla) yeniden oluşturuluyordu |
| UI | `UiFonts` | Nunito Black (draw.ts `labelFont`: 900, ui-rounded / "Nunito"). `Art/Fonts/Resources`'tan yükleniyor (SIL OFL, `Nunito-OFL.txt`); sahne, testler ve build bağlantı gerektirmeden buluyor. Yoksa Unity'nin yerleşik fontuna dönüyor. Üst çubuk ve paneller de bu fontu kullanıyor |
| UI | `ColumnTapTarget` | Her kolonun ön kasası üstünde görünmez dokunma alanı (main.ts her kare aynı kutuyu düğme yapar). `OnPointerDown` (main.ts gibi basınca) → `PlayAreaView.TapColumn` → `GameSessionDriver.Tap` |
| UI | `UiShapes` | Kodla üretilen yuvarlak köşeli dikdörtgen, çerçeve, çizgili doku ve yumuşak gölge (Gauss kenarlı, 9-slice). Görsel asset yok |
| Presentation | `GameSessionDriver.Tap(col)` | `GameSession.Tap` → `GameEngine.Tap` |

3D `LayoutPreview` artık slot ve tepsi yer tutucularını çizmiyor (`ShowDockAndTray = false`); tahta ve rampa
duruyor.

## 2. Ne nereden geliyor

| Gösterilen | Kaynak |
|---|---|
| Tepside hangi kasa, rengi, sayısı | `GameState.CrateAt(col, row)` |
| Slottaki kasa, rengi, sayısı | `GameState.SlotAt(i)` |
| "blocked" (çizgiler, soluk sayı, rozet) | `GameState.SlotBlocked(i)` (`opensUp` dahil; çok renkli kasada kotası kalan bütün renkler) |
| Büyük kamyonda kasanın sayısı ve "×N" rozeti (Görev 48) | `HudModel.TrucksToGo(crate, GameEngine.CargoCapacity)` = `⌈Crate.Free / kapasite⌉` (kapasite 1'de `Crate.Count`) → `CrateWidget.Count` + `CrateWidget.CapacityBadge`. Ayrıntı: [MECHANICS.md](MECHANICS.md) §8 |
| Çok renkli kasanın bölmeleri (Görev 45) | `Crate.ColorAt(k)`/`CountAt(k)` → `MultiColorLook` (gri gövde `#5b6270`, renk başına bölme ve kalan sayı, biten renk alfa 0,3) → `CrateWidget.Compartments`. Kasanın kendi sayısı gizli. Ayrıntı: [MECHANICS.md](MECHANICS.md) §5 |
| İlerleme çubuğu | `Count` / dokunulduğundaki `Count` |
| Slota uçan kasa | `DispatchScheduler.IsFlying` / `FlightOf` (1/3,8 s gerçek zaman) |
| Kasa ayrılıyor | `GameSession.CrateEmptied` |
| Dolu slot uyarısı | `GameSession.TapRefused` |

`HudModelTests`, bütün bir oyun boyunca (Strawberry kazanılıyor, Rocket blocked kasalarla tıkanıyor) her karede her
slotun ve tepsi kasasının bu kaynaklarla aynı olduğunu denetliyor.

## 3. Dokunma ve fare

- **Tek yol:** `EventSystem` + `InputSystemUIInputModule`. Fare tıklaması, kalem ve parmak dokunuşu aynı `PointerDown` olayı olur. `ColumnTapTarget` yalnızca birincil düğmeyi kabul eder (fare sağ/orta tıklaması hamle değildir).
- **Yalnızca ön sıradaki kasa dokunulabilir.** Hedef, main.ts `blockRect(c, 0)` kutusu: kolon kayarken onunla gider, boş kolonda kapanır. Arka sıralara ve kolon aralarına dokunmak hiçbir şey yapmaz.
- **Boş slot yoksa** dokunuş kurallara ulaşmadan reddedilir (`GameSession.Tap` → `TapRefused`) ve oyun durumu değişmez. Uyarı:
  - Slotlardaki kasalar 0,35 s sallanır (main.ts: `sin(shake·60)·6`).
  - Dokunulan kasa yerinde çöker.
  - Slot yuvasının kenarı kırmızıya dönüp söner (görev isteği; main.ts'de yok).

## 4. Ekranlar

`HudLayout` dock'un üst kenarını kameranın zeminde gösterdiği yere, rampanın hemen altına koyuyor. Oradan aşağısı düz:
önceden eğik bakış dikeyi yaklaşık %18 kısaltıyor, kutular TS'dekinden basık görünüyordu. Kameranın sığdırma hesabı
(`ScreenLayout`) da bu düz bölümü sayıyor. 19,5:9 ve daha uzun telefonlarda tahta küçülmüyor; 16:9 ve tabletlerde
yaklaşık %7 küçülüyor. Raf yuvanın altında kalıyor. `HudModelTests`, `ScreenLayoutTests`'in 14 ekranında (16:9'dan 22,5:9'a, çentik / ada / alt çubuk, tabletler)
5 ve 6 slotla şunları denetliyor:

- Her slot, "blocked" rozeti ve tepsi kutusu oyun bölgesinde ve güvenli alanın içinde; hiçbiri üst ya da alt çubuğun altında değil.
- Slotlar birbirine binmiyor.
- Her ön kasa en az 44×40 canvas birimi (telefonda ~44 pt parmak ucu).

PlayMode'da `GameSceneLayoutTests` 7 ekran boyunda gerçek kamera ve canvas'la çizip aynısını denetliyor.

## 5. Testler

| Test | Nerede | Ne sınar |
|---|---|---|
| `HudModelTests` (22) | EditMode + `dotnet test` | Dokunulan kasa ilk boş slota uçuyor (16 kare = 0,26 s) ve kendi kolonundan kalkıyor. Sayaç ve ilerleme kuralların sayısı. Her karede her slot ve tepsi kasası `GameState` ile aynı (2 bölüm). Dolu slotta 15 dokunuş reddediliyor ve durum (kolonlar, slotlar, tahta, `pending`) birebir aynı kalıyor; titreme ve çökme görünüyor, sonra sönüyor. Bir kolon bitince diğerleri ortalanıyor; boş kolon yerinde, dokunma hedefi kapalı, raf genişliği sabit. Sıralar yükseliyor (soluk → tam). Boşalan kasa 0,5 s'de ayrılıyor, yeni kasaya yer açıyor. 14 ekranda yerleşim |
| `VerticalGradientTests` (6) | EditMode + `dotnet test` | Gradyan duraklar arasında doğrusal, dışarıda sabit. Kesim noktaları iç duraklar. Kesilen üçgenler her üçgeni bir kez ve aynı yönde kaplıyor, hiçbir parça bir kesimi aşmıyor. Kesime değmeyen üçgen olduğu gibi kalıyor. Kasa yüzü draw.ts `pod`'un durakları |
| `TrayLookTests` (6) | **PlayMode** | Kasalar Nunito Black, sentetik kalınlık yok, `Outline`/`Shadow` yok. Yüz ve parlaklık gradyanı draw.ts'deki gibi; yumuşak gölge kasadan taşıyor ve altına düşüyor. Sayıda gölge, dış çizgi ve yüz sırası, renkleri ve üstte beyaz yüz mesh üzerinde denetleniyor; arka sıradaki sayılar gölgesiz. Gradyan efekti mesh'i durakta kesip doğru renkleri veriyor. Dock slate gradyanında; her yuvada iç gölge ve soluk kesik çerçeve var, dokunmaları engellemiyor. 1080×1920 gerçek render'da ilk yuvanın üst kenarında kesik, arasındaki boşluktan açık görünüyor. Hiçbir şey kıpırdamazken 10 karede tepsideki hiçbir grafiğin mesh'i yeniden kurulmuyor; bir dokunuştan sonra kuruluyor |
| `TrayInputTests` (3) | **PlayMode** | **Kabul:** gerçek Input System, sanal fare ve sanal dokunmatik ekran. Aynı 7 dokunuş (5 kasa slotlara, 2'si dolu slota) fareyle ve dokunmayla aynı hamleleri ve her adımdan sonra aynı oyun durumunu üretiyor (olayların `MouseOrPen` / `Touch`'tan geldiği de denetleniyor). Dolu slotta 10 dokunuş (fare + dokunma) hiçbir şeyi değiştirmiyor, kırmızı uyarı yanıp sönüyor. Arka sıraya ve kolon arasına dokunmak hiçbir şey yapmıyor; ön kasaya dokunmak onu ilk slota gönderiyor |
| `GameSceneLayoutTests.TheTrayAndTheSlotsStayBetweenTheBars` (7) | **PlayMode** | 7 ekran boyunda (render texture) dokunma hedefleri ön kasaların üstünde, en az 44 birim; yuva, hedefler ve kasalar oyun bölgesinde ve güvenli alanda, çubukların altında değil |

## 6. Elle doğrulama

1. **CubeHaul ▸ Setup ▸ Create Game Scene** → Rebuild. `UI ▸ Play Area` eklenir; Auto Play varsayılan olarak kapalı.
2. Play. Tepside 5 kolon görünür: öndeki kasalar tam boy, arkadakiler küçük ve soluk.
3. Ön kasaya tıkla ya da dokun:
   - Kasa kavis çizerek ilk boş slota uçar.
   - Arkadaki kasalar bir sıra yükselir.
   - Slottaki kasa sayısını geri sayar, ilerleme çubuğu kısalır.
   - Rengi ulaşılamıyorsa kasa çizgili olur ve altında "blocked" rozeti çıkar.
4. Beş slot doluyken bir kasaya dokun: slottaki kasalar sallanır, yuvanın kenarı kırmızı yanıp söner, hiçbir şey taşınmaz.
5. Game penceresinde Simulator ya da farklı çözünürlüklerle (ör. 1080×2400, iPhone 13) tepsinin ve slotların çubuklara değmediğini kontrol et.
6. Commit: sahne.
