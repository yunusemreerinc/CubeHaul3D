# Temaya Özel 3D Ortamlar (Görev 39)

Oyundaki ve raftaki her tema, oyun alanının çevresinde kendi ortamını gösteriyor: zemin, ışık, dekor ve birkaç ortam
parçacığı.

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
| Fruits | `orchard`: meyve bahçesi | yonca tarlası | meyve ağacı, çilek, ananas, meyve sepeti, karpuz, kiraz | kiraz, üzüm, çilek; geniş ekranda manav tezgâhı, muz, merdiven, ağaçlar |
| Food | `picnic`: piknik | kareli piknik örtüsü | hamburger, içecek, patates kızartması, dondurma, pizza, donut | sos şişeleri, donut; geniş ekranda piknik sepeti, sosisli, pizza |

![Fruits ve Food](environments/fruits-food.jpg)

(Fruits ve Food önizlemesi; Unity ekran görüntüsü değil, bkz. Bölüm 9.)

- Ortam adlandırmayan tema düz ahşap masayı (`table`) gösteriyor. Şu an öyle bir tema yok. Bir temaya ortam vermek themes.json'da tek satırlık bir değişiklik.
- Raftaki 80 temanın (`LevelShelf/themes.json`) hepsinin kendi ortamı var: Numbers'ınki yukarıda, öteki 79'u
  [Bölüm 9](#9-raftaki-temaların-ortamları)'da. Bölümleri oyuna alındığında ortamları hazır.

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

- **Zemin (`ground`):** `wood`, `grass`, `tiles` ya da temalara özel 68 zeminden biri (Bölüm 1.3).
- **Zemin tonu (`groundTint`):** Zemin dokusunu çarpıyor. Temanın kendi `tableTint` değeri de üstüne çarpıyor.
- **Işık (`light`):** Güneşin rengi ve gücü ile üç ortam rengi. Güneşin yönü her ortamda aynı: sol üstten.
- **Ortam parçacığı (`ambient`):** `none`, `leaves`, `petals`, `dust`, `snow`, `bubbles` ya da `confetti`, aynı anda
  yaşayan en fazla sayıyla.
- **Dekor (`props`):**
  - Her prop'un bir türü var: `PropKinds`, 461 tür. İlk 29'unu `PropBuilder` kuruyor, raf temalarının, Fruits'in ve Food'un
    432'si veri (`PropModels`, Bölüm 1.4).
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

### 1.3 Zeminler: `GroundPattern`

- 71 zemin var: ahşap, çim, karo, raf temaları için 66 desen, Fruits'in yoncası (`clover`) ve Food'un kareli örtüsü
  (`gingham`). Bunların 56'sı `GroundPattern.Themes.cs`'de, günlük hayat temalarının 12'si
  (`herringbone` … `keycaps`) `GroundPattern.Daily.cs`'de.
- Her biri kodla üretilen 256×256 bir doku; 240 tasarım biriminde bir tekrar ediyor.
- Testler her zeminde şunları denetliyor: iki yönde de dikişsiz, her üretimde aynı baytlar, ortalama parlaklık 0,7'nin
  üstünde.
- Yeni zemin: `GroundKind`'a bir isim, `GroundPattern.Themed`'e bir desen. Testler onu kendiliğinden kapsıyor.

### 1.4 Prop modelleri: `PropModels`

- Raf temalarının, Fruits'in ve Food'un dekoru veri: her model birkaç katı cisim (kutu, silindir, küre, koni, piramit, yarım küre), her
  cismin yeri, boyu, dönüşü ve rengi var. Renk verilmemişse prop'un kendi rengi kullanılıyor.
- Model kendini ortalıyor, yere oturtuyor ve kutusunu ölçüyor; `PropKinds.All` bu ölçüyü kullanıyor. Kutu elle
  yazılmıyor, dolayısıyla modelle uyuşmaması mümkün değil.
- İki farklı renk aynı düzlemde durmuyor: derinlikleri eşit olduğu için hangisinin çizileceği pikselden piksele değişir,
  yüzey benekli görünür ve titreşir. Üstteki parça 0,1–0,2 birim öne çıkıyor. `PropModels`'takileri bir EditMode testi
  denetliyor; `PropBuilder`'da elle kurulan ilk 29 türe elle dikkat edilmeli.
- Küre, koni, piramit ve yarım küre `PropBuilder`'da az üçgenle bir kez kuruluyor ve paylaşılıyor. Unity'nin küresi 768
  üçgen, buradaki 288. En ağır ortam High'da yaklaşık 90 bin, Low'da yaklaşık 17 bin üçgen.
- Yeni tür: `PropModels`'a bir `Add(...)` satırı. Günlük hayat temalarının (Neighborhood Shops … Symbols) modelleri
  `PropModels.Daily.cs`'de.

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

- 51 isimli, tebeşirimsi renk.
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
| Prop | yalnız `low` olanlar (5–8, rampanın yanında) | + `medium` | hepsi (22–27; raf temalarında, Fruits ve Food'da 33–36) |
| Prop gölgesi | yok (gölge haritası yok) | yalnız büyük prop'lar (≥ 24 birim) | hepsi |
| Ortam parçacığı | yok | sayının %75'i | tam sayı |

- Efektler kapalıyken (Görev 23) ortam parçacığı yok.
- Low, ortamı olan her temada en az 5 prop gösteriyor. İlk beş ortamla `orchard` ve `picnic`'in Low prop türleri hiç ortak değil. Raftakilerle birlikte her
  ortamın zemini (tonuyla) kendine ait ve Low'da en az bir prop türü başka hiçbir ortamda yok; böylece Low'da bile ortamı
  olan her tema ayırt ediliyor.

## 5. Sunum: `EnvironmentView`

`EnvironmentView` masanın nesnesinde duruyor. `ThemeVisualApplier` her bölüm başında temanın ortamını ona
gösteriyor.

1. **Zemin:** `TableView.SetGround` ve tonu uygulanıyor. Zemin değişince doku yeniden üretiliyor ve eskisi yok
   ediliyor.
2. **Işık:** Sahnenin güneşi ve `RenderSettings` ortam renkleri ayarlanıyor.
3. **Dekor:**
   - Kalite seviyesinin çizdiği prop'ları `PropBuilder` kuruyor. Her prop Unity'nin hazır küp ve silindirinden
     ve birkaç az üçgenli cisimden (Bölüm 1.4), türünün kutusunun içinde kuruluyor; bir PlayMode testi her türü ölçüyor.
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
  masanın eski dokusu. Art arda 144 tema ve kalite değişiminde nesne, mesh, materyal ve doku sayısı sabit kalıyor; bir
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

- prop'lar Unity'nin hazır küp ve silindir mesh'lerinden ve kodla kurulan küre, koni, piramit ve yarım kürelerden
- zemin dokuları `GroundPattern` ile, deterministik

Tasarımlar bu proje için özgün. İçe aktarılmış model, doku, ses ya da üçüncü taraf içerik yok, dolayısıyla lisans
yükümlülüğü de yok.

## 7. Testler

- **EditMode — `EnvironmentTests`, 108 test:**
  - dosya = Builtin, bayt bayt
  - ilk temalar, Fruits ve Food → kendi ortamları; ortamsız tema masada kalıyor
  - Low'da bile ayırt edilme
  - her ortam tek bir temanın: iki tema aynı ortamı paylaşmıyor, sahipsiz ortam yok; zemin ve Low'da en az bir prop
    türü yalnız onda (rafa eklenen yeni bir tema ortamsız kalabilir, masayı gösterir)
  - her prop modeli yerde ve kutusunun içinde, renkleri paletten, kullanılmayan model yok
  - hiçbir prop modelinde kameranın gördüğü iki renk aynı düzlemde değil
  - her prop oyun alanının dışında; 11 ekran × 4 açı ekran izdüşümü
  - telefonda Low prop'ları görünüyor
  - parçacık bantları oyun alanından ve çubuklardan uzak
  - Low/Medium/High prop, gölge ve parçacık kuralları
  - palet ve ışık dili
  - dikişsiz, deterministik, açık renk zeminler: 71'inin hepsi
  - bozuk dosyalar: 21 durum
  - themes.json şema 2 ve geri uyumluluk
  - ortam yalnızca görünüş: oturumda ortam alanı yok
- **PlayMode — `EnvironmentSceneTests`, 9 test:**
  - her tür kendi kutusunda ve collider'sız
  - 7 tema × Low/Medium/High
  - ortamı olan 86 tema × Low/Medium/High: kendi ortamı, zemini, parçacığı ve üçgen sınırı
  - aynı temanın sonraki bölümü bir şey kurmuyor; kalite değişince yeniden kuruluyor; efektler kapalı
  - 10 ekranda kurulan geometri oyun alanını ve çubukları kapatmıyor, ortamı olan her temada
  - 6 tur × 8 tema × 3 kalite boyunca bellek sabit
  - Mushroom (klasik bölüm) aynı girdiyle 22 koşuda kare kare aynı iz ve aynı rotalar: masa + 7 ortam × 3 kalite,
    kalite oyunun ortasında da değişiyor
  - bozuk dosya Builtin'e dönüyor; prefab prop'ların yerini alıyor
  - Görev 39 öncesi sahneye ortam ekleniyor

```bash
cd Tools/dotnet && dotnet test CubeHaul.Tests --filter "FullyQualifiedName~EnvironmentTests"
```

## 8. Elle doğrulama (Unity)

1. **CubeHaul ▸ Setup ▸ Create Game Scene** ile sahneyi yeniden kur. Table nesnesinde `Environment View` olmalı ve
   Catalog Asset'i `environments.json` göstermeli.
2. Play'e bas. Oyundaki altı temadan birer bölüm aç. Zemin, ışık ve rampanın yanındaki dekor her birinde
   değişmeli.
3. **Edit ▸ Project Settings ▸ Quality** ile Low, Medium ve High arasında geç:
   - Low'da prop sayısı azalmalı, gölge ve parçacık olmamalı.
   - High'da daha fazla dekor görünmeli; tabletlerde ve geniş pencerelerde iki yanda da.
   - Üst çubuğun (başlık ve düğmeler) arkasında hiçbir dekor olmamalı.
4. Game penceresinde farklı oranlar dene: 9:16, 9:19.5, 3:4 ve 16:9. Dekor tahtayı, rampayı, slotları ve tepsiyi
   hiçbir zaman kapatmamalı.
5. Raftaki ortamları görmek için: **Window ▸ General ▸ Test Runner ▸ PlayMode ▸ EnvironmentSceneTests**. Ya da
   temayı oyuna alıp Play'e bas. Play modunda tek tek bakmak için `EnvironmentView.Show("reef", Color.white)`.

## 9. Raftaki temaların ortamları

Tanımlar `ShelfEnvironments.cs`'de, ortamı olan her tema için bir blok. Bir prop'un yerini, rengini ya da türünü değiştirmek için
satırını düzelt, `environments.json`'ı `EnvironmentCatalog.Write(EnvironmentCatalog.Builtin)` çıktısıyla yenile ve
`EnvironmentTests`'i çalıştır.

- **Low** (6 kadar) rampanın yanında, her telefonda görünüyor.
- **Medium** aynı yere ve tahtanın iki yanındaki şeride 10 küçük prop ekliyor.
- **High** tabletlerde ve geniş pencerelerde iki yanı dolduruyor.
- **Işık** nötre yakın ve temanın kart rengine hafifçe dönük; kart renkleri yakın birkaç tema aynı ışığı paylaşıyor.

| Tema | Ortam | Zemin | Rampanın yanında (Low'da da) | Parçacık |
|---|---|---|---|---|
| Math | `math-class` | kareli kâğıt (`paper`) | abaküs, işlem işaretleri, zar, yazı tahtası | toz |
| Geometry | `shapes` | üçgen döşeme (`triangles`) | piramit, koni, küre, yıldız, küpler, pergel | — |
| Elements | `chemistry-lab` | altıgen karo (`hex`) | deney şişeleri, tüpler, element karoları, atom | kabarcık |
| Planets | `orrery` | yıldız haritası (`stars`) | halkalı ve küçük gezegenler, güneş, teleskop | toz |
| Traffic Signs | `crossroads` | asfalt (`asphalt`) | dur ve uyarı levhaları, trafik lambası, bariyer, koni | — |
| Construction | `building-site` | çakıl (`gravel`) | ekskavatör, kule vinç, beton mikseri, tuğla | toz |
| Sea Life | `reef` | deniz tabanı (`seabed`) | mercanlar, deniz yıldızı, yosun, kabuk | kabarcık |
| Space | `moon-base` | kraterli ay yüzeyi (`moon`) | roket, ay kubbesi, çanak anten, bayrak, göktaşı | toz |
| Vegetables | `farm` | fidanlı tarla (`soil`) | havuç, lahana, korkuluk, sebze kasası | yaprak |
| Amusement Park | `funfair` | parke taşı (`cobble`) | dönme dolap, sirk çadırı, balonlar, patlamış mısır arabası | konfeti |
| Boats | `harbour` | açık su (`water`) | yelkenli, şamandıra, deniz feneri, çapa | — |
| Aircraft | `airfield` | biçilmiş pist çimi (`turf`) | pervaneli uçak, rüzgâr tulumu, bayrak | — |
| Land Vehicles | `railway` | demiryolu çakılı (`gravel`) | buharlı lokomotif, otobüs, sinyal, bariyer | — |
| Instruments | `stage` | nota kâğıdı (`staves`) | davul, nota, hoparlör, sehpa, piyano | — |
| Sports | `stadium` | çizgili saha (`turf`) | futbol topu, kale, basket potası, kupa | — |
| New Year | `winter` | kar (`snow`) | süslü çam, hediye, baston şeker, kardan adam | kar |
| Halloween | `graveyard` | mor parke taşı (`cobble`) | oyma kabak, mezar taşı, hayalet, cadı şapkası, kuru ağaç | yaprak |
| Zoo | `zoo` | çim (`grass`) | zürafa, fil, palmiye, hayvanat bahçesi kapısı | yaprak |
| Sky | `sky-high` | bulutların üstü (`clouds`) | bulut, sıcak hava balonu, uçurtma, gökkuşağı | — |
| Robots | `robot-lab` | metal levha (`metal`) | robot, robot köpek, dişliler, kontrol paneli | — |
| Dinosaurs | `jurassic` | dalgalı kum (`sand`) | dinozor, yumurta, eğrelti, yanardağ, kemik | toz |
| Weather | `weather-station` | yağmur halkaları (`rain`) | şemsiye, yağmur bulutu, rüzgârgülü, anemometre, güneş | — |
| Continents | `atlas` | harita (`map`) | yerküre, harita iğnesi, pusula gülü, yön tabelası | — |
| Clocks | `clock-shop` | parke (`parquet`) | çalar saat, sarkaçlı saat, kum saati, dişli | — |
| Professions | `job-fair` | kaldırım karosu (`tiles`) | aşçı şapkası, baret, şövale, örs, evrak çantası | — |
| Energy | `power-park` | çim (`grass`) | rüzgâr türbini, güneş paneli, pil, elektrik direği | — |
| Buildings | `old-town` | beton (`concrete`) | gökdelen, hisar, dükkân, ağaç | — |
| Retro | `arcade` | yetmişler deseni (`stripes`) | atari kabini, kaset, teyp, eski televizyon | — |
| Spacecraft | `hangar-bay` | hangar panelleri (`panels`) | uzay kapsülü, mekik, uydu, uçan daire | — |
| Emojis | `emoji-square` | puantiye (`dots`) | gülen yüz, kalp, yıldız, konuşma balonu | konfeti |
| Architecture | `ancient-ruins` | mermer (`marble`) | sütun, kırık sütun, dikilitaş, taş kemer | toz |
| Toys | `playroom` | köpük oyun matı (`foam`) | oyuncak ayı, halka kulesi, topaç, sallanan at, blok | — |
| Communication | `signal-street` | dalga deseni (`waves`) | telefon kulübesi, posta kutusu, telefon, radyo kulesi | — |
| Computers | `circuit-board` | devre kartı (`circuit`) | monitör, mikroçip, sunucu, klavye, fare | — |
| Kitchenware | `kitchen` | damalı karo (`checker`) | tencere, çaydanlık, tuzluk, ocak, oklava | — |
| Garden Tools | `potting-yard` | tuğla döşeme (`brick`) | sulama kabı, saksı, kürek, el arabası | yaprak |
| Flowers | `meadow` | çiçekli çayır (`meadow`) | lale, ayçiçeği, papatya, arı kovanı | taç yaprağı |
| Plants | `greenhouse` | ahşap (`wood`) | monstera, kaktüs, bonsai | yaprak |
| Gifts | `gift-wrap` | çizgili hediye kâğıdı (`candy`) | hediye çantası, kurdele, hediye kutusu | konfeti |
| Cells | `microscope-slide` | hücre dokusu (`cells`) | hücre modeli, mikroskop, virüs, petri kabı | kabarcık |
| Organs | `anatomy-room` | altıgen karo (pembe) (`hex`) | kalp, beyin, kemik, anatomi modeli | — |
| Hospital | `hospital-ward` | yeşil karo (`tiles`) | ambulans, ilk yardım çantası, serum askısı, yatak | — |
| School | `classroom` | çizgili defter (`lined`) | okul otobüsü, sırt çantası, yazı tahtası, elma | — |
| University | `campus` | parke (kızıl) (`parquet`) | kep, diploma, kitaplar, kampüs binası | — |
| Factory | `factory-floor` | metal levha (sıcak ton) (`metal`) | bacalı fabrika, varil, forklift, sandık | — |
| Airport | `terminal` | terrazzo (`terrazzo`) | valiz, kontrol kulesi, bagaj arabası, bariyer şeridi | — |
| Library | `reading-room` | desenli halı (`carpet`) | kitaplık, okuma lambası, açık kitap | toz |
| Museum | `museum-hall` | mermer (pembe) (`marble`) | vazo, zırh, vitrin, tablo | — |
| Hotel | `hotel-lobby` | desenli halı (kızıl) (`carpet`) | resepsiyon zili, oda kapısı, anahtarlık, yatak | — |
| Puzzles | `puzzle-table` | yapboz (`jigsaw`) | yapboz parçası, zekâ küpü, satranç taşları, zar | — |
| Mythical Creatures | `enchanted-wood` | yosun (`moss`) | dev mantar, kristal, ejderha yumurtası, büyücü kulesi, dolmen | taç yaprağı |
| Element Monsters | `elemental-rift` | çatlak zemin (`cracked`) | alev, buz kristali, kaya golemi, yıldırım | toz |
| Cute Monsters | `monster-den` | zikzak (`zigzag`) | tüylü, saplı gözlü ve boynuzlu canavarlar, canavar kapısı | kabarcık |
| Valentine's Day | `love-garden` | kalpler (`hearts`) | kalp ağacı, güller, aşk mektubu, kalp balon | taç yaprağı |
| Birthday | `party` | konfeti (`confetti`) | pasta, parti şapkası, kek, hediye, balonlar | konfeti |
| Mother's Day | `mothers-garden` | karanfil ve papatya desenli örtü (`posies`) | karanfil saksısı, kahvaltı tepsisi, bebek arabası, ördek ailesi, kalpli kupa; geniş ekranda sallanan sandalye, örgü sepeti | taç yaprağı |
| Father's Day | `dads-backyard` | ekose (baklava) kazak örgüsü (`argyle`) | mangal, balık kovası ve olta, gömlek ve kravat, bıyıklı kupa, çadır, penguen baba ve yavrusu; geniş ekranda kamp ateşi, koltuk, kupa | yaprak |
| Street | `street-corner` | kilit taşı kaldırım, sarı hissedilebilir yüzey şeridiyle (`pavers`) | gazete standı, park sayacı, afiş direği, otomat, kedi evi, geri dönüşüm kumbarası; geniş ekranda yaya lambası, bank, sokak lambası | — |
| Commute | `metro-station` | açık karo istasyon zemini, içine döşenmiş üç metro hattı ve duraklarıyla (`routes`) | turnike, bilet makinesi, peron saati, yürüyen merdiven, hat haritası, metro aracı, jetonlar; geniş ekranda bank, bavul, bagaj arabası | — |
| UI Icons | `home-screen` | telefonun ana ekranı: açık renk, yuvarlak köşeli uygulama kareleri (`apps`) | akıllı telefon, dosya klasörü, güç düğmesi, modem, indirme tepsisi, imleç, anahtar; geniş ekranda konuşma balonu | — |
| Labels | `packing-room` | bantlı, üstüne kutu işaretleri basılmış açık renk karton (`cardboard`) | koli, etiket rulosu, uyarı levhası, bant makinesi, palet, açık kutu, sprey, süt kutusu; geniş ekranda forklift | toz |
| Morning | `morning-bedroom` | güneşli, aylı, çizgili yamalardan dikilmiş açık renk yorgan (`quilt`) | dağınık yatak, komodin, terlik, ekmek kızartma makinesi, perdeli pencere, boy aynası, mama kabı; geniş ekranda ütü masası, çalar saat | toz |
| Little Troubles | `mishap-corner` | çatlak, yara bantlı, kahve lekeli açık renk karo (`mended`) | sıkışmış yazıcı, devrilmiş kupa, mumluk, patlak lastik, yırtık poşet, damlayan musluk, kaygan zemin levhası; geniş ekranda ters dönmüş şemsiye | toz |
| Celebrations | `festive-courtyard` | soluk renkli, basamaklı baklavalı kilim (`kilim`) | tuzlu kahve tepsisi, nikah şekeri, kına tepsisi, pide sepeti, şenlik meşalesi; geniş ekranda gelin arabası, dilek ağacı, davul | toz |
| Barbershop | `barber-corner` | kırmızı ve mavi küçük karolu, üstünde saç telleri olan sekizgen karo (`octagons`) | köpüklü tıraş takımı, taraklı kavanoz, rulo havlu, berber direği, su spreyi; geniş ekranda berber koltuğu, kurutma kaskı | toz |
| Grocery | `grocery-aisle` | ok, barkod ve fiyat etiketi desenli açık renk karo (`aisle`) | konserve yığını, un paketi, yağ şişesi, damacana; geniş ekranda market arabası, dolu sepet, market rafı | toz |
| Hobbies | `craft-room` | ilmek ilmek örgü örtü: kalpli, zikzaklı, benekli şeritler (`knit`) | yün yumağı ve şişler, düğme kavanozu, kâğıt turna; geniş ekranda el tezgâhı, kuş evi, nakış kasnağı, model uçak | toz |
| Neighborhood Shops | `shopping-street` | balık sırtı döşenmiş sıcak tonlu tuğla kaldırım (`herringbone`) | çiçek kovası, sakız makinesi, kara tahta, boyacı sandığı; geniş ekranda çizgili tenteli dükkânlar, sepetli bisiklet | — |
| Bazaar | `market-day` | üstüne domates, biber, limon basılmış çuval bezi (`burlap`) | baharat çuvalları, askılı tepside çay, plastik tabure, kefeli terazi, toprak kaplar; geniş ekranda tezgâhlar, pazar arabası, sebze kasası | — |
| Social Media | `social-feed` | konuşma balonları: kalp, onay, ses kaydı, üç nokta (`chat`) | kalpli balon, rozetli zil, mikrofon, fotoğraf makinesi, halka ışık; geniş ekranda oynat düğmesi, baskı fotoğraflar, yükselen grafik | — |
| Indoor Signs | `public-lobby` | yeşil yol çizgili, oklu, yuvarlak işaretli açık renk karo (`wayfinding`) | yangın söndürücü, çıkış levhası, numaratör, el dezenfektanı, güvenlik kamerası; geniş ekranda kat planı, basamaklar, kapı, şerit | — |
| Laundry Symbols | `laundry-room` | üst üste sabun köpükleri (`suds`) | çamaşır sepeti, deterjan, mandal, ütü, çamaşır makinesi; geniş ekranda çamaşır ipi, leğen ve tokaç tahtası, havlular | kabarcık |
| Chores | `tidy-home` | çiçekli, yıldızlı desenli karo (`encaustic`) | paspas ve kovası, tüy toz alıcı, çöp kutusu, süpürge ve faraş, sünger ve sabun; geniş ekranda elektrikli süpürge, bulaşıklık | kabarcık |
| Weekend | `day-off` | sıra sıra yarım güneşler (`sunrise`) | çaydanlık ve ince belli bardaklar, patlamış mısır, dürbün, gitar, tavla; geniş ekranda hamak, plaj şemsiyesi, ışık dizisi | — |
| Seasonal Chores | `village-yard` | dört mevsim yaması: çiçek, güneş, yaprak, kar tanesi (`seasons`) | kavanozlar, üzüm sepeti, koyun, odun kütüğü ve balta; geniş ekranda biber dizisi, saman balyası, salça kazanı, soba | yaprak |
| Cafe | `coffee-corner` | kahve çekirdekleri ve fincan izleri (`beans`) | moka pot, karton bardak, fanuslu pasta, filtre kahve, kahve paketi; geniş ekranda iki kişilik masa, espresso makinesi, kara tahta | — |
| Delivery | `dispatch-depot` | patlatmalı naylon, birkaçı patlamış (`bubblewrap`) | kurye kaskı, posta çuvalı, termal çanta, koli, el arabası; geniş ekranda kurye motosikleti, kargo minibüsü, zarflar | — |
| Gym | `gym-hall` | üç ayrı oyunun çizgileri olan açık renk salon parkesi (`court`) | gülle (kettlebell), yoga matı, matara, pilates topu, spor çantası; geniş ekranda koşu bandı, halter sehpası, kondisyon bisikleti | — |
| Symbols | `big-keyboard` | sıra sıra klavye tuşları (`+`, `#`, `%`, oklar…) (`keycaps`) | ok tuşları, `#`, `%` ve Enter tuşları, soru ve ünlem işareti; geniş ekranda boşluk tuşu, yıldız işareti | — |

![Mother's Day](environments/mothers-day.jpg)

![Father's Day](environments/fathers-day.jpg)

![Street](environments/street.jpg)

![Commute](environments/commute.jpg)

![UI Icons](environments/ui-icons.jpg)

![Labels](environments/labels.jpg)

![Morning](environments/morning.jpg)

![Little Troubles](environments/little-troubles.jpg)

![Celebrations](environments/celebrations.jpg)

![Barbershop](environments/barbershop.jpg)

![Grocery](environments/grocery.jpg)

![Hobbies](environments/hobbies.jpg)

![Neighborhood Shops, Bazaar, Social Media, Indoor Signs, Laundry Symbols, Chores](environments/daily-1.jpg)

![Weekend, Seasonal Chores, Cafe, Delivery, Gym, Symbols](environments/daily-2.jpg)

### Önizleme

Geniş pencere, High. Bu resimler oyunun verisini (zemin, tonlar, ışık, modeller, yerler) aynı kamera açısıyla çizen
küçük bir yazılım çizicisinden; Unity ekran görüntüsü değil. Unity'de gölge ve parlaklık biraz farklı görünebilir.

Oyundaki ve raftaki 86 temanın her birinin tahtasız, rampasız arka planı da aynı çiziciyle 1920×1080 PNG olarak
[`environments/png/`](environments/png) klasöründe, adı temanın kimliği (`cafe.png`). Oyun bunları kullanmıyor ve
kendiliğinden yenilenmiyorlar: bir ortam değişirse resmi eski kalır. Uçuşan parçacıklar (yaprak, kar…) resimlerde yok.

![Raf ortamları, 1](environments/shelf-1.jpg)
![Raf ortamları, 2](environments/shelf-2.jpg)
![Raf ortamları, 3](environments/shelf-3.jpg)
