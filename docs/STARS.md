# Yıldızlar ve bölüm sonucu (Görev 36)

Her kazanılan bölüm 1–3 yıldız alıyor. Yıldız hesabı deterministik ve şeffaf: yalnızca kazanma ve kullanılan
yardım sayısı giriyor. Kazanma panelinde yıldızlar ve "neden" satırı, bölüm menüsünde her bölümün en iyi yıldızı
görünüyor. En iyi yıldız `levelId` ile kayıtta saklanıyor ve daha düşük bir skor onu düşürmüyor. Eski kayıtlar
kayıpsız taşınıyor. Her kayıtlı sonuç benzersiz bir kimlik alıyor; Görev 37'nin coin ekonomisi (açıksa) yeni yıldız
kilometre taşlarını bu kimlikle bir kez ödüyor ([ECONOMY.md](ECONOMY.md)).

## 1. Parçalar

| Dosya | Görev |
|---|---|
| `Gameplay/Progress/LevelResult.cs` | `LevelRunTally` (bir oyunun yardım sayacı), `LevelResult` (sonuç modeli), `StarRules` (kurallar), `StarTexts` (metin anahtarları ve İngilizce metin). Motor bağımsız |
| `Gameplay/Progress/PlayerProgress.cs` | Şema 3: `bestStars` (levelId → 1..3), `ResultSequence`, `RecordStars`, `BestStars`, `MeasuredStars`, `IsLegacyCompletion`, `IssueResultId` |
| `Gameplay/Progress/ProgressCodec.cs` | Şema 3 yazma/okuma, şema 1–2 göçü, sağlama toplamı |
| `Gameplay/Progress/LevelCatalog.cs` | `Complete(index, LevelResult)`, `BestStars(index)`, `IsLegacyStars(index)`; `LevelCatalogEntry.BestStars` / `IsLegacy` |
| `Gameplay/Flow/GameFlow.cs` | `Result` (kazanılan oyunun sonucu), `Finish(result)`; `Begin` sonucu siliyor |
| `Presentation/Session/GameSessionDriver.cs` | Yardım sayacı, `Retries`, `StarRules`, `LastResult`, `PreviewResult()`, `NoteHintUsed()`, `LevelFinished` olayı |
| `UI/Hud/StarRow.cs`, `UI/Hud/UiShapes.cs` (`Star`) | Üç yıldızlık satır; yıldız şekli çalışma anında üretiliyor |
| `UI/GameFlowView.cs`, `UI/GameSceneComposer.cs` | Kazanma paneli 260 yüksekliğinde: başlık, yıldızlar, neden + en iyi satırı, düğme |
| `UI/Menu/ThemeMenuView.cs` | Bölüm kartında ve zorluk düğmesinde en iyi yıldızlar |
| `UI/Hints/HintController.cs` | Bir kasayı gösteren ipucu sürücünün sayacına da yazılıyor |

## 2. Yıldız kuralları

| Yıldız | Koşul (varsayılan) |
|---|---|
| 0 | Kazanılmadı |
| 1 | Kazanıldı |
| 2 | Kazanıldı, en fazla `TwoStarMaxHelp` = **1** yardımla |
| 3 | Kazanıldı, **hiç** yardım kullanılmadan |

- **Yardım:** İşe yarayan her güçlendirici kullanımı 1 sayılıyor: bir kasayı gösteren ipucu, geri alınan hamle, Joker
  kamyon, karıştırma, +1 Slot. Reddedilen ya da iptal edilen kullanım hiçbir şey saymıyor (bekle/hamle yok diyen
  ipucu da saymıyor, Görev 32'deki gibi).
- **Geri alma yardımı gizlemiyor:** Sayaç oturumdan ayrı tutuluyor. Bir hamle geri alındığında daha önce sayılan
  yardımlar silinmiyor; geri almanın kendisi de 1 yardım.
- **Sayılmayanlar:** Hız (1x/2x/3x), süre, reduced-motion, efekt ayarı, önceki denemeler ve dokunuşlar. Her kazanmada
  her kasaya zaten birer kez dokunuluyor; bu sayı hiçbir şeyi ölçmediği için ölçüt değil. Hiçbir ayar oyuncuya yıldız
  kaybettirmiyor.
- **Her oyun kendi başına değerlendiriliyor:** Retry, Restart, Leave ya da başka bölüm yeni bir oyun başlatıyor ve
  sayaç sıfırlanıyor. `Retries` (o bölüm açıldıktan sonra kaç kez yeniden başlatıldığı), `Speed` ve `RealSeconds`
  sonuçta yalnızca bilgi amaçlı.
- **Bölüme özel ek koşul:** Yok. Gerekirse sürümlü yeni bir bölüm alanı olarak eklenecek; o zamana kadar tüm bölümler
  aynı kuralları kullanıyor.
- Varsayılanlar `StarTests.TheDefaultRulesAreFixed` ile sabitlendi.

**Boss (Görev 50):** yıldızlar bütün aşamalardaki yardımların toplamından, yalnız son aşamadan sonra hesaplanır
([BOSS.md](BOSS.md) §3).

## 3. Sonucun kaydı

Bölüm kazanılıp kazanma paneli açıldığında sürücü (`Frame`):

1. Oyunun sonucunu kuruyor (`PreviewResult`): yardım sayıları, +1 Slot (otomatik oyuncu sürücüyü atlasa da oturumun
   `SlotBoostUsed`'ı sayılıyor), denemeler, hız, süre.
2. `Catalog.Complete(playing, result)` çağırıyor:
   - Kayıt bir sonraki sonuç numarasını veriyor: `result-000001-<levelId>`. Numara (`resultSequence`) kayıtta saklanıyor;
     aynı kayıtta iki sonuç aynı kimliği almıyor, oyun kapanıp açılınca da devam ediyor.
   - Yıldızlar daha iyiyse bölümün en iyisi oluyor; düşük skor en iyiyi düşürmüyor.
   - Sonuca kimlik, önceki en iyi, yeni en iyi ve ilk kazanma işleniyor (`ResultId`, `PreviousBest`, `BestStars`,
     `FirstWin`, `NewBest`).
   - Bölüm tamamlanıyor ve sonraki bölüm seçiliyor; kilit ve açılma kuralları yıldızlardan bağımsız, değişmedi.
3. `GameFlow.Finish(result)`, kayıt (`Save`), `LevelFinished` olayı.

Bir oyunun sonucu bir kez kaydediliyor. Kaydedilmiş bir sonuç, kazanılmamış bir oyun ya da başka bölümün sonucu
reddediliyor ve hiçbir şey değişmiyor.

**Kaydedilmeyenler:** Öğretici ve katalog dışındaki bölümler (`playing < 0`, ör. düzenleyiciden gelen test bölümü)
sonuç üretmiyor; panelde yıldız yok, metin "Every cube was hauled away.". Yarıda bırakılan oyun (Leave, Retry, başka
bölüm) hiçbir şey kaydetmiyor.

**Coin yok:** Görev 36 ödül vermiyor. `ResultId`, `FirstWin` ve `NewBest` sonraki görevdeki Grant API'nin aynı sonucu
iki kez ödüllendirmemesi için hazır.

## 4. Kayıt (şema 3)

```json
{
  "format": "cubehaul.progress",
  "schemaVersion": 3,
  "selectedLevelId": "mushroom",
  "completedLevelIds": ["strawberry", "cat"],
  "tutorialVersion": 1,
  "bestStars": { "strawberry": 3 },
  "resultSequence": 4,
  "checksum": "…"
}
```

- `bestStars`: ölçülmüş en iyi yıldızlar, ilk ölçüldükleri sırayla. Değer 1–3; tamamlanmamış bir bölüm burada
  olamaz.
- `resultSequence`: şimdiye kadar kaydedilen sonuç sayısı; yıldızlı bölüm sayısından küçük olamaz.
- Sağlama toplamı şema 3'ten itibaren `|id:yıldız,…|resultSequence`'ı da kapsıyor. Şema 1 ve 2'nin sağlama toplamı
  değişmedi.

**Göç (şema 1 ve 2):**

- `completedLevelIds`, seçili bölüm ve öğretici sürümü aynen korunuyor; hiçbir bölüm kaybolmuyor.
- Ölçülmemiş geçmişe yıldız uydurulmuyor: `bestStars` boş, `resultSequence` 0.
- Tamamlanmış ama ölçülmemiş bölüm **açık legacy durumunda**: `IsLegacyCompletion` / `LevelCatalogEntry.IsLegacy`
  true, gösterilen en iyi yıldız **1**. Kazanıldığı biliniyor ama nasıl kazanıldığı bilinmiyor; asla 3 değil.
- Bölüm yeniden kazanılınca ölçülmüş yıldızları alıyor ve legacy durumundan çıkıyor. 1 yıldızla yeniden kazanmak "yeni
  en iyi" sayılmıyor.
- Yükleme dosyaya dokunmuyor; bir sonraki kayıt şema 3 yazıyor.
- Daha yeni bir oyunun kaydı (`schemaVersion` > 3) eskisi gibi kullanılmıyor.

## 5. Görünüm

- **Kazanma paneli** (320×260): "Picture complete!", altında üç yıldız (kazanılan altın, diğerleri soluk), sonra iki
  satır:
  - neden: "No help used: 3 stars." / "1 help used: 2 stars (3 stars with no help)." / "3 help used: 1 star (2 stars
    with up to 1).";
  - en iyi: "Best: 3 of 3 stars." ya da önceki en iyiyi geçince "New best: 3 of 3 stars!".
- **Bölüm menüsü:** Kazanılmış her bölüm kartında resmin alt kenarında üç küçük yıldız. Zorluklu bölümde kart,
  zorluklarının en iyisini gösteriyor. Zorluk sayfasında her zorluk düğmesinin solunda kendi yıldızları var. Kazanılmamış
  bölümde yıldız yok.
- Yıldız şekli çalışma anında üretiliyor (`UiShapes.Star`, kaydedilmiyor). Editörde kurulan sahne bu sprite'a başvuru
  tutmuyor; `StarRow` oyun başlayınca sprite'ı yerleştiriyor.

## 6. Testler

| Test | Nerede | Ne sınar |
|---|---|---|
| `StarTests` (16) | EditMode + `dotnet test` | Varsayılan kurallar sabit. Her güçlendirici yardım; hız, süre ve denemeler yıldızı değiştirmiyor. Sayaç ve sıfırlama. Metinler. İlk kazanma; aynı bölümü tekrar kazanma, düşük/üst skor, benzersiz kimlikler; yalnızca kazanma ve yalnızca bir kez. Kilit davranışı yıldızlı ve yıldızsız aynı (gerçek temalar ve zorluklar, 60 kazanma). Zorluklu bölümün en iyisi. Şema 1 ve 2 kayıtları kayıpsız ve 1 legacy yıldızla; legacy bölüm yeniden kazanılınca ölçülüyor. Şema 3 gidiş-dönüş, sağlama ve bozuk değerler. Akış sonucu bir kez tutuyor ve yeni oyunda siliyor. Gerçek bir bölüm 1x ve 3x oynanınca aynı yıldız |
| `ProgressTests`, `TutorialTests`, `SaveReliabilityTests` (değişti) | EditMode + `dotnet test` | Yazılan sürüm 2 → 3 (yeni şema; içerik beklentileri aynı) |
| `StarSceneTests` (6) | **PlayMode** | Yardımsız kazanma: panelde 3 yıldız, metin, kayıt, sonraki bölüm açık, olay bir kez. Geri alma 1 yıldız götürüyor, en iyi 3 kalıyor. +1 Slot yardım; Retry kendi başına değerlendiriliyor ve yeni en iyi. 1x ve 3x aynı yıldız. Yarıda bırakma hiçbir şey kaydetmiyor. Menü: eski kayıtta 1 legacy yıldız, yıldızlı bölüm, kazanılmamış bölüm, zorluk düğmeleri |
| `TutorialSceneTests.AFirstLaunchOpensTheTutorialWhichLeadsToNormalPlay` (değişti) | **PlayMode** | Öğretici sonuç ve yıldız üretmiyor, sonuç numarası kullanılmıyor |

```bash
cd Tools/dotnet && dotnet test CubeHaul.Tests --filter "FullyQualifiedName~StarTests"
```

PlayMode testleri yalnızca Unity Test Runner'da çalışıyor; CI bunları çalıştırmıyor.

## 7. Elle doğrulama

1. `CubeHaul ▸ Setup ▸ Create Game Scene` ile sahneyi yeniden kur (kazanma paneli değişti) ve Play'e bas.
2. Bir bölümü yardımsız kazan: panelde 3 altın yıldız ve "No help used: 3 stars." görünmeli.
3. Aynı bölümü bir geri alma ya da ipucuyla kazan: 2 yıldız ve "Best: 3 of 3 stars." görünmeli.
4. Hızı 3x yapıp yardımsız kazan: yine 3 yıldız olmalı.
5. Temalar menüsünde bölüm kartlarında en iyi yıldızlar görünmeli; zorluk sayfasında her zorluğun kendi yıldızı.
6. `persistentDataPath/progress.json` içinde `"schemaVersion": 3`, `bestStars` ve `resultSequence` olmalı.
7. Eski bir kayıtla açınca tamamlanmış bölümler 1 yıldızla görünmeli ve kilitler aynı kalmalı.
