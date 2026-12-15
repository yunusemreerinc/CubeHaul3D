using System;
using CubeHaul.Gameplay.Themes;
using CubeHaul.Presentation.Scenery;
using CubeHaul.Presentation.Session;
using CubeHaul.Presentation.Trucks;
using UnityEngine;

namespace CubeHaul.Presentation.Themes
{
    /// <summary>
    /// Dresses the scene in the theme of the level being played (Task 20, docs/THEMES.md): the board's color, the
    /// table's tint and the truck model variant. Only the look: the game, its rules and the level are untouched (every
    /// theme plays on the same GameEngine). The player's truck is the model of the skin they chose (Task 38,
    /// docs/TRUCK_SKINS.md, through <see cref="TruckSkinLibrary"/>), the standard truck for the default skin; a skin
    /// of their own wins over a theme's truck variant, which is shown with the default skin (Task 41, docs/GARAGE.md).
    /// A truck variant the list does not name falls back to the player's truck. A skin chosen while trucks are out shows from the next level. The theme's environment
    /// (Task 39, docs/ENVIRONMENTS.md: its ground, light and decoration around the play area) is shown by the
    /// <see cref="EnvironmentView"/>; a theme without one shows the plain wooden table.
    /// </summary>
    public sealed class ThemeVisualApplier : MonoBehaviour
    {
        /// <summary>A truck model for a theme's truckVariant.</summary>
        [Serializable]
        public struct TruckVariant
        {
            public string Id;
            public TruckVisual Prefab;
        }

        [SerializeField] GameSessionDriver driver;
        [SerializeField] LayoutPreview preview;
        [SerializeField] TableView table;
        [SerializeField] TruckFleetView trucks;
        [SerializeField, Tooltip("Truck models by variant id (themes.json visual.truckVariant). \"standard\" is the player's truck (their skin).")]
        TruckVariant[] truckVariants = new TruckVariant[0];
        [SerializeField, Tooltip("The skins' truck models (Task 38). None: the one on the trucks' object, made if missing.")]
        TruckSkinLibrary skins;
        [SerializeField, Tooltip("The theme environments (Task 39). None: the one on the table's object, made in Play mode if missing.")]
        EnvironmentView environment;

        TruckVisual standard;
        bool standardKnown;

        /// <summary>The look applied last, or null.</summary>
        public ThemeVisual Applied { get; private set; }
        /// <summary>The theme applied last, or null (a level outside any theme: the default look).</summary>
        public ThemeDefinition AppliedTheme { get; private set; }

        public void Configure(GameSessionDriver gameDriver, LayoutPreview layoutPreview, TableView tableView, TruckFleetView fleet, TruckSkinLibrary skinModels = null,
            EnvironmentView environmentView = null)
        {
            environment = environmentView;
            if (isActiveAndEnabled && driver != null) Unsubscribe();
            driver = gameDriver;
            preview = layoutPreview;
            table = tableView;
            trucks = fleet;
            skins = skinModels;
            if (isActiveAndEnabled && driver != null) Subscribe();
        }

        /// <summary>The skins' truck models: the one set, else the one on the trucks' object (added in Play mode if missing).</summary>
        public TruckSkinLibrary Skins
        {
            get
            {
                if (skins == null && trucks != null)
                {
                    skins = trucks.GetComponent<TruckSkinLibrary>();
                    if (skins == null && Application.isPlaying) skins = trucks.gameObject.AddComponent<TruckSkinLibrary>();
                }
                return skins;
            }
        }

        /// <summary>
        /// The theme environments: the one set, else the one on the table's object (in Play mode added if missing, lit by
        /// the scene's sun and following its quality level: a scene saved before Task 39 gets its environments too).
        /// </summary>
        public EnvironmentView Environment
        {
            get
            {
                if (environment == null && table != null)
                {
                    environment = table.GetComponent<EnvironmentView>();
                    if (environment == null && Application.isPlaying)
                    {
                        environment = table.gameObject.AddComponent<EnvironmentView>();
                        Light sun = null;
                        foreach (Light l in FindObjectsByType<Light>(FindObjectsSortMode.None))
                            if (l.type == LightType.Directional) sun = l;
                        environment.Configure(table, sun, FindFirstObjectByType<Fx.VisualQualityApplier>(), table.BaseMaterial);
                    }
                }
                return environment;
            }
        }

        /// <summary>Adds or replaces the truck model of a variant.</summary>
        public void SetTruckVariant(string id, TruckVisual prefab)
        {
            for (int i = 0; i < truckVariants.Length; i++)
                if (truckVariants[i].Id == id)
                {
                    truckVariants[i].Prefab = prefab;
                    return;
                }
            Array.Resize(ref truckVariants, truckVariants.Length + 1);
            truckVariants[truckVariants.Length - 1] = new TruckVariant { Id = id, Prefab = prefab };
        }

        void OnEnable()
        {
            if (driver != null) Subscribe();
        }

        void OnDisable()
        {
            if (driver != null) Unsubscribe();
        }

        void Subscribe()
        {
            driver.LevelStarted += OnLevelStarted;
            driver.SkinChanged += OnSkinChanged;
        }

        void Unsubscribe()
        {
            driver.LevelStarted -= OnLevelStarted;
            driver.SkinChanged -= OnSkinChanged;
        }

        void OnLevelStarted(GameSessionDriver d) => Apply(d.CurrentTheme);

        // A skin chosen with no truck out (the menus, between levels) shows at once; else from the next level, since
        // changing the model sends every truck back.
        void OnSkinChanged(Gameplay.Garage.GarageService g)
        {
            if (trucks != null && Applied != null && trucks.ActiveCount == 0) trucks.UsePrefab(TruckFor(Applied.TruckVariant));
        }

        /// <summary>Dresses the scene for this theme; null: the default look.</summary>
        public void Apply(ThemeDefinition theme)
        {
            ThemeVisual v = theme?.Visual ?? new ThemeVisual();
            AppliedTheme = theme;
            Applied = v;
            if (preview != null) preview.SetBoardColor(ToColor(v.BoardColor));
            EnvironmentView env = Environment;
            if (env != null) env.Show(v.Environment, ToColor(v.TableTint));
            else if (table != null) table.SetTint(ToColor(v.TableTint));
            if (trucks != null)
            {
                _ = Standard;
                trucks.UsePrefab(TruckFor(v.TruckVariant));
            }
        }

        /// <summary>
        /// The truck model of a level whose theme names this variant (Task 41, <see cref="Gameplay.Garage.TruckLook"/>):
        /// the player's own skin first; with the default skin, the variant's model when the list has it; else the
        /// player's truck (<see cref="SkinTruck"/>).
        /// </summary>
        public TruckVisual TruckFor(string variant)
        {
            TruckVisual listed = null;
            foreach (TruckVariant t in truckVariants)
                if (t.Id == variant && t.Prefab != null)
                {
                    listed = t.Prefab;
                    break;
                }
            bool own = driver != null && driver.Garage != null && driver.Garage.HasOwnChoice;
            return Gameplay.Garage.TruckLook.Choose(listed != null, own) == Gameplay.Garage.TruckLookSource.Theme ? listed : SkinTruck();
        }

        /// <summary>The standard truck: the scene's own (the classic model).</summary>
        public TruckVisual Standard
        {
            get
            {
                if (!standardKnown && trucks != null)
                {
                    standard = trucks.Prefab;
                    standardKnown = true;
                }
                return standard;
            }
        }

        /// <summary>The model of the skin the player chose (Task 38); the standard truck for the default skin or without a driver.</summary>
        public TruckVisual SkinTruck()
        {
            TruckVisual s = Standard;
            if (driver == null) return s;
            string model = driver.EquippedSkin.Model;
            TruckSkinLibrary library = Skins;
            return library != null ? library.ModelFor(model, s) : s;
        }

        static Color ToColor(Gameplay.Grid.PaletteColor c) => new Color32(c.R, c.G, c.B, 255);
    }
}
