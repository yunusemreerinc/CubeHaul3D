# CubeHaul3D — Claude Code / Codex geliştirme görevleri 29–60

**Kaynak:** https://github.com/yunusemreerinc/CubeHaul3D · `main`  
**Teknoloji:** Unity 6.3 LTS / URP / C#  
**Başlangıç noktası:** Görev 01–23 kaynak kod seviyesinde büyük ölçüde tamamlanmış; 44 bölüm, 5 tema, JSON formatı v1, Level Editor, saf C# çekirdek, sabit adımlı simülasyon, yerel kayıt, 3D kamyon ve küpler, EditMode/PlayMode ve .NET test altyapısı mevcut.  
**Kapsam dışı:** Görev 24–28 (mobil build/yayın, mağaza, fiziksel cihaz performans kabulü), reklam, IAP, gerçek para, sunucu ve çevrimiçi hesap. Geliştirme sırasında Editor testleri ve mevcut .NET testleri devam eder.

Bu plan önceki görüşmedeki numaraları korur. Görevler geliştirme komutlarıdır; henüz uygulanmış değildir. Sınıf/dosya adları öneridir; ajan mevcut koddaki eşdeğer sınıfları kullanmalıdır.

## Kullanım

Önce aşağıdaki ortak talimatı Claude Code veya Codex'e ver. Ardından yalnızca tek görev bloğunu gönder. Her görev bitince diff ve test raporlarını incele; gerekiyorsa Unity Editor'de manuel testi yap. Sonra bir sonraki göreve geç. Görevler arasında temiz commit oluşturmayı tercih et; commit/push yalnızca açık yetkin dahilinde olsun.

### Ortak çalışma talimatı — her oturumda kullan

```text
CubeHaul3D Unity 6.3 LTS / URP projesinde çalışıyorsun. Repo: https://github.com/yunusemreerinc/CubeHaul3D. Mevcut TypeScript oyunu https://github.com/yunusemreerinc/cube-hunt yalnızca davranış referansıdır. Kaynak doğruluğu klasik mod için mevcut golden fixture'lardır.

Önce README, docs/PORTING_PLAN.md, docs/PARITY.md ve görevle ilgili belgeleri, mevcut asmdef bağımlılıklarını ve testleri incele. Dosya/sınıf isimlerini tahmin ederek ikinci bir sistem kurma. İlgili mevcut kodu genişlet.

Mimari kurallar:
- Assets/_CubeHaul/Domain: UnityEngine bağımsız oyun kuralları; Board, GameEngine, GameState.
- Assets/_CubeHaul/Levels/Scripts: JSON, LevelDefinition, doğrulama, generator, solver, bake ve içerik araçları.
- Assets/_CubeHaul/Gameplay: saf C# oturum, yol, simülasyon, ilerleme, ayarlar ve yeni sistemlerin kuralları.
- Assets/_CubeHaul/Presentation ve UI: Unity görünümü, input, animasyon, ses ve kullanıcı arayüzü. Görsel animasyon oyun kuralı üretmesin; kuralların olaylarını göstersin.
- Editor: bölüm/sahne/asset üretme araçları; runtime assembly'leri Editor'e bağımlı olmasın.
- Tests/EditMode, Tests/PlayMode ve Tools/dotnet: uygun katmanlarda otomatik testler.

Değişiklik kuralları:
1. Mevcut 44 klasik bölüm, published-levels.json kilidi, levelId'ler, kayıtlar ve klasik mod golden/parity fixture'ları korunacak. Başarısız testleri geçirir hale getirmek için beklentileri körlemesine değiştirme. Yeni kural ancak açıkça etkinleştirilen yeni bölüm/mode ile çalışsın.
2. Klasik modun claim -> dispatch -> collect akışı, slot ve kamyon kapasite hesabı, hedef seçimi, seed deterministikliği ve 1x/2x/3x sabit adımlı simülasyonu bozulmasın.
3. Yeni veri alanları gerektiğinde sürümlü, varsayılanı geriye uyumlu format kullan. JSON schema, C# ve varsa TS doğrulama araçları, okuyucu/yazıcı, CLI ve fixture'ları uyumlu güncelle. TS referans oyununun kendisini değiştirme; yeni mekanikleri TS golden'larına zorla katma.
4. Unity sahne/prefab GUID ve .meta dosyalarını koru. Sahne değişikliklerini mevcut Editor builder ile mümkün olduğunca tekrar üretilebilir yap. Ücretli asset veya lisansı belirsiz içerik kullanma.
5. Eski telefona uygun sade grafikler, pooling, düşük allocation, Safe Area, 30/60 FPS hedefi ve mevcut reduced-motion/renk sembolü ayarları korunacak. Ölçmeden performans sonucu iddia etme.
6. Kayıt ve ödül işlemleri tekrar çağrıldığında çifte kazanım oluşturmasın. Başarısız, iptal edilen veya reddedilen eylem kaynak tüketmesin. Kalıcı ilerleme ile geçici oyun oturumu ayrı kalsın.
7. Her görev için önce kısa plan, sonra kod, test ve dokümantasyon. Kapsam dışında refactoring, force-push, silme, gerçek para, reklam veya mağaza işlemi yapma. Mevcut yerel değişiklikleri ezme.
8. Çalıştırılabilen testleri gerçekten koş. Unity mevcut değilse PlayMode sonuçlarını 'çalıştırılmadı' olarak raporla; .NET testlerinden Unity sahne başarısı sonucu çıkarma. Test komutları için mevcut csproj/README'yi kontrol et.
9. Her görev sonunda: değişen dosyalar, davranış değişiklikleri, test komutları ve gerçek sonuçlar, Unity Editor'de yapılacak manuel adımlar, bilinen riskler ve kabul kriterleri tablosu. Sonraki görevi kendiliğinden başlatma.
```

Önerilen ortak doğrulama (repo güncel komutlarını esas al):

```bash
dotnet test Tools/dotnet/CubeHaul.Tests/CubeHaul.Tests.csproj
```

Unity Test Runner: EditMode ve PlayMode. TS formatı/golden dışa aktarımı etkileniyorsa ilgili `Tools/level-format` ve `Tools/ts-reference` testleri de koşulur. Test aracının yokluğunu açıkça belirt.

## Aşama F — Oynanış ve oyuncu deneyimi

### Görev 29 — Kayıt güvenliği, hata enjeksiyonu ve regresyon

```text
Yalnızca Görev 29'u uygula. ProgressStorage.cs, ProgressStore.cs, SettingsStore.cs ve codec/testleri incele. Mevcut File.Copy tabanlı yazma sırası bozuk ana dosyanın geçerli yedeği ezmesine ve kesintide kısmi dosyaya yol açabiliyor.
- İlerleme ve ayarlar için ortak güvenli kayıt işlemi tasarla: aynı dizinde geçici dosya, doğrulama, dayanıklı flush imkânı, platform destekliyse atomik replace/rename; desteklenmeyen durumda belgelenmiş güvenli alternatif.
- Yeni kayıt güvenle kurulmadan son geçerli yedeği bozma. Bozuk ana kaydı yedeğe dönüştürme. Yedekten kurtarma, tmp kurtarma politikası, disk doluluğu, izin hatası, geçersiz/yeni şema ve üst üste yazma davranışını tanımla. Tek yazıcı/seri işlem kullan. Yeni dosyayı doğrula; geçerli kayıt yoksa kontrollü varsayılanlara dön.
- Dosya işlemlerini test edilebilir soyutlama ile her yazma aşamasına hata enjekte et. Eski schemaVersion 1 kayıtlarını değiştirmeden okuyabil. Kullanılamayan verileri gerektiğinde kenara al; açık metin kayda gizli veri ekleme.
- docs/SAVE_RELIABILITY.md ve kısa README kullanım/test bölümü oluştur.
Kabul: Her simüle kesinti noktasından sonra en az son geçerli kayıt geri yüklenebilir (daha önce geçerli kayıt varsa); ana dosya bozuk + geçerli yedek senaryosu güvenlidir; progress/settings regresyonları geçer. Gerçek güç kesintisi dayanıklılığını test edilmediyse garanti etme.
```

### Görev 30 — Ana menü, ekran yönlendirme ve navigasyon

```text
Yalnızca Görev 30'u uygula. GameFlow, GameSessionDriver, GameSceneComposer, ThemeMenuView, SessionControls ve SettingsView sınıflarını incele. Tek bir ekran akışı oluştur: Home -> Themes -> Levels -> Gameplay -> Result; Settings ve ileride Garage/Gallery için genişletilebilir rota tanımla.
- Home ekranında Play/Continue, Themes, Settings ve ilerleme özeti olsun. Continue geçerli son açık bölüme gitsin. Henüz uygulanmamış özellikleri işlevsiz düğme olarak gösterme.
- Geri tuşu/ESC, modal önceliği, pause, retry ve ana menüye dönüşü tutarlı yönet. Oyun terk edilirken onay gerekiyorsa yalnızca aktif oynanışta göster. Birden fazla tıkla çift sahne/oturum açılmasın; modal açıkken arka plan input'u engellensin.
- Mevcut tema açılma ve level kilitlerini koru. Ekran geçişlerini reduced-motion ve Safe Area ile uyumlu yap.
- PlayMode: temiz başlangıç, devam, tema seçimi, geri dönüş, modal, hızlı çift dokunma, kilitli bölüm ve ayar aç/kapat.
Kabul: Home'dan oynanışa ve geri dönmeye kadar tüm yollar çalışır; aynı anda tek aktif oturum vardır; kayıtlı ilerleme ve 44 bölüm davranışı değişmez.
```

### Görev 31 — Etkileşimli öğretici bölüm

```text
Yalnızca Görev 31'u uygula. Mevcut 44 bölümün içeriğine dokunmadan ayrı tutorial verisi/oturumu ve TutorialController oluştur. Tutorial klasik mod kurallarını kullanmalı; kullanıcıya yanlış davranış öğretmemeli.
- 3-5 kısa adım: aynı renk kasa seçme, kamyonun küpe ulaşması, küp alındığında yeni erişim, slot blokajı ve doğru seçim. İlk adımlar küçük ve çözülebilir bir tahtada olsun.
- Sadece geçerli hedefe vurgu, yönlendirme oku ve kısa metin kullan. Zorunlu adımlarda input filtrele; beklenen olay (tap/collect) gelmeden adım ilerlemesin. Oyuncu gerektiğinde skip/replay yapabilsin. Yardım metnini daha sonra lokalize edilebilir anahtarlarla tanımla.
- TutorialCompleted sürümlü kayıtta saklansın. Tutorial normal bölüm tamamlama veya ekonomi ödülü oluşturmasın. Başarısız kayıt veya uygulama kapanması durumunda tutarlı yeniden başlangıç sağla.
- EditMode adım geçişi; PlayMode ilk açılış, yanlış dokunma, skip/replay ve normal oyuna geçiş testleri.
Kabul: İlk kullanıcı bağımsız olarak öğreticiyi bitirip normal oyuna geçer; tekrar açılışta zorunlu gösterilmez; klasik bölüm hash'leri değişmez.
```

### Görev 32 — İpucu sistemi (Hint)

```text
Yalnızca Görev 32'yi uygula. Solvers.cs, CarefulPlayer, GameEngine, GameSession ve HudModel'i incele. O anki gerçek oturum durumundan HintService tasarla; orijinal başlangıç level'ını çözüp eski bir hamleyi önermemeli.
- Yalnızca şu an dokunulabilir ön kasaları, boş slotu, erişilebilir renkleri, yoldaki kamyonları ve ileride açılabilecek hücreleri değerlendir. Önce güvenli heuristik, gerekiyorsa süre/arama sınırına sahip kopya-state simülasyonu kullan.
- Sonuç: önerilen kolon/kasa, gerekçe, güven durumu veya 'bekle / uygun hamle yok'. Kesin kazanma ispatı yoksa garanti verme. Arama ana thread'i bloke etmesin; oturum değişirse eski sonuç atılsın.
- UI önerilen kasayı vurgulasın; otomatik tap yapmasın. Ekonomi gelene kadar ücretsiz test/debug politikası veya sınırlı kullanım sağlayan ortak booster portu kullan; ücretli sistemi erkenden kurma.
- Test: boş slot yok, hiç erişilebilir renk yok, pending pickup, çoklu doğru seçenek, stuck/won, ipucu sırasında oturum değişimi. İpucu gerçek state/RNG'yi değiştirmemeli.
Kabul: Gösterilen her kasa geçerli bir dokunma hedefidir; ipucu oyun kurallarını, kamyon sırasını ve kaydı değiştirmez. Çözüm bulunamazsa güvenli geri bildirim verir.
```

### Görev 33 — Son hamleyi geri alma (Undo)

```text
Yalnızca Görev 33'ü uygula. GameSession, FixedStepClock, DispatchScheduler, TruckFleet, GameEngine ve UI olaylarını incele. Undo'yu görsellerden bağımsız, kontrollü bir oturum checkpoint'i olarak uygula.
- İlk sürüm: son başarılı kasa seçiminden hemen önceki mantıksal durumun snapshot'ı. Board hücreleri/claimed/pending, crate count, slot/kolon, rota ve hareket fazları, zamanlayıcı, animasyon mantıksal olayları, hız, RNG ve ilgili session flag'leri kopyala. Gerekirse açık bir snapshot API ekle; sahnedeki GameObject'leri serialize etme.
- Restore sonrası görsel havuzları temizle ve state'ten yeniden oluştur. Eski async callback, ses, pickup ve win olayları yeni oturuma sızmasın. Aktif kamyon varken snapshot/restore güvenle desteklenemiyorsa ilk sürümü belgelenmiş güvenli zaman aralıklarıyla sınırla; sahte restore yapma.
- Undo yalnızca oyun devam ederken ve checkpoint varken çalışsın. Tamamlanma/ödül kalıcı commit'inden sonra geri alma yok. Booster maliyetini gelecekte ekonomi ile ayrı ve tekil işlem olarak yönetebilmek için API tanımla; undo kendi maliyetini geri getirmesin, sınırsız kaynak çoğaltmasın.
- Test: tap sonrası, pending collect, 3x hız, çok hızlı iki tap, restart, terminal durum, snapshot bağımsızlığı; snapshot -> restore -> aynı input replay deterministik olmalı.
Kabul: Geri alınan hamle sonrası tahta, slotlar, kamyonlar ve kapasite tutarlı; çift collect veya kayıp küp yok; undo yapılamıyorsa UI nedenini gösterir.
```

### Görev 34 — Joker kamyon (Wild Truck)

```text
Yalnızca Görev 34'ü uygula. Wild Truck'ı yeni bir opsiyonel booster olarak tasarla; varsayılan klasik bölümlerde kapalı olsun. Görev 32/33'teki booster eylem sözleşmesini genişlet.
- Oyuncu erişilebilir herhangi bir renkte claim edilmemiş küpü seçebilir. Joker bir küp taşır. Aynı renkteki mevcut gönderilmemiş kamyon kapasitesinden tam bir adet düşür (uygun kasa seçimi için deterministik kural tanımla; bekleyen slot veya tray dahil). Kapasite yoksa reddet. Sıfıra düşen kasanın kaldırılması ve slot açılması açıkça yönetilsin. Bu muhasebe ve hedef claim'i tek mantıksal işlem olsun.
- Kamyon mevcut erişim kurallarını/yolları kullanır; kapalı duvardan geçmez. Normal pending/collect akışına katılır; görsel olarak belirgin wildcard işareti olsun.
- Yetersiz kaynak, erişilemeyen küp, claim edilmiş küp, kapalı booster, stuck/won ve iptal senaryolarını yönet. Terminal durumdan kurtarma desteklenecekse açık kuralla ve yeni mode'da yapılmalı; mevcut stuck ekranı varsayılan davranışı değişmesin.
- Her renk için kalan gönderilmemiş kapasite = claim edilmemiş kalan küp sayısı invariantını test et; normal ve joker dispatch/collect için toplam muhasebeyi doğrula.
Kabul: Joker bir gerçek taşıma yerine geçer, fazladan küp/kapasite yaratmaz. Eski seviyeler ve golden testleri değişmez. Ekonomi entegrasyonu Görev 37'de.
```

### Görev 35 — Kamyon sıralamasını karıştırma (Shuffle)

```text
Yalnızca Görev 35'i uygula. Önce Shuffle için hangi alanın değiştirileceğini tasarla: ilk sürüm yalnızca tray'deki gönderilmemiş kasaları deterministik olarak yeniden kolonlara dağıtır; slotlar, aktif kamyonlar ve board aynen kalır.
- Aynı crate ID, renk, count, toplam kapasite ve kolon sayısını koru. Oturum seed'i + ayrı shuffle counter ile tekrarlanabilir Fisher-Yates kullan. Geçersiz/boş/değişmeyen sonuçta tüketim yapma.
- Aday dizilimi mevcut state'ten sınırlı arama/heuristik ile değerlendir; hemen geçerli hamle üretebilen ve mümkünse çözüm yolu bulunan sonucu tercih et. Garantili çözülebilirlik doğrulanmadıysa bunu belirt; uygun aday yoksa hamleyi reddet.
- Slotlar dolu ve hiçbir kamyon ilerleyemiyorsa shuffle'ın tek başına kurtarmayacağını UI'da açıkla. Undo/checkpoint ile etkileşimi tanımla; sonucu önizlemek RNG'yi ilerletmesin.
- Test: 0/1 kasa, tümü aynı renk, farklı seed, aynılık, pending pickup, stuck, 44 klasik bölümde disabled, iptal.
Kabul: Shuffle taşınacak toplam küpleri değiştirmez; hiçbir çalışan kamyonun rotasını bozmaz; aynı state+seed aynı sonuçtur.
```

### Görev 36 — Yıldızlar ve bölüm performansı

```text
Yalnızca Görev 36'yı uygula. LevelCatalog, PlayerProgress, GameFlow ve sonuç panelini genişlet. Oyun performansı için ayrı LevelResult modeli oluştur: kazanma, kullanılan booster sayısı, retry/undo/shuffle sayısı ve isteğe bağlı süre (bilgi amaçlı).
- İlk yıldız politikası: kazanma 1 yıldız; 2 yıldız için belirlenen yardım sınırı; 3 yıldız için boostersız kazanma ve açıkça tanımlı ek koşul gerekiyorsa bölüm bazlı veri. Varsayılan yardım koşullarını testlerle sabitle. Her kasaya zaten bir kez dokunulması gibi değişmeyen bir ölçütü başarı ölçütü yapma. Hız ayarı veya reduced-motion oyuncuyu cezalandırmasın.
- BestStars levelId ile saklansın, daha düşük skor eski rekoru düşürmesin. Eski completedLevelIds verisini kayıpsız migrate et; geçmişte ölçülmemiş performansa 3 yıldız atama, biliniyorsa 1 yıldız veya açık legacy durum kullan.
- Result ekranı ve level kartında kazanılan/best yıldız göster. Ödül Grant API için benzersiz sonuç kimliği üret; henüz coin verme.
- Test: eski kayıt, ilk kazanma, aynı bölümü tekrar kazanma, düşük/üst skor, retry, undo, 1x/3x, yarıda bırakma ve tutorial.
Kabul: Yıldız hesabı deterministik ve şeffaf; eski ilerleme korunur; bölüm kilit davranışı değişmez.
```

### Görev 37 — Oyun içi ekonomi ve ödül sistemi

```text
Yalnızca Görev 37'yi uygula. Tamamen offline, sanal coin temelli ekonomi kur. Reklam, ödeme, IAP, mağaza SDK'sı veya gerçek para ekleme.
- Wallet, transaction/grant modeli ve benzersiz işlem ID'leri oluştur. İlk bölüm bitirme, ilk yıldız artışı veya açıkça tanımlı başarı ödülleri veri odaklı olsun. Tekrar oynanışın sınırsız coin üretmesini varsayılan olarak engelle. Negatif bakiye ve integer overflow'u reddet.
- Hint, Undo, Wild Truck, Shuffle ve mevcut +1 Slot için fiyat/kullanım politikası tanımla. Görev 32–35 ile mevcut ücretsiz klasik +1 Slot sözleşmesini bozmadan feature flag kullan; klasik parity oturumlarında ekonomi devre dışı. Oyuncunun eylemi gerçekleşmeden ücret alma; başarısız/iptal edilen işlemde tahsilat yok.
- Eylem ile tahsilat/ödülün yeniden denemede çift uygulanmasını önleyen transaction/commit sınırı ve crash recovery politikası oluştur. Gerekiyorsa ilgili kalıcı kayıtları tek sürümlü snapshot altında tut veya idempotent journal kullan. Ekonomi ve progress birbirinden kopup ödül kaybetmesin.
- EconomyConfig ile test/denge değerlerini yönet; UI bakiye, maliyet ve neden kullanılamadığını göstersin. Negatif maliyet veya bilinmeyen ürün ID'sini kabul etme.
- Test: çift ödül callback, aynı level tekrar, coin yetersizliği, iptal, başarısız kaydetme, restart, undo sonrası maliyet ve legacy migration.
Kabul: Bakiye negatif olmaz, ödül iki kez kazanılmaz, başarısız booster kaynak tüketmez; eski kayıtlar ve klasik oyun korunur. Coin değerleri taslak denge değerleri olarak belgelenir.
```

**Kontrol kapısı F:** Klasik 44 bölüm regresyonu, kayıt geri dönüşü, tutorial, booster ve ekonomi testleri. Birden fazla oturum/ödül veya kapasite tutarsızlığı yok. Unity PlayMode koşulamadıysa kapı doğrulanmış sayılmaz.

## Aşama G — Görsel kalite ve kişiselleştirme

### Görev 38 — Kamyon koleksiyonu ve skin veri modeli

```text
Yalnızca Görev 38'i uygula. TruckPrefabBuilder, TruckModelBuilder, TruckVisual, TruckPool, ThemeVisualApplier ve mevcut Truck.prefab'ı incele. Veri odaklı TruckSkinDefinition/SkinCatalog tasarla; 4-6 farklı özgün düşük poligon kamyon varyantı oluştur (ör. klasik pickup, mini, retro, off-road, elektrikli, kargo van).
- Renk değiştirilebilir kabin/kasa, standart pivot, dönüş yönü, kasa yükleme ankrajı ve gölge uyumluluğunu koru. Skin görsel niteliktir; kapasite, hız, rota ve hitbox avantajı vermesin. Aynı animasyon tüm modellerde çalışmalı.
- Varsayılan skin ücretsiz ve her durumda erişilebilir. Diğer skinler coin/başarı/ilerleme koşuluyla açılabilir; kalıcı skinId ile sahiplik ve seçim saklansın. Henüz Garage UI yapma; Görev 41'e API sağla.
- Asset oluşturmayı tekrar üretilebilir Editor aracıyla gerçekleştir. Materyal paylaşımı, instancing uyumu ve pooling değerlendirmesi yap; asset lisanslarını belgele.
Kabul: Her skin aynı bölümde aynı simülasyon izini verir; yüklenen küp kasanın doğru noktasına oturur; eksik skin ID'si varsayılana döner; unlock/equip testleri geçer.
```

### Görev 39 — Temaya özel 3D ortamlar

```text
Yalnızca Görev 39'u uygula. ThemeSet, ThemeVisualApplier, TableView, RoadView, kamera ve kalite profillerini incele. Beş tema için stilize fakat okunaklı çevre tasarla: Animals (doğal yaşam), Nature (bahçe), Cars (minyatür şehir/garaj), Letters (oyuncak/çalışma masası), Numbers (renkli atölye).
- Ortamları tema verisi/prefab ile değiştirilebilir yap. Dekorasyon tahtanın, rampanın, yolun, slotların ve dokunma alanının dışında kalsın. Yol/board koordinatları ve erişim mantığı etkilenmesin.
- Ortak renk paleti ve ışık dili oluştur. Low profilde gereksiz props, gölge ve partikülleri azalt. Benzer küp renklerinin ayrımını, renk sembollerini ve Safe Area'yı koru.
- Tema geçişinde eski sahne objelerini ve materyal kaynaklarını temizle; sürekli yüklemede bellek büyümesini incele. Gerekirse mevcut sahne builder'ı genişlet.
- PlayMode: 5 tema, Low/Medium/High, farklı ekran oranları, art arda tema değişimi ve klasik rota eşitliği.
Kabul: Her tema görsel olarak ayırt edilebilir; dekor oyun alanını kapatmaz; aynı level/input ile simülasyon değişmez.
```

### Görev 40 — Animasyon, efekt ve oyun hissi

```text
Yalnızca Görev 40'ı uygula. CubeLoad, TruckMotion, TruckVisual, TruckFleetView, ParticleFx ve GameFeedback'i incele. Mevcut animasyonların üzerine tutarlı mikro animasyonlar ekle: teker dönüşü, hafif süspansiyon/ivme, kasa yükleme squash/settle, toz, son küp vurgusu ve kazanma kutlaması.
- Animasyon zamanını mantıksal session/olaylardan türet; collect anını, target seçimini, kamyon hızını veya kazanma zamanını görsel efekt belirlemesin. 1x/2x/3x ve pause/resume uyumlu olsun.
- Pooling ve partikül üst sınırı kullan. Aynı event birden çok görsel üretmesin; restart/undo/tema değişiminde eski efektler iptal edilsin. Reduced Motion ve Effects Off tüm yeni efektleri kapsasın; renk sembolleri ve okunabilirlik korunsun.
- Unity Editor'de sabit seed'li örnek sahne/karşılaştırma capture adımlarını belgele; kaynakta gerçek cihaz ölçümü yoksa FPS iddiası yapma.
Kabul: Görsel iyileştirmeler açık/kapalı iken simülasyon aynı; efektler havuzlanır ve restart sonrası kalmaz; düşük ayarda temel oynanış geri bildirimi korunur.
```

### Görev 41 — Kamyon garajı ve kişiselleştirme ekranı

```text
Yalnızca Görev 41'i uygula. Görev 38 skin kataloğu, Görev 37 ekonomi ve Görev 30 navigasyonunu kullan. Home'dan erişilen Garage ekranı oluştur.
- Kamyon kartları, kilit durumu, açılma koşulu, coin fiyatı, seçili araç işareti ve 3D preview ekle. Preview kendi kamera/katmanında olsun, oyun oturumu veya gerçek kaynak kullanmasın.
- Unlock ve Equip ayrı işlemler; yalnızca sahip olunan skin seçilsin. Satın alma açık onayla ve sanal coin ile gerçekleşsin. Çift dokunuşta ikinci tahsilat yapılmasın; başarısız kayıt sonrası tutarlı davran.
- Seçili skinId'yi persist et. Tema değişiminde oyuncu seçiminin önceliğini belirle; geçersiz ID veya kaldırılmış asset için varsayılan skin. Gameplay pool'u güvenli oturum sınırında yeni modeli kullansın.
- PlayMode: ilk kullanım, yetersiz coin, başarılı unlock, çift tık, equip, yeniden açılış, Home geri dönüşü; görünümün oyun kurallarını değiştirmediğini test et.
Kabul: Oyuncu bir skin açıp seçer, tekrar açınca aynı skin gelir; varsayılan model her zaman kullanılabilir; hiçbir ödeme SDK'sı yok.
```

**Kontrol kapısı G:** Her tema/skin için mevcut 3D sahne ve yükleme ankrajı doğrulanır. Low ve reduced-motion davranışı korunur. Görsel kalite manuel olarak incelenmeden kabul verilmez.

## Aşama H — Özgün oyun mekanikleri

### Görev 42 — Gizemli küpler ve opsiyonel mekanik altyapısı

```text
Yalnızca Görev 42'yi uygula. Önce yeni mekanikler için küçük bir LevelRules/MechanicDefinition yapısı tasarla; klasik v1 JSON dosyalarını değiştirme. Yeni davranışlar açık feature flag ve gerektiğinde yeni şema sürümü ile tanımlansın. Reader/Writer/Validator, şema ve ortak araçları güncelle; klasik dosya hash'leri korunmalı. Görev 59'da genişletilecek editör için şimdilik test fixture/temel authoring desteği yeterli.
- Mystery cube'un gerçek renk ID'si level verisinde sabit, görünümü gizli. İlk açığa çıkma veya tanımlı komşu collect koşulunda rengi göster. Gizli küp dolu hücre olarak erişimi bloke eder. Açığa çıkmadan dispatch hedefi olmasın. Kendiliğinden açılma kuralı çıkmaz üretmesin; validator/solver bunu değerlendirsin.
- Renk/kapasite muhasebesi gerçek renge göre korunur. Açılma event'i gameplay'de; UI soru işareti ve kısa reveal animasyonu gösterir. Hint/solver oyuncunun henüz görmediği rengi açıklamamalı; editör çözüm doğrulaması ile oyuncu ipucunu ayır.
- Mekanik özellikli level için küçük örnek ve dedicated test oluştur; published-levels.json'a yeni içeriği ancak onaylı içerik planıyla ekle.
Kabul: Mystery küp normal blokajı korur ve belirlenen koşulda bir kez açılır; gizli renk sızmaz; klasik golden testleri değişmez; yeni örnek çözülebilir.
```

### Görev 43 — Buzlu küpler

```text
Yalnızca Görev 43'ü uygula. Görev 42 mekanik altyapısına IceCube/iceLayers ekle. Buzlu küpün 1–3 dayanıklılık katmanı olsun. Ortogonal komşusunun başarıyla collect edilmesi başına bir katman eksilsin; diagonal veya yalnızca claim olayında eksilmesin.
- Buz tamamen çözülene kadar küp dolu ve hedeflenemez. Buz kırılması ek renk kapasitesi yaratmasın; gerçek küp sonra normal kamyonla toplanır. Bir collect bir buzlu komşuya en fazla bir etki etsin. Buz animasyon süresi kuralları değiştirmesin.
- Geçersiz katman değerlerini ve imkânsız başlangıç konfigürasyonlarını validator ile raporla. Solver yeni kuralı bilmiyorsa 'desteklenmiyor/doğrulanamadı' desin; sahte solvable sonucu vermesin. Undo/restart snapshot'ına katman durumu ekle.
- Test: komşu/diagonal, claimed/pending, aynı olay tekrarı, çoklu buz, restore, 3x hız ve klasik disabled.
Kabul: Buz katmanları deterministik çözülür, kapasite korunur; en az bir doğrulanmış örnek bölüm tamamlanır.
```

### Görev 44 — Anahtar ve kilitli bölgeler

```text
Yalnızca Görev 44'ü uygula. LevelRules içine anahtar ID'si ve ona bağlı kilit/gate verisi ekle. İlk sürümde anahtar, belirli renkli normal bir küpün collect edilmesiyle kazanılır; eşleşen gate/locked cell açılır.
- Kilitli hücreler başlangıçta yol/erişim engeli oluşturur; kilitli renkli küpler için kapasite önceden tepside tutulur. Gate ayrı engelse renk kapasitesine dahil olmaz. Anahtar yalnızca başarılı collect sonrası bir kez işlenir.
- Bir anahtar birden fazla gate açabilir. Açılma sonrası reachability ve rota planı mevcut Board/RoadPathPlanner sözleşmesiyle güncellenir; yolda giden kamyon rotası geçersiz hale gelmemeli.
- Validator: eksik/çift key ID, referans hatası, kendisinin arkasında kalan anahtar ve erişim döngüsü; en azından kesin tespit edilebilen çıkmazlar reddedilsin. Solver ve hint yeni durumları dikkate alsın.
- Test: anahtar claim edilince açılmaz, collect edilince açılır, aynı callback tekrarında değişmez, undo, restart, kilitli girişten rota yok.
Kabul: Kilit sadece doğru olayla açılır, erişim ve kapasite tutarlı; örnek bölüm boostersız çözülebilir; klasik seviyeler etkilenmez.
```

### Görev 45 — Çok renkli kamyonlar

```text
Yalnızca Görev 45'i uygula. Mevcut Crate color/count modeline yeni mod için açık renk-kota tanımı olan MultiColorCrate ekle (ör. 3 kırmızı + 2 mavi). Görsel olarak renkleri ve kalan kotaları göster.
- Her dispatch normal erişilebilir renkten bir küp seçer ve yalnız o rengin kotasını düşürür. Hedef renk/hücre seçimi deterministik olsun; oyuncu renk seçebiliyorsa geçerli seçenekler ve tie-break tanımlansın. Wild Truck ile çakışmayı açıkça çöz.
- Tüm kotalar bittiğinde slot boşalır. Crate ID'leri, renk bazlı gönderilmemiş kapasite, pending ve board remaining invariantları korunur. Klasik crate'ler aynı API üzerinden eski davranışı sürdürür.
- Validator, generator/solver (destek kapsamı açık), HUD, Undo, snapshot ve test fixture'larını güncelle. Mevcut level şemasındaki tek renkli veriyi değiştirme.
- Test: bir renk bitti diğerine geçiş, erişilemeyen renk, iki slot, aynı hedefin iki kez claim edilmemesi, tüm kotalar bitince slot boşalması, joker/undo ve restore.
Kabul: Bir çok renkli kasa tam tanımlı toplam kadar küp taşır; yanlış renk tüketilmez; örnek bölüm deterministik ve çözülebilir.
```

### Görev 46 — Çok katmanlı bölümler

```text
Yalnızca Görev 46'yı uygula. Bu büyük kural değişikliği için önce veri ve erişim modeli tasarla. İlk sürümü iki katmanlı, aynı 2D grid üzerinde z-index ile üst küp alt küpü örten yapıyla sınırla. Tam 3D serbest voxel/physics çözümüne geçme.
- Hücre kimliği (x,y,layer) benzersiz olsun. Üst küp varken alt küp hedeflenemez; üst küp collect edilince alttaki küp mevcut yatay erişim koşulu da sağlanıyorsa erişilebilir olur. Kamyonlar yalnız mevcut sürülebilir zeminden gider; aynı kolon boş görünse bile alt küp yolu işgal ediyorsa geçilemez. Kesin yol/erişim sözleşmesini dokümante et.
- 3D view üst-alt derinliği okunaklı göstersin; kamera ve yükleme ankrajları doğru layer'a bağlansın. Renk kapasitesi tüm katmanları sayar. Board API ve klasik tek katman performansı korunmalı; gerekirse ayrı mekanik stratejisi kullan.
- Validator, solver, golden dışı testler, snapshot/undo, HUD remaining ve katman destekli preview ekle. Küçük 2 katmanlı örneklerle başlayıp karmaşık kombinasyonları ertele.
Kabul: Üst küp kalkmadan alt küp claim edilemez; katmanlar, pending ve toplam kapasite tutarlı; klasik 2D testler aynen geçer; örnek gerçek oturumda bitirilebilir.
```

### Görev 47 — Dinamik yollar ve yeni erişim noktaları

```text
Yalnızca Görev 47'yi uygula. RoadGeometry, RoadLayout, RoadPathPlanner, Board open edges ve TruckMotion'u incele. Yeni bölüm kuralı ile belirli collect/anahtar koşulu sonrası yeni kenar veya tanımlı yol bağlantısı açılabilsin. İlk sürümde yalnız açılan (kapanmayan) bağlantılar kullan.
- Board erişilebilirliği ile kamyonun gerçekten sürülebilir rotası eşleşsin. Açılma olayı atomik ve deterministik olsun. Mevcut kamyonlar planlanan güvenli rotasını tamamlasın; yeni kamyonlar güncel ağ sürümünden rota seçsin.
- Yol sürümü/önbellek invalidation, gizmo debug ve görsel geçiş ekle. Rastgele yol üretimi veya fizik tabanlı trafik ekleme. Birden çok açılma koşulu ve eksik referansı validator ile kontrol et.
- Solver, hint ve undo/snapshot güncel yol durumunu dikkate alsın. Test: yol açılmadan rota yok, claim yeterli değil, collect sonrası yeni giriş, iki açılma, mevcut kamyon etkilenmez, klasik edge golden'ları.
Kabul: Yeni erişim noktası yalnız tanımlı koşulda açılır; hiçbir kamyon duvardan/dolu hücreden geçmez; örnek level çözülebilir.
```

### Görev 48 — Büyük kapasiteli kamyonlar

```text
Yalnızca Görev 48'i uygula. Mevcut 'kasa count = tek küp taşıyan kamyon adedi' sözleşmesini koru; yeni mekanik için açık cargoCapacity (ör. 2) tanımla. Kapasite ile araç sayısını karıştırma.
- Büyük kamyon bir rota turunda aynı renkten birden fazla küp taşıyabilir. İlk sürümde önce bir hedef claim, collect sonrası bir sonraki erişilebilir hedefi claim ve mevcut konumdan güvenli rota planla; yeni erişim açılmadan gizli küpü önceden claim etme. Uygun başka küp yoksa kısmi yükle dön.
- Her claim için tam bir birim gönderilmemiş kota düşer; pending/collect sayacı küp bazlıdır, araç bazlı değil. Slot erken boşalsa bile aktif kamyon ve rezerve edilmiş yük bilgisi kaybolmasın. Won sonucu son collect ve gerekli kamyon dönüşüyle uyumlu olsun.
- Yeni araç modeli/görsel cargo ankrajı, kapasite göstergesi, yol ve load animasyonu ekle. Undo/booster/solver desteğini test et; henüz desteklenmeyen mekanik birleşimlerini validator'da açıkça engelle.
- Test: kapasite 1 klasik eşitlik, 2 tam/tek yük, hedef kalmaması, diğer kamyonla claim yarışı, rota çıkışı, restart/undo.
Kabul: Bir küp iki kez toplanmaz, kapasite artışı fiziksel taşıma sayısını azaltabilir ama toplam küp sayısını değiştirmez; örnek level biter.
```

### Görev 49 — Hamle bütçeli özel bölümler

```text
Yalnızca Görev 49'u uygula. Önemli: klasik level'da tüm kasalar sonunda kullanılmak zorunda olduğu için düz 'tap sayısı sınırı' tek başına anlamlı zorluk değildir. Önce bu bulguyu dokümante et ve bu görevi gerçek seçim içeren Challenge Budget olarak uygula.
- İlk sürümde temel kasa seçimleri ücretsiz, yalnızca opsiyonel planlama eylemleri (hint, undo, shuffle, joker, ek slot gibi level tarafından izin verilenler) ayrı taktik bütçeden tüketilsin. Her özel bölüm allowedActions ve budget tanımlasın. Bütçe, coin'den ayrı challenge kuralıdır; iki maliyeti UI'da açıkça göster.
- Bütçe bitince temel oynanış devam eder; yalnız ücretli taktikler kapanır. Normal stuck/won kuralları geçerli. Bütçe azaldığında uyarı ver, başarısız/iptal edilen eylem sayma. Başlangıç state'i ve restart sıfırlaması açık olsun; undo kendi taktik maliyetini geri vermesin.
- Gerçek sınırlı hamleli alternatif (kasa bölme/yeniden sıralama gibi seçilebilir eylemler) istenirse ayrı gelecek görev olarak tasarla, kendiliğinden ekleme. Challenge sonuçlarını normal yıldız/coin sistemiyle çeliştirme.
- Test: 0 bütçe, tek hak, çift tık, undo, restart, başarısız eylem, normal level disabled ve örnek challenge çözülebilirliği.
Kabul: Bütçe gerçek stratejik tercih yaratır, standart 44 level etkilenmez ve bütçe tükendiğinde oyun haksız yere bitmez.
```

### Görev 50 — Boss / özel final bölümleri

```text
Yalnızca Görev 50'yi uygula. Boss'u savaş değil, temanın özel final bulmacası olarak tasarla. BossLevelDefinition, görsel işaret, çok aşamalı hedef ve özel tamamlanma paneli ekle.
- İlk sürümde 2 aşamalı boss örneği: ilk tahta temizlenince ikinci hazır tahta açılır; her aşamanın kendi board/tray/slotları doğrulanmış olsun. Geçiş tamamlanmadan kullanıcı input'u kilitli olsun. Normal levelProgress yalnız tüm aşamalar bitince tamamlandı sayılsın; ara kazanma coin/yıldız vermesin.
- Boss için yalnız doğrulanmış mekanik birleşimlerini kullan. Mevcut theme/level ID ve yayın sırasını bozma. Boss örnekleri ayrı geliştirme kataloğunda veya sona eklenen yeni içerikte olsun; yayımlanmış eski bölümlerin hash'lerini değiştirme.
- Pause/retry/undo sınırı, aşama geçişi, uygulama kapanıp açılması politikası ve final ödül transaction'ı tanımla. Boss'u sadece çok fazla küp ekleyerek zorlaştırma; stratejik farklılık hedefle.
- Test: ilk aşama won ama bölüm bitmedi, ikinci aşama stuck/retry, iki kez final callback, restart ve kayıt, Low profil görsel geçiş.
Kabul: En az bir iki aşamalı boss uçtan uca oynanır; final yalnız bir kez ödül verir; tüm aşamalar bağımsız çözülebilirlik kontrolünden geçer.
```

**Kontrol kapısı H:** Her mekanik için bağımsız test ve küçük örnek bölüm. Desteklenmeyen mekanik kombinasyonları açıkça engellenmeli. Klasik 44 bölüm ve tüm legacy fixture'lar değişmeden kalmalı. Görev 42–50 boyunca editör ve solver için gerekli minimum desteği ilgili görevde tamamla; Görev 59'u bekleyerek doğrulama açığı yaratma.

## Aşama I — Uzun süreli oynanabilirlik ve içerik

### Görev 51 — Günlük bulmaca (Daily Puzzle)

```text
Yalnızca Görev 51'i uygula. Home navigasyonu, LevelGenerator, LevelBuilder, LevelCatalog ve ekonomi sistemini kullan. Tamamen offline bir günlük bulmaca modu oluştur.
- Gün kimliğini UTC takvim tarihinden üret (yyyy-MM-dd); yerel saatten bağımsız olsun ve UI'da yenilenme zamanını belirt. Sabit namespace + algoritma sürümü + tarih üzerinden deterministik seed oluştur; aynı sürüm/tarih aynı level'ı üretmeli. Üretim sonucu doğrulanmış bir içerik havuzu veya bake edilmiş alternatif ile desteklensin; çözüm doğrulanmazsa güvenli fallback.
- Daily ayrı mode/level ID alanında tutulmalı; klasik yayın manifestine veya tema açılmasına karışmasın. Tamamlanma ve ilk ödül bir kez kaydedilsin. Tarih değişirken açık oyun kendi gün kimliğiyle bitirilsin. Restart aynı bulmacayı açsın.
- Ağsız cihaz saatinin değiştirilebildiğini kabul et; en son işlenen tarih ve ödül defteri ile basit tekrarları önle, sunucu doğrulaması varmış gibi davranma. Bir günü kaçırmak ceza oluşturmasın.
- Test: UTC gün geçişi, saat geri/ileri, aynı seed iki kez, başarısız generation, tekrar kazanma, eski oturum, ağsız oynama ve klasik progress bağımsızlığı.
Kabul: Günlük bulmaca her gün tekrarlanabilir ve çözülebilir; aynı gün ödülü iki kez verilmez; cihaz tarihi geri alındığında kayıt bozulmaz.
```

### Görev 52 — Günlük giriş ödülleri

```text
Yalnızca Görev 52'yi uygula. Görev 37 Wallet ve Görev 51 tarih politikasını kullan. Sunucusuz, basit ve oyuncunun kaçırdığı gün yüzünden ceza almadığı günlük ödül sistemi ekle.
- RewardCalendar config ile 7 günlük döngü ve ödül miktarlarını tanımla. Her uygun UTC gününde tek claim hakkı ver; kullanıcı açık bir Collect eylemiyle alsın. Gün atlanırsa kazanılmış ödül veya ilerleme silinmesin.
- Son claim günü, döngü adımı ve benzersiz grant ID'si kalıcı kayıtta tutulmalı. Saat geri alınırsa eski günlerden ödül tekrar üretme; saat çok ileri alınırsa offline kısıtları açıkça belgele. Zorunlu bildirim ve geri sayım baskısı ekleme.
- Home'da erişilebilir ödül kartı, alındı durumu ve bir sonraki yenilenme zamanı göster. Wallet commit ile claim durumunu aynı güvenli transaction sınırında sakla.
- Test: aynı gün tekrar, yeniden açma, gün atlama, ay/yıl değişimi, saat gerilemesi, başarısız save, çift tık ve legacy kayıt.
Kabul: Geçerli günde ödül yalnız bir kez alınır, coin ile ödül defteri ayrışmaz ve çevrimdışı çalışır.
```

### Görev 53 — Başarımlar (Achievements)

```text
Yalnızca Görev 53'ü uygula. Görev 36–37'deki progress, LevelResult ve ekonomi olaylarından türeyen AchievementDefinition ve AchievementProgress modeli oluştur. İlk paket için örnekler: 1/10/25 bölüm bitirme, bir temayı bitirme, belirli sayıda küp toplama, ilk 3 yıldız ve boostersız tamamlanan bölüm.
- Başarı koşulları veri odaklı, ID'leri kalıcı ve sürümlü olsun. Geçmişten bilinen completion bilgisini migrate et; geçmişte ölçülmemiş olayları uydurma. Sayaçların kapsamını belirt (tamamlanmış run, günlük mod, tutorial hariç vb.).
- Event ID ile mükerrer işlemi önle. Undo edilmiş eylem veya restart ile başarı/coin farm edilmesini engelle; yalnız tanımlı kalıcı sonuçlar üzerinden ilerleme yaz.
- Achievements ekranı, kilitli/açık durumu, ilerleme ve tamamlanma bildirimi ekle. Ödül varsa Wallet üzerinden idempotent grant kullan. İleride yeni achievement eklenebilmesi eski kayıtları bozmasın.
- Test: eşik öncesi/sonrası, aynı event tekrar, eski kayıt, retry/undo, tema tamamlanma, yeni achievement ve ödül başarısızlığı.
Kabul: Başarım yalnız doğru koşulda bir kez açılır, ilerleme kalıcıdır, tekrarlanan event ödülü çoğaltmaz.
```

### Görev 54 — Haftalık görevler

```text
Yalnızca Görev 54'ü uygula. Daily ve Achievement altyapılarını yeniden kullan. ISO hafta başlangıcı (Pazartesi 00:00 UTC) ve weekId üzerinden 2–3 haftalık görev seçen WeeklyChallengeService oluştur.
- Örnek hedefler: 3 farklı bölüm tamamla, 2 temada oyna, 2 bölümü boostersız kazan. Seçim seed'li ve config tabanlı olsun; oyuncunun erişebildiği içerikle yapılabilir hedefler seç. Yeterli erişilebilir içerik yoksa uygun alternatif veya daha az görev göster.
- Görev ilerlemesi kalıcı ve idempotent sonuç olaylarından hesaplansın. Önceki haftayı kaçıran oyuncunun progress veya coin'i silinmesin; açık oturum hangi haftaya yazılacak açıkça tanımla. Ödül alınması ve rollover sırasında veri kaybına karşı politika belirle.
- Home/Challenges ekranında ilerleme, ödül ve bitiş zamanı; tamamlanan ama alınmamış hakların saklanması için tanımlı politika. Reklam/ödeme/sunucu yok.
- Test: yılın ilk/son haftası, ISO 53. hafta, saat değişimi, aynı haftada restart, erişilemeyen tema ve çift ödül callback.
Kabul: Haftalık görevler yeniden açılışta değişmez, uygun içerikle tamamlanabilir, ödül bir kez verilir.
```

### Görev 55 — Sonsuz oyun modu

```text
Yalnızca Görev 55'i uygula. LevelGenerator/LevelBuilder, LevelBaker, mevcut PNG/pixel art kaynakları ve solver altyapısı ile Endless Mode oluştur. İlk sürüm klasik kurallarda çalışsın; özel mekanikler ayrı doğrulama desteği sağlanana kadar havuza alınmasın.
- Sonsuz koşu için runId, seed, stage, difficulty band ve en iyi stage/score tanımla. Hazır doğrulanmış resimlerden deterministik tepsi üret; difficulty kademeli ve üst sınırları olan bir eğriyle artsın. 44 klasik bölümün kilit, sıra veya hash'leri değişmesin.
- Yeni bölüm üretimi Unity ana thread'ini bloke etmesin; cancellation ve timeout ile güvenli baked fallback. Çözüm doğrulanmadan yeni stage başlatma. Aynı run/seed/stage yeniden açıldığında aynı bölüm üretilsin.
- Koşu bitirme, retry, devam veya terk etme politikasını açıkça tanımla. Ödüller stage ID'si ile bir kez, sınırlı ve konfigüre edilebilir olsun; eski stage'i tekrarlayıp kaynak çoğaltmayı engelle. Başlangıç/sonuç ekranı, en iyi skor ve stage gösterimi ekle.
- Test: aynı seed, zorluk artışı, generation failure/timeout, restart, stage geçişi, sonuç/ödül ve uzun koşu kaynak temizliği.
Kabul: En az 20 ardışık stage otomatik üretim ve çözüm doğrulamasından geçebilir; gerçek oturumda ardışık bölümler çalışır, eski tema ilerlemesi değişmez.
```

### Görev 56 — Zorluk seviyesi seçimi

```text
Yalnızca Görev 56'yı uygula. LevelBuilder, difficultyMetadata, LevelCatalog ve Endless/Daily/Challenge modlarını incele. Easy/Normal/Hard/Expert gibi zorluk bantlarını veri odaklı tanımla.
- Mevcut 44 sabit level'ın tray, slot, edges veya yayın hash'ini zorluk seçimiyle runtime'da değiştirme. Klasik katalogda zorluk bir etiket/filtre olsun; değişken zorluk seçimi yalnız özel, tekrar üretilebilir modlarda uygulanabilsin.
- Seed, grid boyutu, renk sayısı, erişim kenarları, shuffle, slot ve mekaniklerin etki aralıklarını config ile tanımla. Random-player win rate yalnız yaklaşık zorluk göstergesidir; solver başarı, insan testleri ve mekanik karmaşıklığıyla birlikte değerlendir. Her band için çözülebilir adaylar kullan.
- UI kısa açıklama, kilit durumu (varsa), seçilen band ve erişilebilirlik ayarlarıyla bağımsızlık sağlasın. Zorluk değişimi aktif oyun state'ini değiştirmesin.
- Test: band sınırları, geçersiz değer, seed deterministikliği, klasik level hash eşitliği, başarısız aday fallback ve persistence.
Kabul: Üretilen zorluk bantları belgelenmiş ölçütleri karşılar; en az birkaç örnek her bantta doğrulanır; klasik seviyeler değişmez.
```

### Görev 57 — Tamamlanan resimlerin koleksiyon galerisi

```text
Yalnızca Görev 57'yi uygula. LevelLibrary, LevelPreview, PlayerProgress, ThemeSet ve yeni yıldız verilerini kullan. Home üzerinden erişilen Gallery ekranı oluştur.
- Her tema için tamamlanan/resim kilidi sayısı, grid kartları ve kazanılan yıldızları göster. Resim preview'larını bölümün sabit picture/palette verisinden oluştur veya mevcut preview cache'ini kullan. Kilitli resimleri silüet/placeholder olarak göster.
- Açık kartta büyütülmüş resim, bölüm adı, tema, bestStars ve Replay düğmesi. Replay mevcut level unlock kurallarını ve ödül tekrar politikasını korusun. Gallery oynanışın kendi state'ini değiştirmesin.
- Çok sayıda resim için lazy loading, boyut sınırlı texture cache ve kart yeniden kullanımı. Menü kapanınca kaynakları serbest bırak; gereksiz her frame texture üretme.
- Test: boş koleksiyon, tamamlanmış bölüm, 44+ kayıt, kaldırılmış level ID, kilitli kart, filtreleme, replay ve bellek temizliği.
Kabul: Tamamlanan resimler doğru görünür; kilitli resimler erken açılmaz; 100+ bölümde menü kullanılabilir ve gereksiz bellek büyümesi görülmez (ölçüm koşulları raporlanır).
```

### Görev 58 — Türkçe ve İngilizce lokalizasyon

```text
Yalnızca Görev 58'i uygula. Mevcut UI ve yeni Home/Tutorial/Garage/Challenges/Gallery ekranlarında kullanıcıya görünen tüm metinleri envantere al. Projedeki mevcut paketlerle uyumlu bir LocalizationService veya gerekçelendirilmiş Unity Localization çözümü kullan; ikinci paralel sistem kurma.
- Stable string key, en ve tr tabloları; parametre yerleştirme, çoğul, sayı/tarih biçimi, eksik anahtar fallback. levelId/themeId/skinId, save, enum ve JSON kimlikleri çevrilmesin. Yerelleştirilmiş ekran adları veri ID'lerinden ayrı olsun.
- İlk açılışta desteklenen cihaz dili veya English fallback; Settings'te dil seçimi, anında ekran yenileme ve kalıcı kayıt. Mevcut font lisansı ve Türkçe karakterler (ç, ğ, ı, İ, ö, ş, ü) kontrol edilsin.
- Text fit, word wrap, farklı ekran oranları, uzun Türkçe metin ve accessibility ayarları için PlayMode/manuel test. Safe Area ve tıklama alanlarını bozma.
- Otomatik test: bütün key'ler iki dilde mevcut, parametreler uyumlu, eksik anahtar kontrollü, tr-TR altında veri ayrıştırma ve seed/golden eşitliği.
Kabul: Oyunun ana akışı ve yeni ekranları iki dilde kullanılabilir; restart sonrası seçilen dil korunur; oyun verisi ve mantığı dilden etkilenmez.
```

### Görev 59 — Level Editor: yeni mekaniklerin içerik üretim desteği

```text
Yalnızca Görev 59'u uygula. LevelEditorWindow, LevelDraft, LevelPack, LevelValidator, LevelBaker, Solvers ve Görev 42–50'de eklenen mekanik tanımlarını incele. Mevcut editörü genişlet; sıfırdan ikinci editor kurma.
- Mekanik paleti, hücre bazında mystery/ice/key/lock, multi-color crate quota, katman seçimi, dynamic edge/gate, cargoCapacity, challenge budget ve boss stage düzenleme araçları. Level'ı kaydetmeden gerçek zamanlı doğrulama ve tıklanabilir hata konumu göster.
- JSON v1 dosyaları eski formatıyla açılabilsin; yeni mekanik içeren dosyalar tanımlı şema ile kaydedilsin. Eski yayınlanan level'ları yanlışlıkla overwrite etme. Taslak ile yayınlanan içerik arasındaki farkı açık göster; export/new ID seçenekleri ekle.
- Generator/solver destek matrisi: kesin çözüm bulunan, doğrulanamadı ve desteklenmeyen durumları ayrı göster. Zaman sınırı, iptal, seed, örnek çözüm replay ve preview (layer dahil). Manuel düzenlenmiş tepsi kapasitesini renk bazlı doğrula.
- Batch import/bake/validate, preview, theme assignment ve draft -> publish sürecini geliştir. Yayın burada sadece oyun içi içerik kataloğuna eklemek anlamına gelir, mağaza yayını değil. Eski hash/ID'ler korunmalı.
- Test: her yeni mekanik için JSON roundtrip, hatalı referans, duplicate ID, kapasite, imkânsız gate, unsupported combination, legacy fixture ve Play Mode test level.
Kabul: Her desteklenen yeni mekaniğe sahip örnek bölüm editörde oluşturulup test edilebilir; doğrulama eksikse içerik yayın kataloğuna kabul edilmez; eski editör işlevleri çalışır.
```

### Görev 60 — 100+ bölüm içeriği ve genel regresyon

```text
Yalnızca Görev 60'ı uygula. Mevcut 44 level'ı değiştirmeden toplam en az 100 benzersiz, veri odaklı, doğrulanmış bölüm oluştur; hedef 100 ise en az 56 yeni bölüm gereklidir. Görev 59 editor ve batch pipeline'ını kullan.
- İçerik matrisi planla: 5 mevcut tema, kademeli zorluk, klasik ve tekil yeni mekaniklerin tanıtımı, daha sonra desteklenen kombinasyonlar ve birkaç tema finali. Yeni mekanik ilk görüldüğünde anlaşılır kısa tanıtım ver. Mevcut tema sıraları ve levelId/hash'leri korunarak yeni içerik sona eklenmeli; mevcut tema kilit şartları eski oyuncuları kilitlememeli.
- Orijinal pixel art üret; lisansı belirsiz/markalı içerik kullanma. Her yeni level için kaynak/seed, sabit tray, palette/grid kontrolü, doğrulanmış çözülebilirlik ve önizleme üret. Solver'ın başarısız olduğu ama çözümü bilinmeyen level'ı kabul etme. Özel kombinasyonlar için gerçek çözüm replay'i sakla.
- Zorluk ölçümlerini ve booster kullanım ihtiyacını raporla; temel içerik boostersız çözülebilir olsun. Zorluğun aniden sıçramasını, tekrarlayan görselleri ve çok benzer renkleri denetle. Denge değerleri için insan testi ayrı iş olarak gösterilsin.
- Yeni ve eski tüm dosyaları batch validate et. Published-levels manifestine yalnız doğrulanmış yeni ID'leri sona ekle. Eski progress/settings/coin/skins/achievements kayıtlarını migration testiyle koru. Level count, theme count, mechanic count, boyut ve zorluk dağılımı raporu üret.
- Otomatik testlerde 44 klasik regression + yeni level solvability + en az her mekanik/tema için gerçek session/PlayMode örnekleri; UI menü, gallery, restart, booster, economy, lokalizasyon, save recovery. Fiziksel cihaz testi ve mağaza build/yayın bu görevin dışındadır.
- docs/CONTENT_PACK_100.md, docs/REGRESSION_REPORT.md ve güncel README oluştur; çalıştırılmayan manuel testler ve bilinen kusurları açıkça listele.
Kabul: Toplam en az 100 benzersiz level veri dosyası, tamamı şema/kapasite ve çözülebilirlik denetiminden geçiyor; eski 44 dosyanın hash'leri değişmemiş; yeni içerik UI'dan erişilebilir ve test raporları tekrar üretilebilir.
```

**Kontrol kapısı I:** 100+ doğrulanmış bölüm, günlük/haftalık akış, galeri, Türkçe/İngilizce, kalıcı ilerleme ve ekonomi regresyonu. Bu kapı yayın onayı değildir.

## Uygulama sırası ve bağımlılıklar

| Paket | Görevler | Kontrol |
|---|---|---|
| F1 | 29–31 | Güvenli save, Home, tutorial |
| F2 | 32–35 | Hint, Undo, Joker, Shuffle; kaynak muhasebesi |
| F3 | 36–37 | Yıldızlar ve tekil ödül/tahsilat |
| G | 38–41 | Skin, ortam, efekt, Garage |
| H1 | 42–45 | Yeni mekanik şeması, mystery, ice, key, multi-color |
| H2 | 46–50 | Katman, yol, büyük kamyon, challenge, boss |
| I1 | 51–58 | Günlük/haftalık modlar, koleksiyon ve dil |
| I2 | 59–60 | Tam editör desteği, 100+ içerik ve regresyon |

Görev 42–50'nin her birinde minimum editör/doğrulayıcı/solver desteği kendi kapsamındadır; Görev 59 tümünü tek araçta birleştirir. 46 ve 48 yüksek riskli kural değişiklikleridir; tek mekanikli küçük örneklerle geçiş yap. 49'da klasik tap sayısı yerine taktik bütçe önerildi, çünkü tüm kasaların kullanıldığı klasik modda toplam tap sayısı sabittir. 34'te joker taşıma için renk kotası muhasebesi, 48'de ise küp bazlı count sözleşmesi korunmuştur. Bunlar önerilen tasarım kararlarıdır; değiştirilecekse invariant ve testler birlikte güncellenmelidir.

### Her görev için gönderilecek sonuç raporu şablonu

```text
Görev: NN — Adı
Durum: Tamamlandı / Kısmen tamamlandı / Engelli
Değişen dosyalar:
Davranış/mimari kararları:
Test komutları ve gerçek sonuçlar (geçen/kalan/çalıştırılmayan):
Klasik 44 level ve golden/parity regresyonu:
Unity Editor manuel doğrulama adımları:
Bilinen kusurlar/riski ve kalan işler:
Kabul kriterleri (karşılandı / karşılanmadı / doğrulanamadı):
Sonraki göreve geçişe engel:
```

## Bu paketten sonra

Görev 24–28 beklemededir. Yeni geliştirme paketinin bitmesi mobil cihaz performansının, iOS/Android uyumluluğunun veya mağaza kabul şartlarının doğrulandığı anlamına gelmez. Bunlar daha sonra ayrı olarak ele alınacaktır.
