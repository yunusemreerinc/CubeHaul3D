using CubeHaul.Gameplay.Flow;
using CubeHaul.Gameplay.Visual;
using CubeHaul.Presentation.Session;
using CubeHaul.Presentation.Trucks;
using UnityEngine;

namespace CubeHaul.Presentation.Fx
{
    /// <summary>
    /// Applies the quality level's <see cref="VisualProfile"/> (Task 18, docs/VISUALS.md) whenever the level changes:
    /// the sun's shadows (none, hard or soft; the level's URP asset allows or not), blob shadows under the trucks when
    /// there are no shadow maps, the particle budget. It also fires the win confetti when the flow opens the
    /// "Picture complete!" panel.
    /// </summary>
    public sealed class VisualQualityApplier : MonoBehaviour
    {
        [SerializeField] Light sun;
        [SerializeField] TruckFleetView trucks;
        [SerializeField] ParticleFx fx;
        [SerializeField] GameSessionDriver driver;

        int appliedLevel = -1;
        FlowScreen lastScreen = FlowScreen.Playing;

        public VisualProfile Profile { get; private set; } = VisualProfile.Medium;

        /// <summary>No particles and no confetti at all (Task 23: effects off).</summary>
        public bool ParticlesOff
        {
            get => particlesOff;
            set
            {
                if (particlesOff == value) return;
                particlesOff = value;
                Apply(true);
            }
        }

        /// <summary>The win confetti (off with reduced motion, Task 23).</summary>
        public bool ConfettiOn { get; set; } = true;

        bool particlesOff;
        public int ConfettiBursts { get; private set; }

        public void Configure(Light light, TruckFleetView fleet, ParticleFx particles, GameSessionDriver gameDriver)
        {
            sun = light;
            trucks = fleet;
            fx = particles;
            driver = gameDriver;
            appliedLevel = -1;
        }

        void OnEnable() => Apply(true);

        void Update()
        {
            Apply(false);
            if (driver == null) return;
            FlowScreen screen = driver.Screen;
            if (screen == FlowScreen.Won && lastScreen != FlowScreen.Won) Celebrate();
            lastScreen = screen;
        }

        /// <summary>Applies the current quality level's profile (again, if <paramref name="force"/>).</summary>
        public void Apply(bool force)
        {
            int level = QualitySettings.GetQualityLevel();
            if (!force && level == appliedLevel) return;
            appliedLevel = level;
            string[] names = QualitySettings.names;
            Apply(VisualProfile.ForLevel(level >= 0 && level < names.Length ? names[level] : null));
        }

        public void Apply(VisualProfile profile)
        {
            if (particlesOff) profile = profile.WithoutParticles();
            Profile = profile;
            if (sun != null) sun.shadows = !profile.RealtimeShadows ? LightShadows.None : profile.SoftShadows ? LightShadows.Soft : LightShadows.Hard;
            if (trucks != null) trucks.BlobShadows = profile.BlobShadows;
            if (fx != null) fx.Profile = profile;
        }

        /// <summary>Confetti in the picture's colors over the board.</summary>
        public void Celebrate()
        {
            if (fx == null || driver == null || driver.Level == null || !ConfettiOn || !Profile.HasParticles) return;
            string[] palette = driver.Level.Picture.Palette;
            var colors = new Color[palette.Length];
            for (int k = 0; k < palette.Length; k++)
                colors[k] = ColorUtility.TryParseHtmlString(palette[k], out Color c) ? c : Color.white;
            Vector3 center = transform.TransformPoint(WorldMapper.FromDesign(210, 258, 30));
            fx.Confetti(center, colors, 388 * WorldMapper.UnitsPerDesign);
            ConfettiBursts++;
        }
    }
}
