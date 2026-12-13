using CubeHaul.Gameplay.Flow;
using CubeHaul.Gameplay.Wild;
using CubeHaul.Presentation;
using CubeHaul.Presentation.Grid;
using CubeHaul.Presentation.Session;
using UnityEngine;
using UnityEngine.UI;
using static CubeHaul.UI.Menu.MenuWidgets;

namespace CubeHaul.UI.Wild
{
    /// <summary>
    /// The Wild Truck button (Task 34, docs/WILD_TRUCK.md). It shows only when the driver's Wild Truck mode is on (off
    /// by default: classic play has no such button and its bottom bar is unchanged); then the bar's middle buttons close
    /// up to make room for it. A press starts picking: the card at the top asks for a cube, and the next tap on the
    /// picture chooses it. A cube a truck can go for gets a Wild Truck at once; one that cannot (no road to it yet, a truck
    /// already on its way) says why and picking goes on; a tap off the picture, or the button again, cancels (it costs
    /// nothing). Picking also stops by itself when the game stops being played (won, stuck, paused, a menu, another
    /// level, an undo). When no Wild Truck can be sent at all the button looks spent and a press says why.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class WildTruckController : MonoBehaviour
    {
        public const float ShowSeconds = 2.5f;

        public static readonly Color Ready = new Color32(0xd9, 0x8e, 0x00, 0xff);
        public static readonly Color PickingColor = new Color32(0xb8, 0x4a, 0x1e, 0xff);
        static readonly Color Card = new Color32(0xfb, 0xf4, 0xe8, 0xf2);
        static readonly Color Ink = new Color32(0x4a, 0x36, 0x24, 0xff);

        /// <summary>The bottom bar's middle buttons, classic (center x, width, font size): +1 Slot, Hint, Undo.</summary>
        public static readonly (float x, float width, int font)[] ClassicBar = { (-68, 84, 18), (10, 64, 17), (78, 64, 17) };
        /// <summary>With the Wild Truck: +1 Slot, Hint, Undo, Wild, 4 apart, between Themes and Settings.</summary>
        public static readonly (float x, float width, int font)[] WildBar = { (-81, 62, 15), (-22, 48, 15), (31, 50, 15), (86, 52, 15) };

        [SerializeField] GameSessionDriver driver;
        [SerializeField] GridPresenter grid;
        [SerializeField] Camera view;
        [SerializeField] Button button;
        [SerializeField] RectTransform[] bar = new RectTransform[0];

        RectTransform root, card;
        Image catcher;
        Text text;
        Text label;
        float hideAt = -1;
        bool laidOutWild;
        bool laidOut;

        public Button Button => button;
        public Text Text => text;
        public bool CardShowing => card != null && card.gameObject.activeSelf;
        /// <summary>Waiting for the player to tap a cube.</summary>
        public bool Picking { get; private set; }
        /// <summary>What the last press or pick answered: None when a Wild Truck went.</summary>
        public WildBlock LastAnswer { get; private set; } = WildBlock.None;
        /// <summary>The full-screen catcher of the pick tap (on only while picking).</summary>
        public Image Catcher => catcher;

        /// <param name="barButtons">The bar's +1 Slot, Hint and Undo buttons, moved over when the Wild button shows.</param>
        public void Configure(GameSessionDriver gameDriver, GridPresenter cubes, Camera camera, Button wildButton, params RectTransform[] barButtons)
        {
            bool live = isActiveAndEnabled;
            if (live) OnDisable();
            driver = gameDriver;
            grid = cubes;
            view = camera;
            button = wildButton;
            bar = barButtons ?? new RectTransform[0];
            laidOut = false;
            if (live) OnEnable();
        }

        void Awake()
        {
            root = (RectTransform)transform;
            Build();
        }

        void OnEnable()
        {
            if (button != null) button.onClick.AddListener(OnPressed);
            if (driver != null)
            {
                driver.LevelStarted += OnLevelChanged;
                driver.Undone += OnLevelChanged;
            }
        }

        void OnDisable()
        {
            if (button != null) button.onClick.RemoveListener(OnPressed);
            if (driver != null)
            {
                driver.LevelStarted -= OnLevelChanged;
                driver.Undone -= OnLevelChanged;
            }
            StopPicking();
        }

        void OnPressed() => Press();

        void OnLevelChanged(GameSessionDriver d)
        {
            StopPicking();
            Hide();
        }

        /// <summary>
        /// A press of the button: starts picking (true), or cancels it, or says why no Wild Truck can go now.
        /// </summary>
        public bool Press()
        {
            if (driver == null) return false;
            if (Picking)
            {
                Cancel();
                return false;
            }
            WildBlock why = driver.WildBlocker;
            LastAnswer = why;
            if (why != WildBlock.None)
            {
                Show(WildTexts.Get(WildTexts.KeyOf(why)), true);
                return false;
            }
            Picking = true;
            if (catcher != null) catcher.gameObject.SetActive(true);
            Show(WildTexts.Get(WildTexts.Pick), false);
            return true;
        }

        /// <summary>Stops picking; nothing is sent or spent.</summary>
        public void Cancel()
        {
            if (!Picking) return;
            StopPicking();
            Show(WildTexts.Get(WildTexts.Cancelled), true);
        }

        /// <summary>
        /// A tap at <paramref name="screenPoint"/> while picking: a Wild Truck for the cube there (None), or why not. Off
        /// the picture it cancels (<see cref="WildBlock.NoCube"/>); on a cube that cannot be taken picking goes on.
        /// </summary>
        public WildBlock PickAt(Vector2 screenPoint)
        {
            if (!Picking || driver == null) return LastAnswer = WildBlock.NotPlaying;
            int cell = CellAt(screenPoint);
            if (cell < 0)
            {
                Cancel();
                return LastAnswer = WildBlock.NoCube;
            }
            return PickCell(cell);
        }

        /// <summary>The same for a cell of the board (tests, keyboard).</summary>
        public WildBlock PickCell(int cell)
        {
            if (!Picking || driver == null) return LastAnswer = WildBlock.NotPlaying;
            WildBlock why = driver.WildBlockerFor(cell);
            LastAnswer = why;
            if (why == WildBlock.None && driver.SendWildTruck(cell) != null)
            {
                StopPicking();
                Show(WildTexts.Get(WildTexts.Sent), true);
                return why;
            }
            if (why == WildBlock.None) why = LastAnswer = WildBlock.NoTruckLeft;
            bool aboutTheCube = why == WildBlock.NoCube || why == WildBlock.Claimed || why == WildBlock.Unreachable || why == WildBlock.NoTruckLeft;
            if (!aboutTheCube) StopPicking();
            // The reason stays up while picking goes on (the player tries another cube), then the request comes back.
            Show(WildTexts.Get(WildTexts.KeyOf(why)), true);
            return why;
        }

        /// <summary>The board cell under a screen point (on the cubes' top faces), or -1 off the picture.</summary>
        public int CellAt(Vector2 screenPoint)
        {
            if (grid == null || grid.Field == null || view == null) return -1;
            Transform g = grid.transform;
            var plane = new Plane(g.up, grid.TopCenter(0));
            Ray ray = view.ScreenPointToRay(screenPoint);
            if (!plane.Raycast(ray, out float at)) return -1;
            Vector3 local = g.InverseTransformPoint(ray.GetPoint(at));
            return grid.Field.CellAt(local.x / WorldMapper.UnitsPerDesign, -local.z / WorldMapper.UnitsPerDesign);
        }

        /// <summary>The screen point over the middle of a cell's cube (tests).</summary>
        public Vector2 ScreenPointOf(int cell) => view != null && grid != null ? (Vector2)view.WorldToScreenPoint(grid.TopCenter(cell)) : Vector2.zero;

        void StopPicking()
        {
            Picking = false;
            if (catcher != null && catcher.gameObject.activeSelf) catcher.gameObject.SetActive(false);
        }

        public void Hide()
        {
            hideAt = -1;
            if (card != null) card.gameObject.SetActive(false);
        }

        void Show(string value, bool forAWhile)
        {
            text.text = value;
            card.gameObject.SetActive(true);
            hideAt = forAWhile ? Time.unscaledTime + ShowSeconds : -1;
        }

        void Update()
        {
            bool on = driver != null && driver.WildTruckEnabled;
            if (!laidOut || laidOutWild != on) LayOutBar(on);
            if (driver == null || button == null) return;
            WildBlock why = driver.WildBlocker;
            // Picking ends by itself when the game stops being played.
            if (Picking && why != WildBlock.None) StopPicking();
            bool pressable = on && driver.Session != null && why != WildBlock.Locked && !driver.Paused && driver.Screen != FlowScreen.Start;
            if (button.interactable != pressable) button.interactable = pressable;
            Color c = Picking ? PickingColor : why == WildBlock.None ? Ready : SessionControls.SlotSpent;
            if (button.targetGraphic != null && button.targetGraphic.color != c) button.targetGraphic.color = c;
            string caption = Picking ? "Cancel" : WildTexts.Get(WildTexts.Button);
            if (label != null && label.text != caption) label.text = caption;
            if (hideAt >= 0 && Time.unscaledTime >= hideAt)
            {
                if (Picking) Show(WildTexts.Get(WildTexts.Pick), false);
                else Hide();
            }
        }

        /// <summary>The bar with or without the Wild button (the button hidden without it).</summary>
        void LayOutBar(bool wild)
        {
            laidOut = true;
            laidOutWild = wild;
            if (button != null && button.gameObject.activeSelf != wild) button.gameObject.SetActive(wild);
            (float x, float width, int font)[] spots = wild ? WildBar : ClassicBar;
            for (int k = 0; k < bar.Length && k < spots.Length; k++) Spot(bar[k], spots[k]);
            if (wild && button != null) Spot((RectTransform)button.transform, WildBar[3]);
        }

        static void Spot(RectTransform rt, (float x, float width, int font) spot)
        {
            if (rt == null) return;
            rt.anchoredPosition = new Vector2(spot.x, rt.anchoredPosition.y);
            rt.sizeDelta = new Vector2(spot.width, rt.sizeDelta.y);
            Text caption = rt.Find("Label") != null ? rt.Find("Label").GetComponent<Text>() : null;
            if (caption != null) caption.fontSize = spot.font;
        }

        void Build()
        {
            // The pick catcher first, under the card: the whole screen, invisible, taking the one tap.
            var catcherRt = Child("Pick Catcher", root);
            Stretch(catcherRt);
            catcher = catcherRt.gameObject.AddComponent<Image>();
            // Not fully clear: a canvas renderer that culls transparent meshes would leave it out, and with it its touches.
            catcher.color = new Color(0, 0, 0, 1 / 255f);
            catcher.raycastTarget = true;
            catcherRt.gameObject.AddComponent<WildPickCatcher>().Owner = this;
            catcherRt.gameObject.SetActive(false);

            RectTransform safe = Child("Safe", root);
            Stretch(safe);
            safe.gameObject.AddComponent<SafeAreaFitter>();
            card = Child("Wild Card", safe);
            Place(card, new Vector2(0.5f, 1), new Vector2(0, -160), new Vector2(340, 48));
            Image body = Rounded(card, "Body", Card, 16);
            Stretch(body.rectTransform);
            body.raycastTarget = false;
            text = Label(card, "Text", "", 15, Ink, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(320, 44));
            text.raycastTarget = false;
            card.gameObject.SetActive(false);
            if (button != null && button.transform.Find("Label") is Transform l) label = l.GetComponent<Text>();
        }

        void LateUpdate()
        {
            if (label == null && button != null && button.transform.Find("Label") is Transform l) label = l.GetComponent<Text>();
        }
    }
}
