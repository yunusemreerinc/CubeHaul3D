using System.Collections.Generic;
using CubeHaul.Gameplay.Economy;
using CubeHaul.Presentation.Session;
using CubeHaul.UI.Hud;
using UnityEngine;
using UnityEngine.UI;
using static CubeHaul.UI.Menu.MenuWidgets;

namespace CubeHaul.UI.Economy
{
    /// <summary>
    /// The coin economy on screen (Task 37, docs/ECONOMY.md): the balance in a pill under the top bar, each booster's price
    /// on a badge at its button's corner (red when there are not enough coins), a "+20 coins" note when a win pays, and a
    /// card saying why +1 Slot could not be bought. Shown only while the driver's economy is on: classic play shows
    /// nothing of it. Built at run time; nothing here takes a touch.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class EconomyView : MonoBehaviour
    {
        public const float ShowSeconds = 2.5f;

        static readonly Color Gold = new Color32(0xf5, 0xb8, 0x2e, 0xff);
        static readonly Color GoldInk = new Color32(0x5a, 0x3c, 0x0a, 0xff);
        static readonly Color Short = new Color32(0xd6, 0x45, 0x3d, 0xff);
        static readonly Color Card = new Color32(0xfb, 0xf4, 0xe8, 0xf2);
        static readonly Color Ink = new Color32(0x4a, 0x36, 0x24, 0xff);

        [SerializeField] GameSessionDriver driver;
        [SerializeField] RectTransform messages;
        [SerializeField] Button addSlotButton;
        [SerializeField] Button hintButton;
        [SerializeField] Button undoButton;
        [SerializeField] Button wildButton;
        [SerializeField] Button shuffleButton;

        sealed class Badge
        {
            public string Product;
            public RectTransform Rect;
            public Image Body;
            public Text Text;
        }

        readonly List<Badge> badges = new List<Badge>();
        RectTransform root, pill, card, note;
        Text balanceText, cardText, noteText;
        float cardHideAt = -1, noteHideAt = -1;
        bool built;

        public bool PillShowing => pill != null && pill.gameObject.activeSelf;
        public Text BalanceText => balanceText;
        public bool CardShowing => card != null && card.gameObject.activeSelf;
        public Text CardText => cardText;
        public bool NoteShowing => note != null && note.gameObject.activeSelf;
        public Text NoteText => noteText;

        /// <summary>The badge text of a product's button ("10", "Free"), or null (no such badge).</summary>
        public Text BadgeOf(string productId)
        {
            foreach (Badge b in badges)
                if (b.Product == productId) return b.Text;
            return null;
        }

        /// <summary>Whether a product's badge shows as too dear.</summary>
        public bool BadgeShowsShort(string productId)
        {
            foreach (Badge b in badges)
                if (b.Product == productId) return b.Body.color == Short;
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
            driver.RewardPaid += OnRewardPaid;
            driver.PurchaseRefused += OnPurchaseRefused;
            driver.LevelStarted += OnLevelStarted;
        }

        void OnDisable()
        {
            if (driver == null) return;
            driver.RewardPaid -= OnRewardPaid;
            driver.PurchaseRefused -= OnPurchaseRefused;
            driver.LevelStarted -= OnLevelStarted;
        }

        void OnLevelStarted(GameSessionDriver d) => HideCard();

        void OnRewardPaid(LevelReward reward)
        {
            EnsureBuilt();
            if (!built || reward == null || !reward.Paid) return;
            noteText.text = EconomyTexts.RewardLine(reward.Coins);
            note.gameObject.SetActive(true);
            noteHideAt = Time.unscaledTime + ShowSeconds;
        }

        void OnPurchaseRefused(string productId)
        {
            // The hint says it on its own card.
            EnsureBuilt();
            if (!built || productId == EconomyProducts.Hint) return;
            cardText.text = driver.NoCoinsText(productId);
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
            EconomyService e = driver != null && driver.EconomyEnabled ? driver.Economy : null;
            bool on = e != null && e.Enabled;
            if (pill.gameObject.activeSelf != on) pill.gameObject.SetActive(on);
            foreach (Badge b in badges)
            {
                if (b.Rect.gameObject.activeSelf != on) b.Rect.gameObject.SetActive(on);
                if (!on) continue;
                int price = e.PriceOf(b.Product);
                string text = EconomyTexts.PriceLine(price);
                if (b.Text.text != text) b.Text.text = text;
                Color c = e.CanAfford(b.Product) ? Gold : Short;
                if (b.Body.color != c) b.Body.color = c;
            }
            if (on)
            {
                string line = EconomyTexts.BalanceLine(e.Balance);
                if (balanceText.text != line) balanceText.text = line;
            }
            else
            {
                if (card.gameObject.activeSelf) HideCard();
                if (note.gameObject.activeSelf) note.gameObject.SetActive(false);
            }
            if (cardHideAt >= 0 && Time.unscaledTime >= cardHideAt) HideCard();
            if (noteHideAt >= 0 && Time.unscaledTime >= noteHideAt)
            {
                noteHideAt = -1;
                note.gameObject.SetActive(false);
            }
        }

        void Build()
        {
            RectTransform safe = Child("Safe", root);
            Stretch(safe);
            safe.gameObject.AddComponent<SafeAreaFitter>();
            // The balance, under the top bar at the left (the hint's card, centered, may cover it for a moment).
            pill = Child("Coins", safe);
            Place(pill, new Vector2(0, 1), new Vector2(52, -80), new Vector2(88, 24));
            Image body = Rounded(pill, "Body", Gold, 12);
            Stretch(body.rectTransform);
            body.raycastTarget = false;
            balanceText = Label(pill, "Text", "", 13, GoldInk, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(84, 22));
            pill.gameObject.SetActive(false);

            AddBadge(addSlotButton, EconomyProducts.AddSlot);
            AddBadge(hintButton, EconomyProducts.Hint);
            AddBadge(undoButton, EconomyProducts.Undo);
            AddBadge(wildButton, EconomyProducts.WildTruck);
            AddBadge(shuffleButton, EconomyProducts.Shuffle);

            // The messages go over the end panels (the stuck panel's +1 Slot), on their own layer when there is one.
            RectTransform over = messages != null ? messages : root;
            RectTransform overSafe = over == root ? safe : Child("Safe", over);
            if (over != root)
            {
                Stretch(overSafe);
                overSafe.gameObject.AddComponent<SafeAreaFitter>();
            }
            card = Child("Coins Card", overSafe);
            Place(card, new Vector2(0.5f, 1), new Vector2(0, -160), new Vector2(340, 48));
            Image cardBody = Rounded(card, "Body", Card, 16);
            Stretch(cardBody.rectTransform);
            cardBody.raycastTarget = false;
            cardText = Label(card, "Text", "", 15, Ink, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(320, 44));
            card.gameObject.SetActive(false);

            note = Child("Coins Note", overSafe);
            Place(note, new Vector2(0, 1), new Vector2(52, -108), new Vector2(88, 24));
            Image noteBody = Rounded(note, "Body", Gold, 12);
            Stretch(noteBody.rectTransform);
            noteBody.raycastTarget = false;
            noteText = Label(note, "Text", "", 13, GoldInk, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(84, 22));
            note.gameObject.SetActive(false);
            built = true;
        }

        void AddBadge(Button button, string productId)
        {
            if (button == null) return;
            RectTransform rt = Child("Price", button.transform);
            Place(rt, new Vector2(1, 1), new Vector2(-6, -2), new Vector2(30, 16));
            Image body = Rounded(rt, "Body", Gold, 8);
            Stretch(body.rectTransform);
            body.raycastTarget = false;
            Text text = Label(rt, "Text", "", 11, GoldInk, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(30, 16));
            rt.gameObject.SetActive(false);
            badges.Add(new Badge { Product = productId, Rect = rt, Body = body, Text = text });
        }
    }
}
