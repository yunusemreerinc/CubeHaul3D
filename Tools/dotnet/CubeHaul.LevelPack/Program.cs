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
    static class Program
    {
        static string root;
        static string Content => Path.Combine(root, "Assets/_CubeHaul/Levels/Content");
        static string ThemesPath => Path.Combine(root, "Assets/_CubeHaul/Levels/themes.json");
        static string LockPath => Path.Combine(root, "Assets/_CubeHaul/Levels/published-levels.json");
        static string LibraryPath => Path.Combine(root, "Assets/_CubeHaul/Levels/LevelLibrary.asset");
        static string PreviewDir => Path.Combine(root, "docs/level-pack");

        static int Main(string[] args)
        {
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
            root = FindRoot();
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
                        return Tiers(args.Contains("--check"));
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
            Console.Error.WriteLine("usage: build [pack.json] [--replace] | tiers [--check] | tune <levelId> [firstSeed] [count] [pack.json]");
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
            var files = Directory.GetFiles(Content, "*" + LevelFiles.Extension).Select(Path.GetFileName).OrderBy(f => f, StringComparer.Ordinal).ToList();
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
            {
                if (themes.Find(e.ThemeId) == null) throw new FormatException($"{e.LevelId}: theme \"{e.ThemeId}\" is not in themes.json");
                LevelDraft d = Make(e, packPath, out List<string> problems);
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
                string name = LevelFiles.NextFileName(files, e.LevelId);
                File.WriteAllText(Path.Combine(Content, name), json);
                WriteMeta("Assets/_CubeHaul/Levels/Content/" + name);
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
            File.WriteAllText(ThemesPath, ThemeSet.Write(ThemeSet.Of(defs.ToArray())));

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
            if (added.Count > 0) File.WriteAllText(LockPath, PublishedLevels.Write(published.Concat(added).ToList()));
            Console.WriteLine($"published-levels.json: {added.Count} added");

            // 4. LevelLibrary.asset lists every level file, in file order (as CubeHaul > Setup builds it).
            WriteLibrary();

            // 5. Previews.
            Directory.CreateDirectory(PreviewDir);
            foreach (LevelPackEntry e in pack.Levels)
            {
                string board = themes.Find(e.ThemeId)?.Visual?.BoardColor.ToString();
                File.WriteAllBytes(Path.Combine(PreviewDir, e.LevelId + ".png"), PngCodec.Encode(LevelPreview.Render(repo.Get(e.LevelId), board)));
            }
            Console.WriteLine($"previews: {pack.Levels.Count} in docs/level-pack");
            return 0;
        }

        static string TiersDir => Path.Combine(Content, "Tiers");
        static string DifficultiesPath => Path.Combine(root, "Assets/_CubeHaul/Levels/difficulties.json");
        static string TiersLockPath => Path.Combine(root, "Assets/_CubeHaul/Levels/published-tiers.json");

        /// <summary>The win rate each difficulty aims at, and the band its label wants (Easy ≥ 0.9, … Extreme &lt; 0.45).</summary>
        static readonly double[] TierTarget = { 1.0, 0.75, 0.55, 0.35 };
        static readonly double[] TierLow = { 0.9, 0.65, 0.45, 0.0 };
        static readonly double[] TierHigh = { 1.0, 0.9, 0.65, 0.45 };

        /// <summary>Settings tried for each difficulty, gentlest first: (open edges, shuffle, slots).</summary>
        static readonly (OpenEdges edges, double shuffle, int slots)[][] TierPresets =
        {
            new[] { (OpenEdges.All, 0.2, 5), (OpenEdges.All, 0.0, 5), (OpenEdges.Sides, 0.2, 5), (OpenEdges.All, 0.2, 6) },
            // The last ones, with fewer slots, only for small pictures that every careless player wins otherwise.
            new[] { (OpenEdges.All, 0.6, 5), (OpenEdges.Sides, 1.0, 5), (OpenEdges.Bottom, 1.0, 5), (OpenEdges.All, 1.0, 4), (OpenEdges.Bottom, 0.6, 5), (OpenEdges.All, 0.2, 6),
                (OpenEdges.Bottom, 1.5, 4), (OpenEdges.Bottom, 1.5, 3), (OpenEdges.Bottom, 2.5, 3), (OpenEdges.Bottom, 2.5, 2),
                (OpenEdges.Bottom, 3.0, 1), (OpenEdges.Bottom, 5.0, 1) },
            new[] { (OpenEdges.Sides, 1.0, 5), (OpenEdges.Bottom, 1.5, 5), (OpenEdges.Bottom, 1.5, 4), (OpenEdges.Bottom, 2.0, 4), (OpenEdges.Bottom, 2.0, 3),
                (OpenEdges.Bottom, 3.0, 2), (OpenEdges.Bottom, 4.0, 2), (OpenEdges.Bottom, 5.0, 1), (OpenEdges.Bottom, 8.0, 1) },
            new[] { (OpenEdges.Bottom, 2.0, 5), (OpenEdges.Bottom, 2.0, 4), (OpenEdges.Bottom, 2.5, 4), (OpenEdges.Bottom, 2.5, 3), (OpenEdges.Bottom, 3.0, 3),
                (OpenEdges.Bottom, 3.0, 2), (OpenEdges.Bottom, 4.0, 2), (OpenEdges.Bottom, 5.0, 1), (OpenEdges.Bottom, 10.0, 1) },
        };

        static int TierOfLabel(DifficultyLabel label) =>
            label == DifficultyLabel.Easy ? 0 : label == DifficultyLabel.Medium ? 1 : label == DifficultyLabel.Hard ? 2 : 3;

        /// <summary>
        /// Every level of the themes in four difficulties (docs/DIFFICULTY.md). The level's own file stays as the
        /// difficulty its label names; the three others are made from the same picture, each the closest to its target
        /// win rate among the settings tried, strictly easier than the next one up. Levels that have their four already
        /// are left as they are (with --check, their files must come out the same from their settings).
        /// </summary>
        static int Tiers(bool check)
        {
            ThemeSet themes = ThemeSet.Read(File.ReadAllText(ThemesPath));
            LevelRepository repo = LevelRepository.LoadDirectory(Content).ThrowIfErrors();
            Directory.CreateDirectory(TiersDir);
            DifficultyTiers known = File.Exists(DifficultiesPath) ? DifficultyTiers.Read(File.ReadAllText(DifficultiesPath)) : DifficultyTiers.Of(new KeyValuePair<string, string[]>[0]);
            var bases = themes.Themes.SelectMany(t => t.LevelIds.Select(id => (theme: t.ThemeId, id))).ToList();
            var result = new System.Collections.Concurrent.ConcurrentDictionary<string, string[]>();
            var log = new System.Collections.Concurrent.ConcurrentDictionary<string, string>();
            int failures = 0;
            System.Threading.Tasks.Parallel.ForEach(bases, new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, b =>
            {
                LevelDefinition level = repo.Get(b.id);
                int own = TierOfLabel(level.DifficultyMetadata.Label);
                // Its four already made: from difficulties.json, else the files a run before wrote (fish-medium, …).
                IReadOnlyList<string> have = known.TiersOf(b.id) ??
                    Enumerable.Range(0, DifficultyTiers.Count).Select(k => k == own ? b.id : b.id + "-" + DifficultyTiers.Keys[k]).ToArray();
                if (have != null && have.All(id => id == b.id || File.Exists(Path.Combine(TiersDir, id + LevelFiles.Extension))))
                {
                    result[b.id] = have.ToArray();
                    if (check)
                        foreach (string id in have.Where(x => x != b.id))
                        {
                            string text = File.ReadAllText(Path.Combine(TiersDir, id + LevelFiles.Extension));
                            BakeFileResult again = LevelBaker.BakeFile(RemoveTray(text));
                            if (again.Text != text.Replace("\r\n", "\n")) { log[id] = "DIFFERS from what its settings give"; System.Threading.Interlocked.Increment(ref failures); }
                        }
                    return;
                }
                var win = new double[DifficultyTiers.Count];
                var made = new LevelDefinition[DifficultyTiers.Count];
                win[own] = level.DifficultyMetadata.WinRate;
                // Outward from the level's own difficulty, so each is fitted against the one already made next to it.
                var order = Enumerable.Range(0, own).Reverse().Concat(Enumerable.Range(own + 1, DifficultyTiers.Count - own - 1));
                foreach (int k in order)
                {
                    // The bound from the neighbour already fixed: easier ones must win more than the one above them, harder less.
                    double upper = k > own ? win[k - 1] : 1.0001, lower = k < own ? win[k + 1] : -0.0001;
                    LevelDefinition best = null;
                    double bestScore = double.PositiveInfinity;
                    foreach ((OpenEdges edges, double shuffle, int slots) in TierPresets[k])
                    {
                        for (int seed = 1; seed <= 12; seed++)
                        {
                            LevelDraft d = LevelDraft.FromDefinition(level);
                            d.LevelId = b.id + "-" + DifficultyTiers.Keys[k];
                            d.ThemeId = b.theme;
                            d.Edges = edges;
                            d.SlotCount = slots;
                            d.Shuffle = shuffle;
                            d.Seed = seed;
                            d.TargetWinRate = Math.Max(TierLow[k], Math.Min(TierHigh[k], TierTarget[k]));
                            d.Generate();
                            if (d.Problems().Count > 0) continue;
                            double w = d.Difficulty.WinRate;
                            if (!(w < upper && w > lower)) continue;
                            bool inBand = w >= TierLow[k] && (k == 0 ? w <= TierHigh[k] : w < TierHigh[k]);
                            double score = Math.Abs(w - TierTarget[k]) + (inBand ? 0 : 10);
                            if (score < bestScore)
                            {
                                bestScore = score;
                                best = d.ToDefinition();
                            }
                            if (inBand && Math.Abs(w - TierTarget[k]) < 0.05) break;
                        }
                        if (bestScore < 0.05) break;
                    }
                    if (best == null)
                    {
                        log[b.id + "-" + DifficultyTiers.Keys[k]] = $"NO tray between {lower:0.00} and {upper:0.00}";
                        System.Threading.Interlocked.Increment(ref failures);
                        return;
                    }
                    made[k] = best;
                    win[k] = best.DifficultyMetadata.WinRate;
                }
                var ids = new string[DifficultyTiers.Count];
                for (int k = 0; k < ids.Length; k++)
                {
                    if (k == own)
                    {
                        ids[k] = b.id;
                        continue;
                    }
                    ids[k] = made[k].LevelId;
                    File.WriteAllText(Path.Combine(TiersDir, ids[k] + LevelFiles.Extension), LevelDefinitionWriter.ToJson(made[k]));
                    WriteMeta("Assets/_CubeHaul/Levels/Content/Tiers/" + ids[k] + LevelFiles.Extension);
                }
                result[b.id] = ids;
                log[b.id] = string.Join("  ", Enumerable.Range(0, DifficultyTiers.Count).Select(k =>
                    $"{DifficultyTiers.Names[k]} {win[k]:0.00}{(k == own ? "*" : "")} {(made[k] != null ? $"[{OpenEdgesJson.ToJson(made[k].Edges)} s{made[k].SlotCount} x{made[k].Generation.Shuffle:0.#}]" : "")}"));
            });
            foreach (var b in bases)
                if (log.TryGetValue(b.id, out string line)) Console.WriteLine($"{b.id}: {line}");
            foreach (var kv in log.Where(kv => kv.Value.StartsWith("NO") || kv.Value.StartsWith("DIFFERS"))) Console.Error.WriteLine($"{kv.Key}: {kv.Value}");
            if (failures > 0) return 1;

            DifficultyTiers set = DifficultyTiers.Of(bases.Select(b => new KeyValuePair<string, string[]>(b.id, result[b.id])));
            if (set.Problems.Count > 0) throw new FormatException("difficulties: " + string.Join("; ", set.Problems));
            File.WriteAllText(DifficultiesPath, DifficultyTiers.Write(set));
            WriteMeta("Assets/_CubeHaul/Levels/difficulties.json");

            // Their own lock, as the levels' (published difficulties never change).
            LevelRepository tiers = LevelRepository.LoadDirectory(TiersDir).ThrowIfErrors();
            List<PublishedLevel> published = File.Exists(TiersLockPath) ? PublishedLevels.Read(File.ReadAllText(TiersLockPath)) : new List<PublishedLevel>();
            List<string> problems = PublishedLevels.Compare(published, PublishedLevels.Of(tiers), out List<PublishedLevel> added);
            if (problems.Count > 0) throw new FormatException("published-tiers.json: " + string.Join("; ", problems));
            File.WriteAllText(TiersLockPath, PublishedLevels.Write(published.Concat(added).ToList()));
            WriteMeta("Assets/_CubeHaul/Levels/published-tiers.json");
            Console.WriteLine($"difficulties.json: {set.Levels.Count} levels; published-tiers.json: {added.Count} added");
            WriteLibrary();
            return 0;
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

        /// <summary>LevelLibrary.asset: every level file in file order, the difficulties' files, the difficulties file.</summary>
        static void WriteLibrary()
        {
            string library = File.ReadAllText(LibraryPath);
            string Ref(string path) => $"{{fileID: 4900000, guid: {Guid(path + ".meta")}, type: 3}}";
            IEnumerable<string> Files(string dir) => Directory.GetFiles(dir, "*" + LevelFiles.Extension).OrderBy(f => Path.GetFileName(f), StringComparer.Ordinal);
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
