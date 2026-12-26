using CubeHaul.Gameplay.Daily;
using CubeHaul.Gameplay.Endless;
using CubeHaul.Gameplay.Flow;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Presentation.Session;
using CubeHaul.UI.Boss;
using CubeHaul.UI.Hud;
using CubeHaul.UI.Menu;
using UnityEngine;
using UnityEngine.UI;

namespace CubeHaul.UI
{
    /// <summary>
    /// The screens over the game (Task 17, docs/GAME_FLOW.md; main.ts drawOverlay and panel): a dim layer that takes
    /// every touch so nothing underneath can be played, and a card.
    /// <list type="bullet">
    /// <item><b>Start:</b> the level's title, Play.</item>
    /// <item><b>Won</b> ("Picture complete!"): the stars of the play and why, and the level's best (Task 36,
    /// docs/STARS.md); Next level; after a theme's last level, All themes (the theme menu, Task 20), or Back to level 1
    /// without themes. A level from outside the catalog (the tutorial, a test level) records nothing and shows no stars.</item>
    /// <item><b>Stuck</b> ("Out of moves"): +1 Slot while the booster is left (free), Retry (in a boss: this stage).</item>
    /// <item><b>StageCleared</b> (a boss between two stages, Task 50): the dim layer only, under BossView's curtain.</item>
    /// </list>
    /// Which one shows is <see cref="GameSessionDriver.Screen"/>: the won and stuck panels open only once every truck
    /// is home (GameFlow). Listeners are added at run time; the composer saves only the objects and references.
    /// </summary>
    public sealed class GameFlowView : MonoBehaviour
    {
        [SerializeField] GameSessionDriver driver;
        [SerializeField] GameObject blocker;
        [SerializeField] GameObject startPanel, wonPanel, stuckPanel;
        [SerializeField] Text startTitle;
        [SerializeField] Button playButton, nextButton, addSlotButton, retryButton;
        [SerializeField] Text nextLabel;
        [SerializeField, Tooltip("The stuck panel's Undo (Task 33): shown only when the last move can be undone.")]
        Button undoButton;
        [SerializeField, Tooltip("The theme menu (Task 20): the won panel's button opens it after a theme's last level.")]
        ThemeMenuView menu;
        [SerializeField, Tooltip("The won panel's stars (Task 36).")]
        StarRow wonStars;
        [SerializeField, Tooltip("The won panel's text: why these stars, and the best (Task 36).")]
        Text wonBody;

        [SerializeField, Tooltip("The boss's own panels (Task 50); without them a boss ends on the won panel.")]
        BossView bossView;

        public BossView BossView
        {
            get => bossView;
            set => bossView = value;
        }

        /// <summary>The won panel's text when there are no stars to show (a level from outside the catalog).</summary>
        public const string PlainWonBody = "Every cube was hauled away.";

        public StarRow WonStars => wonStars;
        public Text WonBody => wonBody;

        /// <summary>The won panel's stars and text (Task 36).</summary>
        public void ConfigureStars(StarRow stars, Text body)
        {
            wonStars = stars;
            wonBody = body;
            Refresh();
        }

        public ThemeMenuView Menu
        {
            get => menu;
            set => menu = value;
        }

        public GameObject Blocker => blocker;
        public GameObject StartPanel => startPanel;
        public GameObject WonPanel => wonPanel;
        public GameObject StuckPanel => stuckPanel;
        public Button PlayButton => playButton;
        public Button NextButton => nextButton;
        public Button AddSlotButton => addSlotButton;
        public Button RetryButton => retryButton;
        public Button UndoButton => undoButton;

        /// <summary>The stuck panel's Undo button (Task 33). Its press is handled by the UndoController; this lays it out.</summary>
        public void ConfigureUndo(Button undo)
        {
            undoButton = undo;
            Refresh();
        }
        public Text NextLabel => nextLabel;
        public Text StartTitle => startTitle;

        public void Configure(GameSessionDriver gameDriver, GameObject dim, GameObject start, GameObject won, GameObject stuck,
            Text startTitleText, Button play, Button next, Text nextText, Button addSlot, Button retry)
        {
            bool live = isActiveAndEnabled;
            if (live) OnDisable();
            driver = gameDriver;
            blocker = dim;
            startPanel = start;
            startBody = null;
            wonPanel = won;
            stuckPanel = stuck;
            startTitle = startTitleText;
            playButton = play;
            nextButton = next;
            nextLabel = nextText;
            addSlotButton = addSlot;
            retryButton = retry;
            if (live) OnEnable();
            Refresh();
        }

        void OnEnable()
        {
            if (playButton != null) playButton.onClick.AddListener(OnPlay);
            if (nextButton != null) nextButton.onClick.AddListener(OnNext);
            if (addSlotButton != null) addSlotButton.onClick.AddListener(OnAddSlot);
            if (retryButton != null) retryButton.onClick.AddListener(OnRetry);
            Refresh();
        }

        void OnDisable()
        {
            if (playButton != null) playButton.onClick.RemoveListener(OnPlay);
            if (nextButton != null) nextButton.onClick.RemoveListener(OnNext);
            if (addSlotButton != null) addSlotButton.onClick.RemoveListener(OnAddSlot);
            if (retryButton != null) retryButton.onClick.RemoveListener(OnRetry);
        }

        void LateUpdate() => Refresh();

        /// <summary>Shows the panel for the driver's screen now.</summary>
        public void Refresh()
        {
            FlowScreen screen = driver != null && driver.Session != null ? driver.Screen : FlowScreen.Playing;
            Show(startPanel, screen == FlowScreen.Start);
            Show(wonPanel, screen == FlowScreen.Won && !(driver.IsBoss && bossView != null)); // a boss has a panel of its own (Task 50)
            Show(stuckPanel, screen == FlowScreen.Stuck);
            Show(blocker, screen != FlowScreen.Playing);
            if (screen == FlowScreen.Start && startTitle != null) startTitle.text = driver.LevelTitle;
            if (screen == FlowScreen.Start) ShowIntro(driver.NewMechanic);
            bool stage = screen == FlowScreen.Won && driver.IsEndless;
            EndlessService endless = stage ? driver.Endless : null;
            // The next endless stage may still be being made (Task 55): the button waits for it.
            bool waits = endless != null && endless.IsPreparing;
            if (nextButton != null && nextButton.interactable == waits) nextButton.interactable = !waits;
            if (screen == FlowScreen.Won && nextLabel != null) nextLabel.text = stage ? (waits ? EndlessTexts.Preparing : endless != null && endless.HasFailed ? EndlessTexts.TryAgain : EndlessTexts.NextStage) : driver.IsDaily ? (DailyHome != null ? DailyTexts.Home : "Play again") : !driver.IsLastLevel ? "Next level" : ShowsThemes ? "All themes" : "Back to level 1";
            if (screen == FlowScreen.Won) ShowStars(driver.LastResult);
            if (screen == FlowScreen.Stuck) ShowRetryLabel();
            if (screen == FlowScreen.Stuck) LayOutStuckButtons(driver.CanAddSlot, undoButton != null && driver.CanUndo);
        }

        Text startBody;
        string plainStartBody;

        /// <summary>The start panel's text.</summary>
        public Text StartBody
        {
            get
            {
                if (startBody == null && startPanel != null)
                {
                    Transform body = startPanel.transform.Find("Body");
                    startBody = body != null ? body.GetComponent<Text>() : null;
                    if (startBody != null) plainStartBody = startBody.text;
                }
                return startBody;
            }
        }

        /// <summary>The start panel says what a rule new to the player does (Task 60), else its usual text.</summary>
        void ShowIntro(string mechanic)
        {
            if (StartBody == null) return;
            string text = MechanicIntros.TextOf(mechanic) ?? plainStartBody;
            if (startBody.text != text) startBody.text = text;
        }

        /// <summary>"Retry"; in an endless run how many are left, or "End run" (Task 55).</summary>
        void ShowRetryLabel()
        {
            Text label = retryButton != null ? retryButton.GetComponentInChildren<Text>(true) : null;
            if (label == null) return;
            EndlessRun run = driver.IsEndless ? driver.Endless?.Run : null;
            string text = run != null ? EndlessTexts.RetryLabel(run.Retries) : "Retry";
            if (label.text != text) label.text = text;
        }

        void ShowStars(LevelResult result)
        {
            if (wonStars != null)
            {
                Show(wonStars.gameObject, result != null);
                if (result != null && wonStars.Shown != result.Stars) wonStars.Show(result.Stars);
            }
            if (wonBody != null)
            {
                string text = driver.IsDaily ? DailyTexts.WonBody(driver.DailyRun, result) : driver.IsEndless && driver.Progress != null ? EndlessTexts.WonBody(driver.EndlessStage, result, driver.Progress.Endless) : result != null ? StarTexts.WonBody(result) : PlainWonBody;
                if (wonBody.text != text) wonBody.text = text;
            }
        }

        /// <summary>
        /// main.ts panel: two buttons 130 wide, 16 apart; one alone is 200 wide. With Undo (Task 33) three, 92 wide and
        /// 10 apart: Undo, +1 Slot, Retry.
        /// </summary>
        void LayOutStuckButtons(bool canSlot, bool canUndo)
        {
            if (addSlotButton == null || retryButton == null) return;
            Show(addSlotButton.gameObject, canSlot);
            if (undoButton != null) Show(undoButton.gameObject, canUndo);
            var slot = (RectTransform)addSlotButton.transform;
            var retry = (RectTransform)retryButton.transform;
            var shown = new System.Collections.Generic.List<RectTransform>(3);
            if (canUndo && undoButton != null) shown.Add((RectTransform)undoButton.transform);
            if (canSlot) shown.Add(slot);
            shown.Add(retry);
            float width = shown.Count == 1 ? 200 : shown.Count == 2 ? 130 : 92;
            float gap = shown.Count == 3 ? 10 : 16;
            float x = -(shown.Count * width + (shown.Count - 1) * gap) / 2 + width / 2;
            foreach (RectTransform b in shown)
            {
                Hud.UiSet.Box(b, new Vector2(x, b.anchoredPosition.y), new Vector2(width, b.sizeDelta.y));
                x += width + gap;
            }
        }

        static void Show(GameObject go, bool visible)
        {
            if (go != null && go.activeSelf != visible) go.SetActive(visible);
        }

        // Each button acts only on its own panel (Task 30, docs/NAVIGATION.md): a second tap of a double tap, coming
        // after the panel changed, does nothing, so one tap never skips a level or starts one twice.
        bool On(FlowScreen screen) => driver != null && driver.Session != null && driver.Screen == screen;

        void OnPlay()
        {
            if (On(FlowScreen.Start)) driver.StartPlaying();
            Refresh();
        }

        /// <summary>After a theme's last level the won panel leads to the theme menu.</summary>
        bool ShowsThemes => menu != null && driver != null && driver.ThemeIndex >= 0;

        /// <summary>Where the won panel of a daily puzzle (Task 51) and the end of an endless run (Task 55) lead, or null: the puzzle is played again.</summary>
        HomeView DailyHome => menu != null ? menu.Home : null;

        void OnNext()
        {
            if (!On(FlowScreen.Won) || (menu != null && menu.IsOpen)) return;
            if (driver.IsDaily && DailyHome != null)
            {
                driver.Leave();
                DailyHome.Show();
            }
            else if (driver.IsLastLevel && ShowsThemes) menu.ShowThemes();
            else driver.NextLevel();
            Refresh();
        }

        void OnAddSlot()
        {
            if (On(FlowScreen.Stuck)) driver.AddSlot();
        }

        void OnRetry()
        {
            if (On(FlowScreen.Stuck) && !driver.Retry() && driver.IsEndless && driver.EndEndless())
            {
                // No retry left: the run's result, on the Endless page (Task 55).
                HomeView home = DailyHome;
                if (home != null)
                {
                    home.Show();
                    home.OpenEndless();
                }
            }
            Refresh();
        }
    }
}
