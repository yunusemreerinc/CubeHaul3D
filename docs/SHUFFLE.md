# Tepsiyi karıştırma — Shuffle (Görev 35)

**Shuffle**, tepside henüz gönderilmemiş kasaları sütunlar arasında yeniden dizen isteğe bağlı bir güçlendirici.
Yalnızca kasaların **yeri** değişiyor. Kasaların kendisi, sayıları ve taşınacak küpler aynı kalıyor.

Varsayılan olarak **kapalı**. Klasik oyun ve klasik bölümler cube-hunt ile birebir aynı kalıyor. Kurallar, kayıt şeması,
`published-levels.json`, `themes.json` ve golden/parity fikstürleri değişmedi. Klasik oyun yeni kodu hiç çağırmıyor.

## 1. Neyi değiştiriyor, neyi değiştirmiyor

| Değişiyor | Aynı kalıyor |
|---|---|
| Tepside hangi kasanın hangi yerde durduğu | Her kasanın kimliği (id), rengi ve kalan kamyon sayısı |
| Sütunların öndeki kasaları | Kasa sayısı, sütun sayısı ve **her sütunun uzunluğu** |
| | Slotlar, slotlarındaki kasalar ve bekleme süreleri |
| | Slotuna uçan kasalar |
| | Yoldaki ve rampadaki kamyonlar, rotaları ve sahiplendikleri küpler |
| | Tahta, kalan ve bekleyen küpler |

Bu yüzden taşınacak toplam küp değişmiyor ve çalışan hiçbir kamyonun rotası bozulmuyor. Her renk için "gönderilmemiş
kamyonlar = sahiplenilmemiş küpler" eşitliği (`WILD_TRUCK.md` §3) karıştırmadan sonra da geçerli.

Testlerden biri bunu doğrudan sınıyor: karıştırılmış bir oyun ile karıştırılmamış kopyası, dokunuş olmadan 600 kare
yan yana oynatılıyor. Tepsi dışındaki her şey (tahta, sahiplenmeler, slotlar, uçuşlar, her kamyonun konumu) iki oyunda
birebir aynı kalıyor.

## 2. Parçalar

| Dosya | Görev |
|---|---|
| `Domain/GameEngine.cs` | `RearrangeTray(order)`: tepsiyi verilen sırayla yeniden diziyor. Her yer tam bir kez geçmeli, sütun uzunlukları korunuyor; yoksa reddediliyor |
| `Gameplay/Shuffle/TrayShuffle.cs` | `TrayShuffle` (seed, Fisher-Yates, aday arama), `ShufflePlan`, `ShuffleBlock`, `ShuffleConfidence`, `ShuffleTexts`. Motorsuz |
| `Gameplay/Session/GameSession.cs` | `Seed`, `ShufflesDone`, `PlanShuffle`, `Shuffle`, `ApplyShuffle`, `TrayShuffled` olayı. Kopya seed ve sayacı da taşıyor |
| `Gameplay/Hints/HintSearch.cs` | İpucunun ileri oynama kısmı `PlaysToWin` olarak ortak yardımcıya ayrıldı (davranış aynı) |
| `Gameplay/Boosters/BoosterPolicy.cs` | `BoosterKind.Shuffle` |
| `Gameplay/Undo/SessionUndo.cs` | Hamleden sonra karıştırıldıysa o hamle geri alınamıyor (`UndoBlock.ShuffleSince`) |
| `Gameplay/Hud/HudModel.cs` | Karıştırmadan sonra dolu sütunların kasaları yerine yeniden yükseliyor (animasyon) |
| `Presentation/Session/GameSessionDriver.cs` | `ShuffleEnabled` (mod), `ShufflePolicy`, `ShuffleBlocker`, `PreviewShuffle`, `Shuffle`; bölüm başında seed |
| `UI/Shuffle/ShuffleController.cs` | Alt çubuktaki **Shuffle** düğmesi ve sonuç/neden kartı |
| `UI/BoosterBar.cs` | Alt çubuğun güçlendirici düğmelerini açık modlara göre diziyor (Wild ve Shuffle) |
| `UI/GameSceneComposer.cs` | Alt çubukta gizli **Shuffle** düğmesi; `BoosterBar`; "Shuffle" katmanı |

## 3. Rastgelelik: seed + sayaç, durum tutmadan

- **Oturum seed'i:** `GameSession.Seed`. Sahne bölüm başlarken onu bölüm kimliğinden üretiyor
  (`TrayShuffle.SeedFor(levelId)`, FNV-1a). Aynı bölüm her cihazda ve her başlangıçta aynı seed'i alıyor.
- **Ayrı sayaç:** `GameSession.ShufflesDone`. Yalnızca gerçekten uygulanan bir karıştırma onu bir artırıyor.
- **Sıra:** `TrayShuffle.Permutation(n, seed, sayaç, deneme)`. Fisher-Yates (son yerden geriye doğru), Mulberry32 ile
  (cube-hunt'ın RNG'si). Mulberry32'nin seed'i bu üç sayının karıştırılmasıyla bulunuyor (`MixSeed`).

Hiçbir rastgele durum saklanmıyor; her sayı seed, sayaç ve deneme numarasından yeniden hesaplanıyor. Sonuçları:

- **Önizleme RNG'yi ilerletmiyor.** `PlanShuffle` / `PreviewShuffle` hiçbir şeyi değiştirmiyor ve iki kez çağrılınca
  aynı planı veriyor. Uygulanan karıştırma önizlemenin gösterdiğiyle birebir aynı.
- **Aynı durum + aynı seed = aynı sonuç.** Oturumun kopyası aynı sırayı üretiyor.
- **Farklı seed** farklı sıralar üretiyor.
- **Yeniden başlatma** aynı bölümün ilk karıştırmasını aynı veriyor.

## 4. Aday seçme (sınırlı arama)

Her karıştırma en fazla `TrayShuffle.DefaultCandidates` = 6 sıra deniyor. Sıralar deneme 0, 1, 2… diye sırayla
çekiliyor:

1. **Görünümü değişmeyen sıra atlanıyor.** Her yere aynı renk ve sayıda bir kasa geliyorsa ya da bu görünüm daha önce
   denendiyse aday sayılmıyor.
2. **Hemen geçerli hamle şartı.** Yeni öndeki kasalardan en az birinin rengiyle ilgili şu an ulaşılabilir bir küp
   olmalı. Bu, ipucunun 2. kademesi ("some reachable") ya da üstü. Bu şartı tutmayan sıra alınmıyor.
3. **Çözüm yolu arama.** Kalan adaylar bir kopya üzerinde sonuna kadar oynanıyor:
   - Kopyada yoldaki kamyonlar küplerini önceden almış sayılıyor.
   - Oynayan, ipucunun kullandığı oyuncular: önce dikkatli oyuncu, olmazsa cube-hunt'ın açgözlü oyuncusu.
   - Resmi temizleyen **ilk** aday seçiliyor (`ShuffleConfidence.WinFound`).
4. Hiçbir aday temizlemediyse, önleri en iyi görünen aday seçiliyor (`ShuffleConfidence.Playable`). Önler şu sırayla
   karşılaştırılıyor:
   - en iyi kademe;
   - 2+ kademedeki ön sayısı;
   - kademelerin toplamı.

   Eşitlikte önce çekilen aday kazanıyor.
5. Hiç uygun aday yoksa karıştırma **reddediliyor** (`NoGoodOrder`). Tepsi olduğu gibi kalıyor.

**Garanti yok:** `WinFound` bir kanıt değil. Kopya her kamyonun aynı anda topladığı basit zamanlamayla oynanıyor;
gerçek kamyonların zamanlaması ve oyuncunun sonraki dokunuşları başka yere götürebilir. Arayüz bunu açıkça söylüyor:

- Çözüm bulunduysa: "Tray shuffled: from here the picture can be cleared."
- Bulunmadıysa: "Tray shuffled: a crate can start now (no sure win found)."

**Maliyet:** EditMode'da yayınlanmış 147 bölümün her biri için baştan bir plan toplam yaklaşık 0,6 s sürüyor (bölüm
başına ortalama 4 ms). Bu yüzden karıştırma tek karede, eşzamanlı yapılıyor.

## 5. Ne zaman reddediliyor (`ShuffleBlock`)

Reddedilen ya da iptal edilen bir karıştırma **hiçbir şeyi değiştirmiyor**: tepsiye dokunmuyor, sayacı artırmıyor,
kullanım harcamıyor.

| Neden | Ne zaman |
|---|---|
| `Disabled` | Mod kapalı (varsayılan, klasik oyun) |
| `NotPlaying` | Başlangıç ekranı, menü açık ya da oyun duraklatılmış |
| `Locked` | Öğretici sürüyor |
| `Won` | Resim tamamlandı |
| `Stuck` | Tüm slotlar dolu ve hiçbir kamyon ilerleyemiyor. Yeni bir tepsi sırası slot açmıyor; kart bunu açıkça söylüyor ve +1 Slot hâlâ kullanılabiliyorsa onu öneriyor. Tıkanma paneli değişmedi |
| `NoneLeft` | Bölüm başına konan sınır doldu |
| `TooFewCrates` | Tepside 0 ya da 1 kasa kaldı |
| `NothingToChange` | Kalan kasaların hepsi aynı (tek renk, aynı sayı): hangi sıra olursa olsun aynı |
| `NoGoodOrder` | Denenen sıraların hiçbiri önde hemen başlayabilecek bir kasa getirmiyor |
| `Stale` | Plan yapıldıktan sonra oyun ilerledi (dokunuş, gönderilen kamyon, toplanan küp, başka bir karıştırma) ya da plan başka bir oturumun. Bu durumda `ApplyShuffle` reddediyor; önizleyip vazgeçmek bu yüzden bir şey harcamıyor |

Slotlar dolu ama yoldaki kamyonlar ilerliyorsa oyun tıkanmış sayılmıyor ve karıştırmaya izin veriliyor; yeni öndeki
kasalar bir slot boşalınca dokunulabilir hale geliyor.

## 6. Undo ile etkileşim

- Bir dokunuştan sonra karıştırıldıysa o dokunuş **geri alınamıyor** (`UndoBlock.ShuffleSince`: "The tray was shuffled
  after that move, so it can't be undone."). Aksi halde geri alma karıştırmayı bedavaya geri verirdi. Kural, +1 Slot ve
  Wild Truck ile aynı.
- Karıştırmadan sonraki dokunuş yine geri alınabiliyor. Geri gelen oyunda tepsi karıştırılmış haliyle duruyor ve sayaç
  (`ShufflesDone`) da korunuyor. Böylece geri alıp yeniden karıştırmak aynı sayıları tekrar çekmiyor.
- `SessionCheckpoint` oturumun tam kopyası olduğu için seed ve sayaç kendiliğinden taşınıyor.

## 7. Mod, kullanım ve arayüz

- **Mod:** `GameSessionDriver.ShuffleEnabled` (Inspector'da "Shuffle"). Varsayılan değeri kapalı ve kaydedilmiyor.
- **Kullanım:** `GameSessionDriver.ShufflePolicy` (ortak `BoosterPolicy`). Varsayılan değeri ücretsiz ve sınırsız;
  bölüm başına bir sınır konabiliyor. Yalnızca tepsiyi gerçekten değiştiren karıştırma bir kullanım sayılıyor. Yeni bölüm
  ya da yeniden başlatma sayacı sıfırlıyor. Ekonomi entegrasyonu Görev 37'de.
- **Düğme:** **Shuffle**'a basınca karıştırma hemen yapılıyor ve üstteki kart sonucu ya da nedeni 2,5 s gösteriyor.
  - Kullanılamadığı anlarda düğme gri görünüyor ama basılabiliyor; basınca nedeni gösteriliyor.
  - Öğreticide ve oyun oynanmazken düğme kapalı.
  - Kasalar yeni yerlerinde çiziliyor ve sütunlar yerine yeniden yükseliyor.
- **Alt çubuk** (`BoosterBar`): Themes ile Settings arasında, merkezden ±112 içinde, 4 aralıkla dizilmiş.

  | Mod | +1 Slot | Hint | Undo | Wild | Shuffle |
  |---|---|---|---|---|---|
  | Klasik (ikisi kapalı) | −68 / 84 | +10 / 64 | +78 / 64 | — | — |
  | Yalnız Wild | −81 / 62 | −22 / 48 | +31 / 50 | +86 / 52 | — |
  | Yalnız Shuffle | −84 / 56 | −30 / 44 | +19 / 46 | — | +79 / 66 |
  | İkisi açık | −89 / 46 | −44 / 36 | −3 / 38 | +40 / 40 | +88 / 48 |

  Hücrelerde merkezden konum / genişlik var. Klasik ve "yalnız Wild" düzenleri Görev 34'tekiyle aynı. Düzeni artık
  `WildTruckController` yerine `BoosterBar` yapıyor.

## 8. Testler

- **EditMode, `ShuffleTests` (14 test).** Sınadıkları:
  - `RearrangeTray`'in yanlış sırayı reddetmesi ve sütun uzunluklarını koruması;
  - Fisher-Yates'in permütasyon ve deterministik olması (seed, sayaç ve deneme her biri sonucu değiştiriyor);
  - 0 ve 1 kasa;
  - tümü aynı renk ve sayı;
  - uygun aday yok;
  - tıkanmış (+1 Slot önerisi) ve kazanılmış oyunlar;
  - eskimiş planın (iptal) reddedilmesi ve bir şey harcamaması;
  - önizlemenin bir şey çekmemesi ve uygulamanın önizlemeyle aynı olması;
  - farklı seed'ler;
  - bekleyen toplamalar ve yoldaki kamyonların karıştırmasız kopyayla birebir aynı ilerlemesi;
  - yayınlanmış 147 bölümün hepsinde kasaların ve muhasebenin korunması;
  - Undo ile etkileşim;
  - kullanım ve metinler.
- **PlayMode, `ShuffleSceneTests` (5 test).** Sınadıkları:
  - mod kapalıyken alt çubuğun eskisi gibi kalması ve hiçbir şeyin karışmaması;
  - mod açıkken düğmelerin üst üste binmemesi (Wild ile birlikte de);
  - basınca tepsinin karışması ve kasaların yeni yerlerinde çizilmesi;
  - kullanım sınırı ve yeniden başlatmada aynı sıra;
  - başlangıç ekranı, öğretici ve tıkanma (panel değişmeden);
  - Undo ile etkileşim.

```bash
cd Tools/dotnet && dotnet test CubeHaul.Tests --filter "FullyQualifiedName~ShuffleTests"
```

PlayMode testleri yalnızca Unity Test Runner'da çalışıyor.
