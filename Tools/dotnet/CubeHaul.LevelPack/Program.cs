using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using CubeHaul.Gameplay.Themes;
using CubeHaul.Levels;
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
                        return Build(args.Length > 1 ? args[1] : DefaultPack());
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
            Console.Error.WriteLine("usage: build [pack.json] | tune <levelId> [firstSeed] [count] [pack.json]");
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

        static int Build(string packPath)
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
                        Console.Error.WriteLine($"{e.LevelId}: {existing} differs from what its picture and settings give; published levels never change (add a new level instead)");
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
            List<string> lockProblems = PublishedLevels.Compare(published, PublishedLevels.Of(repo), out List<PublishedLevel> added);
            if (lockProblems.Count > 0) throw new FormatException("published-levels.json: " + string.Join("; ", lockProblems));
            if (added.Count > 0) File.WriteAllText(LockPath, PublishedLevels.Write(published.Concat(added).ToList()));
            Console.WriteLine($"published-levels.json: {added.Count} added");

            // 4. LevelLibrary.asset lists every level file, in file order (as CubeHaul > Setup builds it).
            string library = File.ReadAllText(LibraryPath);
            string list = string.Concat(files.OrderBy(f => f, StringComparer.Ordinal).Select(f => $"  - {{fileID: 4900000, guid: {Guid(Path.Combine(Content, f + ".meta"))}, type: 3}}\n"));
            library = Regex.Replace(library, @"  levels:\n(  - \{fileID: 4900000, guid: [0-9a-f]{32}, type: 3\}\n)*", "  levels:\n" + list);
            File.WriteAllText(LibraryPath, library);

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
