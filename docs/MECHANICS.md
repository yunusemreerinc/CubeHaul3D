# Opsiyonel mekanikler ve gizemli küpler (Görev 42)

Klasik oyun cube-hunt'ın kurallarıyla oynanır ve değişmez. Yeni mekanikler bölüm bölüm, **açık bir bayrakla** ve şema
v2 ile gelir. Bu belge altyapıyı ve ilk mekaniği, **gizemli küpü** anlatır. Görev 43–50'deki mekanikler aynı altyapıya
eklenecek.

| | |
|---|---|
| **Şema** | `schemaVersion: 2` + zorunlu `rules` ([`LEVEL_FORMAT.md`](LEVEL_FORMAT.md) §2.6), [`level-definition.v2.schema.json`](../LevelFormat/level-definition.v2.schema.json) |
| **Örnek bölüm** | [`LevelFormat/examples/mystery-gift.level.json`](../LevelFormat/examples/mystery-gift.level.json) — 7×7, 8 gizemli küp, yayında değil |
| **Testler** | `MysteryCubeTests` (EditMode, 20), `MysterySceneTests` (PlayMode, 2), ortak fixture'lar (C# + TS) |

---

## 1. Altyapı

| Katman | Tür | Görev |
|---|---|---|
| Domain | `BoardRules`, `MysteryCube`, `MysteryReveal` | Tahtanın cube-hunt dışındaki kuralları. `BoardRules.Classic` = hiçbiri; böyle bir tahta önceki gibi oynar |
| Levels | `MechanicDefinition`, `Mechanics` | Bilinen mekaniklerin kaydı: ad, hangi şema sürümünden beri, kısa açıklama. Şimdilik yalnızca `mystery` |
| Levels | `LevelRules`, `MysteryRules`, `MysteryCubeDefinition` | Dosyadaki `rules`. `ToBoardRules()` yalnızca `mechanics`'te açılmış mekanikleri tahtaya taşır |
| Levels | `LevelValidator` / `validate.ts` | Yapı + S6 kuralları; iki dilde aynı kod ve yol |
| Levels | `MysteryCheck` / `analyzeMystery` | Çıkmaz analizi (§3) |

**Kurallar:**

- Bir mekanik ancak `rules.mechanics`'te adı varsa çalışır; açılan her mekaniğin verisi zorunludur, açılmamış mekaniğin
  verisi hatadır. Bilinmeyen ad (`UNKNOWN_MECHANIC`) okunmaz: eski bir oyun anlamadığı bir kuralı sessizce yok saymasın.
- Desteklenmeyen birleşimler açıkça engellenir. Şimdilik:
  - mekanikli bölümde `tray` zorunlu (`MECHANICS_NEED_TRAY`), çünkü üretici mekanik bilmiyor;
  - v1 dosyada `rules` olamaz (`UNKNOWN_FIELD`), v2 dosyada `rules` eksik olamaz (`MISSING_FIELD`).
- v1 dosyalar v1 kalır. Yazıcı `rules` yoksa hiçbir şey eklemez; 44 klasik bölümün baytları, `published-levels.json`,
  `levelId`'ler, kayıtlar ve golden/parity fixture'ları değişmedi.

## 2. Gizemli küp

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

## 3. Çıkmaz analizi (validator)

Kendiliğinden açılma kuralı çıkmaz üretmemeli. Doğrulayıcı tahtayı **tepsiden bağımsız** bir sabit noktaya kadar oynar:
her renk için ulaşılabilir küpleri toplar, açılanları ekler, yeni bir şey olmayana kadar sürer. Sonunda hâlâ gizli olan
her küp için `MYSTERY_NEVER_REVEALED` (`/rules/mystery/cubes/k`) verir; bu küpler hiçbir oyunda açılmaz, tahta
bitirilemez. Baştan açılan `exposed` küp için uyarı `MYSTERY_REVEALED_AT_START`.

C#'ta `MysteryCheck` gerçek `Board` sınıfını oynatır; TS'te `analyzeMystery` aynı kuralı bağımsız yazar. İki dil ortak
fixture'larda aynı sonucu verir (`mystery-never-revealed`, `mystery-isolated`, `mystery-revealed-at-start`).

Tepsiye bağlı çözülebilirlik ayrıca ölçülür: `GreedySolver.Solve(level)` ve `RandomPlayer.WinRate(level)` bölümün
kurallarıyla oynar. Örnek bölüm: açgözlü çözücü 13 tick / 9 dokunuşta bitiriyor, rastgele kazanma oranı 1.

## 4. İpucu ile editör doğrulaması ayrı

| | Renkleri biliyor mu? | Kullanan |
|---|:-:|---|
| Oyuncu ipucu (`HintSearch`), Shuffle (`TrayShuffle`) | **Hayır** — `GameEngine.CopyAsSeen()` üzerinde arar | Oyuncu |
| Editör/validator çözüm doğrulaması (`MysteryCheck`, `GreedySolver`, `RandomPlayer`, `LevelDraft.Problems`) | Evet | Bölüm tasarımcısı, araçlar |

Testte iki bölüm yalnızca iki gizli küpün renkleri yer değiştirerek ayrılır. İkisi de gizli kaldıkça her ipucu ve
Shuffle planı birebir aynıdır.

## 5. Yazım ve yayın

- `LevelDraft`: `SetMystery`, `MysteryAt`, `MysteryCubes` ([`LEVEL_EDITOR.md`](LEVEL_EDITOR.md)). Pencere araçları
  Görev 59'da.
- **CubeHaul ▸ Levels ▸ Play Mystery Sample**: örnek bölümü oyun sahnesinde oynatır (`EditorTestLevel`).
- **Yayın yok:** `published-levels.json`'a mekanikli içerik ancak onaylı bir içerik planıyla eklenir. Editörün
  **Add to catalog** düğmesi gizemli küplü bölümü reddeder.

## 6. Testler

| Test | Nerede | Ne sınar |
|---|---|---|
| `MysteryCubeTests` (20) | EditMode + `dotnet test` | Blokaj ve hedef olmama; iki kuralın bir kez açılması ve sırası; `OpensUp` sızdırmıyor; `CopyAsSeen` açmıyor, `Copy` açıyor; kuralsız tahta klasik; hatalı kurallar reddediliyor; çıkmaz analizi; örnek bölüm geçerli, çözülebilir ve `GameSession`'da kazanılıyor (8 açılış, gerçek renkler); olay bir kez, undo yeniden gizliyor; Wild `Hidden`; ipucu ve Shuffle gizli renge bağlı değil; `CubeField.Hidden`; pop eğrisi ve soru işareti; `LevelDraft` yazımı; üretimde zorluk kurallarla |
| `MysterySceneTests` (2) | **PlayMode** | Gizli küpler gri + soru işareti + gri yatak; açılınca gerçek renk, pop, eski boyuta dönüş; Reduced Motion'da pop yok |
| Ortak fixture'lar | C# `SharedFixtureTests`, TS `validate.test.ts` | 3 geçerli + 16 geçersiz v2 dosyası, iki dilde aynı kod/yol; JSON Schema v2 uyumu; kanonik yazım |
