# Etkileşimli öğretici (Görev 31)

İlk kez açan oyuncuya oyunu kendi oynayarak öğreten kısa bir bölüm. Klasik kurallarla oynanıyor; öğretici yalnızca
hangi dokunuşun geçeceğini seçiyor ve adımı beklenen olay gelince ilerletiyor. 44 klasik bölüme, `published-levels.json`'a,
`themes.json`'a ve golden/parity fikstürlerine dokunulmadı.

## 1. Parçalar

| Dosya | Görev |
|---|---|
| `Gameplay/Tutorial/TutorialScript.cs` | Öğreticinin kendi bölümü (`LevelJson`), adımları, sürümü (`CurrentVersion = 1`) ve metin anahtarları (`TutorialTexts`). Motorsuz |
| `Gameplay/Tutorial/TutorialRun.cs` | Bir oturum üzerinde adım makinesi: hangi adım gösteriliyor, hangi dokunuş geçer (`CanTap`), ne zaman ilerler. `TutorialPolicy.ShouldStartOnLaunch`. Motorsuz |
| `UI/Tutorial/TutorialController.cs` | Sahnedeki katman: üstte kısa metin, geçerli kasaların çevresinde halka, ilkinin üstünde ok, **Skip**, son kartta **Continue** |
| `Presentation/Session/GameSessionDriver.cs` | `TapFilter` / `TapFiltered` (giriş süzgeci), `Progress`, `CompleteTutorial(version)` |
| `UI/SessionControls.cs` | `Locked`: öğretici sürerken restart, önceki, sonraki ve +1 Slot kapalı |
| `UI/Menu/HomeView.cs` | **How to play** düğmesi (öğreticiyi baştan oynatır) |
| `Gameplay/Progress/PlayerProgress.cs`, `ProgressCodec.cs` | Kayıt şeması 2: `tutorialVersion` |

## 2. Bölüm

4 × 4, kamyonlar yalnızca alttan giriyor, 3 slot. Yukarıdan aşağıya: bir sıra sarı, iki sıra mavi, bir sıra kırmızı.

```
tepsi sütunu 0: kırmızı ×2, sarı ×4
tepsi sütunu 1: mavi ×4,   kırmızı ×2
tepsi sütunu 2: mavi ×4
```

- Başta yalnızca kırmızı küplere ulaşılabiliyor.
- Toplanan bir kırmızı küp üstündeki maviyi açıyor.
- İlk mavi kasa yalnızca alt mavi sırayı yiyor (motor önce en alttaki ulaşılabilir sırayı seçiyor). Bu yüzden ikinci
  mavi kasa üst sıraya geçene kadar sarıya ulaşılamıyor.
- Bekleyebilecek tek kasa sarı. Üç slotun üçü birden asla dolmuyor, yani öğretici serbest son adımda bile
  **takılamaz** (60 rastgele oyuncuyla EditMode'da sınanıyor).

Bölüm kütüphanede, kilitte ya da bir temada değil. Her oynayış kendi `GameSession`'ını kuruyor; betikteki bölüm
değişmiyor.

## 3. Adımlar

| # | Kimlik | Tür | Metin (anahtar) | Geçen dokunuş | İlerleten olay |
|---|---|---|---|---|---|
| 1 | `match` | TapCrate (kırmızı) | `tutorial.step.match` | Kırmızı kasa | O kasanın slota yerleşmesi |
| 2 | `truck` | WaitCollect | `tutorial.step.truck` | Hiçbiri | İlk küpün toplanması |
| 3 | `opened` | TapCrate (mavi) | `tutorial.step.opened` | Mavi kasalar | Mavi kasanın yerleşmesi |
| 4 | `blocked` | TapCrate (her renk) | `tutorial.step.blocked` | Küplerine şu an ulaşılabilen kasa (sarı değil) | Böyle bir kasanın yerleşmesi |
| 5 | `clear` | ClearBoard | `tutorial.step.clear` | Klasik kuralların aldığı her dokunuş | Resmin bitmesi |

- Bir TapCrate adımında süzgeç yalnızca istenen renkte, küplerine şu an ulaşılabilen ve oyunun aldığı (boş slot var)
  kasaları geçiriyor. Klasik kuralların reddedeceği bir dokunuşu asla geçirmiyor.
- Süzgecin reddettiği dokunuş oyuna gitmiyor. Kartın altında 2,5 saniye kısa bir ipucu çıkıyor
  (`tutorial.hint.not_reachable`, `tutorial.hint.blue`, `tutorial.hint.watch`).
- Süzgeç bir şekilde atlansa bile yanlış kasa adımı ilerletmiyor; adım yalnızca kendi olayıyla ilerliyor.
- Halka ve ok dokunuş almıyor; parmak doğrudan altındaki kasaya basıyor. Ok, azaltılmış harekette sallanmıyor.

## 4. Ne zaman açılıyor, nasıl bitiyor

- **Kendiliğinden:** oyun ilk açıldığında `TutorialPolicy.ShouldStartOnLaunch`: kayıtta `tutorialVersion == 0` ve hiç
  kazanılmış bölüm yok. Öğreticiden önceki oyuncular (şema 1 kayıt, kazanılmış bölümler) zorlanmıyor. Editor'den
  gönderilen test bölümünde açılmıyor. İlk karede, sahnedeki bütün `Start`'lardan sonra başlıyor; bu yüzden Home'un ve
  sürücünün açtığı şeyin üstüne, hangi sırayla çalışmış olurlarsa olsunlar, geliyor (Home bir kare bile görünmüyor).
- **How to play (Home):** her zaman baştan, temiz tahtayla.
- **Bitirince:** sürüm hemen kaydediliyor ve "Well done!" kartı açılıyor. **Continue** normal oyuna geçiyor: oynanacak
  bölüm (`ResumeIndex`), başlangıç ekranında.
- **Skip:** sürüm kaydediliyor ve normal oyuna geçiliyor.
- **Başka yoldan çıkınca** (geri tuşu → Leave, başka bölüm, uygulamanın kapanması, kaydın yazılamaması): sürüm
  kaydedilmiyor. Bir sonraki açılışta öğretici 1. adımdan, temiz tahtayla yeniden başlıyor.
- Bitirmek ya da atlamak **hiçbir bölümü tamamlamıyor ve ödül vermiyor**. Öğretici `playing = -1` ile oynanıyor,
  katalog dokunulmadan kalıyor. Kayda yalnızca `tutorialVersion` yazılıyor.
- Öğretici sürerken üst ve alt çubuktaki restart, önceki, sonraki, +1 Slot ve Themes düğmeleri kapalı. Hız ve
  Settings çalışıyor.

## 5. Kayıt (şema 2)

```json
{
  "format": "cubehaul.progress",
  "schemaVersion": 2,
  "selectedLevelId": "fish",
  "completedLevelIds": [],
  "tutorialVersion": 1,
  "checksum": "…"
}
```

- Sağlama toplamı şema 2'den itibaren `|tutorialVersion`'ı da kapsıyor. Şema 1'in sağlama toplamı değişmedi.
- Şema 1 kayıt `tutorialVersion = 0` olarak okunuyor. Yükleme dosyaya dokunmuyor; bir sonraki kayıt güncel şemayı yazıyor
  (Görev 36'dan beri şema 3, [STARS.md](STARS.md)). Öğretici sonuç ve yıldız üretmiyor.
- Daha yeni bir öğretici (`CurrentVersion` artarsa) eskisini görmüş oyuncuyu zorlamıyor (`tutorialVersion != 0`).

## 6. Yerelleştirme

Her metin bir anahtarla tanımlı (`tutorial.*`, `TutorialTexts`). Şimdilik İngilizce tablo var. Çeviri, aynı anahtarlar
için başka bir tablo olacak. Eksik metin çökme yerine anahtarın kendisini gösteriyor.

## 7. Testler

```bash
cd Tools/dotnet && dotnet test CubeHaul.Tests --filter "FullyQualifiedName~TutorialTests|FullyQualifiedName~ProgressTests|FullyQualifiedName~SaveReliabilityTests"
```

- **EditMode `TutorialTests`:** bölüm geçerli ve oyunun bölümlerinden ayrı; adım geçişleri gerçek oturumla; reddedilen
  dokunuş adımı ilerletmiyor; süzgeç klasik kurallarla çelişmiyor; 60 rastgele oyuncuyla takılmama; Skip; metin
  anahtarları; şema 2 gidiş-dönüş ve sağlama; şema 1 göçü; açılış kuralı; hiçbir bölüm tamamlanmıyor.
- **EditMode `SaveReliabilityTests`:** öğretici kaydı dolu diskte ya da herhangi bir adımda kesildiğinde tutarlı
  okunuyor ve öğretici buna göre yeniden açılıyor.
- **PlayMode `TutorialSceneTests`** (yalnızca Unity Test Runner'da): ilk açılış ve normal oyuna geçiş, yanlış dokunuş,
  Skip ve How to play ile tekrar, yarıda bırakma ve kapanma, eski oyuncunun zorlanmaması.

## 8. Elle doğrulama

1. **CubeHaul ▸ Build Game Scene** ile sahneyi yeniden kur (öğretici katmanı ve `AutoStart` sahneye ancak böyle girer).
2. **CubeHaul ▸ Progress ▸ Reset Saved Progress**, sonra Play.
3. Öğretici açılmalı: üstte metin, kırmızı kasada halka ve ok. Mavi kasaya dokun: hiçbir şey olmamalı, kırmızı ipucu
   çıkmalı.
4. Adımları izle, resmi bitir. "Well done!" → **Continue**: Fish başlangıç ekranında açılmalı.
5. Play'i durdurup yeniden başlat: öğretici açılmamalı, Home gelmeli. **How to play** baştan oynatmalı; **Skip**
   normal oyuna dönmeli.
6. Kaydı sıfırla, öğreticiyi yarıda bırak (ESC → Leave ya da Play'i durdur). Yeniden açınca 1. adımdan başlamalı.
