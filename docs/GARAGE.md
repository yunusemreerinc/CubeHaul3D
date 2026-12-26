# Kamyon Garajı ve Kişiselleştirme Ekranı (Görev 41)

Garaj, Home'daki **Garage** düğmesiyle açılıyor. Oyuncu burada kamyon skinlerini görüyor, açıyor ve seçiyor. Görev
38'in skin kataloğu ve `GarageService`'i, Görev 37'nin ekonomisi ve Görev 30'un navigasyonu kullanılıyor.

Skin yalnızca görünüş. Garaj oyun kurallarına hiçbir şey eklemiyor. Bir bölüm her skinde kare kare aynı oynanıyor.
Ödeme SDK'sı yok; satın alma yalnızca oyun içi sanal coin ile yapılıyor.

## 1. Ekran

`UI/Menu/GarageView.cs`. Home gibi çalışma anında kuruluyor. Arka planı tüm dokunuşları alıyor ve garaj açıkken oyun
bekliyor (`driver.Paused`). İçerik `SafeAreaFitter` altında.

| Öğe | Ne gösteriyor / ne yapıyor |
|---|---|
| Başlık | "Garage" |
| **Back** (sol üst) | Home'a döner |
| Coin bakiyesi (sağ üst) | `400 coins`. Yalnızca ekonomi açıkken |
| 3D önizleme | Seçili kartın kamyonu, yavaşça dönüyor (bkz. §4) |
| Ad ve durum satırı | `City Mini` / `150 coins · you have 400`, `Complete 10 levels · 3/10`; kullanımdaki kamyonda `Your trucks drive this one.` |
| **Eylem düğmesi** | Seçili kart için: `Use`, `Unlock`, `Unlock · 150`; yapılamıyorsa gerekçe (`Locked`, `Not enough coins`, `Not on sale`, `In use`) |
| Mesaj satırı | Son işlemin sonucu ve kaydı: `City Mini unlocked. Saved on this device.` |
| Kartlar (3 × 2, ekranın altında) | Her skin için: rozet (`In use` yeşil, `Owned` mavi, `Locked` gri), ad, açılma koşulu ya da fiyat, ilerleme (`0/10`). Yazı sığmazsa küçülüyor (en az 11) |

**Yerleşim:** Kartlar güvenli alanın altına yaslı (başparmağın eriştiği yer). Önizleme, ad, durum, düğme ve mesaj
başlık ile kartlar arasındaki alana ortalanıyor. Önizleme bu alana sığacak kadar büyük (150–300 birim); kısa ya da
çentikli ekranlarda küçülüyor, böylece hiçbir öğe kartların üstüne binmiyor.

Garaj açıldığında kullanımdaki skin seçili oluyor. Bir karta dokunmak yalnızca onu seçiyor (önizleme ve eylem düğmesi
ona geçiyor). Kilitli bir kamyon da önizlenebiliyor.

Kart metinleri ve düğme kararları motordan bağımsız `Gameplay/Garage/GarageScreen.cs` içinde (`GarageScreen.Cards`,
`GarageCard`). Böylece EditMode'da Unity olmadan test ediliyor.

## 2. Unlock ve Equip ayrı işlemler

| Kart durumu | Eylem | Ne olur |
|---|---|---|
| Kullanımda | yok (`In use`) | Hiçbir şey |
| Sahip olunan | **Use** | `TryEquipSkin`: seçilir ve kaydedilir |
| İlerleme/başarı koşulu sağlanmış | **Unlock** | `TryUnlockSkin`: açılır, kaydedilir. Seçilmez |
| Coin skini, yeterli coin, ekonomi açık | **Unlock · fiyat** | Önce onay sorusu (bkz. §3) |
| Coin skini, coin yetersiz | yok (`Not enough coins`) | Hiçbir şey ödenmez, soru açılmaz |
| Coin skini, ekonomi kapalı | yok (`Not on sale`) | Klasik oyunda coin harcanamaz |
| Koşul sağlanmamış | yok (`Locked`) | Hiçbir şey |

- Yalnızca sahip olunan skin seçilebiliyor. Açmak seçmek demek değil; oyuncu ayrıca **Use**'a dokunuyor.
- Koşulu sağlanmış skinler garaj açılınca kendiliğinden açılmıyor (`UnlockEarned` çağrılmıyor); oyuncu kendisi açıyor.
- Varsayılan skin (`classic`) her zaman sahip olunan ve her zaman yeniden seçilebilen skin.

## 3. Satın alma: açık onay, tek tahsilat

Coin skininde eylem düğmesi önce bir soru açıyor: **"Unlock City Mini?"** / "This spends 150 of your 400 coins."
**Cancel** ya da geri tuşu hiçbir şey ödemeden kapatıyor. **Unlock** coin'i bir kez öder ve skini açar.

Çift ödeme şu katmanlarla engelleniyor:

1. Soru açıkken eylem düğmesi ikinci bir soru açmıyor (`Act()` → `false`). Soru tüm dokunuşları alıyor.
2. `GarageCheckout.Confirm` soruyu kilit açılmadan **önce** kapatıyor. İkinci dokunuş (çift dokunuş ya da kilit
   açılırken gelen dokunuş) onaylanacak bir şey bulamıyor ve hiçbir şey ödemiyor (`null`).
3. `GarageService.Unlock` sahip olunan skini reddediyor (`AlreadyOwned`). Yani bir onay arada kaçsa bile ikinci
   tahsilat olamıyor.

Cüzdanda her alım `skin-<id>` konulu tek bir işlem olarak duruyor.

## 4. 3D önizleme: kendi kamerası, kendi katmanı

`Presentation/Trucks/TruckPreview.cs`:

- **Katman:** `TruckPreview` (ProjectSettings ▸ Tags and Layers, user layer 8). Proje bu adı bilmiyorsa 31 kullanılıyor.
- **Sahne:** Tahtadan çok uzakta (`y = -2000`) kendi `Truck Preview Stage` nesnesi ve dönen bir tabla.
- **Kamera:** Kendi kamerası yalnızca bu katmanı görüyor ve bir `RenderTexture`'a çiziyor; garaj ekranı bunu bir
  `RawImage`'da gösteriyor. Oyunun kamerası bu katmanı hiç çizmiyor (sahne kurucusu ve önizleme, ikisi de katmanı
  diğer kameraların `cullingMask`'inden çıkarıyor).
- **Kamyon:** `TruckSkinLibrary`'den (havuzun kullandığı aynı model) **kendi kopyası**, kendi turuncu boya
  malzemeleriyle. Havuzdan kamyon almıyor, oyun oturumu ya da bölüm yüklemiyor, oyun kamyonunun prefab'ına
  dokunmuyor. Kamera, kamyonun sınır küresi her dönüşte sığacak uzaklığa yerleşiyor.
- **Kapanınca:** Kamyon kopyası, resim ve malzemeler yok ediliyor, kamera kapanıyor.
- **Işık:** Sahnenin güneşi ve ortam ışığı kullanılıyor (ayrı ışık yok; URP'nin ana ışık seçimini bozmamak için).

| Kalite | Resim | Kenar yumuşatma | Dönüş |
|---|---|---|---|
| Low | 256 px | 1× | 24°/sn |
| Medium | 384 px | 2× | 24°/sn |
| High | 512 px | 4× | 24°/sn |
| Reduced motion (her kalitede) | aynı | aynı | **yok**: kamyon 3/4 açıda (−35°) duruyor |

Bu kararlar motordan bağımsız `GaragePreviewLook.For(tier, reducedMotion)` içinde. Ayar garaj açıkken değişirse
önizleme hemen uyuyor.

## 5. Seçimin kalıcılığı, tema önceliği ve güvenli oturum sınırı

- **Kalıcılık:** Seçili `skinId` ilerleme kaydında (`PlayerProgress.Garage.SelectedSkinId`, şema 5) duruyor. Oyun
  yeniden açıldığında garaj aynı skinde açılıyor ve kamyonlar aynı modelle sürüyor.
- **Geçersiz ID / kaldırılmış asset:** Katalogda olmayan ya da sahip olunmayan bir id varsayılan skin sayılıyor
  (`GarageService.Equipped`). Kayıttaki id olduğu gibi korunuyor. Bir modelin prefab'ı yoksa çalışma anında
  kuruluyor; bilinmeyen model id'si klasik model oluyor.
- **Tema önceliği** (`TruckLook.Choose`, `ThemeVisualApplier.TruckFor`):
  - Oyuncunun **kendi seçtiği** skin (varsayılan dışında, geçerli ve sahip olunan) her zaman kazanıyor.
  - Varsayılan skinde, temanın kendi kamyon modeli (`themes.json` `visual.truckVariant`, sahne listeliyorsa)
    gösteriliyor.
  - Geri kalan her durumda oyuncunun (standart) kamyonu.
  - Bugün tüm temalar `standard` kullanıyor; kural ileride tema kamyonu eklenirse ne olacağını belirliyor.
- **Güvenli sınır:** Yolda kamyon varken seçilen skin oyuncunun altındaki kamyonları değiştirmiyor. Yeni model bir
  sonraki bölüm başlarken (`LevelStarted`) havuza geçiyor. Yolda kamyon yoksa (menüler, bölümler arası) hemen geçiyor.

## 6. Kayıt başarısız olursa

`GameSessionDriver` artık son kaydın sonucunu tutuyor: `LastSaveOk`, `LastSaveProblem`, `RetrySave()`.

- Kayıt başarısız olursa bellekteki durum tutarlı kalıyor: coin düşülmüş **ve** skin açılmış (ya da seçilmiş), ikisi
  birlikte. Yarım işlem yok ([ECONOMY.md](ECONOMY.md) §5 ile aynı ilke).
- Mesaj satırı bunu söylüyor: `City Mini unlocked. Not saved yet: the game will try again.`
- Garajdaki bir sonraki işlemden önce ve garaj kapanırken kayıt yeniden deneniyor. Başarılı ilk kayıt coin'i ve skini
  tek anlık görüntüde yazıyor. Son iyi kayıt bu arada bozulmuyor.
- Başarısız kayıttan sonra tekrar dokunmak ikinci tahsilat yapmıyor.
- Testler için `UseProgressStorage(IProgressStorage)` eklendi (yazamayan bir depolama verilebiliyor).

## 7. Navigasyon

- `ScreenNavigation.IsAvailable(Garage)` artık `true`. `Gallery` Görev 57'de eklendi ([GALLERY.md](GALLERY.md)).
- `Parent(Garage)` = Home.
- Geri tuşu (en üstteki önce): ayrılma diyaloğu → ayarlar → **garajın satın alma sorusu** (`CloseGarageConfirm`,
  hiçbir şey ödenmez) → **garaj** (`GarageToHome`).
- `NavigationController.Current` garaj açıkken `Garage` döndürüyor.
- Home düğmeleri: Play, Themes, **Garage**, Settings, How to play.

## 8. Testler

- **EditMode `GarageScreenTests`** (motordan bağımsız, `dotnet test` ile de):
  - İlk kullanımda kartlar, rozetler, koşul ve fiyat metinleri.
  - Coin skini yalnızca yeterli coin ve ekonomi açıkken satışta.
  - İlerleme skini iki adımda: Unlock, sonra Use.
  - Yalnızca sahip olunan skin seçiliyor.
  - Onay: soru önce, bir "evet" bir tahsilat; çift dokunuş ve kilit açılırken gelen dokunuş hiçbir şey ödemiyor;
    "hayır" hiçbir şey ödemiyor.
  - Tema önceliği tablosu, `HasOwnChoice`, kaldırılmış ya da sahip olunmayan id.
  - Önizleme görünümü (Low/Medium/High, reduced motion) ve TagManager'da 8. katman.
- **EditMode `NavigationTests`:** Garaj rotası açık; garajda geri tuşu (spec değişikliği nedeniyle güncellendi).
- **PlayMode `GarageSceneTests`** (yalnızca Unity Test Runner):
  - İlk kullanım: Home'dan açılış, varsayılan kamyon kullanımda, kartlar, önizlemenin kendi kamerası/katmanı,
    oyundan hiçbir şey almaması, açılışın kayıt yazmaması.
  - Yetersiz coin ve ekonomi kapalı.
  - Onaylı satın alma, çift dokunuşta tek tahsilat, iptal.
  - Use ayrı adım; oyun yeniden açılınca aynı skin.
  - Back ve geri tuşu: önce soru, sonra Home; önizleme kapanıyor.
  - Başarısız kayıt: coin ve skin bellekte birlikte, sonra birlikte kaydediliyor.
  - Reduced motion'da önizleme duruyor, aksi halde dönüyor.
  - Oyuncunun skini tema kamyonunu bir sonraki bölümden itibaren geçiyor; kaldırılmış id varsayılana dönüyor.
  - Skin hiçbir kuralı değiştirmiyor: aynı bölüm classic ve mini ile kare kare aynı iz.

```bash
cd Tools/dotnet && dotnet test CubeHaul.Tests --filter "FullyQualifiedName~GarageScreenTests|FullyQualifiedName~NavigationTests"
```

## 9. Unity Editor'da elle doğrulama (Kontrol kapısı G)

1. Projeyi açın; **Edit ▸ Project Settings ▸ Tags and Layers**'ta User Layer 8'in `TruckPreview` olduğunu görün.
2. **CubeHaul ▸ Setup ▸ Create Game Scene** ile `GameScene.unity`'yi yeniden kurun (garaj ve önizleme bileşenleri
   sahneye eklenir).
3. Play: Home'da **Garage**'a dokunun. Classic Pickup kullanımda, önizlemede dönüyor olmalı.
4. Her karta dokunup altı modelin önizlemesine bakın: kamyon kadraja sığıyor, kesilmiyor, ışık doğal.
5. Ekonomi açıkken (Game Loop ▸ GameSessionDriver ▸ Economy) bir coin skini alın: soru, tek tahsilat, `Use`.
6. Garajdan çıkıp her temada bir bölüm açın: seçilen model sürüyor, küp kasanın ankrajına oturuyor, ortam doğru.
7. Ayarlarda Effects ▸ Low ve Reduced motion'ı açıp garaja dönün: önizleme duruyor, resim daha küçük; oyun içi
   davranış Görev 40'taki gibi.
8. Görsel kalite elle incelenmeden kabul verilmez.
