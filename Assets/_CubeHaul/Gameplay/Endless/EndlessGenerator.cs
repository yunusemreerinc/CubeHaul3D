using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CubeHaul.Gameplay.Daily;
using CubeHaul.Gameplay.Difficulty;
using CubeHaul.Levels;
using CubeHaul.Levels.Generation;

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
        public EndlessStage(int run, int stage, LevelDefinition level, string pictureLevelId, EndlessSource source, EndlessDifficulty difficulty,
            DifficultyBand band = null)
        {
            Band = band;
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
        /// <summary>The difficulty chosen for the run (Task 56), or null: it rises stage by stage.</summary>
        public DifficultyBand Band { get; }

        public override string ToString() => $"{Level.LevelId} ({PictureLevelId}, {Source}, {Band?.Id ?? Difficulty.Band.ToString()})";
    }

    /// <summary>
    /// Makes a run's stage (Task 55, docs/ENDLESS.md) as the Daily Puzzle is made (<see cref="DailyGenerator"/>): a picture
    /// from the same vetted pool, every one once before any comes again, with a new tray of the stage's difficulty that
    /// both the solver and the careful player win. When no attempt passes, or the time is up, the picture's baked tray
    /// takes its place, checked the same way. Classic rules only. The same run seed, stage and source give the same level.
    /// A run of one difficulty (Task 56, docs/DIFFICULTY_BANDS.md) takes only pictures and trays of its band, whatever the
    /// stage; its ready trays are the picture's own and its five difficulties'.
    /// Engine-free and free of shared state, so it can run on a worker thread.
    /// </summary>
    public static class EndlessGenerator
    {
        public const string ThemeId = "endless";

        /// <param name="source">What the stage was when it started (<see cref="EndlessSource.Unknown"/>: it has not). A
        /// generated one has no time limit: it must come out the same.</param>
        /// <param name="find">A copy of the game's level with this id, or null.</param>
        /// <param name="bake">Makes the tray (null: the game's generator).</param>
        /// <param name="bands">The difficulties, for a run of one.</param>
        /// <param name="band">The run's difficulty, or null: it rises stage by stage. <paramref name="pool"/> is then <see cref="PoolFor"/>'s.</param>
        /// <param name="variantsOf">The ids of a picture's levels in other difficulties, or null.</param>
        /// <returns>The stage, or null when none of the pictures gives one.</returns>
        public static EndlessStage Create(int run, int runSeed, int stage, EndlessConfig config, DailyPool pool, Func<string, LevelDefinition> find,
            EndlessSource source = EndlessSource.Unknown, CancellationToken cancel = default, Func<LevelDefinition, CancellationToken, LevelDefinition> bake = null,
            DifficultyBands bands = null, DifficultyBand band = null, Func<string, IReadOnlyList<string>> variantsOf = null)
        {
            if (config == null) throw new ArgumentNullException(nameof(config));
            if (pool == null) throw new ArgumentNullException(nameof(pool));
            if (find == null) throw new ArgumentNullException(nameof(find));
            if (band != null && bands == null) throw new ArgumentNullException(nameof(bands));
            EndlessDifficulty difficulty = config.For(stage);
            int attempts = band != null ? bands.Attempts : EndlessAlgorithm.Attempts;
            string levelId = EndlessState.LevelIdOf(run, stage);
            using (CancellationTokenSource timed = CancellationTokenSource.CreateLinkedTokenSource(cancel))
            {
                if (source == EndlessSource.Unknown) timed.CancelAfter(config.Timeout);
                for (int p = 0; p < (band != null ? pool.Pictures.Count : Math.Min(DailyGenerator.MaxPictures, pool.Pictures.Count)); p++)
                {
                    cancel.ThrowIfCancellationRequested();
                    // A band turns more pictures down: what takes their place comes in an order of the stage's own, so it is
                    // rarely the picture of the stage just before or after.
                    string picture = band != null && p > 0
                        ? pool.Deal(p - 1, 0, _ => (uint)EndlessAlgorithm.SeedFor(runSeed, stage))
                        : pool.Deal(stage - 1, p, round => EndlessAlgorithm.RoundSeed(runSeed, round));
                    LevelDefinition from = find(picture);
                    // Mechanics are not generated for or verified yet: such a picture is not used.
                    if (from == null || from.Rules != null) continue;
                    for (int attempt = 0; attempt < attempts && p < DailyGenerator.MaxPictures && source != EndlessSource.Baked && !timed.IsCancellationRequested; attempt++)
                    {
                        int seed = EndlessAlgorithm.SeedFor(runSeed, stage, attempt);
                        LevelDefinition asked = DailyGenerator.WithoutTray(from, levelId, ThemeId, seed, difficulty.Shuffle,
                            band != null ? band.TargetWinRate : difficulty.TargetWinRate, band != null ? bands.Candidates : EndlessAlgorithm.Candidates);
                        band?.Ask(asked, seed);
                        try
                        {
                            LevelDefinition made = DailyGenerator.TryMake(asked, bake ?? (band != null ? BakeAsAsked : (Func<LevelDefinition, CancellationToken, LevelDefinition>)null), timed.Token);
                            if (made != null && (band == null || band.ProblemWith(made) == null))
                                return new EndlessStage(run, stage, made, picture, EndlessSource.Generated, DifficultyOf(made, band, difficulty), band);
                        }
                        catch (Exception) when (!cancel.IsCancellationRequested)
                        {
                            break; // the time is up
                        }
                    }
                    foreach (LevelDefinition ready in Ready(from, band != null ? variantsOf?.Invoke(picture) : null, find))
                    {
                        if (band != null && band.ProblemWith(ready) != null) continue;
                        LevelDefinition baked = DailyGenerator.WithItsOwnTray(ready, levelId, ThemeId);
                        if (DailyGenerator.IsWinnable(baked, cancel)) return new EndlessStage(run, stage, baked, picture, EndlessSource.Baked, DifficultyOf(baked, band, difficulty), band);
                    }
                }
            }
            return null;
        }

        /// <summary>The pictures of the pool a band can use, in the pool's order; null when there are none.</summary>
        public static DailyPool PoolFor(DifficultyBand band, DailyPool pool, Func<string, LevelDefinition> find)
        {
            string[] ids = pool.Pictures.Where(id => find(id) is LevelDefinition level && band.PictureProblem(level) == null).ToArray();
            return ids.Length > 0 ? new DailyPool(ids) : null;
        }

        static IEnumerable<LevelDefinition> Ready(LevelDefinition own, IReadOnlyList<string> variants, Func<string, LevelDefinition> find)
        {
            yield return own;
            if (variants == null) yield break;
            foreach (string id in variants)
                if (find(id) is LevelDefinition level) yield return level;
        }

        static EndlessDifficulty DifficultyOf(LevelDefinition level, DifficultyBand band, EndlessDifficulty rising) =>
            band == null ? rising : new EndlessDifficulty(level.Generation?.Shuffle ?? band.Shuffle.Min, band.TargetWinRate);

        /// <summary>The game's generator, but not its last resort, which mixes less than asked: that would be of an easier band.</summary>
        static LevelDefinition BakeAsAsked(LevelDefinition level, CancellationToken cancel)
        {
            BakeResult r = LevelBaker.Bake(level, cancel);
            return r.Verified && r.Build.Path == BuildPath.Candidate ? r.Level : null;
        }
    }
}
