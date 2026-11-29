using CubeHaul.Gameplay.Feedback;
using UnityEngine;

namespace CubeHaul.Presentation.Feedback
{
    /// <summary>Vibration on the device (Task 23).</summary>
    public interface IHaptics
    {
        /// <summary>Whether this device can vibrate at all (the settings panel hides the option otherwise).</summary>
        bool Supported { get; }
        void Play(HapticCue cue);
    }

    /// <summary>No vibration (desktop, the editor).</summary>
    public sealed class NoHaptics : IHaptics
    {
        public bool Supported => false;
        public void Play(HapticCue cue) { }
    }

    /// <summary>
    /// The device's vibrator. Android: short one-shot vibrations of a set strength (Android 8 and later; before that a
    /// short vibration of the default strength): a 12 ms tick on taps, 30 ms on a win, 45 ms as a warning. iOS: Unity's
    /// only vibration is a long buzz, so it is kept for the end of a level (win, out of moves); taps get none (a light
    /// Taptic tick needs a native plugin). Elsewhere: none.
    /// </summary>
    public static class DeviceHaptics
    {
        public static IHaptics Create()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            return new AndroidHaptics();
#elif UNITY_IOS && !UNITY_EDITOR
            return new IosHaptics();
#else
            return new NoHaptics();
#endif
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        sealed class AndroidHaptics : IHaptics
        {
            readonly AndroidJavaObject vibrator;
            readonly int sdk;

            public AndroidHaptics()
            {
                try
                {
                    using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                    using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
                        vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
                    using (var version = new AndroidJavaClass("android.os.Build$VERSION"))
                        sdk = version.GetStatic<int>("SDK_INT");
                    Supported = vibrator != null && vibrator.Call<bool>("hasVibrator");
                }
                catch (System.Exception e)
                {
                    Debug.LogWarning("CubeHaul: no vibrator: " + e.Message);
                    Supported = false;
                }
            }

            public bool Supported { get; }

            public void Play(HapticCue cue)
            {
                if (!Supported) return;
                long ms = cue == HapticCue.Light ? 12 : cue == HapticCue.Success ? 30 : 45;
                int amplitude = cue == HapticCue.Light ? 60 : cue == HapticCue.Success ? 150 : 200;
                try
                {
                    if (sdk >= 26)
                    {
                        using (var effects = new AndroidJavaClass("android.os.VibrationEffect"))
                        using (AndroidJavaObject effect = effects.CallStatic<AndroidJavaObject>("createOneShot", ms, amplitude))
                            vibrator.Call("vibrate", effect);
                    }
                    else vibrator.Call("vibrate", ms);
                }
                catch (System.Exception)
                {
                    // Unity's own call also makes the build declare the VIBRATE permission.
                    if (cue != HapticCue.Light) Handheld.Vibrate();
                }
            }
        }
#endif

#if UNITY_IOS && !UNITY_EDITOR
        sealed class IosHaptics : IHaptics
        {
            public bool Supported => true;

            public void Play(HapticCue cue)
            {
                if (cue != HapticCue.Light) Handheld.Vibrate();
            }
        }
#endif
    }

    /// <summary>Records the vibrations asked for (tests).</summary>
    public sealed class RecordingHaptics : IHaptics
    {
        public bool Supported { get; set; } = true;
        public System.Collections.Generic.List<HapticCue> Played { get; } = new System.Collections.Generic.List<HapticCue>();
        public void Play(HapticCue cue) => Played.Add(cue);
    }
}
