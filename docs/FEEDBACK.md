# Ses, geri bildirim ve erişilebilirlik (Görev 23)

Oyuna şunlar eklendi:

- küçük bir ses efekti sistemi ve arka plan müziği,
- uygun cihazlarda hafif titreşim,
- renkleri şekille de ayırt ettiren renk sembolleri,
- azaltılmış hareket ve efekt seviyesi ayarları.

Hepsi tek bir **Settings** panelinden açılıp kapanıyor ve ayarlar cihazda kalıcı olarak saklanıyor. Çekirdek oyun
mantığı değişmedi:

- `Domain` ve `GameSession` dokunulmadı.
- Sesler ve titreşim yalnızca oturumun olaylarını dinliyor.
- Görsel ayarlar yalnızca çizimi değiştiriyor.

Bir testin oynadığı aynı bölüm, sesli ve sessiz olarak kare kare aynı sonucu veriyor.

## 1. Ayarlar

| Ayar | Varsayılan | Ne yapar |
|---|---|---|
| Sound effects | Açık | Kamyon çıkışı, küp alınması, kasanın slota yerleşmesi, dokunuş, dolu slota dokunuş, bölüm bitişi (kazanma / hamle kalmadı) |
| Music | Açık | 20 saniyelik sakin bir döngü |
| Vibration | Açık | Kasaya dokunuşta çok kısa bir tık, kazanınca ve uyarıda kısa titreşim. Cihaz titreşemiyorsa panelde "No vibration" yazar |
| Color symbols | Kapalı | Tahtadaki her küpte ve tepsideki/slottaki her kasada renginin sembolü |
| Reduce motion | Kapalı | Sallanma, zıplama, büyüme, taşma, kavis, dönüş ve konfeti yok; kasalar yine aynı sürede düz bir yolla gidiyor |
| Effects | Full | **Full:** cihazın kalite seviyesi. **Low:** Low kalite seviyesi (gölge haritası yok, daha hafif çizim, yarı parçacık). **Off:** Low ve hiç parçacık/konfeti yok |

- **Açma:** Panel alt çubuğun sağındaki **Settings** düğmesinden ve tema menüsünün sol üstündeki düğmeden (üç çizgi)
  açılıyor. Panel açıkken oyun bekliyor.
- **Kayıt:** Her değişiklik hemen kaydediliyor: `persistentDataPath/settings.json`, ilerleme kaydından ayrı.
- **Dosya biçimi:** İlerleme kaydıyla aynı güvenli düzen (Görev 19, Görev 29: [SAVE_RELIABILITY.md](SAVE_RELIABILITY.md)):
  sürümlü JSON ve sağlama toplamı; geri okunan geçici dosya, yalnızca geçerli kayıttan yedek, sonra yeniden
  adlandırma. Bozuk bir dosyada yarım kalmış tam bir yazma ya da yedek kullanılıyor; o da yoksa varsayılanlar
  kullanılıyor ve bozuk metin `.unreadable` olarak saklanıyor.
- **Eski cihazlar:** İlk açılışta efektler cihaza göre kısılıyor:
  - 2 GB'tan az bellek ya da en çok 2 çekirdek: **Off**,
  - 3 GB'tan az ya da en çok 4 çekirdek: **Low**.

  Oyuncu bunu her zaman değiştirebilir.
- **Kalite seviyesi:** Bütün uygulamanın ortak ayarı. **Full**'a dönünce ve sahne kapanınca oyunun başladığı seviyeye
  geri getiriliyor.

## 2. Sesler

Sesler dosyadan değil, kodla üretiliyor (`SoundSynth`). Bu yüzden lisans sorunu yok ve her makinede aynı çıkıyor.

- **Ses biçimi:** 22 050 Hz mono. Her ses sessizlikle başlayıp bitiyor, böylece tıklama yapmıyor.
- **Efektler:**
  - kamyonda kısa, yükselen bir motor sesi,
  - küpte parlak bir "pop",
  - kasada tahta bir "tok",
  - kazanınca yükselen bir arpej ve akor,
  - takılınca iki inen nota.
- **Müzik:** Do – La minör – Fa – Sol üzerine yumuşak bir pad, bas ve pentatonik bir melodi. Döngünün sonu başına
  tıklamasız bağlanıyor.

`FeedbackRouter` olayları seslere ve titreşime çeviriyor:

| Olay | Ses | Titreşim |
|---|---|---|
| `CrateTapped` | Tap | Hafif (12 ms) |
| `CrateLanded` | SlotLand | — |
| `TruckLaunched` | TruckOut | — |
| `CubeCollected` | CubePickup | — |
| `TapRefused` | Refused | Uyarı |
| Kazanma paneli | Win | Başarı |
| Hamle kalmadı paneli | Stuck | Uyarı |

- **Sınırlama:** Büyük bir bölüm saniyede çok sayıda kamyon gönderiyor (3× hızda daha da fazla). Bu yüzden her ses
  gerçek zamanda en fazla belli sıklıkla çalıyor (ör. küp 45 ms, kamyon 70 ms).
- **Çeşitlilik:** Sık gelen sesler pentatonik bir dizide perde değiştiriyor; böylece akış makineli tüfek gibi değil,
  canlı duyuluyor.
- **Kapalıyken:** Ses kapalıyken hiçbir şey çalınmıyor; olaylar "muted" olarak sayılıyor.
- **Sahnede:** `GameFeedback` sesleri 6 kanalda, müziği döngüde çalıyor. Ses kapanınca kanallar, müzik kapanınca
  müzik hemen duruyor.

## 3. Titreşim

| Platform | Davranış |
|---|---|
| Android | Android 8 ve sonrasında belirli güçte tek atımlık titreşim: tık 12 ms, başarı 30 ms, uyarı 45 ms. Daha eski sürümlerde varsayılan güçte kısa titreşim. `VIBRATE` izni Unity'nin `Handheld.Vibrate` kullanımıyla build'e ekleniyor |
| iOS | Unity'nin tek titreşimi uzun bir titreşim olduğu için yalnızca bölüm sonunda (kazanma, takılma) kullanılıyor. Dokunuş başına hafif Taptic tık yerel bir eklenti ister |
| Masaüstü, editör | Titreşim yok; seçenek panelde kapalı görünüyor |

## 4. Renk sembolleri

On iki şekil var; birbirinden en farklı olanlar önce geliyor:

> daire, kare, üçgen, karo, yıldız, artı, çarpı, kalp, altıgen, halka, ters üçgen, üç çizgi

Paletin k. rengi k. şekli alıyor. On üçüncü renkten sonra şekil, altında bir (sonra iki) noktayla tekrar ediyor.

- **Mürekkep:** Açık renklerde koyu, koyu renklerde beyaz. Gönderilen 44 bölümün her renginde parlaklık farkı 0,35'ten
  büyük.
- **Çizim:** Şekiller düz üçgenler (`ColorSymbols`).
  - Tahtada her küpün üstünde, renk başına tek örneklenmiş çizimle (`GridPresenter.ShowSymbols`).
  - Tepsideki, slottaki ve uçan kasalarda sol üst köşede bir UI grafiği olarak (`UiSymbol`). Sembol yüzün yüksekliğinin
    %42'si kadar ve köşenin yuvarlağından içeride duruyor; sayı da sembolün yanına, biraz sağa kayıyor.
- Doku ya da yeni shader gerekmiyor.

## 5. Azaltılmış hareket ve efektler

**Azaltılmış hareket** (`HudModel.ReducedMotion`) şunları kaldırıyor:

- dolu slota dokunuşta dokun sallanması (kenarın kırmızı yanması kalıyor),
- kasaların inişteki yaylanması, sayının büyümesi, iniş halkası,
- tepside yükselen kasaların taşması ve ezilmesi,
- uçan kasanın kavisi ve büyümesi,
- ayrılan kasanın dönüp büyümesi (yalnızca soluyor),
- kamyon kasasına inen küpün ezilmesi,
- kazanma konfetisi.

Zamanlamalar aynı kalıyor, çünkü onlar oyunun kurallarına bağlı.

**Effects Off** bütün parçacıkları ve konfetiyi kapatıyor, Low kalite seviyesini seçiyor.
`VisualProfile.WithoutParticles` sıfır parçacık veriyor.

## 6. Parçalar

| Katman | Sınıf | Görev |
|---|---|---|
| Gameplay (motordan bağımsız) | `PlayerSettings`, `SettingsCodec`, `SettingsStore` | Ayarlar, dosya biçimi, güvenli kayıt, eski cihaz önerisi |
| Gameplay | `FeedbackRouter`, `SoundSynth` | Olay → ses/titreşim, sınırlama; seslerin ve müziğin üretimi |
| Gameplay | `ColorSymbols`, `HudModel.ReducedMotion`, `VisualProfile.WithoutParticles` | Semboller, hareketsiz görünüm, parçacıksız profil |
| Presentation | `GameSettings`, `GameFeedback`, `DeviceHaptics` | Ayarların sahnedeki sahibi; ses kanalları ve müzik; cihaz titreşimi |
| Presentation | `GridPresenter.ShowSymbols`, `TruckFleetView.ReducedMotion`, `VisualQualityApplier.ParticlesOff/ConfettiOn` | Görsel ayarların uygulandığı yerler |
| UI | `SettingsView`, `SettingsApplier`, `UiSymbol`, `CrateWidget.ShowSymbol` | Panel; ayarları sahneye uygulama; kasalardaki sembol |
| Editor | `GameSceneBuilder` | Oyun sahnesinde ayarlar dosyaya kaydediliyor (`SaveSettings`) |

## 7. Testler

| Test | Nerede | Ne sınar |
|---|---|---|
| `FeedbackTests` (11) | EditMode + `dotnet test` | **Ayarlar:** yazılıp okunuyor; düzenlenmiş, yarım, yabancı ya da yeni sürüm dosya kullanılmıyor; yeniden açılışta korunuyor; bozuk dosyada yedek, ikisi de bozuksa varsayılanlar kullanılıyor; eski cihazda efektler kısılıyor. **Ses:** Watermelon 3× hızda baştan sona oynanınca her olayın sesi geliyor, hiçbir ses aralığından sık çalmıyor, perde değişiyor, kazanınca başarı titreşimi; ses ve titreşim kapalıyken hiçbiri yok, açılınca hemen geliyor; dinlemek oyunu kare kare değiştirmiyor. **Sentez:** sesler hep aynı, kısa, kırpılmıyor, sessizlikle başlayıp bitiyor; müzik 20 s, döngü tıklamasız. **Semboller:** 12 şekil birbirinden farklı ve karesinin içinde; mürekkep her gönderilen renkte belirgin. **Azaltılmış hareket:** uçan kasa düz gidiyor, büyümüyor; yaylanma, büyüme, halka, dönüş, sallanma ve ezilme yok |
| `SettingsSceneTests` (4) | **PlayMode** | Panel her ayarı değiştiriyor, oyun bekliyor, dosyaya hemen yazılıyor; sahne kapanıp açılınca ayarlar aynı ve hemen uygulanıyor; tema menüsünden de açılıyor. Oyun sesleri ve dokunuş titreşimi geliyor; hepsi kapanınca bir bölüm boyunca hiç ses ve titreşim yok, müzik duruyor; açılınca sonraki bölümün kazanma sesi ve titreşimi geliyor. Semboller her küpte ve kasada, kapanınca hiçbirinde yok. Reduce motion ve Effects Off ile tek parçacık ya da konfeti yok, Low kalite seviyesi, gölge yok; Full'da ve sahne kapanınca kalite seviyesi geri geliyor |

## 8. Elle doğrulama

1. **CubeHaul ▸ Setup ▸ Create Game Scene** ile sahneyi yeniden kurun (yeni bileşenler sahneye eklenir) ve
   `GameScene.unity`'yi commit edin.
2. Play:
   - Müzik ve oyun sesleri duyulmalı.
   - **Settings**'ten her ayarı değiştirip etkisine bakın.
   - Play'i durdurup yeniden başlatın: ayarlar aynı kalmalı.
3. Telefonda (Android): kasaya dokunuşta çok hafif bir tık, kazanınca kısa bir titreşim olmalı.
