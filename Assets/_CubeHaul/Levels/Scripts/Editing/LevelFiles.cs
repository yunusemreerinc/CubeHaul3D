using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;

namespace CubeHaul.Levels.Editing
{
    /// <summary>
    /// The names of the level files in Levels/Content (Task 21, docs/LEVEL_EDITOR.md): <c>level-NN-id.level.json</c>,
    /// numbered in play order. A new level gets the next number, so it is played after every level there. Engine-free.
    /// </summary>
    public static class LevelFiles
    {
        public const string Extension = ".level.json";
        static readonly Regex Numbered = new Regex(@"^level-(\d+)-", RegexOptions.CultureInvariant);

        /// <summary>
        /// Folders whose files only the publishing step writes (Task 59): the game's levels and their difficulties, and the
        /// shelf. The editor's export refuses them, so a published level is never overwritten by hand.
        /// </summary>
        public static readonly IReadOnlyList<string> PublishedFolders = new[] { "Assets/_CubeHaul/Levels", "LevelShelf" };

        /// <summary>Is this path (absolute, or relative to the project) inside a published folder?</summary>
        public static bool IsPublishedPlace(string projectRoot, string path)
        {
            string full = Path.GetFullPath(Path.Combine(projectRoot, path)).Replace('\\', '/');
            foreach (string folder in PublishedFolders)
            {
                string at = Path.GetFullPath(Path.Combine(projectRoot, folder)).Replace('\\', '/').TrimEnd('/') + "/";
                // Windows and macOS do not tell the case of a path apart.
                if (full.StartsWith(at, StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }

        /// <summary>The level id in a numbered file name (level-NN-id.level.json), or null.</summary>
        public static string IdOf(string fileName)
        {
            string name = Path.GetFileName(fileName ?? "");
            Match m = Numbered.Match(name);
            return m.Success && name.EndsWith(Extension, StringComparison.Ordinal) ? name.Substring(m.Length, name.Length - m.Length - Extension.Length) : null;
        }

        /// <summary>The file name for a new level after <paramref name="existing"/> (file names or paths): the next number, at least two digits.</summary>
        public static string NextFileName(IEnumerable<string> existing, string levelId)
        {
            if (!LevelDraft.IsValidId(levelId)) throw new ArgumentException($"\"{levelId}\" is not a level id", nameof(levelId));
            int last = 0;
            foreach (string path in existing ?? new string[0])
            {
                Match m = Numbered.Match(Path.GetFileName(path ?? ""));
                if (m.Success && int.TryParse(m.Groups[1].Value, NumberStyles.None, CultureInfo.InvariantCulture, out int n)) last = Math.Max(last, n);
            }
            return "level-" + (last + 1).ToString("00", CultureInfo.InvariantCulture) + "-" + levelId + Extension;
        }
    }
}
