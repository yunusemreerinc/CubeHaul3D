using System;
using System.Threading;
using System.Threading.Tasks;

namespace CubeHaul.Levels.Generation
{
    /// <summary>A level with its generated tray, and how the tray was built.</summary>
    public sealed class BakeResult
    {
        /// <summary>A copy of the input level with <c>tray</c> and <c>difficultyMetadata</c> filled in.</summary>
        public LevelDefinition Level { get; internal set; }
        public BuildResult Build { get; internal set; }
        /// <summary>
        /// For a level with mechanics (Tasks 42–43): the tray checked with the level's own rules. The generator builds and
        /// verifies trays for the classic picture only, so its verdict does not count for such a level. Null for a classic
        /// level.
        /// </summary>
        public SolveCheck? RulesCheck { get; internal set; }
        /// <summary>
        /// False if the tray could not be verified as solvable: by the generator for a classic level
        /// (<see cref="BuildPath.Unverified"/>), by the greedy solver with the level's rules otherwise (never true for
        /// rules it does not play).
        /// </summary>
        public bool Verified => RulesCheck.HasValue ? RulesCheck.Value.Solved : Build.Verified;
    }

    /// <summary>What baking one level file would do.</summary>
    public sealed class BakeFileResult
    {
        /// <summary>The file could not be read; see <see cref="Read"/>.Errors.</summary>
        public bool ReadFailed => !Read.Ok;
        public LevelReadResult Read { get; internal set; }
        /// <summary>False if the level has no generation settings (nothing to bake; the file is left as it is).</summary>
        public bool HasGeneration { get; internal set; }
        /// <summary>The baked file text (canonical format), or null when there is nothing to bake.</summary>
        public string Text { get; internal set; }
        /// <summary>True if <see cref="Text"/> differs from the file: its tray or difficulty is not what its settings give.</summary>
        public bool Changed { get; internal set; }
        public BakeResult Bake { get; internal set; }
    }

    /// <summary>
    /// Turns a level's generation settings into a static tray and difficulty: exactly what the TypeScript export wrote
    /// into the ten level files (Tools/ts-reference/scripts/level-examples.ts builtInDefinition). Used by the Editor's
    /// bake menu (ahead of time), and at runtime for a level that ships without a tray.
    /// </summary>
    public static class LevelBaker
    {
        /// <summary>
        /// Why the generator makes no tray for a level with this mechanic, or null when it does (for the classic picture;
        /// <see cref="Bake"/> then checks it with the level's rules).
        /// </summary>
        public static string Refusal(string mechanic)
        {
            // The generator makes classic crates only: a multi-color tray (Task 45) is written by hand, never replaced.
            if (mechanic == Mechanics.MultiColorName) return "the generator does not make multi-color crates (Task 45): such a tray is written by hand";
            // Nor does it count cubes under others (Task 46): its tray would leave their trucks out.
            if (mechanic == Mechanics.StackedName) return "the generator does not count stacked cubes (Task 46): such a tray is written by hand";
            return null;
        }

        public static BakeResult Bake(LevelDefinition level, CancellationToken cancel = default)
        {
            if (level == null) throw new ArgumentNullException(nameof(level));
            if (level.Rules?.Mechanics != null)
                foreach (string mechanic in level.Rules.Mechanics)
                {
                    string refusal = Refusal(mechanic);
                    if (refusal != null) throw new NotSupportedException(refusal);
                }
            GenerationOptions options = GenerationOptions.For(level);
            BuildResult build = LevelBuilder.Build(level.Picture, options, cancel);
            LevelDefinition baked = level.DeepCopy();
            baked.Tray = build.Tray.DeepCopy();
            // The generator does not know mechanics yet (Task 42): it builds the tray for the classic picture. A level with
            // mechanics is then measured as it is played, by its own rules, so its difficulty is not the classic one's.
            bool mechanics = level.HasMechanics;
            SolveCheck? rules = mechanics ? GreedySolver.Check(baked) : (SolveCheck?)null;
            if (rules.HasValue && rules.Value.Verdict == SolveVerdict.Unsupported)
                throw new NotSupportedException("cannot measure the level: " + rules.Value.Reason);
            SolveResult greedy = mechanics ? rules.Value.Result : GreedySolver.Solve(level.Picture, level.Edges, level.SlotCount, build.Tray);
            double winRate = mechanics ? RandomPlayer.WinRate(baked, RandomPlayer.DefaultGames, 1, cancel) : build.WinRate;
            baked.DifficultyMetadata = new DifficultyMetadata
            {
                WinRate = winRate,
                Label = DifficultyLabels.FromWinRate(winRate),
                RandomGames = RandomPlayer.DefaultGames,
                Greedy = new GreedyResult { Solved = greedy.Solved, Ticks = greedy.Ticks, Taps = greedy.Taps },
            };
            return new BakeResult { Level = baked, Build = build, RulesCheck = rules };
        }

        /// <summary>
        /// Bakes a level file's text: the Editor's bake and verify menus. The result is the canonical file text
        /// (<see cref="LevelDefinitionWriter.ToJson"/>), so an up-to-date file is left byte for byte unchanged.
        /// </summary>
        public static BakeFileResult BakeFile(string text, CancellationToken cancel = default)
        {
            var result = new BakeFileResult { Read = LevelDefinitionReader.Read(text) };
            if (!result.Read.Ok) return result;
            LevelDefinition level = result.Read.Level;
            result.HasGeneration = level.Generation != null;
            if (!result.HasGeneration) return result;
            result.Bake = Bake(level, cancel);
            result.Text = LevelDefinitionWriter.ToJson(result.Bake.Level);
            result.Changed = result.Text != text;
            return result;
        }

        /// <summary>
        /// The level as given if it has a static tray; otherwise baked on a worker thread (cube-hunt builds levels in a
        /// Web Worker for the same reason: about a second on a phone).
        /// </summary>
        public static async Task<LevelDefinition> EnsureTrayAsync(LevelDefinition level, CancellationToken cancel = default)
        {
            if (level == null) throw new ArgumentNullException(nameof(level));
            if (level.Tray != null) return level;
            BakeResult baked = await BakeAsync(level, cancel).ConfigureAwait(false);
            return baked.Level;
        }

        /// <summary><see cref="Bake"/> on a worker thread.</summary>
        public static Task<BakeResult> BakeAsync(LevelDefinition level, CancellationToken cancel = default)
        {
            if (level == null) throw new ArgumentNullException(nameof(level));
            LevelDefinition copy = level.DeepCopy(); // the caller may change its level meanwhile
            return Task.Run(() => Bake(copy, cancel), cancel);
        }
    }
}
