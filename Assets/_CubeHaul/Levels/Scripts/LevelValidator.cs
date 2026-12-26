using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using CubeHaul.Domain;
using CubeHaul.Levels.Json;

namespace CubeHaul.Levels
{
    /// <summary>
    /// Validates LevelDefinition JSON, schema versions 1 and 2 (version 2 = mechanics, Task 42). A rule-for-rule twin of Tools/level-format/src/validate.ts: the same checks in
    /// the same order, reporting the same codes at the same JSON Pointer paths (checked by the shared fixtures in
    /// LevelFormat/fixtures). The rules are listed in docs/LEVEL_FORMAT.md §5.
    /// </summary>
    public static class LevelValidator
    {
        public const int MinSide = 1, MaxSide = 64;
        public const int MinPalette = 1, MaxPalette = 32;
        public const int MinSlots = 1, MaxSlots = 6;
        public const int MinColumns = 1, MaxColumns = 10;
        public const int MaxCrateId = 999_999;
        public const int MinCrateCount = 1, MaxCrateCount = 9_999;
        /// <summary>A multi-color crate's colors (Task 45): two at least, and as many as its box can show.</summary>
        public const int MinCrateColors = 2, MaxCrateColors = 4;
        public const int MaxSeed = 2_147_483_647;
        public const double MaxShuffle = 100;
        public const int MinBlockSize = 1, MaxBlockSize = 9_999;
        public const int MinCandidates = 1, MaxCandidates = 1_000;
        public const int MinRandomGames = 1, MaxRandomGames = 10_000;
        public const int MaxNameLength = 64;
        public const int MinMechanics = 1, MaxMechanics = 16;
        public const int MaxCell = MaxSide * MaxSide - 1;
        /// <summary>JavaScript's Number.MAX_SAFE_INTEGER, the open upper bound the TypeScript validator uses.</summary>
        const double MaxSafeInteger = 9_007_199_254_740_991;

        // \z, not $: in .NET "$" also matches before a final "\n", in JavaScript it does not.
        static readonly Regex Id = new Regex(@"^[a-z0-9][a-z0-9_-]{0,63}\z", RegexOptions.CultureInvariant);
        static readonly Regex Hex = new Regex(@"^#[0-9a-fA-F]{6}\z", RegexOptions.CultureInvariant);

        static readonly string[] RootKeys =
        {
            "$schema", "schemaVersion", "levelId", "themeId", "name", "picture", "edges", "slotCount",
            "tray", "generation", "difficultyMetadata", "extensions",
        };
        static readonly string[] RootRequired = { "levelId", "themeId", "name", "picture", "edges", "slotCount" };
        // Version 2: the same, plus a required "rules" (after slotCount, as written).
        static readonly string[] RootKeysV2 =
        {
            "$schema", "schemaVersion", "levelId", "themeId", "name", "picture", "edges", "slotCount", "rules",
            "tray", "generation", "difficultyMetadata", "extensions",
        };
        static readonly string[] RootRequiredV2 = { "levelId", "themeId", "name", "picture", "edges", "slotCount", "rules" };
        static readonly string[] RulesKeys = { "mechanics", Mechanics.MysteryName, Mechanics.IceName, Mechanics.KeysName, Mechanics.StackedName, Mechanics.RoadsName, Mechanics.BigTrucksName, Mechanics.ChallengeName };
        static readonly string[] RulesRequired = { "mechanics" };
        static readonly string[] MysteryKeys = { "cubes" };
        static readonly string[] MysteryCubeKeys = { "cell", "reveal" };
        static readonly string[] IceKeys = { "cubes" };
        static readonly string[] IceCubeKeys = { "cell", "layers" };
        static readonly string[] KeysKeys = { "cubes", "locks" };
        static readonly string[] StackedKeys = { "cubes" };
        static readonly string[] StackedCubeKeys = { "cell", "color" };
        static readonly string[] RoadsKeys = { "openings" };
        static readonly string[] BigTrucksKeys = { "cargoCapacity" };
        static readonly string[] ChallengeKeys = { "budget", "actions" };
        static readonly string[] RoadOpeningKeys = { "cell", "side", "collect", "key" };
        static readonly string[] RoadOpeningRequired = { "cell", "side" };
        static readonly string[] KeyCubeKeys = { "cell", "key" };
        static readonly string[] LockKeys = { "cell", "key" };
        /// <summary>A key's name: a lowercase word, as in "gold" or "red-2".</summary>
        static readonly Regex KeyIdPattern = new Regex("^[a-z][a-z0-9-]{0,31}$");
        static readonly string[] PictureKeys = { "width", "height", "cells", "palette" };
        static readonly string[] TrayKeys = { "columns" };
        static readonly string[] CrateKeys = { "id", "color", "count" };
        static readonly string[] MultiCrateKeys = { "id", "colors" };
        static readonly string[] QuotaKeys = { "color", "count" };
        static readonly string[] GenerationKeys = { "seed", "shuffle", "targetWinRate", "columns", "bigChance", "minBlock", "maxBlock", "candidates" };
        static readonly string[] GenerationRequired = { "seed", "shuffle" };
        static readonly string[] DifficultyKeys = { "winRate", "label", "randomGames", "greedy" };
        static readonly string[] DifficultyRequired = { "winRate", "label" };
        static readonly string[] GreedyKeys = { "solved", "ticks", "taps" };

        /// <summary>
        /// Validates a level built or changed in code, with exactly the rules used for JSON files (it is written to a
        /// JSON tree and checked like one). Result.Level is a fresh copy read back from that tree.
        /// </summary>
        public static LevelReadResult Validate(LevelDefinition level)
        {
            if (level == null) return Validate((JsonValue)null);
            JsonValue tree = LevelDefinitionWriter.ToJsonValue(level);
            return Validate(tree);
        }

        /// <summary>Validates a parsed JSON document and, if there are no errors, builds the LevelDefinition.</summary>
        public static LevelReadResult Validate(JsonValue root)
        {
            var c = new Checker();
            if (root == null || !root.IsObject)
            {
                c.Error(IssueCodes.WrongType, "", $"expected an object, got {TypeOf(root)}");
                return c.Result(null);
            }
            // The version decides the shape of everything else, so nothing more is checked without a known one.
            if (!root.Has("schemaVersion"))
            {
                c.Error(IssueCodes.MissingField, "/schemaVersion", "missing required field \"schemaVersion\"");
                return c.Result(null);
            }
            JsonValue version = root.Get("schemaVersion");
            if (!version.IsInteger)
            {
                c.Error(IssueCodes.WrongType, "/schemaVersion", $"expected an integer, got {version.TypeName}");
                return c.Result(null);
            }
            if (version.Number < LevelDefinition.CurrentSchemaVersion || version.Number > LevelDefinition.LatestSchemaVersion)
            {
                c.Error(IssueCodes.UnsupportedSchemaVersion, "/schemaVersion",
                    $"schema version {Format(version.Number)} is not supported (this reader knows {LevelDefinition.CurrentSchemaVersion}..{LevelDefinition.LatestSchemaVersion})");
                return c.Result(null);
            }
            bool v2 = version.Number == LevelDefinition.MechanicsSchemaVersion;

            c.Object(root, "", v2 ? RootKeysV2 : RootKeys, v2 ? RootRequiredV2 : RootRequired);
            if (root.Has("$schema")) c.String(root.Get("$schema"), "/$schema");
            foreach (string k in new[] { "levelId", "themeId" })
            {
                if (!root.Has(k)) continue;
                string s = c.String(root.Get(k), "/" + k);
                if (s != null && !Id.IsMatch(s)) c.Error(IssueCodes.InvalidValue, "/" + k, $"\"{s}\" must match ^[a-z0-9][a-z0-9_-]{{0,63}}$");
            }
            if (root.Has("name"))
            {
                string s = c.String(root.Get("name"), "/name");
                if (s != null && (IsBlank(s) || s.Length > MaxNameLength))
                    c.Error(IssueCodes.InvalidValue, "/name", $"the name must be 1..{MaxNameLength} characters and not blank");
            }
            OpenEdges? edges = null;
            if (root.Has("edges"))
            {
                string s = c.String(root.Get("edges"), "/edges");
                if (s != null && OpenEdgesJson.TryParse(s, out OpenEdges parsed)) edges = parsed;
                else if (s != null) c.Error(IssueCodes.InvalidValue, "/edges", $"\"{s}\" is not one of bottom, sides, all");
            }
            if (root.Has("slotCount")) c.Integer(root.Get("slotCount"), "/slotCount", MinSlots, MaxSlots);
            if (root.Has("extensions") && !root.Get("extensions").IsObject)
                c.Error(IssueCodes.WrongType, "/extensions", $"expected an object, got {root.Get("extensions").TypeName}");

            // Structure of each section, then the rules between them (S1..S5).
            PictureInfo picture = null;
            string[] palette = null;
            if (root.Has("picture")) CheckPicture(c, root.Get("picture"), out picture, out palette);
            List<List<CrateInfo>> tray = root.Has("tray") ? CheckTray(c, root.Get("tray"), v2) : null;
            bool generationOk = false;
            int? generationColumns = null;
            if (root.Has("generation")) generationOk = CheckGeneration(c, root.Get("generation"), out generationColumns);
            if (root.Has("difficultyMetadata")) CheckDifficulty(c, root.Get("difficultyMetadata"));
            RulesInfo rules = v2 && root.Has("rules") ? CheckRules(c, root.Get("rules")) : null;

            int[] under = UnderCounts(rules, picture); // Task 46: the cubes under others count with the picture's
            bool playable = picture != null && CheckPictureRules(c, picture, under); // S1
            if (tray != null) CheckTrayRules(c, tray, palette, playable ? picture : null, under); // S2
            if (tray != null && generationOk && generationColumns.HasValue && generationColumns.Value != tray.Count) // S3
                c.Error(IssueCodes.ColumnCountMismatch, "/tray/columns",
                    $"the tray has {tray.Count} columns but generation.columns is {generationColumns.Value}");
            if (root.Has("difficultyMetadata") && !root.Has("tray")) // S4
                c.Error(IssueCodes.DifficultyWithoutTray, "/difficultyMetadata", "difficultyMetadata describes a static tray, but there is none");
            if (!root.Has("tray") && !root.Has("generation")) // S5
                c.Error(IssueCodes.NoTrayOrGeneration, "", "a level needs a static tray, generation settings, or both");
            if (rules != null) CheckMechanicRules(c, rules, playable ? picture : null, edges, root.Has("tray"), tray); // S6

            return c.Result(c.Errors.Count == 0 ? Build(root) : null);
        }

        // ---- sections ----

        sealed class PictureInfo
        {
            public int Width, Height;
            public string[] Palette;
            public int[] Cells;
        }

        sealed class CrateInfo
        {
            public int Id, Color, Count;
            public string Path;
            /// <summary>A multi-color crate's colors (Task 45), each with its trucks and path; null for a classic crate.</summary>
            public List<CrateInfo> Quota;

            public long TrucksOf(int color)
            {
                if (Quota == null) return Color == color ? Count : 0;
                long n = 0;
                foreach (CrateInfo q in Quota)
                    if (q.Color == color) n += q.Count;
                return n;
            }
        }

        static void CheckPicture(Checker c, JsonValue v, out PictureInfo picture, out string[] palette)
        {
            const string path = "/picture";
            picture = null;
            palette = null;
            int before = c.Errors.Count;
            if (!c.Object(v, path, PictureKeys, PictureKeys)) return;
            int? width = v.Has("width") ? c.Integer(v.Get("width"), path + "/width", MinSide, MaxSide) : null;
            int? height = v.Has("height") ? c.Integer(v.Get("height"), path + "/height", MinSide, MaxSide) : null;

            if (v.Has("palette"))
            {
                IReadOnlyList<JsonValue> raw = c.ArrayOfLength(v.Get("palette"), path + "/palette", MinPalette, MaxPalette);
                if (raw != null)
                {
                    int paletteBefore = c.Errors.Count;
                    var colors = new string[raw.Count];
                    for (int i = 0; i < raw.Count; i++)
                    {
                        string p = Pointer.At(path + "/palette", i);
                        string s = c.String(raw[i], p);
                        if (s != null && !Hex.IsMatch(s)) c.Error(IssueCodes.InvalidValue, p, $"\"{s}\" is not a #rrggbb color");
                        colors[i] = s;
                    }
                    if (c.Errors.Count == paletteBefore) palette = colors;
                }
            }

            int[] cells = null;
            if (v.Has("cells"))
            {
                IReadOnlyList<JsonValue> raw = c.Array(v.Get("cells"), path + "/cells");
                if (raw != null)
                {
                    int cellsBefore = c.Errors.Count;
                    var values = new int[raw.Count];
                    for (int i = 0; i < raw.Count; i++)
                    {
                        JsonValue x = raw[i];
                        // Range is a rule (S1, CELL_COLOR); here only the type. Clamp so huge values stay out of range.
                        if (!x.IsInteger) c.Error(IssueCodes.WrongType, Pointer.At(path + "/cells", i), $"expected an integer, got {Describe(x)}");
                        else values[i] = x.Number > int.MaxValue ? int.MaxValue : x.Number < int.MinValue ? int.MinValue : (int)x.Number;
                    }
                    if (c.Errors.Count == cellsBefore) cells = values;
                }
            }

            if (c.Errors.Count != before || !width.HasValue || !height.HasValue || palette == null || cells == null) return;
            picture = new PictureInfo { Width = width.Value, Height = height.Value, Palette = palette, Cells = cells };
        }

        /// <summary>
        /// The cubes under the picture's cubes (Task 46), by color: only well-placed ones (on a cube of the picture, a
        /// palette color, the first for their cell) of a level that turns stacks on; null when there are none. The rest is
        /// reported with the rules (S6).
        /// </summary>
        static int[] UnderCounts(RulesInfo rules, PictureInfo p)
        {
            if (rules?.Stacked == null || !rules.Mechanics.Contains(Mechanics.StackedName) || p == null) return null;
            var counts = new int[p.Palette.Length];
            var seen = new HashSet<int>();
            bool any = false;
            foreach (StackedInfo m in rules.Stacked)
            {
                if (m.Cell >= p.Cells.Length || p.Cells[m.Cell] < 0 || p.Cells[m.Cell] >= p.Palette.Length) continue;
                if (m.Color >= p.Palette.Length || !seen.Add(m.Cell)) continue;
                counts[m.Color]++;
                any = true;
            }
            return any ? counts : null;
        }

        /// <summary>S1: the cells against the size and the palette. True if the picture is playable.</summary>
        static bool CheckPictureRules(Checker c, PictureInfo p, int[] under)
        {
            const string path = "/picture";
            if (p.Cells.Length != p.Width * p.Height)
            {
                c.Error(IssueCodes.CellsLength, path + "/cells",
                    $"has {p.Cells.Length} cells, expected width * height = {p.Width * p.Height}");
                return false;
            }
            bool bad = false;
            for (int i = 0; i < p.Cells.Length; i++)
            {
                int x = p.Cells[i];
                if (x < -1 || x >= p.Palette.Length)
                {
                    c.Error(IssueCodes.CellColor, Pointer.At(path + "/cells", i),
                        $"{x} is neither EMPTY (-1) nor a palette index 0..{p.Palette.Length - 1}");
                    bad = true;
                }
            }
            if (bad) return false;
            var used = new int[p.Palette.Length];
            foreach (int x in p.Cells)
                if (x >= 0) used[x]++;
            bool any = false;
            foreach (int n in used) any |= n > 0;
            if (!any)
            {
                c.Error(IssueCodes.EmptyPicture, path + "/cells", "the picture has no cubes");
                return false;
            }
            for (int k = 0; k < used.Length; k++)
                if (used[k] == 0 && (under == null || under[k] == 0)) c.Warn(IssueCodes.UnusedPaletteColor, Pointer.At(path + "/palette", k), $"palette color {k} is not used by any cell");
            var seen = new Dictionary<string, int>(StringComparer.Ordinal);
            for (int k = 0; k < p.Palette.Length; k++)
            {
                string key = p.Palette[k].ToLowerInvariant();
                if (seen.TryGetValue(key, out int first))
                    c.Warn(IssueCodes.DuplicatePaletteColor, Pointer.At(path + "/palette", k), $"same color as palette entry {first}");
                else seen.Add(key, k);
            }
            return true;
        }

        /// <summary>
        /// The tray's structure. In version 2 a crate may be a multi-color one (Task 45): <c>{ "id", "colors": [{ "color",
        /// "count" }, ...] }</c>, 2 to 4 colors; whether the mechanic is on is checked with the rules (S6). Version 1 knows
        /// only the classic crate.
        /// </summary>
        static List<List<CrateInfo>> CheckTray(Checker c, JsonValue v, bool v2)
        {
            const string path = "/tray";
            int before = c.Errors.Count;
            if (!c.Object(v, path, TrayKeys, TrayKeys)) return null;
            if (!v.Has("columns")) return null;
            IReadOnlyList<JsonValue> cols = c.ArrayOfLength(v.Get("columns"), path + "/columns", MinColumns, MaxColumns);
            if (cols == null) return null;
            var output = new List<List<CrateInfo>>();
            for (int ci = 0; ci < cols.Count; ci++)
            {
                string colPath = Pointer.At(path + "/columns", ci);
                IReadOnlyList<JsonValue> crates = c.Array(cols[ci], colPath);
                var list = new List<CrateInfo>();
                output.Add(list);
                if (crates == null) continue;
                for (int ki = 0; ki < crates.Count; ki++)
                {
                    string p = Pointer.At(colPath, ki);
                    JsonValue k = crates[ki];
                    if (v2 && k.IsObject && k.Has("colors"))
                    {
                        CrateInfo multi = CheckMultiCrate(c, k, p);
                        if (multi != null) list.Add(multi);
                        continue;
                    }
                    if (!c.Object(k, p, CrateKeys, CrateKeys)) continue;
                    int? id = k.Has("id") ? c.Integer(k.Get("id"), p + "/id", 0, MaxCrateId) : null;
                    int? color = k.Has("color") ? c.Integer(k.Get("color"), p + "/color", 0, MaxSafeInteger) : null;
                    int? count = k.Has("count") ? c.Integer(k.Get("count"), p + "/count", MinCrateCount, MaxCrateCount) : null;
                    if (id.HasValue && color.HasValue && count.HasValue)
                        list.Add(new CrateInfo { Id = id.Value, Color = color.Value, Count = count.Value, Path = p });
                }
            }
            return c.Errors.Count == before ? output : null;
        }

        static CrateInfo CheckMultiCrate(Checker c, JsonValue k, string p)
        {
            if (!c.Object(k, p, MultiCrateKeys, MultiCrateKeys)) return null;
            int? id = k.Has("id") ? c.Integer(k.Get("id"), p + "/id", 0, MaxCrateId) : null;
            IReadOnlyList<JsonValue> colors = c.ArrayOfLength(k.Get("colors"), p + "/colors", MinCrateColors, MaxCrateColors);
            if (colors == null) return null;
            var quota = new List<CrateInfo>();
            bool ok = id.HasValue;
            for (int j = 0; j < colors.Count; j++)
            {
                string q = Pointer.At(p + "/colors", j);
                JsonValue e = colors[j];
                if (!c.Object(e, q, QuotaKeys, QuotaKeys))
                {
                    ok = false;
                    continue;
                }
                int? color = e.Has("color") ? c.Integer(e.Get("color"), q + "/color", 0, MaxSafeInteger) : null;
                int? count = e.Has("count") ? c.Integer(e.Get("count"), q + "/count", MinCrateCount, MaxCrateCount) : null;
                if (color.HasValue && count.HasValue) quota.Add(new CrateInfo { Color = color.Value, Count = count.Value, Path = q });
                else ok = false;
            }
            if (!ok) return null;
            long total = 0;
            foreach (CrateInfo q in quota) total += q.Count;
            return new CrateInfo { Id = id.Value, Color = quota[0].Color, Count = (int)Math.Min(total, int.MaxValue), Path = p, Quota = quota };
        }

        /// <summary>S2: the tray against itself and the picture.</summary>
        static void CheckTrayRules(Checker c, List<List<CrateInfo>> columns, string[] palette, PictureInfo picture, int[] under)
        {
            var crates = new List<CrateInfo>();
            foreach (List<CrateInfo> col in columns) crates.AddRange(col);
            if (crates.Count == 0)
            {
                c.Error(IssueCodes.TrayEmpty, "/tray/columns", "the tray has no crates");
                return;
            }
            var ids = new HashSet<int>();
            foreach (CrateInfo k in crates)
            {
                if (!ids.Add(k.Id)) c.Error(IssueCodes.DuplicateCrateId, k.Path + "/id", $"crate id {k.Id} is used more than once");
            }
            foreach (CrateInfo k in crates)
            {
                if (k.Quota == null) continue;
                for (int j = 1; j < k.Quota.Count; j++)
                    for (int i = 0; i < j; i++)
                        if (k.Quota[i].Color == k.Quota[j].Color)
                        {
                            c.Error(IssueCodes.DuplicateCrateColor, k.Quota[j].Path + "/color", $"color {k.Quota[j].Color} is listed twice in this crate");
                            break;
                        }
                long total = 0;
                foreach (CrateInfo q in k.Quota) total += q.Count;
                if (total > MaxCrateCount)
                    c.Error(IssueCodes.OutOfRange, k.Path + "/colors", $"the crate holds {total} trucks; at most {MaxCrateCount}");
            }
            if (palette == null) return;
            bool badColor = false;
            foreach (CrateInfo k in crates)
            {
                foreach (CrateInfo q in k.Quota ?? new List<CrateInfo> { k })
                {
                    if (q.Color < palette.Length) continue;
                    c.Error(IssueCodes.CrateColor, q.Path + "/color", $"{q.Color} is not a palette index 0..{palette.Length - 1}");
                    badColor = true;
                }
            }
            if (badColor || picture == null) return;
            for (int color = 0; color < palette.Length; color++)
            {
                int cubes = 0;
                foreach (int x in picture.Cells)
                    if (x == color) cubes++;
                if (under != null) cubes += under[color];
                long trucks = 0;
                foreach (CrateInfo k in crates) trucks += k.TrucksOf(color);
                if (cubes != trucks)
                    c.Error(IssueCodes.TrayTotalMismatch, "/picture/palette/" + color.ToString(CultureInfo.InvariantCulture),
                        $"color {color} has {cubes} cubes but {trucks} trucks in the tray");
            }
        }

        sealed class RulesInfo
        {
            public readonly List<string> Mechanics = new List<string>();
            /// <summary>The mystery cubes (null without a "mystery" section): cell, rule and path of each.</summary>
            public List<MysteryInfo> Mystery;
            /// <summary>The iced cubes (null without an "ice" section): cell, layers and path of each.</summary>
            public List<IceInfo> Ice;
            /// <summary>The keys and locks (null without a "keys" section).</summary>
            public KeysInfo Keys;
            /// <summary>The cubes under others (null without a "stacked" section): cell, color and path of each.</summary>
            public List<StackedInfo> Stacked;
            /// <summary>The road openings (null without a "roads" section): cell, side, condition and path of each.</summary>
            public List<RoadInfo> Roads;
            /// <summary>The trucks' cargo capacity (null without a "bigTrucks" section, Task 48).</summary>
            public int? BigTrucks;
            /// <summary>The challenge budget and tactics (null without a "challenge" section, Task 49).</summary>
            public ChallengeRules Challenge;

            public bool HasData(string mechanic)
            {
                switch (mechanic)
                {
                    case Levels.Mechanics.MysteryName: return Mystery != null;
                    case Levels.Mechanics.IceName: return Ice != null;
                    case Levels.Mechanics.KeysName: return Keys != null;
                    case Levels.Mechanics.StackedName: return Stacked != null;
                    case Levels.Mechanics.RoadsName: return Roads != null;
                    case Levels.Mechanics.BigTrucksName: return BigTrucks != null;
                    case Levels.Mechanics.ChallengeName: return Challenge != null;
                    default: return false;
                }
            }
        }

        sealed class KeysInfo
        {
            public readonly List<KeyInfo> Cubes = new List<KeyInfo>();
            public readonly List<KeyInfo> Locks = new List<KeyInfo>();
        }

        /// <summary>A key cube or a lock: its cell, the key's name and its path.</summary>
        sealed class KeyInfo
        {
            public int Cell;
            public string Key;
            public string Path;
        }

        sealed class StackedInfo
        {
            public int Cell;
            public int Color;
            public string Path;
        }

        sealed class RoadInfo
        {
            public int Cell;
            public Side Side;
            public int? Collect;
            public string Key;
            public string Path;
        }

        sealed class IceInfo
        {
            public int Cell;
            public int Layers;
            public string Path;
        }

        sealed class MysteryInfo
        {
            public int Cell;
            public MysteryReveal Reveal;
            public string Path;
        }

        /// <summary>The structure of "rules" (version 2). Null if anything in it is malformed (then S6 is skipped).</summary>
        static RulesInfo CheckRules(Checker c, JsonValue v)
        {
            const string path = "/rules";
            int before = c.Errors.Count;
            if (!c.Object(v, path, RulesKeys, RulesRequired)) return null;
            var info = new RulesInfo();
            if (v.Has("mechanics"))
            {
                IReadOnlyList<JsonValue> list = c.ArrayOfLength(v.Get("mechanics"), path + "/mechanics", MinMechanics, MaxMechanics);
                if (list != null)
                    for (int k = 0; k < list.Count; k++)
                    {
                        string p = Pointer.At(path + "/mechanics", k);
                        string name = c.String(list[k], p);
                        if (name == null) continue;
                        if (Levels.Mechanics.Find(name) == null)
                            c.Error(IssueCodes.UnknownMechanic, p, $"\"{name}\" is not a mechanic this reader knows ({string.Join(", ", Known())})");
                        else if (info.Mechanics.Contains(name)) c.Error(IssueCodes.DuplicateMechanic, p, $"\"{name}\" is listed twice");
                        else info.Mechanics.Add(name);
                    }
            }
            if (v.Has(Mechanics.MysteryName)) info.Mystery = CheckMystery(c, v.Get(Mechanics.MysteryName));
            if (v.Has(Mechanics.IceName)) info.Ice = CheckIce(c, v.Get(Mechanics.IceName));
            if (v.Has(Mechanics.KeysName)) info.Keys = CheckKeys(c, v.Get(Mechanics.KeysName));
            if (v.Has(Mechanics.StackedName)) info.Stacked = CheckStacked(c, v.Get(Mechanics.StackedName));
            if (v.Has(Mechanics.RoadsName)) info.Roads = CheckRoads(c, v.Get(Mechanics.RoadsName));
            if (v.Has(Mechanics.BigTrucksName)) info.BigTrucks = CheckBigTrucks(c, v.Get(Mechanics.BigTrucksName));
            if (v.Has(Mechanics.ChallengeName)) info.Challenge = CheckChallenge(c, v.Get(Mechanics.ChallengeName));
            return c.Errors.Count == before ? info : null;
        }

        /// <summary>
        /// The <c>rules.challenge</c> section (Task 49, docs/CHALLENGE.md): a budget of 0 to 99 tactic points and the tactics
        /// allowed ("actions": tactic name → cost 1 to 99; an empty object allows none). A name that is no tactic is an
        /// unknown field.
        /// </summary>
        static ChallengeRules CheckChallenge(Checker c, JsonValue v)
        {
            const string path = "/rules/" + Mechanics.ChallengeName;
            if (!c.Object(v, path, ChallengeKeys, ChallengeKeys) || !v.Has("budget") || !v.Has("actions")) return null;
            int? budget = c.Integer(v.Get("budget"), path + "/budget", ChallengeRules.MinBudget, ChallengeRules.MaxBudget);
            JsonValue actions = v.Get("actions");
            string[] known = new string[ChallengeActions.All.Count];
            for (int k = 0; k < known.Length; k++) known[k] = ChallengeActions.All[k];
            if (!c.Object(actions, path + "/actions", known, System.Array.Empty<string>())) return null;
            var rules = new ChallengeRules { Budget = budget ?? 0 };
            bool ok = budget.HasValue;
            foreach (KeyValuePair<string, JsonValue> m in actions.Members)
            {
                if (!ChallengeActions.IsKnown(m.Key)) continue;
                int? cost = c.Integer(m.Value, Pointer.At(path + "/actions", m.Key), ChallengeRules.MinCost, ChallengeRules.MaxCost);
                if (cost.HasValue) rules.Actions[m.Key] = cost.Value;
                else ok = false;
            }
            return ok ? rules : null;
        }

        /// <summary>The <c>rules.bigTrucks</c> section (Task 48): a cargo capacity of 2 to 4 cubes a truck.</summary>
        static int? CheckBigTrucks(Checker c, JsonValue v)
        {
            const string path = "/rules/" + Mechanics.BigTrucksName;
            if (!c.Object(v, path, BigTrucksKeys, BigTrucksKeys) || !v.Has("cargoCapacity")) return null;
            return c.Integer(v.Get("cargoCapacity"), path + "/cargoCapacity", BigTruckRules.MinCargoCapacity, BigTruckRules.MaxCargoCapacity);
        }

        static List<RoadInfo> CheckRoads(Checker c, JsonValue v)
        {
            const string path = "/rules/" + Mechanics.RoadsName;
            if (!c.Object(v, path, RoadsKeys, RoadsKeys) || !v.Has("openings")) return null;
            IReadOnlyList<JsonValue> list = c.ArrayOfLength(v.Get("openings"), path + "/openings", 1, MaxCell + 1);
            if (list == null) return null;
            var output = new List<RoadInfo>();
            for (int k = 0; k < list.Count; k++)
            {
                string p = Pointer.At(path + "/openings", k);
                JsonValue m = list[k];
                if (!c.Object(m, p, RoadOpeningKeys, RoadOpeningRequired)) continue;
                int? cell = m.Has("cell") ? c.Integer(m.Get("cell"), p + "/cell", 0, MaxCell) : null;
                Side? side = null;
                if (m.Has("side"))
                {
                    string s = c.String(m.Get("side"), p + "/side");
                    if (s != null && SideJson.TryParse(s, out Side parsed)) side = parsed;
                    else if (s != null) c.Error(IssueCodes.InvalidValue, p + "/side", $"\"{s}\" is not one of {string.Join(", ", SideJson.Names)}");
                }
                // Which of the two conditions it has is a rule (ROAD_CONDITION); here only their types.
                int? collect = m.Has("collect") ? c.Integer(m.Get("collect"), p + "/collect", 0, MaxCell) : null;
                string key = null;
                bool keyOk = true;
                if (m.Has("key"))
                {
                    key = c.String(m.Get("key"), p + "/key");
                    if (key != null && !KeyIdPattern.IsMatch(key))
                    {
                        c.Error(IssueCodes.InvalidValue, p + "/key", $"\"{key}\" is not a key name: a lowercase letter, then up to 31 lowercase letters, digits or '-'");
                        key = null;
                    }
                    keyOk = key != null;
                }
                if (cell.HasValue && side.HasValue && (!m.Has("collect") || collect.HasValue) && keyOk)
                    output.Add(new RoadInfo { Cell = cell.Value, Side = side.Value, Collect = collect, Key = key, Path = p });
            }
            return output;
        }

        static List<StackedInfo> CheckStacked(Checker c, JsonValue v)
        {
            const string path = "/rules/" + Mechanics.StackedName;
            if (!c.Object(v, path, StackedKeys, StackedKeys) || !v.Has("cubes")) return null;
            IReadOnlyList<JsonValue> cubes = c.ArrayOfLength(v.Get("cubes"), path + "/cubes", 1, MaxCell + 1);
            if (cubes == null) return null;
            var output = new List<StackedInfo>();
            for (int k = 0; k < cubes.Count; k++)
            {
                string p = Pointer.At(path + "/cubes", k);
                JsonValue m = cubes[k];
                if (!c.Object(m, p, StackedCubeKeys, StackedCubeKeys)) continue;
                int? cell = m.Has("cell") ? c.Integer(m.Get("cell"), p + "/cell", 0, MaxCell) : null;
                // Range is a rule (STACKED_COLOR, against the palette); here only the type, as for a crate's color.
                int? color = m.Has("color") ? c.Integer(m.Get("color"), p + "/color", 0, MaxSafeInteger) : null;
                if (cell.HasValue && color.HasValue) output.Add(new StackedInfo { Cell = cell.Value, Color = color.Value, Path = p });
            }
            return output;
        }

        static KeysInfo CheckKeys(Checker c, JsonValue v)
        {
            const string path = "/rules/" + Mechanics.KeysName;
            if (!c.Object(v, path, KeysKeys, KeysKeys) || !v.Has("cubes") || !v.Has("locks")) return null;
            var output = new KeysInfo();
            CheckKeyList(c, v.Get("cubes"), path + "/cubes", KeyCubeKeys, output.Cubes);
            CheckKeyList(c, v.Get("locks"), path + "/locks", LockKeys, output.Locks);
            return output;
        }

        static void CheckKeyList(Checker c, JsonValue v, string path, string[] keys, List<KeyInfo> output)
        {
            IReadOnlyList<JsonValue> list = c.ArrayOfLength(v, path, 1, MaxCell + 1);
            if (list == null) return;
            for (int k = 0; k < list.Count; k++)
            {
                string p = Pointer.At(path, k);
                JsonValue m = list[k];
                if (!c.Object(m, p, keys, keys)) continue;
                int? cell = m.Has("cell") ? c.Integer(m.Get("cell"), p + "/cell", 0, MaxCell) : null;
                string key = null;
                if (m.Has("key"))
                {
                    key = c.String(m.Get("key"), p + "/key");
                    if (key != null && !KeyIdPattern.IsMatch(key))
                    {
                        c.Error(IssueCodes.InvalidValue, p + "/key", $"\"{key}\" is not a key name: a lowercase letter, then up to 31 lowercase letters, digits or '-'");
                        key = null;
                    }
                }
                if (cell.HasValue && key != null) output.Add(new KeyInfo { Cell = cell.Value, Key = key, Path = p });
            }
        }

        static List<IceInfo> CheckIce(Checker c, JsonValue v)
        {
            const string path = "/rules/" + Mechanics.IceName;
            if (!c.Object(v, path, IceKeys, IceKeys) || !v.Has("cubes")) return null;
            IReadOnlyList<JsonValue> cubes = c.ArrayOfLength(v.Get("cubes"), path + "/cubes", 1, MaxCell + 1);
            if (cubes == null) return null;
            var output = new List<IceInfo>();
            for (int k = 0; k < cubes.Count; k++)
            {
                string p = Pointer.At(path + "/cubes", k);
                JsonValue m = cubes[k];
                if (!c.Object(m, p, IceCubeKeys, IceCubeKeys)) continue;
                int? cell = m.Has("cell") ? c.Integer(m.Get("cell"), p + "/cell", 0, MaxCell) : null;
                int? layers = m.Has("layers") ? c.Integer(m.Get("layers"), p + "/layers", IceCube.MinLayers, IceCube.MaxLayers) : null;
                if (cell.HasValue && layers.HasValue) output.Add(new IceInfo { Cell = cell.Value, Layers = layers.Value, Path = p });
            }
            return output;
        }

        static List<MysteryInfo> CheckMystery(Checker c, JsonValue v)
        {
            const string path = "/rules/" + Mechanics.MysteryName;
            if (!c.Object(v, path, MysteryKeys, MysteryKeys) || !v.Has("cubes")) return null;
            IReadOnlyList<JsonValue> cubes = c.ArrayOfLength(v.Get("cubes"), path + "/cubes", 1, MaxCell + 1);
            if (cubes == null) return null;
            var output = new List<MysteryInfo>();
            for (int k = 0; k < cubes.Count; k++)
            {
                string p = Pointer.At(path + "/cubes", k);
                JsonValue m = cubes[k];
                if (!c.Object(m, p, MysteryCubeKeys, MysteryCubeKeys)) continue;
                int? cell = m.Has("cell") ? c.Integer(m.Get("cell"), p + "/cell", 0, MaxCell) : null;
                MysteryReveal? reveal = null;
                if (m.Has("reveal"))
                {
                    string s = c.String(m.Get("reveal"), p + "/reveal");
                    if (s != null && MysteryRevealJson.TryParse(s, out MysteryReveal parsed)) reveal = parsed;
                    else if (s != null)
                        c.Error(IssueCodes.InvalidValue, p + "/reveal", $"\"{s}\" is not one of {MysteryRevealJson.Exposed}, {MysteryRevealJson.NeighborCollected}");
                }
                if (cell.HasValue && reveal.HasValue) output.Add(new MysteryInfo { Cell = cell.Value, Reveal = reveal.Value, Path = p });
            }
            return output;
        }

        /// <summary>
        /// S6, mechanics: every mechanic turned on has its data and every data section is turned on; a level with
        /// mechanics has a static tray (the generator does not know them yet); then each mechanic against the picture.
        /// </summary>
        static void CheckMechanicRules(Checker c, RulesInfo rules, PictureInfo picture, OpenEdges? edges, bool hasTray, List<List<CrateInfo>> tray)
        {
            // Mechanics are combined only once their rules together are defined (Gate H); nothing else is checked before.
            bool combined = false;
            for (int k = 1; k < rules.Mechanics.Count; k++)
                for (int j = 0; j < k; j++)
                    if (!Mechanics.CanCombine(rules.Mechanics[j], rules.Mechanics[k]))
                    {
                        c.Error(IssueCodes.MechanicsNotCombinable, Pointer.At("/rules/mechanics", k),
                            $"\"{rules.Mechanics[k]}\" cannot be combined with \"{rules.Mechanics[j]}\" in one level yet");
                        combined = true;
                        break;
                    }
            if (combined) return;
            // A multi-color crate (Task 45) is the multiColor mechanic's data; known only once the tray's structure is.
            var multi = new List<CrateInfo>();
            if (tray != null)
                foreach (List<CrateInfo> col in tray)
                    foreach (CrateInfo k in col)
                        if (k.Quota != null) multi.Add(k);
            for (int k = 0; k < rules.Mechanics.Count; k++)
            {
                if (rules.Mechanics[k] == Mechanics.MultiColorName)
                {
                    if (tray != null && multi.Count == 0)
                        c.Error(IssueCodes.MechanicWithoutData, Pointer.At("/rules/mechanics", k),
                            $"\"{Mechanics.MultiColorName}\" is turned on but no tray crate has \"colors\"");
                    continue;
                }
                if (!rules.HasData(rules.Mechanics[k]))
                    c.Error(IssueCodes.MechanicWithoutData, Pointer.At("/rules/mechanics", k),
                        $"\"{rules.Mechanics[k]}\" is turned on but rules has no \"{rules.Mechanics[k]}\" section");
            }
            bool mysteryOn = rules.Mechanics.Contains(Mechanics.MysteryName);
            bool iceOn = rules.Mechanics.Contains(Mechanics.IceName);
            bool keysOn = rules.Mechanics.Contains(Mechanics.KeysName);
            bool stackedOn = rules.Mechanics.Contains(Mechanics.StackedName);
            bool roadsOn = rules.Mechanics.Contains(Mechanics.RoadsName);
            if (rules.Mystery != null && !mysteryOn)
                c.Error(IssueCodes.MechanicNotEnabled, "/rules/" + Mechanics.MysteryName,
                    $"there is a \"{Mechanics.MysteryName}\" section but rules.mechanics does not turn it on");
            if (rules.Ice != null && !iceOn)
                c.Error(IssueCodes.MechanicNotEnabled, "/rules/" + Mechanics.IceName,
                    $"there is an \"{Mechanics.IceName}\" section but rules.mechanics does not turn it on");
            if (rules.Keys != null && !keysOn)
                c.Error(IssueCodes.MechanicNotEnabled, "/rules/" + Mechanics.KeysName,
                    $"there is a \"{Mechanics.KeysName}\" section but rules.mechanics does not turn it on");
            if (rules.Stacked != null && !stackedOn)
                c.Error(IssueCodes.MechanicNotEnabled, "/rules/" + Mechanics.StackedName,
                    $"there is a \"{Mechanics.StackedName}\" section but rules.mechanics does not turn it on");
            if (rules.Roads != null && !roadsOn)
                c.Error(IssueCodes.MechanicNotEnabled, "/rules/" + Mechanics.RoadsName,
                    $"there is a \"{Mechanics.RoadsName}\" section but rules.mechanics does not turn it on");
            bool bigTrucksOn = rules.Mechanics.Contains(Mechanics.BigTrucksName);
            if (rules.BigTrucks != null && !bigTrucksOn)
                c.Error(IssueCodes.MechanicNotEnabled, "/rules/" + Mechanics.BigTrucksName,
                    $"there is a \"{Mechanics.BigTrucksName}\" section but rules.mechanics does not turn it on");
            // Big trucks (Task 48) haul more than one cube only for a crate of more than one: with none, they change nothing.
            if (rules.BigTrucks != null && bigTrucksOn && tray != null)
            {
                bool any = false;
                foreach (List<CrateInfo> col in tray)
                    foreach (CrateInfo k in col)
                        if (k.Count > 1) any = true;
                if (!any)
                    c.Warn(IssueCodes.CargoCapacityUnused, "/rules/" + Mechanics.BigTrucksName + "/cargoCapacity",
                        "every tray crate has a count of 1: no truck can haul more than one cube");
            }
            bool challengeOn = rules.Mechanics.Contains(Mechanics.ChallengeName);
            if (rules.Challenge != null && !challengeOn)
                c.Error(IssueCodes.MechanicNotEnabled, "/rules/" + Mechanics.ChallengeName,
                    $"there is a \"{Mechanics.ChallengeName}\" section but rules.mechanics does not turn it on");
            // A tactic that costs more than the whole budget can never be used (Task 49): allowed in name only.
            if (rules.Challenge != null && challengeOn)
                foreach (string a in ChallengeActions.All)
                {
                    int cost = rules.Challenge.CostOf(a);
                    if (cost > rules.Challenge.Budget)
                        c.Warn(IssueCodes.ChallengeActionUnaffordable, Pointer.At("/rules/" + Mechanics.ChallengeName + "/actions", a),
                            $"\"{a}\" costs {cost} but the whole budget is {rules.Challenge.Budget}: it can never be used");
                }
            if (!rules.Mechanics.Contains(Mechanics.MultiColorName))
                foreach (CrateInfo k in multi)
                    c.Error(IssueCodes.MechanicNotEnabled, k.Path + "/colors",
                        $"the crate has \"colors\" but rules.mechanics does not turn \"{Mechanics.MultiColorName}\" on");
            if (!hasTray)
                c.Error(IssueCodes.MechanicsNeedTray, "/rules", "a level with mechanics needs a static tray: the generator does not know them yet");
            if (rules.Mystery != null && mysteryOn && picture != null) CheckMysteryRules(c, rules.Mystery, picture, edges);
            if (rules.Ice != null && iceOn && picture != null) CheckIceRules(c, rules.Ice, picture, edges);
            // Road openings (Task 47) first: a key cube may be reachable only through one, so the keys' dead-end check plays
            // with them (and is skipped while they are wrong).
            KeysInfo keysForRoads = keysOn ? rules.Keys : null;
            RoadOpening[] roads = Array.Empty<RoadOpening>();
            if (roadsOn && rules.Roads != null && picture != null) roads = CheckRoadRules(c, rules.Roads, picture, edges, keysForRoads, keysOn);
            else if (roadsOn) roads = null;
            if (rules.Keys != null && keysOn && picture != null) CheckKeyRules(c, rules.Keys, picture, edges, roads);
            if (rules.Stacked != null && stackedOn && picture != null) CheckStackedRules(c, rules.Stacked, picture);
        }

        /// <summary>
        /// The road openings against the picture (Task 47, docs/ROADS.md): each on the named edge of the picture, on a side
        /// the level's edges leave walled, no side twice; each with exactly one condition: a cube of the picture to collect,
        /// or a key a key cube holds (keys turned on). Then, collecting every cube that can be collected in any order
        /// (<see cref="MechanicCheck"/>, with the keys), each must open at some point: one whose cube or key is never
        /// reached opens nothing. Returns the openings for the board, or null when any is wrong.
        /// </summary>
        static RoadOpening[] CheckRoadRules(Checker c, List<RoadInfo> roads, PictureInfo p, OpenEdges? edges, KeysInfo keys, bool keysOn)
        {
            int n = p.Width * p.Height;
            bool bad = false;
            var names = new Dictionary<string, int>(StringComparer.Ordinal);
            if (keys != null)
                for (int k = 0; k < keys.Cubes.Count; k++)
                    if (!names.ContainsKey(keys.Cubes[k].Key)) names.Add(keys.Cubes[k].Key, k);
            var seen = new HashSet<(int, Side)>();
            var output = new RoadOpening[roads.Count];
            for (int k = 0; k < roads.Count; k++)
            {
                RoadInfo o = roads[k];
                string side = SideJson.ToJson(o.Side);
                if (o.Cell >= n)
                {
                    c.Error(IssueCodes.RoadCell, o.Path + "/cell", $"cell {o.Cell} is outside the {p.Width}x{p.Height} picture");
                    bad = true;
                }
                else if (!OnEdge(o.Cell, o.Side, p.Width, p.Height))
                {
                    c.Error(IssueCodes.RoadCell, o.Path + "/cell", $"cell {o.Cell} is not on the picture's {side} edge");
                    bad = true;
                }
                else if (!seen.Add((o.Cell, o.Side)))
                {
                    c.Error(IssueCodes.DuplicateRoad, o.Path, $"the {side} side of cell {o.Cell} opens twice");
                    bad = true;
                }
                else if (edges.HasValue && OpenFromStart(o.Side, edges.Value))
                {
                    c.Error(IssueCodes.RoadAlreadyOpen, o.Path + "/side",
                        $"the {side} edge is open from the start (edges \"{OpenEdgesJson.ToJson(edges.Value)}\"): nothing to open");
                    bad = true;
                }
                if (o.Collect.HasValue == (o.Key != null))
                {
                    c.Error(IssueCodes.RoadCondition, o.Path,
                        o.Collect.HasValue ? "an opening has one condition: \"collect\" or \"key\", not both" : "an opening needs a condition: \"collect\" (a cube's cell) or \"key\"");
                    bad = true;
                }
                else if (o.Collect.HasValue && (o.Collect.Value >= n || p.Cells[o.Collect.Value] == LevelDefinition.Empty))
                {
                    c.Error(IssueCodes.RoadCollectCell, o.Path + "/collect",
                        o.Collect.Value >= n ? $"cell {o.Collect.Value} is outside the {p.Width}x{p.Height} picture" : $"cell {o.Collect.Value} has no cube to collect");
                    bad = true;
                }
                else if (o.Key != null && !names.ContainsKey(o.Key))
                {
                    c.Error(IssueCodes.RoadUnknownKey, o.Path + "/key",
                        keysOn ? $"no key cube holds key \"{o.Key}\"" : $"key \"{o.Key}\" needs the \"{Mechanics.KeysName}\" mechanic and a cube holding it");
                    bad = true;
                }
                output[k] = new RoadOpening(o.Cell, o.Side, o.Collect ?? -1, o.Key != null && names.TryGetValue(o.Key, out int key) ? key : -1);
            }
            if (bad) return null;
            if (!edges.HasValue) return output;
            var cubes = new KeyCube[keys?.Cubes.Count ?? 0];
            for (int k = 0; k < cubes.Length; k++) cubes[k] = new KeyCube(keys.Cubes[k].Cell, k);
            var locks = new KeyLock[keys?.Locks.Count ?? 0];
            for (int k = 0; k < locks.Length; k++)
                locks[k] = new KeyLock(keys.Locks[k].Cell, names.TryGetValue(keys.Locks[k].Key, out int key) ? key : -1);
            MechanicCheck.Result result;
            try
            {
                result = MechanicCheck.Analyze(p.Width, p.Height, p.Cells, p.Palette.Length, edges.Value, new BoardRules(null, null, cubes, locks, null, output));
            }
            catch (ArgumentException)
            {
                return output; // the keys are wrong: CheckKeyRules says how
            }
            for (int k = 0; k < roads.Count; k++)
                if (result.RoadNeverOpens(k))
                    c.Error(IssueCodes.RoadNeverOpens, roads[k].Path,
                        roads[k].Collect.HasValue
                            ? $"the {SideJson.ToJson(roads[k].Side)} side of cell {roads[k].Cell} never opens: the cube in cell {roads[k].Collect.Value} can never be collected"
                            : $"the {SideJson.ToJson(roads[k].Side)} side of cell {roads[k].Cell} never opens: key \"{roads[k].Key}\" is never earned");
            return output;
        }

        /// <summary>Does cell <paramref name="i"/> lie on the picture's <paramref name="side"/> edge?</summary>
        static bool OnEdge(int i, Side side, int width, int height)
        {
            switch (side)
            {
                case Side.Top: return i / width == 0;
                case Side.Bottom: return i / width == height - 1;
                case Side.Left: return i % width == 0;
                default: return i % width == width - 1;
            }
        }

        /// <summary>Is this edge open from the start (cube-hunt's openSides)?</summary>
        static bool OpenFromStart(Side side, OpenEdges edges)
        {
            switch (side)
            {
                case Side.Bottom: return true;
                case Side.Top: return edges == OpenEdges.All;
                default: return edges != OpenEdges.Bottom;
            }
        }

        /// <summary>
        /// The cubes under others against the picture (Task 46): each under a cube of the picture (a cell has at most two
        /// cubes, so one entry per cell) and of a palette color. Nothing can strand one: collecting the top cube always
        /// uncovers it, reachable at once, so there is no dead end to look for. The tray counting them is S2.
        /// </summary>
        static void CheckStackedRules(Checker c, List<StackedInfo> stacked, PictureInfo p)
        {
            int n = p.Width * p.Height;
            var seen = new HashSet<int>();
            foreach (StackedInfo m in stacked)
            {
                if (m.Cell >= n || p.Cells[m.Cell] == LevelDefinition.Empty)
                    c.Error(IssueCodes.StackedCell, m.Path + "/cell",
                        m.Cell >= n ? $"cell {m.Cell} is outside the {p.Width}x{p.Height} picture" : $"cell {m.Cell} has no cube to stand on top");
                else if (!seen.Add(m.Cell))
                    c.Error(IssueCodes.DuplicateStackedCell, m.Path + "/cell", $"cell {m.Cell} has two cubes under it: a cell holds at most two");
                if (m.Color >= p.Palette.Length)
                    c.Error(IssueCodes.StackedColor, m.Path + "/color", $"{m.Color} is not a palette index 0..{p.Palette.Length - 1}");
            }
        }

        /// <summary>
        /// The keys and locks against the picture (Task 44): each key cube on a cube of the picture, each key name held by
        /// one cube and each cube holding one key; each lock inside the picture (on a cube: a locked cube; on an empty
        /// cell: a gate), no cell locked twice, and each naming a key a cube holds. A key that opens nothing is a warning.
        /// Then, collecting every cube that can be collected in any order (<see cref="MechanicCheck"/>), every key cube
        /// must be collected and every lock open, or the level could never be finished whatever the tray: a key behind
        /// its own lock, keys locking each other in a cycle, or a key walled in by gates it does not open.
        /// </summary>
        /// <param name="roads">The level's road openings (Task 47; empty for none), or null when they are wrong: then the
        /// dead-end check is skipped, since a key may be reachable only through one.</param>
        static void CheckKeyRules(Checker c, KeysInfo keys, PictureInfo p, OpenEdges? edges, RoadOpening[] roads)
        {
            int n = p.Width * p.Height;
            bool bad = false;
            var names = new Dictionary<string, int>(StringComparer.Ordinal);
            var keyCells = new HashSet<int>();
            for (int k = 0; k < keys.Cubes.Count; k++)
            {
                KeyInfo m = keys.Cubes[k];
                if (m.Cell >= n || p.Cells[m.Cell] == LevelDefinition.Empty)
                {
                    c.Error(IssueCodes.KeyCell, m.Path + "/cell",
                        m.Cell >= n ? $"cell {m.Cell} is outside the {p.Width}x{p.Height} picture" : $"cell {m.Cell} has no cube to hold a key");
                    bad = true;
                }
                else if (!keyCells.Add(m.Cell))
                {
                    c.Error(IssueCodes.DuplicateKeyCell, m.Path + "/cell", $"cell {m.Cell} holds two keys");
                    bad = true;
                }
                if (names.ContainsKey(m.Key))
                {
                    c.Error(IssueCodes.DuplicateKey, m.Path + "/key", $"key \"{m.Key}\" is held by two cubes");
                    bad = true;
                }
                else names.Add(m.Key, k);
            }
            var lockCells = new HashSet<int>();
            var used = new HashSet<string>(StringComparer.Ordinal);
            foreach (KeyInfo l in keys.Locks)
            {
                if (l.Cell >= n)
                {
                    c.Error(IssueCodes.LockCell, l.Path + "/cell", $"cell {l.Cell} is outside the {p.Width}x{p.Height} picture");
                    bad = true;
                }
                else if (!lockCells.Add(l.Cell))
                {
                    c.Error(IssueCodes.DuplicateLockCell, l.Path + "/cell", $"cell {l.Cell} is locked twice");
                    bad = true;
                }
                if (!names.ContainsKey(l.Key))
                {
                    c.Error(IssueCodes.UnknownKey, l.Path + "/key", $"no key cube holds key \"{l.Key}\"");
                    bad = true;
                }
                else used.Add(l.Key);
            }
            foreach (KeyInfo m in keys.Cubes)
                if (!used.Contains(m.Key) && names.TryGetValue(m.Key, out int first) && keys.Cubes[first] == m)
                    c.Warn(IssueCodes.KeyWithoutLock, m.Path, $"key \"{m.Key}\" opens no lock");
            if (bad || !edges.HasValue || roads == null) return;
            var cubes = new KeyCube[keys.Cubes.Count];
            for (int k = 0; k < cubes.Length; k++) cubes[k] = new KeyCube(keys.Cubes[k].Cell, k);
            var locks = new KeyLock[keys.Locks.Count];
            for (int k = 0; k < locks.Length; k++) locks[k] = new KeyLock(keys.Locks[k].Cell, names[keys.Locks[k].Key]);
            MechanicCheck.Result result = MechanicCheck.Analyze(p.Width, p.Height, p.Cells, p.Palette.Length, edges.Value, new BoardRules(null, null, cubes, locks, null, roads));
            foreach (KeyInfo m in keys.Cubes)
                if (result.KeyNeverCollected(m.Cell))
                    c.Error(IssueCodes.KeyNeverCollected, m.Path,
                        $"the key cube in cell {m.Cell} can never be collected, so key \"{m.Key}\" is never earned (it is behind its own lock, in a cycle of keys, or walled in)");
            foreach (KeyInfo l in keys.Locks)
                if (result.LockNeverOpens(l.Cell))
                    c.Error(IssueCodes.LockNeverOpens, l.Path,
                        $"the {(p.Cells[l.Cell] == LevelDefinition.Empty ? "gate" : "locked cube")} in cell {l.Cell} never opens: key \"{l.Key}\" is never earned");
        }

        /// <summary>
        /// The iced cubes against the picture (Task 43): each on a cube of the picture, none twice; then, collecting every
        /// cube that can be collected in any order (<see cref="MechanicCheck"/>), each must melt at some point, or the level
        /// could never be finished whatever the tray (for one, more layers than it has cubes next to it).
        /// </summary>
        static void CheckIceRules(Checker c, List<IceInfo> ice, PictureInfo p, OpenEdges? edges)
        {
            int n = p.Width * p.Height;
            var seen = new HashSet<int>();
            bool bad = false;
            foreach (IceInfo m in ice)
            {
                if (m.Cell >= n || p.Cells[m.Cell] == LevelDefinition.Empty)
                {
                    c.Error(IssueCodes.IceCell, m.Path + "/cell",
                        m.Cell >= n ? $"cell {m.Cell} is outside the {p.Width}x{p.Height} picture" : $"cell {m.Cell} has no cube");
                    bad = true;
                }
                else if (!seen.Add(m.Cell))
                {
                    c.Error(IssueCodes.DuplicateIceCell, m.Path + "/cell", $"cell {m.Cell} is iced twice");
                    bad = true;
                }
            }
            if (bad || !edges.HasValue) return;
            var cubes = new IceCube[ice.Count];
            for (int k = 0; k < cubes.Length; k++) cubes[k] = new IceCube(ice[k].Cell, ice[k].Layers);
            MechanicCheck.Result result = MechanicCheck.Analyze(p.Width, p.Height, p.Cells, p.Palette.Length, edges.Value, new BoardRules(null, cubes));
            foreach (IceInfo m in ice)
                if (result.NeverMelts(m.Cell))
                    c.Error(IssueCodes.IceNeverMelts, m.Path,
                        $"the cube in cell {m.Cell} can never melt: whatever is collected, {result.IceLeft(m.Cell)} of its {m.Layers} layers stay");
        }

        /// <summary>
        /// The mystery cubes against the picture: each on a cube of the picture, none twice; then, playing every cube that
        /// can be collected in any order (<see cref="MechanicCheck"/>), each must be revealed at some point, or the level
        /// could never be finished whatever the tray. A cube revealed by being exposed that is exposed from the start is
        /// never a mystery: a warning.
        /// </summary>
        static void CheckMysteryRules(Checker c, List<MysteryInfo> mystery, PictureInfo p, OpenEdges? edges)
        {
            int n = p.Width * p.Height;
            var seen = new HashSet<int>();
            bool bad = false;
            foreach (MysteryInfo m in mystery)
            {
                if (m.Cell >= n || p.Cells[m.Cell] == LevelDefinition.Empty)
                {
                    c.Error(IssueCodes.MysteryCell, m.Path + "/cell",
                        m.Cell >= n ? $"cell {m.Cell} is outside the {p.Width}x{p.Height} picture" : $"cell {m.Cell} has no cube");
                    bad = true;
                }
                else if (!seen.Add(m.Cell))
                {
                    c.Error(IssueCodes.DuplicateMysteryCell, m.Path + "/cell", $"cell {m.Cell} is a mystery cube twice");
                    bad = true;
                }
            }
            if (bad || !edges.HasValue) return;
            var cubes = new MysteryCube[mystery.Count];
            for (int k = 0; k < cubes.Length; k++) cubes[k] = new MysteryCube(mystery[k].Cell, mystery[k].Reveal);
            MechanicCheck.Result result = MechanicCheck.Analyze(p.Width, p.Height, p.Cells, p.Palette.Length, edges.Value, new BoardRules(cubes));
            foreach (MysteryInfo m in mystery)
            {
                if (result.NeverRevealed(m.Cell))
                    c.Error(IssueCodes.MysteryNeverRevealed, m.Path,
                        $"the cube in cell {m.Cell} can never be revealed: whatever is collected, its rule is never met");
                else if (result.RevealedAtStart(m.Cell))
                    c.Warn(IssueCodes.MysteryRevealedAtStart, m.Path,
                        $"the cube in cell {m.Cell} is exposed from the start, so it is revealed before the first move");
            }
        }

        static IEnumerable<string> Known()
        {
            foreach (MechanicDefinition m in Levels.Mechanics.All) yield return m.Name;
        }

        static bool CheckGeneration(Checker c, JsonValue v, out int? columns)
        {
            const string path = "/generation";
            columns = null;
            int before = c.Errors.Count;
            if (!c.Object(v, path, GenerationKeys, GenerationRequired)) return false;
            if (v.Has("seed")) c.Integer(v.Get("seed"), path + "/seed", 0, MaxSeed);
            if (v.Has("shuffle")) c.Number(v.Get("shuffle"), path + "/shuffle", 0, MaxShuffle);
            if (v.Has("targetWinRate")) c.Number(v.Get("targetWinRate"), path + "/targetWinRate", 0, 1);
            columns = v.Has("columns") ? c.Integer(v.Get("columns"), path + "/columns", MinColumns, MaxColumns) : GenerationSettings.DefaultColumns;
            if (v.Has("bigChance")) c.Number(v.Get("bigChance"), path + "/bigChance", 0, 1);
            foreach (string k in new[] { "minBlock", "maxBlock" })
            {
                if (!v.Has(k)) continue;
                if (c.Integer(v.Get(k), path + "/" + k, MinBlockSize, MaxBlockSize).HasValue)
                    c.Warn(IssueCodes.BlockSizeOverride, path + "/" + k, $"{k} overrides the derived crate sizes and is not always honoured (TS_BASELINE F-4)");
            }
            if (v.Has("candidates")) c.Integer(v.Get("candidates"), path + "/candidates", MinCandidates, MaxCandidates);
            return c.Errors.Count == before;
        }

        static void CheckDifficulty(Checker c, JsonValue v)
        {
            const string path = "/difficultyMetadata";
            if (!c.Object(v, path, DifficultyKeys, DifficultyRequired)) return;
            double? winRate = v.Has("winRate") ? c.Number(v.Get("winRate"), path + "/winRate", 0, 1) : null;
            DifficultyLabel? label = null;
            if (v.Has("label"))
            {
                string s = c.String(v.Get("label"), path + "/label");
                if (s != null)
                {
                    if (DifficultyLabels.TryParse(s, out DifficultyLabel parsed)) label = parsed;
                    else c.Error(IssueCodes.InvalidValue, path + "/label", $"\"{s}\" is not one of Easy, Medium, Hard, Expert");
                }
            }
            if (v.Has("randomGames")) c.Integer(v.Get("randomGames"), path + "/randomGames", MinRandomGames, MaxRandomGames);
            if (v.Has("greedy"))
            {
                JsonValue g = v.Get("greedy");
                const string gp = path + "/greedy";
                if (c.Object(g, gp, GreedyKeys, GreedyKeys))
                {
                    if (g.Has("solved")) c.Boolean(g.Get("solved"), gp + "/solved");
                    if (g.Has("ticks")) c.Integer(g.Get("ticks"), gp + "/ticks", 0, MaxSafeInteger);
                    if (g.Has("taps")) c.Integer(g.Get("taps"), gp + "/taps", 0, MaxSafeInteger);
                }
            }
            if (winRate.HasValue && label.HasValue && label.Value != DifficultyLabels.FromWinRate(winRate.Value))
                c.Error(IssueCodes.DifficultyLabelMismatch, path + "/label",
                    $"win rate {Format(winRate.Value)} is \"{DifficultyLabels.FromWinRate(winRate.Value)}\", not \"{label.Value}\"");
        }

        // ---- the model, from a document known to be valid ----

        /// <summary>
        /// The level in this JSON whatever its errors, or null when it cannot even be built: only for a draft the editor wrote
        /// itself (<see cref="Editing.LevelDraft.Reopen"/>), never for a file.
        /// </summary>
        internal static LevelDefinition BuildUnchecked(JsonValue root)
        {
            try
            {
                return Build(root);
            }
            catch (Exception e) when (e is InvalidOperationException || e is NullReferenceException || e is ArgumentException || e is KeyNotFoundException || e is InvalidCastException || e is FormatException)
            {
                return null;
            }
        }

        static LevelDefinition Build(JsonValue root)
        {
            JsonValue p = root.Get("picture");
            IReadOnlyList<JsonValue> rawPalette = p.Get("palette").Items;
            IReadOnlyList<JsonValue> rawCells = p.Get("cells").Items;
            var palette = new string[rawPalette.Count];
            for (int i = 0; i < palette.Length; i++) palette[i] = rawPalette[i].String;
            var cells = new int[rawCells.Count];
            for (int i = 0; i < cells.Length; i++) cells[i] = (int)rawCells[i].Number;
            OpenEdgesJson.TryParse(root.Get("edges").String, out OpenEdges edges);

            var level = new LevelDefinition
            {
                SchemaUri = root.Has("$schema") ? root.Get("$schema").String : null,
                SchemaVersion = (int)root.Get("schemaVersion").Number,
                LevelId = root.Get("levelId").String,
                ThemeId = root.Get("themeId").String,
                Name = root.Get("name").String,
                Picture = new PictureDefinition { Width = (int)p.Get("width").Number, Height = (int)p.Get("height").Number, Palette = palette, Cells = cells },
                Edges = edges,
                SlotCount = (int)root.Get("slotCount").Number,
                Extensions = root.Has("extensions") ? root.Get("extensions") : null,
            };

            if (root.Has("rules"))
            {
                JsonValue r = root.Get("rules");
                IReadOnlyList<JsonValue> names = r.Get("mechanics").Items;
                var rules = new LevelRules { Mechanics = new string[names.Count] };
                for (int k = 0; k < names.Count; k++) rules.Mechanics[k] = names[k].String;
                if (r.Has(Mechanics.MysteryName))
                {
                    IReadOnlyList<JsonValue> cubes = r.Get(Mechanics.MysteryName).Get("cubes").Items;
                    var list = new MysteryCubeDefinition[cubes.Count];
                    for (int k = 0; k < list.Length; k++)
                    {
                        MysteryRevealJson.TryParse(cubes[k].Get("reveal").String, out MysteryReveal reveal);
                        list[k] = new MysteryCubeDefinition((int)cubes[k].Get("cell").Number, reveal);
                    }
                    rules.Mystery = new MysteryRules { Cubes = list };
                }
                if (r.Has(Mechanics.IceName))
                {
                    IReadOnlyList<JsonValue> cubes = r.Get(Mechanics.IceName).Get("cubes").Items;
                    var list = new IceCubeDefinition[cubes.Count];
                    for (int k = 0; k < list.Length; k++)
                        list[k] = new IceCubeDefinition((int)cubes[k].Get("cell").Number, (int)cubes[k].Get("layers").Number);
                    rules.Ice = new IceRules { Cubes = list };
                }
                if (r.Has(Mechanics.KeysName))
                {
                    JsonValue k = r.Get(Mechanics.KeysName);
                    IReadOnlyList<JsonValue> cubes = k.Get("cubes").Items;
                    IReadOnlyList<JsonValue> locks = k.Get("locks").Items;
                    var keyList = new KeyCubeDefinition[cubes.Count];
                    for (int j = 0; j < keyList.Length; j++)
                        keyList[j] = new KeyCubeDefinition((int)cubes[j].Get("cell").Number, cubes[j].Get("key").String);
                    var lockList = new LockDefinition[locks.Count];
                    for (int j = 0; j < lockList.Length; j++)
                        lockList[j] = new LockDefinition((int)locks[j].Get("cell").Number, locks[j].Get("key").String);
                    rules.Keys = new KeyRules { Cubes = keyList, Locks = lockList };
                }
                if (r.Has(Mechanics.StackedName))
                {
                    IReadOnlyList<JsonValue> cubes = r.Get(Mechanics.StackedName).Get("cubes").Items;
                    var list = new StackedCubeDefinition[cubes.Count];
                    for (int k = 0; k < list.Length; k++)
                        list[k] = new StackedCubeDefinition((int)cubes[k].Get("cell").Number, (int)cubes[k].Get("color").Number);
                    rules.Stacked = new StackedRules { Cubes = list };
                }
                if (r.Has(Mechanics.RoadsName))
                {
                    IReadOnlyList<JsonValue> openings = r.Get(Mechanics.RoadsName).Get("openings").Items;
                    var list = new RoadOpeningDefinition[openings.Count];
                    for (int k = 0; k < list.Length; k++)
                    {
                        JsonValue o = openings[k];
                        SideJson.TryParse(o.Get("side").String, out Side side);
                        list[k] = new RoadOpeningDefinition((int)o.Get("cell").Number, side,
                            o.Has("collect") ? (int?)(int)o.Get("collect").Number : null, o.Has("key") ? o.Get("key").String : null);
                    }
                    rules.Roads = new RoadRules { Openings = list };
                }
                if (r.Has(Mechanics.BigTrucksName))
                    rules.BigTrucks = new BigTruckRules((int)r.Get(Mechanics.BigTrucksName).Get("cargoCapacity").Number);
                if (r.Has(Mechanics.ChallengeName))
                {
                    JsonValue ch = r.Get(Mechanics.ChallengeName);
                    var challenge = new ChallengeRules { Budget = (int)ch.Get("budget").Number };
                    foreach (KeyValuePair<string, JsonValue> a in ch.Get("actions").Members) challenge.Actions[a.Key] = (int)a.Value.Number;
                    rules.Challenge = challenge;
                }
                level.Rules = rules;
            }

            if (root.Has("tray"))
            {
                IReadOnlyList<JsonValue> cols = root.Get("tray").Get("columns").Items;
                var columns = new BlockDefinition[cols.Count][];
                for (int c = 0; c < cols.Count; c++)
                {
                    IReadOnlyList<JsonValue> blocks = cols[c].Items;
                    columns[c] = new BlockDefinition[blocks.Count];
                    for (int k = 0; k < blocks.Count; k++)
                    {
                        JsonValue x = blocks[k];
                        if (x.Has("colors"))
                        {
                            IReadOnlyList<JsonValue> q = x.Get("colors").Items;
                            var quota = new ColorQuota[q.Count];
                            for (int j = 0; j < quota.Length; j++) quota[j] = new ColorQuota((int)q[j].Get("color").Number, (int)q[j].Get("count").Number);
                            columns[c][k] = new BlockDefinition((int)x.Get("id").Number, quota);
                        }
                        else columns[c][k] = new BlockDefinition((int)x.Get("id").Number, (int)x.Get("color").Number, (int)x.Get("count").Number);
                    }
                }
                level.Tray = new TrayDefinition { Columns = columns };
            }

            if (root.Has("generation"))
            {
                JsonValue g = root.Get("generation");
                level.Generation = new GenerationSettings
                {
                    Seed = (int)g.Get("seed").Number,
                    Shuffle = g.Get("shuffle").Number,
                    TargetWinRate = g.Has("targetWinRate") ? g.Get("targetWinRate").Number : (double?)null,
                    Columns = g.Has("columns") ? (int)g.Get("columns").Number : (int?)null,
                    BigChance = g.Has("bigChance") ? g.Get("bigChance").Number : (double?)null,
                    MinBlock = g.Has("minBlock") ? (int)g.Get("minBlock").Number : (int?)null,
                    MaxBlock = g.Has("maxBlock") ? (int)g.Get("maxBlock").Number : (int?)null,
                    Candidates = g.Has("candidates") ? (int)g.Get("candidates").Number : (int?)null,
                };
            }

            if (root.Has("difficultyMetadata"))
            {
                JsonValue d = root.Get("difficultyMetadata");
                DifficultyLabels.TryParse(d.Get("label").String, out DifficultyLabel label);
                var meta = new DifficultyMetadata { WinRate = d.Get("winRate").Number, Label = label };
                if (d.Has("randomGames")) meta.RandomGames = (int)d.Get("randomGames").Number;
                if (d.Has("greedy"))
                {
                    JsonValue g = d.Get("greedy");
                    meta.Greedy = new GreedyResult { Solved = g.Get("solved").Boolean, Ticks = (int)g.Get("ticks").Number, Taps = (int)g.Get("taps").Number };
                }
                level.DifficultyMetadata = meta;
            }
            return level;
        }

        // ---- helpers ----

        static bool IsBlank(string s)
        {
            // Matches JavaScript's String.prototype.trim(): whitespace and line terminators, incl. U+FEFF.
            foreach (char ch in s)
                if (!char.IsWhiteSpace(ch) && ch != '﻿') return false;
            return true;
        }

        static string TypeOf(JsonValue v) => v == null ? "nothing" : v.TypeName;

        static string Describe(JsonValue v) => v.Kind == JsonKind.Number ? Format(v.Number) : v.TypeName;

        static string Format(double d) => d.ToString("R", CultureInfo.InvariantCulture);

        sealed class Checker
        {
            public readonly List<LevelIssue> Errors = new List<LevelIssue>();
            public readonly List<LevelIssue> Warnings = new List<LevelIssue>();

            public void Error(string code, string path, string message) => Errors.Add(new LevelIssue(code, path, message));
            public void Warn(string code, string path, string message) => Warnings.Add(new LevelIssue(code, path, message));

            public LevelReadResult Result(LevelDefinition level) => new LevelReadResult(level, Errors, Warnings);

            /// <summary>An object with exactly the allowed keys and all required ones. False if not an object.</summary>
            public bool Object(JsonValue v, string path, string[] allowed, string[] required)
            {
                if (!v.IsObject)
                {
                    Error(IssueCodes.WrongType, path, $"expected an object, got {v.TypeName}");
                    return false;
                }
                foreach (KeyValuePair<string, JsonValue> m in v.Members)
                    if (System.Array.IndexOf(allowed, m.Key) < 0) Error(IssueCodes.UnknownField, Pointer.At(path, m.Key), $"unknown field \"{m.Key}\"");
                foreach (string k in required)
                    if (!v.Has(k)) Error(IssueCodes.MissingField, Pointer.At(path, k), $"missing required field \"{k}\"");
                return true;
            }

            public int? Integer(JsonValue v, string path, double min, double max)
            {
                if (!v.IsInteger)
                {
                    Error(IssueCodes.WrongType, path, $"expected an integer, got {Describe(v)}");
                    return null;
                }
                if (v.Number < min || v.Number > max)
                {
                    Error(IssueCodes.OutOfRange, path, $"{Format(v.Number)} is outside {Format(min)}..{Format(max)}");
                    return null;
                }
                return (int)Math.Min(v.Number, int.MaxValue);
            }

            public double? Number(JsonValue v, string path, double min, double max)
            {
                if (v.Kind != JsonKind.Number)
                {
                    Error(IssueCodes.WrongType, path, $"expected a number, got {v.TypeName}");
                    return null;
                }
                if (!(v.Number >= min && v.Number <= max))
                {
                    Error(IssueCodes.OutOfRange, path, $"{Format(v.Number)} is outside {Format(min)}..{Format(max)}");
                    return null;
                }
                return v.Number;
            }

            public string String(JsonValue v, string path)
            {
                if (v.Kind != JsonKind.String)
                {
                    Error(IssueCodes.WrongType, path, $"expected a string, got {v.TypeName}");
                    return null;
                }
                return v.String;
            }

            public bool? Boolean(JsonValue v, string path)
            {
                if (v.Kind != JsonKind.Boolean)
                {
                    Error(IssueCodes.WrongType, path, $"expected a boolean, got {v.TypeName}");
                    return null;
                }
                return v.Boolean;
            }

            public IReadOnlyList<JsonValue> Array(JsonValue v, string path)
            {
                if (!v.IsArray)
                {
                    Error(IssueCodes.WrongType, path, $"expected an array, got {v.TypeName}");
                    return null;
                }
                return v.Items;
            }

            public IReadOnlyList<JsonValue> ArrayOfLength(JsonValue v, string path, int min, int max)
            {
                IReadOnlyList<JsonValue> a = Array(v, path);
                if (a == null) return null;
                if (a.Count < min || a.Count > max)
                {
                    Error(IssueCodes.OutOfRange, path, $"has {a.Count} items, expected {min}..{max}");
                    return null;
                }
                return a;
            }
        }
    }

    /// <summary>JSON Pointer (RFC 6901) building.</summary>
    public static class Pointer
    {
        public static string Escape(string token) => token.Replace("~", "~0").Replace("/", "~1");
        public static string At(string path, string key) => path + "/" + Escape(key);
        public static string At(string path, int index) => path + "/" + index.ToString(CultureInfo.InvariantCulture);
    }
}
