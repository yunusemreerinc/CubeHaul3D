using System;

namespace CubeHaul.Gameplay.Progress
{
    /// <summary>How one save text read: usable (with what it holds), or why not.</summary>
    public readonly struct SaveRead<T>
    {
        public SaveRead(bool ok, T value, string problem)
        {
            Ok = ok;
            Value = value;
            Problem = problem;
        }

        public bool Ok { get; }
        public T Value { get; }
        public string Problem { get; }
    }

    /// <summary>
    /// The safe load and save the progress and the settings share (Task 29, docs/SAVE_RELIABILITY.md). Loading tries the
    /// save, then a complete write that was cut before it took the save's place, then the backup, then starts fresh;
    /// a save that cannot be used is kept aside first. Saving checks that the new text reads back before writing it and
    /// reports a failure instead of throwing. Engine-free.
    /// </summary>
    public static class SaveLoader
    {
        /// <param name="label">What the save is called in <paramref name="problem"/> ("save", "settings").</param>
        public static T Load<T>(IProgressStorage storage, Func<string, SaveRead<T>> read, Func<T> fresh, string label,
            out ProgressLoadOutcome outcome, out string problem)
        {
            if (storage == null) throw new ArgumentNullException(nameof(storage));
            problem = null;
            string main = storage.ReadMain();
            string temp = storage.ReadTemp();
            string backup = storage.ReadBackup();
            if (main != null)
            {
                SaveRead<T> r = read(main);
                if (r.Ok)
                {
                    outcome = ProgressLoadOutcome.Loaded;
                    return r.Value;
                }
                problem = label + ": " + r.Problem;
                storage.KeepAside(main);
            }
            if (temp != null)
            {
                // Complete: a write stopped between its renames, newer than the backup. Not complete: the trace of a write
                // cut short, ignored (it never was a save).
                SaveRead<T> t = read(temp);
                if (t.Ok)
                {
                    outcome = ProgressLoadOutcome.FromUnfinishedWrite;
                    return t.Value;
                }
            }
            if (backup != null)
            {
                SaveRead<T> b = read(backup);
                if (b.Ok)
                {
                    outcome = ProgressLoadOutcome.FromBackup;
                    return b.Value;
                }
                problem = (problem == null ? "" : problem + "; ") + "backup: " + b.Problem;
                if (main == null) storage.KeepAside(backup);
            }
            // Nothing but a first write cut short: still a new player.
            outcome = main == null && backup == null ? ProgressLoadOutcome.New : ProgressLoadOutcome.Reset;
            return fresh();
        }

        /// <summary>Writes the text; false and <paramref name="problem"/> when it is not usable or the storage failed.</summary>
        public static bool TrySave(IProgressStorage storage, string text, Func<string, bool> isUsable, out string problem)
        {
            if (storage == null) throw new ArgumentNullException(nameof(storage));
            try
            {
                storage.Write(text, isUsable);
                problem = null;
                return true;
            }
            catch (Exception e) when (FileProgressStorage.IsFileProblem(e))
            {
                problem = "could not save: " + e.Message;
                return false;
            }
        }
    }
}
