using System;

namespace CubeHaul.Gameplay.Visual
{
    /// <summary>The three quality levels (ProjectSettings ▸ Quality: Low, Medium, High; Task 18).</summary>
    public enum QualityTier
    {
        Low,
        Medium,
        High,
    }

    /// <summary>
    /// What each quality level draws (Task 18, docs/VISUALS.md). The URP asset of the level sets the renderer side
    /// (shadow maps, MSAA, HDR); this sets the game's side. Low keeps everything that makes the game readable and alive:
    /// lit, rounded glossy cubes, the road and walls, the cube lifting into the bed, dust and landing puffs, the win confetti,
    /// with soft blob shadows under the trucks instead of realtime ones, and fewer particles. Engine-free.
    /// </summary>
    public readonly struct VisualProfile
    {
        public VisualProfile(QualityTier tier, bool realtimeShadows, bool softShadows, bool blobShadows, double particles, int confetti)
        {
            Tier = tier;
            RealtimeShadows = realtimeShadows;
            SoftShadows = softShadows;
            BlobShadows = blobShadows;
            ParticleScale = particles;
            Confetti = confetti;
        }

        public QualityTier Tier { get; }
        /// <summary>The sun casts shadow maps (the level's URP asset must support them too).</summary>
        public bool RealtimeShadows { get; }
        public bool SoftShadows { get; }
        /// <summary>A soft dark patch under each truck, so it still sits on the road without shadow maps.</summary>
        public bool BlobShadows { get; }
        /// <summary>Share of the particles each effect emits (at least one is always emitted).</summary>
        public double ParticleScale { get; }
        /// <summary>Confetti pieces when a picture is complete.</summary>
        public int Confetti { get; }

        public static readonly VisualProfile Low = new VisualProfile(QualityTier.Low, false, false, true, 0.5, 24);
        public static readonly VisualProfile Medium = new VisualProfile(QualityTier.Medium, true, false, false, 0.75, 48);
        public static readonly VisualProfile High = new VisualProfile(QualityTier.High, true, true, false, 1, 80);

        public static VisualProfile For(QualityTier tier)
        {
            switch (tier)
            {
                case QualityTier.Low: return Low;
                case QualityTier.Medium: return Medium;
                default: return High;
            }
        }

        /// <summary>The profile of a quality level by its name (QualitySettings.names); unknown names are Medium.</summary>
        public static VisualProfile ForLevel(string name)
        {
            if (string.Equals(name, "Low", StringComparison.OrdinalIgnoreCase)) return Low;
            if (string.Equals(name, "High", StringComparison.OrdinalIgnoreCase)) return High;
            return Medium;
        }

        /// <summary>How many particles an effect of <paramref name="full"/> particles emits here: never none.</summary>
        public int Particles(int full) => full <= 0 || ParticleScale <= 0 ? 0 : Math.Max(1, (int)Math.Round(full * ParticleScale, MidpointRounding.AwayFromZero));

        /// <summary>The same look without any particles or confetti (Task 23: effects off, for older devices).</summary>
        public VisualProfile WithoutParticles() => new VisualProfile(Tier, RealtimeShadows, SoftShadows, BlobShadows, 0, 0);

        public bool HasParticles => ParticleScale > 0;

        /// <summary>
        /// The most particles alive at once (Task 40): the particle pool's size, so a busy level at 3x never floods the
        /// screen; bursts past it are dropped. 0 without particles.
        /// </summary>
        public int MaxParticles => !HasParticles ? 0 : Tier == QualityTier.Low ? 160 : Tier == QualityTier.Medium ? 320 : 600;
    }
}
