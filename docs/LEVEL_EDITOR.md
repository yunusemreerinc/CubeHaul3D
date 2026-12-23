# Bölüm editörü (Görev 21)

**CubeHaul ▸ Level Editor** penceresiyle, kod yazmadan yeni bir resimden oynanabilir bir bölüm dosyası yapılıyor.
Pencerede şunlar var:

- PNG içe aktarma, ızgara önizleme ve düzenleme
- bölüm ayarları ve tepsi üretimi
- çözüm ve zorluk kontrolü
- JSON dışa/içe aktarma
- kataloğa ekleme
- Play Mode'da hemen deneme

Önizleme ve düzenleme Play Mode gerektirmiyor. Pencere yalnızca gösteriyor ve tıklamaları iletiyor. Bütün kurallar
motordan bağımsız `LevelDraft`'ta ve oyunun kullandığı algoritmalarla çalışıyor.

## 1. Parçalar

| Katman | Sınıf | Görev |
|---|---|---|
| Levels (motordan bağımsız) | `ImageScaler` | Resmi küçük bir ızgaraya indiriyor: uzun kenar seçilen küp sayısı, kısa kenar orantılı, ikisi de en az 4 (cube-hunt `pictureFromFile` gibi). Her hücre, kapladığı piksellerin alan ortalaması; renkler alfa ağırlıklı, böylece saydam pikseller kenarları karartmıyor. Unity'nin alttan yukarı satırlarını düzeltiyor |
| Levels | `ImageQuantizer` | cube-hunt'ın `levels/image.ts quantize` fonksiyonunun birebir karşılığı: alfa < eşik (varsayılan 128) boş hücre; deterministik başlangıçlı k-means, en çok k renk; kullanılmayan kümeler atılıyor. `quantize.json` golden'ı TS çıktısıyla birebir doğruluyor |
| Levels | `LevelDraft` | Editördeki bölüm: resimden ya da JSON'dan oluşturma, hücre boyama/silme, renk değiştirme/ekleme/birleştirme, kullanılmayan renkleri atma, ayarlar, üretim, kontroller, sorunlar, JSON. Resim ya da ayar değişince üretilmiş tepsi düşüyor; bölüm ancak yeniden üretilince oynanabilir oluyor |
| Levels | `LevelFiles` | Yeni dosya adı: `level-NN-id.level.json`, son numaradan sonra |
| Gameplay | `ThemeSet.Write`, `ThemeSet.WithLevel` | `themes.json`'ı bugünkü biçimiyle (okuyup yazınca bayt bayt aynı) yazıyor; bölümü bir temanın sonuna ekliyor |
| Presentation | `EditorTestLevel` | "Test in Play Mode": bölüm `Temp/CubeHaul/test-level.json`'a yazılıyor. Oyun sürücüsü onu `Awake`'te alıyor, `Start`'ta başlangıç ekranında oynatıyor; tema menüsü kapalı kalıyor. Yalnızca editörde, bir kez |
| Editor | `LevelEditorWindow` | **CubeHaul ▸ Level Editor** (IMGUI) |

Ortak algoritmalar oyunun ve araçların kullandıklarıyla aynı:

- **Üretici:** `LevelBaker` / `LevelBuilder`, cube-hunt `buildLevel`'in C# karşılığı.
- **Çözüm kontrolü:** `GreedySolver`, `solveGreedy`.
- **Zorluk tahmini:** `RandomPlayer.WinRate`, `randomWinRate`; etiket `DifficultyLabels.FromWinRate` ile.
- **JSON:** `LevelDefinitionWriter` / `LevelDefinitionReader`.
- **Doğrulayıcı:** `LevelValidator`.

### Gizemli küpler (Görev 42, temel destek)

Pencerede henüz araç yok (Görev 59). `LevelDraft` şimdilik test ve basit yazım için şunları sunuyor:

- `SetMystery(x, y, reveal)`: küpü `Exposed` ya da `NeighborCollected` kuralıyla gizemli yapar; `None` geri alır. Boş
  hücrede olmaz. Tepsi kalır (küpler ve renkleri aynı), zorluk düşer.
- `SetCell(..., Empty)` o hücrenin gizemini siler; yeni resim (yeniden kantizasyon) listeyi temizler.
- `ToDefinition`: gizemli küp varsa şema v2 + `rules`, yoksa v1. JSON'dan okunan v2 bölüm kurallarıyla gelir.
- `Problems()`: gizemli küpler varken açgözlü çözücü kurallarla tahtayı bitiremiyorsa bunu söyler. Bu editör
  doğrulamasıdır ve renkleri bilir; oyuncu ipucu bilmez ([`MECHANICS.md`](MECHANICS.md) §11).
- Üretim (`LevelBaker`) tepsiyi klasik resim için kurar, zorluğu bölümün kurallarıyla ölçer.
- **Add to catalog**, gizemli küplü bölümü eklemez (onaylı içerik planı olmadan yayın yok); **Export** ve **Test in
  Play Mode** çalışır. Örnek bölüm için: **CubeHaul ▸ Levels ▸ Play Mystery Sample**.

### Buzlu küpler (Görev 43, temel destek)

- `SetIce(x, y, layers)`: küpü 1–3 katman buzla kaplar; `0` buzu kaldırır. Boş hücrede, 3'ten fazla katmanla ve
  gizemli küplü taslakta olmaz (birleşim henüz yok); gizemli küp de buzlu taslağa eklenmez. Tepsi kalır, zorluk düşer.
- `IceAt`, `IceCubes`, `HasIce`; `HasMechanics` = gizem ya da buz. `SetCell(..., Empty)` o hücrenin buzunu siler,
  yeniden kantizasyon listeyi temizler. `ToDefinition`: buz varsa şema v2 + `rules.ice`.
- `Problems()`: doğrulayıcı hiç erimeyecek buzu (`ICE_NEVER_MELTS`) zaten bildirir; ardından kurallı çıkmaz analizi ve
  açgözlü çözücü (`GreedySolver.Check`). Çözücü bir kuralı bilmiyorsa "cannot be verified: …" der, asla "çözülebilir"
  demez. **Generate** mesajı mekanikli bölümde "Verified solvable with its mechanics" olur.
- **Add to catalog** mekanikli bölümü eklemez. Örnek bölüm: **CubeHaul ▸ Levels ▸ Play Ice Sample**.

### Anahtar ve kilitler (Görev 44, temel destek)

- `SetKey(x, y, ad)`: küpe adı verilen anahtarı verir; `null` geri alır. Boş hücrede, geçersiz adla, başka küpün tuttuğu
  adla ve gizemli/buzlu taslakta olmaz.
- `SetLock(x, y, ad)`: hücreyi o anahtarla kilitler (küp: kilitli küp, boş hücre: kapı); `null` açar. Gizemli/buzlu
  taslakta olmaz. Gizem ve buz da anahtarlı taslağa eklenmez.
- `KeyAt`, `LockAt`, `KeyCubes`, `Locks`, `HasKeys`; `HasMechanics` anahtarları da sayar. `SetCell(..., Empty)` o
  hücrenin anahtarını siler; kilit kalır ve kapı olur. Yeniden kantizasyon ikisini de temizler. `ToDefinition`: anahtar
  ya da kilit varsa şema v2 + `rules.keys`.
- `Problems()`: doğrulayıcı hiç toplanamayan anahtarı ve hiç açılmayan kilidi (`KEY_NEVER_COLLECTED`,
  `LOCK_NEVER_OPENS`), bilinmeyen anahtarı (`UNKNOWN_KEY`) bildirir; ardından kurallı çıkmaz analizi ve açgözlü çözücü.
- **Add to catalog** eklemez. Örnek bölüm: **CubeHaul ▸ Levels ▸ Play Keys Sample**.

### Katmanlı küpler (Görev 46, temel destek)

- `SetUnder(x, y, renk)`: hücrenin küpünün altına o renkte bir küp koyar (resmin küpü üstteki olur); `-1` kaldırır.
  Boş hücrede, paletin dışındaki renkle ve gizemli/buzlu/anahtarlı taslakta olmaz; bunlar da katmanlı taslağa eklenmez.
- `UnderAt`, `StackedCubes`, `HasStacked`; `HasMechanics` katmanları da sayar. `SetCell(..., Empty)` o hücrenin alt
  küpünü siler, yeniden kantizasyon listeyi temizler. Renk birleştirme/silme alt küpleri de taşır. `ToDefinition`: alt
  küp varsa şema v2 + `rules.stacked`.
- Alt küp eklemek tepsiyi değiştirmez: üretici katman bilmez (`LevelBaker` reddeder), tepsi elle yazılır. `Problems()`
  hangi rengin kamyonunun eksik olduğunu söyler (`TRAY_TOTAL_MISMATCH` alt küpleri de sayar).
- Önizleme (`LevelPreview`) alt küpü koyu bir çerçeve olarak, üst küpü içinde çizer; açıklama `· N STACKED` ekler.
- **Add to catalog** eklemez. Örnek bölüm: **CubeHaul ▸ Levels ▸ Play Stacked Sample**.

### Yol açılmaları (Görev 47, temel destek)

- `SetRoadOnCollect(x, y, kenar, toplanacakX, toplanacakY)`: (x, y) sınır hücresinin o kenarını, toplanacak hücrenin
  küpü toplanınca açılacak bir giriş yapar. `SetRoadOnKey(x, y, kenar, ad)`: anahtar kazanılınca. Aynı hücre + kenar
  için koşulu değiştirir. Kenarda olmayan, `edges` ile baştan açık, boş hücrenin toplanması, geçersiz anahtar adı ve
  gizemli/buzlu/katmanlı taslak reddedilir; bunlar da yollu taslağa eklenmez. Anahtarlar eklenebilir (`keys` + `roads`).
- `ClearRoad`, `RoadAt`, `RoadOpenings`, `HasRoads`; `HasMechanics` yolları da sayar. `ToDefinition`: açılma varsa şema
  v2 + `rules.roads` (anahtar da varsa `mechanics` = `["keys", "roads"]`).
- `Problems()` hiç açılmayacak yolu (`ROAD_NEVER_OPENS`) ve anahtarı tutulmayan yolu söyler. Tepsi elle yazılır
  (üretici yol açılmalarını bilmez).
- Önizleme açılma kenarına kesikli tuğla şerit çizer; açıklama `· N ROADS` ekler.
- **Add to catalog** eklemez. Örnek bölüm: **CubeHaul ▸ Levels ▸ Play Road Sample**.

### Büyük kapasiteli kamyonlar (Görev 48, temel destek)

- `SetCargoCapacity(1..4)`: 1 klasik kamyon, 2–4 büyük kamyon (bir turda o kadar küp). Başka bir mekaniği olan taslakta
  reddedilir; büyük kamyonlu taslağa da gizem, buz, anahtar/kilit, katman ve yol eklenmez. Çok renkli tepsiyle birleşmez.
- `CargoCapacity`, `HasBigTrucks`; `HasMechanics` kapasiteyi de sayar. `ToDefinition`: kapasite > 1 ise şema v2 +
  `rules.bigTrucks`; 1'e dönünce bölüm yine klasik (v1).
- Küpler değişmediği için tepsi korunur, zorluk düşer (aynı tepsi büyük kamyonla farklı oynar). Üretici klasik tepsi
  üretir; zorluk bölümün kapasitesiyle ölçülür. `Problems()` açgözlü çözücüyü kapasiteyle oynatır.
- Önizleme açıklaması `· CARGO xN` ekler. Pencere aracı yok (Görev 59).
- **Add to catalog** eklemez. Örnek bölüm: **CubeHaul ▸ Levels ▸ Play Big Truck Sample**.

### Taktik bütçeli challenge (Görev 49, temel destek)

- `SetChallenge(bütçe 0..99, taktikler)`: izin verilen taktikler ve maliyetleri (1..99; `hint`, `undo`, `wild-truck`,
  `shuffle`, `add-slot`). Bilinmeyen taktik ya da aralık dışı değer reddedilir; başka bir mekaniği olan taslakta
  reddedilir, challenge taslağına da başka mekanik eklenmez. `ClearChallenge()` bölümü klasiğe (v1) döndürür.
- `Challenge`, `HasChallenge`; `HasMechanics` challenge'ı da sayar. `ToDefinition`: şema v2 + `rules.challenge`.
- Oyun değişmediği için tepsi ve zorluk korunur. Önizleme açıklaması `· BUDGET N` ekler. Pencere aracı yok (Görev 59).
- **Add to catalog** eklemez. Örnek bölüm: **CubeHaul ▸ Levels ▸ Play Challenge Sample** ([`CHALLENGE.md`](CHALLENGE.md)).

### Boss (Görev 50)

Boss aracı yok. Aşamalar normal bölüm olarak hazırlanır, `*.boss.json` içine konur ve `BossValidator` + `BossCheck` ile
denetlenir. Örnek: **CubeHaul ▸ Levels ▸ Play Boss Sample** ([`BOSS.md`](BOSS.md)).

## 2. Pencere

1. **Picture:**
   - **Import PNG…** resmi okuyor. Üç ayar var: **Grid size** (uzun kenar, 4–64), **Max colors** (1–32), **See-through below alpha** (1–255).
   - **Read the image again** bu ayarlarla resmi yeniden okuyor; ızgara düzenlemeleri silinir.
   - **Import level JSON…** var olan bir bölüm dosyasını açıyor.
2. **Grid:** Hücreler pencerede çiziliyor, boş hücreler damalı görünüyor.
   - Sol tık ya da sürükleme seçili fırça rengiyle boyuyor.
   - Sağ tık siliyor (boş hücre).
3. **Palette:**
   - Her renk için fırça seçimi, renk seçici ve onaltılık kod.
   - **Merge into… → Here** bir rengi başka bir renge katıyor.
   - **Add color**, **Remove unused colors**.
4. **Level:**
   - Kimlik ve ad.
   - Tema: `themes.json`'daki temalar.
   - Açık kenarlar (All / Sides / Bottom) ve slot sayısı (1–6).
   - Üretici ayarları: **seed**, **shuffle**, **target win rate**, tepsi kolonları, aday sayısı.
5. **Generate and check:**
   - **Generate tray** tepsiyi ve zorluğu üretiyor. Sonuç: çözülebilir olarak doğrulandı mı, kolon ve kasa sayısı, kazanma oranı ve etiket, greedy sonucu.
   - **solveGreedy** basit oyuncunun tahtayı bitirip bitirmediğini söylüyor.
   - **randomWinRate** verilen sayıda rastgele oyunun kazanma oranını ve yaklaşık zorluğu veriyor.
6. **Sorunlar:** Bölümü oynanamaz yapan her şey listeleniyor:
   - geçersiz kimlik,
   - küp yok,
   - doğrulayıcı hataları,
   - tepsi yok ya da doğrulanamadı,
   - tema `themes.json`'da yok.
7. **Level file:**
   - **Export JSON…** dosyayı oyunun yazdığı kanonik biçimde yazıyor.
   - **Add to catalog** şunları yapıyor:
     - dosyayı `Levels/Content`'e sonraki numarayla yazıyor,
     - bölümü seçili temanın sonuna ekliyor (`themes.json`),
     - yayın kilidine sona ekliyor (`published-levels.json`),
     - `LevelLibrary.asset`'i yeniden kuruyor.

     Aynı kimlikte bir bölüm varsa reddediyor.
   - **Test in Play Mode** oyun sahnesini açıp bölümü hemen oynatıyor.

Play Mode'a girip çıkmak Unity'de script'leri yeniden yüklüyor. Pencere düzenlenen bölümü bu sırada JSON olarak
saklayıp geri okuyor; ızgara, palet, ayarlar ve üretilmiş tepsi korunuyor. Kaynak resim dosyası hâlâ yerindeyse
yeniden bağlanıyor, böylece **Read the image again** de çalışmaya devam ediyor. Kimliği ya da ayarları henüz geçersiz
olan bir taslak JSON'dan geri okunamıyorsa pencere bunu bir uyarıyla söylüyor.

Varsayılanlar: ızgara 32, en çok 6 renk, alfa 128, tüm kenarlar açık, 5 slot, seed 1, shuffle 0,2, hedef kazanma
oranı 1 (kolay). cube-hunt'ın "Your image" ayarları (40 küp, seed 1234, shuffle 0,7, alt kenar, hedef 0,6) pencerede
elle seçilebilir.

## 3. Yeni bir resimden bölüm

1. **CubeHaul ▸ Level Editor** → **Import PNG…** → resmi seçin. Izgara boyutunu ve renk sayısını ayarlayıp
   **Read the image again** ile deneyin.
2. Gerekirse hücreleri boyayın ya da silin, benzer renkleri birleştirin.
3. Kimlik, ad ve tema seçin; kenarları, slotları, seed'i ve hedef kazanma oranını ayarlayın.
4. **Generate tray**. "Verified solvable" görünmeli. **solveGreedy** ve **randomWinRate** ile kontrol edin.
5. **Test in Play Mode**: bölüm oyun sahnesinde başlangıç ekranında açılır.
6. **Add to catalog**. Ardından yeni dosyayı (`.meta`'sıyla), `themes.json`, `published-levels.json` ve
   `LevelLibrary.asset`'i commit edin.

Birçok bölüm birden yapmak için aynı kod bir paket dosyasından da çalışıyor: Görev 22'nin 25 bölümü böyle yapıldı
([LEVEL_PACK.md](LEVEL_PACK.md)). Paketteki her resim, `pack.json`'daki ayarlarla editörde açılınca aynı bölümü veriyor.

## 4. Araç düzeltmesi

`Tools/ts-reference/scripts/export-golden.ts`, ürettiği listede olmayan dosyaları "stale" sayıp siliyordu. Bu liste
bölüm klasörünü de kapsıyordu; yani CubeHaul'un kendi bölümlerini (`level-11` ve sonrası) silebilirdi. Artık bölüm
klasöründe yalnızca cube-hunt'tan dışa aktarılan `level-01` … `level-10` dosyalarını yönetiyor.

## 5. Testler

| Test | Nerede | Ne sınar |
|---|---|---|
| `LevelEditorTests` (8) | EditMode + `dotnet test` | Kantizasyon TS ile birebir (25 durum: saydam pikseller, birbirine çok yakın renkler, k = 1…8, tek renk, tamamen saydam). Ölçekleyici: oranlar, en az 4, alfa ağırlıklı ortalama, alttan yukarı satırlar. **Kabul:** kodla çizilmiş bir resim → taslak → üretim (doğrulandı) → solveGreedy ve randomWinRate oyunun fonksiyonlarıyla aynı sonucu veriyor → JSON → oyunun deposu okuyor → oyun kuruluyor ve kazanılabiliyor; JSON geri okunuyor, aynı ayarlar aynı tepsiyi veriyor. Düzenlemeler eski tepsiyi düşürüyor, palet tutarlı kalıyor. Sorunlar anlatılıyor. `themes.json` okuyup yazınca aynı; yeni bölüm temaya ekleniyor. Dosya numarası sonuncudan sonra. JSON'dan geri okunan taslak düzenlemelerini koruyor; resim yeniden bağlanınca yeniden okuma, resimden yeni açılmış taslakla aynı ızgarayı veriyor |
| `EditorTestLevelTests` (2) | **PlayMode** | Editörden gönderilen bölüm sahnede başlangıç ekranında oynanıyor, tema menüsü kapalı, dosya bir kez alınıyor. Oynanamaz bölüm uyarıyla reddediliyor, oyun her zamanki gibi açılıyor |

## 6. Elle doğrulama

1. **CubeHaul ▸ Level Editor** → **Import PNG…** ile herhangi bir PNG (saydam arka planlı bir simge iyi bir deneme).
2. **Generate tray** → **Test in Play Mode**: bölüm oynanmalı. Play'de ve Play'den çıkınca pencerede ızgara ve
   ayarlar yerinde kalmalı.
3. **Add to catalog** → **CubeHaul ▸ Validate Level Files**: Console'da hata olmamalı. Play'de bölüm, seçilen temanın
   son bölümü olarak görünmeli.
