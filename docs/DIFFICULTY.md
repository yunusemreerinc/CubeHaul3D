# Zorluk seçimi: Easy, Medium, Hard, Extreme

Her bölüm dört zorlukta oynanıyor: **Easy**, **Medium**, **Hard** ve **Extreme**. Zorluk arttıkça hem tepsi, kenarlar
ve karışıklık sertleşiyor hem de **resmin zemini kalabalıklaşıyor**. Resmin kendisi (rakam, harf, balık…) aynı kalıyor;
çevresi artık tek renk olmuyor.

| Zorluk | Zemin | Tipik ayar |
|---|---|---|
| Easy | Bölümün resmi olduğu gibi (tek renk zemin ya da boşluk) | Tüm kenarlar, `shuffle` 0,2 |
| Medium | 2 renk, çapraz şeritler | Tüm kenarlar ya da yanlar |
| Hard | 3 renk, çapraz bloklar | Yanlar ya da alt kenar |
| Extreme | 5 renk, 2×2'lik bloklardan mozaik | Alt kenar, `shuffle` 2 |

Her zemin rengi ayrı bir kamyon rengi. Zemin kalabalıklaştıkça sıralanacak renk artıyor, rakamın ya da resmin çevresi
karışıklaşıyor.

| Kural | Davranış |
|---|---|
| Zorluk kilidi | Bir zorluk, bir altındaki kazanılınca açılıyor (Easy her zaman açık) |
| Bölüm kilidi | Sonraki bölüm, bu bölümün Easy'si kazanılınca açılıyor. Temalar arası kilit de böyle sayıyor: "2 Animals bölümü" = iki bölümün Easy'si |
| Next | Kazanınca **aynı bölümün bir sonraki zorluğu**; Extreme'den sonra sonraki bölümün Easy'si; temanın son bölümünün Extreme'inden sonra "All themes" |

## 1. Resim (`TierPictures`, motordan bağımsız)

- **Zemin:** Resmin kenar hücrelerinin çoğunun değeri (bir renk ya da boşluk). Örnekler:
  - Rakam ve harflerde koyu lacivert zemin,
  - Fish'te deniz mavisi,
  - Chick'te boşluk.
- **Desen:** Zemin hücreleri zorluğun desenine göre 2, 3 ya da 5 renge bölünüyor. Diğer hücrelere (resmin kendisine)
  dokunulmuyor.
  - Zeminin kendi rengi varsa ilk renk o oluyor; yeni renkler onun açık-koyu tonları ve renk tekerleğinde döndürülmüş
    halleri.
  - Boş zemin yumuşak pastel renklerle dolduruluyor (küp sayısı artıyor).
- **Renk mesafesi:** Yeni renkler resmin renklerinden ve birbirinden en az 60 birim (RGB) uzakta seçiliyor. Yer kalmazsa
  sınır adım adım düşürülüyor.
- **Mozaik:** Bölüm kimliğiyle tohumlanıyor; her seferinde aynı. Bir blok solundakiyle aynı renk olmuyor.

## 2. Veri

- **Bölümün kendi dosyası** (`Levels/Content/…`) olduğu gibi kalıyor ve dört zorluktan biri değil. Şunlar için var:
  - temanın karosu ve resmi,
  - cube-hunt'ın 10 dosyası ve golden testleri,
  - yayın kilidi (`published-levels.json`),
  - zorluklardan önceki kayıtlar.
- **Dört zorluk:** `Levels/Content/Tiers/<bölüm>-<zorluk>.level.json` (ör. `fish-easy`, `cat-extreme`). Toplam 256
  dosya, sıradan birer `LevelDefinition`: o zorluğun resmi, temasının kimliği, bölümün adı, kendi tepsisi.
- **`Levels/difficulties.json`** (`cubehaul.difficulties`): her bölüm için dört dosyanın kimliği, Easy'den başlayarak.

  ```json
  { "level": "cat", "tiers": ["cat-easy", "cat-medium", "cat-hard", "cat-extreme"] }
  ```
- **`Levels/published-tiers.json`:** Zorluk dosyalarının kendi yayın kilidi. Yayınlanmış bir zorluk değişmez.
- **`LevelLibrary.asset`:** Bölümleri (`levels`), zorlukları (`tierLevels`) ve `difficulties`'i tutuyor. Oyun hepsini tek
  bir bölüm listesinde yüklüyor.
- **Tema menüsü:** Zorlukları ayrı karo yapmıyor. `ThemeLayout` onları bölümlerinin temasına ve yerine bağlıyor.

**Yapılması:**

```bash
dotnet run --project Tools/dotnet/CubeHaul.LevelPack -- tiers
```

- **Sıra:** Her bölümün dört zorluğu, kendi resimleriyle Easy'den Extreme'e sırayla üretiliyor; her biri bir alttakinden
  kesin olarak daha zor olmak zorunda.
- **Hedef kazanma oranları** (24 rastgele oyunda): Easy %100 (en az %90), Medium %75, Hard %55, Extreme %35 (%45'in
  altında).
- **Arama:** Her zorluk için yumuşaktan serte ayarlar deneniyor (kenarlar, `shuffle`, slotlar), her ayarla 12 seed.
- **Seçim kuralı:** Seçilen tepsi doğrulanmış (`solveGreedy`) ve hedefe en yakın olan oluyor. Ayrıca **dikkatli oyuncu
  onu oyunun gerçek oturumunda, kamyonların zamanlamasıyla ve ek slot kullanmadan kazanmak zorunda**; kazanamıyorsa
  seçilmiyor.
- **Yeniden çalıştırma:** Dört zorluğu hazır bölümlere dokunulmuyor.
  - `--check`: her dosyanın kendi ayarlarından bayt bayt aynı çıktığını denetliyor.
  - `--rebuild`: hepsini, yayın kiliditleriyle birlikte yeniden yapıyor. Bu yalnızca zorluklar yayınlanmadan önce
    yapılır.

**Yeni bölüm:** Level Editor'ün **Add to catalog**'u ya da bir paket yeni bir bölüm ekleyince `tiers` yeniden çalıştırılır;
yalnızca yeni bölümün dört zorluğu üretilir. O zamana kadar bölüm kendi dosyasıyla tek zorlukta oynanır ve
`DifficultyTests` eksik zorluğu hatırlatır.

**Sonuç:** 64 bölümün hepsinde Easy ≥ %90 > Medium > Hard > Extreme < %45. Kalabalık zemin sayesinde en küçük resimler
(Chick, Scooter, Leaf) de 5 slotla zorlaşıyor.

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
| `IsDone(bölüm)` | Bölümün herhangi bir zorluğu (ya da, zorluklardan önceki bir kayıtta, bölümün kendi dosyası) kazanıldı mı. Zorluklar sırayla açıldığı için bu Easy demek |
| `PlayableOf(i)` | Bölümün kendi dosyası (eski bir kaydın seçili bölümü) → onun Easy'si |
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
  - Bir bölüm, Easy'si açıksa açık görünüyor.
- **Üst çubuk:** Başlık bölümün yerini gösteriyor ("1/8 · Fish"); zorluk çipi oynanan zorluğun adını ve rengini
  gösteriyor (Easy yeşil, Medium sarı, Hard turuncu, Extreme mor; renkler `DifficultyChipColors`).

## 5. Testler

| Test | Nerede | Ne sınar |
|---|---|---|
| `DifficultyTests` (331) | EditMode + `dotnet test` | `difficulties.json` sorunsuz ve okuyup yazınca aynı. Temaların her bölümünün dört zorluğu var, bölümün adı ve temasıyla; her birinin resmi `TierPictures`'ın o zorluk için verdiği resim. **Kalabalık zemin:** Easy resmin aynısı; Medium/Hard/Extreme'de zemin 2/3/5 renk, resmin kendisi aynı, her zorlukta renk sayısı artıyor; yeni renkler birbirinden ayrı, mozaik hep aynı. Her bölümde zorluk kesin olarak artıyor; Easy kolay, Extreme uzman. Her zorluk dosyası okunuyor, `solveGreedy` ile çözülüyor ve ayarlarından bayt bayt aynı yeniden üretiliyor (256 durum). Dikkatli oyuncu oyunun oturumunda hepsini ek slotsuz kazanıyor. Zorluk kilidi güncel. Bozuk `difficulties.json` atmadan okunuyor. **Bölüm resimleri:** `docs/levels`'taki her resim yeniden çiziliyor ve piksel piksel aynı (64 durum); klasörde yalnızca temaların bölümleri ve `README.md` var. **Kurallar:** Easy kazanılınca Medium ve sonraki bölüm açılıyor, Next sırayla Medium, Hard, Extreme ve sonraki bölümün Easy'si; bölümün kendi dosyası dördünden biri değil, Cat cat-easy'den açılıyor; zorluklardan önceki bir kayıt ilerlemesini koruyor ve seçili bölümüne Easy'den dönüyor; üst çubuk zorluğu koruyor |
| `DifficultySceneTests` (2) | **PlayMode** | Tema menüsünde bölüm başına bir karo; karo zorluk sayfasını açıyor (Easy açık, diğerleri kilitli; kilitli olan bir şey yapmıyor; geri düğmesi çalışıyor). Easy oynanıyor, çipte "Easy"; kazanınca Next aynı resmin Medium'unu açıyor, çipte "Medium"; Medium'un resmi Easy'ninkinden daha çok renkli; menüde karonun bir noktası dolu, sonraki bölüm açık. Cat'in sayfası cat-easy … cat-extreme |
| `UnityProjectTests` (değişti) | `dotnet test` | `LevelLibrary.asset` bölümleri, zorlukları ve `difficulties.json`'ı dosya sırasıyla listeliyor |

## 6. Bölüm resimleri (`docs/levels`)

Her bölümün dört zorluğu tek bir PNG'de yan yana: `docs/levels/<bölüm>.png` (ör. `number-0.png`), toplam 64 resim.
`docs/levels/README.md` hepsini temalarına göre sıralıyor; GitHub'da göz atmak için oradan başlanabilir.

- Unity'nin ekran görüntüsü değil, motorsuz önizleme (`LevelPreview.Sheet`): her zorluğun adı, kazanma oranı, boyutu,
  renk ve slot sayısı, açık kenarları (sarı), tahtası (temanın tahta rengiyle) ve tepsideki bütün kasaları.
- Her makinede aynı çiziliyor; `DifficultyTests` resimlerin güncel olduğunu denetliyor.
- Bir bölüm ya da zorluk değişince yeniden çizilir:

  ```bash
  dotnet run --project Tools/dotnet/CubeHaul.LevelPack -- previews
  ```

  `--check` hiçbir şey yazmıyor, yalnızca eskimiş resimleri söylüyor. Artık temalarda olmayan bir bölümün resmi siliniyor.

## 7. Elle doğrulama

1. **CubeHaul ▸ Setup ▸ Open Game Scene** → Play.
2. **Themes** › **Animals** › **Fish** → zorluk sayfası açılmalı; yalnızca Easy açık olmalı.
3. Easy'yi kazanın → **Next** Fish'in Medium'unu açmalı; çipte "Medium" yazmalı.
4. Menüye dönün:
   - Fish'in karosunda bir nokta dolu olmalı.
   - Chick açılmış olmalı.
   - Fish'in sayfasında Medium açık, Hard kilitli olmalı.
