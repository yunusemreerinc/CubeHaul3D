# Kamyon Koleksiyonu ve Skin Veri Modeli (Görev 38)

Oyuncu kamyonunun görünüşünü seçebiliyor. Skin yalnızca görsel bir nitelik:

- Kapasite, hız, rota, çarpışma kutusu ya da başka bir oyun avantajı vermiyor.
- Kamyonlar her skinde aynı yolu, aynı karede sürüyor.
- Yüklenen küp her modelde kasanın aynı noktasına oturuyor.
- Animasyonlar her modelde aynı: tekerlek dönüşü, yükleme yayı, küpün oturma esnemesi, Wild Truck işareti ve blob
  gölge.

Bu görev veriyi, kaydı, kuralları ve garajın kullandığı API'yi sağlıyor. Garaj ekranı Görev 41'de eklendi:
[GARAGE.md](GARAGE.md) (kartlar, onaylı satın alma, 3D önizleme, tema önceliği).

## 1. Katalog: `skins.json`

Dosya `Assets/_CubeHaul/Gameplay/Garage/skins.json`. Kodda aynısı `SkinCatalog.Builtin` olarak duruyor; bir test
ikisinin aynı olduğunu denetliyor.

```json
{ "format": "cubehaul.truck-skins", "schemaVersion": 1, "defaultSkinId": "classic",
  "skins": [ { "id": "mini", "name": "City Mini", "model": "mini", "unlock": { "kind": "coins", "amount": 150 } }, … ] }
```

| id | Ad | Model | Açılma koşulu |
|---|---|---|---|
| `classic` | Classic Pickup | klasik pickup (Görev 14/18 kamyonu) | Ücretsiz, **varsayılan** |
| `mini` | City Mini | kaputsuz, ön yüzü düz şehir kamyoneti | 150 coin |
| `retro` | Retro Pickup | dar uzun kaput, yuvarlak farlı çamurluklar, krom ızgara ve tampon | İlerleme: 10 bölüm tamamla |
| `offroad` | Trail Runner | büyük lastikler, çamurluk genişletici, ön koruma barı, roll bar, tavan lamba barı | İlerleme: toplam 45 yıldız |
| `electric` | Volt | eğimli ön cam, alçak kaput, ızgara yerine ışık şeridi, arka ışık bandı | 400 coin |
| `hauler` | Stake Hauler | klasik kabin, egzoz bacası, kabin koruması ve kafesli kasa | Başarı: 15 bölümde 3 yıldız |

**Kurallar**

- Değerler taslak; dengeleri Görev 41'den sonra ayarlanabilir.
- **Açılma türleri:**
  - `free`: miktarı yok.
  - `coins`: miktar fiyat.
  - `levels`: tamamlanan bölüm sayısı.
  - `stars`: her tamamlanan bölümün en iyi yıldızlarının toplamı. Yıldızlardan önce kazanılmış bölüm 1 sayılıyor.
  - `perfect-levels`: 3 yıldızlı bölüm sayısı.
- **Şu katalog okunmuyor ve yerleşik katalog kullanılıyor:**
  - skinde tanımsız bir alan (`capacity`, `speed`, `hitbox`, `route`…) var;
  - bir id iki kez geçiyor ya da biçimi bozuk (`a-z`, `0-9`, `-`);
  - model ya da açılma türü bilinmiyor;
  - miktar eksik veya geçersiz;
  - varsayılan skin listede yok ya da ücretsiz değil.

  Bu kurallar, skinin oyuna etki eden bir değer taşımasını veri düzeyinde engelliyor.
- Kimlikler (`id`) kayda yazılıyor. Yayımlandıktan sonra değişmemeli.

## 2. Kayıt: ilerleme şeması 5

Skinler ilerleme kaydında, cüzdanın yanında tutuluyor (`PlayerProgress.Garage`, `GarageState`):

```json
"garage": { "ownedSkinIds": ["mini", "retro"], "selectedSkinId": "retro" }
```

- **Sadece id'ler saklanıyor.** Listedeki sıra saklanmıyor. Katalog skin eklese, sırasını değiştirse ya da skin
  kaldırsa bile kimse açmadığı bir skine sahip olmuyor.
- **Ücretsiz skinler listeye yazılmıyor.** Varsayılan skin her zaman sahip olunan bir skin.
- **Bilinmeyen id'ler korunuyor.** Kaldırılıp geri eklenen bir skin yine oyuncunun oluyor.
- **Sağlama toplamı** şema 5'ten itibaren `|skin,skin,…|selected` kısmını da kapsıyor. Elle değiştirilmiş garaj
  verisi tanınıyor ve kaydın hiçbir kısmı kullanılmıyor. Şu durumlar da bozuk kayıt sayılıyor:
  - aynı id iki kez geçiyor;
  - id boş;
  - `selectedSkinId` boş metin ya da sayı.
- **Göç:** Şema 1–4 kayıtlar boş garajla okunuyor; oyuncu varsayılan kamyonla devam ediyor. Bir sonraki kayıt
  güncel şemayı (şema 11, Görev 56) yazıyor. Eski şemaların sağlama toplamı değişmedi.
- **Coin ile alım tek snapshot'ta:** Ödenen coin'ler ve satın alınan skin aynı snapshot'ta yazılıyor. Kayıt
  başarısız olursa ikisi birden yazılmamış oluyor, biri olmadan diğeri kayda geçmiyor.

## 3. Kurallar ve Görev 41 API'si

Motordan bağımsız `GarageService(progress, catalog, economy)` şunları sunuyor:

| Üye | Ne yapıyor |
|---|---|
| `Skins`, `Owned`, `IsOwned(id)` | Katalog sırasıyla skinler, sahip olunanlar |
| `Equipped`, `EquippedId` | Çizilecek skin. Seçili id katalogda yoksa ya da sahip olunmuyorsa varsayılana dönüyor |
| `StatusOf(id)`, `Statuses()` | `SkinStatus`: sahip mi, seçili mi, şu an açılabilir mi (`UnlockRefusal`), `Have/Need` ilerlemesi |
| `CheckUnlock(id)` | `None`, `UnknownSkin`, `AlreadyOwned`, `NotEnoughCoins`, `CoinsUnavailable`, `NotEarnedYet` |
| `Unlock(id)` / `TryUnlock` | Coin skini fiyatını bir kez öder (`EconomyService.TrySpend`, işlem konusu `skin-<id>`); koşullu skin koşul sağlanınca açılır. Açmak seçmek demek değil |
| `UnlockEarned()` | Koşulu sağlanmış tüm ilerleme ve başarı skinlerini açar (coin skinlerini asla). Garaj açılırken çağrılabilir |
| `Equip(id)` | Yalnızca sahip olunan bir skini seçer (`NotOwned`, `UnknownSkin` reddi) |
| `Changed` | Açma ya da seçim olayı |

**Reddedilen bir işlem hiçbir şeyi değiştirmiyor:**

- coin harcanmıyor;
- işlem sayacı ilerlemiyor;
- kayıt yazılmıyor;
- olay tetiklenmiyor.

Bir booster satın alımı sürerken tutulan (held) coin'ler skin alımında kullanılamıyor. Ekonomi kapalıyken
(varsayılan, klasik oyun) coin skinleri alınamıyor (`CoinsUnavailable`). Bu durumda ilerleme ve başarı skinleri yine
açılabiliyor.

Oyun tarafında `GameSessionDriver` aynı API'yi kayıtla birlikte sunuyor:

- `Garage`
- `SkinCatalog`
- `EquippedSkin`
- `TryUnlockSkin(id)`: başarılıysa kaydediyor, `SkinChanged` olayını tetikliyor.
- `TryEquipSkin(id)`: seçim değiştiyse kaydediyor.

Sahne kurucusu `skins.json`'u `SkinCatalogAsset`'e atıyor. Atanmamışsa yerleşik katalog kullanılıyor.

## 4. Modeller: aynı çatı

`TruckModelBuilder.Build(materials, model)` altı modeli kuruyor. Bunlar Unity'nin küp, silindir ve quad
primitive'lerinden yapılıyor. Her modelde ortak olanlar:

- **Pivot ve yön:** Pivot zeminde, tekerleklerin ortasında. Model +Z'ye bakıyor. Bir model birimi bir tasarım
  birimi.
- **Şasi ve kasa:** Şasi, kasa zemini, kasa yanları ve kapak aynı yerde.
- **Yük ankrajı:** `TruckModelBuilder.CargoAnchor` = (0, 7,75, −4,9), 7 birimlik küp. Kasa zemininin üstü tam küpün
  altına denk geliyor.
- **Tekerlekler:** Dört göbek aynı x/z'de. Yalnızca lastik yarıçapı ve genişliği modele göre değişiyor (1,9–2,5).
  Tekerlek zemine değiyor ve `TruckVisual.Roll` kendi yarıçapıyla döndürüyor.
- **Blob gölge:** Aynı ölçüde ve aynı yerde.
- **Ölçü sınırı:** Her model en fazla 11,4 birim geniş (en geniş model 11,0) ve 21,4 ± 0,6 birim uzun. Wild Truck
  işaretinin altında kalıyor.
- **Renklendirme:** Kabin ve kaput kasanın rengini alıyor (`Paint`), kasa koyu tonunu (`Trim`), tavan ve kasa ağzı
  açık tonunu (`Accent`). Skin kasanın rengini asla değiştirmiyor, çünkü renk oyun bilgisi.
- **Bilinmeyen model:** Bilinmeyen bir model id'si klasik modeli kuruyor.

`TruckVisual` artık hangi model olduğunu (`Model`) da biliyor. Skin modellerinden önce kaydedilmiş `Truck.prefab`
"classic" sayılıyor. Model sürümü 2 aynı kaldı, yani mevcut prefab yeniden kurulmuyor.

## 5. Sahnede

- **`TruckSkinLibrary`** (Trucks nesnesinde) her model id'sine bir prefab veriyor. Klasik model, sahnenin kendi
  `Truck.prefab`'ı.
- **Prefab'ı olmayan model** çalışma anında bir kez kuruluyor. Gizli ve pasif bir şablon olarak tutuluyor, havuz da
  ondan kopyalıyor. Bu yüzden sahne yeniden kurulmadan da skinler çalışıyor.
- **`ThemeVisualApplier`** her bölüm başında kamyon modelini seçiyor. Temanın kendi `truckVariant`'ı listede varsa o,
  yoksa oyuncunun skin modeli kullanılıyor (şu an tüm temalar `standard`).
- **Yolda kamyon yokken seçilen skin** hemen geçiyor. Yolda kamyon varken seçilen skin bir sonraki bölümde geçiyor;
  model değişimi yoldaki kamyonları geri çağırdığı için oyuncunun altından değiştirilmiyor.

## 6. Editor aracı

- **CubeHaul ▸ Setup ▸ Create Truck Skin Prefabs** her modeli kodda yeniden kurup kaydediyor:
  - klasik model `Art/Prefabs/Truck.prefab`'a;
  - diğerleri `Art/Prefabs/Trucks/Truck-<model>.prefab`'a.

  İşlem tekrar üretilebilir: aynı kod aynı prefab'ları veriyor. Aynı yola kaydedildiği için GUID'ler ve referanslar
  korunuyor.
- **CubeHaul ▸ Setup ▸ Create Game Scene** eksik ya da eski skin prefab'larını kendisi kuruyor ve
  `TruckSkinLibrary`'ye atıyor. Ayrıca `skins.json`'u sürücüye atıyor.
- **Yeni materyal:** Yalnızca `Art/Materials/TruckChrome.mat` ekleniyor. Diğerleri mevcut `Truck*.mat`.

## 7. Materyal paylaşımı, instancing ve havuz

- **Materyal paylaşımı:**
  - Tüm modeller aynı sabit materyalleri paylaşıyor: lastik, cam, far, stop, krom ve gölge.
  - Prefab'larda bunlar `Truck*.mat` asset'leri. Çalışma anında kurulan modellerde
    `TruckModelBuilder.SharedMaterials()` tek bir set üretiyor.
  - Boya, koyu ton ve açık ton materyalleri `TruckFleetView`'da renk başına bir tane. Bunları her model paylaşıyor,
    yani skin sayısı materyal sayısını artırmıyor.
- **Birleştirme ve instancing:**
  - Play'de her modelin hareketsiz parçaları tek mesh'e birleşiyor, materyal başına bir alt mesh oluyor
    (`TruckVisual`, Görev 18). Kamyon başına çizim sayısı modelden bağımsız: gövde, 4 teker, gerekirse kargo ve blob.
  - Birleşik mesh kamyona özel olduğu için GPU instancing gövdede devreye girmiyor. Tekerlekler, kargo küpü ve blob
    gölge paylaşılan mesh ve materyalle (`enableInstancing = true`) instancing'e ve SRP Batcher'a uygun.
  - Parça sayısı en yüksek model, 8 direk ve 4 korkuluk ile `hauler`. Birleşme sayesinde bunun maliyeti
    hissedilmiyor.
- **Havuz:**
  - `TruckPool` model başına tek havuz tutuyor. Model değişince (`UsePrefab`) eski havuz boşaltılıyor.
  - Model yalnızca bölüm başında ya da yolda kamyon yokken değişiyor. Oyun sırasında havuz hiç yeniden kurulmuyor.
  - Bellekte en fazla bir modelin havuzu ve çalışma anında kurulan şablonlar (model başına bir kamyon) duruyor.

## 8. Asset lisansları

Bu görevde dış ya da ticari asset kullanılmadı.

- **Modeller:** Altı model bu projede yazılmış kodla (`TruckModelBuilder`) Unity'nin yerleşik primitive mesh'lerinden
  üretiliyor.
- **Materyaller:** URP Lit/Unlit, düz renkler. Doku yok.
- **Lisans:** Hepsi projenin kendi kodu ve çıktısı. Ek lisans ya da atıf gerektirmiyor.
- **Özgünlük:** Model biçimleri genel araç tiplerinden (pickup, şehir kamyoneti, off-road, elektrikli, kafesli kasa)
  esinlenen özgün low-poly tasarımlar. Belirli bir markanın ya da oyunun aracını kopyalamıyor; isimler de özgün.
- **Gelecek dış modeller:** Bir sanatçının dış bir modeli eklenecekse lisansı bu bölüme yazılmalı. Bunun için
  modelin köküne `TruckVisual` eklenip `TruckSkinLibrary`'ye atanması yeterli.

## 9. Testler

- **EditMode `GarageTests`** (motordan bağımsız, `dotnet test`):
  - `skins.json` ile yerleşik katalog aynı; 4–6 model ve her açılma türü var; skinin oyun alanı yok.
  - Bozuk kataloğun 17 türü reddediliyor (ör. `capacity`, `speed`, `hitbox`, `route` alanları).
  - Bilinmeyen id varsayılana dönüyor.
  - Coin ile tek ödeme; reddedilen açma hiçbir şey ödemiyor; tutulan coin kullanılamıyor; ekonomi kapalıyken coin
    skini alınamıyor.
  - İlerleme, yıldız ve 3 yıldız koşulları çalışıyor; `UnlockEarned` coin harcamıyor.
  - Yalnızca sahip olunan skin seçilebiliyor.
  - Eksik, kaldırılmış ya da sahip olunmayan seçim varsayılana dönüyor.
  - Şema 5 kayıt/okuma, düzenlenmiş garajın reddi, sağlama toplamı ve şema 4 göçü çalışıyor.
  - Aynı bölüm her skin seçiliyken aynı kamyon izini veriyor.
- **PlayMode `TruckSkinTests`** (yalnızca Unity Test Runner):
  - Her model aynı çatıda: ankraj, tekerlek göbekleri, zemin, ölçü, gölge, renk rolleri, collider yok.
  - Bilinmeyen model klasik modeli kuruyor.
  - Şablonlar bir kez kuruluyor ve materyalleri paylaşıyor.
  - Her model aynı yolculuğu aynı karelerde yapıyor ve küp her karede kasanın ankrajında; her model boyanıp
    birleşiyor.
  - Açılan ve seçilen skin sürüyor, kaydediliyor ve yeniden başlatmada geri geliyor; reddedilen açma bir şey
    ödemiyor.
  - Yolda kamyon varken seçilen skin bir sonraki bölümde geçiyor.
  - Eksik skin id'si standart kamyonu sürüyor.

```bash
cd Tools/dotnet && dotnet test CubeHaul.Tests --filter "FullyQualifiedName~GarageTests"
```
