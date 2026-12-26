using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using CubeHaul.Gameplay.Economy;
using CubeHaul.Levels.Json;

namespace CubeHaul.Gameplay.Achievements
{
    /// <summary>What an achievement counts (docs/ACHIEVEMENTS.md §2), always from what the save keeps of levels won.</summary>
    public enum AchievementKind
    {
        /// <summary>Different levels won; a level's difficulties count once.</summary>
        Levels,
        /// <summary>Themes with every level won.</summary>
        Themes,
        /// <summary>The cubes of the levels won, each level (and difficulty) once.</summary>
        Cubes,
        /// <summary>Different levels won with 3 stars, which is a win without any booster.</summary>
        PerfectLevels,
    }

    /// <summary>
    /// One achievement (Task 53): an id kept in the save, its version, its texts, what it counts, how many are needed and
    /// its coins. Immutable. Engine-free.
    /// </summary>
    public sealed class AchievementDefinition
    {
        public AchievementDefinition(string id, int version, string name, string text, AchievementKind kind, int target, int coins)
        {
            if (!AchievementCatalog.IsValidId(id)) throw new ArgumentException($"\"{id}\" is not an achievement id (a-z, 0-9 and '-')", nameof(id));
            if (version < 1) throw new ArgumentOutOfRangeException(nameof(version), "1 or more");
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("no name", nameof(name));
            if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("no text", nameof(text));
            if (target < 1 || target > AchievementCatalog.MaxTarget) throw new ArgumentOutOfRangeException(nameof(target), $"1 to {AchievementCatalog.MaxTarget}");
            if (coins < 0 || coins > EconomyConfig.MaxAmount) throw new ArgumentOutOfRangeException(nameof(coins), $"0 to {EconomyConfig.MaxAmount}");
            Id = id;
            Version = version;
            Name = name;
            Text = text;
            Kind = kind;
            Target = target;
            Coins = coins;
        }

        /// <summary>The id kept in the save; never changes or is used again once published.</summary>
        public string Id { get; }
        /// <summary>Goes up when what it asks for changes. Who has it keeps it, and is not paid again.</summary>
        public int Version { get; }
        public string Name { get; }
        /// <summary>What to do, as the player reads it.</summary>
        public string Text { get; }
        public AchievementKind Kind { get; }
        public int Target { get; }
        /// <summary>The coins it gives once, with the economy on; 0: none.</summary>
        public int Coins { get; }
        /// <summary>The id of its one reward, "achievement-levels-10": the source of its coin transaction.</summary>
        public string GrantId => "achievement-" + Id;

        public override string ToString() => $"{Id} v{Version} ({AchievementCatalog.KindName(Kind)} {Target}, {Coins} coins)";
    }

    /// <summary>The achievements in the order the screen lists them, from achievements.json. Immutable. Engine-free.</summary>
    public sealed class AchievementCatalog
    {
        public const string Format = "cubehaul.achievements";
        public const int SchemaVersion = 1;
        public const int MaxTarget = 100_000_000;

        static readonly Regex IdPattern = new Regex("^[a-z0-9]+(-[a-z0-9]+)*$");
        static readonly string[] Fields = { "id", "version", "name", "text", "kind", "target", "coins" };

        readonly List<AchievementDefinition> list = new List<AchievementDefinition>();
        readonly Dictionary<string, AchievementDefinition> byId = new Dictionary<string, AchievementDefinition>(StringComparer.Ordinal);

        public AchievementCatalog(IEnumerable<AchievementDefinition> achievements)
        {
            if (achievements == null) throw new ArgumentNullException(nameof(achievements));
            foreach (AchievementDefinition a in achievements)
            {
                if (a == null) throw new ArgumentException("a null achievement", nameof(achievements));
                if (byId.ContainsKey(a.Id)) throw new ArgumentException($"achievement \"{a.Id}\" twice", nameof(achievements));
                byId[a.Id] = a;
                list.Add(a);
            }
        }

        public IReadOnlyList<AchievementDefinition> Achievements => list;
        public int Count => list.Count;

        /// <summary>The achievement with this id, or null.</summary>
        public AchievementDefinition Find(string id) => id != null && byId.TryGetValue(id, out AchievementDefinition a) ? a : null;

        public static bool IsValidId(string id) => id != null && id.Length <= 40 && IdPattern.IsMatch(id);

        public static string KindName(AchievementKind kind)
        {
            switch (kind)
            {
                case AchievementKind.Levels: return "levels";
                case AchievementKind.Themes: return "themes";
                case AchievementKind.Cubes: return "cubes";
                case AchievementKind.PerfectLevels: return "perfect-levels";
                default: throw new ArgumentOutOfRangeException(nameof(kind));
            }
        }

        static bool TryKind(string name, out AchievementKind kind)
        {
            foreach (AchievementKind k in (AchievementKind[])Enum.GetValues(typeof(AchievementKind)))
                if (KindName(k) == name)
                {
                    kind = k;
                    return true;
                }
            kind = AchievementKind.Levels;
            return false;
        }

        /// <summary>
        /// Reads achievements.json:
        /// <code>
        /// { "format": "cubehaul.achievements", "schemaVersion": 1,
        ///   "achievements": [ { "id": "levels-10", "version": 1, "name": "Regular Driver", "text": "Win 10 levels.",
        ///                       "kind": "levels", "target": 10, "coins": 25 } ] }
        /// </code>
        /// Kinds: levels, themes, cubes, perfect-levels. Every field is needed. A file with problems is not used (null).
        /// </summary>
        public static AchievementCatalog Read(string text, out IReadOnlyList<string> problems)
        {
            var issues = new List<string>();
            problems = issues;
            JsonValue root;
            try
            {
                root = JsonParser.Parse(text ?? "");
            }
            catch (Exception e)
            {
                issues.Add("not JSON: " + e.Message);
                return null;
            }
            if (!root.IsObject)
            {
                issues.Add("not a JSON object");
                return null;
            }
            if (StringOf(root, "format") != Format) issues.Add("not a CubeHaul achievements file");
            JsonValue version = root.Get("schemaVersion");
            if (version == null || !version.IsInteger || version.Number != SchemaVersion) issues.Add($"schemaVersion must be {SchemaVersion}");
            foreach (KeyValuePair<string, JsonValue> m in root.Members)
                if (m.Key != "format" && m.Key != "schemaVersion" && m.Key != "achievements") issues.Add($"unknown field \"{m.Key}\"");
            var read = new List<AchievementDefinition>();
            JsonValue array = root.Get("achievements");
            if (array == null || !array.IsArray || array.Items.Count == 0) issues.Add("no achievements");
            else
            {
                var seen = new HashSet<string>(StringComparer.Ordinal);
                for (int i = 0; i < array.Items.Count; i++)
                {
                    AchievementDefinition a = ReadOne(array.Items[i], $"achievement {i + 1}", issues);
                    if (a == null) continue;
                    if (seen.Add(a.Id)) read.Add(a);
                    else issues.Add($"achievement \"{a.Id}\" twice");
                }
            }
            return issues.Count == 0 ? new AchievementCatalog(read) : null;
        }

        static AchievementDefinition ReadOne(JsonValue o, string at, List<string> issues)
        {
            if (!o.IsObject)
            {
                issues.Add($"{at}: not an object");
                return null;
            }
            int before = issues.Count;
            foreach (KeyValuePair<string, JsonValue> m in o.Members)
                if (Array.IndexOf(Fields, m.Key) < 0) issues.Add($"{at}: unknown field \"{m.Key}\"");
            string id = StringOf(o, "id"), name = StringOf(o, "name"), text = StringOf(o, "text"), kindName = StringOf(o, "kind");
            if (!IsValidId(id)) issues.Add($"{at}: \"{id}\" is not an id (a-z, 0-9 and '-')");
            if (string.IsNullOrWhiteSpace(name)) issues.Add($"{at}: no name");
            if (string.IsNullOrWhiteSpace(text)) issues.Add($"{at}: no text");
            if (!TryKind(kindName, out AchievementKind kind)) issues.Add($"{at}: unknown kind \"{kindName}\"");
            int version = IntOf(o, "version", 1, int.MaxValue, at, issues);
            int target = IntOf(o, "target", 1, MaxTarget, at, issues);
            int coins = IntOf(o, "coins", 0, EconomyConfig.MaxAmount, at, issues);
            return issues.Count == before ? new AchievementDefinition(id, version, name, text, kind, target, coins) : null;
        }

        static string StringOf(JsonValue o, string key)
        {
            JsonValue v = o.Get(key);
            return v != null && v.Kind == JsonKind.String ? v.String : null;
        }

        static int IntOf(JsonValue o, string key, int min, int max, string at, List<string> issues)
        {
            JsonValue v = o.Get(key);
            if (v != null && v.IsInteger && v.Number >= min && v.Number <= max) return (int)v.Number;
            issues.Add($"{at}: {key} must be {min} to {max}");
            return min;
        }
    }
}
