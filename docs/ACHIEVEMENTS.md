# Başarımlar (Görev 53)

Kalıcı oyun sonuçlarından açılan, bir kez coin veren başarımlar. Offline; sunucu, reklam veya ödeme yok.

| | |
|---|---|
| **Tanımlar (veri)** | `Gameplay/Achievements/achievements.json`, `LevelLibrary.asset` üzerinden yüklenir |
| **Kurallar (motorsuz)** | `Gameplay/Achievements`: `AchievementCatalog`, `AchievementFacts`, `AchievementLedger`, `AchievementService`, `AchievementTexts` |
| **Sahne** | `GameSessionDriver.Achievements`, `AchievementFacts`, `AchievementsUnlocked`; `AchievementsView` (sayfa ve bildirim) |
| **Kayıt** | İlerleme kaydının `achievements` alanı, şema 8 ([PROGRESS.md](PROGRESS.md)) |
| **Testler** | `AchievementTests` (EditMode + `dotnet test`), `AchievementSceneTests` (PlayMode) |

## 1. İlk paket

| ID | Ad | Koşul | Coin |
|---|---|---|---|
| `levels-1` | First Haul | 1 bölüm kazan | 10 |
| `levels-10` | Regular Driver | 10 bölüm kazan | 25 |
| `levels-25` | Long Hauler | 25 bölüm kazan | 50 |
| `theme-1` | Theme Master | Bir temanın bütün bölümlerini kazan | 100 |
| `cubes-5000` | Cube Collector | Kazanılan bölümlerde 5000 küp | 25 |
| `cubes-25000` | Cube Mountain | Kazanılan bölümlerde 25000 küp | 75 |
| `three-stars-1` | Spotless | Bir bölümü 3 yıldızla kazan | 10 |
| `no-boosters-10` | On Your Own | 10 bölümü booster'sız kazan | 50 |

Coin değerleri taslaktır (toplam 345).

## 2. Ne sayılır

İlerleme için ayrı bir sayaç **yok**. Her sayı, kayıttaki kalıcı sonuçlardan (kazanılan bölümler ve en iyi yıldızları)
o anda hesaplanır (`AchievementFacts.From`):

| `kind` | Sayılan |
|---|---|
| `levels` | Farklı bölümler. Bir bölümün zorlukları tek bölüm sayılır |
| `themes` | Bütün bölümleri kazanılmış temalar (her bölümün bir zorluğu yeter; temaya sonradan eklenenler de sayılır, açılmış başarım kapanmaz) |
| `cubes` | Kazanılan bölümlerin küpleri. Her bölüm **ve her zorluğu** bir kez; kazanmak bütün küpleri toplamak demektir |
| `perfect-levels` | 3 yıldızla kazanılmış farklı bölümler. Yıldız kuralında 3 yıldız tam olarak "hiç booster kullanmadan" demektir ([STARS.md](STARS.md)); booster'sız başarım da bunu sayar |

**Sayılmayanlar:** Daily Puzzle, boss'lar, öğretici, bölüm editörünün denemeleri ve kazanılmayan her deneme.

Bunun sonuçları:

- Restart, undo, bölümden çıkma ve sıkışma sonuç yazmaz, ilerleme de vermez. Undo kullanılan kazanma booster'lı sayılır.
- Aynı bölümü tekrar kazanmak hiçbir sayıyı artırmaz; tek istisna ilk kez 3 yıldız almaktır.
- Aynı olayın iki kez bildirilmesi bir şeyi değiştirmez: ortada artacak bir sayaç yoktur.

## 3. Açılma ve ödül

- Bir başarım bir kez açılır, bir daha kilitlenmez.
- Ödülün kalıcı kimliği `achievement-<id>`'dir ve coin işleminin kaynağıdır (`CoinTransaction.Source`). Kayıttaki `paid`
  işareti ikinci ödemeyi engeller.
- Bölüm sonucu, yıldız coin'i, başarım ve başarım coin'i **tek `Save()`** ile yazılır. Kayıttan önce oyun kapanırsa hepsi
  birlikte kaybolur; bölüm yeniden kazanıldığında bir kez verilir.
- **Coin verilemezse** (cüzdan dolu ya da ekonomi kapalı) başarım yine açılır, coin'i borç kalır (`paid: false`).
  Cüzdan doluysa kart `25 coins waiting` yazar. Borç, sonraki kazanmada, oyunun açılışında ya da ekonomi açıldığında bir
  kez ödenir.
- Ekonomi varsayılan olarak kapalıdır: o zaman başarımlar açılır, ekranda coin yazmaz ve cüzdana dokunulmaz.

## 4. Kayıt ve eski kayıtlar

```json
"achievements": { "levels-1": { "version": 1, "paid": true }, "theme-1": { "version": 1, "paid": false } }
```

- Şema 1–7 kayıtlar başarımsız okunur. Oyun açılınca, bilinen kazanmaların hak ettiği başarımlar açılır ve coin'leri bir
  kez verilir. Bunlar için bildirim gösterilmez; ekranda açık görünürler.
- Ölçülmemiş şey uydurulmaz: yıldızlardan önce kazanılmış bir bölüm (şema 1–2) kazanılmış sayılır, 3 yıldızlı ya da
  booster'sız sayılmaz.
- Bu sürümün tanımadığı ID'ler kayıtta aynen kalır.

## 5. Yeni başarım eklemek

1. `achievements.json`'a yeni bir ID ile satır ekleyin. Türler: `levels`, `themes`, `cubes`, `perfect-levels`. Hatalı bir
   dosya hiç kullanılmaz ve Console'a yazılır.
2. `AchievementTests.TheShippedAchievementsKeepTheirMeaning` listesine ekleyin.

Kurallar: yayımlanmış bir ID silinip başka anlamda **yeniden kullanılmaz**. Koşulu değişirse `version` artırılır; eski
sürümle açmış olan oyuncu başarımı korur ve yeniden ödenmez. Yeni eklenen başarım, eski oyuncuda geçmiş kazanmalarla
hemen açılabilir.

## 6. Ekranda

- **Home → Achievements:** Garage'ın yanındaki düğme, altında `2 / 8`. Dosya yoksa düğme de yok.
- **Sayfa:** Her başarımın adı, koşulu, çubuğu ve `3 / 10` ya da `Unlocked` yazısı. Durum yalnız renkle anlatılmaz.
  Geri tuşu ve **Back** Home'a döner.
- **Bildirim:** Bir kazanma başarım açınca ekranın üstünde 2,5 saniye `Achievement unlocked!`. Birden fazlaysa sırayla.
  Dokunuş almaz, hareket etmez (reduced motion için ayrı bir hâli gerekmez).

Sayfa ve bildirim çalışma anında `HomeView` tarafından kurulur; kayıtlı sahne değişmez.

## 7. Elle doğrulama (Unity)

1. `GameScene`'i açıp Play'e basın. Home'da **Garage**'ın yanında **Achievements** görünmeli.
2. Eski ilerlemeniz varsa sayfada hak ettikleriniz açık olmalı, bildirim çıkmamalı.
3. Yeni bir kayıtla ilk bölümü kazanın: bildirim(ler) kazanma panelinin üstünde sırayla çıkmalı.
4. Aynı bölümü yeniden kazanın: yeni bildirim çıkmamalı.
5. `GameSessionDriver` → **Economy** açıkken kartlarda coin yazmalı ve bakiye bir kez artmalı. Sonra kutuyu eski hâline
   getirin.
6. Çentikli ve kısa ekranlarda bildirimin ve sayfanın okunduğuna bakın.
