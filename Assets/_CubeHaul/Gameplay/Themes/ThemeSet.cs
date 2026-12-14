using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using CubeHaul.Gameplay.Grid;
using CubeHaul.Levels.Json;

namespace CubeHaul.Gameplay.Themes
{
    /// <summary>
    /// How a theme looks (Task 20, docs/THEMES.md): only the look; the rules are the same C# GameEngine for every theme.
    /// The pictures are the theme's levels; these are the colors around them and the truck model variant.
    /// </summary>
    public sealed class ThemeVisual
    {
        /// <summary>The level whose picture is the theme card's cover (one of its levels).</summary>
        public string Cover { get; set; }
        /// <summary>The theme card's color, and the darker shade under it.</summary>
        public PaletteColor CardColor { get; set; } = PaletteColor.Parse("#8a8f99");
        public PaletteColor CardShade { get; set; } = PaletteColor.Parse("#5b5f68");
        /// <summary>The cream board the picture stands on.</summary>
        public PaletteColor BoardColor { get; set; } = PaletteColor.Parse("#e9dcc6");
        /// <summary>Multiplies the wooden table's color (white: as it is).</summary>
        public PaletteColor TableTint { get; set; } = PaletteColor.Parse("#ffffff");
        /// <summary>The truck model variant (ThemeLibrary maps it to a prefab); "standard" is the built-in truck.</summary>
        public string TruckVariant { get; set; } = StandardTruck;
        /// <summary>
        /// The theme's surroundings (Task 39, docs/ENVIRONMENTS.md): an id of the environments catalog ("wild",
        /// "garden"...). Null: the plain wooden table. An id the catalog does not have also shows the table.
        /// </summary>
        public string Environment { get; set; }

        public const string StandardTruck = "standard";
    }

    /// <summary>One theme: its id, name, levels in play order, what opens it, and its look.</summary>
    public sealed class ThemeDefinition
    {
        public string ThemeId { get; set; }
        public string Name { get; set; }
        /// <summary>Levels of the theme before it the player must complete to open it (0: open from the start).</summary>
        public int UnlockAfter { get; set; }
        /// <summary>The theme's level ids, in play order.</summary>
        public IReadOnlyList<string> LevelIds { get; set; } = new string[0];
        public ThemeVisual Visual { get; set; } = new ThemeVisual();

        public override string ToString() => $"{ThemeId} ({Name}, {LevelIds.Count} levels)";
    }

    /// <summary>
    /// The game's themes in order (Task 20, docs/THEMES.md), read from <c>Levels/themes.json</c>. Reading never throws:
    /// an entry that cannot be used (no id, a repeated id, a bad color) is left out or given a default, and reported in
    /// <see cref="Problems"/>, so a mistake in the file shows up in tests and in the console, never as a crash.
    /// Engine-free.
    /// </summary>
    public sealed class ThemeSet
    {
        public const string Format = "cubehaul.themes";
        /// <summary>2 (Task 39): a theme's visual may name its environment. Files of version 1 read as before.</summary>
        public const int CurrentSchemaVersion = 2;

        readonly List<ThemeDefinition> themes = new List<ThemeDefinition>();
        readonly List<string> problems = new List<string>();

        public IReadOnlyList<ThemeDefinition> Themes => themes;
        /// <summary>
        /// Levels kept but no longer played (the file's "retired" list): their files, locks and difficulties stay as they
        /// were published, no theme lists them and the game never opens them. cube-hunt's 29 x 29 Strawberry, whose place
        /// a 36 x 36 strawberry took (docs/THEMES.md). Empty when the file has none.
        /// </summary>
        public IReadOnlyList<string> Retired { get; private set; } = new string[0];
        /// <summary>What was wrong with the file (empty when it is right).</summary>
        public IReadOnlyList<string> Problems => problems;
        public int Count => themes.Count;

        public ThemeDefinition Find(string themeId)
        {
            if (themeId == null) return null;
            foreach (ThemeDefinition t in themes)
                if (string.Equals(t.ThemeId, themeId, StringComparison.Ordinal)) return t;
            return null;
        }

        public int IndexOf(string themeId)
        {
            for (int i = 0; i < themes.Count; i++)
                if (string.Equals(themes[i].ThemeId, themeId, StringComparison.Ordinal)) return i;
            return -1;
        }

        /// <summary>Themes built in code (tests, tools).</summary>
        public static ThemeSet Of(params ThemeDefinition[] definitions)
        {
            var set = new ThemeSet();
            foreach (ThemeDefinition d in definitions) set.themes.Add(d);
            return set;
        }

        /// <summary>The same themes with <paramref name="levelIds"/> as the retired levels (tools carry them over).</summary>
        public ThemeSet WithRetired(IEnumerable<string> levelIds)
        {
            var copy = Of(themes.ToArray());
            copy.problems.AddRange(problems);
            copy.Retired = (levelIds ?? Enumerable.Empty<string>()).ToList();
            return copy;
        }

        /// <summary>
        /// The same themes with <paramref name="levelId"/> played last in theme <paramref name="themeId"/> (taken out of any
        /// other theme first). The level editor's "add to catalog" (Task 21). Unchanged if the theme does not exist.
        /// </summary>
        public ThemeSet WithLevel(string themeId, string levelId)
        {
            var copy = new ThemeSet();
            copy.problems.AddRange(problems);
            foreach (ThemeDefinition t in themes)
            {
                var ids = t.LevelIds.Where(id => id != levelId).ToList();
                if (t.ThemeId == themeId) ids.Add(levelId);
                copy.themes.Add(new ThemeDefinition { ThemeId = t.ThemeId, Name = t.Name, UnlockAfter = t.UnlockAfter, LevelIds = ids, Visual = t.Visual });
            }
            copy.Retired = Retired.Where(id => id != levelId).ToList();
            return Find(themeId) != null ? copy : this;
        }

        /// <summary>The themes file's text, in the layout of Levels/themes.json (Read then Write gives the file back).</summary>
        public static string Write(ThemeSet set)
        {
            if (set == null) throw new ArgumentNullException(nameof(set));
            var sb = new StringBuilder();
            sb.Append("{\n  \"format\": ");
            JsonWriter.WriteString(sb, Format);
            sb.Append(",\n  \"schemaVersion\": ").Append(CurrentSchemaVersion.ToString(CultureInfo.InvariantCulture));
            sb.Append(",\n  \"themes\": [");
            for (int i = 0; i < set.themes.Count; i++)
            {
                ThemeDefinition t = set.themes[i];
                sb.Append(i == 0 ? "\n" : ",\n").Append("    {\n      \"themeId\": ");
                JsonWriter.WriteString(sb, t.ThemeId);
                sb.Append(",\n      \"name\": ");
                JsonWriter.WriteString(sb, t.Name);
                sb.Append(",\n      \"unlockAfter\": ").Append(t.UnlockAfter.ToString(CultureInfo.InvariantCulture));
                sb.Append(",\n      \"levels\": [");
                for (int k = 0; k < t.LevelIds.Count; k++)
                {
                    if (k > 0) sb.Append(", ");
                    JsonWriter.WriteString(sb, t.LevelIds[k]);
                }
                sb.Append("],\n      \"visual\": { ");
                ThemeVisual v = t.Visual ?? new ThemeVisual();
                if (!string.IsNullOrEmpty(v.Cover))
                {
                    sb.Append("\"cover\": ");
                    JsonWriter.WriteString(sb, v.Cover);
                    sb.Append(", ");
                }
                sb.Append("\"cardColor\": ");
                JsonWriter.WriteString(sb, v.CardColor.ToString());
                sb.Append(", \"cardShade\": ");
                JsonWriter.WriteString(sb, v.CardShade.ToString());
                sb.Append(", \"boardColor\": ");
                JsonWriter.WriteString(sb, v.BoardColor.ToString());
                sb.Append(", \"tableTint\": ");
                JsonWriter.WriteString(sb, v.TableTint.ToString());
                sb.Append(", \"truckVariant\": ");
                JsonWriter.WriteString(sb, v.TruckVariant ?? ThemeVisual.StandardTruck);
                if (!string.IsNullOrEmpty(v.Environment))
                {
                    sb.Append(", \"environment\": ");
                    JsonWriter.WriteString(sb, v.Environment);
                }
                sb.Append(" }\n    }");
            }
            sb.Append("\n  ]");
            if (set.Retired.Count > 0)
            {
                sb.Append(",\n  \"retired\": [");
                for (int k = 0; k < set.Retired.Count; k++)
                {
                    if (k > 0) sb.Append(", ");
                    JsonWriter.WriteString(sb, set.Retired[k]);
                }
                sb.Append("]");
            }
            sb.Append("\n}\n");
            return sb.ToString();
        }

        public static ThemeSet Read(string text)
        {
            var set = new ThemeSet();
            JsonValue root;
            try
            {
                root = JsonParser.Parse(text ?? "");
            }
            catch (Exception e)
            {
                set.problems.Add("themes file is not JSON: " + e.Message);
                return set;
            }
            if (!root.IsObject || root.Get("format")?.String != Format)
            {
                set.problems.Add("not a themes file (format \"" + Format + "\")");
                return set;
            }
            JsonValue version = root.Get("schemaVersion");
            if (version == null || !version.IsInteger || version.Number > CurrentSchemaVersion)
                set.problems.Add($"themes schemaVersion must be 1..{CurrentSchemaVersion}");
            JsonValue list = root.Get("themes");
            if (list == null || !list.IsArray)
            {
                set.problems.Add("no themes list");
                return set;
            }
            var seen = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < list.Items.Count; i++)
            {
                JsonValue t = list.Items[i];
                string where = $"theme {i + 1}";
                string id = t.IsObject ? t.Get("themeId")?.String : null;
                if (string.IsNullOrWhiteSpace(id))
                {
                    set.problems.Add(where + " has no themeId; left out");
                    continue;
                }
                where = $"theme \"{id}\"";
                if (!seen.Add(id))
                {
                    set.problems.Add(where + " appears twice; the second is left out");
                    continue;
                }
                var def = new ThemeDefinition { ThemeId = id, Name = t.Get("name")?.String };
                if (string.IsNullOrWhiteSpace(def.Name))
                {
                    set.problems.Add(where + " has no name; its id is shown");
                    def.Name = id;
                }
                JsonValue unlock = t.Get("unlockAfter");
                if (unlock != null && unlock.IsInteger && unlock.Number >= 0 && unlock.Number <= 1000) def.UnlockAfter = (int)unlock.Number;
                else if (unlock != null) set.problems.Add(where + ": unlockAfter must be a whole number 0..1000; 0 is used");
                var ids = new List<string>();
                JsonValue levels = t.Get("levels");
                if (levels != null && levels.IsArray)
                {
                    foreach (JsonValue l in levels.Items)
                    {
                        if (l.Kind == JsonKind.String && l.String.Length > 0) ids.Add(l.String);
                        else set.problems.Add(where + ": a level id is not a non-empty string; left out");
                    }
                }
                else set.problems.Add(where + " has no levels list");
                def.LevelIds = ids;
                def.Visual = ReadVisual(t.Get("visual"), where, set.problems);
                set.themes.Add(def);
            }
            JsonValue retired = root.Get("retired");
            if (retired != null)
            {
                var ids = new List<string>();
                if (retired.IsArray)
                    foreach (JsonValue l in retired.Items)
                    {
                        if (l.Kind == JsonKind.String && l.String.Length > 0 && !ids.Contains(l.String)) ids.Add(l.String);
                        else set.problems.Add("retired: a level id is not a non-empty string, or appears twice; left out");
                    }
                else set.problems.Add("retired is not a list of level ids");
                set.Retired = ids;
            }
            return set;
        }

        static ThemeVisual ReadVisual(JsonValue v, string where, List<string> problems)
        {
            var visual = new ThemeVisual();
            if (v == null || !v.IsObject) return visual;
            visual.Cover = v.Get("cover")?.String;
            visual.CardColor = Color(v, "cardColor", visual.CardColor, where, problems);
            visual.CardShade = Color(v, "cardShade", visual.CardShade, where, problems);
            visual.BoardColor = Color(v, "boardColor", visual.BoardColor, where, problems);
            visual.TableTint = Color(v, "tableTint", visual.TableTint, where, problems);
            string truck = v.Get("truckVariant")?.String;
            if (!string.IsNullOrWhiteSpace(truck)) visual.TruckVariant = truck;
            JsonValue environment = v.Get("environment");
            if (environment != null)
            {
                if (environment.Kind == JsonKind.String && Environments.EnvironmentCatalog.IsValidId(environment.String)) visual.Environment = environment.String;
                else problems.Add($"{where}: environment is not an environment id (a-z, 0-9 and '-'); the table is used");
            }
            return visual;
        }

        static PaletteColor Color(JsonValue v, string key, PaletteColor fallback, string where, List<string> problems)
        {
            JsonValue c = v.Get(key);
            if (c == null) return fallback;
            if (c.Kind == JsonKind.String && PaletteColor.TryParse(c.String, out PaletteColor parsed)) return parsed;
            problems.Add($"{where}: {key} is not a #rrggbb color; the default is used");
            return fallback;
        }
    }
}
