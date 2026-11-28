using UnityEngine;

namespace CubeHaul.UI.Hud
{
    /// <summary>
    /// The game's lettering (docs/TRAY_UI.md): Nunito Black, the heavy rounded face cube-hunt's labels ask for
    /// (draw.ts labelFont: 900, ui-rounded / "Nunito"), from Art/Fonts/Resources (SIL Open Font License, Nunito-OFL.txt
    /// beside it). Loaded through Resources, so the scene, the tests and a player build all find it without wiring.
    /// Falls back to Unity's built-in font if it is missing.
    /// </summary>
    public static class UiFonts
    {
        /// <summary>Resources path of the label font.</summary>
        public const string LabelPath = "Nunito-Black";

        static Font label;

        /// <summary>True when the label font is Nunito (not the fallback).</summary>
        public static bool HasLabelFont => Label != null && Label.name == LabelPath;

        public static Font Label
        {
            get
            {
                if (label != null) return label;
                label = Resources.Load<Font>(LabelPath);
                if (label == null) label = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                return label;
            }
        }

        /// <summary>
        /// The style to ask a Text for: Nunito Black is already heavy, so no synthetic bold (it would smear it); the
        /// built-in fallback is drawn bold.
        /// </summary>
        public static FontStyle LabelStyle => HasLabelFont ? FontStyle.Normal : FontStyle.Bold;
    }
}
