# Galeri: tamamlanan resimler (Görev 57)

Home'daki **Gallery** düğmesi, kazanılan bölümlerin resimlerini gösteren sayfayı açar. Sayfa yalnız okur: kendine ait
kaydı yoktur, ilerlemeyi, seçili bölümü ve altta bekleyen oyunu değiştirmez. Kayıt şeması aynıdır (11).

## 1. Oyuncu ne görür?

| Öğe | Ne gösterir |
|---|---|
| Özet | `12/655 pictures · 30/1965 stars`; tema seçiliyse o temanınki |
| Tema düğmeleri | **All** ve her tema, altında toplanan/toplam (`12/154`). Sığmayanlar yana kayar. Temasız oyunda yok |
| Süzgeç | **All**, **Collected** (kazanılanlar), **To find** (kazanılmayanlar) |
| Kazanılmış kart | Resim, bölümün adı, en iyi yıldızlar. Dokununca açılır |
| Kazanılmamış kart | Yer tutucu ve `Level 12`. Bölüm açıksa `?`, kilitliyse kilit. Dokununca bir şey olmaz |
| Açılan resim | Büyük resim, ad, `Animals · 12/154`, en iyi yıldızlar, **Close** ve **Replay** |
| Boş liste | Ne yapılacağını söyleyen kısa bir yazı |

## 2. Kurallar

- **Toplanmış** = bölüm kazanılmış: beş zorluğundan herhangi biri (`LevelCatalog.IsDone`). Home'daki sayıyla aynıdır.
- **Yıldız:** zorlukların en iyisi. Yıldızlardan önce kazanılmış bölüm 1 yıldız gösterir ve bunu yazar ([STARS.md](STARS.md)).
- **Kilitli resim erken açılmaz:** `GalleryEntry`, kazanılmamış resmin adını ve `levelId`'sini taşımaz (`null`). Ekranın
  gösterebileceği bir şey yoktur. Silüet yerine yer tutucu seçildi; silüet resmi ele verirdi. Temanın bölüm menüsü,
  eskiden olduğu gibi, kilitli bölümün soluk resmini göstermeye devam eder; bu görev onu değiştirmedi.
- **Kaldırılmış `levelId`** (kayıtta olup bu sürümde olmayan) ve hiçbir temanın oynatmadığı bölüm listede ve sayılarda yoktur.
  Kayıtta durur; bölüm geri gelirse resim de gelir.
- **Replay**, bölümün tema menüsündeki kutusuyla aynı yolu izler: zorlukları olan bölümde zorluk sayfası
  (`ThemeMenuView.ShowTiers`), diğerinde başlangıç ekranı (`GameSessionDriver.OpenLevel`). Kilit kuralı ve ödül kuralı
  oradakidir: bir yıldız bir kez coin verir ([ECONOMY.md](ECONOMY.md)), düşük sonuç en iyiyi düşürmez.
- Replay altta yarım kalan bölümü bırakır; tema menüsünden bölüm seçmek de aynısını yapar. Endless aşamasında bu 1 retry'dır.
- Geri tuşu önce açılan resmi (`CloseGalleryCard`), sonra galeriyi (`CloseGallery`) kapatır.

## 3. Bellek ve hız

- **Kart yeniden kullanımı** (`GalleryGrid`): yalnız ekrandaki kartlar ve üstte/altta birer yedek satır vardır. 420×900
  tuvalde 24 kart, 655 resimde de 10 000 resimde de. Geniş ekranda 5 sütuna kadar çıkar.
- **Geç yükleme:** resim, kartı ekrana gelince ve karede en çok 4 tane yapılır. Bekleyen kart yoksa hiçbir karede texture
  yapılmaz.
- **Sınırlı önbellek** (`PictureCache`): en çok 48 resim; dolunca en uzun süredir kullanılmayan yok edilir. Ekranda duran
  resim yok edilmez.
- Sayfa kapanınca (Back, geri tuşu, Replay, Home'un kapanması) kartlar, tema düğmeleri ve bütün resimler yok edilir.
- Resimler `ThemeMenuView.Thumbnail` ile bölümün kendi `picture` ve `palette` verisinden yapılır: küp başına bir texel.

**Hesap ve ölçüm**

| Ne | Değer | Koşul |
|---|---|---|
| Bir resim | en çok 9 KB | 48×48 texel × 4 bayt; oyundaki en büyük resim |
| Önbellek | en çok 432 KB | 48 × 9 KB; hesap, cihazda ölçülmedi |
| Bütün resimler tutulsaydı | 3,4 MB | İlk 556 resim, gerçek boyutlarından hesaplandı |
| Koleksiyonu okumak (açılışta bir kez) | 0,5–8,6 ms, ~50 KB | .NET 8 Release, bu geliştirme makinesi; en yavaşı her temada 2 bölüm kazanılmışken |

Unity'de ve telefonda kare süresi ile gerçek GPU belleği ölçülmedi; §6'daki adımlarla bakılmalı.

## 4. Parçalar

| Katman | Dosya | Ne |
|---|---|---|
| Gameplay (motor yok) | `Gallery/GalleryModel.cs` | Katalogdan okunan koleksiyon: temalar, resimler, süzgeç |
| | `Gallery/GalleryGrid.cs` | Hangi kartlar ekranda, kaç kart gerekir |
| | `Gallery/PictureCache.cs` | Sınırlı resim önbelleği |
| | `Gallery/GalleryTexts.cs` | Yazılar |
| | `Flow/ScreenNavigation.cs` | `Gallery` rotası artık var; iki geri eylemi |
| UI | `Menu/GalleryView.cs` | Sayfa, kartlar, açılan resim, Replay |
| | `Menu/HomeView.cs`, `Menu/NavigationController.cs` | Düğme (How to play'in yanında) ve geri tuşu |

Sayfayı Home çalışma anında kurar; sahneyi yeniden kurmak gerekmez.

## 5. Testler

| Test | Tür | Ne |
|---|---|---|
| `GalleryTests` | EditMode | Boş koleksiyon, kazanılmış bölüm ve yıldızı, eski kayıt, kaldırılmış id, süzgeç, temasız oyun, gerçek oyunun 655 resmi, replay ve ödül, kart yeniden kullanımı (0–10 000 kayıt), önbellek sınırı ve temizliği |
| `NavigationTests` | EditMode | Rota ve geri tuşu |
| `GallerySceneTests` | **PlayMode** | Boş sayfa, 120 resimde kaydırma ve kapanınca texture temizliği, açılan resim, Replay ve ödül |

```bash
cd Tools/dotnet && dotnet test CubeHaul.Tests --filter "FullyQualifiedName~GalleryTests"
```

PlayMode testleri yalnız Unity Test Runner'da çalışır (CI'da çalışmaz).

## 6. Elle doğrulama (Unity)

1. `GameScene` → Play. Home'da **How to play**'in yanında **Gallery** ve altında `n/655 pictures` görünmeli.
2. Gallery → kazanılmış resimler renkli, diğerleri `?` ya da kilit. Kilitliye dokunun: bir şey olmamalı.
3. Bir tema ve **To find** seçin; sayılar ve liste değişmeli. Listeyi hızla en alta ve geri kaydırın; takılma olmamalı.
4. Bir resme dokunun → **Replay** → zorluk sayfası. Daha önce kazanılmış bir zorluğu aynı yıldızla kazanın: coin artmamalı.
5. Geri tuşu: önce açılan resim, sonra galeri kapanmalı.
6. Profiler ▸ Memory: galeri açıkken `Picture` adlı texture sayısı (menününkiler dışında) 48'i geçmemeli, kapanınca düşmeli.
7. Çentikli bir telefonda ve tablette yerleşime, uzun bölüm adlarına bakın.
