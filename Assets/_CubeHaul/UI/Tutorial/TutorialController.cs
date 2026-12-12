using System.Collections.Generic;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Settings;
using CubeHaul.Gameplay.Tutorial;
using CubeHaul.Presentation.Session;
using CubeHaul.Presentation.Settings;
using CubeHaul.UI.Hud;
using CubeHaul.UI.Menu;
using UnityEngine;
using UnityEngine.UI;
using static CubeHaul.UI.Menu.MenuWidgets;

namespace CubeHaul.UI.Tutorial
{
    /// <summary>
    /// The interactive tutorial (Task 31, docs/TUTORIAL.md) over the game: its own small level played by the classic
    /// rules (<see cref="TutorialScript"/>), a short text at the top, a ring around each crate the step asks for and an
    /// arrow over the first, and Skip. The driver's input filter (<see cref="GameSessionDriver.TapFilter"/>) lets only
    /// those crates through; a refused tap shows a short hint. A step moves on only on its event
    /// (<see cref="TutorialRun"/>). While it runs the bars' restart, previous, next, +1 Slot and the themes button are off.
    /// Finished or skipped, the version is saved (no level is completed and nothing is given) and normal play opens:
    /// the level to play next, on its start screen. Left another way (the back key, another level), it is not saved
    /// and the next start shows it again. It starts by itself for a new player (<see cref="TutorialPolicy"/>); Home's
    /// How to play replays it.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class TutorialController : MonoBehaviour
    {
        public const float HintSeconds = 2.5f;

        static readonly Color Card = new Color32(0xfb, 0xf4, 0xe8, 0xf2);
        static readonly Color Ink = new Color32(0x4a, 0x36, 0x24, 0xff);
        static readonly Color HintInk = new Color32(0xc0, 0x39, 0x2b, 0xff);
        static readonly Color Ring = new Color32(0xff, 0xd8, 0x3a, 0xff);
        static readonly Color Dim = new Color(0.08f, 0.1f, 0.16f, 0.55f);
        static readonly Color Green = new Color32(0x5c, 0xc4, 0x64, 0xff);
        static readonly Color Slate = new Color32(0x8a, 0x90, 0x9b, 0xff);

        [SerializeField] GameSessionDriver driver;
        [SerializeField] PlayAreaView playArea;
        [SerializeField] SessionControls controls;
        [SerializeField] HomeView home;
        [SerializeField] ThemeMenuView menu;
        [SerializeField] GameSettings settings;
        [SerializeField, Tooltip("Start the tutorial by itself for a new player (the game scene). Off: only Begin (tests, tools).")]
        bool autoStart;

        readonly TutorialScript script = TutorialScript.Default;
        readonly List<int> targets = new List<int>();
        readonly List<Image> rings = new List<Image>();

        RectTransform root, card, arrow, done;
        Text stepText, hintText, doneTitle, doneBody;
        Button skipButton, continueButton;
        GameSession session;
        float hintUntil = -1;
        bool reducedMotion, openWasInteractable, startPending;

        /// <summary>The run showing, or null.</summary>
        public TutorialRun Run { get; private set; }
        /// <summary>A run is showing (its steps, or the card after the last).</summary>
        public bool IsRunning => Run != null;
        /// <summary>The last run was saved as finished or skipped (this start of the game).</summary>
        public bool Completed { get; private set; }
        public TutorialScript Script => script;
        public Text StepText => stepText;
        public Text HintText => hintText;
        public Button SkipButton => skipButton;
        public Button ContinueButton => continueButton;
        public bool DoneShowing => done != null && done.gameObject.activeSelf;
        public RectTransform Arrow => arrow;
        /// <summary>The rings showing now, one per crate the step asks for.</summary>
        public int RingsShowing
        {
            get
            {
                int n = 0;
                foreach (Image r in rings) if (r.gameObject.activeSelf) n++;
                return n;
            }
        }
        public IReadOnlyList<int> Targets => targets;
        public bool HintShowing => hintText != null && hintText.gameObject.activeSelf;
        public Text DoneTitle => doneTitle;
        public Text DoneBody => doneBody;

        public bool AutoStart
        {
            get => autoStart;
            set => autoStart = value;
        }

        public void Configure(GameSessionDriver gameDriver, PlayAreaView area, SessionControls bars, HomeView homeView, ThemeMenuView themeMenu, GameSettings gameSettings)
        {
            bool live = isActiveAndEnabled;
            if (live) OnDisable();
            driver = gameDriver;
            playArea = area;
            controls = bars;
            home = homeView;
            menu = themeMenu;
            settings = gameSettings;
            if (live) OnEnable();
        }

        void Awake()
        {
            root = (RectTransform)transform;
            Build();
        }

        void OnEnable()
        {
            if (settings == null) return;
            settings.Changed += OnSettings;
            reducedMotion = settings.Current.ReducedMotion;
        }

        void OnDisable()
        {
            if (settings != null) settings.Changed -= OnSettings;
        }

        void Start() => startPending = autoStart;

        void Update()
        {
            // The first frame, after every Start (the driver's level, Home), whatever order they ran in: the tutorial
            // goes on top of what they opened. Before anything is drawn, so Home does not flash.
            if (!startPending) return;
            startPending = false;
            // Not over a level sent from the level editor (Task 21): that one plays at once.
            if (driver == null || driver.IsTestLevel || IsRunning) return;
            if (TutorialPolicy.ShouldStartOnLaunch(driver.Progress)) Begin();
        }

        void OnDestroy() => End(false);

        void OnSettings(PlayerSettings s) => reducedMotion = s.ReducedMotion;

        /// <summary>
        /// Starts the tutorial from its first step on a fresh board (the first start, Home's How to play, a replay). The
        /// menus close. False without a driver.
        /// </summary>
        public bool Begin()
        {
            if (driver == null) return false;
            End(false);
            if (home != null) home.Hide();
            if (menu != null && menu.Page != MenuPage.Closed) menu.Close();
            driver.Play(script.Level, false);
            session = driver.Session;
            Run = new TutorialRun(script, session);
            Run.Changed += OnChanged;
            driver.TapFilter = Run.CanTap;
            driver.TapFiltered += OnFiltered;
            driver.LevelStarted += OnLevelStarted;
            if (controls != null) controls.Locked = true;
            if (menu != null && menu.OpenButton != null)
            {
                openWasInteractable = menu.OpenButton.interactable;
                menu.OpenButton.interactable = false;
            }
            Completed = false;
            hintUntil = -1;
            card.gameObject.SetActive(true);
            done.gameObject.SetActive(false);
            Show();
            return true;
        }

        /// <summary>Skip: the tutorial is saved as seen and normal play opens. False when none is running.</summary>
        public bool Skip()
        {
            if (Run == null) return false;
            Run.Skip();
            End(true);
            GoToPlay();
            return true;
        }

        /// <summary>The last card's Continue: normal play opens. False when the card is not showing.</summary>
        public bool Continue()
        {
            if (!DoneShowing) return false;
            End(true);
            GoToPlay();
            return true;
        }

        void OnChanged(TutorialRun run)
        {
            if (run.IsFinished)
            {
                // Saved at once: closing the game on the last card does not show it again.
                Complete();
                driver.TapFilter = null;
                card.gameObject.SetActive(false);
                done.gameObject.SetActive(true);
                HideMarks();
                return;
            }
            hintUntil = -1;
            Show();
        }

        void OnFiltered(int col)
        {
            if (Run == null || Run.IsOver) return;
            hintUntil = Time.unscaledTime + HintSeconds;
            Show();
        }

        void OnLevelStarted(GameSessionDriver d)
        {
            // Another level (or the same one again) replaced the tutorial's board: the run ends, not saved.
            if (d.Session != session) End(false);
        }

        void Complete()
        {
            if (Completed) return;
            Completed = true;
            if (driver != null) driver.CompleteTutorial(script.Version);
        }

        /// <summary>Takes the tutorial off the game (saving it as seen if <paramref name="save"/>).</summary>
        void End(bool save)
        {
            if (Run == null) return;
            if (save) Complete();
            Run.Changed -= OnChanged;
            Run.Dispose();
            Run = null;
            session = null;
            if (driver != null)
            {
                driver.TapFilter = null;
                driver.TapFiltered -= OnFiltered;
                driver.LevelStarted -= OnLevelStarted;
            }
            if (controls != null) controls.Locked = false;
            if (menu != null && menu.OpenButton != null) menu.OpenButton.interactable = openWasInteractable;
            if (card != null) card.gameObject.SetActive(false);
            if (done != null) done.gameObject.SetActive(false);
            HideMarks();
        }

        /// <summary>Normal play: the level to play next, on its start screen; Home if there is none.</summary>
        void GoToPlay()
        {
            if (driver == null) return;
            int target = driver.Levels != null ? driver.ResumeIndex : -1;
            if (target >= 0 && driver.OpenLevel(target, true)) return;
            if (home != null) home.Show();
        }

        void Show()
        {
            if (Run == null || Run.Step == null) return;
            stepText.text = TutorialTexts.Get(Run.Step.TextKey);
            bool hint = hintUntil > Time.unscaledTime && Run.Step.WrongTapKey != null;
            if (hint) hintText.text = TutorialTexts.Get(Run.Step.WrongTapKey);
            if (hintText.gameObject.activeSelf != hint) hintText.gameObject.SetActive(hint);
            Run.Targets(targets);
        }

        void LateUpdate()
        {
            if (Run == null || Run.IsOver)
            {
                HideMarks();
                return;
            }
            // The targets change as the game goes (a crate's cubes come within reach, a slot frees up).
            Show();
            for (int i = 0; i < targets.Count; i++)
            {
                RectTransform target = playArea != null && playArea.TargetOf(targets[i]) != null ? (RectTransform)playArea.TargetOf(targets[i]).transform : null;
                Image ring = RingAt(i);
                bool on = target != null && target.gameObject.activeInHierarchy;
                if (ring.gameObject.activeSelf != on) ring.gameObject.SetActive(on);
                if (on) Cover(ring.rectTransform, target, 10);
            }
            for (int i = targets.Count; i < rings.Count; i++)
                if (rings[i].gameObject.activeSelf) rings[i].gameObject.SetActive(false);

            bool showArrow = targets.Count > 0 && rings.Count > 0 && rings[0].gameObject.activeSelf;
            if (arrow.gameObject.activeSelf != showArrow) arrow.gameObject.SetActive(showArrow);
            if (showArrow)
            {
                RectTransform first = rings[0].rectTransform;
                float bob = reducedMotion ? 0 : Mathf.Sin(Time.unscaledTime * 5f) * 6f;
                arrow.position = first.position;
                arrow.anchoredPosition += new Vector2(0, first.rect.height / 2 + 30 + bob);
            }
        }

        /// <summary>Puts <paramref name="mark"/> over <paramref name="target"/>, <paramref name="margin"/> wider on each side.</summary>
        void Cover(RectTransform mark, RectTransform target, float margin)
        {
            Vector3 center = target.TransformPoint(target.rect.center);
            float scale = root.lossyScale.x > 0 ? target.lossyScale.x / root.lossyScale.x : 1;
            mark.position = center;
            mark.sizeDelta = target.rect.size * scale + new Vector2(margin * 2, margin * 2);
        }

        Image RingAt(int i)
        {
            while (rings.Count <= i)
            {
                Image ring = CrateWidget.ImageOf(marks, "Ring " + rings.Count, UiShapes.Outline, out RectTransform rt);
                ring.color = Ring;
                ring.pixelsPerUnitMultiplier = UiShapes.RadiusMultiplier(14);
                ring.raycastTarget = false;
                rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
                rt.SetSiblingIndex(0);
                ring.gameObject.SetActive(false);
                rings.Add(ring);
            }
            return rings[i];
        }

        void HideMarks()
        {
            foreach (Image r in rings) if (r.gameObject.activeSelf) r.gameObject.SetActive(false);
            if (arrow != null && arrow.gameObject.activeSelf) arrow.gameObject.SetActive(false);
        }

        RectTransform marks;

        void Build()
        {
            // The marks and the text take no touches: the crates under them are tapped through them.
            marks = Child("Marks", root);
            Stretch(marks);

            arrow = Child("Arrow", marks);
            Place(arrow, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(36, 44));
            Image stem = Rounded(arrow, "Stem", Ring, 5);
            Place(stem.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 8), new Vector2(12, 26));
            stem.raycastTarget = false;
            Image head = Rounded(arrow, "Head", Ring, 4);
            Place(head.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -6), new Vector2(24, 24));
            head.rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
            head.raycastTarget = false;
            arrow.gameObject.SetActive(false);

            RectTransform safe = Child("Safe", root);
            Stretch(safe);
            safe.gameObject.AddComponent<SafeAreaFitter>();

            card = Child("Card", safe);
            Place(card, new Vector2(0.5f, 1), new Vector2(0, -156), new Vector2(350, 112));
            Image body = Rounded(card, "Body", Card, 18);
            Stretch(body.rectTransform);
            body.raycastTarget = false;
            stepText = Label(card, "Step", "", 16, Ink, new Vector2(0.5f, 1), new Vector2(-40, -40), new Vector2(256, 66));
            hintText = Label(card, "Hint", "", 15, HintInk, new Vector2(0.5f, 0), new Vector2(0, 18), new Vector2(330, 24));
            hintText.gameObject.SetActive(false);
            skipButton = Pill(card, "Skip", TutorialTexts.Get(TutorialTexts.Skip), new Vector2(1, 1), new Vector2(-46, -28), new Vector2(76, 36), Slate, 16);
            skipButton.onClick.AddListener(() => Skip());
            card.gameObject.SetActive(false);

            // The last card takes every touch: the game under it is over.
            done = Child("Done", root);
            Stretch(done);
            Image dim = done.gameObject.AddComponent<Image>();
            dim.color = Dim;
            dim.raycastTarget = true;
            RectTransform doneCard = Child("Card", done);
            Place(doneCard, new Vector2(0.5f, 0.5f), new Vector2(0, 10), new Vector2(320, 220));
            Image doneBodyImage = Rounded(doneCard, "Body", new Color(Card.r, Card.g, Card.b, 1), 22);
            Stretch(doneBodyImage.rectTransform);
            doneTitle = Label(doneCard, "Title", TutorialTexts.Get(TutorialTexts.DoneTitle), 28, Ink, new Vector2(0.5f, 1), new Vector2(0, -42), new Vector2(280, 40));
            doneBody = Label(doneCard, "Body Text", TutorialTexts.Get(TutorialTexts.DoneBody), 17, new Color(Ink.r, Ink.g, Ink.b, 0.8f), new Vector2(0.5f, 1), new Vector2(0, -96), new Vector2(280, 56));
            continueButton = Pill(doneCard, "Continue", TutorialTexts.Get(TutorialTexts.Continue), new Vector2(0.5f, 0), new Vector2(0, 50), new Vector2(200, 58), Green, 24);
            continueButton.onClick.AddListener(() => Continue());
            done.gameObject.SetActive(false);
        }
    }
}
