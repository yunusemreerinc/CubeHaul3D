using System.Collections.Generic;
using CubeHaul.Gameplay.Layout;
using CubeHaul.Levels;
using CubeHaul.Presentation;
using CubeHaul.Presentation.Feedback;
using CubeHaul.Presentation.Fx;
using CubeHaul.Presentation.Grid;
using CubeHaul.Presentation.Roads;
using CubeHaul.Presentation.Scenery;
using CubeHaul.Presentation.Session;
using CubeHaul.Presentation.Settings;
using CubeHaul.Presentation.Themes;
using CubeHaul.UI.Hud;
using CubeHaul.UI.Boss;
using CubeHaul.UI.Challenge;
using CubeHaul.UI.Economy;
using CubeHaul.UI.Hints;
using CubeHaul.UI.Shuffle;
using CubeHaul.UI.Undo;
using CubeHaul.UI.Wild;
using CubeHaul.UI.Menu;
using CubeHaul.UI.Tutorial;
using CubeHaul.Presentation.Trucks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace CubeHaul.UI
{
    /// <summary>
    /// Builds the game scene's objects (docs/SCENE_LAYOUT.md): the tilted orthographic camera, a light, the world with
    /// its layout preview, and the UI canvas (CanvasScaler 420 x 900 Expand, a safe-area root, the top bar and the bottom
    /// bar), plus an EventSystem for the Input System. The Editor's Create Game Scene menu saves the result as
    /// GameScene.unity; PlayMode tests build it directly.
    /// </summary>
    public static class GameSceneComposer
    {
        public static readonly Color Background = new Color32(0xf6, 0xef, 0xe4, 0xff);
        static readonly Color ButtonBlue = new Color32(0x3f, 0xb6, 0xf2, 0xff);
        static readonly Color ButtonGreen = new Color32(0x5c, 0xc4, 0x64, 0xff);
        static readonly Color Ink = new Color32(0xb5, 0x76, 0x3c, 0xff);

        /// <summary>What was built, for the Editor and tests.</summary>
        public sealed class Composition
        {
            public GameObject Root;
            public Camera Camera;
            public GameCameraRig Rig;
            public LayoutPreview Preview;
            public GridPresenter Grid;
            /// <summary>The game loop: a GameSession of the library's first level, auto-played until the tray takes touches.</summary>
            public GameSessionDriver Session;
            public SessionControls SessionControls;
            /// <summary>The touchable tray and the slots (Task 16), under the bars.</summary>
            public PlayAreaView PlayArea;
            /// <summary>The start, won and stuck screens over everything (Task 17).</summary>
            public GameFlowView Flow;
            /// <summary>Task 20: the theme cards and a theme's levels, over everything; and the themes' look in the scene.</summary>
            public ThemeMenuView Menu;
            /// <summary>The main menu (Task 30): where the game opens.</summary>
            public HomeView Home;
            /// <summary>The screen flow (Task 30): the back key, the leave dialog.</summary>
            public NavigationController Navigation;
            /// <summary>The truck garage (Task 41, docs/GARAGE.md), opened from Home.</summary>
            public GarageView Garage;
            /// <summary>The garage's 3D truck: a stage, layer and camera of its own (Task 41).</summary>
            public TruckPreview TruckPreview;
            public TutorialController Tutorial;
            public HintController Hints;
            public UndoController Undo;
            public WildTruckController Wild;
            public ShuffleController Shuffle;
            /// <summary>The coin economy's balance, prices and messages (Task 37); shows nothing unless the economy is on.</summary>
            public EconomyView Economy;
            /// <summary>A challenge level's tactic budget, costs and warnings (Task 49); shows nothing in a normal level.</summary>
            public ChallengeView Challenge;
            /// <summary>A boss's badge, stage changes and completion panel (Task 50); shows nothing in a normal level.</summary>
            public BossView Boss;
            public BoosterBar BoosterBar;
            public GameSettings Settings;
            public GameFeedback Feedback;
            public SettingsView SettingsPanel;
            public SettingsApplier SettingsApplier;
            public ThemeVisualApplier ThemeVisuals;
            public RoadDebugGizmos Roads;
            public TruckFleetView Trucks;
            /// <summary>The truck skins' models (Task 38), on the trucks' object: prefabs, else built at run time.</summary>
            public TruckSkinLibrary TruckSkins;
            /// <summary>Task 18: the 3D road, the particles, the quality level's effects.</summary>
            public RoadView Road;
            public ParticleFx Fx;
            public VisualQualityApplier Quality;
            public Light Sun;
            public TableView Table;
            /// <summary>The theme environments (Task 39): ground, light and decoration around the play area, on the table's object.</summary>
            public EnvironmentView Environment;
            public Canvas Canvas;
            public CanvasScaler Scaler;
            public SafeAreaFitter SafeArea;
            public RectTransform Header;
            public RectTransform Footer;
            /// <summary>Every button and label in the bars.</summary>
            public List<RectTransform> Controls = new List<RectTransform>();
        }

        public static Composition Compose(LevelLibrary library = null, Material cubeMaterial = null, TruckVisual truckPrefab = null, Material particleMaterial = null)
        {
            var c = new Composition { Root = new GameObject("Game") };

            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)) { tag = "MainCamera" };
            camGo.transform.SetParent(c.Root.transform, false);
            c.Camera = camGo.GetComponent<Camera>();
            c.Camera.clearFlags = CameraClearFlags.SolidColor;
            c.Camera.backgroundColor = Background;
            c.Rig = camGo.AddComponent<GameCameraRig>();
            // The garage's preview has a layer of its own (Task 41): the game's camera never draws it.
            c.Camera.cullingMask &= ~(1 << TruckPreview.Layer);

            // Task 18: a warm sun from the upper left (cube-hunt lights its cubes from the top left), soft shadows on High,
            // and a warm three-colour ambient so the shaded sides stay colourful, not grey.
            var light = new GameObject("Directional Light", typeof(Light));
            light.transform.SetParent(c.Root.transform, false);
            light.transform.rotation = Quaternion.Euler(52f, -38f, 0f);
            Light l = light.GetComponent<Light>();
            l.type = LightType.Directional;
            l.color = new Color(1f, 0.96f, 0.9f);
            l.intensity = 1.15f;
            l.shadows = LightShadows.Soft;
            l.shadowStrength = 0.55f;
            c.Sun = l;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.86f, 0.84f, 0.8f);
            RenderSettings.ambientEquatorColor = new Color(0.72f, 0.66f, 0.6f);
            RenderSettings.ambientGroundColor = new Color(0.5f, 0.42f, 0.36f);

            var world = new GameObject("World");
            world.transform.SetParent(c.Root.transform, false);
            // The wooden table under everything (cube-hunt's planked background).
            var tableGo = new GameObject("Table");
            tableGo.transform.SetParent(world.transform, false);
            tableGo.SetActive(false);
            c.Table = tableGo.AddComponent<TableView>();
            c.Table.BaseMaterial = cubeMaterial;
            c.Environment = tableGo.AddComponent<EnvironmentView>();
            tableGo.SetActive(true);

            var previewGo = new GameObject("Layout Preview");
            previewGo.transform.SetParent(world.transform, false);
            previewGo.SetActive(false);
            c.Preview = previewGo.AddComponent<LayoutPreview>();
            c.Preview.Library = library;
            c.Preview.ShowField = false; // the GridPresenter draws the cubes
            c.Preview.ShowDockAndTray = false; // the UI draws the slots and the tray
            c.Preview.ShowRamp = false; // the RoadView draws the ramp's portal
            previewGo.SetActive(true);

            var gridGo = new GameObject("Grid");
            gridGo.transform.SetParent(world.transform, false);
            gridGo.SetActive(false);
            c.Grid = gridGo.AddComponent<GridPresenter>();
            c.Grid.Library = library;
            c.Grid.CubeMaterial = cubeMaterial;
            c.Rig.GridView = c.Grid; // stacked cubes (Task 46) make the board taller: the camera keeps their tops in view
            var trucksGo = new GameObject("Trucks");
            trucksGo.transform.SetParent(world.transform, false);
            c.Trucks = trucksGo.AddComponent<TruckFleetView>();
            c.Trucks.Prefab = truckPrefab;
            c.TruckSkins = trucksGo.AddComponent<TruckSkinLibrary>();
            // The garage's 3D truck (Task 41): its own stage far from the board, its own camera; nothing from the pool.
            var truckPreviewGo = new GameObject("Truck Preview");
            truckPreviewGo.transform.SetParent(c.Root.transform, false);
            c.TruckPreview = truckPreviewGo.AddComponent<TruckPreview>();
            c.TruckPreview.Configure(c.TruckSkins, truckPrefab);

            gridGo.SetActive(true);

            var sessionGo = new GameObject("Game Loop");
            sessionGo.transform.SetParent(c.Root.transform, false);
            c.Session = sessionGo.AddComponent<GameSessionDriver>();
            c.Session.Configure(c.Grid, c.Trucks, library);
            // Task 23: the player's settings, and the sound, music and vibration that follow the session.
            c.Settings = sessionGo.AddComponent<GameSettings>();
            c.Feedback = sessionGo.AddComponent<GameFeedback>();
            c.Feedback.Configure(c.Session, c.Settings);
            c.ThemeVisuals = sessionGo.AddComponent<ThemeVisualApplier>();
            c.ThemeVisuals.Configure(c.Session, c.Preview, c.Table, c.Trucks, c.TruckSkins, c.Environment);

            var roadGo = new GameObject("Road");
            roadGo.transform.SetParent(world.transform, false);
            roadGo.SetActive(false);
            c.Road = roadGo.AddComponent<RoadView>();
            c.Road.Configure(c.Session, library, cubeMaterial);
            c.Road.Grid = c.Grid; // the doors of road openings follow the game's board (Task 47)
            roadGo.SetActive(true);

            var fxGo = new GameObject("Effects");
            fxGo.transform.SetParent(world.transform, false);
            c.Fx = fxGo.AddComponent<ParticleFx>();
            c.Fx.Material = particleMaterial;
            c.Trucks.Fx = c.Fx;
            c.Quality = fxGo.AddComponent<VisualQualityApplier>();
            c.Quality.Configure(l, c.Trucks, c.Fx, c.Session);
            c.Environment.Configure(c.Table, l, c.Quality, cubeMaterial, particleMaterial);

            var roadsGo = new GameObject("Road Debug");
            roadsGo.transform.SetParent(world.transform, false);
            c.Roads = roadsGo.AddComponent<RoadDebugGizmos>();
            c.Roads.Configure(c.Grid, library);

            BuildUi(c, library);

            if (Object.FindFirstObjectByType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
                es.transform.SetParent(c.Root.transform, false);
            }
            return c;
        }

        static void BuildUi(Composition c, LevelLibrary library)
        {
            var canvasGo = new GameObject("UI", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(c.Root.transform, false);
            c.Canvas = canvasGo.GetComponent<Canvas>();
            c.Canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            c.Scaler = canvasGo.GetComponent<CanvasScaler>();
            c.Scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            c.Scaler.referenceResolution = new Vector2((float)DesignLayout.Width, (float)DesignLayout.Height);
            c.Scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

            // The tray and the slots first, so the bars draw over them. Laid out where the world shows them, not in the safe area.
            RectTransform play = Rect("Play Area", canvasGo.transform);
            c.PlayArea = play.gameObject.AddComponent<PlayAreaView>();
            c.PlayArea.Configure(c.Session, c.Rig);

            RectTransform safe = Rect("Safe Area", canvasGo.transform);
            Stretch(safe);
            c.SafeArea = safe.gameObject.AddComponent<SafeAreaFitter>();

            // Top bar: main.ts drawTopBar, in design units. Left buttons keep their distance from the left edge, right ones
            // from the right edge, the title stays centered between them.
            c.Header = Rect("Top Bar", safe);
            c.Header.anchorMin = new Vector2(0, 1);
            c.Header.anchorMax = new Vector2(1, 1);
            c.Header.pivot = new Vector2(0.5f, 1);
            c.Header.sizeDelta = new Vector2(0, (float)DesignLayout.HeaderHeight);
            c.Header.anchoredPosition = Vector2.zero;
            c.Controls.Add(Button(c.Header, "Restart", "R", new Vector2(0, 1), new Vector2(30, -32), new Vector2(34, 34), ButtonBlue, 18));
            c.Controls.Add(Button(c.Header, "Previous", "<", new Vector2(0, 1), new Vector2(70, -32), new Vector2(30, 30), ButtonBlue, 18));
            c.Controls.Add(Button(c.Header, "Next", ">", new Vector2(1, 1), new Vector2(-120, -32), new Vector2(30, 30), ButtonBlue, 18));
            RectTransform speed = Button(c.Header, "Speed", "1x", new Vector2(1, 1), new Vector2(-53, -33), new Vector2(82, 38), ButtonBlue, 17);
            c.Controls.Add(speed);
            string title = "1/10 · Level";
            DifficultyLabel label = DifficultyLabel.Easy;
            if (!ReferenceEquals(library, null) && library == null)
                Debug.LogWarning("CubeHaul: the level library given to the scene composer has been unloaded (a destroyed object); "
                    + "the top bar keeps its placeholder title and the preview shows a checkerboard. Load the library after opening the scene.");
            if (library != null)
            {
                LevelRepository repo = library.Load();
                if (repo.HasErrors || repo.Count == 0)
                    Debug.LogWarning($"CubeHaul: the level library \"{library.name}\" gave {repo.Count} levels; the top bar keeps its placeholder title."
                        + (repo.HasErrors ? "\n" + new LevelLoadException(repo.Errors).Message : ""));
                else
                {
                    LevelDefinition first = repo.GetAt(0);
                    title = $"1/{repo.Count} · {first.Name}";
                    if (first.DifficultyMetadata != null) label = first.DifficultyMetadata.Label;
                }
            }
            RectTransform titleRect = Label(c.Header, "Title", title, new Vector2(0.5f, 1), new Vector2(-25, -24), new Vector2(190, 24), 18, Ink);
            c.Controls.Add(titleRect);
            RectTransform chip = Button(c.Header, "Difficulty", DifficultyLabels.ToJson(label), new Vector2(0.5f, 1), new Vector2(-25, -46.5f), new Vector2(64, 17),
                DifficultyChipColors.For(label), 11);
            Object.DestroyImmediate(chip.GetComponent<Button>());
            c.Controls.Add(chip);

            // Bottom bar: "+1 Slot" (main.ts drawBottomBar; without "Your image", not in v1) and, beside it, Hint (Task 32)
            // and Undo (Task 33), between Themes and Settings. +1 Slot is narrower than main.ts's 176 to make room.
            c.Footer = Rect("Bottom Bar", safe);
            c.Footer.anchorMin = new Vector2(0, 0);
            c.Footer.anchorMax = new Vector2(1, 0);
            c.Footer.pivot = new Vector2(0.5f, 0);
            c.Footer.sizeDelta = new Vector2(0, (float)DesignLayout.FooterHeight);
            c.Footer.anchoredPosition = Vector2.zero;
            RectTransform slot = Button(c.Footer, "Add Slot", "+1 Slot", new Vector2(0.5f, 0), new Vector2(-68, 6 + 27), new Vector2(84, 54), ButtonGreen, 18);
            c.Controls.Add(slot);
            RectTransform hint = Button(c.Footer, "Hint", "Hint", new Vector2(0.5f, 0), new Vector2(10, 6 + 27), new Vector2(64, 54), HintOrange, 17);
            c.Controls.Add(hint);
            RectTransform undoButton = Button(c.Footer, "Undo", "Undo", new Vector2(0.5f, 0), new Vector2(78, 6 + 27), new Vector2(64, 54), UndoController.Ready, 17);
            c.Controls.Add(undoButton);
            // Task 34: the Wild Truck, and Task 35: the Shuffle, each hidden unless its mode is on (BoosterBar lays the bar
            // out for them then). Not in Controls: a hidden one would overlap where the others are.
            RectTransform wildButton = Button(c.Footer, "Wild", "Wild", new Vector2(0.5f, 0), new Vector2(86, 6 + 27), new Vector2(52, 54), WildTruckController.Ready, 15);
            wildButton.gameObject.SetActive(false);
            RectTransform shuffleButton = Button(c.Footer, "Shuffle", "Shuffle", new Vector2(0.5f, 0), new Vector2(79, 6 + 27), new Vector2(66, 54), ShuffleController.Ready, 14);
            shuffleButton.gameObject.SetActive(false);
            c.BoosterBar = c.Footer.gameObject.AddComponent<BoosterBar>();
            c.BoosterBar.Configure(c.Session, slot, hint, undoButton, wildButton, shuffleButton);
            // Task 20: the theme menu, at the left of the bottom bar.
            RectTransform themes = Button(c.Footer, "Themes", "Themes", new Vector2(0, 0), new Vector2(54, 6 + 27), new Vector2(80, 44), Purple, 16);
            c.Controls.Add(themes);
            // Task 23: the settings, at the right of the bottom bar.
            RectTransform options = Button(c.Footer, "Settings", "Settings", new Vector2(1, 0), new Vector2(-54, 6 + 27), new Vector2(80, 44), Purple, 15);
            c.Controls.Add(options);

            c.SessionControls = c.Canvas.gameObject.AddComponent<SessionControls>();
            c.SessionControls.Configure(c.Session, speed.GetComponent<Button>(), speed.Find("Label").GetComponent<Text>(),
                c.Header.Find("Restart").GetComponent<Button>(), slot.GetComponent<Button>());
            c.SessionControls.ConfigureLevels(c.Header.Find("Previous").GetComponent<Button>(), c.Header.Find("Next").GetComponent<Button>(),
                titleRect.GetComponent<Text>(), chip.GetComponent<Image>(), chip.Find("Label").GetComponent<Text>());

            // The coins and the prices (Task 37, docs/ECONOMY.md), under the hint's card; their messages go on a layer over
            // the end panels, made below.
            RectTransform economyLayer = Rect("Economy", canvasGo.transform);
            Stretch(economyLayer);
            c.Economy = economyLayer.gameObject.AddComponent<EconomyView>();

            // The hint's ring and text over the play area, under the end panels (Task 32, docs/HINTS.md).
            RectTransform hints = Rect("Hints", canvasGo.transform);
            Stretch(hints);
            c.Hints = hints.gameObject.AddComponent<HintController>();
            c.Hints.Configure(c.Session, c.PlayArea, hint.GetComponent<Button>(), c.Settings);

            BuildOverlay(c, canvasGo.transform);

            // A boss (Task 50, docs/BOSS.md): over the end panels' dim layer, under the menus and the leave dialog.
            RectTransform bossLayer = Rect("Boss", canvasGo.transform);
            Stretch(bossLayer);
            c.Boss = bossLayer.gameObject.AddComponent<BossView>();
            c.Boss.Configure(c.Session, c.Quality, c.Settings);
            c.Flow.BossView = c.Boss;

            // Undo's reason card, over the end panels (its stuck panel button is one of them), Task 33, docs/UNDO.md.
            RectTransform undoLayer = Rect("Undo", canvasGo.transform);
            Stretch(undoLayer);
            c.Undo = undoLayer.gameObject.AddComponent<UndoController>();
            c.Undo.Configure(c.Session, undoButton.GetComponent<Button>(), c.Flow.UndoButton);

            // The Wild Truck's pick catcher and card (Task 34, docs/WILD_TRUCK.md), over the game, under the tutorial.
            RectTransform wildLayer = Rect("Wild Truck", canvasGo.transform);
            Stretch(wildLayer);
            c.Wild = wildLayer.gameObject.AddComponent<WildTruckController>();
            c.Wild.Configure(c.Session, c.Grid, c.Camera, wildButton.GetComponent<Button>());

            // The Shuffle's card (Task 35, docs/SHUFFLE.md), beside the Wild Truck's.
            RectTransform shuffleLayer = Rect("Shuffle", canvasGo.transform);
            Stretch(shuffleLayer);
            c.Shuffle = shuffleLayer.gameObject.AddComponent<ShuffleController>();
            c.Shuffle.Configure(c.Session, shuffleButton.GetComponent<Button>());

            // The economy's messages (Task 37): why +1 Slot could not be bought, the coins a win paid.
            RectTransform economyMessages = Rect("Economy Messages", canvasGo.transform);
            Stretch(economyMessages);
            c.Economy.Configure(c.Session, economyMessages, slot.GetComponent<Button>(), hint.GetComponent<Button>(), undoButton.GetComponent<Button>(),
                wildButton.GetComponent<Button>(), shuffleButton.GetComponent<Button>());

            // A challenge's tactic budget (Task 49, docs/CHALLENGE.md): the points left, each tactic's cost beside its coin
            // price, and the warnings, on a layer of their own over the end panels.
            RectTransform challengeLayer = Rect("Challenge", canvasGo.transform);
            Stretch(challengeLayer);
            c.Challenge = challengeLayer.gameObject.AddComponent<ChallengeView>();
            c.Challenge.Configure(c.Session, null, slot.GetComponent<Button>(), hint.GetComponent<Button>(), undoButton.GetComponent<Button>(),
                wildButton.GetComponent<Button>(), shuffleButton.GetComponent<Button>());

            // The tutorial over the game and its panels, under the menus (Task 31, docs/TUTORIAL.md).
            RectTransform tutorial = Rect("Tutorial", canvasGo.transform);
            Stretch(tutorial);
            c.Tutorial = tutorial.gameObject.AddComponent<TutorialController>();

            // The theme menu over everything (Task 20). It builds its pages at run time from the level catalog.
            RectTransform menu = Rect("Theme Menu", canvasGo.transform);
            Stretch(menu);
            c.Menu = menu.gameObject.AddComponent<ThemeMenuView>();
            c.Menu.Configure(c.Session, themes.GetComponent<Button>());
            c.Flow.Menu = c.Menu;

            // Home over the game and the menu (Task 30, docs/NAVIGATION.md); the settings open over it.
            RectTransform home = Rect("Home", canvasGo.transform);
            Stretch(home);
            c.Home = home.gameObject.AddComponent<HomeView>();
            c.Menu.Home = c.Home;

            // The truck garage over Home (Task 41, docs/GARAGE.md); the settings and the back key stay over it.
            RectTransform garage = Rect("Garage", canvasGo.transform);
            Stretch(garage);
            c.Garage = garage.gameObject.AddComponent<GarageView>();

            // The settings panel over everything (Task 23), and what puts the settings to work.
            RectTransform panel = Rect("Settings Panel", canvasGo.transform);
            Stretch(panel);
            c.SettingsPanel = panel.gameObject.AddComponent<SettingsView>();
            c.SettingsPanel.Configure(c.Settings, c.Feedback, c.Session, options.GetComponent<Button>(), c.Menu);
            c.SettingsApplier = canvasGo.AddComponent<SettingsApplier>();
            c.SettingsApplier.Configure(c.Settings, c.Grid, c.PlayArea, c.Trucks, c.Quality);
            c.Home.Configure(c.Session, c.Menu, c.SettingsPanel);
            c.Tutorial.Configure(c.Session, c.PlayArea, c.SessionControls, c.Home, c.Menu, c.Settings);
            c.Home.Tutorial = c.Tutorial;
            c.Garage.Configure(c.Session, c.Home, c.TruckPreview, c.Settings, c.Quality);
            c.Home.Garage = c.Garage;

            // The screen flow over everything: the back key and the leave dialog (Task 30).
            RectTransform navigation = Rect("Navigation", canvasGo.transform);
            Stretch(navigation);
            c.Navigation = navigation.gameObject.AddComponent<NavigationController>();
            c.Navigation.Configure(c.Session, c.Home, c.Menu, c.SettingsPanel);
            c.Navigation.Garage = c.Garage;
            c.Boss.Navigation = c.Navigation;
        }

        static readonly Color PanelCard = new Color32(0xfb, 0xf4, 0xe8, 0xff);
        static readonly Color PanelBody = new Color32(0x8a, 0x64, 0x40, 0xff);
        static readonly Color Purple = new Color32(0x8f, 0x7c, 0xf0, 0xff);
        static readonly Color HintOrange = new Color32(0xf2, 0x9a, 0x3a, 0xff);
        static readonly Color Red = new Color32(0xe8, 0x42, 0x4f, 0xff);

        /// <summary>
        /// main.ts drawOverlay / panel, in design units: the dim layer over the whole screen (it takes every touch), and a
        /// 320-wide card 60 above the middle with its title, a line of text and its buttons (54 high, 74 from the bottom).
        /// </summary>
        static void BuildOverlay(Composition c, Transform canvas)
        {
            RectTransform overlay = Rect("Overlay", canvas);
            Stretch(overlay);
            RectTransform dim = Rect("Blocker", overlay);
            Stretch(dim);
            var dimImage = dim.gameObject.AddComponent<Image>();
            dimImage.color = new Color(40 / 255f, 25 / 255f, 10 / 255f, 0.45f);
            dimImage.raycastTarget = true;

            RectTransform start = Panel(overlay, "Start Panel", "1/10 · Level", "Tap a crate at the front of the tray: its trucks haul away the cubes of its color.", Purple, out Text startTitle);
            RectTransform play = PanelButton(start, "Play", "Play", ButtonGreen, 0, 200);
            // Task 36: taller, for the stars between the title and the text (why these stars, and the best).
            RectTransform won = Panel(overlay, "Won Panel", "Picture complete!", GameFlowView.PlainWonBody, ButtonGreen, out _, WonPanelHeight);
            RectTransform next = PanelButton(won, "Next Level", "Next level", ButtonGreen, 0, 200);
            StarRow wonStars = StarRow.Build(won, "Stars", new Vector2(0.5f, 1), new Vector2(0, -88), 36, 8);
            RectTransform wonBody = (RectTransform)won.Find("Body");
            wonBody.anchoredPosition = new Vector2(0, -136);
            RectTransform stuck = Panel(overlay, "Stuck Panel", "Out of moves", "Every slot is waiting for a color that can't be reached.", Red, out _);
            RectTransform addSlot = PanelButton(stuck, "Add Slot", "+1 Slot", ButtonGreen, -73, 130);
            RectTransform retry = PanelButton(stuck, "Retry", "Retry", Purple, 73, 130);
            // Task 33: undo the move that got the game stuck; shown and laid out by GameFlowView when it can be undone.
            RectTransform undo = PanelButton(stuck, "Undo", "Undo", UndoController.Ready, -98, 92);

            c.Flow = overlay.gameObject.AddComponent<GameFlowView>();
            c.Flow.Configure(c.Session, dim.gameObject, start.gameObject, won.gameObject, stuck.gameObject, startTitle,
                play.GetComponent<Button>(), next.GetComponent<Button>(), next.Find("Label").GetComponent<Text>(),
                addSlot.GetComponent<Button>(), retry.GetComponent<Button>());
            // Hidden until the game asks for them (GameFlowView shows the one for the current screen).
            c.Flow.ConfigureUndo(undo.GetComponent<Button>());
            c.Flow.ConfigureStars(wonStars, wonBody.GetComponent<Text>());
            foreach (RectTransform panel in new[] { start, won, stuck }) panel.gameObject.SetActive(false);
            dim.gameObject.SetActive(false);
        }

        /// <summary>The won panel's height (Task 36: the stars); the others are 220.</summary>
        public const float WonPanelHeight = 260;

        static RectTransform Panel(RectTransform parent, string name, string title, string body, Color tone, out Text titleText, float h = 220)
        {
            const float w = 320;
            RectTransform card = Rect(name, parent);
            card.anchorMin = card.anchorMax = new Vector2(0.5f, 0.5f);
            card.pivot = new Vector2(0.5f, 0.5f);
            card.sizeDelta = new Vector2(w, h);
            card.anchoredPosition = new Vector2(0, 60);
            var image = card.gameObject.AddComponent<Image>();
            image.color = PanelCard;
            RectTransform t = Label(card, "Title", title, new Vector2(0.5f, 1), new Vector2(0, -44), new Vector2(w - 36, 36), 27, tone);
            titleText = t.GetComponent<Text>();
            RectTransform b = Label(card, "Body", body, new Vector2(0.5f, 1), new Vector2(0, -92), new Vector2(w - 40, 44), 15, PanelBody);
            b.GetComponent<Text>().fontStyle = FontStyle.Normal;
            return card;
        }

        static RectTransform PanelButton(RectTransform card, string name, string text, Color color, float x, float width) =>
            Button(card, name, text, new Vector2(0.5f, 0), new Vector2(x, 74 - 27), new Vector2(width, 54), color, 20);

        static RectTransform Rect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = 5; // UI
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            return rt;
        }

        static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        /// <summary>A button centered at <paramref name="center"/> from its anchor, in design units.</summary>
        static RectTransform Button(RectTransform parent, string name, string text, Vector2 anchor, Vector2 center, Vector2 size, Color color, int fontSize)
        {
            RectTransform rt = Rect(name, parent);
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = center;
            rt.sizeDelta = size;
            var image = rt.gameObject.AddComponent<Image>();
            image.color = color;
            rt.gameObject.AddComponent<Button>().targetGraphic = image;
            RectTransform caption = Label(rt, "Label", text, new Vector2(0.5f, 0.5f), Vector2.zero, size, fontSize, Color.white);
            caption.anchorMin = Vector2.zero;
            caption.anchorMax = Vector2.one;
            caption.offsetMin = Vector2.zero;
            caption.offsetMax = Vector2.zero;
            return rt;
        }

        static RectTransform Label(RectTransform parent, string name, string text, Vector2 anchor, Vector2 center, Vector2 size, int fontSize, Color color)
        {
            RectTransform rt = Rect(name, parent);
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = center;
            rt.sizeDelta = size;
            var t = rt.gameObject.AddComponent<Text>();
            t.font = Hud.UiFonts.Label;
            t.text = text;
            t.fontSize = fontSize;
            t.fontStyle = Hud.UiFonts.LabelStyle;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = color;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Truncate;
            t.resizeTextForBestFit = true;
            t.resizeTextMinSize = 8;
            t.resizeTextMaxSize = fontSize;
            t.raycastTarget = false;
            return rt;
        }
    }
}
