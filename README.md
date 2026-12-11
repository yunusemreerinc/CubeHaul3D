# CubeHaul3D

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
