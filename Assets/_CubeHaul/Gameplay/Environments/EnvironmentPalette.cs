using System.Collections.Generic;
using CubeHaul.Gameplay.Grid;

namespace CubeHaul.Gameplay.Environments
{
    /// <summary>
    /// The one palette every theme environment paints its decoration with (Task 39, docs/ENVIRONMENTS.md): soft, chalky
    /// colors, never as saturated as a picture's cubes (<see cref="MaxSaturation"/>), never near black, so the board and
    /// its cubes stay the most colorful thing on screen and two similar cube colors are never set off against a loud
    /// background. Props name their colors from here ("leaf", "paintBlue"), so every environment shares one look.
    /// Engine-free.
    /// </summary>
    public static class EnvironmentPalette
    {
        /// <summary>No decoration color is more saturated than this (HSV S, 0..1).</summary>
        public const double MaxSaturation = 0.45;
        /// <summary>Nor darker than this (HSV V, 0..1).</summary>
        public const double MinValue = 0.4;

        static readonly (string name, string hex)[] Entries =
        {
            // Plants and earth.
            ("leaf", "#8fb573"), ("leafDark", "#76a061"), ("leafLight", "#a9c98a"), ("savanna", "#c4b57c"),
            ("bark", "#9a7a5a"), ("soil", "#a88a6c"), ("stone", "#b0aaa1"), ("stoneDark", "#938d85"), ("water", "#9cc7d6"),
            // Flowers.
            ("petalPink", "#e8b4bf"), ("petalYellow", "#ecd58e"), ("petalLilac", "#c3b4dd"), ("petalWhite", "#f2eee6"),
            // Town.
            ("fenceWhite", "#efe9df"), ("wallCream", "#ece2cf"), ("roofRed", "#c98b7a"), ("roofBlue", "#8fa6c4"),
            ("concrete", "#c9c6c0"), ("metal", "#b9bcc2"), ("coneOrange", "#e0aa80"), ("lampLight", "#f6e7bf"),
            // Desk and workshop.
            ("paper", "#f3eee3"), ("graphite", "#7d818a"), ("eraserPink", "#e9b7b0"), ("woodLight", "#d8b88f"), ("woodDark", "#a98461"),
            ("paintRed", "#d98f86"), ("paintBlue", "#8fb0d6"), ("paintYellow", "#e6cf86"), ("paintGreen", "#9cc79a"), ("paintLilac", "#b9a9d6"),
            // The shelf themes.
            ("snow", "#f1f4f7"), ("ice", "#bfdce8"), ("sky", "#b4d3e8"), ("glass", "#cfe3ea"), ("sand", "#dfcda3"), ("gold", "#dcc07e"),
            ("teal", "#86b8b4"), ("mint", "#b5d9c5"), ("lime", "#c3d68c"), ("chalk", "#6f9080"), ("navy", "#6f7da3"), ("night", "#6b6f8c"),
            ("plum", "#9a83b0"), ("rose", "#dd8fa0"), ("coral", "#e3a391"), ("pumpkin", "#dfa87c"), ("brick", "#bd8573"), ("skin", "#ecc9a8"),
            ("cocoa", "#8a6a55"), ("charcoal", "#6c6f76"),
        };

        static Dictionary<string, PaletteColor> colors;

        static Dictionary<string, PaletteColor> Colors
        {
            get
            {
                if (colors != null) return colors;
                var d = new Dictionary<string, PaletteColor>(System.StringComparer.Ordinal);
                foreach ((string name, string hex) in Entries) d.Add(name, PaletteColor.Parse(hex));
                return colors = d;
            }
        }

        /// <summary>Every color's name, in palette order.</summary>
        public static IEnumerable<string> Names
        {
            get
            {
                foreach ((string name, string _) in Entries) yield return name;
            }
        }

        public static bool IsKnown(string name) => name != null && Colors.ContainsKey(name);

        /// <summary>The color of this name; throws for a name the palette does not have.</summary>
        public static PaletteColor Of(string name) =>
            name != null && Colors.TryGetValue(name, out PaletteColor c) ? c : throw new KeyNotFoundException($"no environment color \"{name}\"");

        /// <summary>HSV saturation of a color, 0..1.</summary>
        public static double Saturation(PaletteColor c)
        {
            int max = System.Math.Max(c.R, System.Math.Max(c.G, c.B)), min = System.Math.Min(c.R, System.Math.Min(c.G, c.B));
            return max == 0 ? 0 : (max - min) / (double)max;
        }

        /// <summary>HSV value of a color, 0..1.</summary>
        public static double Value(PaletteColor c) => System.Math.Max(c.R, System.Math.Max(c.G, c.B)) / 255.0;
    }
}
