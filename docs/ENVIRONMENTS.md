# Temaya Özel 3D Ortamlar (Görev 39)

Her tema, oyun alanının çevresinde kendi ortamını gösteriyor: zemin, ışık, dekor ve birkaç ortam parçacığı.

Ortam yalnızca bir görünüş:

- Oturuma, rotalara, tahta koordinatlarına ve dokunmalara hiçbir şey ulaşmıyor.
- Aynı bölüm aynı girdiyle her ortamda, her kalite seviyesinde aynı oyunu veriyor. Bunu bir PlayMode testi kare kare
  denetliyor.

| Tema | Ortam | Zemin | Rampanın yanında (Low'da da) | Medium / High ekler |
|---|---|---|---|---|
| Animals | `wild`: doğal yaşam | sıcak tonlu çim | ağaç, kaya, çalı | rampanın yanında çim tutamı, kaya ve kütük, kenarlarda çim; geniş ekranda gölet ve ağaçlar |
| Nature | `garden`: bahçe | taze çim | çiçek tarhı, budanmış çit, tek çiçekler | tahta boyunca beyaz çit, basamak taşları, çiçek tarhları; geniş ekranda ağaç, çit, bank |
| Cars | `town`: minyatür şehir/garaj | açık renk kaldırım | sokak lambası, yangın musluğu, koniler, bank | rampanın yanında bank, koni, musluk, kenarlarda metal çit; geniş ekranda evler ve garajlar |
| Letters | `desk`: oyuncak/çalışma masası | masanın kendi ahşabı | harf blokları, kalem, silgi, pastel boya, kupa | cetvel, defter, blok, silgi; geniş ekranda daha fazlası |
| Numbers | `workshop`: renkli atölye | sıcak tonlu karo | boya kutuları, kavanoz, alet kutusu, fırça | rampanın yanında alet kutusu, kutu, kavanoz ve fırça, kenarlarda pastel boyalar |

- Fruits ve Food ortam adlandırmıyor, ortamı olmayan her tema da öyle. Bunlar bugüne kadarki düz ahşap masayı
  (`table`) gösteriyor. Bir temaya ortam vermek themes.json'da tek satırlık bir değişiklik.
- Numbers teması rafta (`LevelShelf/themes.json`). Bölümleri oyuna alındığında ortamı hazır.

## 1. Veri: `environments.json`

Dosya `Assets/_CubeHaul/Gameplay/Environments/environments.json`. Kodda aynısı `EnvironmentCatalog.Builtin` olarak
duruyor; bir test dosyanın onun bayt bayt yazılmış hali olduğunu denetliyor.

```json
{ "format": "cubehaul.environments", "schemaVersion": 1, "default": "table",
  "environments": [ { "id": "wild", "name": "Wild", "ground": "grass", "groundTint": "#f3ecd2",
      "light": { "sun": "#fff3e2", "intensity": 1.18, "sky": "#dcd8c4", "equator": "#b9ae98", "ground": "#7d6d58" },
      "ambient": { "kind": "leaves", "count": 14 },
      "props": [ { "kind": "tree", "x": 40, "y": 506, "color": "leaf", "detail": "low" }, … ] } ] }
```

- **Zemin (`ground`):** `wood`, `grass` ya da `tiles`.
- **Zemin tonu (`groundTint`):** Zemin dokusunu çarpıyor. Temanın kendi `tableTint` değeri de üstüne çarpıyor.
- **Işık (`light`):** Güneşin rengi ve gücü ile üç ortam rengi. Güneşin yönü her ortamda aynı: sol üstten.
- **Ortam parçacığı (`ambient`):** `none`, `leaves`, `petals` ya da `dust`, aynı anda yaşayan en fazla sayıyla.
- **Dekor (`props`):**
  - Her prop'un bir türü var: `PropKinds`, 29 tür.
  - Merkezi tasarım koordinatıyla veriliyor (420×900 tasarım ekranı, y aşağı doğru).
  - İsteğe bağlı alanlar: `yaw` (derece) ve `scale` (0,5–2,5).
  - `color` ortak paletten bir isim.
  - `detail` prop'u çizen en düşük kalite seviyesi.

### 1.1 Okuma kuralları: katı, ya hep ya hiç

Dosyada yanlış ya da bilinmeyen bir şey varsa dosya bütünüyle reddediliyor. Nedenler konsola yazılıyor ve oyun
`Builtin` ile devam ediyor. Reddedilen durumlar:

- **Bilinmeyen alan:** Ortamda, ışıkta, parçacıkta ya da prop'ta bilinmeyen bir alan. Örneğin `speed` ya da `hitbox`:
  ortam yalnızca görünüş.
- **Geçersiz değer:**
  - bilinmeyen tür, renk, zemin ya da detay
  - paletin dışında bir renk
  - fazla büyük ölçek
- **Oyun alanına giren prop:** Bölüm 2'deki kurallar.
- **Ortak ışık dilinin dışında bir ışık:** Örneğin turuncu güneş ya da göz alan bir güç.
- **Kimlik sorunları:**
  - geçersiz ya da iki kez geçen bir id
  - `default` `table` değil, `table` ortamı yok ya da `table`'da prop var
- **Parçacık sayısı:** `none` olup parçacık sayısı verilmiş, ya da sayı 48'den fazla.
- **Sürüm:** Daha yeni bir `schemaVersion`.

Yeni bir alan `schemaVersion` ile birlikte geliyor.

### 1.2 Tema dosyası: `visual.environment` (themes.json şema 2)

- Tema, ortamını `visual` içinde adlandırıyor: `"environment": "wild"`.
- Alan isteğe bağlı. Yoksa düz masa gösteriliyor; yazarken de alan yazılmıyor.
- **Şema:** Bu alanla `ThemeSet` şeması 1'den 2'ye çıktı.
  - Şema 1 dosyalar önceki gibi okunuyor; ortamsız oldukları için masa gösteriliyor.
  - Şema 3 ve sonrası "daha yeni" diye raporlanıyor.
  - Geçersiz bir id raporlanıyor ve masa gösteriliyor.
- **Değişen dosyalar:** İki tema dosyası yeniden yazıldı (`Levels/themes.json` ve `LevelShelf/themes.json`).
  Yalnızca `schemaVersion` satırı ve beş temanın `environment` alanı değişti; bölüm listeleri ve level id'leri
  aynen duruyor.

## 2. Oyun alanı korunuyor: `EnvironmentRules`

Kurallar, dekor ve dekordan kameranın gösterdiği her şey için yasak bölgeler tanımlıyor. Bölgelerin hepsi tasarım
biriminde ve 6 birim pay bırakıyor:

- **Tahta:** Üstündeki yol ve kamyonlarla birlikte.
- **Rampa:** Tünelin portalı ve tahtaya inen giriş yolu (tünelin iki yanından 12'şer birim fazlası).
- **HUD sütunu:** Slotların ve tepsinin olduğu, oyuncunun dokunduğu sütun. `HudTop`'tan aşağısı ekranın sonuna kadar,
  tasarım ekranından 40'ar birim geniş; çünkü geniş bir tepsi kaydırılabiliyor.
- **Üst çubuk:** Bölüm başlığı ile R, ‹, › ve hız düğmeleri. Kamera tahtanın uzak kenarını tahta ekranı doldurduğunda
  çubuğun hemen altına oturtuyor. Bu yüzden o kenarın ötesindeki zeminin tamamı, ekranın bütün genişliğinde, çubuğun
  arkasında kalıyor ve oraya dekor konmuyor.

Eğik kamera bir prop'un tepesini ayağından daha yukarıda gösteriyor. Kurallar bu yüzden prop'un ayak izini, yüksekliği
kadar tahtaya doğru süpürüyor: `yükseklik × cot(45°)`.

- 45° desteklenen en yatık açı; oyunun kamerası 55°'de duruyor.
- Bu yüzden rampanın yanındaki ağaç tahtadan biraz uzakta duruyor.

Dekor yalnızca şu yerlere yerleşiyor:

| Bölge | Nerede görünür |
|---|---|
| Rampanın iki yanı, tahta ile slotlar arası | her telefonda |
| Tahtanın sol ve sağındaki 10 birimlik şerit | her telefonda |
| Tasarım ekranının iki yanı | tabletlerde ve geniş pencerelerde |

**Testler**

- **EditMode, motordan bağımsız:** Her prop'un ayak izinin ve kameranın gösterdiği izdüşümünün oyun alanına, üst
  çubuğa ve alt çubuğa (Themes, güçlendiriciler, Settings) girmediği deneniyor:
  - 11 ekranda: 16:9'dan 21:9'a telefonlar; çentikli ve ana çubuklu güvenli alanlar; 4:3 ve 2388 tabletler; kare
    katlanabilir; yatay pencereler; kenar boşluklu 21:9.
  - 45°, 55°, 70° ve 90° kamera açılarında.
- **PlayMode, kurulmuş geometri:** Aynı denetim kurulan prop'ların gerçek sınırlarıyla yapılıyor.
- **Dokunma:** Prop'larda collider yok; dekor hiçbir dokunmayı almıyor. Wild Truck seçimi zaten düzlem ışını
  kullanıyor.
- **Safe Area:** Ortam 3D dünyada, UI'ın güvenli alanına dokunmuyor. Güvenli alanlı ekranlar testlerde var.

## 3. Ortak palet ve ışık dili

**Palet (`EnvironmentPalette`)**

- 31 isimli, tebeşirimsi renk.
- Hiçbiri küplerdeki kadar doygun değil (HSV doygunluğu ≤ 0,45) ve hiçbiri siyaha yakın değil (V ≥ 0,4).
- Tahta ve küpleri ekrandaki en renkli şey olarak kalıyor. Birbirine yakın iki küp rengi gürültülü bir arka planla
  karışmıyor.
- Renk sembolleri küplerde ve kasalarda olduğu gibi duruyor.

**Işık dili (`EnvironmentRules.LightProblems`)**

- Güneş beyaza yakın: her kanal ≥ 0,85, kanallar arası fark ≤ 0,12. Gücü 1–1,3.
- Ortam ışığı açık ve nötre yakın.
- Testler her ortamın güneş gücünün masanınkinin %6'sı içinde kaldığını da denetliyor. Böylece bir resmin renkleri
  her ortamda aynı okunuyor.

## 4. Kalite seviyeleri

| | Low | Medium | High |
|---|---|---|---|
| Prop | yalnız `low` olanlar (5–7, rampanın yanında) | + `medium` | hepsi (22–26) |
| Prop gölgesi | yok (gölge haritası yok) | yalnız büyük prop'lar (≥ 24 birim) | hepsi |
| Ortam parçacığı | yok | sayının %75'i | tam sayı |

- Efektler kapalıyken (Görev 23) ortam parçacığı yok.
- Low her temada en az 5 prop gösteriyor. Low prop türleri ortamlar arasında hiç ortak değil, zeminler de farklı;
  böylece Low'da bile her tema ayırt ediliyor.

## 5. Sunum: `EnvironmentView`

`EnvironmentView` masanın nesnesinde duruyor. `ThemeVisualApplier` her bölüm başında temanın ortamını ona
gösteriyor.

1. **Zemin:** `TableView.SetGround` ve tonu uygulanıyor. Zemin değişince doku yeniden üretiliyor ve eskisi yok
   ediliyor.
2. **Işık:** Sahnenin güneşi ve `RenderSettings` ortam renkleri ayarlanıyor.
3. **Dekor:**
   - Kalite seviyesinin çizdiği prop'ları `PropBuilder` kuruyor. Her prop Unity'nin hazır küp ve silindirinden,
     türünün kutusunun içinde kuruluyor; bir PlayMode testi her türü ölçüyor.
   - Parçalar renk ve gölge ayarına göre tek mesh'te birleştiriliyor. Bütün bir ortam birkaç draw call.
   - Materyaller renk başına bir tane ve instancing açık.
4. **Parçacık:** Ortam parçacıkları tahtanın iki yanında, tasarım ekranının dışındaki iki bantta doğuyor (iki küçük
   ParticleSystem, sayı aralarında paylaşılıyor). Bu yüzden tabletlerde ve geniş ekranlarda görünüyorlar. Ömürleri
   boyunca en çok 18 birim kayıyorlar ve en yüksekteyken bile üst çubuğa, tahtaya ya da slotlara ulaşmıyorlar; bunu
   bir test denetliyor.

**Yeniden kurma ve bellek**

- **Ne zaman kuruluyor:** Aynı ortam aynı kalitede yeniden kurulmuyor; bir temanın sonraki bölümü bedava. Kalite
  seviyesi ya da efekt ayarı değişince ortam kendiliğinden yeniden kuruluyor.
- **Temizlik:** Yeni ortamdan önce eskisinin her şeyi yok ediliyor: nesneler, birleşik mesh'ler, materyaller ve
  masanın eski dokusu. Art arda 108 tema ve kalite değişiminde nesne, mesh, materyal ve doku sayısı sabit kalıyor; bir
  PlayMode testi bunu denetliyor.
- **Pooling:** Gerekmedi. Ortam her bölümde değil, yalnız tema ya da kalite değişince kuruluyor. Kurulum birkaç
  milisaniye ve sonunda birkaç birleşik mesh bırakıyor.

**Prefab ve eski sahneler**

- **Prefab ile değiştirme:** `EnvironmentView.SetPrefab(id, prefab)` ya da Inspector'daki Prefabs listesi. Bir
  ortamın kurulan prop'ları yerine bir prefab gösteriliyor. Zemin ve ışık yine ortamın verisinden geliyor.
- **Görev 39'dan önce kaydedilmiş sahne:** `ThemeVisualApplier` Play modunda masaya bir `EnvironmentView` ekleyip
  sahnenin güneşine ve kalite uygulayıcısına bağlıyor. Yine de sahneyi yeniden kurmak doğru yol: dosyayı ve
  materyalleri sahne kuruyor.

## 6. Lisans

Yeni asset yok. Ortamlardaki her şey kodla üretiliyor:

- prop'lar Unity'nin hazır küp ve silindir mesh'lerinden
- zemin dokuları `GroundPattern` ile, deterministik

Tasarımlar bu proje için özgün. İçe aktarılmış model, doku, ses ya da üçüncü taraf içerik yok, dolayısıyla lisans
yükümlülüğü de yok.

## 7. Testler

- **EditMode — `EnvironmentTests`, 36 test:**
  - dosya = Builtin, bayt bayt
  - beş tema → beş ortam; Fruits ve Food masada kalıyor
  - Low'da bile ayırt edilme
  - her prop oyun alanının dışında; 11 ekran × 4 açı ekran izdüşümü
  - telefonda Low prop'ları görünüyor
  - parçacık bantları oyun alanından ve çubuklardan uzak
  - Low/Medium/High prop, gölge ve parçacık kuralları
  - palet ve ışık dili
  - dikişsiz, deterministik, açık renk zeminler
  - bozuk dosyalar: 21 durum
  - themes.json şema 2 ve geri uyumluluk
  - ortam yalnızca görünüş: oturumda ortam alanı yok
- **PlayMode — `EnvironmentSceneTests`, 8 test:**
  - her tür kendi kutusunda ve collider'sız
  - 5 tema × Low/Medium/High
  - aynı temanın sonraki bölümü bir şey kurmuyor; kalite değişince yeniden kuruluyor; efektler kapalı
  - 10 ekranda kurulan geometri oyun alanını ve çubukları kapatmıyor
  - 6 tur × 6 tema × 3 kalite boyunca bellek sabit
  - Mushroom (klasik bölüm) aynı girdiyle 16 koşuda kare kare aynı iz ve aynı rotalar: masa + 5 ortam × 3 kalite,
    kalite oyunun ortasında da değişiyor
  - bozuk dosya Builtin'e dönüyor; prefab prop'ların yerini alıyor
  - Görev 39 öncesi sahneye ortam ekleniyor

```bash
cd Tools/dotnet && dotnet test CubeHaul.Tests --filter "FullyQualifiedName~EnvironmentTests"
```

## 8. Elle doğrulama (Unity)

1. **CubeHaul ▸ Setup ▸ Create Game Scene** ile sahneyi yeniden kur. Table nesnesinde `Environment View` olmalı ve
   Catalog Asset'i `environments.json` göstermeli.
2. Play'e bas. Animals, Nature, Cars ve Letters temalarından birer bölüm aç. Zemin, ışık ve rampanın yanındaki dekor
   değişmeli; Fruits ve Food düz masada kalmalı.
3. **Edit ▸ Project Settings ▸ Quality** ile Low, Medium ve High arasında geç:
   - Low'da prop sayısı azalmalı, gölge ve parçacık olmamalı.
   - High'da daha fazla dekor görünmeli; tabletlerde ve geniş pencerelerde iki yanda da.
   - Üst çubuğun (başlık ve düğmeler) arkasında hiçbir dekor olmamalı.
4. Game penceresinde farklı oranlar dene: 9:16, 9:19.5, 3:4 ve 16:9. Dekor tahtayı, rampayı, slotları ve tepsiyi
   hiçbir zaman kapatmamalı.
5. Numbers ortamını görmek için: **Window ▸ General ▸ Test Runner ▸ PlayMode ▸ EnvironmentSceneTests**. Ya da Numbers
   temasını oyuna alıp Play'e bas.
