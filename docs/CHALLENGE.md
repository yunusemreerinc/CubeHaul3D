# Taktik bütçeli özel bölümler (Görev 49)

Bir **challenge** bölümü, oyuncuya opsiyonel planlama taktikleri için sınırlı bir **taktik bütçesi** verir. Kasaya
dokunmak her zaman ücretsizdir; bütçe yalnızca bölümün izin verdiği taktikleri (ipucu, undo, Wild Truck, Shuffle,
+1 Slot) öder. Bütçe coin değildir; ayrı bir challenge kuralıdır.

| | |
|---|---|
| **Şema** | `schemaVersion: 2`, `rules.mechanics: ["challenge"]` + `rules.challenge` ([`LEVEL_FORMAT.md`](LEVEL_FORMAT.md) §2.6) |
| **Örnek** | [`tactic-budget.level.json`](../LevelFormat/examples/tactic-budget.level.json): 29×29 klasik resim, 66 kasa, 5 slot, bütçe 4 (ipucu 1, undo 2, Shuffle 2, +1 Slot 3; Wild Truck yok). Yayında değil. **CubeHaul ▸ Levels ▸ Play Challenge Sample** |
| **Kod** | `ChallengeRules`, `ChallengeActions` (Levels); `ChallengeBudget`, `ChallengeTexts` (Gameplay); `GameSessionDriver` kapıları; `ChallengeView` (UI) |
| **Testler** | `ChallengeBudgetTests` (EditMode, 13), `ChallengeSceneTests` (PlayMode, 5), ortak fixture'lar (3 geçerli + 12 geçersiz) |

## 1. Bulgu: düz bir dokunuş sınırı neden zorluk değil

Klasik bir bölümde **her kasa tam bir kez dokunulur**. Kasa tepsiden slota bir dokunuşla gider; geri dönmez, bölünmez,
atlanmaz; bölüm ancak bütün küpler toplanınca, yani bütün kasalar slottan geçince kazanılır. Dolayısıyla kazanılan her
oyunda:

```
dokunuş sayısı = kasa sayısı   (sabit; sırası değişir, adedi değişmez)
```

Örnek bölümde açgözlü çözücü 66 kasayı 66 dokunuşla çözer (`GreedySolver`: `taps = 66`); başka bir sıra da 66 dokunuştur.
Bir "N hamlede bitir" sınırı bu yüzden ya **sınır değildir** (N ≥ kasa sayısı: her kazanç sığar) ya da **bölüm
kazanılamaz** (N < kasa sayısı). Arada hiçbir oyuncu kararı yoktur. Undo bile bunu değiştirmez: geri alınan dokunuş
tekrar yapılmak zorundadır.

Zorluğu gerçekten bölen şey **sıra** ve **kurtarma araçlarıdır**: hangi kasa ne zaman, sıkışınca ne harcanacak. Bu
görev bu yüzden dokunuşları değil, **opsiyonel taktikleri** sınırlar: hepsine yetmeyen bir bütçe, oyuncuyu "+1 Slot'u
mu saklasam, iki undo mu alsam?" seçimine zorlar.

> Gerçekten sınırlı hamleli bir varyant (kasa bölme, iki kasayı yer değiştirme gibi **seçilebilir** hamlelerle) ayrı
> bir gelecek görevdir (§8). Bu görevde eklenmedi.

## 2. Bölüm verisi

```json
"rules": {
  "mechanics": ["challenge"],
  "challenge": { "budget": 4, "actions": { "hint": 1, "undo": 2, "shuffle": 2, "add-slot": 3 } }
}
```

| Alan | Tür | Açıklama |
|---|---|---|
| `budget` | tam sayı 0–99 | Bölüm başında taktik puanı. 0: hiçbir taktik yok, yalnızca dokunuş |
| `actions` | nesne (zorunlu, boş olabilir) | İzin verilen taktik → maliyet (tam sayı 1–99). Listede olmayan taktik **kapalıdır** |

Taktik adları coin ürünleriyle aynıdır (`EconomyProducts`): `hint`, `undo`, `wild-truck`, `shuffle`, `add-slot`.
Kanonik sırada yazılır; `challenge` tek satırdadır.

- Tahta ve motor değişmez (`BoardPlaysIt = true`, `ToBoardRules()` klasik): çözücüler, ipucu, üretici bölümü klasik
  oynar.
- Hiçbir mekanikle birleşmez (`MECHANICS_NOT_COMBINABLE`).
- Validator (C# + TS, aynı kod/yol): `MISSING_FIELD`, `WRONG_TYPE`, `OUT_OF_RANGE`, `UNKNOWN_FIELD` (bilinmeyen taktik
  dahil, ör. `tap`), bayraksız bölüm `MECHANIC_NOT_ENABLED`, bölümsüz bayrak `MECHANIC_WITHOUT_DATA`. Uyarı
  `CHALLENGE_ACTION_UNAFFORDABLE` (`/rules/challenge/actions/<taktik>`): taktiğin maliyeti bütçeden büyük, hiç
  kullanılamaz.

## 3. Kurallar (oyun)

| Kural | Davranış |
|---|---|
| **Dokunuş** | Her zaman ücretsiz ve sınırsız. Bütçe hiçbir dokunuşu engellemez |
| **İzin** | Listede olmayan taktik kapalı. Wild Truck / Shuffle düğmesi challenge'da **yalnızca bölüm izin verirse** görünür (mod kapalı olsa da); izin yoksa mod açık olsa da görünmez. İpucu, undo, +1 Slot düğmeleri yerinde kalır, izin yoksa gri ve rozetinde `OFF` |
| **Ödeme anı** | Önce izin + bütçe kontrolü (`BlockerFor`), sonra eylem; puan **yalnızca eylem işe yaradıktan sonra** düşer (`Spend`). Reddedilen, başarısız ya da iptal edilen eylem (geri alınacak hamle yok, Shuffle yeni sıra bulamadı, +1 Slot zaten kullanıldı, ipucu kasa göstermedi) puan harcamaz |
| **Çift tık** | İkinci basış ya oyunun kendi kuralına takılır (ikinci undo: `AlreadyUndone`/`NothingToUndo`; ikinci +1 Slot: kullanıldı) ya da bütçeye; iki kez ödenmez. Challenge'da ipucu, aynı oyun durumu için ödenmiş ipucunu **ücretsiz** yeniden gösterir; arama sürerken yeni basış yeni arama başlatmaz |
| **Undo** | Bütçe oturumun dışında (`GameSessionDriver`) tutulur; undo oturumu geri yükler ama **hiç puan geri vermez**, kendi maliyeti dahil |
| **Başlangıç / restart** | Her `Begin` (ilk açılış, restart, retry, menüye çıkış) bütçeyi dolu başlatır: yeni bir `ChallengeBudget` |
| **Bütçe bitince** | Yalnızca ücretli taktikler kapanır. Oyun normal stuck/won kurallarıyla sürer; örnek bölüm 0 bütçeyle de kazanılır |
| **Yıldız** | Değişmez: her taktik önceki gibi yardım sayılır (`LevelRunTally`); yardımsız kazanç 3 yıldız |
| **Coin** | Ayrıdır: ekonomi açıksa taktik coin fiyatını **da** öder (ikisi ayrı kontrol edilir, önce bütçe). Ekonomi kapalıysa coin yok. Kazanç ödülü normal yıldız ödülüdür |

Engel sırası: `NotPlaying`/`Locked` gibi genel engeller → izin yok (`NotInChallenge`) → oyunun kendi engeli →
politika limiti (`NoneLeft`) → bütçe (`NoBudget`) → coin (`NoCoins`). Yeni değerler `UndoBlock`, `WildBlock`,
`ShuffleBlock` enum'larının **sonuna** eklendi; her biri metin anahtarıyla (`*.block.not_in_challenge`,
`*.block.no_budget`). İpucu ve +1 Slot için `GameSessionDriver.ChallengeRefused(taktik, ChallengeBlock)` olayı.

## 4. Uyarılar

`ChallengeBudget.State`:

| Durum | Ne zaman | Ekran |
|---|---|---|
| `Plenty` | Hiçbir izinli taktik henüz sığmaz hâle gelmedi | Harcama kartı (bilgi) |
| `Low` | Bir şey harcandı ve izinli bir taktik artık sığmıyor, ama biri hâlâ sığıyor | Turuncu kart: "Tactic points running low: 2 left. +1 Slot no longer fits." |
| `Exhausted` | Hiçbir izinli taktik sığmıyor (0 bütçe ya da taktiksiz bölüm baştan) | Turuncu kart: "Tactic points used up: keep going, tapping crates stays free." |

Uyarı yalnızca durumu **kötüleştiren** harcamada çıkar (`ChallengeSpend.Worsened`); her harcama bir `ChallengeSpent`
olayıdır, reddedilen eylem olay üretmez.

## 5. Ekran (`ChallengeView`)

- Üst çubuğun altında **sağda** turkuaz hap: `Tactics 3/4` (coin hapı solda kalır).
- Her taktik düğmesinin **sol üst** köşesinde turkuaz maliyet rozeti `2T`; bütçe yetmiyorsa kırmızı, izin yoksa gri
  `OFF`. Coin fiyatı **sağ üstteki** altın rozette kalır: iki maliyet yan yana ve ayrı okunur.
- Oyun başlayınca (başlangıç ekranının altında değil) bir kez bilgi kartı: "Challenge: 4 tactic points for Hint 1,
  Undo 2, Shuffle 2, +1 Slot 3. Tapping crates is free."
- Harcama kartı ("Undo: -2 tactic points, 2 left."), uyarı ve ret kartı ("+1 Slot costs 3 tactic points; 2 left.").
  Undo / Wild / Shuffle kendi kartlarında aynı bütçe metnini gösterir; ipucu kendi kartında.
- Normal bölümde hiçbiri görünmez.

## 6. Örnek bölüm: `tactic-budget`

Zorluk kademelerindeki klasik `strawberry-hard` bölümünün tepsisi (29×29, 9 renk, 5 slot, yalnızca alt kenar açık, 66 kasa) ve challenge
kuralı. Klasik içerik değişmedi; örnek ayrı bir dosyadır.

- Açgözlü çözücü **hiç taktik kullanmadan** çözer (216 tick, 66 dokunuş = kasa sayısı). Bütçe bitse de bölüm
  kazanılabilir.
- Rastgele dokunuşlarla kazanma oranı 0,33 (Expert): dikkatsiz oyun sıkışır, taktikler gerçekten işe yarar.
- Maliyetler toplamı 8 > bütçe 4; her biri tek başına sığar. Seçenekler: +1 Slot + ipucu; iki undo; undo + Shuffle;
  dört ipucu… Wild Truck bu bölümde yok.

## 7. Normal bölümler etkilenmez

`ChallengeBudget.For(level)` `rules.challenge` yoksa (ya da bayrak kapalıysa) `null` döner; sürücüdeki her kapı
`challenge == null` iken önceki davranışı verir: Wild/Shuffle modlarına bağlı, ipucu/undo/+1 Slot önceki gibi. 44 klasik
bölüm, `published-levels.json`, levelId'ler, kayıtlar ve golden/parity fixture'ları değişmedi (`ChallengeBudgetTests`
`Content` altındaki her bölümü kontrol eder).

## 8. Gelecek görev önerisi: gerçek sınırlı hamle

Taktik bütçesi kurtarma araçlarını sınırlar; hamle sayısını değil. Gerçek bir "N hamle" modu ancak dokunuş dışında
**seçilebilir** hamlelerle anlamlı olur, örneğin: kasayı ikiye bölmek (daha çok kamyon, daha çok slot süresi), tepside iki
kasanın yerini değiştirmek, bir kasayı kolonun sonuna atmak. O zaman bölümün en iyi çözümü değişken sayıda hamle alır
ve bir sınır gerçekten ayırt eder. Bunun için motor kuralı, çözücü (en az hamle araması), validator ve UI gerekir;
ayrı bir görev olarak tasarlanmalıdır. Bu görevde **eklenmedi**.
