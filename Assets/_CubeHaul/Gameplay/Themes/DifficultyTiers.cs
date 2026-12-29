using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using CubeHaul.Levels.Json;

namespace CubeHaul.Gameplay.Themes
{
    /// <summary>
    /// Every level in five difficulties (docs/DIFFICULTY.md): Very Easy, Easy, Medium, Hard and Extreme. Each difficulty of a level
    /// is a level file of its own (the level's picture, busier the harder, and its own tray); <c>Levels/difficulties.json</c>
    /// says which files are a level's five:
    /// <code>
    /// { "format": "cubehaul.difficulties", "schemaVersion": 1, "levels": [
    ///   { "level": "fish", "tiers": ["fish-very-easy", "fish-easy", "fish-medium", "fish-hard", "fish-extreme"] }, … ] }
    /// </code>
    /// "level" is the id the themes list (the tile in the theme menu, its picture); the level's own file stays as it was
    /// (cube-hunt's, the published one, what saves from before difficulties won) and is not one of the five. An entry with
    /// <c>"background": "outside"</c> keeps the background's pattern outside the object (<see cref="OutsideOnly"/>). Read never
    /// throws: what it cannot use is left out and said in <see cref="Problems"/>. Engine-free.
    /// </summary>
    public sealed class DifficultyTiers
    {
        public const string Format = "cubehaul.difficulties";
        public const int CurrentSchemaVersion = 1;
        public const int Count = 5;

        /// <summary>The difficulties' names in files and ids ("fish-hard").</summary>
        public static readonly string[] Keys = { "very-easy", "easy", "medium", "hard", "extreme" };

        /// <summary>The difficulties' names on screen.</summary>
        public static readonly string[] Names = { "Very Easy", "Easy", "Medium", "Hard", "Extreme" };

        readonly List<string> order = new List<string>();
        readonly Dictionary<string, string[]> tiersOf = new Dictionary<string, string[]>(StringComparer.Ordinal);
        readonly Dictionary<string, (string level, int tier)> owner = new Dictionary<string, (string, int)>(StringComparer.Ordinal);
        readonly HashSet<string> outside = new HashSet<string>(StringComparer.Ordinal);
        readonly List<string> problems = new List<string>();

        const string Outside = "outside";

        /// <summary>The levels that have difficulties (the themes' ids), in the file's order.</summary>
        public IReadOnlyList<string> Levels => order;
        public IReadOnlyList<string> Problems => problems;

        public static string NameOf(int tier) => tier >= 0 && tier < Count ? Names[tier] : "";

        /// <summary>The ids of a level's five difficulties (Very Easy first), or null for a level without difficulties.</summary>
        public IReadOnlyList<string> TiersOf(string levelId) => levelId != null && tiersOf.TryGetValue(levelId, out string[] t) ? t : null;

        /// <summary>
        /// Whether the harder difficulties' pattern is on the outside of the level's picture only: its object has cells of the
        /// background's colour inside it (a letter on its tile, a window, a belly) that stay as they are
        /// (Levels.Editing.TierPictures.Background).
        /// </summary>
        public bool OutsideOnly(string levelId) => levelId != null && outside.Contains(levelId);

        /// <summary>Which level and difficulty a level file is. False for other files (the themes' levels among them).</summary>
        public bool TryFind(string levelId, out string level, out int tier)
        {
            if (levelId != null && owner.TryGetValue(levelId, out (string level, int tier) o))
            {
                level = o.level;
                tier = o.tier;
                return true;
            }
            level = null;
            tier = -1;
            return false;
        }

        /// <summary>Difficulties built in code (tests, tools). Each entry: the level's id and its five ids, Very Easy first.</summary>
        /// <param name="outsideOnly">The levels whose pattern stays outside the object (<see cref="OutsideOnly"/>); null: none.</param>
        public static DifficultyTiers Of(IEnumerable<KeyValuePair<string, string[]>> levels, Func<string, bool> outsideOnly = null)
        {
            var set = new DifficultyTiers();
            foreach (KeyValuePair<string, string[]> l in levels)
            {
                set.Add(l.Key, l.Value, "level \"" + l.Key + "\"");
                if (outsideOnly != null && set.tiersOf.ContainsKey(l.Key) && outsideOnly(l.Key)) set.outside.Add(l.Key);
            }
            return set;
        }

        void Add(string level, IReadOnlyList<string> tiers, string where)
        {
            if (string.IsNullOrWhiteSpace(level))
            {
                problems.Add(where + " has no level id; left out");
                return;
            }
            if (tiersOf.ContainsKey(level))
            {
                problems.Add(where + " appears twice; the second is left out");
                return;
            }
            if (tiers == null || tiers.Count != Count)
            {
                problems.Add(where + $" must list {Count} level ids (very-easy, easy, medium, hard, extreme); left out");
                return;
            }
            if (owner.ContainsKey(level))
            {
                problems.Add(where + ": it is already a difficulty of \"" + owner[level].level + "\"; left out");
                return;
            }
            var ids = new string[Count];
            for (int k = 0; k < Count; k++)
            {
                ids[k] = tiers[k];
                if (string.IsNullOrWhiteSpace(ids[k]))
                {
                    problems.Add(where + $": its {Keys[k]} level id is empty; left out");
                    return;
                }
                if (owner.ContainsKey(ids[k]) || tiersOf.ContainsKey(ids[k]))
                {
                    problems.Add(where + $": \"{ids[k]}\" is already a difficulty of \"{owner[ids[k]].level}\"; left out");
                    return;
                }
                for (int j = 0; j < k; j++)
                    if (ids[j] == ids[k])
                    {
                        problems.Add(where + $": \"{ids[k]}\" is listed twice; left out");
                        return;
                    }
            }
            order.Add(level);
            tiersOf[level] = ids;
            for (int k = 0; k < Count; k++) owner[ids[k]] = (level, k);
        }

        public static DifficultyTiers Read(string text)
        {
            var set = new DifficultyTiers();
            JsonValue root;
            try
            {
                root = JsonParser.Parse(text ?? "");
            }
            catch (Exception e)
            {
                set.problems.Add("difficulties file is not JSON: " + e.Message);
                return set;
            }
            if (!root.IsObject || root.Get("format")?.String != Format)
            {
                set.problems.Add("not a difficulties file (format \"" + Format + "\")");
                return set;
            }
            JsonValue version = root.Get("schemaVersion");
            if (version == null || !version.IsInteger || version.Number < 1 || version.Number > CurrentSchemaVersion)
                set.problems.Add($"difficulties schemaVersion must be 1..{CurrentSchemaVersion}");
            JsonValue list = root.Get("levels");
            if (list == null || !list.IsArray)
            {
                set.problems.Add("no levels list");
                return set;
            }
            for (int i = 0; i < list.Items.Count; i++)
            {
                JsonValue l = list.Items[i];
                string id = l.IsObject ? l.Get("level")?.String : null;
                string where = id != null ? $"level \"{id}\"" : $"entry {i + 1}";
                JsonValue tiers = l.IsObject ? l.Get("tiers") : null;
                var ids = new List<string>();
                if (tiers != null && tiers.IsArray)
                    foreach (JsonValue t in tiers.Items) ids.Add(t.Kind == JsonKind.String ? t.String : null);
                set.Add(id, tiers != null && tiers.IsArray ? ids : null, where);
                JsonValue background = l.IsObject ? l.Get("background") : null;
                if (background == null) continue;
                if (background.Kind != JsonKind.String || background.String != Outside) set.problems.Add(where + $": its background can only be \"{Outside}\"");
                else if (set.tiersOf.ContainsKey(id)) set.outside.Add(id);
            }
            return set;
        }

        /// <summary>The file's text: one level a line.</summary>
        public static string Write(DifficultyTiers set)
        {
            if (set == null) throw new ArgumentNullException(nameof(set));
            var sb = new StringBuilder();
            sb.Append("{\n  \"format\": ");
            JsonWriter.WriteString(sb, Format);
            sb.Append(",\n  \"schemaVersion\": ").Append(CurrentSchemaVersion.ToString(CultureInfo.InvariantCulture));
            sb.Append(",\n  \"levels\": [");
            for (int i = 0; i < set.order.Count; i++)
            {
                sb.Append(i == 0 ? "\n" : ",\n").Append("    { \"level\": ");
                JsonWriter.WriteString(sb, set.order[i]);
                sb.Append(", \"tiers\": [");
                string[] ids = set.tiersOf[set.order[i]];
                for (int k = 0; k < ids.Length; k++)
                {
                    if (k > 0) sb.Append(", ");
                    JsonWriter.WriteString(sb, ids[k]);
                }
                sb.Append("]");
                if (set.outside.Contains(set.order[i])) sb.Append(", \"background\": \"").Append(Outside).Append('"');
                sb.Append(" }");
            }
            sb.Append("\n  ]\n}\n");
            return sb.ToString();
        }
    }
}
