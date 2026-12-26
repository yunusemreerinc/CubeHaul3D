# Bölüm editörü (Görev 21, 59)

**CubeHaul ▸ Level Editor** penceresiyle, kod yazmadan yeni bir resimden oynanabilir bir bölüm dosyası yapılıyor.
Pencerede şunlar var:

- PNG içe aktarma, ızgara önizleme ve düzenleme
- bölüm ayarları ve tepsi üretimi
- çözüm ve zorluk kontrolü
- JSON dışa/içe aktarma
- kataloğa ekleme
- Play Mode'da hemen deneme
- mekanik araçları, elle tepsi, tıklanabilir sorun listesi, çözüm tekrarı (Görev 59)
- boss ve toplu iş sekmeleri (Görev 59)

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
| Levels (Görev 59) | `DraftIssue`, `IssueLocation` | Bölümde yanlış olan her şey, yeriyle: hücre, yol kenarı, kasa, renk ya da ayar. `LevelDraft.Issues()` bölümü oynatmaz, bu yüzden her değişiklikten sonra çalışır |
| Levels | `LevelVerifier`, `SolutionReplay` | Bölüm kazanılabilir mi (§2.2); bulunan çözümün oyunun motorunda adım adım tekrarı |
| Levels | `SupportMatrix` | Üretici ve çözücünün mekanik mekanik ne yaptığı (§2.3). Kodun kendisine sorulur, elle yazılmaz |
| Levels | `MechanicTemplates` | Her mekanik için küçük, oynanabilir başlangıç bölümü (**Start from…**) |
| Levels | `BossDraft`, `LevelBatch` | Boss taslağı; bir klasörün toplu okunması, üretimi ve kontrolü |
| Gameplay | `CatalogState`, `CatalogPublisher` | Yayınlanmış içeriğin durumu; taslağın onunla karşılaştırılması; kataloğa giren tek kapı (§2.4) |
| Editor | `LevelEditorWindow` (`.Tools`, `.Tray`, `.Checks`, `.Publish`, `.Boss`, `.Batch`) | **CubeHaul ▸ Level Editor** (IMGUI) |

Ortak algoritmalar oyunun ve araçların kullandıklarıyla aynı:

- **Üretici:** `LevelBaker` / `LevelBuilder`, cube-hunt `buildLevel`'in C# karşılığı.
- **Çözüm kontrolü:** `GreedySolver`, `solveGreedy`.
- **Zorluk tahmini:** `RandomPlayer.WinRate`, `randomWinRate`; etiket `DifficultyLabels.FromWinRate` ile.
- **JSON:** `LevelDefinitionWriter` / `LevelDefinitionReader`.
- **Doğrulayıcı:** `LevelValidator`.

Aşağıdaki başlıklar her mekaniğin `LevelDraft` işlevleridir; pencerenin araçları (§2.1) bunları çağırır. Bir mekaniğin neden
eklenemediğini `BlockedBy(mekanik)` söyler. Mekanikli bölüm kataloğa yalnızca onaylı içerik planıyla girer (§2.4).

### Gizemli küpler (Görev 42)

- `SetMystery(x, y, reveal)`: küpü `Exposed` ya da `NeighborCollected` kuralıyla gizemli yapar; `None` geri alır. Boş
  hücrede olmaz. Tepsi kalır (küpler ve renkleri aynı), zorluk düşer.
- `SetCell(..., Empty)` o hücrenin gizemini siler; yeni resim (yeniden kantizasyon) listeyi temizler.
- `ToDefinition`: gizemli küp varsa şema v2 + `rules`, yoksa v1. JSON'dan okunan v2 bölüm kurallarıyla gelir.
- `Problems()`: gizemli küpler varken açgözlü çözücü kurallarla tahtayı bitiremiyorsa bunu söyler. Bu editör
  doğrulamasıdır ve renkleri bilir; oyuncu ipucu bilmez ([`MECHANICS.md`](MECHANICS.md) §11).
- Üretim (`LevelBaker`) tepsiyi klasik resim için kurar, zorluğu bölümün kurallarıyla ölçer.
- Örnek bölüm: **CubeHaul ▸ Levels ▸ Play Mystery Sample**.

### Buzlu küpler (Görev 43)

- `SetIce(x, y, layers)`: küpü 1–3 katman buzla kaplar; `0` buzu kaldırır. Boş hücrede, 3'ten fazla katmanla ve
  gizemli küplü taslakta olmaz (birleşim henüz yok); gizemli küp de buzlu taslağa eklenmez. Tepsi kalır, zorluk düşer.
- `IceAt`, `IceCubes`, `HasIce`; `HasMechanics` = gizem ya da buz. `SetCell(..., Empty)` o hücrenin buzunu siler,
  yeniden kantizasyon listeyi temizler. `ToDefinition`: buz varsa şema v2 + `rules.ice`.
- `Problems()`: doğrulayıcı hiç erimeyecek buzu (`ICE_NEVER_MELTS`) zaten bildirir; ardından kurallı çıkmaz analizi ve
  açgözlü çözücü (`GreedySolver.Check`). Çözücü bir kuralı bilmiyorsa "cannot be verified: …" der, asla "çözülebilir"
  demez. **Generate** mesajı mekanikli bölümde "Verified solvable with its mechanics" olur.
- Örnek bölüm: **CubeHaul ▸ Levels ▸ Play Ice Sample**.

### Anahtar ve kilitler (Görev 44)

- `SetKey(x, y, ad)`: küpe adı verilen anahtarı verir; `null` geri alır. Boş hücrede, geçersiz adla, başka küpün tuttuğu
  adla ve gizemli/buzlu taslakta olmaz.
- `SetLock(x, y, ad)`: hücreyi o anahtarla kilitler (küp: kilitli küp, boş hücre: kapı); `null` açar. Gizemli/buzlu
  taslakta olmaz. Gizem ve buz da anahtarlı taslağa eklenmez.
- `KeyAt`, `LockAt`, `KeyCubes`, `Locks`, `HasKeys`; `HasMechanics` anahtarları da sayar. `SetCell(..., Empty)` o
  hücrenin anahtarını siler; kilit kalır ve kapı olur. Yeniden kantizasyon ikisini de temizler. `ToDefinition`: anahtar
  ya da kilit varsa şema v2 + `rules.keys`.
- `Problems()`: doğrulayıcı hiç toplanamayan anahtarı ve hiç açılmayan kilidi (`KEY_NEVER_COLLECTED`,
  `LOCK_NEVER_OPENS`), bilinmeyen anahtarı (`UNKNOWN_KEY`) bildirir; ardından kurallı çıkmaz analizi ve açgözlü çözücü.
- Örnek bölüm: **CubeHaul ▸ Levels ▸ Play Keys Sample**.

### Katmanlı küpler (Görev 46)

- `SetUnder(x, y, renk)`: hücrenin küpünün altına o renkte bir küp koyar (resmin küpü üstteki olur); `-1` kaldırır.
  Boş hücrede, paletin dışındaki renkle ve gizemli/buzlu/anahtarlı taslakta olmaz; bunlar da katmanlı taslağa eklenmez.
- `UnderAt`, `StackedCubes`, `HasStacked`; `HasMechanics` katmanları da sayar. `SetCell(..., Empty)` o hücrenin alt
  küpünü siler, yeniden kantizasyon listeyi temizler. Renk birleştirme/silme alt küpleri de taşır. `ToDefinition`: alt
  küp varsa şema v2 + `rules.stacked`.
- Alt küp eklemek elle yapılmış tepsiyi değiştirmez: üretici katman bilmez (`LevelBaker` reddeder), tepsi elle yapılır (§2.1; `StartTray` başlangıç verir). `Problems()`
  hangi rengin kamyonunun eksik olduğunu söyler (`TRAY_TOTAL_MISMATCH` alt küpleri de sayar).
- Önizleme (`LevelPreview`) alt küpü koyu bir çerçeve olarak, üst küpü içinde çizer; açıklama `· N STACKED` ekler.
- Örnek bölüm: **CubeHaul ▸ Levels ▸ Play Stacked Sample**.

### Yol açılmaları (Görev 47)

- `SetRoadOnCollect(x, y, kenar, toplanacakX, toplanacakY)`: (x, y) sınır hücresinin o kenarını, toplanacak hücrenin
  küpü toplanınca açılacak bir giriş yapar. `SetRoadOnKey(x, y, kenar, ad)`: anahtar kazanılınca. Aynı hücre + kenar
  için koşulu değiştirir. Kenarda olmayan, `edges` ile baştan açık, boş hücrenin toplanması, geçersiz anahtar adı ve
  gizemli/buzlu/katmanlı taslak reddedilir; bunlar da yollu taslağa eklenmez. Anahtarlar eklenebilir (`keys` + `roads`).
- `ClearRoad`, `RoadAt`, `RoadOpenings`, `HasRoads`; `HasMechanics` yolları da sayar. `ToDefinition`: açılma varsa şema
  v2 + `rules.roads` (anahtar da varsa `mechanics` = `["keys", "roads"]`).
- `Problems()` hiç açılmayacak yolu (`ROAD_NEVER_OPENS`) ve anahtarı tutulmayan yolu söyler. Tepsi elle yazılır
  (üretici yol açılmalarını bilmez).
- Önizleme açılma kenarına kesikli tuğla şerit çizer; açıklama `· N ROADS` ekler.
- Örnek bölüm: **CubeHaul ▸ Levels ▸ Play Road Sample**.

### Büyük kapasiteli kamyonlar (Görev 48)

- `SetCargoCapacity(1..4)`: 1 klasik kamyon, 2–4 büyük kamyon (bir turda o kadar küp). Başka bir mekaniği olan taslakta
  reddedilir; büyük kamyonlu taslağa da gizem, buz, anahtar/kilit, katman ve yol eklenmez. Çok renkli tepsiyle birleşmez.
- `CargoCapacity`, `HasBigTrucks`; `HasMechanics` kapasiteyi de sayar. `ToDefinition`: kapasite > 1 ise şema v2 +
  `rules.bigTrucks`; 1'e dönünce bölüm yine klasik (v1).
- Küpler değişmediği için tepsi korunur, zorluk düşer (aynı tepsi büyük kamyonla farklı oynar). Üretici klasik tepsi
  üretir; zorluk bölümün kapasitesiyle ölçülür. `Problems()` açgözlü çözücüyü kapasiteyle oynatır.
- Önizleme açıklaması `· CARGO xN` ekler.
- Örnek bölüm: **CubeHaul ▸ Levels ▸ Play Big Truck Sample**.

### Taktik bütçeli challenge (Görev 49)

- `SetChallenge(bütçe 0..99, taktikler)`: izin verilen taktikler ve maliyetleri (1..99; `hint`, `undo`, `wild-truck`,
  `shuffle`, `add-slot`). Bilinmeyen taktik ya da aralık dışı değer reddedilir; başka bir mekaniği olan taslakta
  reddedilir, challenge taslağına da başka mekanik eklenmez. `ClearChallenge()` bölümü klasiğe (v1) döndürür.
- `Challenge`, `HasChallenge`; `HasMechanics` challenge'ı da sayar. `ToDefinition`: şema v2 + `rules.challenge`.
- Oyun değişmediği için tepsi ve zorluk korunur. Önizleme açıklaması `· BUDGET N` ekler.
- Örnek bölüm: **CubeHaul ▸ Levels ▸ Play Challenge Sample** ([`CHALLENGE.md`](CHALLENGE.md)).

### Boss (Görev 50)

**Boss** sekmesi (§2.5). Aşamalar normal bölüm taslağıdır; `BossDraft` onları `BossValidator` ile denetler, `*.boss.json`
olarak yazar. Örnek: **CubeHaul ▸ Levels ▸ Play Boss Sample** ([`BOSS.md`](BOSS.md)).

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
5. **Generate and verify** (§2.2):
   - **Generate tray** tepsiyi ve zorluğu üretiyor. Sonuç: çözülebilir olarak doğrulandı mı, kolon ve kasa sayısı, kazanma oranı ve etiket, greedy sonucu.
   - **Verify** `solveGreedy` ile çözüyor, `randomWinRate` ile zorluğu ölçüyor; sonucu ve çözümü gösteriyor.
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

     Ne zaman reddettiği §2.4'te.
   - **Test in Play Mode** oyun sahnesini açıp bölümü hemen oynatıyor.

Play Mode'a girip çıkmak Unity'de script'leri yeniden yüklüyor. Pencere düzenlenen bölümü bu sırada JSON olarak
saklayıp geri okuyor; ızgara, palet, ayarlar ve üretilmiş tepsi korunuyor. Kaynak resim dosyası hâlâ yerindeyse
yeniden bağlanıyor, böylece **Read the image again** de çalışmaya devam ediyor. Yarım kalmış, hatalı bir taslak da (dolmamış
tepsi, bilinmeyen anahtar) olduğu gibi geri geliyor; Boss sekmesindeki boss da öyle.

Varsayılanlar: ızgara 32, en çok 6 renk, alfa 128, tüm kenarlar açık, 5 slot, seed 1, shuffle 0,2, hedef kazanma
oranı 1 (kolay). cube-hunt'ın "Your image" ayarları (40 küp, seed 1234, shuffle 0,7, alt kenar, hedef 0,6) pencerede
elle seçilebilir.

### 2.1 Mekanik araçları ve tepsi (Görev 59)

**Grid tools:** sol tık aracı uygular, sağ tık kaldırır.

| Araç | Ne yapar |
|---|---|
| Paint | Fırça rengiyle küp; sağ tık siler |
| Mystery | Gizemli küp; rengi ne zaman görünür: açığa çıkınca ya da komşusu toplanınca |
| Ice | 1–3 katman buz |
| Key | Küp, adı yazılan anahtarı tutar |
| Lock / gate | Küpte kilit, boş hücrede kapı |
| Under layer | Küpün altına fırça renginde ikinci küp |
| Road | Kenar hücresine, sonra yolu açacak küpe tıklanır; ya da bir anahtar seçilir |

- Bölümdeki bir mekanikle birleşmeyen araç kapalıdır ve hangisi yüzünden olduğunu söyler.
- Izgarada `?`, buz katmanı sayısı, `K` ve `L` harfleri görünür; anahtar, kilidi ve kapısı aynı renktedir. **Top / Under
  layer** gösterilen katmanı seçer.
- **Cargo capacity** ve **Challenge budget** (puan ve taktiklerin maliyeti) **Level** bölümündedir.

**Tray:** kasalar kolon kolon, öndeki üstte.

- **Start from the generator** klasik resmin tepsisini verir ve iki katmana göre tamamlar. **New empty tray** boş başlar.
- Bir kasaya tıklayınca renk renk kamyon sayısı yazılır: tek renk klasik kasa, 2–4 renk çok renkli kasa. Kasa taşınır, silinir.
- Her rengin kamyonu küpüyle karşılaştırılır; tutmayan renk yazılır. **Balance** fazlayı arkadan alır, eksiği arkaya ekler.
- Elle değiştirilen tepsi yazarındır: resim ya da ayar değişince silinmez, yalnızca ölçülmüş zorluğu düşer. Üretilmiş tepsi
  eskisi gibi düşer.

### 2.2 Sorunlar ve doğrulama

**Problems** her değişiklikten sonra, kaydetmeden yenilenir. Bir satıra tıklayınca pencere o hücreye, kenara, kasaya, renge ya
da ayara gider ve onu işaretler.

**Verify** arka planda çalışır; **Time limit** ve **Cancel** vardır. Sonuç altı durumdan biridir:

| Durum | Anlamı |
|---|---|
| SOLVED | Kazanan bir oyun, bölümün kendi kurallarıyla ve booster'sız baştan sona oynandı |
| NOT VERIFIED | Açgözlü oyuncu da rastgele oyunlar da kazanamadı. Bölümün çözülemez olduğunun kanıtı **değildir** |
| UNSUPPORTED | Oyunun oynatmadığı bir kural ya da birleşim: iki yönde de iddia yok |
| HAS ERRORS | Bölümde hata var, oynatılmadı |
| OUT OF TIME / CANCELLED | Süre doldu ya da durduruldu |

- Önce açgözlü oyuncu dener. Kazanamazsa **Random tries** kadar rastgele oyun, **Solver seed**'den başlayarak çözüm arar; aynı
  seed aynı çözümü bulur.
- **Replay the solution on the grid** çözümü adım adım gösterir: ızgara, alt katman, buz, kilitler, yollar, slotlar.
- Sonuç yalnızca o andaki bölüm içindir; bölüm değişince "verify it again" yazar.

### 2.3 Destek matrisi

Pencerede **What the generator and the solver support** altında da görünür.

| Mekanik | Üretici | Çözücü | Birleşir | Boss aşaması |
|---|---|---|---|---|
| (klasik) | Tam | Tam | – | Evet |
| mystery, ice, bigTrucks | Kısmi: klasik resmin tepsisi, sonra kurallarla kontrol | Tam | – | Evet |
| keys | Kısmi | Tam | roads | Evet |
| roads | Kısmi | Tam | keys | Evet |
| multiColor, stacked | Yok: tepsi elle | Tam | – | Evet |
| challenge | Tam | Tam | – | Hayır |

### 2.4 Taslak ve yayın

"Yayın" burada oyunun kendi içerik kataloğuna eklemektir; mağazayla ilgisi yoktur.

- Pencerenin başında durum yazar: **DRAFT** (yeni kimlik), **PUBLISHED** (oyundakiyle aynı) ya da oyundakinden farklı bir
  kopya ve farkları (`name`, `picture: 12 cells`, `tray`…). **New id** boş bir kimlik önerir (`fox-2`).
- Kimlik; oyunda, rafta, bir bölümün zorluklarında ya da emekli bölümlerde varsa alınmış sayılır.
- Dışa aktarma `LevelDrafts/` klasöründen başlar. `Assets/_CubeHaul/Levels` ve `LevelShelf` altına elle yazılamaz.
- **Add to catalog** yalnızca şunların hepsi doğruysa ekler: hata yok; bölüm **bu haliyle** doğrulandı ve açgözlü oyuncu
  kazandı; zorluğu ölçüldü; kimlik boş; tema var; yayınlanmış bölümler kilitle uyuşuyor. Mekanikli bölümde ayrıca "content plan
  is approved" kutusu işaretlenmeli ([`MECHANICS.md`](MECHANICS.md)).
- Yalnızca ekler: yeni dosya, temanın sonu, kilidin sonu. Var olan dosya, kimlik ve hash değişmez.

### 2.5 Boss sekmesi

Kimlik, ad, tema ve 2–3 aşama. **Add the level of the Level tab as a stage** açık bölümün kopyasını ekler; **Edit in the Level
tab** aşamayı açar, **Put back** geri koyar. Sorunlar aşamasıyla listelenir; **Verify every stage**, **Test in Play Mode**,
**Save boss JSON…**. Boss buradan yayınlanmaz ([`BOSS.md`](BOSS.md)).

### 2.6 Batch sekmesi

Bir klasördeki `*.level.json` ve `*.png` dosyalarını okur, istenirse hepsine bir tema verir, tepsisi olmayana üretir, doğrular
ve ölçer. Her dosya için sonuç, önizleme ve **Edit** vardır; hazır olanlar birlikte dışa aktarılır ya da kataloğa eklenir (biri
reddedilirse hiçbiri eklenmez). Kaynak dosyalar değişmez.

## 3. Yeni bir resimden bölüm

1. **CubeHaul ▸ Level Editor** → **Import PNG…** → resmi seçin. Izgara boyutunu ve renk sayısını ayarlayıp
   **Read the image again** ile deneyin.
2. Gerekirse hücreleri boyayın ya da silin, benzer renkleri birleştirin.
3. Kimlik, ad ve tema seçin; kenarları, slotları, seed'i ve hedef kazanma oranını ayarlayın.
4. **Generate tray**. Ardından kendiliğinden doğrulanır; "SOLVED" görünmeli.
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
| `LevelAuthoringTests` (50) | EditMode + `dotnet test` | Görev 59. Her mekanik: bölüm yapılıyor, çözülüyor, yazılıp aynen okunuyor, çözümü tekrar oynatılınca kazanıyor. Oyundaki 507 bölüm açılıp yazılınca bayt bayt aynı. Sorunların yeri (bozuk anahtar, erimeyen buz, açık yol, tutmayan renk, imkânsız kapı). Birleşmeyen mekanik eklenmiyor. Elle tepsi ve renk dengesi. Çözüldü, doğrulanamadı, desteklenmiyor, iptal ve süre ayrı. Yayın kapısı: doğrulanmamış, değişmiş, kimliği alınmış ya da plansız mekanikli bölüm girmiyor; yayınlanmış dosya ve hash değişmiyor. Boss ve toplu iş |
| `EditorTestLevelTests` (11) | **PlayMode** | Editörden gönderilen bölüm sahnede başlangıç ekranında oynanıyor, tema menüsü kapalı, dosya bir kez alınıyor. Oynanamaz bölüm uyarıyla reddediliyor, oyun her zamanki gibi açılıyor. Görev 59: her mekaniğin editörde yapılmış bölümü ve bir boss sahnede açılıyor |

## 6. Elle doğrulama

1. **CubeHaul ▸ Level Editor** → **Import PNG…** ile herhangi bir PNG (saydam arka planlı bir simge iyi bir deneme).
2. **Generate tray** → **Test in Play Mode**: bölüm oynanmalı. Play'de ve Play'den çıkınca pencerede ızgara ve
   ayarlar yerinde kalmalı.
3. **Add to catalog** → **CubeHaul ▸ Validate Level Files**: Console'da hata olmamalı. Play'de bölüm, seçilen temanın
   son bölümü olarak görünmeli.
4. **Start from… ▸ Keys** → bir kilidi **Lock / gate** aracıyla `silver` anahtarına bağlayın: **Problems**'ta anahtarı
   olmayan kilit yazmalı, tıklayınca hücre işaretlenmeli. Sağ tıkla kaldırın.
5. **Verify** → **Replay the solution on the grid**: tahta adım adım boşalmalı. **Test in Play Mode** ile oynayın.
6. **Boss** sekmesi: iki **Start from…** bölümünü aşama yapın, **Verify every stage**, **Test in Play Mode**.
7. **Batch** sekmesi: birkaç PNG'li bir klasör seçip **Read, bake and check**; pencere bu sırada donmamalı, **Cancel** durdurmalı.
