# Coin ekonomisi (Görev 37)

Tamamen çevrimdışı, sanal coin ekonomisi. **Reklam, ödeme, uygulama içi satın alma, mağaza SDK'sı ya da gerçek para
yok.** Coin'ler yalnızca oyun içinde kazanılıyor (bölüm yıldızları) ve yalnızca güçlendiricilere harcanıyor.

Ekonomi bir **özellik bayrağıyla** açılıyor ve **varsayılan olarak kapalı**. Kapalıyken (klasik oyun, cube-hunt
paritesi) hiçbir şey değişmiyor: her şey ücretsiz, +1 Slot Görev 17'deki gibi bedava, cüzdana dokunulmuyor, ekranda
coin görünmüyor. 44 klasik bölüm, golden/parity fixture'ları ve Görev 32–35 sözleşmeleri aynen korunuyor.

## 1. Parçalar

| Dosya | Görev |
|---|---|
| `Gameplay/Economy/EconomyConfig.cs` | `EconomyProducts` (ürün kimlikleri), `EconomyConfig` (fiyatlar ve ödüller, doğrulama, `economy.json` okuma). Motor bağımsız |
| `Gameplay/Economy/economy.json` | Taslak denge değerleri (aşağıda). Sahne kurucusu sürücüye bağlıyor |
| `Gameplay/Economy/Wallet.cs` | `Wallet` (bakiye, işlem sayacı, başlangıç coin'i verildi mi, ödenmiş yıldızlar), `CoinTransaction`, `WalletRefusal`. Motor bağımsız |
| `Gameplay/Economy/EconomyService.cs` | `EconomyService` (açılış, ödül, uzlaştırma, satın alma), `CoinPurchase` (Begin → Commit/Cancel), `LevelReward`. Motor bağımsız |
| `Gameplay/Economy/EconomyTexts.cs` | Bakiye, fiyat, "yetersiz coin" ve ödül metinleri |
| `Gameplay/Progress/PlayerProgress.cs`, `ProgressCodec.cs` | Kayıt şeması 4: `wallet` bloğu, sağlama toplamı, şema 1–3 göçü |
| `Presentation/Session/GameSessionDriver.cs` | `EconomyEnabled` bayrağı, `EconomyConfigAsset`, `Economy`, `Coins`, `PriceOf`, `CanAfford`, `CanAffordAddSlot`, `PayForHint`, `NoCoinsText`, `LastReward`, `RewardPaid` ve `PurchaseRefused` olayları; booster tahsilatı |
| `Gameplay/Undo`, `Gameplay/Wild`, `Gameplay/Shuffle`, `Gameplay/Hints` | Yeni engel nedeni `NoCoins` (enum'ların sonuna eklendi) ve metinleri |
| `UI/Economy/EconomyView.cs` | Üst çubuğun altında bakiye, booster düğmelerinde fiyat rozeti (yetmiyorsa kırmızı), "+45 coins" notu, +1 Slot için "neden olmadı" kartı. Ekonomi kapalıyken hiçbiri görünmüyor |
| `UI/Hints/HintController.cs`, `UI/Undo`, `UI/Wild`, `UI/Shuffle`, `UI/SessionControls.cs` | Ücret ve "yetersiz coin" nedeni |

## 2. Taslak denge değerleri

**Bu değerler taslaktır**: oynanış testleriyle ayarlanacak. Kodda değil, `economy.json`'da duruyorlar;
`EconomyConfig.Default` aynı değerleri tutuyor ve bir test ikisinin aynı olduğunu doğruluyor.

| Ürün (`productId`) | Fiyat |
|---|---|
| Hint (`hint`) | 10 |
| Undo (`undo`) | 5 |
| Wild Truck (`wild-truck`) | 30 |
| Shuffle (`shuffle`) | 20 |
| +1 Slot (`add-slot`) | 25 |

| Ödül | Coin |
|---|---|
| Başlangıç (ekonomi oyuncu için ilk açıldığında, bir kez) | 100 |
| Bir bölümün ilk kazanılması (1. yıldız) | 20 |
| Bir bölümün ilk kez 2 yıldıza ulaşması | 10 |
| Bir bölümün ilk kez 3 yıldıza ulaşması | 15 |

Bir bölüm en fazla 45 coin veriyor (`MaxCoinsPerLevel`). Yardımsız ilk kazanma 45, tek yardımla 30, daha fazla
yardımla 20 coin ediyor.

### Config kuralları

```json
{
  "format": "cubehaul.economy", "schemaVersion": 1,
  "prices": { "hint": 10, "undo": 5, "wild-truck": 30, "shuffle": 20, "add-slot": 25 },
  "rewards": { "starting": 100, "firstWin": 20, "secondStar": 10, "thirdStar": 15, "daily": 30, "calendar": [10, 15, 20, 25, 30, 35, 50] }
}
```

- Her ürünün fiyatı olmalı.
- Şunlar reddediliyor: bilinmeyen ürün, bilinmeyen ödül, eksik alan, negatif, kesirli ya da 1.000.000'dan büyük değer,
  yanlış `format` ya da `schemaVersion`.
- Sorunlu bir config kullanılmıyor: sürücü Console'a uyarı yazıp varsayılanlara dönüyor.
- `PriceOf` bilinmeyen ürün kimliğini istisnayla reddediyor; `EconomyService.Begin` onu `UnknownProduct` ile reddediyor.

## 3. Ödüller

Ödüller veriye dayalı ve **kilometre taşı** usulü:

- Cüzdan her bölüm için ödemesi yapılmış en yüksek yıldızı tutuyor (`rewardedStars`, levelId → 0..3).
- Bir kazanmadan sonra `EconomyService.Reward(levelId, resultId)`, ödenmiş yıldızlarla bölümün en iyi yıldızı arasındaki
  kilometre taşlarını tek işlemde ödüyor ve ödenmiş yıldızı ilerletiyor.
- Ödül, ilerlemedeki en iyi yıldızdan hesaplanıyor; olaydan gelen sayıya güvenilmiyor.

Bunun sonuçları:

| Durum | Sonuç |
|---|---|
| Aynı kazanma iki kez bildirildi (çift callback) | İkincisi 0 öder |
| Aynı bölüm aynı ya da daha az yıldızla yeniden oynandı | 0 coin. Tekrar oynanış sınırsız coin üretmiyor |
| Aynı bölüm daha çok yıldızla yeniden oynandı | Yalnızca yeni kilometre taşları ödeniyor (ör. 1 → 3: 10 + 15) |
| `Reconcile()` ya da yeniden başlatma | Borç yoksa 0 öder |
| Bakiye int sınırına dayandı (taşma) | Ödül reddediliyor, yıldızlar borç olarak kalıyor; yer açılınca `Reconcile` bir kez ödüyor |

Ödül işleminin kimliği `tx-000002-grant-<levelId>`; işlemin `Source`'u kazanmanın `ResultId`'si
(`result-000001-<levelId>`, Görev 36).

### Açılış ve eski kayıtlar

- `Open()` ekonomi oyuncu için ilk kez açıldığında **bir kez** çalışıyor: 100 başlangıç coin'i veriyor ve o ana kadar
  kazanılmış her bölümü en iyi yıldızıyla **ödenmiş sayıyor**.
- Böylece eski kayıtlar (şema 1–3) ve ekonomi açılmadan önceki klasik oyun **geriye dönük coin üretmiyor**.
- Daha sonra o bölümlerde ulaşılan **yeni** yıldızlar normal ödeniyor. Yıldız ölçülmeden önce kazanılmış (legacy, 1
  yıldız) bir bölümün 3 yıldızla kazanılması 10 + 15 ödüyor.
- Açıldıktan sonra ekonomi kapalıyken kazanılan yıldızlar o an ödenmiyor. Ekonomi yeniden açıldığında `Reconcile()`
  bunları **bir kez** ödüyor.

## 4. Harcama: tahsilat sınırı

Her ücretli eylem aynı kalıbı izliyor (`GameSessionDriver`):

1. **Kontrol:** Engel nedeni (`UndoBlocker`, `WildBlocker`, `ShuffleBlocker`) önce eski nedenlere bakıyor (oynanmıyor,
   öğretici, kazanıldı, hak kalmadı…), en son coin'e: yetmiyorsa `NoCoins`.
2. **Begin:** `EconomyService.Begin(product)` fiyatı **ayırıyor** (`Held`). Ayrılmış coin başka bir satın almaya
   harcanamıyor; ödenmiş de değil. Coin yetmiyorsa satın alma `Refused` oluyor ve hiçbir şey ayrılmıyor.
3. **Eylem:** Geri alma, Joker kamyon, karıştırma ya da slot ekleme gerçekten deneniyor.
4. **Commit ya da Cancel:**
   - Eylem gerçekleştiyse `Commit()` bir kez ödüyor ve kayıt hemen yazılıyor.
   - Gerçekleşmediyse (reddedildi, yeni sıra bulunamadı, kamyon gitmedi) ya da istisna fırladıysa `finally`
     bloğundaki `Cancel()` ayrımı bırakıyor.

`Commit` ikinci kez çağrılırsa bir şey ödemiyor; `Commit`'ten sonra gelen `Cancel` iade etmiyor. Bakiye hiçbir zaman
0'ın altına inmiyor ve `int.MaxValue`'yu aşmıyor (`WalletRefusal.NotEnoughCoins` / `Overflow`). Negatif tutar
reddediliyor (`NegativeAmount`).

| Ürün | Ne zaman ödeniyor | Ne zaman ödenmiyor |
|---|---|---|
| Hint | Bir kasa gösterildiği anda (`HintController.Present` → `driver.PayForHint()`) | Arama, bekle/hamle yok cevabı, eski kalmış arama, coin yetmezliği. Coin yetmezse hiçbir şey aranmıyor ya da gösterilmiyor |
| Undo | Hamle geri alındıktan sonra | Engel varsa (`NoCoins` dahil) |
| Wild Truck | Kamyon gönderildikten sonra | Seçme ve iptal ücretsiz; ulaşılamayan küp ücretsiz; coin yoksa seçme hiç başlamıyor |
| Shuffle | Tepsi gerçekten değiştiyse (`plan.Ok`) | Reddedilen plan (`NoGoodOrder`, `Stale`…) ve `NoCoins` |
| +1 Slot | Slot eklendikten sonra | Seviyede zaten kullanılmışsa; coin yetmezse `PurchaseRefused` olayı ve neden kartı |

### Undo ve iade

- Undo hiçbir zaman iade yapmıyor. Görev 33–35'in kuralları gereği ücretli bir +1 Slot, Joker kamyon ya da karıştırma,
  önceki hamlenin geri alınmasını zaten engelliyor; yani bir booster'ı geri alıp coin'i ya da hakkı geri kazanmak
  mümkün değil.
- Geri alma da ücretli bir eylem. Geri alınan hamlenin yeniden oynanması ücretsiz (dokunuşlar bedava).
- **Restart / Retry** coin iade etmiyor ve coin istemiyor.

### Görünen nedenler

| Booster | Metin |
|---|---|
| Undo | "Undo costs 5 coins; you have 2." |
| Wild Truck | "Wild Truck costs 30 coins; you have 29." |
| Shuffle | "Shuffle costs 20 coins; you have 19." |
| Hint | "Hint costs 10 coins; you have 5." |
| +1 Slot | "+1 Slot costs 25 coins; you have 10." |

- Bu metinler `EconomyTexts.NotEnoughLine` ile üretiliyor.
- Coin'siz bağlamlar için metin anahtarları da var: `undo.block.no_coins`, `wild.block.no_coins`,
  `shuffle.block.no_coins`, `hint.no_coins`.
- Düğmeler basılabilir kalıyor, böylece oyuncu nedeni görebiliyor. Renkleri "harcanmış" tonuna dönüyor, fiyat rozeti
  kırmızı oluyor.

### Challenge bölümlerinin taktik bütçesi (Görev 49)

Challenge bölümünün **taktik bütçesi** coin değildir ve cüzdana dokunmaz ([`CHALLENGE.md`](CHALLENGE.md)). İkisi ayrı
kontrol edilir: önce bütçe (`NoBudget` / izin yok `NotInChallenge`), sonra coin (`NoCoins`). Ekonomi açıksa bir taktik
ikisini de öder, yine yalnızca işe yaradıktan sonra. Ekranda coin fiyatı düğmenin sağ üstündeki altın rozette, taktik
maliyeti sol üstteki turkuaz rozette; bakiye hapı solda, `Tactics n/m` hapı sağda. Kazanç ödülü normal yıldız ödülüdür.

### Günlük bulmaca ödülü (Görev 51)

Bir günün Daily Puzzle'ı ilk kazanıldığında `rewards.daily` (30 coin) bir kez ödenir. Hangi günün ödeyeceğine kayıttaki
günlük defter karar verir (son kazanılan günden yeni olmalı), cüzdanın `rewardedStars` alanına yazılmaz ve
`Reconcile` bu ödülü sonradan ödemez. `daily` alanı olmayan eski bir ekonomi dosyası 0 sayılır ([`DAILY.md`](DAILY.md) §3).

### Günlük giriş ödülü (Görev 52)

Ekonomi açıkken oyuncu her UTC günü Home'dan `rewards.calendar`'ın sıradaki adımını alır. Coin ve alınan gün aynı
kayıtta birlikte değişir; gün atlamak adımı sıfırlamaz ([`DAILY_GIFT.md`](DAILY_GIFT.md)).

### Başarım ödülü (Görev 53)

Bir başarımın coin'i, onu açan kazanmayla aynı kayıtta bir kez verilir (`achievement-<id>`). Verilemezse (cüzdan dolu,
ekonomi kapalı) borç kalır ve sonra bir kez ödenir ([`ACHIEVEMENTS.md`](ACHIEVEMENTS.md) §3).

### Haftalık görev ödülü (Görev 54)

Biten bir haftalık görevin coin'ini oyuncu bir kez alır (`weekly-<hafta>-<görev>`); coin ve işaret aynı kayıttadır. Hafta
geçse de alınmayan ödül bekler ([`WEEKLY.md`](WEEKLY.md) §4).

### Endless ödülü (Görev 55)

Endless'ın ilk 30 aşamasının her biri, hangi koşuda geçilirse geçilsin, bir kez 10 coin verir (`endless-stage-<n>`;
değerler `endless.json`'da). Verilemezse sonraki geçilen aşamada ödenir ([`ENDLESS.md`](ENDLESS.md) §5).

### Boss ödülü (Görev 50)

Boss'un ara aşamaları coin vermez. Son aşamadan sonra boss'un kendi id'siyle normal yıldız ödülü ödenir: koşu başına bir
kez (`BossRun.Finish`), yıldız başına bir kez (cüzdan), sonuçla aynı kayıtta. Aşamalardaki harcamalar normal harcamadır
([`BOSS.md`](BOSS.md) §3).

## 5. Kayıt, commit sınırı ve çökme kurtarma

Cüzdan, ilerleme kaydının içinde (`PlayerProgress.Wallet`). Coin ve ilerleme **tek sürümlü tek bir snapshot**:
aynı dosyada, aynı sağlama toplamıyla, aynı atomik yazmayla (Görev 29) kaydediliyor.

```json
{
  "format": "cubehaul.progress",
  "schemaVersion": 10,
  "selectedLevelId": "mushroom",
  "completedLevelIds": ["strawberry"],
  "tutorialVersion": 1,
  "bestStars": { "strawberry": 3 },
  "resultSequence": 1,
  "wallet": { "balance": 145, "transactionSequence": 2, "starterGranted": true, "rewardedStars": { "strawberry": 3 } },
  "checksum": "…"
}
```

- **Kazanma:** `Catalog.Complete` (yıldız), `Economy.Reward` (coin), `flow.Finish` ve **tek** `Save()` çağrılıyor.
  Kazanma ile ödülü birbirinden ayrı yazılamıyor.
- **Satın alma:** Eylemden sonra `Commit` ve hemen `Save()`.
- **Kaydetme başarısız olursa** (dolu disk): Bellekteki durum ikisini birlikte tutuyor, bir sonraki başarılı kayıt
  ikisini birlikte yazıyor.
- **Oyun kayıttan önce kapanırsa:** İkisi birlikte kayboluyor. Son kayıt tutarlı kalıyor, bölüm yeniden kazanıldığında
  ödül bir kez ödeniyor.
- **Yeniden başlatma:** Bakiye, işlem sayacı ve ödenmiş yıldızlar kayıttan geliyor. `Open` tekrar başlangıç coin'i
  vermiyor. `Reconcile` yalnızca gerçekten borç olanı ödüyor.
- **İşlem kimlikleri** `tx-<sayaç:D6>-<grant|spend>-<konu>` biçiminde. Sayaç kayıtta tutulduğu için kimlikler bir
  kayıt içinde asla tekrarlanmıyor. İşlemlerin kendisi bellekte bir günlük (`Journal`); kayıtta yalnızca etkileri
  (bakiye, sayaç, ödenmiş yıldızlar) tutuluyor. Idempotency, işlem günlüğüne değil, ilerlemeden türetilen kilometre
  taşlarına dayanıyor.

### Şema 4 doğrulaması ve göç

- `balance` ≥ 0, `transactionSequence` ≥ 0, `starterGranted` boolean olmalı.
- `rewardedStars` değerleri 1–3 olmalı, yalnızca tamamlanmış bölümler için bulunmalı ve bölümün en iyi yıldızını
  aşmamalı. Böylece kazanılmamış yıldız ödenmiş sayılamıyor.
- Sağlama toplamı şema 4'ten itibaren `|balance|transactionSequence|starter|id:paid,…` kısmını da kapsıyor. Elle
  bakiye artırmak kaydı geçersiz kılıyor: yedek ya da tamamı yazılmış `.tmp` kullanılıyor (Görev 29).
- Şema 1–3 kayıtlar kayıpsız okunuyor; cüzdan boş geliyor (0 coin, başlangıç verilmedi, ödenmiş yıldız yok). Bir
  sonraki kayıt güncel şemayı yazıyor (Görev 38'den beri 5: kamyon skinleri, [TRUCK_SKINS.md](TRUCK_SKINS.md)). Eski
  sağlama toplamları değişmedi.
- Daha yeni bir oyunun kaydı (şema 11+) kullanılmıyor.
- Görev 38: `EconomyService.TrySpend(amount, subject)` booster olmayan bir şeye (bir kamyon skinine) coin harcıyor.
  Yalnızca ekonomi açıkken ve tutulan coin'ler dışında yeterli coin varsa çalışıyor; reddedilirse hiçbir şey
  ödenmiyor (`EconomyOff`, `NotEnoughCoins`, `InvalidAmount`).

## 6. Ekranda

`EconomyView` yalnızca ekonomi açıkken görünüyor:

- **Bakiye hapı:** Üst çubuğun altında, solda ("145 coins").
- **Fiyat rozetleri:** +1 Slot, Hint, Undo, Wild ve Shuffle düğmelerinin sağ üst köşesinde. Coin yetiyorsa altın,
  yetmiyorsa kırmızı.
- **Ödül notu:** Kazanmada "+45 coins", bakiyenin altında 2,5 saniye.
- **+1 Slot kartı:** Bitiş panelinin üstünde, "neden olmadı".

Hiçbiri dokunuş almıyor.

## 7. Açma / kapama

- **Editor'da:** `GameScene` → `Game Loop` nesnesi → `GameSessionDriver` → **Economy** kutusu. **Economy Config**
  alanına sahne kurucusu `Gameplay/Economy/economy.json`'ı bağlıyor.
- **Kodda:** `driver.EconomyEnabled = true`, `driver.UseEconomyConfig(config)`.
- Kayıt bayrağı tutmuyor: ekonomi bir oyun/sürüm ayarı, oyuncu ayarı değil.

## 8. Testler

```bash
cd Tools/dotnet && dotnet test CubeHaul.Tests --filter "FullyQualifiedName~EconomyTests"
```

`EconomyTests` (EditMode) şunları kapsıyor:

- config dosyası = taslak değerler; kötü config ve negatif fiyat / bilinmeyen ürün reddi
- negatif bakiye ve taşma reddi; benzersiz işlem kimlikleri
- kapalıyken cüzdana dokunulmaması; başlangıç coin'inin bir kez verilmesi
- çift ödül callback'i; aynı bölümün tekrarı; yalnızca yeni yıldızın ödenmesi
- başarısız kaydetme ve yeniden başlatma; kapalıyken kazanılan yıldızın sonradan bir kez ödenmesi; taşmada borcun
  korunması
- satın alma commit/cancel/çift commit; coin yetersizliği; ayrılmış coin
- şema 4 kayıt/okuma, düzenlenmiş cüzdanın reddi, sağlama toplamı; şema 1–3 göçü
- "yetersiz coin" metinleri

Sahne testleri (`EconomySceneTests`, PlayMode) yalnızca Unity Test Runner'da çalışıyor. Kapsadıkları:

- klasik oyunda coin olmaması ve +1 Slot'un ücretsiz kalması
- ödülün bir kez ödenip kazanmayla kaydedilmesi, tekrar ve yeniden başlatmada ödenmemesi
- +1 Slot ücreti ve nedeni
- Undo ücreti, Undo ve Restart'ın iade yapmaması
- Joker kamyon, karıştırma ve ipucunun yalnızca eylem gerçekleşince ödenmesi
