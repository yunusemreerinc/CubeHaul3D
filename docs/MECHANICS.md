# Opsiyonel mekanikler: gizemli küpler (Görev 42) ve buzlu küpler (Görev 43)

Klasik oyun cube-hunt'ın kurallarıyla oynanır ve değişmez. Yeni mekanikler bölüm bölüm, **açık bir bayrakla** ve şema
v2 ile gelir. Bu belge altyapıyı ve ilk iki mekaniği anlatır: **gizemli küp** ve **buzlu küp**. Görev 44–50'deki
mekanikler aynı altyapıya eklenecek.

| | |
|---|---|
| **Şema** | `schemaVersion: 2` + zorunlu `rules` ([`LEVEL_FORMAT.md`](LEVEL_FORMAT.md) §2.6), [`level-definition.v2.schema.json`](../LevelFormat/level-definition.v2.schema.json) |
| **Örnek bölümler** | [`mystery-gift.level.json`](../LevelFormat/examples/mystery-gift.level.json) (7×7, 8 gizemli küp), [`ice-window.level.json`](../LevelFormat/examples/ice-window.level.json) (7×7, 6 buzlu küp, 1–3 katman). İkisi de yayında değil |
| **Testler** | `MysteryCubeTests` (EditMode, 20), `IceCubeTests` (EditMode, 20 test / 25 durum), `MysterySceneTests` + `IceSceneTests` (PlayMode, 2 + 2), ortak fixture'lar (C# + TS) |

---

## 1. Altyapı

| Katman | Tür | Görev |
|---|---|---|
| Domain | `BoardRules`, `MysteryCube`, `MysteryReveal`, `IceCube` | Tahtanın cube-hunt dışındaki kuralları. `BoardRules.Classic` = hiçbiri; böyle bir tahta önceki gibi oynar |
| Levels | `MechanicDefinition`, `Mechanics` | Bilinen mekaniklerin kaydı: ad, hangi şema sürümünden beri, kısa açıklama, tahtanın onu oynayıp oynamadığı (`BoardPlaysIt`). Şimdilik `mystery`, `ice` |
| Levels | `LevelRules`, `MysteryRules`, `IceRules`, `…CubeDefinition` | Dosyadaki `rules`. `ToBoardRules()` yalnızca `mechanics`'te açılmış mekanikleri tahtaya taşır |
| Levels | `LevelValidator` / `validate.ts` | Yapı + S6 kuralları; iki dilde aynı kod ve yol |
| Levels | `MechanicCheck` / `analyzeMystery`, `analyzeIce` | Çıkmaz analizi (§4). Görev 42'deki `MysteryCheck` buzla genelleşti ve yeniden adlandırıldı (`.meta`/GUID korundu) |
| Levels | `GreedySolver.Check` → `SolveCheck` (`Solved` / `NotSolved` / `Unsupported`) | Bölümün kendi kurallarıyla çözüm doğrulaması (§5) |

**Kurallar:**

- Bir mekanik ancak `rules.mechanics`'te adı varsa çalışır; açılan her mekaniğin verisi zorunludur
  (`MECHANIC_WITHOUT_DATA`), açılmamış mekaniğin verisi hatadır (`MECHANIC_NOT_ENABLED`). Bilinmeyen ad
  (`UNKNOWN_MECHANIC`) okunmaz: eski bir oyun anlamadığı bir kuralı sessizce yok saymasın.
- Desteklenmeyen birleşimler açıkça engellenir. Şimdilik:
  - **iki mekanik bir bölümde birleşmez** (`MECHANICS_NOT_COMBINABLE`, `/rules/mechanics/k`). `Mechanics.CanCombine`
    her çift için `false`; birleşimler ancak birlikte tasarlanıp test edildiğinde açılacak. `Board` aynı hücrede gizem +
    buzu da reddeder; `LevelDraft` buzlu bölüme gizem, gizemli bölüme buz eklemez;
  - mekanikli bölümde `tray` zorunlu (`MECHANICS_NEED_TRAY`), çünkü üretici mekanik bilmiyor;
  - v1 dosyada `rules` olamaz (`UNKNOWN_FIELD`), v2 dosyada `rules` eksik olamaz (`MISSING_FIELD`).
- v1 dosyalar v1 kalır. Yazıcı `rules` yoksa hiçbir şey eklemez; 44 klasik bölümün baytları, `published-levels.json`,
  `levelId`'ler, kayıtlar ve golden/parity fixture'ları değişmedi.

## 2. Gizemli küp (Görev 42)

Küpün **gerçek rengi** bölüm verisindedir (`picture.cells`), yalnızca görünümü gizlidir.

```json
"rules": {
  "mechanics": ["mystery"],
  "mystery": { "cubes": [ { "cell": 9, "reveal": "exposed" }, { "cell": 17, "reveal": "neighborCollected" } ] }
}
```

| `reveal` | Ne zaman açılır |
|---|---|
| `exposed` | İlk kez açığa çıktığında: kenara ya da açık boşluğa değdiği an (baştan açıktaysa hemen; doğrulayıcı uyarır) |
| `neighborCollected` | Dört komşusundan biri **toplandığında** (claim yetmez). Komşular cube-hunt sırasıyla: sol, sağ, üst, alt |

**Tahtada (`Board`):**

- Gizli küp dolu bir hücredir: yolu kapatır, arkasındaki küpler ona açılmaz.
- Hiçbir renk için ulaşılabilir sayılmaz: `PickTarget` onu seçmez, `Claim`/`Eat` reddeder, dispatch hedefi olamaz.
- Her küp **bir kez** açılır. Açılışlar sırayla kaydedilir (`RevealedCount`, `RevealedAt(k)`).
- `neighborCollected` bir küp açıldığı an ulaşılabilir olur (toplanan komşunun hücresi artık açık).
- Renk/kapasite muhasebesi gerçek renge göre: `RemainingOf`, `Remaining`, tepsi toplamları gizli küpleri de sayar.
- `Copy()` her şeyi kopyalar (undo/checkpoint). `CopyAsSeen()` henüz gizli küpleri **hiç açılmayacak** (`Never`)
  yapar; oyuncunun bilmediği renk o kopyada hiçbir zaman ortaya çıkmaz.
- `OpensUp` gizli küpleri saymaz.

**Oyunda (`GameSession`):** açılışlar `CubeRevealed(cell, color)` olayıyla, kamyonlar ilerledikten sonra, her küp için
bir kez bildirilir; geri yüklenen bir oturum eski açılışları tekrar bildirmez. Joker kamyon gizli küpe gönderilemez
(`WildBlock.Hidden`: "That cube's color is still a mystery.").

**Görünüm (`GridPresenter`, `CubeField`):**

- Gizli küp `CubeState.Hidden`: gri (`MysteryLook.Cube` = `#7d8592`), gri yatak, üstünde her zaman soru işareti
  (`ColorSymbols.QuestionMark`). Renk sembolleri kapalı olsa bile çizilir, çünkü "renk bilinmiyor" demektir.
- Instanced çizimde gizli küpler ayrı bir grup (palet uzunluğu indeksli). Gerçek renk materyali hiç kullanılmaz.
- Açılınca küp kendi rengine ve yatağına geçer; 0,3 sn `1 + 0,2·sin(πt)` ölçekle "pop" yapar. Reduced Motion
  açıksa pop yok, renk hemen değişir.

## 3. Buzlu küp (Görev 43)

Buzlu küpün rengi görünür; yalnızca **1–3 katman** buzla kaplıdır.

```json
"rules": {
  "mechanics": ["ice"],
  "ice": { "cubes": [ { "cell": 24, "layers": 3 }, { "cell": 45, "layers": 1 } ] }
}
```

**Kural:** dört ortogonal komşusundan biri **başarıyla toplandığında** (`Eat`) buz bir katman incelir. Çapraz komşu
toplanması ve yalnızca claim (kamyon yolda, küp henüz alınmadı) hiçbir şey yapmaz. Bir toplama her buzlu komşuya
**en fazla bir** etki eder; aynı toplama tekrar edilemez (`Eat` ikinci kez reddeder). Katman 0 olunca buz erir ve küp
sıradan bir küp olur.

**Tahtada (`Board`):**

- Buzlu küp dolu bir hücredir: yolu kapatır, hiçbir renk için hedef değildir (`PickTarget` seçmez, `Claim`/`Eat`
  reddeder). Eridiği an, açığa bakıyorsa hemen ulaşılabilir olur.
- **Kapasite korunur:** buz kırılması renk kapasitesi yaratmaz. Küp kendi rengiyle `RemainingOf`'ta baştan beri sayılır
  ve eridikten sonra o rengin normal kamyonuyla toplanır. Testler her karede, her renk için *kalan küp = tepsideki +
  slotlardaki kamyon kapasitesi + yoldaki claim* eşitliğini sınar.
- Kırılmalar sırayla kaydedilir: `CrackCount`, `CrackAt(k)` → `(cell, kalan katman)`. Bir toplamanın kırdıkları
  cube-hunt komşu sırasıyla: sol, sağ, üst, alt. Bu yüzden buz **deterministik** çözülür.
- API: `HasIce`, `IceLayers(i)`, `IsIced(i)`, `IcedCount`. `Copy()` ve `CopyAsSeen()` katmanları kopyalar (buz
  oyuncuya görünür; gizlenecek bir şey yok).
- `OpensUp(color)`: buzlu küp yalnızca yanındaki claim edilmiş küpler kalan katmanlarını eritmeye yetiyorsa sayılır.
- Başlangıç doğrulaması: hücre tahtada ve dolu, katman 1..3, aynı hücre iki kez yok, gizemli küple aynı hücrede değil.

**Oyunda (`GameSession`):** kırılmalar `IceCracked(cell, layersLeft)` olayıyla, açılışlardan sonra, her katman için bir
kez bildirilir. Animasyon süresi kuralı etkilemez: kırılma `Eat` anında tahtada olur; 1x ve 3x hızda aynı kırılmalar
olur ve oyun aynı biter. Undo/restart: katmanlar ve kırılma kaydı `Board.Copy()` ile `SessionCheckpoint`'e girer;
geri yüklenen oturum eski kırılmaları tekrar bildirmez. Joker kamyon buzlu küpe gönderilemez (`WildBlock.Frozen`:
"That cube is still frozen.").

**Görünüm (`GridPresenter`, `CubeField`):**

- `CubeField.IceOf(cell)` tahtanın katmanını izler; değişen hücreler `Sync`'te bildirilir.
- Buzlu küp **bir buz bloğunun içindedir**: küpün kendi mesh'i biraz büyütülüp (`IceLook.ShellScale` = 1,05 / 1,07 /
  1,09) yarı saydam, parlak, camgöbeği bir malzemeyle (`IceLook.Ice` = `#8fd3f0`, URP Lit transparent, smoothness
  0,9) çizilir. Katman arttıkça blok kalınlaşır ve buzlanır (`ShellAlpha` = 0,40 / 0,54 / 0,68). Küpün rengi ve renk
  sembolü bloğun içinden görünür; renkler buz altında da birbirinden ayrılır (`SeenThrough`, testli).
- Bloğun üstünde beyaz buz çizgileri (`IceLook.Glint`) ve oyuncuya yakın tarafta **kalan her katman için bir elmas**:
  koyu (`IceLook.Edge` = `#164e66`) elmas, beyaz kenarlı (`Halos`), böylece her renkte okunur. Katman sayısı
  kalınlıktan tahmin edilmez, sayılır.
- Görev 43'ün ilk sürümündeki ince çerçeve (`#d9f3ff`) beyaz küpte görünmüyordu; ikinci denemedeki üst yüz levhası
  "küp buzla kaplı" gibi okunmuyordu. Bu yüzden blok oldu.
- Çizim: katman sayısı başına blok malzemesi + beyaz buz mesh'i + koyu elmas mesh'i, instanced; erimiş küpte buz yok.
- Bir katman kırılınca bir elmas gider ve küp gizem açılışındaki pop'u yapar; Reduced Motion'da pop yok.

## 4. Çıkmaz analizi (validator)

Kendiliğinden açılma / erime kuralı çıkmaz üretmemeli. Doğrulayıcı tahtayı **tepsiden bağımsız** bir sabit noktaya
kadar oynar: her renk için ulaşılabilir küpleri toplar, açılanları ve erimiş olanları ekler, yeni bir şey olmayana kadar
sürer.

- Sonunda hâlâ gizli olan her küp: `MYSTERY_NEVER_REVEALED` (`/rules/mystery/cubes/k`). Baştan açılan `exposed` küp için
  uyarı `MYSTERY_REVEALED_AT_START`.
- Sonunda hâlâ buzlu olan her küp: `ICE_NEVER_MELTS` (`/rules/ice/cubes/k`), mesajda kalan katman. Örnek: köşedeki
  3 katmanlı küp (yalnızca 2 komşusu var) veya birbirini bekleyen iki buzlu komşu (`ice-locked-pair`).
- Geçersiz katman (0, 4, 2,5, eksik) yapısal hatadır (`OUT_OF_RANGE` / `WRONG_TYPE` / `MISSING_FIELD`); hücre boş ya da
  dışarıda `ICE_CELL`, aynı hücre iki kez `DUPLICATE_ICE_CELL`.

C#'ta `MechanicCheck` gerçek `Board` sınıfını oynatır; TS'te `analyzeMystery` ve `analyzeIce` aynı kuralı bağımsız
yazar. İki dil ortak fixture'larda aynı sonucu verir.

## 5. Çözücüler bilmediği kuralı çözülebilir saymaz

`GreedySolver.Solve(level)` ve `RandomPlayer.WinRate(level)` bölümün kurallarıyla (`GameEngine` → `Board`) oynar.
Tahtanın oynamadığı bir mekanik (bilinmeyen ad ya da `BoardPlaysIt = false`) için:

- `LevelRules.Unsupported()` o mekaniğin adını verir; `ToBoardRules()` / `CreateGame()` `NotSupportedException` atar.
  Böyle bir bölüm **asla klasik bölüm gibi** oynanmaz, çözülmez, ölçülmez (`GameSession.For`, `Solve`, `WinRate`,
  `LevelBaker.Bake` hepsi reddeder).
- `GreedySolver.Check(level)` atmaz: `SolveVerdict.Unsupported` + neden döner ("cannot be checked: …").
- `BakeResult.RulesCheck`: mekanikli bölümde kuralla doğrulama; `Verified` onun sonucudur, üreticinin klasik
  doğrulaması sayılmaz.
- `LevelDraft.Problems()` ve editör: "cannot be verified: …" / "with its iced cubes the simple player does not clear the
  board: …".

Örnek bölümler: `mystery-gift` açgözlü çözücüyle 13 tick / 9 dokunuş, kazanma oranı 1; `ice-window` 15 tick / 6
dokunuş, kazanma oranı 0,917 (Easy), 11 katmanın hepsi kırılır.

## 6. İpucu ile editör doğrulaması ayrı

| | Renkleri biliyor mu? | Kullanan |
|---|:-:|---|
| Oyuncu ipucu (`HintSearch`), Shuffle (`TrayShuffle`) | **Hayır** — `GameEngine.CopyAsSeen()` üzerinde arar | Oyuncu |
| Editör/validator çözüm doğrulaması (`MechanicCheck`, `GreedySolver`, `RandomPlayer`, `LevelDraft.Problems`) | Evet | Bölüm tasarımcısı, araçlar |

Testte iki bölüm yalnızca iki gizli küpün renkleri yer değiştirerek ayrılır. İkisi de gizli kaldıkça her ipucu ve
Shuffle planı birebir aynıdır. Buz görünür bilgidir; ipucu ve Shuffle katmanları bilir.

## 7. Yazım ve yayın

- `LevelDraft`: `SetMystery`, `MysteryAt`, `MysteryCubes`; `SetIce(x, y, katman 0..3)`, `IceAt`, `IceCubes`;
  `HasMechanics` ([`LEVEL_EDITOR.md`](LEVEL_EDITOR.md)). Pencere araçları Görev 59'da.
- **CubeHaul ▸ Levels ▸ Play Mystery Sample** / **Play Ice Sample**: örnek bölümü oyun sahnesinde oynatır
  (`EditorTestLevel`).
- **Yayın yok:** `published-levels.json`'a mekanikli içerik ancak onaylı bir içerik planıyla eklenir. Editörün
  **Add to catalog** düğmesi mekanikli bölümü reddeder.

## 8. Testler

| Test | Nerede | Ne sınar |
|---|---|---|
| `MysteryCubeTests` (20) | EditMode + `dotnet test` | Blokaj ve hedef olmama; iki kuralın bir kez açılması ve sırası; `OpensUp` sızdırmıyor; `CopyAsSeen` açmıyor, `Copy` açıyor; kuralsız tahta klasik; hatalı kurallar reddediliyor; çıkmaz analizi; örnek bölüm geçerli, çözülebilir ve `GameSession`'da kazanılıyor (8 açılış, gerçek renkler); olay bir kez, undo yeniden gizliyor; Wild `Hidden`; ipucu ve Shuffle gizli renge bağlı değil; `CubeField.Hidden`; pop eğrisi ve soru işareti; `LevelDraft` yazımı; üretimde zorluk kurallarla |
| `IceCubeTests` (20 / 25) | EditMode + `dotnet test` | Ortogonal komşu katman alır, çapraz almaz; claim/pending almaz, `OpensUp` claim'lerle; aynı toplama tekrarı etkisiz; blokaj ve hedef olmama; çoklu buz zinciri ve kırılma sırası; `Copy`/`CopyAsSeen`; hatalı buz reddi; klasik tahta ve mystery bölümünde buz yok; örnek bölüm geçerli, kurallarla çözülür, kazanılır, her karede renk kapasitesi korunur, 11 kırılma her katman için bir kez; 1x/3x deterministik; undo/restart katmanları geri getirir, eski kırılma tekrar bildirilmez; Wild `Frozen`; bilinmeyen mekanik `Unsupported`, oyun/çözücü/baker reddeder; bake kurallı doğrulama; validator kodları/yolları; gizem+buz birleşimi engelli; `CubeField.IceOf`; buz bloğu (katmanla kalınlaşır ve buzlanır, hücrede kalır, renkler buz altında ayrılır) ve katman başına beyaz kenarlı bir elmas; `LevelDraft` buz yazımı |
| `MysterySceneTests` (2) | **PlayMode** | Gizli küpler gri + soru işareti + gri yatak; açılınca gerçek renk, pop, eski boyuta dönüş; Reduced Motion'da pop yok |
| `IceSceneTests` (2) | **PlayMode** | Her buzlu küp saydam bir buz bloğunda (transparent, katmana göre alfa), beyaz buz + katman başına bir elmas, renkler `IceLook`'tan; kırılınca katman azalır, pop, eski boyuta dönüş, bir kez; erimişte buz yok; Reduced Motion'da pop yok |
| Ortak fixture'lar | C# `SharedFixtureTests`, TS `validate.test.ts` | 5 geçerli + 28 geçersiz v2 dosyası, iki dilde aynı kod/yol; JSON Schema v2 uyumu; kanonik yazım |
