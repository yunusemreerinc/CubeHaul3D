using System;
using System.Collections.Generic;
using System.Globalization;
using CubeHaul.Gameplay.Daily;
using CubeHaul.Gameplay.Economy;
using CubeHaul.Levels;
using CubeHaul.Levels.Json;

namespace CubeHaul.Gameplay.Endless
{
    /// <summary>
    /// What a stage's numbers are made from (Task 55, docs/ENDLESS.md): a namespace of its own, the algorithm's version,
    /// the run's seed and the stage. Anything that changes what a stage is (the settings here and in endless.json, the
    /// picture pool, the generator) needs a new <see cref="Version"/>.
    /// </summary>
    public static class EndlessAlgorithm
    {
        public const string Namespace = "cubehaul.endless";
        public const int Version = 1;
        /// <summary>Trays tried a generation (the classic levels: 16): few, since it runs on the phone.</summary>
        public const int Candidates = 4;
        /// <summary>Seeds tried a stage before the baked tray is used.</summary>
        public const int Attempts = 2;

        /// <summary>The seed of a stage's tray, 0 to int.MaxValue; each attempt has its own.</summary>
        public static int SeedFor(int runSeed, int stage, int attempt = 0) => (int)(Hash($"stage|{Text(runSeed)}|{Text(stage)}|{Text(attempt)}") >> 1);

        /// <summary>The seed of the order the pictures come in, a round of the pool.</summary>
        internal static uint RoundSeed(int runSeed, int round) => Hash($"round|{Text(runSeed)}|{Text(round)}");

        static uint Hash(string text) => DailyAlgorithm.Fnv($"{Namespace}|v{Text(Version)}|{text}");
        static string Text(int n) => n.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>How hard a stage's tray is asked to be.</summary>
    public readonly struct EndlessDifficulty
    {
        public EndlessDifficulty(double shuffle, double targetWinRate)
        {
            Shuffle = shuffle;
            TargetWinRate = targetWinRate;
        }

        public double Shuffle { get; }
        public double TargetWinRate { get; }
        /// <summary>The band, by the game's own labels. The tray made may measure a little easier or harder.</summary>
        public DifficultyLabel Band => DifficultyLabels.FromWinRate(TargetWinRate);
    }

    /// <summary>
    /// The Endless mode's numbers (endless.json): a difficulty that goes up a step a stage to a limit, the retries of a
    /// run, how long a stage may take to make, and the coins of the first stages. Immutable. Engine-free.
    /// </summary>
    public sealed class EndlessConfig
    {
        public const string Format = "cubehaul.endless";
        public const int SchemaVersion = 1;
        public const int MaxRetries = 99;

        public EndlessConfig(double shuffleStart = 0.4, double shuffleStep = 0.1, double shuffleMax = 2.6, double winRateStart = 1, double winRateStep = 0.03,
            double winRateMin = 0.4, int retries = 3, double timeoutSeconds = 10, int stageCoins = 10, int paidStages = 30)
        {
            Check(shuffleStart >= 0 && shuffleStep >= 0 && shuffleMax >= shuffleStart && shuffleMax <= 10, "shuffle must go from start up to max (0 to 10)");
            Check(winRateStart <= 1 && winRateStep >= 0 && winRateMin <= winRateStart && winRateMin >= 0, "targetWinRate must go from start down to min (1 to 0)");
            Check(retries >= 0 && retries <= MaxRetries, $"retries must be 0 to {MaxRetries}");
            Check(timeoutSeconds > 0 && timeoutSeconds <= 600, "timeoutSeconds must be over 0, to 600");
            Check(stageCoins >= 0 && stageCoins <= EconomyConfig.MaxAmount, $"rewards.coins must be 0 to {EconomyConfig.MaxAmount}");
            Check(paidStages >= 0 && paidStages <= 1000, "rewards.stages must be 0 to 1000");
            ShuffleStart = shuffleStart;
            ShuffleStep = shuffleStep;
            ShuffleMax = shuffleMax;
            WinRateStart = winRateStart;
            WinRateStep = winRateStep;
            WinRateMin = winRateMin;
            Retries = retries;
            Timeout = TimeSpan.FromSeconds(timeoutSeconds);
            StageCoins = stageCoins;
            PaidStages = paidStages;
        }

        public double ShuffleStart { get; }
        public double ShuffleStep { get; }
        public double ShuffleMax { get; }
        public double WinRateStart { get; }
        public double WinRateStep { get; }
        public double WinRateMin { get; }
        /// <summary>The retries a new run has, for all its stages.</summary>
        public int Retries { get; }
        /// <summary>How long a stage may be made for before its picture's baked tray is used.</summary>
        public TimeSpan Timeout { get; }
        /// <summary>Coins for a stage cleared the first time ever.</summary>
        public int StageCoins { get; }
        /// <summary>The stages that have coins: 1 to this. All the mode can ever pay is this times <see cref="StageCoins"/>.</summary>
        public int PaidStages { get; }

        public EndlessDifficulty For(int stage)
        {
            if (stage < 1) throw new ArgumentOutOfRangeException(nameof(stage));
            // Rounded, so a step's error never moves a stage to another band.
            double shuffle = Math.Round(ShuffleStart + ShuffleStep * (stage - 1), 6), rate = Math.Round(WinRateStart - WinRateStep * (stage - 1), 6);
            return new EndlessDifficulty(Math.Min(ShuffleMax, shuffle), Math.Max(WinRateMin, rate));
        }

        static void Check(bool ok, string problem)
        {
            if (!ok) throw new ArgumentException(problem);
        }

        /// <summary>
        /// Reads endless.json:
        /// <code>
        /// { "format": "cubehaul.endless", "schemaVersion": 1, "algorithm": 1,
        ///   "shuffle": { "start": 0.4, "step": 0.1, "max": 2.6 }, "targetWinRate": { "start": 1, "step": 0.03, "min": 0.4 },
        ///   "retries": 3, "timeoutSeconds": 10, "rewards": { "coins": 10, "stages": 30 } }
        /// </code>
        /// Null, with the problem, when it is not valid or is for another algorithm version.
        /// </summary>
        public static EndlessConfig Read(string text, out string problem)
        {
            problem = null;
            try
            {
                JsonValue root = JsonParser.Parse(text ?? "");
                JsonValue format = root.IsObject ? root.Get("format") : null;
                if (format == null || format.Kind != JsonKind.String || format.String != Format) throw new FormatException("not a CubeHaul endless file");
                Only(root, "the file", "format", "schemaVersion", "algorithm", "shuffle", "targetWinRate", "retries", "timeoutSeconds", "rewards");
                if (Whole(root, "schemaVersion") != SchemaVersion) throw new FormatException($"schemaVersion must be {SchemaVersion}");
                if (Whole(root, "algorithm") != EndlessAlgorithm.Version) throw new FormatException($"algorithm must be {EndlessAlgorithm.Version}");
                JsonValue shuffle = Group(root, "shuffle", "start", "step", "max"), rate = Group(root, "targetWinRate", "start", "step", "min"), rewards = Group(root, "rewards", "coins", "stages");
                return new EndlessConfig(Number(shuffle, "start"), Number(shuffle, "step"), Number(shuffle, "max"), Number(rate, "start"), Number(rate, "step"), Number(rate, "min"),
                    Whole(root, "retries"), Number(root, "timeoutSeconds"), Whole(rewards, "coins"), Whole(rewards, "stages"));
            }
            catch (Exception e)
            {
                problem = e.Message;
                return null;
            }
        }

        static JsonValue Group(JsonValue root, string key, params string[] fields)
        {
            JsonValue v = root.Get(key);
            if (v == null || !v.IsObject) throw new FormatException($"no {key} object");
            Only(v, key, fields);
            return v;
        }

        static void Only(JsonValue o, string what, params string[] fields)
        {
            foreach (KeyValuePair<string, JsonValue> m in o.Members)
                if (Array.IndexOf(fields, m.Key) < 0) throw new FormatException($"{what} has the unknown field \"{m.Key}\"");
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
