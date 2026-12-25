using System.Collections.Generic;
using CubeHaul.Gameplay.Achievements;
using CubeHaul.Gameplay.Grid;
using CubeHaul.Gameplay.Hud;
using CubeHaul.Presentation.Session;
using CubeHaul.UI.Hud;
using UnityEngine;
using UnityEngine.UI;
using static CubeHaul.UI.Menu.MenuWidgets;

namespace CubeHaul.UI.Menu
{
    /// <summary>
    /// The achievements on screen (Task 53, docs/ACHIEVEMENTS.md): a page over Home listing every one with how far it is,
    /// and a note at the top of the screen when a win unlocks one (several one after another; it takes no touch and does
    /// not move). Made at run time by <see cref="HomeView"/>, on its layer over the game, so a saved scene needs no change.
    /// </summary>
    public sealed class AchievementsView : MonoBehaviour
    {
        public const float ToastSeconds = 2.5f;

        static readonly Rgba BackgroundTop = Rgba.Of(PaletteColor.Parse("#3f5a7a"));
        static readonly Rgba BackgroundBottom = Rgba.Of(PaletteColor.Parse("#1f3149"));
        static readonly Color Grey = new Color32(0x7a, 0x84, 0x92, 0xff);
        static readonly Color Green = new Color32(0x5c, 0xc4, 0x64, 0xff);
        static readonly Color Gold = new Color32(0xff, 0xd8, 0x5a, 0xff);
        static readonly Color Soft = new Color(1, 1, 1, 0.8f);
        static readonly Color LockedBody = new Color(1, 1, 1, 0.1f);
        static readonly Color UnlockedBody = new Color(1, 1, 1, 0.26f);
        static readonly Color ToastBody = new Color32(0xfb, 0xf4, 0xe8, 0xff);
        static readonly Color Ink = new Color32(0x4a, 0x36, 0x24, 0xff);

        const float Top = 112, RowHeight = 92, RowStep = 100;

        /// <summary>One achievement's parts.</summary>
        public sealed class Row
        {
            public string Id;
            public Image Body, Fill;
            public Text Name, Description, State, Reward;
        }

        readonly List<Row> rows = new List<Row>();
        readonly Queue<AchievementUnlock> waiting = new Queue<AchievementUnlock>();
        GameSessionDriver driver;
        RectTransform page, list, toast;
        Text summary, toastTitle, toastLine;
        Button backButton;
        ScrollRect scroll;
        float toastUntil;

        public bool IsOpen => page != null && page.gameObject.activeSelf;
        public IReadOnlyList<Row> Rows => rows;
        public Text Summary => summary;
        public Button BackButton => backButton;
        public ScrollRect Scroll => scroll;
        public bool ToastShowing => toast != null && toast.gameObject.activeSelf;
        public Text ToastTitle => toastTitle;
        public Text ToastLine => toastLine;

        internal static AchievementsView Build(RectTransform parent)
        {
            RectTransform rt = Child("Achievements", parent);
            Stretch(rt);
            var view = rt.gameObject.AddComponent<AchievementsView>();
            view.BuildPage(rt);
            view.BuildToast(rt);
            return view;
        }

        /// <summary>Listens to this driver's unlocks; null: to none.</summary>
        internal void Bind(GameSessionDriver gameDriver)
        {
            if (driver == gameDriver) return;
            if (driver != null) driver.AchievementsUnlocked -= OnUnlocked;
            driver = gameDriver;
            if (driver != null) driver.AchievementsUnlocked += OnUnlocked;
        }

        void OnDestroy() => Bind(null);

        /// <summary>Opens the page on the progress as it is now. False without achievements.</summary>
        public bool Open()
        {
            if (driver == null || driver.Achievements == null) return false;
            Refresh();
            scroll.verticalNormalizedPosition = 1;
            page.gameObject.SetActive(true);
            return true;
        }

        public bool Close()
        {
            if (!IsOpen) return false;
            page.gameObject.SetActive(false);
            return true;
        }

        void Refresh()
        {
            AchievementService service = driver.Achievements;
            IReadOnlyList<AchievementCard> cards = service.Cards(driver.AchievementFacts);
            while (rows.Count < cards.Count) rows.Add(BuildRow(rows.Count));
            for (int i = 0; i < rows.Count; i++) rows[i].Body.transform.parent.gameObject.SetActive(i < cards.Count);
            list.sizeDelta = new Vector2(0, cards.Count * RowStep + 12);
            summary.text = AchievementTexts.Summary(service.UnlockedCount, service.Catalog.Count);
            for (int i = 0; i < cards.Count; i++)
            {
                AchievementCard card = cards[i];
                Row row = rows[i];
                row.Id = card.Definition.Id;
                row.Name.text = card.Definition.Name;
                row.Description.text = card.Definition.Text;
                row.State.text = card.StateLine;
                row.State.color = card.IsUnlocked ? Gold : Soft;
                row.Reward.text = card.RewardLine;
                row.Body.color = card.IsUnlocked ? UnlockedBody : LockedBody;
                row.Fill.color = card.IsUnlocked ? Gold : Green;
                row.Fill.rectTransform.anchorMax = new Vector2(card.Fraction, 1);
                row.Fill.gameObject.SetActive(card.Have > 0);
            }
        }

        void OnUnlocked(IReadOnlyList<AchievementUnlock> unlocked)
        {
            foreach (AchievementUnlock u in unlocked) waiting.Enqueue(u);
            if (!ToastShowing) NextToast();
        }

        void NextToast()
        {
            bool any = waiting.Count > 0;
            if (any)
            {
                toastLine.text = AchievementTexts.ToastLine(waiting.Dequeue());
                toastUntil = Time.unscaledTime + ToastSeconds;
            }
            toast.gameObject.SetActive(any);
        }

        void Update()
        {
            if (ToastShowing && Time.unscaledTime >= toastUntil) NextToast();
        }

        void BuildPage(RectTransform parent)
        {
            page = Child("Page", parent);
            Stretch(page);
            var image = page.gameObject.AddComponent<Image>();
            image.color = Color.white;
            image.raycastTarget = true; // Home under it takes no touches
            page.gameObject.AddComponent<UiGradient>().Set(0, BackgroundTop, 1, BackgroundBottom);
            RectTransform safe = Child("Safe", page);
            Stretch(safe);
            safe.gameObject.AddComponent<SafeAreaFitter>();
            var top = new Vector2(0.5f, 1);
            backButton = Pill(safe, "Back", "Back", new Vector2(0, 1), new Vector2(62, -56), new Vector2(96, 48), Grey, 20);
            backButton.onClick.AddListener(() => Close());
            Label(safe, "Title", AchievementTexts.Title, 28, Color.white, top, new Vector2(48, -46), new Vector2(250, 40));
            summary = Label(safe, "Summary", "", 16, Soft, top, new Vector2(48, -76), new Vector2(250, 24));

            RectTransform viewport = Child("Scroll", safe);
            Stretch(viewport);
            viewport.offsetMax = new Vector2(0, -Top);
            var catcher = viewport.gameObject.AddComponent<Image>();
            catcher.color = new Color(1, 1, 1, 0);
            catcher.raycastTarget = true; // a drag between the rows still scrolls
            viewport.gameObject.AddComponent<RectMask2D>();
            list = Child("List", viewport);
            list.anchorMin = new Vector2(0, 1);
            list.anchorMax = new Vector2(1, 1);
            list.pivot = new Vector2(0.5f, 1);
            list.anchoredPosition = Vector2.zero;
            scroll = viewport.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = viewport;
            scroll.content = list;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 30;
            page.gameObject.SetActive(false);
        }

        Row BuildRow(int index)
        {
            RectTransform rt = Child("Row " + (index + 1), list);
            Place(rt, new Vector2(0.5f, 1), new Vector2(0, -RowHeight / 2 - index * RowStep), new Vector2(388, RowHeight));
            var row = new Row { Body = Rounded(rt, "Body", LockedBody, 18) };
            Stretch(row.Body.rectTransform);
            row.Body.raycastTarget = false;
            var left = new Vector2(0, 1);
            var right = new Vector2(1, 1);
            row.Name = Label(rt, "Name", "", 19, Color.white, left, new Vector2(136, -20), new Vector2(240, 26));
            row.Description = Label(rt, "Description", "", 14, Soft, left, new Vector2(196, -44), new Vector2(360, 20));
            row.Name.alignment = row.Description.alignment = TextAnchor.MiddleLeft;
            row.Reward = Label(rt, "Reward", "", 15, Gold, right, new Vector2(-76, -20), new Vector2(120, 22));
            row.State = Label(rt, "State", "", 15, Soft, right, new Vector2(-76, -72), new Vector2(120, 22));
            row.Reward.alignment = row.State.alignment = TextAnchor.MiddleRight;
            Image track = Rounded(rt, "Track", new Color(0, 0, 0, 0.3f), 6);
            Place(track.rectTransform, left, new Vector2(126, -72), new Vector2(220, 12));
            track.raycastTarget = false;
            row.Fill = Rounded(track.rectTransform, "Fill", Green, 6);
            row.Fill.rectTransform.anchorMin = Vector2.zero;
            row.Fill.rectTransform.offsetMin = row.Fill.rectTransform.offsetMax = Vector2.zero;
            row.Fill.raycastTarget = false;
            return row;
        }

        void BuildToast(RectTransform parent)
        {
            RectTransform safe = Child("Toast Safe", parent);
            Stretch(safe);
            safe.gameObject.AddComponent<SafeAreaFitter>();
            toast = Child("Toast", safe);
            Place(toast, new Vector2(0.5f, 1), new Vector2(0, -46), new Vector2(340, 68));
            Image body = Rounded(toast, "Body", ToastBody, 20);
            Stretch(body.rectTransform);
            body.raycastTarget = false;
            var middle = new Vector2(0.5f, 0.5f);
            toastTitle = Label(toast, "Title", AchievementTexts.ToastTitle, 15, new Color(Ink.r, Ink.g, Ink.b, 0.75f), middle, new Vector2(0, 15), new Vector2(320, 22));
            toastLine = Label(toast, "Line", "", 20, Ink, middle, new Vector2(0, -11), new Vector2(320, 28));
            toast.gameObject.SetActive(false);
        }
    }
}
