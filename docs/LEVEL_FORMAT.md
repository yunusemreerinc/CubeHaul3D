# LevelDefinition — Bölüm Formatı (şema v1, mekanikler için v2)

CubeHaul3D bölümlerinin JSON formatı. Aynı dosyayı TypeScript araçları (dışa aktarma, test) ve Unity'deki C# oyunu
okur; ikisi de aynı kurallarla doğrular ve aynı hataları aynı yerlerde bildirir.

| | |
|---|---|
| **Şema sürümü** | `1` (klasik), `2` (opsiyonel mekanikler — §2.6, [`MECHANICS.md`](MECHANICS.md)) |
| **JSON Schema** | [`LevelFormat/level-definition.v1.schema.json`](../LevelFormat/level-definition.v1.schema.json), [`level-definition.v2.schema.json`](../LevelFormat/level-definition.v2.schema.json) (draft 2020-12, yapısal) |
| **Örnekler** | [`LevelFormat/examples/`](../LevelFormat/examples) — tam, statik ve yalnızca üretimli birer bölüm; `mystery-gift` (v2, gizemli küpler), `ice-window` (v2, buzlu küpler), `key-vault` (v2, anahtar ve kilitler), `mixed-cargo` (v2, çok renkli kasalar), `layer-cake` (v2, katmanlı küpler) |
| **Ortak test verisi** | [`LevelFormat/fixtures/`](../LevelFormat/fixtures) — 119 geçersiz + 23 geçerli dosya, beklenen sonuçlarıyla |
| **TypeScript okuyucu** | [`Tools/level-format/src/validate.ts`](../Tools/level-format/src/validate.ts) |
| **C# okuyucu** | [`Assets/_CubeHaul/Levels/Scripts/`](../Assets/_CubeHaul/Levels/Scripts) — `CubeHaul.Levels`, Unity'ye bağımlı değil |

Bu belge [`PORTING_PLAN.md`](PORTING_PLAN.md) §6'daki ilk taslağın yerini alır (karakter satırları ve
`JsonUtility` uyumlu kolonlar yerine: düz `cells` dizisi ve iki boyutlu `columns`).

---

## 1. Tasarım kararları

1. **Unity'den bağımsız.** Format hiçbir Unity türüne (`Color`, `Vector2`, `ScriptableObject`) dayanmaz. C# okuyucu
   `noEngineReferences: true` olan `CubeHaul.Levels` derlemesinde, bağımlılıksız kendi JSON ayrıştırıcısıyla çalışır;
   aynı kaynak Unity dışında `netstandard2.1` + C# 9 ile derlenip test edilir. Unity'nin `JsonUtility`'si iki
   boyutlu dizileri (`columns`) okuyamadığı ve `null`/eksik alan ayrımı yapamadığı için kullanılmaz; Newtonsoft gibi
   bir paket de gerekmez.
2. **Resim düz dizi.** `picture.cells` satır sırasıyla `width * height` tamsayıdır: `-1` boş (EMPTY), `0..n-1`
   palet indeksi. Bu, cube-hunt'taki `Picture.cells` (`Int16Array`) ile bire birdir; dönüşüm gerekmez, renk indeksleri
   korunur. Satır 0 en üst satırdır (rampadan en uzak); hücre `(x, y)` = `cells[y * width + x]`.
3. **Statik tepsi ile üretim ayarları ayrı.**
   - `tray` — oynanacak **kesin** tepsi. Varsa oyun bunu olduğu gibi kullanır, hiçbir şey üretmez.
   - `generation` — tepsiyi üretmenin tarifi (cube-hunt `BuildOptions`: tohum, karıştırma, hedef zorluk…).
   - En az biri zorunludur. İkisi birden varsa `tray` esastır; `generation` onun nasıl üretildiğini belgeler ve
     yeniden üretim/doğrulama içindir.
   - `difficultyMetadata` statik tepsinin ölçülmüş zorluğudur; bu yüzden `tray` olmadan bulunamaz.
4. **Kurallar paylaşılır, mesajlar değil.** Her sorun bir **kod** (`TRAY_TOTAL_MISMATCH` gibi) ve bir **JSON Pointer**
   yolu (`/tray/columns/1/0/color`) taşır. İki dilde kod ve yol aynıdır; insan için yazılmış mesaj farklı olabilir.
5. **Sürümlü ve katı.** Bilinmeyen `schemaVersion` reddedilir; bilinmeyen alanlar (yazım hatalarını yakalamak için)
   hatadır. Araçlara ait serbest veri yalnızca `extensions` nesnesine yazılır.

---

## 2. Alanlar

### 2.1 Kök

| Alan | Tür | Zorunlu | Açıklama |
|---|---|:-:|---|
| `$schema` | string | – | Editör desteği için şema yolu; okuyucular yok sayar |
| `schemaVersion` | tamsayı | ✔ | `1`; mekanik kullanan bölümde `2` |
| `levelId` | string | ✔ | `^[a-z0-9][a-z0-9_-]{0,63}$` — kalıcı kimlik (kayıtlar, analitik) |
| `themeId` | string | ✔ | Aynı desen — görsel tema/ortam seti; v1'de tüm bölümler `"default"` |
| `name` | string | ✔ | Görünen ad, 1–64 karakter, boşluktan ibaret olamaz |
| `picture` | nesne | ✔ | §2.2 |
| `edges` | string | ✔ | `"bottom"` \| `"sides"` \| `"all"` — kamyonların girebildiği kenarlar (B-02) |
| `slotCount` | tamsayı | ✔ | Başlangıç slot sayısı, 1–6 (+1 Slot güçlendirmesi en fazla 6'ya çıkarır) |
| `rules` | nesne | v2'de ✔ | Açılan mekanikler, §2.6 — v1'de bulunamaz (`UNKNOWN_FIELD`) |
| `tray` | nesne | * | Statik tepsi, §2.3 |
| `generation` | nesne | * | Üretim ayarları, §2.4 |
| `difficultyMetadata` | nesne | – | Statik tepsinin zorluğu, §2.5 (yalnızca `tray` varsa) |
| `extensions` | nesne | – | Araçlara ait serbest veri; oyun okumaz |

\* `tray` ve `generation`'dan en az biri. v2'de `tray` zorunludur (üretici henüz mekanik bilmez).

### 2.2 `picture`

| Alan | Tür | Açıklama |
|---|---|---|
| `width`, `height` | tamsayı | 1–64 |
| `palette` | string[] | 1–32 renk, `#rrggbb` (sRGB; büyük/küçük harf serbest, yazıcı küçük harf kullanır). İndeks = renk kimliği |
| `cells` | tamsayı[] | Tam olarak `width * height` eleman; `-1` (EMPTY) ya da `0..palette.length-1` |

### 2.3 `tray` — statik tepsi

| Alan | Tür | Açıklama |
|---|---|---|
| `columns` | `Crate[][]` | 1–10 kolon. `columns[c][0]` kolonun **önündeki** (dokunulabilir) kasa. Kolon boş olabilir ama tepsinin tamamı boş olamaz |
| `Crate.id` | tamsayı | 0–999 999, tepside benzersiz |
| `Crate.color` | tamsayı | Palet indeksi |
| `Crate.count` | tamsayı | 1–9 999 kamyon; her biri bir küp taşır |
| `Crate.colors` | `{ color, count }[]` | Yalnızca v2 ve `"multiColor"` açıkken (Görev 45): `color`/`count` yerine renk başına kota. 2–4 renk, her renk bir kez (`DUPLICATE_CRATE_COLOR`), kota 1–9 999, kasa toplamı ≤ 9 999. Bir kasada `colors` ile `color`/`count` birlikte bulunamaz (`UNKNOWN_FIELD`) |

Her renk için kasa sayılarının (çok renkli kasada o rengin kotasının) toplamı o rengin küp sayısına **eşit**
olmalıdır (I-01, B-26). Çok renkli kasa tek satırda yazılır:
`{ "id": 9, "colors": [{ "color": 2, "count": 6 }, { "color": 1, "count": 5 }] }`.

### 2.4 `generation` — üretim ayarları

| Alan | Tür | Zorunlu | Varsayılan | Açıklama |
|---|---|:-:|---|---|
| `seed` | tamsayı | ✔ | | 0 – 2 147 483 647 (`mulberry32`) |
| `shuffle` | sayı | ✔ | | 0–100; 0 = açılma sırası, büyüdükçe karışık |
| `targetWinRate` | sayı | – | 1 | 0–1, rastgele oyuncu hedef kazanma oranı |
| `columns` | tamsayı | – | 5 | 1–10; `tray` varsa onun kolon sayısına eşit olmalı |
| `bigChance` | sayı | – | 0.15 | 0–1, büyük kasa olasılığı |
| `minBlock`, `maxBlock` | tamsayı | – | resimden türetilir | 1–9 999. Kullanılırsa uyarı: sınırlar her zaman korunmaz (TS_BASELINE F-4) |
| `candidates` | tamsayı | – | 16 | 1–1 000, `buildLevel` aday sayısı |

Slot sayısı ve kenarlar üretimde de kökteki `slotCount` ve `edges`'ten alınır; tekrar yazılmaz.

### 2.5 `difficultyMetadata`

| Alan | Tür | Zorunlu | Açıklama |
|---|---|:-:|---|
| `winRate` | sayı | ✔ | 0–1, statik tepsinin rastgele oyuncu kazanma oranı |
| `label` | string | ✔ | `Easy` \| `Medium` \| `Hard` \| `Expert`; `winRate`'ten türetilenle **aynı** olmalı (≥0.9 / ≥0.65 / ≥0.45 / altı, B-25) |
| `randomGames` | tamsayı | – | Oranın ölçüldüğü oyun sayısı (cube-hunt: 24; mekanikli dokuz bölümde 960 ya da 10.000, [CONTENT_PACK_100.md](CONTENT_PACK_100.md) §4) |
| `greedy` | `{solved, ticks, taps}` | – | Açgözlü çözücü sonucu |

### 2.6 `rules` — opsiyonel mekanikler (yalnızca v2)

| Alan | Tür | Zorunlu | Açıklama |
|---|---|:-:|---|
| `mechanics` | string dizisi | ✔ | Açılan mekanikler (feature flag), 1–16, tekrarsız: `"mystery"`, `"ice"`, `"keys"`, `"multiColor"`, `"stacked"`, `"roads"`, `"bigTrucks"`, `"challenge"`. Bölüm başına **bir** mekanik (`MECHANICS_NOT_COMBINABLE`); tek istisna `"keys"` + `"roads"` (Görev 47) |
| `mystery` | nesne | `"mystery"` açıksa ✔ | `{ "cubes": [ { "cell": N, "reveal": "exposed" \| "neighborCollected" } ] }`, 1–4096 küp |
| `ice` | nesne | `"ice"` açıksa ✔ | `{ "cubes": [ { "cell": N, "layers": 1..3 } ] }`, 1–4096 küp (Görev 43) |
| `keys` | nesne | `"keys"` açıksa ✔ | `{ "cubes": [ { "cell": N, "key": "gold" } ], "locks": [ { "cell": M, "key": "gold" } ] }`, ikisi de zorunlu, 1–4096 girdi. Anahtar adı `^[a-z][a-z0-9-]{0,31}$`. Kilit bir küpteyse kilitli küp, boş hücredeyse kapı (Görev 44) |
| `stacked` | nesne | `"stacked"` açıksa ✔ | `{ "cubes": [ { "cell": N, "color": K } ] }`, 1–4096 küp (Görev 46). Dolu hücrenin **altındaki** küp; `picture.cells[N]` üstteki küptür. Hücre başına bir tane, renk paletten |
| `roads` | nesne | `"roads"` açıksa ✔ | `{ "openings": [ { "cell": N, "side": "left", "collect": M } ] }` ya da `{ …, "key": "gold" }`, 1–4096 açılma (Görev 47). `side` ∈ `top`, `right`, `bottom`, `left`; hücre o kenarda olmalı ve kenar `edges` ile baştan kapalı olmalı. Koşul **tam olarak bir tane**: `collect` (o hücrenin küpü toplanınca) ya da `key` (o anahtar kazanılınca; `keys` açık olmalı) |
| `bigTrucks` | nesne | `"bigTrucks"` açıksa ✔ | `{ "cargoCapacity": 2..4 }` (Görev 48). Bir kamyonun bir turda taşıyabileceği küp sayısı; kasa `count`'u yine küp birimidir (tek küp taşıyan kamyon adedi). Hiçbir mekanikle birleşmez |
| `challenge` | nesne | `"challenge"` açıksa ✔ | `{ "budget": 0..99, "actions": { "<taktik>": 1..99 } }` (Görev 49). Taktikler `hint`, `undo`, `wild-truck`, `shuffle`, `add-slot`; listede olmayan kapalı, `actions` boş olabilir. Tahtayı değiştirmez; hiçbir mekanikle birleşmez ([`CHALLENGE.md`](CHALLENGE.md)) |

`"multiColor"` (Görev 45) `rules` altında bölüm almaz; verisi tepsideki `colors` kasalarıdır (§2.3). Açıkken en az
bir kasa `colors` taşımalı (`MECHANIC_WITHOUT_DATA`, `/rules/mechanics/k`); kapalıyken `colors` taşıyan her kasa
`MECHANIC_NOT_ENABLED` verir (`/tray/columns/c/r/colors`). JSON Schema'da bu bağ kökteki `allOf` koşuludur.

Bir mekaniğin verisi ancak adı `mechanics`'te varsa bulunabilir; açılan her mekaniğin verisi zorunludur. Kanonik yazımda
anahtar sırası `mechanics`, `mystery`, `ice`, `keys` (içinde `cubes`, `locks`), `stacked`, `roads` (içinde
`openings`), `bigTrucks` (tek satırda `{ "cargoCapacity": N }`), `challenge` (tek satırda, `budget` sonra `actions` kanonik taktik sırasıyla); her küp, kilit ve açılma tek satırda, `cell` önce (açılmada `cell`, `side`, sonra `collect` ya da `key`). Kurallar ve oyun davranışı:
[`MECHANICS.md`](MECHANICS.md).

```json
"rules": {
  "mechanics": ["mystery"],
  "mystery": {
    "cubes": [
      { "cell": 9, "reveal": "exposed" },
      { "cell": 17, "reveal": "neighborCollected" }
    ]
  }
}
```

```json
"rules": {
  "mechanics": ["ice"],
  "ice": {
    "cubes": [
      { "cell": 24, "layers": 3 },
      { "cell": 45, "layers": 1 }
    ]
  }
}
```

```json
"rules": {
  "mechanics": ["keys"],
  "keys": {
    "cubes": [
      { "cell": 42, "key": "gold" }
    ],
    "locks": [
      { "cell": 45, "key": "gold" },
      { "cell": 17, "key": "gold" }
    ]
  }
}
```

```json
"rules": {
  "mechanics": ["roads"],
  "roads": {
    "openings": [
      { "cell": 14, "side": "left", "collect": 45 },
      { "cell": 13, "side": "right", "collect": 21 }
    ]
  }
}
```

```json
"rules": {
  "mechanics": ["bigTrucks"],
  "bigTrucks": { "cargoCapacity": 2 }
}
```

```json
"rules": {
  "mechanics": ["challenge"],
  "challenge": { "budget": 4, "actions": { "hint": 1, "undo": 2, "shuffle": 2, "add-slot": 3 } }
}
```

---

## 3. Örnekler

İki dilin de okuduğu, eksiksiz ve geçerli en küçük bölüm ([`ring.static.level.json`](../LevelFormat/examples/ring.static.level.json)):

```json
{
  "$schema": "../level-definition.v1.schema.json",
  "schemaVersion": 1,
  "levelId": "ring",
  "themeId": "default",
  "name": "Ring",
  "picture": {
    "width": 3,
    "height": 3,
    "palette": ["#ff0000", "#0000ff"],
    "cells": [
       0, 0, 0,
       0, 1, 0,
       0, 0, 0
    ]
  },
  "edges": "all",
  "slotCount": 5,
  "tray": {
    "columns": [
      [
        { "id": 0, "color": 0, "count": 8 }
      ],
      [
        { "id": 1, "color": 1, "count": 1 }
      ]
    ]
  }
}
```

Statik tepsi, üretim ayarları ve zorluk bilgisi olan tam bir bölüm: [`strawberry.level.json`](../LevelFormat/examples/strawberry.level.json)
— cube-hunt'ın 1. bölümü, TS üreticisinin gerçek çıktısıyla (29×29, 527 küp, 45 kasa). Sonu:

```json
  "generation": {
    "seed": 11,
    "shuffle": 0.2,
    "targetWinRate": 1,
    "columns": 5,
    "bigChance": 0.15,
    "candidates": 16
  },
  "difficultyMetadata": {
    "winRate": 1,
    "label": "Easy",
    "randomGames": 24,
    "greedy": {"solved": true, "ticks": 114, "taps": 45}
  }
}
```

Yalnızca üretim ayarı olan bölüm: [`heart.generated.level.json`](../LevelFormat/examples/heart.generated.level.json)
(`tray` yok; tepsi tohumdan üretilir).

Çok renkli kasalı bölüm: [`mixed-cargo.level.json`](../LevelFormat/examples/mixed-cargo.level.json) (v2,
`"multiColor"`, 11 kasanın 3'ü çok renkli). Üretici çok renkli kasa yapmadığından `generation` bölümü yoktur; tepsi
elle yazılmıştır.

Katmanlı bölüm: [`layer-cake.level.json`](../LevelFormat/examples/layer-cake.level.json) (v2, `"stacked"`, 6 hücrede
iki küp). Renk kapasitesi alt küpleri de sayar; üretici katman bilmediğinden tepsi elle yazılmıştır.

Dosyaların biçimi kanoniktir: anahtarlar şema sırasında, resim satır satır, her kasa bir satırda. Bu yalnızca
okunabilirlik ve diff içindir; okuyucular boşluk ve sıra bağımsızdır. Yazıcı:
[`Tools/level-format/src/format.ts`](../Tools/level-format/src/format.ts).

---

## 4. Okuma sırası ve iki dilde aynı davranış

`read(text)` → BOM varsa at → JSON ayrıştır → doğrula → hata yoksa model. Okuyucu hiçbir zaman istisna atmaz; her
sorun `errors` ya da `warnings` listesine girer. Model yalnızca hata yoksa döner.

İki dilin aynı sonucu vermesi için sabitlenen ayrıntılar:

| Konu | Kural |
|---|---|
| Sayılar | IEEE double (JavaScript gibi). C#'ta `InvariantCulture` ile ayrıştırılır |
| Tamsayı | Kesirsiz, sonlu sayı: `1`, `1.0`, `5e0` tamsayıdır (`Number.isInteger`) |
| Çok büyük sayı | `1e400` → sonsuz (JS ile aynı; eski Mono'nun `OverflowException`'ı yakalanır) → tamsayı değildir |
| Tekrarlanan anahtar | İlk yerinde kalır, **son** değeri alır (`JSON.parse` gibi). Kaçınılmalı |
| Sözdizimi | Yalnızca RFC 8259: yorum, sondaki virgül, tek tırnak, `NaN`/`Infinity` hata |
| BOM | Baştaki UTF-8 BOM yok sayılır |
| Düzenli ifadeler | C#'ta `\z` (JS'teki `$` ile aynı); `"ring\n"` iki dilde de geçersiz |
| Kültür | Hiçbir yerde `ToLower`/`ToUpper`/kültüre bağlı biçim yok; `"SIDES"` reddedilir, küçültülmez (R-14). tr-TR, de-DE, ar-SA altında test edildi |
| Derinlik | C# ayrıştırıcı 128 seviyeden derini reddeder (yığın taşması yerine hata) |

---

## 5. Doğrulama kuralları

### 5.1 Sıra

Kurallar her iki dilde **bu sırayla** işletilir; bir bölümün yapısı bozuksa ona dayanan anlam kuralları atlanır
(böylece tek bir hata zincirleme sahte hatalar üretmez ve iki dil aynı listeyi verir).

1. **Kök nesne** değilse `WRONG_TYPE ""` → dur.
2. **Sürüm:** `schemaVersion` yoksa `MISSING_FIELD`, tamsayı değilse `WRONG_TYPE`, `1` ya da `2` değilse
   `UNSUPPORTED_SCHEMA_VERSION` → dur (bilinmeyen bir sürümün geri kalanı yorumlanmaz).
3. **Kök alanlar:** bilinmeyen → `UNKNOWN_FIELD`, eksik zorunlu → `MISSING_FIELD`; sonra her alanın türü, deseni ve
   aralığı.
4. **Bölüm yapıları:** `picture`, `tray`, `generation`, `difficultyMetadata` — aynı tür/aralık kontrolleri.
5. **S1 — resim** (yalnızca `picture` yapısal olarak sağlamsa): `CELLS_LENGTH` → `CELL_COLOR` → `EMPTY_PICTURE`;
   ardından uyarılar `UNUSED_PALETTE_COLOR`, `DUPLICATE_PALETTE_COLOR`.
6. **S2 — tepsi** (yalnızca `tray` yapısal olarak sağlamsa): `TRAY_EMPTY` → `DUPLICATE_CRATE_ID` → (çok renkli
   kasada) `DUPLICATE_CRATE_COLOR`, kasa toplamı > 9 999 ise `OUT_OF_RANGE` (`…/colors`) → (palet sağlamsa)
   `CRATE_COLOR` (çok renkli kasada `…/colors/j/color`) → (resim S1'i geçtiyse ve kasa renkleri geçerliyse) renk başına
   `TRAY_TOTAL_MISMATCH`; kotalar kendi renklerine sayılır.
7. **S3** — `tray` ve `generation` sağlamsa: `COLUMN_COUNT_MISMATCH`.
8. **S4** — `difficultyMetadata` var ama `tray` yoksa: `DIFFICULTY_WITHOUT_TRAY`. (Etiket–oran uyuşmazlığı
   `DIFFICULTY_LABEL_MISMATCH` bölüm yapısı kontrolünde verilir.)
9. **S5** — `tray` de `generation` da yoksa: `NO_TRAY_OR_GENERATION ""`.
10. **S6 — mekanikler** (yalnızca v2, `rules` yapısal olarak sağlamsa; ayrıntı [`MECHANICS.md`](MECHANICS.md) §2–9):
    `MECHANICS_NOT_COMBINABLE` (varsa S6 burada durur) → `MECHANIC_WITHOUT_DATA` → `MECHANIC_NOT_ENABLED` →
    `MECHANICS_NEED_TRAY` → (resim S1'i geçtiyse) `MYSTERY_CELL`, `DUPLICATE_MYSTERY_CELL`, `ICE_CELL`,
    `DUPLICATE_ICE_CELL` → (hepsi temizse) kilitlenme analizi: `MYSTERY_NEVER_REVEALED`, uyarı
    `MYSTERY_REVEALED_AT_START`, `ICE_NEVER_MELTS`. Katman sayısı (1–3) yapısaldır: `OUT_OF_RANGE` / `WRONG_TYPE`.
    Anahtarlar (Görev 44): her anahtar küpü için `KEY_CELL` ya da `DUPLICATE_KEY_CELL`, sonra `DUPLICATE_KEY`; her
    kilit için `LOCK_CELL` ya da `DUPLICATE_LOCK_CELL`, sonra `UNKNOWN_KEY`; uyarı `KEY_WITHOUT_LOCK` → (hepsi temizse)
    `KEY_NEVER_COLLECTED`, `LOCK_NEVER_OPENS`. Anahtar adı deseni yapısaldır: `INVALID_VALUE`. Katmanlı küpler
    (Görev 46): her alt küp için `STACKED_CELL` ya da `DUPLICATE_STACKED_CELL`, sonra `STACKED_COLOR`; çıkmaz analizi
    gerekmez. `TRAY_TOTAL_MISMATCH` (S4) alt küpleri de sayar. Yol açılmaları (Görev 47) anahtarlardan **önce**: her
    açılma için `ROAD_CELL` → `DUPLICATE_ROAD` → `ROAD_ALREADY_OPEN` → `ROAD_CONDITION` → `ROAD_COLLECT_CELL` /
    `ROAD_UNKNOWN_KEY`; hepsi temizse (anahtarlarla birlikte) `ROAD_NEVER_OPENS`. `side` enum'u yapısaldır:
    `INVALID_VALUE`. Büyük kamyonlar (Görev 48): `cargoCapacity` yapısaldır (2–4 tamsayı: `OUT_OF_RANGE` /
    `WRONG_TYPE` / `MISSING_FIELD`); `MECHANIC_NOT_ENABLED`'dan sonra (tepsi yapısal sağlamsa) uyarı
    `CARGO_CAPACITY_UNUSED`.

### 5.2 Kodlar

| Kod | Tür | Yol | Ne zaman | Örnek test verisi |
|---|---|---|---|---|
| `JSON_SYNTAX` | hata | `""` | Geçerli JSON değil | `syntax-*.json` (6) |
| `WRONG_TYPE` | hata | değer | Yanlış JSON türü, `null`, tamsayı yerine kesirli/sonsuz sayı | `slot-count-fraction`, `theme-id-null`, `tray-flat-columns` |
| `MISSING_FIELD` | hata | eksik alan | Zorunlu alan yok | `missing-required-fields`, `crate-missing-count` |
| `UNKNOWN_FIELD` | hata | alan | Şemada olmayan alan | `unknown-root-field`, `crate-unknown-field` |
| `UNSUPPORTED_SCHEMA_VERSION` | hata | `/schemaVersion` | Sürüm 1 ya da 2 değil | `schema-version-3`, `schema-version-0` |
| `INVALID_VALUE` | hata | değer | Desen/enum dışı: kimlik, renk, `edges`, `label`, boş ad | `level-id-pattern`, `edges-uppercase`, `palette-bad-color` |
| `OUT_OF_RANGE` | hata | değer/dizi | Sayı ya da dizi uzunluğu sınır dışı | `slot-count-too-big`, `tray-no-columns`, `generation-seed-too-big` |
| `CELLS_LENGTH` | hata | `/picture/cells` | `cells.length ≠ width * height` | `cells-length` |
| `CELL_COLOR` | hata | `/picture/cells/i` | Hücre `-1` değil ve paletin dışında | `cell-color-outside-palette`, `cell-below-empty` |
| `EMPTY_PICTURE` | hata | `/picture/cells` | Hiç küp yok (TS_BASELINE F-2'yi formatta engeller) | `picture-empty` |
| `TRAY_EMPTY` | hata | `/tray/columns` | Tepside hiç kasa yok | `tray-empty` |
| `DUPLICATE_CRATE_ID` | hata | `…/id` | Aynı kasa kimliği ikinci kez | `crate-duplicate-id` |
| `DUPLICATE_CRATE_COLOR` | hata | `…/colors/j/color` | Çok renkli kasada aynı renk iki kez (Görev 45) | `multicolor-duplicate-color` |
| `CRATE_COLOR` | hata | `…/color` | Kasa rengi paletin dışında (çok renkli kasada `…/colors/j/color`) | `crate-color-outside-palette`, `multicolor-crate-color` |
| `TRAY_TOTAL_MISMATCH` | hata | `/picture/palette/k` | `k` renginin kamyon toplamı ≠ küp sayısı (katmanlı bölümde alt küpler dahil) | `tray-total-mismatch`, `tray-color-missing`, `stacked-tray-short` |
| `COLUMN_COUNT_MISMATCH` | hata | `/tray/columns` | Tepsi kolonu ≠ `generation.columns` (varsayılan 5) | `column-count-mismatch` |
| `NO_TRAY_OR_GENERATION` | hata | `""` | İkisi de yok | `no-tray-or-generation` |
| `DIFFICULTY_WITHOUT_TRAY` | hata | `/difficultyMetadata` | Zorluk var, statik tepsi yok | `difficulty-without-tray` |
| `DIFFICULTY_LABEL_MISMATCH` | hata | `/difficultyMetadata/label` | Etiket orandan türetilenle aynı değil | `difficulty-label-mismatch` |
| `UNUSED_PALETTE_COLOR` | uyarı | `/picture/palette/k` | Hiçbir hücrenin kullanmadığı renk | `valid/unused-palette-color` |
| `DUPLICATE_PALETTE_COLOR` | uyarı | `/picture/palette/k` | Aynı renk iki kez (ayırt edilemez kasalar) | `valid/duplicate-palette-color` |
| `BLOCK_SIZE_OVERRIDE` | uyarı | `/generation/minBlock\|maxBlock` | Elle kasa boyutu (F-4) | `valid/block-size-override` |
| `UNKNOWN_MECHANIC` | hata | `/rules/mechanics/k` | Tanınmayan mekanik adı | `mechanic-unknown` |
| `DUPLICATE_MECHANIC` | hata | `/rules/mechanics/k` | Aynı mekanik iki kez | `mechanic-duplicate` |
| `MECHANIC_WITHOUT_DATA` | hata | `/rules/mechanics/k` | Açılan mekaniğin verisi yok | `mechanic-without-data` |
| `MECHANIC_NOT_ENABLED` | hata | `/rules/<ad>` (çok renkli kasada `/tray/columns/c/r/colors`) | Veri var, mekanik açılmamış | `ice-not-enabled`, `multicolor-not-enabled`, `challenge-not-enabled` |
| `MECHANICS_NOT_COMBINABLE` | hata | `/rules/mechanics/k` | Bu mekanik öncekilerden biriyle henüz birleşemez | `mechanics-not-combinable`, `bigtrucks-combined-multicolor`, `bigtrucks-combined-roads`, `challenge-combined-bigtrucks` |
| `MECHANICS_NEED_TRAY` | hata | `/rules` | Mekanikli bölümde statik tepsi yok | `mechanics-without-tray` |
| `MYSTERY_CELL` | hata | `/rules/mystery/cubes/k/cell` | Gizemli küp boş ya da resim dışı hücrede | `mystery-cell-empty`, `mystery-cell-outside` |
| `DUPLICATE_MYSTERY_CELL` | hata | `/rules/mystery/cubes/k/cell` | Aynı hücre iki kez | `mystery-cell-duplicate` |
| `MYSTERY_NEVER_REVEALED` | hata | `/rules/mystery/cubes/k` | Kuralı hiçbir oyunda tetiklenemez (çıkmaz) | `mystery-never-revealed`, `mystery-isolated` |
| `MYSTERY_REVEALED_AT_START` | uyarı | `/rules/mystery/cubes/k` | `exposed` küp baştan açıkta: hiç gizli görünmez | `valid/mystery-revealed-at-start` |
| `ICE_CELL` | hata | `/rules/ice/cubes/k/cell` | Buzlu küp boş ya da resim dışı hücrede | `ice-cell-empty`, `ice-cell-outside` |
| `DUPLICATE_ICE_CELL` | hata | `/rules/ice/cubes/k/cell` | Aynı hücre iki kez | `ice-cell-duplicate` |
| `ICE_NEVER_MELTS` | hata | `/rules/ice/cubes/k` | Hiçbir oyunda tamamen erimez (komşusu katmanından az ya da kilitli) | `ice-too-thick`, `ice-locked-pair` |
| `KEY_CELL` | hata | `/rules/keys/cubes/k/cell` | Anahtar boş ya da resim dışı hücrede | `keys-key-cell-empty` |
| `DUPLICATE_KEY_CELL` | hata | `/rules/keys/cubes/k/cell` | Bir hücrede iki anahtar | `keys-duplicate-key-cell` |
| `DUPLICATE_KEY` | hata | `/rules/keys/cubes/k/key` | Aynı anahtar adı iki küpte | `keys-duplicate-key` |
| `LOCK_CELL` | hata | `/rules/keys/locks/k/cell` | Kilit resim dışında (boş hücre = kapı, geçerli) | `keys-lock-outside` |
| `DUPLICATE_LOCK_CELL` | hata | `/rules/keys/locks/k/cell` | Aynı hücre iki kez kilitli | `keys-lock-cell-duplicate` |
| `UNKNOWN_KEY` | hata | `/rules/keys/locks/k/key` | Hiçbir küpün tutmadığı anahtar | `keys-unknown-key` |
| `KEY_NEVER_COLLECTED` | hata | `/rules/keys/cubes/k` | Anahtar küpü hiçbir oyunda toplanamaz (kendi kilidinin arkasında, döngü, kendi kapılarıyla çevrili) | `keys-behind-own-lock`, `keys-cycle`, `keys-walled-in` |
| `LOCK_NEVER_OPENS` | hata | `/rules/keys/locks/k` | Kilidin anahtarı hiç kazanılmaz | aynı üçü |
| `KEY_WITHOUT_LOCK` | uyarı | `/rules/keys/cubes/k` | Anahtar hiçbir kilidi açmıyor | – |
| `CARGO_CAPACITY_UNUSED` | uyarı | `/rules/bigTrucks/cargoCapacity` | Tepsideki her kasa 1: hiçbir kamyon ikinci küpü alamaz (Görev 48) | `valid/bigtrucks-unused` |
| `CHALLENGE_ACTION_UNAFFORDABLE` | uyarı | `/rules/challenge/actions/<taktik>` | Taktiğin maliyeti bütçeden büyük: hiç kullanılamaz (Görev 49) | `valid/challenge-unaffordable` |
| `STACKED_CELL` | hata | `/rules/stacked/cubes/k/cell` | Alt küp boş ya da resim dışı hücrede (Görev 46) | `stacked-cell-empty`, `stacked-cell-outside` |
| `DUPLICATE_STACKED_CELL` | hata | `/rules/stacked/cubes/k/cell` | Bir hücrenin altında iki küp | `stacked-cell-duplicate` |
| `STACKED_COLOR` | hata | `/rules/stacked/cubes/k/color` | Alt küpün rengi paletin dışında | `stacked-color-outside` |
| `ROAD_CELL` | hata | `/rules/roads/openings/k/cell` | Açılma hücresi resim dışında ya da `side` kenarında değil (Görev 47) | `roads-cell-outside`, `roads-cell-not-on-edge` |
| `DUPLICATE_ROAD` | hata | `/rules/roads/openings/k` | Aynı hücre + kenar iki kez | `roads-duplicate` |
| `ROAD_ALREADY_OPEN` | hata | `/rules/roads/openings/k/side` | O kenar `edges` ile baştan açık | `roads-already-open`, `roads-side-open-edges` |
| `ROAD_CONDITION` | hata | `/rules/roads/openings/k` | Koşul yok ya da iki koşul birden (`collect` ve `key`) | `roads-no-condition`, `roads-two-conditions` |
| `ROAD_COLLECT_CELL` | hata | `/rules/roads/openings/k/collect` | Toplanacak hücre boş ya da resim dışında | `roads-collect-empty` |
| `ROAD_UNKNOWN_KEY` | hata | `/rules/roads/openings/k/key` | Hiçbir küpün tutmadığı anahtar (ya da `keys` kapalı) | `roads-unknown-key` |
| `ROAD_NEVER_OPENS` | hata | `/rules/roads/openings/k` | Koşulu hiçbir oyunda sağlanamaz (anahtarı hiç kazanılmaz, küpü hiç toplanamaz) | `roads-never-opens` |

JSON Schema yapısal kuralların tamamını içerir (`anyOf` ile S5, `dependentRequired` ile S4); alanlar arası kuralları
(uzunluk, renk indeksi, toplamlar, etiket, kolon sayısı) yalnızca doğrulayıcılar uygular. Hangi geçersiz dosyanın
şemaya da takıldığı `fixtures/invalid/expected.json`'daki `schemaRejects` alanında yazılıdır ve test edilir.

---

## 6. Sürümleme

- `schemaVersion` tek bir tamsayıdır. Okuyucu yalnızca bildiği sürümleri (şimdi `1..2`) kabul eder; daha yeni bir
  dosya açık bir `UNSUPPORTED_SCHEMA_VERSION` hatası verir, yarım yorumlanmaz.
- **v2 (Görev 42)** v1'in üzerine yalnızca zorunlu `rules` nesnesini ekler; diğer her alan v1 ile aynıdır. v1 dosyalar
  değişmeden v1 olarak kalır, okunur ve yazılır (yazıcı `rules` yoksa hiçbir şey eklemez; 44 klasik bölümün baytları ve
  hash'leri aynı). Mekanik kullanmayan bir bölüm v2'ye taşınmaz; göç gerekmez. Önceki `schema-version-2` test verisi
  ("desteklenmeyen sürüm") aynı anlamla `schema-version-3` oldu.
- **Sürüm artırmayı gerektiren** değişiklikler: alanın anlamını, türünü, birimini ya da zorunluluğunu değiştirmek;
  alan kaldırmak; yeni zorunlu alan; yeni bir `edges` değeri gibi eski okuyucunun yanlış oynayacağı her şey.
- **Sürüm artırmadan** yapılabilir: yalnızca `extensions` içine veri eklemek. Bilinmeyen alanlar hata olduğundan,
  yeni bir isteğe bağlı alan da sürüm artırır; bu bilinçli bir seçimdir (eski oyun, anlamadığı bir kuralı sessizce
  yok saymasın).
- Yeni sürümde okuyucular `vN → vN+1` göçünü (migration) kod olarak taşır ve eski dosyaları yüklerken uygular;
  depodaki dosyalar araçla toplu güncellenir. Her sürümün kendi şema dosyası olur (`level-definition.vN.schema.json`).

---

## 7. Kullanım

**TypeScript** ([`Tools/level-format`](../Tools/level-format)):

```ts
import { readLevelDefinition } from "./src/validate";
const result = readLevelDefinition(text); // { ok, level?, errors, warnings }
```

```bash
cd Tools/level-format && npm ci && npm run validate -- ../../LevelFormat/examples/*.json
```

**C#** ([`Assets/_CubeHaul/Levels/Scripts`](../Assets/_CubeHaul/Levels/Scripts), namespace `CubeHaul.Levels`) — §9'da ayrıntılı:

```csharp
LevelRepository levels = LevelRepository.LoadDirectory("Assets/_CubeHaul/Levels/Content"); // Unity'de: LevelLibrary.Load()
if (levels.HasErrors) Debug.LogError(string.Join("\n", levels.Errors));                   // dosya adı + kod + yol + neden
LevelDefinition level = levels.Get("strawberry");                                          // her seferinde bağımsız bir kopya
```

```csharp
LevelReadResult result = LevelDefinitionReader.Read(text);   // tek dosya; asla istisna atmaz
if (!result.Ok) Debug.LogError(result.Describe());           // "2 errors:\n  - CELLS_LENGTH at /picture/cells: …"
```

**Testler:**

```bash
cd Tools/level-format && npm test
```

```bash
cd Tools/ts-reference && npm test
```

```bash
cd Tools/dotnet/CubeHaul.Tests && dotnet test
```

| Takım | Test | İçerik |
|---|--:|---|
| `Tools/level-format` | 152 | Ortak test verileri (58 geçersiz, 12 geçerli, 3 örnek), JSON Schema uyumu (Ajv), kanonik yazıcı, etiket eşikleri |
| `Tools/ts-reference › levelFormat` | 15 | Örnekler TS kaynağının çıktısıyla aynı; 10 yerleşik bölüm JSON'a dönüşüp doğrulanıyor ve JSON'dan kurulan bölüm orijinaliyle **aynı oyunu** oynuyor; yalnızca üretimli örnekten tepsi üretilip geçerli statik bölüm oluyor |
| `Tools/dotnet/CubeHaul.Tests` (bölüm formatı kısmı) | 138 | Aynı ortak test verileri ve aynı beklentiler, JSON dilbilgisi, model alanları, kültür bağımsızlığı, geçerli dosyaların gidiş-dönüşü. Kaynak `netstandard2.1` + C# 9 ile ayrıca derlenir |
| `Assets/_CubeHaul/Tests/EditMode` (Unity ve `dotnet`) | 67 | §9: 10 bölümün kayıpsız okunması, iki gerçek bölümün alan alan kontrolü, deep-copy, depo, hata raporları, JS uyumlu yazıcı |

---

## 8. Sınırlar özeti

| Değer | Sınır | Neden |
|---|---|---|
| `width`, `height` | 1–64 | Yerleşik en büyük 46; mobilde okunabilirlik (R-17) |
| `palette` | 1–32 renk | Yerleşik en fazla 7, özel resim 6 |
| `slotCount` | 1–6 | `MAX_SLOTS` (B-30) |
| `tray.columns` | 1–10 | Varsayılan 5 |
| `Crate.count` | 1–9 999 | |
| `Crate.colors` | 2–4 renk, kota 1–9 999, toplam ≤ 9 999 | Görev 45; HUD bölmeleri okunaklı kalsın |
| `Crate.id` | 0–999 999 | |
| `generation.seed` | 0–2 147 483 647 | C# `int` ve JS'te güvenli; `mulberry32` tohumu |
| `name` | 1–64 karakter | |

---

Boss dosyaları (`*.boss.json`, Görev 50) ayrı bir biçimdir: her aşaması buradaki kurallara uyan bütün bir bölümdür.
Alanlar ve kodlar: [`BOSS.md`](BOSS.md) §1.

## 9. C# veri modeli (Görev 06)

TypeScript `src/core/types.ts` → C# (`CubeHaul.Domain`, `CubeHaul.Levels`; TS kodu C#'ta çalıştırılmaz, kurallar
yeniden yazılır):

| TypeScript | C# | Not |
|---|---|---|
| `ColorId` (number) | `int` | Palet indeksi |
| `EMPTY = -1` | `Cells.Empty` (Domain) = `LevelDefinition.Empty` | |
| `OpenEdges` | `OpenEdges { All, Sides, Bottom }` (Domain) | JSON adları `OpenEdgesJson` ile, kültürden bağımsız ve büyük/küçük harfe duyarlı |
| `Picture` | `PictureDefinition` (`Width`, `Height`, `Cells`, `Palette`) | Ad `LevelDefinition.Name`'de |
| `Block` | `BlockDefinition` (`Id`, `Color`, `Count`) | |
| `Level` | `LevelDefinition` (`Picture`, `Tray.Columns`, `SlotCount`, `Edges`, …) | Formatın tüm alanları: `SchemaUri` (`$schema`), `Generation`, `DifficultyMetadata`, `Extensions` |
| `cloneLevel(level)` | `level.DeepCopy()` | TS yalnızca blokları kopyalar; C# resmi de kopyalar |

**Veri kaybı yok.** JSON'da olan her şey modelde durur: isteğe bağlı üretim alanları yazılmadıysa `null` kalır
(varsayılan değer uydurulmaz, kullanılacak değer `EffectiveColumns` gibi özelliklerden okunur), `$schema` ve
`extensions` olduğu gibi saklanır, palet renkleri yazıldığı gibi kalır. `LevelDefinitionWriter.ToJson` TS yazıcısının
kanonik metnini bayt bayt üretir; cube-hunt'ın 10 bölüm dosyası okunup geri yazılınca aynı dosya çıkar. Ayrıca tepsilerin özeti TS
üreticisinin `build.json`'a kaydettiğiyle aynıdır. `JsonWriter` sayıları ve metinleri JavaScript'in `JSON.stringify`'ı
gibi yazar; bunun için her .NET çalışma zamanında (Mono ve IL2CPP dahil) doğru çalışan bir yöntem kullanılır.

**Yanlış değişikliğe karşı koruma.** Modeller TS nesneleri gibi düz ve değiştirilebilir veridir; çünkü oyun (kamyon
harcarken) ve editör araçları kendi kopyalarını değiştirir. Koruma kopyalamayla sağlanır:

- `DeepCopy()` her düzeyde vardır (`LevelDefinition`, `PictureDefinition`, `TrayDefinition`, `BlockDefinition`,
  `GenerationSettings`, `DifficultyMetadata`). Kopya ile asıl hiçbir değiştirilebilir parçayı paylaşmaz. `JsonValue`
  (`Extensions`) değiştirilemez olduğundan paylaşılması güvenlidir.
- `PictureDefinition` ve `TrayDefinition` kurucuları kendilerine verilen dizileri kopyalar.
- `LevelRepository` yüklediği bölümleri dışarı vermez; `Get`, `GetAt` ve `TryGet` her çağrıda yeni bir `DeepCopy`
  döndürür. Bir çağıranın yaptığı değişiklik depoya da, başka bir çağıranın kopyasına da ulaşmaz.
- `ContentEquals` iki bölümün aynı veriyi taşıyıp taşımadığını söyler.

**Doğrulama.** JSON'dan okunan her bölüm §5'teki kurallardan geçer. Kodla kurulan ya da değiştirilen bir bölüm
`LevelValidator.Validate(level)` ile aynı kurallarla denetlenir: model önce JSON ağacına yazılır, sonra o ağaç
denetlenir. Eksik parçalar (`null` dizi, tanımsız enum) istisna yerine yollu birer hata olur.

**Depo.** `LevelRepository.Load(IEnumerable<LevelSource>)` (Unity'de `Presentation/LevelLibrary` bunu `TextAsset`'lerle
çağırır) ya da `LoadDirectory(klasör)`. Hatalı dosyalar dışarıda bırakılır ve `Errors`'ta dosya adıyla listelenir; aynı
`levelId` ikinci kez gelirse `DUPLICATE_LEVEL_ID` verilir. `ThrowIfErrors()` hepsini tek bir okunur `LevelLoadException`
mesajında toplar.

**Hata mesajları.** `LevelReadResult.Describe()` ve `LevelLoadError.ToString()`, kod, JSON Pointer yolu ve neden
içeren satırlar üretir:

```text
broken.json:
  - JSON_SYNTAX at (root): expected a string key at line 1, column 23
level-03.json:
  - UNSUPPORTED_SCHEMA_VERSION at /schemaVersion: schema version 3 is not supported (this reader knows 1..2)
  - CELLS_LENGTH at /picture/cells: has 8 cells, expected width * height = 9
```
