using CubeHaul.Gameplay.Economy;
using CubeHaul.Gameplay.Flow;
using CubeHaul.Gameplay.Undo;
using CubeHaul.Presentation.Session;
using CubeHaul.UI.Hud;
using UnityEngine;
using UnityEngine.UI;
using static CubeHaul.UI.Menu.MenuWidgets;

namespace CubeHaul.UI.Undo
{
    /// <summary>
    /// The Undo buttons (Task 33, docs/UNDO.md): one in the bottom bar, one on the stuck panel (GameFlowView lays it out
    /// and shows it only when the move can be undone). A press undoes the last move through
    /// <see cref="GameSessionDriver.Undo"/>; when that cannot be done, a short card at the top says why (nothing tapped
    /// yet, undone already, +1 Slot since, the level won, none left). The bar's button looks spent (slate) while undo
    /// would not work, but still answers a press with the reason; it is off in the tutorial and while nothing is played.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class UndoController : MonoBehaviour
    {
        public const float ShowSeconds = 2.5f;

        public static readonly Color Ready = new Color32(0x3f, 0x8f, 0xd8, 0xff);
        static readonly Color Card = new Color32(0xfb, 0xf4, 0xe8, 0xf2);
        static readonly Color Ink = new Color32(0x4a, 0x36, 0x24, 0xff);

        [SerializeField] GameSessionDriver driver;
        [SerializeField] Button button;
        [SerializeField] Button panelButton;

        RectTransform root, card;
        Text text;
        float hideAt = -1;

        public Button Button => button;
        public Button PanelButton => panelButton;
        public Text Text => text;
        public bool CardShowing => card != null && card.gameObject.activeSelf;
        /// <summary>What the last press answered: None when it undid the move.</summary>
        public UndoBlock LastAnswer { get; private set; } = UndoBlock.None;

        public void Configure(GameSessionDriver gameDriver, Button barButton, Button stuckPanelButton)
        {
            bool live = isActiveAndEnabled;
            if (live) OnDisable();
            driver = gameDriver;
            button = barButton;
            panelButton = stuckPanelButton;
            if (live) OnEnable();
        }

        void Awake()
        {
            root = (RectTransform)transform;
            Build();
        }

        void OnEnable()
        {
            if (button != null) button.onClick.AddListener(OnPressed);
            if (panelButton != null) panelButton.onClick.AddListener(OnPressed);
            if (driver != null) driver.LevelStarted += OnLevelStarted;
        }

        void OnDisable()
        {
            if (button != null) button.onClick.RemoveListener(OnPressed);
            if (panelButton != null) panelButton.onClick.RemoveListener(OnPressed);
            if (driver != null) driver.LevelStarted -= OnLevelStarted;
        }

        void OnPressed() => Press();

        void OnLevelStarted(GameSessionDriver d) => Hide();

        /// <summary>A press: undoes the last move, or says why it cannot. Returns whether the move was undone.</summary>
        public bool Press()
        {
            if (driver == null) return false;
            UndoBlock why = driver.UndoBlocker;
            bool done = why == UndoBlock.None && driver.Undo();
            LastAnswer = done ? UndoBlock.None : why == UndoBlock.None ? UndoBlock.NothingToUndo : why;
            Show(LastAnswer == UndoBlock.NoCoins ? driver.NoCoinsText(EconomyProducts.Undo)
                : LastAnswer == UndoBlock.NoBudget ? driver.ChallengeBlockText(EconomyProducts.Undo)
                : UndoTexts.Get(UndoTexts.KeyOf(LastAnswer)));
            return done;
        }

        public void Hide()
        {
            hideAt = -1;
            if (card != null) card.gameObject.SetActive(false);
        }

        void Show(string value)
        {
            text.text = value;
            card.gameObject.SetActive(true);
            hideAt = Time.unscaledTime + ShowSeconds;
        }

        void Update()
        {
            if (button != null && driver != null)
            {
                UndoBlock why = driver.UndoBlocker;
                // Pressable to hear why, except where nothing is played or the tutorial holds the bars.
                bool on = driver.Session != null && why != UndoBlock.Locked && !driver.Paused && driver.Screen != FlowScreen.Start;
                if (button.interactable != on) button.interactable = on;
                Color c = why == UndoBlock.None ? Ready : SessionControls.SlotSpent;
                if (button.targetGraphic != null && button.targetGraphic.color != c) button.targetGraphic.color = c;
            }
            if (hideAt >= 0 && Time.unscaledTime >= hideAt) Hide();
        }

        void Build()
        {
            RectTransform safe = Child("Safe", root);
            Stretch(safe);
            safe.gameObject.AddComponent<SafeAreaFitter>();
            card = Child("Undo Card", safe);
            Place(card, new Vector2(0.5f, 1), new Vector2(0, -160), new Vector2(340, 48));
            Image body = Rounded(card, "Body", Card, 16);
            Stretch(body.rectTransform);
            body.raycastTarget = false;
            text = Label(card, "Text", "", 15, Ink, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(320, 44));
            text.raycastTarget = false;
            card.gameObject.SetActive(false);
        }
    }
}
