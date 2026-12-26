# CubeHaul3D — Unity Projesi ve Test Altyapısı (Görev 05)

| | |
|---|---|
| **Unity** | 6.3 LTS — **6000.3.29f1** (ilk açılışta kullanılan sürüm), Universal 3D (URP) |
| **Proje kökü** | Depo kökü (`Assets/`, `Packages/`, `ProjectSettings/`) |
| **Kod kökü** | `Assets/_CubeHaul/` |
| **Platformlar** | Android, iOS |

Depoya bu görevde Unity proje iskeleti eklendi: `Packages/manifest.json`, `ProjectSettings/ProjectVersion.txt`,
`.gitignore`, katman klasörleri, asmdef'ler, örnek kodlar ve EditMode/PlayMode test iskeleti. Unity Editor bu
ortamda yok; editörde yapılacak doğrulama adımları §5'te. Editör olmadan yapılabilen her şey (saf katmanların
derlenmesi, EditMode testlerinin koşması, yapı kuralları) burada `dotnet` ile doğrulandı (§6).

---

## 1. Klasör yapısı

```
Assets/_CubeHaul/
├─ Domain/          CubeHaul.Domain        oyun kuralları (Board, Game …)                saf C#, UnityEngine yok
├─ Levels/
│  ├─ Scripts/      CubeHaul.Levels        bölüm formatı, okuyucu, doğrulayıcı; üretici   saf C#, UnityEngine yok
│  └─ Content/      10 yerleşik bölüm (level-NN-<id>.level.json)
├─ Gameplay/        CubeHaul.Gameplay      oturum, zamanlama, kamyon filosu, güçlendirme  saf C#, UnityEngine yok
├─ Presentation/    CubeHaul.Presentation  3D sahne: MonoBehaviour'lar, URP, giriş, kamera
├─ UI/              CubeHaul.UI            HUD, paneller (uGUI + TextMeshPro)
├─ Editor/          CubeHaul.Editor        editör araçları (yalnızca editörde derlenir)
├─ Tests/
│  ├─ EditMode/     CubeHaul.Tests.EditMode
│  ├─ PlayMode/     CubeHaul.Tests.PlayMode
│  └─ Fixtures/Golden/   TS'den dışa aktarılan referans çıktılar (GOLDEN_FIXTURES.md)
├─ Art/             Materials, Models, Textures, Shaders, Prefabs
└─ Audio/           Music, Sfx
```

Alt çizgili kök (`_CubeHaul`) proje klasörünü Asset Store/üçüncü taraf paketlerinden ayırır ve listenin başında tutar.
Boş klasörler `.gitkeep` ile tutulur; Unity nokta ile başlayan dosyaları yok sayar.

**Önceki planla eşleme** ([PORTING_PLAN §3](PORTING_PLAN.md#3-unity-c-sınıf-mimarisi)):

| Plandaki ad | Şimdiki assembly |
|---|---|
| `CubeHaul.Core` | `CubeHaul.Domain` |
| `CubeHaul.Levels` + `CubeHaul.Data` | `CubeHaul.Levels` (eski `Assets/CubeHaul/Scripts/Data` buraya taşındı, namespace `CubeHaul.Data` → `CubeHaul.Levels`) |
| `CubeHaul.Simulation` | `CubeHaul.Gameplay` |
| `CubeHaul.App` + `CubeHaul.View` | `CubeHaul.Presentation` (3D, önyükleme) ve `CubeHaul.UI` (HUD, paneller) |

Taşınan mevcut dosyalar silinmedi, `git mv` ile geçmişleriyle taşındı: `Assets/CubeHaul/Scripts/Data` →
`Levels/Scripts`, `Assets/CubeHaul/Content/Levels` → `Levels/Content`, `Assets/Tests/Fixtures` → `Tests/Fixtures`.

## 2. Assembly'ler ve bağımlılık kuralları

```mermaid
flowchart BT
  Domain["CubeHaul.Domain<br/>noEngineReferences"]
  Levels["CubeHaul.Levels<br/>noEngineReferences"]
  Gameplay["CubeHaul.Gameplay<br/>noEngineReferences"]
  Presentation["CubeHaul.Presentation<br/>URP · Input System"]
  UI["CubeHaul.UI<br/>uGUI · TextMeshPro"]
  Editor["CubeHaul.Editor<br/>yalnızca Editor"]
  EditMode["CubeHaul.Tests.EditMode<br/>yalnızca Editor"]
  PlayMode["CubeHaul.Tests.PlayMode"]
  Levels --> Domain
  Gameplay --> Domain
  Gameplay --> Levels
  Presentation --> Gameplay
  Presentation --> Levels
  Presentation --> Domain
  UI --> Presentation
  UI --> Gameplay
  Editor --> UI
  Editor --> Presentation
  EditMode --> Gameplay
  EditMode --> Levels
  PlayMode --> Presentation
  PlayMode --> Gameplay
```

| Assembly | Başvurur | Platform | Not |
|---|---|---|---|
| `CubeHaul.Domain` | — | hepsi | `noEngineReferences: true` |
| `CubeHaul.Levels` | Domain | hepsi | `noEngineReferences: true` |
| `CubeHaul.Gameplay` | Domain, Levels | hepsi | `noEngineReferences: true` |
| `CubeHaul.Presentation` | Domain, Levels, Gameplay, `Unity.RenderPipelines.Core.Runtime`, `Unity.RenderPipelines.Universal.Runtime`, `Unity.InputSystem` | hepsi | |
| `CubeHaul.UI` | Domain, Levels, Gameplay, Presentation, `UnityEngine.UI`, `Unity.TextMeshPro` | hepsi | |
| `CubeHaul.Editor` | tüm oyun katmanları | Editor | namespace `CubeHaul.EditorTools` (`UnityEditor.Editor` sınıfıyla çakışmasın) |
| `CubeHaul.Tests.EditMode` | Test Runner, Domain, Levels, Gameplay | Editor | `UNITY_INCLUDE_TESTS`, `nunit.framework.dll`, `autoReferenced: false` |
| `CubeHaul.Tests.PlayMode` | Test Runner, Domain, Levels, Gameplay, Presentation, UI, uGUI | hepsi | aynı test şablonu |

Kurallar (`UnityProjectTests` ile zorlanır):

- Bağımlılıklar yalnızca içe doğrudur: Domain ← Levels ← Gameplay ← Presentation ← UI ← Editor. Ters yön ya da döngü yok.
- Domain, Levels ve Gameplay `noEngineReferences: true`'dur. Kaynaklarında `using UnityEngine/UnityEditor/Unity.*` geçemez,
  derlenmiş assembly'leri hiçbir Unity assembly'sine başvurmaz. Böylece kurallar Unity olmadan derlenir ve test edilir.
- Her asmdef klasöründe en az bir script vardır (Unity boş assembly'yi derlemez, ona başvuranlar uyarı verir).
- Oyun kodu test assembly'lerine başvuramaz (`autoReferenced: false`).

Her assembly'de, ileride büyüyecek küçük ama gerçek bir başlangıç türü var:

| Assembly | Tür | İçerik |
|---|---|---|
| Domain | `Cells`, `GameStatus`, `OpenEdges`, `Board` | `Cells.Empty = -1`; `Playing / Won / Stuck`; açık kenarlar (Görev 06); `board.ts`'nin C# portu (Görev 07) |
| Levels | `LevelDefinition`, `PictureDefinition`, `BlockDefinition`, `LevelValidator`, `LevelRepository`, `LevelDefinitionWriter` | Bölüm formatı ve C# veri modeli (Görev 03, 06; [LEVEL_FORMAT §9](LEVEL_FORMAT.md#9-c-veri-modeli-görev-06)) |
| Gameplay | `SimConstants` | `main.ts`'deki zamanlama ve yerleşim sabitleri (kamyon hızı 200, slot aralığı 0.15 s, uçuş 1/3.8 s, 3 rampa şeridi, en fazla 6 slot …) |
| Presentation | `WorldMapper`, `LevelLibrary` | Tasarım alanı (420×900, y aşağı) → dünya (XZ düzlemi; rampa tarafı kameraya yakın, ayna yok); `LevelLibrary` (ScriptableObject) bölüm `TextAsset`'lerini `LevelRepository`'ye verir |
| UI | `DifficultyChipColors` | Easy/Medium/Hard/Expert çip renkleri |
| Editor | `LevelFileValidatorMenu` | **CubeHaul ▸ Validate Level Files**: bölüm dosyalarını oyunun doğrulayıcısıyla denetler |
| Editor | `LevelBakeMenu` | **CubeHaul ▸ Levels ▸ Verify Baked Trays** / **Bake Trays From Generation Settings**: tepsileri generation ayarlarından önceden üretir (Görev 09, [LEVEL_GENERATION §5](LEVEL_GENERATION.md#5-önceden-üretim-ve-çalışma-zamanı)) |
| Editor | `LevelEditorWindow` | **CubeHaul ▸ Level Editor**: PNG'den bölüm; ızgara düzenleme, üretim, solveGreedy, randomWinRate, JSON, kataloğa ekleme, Play Mode denemesi (Görev 21, [LEVEL_EDITOR.md](LEVEL_EDITOR.md)) |
| Editor | `ProgressMenu` | **CubeHaul ▸ Progress ▸ Show Saved Progress / Reset Saved Progress / Open Save Folder** (Görev 19, [PROGRESS.md](PROGRESS.md)) |
| Editor | `GameSceneBuilder` | **CubeHaul ▸ Setup ▸ Create Game Scene / Open Game Scene**: `Scenes/GameScene.unity` ve `LevelLibrary.asset`; sahne yoksa proje açılırken bir kez otomatik (Görev 11, [SCENE_LAYOUT §4](SCENE_LAYOUT.md#4-sahneyi-oluşturma)) |

## 3. Paketler

`Packages/manifest.json`:

| Paket | Sürüm | Neden |
|---|---|---|
| `com.unity.render-pipelines.universal` | 17.3.0 | URP; Unity 6.3 ile gelen sürüm (çekirdek paket, editörle kilitli) |
| `com.unity.test-framework` | 1.6.0 | EditMode/PlayMode testleri (NUnit: `com.unity.ext.nunit` 2.0.5, yerleşik) |
| `com.unity.ugui` | 2.0.0 | uGUI + TextMeshPro (Unity 6'da tek paket) |
| `com.unity.inputsystem` | 1.20.1 | Dokunmatik giriş |
| `com.unity.ide.rider`, `com.unity.ide.visualstudio` | 3.1.0, 2.0.26 | IDE entegrasyonu |
| `com.unity.modules.*` | 1.0.0 | Yalnızca gerekenler: animation, audio, physics, particlesystem, ui, uielements, androidjni, imageconversion, imgui, jsonserialize, screencapture, umbra, unitywebrequest(+texture), video, accessibility |

Sürümler: iskelet Unity 6.3 bilgisine göre yazılmıştı; projenin 6000.3.29f1 ile ilk açılışında Unity, Test
Framework, Input System ve IDE paketlerini kendi uyumlu sürümlerine güncelledi ve `Packages/packages-lock.json`'ı
üretti (yukarıdaki tablo bu hâlidir). Paket güncellemeleri Package Manager'dan yapılıp `manifest.json` ve
`packages-lock.json` birlikte commit edilir.

`ProjectSettings/ProjectVersion.txt`: `6000.3.29f1`. Ekipteki herkes aynı yamayı kullanmalı; yama yükseltmesi ayrı
bir commit olarak yapılır.

### 3.1 Proje ayarları

İlk açılışta Unity'nin ürettiği `ProjectSettings/*.asset` dosyaları depodadır. Bilinçli olarak seçilen ayarlar
(`UnityProjectTests` ile korunur):

| Ayar | Değer | Neden |
|---|---|---|
| Active Input Handling | Input System Package (New) | Dokunmatik giriş yeni Input System ile |
| Color Space | **Linear** | URP ve doğru renk karışımı (PORTING_PLAN R-16); hedef cihazlar (GLES3/Vulkan/Metal) destekler |
| Default Orientation | **Portrait** | Oyun dikey (tasarım alanı 420×900) |
| Render Pipeline | `Art/Rendering/CubeHaul_URP_{Low,Medium,High}.asset` | Her kalite seviyesinin kendi URP asset'i; Graphics'te varsayılan High (Görev 18, [VISUALS.md](VISUALS.md)) |
| Kalite seviyeleri | **Low, Medium, High** | Android/iOS Medium ile, masaüstü High ile başlar |
| Asset Serialization / Version Control | Force Text / Visible Meta Files | Git'te okunur diff, kararlı GUID |
| Line endings for new scripts | Unix (LF) | `.gitattributes` ile aynı |
| Product Name | CubeHaul3D | |

Render dosyaları `Assets/_CubeHaul/Art/Rendering/` altında: `CubeHaul_URP_Low`, `CubeHaul_URP_Medium`, `CubeHaul_URP_High` (pipeline profilleri; High eski `CubeHaul_URP`'nin GUID'ini taşır), `CubeHaul_URP_Renderer` (üçünün ortak renderer'ı),
`UniversalRenderPipelineGlobalSettings`, `DefaultVolumeProfile`. Unity bunlara adla değil GUID ile başvurduğundan
`.meta` dosyalarıyla birlikte taşınabilirler.

Henüz karar bekleyen: **Company Name** (`DefaultCompany`) ve uygulama paket kimliği (`applicationIdentifier` boş;
`com.<şirket>.cubehaul3d` biçiminde, PORTING_PLAN §9).

## 4. Testler

| Takım | Yer | Ne sınar | Nerede koşar |
|---|---|---|---|
| EditMode | `Tests/EditMode` | Saf katmanların Unity'ye başvurmaması ve bağımlılık yönü; bölüm dosyalarının oyunun okuyucusuyla yüklenmesi; `SimConstants` değerleri | Unity Test Runner **ve** `dotnet test` (testler yalnızca NUnit ve saf .NET kullanır): NUnit 3.14 ile `CubeHaul.Tests`, Unity'nin NUnit 3.5'iyle `CubeHaul.UnityNUnitRun` (§6) |
| PlayMode | `Tests/PlayMode` | Motorun kare ilerletmesi; `WorldMapper` dönüşümü; oyun sahnesinin her ekran boyunda taşmadan yerleşmesi (Görev 11) | Yalnızca Unity |
| Yapı | `Tools/dotnet/CubeHaul.Tests/UnityProjectTests.cs` | Klasörler, asmdef kuralları, paket sürümlerinin tam sabitlenmesi, editör sürümü, proje ayarları (§3.1), URP ataması, `.meta` dosyaları | `dotnet test` |

EditMode testleri proje kökünü çalışma dizininden bulur (`ProjectPaths`). Editörde çalışma dizini proje köküdür,
`dotnet`'te ise derleme klasöründen yukarı çıkılır.

### 4.1 Testlerin süresi

EditMode testleri Unity'nin ana iş parçacığında koşar; testler sürerken editörün yanıt vermemesi bundandır. Bölümler
çoğaldıkça (307 bölüm, 1535 zorluk dosyası) bölüm başına testler çok uzadı. En büyük kazanç **raf**: geliştirme
sırasında oyunda yalnızca altı tema (446 bölüm) var, diğerleri `LevelShelf/`'te ve test edilmiyor
([LEVEL_PACK.md §6](LEVEL_PACK.md)); tam `dotnet test` 46 dakikadan 5 dakikaya indi. Ayrıca:

- **Önbellek (`Tests/EditMode/TestLevels.cs`):** Bölümler, zorlukları, temalar ve `difficulties.json` bir test koşusunda
  bir kez okunup bütün testlerce paylaşılıyor. Önceden pek çok test her vakasında bütün bölüm klasörünü yeniden
  okuyup ayrıştırıyordu (bir resim testi 307 vakanın her birinde 1535 zorluk dosyasını). Her koşu dosyaları baştan
  okur (`TestLevelsFreshEachRun`).
- **`Content` kategorisi:** Bölüm başına vakaların çoğu `[Category("Content")]` taşıyor. Hızlı koşuda bunlar dışarıda
  kalıyor; ama örnek bölümler (cube-hunt'ın 10'u ve her temanın ilk ve son bölümü) bütün bölüm başına kontrollerden yine
  geçiyor. Tek parça testler (bütün bölümleri tek testte oynayan) bölüm başına vakalara bölündü; hiçbiri Unity'nin
  test başına 3 dakika sınırına yaklaşmıyor.
  - **Unity Test Runner:** Category menüsünde yalnızca **Uncategorized**'ı işaretleyip **Run All** hızlı koşu;
    filtresiz **Run All** her şey.
  - **`dotnet test`:** `--filter "TestCategory!=Content"` hızlı koşu (burada yaklaşık 4 dakika), filtresiz her şey.
- **Ayrı bir Unity'de koşmak (`Tools/unity/run-tests.bat` / `run-tests.ps1`, Windows):** Testleri pencere açmadan,
  projenin yanındaki bir kopyasında (`..\CubeHaul3D-testrun`) koşar; açık editör kilitlenmez. Kopya her koşudan önce
  `Assets`, `Packages`, `ProjectSettings`, `LevelSources`, `LevelFormat` ve `docs`'tan aynalanır; `Library`'si korunur,
  yalnızca ilk koşu her şeyi içe aktarır. Sonuçlar NUnit XML olarak yazılır, sonunda özet ve kırmızılar basılır.
  Unity'nin yolu `ProjectSettings/ProjectVersion.txt`'teki sürümün Hub klasöründen bulunur (`-UnityPath` ile
  değiştirilir). Diskteki dosyalar aynalandığı için önce kaydedin.

  ```bat
  Tools\unity\run-tests.bat -Quick
  Tools\unity\run-tests.bat
  Tools\unity\run-tests.bat -Platform PlayMode
  Tools\unity\run-tests.bat -Filter DifficultyTests
  ```
- **GitHub Actions (`.github/workflows/tests.yml`):** Her PR'da ve `main`'e her push'ta Unity'siz testler:
  - `quick` işi: `.meta` denetimi, `Content` dışı testler ve TypeScript testleri.
  - `content` işi: `Content` kategorisi, aynı makinede dört süreçte yan yana (`Tools/dotnet/test-content.sh`).
    `TestLevels.Tag` her vakayı `Part1`–`Part4` kategorilerinden birine koyar. Son süreç ilk üçte olmayan her şeyi
    koşar; parçası olmayan bir `Content` testi de dışarıda kalmaz.
  - `unity-nunit` işleri: bütün EditMode testleri bir kez daha, Unity'nin NUnit 3.5'iyle (`CubeHaul.UnityNUnitRun`, §6);
    iki işte (`quick` ve `content`).
  - Hepsi **Release** derlemesiyle: aynı testler, Debug'ın iki katından hızlı.

  Yerelde aynı ağır testler:

  ```bash
  Tools/dotnet/test-content.sh CubeHaul.Tests
  ```

  Depo açık olduğu için dakikalar ücretsiz. Unity'nin kendi EditMode/PlayMode koşusu yine Unity'li bir makinede.

## 5. Unity Editor'de doğrulama adımları

1. Depoyu **eşitlenmeyen** yerel bir klasöre klonlayın (örn. `C:\Dev\CubeHaul3D`). OneDrive/Dropbox/Google Drive
   klasörlerinde Unity'nin paket önbelleği bozulur: paketler "symbolic link" ve "Invalid signature" uyarıları verir,
   Test Framework derlenemez ve testler `NUnit could not be found` hatasıyla düşer.
2. **Unity Hub › Add › Add project from disk** ile klasörü seçin ve **6000.3.29f1** ile açın. İlk açılışta Unity
   `Library/`'yi kurar; ilk açılış birkaç dakika sürer.
3. **Console** penceresinde derleme hatası olmamalı. Paket sürümüyle ilgili bir uyarı çıkarsa
   **Window ▸ Package Manager**'da önerilen sürüme güncelleyin.
4. **Window ▸ General ▸ Test Runner** › **EditMode** › **Run All**: 2776 testin hepsi yeşil olmalı (raftaki temalar sayılmaz, [LEVEL_PACK.md §6](LEVEL_PACK.md)) (Görev 23, 0–9 rakam ve A–Z harf bölümleri ve zorluk seçimi itibarıyla; zorluklar ve bölüm resimleri için 334 test ([DIFFICULTY.md](DIFFICULTY.md)), ses, ayarlar ve erişilebilirlik için 11 test ([FEEDBACK.md](FEEDBACK.md)), başlangıç paketi, rakamlar, harfler, Math, Geometry, Elements, Planets, Traffic Signs, Construction, Sea Life, Space, Fruits, Vegetables, Amusement Park, Food, Boats, Aircraft, Land Vehicles, Instruments, Sports, New Year, Halloween, Zoo, Sky ve Robots paketleri için 414 test (raftaki paketler bütün olarak, bölüm başına vakalar yalnızca oyundakiler için) ([LEVEL_PACK.md](LEVEL_PACK.md)), Board için 48, Game için 73, üretici/çözücü için 114, eşdeğerlik için 41, ekran yerleşimi için 53, küp alanı için 20, yollar için 168, kamyon hareketi için 12, oyun döngüsü için 56, JSON sayı okuma için 35, tepsi ve slot arayüzü için 28, oyun akışı için 6, 3D görünüm için 22, ilerleme ve yayın kilidi için 25, temalar için 10, bölüm editörü için 8 test dahil; [LEVEL_EDITOR.md](LEVEL_EDITOR.md), 64 bölümün kural ve görsel testleri de buna dahil; [THEMES.md](THEMES.md), [PROGRESS.md](PROGRESS.md), [VISUALS.md](VISUALS.md), [GAME_FLOW.md](GAME_FLOW.md), [TRAY_UI.md](TRAY_UI.md), [SESSION.md](SESSION.md)). Eşdeğerlik raporu `Logs/cubehaul-parity-report.txt`'ye yazılır ([PARITY.md](PARITY.md))
   (Görev 05'in 9 testi ve Görev 06'nın veri modeli testleri: `NoDataLossTests`, `RealLevelTests`, `DeepCopyTests`,
   `LevelRepositoryTests`, `ErrorReportTests`, `JsonWriterTests`).
5. Aynı pencerede **PlayMode** › **Run All**: 85 test yeşil olmalı (zorluk seçimi: `DifficultySceneTests` zorluk sayfasını ve Next ile sonraki zorluğu sınar; A–Z harfleri: `ThemeMenuSceneTests.AThemesLevelsScrollWhenTheyDoNotFit` bölüm sayfasının kaydırılmasını sınar; Görev 23: `SettingsSceneTests` ayarlar panelini, kalıcılığı, sesleri, sembolleri ve efekt ayarlarını sahnede sınar; Görev 22: `StarterPackSceneTests` her temadan bir yeni bölümü sahnede baştan sona oynar; Görev 21: `EditorTestLevelTests` bölüm editörünün Play Mode denemesini sınar; Görev 20: `ThemeMenuSceneTests` tema ve bölüm seçimini kayıtla birlikte sınar; Görev 19: `ProgressSceneTests` ilerlemenin kapanıp açılınca korunduğunu sınar; Görev 18: `TrayLookTests` tepsi ve slotların cube-hunt görünümünü sınar; `VisualSceneTests` 3D sahneyi ve Low/High kalite seviyelerini sınar; Görev 17: `GameFlowSceneTests` ilk 3 bölümü art arda oynar; Görev 16: `TrayInputTests` sanal fare ve dokunmatik ekranla aynı hamleleri, `GameSceneLayoutTests` 7 ekranda tepsiyi ve slotları sınar; Görev 15: `GameLoopTests` ilk bölümü sahnede baştan sona oynar; Görev 14: `TruckTests`; Görev 13: `RoadDebugGizmosTests`; Görev 12: `GridPresenterTests` çileği 3D küplerle çizer, [GRID_VIEW §5](GRID_VIEW.md#5-doğrulama); Görev 11: `GameSceneLayoutTests` sahneyi 7 ekran boyunda ölçer, [SCENE_LAYOUT §5](SCENE_LAYOUT.md#5-doğrulama)).
6. Menüden **CubeHaul ▸ Validate Level Files**: Console'da "all 19 level files are valid" yazmalı.
7. **CubeHaul ▸ Setup ▸ Open Game Scene** ile sahneyi açıp Play: Game penceresinde 1080×1920 ve 1170×2532 çözünürlüklerinde tahta üstte, slotlar ortada, tepsi altta, hiçbir şey taşmadan görünmeli. Oluşan sahneyi, `LevelLibrary.asset`'i ve `ProjectSettings/EditorBuildSettings.asset`'i commit edin.
8. Menüden **CubeHaul ▸ Levels ▸ Verify Baked Trays**: Console'da "19 level files, 0 out of date, 0 without generation settings, 0 unreadable, 0 unverified" yazmalı (birkaç saniye sürer).
9. URP, giriş sistemi ve oynatıcı ayarları depoda hazırdır (§3.1); elle bir şey atamak gerekmez.
10. Unity bir ayarı ya da paketi değiştirirse ilgili dosyaları commit edin (`Packages/*.json`, `ProjectSettings/*`,
   `.meta`). `Library/`, `Temp/`, `Logs/`, `UserSettings/` ve kökteki `.csproj`/`.sln` dosyaları `.gitignore`'dadır.

Komut satırından (CI için) aynı testler:

```bash
Unity -batchmode -nographics -projectPath . -runTests -testPlatform EditMode -testResults TestResults/editmode.xml -logFile -
```

```bash
Unity -batchmode -projectPath . -runTests -testPlatform PlayMode -testResults TestResults/playmode.xml -logFile -
```

(`-runTests` testler bitince editörü kapatır; `-quit` eklenmez. Unity yolu işletim sistemine göre değişir, örn.
macOS'ta `/Applications/Unity/Hub/Editor/6000.3.x/Unity.app/Contents/MacOS/Unity`.)

## 6. Editör olmadan yapılan doğrulama

```bash
cd Tools/dotnet/CubeHaul.Tests && dotnet test
```

```bash
node Tools/unity/metas.mjs --check
```

```bash
dotnet build Tools/dotnet/CubeHaul.UnityNUnitCheck
```

```bash
dotnet test Tools/dotnet/CubeHaul.UnityNUnitRun
```

- `Tools/dotnet/CubeHaul.Domain`, `CubeHaul.Levels`, `CubeHaul.Gameplay`: `Assets` altındaki kaynakları
  `netstandard2.1` + C# 9 ile, **UnityEngine olmadan** derler; proje başvuruları asmdef başvurularıyla aynıdır
  (test edilir).
- `Tools/dotnet/CubeHaul.Tests`: Unity EditMode testlerini (`Assets/_CubeHaul/Tests/EditMode`) aynen derleyip koşturur;
  bölüm formatı, golden fixture ve proje yapısı testleri de buradadır. **2982 / 2982 geçti**, EditMode'un 2776 testi (yaklaşık 7 dakika; `--filter "TestCategory!=Content"` ile yaklaşık 2 dakika, §4.1) dahil (Görev 18). Bellek ayırmama testleri (`BoardAllocationTests`,
  `GameAllocationTests`) yalnızca burada koşar: `GC.GetAllocatedBytesForCurrentThread` Unity profilinde yok.
  `GeneratorTimingTests` bölüm başına üretim süresini yazar ([LEVEL_GENERATION §5](LEVEL_GENERATION.md#5-önceden-üretim-ve-çalışma-zamanı)).
- `Tools/dotnet/CubeHaul.UnityNUnitCheck`: yalnızca derleme, test koşmaz. EditMode testlerini Unity'nin derlediği gibi
  derler: Unity'nin NUnit'i (`com.unity.ext.nunit`, NUnit 3.5), .NET Framework, C# 9. `CubeHaul.Tests` NUnit 3.14 ile
  koşar; 3.14'te olup Unity'de olmayan bir API (`Is.AnyOf`, `Assert.Multiple`…) orada geçer, Unity'nin derlemesini
  bozar (Görev 16'da oldu). Bu proje onu burada yakalar.
- `Tools/dotnet/CubeHaul.UnityNUnitRun`: EditMode testlerini Unity'nin NUnit'iyle (3.5) derleyip **koşturur**
  (net8.0, NUnit 3.5'in netstandard yapısı). İki NUnit bazı assert'leri farklı değerlendirir; 3.14'te geçen test
  Unity'de düşebilir. Görev 43–45'te 14 test böyle düştü: hata mesajında beklenen ve gerçekleşen değer aynı
  görünüyordu. Bu proje o 14 hatanın aynısını verir. Tam koşu yaklaşık 15 dakika; `--filter` çalışır (bu yüzden test
  adaptörü 3.17'de sabit: 4.x NUnit 3.5'te filtreyi yok sayıp her testi koşuyor). Derleme adı Unity'deki gibi
  `CubeHaul.Tests.EditMode`'dur, `InternalsVisibleTo` aynen geçerlidir.

  ```bash
  dotnet test Tools/dotnet/CubeHaul.UnityNUnitRun --filter "FullyQualifiedName~MultiColorCrateTests"
  ```

  **NUnit 3.5'te dikkat:** `Is.EqualTo` ile tuple karşılaştırması `ValueTuple.Equals`'tır. Bunun sonuçları:
  - tuple içindeki dizi ya da liste referansla karşılaştırılır;
  - `int` ile `byte`, `int?` ile `int` farklı tür sayılır.

  Bu yüzden diziler ayrı assert edilir. Tuple içine yalnızca aynı türden skaler değerler (ya da metin) konur.
- Presentation, UI, Editor ve PlayMode kodu Unity API'si kullandığı için burada derlenemez. Bu yüzden yalnızca yerleşik,
  uzun süredir değişmeyen API'ler kullanıldı (`Vector3`, `Color32`, `GameObject`, `Time.frameCount`, `MenuItem`,
  `Debug.Log`, `UnityTest`). Kesin doğrulama §5'teki adımlardır.

## 7. `.meta` dosyaları

Her asset ve klasörün `.meta` dosyası commit edilir; böylece GUID'ler her makinede aynıdır ve sahne/prefab
başvuruları kopmaz. Eksik `.meta`'lar `node Tools/unity/metas.mjs` ile üretilir. GUID yoldan türetildiği için bu
çıktı deterministiktir. Var olan `.meta`'lara dokunulmaz; Unity onları sahiplenir. `npm run export:golden` yeni
golden dosyaları için bu adımı kendisi çalıştırır. `--check` eksik ya da sahipsiz `.meta`'yı bildirir.
