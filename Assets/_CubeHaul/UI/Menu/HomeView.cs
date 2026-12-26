using CubeHaul.Gameplay.Achievements;
using CubeHaul.Gameplay.Daily;
using CubeHaul.Gameplay.Endless;
using CubeHaul.Gameplay.Flow;
using CubeHaul.Gameplay.Gallery;
using CubeHaul.Gameplay.Gifts;
using CubeHaul.Gameplay.Grid;
using CubeHaul.Gameplay.Hud;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Gameplay.Tutorial;
using CubeHaul.Gameplay.Weekly;
using CubeHaul.Presentation.Session;
using CubeHaul.UI.Hud;
using CubeHaul.UI.Tutorial;
using UnityEngine;
using UnityEngine.UI;
using static CubeHaul.UI.Menu.MenuWidgets;

namespace CubeHaul.UI.Menu
{
    /// <summary>
    /// The main menu (Task 30, docs/NAVIGATION.md), where the game opens: the progress so far (<see cref="HomeSummary"/>),
    /// Play (a new player) or Continue (the level the player was on, the last open one), the Daily Puzzle with the time
    /// to the next (Task 51, docs/DAILY.md), the daily gift (Task 52, docs/DAILY_GIFT.md), the themes, the truck garage
    /// (Task 41, docs/GARAGE.md), the achievements (Task 53, docs/ACHIEVEMENTS.md), the weekly tasks (Task 54, docs/WEEKLY.md), the Endless mode (Task 55, docs/ENDLESS.md), the settings, the gallery (Task 57, docs/GALLERY.md) and How to play (the tutorial again, Task 31).
    /// Built at run time over the game, which waits
    /// while Home shows; its background takes every touch. The summary is read from the driver's catalog every time Home
    /// opens, so it always shows the saved progress.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class HomeView : MonoBehaviour
    {
        static readonly Rgba BackgroundTop = Rgba.Of(PaletteColor.Parse("#3f5a7a"));
        static readonly Rgba BackgroundBottom = Rgba.Of(PaletteColor.Parse("#1f3149"));
        static readonly Color Green = new Color32(0x5c, 0xc4, 0x64, 0xff);
        static readonly Color Purple = new Color32(0x8f, 0x7c, 0xf0, 0xff);
        static readonly Color Blue = new Color32(0x3f, 0xb6, 0xf2, 0xff);
        static readonly Color Teal = new Color32(0x2f, 0xb8, 0xa4, 0xff);
        static readonly Color Gold = new Color32(0xc9, 0x7a, 0x12, 0xff);
        static readonly Color Orange = new Color32(0xd0, 0x62, 0x3a, 0xff);
        static readonly Color Pink = new Color32(0xc4, 0x4f, 0x8e, 0xff);
        static readonly Color Indigo = new Color32(0x5a, 0x55, 0xc8, 0xff);
        static readonly Color Olive = new Color32(0x5f, 0x7f, 0x2c, 0xff);
        static readonly Color Soft = new Color(1, 1, 1, 0.8f);

        [SerializeField] GameSessionDriver driver;
        [SerializeField] ThemeMenuView menu;
        [SerializeField] SettingsView settings;
        [SerializeField] TutorialController tutorial;
        [SerializeField, Tooltip("The truck garage (Task 41). None: no Garage button.")]
        GarageView garage;
        [SerializeField, Tooltip("Open on Home when the game starts (the game scene). Off: closed (tests, tools).")]
        bool showOnStart;

        RectTransform root;
        Text title, progressLine, continueDetail, dailyLine;
        Button playButton, dailyButton, themesButton, garageButton, achievementsButton, weeklyButton, endlessButton, settingsButton, galleryButton, tutorialButton;
        Image progressFill;
        DailyGiftCard giftCard;
        AchievementsView achievements;
        WeeklyView weekly;
        EndlessView endless;
        GalleryView gallery;
        Text achievementsLine, weeklyLine, endlessLine, galleryLine;
        bool dailyWaiting;
        float dailyNextRefresh;

        public bool IsOpen { get; private set; }
        /// <summary>What Home showed when it last opened.</summary>
        public HomeSummary Summary { get; private set; } = HomeSummary.For(null);
        public Button PlayButton => playButton;
        public Text PlayLabel => playButton != null ? LabelOf(playButton) : null;
        public Text ProgressLine => progressLine;
        public Text ContinueDetail => continueDetail;
        /// <summary>The Daily Puzzle's button (Task 51), shown only when the game has one.</summary>
        public Button DailyButton => dailyButton;
        /// <summary>Its second line: solved or not, and the time to the next at 00:00 UTC.</summary>
        public Text DailyLine => dailyLine;
        /// <summary>The daily gift (Task 52), shown only while the economy is on.</summary>
        public DailyGiftCard GiftCard => giftCard;
        /// <summary>The achievements' page and note (Task 53).</summary>
        public AchievementsView Achievements => achievements;
        /// <summary>Opens them; shown only when the game has achievements.</summary>
        public Button AchievementsButton => achievementsButton;
        /// <summary>The weekly tasks' page (Task 54).</summary>
        public WeeklyView Weekly => weekly;
        /// <summary>Opens it; shown only when the game has weekly tasks.</summary>
        public Button WeeklyButton => weeklyButton;
        /// <summary>Its second line: "1 / 3", or that a reward is ready.</summary>
        public Text WeeklyLine => weeklyLine;
        /// <summary>The Endless page (Task 55).</summary>
        public EndlessView Endless => endless;
        /// <summary>Opens it; shown only when the game has the mode.</summary>
        public Button EndlessButton => endlessButton;
        /// <summary>Its second line: the stage that waits, or the best.</summary>
        public Text EndlessLine => endlessLine;
        /// <summary>The gallery of finished pictures (Task 57).</summary>
        public GalleryView Gallery => gallery;
        /// <summary>Opens it; shown only when the game has levels.</summary>
        public Button GalleryButton => galleryButton;
        /// <summary>Its second line: the pictures collected.</summary>
        public Text GalleryLine => galleryLine;
        public Button ThemesButton => themesButton;
        public Button SettingsButton => settingsButton;
        public Button GarageButton => garageButton;
        /// <summary>The truck garage the Garage button opens (Task 41), or null.</summary>
        public GarageView Garage
        {
            get => garage;
            set
            {
                garage = value;
                if (garageButton != null) garageButton.gameObject.SetActive(IsOpen && garage != null);
            }
        }
        public Button TutorialButton => tutorialButton;
        public TutorialController Tutorial
        {
            get => tutorial;
            set
            {
                tutorial = value;
                if (tutorialButton != null) tutorialButton.gameObject.SetActive(IsOpen && tutorial != null);
            }
        }
        public Text Title => title;
        public GameSessionDriver Driver => driver;
        public ThemeMenuView Menu => menu;

        public bool ShowOnStart
        {
            get => showOnStart;
            set => showOnStart = value;
        }

        public void Configure(GameSessionDriver gameDriver, ThemeMenuView themeMenu, SettingsView settingsView)
        {
            driver = gameDriver;
            menu = themeMenu;
            settings = settingsView;
            if (achievements != null) achievements.Bind(driver);
        }

        void Awake()
        {
            root = (RectTransform)transform;
            Build();
            SetVisible(false);
        }

        void Start()
        {
            achievements.Bind(driver);
            // Not over a level sent from the level editor (Task 21): that one plays at once, nor over a tutorial already
            // running (Task 31; the one a new player starts with begins on the first Update and hides Home).
            bool testing = driver != null && driver.IsTestLevel;
            bool tutorialRunning = tutorial != null && tutorial.IsRunning;
            if (showOnStart && !testing && !tutorialRunning) Show();
        }

        /// <summary>Opens Home on the progress as saved now. The game under it waits.</summary>
        public void Show()
        {
            if (root == null) return;
            if (driver != null) driver.RetrySave(); // only after a save that failed (a gift's coins, Task 52)
            SetVisible(true);
            Refresh();
        }

        /// <summary>Closes Home (the screen it leads to opens after).</summary>
        public void Hide()
        {
            if (IsOpen) SetVisible(false);
        }

        /// <summary>Reads the progress again (Home open or not).</summary>
        public void Refresh()
        {
            LevelCatalog catalog = driver != null ? driver.Catalog : null;
            Summary = HomeSummary.For(catalog);
            if (title == null) return;
            progressLine.text = Summary.TotalLevels > 0 ? Summary.ProgressLine : "";
            progressFill.rectTransform.anchorMax = new Vector2(Summary.TotalLevels > 0 ? Mathf.Clamp01((float)Summary.CompletedLevels / Summary.TotalLevels) : 0, 1);
            progressFill.gameObject.SetActive(Summary.CompletedLevels > 0);
            LabelOf(playButton).text = Summary.PlayLabel;
            continueDetail.text = Summary.ContinueTitle;
            playButton.interactable = Summary.ContinueIndex >= 0 || (driver != null && driver.Session != null);
            dailyButton.gameObject.SetActive(driver != null && driver.Daily != null);
            RefreshDaily();
            giftCard.Refresh(driver);
            // Themes only where there are themes (one list of levels has none).
            themesButton.gameObject.SetActive(menu != null && catalog?.Layout != null);
            garageButton.gameObject.SetActive(garage != null && driver != null && driver.Garage != null);
            RefreshAchievements();
            RefreshWeekly();
            settingsButton.gameObject.SetActive(settings != null);
            RefreshEndless();
            tutorialButton.gameObject.SetActive(tutorial != null);
            RefreshGallery();
        }

        /// <summary>
        /// Play / Continue: the level the player was on (the last open one), on its start screen. The level already
        /// under Home goes on as it was (nothing is lost); another one opens. False, nothing changing, when Home is not
        /// open (a second tap of a double tap) or there is nothing to play.
        /// </summary>
        public bool Continue()
        {
            if (!IsOpen || driver == null) return false;
            Refresh();
            int target = Summary.ContinueIndex;
            if (target < 0)
            {
                if (driver.Session == null) return false;
                Hide();
                return true;
            }
            Hide();
            if (driver.Session != null && driver.PlayingIndex == target) return true;
            if (driver.OpenLevel(target, true)) return true;
            Show(); // cannot happen for the resume level (always open); Home stays rather than an empty screen
            return false;
        }

        /// <summary>
        /// Daily Puzzle (Task 51): today's, on its start screen. The first time it is asked for a day it is made in the
        /// background, and opens by itself when it is ready if Home is still open. False when nothing opened yet.
        /// </summary>
        public bool OpenDaily()
        {
            if (!IsOpen || driver == null || driver.Daily == null) return false;
            dailyWaiting = true;
            driver.Daily.Prepare();
            return StepDaily();
        }

        bool StepDaily()
        {
            DailyService daily = driver.Daily;
            if (daily == null) return dailyWaiting = false;
            DailyPuzzle puzzle = daily.Ready;
            if (puzzle != null)
            {
                Hide();
                if (driver.PlayDaily(puzzle, true)) return true;
                Show();
                return false;
            }
            if (daily.HasFailed) dailyWaiting = false;
            else if (!daily.IsPreparing) daily.Prepare(); // midnight passed while it was being made
            RefreshDaily();
            return false;
        }

        void Update()
        {
            if (!IsOpen || dailyButton == null) return;
            if (dailyWaiting) StepDaily();
            else if (Time.unscaledTime >= dailyNextRefresh)
            {
                RefreshDaily(); // the minutes, and a new day at midnight
                giftCard.Refresh(driver);
                RefreshWeekly();
                weekly.Refresh();
            }
        }

        /// <summary>
        /// The gift card's Collect (Task 52): today's gift, once. False when nothing was collected: Home not open, a second
        /// tap, no gifts.
        /// </summary>
        public bool CollectGift()
        {
            if (!IsOpen || driver == null) return false;
            GiftClaim claim = driver.CollectGift();
            giftCard.Refresh(driver);
            return claim != null && claim.Ok;
        }

        void RefreshDaily()
        {
            dailyNextRefresh = Time.unscaledTime + 5;
            DailyService daily = driver != null ? driver.Daily : null;
            if (daily == null) return;
            string line = dailyWaiting ? DailyTexts.Preparing
                : daily.HasFailed ? DailyTexts.Failed
                : DailyTexts.HomeLine(driver.Progress?.Daily, daily.Today, daily.UntilNext);
            if (dailyLine.text != line) dailyLine.text = line;
        }

        /// <summary>Themes: the theme cards. False when Home is not open or there are no themes.</summary>
        public bool OpenThemes()
        {
            if (!IsOpen || menu == null) return false;
            Hide();
            if (menu.ShowThemes()) return true;
            Show();
            return false;
        }

        /// <summary>The truck garage (Task 41): Home closes and the garage opens. False when Home is not open or there is none.</summary>
        public bool OpenGarage()
        {
            if (!IsOpen || garage == null) return false;
            Hide();
            if (garage.Open()) return true;
            Show();
            return false;
        }

        /// <summary>The achievements, over Home (Task 53). False when Home is not open or there are none.</summary>
        public bool OpenAchievements() => IsOpen && !PageOpen && achievements.Open();

        // Beside the garage; the one there is alone takes the whole row.
        void RefreshAchievements()
        {
            AchievementService service = driver != null ? driver.Achievements : null;
            bool both = service != null && garageButton.gameObject.activeSelf;
            achievementsButton.gameObject.SetActive(service != null);
            if (service != null) achievementsLine.text = AchievementTexts.Progress(service.UnlockedCount, service.Catalog.Count);
            Share(garageButton, achievementsButton, both, -188);
        }

        /// <summary>The weekly tasks, over Home (Task 54). False when Home is not open or there are none.</summary>
        public bool OpenWeekly() => IsOpen && !PageOpen && weekly.Open();

        /// <summary>The Endless page, over Home (Task 55). False when Home is not open or there is no such mode.</summary>
        public bool OpenEndless() => IsOpen && !PageOpen && endless.Open();

        /// <summary>The gallery, over Home (Task 57). False when Home is not open or there are no levels.</summary>
        public bool OpenGallery() => IsOpen && !PageOpen && gallery.Open();

        bool PageOpen => achievements.IsOpen || weekly.IsOpen || endless.IsOpen || gallery.IsOpen;

        // Beside How to play, as above.
        void RefreshGallery()
        {
            galleryButton.gameObject.SetActive(Summary.TotalLevels > 0);
            galleryLine.text = GalleryTexts.HomeLine(Summary.CompletedLevels, Summary.TotalLevels);
            Share(galleryButton, tutorialButton, Summary.TotalLevels > 0 && tutorialButton.gameObject.activeSelf, -324, 220, 52);
        }

        // Beside the settings, as above.
        internal void RefreshEndless()
        {
            EndlessService service = driver != null ? driver.Endless : null;
            endlessButton.gameObject.SetActive(service != null);
            if (service != null) endlessLine.text = EndlessTexts.HomeLine(service.State);
            Share(endlessButton, settingsButton, service != null && settingsButton.gameObject.activeSelf, -258);
        }

        // Beside the themes, as above.
        internal void RefreshWeekly()
        {
            WeeklyChallengeService service = driver != null ? driver.Weekly : null;
            weeklyButton.gameObject.SetActive(service != null);
            if (service != null)
            {
                string line = WeeklyTexts.HomeLine(service);
                if (weeklyLine.text != line) weeklyLine.text = line;
            }
            Share(themesButton, weeklyButton, service != null && themesButton.gameObject.activeSelf, -118);
        }

        static void Share(Button left, Button right, bool both, float y, float alone = 300, float height = 60)
        {
            var middle = new Vector2(0.5f, 0.5f);
            var size = new Vector2(both ? 146 : alone, height);
            Place((RectTransform)left.transform, middle, new Vector2(both ? -77 : 0, y), size);
            Place((RectTransform)right.transform, middle, new Vector2(both ? 77 : 0, y), size);
        }

        /// <summary>Settings, over Home.</summary>
        public bool OpenSettings()
        {
            if (!IsOpen || settings == null || settings.IsOpen) return false;
            settings.Open();
            return true;
        }

        /// <summary>How to play: the tutorial from its first step (Home closes). False when Home is not open or there is none.</summary>
        public bool PlayTutorial()
        {
            if (!IsOpen || tutorial == null) return false;
            return tutorial.Begin();
        }

        void SetVisible(bool visible)
        {
            IsOpen = visible;
            dailyWaiting = false;
            // The root stays active (its Start must run); its children carry the screen.
            foreach (Transform child in root)
                if (child != achievements.transform && child != weekly.transform && child != endless.transform && child != gallery.transform && child.gameObject.activeSelf != visible) child.gameObject.SetActive(visible);
            weekly.Close();
            endless.Close();
            gallery.Close();
            achievements.Close(); // its layer stays active: the note shows over the game too
            if (driver != null) driver.Paused = visible;
        }

        void Build()
        {
            RectTransform bg = Child("Background", root);
            Stretch(bg);
            var image = bg.gameObject.AddComponent<Image>();
            image.color = Color.white;
            bg.gameObject.AddComponent<UiGradient>().Set(0, BackgroundTop, 1, BackgroundBottom);
            image.raycastTarget = true; // the game under Home takes no touches

            RectTransform safe = Child("Safe", root);
            Stretch(safe);
            safe.gameObject.AddComponent<SafeAreaFitter>();

            giftCard = DailyGiftCard.Build(safe, () => CollectGift());
            title = Label(safe, "Title", "CubeHaul", 52, Color.white, new Vector2(0.5f, 1), new Vector2(0, -170), new Vector2(380, 70));
            title.gameObject.AddComponent<CountLabelEffect>().Style(PaletteColor.Parse("#5cc464"), 52, false);
            progressLine = Label(safe, "Progress", "", 18, Soft, new Vector2(0.5f, 1), new Vector2(0, -232), new Vector2(380, 26));
            Image track = Rounded(safe, "Track", new Color(0, 0, 0, 0.25f), 6);
            Place(track.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -262), new Vector2(260, 12));
            track.raycastTarget = false;
            progressFill = Rounded(track.rectTransform, "Fill", Green, 6);
            progressFill.rectTransform.anchorMin = Vector2.zero;
            progressFill.rectTransform.anchorMax = new Vector2(0, 1);
            progressFill.rectTransform.offsetMin = progressFill.rectTransform.offsetMax = Vector2.zero;
            progressFill.raycastTarget = false;

            var middle = new Vector2(0.5f, 0.5f);
            playButton = Pill(safe, "Play", "Play", middle, new Vector2(0, 78), new Vector2(300, 84), Green, 34);
            playButton.onClick.AddListener(() => Continue());
            continueDetail = Label(safe, "Continue Detail", "", 16, Soft, middle, new Vector2(0, 20), new Vector2(360, 24));
            dailyButton = Pill(safe, "Daily", DailyTexts.Button, middle, new Vector2(0, -40), new Vector2(300, 72), Gold, 24);
            ((RectTransform)LabelOf(dailyButton).transform).anchoredPosition = new Vector2(0, 12);
            dailyLine = Label((RectTransform)dailyButton.transform, "Line", "", 14, Color.white, middle, new Vector2(0, -17), new Vector2(290, 20));
            dailyButton.onClick.AddListener(() => OpenDaily());
            themesButton = Pill(safe, "Themes", "Themes", middle, new Vector2(0, -118), new Vector2(300, 60), Purple, 26);
            themesButton.onClick.AddListener(() => OpenThemes());
            weeklyButton = Pill(safe, "Weekly", WeeklyTexts.Button, middle, new Vector2(0, -118), new Vector2(300, 60), Pink, 20);
            ((RectTransform)LabelOf(weeklyButton).transform).anchoredPosition = new Vector2(0, 9);
            weeklyLine = Label((RectTransform)weeklyButton.transform, "Line", "", 14, Color.white, middle, new Vector2(0, -14), new Vector2(140, 20));
            weeklyButton.onClick.AddListener(() => OpenWeekly());
            garageButton = Pill(safe, "Garage", "Garage", middle, new Vector2(0, -188), new Vector2(300, 60), Teal, 26);
            garageButton.onClick.AddListener(() => OpenGarage());
            achievementsButton = Pill(safe, "Achievements", AchievementTexts.Title, middle, new Vector2(0, -188), new Vector2(300, 60), Orange, 18);
            ((RectTransform)LabelOf(achievementsButton).transform).anchoredPosition = new Vector2(0, 9);
            achievementsLine = Label((RectTransform)achievementsButton.transform, "Line", "", 14, Color.white, middle, new Vector2(0, -14), new Vector2(140, 20));
            achievementsButton.onClick.AddListener(() => OpenAchievements());
            endlessButton = Pill(safe, "Endless", EndlessTexts.Title, middle, new Vector2(0, -258), new Vector2(300, 60), Indigo, 20);
            ((RectTransform)LabelOf(endlessButton).transform).anchoredPosition = new Vector2(0, 9);
            endlessLine = Label((RectTransform)endlessButton.transform, "Line", "", 14, Color.white, middle, new Vector2(0, -14), new Vector2(140, 20));
            endlessButton.onClick.AddListener(() => OpenEndless());
            settingsButton = Pill(safe, "Settings", "Settings", middle, new Vector2(0, -258), new Vector2(300, 60), Blue, 26);
            settingsButton.onClick.AddListener(() => OpenSettings());
            galleryButton = Pill(safe, "Gallery", GalleryTexts.Title, middle, new Vector2(0, -324), new Vector2(220, 52), Olive, 19);
            ((RectTransform)LabelOf(galleryButton).transform).anchoredPosition = new Vector2(0, 8);
            galleryLine = Label((RectTransform)galleryButton.transform, "Line", "", 14, Color.white, middle, new Vector2(0, -13), new Vector2(140, 20));
            galleryButton.onClick.AddListener(() => OpenGallery());
            tutorialButton = Pill(safe, "How To Play", TutorialTexts.Get(TutorialTexts.HomeButton), middle, new Vector2(0, -324), new Vector2(220, 52), new Color32(0xf2, 0x9a, 0x3a, 0xff), 20);
            tutorialButton.onClick.AddListener(() => PlayTutorial());
            weekly = WeeklyView.Build(root, this);
            endless = EndlessView.Build(root, this);
            gallery = GalleryView.Build(root, this);
            achievements = AchievementsView.Build(root); // last: over the rest
        }
    }
}
