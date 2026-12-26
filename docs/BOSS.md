# Boss bölümleri: temanın final bulmacası (Görev 50)

Boss bir savaş değildir; bir temanın **özel final bulmacası**dır: arka arkaya oynanan 2–3 hazır tahta. İlk tahta
temizlenince ikincisi açılır. Her aşamanın kendi tahtası, tepsisi ve slotları vardır ve her aşama başka bir şey ister.
Boss yalnızca **son aşama** da bitince kazanılır; aradaki kazanma yıldız, coin ya da kayıt vermez.

| | |
|---|---|
| **Dosya** | `*.boss.json`, şema v1: [`boss-level.v1.schema.json`](../LevelFormat/boss-level.v1.schema.json) |
| **Geliştirme kataloğu** | [`LevelFormat/bosses/`](../LevelFormat/bosses). Oyunun bölümleri arasında **değil**; yayımlanmadı |
| **Örnek** | [`animals-final.boss.json`](../LevelFormat/bosses/animals-final.boss.json): "The Bear's Winter Store", 2 aşama |
| **Kod** | `BossLevelDefinition`, `BossValidator`, `BossWriter`, `BossCheck`, `BossCatalog` (Levels); `BossRun`, `BossTexts` (Gameplay); `GameSessionDriver.PlayBoss`; `BossView` (UI); `Tools/level-format/src/boss.ts` |
| **Oynamak için** | **CubeHaul ▸ Levels ▸ Play Boss Sample** (kayda dokunmaz) |

## 1. Dosya

```json
{
  "schemaVersion": 1,
  "bossId": "animals-final",
  "themeId": "animals",
  "name": "The Bear's Winter Store",
  "stages": [
    { "goal": "Break the ice and free the fish.", "level": { … bütün bir LevelDefinition … } },
    { "goal": "Find the bear's two keys, then open the honey.", "level": { … } }
  ]
}
```

- `stages`: 2 veya 3. `goal`: oyuncuya söylenen hedef, en çok 80 karakter.
- `level` bağımsız bir bölümdür ve [`LEVEL_FORMAT.md`](LEVEL_FORMAT.md) kurallarının **hepsinden** geçer. Hataları
  `/stages/k/level/…` yoluyla verilir. Desteklenmeyen mekanik birleşimi burada da `MECHANICS_NOT_COMBINABLE` olur:
  boss yeni birleşim açmaz, farklı mekanikler **ayrı aşamalara** konur.

| Kod | Yol | Anlamı |
|---|---|---|
| `BOSS_STAGE_ID` | `/stages/k/level/levelId` | Boss'un ya da başka bir aşamanın id'si |
| `BOSS_STAGE_THEME` | `/stages/k/level/themeId` | Boss'un temasından başka tema |
| `BOSS_STAGE_NEEDS_TRAY` | `/stages/k/level/tray` | Aşama doğrulandığı gibi oynanır: hazır tepsi şart |
| `BOSS_STAGE_MECHANIC` | `/stages/k/level/rules/mechanics` | Taktik bütçeli challenge aşamada desteklenmiyor |
| `BOSS_STAGE_UNSOLVED` | `/stages` | Yalnızca katalog: bir aşamayı `solveGreedy` kazanamıyor |
| `DUPLICATE_LEVEL_ID` | `/bossId`, `/stages/k/level/levelId` | Yalnızca katalog: id bir bölümün ya da başka bir boss'un |

C# ve TypeScript doğrulayıcıları aynı kodları aynı yollarla verir; ortak fixture'lar `LevelFormat/boss-fixtures`
(4 geçerli, 26 geçersiz). `BossCatalog.Load(kaynaklar, alınmışIdler)` hatalı ya da çözülemeyen boss'u listeye **almaz**.

```bash
cd Tools/level-format && npm run validate -- ../../LevelFormat/bosses/animals-final.boss.json
```

## 2. Örnek

| Aşama | Tahta | Strateji | Ölçü |
|---|---|---|---|
| 1 · Frozen Pond | 13×10, 130 küp, yalnız alt kenar açık, 5 slot | **Buz**: balığın çevresi 1, içi 2 katman buzlu. Çevredeki suyu hangi sırayla boşalttığın buzu kırar | rastgele kazanma 0,75 (medium) |
| 2 · Honey Vault | 13×14, 143 küp, dört kenar açık, 5 slot | **Anahtar**: kulaktaki anahtar bal kavanozunu, burundaki anahtar etiketi açar. Bal rengi kasayı erken göndermek slotu kilitler | rastgele kazanma 0,67 (medium) |

Zorluk küp sayısından değil kuraldan gelir: iki tahta da 150 küpün altında. İki aşamayı da `solveGreedy` kazanır; dikkatli
oyuncu ikisini de 1×, 2× ve 3× hızda **yardımsız** kazanır (`BossTests`).

## 3. Oynanış ve politikalar

| Konu | Kural |
|---|---|
| **Aşama geçişi** | Son kamyonlar eve dönünce ekran `FlowScreen.StageCleared` olur. 1,2 sn örtülme, tahta değişimi, 0,8 sn açılma. Tahta her zaman tam örtülüyken değişir; uzun bir kare bile bu adımı atlamaz |
| **Girdi kilidi** | Geçiş bitene kadar kasa, undo, Wild Truck, Shuffle, +1 Slot ve restart hiçbir şey yapmaz (`IsStageChanging`); perde ayrıca bütün dokunuşları alır |
| **Duraklatma** | Duraklatılınca geçiş de durur, kaldığı yerden sürer. Geri tuşu geçişte de "çıkılsın mı" diye sorar |
| **Retry / restart** | Yalnızca **oynanan aşama** baştan başlar; temizlenen aşamalar kalır. Denenip bırakılan aşamanın yardımları silinir, temizlenen aşamaların yardımları kalır |
| **Undo sınırı** | Aşamanın başından geriye gidilemez: yeni aşama yeni oturumdur, undo geçmişi boş başlar |
| **Yardımlar** | Bölüm başına olan haklar (+1 Slot, boosterlar) aşama başınadır. Yıldızlar bütün aşamalardaki yardımların **toplamından** hesaplanır |
| **Önceki / sonraki** | Boss'ta kapalıdır; boss bölüm sırasında değildir |
| **Çıkış, uygulamanın kapanması** | Yarım boss **kaydedilmez**. Çıkınca ya da oyun kapanınca boss 1. aşamadan başlar. Bu arada harcanan coin geri gelmez (normal bölümdeki gibi) |
| **Play again** | Bitmiş boss baştan başlar; daha önce ödenmiş yıldızlar yeniden ödenmez |

### Final ödül transaction'ı

`BossRun.Finish` son aşama kazanılınca **koşu başına bir kez** çalışır:

1. `PlayerProgress.Record(sonuç)`: boss, **kendi id'siyle** tamamlandı sayılır; en iyi yıldızı ve sonuç id'si yazılır.
2. `EconomyService.Reward(bossId, sonuçId)`: yeni yıldızların coin'i, normal bölüm değerleriyle
   ([`ECONOMY.md`](ECONOMY.md) §3). Cüzdan ödenen yıldızları hatırlar.
3. Tek `Save()`: ilerleme ve coin aynı snapshot'ta. Bu kayıttan önce kapanan oyunda ikisi de yoktur, sonra ikisi de vardır.

İkinci bir final çağrısı `false` döner ve hiçbir şey değiştirmez. Aşama id'leri ilerlemeye hiç yazılmaz. Kayıt şeması
**v5 kaldı**. Boss, garajdaki toplam yıldız ve tamamlanan bölüm sayılarına bir bölüm olarak katılır; bölüm listesinin
sayacını, kilitlerini ve "devam et" bölümünü değiştirmez.

Editörden denenen boss (Play Boss Sample) hiçbir şey kaydetmez ve ödemez; panel "Test play: nothing is saved." der.

## 4. Ekran (`BossView`)

- **Başlangıç:** altın **FINAL PUZZLE** rozeti, altında bütün aşamaların hedefleri. Başlık "1/2 · The Bear's Winter Store".
- **Oyunda:** üst çubuğun altında altın "Final · Stage 1/2" hapı.
- **Geçişte:** perde ve kart: "Stage 1 cleared!" / "Next: …", sonra "Stage 2 of 2" ve yeni hedef; altında aşama noktaları.
- **Bitişte:** normal kazanma paneli yerine altın çerçeveli "Final solved!": yıldızlar, nedeni, coin satırı, **Play again**, **Done**.
- **Low kalite ya da azaltılmış hareket:** perde hareketsizdir; geçiş boyunca tahtayı tam örter. Süre aynıdır.
- Normal bölümde hiçbiri görünmez. Sahnede `BossView` yoksa (eski sahne) boss normal kazanma paneliyle biter.

## 5. Yayına almak (bu görevde yapılmadı)

Oyunda boss'a götüren bir menü yok; boss yalnızca geliştirme kataloğundan oynanır. Yayımlamak için içerik planı, temanın
sonunda bir giriş noktası ve açılma kuralı gerekir. Boss ayrı dosyada kaldığı için `published-levels.json`'daki bölüm
hash'leri ve sırası değişmez. Boss, bölüm editörünün **Boss** sekmesinde yapılır, doğrulanır ve denenir (Görev 59, [LEVEL_EDITOR.md](LEVEL_EDITOR.md) §2.5);
oradan yayınlanmaz, dosya olarak kaydedilir.

## 6. Testler

- **EditMode** `BossTests`: aşama kazanıldı ama boss bitmedi, ikinci aşamada tıkanma ve yeniden deneme, iki kez final,
  kayıt ve yeniden açma, geçiş adımları, Low perdesi, yardım toplamı, undo sınırı, katalog ve bağımsız çözülebilirlik.
- **.NET + vitest** `BossFixtureTests` / `boss.test.ts`: ortak fixture'lar, JSON Schema, kanonik biçim.
- **PlayMode** `BossSceneTests` (6): sahnede uçtan uca oynama, girdi kilidi ve duraklatma, ikinci aşamada retry, çıkış ve
  yeniden açma, Low profil geçişi, id çakışması. **CI PlayMode koşmaz**; Unity'de elle çalıştırılır.

## 7. Elle doğrulama

1. **CubeHaul ▸ Setup ▸ Create Game Scene** → Rebuild (sahneye `UI ▸ Boss` eklenir).
2. **CubeHaul ▸ Levels ▸ Play Boss Sample**: rozet ve iki hedef görünmeli. Play'e bas.
3. İlk aşamayı bitir: kazanma paneli **çıkmamalı**, perde kapanıp ikinci tahta açılmalı. Perde varken dokunuş işlememeli.
4. İkinci aşamada bal rengi kasaları erken göndererek tıkan, **Retry**: aynı aşama baştan başlamalı.
5. Bitir: "Final solved!" bir kez çıkmalı. **Play again** 1. aşamadan başlatmalı, **Done** menüye dönmeli.
6. Ayarlardan Low kaliteyi seçip yeniden oyna: perde hareketsiz olmalı.
