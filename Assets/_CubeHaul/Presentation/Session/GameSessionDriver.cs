using System;
using System.Collections.Generic;
using System.IO;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Achievements;
using CubeHaul.Gameplay.Boosters;
using CubeHaul.Gameplay.Boss;
using CubeHaul.Gameplay.Daily;
using CubeHaul.Gameplay.Challenge;
using CubeHaul.Gameplay.Difficulty;
using CubeHaul.Gameplay.Economy;
using CubeHaul.Gameplay.Endless;
using CubeHaul.Gameplay.Garage;
using CubeHaul.Gameplay.Gifts;
using CubeHaul.Gameplay.Flow;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Shuffle;
using CubeHaul.Gameplay.Themes;
using CubeHaul.Gameplay.Trucks;
using CubeHaul.Gameplay.Undo;
using CubeHaul.Gameplay.Weekly;
using CubeHaul.Gameplay.Wild;
using CubeHaul.Levels;
using CubeHaul.Levels.Boss;
using CubeHaul.Presentation.Grid;
using CubeHaul.Presentation.Trucks;
using UnityEngine;

namespace CubeHaul.Presentation.Session
{
    /// <summary>
    /// The game loop in the scene (Task 15, docs/SESSION.md): plays a level of the <see cref="LevelLibrary"/> as a
    /// <see cref="GameSession"/>. Every frame the frame time goes into a <see cref="SessionLoop"/> (whole 1/60 s steps,
    /// as cube-hunt at 60 Hz); the <see cref="GridPresenter"/> follows the board, the <see cref="TruckFleetView"/> draws
    /// the trucks and the cubes they load, in between steps. The player taps the tray (Task 16); <see cref="AutoPlay"/> taps
    /// the crates by themselves instead (demos, tests). 1x / 2x / 3x through <see cref="CycleSpeed"/> (the top bar's speed button).
    ///
    /// The level flow (Task 17, docs/GAME_FLOW.md): a <see cref="GameFlow"/> holds the start screen (nothing moves
    /// until Play), and opens the won or stuck panel only once the game is over and every truck is home. Restart and
    /// Retry play the level again, Next and Previous go round the library (after the last level, the first), +1 Slot
    /// calls GameEngine.AddSlot through the session (free in classic play: no ad or purchase in front of it).
    ///
    /// The coin economy (Task 37, docs/ECONOMY.md): off by default (classic play, cube-hunt parity: everything free, the
    /// wallet untouched). On, Hint, Undo, Wild Truck, Shuffle and +1 Slot cost coins, paid only once the action has
    /// happened, and a level's new star milestones pay coins, saved with the win in the same snapshot.
    ///
    /// Truck skins (Task 38, docs/TRUCK_SKINS.md): <see cref="Garage"/> over the progress and the economy; a skin is
    /// unlocked (coins once, or a progress condition) and chosen by its id, saved with the progress. Only the look.
    ///
    /// Progress (Task 19, docs/PROGRESS.md): the levels are listed by a <see cref="LevelCatalog"/> with the player's
    /// <see cref="PlayerProgress"/>. The game opens on the level the player is on, a won level is completed and opens
    /// the next, and both are saved at once (<see cref="ProgressStore"/>, a versioned file with a backup in
    /// Application.persistentDataPath) when <see cref="SaveProgress"/> is on, which the game scene sets. Off (the
    /// default, so tests and tools never touch the player's save) the progress lives in memory only.
    ///
    /// Themes (Task 20, docs/THEMES.md): with the library's themes file the catalog plays the levels theme by theme.
    /// The top bar's title counts within the theme ("2/3 · Rubber Duck"), Next and Previous stay in it, and a level or
    /// theme asked for by an id that does not exist (or is locked) is refused, not played.
    ///
    /// Bosses (Task 50, docs/BOSS.md): <see cref="PlayBoss"/> plays a boss's stages one after another through a
    /// <see cref="BossRun"/>, each as a level of its own session. Between two stages nothing can be played, and only the
    /// last stage's win is recorded and paid, once.
    ///
    /// The Daily Puzzle (Task 51, docs/DAILY.md): <see cref="OpenDaily"/> plays today's puzzle under an id of its own,
    /// outside the catalog. A win is kept in the save's daily ledger and changes nothing of the levels' progress.
    /// Achievements (Task 53, docs/ACHIEVEMENTS.md): unlocked by the levels won, saved in the win's own save.
    /// Endless (Task 55, docs/ENDLESS.md): <see cref="PlayEndless"/> plays the stage a run is at, outside the catalog as
    /// the Daily Puzzle; a started stage given up costs the run a retry.
    /// Weekly tasks (Task 54, docs/WEEKLY.md): a level won counts for the week it is won in, in the same save.
    /// </summary>
    public sealed class GameSessionDriver : MonoBehaviour
    {
        [SerializeField] GridPresenter grid;
        [SerializeField] TruckFleetView trucks;
        [SerializeField] LevelLibrary library;
        [SerializeField, Min(0)] int levelIndex;
        [SerializeField, Tooltip("Tap the crates by themselves (cube-hunt's reference policy): demos and tests. The tray takes touches.")]
        bool autoPlay;
        [SerializeField, Range(1, 3), Tooltip("1x, 2x or 3x.")]
        int speed = 1;
        [SerializeField, Tooltip("Start the level when Play mode starts. Off: call LoadLevel.")]
        bool playOnStart = true;
        [SerializeField, Tooltip("Open on the start screen (the level shown, nothing moving until Play).")]
        bool showStartScreen = true;
        [SerializeField, Tooltip("Keep the player's progress in a save file (persistentDataPath). Off: in memory only (tests, tools).")]
        bool saveProgress;
        [SerializeField, Tooltip("The save file's name in Application.persistentDataPath.")]
        string progressFile = "progress.json";
        [SerializeField, Tooltip("Every level open (testing, level design). Never saved.")]
        bool unlockAllLevels;
        [SerializeField, Tooltip("The Wild Truck booster (Task 34): send a truck for any cube you pick. Off: classic play, as cube-hunt.")]
        bool wildTruck;
        [SerializeField, Tooltip("The Shuffle booster (Task 35): put the tray's crates in a new order. Off: classic play, as cube-hunt.")]
        bool shuffle;
        [SerializeField, Tooltip("The offline coin economy (Task 37): boosters and +1 Slot cost coins, new stars pay coins. Off: classic play, everything free, the wallet untouched.")]
        bool economy;
        [SerializeField, Tooltip("The economy's prices and rewards (economy.json). None: the draft defaults (EconomyConfig.Default).")]
        TextAsset economyConfig;
        [SerializeField, Tooltip("The truck skins (skins.json, Task 38). None: the built-in catalog (SkinCatalog.Builtin).")]
        TextAsset skinCatalog;

        readonly GameFlow flow = new GameFlow();
        readonly SessionUndo undo = new SessionUndo();
        readonly LevelRunTally help = new LevelRunTally();
        ChallengeBudget challenge;
        BossRun boss;
        DailyRun dailyRun;
        DailyService daily;
        DailyPool dailyPool;
        bool dailyPoolRead;
        Func<DateTime> utcNow;
        int retries;
        BoosterPolicy undoPolicy;
        BoosterPolicy wildPolicy;
        BoosterPolicy shufflePolicy;
        LevelRepository levels;
        LevelDefinition level;
        SessionLoop loop;
        int playing = -1;
        FlowScreen reported = FlowScreen.Playing;
        ProgressStore store;
        LevelCatalog catalog;
        ThemeSet themes;
        bool themesRead;
        DifficultyTiers tiers;
        bool tiersRead;
        EconomyConfig economyValues;
        EconomyService economyService;
        SkinCatalog skinValues;
        GarageService garageService;

        /// <summary>A level started (a new session).</summary>
        public event Action<GameSessionDriver> LevelStarted;
        /// <summary>The last move was undone: <see cref="Session"/> is a new session, the one before that move (Task 33).</summary>
        public event Action<GameSessionDriver> Undone;
        /// <summary>
        /// A level of the catalog was won and its result recorded and saved (Task 36, docs/STARS.md): stars, help, result id.
        /// Not raised for the tutorial or a level from outside the catalog.
        /// </summary>
        public event Action<LevelResult> LevelFinished;
        /// <summary>A win paid coins (Task 37): the reward, raised after <see cref="LevelFinished"/>.</summary>
        public event Action<LevelReward> RewardPaid;
        /// <summary>A purchase was refused for want of coins (Task 37): the product.</summary>
        public event Action<string> PurchaseRefused;
        /// <summary>A truck skin was unlocked or chosen (Task 38), and saved.</summary>
        public event Action<GarageService> SkinChanged;
        /// <summary>The speed changed (1, 2 or 3).</summary>
        public event Action<int> SpeedChanged;
        /// <summary>The start screen, playing, or an end panel (GameFlow.ScreenChanged).</summary>
        public event Action<FlowScreen> ScreenChanged
        {
            add => flow.ScreenChanged += value;
            remove => flow.ScreenChanged -= value;
        }

        public GameFlow Flow => flow;
        public FlowScreen Screen => flow.Screen;
        /// <summary>The library's levels (read once), or those given to <see cref="UseLevels"/>; null without a library.</summary>
        public LevelRepository Levels
        {
            get
            {
                if (levels == null && library != null)
                {
                    LevelRepository repo = library.Load();
                    if (!repo.HasErrors && repo.Count > 0) levels = repo;
                    else Debug.LogWarning("GameSessionDriver: the level library has no playable levels.", this);
                }
                return levels;
            }
        }
        public int LevelCount => Levels?.Count ?? 0;

        public bool SaveProgress
        {
            get => saveProgress;
            set
            {
                if (saveProgress == value) return;
                saveProgress = value;
                store = null;
                catalog = null;
            }
        }

        public bool UnlockAllLevels
        {
            get => unlockAllLevels;
            set
            {
                unlockAllLevels = value;
                if (catalog != null) catalog.UnlockAll = value;
            }
        }

        /// <summary>The save file's full path when progress is saved to a file.</summary>
        public string ProgressPath => store?.Storage is FileProgressStorage f ? f.MainPath : Path.Combine(Application.persistentDataPath, progressFile);

        /// <summary>Where the progress is kept; made on first use (a file, or memory, see <see cref="SaveProgress"/>).</summary>
        public ProgressStore ProgressStore
        {
            get
            {
                if (store == null)
                    store = new ProgressStore(saveProgress ? new FileProgressStorage(Path.Combine(Application.persistentDataPath, progressFile)) : (IProgressStorage)new MemoryProgressStorage());
                return store;
            }
        }

        /// <summary>
        /// The levels with the player's progress (loaded from the save on first use), or null without levels. A bad save
        /// falls back to its backup or a fresh start, and says so in the console.
        /// </summary>
        public LevelCatalog Catalog
        {
            get
            {
                if (catalog == null && Levels != null)
                {
                    ProgressStore s = ProgressStore;
                    PlayerProgress progress = s.Load();
                    if (s.LastOutcome == ProgressLoadOutcome.FromBackup || s.LastOutcome == ProgressLoadOutcome.Reset || s.LastOutcome == ProgressLoadOutcome.FromUnfinishedWrite)
                        Debug.LogWarning($"GameSessionDriver: the saved progress could not be read ({s.LastProblem ?? "missing"}); " +
                                         (s.LastOutcome == ProgressLoadOutcome.FromBackup ? "the save before it is used."
                                             : s.LastOutcome == ProgressLoadOutcome.FromUnfinishedWrite ? "the save that was being written is used."
                                             : "starting fresh. The unreadable save is kept aside."), this);
                    ThemeSet set = Themes;
                    if (set != null && set.Problems.Count > 0)
                        Debug.LogWarning("GameSessionDriver: the themes file has problems:\n" + string.Join("\n", set.Problems), this);
                    DifficultyTiers difficulties = Tiers;
                    if (difficulties != null && difficulties.Problems.Count > 0)
                        Debug.LogWarning("GameSessionDriver: the difficulties file has problems:\n" + string.Join("\n", difficulties.Problems), this);
                    catalog = LevelCatalog.For(Levels, progress, set, difficulties);
                    catalog.UnlockAll = unlockAllLevels;
                    if (catalog.Layout != null && catalog.Layout.Problems.Count > 0)
                        Debug.LogWarning("GameSessionDriver: the themes and the levels do not match:\n" + string.Join("\n", catalog.Layout.Problems), this);
                }
                return catalog;
            }
        }

        /// <summary>The library's themes (read once), or those given to <see cref="UseThemes"/>; null for one list of levels.</summary>
        public ThemeSet Themes
        {
            get
            {
                if (!themesRead)
                {
                    themesRead = true;
                    if (themes == null && library != null) themes = library.LoadThemes();
                }
                return themes;
            }
        }

        /// <summary>The library's difficulties (read once), or those given to <see cref="UseTiers"/>; null: one difficulty a level.</summary>
        public DifficultyTiers Tiers
        {
            get
            {
                if (!tiersRead)
                {
                    tiersRead = true;
                    if (tiers == null && library != null) tiers = library.LoadDifficulties();
                }
                return tiers;
            }
        }

        /// <summary>Plays each level in its four difficulties as given (tests, tools); null: one difficulty a level.</summary>
        public void UseTiers(DifficultyTiers set)
        {
            tiers = set;
            tiersRead = true;
            catalog = null;
        }

        /// <summary>The difficulty being played (0 Easy … 3 Extreme), or -1 for a level without difficulties.</summary>
        public int Tier => playing >= 0 && Catalog != null ? Catalog.TierOf(playing) : -1;

        /// <summary>Plays the levels theme by theme with these themes (tests, tools); null: one list.</summary>
        public void UseThemes(ThemeSet set)
        {
            themes = set;
            themesRead = true;
            catalog = null;
        }

        /// <summary>The theme of the level being played (index into Catalog.Layout; a boss's own theme, Task 50), or -1.</summary>
        public int ThemeIndex => Catalog?.Layout == null ? -1
            : playing >= 0 ? Catalog.ThemeOf(playing)
            : boss != null ? Catalog.Layout.IndexOfTheme(boss.Definition.ThemeId) : -1;

        /// <summary>The theme of the level being played, or null.</summary>
        public ThemeDefinition CurrentTheme => ThemeIndex >= 0 ? Catalog.Layout.Theme(ThemeIndex) : null;

        /// <summary>While true nothing moves (a menu over the game); the trucks are still drawn.</summary>
        public bool Paused { get; set; }

        /// <summary>
        /// Opens a theme on its level to play (its first open level not completed, else its first), on the start screen.
        /// False, and nothing changes, for a theme that does not exist, is locked or has no levels.
        /// </summary>
        public bool OpenTheme(int theme, bool showStart = true)
        {
            int index = Catalog != null ? Catalog.ResumeIndexIn(theme) : -1;
            return index >= 0 && LoadLevel(index, showStart);
        }

        public bool OpenTheme(string themeId, bool showStart = true)
        {
            int t = Catalog?.Layout != null ? Catalog.Layout.IndexOfTheme(themeId) : -1;
            if (t < 0) Debug.LogWarning($"GameSessionDriver: there is no theme \"{themeId}\".", this);
            return t >= 0 && OpenTheme(t, showStart);
        }

        /// <summary>
        /// Plays a level the player may play (an open one), on the start screen. False, and nothing changes, for an
        /// index or id that does not exist or a locked level.
        /// </summary>
        public bool OpenLevel(int index, bool showStart = true)
        {
            if (Catalog == null || index < 0 || index >= Catalog.Count || !Catalog.IsUnlocked(index)) return false;
            return LoadLevel(index, showStart);
        }

        public bool OpenLevel(string levelId, bool showStart = true)
        {
            int index = Catalog != null ? Catalog.IndexOf(levelId) : -1;
            if (index < 0) Debug.LogWarning($"GameSessionDriver: there is no level \"{levelId}\".", this);
            return index >= 0 && OpenLevel(index, showStart);
        }

        /// <summary>
        /// Keeps the progress in this file from now on (tests: a temporary file, closed and reopened by building the
        /// scene again). Call before the first level loads.
        /// </summary>
        public void UseProgressFile(string path)
        {
            UseProgressStorage(new FileProgressStorage(path));
        }

        /// <summary>
        /// Keeps the progress in this storage from now on (tests: a storage that fails to write, Task 41). Call before
        /// the first level loads.
        /// </summary>
        public void UseProgressStorage(IProgressStorage storage)
        {
            saveProgress = true;
            store = new ProgressStore(storage ?? throw new ArgumentNullException(nameof(storage)));
            catalog = null;
            LastSaveOk = true;
            LastSaveProblem = null;
        }

        /// <summary>The level the game opens on: where the player is (with progress saved), else the Inspector's index.</summary>
        public int ResumeIndex => saveProgress && Catalog != null ? Catalog.ResumeIndex : levelIndex;

        /// <summary>Whether the top bar can go to another level that way (an open one; going round the list).</summary>
        public bool CanBrowse(int step) => playing >= 0 && Catalog != null && Catalog.Browse(playing, step) != playing;
        /// <summary>The library index of the level being played, or -1 for a level given to <see cref="Play"/> directly.</summary>
        public int PlayingIndex => playing;
        /// <summary>The top bar's title: "2/10 · Mushroom", or the level's name for a level from outside the library.</summary>
        public string LevelTitle
        {
            get
            {
                if (level == null) return "";
                if (boss != null) return $"{boss.StageIndex + 1}/{boss.StageCount} · {boss.Definition.Name}";
                if (dailyRun != null) return DailyTexts.Title(dailyRun.Day);
                if (endless != null) return EndlessTexts.StageTitle(endless);
                if (playing < 0) return level.Name;
                int theme = ThemeIndex;
                if (theme >= 0) return $"{Catalog.Layout.PositionOf(playing) + 1}/{Catalog.Layout.LevelsOf(theme).Count} · {level.Name}";
                return $"{playing + 1}/{LevelCount} · {level.Name}";
            }
        }

        /// <summary>The won panel's button: the last level (of its theme, with themes): "All themes" or "Back to level 1".</summary>
        public bool IsLastLevel => playing >= 0 && (ThemeIndex >= 0 ? Catalog.NextAfter(playing) < 0 : GameFlow.IsLast(playing, LevelCount));

        public bool ShowStartScreen
        {
            get => showStartScreen;
            set => showStartScreen = value;
        }

        public GameSession Session => loop?.Session;
        public SessionLoop Loop => loop;
        public LevelDefinition Level => level;
        public int LevelIndex => levelIndex;
        public GridPresenter Grid => grid;
        public TruckFleetView Trucks => trucks;

        public bool AutoPlay
        {
            get => autoPlay;
            set
            {
                autoPlay = value;
                if (loop != null) loop.AutoPlay = value;
            }
        }

        public bool PlayOnStart
        {
            get => playOnStart;
            set => playOnStart = value;
        }

        public int Speed => loop?.Session.Speed ?? speed;

        public void Configure(GridPresenter presenter, TruckFleetView fleet, LevelLibrary levels)
        {
            grid = presenter;
            trucks = fleet;
            library = levels;
        }

        LevelDefinition editorTest;
        BossLevelDefinition editorBoss;

        void Awake()
        {
            // A level sent from the level editor (Task 21) is taken here, before any Start, so the theme menu knows in
            // its Start that it stays closed; it is played in Start.
            if (!Application.isPlaying || !Application.isEditor) return;
            if (EditorTestLevel.TryTake(out editorTest) || EditorTestLevel.TryTakeBoss(out editorBoss)) IsTestLevel = true;
        }

        void Start()
        {
            if (playOnStart && editorTest != null)
            {
                Play(editorTest, showStartScreen);
                editorTest = null;
                return;
            }
            if (playOnStart && editorBoss != null)
            {
                PlayBoss(editorBoss, showStartScreen);
                editorBoss = null;
                return;
            }
            if (playOnStart && Levels != null) LoadLevel(ResumeIndex, showStartScreen);
        }

        /// <summary>True when the game opened on a level sent from the level editor (Task 21).</summary>
        public bool IsTestLevel { get; private set; }

        /// <summary>Plays these levels instead of the library's (tests, tools).</summary>
        public void UseLevels(LevelRepository repository)
        {
            levels = repository;
            catalog = null;
            cubeCounts = null;
            DropDaily();
        }

        /// <summary>
        /// Starts level <paramref name="index"/> of the library (wrapping round, B-37) from the beginning, on the start
        /// screen if <paramref name="showStart"/>.
        /// </summary>
        public bool LoadLevel(int index, bool showStart = false)
        {
            LevelRepository repo = Levels;
            if (repo == null || repo.Count == 0) return false;
            levelIndex = ((index % repo.Count) + repo.Count) % repo.Count;
            retries = 0;
            boss = null;
            dailyRun = null;
            LeaveStage();
            // A rule the player has not won with yet is introduced on the start screen (Task 60), however the level was reached.
            Begin(repo.GetAt(levelIndex), levelIndex, showStart || NewMechanicOf(repo.GetAt(levelIndex)) != null);
            if (Catalog != null && Catalog.Select(levelIndex)) Save();
            return true;
        }

        /// <summary>The top bar's previous / next: the nearest open level that way, going round. False if there is none.</summary>
        public bool BrowseLevel(int step)
        {
            if (boss != null || dailyRun != null || endless != null) return false; // a boss (Task 50), a daily puzzle (Task 51) and an endless stage (Task 55) have no neighbours in the list
            if (playing < 0 || Catalog == null) return step < 0 ? PreviousLevel() : NextLevel();
            int target = Catalog.Browse(playing, step);
            return target != playing && LoadLevel(target);
        }

        void Save()
        {
            if (store == null || !saveProgress || catalog == null) return;
            LastSaveOk = store.Save(catalog.Progress);
            LastSaveProblem = LastSaveOk ? null : store.LastProblem;
            if (!LastSaveOk) Debug.LogWarning("GameSessionDriver: " + store.LastProblem, this);
        }

        /// <summary>
        /// Whether the last save of the progress worked (true while nothing failed, or progress is not saved). A failed
        /// save keeps every change in memory together (coins and what they bought, docs/ECONOMY.md §5): the next save,
        /// or <see cref="RetrySave"/>, writes them all (Task 41, docs/GARAGE.md).
        /// </summary>
        public bool LastSaveOk { get; private set; } = true;
        /// <summary>Why the last save failed, or null.</summary>
        public string LastSaveProblem { get; private set; }

        /// <summary>Saves again after a failed save (the garage, when it closes or on the next change); true when nothing is left unsaved.</summary>
        public bool RetrySave()
        {
            if (LastSaveOk) return true;
            Save();
            return LastSaveOk;
        }

        /// <summary>The next level of the library (after the last, the first); a level from outside it is played again.</summary>
        public bool NextLevel()
        {
            if (endless != null) return NextStage();
            if (playing < 0) return Restart();
            if (ThemeIndex >= 0)
            {
                // The level's next difficulty, else the next level of the theme; after its last, the level to play next
                // (often in the theme it opened).
                int next = Catalog.NextAfter(playing);
                return LoadLevel(next >= 0 ? next : Catalog.ResumeIndex);
            }
            return LoadLevel(GameFlow.NextIndex(playing, LevelCount));
        }

        public bool PreviousLevel()
        {
            if (endless != null) return false;
            if (playing < 0) return Restart();
            int theme = ThemeIndex;
            if (theme >= 0)
            {
                int before = Catalog.Layout.PreviousInTheme(playing);
                var list = Catalog.Layout.LevelsOf(theme);
                return LoadLevel(before >= 0 ? before : list[list.Count - 1]);
            }
            return LoadLevel(GameFlow.PreviousIndex(playing, LevelCount));
        }

        /// <summary>The start screen's Play: the level starts moving.</summary>
        public void StartPlaying() => flow.Play();

        /// <summary>Starts this level from the beginning, straight into play.</summary>
        public bool Play(LevelDefinition definition) => Play(definition, false);

        /// <summary>Starts this level from the beginning, on the start screen if <paramref name="showStart"/>.</summary>
        public bool Play(LevelDefinition definition, bool showStart)
        {
            if (definition == null) throw new ArgumentNullException(nameof(definition));
            retries = 0;
            boss = null;
            dailyRun = null;
            LeaveStage();
            Begin(definition, -1, showStart);
            return true;
        }

        // ---- Bosses (Task 50, docs/BOSS.md) ----

        /// <summary>The boss being played, or null (every normal level).</summary>
        public BossRun Boss => boss;
        public bool IsBoss => boss != null;

        /// <summary>Between two stages of a boss: every tap, booster, restart and +1 Slot does nothing.</summary>
        public bool IsStageChanging => boss != null && boss.IsChanging;

        /// <summary>A stage of the boss is cleared and another follows. Nothing is recorded or paid.</summary>
        public event Action<BossRun> StageCleared;
        /// <summary>The stage change is over: the next stage can be played.</summary>
        public event Action<BossRun> StageStarted;
        /// <summary>
        /// Every stage is cleared, once a run: recorded and saved with its reward under the boss's id, or, for a boss tried
        /// from the Editor (<see cref="IsTestLevel"/>) or without levels, not recorded.
        /// </summary>
        public event Action<BossRun, LevelResult> BossFinished;

        /// <summary>
        /// Plays a boss from its first stage, on the start screen if <paramref name="showStart"/>. False, and nothing
        /// changes, when its id or a stage's is one of the game's levels' (its progress would be that level's). Throws for a
        /// boss that is not valid.
        /// </summary>
        public bool PlayBoss(BossLevelDefinition definition, bool showStart = false)
        {
            var run = new BossRun(definition);
            if (Catalog != null)
            {
                bool taken = Catalog.IndexOf(run.BossId) >= 0;
                foreach (BossStageDefinition s in run.Definition.Stages) taken |= Catalog.IndexOf(s.Level.LevelId) >= 0;
                if (taken)
                {
                    Debug.LogWarning($"GameSessionDriver: the boss \"{run.BossId}\" or one of its stages has the id of a level.", this);
                    return false;
                }
            }
            retries = 0;
            dailyRun = null;
            LeaveStage();
            boss = run;
            Begin(boss.StageLevel, -1, showStart);
            return true;
        }

        /// <summary>The whole boss again from its first stage (the completion panel's Play again). False without a boss.</summary>
        public bool RestartBoss()
        {
            if (boss == null) return false;
            boss.Reset();
            retries = 0;
            Begin(boss.StageLevel, -1, false);
            return true;
        }

        /// <summary>The stage change, a frame on: the next stage's board at the swap, play at its end.</summary>
        void StepStageChange(float seconds)
        {
            switch (boss.Advance(seconds))
            {
                case StageChangeStep.Swap:
                    Begin(boss.StageLevel, -1, false);
                    break;
                case StageChangeStep.Done:
                    flow.EndStageChange();
                    reported = flow.Screen;
                    StageStarted?.Invoke(boss);
                    break;
            }
        }

        void FinishBoss()
        {
            LevelResult result = PreviewResult();
            PlayerProgress progress = IsTestLevel ? null : Progress;
            if (!boss.Finish(result, progress, progress != null ? Economy : null, out LevelReward reward)) return;
            LastReward = reward;
            flow.Finish(result);
            if (progress != null) Save(); // the win and its coins in one snapshot
            BossFinished?.Invoke(boss, result);
            if (LastReward.Paid) RewardPaid?.Invoke(LastReward);
        }

        // ---- The Daily Puzzle (Task 51, docs/DAILY.md) ----

        /// <summary>The daily puzzle being played, or null. It keeps the day it was opened on past midnight.</summary>
        public DailyRun DailyRun => dailyRun;
        public bool IsDaily => dailyRun != null;

        /// <summary>
        /// A daily puzzle was won: recorded in the daily ledger and saved with its coins, or, without levels or in a level
        /// editor test (<see cref="IsTestLevel"/>), not recorded.
        /// </summary>
        public event Action<DailyRun, LevelResult> DailyFinished;

        /// <summary>Today's puzzle and the time to the next; null without levels or the pool (then there is no daily puzzle).</summary>
        public DailyService Daily
        {
            get
            {
                if (daily != null) return daily;
                Func<string, LevelDefinition> find = PoolLevels();
                return find != null ? daily = new DailyService(dailyPool, find, utcNow) : null;
            }
        }

        /// <summary>Copies of the levels, for the workers that make puzzles from the daily pool's pictures; null without levels or the pool.</summary>
        Func<string, LevelDefinition> PoolLevels()
        {
            if (!dailyPoolRead)
            {
                dailyPoolRead = true;
                dailyPool = library != null ? library.LoadDailyPool() : null;
            }
            LevelRepository repo = Levels; // read here, on the main thread; the worker only copies levels from it
            if (dailyPool == null || repo == null || repo.Count == 0) return null;
            return id => repo.TryGet(id, out LevelDefinition found) ? found : null;
        }

        /// <summary>Uses these pictures and this clock (tests, tools); null: none, and the device's clock.</summary>
        public void UseDaily(DailyPool pool, Func<DateTime> clock = null)
        {
            DropDaily();
            dailyPool = pool;
            dailyPoolRead = true;
            utcNow = clock;
        }

        // ---- The daily gift (Task 52, docs/DAILY_GIFT.md) ----

        /// <summary>Today's UTC day by the clock (<see cref="UseDaily"/>'s, else the device's).</summary>
        public DailyDay Today => DailyDay.Of(Now);

        /// <summary>Now, in UTC, by the same clock.</summary>
        public DateTime Now => utcNow != null ? utcNow() : DateTime.UtcNow;

        /// <summary>The daily gifts over the economy's wallet, or null without levels. Off (no gifts) while the economy is off.</summary>
        public DailyGiftService Gift
        {
            get
            {
                EconomyService e = Economy;
                return e != null ? new DailyGiftService(e) : null;
            }
        }

        /// <summary>A daily gift was collected, and saved with its coins (<see cref="LastSaveOk"/>).</summary>
        public event Action<GiftClaim> GiftCollected;

        /// <summary>
        /// Collects today's gift: the coins and the day change together and are saved once. Refused (a second tap, the
        /// clock turned back), nothing changes and nothing is written. Null without levels.
        /// </summary>
        public GiftClaim CollectGift()
        {
            GiftClaim claim = Gift?.Claim(Today);
            if (claim == null || !claim.Ok) return claim;
            Save();
            GiftCollected?.Invoke(claim);
            return claim;
        }

        // ---- Achievements (Task 53, docs/ACHIEVEMENTS.md) ----

        AchievementCatalog achievementCatalog;
        bool achievementsRead;
        AchievementService achievementService;
        int[] cubeCounts;

        /// <summary>Achievements a level just won unlocked, saved with the win. Not raised for those an older save had earned already.</summary>
        public event Action<IReadOnlyList<AchievementUnlock>> AchievementsUnlocked;

        /// <summary>
        /// The achievements over the progress loaded, or null without levels or the achievements file. When first used, and
        /// when the economy is turned on, what the levels won before have earned is unlocked, and coins owed are given.
        /// </summary>
        public AchievementService Achievements
        {
            get
            {
                if (!achievementsRead)
                {
                    achievementsRead = true;
                    achievementCatalog = library != null ? library.LoadAchievements() : null;
                }
                if (achievementCatalog == null) return null;
                EconomyService e = Economy;
                if (e == null) return null;
                if (achievementService == null || achievementService.Economy != e)
                {
                    achievementService = new AchievementService(achievementCatalog, e.Progress, e);
                    if (achievementService.Update(AchievementFacts).Changed) Save();
                }
                return achievementService;
            }
        }

        /// <summary>The counts the achievements are measured on now (none without levels).</summary>
        public AchievementFacts AchievementFacts => Catalog != null ? AchievementFacts.From(Catalog, CubesOf) : default;

        /// <summary>Uses these achievements (tests, tools); null: none.</summary>
        public void UseAchievements(AchievementCatalog achievements)
        {
            achievementCatalog = achievements;
            achievementsRead = true;
            achievementService = null;
        }

        // Counted once a level: the repository hands out copies.
        int CubesOf(int index)
        {
            LevelRepository repo = Levels;
            if (cubeCounts == null || cubeCounts.Length != repo.Count) cubeCounts = new int[repo.Count];
            if (cubeCounts[index] == 0) cubeCounts[index] = repo.GetAt(index).CubeCount;
            return cubeCounts[index];
        }

        // ---- Weekly tasks (Task 54, docs/WEEKLY.md) ----

        WeeklyConfig weeklyConfig;
        bool weeklyRead;
        WeeklyChallengeService weeklyService;

        /// <summary>
        /// The weekly tasks, with the week of the clock opened (and saved when it is a new one), or null without levels or
        /// the weekly file.
        /// </summary>
        public WeeklyChallengeService Weekly
        {
            get
            {
                WeeklyChallengeService w = OpenWeek(out bool rolled);
                if (rolled) Save();
                return w;
            }
        }

        WeeklyChallengeService OpenWeek(out bool rolled)
        {
            rolled = false;
            if (!weeklyRead)
            {
                weeklyRead = true;
                weeklyConfig = library != null ? library.LoadWeekly() : null;
            }
            if (weeklyConfig == null) return null;
            EconomyService e = Economy;
            if (e == null) return null;
            if (weeklyService == null || weeklyService.Economy != e) weeklyService = new WeeklyChallengeService(weeklyConfig, e.Progress, e);
            rolled = weeklyService.Roll(IsoWeek.Of(Now), () => WeeklyAccess.From(Catalog));
            return weeklyService;
        }

        /// <summary>Uses these weekly tasks (tests, tools); null: none. The clock is <see cref="UseDaily"/>'s.</summary>
        public void UseWeekly(WeeklyConfig config)
        {
            weeklyConfig = config;
            weeklyRead = true;
            weeklyService = null;
        }

        /// <summary>
        /// Collects a finished weekly task's coins, or with null those kept from earlier weeks: saved once with the wallet.
        /// Refused (a second tap), nothing changes and nothing is written.
        /// </summary>
        public WeeklyClaim CollectWeekly(string taskId)
        {
            WeeklyChallengeService w = Weekly;
            if (w == null) return new WeeklyClaim(WeeklyRefusal.Off, 0);
            WeeklyClaim claim = taskId != null ? w.Claim(taskId) : w.ClaimOwed();
            if (claim.Ok) Save();
            return claim;
        }

        void DropDaily()
        {
            daily?.Dispose();
            daily = null;
            DropEndless(); // it is made from the same pictures
        }

        // ---- Endless (Task 55, docs/ENDLESS.md) ----

        EndlessConfig endlessConfig;
        DifficultyBands bands;
        bool endlessRead;
        Func<int> endlessSeed;
        EndlessService endlessService;
        EndlessStage endless;
        bool stageTouched;

        /// <summary>The endless stage being played (or just cleared), or null.</summary>
        public EndlessStage EndlessStage => endless;
        public bool IsEndless => endless != null;

        /// <summary>A stage was cleared: saved with the run, the best and its coins, once.</summary>
        public event Action<EndlessStage, LevelResult> EndlessStageFinished;

        /// <summary>The Endless mode over the progress, or null without levels, the daily pool or the endless file.</summary>
        public EndlessService Endless
        {
            get
            {
                if (!endlessRead)
                {
                    endlessRead = true;
                    endlessConfig = library != null ? library.LoadEndless() : null;
                    bands = library != null ? library.LoadDifficultyBands() : null;
                }
                if (endlessConfig == null) return null;
                EconomyService e = Economy;
                if (e == null) return null;
                if (endlessService != null && endlessService.Economy == e) return endlessService;
                Func<string, LevelDefinition> find = PoolLevels();
                if (find == null) return null;
                DropEndless();
                DifficultyTiers difficulties = Tiers; // read here, on the main thread, as the levels
                return endlessService = new EndlessService(endlessConfig, dailyPool, find, e.Progress, e, endlessSeed, null, bands,
                    difficulties != null ? difficulties.TiersOf : (Func<string, IReadOnlyList<string>>)null);
            }
        }

        /// <summary>Uses these numbers and seeds (tests, tools); null: no Endless mode. The pictures are <see cref="UseDaily"/>'s.</summary>
        /// <param name="difficulties">The difficulties to choose from (Task 56), or null.</param>
        public void UseEndless(EndlessConfig config, Func<int> newSeed = null, DifficultyBands difficulties = null)
        {
            bands = difficulties;
            DropEndless();
            endlessConfig = config;
            endlessRead = true;
            endlessSeed = newSeed;
        }

        void DropEndless()
        {
            endlessService?.Dispose();
            endlessService = null;
        }

        /// <summary>
        /// Chooses the difficulty of the next endless run (Task 56; null: it rises) and saves. The run and the level being
        /// played stay as they are. False when nothing changed.
        /// </summary>
        public bool SelectEndlessDifficulty(string difficulty)
        {
            EndlessService service = Endless;
            if (service == null || !service.Select(difficulty)) return false;
            Save();
            return true;
        }

        /// <summary>A new run (saved), its first stage begun to be made. False while a run is being played, or without the mode.</summary>
        public bool StartEndless()
        {
            EndlessService service = Endless;
            if (service == null || !service.Start()) return false;
            Save();
            service.Prepare();
            return true;
        }

        /// <summary>
        /// Plays the run's stage once it is made (<see cref="EndlessService.Ready"/>), from the beginning. False, and
        /// nothing changes, for any other stage. The one after it begins to be made.
        /// </summary>
        public bool PlayEndless(EndlessStage stage, bool showStart = false)
        {
            EndlessService service = Endless;
            if (service == null || stage == null || stage != service.Ready) return false;
            LeaveStage();
            if (!service.IsCurrent(stage)) return false; // giving it up was the last retry: the run is over
            retries = 0;
            boss = null;
            dailyRun = null;
            endless = stage;
            if (service.Begin(stage)) Save(); // before it is played: the same level when the game is opened again
            Begin(stage.Level, -1, showStart);
            service.PrepareNext();
            return true;
        }

        /// <summary>After a stage is cleared, the next one. False while it is not made yet (it begins to be): ask again.</summary>
        public bool NextStage()
        {
            EndlessService service = Endless;
            if (service == null || endless == null || service.Run == null || service.IsCurrent(endless)) return false;
            if (service.Ready != null) return PlayEndless(service.Ready);
            service.Prepare();
            return false;
        }

        /// <summary>Ends the run (its result is kept) and saves. Its stage is no longer played. False without a run.</summary>
        public bool EndEndless()
        {
            EndlessService service = Endless;
            if (service == null || !service.End()) return false;
            Save();
            if (endless == null) return true;
            endless = null;
            Begin(level, -1, true);
            return true;
        }

        /// <summary>The endless stage has had a crate sent and is not cleared: giving it up costs a retry.</summary>
        public bool StageCostsRetry => endless != null && stageTouched && Endless != null && Endless.IsCurrent(endless);

        /// <summary>The level can be started again: always, but for an endless stage cleared, or begun with no retry left.</summary>
        public bool CanRestart => endless == null || (Endless != null && Endless.IsCurrent(endless) && (!stageTouched || Endless.Run.Retries > 0));

        /// <summary>The endless stage is given up as it stands: a retry is spent, or, with none left, the run ends. Saved.</summary>
        void GiveUpStage()
        {
            if (!StageCostsRetry) return;
            stageTouched = false;
            if (!Endless.UseRetry(endless)) Endless.End();
            Save();
        }

        /// <summary>Another level takes the place of the endless stage.</summary>
        void LeaveStage()
        {
            GiveUpStage();
            endless = null;
        }

        void FinishEndless()
        {
            LevelResult result = PreviewResult();
            if (Endless == null || !Endless.Clear(endless, result, out LevelReward reward)) return;
            LastReward = reward;
            flow.Finish(result);
            Save(); // the run, the best and the coins in one snapshot
            Endless.Prepare();
            EndlessStageFinished?.Invoke(endless, result);
            if (LastReward.Paid) RewardPaid?.Invoke(LastReward);
        }

        /// <summary>
        /// Plays today's puzzle, on the start screen if <paramref name="showStart"/>. False while it is not made yet: it
        /// begins to be made in the background, ask again (<see cref="DailyService.IsPreparing"/>).
        /// </summary>
        public bool OpenDaily(bool showStart = false)
        {
            DailyService service = Daily;
            if (service == null) return false;
            DailyPuzzle puzzle = service.Ready;
            if (puzzle != null) return PlayDaily(puzzle, showStart);
            service.Prepare();
            return false;
        }

        /// <summary>
        /// Plays this daily puzzle from the beginning. False, and nothing changes, when its id is one of the game's levels'
        /// (its progress would be that level's).
        /// </summary>
        public bool PlayDaily(DailyPuzzle puzzle, bool showStart = false)
        {
            var run = new DailyRun(puzzle);
            if (Catalog != null && Catalog.IndexOf(puzzle.Level.LevelId) >= 0)
            {
                Debug.LogWarning($"GameSessionDriver: the daily puzzle \"{puzzle.Level.LevelId}\" has the id of a level.", this);
                return false;
            }
            retries = 0;
            boss = null;
            LeaveStage();
            dailyRun = run;
            Begin(puzzle.Level, -1, showStart);
            return true;
        }

        void FinishDaily()
        {
            LevelResult result = PreviewResult();
            PlayerProgress progress = IsTestLevel ? null : Progress;
            if (!dailyRun.Finish(result, progress, progress != null ? Economy : null, out LevelReward reward)) return;
            LastReward = reward;
            flow.Finish(result);
            if (progress != null) Save(); // the win and its coins in one snapshot
            DailyFinished?.Invoke(dailyRun, result);
            if (LastReward.Paid) RewardPaid?.Invoke(LastReward);
        }

        /// <summary>
        /// The mechanic this level introduces (its JSON name), or null: the player has not won a level with it yet (Task 60,
        /// <see cref="MechanicIntros"/>). Only for the game's own levels.
        /// </summary>
        public string NewMechanic { get; private set; }

        string NewMechanicOf(LevelDefinition definition) => MechanicIntros.NewIn(definition, Levels, Catalog?.Progress);

        void Begin(LevelDefinition definition, int index, bool showStart)
        {
            NewMechanic = index >= 0 ? NewMechanicOf(definition) : null;
            if (loop != null) loop.Session.SpeedChanged -= OnSpeedChanged;
            undo.Clear();
            help.Clear();
            stageTouched = false;
            LastReward = LevelReward.Nothing;
            UndoPolicy.NewLevel();
            WildPolicy.NewLevel();
            ShufflePolicy.NewLevel();
            level = definition;
            // The challenge's tactic budget (Task 49) starts full on every start, restart and leave; an undo never
            // gives any back (it lives here, outside the session the undo restores). Null for every normal level.
            if (challenge != null) challenge.Spent -= OnChallengeSpent;
            challenge = ChallengeBudget.For(level);
            if (challenge != null) challenge.Spent += OnChallengeSpent;
            var session = GameSession.For(level);
            // The Shuffle's numbers (Task 35): the same level gives the same orders on every device and every start.
            session.Seed = TrayShuffle.SeedFor(level.LevelId);
            session.SetSpeed(Mathf.Clamp(speed, 1, 3));
            session.SpeedChanged += OnSpeedChanged;
            loop = new SessionLoop(session) { AutoPlay = autoPlay };
            playing = index;
            flow.MoreStages = boss != null && !boss.IsLastStage;
            if (IsStageChanging) flow.BeginNextStage(); // the next stage's board, still behind the change
            else flow.Begin(showStart);
            reported = flow.Screen;
            // The trucks first: cubes they are loading go back to the grid before it shows the new picture.
            if (trucks != null) trucks.Bind(session, grid);
            if (grid != null)
            {
                grid.Show(level.Picture, level.Rules?.UnderColors(level.Picture.Cells.Length));
                grid.Bind(session.Game.Board);
            }
            LevelStarted?.Invoke(this);
        }

        /// <summary>
        /// The same level again, from the beginning (the top bar's restart, the stuck panel's Retry). In a boss (Task 50)
        /// the stage being played: the stages cleared before it stay cleared. Not during a stage change; a boss already
        /// won starts over at its first stage. An endless stage begun (Task 55) costs a retry: false with none left.
        /// </summary>
        public bool Restart()
        {
            if (level == null || IsStageChanging) return false;
            if (boss != null && boss.IsFinished) return RestartBoss();
            if (!CanRestart) return false;
            GiveUpStage();
            retries++;
            Begin(level, playing, false);
            return true;
        }

        public bool Retry() => Restart();

        // ---- Stars (Task 36, docs/STARS.md) ----

        /// <summary>The help used in this play so far: what its stars will be measured on.</summary>
        public LevelRunTally Help => help;

        /// <summary>Times the level was started again (Retry / Restart) since it was opened. Information only.</summary>
        public int Retries => retries;

        /// <summary>The star rules (the defaults unless set: 3 with no help, 2 with up to one).</summary>
        public StarRules StarRules { get; set; } = StarRules.Default;

        /// <summary>The level just won, or null (also for the tutorial and levels outside the catalog, which record nothing).</summary>
        public LevelResult LastResult => flow.Result;

        /// <summary>The hint booster pointed at a crate (HintController keeps its own policy): one help.</summary>
        public void NoteHintUsed()
        {
            if (loop != null) help.Record(BoosterKind.Hint);
        }

        /// <summary>The result of this play as it stands (won or not), never recorded; null with no level.</summary>
        public LevelResult PreviewResult()
        {
            if (loop == null || level == null) return null;
            GameSession s = loop.Session;
            // +1 Slot added by the auto player goes past the driver; a session undone to before it still counts the tally's.
            int slots = Math.Max(help.SlotAdds, s.SlotBoostUsed ? 1 : 0);
            if (boss != null) return boss.ResultWith(StageHelp(), s.Game.Status == GameStatus.Won, retries, s.Speed, s.RealTime, StarRules);
            return new LevelResult(level.LevelId, s.Game.Status == GameStatus.Won, help.Hints, help.Undos, help.WildTrucks, help.Shuffles, slots,
                retries, s.Speed, s.RealTime, StarRules);
        }

        /// <summary>The help of the boss's stage being played, with a +1 Slot the auto player added past the driver (as above).</summary>
        LevelRunTally StageHelp()
        {
            var stage = new LevelRunTally();
            stage.Add(help);
            if (stage.SlotAdds == 0 && loop.Session.SlotBoostUsed) stage.RecordSlotAdd();
            return stage;
        }

        /// <summary>
        /// Leaving the level for the menus (Task 30, docs/NAVIGATION.md): the same level back on its start screen, so
        /// nothing moves under the menus and the play left behind is not kept. The progress does not change (a level is
        /// saved when it is won). A boss goes back to its first stage: the stages cleared are not kept (Task 50). An
        /// endless stage begun costs a retry, or, with none left, ends the run (Task 55). False with no level.
        /// </summary>
        public bool Leave()
        {
            if (level == null) return false;
            if (boss != null)
            {
                boss.Reset();
                retries = 0;
                Begin(boss.StageLevel, -1, true);
                return true;
            }
            GiveUpStage();
            if (endless != null && (Endless == null || !Endless.IsCurrent(endless))) endless = null; // cleared, or the run is over
            Begin(level, playing, true);
            return true;
        }

        /// <summary>1x → 2x → 3x → 1x; returns the new speed.</summary>
        public int CycleSpeed()
        {
            if (loop == null)
            {
                speed = speed % 3 + 1;
                SpeedChanged?.Invoke(speed);
                return speed;
            }
            return loop.Session.CycleSpeed();
        }

        public void SetSpeed(int value)
        {
            speed = Mathf.Clamp(value, 1, 3);
            loop?.Session.SetSpeed(speed);
        }

        /// <summary>
        /// A tap on a tray column (main.ts tapColumn): its front crate goes to the first free slot through
        /// GameSession.Tap → GameEngine.Tap. Returns the slot, or -1 (empty column, game over, or every slot full; the
        /// last is reported by GameSession.TapRefused).
        /// </summary>
        public int Tap(int column)
        {
            if (loop == null || IsStageChanging) return -1;
            if (TapFilter != null && !TapFilter(column))
            {
                TapFiltered?.Invoke(column);
                return -1;
            }
            // Through the undo (Task 33): the session is frozen just before a tap that goes through.
            int slot = undo.Tap(loop.Session, column, loop.Clock.Remainder);
            if (slot >= 0) stageTouched = true;
            return slot;
        }

        /// <summary>
        /// How undo may be used (Task 33, docs/UNDO.md): free and unlimited by default; a limit per level can be set. A use
        /// is recorded only when a move was undone. Not saved; a new level starts the count again.
        /// </summary>
        public BoosterPolicy UndoPolicy
        {
            get => undoPolicy ?? (undoPolicy = BoosterPolicy.Free());
            set => undoPolicy = value ?? BoosterPolicy.Free();
        }

        /// <summary>
        /// Why the last move cannot be undone now (None: it can): nothing tapped yet, undone already, +1 Slot since, the
        /// level won, not playing (the start screen, a menu, paused), the tutorial, or no undo left this level.
        /// </summary>
        public UndoBlock UndoBlocker
        {
            get
            {
                if (loop == null) return UndoBlock.NotPlaying;
                if (TapFilter != null) return UndoBlock.Locked;
                if (ChallengeBlockerFor(EconomyProducts.Undo) == ChallengeBlock.NotAllowed) return UndoBlock.NotInChallenge;
                UndoBlock b = undo.BlockerFor(loop.Session);
                if (b == UndoBlock.Won) return b;
                if (Paused || flow.Screen == FlowScreen.Start || IsStageChanging) return UndoBlock.NotPlaying;
                if (b != UndoBlock.None) return b;
                if (!UndoPolicy.CanUse(BoosterKind.Undo)) return UndoBlock.NoneLeft;
                if (ChallengeBlockerFor(EconomyProducts.Undo) == ChallengeBlock.NoBudget) return UndoBlock.NoBudget;
                return CanAfford(EconomyProducts.Undo) ? UndoBlock.None : UndoBlock.NoCoins;
            }
        }

        public bool CanUndo => UndoBlocker == UndoBlock.None;

        /// <summary>
        /// Undoes the last move (Task 33, docs/UNDO.md): the game goes back to just before the last crate tap, with its
        /// trucks, cooldowns, crates in flight, speed and clocks, as a new session; the views are rebuilt from it and the
        /// session left behind is dropped with its listeners (nothing it would still have done happens). A stuck panel
        /// closes. One use is recorded. False, and nothing changes, when <see cref="UndoBlocker"/> says no.
        /// </summary>
        public bool Undo()
        {
            if (!CanUndo) return false;
            CoinPurchase purchase = BeginPurchase(EconomyProducts.Undo);
            if (purchase != null && !purchase.Ok) return false;
            try
            {
                double remainder = undo.Checkpoint.ClockRemainder;
                GameSession restored = undo.Undo(loop.Session);
                if (restored == null) return false;
                UndoPolicy.Spend(BoosterKind.Undo);
                help.Record(BoosterKind.Undo);
                Adopt(restored, remainder);
                Pay(purchase);
                challenge?.Spend(EconomyProducts.Undo);
                Undone?.Invoke(this);
                return true;
            }
            finally
            {
                // Not done (or it threw): nothing is paid.
                purchase?.Cancel();
            }
        }

        /// <summary>
        /// The Wild Truck booster is on (Task 34, docs/WILD_TRUCK.md): a mode, off by default, so classic play and the 44
        /// classic levels stay exactly as cube-hunt. Turned on in the Inspector or by code; nothing about it is saved.
        /// </summary>
        public bool WildTruckEnabled
        {
            get => wildTruck;
            set => wildTruck = value;
        }

        /// <summary>
        /// How Wild Trucks may be used (Task 34): free and unlimited by default; a limit per level can be set. A use is
        /// recorded only for a truck actually sent. Not saved; a new level starts the count again.
        /// </summary>
        public BoosterPolicy WildPolicy
        {
            get => wildPolicy ?? (wildPolicy = BoosterPolicy.Free());
            set => wildPolicy = value ?? BoosterPolicy.Free();
        }

        /// <summary>
        /// Why no Wild Truck can be sent now, whatever the cube (None: one can be picked): the mode off, not playing (the
        /// start screen, a menu, paused), the tutorial, the level won or stuck, or none left this level.
        /// </summary>
        public WildBlock WildBlocker
        {
            get
            {
                if (!WildTruckAvailable) return challenge != null ? WildBlock.NotInChallenge : WildBlock.Disabled;
                if (loop == null) return WildBlock.NotPlaying;
                if (TapFilter != null) return WildBlock.Locked;
                GameStatus status = loop.Session.Game.Status;
                if (status == GameStatus.Won) return WildBlock.Won;
                if (Paused || flow.Screen == FlowScreen.Start || IsStageChanging) return WildBlock.NotPlaying;
                if (status == GameStatus.Stuck) return WildBlock.Stuck;
                if (!WildPolicy.CanUse(BoosterKind.WildTruck)) return WildBlock.NoneLeft;
                if (ChallengeBlockerFor(EconomyProducts.WildTruck) == ChallengeBlock.NoBudget) return WildBlock.NoBudget;
                return CanAfford(EconomyProducts.WildTruck) ? WildBlock.None : WildBlock.NoCoins;
            }
        }

        /// <summary>Why no Wild Truck can go for the cube in <paramref name="cell"/> now (None: it can).</summary>
        public WildBlock WildBlockerFor(int cell)
        {
            WildBlock b = WildBlocker;
            return b != WildBlock.None ? b : loop.Session.WildBlockerFor(cell);
        }

        /// <summary>A Wild Truck was sent (Task 34): the truck.</summary>
        public event Action<TruckMotion> WildTruckSent;

        /// <summary>
        /// Sends a Wild Truck for the cube in <paramref name="cell"/> (Task 34, docs/WILD_TRUCK.md): GameSession.SendWildTruck,
        /// then one use is recorded. Null, and nothing changes (no use), when <see cref="WildBlockerFor"/> says no.
        /// </summary>
        public TruckMotion SendWildTruck(int cell)
        {
            if (WildBlockerFor(cell) != WildBlock.None) return null;
            CoinPurchase purchase = BeginPurchase(EconomyProducts.WildTruck);
            if (purchase != null && !purchase.Ok) return null;
            try
            {
                TruckMotion truck = loop.Session.SendWildTruck(cell);
                if (truck == null) return null;
                WildPolicy.Spend(BoosterKind.WildTruck);
                help.Record(BoosterKind.WildTruck);
                Pay(purchase);
                challenge?.Spend(EconomyProducts.WildTruck);
                WildTruckSent?.Invoke(truck);
                return truck;
            }
            finally
            {
                purchase?.Cancel();
            }
        }

        /// <summary>
        /// The Shuffle booster is on (Task 35, docs/SHUFFLE.md): a mode, off by default, so classic play and the classic
        /// levels stay exactly as cube-hunt. Turned on in the Inspector or by code; nothing about it is saved.
        /// </summary>
        public bool ShuffleEnabled
        {
            get => shuffle;
            set => shuffle = value;
        }

        /// <summary>
        /// How Shuffles may be used (Task 35): free and unlimited by default; a limit per level can be set. A use is
        /// recorded only for a shuffle that changed the tray. Not saved; a new level starts the count again.
        /// </summary>
        public BoosterPolicy ShufflePolicy
        {
            get => shufflePolicy ?? (shufflePolicy = BoosterPolicy.Free());
            set => shufflePolicy = value ?? BoosterPolicy.Free();
        }

        /// <summary>
        /// Why the tray cannot be shuffled now as far as the scene goes (None: the game decides): the mode off, not playing
        /// (the start screen, a menu, paused), the tutorial, the level won or stuck, or none left this level.
        /// </summary>
        public ShuffleBlock ShuffleBlocker
        {
            get
            {
                if (!ShuffleAvailable) return challenge != null ? ShuffleBlock.NotInChallenge : ShuffleBlock.Disabled;
                if (loop == null) return ShuffleBlock.NotPlaying;
                if (TapFilter != null) return ShuffleBlock.Locked;
                GameStatus status = loop.Session.Game.Status;
                if (status == GameStatus.Won) return ShuffleBlock.Won;
                if (Paused || flow.Screen == FlowScreen.Start || IsStageChanging) return ShuffleBlock.NotPlaying;
                if (status == GameStatus.Stuck) return ShuffleBlock.Stuck;
                if (!ShufflePolicy.CanUse(BoosterKind.Shuffle)) return ShuffleBlock.NoneLeft;
                if (ChallengeBlockerFor(EconomyProducts.Shuffle) == ChallengeBlock.NoBudget) return ShuffleBlock.NoBudget;
                return CanAfford(EconomyProducts.Shuffle) ? ShuffleBlock.None : ShuffleBlock.NoCoins;
            }
        }

        /// <summary>
        /// What a Shuffle would do now (Task 35): the plan, or why there is none. A preview: nothing changes, no random
        /// number is drawn and no use is recorded.
        /// </summary>
        public ShufflePlan PreviewShuffle()
        {
            ShuffleBlock b = ShuffleBlocker;
            return b != ShuffleBlock.None ? ShufflePlan.Refused(b) : loop.Session.PlanShuffle();
        }

        /// <summary>The tray was shuffled (Task 35): the plan applied.</summary>
        public event Action<ShufflePlan> TrayShuffled;

        /// <summary>
        /// Shuffles the tray (Task 35, docs/SHUFFLE.md): GameSession.Shuffle, then one use is recorded. The plan says what
        /// happened; when it is not <see cref="ShufflePlan.Ok"/> nothing changed and no use was recorded.
        /// </summary>
        public ShufflePlan Shuffle()
        {
            ShuffleBlock b = ShuffleBlocker;
            if (b != ShuffleBlock.None) return ShufflePlan.Refused(b);
            CoinPurchase purchase = BeginPurchase(EconomyProducts.Shuffle);
            if (purchase != null && !purchase.Ok) return ShufflePlan.Refused(ShuffleBlock.NoCoins);
            try
            {
                ShufflePlan plan = loop.Session.Shuffle();
                // No new order (none better, the game moved on): nothing is paid.
                if (!plan.Ok) return plan;
                ShufflePolicy.Spend(BoosterKind.Shuffle);
                help.Record(BoosterKind.Shuffle);
                Pay(purchase);
                challenge?.Spend(EconomyProducts.Shuffle);
                TrayShuffled?.Invoke(plan);
                return plan;
            }
            finally
            {
                purchase?.Cancel();
            }
        }

        /// <summary>Plays <paramref name="session"/> (a restored one) instead of the current one, the level and screen kept.</summary>
        void Adopt(GameSession session, double clockRemainder)
        {
            loop.Session.SpeedChanged -= OnSpeedChanged;
            bool auto = loop.AutoPlay;
            loop = new SessionLoop(session) { AutoPlay = auto };
            loop.Clock.Remainder = clockRemainder;
            session.SpeedChanged += OnSpeedChanged;
            if (speed != session.Speed)
            {
                speed = session.Speed;
                SpeedChanged?.Invoke(speed);
            }
            // The pools are emptied and filled again from the session: the trucks it has, where they are, and the board.
            if (trucks != null) trucks.Bind(session, grid);
            if (grid != null) grid.Show(level.Picture, level.Rules?.UnderColors(level.Picture.Cells.Length));
            if (trucks != null) trucks.Adopt();
            if (grid != null) grid.Settle(session.Game.Board); // stack tops collected already (Task 46), no truck loading them
            if (grid != null) grid.Bind(session.Game.Board);
            // A stuck panel closes now (the game before the move was being played).
            flow.Update(session, 0);
            reported = flow.Screen;
        }

        /// <summary>
        /// An input filter over <see cref="Tap"/> (the tutorial's, Task 31): a column it says no to is not tapped, and
        /// <see cref="TapFiltered"/> says so. Null: every tap goes to the game.
        /// </summary>
        public Func<int, bool> TapFilter { get; set; }

        /// <summary>A tap <see cref="TapFilter"/> refused (the column).</summary>
        public event Action<int> TapFiltered;

        /// <summary>The player's progress (loaded from the save on first use), or null without levels.</summary>
        public PlayerProgress Progress => Catalog?.Progress;

        /// <summary>
        /// The tutorial was finished or skipped at this version (Task 31, docs/TUTORIAL.md): kept in the save at once. It
        /// completes no level and gives nothing. False if the save had it already (nothing is written) or there is none.
        /// </summary>
        public bool CompleteTutorial(int version)
        {
            PlayerProgress progress = Progress;
            if (progress == null || !progress.MarkTutorialDone(version)) return false;
            Save();
            return true;
        }

        /// <summary>
        /// The +1 Slot booster: GameEngine.AddSlot through the session, once per level, up to six slots, not after a win.
        /// It un-sticks a stuck game; the stuck panel closes on the next frame. Free in classic play; with the economy on
        /// (Task 37) it costs coins, paid once the slot is added: without enough coins nothing happens and
        /// <see cref="PurchaseRefused"/> says so.
        /// </summary>
        public bool AddSlot()
        {
            if (loop == null || IsStageChanging || !loop.Session.CanAddSlot) return false;
            ChallengeBlock tactic = ChallengeBlockerFor(EconomyProducts.AddSlot);
            if (tactic != ChallengeBlock.None)
            {
                ChallengeRefused?.Invoke(EconomyProducts.AddSlot, tactic);
                return false;
            }
            CoinPurchase purchase = BeginPurchase(EconomyProducts.AddSlot);
            if (purchase != null && !purchase.Ok)
            {
                PurchaseRefused?.Invoke(EconomyProducts.AddSlot);
                return false;
            }
            try
            {
                if (!loop.Session.AddSlot()) return false;
                help.RecordSlotAdd();
                Pay(purchase);
                challenge?.Spend(EconomyProducts.AddSlot);
                return true;
            }
            finally
            {
                purchase?.Cancel();
            }
        }

        /// <summary>
        /// +1 Slot is still there this level (the game's rule, and in a challenge its tactic allowed and affordable, Task
        /// 49; the coins are <see cref="CanAffordAddSlot"/>).
        /// </summary>
        public bool CanAddSlot => loop != null && !IsStageChanging && loop.Session.CanAddSlot && ChallengeBlockerFor(EconomyProducts.AddSlot) == ChallengeBlock.None;

        /// <summary>The coins for +1 Slot are there (always, with the economy off).</summary>
        public bool CanAffordAddSlot => CanAfford(EconomyProducts.AddSlot);

        // ---- The coin economy (Task 37, docs/ECONOMY.md) ----

        /// <summary>
        /// The economy is on: prices and rewards. Off by default (classic play, the 44 classic levels and every booster as
        /// before: free, the wallet untouched). Turned on in the Inspector or by code.
        /// </summary>
        public bool EconomyEnabled
        {
            get => economy;
            set
            {
                if (economy == value) return;
                economy = value;
                economyService = null;
            }
        }

        /// <summary>The prices and rewards: <see cref="UseEconomyConfig"/>'s, else economy.json's, else the draft defaults.</summary>
        public EconomyConfig EconomyConfig
        {
            get
            {
                if (economyValues != null) return economyValues;
                if (economyConfig != null)
                {
                    economyValues = EconomyConfig.Read(economyConfig.text, out var problems);
                    if (economyValues == null)
                        Debug.LogWarning("GameSessionDriver: the economy config has problems; the defaults are used:\n" + string.Join("\n", problems), this);
                }
                return economyValues ?? (economyValues = EconomyConfig.Default);
            }
        }

        /// <summary>Uses these prices and rewards (tests, tuning); null: back to economy.json or the defaults.</summary>
        public void UseEconomyConfig(EconomyConfig config)
        {
            economyValues = config;
            economyService = null;
        }

        /// <summary>The economy file (the game scene sets economy.json).</summary>
        public TextAsset EconomyConfigAsset
        {
            get => economyConfig;
            set
            {
                economyConfig = value;
                economyValues = null;
                economyService = null;
            }
        }

        /// <summary>
        /// The economy over the player's wallet (made on first use for the progress loaded), or null without levels. On,
        /// it opens once (the starting coins; nothing won before pays afterwards) and pays any star owed, saved at once.
        /// </summary>
        public EconomyService Economy
        {
            get
            {
                PlayerProgress progress = Progress;
                if (progress == null) return null;
                if (economyService == null || economyService.Progress != progress)
                {
                    economyService = new EconomyService(progress, EconomyConfig, economy);
                    if (economy)
                    {
                        bool opened = economyService.Open();
                        int owed = economyService.Reconcile();
                        if (opened || owed > 0) Save();
                    }
                }
                return economyService;
            }
        }

        /// <summary>The coins, or 0 (no levels).</summary>
        public int Coins => Economy?.Balance ?? 0;

        /// <summary>What a product costs now: 0 with the economy off.</summary>
        public int PriceOf(string productId)
        {
            EconomyService e = Economy;
            return e != null ? e.PriceOf(productId) : 0;
        }

        /// <summary>The coins for the product are there (always with the economy off or without levels).</summary>
        public bool CanAfford(string productId)
        {
            EconomyService e = Economy;
            return e == null || !e.Enabled || e.CanAfford(productId);
        }

        /// <summary>The coins the last win paid (Nothing: none, or the economy off).</summary>
        public LevelReward LastReward { get; private set; } = LevelReward.Nothing;

        /// <summary>
        /// Pays for a hint that pointed at a crate (HintController, Task 32): true when paid (or free). False: not enough
        /// coins, nothing paid and <see cref="PurchaseRefused"/> raised; the hint is not shown.
        /// </summary>
        public bool PayForHint()
        {
            ChallengeBlock tactic = ChallengeBlockerFor(EconomyProducts.Hint);
            if (tactic != ChallengeBlock.None)
            {
                ChallengeRefused?.Invoke(EconomyProducts.Hint, tactic);
                return false;
            }
            CoinPurchase purchase = BeginPurchase(EconomyProducts.Hint);
            if (purchase != null && !purchase.Ok)
            {
                PurchaseRefused?.Invoke(EconomyProducts.Hint);
                return false;
            }
            Pay(purchase);
            challenge?.Spend(EconomyProducts.Hint);
            return true;
        }

        /// <summary>Why a product cannot be bought: "Undo costs 5 coins; you have 3."</summary>
        public string NoCoinsText(string productId)
        {
            EconomyService e = Economy;
            return EconomyTexts.NotEnoughLine(productId, e != null ? e.PriceOf(productId) : 0, e != null ? e.Available : 0);
        }

        /// <summary>A purchase begun before an action (null with the economy off or without levels: free).</summary>
        CoinPurchase BeginPurchase(string productId)
        {
            EconomyService e = Economy;
            return e != null && e.Enabled ? e.Begin(productId) : null;
        }

        /// <summary>The action happened: the purchase is paid and the wallet saved with the progress.</summary>
        void Pay(CoinPurchase purchase)
        {
            if (purchase == null || !purchase.Commit()) return;
            if (purchase.Transaction != null) Save();
        }

        // ---- Challenge levels (Task 49, docs/CHALLENGE.md) ----

        /// <summary>
        /// The tactic budget of the level being played when it is a challenge, else null (every normal level: nothing
        /// below changes them). Crate taps are always free; the tactics the level allows cost tactic points, charged only
        /// once the tactic worked. A new one, full, on every start and restart.
        /// </summary>
        public ChallengeBudget Challenge => challenge;

        public bool IsChallenge => challenge != null;

        /// <summary>A tactic was paid for from the challenge's budget (after it worked).</summary>
        public event Action<ChallengeSpend> ChallengeSpent;

        /// <summary>A tactic was refused by the challenge (not allowed, or not enough tactic points): nothing happened.</summary>
        public event Action<string, ChallengeBlock> ChallengeRefused;

        /// <summary>Why the challenge says no to the tactic now (None: no challenge, or it can be paid for).</summary>
        public ChallengeBlock ChallengeBlockerFor(string action) => challenge?.BlockerFor(action) ?? ChallengeBlock.None;

        /// <summary>Why the challenge says no, for the player: "Undo costs 2 tactic points; 1 left."</summary>
        public string ChallengeBlockText(string action) =>
            challenge == null ? "" : ChallengeTexts.BlockLine(challenge, action, challenge.BlockerFor(action));

        /// <summary>The Wild Truck button is there: the mode on, or in a challenge the level allowing it (and only then).</summary>
        public bool WildTruckAvailable => challenge != null ? challenge.Allows(EconomyProducts.WildTruck) : wildTruck;

        /// <summary>The Shuffle button is there: the mode on, or in a challenge the level allowing it (and only then).</summary>
        public bool ShuffleAvailable => challenge != null ? challenge.Allows(EconomyProducts.Shuffle) : shuffle;

        void OnChallengeSpent(ChallengeSpend spend) => ChallengeSpent?.Invoke(spend);

        // ---- Truck skins (Task 38, docs/TRUCK_SKINS.md) ----

        /// <summary>The truck skins: <see cref="UseSkinCatalog"/>'s, else skins.json's, else the built-in catalog.</summary>
        public SkinCatalog SkinCatalog
        {
            get
            {
                if (skinValues != null) return skinValues;
                if (skinCatalog != null)
                {
                    skinValues = SkinCatalog.Read(skinCatalog.text, out var problems);
                    if (skinValues == null)
                        Debug.LogWarning("GameSessionDriver: the truck skin catalog has problems; the built-in one is used:\n" + string.Join("\n", problems), this);
                }
                return skinValues ?? (skinValues = SkinCatalog.Builtin);
            }
        }

        /// <summary>Uses this skin catalog (tests, tuning); null: back to skins.json or the built-in one.</summary>
        public void UseSkinCatalog(SkinCatalog catalog)
        {
            skinValues = catalog;
            garageService = null;
        }

        /// <summary>The skin catalog file (the game scene sets skins.json).</summary>
        public TextAsset SkinCatalogAsset
        {
            get => skinCatalog;
            set
            {
                skinCatalog = value;
                skinValues = null;
                garageService = null;
            }
        }

        /// <summary>
        /// The player's trucks (Task 38): the skins owned and chosen, unlocking and choosing, over the progress loaded and
        /// the economy (a skin for coins needs the economy on). Null without levels. The garage (Task 41) is built on it;
        /// use <see cref="TryUnlockSkin"/> and <see cref="TryEquipSkin"/> so each change is saved.
        /// </summary>
        public GarageService Garage
        {
            get
            {
                PlayerProgress progress = Progress;
                if (progress == null) return null;
                EconomyService e = Economy;
                if (garageService == null || garageService.Progress != progress || garageService.Economy != e || garageService.Catalog != SkinCatalog)
                    garageService = new GarageService(progress, SkinCatalog, e);
                return garageService;
            }
        }

        /// <summary>The skin the trucks are drawn with (the default without levels or with nothing chosen).</summary>
        public TruckSkinDefinition EquippedSkin => Garage?.Equipped ?? SkinCatalog.Default;

        /// <summary>
        /// Unlocks a skin (coins once, or a progress or achievement condition met) and saves the coins and the skin in one
        /// snapshot. Refused: nothing paid, nothing saved.
        /// </summary>
        public SkinUnlock TryUnlockSkin(string skinId)
        {
            GarageService g = Garage;
            if (g == null) return new SkinUnlock(skinId, null, SkinRefusal.UnknownSkin, null);
            SkinUnlock result = g.Unlock(skinId);
            if (result.Ok)
            {
                Save();
                SkinChanged?.Invoke(g);
            }
            return result;
        }

        /// <summary>Chooses an owned skin for the trucks and saves it; the trucks change at the next level (or at once when none is out).</summary>
        public SkinRefusal TryEquipSkin(string skinId)
        {
            GarageService g = Garage;
            if (g == null) return SkinRefusal.UnknownSkin;
            string before = g.State.SelectedSkinId;
            SkinRefusal r = g.Equip(skinId);
            if (r == SkinRefusal.None && !string.Equals(before, g.State.SelectedSkinId, StringComparison.Ordinal))
            {
                Save();
                SkinChanged?.Invoke(g);
            }
            return r;
        }

        void OnSpeedChanged(int value)
        {
            speed = value;
            SpeedChanged?.Invoke(value);
        }

        void Update()
        {
            if (Application.isPlaying) Frame(Time.deltaTime);
        }

        /// <summary>
        /// One device frame of <paramref name="seconds"/>: whole steps of the session (none on the start screen), the
        /// flow, then the trucks are drawn.
        /// </summary>
        public void Frame(float seconds)
        {
            if (loop == null) return;
            // The effects keep the game's clock (Task 40): still while paused, faster at 2x and 3x.
            if (trucks != null) trucks.SetClock(Paused, Speed);
            if (Paused)
            {
                if (trucks != null) trucks.Render((float)loop.Alpha);
                return;
            }
            if (flow.Screen == FlowScreen.StageCleared && IsStageChanging) StepStageChange(seconds);
            else if (flow.Screen != FlowScreen.Start)
            {
                loop.Frame(seconds);
                flow.Update(loop.Session, seconds);
            }
            if (trucks != null) trucks.Render((float)loop.Alpha);
            if (flow.Screen != reported)
            {
                reported = flow.Screen;
                GameSession s = loop.Session;
                // A boss (Task 50): a stage before the last only opens the way to the next; the last ends it, once.
                if (reported == FlowScreen.StageCleared && boss != null && boss.ClearStage(StageHelp(), s.RealTime)) StageCleared?.Invoke(boss);
                if (reported == FlowScreen.Won && boss != null) FinishBoss();
                if (reported == FlowScreen.Won && dailyRun != null && flow.Result == null) FinishDaily();
                if (reported == FlowScreen.Won && endless != null && flow.Result == null) FinishEndless();
                // Won: the level is completed with its result (stars, Task 36) and the next one opens, saved at once. The
                // tutorial and levels from outside the catalog (playing < 0) record nothing.
                if (reported == FlowScreen.Won && playing >= 0 && Catalog != null && flow.Result == null)
                {
                    LevelResult result = PreviewResult();
                    AchievementService achievements = Achievements; // opened before the win: what it unlocks is news
                    WeeklyChallengeService weekly = OpenWeek(out _); // the week the win falls in, chosen from what was open before it
                    Catalog.Complete(playing, result);
                    // The coins for its new stars (Task 37), from the progress just recorded: paid once, saved with the win.
                    EconomyService e = Economy;
                    LastReward = e != null ? e.Reward(result.LevelId, result.ResultId) : LevelReward.Nothing;
                    AchievementUpdate earned = achievements?.Update(AchievementFacts);
                    weekly?.Record(Catalog, result);
                    flow.Finish(result);
                    Save();
                    LevelFinished?.Invoke(result);
                    if (LastReward.Paid) RewardPaid?.Invoke(LastReward);
                    if (earned != null && earned.Unlocked.Count > 0) AchievementsUnlocked?.Invoke(earned.Unlocked);
                }
                if (reported == FlowScreen.Won || reported == FlowScreen.Stuck)
                    Debug.Log($"{level.Name}: {(reported == FlowScreen.Won ? "won" : "stuck")} after {s.RealTime:0.0} s at {s.Speed}x, " +
                              $"{level.CubeCount - s.Game.Board.Remaining} of {level.CubeCount} cubes collected.", this);
            }
        }

        void OnValidate()
        {
            speed = Mathf.Clamp(speed, 1, 3);
            if (loop != null && Application.isPlaying)
            {
                loop.AutoPlay = autoPlay;
                if (loop.Session.Speed != speed) loop.Session.SetSpeed(speed);
            }
        }

        void OnDestroy()
        {
            DropDaily();
            if (loop != null) loop.Session.SpeedChanged -= OnSpeedChanged;
            if (trucks != null) trucks.Bind(null, null);
        }
    }
}
