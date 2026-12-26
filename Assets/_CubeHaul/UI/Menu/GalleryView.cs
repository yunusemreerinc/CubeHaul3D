using System.Collections.Generic;
using CubeHaul.Gameplay.Gallery;
using CubeHaul.Gameplay.Grid;
using CubeHaul.Gameplay.Hud;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Levels;
using CubeHaul.Presentation.Session;
using CubeHaul.UI.Hud;
using UnityEngine;
using UnityEngine.UI;
using static CubeHaul.UI.Menu.MenuWidgets;

namespace CubeHaul.UI.Menu
{
    /// <summary>
    /// The gallery of finished pictures (Task 57, docs/GALLERY.md), over Home: every theme's count, the pictures with their
    /// best stars, the ones still to win as placeholders, and an opened picture with Replay. It only reads the progress.
    /// Few cards exist however many levels there are: they are reused as the list scrolls (<see cref="GalleryGrid"/>),
    /// their pictures are made a few a frame once and kept in a small cache (<see cref="PictureCache{T}"/>). Closing the
    /// page frees the cards and the pictures. Made at run time by <see cref="HomeView"/>, so a saved scene needs no change.
    /// </summary>
    public sealed class GalleryView : MonoBehaviour
    {
        /// <summary>The most pictures kept at a time: more than the cards on any screen, a few of each list scrolled past.</summary>
        public const int CachedPictures = 48;
        /// <summary>The most pictures made in a frame.</summary>
        public const int PicturesPerFrame = 4;

        const int MinColumns = 3, MaxColumns = 5;
        const float CardWidth = 120, CardHeight = 160, Gap = 8, Lead = 6, PictureSize = 94, OpenedSize = 260;

        static readonly Rgba BackgroundTop = Rgba.Of(PaletteColor.Parse("#3f5a7a"));
        static readonly Rgba BackgroundBottom = Rgba.Of(PaletteColor.Parse("#1f3149"));
        static readonly Color Grey = new Color32(0x7a, 0x84, 0x92, 0xff);
        static readonly Color Green = new Color32(0x3f, 0x9e, 0x48, 0xff);
        static readonly Color Chosen = new Color32(0x5f, 0x7f, 0x2c, 0xff);
        static readonly Color Chip = new Color(1, 1, 1, 0.16f);
        static readonly Color Dim = new Color(0.08f, 0.1f, 0.16f, 0.72f);
        static readonly Color Paper = new Color32(0xfb, 0xf4, 0xe8, 0xff);
        static readonly Color Ink = new Color32(0x4a, 0x36, 0x24, 0xff);
        static readonly Color Soft = new Color(1, 1, 1, 0.8f);

        /// <summary>One card on screen; it shows another picture when the list scrolls.</summary>
        public sealed class Card
        {
            /// <summary>Its place in <see cref="Listed"/>, or -1 while it shows nothing.</summary>
            public int Shown { get; internal set; } = -1;
            public GalleryEntry Entry { get; internal set; }
            public Button Button { get; internal set; }
            /// <summary>The picture; its texture is null while it is not collected or not made yet.</summary>
            public RawImage Picture { get; internal set; }
            public Text Name { get; internal set; }
            public StarRow Stars { get; internal set; }
            /// <summary>The "?" of a picture not collected.</summary>
            public Text Mark { get; internal set; }
            public GameObject Lock { get; internal set; }
            internal RectTransform Root;
            internal Image Body, Frame;
            /// <summary>The picture it holds in the cache.</summary>
            internal string Key;
            internal bool Waiting;
        }

        /// <summary>A theme to choose; -1 is all of them.</summary>
        public sealed class ThemeChip
        {
            public int Theme { get; internal set; }
            public Button Button { get; internal set; }
            public Text Count { get; internal set; }
        }

        HomeView home;
        RectTransform page, safe, strip, viewport, list, opened;
        ScrollRect scroll, themeScroll;
        Text summary, empty, openedName, openedPlace, openedStarsLine;
        StarRow openedStars;
        RawImage openedPicture;
        Button backButton, closeButton, replayButton;
        readonly Button[] filters = new Button[3];
        readonly List<ThemeChip> chips = new List<ThemeChip>();
        readonly List<Card> cards = new List<Card>();
        readonly List<GalleryEntry> listed = new List<GalleryEntry>();
        GalleryModel model;
        GalleryGrid grid = new GalleryGrid(0, MinColumns, CardHeight + Gap);
        PictureCache<Texture2D> pictures;
        GalleryEntry openedEntry;
        string openedKey;
        Vector2 viewSize;
        bool waiting;

        public bool IsOpen => page != null && page.gameObject.activeSelf;
        /// <summary>What the page was opened on; null while it is closed.</summary>
        public GalleryModel Model => model;
        /// <summary>The theme listed (index into the model's themes), or -1 for all.</summary>
        public int Theme { get; private set; } = -1;
        public GalleryFilter Filter { get; private set; }
        /// <summary>The pictures listed, by theme and filter.</summary>
        public IReadOnlyList<GalleryEntry> Listed => listed;
        /// <summary>The cards that exist: as many as fill the screen, not one a picture.</summary>
        public IReadOnlyList<Card> Cards => cards;
        public IReadOnlyList<ThemeChip> ThemeChips => chips;
        public Button FilterButton(GalleryFilter filter) => filters[(int)filter];
        public ScrollRect Scroll => scroll;
        public Text Summary => summary;
        /// <summary>What an empty list says.</summary>
        public Text Empty => empty;
        public Button BackButton => backButton;
        /// <summary>Pictures held now, and made since the game started.</summary>
        public int PicturesHeld => pictures != null ? pictures.Count : 0;
        public int PicturesMade => pictures != null ? pictures.Created : 0;

        /// <summary>A picture is opened over the list.</summary>
        public bool CardOpen => opened != null && opened.gameObject.activeSelf;
        public GalleryEntry OpenedEntry => openedEntry;
        public RawImage OpenedPicture => openedPicture;
        public Text OpenedName => openedName;
        public Text OpenedPlace => openedPlace;
        public StarRow OpenedStars => openedStars;
        public Text OpenedStarsLine => openedStarsLine;
        public Button ReplayButton => replayButton;
        public Button CloseCardButton => closeButton;

        internal static GalleryView Build(RectTransform parent, HomeView home)
        {
            RectTransform rt = Child("Gallery", parent);
            Stretch(rt);
            var view = rt.gameObject.AddComponent<GalleryView>();
            view.home = home;
            view.pictures = new PictureCache<Texture2D>(CachedPictures, view.MakePicture, Free);
            view.BuildPage(rt);
            return view;
        }

        /// <summary>Opens the page on the progress as it is now, every theme listed. False without levels.</summary>
        public bool Open()
        {
            if (IsOpen) return false;
            GameSessionDriver driver = home.Driver;
            GalleryModel read = GalleryModel.From(driver != null ? driver.Catalog : null);
            if (read.Total == 0) return false;
            model = read;
            page.gameObject.SetActive(true);
            BuildThemes();
            Theme = -1;
            Filter = GalleryFilter.All;
            Relist();
            return true;
        }

        /// <summary>Closes the page: its cards and every picture are freed.</summary>
        public bool Close()
        {
            if (!IsOpen) return false;
            CloseCard();
            ReleaseAll();
            foreach (ThemeChip chip in chips) Destroy(chip.Button.gameObject);
            chips.Clear();
            listed.Clear();
            model = null;
            page.gameObject.SetActive(false);
            return true;
        }

        void OnDestroy()
        {
            if (pictures != null) pictures.Clear();
        }

        /// <summary>Lists one theme (-1: all). False for a theme that does not exist, or the one listed.</summary>
        public bool ChooseTheme(int theme)
        {
            if (!IsOpen || CardOpen || theme == Theme || theme < -1 || theme >= model.Themes.Count) return false;
            Theme = theme;
            Relist();
            return true;
        }

        public bool ChooseFilter(GalleryFilter filter)
        {
            if (!IsOpen || CardOpen || filter == Filter) return false;
            Filter = filter;
            Relist();
            return true;
        }

        /// <summary>A card's tap: a collected picture opens; one not collected does nothing.</summary>
        public bool OpenCard(int listIndex)
        {
            if (!IsOpen || CardOpen || listIndex < 0 || listIndex >= listed.Count || !listed[listIndex].IsCollected) return false;
            openedEntry = listed[listIndex];
            openedKey = openedEntry.LevelId;
            Show(openedPicture, pictures.Take(openedKey), OpenedSize);
            openedName.text = GalleryTexts.CardTitle(openedEntry);
            openedPlace.text = GalleryTexts.Place(model, openedEntry);
            openedStars.Show(openedEntry.BestStars);
            openedStarsLine.text = GalleryTexts.StarsLine(openedEntry);
            opened.gameObject.SetActive(true);
            return true;
        }

        public bool CloseCard()
        {
            if (!CardOpen) return false;
            opened.gameObject.SetActive(false);
            openedPicture.texture = null;
            pictures.Return(openedKey);
            openedKey = null;
            openedEntry = default;
            return true;
        }

        /// <summary>
        /// Replay: the opened picture's level as its tile in the theme menu opens it: its difficulties when it has them, else
        /// its start screen. So what is open and what a win pays stay as they are there. False, the gallery staying open,
        /// when no card is open or the level cannot be played.
        /// </summary>
        public bool Replay()
        {
            if (!CardOpen) return false;
            GameSessionDriver driver = home.Driver;
            LevelCatalog catalog = driver.Catalog;
            int level = openedEntry.Level, start = catalog.TierStart(level);
            if (!catalog.IsUnlocked(start)) return false;
            home.Hide(); // closes the gallery too
            if (home.Menu != null && home.Menu.ShowTiers(level)) return true;
            if (driver.OpenLevel(start, true)) return true;
            home.Show();
            return false;
        }

        // ---- The list ----

        void Relist()
        {
            model.List(Theme, Filter, listed);
            bool all = Theme < 0;
            GalleryTheme one = all ? default : model.Themes[Theme];
            summary.text = all ? GalleryTexts.Summary(model.Collected, model.Total, model.Stars, model.MaxStars)
                : GalleryTexts.Summary(one.Collected, one.Total, one.Stars, one.MaxStars);
            empty.text = GalleryTexts.Empty(Filter, listed.Count);
            foreach (ThemeChip chip in chips) chip.Button.targetGraphic.color = chip.Theme == Theme ? Chosen : Chip;
            for (int f = 0; f < filters.Length; f++) filters[f].targetGraphic.color = f == (int)Filter ? Chosen : Chip;
            foreach (Card card in cards) Unbind(card);
            Measure();
            scroll.velocity = Vector2.zero;
            list.anchoredPosition = Vector2.zero;
            Fill();
        }

        /// <summary>The grid for the page's size, and the cards that fill it.</summary>
        void Measure()
        {
            viewSize = viewport.rect.size;
            int columns = GalleryGrid.ColumnsFor(viewSize.x, CardWidth + Gap, MinColumns, MaxColumns);
            grid = new GalleryGrid(listed.Count, columns, CardHeight + Gap, Lead);
            list.sizeDelta = new Vector2(0, (float)grid.Height);
            int need = grid.PoolSize(viewSize.y);
            while (cards.Count < need) cards.Add(BuildCard());
        }

        void Fill()
        {
            if (cards.Count == 0) return;
            grid.Window(list.anchoredPosition.y, viewSize.y, out int first, out int end);
            foreach (Card card in cards)
                if (card.Shown >= 0 && (card.Shown < first || card.Shown >= end)) Unbind(card);
            for (int i = first; i < end; i++)
            {
                Card card = cards[i % cards.Count];
                if (card.Shown != i) Bind(card, i);
            }
        }

        void Bind(Card card, int index)
        {
            Unbind(card);
            GalleryEntry entry = listed[index];
            card.Shown = index;
            card.Entry = entry;
            int column = index % grid.Columns, row = index / grid.Columns;
            card.Root.anchoredPosition = new Vector2((column - (grid.Columns - 1) / 2f) * (CardWidth + Gap), -(Lead + row * (CardHeight + Gap) + CardHeight / 2));
            card.Name.text = GalleryTexts.CardTitle(entry);
            card.Name.color = entry.IsCollected ? Color.white : Soft;
            card.Body.color = entry.IsCollected ? new Color(1, 1, 1, 0.2f) : new Color(0, 0, 0, 0.2f);
            card.Frame.color = entry.IsCollected ? new Color(1, 1, 1, 0.92f) : new Color(0, 0, 0, 0.2f);
            card.Button.interactable = entry.IsCollected;
            card.Mark.gameObject.SetActive(!entry.IsCollected && !entry.IsLocked);
            card.Lock.SetActive(entry.IsLocked);
            card.Stars.gameObject.SetActive(entry.IsCollected);
            card.Stars.Show(entry.BestStars);
            if (entry.IsCollected)
            {
                Texture2D ready = pictures.TryTake(entry.LevelId);
                if (ready != null)
                {
                    card.Key = entry.LevelId;
                    Show(card.Picture, ready, PictureSize);
                }
                else card.Waiting = waiting = true;
            }
            card.Root.gameObject.SetActive(true);
        }

        void Unbind(Card card)
        {
            if (card.Shown < 0) return;
            card.Shown = -1;
            card.Entry = default;
            card.Waiting = false;
            Show(card.Picture, null, PictureSize);
            pictures.Return(card.Key);
            card.Key = null;
            card.Root.gameObject.SetActive(false);
        }

        void ReleaseAll()
        {
            foreach (Card card in cards)
            {
                Unbind(card);
                Destroy(card.Root.gameObject);
            }
            cards.Clear();
            pictures.Clear();
            waiting = false;
        }

        void Update()
        {
            if (!IsOpen) return;
            if (viewport.rect.size != viewSize) // the first layout, or the screen turned
            {
                foreach (Card card in cards) Unbind(card);
                Measure();
                Fill();
            }
            if (waiting) MakeWaiting();
        }

        /// <summary>The next pictures the cards on screen wait for, from the top. A card scrolled away waits for none.</summary>
        void MakeWaiting()
        {
            int room = PicturesPerFrame;
            waiting = false;
            grid.Window(list.anchoredPosition.y, viewSize.y, out int first, out int end);
            for (int i = first; i < end; i++)
            {
                Card card = cards[i % cards.Count];
                if (!card.Waiting) continue;
                if (room-- == 0)
                {
                    waiting = true;
                    return;
                }
                card.Waiting = false;
                Texture2D picture = pictures.Take(card.Entry.LevelId);
                if (picture == null) continue;
                card.Key = card.Entry.LevelId;
                Show(card.Picture, picture, PictureSize);
            }
        }

        Texture2D MakePicture(string levelId)
        {
            LevelRepository levels = home.Driver != null ? home.Driver.Levels : null;
            return levels != null && levels.TryGet(levelId, out LevelDefinition level) ? ThemeMenuView.Thumbnail(level.Picture) : null;
        }

        static void Free(Texture2D picture)
        {
            if (picture != null) Destroy(picture);
        }

        /// <summary>The picture in a square of this size, its proportions kept; nothing for null.</summary>
        static void Show(RawImage image, Texture2D picture, float size)
        {
            image.texture = picture;
            image.enabled = picture != null;
            if (picture == null) return;
            float aspect = (float)picture.width / picture.height;
            image.rectTransform.sizeDelta = aspect >= 1 ? new Vector2(size, size / aspect) : new Vector2(size * aspect, size);
        }

        // ---- Building ----

        void BuildPage(RectTransform parent)
        {
            page = Child("Page", parent);
            Stretch(page);
            var image = page.gameObject.AddComponent<Image>();
            image.color = Color.white;
            image.raycastTarget = true; // Home under it takes no touches
            page.gameObject.AddComponent<UiGradient>().Set(0, BackgroundTop, 1, BackgroundBottom);
            safe = Child("Safe", page);
            Stretch(safe);
            safe.gameObject.AddComponent<SafeAreaFitter>();
            var top = new Vector2(0.5f, 1);
            backButton = Pill(safe, "Back", "Back", new Vector2(0, 1), new Vector2(62, -56), new Vector2(96, 48), Grey, 20);
            backButton.onClick.AddListener(() => Close());
            Label(safe, "Title", GalleryTexts.Title, 28, Color.white, top, new Vector2(48, -44), new Vector2(280, 40));
            summary = Label(safe, "Summary", "", 15, Soft, top, new Vector2(48, -74), new Vector2(290, 24));

            // The themes side by side; more than fit scroll sideways.
            themeScroll = BuildScroll("Themes", out strip, out _);
            strip.anchorMin = new Vector2(0, 1);
            strip.offsetMin = new Vector2(0, -152);
            strip.offsetMax = new Vector2(0, -96);
            RectTransform row = themeScroll.content;
            row.anchorMin = Vector2.zero;
            row.anchorMax = new Vector2(0, 1);
            row.pivot = new Vector2(0, 0.5f);
            themeScroll.horizontal = true;
            themeScroll.vertical = false;

            for (int f = 0; f < filters.Length; f++)
            {
                var filter = (GalleryFilter)f;
                filters[f] = Pill(safe, "Filter " + filter, GalleryTexts.FilterName(filter), top, new Vector2((f - 1) * 130, -180), new Vector2(122, 42), Chip, 17);
                filters[f].onClick.AddListener(() => ChooseFilter(filter));
            }

            scroll = BuildScroll("Pictures", out viewport, out list);
            scroll.vertical = true;
            scroll.horizontal = false;
            scroll.onValueChanged.AddListener(_ => { if (IsOpen) Fill(); });
            empty = Label(viewport, "Empty", "", 18, Soft, new Vector2(0.5f, 0.5f), new Vector2(0, 60), new Vector2(340, 80));
            BuildOpened();
            page.gameObject.SetActive(false);
        }

        ScrollRect BuildScroll(string name, out RectTransform view, out RectTransform content)
        {
            view = Child(name, safe);
            Stretch(view);
            var catcher = view.gameObject.AddComponent<Image>();
            catcher.color = new Color(1, 1, 1, 0);
            catcher.raycastTarget = true; // a drag between the cards still scrolls
            view.gameObject.AddComponent<RectMask2D>();
            content = Child("List", view);
            content.anchorMin = new Vector2(0, 1);
            content.anchorMax = new Vector2(1, 1);
            content.pivot = new Vector2(0.5f, 1);
            content.anchoredPosition = Vector2.zero;
            content.sizeDelta = Vector2.zero;
            var s = view.gameObject.AddComponent<ScrollRect>();
            s.viewport = view;
            s.content = content;
            s.movementType = ScrollRect.MovementType.Clamped;
            s.scrollSensitivity = 30;
            return s;
        }

        /// <summary>The theme chips; without themes the filters and the list move up into their place.</summary>
        void BuildThemes()
        {
            bool has = model.HasThemes;
            strip.gameObject.SetActive(has);
            foreach (Button filter in filters)
            {
                var rt = (RectTransform)filter.transform;
                rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, has ? -180 : -120);
            }
            viewport.offsetMax = new Vector2(0, has ? -208 : -148);
            if (!has) return;
            const float width = 104, gap = 6;
            for (int t = -1; t < model.Themes.Count; t++)
            {
                int theme = t;
                bool all = t < 0;
                Button button = Pill(themeScroll.content, all ? "All" : model.Themes[t].ThemeId, all ? GalleryTexts.AllThemes : model.Themes[t].Name, new Vector2(0, 0.5f),
                    new Vector2(12 + (t + 1) * (width + gap) + width / 2, 0), new Vector2(width, 50), Chip, 16);
                ((RectTransform)LabelOf(button).transform).anchoredPosition = new Vector2(0, 9);
                Fit(LabelOf(button), new Vector2(width - 12, 24), 10);
                button.onClick.AddListener(() => ChooseTheme(theme));
                string count = all ? GalleryTexts.Count(model.Collected, model.Total) : GalleryTexts.Count(model.Themes[t].Collected, model.Themes[t].Total);
                chips.Add(new ThemeChip
                {
                    Theme = t, Button = button,
                    Count = Label((RectTransform)button.transform, "Count", count, 13, Color.white, new Vector2(0.5f, 0.5f), new Vector2(0, -12), new Vector2(width, 18)),
                });
            }
            themeScroll.content.sizeDelta = new Vector2(24 - gap + chips.Count * (width + gap), 0);
            themeScroll.content.anchoredPosition = Vector2.zero;
        }

        Card BuildCard()
        {
            var card = new Card { Root = Child("Card " + (cards.Count + 1), list) };
            Place(card.Root, new Vector2(0.5f, 1), Vector2.zero, new Vector2(CardWidth, CardHeight));
            card.Body = Rounded(card.Root, "Body", Color.white, 16);
            Stretch(card.Body.rectTransform);
            card.Body.raycastTarget = true;
            card.Button = card.Root.gameObject.AddComponent<Button>();
            card.Button.targetGraphic = card.Body;
            card.Button.transition = Selectable.Transition.None; // a placeholder is not greyed out again
            card.Button.onClick.AddListener(() => OpenCard(card.Shown));
            var top = new Vector2(0.5f, 1);
            card.Frame = Rounded(card.Root, "Frame", Color.white, 12);
            Place(card.Frame.rectTransform, top, new Vector2(0, -58), new Vector2(104, 104));
            card.Frame.raycastTarget = false;
            card.Picture = Picture(card.Frame.rectTransform);
            card.Mark = Label(card.Frame.rectTransform, "Mark", GalleryTexts.Unknown, 46, new Color(1, 1, 1, 0.45f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(80, 60));
            card.Lock = ThemeMenuView.LockIcon(card.Frame.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero);
            card.Name = Label(card.Root, "Name", "", 13, Color.white, top, new Vector2(0, -125), new Vector2(112, 28));
            Fit(card.Name, new Vector2(112, 28), 9);
            card.Stars = StarRow.Build(card.Root, "Stars", top, new Vector2(0, -148), 15, 2);
            card.Root.gameObject.SetActive(false);
            return card;
        }

        void BuildOpened()
        {
            opened = Child("Opened", page);
            Stretch(opened);
            var dim = opened.gameObject.AddComponent<Image>();
            dim.color = Dim;
            dim.raycastTarget = true; // nothing under the picture takes a touch
            RectTransform card = Child("Card", opened);
            var middle = new Vector2(0.5f, 0.5f);
            Place(card, middle, Vector2.zero, new Vector2(340, 520));
            Stretch(Rounded(card, "Body", Paper, 24).rectTransform);
            var top = new Vector2(0.5f, 1);
            Image frame = Rounded(card, "Frame", new Color32(0x8a, 0x6a, 0x48, 0xff), 14);
            Place(frame.rectTransform, top, new Vector2(0, -160), new Vector2(284, 284));
            Image mount = Rounded(frame.rectTransform, "Mount", Color.white, 10);
            Place(mount.rectTransform, middle, Vector2.zero, new Vector2(270, 270));
            openedPicture = Picture(mount.rectTransform);
            openedName = Label(card, "Name", "", 25, Ink, top, new Vector2(0, -326), new Vector2(312, 34));
            Fit(openedName, new Vector2(312, 34), 14);
            openedPlace = Label(card, "Place", "", 16, new Color(Ink.r, Ink.g, Ink.b, 0.8f), top, new Vector2(0, -354), new Vector2(312, 24));
            openedStars = StarRow.Build(card, "Stars", top, new Vector2(0, -388), 34, 6);
            openedStarsLine = Label(card, "Stars Line", "", 15, new Color(Ink.r, Ink.g, Ink.b, 0.8f), top, new Vector2(0, -420), new Vector2(312, 22));
            var bottom = new Vector2(0.5f, 0);
            closeButton = Pill(card, "Close", "Close", bottom, new Vector2(-79, 46), new Vector2(142, 58), Grey, 22);
            closeButton.onClick.AddListener(() => CloseCard());
            replayButton = Pill(card, "Replay", GalleryTexts.Replay, bottom, new Vector2(79, 46), new Vector2(142, 58), Green, 24);
            replayButton.onClick.AddListener(() => Replay());
            opened.gameObject.SetActive(false);
        }

        static RawImage Picture(RectTransform parent)
        {
            RectTransform rt = Child("Picture", parent);
            Place(rt, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            var raw = rt.gameObject.AddComponent<RawImage>();
            raw.raycastTarget = false;
            raw.enabled = false;
            return raw;
        }

        /// <summary>A long name gets smaller instead of leaving its box.</summary>
        static void Fit(Text text, Vector2 box, int smallest)
        {
            text.rectTransform.sizeDelta = box;
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = smallest;
            text.resizeTextMaxSize = text.fontSize;
            text.verticalOverflow = VerticalWrapMode.Truncate;
        }
    }
}
