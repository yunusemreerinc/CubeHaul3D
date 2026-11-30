using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;

namespace CubeHaul.Levels
{
    /// <summary>
    /// The order of the level files (docs/LEVEL_PACK.md): <c>level-NN-id.level.json</c> by their number, so that
    /// level-100 comes after level-99 and not before level-11 as text order would put it. Other names (the difficulties,
    /// named after their level) in ordinal order, after the numbered ones. Takes file names or paths. Engine-free.
    /// </summary>
    public sealed class LevelFileOrder : IComparer<string>
    {
        public static readonly LevelFileOrder Instance = new LevelFileOrder();
        static readonly Regex Numbered = new Regex(@"^level-(\d+)-", RegexOptions.CultureInvariant);

        public int Compare(string a, string b)
        {
            string x = Path.GetFileName(a ?? ""), y = Path.GetFileName(b ?? "");
            bool nx = TryNumber(x, out long ix), ny = TryNumber(y, out long iy);
            if (nx && ny && ix != iy) return ix.CompareTo(iy);
            if (nx != ny) return nx ? -1 : 1;
            return string.CompareOrdinal(x, y);
        }

        static bool TryNumber(string name, out long number)
        {
            number = 0;
            Match m = Numbered.Match(name);
            return m.Success && long.TryParse(m.Groups[1].Value, NumberStyles.None, CultureInfo.InvariantCulture, out number);
        }
    }
}
