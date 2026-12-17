using CubeHaul.Gameplay.Settings;
using CubeHaul.Presentation.Fx;
using CubeHaul.Presentation.Grid;
using CubeHaul.Presentation.Settings;
using CubeHaul.Presentation.Trucks;
using CubeHaul.UI.Hud;
using UnityEngine;

namespace CubeHaul.UI
{
    /// <summary>
    /// Puts the settings to work in the scene (Task 23, docs/FEEDBACK.md), at once and whenever they change:
    /// <list type="bullet">
    /// <item>Color symbols: on the board's cubes (<see cref="GridPresenter.ShowSymbols"/>) and on the crates
    /// (<see cref="PlayAreaView.ShowSymbols"/>).</item>
    /// <item>Reduced motion: the tray and the slots (<see cref="PlayAreaView.ReducedMotion"/>), the cube landing in the
    /// truck's bed, the trucks' body motion, tyre dust and the last cube's sparkle (Task 40, docs/FEEL.md), no win
    /// confetti (neither wave), and no pop when a mystery cube is revealed (<see cref="GridPresenter.ReducedMotion"/>,
    /// Task 42).</item>
    /// <item>Effects: Full keeps the device's quality level; Low and Off switch to the Low quality level (no shadow maps,
    /// a lighter render); Off also leaves out every particle and the confetti. The level the game started with comes back
    /// on Full and when the scene goes.</item>
    /// </list>
    /// Sound, music and vibration are followed by GameFeedback. Nothing here touches the rules.
    /// </summary>
    public sealed class SettingsApplier : MonoBehaviour
    {
        [SerializeField] GameSettings settings;
        [SerializeField] GridPresenter grid;
        [SerializeField] PlayAreaView playArea;
        [SerializeField] TruckFleetView trucks;
        [SerializeField] VisualQualityApplier quality;

        int startLevel = -1;
        bool listening;

        public PlayerSettings Applied { get; private set; }

        /// <summary>The quality level the game started with (restored on Full and when the scene goes), or -1.</summary>
        public int StartQualityLevel => startLevel;

        public void Configure(GameSettings gameSettings, GridPresenter gridPresenter, PlayAreaView area, TruckFleetView fleet, VisualQualityApplier visualQuality)
        {
            Stop();
            settings = gameSettings;
            grid = gridPresenter;
            playArea = area;
            trucks = fleet;
            quality = visualQuality;
            if (isActiveAndEnabled) Listen();
        }

        void OnEnable() => Listen();

        void OnDisable() => Stop();

        void OnDestroy()
        {
            // The quality level is the whole application's: leave it as the game found it.
            if (startLevel >= 0 && QualitySettings.GetQualityLevel() != startLevel) QualitySettings.SetQualityLevel(startLevel, true);
        }

        void Listen()
        {
            if (listening || settings == null) return;
            listening = true;
            settings.Changed += Apply;
            Apply(settings.Current);
        }

        void Stop()
        {
            if (!listening) return;
            listening = false;
            if (settings != null) settings.Changed -= Apply;
        }

        public void Apply(PlayerSettings s)
        {
            Applied = s.Clone();
            if (grid != null)
            {
                grid.ShowSymbols = s.ColorSymbols;
                grid.ReducedMotion = s.ReducedMotion;
            }
            if (playArea != null)
            {
                playArea.ShowSymbols = s.ColorSymbols;
                playArea.ReducedMotion = s.ReducedMotion;
            }
            if (trucks != null) trucks.ReducedMotion = s.ReducedMotion;

            if (startLevel < 0) startLevel = QualitySettings.GetQualityLevel();
            int target = s.Effects == EffectsLevel.Full ? startLevel : LowLevel(startLevel);
            if (QualitySettings.GetQualityLevel() != target) QualitySettings.SetQualityLevel(target, true);
            if (quality != null)
            {
                quality.ParticlesOff = s.Effects == EffectsLevel.Off;
                quality.ConfettiOn = !s.ReducedMotion;
                if (Application.isPlaying) quality.Apply(true);
            }
        }

        /// <summary>The quality level named "Low" (the project's lightest), else the lowest.</summary>
        static int LowLevel(int fallback)
        {
            string[] names = QualitySettings.names;
            for (int i = 0; i < names.Length; i++)
                if (string.Equals(names[i], "Low", System.StringComparison.OrdinalIgnoreCase)) return i;
            return names.Length > 0 ? 0 : fallback;
        }
    }
}
