using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CubeHaul.Gameplay.Themes;
using CubeHaul.Levels;
using CubeHaul.Levels.Editing;
using CubeHaul.Levels.Generation;

namespace CubeHaul.LevelPack
{
    /// <summary>
    /// <c>mechanics report</c> (Task 60): docs/CONTENT_REPORT.md, counted and played anew from the files each time: every level
    /// file read and validated, every level of the game solved, the new levels measured over many games. The same files give
    /// the same report; <c>--check</c> says whether the one there is up to date.
    /// </summary>
    static partial class Program
    {
        static string ReportPath => Path.Combine(root, "docs/CONTENT_REPORT.md");

        static string N(double v, string format = "0.00") => v.ToString(format, CultureInfo.InvariantCulture);

        static int Report(bool check)
        {
            string content = Path.Combine(root, "Assets/_CubeHaul/Levels/Content");
            LevelRepository game = null, tiers = null, shelf = null, shelfTiers = null;
            Parallel.Invoke(
                () => game = LevelRepository.LoadDirectory(content),
                () => tiers = LevelRepository.LoadDirectory(Path.Combine(content, "Tiers")),
                () => shelf = LevelRepository.LoadDirectory(Path.Combine(root, "LevelShelf/Content")),
                () => shelfTiers = LevelRepository.LoadDirectory(Path.Combine(root, "LevelShelf/Content/Tiers")));
            ThemeSet themes = ThemeSet.Read(File.ReadAllText(Path.Combine(root, "Assets/_CubeHaul/Levels/themes.json")));
            List<Planned> plan = ReadPlan();
            var planned = plan.Select(p => p.LevelId).ToHashSet();
            string[] played = themes.Themes.SelectMany(t => t.LevelIds).ToArray();
            int retired = themes.Retired.Count(id => game.IndexOf(id) >= 0);

            var verified = new VerifyReport[game.Count];
            var careful = new bool[game.Count];
            Parallel.For(0, game.Count, i =>
            {
                verified[i] = LevelVerifier.Verify(game.GetAt(i), new VerifyOptions { TimeLimit = TimeSpan.FromMinutes(10), Attempts = 0, RandomGames = 1 });
                if (planned.Contains(game.GetAt(i).LevelId)) careful[i] = CarefulWinsAtBothSpeeds(game.GetAt(i));
            });
            var longRate = new double[plan.Count];
            Parallel.For(0, plan.Count, i => longRate[i] = LongWinRate(game.Get(plan[i].LevelId)));
            var thumbs = Enumerable.Range(0, game.Count).Select(i => PictureAudit.Thumbnail(game.GetAt(i).Picture)).ToArray();

            var sb = new StringBuilder();
            void Line(string s = "") => sb.Append(s).Append('\n');
            Line("# İçerik raporu");
            Line();
            Line("Bu dosya üretilir, elle değiştirilmez: `dotnet run -c Release --project Tools/dotnet/CubeHaul.LevelPack -- mechanics report`");
            Line("(`--check` güncel mi diye bakar). Açıklamalar: [CONTENT_PACK_100.md](CONTENT_PACK_100.md).");
            Line();
            Line("## Sayılar");
            Line();
            Line("| Ne | Kaç |");
            Line("|---|---|");
            Line($"| Tema | {themes.Themes.Count} |");
            Line($"| Oynanan bölüm (menüdeki) | {played.Length} |");
            Line($"| Bunların klasik kurallısı | {played.Count(id => !game.Get(id).HasMechanics)} |");
            Line($"| Bunların mekaniklisi | {played.Count(id => game.Get(id).HasMechanics)} |");
            Line($"| Emekli bölüm (dosyası duruyor, menüde yok) | {retired} |");
            Line($"| Mekanik | {Mechanics.All.Count} |");
            Line();
            Line("## Doğrulama");
            Line();
            Line("| Klasör | Dosya | Şema/kapasite hatası | Çözülemeyen |");
            Line("|---|---|---|---|");
            int unsolved = verified.Count(v => !v.ByGreedy);
            Line($"| `Levels/Content` | {game.Count} | {game.Errors.Count} | {unsolved} |");
            Line($"| `Levels/Content/Tiers` (klasik bölümlerin beşer zorluğu) | {tiers.Count} | {tiers.Errors.Count} | testlerde |");
            Line($"| `LevelShelf/Content` (raftakiler) | {shelf.Count} | {shelf.Errors.Count} | testlerde |");
            Line($"| `LevelShelf/Content/Tiers` | {shelfTiers.Count} | {shelfTiers.Errors.Count} | testlerde |");
            Line();
            Line("\"Çözülemeyen\": açgözlü çözücünün, bölümün kendi kurallarıyla ve boostersız bitiremediği bölüm sayısı.");
            Line();
            Line("## Temalar");
            Line();
            Line("| Tema | Klasik | Mekanikli | Toplam |");
            Line("|---|---|---|---|");
            foreach (ThemeDefinition t in themes.Themes)
            {
                int m = t.LevelIds.Count(id => game.Get(id).HasMechanics);
                Line($"| {t.Name} | {t.LevelIds.Count - m} | {m} | {t.LevelIds.Count} |");
            }
            Line();
            Line("## Mekanikler");
            Line();
            Line("| Mekanik | Tek başına | Birlikte |");
            Line("|---|---|---|");
            foreach (MechanicDefinition m in Mechanics.All)
            {
                var with = played.Select(game.Get).Where(l => l.HasMechanics && l.Rules.Mechanics.Contains(m.Name)).ToList();
                Line($"| {m.Name} | {with.Count(l => l.Rules.Mechanics.Length == 1)} | {with.Count(l => l.Rules.Mechanics.Length > 1)} |");
            }
            Line();
            Line("## Boyut ve zorluk dağılımı");
            Line();
            Line("| Küp | Klasik | Mekanikli |");
            Line("|---|---|---|");
            int[] bounds = { 0, 300, 600, 1000, 1500, int.MaxValue };
            for (int k = 0; k + 1 < bounds.Length; k++)
            {
                var inside = played.Select(game.Get).Where(l => l.CubeCount >= bounds[k] && l.CubeCount < bounds[k + 1]).ToList();
                Line($"| {(k + 2 < bounds.Length ? $"{bounds[k]}–{bounds[k + 1] - 1}" : bounds[k] + "+")} | {inside.Count(l => !l.HasMechanics)} | {inside.Count(l => l.HasMechanics)} |");
            }
            Line();
            // A few levels' labels are from more games than the others' 24 (plan.json's randomGames).
            string more = string.Concat(plan.Where(p => p.RandomGames != RandomPlayer.DefaultGames).GroupBy(p => p.RandomGames).OrderBy(g => g.Key).Select(g => $"; {g.Count()} mekaniklide {g.Key} oyunun"));
            Line($"| Zorluk ({RandomPlayer.DefaultGames} rastgele oyunun kazanılanı{more}) | Klasik | Mekanikli |");
            Line("|---|---|---|");
            foreach (DifficultyLabel label in new[] { DifficultyLabel.Easy, DifficultyLabel.Medium, DifficultyLabel.Hard, DifficultyLabel.Expert })
            {
                var inside = played.Select(game.Get).Where(l => l.DifficultyMetadata.Label == label).ToList();
                Line($"| {label} | {inside.Count(l => !l.HasMechanics)} | {inside.Count(l => l.HasMechanics)} |");
            }
            Line();
            Line("## Mekanikli bölümler");
            Line();
            Line($"\"Rastgele\": hiç düşünmeyen oyuncunun kazanma oranı, {LongGames} oyunda. \"Boostersız\": dikkatli oyuncu 1x ve 3x hızda");
            Line("booster kullanmadan kazanıyor mu. \"Renk\": en yakın iki rengin uzaklığı. \"Benzer\": oyundaki en benzer resim ve uzaklığı.");
            string theme = null;
            double jump = 0;
            string jumpAt = "";
            int help = 0, close = 0, alike = 0;
            for (int i = 0; i < plan.Count; i++)
            {
                Planned p = plan[i];
                LevelDefinition level = game.Get(p.LevelId);
                int at = game.IndexOf(p.LevelId);
                if (p.ThemeId != theme)
                {
                    theme = p.ThemeId;
                    Line();
                    Line($"### {themes.Find(theme).Name}");
                    Line();
                    Line("| # | Bölüm | Görev | Mekanik | Resim | Küp | Renk sayısı | Rampa | Rastgele | Dokunuş | Boostersız | Renk | Benzer |");
                    Line("|---|---|---|---|---|---|---|---|---|---|---|---|---|");
                }
                else if (longRate[i - 1] - longRate[i] > jump)
                {
                    jump = longRate[i - 1] - longRate[i];
                    jumpAt = $"{plan[i - 1].LevelId} → {p.LevelId}";
                }
                int near = Enumerable.Range(0, game.Count).Where(k => k != at).OrderBy(k => PictureAudit.Distance(thumbs[at], thumbs[k])).ThenBy(k => k).First();
                double nearBy = PictureAudit.Distance(thumbs[at], thumbs[near]), colors = PictureAudit.NearestColors(level.Picture);
                bool alone = verified[at].ByGreedy && careful[at];
                if (!alone) help++;
                if (colors < PictureAudit.MinColorDistance) close++;
                if (nearBy < PictureAudit.MinPictureDistance) alike++;
                Line($"| {themes.Find(theme).LevelIds.ToList().IndexOf(p.LevelId) + 1} | {level.Name} (`{p.LevelId}`) | {p.Role} | {string.Join(" + ", level.Rules.Mechanics)} | {level.Picture.Width}×{level.Picture.Height} | {level.CubeCount} | " +
                    $"{level.Picture.Palette.Length} | {level.SlotCount} | {N(longRate[i])} | {level.DifficultyMetadata.Greedy.Taps} | {(alone ? "evet" : "HAYIR")} | {N(colors, "0")} | `{game.GetAt(near).LevelId}` {N(nearBy, "0")} |");
            }
            Line();
            Line("## Denetim özeti");
            Line();
            Line($"- Boostersız bitmeyen yeni bölüm: {help}.");
            Line($"- Birbirine {N(PictureAudit.MinColorDistance, "0")}'tan yakın iki rengi olan yeni resim: {close}.");
            Line($"- Oyundaki bir resme {N(PictureAudit.MinPictureDistance, "0")}'den yakın yeni resim: {alike}.");
            Line($"- Bir temada art arda iki yeni bölüm arasındaki en büyük zorluk artışı: {N(jump)} ({jumpAt}).");
            string text = sb.ToString();
            bool ok = unsolved == 0 && help == 0 && close == 0 && alike == 0 && !game.HasErrors && !tiers.HasErrors && !shelf.HasErrors && !shelfTiers.HasErrors;
            if (!ok) Console.Error.WriteLine("the report has findings");
            if (check)
            {
                bool same = File.Exists(ReportPath) && File.ReadAllText(ReportPath).Replace("\r\n", "\n") == text;
                Console.WriteLine(same ? "docs/CONTENT_REPORT.md is up to date" : "docs/CONTENT_REPORT.md is NOT up to date: run mechanics report");
                return same && ok ? 0 : 1;
            }
            File.WriteAllText(ReportPath, text);
            Console.WriteLine($"docs/CONTENT_REPORT.md: {played.Length} levels, {plan.Count} with mechanics");
            return ok ? 0 : 1;
        }
    }
}
