# CubeHaul3D — Claude Code / Codex geliştirme görevleri 61–81

**Dayandığı durum:** `main`, `9a41f6b48` (26 Aralık 2026)  
**Önceki liste:** [Görev 29–60](CubeHaul3D_Codex_Claude_Gorev_29-60.md)

Tablo önerilen sırayla dizili: 61–69 ve 81 ilk sürümün işleri, 70–74 yayın, 75–80 yayından sonraya kalabilir. 81 sonradan
eklendi; öteki numaralar değişmesin diye son numarayı aldı.

## 1. Nerede duruyoruz

- **Biten:** Görev 29–57, 59 ve 60 `main`'de. Fruits ve Food'un 3D ortamları da geldi (PR #224); artık altı temanın hepsinin
  ortamı var. Görev 58 (Türkçe ve İngilizce) atlandı; burada Görev 69.
- **Bekleyen:** Görev 24–28 (mobil build, cihaz performansı, mağaza). Burada Görev 70–74.
- **İçerik:** Oyunda 6 tema, 556 bölüm ve 2.485 zorluk dosyası var. Rafta 69 tema ve 8.873 bölüm duruyor
  (27 Aralık 2026, `93ebf670c`; bu liste yazılırken 56 tema ve 8.561 bölümdü).

| Kontrol (26 Aralık 2026) | Sonuç |
|---|---|
| CI, `main` | geçti |
| .NET hızlı testler, NUnit 3.14 / Unity'nin NUnit 3.5'i | 2.687 / 2.298 geçti |
| `Tools/level-format` / `Tools/ts-reference` | 440 / 260 geçti |
| `mechanics report`, `previews`, `tiers` (`--check`) | güncel |
| Unity EditMode ve PlayMode | **çalıştırılmadı** (bu ortamda Unity yok) |
| Telefonda deneme | **kayıtlı sonuç yok** |

## 2. Liste

"Ajan": Unity ve telefon olmadan yapılabilen iş.

| # | Görev | Kim | Önce bitmeli |
|---|---|---|---|
| **61** | Sahneyi güncelle ve bir daha eskimesini önle | Ajan, sonra Unity'de sen | |
| **62** | Açılışta bölümleri bir kez ve gerektikçe oku | Ajan | |
| **63** | CI'nin atladığı testler | Ajan | |
| **64** | Unity'de doğrulama | Sen, sonra ajan | 61 |
| **65** | Ekonomi, Wild Truck ve Shuffle | Karar sende, sonra ajan | 61 |
| **66** | Kare hızı ve ekran kararması | Ajan | |
| **67** | Yarım kalan bölüme devam | Ajan | |
| **68** | İlk dakikalar: bölüm sırası, adlar ve **Next** | Karar sende, sonra ajan | |
| **81** | Bölüm listesi oyuncunun yerinden açılsın, uzun adlar taşmasın | Ajan | |
| **69** | Türkçe ve İngilizce (eski Görev 58) | Ajan | 65, 68, 81 |
| **70** | Uygulama kimliği, ikon ve paket ayarları | Karar sende, sonra ajan | |
| **71** | Build betiği ve ilk Android/iOS build'i | Ajan, sonra Unity'de sen | 70 |
| **72** | Telefonda performans | Telefonla sen, sonra ajan | 62, 66, 71 |
| **73** | İnsanla denge testi | Oyuncularla sen, sonra ajan | 68, 71 |
| **74** | Mağaza hazırlığı | Sen; metinlerde ajan | 69–73 |
| **75** | Boss'ları menüye bağla | Ajan | 61 |
| **76** | Food'a mekanikli bölümler | Ajan | |
| **77** | expansion-8'i ekle (yapıldı, -9 ile birlikte) | Ajan | 62, 68 |
| **78** | Depo boyutu | Karar sende, sonra ajan | |
| **79** | Level Editor'e geri alma | Ajan, sonra Unity'de sen | |
| **80** | Belgeler ve lisans | Ajan; lisans kararı sende | |

## 3. Senden beklenen kararlar

İlk sürümde 61, 62, 63, 66, 67 ve 81 hiçbir karar beklemiyor.

| Görev | Karar | Öneri |
|---|---|---|
| 65 | Ekonomi, Wild Truck ve Shuffle ilk sürümde açık mı? | Açık, ama önce coin dengesi ayarlanmalı |
| 68 | Kazanınca **Next** aynı resmin zoruna mı, sıradaki resme mi gitsin? | Sıradaki resme; "daha zoru" ikinci düğme olsun |
| 64 | CI'ye Unity lisansı eklensin mi? | Evet; PlayMode testleri her değişiklikte koşar |
| 70 | Uygulamanın adı, şirket adı ve paket kimliği | Paket kimliği yayından sonra değiştirilemez |
| 77 | expansion-8 ilk sürüme girsin mi? | Karar verildi: -8 ve -9 birlikte eklendi (27 Aralık 2026) |
| 78 | Raf bu depoda mı dursun? | Ayrı bir depoya taşınsın |
| 80 | Depo herkese açık ve lisansı yok; böyle mi kalsın? | Oyun satılacaksa depoyu özel yap |

## 4. Nasıl kullanılır

Yeni bir oturumda tek görev iste:

```text
docs/CubeHaul3D_Codex_Claude_Gorev_61-81.md dosyasındaki Görev 61'i uygula. Yalnızca bu görevi yap.
```

[29–60 listesindeki](CubeHaul3D_Codex_Claude_Gorev_29-60.md) ortak çalışma talimatı ve sonuç raporu şablonu geçerli. İki yeri
değişti:

- "44 klasik bölüm" yerine yayın kilidindeki bütün bölümler (`published-levels.json`) ve zorluklar
  (`published-tiers.json`) korunur. Kilidi yalnızca 68 ve 73 değiştirebilir, o da onayla.
- Test komutları: `CubeHaul.Tests`'e ek olarak `CubeHaul.UnityNUnitRun`, `Tools/level-format` ve `Tools/ts-reference`.

## Aşama J — İlk sürüm

### Görev 61 — Sahneyi güncelle ve bir daha eskimesini önle

**Neden:** `GameScene.unity` 17 Aralık'tan beri yeniden kurulmadı. `GameSceneComposer` ise sonra Görev 46, 47, 49 ve 50'de
değişti. Kayıtlı sahnede `ChallengeView` ve `BossView` yok. Bu yüzden Letters'ın altı taktik bölümünde (Small c, e, g, i, k
ve "a b c on the Shelf") oyuncu taktik bütçesini ve bedelleri görmüyor; bütçe yetmediğinde **+1 Slot** hiçbir şey söylemeden
çalışmıyor. PlayMode testleri sahneyi kendileri kurduğu için bunu yakalayamıyor.

**Yapılacaklar:**
- `ChallengeView` sahnede yoksa oyun açılırken kurulsun; menü görünümlerini `HomeView` böyle kuruyor. Hata Unity'siz de
  kapanır.
- .NET testi: sahne dosyasındaki betik GUID'lerini `GameSceneComposer`'ın eklediği bileşenlerle karşılaştırsın, eksiği adıyla
  söylesin.
- PlayMode testi: kayıtlı `GameScene`'i yüklesin, Small c'yi başlatsın, bütçe göstergesini bulsun.
- Unity'de sen: **CubeHaul ▸ Setup ▸ Create Game Scene ▸ Rebuild**, sonra sahneyi commit'le. .NET testi bu sahneyle
  birlikte girmeli, yoksa CI kırmızı kalır.

**Kabul:** Small c'de bütçe görünüyor ve reddedilen +1 Slot nedenini söylüyor. .NET testi eski sahnede düşüyor, yenisinde
geçiyor.

### Görev 62 — Açılışta bölümleri bir kez ve gerektikçe oku

**Neden:** Sahne açılırken `LevelLibrary.Load()` üç kez çalışıyor: `GridPresenter.OnEnable`, `RoadView.OnEnable` ve
`GameSessionDriver.Levels`. Her seferinde 3.042 dosyanın hepsi (27,7 MB JSON) okunup doğrulanıyor. İlk ikisi bunu yalnızca ilk
bölümü göstermek için yapıyor. .NET ile bu konteynerde bir okuma 1,35 sn sürdü ve 1,7 GB geçici bellek ayırdı; açılışta
toplam yaklaşık 4 sn ve 5 GB. Telefonda ölçülmedi. Okumadan sonraki işler ucuz: katalog 15–60 ms, her sayfanın hesabı en
çok 35 ms. Her içerik dalgası 300 dosya daha ekliyor.

**Yapılacaklar:**
- Bölümler tek yerde, bir kez okunsun; ızgara ve yol ilk bölümü oradan alsın.
- Önceden üretilen bir dizin dosyası olsun: kimlik, ad, tema, zorluk, küp sayısı (başarımlar her bölümün küp sayısını
  istiyor). Bölümün kendisi oynanacağı zaman okunsun.
- Bütün dosyaların doğrulanması testlerde ve Editor'de kalsın; oyun yalnızca açtığı bölümü doğrulasın.
- Dizin eskiyse CI düşsün (`--check`).
- Ölçüm için `Tools/dotnet`'e küçük bir araç: açılıştaki okuma süresi ve ayrılan bellek.

**Kabul:** Bir test, açılışta hiçbir bölümün iki kez ve hiçbir gereksiz bölümün okunmadığını sayarak gösteriyor. Araçla ölçülen
açılış yükü 100 ms'nin altında (hedef). Rapor öncesini ve sonrasını veriyor.

### Görev 63 — CI'nin atladığı testler

**Neden:** 440 `Tools/level-format` testi ve üç içerik denetimi (`mechanics report --check`, `previews --check`,
`tiers --check`) CI'de koşmuyor. Presentation, UI, Editor ve PlayMode testleri (yaklaşık 29.500 satır) CI'de derlenmiyor bile;
derleme hatası ancak Unity açılınca görülür.

**Yapılacaklar:**
- Bu testleri ve denetimleri `tests.yml`'e ekle. Üç denetim yan yana burada 94 sn sürdü.
- Unity tarafına derleme denetimi ekle. Önceki oturumların kullandığı sahte Unity API'si depoda değil. Görev 64'te CI'ye
  Unity girerse buna gerek kalmaz.

**Kabul:** Bilerek bozulan bir UI dosyası, eskimiş bir önizleme ve bozuk bir şema testi CI'yi ayrı ayrı düşürüyor.

### Görev 64 — Unity'de doğrulama

**Neden:** Yaklaşık 186 PlayMode testi CI'de hiç koşmuyor. Görev 53–57, 59 ve 60'ın sahne testlerinin sonucu bildirilmedi.
Fruits ve Food'un yeni ortamları da Unity'de hiç açılmadı. Elle doğrulama adımları 27 belgeye dağılmış durumda, tek liste
yok.

**Yapılacaklar:**
- Sen: **Test Runner ▸ PlayMode ▸ Run All**. Kalan testlerin adını ve iletisini ajana ver.
- Sen: Fruits'ten ve Food'dan birer bölüm aç; ağaçlar, tezgâh ve masalar resmi ya da yolu kapatmıyor mu, bak.
- Ajan: kalanları düzeltsin; 27 belgedeki adımları ekran sırasıyla, tekrarsız tek bir `docs/MANUAL_CHECKLIST.md`'de toplasın.
- Karara bağlı: CI'de Unity. Projenin sürümü için hazır imaj var (`unityci/editor`, 6000.3.29f1). Lisans bilgisi GitHub
  secret'ı olarak girilir; güncel adımlar [GameCI belgelerinde](https://game.ci/docs/github/activation).

**Kabul:** PlayMode testlerinin hepsi güncel `main`'de geçiyor. Liste bir kez baştan sona uygulandı ve bulunanlar yazıldı.

### Görev 65 — Ekonomi, Wild Truck ve Shuffle

**Neden:** Üçü de bitmiş ama sahnede kapalı (`economy`, `wildTruck`, `shuffle` = 0). Oyuncu garajdaki altı kamyondan ikisini
alamıyor ("Not on sale") ve günlük hediyeyi görmüyor. Haftalık görev, başarım ve Endless coin'leri borç olarak birikiyor.
Bu sürede kazanılan günlük bulmacalar ise sonradan hiç ödenmiyor. Coin değerleri taslak: bölümler toplam yaklaşık 25.000 coin
verebiliyor (556 × 45), coin'le satılan iki kamyon toplam 550 coin.

**Yapılacaklar:**
- Günde 10, 30 ve 90 dakika oynayan üç oyuncu için 30 günlük coin simülasyonu: kazanılan, harcanan, kamyonların alındığı gün.
- Fiyat ve ödül önerisi. Onaydan sonra `economy.json`'a yazılır.
- Açık karar: anahtarları sahnede ve `GameSceneBuilder`'da aç. Kapalı karar: iki kamyonu ve coin geçen metinleri gizle.
- Sahnedeki anahtarların karara uyduğunu denetleyen bir test.

**Kabul:** Garajda alınamayan kamyon yok. Simülasyon raporu depoda. Eski kayıtlar açılıyor ve hiçbir ödül iki kez verilmiyor.

### Görev 66 — Kare hızı ve ekran kararması

**Neden:** Kare hızı hiç ayarlanmıyor; Unity telefonda varsayılan olarak 30 FPS'te çalışır. Ekranın açık kalması da
ayarlanmıyor. Otomatik oyuncuyla 1x hızda, Hard ve Extreme'de dokunulmadan geçen en uzun süre ortanca 31–35 sn, en çok 84 sn
çıktı. Ekran bu sırada kararabilir.

**Yapılacaklar:**
- Kalite düzeyine göre hedef: Low'da 30, Medium ve High'da 60 FPS.
- Bölüm oynanırken ekran açık kalsın; menüde ve duraklatınca sistemin ayarına dönsün.
- Uygulama arka plana geçince oyun duraklasın, dönünce duraklatılmış beklesin. Dönüşte ileri atlama yok:
  `FixedStepClock` uzun kareyi 0,05 sn'ye kırpıyor.
- Uygulama arka plandayken gün ya da hafta değişirse günlük bulmaca, hediye ve haftalık görevlerin yenilendiğini sına.

**Kabul:** Her kalite düzeyinin hedefi ve ekran ayarının oyun durumuna uyması testli. Telefonda ekran, dokunulmadan 2 dakika
açık kalıyor (Görev 72'de denenir).

### Görev 67 — Yarım kalan bölüme devam

**Neden:** Yarım kalan deneme kaydedilmiyor ([NAVIGATION.md](NAVIGATION.md) §3). Telefon uygulamayı kapatırsa oyuncu bölüme
baştan başlıyor. Bölümler uzun: otomatik oyuncu 1x hızda Very Easy'yi ortalama 4,2, Hard'ı 7,7 dakikada bitiriyor.

**Yapılacaklar:**
- Hamleleri, booster'ları ve hız değişimlerini adım numarasıyla kaydet. Simülasyon deterministik olduğu için aynı girdiler
  aynı oyunu verir.
- Kayıt, arka plana geçişte ve belli aralıklarla, var olan güvenli kayıt yoluyla yazılsın.
- Home'daki **Continue** kaldığı yerden açsın. Bölüm dosyası değişmişse yarım deneme silinsin.
- Harcanan booster ve coin iki kez düşmesin, geri de gelmesin.

**Kabul:** Rastgele adımlarda kapatılıp açılan oyun, hiç kapanmayanla aynı duruma ve sonuca varıyor (test). Eski kayıtlar
açılıyor.

### Görev 68 — İlk dakikalar: bölüm sırası, adlar ve Next

**Neden:**
- **Next:** Kazanınca aynı resmin bir üst zorluğuna gidiyor. Yalnızca Next'e basan yeni oyuncu Fish'i beş kez üst üste
  oynuyor; otomatik oyuncuyla 1x hızda bu 31 dakika.
- **Sıra:** Bölümler asıl dosyalarının kazanma oranına göre dizili, ama artık hepsi Very Easy ile başlıyor. Tanınması zor
  resimler başa geliyor: Cars'ın 3. bölümü "Short-Wheelbase Car with Forward-Opening Doors", Fruits'in 4. bölümü "Salal
  Berries with Calyx Stars". Taxi 57., Banana 78., Pizza 81., Fire Truck 83. sırada.
- **Adlar:** 556 adın 156'sı 28 karakterden uzun ve ekranda taşıyor (Görev 81).

**Yapılacaklar:**
- Next'i karara göre değiştir.
- Her temanın ilk 20 bölümünü tanınan ve birbirinden farklı resimlerden seç.
- 28 karakterden uzun adları kısalt. `levelId` değişmez.
- Cars ve Nature'daki birbirine çok benzeyen resimleri geriye al ya da rafa kaldır. Rocket (Cars) ve Ringed Planet (Nature)
  için uygun temayı öner.
- Yeni sırayı ve adları uygulamadan önce onaya sun. Bu görev yayın kilidini bilerek değiştirir; oyun mağazaya çıkmadan
  yapılmalı.

**Kabul:** 28 karakterden uzun ad yok (test). İlk 20'ler onaylı. Eski kayıtlardaki yıldızlar ve kazanılan bölümler yerinde.

### Görev 81 — Bölüm listesi oyuncunun yerinden açılsın, uzun adlar taşmasın

**Neden:**
- **Liste hep baştan açılıyor:** Temaya girince, zorluk sayfasından dönünce ve bölümden çıkınca liste en üste gidiyor. 106
  bölümlük temada liste 6,6 ekran boyunda; 60. bölümün satırı 3,5 ekran aşağıda.
- **Her açılışta bütün kareler kuruluyor:** 106 karenin her biri en az 10 nesne. Galeri aynı işi yalnızca görünen kartlarla
  yapıyor.
- **Uzun adlar taşıyor:** Zorluk sayfası olan 496 bölümün 114'ünde ad üç ya da dört satır tutuyor; ilk satır ekranın üstünden
  taşıyor, son satır resmin üstüne biniyor. Ana ekrandaki devam satırı 556 bölümün 161'inde iki satır olup **Continue**
  düğmesine değiyor. Bunlar yazı tipinin ölçüleriyle hesaplandı, Unity'de bakılmadı.

**Yapılacaklar:**
- Liste, oyuncunun o temadaki yerinden açılsın (`LevelCatalog.ResumeIndexIn` bunu zaten buluyor). Zorluk sayfasından ya da
  bölümden dönünce o bölümün satırı görünsün.
- Yalnızca görünen satırların kareleri kurulsun; örnek `GalleryView` ve `GalleryGrid`.
- Başlık ve devam satırı kutusuna sığana kadar küçülsün, yine sığmazsa "…" ile kısalsın. Görev 68 adları kısaltsa da gerekli:
  28 karakteri geçmeyen 17 ad bile devam satırına sığmıyor, çeviriler daha da uzun olabilir.

**Kabul:** 60. bölümden çıkan oyuncu 60. bölümün satırını görüyor; konum hesabı .NET'te testli. PlayMode testi, 106 bölümlük
temada kurulan kare sayısının ekrana sığanla sınırlı olduğunu ve en uzun adın iki yerde de kutusunda kaldığını gösteriyor.

### Görev 69 — Türkçe ve İngilizce (eski Görev 58)

**Neden:** Oyundaki bütün metinler İngilizce ve koda gömülü. Metinler değişmesin diye 65 ve 68'den, uzun
çeviriler taşmasın diye 81'den sonra yapılmalı.

**Yapılacaklar:** [Görev 58'in metni](CubeHaul3D_Codex_Claude_Gorev_29-60.md) geçerli. Ek bilgiler:
- Metinler Gameplay'deki 15 `*Texts` sınıfında, `MechanicIntros`'ta ve `GarageScreen`, `ScreenNavigation`, `DifficultyTiers`,
  `EconomyProducts`, `HomeView`, `ThemeMenuView`, `GalleryView`, `WeeklyView`, `GarageView` içinde.
- Veri dosyalarındaki adlar da çevrilecek: 6 tema, 6 kamyon ve 556 bölüm.
- `Nunito-Black.ttf` Türkçe harflerin hepsini içeriyor; ★ ☆ ✓ yok.

**Kabul:** İki dilde eksik anahtar yok (test). Dil Ayarlar'dan değişiyor ve yeniden açılışta korunuyor. `tr-TR` altında bölüm
okuma, seed ve golden sonuçları aynı.

## Aşama K — Yayın (eski Görev 24–28)

### Görev 70 — Uygulama kimliği, ikon ve paket ayarları

**Neden:** Şirket adı `DefaultCompany`, paket kimliği boş, ikon yok, açılış ekranı Unity'nin varsayılanı.

**Yapılacaklar:**
- Karardaki ad ve kimlikleri yaz. İkonu ve açılış ekranını oyunun kendi görsellerinden üret, onaya sun.
- Android: IL2CPP ve ARM64; hedef API açıkça 36 ya da üstü. Google Play yeni uygulama ve güncellemelerde
  [31 Ağustos 2026'dan beri API 36 istiyor](https://support.google.com/googleplay/android-developer/answer/11926878).
  Projede şu an "otomatik" (0).
- iOS: en düşük sürüm 15.0 kalabilir. Apple
  [Xcode 26 ve iOS 26 SDK'sı istiyor](https://developer.apple.com/news/upcoming-requirements/).
- Sürüm numarası kuralı. Bu ayarları denetleyen bir .NET testi.
- Sen: mağaza geliştirici hesaplarını şimdiden aç; onay ve Google'ın test süresi zaman alıyor (Görev 74).

**Kabul:** Ayar testi geçiyor. İkon iki platformun istediği boyutlarda.

### Görev 71 — Build betiği ve ilk Android/iOS build'i

**Neden:** Projede build betiği yok ve kayıtlı bir build sonucu yok. İki şey Editor'de doğru görünüp telefonda bozulabilir:
- **Eksik görünüm:** Kod, oyun çalışırken materyallere saydamlık (buz) ve parıltı (Wild Truck, tünel lambası) ekliyor. Unity
  build'e yalnızca materyal dosyalarında gördüğü görünümleri koyar;
  [çalışırken kurulan materyalleri bilmez](https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@14.0/manual/shader-stripping.html).
  Depodaki 9 URP/Lit materyalinin hiçbirinde bu ikisi açık değil. Buz saydam çıkmazsa oyuncu altındaki rengi göremez.
- **Geri hareketi:** Oyun Android'in geri tuşunu klavyenin Escape'i olarak okuyor ve
  [predictive back](https://docs.unity3d.com/ScriptReference/PlayerSettings.Android-predictiveBackSupport.html) açık. Hedef
  API 36 olunca Android 16 eski geri tuşu olayını göndermiyor; yeni hareketi Unity'nin Escape'e çevirip çevirmediği belli
  değil.

**Yapılacaklar:**
- Menüden ve komut satırından çalışan build betiği: Android APK ve AAB, iOS için Xcode projesi.
- İmza anahtarı ve parolalar depoya girmesin; nereden okunduğu belgelensin.
- `_SURFACE_TYPE_TRANSPARENT` ve `_EMISSION` açık birer URP/Lit materyali ekle ve sahneye bağla. .NET testi: kodun
  `EnableKeyword` ile açtığı her özellik, aynı gölgelendiriciyi kullanan bir materyal dosyasında da açık olsun.
- CI'de Unity varsa Android build'i elle başlatılan bir iş olsun. iOS'un son adımı Mac ve Xcode ister.

**Kabul:** APK gerçek bir telefonda açılıyor ve öğretici bitiyor. Buzun altındaki renk görünüyor. Geri hareketi Android
16'da bir önceki sayfaya dönüyor. Rapor paket boyutunu ve en büyük dosyaları veriyor.

### Görev 72 — Telefonda performans

**Neden:** Bugüne kadar telefonda hiçbir ölçüm yapılmadı.

**Yapılacaklar:**
- Biri zayıf, biri orta sınıf iki telefonda ölç: soğuk açılış, 48×48 ve Extreme bölümlerde 1x ve 3x kare hızı, altı
  temanın ortamlarının yükü, bellek, 20 dakikalık oyunda ısınma ve pil.
- En pahalı noktaları düzelt, aynı telefonda yeniden ölç.

**Kabul (önerilen eşikler):** Açılış 5 sn'nin altında. Zayıf telefonda Low ile 30, orta sınıfta Medium ile 60 FPS. 20
dakikada çökme yok. Sonuçlar telefon modeliyle birlikte belgede.

### Görev 73 — İnsanla denge testi

**Neden:** [DIFFICULTY_BANDS.md](DIFFICULTY_BANDS.md)'deki insan testi tablosu boş. Otomatik ölçüm iki soru bırakıyor:
- **Süre:** 1x hızda ortalama Very Easy 4,2, Easy 5,1, Medium 6,7, Hard 7,7, Extreme 7,3 dakika (20 resim).
  Öğreticiden sonraki ilk bölüm (Fish, Very Easy) 3 dakika ve 70 dokunuş. İnsan daha yavaş oynar.
- **Hız farkı:** "Dikkatli oyuncu ek slotsuz kazanır" kuralı yalnızca 3x'te denetleniyor. 1x'te aynı oyuncu 166 Extreme'in
  17'sinde, 166 Hard'ın 3'ünde ve 83 Medium'un 1'inde tıkandı; Easy ve Very Easy'de hiç. Bölümler yine çözülebilir, ama
  varsayılan hızda etiketlerinden zorlar.

**Yapılacaklar:**
- Bütün zorlukları 1x'te de oynat ve tıkananları listele. Medium ve Hard'dakilere yeni tepsi öner. `CarefulPlayer.cs`'teki
  "at every speed" açıklamasını düzelt.
- Sen: 3–5 kişi ilk 10 bölümü telefonda oynasın. Süreyi, tıkandığı yeri, +1 Slot kullanımını ve bıraktığı bölümü yaz.
- Sonuca göre öner: ilk bölümler daha küçük mü olmalı, varsayılan hız 2x mi olmalı?

**Kabul:** Tablo dolu. Medium ve altı 1x'te de dikkatli oyuncuyla kazanılıyor (test). Değişen tepsiler onayla yayınlandı.

### Görev 74 — Mağaza hazırlığı

**Neden:** Mağaza sayfası için hiçbir şey hazır değil.

**Yapılacaklar:**
- Ajan: iki dilde açıklama, ekran görüntüsü planı, gizlilik metni taslağı. Oyunun kodunda ağ çağrısı ve veri toplama yok.
- Sen: hesaplar, yaş derecelendirmesi, veri güvenliği formları, TestFlight ve kapalı test. Google,
  [13 Kasım 2023'ten sonra açılan kişisel hesaplarda](https://support.google.com/googleplay/android-developer/answer/14151465)
  yayından önce en az 12 kişiyle 14 gün kesintisiz kapalı test istiyor.

**Kabul:** Kapalı test sürümü iki mağazada da yüklü ve onaylı.

## Aşama L — Yayından sonraya kalabilir

### Görev 75 — Boss'ları menüye bağla

**Neden:** Boss kuralları, editörü ve testleri hazır, ama tek örnek var (`animals-final`) ve menüden ulaşılamıyor
([BOSS.md](BOSS.md) §5).

**Yapılacaklar:** Temanın sonunda bir giriş, açılma kuralı (öneri: temada 20 bölüm bitirmek) ve ödül. Altı temaya birer boss.

**Kabul:** Boss menüden açılıyor, bitince bir kez ödül veriyor. Yayın kilidi ve bölüm sırası değişmiyor.

### Görev 76 — Food'a mekanikli bölümler

**Neden:** Öteki beş temanın 12'şer mekanikli bölümü var, Food'un hiç yok.

**Yapılacaklar:** Food için 12 mekanikli bölüm. Yeni mekanik birleşimi bu göreve dahil değil.

**Kabul:** Yeni bölümler `mechanics report --check`'ten geçiyor. Var olan bölümler ve kilitleri değişmiyor.

### Görev 77 — expansion-8'i ekle

**Durum (27 Aralık 2026):** Yapıldı. `-8` ve sonradan gelen `-9` birlikte eklendi: 1140 bölüm, 100'ü oyunda, 1040'ı rafta
([LEVEL_PACK.md](LEVEL_PACK.md)). 28 karakterden uzun 617 ad önce kısaltıldı. Görev 62 ve 68 beklenmedi: açılış süresi bu
bölümlerle ölçülmedi, Görev 62 yapılırken 781 bölüm ve 3610 zorluk dosyasıyla ölçülmeli.

**Neden:** `LevelsToBeAdded/active-theme-expansion-8` 57 temada 570 bölümle bekliyor: 50'si oyundaki temalar, 520'si raf için.
Acil değil: oyunda 1x hızda yaklaşık 250 saatlik içerik var (20 resimlik örneklemden tahmin). Yeni bölümler Theme Master'ı
henüz almamış oyuncunun hedefini de uzatıyor.

**Yapılacaklar:** Oyundaki temalara gelecekleri Görev 68'deki tanınırlık ve ad kurallarıyla seç; kalanlar rafa. Sonra klasör,
önceki dalgalardaki gibi silinsin.

**Kabul:** Bütün denetimler geçiyor. Açılış süresi Görev 62'nin hedefinde kalıyor.

### Görev 78 — Depo boyutu

**Neden:** Depo GitHub'da 1,7 GB ve yaklaşık 95.000 dosya. `LevelShelf` tek başına diskte 2,2 GB; bunun 1,6 GB'si önizleme
resmi. Her CI işi depoyu çekmeye yaklaşık 55 sn harcıyor ve her koşuda dört iş var.

**Seçenekler:**
- **Ayrı depo (öneri):** `LevelShelf` ve bekleyen paketler ikinci bir depoya taşınır. `shelve` ve `unshelve` oradan çalışır.
- **Önizlemesiz raf:** Raftaki resimler silinir, tema oyuna dönerken yeniden üretilir. `ShelfTests` buna göre değişir.
- **Olduğu gibi bırakmak.**

Silinen dosyalar git geçmişinde kalır. Geçmişi de küçültmek force-push ister; önermiyorum.

**Kabul:** Raftan bir tema alıp geri koymak dosyaları bayt bayt aynı bırakıyor. CI'nin çekme süresi önce ve sonra raporlu.

### Görev 79 — Level Editor'e geri alma

**Neden:** Editörde geri alma yok; yanlış bir fırça darbesi elle düzeltiliyor. Pencere Görev 59'dan beri Unity'de denenmedi.

**Yapılacaklar:** `LevelDraft` üzerinde geri al ve yinele (motordan bağımsız, testli), pencerede kısayolları. Sonra Unity'de
[LEVEL_EDITOR.md](LEVEL_EDITOR.md)'deki elle adımlar ve `LevelSources/mechanics` taslakları.

**Kabul:** Her düzenleme aracı geri alınınca taslak bayt bayt eski hâline dönüyor (test).

### Görev 80 — Belgeler ve lisans

**Neden:** README görev görev eklenmiş notlardan oluşuyor; oyunun ne olduğunu ve nasıl açılacağını anlatan bir giriş yok.
[UNITY_PROJECT.md](UNITY_PROJECT.md) hâlâ 19 bölüm, 2776 EditMode ve 85 PlayMode testi yazıyor. [PORTING_PLAN.md](PORTING_PLAN.md)
G-10'u "Henüz yok" gösteriyor, oysa `quantize.json` var. Depo herkese açık ve LICENSE dosyası yok.

**Yapılacaklar:** README'ye giriş, kurulum, test ve belge dizini. Eskiyen sayılar güncellensin ya da kaldırılsın. Lisans
kararına göre LICENSE. GitHub'da `main`'e birleşmiş 25 dal duruyor; onaylarsan silinsin.

**Kabul:** Projeyi ilk kez gören biri README ile oyunu açıp testleri koşabiliyor.

## Listeye alınmayanlar

- **Kendi fotoğrafından bölüm:** ilk sürümün dışında bırakılmıştı, öyle kalıyor.
- **iOS'ta hafif titreşim:** yerel eklenti ister ([FEEDBACK.md](FEEDBACK.md)).
- **Reklam, uygulama içi satın alma, çevrimiçi hesap:** önceki listede de kapsam dışıydı.
