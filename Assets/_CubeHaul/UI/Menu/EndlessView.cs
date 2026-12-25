using System.Collections.Generic;
using CubeHaul.Gameplay.Difficulty;
using CubeHaul.Gameplay.Endless;
using CubeHaul.Gameplay.Grid;
using CubeHaul.Gameplay.Hud;
using CubeHaul.Levels;
using CubeHaul.Presentation.Session;
using CubeHaul.UI.Hud;
using UnityEngine;
using UnityEngine.UI;
using static CubeHaul.UI.Menu.MenuWidgets;

namespace CubeHaul.UI.Menu
{
    /// <summary>
    /// The Endless mode's start and result page (Task 55, docs/ENDLESS.md), over Home: the best, the run being played or how
    /// the last one ended, what it pays, the difficulty of the next run (Task 56, docs/DIFFICULTY_BANDS.md) and Start or Continue. The stage is made in the background: the page waits for it
    /// and it opens by itself. Made at run time by <see cref="HomeView"/>, so a saved scene needs no change.
    /// </summary>
    public sealed class EndlessView : MonoBehaviour
    {
        static readonly Rgba BackgroundTop = Rgba.Of(PaletteColor.Parse("#3f5a7a"));
        static readonly Rgba BackgroundBottom = Rgba.Of(PaletteColor.Parse("#1f3149"));
        static readonly Color Grey = new Color32(0x7a, 0x84, 0x92, 0xff);
        static readonly Color Green = new Color32(0x3f, 0x9e, 0x48, 0xff);
        static readonly Color Indigo = new Color32(0x5a, 0x55, 0xc8, 0xff);
        static readonly Color Red = new Color32(0xc8, 0x3a, 0x46, 0xff);
        static readonly Color Gold = new Color32(0xff, 0xd8, 0x5a, 0xff);
        static readonly Color Soft = new Color(1, 1, 1, 0.8f);

        HomeView home;
        RectTransform page;
        RectTransform picker;
        readonly List<Choice> choices = new List<Choice>();
        DifficultyBands shown;
        Text best, body, reward, note, describe;
        Button backButton, playButton, endButton;
        bool waiting, sure;

        /// <summary>One difficulty's button; the first is "Rising" (no id).</summary>
        public sealed class Choice
        {
            public string Id { get; internal set; }
            public Button Button { get; internal set; }
            internal Color Color;
        }

        public bool IsOpen => page != null && page.gameObject.activeSelf;
        public Text Best => best;
        /// <summary>The run being played, else how the last one ended, else nothing.</summary>
        public Text Body => body;
        public Text Reward => reward;
        /// <summary>The rules, or that the stage could not be made.</summary>
        public Text Note => note;
        /// <summary>The difficulties to choose from; none when the game has only the rising one.</summary>
        public IReadOnlyList<Choice> Choices => choices;
        /// <summary>The chosen difficulty by name, and what it is.</summary>
        public Text Description => describe;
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
            BuildChoices(endless.Bands);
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

        /// <summary>Chooses the next run's difficulty (null: rising). The run being played stays as it is. True when it changed.</summary>
        public bool Choose(string difficulty)
        {
            if (!IsOpen || waiting || !home.Driver.SelectEndlessDifficulty(difficulty)) return false;
            sure = false;
            Refresh();
            home.RefreshEndless();
            return true;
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
            Set(body, state.Run != null ? EndlessTexts.RunLine(state.Run, endless.Config, endless.RunBand) : state.HasLast ? EndlessTexts.LastRun(state) : "");
            Set(reward, EndlessTexts.Reward(endless));
            Set(note, waiting || !endless.HasFailed ? EndlessTexts.Rules : state.Run.Difficulty != null && endless.RunBand == null ? EndlessTexts.DifficultyGone : EndlessTexts.Failed);
            picker.gameObject.SetActive(choices.Count > 0);
            Set(describe, EndlessTexts.Describe(endless));
            foreach (Choice c in choices)
            {
                // The line under them names the chosen one: the color is not the only sign.
                c.Button.targetGraphic.color = c.Id == endless.Selected?.Id ? c.Color : Grey;
                c.Button.interactable = !waiting;
            }
            Set(LabelOf(playButton), waiting ? EndlessTexts.Preparing : endless.HasFailed ? EndlessTexts.TryAgain : state.Run != null ? EndlessTexts.Continue : EndlessTexts.Start);
            playButton.interactable = !waiting;
            endButton.gameObject.SetActive(state.Run != null);
            Set(LabelOf(endButton), sure ? EndlessTexts.EndRunSure : EndlessTexts.EndRun);
            endButton.targetGraphic.color = sure ? Red : Grey;
        }

        /// <summary>Side by side, the rising one first. Made again only when the difficulties are others.</summary>
        void BuildChoices(DifficultyBands bands)
        {
            if (bands == shown) return;
            shown = bands;
            foreach (Choice c in choices) Destroy(c.Button.gameObject);
            choices.Clear();
            if (bands == null) return;
            int n = bands.Bands.Count + 1;
            float step = 390f / n;
            for (int i = 0; i < n; i++)
            {
                DifficultyBand band = i > 0 ? bands.Bands[i - 1] : null;
                string id = band?.Id;
                Button b = Pill(picker, band?.Name ?? EndlessTexts.Rising, band?.Name ?? EndlessTexts.Rising, new Vector2(0.5f, 1), new Vector2((i - (n - 1) / 2f) * step, -24), new Vector2(step - 6, 48), Grey, 15);
                b.onClick.AddListener(() => Choose(id));
                choices.Add(new Choice { Id = id, Button = b, Color = band != null ? DifficultyChipColors.For(DifficultyLabels.FromWinRate(band.TargetWinRate)) : Indigo });
            }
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
            best = Label(safe, "Best", "", 20, Gold, top, new Vector2(0, -112), new Vector2(380, 30));
            body = Label(safe, "Run", "", 20, Color.white, top, new Vector2(0, -166), new Vector2(380, 64));
            reward = Label(safe, "Reward", "", 15, Gold, top, new Vector2(0, -214), new Vector2(380, 24));
            picker = Child("Difficulty", safe);
            Place(picker, top, new Vector2(0, -286), new Vector2(390, 108));
            describe = Label(picker, "Description", "", 14, Color.white, top, new Vector2(0, -80), new Vector2(390, 44));
            playButton = Pill(safe, "Play", EndlessTexts.Start, top, new Vector2(0, -388), new Vector2(300, 74), Green, 28);
            playButton.onClick.AddListener(() => Play());
            endButton = Pill(safe, "End", EndlessTexts.EndRun, top, new Vector2(0, -460), new Vector2(220, 50), Grey, 18);
            endButton.onClick.AddListener(() => End());
            note = Label(safe, "Note", "", 15, Soft, top, new Vector2(0, -530), new Vector2(390, 72));
            page.gameObject.SetActive(false);
        }
    }
}
