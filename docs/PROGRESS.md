# Seviye kataloğu ve oyuncu ilerlemesi (Görev 19)

cube-hunt'ta kayıt yok: önceki/sonraki düğmeleri serbest, her açılış birinci bölümden başlıyor. CubeHaul3D'de
bölümler sabit bir sırayla listeleniyor. Oyuncunun ilerlemesi sürümlü bir yerel dosyada tutuluyor. Oyun kapanıp
açıldığında oyuncu kaldığı yerden devam ediyor.

Görev 20'den beri bölümler temalara ayrılıyor; kilit ve gezinme tema içinde işliyor ([THEMES.md](THEMES.md)).
Aşağıdaki kurallar temasız (tek liste) kullanım için geçerli. Kayıt biçimi değişmedi.

## 1. Parçalar

| Katman | Sınıf | Görev |
|---|---|---|
| Gameplay (motordan bağımsız) | `LevelCatalog` | Bölümler yayın sırasıyla. Her biri için tema (`themeId`), kimlik (`levelId`), sıra numarası (1'den), kilit, tamamlanma ve bir sonraki bölüm. Ayrıca açılışta açılacak bölüm (`ResumeIndex`), seçim, kazanma (`Complete`) ve üst çubuğun açık bölümler arasında gezinmesi (`Browse`) |
| Gameplay | `PlayerProgress` | Seçili bölüm ve tamamlanan bölümler; hepsi **bölüm kimliğiyle**, sırayla değil |
| Gameplay | `ProgressCodec` | Kaydın metni: sürümlü JSON ve sağlama toplamı (checksum) |
| Gameplay | `ProgressStore`, `IProgressStorage` | Yükleme ve kaydetme. Bozuk kayıtta önce yedeğe, o da okunamazsa temiz başlangıca dönüyor. Kullanılamayan kayıt kenara kopyalanıyor |
| Gameplay | `FileProgressStorage`, `MemoryProgressStorage` | Dosya (oyun) ve bellek (testler, araçlar) |
| Levels | `PublishedLevels` | Yayınlanan bölümlerin sırası, teması ve içerik özeti (SHA-256); `Levels/published-levels.json` |
| Presentation | `GameSessionDriver` | Açılışta kaldığı bölümü yüklüyor. Seçilen bölümü ve kazanılan bölümü anında kaydediyor. Üst çubuk için `BrowseLevel` ve `CanBrowse` |
| UI | `SessionControls` | Üst çubuktaki < ve > yalnızca açık bölümlere gidiyor; gidecek açık bölüm yoksa pasif |
| Editor | `ProgressMenu` | **CubeHaul ▸ Progress ▸ Show Saved Progress / Reset Saved Progress / Open Save Folder** |

## 2. Bölümler çalışma anında yükleniyor, üretilmiyor

- Bölümler `LevelLibrary` asset'inden `TextAsset` JSON olarak çalışma anında okunuyor (`LevelRepository`).
- Her bölüm dosyasında resim, tepsi ve slot sayısı hazır (bake edilmiş). Oyun bir bölümü hiçbir zaman seed'den üretmiyor
  (tek istisna katalog dışındaki günlük bulmaca, [DAILY.md](DAILY.md)):
  - Tepsisi olmayan bir bölüm oynanamıyor; `CreateGame` hata veriyor.
  - Her açılışta aynı bölümler aynı sırayla geliyor.
- **Yayın kilidi:** `Levels/published-levels.json` yayınlanan her bölümün sırasını, temasını ve içeriğinin SHA-256
  özetini tutuyor. `PublishedLevelsTests` şunlarda düşüyor:
  - yayınlanmış bir bölüm yer değiştirirse,
  - içeriği değişirse,
  - teması değişirse,
  - kaybolursa,
  - araya yeni bölüm girerse.
- **Yeni bölüm eklemek:** Yeni bölümler sona ekleniyor ve şu komutla yayınlanıyor. Komut yalnızca yeni girdileri
  ekliyor, yayınlanmış girdilere dokunmuyor.

  ```bash
  cd Tools/dotnet && CUBEHAUL_UPDATE_LEVEL_LOCK=1 dotnet test CubeHaul.Tests --filter PublishedLevelsTests
  ```

## 3. Kilit ve devam kuralları

- **Kilit:**
  - İlk bölüm her zaman açık.
  - Bir bölüm, kendinden önceki tamamlanınca açılıyor.
  - Tamamlanan bölüm açık kalıyor.
- **Kazanınca:** Bölüm tamamlanıyor ve bir sonraki açılıyor. Sonraki bölüm seçili bölüm oluyor (sonuncudan sonra
  birincisi), kayıt hemen yazılıyor. Oyuncu "Next level"a basmadan oyunu kapatsa da bir sonraki açılış yeni bölümde
  oluyor.
- **Açılış (`ResumeIndex`):**
  - Seçili bölüm bu sürümde varsa ve açıksa, o bölüm.
  - Yoksa, açık ve tamamlanmamış ilk bölüm.
  - Hepsi tamamlandıysa birinci bölüm.
- **Üst çubuk:** < ve > yalnızca açık bölümlere gidiyor ve listenin başına/sonuna sarıyor. Kazanma panelindeki
  "Next level" bir sonraki bölüme gidiyor; o bölüm kazanınca açılmış oluyor.
- **Unlock All Levels:** `GameSessionDriver`'daki seçenek, test ve bölüm tasarımı için bütün bölümleri açıyor. Bu
  durum kaydedilmiyor.

## 4. Kayıt dosyası

Oyun sahnesi (`GameSessionDriver.SaveProgress`, sahne kurucusu açıyor) kaydı
`Application.persistentDataPath/progress.json`'a yazıyor. Bu klasör uygulama güncellemelerinde korunuyor.

```json
{
  "format": "cubehaul.progress",
  "schemaVersion": 11,
  "selectedLevelId": "mushroom",
  "completedLevelIds": ["strawberry"],
  "tutorialVersion": 1,
  "bestStars": { "strawberry": 3 },
  "resultSequence": 1,
  "wallet": { "balance": 145, "transactionSequence": 2, "starterGranted": true, "rewardedStars": { "strawberry": 3 } },
  "garage": { "ownedSkinIds": ["mini"], "selectedSkinId": "mini" },
  "daily": { "2026-12-24": { "stars": 3, "coins": 30 } },
  "gift": { "lastDay": "2026-12-25", "step": 1, "lastGrantId": "gift-2026-12-25" },
  "achievements": { "levels-1": { "version": 1, "paid": true } },
  "weekly": { "week": "2026-W52",
    "tasks": [{ "id": "levels-3", "kind": "levels", "target": 3, "coins": 30, "claimed": false }],
    "levels": ["strawberry"], "themes": ["fruits"], "perfect": ["strawberry"], "owed": [] },
  "endless": { "runs": 3, "run": { "number": 3, "seed": 1234, "stage": 5, "score": 1290, "retries": 2, "source": "generated", "difficulty": "hard" },
    "bestStage": 9, "bestScore": 2800, "paidStage": 9, "last": { "stages": 9, "score": 2800, "difficulty": null },
    "selected": "hard", "bests": [{ "difficulty": "hard", "stage": 4, "score": 1290 }] },
  "checksum": "…"
}
```

- **Sürüm:** `schemaVersion`.
  - Daha eski bir sürüm okunurken yeni biçime taşınıyor (göç). Şema 2 (Görev 31) `tutorialVersion`'ı ekledi:
    öğreticinin bitirildiği ya da atlandığı sürüm, 0 = henüz değil ([TUTORIAL.md](TUTORIAL.md)). Şema 1 kayıt
    `tutorialVersion = 0` olarak okunuyor.
  - Şema 3 (Görev 36) `bestStars` (bölüm kimliği → en iyi 1–3 yıldız) ve `resultSequence`'ı (kaydedilen sonuç
    sayısı) ekledi ([STARS.md](STARS.md)). Şema 1–2 kayıtların tamamlanan bölümleri kayıpsız korunuyor; ölçülmemiş
    oldukları için 1 yıldızlık açık legacy durumunda görünüyorlar (asla 3 değil).
  - Şema 4 (Görev 37) coin cüzdanını (`wallet`: bakiye, işlem sayacı, başlangıç coin'i verildi mi, ödenmiş yıldızlar)
    ekledi ([ECONOMY.md](ECONOMY.md)). Coin ve ilerleme aynı snapshot'ta yazılıyor. Şema 1–3 kayıtlar boş cüzdanla
    okunuyor; önceden kazanılan bölümler sonradan coin üretmiyor.
  - Şema 5 (Görev 38) kamyon skinlerini (`garage`: açılan skin id'leri ve seçili skin) ekledi
    ([TRUCK_SKINS.md](TRUCK_SKINS.md)). Coin ile alınan skin ve ödenen coin aynı snapshot'ta yazılıyor. Şema 1–4 kayıtlar
    boş garajla (varsayılan kamyon) okunuyor.
  - Şema 6 (Görev 51) kazanılan günlük bulmacaları (`daily`: UTC tarihi → en iyi yıldız ve ödenen coin, eskiden yeniye)
    ekledi ([DAILY.md](DAILY.md)). `completedLevelIds` ve `bestStars`'a girmiyorlar. Şema 1–5 kayıtlar kazanılmış gün
    olmadan okunuyor.
  - Şema 7 (Görev 52) günlük giriş ödülünü (`gift`: son alınan gün, sıradaki adım, son ödülün kimliği) ekledi
    ([DAILY_GIFT.md](DAILY_GIFT.md)). Coin'iyle aynı snapshot'ta yazılıyor. Şema 1–6 kayıtlar hiç alınmamış olarak
    okunuyor.
  - Şema 8 (Görev 53) açılan başarımları (`achievements`: ID, açıldığı sürüm, coin'i verildi mi) ekledi
    ([ACHIEVEMENTS.md](ACHIEVEMENTS.md)). Şema 1–7 kayıtlar başarımsız okunuyor; bilinen kazanmaların hak ettikleri oyun
    açılınca açılıyor.
  - Şema 9 (Görev 54) haftalık görevleri (`weekly`: hafta, seçilen görevler, o hafta kazanılanlar, eski haftalardan
    bekleyen ödüller) ekledi ([WEEKLY.md](WEEKLY.md)). Şema 1–8 kayıtlar haftasız okunuyor.
  - Şema 10 (Görev 55) Endless modunu (`endless`: süren koşu, en iyi aşama ve puan, coin'i ödenen aşama, son koşunun
    sonucu) ekledi ([ENDLESS.md](ENDLESS.md)). Şema 1–9 kayıtlar koşusuz okunuyor.
  - Şema 11 (Görev 56) `endless`'a seçilen zorluğu (`selected`), koşuların zorluğunu (`difficulty`) ve her zorluğun en
    iyisini (`bests`) ekledi ([DIFFICULTY_BANDS.md](DIFFICULTY_BANDS.md)). Şema 10'daki koşu ve skorlar olduğu gibi kalıyor. Bir
    sonraki kayıt şema 11 yazıyor.
  - Daha yeni bir oyunun kaydı kullanılmıyor, kenara kopyalanıyor.
- **Sağlama toplamı:** Şema sürümü, seçili bölüm, tamamlananlar, (şema 2'den itibaren) öğretici sürümü ve (şema 3'ten
  itibaren) en iyi yıldızlar ile sonuç sayısı, (şema 4'ten itibaren) cüzdan, (şema 5'ten itibaren) garaj,
  (şema 6'dan itibaren) günlük bulmacalar, (şema 7'den itibaren) günlük ödül, (şema 8'den itibaren) başarımlar, (şema 9'dan itibaren) haftalık görevler ve (şema 10'dan itibaren) Endless
  üzerinden FNV-1a (32 bit). Eski şemaların sağlama toplamı değişmedi. Yarım kalmış ya da
  elle değiştirilmiş kayıt tanınıyor; bir kısmı bile kullanılmıyor.
- **Güvenli yazma (Görev 29, [SAVE_RELIABILITY.md](SAVE_RELIABILITY.md)):**
  1. Yeni metin önce `progress.json.tmp`'ye tam olarak yazılıyor, diske yazdırılıyor ve geri okunuyor.
  2. Mevcut kayıt geçerliyse `progress.json.bak` oluyor; geçersizse `.unreadable` oluyor ve yedek değişmiyor.
  3. Yeni metin yeniden adlandırmayla `progress.json`'ın yerine geçiyor.

  Yazma hangi anda kesilirse kesilsin son geçerli kayıt (ya da yeni kayıt) okunabiliyor.
- **Güvenli okuma (`ProgressStore.Load`):**
  1. Önce `progress.json` deneniyor, olmazsa tamamı yazılmış ama yerine geçememiş bir `.tmp`, olmazsa bir önceki
     kayıt (`.bak`).
  2. Hiçbiri okunamazsa temiz başlangıç yapılıyor.
  3. Kullanılamayan kayıt üstüne yazılmadan önce `progress.json.unreadable` olarak saklanıyor.

  Oyun hiçbir durumda durmuyor; Console'a bir uyarı düşüyor.
- **Testler ve araçlar:** `GameSceneComposer` ile kurulan sahneler (PlayMode testleri) varsayılan olarak bellekte
  çalışıyor; oyuncunun kaydına dokunmuyor. Testler kendi geçici dosyalarını kullanıyor.

## 5. Yeni bölümler ve eski kayıtlar

İlerleme bölüm kimliğiyle tutulduğu için eski kayıt bozulmuyor:

- **Sona eklenen bölümler:** Eski kayıt aynen geçerli. Tüm eski bölümleri bitirmiş oyuncuda yeni ilk bölüm açılıyor
  ve oyun orada açılıyor.
- **Araya giren bölüm** (yayından önce bir tasarım değişikliği): Tamamlananlar kimlikleriyle yerinde kalıyor. Araya
  giren bölüm, öncesindeki bölüm tamamlanmışsa açık oluyor.
- **Çıkarılan bölüm:** Tamamlanma bilgisi kayıtta saklanıyor (bölüm geri gelirse yine tamamlanmış görünüyor).
  Diğerleri etkilenmiyor.
- **Seçili bölüm artık yoksa ya da kilitliyse:** Açık ve tamamlanmamış ilk bölüm açılıyor.

**Boss (Görev 50):** tamamlanan boss `completed` ve `stars` alanlarına `bossId` ile yazılır; aşama id'leri hiç yazılmaz,
yarım boss kaydedilmez, şema değişmez. Katalogda olmayan id'ler gibi bölüm sayacını ve kilitleri etkilemez
([BOSS.md](BOSS.md) §3).

## 6. Testler

| Test | Nerede | Ne sınar |
|---|---|---|
| `ProgressTests` (22) | EditMode + `dotnet test` | Kaydın metni sürümü ve checksum'ıyla gidip geliyor (tırnaklı ve Türkçe karakterli kimlikler dahil). 10 bozuk kayıt türü tanınıyor; elle değiştirilen ya da her uzunlukta kesilmiş kayıt okunmuyor; yeni sürümün kaydı kullanılmıyor. Kayıt yoksa yeni oyuncu. Bozuk kayıtta önceki kayıt kullanılıyor ve bozuk dosya kenara alınıyor; ikisi de okunamazsa temiz başlangıç. Gerçek dosyalarla: iki bölüm oynanıp kaydediliyor, yeni bir depo ile açılınca 3. bölümde; yarıda kalan yazma yok sayılıyor; bozuk kayıtta yedekten bir bölüm geri. Katalog: tema, kimlik, numara, kilit, tamamlanma ve sonraki bölüm. Yeni oyuncuda yalnızca 1. bölüm açık, kazanınca sonraki açılıyor. Üst çubuk yalnızca açık bölümlerde geziyor. Açılış kuralları. **Kabul:** sona iki bölüm eklenince, araya bir bölüm girince ve bir bölüm çıkarılınca eski kayıt bozulmuyor |
| `SaveReliabilityTests` (12) | EditMode + `dotnet test` | Görev 29: yazmanın her adımında kesinti, disk dolu, izin hatası, sürüm 1 kayıtları, tek yazıcı ([SAVE_RELIABILITY.md](SAVE_RELIABILITY.md)) |
| `PublishedLevelsTests` (3) | EditMode + `dotnet test` | Bölümler bake edilmiş; iki kez okununca aynı içerik ve aynı tepsi. Tepsisi olmayan bölüm oynanmıyor. Yayın kilidi tutuyor; yer değiştiren, değişen, kaybolan, araya giren bölüm ve tema değişikliği yakalanıyor |
| `ProgressSceneTests` (3) | **PlayMode** | **Kabul:** sahnede 1. bölüm kazanılınca kayıt yazılıyor. Sahne aynı kayıt dosyasıyla yeniden kurulunca ("kapanıp açılınca") oyun kendiliğinden 2. bölümde, başlangıç ekranında açılıyor; 1. bölüm tamamlanmış, 3. bölüm kilitli. Geri dönülen bölüm hatırlanıyor. Üst çubuk kilitli bölüme gitmiyor, Unlock All ile gidiyor. Bozuk kayıtla oyun 1. bölümden başlıyor, bozuk dosya kenarda, yerine sağlam kayıt yazılıyor |
| `GameFlowSceneTests.TheTopBarGoesRoundTheLevels` (değişti) | **PlayMode** | Unlock All açık; üst çubuk temanın bölümlerini sarıyor (Görev 20: temalar, [THEMES.md](THEMES.md)) |

## 7. Elle doğrulama

1. **CubeHaul ▸ Setup ▸ Create Game Scene** → **Rebuild** (sahnede kayıt açık olur), `GameScene.unity`'yi commit edin.
2. **CubeHaul ▸ Progress ▸ Reset Saved Progress** ile yeni oyuncu olarak başlayın. Play:
   - Strawberry açılmalı.
   - Üst çubuktaki > pasif olmalı.
3. Bölümü kazanın, "Next level"a basmadan Play'i durdurun. Yeniden Play: oyun Mushroom'da, başlangıç ekranında
   açılmalı.
4. **CubeHaul ▸ Progress ▸ Show Saved Progress** Console'a kaydı yazar: `Loaded; selected mushroom, completed [strawberry]`.
