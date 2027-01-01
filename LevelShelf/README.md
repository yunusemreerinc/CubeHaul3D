# Raf (LevelShelf)

Geliştirme sırasında oyuna bağlı olmayan temalar burada duruyor ([docs/LEVEL_PACK.md §6](../docs/LEVEL_PACK.md)).
`Assets` dışında olduğu için Unity bu dosyaları içe aktarmıyor ve test etmiyor; oyun ve testler yalnızca
`Assets/_CubeHaul/Levels/themes.json`'daki temaları görüyor.

| Dosya | Ne |
|---|---|
| `themes.json` | Raftaki temalar, oyundaki biçimiyle |
| `Content/*.level.json` | Raftaki bölümlerin dosyaları, adları (numaraları) korunarak |
| `Content/Tiers/*.level.json` | Bu bölümlerin beş zorluğu |
| `difficulties.json` | Bu bölümlerin zorluk listesi |
| `published-levels.json`, `published-tiers.json` | Bu bölümlerin yayın kilidi girdileri |
| `docs/levels`, `docs/level-pack` | Resimleri |

Bir temayı oyuna geri almak ve rafa kaldırmak:

```bash
dotnet run --project Tools/dotnet/CubeHaul.LevelPack -- unshelve planets
dotnet run --project Tools/dotnet/CubeHaul.LevelPack -- shelve planets
```

Raftaki bir temaya bölüm eklemek, bölümlerin zorluklarını üretmek, resmi değişen bölümü yeniden kurmak ve resimlerini çizmek
(`--shelf`):

```bash
dotnet run --project Tools/dotnet/CubeHaul.LevelPack -c Release -- build --shelf LevelSources/gym/pack.json
dotnet run --project Tools/dotnet/CubeHaul.LevelPack -c Release -- repaint --shelf planet-saturn
dotnet run --project Tools/dotnet/CubeHaul.LevelPack -c Release -- tiers --shelf --redo planet-saturn
dotnet run --project Tools/dotnet/CubeHaul.LevelPack -c Release -- previews --shelf --levels planet-saturn
```

Bu dosyalar elle değiştirilmez; araç hepsini birlikte taşır.
