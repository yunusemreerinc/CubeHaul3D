# Son hamleyi geri alma (Görev 33)

**Undo**, oyunu son kasa dokunuşundan hemen önceki ana döndürüyor. Bu bir oturum checkpoint'i: sahnedeki nesneler
kaydedilmiyor, görünümler geri gelen oturumdan yeniden kuruluyor. Kurallar, kamyon sırası, kayıt şeması, 44 klasik
bölüm, `published-levels.json`, `themes.json` ve golden/parity fikstürleri değişmedi.

## 1. Parçalar

| Dosya | Görev |
|---|---|
| `Gameplay/Session/GameSession.cs` | `Copy()`: oturumun bağımsız tam kopyası. `IsRestored`: geri alınmış bir oturum mu |
| `Gameplay/Trucks/TruckMotion.cs` | `Copy()`: kamyonun durduğu yer, bacağı, yönü, yükleme süresi, yükü (rota ve yol paylaşılıyor, değişmiyorlar) |
| `Gameplay/Session/TruckFleet.cs` | Kopya kurucu: rampa kuyrukları sırasıyla, şerit sayaçları, yoldaki kamyonlar güncelleme sırasıyla |
| `Gameplay/Session/DispatchScheduler.cs` | `Copy()`: slot bekleme süreleri, uçan kasalar dokunuş sırasıyla |
| `Gameplay/Session/FixedStepClock.cs` | `Remainder`: sayılmış ama adımlanmamış gerçek saniye |
| `Gameplay/Undo/SessionUndo.cs` | `SessionCheckpoint` (donmuş kopya), `SessionUndo` (son hamle), `UndoBlock` (neden), `UndoTexts`. Motorsuz |
| `Gameplay/Boosters/BoosterPolicy.cs` | `BoosterKind.Undo` |
| `Gameplay/Hud/HudModel.cs` | Geri alınmış oturumda kasaların başlangıç sayıları (doluluk çubuğu) ve uçuşları önceki modelden alınıyor |
| `Presentation/Session/GameSessionDriver.cs` | Dokunuş geri almadan geçiyor; `Undo()`, `UndoBlocker`, `CanUndo`, `UndoPolicy`, `Undone` |
| `Presentation/Trucks/TruckFleetView.cs` | `Adopt()`: oturumdaki kamyonları olduğu yerde gösteriyor |
| `UI/Undo/UndoController.cs` | Alt çubuktaki ve tıkanma panelindeki **Undo**; yapılamıyorsa nedeni üstte kısa bir kartta |
| `UI/GameFlowView.cs`, `UI/GameSceneComposer.cs` | Tıkanma panelinde Undo; alt çubukta Undo düğmesi |

## 2. Checkpoint'te ne var

`GameSession.Copy()` oyunun nasıl süreceğini belirleyen her şeyi kopyalıyor:

- **Tahta:** hücreler, sahiplenilen (claimed) hücreler, ulaşılabilirlik, derinlik, yol, kalan ve bekleyen (pending) küp
  sayıları.
- **Tepsi ve slotlar:** her kasa kimliği, rengi ve kalan kamyon sayısıyla; oyunun durumu.
- **Zamanlayıcı:** her slotun bekleme süresi ve slotlarına uçan kasalar (ilerlemeleriyle).
- **Kamyonlar:** rampada bekleyenler (şerit sırasıyla), yoldakiler (güncelleme sırasıyla), yükleyenler ve eve dönenler;
  konum, yön, hedef nokta, yükleme süresi, yük, kilometre; şerit sayaçları.
- **Oturum:** hız (1x/2x/3x), gerçek ve simülasyon zamanı, adım sayısı, panel gecikmesi, +1 Slot kullanıldı mı.
- **Saat:** `FixedStepClock`'ta sayılıp adımlanmamış kalan süre.

Kurallarda rastgelelik (RNG) yok, bu yüzden başka bir şey gerekmiyor. Geri alınan oturum, dokunuş hiç yapılmamış gibi
adım adım aynı oyunu oynuyor (EditMode'da ikiz oturumlarla ve aynı girdinin yeniden oynanmasıyla sınanıyor).

Checkpoint donmuş: alındıktan sonra hiç değişmiyor ve her `Restore()` yeni bir kopya. Hız da checkpoint'in parçası:
dokunuştan sonra hız değiştirildiyse geri alma eski hızı da geri getiriyor (aynı girdinin aynı oyunu vermesi için).

## 3. Ne zaman

- Checkpoint, oyuncunun **geçen** her kasa dokunuşundan hemen önce alınıyor (`GameSessionDriver.Tap` →
  `SessionUndo.Tap`). Reddedilen dokunuş (boş sütun, slotlar dolu, oyun bitmiş) önceki checkpoint'i bırakıyor. Otomatik
  oyuncunun dokunuşları geri alınamıyor.
- Yalnızca **son hamle, bir kez** geri alınıyor. Geri alınan oyunda yeni bir dokunuş yeniden geri alınabiliyor.
- Kamyonlar yoldayken, küpler sahiplenilmiş ya da toplanmışken de geri alınabiliyor: hepsi checkpoint'te. Dokunuştan
  sonra toplanan küpler tahtaya geri dönüyor, o zamandan beri gönderilen kamyonlar yok oluyor. Hiçbir küp iki kez
  toplanmıyor, hiçbiri kaybolmuyor.
- **Tıkanmış** oyun geri alınabiliyor: kayıt yok, tıkanma panelinde de bir **Undo** var.
- **Kazanılmış** oyun (son küp toplandı) geri alınamıyor: bölüm tamamlanmış olarak kaydediliyor.
- Hamleden sonra **+1 Slot** kullanıldıysa geri alınamıyor: geri almak güçlendiriciyi geri verirdi.
- Hamleden sonra bir **joker kamyon** gönderildiyse de geri alınamıyor (Görev 34, `WILD_TRUCK.md`), aynı nedenle.
- Hamleden sonra **tepsi karıştırıldıysa** da geri alınamıyor (Görev 35, `SHUFFLE.md`, `UndoBlock.ShuffleSince`), aynı
  nedenle.
- Yeniden başlatma, başka bölüm, Leave: geri alınacak bir şey yok.
- Başlangıç ekranında, menü açıkken, duraklatılmışken ve **öğreticide** yok.

**Boss (Görev 50):** undo aşamanın başından geriye gitmez; aşama geçişinde kapalıdır ([BOSS.md](BOSS.md) §3).

## 4. Geri alırken

`GameSessionDriver.Undo()`:

1. Checkpoint'ten yeni bir oturum kuruluyor ve onun döngüsü (saat kalanı dahil) oynanıyor.
2. Eski oturum dinleyicileriyle bırakılıyor. Onun ses, toplama, kazanma ya da kamyon olayları yeni oyuna geçmiyor;
   ipucu araması atılıyor.
3. Görünümler yeniden kuruluyor:
   - Kamyon havuzu boşaltılıyor; tahta resmi baştan gösteriliyor.
   - Kamyonlar oturumdaki yerlerinde yeniden çiziliyor (`TruckFleetView.Adopt`). Yüklemenin ortasındaki bir kamyon
     küpünü yeniden alıyor; yatağına inmiş bir küp için yeniden toz/puf çıkmıyor.
   - Ardından tahta bağlanıyor.
   - Tepsi kasa doluluk çubuklarını ve uçan kasaları önceki modelden alıyor.
4. Tıkanma paneli açıksa hemen kapanıyor. Hız düğmesi geri gelen hızı gösteriyor.

## 5. Arayüz

- **Undo** alt çubukta, Hint'in sağında (mavi, 64 × 54). Düğmenin rengi:
  - Geri alınabiliyorsa mavi.
  - Geri alınamıyorsa gri (+1 Slot'un harcanmış rengi). Yine de basılabiliyor: üstte kısa bir kart nedenini söylüyor.
    "Nothing to undo yet: tap a crate first.", "Only the last move can be undone.", "+1 Slot was used after that move,
    so it can't be undone.", "The picture is complete: nothing to undo.", "No undos left for this level.".
- Başarılı geri almada kart "Last move undone." diyor ve 2,5 saniye sonra kalkıyor.
- Başlangıç ekranında, menü açıkken ve öğreticide düğme kapalı.
- Tıkanma panelinde Undo yalnızca geri alınabiliyorken görünüyor. Üç düğme 92 genişliğinde: Undo, +1 Slot, Retry.

## 6. Kullanım kuralı (ekonomi yok)

- Kural `GameSessionDriver.UndoPolicy` (`BoosterPolicy`, `BoosterKind.Undo`). Varsayılanı ücretsiz ve sınırsız; bölüm
  başına bir sınır konabiliyor.
- Yalnızca gerçekten geri alınan hamle bir kullanım sayılıyor; nedeni söylenen basış bedava.
- Kullanım oturumun dışında tutuluyor. Geri alma kendi maliyetini ya da başka bir güçlendiriciyi (+1 Slot, ipucu)
  geri vermiyor.
- Sayaç her yeni bölümde ve yeniden başlatmada sıfırlanıyor. Kayda hiçbir şey yazılmıyor.

## 7. Testler

```bash
cd Tools/dotnet/CubeHaul.Tests && dotnet test --filter "FullyQualifiedName~UndoTests"
```

EditMode (`UndoTests`, 18):
- Checkpoint'in bütünlüğü ve bağımsızlığı.
- Geri alınan oturumun ikiziyle aynı oynaması.
- Dokunuştan hemen sonra geri alma.
- Yoldaki kamyonlar ve sahiplenilmiş/toplanmış küplerle geri alma (kayıp ya da çift toplama yok).
- 3x'te geri al → aynı girdiyi yeniden oyna → hiç geri alınmamış oyunla aynı.
- Hız.
- Çok hızlı iki dokunuş.
- Reddedilen dokunuş.
- Yeniden başlatma.
- Tıkanmış/kazanılmış oyun.
- +1 Slot.
- Eski oturumun olayları.
- Bütün oyun boyunca geri alma (4 bölüm, defterler tutuyor, kazanılıyor).
- Saat kalanı.
- Kullanım kuralı ve metinler.

PlayMode (`UndoSceneTests`, yalnızca Unity Test Runner'da):
- Undo oyunu geri alıyor ve görünümler ondan kuruluyor (her kamyonun modeli, tahtadaki her küp).
- Yapılamayan basış nedenini söylüyor.
- Tıkanma panelinde Undo var; kazanılmış bölüm geri alınamıyor.
- Öğreticide yok; sınır bölüm başına tutuluyor.
- Kayıt yazılmıyor.
