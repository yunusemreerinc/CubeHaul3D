# Opsiyonel mekanikler: gizemli küpler (Görev 42), buzlu küpler (Görev 43), anahtar ve kilitler (Görev 44)

Klasik oyun cube-hunt'ın kurallarıyla oynanır ve değişmez. Yeni mekanikler bölüm bölüm, **açık bir bayrakla** ve şema
v2 ile gelir. Bu belge altyapıyı ve ilk üç mekaniği anlatır: **gizemli küp**, **buzlu küp** ve **anahtar/kilit**.
Görev 45–50'deki mekanikler aynı altyapıya eklenecek.

| | |
|---|---|
| **Şema** | `schemaVersion: 2` + zorunlu `rules` ([`LEVEL_FORMAT.md`](LEVEL_FORMAT.md) §2.6), [`level-definition.v2.schema.json`](../LevelFormat/level-definition.v2.schema.json) |
| **Örnek bölümler** | [`mystery-gift.level.json`](../LevelFormat/examples/mystery-gift.level.json) (7×7, 8 gizemli küp), [`ice-window.level.json`](../LevelFormat/examples/ice-window.level.json) (7×7, 6 buzlu küp, 1–3 katman), [`key-vault.level.json`](../LevelFormat/examples/key-vault.level.json) (7×7, bir anahtar: 2 kapı + 1 kilitli küp). Hiçbiri yayında değil |
| **Testler** | `MysteryCubeTests` (EditMode, 20), `IceCubeTests` (EditMode, 20 test / 25 durum), `KeyLockTests` (EditMode, 24 test / 27 durum), `MysterySceneTests` + `IceSceneTests` + `KeySceneTests` (PlayMode, 2 + 2 + 2), ortak fixture'lar (C# + TS) |

---

## 1. Altyapı

| Katman | Tür | Görev |
|---|---|---|
| Domain | `BoardRules`, `MysteryCube`, `MysteryReveal`, `IceCube`, `KeyCube`, `KeyLock` | Tahtanın cube-hunt dışındaki kuralları. `BoardRules.Classic` = hiçbiri; böyle bir tahta önceki gibi oynar |
| Levels | `MechanicDefinition`, `Mechanics` | Bilinen mekaniklerin kaydı: ad, hangi şema sürümünden beri, kısa açıklama, tahtanın onu oynayıp oynamadığı (`BoardPlaysIt`). Şimdilik `mystery`, `ice`, `keys` |
| Levels | `LevelRules`, `MysteryRules`, `IceRules`, `KeyRules`, `…CubeDefinition`, `LockDefinition` | Dosyadaki `rules`. `ToBoardRules()` yalnızca `mechanics`'te açılmış mekanikleri tahtaya taşır |
| Levels | `LevelValidator` / `validate.ts` | Yapı + S6 kuralları; iki dilde aynı kod ve yol |
| Levels | `MechanicCheck` / `analyzeMystery`, `analyzeIce`, `analyzeKeys` | Çıkmaz analizi (§5). Görev 42'deki `MysteryCheck` buzla genelleşti ve yeniden adlandırıldı (`.meta`/GUID korundu) |
| Levels | `GreedySolver.Check` → `SolveCheck` (`Solved` / `NotSolved` / `Unsupported`) | Bölümün kendi kurallarıyla çözüm doğrulaması (§6) |

**Kurallar:**

- Bir mekanik ancak `rules.mechanics`'te adı varsa çalışır; açılan her mekaniğin verisi zorunludur
  (`MECHANIC_WITHOUT_DATA`), açılmamış mekaniğin verisi hatadır (`MECHANIC_NOT_ENABLED`). Bilinmeyen ad
  (`UNKNOWN_MECHANIC`) okunmaz: eski bir oyun anlamadığı bir kuralı sessizce yok saymasın.
- Desteklenmeyen birleşimler açıkça engellenir. Şimdilik:
  - **iki mekanik bir bölümde birleşmez** (`MECHANICS_NOT_COMBINABLE`, `/rules/mechanics/k`). `Mechanics.CanCombine`
    her çift için `false`; birleşimler ancak birlikte tasarlanıp test edildiğinde açılacak. `Board` aynı hücrede gizem +
    buzu, anahtar/kilit + gizem ya da buzu da reddeder; `LevelDraft` bir mekanikli bölüme başka mekanik eklemez;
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

## 4. Anahtar ve kilit (Görev 44)

Bir **anahtar küpü** sıradan, renkli bir küptür; üstünde adı olan bir anahtar taşır. O küp **başarıyla toplandığında**
(`Eat`) anahtar kazanılır ve o anahtarın **bütün kilitleri** birden açılır. Kilit iki türlüdür:

| Kilidin hücresi | Adı | Açılana kadar | Açılınca |
|---|---|---|---|
| Küp | **kilitli küp** | Yolu kapatır, hiçbir renk için hedef değildir | Sıradan küp; açığa bakıyorsa hemen ulaşılabilir |
| Boş hücre | **kapı** (gate) | Duvardır: açık alan ve yol geçmez | Boş alan; kenara ya da açık alana değiyorsa hemen açılır, arkasındaki kapalı boşlukla birlikte |

```json
"rules": {
  "mechanics": ["keys"],
  "keys": {
    "cubes": [ { "cell": 42, "key": "gold" } ],
    "locks": [ { "cell": 45, "key": "gold" }, { "cell": 31, "key": "gold" }, { "cell": 17, "key": "gold" } ]
  }
}
```

Anahtar adı küçük harfle başlar, en fazla 32 karakter: `^[a-z][a-z0-9-]{0,31}$`. Her ad tek bir küpte; bir küpte tek
anahtar. Bir anahtar birden fazla kilit açabilir. Kilidi olmayan anahtar uyarıdır (`KEY_WITHOUT_LOCK`). Tahtada
anahtarlar `rules.keys.cubes` sırasıyla numaralanır (`KeyCube(cell, key)`, `KeyLock(cell, key)`).

**Kural:**

- Anahtar yalnızca **collect** ile kazanılır. Claim (kamyon yolda) hiçbir şey açmaz.
- Her anahtar **bir kez** kazanılır; aynı toplama tekrar edilemez (`Eat` ikinci kez reddeder). Kayıt ve olaylar
  değişmez.
- Kilitler bölümdeki sırayla açılır. Kazanılan anahtarlar ve açılan kilitler sırayla kaydedilir: `EarnedCount`,
  `EarnedAt(k)` → `(key, cell)`; `OpenedCount`, `OpenedAt(k)` → `(cell, key)`.

**Tahtada (`Board`):**

- **Erişim:** kapalı kapı açık alan sayılmaz (`IsOpen` false). İlk taşma ve her `Flood` onda durur. Kapıya bitişik küp
  bu yüzden açığa çıkmaz. Kilitli küp `Expose`'da atlanır: `PickTarget` seçmez, `Claim`/`Eat` reddeder.
- **Rota:** `RoadPathPlanner` yalnızca `IsOpen` hücrelerden geçer. Kilitli girişten rota yoktur; sözleşme değişmedi.
  Açılma yalnızca açık alan **ekler**. Bu yüzden yoldaki bir kamyonun rotası geçersiz olmaz; test eski rotanın
  hücrelerinin açık kaldığını sınar.
- **Kapasite:** kilitli küpün kamyonları baştan tepsidedir. Küp kendi rengiyle `RemainingOf`'ta sayılır ve açılınca o
  rengin normal kamyonuyla toplanır. Kapı küp değildir. Renk kapasitesine girmez ve tepsi toplamında sayılmaz.
  Testler her 30 karede bir, her renk için *kalan küp = tepsi + slot + yoldaki claim* eşitliğini sınar.
- `OpensUp(color)`: claim edilmiş bir anahtar küpü, o anahtarın kapılarının arkasını ve açığa bakan kilitli küplerini
  "açılacak" sayar; başka bir kilit duvar kalır.
- API: `HasKeys`, `KeyCount`, `KeyOf(i)` (toplanınca -1), `LockOf(i)`, `IsLocked(i)`, `IsGate(i)`, `IsEarned(key)`,
  `LockedCount`, `LocksOf(key)`. `Copy()` ve `CopyAsSeen()` hepsini kopyalar; anahtarlar oyuncuya görünür.
- Başlangıç doğrulaması:
  - anahtar hücresi tahtada ve dolu olmalı, anahtar numarası negatif olamaz;
  - bir hücrede iki anahtar, iki küpte aynı anahtar olamaz;
  - kilit tahtada olmalı ve bir küpün tuttuğu anahtarı göstermeli; aynı hücre iki kez kilitlenemez;
  - anahtar/kilit gizemli ya da buzlu hücrede olamaz.

**Oyunda (`GameSession`):**

- `KeyCollected(key, cell)`: küp toplandığı karede bir kez, buz olaylarından sonra.
- `LockOpened(cell, key)`: her kilit için bir kez, sırayla, anahtardan sonra.
- 1x ve 3x hızda aynı anahtar ve kilitler aynı sırada açılır.
- Undo/restart: kilit durumu `Board.Copy()` ile `SessionCheckpoint`'e girer. Başa dönülünce kilitler ve kapılar geri
  gelir. Geri yüklenen oturum eski anahtar/kilit olaylarını tekrar bildirmez.
- Joker kamyon kilitli küpe gönderilemez: `WildBlock.KeyLocked` ("That cube is locked: collect its key first.",
  `wild.block.key_locked`). Kapı küp olmadığından `NoCube` döner.

**Görünüm (`GridPresenter`, `CubeField`, `KeyLook`):**

- `CubeField`: `KeyOf`, `LockOf`, `IsLocked`, `IsGate`, `KeyCount`/`LockedCount`/`GateCount`. Kapı boş bir hücrede
  olduğu hâlde `Sync` onu izler ve açılınca bildirir.
- Her anahtarın bir rengi vardır (`KeyLook.Colors`: altın, gümüş, bakır, mor, yeşil, pembe, sonra baştan).
- Anahtar küpünün üstünde koyu, yuvarlak bir rozet (`KeyLook.Badge`, `KeyLook.Dark` = `#2b2233`) vardır. Rozetin çevresi
  anahtar renginde bir halkadır (`BadgeRing`), içinde anahtar renginde anahtar çizilir (`KeyLook.Key`). Kilitli küpte
  aynı rozette asma kilit (`KeyLook.Padlock`) ve koyu anahtar deliği (`Keyhole`) vardır. Rozet her küp renginde koyu
  olduğundan, anahtarın rengine yakın bir küpte de okunur. Rozet küpün düz üst yüzünde kalır (yarıçap 0,38).
- Kapı küp gibi değil bariyer gibi görünür: koyu, alçak bir taban (küpün %20'si, `GateHeight`), üstünde anahtar renginde
  çerçeve ve köşeden köşeye çarpı (`GateTop`), ortada küçültülmüş asma kilit rozeti (`GateBadgeScale` = 0,6). Kilit
  eşleşmesi renk + şekille anında okunur.
- İlk sürümde şekiller küp üstünde yalnızca ince koyu kenarlıydı ve kapı anahtar renginde alçak bir bloktu; örnek
  bölümün altın renkli küplerinde anahtar ve kilit kayboluyor, kapı küçük bir küp gibi görünüyordu. Bu yüzden rozet ve
  bariyer görünümüne geçildi; örnek bölümün sarı küp rengi de mercana (`#e8684a`) çevrildi.
- Seviyede birkaç tane olduklarından her işaret küçük ayrı bir nesnedir (instanced değil).
- Açılınca asma kilit ya da kapı kalkar ve kilitli küp pop yapar. Reduced Motion'da pop yok. Anahtar küpüyle birlikte
  gider.

## 5. Çıkmaz analizi (validator)

Kendiliğinden açılma / erime kuralı çıkmaz üretmemeli. Doğrulayıcı tahtayı **tepsiden bağımsız** bir sabit noktaya
kadar oynar: her renk için ulaşılabilir küpleri toplar, açılanları ve erimiş olanları ekler, yeni bir şey olmayana kadar
sürer.

- Sonunda hâlâ gizli olan her küp: `MYSTERY_NEVER_REVEALED` (`/rules/mystery/cubes/k`). Baştan açılan `exposed` küp için
  uyarı `MYSTERY_REVEALED_AT_START`.
- Sonunda hâlâ buzlu olan her küp: `ICE_NEVER_MELTS` (`/rules/ice/cubes/k`), mesajda kalan katman. Örnek: köşedeki
  3 katmanlı küp (yalnızca 2 komşusu var) veya birbirini bekleyen iki buzlu komşu (`ice-locked-pair`).
- Geçersiz katman (0, 4, 2,5, eksik) yapısal hatadır (`OUT_OF_RANGE` / `WRONG_TYPE` / `MISSING_FIELD`); hücre boş ya da
  dışarıda `ICE_CELL`, aynı hücre iki kez `DUPLICATE_ICE_CELL`.
- Anahtar ve kilitler (Görev 44). Önce yapı ve referans hataları:

  | Kod | Yol | Ne zaman |
  |---|---|---|
  | `MISSING_FIELD` | `cubes`/`locks` ya da girdinin `key`'i | Eksik anahtar ID'si |
  | `INVALID_VALUE` | `…/key` | Ad deseni tutmuyor |
  | `KEY_CELL` | `/rules/keys/cubes/k/cell` | Boş ya da dışarıda |
  | `DUPLICATE_KEY_CELL` | `/rules/keys/cubes/k/cell` | Bir hücrede iki anahtar |
  | `DUPLICATE_KEY` | `/rules/keys/cubes/k/key` | Aynı ad iki küpte |
  | `LOCK_CELL` | `/rules/keys/locks/k/cell` | Dışarıda (boş hücre geçerlidir: kapı) |
  | `DUPLICATE_LOCK_CELL` | `/rules/keys/locks/k/cell` | Aynı hücre iki kez kilitli |
  | `UNKNOWN_KEY` | `/rules/keys/locks/k/key` | Referans hatası: hiçbir küp o anahtarı tutmuyor |

  Bunlar yoksa sabit noktada hâlâ duran her anahtar küpü `KEY_NEVER_COLLECTED` (`/rules/keys/cubes/k`), hâlâ kapalı her
  kilit `LOCK_NEVER_OPENS` (`/rules/keys/locks/k`) olur. Kesin tespit edilen çıkmazlar şunlardır:
  - **kendi kilidinin arkasındaki anahtar** (`keys-behind-own-lock`);
  - **erişim döngüsü**: A'nın anahtarı B'nin kilidinde, B'ninki A'nınkinde (`keys-cycle`);
  - **kendi açacağı kapılarla çevrili anahtar** (`keys-walled-in`).

C#'ta `MechanicCheck` gerçek `Board` sınıfını oynatır; TS'te `analyzeMystery`, `analyzeIce` ve `analyzeKeys` aynı kuralı
bağımsız yazar. İki dil ortak fixture'larda aynı sonucu verir.

## 6. Çözücüler bilmediği kuralı çözülebilir saymaz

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
dokunuş, kazanma oranı 0,917 (Easy), 11 katmanın hepsi kırılır; `key-vault` boostersız 20 tick / 5 dokunuş, kazanma
oranı 0,792 (Medium); anahtar bir kez, üç kilit sırayla açılır.

## 7. İpucu ile editör doğrulaması ayrı

| | Renkleri biliyor mu? | Kullanan |
|---|:-:|---|
| Oyuncu ipucu (`HintSearch`), Shuffle (`TrayShuffle`) | **Hayır** — `GameEngine.CopyAsSeen()` üzerinde arar | Oyuncu |
| Editör/validator çözüm doğrulaması (`MechanicCheck`, `GreedySolver`, `RandomPlayer`, `LevelDraft.Problems`) | Evet | Bölüm tasarımcısı, araçlar |

Testte iki bölüm yalnızca iki gizli küpün renkleri yer değiştirerek ayrılır. İkisi de gizli kaldıkça her ipucu ve
Shuffle planı birebir aynıdır. Buz ve anahtar/kilitler görünür bilgidir. İpucu ve Shuffle katmanları, kilitleri ve
kapıları bilir. İpucunun tahtası (`CopyAsSeen`) aynı kilitlerle oynar, `OpensUp` yoldaki anahtarı sayar.

## 8. Yazım ve yayın

- `LevelDraft`: `SetMystery`, `MysteryAt`, `MysteryCubes`; `SetIce(x, y, katman 0..3)`, `IceAt`, `IceCubes`;
  `SetKey(x, y, ad|null)`, `SetLock(x, y, ad|null)` (küpte kilitli küp, boşta kapı), `KeyAt`, `LockAt`, `KeyCubes`,
  `Locks`, `HasKeys`; `HasMechanics` ([`LEVEL_EDITOR.md`](LEVEL_EDITOR.md)). Pencere araçları Görev 59'da.
- **CubeHaul ▸ Levels ▸ Play Mystery Sample** / **Play Ice Sample** / **Play Keys Sample**: örnek bölümü oyun sahnesinde oynatır
  (`EditorTestLevel`).
- **Yayın yok:** `published-levels.json`'a mekanikli içerik ancak onaylı bir içerik planıyla eklenir. Editörün
  **Add to catalog** düğmesi mekanikli bölümü reddeder.

## 9. Testler

| Test | Nerede | Ne sınar |
|---|---|---|
| `MysteryCubeTests` (20) | EditMode + `dotnet test` | Blokaj ve hedef olmama; iki kuralın bir kez açılması ve sırası; `OpensUp` sızdırmıyor; `CopyAsSeen` açmıyor, `Copy` açıyor; kuralsız tahta klasik; hatalı kurallar reddediliyor; çıkmaz analizi; örnek bölüm geçerli, çözülebilir ve `GameSession`'da kazanılıyor (8 açılış, gerçek renkler); olay bir kez, undo yeniden gizliyor; Wild `Hidden`; ipucu ve Shuffle gizli renge bağlı değil; `CubeField.Hidden`; pop eğrisi ve soru işareti; `LevelDraft` yazımı; üretimde zorluk kurallarla |
| `IceCubeTests` (20 / 25) | EditMode + `dotnet test` | Ortogonal komşu katman alır, çapraz almaz; claim/pending almaz, `OpensUp` claim'lerle; aynı toplama tekrarı etkisiz; blokaj ve hedef olmama; çoklu buz zinciri ve kırılma sırası; `Copy`/`CopyAsSeen`; hatalı buz reddi; klasik tahta ve mystery bölümünde buz yok; örnek bölüm geçerli, kurallarla çözülür, kazanılır, her karede renk kapasitesi korunur, 11 kırılma her katman için bir kez; 1x/3x deterministik; undo/restart katmanları geri getirir, eski kırılma tekrar bildirilmez; Wild `Frozen`; bilinmeyen mekanik `Unsupported`, oyun/çözücü/baker reddeder; bake kurallı doğrulama; validator kodları/yolları; gizem+buz birleşimi engelli; `CubeField.IceOf`; buz bloğu (katmanla kalınlaşır ve buzlanır, hücrede kalır, renkler buz altında ayrılır) ve katman başına beyaz kenarlı bir elmas; `LevelDraft` buz yazımı |
| `KeyLockTests` (24 / 27) | EditMode + `dotnet test` | Claim açmaz, collect açar; bir anahtar bütün kilitlerini sırayla bir kez açar, aynı toplamanın tekrarı hiçbir şey değiştirmez; kapı açılana dek duvar (açık alan, `OpensUp`); sonradan açık alanla birleşen kapı; kilitli küp blokaj + hedef değil + kapasitesi tepside; kendi kilidinin arkasındaki anahtar ve döngü çıkmaz; kapalı kapıdan rota yok, açılma yoldaki rotayı bozmaz; `Copy`/`CopyAsSeen`; hatalı anahtar/kilit reddi; klasik tahta ve öğretici etkilenmez; örnek bölüm geçerli, küp renkleri anahtar renginden uzak, boostersız çözülür ve kazanılır, kapasite korunur; olay claim'de değil collect'te, bir kez; 1x/3x deterministik; undo/restart kilitleri geri getirir, olaylar tekrar bildirilmez; Wild `KeyLocked`, kapı `NoCube`; ipucu kilitleri görür; bake kurallı doğrulama; validator kodları/yolları; birleşim engelli; yazıcı birebir; `CubeField` işaretleri; `KeyLook`; `LevelDraft` yazımı |
| `MysterySceneTests` (2) | **PlayMode** | Gizli küpler gri + soru işareti + gri yatak; açılınca gerçek renk, pop, eski boyuta dönüş; Reduced Motion'da pop yok |
| `IceSceneTests` (2) | **PlayMode** | Her buzlu küp saydam bir buz bloğunda (transparent, katmana göre alfa), beyaz buz + katman başına bir elmas, renkler `IceLook`'tan; kırılınca katman azalır, pop, eski boyuta dönüş, bir kez; erimişte buz yok; Reduced Motion'da pop yok |
| `KeySceneTests` (2) | **PlayMode** | Anahtar, asma kilit ve iki kapı çizili; renkler `KeyLook`'tan, mesh'ler rozet + halka/şekil (+ anahtar deliği); kapı koyu taban + anahtar renginde çarpı + asma kilit rozeti, küpten alçak; anahtar toplanınca hepsi kalkar, kilitli küp pop yapar ve eski boyuta döner, bir kez; Reduced Motion'da pop yok |
| Ortak fixture'lar | C# `SharedFixtureTests`, TS `validate.test.ts` | 7 geçerli + 42 geçersiz v2 dosyası (Görev 44: `keys-minimal`, `keys-gate` + 14 `keys-*` geçersiz), iki dilde aynı kod/yol; JSON Schema v2 uyumu; kanonik yazım |
