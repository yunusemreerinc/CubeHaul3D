# Başlangıç bölüm paketi (Görev 22)

İki paket var, bölümlerin her biri kendi `LevelDefinition` dosyasında:

- **Başlangıç paketi (Görev 22):** Animals, Nature, Cars ve Letters temalarına beşer özgün bölüm, toplam 20
  (`Levels/Content/level-20-chick.level.json` … `level-39-letter-h.level.json`).
- **Rakamlar 0–9:** cube-hunt'ın sayı bölümlerinin tasarımıyla (`src/levels/numbers.ts`) Numbers temasının tamamı, 0'dan
  9'a sırayla ve kolaydan uzmana (§3.1).

Toplam 46 bölüm var. cube-hunt'ın 10
bölümü ve Görev 20'nin 9 bölümü değişmedi; yayın kilidi bunu denetliyor. Bölümlerin hiçbiri C# koduna gömülü değil.
Oyun hepsini dosya olarak buluyor.

| Tema | 1 | 2 | 3 | 4 | 5 |
|---|---|---|---|---|---|
| Animals | <img src="level-pack/chick.png" width="160" alt="Chick"> | <img src="level-pack/frog.png" width="160" alt="Frog"> | <img src="level-pack/turtle.png" width="160" alt="Turtle"> | <img src="level-pack/penguin.png" width="160" alt="Penguin"> | <img src="level-pack/fox.png" width="160" alt="Fox"> |
| Nature | <img src="level-pack/leaf.png" width="160" alt="Leaf"> | <img src="level-pack/tulip.png" width="160" alt="Tulip"> | <img src="level-pack/pine-tree.png" width="160" alt="Pine Tree"> | <img src="level-pack/rainbow.png" width="160" alt="Rainbow"> | <img src="level-pack/sunflower.png" width="160" alt="Sunflower"> |
| Cars | <img src="level-pack/scooter.png" width="160" alt="Scooter"> | <img src="level-pack/taxi.png" width="160" alt="Taxi"> | <img src="level-pack/tractor.png" width="160" alt="Tractor"> | <img src="level-pack/fire-truck.png" width="160" alt="Fire Truck"> | <img src="level-pack/race-car.png" width="160" alt="Race Car"> |
| Letters | <img src="level-pack/letter-d.png" width="160" alt="Letter D"> | <img src="level-pack/letter-e.png" width="160" alt="Letter E"> | <img src="level-pack/letter-f.png" width="160" alt="Letter F"> | <img src="level-pack/letter-g.png" width="160" alt="Letter G"> | <img src="level-pack/letter-h.png" width="160" alt="Letter H"> |
| Numbers | <img src="level-pack/number-0.png" width="160" alt="Number 0"> | <img src="level-pack/number-2.png" width="160" alt="Number 2"> | <img src="level-pack/number-5.png" width="160" alt="Number 5"> | <img src="level-pack/number-7.png" width="160" alt="Number 7"> | <img src="level-pack/number-9.png" width="160" alt="Number 9"> |

Her önizleme (`docs/level-pack/<id>.png`) şunları gösteriyor:

- bölümün adını, zorluğunu ve boyutlarını,
- tahtayı ve açık kenarlarını (sarı şerit),
- slotları,
- sabit tepsinin bütün kasalarını, renk ve küp sayısıyla.

## 1. Resimler ve telif

Resimlerin hepsi bu proje için sıfırdan çizildi; dışarıdan resim, yazı tipi ya da çizim kullanılmadı:

- **Hayvanlar, doğa, araçlar:** elips, çokgen ve çizgilerle çizildi.
- **Harfler:** 5×7'lik bir blok yazıyla, desenler (şerit, benek, bant, dama) ve dış çizgiyle çizildi.
- **Rakamlar:** cube-hunt'ın tasarımı (projenin kendi TypeScript oyunu): 32×40 koyu zemin, 5×7 glif, her glif pikseli 4×4
  küp, üç renk bandı. `Tools/level-art/draw_numbers.py` bunları piksel piksel aynı çiziyor; kaynaklar
  `LevelSources/numbers/`.

Kaynaklar `LevelSources/starter-pack/<tema>/<id>.png`'de, ızgara çözünürlüğünde: bir piksel bir küp. Saydam
pikseller boş hücre oluyor. İlk sürümü `Tools/level-art/draw_starter_pack.py` çizdi (Pillow gerekir). Betiği
çalıştırmak depodaki PNG'leri piksel piksel aynı veriyor. Bundan sonra kaynak PNG'ler; herhangi bir piksel
editörüyle düzenlenebilir.

`LevelSources/` Unity'nin `Assets/` klasörünün dışında. Resimler oyuna doku olarak girmiyor, yalnızca bölüm
yapımında kullanılıyor.

## 2. Bölümler nasıl yapıldı

`LevelSources/starter-pack/pack.json` (`cubehaul.level-pack`) her bölüm için Level Editor'e verilen ayarları
tutuyor:

| Alan | Level Editor'de |
|---|---|
| `image` | **Import PNG…** ile açılan resim |
| `gridSize`, `maxColors`, `alphaThreshold` (varsayılan 128) | **Grid size**, **Max colors**, **See-through below alpha** |
| `levelId`, `name`, `themeId` | Kimlik, ad, tema |
| `edges`, `slotCount` | Açık kenarlar, slot sayısı |
| `seed`, `shuffle`, `targetWinRate`, `columns`, `candidates` | Üretici ayarları |

Bölüm, editörün kullandığı motordan bağımsız kodla yapılıyor:

1. `LevelPack.Build`, resmi `LevelDraft.FromImage` ile okuyor (ölçekleme, kantizasyon) ve ayarları uyguluyor.
2. `Generate` tepsiyi üretiyor (`LevelBaker` / `LevelBuilder`). Aday tepsileri `solveGreedy` doğruluyor; zorluk
   `randomWinRate` ile ölçülüyor.
3. Sonuç `LevelDefinitionWriter`'ın kanonik JSON'u.

Unity'de **Import PNG…** ile aynı resmi ve ayarları vermek bayt bayt aynı dosyayı veriyor; testler bunu iki
yönden de sınıyor (Texture2D'nin alttan yukarı satırlarıyla ve üstten aşağı).

Paketi yeniden kurmak:

```bash
dotnet run --project Tools/dotnet/CubeHaul.LevelPack -- build
```

Araç şunları yapıyor:

- Yeni her bölüm için `level-NN-id.level.json` ve `.meta` dosyasını yazıyor. Zaten var olan bir bölüm bayt bayt
  aynı çıkmalı (yayınlanmış bölüm değişmez); farklıysa araç hata verip duruyor.
- Bölümleri temalarına zorluk sırasıyla yerleştiriyor (`themes.json`, §3).
- Yeni bölümleri yayın kilidinin sonuna ekliyor (`published-levels.json`).
- `LevelLibrary.asset`'i dosya sırasıyla yazıyor.
- Önizlemeleri çiziyor.

Bir bölüm için seed denemek:

```bash
dotnet run --project Tools/dotnet/CubeHaul.LevelPack -- tune fox 1 40
```

Bu komut her seed için doğrulamayı, kazanma oranını, etiketi ve kasa sayısını yazıyor.

Yeni bir paket için: resimleri `LevelSources/<paket>/` altına koyup `pack.json` yazın, ardından
`build LevelSources/<paket>/pack.json` çalıştırın.

## 3. Zorluk sırası

Zorluk ölçüsü oyunun kendi ölçüsü: rastgele oyuncunun 24 oyundaki kazanma oranı (`difficultyMetadata.winRate`).
Etiketler: ≥ %90 Easy, ≥ %65 Medium, ≥ %45 Hard, altı Expert.

- **Paketin beşlisi:** Her temada bir öncekinden kesin olarak daha zor: yaklaşık %100 → %90 → %75 → %58 → %42.
  Son bölüm her temada Expert.
- **Zorluğu artıranlar:** büyüyen ızgara, artan renk sayısı, daralan açık kenarlar (all → sides → bottom), artan
  `shuffle` ve düşen `targetWinRate`. Gerektiğinde slot sayısı da düşürüldü (Frog: 4 slot).
- **Tema sırası:** Bütün temada kazanma oranı hiç artmıyor. Araç yeni bölümleri eski bölümlerin arasına bu kurala
  göre yerleştiriyor. Eşitlikte önce eski bölüm geliyor, eski bölümlerin kendi aralarındaki sırası korunuyor. Bu
  yüzden her temanın ilk bölümü (ve kapağı) aynı kaldı.
- **Harfler:** Alfabetik sıra korunuyor (A … H). D ve E'nin zorluğu buna göre ayarlandı.
- **Rakamlar:** Paket `"themeOrder": "pack"` ile temayı kendi sırasıyla (0 … 9) diziyor. Zorluk 0'dan 9'a kesin olarak
  artıyor (§3.1).

### 3.1 Rakamlar 0–9 (cube-hunt'ın sayı bölümleri)

Resimler cube-hunt'la birebir aynı; açık kenar (alt) ve `shuffle 1` de onunki. cube-hunt bütün rakamlara aynı hedefi
veriyor (0,6). Bu ayarla zorluk 0–9 arasında karışık çıkıyor (Medium/Hard). Burada yalnızca `seed` ve
`targetWinRate` seçildi; böylece Numbers teması 0'da kolay başlayıp 9'da uzmana çıkıyor:
%100 → %96 → %92 → %88 → %83 → %75 → %67 → %58 → %50 → %38.

Yeni tasarım eski sayı bölümlerinin yerini aldı:

- `number-1` … `number-8` dosyaları aynı adla ve yayın kilidindeki aynı yerleriyle yeniden yazıldı. Kilitteki parmak
  izleri güncellendi.
- `number-0` (`level-45`) ve `number-9` (`level-46`) eklendi.

Bu, aracın `--replace` seçeneğiyle ve bilerek yapıldı:

```bash
dotnet run --project Tools/dotnet/CubeHaul.LevelPack -- build LevelSources/numbers/pack.json --replace
```

Bu seçenek olmadan araç, yayınlanmış bir bölüm farklı çıkınca hâlâ durur. Kayıtlar bölüm kimliğini tuttuğu için eski
ilerleme bozulmaz: bitirilmiş bir rakam bölümü bitirilmiş sayılır, yalnızca resmi yeni.
- **Eski kayıtlar:** Kayıt bölüm kimliklerini tutuyor, sırayı tutmuyor (Görev 19). Tamamlanmış bölümler açık
  kalıyor; araya giren yeni bir bölüm, önceki bölüm tamamlanmışsa açık.


### Animals

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | Fish | `level-11-fish.level.json` | 26×20 | 520 | 8 | all | 5 | 45 | %100 | Easy |
| 2 | **Chick** | `level-20-chick.level.json` | 14×15 | 122 | 3 | all | 5 | 15 | %100 | Easy |
| 3 | **Frog** | `level-21-frog.level.json` | 18×15 | 198 | 4 | all | 4 | 21 | %92 | Easy |
| 4 | **Turtle** | `level-22-turtle.level.json` | 23×16 | 231 | 5 | sides | 5 | 25 | %75 | Medium |
| 5 | Rubber Duck | `level-08-rubber-duck.level.json` | 43×43 | 1849 | 6 | bottom | 5 | 60 | %71 | Medium |
| 6 | **Penguin** | `level-23-penguin.level.json` | 22×26 | 382 | 5 | bottom | 5 | 39 | %58 | Hard |
| 7 | Cat | `level-05-cat.level.json` | 43×43 | 1849 | 6 | bottom | 5 | 64 | %42 | Expert |
| 8 | **Fox** | `level-24-fox.level.json` | 28×24 | 439 | 6 | bottom | 5 | 41 | %42 | Expert |

### Nature

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | Strawberry | `level-01-strawberry.level.json` | 29×29 | 527 | 4 | all | 5 | 45 | %100 | Easy |
| 2 | **Leaf** | `level-25-leaf.level.json` | 14×16 | 111 | 3 | all | 5 | 13 | %100 | Easy |
| 3 | **Tulip** | `level-26-tulip.level.json` | 18×22 | 202 | 5 | all | 5 | 19 | %88 | Medium |
| 4 | Mushroom | `level-02-mushroom.level.json` | 36×36 | 1296 | 6 | bottom | 5 | 61 | %83 | Medium |
| 5 | Cactus | `level-06-cactus.level.json` | 40×43 | 1720 | 6 | bottom | 5 | 72 | %79 | Medium |
| 6 | **Pine Tree** | `level-27-pine-tree.level.json` | 22×27 | 291 | 7 | bottom | 5 | 30 | %75 | Medium |
| 7 | **Rainbow** | `level-28-rainbow.level.json` | 28×17 | 342 | 7 | bottom | 5 | 35 | %58 | Hard |
| 8 | Sunset | `level-03-sunset.level.json` | 36×36 | 1296 | 6 | bottom | 5 | 49 | %54 | Hard |
| 9 | Ringed Planet | `level-04-ringed-planet.level.json` | 46×46 | 2116 | 6 | bottom | 5 | 66 | %50 | Hard |
| 10 | Ice Cream | `level-09-ice-cream.level.json` | 36×46 | 1656 | 7 | bottom | 5 | 62 | %50 | Hard |
| 11 | **Sunflower** | `level-29-sunflower.level.json` | 26×31 | 806 | 7 | bottom | 5 | 64 | %42 | Expert |
| 12 | Watermelon | `level-10-watermelon.level.json` | 46×35 | 1610 | 5 | bottom | 5 | 62 | %33 | Expert |

### Cars

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | Car | `level-12-car.level.json` | 32×20 | 640 | 9 | all | 5 | 51 | %100 | Easy |
| 2 | **Scooter** | `level-30-scooter.level.json` | 16×12 | 109 | 3 | all | 5 | 13 | %100 | Easy |
| 3 | Bus | `level-13-bus.level.json` | 34×20 | 680 | 8 | bottom | 5 | 55 | %92 | Easy |
| 4 | **Taxi** | `level-31-taxi.level.json` | 21×13 | 191 | 6 | all | 5 | 22 | %92 | Easy |
| 5 | **Tractor** | `level-32-tractor.level.json` | 23×18 | 247 | 5 | sides | 5 | 19 | %79 | Medium |
| 6 | Rocket | `level-07-rocket.level.json` | 39×46 | 1794 | 6 | bottom | 5 | 65 | %71 | Medium |
| 7 | **Fire Truck** | `level-33-fire-truck.level.json` | 31×16 | 382 | 6 | bottom | 5 | 38 | %58 | Hard |
| 8 | **Race Car** | `level-34-race-car.level.json` | 31×20 | 457 | 9 | bottom | 5 | 43 | %42 | Expert |

### Letters

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | Letter A | `level-14-letter-a.level.json` | 23×27 | 621 | 3 | all | 5 | 57 | %100 | Easy |
| 2 | Letter B | `level-15-letter-b.level.json` | 23×27 | 621 | 3 | all | 5 | 50 | %100 | Easy |
| 3 | Letter C | `level-16-letter-c.level.json` | 23×27 | 621 | 3 | all | 5 | 53 | %83 | Medium |
| 4 | **Letter D** | `level-35-letter-d.level.json` | 19×25 | 475 | 3 | all | 5 | 48 | %83 | Medium |
| 5 | **Letter E** | `level-36-letter-e.level.json` | 19×25 | 475 | 4 | sides | 5 | 44 | %79 | Medium |
| 6 | **Letter F** | `level-37-letter-f.level.json` | 19×25 | 475 | 4 | sides | 5 | 40 | %75 | Medium |
| 7 | **Letter G** | `level-38-letter-g.level.json` | 24×32 | 768 | 5 | bottom | 5 | 68 | %58 | Hard |
| 8 | **Letter H** | `level-39-letter-h.level.json` | 29×39 | 1131 | 7 | bottom | 5 | 74 | %42 | Expert |

### Numbers

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Number 0** | `level-45-number-0.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 73 | %100 | Easy |
| 2 | **Number 1** | `level-17-number-1.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 70 | %96 | Easy |
| 3 | **Number 2** | `level-18-number-2.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 68 | %92 | Easy |
| 4 | **Number 3** | `level-19-number-3.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 72 | %88 | Medium |
| 5 | **Number 4** | `level-40-number-4.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 68 | %83 | Medium |
| 6 | **Number 5** | `level-41-number-5.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 74 | %75 | Medium |
| 7 | **Number 6** | `level-42-number-6.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 71 | %67 | Medium |
| 8 | **Number 7** | `level-43-number-7.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 67 | %58 | Hard |
| 9 | **Number 8** | `level-44-number-8.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 68 | %50 | Hard |
| 10 | **Number 9** | `level-46-number-9.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 72 | %38 | Expert |

## 4. Testler

| Test | Nerede | Ne sınar |
|---|---|---|
| `StarterPackTests` (157) | EditMode + `dotnet test` | Başlangıç paketinin 20 bölümü (4 temada beşer) ve 0–9 rakamları (Numbers teması tam olarak 0…9, cube-hunt'ın 32×40 tasarımı, koyu zemin, alt kenar), her biri kendi dosyasında ve kendi temasında. **Editör yolu:** her bölüm resminden ve ayarlarından bayt bayt aynı çıkıyor (sabit tepsi); Texture2D sırasıyla da aynı ızgara; her hücre resmin tam rengi. **Izgara doğrulaması:** okuyucu hata ve uyarı vermiyor; her hücre boş ya da paletten; kullanılmayan renk yok; tepsi her renkten tahtadaki küp kadar kamyon taşıyor; kasa kimlikleri tek. **Çözülebilirlik:** `solveGreedy` kazanıyor ve dosyadaki sonuç oyunun sonucuyla aynı. **Örnek oynanış:** oyunun oturumu (yollar, kamyonlar, yükleme, 1× ve 3× hız) dikkatli oyuncuyla ek slot kullanmadan kazanılıyor, her kasaya bir kez dokunuluyor. Zorluk her temada artıyor; eski bölümler temalarında ve sıralarında. Önizlemeler güncel (piksel piksel). PNG okuyucu/yazıcı; bozuk paket dosyası reddediliyor |
| `StarterPackSceneTests` (5) | **PlayMode** | Her temadan bir bölüm (Fox, Sunflower, Race Car, Letter G, Number 7) oyun sahnesinde başlangıç ekranından "Picture complete!"e kadar oynanıyor. Başlık tema içindeki sırası, tahta bölümün boyutunda ve temanın renginde. Bütün küpler toplanıyor, bütün kamyonlar dönüyor, ek slot gerekmiyor |
| `ThemeMenuSceneTests`, `ProgressSceneTests`, `GameFlowSceneTests`, `ThemeTests`, `LevelRepositoryTests` (değişti) | PlayMode / EditMode | Yeni tema sıraları ("1/8 · Fish", "2/12 · Leaf", "8/8 · Letter H"). Letters'ın son bölümü Letter H sahnede baştan sona oynanıyor |

**Dikkatli oyuncu (`CarefulPlayer`):** Bir kasaya yalnızca taşıdığı bütün küplere şu an ulaşılabiliyorsa dokunuyor.
Hesaba, aynı renkten yuvadaki kasaların hâlâ alacakları da katılıyor. Hiçbir şey hareket etmiyorsa ve hiçbir kasa
yükleyemiyorsa `solveGreedy`'nin zorunlu seçimini yapıyor. Ek slot kullanmıyor.

46 bölümün hepsini kazanıyor. Sahnenin gösteri modundaki `AutoPlayer` bazı bölümlerde ek slot kullanıyor; Rocket'ı
ve Letter H'yi ise kaybediyor. Motor düzeyindeki `solveGreedy` seçimi de oturumda kamyonlar zaman alarak döndüğü için
bazı bölümlerde takılıyor; dikkatli oyuncu bu yüzden eklendi.

## 5. Elle oynanış

Otomatik oynanışlar kuralları ve sahneyi sınıyor. Bölümlerin eğlenceli ve okunur olup olmadığını ise ancak oynayarak
görmek mümkün. Unity'de:

1. **CubeHaul ▸ Setup ▸ Open Game Scene** → Play.
2. Bölümleri açmak için tema menüsünü kullanın. Hepsini hızlıca açmak için sahnedeki `GameSessionDriver`'da
   **Unlock All Levels**'ı işaretleyin.
3. Her temadan en az iki bölüm oynayın: paketin ilk bölümü (Chick, Leaf, Scooter, Letter D, Number 0) ve sonuncusu
   (Fox, Sunflower, Race Car, Letter H, Number 9).
4. Her bölümde bakılacaklar:
   - resim tahtada tanınıyor mu,
   - açık kenarlar ve kamyon yolları doğru mu,
   - bölüm ek slotsuz kazanılabiliyor mu,
   - zorluk temanın önceki bölümlerinden fazla mı.
