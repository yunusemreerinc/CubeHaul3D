using System;
using System.Globalization;
using System.Text;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Levels.Json;

namespace CubeHaul.Gameplay.Settings
{
    public readonly struct SettingsReadResult
    {
        public SettingsReadResult(ProgressReadStatus status, PlayerSettings settings, int schemaVersion, string problem)
        {
            Status = status;
            Settings = settings;
            SchemaVersion = schemaVersion;
            Problem = problem;
        }

        public ProgressReadStatus Status { get; }
        public PlayerSettings Settings { get; }
        public int SchemaVersion { get; }
        public string Problem { get; }
        public bool Ok => Status == ProgressReadStatus.Ok;
    }

    /// <summary>
    /// The settings file's text (Task 23), as the progress save's (Task 19): versioned JSON with a checksum, so a file
    /// cut short or edited by hand is recognised and never half-used.
    /// <code>
    /// { "format": "cubehaul.settings", "schemaVersion": 1, "sound": true, "music": true, "vibration": true,
    ///   "colorSymbols": false, "reducedMotion": false, "effects": "full", "checksum": "1f0c55ab" }
    /// </code>
    /// A setting a newer version added and this one does not know is ignored; one that is missing keeps its default.
    /// </summary>
    public static class SettingsCodec
    {
        public const string Format = "cubehaul.settings";

        public static string Write(PlayerSettings s)
        {
            if (s == null) throw new ArgumentNullException(nameof(s));
            var sb = new StringBuilder();
            sb.Append("{\n  \"format\": ");
            JsonWriter.WriteString(sb, Format);
            sb.Append(",\n  \"schemaVersion\": ").Append(PlayerSettings.CurrentSchemaVersion.ToString(CultureInfo.InvariantCulture));
            sb.Append(",\n  \"sound\": ").Append(Bool(s.Sound));
            sb.Append(",\n  \"music\": ").Append(Bool(s.Music));
            sb.Append(",\n  \"vibration\": ").Append(Bool(s.Vibration));
            sb.Append(",\n  \"colorSymbols\": ").Append(Bool(s.ColorSymbols));
            sb.Append(",\n  \"reducedMotion\": ").Append(Bool(s.ReducedMotion));
            sb.Append(",\n  \"effects\": ");
            JsonWriter.WriteString(sb, EffectsName(s.Effects));
            sb.Append(",\n  \"checksum\": ");
            JsonWriter.WriteString(sb, Checksum(PlayerSettings.CurrentSchemaVersion, s));
            sb.Append("\n}\n");
            return sb.ToString();
        }

        public static SettingsReadResult Read(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return Corrupt("empty", 0);
            JsonValue root;
            try
            {
                root = JsonParser.Parse(text);
            }
            catch (Exception e)
            {
                return Corrupt("not JSON: " + e.Message, 0);
            }
            if (!root.IsObject) return Corrupt("not a JSON object", 0);
            JsonValue format = root.Get("format");
            if (format == null || format.Kind != JsonKind.String || format.String != Format) return Corrupt("not a CubeHaul settings file", 0);
            JsonValue version = root.Get("schemaVersion");
            if (version == null || !version.IsInteger || version.Number < 1 || version.Number > int.MaxValue) return Corrupt("no valid schemaVersion", 0);
            int v = (int)version.Number;
            if (v > PlayerSettings.CurrentSchemaVersion)
                return new SettingsReadResult(ProgressReadStatus.NewerVersion, null, v, $"schema version {v} is newer than this game's {PlayerSettings.CurrentSchemaVersion}");

            var s = new PlayerSettings();
            string problem = null;
            s.Sound = Flag(root, "sound", s.Sound, ref problem);
            s.Music = Flag(root, "music", s.Music, ref problem);
            s.Vibration = Flag(root, "vibration", s.Vibration, ref problem);
            s.ColorSymbols = Flag(root, "colorSymbols", s.ColorSymbols, ref problem);
            s.ReducedMotion = Flag(root, "reducedMotion", s.ReducedMotion, ref problem);
            JsonValue effects = root.Get("effects");
            if (effects != null)
            {
                if (effects.Kind == JsonKind.String && TryEffects(effects.String, out EffectsLevel e)) s.Effects = e;
                else problem = problem ?? "effects is not \"full\", \"low\" or \"off\"";
            }
            if (problem != null) return Corrupt(problem, v);
            JsonValue checksum = root.Get("checksum");
            if (checksum == null || checksum.Kind != JsonKind.String) return Corrupt("no checksum", v);
            if (!string.Equals(checksum.String, Checksum(v, s), StringComparison.Ordinal)) return Corrupt("checksum does not match: cut short or edited", v);
            return new SettingsReadResult(ProgressReadStatus.Ok, s, v, null);
        }

        /// <summary>FNV-1a, 32 bits, over "v|sound|music|vibration|symbols|motion|effects" (1/0 and the effects name).</summary>
        public static string Checksum(int schemaVersion, PlayerSettings s)
        {
            string text = string.Join("|", schemaVersion.ToString(CultureInfo.InvariantCulture), Bit(s.Sound), Bit(s.Music), Bit(s.Vibration),
                Bit(s.ColorSymbols), Bit(s.ReducedMotion), EffectsName(s.Effects));
            uint h = 2166136261;
            foreach (char c in text)
            {
                h ^= c;
                h *= 16777619;
            }
            return h.ToString("x8", CultureInfo.InvariantCulture);
        }

        public static string EffectsName(EffectsLevel e) => e == EffectsLevel.Low ? "low" : e == EffectsLevel.Off ? "off" : "full";

        public static bool TryEffects(string name, out EffectsLevel e)
        {
            switch (name)
            {
                case "full": e = EffectsLevel.Full; return true;
                case "low": e = EffectsLevel.Low; return true;
                case "off": e = EffectsLevel.Off; return true;
                default: e = EffectsLevel.Full; return false;
            }
        }

        static bool Flag(JsonValue root, string key, bool fallback, ref string problem)
        {
            JsonValue v = root.Get(key);
            if (v == null) return fallback;
            if (v.Kind == JsonKind.Boolean) return v.Boolean;
            problem = problem ?? key + " is not true or false";
            return fallback;
        }

        static string Bool(bool b) => b ? "true" : "false";
        static string Bit(bool b) => b ? "1" : "0";
        static SettingsReadResult Corrupt(string problem, int version) => new SettingsReadResult(ProgressReadStatus.Corrupt, null, version, problem);
    }
}
