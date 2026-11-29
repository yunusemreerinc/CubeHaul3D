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
