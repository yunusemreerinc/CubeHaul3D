using CubeHaul.Gameplay.Endless;
using CubeHaul.Gameplay.Flow;
using CubeHaul.Presentation.Session;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static CubeHaul.UI.Menu.MenuWidgets;

namespace CubeHaul.UI.Menu
{
    /// <summary>
    /// One place for the screen flow (Task 30, docs/NAVIGATION.md): Home → Themes → Levels → a level → its result, and
    /// back. Reads the back key (Escape; Android's back button arrives as Escape) and does what
    /// <see cref="ScreenNavigation.OnBack"/> says, topmost first: the leave dialog, the settings, the garage's purchase
    /// question, the menu page, the garage (Task 41: back to Home), the achievements (Task 53), the weekly tasks (Task 54), the Endless page (Task 55) or the gallery (Task 57), the level.
    /// Leaving a level being played asks first ("Leave this level?"); the dialog takes every touch while it is open and
    /// the game waits. Leaving goes to the level's theme (its levels), or Home without themes.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class NavigationController : MonoBehaviour
    {
        static readonly Color Dim = new Color(0.08f, 0.1f, 0.16f, 0.62f);
        static readonly Color Card = new Color32(0xfb, 0xf4, 0xe8, 0xff);
        static readonly Color Ink = new Color32(0x4a, 0x36, 0x24, 0xff);
        static readonly Color Red = new Color32(0xe8, 0x42, 0x4f, 0xff);
        static readonly Color Green = new Color32(0x5c, 0xc4, 0x64, 0xff);

        [SerializeField] GameSessionDriver driver;
        [SerializeField] HomeView home;
        [SerializeField] ThemeMenuView menu;
        [SerializeField] SettingsView settings;
        [SerializeField, Tooltip("The truck garage (Task 41), or none.")]
        GarageView garage;
        [SerializeField, Tooltip("Read the back key (Escape, Android's back). Off: only HandleBack (tests).")]
        bool readBackKey = true;

        RectTransform dialog;
        Button leaveButton, stayButton;
        Text leaveHint;
        bool pausedBefore;

        public GameSessionDriver Driver => driver;
        public HomeView Home => home;
        public ThemeMenuView Menu => menu;
        public SettingsView Settings => settings;
        public GarageView Garage
        {
            get => garage;
            set => garage = value;
        }
        public bool LeaveDialogOpen => dialog != null && dialog.gameObject.activeSelf;
        public Button LeaveButton => leaveButton;
        public Button StayButton => stayButton;
        /// <summary>What leaving costs: the try, or in an endless run a retry (Task 55).</summary>
        public Text LeaveHint => leaveHint;
        public GameObject LeaveDialog => dialog != null ? dialog.gameObject : null;

        public bool ReadBackKey
        {
            get => readBackKey;
            set => readBackKey = value;
        }

        public void Configure(GameSessionDriver gameDriver, HomeView homeView, ThemeMenuView themeMenu, SettingsView settingsView)
        {
            driver = gameDriver;
            home = homeView;
            menu = themeMenu;
            settings = settingsView;
        }

        void Awake() => Build();

        void Update()
        {
            if (!readBackKey) return;
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame) HandleBack();
        }

        /// <summary>The screen showing: the topmost menu page, or Gameplay when none is over the level (settings aside).</summary>
        public ScreenRoute Current
        {
            get
            {
                if (garage != null && garage.IsOpen) return ScreenRoute.Garage;
                if (home != null && home.IsOpen)
                    return home.Achievements.IsOpen ? ScreenRoute.Achievements : home.Weekly.IsOpen ? ScreenRoute.Weekly : home.Endless.IsOpen ? ScreenRoute.Endless
                        : home.Gallery.IsOpen ? ScreenRoute.Gallery : ScreenRoute.Home;
                if (menu != null)
                    switch (menu.Page)
                    {
                        case MenuPage.Themes: return ScreenRoute.Themes;
                        case MenuPage.Levels: return ScreenRoute.Levels;
                        case MenuPage.Difficulties: return ScreenRoute.Difficulties;
                    }
                return ScreenRoute.Gameplay;
            }
        }

        public NavigationState State
        {
            get
            {
                bool game = driver != null && driver.Session != null;
                return new NavigationState(Current, game ? driver.Screen : FlowScreen.Start, settings != null && settings.IsOpen,
                    LeaveDialogOpen, home != null, game, garage != null && garage.ConfirmOpen, home != null && home.Gallery.CardOpen);
            }
        }

        /// <summary>The back key: does what <see cref="ScreenNavigation.OnBack"/> says for the screens showing now.</summary>
        public BackAction HandleBack()
        {
            BackAction action = ScreenNavigation.OnBack(State);
            switch (action)
            {
                case BackAction.CloseLeaveDialog: Stay(); break;
                case BackAction.CloseSettings: settings.Close(); break;
                case BackAction.MenuBack: menu.Back(); break;
                case BackAction.MenuToHome: menu.GoHome(); break;
                case BackAction.MenuToGame: menu.Close(); break;
                case BackAction.AskLeave: AskLeave(); break;
                case BackAction.LeaveLevel: LeaveLevel(); break;
                case BackAction.CloseGarageConfirm: garage.CancelPurchase(); break;
                case BackAction.GarageToHome: garage.Close(); break;
                case BackAction.CloseAchievements: home.Achievements.Close(); break;
                case BackAction.CloseWeekly: home.Weekly.Close(); break;
                case BackAction.CloseEndless: home.Endless.Close(); break;
                case BackAction.CloseGalleryCard: home.Gallery.CloseCard(); break;
                case BackAction.CloseGallery: home.Gallery.Close(); break;
            }
            return action;
        }

        /// <summary>"Leave this level?" over the level; false when it is open already or there is no level.</summary>
        public bool AskLeave()
        {
            if (LeaveDialogOpen || driver == null || driver.Session == null) return false;
            pausedBefore = driver.Paused;
            driver.Paused = true;
            leaveHint.text = driver.StageCostsRetry ? EndlessTexts.LeaveHint(driver.Endless.Run.Retries) : "This try is not kept.";
            dialog.gameObject.SetActive(true);
            return true;
        }

        /// <summary>The dialog's Stay (and the back key on it): the level goes on as it was.</summary>
        public bool Stay()
        {
            if (!LeaveDialogOpen) return false;
            dialog.gameObject.SetActive(false);
            if (driver != null) driver.Paused = pausedBefore;
            return true;
        }

        /// <summary>The dialog's Leave: the level is left (<see cref="LeaveLevel"/>). False when the dialog is not open.</summary>
        public bool ConfirmLeave()
        {
            if (!LeaveDialogOpen) return false;
            dialog.gameObject.SetActive(false);
            if (driver != null) driver.Paused = pausedBefore;
            return LeaveLevel();
        }

        /// <summary>
        /// Leaves the level (<see cref="GameSessionDriver.Leave"/>: back on its start screen, the progress as saved) for
        /// its theme's levels; without themes, Home (or the theme cards); an endless
        /// stage for the Endless page. False with no level.
        /// </summary>
        public bool LeaveLevel()
        {
            if (driver == null || driver.Session == null) return false;
            int theme = driver.ThemeIndex;
            bool endless = driver.IsEndless;
            driver.Leave();
            if (theme >= 0 && menu != null && menu.ShowLevels(theme)) return true;
            if (home != null)
            {
                home.Show();
                if (endless) home.OpenEndless();
                return true;
            }
            return menu != null && menu.ShowThemes();
        }

        void Build()
        {
            if (dialog != null) return;
            dialog = Child("Leave Dialog", transform);
            Stretch(dialog);
            var dim = dialog.gameObject.AddComponent<Image>();
            dim.color = Dim;
            dim.raycastTarget = true; // nothing under the dialog takes a touch
            RectTransform card = Child("Card", dialog);
            Place(card, new Vector2(0.5f, 0.5f), new Vector2(0, 10), new Vector2(320, 210));
            Image body = Rounded(card, "Body", Card, 22);
            Stretch(body.rectTransform);
            Label(card, "Title", "Leave this level?", 26, Ink, new Vector2(0.5f, 1), new Vector2(0, -42), new Vector2(280, 36));
            leaveHint = Label(card, "Hint", "This try is not kept.", 16, new Color(Ink.r, Ink.g, Ink.b, 0.7f), new Vector2(0.5f, 1), new Vector2(0, -80), new Vector2(280, 24));
            leaveButton = Pill(card, "Leave", "Leave", new Vector2(0.5f, 0), new Vector2(-73, 52), new Vector2(130, 58), Red, 24);
            leaveButton.onClick.AddListener(() => ConfirmLeave());
            stayButton = Pill(card, "Stay", "Stay", new Vector2(0.5f, 0), new Vector2(73, 52), new Vector2(130, 58), Green, 24);
            stayButton.onClick.AddListener(() => Stay());
            dialog.gameObject.SetActive(false);
        }
    }
}
