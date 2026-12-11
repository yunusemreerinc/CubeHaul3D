using System;
using CubeHaul.Gameplay.Progress;

namespace CubeHaul.Gameplay.Settings
{
    /// <summary>
    /// Loads and saves the settings (Task 23) on the same safe storage and fallback as the progress (Task 29,
    /// docs/SAVE_RELIABILITY.md): written in full to a temporary file and read back, a good old file kept as the backup,
    /// then swapped in. A damaged file falls back to a complete unfinished write, then the backup, then the suggested
    /// defaults; the damaged text is kept aside.
    /// </summary>
    public sealed class SettingsStore
    {
        readonly IProgressStorage storage;

        public SettingsStore(IProgressStorage storage)
        {
            this.storage = storage ?? throw new ArgumentNullException(nameof(storage));
        }

        public IProgressStorage Storage => storage;
        public ProgressLoadOutcome LastOutcome { get; private set; }
        public string LastProblem { get; private set; }

        /// <summary>The saved settings, or <paramref name="defaults"/> (a copy) when there are none that can be used.</summary>
        public PlayerSettings Load(PlayerSettings defaults = null)
        {
            PlayerSettings s = SaveLoader.Load(storage, Read, () => defaults?.Clone() ?? new PlayerSettings(), "settings",
                out ProgressLoadOutcome outcome, out string problem);
            LastOutcome = outcome;
            LastProblem = problem;
            return s;
        }

        public bool Save(PlayerSettings settings)
        {
            if (settings == null) throw new ArgumentNullException(nameof(settings));
            if (SaveLoader.TrySave(storage, SettingsCodec.Write(settings), IsUsable, out string problem)) return true;
            LastProblem = problem;
            return false;
        }

        /// <summary>Whether a settings file's text can be used by this game.</summary>
        public static bool IsUsable(string text) => SettingsCodec.Read(text).Ok;

        static SaveRead<PlayerSettings> Read(string text)
        {
            SettingsReadResult r = SettingsCodec.Read(text);
            return new SaveRead<PlayerSettings>(r.Ok, r.Settings, r.Problem);
        }
    }
}
