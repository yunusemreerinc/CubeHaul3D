using CubeHaul.Gameplay.Boss;
using CubeHaul.Gameplay.Flow;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Gameplay.Visual;
using CubeHaul.Presentation.Fx;
using CubeHaul.Presentation.Session;
using CubeHaul.Presentation.Settings;
using CubeHaul.UI.Hud;
using CubeHaul.UI.Menu;
using UnityEngine;
using UnityEngine.UI;
using static CubeHaul.UI.Menu.MenuWidgets;

namespace CubeHaul.UI.Boss
{
    /// <summary>
    /// A boss on screen (Task 50, docs/BOSS.md): a gold "FINAL PUZZLE" badge and the stages' goals around the start panel; a
    /// gold pill with the stage while playing; the curtain between two stages, which takes every touch until the next stage
    /// can be played; and a completion panel of its own in place of the won panel (the stars of the whole boss, the coins
    /// paid, Play again and Done). On the Low quality level and with reduced motion the curtain does not move: it covers
    /// the board from the start of the change to its end, just as long. Shown only for a boss. Built at run time.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class BossView : MonoBehaviour
    {
        static readonly Color Gold = new Color32(0xd9, 0x8e, 0x04, 0xff);
        static readonly Color GoldCard = new Color32(0xff, 0xf3, 0xd2, 0xff);
        static readonly Color Ink = new Color32(0x4a, 0x36, 0x24, 0xff);
        static readonly Color Curtain = new Color32(0x2b, 0x22, 0x3f, 0xff);
        static readonly Color Done = new Color32(0x5c, 0xc4, 0x64, 0xff);
        static readonly Color Waiting = new Color32(0xc9, 0xbd, 0xa8, 0xff);
        static readonly Color Purple = new Color32(0x8f, 0x7c, 0xf0, 0xff);

        [SerializeField] GameSessionDriver driver;
        [SerializeField] VisualQualityApplier quality;
        [SerializeField] GameSettings settings;
        [SerializeField] NavigationController navigation;

        RectTransform root, pill, intro, curtain, changeCard, complete;
        CanvasGroup curtainGroup;
        Text pillText, changeTitle, changeBody, completeBody, rewardText;
        StarRow stars;
        Button againButton, doneButton;
        readonly RectTransform[] goalRows = new RectTransform[Levels.Boss.BossLevelDefinition.MaxStages];
        readonly Text[] goalTexts = new Text[Levels.Boss.BossLevelDefinition.MaxStages];
        readonly Image[] changePips = new Image[Levels.Boss.BossLevelDefinition.MaxStages];
        bool built, moving;
        BossRun shownRun;
        int shownKey = -1;
        LevelResult shownResult;

        /// <summary>The way out of the completion panel's Done (the boss's theme, else Home).</summary>
        public NavigationController Navigation
        {
            get => navigation;
            set => navigation = value;
        }

        public bool PillShowing => Showing(pill);
        public Text PillText => pillText;
        public bool IntroShowing => Showing(intro);
        public Text GoalText(int stage) => goalTexts[stage];
        public bool CurtainShowing => Showing(curtain);
        /// <summary>How opaque the curtain is now, 0 to 1.</summary>
        public float CurtainAlpha => CurtainShowing ? curtainGroup.alpha : 0;
        public bool CurtainTakesTouches => CurtainShowing && curtainGroup.blocksRaycasts;
        public Text ChangeTitle => changeTitle;
        public Text ChangeBody => changeBody;
        public bool CompleteShowing => Showing(complete);
        public Text CompleteBody => completeBody;
        public Text RewardText => rewardText;
        public StarRow Stars => stars;
        public Button AgainButton => againButton;
        public Button DoneButton => doneButton;

        /// <summary>The curtain moves: not on the Low quality level, not with reduced motion.</summary>
        public bool Animated => (quality == null || quality.Profile.Tier != QualityTier.Low) && (settings == null || !settings.Current.ReducedMotion);

        public void Configure(GameSessionDriver gameDriver, VisualQualityApplier visualQuality, GameSettings gameSettings)
        {
            driver = gameDriver;
            quality = visualQuality;
            settings = gameSettings;
        }

        // Built on the first frame (as ChallengeView): composed at run time, Awake runs before Configure.
        void Start() => EnsureBuilt();

        void EnsureBuilt()
        {
            if (built || !Application.isPlaying) return;
            root = (RectTransform)transform;
            Build();
        }

        void LateUpdate() => Refresh();

        /// <summary>Shows what the boss's run and the driver's screen are now.</summary>
        public void Refresh()
        {
            EnsureBuilt();
            if (!built) return;
            BossRun run = driver != null ? driver.Boss : null;
            FlowScreen screen = driver != null ? driver.Screen : FlowScreen.Playing;
            bool changing = run != null && run.IsChanging;
            Show(pill, run != null && (screen == FlowScreen.Playing || screen == FlowScreen.Stuck));
            Show(intro, run != null && screen == FlowScreen.Start);
            Show(curtain, changing);
            Show(complete, run != null && run.IsFinished && screen == FlowScreen.Won);
            if (run == null)
            {
                shownRun = null;
                return;
            }
            // The texts change only with the stage and the change's halves: nothing is built every frame.
            int key = run.StageIndex * 4 + (run.IsChanging ? 2 : 0) + (run.IsSwapped ? 1 : 0);
            if (run != shownRun || key != shownKey)
            {
                shownRun = run;
                shownKey = key;
                moving = Animated;
                ShowTexts(run);
            }
            if (changing)
            {
                float cover = (float)run.Cover(moving);
                if (curtainGroup.alpha != cover) curtainGroup.alpha = cover;
                float scale = moving ? 0.9f + 0.1f * cover : 1;
                changeCard.localScale = new Vector3(scale, scale, 1);
            }
            LevelResult result = driver.LastResult;
            if (run.IsFinished && result != shownResult)
            {
                shownResult = result;
                completeBody.text = BossTexts.CompleteBody(run, result);
                rewardText.text = BossTexts.RewardLine(driver.LastReward);
                stars.gameObject.SetActive(result != null);
                if (result != null) stars.Show(result.Stars);
            }
        }

        void ShowTexts(BossRun run)
        {
            pillText.text = BossTexts.PillLine(run);
            changeTitle.text = BossTexts.ChangeTitle(run);
            changeBody.text = BossTexts.ChangeBody(run);
            for (int k = 0; k < goalRows.Length; k++)
            {
                bool there = k < run.StageCount;
                Show(goalRows[k], there);
                changePips[k].gameObject.SetActive(there);
                if (!there) continue;
                goalTexts[k].text = BossTexts.GoalLine(run, k);
                changePips[k].color = k < run.StagesCleared ? Done : k == run.StageIndex ? Gold : Waiting;
                changePips[k].rectTransform.anchoredPosition = new Vector2((k - (run.StageCount - 1) / 2f) * 30, 26);
            }
            ((RectTransform)intro.Find("Goals")).sizeDelta = new Vector2(320, 16 + 26 * run.StageCount);
        }

        void OnAgain()
        {
            if (CompleteShowing) driver.RestartBoss();
            Refresh();
        }

        void OnDone()
        {
            if (!CompleteShowing) return;
            if (navigation != null) navigation.LeaveLevel();
            else driver.Leave();
            Refresh();
        }

        void Build()
        {
            built = true;
            RectTransform safe = Child("Safe", root);
            Stretch(safe);
            safe.gameObject.AddComponent<SafeAreaFitter>();
            // Under the top bar in the middle: the coins are at its left, a challenge's points at its right.
            pill = Child("Stage", safe);
            Place(pill, new Vector2(0.5f, 1), new Vector2(0, -80), new Vector2(144, 24));
            Stretch(Plain(pill, Gold, 12).rectTransform);
            pillText = Label(pill, "Text", "", 13, Color.white, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(138, 22));

            // Around the start panel (320 x 220, 60 above the middle): the badge over it, the goals under it.
            intro = Child("Intro", root);
            Stretch(intro);
            RectTransform badge = Child("Badge", intro);
            Place(badge, new Vector2(0.5f, 0.5f), new Vector2(0, 192), new Vector2(200, 34));
            Stretch(Plain(badge, Gold, 17).rectTransform);
            Label(badge, "Text", BossTexts.Badge, 18, Color.white, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(196, 30));
            RectTransform goals = Child("Goals", intro);
            Place(goals, new Vector2(0.5f, 0.5f), new Vector2(0, -60), new Vector2(320, 68));
            goals.pivot = new Vector2(0.5f, 1);
            Stretch(Plain(goals, GoldCard, 16).rectTransform);
            for (int k = 0; k < goalRows.Length; k++)
            {
                goalTexts[k] = Label(goals, "Goal " + (k + 1), "", 15, Ink, new Vector2(0.5f, 1), new Vector2(0, -21 - 26 * k), new Vector2(300, 24));
                goalRows[k] = goalTexts[k].rectTransform;
            }

            curtain = Child("Curtain", root);
            Stretch(curtain);
            var cloth = curtain.gameObject.AddComponent<Image>();
            cloth.color = Curtain;
            cloth.raycastTarget = true; // nothing under it can be touched until the change is over
            curtainGroup = curtain.gameObject.AddComponent<CanvasGroup>();
            changeCard = Child("Card", curtain);
            Place(changeCard, new Vector2(0.5f, 0.5f), new Vector2(0, 40), new Vector2(320, 170));
            Stretch(Plain(changeCard, GoldCard, 22).rectTransform);
            changeTitle = Label(changeCard, "Title", "", 28, Gold, new Vector2(0.5f, 1), new Vector2(0, -44), new Vector2(290, 38));
            changeBody = Label(changeCard, "Body", "", 16, Ink, new Vector2(0.5f, 1), new Vector2(0, -92), new Vector2(290, 44));
            for (int k = 0; k < changePips.Length; k++)
            {
                changePips[k] = Plain(changeCard, Waiting, 9);
                Place(changePips[k].rectTransform, new Vector2(0.5f, 0), new Vector2(0, 26), new Vector2(18, 18));
            }

            // The completion panel, where the won panel would be; the flow's dim layer is behind it.
            complete = Child("Complete", root);
            Place(complete, new Vector2(0.5f, 0.5f), new Vector2(0, 60), new Vector2(330, 340));
            Image frame = Plain(complete, Gold, 26);
            Stretch(frame.rectTransform);
            frame.raycastTarget = true;
            RectTransform inner = Child("Inner", complete);
            Stretch(inner);
            inner.offsetMin = new Vector2(5, 5);
            inner.offsetMax = new Vector2(-5, -5);
            Stretch(Plain(inner, GoldCard, 22).rectTransform);
            Label(complete, "Badge", BossTexts.Badge, 15, Gold, new Vector2(0.5f, 1), new Vector2(0, -30), new Vector2(290, 22));
            Label(complete, "Title", BossTexts.CompleteTitle, 30, Ink, new Vector2(0.5f, 1), new Vector2(0, -62), new Vector2(290, 40));
            stars = StarRow.Build(complete, "Stars", new Vector2(0.5f, 1), new Vector2(0, -110), 40, 8);
            completeBody = Label(complete, "Body", "", 15, Ink, new Vector2(0.5f, 1), new Vector2(0, -178), new Vector2(300, 80));
            rewardText = Label(complete, "Reward", "", 20, Gold, new Vector2(0.5f, 1), new Vector2(0, -238), new Vector2(290, 28));
            againButton = Pill(complete, "Play Again", "Play again", new Vector2(0.5f, 0), new Vector2(-76, 46), new Vector2(140, 54), Purple, 20);
            againButton.onClick.AddListener(OnAgain);
            doneButton = Pill(complete, "Done", "Done", new Vector2(0.5f, 0), new Vector2(76, 46), new Vector2(140, 54), Done, 20);
            doneButton.onClick.AddListener(OnDone);
            foreach (RectTransform r in new[] { pill, intro, curtain, complete }) r.gameObject.SetActive(false);
        }

        static Image Plain(RectTransform parent, Color color, float radius)
        {
            Image image = Rounded(parent, "Body", color, radius);
            image.raycastTarget = false;
            return image;
        }

        static bool Showing(RectTransform rt) => rt != null && rt.gameObject.activeInHierarchy;

        static void Show(RectTransform rt, bool visible)
        {
            if (rt.gameObject.activeSelf != visible) rt.gameObject.SetActive(visible);
        }
    }
}
