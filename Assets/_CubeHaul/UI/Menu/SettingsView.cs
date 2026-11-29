using System;
using System.Collections.Generic;
using CubeHaul.Gameplay.Settings;
using CubeHaul.Presentation.Feedback;
using CubeHaul.Presentation.Session;
using CubeHaul.Presentation.Settings;
using CubeHaul.UI.Hud;
using UnityEngine;
using UnityEngine.UI;

namespace CubeHaul.UI.Menu
{
    /// <summary>
    /// The settings panel (Task 23, docs/FEEDBACK.md): sound, music, vibration (where the device can), color symbols,
    /// reduced motion and the effects level, each a button showing its state. Opened from the bottom bar's Settings
    /// button and from the theme menu; the game waits while it is open. Every change is saved at once
    /// (<see cref="GameSettings"/>). Built at run time, over everything.
    /// </summary>
    public sealed class SettingsView : MonoBehaviour
    {
        /// <summary>One setting's row: its name and the button showing and changing its state.</summary>
        public sealed class Row
        {
            public string Key;
            public Text Name;
            public Button Button;
            public Image Body;
            public Text State;
        }

        static readonly Color On = new Color32(0x5c, 0xc4, 0x64, 0xff);
        static readonly Color Off = new Color32(0x8a, 0x90, 0x9b, 0xff);
        static readonly Color Card = new Color32(0xfb, 0xf4, 0xe8, 0xff);
        static readonly Color Ink = new Color32(0x4a, 0x36, 0x24, 0xff);
        static readonly Color Dim = new Color(0.08f, 0.1f, 0.16f, 0.62f);

        [SerializeField] GameSettings settings;
        [SerializeField] GameFeedback feedback;
        [SerializeField] GameSessionDriver driver;
        [SerializeField, Tooltip("The bottom bar's Settings button.")] Button openButton;
        [SerializeField, Tooltip("The theme menu: its themes page has a settings button too (built at run time).")] ThemeMenuView menu;

        RectTransform root, card;
        Button closeButton;
        readonly List<Row> rows = new List<Row>();
        readonly List<Button> hooked = new List<Button>();
        bool pausedBefore, listening;

        public bool IsOpen => root != null && root.gameObject.activeSelf;
        public IReadOnlyList<Row> Rows => rows;
        public Button CloseButton => closeButton;
        public Row RowOf(string key) => rows.Find(r => r.Key == key);

        public const string SoundKey = "sound", MusicKey = "music", VibrationKey = "vibration", SymbolsKey = "symbols", MotionKey = "motion", EffectsKey = "effects";

        public void Configure(GameSettings gameSettings, GameFeedback gameFeedback, GameSessionDriver gameDriver, Button open, ThemeMenuView themeMenu)
        {
            bool live = isActiveAndEnabled;
            if (live) Unhook();
            settings = gameSettings;
            feedback = gameFeedback;
            driver = gameDriver;
            openButton = open;
            menu = themeMenu;
            if (live) Hook();
        }

        // Built at run time, as the theme menu: nothing of it is saved in the scene.
        void Awake() => Build();

        void OnEnable() => Hook();

        // The theme menu builds its settings button in its own Awake: hooked here too, once every Awake has run.
        void Start() => Hook();

        void OnDisable() => Unhook();

        void Hook()
        {
            HookButton(openButton);
            HookButton(menu != null ? menu.SettingsButton : null);
            if (!listening && settings != null)
            {
                listening = true;
                settings.Changed += OnChanged;
            }
        }

        void HookButton(Button b)
        {
            if (b == null || hooked.Contains(b)) return;
            hooked.Add(b);
            b.onClick.AddListener(Open);
        }

        void Unhook()
        {
            foreach (Button b in hooked)
                if (b != null) b.onClick.RemoveListener(Open);
            hooked.Clear();
            if (listening && settings != null) settings.Changed -= OnChanged;
            listening = false;
        }

        public void Open()
        {
            if (root == null) Build();
            if (IsOpen) return;
            feedback?.ButtonPressed();
            pausedBefore = driver != null && driver.Paused;
            if (driver != null) driver.Paused = true;
            root.gameObject.SetActive(true);
            root.SetAsLastSibling();
            Refresh(settings != null ? settings.Current : new PlayerSettings());
        }

        public void Close()
        {
            if (!IsOpen) return;
            feedback?.ButtonPressed();
            root.gameObject.SetActive(false);
            if (driver != null) driver.Paused = pausedBefore;
        }

        /// <summary>Presses a row's button (what a tap does).</summary>
        public void Press(string key)
        {
            if (settings == null) return;
            feedback?.ButtonPressed();
            switch (key)
            {
                case SoundKey: settings.Change(s => s.Sound = !s.Sound); break;
                case MusicKey: settings.Change(s => s.Music = !s.Music); break;
                case VibrationKey: settings.Change(s => s.Vibration = !s.Vibration); break;
                case SymbolsKey: settings.Change(s => s.ColorSymbols = !s.ColorSymbols); break;
                case MotionKey: settings.Change(s => s.ReducedMotion = !s.ReducedMotion); break;
                case EffectsKey: settings.Change(s => s.Effects = PlayerSettings.Next(s.Effects)); break;
            }
        }

        void OnChanged(PlayerSettings s)
        {
            if (IsOpen) Refresh(s);
        }

        void Refresh(PlayerSettings s)
        {
            bool canVibrate = feedback != null && feedback.Haptics.Supported;
            foreach (Row r in rows)
            {
                switch (r.Key)
                {
                    case SoundKey: Show(r, s.Sound); break;
                    case MusicKey: Show(r, s.Music); break;
                    case VibrationKey:
                        if (canVibrate) Show(r, s.Vibration);
                        else
                        {
                            r.State.text = "No vibration";
                            r.Body.color = Off;
                            r.Button.interactable = false;
                        }
                        break;
                    case SymbolsKey: Show(r, s.ColorSymbols); break;
                    case MotionKey: Show(r, s.ReducedMotion); break;
                    case EffectsKey:
                        r.State.text = s.Effects == EffectsLevel.Full ? "Full" : s.Effects == EffectsLevel.Low ? "Low" : "Off";
                        r.Body.color = s.Effects == EffectsLevel.Full ? On : s.Effects == EffectsLevel.Low ? new Color32(0xf2, 0xa5, 0x16, 0xff) : Off;
                        break;
                }
            }
        }

        static void Show(Row r, bool on)
        {
            r.State.text = on ? "On" : "Off";
            r.Body.color = on ? On : Off;
            r.Button.interactable = true;
        }

        void Build()
        {
            if (root != null) return;
            root = Child("Settings", transform);
            Stretch(root);
            var dim = root.gameObject.AddComponent<Image>();
            dim.color = Dim;
            dim.raycastTarget = true; // the game and the menu under the panel take no touches
            card = Child("Card", root);
            Place(card, new Vector2(0.5f, 0.5f), new Vector2(0, 10), new Vector2(340, 470));
            Image cardImage = CrateWidget.ImageOf(card, "Body", UiShapes.Rounded, out RectTransform body);
            Stretch(body);
            cardImage.color = Card;
            cardImage.pixelsPerUnitMultiplier = UiShapes.RadiusMultiplier(22);
            Label(card, "Title", "Settings", 28, Ink, new Vector2(0.5f, 1), new Vector2(0, -36), new Vector2(240, 40));
            closeButton = Pill(card, "Close", "×", new Vector2(1, 1), new Vector2(-32, -34), new Vector2(40, 40), new Color32(0x3f, 0xb6, 0xf2, 0xff), 28);
            closeButton.onClick.AddListener(Close);

            (string key, string name)[] items =
            {
                (SoundKey, "Sound effects"),
                (MusicKey, "Music"),
                (VibrationKey, "Vibration"),
                (SymbolsKey, "Color symbols"),
                (MotionKey, "Reduce motion"),
                (EffectsKey, "Effects"),
            };
            for (int i = 0; i < items.Length; i++)
            {
                float y = -92 - i * 62;
                var row = new Row { Key = items[i].key };
                row.Name = Label(card, items[i].name, items[i].name, 19, Ink, new Vector2(0, 1), new Vector2(110, y), new Vector2(190, 40));
                row.Name.alignment = TextAnchor.MiddleLeft;
                row.Button = Pill(card, items[i].key, "On", new Vector2(1, 1), new Vector2(-78, y), new Vector2(124, 44), On, 18);
                row.Body = (Image)row.Button.targetGraphic;
                row.State = row.Button.transform.Find("Label").GetComponent<Text>();
                string key = items[i].key;
                row.Button.onClick.AddListener(() => Press(key));
                rows.Add(row);
            }
            Label(card, "Saved", "Saved on this device", 13, new Color(Ink.r, Ink.g, Ink.b, 0.6f), new Vector2(0.5f, 0), new Vector2(0, 24), new Vector2(300, 20));
            root.gameObject.SetActive(false);
        }

        static Button Pill(RectTransform parent, string name, string text, Vector2 anchor, Vector2 center, Vector2 size, Color color, int fontSize)
        {
            RectTransform rt = Child(name, parent);
            Place(rt, anchor, center, size);
            Image image = CrateWidget.ImageOf(rt, "Body", UiShapes.Rounded, out RectTransform b);
            Stretch(b);
            image.color = color;
            image.pixelsPerUnitMultiplier = UiShapes.RadiusMultiplier(size.y / 2);
            image.raycastTarget = true;
            var button = rt.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            Label(rt, "Label", text, fontSize, Color.white, new Vector2(0.5f, 0.5f), new Vector2(0, 1), size);
            return button;
        }

        static Text Label(RectTransform parent, string name, string text, int size, Color color, Vector2 anchor, Vector2 center, Vector2 box)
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
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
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
    }
}
