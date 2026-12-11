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
        /// <summary>
        /// The save was missing or could not be read, but a write that stopped just before taking its place was complete:
        /// that newest save is used (Task 29, docs/SAVE_RELIABILITY.md).
        /// </summary>
        FromUnfinishedWrite,
    }

    /// <summary>
    /// Loads and saves the player's progress (Task 19, docs/PROGRESS.md; Task 29, docs/SAVE_RELIABILITY.md) with a safe
    /// fallback: the save, else a complete write cut before it took the save's place, else the last good save before it,
    /// else a fresh start. A save that cannot be used (cut short, edited, from a newer game) is kept aside and never
    /// becomes the backup. Never throws on a bad save; a failing write is reported, not thrown, so the game goes on.
    /// Engine-free.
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
            PlayerProgress p = SaveLoader.Load(storage, Read, () => new PlayerProgress(), "save", out ProgressLoadOutcome outcome, out string problem);
            LastOutcome = outcome;
            LastProblem = problem;
            return p;
        }

        /// <summary>Writes the progress; false (and <see cref="LastProblem"/>) if the storage failed.</summary>
        public bool Save(PlayerProgress progress)
        {
            if (progress == null) throw new ArgumentNullException(nameof(progress));
            if (SaveLoader.TrySave(storage, ProgressCodec.Write(progress), IsUsable, out string problem)) return true;
            LastProblem = problem;
            return false;
        }

        /// <summary>Whether a save's text can be used by this game (read in full, checksum right, not from a newer game).</summary>
        public static bool IsUsable(string text) => ProgressCodec.Read(text).Ok;

        static SaveRead<PlayerProgress> Read(string text)
        {
            ProgressReadResult r = ProgressCodec.Read(text);
            return new SaveRead<PlayerProgress>(r.Ok, r.Progress, r.Problem);
        }
    }
}
