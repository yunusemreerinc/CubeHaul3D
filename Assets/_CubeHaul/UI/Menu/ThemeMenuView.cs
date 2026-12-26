using System;
using System.Collections.Generic;
using CubeHaul.Gameplay.Grid;
using CubeHaul.Gameplay.Hud;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Gameplay.Themes;
using CubeHaul.Levels;
using CubeHaul.Presentation.Session;
using CubeHaul.UI.Hud;
using UnityEngine;
using UnityEngine.UI;

namespace CubeHaul.UI.Menu
{
    /// <summary>Which page of the theme menu is showing.</summary>
    public enum MenuPage
    {
        Closed,
        /// <summary>The five theme cards.</summary>
        Themes,
        /// <summary>One theme's levels.</summary>
        Levels,
        /// <summary>One level's four difficulties (docs/DIFFICULTY.md).</summary>
        Difficulties,
    }

    /// <summary>
    /// The theme menu (Task 20, docs/THEMES.md): a card per theme (its cover picture, name, progress, locked or not) and,
    /// for an open theme, its levels (picture, number, completed, locked). Built from the driver's <see cref="LevelCatalog"/>
    /// every time a page opens, so it always shows the saved progress. Choosing an open level plays it through
    /// <see cref="GameSessionDriver.OpenLevel(int, bool)"/>; a locked theme or level, or an index that does not exist,
    /// does nothing. While the menu is open the game is paused.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class ThemeMenuView : MonoBehaviour
    {
        /// <summary>A theme card as built (tests).</summary>
        public sealed class ThemeCard
        {
            public int Theme;
            public Button Button;
            public bool Locked;
            public Text Name, Progress, Hint;
            public RawImage Cover;
            public Image Fill;
        }

        /// <summary>A level tile as built (tests).</summary>
        public sealed class LevelTile
        {
            public int Level;
            public Button Button;
            public bool Locked, Completed;
            public Text Number;
            public RawImage Picture;
            public GameObject Badge, Lock;
            /// <summary>The difficulties won (dots under the number), 0 to 4; -1 for a level without difficulties.</summary>
            public int TiersDone = -1;
            /// <summary>Best stars (Task 36): the best of the level's difficulties; 0 not won.</summary>
            public int BestStars;
            /// <summary>Won before stars were measured: the 1 star shown stands in for a play not measured.</summary>
            public bool LegacyStars;
            /// <summary>The stars under the picture, or null (not won).</summary>
            public StarRow Stars;
        }

        /// <summary>One of a level's four difficulties on its page.</summary>
        public sealed class TierButton
        {
            public int Tier, Level;
            public Button Button;
            public bool Locked, Completed;
            public Text Label;
            /// <summary>Best stars of this difficulty (Task 36); 0 not won.</summary>
            public int BestStars;
            public StarRow Stars;
        }

        [SerializeField] GameSessionDriver driver;
        [SerializeField, Tooltip("Open on the theme cards when the game starts (the game scene). Off: closed (tests, tools).")]
        bool showOnStart;
        [SerializeField, Tooltip("The bottom bar's Themes button: opens the theme cards.")]
        Button openButton;
        [SerializeField, Tooltip("The main menu (Task 30): the theme cards' back button leads to it. None: no back button there.")]
        HomeView home;

        // A slate blue, deeper towards the bottom, so the bright cards stand out; white lettering on it.
        static readonly Rgba BackgroundTop = Rgba.Of(PaletteColor.Parse("#3f5a7a"));
        static readonly Rgba BackgroundBottom = Rgba.Of(PaletteColor.Parse("#1f3149"));
        static readonly Color Ink = new Color32(0xff, 0xff, 0xff, 0xff);
        static readonly PaletteColor LockedTile = PaletteColor.Parse("#b9b2a8");
        static readonly PaletteColor Done = PaletteColor.Parse("#3bb273");

        readonly List<ThemeCard> cards = new List<ThemeCard>();
        readonly List<LevelTile> tiles = new List<LevelTile>();
        readonly Dictionary<string, Texture2D> pictures = new Dictionary<string, Texture2D>();
        RectTransform root, page;
        Text title;
        Button back, close, settingsButton;
        ScrollRect levelScroll;

        public MenuPage Page { get; private set; } = MenuPage.Closed;
        /// <summary>The theme whose levels are showing, or -1.</summary>
        public int ShownTheme { get; private set; } = -1;
        public bool IsOpen => Page != MenuPage.Closed;
        public IReadOnlyList<ThemeCard> Cards => cards;
        public IReadOnlyList<LevelTile> Tiles => tiles;
        public Text Title => title;
        public Button BackButton => back;
        public Button CloseButton => close;
        /// <summary>Opens the settings (Task 23): on the themes page, where the back button is on a theme's page.</summary>
        public Button SettingsButton => settingsButton;
        /// <summary>The difficulties shown (on a level's page), Easy first.</summary>
        public IReadOnlyList<TierButton> TierButtons => tierButtons;
        /// <summary>The level whose difficulties are shown, or -1.</summary>
        public int ShownLevel { get; private set; } = -1;
        readonly List<TierButton> tierButtons = new List<TierButton>();
        /// <summary>The scroll view of a theme's levels (null on the themes page).</summary>
        public ScrollRect LevelScroll => Page == MenuPage.Levels ? levelScroll : null;
        public GameSessionDriver Driver => driver;

        public bool ShowOnStart
        {
            get => showOnStart;
            set => showOnStart = value;
        }

        public Button OpenButton => openButton;

        /// <summary>The main menu the theme cards go back to (Task 30, docs/NAVIGATION.md); null in a scene without one.</summary>
        public HomeView Home
        {
            get => home;
            set => home = value;
        }

        public void Configure(GameSessionDriver gameDriver, Button open = null)
        {
            if (isActiveAndEnabled && openButton != null) openButton.onClick.RemoveListener(OnOpen);
            driver = gameDriver;
            openButton = open;
            if (isActiveAndEnabled && openButton != null) openButton.onClick.AddListener(OnOpen);
        }

        void OnEnable()
        {
            if (openButton != null) openButton.onClick.AddListener(OnOpen);
        }

        void OnDisable()
        {
            if (openButton != null) openButton.onClick.RemoveListener(OnOpen);
        }

        void OnOpen() => ShowThemes();

        void Awake()
        {
            root = (RectTransform)transform;
            Build();
            SetVisible(false);
        }

        void Start()
        {
            // Not over a level sent from the level editor (Task 21).
            bool testing = driver != null && driver.IsTestLevel; // the driver took it in its Awake, before every Start
            if (showOnStart && !testing) ShowThemes();
        }

        void OnDestroy()
        {
            foreach (Texture2D t in pictures.Values)
                if (t != null) Destroy(t);
            pictures.Clear();
        }

        /// <summary>The theme cards. Nothing to show without themes (one list of levels): stays closed.</summary>
        public bool ShowThemes()
        {
            LevelCatalog catalog = driver != null ? driver.Catalog : null;
            if (catalog?.Layout == null) return false;
            Clear();
            Page = MenuPage.Themes;
            ShownTheme = -1;
            title.text = "Themes";
            // With Home (Task 30) the back button leads there and the settings button moves to the right, before ×.
            bool toHome = home != null;
            back.gameObject.SetActive(toHome);
            settingsButton.gameObject.SetActive(true);
            close.gameObject.SetActive(driver.Session != null);
            var gear = (RectTransform)settingsButton.transform;
            gear.anchorMin = gear.anchorMax = toHome ? new Vector2(1, 1) : new Vector2(0, 1);
            gear.anchoredPosition = toHome ? new Vector2(close.gameObject.activeSelf ? -88 : -36, -40) : new Vector2(36, -40);
            ThemeLayout layout = catalog.Layout;
            // Up to five cards as they were; more of them (Math, Geometry, Elements, Planets) lower, so all of them fit the 900-high page.
            const float w = 376, top = 84, room = 900 - top - 16;
            bool many = layout.ThemeCount > 5;
            float gap = many ? 10 : 16;
            float h = many ? Mathf.Min(112, room / layout.ThemeCount - gap) : 128;
            for (int t = 0; t < layout.ThemeCount; t++)
                cards.Add(BuildCard(catalog, t, new Vector2(0, -(top + t * (h + gap) + h / 2)), new Vector2(w, h)));
            SetVisible(true);
            return true;
        }

        /// <summary>A theme's levels; false (nothing changes) for a theme that does not exist, is locked or is empty.</summary>
        public bool ShowLevels(int theme)
        {
            LevelCatalog catalog = driver != null ? driver.Catalog : null;
            if (catalog?.Layout == null || theme < 0 || theme >= catalog.Layout.ThemeCount) return false;
            if (!catalog.IsThemeUnlocked(theme) || catalog.Layout.LevelsOf(theme).Count == 0) return false;
            Clear();
            Page = MenuPage.Levels;
            ShownTheme = theme;
            ThemeDefinition def = catalog.Layout.Theme(theme);
            title.text = def.Name;
            back.gameObject.SetActive(true);
            settingsButton.gameObject.SetActive(false);
            close.gameObject.SetActive(false);
            IReadOnlyList<int> levels = catalog.Layout.LevelsOf(theme);
            const float w = 112, h = 136, gap = 14, top = 84, lead = 8;
            // The tiles scroll under the title (A to Z is 26 levels, nine rows: more than a screen).
            RectTransform content = BuildScroll(top - lead, lead + ((levels.Count + 2) / 3) * (h + gap));
            for (int p = 0; p < levels.Count; p++)
            {
                int col = p % 3, row = p / 3;
                var center = new Vector2((col - 1) * (w + gap), -(lead + row * (h + gap) + h / 2));
                tiles.Add(BuildTile(catalog, def, levels[p], p, center, new Vector2(w, h), content));
            }
            SetVisible(true);
            return true;
        }

        /// <summary>
        /// The back button: from a level's difficulties to its theme's levels, from those to the themes, from the themes to
        /// Home (when there is one). Nothing while the menu is closed.
        /// </summary>
        public void Back()
        {
            if (Page == MenuPage.Closed) return;
            if (Page == MenuPage.Difficulties && ShownTheme >= 0) ShowLevels(ShownTheme);
            else if (Page == MenuPage.Themes) GoHome();
            else ShowThemes();
        }

        /// <summary>The menu closes and Home opens; false (nothing changes) without Home.</summary>
        public bool GoHome()
        {
            if (home == null) return false;
            Close();
            home.Show();
            return true;
        }

        /// <summary>A level tile's tap: its difficulties when it has them (and is open), else plays it.</summary>
        public bool ChooseTile(int levelIndex)
        {
            if (Page != MenuPage.Levels) return false;
            LevelCatalog catalog = driver != null ? driver.Catalog : null;
            if (catalog?.Layout != null && catalog.Layout.HasTiers(levelIndex)) return ShowTiers(levelIndex);
            return ChooseLevel(levelIndex);
        }

        /// <summary>
        /// A level's page: its four difficulties, each open once the one before it is won (docs/DIFFICULTY.md). False,
        /// nothing changing, for a level without difficulties or one not open yet.
        /// </summary>
        public bool ShowTiers(int levelIndex)
        {
            LevelCatalog catalog = driver != null ? driver.Catalog : null;
            if (catalog?.Layout == null || !catalog.Layout.HasTiers(levelIndex)) return false;
            int level = catalog.Layout.BaseOf(levelIndex);
            if (!catalog.IsUnlocked(catalog.TierStart(level))) return false;
            int theme = catalog.Layout.ThemeOf(level);
            Clear();
            Page = MenuPage.Difficulties;
            ShownTheme = theme;
            ShownLevel = level;
            ThemeDefinition def = catalog.Layout.Theme(theme);
            title.text = catalog[level].Name;
            back.gameObject.SetActive(true);
            settingsButton.gameObject.SetActive(false);
            close.gameObject.SetActive(false);
            Image frame = Rounded(page, "Frame", new Color(1, 1, 1, 0.9f), 14);
            Place(frame.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -146), new Vector2(112, 112));
            Picture(frame.rectTransform, catalog[level].LevelId, new Vector2(100, 100));
            const float w = 300, h = 66, gap = 12, top = 222;
            for (int k = 0; k < DifficultyTiers.Count; k++)
            {
                int index = catalog.TierLevel(level, k);
                if (index < 0) continue;
                var tb = new TierButton
                {
                    Tier = k, Level = index, Locked = !catalog.IsUnlocked(index), Completed = catalog.Progress.IsCompleted(catalog[index].LevelId),
                    BestStars = catalog.BestStars(index),
                };
                RectTransform rt = Child("Difficulty " + DifficultyTiers.Keys[k], page);
                Place(rt, new Vector2(0.5f, 1), new Vector2(0, -(top + k * (h + gap) + h / 2)), new Vector2(w, h));
                Color tone = tb.Locked ? ToColor(LockedTile) : DifficultyChipColors.ForTier(k);
                Image body = Rounded(rt, "Body", tone, 20);
                Stretch(body.rectTransform);
                body.raycastTarget = true;
                tb.Button = rt.gameObject.AddComponent<Button>();
                tb.Button.targetGraphic = body;
                int play = index;
                tb.Button.onClick.AddListener(() => ChooseLevel(play));
                tb.Label = Text(rt, "Label", DifficultyTiers.NameOf(k), 28, Color.white, new Vector2(0.5f, 0.5f), new Vector2(0, 1), new Vector2(w - 80, h));
                if (tb.Completed) DoneBadge(rt);
                if (tb.BestStars > 0)
                {
                    tb.Stars = StarRow.Build(rt, "Stars", new Vector2(0, 0.5f), new Vector2(46, 0), 18, 3);
                    tb.Stars.Show(tb.BestStars);
                }
                if (tb.Locked)
                {
                    GameObject icon = LockIcon(rt, new Vector2(0, 0.5f), new Vector2(34, 0));
                    icon.transform.localScale = Vector3.one * 0.8f;
                }
                tierButtons.Add(tb);
            }
            Text(page, "Hint", "Win a difficulty to open the next", 15, new Color(1, 1, 1, 0.75f), new Vector2(0.5f, 1),
                new Vector2(0, -(top + DifficultyTiers.Count * (h + gap) + 12)), new Vector2(320, 24));
            SetVisible(true);
            return true;
        }

        /// <summary>A theme card's tap: its levels if it is open; false otherwise.</summary>
        public bool ChooseTheme(int theme) => Page == MenuPage.Themes && ShowLevels(theme);

        /// <summary>A level tile's tap: plays it (start screen) if it is open, and closes the menu; false otherwise.</summary>
        public bool ChooseLevel(int levelIndex)
        {
            // Only from an open menu: a second tap of a double tap, after the menu closed, opens nothing (Task 30).
            if (Page == MenuPage.Closed || driver == null || !driver.OpenLevel(levelIndex, true)) return false;
            Close();
            return true;
        }

        public void Close()
        {
            Clear();
            Page = MenuPage.Closed;
            ShownTheme = -1;
            SetVisible(false);
        }

        void SetVisible(bool visible)
        {
            // The root stays active (its Start must run); its children carry the page.
            if (root != null)
                foreach (Transform child in root)
                    if (child.gameObject.activeSelf != visible) child.gameObject.SetActive(visible);
            if (driver != null) driver.Paused = visible;
        }

        void Clear()
        {
            cards.Clear();
            tiles.Clear();
            tierButtons.Clear();
            ShownLevel = -1;
            if (page == null) return;
            for (int k = page.childCount - 1; k >= 0; k--) Destroy(page.GetChild(k).gameObject);
        }

        // ---- Building ----

        void Build()
        {
            var bg = Child("Background", root);
            Stretch(bg);
            var image = bg.gameObject.AddComponent<Image>();
            image.color = Color.white;
            bg.gameObject.AddComponent<UiGradient>().Set(0, BackgroundTop, 1, BackgroundBottom);
            image.raycastTarget = true; // the game under the menu takes no touches
            RectTransform safe = Child("Safe", root);
            Stretch(safe);
            safe.gameObject.AddComponent<SafeAreaFitter>();
            title = Text(safe, "Title", "Themes", 30, Ink, new Vector2(0.5f, 1), new Vector2(0, -40), new Vector2(260, 40));
            back = SmallButton(safe, "Back", "‹", new Vector2(0, 1), new Vector2(36, -40), Back);
            close = SmallButton(safe, "Close", "×", new Vector2(1, 1), new Vector2(-36, -40), Close);
            // Settings (Task 23): the SettingsView listens to this button. Its icon: three bars.
            settingsButton = SmallButton(safe, "Settings", "", new Vector2(0, 1), new Vector2(36, -40), () => { });
            RectTransform icon = Child("Icon", settingsButton.transform);
            Place(icon, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(24, 24));
            UiSymbol bars = icon.gameObject.AddComponent<UiSymbol>();
            bars.ColorIndex = (int)Gameplay.Visual.SymbolShape.Bars;
            bars.color = Color.white;
            bars.raycastTarget = false;
            page = Child("Page", safe);
            Stretch(page);
        }

        ThemeCard BuildCard(LevelCatalog catalog, int t, Vector2 center, Vector2 size)
        {
            ThemeLayout layout = catalog.Layout;
            ThemeDefinition def = layout.Theme(t);
            bool locked = !catalog.IsThemeUnlocked(t);
            bool empty = layout.LevelsOf(t).Count == 0;
            var card = new ThemeCard { Theme = t, Locked = locked || empty };
            RectTransform rt = Child("Theme " + def.ThemeId, page);
            Place(rt, new Vector2(0.5f, 1), center, size);
            Image body = Rounded(rt, "Body", Color.white, 22);
            Stretch(body.rectTransform);
            body.gameObject.AddComponent<UiGradient>().Set(0, Rgba.Of(def.Visual.CardColor.Shade(0.12)), 1, Rgba.Of(def.Visual.CardShade));
            body.raycastTarget = true;
            card.Button = rt.gameObject.AddComponent<Button>();
            card.Button.targetGraphic = body;
            int theme = t;
            card.Button.onClick.AddListener(() => ChooseTheme(theme));

            // The cover: the picture of one of its levels, on a light frame (smaller on a lower card).
            float cover = Mathf.Min(90, size.y - 12);
            Image frame = Rounded(rt, "Frame", new Color(1, 1, 1, 0.9f), 14);
            Place(frame.rectTransform, new Vector2(0, 0.5f), new Vector2(16 + 45, 0), new Vector2(cover, cover));
            card.Cover = Picture(frame.rectTransform, CoverOf(def), new Vector2(cover - 10, cover - 10));
            // A locked card is dimmed under its writing, so the name and the hint stay clear.
            if (card.Locked)
            {
                Image shade = Rounded(rt, "Locked", new Color(0.12f, 0.1f, 0.14f, 0.45f), 22);
                Stretch(shade.rectTransform);
                shade.raycastTarget = false;
            }

            card.Name = Text(rt, "Name", def.Name, 28, Color.white, new Vector2(0, 0.5f), new Vector2(124 + 110, 22), new Vector2(220, 34));
            card.Name.alignment = TextAnchor.MiddleLeft;
            card.Name.gameObject.AddComponent<CountLabelEffect>().Style(def.Visual.CardColor, 28, false);
            int done = catalog.CompletedIn(t), total = layout.LevelsOf(t).Count;
            card.Progress = Text(rt, "Progress", empty ? "Coming soon" : $"{done}/{total} levels", 15, Color.white, new Vector2(0, 0.5f), new Vector2(124 + 110, -10), new Vector2(220, 22));
            card.Progress.alignment = TextAnchor.MiddleLeft;
            Image track = Rounded(rt, "Track", new Color(0, 0, 0, 0.22f), 5);
            // Shorter on a locked card: the lock and its hint take the right side.
            float trackWidth = card.Locked ? 112 : 200;
            Place(track.rectTransform, new Vector2(0, 0.5f), new Vector2(124 + trackWidth / 2, -34), new Vector2(trackWidth, 10));
            card.Fill = Rounded(track.rectTransform, "Fill", Color.white, 5);
            card.Fill.rectTransform.anchorMin = Vector2.zero;
            card.Fill.rectTransform.anchorMax = new Vector2(total > 0 ? Mathf.Clamp01((float)done / total) : 0, 1);
            card.Fill.rectTransform.offsetMin = card.Fill.rectTransform.offsetMax = Vector2.zero;
            card.Fill.gameObject.SetActive(done > 0);

            if (card.Locked)
            {
                LockIcon(rt, new Vector2(1, 0.5f), new Vector2(-66, 16));
                string hint = empty ? "Coming soon" : HintFor(catalog, t);
                card.Hint = Text(rt, "Hint", hint, 12, Color.white, new Vector2(1, 0.5f), new Vector2(-66, -26), new Vector2(104, 34));
                card.Hint.alignment = TextAnchor.MiddleCenter;
            }
            return card;
        }

        static string HintFor(LevelCatalog catalog, int t)
        {
            int more = catalog.LevelsToUnlock(t);
            string before = catalog.Layout.Theme(t - 1).Name;
            return $"Win {more} more {before} level{(more == 1 ? "" : "s")}";
        }

        /// <summary>
        /// A vertical scroll view from <paramref name="top"/> below the page's top to its bottom, clipping what it holds;
        /// returns its content (as wide as the page, <paramref name="height"/> tall, from the top).
        /// </summary>
        RectTransform BuildScroll(float top, float height)
        {
            RectTransform viewport = Child("Scroll", page);
            Stretch(viewport);
            viewport.offsetMax = new Vector2(0, -top);
            var catcher = viewport.gameObject.AddComponent<Image>();
            catcher.color = new Color(1, 1, 1, 0);
            catcher.raycastTarget = true; // a drag between the tiles still scrolls
            viewport.gameObject.AddComponent<RectMask2D>();
            RectTransform content = Child("Tiles", viewport);
            content.anchorMin = new Vector2(0, 1);
            content.anchorMax = new Vector2(1, 1);
            content.pivot = new Vector2(0.5f, 1);
            content.anchoredPosition = Vector2.zero;
            content.sizeDelta = new Vector2(0, height);
            levelScroll = viewport.gameObject.AddComponent<ScrollRect>();
            levelScroll.viewport = viewport;
            levelScroll.content = content;
            levelScroll.horizontal = false;
            levelScroll.vertical = true;
            levelScroll.movementType = ScrollRect.MovementType.Clamped;
            levelScroll.scrollSensitivity = 30;
            levelScroll.verticalNormalizedPosition = 1;
            return content;
        }

        LevelTile BuildTile(LevelCatalog catalog, ThemeDefinition def, int index, int position, Vector2 center, Vector2 size, RectTransform parent)
        {
            LevelCatalogEntry entry = catalog[index];
            // A level with difficulties is open when its Easy is (the level itself may be one of its harder ones).
            bool tiered = catalog.Layout != null && catalog.Layout.HasTiers(index);
            var tile = new LevelTile
            {
                Level = index,
                Locked = tiered ? !catalog.IsUnlocked(catalog.TierStart(index)) : entry.IsLocked,
                Completed = entry.IsCompleted,
                TiersDone = tiered ? catalog.TiersDone(index) : -1,
                BestStars = entry.BestStars,
                LegacyStars = entry.IsLegacy,
            };
            RectTransform rt = Child("Level " + entry.LevelId, parent);
            Place(rt, new Vector2(0.5f, 1), center, size);
            PaletteColor tone = tile.Locked ? LockedTile : def.Visual.CardColor;
            Image body = Rounded(rt, "Body", Color.white, 18);
            Stretch(body.rectTransform);
            body.gameObject.AddComponent<UiGradient>().Set(0, Rgba.Of(tone.Shade(0.15)), 1, Rgba.Of(tile.Locked ? tone.Shade(-0.15) : def.Visual.CardShade));
            body.raycastTarget = true; // the tile takes the tap (its picture, number and badges let it through)
            tile.Button = rt.gameObject.AddComponent<Button>();
            tile.Button.targetGraphic = body;
            tile.Button.onClick.AddListener(() => ChooseTile(index));

            Image frame = Rounded(rt, "Frame", new Color(1, 1, 1, tile.Locked ? 0.5f : 0.9f), 12);
            Place(frame.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -54), new Vector2(92, 92));
            tile.Picture = Picture(frame.rectTransform, entry.LevelId, new Vector2(82, 82));
            if (tile.Locked) tile.Picture.color = new Color(0.45f, 0.45f, 0.45f, 0.6f);
            tile.Number = Text(rt, "Number", (position + 1).ToString(System.Globalization.CultureInfo.InvariantCulture), 24, Color.white,
                new Vector2(0.5f, 0), new Vector2(0, 20), new Vector2(80, 30));
            tile.Number.gameObject.AddComponent<CountLabelEffect>().Style(tone, 24, false);
            if (tile.Completed) tile.Badge = DoneBadge(rt);
            if (tile.TiersDone >= 0)
                // A dot for each difficulty, filled when won.
                for (int k = 0; k < DifficultyTiers.Count; k++)
                {
                    Image dot = Rounded(rt, "Tier " + k, new Color(1, 1, 1, k < tile.TiersDone ? 0.95f : 0.3f), 4);
                    Place(dot.rectTransform, new Vector2(0.5f, 0), new Vector2((k - (DifficultyTiers.Count - 1) / 2f) * 13, 5), new Vector2(8, 8));
                }
            if (tile.Locked) tile.Lock = LockIcon(rt, new Vector2(0.5f, 1), new Vector2(0, -54));
            if (tile.BestStars > 0)
            {
                // The best stars on the picture's bottom edge (Task 36).
                tile.Stars = StarRow.Build(rt, "Stars", new Vector2(0.5f, 1), new Vector2(0, -94), 20, 2);
                tile.Stars.Show(tile.BestStars);
            }
            return tile;
        }

        // ---- Pictures ----

        string CoverOf(ThemeDefinition def)
        {
            if (!string.IsNullOrEmpty(def.Visual.Cover)) return def.Visual.Cover;
            return def.LevelIds.Count > 0 ? def.LevelIds[0] : null;
        }

        RawImage Picture(RectTransform parent, string levelId, Vector2 size)
        {
            RectTransform rt = Child("Picture", parent);
            Place(rt, new Vector2(0.5f, 0.5f), Vector2.zero, size);
            var raw = rt.gameObject.AddComponent<RawImage>();
            raw.raycastTarget = false;
            Texture2D texture = PictureOf(levelId);
            raw.texture = texture;
            if (texture == null) raw.color = new Color(1, 1, 1, 0);
            else
            {
                // Keep the picture's proportions inside the square.
                float aspect = (float)texture.width / texture.height;
                rt.sizeDelta = aspect >= 1 ? new Vector2(size.x, size.y / aspect) : new Vector2(size.x * aspect, size.y);
            }
            return raw;
        }

        /// <summary>A level's picture as a small texture (one texel per cube), made once; null for an unknown id.</summary>
        public Texture2D PictureOf(string levelId)
        {
            if (string.IsNullOrEmpty(levelId) || driver == null || driver.Levels == null) return null;
            if (pictures.TryGetValue(levelId, out Texture2D cached) && cached != null) return cached;
            if (!driver.Levels.TryGet(levelId, out LevelDefinition level)) return null;
            pictures[levelId] = Thumbnail(level.Picture);
            return pictures[levelId];
        }

        public static Texture2D Thumbnail(PictureDefinition p)
        {
            var texture = new Texture2D(p.Width, p.Height, TextureFormat.RGBA32, false)
            {
                name = "Picture", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave,
            };
            var palette = new Color32[p.Palette.Length];
            for (int c = 0; c < palette.Length; c++)
            {
                PaletteColor color = PaletteColor.TryParse(p.Palette[c], out PaletteColor parsed) ? parsed : new PaletteColor(128, 128, 128);
                palette[c] = new Color32(color.R, color.G, color.B, 255);
            }
            var pixels = new Color32[p.Width * p.Height];
            for (int y = 0; y < p.Height; y++)
                for (int x = 0; x < p.Width; x++)
                {
                    int cell = p.Cells[y * p.Width + x];
                    // Row 0 of the picture is its top; row 0 of a texture its bottom.
                    pixels[(p.Height - 1 - y) * p.Width + x] = cell >= 0 && cell < palette.Length ? palette[cell] : new Color32(0, 0, 0, 0);
                }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return texture;
        }

        // ---- Small parts ----

        GameObject DoneBadge(RectTransform parent)
        {
            Image circle = Rounded(parent, "Done", ToColor(Done), 16);
            Place(circle.rectTransform, new Vector2(1, 1), new Vector2(-14, -14), new Vector2(32, 32));
            // A tick: a short and a long bar.
            Bar(circle.rectTransform, new Vector2(-4.5f, -1.5f), new Vector2(10, 4.5f), -45);
            Bar(circle.rectTransform, new Vector2(3, 1), new Vector2(17, 4.5f), 50);
            return circle.gameObject;
        }

        internal static GameObject LockIcon(RectTransform parent, Vector2 anchor, Vector2 center)
        {
            RectTransform icon = Child("Lock", parent);
            Place(icon, anchor, center, new Vector2(34, 40));
            Image shackle = CrateWidget.ImageOf(icon, "Shackle", UiShapes.Outline, out RectTransform s);
            shackle.color = Color.white;
            Place(s, new Vector2(0.5f, 1), new Vector2(0, -11), new Vector2(22, 24));
            shackle.pixelsPerUnitMultiplier = UiShapes.RadiusMultiplier(11);
            Image body = Rounded(icon, "Body", Color.white, 5);
            Place(body.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 11), new Vector2(30, 22));
            Image hole = Rounded(body.rectTransform, "Keyhole", new Color(0.3f, 0.25f, 0.3f, 1), 2);
            Place(hole.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(4, 9));
            return icon.gameObject;
        }

        static void Bar(RectTransform parent, Vector2 center, Vector2 size, float degrees)
        {
            RectTransform rt = Child("Tick", parent);
            Place(rt, new Vector2(0.5f, 0.5f), center, size);
            rt.localRotation = Quaternion.Euler(0, 0, degrees);
            var image = rt.gameObject.AddComponent<Image>();
            image.color = Color.white;
            image.raycastTarget = false;
        }

        Button SmallButton(RectTransform parent, string name, string text, Vector2 anchor, Vector2 center, Action onClick)
        {
            RectTransform rt = Child(name, parent);
            Place(rt, anchor, center, new Vector2(44, 44));
            Image image = Rounded(rt, "Body", new Color32(0x3f, 0xb6, 0xf2, 0xff), 22);
            Stretch(image.rectTransform);
            image.raycastTarget = true;
            var button = rt.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(() => onClick());
            Text(rt, "Label", text, 30, Color.white, new Vector2(0.5f, 0.5f), new Vector2(0, 2), new Vector2(44, 44));
            return button;
        }

        static Image Rounded(RectTransform parent, string name, Color color, float radius)
        {
            Image image = CrateWidget.ImageOf(parent, name, UiShapes.Rounded, out RectTransform rt);
            image.color = color;
            image.pixelsPerUnitMultiplier = UiShapes.RadiusMultiplier(radius);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            return image;
        }

        static Text Text(RectTransform parent, string name, string text, int size, Color color, Vector2 anchor, Vector2 center, Vector2 box)
        {
            RectTransform rt = Child(name, parent);
            Place(rt, anchor, center, box);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = UiFonts.Label;
            t.fontStyle = UiFonts.LabelStyle;
            t.fontSize = size;
            t.color = color;
            t.text = text;
            t.alignment = TextAnchor.MiddleCenter;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            return t;
        }

        static RectTransform Child(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform)) { layer = 5, hideFlags = HideFlags.DontSave };
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            return rt;
        }

        static void Place(RectTransform rt, Vector2 anchor, Vector2 center, Vector2 size)
        {
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = center;
            rt.sizeDelta = size;
        }

        static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        static Color ToColor(PaletteColor c) => new Color32(c.R, c.G, c.B, 255);
    }
}
