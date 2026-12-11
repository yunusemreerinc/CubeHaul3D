using System;
using System.Collections.Generic;
using System.IO;

namespace CubeHaul.Gameplay.Progress
{
    /// <summary>
    /// Where a save lives (Task 19, made safe in Task 29: docs/SAVE_RELIABILITY.md): the current save, the last good one
    /// before it as a backup, the trace of a write that was cut short, and a place to keep a save that could not be read
    /// (so a bad or newer save is never lost by being written over). The progress and the settings both use it.
    /// </summary>
    public interface IProgressStorage
    {
        /// <summary>The current save's text, or null when there is none (or it cannot be read).</summary>
        string ReadMain();
        /// <summary>The last good save before it, or null.</summary>
        string ReadBackup();
        /// <summary>What a write left behind when it was cut short (complete or not), or null.</summary>
        string ReadTemp();
        /// <summary>
        /// Replaces the save so that a stop at any moment leaves the last good save (or the new one) readable. Only a
        /// save that <paramref name="isUsable"/> accepts becomes the backup; the new text must be usable too. Throws
        /// (IOException, UnauthorizedAccessException, ...) when it cannot finish; the last good save is still there.
        /// </summary>
        void Write(string text, Func<string, bool> isUsable);
        /// <summary>Keeps a copy of a save that could not be used, beside the save. Never throws.</summary>
        void KeepAside(string text);
    }

    /// <summary>
    /// The save as files (Task 29, docs/SAVE_RELIABILITY.md): <c>progress.json</c>, <c>progress.json.bak</c> (the last
    /// good save before it), <c>progress.json.tmp</c> (while writing) and <c>progress.json.unreadable</c> (a save that
    /// could not be used). In the game the folder is Application.persistentDataPath, which survives app updates.
    /// <para>
    /// A write: (1) a complete <c>.tmp</c> left by a cut write, with no good save, is put in place first; (2) the new text
    /// goes to <c>.tmp</c>, flushed, and is read back; (3) a good current save is renamed to <c>.bak</c>, a bad one to
    /// <c>.unreadable</c> (never to <c>.bak</c>); (4) <c>.tmp</c> is renamed to the save. Every step leaves a good save
    /// in <c>progress.json</c>, <c>.tmp</c> or <c>.bak</c>. Writes to one file are made one at a time.
    /// </para>
    /// </summary>
    public sealed class FileProgressStorage : IProgressStorage
    {
        static readonly Dictionary<string, object> DiskGates = new Dictionary<string, object>(StringComparer.Ordinal);

        readonly ISaveFileSystem files;
        readonly object gate;

        public FileProgressStorage(string path) : this(path, DiskSaveFileSystem.Instance) { }

        /// <summary>The save in <paramref name="path"/> through <paramref name="fileSystem"/> (tests: memory, faults).</summary>
        public FileProgressStorage(string path, ISaveFileSystem fileSystem)
        {
            if (string.IsNullOrEmpty(path)) throw new ArgumentException("a save file path is needed", nameof(path));
            files = fileSystem ?? throw new ArgumentNullException(nameof(fileSystem));
            MainPath = path;
            gate = files is DiskSaveFileSystem ? DiskGate(Path.GetFullPath(path)) : files;
        }

        public string MainPath { get; }
        public string BackupPath => MainPath + ".bak";
        public string TempPath => MainPath + ".tmp";
        public string AsidePath => MainPath + ".unreadable";
        public ISaveFileSystem FileSystem => files;

        public string ReadMain() => ReadOrNull(MainPath);
        public string ReadBackup() => ReadOrNull(BackupPath);
        public string ReadTemp() => ReadOrNull(TempPath);

        public void Write(string text, Func<string, bool> isUsable)
        {
            if (text == null) throw new ArgumentNullException(nameof(text));
            if (isUsable == null) throw new ArgumentNullException(nameof(isUsable));
            if (!isUsable(text)) throw new InvalidDataException("the new save would not read back; nothing was written");
            lock (gate)
            {
                string dir = Path.GetDirectoryName(MainPath);
                if (!string.IsNullOrEmpty(dir)) files.CreateDirectory(dir);

                // 1. The save now. A complete .tmp with no good save is the newest good save (a write cut between its
                //    renames): it is put in place before anything else.
                string current = ReadOrNull(MainPath);
                bool currentGood = current != null && isUsable(current);
                if (!currentGood)
                {
                    string pending = ReadOrNull(TempPath);
                    if (pending != null && isUsable(pending))
                    {
                        if (files.Exists(MainPath)) MoveReplacing(MainPath, AsidePath);
                        files.Move(TempPath, MainPath);
                        current = pending;
                        currentGood = true;
                    }
                }
                if (currentGood && string.Equals(current, text, StringComparison.Ordinal)) return; // already saved

                // 2. The new text, in full, beside the save; flushed and read back.
                if (files.Exists(TempPath)) files.Delete(TempPath);
                try
                {
                    files.WriteDurable(TempPath, text);
                    if (!string.Equals(ReadOrThrow(TempPath), text, StringComparison.Ordinal))
                        throw new InvalidDataException("the save did not read back as written");
                }
                catch
                {
                    TryDelete(TempPath);
                    throw;
                }

                // 3. The save now steps aside: a good one becomes the backup, a bad one is kept apart (the backup stays).
                if (files.Exists(MainPath)) MoveReplacing(MainPath, currentGood ? BackupPath : AsidePath);

                // 4. The new save takes its place.
                files.Move(TempPath, MainPath);
            }
        }

        public void KeepAside(string text)
        {
            try
            {
                lock (gate)
                {
                    if (string.Equals(ReadOrNull(AsidePath), text ?? "", StringComparison.Ordinal)) return;
                    string dir = Path.GetDirectoryName(AsidePath);
                    if (!string.IsNullOrEmpty(dir)) files.CreateDirectory(dir);
                    files.WriteDurable(AsidePath, text ?? "");
                }
            }
            catch (Exception e) when (IsFileProblem(e)) { }
        }

        /// <summary>
        /// The kinds of exception a save's file operations throw when the device says no, or when a text would not read
        /// back (<see cref="InvalidDataException"/>).
        /// </summary>
        public static bool IsFileProblem(Exception e) =>
            e is IOException || e is UnauthorizedAccessException || e is NotSupportedException || e is System.Security.SecurityException ||
            e is InvalidDataException;

        void MoveReplacing(string from, string to)
        {
            if (files.Exists(to)) files.Delete(to);
            files.Move(from, to);
        }

        string ReadOrThrow(string path) => files.ReadAllText(path);

        string ReadOrNull(string path)
        {
            try
            {
                return files.ReadAllText(path);
            }
            catch (Exception e) when (IsFileProblem(e))
            {
                return null;
            }
        }

        void TryDelete(string path)
        {
            try
            {
                if (files.Exists(path)) files.Delete(path);
            }
            catch (Exception e) when (IsFileProblem(e)) { }
        }

        static object DiskGate(string fullPath)
        {
            lock (DiskGates)
            {
                if (!DiskGates.TryGetValue(fullPath, out object g)) DiskGates[fullPath] = g = new object();
                return g;
            }
        }
    }

    /// <summary>
    /// The save in memory: tests, and scenes that should not touch the player's save (PlayMode tests). The same safe
    /// write as on disk (<see cref="FileProgressStorage"/> over <see cref="MemorySaveFileSystem"/>).
    /// </summary>
    public sealed class MemoryProgressStorage : IProgressStorage
    {
        readonly FileProgressStorage file;

        public MemoryProgressStorage()
        {
            Files = new MemorySaveFileSystem();
            file = new FileProgressStorage("progress.json", Files);
            Files.Stored += (path, text) =>
            {
                if (path == file.AsidePath) Aside.Add(text);
            };
        }

        public MemorySaveFileSystem Files { get; }

        public string Main
        {
            get => Files[file.MainPath];
            set => Files[file.MainPath] = value;
        }

        public string Backup
        {
            get => Files[file.BackupPath];
            set => Files[file.BackupPath] = value;
        }

        public string Temp
        {
            get => Files[file.TempPath];
            set => Files[file.TempPath] = value;
        }

        /// <summary>Every text that was kept aside, oldest first.</summary>
        public List<string> Aside { get; } = new List<string>();
        /// <summary>The writes that finished.</summary>
        public int Writes { get; private set; }

        public string ReadMain() => file.ReadMain();
        public string ReadBackup() => file.ReadBackup();
        public string ReadTemp() => file.ReadTemp();

        public void Write(string text, Func<string, bool> isUsable)
        {
            file.Write(text, isUsable);
            Writes++;
        }

        public void KeepAside(string text) => file.KeepAside(text);
    }
}
