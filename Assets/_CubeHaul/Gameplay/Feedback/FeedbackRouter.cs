using System;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Settings;
using CubeHaul.Gameplay.Trucks;

namespace CubeHaul.Gameplay.Feedback
{
    /// <summary>The game's sound effects (Task 23).</summary>
    public enum SoundCue
    {
        /// <summary>A crate tapped in the tray.</summary>
        Tap,
        /// <summary>A crate lands in its slot.</summary>
        SlotLand,
        /// <summary>A truck drives out onto the roads.</summary>
        TruckOut,
        /// <summary>A truck picks its cube up.</summary>
        CubePickup,
        /// <summary>A tap with every slot full.</summary>
        Refused,
        /// <summary>The picture is complete.</summary>
        Win,
        /// <summary>Out of moves.</summary>
        Stuck,
        /// <summary>A menu or settings button.</summary>
        Button,
    }

    /// <summary>The game's vibrations (Task 23): kept few and short.</summary>
    public enum HapticCue
    {
        /// <summary>A tap on a crate: the lightest tick.</summary>
        Light,
        /// <summary>The picture is complete.</summary>
        Success,
        /// <summary>Every slot full, or out of moves.</summary>
        Warning,
    }

    /// <summary>
    /// Turns what happens in a game session into sounds and vibrations (Task 23, docs/FEEDBACK.md). It only listens to
    /// the session's events: the rules and their timing are untouched. A big level sends many trucks a second (more at
    /// speed 3), so each cue plays at most so often in real time and the pitch of the busy ones steps round a small
    /// scale, so a stream of them sounds lively instead of machine-gunned. Settings are read when a cue would play:
    /// with sound off nothing is played (and counted as muted); with vibration off no vibration. Engine-free: the
    /// scene plays what <see cref="Sound"/> and <see cref="Haptic"/> report.
    /// </summary>
    public sealed class FeedbackRouter
    {
        /// <summary>The least real time between two plays of each cue, seconds (by <see cref="SoundCue"/>).</summary>
        public static readonly double[] MinInterval = { 0.03, 0.05, 0.07, 0.045, 0.15, 0.5, 0.5, 0.03 };
        /// <summary>The least real time between two light vibrations, seconds.</summary>
        public const double HapticInterval = 0.08;

        // Pitch steps for the cues that come in streams: a major pentatonic run, up then down.
        static readonly float[] Steps = { 1f, 1.122f, 1.26f, 1.498f, 1.682f, 1.498f, 1.26f, 1.122f };

        readonly double[] lastPlayed = new double[8];
        readonly int[] played = new int[8], skipped = new int[8], muted = new int[8];
        double lastHaptic = double.NegativeInfinity;
        int truckStep, cubeStep;
        GameSession session;

        public FeedbackRouter(PlayerSettings settings = null)
        {
            Settings = settings ?? new PlayerSettings();
            for (int k = 0; k < lastPlayed.Length; k++) lastPlayed[k] = double.NegativeInfinity;
        }

        /// <summary>Read each time a cue would play: changing a setting takes effect at once.</summary>
        public PlayerSettings Settings { get; set; }

        /// <summary>A sound to play now: cue, pitch (1 = as made), volume (0..1).</summary>
        public event Action<SoundCue, float, float> Sound;
        public event Action<HapticCue> Haptic;

        public GameSession Session => session;
        public int Played(SoundCue cue) => played[(int)cue];
        /// <summary>Plays left out because the same cue had just played.</summary>
        public int Skipped(SoundCue cue) => skipped[(int)cue];
        /// <summary>Plays left out because sound is off.</summary>
        public int Muted(SoundCue cue) => muted[(int)cue];
        public int Haptics { get; private set; }

        /// <summary>Listens to this session from now on (and no longer to the one before).</summary>
        public void Attach(GameSession s)
        {
            if (ReferenceEquals(s, session)) return;
            Detach();
            session = s;
            if (s == null) return;
            s.CrateTapped += OnTapped;
            s.TapRefused += OnRefused;
            s.CrateLanded += OnLanded;
            s.TruckLaunched += OnLaunched;
            s.CubeCollected += OnCollected;
        }

        public void Detach()
        {
            if (session == null) return;
            session.CrateTapped -= OnTapped;
            session.TapRefused -= OnRefused;
            session.CrateLanded -= OnLanded;
            session.TruckLaunched -= OnLaunched;
            session.CubeCollected -= OnCollected;
            session = null;
        }

        /// <summary>The picture is complete (the flow opened its panel).</summary>
        public void LevelWon(double now)
        {
            Play(SoundCue.Win, now, 1f, 0.9f);
            Vibrate(HapticCue.Success, now);
        }

        /// <summary>Out of moves (the flow opened its panel).</summary>
        public void LevelStuck(double now)
        {
            Play(SoundCue.Stuck, now, 1f, 0.8f);
            Vibrate(HapticCue.Warning, now);
        }

        public void ButtonPressed(double now) => Play(SoundCue.Button, now, 1f, 0.6f);

        double Now => session != null ? session.RealTime : 0;

        void OnTapped(int column, int slot)
        {
            Play(SoundCue.Tap, Now, 1f, 0.7f);
            Vibrate(HapticCue.Light, Now);
        }

        void OnRefused(int column)
        {
            Play(SoundCue.Refused, Now, 1f, 0.7f);
            Vibrate(HapticCue.Warning, Now);
        }

        void OnLanded(int slot) => Play(SoundCue.SlotLand, Now, 1f, 0.8f);

        void OnLaunched(TruckMotion truck)
        {
            if (Play(SoundCue.TruckOut, Now, Steps[truckStep % Steps.Length] * 0.5f + 0.5f, 0.45f)) truckStep++;
        }

        void OnCollected(TruckMotion truck)
        {
            if (Play(SoundCue.CubePickup, Now, Steps[cubeStep % Steps.Length], 0.5f)) cubeStep++;
        }

        /// <summary>Plays the cue unless sound is off or it played too recently; true if it played.</summary>
        public bool Play(SoundCue cue, double now, float pitch, float volume)
        {
            int k = (int)cue;
            if (!Settings.Sound)
            {
                muted[k]++;
                return false;
            }
            if (now - lastPlayed[k] < MinInterval[k])
            {
                skipped[k]++;
                return false;
            }
            lastPlayed[k] = now;
            played[k]++;
            Sound?.Invoke(cue, pitch, volume);
            return true;
        }

        /// <summary>Vibrates unless vibration is off or a light tick played too recently; true if it did.</summary>
        public bool Vibrate(HapticCue cue, double now)
        {
            if (!Settings.Vibration) return false;
            if (cue == HapticCue.Light && now - lastHaptic < HapticInterval) return false;
            lastHaptic = now;
            Haptics++;
            Haptic?.Invoke(cue);
            return true;
        }
    }
}
