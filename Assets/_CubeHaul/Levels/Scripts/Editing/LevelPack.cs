using System;
using System.Collections.Generic;
using System.Globalization;
using CubeHaul.Domain;
using CubeHaul.Levels.Generation;
using CubeHaul.Levels.Images;
using CubeHaul.Levels.Json;

namespace CubeHaul.Levels.Editing
{
    /// <summary>
    /// One level of a pack: its picture file and the settings the Level Editor is given for it (Task 22). Building it
    /// is what the editor does by hand: Import PNG at this grid size, color count and alpha, fill in the level
    /// settings, Generate tray.
    /// </summary>
    public sealed class LevelPackEntry
    {
        public string LevelId { get; set; }
        public string Name { get; set; }
        public string ThemeId { get; set; }
        /// <summary>The picture, relative to the pack file.</summary>
        public string Image { get; set; }
        public int GridSize { get; set; } = LevelDraft.DefaultMaxSide;
        public int MaxColors { get; set; } = LevelDraft.DefaultMaxColors;
        public int AlphaThreshold { get; set; } = ImageQuantizer.DefaultAlphaThreshold;
        public OpenEdges Edges { get; set; } = OpenEdges.All;
        public int SlotCount { get; set; } = 5;
        public int Seed { get; set; } = 1;
        public double Shuffle { get; set; } = 0.2;
        public double TargetWinRate { get; set; } = 1;
        public int Columns { get; set; } = GenerationSettings.DefaultColumns;
        public int Candidates { get; set; } = GenerationSettings.DefaultCandidates;

        public override string ToString() => $"{LevelId} ({ThemeId}, {Image})";
    }

    /// <summary>
    /// A set of levels made from pictures (<c>cubehaul.level-pack</c>): the source of the starter pack in
    /// <c>LevelSources/starter-pack/pack.json</c>. The levels it builds are ordinary level files; the game never reads
    /// the pack.
    /// </summary>
    public sealed class LevelPack
    {
        public const string Format = "cubehaul.level-pack";
        public const int CurrentSchemaVersion = 1;

        public string Name { get; set; }
        public List<LevelPackEntry> Levels { get; } = new List<LevelPackEntry>();

        /// <summary>
        /// How the pack's levels are placed in their themes: "difficulty" (the default: by win rate among the theme's
        /// levels) or "pack" (in the pack's order, first in the theme: digits 0 to 9, say).
        /// </summary>
        public string ThemeOrder { get; set; } = OrderByDifficulty;

        public const string OrderByDifficulty = "difficulty", OrderByPack = "pack";

        /// <summary>Reads a pack file; <see cref="FormatException"/> naming every problem.</summary>
        public static LevelPack Read(string text)
        {
            JsonValue root;
            try
            {
                root = JsonParser.Parse(text ?? "");
            }
            catch (JsonParseException e)
            {
                throw new FormatException("the pack file is not JSON: " + e.Message);
            }
            var problems = new List<string>();
            if (!root.IsObject || root.Get("format")?.String != Format) throw new FormatException($"not a level pack (format \"{Format}\")");
            JsonValue version = root.Get("schemaVersion");
            if (version == null || !version.IsInteger || version.Number < 1 || version.Number > CurrentSchemaVersion)
                problems.Add($"schemaVersion must be 1..{CurrentSchemaVersion}");
            var pack = new LevelPack { Name = root.Get("name")?.String ?? "" };
            JsonValue order = root.Get("themeOrder");
            if (order != null)
            {
                if (order.Kind == JsonKind.String && (order.String == OrderByDifficulty || order.String == OrderByPack)) pack.ThemeOrder = order.String;
                else problems.Add($"themeOrder must be \"{OrderByDifficulty}\" or \"{OrderByPack}\"");
            }
            JsonValue list = root.Get("levels");
            if (list == null || !list.IsArray) problems.Add("no levels list");
            else
            {
                var ids = new HashSet<string>(StringComparer.Ordinal);
                for (int i = 0; i < list.Items.Count; i++)
                {
                    JsonValue l = list.Items[i];
                    string where = $"levels[{i}]";
                    if (!l.IsObject)
                    {
                        problems.Add(where + " is not an object");
                        continue;
                    }
                    var e = new LevelPackEntry
                    {
                        LevelId = l.Get("levelId")?.String,
                        Name = l.Get("name")?.String,
                        ThemeId = l.Get("themeId")?.String,
                        Image = l.Get("image")?.String,
                    };
                    if (!LevelDraft.IsValidId(e.LevelId)) problems.Add(where + ": levelId must be lower-case letters, digits, '-' or '_'");
                    else if (!ids.Add(e.LevelId)) problems.Add(where + $": levelId \"{e.LevelId}\" appears twice");
                    if (string.IsNullOrWhiteSpace(e.Name)) problems.Add(where + ": no name");
                    if (!LevelDraft.IsValidId(e.ThemeId)) problems.Add(where + ": themeId must be lower-case letters, digits, '-' or '_'");
                    if (string.IsNullOrWhiteSpace(e.Image)) problems.Add(where + ": no image");
                    e.GridSize = Int(l, "gridSize", e.GridSize, ImageScaler.MinSide, LevelValidator.MaxSide, where, problems);
                    e.MaxColors = Int(l, "maxColors", e.MaxColors, 1, LevelValidator.MaxPalette, where, problems);
                    e.AlphaThreshold = Int(l, "alphaThreshold", e.AlphaThreshold, 1, 255, where, problems);
                    e.SlotCount = Int(l, "slotCount", e.SlotCount, LevelValidator.MinSlots, LevelValidator.MaxSlots, where, problems);
                    e.Seed = Int(l, "seed", e.Seed, 0, int.MaxValue, where, problems);
                    e.Columns = Int(l, "columns", e.Columns, LevelValidator.MinColumns, LevelValidator.MaxColumns, where, problems);
                    e.Candidates = Int(l, "candidates", e.Candidates, LevelValidator.MinCandidates, LevelValidator.MaxCandidates, where, problems);
                    e.Shuffle = Number(l, "shuffle", e.Shuffle, 0, LevelValidator.MaxShuffle, where, problems);
                    e.TargetWinRate = Number(l, "targetWinRate", e.TargetWinRate, 0, 1, where, problems);
                    JsonValue edges = l.Get("edges");
                    if (edges != null)
                    {
                        if (edges.Kind == JsonKind.String && OpenEdgesJson.TryParse(edges.String, out OpenEdges parsed)) e.Edges = parsed;
                        else problems.Add(where + ": edges must be \"all\", \"sides\" or \"bottom\"");
                    }
                    pack.Levels.Add(e);
                }
            }
            if (problems.Count > 0) throw new FormatException(string.Join("\n", problems));
            return pack;
        }

        public LevelPackEntry Find(string levelId) => Levels.Find(e => e.LevelId == levelId);

        /// <summary>
        /// The draft the Level Editor makes of the entry's picture (pixels as Texture2D gives them when
        /// <paramref name="bottomUp"/>), with the entry's settings, before Generate.
        /// </summary>
        public static LevelDraft Draft(LevelPackEntry entry, byte[] rgba, int width, int height, bool bottomUp)
        {
            if (entry == null) throw new ArgumentNullException(nameof(entry));
            LevelDraft draft = LevelDraft.FromImage(rgba, width, height, bottomUp, entry.Name, entry.GridSize, entry.MaxColors, entry.AlphaThreshold);
            draft.LevelId = entry.LevelId;
            draft.ThemeId = entry.ThemeId;
            draft.Name = entry.Name;
            draft.Edges = entry.Edges;
            draft.SlotCount = entry.SlotCount;
            draft.Seed = entry.Seed;
            draft.Shuffle = entry.Shuffle;
            draft.TargetWinRate = entry.TargetWinRate;
            draft.Columns = entry.Columns;
            draft.Candidates = entry.Candidates;
            return draft;
        }

        /// <summary>The entry's draft from its PNG file's bytes, generated: the level, with what kept it from being playable.</summary>
        public static LevelDraft Build(LevelPackEntry entry, byte[] png, out List<string> problems)
        {
            RgbaImage image = PngCodec.Decode(png);
            LevelDraft draft = Draft(entry, image.Rgba, image.Width, image.Height, bottomUp: false);
            draft.Generate();
            problems = draft.Problems();
            return draft;
        }

        static int Int(JsonValue o, string key, int fallback, int min, int max, string where, List<string> problems)
        {
            JsonValue v = o.Get(key);
            if (v == null) return fallback;
            if (v.IsInteger && v.Number >= min && v.Number <= max) return (int)v.Number;
            problems.Add(string.Format(CultureInfo.InvariantCulture, "{0}: {1} must be a whole number {2}..{3}", where, key, min, max));
            return fallback;
        }

        static double Number(JsonValue o, string key, double fallback, double min, double max, string where, List<string> problems)
        {
            JsonValue v = o.Get(key);
            if (v == null) return fallback;
            if (v.Kind == JsonKind.Number && v.Number >= min && v.Number <= max) return v.Number;
            problems.Add(string.Format(CultureInfo.InvariantCulture, "{0}: {1} must be a number {2}..{3}", where, key, min, max));
            return fallback;
        }
    }
}
