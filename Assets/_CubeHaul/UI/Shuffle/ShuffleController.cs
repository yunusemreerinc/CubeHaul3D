using CubeHaul.Gameplay.Economy;
using CubeHaul.Gameplay.Flow;
using CubeHaul.Gameplay.Shuffle;
using CubeHaul.Presentation.Session;
using UnityEngine;
using UnityEngine.UI;
using static CubeHaul.UI.Menu.MenuWidgets;

namespace CubeHaul.UI.Shuffle
{
    /// <summary>
    /// The Shuffle button (Task 35, docs/SHUFFLE.md). It shows only when the driver's Shuffle mode is on (off by default:
    /// classic play has no such button; <see cref="BoosterBar"/> makes room for it). A press shuffles the tray at once
    /// through <see cref="GameSessionDriver.Shuffle"/>, and a short card at the top says how it went: shuffled, with a
    /// clear board found from there or with no sure win found; or why not (too few crates, all alike, no order with a
    /// crate that can start, stuck: a new order frees no slot, +1 Slot may; won; none left). A refused shuffle changes
    /// nothing and costs nothing. The button looks spent while the scene says no, and still answers a press with the
    /// reason; it is off in the tutorial and while nothing is played.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class ShuffleController : MonoBehaviour
    {
        public const float ShowSeconds = 2.5f;

        public static readonly Color Ready = new Color32(0x2f, 0xa8, 0x8e, 0xff);
        static readonly Color Card = new Color32(0xfb, 0xf4, 0xe8, 0xf2);
        static readonly Color Ink = new Color32(0x4a, 0x36, 0x24, 0xff);

        [SerializeField] GameSessionDriver driver;
        [SerializeField] Button button;

        RectTransform root, card;
        Text text;
        float hideAt = -1;

        public Button Button => button;
        public Text Text => text;
        public bool CardShowing => card != null && card.gameObject.activeSelf;
        /// <summary>The plan the last press got: Ok when the tray was shuffled, otherwise why not.</summary>
        public ShufflePlan LastAnswer { get; private set; }

        public void Configure(GameSessionDriver gameDriver, Button shuffleButton)
        {
            bool live = isActiveAndEnabled;
            if (live) OnDisable();
            driver = gameDriver;
            button = shuffleButton;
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
            if (driver != null) driver.LevelStarted += OnLevelStarted;
        }

        void OnDisable()
        {
            if (button != null) button.onClick.RemoveListener(OnPressed);
            if (driver != null) driver.LevelStarted -= OnLevelStarted;
        }

        void OnPressed() => Press();

        void OnLevelStarted(GameSessionDriver d) => Hide();

        /// <summary>A press: shuffles the tray, or says why it cannot. Returns whether the tray was shuffled.</summary>
        public bool Press()
        {
            if (driver == null) return false;
            ShufflePlan plan = driver.Shuffle();
            LastAnswer = plan;
            Show(!plan.Ok && plan.Block == ShuffleBlock.NoCoins ? driver.NoCoinsText(EconomyProducts.Shuffle)
                : !plan.Ok && plan.Block == ShuffleBlock.NoBudget ? driver.ChallengeBlockText(EconomyProducts.Shuffle)
                : ShuffleTexts.Get(ShuffleTexts.KeyOf(plan, driver.CanAddSlot)));
            return plan.Ok;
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
            if (button != null && driver != null && driver.ShuffleAvailable)
            {
                ShuffleBlock why = driver.ShuffleBlocker;
                bool on = driver.Session != null && why != ShuffleBlock.Locked && !driver.Paused && driver.Screen != FlowScreen.Start;
                if (button.interactable != on) button.interactable = on;
                Color c = why == ShuffleBlock.None ? Ready : SessionControls.SlotSpent;
                if (button.targetGraphic != null && button.targetGraphic.color != c) button.targetGraphic.color = c;
            }
            if (hideAt >= 0 && Time.unscaledTime >= hideAt) Hide();
        }

        void Build()
        {
            RectTransform safe = Child("Safe", root);
            Stretch(safe);
            safe.gameObject.AddComponent<SafeAreaFitter>();
            card = Child("Shuffle Card", safe);
            Place(card, new Vector2(0.5f, 1), new Vector2(0, -160), new Vector2(360, 48));
            Image body = Rounded(card, "Body", Card, 16);
            Stretch(body.rectTransform);
            body.raycastTarget = false;
            text = Label(card, "Text", "", 14, Ink, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(340, 44));
            text.raycastTarget = false;
            card.gameObject.SetActive(false);
        }
    }
}
