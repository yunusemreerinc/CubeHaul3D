# Günlük giriş ödülü (Görev 52)

Oyuncu her UTC günü Home'dan bir ödül alabilir. **Offline**: sunucu yok, ağ isteği yok. Bildirim, açılır pencere, geri
sayım ve seri cezası da yok.

| | |
|---|---|
| **Kurallar (motorsuz)** | `Gameplay/Gifts`: `RewardCalendar`, `DailyGiftState`, `DailyGiftService`, `GiftCardModel`, `DailyGiftTexts` |
| **Miktarlar** | `Gameplay/Economy/economy.json` → `rewards.calendar` |
| **Sahne** | `GameSessionDriver.Gift`, `CollectGift`, `GiftCollected`; `HomeView.CollectGift`, `DailyGiftCard` |
| **Kayıt** | İlerleme kaydının `gift` alanı, şema 7 ([PROGRESS.md](PROGRESS.md)) |
| **Testler** | `DailyGiftTests` (EditMode + `dotnet test`), `DailyGiftSceneTests` (PlayMode) |

**Ekonomi kapalıyken ödül yoktur.** Ekonomi varsayılan olarak kapalı ([ECONOMY.md](ECONOMY.md) §7); o zaman kart
görünmez ve cüzdana dokunulmaz.

## 1. Takvim

Yedi adımlık döngü: **10, 15, 20, 25, 30, 35, 50** coin (toplam 185). Yedinciden sonra başa döner. Değerler taslaktır,
veriden değişir. Liste tam 7 pozitif tam sayı olmalıdır; değilse ekonomi dosyası reddedilir. `calendar` alanı olmayan
eski bir dosyada ödül yoktur.

## 2. Kurallar

Gün, Daily Puzzle ile aynıdır: UTC tarihi, 00:00 UTC'de değişir (`DailyDay`, [DAILY.md](DAILY.md) §1).

| Durum | Sonuç |
|---|---|
| Yeni gün, **Collect** | O adımın coin'i eklenir, adım bir ilerler, kayıt bir kez yazılır |
| Aynı gün yeniden (çift dokunuş, oyunu kapatıp açma) | Reddedilir, hiçbir şey değişmez |
| Gün atlama | Ceza yok: adım kaldığı yerden sürer, alınmış coin silinmez. Atlanan günün ödülü birikmez |
| Saat geri alındı | Son alınan günden yeni olmayan hiçbir gün ödemez. Kayıt bozulmaz |
| Cüzdan dolu (2,1 milyar) | Reddedilir; gün kullanılmış sayılmaz |

Ödül hiçbir zaman kendiliğinden alınmaz.

### Offline sınırı

Saat cihazındır ve doğrulanamaz. Saatini ileri alan oyuncu ileriki günlerin ödülünü erken alabilir. Sonra gerçek tarihe
dönünce, aldığı en ileri güne kadar yeni ödül alamaz: saatini bir yıl ileri alıp ödül alan, bir yıl bekler ya da saatini
ileride tutar. Oyun bunu engelliyormuş gibi davranmaz; kesin çözüm sunucu saati ister.

## 3. Kayıt ve işlem sınırı

```json
"gift": { "lastDay": "2026-12-25", "step": 1, "lastGrantId": "gift-2026-12-25" }
```

- `step`: sıradaki adım (0–6). `lastGrantId`: son ödülün kimliği, coin işleminin kaynağıyla (`CoinTransaction.Source`)
  aynı. Günler yalnız ileri gittiği için kimlik tekrarlanmaz.
- Coin ve `gift` **aynı `PlayerProgress`'te** birlikte değişir ve tek `Save()` ile, tek atomik dosyada yazılır.
- **Kaydetme başarısız olursa** ikisi bellekte birlikte bekler; kart `Collected, but not saved yet.` yazar, ikinci ödül
  verilmez. Sonraki kayıt ya da Home'un sonraki açılışı ikisini birlikte yazar.
- **O arada oyun kapanırsa** ikisi birlikte kaybolur; aynı gün ödül yeniden, bir kez alınabilir.
- Birbirini tutmayan alanlar (ör. gün ile kimlik) kaydı geçersiz kılar, yedek kullanılır. Şema 1–6 kayıtlar "hiç
  alınmamış" olarak kayıpsız okunur.

## 4. Home kartı

Başlığın üstünde: `Daily gift · 3 of 7`, `Today: 20 coins`, yedi adım çubuğu ve **Collect**. Alınınca düğme pasif
**Collected** olur ve satır yalnız tarihi yazar: `Next: Dec 26, 00:00 UTC`. Alınan adım dolu ve kalın, sıradaki adım
geniş çizilir; durum yalnız renkle anlatılmaz.

## 5. Elle doğrulama (Unity)

1. `GameScene` → `Game Loop` → `GameSessionDriver` → **Economy** kutusunu açın. Sahneyi yeniden kurmak gerekmez.
2. Play → Home'un üstünde kart görünmeli. **Collect**'e hızlıca iki kez dokunun: coin bir kez gelmeli.
3. Play'i durdurup yeniden başlatın: kart `Collected` olmalı.
4. Bilgisayarın tarihini bir gün ileri alın: sıradaki adım alınabilmeli. Tarihi geri alın: kart `Collected` kalmalı.
5. **Economy** kutusunu kapatın: kart görünmemeli. Kutuyu eski hâline getirin.
6. Kartın çentikli ve kısa ekranlarda başlığa ya da çentiğe binmediğine bakın.
