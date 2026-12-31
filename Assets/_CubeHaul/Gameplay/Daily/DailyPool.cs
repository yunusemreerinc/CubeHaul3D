using System;
using System.Collections.Generic;
using System.Globalization;
using CubeHaul.Levels.Generation;
using CubeHaul.Levels.Json;

namespace CubeHaul.Gameplay.Daily
{
    /// <summary>
    /// What a day's puzzle is made from (Task 51, docs/DAILY.md): the fixed namespace, the algorithm's version and the
    /// date, hashed (FNV-1a, 32 bits). The same version and date give the same numbers on every device. Anything that
    /// changes a day's puzzle (the pool, the settings below, the generator) needs a new <see cref="Version"/>.
    /// </summary>
    public static class DailyAlgorithm
    {
        public const string Namespace = "cubehaul.daily";
        public const int Version = 2;

        // The trays are mixed more than the classic levels' (they aim at Medium).
        public const double Shuffle = 1.5;
        public const double TargetWinRate = 0.65;
        /// <summary>Trays tried a generation (the classic levels: 16): few, since it runs on the phone.</summary>
        public const int Candidates = 4;
        /// <summary>Seeds tried a day before the baked tray is used.</summary>
        public const int Attempts = 2;

        /// <summary>The seed of a day's tray, 0 to int.MaxValue; each attempt has its own.</summary>
        public static int SeedFor(DailyDay day, int attempt = 0) => (int)(Hash($"day|{day.Id}|{Text(attempt)}") >> 1);

        /// <summary>FNV-1a over "cubehaul.daily|v&lt;version&gt;|" and the text.</summary>
        public static uint Hash(string text) => Fnv($"{Namespace}|v{Text(Version)}|{text}");

        /// <summary>FNV-1a, 32 bits, over the text alone (the weekly tasks have a namespace of their own, Task 54).</summary>
        internal static uint Fnv(string text)
        {
            uint h = 2166136261;
            foreach (char c in text)
            {
                h ^= c;
                h *= 16777619;
            }
            return h;
        }

        static string Text(int n) => n.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// The pictures a day's puzzle is chosen from (Levels/daily-pool.json): levels of the game whose picture gave
    /// verified, winnable trays when the pool was made, and whose own baked tray is the fallback. Every picture comes once
    /// before any comes again: the pool is dealt in a new order each round. Immutable. Engine-free.
    /// </summary>
    public sealed class DailyPool
    {
        public const string Format = "cubehaul.daily-pool";
        public const int SchemaVersion = 1;

        readonly string[] pictures;

        public DailyPool(IReadOnlyList<string> pictureLevelIds)
        {
            if (pictureLevelIds == null) throw new ArgumentNullException(nameof(pictureLevelIds));
            if (pictureLevelIds.Count == 0) throw new ArgumentException("the pool has no pictures", nameof(pictureLevelIds));
            pictures = new string[pictureLevelIds.Count];
            var seen = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < pictures.Length; i++)
            {
                if (string.IsNullOrEmpty(pictureLevelIds[i]) || !seen.Add(pictureLevelIds[i])) throw new ArgumentException($"picture {i} is empty or listed twice", nameof(pictureLevelIds));
                pictures[i] = pictureLevelIds[i];
            }
        }

        /// <summary>The level ids whose pictures are used, in the file's order.</summary>
        public IReadOnlyList<string> Pictures => pictures;

        /// <summary>The day's picture. <paramref name="skip"/> &gt; 0: the ones after it in the round, for one the game does not have.</summary>
        public string PictureFor(DailyDay day, int skip = 0)
        {
            return Deal(day.Number, skip, round => DailyAlgorithm.Hash("round|" + round.ToString(CultureInfo.InvariantCulture)));
        }

        /// <summary>The picture at a place (from 0) of the pool dealt round after round, each in the order its seed gives.</summary>
        internal string Deal(int number, int skip, Func<int, uint> seedOfRound)
        {
            if (skip < 0) throw new ArgumentOutOfRangeException(nameof(skip));
            int n = pictures.Length, round = number / n;
            var order = new int[n];
            for (int i = 0; i < n; i++) order[i] = i;
            var rng = new Mulberry32(seedOfRound(round));
            for (int i = n - 1; i > 0; i--)
            {
                int j = rng.NextIndex(i + 1);
                (order[i], order[j]) = (order[j], order[i]);
            }
            return pictures[order[(number % n + skip) % n]];
        }

        /// <summary>
        /// Reads daily-pool.json:
        /// <code>{ "format": "cubehaul.daily-pool", "schemaVersion": 1, "algorithm": 2, "pictures": ["fish", ...] }</code>
        /// Null, with the problem, when it is not valid or is for another algorithm version.
        /// </summary>
        public static DailyPool Read(string text, out string problem)
        {
            problem = null;
            try
            {
                JsonValue root = JsonParser.Parse(text ?? "");
                JsonValue format = root.IsObject ? root.Get("format") : null;
                if (format == null || format.Kind != JsonKind.String || format.String != Format) throw new FormatException("not a CubeHaul daily pool");
                Expect(root, "schemaVersion", SchemaVersion);
                Expect(root, "algorithm", DailyAlgorithm.Version);
                JsonValue list = root.Get("pictures");
                if (list == null || !list.IsArray) throw new FormatException("no pictures list");
                var ids = new List<string>();
                foreach (JsonValue item in list.Items) ids.Add(item.Kind == JsonKind.String ? item.String : null);
                return new DailyPool(ids);
            }
            catch (Exception e)
            {
                problem = e.Message;
                return null;
            }
        }

        static void Expect(JsonValue root, string key, int value)
        {
            JsonValue v = root.Get(key);
            if (v == null || !v.IsInteger || v.Number != value) throw new FormatException($"{key} must be {value}");
        }
    }
}
