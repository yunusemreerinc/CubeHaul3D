using CubeHaul.Gameplay.Boosters;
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
    /// tutorial (the driver has an input filter), on the start screen and while a menu is over the game.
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
        [SerializeField, Tooltip("Hints per level; -1: unlimited (free, until the economy).")]
        int usesPerLevel = BoosterPolicy.Unlimited;

        RectTransform root, card, arrow;
        Image ring;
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
        /// <summary>The arrow over the crate pointed at (it shows with the ring).</summary>
        public RectTransform Arrow => arrow;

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
            Clear();
            Policy.NewLevel();
        }

        /// <summary>A hint can be asked for now: a level being played, no menu over it, not the tutorial, uses left.</summary>
        public bool CanRequest =>
            driver != null && driver.Session != null && !driver.Paused && driver.Screen == FlowScreen.Playing &&
            driver.TapFilter == null && Policy.CanUse(BoosterKind.Hint);

        /// <summary>Starts a hint for the game as it is now (the one showing goes). False when none can be asked for.</summary>
        public bool Request()
        {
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
            if (arrow != null) arrow.gameObject.SetActive(false);
        }

        void Update()
        {
            if (button != null)
            {
                bool can = CanRequest;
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
            if (Showing == null) return;
            // Gone once the game moves on (the crate pointed at may no longer be the one to tap) or after a while.
            if (driver == null || driver.Session == null || HintSearch.KeyOf(driver.Session.Game) != Showing.StateKey ||
                (hideAt >= 0 && Time.unscaledTime >= hideAt))
                Clear();
        }

        void Present(HintResult result)
        {
            search = null;
            Showing = result;
            ShowText(HintTexts.Get(result.TextKey));
            hideAt = Time.unscaledTime + ShowSeconds;
            // Charged only for a crate pointed at; a wait or no-move answer costs nothing.
            if (result.Kind == HintKind.Tap) Policy.Spend(BoosterKind.Hint);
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
            if (arrow.gameObject.activeSelf != on) arrow.gameObject.SetActive(on);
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
            // The arrow bobs above the crate, pointing down at it.
            arrow.position = center;
            arrow.anchoredPosition += new Vector2(0, size.y / 2 + 34 + beat * 8);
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

            arrow = Child("Hint Arrow", root);
            Place(arrow, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(40, 48));
            ArrowPart(arrow, "Stem Edge", Edge, new Vector2(0, 9), new Vector2(18, 32), 0);
            ArrowPart(arrow, "Head Edge", Edge, new Vector2(0, -6), new Vector2(31, 31), 45);
            ArrowPart(arrow, "Stem", Ring, new Vector2(0, 9), new Vector2(12, 26), 0);
            ArrowPart(arrow, "Head", Ring, new Vector2(0, -6), new Vector2(24, 24), 45);
            arrow.gameObject.SetActive(false);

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

        static void ArrowPart(RectTransform arrowRect, string name, Color color, Vector2 at, Vector2 size, float angle)
        {
            Image part = Rounded(arrowRect, name, color, 4);
            Place(part.rectTransform, new Vector2(0.5f, 0.5f), at, size);
            part.rectTransform.localRotation = Quaternion.Euler(0, 0, angle);
            part.raycastTarget = false;
        }
    }
}
