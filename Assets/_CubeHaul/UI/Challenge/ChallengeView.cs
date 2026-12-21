using System.Collections.Generic;
using CubeHaul.Gameplay.Challenge;
using CubeHaul.Gameplay.Economy;
using CubeHaul.Gameplay.Flow;
using CubeHaul.Presentation.Session;
using CubeHaul.UI.Hud;
using UnityEngine;
using UnityEngine.UI;
using static CubeHaul.UI.Menu.MenuWidgets;

namespace CubeHaul.UI.Challenge
{
    /// <summary>
    /// A challenge level's tactic budget on screen (Task 49, docs/CHALLENGE.md): the points left in a teal pill under the
    /// top bar at the right ("Tactics 3/5"), each tactic's cost on a teal badge at its button's top-left corner ("2T";
    /// "OFF" when the level does not allow it; red when the points left do not cover it), while the coin price stays on
    /// its gold badge at the top-right, so the two costs never mix. A card says what the level allows when play starts,
    /// what each tactic cost, warns when the budget runs low or out, and says why a tactic was refused. Shown only in a
    /// challenge: every normal level shows nothing of it. Built at run time; nothing here takes a touch.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class ChallengeView : MonoBehaviour
    {
        public const float ShowSeconds = 3f;

        static readonly Color Teal = new Color32(0x2a, 0x9d, 0x8f, 0xff);
        static readonly Color TealInk = Color.white;
        static readonly Color Short = new Color32(0xd6, 0x45, 0x3d, 0xff);
        static readonly Color Off = new Color32(0x9a, 0x92, 0x88, 0xff);
        static readonly Color Card = new Color32(0xe8, 0xf6, 0xf3, 0xf2);
        static readonly Color WarnCard = new Color32(0xfd, 0xe9, 0xc8, 0xf2);
        static readonly Color Ink = new Color32(0x1f, 0x3d, 0x3a, 0xff);

        [SerializeField] GameSessionDriver driver;
        [SerializeField] RectTransform messages;
        [SerializeField] Button addSlotButton;
        [SerializeField] Button hintButton;
        [SerializeField] Button undoButton;
        [SerializeField] Button wildButton;
        [SerializeField] Button shuffleButton;

        sealed class Badge
        {
            public string Action;
            public RectTransform Rect;
            public Image Body;
            public Text Text;
        }

        readonly List<Badge> badges = new List<Badge>();
        RectTransform root, pill, card;
        Image cardBody;
        Text pillText, cardText;
        float cardHideAt = -1;
        bool built, announced;

        public bool PillShowing => pill != null && pill.gameObject.activeSelf;
        public Text PillText => pillText;
        public bool CardShowing => card != null && card.gameObject.activeSelf;
        public Text CardText => cardText;
        /// <summary>The card shows a warning (the budget low or out, a refusal), not just information.</summary>
        public bool CardWarns => cardBody != null && cardBody.color == WarnCard;

        /// <summary>The cost badge text of a tactic's button ("2T", "OFF"), or null (no such badge).</summary>
        public Text BadgeOf(string action)
        {
            foreach (Badge b in badges)
                if (b.Action == action) return b.Text;
            return null;
        }

        public bool BadgeShowing(string action)
        {
            foreach (Badge b in badges)
                if (b.Action == action) return b.Rect.gameObject.activeSelf;
            return false;
        }

        /// <summary>Whether a tactic's badge shows as not covered by the points left.</summary>
        public bool BadgeShowsShort(string action)
        {
            foreach (Badge b in badges)
                if (b.Action == action) return b.Body.color == Short;
            return false;
        }

        public void Configure(GameSessionDriver gameDriver, RectTransform messageLayer, Button addSlot, Button hint, Button undo, Button wild, Button shuffle)
        {
            bool live = isActiveAndEnabled;
            if (live) OnDisable();
            driver = gameDriver;
            messages = messageLayer;
            addSlotButton = addSlot;
            hintButton = hint;
            undoButton = undo;
            wildButton = wild;
            shuffleButton = shuffle;
            if (live) OnEnable();
        }

        // Built on the first frame, not in Awake: composed at run time (tests), Awake runs before Configure gives the buttons.
        void Start() => EnsureBuilt();

        void EnsureBuilt()
        {
            if (built || !Application.isPlaying) return;
            root = (RectTransform)transform;
            Build();
        }

        void OnEnable()
        {
            if (driver == null) return;
            driver.LevelStarted += OnLevelStarted;
            driver.ChallengeSpent += OnSpent;
            driver.ChallengeRefused += OnRefused;
        }

        void OnDisable()
        {
            if (driver == null) return;
            driver.LevelStarted -= OnLevelStarted;
            driver.ChallengeSpent -= OnSpent;
            driver.ChallengeRefused -= OnRefused;
        }

        void OnLevelStarted(GameSessionDriver d)
        {
            announced = false;
            HideCard();
        }

        void OnSpent(ChallengeSpend spend)
        {
            ChallengeBudget budget = driver != null ? driver.Challenge : null;
            if (budget == null) return;
            string warning = ChallengeTexts.WarningLine(budget, spend);
            string line = ChallengeTexts.SpendLine(spend);
            ShowCard(warning != null ? line + "\n" + warning : line, warning != null);
        }

        void OnRefused(string action, ChallengeBlock block)
        {
            // The hint says it on its own card.
            if (driver == null || driver.Challenge == null || action == EconomyProducts.Hint) return;
            ShowCard(ChallengeTexts.BlockLine(driver.Challenge, action, block), true);
        }

        void ShowCard(string value, bool warn)
        {
            EnsureBuilt();
            if (!built) return;
            cardText.text = value;
            Color c = warn ? WarnCard : Card;
            if (cardBody.color != c) cardBody.color = c;
            card.gameObject.SetActive(true);
            cardHideAt = Time.unscaledTime + ShowSeconds;
        }

        public void HideCard()
        {
            cardHideAt = -1;
            if (card != null) card.gameObject.SetActive(false);
        }

        void Update()
        {
            EnsureBuilt();
            if (!built) return;
            ChallengeBudget budget = driver != null ? driver.Challenge : null;
            bool on = budget != null;
            if (pill.gameObject.activeSelf != on) pill.gameObject.SetActive(on);
            foreach (Badge b in badges)
            {
                bool show = on && b.Rect.parent.gameObject.activeInHierarchy;
                if (b.Rect.gameObject.activeSelf != show) b.Rect.gameObject.SetActive(show);
                if (!show) continue;
                bool allowed = budget.Allows(b.Action);
                string text = allowed ? ChallengeTexts.CostLine(budget.CostOf(b.Action)) : "OFF";
                if (b.Text.text != text) b.Text.text = text;
                Color c = !allowed ? Off : budget.CanAfford(b.Action) ? Teal : Short;
                if (b.Body.color != c) b.Body.color = c;
            }
            if (!on)
            {
                if (card.gameObject.activeSelf) HideCard();
                return;
            }
            string line = ChallengeTexts.PillLine(budget);
            if (pillText.text != line) pillText.text = line;
            // What the level allows, once play starts (not under the start screen).
            if (!announced && driver.Screen == FlowScreen.Playing)
            {
                announced = true;
                ShowCard(ChallengeTexts.StartLine(budget), false);
            }
            if (cardHideAt >= 0 && Time.unscaledTime >= cardHideAt) HideCard();
        }

        void Build()
        {
            RectTransform safe = Child("Safe", root);
            Stretch(safe);
            safe.gameObject.AddComponent<SafeAreaFitter>();
            // The points left, under the top bar at the right (the coins are at the left).
            pill = Child("Tactics", safe);
            Place(pill, new Vector2(1, 1), new Vector2(-62, -80), new Vector2(108, 24));
            Image body = Rounded(pill, "Body", Teal, 12);
            Stretch(body.rectTransform);
            body.raycastTarget = false;
            pillText = Label(pill, "Text", "", 13, TealInk, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(104, 22));
            pill.gameObject.SetActive(false);

            AddBadge(addSlotButton, EconomyProducts.AddSlot);
            AddBadge(hintButton, EconomyProducts.Hint);
            AddBadge(undoButton, EconomyProducts.Undo);
            AddBadge(wildButton, EconomyProducts.WildTruck);
            AddBadge(shuffleButton, EconomyProducts.Shuffle);

            // The messages go over the end panels, on their own layer when there is one.
            RectTransform over = messages != null ? messages : root;
            RectTransform overSafe = over == root ? safe : Child("Safe", over);
            if (over != root)
            {
                Stretch(overSafe);
                overSafe.gameObject.AddComponent<SafeAreaFitter>();
            }
            card = Child("Tactics Card", overSafe);
            Place(card, new Vector2(0.5f, 1), new Vector2(0, -214), new Vector2(360, 58));
            cardBody = Rounded(card, "Body", Card, 16);
            Stretch(cardBody.rectTransform);
            cardBody.raycastTarget = false;
            cardText = Label(card, "Text", "", 14, Ink, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(344, 54));
            card.gameObject.SetActive(false);
            built = true;
        }

        void AddBadge(Button button, string action)
        {
            if (button == null) return;
            RectTransform rt = Child("Tactic Cost", button.transform);
            Place(rt, new Vector2(0, 1), new Vector2(6, -2), new Vector2(30, 16));
            Image body = Rounded(rt, "Body", Teal, 8);
            Stretch(body.rectTransform);
            body.raycastTarget = false;
            Text text = Label(rt, "Text", "", 11, TealInk, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(30, 16));
            rt.gameObject.SetActive(false);
            badges.Add(new Badge { Action = action, Rect = rt, Body = body, Text = text });
        }
    }
}
