using CubeHaul.Gameplay.Boosters;
using CubeHaul.Gameplay.Challenge;
using CubeHaul.Gameplay.Economy;
using CubeHaul.Gameplay.Flow;
using CubeHaul.Gameplay.Hints;
using CubeHaul.Gameplay.Settings;
using CubeHaul.Presentation.Session;
using CubeHaul.Presentation.Settings;
using CubeHaul.UI.Hud;
using UnityEngine;
using UnityEngine.UI;
using static CubeHaul.UI.Menu.MenuWidgets;

namespace CubeHaul.UI.Hints
{
    /// <summary>
    /// The Hint button (Task 32, docs/HINTS.md). A press starts a <see cref="HintSearch"/> on the game as it is now;
    /// the search plays at most one copy of the game per frame. A tap hint puts a ring (and a pulse, unless motion is
    /// reduced) around the crate to tap, with a short reason at the top; a wait or no-move hint shows only its text. It
    /// never taps. The hint goes away after <see cref="ShowSeconds"/> or as soon as the game moves on (a tap, a truck, a
    /// cube, a slot), and a search whose game moved on before it finished is thrown away. Uses go through the shared
    /// <see cref="BoosterPolicy"/> (free by default): one is recorded only when a crate was pointed at. Off during the
    /// tutorial (the driver has an input filter), on the start screen and while a menu is over the game. With the coin
    /// economy on (Task 37, docs/ECONOMY.md) a hint that points at a crate costs coins, paid when the crate is shown;
    /// without enough coins a press says so and nothing is searched, shown or paid.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class HintController : MonoBehaviour
    {
        public const float ShowSeconds = 4f;

        // A strong orange with a white edge: it has to stand out on light wood, cream crates and blue ones alike.
        static readonly Color Ring = new Color32(0xff, 0x6a, 0x00, 0xff);
        static readonly Color Edge = new Color32(0xff, 0xff, 0xff, 0xff);
        static readonly Color Card = new Color32(0xfb, 0xf4, 0xe8, 0xf2);
        static readonly Color Ink = new Color32(0x4a, 0x36, 0x24, 0xff);

        [SerializeField] GameSessionDriver driver;
        [SerializeField] PlayAreaView playArea;
        [SerializeField] Button button;
        [SerializeField] GameSettings settings;
        [SerializeField, Tooltip("Hints per level; -1: unlimited. Coins, when the economy is on, are the driver's (Task 37).")]
        int usesPerLevel = BoosterPolicy.Unlimited;

        RectTransform root, card;
        Image ring;
        // The last crate hint paid for (Task 49): asked again for the same game, it is shown again for nothing.
        HintResult lastPaid;
        Text text;
        BoosterPolicy policy;
        HintSearch search;
        float hideAt = -1;
        bool reducedMotion;

        /// <summary>The search under way, or null.</summary>
        public HintSearch Search => search;
        /// <summary>The hint showing, or null.</summary>
        public HintResult Showing { get; private set; }
        public Button Button => button;
        public Text Text => text;
        public bool RingShowing => ring != null && ring.gameObject.activeSelf;
        public RectTransform RingRect => ring != null ? ring.rectTransform : null;

        public BoosterPolicy Policy
        {
            get
            {
                if (policy == null) policy = BoosterPolicy.Free().SetLimit(BoosterKind.Hint, usesPerLevel);
                return policy;
            }
            set => policy = value;
        }

        public void Configure(GameSessionDriver gameDriver, PlayAreaView area, Button hintButton, GameSettings gameSettings)
        {
            bool live = isActiveAndEnabled;
            if (live) OnDisable();
            driver = gameDriver;
            playArea = area;
            button = hintButton;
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
            if (button != null) button.onClick.AddListener(OnPressed);
            if (driver != null) driver.LevelStarted += OnLevelStarted;
            if (settings != null)
            {
                settings.Changed += OnSettings;
                reducedMotion = settings.Current.ReducedMotion;
            }
        }

        void OnDisable()
        {
            if (button != null) button.onClick.RemoveListener(OnPressed);
            if (driver != null) driver.LevelStarted -= OnLevelStarted;
            if (settings != null) settings.Changed -= OnSettings;
        }

        void OnSettings(PlayerSettings s) => reducedMotion = s.ReducedMotion;

        void OnPressed() => Request();

        void OnLevelStarted(GameSessionDriver d)
        {
            lastPaid = null;
            Clear();
            Policy.NewLevel();
        }

        /// <summary>
        /// A hint can be asked for now: a level being played, no menu over it, not the tutorial, uses left, coins, and in
        /// a challenge (Task 49) the hint allowed with tactic points for it.
        /// </summary>
        public bool CanRequest =>
            CanPress && driver.CanAfford(EconomyProducts.Hint) && driver.ChallengeBlockerFor(EconomyProducts.Hint) == ChallengeBlock.None;

        /// <summary>The button answers a press: as <see cref="CanRequest"/>, coins or not (a press then says what is missing).</summary>
        bool CanPress =>
            driver != null && driver.Session != null && !driver.Paused && driver.Screen == FlowScreen.Playing &&
            driver.TapFilter == null && Policy.CanUse(BoosterKind.Hint);

        /// <summary>Starts a hint for the game as it is now (the one showing goes). False when none can be asked for.</summary>
        public bool Request()
        {
            // In a challenge a second press asks for nothing new (Task 49): a search under way goes on, and the hint paid
            // for the game as it is is shown again for nothing, so a double tap never pays twice for the same answer.
            if (CanPress && driver.IsChallenge)
            {
                if (search != null && search.Session == driver.Session && !search.IsStale) return true;
                HintResult paid = Showing ?? lastPaid;
                if (paid != null && HintSearch.KeyOf(driver.Session.Game) == paid.StateKey)
                {
                    Showing = paid;
                    ShowText(HintTexts.Get(paid.TextKey));
                    hideAt = Time.unscaledTime + ShowSeconds;
                    return true;
                }
            }
            if (CanPress && !CanRequest)
            {
                Clear();
                ShowRefusal();
                return false;
            }
            if (!CanRequest) return false;
            Clear();
            search = new HintSearch(driver.Session);
            ShowText(HintTexts.Get(HintTexts.Searching));
            hideAt = -1;
            return true;
        }

        /// <summary>Takes the hint (and any search under way) off.</summary>
        public void Clear()
        {
            search = null;
            Showing = null;
            hideAt = -1;
            if (card != null) card.gameObject.SetActive(false);
            if (ring != null) ring.gameObject.SetActive(false);
        }

        void Update()
        {
            if (button != null)
            {
                bool can = CanPress;
                if (button.interactable != can) button.interactable = can;
            }
            if (search != null)
            {
                // The game moved on, or another level began: the search no longer applies.
                if (driver == null || search.Session != driver.Session || search.IsStale)
                {
                    Clear();
                    return;
                }
                if (driver.Paused) return;
                if (search.Advance()) Present(search.Result);
                return;
            }
            if (Showing == null)
            {
                // Only a message (not enough coins): it goes after a while.
                if (hideAt >= 0 && Time.unscaledTime >= hideAt) Clear();
                return;
            }
            // Gone once the game moves on (the crate pointed at may no longer be the one to tap) or after a while.
            if (driver == null || driver.Session == null || HintSearch.KeyOf(driver.Session.Game) != Showing.StateKey ||
                (hideAt >= 0 && Time.unscaledTime >= hideAt))
                Clear();
        }

        void Present(HintResult result)
        {
            search = null;
            // Charged only for a crate pointed at, when it is shown; a wait or no-move answer costs nothing. Not enough
            // coins (Task 37): no crate is shown and nothing is paid.
            if (result.Kind == HintKind.Tap && driver != null && !driver.PayForHint())
            {
                Showing = null;
                ShowRefusal();
                return;
            }
            Showing = result;
            if (result.Kind == HintKind.Tap) lastPaid = result;
            ShowText(HintTexts.Get(result.TextKey));
            hideAt = Time.unscaledTime + ShowSeconds;
            // The play's help tally (its stars, Task 36) counts it too.
            if (result.Kind == HintKind.Tap && Policy.Spend(BoosterKind.Hint) && driver != null) driver.NoteHintUsed();
        }

        /// <summary>The card says why no hint: the challenge's no (Task 49) first, else not enough coins.</summary>
        void ShowRefusal()
        {
            if (driver != null && driver.ChallengeBlockerFor(EconomyProducts.Hint) != ChallengeBlock.None)
            {
                ShowText(driver.ChallengeBlockText(EconomyProducts.Hint));
                hideAt = Time.unscaledTime + ShowSeconds;
                return;
            }
            ShowNoCoins();
        }

        /// <summary>The card says a hint costs more coins than there are.</summary>
        void ShowNoCoins()
        {
            EconomyService e = driver != null ? driver.Economy : null;
            ShowText(e != null && e.Enabled
                ? EconomyTexts.NotEnoughLine(EconomyProducts.Hint, e.PriceOf(EconomyProducts.Hint), e.Available)
                : HintTexts.Get(HintTexts.NoCoins));
            hideAt = Time.unscaledTime + ShowSeconds;
        }

        void ShowText(string value)
        {
            text.text = value;
            if (!card.gameObject.activeSelf) card.gameObject.SetActive(true);
        }

        void LateUpdate()
        {
            bool on = Showing != null && Showing.Kind == HintKind.Tap && playArea != null && playArea.TargetOf(Showing.Column) != null &&
                      playArea.TargetOf(Showing.Column).gameObject.activeInHierarchy;
            if (ring.gameObject.activeSelf != on) ring.gameObject.SetActive(on);
            if (!on) return;
            var target = (RectTransform)playArea.TargetOf(Showing.Column).transform;
            // 0..1, about once a second; still with reduced motion.
            float beat = reducedMotion ? 0.5f : (Mathf.Sin(Time.unscaledTime * 6f) + 1) / 2;
            Vector3 center = target.TransformPoint(target.rect.center);
            float scale = root.lossyScale.x > 0 ? target.lossyScale.x / root.lossyScale.x : 1;
            Vector2 size = target.rect.size * scale;
            ring.rectTransform.position = center;
            ring.rectTransform.sizeDelta = size + Vector2.one * (14 + beat * 10);
            Color c = Ring;
            c.a = 0.8f + 0.2f * beat;
            ring.color = c;
        }

        void Build()
        {
            // Nothing here takes a touch: the crate under the ring is tapped through it.
            // A thick orange ring (5 units) with a thin white line on each side.
            ring = CrateWidget.ImageOf(root, "Hint Ring", UiShapes.ThickOutline, out RectTransform rt);
            ring.color = Ring;
            ring.pixelsPerUnitMultiplier = UiShapes.RadiusMultiplier(16);
            ring.raycastTarget = false;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            Edged(rt, "Outer Edge", 1.5f);
            Edged(rt, "Inner Edge", -4.8f);
            ring.gameObject.SetActive(false);

            RectTransform safe = Child("Safe", root);
            Stretch(safe);
            safe.gameObject.AddComponent<SafeAreaFitter>();
            card = Child("Hint Card", safe);
            Place(card, new Vector2(0.5f, 1), new Vector2(0, -100), new Vector2(340, 56));
            Image body = Rounded(card, "Body", Card, 16);
            Stretch(body.rectTransform);
            body.raycastTarget = false;
            text = Label(card, "Text", "", 15, Ink, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(320, 50));
            text.raycastTarget = false;
            card.gameObject.SetActive(false);
        }

        /// <summary>A thin white outline <paramref name="grow"/> units outside the ring's box (inside when negative).</summary>
        static void Edged(RectTransform ringRect, string name, float grow)
        {
            Image edge = CrateWidget.ImageOf(ringRect, name, UiShapes.Outline, out RectTransform rt);
            edge.color = Edge;
            edge.pixelsPerUnitMultiplier = UiShapes.RadiusMultiplier(16 + grow);
            edge.raycastTarget = false;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = -Vector2.one * grow;
            rt.offsetMax = Vector2.one * grow;
        }
    }
}
