# Ana menü ve ekran akışı (Görev 30)

Oyun artık doğrudan tema kartlarında değil, **Home** (ana menü) ekranında açılıyor. Tüm ekranlar tek bir akışa bağlı:

```
Home ──Play/Continue──────────────► Bölüm (başlangıç ekranı) ─► Oynanıyor ─► Sonuç (Won / Stuck)
  │                                    ▲
  ├──Daily Puzzle──► Günün bulmacası (başlangıç ekranı) ─► … ─► Home (Görev 51)
  └──Themes──► Tema kartları ─► Temanın bölümleri ─► (Zorluklar) ─┘
  └──Settings (her ekranın üstünde açılabilir)
```

Kurallar motor içermeyen `Gameplay/Flow/ScreenNavigation.cs` dosyasında. UI yalnızca bu kuralların dediğini yapıyor.
Böylece kurallar EditMode'da Unity olmadan test ediliyor.

## 1. Rotalar

`ScreenRoute`: `Home`, `Themes`, `Levels`, `Difficulties`, `Gameplay`, `Settings`, `Garage`, `Gallery`, `Achievements`, `Weekly`, `Endless`.

- `ScreenNavigation.IsAvailable(route)`: rotanın ekranı yapıldı mı. Son eksik olan `Gallery` Görev 57'de eklendi
  ([GALLERY.md](GALLERY.md)); artık hepsi `true`. Çalışmayan düğme gösterilmiyor.
- `ScreenNavigation.Parent(route)`: her rotanın geri gittiği yer. Zorluklar → Bölümler → Temalar → Home. Bölüm →
  temanın bölümleri. Her rota en çok dört adımda Home'a varıyor, döngü yok.

## 2. Home

`UI/Menu/HomeView.cs`, çalışma anında kuruluyor. Arka planı tema menüsüyle aynı gradyan ve tüm dokunuşları alıyor.
İçerik `SafeAreaFitter` altında, yani çentik ve ev çubuğundan uzak duruyor.

| Öğe | Ne gösteriyor / ne yapıyor |
|---|---|
| **Günlük ödül kartı** | Günün ödülü ve **Collect** (Görev 52, [DAILY_GIFT.md](DAILY_GIFT.md)). Yalnız ekonomi açıkken; en üstte |
| Başlık | "CubeHaul" |
| İlerleme satırı ve çubuk | `12/146 levels · 3/6 themes open`. Temasız oyunda yalnızca `12/146 levels` |
| **Play / Continue** | Yeni oyuncuda (hiç kazanılmış bölüm ve kayıtlı seçim yok) "Play", sonra "Continue". Altında açılacak bölüm yazıyor, ör. `Animals · 3/24 · Frog` |
| **Daily Puzzle** | Günün bulmacası (Görev 51, [DAILY.md](DAILY.md)). İkinci satırı: kazanıldı mı ve 00:00 UTC'ye kalan süre. İlk açılışta "Preparing…". Havuzu olmayan oyunda gizli |
| **Themes** | Tema kartları. Temasız oyunda gizli |
| **Weekly** | Haftalık görevler sayfası, Home'un üstünde (Görev 54, [WEEKLY.md](WEEKLY.md)). Themes'in yanında; altında ilerleme ya da `Reward ready`. Görev dosyası olmayan oyunda gizli |
| **Garage** | Kamyon garajı (Görev 41, [GARAGE.md](GARAGE.md)). Bölümsüz oyunda gizli |
| **Achievements** | Başarımlar sayfası, Home'un üstünde (Görev 53, [ACHIEVEMENTS.md](ACHIEVEMENTS.md)). Garage'ın yanında; başarım dosyası olmayan oyunda gizli |
| **Endless** | Endless sayfası, Home'un üstünde (Görev 55, [ENDLESS.md](ENDLESS.md)). Settings'in yanında; altında bekleyen aşama ya da en iyi. Dosyası ya da resim havuzu olmayan oyunda gizli |
| **Settings** | Ayarlar paneli, Home'un üstünde |
| **Gallery** | Kazanılan resimlerin galerisi, Home'un üstünde (Görev 57, [GALLERY.md](GALLERY.md)). How to play'in yanında; altında toplanan resim sayısı. Bölümsüz oyunda gizli |
| **How to play** | Öğretici, baştan (Görev 31, [TUTORIAL.md](TUTORIAL.md)). Yeni oyuncuda öğretici Home'dan önce kendiliğinden açılıyor |

Özet `HomeSummary.For(catalog)` ile, Home her açıldığında katalogdan yeniden okunuyor.

**Continue** oyuncunun kaldığı bölümü açıyor: `LevelCatalog.ResumeIndex`. Bu, kayıttaki seçili bölüm açıksa o, değilse
ilk açık ve bitmemiş bölüm. **Kilitli bölüm asla açılmıyor**; kayıt kilitli bir bölümü gösterse bile.

- Home'un altında zaten o bölüm varsa (ör. oyun sırasında Themes → ‹ ile Home'a gelindiyse), Continue Home'u kapatıyor
  ve bölüm **olduğu gibi** sürüyor. Yeni oturum açılmıyor, hiçbir şey kaybolmuyor.
- Değilse bölüm başlangıç ekranında açılıyor (`GameSessionDriver.OpenLevel(index, true)`).

Home ilerlemeyi okuyor ama kendiliğinden **hiçbir şey yazmıyor**; yalnız oyuncu günlük ya da haftalık bir
ödülü alınca (Görev 52, 54), önceki bir kayıt başarısız olduysa, eski bir kaydın hak ettiği başarımlar ilk kez açılınca
(Görev 53) ya da yeni bir hafta başlayınca (Görev 54) yazıyor. Endless sayfası koşu başlarken ve
biterken yazıyor (Görev 55). Kayıt ve bölüm davranışı Görev 19, 20 ve 29'daki gibi.

## 3. Geri tuşu (ESC / Android geri)

`UI/Menu/NavigationController.cs` her karede `Keyboard.current.escapeKey`'i okuyor. Android'in geri düğmesi Input
System'de Escape olarak geliyor. Ne yapılacağına `ScreenNavigation.OnBack(state)` karar veriyor. **Öncelik en üstteki
katmandan başlıyor:**

| Durum | Geri tuşu |
|---|---|
| "Leave this level?" açık | Kapatıyor (Stay), bölüm sürüyor |
| Ayarlar açık | Ayarları kapatıyor. Altındaki ekran neyse ona dönülüyor |
| Garajın satın alma sorusu açık | Soruyu kapatıyor, hiçbir şey ödenmiyor (`CloseGarageConfirm`, Görev 41) |
| Garaj | Home'a (`GarageToHome`, Görev 41) |
| Başarımlar | Sayfayı kapatıyor, altında Home var (`CloseAchievements`, Görev 53) |
| Haftalık görevler | Sayfayı kapatıyor, altında Home var (`CloseWeekly`, Görev 54) |
| Endless sayfası | Kapatıyor, altında Home var (`CloseEndless`, Görev 55) |
| Galeride açılmış resim | Resmi kapatıyor, galeri kalıyor (`CloseGalleryCard`, Görev 57) |
| Galeri | Kapatıyor, altında Home var (`CloseGallery`, Görev 57) |
| Zorluklar / Bölümler | Bir sayfa geri |
| Tema kartları | Home'a. Home'suz bir sahnede (testler) alttaki bölüme ya da hiçbir yere |
| Home | Hiçbir şey. Oyun kendini kapatmıyor |
| Bölüm **oynanıyor** | "Leave this level?" soruluyor |
| Bölüm başlangıç ekranında / Won / Stuck | Sormadan temanın bölümlerine (temasızsa Home'a; Endless aşamasında Endless sayfasına) |

**Çıkış onayı yalnızca aktif oyunda** (`FlowScreen.Playing`) gösteriliyor
(`ScreenNavigation.NeedsLeaveConfirm`). Başlangıç ekranında kaybedilecek bir şey yok. Won ve Stuck'ta deneme zaten
bitmiş, kazanç kaydedilmiş.

**Leave** `GameSessionDriver.Leave()`'i çağırıyor: aynı bölüm başlangıç ekranına dönüyor, böylece menülerin altında
hiçbir şey hareket etmiyor. Yarım kalan deneme saklanmıyor ve ilerleme değişmiyor. Ardından temanın bölümleri
gösteriliyor. **Stay** bölümü olduğu gibi sürdürüyor.

iOS'ta geri tuşu yok. Oradan Home'a yol alt çubuktaki **Themes** → **‹** düğmeleri. Bu yolda bölüm duraklatılıyor
ama bırakılmıyor, Continue ile kaldığı yerden sürüyor.

## 4. Modallar ve duraklama

- Home, tema menüsü, ayarlar ve çıkış penceresi tam ekran, `raycastTarget` açık bir arka planla açılıyor. **Altındaki
  hiçbir şey dokunuş almıyor.** Bu, PlayMode'da gerçek EventSystem raycast'iyle test ediliyor.
- Hepsi açıkken `GameSessionDriver.Paused` true. Ayarlar ve çıkış penceresi açılmadan önceki `Paused` değerini saklıyor
  ve kapanınca geri veriyor. Home'da açılan ayarlar kapanınca oyun hâlâ bekliyor; oyunda açılan ayarlar kapanınca oyun
  sürüyor.
- Sıra (alttan üste): oyun → sonuç panelleri → tema menüsü → Home → ayarlar → çıkış penceresi.

## 5. Çift dokunuş

Her eylem yalnızca kendi ekranı açıkken çalışıyor. Hızlı ikinci dokunuş ekran değiştikten sonra geldiği için hiçbir şey
yapmıyor. **Aynı anda tek bir oturum** oluyor:

| Eylem | Koruma |
|---|---|
| Home Play/Continue, Themes, Settings | Home açık değilse `false` |
| Bölüm kutusu (`ChooseTile`) | Menü Levels sayfasında değilse `false` |
| `ChooseLevel` | Menü kapalıysa `false` |
| Tema kartı (`ChooseTheme`) | Menü Themes sayfasında değilse `false` (Görev 20'den) |
| Başlangıç ekranı Play | Yalnızca `FlowScreen.Start`'ta |
| Won → Next | Yalnızca `FlowScreen.Won`'da ve menü kapalıyken. İki dokunuş tek bölüm ilerletiyor |
| Stuck → Retry / +1 Slot | Yalnızca `FlowScreen.Stuck`'ta |
| Çıkış penceresi Leave / Stay | Pencere açık değilse `false` |

## 6. Geçişler, azaltılmış hareket, Safe Area

Ekran geçişleri **anında**, animasyonsuz. Bu yüzden "Reduce motion" ayarıyla zaten uyumlu; ayar açıkken de kapalıyken
de aynı davranıyor. Home ve tema menüsünün içerikleri `SafeAreaFitter` altında. Ayarlar ve çıkış penceresi ekranın
ortasında duran kartlar, kenarlara değmiyor.

## 7. Parçalar

| Katman | Dosya | Ne |
|---|---|---|
| Gameplay (motor yok) | `Flow/ScreenNavigation.cs` | `ScreenRoute`, `BackAction`, `NavigationState`, `ScreenNavigation` (rotalar, geri kuralı, onay kuralı), `HomeSummary` |
| Presentation | `Session/GameSessionDriver.cs` | `Leave()`: aynı bölüm başlangıç ekranında, ilerleme değişmeden |
| UI | `Menu/HomeView.cs` | Ana menü |
| UI | `Menu/NavigationController.cs` | Geri tuşu, çıkış penceresi, `HandleBack()`, `LeaveLevel()` |
| UI | `Menu/MenuWidgets.cs` | Home ve pencerenin ortak parçaları |
| UI | `Menu/ThemeMenuView.cs` | `Home` bağlantısı: tema kartlarında ‹ Home'a gidiyor, ayarlar düğmesi sağa kayıyor. `ChooseTile` / `ChooseLevel` korumaları |
| UI | `GameFlowView.cs` | Panel düğmelerinin ekran korumaları |
| UI | `GameSceneComposer.cs` | `Composition.Home`, `Composition.Navigation` |
| Editor | `GameSceneBuilder.cs` | Oyun sahnesi Home'da açılıyor (`Home.ShowOnStart = true`; önceden `Menu.ShowOnStart`) |

## 8. Testler

| Test | Tür | Ne |
|---|---|---|
| `NavigationTests` (11) | EditMode | Rotalar ve `IsAvailable`; her rota Home'a varıyor; onay yalnızca oynarken; geri tuşu önceliği (pencere → ayarlar → menü → bölüm), Home'da hiçbir şey; `HomeSummary` yeni oyuncu / ilerlemeli oyuncu / kilitli seçim / gerçek oyun / boş / temasız |
| `NavigationSceneTests` (7) | **PlayMode** | Temiz açılış (Home, Play, gerçek dokunuşlar, alttaki oyun dokunuş almıyor); Continue (yeniden açılınca kayıttaki bölüm, kayıt değişmiyor; menüden Home'a dönüp aynı oturumla sürüyor); tema seçimi ve geri tuşuyla Home'a; kilitli tema ve bölüm; hızlı çift dokunuş (Play, bölüm kutusu, Next, Retry); çıkış penceresi (soruluyor, modal dokunuş alıyor, Stay sürdürüyor, Leave temanın bölümlerine götürüyor ve kayıt yazmıyor); ayarlar Home'da ve oyunda açılıp kapanıyor |
| `EditorTestLevelTests` | PlayMode | Editörden gelen test bölümünde Home açılmıyor; bölüm reddedilirse oyun Home'da açılıyor |

```bash
cd Tools/dotnet && dotnet test CubeHaul.Tests --filter "FullyQualifiedName~NavigationTests"
```

PlayMode testleri yalnızca Unity Test Runner'da çalışıyor (CI'da çalışmıyor).

## 9. Elle doğrulama

1. **CubeHaul ▸ Setup ▸ Create Game Scene** → **Rebuild**, sonra Play.
2. Oyun Home'da açılmalı. Yeni oyuncuda "Play", altında `Animals · 1/24 · …`.
3. Play → bölüm başlangıç ekranı. Play → oyna. **ESC** → "Leave this level?". ESC → pencere kapanır, oyun sürer.
   Tekrar ESC → **Leave** → Animals'ın bölümleri. ESC → tema kartları. ESC → Home.
4. Home → **Themes** → kilitli bir karta dokun: hiçbir şey olmamalı. Animals → kilitli bir bölüm: hiçbir şey.
5. Bir bölüm kazan, Home'a dön (Themes → ‹): "Continue" ve bir sonraki bölüm yazmalı. Oyunu kapatıp açınca da aynı.
6. Home → **Settings** → ESC: ayarlar kapanır, Home kalır.
7. Oyun sırasında alt çubuktaki **Settings** → ESC: ayarlar kapanır, oyun **sorulmadan** sürer.
8. Kazanınca **Next level**'a hızlıca iki kez bas: yalnızca bir bölüm ilerlemeli.
9. Game görünümünde bir telefon çözünürlüğü (çentikli) seç: Home'daki düğmeler güvenli alanda kalmalı.
