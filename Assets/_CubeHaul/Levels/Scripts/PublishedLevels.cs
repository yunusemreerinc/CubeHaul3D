using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using CubeHaul.Levels.Json;

namespace CubeHaul.Levels
{
    /// <summary>A published level: its id, theme and the fingerprint of its content.</summary>
    public readonly struct PublishedLevel
    {
        public PublishedLevel(string levelId, string themeId, string sha256)
        {
            LevelId = levelId;
            ThemeId = themeId;
            Sha256 = sha256;
        }

        public string LevelId { get; }
        public string ThemeId { get; }
        public string Sha256 { get; }
    }

    /// <summary>
    /// The published level order, fixed (Task 19, docs/PROGRESS.md). Levels ship baked: picture, tray and slots are
    /// in the level file, and the game never generates a level from a seed at run time, so every player gets the same
    /// levels in the same order on every launch. <c>Levels/published-levels.json</c> records each published level's
    /// id, theme and a SHA-256 of its canonical JSON (<see cref="LevelDefinitionWriter.ToJson"/>); a test fails if a
    /// published level moves, changes or disappears. New levels go at the end. Engine-free.
    /// </summary>
    public static class PublishedLevels
    {
        public const string Format = "cubehaul.published-levels";

        /// <summary>SHA-256 of the level's canonical JSON (line endings "\n"), lower-case hex.</summary>
        public static string Fingerprint(LevelDefinition level)
        {
            if (level == null) throw new ArgumentNullException(nameof(level));
            string text = LevelDefinitionWriter.ToJson(level).Replace("\r\n", "\n");
            using (var sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(new UTF8Encoding(false).GetBytes(text));
                var sb = new StringBuilder(64);
                foreach (byte b in hash) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        /// <summary>The repository's levels as published entries, in order.</summary>
        public static List<PublishedLevel> Of(LevelRepository repository)
        {
            var list = new List<PublishedLevel>(repository.Count);
            for (int i = 0; i < repository.Count; i++)
            {
                LevelDefinition d = repository.GetAt(i);
                list.Add(new PublishedLevel(d.LevelId, d.ThemeId, Fingerprint(d)));
            }
            return list;
        }

        public static List<PublishedLevel> Read(string text)
        {
            JsonValue root = JsonParser.Parse(text);
            if (!root.IsObject || root.Get("format")?.String != Format) throw new FormatException("not a published-levels file");
            JsonValue levels = root.Get("levels");
            if (levels == null || !levels.IsArray) throw new FormatException("no levels list");
            var list = new List<PublishedLevel>();
            foreach (JsonValue l in levels.Items)
                list.Add(new PublishedLevel(l.Get("levelId")?.String, l.Get("themeId")?.String, l.Get("sha256")?.String));
            return list;
        }

        public static string Write(IReadOnlyList<PublishedLevel> levels)
        {
            var sb = new StringBuilder();
            sb.Append("{\n  \"format\": ");
            JsonWriter.WriteString(sb, Format);
            sb.Append(",\n  \"levels\": [");
            for (int i = 0; i < levels.Count; i++)
            {
                sb.Append(i == 0 ? "\n" : ",\n").Append("    { \"levelId\": ");
                JsonWriter.WriteString(sb, levels[i].LevelId);
                sb.Append(", \"themeId\": ");
                JsonWriter.WriteString(sb, levels[i].ThemeId ?? "");
                sb.Append(", \"sha256\": ");
                JsonWriter.WriteString(sb, levels[i].Sha256);
                sb.Append(" }");
            }
            sb.Append("\n  ]\n}\n");
            return sb.ToString();
        }

        /// <summary>
        /// <paramref name="current"/> with the published levels first, in their published order, and the others after
        /// them in their own order: for files whose order means nothing (the difficulties, named after their level, so
        /// a new level's sort in among the old), so that only a missing or changed one is a problem, and new ones are added.
        /// </summary>
        public static List<PublishedLevel> InPublishedOrder(IReadOnlyList<PublishedLevel> published, IReadOnlyList<PublishedLevel> current)
        {
            var byId = new Dictionary<string, PublishedLevel>(StringComparer.Ordinal);
            foreach (PublishedLevel c in current) byId[c.LevelId] = c;
            var known = new HashSet<string>(StringComparer.Ordinal);
            var list = new List<PublishedLevel>(current.Count);
            foreach (PublishedLevel p in published)
            {
                known.Add(p.LevelId);
                if (byId.TryGetValue(p.LevelId, out PublishedLevel c)) list.Add(c);
            }
            foreach (PublishedLevel c in current)
                if (!known.Contains(c.LevelId)) list.Add(c);
            return list;
        }

        /// <summary>
        /// What breaks the published order: a published level missing, moved or changed. Levels after the published
        /// ones are new; they are listed in <paramref name="added"/>, not as problems.
        /// </summary>
        public static List<string> Compare(IReadOnlyList<PublishedLevel> published, IReadOnlyList<PublishedLevel> current, out List<PublishedLevel> added)
        {
            var problems = new List<string>();
            added = new List<PublishedLevel>();
            for (int i = 0; i < published.Count; i++)
            {
                PublishedLevel p = published[i];
                if (i >= current.Count)
                {
                    problems.Add($"published level {i + 1} \"{p.LevelId}\" is missing");
                    continue;
                }
                PublishedLevel c = current[i];
                if (!string.Equals(c.LevelId, p.LevelId, StringComparison.Ordinal))
                    problems.Add($"level {i + 1} was \"{p.LevelId}\" when published, now \"{c.LevelId}\": published levels keep their place (add new ones at the end)");
                else if (!string.Equals(c.Sha256, p.Sha256, StringComparison.Ordinal))
                    problems.Add($"published level {i + 1} \"{p.LevelId}\" has changed (its content differs from the published one)");
                else if (!string.Equals(c.ThemeId ?? "", p.ThemeId ?? "", StringComparison.Ordinal))
                    problems.Add($"published level {i + 1} \"{p.LevelId}\" moved from theme \"{p.ThemeId}\" to \"{c.ThemeId}\"");
            }
            for (int i = published.Count; i < current.Count; i++) added.Add(current[i]);
            return problems;
        }
    }
}
