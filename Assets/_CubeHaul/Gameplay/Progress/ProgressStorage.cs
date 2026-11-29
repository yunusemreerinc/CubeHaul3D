using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace CubeHaul.Gameplay.Progress
{
    /// <summary>
    /// Where the save lives (Task 19, docs/PROGRESS.md): the current save, the one before it as a backup, and a place to
    /// keep a save that could not be read (so a bad or newer save is never lost by being written over).
    /// </summary>
    public interface IProgressStorage
    {
        /// <summary>The current save's text, or null when there is none.</summary>
        string ReadMain();
        /// <summary>The previous save's text, or null.</summary>
        string ReadBackup();
        /// <summary>
        /// Replaces the save so that a crash at any moment leaves a readable save behind: the new text is written in
        /// full elsewhere first, the current save becomes the backup, then the new text takes its place.
        /// </summary>
        void Write(string text);
        /// <summary>Keeps a copy of a save that could not be used, beside the save.</summary>
        void KeepAside(string text);
    }

    /// <summary>
    /// The save as files: <c>progress.json</c>, <c>progress.json.bak</c> (the save before), <c>progress.json.tmp</c>
    /// (while writing) and <c>progress.json.unreadable</c> (a save that could not be used). In the game the folder is
    /// Application.persistentDataPath, which survives app updates.
    /// </summary>
    public sealed class FileProgressStorage : IProgressStorage
    {
        static readonly Encoding Utf8 = new UTF8Encoding(false);

        public FileProgressStorage(string path)
        {
            if (string.IsNullOrEmpty(path)) throw new ArgumentException("a save file path is needed", nameof(path));
            MainPath = path;
        }

        public string MainPath { get; }
        public string BackupPath => MainPath + ".bak";
        public string TempPath => MainPath + ".tmp";
        public string AsidePath => MainPath + ".unreadable";

        public string ReadMain() => ReadOrNull(MainPath);
        public string ReadBackup() => ReadOrNull(BackupPath);

        public void Write(string text)
        {
            string dir = Path.GetDirectoryName(MainPath);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            File.WriteAllText(TempPath, text, Utf8);
            if (File.Exists(MainPath)) File.Copy(MainPath, BackupPath, true);
            File.Copy(TempPath, MainPath, true);
            File.Delete(TempPath);
        }

        public void KeepAside(string text)
        {
            try
            {
                File.WriteAllText(AsidePath, text ?? "", Utf8);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        static string ReadOrNull(string path)
        {
            try
            {
                return File.Exists(path) ? File.ReadAllText(path, Utf8) : null;
            }
            catch (IOException)
            {
                return null;
            }
            catch (UnauthorizedAccessException)
            {
                return null;
            }
        }
    }

    /// <summary>The save in memory: tests, and scenes that should not touch the player's save (PlayMode tests).</summary>
    public sealed class MemoryProgressStorage : IProgressStorage
    {
        public string Main { get; set; }
        public string Backup { get; set; }
        public List<string> Aside { get; } = new List<string>();
        public int Writes { get; private set; }

        public string ReadMain() => Main;
        public string ReadBackup() => Backup;

        public void Write(string text)
        {
            if (Main != null) Backup = Main;
            Main = text;
            Writes++;
        }

        public void KeepAside(string text) => Aside.Add(text);
    }
}
