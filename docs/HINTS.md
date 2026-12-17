# İpucu (Görev 32)

Oyuncu alt çubuktaki **Hint** düğmesine basınca oyun, o anki gerçek oturumdan bir sonraki iyi dokunuşu arıyor ve o
kasanın çevresine bir halka koyuyor. Üstte kısa bir neden yazıyor. İpucu hiçbir zaman kendisi dokunmuyor, kuralları,
kamyon sırasını, RNG'yi ya da kaydı değiştirmiyor. 44 klasik bölüme, `published-levels.json`'a, `themes.json`'a ve
golden/parity fikstürlerine dokunulmadı.

## 1. Parçalar

| Dosya | Görev |
|---|---|
| `Domain/Board.cs`, `Crate.cs`, `GameEngine.cs` | `Board.Copy()`, `GameEngine.Copy()`: derin kopya (hücreler, sahiplenmeler, ulaşılabilirlik, yol, slotlar, tepsi). Kural değişmedi |
| `Gameplay/Hints/HintSearch.cs` | Arama (`HintSearch`), sonucu (`HintResult`), anahtar (`KeyOf`), metinler (`HintTexts`). Motorsuz |
| `Gameplay/Boosters/BoosterPolicy.cs` | Ortak güçlendirici kuralı: bölüm başına kaç kullanım (`-1` sınırsız), kullanılanlar, `NewLevel()`. Motorsuz |
| `UI/Hints/HintController.cs` | Sahne katmanı: düğme, "Thinking…", halka (+ nabız), üstte kart. Aramayı karelere bölüyor |
| `UI/GameSceneComposer.cs` | Alt çubukta **Hint** düğmesi, `Hints` katmanı |

## 2. Arama

Arama oyunun **oyuncunun gördüğü** kopyası üzerinde çalışır (`GameEngine.CopyAsSeen`, Görev 42): henüz açılmamış
gizemli küpler o kopyada hiç açılmaz ve `Board.OpensUp` onları saymaz. Bu yüzden ipucu oyuncunun görmediği bir rengi
asla ele vermez; renkleri bilen çözüm doğrulaması yalnızca editörde ve doğrulayıcıdadır ([`MECHANICS.md`](MECHANICS.md)).

Sırayla:

1. **Kazanılmış** oyun → `Over / Won`. **Tıkanmış** oyun → `NoMove / Stuck`. Bölümde +1 Slot hâlâ kullanılabiliyorsa
   metin bunu söylüyor (`hint.none.stuck_add_slot`).
2. **Adaylar**: yalnızca şu an dokunulabilen ön kasalar (`GameState.CanTap`: oyun sürüyor, boş slot var). Her biri bir
   kademeye konuyor:
   - 3: rengin ulaşılabilir küpü, o renkte slotta bekleyen kasaların payı düşüldükten sonra bile kasanın tamamına yetiyor
     (`ReachableCount − bekleyen ≥ Count`);
   - 2: o renkten ulaşılabilir küp var ama yetmiyor;
   - 1: şu an yok ama yolda olan ya da toplanacak bir küp o rengi açacak (`Board.OpensUp`);
   - 0: hiç yok.

   Aynı kademede `ulaşılabilir / (1 + aynı renkte bekleyen kasa)` büyük olan önce. Eşitlikte sütun sırası korunuyor,
   yani aynı durum her zaman aynı ipucunu veriyor.
3. Aday yoksa → `Wait`: boş slot varsa tepsi boş (`TrayEmpty`), yoksa slotlar dolu (`SlotsFull`).
4. En iyi aday 0. kademedeyse ve yolda kamyon var ya da bekleyen bir kasa yiyebiliyorsa → `Wait / TrucksWorking`
   (önce onlar yolu açacak).
5. Aksi halde **kopya üzerinde simülasyon**: oyun bir kez kopyalanıyor ve yoldaki kamyonların küpleri toplanmış
   sayılıyor. Her aday, bu kopyanın yeni bir kopyasında oynanıyor: aday kasaya dokunuluyor, sonra temkinli bir
   politikayla (`CarefulPlayer.SafeColumn`, gerekirse `GreedySolver.ChooseTap`) en fazla `maxTicks = 20 000` adım
   oynanıyor. Kazanmazsa aynı kopya `GreedySolver.Solve` ile bir kez daha deneniyor. En fazla `maxCandidates = 8` aday
   deneniyor, en iyi kademeden başlayarak.
   - Bir aday kazanıyorsa → `Tap / WinFound / WinFound`. Bu, "bu dokunuştan sonra kazanan bir yol var" demek: o yol
     kopyada gerçekten oynandı.
   - Hiçbiri kazanmazsa (ya da hiç denenmediyse) en iyi kademedeki aday gösteriliyor, kanıt olmadığı için daha düşük
     güvenle: 3 → `AllReachable / Safe`, 2 → `SomeReachable / Possible`, 1 → `OpensSoon / Possible`,
     0 → `NothingReachable / Risky`.

Güven yalnızca kazanan bir oynayış bulunduysa `WinFound`. "Safe", "bu kasanın kamyonlarının hepsi şu an bir küpe
gidebilir" anlamında; bölümün kazanılacağının garantisi değil. Metinler de bunu söylüyor: "from here it can lead to a clear board", "all its trucks
can reach a cube now", "This crate is the best bet, but it may block a slot".

## 3. Bayat ipucu yok

- `HintResult.StateKey`, aramanın başladığı oyunun anahtarı (`HintSearch.KeyOf`: durum, slotlar, tepsi önleri, kalan ve
  yoldaki küp sayısı, FNV-64). Her dokunuş, giden kamyon, toplanan küp ya da eklenen slot anahtarı değiştiriyor.
- Arama karelere bölünüyor: `Advance()` her çağrıda en fazla bir aday oynuyor. `HintController` kare başına bir kez
  çağırıyor ve önce anahtara bakıyor. Oyun ilerlediyse ya da başka bir bölüm açıldıysa arama atılıyor ve hiçbir şey
  gösterilmiyor. Oyun duraklatılmışken arama da bekliyor.
- Gösterilen ipucu anahtar değişir değişmez (ya da 4 saniye sonra) kalkıyor.
- Ölçüm: en büyük üç bölümde (48 × 48, 2304 küp) bütün arama 4–7 ms sürdü ve ilk adayda bitti. Ana iş parçacığı bir
  karede bundan fazla tutulmuyor.
- Arama yalnızca kopyalarla çalışıyor: gerçek motor, oturum, zamanlayıcı ve kamyon sırası okunuyor ama hiç değişmiyor
  (EditMode'da ikiz oturumlarla sınanıyor).

## 4. Arayüz

- **Hint** düğmesi alt çubukta, **+1 Slot** ile **Undo** arasında (turuncu, 64 × 54; Görev 33'te 72'den daraldı).
  Ölçüler: `SCENE_LAYOUT.md`.
- Basınca üstte "Thinking…" çıkıyor. Sonra:
  - `Tap`: kasanın çevresinde kalın turuncu bir halka (5 birim, iki yanında ince beyaz çizgi; açık ahşapta, krem ve
    mavi kasalarda seçilsin diye) ve üstte nedeni. Ok yok: o öğreticinin dili, oyun içinde halka yeterli. Halka nabız
    gibi büyüyüp küçülüyor; azaltılmış hareket ayarında duruyor;
  - `Wait` / `NoMove` / `Over`: yalnızca metin.
- Halka ve kart dokunuş almıyor: halkanın altındaki kasaya dokunulabiliyor. İpucu asla kendisi dokunmuyor.
- Düğme kapalı: başlangıç ve sonuç ekranlarında, menü açıkken, duraklatılmışken, **öğretici sürerken** (sürücüde bir
  giriş süzgeci varken) ve bölümdeki kullanım bittiğinde.

## 5. Kullanım kuralı (ekonomi yok)

Para ya da ödeme sistemi yok. `BoosterPolicy` ortak bir kapı:

- Varsayılan **ücretsiz ve sınırsız** (`HintController.usesPerLevel = -1`, Inspector'dan değiştirilebiliyor).
- Bir sınır verilirse yalnızca bir kasa gösteren (`Tap`) ipucu bir kullanım sayılıyor; "bekle" ya da "hamle yok" bedava.
- Sayaç her yeni bölümde (yeniden başlatma dahil) sıfırlanıyor. Kayda hiçbir şey yazılmıyor: kayıt şeması değişmedi.
- İleride ekonomi gelince `BoosterKind`'a yeni türler eklenip aynı politika kullanılabilir. `hint.none_left` metni
  buna ayrıldı.

## 6. Metinler

`HintTexts` (İngilizce, anahtar → metin): `hint.button`, `hint.searching`, `hint.tap.*` (5), `hint.wait.*` (3),
`hint.none.stuck`, `hint.none.stuck_add_slot`, `hint.over.won`, `hint.none_left`.

## 7. Testler

```bash
cd Tools/dotnet/CubeHaul.Tests && dotnet test --filter "FullyQualifiedName~HintTests"
```

EditMode (`HintTests`, 20): kopyanın bağımsızlığı; boş slot yok; ulaşılabilir renk yok ama kamyon çalışıyor; yolda
bekleyen toplama bir rengi açıyor; ulaşılabilir renk bekleyecek olandan önce; birden çok doğru seçenek (her seferinde
aynısı); tıkanmış (+1 Slot ile ve onsuz); kazanılmış; boş tepsi; arama sırasında oturum değişimi (dokunuş, kamyon, küp,
slot); aramanın karelere bölünmesi; ipucu oyunu, kamyonları ve sıralarını değiştirmiyor; gösterilen her kasa
dokunulabilir ve onları izlemek 6 bölümü kazanıyor; kullanım kuralı; metinler.

PlayMode (`HintSceneTests`, yalnızca Unity Test Runner'da): halka dokunulabilir bir kasada ve hiçbir şey dokunulmuyor,
kayıt yazılmıyor; oyun ilerleyince ipucu kalkıyor ve geride kalan arama atılıyor; başlangıç ekranında ve öğreticide
ipucu yok; kullanım yalnızca gösterilen kasa için ve bölüm başına sayılıyor.
