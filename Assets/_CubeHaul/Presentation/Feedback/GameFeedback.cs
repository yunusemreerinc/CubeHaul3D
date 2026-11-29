using System.Collections.Generic;
using CubeHaul.Gameplay.Feedback;
using CubeHaul.Gameplay.Flow;
using CubeHaul.Gameplay.Settings;
using CubeHaul.Presentation.Session;
using CubeHaul.Presentation.Settings;
using UnityEngine;

namespace CubeHaul.Presentation.Feedback
{
    /// <summary>
    /// Sound, music and vibration in the scene (Task 23, docs/FEEDBACK.md). The <see cref="FeedbackRouter"/> listens to
    /// the session the driver plays (it never changes the game) and to the flow's end panels; this plays what it
    /// reports: the sound effects on a few voices (made by <see cref="SoundSynth"/>, no audio files), the music on a
    /// loop, and the device's vibration. The settings are followed at once: sound off stops the voices, music off stops
    /// the music.
    /// </summary>
    public sealed class GameFeedback : MonoBehaviour
    {
        const int Voices = 6;
        public const float MusicVolume = 0.32f;

        [SerializeField] GameSessionDriver driver;
        [SerializeField] GameSettings settings;

        readonly FeedbackRouter router = new FeedbackRouter();
        IHaptics haptics;
        AudioSource[] voices = new AudioSource[0];
        AudioSource music;
        int nextVoice;
        FlowScreen lastScreen = FlowScreen.Playing;
        bool listening;

        static readonly Dictionary<SoundCue, AudioClip> Clips = new Dictionary<SoundCue, AudioClip>();
        static AudioClip musicClip;

        public void Configure(GameSessionDriver gameDriver, GameSettings gameSettings)
        {
            Stop();
            driver = gameDriver;
            settings = gameSettings;
            if (isActiveAndEnabled) Listen();
        }

        public FeedbackRouter Router => router;

        /// <summary>The device's vibration (a recording one in tests).</summary>
        public IHaptics Haptics
        {
            get => haptics ?? (haptics = DeviceHaptics.Create());
            set => haptics = value;
        }

        /// <summary>Sounds started on a voice since the scene began.</summary>
        public int SoundsStarted { get; private set; }
        public SoundCue LastSound { get; private set; }
        public AudioSource MusicSource => music;
        public bool MusicPlaying => music != null && music.isPlaying;
        public IReadOnlyList<AudioSource> VoiceSources => voices;

        public static AudioClip ClipOf(SoundCue cue)
        {
            if (Clips.TryGetValue(cue, out AudioClip clip) && clip != null) return clip;
            clip = MakeClip("CubeHaul " + cue, SoundSynth.Cue(cue), false);
            Clips[cue] = clip;
            return clip;
        }

        public static AudioClip MusicClip => musicClip != null ? musicClip : musicClip = MakeClip("CubeHaul Music", SoundSynth.Music(), false);

        static AudioClip MakeClip(string name, float[] samples, bool stream)
        {
            AudioClip clip = AudioClip.Create(name, Mathf.Max(1, samples.Length), 1, SoundSynth.SampleRate, stream);
            clip.SetData(samples, 0);
            clip.hideFlags = HideFlags.DontSave;
            return clip;
        }

        void Awake()
        {
            var voiceRoot = new GameObject("Sound Voices") { hideFlags = HideFlags.DontSave };
            voiceRoot.transform.SetParent(transform, false);
            voices = new AudioSource[Voices];
            for (int i = 0; i < Voices; i++)
            {
                AudioSource v = voiceRoot.AddComponent<AudioSource>();
                v.playOnAwake = false;
                v.spatialBlend = 0;
                voices[i] = v;
            }
            music = gameObject.AddComponent<AudioSource>();
            music.playOnAwake = false;
            music.loop = true;
            music.spatialBlend = 0;
            music.volume = MusicVolume;
        }

        void OnEnable() => Listen();

        void OnDisable() => Stop();

        void Listen()
        {
            if (listening) return;
            listening = true;
            router.Sound += OnSound;
            router.Haptic += OnHaptic;
            if (settings != null)
            {
                settings.Changed += Apply;
                Apply(settings.Current);
            }
        }

        void Stop()
        {
            if (!listening) return;
            listening = false;
            router.Sound -= OnSound;
            router.Haptic -= OnHaptic;
            router.Detach();
            if (settings != null) settings.Changed -= Apply;
            if (music != null) music.Stop();
        }

        /// <summary>Follows the settings now: the router reads them, the voices and the music stop when switched off.</summary>
        public void Apply(PlayerSettings s)
        {
            router.Settings = s;
            if (!s.Sound)
                foreach (AudioSource v in voices)
                    if (v != null) v.Stop();
            if (music == null) return;
            if (s.Music && !music.isPlaying)
            {
                music.clip = MusicClip;
                music.Play();
            }
            else if (!s.Music && music.isPlaying) music.Stop();
        }

        void Update()
        {
            if (driver == null) return;
            router.Attach(driver.Session);
            FlowScreen screen = driver.Screen;
            if (screen != lastScreen)
            {
                double now = Time.unscaledTimeAsDouble;
                if (screen == FlowScreen.Won) router.LevelWon(now);
                else if (screen == FlowScreen.Stuck) router.LevelStuck(now);
            }
            lastScreen = screen;
        }

        /// <summary>A menu or settings button was pressed.</summary>
        public void ButtonPressed() => router.ButtonPressed(Time.unscaledTimeAsDouble);

        void OnSound(SoundCue cue, float pitch, float volume)
        {
            if (voices.Length == 0) return;
            AudioSource v = voices[nextVoice];
            nextVoice = (nextVoice + 1) % voices.Length;
            v.pitch = pitch;
            v.PlayOneShot(ClipOf(cue), volume);
            SoundsStarted++;
            LastSound = cue;
        }

        void OnHaptic(HapticCue cue)
        {
            IHaptics h = Haptics;
            if (h.Supported) h.Play(cue);
        }
    }
}
