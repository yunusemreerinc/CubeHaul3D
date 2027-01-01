using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using CubeHaul.Gameplay.Themes;
using CubeHaul.Domain;
using CubeHaul.Levels;
using CubeHaul.Levels.Generation;
using CubeHaul.Levels.Editing;
using CubeHaul.Levels.Images;

namespace CubeHaul.LevelPack
{
    /// <summary>
    /// Builds a level pack into the game's files (docs/LEVEL_PACK.md). Every level is made as the Level Editor makes it
    /// (<see cref="Levels.Editing.LevelPack.Build"/>: Import PNG, settings, Generate tray) and must come out playable.
    /// <c>build</c> then: writes each new level file with its .meta (a level already in Content must come out byte for
    /// byte the same: published levels never change), places the levels in their themes by difficulty, appends them to
    /// the published-levels lock, lists them in LevelLibrary.asset and draws their previews. <c>tune</c> tries seeds
    /// for one level and prints what each gives.
    /// </summary>
    static partial class Program
    {
        static string root;
        /// <summary>--shelf: the command works on the shelved themes (LevelShelf/, docs/LEVEL_PACK.md §6), not on the game's.</summary>
        static bool onShelf;
        static string Content => onShelf ? ShelfContent : GameContent;
        static string GameContent => Path.Combine(root, "Assets/_CubeHaul/Levels/Content");
        static string ThemesPath => onShelf ? ShelfThemes : Path.Combine(root, "Assets/_CubeHaul/Levels/themes.json");
        static string LockPath => onShelf ? ShelfLock : Path.Combine(root, "Assets/_CubeHaul/Levels/published-levels.json");
        static string LibraryPath => Path.Combine(root, "Assets/_CubeHaul/Levels/LevelLibrary.asset");
        static string PreviewDir => Path.Combine(onShelf ? Shelf : root, "docs/level-pack");

        static int Main(string[] args)
        {
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
            root = FindRoot();
            onShelf = args.Contains("--shelf");
            args = args.Where(a => a != "--shelf").ToArray();
            // "--name id,id": the levels named after an option.
            string[] Named(string option)
            {
                int at = Array.IndexOf(args, option);
                return at >= 0 && at + 1 < args.Length ? args[at + 1].Split(',', StringSplitOptions.RemoveEmptyEntries) : new string[0];
            }
            try
            {
                switch (args.Length > 0 ? args[0] : "")
                {
                    case "build":
                    {
                        bool replace = args.Contains("--replace");
                        string[] rest = args.Skip(1).Where(a => a != "--replace").ToArray();
                        return Build(rest.Length > 0 ? rest[0] : DefaultPack(), replace);
                    }
                    case "tiers":
                        return args.Contains("--recolor")
                            ? Recolor()
                            : Tiers(args.Contains("--check"), args.Contains("--rebuild"), Named("--redo"), Named("--outside"));
                    case "repaint":
                        if (args.Length < 2) break;
                        return Repaint(args[1].Split(',', StringSplitOptions.RemoveEmptyEntries), args.Contains("--new-tray"));
                    case "previews":
                        return onShelf ? ShelfPreviews(Named("--levels")) : Previews(args.Contains("--check"));
                    case "mechanics":
                        return MechanicPack(args.Skip(1).ToArray());
                    case "shelve":
                    case "unshelve":
                        if (args.Length < 2) break;
                        return Shelve(args[0] == "shelve", args[1].Split(',', StringSplitOptions.RemoveEmptyEntries));
                    case "tune":
                        if (args.Length < 2) break;
                        return Tune(args[1], args.Length > 2 ? int.Parse(args[2]) : 1, args.Length > 3 ? int.Parse(args[3]) : 30, args.Length > 4 ? args[4] : DefaultPack());
                }
            }
            catch (Exception e) when (e is FormatException || e is IOException)
            {
                Console.Error.WriteLine("error: " + e.Message);
                return 1;
            }
            Console.Error.WriteLine("usage: build [--shelf] [pack.json] [--replace] | tiers [--shelf] [--check] [--rebuild] [--redo id,id] [--outside id,id] [--recolor] | repaint [--shelf] id,id [--new-tray] | previews [--check] | previews --shelf [--levels id,id] | mechanics tune [id,id] | mechanics build | mechanics relabel id,id | mechanics report [--check] | shelve <theme,theme> | unshelve <theme,theme> | tune <levelId> [firstSeed] [count] [pack.json]");
            return 2;
        }

        static string DefaultPack() => Path.Combine(root, "LevelSources/starter-pack/pack.json");

        static string FindRoot()
        {
            string dir = Directory.GetCurrentDirectory();
            while (dir != null && !Directory.Exists(Path.Combine(dir, "Assets/_CubeHaul"))) dir = Path.GetDirectoryName(dir);
            return dir ?? throw new IOException("run inside the CubeHaul3D repository");
        }

        static Levels.Editing.LevelPack ReadPack(string path) => Levels.Editing.LevelPack.Read(File.ReadAllText(path));

        static LevelDraft Make(LevelPackEntry e, string packPath, out List<string> problems) =>
            Levels.Editing.LevelPack.Build(e, File.ReadAllBytes(Path.Combine(Path.GetDirectoryName(packPath), e.Image)), out problems);

        static int Tune(string levelId, int first, int count, string packPath)
        {
            LevelPackEntry e = ReadPack(packPath).Find(levelId) ?? throw new FormatException($"no level \"{levelId}\" in the pack");
            for (int seed = first; seed < first + count; seed++)
            {
                e.Seed = seed;
                LevelDraft d = Make(e, packPath, out List<string> problems);
                DifficultyMetadata m = d.Difficulty;
                Console.WriteLine($"seed {seed,5}: {(problems.Count == 0 ? "ok " : "BAD")} win {m?.WinRate:0.000} {m?.Label} greedy taps {m?.Greedy?.Taps} crates {d.Tray?.Columns.Sum(c => c.Length)}");
            }
            return 0;
        }

        /// <param name="replace">
        /// A level already shipped that now comes out different is written again (its place in the published-levels
        /// lock kept, its fingerprint updated) instead of stopping the build: only when its content is meant to change.
        /// </param>
        static int Build(string packPath, bool replace)
        {
            Levels.Editing.LevelPack pack = ReadPack(packPath);
            ThemeSet themes = ThemeSet.Read(File.ReadAllText(ThemesPath));
            if (themes.Problems.Count > 0) throw new FormatException("themes.json: " + string.Join("; ", themes.Problems));

            // 1. The levels, as the Level Editor makes them.
            var files = Directory.GetFiles(Content, "*" + LevelFiles.Extension).Select(Path.GetFileName).OrderBy(f => f, LevelFileOrder.Instance).ToList();
            var fileOf = new Dictionary<string, string>();
            foreach (string f in files)
            {
                LevelReadResult r = LevelDefinitionReader.Read(File.ReadAllText(Path.Combine(Content, f)));
                if (r.Ok) fileOf[r.Level.LevelId] = f;
            }
            var built = new Dictionary<string, LevelDefinition>();
            var replaced = new HashSet<string>();
            int failures = 0;
            foreach (LevelPackEntry e in pack.Levels)
                if (themes.Find(e.ThemeId) == null) throw new FormatException($"{e.LevelId}: theme \"{e.ThemeId}\" is not in themes.json");
            var made = pack.Levels.AsParallel().AsOrdered().Select(e => (e, d: Make(e, packPath, out List<string> problems), problems)).ToList();
            foreach ((LevelPackEntry e, LevelDraft d, List<string> problems) in made)
            {
                if (problems.Count > 0)
                {
                    Console.Error.WriteLine($"{e.LevelId}: not playable: {string.Join("; ", problems)}");
                    failures++;
                    continue;
                }
                string json = d.ToJson();
                built[e.LevelId] = d.ToDefinition();
                if (fileOf.TryGetValue(e.LevelId, out string existing))
                {
                    if (File.ReadAllText(Path.Combine(Content, existing)) != json)
                    {
                        if (replace)
                        {
                            File.WriteAllText(Path.Combine(Content, existing), json);
                            replaced.Add(e.LevelId);
                            Console.WriteLine($"{e.LevelId}: REPLACED {existing} ({d.Difficulty.Label}, win {d.Difficulty.WinRate:0.00})");
                            continue;
                        }
                        Console.Error.WriteLine($"{e.LevelId}: {existing} differs from what its picture and settings give; published levels never change (add a new level instead, or pass --replace to change it on purpose)");
                        failures++;
                    }
                    else Console.WriteLine($"{e.LevelId}: {existing} unchanged");
                    continue;
                }
                // Numbered after the other side's files too (the shelf's, or the game's for a shelved theme): a theme
                // brought back keeps its files' names.
                string name = LevelFiles.NextFileName(files.Concat(onShelf ? FileNamesIn(GameContent) : FileNamesIn(ShelfContent)), e.LevelId);
                File.WriteAllText(Path.Combine(Content, name), json);
                if (!onShelf) WriteMeta("Assets/_CubeHaul/Levels/Content/" + name);   // Unity does not see the shelf
                files.Add(name);
                fileOf[e.LevelId] = name;
                Console.WriteLine($"{e.LevelId}: wrote {name} ({d.Difficulty.Label}, win {d.Difficulty.WinRate:0.00})");
            }
            if (failures > 0) return 1;

            // 2. Each theme in order of difficulty: the most often won first. Levels already placed keep their order
            //    among themselves; a new level goes after the placed levels it ties with.
            LevelRepository repo = LevelRepository.LoadDirectory(Content).ThrowIfErrors();
            var packIndex = pack.Levels.Select((e, i) => (e.LevelId, i)).ToDictionary(t => t.LevelId, t => t.i);
            var defs = new List<ThemeDefinition>();
            foreach (ThemeDefinition t in themes.Themes)
            {
                var ids = t.LevelIds.ToList();
                ids.AddRange(pack.Levels.Where(e => e.ThemeId == t.ThemeId && !ids.Contains(e.LevelId)).Select(e => e.LevelId));
                if (pack.ThemeOrder == Levels.Editing.LevelPack.OrderByPack && pack.Levels.Any(e => e.ThemeId == t.ThemeId))
                {
                    // The pack's levels first, in the pack's order; the theme's other levels after them, as they were.
                    var inPack = pack.Levels.Where(e => e.ThemeId == t.ThemeId).Select(e => e.LevelId).ToList();
                    var packOrder = inPack.Concat(ids.Where(id => !inPack.Contains(id))).ToList();
                    defs.Add(new ThemeDefinition { ThemeId = t.ThemeId, Name = t.Name, UnlockAfter = t.UnlockAfter, LevelIds = packOrder, Visual = t.Visual });
                    Console.WriteLine($"{t.ThemeId}: {string.Join(", ", packOrder.Select(id => $"{id} {repo.Get(id)?.DifficultyMetadata?.WinRate:0.00}"))} (pack order)");
                    continue;
                }
                var ordered = ids
                    .Select((id, i) => (id, i, isNew: packIndex.ContainsKey(id) && !t.LevelIds.Contains(id), win: repo.Get(id)?.DifficultyMetadata?.WinRate ?? 1))
                    .OrderByDescending(x => x.win)
                    .ThenBy(x => x.isNew ? 1 : 0)
                    .ThenBy(x => x.i)
                    .Select(x => x.id)
                    .ToList();
                defs.Add(new ThemeDefinition { ThemeId = t.ThemeId, Name = t.Name, UnlockAfter = t.UnlockAfter, LevelIds = ordered, Visual = t.Visual });
                Console.WriteLine($"{t.ThemeId}: {string.Join(", ", ordered.Select(id => $"{id} {repo.Get(id)?.DifficultyMetadata?.WinRate:0.00}"))}");
            }
            File.WriteAllText(ThemesPath, ThemeSet.Write(ThemeSet.Of(defs.ToArray()).WithRetired(themes.Retired)));

            // 3. The published-levels lock: new levels appended, published ones never rewritten.
            List<PublishedLevel> published = PublishedLevels.Read(File.ReadAllText(LockPath));
            if (replaced.Count > 0)
            {
                // The levels changed on purpose keep their place; their fingerprint is the new content's.
                Dictionary<string, PublishedLevel> now = PublishedLevels.Of(repo).ToDictionary(x => x.LevelId);
                published = published.Select(x => replaced.Contains(x.LevelId) ? now[x.LevelId] : x).ToList();
                Console.WriteLine($"published-levels.json: {replaced.Count} replaced ({string.Join(", ", replaced)})");
            }
            List<string> lockProblems = PublishedLevels.Compare(published, PublishedLevels.Of(repo), out List<PublishedLevel> added);
            if (lockProblems.Count > 0) throw new FormatException("published-levels.json: " + string.Join("; ", lockProblems));
            // Written when a level was added or replaced (a replaced level's new fingerprint is in "published" already).
            if (added.Count > 0 || replaced.Count > 0) File.WriteAllText(LockPath, PublishedLevels.Write(published.Concat(added).ToList()));
            Console.WriteLine($"published-levels.json: {added.Count} added");

            // 4. LevelLibrary.asset lists every level file of the game, in file order (as CubeHaul > Setup builds it).
            if (!onShelf) WriteLibrary();

            // 5. Previews.
            Directory.CreateDirectory(PreviewDir);
            foreach (LevelPackEntry e in pack.Levels)
            {
                string board = themes.Find(e.ThemeId)?.Visual?.BoardColor.ToString();
                WritePicture(Path.Combine(PreviewDir, e.LevelId + ".png"), LevelPreview.Render(repo.Get(e.LevelId), board));
            }
            Console.WriteLine($"previews: {pack.Levels.Count} in docs/level-pack");
            return 0;
        }

        static string SheetsDir => Path.Combine(onShelf ? Shelf : root, "docs/levels");

        /// <summary>
        /// docs/levels: a picture of every level of the themes with its five difficulties side by side, and README.md
        /// listing them by theme. <c>--check</c> writes nothing and says which are out of date.
        /// </summary>
        static int Previews(bool check)
        {
            ThemeSet themes = ThemeSet.Read(File.ReadAllText(ThemesPath));
            DifficultyTiers tiers = DifficultyTiers.Read(File.ReadAllText(DifficultiesPath));
            if (tiers.Problems.Count > 0) throw new FormatException("difficulties.json: " + string.Join("; ", tiers.Problems));
            LevelRepository repo = LevelRepository.LoadDirectory(Content).ThrowIfErrors();
            LevelRepository tierFiles = LevelRepository.LoadDirectory(TiersDir).ThrowIfErrors();
            Directory.CreateDirectory(SheetsDir);
            // The bytes to write, or null when the picture there shows the same.
            var expected = new System.Collections.Concurrent.ConcurrentDictionary<string, byte[]>();
            void Expect(string file, RgbaImage image) => expected[file] = Shows(Path.Combine(SheetsDir, file), image) ? null : SmallPng.Encode(image);
            var bases = themes.Themes.SelectMany(t => t.LevelIds.Select(id => (theme: t, id))).ToList();
            System.Threading.Tasks.Parallel.ForEach(bases, b =>
            {
                IReadOnlyList<string> ids = tiers.TiersOf(b.id);
                if (ids == null)
                {
                    // A level with mechanics has one tray, its own (docs/CONTENT_PACK_100.md); a classic one has its five.
                    LevelDefinition own = repo.Get(b.id);
                    if (own == null || !own.HasMechanics) throw new FormatException($"\"{b.id}\" has no difficulties: run tiers first");
                    Expect(b.id + ".png", LevelPreview.Render(own, b.theme.Visual?.BoardColor.ToString()));
                    return;
                }
                LevelDefinition[] levels = ids.Select(id => tierFiles.Get(id) ?? throw new FormatException($"no level file \"{id}\"")).ToArray();
                Expect(b.id + ".png", LevelPreview.Sheet(levels, DifficultyTiers.Names, b.theme.Visual?.BoardColor.ToString()));
            });
            expected["README.md"] = Encoding.UTF8.GetBytes(SheetsIndex(themes, repo));

            int stale = 0;
            foreach (string f in Directory.GetFiles(SheetsDir))
            {
                if (expected.ContainsKey(Path.GetFileName(f))) continue;
                stale++;
                Console.WriteLine((check ? "not a level's: " : "removed: ") + Path.GetFileName(f));
                if (!check) File.Delete(f);
            }
            foreach (KeyValuePair<string, byte[]> e in expected.OrderBy(e => e.Key, StringComparer.Ordinal))
            {
                string path = Path.Combine(SheetsDir, e.Key);
                if (e.Value == null || File.Exists(path) && File.ReadAllBytes(path).SequenceEqual(e.Value)) continue;
                stale++;
                Console.WriteLine((check ? "out of date: " : "written: ") + e.Key);
                if (!check) File.WriteAllBytes(path, e.Value);
            }
            Console.WriteLine($"docs/levels: {bases.Count} levels, {stale} {(check ? "out of date" : "changed")}");
            return check && stale > 0 ? 1 : 0;
        }

        static string SheetsIndex(ThemeSet themes, LevelRepository repo)
        {
            var sb = new StringBuilder();
            sb.Append("# Bölümler\n\n");
            sb.Append("Her bölüm beş zorluğuyla yan yana: Very Easy, Easy, Medium, Hard, Extreme (docs/DIFFICULTY.md). Resimler oyunun\n");
            sb.Append("motorsuz önizlemesi: tahta, açık kenarlar (sarı), slotlar ve tepsideki bütün kasalar. Mekanikli bölümlerin tek\n");
            sb.Append("tepsisi vardır (docs/CONTENT_PACK_100.md).\n\n");
            sb.Append("Yeniden çizmek için:\n\n```bash\ndotnet run --project Tools/dotnet/CubeHaul.LevelPack -- previews\n```\n");
            foreach (ThemeDefinition t in themes.Themes)
            {
                sb.Append("\n## ").Append(t.Name).Append("\n");
                for (int i = 0; i < t.LevelIds.Count; i++)
                {
                    string id = t.LevelIds[i];
                    string name = repo.Get(id)?.Name ?? id;
                    sb.Append("\n### ").Append(i + 1).Append(". ").Append(name).Append("\n\n");
                    sb.Append("![").Append(name).Append("](").Append(id).Append(".png)\n");
                }
            }
            return sb.ToString();
        }

        static string TiersDir => Path.Combine(Content, "Tiers");
        static string DifficultiesPath => onShelf ? ShelfDifficulties : Path.Combine(root, "Assets/_CubeHaul/Levels/difficulties.json");
        static string TiersLockPath => onShelf ? ShelfTiersLock : Path.Combine(root, "Assets/_CubeHaul/Levels/published-tiers.json");

        /// <summary>The win rate each difficulty aims at, and its band (Very Easy ≥ 0.9, Easy 0.75–0.95, … Extreme &lt; 0.35).</summary>
        static readonly double[] TierTarget = { 1.0, 0.85, 0.65, 0.45, 0.25 };
        static readonly double[] TierLow = { 0.9, 0.75, 0.55, 0.35, 0.0 };
        static readonly double[] TierHigh = { 1.0, 0.95, 0.75, 0.55, 0.35 };

        /// <summary>Whether a win rate is in a difficulty's band. The upper end belongs to the difficulty below, but for Very Easy's 1.</summary>
        static bool InTierBand(int tier, double rate) => rate >= TierLow[tier] && (tier == 0 ? rate <= TierHigh[tier] : rate < TierHigh[tier]);

        /// <summary>How much closer to its target a tray may turn out over 240 games than its own 24 say.</summary>
        const double FewGamesSlack = 0.05;

        /// <summary>
        /// What 240 games can be off by (one standard error at a win rate of a half). A tray this near an end of its band may
        /// well be outside it, and one within twice this of the difficulty below plays like it: such a tray is taken only
        /// when nothing better is found.
        /// </summary>
        const double LongGamesSlack = 0.03;

        /// <summary>Whether a win rate over 240 games, in the band, is clear of its ends and of the difficulty below.</summary>
        static bool ClearlyInTierBand(int tier, double rate, double below) =>
            (tier == DifficultyTiers.Count - 1 || rate >= TierLow[tier] + LongGamesSlack) &&
            (tier == 0 || (rate < TierHigh[tier] - LongGamesSlack && rate < below - 2 * LongGamesSlack));

        /// <summary>Settings tried for each difficulty, gentlest first: (open edges, shuffle, slots).</summary>
        static readonly (OpenEdges edges, double shuffle, int slots)[][] TierPresets =
        {
            new[] { (OpenEdges.All, 0.2, 5), (OpenEdges.All, 0.0, 5), (OpenEdges.Sides, 0.2, 5), (OpenEdges.All, 0.2, 6) },
            // The last ones, with fewer slots, only for small pictures that every careless player wins otherwise.
            new[] { (OpenEdges.All, 0.4, 5), (OpenEdges.All, 0.6, 5), (OpenEdges.Sides, 0.6, 5), (OpenEdges.All, 1.0, 5), (OpenEdges.Sides, 1.0, 5),
                (OpenEdges.All, 1.0, 4), (OpenEdges.Bottom, 0.6, 5), (OpenEdges.All, 0.2, 6),
                (OpenEdges.Bottom, 1.5, 4), (OpenEdges.Bottom, 1.5, 3), (OpenEdges.Bottom, 2.5, 3), (OpenEdges.Bottom, 2.5, 2), (OpenEdges.Bottom, 3.0, 1) },
            new[] { (OpenEdges.Sides, 1.0, 5), (OpenEdges.Bottom, 1.0, 5), (OpenEdges.Bottom, 1.5, 5), (OpenEdges.Sides, 1.5, 5), (OpenEdges.All, 1.0, 4),
                (OpenEdges.Bottom, 1.5, 4), (OpenEdges.Bottom, 2.0, 4), (OpenEdges.Bottom, 2.0, 3),
                (OpenEdges.Bottom, 3.0, 2), (OpenEdges.Bottom, 4.0, 2), (OpenEdges.Bottom, 5.0, 1) },
            new[] { (OpenEdges.Bottom, 1.5, 5), (OpenEdges.Bottom, 2.0, 5), (OpenEdges.Bottom, 2.0, 4), (OpenEdges.Bottom, 2.5, 4), (OpenEdges.Bottom, 2.5, 3),
                (OpenEdges.Bottom, 3.0, 3), (OpenEdges.Bottom, 3.0, 2), (OpenEdges.Bottom, 4.0, 2), (OpenEdges.Bottom, 5.0, 1), (OpenEdges.Bottom, 8.0, 1) },
            // Extreme's cell-by-cell background cannot be cleared from the bottom edge alone in big pictures: the sides first.
            new[] { (OpenEdges.Sides, 2.0, 5), (OpenEdges.Sides, 3.0, 5), (OpenEdges.Sides, 2.0, 4), (OpenEdges.Sides, 3.0, 4), (OpenEdges.All, 2.0, 4),
                (OpenEdges.All, 3.0, 4), (OpenEdges.All, 3.0, 3), (OpenEdges.Bottom, 2.5, 4), (OpenEdges.Bottom, 3.0, 3), (OpenEdges.Bottom, 3.0, 2),
                (OpenEdges.Bottom, 4.0, 2), (OpenEdges.Bottom, 5.0, 1), (OpenEdges.Bottom, 10.0, 1) },
        };

        /// <summary>
        /// Settings tried only when none of <see cref="TierPresets"/> gives a tray in the band, with seeds 1–48: busier
        /// shuffles for an Easy that the presets leave a walkover (a 48 x 48 picture padded with sky or ground), and an
        /// extra slot or none of the shuffle for a Very Easy that the presets leave below its band (a picture of many
        /// colours, padded to 48 x 48), and gentler ones for a Medium or a Hard that the presets leave out of reach (a
        /// picture of many colours no one wins from the bottom edge alone, which would leave no Extreme below it), or for an
        /// Extreme that not even a careful player wins with the presets. Levels whose
        /// difficulties were made before these keep them: they found one in the band without them.
        /// </summary>
        static readonly (OpenEdges edges, double shuffle, int slots)[][] TierFallback =
        {
            new[] { (OpenEdges.Sides, 0.0, 5), (OpenEdges.All, 0.0, 6), (OpenEdges.Sides, 0.2, 6), (OpenEdges.Sides, 0.0, 6) },
            new[] { (OpenEdges.All, 1.5, 5), (OpenEdges.Sides, 1.5, 5), (OpenEdges.All, 2.0, 5), (OpenEdges.Sides, 2.0, 5), (OpenEdges.Bottom, 1.0, 5) },
            new[] { (OpenEdges.All, 1.0, 5), (OpenEdges.Sides, 0.6, 5), (OpenEdges.All, 0.6, 5), (OpenEdges.Sides, 0.4, 5), (OpenEdges.All, 0.4, 5) },
            new[] { (OpenEdges.Sides, 1.0, 5), (OpenEdges.All, 1.0, 5), (OpenEdges.Bottom, 1.0, 5), (OpenEdges.Sides, 1.5, 5), (OpenEdges.All, 1.5, 5),
                    (OpenEdges.Sides, 2.0, 5), (OpenEdges.All, 2.0, 5), (OpenEdges.Sides, 0.6, 5), (OpenEdges.All, 0.6, 5) },
            new[] { (OpenEdges.All, 2.0, 5), (OpenEdges.All, 3.0, 5), (OpenEdges.Sides, 1.5, 5), (OpenEdges.All, 1.5, 5), (OpenEdges.Sides, 1.0, 5),
                    (OpenEdges.All, 1.0, 5), (OpenEdges.All, 2.0, 6), (OpenEdges.All, 3.0, 6), (OpenEdges.Sides, 2.0, 6) },
        };

        /// <summary>
        /// A last pass, only when <see cref="TierFallback"/> still gives no tray in the band (seeds 1–48): busier still
        /// and a slot fewer for a walkover's Easy, then a slot more for an Easy, a Medium or a Hard that even the gentlest of
        /// the others leave too hard. Difficulties made before it keep theirs: they found one in the band without it.
        /// </summary>
        static readonly (OpenEdges edges, double shuffle, int slots)[][] TierFallback2 =
        {
            new (OpenEdges, double, int)[0],
            new[] { (OpenEdges.All, 2.5, 5), (OpenEdges.Sides, 2.5, 5), (OpenEdges.All, 3.0, 5), (OpenEdges.Sides, 3.0, 5), (OpenEdges.Bottom, 1.5, 5),
                    (OpenEdges.Bottom, 2.0, 5), (OpenEdges.All, 1.0, 4), (OpenEdges.Sides, 1.0, 4),
                    (OpenEdges.Sides, 0.2, 6), (OpenEdges.Sides, 0.6, 6), (OpenEdges.All, 0.6, 6) },
            new[] { (OpenEdges.Sides, 0.6, 6), (OpenEdges.All, 0.6, 6), (OpenEdges.Sides, 1.0, 6), (OpenEdges.All, 1.0, 6), (OpenEdges.Sides, 0.2, 6) },
            new[] { (OpenEdges.Sides, 1.0, 6), (OpenEdges.All, 1.0, 6), (OpenEdges.Sides, 1.5, 6), (OpenEdges.All, 1.5, 6), (OpenEdges.Sides, 0.6, 6) },
            new (OpenEdges, double, int)[0],
        };

        /// <summary>
        /// Every level of the themes in five difficulties (docs/DIFFICULTY.md), each a file of its own in Content/Tiers:
        /// Very Easy is the level's picture, Easy to Extreme the picture with a busier background
        /// (<see cref="TierPictures"/>). Each tray is the closest to its difficulty's target win rate among the settings
        /// tried, strictly harder than the difficulty below: by the 24 games its file keeps, and by 240 others
        /// (<see cref="LongWinRate"/>), which choose it. Levels that have their five already are left as they are
        /// (with --check, each file must come out the same from its settings); --rebuild makes them all again (and the
        /// published-tiers lock with them: only before the difficulties ship).
        /// --redo id,id makes these levels' difficulties again (their picture changed on purpose, or a difficulty plays like
        /// another one): their tier-lock entries keep their place and take the new fingerprints. A level that finds no five
        /// new ones keeps those it had and is named at the end; the others are written all the same.
        /// --outside id,id does the same for levels whose background has to keep out of the object from now on
        /// (<see cref="DifficultyTiers.OutsideOnly"/>).
        /// With --shelf, all of this on the shelved levels.
        /// </summary>
        static int Tiers(bool check, bool rebuild, string[] redo, string[] outside)
        {
            DifficultyTiers before = ReadDifficulties(DifficultiesPath);
            bool OutsideOnly(string id) => before.OutsideOnly(id) || outside.Contains(id);
            redo = redo.Union(outside).ToArray();
            ThemeSet themes = ThemeSet.Read(File.ReadAllText(ThemesPath));
            LevelRepository repo = LevelRepository.LoadDirectory(Content).ThrowIfErrors();
            Directory.CreateDirectory(TiersDir);
            if (rebuild)
            {
                foreach (string f in Directory.GetFiles(TiersDir)) File.Delete(f);
                if (File.Exists(TiersLockPath)) File.Delete(TiersLockPath);
            }
            // --redo: these levels' difficulties are made again; their tier-lock entries keep their place and take the new
            // fingerprints.
            var old = new Dictionary<string, string>();
            foreach (string id in redo)
                foreach (string key in DifficultyTiers.Keys)
                    foreach (string f in new[] { id + "-" + key + LevelFiles.Extension, id + "-" + key + LevelFiles.Extension + ".meta" })
                    {
                        string path = Path.Combine(TiersDir, f);
                        if (!File.Exists(path)) continue;
                        old[path] = File.ReadAllText(path);
                        File.Delete(path);
                    }
            // The retired levels keep their difficulties (they are never made again: their files stay as published).
            // A level with mechanics has no difficulties: its rules sit on one picture and one checked tray (Task 60).
            var bases = themes.Themes.SelectMany(t => t.LevelIds.Select(id => (theme: t.ThemeId, id))).Where(b => repo.Get(b.id)?.HasMechanics != true)
                .Concat(themes.Retired.Select(id => (theme: ThemeLayout.UnassignedTheme, id))).ToList();
            var result = new System.Collections.Concurrent.ConcurrentDictionary<string, string[]>();
            var log = new System.Collections.Concurrent.ConcurrentDictionary<string, string>();
            int failures = 0;
            System.Threading.Tasks.Parallel.ForEach(bases, new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, b =>
            {
                LevelDefinition level = repo.Get(b.id);
                string[] ids = DifficultyTiers.Keys.Select(k => b.id + "-" + k).ToArray();
                if (ids.All(id => File.Exists(Path.Combine(TiersDir, id + LevelFiles.Extension))))
                {
                    result[b.id] = ids;
                    if (check)
                        foreach (string id in ids)
                        {
                            string text = File.ReadAllText(Path.Combine(TiersDir, id + LevelFiles.Extension));
                            if (LevelBaker.BakeFile(RemoveTray(text)).Text != text.Replace("\r\n", "\n"))
                            {
                                log[id] = "DIFFERS from what its settings give";
                                System.Threading.Interlocked.Increment(ref failures);
                            }
                        }
                    return;
                }
                var win = new double[DifficultyTiers.Count];
                var longWin = new double[DifficultyTiers.Count];
                var made = new LevelDefinition[DifficultyTiers.Count];
                for (int k = 0; k < DifficultyTiers.Count; k++)
                {
                    // Each harder than the one below it.
                    double upper = k > 0 ? win[k - 1] : 1.0001, longUpper = k > 0 ? longWin[k - 1] : 1.0001;
                    PictureDefinition picture = TierPictures.ForTier(level.Picture, k, b.id, OutsideOnly(b.id));
                    LevelDefinition best;
                    try
                    {
                        best = FindTray(k, ids[k], b.theme, level.Name, picture, upper, longUpper, out longWin[k]);
                    }
                    catch (InvalidOperationException e)
                    {
                        // The other levels go on; this one is named at the end, and nothing is written for it.
                        log[ids[k]] = e.Message;
                        System.Threading.Interlocked.Increment(ref failures);
                        return;
                    }
                    if (best == null)
                    {
                        log[ids[k]] = $"NO tray below {upper:0.00}";
                        System.Threading.Interlocked.Increment(ref failures);
                        return;
                    }
                    made[k] = best;
                    win[k] = best.DifficultyMetadata.WinRate;
                }
                for (int k = 0; k < ids.Length; k++)
                {
                    File.WriteAllText(Path.Combine(TiersDir, ids[k] + LevelFiles.Extension), LevelDefinitionWriter.ToJson(made[k]));
                    if (!onShelf) WriteMeta("Assets/_CubeHaul/Levels/Content/Tiers/" + ids[k] + LevelFiles.Extension);
                }
                result[b.id] = ids;
                log[b.id] = string.Join("  ", Enumerable.Range(0, DifficultyTiers.Count).Select(k =>
                    $"{DifficultyTiers.Names[k]} {longWin[k]:0.00} [{made[k].Picture.Palette.Length}c {made[k].Picture.CubeCount}q {OpenEdgesJson.ToJson(made[k].Edges)} s{made[k].SlotCount} x{made[k].Generation.Shuffle:0.#}]"));
            });
            foreach (var b in bases)
                if (log.TryGetValue(b.id, out string line)) Console.WriteLine($"{b.id}: {line}");
            foreach (var kv in log.Where(kv => !result.ContainsKey(kv.Key))) Console.Error.WriteLine($"{kv.Key}: {kv.Value}");
            foreach (string id in redo.Where(id => !result.ContainsKey(id)))
            {
                // Its five as they were, when it had them.
                string[] ids = DifficultyTiers.Keys.Select(k => id + "-" + k).ToArray();
                if (!bases.Any(b => b.id == id)) throw new FormatException($"no level \"{id}\" in the themes");
                if (!ids.All(t => old.ContainsKey(Path.Combine(TiersDir, t + LevelFiles.Extension)))) continue;
                foreach (KeyValuePair<string, string> f in old.Where(f => ids.Any(t => Path.GetFileName(f.Key).StartsWith(t + ".")))) File.WriteAllText(f.Key, f.Value);
                result[id] = ids;
            }
            if (bases.Any(b => !result.ContainsKey(b.id)) || (redo.Length == 0 && failures > 0)) return 1;

            DifficultyTiers set = DifficultyTiers.Of(bases.Select(b => new KeyValuePair<string, string[]>(b.id, result[b.id])), OutsideOnly);
            if (set.Problems.Count > 0) throw new FormatException("difficulties: " + string.Join("; ", set.Problems));
            File.WriteAllText(DifficultiesPath, DifficultyTiers.Write(set));

            // Their own lock, as the levels' (published difficulties never change).
            if (redo.Length > 0) Relock(TiersLockPath, redo.SelectMany(id => result[id]).Select(id => Path.Combine(TiersDir, id + LevelFiles.Extension)));
            if (onShelf)
            {
                // The new ones join the shelf's lock; the others' files were not touched (ShelfTests compares the ids).
                List<PublishedLevel> locked = ReadLock(TiersLockPath);
                var has = new HashSet<string>(locked.Select(p => p.LevelId), StringComparer.Ordinal);
                List<PublishedLevel> more = set.Levels.SelectMany(set.TiersOf).Where(id => !has.Contains(id)).AsParallel()
                    .Select(id => LevelDefinitionReader.Read(File.ReadAllText(Path.Combine(TiersDir, id + LevelFiles.Extension))).Level)
                    .Select(d => new PublishedLevel(d.LevelId, d.ThemeId, PublishedLevels.Fingerprint(d))).ToList();
                if (more.Count > 0) File.WriteAllText(TiersLockPath, PublishedLevels.Write(locked.Concat(more).OrderBy(p => p.LevelId, StringComparer.Ordinal).ToList()));
                Console.WriteLine($"LevelShelf/published-tiers.json: {more.Count} added");
                Console.WriteLine($"LevelShelf/difficulties.json: {set.Levels.Count} levels; {redo.Length} made again, {failures} without a tray");
                return failures > 0 ? 1 : 0;
            }
            WriteMeta("Assets/_CubeHaul/Levels/difficulties.json");
            LevelRepository tiers = LevelRepository.LoadDirectory(TiersDir).ThrowIfErrors();
            List<PublishedLevel> published = ReadLock(TiersLockPath);
            // Difficulty files are named after their level, so a new level's sort in among the old: compared by id.
            List<string> problems = PublishedLevels.Compare(published, PublishedLevels.InPublishedOrder(published, PublishedLevels.Of(tiers)), out List<PublishedLevel> added);
            if (problems.Count > 0) throw new FormatException("published-tiers.json: " + string.Join("; ", problems));
            File.WriteAllText(TiersLockPath, PublishedLevels.Write(published.Concat(added).OrderBy(p => p.LevelId, StringComparer.Ordinal).ToList()));
            WriteMeta("Assets/_CubeHaul/Levels/published-tiers.json");
            Console.WriteLine($"difficulties.json: {set.Levels.Count} levels; published-tiers.json: {added.Count} added");
            WriteLibrary();
            return failures > 0 ? 1 : 0;
        }

        /// <summary>
        /// The levels in these files were changed on purpose: their entries in a publish lock keep their places and take the
        /// new fingerprints.
        /// </summary>
        static void Relock(string lockPath, IEnumerable<string> files)
        {
            var now = files.Select(f => LevelDefinitionReader.Read(File.ReadAllText(f)).Level)
                .ToDictionary(d => d.LevelId, d => new PublishedLevel(d.LevelId, d.ThemeId, PublishedLevels.Fingerprint(d)));
            File.WriteAllText(lockPath, PublishedLevels.Write(ReadLock(lockPath).Select(p => now.TryGetValue(p.LevelId, out PublishedLevel n) ? n : p).ToList()));
        }

        /// <summary>
        /// Difficulties whose picture's colours are no longer what <see cref="TierPictures"/> gives (its choice of new colours
        /// or the level's own palette changed) take the new ones. The cells and the tray stay as they are, so the level
        /// plays the same; a difficulty whose cells are different too is only named: it has to be made again (--redo).
        /// </summary>
        static int Recolor()
        {
            ThemeSet themes = ReadThemes(ThemesPath);
            DifficultyTiers tiers = ReadDifficulties(DifficultiesPath);
            LevelRepository repo = LevelRepository.LoadDirectory(Content).ThrowIfErrors();
            var changed = new System.Collections.Concurrent.ConcurrentBag<string>();
            var other = new System.Collections.Concurrent.ConcurrentBag<string>();
            System.Threading.Tasks.Parallel.ForEach(themes.Themes.SelectMany(t => t.LevelIds).Where(id => tiers.TiersOf(id) != null), id =>
            {
                for (int k = 0; k < DifficultyTiers.Count; k++)
                {
                    string path = Path.Combine(TiersDir, tiers.TiersOf(id)[k] + LevelFiles.Extension);
                    LevelDefinition tier = LevelDefinitionReader.Read(File.ReadAllText(path)).Level;
                    PictureDefinition picture = TierPictures.ForTier(repo.Get(id).Picture, k, id, tiers.OutsideOnly(id));
                    if (!picture.Cells.SequenceEqual(tier.Picture.Cells) || picture.Palette.Length != tier.Picture.Palette.Length)
                    {
                        other.Add(id);
                        return;
                    }
                    if (picture.Palette.SequenceEqual(tier.Picture.Palette)) continue;
                    tier.Picture = picture;
                    string text = LevelDefinitionWriter.ToJson(tier);
                    if (LevelBaker.BakeFile(RemoveTray(text)).Text != text) throw new InvalidOperationException($"{tier.LevelId}: another tray from its settings");
                    File.WriteAllText(path, text);
                    changed.Add(tier.LevelId);
                }
            });
            if (changed.Count > 0) Relock(TiersLockPath, changed.Select(id => Path.Combine(TiersDir, id + LevelFiles.Extension)));
            foreach (string id in changed.OrderBy(x => x, StringComparer.Ordinal)) Console.WriteLine("recoloured: " + id);
            foreach (string id in other.Distinct().OrderBy(x => x, StringComparer.Ordinal)) Console.WriteLine("other cells, run --redo: " + id);
            Console.WriteLine($"{changed.Count} difficulties recoloured, {other.Distinct().Count()} levels to make again");
            return 0;
        }

        /// <summary>
        /// Levels whose source picture was changed on purpose: each is made again from its entry in LevelSources/*/pack.json and
        /// written over its file; its place in its theme and in the lock stays. The order of a theme's levels is their win
        /// rate, and other colours or cells give another tray: when the level's own settings no longer give the win rate it
        /// had, the seed (then the shuffle, the open edges, the slots) that does is looked for and written in the pack. Its
        /// difficulties are not made here (tiers --recolor or --redo). A level no settings give that win rate again is left as
        /// it was and named at the end; the others are written all the same. newTray: the tray must also be one that neither the
        /// level nor its other skin tones (emoji-…, emoji-…-t1 to -t5) have now: each tone is a puzzle of its own.
        /// </summary>
        static int Repaint(string[] ids, bool newTray)
        {
            var entries = new Dictionary<string, (LevelPackEntry entry, string pack)>();
            foreach (string pack in Directory.GetFiles(Path.Combine(root, "LevelSources"), "pack.json", SearchOption.AllDirectories))
                foreach (LevelPackEntry e in ReadPack(pack).Levels)
                    if (ids.Contains(e.LevelId)) entries[e.LevelId] = (e, pack);
            var files = Directory.GetFiles(Content, "*" + LevelFiles.Extension).ToDictionary(f => LevelIdOf(f), f => f);
            ThemeSet themes = ReadThemes(ThemesPath);
            foreach (string id in ids)
            {
                if (!entries.ContainsKey(id)) throw new FormatException($"no level \"{id}\" in LevelSources");
                if (!files.ContainsKey(id)) throw new FormatException($"no level file for \"{id}\"");
            }
            object gate = new object();
            var failed = new System.Collections.Concurrent.ConcurrentDictionary<string, string>();
            System.Threading.Tasks.Parallel.ForEach(ids, id =>
            {
                (LevelPackEntry e, string pack) = entries[id];
                double win = LevelDefinitionReader.Read(File.ReadAllText(files[id])).Level.DifficultyMetadata.WinRate;
                (int seed, double shuffle, OpenEdges edges, int slots) = (e.Seed, e.Shuffle, e.Edges, e.SlotCount);
                RgbaImage image = PngCodec.Decode(File.ReadAllBytes(Path.Combine(Path.GetDirectoryName(pack), e.Image)));
                PictureDefinition picture = Levels.Editing.LevelPack.Draft(e, image.Rgba, image.Width, image.Height, false).Picture;
                var finder = new TrayFinder(picture);
                static string TrayOf(LevelDefinition d) => string.Join("|", d.Tray.Columns.Select(c => string.Join(" ", c.Select(x => $"{x.Color}:{x.Count}"))));
                string family = Regex.Replace(id, "-t[1-5]$", "");
                var taken = new HashSet<string>(!newTray ? new string[0] : files.Keys.Where(k => Regex.Replace(k, "-t[1-5]$", "") == family)
                    .Select(k => TrayOf(LevelDefinitionReader.Read(File.ReadAllText(files[k])).Level)));
                LevelDraft Try(int n, double s, OpenEdges o, int slotCount)
                {
                    (e.Seed, e.Shuffle, e.Edges, e.SlotCount) = (n, s, o, slotCount);
                    GenerationOptions options = GenerationOptions.For(Levels.Editing.LevelPack.Draft(e, image.Rgba, image.Width, image.Height, false).ToDefinition());
                    if (finder.Build(options, out double quick) == null || Math.Abs(quick - win) >= 0.005) return null;
                    LevelDraft d = Make(e, pack, out List<string> problems);
                    return problems.Count == 0 && Math.Abs(d.Difficulty.WinRate - win) < 0.005 && !taken.Contains(TrayOf(d.ToDefinition())) && CarefulWinsAtBothSpeeds(d.ToDefinition()) ? d : null;
                }
                LevelDraft made = Try(seed, shuffle, edges, slots);
                // Thirty seeds of every setting first; a rare win rate (one game lost of 24) can take many more.
                foreach ((int from, int to) in new[] { (1, 30), (31, 300) })
                foreach (int slotCount in new[] { slots, 5, 6, 4 }.Distinct())
                foreach (OpenEdges o in new[] { edges, OpenEdges.All, OpenEdges.Sides, OpenEdges.Bottom }.Distinct())
                    foreach (double s in new[] { shuffle, 0.2, 0.6, 1, 1.5, 2, 3 }.Distinct())
                        for (int n = from; n <= to && made == null; n++) made = Try(n, s, o, slotCount);
                if (made == null)
                {
                    failed[id] = $"no settings give its win rate, {win:0.00}, again";
                    return;
                }
                File.WriteAllText(files[id], made.ToJson());
                LevelDefinition now = made.ToDefinition();
                WritePicture(Path.Combine(PreviewDir, id + ".png"), LevelPreview.Render(now, themes.Themes.First(t => t.LevelIds.Contains(id)).Visual?.BoardColor.ToString()));
                lock (gate)
                {
                    string text = File.ReadAllText(pack);
                    string Set(string entry, string key, string value) => Regex.Replace(entry, $"(\"{key}\": )(\"[^\"]*\"|[-0-9.]+)", m => m.Groups[1].Value + value);
                    string next = Regex.Replace(text, @"\{""levelId"": """ + id + @"""[^{}]*\}", m =>
                    {
                        string entry = m.Value;
                        if (e.Seed != seed) entry = Set(entry, "seed", e.Seed.ToString(CultureInfo.InvariantCulture));
                        if (e.Shuffle != shuffle) entry = Set(entry, "shuffle", e.Shuffle.ToString("0.0##", CultureInfo.InvariantCulture));
                        if (e.Edges != edges) entry = Set(entry, "edges", "\"" + OpenEdgesJson.ToJson(e.Edges) + "\"");
                        if (e.SlotCount != slots) entry = Set(entry, "slotCount", e.SlotCount.ToString(CultureInfo.InvariantCulture));
                        return entry;
                    });
                    if (next != text) File.WriteAllText(pack, next);
                    Console.WriteLine($"{id}: win {win:0.00}, seed {seed} -> {e.Seed}, shuffle {shuffle} -> {e.Shuffle}, edges {edges} -> {e.Edges}, slots {slots} -> {e.SlotCount}");
                }
            });
            Relock(LockPath, ids.Where(id => !failed.ContainsKey(id)).Select(id => files[id]));
            foreach (KeyValuePair<string, string> f in failed.OrderBy(f => f.Key, StringComparer.Ordinal)) Console.Error.WriteLine($"{f.Key}: {f.Value}");
            return failed.Count > 0 ? 1 : 0;
        }

        /// <summary>The level id in a level file's name ("level-0012-fish.level.json").</summary>
        static string LevelIdOf(string file) => Regex.Replace(Path.GetFileName(file), @"^level-\d+-|\.level\.json$", "");

        /// <summary>
        /// The shelved levels' pictures again: docs/levels (the five difficulties side by side) and docs/level-pack (the level
        /// as it is), of the levels named or of all. Only pictures that look different are written.
        /// </summary>
        static int ShelfPreviews(string[] ids)
        {
            ThemeSet themes = ReadThemes(ThemesPath);
            DifficultyTiers tiers = ReadDifficulties(DifficultiesPath);
            var files = Directory.GetFiles(Content, "*" + LevelFiles.Extension).ToDictionary(f => LevelIdOf(f), f => f);
            var wanted = new HashSet<string>(ids);
            int written = 0, looked = 0;
            LevelDefinition Read(string path) => LevelDefinitionReader.Read(File.ReadAllText(path)).Level;
            System.Threading.Tasks.Parallel.ForEach(themes.Themes.SelectMany(t => t.LevelIds.Select(id => (theme: t, id))).Where(b => wanted.Count == 0 || wanted.Contains(b.id)), b =>
            {
                string board = b.theme.Visual?.BoardColor.ToString();
                LevelDefinition[] five = tiers.TiersOf(b.id).Select(id => Read(Path.Combine(TiersDir, id + LevelFiles.Extension))).ToArray();
                if (WritePicture(Path.Combine(SheetsDir, b.id + ".png"), LevelPreview.Sheet(five, DifficultyTiers.Names, board))) System.Threading.Interlocked.Increment(ref written);
                if (WritePicture(Path.Combine(PreviewDir, b.id + ".png"), LevelPreview.Render(Read(files[b.id]), board))) System.Threading.Interlocked.Increment(ref written);
                System.Threading.Interlocked.Increment(ref looked);
            });
            Console.WriteLine($"LevelShelf/docs: {looked} levels, {written} pictures written");
            return 0;
        }

        /// <summary>Whether the file is a picture with these very pixels (however it is packed).</summary>
        static bool Shows(string path, RgbaImage image)
        {
            if (!File.Exists(path)) return false;
            RgbaImage there = PngCodec.Decode(File.ReadAllBytes(path));
            return there.Width == image.Width && there.Height == image.Height && there.Rgba.AsSpan().SequenceEqual(image.Rgba);
        }

        /// <summary>Writes a picture, unless the file there shows the same already.</summary>
        static bool WritePicture(string path, RgbaImage image)
        {
            if (Shows(path, image)) return false;
            File.WriteAllBytes(path, SmallPng.Encode(image));
            return true;
        }

        /// <summary>
        /// The tray for a difficulty of a picture: the closest to its target win rate among the settings tried, harder than
        /// the difficulty below (<paramref name="upper"/>, <paramref name="longUpper"/>), one a careful player wins. Null
        /// when there is none. <paramref name="winRate"/>: over 480 games, which choose it.
        /// </summary>
        static LevelDefinition FindTray(int k, string id, string themeId, string name, PictureDefinition picture, double upper, double longUpper, out double winRate)
        {
            var finder = new TrayFinder(picture);
            LevelDraft Draft((OpenEdges edges, double shuffle, int slots) preset, int seed)
            {
                LevelDraft d = LevelDraft.FromDefinition(new LevelDefinition
                {
                    LevelId = id,
                    ThemeId = themeId,
                    Name = name,
                    Picture = picture.DeepCopy(),
                    Edges = preset.edges,
                    SlotCount = preset.slots,
                });
                d.Shuffle = preset.shuffle;
                d.Seed = seed;
                d.TargetWinRate = Math.Max(TierLow[k], Math.Min(TierHigh[k], TierTarget[k]));
                return d;
            }
            var built = new Dictionary<((OpenEdges, double, int), int), (LevelDefinition level, double few)>();
            var lost = new HashSet<((OpenEdges, double, int), int)>();
            while (true)
            {
                LevelDefinition best = null;
                ((OpenEdges, double, int) preset, int seed) bestKey = default;
                double bestScore = double.PositiveInfinity, bestRate = 0;
                // Seeds 1–12 first; only when none of them gives a tray clearly in the band, 13–48 as well (a level whose
                // difficulties were made before this second pass keeps them: it found one in the first).
                // Then, only when still none is, the fallback settings with seeds 1–48, and then the last ones.
                for (int pass = 0; pass < 4 && (pass == 0 || bestScore >= 1); pass++)
                foreach ((OpenEdges, double, int) preset in pass < 2 ? TierPresets[k] : pass == 2 ? TierFallback[k] : TierFallback2[k])
                {
                    for (int seed = pass == 1 ? 13 : 1; seed <= (pass == 0 ? 12 : 48); seed++)
                    {
                        var key = (preset, seed);
                        if (!built.TryGetValue(key, out (LevelDefinition level, double few) t))
                        {
                            t.level = Draft(preset, seed).ForGenerator();
                            t.level.Tray = finder.Build(GenerationOptions.For(t.level), out t.few);
                            built[key] = t;
                        }
                        double few = t.few;
                        if (t.level.Tray == null || !(few < upper)) continue;
                        // Picked by its 24 games alone, a tray is often just a lucky one: many a Hard was won as rarely as
                        // an Extreme. Those only say which trays are near enough to be worth 240 more, which decide.
                        bool inBand = InTierBand(k, few);
                        if (Math.Abs(few - TierTarget[k]) + (inBand ? 0 : 10) - FewGamesSlack >= bestScore) continue;
                        double Score(double rate) => Math.Abs(rate - TierTarget[k]) +
                            (!inBand || !InTierBand(k, rate) ? 10 : !ClearlyInTierBand(k, rate, longUpper) ? 1 : 0);
                        bool Better(double rate) => rate < longUpper && Score(rate) < bestScore;
                        // Its games stop as soon as it cannot end better than the best so far (-1).
                        double first = finder.WinRate(t.level.Tray, t.level.Edges, t.level.SlotCount, LongGames, LongSeed, Better);
                        if (first < 0) continue;
                        // The best of many trays is a lucky one again, if less so: 240 others, and all of them count.
                        double w = finder.WinRate(t.level.Tray, t.level.Edges, t.level.SlotCount, LongGames, OtherSeed, rate => Better((first + rate) / 2));
                        if (w < 0) continue;
                        w = (first + w) / 2;
                        if (!lost.Contains(key))
                        {
                            bestScore = Score(w);
                            bestRate = w;
                            best = t.level;
                            bestKey = key;
                        }
                        if (Score(w) < 0.05) break;
                    }
                    if (bestScore < 0.05) break;
                }
                winRate = bestRate;
                if (best == null) return null;
                // Only a tray a careful player wins in the game's session (trucks' timing, no booster): else look again.
                if (!CarefulWins(best))
                {
                    lost.Add(bestKey);
                    continue;
                }
                // Written as the game's own code makes and measures it, which must be the same.
                LevelDraft d = Draft(bestKey.preset, bestKey.seed);
                d.Generate();
                List<string> problems = d.Problems();
                if (problems.Count > 0) throw new InvalidOperationException($"{id}: {string.Join("; ", problems)}");
                LevelDefinition made = d.ToDefinition();
                const int sample = 24;
                if (!TrayFinder.Same(made.Tray, best.Tray) || made.DifficultyMetadata.WinRate != built[bestKey].few ||
                    RandomPlayer.WinRate(made, sample, LongSeed) != finder.WinRate(best.Tray, best.Edges, best.SlotCount, sample, LongSeed, _ => true))
                    throw new InvalidOperationException($"{id}: the fast games are not the game's");
                return made;
            }
        }

        /// <summary>Whether CarefulPlayer wins the level in a game session at speed 3, without the booster.</summary>
        static bool CarefulWins(LevelDefinition level)
        {
            var s = CubeHaul.Gameplay.Session.GameSession.For(level);
            s.SetSpeed(3);
            return CubeHaul.Gameplay.Session.CarefulPlayer.Play(s, 1 / 60.0) == GameStatus.Won && s.TrucksOut == 0 && !s.SlotBoostUsed;
        }

        /// <summary>A level file's text without its baked tray, to bake again from its settings.</summary>
        static string RemoveTray(string text)
        {
            LevelReadResult r = LevelDefinitionReader.Read(text);
            LevelDefinition d = r.Level;
            d.Tray = null;
            d.DifficultyMetadata = null;
            return LevelDefinitionWriter.ToJson(d);
        }

        // ---- The shelf: themes kept out of the game (docs/LEVEL_PACK.md §6) ----

        static string Shelf => Path.Combine(root, "LevelShelf");
        static string ShelfContent => Path.Combine(Shelf, "Content");
        static string ShelfTiers => Path.Combine(ShelfContent, "Tiers");
        static string ShelfThemes => Path.Combine(Shelf, "themes.json");
        static string ShelfDifficulties => Path.Combine(Shelf, "difficulties.json");
        static string ShelfLock => Path.Combine(Shelf, "published-levels.json");
        static string ShelfTiersLock => Path.Combine(Shelf, "published-tiers.json");

        static IEnumerable<string> FileNamesIn(string content) =>
            Directory.Exists(content) ? Directory.GetFiles(content, "*" + LevelFiles.Extension).Select(Path.GetFileName) : Enumerable.Empty<string>();

        static ThemeSet ReadThemes(string path) => File.Exists(path) ? ThemeSet.Read(File.ReadAllText(path)) : ThemeSet.Of();
        static DifficultyTiers ReadDifficulties(string path) => File.Exists(path) ? DifficultyTiers.Read(File.ReadAllText(path)) : DifficultyTiers.Of(new KeyValuePair<string, string[]>[0]);
        static List<PublishedLevel> ReadLock(string path) => File.Exists(path) ? PublishedLevels.Read(File.ReadAllText(path)) : new List<PublishedLevel>();

        /// <summary>
        /// Moves whole themes between the game and the shelf (LevelShelf/, outside Assets so Unity neither imports nor
        /// tests them): the levels' files (by their names, which they keep), their five difficulties' files, the theme in
        /// themes.json, the levels' difficulties.json entries, their entries in both publish locks, and their pictures
        /// in docs/levels and docs/level-pack. A theme brought back goes after the game's themes; its files get their
        /// .meta again (the same GUIDs: they come from the path), the locks take their entries back in file order, and
        /// LevelLibrary.asset lists them again. Nothing is rebaked or changed.
        /// </summary>
        static int Shelve(bool toShelf, string[] themeIds)
        {
            ThemeSet game = ReadThemes(ThemesPath), shelf = ReadThemes(ShelfThemes);
            ThemeSet from = toShelf ? game : shelf, to = toShelf ? shelf : game;
            var moving = themeIds.Select(id => from.Find(id) ?? throw new FormatException($"no theme \"{id}\" {(toShelf ? "in the game" : "on the shelf")}")).ToList();
            if (toShelf && moving.Count >= game.Themes.Count) throw new FormatException("the game keeps at least one theme");
            DifficultyTiers gameTiers = ReadDifficulties(DifficultiesPath), shelfTiers = ReadDifficulties(ShelfDifficulties);
            DifficultyTiers fromTiers = toShelf ? gameTiers : shelfTiers;
            string fromContent = toShelf ? Content : ShelfContent, toContent = toShelf ? ShelfContent : Content;
            string fromTierDir = toShelf ? TiersDir : ShelfTiers, toTierDir = toShelf ? ShelfTiers : TiersDir;
            Directory.CreateDirectory(toTierDir);
            var fileOf = Directory.GetFiles(fromContent, "*" + LevelFiles.Extension)
                .ToDictionary(f => LevelDefinitionReader.Read(File.ReadAllText(f)).Level.LevelId, f => f);
            var levelIds = moving.SelectMany(t => t.LevelIds).ToList();
            var tierIds = levelIds.SelectMany(id => fromTiers.TiersOf(id) ?? new string[0]).ToList();

            void Move(string fromFile, string toDir)
            {
                string toFile = Path.Combine(toDir, Path.GetFileName(fromFile));
                File.Move(fromFile, toFile, true);
                if (File.Exists(fromFile + ".meta")) File.Delete(fromFile + ".meta");
                if (!toShelf) WriteMeta(Path.GetRelativePath(root, toFile).Replace('\\', '/'));
            }
            foreach (string id in levelIds)
                Move(fileOf.TryGetValue(id, out string f) ? f : throw new FormatException($"no level file for \"{id}\""), toContent);
            foreach (string id in tierIds)
                Move(Path.Combine(fromTierDir, id + LevelFiles.Extension), toTierDir);
            foreach (string pictures in new[] { "docs/levels", "docs/level-pack" })
            {
                string inGame = Path.Combine(root, pictures), onShelf = Path.Combine(Shelf, pictures);
                Directory.CreateDirectory(toShelf ? onShelf : inGame);
                foreach (string id in levelIds)
                {
                    string png = Path.Combine(toShelf ? inGame : onShelf, id + ".png");
                    if (File.Exists(png)) File.Move(png, Path.Combine(toShelf ? onShelf : inGame, id + ".png"), true);
                }
            }

            // Themes: out of one list, onto the end of the other.
            ThemeSet Without(ThemeSet set) => ThemeSet.Of(set.Themes.Where(t => !moving.Any(m => m.ThemeId == t.ThemeId)).ToArray()).WithRetired(set.Retired);
            ThemeSet With(ThemeSet set) => ThemeSet.Of(set.Themes.Concat(moving).ToArray()).WithRetired(set.Retired);
            ThemeSet newFrom = Without(from), newTo = With(to);
            File.WriteAllText(toShelf ? ThemesPath : ShelfThemes, ThemeSet.Write(newFrom));
            File.WriteAllText(toShelf ? ShelfThemes : ThemesPath, ThemeSet.Write(newTo));

            // Difficulties: each file lists its own themes' levels, in their themes' order.
            var all = gameTiers.Levels.Concat(shelfTiers.Levels).Distinct().ToDictionary(id => id, id => (gameTiers.TiersOf(id) ?? shelfTiers.TiersOf(id)).ToArray());
            DifficultyTiers For(ThemeSet set) => DifficultyTiers.Of(set.Themes.SelectMany(t => t.LevelIds).Concat(set.Retired).Where(all.ContainsKey).Select(id => new KeyValuePair<string, string[]>(id, all[id])),
                id => gameTiers.OutsideOnly(id) || shelfTiers.OutsideOnly(id));
            ThemeSet newGame = toShelf ? newFrom : newTo, newShelf = toShelf ? newTo : newFrom;
            File.WriteAllText(DifficultiesPath, DifficultyTiers.Write(For(newGame)));
            File.WriteAllText(ShelfDifficulties, DifficultyTiers.Write(For(newShelf)));

            // Locks: the entries follow their levels. The game's level lock stays in file order (it is compared place by
            // place); the difficulties' lock is compared by id.
            var levelSet = new HashSet<string>(levelIds);
            var tierSet = new HashSet<string>(tierIds);
            List<PublishedLevel> gameLock = ReadLock(LockPath), shelfLock = ReadLock(ShelfLock);
            List<PublishedLevel> gameTierLock = ReadLock(TiersLockPath), shelfTierLock = ReadLock(ShelfTiersLock);
            List<PublishedLevel> fromLock = toShelf ? gameLock : shelfLock, toLock = toShelf ? shelfLock : gameLock;
            List<PublishedLevel> fromTierLock = toShelf ? gameTierLock : shelfTierLock, toTierLock = toShelf ? shelfTierLock : gameTierLock;
            toLock.AddRange(fromLock.Where(p => levelSet.Contains(p.LevelId)));
            fromLock.RemoveAll(p => levelSet.Contains(p.LevelId));
            toTierLock.AddRange(fromTierLock.Where(p => tierSet.Contains(p.LevelId)));
            fromTierLock.RemoveAll(p => tierSet.Contains(p.LevelId));
            List<PublishedLevel> InFileOrder(List<PublishedLevel> list, string dir)
            {
                var name = Directory.GetFiles(dir, "*" + LevelFiles.Extension).ToDictionary(f => LevelDefinitionReader.Read(File.ReadAllText(f)).Level.LevelId, Path.GetFileName);
                return list.OrderBy(p => name.TryGetValue(p.LevelId, out string n) ? n : "~" + p.LevelId, LevelFileOrder.Instance).ToList();
            }
            File.WriteAllText(LockPath, PublishedLevels.Write(InFileOrder(gameLock, Content)));
            File.WriteAllText(ShelfLock, PublishedLevels.Write(InFileOrder(shelfLock, ShelfContent)));
            // The difficulties' lock is compared by id, so it is kept in id order: the same file however themes move.
            File.WriteAllText(TiersLockPath, PublishedLevels.Write(gameTierLock.OrderBy(p => p.LevelId, StringComparer.Ordinal).ToList()));
            File.WriteAllText(ShelfTiersLock, PublishedLevels.Write(shelfTierLock.OrderBy(p => p.LevelId, StringComparer.Ordinal).ToList()));

            WriteLibrary();
            Console.WriteLine($"{(toShelf ? "shelved" : "brought back")}: {string.Join(", ", moving.Select(t => $"{t.ThemeId} ({t.LevelIds.Count} levels)"))}; " +
                              $"{levelIds.Count} level files and {tierIds.Count} difficulty files moved");
            Console.WriteLine($"the game: {string.Join(", ", newGame.Themes.Select(t => t.ThemeId))}; the shelf: {string.Join(", ", newShelf.Themes.Select(t => t.ThemeId))}");
            return Previews(false);
        }

        /// <summary>LevelLibrary.asset: every level file in file order, the difficulties' files, the difficulties file.</summary>
        static void WriteLibrary()
        {
            string library = File.ReadAllText(LibraryPath);
            string Ref(string path) => $"{{fileID: 4900000, guid: {Guid(path + ".meta")}, type: 3}}";
            IEnumerable<string> Files(string dir) => Directory.GetFiles(dir, "*" + LevelFiles.Extension).OrderBy(f => Path.GetFileName(f), LevelFileOrder.Instance);
            string levels = string.Concat(Files(Content).Select(f => $"  - {Ref(f)}\n"));
            library = Regex.Replace(library, @"  levels:\n(  - \{fileID: 4900000, guid: [0-9a-f]{32}, type: 3\}\n)*", "  levels:\n" + levels);
            library = Regex.Replace(library, @"  tierLevels:\n(  - \{fileID: 4900000, guid: [0-9a-f]{32}, type: 3\}\n)*", "");
            library = Regex.Replace(library, @"  difficulties: \{[^\n]*\}\n", "");
            string tiers = Directory.Exists(TiersDir) ? string.Concat(Files(TiersDir).Select(f => $"  - {Ref(f)}\n")) : "";
            if (!library.EndsWith("\n")) library += "\n";
            library += "  tierLevels:\n" + tiers;
            if (File.Exists(DifficultiesPath)) library += $"  difficulties: {Ref(DifficultiesPath)}\n";
            File.WriteAllText(LibraryPath, library);
        }

        /// <summary>A .meta as Tools/unity/metas.mjs writes it (GUID from the path), unless one exists.</summary>
        static void WriteMeta(string assetPath)
        {
            string meta = Path.Combine(root, assetPath + ".meta");
            if (File.Exists(meta)) return;
            string guid = Convert.ToHexString(MD5.HashData(Encoding.UTF8.GetBytes("CubeHaul3D:" + assetPath))).ToLowerInvariant();
            File.WriteAllText(meta, $"fileFormatVersion: 2\nguid: {guid}\nTextScriptImporter:\n  externalObjects: {{}}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n");
        }

        static string Guid(string metaPath) => Regex.Match(File.ReadAllText(metaPath), @"guid: ([0-9a-f]{32})").Groups[1].Value;
    }
}
