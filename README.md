# CubeHaul3D

## Ana menü ve ekran akışı

Oyun **Home** ekranında açılıyor: ilerleme özeti, **Play / Continue** (kalınan son açık bölüm), **Themes** ve
**Settings**. Akış Home → Temalar → Bölümler → Oyun → Sonuç. Geri tuşu (ESC / Android geri) en üstteki katmanı
kapatıyor. Aktif oyunda çıkmadan önce "Leave this level?" soruluyor. Hızlı çift dokunuş tek bölüm açıyor.
Ayrıntılar: [docs/NAVIGATION.md](docs/NAVIGATION.md).

```bash
cd Tools/dotnet && dotnet test CubeHaul.Tests --filter "FullyQualifiedName~NavigationTests"
```

Sahnedeki akış PlayMode testlerinde (`NavigationSceneTests`); bunlar yalnızca Unity Test Runner'da çalışıyor.

## Kayıt güvenliği

Oyuncunun ilerlemesi (`progress.json`) ve ayarları (`settings.json`) `Application.persistentDataPath`'te tutuluyor.
Her yazma önce `.tmp`'ye yapılıyor, diske yazdırılıp geri okunuyor, sonra yeniden adlandırmayla yerine geçiyor. Bir
önceki geçerli kayıt `.bak` olarak kalıyor, kullanılamayan kayıt `.unreadable` olarak kenara alınıyor. Yazma hangi
adımda kesilirse kesilsin son geçerli kayıt geri yükleniyor. Ayrıntılar: [docs/SAVE_RELIABILITY.md](docs/SAVE_RELIABILITY.md).

- **Editor'de:** **CubeHaul ▸ Progress ▸ Show Saved Progress / Reset Saved Progress / Open Save Folder**.
- **Testler** (kesinti enjeksiyonu, ilerleme ve ayarlar regresyonu):

  ```bash
  cd Tools/dotnet && dotnet test CubeHaul.Tests --filter "FullyQualifiedName~SaveReliabilityTests|FullyQualifiedName~ProgressTests|FullyQualifiedName~FeedbackTests"
  ```

  Sahnedeki kayıt davranışı PlayMode testlerinde (`ProgressSceneTests`, `SettingsSceneTests`); bunlar yalnızca Unity
  Test Runner'da çalışıyor.
