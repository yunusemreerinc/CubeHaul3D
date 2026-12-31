# Endless: sonsuz mod (Görev 55)

Art arda, giderek zorlaşan bölümler. Offline üretilir; klasik bölümlerden ayrıdır: hiçbir bölümü tamamlamaz, tema açmaz.

| | |
|---|---|
| **Ayarlar (veri)** | `Gameplay/Endless/endless.json`; resimler `Levels/daily-pool.json` (190). İkisi de `LevelLibrary.asset`'te bağlı |
| **Kurallar (motorsuz)** | `Gameplay/Endless`: `EndlessAlgorithm`, `EndlessConfig`, `EndlessGenerator`, `EndlessState`, `EndlessService`, `EndlessTexts` |
| **Sahne** | `GameSessionDriver.Endless`, `StartEndless`, `PlayEndless`, `NextStage`, `EndEndless`; `EndlessView` (başlangıç ve sonuç sayfası) |
| **Kayıt** | İlerleme kaydının `endless` alanı, şema 10 ([PROGRESS.md](PROGRESS.md)) |
| **Testler** | `EndlessTests` (EditMode + `dotnet test`), `EndlessSceneTests` (PlayMode) |

## 1. Koşu

| | |
|---|---|
| `runId` | `endless-000012`: oyuncunun kaçıncı koşusu |
| `seed` | Koşu başlarken rastgele seçilir, kayda yazılır |
| `stage` | 1'den başlar. Bölüm kimliği `endless-000012-s7`; hiçbir oyun bölümü `endless-` ile başlamaz (test) |
| `score` | Geçilen her aşama: yıldız × 100 + aşama × 10. Süre ve hız sayılmaz |
| En iyi | En çok geçilen aşama ve en yüksek puan, her zorluk için ayrı. Aşama geçilir geçilmez yazılır, koşunun bitmesi beklenmez |

## 2. Zorluk

Koşudan önce zorluk seçilir (Görev 56, [DIFFICULTY_BANDS.md](DIFFICULTY_BANDS.md)): **Rising** (varsayılan, aşağıdaki eğri) ya da
Easy, Medium, Hard, Expert. Seçilen bantta her aşama o banttandır.

Her aşama bir adım zorlaşır, sınırda durur (`endless.json`):

| | Başlangıç | Adım | Sınır |
|---|---|---|---|
| Karıştırma | 0,4 | +0,1 | 2,6 (23. aşama) |
| Hedef kazanma oranı (rastgele oyuncu) | 1,00 | −0,03 | 0,40 (21. aşama) |

Bantlar oyunun kendi etiketleridir: Easy 1–4, Medium 5–12, Hard 13–19, Expert 20+. Üretilen tepsi hedeften biraz kolay
ya da zor çıkabilir; bölümün etiketi ölçülen oranı gösterir. Bu eğri aşama başına 32 koşuyla ölçüldü (sürüm 2): karıştırma 0,4'ten
2,6'ya çıkarken ortalama oran 0,96'dan 0,43'e düzenli iniyor.

## 3. Aşama nasıl oluşuyor

Daily Puzzle ile aynı kod ([DAILY.md](DAILY.md) §2), kendi seed'leri ve ayarlarıyla:

1. **Resim:** Havuz koşunun seed'iyle karıştırılır; 190 aşama bitmeden resim tekrar gelmez.
2. **Tepsi:** `LevelBaker`, `(seed, stage, deneme)`'den üretilen seed'le 4 aday dener; en çok 2 deneme.
3. **Doğrulama:** Çözücü resmi boşaltmalı **ve** dikkatli oyuncu gerçek kamyon zamanlamasıyla, +1 Slot'suz kazanmalı.
   Doğrulanmamış aşama başlamaz.
4. **Yedek:** Denemeler geçmezse ya da 10 saniye (`timeoutSeconds`) dolarsa resmin yayınlanmış tepsisi oynanır; o da aynı
   kontrolden geçer.

Yalnız **klasik kurallar**: mekanikli resimler atlanır.

Üretim arka plan iş parçacığındadır ve iptal edilebilir. Bir aşama oynanırken sonraki hazırlanır; en çok 2 aşama tutulur.

**Aynı koşu, seed ve aşama hep aynı bölümdür.** Zaman aşımı cihazın hızına bağlı olduğu için aşama başlarken tepsinin
kaynağı (`generated` / `baked`) kayda yazılır; yeniden açılışta aynısı kullanılır. Havuzu, `endless.json`'daki eğriyi ya
da üreticiyi değiştiren bir iş `EndlessAlgorithm.Version`'ı (ve dosyadaki `algorithm`'i) artırmalıdır; süren koşunun o
anki aşaması o zaman değişebilir.

## 4. Retry, devam, bitirme

Bir koşunun bütün aşamaları için 3 retry'ı vardır (`retries`).

| Durum | Sonuç |
|---|---|
| Sandık göndermeden restart ya da çıkış | Bedava |
| Başlanmış aşamada restart, **Retry** ya da **Leave** | 1 retry; aynı aşama baştan. Oynarken çıkış sorusu bunu yazar; sıkışma panelinden geri tuşuyla çıkışta sorulmaz |
| Oyundaki tema menüsünden başka bölüm açmak | Çıkmakla aynı, sorulmaz |
| Retry kalmadı, sıkışıldı | Düğme **End run** olur. Undo ve +1 Slot varsa onlarla sürebilir |
| Retry kalmadan başlanmış aşamayı bırakmak | Koşu biter; çıkış sorusu bunu yazar |
| Aşama geçildi | **Next stage**. Geri tuşu Home'a döner; koşu sonraki aşamada bekler |
| **End run** (sayfada, iki dokunuş) | Koşu biter, sonucu ve en iyi skor kalır |
| Uygulama aşama ortasında kapandı | Aşama baştan başlar, retry gitmez |

Aynı anda tek koşu olur; yenisi ancak eskisi bitince başlar. Güçlendiriciler klasik bölümdekiyle aynıdır.

## 5. Coin

- 1–30. aşamaların her biri **bir kez** 10 coin verir (`rewards`), hangi koşuda ve zorlukta geçilirse geçilsin. Kimliği
  `endless-stage-7`'dir. Bu modun verebileceği toplam 300 coin'dir; ilk aşamaları tekrarlamak kazandırmaz.
- Aşama, en iyi skor ve coin **tek `Save()`** ile yazılır. Aynı sonucun ikinci bildirimi reddedilir.
- Ekonomi kapalıyken (varsayılan) ya da cüzdan doluyken aşama sayılır, coin bekler ve sonraki geçilen aşamada ödenir.
- Endless kazanmaları başarımlara, haftalık görevlere ve bölüm yıldızlarına sayılmaz.

## 6. Kayıt

```json
"endless": { "runs": 3, "run": { "number": 3, "seed": 1234, "stage": 5, "score": 1290, "retries": 2, "source": "generated", "difficulty": null },
  "bestStage": 9, "bestScore": 2800, "paidStage": 9, "last": { "stages": 9, "score": 2800, "difficulty": null },
  "selected": "hard", "bests": [{ "difficulty": "hard", "stage": 4, "score": 1290 }] }
```

Şema 1–9 kayıtlar koşusuz ve skorsuz, şema 10 kayıtlar zorluk seçimsiz okunur. `bestStage` ve `bestScore` Rising koşularınındır. Kaydın boyu koşuyla büyümez.

## 7. Elle doğrulama (Unity)

1. `GameScene` → Play. Home'da **Settings**'in yanında **Endless** görünmeli.
2. Endless → **Start a run**: kısa bir `Preparing...`, sonra `Stage 1 · <resim>` başlangıç ekranı.
3. Aşamayı kazanın → **Next stage** beklemeden açılmalı. Oynarken takılma olup olmadığına bakın (sonraki aşama arka planda
   hazırlanıyor); özellikle eski bir telefonda.
4. Bir sandık gönderip geri tuşuna basın: soru retry'dan söz etmeli. **Leave** → Endless sayfası, retry bir eksik.
5. Play'i durdurup başlatın → **Continue**: aynı resim ve tepsi.
6. Retry'ları bitirip sıkışın: **End run** → sayfada son koşu ve en iyi skor.
7. Continue ile klasik bölüme dönün: ilerleme değişmemiş olmalı.
8. Çentikli ve kısa ekranda sayfanın sığdığına ve sıkışma panelindeki üç düğmenin yazılarına bakın.
