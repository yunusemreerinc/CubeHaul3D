# Daily Puzzle: günlük bulmaca (Görev 51)

Her gün için bir bulmaca. Tamamen **offline**: sunucu yok, ağ isteği yok. Home'daki **Daily Puzzle** düğmesinden
açılır. Klasik bölümlerin yanında, onlardan ayrı bir moddur: hiçbir bölümü tamamlamaz, yıldızlamaz, tema açmaz.

| | |
|---|---|
| **Kurallar (motorsuz)** | `Gameplay/Daily`: `DailyDay`, `DailyAlgorithm`, `DailyPool`, `DailyGenerator`, `DailyService`, `DailyRun`, `DailyLedger`, `DailyTexts` |
| **Resim havuzu** | [`Levels/daily-pool.json`](../Assets/_CubeHaul/Levels/daily-pool.json) (190 resim); `LevelLibrary.asset` → `dailyPool` |
| **Sahne** | `GameSessionDriver.Daily`, `OpenDaily`, `PlayDaily`, `DailyRun`, `DailyFinished`; `HomeView.OpenDaily` |
| **Kayıt** | İlerleme kaydının `daily` alanı, şema 6 ([PROGRESS.md](PROGRESS.md)) |
| **Testler** | `DailyTests` (EditMode + `dotnet test`), `DailySceneTests` (PlayMode) |

## 1. Gün

- Gün kimliği **UTC takvim tarihi**: `yyyy-MM-dd`. Cihazın saat dilimi sonucu değiştirmez; gün herkes için 00:00 UTC'de
  döner (Türkiye'de 03:00).
- Home düğmesi yenilenmeyi yazar: `Dec 24 · next in 5 h 12 min (00:00 UTC)`; kazanılmışsa `Solved · next in …`.
- Bölüm kimliği `daily-2026-12-24`. Hiçbir oyun bölümü `daily-` ile başlamaz (test); yine de katalogda aynı kimlik varsa
  `PlayDaily` reddeder. Yayın manifestine, temalara ve `LevelCatalog`'a girmez.

## 2. Bulmaca nasıl oluşuyor

1. **Resim:** Havuz her turda yeni bir sırayla dağıtılır; bir tur (190 gün) bitmeden hiçbir resim tekrar gelmez.
2. **Seed:** `FNV-1a("cubehaul.daily|v<sürüm>|day|<tarih>|<deneme>") >> 1`.
3. **Tepsi:** Oyunun kendi üreticisi (`LevelBaker`) bu seed'le resme yeni bir tepsi yapar: karıştırma 1,5, hedef kazanma
   oranı 0,65, 4 aday (klasikte 16; telefonda çalıştığı için az).
4. **Doğrulama:** Tepsi ancak iki kontrolden de geçerse kullanılır: açgözlü çözücü resmi boşaltıyor **ve** dikkatli oyuncu
   gerçek kamyon zamanlamasıyla, +1 Slot kullanmadan kazanıyor.
5. **Yedek:** İki deneme de geçmezse (ya da üretici hata verirse) o resmin **yayınlanmış, bake edilmiş tepsisi** günün
   kimliğiyle oynanır; o da aynı kontrolden geçer. Resim bu sürümde yoksa turdaki sonraki resme geçilir.

Aynı algoritma sürümü ve tarih her zaman aynı bölümü verir. `DailyTests` üç tarihi sabit değerlerle kilitliyor. Havuzu,
ayarları ya da üreticiyi değiştiren bir iş `DailyAlgorithm.Version`'ı (ve havuzun `algorithm` alanını) artırmalıdır.

Üretim **arka plan iş parçacığında** yapılır; Home bu sırada `Preparing today's puzzle...` yazar ve hazır olunca
bulmaca kendiliğinden açılır. Oyuncu başka yere giderse bulmaca açılmaz ama hazır kalır.

### Havuz

Her resim 3 ayrı seed'le denendi. Havuza yalnız şunlar girdi: üç tepsi de doğrulandı, dikkatli oyuncu hepsini 1x, 2x ve
3x'te kazandı ve rastgele oyuncunun kazanma oranı hep 0,30–0,95 arasında kaldı. Resimler henüz kilitli temalardan da
gelebilir; oynamak o temayı açmaz.

- **Sürüm 1:** o günkü 396 klasik resimden 190'ı.
- **Sürüm 2:** klasik bölümler 48×48 olunca ([LEVEL_PACK.md §1.6](LEVEL_PACK.md)) havuz yeniden ölçüldü. Eski 190 resmin 113'ü yine
  geçti; düz zemini büyüyen 77'sinin tepsileri çoğunlukla fazla kolaydı. Yerlerine, ölçülen 265 başka resmin geçen 98'inden 77'si
  geldi (elden geldiğince aynı temadan). Henüz oynanmamış günlerin bulmacası değişti; kazanılmış günler, yıldızlar ve coin aynı.

Bir tema rafa kaldırılırsa havuzdaki resimleri atlanır, ama `DailyTests` bunu hata sayar: havuz yeni bir algoritma
sürümüyle güncellenmelidir. Endless ([ENDLESS.md](ENDLESS.md)) aynı havuzu kullanır: havuz değişirse onun ve zorluk bantlarının ([DIFFICULTY_BANDS.md](DIFFICULTY_BANDS.md)) sürümü de artmalıdır.

## 3. Kazanma, ödül ve saat

`DailyLedger` kazanılan her günü en iyi yıldızı ve ödenen coin'iyle tutar (son 400 gün).

| Durum | Sonuç |
|---|---|
| Günün ilk kazanılması | Kaydedilir. Ekonomi açıksa `economy.json` → `rewards.daily` (30 coin) **bir kez** ödenir, aynı kayıtta |
| Aynı gün yeniden | Oynanır, yıldız iyileşebilir; coin yok |
| Oyun açıkken gece yarısı | Oyun **açıldığı günün** kimliğiyle biter ve o güne sayılır; yeni gün Home'da ayrıca bekler |
| Gün kaçırma | Ceza yok: seri, geri sayım ya da kayıp yok |
| Saat geri alındı | O tarihin bulmacası oynanır ve kaydedilir; son kazanılan günden eski olduğu için **coin vermez**. Home bunu yazar. Kayıt bozulmaz |
| Saat ileri alındı | İlerideki günün bulmacası açılır ve öder |
| Restart / Leave | Aynı bulmaca |

**Sınır:** Saat cihazındır ve doğrulanmaz. Saatini ileri alan oyuncu sonraki günlerin ödülünü erken alabilir; sonra
gerçek tarihe dönünce, o ileri tarihe kadar günlük coin almaz (bulmacalar oynanmaya devam eder). Oyun bunu
engelliyormuş gibi davranmaz. Bu yalnız basit tekrarları önler.

Ekonomi varsayılan olarak kapalıdır; o zaman gün yalnız kaydedilir. Ekonomi sonradan açılırsa önceden kazanılan günler
ödeme yapmaz.

Güçlendiriciler, ipucu ve yıldız kuralları klasik bölümdekiyle aynıdır. Kazanma panelinin düğmesi **Back to Home**'dur;
üst çubuğun < ve > düğmeleri pasiftir.

## 4. Elle doğrulama (Unity)

1. `CubeHaul ▸ Setup ▸ Create Game Scene` gerekmez: düğme çalışma anında kurulur, havuz `LevelLibrary.asset`'te bağlıdır.
2. Play → Home'da **Daily Puzzle** düğmesi ve UTC geri sayımı görünmeli. Dokununca kısa bir `Preparing…`, sonra
   `Daily · <gün>` başlığıyla başlangıç ekranı.
3. Restart: aynı resim ve aynı tepsi. Geri → Leave → Home; yeniden açınca yine aynı.
4. Kazanın: `… solved! A new one at 00:00 UTC.` → **Back to Home** → düğmede `Solved · next in …`. Continue klasik
   bölümde kaldığı yerden sürmeli, bölüm sayacı değişmemeli.
5. Bilgisayarın tarihini bir gün geri alın: düğme `… you already won …` yazmalı, bulmaca açılmalı, coin gelmemeli.
6. Ağı kapatıp 2. adımı yineleyin: fark olmamalı.
7. Eski bir telefonda ilk açılışın süresine ve Home düğmelerinin dar/çentikli ekranda taşmadığına bakın.
