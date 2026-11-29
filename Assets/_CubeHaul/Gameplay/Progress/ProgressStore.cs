using System;

namespace CubeHaul.Gameplay.Progress
{
    /// <summary>Where the progress came from when it was loaded.</summary>
    public enum ProgressLoadOutcome
    {
        /// <summary>No save yet: a new player.</summary>
        New,
        /// <summary>The save, read as written.</summary>
        Loaded,
        /// <summary>The save could not be read; the one before it could.</summary>
        FromBackup,
        /// <summary>Neither could be read: a fresh start (the unreadable save is kept aside).</summary>
        Reset,
    }

    /// <summary>
    /// Loads and saves the player's progress (Task 19, docs/PROGRESS.md) with a safe fallback: the save, else the one
    /// before it, else a fresh start. A save that cannot be used (cut short, edited, from a newer game) is kept aside
    /// before anything is written over it. Never throws on a bad save; a failing write is reported, not thrown, so the
    /// game goes on. Engine-free.
    /// </summary>
    public sealed class ProgressStore
    {
        readonly IProgressStorage storage;

        public ProgressStore(IProgressStorage storage)
        {
            this.storage = storage ?? throw new ArgumentNullException(nameof(storage));
        }

        public IProgressStorage Storage => storage;
        public ProgressLoadOutcome LastOutcome { get; private set; }
        /// <summary>What went wrong last (reading or writing), or null.</summary>
        public string LastProblem { get; private set; }

        public PlayerProgress Load()
        {
            LastProblem = null;
            string main = storage.ReadMain();
            string backup = storage.ReadBackup();
            if (main == null && backup == null)
            {
                LastOutcome = ProgressLoadOutcome.New;
                return new PlayerProgress();
            }
            if (main != null)
            {
                ProgressReadResult r = ProgressCodec.Read(main);
                if (r.Ok)
                {
                    LastOutcome = ProgressLoadOutcome.Loaded;
                    return r.Progress;
                }
                LastProblem = "save: " + r.Problem;
                storage.KeepAside(main);
            }
            if (backup != null)
            {
                ProgressReadResult b = ProgressCodec.Read(backup);
                if (b.Ok)
                {
                    LastOutcome = ProgressLoadOutcome.FromBackup;
                    return b.Progress;
                }
                LastProblem = (LastProblem == null ? "" : LastProblem + "; ") + "backup: " + b.Problem;
                if (main == null) storage.KeepAside(backup);
            }
            LastOutcome = ProgressLoadOutcome.Reset;
            return new PlayerProgress();
        }

        /// <summary>Writes the progress; false (and <see cref="LastProblem"/>) if the storage failed.</summary>
        public bool Save(PlayerProgress progress)
        {
            if (progress == null) throw new ArgumentNullException(nameof(progress));
            try
            {
                storage.Write(ProgressCodec.Write(progress));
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
