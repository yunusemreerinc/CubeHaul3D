using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CubeHaul.Gameplay.Daily;
using CubeHaul.Gameplay.Difficulty;
using CubeHaul.Gameplay.Economy;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Levels;

namespace CubeHaul.Gameplay.Endless
{
    /// <summary>
    /// The Endless mode over the player's progress (Task 55, docs/ENDLESS.md): one run at a time, its stages made on a
    /// worker thread, the one to play and the one after it (so the next is there when a stage is cleared). Everything a
    /// run does (start, a stage begun, a retry, a stage cleared with its coins, the end) changes the progress, and the
    /// caller saves once after it. A difficulty can be chosen for the next run (Task 56, docs/DIFFICULTY_BANDS.md); the one
    /// being played keeps its own. The levels' progress is never touched. Used from one thread. Engine-free.
    /// </summary>
    public sealed class EndlessService : IDisposable
    {
        /// <summary>The subject of a stage's coin transaction.</summary>
        public const string CoinSubject = "endless";

        sealed class Making
        {
            public int Run, Stage;
            public CancellationTokenSource Cancel;
            public Task<EndlessStage> Task;
            public EndlessStage Result => Task.Status == TaskStatus.RanToCompletion ? Task.Result : null;
        }

        readonly DailyPool pool;
        readonly Func<string, LevelDefinition> find;
        readonly Func<int> newSeed;
        readonly Func<LevelDefinition, CancellationToken, LevelDefinition> bake;
        readonly Func<string, IReadOnlyList<string>> variantsOf;
        readonly Dictionary<string, Lazy<DailyPool>> bandPools = new Dictionary<string, Lazy<DailyPool>>(StringComparer.Ordinal);
        readonly List<Making> made = new List<Making>();

        /// <param name="find">A copy of the game's level with this id, or null. Called from the worker thread.</param>
        /// <param name="bands">The difficulties to choose from, or null: every run's rises.</param>
        /// <param name="variantsOf">The ids of a picture's levels in other difficulties, or null. Called from the worker thread.</param>
        /// <param name="newSeed">A new run's seed, 0 or more (null: random).</param>
        public EndlessService(EndlessConfig config, DailyPool pool, Func<string, LevelDefinition> find, PlayerProgress progress, EconomyService economy = null,
            Func<int> newSeed = null, Func<LevelDefinition, CancellationToken, LevelDefinition> bake = null, DifficultyBands bands = null, Func<string, IReadOnlyList<string>> variantsOf = null)
        {
            Bands = bands;
            this.variantsOf = variantsOf;
            Config = config ?? throw new ArgumentNullException(nameof(config));
            this.pool = pool ?? throw new ArgumentNullException(nameof(pool));
            this.find = find ?? throw new ArgumentNullException(nameof(find));
            Progress = progress ?? throw new ArgumentNullException(nameof(progress));
            if (economy != null && economy.Progress != progress) throw new ArgumentException("the economy is over another progress", nameof(economy));
            Economy = economy;
            this.newSeed = newSeed ?? (() => Guid.NewGuid().GetHashCode() & int.MaxValue);
            this.bake = bake;
        }

        public EndlessConfig Config { get; }
        /// <summary>The difficulties to choose from, or null.</summary>
        public DifficultyBands Bands { get; }
        /// <summary>The difficulty the next run will have, or null: it rises stage by stage (also when the game has the chosen one no more).</summary>
        public DifficultyBand Selected => Bands?.Find(State.Selected);
        /// <summary>The difficulty of the run being played, or null: it rises, or there is no run.</summary>
        public DifficultyBand RunBand => Bands?.Find(Run?.Difficulty);

        /// <summary>
        /// Chooses the difficulty of the next run (null: it rises). The run being played, its stage and what is being made
        /// stay as they are. True when it changed: the caller saves. False too for one the game does not have.
        /// </summary>
        public bool Select(string difficulty)
        {
            if (State.Selected == difficulty || (difficulty != null && Bands?.Find(difficulty) == null)) return false;
            State.Select(difficulty);
            return true;
        }

        public PlayerProgress Progress { get; }
        public EconomyService Economy { get; }
        public EndlessState State => Progress.Endless;
        public EndlessRun Run => State.Run;
        /// <summary>Coins are given now: the economy is on and open.</summary>
        public bool CoinsOn => Economy != null && Economy.Enabled && Economy.Wallet.StarterGranted;

        // ---- Making the stages ----

        /// <summary>Stages made or being made that are held: never more than two, however long the run.</summary>
        public int Held => made.Count;

        Making Current => Run == null ? null : made.Find(m => m.Run == Run.Number && m.Stage == Run.Stage);

        /// <summary>The run's stage to play when it is made, else null.</summary>
        public EndlessStage Ready => Current?.Result;
        public bool IsPreparing => Current != null && !Current.Task.IsCompleted;
        /// <summary>It could not be made; <see cref="Prepare"/> tries again.</summary>
        public bool HasFailed => Current != null && Current.Task.IsCompleted && Current.Result == null;

        /// <summary>Starts making the run's stage unless it is made or being made. Nothing without a run.</summary>
        public void Prepare()
        {
            if (Run == null) return;
            if (HasFailed) Drop(Current);
            if (Current == null) Make(Run.Stage, Run.Source);
        }

        /// <summary>Starts making the stage after it, once the run's own is made.</summary>
        public void PrepareNext()
        {
            if (Ready == null || made.Exists(m => m.Run == Run.Number && m.Stage == Run.Stage + 1)) return;
            Make(Run.Stage + 1, EndlessSource.Unknown);
        }

        void Make(int stage, EndlessSource source)
        {
            // Only the stage to play and the next are kept.
            foreach (Making old in made.Where(m => m.Run != Run.Number || m.Stage < Run.Stage || m.Stage > Run.Stage + 1).ToArray()) Drop(old);
            int run = Run.Number, seed = Run.Seed;
            string difficulty = Run.Difficulty;
            DifficultyBand band = RunBand;
            Lazy<DailyPool> pictures = band != null ? PoolOf(band) : null;
            var cancel = new CancellationTokenSource();
            CancellationToken token = cancel.Token;
            made.Add(new Making
            {
                Run = run, Stage = stage, Cancel = cancel,
                Task = Task.Run(() =>
                {
                    if (difficulty != null && band == null) return null; // the game has it no more: the run can only be ended
                    DailyPool from = band != null ? pictures.Value : pool;
                    return from == null ? null : EndlessGenerator.Create(run, seed, stage, Config, from, find, source, token, bake, Bands, band, variantsOf);
                }, token),
            });
        }

        /// <summary>The band's pictures, looked for once, on the worker thread (a failure is not kept).</summary>
        Lazy<DailyPool> PoolOf(DifficultyBand band)
        {
            if (!bandPools.TryGetValue(band.Id, out Lazy<DailyPool> pictures))
                bandPools[band.Id] = pictures = new Lazy<DailyPool>(() => EndlessGenerator.PoolFor(band, pool, find), LazyThreadSafetyMode.PublicationOnly);
            return pictures;
        }

        void Drop(Making m)
        {
            m.Cancel.Cancel(); // not disposed: the worker may still look at the token
            made.Remove(m);
        }

        /// <summary>Waits for the run's stage (tests, tools); null when it could not be made.</summary>
        public EndlessStage Wait()
        {
            Prepare();
            try
            {
                Current?.Task.Wait();
            }
            catch (AggregateException)
            {
                // HasFailed says so.
            }
            return Ready;
        }

        // ---- The run ----

        /// <summary>A new run at stage 1, of the chosen difficulty. False while one is being played: it is ended first.</summary>
        public bool Start()
        {
            if (Run != null) return false;
            if (Selected == null) State.Select(null); // one the game does not have any more
            State.Start(newSeed() & int.MaxValue, Config.Retries);
            return true;
        }

        /// <summary>It is the run's stage to play.</summary>
        public bool IsCurrent(EndlessStage stage) => stage != null && Run != null && stage.Run == Run.Number && stage.Stage == Run.Stage;

        /// <summary>The stage begins: what it was made from is kept, so it is the same level when the game is opened again. True when that is new.</summary>
        public bool Begin(EndlessStage stage)
        {
            if (!IsCurrent(stage) || Run.Source == stage.Source) return false;
            State.SetSource(stage.Source);
            return true;
        }

        /// <summary>A started stage is given up to be played again. False, nothing changes, with no retry left or when it is not the stage to play.</summary>
        public bool UseRetry(EndlessStage stage)
        {
            if (!IsCurrent(stage) || Run.Retries == 0) return false;
            State.SpendRetry();
            return true;
        }

        /// <summary>
        /// The stage is won: its points, the best, the next stage and its coins, once. False, nothing changes, for a result
        /// not won or another level's, or reported again (the run is a stage further then).
        /// </summary>
        public bool Clear(EndlessStage stage, LevelResult result, out LevelReward reward)
        {
            reward = LevelReward.Nothing;
            if (result == null) throw new ArgumentNullException(nameof(result));
            if (!IsCurrent(stage) || !result.Won || result.IsRecorded || !string.Equals(result.LevelId, stage.Level.LevelId, StringComparison.Ordinal)) return false;
            string id = Progress.IssueResultId(result.LevelId);
            State.Clear(PointsFor(stage.Stage, result.Stars));
            reward = Pay(result);
            result.Stamp(id, 0, result.Stars, true);
            return true;
        }

        /// <summary>
        /// The coins of every stage cleared and not paid before, by any run of any difficulty: each stage pays once ever, and only the
        /// first <see cref="EndlessConfig.PaidStages"/>. What cannot be paid now (economy off, wallet full) is paid with a
        /// later stage.
        /// </summary>
        LevelReward Pay(LevelResult result)
        {
            if (!CoinsOn || Config.StageCoins == 0) return LevelReward.Nothing;
            int coins = 0;
            CoinTransaction last = null;
            for (int s = State.PaidStage + 1; s <= Math.Min(State.MostStages, Config.PaidStages); s++)
            {
                WalletRefusal r = Economy.Grant(Config.StageCoins, CoinSubject, GrantIdFor(s), out CoinTransaction t);
                if (r != WalletRefusal.None)
                {
                    if (coins == 0) return new LevelReward(result.LevelId, 0, 0, 0, null, r);
                    break;
                }
                State.MarkPaid(s);
                coins += Config.StageCoins;
                last = t;
            }
            return coins == 0 ? LevelReward.Nothing : new LevelReward(result.LevelId, 0, result.Stars, coins, last, WalletRefusal.None);
        }

        /// <summary>The run ends here: its result is kept as the last one. False without a run.</summary>
        public bool End()
        {
            if (Run == null) return false;
            State.End();
            foreach (Making m in made.ToArray()) Drop(m);
            return true;
        }

        /// <summary>The id of a stage's one reward, the source of its coin transaction: "endless-stage-7".</summary>
        public static string GrantIdFor(int stage) => EndlessState.IdPrefix + "stage-" + stage.ToString(CultureInfo.InvariantCulture);

        /// <summary>100 a star, and 10 for each stage come so far. Time and retries do not count.</summary>
        public static int PointsFor(int stage, int stars) => 100 * stars + 10 * stage;

        public void Dispose()
        {
            foreach (Making m in made.ToArray()) Drop(m);
        }
    }

    /// <summary>The Endless mode's texts (English, as the game's others).</summary>
    public static class EndlessTexts
    {
        public const string Title = "Endless";
        public const string Start = "Start a run";
        public const string Continue = "Continue";
        public const string EndRun = "End run";
        public const string EndRunSure = "Tap again to end";
        public const string NextStage = "Next stage";
        public const string Preparing = "Preparing...";
        public const string TryAgain = "Try again";
        public const string Failed = "Could not prepare the stage.";
        public const string Rules = "Stage after stage, as far as you can go.\nRestarting or leaving a stage you started costs a retry.\nWith none left, a stuck stage ends the run.";

        /// <summary>The choice that is none of the bands: Task 55's curve.</summary>
        public const string Rising = "Rising";
        public const string RisingDescription = "Starts easy and gets a little harder every stage.";
        public const string DifficultyGone = "This difficulty is no longer in the game.\nEnd the run to start another.";

        /// <summary>What the chosen difficulty is; while a run is being played, that the choice is not for it.</summary>
        public static string Describe(EndlessService endless)
        {
            DifficultyBand band = endless.Selected;
            return (endless.Run != null ? "Next run · " : "") + (band != null ? $"{band.Name}: {band.Description}" : $"{Rising}: {RisingDescription}");
        }

        /// <summary>The top bar: "Stage 7 · Mushroom".</summary>
        public static string StageTitle(EndlessStage stage) => $"Stage {N(stage.Stage)} · {stage.Level.Name}";

        /// <summary>Home's second line: the stage that waits, else the best of the chosen difficulty.</summary>
        public static string HomeLine(EndlessState state)
        {
            int best = state.BestOf(state.Selected).Stage;
            return state.Run != null ? $"Stage {N(state.Run.Stage)}" : best > 0 ? $"Best: {N(best)}" : "New";
        }

        /// <summary>The best of the run's difficulty, or without a run of the chosen one.</summary>
        public static string Best(EndlessState state)
        {
            EndlessBest best = state.BestOf(state.Run != null ? state.Run.Difficulty : state.Selected);
            return best.Stage == 0 ? "No stage cleared yet" : $"Best: {Stages(best.Stage)} · {N(best.Score)} points";
        }

        /// <param name="band">The run's difficulty, or null: it rises.</param>
        public static string RunLine(EndlessRun run, EndlessConfig config, DifficultyBand band = null) =>
            $"Stage {N(run.Stage)} · {band?.Name ?? (run.Difficulty != null ? run.Difficulty : DifficultyLabels.ToJson(config.For(run.Stage).Band))}\n{N(run.Score)} points · {Retries(run.Retries)}";

        /// <summary>How the last run ended.</summary>
        public static string LastRun(EndlessState state) =>
            $"Last run: {Stages(state.LastStages)} · {N(state.LastScore)} points" + (state.LastStages > 0 && state.LastScore == state.BestOf(state.LastDifficulty).Score ? "\nYour best score!" : "");

        /// <summary>The coins still to be had: "+10 coins for each new stage, up to stage 30"; empty when there are none.</summary>
        public static string Reward(EndlessService endless) =>
            !endless.CoinsOn || endless.Config.StageCoins == 0 || endless.State.PaidStage >= endless.Config.PaidStages ? ""
                : $"+{N(endless.Config.StageCoins)} coins for each new stage, up to stage {N(endless.Config.PaidStages)}";

        /// <summary>The won panel: why these stars, then the stage's points and the run's.</summary>
        public static string WonBody(EndlessStage stage, LevelResult result, EndlessState state)
        {
            if (result == null) return "";
            string total = state.Run != null ? $" · {N(state.Run.Score)} in all" : "";
            return $"{StarTexts.Explain(result)}\nStage {N(stage.Stage)} cleared: +{N(EndlessService.PointsFor(stage.Stage, result.Stars))} points{total}";
        }

        /// <summary>The stuck panel's button.</summary>
        public static string RetryLabel(int retries) => retries > 0 ? $"Retry ({N(retries)})" : EndRun;

        /// <summary>What leaving a started stage does.</summary>
        public static string LeaveHint(int retries) => retries > 0 ? $"It costs a retry: {Retries(retries)}." : "No retries left: the run ends.";

        static string Retries(int n) => n == 1 ? "1 retry left" : $"{N(n)} retries left";
        static string Stages(int n) => n == 1 ? "1 stage" : $"{N(n)} stages";
        static string N(int n) => n.ToString(CultureInfo.InvariantCulture);
    }
}
