using System;
using CubeHaul.Gameplay.Progress;

namespace CubeHaul.Gameplay.Settings
{
    /// <summary>
    /// Loads and saves the settings (Task 23) on the same safe storage as the progress (Task 19): written to a temporary
    /// file, the old file kept as a backup, then swapped in. A damaged file falls back to the backup, then to the
    /// suggested defaults; the damaged text is kept aside.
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
            LastProblem = null;
            PlayerSettings fresh = defaults?.Clone() ?? new PlayerSettings();
            string main = storage.ReadMain();
            string backup = storage.ReadBackup();
            if (main == null && backup == null)
            {
                LastOutcome = ProgressLoadOutcome.New;
                return fresh;
            }
            if (main != null)
            {
                SettingsReadResult r = SettingsCodec.Read(main);
                if (r.Ok)
                {
                    LastOutcome = ProgressLoadOutcome.Loaded;
                    return r.Settings;
                }
                LastProblem = "settings: " + r.Problem;
                storage.KeepAside(main);
            }
            if (backup != null)
            {
                SettingsReadResult b = SettingsCodec.Read(backup);
                if (b.Ok)
                {
                    LastOutcome = ProgressLoadOutcome.FromBackup;
                    return b.Settings;
                }
                LastProblem = (LastProblem == null ? "" : LastProblem + "; ") + "backup: " + b.Problem;
                if (main == null) storage.KeepAside(backup);
            }
            LastOutcome = ProgressLoadOutcome.Reset;
            return fresh;
        }

        public bool Save(PlayerSettings settings)
        {
            if (settings == null) throw new ArgumentNullException(nameof(settings));
            try
            {
                storage.Write(SettingsCodec.Write(settings));
                return true;
            }
            catch (Exception e) when (e is System.IO.IOException || e is UnauthorizedAccessException || e is NotSupportedException)
            {
                LastProblem = "could not save: " + e.Message;
                return false;
            }
        }
    }
}
