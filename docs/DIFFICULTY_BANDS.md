# Zorluk bantları ve seçimi (Görev 56)

Oyuncu bir **Endless** koşusunun ([ENDLESS.md](ENDLESS.md)) zorluğunu seçer: **Rising** (varsayılan), **Easy**, **Medium**, **Hard** ya da
**Expert**. Bant, bölümün nasıl üretileceğini ve hangi ölçütleri karşılaması gerektiğini söyler.

| | |
|---|---|
| **Bantlar (veri)** | `Gameplay/Difficulty/difficulty-bands.json`; `LevelLibrary.asset`'te bağlı. Dosya yoksa seçim görünmez, koşular Rising'dir |
| **Kurallar (motorsuz)** | `DifficultyBands`, `DifficultyBand`; üretim `EndlessGenerator`'da, seçim `EndlessService.Select`'te |
| **Sahne** | `GameSessionDriver.SelectEndlessDifficulty`; `EndlessView`'daki beş düğme ve altındaki açıklama |
| **Kayıt** | `endless` alanı, şema 11 ([PROGRESS.md](PROGRESS.md)) |
| **Testler** | `DifficultyBandTests` (EditMode + `dotnet test`), `EndlessSceneTests.TheChosenDifficultyIsForTheNextRun` (PlayMode) |

## 1. Hangi modda geçerli

| Mod | Zorluk |
|---|---|
| Klasik bölümler | Yalnız **etiket**: her bölümün beş sabit dosyası ve zorluk sayfası vardır ([DIFFICULTY.md](DIFFICULTY.md)). Seçim tepsiyi, slotları, kenarları ya da yayın hash'ini değiştirmez (testli) |
| Endless | Seçilebilir: aşamalar seed'den üretildiği için aynı seçim aynı bölümü verir |
| Daily Puzzle | Sabit: herkese aynı gün aynı bulmaca |
| Challenge ve boss | Sabit: elle ayarlanmış bölümler |

## 2. Ölçütler

Bir bölüm ancak **hepsini** karşılıyorsa o banttandır (`DifficultyBand.ProblemWith`):

| | Easy | Medium | Hard | Expert |
|---|---|---|---|---|
| Rastgele oyuncunun kazanma oranı | 0,90–1 | 0,65–0,90 | 0,45–0,65 | 0,10–0,45 |
| Hedef oran | 1 | 0,78 | 0,55 | 0,30 |
| Kenar uzunluğu (en ve boy) | 28–48 | 28–48 | 28–48 | 28–48 |
| Küp | 800–2304 | 800–2304 | 800–2304 | 800–2304 |
| Renk | 2–11 | 3–18 | 4–20 | 5–24 |
| Açık kenarlar | all, sides | all, sides | all, sides | all, sides |
| Karıştırma | 0,2–0,8 | 0,4–1,6 | 1–2,2 | 1,8–3 |
| Slot | 5–6 | 5 | 5 | 4–5 |
| Mekanik | 0 | 0 | 0 | 0 |

- **Sınır:** Üst uç bir üst (daha kolay) banda aittir: 0,90 Easy, 0,65 Medium, 0,45 Hard. Sınırlar oyunun kendi etiketleriyle
  aynıdır; bölümün üstündeki çip seçilen banttan farklı bir şey yazmaz. "Normal" yerine **Medium** denmesinin nedeni de bu.
- **Kazanma oranı tek başına yetmez.** Yalnız 24 rastgele oyunluk yaklaşık bir göstergedir. Yanında çözücü resmi boşaltmalı,
  dikkatli oyuncu gerçek kamyon zamanlamasıyla +1 Slot'suz kazanmalıdır.
- **Mekanikler:** Üretici mekanikli tepsi yapmadığı için aralık `[0, 0]` olmak zorundadır; başka değer dosyayı geçersiz kılar.
- **İnsan testi:** Yapılmadı. Aşağıdaki tablo doldurulana kadar bantlar taslaktır.

| Bant | Oyuncu / aşama | Kazanma | Ortalama retry | "Adı gibi mi?" |
|---|---|---|---|---|
| Easy | | | | |
| Medium | | | | |
| Hard | | | | |
| Expert | | | | |

## 3. Bir aşama nasıl oluşuyor

1. **Resim:** Günlük havuzdan ([DAILY.md](DAILY.md)) yalnız bandın boyut, küp ve renk aralığındaki resimler, koşunun seed'iyle karışık.
2. **Ayarlar:** Kenar, slot ve karıştırma aşamanın seed'iyle aralıklarından seçilir. Seed `(koşu, aşama, deneme)`'den gelir.
3. **Tepsi:** Resim başına en çok 4 seed (`attempts`), seed başına 4 aday (`candidates`). Bant dışında ölçülen ya da kazanılamayan
   tepsi reddedilir. Üreticinin karıştırmayı azaltan son çaresi de reddedilir: o daha kolay bir bandın tepsisi olurdu.
4. **Yedek:** Denemeler geçmezse ya da süre dolarsa resmin yayınlanmış altı tepsisinden (kendi dosyası ve beş zorluğu) bu banda uyan
   ilki oynanır. Hiçbiri uymuyorsa sıradaki resme geçilir. **Yedek de aynı bölümün ölçütlerini karşılar**; başka bandın bölümü
   sessizce verilmez.

Aynı koşu, zorluk, seed ve aşama hep aynı bölümdür. Dosyadaki sayıları, havuzu ya da üreticiyi değiştiren bir iş
`DifficultyBands.Algorithm`'i (ve dosyadaki `algorithm`'i) artırmalıdır.

**Ölçüm** (sürüm 2, 48×48 resimlerle; bant başına 40 aşama, tek seed, bu geliştirme makinesi; telefon ölçülmedi):

| | Resim | Üretilen / hazır | Ölçülen oran (ort.) | Süre, ortanca / en çok |
|---|---|---|---|---|
| Easy | 134 | 40 / 0 | 0,92–1,00 (0,99) | 0,4 / 1,3 sn |
| Medium | 190 | 37 / 3 | 0,67–0,88 (0,78) | 0,5 / 2,9 sn |
| Hard | 190 | 35 / 5 | 0,46–0,63 (0,55) | 0,6 / 2,7 sn |
| Expert | 180 | 37 / 3 | 0,17–0,42 (0,29) | 0,8 / 3,1 sn |

Sürüm 1'de Hard yalnız alt kenarı açık (`bottom`) tepsiler de istiyordu. 48×48'lik resimlerde bunların yarısından çoğu hiç
kazanılamıyor, bantta kalan %5–15; bu yüzden sürüm 2'de Hard'da da `all` ve `sides` var,
resim başına deneme de 3 yerine 4.

## 4. Seçim

- **Yalnız sonraki koşuya** uygulanır. Süren koşu, aşaması ve hazırlanan bölüm değişmez; sayfada `Next run · Hard: …` yazar.
- Seçildiği anda kaydedilir. Kilit yoktur, bütün bantlar baştan açıktır.
- Seçim, ayarlardan (azaltılmış hareket, renk sembolleri, ses) ayrı yerde tutulur ve onlara bakmaz. Seçilen bant yalnız renkle değil,
  altındaki satırda adıyla da gösterilir.
- En iyi aşama ve puan her zorluk için ayrıdır. Coin ortaktır: bir aşama hangi zorlukta geçilirse geçilsin bir kez öder.
- Kayıttaki bant artık oyunda yoksa koşuya başka zorluk verilmez; sayfa bunu söyler ve koşu bitirilebilir. Seçili ama olmayan bant
  Rising sayılır.

## 5. Elle doğrulama (Unity)

1. Home → **Endless**: beş düğme ve altında `Rising: …` görünmeli. Yazılar düğmelere sığmalı.
2. **Hard** → **Start a run**: bölümün çipi `Hard` olmalı. Birkaç aşama oynayın.
3. Geri dönün, **Easy** seçin: satır `Next run · Easy: …` olmalı; **Continue** aynı Hard aşamasını açmalı.
4. Play'i durdurup başlatın: seçim ve koşu aynı kalmalı.
5. **End run** → yeni koşu Easy olmalı; en iyi skor seçilen zorluğunki olmalı.
6. Expert'te birkaç aşama deneyin; yukarıdaki insan testi tablosunu doldurun.
7. Kısa ve çentikli ekranda sayfanın sığdığına bakın.
