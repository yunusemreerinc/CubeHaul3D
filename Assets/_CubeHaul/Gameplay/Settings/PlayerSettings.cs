using System;

namespace CubeHaul.Gameplay.Settings
{
    /// <summary>How much of the game's eye candy runs (Task 23): for older or slower devices.</summary>
    public enum EffectsLevel
    {
        /// <summary>As the device's quality level gives it (shadows, particles, confetti).</summary>
        Full,
        /// <summary>The Low quality level: no shadow maps, half the particles.</summary>
        Low,
        /// <summary>The Low quality level and no particles or confetti at all.</summary>
        Off,
    }

    /// <summary>
    /// The player's settings (Task 23, docs/FEEDBACK.md): sound, music, vibration and the accessibility options. Kept in
    /// their own save file (<see cref="SettingsCodec"/>), apart from the progress. Engine-free.
    /// </summary>
    public sealed class PlayerSettings
    {
        public const int CurrentSchemaVersion = 1;

        /// <summary>Sound effects (trucks, cubes, crates, the end of a level).</summary>
        public bool Sound { get; set; } = true;
        /// <summary>Background music.</summary>
        public bool Music { get; set; } = true;
        /// <summary>A light vibration on taps and at the end of a level, where the device can.</summary>
        public bool Vibration { get; set; } = true;
        /// <summary>A symbol on every cube and crate, so colors are told apart by shape too.</summary>
        public bool ColorSymbols { get; set; }
        /// <summary>No shaking, wobbling, popping, overshoot or confetti; things still move where they must.</summary>
        public bool ReducedMotion { get; set; }
        public EffectsLevel Effects { get; set; } = EffectsLevel.Full;

        /// <summary>
        /// The settings a first launch starts with on this device: effects turned down on a device with little memory or
        /// few cores (an older phone), everything else at its default.
        /// </summary>
        public static PlayerSettings SuggestedFor(int systemMemoryMb, int processorCount)
        {
            var s = new PlayerSettings();
            if (systemMemoryMb > 0 && systemMemoryMb < 2048 || processorCount > 0 && processorCount <= 2) s.Effects = EffectsLevel.Off;
            else if (systemMemoryMb > 0 && systemMemoryMb < 3072 || processorCount > 0 && processorCount <= 4) s.Effects = EffectsLevel.Low;
            return s;
        }

        public PlayerSettings Clone() => new PlayerSettings
        {
            Sound = Sound,
            Music = Music,
            Vibration = Vibration,
            ColorSymbols = ColorSymbols,
            ReducedMotion = ReducedMotion,
            Effects = Effects,
        };

        public bool ContentEquals(PlayerSettings other) =>
            other != null && Sound == other.Sound && Music == other.Music && Vibration == other.Vibration &&
            ColorSymbols == other.ColorSymbols && ReducedMotion == other.ReducedMotion && Effects == other.Effects;

        /// <summary>The next effects level, round (Full, Low, Off, Full …): the settings panel's button.</summary>
        public static EffectsLevel Next(EffectsLevel level) => level == EffectsLevel.Full ? EffectsLevel.Low : level == EffectsLevel.Low ? EffectsLevel.Off : EffectsLevel.Full;

        public override string ToString() =>
            $"sound {On(Sound)}, music {On(Music)}, vibration {On(Vibration)}, symbols {On(ColorSymbols)}, reduced motion {On(ReducedMotion)}, effects {Effects}";

        static string On(bool b) => b ? "on" : "off";
    }
}
