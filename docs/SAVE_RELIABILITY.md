# Kayıt güvenliği (Görev 29)

İlerleme (`progress.json`) ve ayarlar (`settings.json`) aynı güvenli yazma ve okuma düzenini kullanıyor. Amaç: yazma
hangi adımda kesilirse kesilsin, daha önce geçerli bir kayıt varsa en az o kayıt (ya da yeni kayıt) geri
yüklenebilsin. Dosya biçimi Görev 29'da değişmedi; `schemaVersion` 1 kayıtları olduğu gibi okunuyor (ilerleme şeması Görev 31'de 2, Görev 36'da 3, Görev 37'de 4, Görev 38'de 5 oldu: [TUTORIAL.md](TUTORIAL.md), [STARS.md](STARS.md), [ECONOMY.md](ECONOMY.md), [TRUCK_SKINS.md](TRUCK_SKINS.md)). Görev 19'un kuralları için
[PROGRESS.md](PROGRESS.md), ayarlar için [FEEDBACK.md](FEEDBACK.md).

## 1. Görev 19'daki sorun

Eski yazma sırası şuydu: yeni metin `.tmp`'ye, sonra `File.Copy(ana → .bak)`, sonra `File.Copy(.tmp → ana)`.

- **Bozuk ana kayıt iyi yedeği eziyordu.** Ana dosya bozuksa (oyun yedekten açılmışsa) ilk kayıtta bozuk dosya
  `.bak`'ın üstüne kopyalanıyordu. Bu sırada bir kesinti olursa iki dosya da bozuk kalıyor, oyuncu baştan başlıyordu.
- **Kopyalama atomik değil.** `.tmp → ana` kopyası yarıda kalırsa ana dosya yarım kalıyordu.
- **Diske yazdırma yoktu.** `.tmp` diske yazdırılmadan (flush) yerine geçiyordu.
- **Yarım kalan yazma kullanılmıyordu.** Tamamı yazılmış bir `.tmp` hiç değerlendirilmiyordu.

## 2. Dosyalar

| Dosya | Ne |
|---|---|
| `progress.json` | Geçerli kayıt |
| `progress.json.bak` | Ondan önceki **geçerli** kayıt. Bozuk ya da yeni sürümden bir kayıt asla yedek olmuyor |
| `progress.json.tmp` | Yazılmakta olan kayıt. Yazma bitince kalmıyor |
| `progress.json.unreadable` | Kullanılamayan son kayıt (bozuk, elle değiştirilmiş, daha yeni bir oyundan). Tek yuva: yenisi eskisinin yerine geçiyor |

`settings.json` için aynı dosyalar `settings.json.*` adlarıyla. Klasör `Application.persistentDataPath`.

## 3. Yazma sırası

`FileProgressStorage.Write(metin, kullanılabilir)`:

1. **Doğrulama:** Yeni metin codec ile okunabilir olmalı (`ProgressStore.IsUsable`, `SettingsStore.IsUsable`).
   Değilse hiçbir şey yazılmıyor.
2. **Yarım kalmış yazmayı kurtarma:** Ana kayıt yok ya da kullanılamıyor ama `.tmp` tam ve geçerliyse, önce o yerine
   konuyor. Varsa kullanılamayan ana kayıt `.unreadable`'a taşınıyor.
3. **Aynı içerik:** Geçerli kayıt yeni metinle aynıysa yazma yapılmıyor. Böylece yedek korunuyor.
4. **Geçici dosya:** Eski `.tmp` siliniyor. Yeni metin `.tmp`'ye yazılıyor, `Flush(true)` ile diske yazdırılıyor ve
   geri okunup karşılaştırılıyor. Farklıysa ya da yazma başarısızsa `.tmp` siliniyor, kayıt başarısız sayılıyor.
5. **Eski kaydı kenara alma:** Ana kayıt geçerliyse `.bak` olarak yeniden adlandırılıyor. Geçersizse `.unreadable`
   oluyor; bu durumda eski `.bak` olduğu gibi kalıyor.
6. **Yerine koyma:** `.tmp` → ana dosya (yeniden adlandırma).

Yeniden adlandırmalar aynı klasörde yapılıyor; hedef varsa önce siliniyor. Aynı dosyaya aynı süreçte yapılan
yazmalar bir kilitle sıraya giriyor (tek yazıcı).

### Her adımda kesilirse ne kalıyor

Örnek: ana kayıt A ve yedek Z geçerli, yeni kayıt B yazılıyor.

| Kesinti anı | Diskte | Açılışta yüklenen |
|---|---|---|
| `.tmp` yazılırken (yarım) | A, Z, yarım `.tmp` | A |
| `.tmp` tamam, taşımalardan önce | A, Z, B (`.tmp`) | A |
| Eski `.bak` silindikten sonra | A, B (`.tmp`) | A |
| A `.bak` olduktan sonra | `.bak` A, `.tmp` B | B (yarım kalmış ama tam yazma) |
| Bitti | B, `.bak` A | B |

Ana kayıt bozuksa (X) ve yedek Z geçerliyse, Z hiçbir adımda değişmiyor. Kesintiden sonra Z ya da B yükleniyor.

## 4. Okuma sırası

`SaveLoader.Load` (ilerleme ve ayarlar ortak):

1. **Ana kayıt** geçerliyse → `Loaded`.
2. Değilse kenara kopyalanıyor (`.unreadable`), sonra **`.tmp`** tam ve geçerliyse → `FromUnfinishedWrite`. Bu,
   iki yeniden adlandırma arasında kesilmiş bir yazma: yedekten daha yeni. Yarım `.tmp` yok sayılıyor; o hiç kayıt
   olmadı.
3. Sonra **yedek** geçerliyse → `FromBackup`.
4. Hiçbiri yoksa → `New` (yeni oyuncu; yalnızca yarım bir ilk yazma varsa da). Var ama hiçbiri kullanılamıyorsa →
   `Reset`: ilerleme sıfırdan, ayarlar verilen varsayılanlarla (eski cihaz önerisi dahil).

Okuma hiçbir kayıt dosyasını değiştirmiyor; yalnızca kullanılamayan metni `.unreadable`'a kopyalıyor. Oyun hiçbir
durumda durmuyor. `FromBackup`, `FromUnfinishedWrite` ve `Reset` durumlarında Console'a bir uyarı düşüyor.

## 5. Politikalar

| Durum | Davranış |
|---|---|
| Bozuk ana kayıt, geçerli yedek | Yedek yükleniyor. Sonraki kayıtta bozuk dosya `.unreadable` oluyor, yedek değişmiyor |
| Daha yeni bir oyunun kaydı (ilerlemede `schemaVersion` > 4, ayarlarda > 1) | Kullanılmıyor, `.unreadable`'a alınıyor, yedek olmuyor. Oyun yedekten ya da sıfırdan devam ediyor |
| `schemaVersion` 1 | Olduğu gibi okunuyor; yükleme dosyayı değiştirmiyor. Ayarlar aynı içeriği byte byte aynı yazıyor. İlerleme `tutorialVersion` 0 alıyor ve bir sonraki kayıt aynı içeriği güncel şemayla (şema 10, Görev 55) yazıyor |
| Tam `.tmp`, ana kayıt yok ya da bozuk | Yükleniyor (`FromUnfinishedWrite`); bir sonraki kayıtta önce ana kayıt yapılıyor |
| Yarım `.tmp` | Yok sayılıyor, sonraki kayıtta siliniyor |
| Disk dolu | `.tmp` yazılamıyor ya da yarım kalıyor: siliniyor, ana kayıt ve yedek değişmiyor. `Save` false döndürüyor, `LastProblem` nedeni söylüyor, oyun sürüyor. Sonraki kayıt yeniden deniyor |
| İzin hatası (salt okunur klasör) | Aynı: hiçbir dosya değişmiyor, `Save` false |
| Geri okunan metin farklı | Kayıt başarısız, `.tmp` siliniyor, eski kayıt kalıyor |
| Okunamayan ana dosya (G/Ç hatası) | Kullanılamaz sayılıyor: okuma yedeğe geçiyor, yazma onu `.unreadable`'a taşıyor (içeriği okunmadan) |
| Aynı içerik tekrar kaydediliyor | Yazma yok; yedek korunuyor |
| Üst üste yazma (aynı süreç) | Aynı dosya için tek kilit; yazmalar sırayla. `.tmp` başka yazıcıya kapalı açılıyor (`FileShare.None`) |
| İki ayrı süreç (aynı anda iki oyun) | Desteklenmiyor; ikinci yazıcı `.tmp`'yi açamazsa kaydı başarısız oluyor |
| Geçerli kayıt hiç yok | Kontrollü varsayılanlar: yeni oyuncu, varsayılan ya da cihaza göre önerilen ayarlar |

Kayıtlara hiçbir gizli veri eklenmedi; dosyalar eskisi gibi açık metin JSON ve sağlama toplamı.

## 6. Parçalar

| Sınıf | Nerede | Görev |
|---|---|---|
| `ISaveFileSystem` | Gameplay/Progress/SaveFileSystem.cs | Kaydın gereksindiği dosya işlemleri: var mı, oku, diske yazdırarak yaz, yeniden adlandır, sil, klasör aç |
| `DiskSaveFileSystem` | aynı | Gerçek dosyalar; `FileStream.Flush(true)` |
| `MemorySaveFileSystem` | aynı | Bellekte dosyalar (PlayMode sahneleri ve testler) |
| `FileProgressStorage` | Gameplay/Progress/ProgressStorage.cs | Yukarıdaki yazma sırası. Dosya sistemi verilebiliyor (testlerde hata enjeksiyonu) |
| `MemoryProgressStorage` | aynı | Aynı yazma sırası, bellekte |
| `SaveLoader` | Gameplay/Progress/SaveLoader.cs | Ortak okuma sırası ve hata döndüren kayıt (`TrySave`) |
| `ProgressStore`, `SettingsStore` | Gameplay | Codec'i bağlıyor; `IsUsable` ile yeni metni doğruluyor |

Hepsi motordan bağımsız (UnityEngine yok).

## 7. Platform notları ve sınırlar

- **Yeniden adlandırma:** Aynı klasörde atomik kabul ediliyor (POSIX `rename(2)`; Windows'ta aynı birimde NTFS).
  Android ve iOS'ta `persistentDataPath` uygulamanın kendi klasörü.
- **Güç kesintisi garanti edilmiyor.** `Flush(true)` dosyanın içeriğini cihaza yazdırmayı istiyor. Klasör kaydının
  (yeniden adlandırmanın) bir güç kesintisinde kalıcı olup olmadığı platformun dosya sistemine bağlı; .NET klasörü
  diske yazdırma imkânı vermiyor. Gerçek güç kesintisiyle test **yapılmadı**.
- **WebGL:** `persistentDataPath` tarayıcı deposunda. Kayıt dosyaları yazılıyor ama tarayıcıya kalıcı aktarım bu
  görevde ele alınmadı ve test edilmedi.
- **Kenara alma tek yuva:** Arka arkaya iki farklı kullanılamaz kayıt olursa ilki kayboluyor.

## 8. Testler

| Test | Nerede | Ne sınar |
|---|---|---|
| `SaveReliabilityTests` (12) | EditMode + `dotnet test` | 9 başlangıç durumunda (yeni oyuncu, tek kayıt, kayıt+yedek, bozuk kayıt+yedek, yeni sürüm kaydı+yedek, yarım `.tmp`, tam `.tmp` ile ana kayıt yok, hiçbiri iyi değil ama tam `.tmp`, bozuk kayıt ve yedek yok) bir yazmanın **her adımında** kesinti: adım öncesi istisna ya da yarım yazma. Her kesintiden sonra yeniden açılışta son geçerli kayıt ya da yeni kayıt yükleniyor; bozuk kayıt yedek olmuyor. Ardından bir sonraki yazma da her adımda kesiliyor (iki ardışık kesinti). İlerleme ve ayarlar için ayrı ayrı. Gerçek dosyalarla aynı kesintiler. Disk dolu ve izin hatası: rapor ediliyor, hiçbir dosya değişmiyor, sonraki kayıt çalışıyor. Geri okunamayan yazma kullanılmıyor. Kullanılamaz metin yazılmıyor. Bozuk ve yeni sürüm kaydı iyi yedeği ezmiyor. Aynı içerik yedeği korur. Tam `.tmp` kurtarılıyor. Sürüm 1 kayıt ve ayar dosyası değişmeden okunuyor. 4 iş parçacığı aynı dosyaya yazınca kayıt bozulmuyor |
| `ProgressTests` (değişmedi) | EditMode + `dotnet test` | Görev 19 regresyonu: codec, yedeğe dönüş, temiz başlangıç, gerçek dosyalar |
| `FeedbackTests.TheSettingsSurviveARelaunchAndADamagedFileFallsBack` (değişmedi) | EditMode + `dotnet test` | Ayarlar regresyonu |
| `ProgressSceneTests`, `SettingsSceneTests` (değişmedi) | **PlayMode** | Sahnede kayıt, yeniden açılış, bozuk kayıtta oyunun durmaması |

Mutasyon denemesi: Görev 19'un yazma sırası geri konunca `SaveReliabilityTests`'in 12 testinden 9'u, `.tmp`
kurtarması kapatılınca 4'ü düşüyor.

Çalıştırma:

```bash
cd Tools/dotnet && dotnet test CubeHaul.Tests --filter "FullyQualifiedName~SaveReliabilityTests|FullyQualifiedName~ProgressTests|FullyQualifiedName~FeedbackTests"
```

```bash
cd Tools/dotnet && dotnet build CubeHaul.UnityNUnitCheck
```

İkincisi testlerin Unity'nin NUnit 3.5'iyle derlendiğini denetliyor. PlayMode testleri yalnızca Unity Test Runner'da
çalışıyor.

## 9. Elle doğrulama (Unity Editor)

1. **CubeHaul ▸ Progress ▸ Reset Saved Progress**, sonra Play. Bir bölüm kazanıp Play'i durdurun.
2. **CubeHaul ▸ Progress ▸ Open Save Folder:** `progress.json` ve `progress.json.bak` var, `progress.json.tmp` yok.
3. `progress.json`'ı bir metin düzenleyiciyle bozun (ör. yarısını silin). Play: Console'da "the save before it is
   used" uyarısı. Bir bölüm daha kazanın ve durdurun. `progress.json.unreadable` bozuk metni tutuyor, `.bak` hâlâ
   geçerli bir kayıt.
4. `progress.json`'ı silin, `progress.json.bak`'ı `progress.json.tmp` olarak kopyalayın. Play: Console'da "the save
   that was being written is used" uyarısı, oyun o kayıttan açılıyor.
