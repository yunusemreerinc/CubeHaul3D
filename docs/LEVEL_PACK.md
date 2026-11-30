# Başlangıç bölüm paketi (Görev 22)

İki paket var, bölümlerin her biri kendi `LevelDefinition` dosyasında:

- **Başlangıç paketi (Görev 22):** Animals, Nature ve Cars temalarına beşer özgün bölüm, toplam 15
  (`Levels/Content/level-20-chick.level.json` … `level-34-race-car.level.json`).
- **Rakamlar 0–9:** cube-hunt'ın sayı bölümlerinin tasarımıyla (`src/levels/numbers.ts`) Numbers temasının tamamı,
  0'dan 9'a sırayla ve kolaydan uzmana (§3.1).
- **Harfler A–Z:** cube-hunt'ın harf bölümlerinin tasarımıyla (`src/levels/letters.ts`) Letters temasının tamamı,
  İngiliz alfabesi sırasıyla ve kolaydan uzmana (§3.2).

Toplam 64 bölüm var. cube-hunt'ın 10
bölümü ve Görev 20'nin 9 bölümü değişmedi; yayın kilidi bunu denetliyor. Bölümlerin hiçbiri C# koduna gömülü değil.
Oyun hepsini dosya olarak buluyor.

| Tema | 1 | 2 | 3 | 4 | 5 |
|---|---|---|---|---|---|
| Animals | <img src="level-pack/chick.png" width="160" alt="Chick"> | <img src="level-pack/frog.png" width="160" alt="Frog"> | <img src="level-pack/turtle.png" width="160" alt="Turtle"> | <img src="level-pack/penguin.png" width="160" alt="Penguin"> | <img src="level-pack/fox.png" width="160" alt="Fox"> |
| Nature | <img src="level-pack/leaf.png" width="160" alt="Leaf"> | <img src="level-pack/tulip.png" width="160" alt="Tulip"> | <img src="level-pack/pine-tree.png" width="160" alt="Pine Tree"> | <img src="level-pack/rainbow.png" width="160" alt="Rainbow"> | <img src="level-pack/sunflower.png" width="160" alt="Sunflower"> |
| Cars | <img src="level-pack/scooter.png" width="160" alt="Scooter"> | <img src="level-pack/taxi.png" width="160" alt="Taxi"> | <img src="level-pack/tractor.png" width="160" alt="Tractor"> | <img src="level-pack/fire-truck.png" width="160" alt="Fire Truck"> | <img src="level-pack/race-car.png" width="160" alt="Race Car"> |
| Letters | <img src="level-pack/letter-a.png" width="160" alt="Letter A"> | <img src="level-pack/letter-g.png" width="160" alt="Letter G"> | <img src="level-pack/letter-m.png" width="160" alt="Letter M"> | <img src="level-pack/letter-s.png" width="160" alt="Letter S"> | <img src="level-pack/letter-z.png" width="160" alt="Letter Z"> |
| Numbers | <img src="level-pack/number-0.png" width="160" alt="Number 0"> | <img src="level-pack/number-2.png" width="160" alt="Number 2"> | <img src="level-pack/number-5.png" width="160" alt="Number 5"> | <img src="level-pack/number-7.png" width="160" alt="Number 7"> | <img src="level-pack/number-9.png" width="160" alt="Number 9"> |

Her önizleme (`docs/level-pack/<id>.png`) şunları gösteriyor:

- bölümün adını, zorluğunu ve boyutlarını,
- tahtayı ve açık kenarlarını (sarı şerit),
- slotları,
- sabit tepsinin bütün kasalarını, renk ve küp sayısıyla.

## 1. Resimler ve telif

Resimlerin hepsi bu proje için sıfırdan çizildi; dışarıdan resim, yazı tipi ya da çizim kullanılmadı:

- **Hayvanlar, doğa, araçlar:** elips, çokgen ve çizgilerle çizildi.
- **Rakamlar ve harfler:** cube-hunt'ın tasarımı (projenin kendi TypeScript oyunu): 32×40 koyu zemin, 5×7 glif, her
  glif pikseli 4×4 küp, üç renk bandı. `Tools/level-art/draw_numbers.py` ve `draw_letters.py` bunları piksel piksel
  aynı çiziyor; kaynaklar `LevelSources/numbers/` ve `LevelSources/letters/`.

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
- **Rakamlar ve harfler:** Paketleri `"themeOrder": "pack"` ile temayı kendi sırasıyla (0 … 9, A … Z) diziyor. Zorluk
  0'dan 9'a kesin olarak, A'dan Z'ye hiç düşmeden artıyor (§3.1, §3.2).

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
| 3 | Bus | `level-13-bus.level.json` | 48×30 | 1440 | 10 | sides | 5 | 62 | %96 | Easy |
| 4 | **Taxi** | `level-31-taxi.level.json` | 21×13 | 191 | 6 | all | 5 | 22 | %92 | Easy |
| 5 | **Tractor** | `level-32-tractor.level.json` | 23×18 | 247 | 5 | sides | 5 | 19 | %79 | Medium |
| 6 | Rocket | `level-07-rocket.level.json` | 39×46 | 1794 | 6 | bottom | 5 | 65 | %71 | Medium |
| 7 | **Fire Truck** | `level-33-fire-truck.level.json` | 31×16 | 382 | 6 | bottom | 5 | 38 | %58 | Hard |
| 8 | **Race Car** | `level-34-race-car.level.json` | 31×20 | 457 | 9 | bottom | 5 | 43 | %42 | Expert |

### Letters

| # | Bölüm | Dosya | Izgara | Küp | Renk | Kenar | Slot | Kasa | Kazanma | Zorluk |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **Letter A** | `level-14-letter-a.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 70 | %100 | Easy |
| 2 | **Letter B** | `level-15-letter-b.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 74 | %96 | Easy |
| 3 | **Letter C** | `level-16-letter-c.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 73 | %96 | Easy |
| 4 | **Letter D** | `level-35-letter-d.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 71 | %92 | Easy |
| 5 | **Letter E** | `level-36-letter-e.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 67 | %92 | Easy |
| 6 | **Letter F** | `level-37-letter-f.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 66 | %88 | Medium |
| 7 | **Letter G** | `level-38-letter-g.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 71 | %83 | Medium |
| 8 | **Letter H** | `level-39-letter-h.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 70 | %83 | Medium |
| 9 | **Letter I** | `level-47-letter-i.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 67 | %79 | Medium |
| 10 | **Letter J** | `level-48-letter-j.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 73 | %79 | Medium |
| 11 | **Letter K** | `level-49-letter-k.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 74 | %75 | Medium |
| 12 | **Letter L** | `level-50-letter-l.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 70 | %71 | Medium |
| 13 | **Letter M** | `level-51-letter-m.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 72 | %71 | Medium |
| 14 | **Letter N** | `level-52-letter-n.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 72 | %67 | Medium |
| 15 | **Letter O** | `level-53-letter-o.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 66 | %67 | Medium |
| 16 | **Letter P** | `level-54-letter-p.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 69 | %62 | Hard |
| 17 | **Letter Q** | `level-55-letter-q.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 70 | %58 | Hard |
| 18 | **Letter R** | `level-56-letter-r.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 71 | %58 | Hard |
| 19 | **Letter S** | `level-57-letter-s.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 68 | %54 | Hard |
| 20 | **Letter T** | `level-58-letter-t.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 66 | %54 | Hard |
| 21 | **Letter U** | `level-59-letter-u.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 69 | %50 | Hard |
| 22 | **Letter V** | `level-60-letter-v.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 69 | %46 | Hard |
| 23 | **Letter W** | `level-61-letter-w.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 72 | %46 | Hard |
| 24 | **Letter X** | `level-62-letter-x.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 66 | %42 | Expert |
| 25 | **Letter Y** | `level-63-letter-y.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 70 | %42 | Expert |
| 26 | **Letter Z** | `level-64-letter-z.level.json` | 32×40 | 1280 | 4 | bottom | 5 | 66 | %38 | Expert |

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

### 3.2 Harfler A–Z (cube-hunt'ın harf bölümleri)

Rakamlarla aynı yol: resimler cube-hunt'la birebir aynı (İngiliz alfabesinin 26 harfi; renk bantları harfin sırasıyla
dönüyor), açık kenar alt, `shuffle 1`; yalnızca `seed` ve `targetWinRate` seçildi.

- **Zorluk:** A'da kolay (%100) başlayıp Z'de uzmanda (%38) bitiyor.
- **Neden aynı kademede harfler var:** Zorluk 24 rastgele oyunla ölçülüyor, bu da yaklaşık 16 kademe veriyor. 26 harfin
  her biri bir öncekinden zor olamıyor. Zorluk hiç düşmüyor ve en fazla iki komşu harf aynı kademede.
- **Eski harfler:** `letter-a` … `letter-h` aynı dosyalarda ve kilitteki aynı yerlerinde yeniden yazıldı (`--replace`).
  `letter-i` … `letter-z` (`level-47` … `level-64`) eklendi.
- **Başlangıç paketi:** Harflerini bıraktı; 15 bölümü kaldı.
- **Tema menüsü:** 26 karo dokuz sıra tutuyor, ekrana sığmıyor. Bu yüzden bir temanın bölüm sayfası artık başlığın
  altında dikey kaydırılıyor (`ThemeMenuView.LevelScroll`).

```bash
dotnet run --project Tools/dotnet/CubeHaul.LevelPack -- build LevelSources/letters/pack.json --replace
```

## 4. Testler

| Test | Nerede | Ne sınar |
|---|---|---|
| `StarterPackTests` (263) | EditMode + `dotnet test` | Başlangıç paketinin 15 bölümü (3 temada beşer), 0–9 rakamları ve A–Z harfleri (Numbers ve Letters temaları tam olarak 0…9 ve A…Z, cube-hunt'ın 32×40 tasarımı, koyu zemin, alt kenar; harflerde zorluk hiç düşmüyor, en fazla iki komşu aynı kademede), her biri kendi dosyasında ve kendi temasında. **Editör yolu:** her bölüm resminden ve ayarlarından bayt bayt aynı çıkıyor (sabit tepsi); Texture2D sırasıyla da aynı ızgara; her hücre resmin tam rengi. **Izgara doğrulaması:** okuyucu hata ve uyarı vermiyor; her hücre boş ya da paletten; kullanılmayan renk yok; tepsi her renkten tahtadaki küp kadar kamyon taşıyor; kasa kimlikleri tek. **Çözülebilirlik:** `solveGreedy` kazanıyor ve dosyadaki sonuç oyunun sonucuyla aynı. **Örnek oynanış:** oyunun oturumu (yollar, kamyonlar, yükleme, 1× ve 3× hız) dikkatli oyuncuyla ek slot kullanmadan kazanılıyor, her kasaya bir kez dokunuluyor. Zorluk her temada artıyor; eski bölümler temalarında ve sıralarında. Önizlemeler güncel (piksel piksel). PNG okuyucu/yazıcı; bozuk paket dosyası reddediliyor |
| `StarterPackSceneTests` (5) | **PlayMode** | Her temadan bir bölüm (Fox, Sunflower, Race Car, Letter G, Number 7) oyun sahnesinde başlangıç ekranından "Picture complete!"e kadar oynanıyor. Başlık tema içindeki sırası, tahta bölümün boyutunda ve temanın renginde. Bütün küpler toplanıyor, bütün kamyonlar dönüyor, ek slot gerekmiyor |
| `ThemeMenuSceneTests`, `ProgressSceneTests`, `GameFlowSceneTests`, `ThemeTests`, `LevelRepositoryTests` (değişti) | PlayMode / EditMode | Yeni tema sıraları ("1/8 · Fish", "2/12 · Leaf", "26/26 · Letter Z"). Letters'ın son bölümü Letter Z sahnede baştan sona oynanıyor. `AThemesLevelsScrollWhenTheyDoNotFit`: Letters'ın 26 karosu başlığın altında kayıyor, Z kaydırılınca görünüyor ve gerçek dokunuşu alıyor; sığan tema (Animals) kaymıyor |

**Dikkatli oyuncu (`CarefulPlayer`):** Bir kasaya yalnızca taşıdığı bütün küplere şu an ulaşılabiliyorsa dokunuyor.
Hesaba, aynı renkten yuvadaki kasaların hâlâ alacakları da katılıyor. Hiçbir şey hareket etmiyorsa ve hiçbir kasa
yükleyemiyorsa `solveGreedy`'nin zorunlu seçimini yapıyor. Ek slot kullanmıyor.

64 bölümün hepsini kazanıyor. Sahnenin gösteri modundaki `AutoPlayer` bazı bölümlerde ek slot kullanıyor; Rocket'ı
(ve Görev 22'deki eski Letter H'yi) ise kaybediyordu. Motor düzeyindeki `solveGreedy` seçimi de oturumda kamyonlar zaman alarak döndüğü için
bazı bölümlerde takılıyor; dikkatli oyuncu bu yüzden eklendi.

## 5. Elle oynanış

Otomatik oynanışlar kuralları ve sahneyi sınıyor. Bölümlerin eğlenceli ve okunur olup olmadığını ise ancak oynayarak
görmek mümkün. Unity'de:

1. **CubeHaul ▸ Setup ▸ Open Game Scene** → Play.
2. Bölümleri açmak için tema menüsünü kullanın. Hepsini hızlıca açmak için sahnedeki `GameSessionDriver`'da
   **Unlock All Levels**'ı işaretleyin.
3. Her temadan en az iki bölüm oynayın: paketin ilk bölümü (Chick, Leaf, Scooter, Letter A, Number 0) ve sonuncusu
   (Fox, Sunflower, Race Car, Letter Z, Number 9). Letters temasının bölüm sayfasını kaydırıp Z'ye ulaşın.
4. Her bölümde bakılacaklar:
   - resim tahtada tanınıyor mu,
   - açık kenarlar ve kamyon yolları doğru mu,
   - bölüm ek slotsuz kazanılabiliyor mu,
   - zorluk temanın önceki bölümlerinden fazla mı.
