using System;
using System.Threading;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Session;
using CubeHaul.Levels;
using CubeHaul.Levels.Generation;

namespace CubeHaul.Gameplay.Daily
{
    public enum DailySource
    {
        /// <summary>A tray made for the day from its seed, and verified.</summary>
        Generated,
        /// <summary>No generated tray could be verified: the picture's own baked tray (the published level's).</summary>
        Baked,
    }

    /// <summary>A day's puzzle, ready to play and checked to be winnable (Task 51).</summary>
    public sealed class DailyPuzzle
    {
        public DailyPuzzle(DailyDay day, LevelDefinition level, string pictureLevelId, DailySource source, int seed)
        {
            if (level == null) throw new ArgumentNullException(nameof(level));
            if (level.LevelId != day.LevelId) throw new ArgumentException($"the level of {day} must be \"{day.LevelId}\", not \"{level.LevelId}\"", nameof(level));
            Day = day;
            Level = level;
            PictureLevelId = pictureLevelId;
            Source = source;
            Seed = seed;
        }

        public DailyDay Day { get; }
        public LevelDefinition Level { get; }
        /// <summary>The level of the game whose picture it is.</summary>
        public string PictureLevelId { get; }
        public DailySource Source { get; }
        /// <summary>The seed of the generated tray (of the day's first attempt for a baked one).</summary>
        public int Seed { get; }

        public override string ToString() => $"{Level.LevelId}: {PictureLevelId}, {Source}, seed {Seed}";
    }

    /// <summary>
    /// Makes a day's puzzle (Task 51, docs/DAILY.md): the day's picture from the pool with a new tray by the game's own
    /// generator (<see cref="LevelBaker"/>), from the day's seed. A tray counts only when the greedy solver empties the
    /// picture with it and a careful player wins it with the trucks' timing, without the +1 Slot. When no attempt passes
    /// (or the generator throws), the picture's own baked tray is used under the day's id, checked the same way; a picture
    /// the game does not have, or whose tray does not pass either, gives way to the next in the round. Deterministic.
    /// Engine-free and free of shared state, so it can run on a worker thread.
    /// </summary>
    public static class DailyGenerator
    {
        public const string ThemeId = "daily";
        /// <summary>Pictures looked at before giving up.</summary>
        public const int MaxPictures = 8;

        /// <param name="find">A copy of the game's level with this id, or null.</param>
        /// <param name="bake">Makes the tray (null: <see cref="LevelBaker"/>); a level without a tray or null: it failed.</param>
        /// <returns>The puzzle, or null when none of the pictures gives one.</returns>
        public static DailyPuzzle Create(DailyDay day, DailyPool pool, Func<string, LevelDefinition> find, CancellationToken cancel = default,
            Func<LevelDefinition, CancellationToken, LevelDefinition> bake = null)
        {
            if (pool == null) throw new ArgumentNullException(nameof(pool));
            if (find == null) throw new ArgumentNullException(nameof(find));
            for (int p = 0; p < Math.Min(MaxPictures, pool.Pictures.Count); p++)
            {
                string id = pool.PictureFor(day, p);
                LevelDefinition source = find(id);
                // Mechanics are not generated for (Tasks 42 to 49), so a picture with any is not a daily one.
                if (source == null || source.Rules != null) continue;
                for (int attempt = 0; attempt < DailyAlgorithm.Attempts; attempt++)
                {
                    int seed = DailyAlgorithm.SeedFor(day, attempt);
                    LevelDefinition made = TryMake(WithoutTray(source, day.LevelId, ThemeId, seed, DailyAlgorithm.Shuffle, DailyAlgorithm.TargetWinRate, DailyAlgorithm.Candidates), bake, cancel);
                    if (made != null) return new DailyPuzzle(day, made, id, DailySource.Generated, seed);
                }
                LevelDefinition baked = WithItsOwnTray(source, day.LevelId, ThemeId);
                if (IsWinnable(baked, cancel)) return new DailyPuzzle(day, baked, id, DailySource.Baked, DailyAlgorithm.SeedFor(day));
            }
            return null;
        }

        /// <summary>The picture's level under another id, with the settings to make a tray from and no tray yet.</summary>
        internal static LevelDefinition WithoutTray(LevelDefinition source, string levelId, string themeId, int seed, double shuffle, double targetWinRate, int candidates)
        {
            LevelDefinition level = WithItsOwnTray(source, levelId, themeId);
            level.Tray = null;
            level.DifficultyMetadata = null;
            level.Generation = new GenerationSettings
            {
                Seed = seed,
                Shuffle = shuffle,
                TargetWinRate = targetWinRate,
                Candidates = candidates,
                Columns = source.Generation?.Columns,
                BigChance = source.Generation?.BigChance,
            };
            return level;
        }

        /// <summary>The picture's level as it ships, under another id.</summary>
        internal static LevelDefinition WithItsOwnTray(LevelDefinition source, string levelId, string themeId)
        {
            LevelDefinition level = source.DeepCopy();
            level.LevelId = levelId;
            level.ThemeId = themeId;
            return level;
        }

        /// <summary>The level with its tray, or null: none was made, it cannot be won, or making it threw.</summary>
        /// <param name="bake">Null: the game's generator.</param>
        internal static LevelDefinition TryMake(LevelDefinition level, Func<LevelDefinition, CancellationToken, LevelDefinition> bake, CancellationToken cancel)
        {
            try
            {
                LevelDefinition made = (bake ?? Bake)(level, cancel);
                return made != null && made.LevelId == level.LevelId && IsWinnable(made, cancel) ? made : null;
            }
            catch (Exception) when (!cancel.IsCancellationRequested)
            {
                return null; // the baked tray takes over
            }
        }

        static LevelDefinition Bake(LevelDefinition level, CancellationToken cancel)
        {
            BakeResult r = LevelBaker.Bake(level, cancel);
            return r.Verified ? r.Level : null;
        }

        /// <summary>The solver empties the picture, and a careful player wins it as it is played, with no help.</summary>
        public static bool IsWinnable(LevelDefinition level, CancellationToken cancel = default)
        {
            if (level?.Tray == null || !GreedySolver.Check(level).Solved) return false;
            cancel.ThrowIfCancellationRequested();
            GameSession game = GameSession.For(level);
            return CarefulPlayer.Play(game, 1 / 60.0) == GameStatus.Won && !game.SlotBoostUsed;
        }
    }
}
