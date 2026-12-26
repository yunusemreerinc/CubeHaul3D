# Opsiyonel mekanikler: gizemli küpler (Görev 42), buzlu küpler (Görev 43), anahtar ve kilitler (Görev 44), çok renkli kasalar (Görev 45), katmanlı küpler (Görev 46), yol açılmaları (Görev 47), büyük kapasiteli kamyonlar (Görev 48), taktik bütçeli challenge (Görev 49)

Klasik oyun cube-hunt'ın kurallarıyla oynanır ve değişmez. Yeni mekanikler bölüm bölüm, **açık bir bayrakla** ve şema
v2 ile gelir. Bu belge altyapıyı ve ilk yedi mekaniği anlatır: **gizemli küp**, **buzlu küp**, **anahtar/kilit**,
**çok renkli kasa**, **katmanlı küp**, **yol açılması** ve **büyük kamyon**. Çok renkli kasa tepsinin, büyük kamyon
motorun (`GameEngine`), ötekiler tahtanın kuralıdır. Görev 49'un **challenge** bayrağı (§14) tahtayı değil
oyuncunun taktiklerini sınırlar; ayrıntısı [`CHALLENGE.md`](CHALLENGE.md). Görev 50 aynı altyapıya eklenecek.

| | |
|---|---|
| **Şema** | `schemaVersion: 2` + zorunlu `rules` ([`LEVEL_FORMAT.md`](LEVEL_FORMAT.md) §2.6), [`level-definition.v2.schema.json`](../LevelFormat/level-definition.v2.schema.json) |
| **Örnek bölümler** | [`mystery-gift.level.json`](../LevelFormat/examples/mystery-gift.level.json) (7×7, 8 gizemli küp), [`ice-window.level.json`](../LevelFormat/examples/ice-window.level.json) (7×7, 6 buzlu küp, 1–3 katman), [`key-vault.level.json`](../LevelFormat/examples/key-vault.level.json) (7×7, bir anahtar: 2 kapı + 1 kilitli küp), [`mixed-cargo.level.json`](../LevelFormat/examples/mixed-cargo.level.json) (7×7, 11 kasa, 3'ü çok renkli), [`layer-cake.level.json`](../LevelFormat/examples/layer-cake.level.json) (7×7, 6 iki katmanlı hücre), [`side-door.level.json`](../LevelFormat/examples/side-door.level.json) (7×7, 2 yol açılması), [`heavy-haul.level.json`](../LevelFormat/examples/heavy-haul.level.json) (6×6, kapasite 2), [`tactic-budget.level.json`](../LevelFormat/examples/tactic-budget.level.json) (29×29 klasik tahta, taktik bütçesi 4). Hiçbiri yayında değil |
| **Testler** | `MysteryCubeTests` (EditMode, 20), `IceCubeTests` (EditMode, 20 test / 25 durum), `KeyLockTests` (EditMode, 24 test / 27 durum), `MultiColorCrateTests` (EditMode, 21), `StackedCubeTests` (EditMode, 19 test / 23 durum), `RoadOpeningTests` (EditMode, 27 test / 34 durum), `BigTruckTests` (EditMode, 22 test / 30 durum), `ChallengeBudgetTests` (EditMode, 13), `MysterySceneTests` + `IceSceneTests` + `KeySceneTests` + `MultiColorSceneTests` + `StackedSceneTests` + `RoadSceneTests` + `BigTruckSceneTests` + `ChallengeSceneTests` (PlayMode, 2 + 2 + 2 + 2 + 4 + 3 + 4 + 5), ortak fixture'lar (C# + TS) |

---

## 1. Altyapı

| Katman | Tür | Görev |
|---|---|---|
| Domain | `BoardRules`, `MysteryCube`, `MysteryReveal`, `IceCube`, `KeyCube`, `KeyLock`, `StackedCube`, `RoadOpening` | Tahtanın cube-hunt dışındaki kuralları. `BoardRules.Classic` = hiçbiri; böyle bir tahta önceki gibi oynar |
| Domain | `ColorQuota`, `CrateSpec(id, quota)`, `Crate` | Tepsinin kuralı (Görev 45): renk başına kotalı kasa. Klasik kasa aynı API'yi tek renkli kasa olarak yanıtlar (§5) |
| Domain | `GameEngine(…, cargoCapacity)`, `Crate.Reserved`/`Free`, `Dispatch.Haul`, `CollectHaul` | Motorun kuralı (Görev 48): bir kamyon bir turda birden çok küp taşır (§8) |
| Levels | `MechanicDefinition`, `Mechanics` | Bilinen mekaniklerin kaydı: ad, hangi şema sürümünden beri, kısa açıklama, tahtanın onu oynayıp oynamadığı (`BoardPlaysIt`). Şimdilik `mystery`, `ice`, `keys`, `multiColor`, `stacked`, `roads`, `bigTrucks`, `challenge` |
| Levels | `LevelRules`, `MysteryRules`, `IceRules`, `KeyRules`, `StackedRules`, `RoadRules`, `BigTruckRules`, `…CubeDefinition`, `LockDefinition`, `RoadOpeningDefinition` | Dosyadaki `rules`. `ToBoardRules()` yalnızca `mechanics`'te açılmış mekanikleri tahtaya taşır |
| Levels | `BlockDefinition.Quota`, `TrayDefinition.HasMultiColor` | Tepsideki `colors` kasası; `TrucksOf(color)` kotaları da sayar |
| Levels | `LevelValidator` / `validate.ts` | Yapı + S6 kuralları; iki dilde aynı kod ve yol |
| Levels | `MechanicCheck` / `analyzeMystery`, `analyzeIce`, `analyzeKeys` | Çıkmaz analizi (§9). Görev 42'deki `MysteryCheck` buzla genelleşti ve yeniden adlandırıldı (`.meta`/GUID korundu) |
| Levels | `GreedySolver.Check` → `SolveCheck` (`Solved` / `NotSolved` / `Unsupported`) | Bölümün kendi kurallarıyla çözüm doğrulaması (§10) |

**Kurallar:**

- Bir mekanik ancak `rules.mechanics`'te adı varsa çalışır; açılan her mekaniğin verisi zorunludur
  (`MECHANIC_WITHOUT_DATA`), açılmamış mekaniğin verisi hatadır (`MECHANIC_NOT_ENABLED`). Bilinmeyen ad
  (`UNKNOWN_MECHANIC`) okunmaz: eski bir oyun anlamadığı bir kuralı sessizce yok saymasın. `multiColor`'ın `rules`
  altında bölümü yoktur: verisi tepsideki `colors` kasalarıdır (§5).
- Desteklenmeyen birleşimler açıkça engellenir. Şimdilik:
  - **iki mekanik bir bölümde birleşmez** (`MECHANICS_NOT_COMBINABLE`, `/rules/mechanics/k`). `Mechanics.CanCombine`
    her çift için `false`; birleşimler ancak birlikte tasarlanıp test edildiğinde açılacak. Tek istisna
    **`keys` + `roads`** (Görev 47): bir yol açılması bir anahtarı bekleyebilir (§7). `Board` aynı hücrede gizem +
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

## 5. Çok renkli kasa (Görev 45)

Bir **çok renkli kasa** tek renk + adet yerine renk başına bir **kota** taşır (ör. 3 kırmızı + 2 mavi). Toplam kamyon
sayısı kotaların toplamıdır. Mekanik tahtayı değil tepsiyi değiştirir: küpler, erişim ve rotalar klasik kalır.

```json
"rules": { "mechanics": ["multiColor"] },
"tray": { "columns": [ [
  { "id": 2, "colors": [ { "color": 0, "count": 2 }, { "color": 2, "count": 2 } ] },
  { "id": 6, "color": 1, "count": 3 }
] ] }
```

- Yalnızca şema v2'de ve `multiColor` açıkken. Bir kasada `colors` **ya da** `color`/`count` bulunur, ikisi birden
  bulunmaz. 2–4 renk, her renk bir kez (`DUPLICATE_CRATE_COLOR`), her kota 1..9999, kasa toplamı ≤ 9999. Klasik tek
  renkli kasaların biçimi değişmedi; aynı tepside ikisi karışabilir.
- Kasa ID'leri tepside yine tekildir. Renk kapasitesi (`TRAY_TOTAL_MISMATCH`) her rengin kotalarını da sayar: her renk
  için tepsideki kamyonlar = o rengin küpleri.

**Dağıtım kuralı (`GameEngine.Tick` → `PickMulti`):**

1. Kasanın renkleri **dosyadaki sırayla** denenir.
2. Kotası > 0 olan ve tahtada **ulaşılabilir, claim edilmemiş** küpü bulunan ilk renk kazanır. Hücre o rengin olağan
   hedefidir (`Board.PickTarget`), yani seçim klasikteki gibi deterministiktir.
3. Yalnızca o rengin kotası bir azalır (`Crate.Spend(color)`); `Dispatch.Color` taşınan renktir.
4. Hiçbir renk gidemiyorsa o tick kamyon çıkmaz. Kasa başka rengin küpünü **asla** almaz.
5. Bütün kotalar bitince slot boşalır (`CrateEmptied` bir kez).

Oyuncu renk seçmez. Eşitlik bozucu yalnızca kota sırasıdır, bu yüzden 1x ve 3x'te her koşu aynıdır. Aynı tick'te iki
slot aynı küpü alamaz: her claim bir sonraki `PickTarget`'tan önce işlenir.

**Joker kamyon (Wild Truck) çatışması:** çok renkli kasa, kamyonu kalan her renk için o rengin kaynağı sayılır.
Wild Truck, küpün rengindeki kotadan bir kamyon alır; kaynak sırası değişmedi (önce inmiş slotlar, sonra tepsi, en son
uçan kasa). `WildSource.Color` taşınan renktir, `CountLeft` kasanın kalan bütün kamyonlarıdır. Kotası bitmiş renk için
kasa kaynak değildir: kırmızı kamyon mavi küpü asla taşımaz.

**Değişmezler:**

- Her an, her renk için: *tepsi + slotlardaki o rengin kotaları + yoldaki claim'ler = kalan küp*.
- Her kasanın kotalarının toplamı = `Count`.

Testler bunu her 20 karede bir sınar. Örnek bölümün sonunda her kasa tam kendi kotasını taşımış olur.

**Klasik kasa:** aynı API'yi (`IsMultiColor` false, `ColorCount` 1, `ColorAt`, `CountAt`, `CountOf`, `Carries`) tek
renkli kasa olarak yanıtlar. `Color` ve `Count` önceki gibidir. Çok renkli kasada `Color` öncü renktir (kamyonu kalan ilk
renk), `Count` bütün kamyonlardır.

**Oyun durumu (`GameState`):** `CanEat`, `OpensUpFor`, `ReachFor`, `StillToSend(color)`, `DockedLike`, `TapTier`. Bunlar
klasik kasada önceki hesaplarla birebir aynıdır. Çok renkli kasada kotası kalan renklere bakar:

- `SlotBlocked` = hiçbir rengi ne ulaşılabilir ne de açılacak;
- `TapTier` 3 = her rengin kotası şu an karşılanıyor;
- `TapTier` 2/1 = herhangi bir rengi ulaşılabilir / açılacak.

İpucu, `CarefulPlayer`, `AutoPlayer`, Shuffle ve açgözlü/rastgele çözücüler bunları kullanır. Klasik bölümlerde
seçimler ve TS paritesi değişmedi.

**Undo / restart:** kotalar `Crate` kopyasıyla `GameEngine.Copy()` / `SessionCheckpoint`'e girer. Geri yükleme kotaları
olduğu gibi getirir; kopyayı oynamak aslını değiştirmez.

**Üretici desteklemez:** `LevelBuilder` yalnızca klasik kasa üretir. Çok renkli tepsi elle yazılır:

- `LevelBaker.Bake` `multiColor` bölümünü `NotSupportedException` ile reddeder;
- `LevelDraft.Generate` de reddeder, böylece elle yazılmış tepsi asla sessizce değişmez;
- `generation` bölümü olmayan bir dosya `LevelDraft`'a açıldığında `generation.columns` tepsinin sütun sayısını alır.

Çözüm doğrulaması (`GreedySolver`, `RandomPlayer`) desteklenir: ikisi de `GameEngine` ile oynar.

**HUD (`MultiColorLook`, `CrateWidget.Compartments`):**

- Gövde nötr gri (`#5b6270`), tek bir rengin kasası gibi okunmaz.
- Yüzde renk başına bir bölme vardır, kasanın sırasıyla: o renkte, üzerinde kalan kamyon sayısı. Kasanın kendi sayısı
  gizlenir. Renk sembolleri açıksa her bölmede kendi sembolü görünür.
- Kotası biten renk yerinde kalır, soluklaşır (alfa 0,3).
- Bölmeler slotun ilerleme çubuğunun üstündedir. Tepside, slotta ve uçarken aynı görünür; arka sıralarla birlikte
  solar. Görünüm yalnızca motorun kotalarını gösterir.

**Örnek `mixed-cargo`:**

- 7×7, 4 renk, 3 slot, alt kenar; 11 kasa, 3'ü çok renkli: 2 kırmızı + 2 turkuaz, 2 lacivert + 4 sarı,
  6 turkuaz + 5 lacivert.
- Açgözlü çözücü boostersız 19 tick / 11 dokunuşta çözer; kazanma oranı 0,792 (Medium, 24 rastgele oyun).
- `generation` bölümü yoktur.

## 6. Katmanlı küpler (Görev 46)

Bir hücrede **iki katman** olabilir: üstteki küp alttakini örter. Bu, aynı 2D grid üzerinde z-index'tir; serbest 3D
voxel ya da fizik değildir. İlk sürüm iki katmanla sınırlıdır.

```json
"rules": {
  "mechanics": ["stacked"],
  "stacked": { "cubes": [ { "cell": 43, "color": 1 }, { "cell": 29, "color": 2 } ] }
}
```

**Veri modeli:**

- `picture.cells[i]` **üst** küpün rengidir (yığın yoksa hücrenin tek küpü).
- `rules.stacked.cubes[k]` = `{ cell, color }`, o hücrenin **alt** küpü. Yalnızca dolu bir hücrenin altına, hücre
  başına bir tane konur.
- Hücre kimliği `(x, y, layer)` benzersizdir: `layer` 0 = zemin (alt), 1 = üst (`StackedCube.Ground` / `Top`).
  `Board.LayerOf(i)` hücrenin şu anki küpünün katmanını verir (boşsa −1).
- v1 dosyalar ve `stacked` açık olmayan v2 dosyalar etkilenmez. `LevelRules.UnderColors(n)` mekanik kapalıyken `null`
  döner.

**Kesin erişim ve yol sözleşmesi (`Board`):**

| Durum | Hücrenin küpü (`Cell`) | Hedef olabilir mi? | Hücre yol / açık alan mı? |
|---|---|---|---|
| Yığın, üst küp duruyor | üst küpün rengi | Yalnızca **üst** küp; açığa bakıyorsa ulaşılabilir. Alt küp hiçbir renk için hedef değildir | Hayır |
| Üst küp claim edildi | hâlâ üst küp | Hiçbiri: alt küp claim edilemez, üst küp zaten alındı | Hayır |
| Üst küp toplandı (`Eat`) | **alt** küpün rengi | Alt küp, mevcut yatay erişim koşulu (hücre kenara ya da açık alana değiyor) sağlanıyorsa **hemen** ulaşılabilir | **Hayır:** alt küp hücreyi doldurmaya devam eder |
| Alt küp de toplandı | boş | — | Evet; arkasındaki kapalı boşlukla birlikte açılır (klasik kural) |

- Kamyonlar yalnızca mevcut sürülebilir zeminden (açık hücrelerden) gider. Bir kolon "boş görünse" bile alt küp duran
  hücre doludur: rota oradan geçmez, onun arkasındaki küpler de açılmaz.
- Üst küpün toplanması etrafında hiçbir şey açmaz. Alt küp hücrenin erişimini değiştirmez: üst küp ulaşılabildiyse alt
  küp de ulaşılabilir.
- `OpensUp(color)`: yolda olan bir üst küp, altındaki renk `color` ise `true` döner, etrafına flood başlatmaz. Alt küp
  claim edilince klasik küp gibi hücresini açar.
- `Board.UnderOf(i)`, `IsStacked(i)`, `StackedCount`, `UncoveredCount`, `UncoveredAt(k)` → `(cell, color)` (açılma
  sırasıyla kayıt).
- Birleşim yok: `Board` yığını gizem, buz ve anahtar/kilitle reddeder. `Mechanics.CanCombine` `false`.

**Kapasite ve kalan:**

- `Board.Remaining` ve `RemainingOf(color)` iki katmanı da sayar.
- Renk kapasitesi (`TRAY_TOTAL_MISMATCH`) alt küpleri de sayar: her renk için tepsideki kamyonlar = o rengin iki
  katmandaki küpleri. Yalnızca alt küpte kullanılan renk `UNUSED_PALETTE_COLOR` vermez.
- Değişmez: *tepsi + slotlar + yoldaki claim'ler = kalan küp (iki katman)*. Testler bunu her 30 karede sınar.
- `LevelDefinition.CubeCount` = resim küpleri + alt küpler. HUD'da ayrı bir "kalan küp" sayacı yoktur; kasa sayıları
  zaten iki katmanı taşır. Oturum günlüğü `CubeCount`'u kullanır.

**Olay ve görünüm:**

- `GameSession.CubeUncovered(cell, color)`: üst küp toplanınca bir kez. Geri yüklenen oturum öncekileri yeniden bildirmez.
- `CubeField(picture, under)`: `IsStacked`, `UnderOf`, `GroundColorOf`, `StackedCount`, `UncoveredCount`. `Sync` alt
  küpe geçişi bir değişiklik olarak bildirir.
- 3D (`GridPresenter`, `StackLook`):
  - örtülü alt küp zeminde, tam genişlikte ama yarım yükseklikte bir **taban** (`UnderHeight` 0,5). Taban kendi
    renginin gölgesinde çizilir (`StackLook.Covered`: renk %30 koyulaşır), sanki üst küp onu gölgeliyormuş gibi. Böylece
    yanındaki ya da arkasındaki aynı renkli tam küple birleşmez; açılınca kendi rengine döner;
  - üst küp %80 boyda (`TopScale` 0,8), küçük bir aralıkla (`Seam` 0,02) tabanın üstünde durur. Taban üst küpün
    çevresinde kendi renginde bir **kenar** olarak görünür;
  - yığın bir küpten yalnızca ~1,3 kat yüksektir. Böylece eğik kamerada üst küp arka satırın üstüne taşmaz, kendi
    hücresinde okunur;
  - yatak alt küpün rengindedir.
  - Üst küp toplanınca ya da kamyon onu alınca alt küp tam bir küpe büyür, gölgeden çıkıp kendi rengini alır ve
    hücrenin küpü olur (kısa pop; Reduced Motion'da yok).
  - Yükleme ankrajı (`TopCenter`) yığının tepesidir. Kamera, tahtadaki yığınlar için `ExtraHeight` kadar yüksekliği
    görüş alanında tutar (`GameCameraRig.ObjectHeight`).
  - Undo ile geri gelen oturumda `Settle(board)` yığınları tahtayla eşler. Alt küpü yükleyen kamyon `TakeCube(cell,
    color)` ile alt küpü alır.
- Önizleme (`LevelPreview`): alt küp koyulaştırılmış bir çerçeve, üst küp içinde; açıklamada `· N STACKED`.

**Doğrulayıcı (C# + TS, aynı kod/yol):**

| Kod | Yol | Ne zaman |
|---|---|---|
| `STACKED_CELL` | `/rules/stacked/cubes/k/cell` | Hücre boş ya da dışarıda |
| `DUPLICATE_STACKED_CELL` | `/rules/stacked/cubes/k/cell` | Bir hücrenin altında iki küp |
| `STACKED_COLOR` | `/rules/stacked/cubes/k/color` | Renk paletin dışında |

Yapısal hatalar (eksik alan, yanlış tür, aralık dışı sayı) `MISSING_FIELD` / `WRONG_TYPE` / `OUT_OF_RANGE` olur.
Çıkmaz analizi gerekmez: açılan alt küp her zaman hemen ulaşılabilir, yani yığın kendi başına çıkmaz üretmez.

**Üretici desteklemez:** `LevelBaker.Bake` `stacked` bölümünü `NotSupportedException` ile reddeder. Tepsi elle yazılır.
Çözüm doğrulaması (`MechanicCheck`, `GreedySolver`, `RandomPlayer`, ipucu, Shuffle) desteklenir, çünkü hepsi `Board`
ile oynar. Undo/restart: yığınlar `Board.Copy()` / `SessionCheckpoint` ile kopyalanır.

**Örnek `layer-cake`:**

- 7×7, 3 renk, 4 slot, alt kenar; 33 resim küpü + 6 alt küp = 39.
- Alt satırda 3 yığının altında ahududu, 5. satırda 3 yığının altında çikolata.
- Açgözlü çözücü boostersız 14 tick / 6 dokunuşta çözer; kazanma oranı 1 (Easy, 24 rastgele oyun).
- `generation` bölümü yoktur.

## 7. Yol açılmaları (Görev 47)

Bölüm, **tanımlı bir koşul** sağlanınca kamyonlara yeni bir giriş açabilir: `edges` ile kapalı bir kenardaki sınır
hücresinin o kenarı (duvarı) kalıcı olarak açılır. İlk sürümde açılmalar **yalnızca açılır**, hiç kapanmaz. Rastgele
yol üretimi ya da fizik tabanlı trafik yoktur: yol ağı `RoadLayout`'un sabit çevre yoludur, açılma yalnızca o yoldan
tahtaya girilebilecek yeni bir kenar ekler.

```json
"rules": {
  "mechanics": ["roads"],
  "roads": {
    "openings": [
      { "cell": 14, "side": "left", "collect": 45 },
      { "cell": 13, "side": "right", "key": "gold" }
    ]
  }
}
```

**Koşul (tam olarak bir tane):**

- `collect: M` — M hücresindeki küp **toplanınca** (`Eat`). Claim yetmez: yolda olan kamyon duvarı açmaz.
- `key: "ad"` — o anahtar kazanılınca (Görev 44, `keys` açık olmalı). Anahtar önce kendi kilitlerini, sonra yolları açar.
- Bir koşula birden çok açılma bağlanabilir; hepsi aynı anda, dosyadaki sırayla açılır.

**Atomik ve deterministik (`Board`):**

- Açılma `Eat`/`EarnKey` içinde, tek adımda olur: açılma kaydedilir (`RoadOpenedAt`), kenar `OpenSides(i)`'ye eklenir,
  sonra erişim güncellenir: boş hücre açık alana bağlanır (flood) ya da açık alanın derinlikleri kısalır; küp hücresi
  hemen ulaşılabilir olur (`Expose`). Kapı (kilitli boş hücre) anahtarına kadar duvar kalır.
- `Board.RoadVersion` = açılan sayısı (ağ sürümü). `HasRoads`, `RoadOpeningCount`, `RoadOpeningAt(k)`, `IsRoadOpen(k)`,
  `RoadOpenedCount`, `RoadOpenedAt(j)`.
- **Board erişilebilirliği = gerçekten sürülebilir rota.** `IsReachable` ve `RoadPathPlanner` aynı `OpenSides`'ı okur:
  ulaşılabilir her küp için planlayıcı açık bir kenardan, yalnızca açık hücrelerden geçen bir rota bulur. Testler bunu
  örnek bölüm oynanırken her 3 karede, ulaşılabilir her küp ve her gönderilen kamyon için sınar.
- `OpensUp(color)`: yoldaki bir toplama bir yol açacak ve arkasında o renk ulaşılabilir olacaksa `true` (ipucu,
  AutoPlayer, açgözlü çözücü bunu bekler).
- `Copy`/`CopyAsSeen` açılma durumunu taşır; kopyalar birbirinden bağımsızdır.
- `Board` geçersiz açılmayı reddeder (dışarıda, kenarda değil, baştan açık, iki kez, koşulsuz ya da iki koşullu, boş
  hücre, tutulmayan anahtar) ve gizem, buz, katmanla birleşimini reddeder.

**Kamyonlar ve rota sürümü:**

- Açılma yalnızca giriş **ekler**; bu yüzden yolda ya da rampada bekleyen kamyonların planlanmış güvenli rotası geçerli
  kalır ve olduğu gibi tamamlanır (rota nesnesi ve noktaları değişmez).
- `TruckRoute.RoadVersion`: rotanın planlandığı ağ sürümü. Yeni kamyonlar güncel ağdan rota seçer.
- `RoadPathPlanner` planları önbellekte tutar; anahtar `NetworkStamp` = (kalan küp, açılan kilit, `RoadVersion`).
  Ağ ya da tahta değişince önbellek düşer (invalidation); aynı ağda aynı hedef aynı planı verir.
- `GameSession.RoadOpened(k)`: açılma başına bir kez (claim'de değil, collect'te). Geri yüklenen oturum öncekileri
  yeniden bildirmez.

**Görünüm ve debug:**

- `RoadGeometry.Build(w, h, edges, openings)`: her açılmanın duvar parçası ayrı bir **kapı** parçası olarak kesilir
  (`RoadPiece.Opening` = k). Açılma yoksa geometri birebir eskisidir (yol golden'ları değişmedi).
- `RoadView`: kapı kendi nesnesidir ("Door k"). Tahta onu açınca `RoadOpeningLook.OpenSeconds` (0,6 sn) içinde
  zemine gömülür (`Sink` = t³) ve gizlenir; Reduced Motion'da hemen. Başka bir tahta (yeni oyun, undo) gelince kapılar o
  tahtaya göre animasyonsuz ayarlanır.
- `RoadDebugGizmos`: açılmalar kırmızı (duvar) / yeşil (açık) çizilir, yol noktasına çizgiyle; `RoadVersion`
  değişince rotalar yeniden planlanır (`PlannedVersion`).
- Önizleme (`LevelPreview`): açılma kenarında kesikli tuğla şerit; açıklamada `· N ROADS`.

**Doğrulayıcı (C# + TS, aynı kod/yol):** `ROAD_CELL`, `DUPLICATE_ROAD`, `ROAD_ALREADY_OPEN`, `ROAD_CONDITION`,
`ROAD_COLLECT_CELL`, `ROAD_UNKNOWN_KEY`; yapı temizse sabit nokta analizi `ROAD_NEVER_OPENS` (anahtarlarla birlikte
oynanır: yol açılmasının arkasındaki anahtar da bulunur). Kodlar ve fixture'lar:
[`LEVEL_FORMAT.md`](LEVEL_FORMAT.md) §5.2.

**Çözücü, ipucu, undo:** `MechanicCheck`, `GreedySolver`, `RandomPlayer`, `HintSearch` (`CopyAsSeen`), Shuffle ve
`SessionCheckpoint` hepsi `Board` ile oynar, yani açılmaları ve güncel yol durumunu görür. Undo açılmadan önceki bir
ana dönünce duvar geri gelir. **Üretici desteklemez:** tepsi elle yazılır.

**Örnek `side-door`:**

- 7×7, 3 renk, 4 slot, yalnızca alt kenar açık. Sol üstte kapalı bir cep (`7, 8, 14, 15`).
- Cebin solu (hücre 14) alt orta küp (45) toplanınca, hücre 13'ün sağı 21 toplanınca açılır.
- Açgözlü çözücü boostersız 14 tick / 7 dokunuşta çözer; kazanma oranı 1 (Easy, 24 rastgele oyun). İki açılma da sırayla
  bir kez olur. `generation` bölümü yoktur.

## 8. Büyük kapasiteli kamyonlar (Görev 48)

Bir kamyon bir rota turunda **aynı renkten birden fazla küp** taşıyabilir. Kapasite bölümün kuralıdır ve bütün
kamyonlara uygulanır:

```json
"rules": {
  "mechanics": ["bigTrucks"],
  "bigTrucks": { "cargoCapacity": 2 }
}
```

**Sözleşme: kasa sayısı = küp birimi, kapasite ≠ araç sayısı.** Kasanın `count`'u önceki gibi **tek küp taşıyan kamyon
adedi**, yani küp birimidir; değişmez. `cargoCapacity` (2–4) yalnızca bir aracın bir turda alabileceği küp sayısıdır.
Her claim tam bir birim düşer; bekleyen (`Board.Pending`) ve toplanan sayaçları küp bazlıdır. Tepsi + slot birimleri
her an = tahtada henüz claim edilmemiş küp sayısı (klasik eşitlik korunur).

**Motor (`GameEngine`, `cargoCapacity` 1–`MaxCargoCapacity` = 4):**

- Kapasite 1 klasik oyundur: aynı kod yolu, `Dispatch.Haul = -1`, hiçbir haul yok.
- Kapasite > 1'de `Tick` bir slottan kamyon gönderirken: bir küp claim eder ve bir birim düşer; kasanın kalan serbest
  biriminden `min(kapasite − 1, Free)` kadarını bu kamyon için **rezerve eder** (`Crate.Reserved`; `Free = Count −
  Reserved`). Rezerve birim başka kamyonla gönderilmez; slot, rezerve birim varken boşalmaz (`Reserved ≤ Count`),
  yani aktif kamyon ve yükü slot bilgisiyle kaybolmaz.
- `CollectHaul(haul, hücre, out slotBoşaldı)`: küp toplanır (`Eat`); kamyonun yeri ve rezervi varsa **o anki tahtada**
  bir sonraki erişilebilir hedef (`PickTarget`) claim edilir, rezerve birim harcanır. Gizli, kapalı ya da henüz erişilemeyen
  küp asla önceden claim edilmez. Hedef yoksa (kapasite dolu, ya da o renkte ulaşılabilir küp yok) rezerv kasaya geri
  döner, haul biter ve kamyon **kısmi yükle** döner; geri dönen birim sonra kendi kamyonuyla gider.
- Diğer kamyonla claim yarışı: `PickTarget` claim edilmiş küpü vermez; iki kamyon aynı küpü alamaz. Yarışı kaybeden
  kamyon hedef bulamazsa birimini geri verir.
- Son claim kasanın son birimini harcarsa slot o anda boşalır (`slotBoşaldı`; oturum `CrateEmptied` yollar).
- `Won` son **collect** ile gelir (kalan küp 0); `GameSession.IsOver` ayrıca bütün kamyonların dönmesini bekler.
- `Step` (çözücü/test) bir kamyonun bütün turunu aynı adımda toplar. `Copy`/`CopyAsSeen` haul'ları ve rezervleri taşır.
- Çok renkli kasa ile kapasite > 1 motor tarafından da reddedilir (`ArgumentException`).
- **Wild Truck** her zaman tek küplük kamyondur ve yalnızca **serbest** birim kullanır; büyük kamyonun rezervine dokunmaz.

**Rota (`RoadPathPlanner.PlanLeg`):** toplamadan sonra kamyon bulunduğu park noktasından bir sonraki hedefe gider.
İki güvenli yol karşılaştırılır, kısa olan seçilir (eşitlikte saha): (1) **saha içinden** yalnızca açık hücrelerden
(BFS) taze bir kamyonun park edeceği hücreye; (2) geldiği yoldan çevre yoluna çıkıp yolu kısa yönden dolaşıp taze
kamyon gibi girmek. Bacak her zaman taze planın park noktasında biter ve eve dönüş o planın yoludur. Kapalı kenar ya da
dolu hücreden geçmez.

**Hareket (`TruckMotion`):** `Haul`, `Capacity`, `Load` (kasadaki küp), `Legs` (ilkten sonraki bacak), `GoesOn`,
`NextRoute`. Yükleme sürerken `ContinueTo(bacak, küp)` bir kez verilir; yükleme bitince kamyon eve değil bacağa çıkar.
Tünelden çıkış solması yalnızca ilk bacakta. `CargoShown`: yüklenen küp `LAND_AT`'ten itibaren görünür.
`TruckFleet.Continued` / `GameSession.TruckContinued` her yeni claim için bir kez, `CubeCollected`'tan sonra.

**Görünüm (`CargoLook`, `TruckVisual`, `TruckFleetView`):**

- Büyük kamyon: gövde kapasite başına %5 büyük (`BodyScale`), kasada yüksek yan kenarlar (boyalı), kasanın üstünde
  kapasite başına bir **pip** (yüklenen küp renginde dolar, kalan yer soluk).
- Kargo yığını: her küp kendi **ankrajında** (`CargoLook.Slot`): 2 → kasa boyunca iki küp, 3 → ikisinin üstünde
  bir, 4 → 2×2 blok (küpler `Fit` ile küçülür, kasanın içinde, çakışmaz). Yığın kargo küpünün çocuğudur; gövde
  duruşu ve oturma animasyonu ile birlikte hareket eder.
- Yükleme animasyonu küp başına: tahtadan kalkan küp k'ıncı ankraja uçar, iner, kendi toz bulutu ile (`Landings` küp
  başına). Havuz bir kamyonu klasik bölüme verirse büyük kamyon parçaları gizlenir.

**Kasadaki sayı (HUD, `HudModel.TrucksToGo`, `CrateWidget.CapacityBadge`):** motorun `count`'u küp birimi olarak
kalır, ama oyuncuya kasanın **göndereceği kamyon sayısı** gösterilir: `⌈Free / kapasite⌉` (kapasite 1'de `count`'un
kendisi, klasik görünüm aynı). Yüzün sağ üst köşesinde **"×N"** rozeti her kamyonun kaç küp aldığını söyler; ör.
6 küplük kasa kapasite 2'de **"3" ve "×2"** gösterir ve 3 kamyon gönderir. Sayı her kalkan kamyonla bir azalır; yoldaki
kamyonun rezerve birimini claim etmesi sayıyı değiştirmez. Kısmi yükle dönen kamyon rezervini geri verince sayı bir
artabilir (o birim için bir kamyon daha çıkacak). Slotta sayı 0'a inip kasa, yoldaki kamyonlar rezerve birimlerini
harcayana kadar yerinde kalabilir. İlerleme çubuğu kamyon sayısıyla ölçülür ve 1'i geçmez. Tepsi, slot ve uçan kasa
aynı kuralı kullanır; klasik bölümde rozet yoktur.

**Validator (C# + TS, aynı kod/yol):** `bigTrucks` başka hiçbir mekanikle birleşmez (`MECHANICS_NOT_COMBINABLE`;
çok renkli kasa, yol, anahtar, buz, gizem, katman). Yapı: `MISSING_FIELD`, `WRONG_TYPE`, `OUT_OF_RANGE` (1 ya da 5),
`UNKNOWN_FIELD`; bayraksız bölüm `MECHANIC_NOT_ENABLED`, bölümsüz bayrak `MECHANIC_WITHOUT_DATA`. Uyarı
`CARGO_CAPACITY_UNUSED`: tepsideki her kasa 1 ise hiçbir kamyon ikinci küpü alamaz.

**Çözücü, ipucu, undo, boosters:** `GreedySolver`, `RandomPlayer`, `HintSearch`, Shuffle ve `SessionCheckpoint`
motorun kopyalarıyla oynar, yani kapasiteyi ve yoldaki haul'ları görür. Undo yükleme ortasında alınan noktaya kamyonu
yüküyle, bacağıyla ve rezerviyle döner; restart haul'suz başlar. +1 Slot etkilenmez. **Üretici** klasik tepsi üretir;
bölüm sonra kapasitesiyle ölçülür (`LevelBaker`).

**Örnek `heavy-haul`:** 6×6, 3 renk, 4 slot, yalnızca alt kenar açık, 36 küp, kapasite 2. Açgözlü çözücü boostersız
8 tick / 6 dokunuş; kazanma oranı 1 (Easy). Basit oynayışta gönderilen kamyon sayısı kapasiteyle 36 → 19 → 14 → 11
(kapasite 1–4) azalır, toplanan küp hep 36'dır. Oturumda her küp bir kez toplanır, kamyon sayısı + devam bacağı = 36.

## 9. Çıkmaz analizi (validator)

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

## 10. Çözücüler bilmediği kuralı çözülebilir saymaz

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
oranı 0,792 (Medium); anahtar bir kez, üç kilit sırayla açılır; `mixed-cargo` boostersız 19 tick / 11 dokunuş, kazanma
oranı 0,792 (Medium); her kasa tam kendi kotasını taşır; `layer-cake` boostersız 14 tick / 6 dokunuş, kazanma oranı 1
(Easy); altı yığının her biri bir kez açılır; `side-door` boostersız 14 tick / 7 dokunuş, kazanma oranı 1 (Easy); iki
yol açılması sırayla bir kez; `heavy-haul` boostersız 8 tick / 6 dokunuş (aynı tepsi klasik kamyonlarla 13 tick),
kazanma oranı 1 (Easy). Büyük kamyonlu bölümde çözücüler bölümün kapasitesiyle oynar (`CreateGame`, `WinRate`).

## 11. İpucu ile editör doğrulaması ayrı

| | Renkleri biliyor mu? | Kullanan |
|---|:-:|---|
| Oyuncu ipucu (`HintSearch`), Shuffle (`TrayShuffle`) | **Hayır** — `GameEngine.CopyAsSeen()` üzerinde arar | Oyuncu |
| Editör/validator çözüm doğrulaması (`MechanicCheck`, `GreedySolver`, `RandomPlayer`, `LevelDraft.Problems`) | Evet | Bölüm tasarımcısı, araçlar |

Testte iki bölüm yalnızca iki gizli küpün renkleri yer değiştirerek ayrılır. İkisi de gizli kaldıkça her ipucu ve
Shuffle planı birebir aynıdır. Buz ve anahtar/kilitler görünür bilgidir. İpucu ve Shuffle katmanları, kilitleri ve
kapıları bilir. İpucunun tahtası (`CopyAsSeen`) aynı kilitlerle oynar, `OpensUp` yoldaki anahtarı sayar.

## 12. Yazım ve yayın

- `LevelDraft`: `SetMystery`, `MysteryAt`, `MysteryCubes`; `SetIce(x, y, katman 0..3)`, `IceAt`, `IceCubes`;
  `SetKey(x, y, ad|null)`, `SetLock(x, y, ad|null)` (küpte kilitli küp, boşta kapı), `KeyAt`, `LockAt`, `KeyCubes`,
  `Locks`, `HasKeys`; `HasMechanics` ([`LEVEL_EDITOR.md`](LEVEL_EDITOR.md)). Pencere araçları Görev 59'da.
- `LevelDraft.HasMultiColor`: çok renkli tepsi dosyadan gelir ve olduğu gibi korunur; resim değişince tepsi her tepsi
  gibi silinir, yeniden üretim klasik kasa verir. Kasa kotalarını düzenleyen pencere aracı yok (Görev 59).
- `LevelDraft`: `SetUnder(x, y, renk|-1)`, `UnderAt`, `StackedCubes`, `HasStacked` (Görev 46). Alt küp eklemek tepsiyi
  değiştirmez; `Problems` eksik kamyonu söyler. Pencere aracı yok (Görev 59).
- `LevelDraft`: `SetRoadOnCollect(x, y, kenar, toplanacakX, toplanacakY)`, `SetRoadOnKey(x, y, kenar, ad)`,
  `ClearRoad`, `RoadAt`, `RoadOpenings`, `HasRoads` (Görev 47). Yol açılması anahtarlarla birleşir; gizem, buz ve katman
  eklenmez. Pencere aracı yok (Görev 59).
- `LevelDraft`: `SetCargoCapacity(1..4)`, `CargoCapacity`, `HasBigTrucks` (Görev 48). Başka mekanikle birleşmez; tepsi
  korunur, zorluk düşer. Pencere aracı yok (Görev 59).
- `LevelDraft`: `SetChallenge(bütçe, taktikler)`, `ClearChallenge`, `Challenge`, `HasChallenge` (Görev 49). Başka
  mekanikle birleşmez; tepsi ve zorluk korunur (oyun değişmez). Pencere aracı yok (Görev 59).
- **CubeHaul ▸ Levels ▸ Play Mystery Sample** / **Play Ice Sample** / **Play Keys Sample** / **Play Multi-Color Sample** / **Play Stacked Sample** / **Play Road Sample** / **Play Big Truck Sample** / **Play Challenge Sample**: örnek bölümü oyun sahnesinde oynatır
  (`EditorTestLevel`).
- **Yayın yok:** `published-levels.json`'a mekanikli içerik ancak onaylı bir içerik planıyla eklenir. Editörün
  **Add to catalog** düğmesi, planın onaylandığı açıkça işaretlenmedikçe mekanikli bölümü reddeder
  ([LEVEL_EDITOR.md](LEVEL_EDITOR.md) §2.4).
- **Boss (Görev 50):** farklı mekanikler aynı bölümde değil, ayrı aşamalarda buluşur ([BOSS.md](BOSS.md)). Aşamada challenge
  desteklenmez.

## 13. Testler

| Test | Nerede | Ne sınar |
|---|---|---|
| `MysteryCubeTests` (20) | EditMode + `dotnet test` | Blokaj ve hedef olmama; iki kuralın bir kez açılması ve sırası; `OpensUp` sızdırmıyor; `CopyAsSeen` açmıyor, `Copy` açıyor; kuralsız tahta klasik; hatalı kurallar reddediliyor; çıkmaz analizi; örnek bölüm geçerli, çözülebilir ve `GameSession`'da kazanılıyor (8 açılış, gerçek renkler); olay bir kez, undo yeniden gizliyor; Wild `Hidden`; ipucu ve Shuffle gizli renge bağlı değil; `CubeField.Hidden`; pop eğrisi ve soru işareti; `LevelDraft` yazımı; üretimde zorluk kurallarla |
| `IceCubeTests` (20 / 25) | EditMode + `dotnet test` | Ortogonal komşu katman alır, çapraz almaz; claim/pending almaz, `OpensUp` claim'lerle; aynı toplama tekrarı etkisiz; blokaj ve hedef olmama; çoklu buz zinciri ve kırılma sırası; `Copy`/`CopyAsSeen`; hatalı buz reddi; klasik tahta ve mystery bölümünde buz yok; örnek bölüm geçerli, kurallarla çözülür, kazanılır, her karede renk kapasitesi korunur, 11 kırılma her katman için bir kez; 1x/3x deterministik; undo/restart katmanları geri getirir, eski kırılma tekrar bildirilmez; Wild `Frozen`; bilinmeyen mekanik `Unsupported`, oyun/çözücü/baker reddeder; bake kurallı doğrulama; validator kodları/yolları; gizem+buz birleşimi engelli; `CubeField.IceOf`; buz bloğu (katmanla kalınlaşır ve buzlanır, hücrede kalır, renkler buz altında ayrılır) ve katman başına beyaz kenarlı bir elmas; `LevelDraft` buz yazımı |
| `KeyLockTests` (24 / 27) | EditMode + `dotnet test` | Claim açmaz, collect açar; bir anahtar bütün kilitlerini sırayla bir kez açar, aynı toplamanın tekrarı hiçbir şey değiştirmez; kapı açılana dek duvar (açık alan, `OpensUp`); sonradan açık alanla birleşen kapı; kilitli küp blokaj + hedef değil + kapasitesi tepside; kendi kilidinin arkasındaki anahtar ve döngü çıkmaz; kapalı kapıdan rota yok, açılma yoldaki rotayı bozmaz; `Copy`/`CopyAsSeen`; hatalı anahtar/kilit reddi; klasik tahta ve öğretici etkilenmez; örnek bölüm geçerli, küp renkleri anahtar renginden uzak, boostersız çözülür ve kazanılır, kapasite korunur; olay claim'de değil collect'te, bir kez; 1x/3x deterministik; undo/restart kilitleri geri getirir, olaylar tekrar bildirilmez; Wild `KeyLocked`, kapı `NoCube`; ipucu kilitleri görür; bake kurallı doğrulama; validator kodları/yolları; birleşim engelli; yazıcı birebir; `CubeField` işaretleri; `KeyLook`; `LevelDraft` yazımı |
| `MultiColorCrateTests` (21) | EditMode + `dotnet test` | Klasik kasa aynı API'yi tek renk olarak yanıtlar ve önceki gibi oynar; `CrateSpec` kotası ve reddedilen kotalar (tek renk, 0/negatif, tekrar eden renk); bir renk bitince sıradakine geçiş, yalnızca taşınan rengin kotası azalır, kotalar bitince slot boşalır; ulaşılamayan renk bekler, diğeri önce gider, yanlış renk asla tüketilmez, bekleyen slot bloklu değil; hiçbir rengi gidemeyen kasa bloklu; iki slot aynı küpü iki kez claim etmez, her kamyon kendi rengini taşır, her kasa tam kotasını; Wild Truck yalnızca küpün renginin kotasından alır (slot önce, sonra tepsi), kotası biten renk kaynak değil; `Copy`/`CopyAsSeen` kotaları ayrı; `TapTier`; örnek bölüm geçerli, kapasite her 20 karede, açgözlü sonuç ve kazanma oranı metadata ile aynı, boostersız kazanılır, her kasa tam kotası, her slot bir kez boşalır; 1x/3x deterministik; undo/restart kotaları geri getirir; örnek bölümde Wild Truck; ipucu ve Shuffle (kotalar kasayla taşınır); öğretici klasik; yazıcı birebir, `DeepCopy`; kota renk toplamına sayılır; mekanik kapalıyken `MECHANIC_NOT_ENABLED`, birleşim yok; üretici ve `LevelDraft.Generate` reddeder, taslak tepsiyi korur; `MultiColorLook` bölme yerleşimi, gri gövde, soluk renk; HUD görünümleri kasayı taşır |
| `StackedCubeTests` (19 / 23) | EditMode + `dotnet test` | Alt küp üst küp toplanana dek hedef değil (claim yetmez), toplanınca hemen ulaşılabilir ama hücre dolu; alt küp arkasındaki küpü ve yolu kapatır (rota açık kolondan, yığından asla); `OpensUp` alt küpü bilir, etrafı açmaz; `Copy`/`CopyAsSeen` ve açılma kaydı; hatalı yığın ve birleşim reddi; klasik tahta ve öğretici etkilenmez; örnek bölüm geçerli, `MechanicCheck` temiz, açgözlü sonuç ve kazanma oranı metadata ile aynı, boostersız kazanılır, kapasite ve iki katmanlı kalan her 30 karede; `CubeUncovered` claim'de değil collect'te, bir kez; 1x/3x deterministik; undo/restart yığınları geri getirir, eski açılmalar tekrar bildirilmez; baker reddeder; validator kodları/yolları, kısa tepsi, birleşim engelli; yazıcı birebir, `DeepCopy`, `UnderColors`; `CubeField` alt küpe geçiş; `StackLook`; önizleme; `LevelDraft.SetUnder` |
| `RoadOpeningTests` (27 / 34) | EditMode + `dotnet test` | Açılmadan önce rota yok; claim yetmez, collect açar (yeni giriş, cep açılır, küpler ulaşılabilir, planlayıcı yeni kenardan girer); bir koşulla iki açılma aynı anda sırayla, iki koşulla ayrı ayrı; küp hücresinde açılma; anahtar koşulu kilitlerden sonra; kapı anahtarına kadar duvar; `Copy`/`CopyAsSeen` deterministik; hatalı açılma ve birleşim reddi; klasik tahta ve `RoadGeometry` birebir; duvar kapı parçalarına kesilir; plan önbelleği ve sürümle invalidation; örnek bölüm geçerli, `MechanicCheck` temiz, açgözlü sonuç ve kazanma oranı metadata ile aynı, boostersız kazanılır, iki açılma bir kez sırayla; olay claim'de değil collect'te; açılmadan önce gönderilen kamyonlar rotasını (nesne + noktalar) korur ve tamamlar, sonrakiler yeni ağda; hiçbir rota duvardan/dolu hücreden geçmez (her 3 karede); 1x/3x deterministik; undo/restart duvarları geri getirir, olay tekrar bildirilmez; ipucu ve çözücü açılmaları görür; validator kodları/yolları (8 durum + `ROAD_NEVER_OPENS`); `keys`+`roads` birleşir, diğerleri birleşmez; yazıcı birebir, `DeepCopy`; `LevelDraft` yazımı; önizleme; `RoadOpeningLook` |
| `BigTruckTests` (22 / 30) | EditMode + `dotnet test` | Kapasite 1 klasik oyunla tick tick aynı (haul yok, kamyon = küp); hatalı kapasite ve çok renkli kasa reddi; kapasite 2 tam yük (rezerv, ikinci tick göndermez, ikinci claim slotu boşaltır, Won); gizli/kapalı küp önceden claim edilmez, kısmi yük ve rezervin iadesi; iki büyük kamyonun claim yarışı (aynı küp iki kez claim edilmez, her küp bir kez); Wild yalnızca serbest birim; `Step` bütün turu toplar, kopya haul'ları taşır; kapasite arttıkça kamyon azalır, küp sayısı aynı; rastgele oyunlarda (2/3/4) her adımda birim = claim edilmemiş küp, `Reserved ≤ Count`, hiçbir küp iki kez; `ContinueTo` yalnızca yüklemede ve bir kez, sonraki bacak tünelsiz, dolu kamyona üçüncü bacak yok, `CargoShown`; her bacak yalnızca açık hücrelerden, taze kamyonun park yerine ve onun eve yoluyla; örnek bölüm geçerli, kanonik, açgözlü/kazanma oranı metadata ile aynı, klasik kamyonla daha uzun, boostersız kazanılır, gönderilen + devam = küp, her kasa bir kez boşalır, Won kamyonlar dönmeden; 1x/3x deterministik; tur ortasında undo ve restart; ipucu, Shuffle planı, Wild Truck; validator kodları/yolları (7 durum), birleşim yok, `CARGO_CAPACITY_UNUSED`; yazıcı, `DeepCopy`, önizleme, `LevelDraft`; `CargoLook` yerleşimi kasaya sığar ve çakışmaz; kasa sayısı = göndereceği kamyon (`TrucksToGo`: 6/2 → 3, 5/2 → 3, kapasite 1'de count), her kalkan kamyon bir düşer, rezerv claim'i değiştirmez; örnek bölümde her karede slot sayısı ve rozet, sayı yalnızca kalkan kamyon kadar düşer, gönderilen kamyon = dokunuşta gösterilen + geri verilen |
| `BigTruckSceneTests` (4) | **PlayMode** | Büyük kamyon: 3 yüksek kenar, 2 pip, gövde `BodyScale` kadar büyük; birinci küp birinci ankraja iner (bir toz, bir pip dolar), ikinci küp kendi ankrajına uçar ve iner; örnek bölümde her küp bir kez kalkar ve iner, Won, kamyon < küp, tünelden çıkış kamyon başına bir; havuzdan klasik bölüme verilen kamyonda büyük kamyon parçası yok; tepsi ve slot kasaları kamyon sayısını ve "×2" rozetini gösterir, klasik bölümde rozet yok ve sayı küp |
| `ChallengeBudgetTests` (13) | EditMode + `dotnet test` | Taktik id'leri coin ürünleriyle aynı; bütçe dolu başlar, yalnızca işe yarayan taktik ödenir (başarısız ya da hata atan ödenmez); listede olmayan taktik kapalı ve hiç çalışmaz, dokunuş taktik değil; 0 bütçe ve taktiksiz bölüm baştan `Exhausted`, aralık dışı reddedilir; tek hak ve çift basış bir kez öder, ikinci +1 Slot oyunun kuralına takılır ve ödenmez; undo hiçbir puanı geri vermez (kendi maliyeti dahil), ikinci undo ödenmez, bütçe yetmeyince geri alınabilir hamle bile geri alınmaz; restart dolu başlar; `Low`/`Exhausted` uyarıları ve metinleri; blok enum metinleri; `Content` altındaki her normal bölümde bütçe yok, bayraksız bölüm de yok; örnek bölüm geçerli, uyarısız, tahta klasik, maliyetler toplamı > bütçe, her biri tek başına sığar, taktiksiz açgözlü çözüm = kasa sayısı dokunuş, kazanma oranı < 1, önizleme, yazıcı birebir; bütçe bitince ve 0 bütçeyle oyun kazanılır; `LevelDraft` challenge yazımı |
| `ChallengeSceneTests` (5) | **PlayMode** | Normal bölümde hap/rozet yok, undo ve +1 Slot önceki gibi; örnek bölümde hap `Tactics 4/4`, rozetler `1T/2T/2T/3T`, Shuffle modsuz görünür, Wild Truck yok (`NotInChallenge`), coin hapı ayrı, başlangıç kartı; reddedilen undo ödenmez, başarılı undo öder ve yardım sayılır, çift basış bir kez, düşük bütçe uyarısı, +1 Slot ret kartı ve slot değişmez, bütçe bitince undo/Shuffle/ipucu kapalı ve metinleri; ipucu çift basışta tek arama, aynı durum için ücretsiz yeniden gösterim; restart dolu; 0 bütçeyle oyun kazanılır ve 3 yıldız |
| `RoadSceneTests` (3) | **PlayMode** | Her açılma kendi kapı nesnesi, açılana dek ayakta; collect sonrası gömülür, `OpenSeconds` sonra gizli, öteki ayakta; Reduced Motion'da hemen; yeni tahta kapıları hemen geri koyar, undo'da açık tahta animasyonsuz; gizmo sürüm değişince yeniden planlar |
| `StackedSceneTests` (4) | **PlayMode** | Yığında iki küp: alt küp zeminde, tam genişlikte yarım yükseklikte taban, kendi renginin gölgesinde (ayrı malzeme), üst küp %80 boyda onun üstünde, yığın iki küp boyu değil; yükleme ankrajı yığının tepesinde; üst küp toplanınca alt küp hücrenin küpü olur (tam boy, bir kez); kamyon üst küpü alır, alt küp kalır; geri yüklenen oturumda alt küpü yükleyen kamyon alt küpü alır; kamera yüksekliği yığınlarla artar, klasik tahtada geri döner |
| `MysterySceneTests` (2) | **PlayMode** | Gizli küpler gri + soru işareti + gri yatak; açılınca gerçek renk, pop, eski boyuta dönüş; Reduced Motion'da pop yok |
| `IceSceneTests` (2) | **PlayMode** | Her buzlu küp saydam bir buz bloğunda (transparent, katmana göre alfa), beyaz buz + katman başına bir elmas, renkler `IceLook`'tan; kırılınca katman azalır, pop, eski boyuta dönüş, bir kez; erimişte buz yok; Reduced Motion'da pop yok |
| `MultiColorSceneTests` (2) | **PlayMode** | Çok renkli kasa tepside gri gövde + renk başına bölme (renk ve kalan sayı), kasa sayısı gizli; klasik kasada bölme yok; slotta sayılar kamyonlarla azalır, biten renk soluklaşır (bloklu slotta 0,6 ile), oyun kazanılır, boş slotta bölme kalmaz |
| `KeySceneTests` (2) | **PlayMode** | Anahtar, asma kilit ve iki kapı çizili; renkler `KeyLook`'tan, mesh'ler rozet + halka/şekil (+ anahtar deliği); kapı koyu taban + anahtar renginde çarpı + asma kilit rozeti, küpten alçak; anahtar toplanınca hepsi kalkar, kilitli küp pop yapar ve eski boyuta döner, bir kez; Reduced Motion'da pop yok |
| Ortak fixture'lar | C# `SharedFixtureTests`, TS `validate.test.ts` | 19 geçerli + 97 geçersiz v2 dosyası (Görev 49: `challenge-minimal`, `challenge-zero-budget`, `challenge-unaffordable` (uyarı) + 12 `challenge-*` geçersiz; Görev 48: `bigtrucks-minimal`, `bigtrucks-capacity-four`, `bigtrucks-unused` (uyarı) + 10 `bigtrucks-*` geçersiz; Görev 47: `roads-minimal`, `roads-with-keys` + 14 `roads-*` geçersiz; Görev 44: `keys-minimal`, `keys-gate` + 14 `keys-*` geçersiz; Görev 45: `multicolor-minimal`, `multicolor-mixed` + 11 `multicolor-*` geçersiz; Görev 46: `stacked-minimal`, `stacked-color-only-under` + 8 `stacked-*` geçersiz), iki dilde aynı kod/yol; JSON Schema v2 uyumu; kanonik yazım |

## 14. Taktik bütçeli challenge (Görev 49)

`"challenge"` bayrağı tahtayı ve motoru değiştirmez (`BoardPlaysIt = true`, `ToBoardRules()` klasik); oyuncunun
opsiyonel taktiklerini (ipucu, undo, Wild Truck, Shuffle, +1 Slot) ayrı bir **taktik bütçesinden** ödetir. Kasaya
dokunmak ücretsizdir: klasik bölümde her kasa tam bir kez dokunulduğu için düz bir dokunuş sınırı ya sınır değildir ya da
bölümü kazanılmaz yapar. Veri: `{ "budget": 0..99, "actions": { "<taktik>": 1..99 } }`; listede olmayan taktik
kapalıdır. Hiçbir mekanikle birleşmez. Bulgu, kurallar, ekran ve örnek: [`CHALLENGE.md`](CHALLENGE.md).
