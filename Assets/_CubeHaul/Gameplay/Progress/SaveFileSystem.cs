using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace CubeHaul.Gameplay.Progress
{
    /// <summary>
    /// The few file operations a save needs (Task 29, docs/SAVE_RELIABILITY.md), so the safe write order can be run on
    /// disk, in memory, or with a fault injected at any step (tests). Reads return null for a missing file and throw on a
    /// failure; every other operation throws on failure (IOException, UnauthorizedAccessException, ...).
    /// </summary>
    public interface ISaveFileSystem
    {
        bool Exists(string path);
        /// <summary>The file's text, or null when there is no such file.</summary>
        string ReadAllText(string path);
        /// <summary>Creates or truncates the file, writes the text and asks for it to be flushed to the storage device.</summary>
        void WriteDurable(string path, string text);
        /// <summary>Renames a file within the same folder. The destination must not exist.</summary>
        void Move(string from, string to);
        void Delete(string path);
        void CreateDirectory(string path);
    }

    /// <summary>
    /// The real files. A rename within one folder (<see cref="Move"/>) is atomic on the platforms Unity builds for (POSIX
    /// rename(2); NTFS MoveFile on one volume). <see cref="WriteDurable"/> flushes the file to the device
    /// (<c>FileStream.Flush(true)</c>); whether the folder entry of a rename survives a power cut is up to the platform's
    /// file system, and is not promised.
    /// </summary>
    public sealed class DiskSaveFileSystem : ISaveFileSystem
    {
        public static readonly DiskSaveFileSystem Instance = new DiskSaveFileSystem();
        static readonly Encoding Utf8 = new UTF8Encoding(false);

        DiskSaveFileSystem() { }

        public bool Exists(string path) => File.Exists(path);

        public string ReadAllText(string path)
        {
            try
            {
                return File.ReadAllText(path, Utf8);
            }
            catch (FileNotFoundException)
            {
                return null;
            }
            catch (DirectoryNotFoundException)
            {
                return null;
            }
        }

        public void WriteDurable(string path, string text)
        {
            byte[] bytes = Utf8.GetBytes(text ?? "");
            using (var stream = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                stream.Write(bytes, 0, bytes.Length);
                stream.Flush(true);
            }
        }

        public void Move(string from, string to) => File.Move(from, to);
        public void Delete(string path) => File.Delete(path);
        public void CreateDirectory(string path) => Directory.CreateDirectory(path);
    }

    /// <summary>
    /// Files in memory: the save of a scene that must not touch the player's files (PlayMode tests), and tests. Every
    /// operation is complete or does not happen; <see cref="Stored"/> tells which text landed in which file.
    /// </summary>
    public sealed class MemorySaveFileSystem : ISaveFileSystem
    {
        readonly Dictionary<string, string> files = new Dictionary<string, string>(StringComparer.Ordinal);

        /// <summary>After a file got new text (written or renamed to): its path and text.</summary>
        public event Action<string, string> Stored;

        /// <summary>The paths of the files there are now, sorted.</summary>
        public IReadOnlyList<string> Paths
        {
            get
            {
                var list = new List<string>(files.Keys);
                list.Sort(StringComparer.Ordinal);
                return list;
            }
        }

        /// <summary>The file's text, or null. Setting null removes the file (tests: arrange or damage a save).</summary>
        public string this[string path]
        {
            get => files.TryGetValue(path, out string text) ? text : null;
            set
            {
                if (value == null) files.Remove(path);
                else files[path] = value;
            }
        }

        public bool Exists(string path) => files.ContainsKey(path);
        public string ReadAllText(string path) => this[path];

        public void WriteDurable(string path, string text)
        {
            files[path] = text ?? "";
            Stored?.Invoke(path, files[path]);
        }

        public void Move(string from, string to)
        {
            if (!files.TryGetValue(from, out string text)) throw new FileNotFoundException("no such file", from);
            if (files.ContainsKey(to)) throw new IOException("the destination exists: " + to);
            files.Remove(from);
            files[to] = text;
            Stored?.Invoke(to, text);
        }

        public void Delete(string path) => files.Remove(path);
        public void CreateDirectory(string path) { }
    }
}
