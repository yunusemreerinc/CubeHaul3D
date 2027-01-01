# 100+ bölümlük içerik paketi (Görev 60)

Bu görevin sonunda oyunda **556 oynanan bölüm** vardı: 496 klasik ve bu görevle gelen **60 mekanikli bölüm**. Görev en az 56 yeni bölüm istiyordu.
Sonradan Animals'a 48 klasik hayvan daha eklendi ([LEVEL_PACK.md](LEVEL_PACK.md) §3 Animals), Food'a da 24 lezzet (§3.14), Letters'a da altı Türkçe büyük harf ve 21 küçük harf (§3.2), Letters dışındaki beş temaya da `active-theme-expansion-8` ve `-9`'dan 20'şer bölüm, son olarak Animals'ı 200'e tamamlayan 26 hayvan, Nature'ı ve Cars'ı 200'e tamamlayan 74'er bölüm, Food'u 150'ye tamamlayan 12 lezzet ve Fruits'i 150'ye tamamlayan 24 meyve; şimdi 965 bölüm oynanıyor.
Sayılar, dağılımlar ve bölüm bölüm ölçümler üretilen raporda: [CONTENT_REPORT.md](CONTENT_REPORT.md).

Bu belge aynı zamanda mekanikli içeriğin **onaylı içerik planıdır** ([MECHANICS.md](MECHANICS.md) §12). Planın makine
tarafından okunan hali `LevelSources/mechanics/plan.json`.

## 1. İçerik matrisi

Beş temanın her birinin **sonuna** 12 bölüm eklendi. Altıncı tema Food olduğu gibi kaldı.

| Tema | Tanıtılan mekanik | Sonra | Final |
|---|---|---|---|
| Animals (189–200) | Gizemli küp, çok renkli kasa | İkisi sırayla, zorlaşarak | Grand Peacock Fan |
| Nature (189–200) | Buz, katmanlı küp | İkisi sırayla | Volcano Down to Its Heart |
| Cars (189–200) | Anahtar ve kilit, yol açılması | 197–199: ikisi birlikte | Grand Garage (anahtar + yol) |
| Letters (33–43, 65) | Büyük kamyon, taktik bütçeli challenge | a–k küçük harfleri | a b c on the Shelf |
| Fruits (139–150) | Yeni kural yok | Altı mekanikten birer ikişer, 149: anahtar + yol | Harvest Market Day (anahtar + yol) |

- **Her mekanik önce tek başına** ve kolay bir bölümde görülür (24 rastgele oyunun en az %90'ı kazanılır). Birleşim, iki kuralın
  ikisi de o temada tek başına oynandıktan sonra gelir.
- Motor bugün yalnız **anahtar + yol** birleşimini destekliyor. Başka birleşim denenmedi.
- **Finaller** en büyük ve en zor bölümlerdir. Boss değildir: boss'ların menüde bir girişi yok ([BOSS.md](BOSS.md)), bu yüzden
  yayınlanmadılar.
- Küçük resimler bilerek seçildi (256–727 küp). Yeni kuralı görmek için kısa bölüm, klasik bölümler ise 48×48, 2304 küp ([LEVEL_PACK.md §1.6](LEVEL_PACK.md)).

## 2. Yeni kuralın tanıtımı

Bölümün başlangıç ekranında, "Tap a crate…" yazısının yerine kısa bir metin çıkar (`MechanicIntros`):

| Mekanik | Metin |
|---|---|
| mystery | New: mystery cubes! A cube shows its color once trucks clear the way to it. |
| ice | New: ice! Haul away the cubes next to it to crack it, one diamond at a time. |
| keys | New: keys! Haul away the key's cube to open every lock and gate of that key. |
| multiColor | New: mixed crates! One crate sends trucks for every color on it. |
| stacked | New: two-deep cubes! The top one goes first, then the one under it. |
| roads | New: hidden roads! Haul away cubes and a wall sinks to open another way in. |
| bigTrucks | New: big trucks! One truck hauls several cubes of its color in one trip. |
| challenge | New: tactics cost points here! Tapping crates is always free. |

- Oyuncu o mekanikle **bir bölüm kazanana kadar** gösterilir. Hangi temada karşılaştığı önemli değildir.
- Kayda yeni bir şey yazılmaz: kazanılmış bölümlerden hesaplanır. Kayıt şeması değişmedi (11).
- Böyle bir bölüme "Next level" ile gelinse de önce başlangıç ekranı açılır. Yeniden başlatınca açılmaz.

## 3. Bölümler nasıl yapıldı

```
Tools/level-art/draw_mechanics.py          60 özgün resim + kuralların yeri
  → LevelSources/mechanics/<id>.draft.json kaynak: resim, kural, ayar, seed
  → mechanics tune                         ayar arar (kenar, slot, karıştırma, seed)
  → mechanics build                        tepsi, doğrulama, yayın, çözüm, önizleme
```

```bash
dotnet run -c Release --project Tools/dotnet/CubeHaul.LevelPack -- mechanics build
```

Yayınlanmış bölümde `build` bir şey değiştirmez, aynı sonucu ürettiğini denetler: "0 levels added, 60 already in the game and the same".

- **Resimler özgün.** Hepsi kodla, basit şekillerden çizildi. Dış görsel, marka ya da logo yok.
- **Tepsi** Görev 59'un editör kodundan gelir: `LevelDraft`, `LevelBatch`, `CatalogPublisher`. Üretici katmanlı ve çok renkli
  tepsi yapmadığı için onlarda düz başlangıç tepsisi kullanılır, çok renklide sonra `LevelDraft.MixCrates` iki kasanın yarısını takas eder.
- **Kabul koşulu:** bölüm, kendi kurallarıyla açgözlü çözücüde **ve** gerçek oyun oturumunda dikkatli oyuncuyla 1× ve 3× hızda,
  boostersız kazanılmalı. Yalnız biri kazanıyorsa o tepsi atılır.
- **Çözüm kaydı:** 60 bölümün hepsinin kazanan oyunu `LevelSources/mechanics/solutions.json`'da (adım, sütun). Bölümün
  içerik anahtarıyla saklanır, testler yeniden oynatır.
- **Önizleme:** `docs/levels/<id>.png` ve `docs/level-pack/<id>.png`. Başlıklarında zorluk yazar; `mechanics build` ve
  `mechanics relabel` ikisini de yeniler.

## 4. Zorluk

Tek ölçüm yanıltıyordu: 24 oyunla %33 görünen bir bölüm başka 24 oyunda %54 çıktı. Ayar artık **240 başka oyunla** doğrulanıyor.

**Etiketi daha çok oyundan gelen dokuz bölüm.** Dosyadaki oran ve etiket 24 oyundan gelir. Dokuz bölümde bu, komşu etiketi
yazdırmıştı; şimdi oranları daha çok oyundan (`plan.json`'da `"randomGames"`). Oranı bir etiketin sınırına yakın olan beşinde
sayı, biçimin izin verdiği en çok: 10.000. Resim, kurallar ve tepsi aynı; bölümler eskisi gibi oynanır.

| Bölüm | Eski etiket (24 oyun) | Yeni etiket | Oyun |
|---|---|---|---|
| Parrot of Many Feathers | Medium (%67) | Hard (%62) | 960 |
| Tiger Gaze | Expert (%42) | Hard (%48) | 960 |
| Patrol Car Keys | Easy (%92) | Medium (%86) | 960 |
| Pit Stop | Hard (%46) | Expert (%40) | 960 |
| Hedgehog in Its Burrow | Expert (%42) | Hard (%49) | 10.000 |
| Coral Shelf | Expert (%42) | Hard (%47) | 10.000 |
| Fruit Tart, Two Deep | Expert (%42) | Hard (%46) | 10.000 |
| Small k | Expert (%33) | Hard (%45,3) | 10.000 |
| Juice Stand Rush | Hard (%58) | Medium (%67) | 10.000 |

Small k sınırın (%45) hemen üstünde; 380.000 başka oyunda %45,5 çıktı. Öteki 51 bölümün etiketi 10.000 oyunda da aynı.

Yayınlanmış bir bölümün etiketini yeniden ölçmek için `plan.json`'daki sayı `Tools/level-art/draw_mechanics.py`'de `games=` ile verilir,
sonra `mechanics relabel <id,id>` çalıştırılır: dosyada yalnızca zorluk, kilitte yalnızca o bölümlerin kaydı değişir.

Her temada hedef %100/95'ten %33'e küçük adımlarla iner; art arda iki bölüm arasındaki en büyük artış raporda yazar.

Son klasik bölümden (ör. Fox, Expert) sonra ilk yeni bölüm yine kolaydır. Bilerek: oyuncu yeni kuralı rahat bir bölümde görür.

**Booster ihtiyacı: yok.** 60 bölümün hepsi boostersız kazanılıyor.

**İnsan testi yapılmadı, ayrı iştir.** Rakamlar rastgele oynayan bir oyuncuya aittir. Gerçek oyuncunun zorluk hissi, bölüm süresi,
yıldız ve bütçe değerleri insanla denenip ayarlanmalı. Yayınlanmış bölümün dosyası değişmez; düzeltme yeni bölüm demektir
(tek istisna yukarıdaki dokuz etiket).

## 5. Görsel denetim

`PictureAudit`: bir resmin iki rengi birbirine 40'tan (RGB) yakın olamaz, bir resim oyundaki başka bir resme 50'den yakın
olamaz (12×12 küçük resimlerin ortalama farkı). İkisi de testte. Konu tekrarları da elle ayıklandı: ilk çizimlerdeki yaprak,
çam, buzdağı, lale, şelale, kanyon, papaya ve çarkıfelek temalarda zaten vardı, başka konularla değişti.

## 6. Eski oyuncular

- 497 eski bölümün dosyası, sırası, kimliği ve hash'i aynı. (Sonradan bilerek değişenler: Firefly'ın zemini ve
  12 bölümün renkleri; [LEVEL_PACK.md](LEVEL_PACK.md) §1.4.) Yeni bölümler temaların ve `published-levels.json`'ın sonunda.
- Eski kayıtta açık olan hiçbir bölüm ya da tema kilitlenmez; coin, yıldız, skin, başarım korunur (`ContentPackTests`).
- Temayı bitirmiş oyuncuda 95. bölüm hemen açılır. Letters'ta Z'den sonraya altı Türkçe harf eklendi: orada
  önce onlar açılır, mekanikliler 33'ten başlar; oynanmış mekanikli bölüm açık kalır. k'den sonraya da l–z, ç, ğ, ı, ö,
  ş, ü küçük harfleri eklendi (44–64): final (a b c on the Shelf) henüz oynanmadıysa onlardan sonra açılır.
- Tema ilerlemesi artık bu bölümlerle birlikte sayılır: 94/94 gören oyuncu bu görevden sonra 94/106 gördü. Sonradan
  eklenen klasik bölümlerle toplam bugün Fruits'te 150, Animals, Nature ve Cars'ta 200.
- **Theme Master** başarımı bir temanın *bütün* bölümlerini ister. Açılmışsa açık kalır ve bir daha ödenmez. Henüz
  açılmamışsa artık yeni bölümler de gerekir.

## 7. Klasikten farkı

Mekanikli bölümün tek tepsisi vardır, beş zorluğu yoktur: menüde dokununca doğrudan açılır. Zorluk desenleri resmin arka planını
çok renkli yaptığı için kuralların yeri ve doğrulanmış tepsi bozulurdu.

## 8. Testler

| Test | Nerede | Ne sınar |
|---|---|---|
| `ContentPackTests` | EditMode + `dotnet test` | Sıra ve sayı, eski kilidin aynılığı, mekanik sırası, zorluk adımları, renk ve benzerlik; her bölümde şema, çözüm, boostersız kazanma, çözüm kaydı, önizleme, kaynaktan aynı bölüm; eski kayıt; tanıtım metni; `MixCrates` |
| `ContentPackSceneTests` | **PlayMode** (yalnız Unity) | Her mekanik ve beş tema için sahnede tanıtım, restart, kazanma; booster; eski kayıtla menü ve galeri |
| `mechanics report --check` | araç | Rapor güncel mi, bütün dosyalar geçerli mi |

Son çalıştırmanın sonucu: [REGRESSION_REPORT.md](REGRESSION_REPORT.md).
