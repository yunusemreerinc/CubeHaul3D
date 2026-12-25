using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Daily;
using CubeHaul.Levels;
using CubeHaul.Levels.Generation;
using CubeHaul.Levels.Json;

namespace CubeHaul.Gameplay.Difficulty
{
    /// <summary>From <see cref="Min"/> to <see cref="Max"/>, both in it.</summary>
    public readonly struct BandRange
    {
        public BandRange(double min, double max)
        {
            Min = min;
            Max = max;
        }

        public double Min { get; }
        public double Max { get; }
        public bool Contains(double value) => value >= Min && value <= Max;
        public override string ToString() => string.Format(CultureInfo.InvariantCulture, "{0} to {1}", Min, Max);
    }

    /// <summary>
    /// One difficulty a player can choose (Task 56, docs/DIFFICULTY_BANDS.md): what goes into its levels (the picture's
    /// size and colors, the open edges, how mixed the crates are, the slots, the mechanics) and how hard they must measure.
    /// A level is of the band only when all of it holds (<see cref="ProblemWith"/>) and it is winnable
    /// (<see cref="DailyGenerator.IsWinnable"/>). Immutable. Engine-free.
    /// </summary>
    public sealed class DifficultyBand
    {
        readonly OpenEdges[] edges;

        public DifficultyBand(string id, string name, string description, BandRange winRate, double targetWinRate, BandRange grid, BandRange cubes, BandRange colors,
            IEnumerable<OpenEdges> edges, BandRange shuffle, BandRange slots, BandRange mechanics)
        {
            Check(id != null && id.Length > 0 && id.All(c => (c >= 'a' && c <= 'z') || c == '-'), "id must be lower-case letters");
            Id = id;
            Check(!string.IsNullOrWhiteSpace(name), "it has no name");
            Check(!string.IsNullOrWhiteSpace(description), "it has no description");
            Check(winRate.Min >= 0 && winRate.Max <= 1 && winRate.Min < winRate.Max, "winRate must go from min up to max (0 to 1)");
            Check(targetWinRate >= winRate.Min && targetWinRate <= winRate.Max, "winRate.target must be from min to max");
            CheckWhole(grid, "grid", 1, 1000);
            CheckWhole(cubes, "cubes", 1, 1000000);
            CheckWhole(colors, "colors", 1, 1000);
            CheckWhole(slots, "slots", 1, 10);
            CheckWhole(mechanics, "mechanics", 0, 100);
            // Trays are neither made for mechanics nor verified with them yet (docs/ENDLESS.md §3).
            Check(mechanics.Max == 0, "mechanics must be [0, 0]: levels with mechanics are not generated yet");
            Check(shuffle.Min >= 0 && shuffle.Max <= 10 && shuffle.Min <= shuffle.Max, "shuffle must go from min up to max (0 to 10)");
            this.edges = (edges ?? new OpenEdges[0]).ToArray();
            Check(this.edges.Length > 0 && this.edges.Distinct().Count() == this.edges.Length, "edges must list all, sides or bottom, each once");
            Name = name;
            Description = description;
            WinRate = winRate;
            TargetWinRate = targetWinRate;
            Grid = grid;
            Cubes = cubes;
            Colors = colors;
            Shuffle = shuffle;
            Slots = slots;
            Mechanics = mechanics;
        }

        void CheckWhole(BandRange r, string what, int min, int max) =>
            Check(r.Min >= min && r.Max <= max && r.Min <= r.Max && r.Min == Math.Floor(r.Min) && r.Max == Math.Floor(r.Max), $"{what} must be two whole numbers, from min up to max ({min} to {max})");

        void Check(bool ok, string problem)
        {
            if (!ok) throw new ArgumentException($"band \"{Id}\": {problem}");
        }

        /// <summary>"hard": what the save keeps.</summary>
        public string Id { get; }
        public string Name { get; }
        /// <summary>One short sentence or two for the player.</summary>
        public string Description { get; }
        /// <summary>
        /// The random player's measured win rate. Only a rough sign of how hard a level is, so it is one of the criteria
        /// and not the only one. The upper end belongs to the band above, but for 1 (<see cref="HasWinRate"/>).
        /// </summary>
        public BandRange WinRate { get; }
        public double TargetWinRate { get; }
        /// <summary>The picture's width and its height, each.</summary>
        public BandRange Grid { get; }
        public BandRange Cubes { get; }
        public BandRange Colors { get; }
        public IReadOnlyList<OpenEdges> Edges => edges;
        public BandRange Shuffle { get; }
        public BandRange Slots { get; }
        /// <summary>How many mechanics a level may turn on. None yet.</summary>
        public BandRange Mechanics { get; }

        public bool HasWinRate(double rate) => rate >= WinRate.Min && (rate < WinRate.Max || (WinRate.Max >= 1 && rate <= 1));

        /// <summary>Why the level's picture (or its mechanics) is not for this band, or null when it is.</summary>
        public string PictureProblem(LevelDefinition level)
        {
            PictureDefinition p = level?.Picture;
            if (p?.Cells == null) return "no picture";
            int mechanics = level.HasMechanics ? level.Rules.Mechanics.Length : 0;
            if (!Mechanics.Contains(mechanics)) return $"{mechanics} mechanics, not {Mechanics}";
            if (!Grid.Contains(p.Width) || !Grid.Contains(p.Height)) return $"{p.Width}x{p.Height}, not {Grid} a side";
            int cubes = p.CubeCount;
            if (!Cubes.Contains(cubes)) return $"{cubes} cubes, not {Cubes}";
            int colors = p.Cells.Where(c => c != LevelDefinition.Empty).Distinct().Count();
            return Colors.Contains(colors) ? null : $"{colors} colors, not {Colors}";
        }

        /// <summary>
        /// Why a finished level is not of this band by its numbers, or null when it is. Whether it can be won is checked
        /// by playing it (<see cref="DailyGenerator.IsWinnable"/>).
        /// </summary>
        public string ProblemWith(LevelDefinition level)
        {
            string problem = PictureProblem(level);
            if (problem != null) return problem;
            if (Array.IndexOf(edges, level.Edges) < 0) return $"{level.Edges} edges";
            if (!Slots.Contains(level.SlotCount)) return $"{level.SlotCount} slots, not {Slots}";
            if (level.Generation != null && !Shuffle.Contains(level.Generation.Shuffle)) return FormattableString.Invariant($"shuffle {level.Generation.Shuffle}, not {Shuffle}");
            if (level.DifficultyMetadata == null) return "not measured";
            return HasWinRate(level.DifficultyMetadata.WinRate) ? null : FormattableString.Invariant($"win rate {level.DifficultyMetadata.WinRate:0.00}, not {WinRate}");
        }

        /// <summary>The settings a seed gives, each somewhere in the band's range: the same for the same seed.</summary>
        internal void Ask(LevelDefinition level, int seed)
        {
            var rng = new Mulberry32(DailyAlgorithm.Fnv($"cubehaul.difficulty|v{N(DifficultyBands.Algorithm)}|{Id}|{N(seed)}"));
            level.Edges = edges[rng.NextIndex(edges.Length)];
            level.SlotCount = (int)Slots.Min + rng.NextIndex((int)(Slots.Max - Slots.Min) + 1);
            level.Generation.Shuffle = Math.Min(Shuffle.Max, Math.Round(Shuffle.Min + (Shuffle.Max - Shuffle.Min) * rng.Next(), 2));
        }

        static string N(int n) => n.ToString(CultureInfo.InvariantCulture);

        public override string ToString() => $"{Id} ({WinRate})";
    }

    /// <summary>
    /// The difficulties a player can choose for the modes whose levels are made from a seed (Task 56,
    /// docs/DIFFICULTY_BANDS.md), easiest first, as difficulty-bands.json has them. The game's own levels are never made
    /// from these: they keep their five fixed files each (docs/DIFFICULTY.md). Immutable. Engine-free.
    /// </summary>
    public sealed class DifficultyBands
    {
        public const string Format = "cubehaul.difficulty-bands";
        public const int SchemaVersion = 1;
        /// <summary>Anything that changes what level a band and a seed give (the file's numbers too) needs a new one.</summary>
        public const int Algorithm = 1;

        readonly DifficultyBand[] bands;

        /// <param name="attempts">Seeds tried a picture before a ready tray is used.</param>
        /// <param name="candidates">Trays tried a seed.</param>
        public DifficultyBands(IEnumerable<DifficultyBand> bands, int attempts = 3, int candidates = 4)
        {
            this.bands = (bands ?? throw new ArgumentNullException(nameof(bands))).ToArray();
            if (this.bands.Length == 0) throw new ArgumentException("no bands");
            if (attempts < 1 || attempts > 20) throw new ArgumentException("attempts must be 1 to 20");
            if (candidates < 1 || candidates > 64) throw new ArgumentException("candidates must be 1 to 64");
            for (int i = 0; i < this.bands.Length; i++)
            {
                if (Find(this.bands[i].Id) != this.bands[i]) throw new ArgumentException($"band \"{this.bands[i].Id}\" is listed twice");
                // Each begins where the one above it ends: a rate is never of two bands.
                if (i > 0 && this.bands[i].WinRate.Max != this.bands[i - 1].WinRate.Min)
                    throw new ArgumentException($"band \"{this.bands[i].Id}\": winRate.max must be the min of \"{this.bands[i - 1].Id}\" (easiest first, no gap)");
            }
            Attempts = attempts;
            Candidates = candidates;
        }

        /// <summary>Easiest first.</summary>
        public IReadOnlyList<DifficultyBand> Bands => bands;
        public int Attempts { get; }
        public int Candidates { get; }

        /// <summary>The band with this id, or null (null too: no band chosen).</summary>
        public DifficultyBand Find(string id) => id == null ? null : Array.Find(bands, b => b.Id == id);

        /// <summary>The band a win rate is of, or null below the last one.</summary>
        public DifficultyBand Of(double winRate) => Array.Find(bands, b => b.HasWinRate(winRate));

        /// <summary>
        /// Reads difficulty-bands.json:
        /// <code>
        /// { "format": "cubehaul.difficulty-bands", "schemaVersion": 1, "algorithm": 1, "attempts": 3, "candidates": 4,
        ///   "bands": [{ "id": "easy", "name": "Easy", "description": "...", "winRate": { "min": 0.9, "max": 1, "target": 1 },
        ///     "grid": [28, 48], "cubes": [800, 2304], "colors": [2, 11], "edges": ["all", "sides"], "shuffle": [0.2, 0.8],
        ///     "slots": [5, 6], "mechanics": [0, 0] }, ...] }
        /// </code>
        /// Null, with the problem, when it is not valid or is for another algorithm version.
        /// </summary>
        public static DifficultyBands Read(string text, out string problem)
        {
            problem = null;
            try
            {
                JsonValue root = JsonParser.Parse(text ?? "");
                if (!root.IsObject || Text(root, "format") != Format) throw new FormatException("not a CubeHaul difficulty bands file");
                Only(root, "the file", "format", "schemaVersion", "algorithm", "attempts", "candidates", "bands");
                if (Whole(root, "schemaVersion") != SchemaVersion) throw new FormatException($"schemaVersion must be {SchemaVersion}");
                if (Whole(root, "algorithm") != Algorithm) throw new FormatException($"algorithm must be {Algorithm}");
                JsonValue list = root.Get("bands");
                if (list == null || !list.IsArray) throw new FormatException("no bands list");
                return new DifficultyBands(list.Items.Select(ReadBand).ToArray(), Whole(root, "attempts"), Whole(root, "candidates"));
            }
            catch (Exception e)
            {
                problem = e.Message;
                return null;
            }
        }

        static DifficultyBand ReadBand(JsonValue b)
        {
            if (!b.IsObject) throw new FormatException("a band must be an object");
            string what = $"band \"{Text(b, "id")}\"";
            Only(b, what, "id", "name", "description", "winRate", "grid", "cubes", "colors", "edges", "shuffle", "slots", "mechanics");
            JsonValue rate = b.Get("winRate"), edges = b.Get("edges");
            if (rate == null || !rate.IsObject) throw new FormatException(what + " has no winRate object");
            Only(rate, what + " winRate", "min", "max", "target");
            if (edges == null || !edges.IsArray) throw new FormatException(what + " has no edges list");
            return new DifficultyBand(Text(b, "id"), Text(b, "name"), Text(b, "description"), new BandRange(Number(rate, "min"), Number(rate, "max")), Number(rate, "target"),
                Range(b, "grid"), Range(b, "cubes"), Range(b, "colors"),
                edges.Items.Select(e => e.Kind == JsonKind.String && OpenEdgesJson.TryParse(e.String, out OpenEdges o) ? o : throw new FormatException(what + ": edges must list all, sides or bottom")).ToArray(),
                Range(b, "shuffle"), Range(b, "slots"), Range(b, "mechanics"));
        }

        static void Only(JsonValue o, string what, params string[] fields)
        {
            foreach (KeyValuePair<string, JsonValue> m in o.Members)
                if (Array.IndexOf(fields, m.Key) < 0) throw new FormatException($"{what} has the unknown field \"{m.Key}\"");
        }

        static BandRange Range(JsonValue o, string key)
        {
            JsonValue v = o.Get(key);
            if (v == null || !v.IsArray || v.Items.Count != 2 || v.Items[0].Kind != JsonKind.Number || v.Items[1].Kind != JsonKind.Number)
                throw new FormatException($"band \"{Text(o, "id")}\": {key} must be [min, max]");
            return new BandRange(v.Items[0].Number, v.Items[1].Number);
        }

        static string Text(JsonValue o, string key)
        {
            JsonValue v = o.Get(key);
            return v != null && v.Kind == JsonKind.String ? v.String : null;
        }

        static double Number(JsonValue o, string key)
        {
            JsonValue v = o.Get(key);
            return v != null && v.Kind == JsonKind.Number ? v.Number : throw new FormatException($"{key} must be a number");
        }

        static int Whole(JsonValue o, string key)
        {
            JsonValue v = o.Get(key);
            return v != null && v.IsInteger && Math.Abs(v.Number) <= int.MaxValue ? (int)v.Number : throw new FormatException($"{key} must be a whole number");
        }
    }
}
