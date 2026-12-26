# Regresyon raporu (Görev 60)

Son çalıştırma: 26 Aralık 2026, Linux, .NET 8 ve Node. Unity Editor kullanılmadı.
`main` (#221, expansion-7) birleştirildikten sonraki sonuçlar. **Bu bir yayın onayı değildir.**

## 1. Sonuçlar

| Ne | Geçen | Kalan | Not |
|---|---|---|---|
| `CubeHaul.Tests`, hızlı testler | 2685 | 0 | |
| `CubeHaul.UnityNUnitRun`, hızlı testler | 2296 | 0 | Unity'nin NUnit sürümüyle aynı EditMode testleri |
| `CubeHaul.Tests`, bölüm bölüm testler | 14276 | 0 | 3399 + 3520 + 3917 + 3440 |
| `CubeHaul.UnityNUnitRun`, bölüm bölüm testler | 14276 | 0 | aynı dört parça |
| `Tools/level-format` | 440 | 0 | TypeScript şema testleri |
| `Tools/ts-reference` | 260 | 0 | asıl oyunun testleri |
| `mechanics build` | | 0 | "0 levels added, 60 already in the game and the same", dosyalar bayt bayt aynı |
| `mechanics report --check` | | 0 | güncel; 557 + 2485 + 8561 + 42805 dosyada şema/kapasite hatası 0 |
| `previews --check`, `tiers --check` | | 0 | 556 önizleme güncel, zorluklarda değişiklik yok |
| `.meta` ve boşluk denetimi | | 0 | `metas.mjs --check`, `git diff --check` |
| Runtime, PlayMode ve Editor kodunun derlenmesi | | 0 | taklit Unity API'leriyle; yalnız derleme, çalıştırma değil |
| **PlayMode testleri** | | | **çalıştırılmadı** (yalnız Unity'de çalışır, CI de çalıştırmaz) |

## 2. Yeniden çalıştırmak için

```bash
dotnet test Tools/dotnet/CubeHaul.Tests -c Release --filter "TestCategory!=Content"
```

```bash
dotnet test Tools/dotnet/CubeHaul.UnityNUnitRun -c Release --filter "TestCategory!=Content"
```

```bash
bash Tools/dotnet/test-content.sh CubeHaul.Tests
```

```bash
bash Tools/dotnet/test-content.sh CubeHaul.UnityNUnitRun
```

```bash
(cd Tools/level-format && npx vitest run)
```

```bash
(cd Tools/ts-reference && npx vitest run)
```

```bash
dotnet run -c Release --project Tools/dotnet/CubeHaul.LevelPack -- mechanics build
```

```bash
dotnet run -c Release --project Tools/dotnet/CubeHaul.LevelPack -- mechanics report --check
```

```bash
node Tools/unity/metas.mjs --check
```

## 3. Eski içerik

- 44 klasik bölüm dahil 497 eski bölümün dosyası değişmedi. `published-levels.json`'da eski 497 kayıt aynı sırada ve aynı
  hash'le duruyor, 60 kayıt sona eklendi.
- Altı temanın eski sırası aynı, yeni bölümler beş temanın sonunda.
- Golden ve parity verileri, zorluk dosyaları, raf ve TypeScript referansı değişmedi.
- Kayıt şeması değişmedi (11). Eski kayıtla ilerleme, ayar, coin, skin ve başarım testleri geçti (`ContentPackTests`).

## 4. Beklentisi değişen testler

Hiçbir test atlanmadı ya da kapatılmadı. Nedeni iki tür: sayı büyüdü, ya da test klasik kuralı varsayıyordu.

| Test | Ne değişti |
|---|---|
| `LevelRepositoryTests`, `StarterPackTests`, `ThemeTests`, `DifficultyTests` | Sayılar (497 → 557, 94 → 106) ve temaların sonu. Beş zorluk ve klasik zorluk eğrisi yalnız klasik bölümlerde aranıyor |
| `GeneratorGoldenTests`, `GeneratorRuleTests` | Üreticinin tepsi kuralları yalnız klasik bölümlerde. Mekaniklide kazanma oranı seed 1 ile ölçülür |
| `CubeFieldTests`, `NoDataLossTests`, `RoadRuleTests` | Küp sayısı alttaki küpleri de sayar. Büyük kamyonun yolda aldığı küpler ayrı sayılır |
| `GameInvariants`, `GameInvariantTests` | Gizli, buzlu ve kilitli küp hazır sayılmaz; kapalı kapı duvardır; çok renkli kasa renk renk sayılır; katmanlı hücreye iki kamyon gider. Yol açılan ya da kapısı olan tahtada uzaklık karşılaştırması yapılmaz |
| `ShuffleTests`, `WildTruckTests` | Kamyon ve küp sayımı çok renkli kasayı ve alttaki küpü de sayar |
| `VisualTests`, `RoadOpeningTests` | Açılan duvar kalkmış sayılır; "duvardan geçen kamyon yok" oyundaki yol bölümlerinde de sınanır |
| `ChallengeBudgetTests` | "Bütçesi yok" denetimi mekanikli bölümleri atlar |
| `TestLevels` | Klasik ve mekanikli bölümleri ayıran yardımcılar |
| PlayMode: `DifficultySceneTests`, `GameFlowSceneTests`, `NavigationSceneTests`, `ProgressSceneTests`, `ThemeMenuSceneTests` | 94 → 106 sayıları ve son bölümün adı. **Çalıştırılmadı** |

Bu görev sırasında kalan testlerin hepsi testin eski varsayımından çıktı; oyun kurallarında hata bulunmadı ve kural kodu değişmedi.

## 5. Yapılmayan elle testler

- [ ] Unity'de PlayMode testleri, özellikle `ContentPackSceneTests`. Görev 53–57 ve 59'un sahne testlerinin sonucu da bildirilmedi.
- [ ] Unity'de yeni bölümlerin görünüşü: tanıtım metni, buz, kilit, açılan duvar, büyük kamyon.
- [ ] Level Editor penceresinde `LevelSources/mechanics` taslaklarını açmak.
- [ ] İnsanla denge testi: zorluk hissi, süre, yıldız ve taktik bütçesi.
- [ ] Fiziksel cihaz, performans, mağaza build'i (bu görevin dışında).

## 6. Bilinen kusurlar ve sınırlar

- **Theme Master** henüz açılmamışsa artık yeni bölümleri de ister. Açılmış olan açık kalır.
- Temayı bitirmiş oyuncu 94/94 yerine 94/106 görür.
- Mekanikli bölümlerin beş zorluğu yok ve resimleri klasiklerden küçük (256–727 küp).
- Yalnız anahtar ve yol birlikte kullanılabiliyor. Motor başka birleşimi desteklemiyor.
- Kural tanıtımı, o kuralla bir bölüm kazanılana kadar her girişte çıkar.
- Boss'lar yayınlanmadı: menüde girişleri yok.
- Metinler yalnız İngilizce. Dil desteği (Görev 58) atlandı.
- Kazanma oranları rastgele oynayan bir oyuncunun oranıdır.
