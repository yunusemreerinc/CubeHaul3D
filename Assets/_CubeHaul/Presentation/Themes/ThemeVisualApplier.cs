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
    /// theme plays on the same GameEngine). A truck variant the list does not name falls back to the standard truck.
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
        [SerializeField, Tooltip("Truck models by variant id (themes.json visual.truckVariant). \"standard\" is the scene's own truck.")]
        TruckVariant[] truckVariants = new TruckVariant[0];

        TruckVisual standard;
        bool standardKnown;

        /// <summary>The look applied last, or null.</summary>
        public ThemeVisual Applied { get; private set; }
        /// <summary>The theme applied last, or null (a level outside any theme: the default look).</summary>
        public ThemeDefinition AppliedTheme { get; private set; }

        public void Configure(GameSessionDriver gameDriver, LayoutPreview layoutPreview, TableView tableView, TruckFleetView fleet)
        {
            if (isActiveAndEnabled && driver != null) driver.LevelStarted -= OnLevelStarted;
            driver = gameDriver;
            preview = layoutPreview;
            table = tableView;
            trucks = fleet;
            if (isActiveAndEnabled && driver != null) driver.LevelStarted += OnLevelStarted;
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
            if (driver != null) driver.LevelStarted += OnLevelStarted;
        }

        void OnDisable()
        {
            if (driver != null) driver.LevelStarted -= OnLevelStarted;
        }

        void OnLevelStarted(GameSessionDriver d) => Apply(d.CurrentTheme);

        /// <summary>Dresses the scene for this theme; null: the default look.</summary>
        public void Apply(ThemeDefinition theme)
        {
            ThemeVisual v = theme?.Visual ?? new ThemeVisual();
            AppliedTheme = theme;
            Applied = v;
            if (preview != null) preview.SetBoardColor(ToColor(v.BoardColor));
            if (table != null) table.SetTint(ToColor(v.TableTint));
            if (trucks != null)
            {
                if (!standardKnown)
                {
                    standard = trucks.Prefab;
                    standardKnown = true;
                }
                trucks.UsePrefab(TruckFor(v.TruckVariant));
            }
        }

        /// <summary>The truck model of a variant: the listed one, else the standard truck.</summary>
        public TruckVisual TruckFor(string variant)
        {
            if (!standardKnown && trucks != null)
            {
                standard = trucks.Prefab;
                standardKnown = true;
            }
            foreach (TruckVariant t in truckVariants)
                if (t.Id == variant && t.Prefab != null) return t.Prefab;
            return standard;
        }

        static Color ToColor(Gameplay.Grid.PaletteColor c) => new Color32(c.R, c.G, c.B, 255);
    }
}
