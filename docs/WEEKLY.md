# Haftalık görevler (Görev 54)

Her hafta 2–3 küçük hedef; her biri bir kez coin verir. Offline; sunucu, reklam veya ödeme yok.

| | |
|---|---|
| **Görev havuzu (veri)** | `Gameplay/Weekly/weekly.json`, `LevelLibrary.asset` üzerinden yüklenir |
| **Kurallar (motorsuz)** | `Gameplay/Weekly`: `IsoWeek`, `WeeklyConfig`, `WeeklyAccess`, `WeeklyState`, `WeeklyChallengeService`, `WeeklyTexts` |
| **Sahne** | `GameSessionDriver.Weekly`, `CollectWeekly`; `WeeklyView` (sayfa) |
| **Kayıt** | İlerleme kaydının `weekly` alanı, şema 9 ([PROGRESS.md](PROGRESS.md)) |
| **Testler** | `WeeklyTests` (EditMode + `dotnet test`), `WeeklySceneTests` (PlayMode) |

## 1. Hafta

- ISO 8601 haftası: **Pazartesi 00:00 UTC**'den sonraki Pazartesi 00:00 UTC'ye. Kimliği (`weekId`) `2026-W53` gibi.
- Hafta, perşembesinin yılına aittir. 1 Ocak 2027 `2026-W53`'tedir; 30 Aralık 2024 `2025-W01`'dedir.
- Saat, Daily Puzzle'ınkiyle aynıdır (cihaz saati, UTC). Cihazın saat dilimi haftayı değiştirmez.
- Hafta yalnız **ileri** gider. Saat geri alınırsa kayıttaki en son hafta sürer; görevler sıfırlanmaz, ödül yeniden
  verilmez. Saat ileri alınırsa o hafta açılır ve gerçek tarih oraya gelene kadar kalır.

## 2. Görevlerin seçimi

| ID | Hedef | Coin |
|---|---|---|
| `levels-3` / `levels-6` | 3 / 6 farklı bölüm kazan | 30 / 50 |
| `themes-2` / `themes-3` | 2 / 3 temada bölüm kazan | 30 / 40 |
| `perfect-2` / `perfect-4` | 2 / 4 bölümü booster'sız kazan | 40 / 60 |

Coin değerleri taslaktır.

- Havuz, `weekId`'den üretilen seed ile karıştırılır; sırayla, **her türden en çok bir** görev olmak üzere en çok 3
  görev alınır. Aynı hafta, havuz ve erişim her cihazda aynı görevleri verir.
- Yalnız oyuncunun **o an oynayabildiği** içerikle bitebilen görevler alınır (`WeeklyAccess`): açık temaların bölümleri ve
  açık temaların sayısı. Uymayanın yerine aynı türden uyan bir görev gelir; o da yoksa hafta daha az görevlidir. Tek
  teması açık yeni oyuncu 2 görev alır.
- Editördeki "bütün bölümler açık" test anahtarı seçimi etkilemez.
- Seçilen görevler (hedef ve coin'iyle) **kayda yazılır**. Yeniden açılış, yeni açılan temalar ya da oyun güncellemesi o
  haftanın görevlerini değiştirmez.
- Hiç uygun görev yoksa sayfa bunu yazar; sonraki açılışta yeniden denenir.

## 3. Ne sayılır

Haftanın kazanmaları kayıtta kimlik listesi olarak durur; ilerleme bu listelerin uzunluğudur. Aynı sonucun iki kez
bildirilmesi bu yüzden bir şey değiştirmez.

- Kazanılan bölüm haftada bir kez sayılır. Bir bölümün zorlukları tek bölümdür.
- **Daha önceki haftalarda kazanılmış bir bölümü yeniden kazanmak sayılır.** Yoksa oyunu bitirmiş oyuncu görevleri
  yapamazdı.
- Booster'sız, hiç booster kullanılmamış kazanmadır (3 yıldız, [STARS.md](STARS.md)).
- **Sayılmayanlar:** Daily Puzzle, boss'lar, öğretici, bölüm editörünün denemeleri ve kazanılmayan denemeler.
- **Açık oturum:** Kazanma, bölümün açıldığı haftaya değil **kazanıldığı ana** ait haftaya yazılır. Pazar 23:55'te
  açılıp Pazartesi 00:05'te kazanılan bölüm yeni haftaya sayılır.

## 4. Ödül ve hafta değişimi

- Biten görevin coin'ini oyuncu **Collect** ile alır. Ödülün kalıcı kimliği `weekly-2026-W53-levels-3`'tür ve coin
  işleminin kaynağıdır. İkinci dokunuş ya da yinelenen callback bir şey vermez ve kayda yazmaz.
- Coin ve "alındı" işareti **tek `Save()`** ile yazılır; kazanma ve haftalık ilerleme de öyle. Kayıttan önce oyun
  kapanırsa ikisi birlikte geri gider, sonra bir kez alınır.
- **Biten ama alınmayan ödül kaybolmaz.** Hafta değişince `owed` listesine geçer ve süresiz bekler; sayfada
  `From earlier weeks: 40 coins` satırından alınır.
- Bitmeyen görevler hafta değişince silinir. Kaçırılan haftanın cezası yoktur: bölümlere, yıldızlara ve coin'lere
  dokunulmaz.
- **Cüzdan doluysa** ödül verilmez ve bekler. **Ekonomi kapalıysa** (varsayılan) görevler ve ilerleme görünür, coin
  yazmaz; biten görevlerin ödülü ekonomi açılınca alınabilir.

## 5. Kayıt ve eski kayıtlar

```json
"weekly": { "week": "2026-W53",
  "tasks": [{ "id": "levels-3", "kind": "levels", "target": 3, "coins": 30, "claimed": false }],
  "levels": ["strawberry"], "themes": ["fruits"], "perfect": ["strawberry"],
  "owed": [{ "id": "weekly-2026-W52-themes-2", "coins": 30 }] }
```

Şema 1–8 kayıtlar haftasız okunur ve ilk açılışta içinde bulunulan hafta sıfırdan başlar; geçmiş kazanmaların tarihi
bilinmediği için sayılmaz. Parçaları birbirini tutmayan bir kayıt (bitmemiş ama alınmış görev, gelecek haftadan borç)
bozuk sayılır.

## 6. Görev eklemek

`weekly.json`'daki `pool`'a yeni bir ID ile satır ekleyin; türler `levels`, `themes`, `perfect-levels`. Hatalı dosya hiç
kullanılmaz ve Console'a yazılır. Havuzu değiştirmek gelecek haftaların seçimini değiştirir; açık haftayı değiştirmez.
`WeeklyTests.AWeekAlwaysHasTheSameTasks` seçimi sabitler.

## 7. Ekranda

- **Home → Weekly:** Themes'in yanındaki düğme, altında `1 / 3` ya da `Reward ready`. Dosya yoksa düğme de yok.
- **Sayfa:** Bitiş zamanı, her görevin adı, çubuğu, `2 / 3` / `Done` / `Collected` yazısı ve coin'i; eski haftaların
  ödülü. Durum yalnız renkle anlatılmaz. Geri tuşu ve **Back** Home'a döner.

Sayfa çalışma anında `HomeView` tarafından kurulur; kayıtlı sahne değişmez. Hareketli bir öğesi yoktur.

## 8. Elle doğrulama (Unity)

1. `GameScene`'i açıp Play'e basın. Home'da **Themes**'in yanında **Weekly** görünmeli.
2. Sayfayı açın: 2 ya da 3 görev ve bitiş zamanı. Bir bölüm kazanıp dönün: ilerleme artmalı. Aynı bölümü yeniden
   kazanın: artmamalı.
3. Play'i durdurup yeniden başlatın: aynı görevler ve ilerleme.
4. `GameSessionDriver` → **Economy** açıkken bir görevi bitirip **Collect**'e basın: bakiye bir kez artmalı. Sonra
   kutuyu eski hâline getirin.
5. Cihaz saatini bir hafta ileri alın: yeni görevler gelmeli, alınmamış ödül alttaki satırda durmalı. Bu, kayıttaki
   haftayı da ileri alır; denemeyi yedeklenmiş bir kayıtla yapın.
6. Çentikli ve kısa ekranlarda sayfanın okunduğuna bakın.
