# Zorluk seçimi: Very Easy, Easy, Medium, Hard, Extreme

> Bu sayfa oyunun kendi bölümlerinin beş **sabit** zorluğunu anlatır. Endless koşusu için seçilen, seed'den üretilen zorluklar
> ayrıdır: [DIFFICULTY_BANDS.md](DIFFICULTY_BANDS.md) (Görev 56).

Her bölüm beş zorlukta oynanıyor: **Very Easy**, **Easy**, **Medium**, **Hard** ve **Extreme**. Zorluk arttıkça hem tepsi, kenarlar
ve karışıklık sertleşiyor hem de **resmin zemini kalabalıklaşıyor**. Resmin kendisi (rakam, harf, balık…) aynı kalıyor;
çevresi artık tek renk olmuyor.

| Zorluk | Zemin | Tipik ayar |
|---|---|---|
| Very Easy | Bölümün resmi olduğu gibi (tek renk zemin ya da boşluk) | Tüm kenarlar, `shuffle` 0,2 |
| Easy | 2 renk, çapraz şeritler | Tüm kenarlar ya da yanlar, `shuffle` 0,4–1 |
| Medium | 3 renk, çapraz bloklar | Yanlar, `shuffle` 1 |
| Hard | 5 renk, 2×2'lik bloklardan mozaik | Alt kenar, `shuffle` 1,5–2 |
| Extreme | 7 renk, hücre hücre mozaik (hiçbir hücre solundaki ya da üstündeki zemin hücresiyle aynı renk değil) | Yanlar, `shuffle` 2–3 |

Her zemin rengi ayrı bir kamyon rengi. Zemin kalabalıklaştıkça sıralanacak renk artıyor, rakamın ya da resmin çevresi
karışıklaşıyor.

| Kural | Davranış |
|---|---|
| Zorluk kilidi | Bir zorluk, bir altındaki kazanılınca açılıyor (Very Easy her zaman açık) |
| Bölüm kilidi | Sonraki bölüm, bu bölümün Very Easy'si kazanılınca açılıyor. Temalar arası kilit de böyle sayıyor: "2 Animals bölümü" = iki bölümün Very Easy'si |
| Next | Kazanınca **aynı bölümün bir sonraki zorluğu**; Extreme'den sonra sonraki bölümün Very Easy'si; temanın son bölümünün Extreme'inden sonra "All themes" |

## 1. Resim (`TierPictures`, motordan bağımsız)

- **Zemin:** Resmin kenar hücrelerinin çoğunun değeri (bir renk ya da boşluk). Örnekler:
  - Rakam ve harflerde koyu lacivert zemin,
  - Fish'te deniz mavisi,
  - Chick'te boşluk.
- **Desen:** Zemin hücreleri zorluğun desenine göre 2, 3, 5 ya da 7 renge bölünüyor. Diğer hücrelere (resmin kendisine)
  dokunulmuyor.
  - Zeminin kendi rengi varsa ilk renk o oluyor; yeni renkler onun açık-koyu tonları ve renk tekerleğinde döndürülmüş
    halleri.
  - Boş zemin yumuşak pastel renklerle dolduruluyor (küp sayısı artıyor).
- **Yalnızca dışarısı:** Zeminle aynı renk nesnenin içinde de varsa (karosundaki harf, camın arkası, kapalı bir çerçevenin
  içi) desen oraya da giriyordu. `difficulties.json`'da `"background": "outside"` işaretli bölümde desen yalnızca resmin
  kenarından başlayıp zemin rengiyle birbirine bağlanan hücrelere uygulanıyor, içeridekiler kendi renginde kalıyor.
- **Renk mesafesi:** Yeni renkler resmin renklerinden ve birbirinden en az 60 birim (RGB) uzakta seçiliyor; yer kalmazsa
  bu sınır adım adım düşürülüyor. Gözün gördüğü fark ise hiç düşürülmüyor: iki renk arasında en az 7 (CIEDE2000,
  `MinDifference`; 5'in altındakiler aynı renk sanılıyor). Resmin renkleri kalabalıksa aday tonlar çoğaltılıyor.
- **Mozaik:** Bölüm kimliğiyle tohumlanıyor; her seferinde aynı. Hard'da bir 2×2 blok solundakiyle, Extreme'de bir hücre
  solundaki ve üstündeki zemin hücresiyle aynı renk olmuyor.

## 2. Veri

- **Bölümün kendi dosyası** (`Levels/Content/…`) olduğu gibi kalıyor ve beş zorluktan biri değil. Şunlar için var:
  - temanın karosu ve resmi,
  - cube-hunt'ın 10 dosyası ve golden testleri,
  - yayın kilidi (`published-levels.json`),
  - zorluklardan önceki kayıtlar.
- **Beş zorluk:** `Levels/Content/Tiers/<bölüm>-<zorluk>.level.json` (ör. `fish-very-easy`, `cat-extreme`). Oyunda 4410 (emekli Strawberry'ninkiler dahil; rafta 76090 daha, [LEVEL_PACK.md §6](LEVEL_PACK.md)); toplam 80500
  dosya, sıradan birer `LevelDefinition`: o zorluğun resmi, temasının kimliği, bölümün adı, kendi tepsisi.
- **`Levels/difficulties.json`** (`cubehaul.difficulties`): her bölüm için beş dosyanın kimliği, Very Easy'den başlayarak.

  ```json
  { "level": "cat", "tiers": ["cat-very-easy", "cat-easy", "cat-medium", "cat-hard", "cat-extreme"] }
  ```

  Deseni nesnenin dışında kalan bölümün satırı `"background": "outside"` ile bitiyor (§1); işareti `tiers --outside` koyuyor.
- **`Levels/published-tiers.json`:** Zorluk dosyalarının kendi yayın kilidi. Yayınlanmış bir zorluk değişmez.
- **`LevelLibrary.asset`:** Bölümleri (`levels`), zorlukları (`tierLevels`) ve `difficulties`'i tutuyor. Oyun hepsini tek
  bir bölüm listesinde yüklüyor.
- **Tema menüsü:** Zorlukları ayrı karo yapmıyor. `ThemeLayout` onları bölümlerinin temasına ve yerine bağlıyor.

**Yapılması:**

```bash
dotnet run --project Tools/dotnet/CubeHaul.LevelPack -- tiers
```

- **Sıra:** Her bölümün beş zorluğu, kendi resimleriyle Very Easy'den Extreme'e sırayla üretiliyor; her biri bir alttakinden
  kesin olarak daha zor olmak zorunda.
- **Hedef kazanma oranları** (rastgele oyunlarda): Very Easy %100 (en az %90), Easy %85 (%75–95), Medium %65 (%55–75),
  Hard %45 (%35–55), Extreme %25 (%35'in altında).
- **Arama:** Her zorluk için yumuşaktan serte ayarlar deneniyor (kenarlar, `shuffle`, slotlar), her ayarla 12 seed.
  Bunların hiçbiri zorluğun aralığına rahatça düşmezse ayarlar 13–48 seed'le bir daha deneniyor, sonra da yedek ayarlar
  (Medium, Hard ve ilk ayarlarıyla dikkatli oyuncunun da kazanamadığı Extreme için daha yumuşak olanlar), en son da 6 slot. Sky'ın Crescent Moon'unun Easy'si ilk turda yalnızca %96 bulmuştu;
  ikinci turla %83 oldu.
- **Ölçüm:** Dosyaya yazılan 24 oyunluk oran yalnızca ön eleme. Umut veren her tepsi **240 başka oyunla** daha ölçülüyor
  (`LongWinRate`, mekanikli bölümlerin aracındaki gibi), seçilmek üzere olan tepsi de 240 oyunla bir kez daha; tepsiyi bu
  oran seçiyor. Bandın kenarına 3 puandan ya da bir alttaki zorluğa 6 puandan yakın bir tepsi ancak daha iyisi yoksa
  alınıyor. Eskiden 24 oyun seçiyordu ve şansla iyi görünen tepsiler kalıyordu: oyundaki
  Hard'ların 202'si Extreme gibi oynanıyordu.
- **Seçim kuralı:** Seçilen tepsi doğrulanmış (`solveGreedy`) ve hedefe en yakın olan oluyor. Ayrıca **dikkatli oyuncu
  onu oyunun gerçek oturumunda, kamyonların zamanlamasıyla ve ek slot kullanmadan kazanmak zorunda**; kazanamıyorsa
  seçilmiyor.
- **Yeniden çalıştırma:** Beş zorluğu hazır bölümlere dokunulmuyor.
  - `--check`: her dosyanın kendi ayarlarından bayt bayt aynı çıktığını denetliyor.
  - `--rebuild`: hepsini, yayın kiliditleriyle birlikte yeniden yapıyor. Bu yalnızca zorluklar yayınlanmadan önce
    yapılır.
  - `--redo id,id`: yalnızca bu bölümlerin beş zorluğunu, resimleri bilerek değiştiğinde ya da bir zorluk başka bir
    zorluk gibi oynandığında, yeniden yapıyor; kilit girdileri yerinde kalıp yeni parmak izini alıyor.
  - `--outside id,id`: bu bölümlere "yalnızca dışarısı" işaretini koyup beş zorluklarını yeniden yapıyor.
  - `--recolor`: hücreleri aynı kalıp yalnızca renkleri değişen zorlukları (renk seçimi ya da bölümün kendi paleti
    değişince) yeni renkleriyle yazıyor. Tepsi renge değil hücrelere bağlı olduğu için tepsi ve zorluk aynı kalıyor.
    Hücreleri de değişmiş bölümleri yalnızca söylüyor; onlar `--redo` istiyor.
  - `--shelf`: hepsini oyundaki yerine raftaki bölümlerde yapıyor ([LEVEL_PACK.md §6](LEVEL_PACK.md)).
- **Hız:** Aramadaki oyunları `FastGames` oynuyor: `RandomPlayer` ve `GreedySolver` ile aynı oyunlar, birkaç kat hızlı.
  Sonucu artık değiştiremeyecek oyunlar oynanmıyor (`TrayFinder`). Seçilen tepsiyi yine oyunun kendi kodu üretiyor ve
  yazıyor; aynısı çıkmazsa araç duruyor. Dört çekirdekte bir bölüm ortalama 2–3 saniye.

**Yeni bölüm:** Level Editor'ün **Add to catalog**'u ya da bir paket yeni bir bölüm ekleyince `tiers` yeniden çalıştırılır;
yalnızca yeni bölümün beş zorluğu üretilir. O zamana kadar bölüm kendi dosyasıyla tek zorlukta oynanır ve
`DifficultyTests` eksik zorluğu hatırlatır.

**Sonuç:** 16100 klasik bölümün hepsinde (oyundaki 882'si ve raftakiler; mekanikli bölümlerin zorluğu yok, [CONTENT_PACK_100.md](CONTENT_PACK_100.md) §7) Very Easy > Easy (%75–92) > Medium (%58–71) > Hard > Extreme (%0–33). Notlar:
- Very Easy her bölümde en az %92; istisna yok.
- Bu dosyalar kendi ayarlarından yeniden pişirilince aynı çıkıyor; beş zorluk yine her bölümde kesin olarak azalıyor.

`active-theme-expansion-5`, `-6`, `-7`, `-8` ve `-9`'un 570'er bölümünün hepsi bantlarda; istisnaları yok.

**Yeniden üretilen 360 bölüm:** Yukarıdaki oranlar dosyalardaki 24 oyunun; tepsi 240 oyunla seçilmeden önce üretilen
zorluklar gerçekte başka bir zorluk gibi oynanabiliyor. Oyunda böyle belirgin sapan 360 bölümün beş zorluğu
`tiers --redo` ile yeniden üretildi. Zorluk başına 960 yeni oyunla ölçüldüğünde 357'sinin beşi de bantta (öncesinde
1800 zorluğun 610'u dışındaydı, sonra 6'sı). Kalan üçü: Bibimbap Bowl ile Focaccia Tray (ikisi de sonra düzeltildi,
aşağıda "Resmi sadeleştirilen 13 bölüm") ve Braided River around Gravel Bars'ın Hard'ı (%33). Oyunun öteki 336
bölümünün 316'sı eski ölçümle seçilmiş tepsilerini koruyor.

**48×48'e büyüyen 597 bölüm:** Oyunun klasik bölümleri 48×48 olunca ([LEVEL_PACK.md](LEVEL_PACK.md) §1.6) 597'sinin beş
zorluğu `tiers --redo` ile yeniden üretildi; 2985 zorluğun hepsi bantta (24 oyunda da, seçimdeki 240 oyunda da). Yukarıdaki
360 ve aşağıdaki 37 bölümün oyunda olanlarının ölçümleri eski boydaki tepsilerin.

**48×48'e büyüyen 7435 raf bölümü:** Rafın geri kalanı da 48×48 olunca ([LEVEL_PACK.md](LEVEL_PACK.md) §1.2) beş zorlukları
`tiers --shelf --redo` ile yeniden üretildi. Zorluk başına 480 oyunda 37.175 zorluğun hepsi bantta: Very Easy en az %90,
Easy %79–95, Medium %58–72, Hard %37–51, Extreme en çok %32. İlk üretimde 28 bölüm bandının dışında, dört bölüm de
sınırda kaldı; bu 32 bölümün resmi düzeltildi (§1.5). Yirmi bölüm daha "yalnızca dışarısı" işaretli. Aşağıdaki raf
ölçümleri (5.373 ve 13 bölüm) eski boydaki tepsilerin.

**Rengi düzeltilen 37 bölüm:** Oyunda resmi ya da deseni düzeltilen bölümlerden ([LEVEL_PACK.md](LEVEL_PACK.md) §1.4)
34'ünün beş zorluğu `tiers --outside` ve `tiers --redo` ile yeniden üretildi (yukarıdaki 360'ın 14'ü de içlerinde).
23'ü "yalnızca dışarısı" işaretli. Car, Sushi ve Small t'nin tepsileri aynı, yalnızca renkleri değişti. Zorluk başına 960
yeni oyunda 185 zorluğun 183'ü bantta; kalan ikisi tepsisi değişmeyen Small t'nin Easy'si (%95,9) ve Hard'ı (%33,2).

**Rafta yeniden üretilen 5.373 bölüm:** Aynı şekilde belirgin sapan 5.200 raf bölümüyle resmi ya da deseni düzeltilen
bölümler `tiers --shelf` ile yeniden üretildi (267'si "yalnızca dışarısı" işaretiyle: 118 element ve 149 bölüm).
Zorluk başına 960 yeni oyunla ölçüldüğünde 26.865 zorluğun 125'i bandının dışında (rastgele 200
bölümün eski dosyaları aynı oyunlarla ölçüldüğünde 1.000 zorluğun 316'sı dışındaydı);
100'ü 2,5 puandan az, yalnızca 13'ü 5 puandan çok sapıyor. O 13'ü 11 bölümde:
- On bölümün Very Easy'si %77–85'ti: resimleri en hafif ayarda bile zordu. Hepsi sonra düzeltildi (hemen aşağıda).
- Regulus Moon Occultation'ın Medium'u %50.

Beş zorluk her bölümde kesin olarak azalıyor. Rafın öteki 4.852 bölümünde belirgin sapma ölçülmedi; tepsileri aynı.

**Resmi sadeleştirilen 13 bölüm:** Very Easy'si belirgin biçimde zor kalan 13 bölümün (oyunda Bibimbap Bowl ve Focaccia
Tray, rafta 11) ayarları zaten en hafifiydi; zorluk resimden geliyordu. Resimleri sadeleştirildi
([LEVEL_PACK.md](LEVEL_PACK.md) §1.5) ve beş zorlukları `tiers --redo` ile yeniden üretildi. Zorluk başına 1.920 yeni
oyunda 65 zorluğun hepsi bantta; Very Easy'leri %63–87'den %94–100'e çıktı.

**Zor resim nasıl anlaşılır:** Bir rengin ince, kapalı bir çerçevesi (koyu dış çizgi, iç içe halkalar) nesnenin içini
kapatıyorsa içerideki hiçbir küpe çerçeve bitmeden ulaşılamıyor; rastgele oyuncunun slotları içerideki renklerle doluyor.
Renk sayısından çok bu belirliyor: Tethered Observation Balloon'da çerçevenin tek bir küpünü açmak bile denemelerde
ortalama kazanma oranını %13'ten %98'e çıkardı.

Oyundaki bölümlerin Very Easy'si ≥ %90. Kalabalık
zemin sayesinde en küçük resimler (Chick, Scooter, Leaf) de 5 slotla zorlaşıyor. Extreme'in hücre hücre zemini büyük
resimlerde yalnızca alt kenardan çözülemiyor; bu yüzden Extreme'de yanlar da açık.

## 3. Kurallar (motordan bağımsız)

**`ThemeLayout`** (`difficulties` ile):
- `BaseOf`: bir zorluğun bölümü.
- `TierOf`: 0 Very Easy … 4 Extreme.
- `TierLevel(bölüm, zorluk)`.
- `HasTiers`, `IsVariant`.
- Zorluklar bölümlerinin teması ve yerinde. `LevelsOf` yalnızca temaların bölümlerini veriyor (karolar).

**`LevelCatalog`:**

| Kural | Ne yapar |
|---|---|
| `IsDone(bölüm)` | Bölümün herhangi bir zorluğu (ya da, zorluklardan önceki bir kayıtta, bölümün kendi dosyası) kazanıldı mı. Zorluklar sırayla açıldığı için bu Very Easy demek |
| `PlayableOf(i)` | Bölümün kendi dosyası (eski bir kaydın seçili bölümü) → onun Very Easy'si |
| `IsUnlocked(i)` | Kazanılmış zorluk açık. Değilse önce bölüm açık olmalı (tema açık ve önceki bölüm `IsDone`, ya da bölüm `IsDone`), sonra bir alttaki zorluk kazanılmış olmalı |
| `NextAfter(i)` | Bir sonraki zorluk, yoksa sonraki bölümün Very Easy'si (`TierStart`), yoksa -1 |
| `Complete(i)` | `NextAfter`'ı seçili yapıyor |
| `CompletedIn(tema)` | `IsDone` bölümleri sayıyor; temalar arası kilit için |
| `Browse` | Üst çubuk başka bölüme geçerken aynı zorlukta kalıyor, kilitliyse açık olan en yakın alt zorluğa iniyor |
| `TiersDone(bölüm)` | Kazanılan zorluk sayısı (karodaki noktalar) |

**Zorluklar yüklenmediğinde** (`difficulties` yok; testlerin çoğu böyle) davranış eskisiyle birebir aynı.

## 4. Arayüz

- **Tema menüsü:** Bir bölümün karosu artık o bölümün **zorluk sayfasını** açıyor. Sayfada:
  - üstte bölümün resmi,
  - altında Very Easy, Easy, Medium, Hard ve Extreme düğmeleri: kendi renklerinde, kilitliyse gri ve kilitli, kazanıldıysa tikli.

  Kilitli zorluk hiçbir şey yapmıyor; geri düğmesi temanın bölümlerine dönüyor.
- **Karolar:**
  - Altlarında beş nokta: kazanılan zorluk kadar dolu.
  - Bir bölüm, Very Easy'si açıksa açık görünüyor.
- **Üst çubuk:** Başlık bölümün yerini gösteriyor ("1/8 · Fish"); zorluk çipi oynanan zorluğun adını ve rengini
  gösteriyor (Very Easy mavi, Easy yeşil, Medium sarı, Hard turuncu, Extreme kırmızı; renkler `DifficultyChipColors.ForTier`).

## 5. Testler

| Test | Nerede | Ne sınar |
|---|---|---|
| `DifficultyTests` (460) | EditMode + `dotnet test` | `difficulties.json` sorunsuz ve okuyup yazınca aynı. Temaların her bölümünün beş zorluğu var, bölümün adı ve temasıyla; her birinin resmi `TierPictures`'ın o zorluk için verdiği resim. **Kalabalık zemin:** Very Easy resmin aynısı; Easy/Medium/Hard/Extreme'de zemin 2/3/5/7 renk, resmin kendisi aynı, her zorlukta renk sayısı artıyor; Extreme'de komşu zemin hücreleri hep farklı renk; yeni renkler birbirinden ayrı, mozaik hep aynı. Her bölümde zorluk kesin olarak artıyor; Very Easy kolay, Easy %95'in altında, Extreme uzman. Her zorluk dosyası okunuyor, `solveGreedy` ile çözülüyor ve ayarlarından bayt bayt aynı yeniden üretiliyor (oyundaki 270 durum). Dikkatli oyuncu oyunun oturumunda hepsini ek slotsuz kazanıyor. Zorluk kilidi güncel. Bozuk `difficulties.json` atmadan okunuyor. Zeminin getirdiği hiçbir renk ötekilerden biri sanılmıyor (CIEDE2000 en az 7). "Yalnızca dışarısı" işaretli bölümde desen nesnenin içine girmiyor, işaret dosyada kalıyor. **Bölüm resimleri:** `docs/levels`'taki her resim yeniden çiziliyor ve piksel piksel aynı (oyundaki 54 durum); klasörde yalnızca temaların bölümleri ve `README.md` var. **Kurallar:** Very Easy kazanılınca Easy ve sonraki bölüm açılıyor, Next sırayla Easy, Medium, Hard, Extreme ve sonraki bölümün Very Easy'si; bölümün kendi dosyası beşinden biri değil, Cat cat-very-easy'den açılıyor; zorluklardan önceki bir kayıt ilerlemesini koruyor ve seçili bölümüne Very Easy'den dönüyor; üst çubuk zorluğu koruyor |
| `DifficultySceneTests` (2) | **PlayMode** | Tema menüsünde bölüm başına bir karo; karo zorluk sayfasını açıyor (beş düğme, Very Easy açık, diğerleri kilitli; kilitli olan bir şey yapmıyor; geri düğmesi çalışıyor). Very Easy oynanıyor, çipte "Very Easy"; kazanınca Next aynı resmin Easy'sini açıyor, çipte "Easy"; Easy'nin resmi Very Easy'ninkinden daha çok renkli; menüde karonun bir noktası dolu, sonraki bölüm açık. Cat'in sayfası cat-very-easy … cat-extreme |
| `UnityProjectTests` (değişti) | `dotnet test` | `LevelLibrary.asset` bölümleri, zorlukları ve `difficulties.json`'ı dosya sırasıyla listeliyor |

## 6. Bölüm resimleri (`docs/levels`)

Her bölümün beş zorluğu tek bir PNG'de yan yana: `docs/levels/<bölüm>.png` (ör. `number-0.png`), oyundaki 941 bölümün resmi (Görev 60'ın 60 mekanikli bölümünde zorluk yok: tek resim) (raftakilerinki `LevelShelf/docs/levels`'ta).
`docs/levels/README.md` hepsini temalarına göre sıralıyor; GitHub'da göz atmak için oradan başlanabilir.

- Paletli PNG (`SmallPng`), aynı resmin eskisinden üçte bir yer tutanı.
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
2. **Themes** › **Animals** › **Fish** → zorluk sayfası beş düğmeyle açılmalı; yalnızca Very Easy açık olmalı.
3. Very Easy'yi kazanın → **Next** Fish'in Easy'sini açmalı; çipte "Easy" yazmalı.
4. Menüye dönün:
   - Fish'in karosunda bir nokta dolu olmalı.
   - Chick açılmış olmalı.
   - Fish'in sayfasında Easy açık, Medium kilitli olmalı.
