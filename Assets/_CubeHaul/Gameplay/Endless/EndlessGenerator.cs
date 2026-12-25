using System;
using System.Threading;
using CubeHaul.Gameplay.Daily;
using CubeHaul.Levels;

namespace CubeHaul.Gameplay.Endless
{
    /// <summary>Where a stage's tray came from. The save keeps it once the stage has started, so it is the same again.</summary>
    public enum EndlessSource
    {
        /// <summary>Not started yet: whichever comes out.</summary>
        Unknown,
        Generated,
        /// <summary>The picture's own shipped tray: the generation failed or took too long.</summary>
        Baked,
    }

    /// <summary>One stage of a run, made and verified. Immutable (the level is this stage's own copy).</summary>
    public sealed class EndlessStage
    {
        public EndlessStage(int run, int stage, LevelDefinition level, string pictureLevelId, EndlessSource source, EndlessDifficulty difficulty)
        {
            Run = run;
            Stage = stage;
            Level = level ?? throw new ArgumentNullException(nameof(level));
            PictureLevelId = pictureLevelId;
            Source = source;
            Difficulty = difficulty;
        }

        public int Run { get; }
        /// <summary>From 1.</summary>
        public int Stage { get; }
        public LevelDefinition Level { get; }
        /// <summary>The game's level whose picture it is.</summary>
        public string PictureLevelId { get; }
        public EndlessSource Source { get; }
        public EndlessDifficulty Difficulty { get; }

        public override string ToString() => $"{Level.LevelId} ({PictureLevelId}, {Source}, {Difficulty.Band})";
    }

    /// <summary>
    /// Makes a run's stage (Task 55, docs/ENDLESS.md) as the Daily Puzzle is made (<see cref="DailyGenerator"/>): a picture
    /// from the same vetted pool, every one once before any comes again, with a new tray of the stage's difficulty that
    /// both the solver and the careful player win. When no attempt passes, or the time is up, the picture's baked tray
    /// takes its place, checked the same way. Classic rules only. The same run seed, stage and source give the same level.
    /// Engine-free and free of shared state, so it can run on a worker thread.
    /// </summary>
    public static class EndlessGenerator
    {
        public const string ThemeId = "endless";

        /// <param name="source">What the stage was when it started (<see cref="EndlessSource.Unknown"/>: it has not). A
        /// generated one has no time limit: it must come out the same.</param>
        /// <param name="find">A copy of the game's level with this id, or null.</param>
        /// <param name="bake">Makes the tray (null: the game's generator).</param>
        /// <returns>The stage, or null when none of the pictures gives one.</returns>
        public static EndlessStage Create(int run, int runSeed, int stage, EndlessConfig config, DailyPool pool, Func<string, LevelDefinition> find,
            EndlessSource source = EndlessSource.Unknown, CancellationToken cancel = default, Func<LevelDefinition, CancellationToken, LevelDefinition> bake = null)
        {
            if (config == null) throw new ArgumentNullException(nameof(config));
            if (pool == null) throw new ArgumentNullException(nameof(pool));
            if (find == null) throw new ArgumentNullException(nameof(find));
            EndlessDifficulty difficulty = config.For(stage);
            string levelId = EndlessState.LevelIdOf(run, stage);
            using (CancellationTokenSource timed = CancellationTokenSource.CreateLinkedTokenSource(cancel))
            {
                if (source == EndlessSource.Unknown) timed.CancelAfter(config.Timeout);
                for (int p = 0; p < Math.Min(DailyGenerator.MaxPictures, pool.Pictures.Count); p++)
                {
                    cancel.ThrowIfCancellationRequested();
                    string picture = pool.Deal(stage - 1, p, round => EndlessAlgorithm.RoundSeed(runSeed, round));
                    LevelDefinition from = find(picture);
                    // Mechanics are not generated for or verified yet: such a picture is not used.
                    if (from == null || from.Rules != null) continue;
                    for (int attempt = 0; attempt < EndlessAlgorithm.Attempts && source != EndlessSource.Baked && !timed.IsCancellationRequested; attempt++)
                    {
                        LevelDefinition asked = DailyGenerator.WithoutTray(from, levelId, ThemeId, EndlessAlgorithm.SeedFor(runSeed, stage, attempt),
                            difficulty.Shuffle, difficulty.TargetWinRate, EndlessAlgorithm.Candidates);
                        try
                        {
                            LevelDefinition made = DailyGenerator.TryMake(asked, bake, timed.Token);
                            if (made != null) return new EndlessStage(run, stage, made, picture, EndlessSource.Generated, difficulty);
                        }
                        catch (Exception) when (!cancel.IsCancellationRequested)
                        {
                            break; // the time is up
                        }
                    }
                    LevelDefinition baked = DailyGenerator.WithItsOwnTray(from, levelId, ThemeId);
                    if (DailyGenerator.IsWinnable(baked, cancel)) return new EndlessStage(run, stage, baked, picture, EndlessSource.Baked, difficulty);
                }
            }
            return null;
        }
    }
}
