using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using CubeHaul.Levels.Json;

namespace CubeHaul.Levels.Boss
{
    /// <summary>
    /// Reads and checks boss files (Task 50, docs/BOSS.md §2). The twin of Tools/level-format/src/boss.ts: the same codes
    /// at the same JSON Pointer paths (the shared fixtures in LevelFormat/boss-fixtures). A stage's level is checked by
    /// <see cref="LevelValidator"/> itself, its issues reported under "/stages/k/level", so a mechanic or a combination
    /// the level format refuses is refused in a boss too. Never throws for bad input.
    /// </summary>
    public static class BossValidator
    {
        // \z, not $ (as LevelValidator).
        static readonly Regex Id = new Regex(@"^[a-z0-9][a-z0-9_-]{0,63}\z", RegexOptions.CultureInvariant);
        static readonly string[] RootKeys = { "$schema", "schemaVersion", "bossId", "themeId", "name", "stages" };
        static readonly string[] RootRequired = { "bossId", "themeId", "name", "stages" };
        static readonly string[] StageKeys = { "goal", "level" };

        /// <summary>Parses and validates a boss file (UTF-8 text; a leading BOM is ignored).</summary>
        public static BossReadResult Read(string text)
        {
            if (text == null) text = "";
            if (text.Length > 0 && text[0] == '\uFEFF') text = text.Substring(1);
            JsonValue root;
            try
            {
                root = JsonParser.Parse(text);
            }
            catch (JsonParseException e)
            {
                return new BossReadResult(null, new[] { new LevelIssue(IssueCodes.JsonSyntax, "", e.Message) }, new LevelIssue[0]);
            }
            return Validate(root);
        }

        /// <summary>Checks a boss built or changed in code with exactly the rules used for files.</summary>
        public static BossReadResult Validate(BossLevelDefinition boss) =>
            Validate(boss == null ? null : BossWriter.ToJsonValue(boss));

        public static BossReadResult Validate(JsonValue root)
        {
            var errors = new List<LevelIssue>();
            var warnings = new List<LevelIssue>();
            void Error(string code, string path, string message) => errors.Add(new LevelIssue(code, path, message));
            BossReadResult Result(BossLevelDefinition boss) => new BossReadResult(boss, errors, warnings);

            bool Object(JsonValue v, string path, string[] allowed, string[] required)
            {
                if (v == null || !v.IsObject)
                {
                    Error(IssueCodes.WrongType, path, $"expected an object, got {(v == null ? "nothing" : v.TypeName)}");
                    return false;
                }
                foreach (KeyValuePair<string, JsonValue> m in v.Members)
                    if (Array.IndexOf(allowed, m.Key) < 0) Error(IssueCodes.UnknownField, Pointer.At(path, m.Key), $"unknown field \"{m.Key}\"");
                foreach (string k in required)
                    if (!v.Has(k)) Error(IssueCodes.MissingField, Pointer.At(path, k), $"missing required field \"{k}\"");
                return true;
            }

            string String(JsonValue v, string path)
            {
                if (v.Kind == JsonKind.String) return v.String;
                Error(IssueCodes.WrongType, path, $"expected a string, got {v.TypeName}");
                return null;
            }

            string Text(JsonValue v, string path, int max)
            {
                string s = String(v, path);
                if (s != null && (IsBlank(s) || s.Length > max))
                    Error(IssueCodes.InvalidValue, path, $"must be 1..{max} characters and not blank");
                return s;
            }

            if (root == null || !root.IsObject)
            {
                Error(IssueCodes.WrongType, "", $"expected an object, got {(root == null ? "nothing" : root.TypeName)}");
                return Result(null);
            }
            // The version decides the shape of everything else, so nothing more is checked without a known one.
            if (!root.Has("schemaVersion"))
            {
                Error(IssueCodes.MissingField, "/schemaVersion", "missing required field \"schemaVersion\"");
                return Result(null);
            }
            JsonValue version = root.Get("schemaVersion");
            if (!version.IsInteger)
            {
                Error(IssueCodes.WrongType, "/schemaVersion", $"expected an integer, got {version.TypeName}");
                return Result(null);
            }
            if (version.Number != BossLevelDefinition.CurrentSchemaVersion)
            {
                Error(IssueCodes.UnsupportedSchemaVersion, "/schemaVersion",
                    $"boss schema version {version.Number.ToString("R", CultureInfo.InvariantCulture)} is not supported (this reader knows {BossLevelDefinition.CurrentSchemaVersion})");
                return Result(null);
            }

            Object(root, "", RootKeys, RootRequired);
            var result = new BossLevelDefinition { SchemaVersion = BossLevelDefinition.CurrentSchemaVersion };
            if (root.Has("$schema")) result.SchemaUri = String(root.Get("$schema"), "/$schema");
            foreach (string k in new[] { "bossId", "themeId" })
            {
                if (!root.Has(k)) continue;
                string s = String(root.Get(k), "/" + k);
                if (s != null && !Id.IsMatch(s)) Error(IssueCodes.InvalidValue, "/" + k, $"\"{s}\" must match ^[a-z0-9][a-z0-9_-]{{0,63}}$");
                if (k == "bossId") result.BossId = s;
                else result.ThemeId = s;
            }
            if (root.Has("name")) result.Name = Text(root.Get("name"), "/name", LevelValidator.MaxNameLength);
            if (!root.Has("stages")) return Result(null);

            JsonValue list = root.Get("stages");
            if (!list.IsArray)
            {
                Error(IssueCodes.WrongType, "/stages", $"expected an array, got {list.TypeName}");
                return Result(null);
            }
            if (list.Items.Count < BossLevelDefinition.MinStages || list.Items.Count > BossLevelDefinition.MaxStages)
                Error(IssueCodes.OutOfRange, "/stages", $"has {list.Items.Count} items, expected {BossLevelDefinition.MinStages}..{BossLevelDefinition.MaxStages}");

            // The boss's own id counts as used: its progress is kept under it, so no stage may share it.
            var used = new HashSet<string>(StringComparer.Ordinal);
            if (result.BossId != null) used.Add(result.BossId);
            var stages = new List<BossStageDefinition>();
            for (int k = 0; k < list.Items.Count; k++)
            {
                string at = Pointer.At("/stages", k);
                JsonValue s = list.Items[k];
                if (!Object(s, at, StageKeys, StageKeys)) continue;
                var stage = new BossStageDefinition();
                if (s.Has("goal")) stage.Goal = Text(s.Get("goal"), at + "/goal", BossLevelDefinition.MaxGoalLength);
                stages.Add(stage);
                if (!s.Has("level")) continue;
                LevelReadResult read = LevelValidator.Validate(s.Get("level"));
                foreach (LevelIssue e in read.Errors) errors.Add(new LevelIssue(e.Code, at + "/level" + e.Path, e.Message));
                foreach (LevelIssue w in read.Warnings) warnings.Add(new LevelIssue(w.Code, at + "/level" + w.Path, w.Message));
                // The rules between the stage and the boss need a level that is right by itself.
                if (!read.Ok) continue;
                LevelDefinition level = read.Level;
                stage.Level = level;
                if (!used.Add(level.LevelId))
                    Error(IssueCodes.BossStageId, at + "/level/levelId", $"\"{level.LevelId}\" is the boss's id or another stage's: each needs its own");
                if (result.ThemeId != null && !string.Equals(level.ThemeId, result.ThemeId, StringComparison.Ordinal))
                    Error(IssueCodes.BossStageTheme, at + "/level/themeId", $"\"{level.ThemeId}\" is not the boss's theme \"{result.ThemeId}\"");
                if (!level.HasStaticTray)
                    Error(IssueCodes.BossStageNeedsTray, at + "/level/tray", "a stage is played as checked: it needs its static tray (bake it first)");
                // One tactic budget over several boards has no rule yet (docs/BOSS.md §2).
                if (level.Rules != null && level.Rules.Has(Mechanics.ChallengeName))
                    Error(IssueCodes.BossStageMechanic, at + "/level/rules/mechanics", "a challenge's tactic budget is not supported in a boss stage");
            }
            result.Stages = stages.ToArray();
            return Result(errors.Count == 0 ? result : null);
        }

        static bool IsBlank(string s)
        {
            foreach (char ch in s)
                if (!char.IsWhiteSpace(ch) && ch != '\uFEFF') return false;
            return true;
        }
    }

    /// <summary>Writes a boss to JSON: the canonical layout of Tools/level-format/src/boss.ts, each stage's level as <see cref="LevelDefinitionWriter"/> writes it, indented.</summary>
    public static class BossWriter
    {
        /// <summary>The boss as a JSON tree. Never throws: what is missing becomes JSON nulls, which the validator reports.</summary>
        public static JsonValue ToJsonValue(BossLevelDefinition boss)
        {
            JsonValue Str(string s) => s == null ? JsonValue.Null : JsonValue.FromString(s);
            JsonValue root = JsonValue.NewObject();
            if (boss.SchemaUri != null) root.Set("$schema", Str(boss.SchemaUri));
            root.Set("schemaVersion", JsonValue.FromNumber(boss.SchemaVersion));
            root.Set("bossId", Str(boss.BossId));
            root.Set("themeId", Str(boss.ThemeId));
            root.Set("name", Str(boss.Name));
            JsonValue stages = JsonValue.NewArray();
            foreach (BossStageDefinition s in boss.Stages ?? new BossStageDefinition[0])
            {
                JsonValue o = JsonValue.NewObject();
                if (s != null)
                {
                    o.Set("goal", Str(s.Goal));
                    if (s.Level != null) o.Set("level", LevelDefinitionWriter.ToJsonValue(s.Level));
                }
                stages.Add(o);
            }
            root.Set("stages", stages);
            return root;
        }

        /// <summary>Canonical text. Expects a valid boss.</summary>
        public static string ToJson(BossLevelDefinition boss)
        {
            string Quote(string s) => JsonWriter.Stringify(JsonValue.FromString(s));
            var sb = new System.Text.StringBuilder("{\n");
            if (boss.SchemaUri != null) sb.Append("  \"$schema\": ").Append(Quote(boss.SchemaUri)).Append(",\n");
            sb.Append("  \"schemaVersion\": ").Append(boss.SchemaVersion.ToString(CultureInfo.InvariantCulture)).Append(",\n");
            sb.Append("  \"bossId\": ").Append(Quote(boss.BossId)).Append(",\n");
            sb.Append("  \"themeId\": ").Append(Quote(boss.ThemeId)).Append(",\n");
            sb.Append("  \"name\": ").Append(Quote(boss.Name)).Append(",\n");
            sb.Append("  \"stages\": [\n");
            for (int k = 0; k < boss.Stages.Length; k++)
            {
                string level = LevelDefinitionWriter.ToJson(boss.Stages[k].Level).TrimEnd('\n').Replace("\n", "\n      ");
                sb.Append("    {\n      \"goal\": ").Append(Quote(boss.Stages[k].Goal)).Append(",\n      \"level\": ").Append(level)
                    .Append("\n    }").Append(k < boss.Stages.Length - 1 ? ",\n" : "\n");
            }
            return sb.Append("  ]\n}\n").ToString();
        }
    }
}
