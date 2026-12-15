using System.Collections.Generic;
using CubeHaul.Gameplay.Garage;
using CubeHaul.Gameplay.Grid;
using CubeHaul.Gameplay.Hud;
using CubeHaul.Gameplay.Visual;
using CubeHaul.Presentation.Fx;
using CubeHaul.Presentation.Session;
using CubeHaul.Presentation.Settings;
using CubeHaul.Presentation.Trucks;
using CubeHaul.UI.Hud;
using UnityEngine;
using UnityEngine.UI;
using static CubeHaul.UI.Menu.MenuWidgets;

namespace CubeHaul.UI.Menu
{
    /// <summary>
    /// The truck garage (Task 41, docs/GARAGE.md), opened from Home: a card per skin (its lock, how it unlocks, its
    /// price, the one in use), the chosen card's truck turning in a 3D preview of its own (<see cref="TruckPreview"/>:
    /// its own camera and layer, nothing from the game), and one button for the chosen card: Use (an owned skin),
    /// Unlock (a condition met) or Unlock · price (coins, after a yes in the purchase question; one yes pays once).
    /// Unlocking and choosing are separate: an unlocked skin is used only when the player taps Use. Every change is saved
    /// by the driver; a failed save says so and is tried again when the garage closes (the coins and the skin stay
    /// together in memory, docs/ECONOMY.md §5). Only the look of the trucks changes: the game waits while the garage is
    /// open and its rules never see the skin. Built at run time like Home; its background takes every touch.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class GarageView : MonoBehaviour
    {
        static readonly Rgba BackgroundTop = Rgba.Of(PaletteColor.Parse("#33506e"));
        static readonly Rgba BackgroundBottom = Rgba.Of(PaletteColor.Parse("#1a2a3f"));
        static readonly Color Green = new Color32(0x5c, 0xc4, 0x64, 0xff);
        static readonly Color Orange = new Color32(0xf2, 0x9a, 0x3a, 0xff);
        static readonly Color Blue = new Color32(0x3f, 0xb6, 0xf2, 0xff);
        static readonly Color Grey = new Color32(0x7a, 0x84, 0x92, 0xff);
        static readonly Color Soft = new Color(1, 1, 1, 0.8f);
        static readonly Color CardBody = new Color(1, 1, 1, 0.12f);
        static readonly Color CardFocus = new Color(1, 1, 1, 0.3f);
        static readonly Color Dim = new Color(0.08f, 0.1f, 0.16f, 0.62f);
        static readonly Color DialogCard = new Color32(0xfb, 0xf4, 0xe8, 0xff);
        static readonly Color Ink = new Color32(0x4a, 0x36, 0x24, 0xff);

        /// <summary>One card's parts.</summary>
        public sealed class CardParts
        {
            public string Id;
            public Button Button;
            public Image Body;
            public Text Name;
            public Text Badge;
            public Image BadgeBody;
            public Text Line;
        }

        [SerializeField] GameSessionDriver driver;
        [SerializeField] HomeView home;
        [SerializeField] TruckPreview preview;
        [SerializeField] GameSettings settings;
        [SerializeField] VisualQualityApplier quality;

        RectTransform root, dialog, cardGrid;
        Text title, balance, skinName, statusLine, message, dialogTitle, dialogBody;
        Button backButton, actionButton, confirmButton, cancelButton;
        RawImage previewImage;
        readonly List<CardParts> cards = new List<CardParts>();
        readonly GarageCheckout checkout = new GarageCheckout();
        IReadOnlyList<GarageCard> model = new GarageCard[0];

        public bool IsOpen { get; private set; }
        /// <summary>The card whose truck the preview shows and whose button is under it (the one in use when the garage opens).</summary>
        public string SelectedId { get; private set; }
        public GarageCard Selected
        {
            get
            {
                foreach (GarageCard c in model)
                    if (c.Id == SelectedId) return c;
                return null;
            }
        }
        /// <summary>The cards as shown now.</summary>
        public IReadOnlyList<GarageCard> Cards => model;
        public IReadOnlyList<CardParts> CardViews => cards;
        public GarageCheckout Checkout => checkout;
        public bool ConfirmOpen => dialog != null && dialog.gameObject.activeSelf;
        public Button BackButton => backButton;
        public Button ActionButton => actionButton;
        public Text ActionLabel => actionButton != null ? LabelOf(actionButton) : null;
        public Button ConfirmButton => confirmButton;
        public Button CancelButton => cancelButton;
        public Text Title => title;
        public Text Balance => balance;
        public Text SkinName => skinName;
        public Text StatusLine => statusLine;
        public Text Message => message;
        public Text DialogTitle => dialogTitle;
        public Text DialogBody => dialogBody;
        public RawImage PreviewImage => previewImage;
        public TruckPreview Preview => preview;
        public GameSessionDriver Driver => driver;
        public HomeView Home => home;

        public void Configure(GameSessionDriver gameDriver, HomeView homeView, TruckPreview truckPreview, GameSettings gameSettings = null,
            VisualQualityApplier visualQuality = null)
        {
            bool live = isActiveAndEnabled;
            if (live) OnDisable();
            driver = gameDriver;
            home = homeView;
            preview = truckPreview;
            settings = gameSettings;
            quality = visualQuality;
            if (live) OnEnable();
        }

        void Awake()
        {
            root = (RectTransform)transform;
            Build();
            SetVisible(false);
        }

        void OnEnable()
        {
            if (settings != null) settings.Changed += OnSettings;
        }

        void OnDisable()
        {
            if (settings != null) settings.Changed -= OnSettings;
        }

        /// <summary>The card of a skin, or null.</summary>
        public CardParts CardOf(string skinId)
        {
            foreach (CardParts c in cards)
                if (c.Id == skinId) return c;
            return null;
        }

        /// <summary>Opens the garage on the skin in use (Home closes). False without levels (no progress to keep skins in).</summary>
        public bool Open()
        {
            if (root == null || driver == null || driver.Garage == null) return false;
            if (IsOpen) return true;
            checkout.Cancel();
            SelectedId = driver.Garage.EquippedId;
            message.text = "";
            SetVisible(true);
            Refresh();
            return true;
        }

        /// <summary>
        /// Back to Home: the purchase question closes unanswered (nothing paid), a save that failed is tried again, and
        /// the preview's truck, camera and picture go away.
        /// </summary>
        public bool Close()
        {
            if (!IsOpen) return false;
            CancelPurchase();
            driver?.RetrySave();
            if (preview != null) preview.Hide();
            if (previewImage != null) previewImage.texture = null;
            SetVisible(false);
            if (home != null) home.Show();
            return true;
        }

        /// <summary>Shows this skin's card: its truck in the preview, its button under it. False for an unknown skin.</summary>
        public bool Select(string skinId)
        {
            if (!IsOpen || ConfirmOpen || driver?.Garage?.Catalog.Find(skinId) == null) return false;
            SelectedId = skinId;
            message.text = "";
            Refresh();
            return true;
        }

        /// <summary>
        /// The button under the preview, for the selected card: Use (an owned skin), Unlock (a condition met), or the
        /// purchase question for a coin skin. False when it does nothing (the skin in use, a locked one, the question
        /// already open: a second tap).
        /// </summary>
        public bool Act()
        {
            if (!IsOpen || ConfirmOpen) return false;
            GarageCard card = Selected;
            if (card == null) return false;
            switch (card.Action)
            {
                case GarageAction.Equip:
                {
                    driver.RetrySave();
                    SkinRefusal r = driver.TryEquipSkin(card.Id);
                    message.text = r == SkinRefusal.None ? SavedLine($"{card.Title} is your truck now.") : GarageScreen.RefusalLine(r);
                    Refresh();
                    return r == SkinRefusal.None;
                }
                case GarageAction.Unlock:
                {
                    driver.RetrySave();
                    SkinUnlock u = driver.TryUnlockSkin(card.Id);
                    message.text = GarageScreen.ResultLine(u, driver.LastSaveOk);
                    Refresh();
                    return u.Ok;
                }
                case GarageAction.Buy:
                    if (!checkout.Ask(driver.Garage, card.Id))
                    {
                        Refresh();
                        return false;
                    }
                    dialogTitle.text = GarageScreen.ConfirmTitle(checkout.Pending);
                    dialogBody.text = GarageScreen.ConfirmBody(checkout.Pending, driver.Garage.Economy.Available);
                    dialog.gameObject.SetActive(true);
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>The purchase question's yes: the coins are paid once and the skin unlocked (not chosen). Null when no question is open.</summary>
        public SkinUnlock ConfirmPurchase()
        {
            if (!ConfirmOpen) return null;
            dialog.gameObject.SetActive(false);
            driver.RetrySave();
            SkinUnlock u = checkout.Confirm(driver.TryUnlockSkin);
            if (u == null) return null;
            message.text = GarageScreen.ResultLine(u, driver.LastSaveOk);
            Refresh();
            return u;
        }

        /// <summary>The purchase question's no (and the back key on it): nothing paid.</summary>
        public bool CancelPurchase()
        {
            bool open = ConfirmOpen;
            if (dialog != null) dialog.gameObject.SetActive(false);
            return checkout.Cancel() || open;
        }

        string SavedLine(string what) => what + " " + (driver.LastSaveOk ? GarageScreen.Saved : GarageScreen.NotSaved);

        /// <summary>Reads the garage again: the cards, the coins, the selected card and its truck.</summary>
        public void Refresh()
        {
            GarageService g = driver != null ? driver.Garage : null;
            if (g == null || title == null) return;
            model = GarageScreen.Cards(g);
            EnsureCards(model);
            if (g.Catalog.Find(SelectedId) == null) SelectedId = g.EquippedId;
            EconomyOn(g, out int coins, out bool on);
            balance.text = on ? $"{coins} coins" : "";
            balance.gameObject.SetActive(on);

            foreach (GarageCard c in model)
            {
                CardParts v = CardOf(c.Id);
                if (v == null) continue;
                v.Name.text = c.Title;
                v.Badge.text = c.Badge;
                v.BadgeBody.color = c.Equipped ? Green : c.Owned ? Blue : Grey;
                v.Line.text = c.Owned ? (c.Skin.IsFree ? "Free" : GarageScreen.OwnedBadge)
                    : c.Skin.Unlock == SkinUnlockKind.Coins ? GarageScreen.Condition(c.Skin)
                    : $"{GarageScreen.Condition(c.Skin)}\n{System.Math.Min(c.Status.Have, c.Status.Need)}/{c.Status.Need}";
                v.Body.color = c.Id == SelectedId ? CardFocus : CardBody;
            }

            GarageCard s = Selected;
            if (s == null) return;
            skinName.text = s.Title;
            statusLine.text = s.Equipped ? GarageScreen.InUse : s.Line;
            Text label = LabelOf(actionButton);
            label.text = s.ActionLabel;
            actionButton.interactable = s.ActionEnabled;
            ((Image)actionButton.targetGraphic).color = s.Action == GarageAction.Equip ? Blue : s.ActionEnabled ? Green : Grey;
            ShowPreview(s.Skin);
        }

        static void EconomyOn(GarageService g, out int coins, out bool on)
        {
            on = g.Economy != null && g.Economy.Enabled;
            coins = on ? g.Economy.Available : 0;
        }

        void ShowPreview(TruckSkinDefinition skin)
        {
            if (preview == null || previewImage == null) return;
            preview.SetLook(Look());
            previewImage.texture = preview.Show(skin);
            previewImage.color = previewImage.texture != null ? Color.white : new Color(0, 0, 0, 0.2f);
        }

        GaragePreviewLook Look()
        {
            bool reduced = settings != null && settings.Current.ReducedMotion;
            QualityTier tier;
            if (quality != null) tier = quality.Profile.Tier;
            else
            {
                int level = QualitySettings.GetQualityLevel();
                string[] names = QualitySettings.names;
                tier = VisualProfile.ForLevel(level >= 0 && level < names.Length ? names[level] : null).Tier;
            }
            return GaragePreviewLook.For(tier, reduced);
        }

        void OnSettings(Gameplay.Settings.PlayerSettings s)
        {
            if (IsOpen && preview != null) preview.SetLook(Look());
        }

        void SetVisible(bool visible)
        {
            IsOpen = visible;
            foreach (Transform child in root)
            {
                bool show = visible && child != dialog;
                if (child.gameObject.activeSelf != show) child.gameObject.SetActive(show);
            }
            if (driver != null) driver.Paused = visible || (home != null && home.IsOpen);
        }

        void Build()
        {
            RectTransform bg = Child("Background", root);
            Stretch(bg);
            var image = bg.gameObject.AddComponent<Image>();
            image.color = Color.white;
            bg.gameObject.AddComponent<UiGradient>().Set(0, BackgroundTop, 1, BackgroundBottom);
            image.raycastTarget = true; // the game under the garage takes no touches

            RectTransform safe = Child("Safe", root);
            Stretch(safe);
            safe.gameObject.AddComponent<SafeAreaFitter>();

            var top = new Vector2(0.5f, 1);
            title = Label(safe, "Title", GarageScreen.Title, 36, Color.white, top, new Vector2(0, -56), new Vector2(220, 48));
            backButton = Pill(safe, "Back", "Back", new Vector2(0, 1), new Vector2(62, -56), new Vector2(96, 48), Grey, 20);
            backButton.onClick.AddListener(() => Close());
            balance = Label(safe, "Balance", "", 18, new Color32(0xff, 0xd8, 0x5a, 0xff), new Vector2(1, 1), new Vector2(-70, -56), new Vector2(120, 30));

            Image frame = Rounded(safe, "Preview Frame", new Color(0, 0, 0, 0.25f), 24);
            Place(frame.rectTransform, top, new Vector2(0, -226), new Vector2(272, 272));
            frame.raycastTarget = false;
            RectTransform pic = Child("Preview", frame.rectTransform);
            Place(pic, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(256, 256));
            previewImage = pic.gameObject.AddComponent<RawImage>();
            previewImage.raycastTarget = false;

            skinName = Label(safe, "Skin Name", "", 28, Color.white, top, new Vector2(0, -386), new Vector2(380, 38));
            statusLine = Label(safe, "Status", "", 16, Soft, top, new Vector2(0, -418), new Vector2(380, 24));
            actionButton = Pill(safe, "Action", GarageScreen.Use, top, new Vector2(0, -470), new Vector2(240, 60), Green, 24);
            actionButton.onClick.AddListener(() => Act());
            message = Label(safe, "Message", "", 15, Soft, top, new Vector2(0, -516), new Vector2(380, 40));

            cardGrid = Child("Cards", safe);
            Stretch(cardGrid);

            BuildDialog();
        }

        // A card per skin of the catalog, in its order: three to a row (built again if the catalog changed).
        void EnsureCards(IReadOnlyList<GarageCard> wanted)
        {
            bool same = cards.Count == wanted.Count;
            for (int i = 0; same && i < wanted.Count; i++) same = cards[i].Id == wanted[i].Id;
            if (same) return;
            foreach (CardParts c in cards)
                if (c.Button != null) Destroy(c.Button.gameObject);
            cards.Clear();
            for (int i = 0; i < wanted.Count; i++)
            {
                int col = i % 3, row = i / 3;
                cards.Add(BuildCard(cardGrid, wanted[i].Id, new Vector2((col - 1) * 132, -604 - row * 132)));
            }
        }

        CardParts BuildCard(RectTransform parent, string id, Vector2 center)
        {
            RectTransform rt = Child("Card " + id, parent);
            Place(rt, new Vector2(0.5f, 1), center, new Vector2(124, 122));
            Image body = Rounded(rt, "Body", CardBody, 18);
            Stretch(body.rectTransform);
            body.raycastTarget = true;
            var button = rt.gameObject.AddComponent<Button>();
            button.targetGraphic = body;
            button.onClick.AddListener(() => Select(id));
            Image badgeBody = Rounded(rt, "Badge Body", Grey, 10);
            Place(badgeBody.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -18), new Vector2(84, 22));
            badgeBody.raycastTarget = false;
            Text badge = Label(badgeBody.rectTransform, "Badge", "", 13, Color.white, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(84, 22));
            Text name = Label(rt, "Name", id, 16, Color.white, new Vector2(0.5f, 1), new Vector2(0, -50), new Vector2(118, 24));
            Text line = Label(rt, "Line", "", 12, Soft, new Vector2(0.5f, 1), new Vector2(0, -88), new Vector2(116, 40));
            return new CardParts { Id = id, Button = button, Body = body, Name = name, Badge = badge, BadgeBody = badgeBody, Line = line };
        }

        void BuildDialog()
        {
            dialog = Child("Purchase Dialog", root);
            Stretch(dialog);
            var dim = dialog.gameObject.AddComponent<Image>();
            dim.color = Dim;
            dim.raycastTarget = true; // nothing under the question takes a touch
            RectTransform card = Child("Card", dialog);
            Place(card, new Vector2(0.5f, 0.5f), new Vector2(0, 10), new Vector2(320, 210));
            Image body = Rounded(card, "Body", DialogCard, 22);
            Stretch(body.rectTransform);
            dialogTitle = Label(card, "Title", "", 24, Ink, new Vector2(0.5f, 1), new Vector2(0, -42), new Vector2(290, 36));
            dialogBody = Label(card, "Body Text", "", 16, new Color(Ink.r, Ink.g, Ink.b, 0.75f), new Vector2(0.5f, 1), new Vector2(0, -82), new Vector2(290, 40));
            cancelButton = Pill(card, "Cancel", GarageScreen.Cancel, new Vector2(0.5f, 0), new Vector2(-73, 52), new Vector2(130, 58), Grey, 22);
            cancelButton.onClick.AddListener(() => CancelPurchase());
            confirmButton = Pill(card, "Unlock", GarageScreen.UnlockWord, new Vector2(0.5f, 0), new Vector2(73, 52), new Vector2(130, 58), Orange, 22);
            confirmButton.onClick.AddListener(() => ConfirmPurchase());
            dialog.gameObject.SetActive(false);
        }
    }
}
