using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using CubeHaul.Levels.Json;

namespace CubeHaul.Gameplay.Progress
{
    /// <summary>How reading a save went.</summary>
    public enum ProgressReadStatus
    {
        /// <summary>Read; written by this schema version or an older one (then migrated).</summary>
        Ok,
        /// <summary>Not a save, cut short, edited, or not valid: nothing of it is used.</summary>
        Corrupt,
        /// <summary>A save from a newer version of the game: not understood, nothing of it is used (it is kept aside).</summary>
        NewerVersion,
    }

    public readonly struct ProgressReadResult
    {
        public ProgressReadResult(ProgressReadStatus status, PlayerProgress progress, int schemaVersion, string problem)
        {
            Status = status;
            Progress = progress;
            SchemaVersion = schemaVersion;
            Problem = problem;
        }

        public ProgressReadStatus Status { get; }
        /// <summary>The progress read (Ok), or null.</summary>
        public PlayerProgress Progress { get; }
        /// <summary>The schema version the save said it had, or 0.</summary>
        public int SchemaVersion { get; }
        /// <summary>Why it could not be used, or null.</summary>
        public string Problem { get; }
        public bool Ok => Status == ProgressReadStatus.Ok;
    }

    /// <summary>
    /// The save's text (Task 19, docs/PROGRESS.md): versioned JSON with a checksum, so a file cut short or edited by hand
    /// is recognised and never half-used.
    /// <code>
    /// { "format": "cubehaul.progress", "schemaVersion": 3, "selectedLevelId": "mushroom",
    ///   "completedLevelIds": ["strawberry"], "tutorialVersion": 1,
    ///   "bestStars": { "strawberry": 3 }, "resultSequence": 1, "checksum": "1f0c55ab" }
    /// </code>
    /// The checksum is FNV-1a (32 bits) over the schema version, the selected id, the completed ids, (from schema 2) the
    /// tutorial version and (from schema 3) the best stars and the result count. A save with a lower schema version is
    /// migrated when read, losing nothing: schema 1 (Task 19) has no tutorialVersion and reads as 0; schema 1 and 2 have
    /// no stars, so their completed levels read as won before stars were measured (shown as 1 star, never 3) and the
    /// result count starts at 0. Each checksum is checked as its version wrote it. One with a higher version comes from
    /// a newer game and is not used. Engine-free.
    /// </summary>
    public static class ProgressCodec
    {
        public const string Format = "cubehaul.progress";

        public static string Write(PlayerProgress progress)
        {
            if (progress == null) throw new ArgumentNullException(nameof(progress));
            var sb = new StringBuilder();
            sb.Append("{\n  \"format\": ");
            JsonWriter.WriteString(sb, Format);
            sb.Append(",\n  \"schemaVersion\": ").Append(PlayerProgress.CurrentSchemaVersion.ToString(CultureInfo.InvariantCulture));
            sb.Append(",\n  \"selectedLevelId\": ");
            if (progress.SelectedLevelId == null) sb.Append("null");
            else JsonWriter.WriteString(sb, progress.SelectedLevelId);
            sb.Append(",\n  \"completedLevelIds\": [");
            for (int i = 0; i < progress.CompletedLevelIds.Count; i++)
            {
                if (i > 0) sb.Append(", ");
                JsonWriter.WriteString(sb, progress.CompletedLevelIds[i]);
            }
            sb.Append("],\n  \"tutorialVersion\": ").Append(progress.TutorialVersion.ToString(CultureInfo.InvariantCulture));
            sb.Append(",\n  \"bestStars\": {");
            var stars = new List<KeyValuePair<string, int>>(progress.StarredLevelIds.Count);
            for (int i = 0; i < progress.StarredLevelIds.Count; i++)
            {
                string id = progress.StarredLevelIds[i];
                stars.Add(new KeyValuePair<string, int>(id, progress.MeasuredStars(id)));
                sb.Append(i > 0 ? ", " : " ");
                JsonWriter.WriteString(sb, id);
                sb.Append(": ").Append(progress.MeasuredStars(id).ToString(CultureInfo.InvariantCulture));
            }
            sb.Append(stars.Count > 0 ? " }" : "}");
            sb.Append(",\n  \"resultSequence\": ").Append(progress.ResultSequence.ToString(CultureInfo.InvariantCulture));
            sb.Append(",\n  \"checksum\": ");
            JsonWriter.WriteString(sb, Checksum(PlayerProgress.CurrentSchemaVersion, progress.SelectedLevelId, progress.CompletedLevelIds, progress.TutorialVersion,
                stars, progress.ResultSequence));
            sb.Append("\n}\n");
            return sb.ToString();
        }

        public static ProgressReadResult Read(string text)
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
            if (format == null || format.Kind != JsonKind.String || format.String != Format) return Corrupt("not a CubeHaul progress save", 0);
            JsonValue version = root.Get("schemaVersion");
            if (version == null || !version.IsInteger || version.Number < 1 || version.Number > int.MaxValue) return Corrupt("no valid schemaVersion", 0);
            int v = (int)version.Number;
            if (v > PlayerProgress.CurrentSchemaVersion)
                return new ProgressReadResult(ProgressReadStatus.NewerVersion, null, v, $"schema version {v} is newer than this game's {PlayerProgress.CurrentSchemaVersion}");

            // Version 1 (the first): selectedLevelId, completedLevelIds, checksum. Version 2 adds tutorialVersion (Task 31);
            // a version 1 save reads with tutorialVersion 0.
            JsonValue selected = root.Get("selectedLevelId");
            string selectedId = null;
            if (selected != null && selected.Kind == JsonKind.String) selectedId = selected.String.Length > 0 ? selected.String : null;
            else if (selected != null && selected.Kind != JsonKind.Null) return Corrupt("selectedLevelId is not a string", v);
            JsonValue list = root.Get("completedLevelIds");
            if (list == null || !list.IsArray) return Corrupt("no completedLevelIds list", v);
            var ids = new List<string>();
            foreach (JsonValue item in list.Items)
            {
                if (item.Kind != JsonKind.String || item.String.Length == 0) return Corrupt("a completed level id is not a non-empty string", v);
                ids.Add(item.String);
            }
            int tutorial = 0;
            if (v >= 2)
            {
                JsonValue t = root.Get("tutorialVersion");
                if (t == null || !t.IsInteger || t.Number < 0 || t.Number > int.MaxValue) return Corrupt("no valid tutorialVersion", v);
                tutorial = (int)t.Number;
            }
            // Version 3 adds bestStars and resultSequence (Task 36); older saves have neither (no stars measured, 0 results).
            var stars = new List<KeyValuePair<string, int>>();
            int sequence = 0;
            if (v >= 3)
            {
                JsonValue best = root.Get("bestStars");
                if (best == null || !best.IsObject) return Corrupt("no bestStars object", v);
                var completedIds = new HashSet<string>(ids, StringComparer.Ordinal);
                foreach (KeyValuePair<string, JsonValue> m in best.Members)
                {
                    if (m.Key.Length == 0) return Corrupt("a bestStars level id is empty", v);
                    if (!m.Value.IsInteger || m.Value.Number < 1 || m.Value.Number > StarRules.MaxStars) return Corrupt($"bestStars of \"{m.Key}\" is not 1 to 3", v);
                    if (!completedIds.Contains(m.Key)) return Corrupt($"bestStars has \"{m.Key}\", which is not completed", v);
                    stars.Add(new KeyValuePair<string, int>(m.Key, (int)m.Value.Number));
                }
                JsonValue seq = root.Get("resultSequence");
                if (seq == null || !seq.IsInteger || seq.Number < 0 || seq.Number > int.MaxValue) return Corrupt("no valid resultSequence", v);
                sequence = (int)seq.Number;
                if (sequence < stars.Count) return Corrupt("resultSequence is lower than the levels with stars", v);
            }
            JsonValue checksum = root.Get("checksum");
            if (checksum == null || checksum.Kind != JsonKind.String) return Corrupt("no checksum", v);
            if (!string.Equals(checksum.String, Checksum(v, selectedId, ids, tutorial, stars, sequence), StringComparison.Ordinal))
                return Corrupt("checksum does not match: cut short or edited", v);

            var progress = new PlayerProgress { SelectedLevelId = selectedId, TutorialVersion = tutorial, ResultSequence = sequence };
            foreach (string id in ids) progress.MarkCompleted(id);
            foreach (KeyValuePair<string, int> s in stars) progress.RecordStars(s.Key, s.Value);
            return new ProgressReadResult(ProgressReadStatus.Ok, progress, v, null);
        }

        /// <summary>
        /// FNV-1a, 32 bits, over the UTF-16 code units of "v|selected|id,id,…" (schema 1), "v|selected|id,id,…|tutorial"
        /// (schema 2) or "v|selected|id,id,…|tutorial|id:stars,id:stars,…|results" (schema 3 on), as 8 lower-case hex
        /// digits. The stars and result count do not count before schema 3.
        /// </summary>
        public static string Checksum(int schemaVersion, string selectedLevelId, IReadOnlyList<string> completedLevelIds, int tutorialVersion = 0,
            IReadOnlyList<KeyValuePair<string, int>> bestStars = null, int resultSequence = 0)
        {
            uint h = 2166136261;
            void Mix(string s)
            {
                foreach (char c in s)
                {
                    h ^= c;
                    h *= 16777619;
                }
            }
            Mix(schemaVersion.ToString(CultureInfo.InvariantCulture));
            Mix("|");
            Mix(selectedLevelId ?? "");
            Mix("|");
            for (int i = 0; i < completedLevelIds.Count; i++)
            {
                if (i > 0) Mix(",");
                Mix(completedLevelIds[i]);
            }
            if (schemaVersion >= 2)
            {
                Mix("|");
                Mix(tutorialVersion.ToString(CultureInfo.InvariantCulture));
            }
            if (schemaVersion >= 3)
            {
                Mix("|");
                if (bestStars != null)
                    for (int i = 0; i < bestStars.Count; i++)
                    {
                        if (i > 0) Mix(",");
                        Mix(bestStars[i].Key);
                        Mix(":");
                        Mix(bestStars[i].Value.ToString(CultureInfo.InvariantCulture));
                    }
                Mix("|");
                Mix(resultSequence.ToString(CultureInfo.InvariantCulture));
            }
            return h.ToString("x8", CultureInfo.InvariantCulture);
        }

        static ProgressReadResult Corrupt(string problem, int version) => new ProgressReadResult(ProgressReadStatus.Corrupt, null, version, problem);
    }
}
