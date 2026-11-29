# Zorluk seçimi: Easy, Medium, Hard, Extreme

Her bölüm dört zorlukta oynanıyor: **Easy**, **Medium**, **Hard** ve **Extreme**. Dördünde de resim aynı; tepsi,
kenarlar ve slotlar değişiyor.

| Kural | Davranış |
|---|---|
| Zorluk kilidi | Bir zorluk, bir altındaki kazanılınca açılıyor (Easy her zaman açık) |
| Bölüm kilidi | Sonraki bölüm, bu bölümün Easy'si kazanılınca açılıyor. Temalar arası kilit de böyle sayıyor: "2 Animals bölümü" = iki bölümün Easy'si |
| Next | Kazanınca **aynı bölümün bir sonraki zorluğu**; Extreme'den sonra sonraki bölümün Easy'si; temanın son bölümünün Extreme'inden sonra "All themes" |

## 1. Veri

- **Bölümün kendi dosyası** (`Levels/Content/…`) olduğu gibi kalıyor. Etiketine en yakın zorluk o oluyor: Easy etiketli
  Fish'in dosyası Easy'si, Expert etiketli Cat'in dosyası Extreme'i.

  Bu sayede şunlar korunuyor:
  - cube-hunt'ın 10 dosyası ve golden testleri,
  - yayın kilidi (`published-levels.json`),
  - eski kayıtlar.
- **Diğer üç zorluk:** `Levels/Content/Tiers/<bölüm>-<zorluk>.level.json` (ör. `fish-medium`, `cat-easy`). Toplam 192
  dosya, sıradan birer `LevelDefinition`: bölümün resmi, temasının kimliği ve adı, kendi tepsisi.
- **`Levels/difficulties.json`** (`cubehaul.difficulties`): her bölüm için dört dosyanın kimliği, Easy'den başlayarak.

  ```json
  { "level": "cat", "tiers": ["cat-easy", "cat-medium", "cat-hard", "cat"] }
  ```
- **`Levels/published-tiers.json`:** Zorluk dosyalarının kendi yayın kilidi, bölümlerinkiyle aynı biçimde. Yayınlanmış
  bir zorluk değişmez.
- **`LevelLibrary.asset`:** Bölümleri (`levels`), zorlukları (`tierLevels`) ve `difficulties`'i tutuyor. Oyun hepsini tek
  bir bölüm listesinde yüklüyor.
- **Tema menüsü:** Zorlukları ayrı karo yapmıyor. `ThemeLayout` onları bölümlerinin temasına ve yerine bağlıyor.

## 2. Zorlukların yapılması

```bash
dotnet run --project Tools/dotnet/CubeHaul.LevelPack -- tiers
```

Her bölüm için eksik üç zorluk aynı resimden üretiliyor. Bölümün kendi zorluğundan dışarı doğru gidiliyor; her zorluk,
yanındaki hazır zorluktan kesin olarak daha kolay ya da daha zor olmak zorunda.

**Hedef kazanma oranları** (24 rastgele oyunda):

| Zorluk | Hedef | Etiket aralığı |
|---|---|---|
| Easy | %100 | ≥ %90 |
| Medium | %75 | %65–90 |
| Hard | %55 | %45–65 |
| Extreme | %35 | < %45 |

**Ayar arama:** Her zorluk için önce yumuşak ayarlar deneniyor, sonra sertleri:

| Zorluk | Kenar | `shuffle` | Slot |
|---|---|---|---|
| Easy | tüm kenarlar | 0,2 | 5 |
| Extreme | alt kenar | 2+ | 5 → 4 → 3 |

Her ayarla 12 seed deneniyor. Seçilen tepsi doğrulanmış (`solveGreedy`), hedefe en yakın tepsi oluyor.

**Küçük resimler:** Chick, Scooter ve Leaf'te neredeyse her rastgele oyun kazanılıyor. Bunlarda Medium'dan itibaren
1–2 slot gerekti. +1 Slot desteği her zaman olduğu gibi kullanılabilir.

**Yeniden çalıştırma:** Dört zorluğu hazır olan bölümlere dokunulmuyor. `--check` ile her zorluk dosyasının kendi
ayarlarından bayt bayt aynı çıktığı da denetleniyor. Yeni dosyalar yayın kilidinin sonuna, `difficulties.json`'a ve
`LevelLibrary.asset`'e ekleniyor.

**Yeni bölüm:** Level Editor'ün **Add to catalog**'u ya da bir paket yeni bir bölüm ekleyince `tiers` yeniden çalıştırılır;
yalnızca yeni bölümün üç zorluğu üretilir. O zamana kadar bölüm tek zorlukla oynanır ve `DifficultyTests` eksik
zorluğu hatırlatır.

**Sonuç:** 64 bölümün hepsinde Easy ≥ %90 > Medium > Hard > Extreme < %45. Medium ve Hard'ın birkaç küçük resimde etiket
aralığının dışında kalması kabul edildi (sıra yine kesin); testler bunu sınırlıyor (en çok 6 bölüm).

## 3. Kurallar (motordan bağımsız)

**`ThemeLayout`** (`difficulties` ile):
- `BaseOf`: bir zorluğun bölümü.
- `TierOf`: 0 Easy … 3 Extreme.
- `TierLevel(bölüm, zorluk)`.
- `HasTiers`, `IsVariant`.
- Zorluklar bölümlerinin teması ve yerinde. `LevelsOf` yalnızca temaların bölümlerini veriyor (karolar).

**`LevelCatalog`:**

| Kural | Ne yapar |
|---|---|
| `IsDone(bölüm)` | Bölümün herhangi bir zorluğu kazanıldı mı. Zorluklar sırayla açıldığı için bu Easy demek; zorluklardan önceki bir kayıt yalnızca bölümün kendi dosyasını kazanmış olabilir, o da sayılır |
| `IsUnlocked(i)` | Kazanılmış zorluk açık. Değilse önce bölüm açık olmalı (tema açık ve önceki bölüm `IsDone`, ya da bölüm `IsDone`), sonra bir alttaki zorluk kazanılmış olmalı |
| `NextAfter(i)` | Bir sonraki zorluk, yoksa sonraki bölümün Easy'si (`TierStart`), yoksa -1 |
| `Complete(i)` | `NextAfter`'ı seçili yapıyor |
| `CompletedIn(tema)` | `IsDone` bölümleri sayıyor; temalar arası kilit için |
| `Browse` | Üst çubuk başka bölüme geçerken aynı zorlukta kalıyor, kilitliyse açık olan en yakın alt zorluğa iniyor |
| `TiersDone(bölüm)` | Kazanılan zorluk sayısı (karodaki noktalar) |

**Zorluklar yüklenmediğinde** (`difficulties` yok; testlerin çoğu böyle) davranış eskisiyle birebir aynı.

## 4. Arayüz

- **Tema menüsü:** Bir bölümün karosu artık o bölümün **zorluk sayfasını** açıyor. Sayfada:
  - üstte bölümün resmi,
  - altında Easy, Medium, Hard ve Extreme düğmeleri: kendi renklerinde, kilitliyse gri ve kilitli, kazanıldıysa tikli.

  Kilitli zorluk hiçbir şey yapmıyor; geri düğmesi temanın bölümlerine dönüyor.
- **Karolar:**
  - Altlarında dört nokta: kazanılan zorluk kadar dolu.
  - Bir bölüm, Easy'si açıksa açık görünüyor. Bölümün kendi dosyası daha zor bir zorluk olabilir (ör. Cat).
- **Üst çubuk:** Başlık bölümün yerini gösteriyor ("1/8 · Fish"); zorluk çipi oynanan zorluğun adını ve rengini
  gösteriyor (Easy yeşil, Medium sarı, Hard turuncu, Extreme mor; renkler `DifficultyChipColors`).

## 5. Testler

| Test | Nerede | Ne sınar |
|---|---|---|
| `DifficultyTests` (200) | EditMode + `dotnet test` | `difficulties.json` sorunsuz ve okuyup yazınca aynı. Temaların her bölümünün dört zorluğu var; diğer üçü bölümün resmi, adı ve temasıyla. Her bölümde zorluk kesin olarak artıyor; Easy kolay, Extreme uzman. Her zorluk dosyası okunuyor, `solveGreedy` ile çözülüyor ve ayarlarından bayt bayt aynı yeniden üretiliyor (192 durum). Dikkatli oyuncu oyunun oturumunda hepsini ek slotsuz kazanıyor. Zorluk kilidi güncel. Bozuk `difficulties.json` atmadan okunuyor. **Kurallar:** Easy kazanılınca Medium ve sonraki bölüm açılıyor, Next sırayla Medium, Hard, Extreme ve sonraki bölümün Easy'si; Cat'in kendi dosyası Extreme'i, Cat Easy'den açılıyor; zorluklardan önceki bir kayıt ilerlemesini koruyor; üst çubuk zorluğu koruyor |
| `DifficultySceneTests` (2) | **PlayMode** | Tema menüsünde bölüm başına bir karo; karo zorluk sayfasını açıyor (Easy açık, diğerleri kilitli; kilitli olan bir şey yapmıyor; geri düğmesi çalışıyor). Easy oynanıyor, çipte "Easy"; kazanınca Next aynı resmin Medium'unu açıyor, çipte "Medium"; menüde karonun bir noktası dolu, sonraki bölüm açık. Cat'in sayfası cat-easy'den başlıyor |
| `UnityProjectTests` (değişti) | `dotnet test` | `LevelLibrary.asset` bölümleri, zorlukları ve `difficulties.json`'ı dosya sırasıyla listeliyor |

## 6. Elle doğrulama

1. **CubeHaul ▸ Setup ▸ Open Game Scene** → Play.
2. **Themes** › **Animals** › **Fish** → zorluk sayfası açılmalı; yalnızca Easy açık olmalı.
3. Easy'yi kazanın → **Next** Fish'in Medium'unu açmalı; çipte "Medium" yazmalı.
4. Menüye dönün:
   - Fish'in karosunda bir nokta dolu olmalı.
   - Chick açılmış olmalı.
   - Fish'in sayfasında Medium açık, Hard kilitli olmalı.
