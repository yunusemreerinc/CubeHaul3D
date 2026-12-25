using CubeHaul.Gameplay.Endless;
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
    /// The Endless mode's start and result page (Task 55, docs/ENDLESS.md), over Home: the best, the run being played or how
    /// the last one ended, what it pays, and Start or Continue. The stage is made in the background: the page waits for it
    /// and it opens by itself. Made at run time by <see cref="HomeView"/>, so a saved scene needs no change.
    /// </summary>
    public sealed class EndlessView : MonoBehaviour
    {
        static readonly Rgba BackgroundTop = Rgba.Of(PaletteColor.Parse("#3f5a7a"));
        static readonly Rgba BackgroundBottom = Rgba.Of(PaletteColor.Parse("#1f3149"));
        static readonly Color Grey = new Color32(0x7a, 0x84, 0x92, 0xff);
        static readonly Color Green = new Color32(0x3f, 0x9e, 0x48, 0xff);
        static readonly Color Red = new Color32(0xc8, 0x3a, 0x46, 0xff);
        static readonly Color Gold = new Color32(0xff, 0xd8, 0x5a, 0xff);
        static readonly Color Soft = new Color(1, 1, 1, 0.8f);

        HomeView home;
        RectTransform page;
        Text best, body, reward, note;
        Button backButton, playButton, endButton;
        bool waiting, sure;

        public bool IsOpen => page != null && page.gameObject.activeSelf;
        public Text Best => best;
        /// <summary>The run being played, else how the last one ended, else nothing.</summary>
        public Text Body => body;
        public Text Reward => reward;
        /// <summary>The rules, or that the stage could not be made.</summary>
        public Text Note => note;
        public Button BackButton => backButton;
        /// <summary>Start a run, or Continue.</summary>
        public Button PlayButton => playButton;
        /// <summary>End run, asked twice; only with a run.</summary>
        public Button EndButton => endButton;

        internal static EndlessView Build(RectTransform parent, HomeView home)
        {
            RectTransform rt = Child("Endless", parent);
            Stretch(rt);
            var view = rt.gameObject.AddComponent<EndlessView>();
            view.home = home;
            view.BuildPage(rt);
            return view;
        }

        /// <summary>Opens the page; a run's stage begins to be made at once. False without the mode.</summary>
        public bool Open()
        {
            EndlessService endless = home.Driver != null ? home.Driver.Endless : null;
            if (endless == null) return false;
            waiting = sure = false;
            page.gameObject.SetActive(true);
            endless.Prepare();
            Refresh();
            return true;
        }

        public bool Close()
        {
            if (!IsOpen) return false;
            waiting = sure = false;
            page.gameObject.SetActive(false);
            return true;
        }

        /// <summary>
        /// Start or Continue. The run's stage still under Home goes on as it was; else it opens on its start screen, once it
        /// is made. True when it opened now.
        /// </summary>
        public bool Play()
        {
            if (!IsOpen || waiting) return false;
            GameSessionDriver driver = home.Driver;
            EndlessService endless = driver.Endless;
            if (endless.Run == null) driver.StartEndless();
            else if (endless.IsCurrent(driver.EndlessStage))
            {
                home.Hide();
                return true;
            }
            sure = false;
            waiting = true;
            endless.Prepare();
            return Step();
        }

        /// <summary>End run: the first tap asks, the second ends it. True when it ended.</summary>
        public bool End()
        {
            if (!IsOpen || home.Driver.Endless.Run == null) return false;
            bool ended = sure && home.Driver.EndEndless();
            sure = !sure;
            if (ended) waiting = false;
            Refresh();
            home.RefreshEndless();
            return ended;
        }

        void Update()
        {
            if (waiting) Step();
        }

        bool Step()
        {
            GameSessionDriver driver = home.Driver;
            EndlessStage ready = driver.Endless.Ready;
            if (ready != null)
            {
                home.Hide();
                if (driver.PlayEndless(ready, true)) return true;
                home.Show();
                return false;
            }
            if (!driver.Endless.IsPreparing) waiting = false;
            Refresh();
            return false;
        }

        void Refresh()
        {
            EndlessService endless = home.Driver.Endless;
            EndlessState state = endless.State;
            Set(best, EndlessTexts.Best(state));
            Set(body, state.Run != null ? EndlessTexts.RunLine(state.Run, endless.Config) : state.HasLast ? EndlessTexts.LastRun(state) : "");
            Set(reward, EndlessTexts.Reward(endless));
            Set(note, !waiting && endless.HasFailed ? EndlessTexts.Failed : EndlessTexts.Rules);
            Set(LabelOf(playButton), waiting ? EndlessTexts.Preparing : endless.HasFailed ? EndlessTexts.TryAgain : state.Run != null ? EndlessTexts.Continue : EndlessTexts.Start);
            playButton.interactable = !waiting;
            endButton.gameObject.SetActive(state.Run != null);
            Set(LabelOf(endButton), sure ? EndlessTexts.EndRunSure : EndlessTexts.EndRun);
            endButton.targetGraphic.color = sure ? Red : Grey;
        }

        static void Set(Text label, string text)
        {
            if (label.text != text) label.text = text;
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
            Label(safe, "Title", EndlessTexts.Title, 28, Color.white, top, new Vector2(48, -46), new Vector2(250, 40));
            best = Label(safe, "Best", "", 20, Gold, top, new Vector2(0, -128), new Vector2(380, 30));
            body = Label(safe, "Run", "", 20, Color.white, top, new Vector2(0, -196), new Vector2(380, 64));
            reward = Label(safe, "Reward", "", 15, Gold, top, new Vector2(0, -250), new Vector2(380, 24));
            playButton = Pill(safe, "Play", EndlessTexts.Start, top, new Vector2(0, -320), new Vector2(300, 78), Green, 28);
            playButton.onClick.AddListener(() => Play());
            endButton = Pill(safe, "End", EndlessTexts.EndRun, top, new Vector2(0, -396), new Vector2(220, 50), Grey, 18);
            endButton.onClick.AddListener(() => End());
            note = Label(safe, "Note", "", 15, Soft, top, new Vector2(0, -472), new Vector2(390, 72));
            page.gameObject.SetActive(false);
        }
    }
}
